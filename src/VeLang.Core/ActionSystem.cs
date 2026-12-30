using VeLang.Data;

namespace VeLang.Core;

/// <summary>Phím E, mục 3 của MILESTONE_1_PLAN.md: chọn việc, đếm thời gian, làm xong mới tính kết quả.</summary>
/// <param name="ownSeconds">Mỗi việc mất mấy giây, thay cho <c>giay_lam</c> chung.</param>
/// <param name="isNeighbours">Đất của người chơi máy: chỉ tưới giúp, nhặt lại hàng đã đặt xuống và chào hỏi, không gặt hay gieo hộ.</param>
internal sealed class ActionSystem(
    GameData data, TrangThaiNguoiChoi player, TrangThaiVung state, VillageMap map, MovementSystem movement, SurvivalSystem survival,
    StorageSystem storage, WaySystem ways, ResourceSystem resources, RuinSystem ruins, FieldSystem fields, DryingSystem drying, AnimalSystem animals, WorkshopSystem workshops, HaulSystem hauls, TradeSystem trade, TalkSystem talk, RequestSystem requests, SharedHarvestSystem harvest, FishingSystem fishing, ToolBox tools, List<IGameEvent> events, IReadOnlyDictionary<string, double>? ownSeconds, Func<Tile, bool> isNeighbours, Func<bool> hasHome, WildSystem? wild, LivingVillageSystem living, TownSystem town, VillageStock stock)
{
    /// <summary>Người chơi là khách ở làng bạn: chỉ trò chuyện, để lại quà ở <see cref="_giftDoor"/> và lên đò về.</summary>
    private bool _isGuest;
    private Tile? _giftDoor;

    /// <param name="giftDoor">Ô để lại quà, null nếu không ở vùng này.</param>
    public void TreatAsGuest(Tile? giftDoor) => (_isGuest, _giftDoor) = (true, giftDoor);

    public bool IsBusy => player.DangLam != null;

    /// <summary>Việc phím E sẽ làm lúc này; null nếu không có gì hoặc đang bận.</summary>
    public Hint? Peek()
    {
        if (IsBusy) return null;
        if (player.CauCa is { } line) return new Hint(line.Keo ? RuleIds.KeoCa : line.IsBiting() ? RuleIds.GiatCan : RuleIds.ChoCa, line.O);
        if (!_isGuest && wild?.AimTile is { } aimed) return new Hint(RuleIds.BanTen, aimed);
        // Đi khẽ mà có con thú trong tầm thì E là giương cung; không đi khẽ thì E vẫn chặt, hái như cũ.
        if (!_isGuest && wild?.Target() is { } prey && tools.Has(data.CanBang.CanCongCu.GetValueOrDefault(RuleIds.GiuongCung)) && survival.CanDo(RuleIds.GiuongCung))
            return new Hint(RuleIds.GiuongCung, prey.O);
        foreach (Tile t in TilesInReach())
            if (ActionsAt(t).FirstOrDefault() is { } action)
                return new Hint(action, t, action switch { RuleIds.Gieo => fields.SeedFor(t), RuleIds.LamXuong => workshops.Product(t), _ => null }, action == RuleIds.NoiChuyen ? talk.PersonAt(t)!.Loai : null);
        if (_isGuest) return null;
        // Sau mọi việc khác, để đứng ở bến ngày thuyền ghé thì vẫn mua bán được.
        foreach (Tile t in TilesInReach())
            if (CanCast(t)) return new Hint(RuleIds.CauCa, fishing.Target()?.Tile ?? t);
        // Đứng ở cửa kho đầy mà có con gà chạy ngang trước mặt thì vẫn phải nghe được là kho đầy.
        if (Refusal() != Result.KHONG_CO_GI) return null;
        foreach (Tile t in TilesInReach())
            if (animals.ToPet(t) is { } animal) return new Hint(RuleIds.VuotVe, t, Animal: animal);
        return null;
    }

    /// <summary>Công cụ còn thiếu cho việc ở ngay trước mặt, null nếu không thiếu gì.</summary>
    public string? MissingTool() => _isGuest ? null : TilesInReach().SelectMany(t => PossibleAt(t).Select(action => ToolFor(action, t)).Append(fishing.IsWater(t) ? ToolFor(RuleIds.CauCa, t) : null))
        .FirstOrDefault(tool => !tools.Has(tool));

    public Result Check() =>
        IsBusy ? Result.DANG_BAN
        : Peek() is { ActionId: RuleIds.LayHang or RuleIds.MuaBan or RuleIds.NoiChuyen or RuleIds.XemLoiNho or RuleIds.GuiQua or RuleIds.VeLang or RuleIds.NauAn or RuleIds.LamDo or RuleIds.VaoHang or RuleIds.XemChuong } ? Result.CHON_MON
        : Peek() is { ActionId: RuleIds.MoiCom } && harvest.Meal() == null ? Result.THIEU_COM
        : Peek() != null ? Result.OK
        : Refusal();

    /// <summary>Vì sao chẳng có việc gì làm được ở đây.</summary>
    private Result Refusal() =>
        _isGuest ? Result.KHONG_CO_GI
        : TilesInReach().Any(storage.IsFull) ? Result.KHO_DAY
        : TilesInReach().Any(storage.Refuses) ? Result.KHO_KHONG_NHAN
        : wild?.WantsToShootWithBrokenBow == true ? Result.CUNG_HONG
        : TilesInReach().Any(t => PossibleAt(t).Any(action => tools.Has(ToolFor(action, t)) && !survival.CanDo(action))) ? Result.HET_SUC
        : OwnTilesInReach().Any(animals.LacksFood) ? Result.THIEU_THUC_AN
        : TilesInReach().Any(workshops.LacksGoods) ? Result.THIEU_NGUYEN_LIEU
        : TilesInReach().Any(storage.BagIsFull) ? Result.TUI_DAY
        : TilesInReach().Any(ruins.IsResting) ? Result.DE_QUA_DEM
        : OwnTilesInReach().Any(fields.HasSeedForLater) ? Result.SAI_MUA
        : OwnTilesInReach().Any(fields.LacksSeed) ? Result.HET_HAT
        : MissingTool() != null ? Result.THIEU_CONG_CU
        : TilesInReach().Any(fishing.IsWater) && fishing.HandIsInTheWay ? Result.TAY_BAN
        : Result.KHONG_CO_GI;

    /// <summary>
    /// Thứ đang ở trước mặt khi phím E không có việc gì, để phần hình nói một câu thay vì im lặng: id công trình, id ô đất chặn
    /// đường, một trong <see cref="RuleIds.Sights"/>, hoặc <see cref="RuleIds.LoiDong"/> kèm vùng chưa sang được. Null khi trước mặt chẳng có gì.
    /// </summary>
    public string? LookingAt() => Peek() != null ? null : TilesInReach().Select(SightAt).FirstOrDefault(sight => sight != null);

    private string? SightAt(Tile t)
    {
        if (!map.Contains(t)) return null;
        if (map.IsSealed(t)) return RuleIds.GianChua;
        if ((map.BuildingAtDoor(t) ?? map.BuildingOn(t)) is { } building)
            return building.Me != null ? RuleIds.DangLamXuong : data.CongTrinh[building.Loai].IsFinished(building.DemDaQua) ? building.Loai : RuleIds.DangDung;
        if (ways.ClosedAt(t) is { } closed) return RuleIds.LoiDong + closed.Vung;
        if (fields.IsGrowing(t)) return RuleIds.CayDangLon;
        if (trade.IsPier(t)) return RuleIds.BenDo;
        return map.GroundAt(t) is { Di: false } ground ? ground.Id : null;
    }

    /// <summary>Chuồng mà phím E đang mở bảng, null nếu không có.</summary>
    public CoopNow? Coop() => Peek() is { ActionId: RuleIds.XemChuong } hint ? animals.CoopHere(hint.Tile) : null;

    public Result CheckBrood(string species) =>
        IsBusy ? Result.DANG_BAN : Peek() is { ActionId: RuleIds.XemChuong } hint ? animals.CheckBrood(hint.Tile, species, stock) : Result.KHONG_CO_GI;

    /// <summary>Chỉ gọi khi <see cref="CheckBrood"/> cho phép.</summary>
    public void Brood(string species)
    {
        animals.Brood(Peek()!.Value.Tile, species, stock);
        hauls.FitToWhatIsLeft();
    }

    public Result CheckWiden() =>
        IsBusy ? Result.DANG_BAN : Peek() is { ActionId: RuleIds.XemChuong } hint ? animals.CheckWiden(hint.Tile) : Result.KHONG_CO_GI;

    /// <summary>Chỉ gọi khi <see cref="CheckWiden"/> cho phép.</summary>
    public void Widen() => animals.Widen(Peek()!.Value.Tile);

    public Result CheckTake(string item) =>
        IsBusy ? Result.DANG_BAN
        : Peek() is { ActionId: RuleIds.LayHang } hint && storage.CanTakeOut(hint.Tile, item) ? Result.OK
        : Result.KHONG_CO_GI;

    /// <summary>Chỉ gọi khi <see cref="CheckTake"/> cho phép.</summary>
    public void Take(string item) => storage.TakeOut(Peek()!.Value.Tile, item);

    public Result CheckTrade(ICommand command) =>
        IsBusy ? Result.DANG_BAN : Shop() is { } shop ? trade.Check(command, shop) : Result.KHONG_CO_GI;

    /// <summary>Chỗ mua bán mà phím E đang mở, null nếu không có.</summary>
    public Shop? Shop() => Peek() is { ActionId: RuleIds.MuaBan } hint ? trade.ShopAt(hint.Tile) : null;

    /// <summary>Hôm nay chợ của làng họp phiên.</summary>
    public bool IsMarketDay => trade.IsMarketDay;

    /// <summary>Chỉ gọi khi <see cref="CheckTrade"/> cho phép.</summary>
    public void Trade(ICommand command)
    {
        trade.Execute(command, Shop()!);
        hauls.FitToWhatIsLeft();
    }

    public Conversation? Talk() =>
        Peek() is not { ActionId: RuleIds.NoiChuyen } hint ? null
        : _isGuest ? new Conversation(hint.VillagerId!, Lines: [], Relic: null, Tool: null, Gift: null, FestivalGifts: [], Requests: [])
        : talk.At(hint.Tile) is { } conversation ? conversation with { Meal = survival.IsOffered(conversation.VillagerId) } : null;

    public Result CheckGive(string item) =>
        IsBusy ? Result.DANG_BAN : Peek() is { ActionId: RuleIds.NoiChuyen } hint && talk.CanGive(hint.Tile, item) ? Result.OK : Result.KHONG_CO_GI;

    /// <summary>Chỉ gọi khi <see cref="CheckGive"/> cho phép.</summary>
    public void Give(string item) => storage.Receive(talk.Give(item), movement.StandingTile());

    public Result CheckGift(string item) =>
        IsBusy ? Result.DANG_BAN : Peek() is { ActionId: RuleIds.NoiChuyen } hint && player.Tay?.Mon == item && talk.CanGift(hint.Tile, item) ? Result.OK : Result.KHONG_CO_GI;

    /// <summary>Chỉ gọi khi <see cref="CheckGift"/> cho phép.</summary>
    public void Gift(string item)
    {
        Tile person = Peek()!.Value.Tile;
        player.Tay = player.Tay is { So: > 1 } hand ? hand with { So = hand.So - 1 } : null;
        talk.Gift(person, item);
    }

    public Result CheckHelp(string id) =>
        IsBusy ? Result.DANG_BAN : Talk()?.Requests.FirstOrDefault(r => r.Id == id) is { } request ? requests.CheckHelp(request) : Result.KHONG_CO_GI;

    /// <summary>Chỉ gọi khi <see cref="CheckHelp"/> cho phép.</summary>
    public void Help(string id)
    {
        LoiNho request = data.LoiNho[id];
        requests.Help(request);
        storage.Receive(request.Tra ?? new Dictionary<string, int>(), movement.StandingTile());
    }

    public Result CheckTakeTool(string tool) =>
        IsBusy ? Result.DANG_BAN : Peek() is { ActionId: RuleIds.NoiChuyen } hint && talk.CanTakeTool(hint.Tile, tool) ? Result.OK : Result.KHONG_CO_GI;

    /// <summary>Chỉ gọi khi <see cref="CheckTakeTool"/> cho phép.</summary>
    public void TakeTool(string tool) => talk.TakeTool(Peek()!.Value.Tile, tool);

    /// <summary>Những món nấu được ở bếp đang đứng trước mặt, null nếu không có bếp.</summary>
    public IReadOnlyList<DishNow>? Dishes() => Peek() is { ActionId: RuleIds.NauAn } ? survival.Dishes() : null;

    public Result CheckCook(string dish) => IsBusy ? Result.DANG_BAN : Dishes() == null ? Result.KHONG_CO_GI : survival.CheckCook(dish);

    /// <summary>Chỉ gọi khi <see cref="CheckCook"/> cho phép.</summary>
    public void Cook(string dish) => survival.Cook(dish, Peek()!.Value.Tile);

    public Result CheckEatHeld() => IsBusy ? Result.DANG_BAN : survival.CheckEatHeld();

    public Result CheckAcceptMeal() => IsBusy ? Result.DANG_BAN : Talk()?.Meal == true ? Result.OK : Result.KHONG_CO_GI;

    public Result CheckPutDown() => IsBusy ? Result.DANG_BAN : player.Tay == null ? Result.KHONG_CO_GI : Result.OK;

    /// <summary>Chỉ gọi khi <see cref="CheckPutDown"/> cho phép.</summary>
    public void PutDown() => storage.PutDown(movement.StandingTile());

    /// <summary>Việc này làm được ở ô này ngay lúc này, dù phím E có thể đang ưu tiên một việc khác.</summary>
    public bool CanDo(string action, Tile t) => !IsBusy && TilesInReach().Contains(t) && (action == RuleIds.CauCa ? CanCast(t) : ActionsAt(t).Contains(action));

    /// <summary>Bắt đầu một việc mất thời gian. Câu cá, vuốt ve và mời cơm thì mỗi lần bấm có kết quả ngay.</summary>
    public void Start(Hint hint)
    {
        switch (hint.ActionId)
        {
            case RuleIds.CauCa: fishing.Cast(hint.Tile); break;
            case RuleIds.ChoCa or RuleIds.GiatCan or RuleIds.KeoCa: fishing.Pull(); break;
            case RuleIds.VuotVe: animals.Pet(hint.Tile); break;
            case RuleIds.MoiCom: harvest.Invite(); break;
            default: player.DangLam = new ViecDangLam(hint.ActionId, hint.Tile, BuocLam: 0); break;
        }
    }

    /// <summary>Phao đang thả thì chờ thêm một bước; đi khỏi chỗ thì thu câu.</summary>
    public void StepFishing(MoveInput move) => fishing.Step(move);

    public void StopFishing() => fishing.Stop();

    /// <summary>Làm tiếp việc đang dở thêm một bước.</summary>
    public void Step()
    {
        ViecDangLam job = player.DangLam!;
        job = job with { BuocLam = job.BuocLam + 1 };
        bool done = job.BuocLam >= (ownSeconds == null ? data.CanBang.StepsFor(job.Viec) : ownSeconds[job.Viec] * data.CanBang.BuocMoiGiay) * survival.WorkFactor * Skills.Factor(data, player, job.Viec);
        player.DangLam = done ? null : job;
        // Kiểm lại điều kiện, vì mọi thứ có thể đã đổi trong lúc làm.
        if (done && ActionsAt(job.O).Contains(job.Viec)) Finish(job.Viec, job.O);
    }

    /// <summary>Ô trước mặt trước, không có gì để làm mới tới ô đang đứng.</summary>
    private Tile[] TilesInReach() => [movement.FacedTile(), movement.StandingTile()];

    private IEnumerable<Tile> OwnTilesInReach() => TilesInReach().Where(t => !isNeighbours(t));

    /// <summary>Thả câu được ở ô này. Không nằm trong <see cref="ActionsAt"/> vì chỉ xét khi chẳng còn việc gì khác.</summary>
    private bool CanCast(Tile t) => fishing.CanCast(t) && tools.Has(ToolFor(RuleIds.CauCa, t));

    private string? ToolFor(string action, Tile t) =>
        map.Contains(t) && map.ResourceAt(t) is { } resource && resource.Viec == action ? resource.CanCongCu : data.CanBang.CanCongCu.GetValueOrDefault(action);

    /// <summary>Mọi việc hợp lệ trên một ô, theo thứ tự của bảng phím E; việc đầu tiên là việc được chọn.</summary>
    private IEnumerable<string> ActionsAt(Tile t) => PossibleAt(t).Where(action => tools.Has(ToolFor(action, t)) && survival.CanDo(action));

    /// <summary>Như <see cref="ActionsAt"/>, kể cả việc còn thiếu công cụ.</summary>
    private IEnumerable<string> PossibleAt(Tile t)
    {
        if (_isGuest)
        {
            if (t == _giftDoor) yield return RuleIds.GuiQua;
            if (trade.IsPier(t)) yield return RuleIds.VeLang;
            if (talk.PersonAt(t) != null) yield return RuleIds.NoiChuyen;
            yield break;
        }
        if (isNeighbours(t))
        {
            if (storage.CanPickUp(t)) yield return RuleIds.Nhat;
            if (fields.CanWater(t)) yield return RuleIds.Tuoi;
            if (talk.PersonAt(t) != null) yield return RuleIds.NoiChuyen;
            yield break;
        }
        if (drying.CanSpread(t)) yield return RuleIds.Phoi;
        if (storage.CanPickUp(t)) yield return RuleIds.Nhat;
        if (wild?.CanLift(t) == true) yield return RuleIds.GoBay;
        if (storage.CanStore(t)) yield return RuleIds.CatKho;
        if (storage.CanTakeOut(t)) yield return RuleIds.LayHang;
        if (town.At(state, t) != null) yield return RuleIds.VaoHang;
        if (trade.CanTrade(t)) yield return RuleIds.MuaBan;
        if (animals.CanFeed(t)) yield return RuleIds.ChoAn;
        if (animals.HasMenu(t) && !animals.LacksFood(t)) yield return RuleIds.XemChuong;
        if (workshops.CanStart(t)) yield return RuleIds.LamXuong;
        if (survival.IsHearth(t)) yield return RuleIds.NauAn;
        if (BenchAt(t) != null) yield return RuleIds.LamDo;
        // Có nhà của mình rồi thì không ngủ nhờ nữa.
        if (map.UsableAt(t) is { } building && data.CongTrinh[building.Loai] is var bed)
        {
            // Nhà của mình vào được trong thì ngủ ở giường bên trong.
            if (!_isGuest && building.Chu == null && data.Interior(player.LangId, building.Loai) != null) yield return RuleIds.VaoNha;
            else if (bed.Giuong != null || bed.ChoNgu || bed.NguNho && !hasHome()) yield return RuleIds.Ngu;
        }
        if (map.Contains(t) && map.ResourceAt(t) is { } resource) yield return resource.Viec;
        if (ruins.CanDig(t)) yield return RuleIds.DonNen;
        if (fields.CanSow(t)) yield return RuleIds.Gieo;
        if (fields.CanHarvest(t)) yield return RuleIds.Gat;
        if (fields.CanWater(t)) yield return RuleIds.Tuoi;
        if (fields.CareAt(t) is { } care) yield return care.Viec;
        if (fields.CanFertilize(t)) yield return RuleIds.BonPhan;
        if (harvest.CanInvite(t)) yield return RuleIds.MoiCom;
        if (requests.Board == t) yield return RuleIds.XemLoiNho;
        if (talk.PersonAt(t) != null) yield return RuleIds.NoiChuyen;   // sau cùng, để người đứng trước kho không chắn việc cất hàng
        else if (living.BasketAt(state, t) != null) yield return RuleIds.MuaBan;
        if (wild?.CanSet(t) == true) yield return RuleIds.DatBay;
    }

    /// <summary>Bàn làm đồ dùng được ở ô này, null nếu không có.</summary>
    public CongTrinh? BenchAt(Tile t) =>
        map.UsableAt(t) is { Chu: null } c && data.CongTrinh[c.Loai] is { LamDo: not null } bench && bench.IsFinished(c.DemDaQua) ? bench : null;

    private void Finish(string action, Tile t)
    {
        survival.Spend(action);
        switch (action)
        {
            case RuleIds.Phoi: storage.PutDown(t); break;
            case RuleIds.Nhat: storage.PickUp(t); break;
            case RuleIds.DatBay: wild!.Set(t); break;
            case RuleIds.GoBay: wild!.Lift(t); break;
            case RuleIds.CatKho: storage.Store(t); break;
            case RuleIds.ChoAn: animals.Feed(t); break;
            case RuleIds.LamXuong: workshops.Start(t); break;
            case RuleIds.Gieo: fields.Sow(t); break;
            case RuleIds.Gat: fields.Harvest(t); break;
            case RuleIds.Tuoi: fields.Water(t); break;
            case RuleIds.BonPhan: fields.Fertilize(t); break;
            case RuleIds.DonNen: ruins.Dig(t); break;
            case var care when fields.CareAt(t)?.Viec == care: fields.Tend(t, care); break;
            default: resources.Gather(t); break; // Việc trên tài nguyên lấy tên từ JSON.
        }
        hauls.FitToWhatIsLeft();
        events.Add(new ActionDone(action, t));
    }
}
