using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Bảng cả xóm: mỗi người hàng xóm đang làm gì, chuyện gần nhất với mình, đã có những gì; bên phải là bản đồ nhỏ của vùng đang đứng với chỗ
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
    private MapPicture _map = null!;

    public void Setup(GameData data, DisplayData display, ISimulation sim, CompanionFeed feed)
    {
        (_data, _display, _sim, _feed, _map) = (data, display, sim, feed, new MapPicture(data, display, sim));
        _font = ThemeDB.GetProjectTheme().DefaultFont ?? ThemeDB.FallbackFont;
        Hide();
    }

    public void Toggle()
    {
        Visible = !Visible;
        _map.Forget();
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
        Write(_display.Chu["bang.hang_xom"], at, Gold);
        at.Y += RowHeight;
        foreach (TrangThaiBanChoi b in _sim.State.BanChoi ?? []) at = Row(b, at);
        DrawMap();
    }

    /// <summary>Mỗi người hai dòng: đang làm gì, và chuyện gần nhất với mình. Chưa quen mặt thì chỉ là bóng kèm chỗ hay gặp.</summary>
    private Vector2 Row(TrangThaiBanChoi b, Vector2 at)
    {
        bool known = _sim.Familiarity(b.Id) > 0;
        DrawRect(new Rect2(at + new Vector2(0, 10), new Vector2(Dot + 4, Dot + 4)), known ? new Color(_display.MauTam[CompanionLook.Key(b.Id)]) : Colors.Black);
        Write(CompanionLook.Name(_display, _sim, b.Id), at + new Vector2(26, 0), known ? Light : Dim);
        Vector2 second = at + new Vector2(26, RowHeight - 6);
        if (!known)
        {
            if (_display.Chu.TryGetValue($"hang_xom.{b.Id}.goi_y", out string? hint)) Write(hint, second, Dim);
        }
        else
        {
            Write(b.YDinh is { } plan ? _display.Chu[$"dang.{plan.Viec}"] : _display.Chu["bang.nghi"], at + new Vector2(26 + NameWidth, 0), b.YDinh == null ? Dim : Light);
            Write(WealthOf(b), at + new Vector2(26 + NameWidth + ActivityWidth, 0), Dim);
            if (b.IsHelping && b.Nho is { } wish) Write(_display.Text("bang.dang_giup", ("viec", _display.Chu[$"nho.{wish}"].ToLowerInvariant())), second, Gold);
            else if (b.QuanHe?.KyNiem is [.., { } last]) Write(_display.Text("bang.da_nho", ("ngay", NeighbourTalk.DayWord(_display, _sim.State.Ngay - last.Ngay)), ("chuyen", StoryOf(last))), second, Dim);
        }
        return at + new Vector2(0, 2 * RowHeight + 4);
    }

    private string StoryOf(KyNiem memory) => _display.Text($"bang.chuyen.{memory.Loai}",
        ("mon", memory.Loai is Memory.Gift or Memory.Given ? _display.Item(memory.Mon!).ToLowerInvariant() : ""),
        ("viec", memory.Loai == Memory.Helped ? _display.Chu[$"nho.{memory.Mon}"].ToLowerInvariant() : ""));

    private string WealthOf(TrangThaiBanChoi b)
    {
        int built = _sim.State.Vung.SelectMany(v => v.CongTrinh).Count(c => c.Chu == b.Id && _data.CongTrinh[c.Loai].IsFinished(c.DemDaQua));
        return _display.Text("bang.gia_tai", ("nha", built), ("xu", b.Xu ?? 0));
    }

    private void DrawMap()
    {
        (Rect2 place, int scale) = _map.Fit(MapFrame);
        _map.Draw(this, place, scale);
        if (_data.HasBed(_data.BanDo[_sim.Region.BanDo]))
            foreach (TrangThaiBanChoi b in _sim.State.BanChoi ?? [])
                if (_data.BanChoi.PlotOf(b.Id) is { } plot)
                {
                    Vector2 corner = place.Position + new Vector2(plot.Khu.O.X, plot.Khu.O.Y) * scale;
                    DrawRect(new Rect2(corner, new Vector2(plot.Khu.KichThuoc.Cols, plot.Khu.KichThuoc.Rows) * scale), new Color(Light, 0.5f), filled: false, width: 1);
                    if (_sim.Familiarity(b.Id) > 0) Write(CompanionLook.Name(_display, _sim, b.Id), corner + new Vector2(plot.Khu.KichThuoc.Cols * scale / 2f - 24, 4.4f * scale), Light, outlined: true);
                }
        foreach (TrangThaiBanChoi b in _sim.State.BanChoi ?? [])
            if (b.Than.VungId == _sim.Region.VungId) MapPicture.DrawPerson(this, place, scale, b.Than, new Color(_display.MauTam[CompanionLook.Key(b.Id)]), Dot);
        MapPicture.DrawPerson(this, place, scale, _sim.State.NguoiChoi, Gold, Dot + 6);
    }

    private void Write(string text, Vector2 at, Color color, int size = FontSize, bool outlined = false)
    {
        Vector2 baseline = (at + new Vector2(0, _font.GetAscent(size))).Round();
        if (outlined) DrawStringOutline(_font, baseline, text, fontSize: size, size: 8, modulate: Dark);
        DrawString(_font, baseline, text, fontSize: size, modulate: color);
    }
}
