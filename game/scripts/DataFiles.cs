using System.Collections.Generic;
using Godot;

namespace VeLang.Game;

/// <summary>
/// Đọc mọi tệp JSON trong <c>res://data</c>. Khóa là đường dẫn như <c>data/cay/ngo.json</c>. Bản cùng chơi có thêm
/// <c>res://data_cung_choi</c>: tệp nào có ở đó thì thay cho tệp cùng tên, ví dụ bản đồ rộng hơn cho hai mươi mốt người.
/// </summary>
public static class DataFiles
{
    public static Dictionary<string, string> ReadAll(bool together)
    {
        Dictionary<string, string> files = [];
        ReadFolder("data", "data", files);
        if (together) ReadFolder("data_cung_choi", "data", files);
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
