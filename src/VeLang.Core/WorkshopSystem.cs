using VeLang.Data;

namespace VeLang.Core;

/// <summary>
/// Xưởng: mỗi ngày làm một lần, nguyên liệu trừ thẳng trong kho của làng, sáng hôm sau hàng nằm ở cửa chờ gánh về. Người chơi tự
/// làm bằng phím E, có người trông thì người đó làm thay.
/// </summary>
internal sealed class WorkshopSystem(GameData data, TrangThaiVung state, VillageMap map, StorageSystem storage, VillageStock stock, CalendarSystem calendar, List<IGameEvent> events)
{
    /// <summary>Ô cửa một xưởng hôm nay chưa làm, và làng đủ nguyên liệu cho ít nhất một mẻ.</summary>
    public bool CanStart(Tile t) => Product(t) != null;

    /// <summary>Món chính sẽ ra nếu bắt đầu làm ở ô cửa này; null nếu chưa làm được.</summary>
    public string? Product(Tile t) => IdleAt(t) is { } shop ? Choose(shop, byVillager: false)?.Recipe.Ra.Keys.First() : null;

    /// <summary>Xưởng đang rảnh mà làng thiếu nguyên liệu.</summary>
    public bool LacksGoods(Tile t) => IdleAt(t) != null && !CanStart(t);

    public void Start(Tile t) => Run(IdleAt(t)!, byVillager: false);

    /// <summary>Cửa xưởng mà người này trông và đang làm được. Người trông thì chừa lại phần để dành.</summary>
    public Tile? WaitingFor(string villager) =>
        ShopOf(villager) is { Me: null } shop && Choose(shop, byVillager: true) != null ? DoorOf(shop) : null;

    /// <summary>Chỉ gọi khi <see cref="WaitingFor"/> có chỗ.</summary>
    public void StartFor(string villager) => Run(ShopOf(villager)!, byVillager: true);

    /// <summary>Cửa xưởng người này trông, null nếu chưa dựng xong.</summary>
    public Tile? DoorFor(string villager) => ShopOf(villager) is { } shop ? DoorOf(shop) : null;

    /// <summary>Mẻ hôm qua ra lò, và ao có thứ của mùa này.</summary>
    public void Night()
    {
        foreach (TrangThaiCongTrinh c in state.CongTrinhList)
        {
            CongTrinh def = data.CongTrinh[c.Loai];
            if (c.Me is { } goods)
            {
                c.Me = null;
                storage.Drop(goods, DoorOf(c));
            }
            if (def.IsFinished(c.DemDaQua) && def.MoiSang?.GetValueOrDefault(calendar.Season) is { } gifts) storage.Drop(gifts, DoorOf(c));
        }
    }

    private void Run(TrangThaiCongTrinh shop, bool byVillager)
    {
        (CongThuc recipe, int batches) = Choose(shop, byVillager)!.Value;
        stock.Take(recipe.Vao.ToDictionary(g => g.Key, g => g.Value * batches));
        shop.Me = new OrderedDictionary<string, int>(recipe.Ra.Select(g => KeyValuePair.Create(g.Key, g.Value * batches)));
        events.Add(new WorkshopStarted(shop.Id, recipe.Ra.Keys.First(), batches));
    }

    /// <summary>Trong các món đủ nguyên liệu, làm món mà làng đang có ít hơn.</summary>
    private (CongThuc Recipe, int Batches)? Choose(TrangThaiCongTrinh shop, bool byVillager)
    {
        CheBien work = data.CongTrinh[shop.Loai].CheBien!;
        return work.CongThuc.Where(r => !byVillager || !(stock.InStock(r.Ra.Keys.First()) >= work.DuLaNghi)).Select(r => (Recipe: r, Batches: Math.Min(work.SoMe, r.Vao.Min(g => Available(g.Key) / g.Value))))
            .Where(c => c.Batches > 0).OrderBy(c => stock.InStock(c.Recipe.Ra.Keys.First())).Select(c => ((CongThuc, int)?)c).FirstOrDefault();

        int Available(string item) => !byVillager ? stock.InStock(item)
            : Math.Max(0, stock.InStock(item) - Math.Max(stock.KeepOf(item), work.DeLai?.GetValueOrDefault(item) ?? 0));
    }

    private TrangThaiCongTrinh? IdleAt(Tile t) => map.BuildingAtDoor(t) is { Me: null } shop && data.CongTrinh[shop.Loai].CheBien != null ? shop : null;

    private TrangThaiCongTrinh? ShopOf(string villager) => data.DanLang[villager].TrongXuong is { } kind
        ? state.CongTrinhList.Find(c => c.Loai == kind && data.CongTrinh[kind].IsFinished(c.DemDaQua)) : null;

    private Tile DoorOf(TrangThaiCongTrinh c) => data.CongTrinh[c.Loai].DoorAt(c.O);
}
