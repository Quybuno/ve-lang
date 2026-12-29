using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Sổ cá (phím C): mỗi loài một ô. Loài chưa câu là bóng đen kèm câu gợi về chỗ, mùa, giờ, trời, không ghi tên.
/// Câu gợi của cụ trắm rõ dần theo số loài đã câu. Mở sổ thì giờ dừng.
/// </summary>
public partial class FishBook : Control
{
    private const int Columns = 4, TitleSize = 44, NameSize = 28, SmallSize = 22;
    private static readonly Rect2 Frame = new(140, 84, 1640, 912);
    private static readonly Color Gold = new("#FFD65A"), Light = new("#FFF8E8"), Dim = new("#D9C7A6"), Hidden = new(0, 0, 0, 0.8f), EveningBack = new("#DE9A72");

    private GameData _data = null!;
    private DisplayData _display = null!;
    private Pictures _pictures = null!;
    private ISimulation _sim = null!;
    private Label _title = null!;
    private GridContainer _grid = null!;
    private ScrollContainer _scroll = null!;
    private Button _close = null!;

    public void Setup(GameData data, DisplayData display, Pictures pictures, ISimulation sim)
    {
        (_data, _display, _pictures, _sim) = (data, display, pictures, sim);
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        Hide();
        ColorRect shade = new() { Color = new Color("#2A1A12", 0.6f) };
        shade.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(shade);

        VBoxContainer rows = new();
        rows.AddThemeConstantOverride("separation", 16);
        HBoxContainer top = new();
        _title = Line("", Gold, TitleSize);
        _title.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        top.AddChild(_title);
        _close = new Button { Text = _display.Chu["so.dong"] };
        _close.Pressed += Hide;
        top.AddChild(_close);
        rows.AddChild(top);

        _scroll = new ScrollContainer { SizeFlagsVertical = SizeFlags.ExpandFill };
        _grid = new GridContainer { Columns = Columns, SizeFlagsHorizontal = SizeFlags.ExpandFill };
        _grid.AddThemeConstantOverride("h_separation", 24);
        _grid.AddThemeConstantOverride("v_separation", 24);
        _scroll.AddChild(_grid);
        rows.AddChild(_scroll);
        rows.AddChild(Line(_display.Chu["so_ca.phim"], Dim, SmallSize));

        PanelContainer panel = new() { Position = Frame.Position, Size = Frame.Size, CustomMinimumSize = Frame.Size };
        MarginContainer margin = new();
        foreach (string side in (string[])["margin_left", "margin_right", "margin_top", "margin_bottom"]) margin.AddThemeConstantOverride(side, 16);
        margin.AddChild(rows);
        panel.AddChild(margin);
        AddChild(panel);
    }

    public void Open()
    {
        foreach (Node child in _grid.GetChildren())
        {
            _grid.RemoveChild(child);
            child.QueueFree();
        }
        IReadOnlyList<DaCau> book = _sim.State.SoCa ?? [];
        _title.Text = _display.Text("so_ca.tieu_de", ("so", book.Count), ("tong", _data.Ca.Count));
        foreach (Ca fish in _data.Ca.OrderBy(f => f.Cu != null).ThenBy(f => f.Size()))
            _grid.AddChild(Cell(fish, book.FirstOrDefault(c => c.Mon == fish.Mon), book.Count));
        Show();
        _scroll.ScrollVertical = 0;
        _close.GrabFocus();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!Visible || @event is not InputEventKey { Pressed: true, Echo: false } key) return;
        if (key.PhysicalKeycode is Key.C or Key.Escape) Hide();
        else if (key.PhysicalKeycode is Key.Up or Key.W) _scroll.ScrollVertical -= 120;
        else if (key.PhysicalKeycode is Key.Down or Key.S) _scroll.ScrollVertical += 120;
        GetViewport().SetInputAsHandled();
    }

    private Control Cell(Ca fish, DaCau? caught, int species)
    {
        VBoxContainer cell = new() { CustomMinimumSize = new Vector2(370, 0) };
        TextureRect picture = new()
        {
            Texture = _pictures.Find($"khoe.{fish.Mon}"),
            CustomMinimumSize = new Vector2(370, 128),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            TextureFilter = TextureFilterEnum.Nearest,
            Modulate = caught == null ? Hidden : Colors.White,
        };
        if (caught == null)
        {
            // Nền chiều như ô chưa mở của Sổ việc, để bóng đen nổi lên trên bảng tối.
            PanelContainer back = new();
            back.AddThemeStyleboxOverride("panel", new StyleBoxFlat { BgColor = EveningBack });
            back.AddChild(picture);
            cell.AddChild(back);
            cell.AddChild(Centred("???", Dim, NameSize));
            cell.AddChild(Centred(fish.Cu != null ? LegendHint(species) : Hint(fish), Light, SmallSize));
            return cell;
        }
        cell.AddChild(picture);
        string name = _display.Chu.GetValueOrDefault($"mon.{fish.Mon}", fish.Mon);
        cell.AddChild(Centred(caught.DauDan ? $"{name}  ★" : name, Gold, NameSize));
        cell.AddChild(Centred(_display.Text("so_ca.da_cau", ("so", caught.So), ("dai", FishText.Size(_display, _data, fish.Mon, caught.DaiNhat))), Light, SmallSize));
        return cell;
    }

    private string LegendHint(int species) => _display.Chu[species >= 9 ? "so_ca.cu_3" : species >= 4 ? "so_ca.cu_2" : "so_ca.cu_1"];

    private string Hint(Ca fish)
    {
        List<string> parts = [string.Join(", ", fish.Nuoc.Select(n => _display.Chu[$"so_ca.nuoc.{n}"]))];
        parts.Add(string.Join(", ", fish.Mua.Select(m => _display.Chu[$"so_ca.mua.{m}"])));
        if (fish.Gio is { } hours) parts.Add($"{hours[0]} - {hours[1]}");
        if (fish.MuaRoi) parts.Add(_display.Chu["so_ca.troi_mua"]);
        return string.Join(" · ", parts);
    }

    private static Label Line(string text, Color color, int size)
    {
        Label label = new() { Text = text };
        label.AddThemeColorOverride("font_color", color);
        label.AddThemeFontSizeOverride("font_size", size);
        return label;
    }

    private static Label Centred(string text, Color color, int size)
    {
        Label label = Line(text, color, size);
        label.HorizontalAlignment = HorizontalAlignment.Center;
        label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        label.CustomMinimumSize = new Vector2(370, 0);
        return label;
    }
}
