using VeLang.Data;

namespace VeLang.Core;

/// <summary>Một loài trong chuồng đang đứng trước.</summary>
/// <param name="Brood">Ấp được thì ghi cách ấp, null nếu loài này không ấp.</param>
/// <param name="NestNights">Ổ đang ấp còn chừng này đêm, null khi ổ trống.</param>
/// <param name="NestLeft">Trong ổ còn chừng này con chưa nở.</param>
public sealed record CoopKind(string Species, int Count, int Young, int Capacity, ApTrung? Brood, int? NestNights, int NestLeft);

/// <summary>Chuồng đang đứng trước cửa.</summary>
/// <param name="WidenPrice">Giá nới chuồng, null nếu không nới được.</param>
public sealed record CoopNow(string BuildingId, IReadOnlyList<CoopKind> Kinds, int? WidenPrice, bool Widened);

/// <summary>Vật nuôi trong chuồng: cho ăn từ kho, sáng hôm sau có sản phẩm. Quên cho ăn thì chỉ không có gì, không hại.</summary>
internal sealed class AnimalSystem(GameData data, GameState game, TrangThaiVung state, VillageMap map, CalendarSystem calendar, StorageSystem storage, List<IGameEvent> events)
{
    /// <summary>Con đã ăn kiếm ăn quanh cửa chuồng, xa nhất chừng này ô.</summary>
    private const int WanderTiles = 2;

    /// <summary>Kiếm ăn ở một chỗ chừng này giây rồi sang chỗ khác.</summary>
    private const int WanderSeconds = 15;

    /// <summary>Mọi món mà vật nuôi cho.</summary>
    public IReadOnlySet<string> Products { get; } = data.VatNuoi.Values.SelectMany(a => a.Ra.Keys).ToHashSet();

    /// <summary>Cửa mọi chuồng của làng đã xong.</summary>
    public IEnumerable<Tile> CoopDoors() => state.OfVillage
        .Where(c => data.CongTrinh[c.Loai] is { Nuoi: not null } def && def.IsFinished(c.DemDaQua))
        .Select(c => data.CongTrinh[c.Loai].DoorAt(c.O));

    /// <param name="owner">Chuồng riêng của người chơi máy này. Null là chuồng của làng.</param>
    public bool HasRoomFor(string animal, string? owner = null) => CoopFor(animal, owner) != null;

    /// <summary>Thêm một con vào chuồng đầu tiên còn chỗ. Chỉ gọi khi <see cref="HasRoomFor"/>.</summary>
    public void Add(string animal, string? owner = null)
    {
        TrangThaiCongTrinh coop = CoopFor(animal, owner)!;
        state.VatNuoiList.Add(new TrangThaiVatNuoi(game.IdKe++, animal, coop.Id, daAn: false));
        events.Add(new AnimalArrived(animal, coop.Id));
    }

    public int AgeOf(TrangThaiVatNuoi animal) => animal.Tuoi ?? data.VatNuoi[animal.Loai].TuoiGiong;

    /// <summary>Con non chưa phải cho ăn, chưa đẻ trứng, chưa cày.</summary>
    public bool IsYoung(TrangThaiVatNuoi animal) => AgeOf(animal) < data.VatNuoi[animal.Loai].NgayNon;

    // ---- Cửa chuồng: ổ trứng và nới chuồng ----

    /// <summary>Chuồng của làng ở ô này có việc để mở bảng.</summary>
    public bool HasMenu(Tile t) => CoopAtDoor(t) is { } coop && data.CongTrinh[coop.Loai] is var def
        && (def.NoiChuong != null && coop.Noi != true || def.Nuoi!.Keys.Any(a => data.VatNuoi[a].Ap != null));

    private TrangThaiCongTrinh? CoopAtDoor(Tile t) =>
        map.BuildingAtDoor(t) is { Chu: null } c && data.CongTrinh[c.Loai] is { Nuoi: not null } def && def.IsFinished(c.DemDaQua) ? c : null;

    public CoopNow? CoopHere(Tile t)
    {
        if (CoopAtDoor(t) is not { } coop) return null;
        CongTrinh def = data.CongTrinh[coop.Loai];
        return new CoopNow(coop.Loai,
            [.. def.Nuoi!.Keys.Select(species =>
            {
                TrangThaiVatNuoi[] here = [.. In(coop, species)];
                TrangThaiAp? nest = NestOf(coop, species);
                return new CoopKind(species, here.Length, here.Count(IsYoung), def.CapacityOf(species, coop.Noi == true), data.VatNuoi[species].Ap, nest?.Dem, nest?.So ?? 0);
            })],
            coop.Noi == true ? null : def.NoiChuong?.Gia, coop.Noi == true);
    }

    public Result CheckBrood(Tile t, string species, VillageStock stock) =>
        CoopAtDoor(t) is not { } coop || data.VatNuoi.GetValueOrDefault(species)?.Ap is not { } nest || data.CongTrinh[coop.Loai].Nuoi!.ContainsKey(species) != true ? Result.KHONG_CO_GI
        : NestOf(coop, species) != null || !In(coop, species).Any(a => !IsYoung(a) && a.DaBan != true) ? Result.KHONG_CO_GI
        : !HasRoomIn(coop, species) ? Result.HET_CHO_NUOI
        : stock.Spare(nest.Mon) < nest.So ? Result.THIEU_NGUYEN_LIEU
        : Result.OK;

    /// <summary>Chỉ gọi khi <see cref="CheckBrood"/> cho phép.</summary>
    public void Brood(Tile t, string species, VillageStock stock)
    {
        TrangThaiCongTrinh coop = CoopAtDoor(t)!;
        ApTrung nest = data.VatNuoi[species].Ap!;
        stock.Take(new Dictionary<string, int> { [nest.Mon] = nest.So });
        state.ApList.Add(new TrangThaiAp(coop.Id, species, nest.Dem, nest.Con));
        events.Add(new NestFilled(species, coop.Id));
    }

    public Result CheckWiden(Tile t) =>
        CoopAtDoor(t) is not { } coop || coop.Noi == true || data.CongTrinh[coop.Loai].NoiChuong is not { } wider ? Result.KHONG_CO_GI
        : game.Xu < wider.Gia ? Result.THIEU_XU
        : Result.OK;

    /// <summary>Chỉ gọi khi <see cref="CheckWiden"/> cho phép.</summary>
    public void Widen(Tile t)
    {
        TrangThaiCongTrinh coop = CoopAtDoor(t)!;
        game.Xu -= data.CongTrinh[coop.Loai].NoiChuong!.Gia;
        coop.Noi = true;
        events.Add(new MoneyChanged(game.Xu));
        events.Add(new CoopWidened(coop.Id));
    }

    private IEnumerable<TrangThaiVatNuoi> In(TrangThaiCongTrinh coop, string species) => state.VatNuoiList.Where(a => a.Chuong == coop.Id && a.Loai == species);

    private TrangThaiAp? NestOf(TrangThaiCongTrinh coop, string species) => state.ApList.Find(n => n.Chuong == coop.Id && n.Loai == species);

    private bool HasRoomIn(TrangThaiCongTrinh coop, string species) => RoomIn(coop, species) > 0;

    private int RoomIn(TrangThaiCongTrinh coop, string species) => data.CongTrinh[coop.Loai].CapacityOf(species, coop.Noi == true) - In(coop, species).Count();

    /// <summary>Ô cửa chuồng, có con chưa ăn và kho còn đủ cho ít nhất một con.</summary>
    public bool CanFeed(Tile t) => HungryAt(t).Any(a => Food(a) != null);

    /// <summary>Có con chưa ăn nhưng kho không đủ thức ăn cho con nào.</summary>
    public bool LacksFood(Tile t) => HungryAt(t).Any() && !CanFeed(t);

    /// <summary>Mọi con chưa ăn ăn một lượt, tới khi kho hết thức ăn.</summary>
    public void Feed(Tile t)
    {
        // Một phần ăn đủ cho an_chung con cùng loài.
        Dictionary<string, int> shared = [];
        foreach (TrangThaiVatNuoi animal in HungryAt(t))
        {
            if (shared.GetValueOrDefault(animal.Loai) == 0)
            {
                if (Food(animal) is not { } food) continue;
                storage.Take(food);
                shared[animal.Loai] = data.VatNuoi[animal.Loai].AnChung;
            }
            shared[animal.Loai]--;
            animal.DaAn = true;
            events.Add(new AnimalFed(animal.Id));
        }
    }

    /// <summary>
    /// Ô con vật đang đứng, null khi ở trong chuồng. Chưa ăn thì xếp hàng trước chuồng chờ. Ăn rồi thì kiếm ăn quanh sân, mưa hoặc
    /// xẩm tối thì vào chuồng. Đã được lùa ra ruộng thì ban ngày ở luôn ngoài đó. Chỗ đứng suy từ ngày và giờ nên không phải lưu.
    /// </summary>
    public Tile? PlaceOf(TrangThaiVatNuoi animal)
    {
        TrangThaiCongTrinh coop = state.CongTrinhList.Find(c => c.Id == animal.Chuong)!;
        CongTrinh def = data.CongTrinh[coop.Loai];
        if (!animal.DaAn && !IsYoung(animal))
        {
            int index = state.VatNuoiList.Where(a => a.Chuong == coop.Id).ToList().IndexOf(animal);
            return new Tile(coop.O.X + index * def.KichThuoc.Cols / def.Nuoi!.Keys.Sum(a => def.CapacityOf(a, coop.Noi == true)), coop.O.Y + def.KichThuoc.Rows);
        }
        if (calendar.IsRaining || data.CanBang.TimeAt(game.BuocTrongNgay) >= data.CanBang.GioLenDen) return null;
        Tile[] pasture = [.. state.RuongList.Where(c => coop.Chu == null && data.Cay[c.Cay].Cham is { } cares && cares.Any(care => care.CanVat == animal.Loai && c.HasHad(care.Viec) && c.Lon <= care.DenDem)).Select(c => c.O)];
        // Chỉ đi về phía trước chuồng, để không con nào khuất sau mái.
        Tile door = def.DoorAt(coop.O);
        Tile[] yard = pasture.Length > 0 ? pasture : def.ThaTrenNen ? [.. def.FootprintAt(coop.O)] : [.. new TileSize(2 * WanderTiles + 1, WanderTiles + 1).TilesFrom(new Tile(door.X - WanderTiles, door.Y))
            .Where(t => t != door && map.IsWalkable(t) && !map.GroundAt(t).Gieo && map.ResourceAt(t) == null && !state.DongList.Exists(d => d.O == t))];
        // Mỗi con đổi chỗ vào một lúc khác nhau.
        int turn = (game.BuocTrongNgay + animal.Id * 97) / (WanderSeconds * data.CanBang.BuocMoiGiay);
        return yard.Length == 0 ? null : yard[(int)(Dice.Roll(game.Ngay, animal.Id, turn) * yard.Length)];
    }

    /// <summary>Con vật ở ô này hôm nay chưa được vuốt ve.</summary>
    public TrangThaiVatNuoi? ToPet(Tile t) => state.VatNuoiList.Find(a => !a.DaVuotVe && PlaceOf(a) == t);

    /// <summary>Chỉ gọi khi <see cref="ToPet"/> có con nào đó.</summary>
    public void Pet(Tile t)
    {
        TrangThaiVatNuoi animal = ToPet(t)!;
        animal.DaVuotVe = true;
        events.Add(new AnimalPetted(animal.Id));
    }

    public Result CheckName(int id, string name) => state.VatNuoiList.Exists(a => a.Id == id) && IsName(name) ? Result.OK : Result.KHONG_CO_GI;

    /// <summary>Chỉ gọi khi <see cref="CheckName"/> cho phép.</summary>
    public void Name(int id, string name) => state.VatNuoiList.Find(a => a.Id == id)!.Ten = name;

    public static bool IsName(string name) => name.Length <= RuleIds.LongestName && !string.IsNullOrWhiteSpace(name) && name == name.Trim();

    /// <summary>
    /// Con đã bán đi theo lái buôn. Con đã ăn thì rơi sản phẩm ở ô cửa chuồng và lớn thêm một ngày. Sau đó mới đẻ và nở.
    /// </summary>
    public void Night()
    {
        foreach (TrangThaiVatNuoi gone in state.VatNuoiList.Where(a => a.DaBan == true).ToArray())
        {
            state.VatNuoiList.Remove(gone);
            events.Add(new AnimalLeft(gone.Id));
        }
        List<TrangThaiVatNuoi> fed = [];
        foreach (TrangThaiVatNuoi animal in state.VatNuoiList) animal.DaVuotVe = false;
        foreach (TrangThaiVatNuoi animal in state.VatNuoiList.Where(a => a.DaAn || IsYoung(a)))
        {
            VatNuoi def = data.VatNuoi[animal.Loai];
            if (animal.DaAn)
            {
                animal.DaAn = false;
                fed.Add(animal);
                TrangThaiCongTrinh coop = state.CongTrinhList.Find(c => c.Id == animal.Chuong)!;
                storage.Drop(def.Ra, data.CongTrinh[coop.Loai].DoorAt(coop.O));
            }
            if (def.TracksAge) animal.Tuoi = AgeOf(animal) + 1;
        }
        Breed(fed);
        Hatch();
    }

    /// <summary>Đủ mẹ, mẹ nào cũng được ăn đủ ngày thì đẻ. Chuồng hết chỗ thì chờ. Chỉ chuồng của làng.</summary>
    private void Breed(IReadOnlyList<TrangThaiVatNuoi> fed)
    {
        foreach (TrangThaiCongTrinh coop in state.CongTrinhList.Where(c => c.Chu == null && data.CongTrinh[c.Loai].Nuoi != null).ToArray())
            foreach (string species in data.CongTrinh[coop.Loai].Nuoi!.Keys)
            {
                if (data.VatNuoi[species].De is not { } litter) continue;
                TrangThaiVatNuoi[] mothers = [.. In(coop, species).Where(a => AgeOf(a) >= data.VatNuoi[species].TuoiGiong).OrderBy(a => a.Id).Take(litter.Me)];
                if (mothers.Length < litter.Me) continue;
                foreach (TrangThaiVatNuoi mother in mothers.Where(fed.Contains)) mother.Cho = Math.Min((mother.Cho ?? 0) + 1, litter.NgayAn);
                if (mothers.Any(m => (m.Cho ?? 0) < litter.NgayAn)) continue;
                int born = Math.Min(litter.Con, RoomIn(coop, species));
                if (born <= 0) continue;
                foreach (TrangThaiVatNuoi mother in mothers) mother.Cho = null;
                Born(coop, species, born);
            }
    }

    private void Hatch()
    {
        for (int i = 0; i < state.ApList.Count; i++)
        {
            TrangThaiAp nest = state.ApList[i];
            int nights = Math.Max(0, nest.Dem - 1), left = nest.So;
            if (nights == 0 && state.CongTrinhList.Find(c => c.Id == nest.Chuong) is { } coop && Math.Min(left, RoomIn(coop, nest.Loai)) is > 0 and var born)
            {
                Born(coop, nest.Loai, born);
                left -= born;
            }
            state.ApList[i] = nest with { Dem = nights, So = left };
        }
        state.ApList.RemoveAll(n => n.So <= 0);
    }

    private void Born(TrangThaiCongTrinh coop, string species, int count)
    {
        for (int i = 0; i < count; i++) state.VatNuoiList.Add(new TrangThaiVatNuoi(game.IdKe++, species, coop.Id, daAn: false, tuoi: 0));
        events.Add(new AnimalsBorn(species, coop.Id, count));
    }

    /// <summary>Chuồng đã xong và chưa đủ số con. Sức chứa tính riêng từng loài.</summary>
    private TrangThaiCongTrinh? CoopFor(string animal, string? owner = null) => state.CongTrinhList.Find(c => c.Chu == owner &&
        data.CongTrinh[c.Loai] is var def && def.IsFinished(c.DemDaQua)
        && state.VatNuoiList.Count(a => a.Chuong == c.Id && a.Loai == animal) < def.CapacityOf(animal, c.Noi == true));

    /// <summary>Con này sẽ ăn gì: thứ kho đang dư nhất, tính theo số bữa. Null nếu kho không có gì nó ăn được.</summary>
    private IReadOnlyDictionary<string, int>? Food(TrangThaiVatNuoi animal) =>
        data.VatNuoi[animal.Loai].Foods().Where(storage.Has).MaxBy(food => food.Min(f => storage.InStock(f.Key) / f.Value));

    private IEnumerable<TrangThaiVatNuoi> HungryAt(Tile t) =>
        map.BuildingAtDoor(t) is { Chu: null } coop ? state.VatNuoiList.Where(a => a.Chuong == coop.Id && !a.DaAn && a.DaBan != true && !IsYoung(a)) : [];
}
