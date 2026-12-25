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

    /// <summary>Phím E sẽ làm gì, ở ô nào; null nếu không có gì hoặc người chơi đang làm dở việc khác.</summary>
    Hint? PeekInteract();

    /// <summary>Người này đang ở trong nhà mình, nên không thấy trên đường.</summary>
    bool IsHome(TrangThaiDanLang villager);

    /// <summary>Vật liệu còn thiếu để dựng, rỗng nếu đủ.</summary>
    IReadOnlyDictionary<string, int> Missing(string defId);

    /// <summary>Lấy các sự kiện phát ra từ lần gọi trước.</summary>
    IReadOnlyList<IGameEvent> DrainEvents();

    /// <summary>Bản sao sâu của trạng thái, để lưu.</summary>
    GameState Snapshot();
}

public sealed class Simulation : ISimulation
{
    private readonly GameData _data;
    private readonly TimeSystem _time;
    private readonly MovementSystem _movement;
    private readonly FieldSystem _fields;
    private readonly AnimalSystem _animals;
    private readonly ActionSystem _actions;
    private readonly VillagerSystem _villagers;
    private readonly BuildingSystem _buildings;
    private readonly List<IGameEvent> _events = [];

    /// <summary>Chơi tiếp từ một trạng thái. Trạng thái đọc từ bản lưu phải qua <see cref="StateCheck"/> trước.</summary>
    public Simulation(GameData data, GameState state)
    {
        // Ngày vừa được chỉnh ngắn lại thì bản lưu cũ có thể đang ở sau giờ cuối ngày.
        state.BuocTrongNgay = Math.Min(state.BuocTrongNgay, data.CanBang.BuocMoiNgay);
        _data = data;
        State = state;
        Map = new VillageMap(data, state);
        _time = new TimeSystem(data, state);
        _movement = new MovementSystem(data, state, Map);
        StorageSystem storage = new(data, state, Map, _events);
        _fields = new FieldSystem(data, state, Map, storage);
        _animals = new AnimalSystem(data, state, Map, storage);
        HaulSystem hauls = new(data, state, Map, storage);
        _actions = new ActionSystem(data, state, Map, _movement, storage, _fields, _animals, hauls, _events);
        _villagers = new VillagerSystem(data, state, Map, _time, storage, hauls, _events);
        _buildings = new BuildingSystem(data, state, Map, _movement, storage, _villagers, _events);
    }

    public GameState State { get; }
    public VillageMap Map { get; }

    /// <summary>Ván mới trên bản đồ đầu tiên có chỗ ngủ, người chơi đứng ở ô cửa nhà mình.</summary>
    public static Simulation NewGame(GameData data)
    {
        BanDo map = data.BanDo.Values.First(data.HasBed);
        TrangThaiNguoiChoi player = new(x: 0, y: 0, Huong.Xuong, tay: null, dangLam: null);
        GameState state = new(map.LangId, map.VungId, map.Id, ngay: 1, buocTrongNgay: 0, idKe: 1, player,
            congTrinh: [], dong: [], ruong: [], daLay: [], vatNuoi: [], danLang: []);
        foreach (CongTrinhCoSan c in map.CongTrinh)
        {
            CongTrinh def = data.CongTrinh[c.Loai];
            IReadOnlyDictionary<string, int>? stock = def.Kho == null ? null : c.Ton ?? new Dictionary<string, int>();
            state.CongTrinhList.Add(new TrangThaiCongTrinh(state.IdKe++, c.Loai, c.O, def.SoDem, stock));
        }
        // Công trình lấy id trước, vật nuôi sau, theo thứ tự trong bản đồ.
        foreach ((CongTrinhCoSan c, TrangThaiCongTrinh coop) in map.CongTrinh.Zip(state.CongTrinhList))
            foreach (string animal in c.VatNuoi ?? [])
                state.VatNuoiList.Add(new TrangThaiVatNuoi(state.IdKe++, animal, coop.Id, daAn: false));

        Simulation sim = new(data, state);
        sim.PutPlayerAtHome();
        return sim;
    }

    public void Step(MoveInput move)
    {
        _time.Step();
        if (_actions.IsBusy) _actions.Step();
        else _movement.Step(move);
        _villagers.Step();
    }

    public Result Check(ICommand command) => command switch
    {
        Interact => _actions.Check(),
        Sleep => _actions.IsBusy ? Result.DANG_BAN : Result.OK,
        PlaceBuilding c => _buildings.CheckPlace(c.DefId, c.Origin),
        MoveBuilding c => _buildings.CheckMove(c.BuildingId, c.Origin),
        _ => throw new ArgumentException($"Lệnh lạ: {command}.", nameof(command)),
    };

    public Result Execute(ICommand command)
    {
        Result result = Check(command);
        if (result != Result.OK) return result;

        switch (command)
        {
            case PlaceBuilding c: _buildings.Place(c.DefId, c.Origin); break;
            case MoveBuilding c: _buildings.Move(c.BuildingId, c.Origin); break;
            // Ngủ bằng lệnh Sleep hoặc bằng phím E ở cửa nhà mình đều như nhau.
            case Interact when PeekInteract() is { ActionId: not RuleIds.Ngu } work: _actions.Start(work); break;
            default: SleepUntilMorning(); break;
        }
        return result;
    }

    public Hint? PeekInteract() => _actions.Peek();

    public bool IsHome(TrangThaiDanLang villager) => _villagers.IsHome(villager);

    public IReadOnlyDictionary<string, int> Missing(string defId) => _buildings.Missing(defId);

    public IReadOnlyList<IGameEvent> DrainEvents()
    {
        IGameEvent[] events = [.. _events];
        _events.Clear();
        return events;
    }

    public GameState Snapshot() => State.Copy();

    internal IEnumerable<Tile> PlayerTiles() => _movement.TouchedTiles();

    /// <summary>Một đêm, mục 2.5 của MILESTONE_1_PLAN.md.</summary>
    private void SleepUntilMorning()
    {
        // Chạy nốt ngày, người chơi đứng yên, để ngủ sớm không mất việc của dân làng.
        while (!_time.DayIsOver) Step(default);
        _villagers.Night();
        _buildings.Night();
        _fields.Night();
        _animals.Night();
        _time.StartNextDay();
        PutPlayerAtHome();
        _villagers.Morning();
        _events.Add(new DayStarted(State.Ngay));
    }

    /// <summary>Đặt người chơi ở ô cửa của công trình đầu tiên có <c>cho_ngu</c>.</summary>
    private void PutPlayerAtHome()
    {
        TrangThaiCongTrinh home = State.CongTrinh.First(c => _data.CongTrinh[c.Loai].ChoNgu);
        Tile door = _data.CongTrinh[home.Loai].DoorAt(home.O);
        (State.NguoiChoi.X, State.NguoiChoi.Y) = (door.X + 0.5, door.Y + 0.5);
    }
}
