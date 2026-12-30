using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace VeLang.Game;

/// <summary>Một dòng để chọn: biểu tượng, tên, và một chi tiết ngắn ở bên phải như số lượng hoặc giá.</summary>
/// <param name="Icon">Khóa trong <c>mau_tam.json</c> của thứ được nói tới.</param>
/// <param name="Adjust">Hai nút bớt, thêm ở cuối dòng, phím mũi tên trái phải cũng được; nhận -1 hoặc 1. Null là dòng thường.</param>
public sealed record Choice(string Name, string Detail, Action Pick, string? Icon = null, bool Enabled = true, Action<int>? Adjust = null);

/// <summary>Bảng giữa màn hình để chọn một dòng bằng chuột, mũi tên hoặc phím số. Đang mở thì giờ trong game dừng.</summary>
public partial class ChoicePanel : CenterContainer
{
    private const int SwatchPx = 28, Width = 900, RowHeight = 60, AdjustPx = 44;
    private const int FacePx = 192, Margin = 24;

    /// <summary>Dài hơn thế này thì cuộn. Không chia hết cho một dòng, để dòng cuối hở một nửa và nhìn là biết còn nữa.</summary>
    private const int MostHeight = 750;

    /// <summary>Dòng không bấm được có nền tối, nên chữ phải sáng mới đọc được.</summary>
    private static readonly Color DisabledText = new("#FFF8E8", 0.6f);

    private Icons _icons = null!;
    private Label _title = null!, _note = null!;
    private ScrollContainer _scroll = null!;
    private Control _rows = null!;
    private Button _close = null!;
    private Func<IReadOnlyList<Choice>> _choices = null!;
    private Func<string>? _noteText;
    private Func<Texture2D?>? _faceOf;
    private TextureRect _face = null!;
    private bool _stays;

    public override void _Ready()
    {
        _title = GetNode<Label>("Panel/Rows/Title");
        _note = GetNode<Label>("Panel/Rows/Note");
        _scroll = GetNode<ScrollContainer>("Panel/Rows/Scroll");
        _rows = _scroll.GetNode<Control>("Items");
        _close = GetNode<Button>("Panel/Rows/Close");
        _close.Pressed += Hide;
        _face = new TextureRect
        {
            CustomMinimumSize = new Vector2(FacePx, FacePx), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            SizeFlagsHorizontal = SizeFlags.ShrinkCenter, TextureFilter = TextureFilterEnum.Nearest, Visible = false,
        };
        Node rows = _note.GetParent();
        rows.AddChild(_face);
        rows.MoveChild(_face, _note.GetIndex());
    }

    public void Setup(Icons icons) => _icons = icons;

    /// <param name="choices">Được gọi lại sau mỗi lần chọn nếu bảng còn mở, để số liệu luôn mới.</param>
    /// <param name="stays">Chọn xong thì bảng vẫn mở, ví dụ khi mua bán.</param>
    /// <param name="note">Dòng nhỏ dưới tiêu đề.</param>
    public void Open(string title, string close, Func<IReadOnlyList<Choice>> choices, bool stays = false, Func<string>? note = null, Func<Texture2D?>? face = null)
    {
        (_title.Text, _close.Text, _choices, _stays, _noteText, _faceOf) = (title, close, choices, stays, note, face);
        Show();
        Fill(focus: null);
    }

    /// <param name="focus">Dòng vừa bấm, null khi mới mở bảng.</param>
    private void Fill(int? focus)
    {
        _note.Text = _noteText?.Invoke() ?? "";
        _note.Visible = _note.Text != "";
        _face.Texture = _faceOf?.Invoke();
        _face.Visible = _face.Texture != null;
        foreach (Node old in _rows.GetChildren())
        {
            _rows.RemoveChild(old);
            old.QueueFree();
        }
        IReadOnlyList<Choice> choices = _choices();
        for (int i = 0; i < choices.Count; i++) _rows.AddChild(Row(choices[i], i));
        // Lời ghi nhiều dòng thì danh sách co lại, để tiêu đề và nút đóng không tràn khỏi màn hình.
        _scroll.CustomMinimumSize = new Vector2(Width, 0);
        float room = GetViewportRect().Size.Y - GetNode<Control>("Panel").GetCombinedMinimumSize().Y - Margin;
        _scroll.CustomMinimumSize = new Vector2(Width, Mathf.Min(_rows.GetCombinedMinimumSize().Y, Mathf.Min(MostHeight, room)));

        // Dòng vừa bấm hết bấm được thì về nút đóng, để bấm Enter liền tay không chọn nhầm dòng khác.
        Button? next = focus is { } picked
            ? _rows.GetChildOrNull<Button>(picked) is { Disabled: false } same ? same : null
            : _rows.GetChildren().Cast<Button>().FirstOrDefault(b => !b.Disabled);
        (next ?? _close).GrabFocus();
    }

    private Button Row(Choice choice, int index)
    {
        Button row = new() { CustomMinimumSize = new Vector2(0, RowHeight), Disabled = !choice.Enabled };
        HBoxContainer content = new() { MouseFilter = MouseFilterEnum.Ignore };
        content.SetAnchorsPreset(LayoutPreset.FullRect);
        content.AddThemeConstantOverride("separation", 16);
        content.OffsetLeft = 20;
        content.OffsetRight = -20;
        content.AddChild(Text(index < 9 ? $"{index + 1}" : " "));
        if (choice.Icon is { } icon) content.AddChild(_icons.Small(icon, SwatchPx));
        Label name = Text(choice.Name);
        name.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        content.AddChild(name);
        content.AddChild(Text(choice.Detail));
        if (choice.Adjust != null) AddAdjusting(row, content, choice.Adjust, index);
        row.AddChild(content);
        if (!choice.Enabled)
            foreach (Label label in content.GetChildren().OfType<Label>()) label.AddThemeColorOverride("font_color", DisabledText);
        row.Pressed += () => Pick(choice, index);
        return row;
    }

    /// <summary>Chỉnh xong thì bảng vẫn mở, kể cả khi chọn dòng là đóng bảng.</summary>
    private void AddAdjusting(Button row, HBoxContainer content, Action<int> adjust, int index)
    {
        void By(int change)
        {
            adjust(change);
            Fill(index);
        }
        foreach ((string sign, int change) in ((string, int)[])[("−", -1), ("+", 1)])
        {
            Button button = new() { Text = sign, FocusMode = FocusModeEnum.None, CustomMinimumSize = new Vector2(AdjustPx, AdjustPx), SizeFlagsVertical = SizeFlags.ShrinkCenter };
            button.Pressed += () => By(change);
            content.AddChild(button);
        }
        row.GuiInput += input =>
        {
            int change = input.IsActionPressed("ui_left", allowEcho: true) ? -1 : input.IsActionPressed("ui_right", allowEcho: true) ? 1 : 0;
            if (change == 0) return;
            row.AcceptEvent();
            By(change);
        };
    }

    private void Pick(Choice choice, int index)
    {
        if (!_stays) Hide();
        choice.Pick();
        if (Visible) Fill(index);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!Visible || @event is not InputEventKey { Pressed: true } key) return;
        // Mọi phím đều dừng ở đây, để bấm E hay B lúc bảng đang mở không làm gì ở phía sau.
        GetViewport().SetInputAsHandled();
        if (key.PhysicalKeycode == Key.Escape || (key.PhysicalKeycode == Key.E && !key.Echo)) Hide();
        else if (!key.Echo && key.PhysicalKeycode is >= Key.Key1 and <= Key.Key9)
        {
            int index = (int)(key.PhysicalKeycode - Key.Key1);
            if (index < _rows.GetChildCount() && _rows.GetChild<Button>(index) is { Disabled: false } row) row.EmitSignal(BaseButton.SignalName.Pressed);
        }
    }

    private static Label Text(string text) => new() { Text = text, ThemeTypeVariation = "SlotLabel", MouseFilter = MouseFilterEnum.Ignore, SizeFlagsVertical = SizeFlags.ShrinkCenter };
}
