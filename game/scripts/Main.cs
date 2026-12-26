using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Cảnh gốc: nạp dữ liệu, mở bản lưu, đưa phím vào lõi đúng số bước mỗi giây, báo cho phần hình khi có thay đổi,
/// lưu khi sang ngày mới và khi đóng cửa sổ.
/// </summary>
public partial class Main : Node2D
{
    private Simulation? _sim;
    private GameData _data = null!;
    private DisplayData _display = null!;
    private SaveSlot _save = null!;
    private WorldView _world = null!;
    private PlayerView _player = null!;
    private StandingView _standing = null!;
    private Hud _hud = null!;
    private BuildView _build = null!;
    private BagBar _bag = null!;
    private ChoicePanel _choice = null!;
    private TalkMenu _talk = null!;
    private SoundPlayer _sound = null!;
    private VolumePanel _volume = null!;

    public override void _Ready()
    {
        Dictionary<string, string> files = DataFiles.ReadAll();
        GameData data;
        SoundData sounds;
        try
        {
            _data = data = GameData.Load(files);
            _display = DisplayData.Load(files, data);
            sounds = SoundData.Load(files, data);
        }
        catch (DataException e)
        {
            GD.PrintErr($"Dữ liệu sai:\n{e.Message}");
            GetTree().Quit(1);
            return;
        }

        Engine.PhysicsTicksPerSecond = data.CanBang.BuocMoiGiay;
        _hud = GetNode<Hud>("Hud");
        _save = new SaveSlot(data);
        (_sim, string? news) = _save.Open();
        if (_sim == null)
        {
            _hud.Block(_display.Chu[news!]);
            return;
        }
        Pictures pictures = new();
        Icons icons = new(_display, pictures);
        _world = GetNode<WorldView>("World");
        _player = GetNode<PlayerView>("Player");
        _world.Setup(data, _display, pictures, _sim);
        GetNode<TargetView>("Target").Setup(data, _sim);
        _player.Setup(data, pictures, _sim);
        _standing = GetNode<StandingView>("Standing");
        _standing.Setup(data, _display, pictures, _sim, _player);
        _choice = GetNode<ChoicePanel>("Hud/Choice");
        _choice.Setup(icons);
        _bag = GetNode<BagBar>("Hud/Bag");
        _bag.Setup(_display, icons);
        _bag.Picked += item => Execute(new SelectItem(item));
        GetNode<WeatherView>("Sky/Weather").Setup(_sim);
        _hud.Setup(data, _display, icons, _sim, _player);
        _build = GetNode<BuildView>("Build");
        BuildPanel panel = GetNode<BuildPanel>("Hud/Build");
        panel.Setup(data, _display, icons);
        _build.Setup(data, _display, pictures, _sim, _standing, _player, panel, Execute);
        Volumes.Load();
        _sound = GetNode<SoundPlayer>("Sound");
        _sound.Setup(data, sounds, _sim);
        _volume = GetNode<VolumePanel>("Hud/Volume");
        _volume.Setup(_display, () => _sound.Play(SoundData.Nut));
        _talk = new TalkMenu(data, _display, _sim, _choice, Execute);
        if (news != null) _hud.ShowNews(_display.Chu[news]);
        if (_sim.State is { Ngay: 1, BuocTrongNgay: 0 }) _hud.ShowNews(_display.Chu["tin.mo_dau"]);
    }

    public override void _Notification(int what)
    {
        if (what == NotificationWMCloseRequest && _sim != null) _save.Write(_sim);
    }

    /// <summary>Đang hỏi hoặc đang dựng nhà thì giờ trong game dừng.</summary>
    private bool Paused => _hud.Asking || _build.Active || _choice.Visible || _volume.Visible;

    public override void _Process(double delta)
    {
        if (_sim == null) return;
        float part = Paused ? 1 : (float)Engine.GetPhysicsInterpolationFraction();
        _player.ShowAt(part);
        _standing.ShowAt(part);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_sim == null || Paused) return;
        // Giữ E thì làm tiếp việc kế, trừ việc phải hỏi trước. Bấm một cái ngắn hơn mọi việc nên vẫn chỉ làm một việc.
        if (Input.IsPhysicalKeyPressed(Key.E) && _sim.PeekInteract() is { } hint && !RuleIds.AskingActions.Contains(hint.ActionId)) Work();
        _sim.Step(new MoveInput(Axis(Key.A, Key.Left, Key.D, Key.Right), Axis(Key.W, Key.Up, Key.S, Key.Down)));
        _player.OnStepped();
        _standing.OnStepped();
        _sound.OnStepped();
        HandleEvents();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (_sim == null || _hud.Asking || @event is not InputEventKey { Pressed: true, Echo: false } key) return;
        switch (key.PhysicalKeycode)
        {
            case Key.B when _build.Active: _build.Close(); break;
            case Key.B when !_data.BanDo[_sim.Region.BanDo].DungNha: _hud.ShowResult(Result.VUNG_KHONG_DUNG_NHA); break;
            case Key.B: _build.Open(); break;
            case Key.E when _build.Active: break;
            case Key.E when _sim.PeekInteract()?.ActionId == RuleIds.Ngu: _hud.Ask("hoi.ngu", "nut.ngu", () => Work()); break;
            case Key.E when _sim.PeekInteract()?.ActionId == RuleIds.LayHang: ChooseGoods(); break;
            case Key.E when _sim.PeekInteract()?.ActionId == RuleIds.MuaBan: Trade(); break;
            case Key.E when _sim.TalkHere() is { } talk:
                _sound.Play(SoundData.MoBang);
                _talk.Open(talk);
                break;
            case Key.E: if (!Work()) _sound.Play(SoundData.KhongDuoc); break;
            case Key.Q when !_build.Active: if (Execute(new PutDown()) == Result.OK) _sound.Play(SoundData.DatXuong); break;
            case Key.Escape when !_build.Active: _volume.Open(); break;
            case >= Key.Key1 and <= Key.Key9 when !_build.Active: _bag.PickSlot((int)(key.PhysicalKeycode - Key.Key1)); break;
            case Key.F10 when !_build.Active: _hud.Ask("hoi.choi_lai", "nut.choi_lai", StartOver, careful: true); break;
        }
    }

    /// <summary>Làm việc mà phím E đang báo, không được thì nói vì sao.</summary>
    /// <returns>Sai nếu có lời báo vì sao không được.</returns>
    private bool Work() => !_hud.ShowResult(Execute(new Interact()));

    /// <summary>Hỏi muốn lấy món nào trong kho đang đứng trước.</summary>
    private void ChooseGoods()
    {
        _sound.Play(SoundData.MoBang);
        IReadOnlyDictionary<string, int> stock = _sim!.StockHere()!;
        _choice.Open(_display.Chu["hoi.lay_hang"], _display.Chu["nut.thoi"], () =>
        [
            .. _data.Mon.Keys.Where(item => stock.GetValueOrDefault(item) > 0).Select(item => new Choice(_display.Chu[$"mon.{item}"], stock[item].ToString(),
                () => Execute(new TakeGoods(item)), $"mon.{item}")),
        ]);
    }

    private void Trade()
    {
        _sound.Play(SoundData.MoBang);
        TradeMenu menu = new(_data, _display, _sim!, Execute);
        _choice.Open(_display.Chu["hoi.mua_ban"], _display.Chu["nut.thoi"], menu.Choices, stays: true, menu.Note);
    }

    /// <summary>Chỉ có trong Mốc 1, để chơi thử lại từ đầu.</summary>
    private void StartOver()
    {
        _sim = null;
        _save.Delete();
        GetTree().ReloadCurrentScene();
    }

    private Result Execute(ICommand command)
    {
        Result result = _sim!.Execute(command);
        HandleEvents();
        return result;
    }

    private void HandleEvents()
    {
        IReadOnlyList<IGameEvent> events = _sim!.DrainEvents();
        if (events.Count == 0) return;
        bool morning = events.Any(e => e is DayStarted);
        if (morning) _hud.ForgetNews();
        // Tin vui lớn nhất hiện trước, cùng lúc với nhạc mừng của nó.
        foreach (VillageLevelUp up in events.OfType<VillageLevelUp>()) _hud.ShowLevelUp(up.Level);
        foreach (VillagerArrived arrived in events.OfType<VillagerArrived>()) _hud.ShowArrival(arrived.VillagerId);
        if (morning && _sim.IsRaining) _hud.ShowNews(_display.Chu["tin.mua"]);
        if (morning && _sim.BoatIsHere) _hud.ShowNews(_display.Chu["tin.thuyen"]);
        foreach (RuinLayerCleared cleared in events.OfType<RuinLayerCleared>())
            if (cleared.Relic is { } relic) _hud.ShowRelic(relic);
        if (morning || events.Any(e => e is RegionEntered)) _player.OnMovedAway();
        if (morning && _save.Write(_sim) is { } problem) _hud.ShowNews(_display.Chu[problem]);
        _sound.OnEvents(events);
        _world.QueueRedraw();
        _hud.OnChanged();
    }

    private static int Axis(Key minus, Key minusArrow, Key plus, Key plusArrow) =>
        (Pressed(plus, plusArrow) ? 1 : 0) - (Pressed(minus, minusArrow) ? 1 : 0);

    // Theo vị trí phím, để WASD đúng chỗ trên mọi kiểu bàn phím.
    private static bool Pressed(Key a, Key b) => Input.IsPhysicalKeyPressed(a) || Input.IsPhysicalKeyPressed(b);
}
