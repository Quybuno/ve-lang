using VeLang.Data;

namespace VeLang.Core;

/// <summary>Mua bán ở bến đò trong ngày thuyền ghé. Hàng bán trừ thẳng từ kho của cả làng, đồ nhẹ mua về vào túi, vật liệu vào kho, con giống vào chuồng còn chỗ.</summary>
/// <param name="regions">Danh sách các vùng đang chạy, có thể chưa đủ lúc tạo ra đối tượng này.</param>
internal sealed class TradeSystem(
    GameData data, GameState game, TrangThaiVung here, CalendarSystem calendar, VillageStock stock, BagSystem bag, IReadOnlyList<Region> regions, List<IGameEvent> events)
{
    /// <summary>Ô này là bến và hôm nay có thuyền.</summary>
    public bool IsPier(Tile t) => data.BanDo[here.BanDo].BenDo == t;

    public bool CanTrade(Tile t) => IsPier(t) && calendar.BoatIsHere;

    /// <summary>Chỉ gọi khi người chơi đang ở bến có thuyền.</summary>
    public Result Check(ICommand command) => command switch
    {
        SellGoods c => c.Amount > 0 && data.Thuyen.ThuMua.ContainsKey(c.ItemId) && stock.Spare(c.ItemId) >= c.Amount ? Result.OK : Result.KHONG_CO_GI,
        BuyItem c => c.Amount <= 0 || !data.Thuyen.Ban.TryGetValue(c.ItemId, out int price) || data.CropFrom(c.ItemId) is { } crop && !calendar.IsSeedOnSale(crop) ? Result.KHONG_CO_GI
            : bag.Holds(c.ItemId) && bag.RoomFor(c.ItemId) < c.Amount ? Result.TUI_DAY
            : !bag.Holds(c.ItemId) && stock.RoomFor(c.ItemId) < c.Amount ? Result.HET_CHO_KHO
            : game.Xu < price * c.Amount ? Result.THIEU_XU
            : Result.OK,
        BuyAnimal c => !data.Thuyen.BanVatNuoi.TryGetValue(c.AnimalId, out int price) ? Result.KHONG_CO_GI
            : FindHome(c.AnimalId) == null ? Result.HET_CHO_NUOI
            : game.Xu < price ? Result.THIEU_XU
            : Result.OK,
        _ => throw new ArgumentException($"Không phải lệnh mua bán: {command}.", nameof(command)),
    };

    /// <summary>Chỉ gọi khi <see cref="Check"/> cho phép.</summary>
    public void Execute(ICommand command)
    {
        switch (command)
        {
            case SellGoods c:
                stock.Take(new Dictionary<string, int> { [c.ItemId] = c.Amount });
                Pay(data.Thuyen.ThuMua[c.ItemId] * c.Amount);
                break;
            case BuyItem c:
                Pay(-data.Thuyen.Ban[c.ItemId] * c.Amount);
                if (bag.Holds(c.ItemId)) bag.Add(c.ItemId, c.Amount);
                else stock.Add(c.ItemId, c.Amount);
                break;
            case BuyAnimal c:
                Pay(-data.Thuyen.BanVatNuoi[c.AnimalId]);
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
