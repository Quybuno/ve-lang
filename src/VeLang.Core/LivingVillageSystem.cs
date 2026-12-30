using VeLang.Data;

namespace VeLang.Core;

/// <summary>Buổi giúp mà người trước mặt đang mời, hoặc đang giúp dở.</summary>
/// <param name="Active">Đang giúp người này.</param>
/// <param name="CanAccept">Nhận được ngay: chưa giúp ai dở, và hôm nay chưa giúp người này.</param>
public sealed record ShiftNow(IReadOnlyList<string> Actions, int Needed, int Done, bool Active, bool CanAccept);

/// <summary>
/// Làng tự sống: ba hộ còn ở lều ngoài đầm, giỏ hàng trước cửa, người này sang lấy hàng của người kia, buổi giúp đổi thẻ công,
/// tay nghề của người chơi và chuyện trong ngày. Mục 6 của MILESTONE_6_PLAN.md.
/// </summary>
internal sealed class LivingVillageSystem(
    GameData data, GameState game, TimeSystem time, CalendarSystem calendar, FriendshipSystem friends, IReadOnlyList<Region> regions, List<IGameEvent> events)
{
    /// <summary>Kho đổ hàng gánh tới, và nơi kể chuyện buổi tối.</summary>
    private const int TellingRadius = 4;

    private ChiSoLangSong Rules => data.CanBang.LangSong!;
    private TrangThaiLangSong State => game.LangSong!;

    public bool IsOn => data.CanBang.LangSong != null;

    /// <summary>Số sự kiện đã đọc để đếm việc.</summary>
    private int _seen;

    // ---- Người ----

    /// <summary>Người còn ở lều và đang đứng ở ô này, không phải đang ở trong lều.</summary>
    public TrangThaiTro? CamperAt(TrangThaiVung region, Tile t) =>
        !IsOn ? null : State.TroList.Find(c => RegionOfCamp(c.Loai)?.State == region && (c.O == t || c.OToi == t) && !IsInside(c));

    public bool IsInside(TrangThaiTro camper) => Doing(camper.Loai) == RuleIds.ONha && camper.O == HutDoor(camper.Loai);

    // Chỗ lều ghi sẵn trên bản đồ nên nhớ lại được, khỏi tìm mỗi bước.
    private readonly Dictionary<string, (Region Region, LeuCoSan Hut)?> _camps = [];

    private (Region Region, LeuCoSan Hut)? Camp(string person)
    {
        if (!_camps.TryGetValue(person, out (Region, LeuCoSan)? camp))
        {
            camp = null;
            foreach (Region region in regions)
                if (HutOf(region, person) is { } hut)
                {
                    camp = (region, hut);
                    break;
                }
            // Lúc đang dựng ván thì các vùng có thể chưa đủ, chưa thấy thì chưa nhớ.
            if (camp != null) _camps[person] = camp;
        }
        return camp;
    }

    private Region? RegionOfCamp(string person) => Camp(person)?.Region;

    private LeuCoSan? HutOf(Region region, string person) => data.BanDo[region.State.BanDo].Leu.FirstOrDefault(l => l.Nguoi.Contains(person));

    private LeuCoSan Hut(string person) => Camp(person)!.Value.Hut;

    private Tile HutDoor(string person) => Hut(person).O with { X = Hut(person).O.X + 1, Y = Hut(person).O.Y + 2 };

    private bool LivesInVillage(string person) => game.VungList.Exists(r => r.DanLangList.Exists(v => v.Loai == person));

    /// <summary>Ai đang có mặt: ở trong làng hoặc ở lều.</summary>
    public bool IsPresent(string person) => LivesInVillage(person) || State.TroList.Exists(c => c.Loai == person);

    /// <summary>Vùng và ô đặt giỏ của người này. Null nếu họ chưa có mặt.</summary>
    public (Region Region, Tile Tile)? BasketOf(string person)
    {
        if (!IsOn || data.DanLang[person].GioHang == null) return null;
        if (State.TroList.Exists(c => c.Loai == person))
            return (RegionOfCamp(person)!, Hut(person).O with { X = Hut(person).O.X + 2, Y = Hut(person).O.Y + 2 });
        foreach (Region region in regions)
        {
            if (region.State.DanLangList.Find(v => v.Loai == person) is not { } villager) continue;
            TrangThaiCongTrinh house = region.State.CongTrinhList.Find(c => c.Id == villager.Nha)!;
            Tile door = data.CongTrinh[house.Loai].DoorAt(house.O);
            foreach (Tile t in (Tile[])[door with { X = door.X + 1 }, door with { X = door.X - 1 }])
                if (region.Map.IsWalkable(t)) return (region, t);
            return (region, door);
        }
        return null;
    }

    /// <summary>Người có giỏ ở ô này.</summary>
    public string? BasketAt(TrangThaiVung region, Tile t) => !IsOn ? null
        : data.DanLang.Keys.FirstOrDefault(person => BasketOf(person) is var (at, tile) && at.State == region && tile == t);

    public int InBasket(string person, string item) => State.GioList.Find(g => g.Nguoi == person && g.Mon == item)?.So ?? 0;

    public void TakeFromBasket(string person, string item, int amount)
    {
        int index = State.GioList.FindIndex(g => g.Nguoi == person && g.Mon == item);
        HangGio entry = State.GioList[index];
        if (entry.So == amount) State.GioList.RemoveAt(index);
        else State.GioList[index] = entry with { So = entry.So - amount };
    }

    /// <summary>Hôm nay người này còn thiếu chừng này món đang cần.</summary>
    public int Lacking(string person, string item) =>
        State.CoDuList.Contains(person) ? 0 : data.DanLang[person].GioHang?.Can.GetValueOrDefault(item) ?? 0;

    public void Supplied(string person)
    {
        if (!State.CoDuList.Contains(person)) State.CoDuList.Add(person);
    }

    // ---- Sang nhà nhau ----

    private bool ErrandPending(string person) => data.DanLang[person].GioHang is { } basket && basket.Can.Count > 0
        && !State.DaSangList.Contains(person) && !State.CoDuList.Contains(person);

    private ClockTime ErrandTime(string person) => data.DanLang[person].GioHang!.GioLay!.Value;

    private string? SupplierOf(string person) => data.DanLang[person].GioHang!.Can is var need
        ? data.DanLang.Keys.FirstOrDefault(other => other != person && need.All(n => InBasket(other, n.Key) >= n.Value) && BasketOf(other) != null)
        : null;

    /// <summary>Ô người này phải tới để lấy món mình cần, từ giờ đi lấy của họ và chưa tới giờ về nhà.</summary>
    public Tile? ErrandGoal(string person, TrangThaiVung region) =>
        IsOn && ErrandPending(person) && time.Now >= ErrandTime(person) && Doing(person) != RuleIds.ONha && SupplierOf(person) is { } from && BasketOf(from) is var (at, tile) && at.State == region
            ? tile : null;

    /// <summary>Đã tới giỏ của người có món mình cần thì lấy.</summary>
    public void Arrive(string person, TrangThaiVung region, Tile t)
    {
        if (ErrandGoal(person, region) == t) Fetch(person);
    }

    private void Fetch(string person)
    {
        if (SupplierOf(person) is { } from)
        {
            foreach ((string item, int amount) in data.DanLang[person].GioHang!.Can)
            {
                TakeFromBasket(from, item, amount);
                events.Add(new BasketTaken(from, person, item, amount));
            }
            Supplied(person);
        }
        State.DaSangList.Add(person);
    }

    // ---- Người ở lều đi lại ----

    private string Doing(string person) => data.DanLang[person].DoingAt(time.Now, calendar.IsRaining);

    public void Step()
    {
        if (!IsOn) return;
        foreach (TrangThaiTro camper in State.TroList)
        {
            Region region = RegionOfCamp(camper.Loai)!;
            // Đứng yên thì thỉnh thoảng mới nghĩ lại xem đi đâu, cho nhẹ máy.
            if (camper.OToi == camper.O) Head(camper, region);
            if (camper.OToi == camper.O) continue;
            camper.BuocDi++;
            if (camper.BuocDi < data.CanBang.StepsPerTile(region.Map.SpeedAt(camper.OToi))) continue;
            (camper.O, camper.BuocDi) = (camper.OToi, 0);
            Head(camper, region, arrived: true);
        }
        // Ai không tự đi lấy được, vì ở xa hay bị chắn, thì tới hạn coi như đã sang rồi.
        if (IsThinking)
            foreach (string person in data.DanLang.Keys.Where(p => IsPresent(p) && ErrandPending(p) && time.Now.Minutes >= ErrandTime(p).Minutes + Rules.ChoLayPhut).ToArray()) Fetch(person);
        StepHappening();
    }

    private bool IsThinking => game.BuocTrongNgay % data.CanBang.DanLang.BuocTimViec == 0;

    /// <summary>Tới một ô thì chọn ngay ô kế tiếp, đang đứng thì chờ tới nhịp.</summary>
    private void Head(TrangThaiTro camper, Region region, bool arrived = false)
    {
        if (!arrived && !IsThinking) return;
        Arrive(camper.Loai, region.State, camper.O);
        camper.OToi = Next(region.Map, camper.O, CamperGoal(camper, region));
    }

    private Tile CamperGoal(TrangThaiTro camper, Region region)
    {
        if (HappeningSpot(camper.Loai, region.State) is { } event_) return event_;
        if (ErrandGoal(camper.Loai, region.State) is { } errand) return errand;
        string doing = Doing(camper.Loai);
        if (doing == RuleIds.TuHop)
        {
            Tile center = region.GatheringPlace;
            int before = region.State.DanLangList.Count + State.TroList.IndexOf(camper);
            foreach (Tile offset in ChoreSystem.SeatsFromCenter)
                if (new Tile(center.X + offset.X, center.Y + offset.Y) is var seat && region.Map.IsWalkable(seat) && before-- == 0) return seat;
            return center;
        }
        Tile door = HutDoor(camper.Loai);
        if (doing == RuleIds.ONha) return door;
        // Ở chung một lều thì người thứ hai đứng bên cạnh.
        Tile spot = door with { X = door.X - State.TroList.FindAll(c => Hut(c.Loai) == Hut(camper.Loai)).IndexOf(camper) };
        return region.Map.IsWalkable(spot) ? spot : door;
    }

    // Số bước tới từng đích, giữ tới khi lối đi trên bản đồ đổi: tính lại cả bản đồ rộng ở mỗi ô là quá tốn.
    private readonly Dictionary<(VillageMap, Tile), (int Version, int[,] Steps)> _paths = [];

    private Tile Next(VillageMap map, Tile from, Tile goal)
    {
        if (from == goal || !map.IsWalkable(goal)) return from;
        if (!_paths.TryGetValue((map, goal), out (int Version, int[,] Steps) known) || known.Version != map.WalkVersion)
            _paths[(map, goal)] = known = (map.WalkVersion, Paths.StepsTo(goal, map.Cols, map.Rows, map.IsWalkable));
        int[,] left = known.Steps;
        int distance = left[from.X, from.Y];
        return distance < 0 ? from : Paths.Neighbors(from).First(t => map.Contains(t) && left[t.X, t.Y] >= 0 && left[t.X, t.Y] < distance);
    }

    // ---- Sáng, đêm ----

    /// <summary>Ván mới, hoặc bản lưu từ trước khi làng tự sống: dựng lều và đổ giỏ ngay.</summary>
    public void Open()
    {
        if (!IsOn || game.LangSong != null) return;
        game.LangSong = new TrangThaiLangSong(gio: [], daSang: [], coDu: [], the: [], daGiup: [], hen: [], tro: [], soChuyen: 0);
        Settle();
        Stock();
    }

    /// <summary>Người chưa vào làng thì ở lều, người đã vào thì lều bỏ.</summary>
    private void Settle()
    {
        State.TroList.RemoveAll(c => LivesInVillage(c.Loai));
        foreach (Region region in regions)
        {
            foreach (string person in data.BanDo[region.State.BanDo].Leu.SelectMany(l => l.Nguoi))
                if (!LivesInVillage(person) && !State.TroList.Exists(c => c.Loai == person))
                {
                    Tile door = HutOf(region, person)!.O with { Y = HutOf(region, person)!.O.Y + 2 };
                    door = door with { X = door.X + 1 };
                    State.TroList.Add(new TrangThaiTro(person, door, door, 0));
                }
            region.Map.Refresh();   // lều dỡ đi thì đất trống lại
        }
    }

    private void Stock()
    {
        foreach (string person in data.DanLang.Keys)
        {
            if (data.DanLang[person].GioHang is not { } basket || !IsPresent(person)) continue;
            bool bonus = State.CoDuList.Contains(person);
            foreach (string item in basket.Ra.Keys.Concat(bonus ? basket.Them.Keys : []).Distinct())
            {
                int want = basket.Ra.GetValueOrDefault(item) + (bonus ? basket.Them.GetValueOrDefault(item) : 0), have = InBasket(person, item);
                if (have >= want) continue;
                State.GioList.RemoveAll(g => g.Nguoi == person && g.Mon == item);
                State.GioList.Add(new HangGio(person, item, want));
                events.Add(new BasketStocked(person, item, want - have));
            }
        }
        State.CoDuList.Clear();
        State.DaSangList.Clear();
    }

    /// <summary>Gọi sau khi mọi vùng đã sang sáng và hộ mới đã tới.</summary>
    public void Morning()
    {
        if (!IsOn) return;
        Settle();
        foreach (TrangThaiTro camper in State.TroList)
        {
            Tile door = HutDoor(camper.Loai);
            (camper.O, camper.OToi, camper.BuocDi) = (door, door, 0);
        }
        Stock();
        State.DaGiupList.Clear();
        foreach (string person in TakePromises(RuleIds.TraTuoi))
            foreach (Region region in regions)
                foreach (TrangThaiRuong field in region.State.RuongList.Where(f => !game.IsOnPlot(data, region.State, f.O)))
                    field.DaTuoi = true;
        foreach (string person in TakePromises(RuleIds.TraGanh)) Carry(person);
        PickHappening();
    }

    /// <summary>Những người đã hẹn giúp theo cách này, mỗi người một lần.</summary>
    public IReadOnlyList<string> TakePromises(string kind)
    {
        if (!IsOn) return [];
        string[] due = [.. State.HenList.Where(p => data.DanLang[p].TraThe == kind)];
        State.HenList.RemoveAll(due.Contains);
        return due;
    }

    /// <summary>Gánh tới kho của làng một phần hàng nghề mình.</summary>
    private void Carry(string person)
    {
        if (data.DanLang[person].GioHang is not { } basket) return;
        foreach (Region region in regions)
            if (region.Storage.FirstDoor() is { } door)
            {
                region.Storage.Drop(basket.Ra, door);
                events.Add(new GoodsCarried(person, basket.Ra));
                return;
            }
    }

    // ---- Buổi giúp và thẻ công ----

    public ShiftNow? ShiftFor(string person)
    {
        if (!IsOn || data.DanLang[person].Buoi is not { } shift) return null;
        bool active = State.Buoi?.Nguoi == person;
        return new ShiftNow(shift.Viec, shift.So, active ? State.Buoi!.Xong : 0, active, !active && State.Buoi == null && !State.DaGiupList.Contains(person));
    }

    public int TagsOf(string person) => IsOn ? State.TheList.Find(t => t.Mon == person)?.So ?? 0 : 0;

    public bool CanAccept(string person) => ShiftFor(person) is { CanAccept: true };

    public void Accept(string person) => State.Buoi = new BuoiDangGiup(person, 0);

    public bool CanDrop(string person) => IsOn && State.Buoi?.Nguoi == person;

    public void Drop() => State.Buoi = null;

    public bool CanSpend(string person) => IsOn && TagsOf(person) > 0 && data.DanLang[person].TraThe != null && !State.HenList.Contains(person)
        && (data.DanLang[person].TraThe != RuleIds.TraDung || regions.Any(r => r.State.OfVillage.Any(c => !data.CongTrinh[c.Loai].IsFinished(c.DemDaQua))) || game.Nha?.DangDung != null);

    public void Spend(string person)
    {
        AddTags(person, -1);
        State.HenList.Add(person);
        events.Add(new TagUsed(person));
    }

    private void AddTags(string person, int amount)
    {
        int left = TagsOf(person) + amount;
        State.TheList.RemoveAll(t => t.Mon == person);
        if (left > 0) State.TheList.Add(new SoHang(person, left));
    }

    // ---- Đếm việc ----

    /// <summary>Đọc những việc người chơi vừa làm: lên tay nghề, và đếm cho buổi đang giúp.</summary>
    public void Observe()
    {
        if (!IsOn) return;
        for (; _seen < events.Count; _seen++)
            if (Skills.KeyOf(events[_seen]) is { } key) Count(key);
    }

    /// <summary>Danh sách sự kiện vừa được lấy đi.</summary>
    public void Forget() => _seen = 0;

    private void Count(string key)
    {
        BuoiGiup? shift = State.Buoi is { } now ? data.DanLang[now.Nguoi].Buoi : null;
        bool helping = shift?.Viec.Contains(key) == true;
        TrangThaiNguoiChoi player = game.NguoiChoi;
        if (data.TayNghe.Values.FirstOrDefault(s => s.Viec.Contains(key)) is { } skill)
        {
            int before = Skills.LevelOf(data, player, skill.Id), count = Skills.Count(player, skill.Id) + (helping ? 2 : 1);
            player.TayNgheList.RemoveAll(s => s.Mon == skill.Id);
            player.TayNgheList.Add(new SoHang(skill.Id, count));
            if (Skills.LevelOf(data, player, skill.Id) is var level && level > before) events.Add(new SkillRaised(skill.Id, level));
        }
        if (!helping) return;
        string person = State.Buoi!.Nguoi;
        int done = State.Buoi.Xong + 1;
        if (done < shift!.So)
        {
            State.Buoi = State.Buoi with { Xong = done };
            return;
        }
        State.Buoi = null;
        State.DaGiupList.Add(person);
        AddTags(person, 1);
        Supplied(person);
        events.Add(new ShiftDone(person));
    }

    // ---- Chuyện trong ngày ----

    private ChuyenNgay? Today => State.Chuyen is { } now ? data.ChuyenNgay.GetValueOrDefault(now.Id) : null;

    private void PickHappening()
    {
        State.Chuyen = null;
        if (game.Ngay < 2) return;
        ChuyenNgay[] fitting = [.. data.ChuyenNgay.Values.Where(c => c.Nguoi.All(IsPresent) && (c.CongTrinh == null
            || game.VungList.Exists(v => v.OfVillage.Any(b => b.Loai == c.CongTrinh && data.CongTrinh[b.Loai].IsFinished(b.DemDaQua)))))];
        if (fitting.Length == 0) return;
        State.Chuyen = new ChuyenHomNay(fitting[State.SoChuyen % fitting.Length].Id, CoMat: false, DaKe: false);
        State.SoChuyen++;
    }

    private bool IsHappening(ChuyenNgay c) => time.Now >= c.Tu && time.Now < c.Den;

    /// <summary>Chỗ người này đứng khi đang có chuyện của họ.</summary>
    public Tile? HappeningSpot(string person, TrangThaiVung region)
    {
        if (!IsOn || Today is not { } c || !IsHappening(c) || !c.Nguoi.Contains(person) || BasketOf(c.Cho) is not var (at, center) || at.State != region) return null;
        int before = c.Nguoi.TakeWhile(p => p != person).Count();
        foreach (Tile offset in ChoreSystem.SeatsFromCenter)
            if (new Tile(center.X + offset.X, center.Y + 1 + offset.Y) is var spot && at.Map.IsWalkable(spot) && before-- == 0) return spot;
        return center;
    }

    private bool PlayerNear(Region region, Tile t, int radius) =>
        (game.NguoiChoi.LangId, game.NguoiChoi.VungId) == (region.State.LangId, region.State.VungId)
        && Math.Abs(game.NguoiChoi.X - t.X - 0.5) <= radius && Math.Abs(game.NguoiChoi.Y - t.Y - 0.5) <= radius;

    private void StepHappening()
    {
        if (Today is not { } c) return;
        ChuyenHomNay now = State.Chuyen!;
        if (IsHappening(c))
        {
            if (!now.CoMat && BasketOf(c.Cho) is var (region, spot) && PlayerNear(region, spot, Rules.BanKinh))
            {
                State.Chuyen = now with { CoMat = true };
                foreach (string person in c.Nguoi) friends.AddPoints(person, Rules.DiemCoMat);
                events.Add(new HappeningSeen(c.Id));
            }
            return;
        }
        // Tối ra chỗ tụ họp thì có người kể lại.
        if (now.DaKe || time.Now < c.Den || time.Now < Rules.GioKe) return;
        Region home = regions.First(r => data.HasBed(data.BanDo[r.State.BanDo]));
        if (!PlayerNear(home, home.GatheringPlace, TellingRadius)) return;
        State.Chuyen = now with { DaKe = true };
        events.Add(new HappeningTold(c.Id, now.CoMat));
    }
}
