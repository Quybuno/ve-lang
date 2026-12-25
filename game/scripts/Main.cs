using System.Collections.Generic;
using Godot;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>Cảnh gốc. Hiện chỉ nạp và kiểm dữ liệu; bản đồ và nhân vật thêm từ T2.</summary>
public partial class Main : Node2D
{
    public override void _Ready()
    {
        Dictionary<string, string> files = DataFiles.ReadAll();
        try
        {
            GameData data = GameData.Load(files);
            DisplayData.Load(files, data);
            GD.Print($"Về Làng: đã nạp {files.Count} tệp dữ liệu");
        }
        catch (DataException e)
        {
            GD.PrintErr($"Dữ liệu sai:\n{e.Message}");
            GetTree().Quit(1);
        }
    }
}
