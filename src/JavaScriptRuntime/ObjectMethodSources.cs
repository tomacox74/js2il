using System.Reflection;
using System.Runtime.CompilerServices;

namespace JavaScriptRuntime;

internal static class ObjectMethodSources
{
    private static readonly ConditionalWeakTable<Assembly, Dictionary<int, string>> Sources = new();

    internal static string? GetSource(Type functionType)
    {
        var assembly = functionType.Assembly;
        return !assembly.IsDynamic
            && Sources.GetValue(assembly, ReadSources).TryGetValue(functionType.MetadataToken, out var source)
                ? source
                : null;
    }

    private static Dictionary<int, string> ReadSources(Assembly assembly)
    {
        var sources = new Dictionary<int, string>();
        using var stream = assembly.GetManifestResourceStream("Jroc.ObjectMethodSources.v1");
        if (stream == null)
        {
            return sources;
        }

        // TypeDef tokens and length-prefixed UTF-16 keep the original code units intact.
        using var reader = new BinaryReader(stream);
        while (stream.Position < stream.Length)
        {
            var typeToken = reader.ReadInt32();
            var length = reader.ReadInt32();
            sources.Add(typeToken, string.Create(length, reader, static (characters, input) =>
            {
                for (var index = 0; index < characters.Length; index++)
                {
                    characters[index] = (char)input.ReadUInt16();
                }
            }));
        }

        return sources;
    }
}
