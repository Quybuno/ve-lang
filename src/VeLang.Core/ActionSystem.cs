using VeLang.Data;

namespace VeLang.Core;

/// <summary>Phím E, mục 3 của MILESTONE_1_PLAN.md: chọn việc, đếm thời gian, làm xong mới tính kết quả.</summary>
internal sealed class ActionSystem(
    GameData data, TrangThaiNguoiChoi player, TrangThaiVung state, VillageMap map, MovementSystem movement,
    StorageSystem storage, FieldSystem fields, AnimalSystem animals, HaulSystem hauls, List<IGameEvent> events)
{
    public bool IsBusy => player.DangLam != null;

    /// <summary>Việc phím E sẽ làm lúc này; null nếu không có gì hoặc đang bận.</summary>
    public Hint? Peek()
    {
        if (IsBusy) return null;
        foreach (Tile t in TilesInReach())
            if (ActionsAt(t).FirstOrDefault() is { } action) return new Hint(action, t, action == RuleIds.Gieo ? fields.SeedFor(t) : null);
        return null;
    }

    public Result Check() =>
        IsBusy ? Result.DANG_BAN
        : Peek() is { ActionId: RuleIds.LayHang } ? Result.CHON_MON
        : Peek() != null ? Result.OK
        : TilesInReach().Any(storage.IsFull) ? Result.KHO_DAY
        : TilesInReach().Any(animals.LacksFood) ? Result.THIEU_THUC_AN
        : TilesInReach().Any(storage.BagIsFull) ? Result.TUI_DAY
        : TilesInReach().Any(fields.LacksSeed) ? Result.HET_HAT
        : Result.KHONG_CO_GI;

    public Result CheckTake(string item) =>
        IsBusy ? Result.DANG_BAN
        : Peek() is { ActionId: RuleIds.LayHang } hint && storage.CanTakeOut(hint.Tile, item) ? Result.OK
        : Result.KHONG_CO_GI;

    /// <summary>Chỉ gọi khi <see cref="CheckTake"/> cho phép.</summary>
    public void Take(string item) => storage.TakeOut(Peek()!.Value.Tile, item);

    public void Start(Hint hint) => player.DangLam = new ViecDangLam(hint.ActionId, hint.Tile, BuocLam: 0);

    /// <summary>Làm tiếp việc đang dở thêm một bước.</summary>
    public void Step()
    {
        ViecDangLam job = player.DangLam!;
        job = job with { BuocLam = job.BuocLam + 1 };
        bool done = job.BuocLam >= data.CanBang.StepsFor(job.Viec);
        player.DangLam = done ? null : job;
        // Kiểm lại điều kiện, vì mọi thứ có thể đã đổi trong lúc làm.
        if (done && ActionsAt(job.O).Contains(job.Viec)) Finish(job.Viec, job.O);
    }

    /// <summary>Ô trước mặt trước, không có gì để làm mới tới ô đang đứng.</summary>
    private Tile[] TilesInReach() => [movement.FacedTile(), movement.StandingTile()];

    /// <summary>Mọi việc hợp lệ trên một ô, theo thứ tự của bảng phím E; việc đầu tiên là việc được chọn.</summary>
    private IEnumerable<string> ActionsAt(Tile t)
    {
        if (storage.CanPickUp(t)) yield return RuleIds.Nhat;
        if (storage.CanStore(t)) yield return RuleIds.CatKho;
        if (storage.CanTakeOut(t)) yield return RuleIds.LayHang;
        if (animals.CanFeed(t)) yield return RuleIds.ChoAn;
        if (map.BuildingAtDoor(t) is { } building && data.CongTrinh[building.Loai].ChoNgu) yield return RuleIds.Ngu;
        if (map.Contains(t) && map.ResourceAt(t) is { } resource) yield return resource.Viec;
        if (fields.CanSow(t)) yield return RuleIds.Gieo;
        if (fields.CanHarvest(t)) yield return RuleIds.Gat;
        if (fields.CanWater(t)) yield return RuleIds.Tuoi;
    }

    private void Finish(string action, Tile t)
    {
        switch (action)
        {
            case RuleIds.Nhat: storage.PickUp(t); break;
            case RuleIds.CatKho: storage.Store(t); break;
            case RuleIds.ChoAn: animals.Feed(t); break;
            case RuleIds.Gieo: fields.Sow(t); break;
            case RuleIds.Gat: fields.Harvest(t); break;
            case RuleIds.Tuoi: fields.Water(t); break;
            default: Gather(t); break; // Việc trên tài nguyên lấy tên từ JSON.
        }
        hauls.FitToWhatIsLeft();
        events.Add(new ActionDone(action, t));
    }

    /// <summary>Chặt cây, cắt cỏ: ô chỉ còn nền, hàng rơi tại chỗ.</summary>
    private void Gather(Tile t)
    {
        IReadOnlyDictionary<string, int> goods = map.ResourceAt(t)!.Ra;
        state.DaLayList.Add(t);
        map.Refresh();
        storage.Drop(goods, t);
    }
}
