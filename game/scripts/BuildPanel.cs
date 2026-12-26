using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>Thanh công trình và nhãn của bóng, mục 6.5 của ART_UI_SPEC.md. Chỉ hiện khi màn dựng nhà mở.</summary>
public partial class BuildPanel : Control
{
    private const int Slots = 8;

    private static readonly Color Good = new("#A6EC66"), Bad = new("#FFA488");

    private readonly List<Button> _slots = [];
    private GameData _data = null!;
    private DisplayData _display = null!;
    private Icons _icons = null!;
    private Control _info = null!;
    private ColorRect _swatch = null!;
    private TextureRect _picture = null!;
    private Label _name = null!, _size = null!, _use = null!, _status = null!;

    /// <summary>Người chơi bấm chọn ô thứ mấy trên thanh, đếm từ 0.</summary>
    public event Action<int>? Picked;

    /// <summary>Phần màn hình phía dưới mà thanh công trình che mất, tính bằng px của khung thiết kế.</summary>
    public float CoveredHeight => Size.Y - GetNode<Control>("Bar").Position.Y;

    public void Setup(GameData data, DisplayData display, Icons icons)
    {
        (_data, _display, _icons) = (data, display, icons);
        _info = GetNode<Control>("Info");
        _swatch = GetNode<ColorRect>("Info/Rows/Title/Swatch");
        _swatch.AddSibling(_picture = new TextureRect { StretchMode = TextureRect.StretchModeEnum.KeepCentered, MouseFilter = MouseFilterEnum.Ignore });
        _name = GetNode<Label>("Info/Rows/Title/Name");
        _size = GetNode<Label>("Info/Rows/Size");
        _use = GetNode<Label>("Info/Rows/Use");
        _status = GetNode<Label>("Info/Rows/Status");

        var bar = GetNode<Control>("Bar/Slots");
        IReadOnlyList<string> buildable = data.CanBang.DungDuoc;
        for (int i = 0; i < Math.Max(Slots, buildable.Count); i++)
        {
            // Không nhận tiêu điểm, để Enter và phím mũi tên luôn dành cho bóng.
            Button slot = new() { ThemeTypeVariation = "Slot", ToggleMode = true, FocusMode = FocusModeEnum.None, SizeFlagsHorizontal = SizeFlags.ExpandFill };
            bar.AddChild(slot);
            slot.Disabled = i >= buildable.Count;
            if (slot.Disabled) continue;
            int index = i;
            slot.Pressed += () => Picked?.Invoke(index);
            slot.AddChild(SlotContent(data.CongTrinh[buildable[i]]));
            // Phím số để chọn, ở góc trên trái của ô. Ô thứ mười là phím 0.
            Label number = SlotLabel($"{(i + 1) % 10}");
            number.Position = new Vector2(12, 4);
            slot.AddChild(number);
            _slots.Add(slot);
        }
    }

    /// <summary>Công trình của cấp sau vẫn hiện nhưng mờ đi, để biết làng còn lớn tới đâu.</summary>
    public void ShowLevel(int level)
    {
        for (int i = 0; i < _slots.Count; i++)
            _slots[i].Modulate = new Color(1, 1, 1, _data.CongTrinh[_data.CanBang.DungDuoc[i]].CapLang > level ? 0.45f : 1);
    }

    public void Select(int index)
    {
        for (int i = 0; i < _slots.Count; i++) _slots[i].SetPressedNoSignal(i == index);
    }

    /// <param name="ground">Nền của công trình trên màn hình; nhãn nằm ngay phía trên nó.</param>
    public void ShowInfo(CongTrinh def, string status, bool good, Rect2 ground)
    {
        _picture.Texture = _icons.FinishedPicture(def);
        _picture.Visible = _picture.Texture != null;
        _swatch.Visible = !_picture.Visible;
        _swatch.Color = new Color(_display.BuildingColor(def.Id, def.Hinh[^1])!);
        _name.Text = _display.Chu[$"cong_trinh.{def.Id}"];
        _size.Text = _display.Text("dung.kich_thuoc", ("cot", def.KichThuoc.Cols), ("hang", def.KichThuoc.Rows));
        _use.Text = _display.Chu[$"mo_ta.{def.Id}"];
        _status.Text = status;
        _status.AddThemeColorOverride("font_color", good ? Good : Bad);
        _info.Show();
        _info.ResetSize();

        // Sát mép trên màn hình thì xuống phía dưới, để không che chính bóng nhà. Chừa ô cửa ở dưới nền.
        const int gap = 12;
        float above = ground.Position.Y - _info.Size.Y - gap;
        float below = ground.End.Y + ground.Size.Y / def.KichThuoc.Rows + gap;
        Vector2 corner = new(ground.GetCenter().X - _info.Size.X / 2, above >= 0 ? above : below);
        _info.Position = corner.Clamp(Vector2.Zero, Size - _info.Size).Round();
    }

    public void HideInfo() => _info.Hide();

    private Control SlotContent(CongTrinh def)
    {
        VBoxContainer rows = new() { MouseFilter = MouseFilterEnum.Ignore, Alignment = BoxContainer.AlignmentMode.Center };
        rows.SetAnchorsPreset(LayoutPreset.FullRect);
        rows.AddChild(_icons.Building(def) ?? Edged(new ColorRect { Color = new Color(_display.BuildingColor(def.Id, def.Hinh[^1])!), CustomMinimumSize = new Vector2(12 * def.KichThuoc.Cols, 12 * def.KichThuoc.Rows) }));
        rows.AddChild(SlotLabel(_display.Chu[$"cong_trinh.{def.Id}"]));

        HBoxContainer cost = new() { MouseFilter = MouseFilterEnum.Ignore, Alignment = BoxContainer.AlignmentMode.Center };
        foreach ((string item, int amount) in def.ChiPhi)
        {
            Control icon = _icons.Small($"mon.{item}", 20);
            cost.AddChild(icon is ColorRect square ? Edged(square) : icon);
            cost.AddChild(SlotLabel(amount.ToString()));
        }
        rows.AddChild(cost);
        return rows;
    }

    /// <summary>Thêm viền sẫm quanh ô màu, để màu rơm không chìm vào nền sáng. Hình thật đã có viền sẵn.</summary>
    private static ColorRect Edged(ColorRect square)
    {
        Vector2 size = square.CustomMinimumSize;
        ColorRect edge = new()
        {
            Color = new Color("#4A2C1A"),
            CustomMinimumSize = size,
            SizeFlagsHorizontal = SizeFlags.ShrinkCenter,
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        square.CustomMinimumSize = Vector2.Zero;
        square.Position = new Vector2(2, 2);
        square.Size = size - new Vector2(4, 4);
        edge.AddChild(square);
        return edge;
    }

    private static Label SlotLabel(string text) =>
        new() { Text = text, HorizontalAlignment = HorizontalAlignment.Center, ThemeTypeVariation = "SlotLabel" };
}
