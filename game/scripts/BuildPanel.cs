using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>Thanh công trình và nhãn của bóng, mục 6.5 của ART_UI_SPEC.md. Chỉ hiện khi màn dựng nhà mở.</summary>
public partial class BuildPanel : Control
{
    /// <summary>Số ô của một trang. Nhiều công trình hơn thì sang trang.</summary>
    public const int Slots = 8;

    private static readonly Color Good = new("#A6EC66"), Bad = new("#FFA488");

    /// <summary>Nhân vào hình thì chỉ còn dáng, màu gần như màu viền.</summary>
    public static readonly Color Silhouette = new(0.17f, 0.11f, 0.09f);

    private readonly List<Button> _slots = [], _fillers = [];
    private readonly List<(Control Picture, Control Cost, Control Unlock)> _contents = [];
    private int _page;
    private GameData _data = null!;
    private DisplayData _display = null!;
    private Icons _icons = null!;
    private Control _info = null!;
    private ColorRect _swatch = null!;
    private TextureRect _picture = null!;
    private Label _name = null!, _size = null!, _use = null!, _status = null!;

    /// <summary>Người chơi bấm chọn ô thứ mấy trên thanh, đếm từ 0.</summary>
    public event Action<int>? Picked;

    /// <summary>Người chơi muốn xem bảng Nhà mình.</summary>
    public event Action? HomeAsked;

    public void AskHome() => HomeAsked?.Invoke();

    /// <summary>Những thứ đang bày trên thanh: công trình ngoài làng, hoặc đồ trong nhà.</summary>
    public IReadOnlyList<string> List { get; private set; } = [];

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

        Use(data.CanBang.DungDuoc);
    }

    public void Use(IReadOnlyList<string> buildable)
    {
        if (List == buildable) return;
        List = buildable;
        var bar = GetNode<Control>("Bar/Slots");
        foreach (Node old in bar.GetChildren())
        {
            bar.RemoveChild(old);
            old.QueueFree();
        }
        _page = 0;
        _slots.Clear();
        _fillers.Clear();
        _contents.Clear();
        if (_data.CanBang.NhaMinh != null)
        {
            Button home = new() { Text = _display.Chu["nha.nut"], ThemeTypeVariation = "Slot", FocusMode = FocusModeEnum.None };
            home.Pressed += AskHome;
            bar.AddChild(home);
        }
        int pages = (buildable.Count + Slots - 1) / Slots;
        if (pages > 1) bar.AddChild(PageButton("‹ Q", -1));
        for (int i = 0; i < pages * Slots; i++)
        {
            // Không nhận tiêu điểm, để Enter và phím mũi tên luôn dành cho bóng.
            Button slot = new() { ThemeTypeVariation = "Slot", ToggleMode = true, FocusMode = FocusModeEnum.None, SizeFlagsHorizontal = SizeFlags.ExpandFill };
            bar.AddChild(slot);
            slot.Disabled = i >= buildable.Count;
            if (slot.Disabled)
            {
                _fillers.Add(slot);
                continue;
            }
            int index = i;
            slot.Pressed += () => Picked?.Invoke(index);
            slot.AddChild(SlotContent(_data.CongTrinh[buildable[i]]));
            // Phím số để chọn, ở góc trên trái của ô, đếm lại từ 1 mỗi trang.
            Label number = SlotLabel($"{i % Slots + 1}");
            number.Position = new Vector2(12, 4);
            slot.AddChild(number);
            _slots.Add(slot);
        }
        if (pages > 1) bar.AddChild(PageButton("E ›", 1));
        ShowPage(0);
    }

    /// <summary>Ô thứ mấy của trang đang hiện, đếm từ 0, là công trình thứ mấy. Null nếu ô trống.</summary>
    public int? IndexAt(int slot) => _page * Slots + slot is var index && index < _slots.Count ? index : null;

    /// <summary>Sang trang kế hoặc trang trước, hết thì vòng lại. Công trình đang cầm vẫn giữ.</summary>
    public void TurnPage(int step)
    {
        int pages = (_slots.Count + Slots - 1) / Slots;
        ShowPage((_page + step + pages) % pages);
    }

    private void ShowPage(int page)
    {
        _page = page;
        for (int i = 0; i < _slots.Count; i++) _slots[i].Visible = i / Slots == page;
        foreach (Button filler in _fillers) filler.Visible = (_slots.Count - 1) / Slots == page;
    }

    private Button PageButton(string text, int step)
    {
        Button button = new() { Text = text, ThemeTypeVariation = "Slot", FocusMode = FocusModeEnum.None, CustomMinimumSize = new Vector2(72, 0) };
        button.Pressed += () => TurnPage(step);
        return button;
    }

    /// <summary>
    /// Công trình của cấp sau vẫn hiện đủ tới tận đình làng, để biết làng còn lớn tới đâu, nhưng chỉ là bóng đen kèm cấp sẽ mở.
    /// Nó làm được gì, giá bao nhiêu thì lúc mở mới biết.
    /// </summary>
    public void ShowLevel(int level)
    {
        foreach ((int i, (Control picture, Control cost, Control unlock)) in _contents.Index())
        {
            bool locked = _data.CongTrinh[List[i]].CapLang > level;
            picture.Modulate = locked ? Silhouette : Colors.White;
            (cost.Visible, unlock.Visible) = (!locked, locked);
        }
    }

    public void Select(int index)
    {
        for (int i = 0; i < _slots.Count; i++) _slots[i].SetPressedNoSignal(i == index);
        ShowPage(index / Slots);
    }

    /// <param name="ground">Nền của công trình trên màn hình; nhãn nằm ngay phía trên nó.</param>
    /// <param name="locked">Chưa tới cấp thì chỉ cho thấy cái bóng và một câu gợi.</param>
    public void ShowInfo(CongTrinh def, string status, bool good, bool locked, Rect2 ground)
    {
        _picture.Texture = _icons.FinishedPicture(def);
        _picture.Visible = _picture.Texture != null;
        _picture.Modulate = locked ? Silhouette : Colors.White;
        _swatch.Visible = !_picture.Visible;
        _swatch.Color = new Color(_display.BuildingColor(def.Id, def.Hinh[^1])!);
        _name.Text = _display.Chu[$"cong_trinh.{def.Id}"];
        _size.Text = _display.Text("dung.kich_thuoc", ("cot", def.KichThuoc.Cols), ("hang", def.KichThuoc.Rows));
        _use.Text = locked ? $"“{_display.Chu[$"goi.{def.Id}"]}”" : _display.Chu[$"mo_ta.{def.Id}"];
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
        Control picture = _icons.Building(def) ?? Edged(new ColorRect { Color = new Color(_display.BuildingColor(def.Id, def.Hinh[^1])!), CustomMinimumSize = new Vector2(12 * def.KichThuoc.Cols, 12 * def.KichThuoc.Rows) });
        rows.AddChild(picture);
        // Tên dài hơn ô thì cắt bằng ba chấm; tên đủ có ở bảng của công trình.
        Label name = SlotLabel(_display.Chu[$"cong_trinh.{def.Id}"]);
        name.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
        rows.AddChild(name);

        HBoxContainer cost = new() { MouseFilter = MouseFilterEnum.Ignore, Alignment = BoxContainer.AlignmentMode.Center };
        foreach ((string item, int amount) in def.ChiPhi)
        {
            Control icon = _icons.Small($"mon.{item}", 20);
            cost.AddChild(icon is ColorRect square ? Edged(square) : icon);
            cost.AddChild(SlotLabel(amount.ToString()));
        }
        rows.AddChild(cost);
        Label unlock = SlotLabel(_display.Text("dung.cap", ("cap", def.CapLang)));
        unlock.Hide();
        rows.AddChild(unlock);
        _contents.Add((picture, cost, unlock));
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
