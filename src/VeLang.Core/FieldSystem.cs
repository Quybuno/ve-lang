using VeLang.Data;

namespace VeLang.Core;

/// <summary>Ruộng: gieo, tưới, gặt và lớn qua đêm.</summary>
internal sealed class FieldSystem(GameData data, TrangThaiNguoiChoi player, TrangThaiVung state, VillageMap map, StorageSystem storage, BagSystem bag, CalendarSystem calendar)
{
    public bool CanSow(Tile t) => IsFree(t) && SeedFor(t) != null;

    /// <summary>Ô gieo được nhưng trong túi không có hạt nào hợp.</summary>
    public bool LacksSeed(Tile t) => IsFree(t) && SeedFor(t) == null;

    /// <summary>Có hạt hợp với ô này, nhưng chưa tới mùa của nó.</summary>
    public bool HasSeedForLater(Tile t) => LacksSeed(t) && player.TuiList.Exists(s => data.CropFrom(s.Mon) is { } crop && crop.Ngap == map.GroundAt(t).Ngap);

    /// <summary>Gieo hạt đang chọn; hạt đó không hợp ô này thì gieo hạt hợp đầu tiên trong túi.</summary>
    public void Sow(Tile t)
    {
        string seed = SeedFor(t)!;
        bag.Take(seed, 1);
        state.RuongList.Add(new TrangThaiRuong(t, data.CropFrom(seed)!.Id, lon: 0, daTuoi: false));
    }

    public bool CanHarvest(Tile t) => CropAt(t) is { } crop && IsRipe(crop);

    /// <summary>Hàng rơi tại chỗ. Ô trống lại, trừ cây cắt xong mọc lại mà còn đúng mùa.</summary>
    public void Harvest(Tile t)
    {
        TrangThaiRuong crop = CropAt(t)!;
        Cay def = data.Cay[crop.Cay];
        if (def.MocLaiSau is { } nights && calendar.IsInSeason(def)) (crop.Lon, crop.DaTuoi) = (def.SoDemChin - nights, false);
        else state.RuongList.Remove(crop);
        storage.Drop(def.Ra, t);
    }

    /// <summary>Sáng đầu mùa: cây còn non mà trái mùa thì nhổ, trả lại hạt. Cây đã chín nằm yên chờ gặt.</summary>
    public void ChangeSeason()
    {
        foreach (TrangThaiRuong crop in state.RuongList.Where(c => !IsRipe(c) && !calendar.IsInSeason(data.Cay[c.Cay])).ToArray())
        {
            state.RuongList.Remove(crop);
            storage.Receive(new Dictionary<string, int> { [data.Cay[crop.Cay].Hat] = 1 }, crop.O);
        }
    }

    public bool IsGrowing(Tile t) => CropAt(t) is { } crop && !IsRipe(crop);

    public bool CanWater(Tile t) => CropAt(t) is { DaTuoi: false } crop && !IsRipe(crop) && !IsWetAnyway(t);

    /// <summary>Gần giếng thì các ô bên cạnh cũng ướt theo, trải ngang trước mặt người tưới.</summary>
    public void Water(Tile t)
    {
        WaterOnly(t);
        (int dx, int dy) = player.Huong is Huong.Len or Huong.Xuong ? (1, 0) : (0, 1);
        for (int i = ExtraTilesAt(t); i > 0; i--)
            foreach (Tile side in (Tile[])[new(t.X - i * dx, t.Y - i * dy), new(t.X + i * dx, t.Y + i * dy)])
                if (CanWater(side)) CropAt(side)!.DaTuoi = true;
    }

    /// <summary>Tưới đúng một ô, có giếng gần đó cũng vậy.</summary>
    public void WaterOnly(Tile t) => CropAt(t)!.DaTuoi = true;

    /// <summary>Cây đủ nước lớn thêm một đêm. Cây thiếu nước đứng yên, không chết. Gọi trước khi sang ngày.</summary>
    public void Night()
    {
        foreach (TrangThaiRuong crop in state.RuongList)
        {
            if ((crop.DaTuoi || IsWetAnyway(crop.O)) && !IsRipe(crop)) crop.Lon++;
            crop.DaTuoi = false;
        }
    }

    /// <summary>Ô ruộng trống và không có đống hàng nào nằm trên.</summary>
    private bool IsFree(Tile t) => map.Contains(t) && map.GroundAt(t).Gieo && CropAt(t) == null && !state.DongList.Exists(d => d.O == t);

    /// <summary>Hạt sẽ gieo xuống ô này, null nếu không có hạt nào hợp.</summary>
    public string? SeedFor(Tile t) => bag.Pick(item => data.CropFrom(item) is { } crop && crop.Ngap == map.GroundAt(t).Ngap && calendar.IsInSeason(crop));

    /// <summary>Hôm nay mưa, hoặc ruộng ngập sẵn: khỏi tưới.</summary>
    private bool IsWetAnyway(Tile t) => calendar.IsRaining || map.GroundAt(t).Ngap;

    /// <summary>Tưới ô này thì mỗi bên được thêm mấy ô, nhờ giếng rộng nước nhất có ô này trong tầm.</summary>
    private int ExtraTilesAt(Tile t) => state.CongTrinhList
        .Where(c => data.CongTrinh[c.Loai] is { Nuoc: { } water } def && def.IsFinished(c.DemDaQua) && def.Reaches(c.O, t, water.Tam))
        .Select(c => data.CongTrinh[c.Loai].Nuoc!.ThemO).DefaultIfEmpty(0).Max();

    private TrangThaiRuong? CropAt(Tile t) => state.RuongList.Find(c => c.O == t);

    private bool IsRipe(TrangThaiRuong crop) => crop.Lon >= data.Cay[crop.Cay].SoDemChin;
}
