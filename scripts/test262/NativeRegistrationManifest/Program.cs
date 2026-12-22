using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

if (args.Length != 2)
{
    Console.Error.WriteLine("Usage: NativeRegistrationManifest <native suite root> <manifest output>");
    return 1;
}

var root = Path.GetFullPath(args[0]);
var registrations = new List<object>();
var failures = new List<string>();
foreach (var file in Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
{
    var source = Path.GetRelativePath(root, file).Replace('\\', '/');
    var parts = source.Split('/');
    // Suite-level and Integration tests exercise the harness, not upstream fixtures.
    if (source == "Test262FolderAssemblyCacheTests.cs" || parts[0] == "Integration" || parts.Contains("bin") || parts.Contains("obj"))
        continue;

    var tree = CSharpSyntaxTree.ParseText(File.ReadAllText(file), path: source);
    failures.AddRange(tree.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).Select(d => d.ToString()));
    foreach (var method in tree.GetRoot().DescendantNodes().OfType<MethodDeclarationSyntax>())
    {
        var fact = method.AttributeLists.SelectMany(list => list.Attributes).FirstOrDefault(
            attribute => attribute.Name.GetLastToken().ValueText is "Fact" or "FactAttribute" or "Theory" or "TheoryAttribute");
        if (fact is null)
            continue;

        var skipped = fact.ArgumentList?.Arguments.Any(argument =>
            argument.NameEquals?.Name.Identifier.ValueText == "Skip"
            && !argument.Expression.IsKind(SyntaxKind.NullLiteralExpression)) == true;
        var invocations = method.DescendantNodes().OfType<InvocationExpressionSyntax>().Where(
            call => call.Expression.GetLastToken().ValueText is "ExecutionTestFromFile" or "ExecutionTest" or "CompilationFailureTest").ToArray();
        if (invocations.Length == 0)
        {
            // This harness smoke test reruns fixtures already registered by Array facts.
            if (source != "built-ins/Array/InMemoryExecutionTests.cs"
                || method.Identifier.ValueText != "InMemoryExecution_UnloadsCollectibleContexts")
                failures.Add($"{source}:{method.Identifier.ValueText}: unclassified native xUnit test");
            continue;
        }

        foreach (var call in invocations)
        {
            var arguments = call.ArgumentList.Arguments;
            if (arguments.Any(a => a.NameColon?.Name.Identifier.ValueText == "sourceFilePath"))
            {
                failures.Add($"{source}:{method.Identifier.ValueText}: explicit caller path needs a native registration mapping");
                continue;
            }
            var argument = arguments.FirstOrDefault(a => a.NameColon?.Name.Identifier.ValueText == "testName")
                ?? arguments.FirstOrDefault();
            if (argument?.Expression is LiteralExpressionSyntax literal && literal.IsKind(SyntaxKind.StringLiteralExpression))
                registrations.Add(new { source, name = literal.Token.ValueText, skipped });
            else
                failures.Add($"{source}:{method.Identifier.ValueText}: nonliteral native registration");
        }
    }
}

if (failures.Count != 0)
{
    foreach (var failure in failures)
        Console.Error.WriteLine(failure);
    return 1;
}

File.WriteAllText(args[1], JsonSerializer.Serialize(registrations));
return 0;
