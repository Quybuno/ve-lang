using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;

namespace VeLang.Tests;

/// <summary>Giữ ranh giới bốn lớp ở mục 2.1 của MILESTONE_1_PLAN.md, xét trên tệp dll đã biên dịch.</summary>
public class LayerTests
{
    [Theory]
    [InlineData("VeLang.Data", "Godot", "System.IO", "VeLang.Core", "VeLang.Persistence")]
    [InlineData("VeLang.Core", "Godot", "System.IO", "System.Threading", "System.Random", "System.DateTime",
        "System.DateTimeOffset", "System.TimeProvider", "System.Diagnostics.Stopwatch", "VeLang.Persistence")]
    [InlineData("VeLang.Persistence", "Godot")]
    public void Layer_does_not_use_forbidden_types(string assembly, params string[] forbidden)
    {
        string[] bad = [.. ReferencedTypes(assembly).Where(t => forbidden.Any(f => t == f || t.StartsWith(f + ".")))];
        Assert.Empty(bad);
    }

    private static List<string> ReferencedTypes(string assembly)
    {
        using var pe = new PEReader(File.OpenRead(Path.Combine(AppContext.BaseDirectory, assembly + ".dll")));
        MetadataReader md = pe.GetMetadataReader();
        return [.. md.TypeReferences.Select(md.GetTypeReference)
            .Select(t => $"{md.GetString(t.Namespace)}.{md.GetString(t.Name)}")];
    }
}
