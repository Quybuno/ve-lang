using Godot;

namespace VeLang.Game;

/// <summary>Cảnh gốc. T0 chỉ cần chạy được; bản đồ và nhân vật thêm từ T2.</summary>
public partial class Main : Node2D
{
    public override void _Ready() => GD.Print("Về Làng: cảnh chính đã chạy");
}
