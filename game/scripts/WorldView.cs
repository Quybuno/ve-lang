using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>Vẽ nền, tài nguyên và công trình bằng ô màu. Chỉ đọc trạng thái.</summary>
public partial class WorldView : Node2D
{
    /// <summary>Chỗ duy nhất đổi ô sang pixel.</summary>
    public const int TilePx = 16;

    private GameData _data = null!;
    private DisplayData _display = null!;
    private ISimulation _sim = null!;

    public void Setup(GameData data, DisplayData display, ISimulation sim)
    {
        (_data, _display, _sim) = (data, display, sim);
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_sim == null) return;
        VillageMap map = _sim.Map;
        for (int y = 0; y < map.Rows; y++)
        {
            for (int x = 0; x < map.Cols; x++)
            {
                Tile t = new(x, y);
                string id = map.ResourceAt(t)?.Id ?? map.GroundAt(t).Id;
                DrawRect(new Rect2(x * TilePx, y * TilePx, TilePx, TilePx), new Color(_display.MauTam[id]));
            }
        }
        foreach (TrangThaiCongTrinh c in _sim.State.CongTrinh) DrawBuilding(c);
    }

    private void DrawBuilding(TrangThaiCongTrinh c)
    {
        CongTrinh def = _data.CongTrinh[c.Loai];
        Color color = new(_display.BuildingColor(c.Loai, def.Hinh[c.DemDaQua])!);
        DrawRect(new Rect2(c.O.X * TilePx, c.O.Y * TilePx, def.KichThuoc.Cols * TilePx, def.KichThuoc.Rows * TilePx), color);

        // Cửa là ô nhỏ ở cạnh dưới của nền, ngay trên ô cửa.
        const int doorWidth = 8, doorHeight = 10;
        Tile door = def.DoorAt(c.O);
        DrawRect(new Rect2(door.X * TilePx + (TilePx - doorWidth) / 2, door.Y * TilePx - doorHeight, doorWidth, doorHeight),
            new Color(_display.MauTam["cua"]));
    }
}
