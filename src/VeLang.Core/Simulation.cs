using VeLang.Data;

namespace VeLang.Core;

/// <summary>Cửa vào duy nhất của lõi, mục 2.4 của MILESTONE_1_PLAN.md và mục 5 của MILESTONE_2_PLAN.md.</summary>
public interface ISimulation
{
    /// <summary>Presentation chỉ đọc.</summary>
    GameState State { get; }

    /// <summary>Vùng người chơi đang đứng. Lệnh và màn hình chỉ nói về vùng này.</summary>
    TrangThaiVung Region { get; }

    /// <summary>Nền, tài nguyên và chỗ đi được của vùng người chơi đang đứng.</summary>
    VillageMap Map { get; }

    /// <summary>Hôm nay trời mưa.</summary>
    bool IsRaining { get; }

    /// <summary>Hôm nay thuyền buôn đang đậu ở bến.</summary>
    bool BoatIsHere { get; }

    /// <summary>Ngày thuyền ghé kế tiếp, không tính hôm nay.</summary>
    int? NextBoatDay { get; }

    /// <summary>Cấp của làng đang đứng, đếm từ 1.</summary>
    int Level { get; }

    /// <summary>Còn thiếu gì để làng này lên cấp kế tiếp; null nếu đã ở cấp cao nhất.</summary>
    LevelGap? NextLevel { get; }

    /// <summary>Gọi đúng <c>buoc_moi_giay</c> lần mỗi giây thật.</summary>
    void Step(MoveInput move);

    /// <summary>Gọi giữa hai bước.</summary>
    Result Execute(ICommand command);

    /// <summary>Kết quả mà <see cref="Execute"/> sẽ trả về, không đổi gì.</summary>
    Result Check(ICommand command);

    /// <summary>Phím E sẽ làm gì, ở ô nào; null nếu không có gì hoặc người chơi đang làm dở việc khác.</summary>
    Hint? PeekInteract();

    /// <summary>Hàng trong kho mà phím E đang mở để lấy; null nếu không đứng ở cửa kho hoặc tay đang bận.</summary>
    IReadOnlyDictionary<string, int>? StockHere();

    /// <summary>Người mà phím E đang mở lời bắt chuyện, và những điều người đó muốn nói; null nếu trước mặt không có ai.</summary>
    Conversation? TalkHere();

    /// <summary>Người này đang ở trong nhà mình, nên không thấy trên đường.</summary>
    bool IsHome(TrangThaiDanLang villager);

    /// <summary>Lượng một món trong mọi kho của làng.</summary>
    int InStock(string item);

    /// <summary>Vật liệu mà cả làng còn thiếu để dựng, rỗng nếu đủ.</summary>
    IReadOnlyDictionary<string, int> Missing(string defId);

    /// <summary>Người chơi mang được tối đa chừng này mỗi chuyến.</summary>
    int CarryLimit { get; }

    /// <summary>Số đêm để dựng xong công trình này, đã tính cả người giúp.</summary>
    int NightsToBuild(string defId);

    /// <summary>Lấy các sự kiện phát ra từ lần gọi trước.</summary>
    IReadOnlyList<IGameEvent> DrainEvents();

    /// <summary>Bản sao sâu của trạng thái, để lưu.</summary>
    GameState Snapshot();
}

public sealed class Simulation : ISimulation
{
    private readonly GameData _data;
    private readonly TimeSystem _time;
    private readonly BagSystem _bag;
    private readonly CalendarSystem _calendar;
    private readonly LevelSystem _levels;
    private readonly HelpSystem _help;
    private readonly List<Region> _regions = [];
    private readonly List<IGameEvent> _events = [];
    private Region _here;

    /// <summary>Chơi tiếp từ một trạng thái. Trạng thái đọc từ bản lưu phải qua <see cref="StateCheck"/> trước.</summary>
    public Simulation(GameData data, GameState state)
    {
        // Ngày vừa được chỉnh ngắn lại thì bản lưu cũ có thể đang ở sau giờ cuối ngày.
        state.BuocTrongNgay = Math.Min(state.BuocTrongNgay, data.CanBang.BuocMoiNgay);
        _data = data;
        State = state;
        _time = new TimeSystem(data, state);
        _bag = new BagSystem(data, state.NguoiChoi, _events);
        _calendar = new CalendarSystem(data, state);
        _levels = new LevelSystem(data, state);
        _help = new HelpSystem(data, state);
        AddNewRegions();
        foreach (TrangThaiVung region in state.VungList) _regions.Add(new Region(data, state, region, _time, _calendar, _levels, _help, _bag, _regions, _events));
        _here = PlayerRegion();
    }

    public GameState State { get; }
    public TrangThaiVung Region => _here.State;
    public VillageMap Map => _here.Map;
    public bool IsRaining => _calendar.IsRaining;
    public bool BoatIsHere => _calendar.BoatIsHere;
    public int? NextBoatDay => _calendar.NextBoatDay;
    public int Level => _levels.LevelOf(Region.LangId);
    public LevelGap? NextLevel => _levels.Next(Region.LangId);
    public int CarryLimit => _help.CarryLimit;

    /// <summary>Ván mới trên bản đồ đầu tiên có chỗ ngủ, người chơi đứng ở ô cửa nhà mình.</summary>
    public static Simulation NewGame(GameData data)
    {
        BanDo map = data.BanDo.Values.First(data.HasBed);
        TrangThaiNguoiChoi player = new(map.LangId, map.VungId, x: 0, y: 0, Huong.Xuong, tay: null, dangLam: null, tui: [.. data.CanBang.BanDau.Select(g => new SoHang(g.Key, g.Value))], dangChon: null);
        Simulation sim = new(data, new GameState(ngay: 1, buocTrongNgay: 0, idKe: 1, xu: 0, doCuDaTrao: [], player, vung: []));
        sim.PutPlayerAtHome();
        return sim;
    }

    public void Step(MoveInput move)
    {
        _time.Step();
        if (_here.Actions.IsBusy) _here.Actions.Step();
        else Walk(move);
        foreach (Region region in _regions) region.Villagers.Step();
    }

    public Result Check(ICommand command) => command switch
    {
        Interact => _here.Actions.Check(),
        Sleep => _here.Actions.IsBusy ? Result.DANG_BAN : Result.OK,
        TakeGoods c => _here.Actions.CheckTake(c.ItemId),
        SellGoods or BuyItem or BuyAnimal => _here.Actions.CheckTrade(command),
        GiveRelic c => _here.Actions.CheckGive(c.ItemId),
        PutDown => _here.Actions.CheckPutDown(),
        SelectItem c => _bag.Has(c.ItemId) ? Result.OK : Result.KHONG_CO_GI,
        PlaceBuilding c => _here.Buildings.CheckPlace(c.DefId, c.Origin),
        MoveBuilding c => _here.Buildings.CheckMove(c.BuildingId, c.Origin),
        _ => throw new ArgumentException($"Lệnh lạ: {command}.", nameof(command)),
    };

    public Result Execute(ICommand command)
    {
        Result result = Check(command);
        if (result != Result.OK) return result;

        switch (command)
        {
            case PlaceBuilding c: _here.Buildings.Place(c.DefId, c.Origin); break;
            case MoveBuilding c: _here.Buildings.Move(c.BuildingId, c.Origin); break;
            case TakeGoods c: _here.Actions.Take(c.ItemId); break;
            case SellGoods or BuyItem or BuyAnimal: _here.Actions.Trade(command); break;
            case GiveRelic c: _here.Actions.Give(c.ItemId); break;
            case PutDown: _here.Actions.PutDown(); break;
            case SelectItem c: _bag.Select(c.ItemId); break;
            // Ngủ bằng lệnh Sleep hoặc bằng phím E ở cửa nhà mình đều như nhau.
            case Interact when PeekInteract() is { ActionId: not RuleIds.Ngu } work: _here.Actions.Start(work); break;
            default: SleepUntilMorning(); break;
        }
        return result;
    }

    public Hint? PeekInteract() => _here.Actions.Peek();

    public IReadOnlyDictionary<string, int>? StockHere() =>
        PeekInteract() is { ActionId: RuleIds.LayHang, Tile: var door } ? Map.BuildingAtDoor(door)!.Ton : null;

    public Conversation? TalkHere() => _here.Actions.Talk();

    public bool IsHome(TrangThaiDanLang villager) =>
        _regions.First(r => r.State.DanLangList.Contains(villager)).Villagers.IsHome(villager);

    public int InStock(string item) => _here.Stock.InStock(item);

    public IReadOnlyDictionary<string, int> Missing(string defId) => _here.Buildings.Missing(defId);

    public int NightsToBuild(string defId) => _help.NightsToBuild(_data.CongTrinh[defId], Region.LangId);

    public IReadOnlyList<IGameEvent> DrainEvents()
    {
        IGameEvent[] events = [.. _events];
        _events.Clear();
        return events;
    }

    public GameState Snapshot() => State.Copy();

    internal IEnumerable<Tile> PlayerTiles() => _here.Movement.TouchedTiles();

    /// <summary>
    /// Thêm các vùng của làng mà trạng thái chưa có: mọi vùng khi mở ván mới, hoặc vùng ra đời sau bản lưu.
    /// Vùng người chơi đang đứng đi trước, để id của nhà cửa ở đó không phụ thuộc số vùng.
    /// </summary>
    private void AddNewRegions()
    {
        TrangThaiNguoiChoi player = State.NguoiChoi;
        foreach (BanDo map in _data.MapsOf(player.LangId).OrderBy(m => m.VungId != player.VungId))
            if (!State.VungList.Exists(v => v.LangId == map.LangId && v.VungId == map.VungId))
                State.VungList.Add(NewRegion(map));
    }

    private TrangThaiVung NewRegion(BanDo map)
    {
        List<TrangThaiCongTrinh> buildings = [];
        List<TrangThaiVatNuoi> animals = [];
        List<TrangThaiDanLang> people = [];
        foreach (CongTrinhCoSan c in map.CongTrinh)
        {
            CongTrinh def = _data.CongTrinh[c.Loai];
            IReadOnlyDictionary<string, int>? stock = def.Kho == null ? null : c.Ton ?? new Dictionary<string, int>();
            buildings.Add(new TrangThaiCongTrinh(State.IdKe++, c.Loai, c.O, def.SoDem, stock));
            foreach (string person in c.DanLang ?? [])
                people.Add(new TrangThaiDanLang(person, buildings[^1].Id, def.DoorAt(c.O), def.DoorAt(c.O), buocDi: 0, moiVe: false, viec: null));
        }
        // Công trình lấy id trước, vật nuôi sau, theo thứ tự trong bản đồ.
        foreach ((CongTrinhCoSan c, TrangThaiCongTrinh coop) in map.CongTrinh.Zip(buildings))
            foreach (string animal in c.VatNuoi ?? [])
                animals.Add(new TrangThaiVatNuoi(State.IdKe++, animal, coop.Id, daAn: false));
        return new TrangThaiVung(map.LangId, map.VungId, map.Id, buildings, dong: [], ruong: [], daLay: [], nenHoang: [], animals, people);
    }

    private Region PlayerRegion() =>
        _regions.First(r => (r.State.LangId, r.State.VungId) == (State.NguoiChoi.LangId, State.NguoiChoi.VungId));

    /// <summary>Đi một bước. Chân chạm ô lối đi thì sang ngay vùng bên cạnh.</summary>
    private void Walk(MoveInput move)
    {
        _here.Movement.Step(move);
        Tile feet = _here.Movement.StandingTile();
        if (_data.BanDo[Region.BanDo].LoiDi.FirstOrDefault(way => way.O == feet) is not { } exit) return;
        PutPlayer(Region.LangId, exit.Vung, exit.Toi);
        _events.Add(new RegionEntered(Region.LangId, Region.VungId));
    }

    /// <summary>Một đêm, mục 2.5 của MILESTONE_1_PLAN.md.</summary>
    private void SleepUntilMorning()
    {
        // Chạy nốt ngày, người chơi đứng yên, để ngủ sớm không mất việc của dân làng.
        while (!_time.DayIsOver) Step(default);
        int levelBefore = Level;
        foreach (Region region in _regions) region.Night();
        _time.StartNextDay();
        PutPlayerAtHome();
        foreach (Region region in _regions) region.Villagers.Morning();
        if (Level > levelBefore) _events.Add(new VillageLevelUp(Region.LangId, Level));
        _events.Add(new DayStarted(State.Ngay));
    }

    /// <summary>Đặt người chơi ở ô cửa của công trình đầu tiên có <c>cho_ngu</c>.</summary>
    private void PutPlayerAtHome()
    {
        (TrangThaiVung region, TrangThaiCongTrinh home) = State.VungList
            .SelectMany(v => v.CongTrinhList, (v, c) => (v, c))
            .First(p => _data.CongTrinh[p.c.Loai].ChoNgu);
        PutPlayer(region.LangId, region.VungId, _data.CongTrinh[home.Loai].DoorAt(home.O));
    }

    /// <summary>Đặt người chơi vào tâm một ô của một vùng.</summary>
    private void PutPlayer(string village, string region, Tile t)
    {
        TrangThaiNguoiChoi player = State.NguoiChoi;
        (player.LangId, player.VungId, player.X, player.Y) = (village, region, t.X + 0.5, t.Y + 0.5);
        _here = PlayerRegion();
    }
}
