using VeLang.Data;

namespace VeLang.Core;

/// <summary>Cửa vào duy nhất của lõi, mục 2.4 của MILESTONE_1_PLAN.md. Các hàm khác thêm dần theo đầu việc.</summary>
public interface ISimulation
{
    /// <summary>Presentation chỉ đọc.</summary>
    GameState State { get; }

    /// <summary>Nền, tài nguyên và chỗ đi được ở thời điểm hiện tại.</summary>
    VillageMap Map { get; }

    /// <summary>Gọi đúng <c>buoc_moi_giay</c> lần mỗi giây thật.</summary>
    void Step(MoveInput move);

    /// <summary>Gọi giữa hai bước.</summary>
    Result Execute(ICommand command);

    /// <summary>Kết quả mà <see cref="Execute"/> sẽ trả về, không đổi gì.</summary>
    Result Check(ICommand command);

    /// <summary>Phím E sẽ làm gì, ở ô nào; null nếu không có gì.</summary>
    Hint? PeekInteract();

    /// <summary>Lấy các sự kiện phát ra từ lần gọi trước.</summary>
    IReadOnlyList<IGameEvent> DrainEvents();
}

public sealed class Simulation : ISimulation
{
    private readonly GameData _data;
    private readonly TimeSystem _time;
    private readonly MovementSystem _movement;
    private readonly List<IGameEvent> _events = [];

    internal Simulation(GameData data, GameState state)
    {
        _data = data;
        State = state;
        Map = new VillageMap(data, state);
        _time = new TimeSystem(data, state);
        _movement = new MovementSystem(data, state, Map);
    }

    public GameState State { get; }
    public VillageMap Map { get; }

    /// <summary>Ván mới trên bản đồ đầu tiên có chỗ ngủ, người chơi đứng ở ô cửa nhà mình.</summary>
    public static Simulation NewGame(GameData data)
    {
        BanDo map = data.BanDo.Values.First(data.HasBed);
        GameState state = new(map.LangId, map.VungId, map.Id);
        foreach (CongTrinhCoSan c in map.CongTrinh)
            state.CongTrinhList.Add(new TrangThaiCongTrinh(state.IdKe++, c.Loai, c.O, data.CongTrinh[c.Loai].SoDem));

        Simulation sim = new(data, state);
        sim.PutPlayerAtHome();
        return sim;
    }

    public void Step(MoveInput move)
    {
        _time.Step();
        _movement.Step(move);
    }

    public Result Check(ICommand command) => command switch
    {
        Interact => PeekInteract() == null ? Result.KHONG_CO_GI : Result.OK,
        Sleep => Result.OK,
        _ => throw new ArgumentException($"Lệnh lạ: {command}.", nameof(command)),
    };

    public Result Execute(ICommand command)
    {
        Result result = Check(command);
        // Tới T3, ngủ là việc duy nhất của phím E.
        if (result == Result.OK) SleepUntilMorning();
        return result;
    }

    public Hint? PeekInteract()
    {
        // Ô trước mặt trước, không có gì để làm mới tới ô đang đứng.
        foreach (Tile t in (Tile[])[_movement.FacedTile(), _movement.StandingTile()])
            if (ActionAt(t) is { } action) return new Hint(action, t);
        return null;
    }

    public IReadOnlyList<IGameEvent> DrainEvents()
    {
        IGameEvent[] events = [.. _events];
        _events.Clear();
        return events;
    }

    internal IEnumerable<Tile> PlayerTiles() => _movement.TouchedTiles();

    /// <summary>Việc đầu tiên hợp lệ trên một ô, theo thứ tự của bảng phím E ở mục 3.</summary>
    private string? ActionAt(Tile t) => BedDoors().Contains(t) ? RuleIds.Ngu : null;

    /// <summary>Một đêm, mục 2.5 của MILESTONE_1_PLAN.md.</summary>
    private void SleepUntilMorning()
    {
        // Chạy nốt ngày, người chơi đứng yên, để ngủ sớm không mất việc của dân làng.
        while (!_time.DayIsOver) Step(default);
        _time.StartNextDay();
        PutPlayerAtHome();
        _events.Add(new DayStarted(State.Ngay));
    }

    private void PutPlayerAtHome()
    {
        Tile door = BedDoors().First();
        (State.NguoiChoi.X, State.NguoiChoi.Y) = (door.X + 0.5, door.Y + 0.5);
    }

    /// <summary>Ô cửa của mọi công trình có <c>cho_ngu</c>.</summary>
    private IEnumerable<Tile> BedDoors() =>
        from c in State.CongTrinh
        let def = _data.CongTrinh[c.Loai]
        where def.ChoNgu
        select def.DoorAt(c.O);
}
