using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Linq;
using Jroc.DebugSymbols;
using Jroc.Services.ILGenerators;
using Jroc.Services.Contracts;
using Jroc.Services.TwoPhaseCompilation;
using Jroc.Services.VariableBindings;
using Jroc.SymbolTables;
using Jroc.Utilities.Ecma335;
using Jroc.Validation;
using Microsoft.Extensions.DependencyInjection;

namespace Jroc.Services
{
    internal class AssemblyGenerator
    {
        public MetadataBuilder _metadataBuilder;
        private BlobBuilder _ilBuilder = new BlobBuilder();
        private MethodDefinitionHandle _entryPoint;

        private AssemblyDefinitionHandle _assemblyDefinition;

        private MethodDefinitionHandle _assemblyFacadeRunMethod;
        private string _facadeRootTypeName = string.Empty;
        private BaseClassLibraryReferences _bclReferences;
        private readonly MemberReferenceRegistry _memberReferenceRegistry;

        private readonly VariableBindings.VariableRegistry _variableRegistry;

        private TypeReferenceRegistry _typeReferenceRegistry;

        private IServiceProvider _serviceProvider;

        public AssemblyGenerator(
            IServiceProvider serviceProvider,
            MetadataBuilder metadataBuilder,
            TypeReferenceRegistry typeReferenceRegistry,
            MemberReferenceRegistry memberReferenceRegistry,
            VariableBindings.VariableRegistry variableRegistry)
        {
            this._metadataBuilder = metadataBuilder;
            this._typeReferenceRegistry = typeReferenceRegistry;
            this._bclReferences = serviceProvider.GetRequiredService<BaseClassLibraryReferences>();
            this._memberReferenceRegistry = memberReferenceRegistry;
            this._serviceProvider = serviceProvider;
            this._variableRegistry = variableRegistry;
        }

        /// <summary>
        /// Generates a new assembly from the provided AST and scope tree.
        /// </summary>
        /// <param name="modules">Then javascript modules to generate the assembly from.</param>
        /// <param name="assemblyName">The assembly name.</param>
        /// <param name="outputPath">The directory to output the generated assembly and related files to.</param>
        public void Generate(Modules modules, string assemblyName, string outputPath)
        {
            var artifact = GenerateArtifact(modules, assemblyName);
            PersistArtifact(artifact, outputPath);
        }

        public JrocCompiledAssemblyArtifact GenerateArtifact(Modules modules, string assemblyName)
        {
            var facadeNames = CreateFacadeNamePlan(modules, assemblyName);
            _facadeRootTypeName = facadeNames.RootTypeName;

            createAssemblyMetadata(assemblyName);

            EmitDebuggableAttributeIfEnabled();

            EmitCompiledModuleManifest(modules);

            // Add the <Module> type first (as required by .NET metadata) using TypeBuilder
            var moduleTypeBuilder = new TypeBuilder(_metadataBuilder, "", "<Module>");
            moduleTypeBuilder.AddTypeDefinition(
                TypeAttributes.NotPublic,
                baseType: default(EntityHandle));

            // the API for generating IL is a little confusing
            // there is 1 MethodBodyStreamEncoder for all methods in the assembly
            var methodBodyStream = new MethodBodyStreamEncoder(this._ilBuilder);
            var moduleList = modules._modules.Values.ToList();
            var compileOptions = _serviceProvider.GetRequiredService<CompilerOptions>();
            var potentiallyModifiedGlobals = moduleList
                .SelectMany(module => module.SymbolTable!.Root.Bindings.Values)
                .Where(binding => binding.Kind != BindingKind.Global || binding.HasWrite)
                .Select(binding => binding.Name)
                .Concat(moduleList.SelectMany(module => module.SymbolTable!.Root.WrittenGlobalObjectProperties))
                .Concat(compileOptions.HostRuntimeIntrinsics.GlobalBindings
                    .Where(binding => binding.OverwritePolicy
                        == JavaScriptRuntime.RuntimeGlobalOverwritePolicy.ReplaceExisting)
                    .Select(binding => binding.Name))
                .ToHashSet(StringComparer.Ordinal);
            var mayExposeGlobalObject = moduleList.Any(
                module => module.SymbolTable!.Root.MayMutateGlobalCallableBindings);
            foreach (var module in moduleList)
            {
                module.SymbolTable!.Root.AssumeOriginalGlobalBindings =
                    compileOptions.AssumeUnmodifiedHostGlobals && !mayExposeGlobalObject;
                module.SymbolTable.Root.PotentiallyModifiedGlobalBindings =
                    potentiallyModifiedGlobals;
            }
            var exportShapes = PublicExportShapeAnalyzer.Analyze(modules);
            var generatedContractMetadata = compileOptions.GenerateModuleExportContracts
                && exportShapes.Values.Any(shape => shape.HasExports)
                ? new GeneratedContractMetadataEmitter(
                    _metadataBuilder,
                    _bclReferences,
                    _memberReferenceRegistry,
                    methodBodyStream).Emit()
                : new GeneratedContractMetadataReferences(
                    default,
                    default,
                    default,
                    default,
                    default,
                    default,
                    default);

            // Phase 0: compute callable counts across all modules so we can assign stable
            // future ctor MethodDef tokens for ALL scope types (regardless of module processing order).
            var totalCallableMethods = modules._modules.Values.Sum(m => new CallableDiscovery(m.SymbolTable!)
                .DiscoverAll()
                .Reverse()
                .Distinct()
                .Sum(callable => callable.Kind == CallableKind.ClassConstructor ? 2 : 1));
            var totalModuleEntryMethods = modules._modules.Values.Sum(m => m.SymbolTable!.Root.IsAsync ? 2 : 1);

            var expectedModuleInitHandles = new Dictionary<string, MethodDefinitionHandle>(StringComparer.Ordinal);
            var expectedModuleAsyncBodyHandles = new Dictionary<string, MethodDefinitionHandle>(StringComparer.Ordinal);
            var facadeEmitter = new FacadeEmitter(
                _metadataBuilder,
                _bclReferences,
                _memberReferenceRegistry,
                _serviceProvider.GetRequiredService<NestedTypeRelationshipRegistry>());
            var contractEmitter = new ModuleExportsContractEmitter(
                _metadataBuilder,
                _bclReferences,
                generatedContractMetadata);
            var contractPlan = compileOptions.GenerateModuleExportContracts
                ? contractEmitter.Plan(
                    modules,
                    exportShapes,
                    _metadataBuilder.GetRowCount(TableIndex.TypeDef)
                        + facadeEmitter.GetTypeCount(facadeNames)
                        + 1)
                : new ModuleExportsContractEmissionPlan(
                    new Dictionary<string, TypeDefinitionHandle>(StringComparer.Ordinal),
                    MethodDefinitionCount: 0);
            var moduleExportContracts = contractPlan.ExportContractHandles;
            var moduleInitMethodRow = _metadataBuilder.GetRowCount(TableIndex.MethodDef)
                + facadeEmitter.GetMethodCount(facadeNames, moduleExportContracts)
                + contractPlan.MethodDefinitionCount
                + 1;
            foreach (var module in moduleList)
            {
                expectedModuleInitHandles[module.Name] =
                    MetadataTokens.MethodDefinitionHandle(moduleInitMethodRow++);
                if (module.SymbolTable!.Root.IsAsync)
                {
                    expectedModuleAsyncBodyHandles[module.Name] =
                        MetadataTokens.MethodDefinitionHandle(moduleInitMethodRow++);
                }
            }

            var facadeResult = facadeEmitter.Emit(
                facadeNames,
                moduleList,
                expectedModuleInitHandles,
                moduleExportContracts,
                methodBodyStream);
            _assemblyFacadeRunMethod = facadeResult.RootRunMethod;

            if (compileOptions.GenerateModuleExportContracts)
            {
                moduleExportContracts = contractEmitter.Emit(
                    modules,
                    assemblyName,
                    exportShapes,
                    contractPlan,
                    facadeResult.ModuleTypes,
                    _serviceProvider.GetRequiredService<NestedTypeRelationshipRegistry>());
            }

            // Scope types are generated before callables are compiled (so variable binding has FieldDef handles),
            // but scope constructors are emitted later. We create a single TypeGenerator instance so it can
            // remember deferred ctor plans across all modules.
            var typeGenerator = new TypeGenerator(
                _metadataBuilder,
                _bclReferences,
                _memberReferenceRegistry,
                methodBodyStream,
                _variableRegistry,
                deferredCtorStartRow: _metadataBuilder.GetRowCount(TableIndex.MethodDef) + totalCallableMethods + totalModuleEntryMethods + 1,
                emitDebuggerDisplay: compileOptions.EmitPdb);

            // Prototype-chain behavior is automatically enabled when the script uses prototype-related
            // features (e.g. __proto__, Object.getPrototypeOf, Object.setPrototypeOf) to ensure
            // ECMAScript compliance.
            compileOptions.PrototypeChainEnabled = moduleList.Any(m => PrototypeFeatureDetector.UsesPrototypeFeatures(m.Ast));

            // Multi-module assemblies must keep TypeDef.MethodList monotonic across the entire TypeDef table.
            // Additionally, nested types must have their enclosing TypeDef created earlier in the TypeDef table
            // (otherwise some CLR loaders throw BadImageFormatException).
            //
            // To support nesting function-declaration owner types under the module type (Modules.<ModuleName>+<FunctionName>),
            // we allocate/emits module init methods FIRST in the MethodDef table, then all callable MethodDefs.
            // This allows module root TypeDefs to be created before callable-owner TypeDefs while keeping MethodList monotonic.

            // Reserve MethodDef row ids for module init methods first.
            var methodDefBaseRow = _metadataBuilder.GetRowCount(TableIndex.MethodDef) + 1;
            var moduleTypeRegistry = _serviceProvider.GetRequiredService<ModuleTypeMetadataRegistry>();
            foreach (var module in moduleList)
            {
                var expectedInitHandle = expectedModuleInitHandles[module.Name];

                var effectiveNamespace = !string.IsNullOrWhiteSpace(module.ClrNamespace)
                    ? module.ClrNamespace!
                    : (module.IsPackageModule ? "Packages" : "Modules");
                var effectiveTypeName = !string.IsNullOrWhiteSpace(module.ClrTypeName)
                    ? module.ClrTypeName!
                    : module.Name;

                var moduleRootTypeBuilder = new TypeBuilder(_metadataBuilder, effectiveNamespace, effectiveTypeName);
                var moduleTypeHandle = moduleRootTypeBuilder.AddTypeDefinition(
                    TypeAttributes.NotPublic | TypeAttributes.Class | TypeAttributes.BeforeFieldInit,
                    _bclReferences.ObjectType,
                    firstFieldOverride: null,
                    firstMethodOverride: expectedInitHandle);

                moduleTypeRegistry.Add(module.Name, moduleTypeHandle);
            }

            // Phase 1: Predeclare callable owner TypeDefs + class TypeDefs for ALL modules.
            // Callable MethodDefs come AFTER module init MethodDefs.
            var callableMethodDefBaseRow = methodDefBaseRow + totalModuleEntryMethods;
            foreach (var module in moduleList)
            {
                var symbolTable = module.SymbolTable!;
                var coordinator = _serviceProvider.GetRequiredService<TwoPhaseCompilationCoordinator>();

                // Count callables for this module (deterministic; used for global MethodDef row assignment).
                var discoveredCallables = new CallableDiscovery(symbolTable).DiscoverAll().Distinct().ToArray();
                var callableCount = discoveredCallables.Length
                    + discoveredCallables.Count(callable => callable.Kind == CallableKind.ClassConstructor);

                // Phase 1 (per module): allocate future MethodDef row ids for all callables.
                // IMPORTANT: do this before declaring any owner TypeDefs so we can keep TypeDef.MethodList monotonic.
                coordinator.PreallocateCallableMethodDefsForNesting(
                    symbolTable,
                    _metadataBuilder,
                    methodDefBaseRowOverride: callableMethodDefBaseRow);

                if (!moduleTypeRegistry.TryGet(module.Name, out var moduleTypeHandle) || moduleTypeHandle.IsNil)
                {
                    throw new InvalidOperationException($"Missing module type handle for module '{module.Name}' during callable-owner predeclaration.");
                }

                // Shared registries for nesting and class lookup
                var classRegistry = _serviceProvider.GetRequiredService<ClassRegistry>();
                var nestedTypeRegistry = _serviceProvider.GetRequiredService<NestedTypeRelationshipRegistry>();

                // Declare callable-owner TypeDefs that scope TypeDefs may nest under.
                // NOTE: Do not declare class TypeDefs here; classes are declared by the planned two-phase
                // compilation path (MainGenerator -> TwoPhaseCompilationCoordinator). Duplicating class
                // declarations here corrupts TypeDef/MethodDef ordering and can cause CLR TypeLoadException.
                coordinator.DeclareFunctionAndAnonymousOwnerTypesForNesting(
                    symbolTable,
                    _metadataBuilder,
                    _bclReferences,
                    moduleTypeHandleForNesting: moduleTypeHandle,
                    nestedTypeRelationshipRegistry: nestedTypeRegistry,
                    declareFunctionDeclarationOwnerTypes: true,
                    declareAnonymousOwnerTypes: true);

                // Predeclare class TypeDefs now (idempotent) so scope TypeDefs emitted in Phase 2 can nest
                // under their correct owning class type. This is required for function-local classes when
                // scopes are NestedPrivate.
                var classesGenerator = new ClassesGenerator(
                    _serviceProvider,
                    _metadataBuilder,
                    _bclReferences,
                    classRegistry,
                    nestedTypeRegistry,
                    module.Name);
                classesGenerator.DeclareClasses(symbolTable);

                callableMethodDefBaseRow += callableCount;
            }

            // Phase 2: Emit scope TypeDefs for ALL modules (constructors deferred).
            var nestedTypeRelationshipRegistry = _serviceProvider.GetRequiredService<NestedTypeRelationshipRegistry>();
            foreach (var module in moduleList)
            {
                var symbolTable = module.SymbolTable!;
                if (!moduleTypeRegistry.TryGet(module.Name, out var moduleTypeHandleForLiterals) || moduleTypeHandleForLiterals.IsNil)
                {
                    throw new InvalidOperationException($"Missing module type handle for module '{module.Name}' during scope type generation.");
                }
                typeGenerator.GenerateTypes(symbolTable, moduleTypeHandleForLiterals, nestedTypeRelationshipRegistry);
            }

            var generatedFunctionObjectEmitter = new GeneratedFunctionObjectEmitter(
                _metadataBuilder,
                _bclReferences,
                methodBodyStream,
                _serviceProvider.GetRequiredService<ScopeMetadataRegistry>(),
                _serviceProvider.GetRequiredService<CallableRegistry>(),
                _serviceProvider.GetRequiredService<GeneratedFunctionObjectRegistry>(),
                _serviceProvider.GetRequiredService<FunctionTypeMetadataRegistry>(),
                _serviceProvider.GetRequiredService<AnonymousCallableTypeMetadataRegistry>(),
                _serviceProvider.GetRequiredService<ClassRegistry>(),
                nestedTypeRelationshipRegistry);
            generatedFunctionObjectEmitter.DeclareTypes(
                typeGenerator.NextMethodDefinitionRowAfterDeferredConstructors);

            // Phase 3: Compile module init methods now (after scope types, before callables).
            // Module types were declared earlier with MethodList pointing at these MethodDefs.
            foreach (var module in moduleList)
            {
                expectedModuleAsyncBodyHandles.TryGetValue(module.Name, out var expectedAsyncBodyHandle);
                var methodDefinitionHandle = GenerateModule(module, methodBodyStream, module.Name, expectedAsyncBodyHandle);
                if (!expectedModuleInitHandles.TryGetValue(module.Name, out var expectedInitHandle))
                {
                    throw new InvalidOperationException($"Missing expected module init handle for module '{module.Name}'.");
                }
                if (methodDefinitionHandle != expectedInitHandle)
                {
                    throw new InvalidOperationException(
                        $"Module init MethodDef token mismatch for module '{module.Name}'. Expected 0x{MetadataTokens.GetToken(expectedInitHandle):X8}, got 0x{MetadataTokens.GetToken(methodDefinitionHandle):X8}.");
                }
            }

            // Phase 4: Compile and emit callable MethodDefs for ALL modules.
            foreach (var module in moduleList)
            {
                var symbolTable = module.SymbolTable!;
                var mainGenerator = new MainGenerator(_serviceProvider, module.Name, _bclReferences, _metadataBuilder, methodBodyStream, symbolTable);
                mainGenerator.DeclareClassesAndFunctions(symbolTable);
            }

            // Phase 5: Emit all deferred scope constructors in the exact TypeDef creation order.
            typeGenerator.EmitDeferredScopeConstructors();

            // Phase 6: Emit generated function-object constructors and adapters at their
            // predeclared MethodDef rows.
            generatedFunctionObjectEmitter.EmitMethods();

            // create the entry point for spining up the execution engine
            createEntryPoint(methodBodyStream);

            _serviceProvider
                .GetRequiredService<
                    DynamicLookupTerminalFieldRegistry>()
                .Emit(_metadataBuilder, _bclReferences);

            // Emit NestedClass table rows in one globally sorted pass.
            // This must happen after all TypeDefs have been created.
            _serviceProvider.GetRequiredService<NestedTypeRelationshipRegistry>().EmitAllSorted(_metadataBuilder);

            return CreateCompiledAssemblyArtifact(
                assemblyName,
                CollectPublishedModuleIds(modules),
                modules.rootModule.ModuleId,
                modules.rootModule.AliasModuleIds,
                facadeNames) with
            {
                EntryModules = modules.EntryModules
                    .Select(module => new JrocCompiledEntryModule(module.Path, module.ModuleId))
                    .ToArray()
            };
        }

        private void EmitDebuggableAttributeIfEnabled()
        {
            var options = _serviceProvider.GetRequiredService<CompilerOptions>();
            if (!options.EmitPdb)
            {
                return;
            }

            // This attribute improves debugging/stepping fidelity (notably in VS Code) by
            // reducing JIT optimizations/inlining when debugging generated assemblies.
            if (_assemblyDefinition.IsNil)
            {
                throw new InvalidOperationException("Assembly definition handle not initialized.");
            }

            var ctorRef = _bclReferences.DebuggableAttribute_Ctor_Ref;
            // ECMA-335 CustomAttribute blob format:
            // - prolog: 0x0001 (UInt16)
            // - fixed args: bool, bool
            // - named args count: UInt16 (0)
            var blob = new BlobBuilder();
            blob.WriteUInt16(0x0001);
            // DebuggableAttribute(bool isJITTrackingEnabled, bool isJITOptimizerDisabled)
            blob.WriteByte(1); // true
            blob.WriteByte(1); // true
            blob.WriteUInt16(0);

            _metadataBuilder.AddCustomAttribute(
                parent: _assemblyDefinition,
                constructor: ctorRef,
                value: _metadataBuilder.GetOrAddBlob(blob));
        }

        /// <summary>
        /// Generates the scope types for the assembly.
        /// </summary>
        /// <param name="modules">The JavaScript modules (need the symbol tables)</param>
        /// <remarks>
        /// Scopes are for captured varables.  Fore example:
        /// const globalVar = 42;
        /// function logGlobal() { console.log(globalVar); }
        /// We create 
        /// class <ScopeName> {
        ///     public object globalVar;
        /// }
        /// </remarks>
        // Scope type generation is orchestrated in Generate() so we can defer scope constructors
        // until after callable method bodies have been emitted.

        private MethodDefinitionHandle GenerateModule(
            ModuleDefinition module,
            MethodBodyStreamEncoder methodBodyStream,
            string moduleName,
            MethodDefinitionHandle expectedAsyncBodyHandle = default)
        {
            var symbolTable = module.SymbolTable!;

            if (symbolTable.Root.IsAsync)
            {
                if (expectedAsyncBodyHandle.IsNil)
                {
                    throw new InvalidOperationException($"Missing expected async module body MethodDef for module '{moduleName}'.");
                }

                var wrapperHandle = GenerateTopLevelAwaitModuleWrapper(module, methodBodyStream, expectedAsyncBodyHandle);

                var asyncMethodCompiler = _serviceProvider.GetRequiredService<JsMethodCompiler>();
                var asyncBodyHandle = asyncMethodCompiler.TryCompileTopLevelAwaitMainBody(
                    module.Name,
                    module.Ast,
                    symbolTable.Root!,
                    expectedAsyncBodyHandle,
                    methodBodyStream);
                IR.IRPipelineMetrics.RecordMainMethodAttempt(!asyncBodyHandle.IsNil);
                if (asyncBodyHandle.IsNil)
                {
                    var asyncLastFailure = IR.IRPipelineMetrics.GetLastFailure();
                    if (!string.IsNullOrWhiteSpace(asyncLastFailure))
                    {
                        throw new NotSupportedException(
                            $"IR pipeline could not compile async module '{moduleName}' main method.\nIR failure: {asyncLastFailure}");
                    }

                    throw new NotSupportedException(
                        $"IR pipeline could not compile async module '{moduleName}' main method.");
                }

                if (asyncBodyHandle != expectedAsyncBodyHandle)
                {
                    throw new InvalidOperationException(
                        $"Async module body MethodDef token mismatch for module '{moduleName}'. Expected 0x{MetadataTokens.GetToken(expectedAsyncBodyHandle):X8}, got 0x{MetadataTokens.GetToken(asyncBodyHandle):X8}.");
                }

                return wrapperHandle;
            }

            // Now compile the module init method (IR pipeline).
            var methodCompiler = _serviceProvider.GetRequiredService<JsMethodCompiler>();
            var methodDefinitionHandle = methodCompiler.TryCompileMainMethod(module.Name, module.Ast, symbolTable.Root!, methodBodyStream);
            IR.IRPipelineMetrics.RecordMainMethodAttempt(!methodDefinitionHandle.IsNil);
            if (!methodDefinitionHandle.IsNil)
            {
                return methodDefinitionHandle;
            }

            var lastFailure = IR.IRPipelineMetrics.GetLastFailure();
            if (!string.IsNullOrWhiteSpace(lastFailure))
            {
                throw new NotSupportedException(
                    $"IR pipeline could not compile module '{moduleName}' main method.\nIR failure: {lastFailure}");
            }

            throw new NotSupportedException(
                $"IR pipeline could not compile module '{moduleName}' main method.");
        }

        private MethodDefinitionHandle GenerateTopLevelAwaitModuleWrapper(
            ModuleDefinition module,
            MethodBodyStreamEncoder methodBodyStream,
            MethodDefinitionHandle asyncBodyHandle)
        {
            var effectiveNamespace = !string.IsNullOrWhiteSpace(module.ClrNamespace)
                ? module.ClrNamespace!
                : (module.IsPackageModule ? "Packages" : "Modules");
            var effectiveTypeName = !string.IsNullOrWhiteSpace(module.ClrTypeName)
                ? module.ClrTypeName!
                : module.Name;
            var moduleTypeBuilder = new TypeBuilder(_metadataBuilder, effectiveNamespace, effectiveTypeName);

            var sigBuilder = new BlobBuilder();
            new BlobEncoder(sigBuilder)
                .MethodSignature(isInstanceMethod: false)
                .Parameters(5, returnType => returnType.Void(), parameters =>
                {
                    parameters.AddParameter().Type().Object();
                    parameters.AddParameter().Type().Type(
                        _typeReferenceRegistry.GetOrAdd(typeof(JavaScriptRuntime.Modules.CommonJS.RequireDelegate)),
                        isValueType: false);
                    parameters.AddParameter().Type().Object();
                    parameters.AddParameter().Type().String();
                    parameters.AddParameter().Type().String();
                });
            var methodSig = _metadataBuilder.GetOrAddBlob(sigBuilder);

            var ilBuilder = new BlobBuilder();
            var ilEncoder = new InstructionEncoder(ilBuilder);
            ilEncoder.EmitNewObjectArray(1, _bclReferences.ObjectType, emitElementAt: (encoder, _) => encoder.OpCode(ILOpCode.Ldnull));
            ilEncoder.OpCode(ILOpCode.Ldnull);
            ilEncoder.LoadArgument(0);
            ilEncoder.LoadArgument(1);
            ilEncoder.LoadArgument(2);
            ilEncoder.LoadArgument(3);
            ilEncoder.LoadArgument(4);
            ilEncoder.OpCode(ILOpCode.Call);
            ilEncoder.Token(asyncBodyHandle);
            ilEncoder.LoadArgument(2);
            var awaitTopLevelRef = _memberReferenceRegistry.GetOrAddMethod(
                typeof(JavaScriptRuntime.Promise),
                nameof(JavaScriptRuntime.Promise.AwaitModule),
                parameterTypes: new[] { typeof(object), typeof(object) });
            ilEncoder.OpCode(ILOpCode.Call);
            ilEncoder.Token(awaitTopLevelRef);
            ilEncoder.OpCode(ILOpCode.Ret);

            var bodyOffset = methodBodyStream.AddMethodBody(
                ilEncoder,
                maxStack: 7,
                localVariablesSignature: default,
                attributes: MethodBodyAttributes.None);

            return moduleTypeBuilder.AddMethodDefinition(
                MethodAttributes.Static | MethodAttributes.Public,
                "__js_module_init__",
                methodSig,
                bodyOffset);
        }

        private void createEntryPoint(MethodBodyStreamEncoder methodBodyStream)
        {
            if (_assemblyFacadeRunMethod.IsNil)
            {
                throw new InvalidOperationException("Assembly facade Run method was not emitted.");
            }

            var entryPointTypeName = string.Equals(
                _facadeRootTypeName,
                "Program",
                StringComparison.Ordinal)
                ? "__JrocEntryPoint"
                : "Program";
            var entryPointTypeBuilder = new TypeBuilder(
                _metadataBuilder,
                "",
                entryPointTypeName);

            var signatureBuilder = new BlobBuilder();
            new BlobEncoder(signatureBuilder)
                .MethodSignature(isInstanceMethod: false)
                .Parameters(
                    parameterCount: 1,
                    returnType => returnType.Void(),
                    parameters => parameters.AddParameter().Type().SZArray().String());
            var methodSig = _metadataBuilder.GetOrAddBlob(signatureBuilder);
            var argsParameter = _metadataBuilder.AddParameter(
                ParameterAttributes.None,
                _metadataBuilder.GetOrAddString("args"),
                sequenceNumber: 1);

            var ilBuilder = new BlobBuilder();
            var ilEncoder = new InstructionEncoder(ilBuilder);
            ilEncoder.LoadArgument(0);
            ilEncoder.OpCode(ILOpCode.Call);
            ilEncoder.Token(_assemblyFacadeRunMethod);
            ilEncoder.OpCode(ILOpCode.Ret);

            var entryPointOffset = methodBodyStream.AddMethodBody(
                ilEncoder,
                maxStack: 1,
                localVariablesSignature: default,
                attributes: MethodBodyAttributes.None);

            _entryPoint = entryPointTypeBuilder.AddMethodDefinition(
                MethodAttributes.Static | MethodAttributes.Public,
                "Main",
                methodSig,
                entryPointOffset,
                argsParameter);

            // Define the Program type that contains the entry point
            entryPointTypeBuilder.AddTypeDefinition(
                TypeAttributes.NotPublic | TypeAttributes.Class | TypeAttributes.BeforeFieldInit,
                _bclReferences.ObjectType);
        }

        private void createAssemblyMetadata(string name)
        {
            // Create the assembly metadata.
            var assemblyName = _metadataBuilder.GetOrAddString(name);
            var culture = _metadataBuilder.GetOrAddString("");
            _assemblyDefinition = this._metadataBuilder.AddAssembly(
                name: assemblyName,
                version: new Version(1, 0, 0, 0),
                culture: culture,
                publicKey: default,
                flags: 0,
                hashAlgorithm: AssemblyHashAlgorithm.None
            );

            _metadataBuilder.AddModule(0, assemblyName, _metadataBuilder.GetOrAddGuid(Guid.NewGuid()), default, default);
        }

        private void EmitCompiledModuleManifest(Modules modules)
        {
            // Emit a simple assembly-level manifest describing module ids.
            // This preserves human-friendly ids like "calculator/index" which cannot be recovered from
            // the sanitized CLR type name (e.g. Modules.calculator_index).
            if (_assemblyDefinition.IsNil)
            {
                throw new InvalidOperationException("Assembly definition handle not initialized.");
            }

            var ctorRef = _bclReferences.JsCompiledModuleAttribute_Ctor_Ref;
            var typeMapCtorRef = _bclReferences.JsCompiledModuleTypeAttribute_Ctor_Ref;
            var entryModuleCtorRef = _bclReferences.JsCompiledEntryModuleAttribute_Ctor_Ref;
            var needsImportMetadata = modules._modules.Values.Any(module => module.UsesNativeStaticEsm);
            var walker = new Jroc.Utilities.AstWalker();
            foreach (var module in modules._modules.Values)
            {
                walker.Visit(module.Ast, node =>
                {
                    if (node is Acornima.Ast.ImportExpression import
                        && (import.Phase != Acornima.Ast.ImportPhase.None || import.Options != null))
                        needsImportMetadata = true;
                    if (node is Acornima.Ast.ImportDeclaration declaration
                        && (declaration.Phase != Acornima.Ast.ImportPhase.None || declaration.Attributes.Count > 0)
                        || node is Acornima.Ast.ExportNamedDeclaration { Attributes.Count: > 0 }
                        || node is Acornima.Ast.ExportAllDeclaration { Attributes.Count: > 0 })
                        needsImportMetadata = true;
                });
            }

            if (!modules._modules.Values.Contains(modules.rootModule))
            {
                throw new InvalidOperationException(
                    "The compiled module graph must contain exactly one selected entry module.");
            }

            _metadataBuilder.AddCustomAttribute(
                parent: _assemblyDefinition,
                constructor: entryModuleCtorRef,
                value: CreateSingleStringCustomAttributeValue(modules.rootModule.ModuleId));

            foreach (var module in modules._modules.Values)
            {
                var canonicalModuleId = module.ModuleId;

                // Host-facing module-id discovery should include both the canonical id and any aliases.
                var idsToPublish = new List<string> { canonicalModuleId };
                idsToPublish.AddRange(module.AliasModuleIds.Where(alias => !idsToPublish.Contains(alias, StringComparer.OrdinalIgnoreCase)));

                var effectiveNamespace = !string.IsNullOrWhiteSpace(module.ClrNamespace)
                    ? module.ClrNamespace!
                    : (module.IsPackageModule ? "Packages" : "Modules");
                var effectiveTypeName = !string.IsNullOrWhiteSpace(module.ClrTypeName)
                    ? module.ClrTypeName!
                    : module.Name;
                var typeName = $"{effectiveNamespace}.{effectiveTypeName}";

                if (needsImportMetadata)
                {
                    var infoConstructor = _memberReferenceRegistry.GetOrAddConstructor(
                        typeof(Jroc.Runtime.JsCompiledEsModuleAttribute),
                        [typeof(string), typeof(bool), typeof(string[]), typeof(string[]), typeof(string), typeof(string),
                            typeof(string), typeof(string), typeof(string), typeof(string[]), typeof(bool)]);
                    var info = new BlobBuilder();
                    info.WriteUInt16(1);
                    WriteSerString(info, canonicalModuleId);
                    info.WriteBoolean(module.SymbolTable?.Root.IsAsync == true);
                    var dependencies = module.ModuleRecord!.RequestedModules
                        .Select(request => modules._modules[request.ResolvedPath].ModuleId).ToArray();
                    info.WriteInt32(dependencies.Length);
                    foreach (var dependency in dependencies)
                        WriteSerString(info, dependency);
                    var exportNames = module.ModuleRecord.ResolvedExports.Keys.Order(StringComparer.Ordinal).ToArray();
                    info.WriteInt32(exportNames.Length);
                    foreach (var name in exportNames)
                        WriteSerString(info, name);
                    if (module.JsonSource is { } jsonSource)
                        WriteSerString(info, jsonSource);
                    else
                        info.WriteByte(0xff);
                    if (module.DeferredSyntaxError is { } linkError)
                        WriteSerString(info, linkError);
                    else
                        info.WriteByte(0xff);
                    if (module.DeferredResolutionError is { } resolutionError)
                        WriteSerString(info, resolutionError);
                    else
                        info.WriteByte(0xff);
                    if (module.TextSource is { } textSource)
                        WriteSerString(info, textSource);
                    else
                        info.WriteByte(0xff);
                    if (module.BytesSource is { } bytesSource)
                        WriteSerString(info, bytesSource);
                    else
                        info.WriteByte(0xff);
                    info.WriteInt32(dependencies.Length);
                    foreach (var request in module.ModuleRecord.RequestedModules)
                        WriteSerString(info, request.ImportType is { } importType ? "Type:" + importType : request.Phase);
                    info.WriteBoolean(module.UsesNativeStaticEsm);
                    info.WriteUInt16(0);
                    _metadataBuilder.AddCustomAttribute(_assemblyDefinition, infoConstructor, _metadataBuilder.GetOrAddBlob(info));
                }

                foreach (var publishedId in idsToPublish)
                {
                    var valueBlob = CreateSingleStringCustomAttributeValue(publishedId);

                    _metadataBuilder.AddCustomAttribute(
                        parent: _assemblyDefinition,
                        constructor: ctorRef,
                        value: valueBlob);

                    // Emit moduleId -> (canonicalModuleId, typeName)
                    var mapBlob = CreateThreeStringCustomAttributeValue(publishedId, canonicalModuleId, typeName);

                    _metadataBuilder.AddCustomAttribute(
                        parent: _assemblyDefinition,
                        constructor: typeMapCtorRef,
                        value: mapBlob);
                }
            }
        }

        private BlobHandle CreateThreeStringCustomAttributeValue(string value1, string value2, string value3)
        {
            // ECMA-335 CustomAttribute blob format:
            // - prolog: 0x0001 (UInt16)
            // - fixed args: SerString, SerString, SerString
            // - named args count: UInt16 (0)
            var blob = new BlobBuilder();
            blob.WriteUInt16(0x0001);
            WriteSerString(blob, value1);
            WriteSerString(blob, value2);
            WriteSerString(blob, value3);
            blob.WriteUInt16(0);
            return _metadataBuilder.GetOrAddBlob(blob);
        }

        private BlobHandle CreateSingleStringCustomAttributeValue(string value)
        {
            // ECMA-335 CustomAttribute blob format:
            // - prolog: 0x0001 (UInt16)
            // - fixed args: SerString
            // - named args count: UInt16 (0)
            var blob = new BlobBuilder();
            blob.WriteUInt16(0x0001);
            WriteSerString(blob, value);
            blob.WriteUInt16(0);
            return _metadataBuilder.GetOrAddBlob(blob);
        }

        private static void WriteSerString(BlobBuilder blob, string value)
        {
            // SerString: (null -> 0xFF) else: compressed length + UTF8 bytes
            // For our manifest, value is always non-null.
            var utf8 = Encoding.UTF8.GetBytes(value);
            WriteCompressedUInt32(blob, (uint)utf8.Length);
            blob.WriteBytes(utf8);
        }

        private static void WriteCompressedUInt32(BlobBuilder blob, uint value)
        {
            // ECMA-335 II.23.2 Blobs and signatures (compressed unsigned integer)
            if (value <= 0x7Fu)
            {
                blob.WriteByte((byte)value);
                return;
            }

            if (value <= 0x3FFFu)
            {
                blob.WriteByte((byte)((value >> 8) | 0x80u));
                blob.WriteByte((byte)(value & 0xFFu));
                return;
            }

            if (value <= 0x1FFFFFFFu)
            {
                blob.WriteByte((byte)((value >> 24) | 0xC0u));
                blob.WriteByte((byte)((value >> 16) & 0xFFu));
                blob.WriteByte((byte)((value >> 8) & 0xFFu));
                blob.WriteByte((byte)(value & 0xFFu));
                return;
            }

            throw new ArgumentOutOfRangeException(nameof(value), "Value too large for compressed integer encoding.");
        }

        internal void PersistArtifact(JrocCompiledAssemblyArtifact artifact, string outputPath)
        {
            ArgumentNullException.ThrowIfNull(artifact);
            ArgumentNullException.ThrowIfNull(outputPath);
            artifact.Materialize(outputPath);
        }

        private BlobBuilder? EmitObjectMethodSources()
        {
            var payload = new BlobBuilder();
            var registry = _serviceProvider.GetRequiredService<GeneratedFunctionObjectRegistry>();
            foreach (var function in registry.GetMetadataInStableOrder())
            {
                if (function.Plan.Callable.ObjectMethodSource is { } source)
                {
                    payload.WriteInt32(MetadataTokens.GetToken(function.TypeHandle));
                    payload.WriteInt32(source.Length);
                    payload.WriteUTF16(source);
                }
            }

            if (payload.Count == 0)
            {
                return null;
            }

            var resources = new BlobBuilder();
            resources.WriteInt32(payload.Count);
            resources.LinkSuffix(payload);
            _metadataBuilder.AddManifestResource(
                ManifestResourceAttributes.Private,
                _metadataBuilder.GetOrAddString("Jroc.ObjectMethodSources.v1"),
                implementation: default,
                offset: 0);
            return resources;
        }

        private JrocCompiledAssemblyArtifact CreateCompiledAssemblyArtifact(
            string name,
            IReadOnlyList<string> moduleIds,
            string entryModuleId,
            IReadOnlyList<string> entryModuleAliases,
            JrocFacadeNamePlan facadeNames)
        {
            var options = _serviceProvider.GetRequiredService<CompilerOptions>();
            var managedResources = EmitObjectMethodSources();

            DebugDirectoryBuilder? debugDirectoryBuilder = null;
            byte[]? pdbBytes = null;
            if (options.EmitPdb)
            {
                var debugRegistry = _serviceProvider.GetRequiredService<DebugSymbolRegistry>();
                var fileSystem = _serviceProvider.GetRequiredService<IFileSystem>();
                var emittedPdb = PortablePdbEmitter.EmitToBytes(_metadataBuilder, debugRegistry, fileSystem, this._entryPoint);
                pdbBytes = emittedPdb.pdbBytes;

                debugDirectoryBuilder = new DebugDirectoryBuilder();
                debugDirectoryBuilder.AddCodeViewEntry($"{name}.pdb", emittedPdb.pdbContentId, emittedPdb.portablePdbVersion);
            }

            var pe = new ManagedPEBuilder(
                PEHeaderBuilder.CreateLibraryHeader(),
                new MetadataRootBuilder(_metadataBuilder),
                _ilBuilder,
                mappedFieldData: null,
                managedResources: managedResources,
                entryPoint: this._entryPoint,
                flags: CorFlags.ILOnly,
                debugDirectoryBuilder: debugDirectoryBuilder);

            var peImage = new BlobBuilder();
            pe.Serialize(peImage);
            var peBytes = peImage.ToArray();

            // Fail-fast: validate metadata invariants that would otherwise surface later as
            // BadImageFormatException during Assembly.Load.
            ClrMetadataConsistencyValidator.ValidateOrThrow(peBytes, label: name);

            return new JrocCompiledAssemblyArtifact(
                name,
                peBytes,
                pdbBytes,
                moduleIds,
                entryModuleId,
                entryModuleAliases.ToArray(),
                facadeNames)
            {
                TargetRuntimeVersion = options.TargetFrameworkReferences
                    .FirstOrDefault(reference => reference.Name == "System.Runtime")?.Version
            };
        }

        private static JrocFacadeNamePlan CreateFacadeNamePlan(Modules modules, string assemblyName)
        {
            var entryModule = modules.rootModule;
            var prefix = entryModule.IsPackageModule
                ? GetPackagePrefix(entryModule.ModuleId)
                : null;

            return JrocFacadeNamePlanner.Create(
                assemblyName,
                entryModule.ModuleId,
                modules._modules.Values.Select(module => module.ModuleId),
                prefix);
        }

        private static string? GetPackagePrefix(string moduleId)
        {
            var segments = moduleId.Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (segments.Length == 0)
            {
                return null;
            }

            if (segments[0].StartsWith('@') && segments.Length >= 2)
            {
                return $"{segments[0]}/{segments[1]}";
            }

            return segments[0];
        }

        private static IReadOnlyList<string> CollectPublishedModuleIds(Modules modules)
        {
            var publishedIds = new List<string>();
            foreach (var module in modules._modules.Values)
            {
                if (!publishedIds.Contains(module.ModuleId, StringComparer.OrdinalIgnoreCase))
                {
                    publishedIds.Add(module.ModuleId);
                }

                foreach (var alias in module.AliasModuleIds)
                {
                    if (!publishedIds.Contains(alias, StringComparer.OrdinalIgnoreCase))
                    {
                        publishedIds.Add(alias);
                    }
                }
            }

            return publishedIds;
        }

    }
}
