using System;
using Godot;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>Bảng cài đặt: chỉnh nhạc, tiếng nền, tiếng động, và các nút mở việc khác. Đang mở thì giờ trong game dừng.</summary>
public partial class VolumePanel : CenterContainer
{
    private const int ButtonWidth = 420;

    private Control _rows = null!;
    private Button _close = null!;

    public override void _Ready()
    {
        _rows = GetNode<Control>("Panel/Rows/Items");
        _close = GetNode<Button>("Panel/Rows/Close");
        _close.Pressed += Hide;
    }

    /// <param name="onEffects">Gọi khi đổi mức tiếng động, để phát thử một tiếng.</param>
    public void Setup(DisplayData display, Action onEffects)
    {
        GetNode<Label>("Panel/Rows/Title").Text = display.Chu["am.tieu_de"];
        _close.Text = display.Chu["nut.xong"];
        AddRow(display.Chu["am.nhac"], Volumes.Music);
        AddRow(display.Chu["am.nen"], Volumes.Ambience);
        AddRow(display.Chu["am.dong"], Volumes.Effects, onEffects);
    }

    /// <summary>Thêm một nút ở cuối bảng. Bấm thì bảng này đóng lại rồi mới làm việc ấy.</summary>
    public void AddButton(string text, Action onPressed)
    {
        Button button = new() { Text = text, CustomMinimumSize = new Vector2(ButtonWidth, 0), SizeFlagsHorizontal = SizeFlags.ShrinkCenter };
        button.Pressed += () =>
        {
            Hide();
            onPressed();
        };
        _close.AddSibling(button);
        _close.GetParent().MoveChild(_close, -1);
    }

    public void Open()
    {
        Show();
        _rows.GetChild<Control>(1).GrabFocus();
    }

    private void AddRow(string name, string bus, Action? onChange = null)
    {
        HSlider slider = new()
        {
            MaxValue = Volumes.Max, Step = 1, Value = Volumes.Of(bus), CustomMinimumSize = new Vector2(420, 48), SizeFlagsVertical = SizeFlags.ShrinkCenter,
        };
        Label level = new() { Text = $"{slider.Value}", CustomMinimumSize = new Vector2(48, 0), HorizontalAlignment = HorizontalAlignment.Right };
        slider.ValueChanged += value =>
        {
            level.Text = $"{value}";
            Volumes.Set(bus, (int)value);
            onChange?.Invoke();
        };
        _rows.AddChild(new Label { Text = name });
        _rows.AddChild(slider);
        _rows.AddChild(level);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!Visible || @event is not InputEventKey { Pressed: true } key) return;
        // Mọi phím đều dừng ở đây, như ở bảng chọn.
        GetViewport().SetInputAsHandled();
        if (key.PhysicalKeycode is Key.Escape && !key.Echo) Hide();
    }
}
