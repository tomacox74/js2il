using Acornima;
using Acornima.Ast;
using Jroc.Utilities;

namespace Jroc.Services;

public class JavaScriptParser : IParser
{
    private const ExperimentalESFeatures SupportedExperimentalFeatures =
        ExperimentalESFeatures.Decorators
        | ExperimentalESFeatures.SourcePhaseImports
        | ExperimentalESFeatures.DeferImportEvaluation;
    private readonly Parser _scriptParser;
    private readonly Parser _topLevelAwaitParser;
    private readonly Parser _moduleParser;
    private readonly Parser _standardScriptParser;

    public JavaScriptParser()
    {
        _scriptParser = new Parser(CreateParserOptions(allowAwaitOutsideFunction: false));
        _topLevelAwaitParser = new Parser(CreateParserOptions(allowAwaitOutsideFunction: true));
        _moduleParser = new Parser(new ParserOptions
        {
            EcmaVersion = EcmaVersion.Latest,
            ExperimentalESFeatures = SupportedExperimentalFeatures,
            OnNode = CaptureObjectMethodSource
        });
        _standardScriptParser = new Parser(new ParserOptions
        {
            EcmaVersion = EcmaVersion.Latest,
            ExperimentalESFeatures = SupportedExperimentalFeatures,
            OnNode = CaptureObjectMethodSource
        });
    }

    private static ParserOptions CreateParserOptions(bool allowAwaitOutsideFunction)
    {
        return new ParserOptions
        {
            EcmaVersion = EcmaVersion.Latest,
            ExperimentalESFeatures = SupportedExperimentalFeatures,
            AllowReturnOutsideFunction = true,
            AllowImportExportEverywhere = true,
            AllowAwaitOutsideFunction = allowAwaitOutsideFunction,
            OnNode = CaptureObjectMethodSource
        };
    }

    private sealed record ObjectMethodSource(string Text);

    internal static string? GetObjectMethodSource(FunctionExpression function)
        => (function.UserData as ObjectMethodSource)?.Text;

    private static void CaptureObjectMethodSource(Node node, in OnNodeContext context)
    {
        if (node is ObjectProperty { Value: FunctionExpression function } property
            && (property.Method || property.Kind is PropertyKind.Get or PropertyKind.Set))
        {
            // The property span includes the method's key and modifiers, unlike the function span.
            function.UserData = new ObjectMethodSource(context.Input[property.Start..property.End]);
        }
    }

    public Acornima.Ast.Program ParseJavaScript(string source, string sourceFile)
    {
        try
        {
            return ClassAutoAccessorNormalizer.Normalize(_scriptParser.ParseScript(source, sourceFile));
        }
        catch (ParseErrorException ex)
        {
            try
            {
                return ClassAutoAccessorNormalizer.Normalize(_topLevelAwaitParser.ParseScript(source, sourceFile));
            }
            catch (ParseErrorException)
            {
                throw new Exception($"Failed to parse JavaScript: {ex.Message}", ex);
            }
        }
    }

    public Acornima.Ast.Program ParseJavaScriptModule(string source, string sourceFile)
    {
        try
        {
            return ClassAutoAccessorNormalizer.Normalize(_moduleParser.ParseModule(source, sourceFile));
        }
        catch (ParseErrorException ex)
        {
            throw new Exception($"Failed to parse JavaScript module: {ex.Message}", ex);
        }
    }

    public Acornima.Ast.Program ParseJavaScriptScript(string source, string sourceFile)
    {
        try
        {
            return ClassAutoAccessorNormalizer.Normalize(_standardScriptParser.ParseScript(source, sourceFile));
        }
        catch (ParseErrorException ex)
        {
            throw new Exception($"Failed to parse JavaScript: SyntaxError: {ex.Message}", ex);
        }
    }

    public void VisitAst(Acornima.Ast.Program ast, Action<Node> visitor)
    {
        var walker = new AstWalker();
        walker.Visit(ast, visitor);
    }
} 