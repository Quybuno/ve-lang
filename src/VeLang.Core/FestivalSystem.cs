using VeLang.Data;

namespace VeLang.Core;

/// <summary>Hội của làng, hôm nay hoặc sáng mai.</summary>
/// <param name="Now">Buổi đang diễn ra. Null khi mai mới tới hội.</param>
/// <param name="Things">Những thứ đang bày ở vùng người chơi đang đứng.</param>
public sealed record Festival(NgayHoi Def, BuoiHoi? Now, IReadOnlyList<ThingOnShow> Things);

/// <summary>Một thứ đang bày, và ô nó đứng.</summary>
public readonly record struct ThingOnShow(DoBay Def, Tile Tile);

/// <summary>
/// Ngày hội trong một vùng: hôm nay có hội không, mỗi người đứng ở đâu, đồ bày ở chỗ nào. Mọi thứ suy từ ngày, giờ và bản đồ nên
/// lưu rồi nạp vẫn như cũ. Thứ duy nhất phải nhớ là người chơi đã góp gì.
/// </summary>
internal sealed class FestivalSystem(GameData data, GameState game, TrangThaiVung state, VillageMap map, TimeSystem time, StorageSystem storage, VillageStock stock, ChoreSystem chores, List<IGameEvent> events)
{
    /// <summary>Kéo co đông nhất chừng này người, chia đều hai phe.</summary>
    private const int LargestTug = 8;

    /// <summary>Hai người liền nhau trong đám rước cách nhau chừng này ô.</summary>
    private const int ProcessionGap = 2;

    /// <summary>Đồ bày bị vướng thì dời đi trong khoảng này.</summary>
    private const int ThingRange = 3;

    /// <summary>Kéo co cách cửa mấy hàng, thử lần lượt.</summary>
    private static readonly int[] TugRows = [2, 3, 1, 4];

    private (int Day, int Map) _pathFor;
    private (string Festival, int Day, int Map) _thingsFor;
    private IReadOnlyList<(DoBay Def, Tile Tile)> _things = [];
    private IReadOnlyList<Tile> _path = [];
    private (int Day, int Map, int Part, int People) _layoutFor;
    private Layout? _layout;

    /// <summary>Chỗ của từng người trong một buổi, theo thứ tự trong <see cref="TrangThaiVung.DanLang"/>.</summary>
    private sealed record Layout(IReadOnlyList<Tile> Seats, HashSet<string> Pulling);

    private NgayHoi? Today => HeldOn(game.Ngay) ?? SharedMeal;

    /// <summary>Bữa cơm mới tối nay, tính từ lúc mọi người ra ngồi. Trước đó thì là ngày thường.</summary>
    private NgayHoi? SharedMeal => data.CanBang.DoiCong is { } share && state.VuGat?.NgayCom == game.Ngay && data.NgayHoi[share.Tiec] is var meal && meal.Buoi[0].Tu <= time.Now ? meal : null;

    /// <summary>Hội đang tới gần nhất: hôm nay, không thì sáng mai.</summary>
    private NgayHoi? Coming => Today ?? HeldOn(game.Ngay + 1);

    /// <summary>Buổi hội đang diễn ra. Null là ngày thường.</summary>
    public BuoiHoi? Now => Today?.Buoi.Last(part => part.Tu <= time.Now);

    public Festival? View => Coming is not { } festival ? null : new Festival(festival, Now,
        [.. Things(festival).Where(t => IsShown(t.Def)).Select(t => new ThingOnShow(t.Def, t.Tile))]);

    /// <summary>Hôm ấy làng có hội theo lịch.</summary>
    public bool IsHeldOn(int day) => HeldOn(day) != null;

    public bool IsToday(string festival) => Today?.Id == festival;

    public bool IsTomorrow(string festival) => HeldOn(game.Ngay + 1)?.Id == festival;

    /// <summary>Những thứ người này đang nhận góp mà người chơi chưa góp.</summary>
    public IReadOnlyList<GopHoi> OpenGifts(string host) =>
        Coming is { } festival && festival.ChuTri == host ? [.. festival.Gop.Where(g => !IsGiven(g.Id))] : [];

    public Result CheckGift(GopHoi gift) =>
        game.Xu < gift.Xu ? Result.THIEU_XU : !stock.Has(gift.Mon ?? new Dictionary<string, int>()) ? Result.THIEU_VAT_LIEU : Result.OK;

    /// <summary>Chỉ gọi khi <see cref="CheckGift"/> cho phép.</summary>
    public void Give(GopHoi gift)
    {
        stock.Take(gift.Mon ?? new Dictionary<string, int>());
        if (gift.Xu > 0) events.Add(new MoneyChanged(game.Xu -= gift.Xu));
        game.GopHoiList.Add(new DaGopHoi(state.LangId, gift.Id));
        events.Add(new FestivalGiftGiven(gift.Id));
    }

    /// <summary>Sáng sau hội: trước cửa mỗi nhà có người ở có quà của hội.</summary>
    public void Morning()
    {
        if (HeldOn(game.Ngay - 1)?.MoiNha is not { } gifts) return;
        foreach (TrangThaiCongTrinh house in state.OfVillage)
            if (data.CongTrinh[house.Loai] is var def && (def.ChoNgu || state.DanLangList.Exists(v => v.Nha == house.Id))) storage.Drop(gifts, def.DoorAt(house.O));
    }

    /// <summary>Hội xong thì đồ góp cũng dọn đi, năm sau góp lại.</summary>
    public static void ForgetOldGifts(GameData data, GameState game) => game.GopHoiList.RemoveAll(given =>
        !data.NgayHoi.Values.Any(f => f.Gop.Any(g => g.Id == given.Gop) && IsDayOf(data, f, game.Ngay)));

    /// <summary>Chỗ của người này lúc này. Chỉ gọi khi <see cref="Now"/> có giá trị.</summary>
    public Tile PlaceOf(TrangThaiDanLang v) => Now!.Kieu == RuleIds.Ruoc && StepInProcession(v) is { } step ? step : SeatOf(v);

    /// <summary>Dáng của người đã đứng đúng chỗ. Đang rước thì không có dáng riêng.</summary>
    public Pose? PoseOf(TrangThaiDanLang v)
    {
        BuoiHoi part = Now!;
        Tile center = Center(part);
        if (part.Kieu == RuleIds.Ruoc && StepInProcession(v) != null) return null;
        if (part.Rieng?.GetValueOrDefault(v.Loai) is { } own) return new Pose(own, center);
        if (part.Kieu == RuleIds.Ngoi)
            return state.DanLangList.Where(o => o != v && o.O == o.OToi && o.O == SeatOf(o) && ChoreSystem.CanTalk(o.O, v.O)).MinBy(o => ChoreSystem.Distance(o.O, v.O)) is { } friend
                ? new Pose(RuleIds.TanGau, friend.O, Seated: true) : Sitting(v);
        if (LayoutOf(part, center).Pulling.Contains(v.Loai)) return new Pose(RuleIds.KeoCo, center with { Y = v.O.Y });
        return new Pose(part.Dang ?? RuleIds.TanGau, center);
    }

    private static Pose Sitting(TrangThaiDanLang v) => new(RuleIds.Ngoi, v.O with { Y = v.O.Y + 1 }, Seated: true);

    private NgayHoi? HeldOn(int day)
    {
        foreach (NgayHoi festival in data.NgayHoi.Values)
            if (IsDayOf(data, festival, day)) return festival.Can.All(VillageHas) ? festival : null;
        return null;
    }

    private static bool IsDayOf(GameData data, NgayHoi festival, int day) =>
        day > 0 && data.ThoiTiet.DayOfSeason(day) == festival.Ngay && data.ThoiTiet.SeasonOf(day) == festival.Mua;

    private bool VillageHas(string building) => game.VungList.Exists(r => r.LangId == state.LangId && Finished(r, building) != null);

    private TrangThaiCongTrinh? Finished(TrangThaiVung region, string building) =>
        region.OfVillage.FirstOrDefault(c => c.Loai == building && data.CongTrinh[building].IsFinished(c.DemDaQua));

    private bool IsGiven(string gift) => game.GopHoiList.Exists(g => g.LangId == state.LangId && g.Gop == gift);

    /// <summary>Hôm trước hội thì tới lúc lên đèn mới treo, và chỉ những thứ không hẹn giờ.</summary>
    private bool IsShown(DoBay thing) => (thing.Gop == null || IsGiven(thing.Gop))
        && (Today != null ? !(time.Now < thing.Tu) : thing.Tu == null && time.Now >= data.CanBang.GioLenDen);

    private Tile Center(BuoiHoi part) => CenterAt(part.Tai ?? Today!.Tai);

    /// <summary>
    /// Ô giữa của chỗ hội trước công trình này; nơi không có cửa, như ao, thì là giữa bờ dưới. Công trình dựng ở vùng khác thì người
    /// bên này làm hội ở chỗ vẫn hay tụ, vì dân không qua lại giữa các vùng.
    /// </summary>
    private Tile CenterAt(string building)
    {
        if (Finished(state, building) is not { } place) return chores.GatheringPlace;
        CongTrinh def = data.CongTrinh[building];
        return def.Cua != null || def.CotDiQua != null || def.BacCau ? def.AccessAt(place.O) : new Tile(place.O.X + def.KichThuoc.Cols / 2, place.O.Y + def.KichThuoc.Rows);
    }

    /// <summary>Chỗ của mọi thứ có thể bày trong hội này, kể cả thứ chưa góp, để góp thêm cũng không ai phải đứng lại chỗ khác.</summary>
    private IReadOnlyList<(DoBay Def, Tile Tile)> Things(NgayHoi festival)
    {
        if (_thingsFor == (festival.Id, game.Ngay, map.Version)) return _things;
        List<(DoBay, Tile)> placed = [];
        HashSet<Tile> taken = [.. festival.Buoi.Select(part => part.Tai).Append(festival.Tai).Distinct().Select(p => CenterAt(p ?? festival.Tai))];
        foreach (DoBay thing in festival.Bay)
        {
            string building = thing.Tai ?? festival.Tai;
            TrangThaiCongTrinh? place = Finished(state, building);
            if (place == null && (thing.Tren || state.DanLangList.Count == 0)) continue;   // vùng không có người ở thì khỏi bày
            if (thing.Tren)
            {
                placed.Add((thing, new Tile(place!.O.X + thing.O.X, place.O.Y + thing.O.Y)));
                continue;
            }
            Tile center = CenterAt(building), wish = new(center.X + thing.O.X, center.Y + thing.O.Y);
            Tile[] near = [.. ChoreSystem.Around(wish, ThingRange).Where(t => IsOpen(t) && !taken.Contains(t)).OrderBy(t => ChoreSystem.Distance(t, wish))];
            if (near.Length == 0) continue;
            taken.Add(near[0]);
            placed.Add((thing, near[0]));
        }
        _thingsFor = (festival.Id, game.Ngay, map.Version);
        return _things = placed;
    }

    private Tile SeatOf(TrangThaiDanLang v) => LayoutOf(Now!, Center(Now!)).Seats[state.DanLangList.IndexOf(v)];

    private Layout LayoutOf(BuoiHoi part, Tile center)
    {
        var key = (game.Ngay, map.Version, part.Tu.Minutes, state.DanLangList.Count);
        if (_layout != null && _layoutFor == key) return _layout;
        HashSet<Tile> things = [.. Things(Today!).Where(t => !t.Def.Tren).Select(t => t.Tile)];
        IReadOnlyDictionary<Tile, int> reachable = Paths.DistancesFrom(center, map.IsWalkable);
        bool CanStand(Tile t) => t != center && !things.Contains(t) && reachable.ContainsKey(t);
        bool IsFree(Tile t) => CanStand(t) && IsOpen(t);

        Dictionary<string, Tile> pullers = part.Kieu == RuleIds.KeoCo ? Tug(part, center, t => CanStand(t) && !map.GroundAt(t).Gieo) : [];
        int? row = pullers.Count > 0 ? pullers.Values.First().Y : null;
        Tile[] free = [.. ChoreSystem.SeatsFromCenter.Select(o => new Tile(center.X + o.X, center.Y + o.Y)).Where(t => t.Y != row && IsFree(t))];
        // Đứng làm việc thì cần rộng tay, nên cách ra nếu đủ chỗ.
        int people = state.DanLangList.Count, step = part.Kieu == RuleIds.Quanh && free.Length >= 2 * people ? 2 : 1, next = 0;
        List<Tile> seats = [];
        foreach (TrangThaiDanLang v in state.DanLangList)
        {
            if (pullers.TryGetValue(v.Loai, out Tile pulling))
            {
                seats.Add(pulling);
                continue;
            }
            seats.Add(next < free.Length ? free[next] : center);
            next += step;
        }
        _layoutFor = key;
        return _layout = new Layout(seats, [.. pullers.Keys]);
    }

    /// <summary>Hai phe đứng cùng một hàng, quay mặt vào nhau, có giẫm lên cỏ cũng được. Không hàng nào đủ chỗ cho mọi người thì bớt người, chật quá thì thôi.</summary>
    private Dictionary<string, Tile> Tug(BuoiHoi part, Tile center, Func<Tile, bool> isFree)
    {
        string[] pullers = [.. state.DanLangList.Select(v => v.Loai).Where(id => id != Today!.ChuTri && part.Rieng?.ContainsKey(id) != true).Take(LargestTug)];
        for (int count = pullers.Length / 2 * 2; count >= 2; count -= 2)
            foreach (int row in TugRows)
            {
                Tile[] spots = [.. Enumerable.Range(0, count).Select(i => new Tile(center.X + (i / 2 + 1) * (i % 2 == 0 ? -1 : 1), center.Y + row))];
                if (spots.All(isFree) && isFree(new Tile(center.X, center.Y + row))) return pullers.Zip(spots).ToDictionary(p => p.First, p => p.Second);
            }
        return [];
    }

    /// <summary>
    /// Ô mà người này đang hướng tới trong đám rước, null khi chưa tới lượt bước ra hoặc không có đường. Người đi đầu nhắm trước hai
    /// ô để không ai phải dừng ở từng ô.
    /// </summary>
    private Tile? StepInProcession(TrangThaiDanLang v)
    {
        BuoiHoi part = Now!;
        IReadOnlyList<Tile> path = ProcessionPath(Center(part));
        if (path.Count < 2) return null;
        int leader = state.DanLangList.FindIndex(p => p.Loai == part.DanDau), index = state.DanLangList.IndexOf(v);
        int turn = index == leader ? 0 : index < leader ? index + 1 : index;
        int since = game.BuocTrongNgay - (part.Tu.Minutes - data.CanBang.GioDay.Minutes) * data.CanBang.BuocMoiPhutGame;
        int step = since / data.CanBang.StepsPerTile(1) - turn * ProcessionGap;
        if (step < 0) return null;
        int round = 2 * (path.Count - 1), at = (step + 2) % round;
        return path[at < path.Count ? at : round - at];
    }

    /// <summary>Đường ngắn nhất từ chỗ hội tới sát lối sang vùng có bến; vùng này có bến hoặc làng không có bến thì tới lối vào làng.</summary>
    private IReadOnlyList<Tile> ProcessionPath(Tile from)
    {
        if (_pathFor == (game.Ngay, map.Version)) return _path;
        BanDo here = data.BanDo[state.BanDo];
        Tile end = here.LoiDi.FirstOrDefault(way => way.MoKhi == null && data.MapsOf(here.LangId).Any(m => m.VungId == way.Vung && m.BenDo != null))?.O ?? here.LoiVao;
        IReadOnlyDictionary<Tile, int> left = Paths.DistancesFrom(end, map.IsWalkable);
        List<Tile> path = [];
        if (left.ContainsKey(from))
            for (Tile t = from; left[t] > 0; t = Paths.Neighbors(t).First(n => left.TryGetValue(n, out int d) && d < left[t])) path.Add(t);
        _pathFor = (game.Ngay, map.Version);
        return _path = path;
    }

    /// <summary>Đứng hoặc bày được ở đây: không phải ruộng, bụi cỏ, cửa nhà hay lối đi. Đống hàng thì không tính, vì nó đổi suốt ngày.</summary>
    private bool IsOpen(Tile t) => map.Contains(t) && map.IsWalkable(t) && !map.GroundAt(t).Gieo && map.ResourceAt(t) == null
        && map.BuildingAtDoor(t) == null && !data.BanDo[state.BanDo].LoiDi.Any(way => way.O == t);
}
