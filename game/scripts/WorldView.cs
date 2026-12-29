using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Vẽ nền và những thứ nằm sát đất: ruộng, cỏ tranh, nền nhà hoang, đồ cũ đã bày. Có hình thật thì dùng, không thì vẽ ô màu.
/// Chỉ đọc trạng thái, chỗ nào đổi thì vẽ lại chỗ đó. Thứ đứng cao là việc của <see cref="StandingView"/>.
/// </summary>
public partial class WorldView : Node2D
{
    /// <summary>Chỗ duy nhất đổi ô sang pixel.</summary>
    public const int TilePx = 16;

    private const int SproutPx = 4, RipePx = 11, RelicPx = 5, RelicStep = 13;

    /// <summary>Cây cỏ nằm sát đất chia thành mảnh vuông chừng này ô, chặt một bụi thì chỉ vẽ lại một mảnh.</summary>
    private const int PatchTiles = 12;

    private sealed record Patch(Node2D Node, Tile[] Tiles);

    private readonly List<Patch> _patches = [];
    private readonly Node2D _top = new();
    private readonly Node2D _shadows = new();
    private (VillageMap?, string?) _drawnFor;
    private float _part;

    /// <summary>Vẽ bóng cá dưới mặt nước, ngay dưới phao và vòng loang của <see cref="StandingView"/>.</summary>
    public FishingMotion? Fishing { get; set; }

    /// <summary>Lần vẽ trước, mỗi ô có tài nguyên gì và có bị công trình hay nền nhà hoang che không.</summary>
    private (TaiNguyen? Resource, bool Covered)[,] _covers = new (TaiNguyen?, bool)[0, 0];

    private GameData _data = null!;
    private DisplayData _display = null!;
    private Pictures _pictures = null!;
    private ISimulation? _sim;
    private Dictionary<Tile, string> _underLandmarks = [];

    /// <summary>Nền nhìn thấy ở mỗi ô.</summary>
    private string[,] _shown = new string[0, 0];

    public void Setup(GameData data, DisplayData display, Pictures pictures, ISimulation sim)
    {
        (_data, _display, _pictures, _sim) = (data, display, pictures, sim);
        _top.Draw += DrawTop;
        AddChild(_top);
        _shadows.Draw += () => Fishing?.DrawShadows(_shadows, _part);
        AddChild(_shadows);
        OnChanged();
    }

    /// <summary>Cập nhật phần lẻ của bước hiện tại để vẽ lại riêng lớp bóng cá mà không vẽ lại nền.</summary>
    public void ShowAt(float part)
    {
        _part = part;
        _shadows.QueueRedraw();
    }

    /// <summary>Nền của một công trình khi ô trên trái là <paramref name="origin"/>.</summary>
    public static Rect2 GroundRect(CongTrinh def, Tile origin) =>
        new(origin.X * TilePx, origin.Y * TilePx, def.KichThuoc.Cols * TilePx, def.KichThuoc.Rows * TilePx);

    public static Rect2 TileRect(Tile t) => new(t.X * TilePx, t.Y * TilePx, TilePx, TilePx);

    /// <summary>
    /// Vùng này vừa có gì đổi. Bản đồ rộng có hàng nghìn ô, vẽ lại hết mất hơn một khung hình nên game khựng; cả xóm làm việc thì
    /// mỗi giây đổi mấy lần. Vì vậy chỉ vẽ lại nền khi sang vùng hay sang mùa, và chỉ những mảnh có ô vừa đổi.
    /// </summary>
    public void OnChanged()
    {
        VillageMap map = _sim!.Map;
        if (_drawnFor != (map, _sim.Season))
        {
            _drawnFor = (map, _sim.Season);
            Rebuild(map);
        }
        foreach (Patch patch in _patches)
        {
            bool changed = false;
            foreach (Tile t in patch.Tiles)
            {
                (TaiNguyen?, bool) now = (map.ResourceAt(t), map.BuildingOn(t) != null || map.RuinOn(t) != null);
                if (_covers[t.X, t.Y] == now) continue;
                _covers[t.X, t.Y] = now;
                changed = true;
            }
            if (changed) patch.Node.QueueRedraw();
        }
        _top.QueueRedraw();
    }

    /// <summary>Sang vùng khác hoặc mùa khác: tính lại nền và chia lại các mảnh.</summary>
    private void Rebuild(VillageMap map)
    {
        TileSize whole = new(map.Cols, map.Rows);
        _underLandmarks = _pictures.LandmarksOn(map).SelectMany(l => l.Tiles, (l, t) => (l.Under, t)).ToDictionary(p => p.t, p => p.Under);
        _shown = new string[map.Cols, map.Rows];
        foreach (Tile t in whole.TilesFrom(new Tile(0, 0))) _shown[t.X, t.Y] = ShownGround(map, t);
        _covers = new (TaiNguyen?, bool)[map.Cols, map.Rows];
        foreach (Patch old in _patches) old.Node.QueueFree();
        _patches.Clear();
        for (int y = 0; y < map.Rows; y += PatchTiles)
            for (int x = 0; x < map.Cols; x += PatchTiles)
            {
                Tile[] tiles = [.. new TileSize(Math.Min(PatchTiles, map.Cols - x), Math.Min(PatchTiles, map.Rows - y)).TilesFrom(new Tile(x, y))];
                Patch patch = new(new Node2D(), tiles);
                patch.Node.Draw += () => DrawPatch(patch);
                _patches.Add(patch);
                AddChild(patch.Node);
            }
        MoveChild(_top, -1);
        MoveChild(_shadows, -1);
        QueueRedraw();
    }

    /// <summary>Nền, không đổi suốt cả mùa.</summary>
    public override void _Draw()
    {
        if (_sim == null) return;
        VillageMap map = _sim.Map;
        Tile[] tiles = [.. new TileSize(map.Cols, map.Rows).TilesFrom(new Tile(0, 0))];
        // Bộ ghép lấn nửa ô sang bên cạnh, nên vẽ sau nền có hình và trước nền còn là ô màu. Chỗ trong suốt của bộ ghép lộ ra
        // nền bên cạnh, còn trong ô của chính nó thì lộ ra loại nền đầu tiên có hình phẳng trong o_dat.json, tức là cỏ.
        string? lining = _data.ODat.Keys.FirstOrDefault(id => _pictures.Find(id) is { } picture && Pictures.IsFlat(picture));
        foreach (Tile t in tiles)
        {
            if (_pictures.Find(_shown[t.X, t.Y]) is not { } picture) continue;
            if (!Pictures.IsSheet(picture)) DrawTile(this, t, _shown[t.X, t.Y]);
            else if (lining != null) DrawTile(this, t, lining);
        }
        foreach (string id in _data.ODat.Keys)
            if (_pictures.Find(id) is { } sheet && Pictures.IsSheet(sheet)) DrawJoined(map, id, sheet);
        foreach (Tile t in tiles)
        {
            if (_pictures.Find(_shown[t.X, t.Y]) == null) DrawTile(this, t, _shown[t.X, t.Y]);
            if (map.GroundAt(t).Tren != null) DrawOver(map, t);
            // Gian chưa dựng thì tối om sau vách.
            if (map.GroundAt(t).Gian != null && !map.IsWalkable(t) && map.BuildingOn(t) == null) DrawRect(TileRect(t), new Color(0.11f, 0.07f, 0.05f, 0.72f));
        }
    }

    /// <summary>Cây cỏ nằm sát đất của một mảnh.</summary>
    private void DrawPatch(Patch patch)
    {
        VillageMap map = _sim!.Map;
        foreach (Tile t in patch.Tiles)
        {
            if (map.GroundAt(t).Tren == null && Scenery.At(map, _display.CanhVat, t) is { } plant && _pictures.Find(plant) is { } lying && Pictures.IsFlat(lying)) DrawTile(patch.Node, t, plant);
            if (map.ResourceAt(t) is not { Di: true } resource || Stands(resource.Id)) continue;
            if (_pictures.Find(resource.Id) != null) DrawTile(patch.Node, t, resource.Id);
            else DrawSquare(patch.Node, new Vector2(t.X + 0.5f, t.Y + 0.5f) * TilePx, RipePx / 2f, Color(resource.Id)); // nhỏ thôi, để vẫn thấy nền bên dưới
        }
    }

    /// <summary>Vài thứ hay đổi, nằm trên cây cỏ: nền nhà hoang, ruộng, đồ cũ đã bày.</summary>
    private void DrawTop()
    {
        if (_sim == null) return;
        foreach (Ruin ruin in _sim.Map.Ruins) DrawRuin(ruin);
        foreach (TrangThaiRuong crop in _sim.Region.Ruong) DrawCrop(crop);
        foreach (TrangThaiDanLang person in _sim.Region.DanLang) DrawRelics(person.Loai, _sim.RestingSeat(person));
    }

    /// <summary>Có hình cao hơn một ô, nên <see cref="StandingView"/> vẽ.</summary>
    private bool Stands(string key) => _pictures.Find(key) is { } picture && !Pictures.IsFlat(picture);

    /// <summary>Loại nền nhìn thấy ở ô này. Dưới gốc cây đa là nền ở cạnh nó, dưới cầu tre là suối, dưới cây trong rừng là nền rừng.</summary>
    private string ShownGround(VillageMap map, Tile t)
    {
        ODat ground = map.GroundAt(t);
        if (_underLandmarks.TryGetValue(t, out string? under)) return under;
        if (ground.Tren is { } below) return below;
        // Chỗ có cua nằm giữa ruộng nước thì vẫn là ruộng nước; chỉ cây mọc trên đất trống mới lấy nền của ô bên cạnh.
        if (map.OriginalResourceAt(t) == null || !ground.Xay) return ground.Id;
        // Trên bản đồ, cây luôn đứng trên một loại nền; đứng giữa rừng mà nền dưới gốc lại sáng thì lộ ra từng ô vuông.
        foreach (Tile near in new TileSize(3, 3).TilesFrom(new Tile(t.X - 1, t.Y - 1)))
            if (map.Contains(near) && map.OriginalResourceAt(near) == null && map.GroundAt(near) is { Xay: true } other && other.Id != ground.Id) return other.Id;
        return ground.Id;
    }

    /// <summary>Hình có nhiều ô thì mỗi chỗ dùng một ô, để mặt đất không lặp thành hàng.</summary>
    private void DrawTile(Node2D on, Tile t, string key)
    {
        Rect2 place = new(new Vector2(t.X, t.Y) * TilePx, TilePx, TilePx);
        if (_pictures.Find(key) is { } picture) on.DrawTextureRectRegion(picture, place, new Rect2(Scatter.Of(t) % Pictures.Columns(picture) * TilePx, 0, TilePx, TilePx));
        else on.DrawRect(place, Color(key));
    }

    /// <summary>Cầu, đá lội: hình thứ nhất cho lối đi dọc, hình thứ hai cho lối đi ngang. Hai bên trái phải là nước thì lối đi dọc.</summary>
    private void DrawOver(VillageMap map, Tile t)
    {
        string key = map.GroundAt(t).Id;
        bool IsWay(int dx, int dy) => map.IsWalkable(new Tile(t.X + dx, t.Y + dy)) && map.GroundAt(new Tile(t.X + dx, t.Y + dy)).Tren == null;
        int Reach(int dx, int dy) { int n = 1; while (map.Contains(new Tile(t.X + n * dx, t.Y + n * dy)) && !IsWay(n * dx, n * dy)) n++; return n; }
        bool across = Reach(1, 0) + Reach(-1, 0) < Reach(0, 1) + Reach(0, -1);
        if (_pictures.Find(key) is not { } picture) DrawTile(this, t, key);
        else DrawTextureRectRegion(picture, TileRect(t), new Rect2(across && Pictures.Columns(picture) > 1 ? TilePx : 0, 0, TilePx, TilePx));
    }

    /// <summary>
    /// Bộ ghép một loại nền với cỏ: mỗi ô hình phủ lên chỗ bốn ô đất gặp nhau, chọn theo ô nào trong bốn ô là loại nền này.
    /// Số thứ tự của ô hình là tổng của 8 (trên trái), 4 (trên phải), 2 (dưới trái), 1 (dưới phải), xếp từ trái sang, từ trên xuống.
    /// Các bộ ghép chồng lên nhau theo thứ tự trong <c>o_dat.json</c>: bộ đứng trước luồn xuống dưới bộ đứng sau, nên cát, đường
    /// và sông giáp nhau mà không hở cỏ ở giữa.
    /// </summary>
    private void DrawJoined(VillageMap map, string id, Texture2D sheet)
    {
        Func<int, int, int> shapeAt = JoinedShapes(map, id);
        string At(int x, int y) => ShownAt(map, x, y);
        for (int y = 0; y <= map.Rows; y++)
        {
            for (int x = 0; x <= map.Cols; x++)
            {
                // Chỗ không chạm ô nào của chính nó thì bỏ, để nó chỉ luồn xuống nửa ô.
                if (At(x - 1, y - 1) != id && At(x, y - 1) != id && At(x - 1, y) != id && At(x, y) != id) continue;
                Rect2 whole = new(new Vector2(x - 0.5f, y - 0.5f) * TilePx, TilePx, TilePx);
                // Ô hình nằm lệch nửa ô, nên ở mép bản đồ phải bỏ phần thò ra ngoài.
                DrawJoinedPart(this, sheet, shapeAt(x, y), whole, whole.Intersection(new Rect2(0, 0, map.Cols * TilePx, map.Rows * TilePx)));
            }
        }
    }

    /// <summary>
    /// Đổi mặt của riêng một ô nền ghép, ví dụ ruộng nước vừa tháo cạn. Hình là bộ ghép xếp như bộ của nền ấy mà chừa trống phần bờ,
    /// nên mặt mới nằm gọn trong bờ cũ. Bộ ghép lệch nửa ô, nên một ô nền gồm bốn góc của bốn hình.
    /// </summary>
    private void DrawJoinedTile(Node2D on, VillageMap map, Tile t, Texture2D sheet)
    {
        Func<int, int, int> shapeAt = JoinedShapes(map, _shown[t.X, t.Y]);
        Rect2 place = new(new Vector2(t.X, t.Y) * TilePx, TilePx, TilePx);
        foreach (Tile corner in new TileSize(2, 2).TilesFrom(t))
        {
            Rect2 whole = new(new Vector2(corner.X - 0.5f, corner.Y - 0.5f) * TilePx, TilePx, TilePx);
            DrawJoinedPart(on, sheet, shapeAt(corner.X, corner.Y), whole, whole.Intersection(place));
        }
    }

    private static void DrawJoinedPart(Node2D on, Texture2D sheet, int shape, Rect2 whole, Rect2 inside)
    {
        Vector2 from = new Vector2(shape % Pictures.SheetSide, shape / Pictures.SheetSide) * TilePx + inside.Position - whole.Position;
        on.DrawTextureRectRegion(sheet, inside, new Rect2(from, inside.Size));
    }

    /// <summary>Ngoài bản đồ thì coi như nền ở mép kéo dài ra.</summary>
    private string ShownAt(VillageMap map, int x, int y) => _shown[Mathf.Clamp(x, 0, map.Cols - 1), Mathf.Clamp(y, 0, map.Rows - 1)];

    /// <summary>Số thứ tự hình của bộ ghép ở góc giữa bốn ô, tính theo ô nào trong bốn ô ấy thuộc nền này.</summary>
    private Func<int, int, int> JoinedShapes(VillageMap map, string id)
    {
        HashSet<string> covered = [.. _data.ODat.Keys.SkipWhile(k => k != id).Where(k => k == id || _pictures.Find(k) is { } above && Pictures.IsSheet(above))];
        // Suối đổ ra sông thì hai dòng liền nhau, không có bờ chắn ở cửa.
        if (_data.ODat[id].Cau) covered.UnionWith(_data.ODat.Values.Where(o => o.Cau).Select(o => o.Id));
        int Is(int x, int y) => covered.Contains(ShownAt(map, x, y)) ? 1 : 0;
        return (x, y) => 8 * Is(x - 1, y - 1) + 4 * Is(x, y - 1) + 2 * Is(x - 1, y) + Is(x, y);
    }

    /// <summary>Cây to dần theo số đêm đã lớn, chín thì mang màu của món thu được. Ô tưới rồi có nền sẫm.</summary>
    private void DrawCrop(TrangThaiRuong crop)
    {
        if ((crop.DaTuoi || _sim!.IsRaining) && !_sim!.Map.GroundAt(crop.O).Ngap) DrawTile(_top, crop.O, "ruong_uot");
        if (_data.Cay[crop.Cay].Cham?.Any(care => care.Rao && crop.HasHad(care.Viec)) == true)
        {
            if (_pictures.Find("ruong_rao") is { } drained && Pictures.IsSheet(drained)) DrawJoinedTile(_top, _sim!.Map, crop.O, drained);
            else DrawTile(_top, crop.O, "ruong_rao");
        }
        if (_pictures.Find(crop.Cay) != null) return; // có hình thật thì StandingView vẽ
        Cay def = _data.Cay[crop.Cay];
        int nights = def.SoDemChin;
        float size = SproutPx + (RipePx - SproutPx) * Mathf.Min(1f, (float)crop.Lon / nights);
        DrawSquare(_top, new Vector2(crop.O.X + 0.5f, crop.O.Y + 0.5f) * TilePx, size, crop.Lon >= nights ? ItemColor(def.Ra.Keys.First()) : Color("cay_non"));
    }

    /// <summary>Dọn tới đâu thì lớp dưới lộ ra tới đó, từng ô một, để nhìn là biết còn bao nhiêu.</summary>
    private void DrawRuin(Ruin ruin)
    {
        Tile[] ground = [.. ruin.Def.FootprintAt(ruin.O)];
        int cleared = ground.Length * (ruin.Layer.Nhat - ruin.HitsLeft) / ruin.Layer.Nhat;
        for (int i = 0; i < ground.Length; i++)
        {
            int layer = i < cleared ? ruin.Lop + 1 : ruin.Lop;
            if (layer < ruin.Def.Lop.Count) DrawTile(_top, ground[i], $"lop.{ruin.Def.Lop[layer].Id}");
        }
    }

    /// <summary>Đồ cũ đã đưa cho ai thì người đó bày thành một hàng dọc ngay bên trái chỗ ngồi, để lần nào đi qua cũng thấy. Không xếp hàng ngang, vì hàng ngang luồn ra sau nhà.</summary>
    private void DrawRelics(string person, Tile seat)
    {
        string[] given = [.. _sim!.State.DoCuDaTrao.Where(item => _data.DanLang[person].NhanDoCu?.Contains(item) == true)];
        for (int i = 0; i < given.Length; i++)
        {
            if (_pictures.Find($"mon.{given[i]}") is { } picture) Pictures.DrawItem(_top, picture, new Vector2((seat.X - 0.5f) * TilePx, (seat.Y + 1) * TilePx + i * RelicStep));
            else DrawSquare(_top, new Vector2(seat.X * TilePx - RelicPx, seat.Y * TilePx + RelicPx / 2f + i * (RelicPx + 1)), RelicPx, ItemColor(given[i]));
        }
    }

    private static void DrawSquare(Node2D on, Vector2 center, float size, Color color) => on.DrawRect(new Rect2(center - new Vector2(size, size) / 2, size, size), color);

    private Color Color(string key) => new(_display.MauTam[key]);

    private Color ItemColor(string item) => Color($"mon.{item}");
}
