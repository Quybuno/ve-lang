namespace VeLang.Tests;

/// <summary>Đọc thẳng <c>game/data</c> và <c>docs</c> của repo, không cần Godot.</summary>
internal static class RealData
{
    public static readonly string RepoFolder = FindRepoFolder();
    private static readonly string GameFolder = Path.Combine(RepoFolder, "game");

    public static Dictionary<string, string> Files() =>
        Directory.EnumerateFiles(Path.Combine(GameFolder, "data"), "*.json", SearchOption.AllDirectories)
            .ToDictionary(f => Path.GetRelativePath(GameFolder, f).Replace('\\', '/'), File.ReadAllText);

    private static string FindRepoFolder()
    {
        for (DirectoryInfo? d = new(AppContext.BaseDirectory); d != null; d = d.Parent)
            if (File.Exists(Path.Combine(d.FullName, "VeLang.sln"))) return d.FullName;
        throw new DirectoryNotFoundException("Không tìm thấy VeLang.sln phía trên thư mục kiểm thử.");
    }
}
