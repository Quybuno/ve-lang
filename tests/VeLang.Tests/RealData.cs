namespace VeLang.Tests;

/// <summary>Đọc thẳng <c>game/data</c> và <c>docs</c> của repo, không cần Godot.</summary>
internal static class RealData
{
    public static readonly string RepoFolder = FindRepoFolder();

    /// <summary>Dữ liệu người chơi sẽ gặp. Kiểm thử luật thì dùng <see cref="TestWorld"/>.</summary>
    public static Dictionary<string, string> Files() => ReadFolder(Path.Combine(RepoFolder, "game"));

    /// <summary>Như <see cref="Files"/>, thêm các tệp thay thế của bản cùng chơi thử.</summary>
    public static Dictionary<string, string> TogetherFiles()
    {
        Dictionary<string, string> files = Files();
        string root = Path.Combine(RepoFolder, "game", "data_cung_choi");
        foreach (string f in Directory.EnumerateFiles(root, "*.json", SearchOption.AllDirectories)) files[$"data/{Path.GetRelativePath(root, f).Replace('\\', '/')}"] = File.ReadAllText(f);
        return files;
    }

    /// <summary>Mọi tệp JSON trong thư mục <c>data</c> nằm dưới một thư mục.</summary>
    public static Dictionary<string, string> ReadFolder(string root) =>
        Directory.EnumerateFiles(Path.Combine(root, "data"), "*.json", SearchOption.AllDirectories)
            .ToDictionary(f => Path.GetRelativePath(root, f).Replace('\\', '/'), File.ReadAllText);

    private static string FindRepoFolder()
    {
        for (DirectoryInfo? d = new(AppContext.BaseDirectory); d != null; d = d.Parent)
            if (File.Exists(Path.Combine(d.FullName, "VeLang.sln"))) return d.FullName;
        throw new DirectoryNotFoundException("Không tìm thấy VeLang.sln phía trên thư mục kiểm thử.");
    }
}
