namespace VeLang.Tests;

/// <summary>Đọc thẳng <c>game/data</c> của repo, không cần Godot.</summary>
internal static class RealData
{
    private static readonly string GameFolder = FindGameFolder();

    public static Dictionary<string, string> Files() =>
        Directory.EnumerateFiles(Path.Combine(GameFolder, "data"), "*.json", SearchOption.AllDirectories)
            .ToDictionary(f => Path.GetRelativePath(GameFolder, f).Replace('\\', '/'), File.ReadAllText);

    private static string FindGameFolder()
    {
        for (DirectoryInfo? d = new(AppContext.BaseDirectory); d != null; d = d.Parent)
            if (File.Exists(Path.Combine(d.FullName, "VeLang.sln"))) return Path.Combine(d.FullName, "game");
        throw new DirectoryNotFoundException("Không tìm thấy VeLang.sln phía trên thư mục kiểm thử.");
    }
}
