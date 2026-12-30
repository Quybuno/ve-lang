using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Bản đồ giấy (phím N) thầy Khuê vẽ: tên và địa hình mọi vùng đang có, lối nối giữa chúng, cách mở lối còn khóa và ngày chợ họp.
/// Vùng chưa tới thì mực nhạt, tới rồi thì tô màu. Không đánh dấu hỏi, không ghi thứ chưa thấy. Mở ra thì giờ dừng.
/// </summary>
public partial class PaperMap : Control
{
    private const float Zoom = 2;
    private const int NameSize = 30, NoteSize = 22;
    private static readonly Vector2 Paper = new(640, 400), Patch = new(144, 96);
    private static readonly Color Ink = new("#3B1F22"), Faint = new("#8A5F3E"), PaperColor = new("#F7E8C2"), Edge = new("#8A5F3E"), Green = new("#9CBC50");

    /// <summary>Góc trên trái của mỗi vùng trên tờ giấy, theo đề bài vẽ bản đồ.</summary>
    private static readonly Dictionary<string, Vector2> Places = new()
    {
        ["pho_cho"] = new(40, 160), ["lang_cu"] = new(248, 160), ["doi_tre"] = new(248, 36), ["bai_song"] = new(328, 280), ["dong_ben_song"] = new(472, 160),
    };

    private static readonly Rect2 DeepForest = new(48, 28, 168, 104);

    private GameData _data = null!;
    private DisplayData _display = null!;
    private Pictures _pictures = null!;
    private ISimulation _sim = null!;
    private Control _sheet = null!;

    public void Setup(GameData data, DisplayData display, Pictures pictures, ISimulation sim)
    {
        (_data, _display, _pictures, _sim) = (data, display, pictures, sim);
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        Hide();
        ColorRect shade = new() { Color = new Color("#2A1A12", 0.6f) };
        shade.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(shade);
        _sheet = new Control { Position = new Vector2(1920, 1080) / 2 - Paper * Zoom / 2, Size = Paper * Zoom, TextureFilter = TextureFilterEnum.Nearest };
        _sheet.Draw += DrawSheet;
        AddChild(_sheet);
    }

    public void Open()
    {
        Show();
        _sheet.QueueRedraw();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!Visible || @event is not InputEventKey { Pressed: true, Echo: false } key) return;
        if (key.PhysicalKeycode is Key.N or Key.Escape) Hide();
        GetViewport().SetInputAsHandled();
    }

    private void DrawSheet()
    {
        if (_sim.Town is not { } town) return;
        Rect2 whole = new(Vector2.Zero, Paper * Zoom);
        bool drawn = _pictures.Find("ban_do_giay") != null;
        if (_pictures.Find("ban_do_giay") is { } paper) _sheet.DrawTextureRect(paper, whole, tile: false);
        else
        {
            _sheet.DrawRect(whole, PaperColor);
            _sheet.DrawRect(whole, Edge, filled: false, width: 6);
        }
        Text(new Vector2(Paper.X / 2, 16), _display.Chu["ban_do.tieu_de"], NameSize, Ink);

        // Lối nối giữa các vùng, khai ở bản đồ làng cũ.
        BanDo home = _data.BanDo.Values.First(m => m.VungId == "lang_cu" && m.LangId == _sim.Region.LangId);
        foreach (LoiDi way in home.LoiDi.DistinctBy(w => w.Vung))
        {
            if (!Places.TryGetValue(way.Vung, out Vector2 to)) continue;
            _sheet.DrawDashedLine((Places["lang_cu"] + Patch / 2) * Zoom, (to + Patch / 2) * Zoom, Faint, width: 4, dash: 14);
        }

        foreach ((string region, Vector2 at) in Places)
        {
            bool seen = town.Visited.Contains(region);
            Rect2 rect = new(at * Zoom, Patch * Zoom);
            Color tint = seen ? Colors.White : new Color(1, 1, 1, 0.45f);
            if (_pictures.Find($"ban_do_giay.{region}") is { } picture) _sheet.DrawTextureRect(picture, rect, tile: false, modulate: tint);
            else
            {
                _sheet.DrawRect(rect, (seen ? Green : PaperColor) with { A = 1 });
                _sheet.DrawRect(rect, seen ? Ink : Faint, filled: false, width: 3);
            }
            Color ink = seen ? Ink : Faint;
            // Bãi sông nằm sát mép dưới tờ giấy nên tên đứng bên trái ô.
            Vector2 name = region == "bai_song" ? new Vector2(-40, Patch.Y / 2 - 6) : new Vector2(Patch.X / 2, Patch.Y + 2);
            Text(at + name, _display.Chu[$"vung.{region}"], NameSize, ink);
            string? locked = home.LoiDi.FirstOrDefault(w => w.Vung == region)?.MoKhi switch
            {
                { CapLang: { } level } when _sim.Level < level => _display.Text("ban_do.mo_cap", ("cap", level)),
                { CongTrinh: { } needed } when !_sim.State.Vung.Any(v => v.CongTrinh.Any(c => c.Loai == needed && _data.CongTrinh[needed].IsFinished(c.DemDaQua))) =>
                    _display.Text("ban_do.mo_cong_trinh", ("ten", _display.Chu[$"cong_trinh.{needed}"].ToLowerInvariant())),
                _ => null,
            };
            if (locked != null) Text(at + new Vector2(Patch.X / 2, Patch.Y + 18), locked, NoteSize, Faint);
        }

        // Tờ giấy đã vẽ sẵn mảng rừng thì chỉ cần lót một dải giấy dưới chữ cho đọc được.
        Rect2 forest = drawn ? new Rect2(DeepForest.GetCenter() - new Vector2(54, 16), new Vector2(108, 42)) : DeepForest;
        _sheet.DrawRect(new Rect2(forest.Position * Zoom, forest.Size * Zoom), drawn ? PaperColor with { A = 0.9f } : Faint with { A = 0.18f });
        Text(DeepForest.GetCenter() - new Vector2(0, 14), _display.Chu["ban_do.rung_gia"], NameSize, Ink);
        Text(DeepForest.GetCenter() + new Vector2(0, 6), _display.Chu["ban_do.chua_don"], NoteSize, Ink);
        // Góc dưới bên trái còn trống; giữa mép dưới là chỗ tên Bãi sông.
        Text(new Vector2(150, Paper.Y - 24), _display.Text("ban_do.phien", ("ngay", string.Join(", ", _data.PhoCho!.NgayPhien))), NoteSize, Ink);
    }

    /// <summary>Một dòng chữ canh giữa, tọa độ tính trên tờ giấy gốc.</summary>
    private void Text(Vector2 at, string text, int size, Color color)
    {
        Font font = GetThemeDefaultFont();
        Vector2 width = font.GetStringSize(text, fontSize: size);
        _sheet.DrawString(font, at * Zoom + new Vector2(-width.X / 2, size * 0.8f), text, fontSize: size, modulate: color);
    }
}
