using System.Collections.Generic;
using Godot;

namespace VeLang.Game;

/// <summary>Đọc mọi tệp JSON trong <c>res://data</c>. Khóa là đường dẫn như <c>data/cay/ngo.json</c>.</summary>
public static class DataFiles
{
    public static Dictionary<string, string> ReadAll()
    {
        Dictionary<string, string> files = [];
        ReadFolder("data", files);
        return files;
    }

    private static void ReadFolder(string folder, Dictionary<string, string> files)
    {
        foreach (string name in DirAccess.GetFilesAt($"res://{folder}"))
            if (name.EndsWith(".json"))
                files[$"{folder}/{name}"] = FileAccess.GetFileAsString($"res://{folder}/{name}");
        foreach (string name in DirAccess.GetDirectoriesAt($"res://{folder}"))
            ReadFolder($"{folder}/{name}", files);
    }
}
