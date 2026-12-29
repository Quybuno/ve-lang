using VeLang.Data;

namespace VeLang.Core;

/// <summary>
/// Nhà của người chơi: đang ở bậc nào, có những gian nào, đang dựng thêm gì, và đêm nay ngủ dậy đầy sức tới đâu.
/// Nhà là một công trình bình thường có <c>cho_ngu</c>; lên bậc là đổi loại của chính công trình ấy khi dựng xong.
/// </summary>
internal sealed class HomeSystem(GameData data, GameState game, IReadOnlyList<Region> regions, List<IGameEvent> events)
{
    private NhaMinh? Rules => data.CanBang.NhaMinh;

    private IReadOnlyList<string> Rooms => game.Nha?.Gian ?? [];

    /// <summary>Nhà đã dựng xong, null khi còn đang ngủ nhờ.</summary>
    public (Region Region, TrangThaiCongTrinh Home)? Find()
    {
        foreach (Region region in regions)
            foreach (TrangThaiCongTrinh c in region.State.CongTrinhList)
                if (data.CongTrinh[c.Loai] is { ChoNgu: true } def && def.IsFinished(c.DemDaQua)) return (region, c);
        return null;
    }

    private int TierOf(TrangThaiCongTrinh home) => Rules!.Bac.Select(b => b.CongTrinh).ToList().IndexOf(home.Loai);

    /// <summary>Vì sao chưa dựng thêm được bậc hay gian này.</summary>
    public Result Check(string id)
    {
        if (Rules is not { } rules) return Result.KHONG_CO_GI;
        int tier = rules.Bac.Select(b => b.CongTrinh).ToList().IndexOf(id);   // -1 nếu là gian
        GianNha? room = rules.Gian.FirstOrDefault(g => g.Id == id);
        if (tier < 0 && room == null) return Result.KHONG_CO_GI;
        if (Find() is not var (region, home)) return Result.CHUA_CO_LEU;
        if (game.Nha?.DangDung != null) return Result.DANG_DUNG_DO;
        if (room != null)
        {
            if (Rooms.Contains(id)) return Result.KHONG_CO_GI;
            if (TierOf(home) < 1) return Result.NHA_NHO;
            if (room.Sau != null && !Rooms.Contains(room.Sau)) return Result.CHUA_CO_GIAN;
        }
        else
        {
            if (tier != TierOf(home) + 1) return Result.KHONG_CO_GI;
            if (Rooms.Count < rules.Bac[tier].CanGian) return Result.CHUA_DU_GIAN;
        }
        return region.Stock.Has(CostOf(id)) ? Result.OK : Result.THIEU_VAT_LIEU;
    }

    private IReadOnlyDictionary<string, int> CostOf(string id) => Rules!.Gian.FirstOrDefault(g => g.Id == id)?.ChiPhi ?? data.CongTrinh[id].ChiPhi;

    private int NightsOf(string id) => Rules!.Gian.FirstOrDefault(g => g.Id == id)?.SoDem ?? data.CongTrinh[id].SoDem;

    /// <summary>Chỉ gọi khi <see cref="Check"/> trả về OK. Vật liệu trừ ngay, dựng xong sau số đêm ghi trong dữ liệu.</summary>
    public void Start(string id)
    {
        Find()!.Value.Region.Stock.Take(CostOf(id));
        game.Nha = new TrangThaiNha(Rooms, id, 0);
        events.Add(new HomeStarted(id));
    }

    public void Night()
    {
        if (Rules == null || game.Nha is not { DangDung: { } id } nha || Find() is not var (_, home)) return;
        if (nha.DemDaQua + 1 < NightsOf(id))
        {
            game.Nha = nha with { DemDaQua = nha.DemDaQua + 1 };
            return;
        }
        if (Rules.Gian.Any(g => g.Id == id)) game.Nha = new TrangThaiNha([.. nha.Gian, id]);
        else
        {
            (home.Loai, home.DemDaQua) = (id, data.CongTrinh[id].SoDem);
            game.Nha = new TrangThaiNha(nha.Gian);
            events.Add(new BuildingChanged(home.Id, data.CongTrinh[id].Hinh[^1]));
        }
        events.Add(new HomeExtended(id));
        foreach (Region region in regions) region.Map.Refresh();   // gian mới xong thì vách ngăn mở
    }

    /// <summary>Đêm nay ngủ dậy đầy tới phần mấy của sức. Gọi trước khi nhà cao thêm qua đêm.</summary>
    public double SleepShare(bool rained)
    {
        if (Rules is not { } rules) return 1;
        if (Find() is not var (_, home) || TierOf(home) is not (>= 0 and var tier)) return rules.NguNho;
        BacNha bac = rules.Bac[tier];
        double share = rained && bac.NguMua is { } wet ? wet : bac.Ngu;
        return tier == 0 ? share : Math.Min(1, share + BedBonus());
    }

    /// <summary>Giường tốt nhất đang kê trong nhà cho thêm chừng này.</summary>
    private double BedBonus() => regions.Where(r => r.Map.IsIndoors).SelectMany(r => r.State.CongTrinhList)
        .Select(c => data.CongTrinh[c.Loai].Giuong ?? 0).DefaultIfEmpty(0).Max();
}
