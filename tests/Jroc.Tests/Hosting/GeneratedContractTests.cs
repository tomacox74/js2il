using System.Reflection;
using System.Runtime.Loader;
using System.Threading.Tasks;
using JavaScriptRuntime;
using Jroc.Services;
using Jroc.Tests;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Jroc.Tests.Hosting;

public class GeneratedContractTests
{
    private const string HostingJavaScriptResourcePrefix = "Jroc.Tests.Hosting.JavaScript.";

    [Fact]
    public void GeneratedContracts_Enable_LoadModule_NoArgs_And_InvokeMembers()
    {
        using var module = CompileAndLoadModuleAssemblyFromResource(
            rootModuleName: "hosting",
            scriptResourcePath: "Hosting_TypedExports.js");

        var contractType = module.Assembly.GetType(
            "hosting+Scripts+hosting+IExports",
            throwOnError: true)!;

        Assert.Equal("hosting", GetGeneratedModuleId(contractType));

        var loadNoArgs = typeof(Jroc.Runtime.JsEngine)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Single(m => m.Name == nameof(Jroc.Runtime.JsEngine.LoadModule)
                      && m.IsGenericMethodDefinition
                      && m.GetParameters().Length == 0);

        var exportsObj = loadNoArgs.MakeGenericMethod(contractType).Invoke(null, null);
        Assert.NotNull(exportsObj);

        using var exports = (IDisposable)exportsObj!;

        var version = (string)contractType.GetProperty("Version")!.GetValue(exportsObj)!;
        Assert.Equal("1.2.3", version);

        var add = contractType.GetMethod("Add")!;
        var sum = add.Invoke(exportsObj, new object?[] { 1.0, 2.0 });
        Assert.Equal(3.0, Convert.ToDouble(sum));

        // Exported class -> IJsConstructor<T> property + instance handle interface
        var counterCtor = contractType.GetProperty("Counter")!.GetValue(exportsObj);
        Assert.NotNull(counterCtor);

        var construct = counterCtor!.GetType().GetMethod("Construct")!;
        var counterObj = construct.Invoke(counterCtor, new object?[] { 10.0 });
        Assert.NotNull(counterObj);

        var counterType = module.Assembly.GetType("Jroc.hosting.ICounter", throwOnError: true)!;

        var addDelta = counterType.GetMethod("Add")!;
        var newValue = addDelta.Invoke(counterObj, new object?[] { 5.0 });
        Assert.Equal(15.0, Convert.ToDouble(newValue));

        var valueProp = counterType.GetProperty("Value");
        if (valueProp != null)
        {
            var current = valueProp.GetValue(counterObj);
            Assert.Equal(15.0, Convert.ToDouble(current));
        }
        else
        {
            var getValue = counterType.GetMethod("GetValue")!;
            var current = getValue.Invoke(counterObj, System.Array.Empty<object?>());
            Assert.Equal(15.0, Convert.ToDouble(current));
        }

        // Dispose the handle proxy and ensure it becomes unusable
        ((IDisposable)counterObj!).Dispose();
        var tie = Assert.Throws<TargetInvocationException>(() => addDelta.Invoke(counterObj, new object?[] { 1.0 }));
        Assert.IsType<ObjectDisposedException>(tie.InnerException);
    }

    [Fact]
    public async Task GeneratedContracts_PolymorphicAsyncExport_ProjectsAsTaskOfObject()
    {
        using var module = CompileAndLoadModuleAssemblyFromResource(
            rootModuleName: "hostingAsync",
            scriptResourcePath: "Hosting_TypedExports_Async.js");

        var contractType = module.Assembly
            .GetTypes()
            .Single(t => t.IsInterface
                      && GetGeneratedModuleId(t) == "hostingAsync");

        var addAsync = contractType.GetMethod("AddAsync", BindingFlags.Public | BindingFlags.Instance);
        Assert.NotNull(addAsync);
        Assert.Equal(typeof(Task<object>), addAsync!.ReturnType);

        var loadNoArgs = typeof(Jroc.Runtime.JsEngine)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Single(m => m.Name == nameof(Jroc.Runtime.JsEngine.LoadModule)
                      && m.IsGenericMethodDefinition
                      && m.GetParameters().Length == 0);

        var exportsObj = loadNoArgs.MakeGenericMethod(contractType).Invoke(null, null);
        Assert.NotNull(exportsObj);

        using var exports = (IDisposable)exportsObj!;

        var taskObj = addAsync.Invoke(exportsObj, new object?[] { 1.0, 2.0 });
        var task = Assert.IsType<Task<object>>(taskObj);

        var completed = await Task.WhenAny(task, Task.Delay(TimeSpan.FromSeconds(2)));
        Assert.Same(task, completed);

        Assert.Equal(3.0, Assert.IsType<double>(await task));

        var stringTask = Assert.IsType<Task<object>>(addAsync.Invoke(exportsObj, new object?[] { "value=", 2.0 }));
        Assert.Equal("value=2", Assert.IsType<string>(await stringTask.WaitAsync(TimeSpan.FromSeconds(2))));
    }

    [Fact]
    public void GeneratedContracts_StableReturnType_IsSurfacedInMethodSignature()
    {
        using var module = CompileAndLoadModuleAssemblyFromResource(
            rootModuleName: "stableTypes",
            scriptResourcePath: "Hosting_StableTypeInference.js");

        var contractType = module.Assembly
            .GetTypes()
            .Single(t => t.IsInterface
                      && GetGeneratedModuleId(t) == "stableTypes");

        // The return type of calculateSum should be double (not object) because
        // stable type inference knows `sum` is always a double even though the
        // AST-only heuristic would fall back to object for a local loop variable.
        var calculateSum = contractType.GetMethod("CalculateSum", BindingFlags.Public | BindingFlags.Instance);
        Assert.NotNull(calculateSum);
        Assert.Equal(typeof(double), calculateSum!.ReturnType);

        // Verify invocation still works end-to-end.
        var loadNoArgs = typeof(Jroc.Runtime.JsEngine)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Single(m => m.Name == nameof(Jroc.Runtime.JsEngine.LoadModule)
                      && m.IsGenericMethodDefinition
                      && m.GetParameters().Length == 0);

        var exportsObj = loadNoArgs.MakeGenericMethod(contractType).Invoke(null, null);
        Assert.NotNull(exportsObj);

        using var exports = (IDisposable)exportsObj!;

        var result = calculateSum.Invoke(exportsObj, new object?[] { 10.0 });
        Assert.Equal(55.0, Convert.ToDouble(result));
    }

    [Fact]
    public void GeneratedContracts_StableReturnType_ClassInstanceMethod_IsSurfacedInMethodSignature()
    {
        using var module = CompileAndLoadModuleAssemblyFromResource(
            rootModuleName: "stableClassTypes",
            scriptResourcePath: "Hosting_StableTypeInference_ClassMethod.js");

        var contractType = module.Assembly
            .GetTypes()
            .Single(t => t.IsInterface
                      && GetGeneratedModuleId(t) == "stableClassTypes");

        var classInterfaceType = module.Assembly.GetType("Jroc.stableClassTypes.ICounterSum", throwOnError: true)!;
        var calculateSum = classInterfaceType.GetMethod("CalculateSum", BindingFlags.Public | BindingFlags.Instance);
        Assert.NotNull(calculateSum);
        Assert.Equal(typeof(double), calculateSum!.ReturnType);

        var loadNoArgs = typeof(Jroc.Runtime.JsEngine)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Single(m => m.Name == nameof(Jroc.Runtime.JsEngine.LoadModule)
                      && m.IsGenericMethodDefinition
                      && m.GetParameters().Length == 0);

        var exportsObj = loadNoArgs.MakeGenericMethod(contractType).Invoke(null, null);
        Assert.NotNull(exportsObj);

        using var exports = (IDisposable)exportsObj!;

        var ctor = contractType.GetProperty("CounterSum")!.GetValue(exportsObj);
        Assert.NotNull(ctor);

        var construct = ctor!.GetType().GetMethod("Construct")!;
        var counter = construct.GetParameters().Length == 0
            ? construct.Invoke(ctor, System.Array.Empty<object?>())
            : construct.Invoke(ctor, new object?[] { System.Array.Empty<object?>() });
        Assert.NotNull(counter);

        var result = calculateSum.Invoke(counter, new object?[] { 10.0 });
        Assert.Equal(55.0, Convert.ToDouble(result));
    }

    private sealed class CompiledModuleAssembly : IDisposable
    {
        private readonly string _outputDir;
        private readonly string _uniqueAssemblyPath;
        private readonly AssemblyLoadContext _alc;

        public Assembly Assembly { get; }

        public CompiledModuleAssembly(string outputDir, string uniqueAssemblyPath, AssemblyLoadContext alc, Assembly assembly)
        {
            _outputDir = outputDir;
            _uniqueAssemblyPath = uniqueAssemblyPath;
            _alc = alc;
            Assembly = assembly;
        }

        public void Dispose()
        {
            if (_alc.IsCollectible)
            {
                _alc.Unload();
            }
            try { File.Delete(_uniqueAssemblyPath); } catch { }
            try { Directory.Delete(_outputDir, recursive: true); } catch { }
        }
    }

    private static string LoadHostingJavaScript(string resourcePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(resourcePath);

        var normalized = resourcePath.Trim().Replace('\\', '/');
        var resourceName = HostingJavaScriptResourcePrefix + normalized.Replace("/", ".");

        var assembly = typeof(GeneratedContractTests).Assembly;
        using var stream = assembly.GetManifestResourceStream(resourceName);
        if (stream == null)
        {
            var candidates = assembly.GetManifestResourceNames()
                .Where(n => n.StartsWith(HostingJavaScriptResourcePrefix, StringComparison.Ordinal))
                .Order(StringComparer.Ordinal)
                .ToArray();

            throw new InvalidOperationException(
                $"Could not find embedded resource '{resourceName}' for script '{resourcePath}'. " +
                $"Available Hosting JavaScript resources: {string.Join(", ", candidates)}");
        }

        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    private static string? GetGeneratedModuleId(Type contractType)
        => contractType
            .GetCustomAttributesData()
            .FirstOrDefault(attribute =>
                string.Equals(
                    attribute.AttributeType.FullName,
                    "Jroc.Generated.Metadata.JsModuleAttribute",
                    StringComparison.Ordinal)
                || string.Equals(
                    attribute.AttributeType.FullName,
                    typeof(Jroc.Runtime.JsModuleAttribute).FullName,
                    StringComparison.Ordinal))
            ?.ConstructorArguments
            .FirstOrDefault()
            .Value as string;

    private static CompiledModuleAssembly CompileAndLoadModuleAssemblyFromResource(string rootModuleName, string scriptResourcePath)
    {
        var outputDir = Path.Combine(Path.GetTempPath(), "Jroc.Tests", "GeneratedContracts", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        var js = LoadHostingJavaScript(scriptResourcePath);

        var filePath = Path.Combine(outputDir, rootModuleName + ".js");
        var mockFs = new MockFileSystem();
        mockFs.AddFile(filePath, js);

        var options = new CompilerOptions { OutputDirectory = outputDir, GenerateModuleExportContracts = true };
        var logger = new TestLogger();
        var sp = CompilerServices.BuildServiceProvider(options, mockFs, logger);
        var compiler = sp.GetRequiredService<Compiler>();

        Assert.True(compiler.Compile(filePath), logger.Errors);

        var compiledPath = Path.Combine(outputDir, rootModuleName + ".dll");
        Assert.True(File.Exists(compiledPath), $"Expected compiled output at '{compiledPath}'");

        var jsRuntimeAsm = typeof(EnvironmentProvider).Assembly;
        var uniquePath = Path.Combine(outputDir, rootModuleName + ".run-" + Guid.NewGuid().ToString("N") + ".dll");
        File.Copy(compiledPath, uniquePath, overwrite: true);

        var alc = new HostingTestAssemblyLoadContext(jsRuntimeAsm, outputDir);
        Assembly compiledAssembly;
        using (var stream = File.OpenRead(uniquePath))
        {
            compiledAssembly = alc.LoadFromStream(stream);
        }

        return new CompiledModuleAssembly(outputDir, uniquePath, alc, compiledAssembly);
    }

    private sealed class HostingTestAssemblyLoadContext : AssemblyLoadContext
    {
        private readonly Assembly _jsRuntimeAssembly;
        private readonly string _baseDirectory;

        public HostingTestAssemblyLoadContext(Assembly jsRuntimeAssembly, string baseDirectory)
            : base(isCollectible: false)
        {
            _jsRuntimeAssembly = jsRuntimeAssembly;
            _baseDirectory = baseDirectory;
        }

        protected override Assembly? Load(AssemblyName assemblyName)
        {
            if (string.Equals(assemblyName.Name, _jsRuntimeAssembly.GetName().Name, StringComparison.Ordinal))
            {
                return _jsRuntimeAssembly;
            }

            var candidatePath = Path.Combine(_baseDirectory, (assemblyName.Name ?? "") + ".dll");
            if (File.Exists(candidatePath))
            {
                return LoadFromAssemblyPath(candidatePath);
            }

            return null;
        }
    }
}
