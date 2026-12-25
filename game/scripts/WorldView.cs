using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>Vẽ nền, tài nguyên, công trình và đống hàng bằng ô màu. Chỉ đọc trạng thái, có thay đổi thì vẽ lại.</summary>
public partial class WorldView : Node2D
{
    /// <summary>Chỗ duy nhất đổi ô sang pixel.</summary>
    public const int TilePx = 16;

    private const int DoorWidth = 8, DoorHeight = 10;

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
        foreach (IGrouping<Tile, TrangThaiDong> piles in _sim.State.Dong.GroupBy(d => d.O)) DrawPiles(piles.Key, [.. piles]);
    }

    private void DrawBuilding(TrangThaiCongTrinh c)
    {
        CongTrinh def = _data.CongTrinh[c.Loai];
        Rect2 ground = new(c.O.X * TilePx, c.O.Y * TilePx, def.KichThuoc.Cols * TilePx, def.KichThuoc.Rows * TilePx);
        DrawRect(ground, new Color(_display.BuildingColor(c.Loai, def.Hinh[c.DemDaQua])!));

        // Cửa là ô nhỏ ở cạnh dưới của nền, ngay trên ô cửa.
        Tile door = def.DoorAt(c.O);
        DrawRect(new Rect2(door.X * TilePx + (TilePx - DoorWidth) / 2, door.Y * TilePx - DoorHeight, DoorWidth, DoorHeight),
            new Color(_display.MauTam["cua"]));
        if (c.Ton != null) DrawStock(ground, c.Ton);
    }

    /// <summary>Mỗi món một cột trên nền kho, theo thứ tự trong <c>mon.json</c>, cao theo lượng tồn.</summary>
    private void DrawStock(Rect2 ground, IReadOnlyDictionary<string, int> stock)
    {
        // Cột đứng ngay trên cửa, chừa 1 px ở trên và ở dưới, để cột cao nhất vẫn nằm gọn trong nền.
        float columnWidth = ground.Size.X / _data.Mon.Count;
        float blockHeight = (ground.Size.Y - DoorHeight - 2) / _data.CanBang.BacDong.Count;
        Vector2 foot = new(ground.Position.X, ground.End.Y - DoorHeight - 1);
        foreach (string item in _data.Mon.Keys)
        {
            for (int i = _data.CanBang.StackHeight(stock.GetValueOrDefault(item)); i > 0; i--)
                DrawRect(new Rect2(foot.X + 2, foot.Y - i * blockHeight, columnWidth - 4, blockHeight - 1), ItemColor(item));
            foot.X += columnWidth;
        }
    }

    /// <summary>Đống hàng trên đất là ô vuông lớn dần theo lượng. Nhiều đống trên một ô thì chia nhau bề ngang.</summary>
    private void DrawPiles(Tile t, IReadOnlyList<TrangThaiDong> piles)
    {
        float width = (float)TilePx / piles.Count;
        for (int i = 0; i < piles.Count; i++)
        {
            // Từ nửa bề ngang khi còn ít tới gần đầy khi đạt ngưỡng cao nhất.
            float size = width * (3 + 4f * _data.CanBang.StackHeight(piles[i].So) / _data.CanBang.BacDong.Count) / 8;
            Vector2 center = new((t.X * TilePx) + (i + 0.5f) * width, (t.Y + 0.5f) * TilePx);
            DrawRect(new Rect2(center - new Vector2(size, size) / 2, size, size), ItemColor(piles[i].Mon));
        }
    }

    private Color ItemColor(string item) => new(_display.MauTam[$"mon.{item}"]);
}
