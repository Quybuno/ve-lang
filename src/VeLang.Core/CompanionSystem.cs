using VeLang.Data;

namespace VeLang.Core;

/// <summary>
/// Một người chơi máy trong bản cùng chơi thử. Đi bằng <see cref="MovementSystem"/> và làm việc bằng <see cref="ActionSystem"/>
/// như người chơi, nên chỗ nào người chơi kẹt thì họ cũng kẹt, và lúc đó báo bằng <see cref="CompanionStuck"/>.
/// Họ kiếm gỗ, cắt cỏ, đào đất, tưới, gặt rồi cất kho. Dựng nhà, mua bán, dọn nền hoang, gieo hạt và đi ngủ là phần của người chơi.
/// </summary>
internal sealed class CompanionSystem(
    GameData data, GameState game, TrangThaiBanChoi me, CalendarSystem calendar, HelpSystem help, IReadOnlyList<Region> regions, List<IGameEvent> events)
{
    /// <summary>Chọn bừa một trong chừng này chỗ gần nhất, để không phải ai cũng nhắm đúng một chỗ.</summary>
    private const int NearestChoices = 3;

    /// <summary>Đang gom dở một món thì gom tiếp những thứ cùng loại trong khoảng này.</summary>
    private const int CloseBy = 6;

    /// <summary>Đứng cách người chơi mấy ô khi tới xem, và ngồi quanh chỗ nghỉ rộng mấy ô.</summary>
    private const int CompanyDistance = 3;

    /// <summary>Đi dạo thì sang vùng khác, ghé một chỗ đáng xem thay vì một ô bất kỳ; cất hàng xong thì quay lại gánh tiếp.</summary>
    private const double OtherRegionChance = 0.15, SightChance = 0.6, BackForMoreChance = 0.7;

    /// <summary>Xem hoặc nghỉ ở một chỗ từ mấy tới mấy giây.</summary>
    private const double ShortestStay = 4, LongestStay = 16;

    /// <summary>Phần đầu của ngày để làm việc, sau đó chỉ còn chơi và làm nốt.</summary>
    private const double WorkingPartOfDay = 0.6;

    private readonly NguoiBanChoi _def = data.BanChoi.Nguoi.First(n => n.Id == me.Id);
    private readonly Dictionary<Region, Hands> _hands = [];
    private readonly List<IGameEvent> _mine = [];

    // Đường đã tính, suy lại được nên không lưu.
    private (Region? Region, int Version, Tile Goal) _knownFor;
    private int[,] _steps = new int[0, 0];

    public Region Here { get; private set; } = Find(regions, me.Than.LangId, me.Than.VungId);

    private TrangThaiNguoiChoi Body => me.Than;
    private Hands Hands => _hands.TryGetValue(Here, out Hands? hands) ? hands
        : _hands[Here] = new Hands(data, game, Here, Body, calendar, help, regions, _mine);
    /// <summary>Việc trong ngày chia ra tới chiều, không làm hết một lèo lúc sáng sớm rồi để người chơi thức dậy đã thấy đủ hàng.</summary>
    private bool HasWorkLeft => me.SoViec < Math.Ceiling(_def.SoViec * Math.Min(1, game.BuocTrongNgay / (data.CanBang.BuocMoiNgay * WorkingPartOfDay)));

    private Tile Standing => Hands.Movement.StandingTile();

    public void Step()
    {
        if (Hands.Actions.IsBusy)
        {
            Hands.Actions.Step();
            if (!Hands.Actions.IsBusy) AfterWork();
        }
        else if (me.Cho > 0) me.Cho--;
        else if (me.YDinh == null) Decide();
        else Pursue(me.YDinh);

        foreach (IGameEvent e in _mine) events.Add(new CompanionDid(me.Id, Here.State.VungId, e));
        _mine.Clear();
    }

    /// <summary>Hết ngày thì bỏ việc đang dở. Hàng trên tay giữ qua đêm như người chơi.</summary>
    public void Night()
    {
        Body.DangLam = null;
        (me.YDinh, me.OToi, me.SoViec) = (null, null, 0);
    }

    /// <summary>Sáng ra đứng quanh nhà người chơi, rồi tản đi dần chứ không đi cùng một lúc.</summary>
    public void Morning(Region home, Tile place)
    {
        PutAt(home, place);
        me.Cho = Seconds(1, 10);
    }

    /// <summary>Công trình vừa đặt lên chỗ đang đứng, hoặc vây kín lối ra: bước sang ô trống gần nhất.</summary>
    public void MakeWay()
    {
        me.OToi = null;
        int[,] fromEntrance = Paths.StepsTo(data.BanDo[Here.State.BanDo].LoiVao, Here.Map.Cols, Here.Map.Rows, Here.Map.IsWalkable);
        bool CanStand(Tile t) => Here.Map.IsWalkable(t) && fromEntrance[t.X, t.Y] >= 0;
        if (Hands.Movement.TouchedTiles().All(CanStand)) return;
        Body.DangLam = null;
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
        List<string> open = [.. _def.Thich.Keys.Where(a => HasWorkLeft || RuleIds.CompanionPastimes.Contains(a))];
        while (open.Count > 0)
        {
            string activity = PickWeighted(open);
            if (PlaceFor(activity) is { } place)
            {
                Plan(activity, place.Region, place.Tile);
                return;
            }
            open.Remove(activity);
        }
        Think();
    }

    /// <summary>Tay đang ôm hàng: gần đó còn cùng món thì nhặt cho đầy, không thì mang về kho. Hết chỗ cất thì đặt xuống.</summary>
    private void CarryOn(SoHang hand)
    {
        if (hand.So < help.CarryLimit && LoosePile(hand.Mon, Standing, CloseBy) is { } pile) Plan(RuleIds.Nhat, Here, pile.O);
        else if (StorageFor(hand.Mon) is { } storage) Plan(RuleIds.CatKho, storage.Region, storage.Tile);
        else
        {
            Report(CompanionProblem.KHONG_CO_CHO_CAT, RuleIds.CatKho, Standing);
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
        if (done.Viec == RuleIds.CatKho && Body.Tay == null && Chance(BackForMoreChance)) PickUpNear(Standing, within: int.MaxValue);
        else if (IsWork(done.Viec) && done.Viec != RuleIds.Tuoi)
        {
            bool more = HasWorkLeft && Here.State.DongList.Where(d => IsStorable(d.Mon) && Distance(d.O, done.O) <= data.CanBang.BanKinhGopDong).Sum(d => d.So) < help.CarryLimit;
            if (more && PlacesIn(done.Viec, Here).Where(t => Distance(t, done.O) <= CloseBy).ToArray() is { Length: > 0 } next)
                Plan(done.Viec, Here, next.MinBy(t => (Distance(t, done.O), t.Y, t.X)));
            else PickUpNear(done.O, CloseBy);
        }
        if (me.YDinh == null) Think();
        else me.Cho = Seconds(0.1, 0.5);
    }

    private void PickUpNear(Tile around, int within)
    {
        if (Here.State.DongList.Where(d => IsStorable(d.Mon) && Distance(d.O, around) <= within && !IsNearPlayer(Here, d.O) && !IsTaken(RuleIds.Nhat, Here, d.O) && StorageFor(d.Mon) != null)
            .MinBy(d => (Distance(d.O, around), d.Id)) is { } pile) Plan(RuleIds.Nhat, Here, pile.O);
    }

    private (Region Region, Tile Tile)? PlaceFor(string activity)
    {
        if (IsWork(activity))
        {
            foreach (Region region in VillageRegions())
            {
                Tile[] near = [.. PlacesIn(activity, region).OrderBy(t => Distance(t, region == Here ? Standing : ArrivalIn(region))).ThenBy(t => t.Y).ThenBy(t => t.X).Take(NearestChoices)];
                if (near.Length > 0) return (region, Pick(near));
            }
            return null;
        }

        Region where = activity == RuleIds.TimBan ? Find(regions, game.NguoiChoi.LangId, game.NguoiChoi.VungId)
            : activity == RuleIds.DiDao && Chance(OtherRegionChance) ? VillageRegions().Last() : Here;
        BanDo map = data.BanDo[where.State.BanDo];
        // Chỉ dạo tới chỗ có đường đi, để lời báo kẹt chỉ nói về những việc đáng ra phải làm được.
        int[,] reached = Paths.StepsTo(where == Here ? Standing : ArrivalIn(where), where.Map.Cols, where.Map.Rows, where.Map.IsWalkable);
        HashSet<Tile> exits = [.. map.LoiDi.Select(way => way.O)];
        Tile[] free = [.. Tiles(where).Where(t => where.Map.IsWalkable(t) && reached[t.X, t.Y] >= 0 && !exits.Contains(t) && !IsOccupied(where, t))];
        Tile[] spots = activity switch
        {
            RuleIds.TimBan => [.. free.Where(t => Distance(t, PlayerTile()) is >= 2 and <= CompanyDistance)],
            RuleIds.NgoiChoi => [.. free.Where(t => Distance(t, map.DiemNghi) <= CompanyDistance)],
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

    /// <summary>
    /// Các ô còn làm được việc này, đã chừa phần cho người chơi: một phần của mỗi thứ, và mọi thứ quanh chỗ họ đứng.
    /// </summary>
    private Tile[] PlacesIn(string activity, Region region)
    {
        Tile[] all;
        int total;
        if (activity == RuleIds.Tuoi)
        {
            TrangThaiRuong[] thirsty = [.. region.State.RuongList.Where(c => c.Lon < data.Cay[c.Cay].SoDemChin && !data.Cay[c.Cay].Ngap)];
            if (calendar.IsRaining) return [];
            (all, total) = ([.. thirsty.Where(c => !c.DaTuoi).Select(c => c.O)], thirsty.Length);
        }
        else if (activity == RuleIds.Gat)
        {
            TrangThaiRuong[] ripe = [.. region.State.RuongList.Where(c => c.Lon >= data.Cay[c.Cay].SoDemChin && data.Cay[c.Cay].Ra.Keys.All(IsWanted))];
            (all, total) = ([.. ripe.Select(c => c.O)], Tiles(region).Count(t => region.Map.GroundAt(t) is { Gieo: true, Ngap: false }));
        }
        else
        {
            Tile[] original = [.. Tiles(region).Where(t => region.Map.OriginalResourceAt(t) is { } r && r.Viec == activity && r.Ra.Keys.All(IsWanted))];
            (all, total) = ([.. original.Where(t => region.Map.ResourceAt(t) != null)], original.Length);
        }
        if (all.Length <= Math.Ceiling(total * data.BanChoi.ChuaLai)) return [];
        return [.. all.Where(t => !IsTaken(activity, region, t) && !IsNearPlayer(region, t))];
    }

    /// <summary>Người chơi đang ở ngay đó, nên việc ở đó là của họ.</summary>
    private bool IsNearPlayer(Region region, Tile t) => (region.State.LangId, region.State.VungId) == (game.NguoiChoi.LangId, game.NguoiChoi.VungId)
        && Distance(t, PlayerTile()) <= data.BanChoi.TranhNguoiChoi;

    /// <summary>Món cất được và làng còn cần.</summary>
    private bool IsWanted(string item) => IsStorable(item) && Here.Stock.InStock(item) < data.BanChoi.GiuToiDa && StorageFor(item) != null;

    /// <summary>Đồ nhẹ như hạt giống, đồ cũ là của người chơi; đồ ướt cần sân phơi. Cả hai đều để lại.</summary>
    private bool IsStorable(string item) => data.Mon[item].Loai is not (RuleIds.DoNhe or RuleIds.DoUot);

    private TrangThaiDong? LoosePile(string item, Tile around, int within) => Here.State.DongList
        .Where(d => d.Mon == item && Distance(d.O, around) <= within && !IsTaken(RuleIds.Nhat, Here, d.O)).MinBy(d => (Distance(d.O, around), d.Id));

    private (Region Region, Tile Tile)? StorageFor(string item)
    {
        foreach (Region region in VillageRegions())
            if (region.Storage.Accepting(item).Where(s => region.Storage.RoomToPromise(s) > 0).Select(s => region.Storage.DoorOf(s.Id)).ToArray() is { Length: > 0 } doors)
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
                Report(CompanionProblem.KHONG_CO_DUONG, plan.Viec, goal);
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
        if (data.BanDo[Here.State.BanDo].LoiDi.FirstOrDefault(way => way.O == Standing) is { } exit) PutAt(Find(regions, Body.LangId, exit.Vung), exit.Toi);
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

    private static bool IsWork(string activity) => activity is not (RuleIds.Nhat or RuleIds.CatKho) && !RuleIds.CompanionPastimes.Contains(activity);

    private int StepsFrom(Tile t, Tile goal)
    {
        if (_knownFor != (Here, Here.Map.Version, goal))
        {
            _knownFor = (Here, Here.Map.Version, goal);
            _steps = Paths.StepsTo(goal, Here.Map.Cols, Here.Map.Rows, Here.Map.IsWalkable);
        }
        return Here.Map.Contains(t) ? _steps[t.X, t.Y] : -1;
    }

    /// <summary>Các vùng đi tới được ngay, vùng đang đứng trước.</summary>
    private IEnumerable<Region> VillageRegions() =>
        [Here, .. data.BanDo[Here.State.BanDo].LoiDi.Select(way => Find(regions, Here.State.LangId, way.Vung)).Distinct()];

    private Tile ExitTo(string region) => data.BanDo[Here.State.BanDo].LoiDi.First(way => way.Vung == region).O;

    private Tile ArrivalIn(Region region) => data.BanDo[Here.State.BanDo].LoiDi.First(way => way.Vung == region.State.VungId).Toi;

    private Tile PlayerTile() => new((int)game.NguoiChoi.X, (int)game.NguoiChoi.Y);

    private static IEnumerable<Tile> Tiles(Region region) => new TileSize(region.Map.Cols, region.Map.Rows).TilesFrom(new Tile(0, 0));

    private static Region Find(IReadOnlyList<Region> regions, string village, string region) =>
        regions.First(r => (r.State.LangId, r.State.VungId) == (village, region));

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
        double left = Next() * activities.Sum(a => _def.Thich[a]);
        foreach (string a in activities)
            if ((left -= _def.Thich[a]) < 0) return a;
        return activities[^1];
    }
}
