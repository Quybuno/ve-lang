using VeLang.Data;

namespace VeLang.Core;

/// <summary>
/// Một người chơi máy trong bản cùng chơi thử. Đi bằng <see cref="MovementSystem"/> và làm việc bằng <see cref="ActionSystem"/>
/// như người chơi, nên chỗ nào người chơi kẹt thì họ cũng kẹt, và lúc đó báo bằng <see cref="CompanionStuck"/>.
/// Bình thường ai cũng lo cho <see cref="Homestead"/> của mình: gom vật liệu, dựng nhà, làm ruộng, nuôi gà, đem hàng ra bến bán. Nhận
/// lời người chơi nhờ thì sang giúp làng một lúc rồi về. Lớp cuối của nền hoang, chỗ có món đồ cũ, và chọn dựng gì là phần của người chơi.
/// </summary>
internal sealed class CompanionSystem(
    GameData data, GameState game, TrangThaiBanChoi me, CalendarSystem calendar, HelpSystem help, CompanionPlans plans,
    IReadOnlyList<Region> regions, Action<Region> makeWay, List<IGameEvent> events)
{
    /// <summary>Chọn bừa một trong chừng này chỗ gần nhất, để không phải ai cũng nhắm đúng một chỗ.</summary>
    private const int NearestChoices = 3;

    /// <summary>Đang gom dở một món thì gom tiếp những thứ cùng loại trong khoảng này.</summary>
    private const int CloseBy = 6;

    /// <summary>Đứng cách người chơi mấy ô khi tới xem, và ngồi quanh chỗ nghỉ rộng mấy ô.</summary>
    private const int CompanyDistance = 3;

    /// <summary>Nhiều nhất chừng này người cùng phụ dựng một công trình.</summary>
    private const int MostHammering = 4;

    /// <summary>Việc nên làm trước khi đi kiếm thêm, theo thứ tự: để lâu thì phí công đã bỏ ra.</summary>
    private static readonly string[] UrgentWork = [RuleIds.DungNha, RuleIds.Nhat, RuleIds.Gat, RuleIds.ChoAn, RuleIds.PhuDung, RuleIds.Tuoi, RuleIds.Gieo, RuleIds.MuaBan];

    /// <summary>Nhiều nhất chừng này người cùng câu cá.</summary>
    private const int MostFishing = 3;

    /// <summary>Phao chìm thì mỗi bước có chừng này phần bấm trúng, nên có người nhanh người chậm và đôi khi trượt.</summary>
    private const double PullChance = 0.04;

    /// <summary>
    /// Đi dạo thì sang vùng khác, ghé một chỗ đáng xem thay vì một ô bất kỳ; cất hàng xong thì quay lại gánh tiếp; tưới, gieo, đóng đục
    /// thì đi tiếp; còn việc gấp mà vẫn đi làm thứ mình thích trước.
    /// </summary>
    private const double OtherRegionChance = 0.15, SightChance = 0.6, BackForMoreChance = 0.7, GoOnChance = 0.9, OwnWayChance = 0.2;

    /// <summary>Xem hoặc nghỉ ở một chỗ từ mấy tới mấy giây.</summary>
    private const double ShortestStay = 4, LongestStay = 10;

    private readonly NguoiBanChoi _def = data.BanChoi.Nguoi.First(n => n.Id == me.Id);

    /// <summary>Null với người ở lại giúp làng.</summary>
    private readonly Homestead? _own = data.BanChoi.PlotOf(me.Id) is { } plot ? new Homestead(data, game, me, plot, calendar, HomeRegion(data, game, regions), events) : null;

    /// <summary>Đất của mình, null khi đang giúp làng: lúc đó kho, ruộng, hàng đều là của làng.</summary>
    private Homestead? Own => me.IsHelping ? null : _own;

    private bool HelpIsOver => me.IsHelping && game.BuocTrongNgay >= me.GiupDen;

    private ClockTime Now => new(data.CanBang.GioDay.Minutes + game.BuocTrongNgay / data.CanBang.BuocMoiPhutGame);

    /// <summary>Chiều tối người ưa đông ra chỗ nghỉ của làng ngồi, để người chơi gặp được.</summary>
    private bool Gathering => Porch != null || _def.ThichDong && !me.IsHelping && Now >= data.BanChoi.Quen.GioTuTap;

    /// <summary>Nhà người chơi, khi tối nay mình là khách qua hiên chơi; không thì null.</summary>
    private (Region Region, Tile Door)? Porch
    {
        get
        {
            int seats = data.CanBang.NhaMinh?.Gian.Where(g => game.Nha?.Gian.Contains(g.Id) == true).Sum(g => g.Khach) ?? 0;
            if (seats == 0 || me.IsHelping || Now < data.BanChoi.Quen.GioTuTap) return null;
            // Người đã quen mới qua, thân hơn thì được ưu tiên.
            if (!game.BanChoiList.Where(b => !b.IsHelping && b.QuanHe is { NgayNoi: > 0 })
                    .OrderByDescending(b => b.QuanHe!.Diem).Take(seats).Contains(me)) return null;
            foreach (Region region in regions)
                foreach (TrangThaiCongTrinh c in region.State.CongTrinhList)
                    if (c.Chu == null && data.CongTrinh[c.Loai] is { ChoNgu: true } def && def.IsFinished(c.DemDaQua)) return (region, def.DoorAt(c.O));
            return null;
        }
    }

    private readonly Dictionary<Region, Hands> _hands = [];
    private readonly List<IGameEvent> _mine = [];

    // Đường đã tính, suy lại được nên không lưu.
    private (Region? Region, int Version, Tile Goal) _knownFor;
    private int[,] _steps = new int[0, 0];

    public Region Here { get; private set; } = Find(regions, me.Than.LangId, me.Than.VungId);

    private TrangThaiNguoiChoi Body => me.Than;
    private Hands Hands => _hands.TryGetValue(Here, out Hands? hands) ? hands
        : _hands[Here] = new Hands(data, game, Here, Body, calendar, help, regions, _mine, data.BanChoi);

    public string Id => me.Id;

    /// <summary>Căn nhà mới nhất của mình, null khi chưa có hoặc còn dở.</summary>
    public TrangThaiCongTrinh? FinishedHouse => me.Nha == null ? null : regions.SelectMany(r => r.State.CongTrinhList)
        .FirstOrDefault(c => c.Id == me.Nha && data.CongTrinh[c.Loai].IsFinished(c.DemDaQua));

    /// <summary>Chỗ của mình khi chưa có nhà: ô chất hàng trên mảnh đất. Null với người ở lại giúp làng.</summary>
    public Tile? Camp => _own?.Plot.Kho;

    /// <summary>Mọi việc có ích, việc nào cũng làm khi việc mình thích đã hết.</summary>
    private readonly string[] _allWork = [.. data.TaiNguyen.Values.Select(r => r.Viec).Concat(RuleIds.CompanionWork).Distinct()];

    private Tile Standing => Hands.Movement.StandingTile();

    public void Step()
    {
        TurnToHelp();
        if (Hands.Actions.IsBusy)
        {
            SoHang? before = Body.Tay;
            Hands.Actions.Step();
            if (!Hands.Actions.IsBusy)
            {
                if (me.YDinh!.Viec == RuleIds.CatKho && before != null && before.So - (Body.Tay?.So ?? 0) is > 0 and var stored) events.Add(new CompanionStored(me.Id, before.Mon, stored, ForVillage: true));
                AfterWork();
            }
        }
        else if (Body.CauCa != null) Fish();
        else if (me.Cho > 0)
        {
            bool working = me.DangLamThem;
            if (--me.Cho == 0 && working) FinishByHand(me.YDinh!);
        }
        else if (me.YDinh == null) Decide();
        else Pursue(me.YDinh);

        foreach (IGameEvent e in _mine) events.Add(new CompanionDid(me.Id, Here.State.VungId, e));
        _mine.Clear();
    }

    /// <summary>
    /// Chuyển giữa việc nhà và việc làng chỉ khi tay trống và không dở việc, nên không món nào đổi chủ giữa đường: hàng của mình thì
    /// cất về nhà rồi mới sang giúp, hàng của làng thì cất vào kho làng rồi mới về.
    /// </summary>
    private void TurnToHelp()
    {
        if (me.Nho == null || Body.Tay != null || Body.CauCa != null || me.DangLamThem || Hands.Actions.IsBusy) return;
        if (!me.IsHelping) me.DangGiup = true;
        else if (HelpIsOver) (me.Nho, me.GiupDen, me.DangGiup) = (null, null, null);
        else return;
        (me.YDinh, me.OToi) = (null, null);
    }

    /// <summary>Món mà căn nhà kế tiếp của mình còn thiếu, để xin người chơi.</summary>
    public SoHang? Shortfall() => _own?.Shortfall();

    /// <summary>Hết ngày thì bỏ việc đang dở. Hàng trên tay giữ qua đêm như người chơi.</summary>
    public void Night()
    {
        Body.DangLam = null;
        (Body.CauCa, Body.SoLanCau) = (null, 0);
        (me.YDinh, me.OToi, me.SoViec) = (null, null, 0);
        // Còn ôm hàng của làng thì sáng mai mang vào kho rồi mới thôi giúp.
        if (me.IsHelping && Body.Tay != null) me.GiupDen = 0;
        else (me.Nho, me.GiupDen, me.DangGiup) = (null, null, null);
    }

    /// <summary>Sáng ra đứng quanh nhà người chơi, rồi tản đi dần chứ không đi cùng một lúc.</summary>
    public void Morning(Region home, Tile place)
    {
        PutAt(home, place);
        me.Cho = Seconds(1, 10);
    }

    /// <summary>Công trình vừa đặt lên chỗ đang đứng, hoặc vây kín lối ra: bước sang ô trống gần nhất.</summary>
    /// <param name="fromEntrance">Số bước từ lối vào vùng này, tính một lần cho cả đám đông.</param>
    public void MakeWay(int[,] fromEntrance)
    {
        me.OToi = null;
        bool CanStand(Tile t) => Here.Map.IsWalkable(t) && fromEntrance[t.X, t.Y] >= 0;
        if (Hands.Movement.TouchedTiles().All(CanStand)) return;
        (Body.DangLam, Body.CauCa) = (null, null);
        me.YDinh = null;
        PutAt(Here, Tiles(Here).Where(CanStand).MinBy(t => (Math.Pow(t.X + 0.5 - Body.X, 2) + Math.Pow(t.Y + 0.5 - Body.Y, 2), t.Y, t.X)));
    }

    // ---- Nghĩ xem làm gì ----

    private void Decide()
    {
        if (Body.Tay is { } hand)
        {
            CarryOn(hand);
            return;
        }
        if (me.IsHelping)
        {
            // Đã nhận giúp thì chỉ làm đúng việc được nhờ.
            if (HelpIsOver || !TryAny([.. data.BanChoi.Nho[me.Nho!]])) me.Cho = Seconds(ShortestStay, LongestStay);
            return;
        }
        if (Porch != null && TryAny([RuleIds.NgoiChoi])) return;
        if (Gathering && Chance(GoOnChance) && TryAny([RuleIds.NgoiChoi])) return;
        string[] work = [.. _def.Thich.Keys.Where(IsWork)], play = [.. _def.Thich.Keys.Except(work)];
        if (Chance(play.Sum(a => _def.Thich[a]) / _def.Thich.Values.Sum()) && TryAny([.. play])) return;
        // Việc gấp trước, đôi khi vẫn đi làm thứ mình thích; rồi việc nào còn làm được. Hết hẳn việc thì về nhà nghỉ, không đi loanh quanh.
        if (Chance(OwnWayChance) && TryAny([.. work])) return;
        foreach (string urgent in UrgentWork)
            if (TryAny([urgent])) return;
        if (TryAny([.. data.TaiNguyen.Values.Where(r => r.Ra.Keys.Any(i => Own?.Lacks(i) ?? plans.Lacks(i))).Select(r => r.Viec).Distinct()])) return;
        if (TryAny([.. work]) || TryAny([.. _allWork.Except(work)]) || HelpANeighbour()) return;
        if (Distance(Standing, RestingPlace()) <= CompanyDistance && Here == RestingRegion() || !TryAny([RuleIds.NgoiChoi])) me.Cho = Seconds(ShortestStay, LongestStay);
    }

    /// <summary>Làng hết việc thì sang đóng nhà giúp hàng xóm.</summary>
    private bool HelpANeighbour()
    {
        Region home = HomeRegion(data, game, regions);
        if (Here != home) return false;
        Tile[] sites = [.. Around(home, home.State.CongTrinhList.Where(c => c.Chu != null && !data.CongTrinh[c.Loai].IsFinished(c.DemDaQua))).Where(t => !IsTaken(RuleIds.PhuDung, home, t))];
        if (sites.Length == 0) return false;
        Plan(RuleIds.PhuDung, home, sites.MinBy(t => (Distance(t, Standing), t.Y, t.X)));
        return true;
    }

    /// <summary>Người chơi vừa nhờ được, hoặc thôi nhờ: bỏ ý định cũ để làm ngay, việc đang dở tay thì làm nốt.</summary>
    public void Heed()
    {
        if (Hands.Actions.IsBusy || Body.CauCa != null || me.DangLamThem) return;
        (me.YDinh, me.OToi) = (null, null);
        me.Cho = Seconds(0.1, 1);
    }

    private bool IsAskedTo(string activity) => me.IsHelping && me.Nho is { } wish && data.BanChoi.Nho[wish].Contains(activity);

    /// <summary>Có nhà thì nghỉ trước cửa nhà mình, chưa có thì ở mảnh đất của mình; người giúp làng thì ra gốc đa.</summary>
    private Tile RestingPlace() => Porch?.Door ?? (!Gathering && FinishedHouse is { } house ? data.CongTrinh[house.Loai].DoorAt(house.O) : (Gathering ? null : Camp) ?? data.BanDo[RestingRegion().State.BanDo].DiemNghi);

    private Region RestingRegion() => Porch?.Region ?? (Gathering ? null : Own?.Home) ?? HomeRegion(data, game, regions);

    private bool TryAny(List<string> open)
    {
        while (open.Count > 0)
        {
            string activity = PickWeighted(open);
            if (PlaceFor(activity) is { } place)
            {
                Plan(activity, place.Region, place.Tile);
                return true;
            }
            open.Remove(activity);
        }
        return false;
    }

    /// <summary>Tay đang ôm hàng: gần đó còn cùng món thì nhặt cho đầy, không thì mang về kho. Hết chỗ cất thì đặt xuống.</summary>
    private void CarryOn(SoHang hand)
    {
        if (hand.So < help.CarryLimit && LoosePile(hand.Mon, Standing, CloseBy) is { } pile) Plan(RuleIds.Nhat, Here, pile.O);
        else if (Own == null && data.Mon[hand.Mon].Loai == RuleIds.DoUot && YardSpot(hand.Mon) is { } yard) Plan(RuleIds.Phoi, yard.Region, yard.Tile);
        else if (StorageFor(hand.Mon) is { } storage) Plan(RuleIds.CatKho, storage.Region, storage.Tile);
        else
        {
            // Kho đầy là chuyện thường ngày, chỉ báo khi không kho nào nhận món này.
            if (!VillageRegions().Any(r => r.Storage.Accepting(hand.Mon).Any())) Report(CompanionProblem.KHONG_CO_CHO_CAT, RuleIds.CatKho, Standing);
            Hands.Actions.PutDown();
            Think();
        }
    }

    /// <summary>
    /// Làm xong một việc thì nối luôn việc đi kèm: chưa đủ một gánh thì gom thêm chỗ cạnh đó, rồi nhặt lên; cất kho xong thì
    /// có lúc quay lại gánh nốt hàng còn nằm ngoài đất, để không bỏ hàng vương khắp làng.
    /// </summary>
    private void AfterWork()
    {
        YDinh done = me.YDinh!;
        me.YDinh = null;
        if (HelpIsOver)
        {
            Think();
            return;
        }
        if (done.Viec == RuleIds.CatKho && Body.Tay == null && Own == null && Chance(BackForMoreChance)) PickUpNear(Standing, within: int.MaxValue);
        else if (done.Viec is RuleIds.Gieo or RuleIds.Tuoi or RuleIds.ChoAn or RuleIds.PhuDung)
        {
            // Đang tưới, đang gieo thì đi tiếp hết luống, đang đóng thì đóng tới lúc xong nấc.
            if (Chance(GoOnChance) && NextTo(done) is { } next) Plan(done.Viec, Here, next);
        }
        else if (IsWork(done.Viec) && done.Viec != RuleIds.Nhat)
        {
            bool more = Here.State.DongList.Where(d => IsStorable(d.Mon) && Distance(d.O, done.O) <= data.CanBang.BanKinhGopDong).Sum(d => d.So) < help.CarryLimit;
            if (more && NextTo(done) is { } next) Plan(done.Viec, Here, next);
            else PickUpNear(done.O, CloseBy);
        }
        if (me.YDinh == null) Think();
        else me.Cho = Seconds(0.1, 0.5);
    }

    /// <summary>Chỗ làm tiếp cùng việc ấy ngay gần đó.</summary>
    private Tile? NextTo(YDinh done) => PlacesIn(done.Viec, Here).Where(t => Distance(t, done.O) <= CloseBy).ToArray() is { Length: > 0 } close
        ? close.MinBy(t => (Distance(t, done.O), t.Y, t.X)) : null;

    private void PickUpNear(Tile around, int within)
    {
        if (Here.State.DongList.Where(d => IsStorable(d.Mon) && Distance(d.O, around) <= within && IsLoose(Here, d))
            .MinBy(d => (Distance(d.O, around), d.Id)) is { } pile) Plan(RuleIds.Nhat, Here, pile.O);
    }

    private (Region Region, Tile Tile)? PlaceFor(string activity)
    {
        if (IsWork(activity))
        {
            foreach (Region region in VillageRegions())
            {
                Tile[] all = PlacesIn(activity, region);
                if (all.Length == 0) continue;
                // Gần là gần theo đường đi: chỗ ngay bên kia suối có khi phải vòng cả cây cầu mới tới.
                int[,] steps = Paths.StepsTo(region == Here ? Standing : ArrivalIn(region), region.Map.Cols, region.Map.Rows, region.Map.IsWalkable);
                int Walk(Tile t) => Paths.Neighbors(t).Append(t).Where(region.Map.Contains).Select(n => steps[n.X, n.Y]).Where(count => count >= 0).DefaultIfEmpty(int.MaxValue).Min();
                return (region, Pick([.. all.OrderBy(Walk).ThenBy(t => t.Y).ThenBy(t => t.X).Take(NearestChoices)]));
            }
            return null;
        }

        Region where = activity == RuleIds.TimBan ? Find(regions, game.NguoiChoi.LangId, game.NguoiChoi.VungId)
            : activity == RuleIds.NgoiChoi ? RestingRegion()
            : activity == RuleIds.DiDao && Chance(OtherRegionChance) ? VillageRegions().Last() : Here;
        BanDo map = data.BanDo[where.State.BanDo];
        // Chỉ dạo tới chỗ có đường đi, để lời báo kẹt chỉ nói về những việc đáng ra phải làm được.
        int[,] reached = Paths.StepsTo(where == Here ? Standing : ArrivalIn(where), where.Map.Cols, where.Map.Rows, where.Map.IsWalkable);
        HashSet<Tile> exits = [.. map.LoiDi.Select(way => way.O)];
        Tile[] free = [.. Tiles(where).Where(t => where.Map.IsWalkable(t) && reached[t.X, t.Y] >= 0 && !exits.Contains(t) && !IsOccupied(where, t))];
        Tile[] spots = activity switch
        {
            RuleIds.TimBan => [.. free.Where(t => Distance(t, PlayerTile()) is >= 2 and <= CompanyDistance)],
            RuleIds.NgoiChoi => [.. free.Where(t => Distance(t, RestingPlace()) is >= 1 and <= CompanyDistance)],
            _ when Chance(SightChance) && Sights(where) is { Length: > 0 } sights && Pick(sights) is var sight => [.. free.Where(t => Distance(t, sight) <= 1)],
            _ => free,
        };
        return spots.Length == 0 ? null : (where, Pick(spots));
    }

    /// <summary>Những chỗ người mới vào làng hay ghé xem: cửa nhà, nền hoang, bến đò, chỗ nghỉ.</summary>
    private Tile[] Sights(Region region) =>
    [
        .. region.State.CongTrinhList.Select(c => data.CongTrinh[c.Loai].AccessAt(c.O)),
        .. region.Map.Ruins.Select(r => new Tile(r.O.X + r.Def.KichThuoc.Cols / 2, r.O.Y + r.Def.KichThuoc.Rows)),
        data.BanDo[region.State.BanDo].DiemNghi,
        .. data.BanDo[region.State.BanDo].BenDo is { } pier ? (Tile[])[pier] : [],
    ];

    /// <summary>Các ô còn làm được việc này, đã chừa phần cho người chơi: một phần cây cỏ, ruộng trống, và mọi thứ quanh chỗ họ đứng.</summary>
    private Tile[] PlacesIn(string activity, Region region)
    {
        bool IsRipe(TrangThaiRuong c) => c.Lon >= data.Cay[c.Cay].SoDemChin;
        IEnumerable<TrangThaiRuong> Crops() => region.State.RuongList.Where(c => IsMyField(region, c.O));
        IEnumerable<Tile> all = activity switch
        {
            RuleIds.Tuoi => calendar.IsRaining ? [] : Crops().Where(c => !IsRipe(c) && !c.DaTuoi && !data.Cay[c.Cay].Ngap && !region.Map.IsIrrigated(c.O)).Select(c => c.O),
            RuleIds.Gat => Crops().Where(IsRipe).GroupBy(c => c.Cay).Where(g => data.Cay[g.Key].Ra.Keys.All(CanKeep)).SelectMany(g => g).Select(c => c.O),
            RuleIds.Gieo => FieldsToSow(region),
            RuleIds.ChoAn => Own == null ? region.Animals.CoopDoors().Where(region.Animals.CanFeed) : region == Own.Home ? Own.CoopsToFeed() : [],
            RuleIds.DonNen => Own != null ? [] : region.Map.Ruins.Where(r => !CompanionPlans.IsLastLayer(r) && !RuinSystem.IsResting(r, game, region.State) && r.Layer.Ra.Keys.All(i => !IsStorable(i) || CanKeep(i)))
                .SelectMany(r => r.Def.FootprintAt(r.O)).Where(t => Paths.Neighbors(t).Any(region.Map.IsWalkable)),
            // Tay đang ôm dở thì chỉ nhặt thêm được cùng món: đống ấy bị người khác lấy trước là chuyện thường, dù ô đó còn món khác.
            RuleIds.Nhat => region.State.DongList.Where(d => IsStorable(d.Mon) && (Body.Tay == null || Body.Tay.Mon == d.Mon) && IsLoose(region, d) && (Own == null || IsMyLand(region, d.O))).Select(d => d.O),
            RuleIds.CauCa => FishingSpots(region),
            RuleIds.PhuDung => SitesToHammer(region),
            RuleIds.DungNha => region == Own?.Home && Own.ReadyToBuild() is { } project ? [data.CongTrinh[project.Loai].AccessAt(project.O)] : [],
            RuleIds.MuaBan => calendar.BoatIsHere && data.BanDo[region.State.BanDo].BenDo is { } pier && (Own?.HasBusinessWithTheBoat() ?? TradesToMake().Any()) ? [pier] : [],
            _ => ResourcesToGather(activity, region),
        };
        // Người chơi nhờ thì làm ngay cạnh họ cũng được, và đóng nhà thì đông tay mới vui.
        bool mayBeClose = activity is RuleIds.PhuDung or RuleIds.MuaBan || IsAskedTo(activity) || Own != null;
        return [.. all.Where(t => !IsTaken(activity, region, t) && (mayBeClose && (Own == null || IsMyLand(region, t) || activity == RuleIds.MuaBan) || !IsNearPlayer(region, t)))];
    }

    /// <summary>Ô này nằm trên đất của mình.</summary>
    private bool IsMyLand(Region region, Tile t) => region == Own?.Home && Own.Plot.Khu.Contains(t);

    /// <summary>Ruộng mình chăm: ruộng riêng, hoặc ruộng của làng với người ở lại giúp. Ruộng hoang ngoài làng thì xa, để người chơi tự tính.</summary>
    private bool IsMyField(Region region, Tile t) => Own != null ? IsMyLand(region, t) && Own.Plot.Ruong.Contains(t) : region != HomeRegion(data, game, regions) || IsVillageLand(region, t);

    /// <summary>Đất làng, chỉ có trên bản đồ có nhà người chơi. Người tự lập không lấy cây cỏ, không nhặt hàng ở đây.</summary>
    private bool IsVillageLand(Region region, Tile t) => region == HomeRegion(data, game, regions) && data.BanChoi.DatLang.Contains(t);

    /// <summary>Công trình còn dở: mỗi cái vài người cùng đóng, mỗi người một chỗ quanh nền.</summary>
    private IEnumerable<Tile> SitesToHammer(Region region) =>
        Around(region, Own == null ? region.State.OfVillage.Where(c => !data.CongTrinh[c.Loai].IsFinished(c.DemDaQua)) : region == Own.Home ? Own.Unfinished() : []);

    /// <summary>Những ô đứng cạnh được quanh các công trình này, trừ công trình đã đủ người đóng.</summary>
    private IEnumerable<Tile> Around(Region region, IEnumerable<TrangThaiCongTrinh> unfinished) =>
        unfinished.Select(c => data.CongTrinh[c.Loai].FootprintAt(c.O).ToArray())
            .Where(site => site.Count(t => IsTaken(RuleIds.PhuDung, region, t)) < MostHammering)
            .SelectMany(site => site).Where(t => Paths.Neighbors(t).Any(region.Map.IsWalkable));

    private IEnumerable<Tile> FishingSpots(Region region) =>
        !WantsFish() || !data.Ca.All(f => CanKeep(f.Mon)) || game.BanChoiList.Count(b => b != me && b.YDinh?.Viec == RuleIds.CauCa) >= MostFishing ? []
        : Tiles(region).Where(t => region.Map.GroundAt(t).Cau && Paths.Neighbors(t).Any(region.Map.IsWalkable));

    private bool WantsFish() => IsAskedTo(RuleIds.CauCa) || (Own?.WantsFish() ?? plans.WantsFish());

    /// <summary>Đang câu: chờ phao, giật cần, còn muốn câu thì thả tiếp, không thì mang cá về.</summary>
    private void Fish()
    {
        Hands.Actions.StepFishing(default);
        if (!Body.CauCa!.IsBiting() || !Chance(PullChance)) return;
        Tile water = Body.CauCa.O;
        Hands.Actions.Start(Hands.Actions.Peek()!.Value);
        me.SoViec++;
        if (Chance(GoOnChance) && WantsFish() && (Body.Tay?.So ?? 0) < help.CarryLimit && Hands.Actions.CanDo(RuleIds.CauCa, water)) Hands.Actions.Start(new Hint(RuleIds.CauCa, water));
        else GiveUp();
    }

    private Tile[] ResourcesToGather(string activity, Region region)
    {
        // Hỏi cần gì một lần cho mỗi loại, vì hỏi lại ở từng ô thì chậm.
        bool asked = IsAskedTo(activity);
        TaiNguyen[] wanted = [.. data.TaiNguyen.Values.Where(r => r.Viec == activity && r.Ra.Keys.All(i => (asked || (Own?.Wants(i) ?? plans.Wants(i))) && StorageFor(i) != null))];
        if (wanted.Length == 0) return [];
        // Chỗ hôm nay không có cua ốc thì không tính, kẻo phần chừa lại lớn hơn cả phần đang có.
        Tile[] spots = [.. Tiles(region).Where(t => region.Map.OriginalResourceAt(t) is { } r && wanted.Contains(r) && (r.MocLai?.Phan == null || region.Map.ResourceAt(t) != null))];
        bool IsFree(Tile t) => region.Map.ResourceAt(t) != null && !IsTaken(activity, region, t);   // chỗ có người đang tới cũng coi như đã lấy
        if (asked) return [.. spots.Where(IsFree)];
        if (region != HomeRegion(data, game, regions)) return Leftover(spots, IsFree);
        // Chỉ phải chừa phần cây cỏ trong làng. Rừng ngoài rìa thì ai lấy cũng được.
        ILookup<bool, Tile> byLand = spots.ToLookup(t => data.BanChoi.DatLang.Contains(t));
        return [.. byLand[false].Where(IsFree), .. Own == null ? Leftover([.. byLand[true]], IsFree) : []];
    }

    private IEnumerable<Tile> FieldsToSow(Region region)
    {
        bool[] kinds = [.. Body.TuiList.Select(s => data.CropFrom(s.Mon)).OfType<Cay>().Where(calendar.IsInSeason).Select(c => c.Ngap).Distinct()];
        bool IsFree(Tile t) => !region.State.RuongList.Exists(c => c.O == t) && !region.State.DongList.Exists(d => d.O == t);
        Tile[] fields = [.. Tiles(region).Where(t => region.Map.GroundAt(t) is { Gieo: true } g && kinds.Contains(g.Ngap) && IsMyField(region, t))];
        return Own != null || IsAskedTo(RuleIds.Gieo) ? fields.Where(IsFree) : kinds.SelectMany(flooded => Leftover([.. fields.Where(t => region.Map.GroundAt(t).Ngap == flooded)], IsFree));
    }

    /// <summary>Phần còn dùng được, rỗng khi chỉ còn lại phần của người chơi.</summary>
    private Tile[] Leftover(Tile[] all, Func<Tile, bool> isFree) =>
        all.Where(isFree).ToArray() is var free && free.Length > Math.Ceiling(all.Length * data.BanChoi.ChuaLai) ? free : [];

    /// <summary>Người chơi đang ở ngay đó, nên việc ở đó là của họ.</summary>
    private bool IsNearPlayer(Region region, Tile t) => (region.State.LangId, region.State.VungId) == (game.NguoiChoi.LangId, game.NguoiChoi.VungId)
        && Distance(t, PlayerTile()) <= data.BanChoi.TranhNguoiChoi;

    /// <summary>Có chỗ để mang tới: kho còn chỗ, hoặc sân phơi cho món còn ướt.</summary>
    private bool CanKeep(string item) => Own != null || (data.Mon[item].Loai == RuleIds.DoUot ? YardSpot(item) != null : StorageFor(item) != null);

    /// <summary>Ôm trên tay được. Đồ nhẹ như hạt giống, đồ cũ rơi ra là của người chơi.</summary>
    private bool IsStorable(string item) => data.Mon[item].Loai != RuleIds.DoNhe;

    /// <summary>
    /// Đống hàng nằm vương ngoài đất, chưa ai nhận, không phải đang phơi, và có chỗ mang về. Hàng trong làng là của làng, hàng trên đất ai
    /// là của người đó; rìa rừng thì ai vừa chặt ở đó người ấy nhặt.
    /// </summary>
    private bool IsLoose(Region region, TrangThaiDong pile) => BelongsToMe(region, pile.O) && region.Map.DriesInto(pile.O, pile.Mon) == null
        && !IsNearPlayer(region, pile.O) && !IsTaken(RuleIds.Nhat, region, pile.O) && CanKeep(pile.Mon);

    private bool BelongsToMe(Region region, Tile t) => IsMyLand(region, t) || !game.IsOnPlot(data, region.State, t)
        && (me.IsHelping || region != HomeRegion(data, game, regions) || !IsVillageLand(region, t));

    /// <summary>Một ô sân phơi hợp với món này, ô chưa có gì trước.</summary>
    private (Region Region, Tile Tile)? YardSpot(string item)
    {
        foreach (Region region in VillageRegions())
            if (Tiles(region).Where(t => region.Map.DriesInto(t, item) != null).ToArray() is { Length: > 0 } yard)
                return (region, yard.MinBy(t => (region.State.DongList.Exists(d => d.O == t) || IsTaken(RuleIds.Phoi, region, t), t.Y, t.X)));
        return null;
    }

    // ---- Mua bán ----

    /// <summary>Người giúp làng: bán phần làng không cần, rồi mua hạt giống và vật liệu còn thiếu. Con giống thì để người chơi chọn.</summary>
    private IEnumerable<ICommand> TradesToMake()
    {
        Thuyen boat = data.Thuyen;
        foreach (string item in boat.ThuMua.Keys)
            if (game.Xu < data.BanChoi.DuXu && plans.Surplus(item) / boat.LoThuMua * boat.LoThuMua is > 0 and var amount) yield return new SellGoods(item, amount);
        foreach (Cay crop in data.Cay.Values.Where(calendar.IsSeedOnSale))
            if (boat.Ban.TryGetValue(crop.Hat, out int price) && CanPay(price * boat.LoBan, 0) && Body.TuiList.Where(s => s.Mon == crop.Hat).Sum(s => s.So) < 2 * boat.LoBan && NeedsSeeds(crop))
                yield return new BuyItem(crop.Hat, boat.LoBan);
        foreach (string item in plans.Next().SelectMany(p => p.ChiPhi.Keys).Distinct())
            if (boat.Ban.TryGetValue(item, out int price) && plans.Wants(item) && CanPay(price * boat.LotOf(data.Mon[item]), data.BanChoi.ChuaXu) && Here.Stock.RoomFor(item) >= boat.LotOf(data.Mon[item]))
                yield return new BuyItem(item, boat.LotOf(data.Mon[item]));
    }

    private bool CanPay(int xu, int keep) => xu + keep <= game.Xu;

    /// <summary>Hạt mọi người đang có chưa đủ gieo kín ruộng loại này.</summary>
    private bool NeedsSeeds(Cay crop)
    {
        int seeds = game.BanChoiList.Where(b => data.BanChoi.PlotOf(b.Id) == null).Append(null).Sum(b => (b?.Than ?? game.NguoiChoi).TuiList.Where(s => data.CropFrom(s.Mon) is { } other && other.Ngap == crop.Ngap && other.Mua.Intersect(crop.Mua).Any()).Sum(s => s.So));
        return regions.Sum(r => Tiles(r).Count(t => r.Map.GroundAt(t) is { Gieo: true } g && g.Ngap == crop.Ngap && !game.IsOnPlot(data, r.State, t))) > seeds;
    }

    /// <summary>Đứng ở bến: làm từng việc mua bán cho tới khi không còn gì cần.</summary>
    private bool TradeHere()
    {
        if (Own != null) return calendar.BoatIsHere && Own.Trade(Hands.Bag);
        bool traded = false;
        int earned = 0, spent = 0;
        while (TradesToMake().FirstOrDefault(c => Hands.Actions.CheckTrade(c) == Result.OK) is { } command)
        {
            int before = game.Xu;
            Hands.Actions.Trade(command);
            earned += Math.Max(0, game.Xu - before);
            spent += Math.Max(0, before - game.Xu);
            traded = true;
        }
        if (traded) events.Add(new CompanionTraded(me.Id, earned, spent, ForVillage: true));
        return traded;
    }

    private TrangThaiDong? LoosePile(string item, Tile around, int within) => Here.State.DongList
        .Where(d => d.Mon == item && Distance(d.O, around) <= within && BelongsToMe(Here, d.O) && !IsTaken(RuleIds.Nhat, Here, d.O)).MinBy(d => (Distance(d.O, around), d.Id));

    private (Region Region, Tile Tile)? StorageFor(string item)
    {
        if (Own != null) return (Own.Home, Own.Plot.Kho);
        foreach (Region region in VillageRegions())
            if (region.Storage.Accepting(item).Where(s => region.Storage.RoomToPromise(s) > 0).Select(s => region.Storage.UnloadingSpot(s.Id)).ToArray() is { Length: > 0 } doors)
                return (region, doors.MinBy(t => (Distance(t, region == Here ? Standing : ArrivalIn(region)), t.Y, t.X)));
        return null;
    }

    /// <summary>Người khác đã định làm đúng việc này ở đây. Cửa kho thì ai tới cũng được.</summary>
    private bool IsTaken(string activity, Region region, Tile t) =>
        game.BanChoiList.Exists(b => b != me && b.YDinh is { } plan && plan.Viec == activity && plan.VungId == region.State.VungId && plan.O == t);

    /// <summary>Có người đứng đó hoặc đang tới đó chơi, nên tìm chỗ khác cho khỏi chồng lên nhau.</summary>
    private bool IsOccupied(Region region, Tile t) => game.BanChoiList.Exists(b => b != me && (b.YDinh is { } plan
        ? plan.O == t && plan.VungId == region.State.VungId
        : b.Than.VungId == region.State.VungId && (int)b.Than.X == t.X && (int)b.Than.Y == t.Y));

    // ---- Đi tới nơi và làm ----

    private void Pursue(YDinh plan)
    {
        if (plan.Buoc >= data.BanChoi.GiayKet * data.CanBang.BuocMoiGiay)
        {
            Report(CompanionProblem.DI_MAI_KHONG_TOI, plan.Viec, plan.O);
            GiveUp();
            return;
        }
        me.YDinh = plan with { Buoc = plan.Buoc + 1 };
        bool here = plan.VungId == Here.State.VungId;
        // Việc thì đứng cạnh rồi quay mặt vào, dạo chơi và sang vùng khác thì bước hẳn vào ô.
        int stopAt = here && !RuleIds.CompanionPastimes.Contains(plan.Viec) ? 1 : 0;
        Tile goal = here ? plan.O : ExitTo(plan.VungId);
        // Cây mọc lại, hoặc có nhà vừa đặt đúng chỗ định ra đứng chơi: thôi, chọn chỗ khác.
        if (here && stopAt == 0 && !Here.Map.IsWalkable(goal))
        {
            GiveUp();
            return;
        }

        for (bool turned = false; ; turned = true)
        {
            if (me.OToi is { } next && Here.Map.IsWalkable(next))
            {
                if (StepTowards(next)) return;
                me.OToi = null;
            }
            // Vừa tới một ô thì chọn ngay ô kế, để không khựng lại ở mỗi ô.
            if (turned) return;
            int left = StepsFrom(Standing, goal);
            if (left < 0)
            {
                // Góc nhà bị vây kín thì đóng góc khác.
                if (plan.Viec != RuleIds.PhuDung) Report(CompanionProblem.KHONG_CO_DUONG, plan.Viec, goal);
                GiveUp();
                return;
            }
            if (left <= stopAt && here)
            {
                Arrive(plan);
                return;
            }
            me.OToi = left == 0 ? goal : NextTile(goal, left, stopAt);
        }
    }

    /// <summary>Đi một bước về phía tâm một ô kề, sang luôn vùng bên nếu giẫm lên lối đi.</summary>
    /// <returns>False nếu đã đứng ở tâm ô đó.</returns>
    private bool StepTowards(Tile t)
    {
        double close = data.CanBang.NguoiChoi.TocDo / data.CanBang.BuocMoiGiay;
        double dx = t.X + 0.5 - Body.X, dy = t.Y + 0.5 - Body.Y;
        MoveInput move = new(Math.Abs(dx) < close ? 0 : Math.Sign(dx), Math.Abs(dy) < close ? 0 : Math.Sign(dy));
        if (move == default) return false;
        Hands.Movement.Step(move);
        if (Here.Ways.OpenAt(Standing) is { } exit) PutAt(Find(regions, Body.LangId, exit.Vung), exit.Toi);
        return true;
    }

    /// <summary>Ô kế tiếp trên đường ngắn nhất: đi chéo được thì cắt góc như người bấm hai phím, không thì giữ hướng đang đi.</summary>
    private Tile NextTile(Tile goal, int left, int stopAt)
    {
        Tile from = Standing;
        Tile[] closer = [.. Paths.Neighbors(from).Where(t => StepsFrom(t, goal) == left - 1)];
        if (left - 2 >= stopAt && closer.Length == 2 && (closer[0].X != closer[1].X && closer[0].Y != closer[1].Y))
        {
            Tile corner = new(closer[0].X + closer[1].X - from.X, closer[0].Y + closer[1].Y - from.Y);
            if (StepsFrom(corner, goal) == left - 2) return corner;
        }
        Tile ahead = Hands.Movement.FacedTile();
        return closer.Contains(ahead) ? ahead : closer[0];
    }

    private void Arrive(YDinh plan)
    {
        if (RuleIds.CompanionPastimes.Contains(plan.Viec))
        {
            if (plan.Viec == RuleIds.TimBan && Here.State.VungId == game.NguoiChoi.VungId) Face(PlayerTile());
            else Body.Huong = Huong.Xuong;
            me.YDinh = null;
            me.Cho = Seconds(ShortestStay, LongestStay);
            return;
        }
        Face(plan.O);
        if (plan.Viec is RuleIds.DungNha or RuleIds.MuaBan)
        {
            if (plan.Viec == RuleIds.DungNha ? BuildAt(plan.O) : TradeHere()) me.SoViec++;
            me.YDinh = null;
            me.Cho = Seconds(1, 2);
            return;
        }
        if (plan.Viec == RuleIds.PhuDung || Own != null && plan.Viec is RuleIds.CatKho or RuleIds.ChoAn && IsMyLand(Here, plan.O))
        {
            // Giữ ý định trong lúc làm, để phần hình biết là đang làm chứ không phải đứng nghỉ.
            me.Cho = Seconds(data.BanChoi.GiayLam[plan.Viec], data.BanChoi.GiayLam[plan.Viec]);
            return;
        }
        if (Hands.Actions.CanDo(plan.Viec, plan.O))
        {
            Hands.Actions.Start(new Hint(plan.Viec, plan.O));
            if (IsWork(plan.Viec)) me.SoViec++;
            return;
        }
        // Người khác làm mất trước thì thôi, nghĩ việc khác. Đích còn nguyên mà không làm được mới là chỗ cần xem lại.
        if (IsWork(plan.Viec) && PlacesIn(plan.Viec, Here).Contains(plan.O)) Report(CompanionProblem.TOI_NOI_KHONG_LAM_DUOC, plan.Viec, plan.O);
        GiveUp();
    }

    private bool BuildAt(Tile access)
    {
        if (Own!.ReadyToBuild() is not { } project || data.CongTrinh[project.Loai].AccessAt(project.O) != access) return false;
        Own.Build(project);
        makeWay(Here);
        return true;
    }

    /// <summary>Làm xong một việc không qua phím E. Kiểm lại từ đầu, vì mọi thứ có thể đã đổi trong lúc làm.</summary>
    private void FinishByHand(YDinh done)
    {
        switch (done.Viec)
        {
            case RuleIds.CatKho when Body.Tay is { } hand:
                Body.Tay = null;
                Own!.Store(hand);
                break;
            case RuleIds.ChoAn:
                Own!.Feed(done.O);
                break;
            case RuleIds.PhuDung when Here.Map.BuildingOn(done.O) is { } site && !data.CongTrinh[site.Loai].IsFinished(site.DemDaQua):
                Here.Buildings.Hammer(site);
                if (data.CongTrinh[site.Loai].IsFinished(site.DemDaQua)) events.Add(new CompanionFinished(me.Id, site.Id, site.Loai, site.Chu, HelpersAt(site)));
                break;
        }
        me.SoViec++;
        AfterWork();
    }

    /// <summary>Những người đang cùng đóng công trình này, kể cả mình.</summary>
    private string[] HelpersAt(TrangThaiCongTrinh site) => [.. game.BanChoiList.Where(b => b.YDinh is { Viec: RuleIds.PhuDung } plan && plan.VungId == Here.State.VungId
        && data.CongTrinh[site.Loai].FootprintAt(site.O).Contains(plan.O)).Select(b => b.Id)];

    /// <summary>Quay mặt về phía một ô, theo trục xa hơn.</summary>
    private void Face(Tile t)
    {
        double dx = t.X + 0.5 - Body.X, dy = t.Y + 0.5 - Body.Y;
        if (t == Standing) return;
        Body.Huong = Math.Abs(dx) > Math.Abs(dy) ? dx > 0 ? Huong.Phai : Huong.Trai : dy > 0 ? Huong.Xuong : Huong.Len;
    }

    private void GiveUp()
    {
        (me.YDinh, me.OToi) = (null, null);
        Think();
    }

    private void Plan(string activity, Region region, Tile t) => (me.YDinh, me.OToi) = (new YDinh(activity, region.State.VungId, t, Buoc: 0), null);

    private void Think() => me.Cho = Seconds(_def.GiayNghi[0], _def.GiayNghi[1]);

    private void Report(CompanionProblem problem, string activity, Tile goal) =>
        events.Add(new CompanionStuck(me.Id, problem, activity, Here.State.VungId, Standing, goal));

    private void PutAt(Region region, Tile t)
    {
        Here = region;
        (Body.LangId, Body.VungId, Body.X, Body.Y) = (region.State.LangId, region.State.VungId, t.X + 0.5, t.Y + 0.5);
        me.OToi = null;
    }

    // ---- Nhìn quanh ----

    private static bool IsWork(string activity) => activity is not (RuleIds.CatKho or RuleIds.Phoi) && !RuleIds.CompanionPastimes.Contains(activity);

    private int StepsFrom(Tile t, Tile goal)
    {
        if (_knownFor != (Here, Here.Map.WalkVersion, goal))
        {
            _knownFor = (Here, Here.Map.WalkVersion, goal);
            _steps = Paths.StepsTo(goal, Here.Map.Cols, Here.Map.Rows, Here.Map.IsWalkable);
        }
        return Here.Map.Contains(t) ? _steps[t.X, t.Y] : -1;
    }

    /// <summary>Các vùng đi tới được ngay, vùng đang đứng trước.</summary>
    private IEnumerable<Region> VillageRegions() =>
        [Here, .. Here.Ways.Open.Select(way => Find(regions, Here.State.LangId, way.Vung)).Distinct()];

    private Tile ExitTo(string region) => data.BanDo[Here.State.BanDo].LoiDi.First(way => way.Vung == region).O;

    private Tile ArrivalIn(Region region) => data.BanDo[Here.State.BanDo].LoiDi.First(way => way.Vung == region.State.VungId).Toi;

    private Tile PlayerTile() => new((int)game.NguoiChoi.X, (int)game.NguoiChoi.Y);

    private static IEnumerable<Tile> Tiles(Region region) => new TileSize(region.Map.Cols, region.Map.Rows).TilesFrom(new Tile(0, 0));

    private static Region Find(IReadOnlyList<Region> regions, string village, string region) =>
        regions.First(r => (r.State.LangId, r.State.VungId) == (village, region));

    /// <summary>Vùng có nhà người chơi.</summary>
    private static Region HomeRegion(GameData data, GameState game, IReadOnlyList<Region> regions) =>
        regions.First(r => r.State.LangId == game.NguoiChoi.LangId && data.HasBed(data.BanDo[r.State.BanDo]));

    private static int Distance(Tile a, Tile b) => Math.Max(Math.Abs(a.X - b.X), Math.Abs(a.Y - b.Y));

    // ---- Chọn bừa, nhưng cùng bản lưu thì luôn ra cùng kết quả ----

    /// <summary>Số kế tiếp từ 0 tới dưới 1, theo dãy xorshift.</summary>
    private double Next()
    {
        uint x = me.Hat;
        x ^= x << 13;
        x ^= x >> 17;
        x ^= x << 5;
        me.Hat = x;
        return x / (uint.MaxValue + 1.0);
    }

    private bool Chance(double chance) => Next() < chance;

    private T Pick<T>(IReadOnlyList<T> from) => from[(int)(Next() * from.Count)];

    private int Seconds(double least, double most) => (int)((least + Next() * (most - least)) * data.CanBang.BuocMoiGiay);

    private string PickWeighted(IReadOnlyList<string> activities)
    {
        double left = Next() * activities.Sum(a => _def.Thich.GetValueOrDefault(a, 1));
        foreach (string a in activities)
            if ((left -= _def.Thich.GetValueOrDefault(a, 1)) < 0) return a;
        return activities[^1];
    }
}
