using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>Vẽ nền, tài nguyên, ruộng, công trình, đống hàng và vật nuôi bằng ô màu. Chỉ đọc trạng thái, có thay đổi thì vẽ lại.</summary>
public partial class WorldView : Node2D
{
    /// <summary>Chỗ duy nhất đổi ô sang pixel.</summary>
    public const int TilePx = 16;

    /// <summary>Thuyền đậu bên phải bến, tính bằng ô.</summary>
    private const int BoatWidth = 5, BoatHeight = 2;

    private const int DoorWidth = 8, DoorHeight = 10, WindowPx = 8, SproutPx = 4, RipePx = 11, AnimalPx = 6, RelicPx = 5;

    private GameData _data = null!;
    private DisplayData _display = null!;
    private ISimulation _sim = null!;
    private bool _evening;

    /// <summary>Công trình đang được nhấc lên để dời thì vẽ mờ ở chỗ cũ.</summary>
    public int? LiftedId
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            QueueRedraw();
        }
    }

    public void Setup(GameData data, DisplayData display, ISimulation sim)
    {
        (_data, _display, _sim) = (data, display, sim);
        QueueRedraw();
    }

    /// <summary>Tới giờ lên đèn thì vẽ lại, dù chưa có gì trong làng thay đổi.</summary>
    public override void _Process(double delta)
    {
        if (_sim == null) return;
        bool evening = _data.CanBang.TimeAt(_sim.State.BuocTrongNgay) >= _data.CanBang.GioLenDen;
        if (evening == _evening) return;
        _evening = evening;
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
                DrawRect(new Rect2(x * TilePx, y * TilePx, TilePx, TilePx), Color(id));
            }
        }
        if (_sim.BoatIsHere && _data.BanDo[_sim.Region.BanDo].BenDo is { } pier) DrawRect(new Rect2((pier.X + 1) * TilePx, (pier.Y - 1) * TilePx, BoatWidth * TilePx, BoatHeight * TilePx), Color("thuyen"));
        foreach (Ruin ruin in map.Ruins) DrawRuin(ruin);
        foreach (TrangThaiRuong crop in _sim.Region.Ruong) DrawCrop(crop);
        foreach (TrangThaiCongTrinh c in _sim.Region.CongTrinh) DrawBuilding(c);
        foreach ((string person, Tile seat) in _data.BanDo[_sim.Region.BanDo].ChoNghi) DrawRelics(person, seat);
        foreach (IGrouping<Tile, TrangThaiDong> piles in _sim.Region.Dong.GroupBy(d => d.O)) DrawPiles(piles.Key, [.. piles]);
        foreach (IGrouping<int, TrangThaiVatNuoi> animals in _sim.Region.VatNuoi.GroupBy(a => a.Chuong)) DrawAnimals(animals.Key, [.. animals]);
    }

    /// <summary>Cây to dần theo số đêm đã lớn, chín thì mang màu của món thu được. Ô tưới rồi có nền sẫm.</summary>
    private void DrawCrop(TrangThaiRuong crop)
    {
        Vector2 corner = new Vector2(crop.O.X, crop.O.Y) * TilePx;
        if ((crop.DaTuoi || _sim.IsRaining) && !_sim.Map.GroundAt(crop.O).Ngap) DrawRect(new Rect2(corner, TilePx, TilePx), Color("ruong_uot"));
        Cay def = _data.Cay[crop.Cay];
        int nights = def.SoDemChin;
        float size = SproutPx + (RipePx - SproutPx) * Mathf.Min(1f, (float)crop.Lon / nights);
        DrawSquare(corner + new Vector2(TilePx, TilePx) / 2, size, crop.Lon >= nights ? ItemColor(def.Ra.Keys.First()) : Color("cay_non"));
    }

    /// <summary>Dọn tới đâu thì lớp dưới lộ ra tới đó, từng ô một, để nhìn là biết còn bao nhiêu.</summary>
    private void DrawRuin(Ruin ruin)
    {
        Tile[] ground = [.. ruin.Def.FootprintAt(ruin.O)];
        int cleared = ground.Length * (ruin.Layer.Nhat - ruin.HitsLeft) / ruin.Layer.Nhat;
        for (int i = 0; i < ground.Length; i++)
        {
            int layer = i < cleared ? ruin.Lop + 1 : ruin.Lop;
            if (layer < ruin.Def.Lop.Count) DrawRect(new Rect2(ground[i].X * TilePx, ground[i].Y * TilePx, TilePx, TilePx), Color($"lop.{ruin.Def.Lop[layer].Id}"));
        }
    }

    private void DrawBuilding(TrangThaiCongTrinh c)
    {
        CongTrinh def = _data.CongTrinh[c.Loai];
        Rect2 ground = new(c.O.X * TilePx, c.O.Y * TilePx, def.KichThuoc.Cols * TilePx, def.KichThuoc.Rows * TilePx);
        float alpha = c.Id == LiftedId ? 0.35f : 1;
        DrawRect(ground, new Color(new Color(_display.BuildingColor(c.Loai, def.Hinh[c.DemDaQua])!), alpha));
        if (def.Cua != null) DrawRect(DoorRect(def, c.O), new Color(Color("cua"), alpha));
        if (_evening && IsLivedIn(c, def)) DrawRect(WindowRect(def, ground), new Color(Color("cua_so_sang"), alpha));
        if (c.Ton != null) DrawStock(ground, def.Kho!, c.Ton);
    }

    /// <summary>Nhà mình, hoặc nhà đã có hộ dọn về.</summary>
    private bool IsLivedIn(TrangThaiCongTrinh c, CongTrinh def) => def.ChoNgu || _sim.Region.DanLang.Any(v => v.Nha == c.Id);

    /// <summary>Cửa sổ ngang hàng với cửa, ở cột ngoài cùng phía xa cửa hơn.</summary>
    private static Rect2 WindowRect(CongTrinh def, Rect2 ground)
    {
        int column = def.Cua * 2 < def.KichThuoc.Cols ? def.KichThuoc.Cols - 1 : 0;
        Vector2 corner = new(ground.Position.X + column * TilePx, ground.End.Y - TilePx);
        return new Rect2(corner + new Vector2(TilePx - WindowPx, TilePx - WindowPx) / 2, WindowPx, WindowPx);
    }

    /// <summary>Cửa là ô nhỏ ở cạnh dưới của nền, ngay trên ô cửa. Chỉ gọi khi có cửa.</summary>
    public static Rect2 DoorRect(CongTrinh def, Tile origin)
    {
        Tile door = def.DoorAt(origin);
        return new Rect2(door.X * TilePx + (TilePx - DoorWidth) / 2, door.Y * TilePx - DoorHeight, DoorWidth, DoorHeight);
    }

    /// <summary>Mỗi món kho này nhận được một cột trên nền kho, theo thứ tự trong <c>mon.json</c>, cao theo lượng tồn.</summary>
    private void DrawStock(Rect2 ground, Kho def, IReadOnlyDictionary<string, int> stock)
    {
        // Cột đứng ngay trên cửa, chừa 1 px ở trên và ở dưới, để cột cao nhất vẫn nằm gọn trong nền.
        string[] items = [.. _data.Mon.Values.Where(m => def.Loai.Contains(m.Loai)).Select(m => m.Id)];
        float columnWidth = ground.Size.X / items.Length;
        float blockHeight = (ground.Size.Y - DoorHeight - 2) / _data.CanBang.BacDong.Count;
        Vector2 foot = new(ground.Position.X, ground.End.Y - DoorHeight - 1);
        foreach (string item in items)
        {
            for (int i = _data.CanBang.StackHeight(stock.GetValueOrDefault(item)); i > 0; i--)
                DrawRect(new Rect2(foot.X + 1, foot.Y - i * blockHeight, columnWidth - 2, blockHeight - 1), ItemColor(item));
            foot.X += columnWidth;
        }
    }

    /// <summary>Đồ cũ đã đưa cho ai thì người đó bày ngay bên trái chỗ ngồi, để lần nào đi qua cũng thấy.</summary>
    private void DrawRelics(string person, Tile seat)
    {
        string[] given = [.. _sim.State.DoCuDaTrao.Where(item => _data.DanLang[person].NhanDoCu?.Contains(item) == true)];
        for (int i = 0; i < given.Length; i++)
            DrawSquare(new Vector2(seat.X * TilePx - RelicPx, seat.Y * TilePx + RelicPx / 2f + i * (RelicPx + 1)), RelicPx, ItemColor(given[i]));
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
            DrawSquare(center, size, ItemColor(piles[i].Mon));
        }
    }

    /// <summary>Con chưa ăn ra đứng trước chuồng chờ, con ăn rồi ở trong chuồng. Nhìn từ xa là biết đã cho ăn chưa.</summary>
    private void DrawAnimals(int coopId, IReadOnlyList<TrangThaiVatNuoi> animals)
    {
        TrangThaiCongTrinh coop = _sim.Region.CongTrinh.First(c => c.Id == coopId);
        CongTrinh def = _data.CongTrinh[coop.Loai];
        float width = (float)def.KichThuoc.Cols * TilePx / def.Nuoi!.Values.Sum();
        for (int i = 0; i < animals.Count; i++)
        {
            float row = animals[i].DaAn ? 0.5f : def.KichThuoc.Rows + 0.5f;
            Vector2 center = new(coop.O.X * TilePx + (i + 0.5f) * width, (coop.O.Y + row) * TilePx);
            DrawSquare(center, AnimalPx, Color(animals[i].Loai));
        }
    }

    private void DrawSquare(Vector2 center, float size, Color color) => DrawRect(new Rect2(center - new Vector2(size, size) / 2, size, size), color);

    private Color Color(string key) => new(_display.MauTam[key]);

    private Color ItemColor(string item) => Color($"mon.{item}");
}
