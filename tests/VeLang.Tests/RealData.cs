namespace VeLang.Tests;

/// <summary>Đọc thẳng <c>game/data</c> và <c>docs</c> của repo, không cần Godot.</summary>
internal static class RealData
{
    public static readonly string RepoFolder = FindRepoFolder();

    /// <summary>
    /// Dữ liệu game, nhưng với bản đồ làng gốc 40 × 38 ở <c>tools/ban_do/lang_goc</c> thay cho bản đồ rộng: kiểm thử luật
    /// đi lại ít hơn nên chạy nhanh và đo được từng việc. Kiểm thử luật cơ bản thì dùng <see cref="TestWorld"/>.
    /// </summary>
    public static Dictionary<string, string> Files()
    {
        Dictionary<string, string> files = TogetherFiles();
        foreach (string f in Directory.EnumerateFiles(Path.Combine(RepoFolder, "tools", "ban_do", "lang_goc"), "*.json"))
            files[$"data/ban_do/{Path.GetFileName(f)}"] = File.ReadAllText(f);
        // Làng gốc có nhà sẵn, ngủ ngay ở cửa. Bên trong nhà chỉ có ở bản chơi thật.
        files.Remove("data/ban_do/nha_minh.json");
        // Phố chợ cũng vậy, có bài kiểm thử riêng.
        files.Remove("data/ban_do/pho_cho.json");
        files.Remove("data/pho_cho.json");
        // Chuyện cái sạp không người có dấu nằm ở phố.
        files["data/mach_chuyen.json"] = System.Text.RegularExpressions.Regex.Replace(files["data/mach_chuyen.json"], "\\{\\s*\"id\": \"sap_vang\"[\\s\\S]*?\\n  \\},\\s*", "");
        // Áo bông chỉ mua được ở phố.
        files["data/cong_cu.json"] = System.Text.RegularExpressions.Regex.Replace(files["data/cong_cu.json"], ",\\s*\\{\"id\": \"ao_bong\"[^}]*\\}", "");
        // Cung sừng cũng chỉ mua được ở phố; cả dòng của nó trong tệp.
        files["data/cong_cu.json"] = System.Text.RegularExpressions.Regex.Replace(files["data/cong_cu.json"], "\n\\s*\\{\"id\": \"cung_sung\".*", "");
        // Mạ nếp chỉ mua được ở phố, không có phố thì không có cây lúa nếp.
        files.Remove("data/cay/lua_nep.json");
        // Luật làng tự sống có bài kiểm thử riêng trên đúng dữ liệu người chơi gặp; các bài khác chạy không có nó.
        // Cắt đúng một khóa, giữ nguyên cách viết của tệp vì nhiều bài sửa dữ liệu bằng cách thay chữ.
        files["data/can_bang.json"] = System.Text.RegularExpressions.Regex.Replace(files["data/can_bang.json"], ",\\s*\"lang_song\":\\s*\\{[^}]*\\}", "");
        return files;
    }

    /// <summary>Đúng dữ liệu người chơi gặp: bản đồ rộng, có người chơi máy.</summary>
    public static Dictionary<string, string> TogetherFiles() => ReadFolder(Path.Combine(RepoFolder, "game"));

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
