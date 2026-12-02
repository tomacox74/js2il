using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Linq;
using Jroc.Runtime;
using JavaScriptRuntime.Modules.Shared;

namespace JavaScriptRuntime.Modules.CommonJS
{
    internal sealed partial class Require
    {
        private readonly RuntimeModuleState _state;

        private Dictionary<string, Type> _registry => _state.NodeModuleRegistry;

        private Dictionary<string, object> _instances => _state.Instances;

        private Dictionary<string, Module> _modules => _state.CommonJsModules;

        private HashSet<string> _notFound => _state.MissingNodeModules;

        private Assembly? _localModulesAssembly => _state.ModulesAssembly;

        private Dictionary<string, (string CanonicalId, string TypeName)>? _compiledModuleTypeMap
        {
            get => _state.CompiledModuleTypeMap;
            set => _state.CompiledModuleTypeMap = value;
        }

        private Module? _currentParentModule
        {
            get => RuntimeExecutionContext.Current?.GetCurrentParentModule();
            set
            {
                var context = RuntimeExecutionContext.Current
                    ?? throw new InvalidOperationException(
                        "Active require state requires a runtime execution frame.");
                context.SetCurrentParentModule(value);
            }
        }

        private Module? _mainModule
        {
            get => _state.MainModule;
            set => _state.MainModule = value;
        }

        public Require(RuntimeModuleState state)
        {
            _state = state;
        }

        internal void SetMainModule(Module mainModule)
        {
            _mainModule = mainModule;
        }

        internal void RegisterCompiledMainModule(Module mainModule)
        {
            ArgumentNullException.ThrowIfNull(mainModule);

            var cacheKey = "compiled:" + NormalizeModuleIdKey(mainModule.id);
            _modules[cacheKey] = mainModule;
            _instances[cacheKey] = mainModule.exports ?? new object();
        }

        private Dictionary<string, (string CanonicalId, string TypeName)> GetCompiledModuleTypeMap()
        {
            if (_compiledModuleTypeMap != null)
            {
                return _compiledModuleTypeMap;
            }

            var map = new Dictionary<string, (string CanonicalId, string TypeName)>(StringComparer.OrdinalIgnoreCase);

            if (_localModulesAssembly != null)
            {
                foreach (var attr in _localModulesAssembly.GetCustomAttributes<JsCompiledModuleTypeAttribute>())
                {
                    if (string.IsNullOrWhiteSpace(attr.ModuleId) || string.IsNullOrWhiteSpace(attr.TypeName))
                    {
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(attr.CanonicalModuleId))
                    {
                        continue;
                    }

                    // Normalize IDs similar to runtime specifier normalization: forward slashes, no leading './'.
                    var id = NormalizeModuleIdKey(attr.ModuleId);
                    if (!map.ContainsKey(id))
                    {
                        map[id] = (NormalizeModuleIdKey(attr.CanonicalModuleId), attr.TypeName);
                    }
                }
            }

            _compiledModuleTypeMap = map;
            return _compiledModuleTypeMap;
        }

        /// <summary>
        /// Sets the current parent module for tracking parent-child relationships.
        /// </summary>
        internal void SetCurrentParent(Module? parent)
        {
            _currentParentModule = parent;
        }

        // Deferred type lookup to avoid startup cost; scans assembly only on demand.
        private static Type? FindModuleType(string name)
        {
            return Node.NodeModuleRegistry.TryGetModuleType(name, out var type) ? type : null;
        }

        // require("module") returns a Node core module instance; modules are singletons.
        public object? RequireModule(string specifier)
            => RequireModuleCore(specifier, awaitEvaluation: true);

        internal object? ImportModule(string specifier)
            => RequireModuleCore(specifier, awaitEvaluation: false);

        private object? RequireModuleCore(string specifier, bool awaitEvaluation)
        {
            if (string.IsNullOrWhiteSpace(specifier))
            {
                throw new ReferenceError("require specifier must be a non-empty string");
            }

            var isNodeBuiltinSpecifier = IsNodeBuiltinSpecifier(specifier);
            var key = Normalize(specifier);

            // Fast path: already-instantiated Node core module singleton.
            if (_instances.TryGetValue(key, out var existing))
            {
                if (_currentParentModule != null && _modules.TryGetValue(key, out var existingModule))
                {
                    _currentParentModule.AddChild(existingModule);
                }

                return existing;
            }

            // Node core modules always win over compiled packages with the same name.
            if (FindModuleType(key) != null)
            {
                return RequireNodeModule(key, specifier);
            }

            if (isNodeBuiltinSpecifier)
            {
                throw new ModuleNotFoundError(
                    "ERR_UNKNOWN_BUILTIN_MODULE",
                    $"No such built-in module: {specifier}");
            }

            // Everything else (relative paths + bare specifiers resolved at compile-time) is treated
            // as a compiled module inside the provided local modules assembly.
            return RequireLocalModule(key, awaitEvaluation);
        }

        internal object? RequireModuleFrom(string parentModuleIdOrFilename, string specifier)
            => RequireModuleFromCore(parentModuleIdOrFilename, specifier, awaitEvaluation: true);

        internal object? ImportModuleFrom(string parentModuleIdOrFilename, string specifier)
            => RequireModuleFromCore(parentModuleIdOrFilename, specifier, awaitEvaluation: false);

        internal object? ImportShadowRealmModule(string parentModuleIdOrFilename, string specifier)
            => RequireLocalModule(ResolveLocalSpecifier(parentModuleIdOrFilename, specifier), awaitEvaluation: false);

        private object? RequireModuleFromCore(string parentModuleIdOrFilename, string specifier, bool awaitEvaluation)
        {
            if (string.IsNullOrWhiteSpace(specifier))
            {
                throw new ReferenceError("require specifier must be a non-empty string");
            }

            return IsNodeBuiltinSpecifier(specifier)
                ? RequireModuleCore(specifier, awaitEvaluation)
                : RequireModuleCore(ResolveLocalSpecifier(parentModuleIdOrFilename, specifier), awaitEvaluation);
        }

        internal object? ExecuteModuleAsMain(string parentModuleIdOrFilename, string requestedSpecifier)
        {
            if (string.IsNullOrWhiteSpace(requestedSpecifier))
            {
                throw new ReferenceError("require specifier must be a non-empty string");
            }

            var resolved = ResolveLocalSpecifier(parentModuleIdOrFilename, requestedSpecifier);
            if (!TryResolveCompiledModule(resolved, out var canonicalId, out var typeName))
            {
                throw new ReferenceError($"Cannot find local module '{requestedSpecifier}' in the compiled assembly.");
            }

            return RequireCompiledModule(
                canonicalId,
                typeName,
                requestKey: requestedSpecifier,
                parentModuleOverride: null,
                asMain: true);
        }

        internal bool CanResolveLocalModule(string key)
        {
            if (string.IsNullOrWhiteSpace(key) || _localModulesAssembly == null)
            {
                return false;
            }

            var moduleIdKey = NormalizeModuleIdKey(key);
            var map = GetCompiledModuleTypeMap();
            if (TryResolveFromMap(map, moduleIdKey, out _, out _)
                || TryResolveFromMap(map, moduleIdKey + ".json", out _, out _)
                || TryResolveFromMap(map, moduleIdKey + "/index.json", out _, out _))
            {
                return true;
            }

            var legacyModuleId = ModuleName.GetModuleIdFromSpecifier(key);
            return _localModulesAssembly.GetType($"Modules.{legacyModuleId}") != null
                || _localModulesAssembly.GetType($"Scripts.{legacyModuleId}") != null;
        }

        internal Promise? GetModuleEvaluationPromise(string currentModuleId, string specifier)
        {
            if (IsNodeBuiltinSpecifier(specifier))
                return null;
            var resolved = ResolveLocalSpecifier(currentModuleId, specifier);
            if (!TryResolveCompiledModule(resolved, out var canonicalId, out _))
                return null;
            return _modules.TryGetValue("compiled:" + canonicalId, out var module)
                ? GetEvaluationCycleRoot(module).EvaluationPromise
                : null;
        }

        internal object ImportWithPhase(string currentModuleId, string specifier, string phase, string? type)
        {
            var resolved = ResolveLocalSpecifier(currentModuleId, specifier);
            if (!TryResolveCompiledModule(resolved, out var canonicalId, out _))
                throw new ReferenceError($"Cannot find local module '{specifier}' in the compiled assembly.");
            var information = GetEsModuleInformation();
            information.TryGetValue(canonicalId, out var info);
            if (info?.LinkError is { } error && type is not ("text" or "bytes"))
                throw new SyntaxError(error);
            if (info?.ResolutionError is { } resolutionError && type is not ("text" or "bytes"))
                throw new ReferenceError(resolutionError);
            if (phase == "Source")
                throw new SyntaxError("JavaScript modules do not provide a source-phase representation");
            if (type is not null)
            {
                if (info is null || type switch
                    {
                        "json" => info.JsonSource is null,
                        "text" => info.TextSource is null && info.JsonSource is null,
                        "bytes" => info.BytesSource is null,
                        _ => true
                    })
                    throw new TypeError($"Unsupported import type '{type}' for module '{specifier}'");
                var key = (canonicalId, type);
                if (!_state.TypedNamespaces.TryGetValue(key, out var typedNamespace))
                {
                    var exports = new JsObject();
                    exports.SetValue("default", type switch
                    {
                        "text" => info.TextSource ?? info.JsonSource,
                        "bytes" => new Uint8Array(ArrayBuffer.FromImmutableBytes(Convert.FromBase64String(info.BytesSource!))),
                        _ => RequireModule(canonicalId)
                    });
                    typedNamespace = new ESM.ModuleNamespace(exports);
                    _state.TypedNamespaces.Add(key, typedNamespace);
                }
                return typedNamespace;
            }
            if (info is null)
                throw new TypeError($"Deferred import metadata is unavailable for compiled module '{canonicalId}'");

            var pending = new List<Promise>();
            foreach (var dependency in GetAsynchronousDependencies(canonicalId))
            {
                RequireForEvaluation(dependency);
                if (_modules.TryGetValue("compiled:" + dependency, out var dependencyModule)
                    && GetEvaluationCycleRoot(dependencyModule).EvaluationPromise is { } evaluation)
                    pending.Add(evaluation);
            }
            foreach (var evaluation in pending)
                Promise.AwaitTopLevel(evaluation);
            if (!_state.DeferredNamespaces.TryGetValue(canonicalId, out var deferredNamespace))
            {
                deferredNamespace = new ESM.ModuleNamespace(info.ExportNames, () =>
                {
                    var cacheKey = "compiled:" + canonicalId;
                    if (!IsReadyForSynchronousEvaluation(canonicalId, new HashSet<string>(StringComparer.Ordinal)))
                        throw new TypeError($"Module '{canonicalId}' is not ready for synchronous evaluation");
                    var exports = RequireModule(canonicalId);
                    if (_modules.TryGetValue(cacheKey, out var module))
                        Promise.AwaitTopLevel(GetEvaluationCycleRoot(module).EvaluationPromise);
                    return EsModuleInterop.ToDynamicImportResult(exports);
                });
                _state.DeferredNamespaces.Add(canonicalId, deferredNamespace);
            }
            return deferredNamespace;
        }

        /// <summary>
        /// Requires a local module (user code compiled with the main script).
        /// </summary>
        private object? RequireLocalModule(string key, bool awaitEvaluation)
        {
            if (_localModulesAssembly == null)
                throw new ReferenceError($"Cannot require local module '{key}': no local modules assembly provided");

            if (!TryResolveCompiledModule(key, out var canonicalId, out var typeName)
                && !TryResolveCompiledModule(key + ".json", out canonicalId, out typeName)
                && !TryResolveCompiledModule(key + "/index.json", out canonicalId, out typeName))
            {
                var legacyModuleId = ModuleName.GetModuleIdFromSpecifier(key);
                throw new ReferenceError($"Cannot find local module type 'Modules.{legacyModuleId}' (or legacy 'Scripts.{legacyModuleId}') in assembly");
            }

            var exports = RequireCompiledModule(canonicalId, typeName, requestKey: key);
            if (awaitEvaluation && _modules.TryGetValue("compiled:" + canonicalId, out var module)
                && !module.IsSchedulingEvaluation && !module.IsExecutingBody)
                Promise.AwaitTopLevel(module.EvaluationPromise);
            return exports;
        }

        private bool TryResolveCompiledModule(string key, out string canonicalId, out string typeName)
        {
            canonicalId = string.Empty;
            typeName = string.Empty;

            if (_localModulesAssembly == null)
            {
                return false;
            }

            var moduleIdKey = NormalizeModuleIdKey(key);
            var map = GetCompiledModuleTypeMap();
            if (TryResolveFromMap(map, moduleIdKey, out canonicalId, out typeName))
            {
                return true;
            }

            var legacyModuleId = ModuleName.GetModuleIdFromSpecifier(key);
            var moduleTypeNameCandidates = new[]
            {
                $"Modules.{legacyModuleId}",
                $"Scripts.{legacyModuleId}",
            };

            foreach (var candidate in moduleTypeNameCandidates)
            {
                var t = _localModulesAssembly.GetType(candidate);
                if (t != null)
                {
                    canonicalId = legacyModuleId;
                    typeName = candidate;
                    return true;
                }
            }

            return false;
        }

        private object? RequireCompiledModule(string canonicalId, string typeName, string requestKey, Module? parentModuleOverride = null, bool asMain = false)
        {
            if (_localModulesAssembly == null)
                throw new ReferenceError($"Cannot require compiled module '{requestKey}': no local modules assembly provided");

            var cacheKey = "compiled:" + canonicalId;
            if (_instances.TryGetValue(cacheKey, out var existing))
            {
                if (asMain && _modules.TryGetValue(cacheKey, out var cachedMainModule))
                {
                    _mainModule = cachedMainModule;
                }

                if (_modules.TryGetValue(cacheKey, out var existingModule))
                {
                    if (existingModule.EvaluationError is { } evaluationError)
                        ExceptionDispatchInfo.Throw(evaluationError);
                    var parentModuleForCache = parentModuleOverride ?? _currentParentModule;
                    if (parentModuleForCache != null
                        && !asMain
                        && !ReferenceEquals(parentModuleForCache, existingModule))
                    {
                        parentModuleForCache.AddChild(existingModule);
                    }

                    return existingModule.exports;
                }

                return existing;
            }

            var localType = _localModulesAssembly.GetType(typeName);
            if (localType == null)
            {
                throw new ReferenceError($"Cannot find compiled module type '{typeName}' in assembly");
            }

            var parentModule = parentModuleOverride ?? _currentParentModule;

            var moduleRequireTarget = new RequireFunctionTarget(
                this,
                canonicalId);
            var moduleRequire = moduleRequireTarget.Require;

            var moduleFilename = GetCompiledModuleFilename(canonicalId);
            RuntimeServices.RegisterModuleRequire(canonicalId, moduleRequire);
            if (!string.Equals(moduleFilename, canonicalId, StringComparison.OrdinalIgnoreCase))
            {
                RuntimeServices.RegisterModuleRequire(moduleFilename, moduleRequire);
            }

            var dirName = Path.GetDirectoryName(moduleFilename) ?? string.Empty;
            var module = new Module(canonicalId, moduleFilename, asMain ? null : parentModule, moduleRequire);
            if (asMain)
            {
                _mainModule = module;
            }
            if (_mainModule != null)
            {
                moduleRequireTarget.SetMainModule(_mainModule);
            }

            _modules[cacheKey] = module;
            _instances[cacheKey] = module.exports ?? new object();

            if (parentModule != null && !asMain)
            {
                parentModule.AddChild(module);
            }

            var entryPointCandidates = new[] { "__js_module_init__", "Main" };
            MethodInfo? moduleEntryPoint = null;
            foreach (var candidate in entryPointCandidates)
            {
                moduleEntryPoint = localType.GetMethod(candidate, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                if (moduleEntryPoint != null)
                    break;
            }

            if (moduleEntryPoint == null)
                throw new TypeError($"Compiled module '{typeName}' does not have a static __js_module_init__ (or legacy Main) method");

            var moduleDelegate = (ModuleMainDelegate)Delegate.CreateDelegate(typeof(ModuleMainDelegate), moduleEntryPoint);

            var previousContext = ModuleContext.CreateModuleContext();
            var previousDir = previousContext.__dirname;
            var previousFile = previousContext.__filename;

            _currentParentModule = module;
            try
            {
                if (asMain)
                {
                    ModuleContext.SetModuleContext(dirName, moduleFilename);
                }
                if (!TryExecuteNativeModule(module,
                    () => moduleDelegate(module.exports, moduleRequire, module, moduleFilename, dirName)))
                    moduleDelegate(module.exports, moduleRequire, module, moduleFilename, dirName);
                if (asMain)
                    Promise.AwaitTopLevel(module.EvaluationPromise);
            }
            catch (Exception exception) when (exception is not ScriptProcessExitException)
            {
                if (ESM.EsModuleLinker.HasModuleRecord(module.exports))
                    module.EvaluationError = exception;
                throw;
            }
            finally
            {
                if (asMain)
                {
                    ModuleContext.SetModuleContext(previousDir, previousFile);
                }
                _currentParentModule = parentModule;
                if (module.EvaluationError is null && module.EvaluationPromise is null)
                    module.MarkLoaded();
            }

            _instances[cacheKey] = module.exports!;
            return module.exports;
        }

        private string GetCompiledModuleFilename(string canonicalId)
        {
            var normalizedId = Normalize(canonicalId);
            if (string.IsNullOrWhiteSpace(normalizedId))
            {
                return canonicalId;
            }

            if (Path.IsPathRooted(normalizedId))
            {
                return Path.GetFullPath(normalizedId);
            }

            var mainFilename = _mainModule?.filename;
            var baseDirectory = string.IsNullOrWhiteSpace(mainFilename)
                ? Path.GetFullPath(".")
                : Path.GetDirectoryName(Path.GetFullPath(mainFilename)) ?? Path.GetFullPath(".");

            var relativePath = normalizedId.Replace('/', Path.DirectorySeparatorChar);
            return Path.GetFullPath(Path.Combine(baseDirectory, relativePath));
        }

        private static string NormalizeModuleIdKey(string keyOrId)
        {
            var s = Normalize(keyOrId);

            // Local module IDs in the manifest do not include a leading './'.
            if (s.StartsWith("./", StringComparison.Ordinal))
            {
                s = s.Substring(2);
            }

            if (s.StartsWith("/", StringComparison.Ordinal))
            {
                s = s.Substring(1);
            }

            if (s.EndsWith(".js", StringComparison.OrdinalIgnoreCase)
                || s.EndsWith(".mjs", StringComparison.OrdinalIgnoreCase)
                || s.EndsWith(".cjs", StringComparison.OrdinalIgnoreCase))
            {
                s = Path.ChangeExtension(s.Replace('/', Path.DirectorySeparatorChar), null) ?? s;
                s = s.Replace('\\', '/');
            }

            return s;
        }

        private static bool TryResolveFromMap(Dictionary<string, (string CanonicalId, string TypeName)> map, string moduleIdKey, out string canonicalId, out string typeName)
        {
            canonicalId = string.Empty;
            typeName = string.Empty;

            // Minimal probing at the module-id level (not filesystem):
            //   id, id/index
            // Note: map keys are stored without ".js" extension.
            var candidates = new[] { moduleIdKey, moduleIdKey + "/index" };

            foreach (var c in candidates)
            {
                if (map.TryGetValue(c, out var mapped))
                {
                    canonicalId = mapped.CanonicalId;
                    typeName = mapped.TypeName;
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Requires a Node.js built-in module.
        /// </summary>
        private object? RequireNodeModule(string key, string specifier)
        {
            if (string.Equals(key, "util/types", StringComparison.OrdinalIgnoreCase))
            {
                var util = RequireNodeModule("util", "util")
                    ?? throw new TypeError("Failed to resolve the Node 'util' module.");
                var types = JavaScriptRuntime.ObjectRuntime.GetProperty(util, "types")
                    ?? throw new TypeError("The Node 'util' module does not expose 'types'.");
                _instances[key] = types;
                return types;
            }

            if (!_registry.TryGetValue(key, out var type))
            {
                if (_notFound.Contains(key))
                    throw new ReferenceError($"Cannot find module '{specifier}'");

                type = FindModuleType(key);
                if (type == null)
                {
                    _notFound.Add(key);
                    throw new ReferenceError($"Cannot find module '{specifier}'");
                }

                _registry[key] = type;
            }

            var instance = GlobalThis.ServiceProvider?.Resolve(type)
                ?? Activator.CreateInstance(type)
                ?? throw new TypeError($"Failed to create module instance for '{key}'");
            _instances[key] = instance;
            return instance;
        }

        private static string Normalize(string s)
        {
            var trimmed = s.Trim();
            trimmed = trimmed.Replace('\\', '/');
            // Accept both 'node:fs' and 'fs' by stripping optional node: prefix
            if (trimmed.StartsWith("node:", StringComparison.OrdinalIgnoreCase))
                trimmed = trimmed.Substring("node:".Length);
            return trimmed;
        }

        private static bool IsNodeBuiltinSpecifier(string specifier)
            => specifier.Trim().StartsWith("node:", StringComparison.OrdinalIgnoreCase);

        private static string ResolveLocalSpecifier(string parentModuleFilename, string requestedSpecifier)
        {
            var request = Normalize(requestedSpecifier);

            // Absolute local import: treat as already rooted.
            if (request.StartsWith("/", StringComparison.Ordinal))
            {
                return request;
            }

            // Only resolve truly relative specifiers against parent module.
            if (!request.StartsWith("./", StringComparison.Ordinal) && !request.StartsWith("../", StringComparison.Ordinal))
            {
                return request;
            }

            var parent = Normalize(parentModuleFilename);

            // Use forward-slash path semantics for module ids.
            var parentDir = GetDirectoryNameForwardSlash(parent);

            // Combine and normalize dot segments.
            var combined = string.IsNullOrEmpty(parentDir)
                ? request
                : $"{parentDir}/{request}";

            var normalized = NormalizeDotSegments(combined);

            // Ensure local module specifier stays local.
            return normalized.StartsWith("./", StringComparison.Ordinal) || normalized.StartsWith("../", StringComparison.Ordinal) || normalized.StartsWith("/", StringComparison.Ordinal)
                ? normalized
                : $"./{normalized}";
        }

        private static string GetDirectoryNameForwardSlash(string path)
        {
            var p = Normalize(path);

            var lastSlash = p.LastIndexOf('/');
            if (lastSlash < 0)
            {
                return string.Empty;
            }

            return p.Substring(0, lastSlash);
        }

        private static string NormalizeDotSegments(string path)
        {
            var p = Normalize(path);

            // Preserve a leading '/' if present.
            var isAbsolute = p.StartsWith("/", StringComparison.Ordinal);

            var parts = p.Split('/', StringSplitOptions.RemoveEmptyEntries);
            var stack = new List<string>(parts.Length);

            foreach (var part in parts)
            {
                if (part == ".")
                {
                    continue;
                }

                if (part == "..")
                {
                    if (stack.Count > 0)
                    {
                        stack.RemoveAt(stack.Count - 1);
                    }
                    continue;
                }

                stack.Add(part);
            }

            var joined = string.Join('/', stack);
            if (isAbsolute)
            {
                return "/" + joined;
            }

            return joined;
        }
    }
}
