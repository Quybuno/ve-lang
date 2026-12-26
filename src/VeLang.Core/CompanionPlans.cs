using VeLang.Data;

namespace VeLang.Core;

/// <summary>
/// Việc lớn mà những người chơi máy cùng theo, đọc từ <c>du_dinh</c> của <c>ban_choi.json</c>: dựng gì trước gì sau, còn cần món
/// nào, đặt ở đâu. Suy thẳng từ nhà cửa đang có nên không lưu riêng, và người chơi tự dựng món nào thì họ bỏ qua món đó.
/// </summary>
internal sealed class CompanionPlans(GameData data, GameState game, LevelSystem levels, CalendarSystem calendar, IReadOnlyList<Region> regions)
{
    /// <summary>Gom hàng trước cho chừng này công trình.</summary>
    private const int Ahead = 2;

    /// <summary>Chừa chừng này ô trống quanh mỗi công trình, để làng thoáng và không ai bị vây.</summary>
    private const int Spacing = 1;

    /// <param name="ForCompanions">Nhà cho chính một nhóm người chơi máy ở.</param>
    public readonly record struct Project(CongTrinh Def, bool ForCompanions);

    // Lần tìm chỗ gần nhất không thấy, để không tìm lại khi làng chưa đổi gì.
    private readonly Dictionary<string, int> _noRoom = [];

    private string Village => game.NguoiChoi.LangId;
    private IEnumerable<Region> Regions => regions.Where(r => r.State.LangId == Village);

    /// <summary>
    /// Các công trình kế tiếp chưa có, theo thứ tự trong dữ liệu. Bỏ qua công trình làng chưa đủ cấp để dựng, và công trình cần món
    /// lúc này chưa kiếm được: để dành hàng cho nó thì kho đầy mà không ai dựng được gì.
    /// </summary>
    public IReadOnlyList<Project> Next()
    {
        HashSet<int> own = [.. game.BanChoiList.Where(b => b.Nha != null).Select(b => b.Nha!.Value)];
        List<string> village = [.. Regions.SelectMany(r => r.State.CongTrinhList).Where(c => !own.Contains(c.Id)).Select(c => c.Loai)];
        int ownLeft = own.Count, groupsLeft = game.BanChoiList.Where(b => b.Nha == null).Select(GroupOf).Distinct().Count();
        List<Project> next = [];
        foreach (string id in data.BanChoi.DuDinh)
        {
            if (next.Count == Ahead) break;
            bool forCompanions = id == RuleIds.NhaBan;
            if (forCompanions ? ownLeft-- > 0 || groupsLeft-- <= 0 : village.Remove(id)) continue;
            CongTrinh def = data.CongTrinh[forCompanions ? data.BanChoi.NhaBan : id];
            if (def.CapLang > levels.LevelOf(Village)) continue;
            if (def.ChiPhi.All(c => Stock.InStock(c.Key) >= c.Value || CanBeFound(c.Key))) next.Add(new Project(def, forCompanions));
        }
        return next;
    }

    /// <summary>
    /// Hôm nay kiếm thêm được món này: có ngoài đất, dưới nền hoang mà họ còn dọn, hoặc trên thuyền, và kho còn chỗ để. Kho đầy gỗ
    /// thì đá không vào được, lúc đó phải dựng món chỉ cần gỗ trước cho vơi kho, không thì cả làng đứng chờ mãi.
    /// </summary>
    private bool CanBeFound(string item) => Stock.RoomFor(item) > 0
        && (data.TaiNguyen.Values.Any(r => r.Ra.ContainsKey(item))
            || Regions.SelectMany(r => r.Map.Ruins).Any(r => !IsLastLayer(r) && r.Layer.Ra.ContainsKey(item))
            || calendar.BoatIsHere && data.Thuyen.Ban.ContainsKey(item));

    /// <summary>Lớp có món đồ cũ, để người chơi tự tìm thấy.</summary>
    public static bool IsLastLayer(Ruin ruin) => ruin.Lop == ruin.Def.Lop.Count - 1;

    /// <summary>Các công trình đủ hàng, mà dựng nó không lấy mất phần đang để dành cho công trình đứng trước.</summary>
    public IEnumerable<Project> Ready()
    {
        if (PlacedToday() >= data.BanChoi.DungMoiNgay) yield break;
        Dictionary<string, int> kept = [];
        foreach (Project project in Next())
        {
            Dictionary<string, int> before = new(kept);
            foreach ((string item, int amount) in project.Def.ChiPhi) kept[item] = kept.GetValueOrDefault(item) + amount;
            if (project.Def.ChiPhi.Keys.All(item => Stock.InStock(item) >= kept[item])) yield return project;
            else if (HasNoRoomFor(project.Def)) kept = before;
        }
    }

    private int PlacedToday() => Regions.SelectMany(r => r.State.CongTrinhList).Count(c => c.DemDaQua == 0 && !data.CongTrinh[c.Loai].IsFinished(0));

    /// <summary>Làng còn cần món này, tính cả phần nằm trên đất và trên tay mọi người.</summary>
    public bool Wants(string item) => Owned(item) < Needed(item) + ToSell(item);

    private int Owned(string item) => Stock.InStock(item) + game.BanChoiList.Sum(b => b.Than.Tay is { } hand && hand.Mon == item ? hand.So : 0)
        + Regions.SelectMany(r => r.State.DongList).Where(d => d.Mon == item).Sum(d => d.So);

    /// <summary>Còn muốn câu thêm không. Mọi loài tính chung một mức, để kho không đầy cá.</summary>
    public bool WantsFish() => data.Ca.Select(f => f.Mon).Distinct().ToArray() is var fish && fish.Any(data.Thuyen.ThuMua.ContainsKey) && fish.Sum(Owned) < fish.Max(ToSell);

    /// <summary>Phần trong kho không để dành cho việc gì, đem bán được.</summary>
    public int Surplus(string item) => Math.Max(0, Stock.InStock(item) - Math.Max(Needed(item), Stock.KeepOf(item)));

    /// <summary>
    /// Kho đã đầy mà vẫn thiếu hàng cho công trình này. Để dành tiếp cũng vô ích, nên nhường hàng cho công trình sau hoặc đem bán, kho
    /// vơi rồi gom lại.
    /// </summary>
    private bool HasNoRoomFor(CongTrinh def) => def.ChiPhi.Any(c => c.Value - Stock.InStock(c.Key) is > 0 and var missing && Stock.RoomFor(c.Key) < missing);

    private int Needed(string item) => Next().Where(p => !HasNoRoomFor(p.Def)).Sum(p => p.Def.ChiPhi.GetValueOrDefault(item));

    /// <summary>Phần kiếm thêm để bán, nhiều dần theo số ngày kể từ chuyến thuyền trước.</summary>
    private int ToSell(string item) => data.Thuyen.ThuMua.ContainsKey(item) && !calendar.BoatIsHere ? data.BanChoi.DuTru * calendar.DaysSinceBoat : 0;

    private VillageStock Stock => Regions.First().Stock;

    /// <summary>Một nhóm người chơi máy ở chung một nhà.</summary>
    public int GroupOf(TrangThaiBanChoi b) => data.BanChoi.Nguoi.First(n => n.Id == b.Id).Nhom;

    /// <summary>Chỗ hợp nhất để đặt: gần lối đi và kho, cách nhà khác một khoảng, tránh chỗ cây cỏ sẽ mọc lại. Null nếu làng hết chỗ.</summary>
    /// <param name="wish">Chỗ đã nhắm sẵn, đặt được thì lấy luôn.</param>
    public (Region Region, Tile Origin)? SiteFor(CongTrinh def, Tile? wish)
    {
        if (wish is { } place && Regions.FirstOrDefault(r => r.Buildings.CheckPlace(def.Id, place) == Result.OK) is { } there) return (there, place);
        int version = Regions.Sum(r => r.Map.Version);
        if (_noRoom.GetValueOrDefault(def.Id, -1) == version) return null;
        foreach (Region region in Regions.Where(r => data.BanDo[r.State.BanDo].DungNha))
        {
            VillageMap map = region.Map;
            TileSize size = new(map.Cols, map.Rows);
            Tile[] roads = [.. size.TilesFrom(new Tile(0, 0)).Where(t => map.GroundAt(t) is { Di: true, Xay: false, Gieo: false })];
            Tile[] fields = [.. size.TilesFrom(new Tile(0, 0)).Where(t => map.GroundAt(t) is { Gieo: true, Ngap: false })];
            HashSet<Tile> built = [.. region.State.CongTrinhList.SelectMany(c => data.CongTrinh[c.Loai].FootprintAt(c.O)), .. map.Ruins.SelectMany(r => r.Def.FootprintAt(r.O))];
            Tile center = region.Storage.FirstDoor() ?? data.BanDo[region.State.BanDo].DiemNghi;
            // Giếng phải gần ruộng, công trình khác thì gần lối đi.
            Tile[] near = def.Nuoc != null && fields.Length > 0 ? fields : roads.Length > 0 ? roads : [center];

            double Cost(Tile origin)
            {
                Tile access = def.AccessAt(origin);
                return 2 * near.Min(t => Distance(t, access)) + 0.5 * Distance(center, access)
                    + 6 * def.FootprintAt(origin).Count(t => map.Contains(t) && map.OriginalResourceAt(t) != null);
            }
            bool IsClear(Tile origin) => def.FootprintAt(origin).All(t => map.Contains(t) && def.FitsOn(map.GroundAt(t)) && map.ResourceAt(t) == null && !built.Contains(t));
            bool HasRoom(Tile origin) => def.TrenDuong || !new TileSize(def.KichThuoc.Cols + 2 * Spacing, def.KichThuoc.Rows + 2 * Spacing)
                .TilesFrom(new Tile(origin.X - Spacing, origin.Y - Spacing)).Any(built.Contains);
            built.UnionWith(data.BanChoi.Nhom.SelectMany(n => data.CongTrinh[data.BanChoi.NhaBan].FootprintAt(n.DatNha)));   // đất dành sẵn cho nhà các nhóm

            foreach (Tile origin in size.TilesFrom(new Tile(0, 0)).Where(IsClear).Where(HasRoom).OrderBy(Cost).ThenBy(t => t.Y).ThenBy(t => t.X))
                if (region.Buildings.CheckPlace(def.Id, origin) == Result.OK) return (region, origin);
        }
        _noRoom[def.Id] = version;
        return null;
    }

    private static int Distance(Tile a, Tile b) => Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
}
