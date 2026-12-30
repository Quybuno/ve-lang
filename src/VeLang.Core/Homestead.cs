using VeLang.Data;

namespace VeLang.Core;

/// <summary>
/// Cơ ngơi riêng của một người chơi máy: mảnh đất, đống hàng và túi tiền của họ, tách hẳn khỏi kho và ví của làng. Lớp này trả lời
/// họ còn cần món gì, dựng được gì, bán gì mua gì. Đi đứng và làm lụng là việc của <see cref="CompanionSystem"/>.
/// </summary>
/// <param name="home">Vùng có mảnh đất.</param>
internal sealed class Homestead(GameData data, GameState game, TrangThaiBanChoi me, ManhDat plot, CalendarSystem calendar, Region home, List<IGameEvent> events)
{
    /// <summary>Gom hàng trước cho chừng này công trình.</summary>
    private const int Ahead = 2;

    /// <summary>Để dành cho mỗi con vật nuôi chừng này bữa.</summary>
    private const int MealsKept = 3;

    /// <summary>Ra bến chỉ khi mua bán được ít nhất chừng này xu, cho bõ công đi.</summary>
    private const int WorthTheTrip = 80;

    public Region Home => home;
    public ManhDat Plot => plot;

    private IEnumerable<TrangThaiCongTrinh> Own => home.State.CongTrinhList.Where(c => c.Chu == me.Id);

    /// <summary>Các công trình kế tiếp trong dự định mà chưa đặt móng.</summary>
    private IEnumerable<DuKien> Next() => plot.Dung.Where(p => !Own.Any(c => c.Loai == p.Loai && c.O == p.O)).Take(Ahead);

    /// <summary>Công trình của mình còn đang dựng.</summary>
    public IEnumerable<TrangThaiCongTrinh> Unfinished() => Own.Where(c => !data.CongTrinh[c.Loai].IsFinished(c.DemDaQua));

    public int InStock(string item) => me.KhoRieng.GetValueOrDefault(item);

    // ---- Dựng nhà ----

    /// <summary>Công trình đã đủ hàng và đặt được ngay. Chưa có nhà thì lo cái nhà trước, có nhà rồi thì đủ hàng cho cái nào dựng cái ấy.</summary>
    public DuKien? ReadyToBuild() => Next().Take(me.Nha == null ? 1 : Ahead).FirstOrDefault(p => data.CongTrinh[p.Loai].ChiPhi.All(c => InStock(c.Key) >= c.Value) && home.Buildings.FitsFor(p.Loai, p.O));

    /// <summary>Chỉ gọi khi <see cref="ReadyToBuild"/> trả về đúng công trình này.</summary>
    public void Build(DuKien project)
    {
        CongTrinh def = data.CongTrinh[project.Loai];
        foreach ((string item, int amount) in def.ChiPhi) Take(item, amount);
        TrangThaiCongTrinh building = home.Buildings.PlaceFor(me.Id, project.Loai, project.O);
        if (def.Nguoi != null) me.Nha = building.Id;
        events.Add(new CompanionBuilt(me.Id, project.Loai));
    }

    // ---- Kho riêng ----

    /// <summary>Còn muốn kiếm thêm món này: để dựng nhà, cho vật nuôi ăn, hoặc để bán.</summary>
    public bool Wants(string item) => InStock(item) + OnTheWay(item) < Needed(item) + ToSell(item);

    /// <summary>Còn thiếu món này cho công trình đang nhắm, nên kiếm nó trước.</summary>
    public bool Lacks(string item) => Next().FirstOrDefault() is { } project && InStock(item) + OnTheWay(item) < data.CongTrinh[project.Loai].ChiPhi.GetValueOrDefault(item);

    /// <summary>Món đầu tiên mà công trình đang nhắm còn thiếu, và thiếu bao nhiêu.</summary>
    public SoHang? Shortfall() => Next().FirstOrDefault() is not { } project ? null : data.CongTrinh[project.Loai].ChiPhi
        .Where(c => data.Mon[c.Key].Loai != RuleIds.DoNhe && c.Value > InStock(c.Key)).Select(c => new SoHang(c.Key, c.Value - InStock(c.Key))).FirstOrDefault();

    /// <summary>Còn muốn câu thêm không, mọi loài tính chung một mức.</summary>
    public bool WantsFish() => data.Ca.Select(f => f.Mon).Distinct().ToArray() is var fish && fish.Sum(f => InStock(f) + OnTheWay(f)) < fish.Max(ToSell);

    public void Store(SoHang goods)
    {
        me.KhoRieng[goods.Mon] = InStock(goods.Mon) + goods.So;
        events.Add(new CompanionStored(me.Id, goods.Mon, goods.So, ForVillage: false));
    }

    private void Take(string item, int amount)
    {
        if ((me.KhoRieng[item] -= amount) == 0) me.KhoRieng.Remove(item);
    }

    private int OnTheWay(string item) => (me.Than.Tay is { } hand && hand.Mon == item ? hand.So : 0)
        + home.State.DongList.Where(d => d.Mon == item && plot.Khu.Contains(d.O)).Sum(d => d.So);

    private int Needed(string item) => Next().Sum(p => data.CongTrinh[p.Loai].ChiPhi.GetValueOrDefault(item)) + FeedToKeep(item);

    private int FeedToKeep(string item) => MealsKept * Animals().Sum(a => data.VatNuoi[a.Loai].Foods().First().GetValueOrDefault(item));

    private int ToSell(string item) => data.Thuyen.ThuMua.ContainsKey(item) ? data.BanChoi.DuTruRieng * Math.Max(1, calendar.DaysSinceBoat) : 0;

    // ---- Vật nuôi ----

    private IEnumerable<TrangThaiVatNuoi> Animals() => home.State.VatNuoiList.Where(a => Own.Any(c => c.Id == a.Chuong));

    /// <summary>Con chưa ăn ở chuồng có cửa tại ô này, mà mình có thứ nó ăn.</summary>
    private IEnumerable<TrangThaiVatNuoi> HungryAt(Tile door) => home.Map.BuildingAtDoor(door) is { } coop && coop.Chu == me.Id
        ? home.State.VatNuoiList.Where(a => a.Chuong == coop.Id && !a.DaAn && (a.Tuoi ?? data.VatNuoi[a.Loai].TuoiGiong) >= data.VatNuoi[a.Loai].NgayNon && MealFor(a) != null) : [];

    public IEnumerable<Tile> CoopsToFeed() => Own.Where(c => data.CongTrinh[c.Loai].Nuoi != null).Select(c => data.CongTrinh[c.Loai].DoorAt(c.O)).Where(door => HungryAt(door).Any());

    public void Feed(Tile door)
    {
        foreach (TrangThaiVatNuoi animal in HungryAt(door).ToArray())
        {
            if (MealFor(animal) is not { } meal) continue;
            foreach ((string item, int amount) in meal) Take(item, amount);
            animal.DaAn = true;
            events.Add(new AnimalFed(animal.Id));
        }
    }

    private IReadOnlyDictionary<string, int>? MealFor(TrangThaiVatNuoi animal) => data.VatNuoi[animal.Loai].Foods().FirstOrDefault(meal => meal.All(m => InStock(m.Key) >= m.Value));

    // ---- Mua bán ----

    /// <param name="Item">Món hàng hoặc con giống.</param>
    /// <param name="Amount">Mua thì dương, bán thì âm.</param>
    private readonly record struct Deal(string Item, int Amount, int Price);

    /// <summary>Thuyền đang ở bến và có việc đáng đi.</summary>
    public bool HasBusinessWithTheBoat() => calendar.BoatIsHere && Deals().Sum(d => Math.Abs(d.Amount) * d.Price) >= WorthTheTrip;

    /// <summary>Đứng ở bến: bán phần dư, rồi mua hạt, con giống và vật liệu còn thiếu bằng tiền của mình.</summary>
    public bool Trade(BagSystem bag)
    {
        Deal[] deals = [.. Deals()];
        if (deals.Length == 0) return false;
        foreach ((string item, int amount, _) in deals)
        {
            if (data.VatNuoi.ContainsKey(item)) home.Animals.Add(item, me.Id);
            else if (amount < 0) Take(item, -amount);
            else if (bag.Holds(item)) bag.Add(item, amount);
            else me.KhoRieng[item] = InStock(item) + amount;
        }
        int earned = -deals.Where(d => d.Amount < 0).Sum(d => d.Amount * d.Price), spent = deals.Where(d => d.Amount > 0).Sum(d => d.Amount * d.Price);
        me.Xu = (me.Xu ?? 0) + earned - spent;
        events.Add(new CompanionTraded(me.Id, earned, spent, ForVillage: false));
        return true;
    }

    private IEnumerable<Deal> Deals()
    {
        Thuyen boat = data.Thuyen;
        int purse = me.Xu ?? 0;
        foreach ((string item, int price) in boat.ThuMua)
        {
            int spare = InStock(item) - Needed(item);
            if (spare <= 0) continue;
            purse += spare * price;
            yield return new Deal(item, -spare, price);
        }

        // Hạt trước, vì không gieo thì chuyến sau chẳng có gì bán. Mỗi chuyến một thứ, năm nào cũng đổi.
        int fieldSize = plot.Ruong.KichThuoc.Cols * plot.Ruong.KichThuoc.Rows;
        Cay[] seeds = [.. data.Cay.Values.Where(c => !c.Ngap && calendar.IsSeedOnSale(c) && boat.Ban.ContainsKey(c.Hat))];
        int inBag = me.Than.TuiList.Where(s => data.CropFrom(s.Mon) is { Ngap: false } crop && calendar.IsInSeason(crop)).Sum(s => s.So);
        if (seeds.Length > 0 && seeds[(game.Ngay + plot.Kho.X + plot.Kho.Y) % seeds.Length].Hat is var seed && Affordable(boat.Ban[seed], fieldSize - inBag) is > 0 and var sown)
            yield return new Deal(seed, sown, boat.Ban[seed]);

        foreach ((string animal, int price) in boat.BanVatNuoi)
            if (home.Animals.HasRoomFor(animal, me.Id) && Affordable(price, 1) == 1) yield return new Deal(animal, 1, price);

        foreach (string item in Next().SelectMany(p => data.CongTrinh[p.Loai].ChiPhi.Keys).Distinct())
            // Thứ nhặt được ngoài đất thì tự đi nhặt, chỉ mua thứ không có ở đâu.
            if (boat.Ban.TryGetValue(item, out int price) && !data.TaiNguyen.Values.Any(r => r.Ra.ContainsKey(item) && home.Map.HasOriginal(r))
                && Affordable(price, Needed(item) - InStock(item)) is > 0 and var amount) yield return new Deal(item, amount, price);

        int Affordable(int price, int wanted)
        {
            int amount = Math.Clamp(wanted, 0, purse / price);
            purse -= amount * price;
            return amount;
        }
    }
}
