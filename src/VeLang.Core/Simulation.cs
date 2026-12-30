using VeLang.Data;

namespace VeLang.Core;

/// <summary>Cửa vào duy nhất của lõi, mục 2.4 của MILESTONE_1_PLAN.md và mục 5 của MILESTONE_2_PLAN.md.</summary>
public interface ISimulation
{
    string? CompanionHere();
    int Familiarity(string companionId);
    /// <summary>Presentation chỉ đọc.</summary>
    GameState State { get; }

    /// <summary>Vùng người chơi đang đứng. Lệnh và màn hình chỉ nói về vùng này.</summary>
    TrangThaiVung Region { get; }

    /// <summary>Nền, tài nguyên và chỗ đi được của vùng người chơi đang đứng.</summary>
    VillageMap Map { get; }

    /// <summary>Những ô bước vào là sang vùng khác, kèm vùng sẽ tới. Lối còn khóa không kể.</summary>
    IEnumerable<(Tile Tile, string RegionId)> Exits { get; }

    /// <summary>Đang là mùa nào.</summary>
    string Season { get; }

    /// <summary>Hôm nay trời mưa.</summary>
    bool IsRaining { get; }

    /// <summary>Hôm nay thuyền buôn đang đậu ở bến.</summary>
    bool BoatIsHere { get; }

    /// <summary>Ngày thuyền ghé kế tiếp, không tính hôm nay.</summary>
    int? NextBoatDay { get; }

    /// <summary>Làng có chợ, và hôm nay chợ họp phiên.</summary>
    bool IsMarketDay { get; }

    /// <summary>Ngày phiên kế tiếp của loại chợ này, không tính hôm nay.</summary>
    int? NextMarketDay(string defId);

    /// <summary>Cấp của làng đang đứng, đếm từ 1.</summary>
    int Level { get; }

    /// <summary>Còn thiếu gì để làng này lên cấp kế tiếp; null nếu đã ở cấp cao nhất.</summary>
    LevelGap? NextLevel { get; }

    /// <summary>Đang dạo chơi ở làng bạn. Null khi ở làng mình.</summary>
    Visit? Visiting { get; }

    /// <summary>Gọi đúng <c>buoc_moi_giay</c> lần mỗi giây thật.</summary>
    void Step(MoveInput move);

    /// <summary>Gọi giữa hai bước.</summary>
    Result Execute(ICommand command);

    /// <summary>Kết quả mà <see cref="Execute"/> sẽ trả về, không đổi gì.</summary>
    Result Check(ICommand command);

    /// <summary>Phím E sẽ làm gì, ở ô nào; null nếu không có gì hoặc người chơi đang làm dở việc khác.</summary>
    Hint? PeekInteract();

    /// <summary>Bóng cá đang có ở vùng người chơi đứng.</summary>
    IReadOnlyList<FishShadow> Shadows { get; }

    /// <summary>Cuộc giằng co với con cá đang kéo, null nếu không kéo.</summary>
    FishFight? Fight { get; }

    /// <summary>Các loại cần câu: đã có chưa, còn bao nhiêu độ bền, sửa hết bao nhiêu.</summary>
    IReadOnlyList<RodView> Rods { get; }
    IReadOnlyList<BowView> Bows { get; }

    /// <summary>
    /// Thứ trước mặt khi phím E không có việc gì: id công trình, id ô đất chặn đường, một trong <see cref="RuleIds.Sights"/>, hoặc <see cref="RuleIds.LoiDong"/> kèm vùng chưa sang được;
    /// null nếu chẳng có gì.
    /// </summary>
    string? LookingAt();

    /// <summary>Công cụ còn thiếu để làm việc ở ngay trước mặt, null nếu không thiếu gì.</summary>
    string? MissingTool();

    /// <summary>Hàng trong kho mà phím E đang mở để lấy; null nếu không đứng ở cửa kho hoặc tay đang bận.</summary>
    IReadOnlyDictionary<string, int>? StockHere();

    /// <summary>Những món nấu được ở bếp mà phím E đang mở, kể cả món còn thiếu đồ; null nếu trước mặt không có bếp.</summary>
    IReadOnlyList<DishNow>? DishesHere();

    /// <summary>Bụng và sức của người chơi. Null khi ván này không có đói, hoặc đang làm khách.</summary>
    BodyNow? Body { get; }

    /// <summary>Chỗ mua bán mà phím E đang mở, null nếu không có.</summary>
    Shop? ShopHere();

    /// <summary>Chuồng mà phím E đang mở bảng, null nếu không có.</summary>
    CoopNow? CoopHere();

    /// <summary>Người mà phím E đang mở lời bắt chuyện, và những điều người đó muốn nói; null nếu trước mặt không có ai.</summary>
    Conversation? TalkHere();

    /// <summary>Quầy ở phố đang đứng trước mặt, null nếu không có.</summary>
    Stall? StallHere();

    /// <summary>Phố chợ: người đang đứng bán, phiên chợ, tin đã nghe. Null khi bản game không có phố.</summary>
    TownNow? Town { get; }

    /// <summary>Người này đang ở trong nhà mình, nên không thấy trên đường.</summary>
    bool IsHome(TrangThaiDanLang villager);

    /// <summary>Người này đang đứng làm gì, null khi đang đi, đang gánh hay chỉ đứng nghỉ.</summary>
    Pose? PoseOf(TrangThaiDanLang villager);

    /// <summary>Hội của làng, từ hôm trước tới hết ngày hội. Null trong ngày thường.</summary>
    Festival? Festival { get; }

    /// <summary>Cả làng đang ra gặt chung ở vùng này.</summary>
    bool IsSharedHarvest { get; }

    /// <summary>Nấu bữa cơm mới bằng gì, theo những món kho đang có. Null khi kho chưa đủ cho cách nào.</summary>
    IReadOnlyDictionary<string, int>? SharedMeal { get; }

    /// <summary>Câu chuyện đang kể ở chỗ tụ họp. Null khi không ai kể gì.</summary>
    StoryNow? Story { get; }

    /// <summary>Kỳ chuyện đang chờ người chơi ra nghe tối nay.</summary>
    StoryNow? WaitingStory { get; }

    /// <summary>Những dấu lạ đang có ở vùng này, kể cả lúc chưa tới giờ.</summary>
    IReadOnlyList<Sign> Signs { get; }

    /// <summary>Mảnh giấy nhắn cài ở cửa một căn nhà trống của vùng này. Null nếu không có.</summary>
    HouseLetter? LetterAt(int houseId);

    /// <summary>Hình nhỏ trên đầu người này, một id trong <c>tam_trang</c>.</summary>
    string? MoodOf(TrangThaiDanLang villager);

    /// <summary>Tấm bảng dán lời nhờ của vùng này. Null khi chưa có quán.</summary>
    Tile? RequestBoard { get; }

    /// <summary>Những lời nhờ đang dán trong làng mà chưa ai giúp.</summary>
    IReadOnlyList<LoiNho> Requests { get; }

    /// <summary>Sổ việc của làng mình. Null khi đang ở làng bạn, hoặc bản game này không có sổ.</summary>
    QuestBook? Quests { get; }

    /// <summary>Ô người mới cần tới để làm việc đang chỉ dẫn, ở vùng đang đứng. Null khi không có gì để chỉ.</summary>
    Tile? GuideTile { get; }

    /// <summary>Người này đang dự hội.</summary>
    bool IsCelebrating(TrangThaiDanLang villager);

    /// <summary>Chỗ người này ngồi lúc nghỉ: trước quán, chưa có quán thì quanh gốc đa.</summary>
    Tile RestingSeat(TrangThaiDanLang villager);

    /// <summary>Ô con vật của vùng này đang đứng, null khi ở trong chuồng.</summary>
    Tile? PlaceOf(TrangThaiVatNuoi animal);

    /// <summary>Đã thân với người này tới mức nào, 0 là chưa.</summary>
    int FriendshipWith(string villagerId);

    /// <summary>
    /// Trên ô này có hàng mà dân làng không bao giờ gánh giúp, vì nằm ngoài tầm mọi kho. Làng chưa có ai gánh hàng, hoặc chưa kho nào
    /// nhận món đó, thì không tính.
    /// </summary>
    bool IsTooFarToHaul(Tile t);

    /// <summary>Lượng một món trong mọi kho của làng.</summary>
    int InStock(string item);

    /// <summary>Lượng của một món mà làng đang để dành, không bán.</summary>
    int KeepOf(string item);

    /// <summary>Vật liệu mà cả làng còn thiếu để dựng, rỗng nếu đủ.</summary>
    IReadOnlyDictionary<string, int> Missing(string defId);

    /// <summary>Người chơi mang được tối đa chừng này mỗi chuyến.</summary>
    int CarryLimit { get; }

    /// <summary>Các món làm được ở bàn trước mặt, rỗng nếu không đứng trước bàn.</summary>
    IReadOnlyList<CraftChoice> Crafts();

    /// <summary>Dấu chân hôm nay ở vùng đang đứng.</summary>
    IReadOnlyList<VetChan> Tracks();

    /// <summary>Vòng ngắm lúc này, null khi không giương cung.</summary>
    NgamNow? Aim { get; }

    /// <summary>Kho của làng đang ở bậc mấy, 0 là như lúc mới dựng.</summary>
    int StoreLevel { get; }

    /// <summary>Sức chứa và tầm thật của một kho, tính theo bậc hiện giờ.</summary>
    Kho Upgraded(Kho storage);

    /// <summary>Số đêm để dựng xong công trình này, đã tính cả người giúp.</summary>
    int NightsToBuild(string defId);

    /// <summary>Người còn ở lều đang đứng ngoài trời ở vùng này, dựng tạm như dân làng để phần hình vẽ.</summary>
    IReadOnlyList<TrangThaiDanLang> Campers { get; }

    /// <summary>Các giỏ hàng trước cửa ở vùng này, và giỏ còn hàng hay không.</summary>
    IReadOnlyList<(string VillagerId, Tile Tile, bool Full)> Baskets { get; }

    /// <summary>Thẻ công treo ở hiên nhà mình, nếu nhà ở vùng này: ô cửa và số thẻ, gồm cả công hàng xóm còn nợ.</summary>
    (Tile Door, int Count)? Porch { get; }

    /// <summary>Lấy các sự kiện phát ra từ lần gọi trước.</summary>
    IReadOnlyList<IGameEvent> DrainEvents();

    /// <summary>Bản sao sâu của trạng thái, để lưu.</summary>
    GameState Snapshot();
}

/// <summary>Lời nhắn của người muốn dọn về căn nhà trống.</summary>
/// <param name="Building">Công trình người ấy còn chờ. Null là đủ cả rồi, sáng mai sẽ về.</param>
public sealed record HouseLetter(string VillagerId, string? Building);

/// <summary>Đang là khách ở làng của ai, và nhà người ấy ở đâu.</summary>
/// <param name="Code">Mã của làng ấy, ghi vào gói quà để lại.</param>
/// <param name="Door">Ô cửa nhà chủ làng: chủ làng đứng ở đó, và quà để ở đó.</param>
public sealed record Visit(NhanVat Host, string Code, string RegionId, Tile Door);

public sealed class Simulation : ISimulation
{
    private readonly GameData _data;
    private readonly TimeSystem _time;
    private readonly BagSystem _bag;
    private readonly CalendarSystem _calendar;
    private readonly LevelSystem _levels;
    private int _announcedLevel;   // cấp làng đã báo cho người chơi
    private readonly HelpSystem _help;
    private readonly FriendshipSystem _friends;
    private readonly CompanionPlans _plans;
    private readonly QuestSystem _quests;
    private readonly LivingVillageSystem _living;
    private readonly TownSystem _town;
    private readonly List<Region> _regions = [];
    private readonly List<CompanionSystem> _companions = [];
    private readonly NeighbourSystem _neighbours;
    private readonly HomeSystem _home;
    private readonly List<IGameEvent> _events = [];
    private Region _here;

    /// <summary>Chơi tiếp từ một trạng thái. Trạng thái đọc từ bản lưu phải qua <see cref="StateCheck"/> trước.</summary>
    /// <param name="withCompanions">Bản cùng chơi thử: người chơi máy nào trong <c>ban_choi.json</c> chưa có mặt thì vào làng luôn.</param>
    public Simulation(GameData data, GameState state, bool withCompanions = false)
    {
        // Dữ liệu vừa chỉnh lại thì bản lưu cũ có thể đang ở sau giờ cuối ngày, hoặc có nhà đã dựng lâu hơn số đêm bây giờ.
        state.BuocTrongNgay = Math.Min(state.BuocTrongNgay, data.CanBang.BuocMoiNgay);
        foreach (TrangThaiCongTrinh c in state.VungList.SelectMany(v => v.CongTrinhList)) c.DemDaQua = Math.Min(c.DemDaQua, data.CongTrinh[c.Loai].SoDem);
        _data = data;
        State = state;
        FeedNewcomer();
        _time = new TimeSystem(data, state);
        _bag = new BagSystem(data, state.NguoiChoi, _events);
        _calendar = new CalendarSystem(data, state);
        _levels = new LevelSystem(data, state);
        _help = new HelpSystem(data, state);
        _friends = new FriendshipSystem(data, state, _events);
        _plans = new CompanionPlans(data, state, _levels, _calendar, _regions);
        _neighbours = new NeighbourSystem(data, state, _events);
        _home = new HomeSystem(data, state, _regions, _events);
        _living = new LivingVillageSystem(data, state, _time, _calendar, _friends, _regions, _events);
        _town = new TownSystem(data, state, _time, _calendar, _friends, _bag, _events);
        AddNewRegions();
        foreach (TrangThaiVung region in state.VungList) _regions.Add(new Region(data, state, region, _time, _calendar, _levels, _help, _bag, _regions, _living, _town, _events));
        _here = PlayerRegion();
        _living.Open();
        _town.Open();
        _quests = new QuestSystem(data, state, _calendar, _levels, _friends, _regions, () => FindHome() is var (yard, house) ? (_regions.First(r => r.State == yard), _data.CongTrinh[house.Loai].DoorAt(house.O)) : default, _events);
        _quests.Open();
        AddCompanions(withCompanions);
        _announcedLevel = Level;
    }

    public GameState State { get; }
    public Visit? Visiting { get; private set; }
    public TrangThaiVung Region => _here.State;
    public VillageMap Map => _here.Map;
    public IEnumerable<(Tile Tile, string RegionId)> Exits
    {
        get
        {
            foreach (LoiDi way in _here.Ways.Open) yield return (way.O, way.Vung);
            if (_data.BanDo[Region.BanDo].CuaRa is { } door) yield return (door, FindHome().Region.VungId);
        }
    }
    public bool IsRaining => _calendar.IsRaining;
    public bool BoatIsHere => _calendar.BoatIsHere;
    public string Season => _calendar.Season;
    public int? NextBoatDay => _calendar.NextBoatDay;
    public bool IsMarketDay => _here.Actions.IsMarketDay;
    public int? NextMarketDay(string defId) => _data.CongTrinh[defId].PhienCho is { } market ? _calendar.NextMarketDay(market) : null;
    public int Level => _levels.LevelOf(Region.LangId);
    public LevelGap? NextLevel => _levels.Next(Region.LangId);
    public int CarryLimit => _help.PlayerCarryLimit;
    public int StoreLevel => _help.StoreLevel(Region.LangId);
    public Kho Upgraded(Kho storage) => _help.Upgraded(storage, Region.LangId);

    /// <summary>Ván mới trên bản đồ đầu tiên có chỗ ngủ, người chơi đứng ở ô cửa nhà mình.</summary>
    public static Simulation NewGame(GameData data, bool withCompanions = false)
    {
        BanDo map = data.BanDo.Values.First(data.HasBed);
        TrangThaiNguoiChoi player = new(map.LangId, map.VungId, x: 0, y: 0, Huong.Xuong, tay: null, dangLam: null, tui: [.. data.CanBang.BanDau.Select(g => new SoHang(g.Key, g.Value))], dangChon: null, cauCa: null, soLanCau: 0);
        Simulation sim = new(data, new GameState(ngay: 1, buocTrongNgay: 0, idKe: 1, xu: 0, doCuDaTrao: [], congCu: [], NhanVat.DefaultOf(data), player, vung: [], giuLai: [], thanThiet: []));
        sim.PutPlayerAtHome();
        sim.AddCompanions(withCompanions);
        return sim;
    }

    /// <summary>
    /// Sang chơi làng của bạn. Làng này là một bản sao: đi lại, trò chuyện được, còn mọi lệnh khác đều bị từ chối, và không ai lưu nó lại.
    /// </summary>
    /// <param name="village">Trạng thái làng bạn, đã qua <see cref="StateCheck"/> và đã có mã làng.</param>
    public static Simulation VisitTo(GameData data, GameState village, NhanVat guest)
    {
        GameState state = village.Copy();
        TrangThaiNguoiChoi player = state.NguoiChoi;
        (player.Tay, player.DangLam, player.DangChon, player.CauCa) = (null, null, null, null);
        player.TuiList.Clear();
        state.NhanVat = guest;
        state.BuocTrongNgay = (data.CanBang.SangTham.GioDen.Minutes - data.CanBang.GioDay.Minutes) * data.CanBang.BuocMoiPhutGame;
        Simulation sim = new(data, state);
        (TrangThaiVung region, TrangThaiCongTrinh home) = sim.FindHome();
        Visit visit = new(village.NhanVat, village.MaLang ?? throw new ArgumentException("Làng chưa có mã.", nameof(village)), region.VungId, data.CongTrinh[home.Loai].DoorAt(home.O));
        sim.Visiting = visit;
        (player.Bung, player.Suc, player.Bua) = (null, null, null);   // khách thì được chủ nhà lo, không đói không mệt
        foreach (Region r in sim._regions) r.Actions.TreatAsGuest(r.State == region ? visit.Door : null);
        // Khách tới bằng đò, làng không có bến thì vào từ cửa nhà chủ.
        if (state.VungList.Find(v => data.BanDo[v.BanDo].BenDo != null) is { } river) sim.PutPlayer(river.LangId, river.VungId, data.BanDo[river.BanDo].BenDo!.Value);
        else sim.PutPlayer(region.LangId, region.VungId, visit.Door);
        return sim;
    }

    public void Step(MoveInput move)
    {
        bool timePasses = !_time.DayIsOver;
        int before = _events.Count;
        State.NguoiChoi.DiKhe = move.Khe;
        StepVillage(move);
        // Đang làm dở việc khác thì không đi được, nên không gây tiếng.
        if (Visiting == null) _here.Wild.Step(_here.Actions.IsBusy ? default : move);
        // Việc của người chơi báo thẳng, việc của người chơi máy thì gói trong CompanionDid.
        foreach (ActionDone done in _events.Skip(before).OfType<ActionDone>().Where(d => d.ActionId == RuleIds.Tuoi && _data.HasBed(_data.BanDo[Region.BanDo])).ToArray())
            _neighbours.Watered(done.Tile);
        _here.Survival.Step(resting: move.IsStill && !_here.Actions.IsBusy, timePasses);
        if (Visiting == null) _here.Stories.Step();
        foreach (CompanionSystem companion in _companions) companion.Step();
        // Bình thường làng chỉ lên cấp qua đêm, nhưng người giúp đóng xong nhà ngay trong ngày thì phải mừng ngay lúc ấy.
        if (_events.Any(e => e is CompanionFinished { Owner: null })) AnnounceLevelUp();
        if (Visiting == null)
        {
            _living.Observe();
            _quests.Observe();
        }
        if (_companions.Count > 0 && !_time.DayIsOver && State.BuocTrongNgay % (int)(_data.BanChoi.GiayMocLai * _data.CanBang.BuocMoiGiay) == 0) GrowBack();
    }

    /// <summary>Ván mới, và bản lưu từ trước khi có đói, thì bắt đầu với bụng khá no và đủ sức. Số trong dữ liệu vừa hạ xuống thì hạ theo.</summary>
    private void FeedNewcomer()
    {
        TrangThaiNguoiChoi player = State.NguoiChoi;
        if (_data.CanBang.SinhTon is not { } rules) (player.Bung, player.Suc, player.Bua) = (null, null, null);
        else (player.Bung, player.Suc) = (Math.Min(player.Bung ?? rules.BungDau, rules.BungDay), Math.Min(player.Suc ?? rules.SucDay, rules.SucDay));
        if (player.Bua is { } meal && _data.MonAn.GetValueOrDefault(meal.Mon)?.LoiThe == null) player.Bua = null;
    }

    /// <summary>
    /// Có người chơi máy thì cây cỏ mọc lại cả trong ngày, mỗi vùng một chỗ, tránh chỗ có người đứng. Đất làng thì không,
    /// để nhịp dựng làng vẫn theo cây cỏ của một người.
    /// </summary>
    private void GrowBack()
    {
        foreach (Region region in _regions)
        {
            TrangThaiNguoiChoi[] people = [.. State.BanChoiList.Select(b => b.Than).Append(State.NguoiChoi).Where(p => (p.LangId, p.VungId) == (region.State.LangId, region.State.VungId))];
            bool home = _data.HasBed(_data.BanDo[region.State.BanDo]);
            if (region.GrowOldest(t => home && _data.BanChoi.DatLang.Contains(t) || people.Any(p => Math.Abs(p.X - t.X - 0.5) < 1.5 && Math.Abs(p.Y - t.Y - 0.5) < 1.5)
                || region.State.DanLangList.Exists(v => v.O == t || v.OToi == t)) is { } grown) _events.Add(new ResourceGrown(region.State.VungId, grown));
        }
    }

    /// <summary>Mọi thứ trừ người chơi máy: họ đi ngủ cùng lúc với người chơi, nên không làm gì trong lúc đêm trôi nhanh.</summary>
    private void StepVillage(MoveInput move)
    {
        _time.Step();
        if (_here.Actions.IsBusy) _here.Actions.Step();
        else
        {
            // Đang kéo cá thì đứng yên, phím đi không có tác dụng.
            bool reeling = _here.Fishing.IsReeling;
            _here.Actions.StepFishing(move);
            Walk(reeling ? default : move);
        }
        foreach (Region region in _regions) region.Villagers.Step();
        _living.Step();
        _town.Step(() => !_here.Map.IsIndoors && _here.GatheringPlace is var place
            && Math.Abs(State.NguoiChoi.X - place.X - 0.5) + Math.Abs(State.NguoiChoi.Y - place.Y - 0.5) <= 4);
    }

    /// <summary>Đang làm dở hoặc đang kéo cá thì chưa mua, chưa sửa cần được.</summary>
    private bool RodBusy => _here.Actions.IsBusy || _here.Fishing.IsReeling;

    public Stall? StallHere() => Visiting == null && PeekInteract() is { ActionId: RuleIds.VaoHang } hint ? _town.StallAt(_here.State, hint.Tile) : null;

    public TownNow? Town => !_town.IsOn ? null : new TownNow(_town.People(_here.State), _town.IsMarketNow, _town.IsMarketDay(State.Ngay), _town.NextMarketDay, _town.SapIsBare, _town.State.DaToi);

    private Result CheckStall(ICommand command) =>
        StallHere() is not { } stall || _here.Actions.IsBusy ? Result.KHONG_CO_GI
        : command is GreetStall ? Result.OK
        : _town.Check(command, stall, _here.Stock, _here.Survival);

    public Result Check(ICommand command) => command switch
    {
        not Interact when Visiting != null => Result.LANG_BAN,
        Interact => _here.Actions.Check(),
        Sleep => _here.Actions.IsBusy ? Result.DANG_BAN : Result.OK,
        BuyWare or Haggle or WalkAway or SellWare or SellAnimal or GiftStall or GreetStall => CheckStall(command),
        SetBrood c => _here.Actions.CheckBrood(c.AnimalId),
        WidenCoop => _here.Actions.CheckWiden(),
        TakeGoods c => _here.Actions.CheckTake(c.ItemId),
        SetKeep c => StockHere() is { } stock && stock.ContainsKey(c.ItemId) && c.Amount >= 0 ? Result.OK : Result.KHONG_CO_GI,
        SellGoods or BuyItem or BuyAnimal => _here.Actions.CheckTrade(command),
        BuyRod c => RodBusy ? Result.DANG_BAN : _here.Rods.Check(c, _here.Movement.StandingTile()),
        RepairRod c => RodBusy ? Result.DANG_BAN : _here.Rods.Check(c, _here.Movement.StandingTile()),
        GiveRelic c => _here.Actions.CheckGive(c.ItemId),
        GiveGift c => _here.Actions.CheckGift(c.ItemId),
        HelpRequest c => _here.Actions.CheckHelp(c.RequestId),
        GreetVillager => TalkHere() != null ? Result.OK : Result.KHONG_CO_GI,
        Contribute c => _quests.CheckContribute(c.ProjectId, c.ItemId),
        GiveToFestival c => _here.Actions.IsBusy ? Result.DANG_BAN : OfferedGift(c.GiftId) is { } gift ? _here.Festivals.CheckGift(gift) : Result.KHONG_CO_GI,
        NameAnimal c => _here.Animals.CheckName(c.AnimalId, c.Name),
        TakeTool c => _here.Actions.CheckTakeTool(c.ToolId),
        PutDown => _here.Actions.CheckPutDown(),
        Cook c => _here.Actions.CheckCook(c.DishId),
        EatHeld => _here.Actions.CheckEatHeld(),
        AcceptMeal => _here.Actions.CheckAcceptMeal(),
        Craft c => _here.Actions.IsBusy ? Result.DANG_BAN : Bench() is { } bench ? _here.Crafting.Check(c.Id, bench) : Result.KHONG_CO_GI,
        ChangeLook c => c.Look.FitsIn(_data.DangNguoi) ? Result.OK : Result.KHONG_CO_GI,
        SetVillageCode c => State.MaLang == null && QuaTham.IsCode(c.Code) ? Result.OK : Result.KHONG_CO_GI,
        AskHelpers c => CheckAsk(c),
        ExtendHome c => _home.Check(c.Id),
        AcceptShift => TalkHere() is { } talk && !_here.Actions.IsBusy && _living.CanAccept(talk.VillagerId) ? Result.OK : Result.KHONG_CO_GI,
        DropShift => TalkHere() is { } talk && _living.CanDrop(talk.VillagerId) ? Result.OK : Result.KHONG_CO_GI,
        SpendTag => TalkHere() is { } talk && !_here.Actions.IsBusy && _living.CanSpend(talk.VillagerId) ? Result.OK : Result.KHONG_CO_GI,
        GreetCompanion c => _neighbours.Find(c.CompanionId) is { } b && _neighbours.IsNear(b) ? Result.OK : Result.KHONG_CO_GI,
        GiftCompanion c => _neighbours.Find(c.CompanionId) is { } b && !_here.Actions.IsBusy && _neighbours.CanGift(b) ? Result.OK : Result.KHONG_CO_GI,
        GiveToCompanion c => _neighbours.Find(c.CompanionId) is { } b && !_here.Actions.IsBusy && _neighbours.Offer(b, _here.Stock) > 0 ? Result.OK : Result.KHONG_CO_GI,
        PackGift c => c.Amount > 0 && c.Amount <= _data.CanBang.SangTham.QuaNhieuNhat && InStock(c.ItemId) >= c.Amount ? Result.OK : Result.KHONG_CO_GI,
        OpenGift { Gift: var gift } => !gift.FitsIn(_data) ? Result.KHONG_CO_GI
            : gift.Cho != State.MaLang ? Result.QUA_LANG_KHAC
            : State.QuaDaMoList.Contains(gift.Ma) ? Result.QUA_DA_MO
            : Result.OK,
        SelectItem c => _bag.Has(c.ItemId) ? Result.OK : Result.KHONG_CO_GI,
        PlaceBuilding c => _here.Buildings.CheckPlace(c.DefId, c.Origin),
        MoveBuilding c => _here.Buildings.CheckMove(c.BuildingId, c.Origin, c.Turned),
        _ => throw new ArgumentException($"Lệnh lạ: {command}.", nameof(command)),
    };

    public Result Execute(ICommand command)
    {
        Result result = Check(command);
        if (result != Result.OK) return result;

        switch (command)
        {
            case GreetStall: _town.Greet(StallHere()!.Person); break;
            case SetBrood c: _here.Actions.Brood(c.AnimalId); break;
            case WidenCoop: _here.Actions.Widen(); break;
            case BuyWare or Haggle or WalkAway or SellWare or SellAnimal or GiftStall: _town.Execute(command, StallHere()!, _here.Stock, _here.Survival); break;
            case PlaceBuilding c: _here.Buildings.Place(c.DefId, c.Origin); break;
            case MoveBuilding c: _here.Buildings.Move(c.BuildingId, c.Origin, c.Turned); break;
            case TakeGoods c: _here.Actions.Take(c.ItemId); break;
            case SetKeep c: _here.Stock.SetKeep(c.ItemId, c.Amount); break;
            case SellGoods or BuyItem or BuyAnimal: _here.Actions.Trade(command); break;
            case BuyRod c: _here.Rods.Execute(c); break;
            case RepairRod c: _here.Rods.Execute(c); break;
            case GiveRelic c: _here.Actions.Give(c.ItemId); break;
            case GiveGift c: _here.Actions.Gift(c.ItemId); break;
            case HelpRequest c: _here.Actions.Help(c.RequestId); break;
            case GreetVillager: _quests.Greet(TalkHere()!.VillagerId); break;
            case Contribute c: _quests.Contribute(c.ProjectId, c.ItemId); break;
            case GiveToFestival c: _here.Festivals.Give(OfferedGift(c.GiftId)!); break;
            case NameAnimal c: _here.Animals.Name(c.AnimalId, c.Name); break;
            case TakeTool c: _here.Actions.TakeTool(c.ToolId); break;
            case PutDown: _here.Actions.PutDown(); break;
            case Cook c: _here.Actions.Cook(c.DishId); break;
            case EatHeld: _here.Survival.EatHeld(); break;
            case Craft c: _here.Crafting.Make(c.Id); break;
            case AcceptMeal: _here.Survival.Accept(TalkHere()!.VillagerId); break;
            case ChangeLook c: State.NhanVat = c.Look; break;
            case SetVillageCode c: State.MaLang = c.Code; break;
            case PackGift c: _here.Stock.Take(new Dictionary<string, int> { [c.ItemId] = c.Amount }); break;
            case OpenGift { Gift: var gift }:
                State.QuaDaMoList.Add(gift.Ma);
                (TrangThaiVung yard, TrangThaiCongTrinh house) = FindHome();
                _regions.First(r => r.State == yard).Storage.Drop(new Dictionary<string, int> { [gift.Mon] = gift.So }, _data.CongTrinh[house.Loai].DoorAt(house.O));
                break;
            case AskHelpers c:
                TrangThaiBanChoi asked = _neighbours.Find(c.CompanionId)!;
                if (c.Wish != null) _neighbours.Accept(asked, c.Wish);
                else asked.GiupDen = State.BuocTrongNgay;   // cất nốt hàng của làng rồi về
                Companion(c.CompanionId).Heed();
                break;
            case GreetCompanion c: _neighbours.Greet(_neighbours.Find(c.CompanionId)!); break;
            case GiftCompanion c: _neighbours.Gift(_neighbours.Find(c.CompanionId)!); break;
            case GiveToCompanion c: _neighbours.Give(_neighbours.Find(c.CompanionId)!, _here.Stock); break;
            case SelectItem c: _bag.Select(c.ItemId); break;
            case ExtendHome c: _home.Start(c.Id); break;
            case AcceptShift: _living.Accept(TalkHere()!.VillagerId); break;
            case DropShift: _living.Drop(); break;
            case SpendTag: _living.Spend(TalkHere()!.VillagerId); break;
            // Ngủ bằng lệnh Sleep hoặc bằng phím E ở cửa nhà mình đều như nhau.
            case Interact when PeekInteract() is { ActionId: RuleIds.VaoNha }: EnterHome(); break;
            case Interact when PeekInteract() is { ActionId: RuleIds.GiuongCung }:
                _here.Survival.Spend(RuleIds.GiuongCung);
                _here.Wild.Draw(_here.Wild.Target()!);
                break;
            case Interact when PeekInteract() is { ActionId: RuleIds.BanTen }: _here.Wild.Shoot(); break;
            case Interact when PeekInteract() is { ActionId: not RuleIds.Ngu } work: _here.Actions.Start(work); break;
            default: SleepUntilMorning(); break;
        }
        if (command is PlaceBuilding or MoveBuilding) MakeWayIn(_here);
        _living.Observe();
        _quests.Observe();
        return result;
    }

    private CongTrinh? Bench() => PeekInteract() is { ActionId: RuleIds.LamDo } hint ? _here.Actions.BenchAt(hint.Tile) : null;

    public IReadOnlyList<CraftChoice> Crafts() => Bench() is { } bench ? _here.Crafting.Choices(bench) : [];

    public IReadOnlyList<VetChan> Tracks() =>
        _data.BanDo[Region.BanDo].Thu.Count == 0 ? [] : WildSystem.Trails(_data, _data.BanDo[Region.BanDo], State.Ngay);

    public NgamNow? Aim => _here.Wild.Aim;

    /// <summary>Thứ góp cho hội này, nếu người trước mặt đang nhận.</summary>
    private GopHoi? OfferedGift(string id) => TalkHere()?.FestivalGifts.FirstOrDefault(g => g.Id == id);

    private CompanionSystem Companion(string id) => _companions.First(c => c.Id == id);

    /// <summary>Nhờ thì đứng cạnh mà nói; thôi nhờ cũng vậy.</summary>
    private Result CheckAsk(AskHelpers c)
    {
        if (_neighbours.Find(c.CompanionId) is not { } b || !_neighbours.IsNear(b)) return Result.KHONG_CO_GI;
        if (c.Wish == null) return b.Nho == null ? Result.KHONG_CO_GI : Result.OK;
        return !_data.BanChoi.Nho.ContainsKey(c.Wish) ? Result.KHONG_CO_GI : _neighbours.CheckAsk(b, c.Wish, Companion(c.CompanionId).FinishedHouse != null);
    }

    /// <summary>Người chơi máy đứng đủ gần để nói chuyện, null nếu không có ai.</summary>
    public string? CompanionHere() => _neighbours.Here();

    /// <summary>0 là chưa biết tên, rồi biết tên, quen, thân.</summary>
    public int Familiarity(string companionId) => _neighbours.Find(companionId) is { } b ? _neighbours.LevelOf(b) : 0;

    /// <summary>Vừa có công trình đặt xuống ở vùng này: người chơi máy đang đứng chỗ đó thì tránh ra.</summary>
    private void MakeWayIn(Region region)
    {
        CompanionSystem[] crowd = [.. _companions.Where(c => c.Here == region)];
        if (crowd.Length == 0) return;
        int[,] fromEntrance = Paths.StepsTo(_data.BanDo[region.State.BanDo].LoiVao, region.Map.Cols, region.Map.Rows, region.Map.IsWalkable);
        foreach (CompanionSystem companion in crowd) companion.MakeWay(fromEntrance);
    }

    public Hint? PeekInteract() => _here.Actions.Peek();
    public IReadOnlyList<FishShadow> Shadows => Visiting == null ? _here.Fishing.Shadows() : [];
    public FishFight? Fight => _here.Fishing.Fight;
    public IReadOnlyList<RodView> Rods => _here.Rods.Views;
    public IReadOnlyList<BowView> Bows => _here.Rods.Bows;

    public string? LookingAt() => _here.Actions.LookingAt();

    public string? MissingTool() => _here.Actions.MissingTool();

    public IReadOnlyDictionary<string, int>? StockHere() =>
        PeekInteract() is { ActionId: RuleIds.LayHang, Tile: var door } ? Map.BuildingAtDoor(door)!.Ton : null;

    public IReadOnlyList<DishNow>? DishesHere() => _here.Actions.Dishes();

    public BodyNow? Body => _here.Survival.Now;

    public Shop? ShopHere() => _here.Actions.Shop();
    public CoopNow? CoopHere() => _here.Actions.Coop();

    public Conversation? TalkHere() => _here.Actions.Talk();

    public IReadOnlyList<TrangThaiDanLang> Campers => !_living.IsOn ? [] :
        [.. State.LangSong!.Tro.Where(c => !_living.IsInside(c) && _living.CamperAt(Region, c.O) != null)
            .Select(c => new TrangThaiDanLang(c.Loai, nha: 0, c.O, c.OToi, c.BuocDi, moiVe: false, viec: null, ngayVe: State.Ngay))];

    public IReadOnlyList<(string VillagerId, Tile Tile, bool Full)> Baskets => !_living.IsOn ? [] :
        [.. from person in _data.DanLang.Keys
            let basket = _living.BasketOf(person)
            where basket?.Region == _here
            select (person, basket!.Value.Tile, State.LangSong!.Gio.Any(g => g.Nguoi == person))];

    public (Tile Door, int Count)? Porch
    {
        get
        {
            if (Visiting != null) return null;
            int count = (State.LangSong?.The.Sum(t => t.So) ?? 0) + State.BanChoiList.Sum(b => Math.Max(0, -(b.QuanHe?.NoCong ?? 0)));
            (TrangThaiVung yard, TrangThaiCongTrinh house) = FindHome();
            return count > 0 && yard == Region ? (_data.CongTrinh[house.Loai].DoorAt(house.O), count) : null;
        }
    }

    // Người còn ở lều không nằm trong danh sách dân của vùng nào.
    private Region? RegionOf(TrangThaiDanLang villager) => _regions.FirstOrDefault(r => r.State.DanLangList.Contains(villager));

    public bool IsHome(TrangThaiDanLang villager) => RegionOf(villager)?.Villagers.IsHome(villager) == true;

    public Pose? PoseOf(TrangThaiDanLang villager) => RegionOf(villager)?.Villagers.PoseOf(villager);

    public Festival? Festival => _here.Festivals.View;

    public bool IsSharedHarvest => _here.SharedHarvest.IsOn;

    public IReadOnlyDictionary<string, int>? SharedMeal => _here.SharedHarvest.Meal();

    public StoryNow? Story => _here.Stories.Now;

    public IReadOnlyList<Sign> Signs => Visiting == null ? _here.Signs.Now : [];
    public HouseLetter? LetterAt(int houseId) => Visiting == null ? _here.Villagers.LetterAt(houseId) : null;
    public StoryNow? WaitingStory => Visiting == null ? _here.Stories.Waiting : null;

    public string? MoodOf(TrangThaiDanLang villager) => RegionOf(villager)?.Villagers.MoodOf(villager);

    public Tile? RequestBoard => _here.Requests.Board;

    public IReadOnlyList<LoiNho> Requests => _here.Requests.Open;

    public QuestBook? Quests => Visiting == null ? _quests.View : null;

    public Tile? GuideTile => Visiting == null ? _quests.Guide(_here) : null;

    public bool IsCelebrating(TrangThaiDanLang villager) => RegionOf(villager)?.Villagers.IsCelebrating(villager) == true;

    public Tile RestingSeat(TrangThaiDanLang villager) => _regions.First(r => r.State.DanLangList.Contains(villager)).Villagers.RestingSeat(villager);

    public Tile? PlaceOf(TrangThaiVatNuoi animal) => _here.Animals.PlaceOf(animal);

    public int FriendshipWith(string villagerId) => _friends.LevelOf(villagerId);

    public bool IsTooFarToHaul(Tile t)
    {
        Region[] village = [.. _regions.Where(r => r.State.LangId == Region.LangId)];
        bool hasHauler = village.SelectMany(r => r.State.DanLangList).Any(v => _data.DanLang[v.Loai].Lich.Any(l => RuleIds.HaulingShifts.Contains(l.Lam)));
        return hasHauler && Region.DongList.Exists(d => d.O == t && village.Any(r => r.Storage.Accepting(d.Mon).Any()) && !_here.Villagers.WillCollect(d));
    }

    public int InStock(string item) => _here.Stock.InStock(item);

    public int KeepOf(string item) => _here.Stock.KeepOf(item);

    public IReadOnlyDictionary<string, int> Missing(string defId) => _here.Buildings.Missing(defId);

    public int NightsToBuild(string defId) => _help.NightsToBuild(_data.CongTrinh[defId], Region.LangId);

    public IReadOnlyList<IGameEvent> DrainEvents()
    {
        IGameEvent[] events = [.. _events];
        _events.Clear();
        _quests.Forget();
        _living.Forget();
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
                people.Add(new TrangThaiDanLang(person, buildings[^1].Id, def.DoorAt(c.O), def.DoorAt(c.O), buocDi: 0, moiVe: false, viec: null, ngayVe: State.Ngay));
        }
        // Công trình lấy id trước, vật nuôi sau, theo thứ tự trong bản đồ.
        foreach ((CongTrinhCoSan c, TrangThaiCongTrinh coop) in map.CongTrinh.Zip(buildings))
            foreach (string animal in c.VatNuoi ?? [])
                animals.Add(new TrangThaiVatNuoi(State.IdKe++, animal, coop.Id, daAn: false));
        return new TrangThaiVung(map.LangId, map.VungId, map.Id, buildings, dong: [], ruong: [], daLay: [.. ResourceSystem.EmptySpots(_data, map, State.Ngay).Select(t => new TaiNguyenDaLay(t, State.Ngay))], nenHoang: [], animals, people);
    }

    /// <summary>Đưa vào chạy những người chơi máy đã có trong ván, và thêm người còn thiếu nếu được phép.</summary>
    private void AddCompanions(bool addMissing)
    {
        _companions.Clear();
        int before = State.BanChoiList.Count;
        if (addMissing)
        {
            TrangThaiNguoiChoi player = State.NguoiChoi;
            foreach ((int i, NguoiBanChoi def) in _data.BanChoi.Nguoi.Take(_data.BanChoi.SoNguoi).Index())
            {
                if (State.BanChoiList.Exists(b => b.Id == def.Id)) continue;
                TrangThaiNguoiChoi body = new(player.LangId, player.VungId, player.X, player.Y, Huong.Xuong, tay: null, dangLam: null,
                    tui: [.. _data.BanChoi.BanDau.Select(g => new SoHang(g.Key, g.Value))], dangChon: null, cauCa: null, soLanCau: 0);
                State.BanChoiList.Add(new TrangThaiBanChoi(def.Id, body, hat: (uint)(i + 1) * 2654435761, cho: 0, soViec: 0, yDinh: null, oToi: null, kho: def.Dat == null ? null : _data.BanChoi.KhoDau));
            }
        }
        foreach (TrangThaiBanChoi companion in State.BanChoiList)
            _companions.Add(new CompanionSystem(_data, State, companion, _calendar, _help, _plans, _regions, MakeWayIn, _events));
        GatherCompanions(skip: before);
    }

    /// <summary>
    /// Sáng ra ai có nhà thì đứng trước nhà mình, chưa có thì ở mảnh đất của mình; người giúp làng, và mọi người trong ngày đầu, thì
    /// quanh cửa nhà người chơi. Mỗi người một chỗ cách nhau, không giẫm lên ruộng và không chắn ngay cửa.
    /// </summary>
    /// <param name="skip">Bỏ qua chừng này người đầu, vì họ đã có chỗ đứng trong bản lưu.</param>
    private void GatherCompanions(int skip = 0)
    {
        (TrangThaiVung yard, TrangThaiCongTrinh shared) = FindHome();
        Region home = _regions.First(r => r.State == yard);
        Tile sharedDoor = _data.CongTrinh[shared.Loai].DoorAt(shared.O);
        HashSet<Tile> exits = [.. _data.BanDo[yard.BanDo].LoiDi.Select(way => way.O)], taken = [];
        foreach (IGrouping<Tile, CompanionSystem> neighbours in _companions.Skip(skip).GroupBy(c =>
            c.FinishedHouse is { } house ? _data.CongTrinh[house.Loai].DoorAt(house.O) : State.Ngay > 1 && c.Camp is { } camp ? camp : sharedDoor))
        {
            Tile[] places = [.. Paths.DistancesFrom(neighbours.Key, home.Map.IsWalkable)
                .Where(p => p.Value >= 2 && (p.Key.X + p.Key.Y - neighbours.Key.X - neighbours.Key.Y) % 2 == 0 && !home.Map.GroundAt(p.Key).Gieo && !exits.Contains(p.Key) && !taken.Contains(p.Key))
                .OrderBy(p => p.Value).Select(p => p.Key).Take(_companions.Count)];
            foreach ((int i, CompanionSystem companion) in neighbours.Index())
            {
                Tile place = places.Length == 0 ? neighbours.Key : places[i % places.Length];
                taken.Add(place);
                companion.Morning(home, place);
            }
        }
    }

    private Region PlayerRegion() =>
        _regions.First(r => (r.State.LangId, r.State.VungId) == (State.NguoiChoi.LangId, State.NguoiChoi.VungId));

    /// <summary>Đi một bước. Chân chạm ô lối đi thì sang ngay vùng bên cạnh.</summary>
    private void Walk(MoveInput move)
    {
        _here.Movement.Step(move);
        Tile feet = _here.Movement.StandingTile();
        if (_data.BanDo[Region.BanDo].CuaRa == feet)
        {
            LeaveHome();
            return;
        }
        if (_here.Ways.OpenAt(feet) is not { } exit) return;
        PutPlayer(Region.LangId, exit.Vung, exit.Toi);
        _events.Add(new RegionEntered(Region.LangId, Region.VungId));
    }

    private void EnterHome()
    {
        BanDo inside = _data.Interior(Region.LangId, FindHome().Home.Loai)!;
        PutPlayer(inside.LangId, inside.VungId, inside.LoiVao);
        State.NguoiChoi.Huong = Huong.Len;
        _events.Add(new RegionEntered(Region.LangId, Region.VungId));
    }

    private void LeaveHome()
    {
        PutPlayerAtHome();
        State.NguoiChoi.Huong = Huong.Xuong;
        _events.Add(new RegionEntered(Region.LangId, Region.VungId));
    }

    /// <summary>Một đêm, mục 2.5 của MILESTONE_1_PLAN.md.</summary>
    private void SleepUntilMorning()
    {
        // Chạy nốt ngày, người chơi đứng yên, để ngủ sớm không mất việc của dân làng.
        _here.Actions.StopFishing();
        State.DangKe = null;
        State.NguoiChoi.Ngam = null;
        State.NguoiChoi.DiKhe = false;
        while (!_time.DayIsOver) StepVillage(default);
        TrangThaiCongTrinh[] unfinished = [.. State.VungList.SelectMany(v => v.CongTrinhList).Where(c => c.Chu != null && !IsFinished(c))];
        _here.Survival.Night(_home.SleepShare(rained: _calendar.IsRaining));
        int extraNights = _living.TakePromises(RuleIds.TraDung).Count;
        foreach (Region region in _regions) region.Night();
        _home.Night();
        for (int i = 0; i < extraNights; i++)
        {
            foreach (Region region in _regions) region.Buildings.Night(villageOnly: true);
            _home.Night();
        }
        foreach (CompanionSystem companion in _companions) companion.Night();
        State.NguoiChoi.SoLanCau = 0;
        _time.StartNextDay();
        PutPlayerAtHome();
        if (_calendar.SeasonJustChanged)
        {
            foreach (Region region in _regions) region.ChangeSeason();
            _events.Add(new SeasonStarted(_calendar.Season));
        }
        FestivalSystem.ForgetOldGifts(_data, State);
        foreach (Region region in _regions)
        {
            region.Villagers.Morning();
            region.Festivals.Morning();
        }
        _living.Morning();
        _town.Morning(DeliverHome);
        LeaveGiftsAtHome();
        foreach (Region region in _regions)
        {
            region.Villagers.AnnounceCallers();
            region.Requests.Morning();
            region.SharedHarvest.Morning();
        }
        _quests.Morning();
        GatherCompanions();
        _neighbours.Morning(b => Companion(b.Id).Shortfall());
        foreach (TrangThaiCongTrinh c in unfinished.Where(IsFinished)) _events.Add(new CompanionFinished(c.Chu!, c.Id, c.Loai, c.Chu, Helpers: [c.Chu!]));
        AnnounceLevelUp();
        _events.Add(new DayStarted(State.Ngay));
    }

    /// <summary>Đem một món đồ lạ về nhà. Sai khi nhà chưa có chỗ bày.</summary>
    private bool DeliverHome(string thing) =>
        _regions.FirstOrDefault(r => r.Map.IsIndoors) is { } room && room.Buildings.PlaceNear(thing, _data.BanDo[room.State.BanDo].LoiVao, _ => false) != null;

    private void AnnounceLevelUp()
    {
        if (Level > _announcedLevel) _events.Add(new VillageLevelUp(Region.LangId, Level));
        _announcedLevel = Level;
    }

    /// <summary>Người đã thân, ở vùng nào cũng vậy, tới lượt thì để phần người chơi trước cửa.</summary>
    private void LeaveGiftsAtHome()
    {
        (TrangThaiVung yard, TrangThaiCongTrinh home) = FindHome();
        foreach (TrangThaiDanLang v in State.VungList.SelectMany(r => r.DanLangList).Where(v => !v.MoiVe && _friends.LeavesGiftToday(v.Loai)))
        {
            IReadOnlyDictionary<string, int> goods = _data.DanLang[v.Loai].Bieu!;
            _regions.First(r => r.State == yard).Storage.Drop(goods, _data.CongTrinh[home.Loai].DoorAt(home.O));
            _events.Add(new NeighborGiftLeft(v.Loai, goods));
        }
    }

    private bool IsFinished(TrangThaiCongTrinh c) => _data.CongTrinh[c.Loai].IsFinished(c.DemDaQua);

    /// <summary>Đặt người chơi ở ô cửa của công trình đầu tiên có <c>cho_ngu</c>.</summary>
    private void PutPlayerAtHome()
    {
        (TrangThaiVung region, TrangThaiCongTrinh home) = FindHome();
        PutPlayer(region.LangId, region.VungId, _data.CongTrinh[home.Loai].DoorAt(home.O));
    }

    /// <summary>Nhà của mình đã dựng xong; chưa có thì là nhà đang cho ngủ nhờ.</summary>
    private (TrangThaiVung Region, TrangThaiCongTrinh Home) FindHome()
    {
        (TrangThaiVung v, TrangThaiCongTrinh c)[] all = [.. State.VungList.SelectMany(v => v.CongTrinhList, (v, c) => (v, c))];
        return all.FirstOrDefault(p => _data.CongTrinh[p.c.Loai] is { ChoNgu: true } def && def.IsFinished(p.c.DemDaQua)) is { c: not null } own ? own
            : all.First(p => _data.CongTrinh[p.c.Loai] is { NguNho: true } or { ChoNgu: true });
    }

    /// <summary>Đặt người chơi vào tâm một ô của một vùng.</summary>
    internal void PutPlayer(string village, string region, Tile t)
    {
        TrangThaiNguoiChoi player = State.NguoiChoi;
        (player.LangId, player.VungId, player.X, player.Y) = (village, region, t.X + 0.5, t.Y + 0.5);
        _here = PlayerRegion();
    }
}
