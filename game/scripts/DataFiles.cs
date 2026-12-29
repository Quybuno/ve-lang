using System.Collections.Generic;
using Godot;

namespace VeLang.Game;

/// <summary>
/// Đọc mọi tệp JSON trong <c>res://data</c>. Khóa là đường dẫn như <c>data/cay/ngo.json</c>.
/// </summary>
public static class DataFiles
{
    /// <param name="replaying">Đang chiếu lại ván máy chơi, vốn ghi trên bản đồ làng gốc. Chỉ dùng khi chạy từ kho mã.</param>
    public static Dictionary<string, string> ReadAll(bool replaying)
    {
        Dictionary<string, string> files = [];
        ReadFolder("data", "data", files);
        string small = ProjectSettings.GlobalizePath("res://") + "../tools/ban_do/lang_goc";
        if (replaying && System.IO.Directory.Exists(small))
            foreach (string file in System.IO.Directory.GetFiles(small, "*.json"))
                files[$"data/ban_do/{System.IO.Path.GetFileName(file)}"] = System.IO.File.ReadAllText(file);
        return files;
    }

    private static void ReadFolder(string folder, string key, Dictionary<string, string> files)
    {
        foreach (string name in DirAccess.GetFilesAt($"res://{folder}"))
            if (name.EndsWith(".json"))
                files[$"{key}/{name}"] = FileAccess.GetFileAsString($"res://{folder}/{name}");
        foreach (string name in DirAccess.GetDirectoriesAt($"res://{folder}"))
            ReadFolder($"{folder}/{name}", $"{key}/{name}", files);
    }
}
