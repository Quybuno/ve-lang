using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Vẽ nền và những thứ nằm sát đất: ruộng, cỏ tranh, nền nhà hoang, thuyền. Có hình thật thì dùng, không thì vẽ ô màu.
/// Chỉ đọc trạng thái, có thay đổi thì vẽ lại. Thứ đứng cao là việc của <see cref="StandingView"/>.
/// </summary>
public partial class WorldView : Node2D
{
    /// <summary>Chỗ duy nhất đổi ô sang pixel.</summary>
    public const int TilePx = 16;

    /// <summary>Thuyền đậu bên phải bến, tính bằng ô.</summary>
    private const int BoatWidth = 5, BoatHeight = 2;

    /// <summary>Bộ ghép nền có 4 × 4 ô hình.</summary>
    private const int SheetSide = 4;

    private const int SproutPx = 4, RipePx = 11, RelicPx = 5;

    private GameData _data = null!;
    private DisplayData _display = null!;
    private Pictures _pictures = null!;
    private ISimulation? _sim;

    public void Setup(GameData data, DisplayData display, Pictures pictures, ISimulation sim)
    {
        (_data, _display, _pictures, _sim) = (data, display, pictures, sim);
        QueueRedraw();
    }

    /// <summary>Nền của một công trình khi ô trên trái là <paramref name="origin"/>.</summary>
    public static Rect2 GroundRect(CongTrinh def, Tile origin) =>
        new(origin.X * TilePx, origin.Y * TilePx, def.KichThuoc.Cols * TilePx, def.KichThuoc.Rows * TilePx);

    public override void _Draw()
    {
        if (_sim == null) return;
        VillageMap map = _sim.Map;
        Tile[] tiles = [.. new TileSize(map.Cols, map.Rows).TilesFrom(new Tile(0, 0))];
        // Bộ ghép lấn nửa ô sang bên cạnh, nên vẽ sau nền có hình và trước nền còn là ô màu.
        foreach (Tile t in tiles)
            if (_pictures.Find(map.GroundAt(t).Id) is { } picture && !IsSheet(picture)) DrawTile(t, map.GroundAt(t).Id);
        foreach (string id in _data.ODat.Keys)
            if (_pictures.Find(id) is { } sheet && IsSheet(sheet)) DrawJoined(map, id, sheet);
        foreach (Tile t in tiles)
            if (_pictures.Find(map.GroundAt(t).Id) == null) DrawTile(t, map.GroundAt(t).Id);
        foreach (Tile t in tiles)
            if (map.ResourceAt(t) is { Di: true } resource) DrawTile(t, resource.Id);

        if (_sim.BoatIsHere && _data.BanDo[_sim.Region.BanDo].BenDo is { } pier) DrawRect(new Rect2((pier.X + 1) * TilePx, (pier.Y - 1) * TilePx, BoatWidth * TilePx, BoatHeight * TilePx), Color("thuyen"));
        foreach (Ruin ruin in map.Ruins) DrawRuin(ruin);
        foreach (TrangThaiRuong crop in _sim.Region.Ruong) DrawCrop(crop);
        foreach ((string person, Tile seat) in _data.BanDo[_sim.Region.BanDo].ChoNghi) DrawRelics(person, seat);
    }

    private static bool IsSheet(Texture2D picture) => picture.GetWidth() == SheetSide * TilePx;

    private void DrawTile(Tile t, string id)
    {
        Vector2 corner = new Vector2(t.X, t.Y) * TilePx;
        if (_pictures.Find(id) is { } picture) DrawTexture(picture, corner);
        else DrawRect(new Rect2(corner, TilePx, TilePx), Color(id));
    }

    /// <summary>
    /// Bộ ghép một loại nền với cỏ: mỗi ô hình phủ lên chỗ bốn ô đất gặp nhau, chọn theo ô nào trong bốn ô là loại nền này.
    /// Số thứ tự của ô hình là tổng của 8 (trên trái), 4 (trên phải), 2 (dưới trái), 1 (dưới phải), xếp từ trái sang, từ trên xuống.
    /// </summary>
    private void DrawJoined(VillageMap map, string id, Texture2D sheet)
    {
        // Ngoài bản đồ thì coi như nền ở mép kéo dài ra.
        int Is(int x, int y) => map.GroundAt(new Tile(Mathf.Clamp(x, 0, map.Cols - 1), Mathf.Clamp(y, 0, map.Rows - 1))).Id == id ? 1 : 0;
        for (int y = 0; y <= map.Rows; y++)
        {
            for (int x = 0; x <= map.Cols; x++)
            {
                int index = 8 * Is(x - 1, y - 1) + 4 * Is(x, y - 1) + 2 * Is(x - 1, y) + Is(x, y);
                if (index == 0) continue;
                Vector2 corner = new Vector2(x - 0.5f, y - 0.5f) * TilePx;
                DrawTextureRectRegion(sheet, new Rect2(corner, TilePx, TilePx), new Rect2(index % SheetSide * TilePx, index / SheetSide * TilePx, TilePx, TilePx));
            }
        }
    }

    /// <summary>Cây to dần theo số đêm đã lớn, chín thì mang màu của món thu được. Ô tưới rồi có nền sẫm.</summary>
    private void DrawCrop(TrangThaiRuong crop)
    {
        Vector2 corner = new Vector2(crop.O.X, crop.O.Y) * TilePx;
        if ((crop.DaTuoi || _sim!.IsRaining) && !_sim!.Map.GroundAt(crop.O).Ngap) DrawRect(new Rect2(corner, TilePx, TilePx), Color("ruong_uot"));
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

    /// <summary>Đồ cũ đã đưa cho ai thì người đó bày ngay bên trái chỗ ngồi, để lần nào đi qua cũng thấy.</summary>
    private void DrawRelics(string person, Tile seat)
    {
        string[] given = [.. _sim!.State.DoCuDaTrao.Where(item => _data.DanLang[person].NhanDoCu?.Contains(item) == true)];
        for (int i = 0; i < given.Length; i++)
            DrawSquare(new Vector2(seat.X * TilePx - RelicPx, seat.Y * TilePx + RelicPx / 2f + i * (RelicPx + 1)), RelicPx, ItemColor(given[i]));
    }

    private void DrawSquare(Vector2 center, float size, Color color) => DrawRect(new Rect2(center - new Vector2(size, size) / 2, size, size), color);

    private Color Color(string key) => new(_display.MauTam[key]);

    private Color ItemColor(string item) => Color($"mon.{item}");
}
