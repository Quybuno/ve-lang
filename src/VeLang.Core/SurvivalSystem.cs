using VeLang.Data;

namespace VeLang.Core;

/// <summary>Bụng và sức của người chơi lúc này. Màn hình chỉ vẽ thành hình, không ghi số.</summary>
/// <param name="Food">Bụng còn mấy phần, từ 0 tới 1.</param>
/// <param name="Strength">Sức còn mấy phần, từ 0 tới 1.</param>
/// <param name="Hungry">Đang đói nên đi chậm, làm chậm.</param>
/// <param name="Meal">Món đang cho lợi thế, null nếu không có.</param>
/// <param name="ByFire">Đang đứng gần bếp lửa.</param>
/// <param name="Cold">Mưa ướt hoặc trời rét, hồi sức chậm.</param>
public sealed record BodyNow(double Food, double Strength, bool Hungry, string? Meal, bool ByFire, bool Cold);

/// <summary>Một món nấu được ở bếp đang đứng trước mặt.</summary>
/// <param name="Missing">Nguyên liệu kho còn thiếu, rỗng nếu đủ.</param>
/// <param name="MissingFish">Còn thiếu mấy con cá, loài nào cũng được.</param>
public sealed record DishNow(MonAn Dish, IReadOnlyDictionary<string, int> Missing, int MissingFish)
{
    public bool IsReady => Missing.Count == 0 && MissingFish == 0;
}

/// <summary>
/// Đói, sức và bữa ăn, mục 2 của MILESTONE_6_PLAN.md. Đói và mệt chỉ làm chậm lại, không bao giờ làm mất gì. Người chơi máy và khách
/// sang chơi thì không có bụng nên mọi hàm ở đây như không.
/// </summary>
internal sealed class SurvivalSystem(GameData data, GameState game, TrangThaiNguoiChoi player, TrangThaiVung state, VillageMap map, MovementSystem movement, VillageStock stock, CalendarSystem calendar, List<IGameEvent> events)
{
    private readonly ChiSoSinhTon? _rules = data.CanBang.SinhTon;

    private bool IsOn => _rules != null && player.Bung != null;

    private bool IsHungry => IsOn && player.Bung < _rules!.Doi;

    /// <summary>Đi nhanh gấp mấy lần lúc bình thường.</summary>
    public double WalkFactor => IsOn ? (IsHungry ? _rules!.DoiDi : 1) * Boost(RuleIds.DiNhanh) : 1;

    /// <summary>Làm một việc lâu gấp mấy lần lúc bình thường.</summary>
    public double WorkFactor => IsHungry ? _rules!.DoiLam : 1;

    /// <summary>Còn đủ sức làm việc này.</summary>
    public bool CanDo(string action) => !IsOn || player.Suc >= CostOf(action);

    public void Spend(string action)
    {
        if (IsOn) player.Suc = Math.Max(0, player.Suc!.Value - CostOf(action));
    }

    public BodyNow? Now => !IsOn ? null
        : new BodyNow((double)player.Bung!.Value / _rules!.BungDay, player.Suc!.Value / _rules.SucDay, IsHungry, player.Bua?.Mon, IsByFire(), IsCold());

    /// <param name="resting">Đang đứng yên, không làm gì.</param>
    /// <param name="timePasses">Đồng hồ vừa chạy thêm một bước, chưa tới giờ dừng.</param>
    public void Step(bool resting, bool timePasses)
    {
        if (!IsOn) return;
        bool byFire = IsByFire();
        double perStep = _rules!.HoiMoiGio / (60.0 * data.CanBang.BuocMoiPhutGame) * (resting ? 1 : _rules.HoiKhiLam) * Boost(RuleIds.HoiSuc)
            * (byFire ? _rules.HoiBenBep : IsCold() ? _rules.HoiKem : 1) * (IsHungry ? _rules.HoiKem : 1);
        player.Suc = Math.Min(_rules.SucDay, player.Suc!.Value + perStep);

        if (!timePasses || game.BuocTrongNgay % data.CanBang.BuocMoiPhutGame != 0) return;
        if (player.Bua is { } meal) player.Bua = meal.Con > 1 ? meal with { Con = meal.Con - 1 } : null;
        GetHungrier(1);
    }

    /// <summary>Ngủ dậy thì khỏe. Đi ngủ lúc bụng đói thì sức chỉ hồi một phần, ngủ chỗ tạm cũng vậy. Đêm không lấy bớt sức đang có.</summary>
    /// <param name="share">Chỗ ngủ cho dậy đầy tới phần này của sức.</param>
    public void Night(double share)
    {
        if (!IsOn) return;
        player.Suc = Math.Max(player.Suc!.Value, _rules!.SucDay * share * (IsHungry ? _rules.NguDoi : 1));
        player.Bua = null;
        GetHungrier(_rules.QuaDem);
    }

    // ---- Ăn ----

    /// <summary>Ô này là chỗ đứng nấu của một bếp lửa.</summary>
    public bool IsHearth(Tile t) => IsOn && map.UsableAt(t) is { } building && data.CongTrinh[building.Loai].NauAn;

    public IReadOnlyList<DishNow> Dishes() => [.. data.MonAn.Values.Where(dish => !dish.PhaiHoc || player.DaHocList.Contains(dish.Id)).Select(dish => new DishNow(dish,
        dish.Vao.Where(g => stock.InStock(g.Key) < g.Value).ToDictionary(g => g.Key, g => g.Value - stock.InStock(g.Key)), Math.Max(0, dish.Ca - Fish().Sum(stock.InStock))))];

    public Result CheckCook(string id) =>
        Dishes().FirstOrDefault(d => d.Dish.Id == id) is not { } dish ? Result.KHONG_CO_GI
        : !dish.IsReady ? Result.THIEU_NGUYEN_LIEU
        : IsWasted(dish.Dish) ? Result.CHUA_DOI
        : Result.OK;

    /// <summary>Chỉ gọi khi <see cref="CheckCook"/> cho phép. Nấu xong ăn luôn.</summary>
    public void Cook(string id, Tile hearth)
    {
        MonAn dish = data.MonAn[id];
        Dictionary<string, int> used = dish.Vao.ToDictionary();
        // Loài nào trong kho nhiều nhất thì bỏ vào nồi trước.
        for (int left = dish.Ca; left > 0;)
        {
            string fish = Fish().MaxBy(f => stock.InStock(f) - used.GetValueOrDefault(f))!;
            int amount = Math.Min(left, stock.InStock(fish) - used.GetValueOrDefault(fish));
            used[fish] = used.GetValueOrDefault(fish) + amount;
            left -= amount;
        }
        stock.Take(used);
        Eat(id, dish, map.UsableAt(hearth) is { } stove ? data.CongTrinh[stove.Loai].NauNo : 1);
        events.Add(new ActionDone(RuleIds.NauAn, hearth));
    }

    /// <summary>Ăn một món ở quán, không lấy gì trong kho.</summary>
    public Result CheckEatOut(string dish) => IsOn && IsWasted(data.MonAn[dish]) ? Result.CHUA_DOI : Result.OK;

    /// <summary>Chỉ gọi khi <see cref="CheckEatOut"/> cho phép.</summary>
    public void EatOut(string dish)
    {
        if (IsOn) Eat(dish, data.MonAn[dish]);
    }

    /// <summary>Ăn ngay một miếng món đang ôm trên tay.</summary>
    public Result CheckEatHeld() => !IsOn || player.Tay is not { } hand || !_rules!.AnNgay.TryGetValue(hand.Mon, out BuaAn? bite) ? Result.KHONG_CO_GI
        : IsWasted(bite) ? Result.CHUA_DOI : Result.OK;

    /// <summary>Chỉ gọi khi <see cref="CheckEatHeld"/> cho phép.</summary>
    public void EatHeld()
    {
        SoHang hand = player.Tay!;
        player.Tay = hand.So > 1 ? hand with { So = hand.So - 1 } : null;
        Eat(hand.Mon, _rules!.AnNgay[hand.Mon]);
    }

    /// <summary>Người này đang mời người chơi một bát, vì thấy người chơi đói. Mỗi ngày một lần.</summary>
    public bool IsOffered(string villager) => IsHungry && data.DanLang[villager].MoiAn != null && player.NgayMoiAn != game.Ngay;

    /// <summary>Chỉ gọi khi <see cref="IsOffered"/>.</summary>
    public void Accept(string villager)
    {
        player.NgayMoiAn = game.Ngay;
        Eat(villager, data.DanLang[villager].MoiAn!);
    }

    private void Eat(string id, IMonNo food, double filling = 1)
    {
        player.Bung = Math.Min(_rules!.BungDay, player.Bung!.Value + (int)Math.Round(food.No * filling));
        player.Suc = Math.Min(_rules.SucDay, player.Suc!.Value + food.Suc);
        if (food is MonAn { LoiThe: { } gain }) player.Bua = new BuaNgon(id, gain.Phut);
        events.Add(new MealEaten(id));
    }

    /// <summary>Ăn lúc này thì phí quá nửa bữa, mà cũng chẳng cần sức hay lợi thế gì.</summary>
    private bool IsWasted(IMonNo food) => (food.No == 0 || player.Bung + food.No / 2 > _rules!.BungDay) && player.Suc + food.Suc / 2 >= _rules!.SucDay
        && !(food is MonAn { LoiThe: not null } dish && player.Bua?.Mon != dish.Id);

    // ---- Tính toán ----

    private void GetHungrier(int minutes)
    {
        bool wasHungry = IsHungry;
        player.Bung = Math.Max(0, player.Bung!.Value - minutes);
        if (IsHungry && !wasHungry) events.Add(new BecameHungry());
    }

    private double CostOf(string action) => _rules!.TonSuc.GetValueOrDefault(action) * Boost(RuleIds.BenSuc) * Skills.Factor(data, player, action);

    private double Boost(string kind) => player.Bua is { } meal && data.MonAn.GetValueOrDefault(meal.Mon)?.LoiThe is { } gain && gain.Loai == kind ? gain.HeSo : 1;

    private IEnumerable<string> Fish() => data.Mon.Keys.Where(data.IsFish);

    private bool IsCold() => !map.IsIndoors && !game.CongCuList.Any(tool => data.CongCu[tool].Am) && (calendar.IsRaining && !game.NhanVat.DoiNon || _rules!.MuaRet.Contains(calendar.Season));

    private bool IsByFire()
    {
        Tile here = movement.StandingTile();
        return state.CongTrinh.Any(c => data.CongTrinh[c.Loai] is { NauAn: true } def && def.IsFinished(c.DemDaQua)
            && def.FootprintAt(c.O).Any(t => Math.Max(Math.Abs(t.X - here.X), Math.Abs(t.Y - here.Y)) <= _rules!.TamBep));
    }
}
