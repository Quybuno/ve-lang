using VeLang.Data;

namespace VeLang.Core;

/// <summary>Ruộng: gieo, tưới, gặt và lớn qua đêm.</summary>
internal sealed class FieldSystem(GameData data, TrangThaiVung state, VillageMap map, StorageSystem storage)
{
    /// <summary>Ô ruộng trống và không có đống hàng nào nằm trên.</summary>
    public bool CanSow(Tile t) =>
        map.Contains(t) && map.GroundAt(t).Gieo && CropAt(t) == null && !state.DongList.Exists(d => d.O == t);

    public void Sow(Tile t) => state.RuongList.Add(new TrangThaiRuong(t, data.CanBang.CayGieo, lon: 0, daTuoi: false));

    public bool CanHarvest(Tile t) => CropAt(t) is { } crop && IsRipe(crop);

    /// <summary>Ô trống lại, hàng rơi tại chỗ.</summary>
    public void Harvest(Tile t)
    {
        TrangThaiRuong crop = CropAt(t)!;
        state.RuongList.Remove(crop);
        storage.Drop(data.Cay[crop.Cay].Ra, t);
    }

    public bool CanWater(Tile t) => CropAt(t) is { DaTuoi: false } crop && !IsRipe(crop);

    public void Water(Tile t) => CropAt(t)!.DaTuoi = true;

    /// <summary>Cây đã tưới lớn thêm một đêm. Cây chưa tưới đứng yên, không chết.</summary>
    public void Night()
    {
        foreach (TrangThaiRuong crop in state.RuongList)
        {
            if (crop.DaTuoi && !IsRipe(crop)) crop.Lon++;
            crop.DaTuoi = false;
        }
    }

    private TrangThaiRuong? CropAt(Tile t) => state.RuongList.Find(c => c.O == t);

    private bool IsRipe(TrangThaiRuong crop) => crop.Lon >= data.Cay[crop.Cay].SoDemChin;
}
