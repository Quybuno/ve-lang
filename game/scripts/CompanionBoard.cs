using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Bảng cả xóm: mỗi người chơi máy đang làm gì, hôm nay góp bao nhiêu, đã có những gì; bên phải là bản đồ nhỏ của vùng đang đứng với chỗ
/// của từng người. Mở bảng thì giờ trong game vẫn chạy, để thấy họ đi lại.
/// </summary>
public partial class CompanionBoard : Node2D
{
    private const int FontSize = 24, TitleSize = 38, RowHeight = 34, Padding = 32, NameWidth = 100, ActivityWidth = 230, Dot = 10;
    private static readonly Rect2 Frame = new(60, 112, 1800, 900);
    private static readonly Rect2 MapFrame = new(Frame.Position + new Vector2(850, 92), new Vector2(918, 776));
    private static readonly Color Light = new("#FFF8E8"), Gold = new("#FFD65A"), Dim = new("#D9C7A6"), Dark = new("#2B1E15");

    private GameData _data = null!;
    private DisplayData _display = null!;
    private ISimulation _sim = null!;
    private CompanionFeed _feed = null!;
    private Font _font = null!;
    private ImageTexture? _ground;
    private string? _groundOf;

    public void Setup(GameData data, DisplayData display, ISimulation sim, CompanionFeed feed)
    {
        (_data, _display, _sim, _feed) = (data, display, sim, feed);
        _font = ThemeDB.GetProjectTheme().DefaultFont ?? ThemeDB.FallbackFont;
        Hide();
    }

    public void Toggle()
    {
        Visible = !Visible;
        _groundOf = null;
    }

    public override void _Process(double delta)
    {
        if (Visible) QueueRedraw();
    }

    public override void _Draw()
    {
        DrawRect(Frame, new Color(Dark, 0.98f));
        DrawRect(Frame, new Color("#7A5534"), filled: false, width: 4);
        Vector2 at = Frame.Position + new Vector2(Padding, 20);
        Write(_display.Chu["bang.tieu_de"], at, Gold, TitleSize);
        Write(_display.Chu["bang.dong"], new Vector2(MapFrame.Position.X, at.Y + 12), Dim);
        at.Y += 66;
        ILookup<bool, TrangThaiBanChoi> people = (_sim.State.BanChoi ?? []).ToLookup(b => _data.BanChoi.PlotOf(b.Id) == null);
        at = List("bang.giup_lang", people[true], at);
        List("bang.tu_lap", people[false], at + new Vector2(0, 10));
        DrawMap();
    }

    private Vector2 List(string title, IEnumerable<TrangThaiBanChoi> people, Vector2 at)
    {
        Write(_display.Chu[title], at, Gold);
        at.Y += RowHeight;
        foreach (TrangThaiBanChoi b in people)
        {
            DrawRect(new Rect2(at + new Vector2(0, 10), new Vector2(Dot + 4, Dot + 4)), new Color(_display.MauTam[CompanionLook.Key(b.Id)]));
            Write(_display.Chu[CompanionLook.Key(b.Id)], at + new Vector2(26, 0), Light);
            Write(b.YDinh is { } plan ? _display.Chu[$"dang.{plan.Viec}"] : _display.Chu["bang.nghi"], at + new Vector2(26 + NameWidth, 0), b.YDinh == null ? Dim : Light);
            Write(WealthOf(b), at + new Vector2(26 + NameWidth + ActivityWidth, 0), Dim);
            at.Y += RowHeight;
        }
        return at;
    }

    private string WealthOf(TrangThaiBanChoi b)
    {
        string today = _display.Text("bang.hom_nay", ("so", _feed.StoredToday(b.Id)));
        if (_data.BanChoi.PlotOf(b.Id) == null) return b.Nho is { } wish ? $"{today}, {_display.Chu[$"nho.{wish}"].ToLowerInvariant()}" : today;
        int built = _sim.State.Vung.SelectMany(v => v.CongTrinh).Count(c => c.Chu == b.Id && _data.CongTrinh[c.Loai].IsFinished(c.DemDaQua));
        return $"{today}, {_display.Text("bang.gia_tai", ("nha", built), ("xu", b.Xu ?? 0))}";
    }

    private void DrawMap()
    {
        VillageMap map = _sim.Map;
        int scale = (int)Mathf.Min(MapFrame.Size.X / map.Cols, MapFrame.Size.Y / map.Rows);
        Rect2 place = new(MapFrame.Position + ((MapFrame.Size - new Vector2(map.Cols, map.Rows) * scale) / 2).Floor(), new Vector2(map.Cols, map.Rows) * scale);
        if (_groundOf != _sim.Region.BanDo) (_ground, _groundOf) = (GroundOf(map), _sim.Region.BanDo);
        TextureFilter = TextureFilterEnum.Nearest;
        DrawTextureRect(_ground, place, tile: false);
        foreach (TrangThaiCongTrinh c in _sim.Region.CongTrinh)
        {
            CongTrinh def = _data.CongTrinh[c.Loai];
            if (_display.BuildingColor(c.Loai, def.Hinh[c.DemDaQua]) is not { } color) continue;
            Rect2 building = new(place.Position + new Vector2(c.O.X, c.O.Y) * scale, new Vector2(def.KichThuoc.Cols, def.KichThuoc.Rows) * scale);
            DrawRect(building, new Color(color));
            DrawRect(building, Dark, filled: false, width: 1);
        }
        if (_data.HasBed(_data.BanDo[_sim.Region.BanDo]))
            foreach (TrangThaiBanChoi b in _sim.State.BanChoi ?? [])
                if (_data.BanChoi.PlotOf(b.Id) is { } plot)
                {
                    Vector2 corner = place.Position + new Vector2(plot.Khu.O.X, plot.Khu.O.Y) * scale;
                    DrawRect(new Rect2(corner, new Vector2(plot.Khu.KichThuoc.Cols, plot.Khu.KichThuoc.Rows) * scale), new Color(Light, 0.5f), filled: false, width: 1);
                    Write(_display.Chu[CompanionLook.Key(b.Id)], corner + new Vector2(plot.Khu.KichThuoc.Cols * scale / 2f - 24, 4.4f * scale), Light, outlined: true);
                }
        foreach (TrangThaiBanChoi b in _sim.State.BanChoi ?? [])
            if (b.Than.VungId == _sim.Region.VungId) DrawPerson(place, scale, b.Than, new Color(_display.MauTam[CompanionLook.Key(b.Id)]), Dot);
        DrawPerson(place, scale, _sim.State.NguoiChoi, Gold, Dot + 6);
    }

    private void DrawPerson(Rect2 place, int scale, TrangThaiNguoiChoi body, Color color, int size)
    {
        Rect2 dot = new((place.Position + new Vector2((float)body.X, (float)body.Y) * scale - new Vector2(size, size) / 2).Round(), new Vector2(size, size));
        DrawRect(dot.Grow(2), Light);
        DrawRect(dot, color);
    }

    /// <summary>Mỗi ô một điểm ảnh, màu lấy từ bảng ô màu.</summary>
    private ImageTexture GroundOf(VillageMap map)
    {
        Image image = Image.CreateEmpty(map.Cols, map.Rows, false, Image.Format.Rgb8);
        for (int y = 0; y < map.Rows; y++)
            for (int x = 0; x < map.Cols; x++)
            {
                Tile t = new(x, y);
                image.SetPixel(x, y, new Color(_display.MauTam[map.ResourceAt(t)?.Id ?? map.GroundAt(t).Id]));
            }
        return ImageTexture.CreateFromImage(image);
    }

    private void Write(string text, Vector2 at, Color color, int size = FontSize, bool outlined = false)
    {
        Vector2 baseline = (at + new Vector2(0, _font.GetAscent(size))).Round();
        if (outlined) DrawStringOutline(_font, baseline, text, fontSize: size, size: 8, modulate: Dark);
        DrawString(_font, baseline, text, fontSize: size, modulate: color);
    }
}
