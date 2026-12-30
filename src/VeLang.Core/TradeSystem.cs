using VeLang.Data;

namespace VeLang.Core;

/// <summary>Chỗ mua bán đang mở trước mặt.</summary>
/// <param name="ThuMua">Mua của làng món gì, một đơn vị trả mấy xu.</param>
/// <param name="Ban">Bán món gì, một đơn vị lấy mấy xu.</param>
/// <param name="BanVatNuoi">Bán con giống gì.</param>
/// <param name="Person">Giỏ hàng trước cửa của người này, null nếu là thuyền hay chợ.</param>
/// <param name="Con">Trong giỏ còn chừng này mỗi món, chỉ có với giỏ hàng.</param>
/// <param name="NextDay">Ngày thuyền ghé hoặc ngày chợ họp phiên kế tiếp, không tính hôm nay.</param>
/// <param name="IsMarket">Là chợ của làng, không phải thuyền.</param>
/// <param name="IsBusyDay">Hôm nay chợ họp phiên, bán được giá hơn.</param>
/// <param name="Place">Chỗ tính hạn mua, null nếu không có hạn như giỏ hàng.</param>
/// <param name="Han">Mỗi món còn mua đủ giá chừng này đơn vị hôm nay.</param>
/// <param name="Can">Người này đang cần đúng chừng này mỗi món, chỉ có với giỏ hàng.</param>
public sealed record Shop(
    IReadOnlyDictionary<string, int> ThuMua, IReadOnlyDictionary<string, int> Ban, IReadOnlyDictionary<string, int> BanVatNuoi, int? NextDay, bool IsMarket = false, bool IsBusyDay = false,
    string? Person = null, IReadOnlyDictionary<string, int>? Con = null,
    IReadOnlyDictionary<string, int>? Can = null, string? Place = null, IReadOnlyDictionary<string, int>? Han = null);

/// <summary>
/// Mua bán ở bến đò trong ngày thuyền ghé, và ở cửa chợ trong ngày phiên hoặc khi có người ngồi chợ. Hàng bán trừ thẳng từ kho của cả
/// làng, đồ nhẹ mua về vào túi, vật liệu vào kho, con giống vào chuồng còn chỗ.
/// </summary>
/// <param name="regions">Danh sách các vùng đang chạy, có thể chưa đủ lúc tạo ra đối tượng này.</param>
internal sealed class TradeSystem(
    GameData data, GameState game, TrangThaiVung here, VillageMap map, CalendarSystem calendar, VillageStock stock, BagSystem bag, IReadOnlyList<Region> regions, LivingVillageSystem living, List<IGameEvent> events)
{
    /// <summary>Ô này là bến.</summary>
    public bool IsPier(Tile t) => data.BanDo[here.BanDo].BenDo == t;

    public bool CanTrade(Tile t) => IsPier(t) ? calendar.BoatIsHere : MarketAt(t) is { } market && IsOpen(market);

    /// <summary>Hôm nay mua bán gì ở ô này. Chỉ gọi khi <see cref="CanTrade"/>.</summary>
    public Shop ShopAt(Tile t)
    {
        if (IsPier(t)) return Limited(new Shop(data.Thuyen.ThuMua, data.Thuyen.Ban, data.Thuyen.BanVatNuoi, calendar.NextBoatDay, Place: SaleBook.Boat));
        if (MarketAt(t) == null && living.BasketAt(here, t) is { } person) return BasketOf(person);
        PhienCho market = data.CongTrinh[MarketAt(t)!].PhienCho!;
        bool busy = calendar.IsMarketDay(market);
        return Limited(new Shop(
            new OrderedDictionary<string, int>(market.ThuMua.Concat(data.Thuyen.ThuMua).Select(g => KeyValuePair.Create(g.Key, busy ? (int)Math.Ceiling(g.Value * market.GiaHon) : g.Value))),
            market.Ban, new Dictionary<string, int>(), calendar.NextMarketDay(market), IsMarket: true, busy, Place: MarketAt(t)));
    }

    private Shop Limited(Shop shop) =>
        shop with { Han = shop.ThuMua.Keys.ToDictionary(item => item, item => game.FullPriceLeft(data.Thuyen, shop.Place!, item)) };

    private Shop BasketOf(string person)
    {
        GioHang basket = data.DanLang[person].GioHang!;
        string[] held = [.. basket.Ban.Keys.Where(item => living.InBasket(person, item) > 0)];
        return new Shop(
            new OrderedDictionary<string, int>(basket.Tra.Where(g => living.Lacking(person, g.Key) > 0)),
            new OrderedDictionary<string, int>(held.Select(item => KeyValuePair.Create(item, basket.Ban[item]))),
            new Dictionary<string, int>(), NextDay: null, Person: person, Con: held.ToDictionary(item => item, item => living.InBasket(person, item)),
            Can: basket.Tra.Keys.ToDictionary(item => item, item => living.Lacking(person, item)));
    }

    /// <summary>Làng có chợ, và hôm nay họp phiên.</summary>
    public bool IsMarketDay => regions.Where(r => r.State.LangId == here.LangId).SelectMany(r => r.State.OfVillage)
        .Any(c => data.CongTrinh[c.Loai] is { PhienCho: { } market } def && def.IsFinished(c.DemDaQua) && calendar.IsMarketDay(market));

    /// <summary>Id chợ có cửa ở ô này.</summary>
    private string? MarketAt(Tile t) => map.BuildingAtDoor(t) is { } building && data.CongTrinh[building.Loai].PhienCho != null ? building.Loai : null;

    private bool IsOpen(string market) => calendar.IsMarketDay(data.CongTrinh[market].PhienCho!)
        || game.VungList.Exists(v => v.LangId == here.LangId && v.DanLangList.Exists(p => data.DanLang[p.Loai].NgoiCho == market && !p.MoiVe));

    /// <param name="shop">Chỗ người chơi đang đứng.</param>
    public Result Check(ICommand command, Shop shop) => command switch
    {
        SellGoods c => c.Amount > 0 && shop.ThuMua.ContainsKey(c.ItemId) && stock.Spare(c.ItemId) >= c.Amount
            && (shop.Person == null || c.Amount == living.Lacking(shop.Person, c.ItemId)) ? Result.OK : Result.KHONG_CO_GI,
        BuyItem c => c.Amount <= 0 || !shop.Ban.TryGetValue(c.ItemId, out int price) || shop.Person != null && c.Amount > living.InBasket(shop.Person, c.ItemId) || data.CropFrom(c.ItemId) is { } crop && !calendar.IsSeedOnSale(crop) ? Result.KHONG_CO_GI
            : bag.Holds(c.ItemId) && bag.RoomFor(c.ItemId) < c.Amount ? Result.TUI_DAY
            : !bag.Holds(c.ItemId) && stock.RoomFor(c.ItemId) < c.Amount ? Result.HET_CHO_KHO
            : game.Xu < price * c.Amount ? Result.THIEU_XU
            : Result.OK,
        BuyAnimal c => !shop.BanVatNuoi.TryGetValue(c.AnimalId, out int price) ? Result.KHONG_CO_GI
            : FindHome(c.AnimalId) == null ? Result.HET_CHO_NUOI
            : game.Xu < price ? Result.THIEU_XU
            : Result.OK,
        _ => throw new ArgumentException($"Không phải lệnh mua bán: {command}.", nameof(command)),
    };

    /// <summary>Chỉ gọi khi <see cref="Check"/> cho phép.</summary>
    public void Execute(ICommand command, Shop shop)
    {
        switch (command)
        {
            case SellGoods c:
                stock.Take(new Dictionary<string, int> { [c.ItemId] = c.Amount });
                int earned = shop.Place is { } place ? game.SellAt(data.Thuyen, place, c.ItemId, shop.ThuMua[c.ItemId], c.Amount) : shop.ThuMua[c.ItemId] * c.Amount;
                Pay(earned);
                events.Add(new GoodsSold(c.ItemId, c.Amount, earned));
                if (shop.Person != null)
                {
                    living.Supplied(shop.Person);
                    events.Add(new BasketSold(shop.Person, c.ItemId, c.Amount));
                }
                break;
            case BuyItem c:
                Pay(-shop.Ban[c.ItemId] * c.Amount);
                if (bag.Holds(c.ItemId)) bag.Add(c.ItemId, c.Amount);
                else stock.Add(c.ItemId, c.Amount);
                if (shop.Person != null)
                {
                    living.TakeFromBasket(shop.Person, c.ItemId, c.Amount);
                    events.Add(new BasketBought(shop.Person, c.ItemId, c.Amount));
                }
                break;
            case BuyAnimal c:
                Pay(-shop.BanVatNuoi[c.AnimalId]);
                FindHome(c.AnimalId)!.Add(c.AnimalId);
                break;
        }
    }

    private void Pay(int amount)
    {
        game.Xu += amount;
        events.Add(new MoneyChanged(game.Xu));
    }

    /// <summary>Vùng đầu tiên của làng còn chuồng trống cho con này.</summary>
    private AnimalSystem? FindHome(string animal) =>
        regions.Where(r => r.State.LangId == here.LangId).Select(r => r.Animals).FirstOrDefault(a => a.HasRoomFor(animal));
}
