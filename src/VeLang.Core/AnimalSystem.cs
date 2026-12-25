using VeLang.Data;

namespace VeLang.Core;

/// <summary>Vật nuôi trong chuồng: cho ăn từ kho, sáng hôm sau có sản phẩm. Quên cho ăn thì chỉ không có gì, không hại.</summary>
internal sealed class AnimalSystem(GameData data, TrangThaiVung state, VillageMap map, StorageSystem storage)
{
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

    private IReadOnlyDictionary<string, int> Food(TrangThaiVatNuoi animal) => data.VatNuoi[animal.Loai].An;

    private IEnumerable<TrangThaiVatNuoi> HungryAt(Tile t) =>
        map.BuildingAtDoor(t) is { } coop ? state.VatNuoiList.Where(a => a.Chuong == coop.Id && !a.DaAn) : [];
}
