using VeLang.Data;

namespace VeLang.Core;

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

    /// <summary>Ô cửa chuồng, có con chưa ăn và kho còn đủ cho ít nhất một con.</summary>
    public bool CanFeed(Tile t) => HungryAt(t).Any(a => Food(a) != null);

    /// <summary>Có con chưa ăn nhưng kho không đủ thức ăn cho con nào.</summary>
    public bool LacksFood(Tile t) => HungryAt(t).Any() && !CanFeed(t);

    /// <summary>Mọi con chưa ăn ăn một lượt, tới khi kho hết thức ăn.</summary>
    public void Feed(Tile t)
    {
        foreach (TrangThaiVatNuoi animal in HungryAt(t))
        {
            if (Food(animal) is not { } food) continue;
            storage.Take(food);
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
        if (!animal.DaAn)
        {
            int index = state.VatNuoiList.Where(a => a.Chuong == coop.Id).ToList().IndexOf(animal);
            return new Tile(coop.O.X + index * def.KichThuoc.Cols / def.Nuoi!.Values.Sum(), coop.O.Y + def.KichThuoc.Rows);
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

    /// <summary>Con đã ăn thì rơi sản phẩm ở ô cửa chuồng.</summary>
    public void Night()
    {
        foreach (TrangThaiVatNuoi animal in state.VatNuoiList) animal.DaVuotVe = false;
        foreach (TrangThaiVatNuoi animal in state.VatNuoiList.Where(a => a.DaAn))
        {
            animal.DaAn = false;
            TrangThaiCongTrinh coop = state.CongTrinhList.Find(c => c.Id == animal.Chuong)!;
            storage.Drop(data.VatNuoi[animal.Loai].Ra, data.CongTrinh[coop.Loai].DoorAt(coop.O));
        }
    }

    /// <summary>Chuồng đã xong và chưa đủ số con. Sức chứa tính riêng từng loài.</summary>
    private TrangThaiCongTrinh? CoopFor(string animal, string? owner = null) => state.CongTrinhList.Find(c => c.Chu == owner &&
        data.CongTrinh[c.Loai] is var def && def.IsFinished(c.DemDaQua)
        && state.VatNuoiList.Count(a => a.Chuong == c.Id && a.Loai == animal) < def.Nuoi?.GetValueOrDefault(animal));

    /// <summary>Con này sẽ ăn gì: thứ kho đang dư nhất, tính theo số bữa. Null nếu kho không có gì nó ăn được.</summary>
    private IReadOnlyDictionary<string, int>? Food(TrangThaiVatNuoi animal) =>
        data.VatNuoi[animal.Loai].Foods().Where(storage.Has).MaxBy(food => food.Min(f => storage.InStock(f.Key) / f.Value));

    private IEnumerable<TrangThaiVatNuoi> HungryAt(Tile t) =>
        map.BuildingAtDoor(t) is { Chu: null } coop ? state.VatNuoiList.Where(a => a.Chuong == coop.Id && !a.DaAn) : [];
}
