using System;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>Giờ, ngày, tên việc của phím E và câu hỏi trước khi ngủ. Khung ở mục 6.5 của ART_UI_SPEC.md.</summary>
public partial class Hud : CanvasLayer
{
    private GameData _data = null!;
    private DisplayData _display = null!;
    private ISimulation? _sim;
    private Label _clock = null!, _day = null!, _actionName = null!;
    private Control _action = null!, _ask = null!;
    private Button _yes = null!;

    /// <summary>Người chơi đồng ý đi ngủ.</summary>
    public event Action? SleepConfirmed;

    /// <summary>Đang chờ trả lời. Trong lúc này giờ trong game dừng.</summary>
    public bool Asking => _ask.Visible;

    public void Setup(GameData data, DisplayData display, ISimulation sim)
    {
        (_data, _display, _sim) = (data, display, sim);
        _clock = GetNode<Label>("Clock/Label");
        _day = GetNode<Label>("Day/Label");
        _action = GetNode<Control>("Action");
        _actionName = GetNode<Label>("Action/Label");
        _ask = GetNode<Control>("Ask");
        _yes = GetNode<Button>("Ask/Panel/Rows/Buttons/Yes");
        var no = GetNode<Button>("Ask/Panel/Rows/Buttons/No");

        GetNode<Label>("Ask/Panel/Rows/Question").Text = display.Chu["hoi.ngu"];
        _yes.Text = display.Chu["nut.ngu"];
        no.Text = display.Chu["nut.thoi"];
        _yes.Pressed += () =>
        {
            _ask.Hide();
            SleepConfirmed?.Invoke();
        };
        no.Pressed += _ask.Hide;
        Show();
    }

    public void AskSleep()
    {
        _ask.Show();
        _yes.GrabFocus();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (_sim == null || !Asking || @event is not InputEventKey { Pressed: true, PhysicalKeycode: Key.Escape }) return;
        _ask.Hide();
        GetViewport().SetInputAsHandled();
    }

    public override void _Process(double delta)
    {
        if (_sim == null) return;
        _clock.Text = _data.CanBang.TimeAt(_sim.State.BuocTrongNgay).ToString();
        _day.Text = _display.Chu["hud.ngay"].Replace("{ngay}", _sim.State.Ngay.ToString());

        Hint? hint = Asking ? null : _sim.PeekInteract();
        _action.Visible = hint != null;
        if (hint is not { } h) return;
        _actionName.Text = $"E: {_display.Chu[$"viec.{h.ActionId}"]}";
        _action.ResetSize();

        // Ngay dưới ô được tác động, không che công trình phía trên nó.
        Vector2 below = GetViewport().GetCanvasTransform() * (new Vector2(h.Tile.X + 0.5f, h.Tile.Y + 1) * WorldView.TilePx);
        Vector2 room = GetViewport().GetVisibleRect().Size - _action.Size;
        _action.Position = (below + new Vector2(-_action.Size.X / 2, 8)).Clamp(Vector2.Zero, room).Round();
    }
}
