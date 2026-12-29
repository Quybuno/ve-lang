using System;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Bản đồ nhỏ ở góc dưới bên phải, để biết mình đang ở đâu: mũi tên vàng là người chơi, chỉ theo hướng đang nhìn; mái nhà trắng là nhà mình;
/// chấm màu là những người chơi máy ở lại giúp làng. Phím M ẩn hiện, nhớ cho lần mở game sau.
/// </summary>
public partial class MiniMap : Node2D
{
    private const string SettingsPath = "user://cai_dat.cfg", Section = "man_hinh", Setting = "ban_do_nho";
    private const int FontSize = 24, HeaderHeight = 34, Border = 4, HelperDot = 6;

    /// <summary>Người đi một ô mất một phần tư giây, nên vẽ lại dày hơn mức này cũng không thấy khác.</summary>
    private const double SecondsPerDraw = 0.1, SecondsPerPaint = 1;

    /// <summary>Góc dưới bên phải của bảng, thẳng mép với bảng kho và nằm trên dòng nhắc phím.</summary>
    private static readonly Vector2 Corner = new(1860, 1012), Largest = new(272, 232);
    private static readonly Color Light = new("#FFF8E8"), Gold = new("#FFD65A"), Dark = new("#2B1E15"), Edge = new("#7A5534");

    private GameData _data = null!;
    private DisplayData _display = null!;
    private ISimulation _sim = null!;
    private MapPicture _map = null!;
    private Font _font = null!;
    private bool _open = true, _stale;
    private double _sinceDraw, _sincePaint;

    public void Setup(GameData data, DisplayData display, ISimulation sim)
    {
        (_data, _display, _sim, _map) = (data, display, sim, new MapPicture(data, display, sim));
        _font = ThemeDB.GetProjectTheme().DefaultFont ?? ThemeDB.FallbackFont;
        ConfigFile file = new();
        file.Load(SettingsPath);
        _open = file.GetValue(Section, Setting, true) is { VariantType: Variant.Type.Bool } saved ? saved.AsBool() : true;
    }

    public void Toggle()
    {
        _open = !_open;
        QueueRedraw();
        ConfigFile file = new();
        file.Load(SettingsPath);   // giữ nguyên các cài đặt khác trong cùng tệp
        file.SetValue(Section, Setting, _open);
        if (file.Save(SettingsPath) is var problem and not Error.Ok) GD.PrintErr($"Không ghi được {SettingsPath}: {problem}");
    }

    /// <summary>Cây cỏ trong vùng có thể vừa đổi. Cả xóm chặt cây liên tục nên gom lại, mỗi giây tô lại nhiều nhất một lần.</summary>
    public void OnGroundChanged() => _stale = true;

    public override void _Process(double delta)
    {
        if (!Visible || !_open) return;
        _sincePaint += delta;
        if (_stale && _sincePaint >= SecondsPerPaint)
        {
            _map.Forget();
            (_stale, _sincePaint) = (false, 0);
        }
        _sinceDraw += delta;
        if (_sinceDraw < SecondsPerDraw) return;
        _sinceDraw = 0;
        QueueRedraw();
    }

    public override void _Draw()
    {
        string title = _display.Chu["hud.ban_do"];
        float titleWidth = _font.GetStringSize(title, fontSize: FontSize).X;
        (Rect2 place, int scale) = _map.Fit(new Rect2(Vector2.Zero, Largest));
        Vector2 size = _open ? new(Mathf.Max(place.Size.X, titleWidth + 16), place.Size.Y + HeaderHeight) : new(titleWidth + 16, HeaderHeight);
        Rect2 panel = new(Corner - size - new Vector2(Border, Border), size);
        DrawRect(panel, new Color(Dark, 0.92f));
        DrawRect(panel.Grow(Border / 2f), Edge, filled: false, width: Border);
        DrawString(_font, panel.Position + new Vector2(8, (HeaderHeight - _font.GetHeight(FontSize)) / 2 + _font.GetAscent(FontSize)), title, fontSize: FontSize, modulate: Light);
        if (!_open) return;

        place.Position = panel.Position + new Vector2(Mathf.Floor((size.X - place.Size.X) / 2), HeaderHeight);
        _map.Draw(this, place, scale);
        DrawHome(place, scale);
        foreach (TrangThaiBanChoi b in _sim.State.BanChoi ?? [])
            if (b.IsHelping && (b.Than.LangId, b.Than.VungId) == (_sim.Region.LangId, _sim.Region.VungId))
                MapPicture.DrawPerson(this, place, scale, b.Than, new Color(_display.MauTam[CompanionLook.Key(b.Id)]), HelperDot);
        DrawPlayer(MapPicture.PointOf(place, scale, _sim.State.NguoiChoi), _sim.State.NguoiChoi.Huong);
    }

    private void DrawHome(Rect2 place, int scale)
    {
        TrangThaiCongTrinh? home = _sim.Region.CongTrinh.FirstOrDefault(c => c.Chu == null && _data.CongTrinh[c.Loai].ChoNgu)
            ?? _sim.Region.CongTrinh.FirstOrDefault(c => _data.CongTrinh[c.Loai].NguNho);
        if (home == null) return;
        TileSize size = _data.CongTrinh[home.Loai].KichThuoc;
        Vector2 center = (place.Position + new Vector2(home.O.X + size.Cols / 2f, home.O.Y + size.Rows / 2f) * scale).Round();
        DrawShape(center, Light, new(0, -8), new(8, -1), new(5, -1), new(5, 6), new(-5, 6), new(-5, -1), new(-8, -1));
    }

    private void DrawPlayer(Vector2 at, Huong facing)
    {
        float turn = facing switch { Huong.Len => 0, Huong.Phai => Mathf.Pi / 2, Huong.Xuong => Mathf.Pi, _ => -Mathf.Pi / 2 };
        DrawShape(at, Gold, [.. new Vector2[] { new(0, -11), new(8, 8), new(0, 4), new(-8, 8) }.Select(p => p.Rotated(turn))]);
    }

    private void DrawShape(Vector2 center, Color color, params Vector2[] points)
    {
        Vector2[] shape = Array.ConvertAll(points, p => center + p);
        DrawPolyline([.. shape, shape[0], shape[1]], Dark, width: 5);
        DrawColoredPolygon(shape, color);
    }
}
