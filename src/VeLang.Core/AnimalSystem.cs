using VeLang.Data;

namespace VeLang.Core;

/// <summary>Vật nuôi trong chuồng: cho ăn từ kho, sáng hôm sau có sản phẩm. Quên cho ăn thì chỉ không có gì, không hại.</summary>
internal sealed class AnimalSystem(GameData data, GameState game, TrangThaiVung state, VillageMap map, StorageSystem storage, List<IGameEvent> events)
{
    /// <summary>Mọi món mà vật nuôi cho.</summary>
    public IReadOnlySet<string> Products { get; } = data.VatNuoi.Values.SelectMany(a => a.Ra.Keys).ToHashSet();

    /// <summary>Cửa mọi chuồng đã xong.</summary>
    public IEnumerable<Tile> CoopDoors() => state.CongTrinhList
        .Where(c => data.CongTrinh[c.Loai] is { Nuoi: not null } def && def.IsFinished(c.DemDaQua))
        .Select(c => data.CongTrinh[c.Loai].DoorAt(c.O));

    public bool HasRoomFor(string animal) => CoopFor(animal) != null;

    /// <summary>Thêm một con vào chuồng đầu tiên còn chỗ. Chỉ gọi khi <see cref="HasRoomFor"/>.</summary>
    public void Add(string animal)
    {
        TrangThaiCongTrinh coop = CoopFor(animal)!;
        state.VatNuoiList.Add(new TrangThaiVatNuoi(game.IdKe++, animal, coop.Id, daAn: false));
        events.Add(new AnimalArrived(animal, coop.Id));
    }

    /// <summary>Ô cửa chuồng, có con chưa ăn và kho còn đủ cho ít nhất một con.</summary>
    public bool CanFeed(Tile t) => HungryAt(t).Any(a => storage.Has(Food(a)));

    /// <summary>Có con chưa ăn nhưng kho không đủ thức ăn cho con nào.</summary>
    public bool LacksFood(Tile t) => HungryAt(t).Any() && !CanFeed(t);

    /// <summary>Mọi con chưa ăn ăn một lượt, tới khi kho hết thức ăn.</summary>
    public void Feed(Tile t)
    {
        foreach (TrangThaiVatNuoi animal in HungryAt(t))
        {
            if (!storage.Has(Food(animal))) continue;
            storage.Take(Food(animal));
            animal.DaAn = true;
            events.Add(new AnimalFed(animal.Id));
        }
    }

    /// <summary>Con đã ăn thì rơi sản phẩm ở ô cửa chuồng.</summary>
    public void Night()
    {
        foreach (TrangThaiVatNuoi animal in state.VatNuoiList.Where(a => a.DaAn))
        {
            animal.DaAn = false;
            TrangThaiCongTrinh coop = state.CongTrinhList.Find(c => c.Id == animal.Chuong)!;
            storage.Drop(data.VatNuoi[animal.Loai].Ra, data.CongTrinh[coop.Loai].DoorAt(coop.O));
        }
    }

    /// <summary>Chuồng đã xong và chưa đủ số con. Sức chứa tính riêng từng loài.</summary>
    private TrangThaiCongTrinh? CoopFor(string animal) => state.CongTrinhList.Find(c =>
        data.CongTrinh[c.Loai] is var def && def.IsFinished(c.DemDaQua)
        && state.VatNuoiList.Count(a => a.Chuong == c.Id && a.Loai == animal) < def.Nuoi?.GetValueOrDefault(animal));

    private IReadOnlyDictionary<string, int> Food(TrangThaiVatNuoi animal) => data.VatNuoi[animal.Loai].An;

    private IEnumerable<TrangThaiVatNuoi> HungryAt(Tile t) =>
        map.BuildingAtDoor(t) is { } coop ? state.VatNuoiList.Where(a => a.Chuong == coop.Id && !a.DaAn) : [];
}
