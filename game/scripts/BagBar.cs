using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>Túi đồ nhẹ ở đáy màn hình. Bấm vào một ô hoặc phím số để chọn món dùng trước.</summary>
public partial class BagBar : HBoxContainer
{
    private const int SlotPx = 84, SwatchPx = 30;

    private DisplayData _display = null!;
    private IReadOnlyList<SoHang> _shown = [];

    /// <summary>Người chơi muốn chọn món này.</summary>
    public event Action<string>? Picked;

    public void Setup(DisplayData display) => _display = display;

    public void ShowBag(IReadOnlyList<SoHang> bag, string? selected)
    {
        if (!bag.SequenceEqual(_shown))
        {
            _shown = [.. bag];
            foreach (Node old in GetChildren())
            {
                RemoveChild(old);
                old.QueueFree();
            }
            for (int i = 0; i < bag.Count; i++) AddChild(Slot(bag[i], i));
        }
        for (int i = 0; i < bag.Count; i++) GetChild<Button>(i).SetPressedNoSignal(bag[i].Mon == selected);
    }

    /// <summary>Phím số thứ mấy, đếm từ 0. Ô trống thì thôi.</summary>
    public void PickSlot(int index)
    {
        if (index < _shown.Count) Picked?.Invoke(_shown[index].Mon);
    }

    private Button Slot(SoHang goods, int index)
    {
        // Không nhận tiêu điểm, để phím mũi tên và Enter không bao giờ rơi vào túi.
        Button slot = new()
        {
            ThemeTypeVariation = "Slot", ToggleMode = true, FocusMode = FocusModeEnum.None, CustomMinimumSize = new Vector2(SlotPx, SlotPx),
            TooltipText = _display.Chu[$"mon.{goods.Mon}"],
        };
        slot.Pressed += () => PickSlot(index);
        slot.AddChild(new ColorRect
        {
            Color = new Color(_display.MauTam[$"mon.{goods.Mon}"]), MouseFilter = MouseFilterEnum.Ignore,
            Size = new Vector2(SwatchPx, SwatchPx), Position = new Vector2((SlotPx - SwatchPx) / 2, 14),
        });
        slot.AddChild(Corner($"{index + 1}", LayoutPreset.TopLeft));
        slot.AddChild(Corner(goods.So.ToString(), LayoutPreset.BottomRight));
        return slot;
    }

    private static Label Corner(string text, LayoutPreset corner)
    {
        Label label = new() { Text = text, ThemeTypeVariation = "SlotLabel" };
        label.SetAnchorsAndOffsetsPreset(corner, LayoutPresetMode.Minsize, 7);
        return label;
    }
}
