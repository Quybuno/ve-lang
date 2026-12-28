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

    /// <summary>Gieo hạt đang chọn; hạt đó không hợp ô này thì gieo hạt hợp đầu tiên trong túi. Có trâu kéo cày thì được cả luống.</summary>
    public void Sow(Tile t)
    {
        string seed = SeedFor(t)!;
        Plant(t, seed);
        int extra = state.VatNuoiList.Where(a => a.DaAn).Select(a => data.VatNuoi[a.Loai].CayThem).DefaultIfEmpty(0).Max();
        foreach (Tile side in BesideInFront(t, extra))
            if (CanSow(side) && SeedFor(side) == seed) Plant(side, seed);
    }

    private void Plant(Tile t, string seed)
    {
        bag.Take(seed, 1);
        state.RuongList.Add(new TrangThaiRuong(t, data.CropFrom(seed)!.Id, lon: 0, daTuoi: false));
    }

    public bool CanHarvest(Tile t) => CropAt(t) is { } crop && IsRipe(crop);

    /// <summary>Hàng rơi tại chỗ. Ô trống lại, trừ cây cắt xong mọc lại mà còn đúng mùa.</summary>
    public void Harvest(Tile t)
    {
        TrangThaiRuong crop = CropAt(t)!;
        Cay def = data.Cay[crop.Cay];
        Dictionary<string, int> goods = YieldOf(def, crop);
        if (def.MocLaiSau is { } nights && calendar.IsInSeason(def)) (crop.Lon, crop.DaTuoi, crop.DaBon, crop.DaCham) = (def.SoDemChin - nights, false, false, null);
        else state.RuongList.Remove(crop);
        storage.Drop(goods, t);
    }

    /// <summary>Gặt ô này được gì: phần cây nào cũng có, cộng phần thêm của mỗi việc chăm đã làm.</summary>
    private static Dictionary<string, int> YieldOf(Cay def, TrangThaiRuong crop)
    {
        Dictionary<string, int> goods = new(def.Ra);
        foreach (ChamCay care in (def.Cham ?? []).Where(c => crop.HasHad(c.Viec)))
            foreach ((string item, int amount) in care.Them) goods[item] = goods.GetValueOrDefault(item) + amount;
        return goods;
    }

    /// <summary>Việc chăm làm được ở ô này lúc này, null nếu không có.</summary>
    public ChamCay? CareAt(Tile t) => CropAt(t) is { } crop ? CareFor(crop) : null;

    /// <summary>Những ô đang chờ lùa con vật ra.</summary>
    public IEnumerable<Tile> TilesToHerd() => state.RuongList.Where(c => CareFor(c) is { CanVat: not null }).Select(c => c.O);

    /// <summary>Những ô đã chín của các cây mà cả làng gặt đổi công.</summary>
    public IEnumerable<Tile> TilesToShare() => state.RuongList.Where(c => IsRipe(c) && data.Cay[c.Cay].DoiCong).Select(c => c.O);

    /// <summary>Làm một ô là xong cả đám cùng loại cây liền nhau, vì nước và đàn vịt đều đi khắp ruộng. Chỉ gọi khi <see cref="CareAt"/> có việc này.</summary>
    public void Tend(Tile t, string care)
    {
        string kind = CropAt(t)!.Cay;
        Queue<Tile> next = new([t]);
        while (next.TryDequeue(out Tile at))
        {
            if (CropAt(at) is not { } crop || crop.Cay != kind || CareFor(crop)?.Viec != care) continue;
            crop.DaCham = [.. crop.DaCham ?? [], care];
            foreach (Tile near in Paths.Neighbors(at)) next.Enqueue(near);
        }
    }

    private ChamCay? CareFor(TrangThaiRuong crop) => data.Cay[crop.Cay].Cham?.FirstOrDefault(c => c.FitsAt(crop.Lon) && !crop.HasHad(c.Viec) && (c.CanVat == null || VillageKeeps(c.CanVat)));

    private bool VillageKeeps(string animal) => state.VatNuoiList.Exists(a => a.Loai == animal && state.CongTrinhList.Find(c => c.Id == a.Chuong)!.Chu == null);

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
        foreach (Tile side in BesideInFront(t, ExtraTilesAt(t)))
            if (CanWater(side)) CropAt(side)!.DaTuoi = true;
    }

    /// <summary>Cây còn non, hôm nay chưa bón, và trong túi có phân.</summary>
    public bool CanFertilize(Tile t) => data.CanBang.PhanBon is { } dung && bag.Has(dung) && CropAt(t) is { DaBon: false } crop && !IsRipe(crop);

    /// <summary>Bón một lần thì cây lớn ngay bằng một đêm.</summary>
    public void Fertilize(Tile t)
    {
        bag.Take(data.CanBang.PhanBon!, 1);
        TrangThaiRuong crop = CropAt(t)!;
        crop.Lon++;
        crop.DaBon = true;
    }

    /// <summary>Các ô hai bên ô này, trải ngang trước mặt người chơi, mỗi bên chừng đó ô.</summary>
    private IEnumerable<Tile> BesideInFront(Tile t, int each)
    {
        (int dx, int dy) = player.Huong is Huong.Len or Huong.Xuong ? (1, 0) : (0, 1);
        for (int i = each; i > 0; i--)
        {
            yield return new Tile(t.X - i * dx, t.Y - i * dy);
            yield return new Tile(t.X + i * dx, t.Y + i * dy);
        }
    }

    /// <summary>Tưới đúng một ô, có giếng gần đó cũng vậy.</summary>
    public void WaterOnly(Tile t) => CropAt(t)!.DaTuoi = true;

    /// <summary>Cây đủ nước lớn thêm một đêm. Cây thiếu nước đứng yên, không chết. Gọi trước khi sang ngày.</summary>
    public void Night()
    {
        foreach (TrangThaiRuong crop in state.RuongList)
        {
            if ((crop.DaTuoi || IsWetAnyway(crop.O)) && !IsRipe(crop)) crop.Lon++;
            (crop.DaTuoi, crop.DaBon) = (false, false);
        }
    }

    /// <summary>Ô ruộng trống và không có đống hàng nào nằm trên.</summary>
    private bool IsFree(Tile t) => map.Contains(t) && map.GroundAt(t).Gieo && CropAt(t) == null && !state.DongList.Exists(d => d.O == t);

    /// <summary>Hạt sẽ gieo xuống ô này, null nếu không có hạt nào hợp.</summary>
    public string? SeedFor(Tile t) => bag.Pick(item => data.CropFrom(item) is { } crop && crop.Ngap == map.GroundAt(t).Ngap && calendar.IsInSeason(crop));

    /// <summary>Hôm nay mưa, ruộng ngập sẵn, hoặc có mương dẫn nước tới: khỏi tưới.</summary>
    private bool IsWetAnyway(Tile t) => calendar.IsRaining || map.GroundAt(t).Ngap || map.IsIrrigated(t);

    /// <summary>Tưới ô này thì mỗi bên được thêm mấy ô, nhờ giếng rộng nước nhất có ô này trong tầm.</summary>
    private int ExtraTilesAt(Tile t) => state.CongTrinhList
        .Where(c => data.CongTrinh[c.Loai] is { Nuoc: { } water } def && def.IsFinished(c.DemDaQua) && def.Reaches(c.O, t, water.Tam))
        .Select(c => data.CongTrinh[c.Loai].Nuoc!.ThemO).DefaultIfEmpty(0).Max();

    private TrangThaiRuong? CropAt(Tile t) => state.RuongList.Find(c => c.O == t);

    private bool IsRipe(TrangThaiRuong crop) => crop.Lon >= data.Cay[crop.Cay].SoDemChin;
}
