using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>Cảnh gốc: nạp dữ liệu, mở ván, đưa phím vào lõi đúng số bước mỗi giây, báo cho phần hình khi có thay đổi.</summary>
public partial class Main : Node2D
{
    private Simulation? _sim;
    private WorldView _world = null!;
    private PlayerView _player = null!;
    private Hud _hud = null!;

    public override void _Ready()
    {
        Dictionary<string, string> files = DataFiles.ReadAll();
        GameData data;
        DisplayData display;
        try
        {
            data = GameData.Load(files);
            display = DisplayData.Load(files, data);
        }
        catch (DataException e)
        {
            GD.PrintErr($"Dữ liệu sai:\n{e.Message}");
            GetTree().Quit(1);
            return;
        }

        Engine.PhysicsTicksPerSecond = data.CanBang.BuocMoiGiay;
        _sim = Simulation.NewGame(data);
        _world = GetNode<WorldView>("World");
        _player = GetNode<PlayerView>("Player");
        _hud = GetNode<Hud>("Hud");
        _world.Setup(data, display, _sim);
        GetNode<TargetView>("Target").Setup(data, _sim);
        _player.Setup(data, display, _sim);
        _hud.Setup(data, display, _sim, _player);
        _hud.SleepConfirmed += () => Execute(new Interact());
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_sim == null || _hud.Asking) return;
        // Giữ E thì làm tiếp việc kế, trừ ngủ. Bấm một cái ngắn hơn mọi việc nên vẫn chỉ làm một việc.
        if (Input.IsPhysicalKeyPressed(Key.E) && _sim.PeekInteract() is { ActionId: not RuleIds.Ngu }) Execute(new Interact());
        _sim.Step(new MoveInput(Axis(Key.A, Key.Left, Key.D, Key.Right), Axis(Key.W, Key.Up, Key.S, Key.Down)));
        _player.OnStepped();
        HandleEvents();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (_sim == null || _hud.Asking || @event is not InputEventKey { Pressed: true, Echo: false, PhysicalKeycode: Key.E }) return;
        if (_sim.PeekInteract()?.ActionId == RuleIds.Ngu) _hud.AskSleep();
        else Execute(new Interact());
    }

    private void Execute(ICommand command)
    {
        _hud.ShowResult(_sim!.Execute(command));
        HandleEvents();
    }

    private void HandleEvents()
    {
        IReadOnlyList<IGameEvent> events = _sim!.DrainEvents();
        if (events.Count == 0) return;
        if (events.Any(e => e is DayStarted)) _player.OnMovedAway();
        _world.QueueRedraw();
        _player.QueueRedraw();
        _hud.OnChanged();
    }

    private static int Axis(Key minus, Key minusArrow, Key plus, Key plusArrow) =>
        (Pressed(plus, plusArrow) ? 1 : 0) - (Pressed(minus, minusArrow) ? 1 : 0);

    // Theo vị trí phím, để WASD đúng chỗ trên mọi kiểu bàn phím.
    private static bool Pressed(Key a, Key b) => Input.IsPhysicalKeyPressed(a) || Input.IsPhysicalKeyPressed(b);
}
