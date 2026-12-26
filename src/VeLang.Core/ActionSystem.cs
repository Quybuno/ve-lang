using VeLang.Data;

namespace VeLang.Core;

/// <summary>Phím E, mục 3 của MILESTONE_1_PLAN.md: chọn việc, đếm thời gian, làm xong mới tính kết quả.</summary>
/// <param name="ownSeconds">Mỗi việc mất mấy giây, thay cho <c>giay_lam</c> chung.</param>
internal sealed class ActionSystem(
    GameData data, TrangThaiNguoiChoi player, VillageMap map, MovementSystem movement,
    StorageSystem storage, ResourceSystem resources, RuinSystem ruins, FieldSystem fields, DryingSystem drying, AnimalSystem animals, HaulSystem hauls, TradeSystem trade, TalkSystem talk, List<IGameEvent> events, IReadOnlyDictionary<string, double>? ownSeconds = null)
{
    public bool IsBusy => player.DangLam != null;

    /// <summary>Việc phím E sẽ làm lúc này; null nếu không có gì hoặc đang bận.</summary>
    public Hint? Peek()
    {
        if (IsBusy) return null;
        foreach (Tile t in TilesInReach())
            if (ActionsAt(t).FirstOrDefault() is { } action)
                return new Hint(action, t, action == RuleIds.Gieo ? fields.SeedFor(t) : null, action == RuleIds.NoiChuyen ? talk.PersonAt(t)!.Loai : null);
        return null;
    }

    public Result Check() =>
        IsBusy ? Result.DANG_BAN
        : Peek() is { ActionId: RuleIds.LayHang or RuleIds.MuaBan or RuleIds.NoiChuyen } ? Result.CHON_MON
        : Peek() != null ? Result.OK
        : TilesInReach().Any(storage.IsFull) ? Result.KHO_DAY
        : TilesInReach().Any(storage.Refuses) ? Result.KHO_KHONG_NHAN
        : TilesInReach().Any(animals.LacksFood) ? Result.THIEU_THUC_AN
        : TilesInReach().Any(storage.BagIsFull) ? Result.TUI_DAY
        : TilesInReach().Any(ruins.IsResting) ? Result.DE_QUA_DEM
        : TilesInReach().Any(fields.LacksSeed) ? Result.HET_HAT
        : Result.KHONG_CO_GI;

    /// <summary>
    /// Thứ đang ở trước mặt khi phím E không có việc gì, để phần hình nói một câu thay vì im lặng: id công trình, id ô đất chặn
    /// đường, hoặc một trong <see cref="RuleIds.Sights"/>. Null khi trước mặt chẳng có gì.
    /// </summary>
    public string? LookingAt() => Peek() != null ? null : TilesInReach().Select(SightAt).FirstOrDefault(sight => sight != null);

    private string? SightAt(Tile t)
    {
        if (!map.Contains(t)) return null;
        if ((map.BuildingAtDoor(t) ?? map.BuildingOn(t)) is { } building)
            return data.CongTrinh[building.Loai].IsFinished(building.DemDaQua) ? building.Loai : RuleIds.DangDung;
        if (fields.IsGrowing(t)) return RuleIds.CayDangLon;
        if (trade.IsPier(t)) return RuleIds.BenDo;
        return map.GroundAt(t) is { Di: false } ground ? ground.Id : null;
    }

    public Result CheckTake(string item) =>
        IsBusy ? Result.DANG_BAN
        : Peek() is { ActionId: RuleIds.LayHang } hint && storage.CanTakeOut(hint.Tile, item) ? Result.OK
        : Result.KHONG_CO_GI;

    /// <summary>Chỉ gọi khi <see cref="CheckTake"/> cho phép.</summary>
    public void Take(string item) => storage.TakeOut(Peek()!.Value.Tile, item);

    public Result CheckTrade(ICommand command) =>
        IsBusy ? Result.DANG_BAN : Peek() is { ActionId: RuleIds.MuaBan } ? trade.Check(command) : Result.KHONG_CO_GI;

    /// <summary>Chỉ gọi khi <see cref="CheckTrade"/> cho phép.</summary>
    public void Trade(ICommand command)
    {
        trade.Execute(command);
        hauls.FitToWhatIsLeft();
    }

    public Conversation? Talk() => Peek() is { ActionId: RuleIds.NoiChuyen } hint ? talk.At(hint.Tile) : null;

    public Result CheckGive(string item) =>
        IsBusy ? Result.DANG_BAN : Peek() is { ActionId: RuleIds.NoiChuyen } hint && talk.CanGive(hint.Tile, item) ? Result.OK : Result.KHONG_CO_GI;

    /// <summary>Chỉ gọi khi <see cref="CheckGive"/> cho phép.</summary>
    public void Give(string item) => storage.Receive(talk.Give(item), movement.StandingTile());

    public Result CheckPutDown() => IsBusy ? Result.DANG_BAN : player.Tay == null ? Result.KHONG_CO_GI : Result.OK;

    /// <summary>Chỉ gọi khi <see cref="CheckPutDown"/> cho phép.</summary>
    public void PutDown() => storage.PutDown(movement.StandingTile());

    /// <summary>Việc này làm được ở ô này ngay lúc này, dù phím E có thể đang ưu tiên một việc khác.</summary>
    public bool CanDo(string action, Tile t) => !IsBusy && TilesInReach().Contains(t) && ActionsAt(t).Contains(action);

    public void Start(Hint hint) => player.DangLam = new ViecDangLam(hint.ActionId, hint.Tile, BuocLam: 0);

    /// <summary>Làm tiếp việc đang dở thêm một bước.</summary>
    public void Step()
    {
        ViecDangLam job = player.DangLam!;
        job = job with { BuocLam = job.BuocLam + 1 };
        bool done = job.BuocLam >= (ownSeconds == null ? data.CanBang.StepsFor(job.Viec) : ownSeconds[job.Viec] * data.CanBang.BuocMoiGiay);
        player.DangLam = done ? null : job;
        // Kiểm lại điều kiện, vì mọi thứ có thể đã đổi trong lúc làm.
        if (done && ActionsAt(job.O).Contains(job.Viec)) Finish(job.Viec, job.O);
    }

    /// <summary>Ô trước mặt trước, không có gì để làm mới tới ô đang đứng.</summary>
    private Tile[] TilesInReach() => [movement.FacedTile(), movement.StandingTile()];

    /// <summary>Mọi việc hợp lệ trên một ô, theo thứ tự của bảng phím E; việc đầu tiên là việc được chọn.</summary>
    private IEnumerable<string> ActionsAt(Tile t)
    {
        if (drying.CanSpread(t)) yield return RuleIds.Phoi;
        if (storage.CanPickUp(t)) yield return RuleIds.Nhat;
        if (storage.CanStore(t)) yield return RuleIds.CatKho;
        if (storage.CanTakeOut(t)) yield return RuleIds.LayHang;
        if (trade.CanTrade(t)) yield return RuleIds.MuaBan;
        if (animals.CanFeed(t)) yield return RuleIds.ChoAn;
        if (map.BuildingAtDoor(t) is { } building && data.CongTrinh[building.Loai].ChoNgu) yield return RuleIds.Ngu;
        if (map.Contains(t) && map.ResourceAt(t) is { } resource) yield return resource.Viec;
        if (ruins.CanDig(t)) yield return RuleIds.DonNen;
        if (fields.CanSow(t)) yield return RuleIds.Gieo;
        if (fields.CanHarvest(t)) yield return RuleIds.Gat;
        if (fields.CanWater(t)) yield return RuleIds.Tuoi;
        if (talk.PersonAt(t) != null) yield return RuleIds.NoiChuyen;   // sau cùng, để người đứng trước kho không chắn việc cất hàng
    }

    private void Finish(string action, Tile t)
    {
        switch (action)
        {
            case RuleIds.Phoi: storage.PutDown(t); break;
            case RuleIds.Nhat: storage.PickUp(t); break;
            case RuleIds.CatKho: storage.Store(t); break;
            case RuleIds.ChoAn: animals.Feed(t); break;
            case RuleIds.Gieo: fields.Sow(t); break;
            case RuleIds.Gat: fields.Harvest(t); break;
            case RuleIds.Tuoi: fields.Water(t); break;
            case RuleIds.DonNen: ruins.Dig(t); break;
            default: resources.Gather(t); break; // Việc trên tài nguyên lấy tên từ JSON.
        }
        hauls.FitToWhatIsLeft();
        events.Add(new ActionDone(action, t));
    }
}
