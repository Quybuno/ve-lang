using VeLang.Data;

namespace VeLang.Core;

/// <summary>Một việc đang hiện trong sổ.</summary>
/// <param name="Count">Đã được bao nhiêu, không quá <c>dich.so</c>.</param>
public sealed record QuestNow(NhiemVu Def, int Count, bool IsDone);

/// <summary>Một việc gợi ý của hôm nay.</summary>
public sealed record TaskNow(ViecNgay Def, int Count, bool IsDone);

/// <summary>Một việc chung.</summary>
/// <param name="PartsHeard">Đã nghe mấy kỳ của mạch chuyện mở ra nó.</param>
/// <param name="CanHear">Người kể chuyện ấy đã ở trong làng, chỉ còn chờ tối ra nghe.</param>
/// <param name="Missing">Còn phải góp gì, theo thứ tự trong dữ liệu. Rỗng là đã đủ.</param>
/// <param name="Offers">Bấm góp một lần thì mỗi thứ góp được bao nhiêu; thứ nào chưa góp được thì không có.</param>
/// <param name="IsBuilt">Món đồ đã đứng trong làng.</param>
public sealed record ProjectNow(ViecChung Def, int PartsHeard, bool CanHear, bool IsOpen, IReadOnlyDictionary<string, int> Missing, IReadOnlyDictionary<string, int> Offers, bool IsBuilt);

/// <summary>Sổ việc lúc này.</summary>
/// <param name="First">Các việc đầu tiên. Rỗng khi đã xong hết.</param>
/// <param name="Village">Việc của làng: của cấp hiện giờ, và việc cũ chưa xong. Rỗng khi còn việc đầu tiên.</param>
/// <param name="Rumours">Lời đồn đang nghe được, mỗi lúc vài câu. Đích của nó là điều người chơi phải tự tìm ra, đừng hiện.</param>
/// <param name="Today">Việc hôm nay.</param>
/// <param name="Projects">Mọi việc chung, kể cả chưa mở.</param>
public sealed record QuestBook(IReadOnlyList<QuestNow> First, IReadOnlyList<QuestNow> Village, IReadOnlyList<NhiemVu> Rumours, IReadOnlyList<TaskNow> Today, IReadOnlyList<ProjectNow> Projects)
{
    /// <summary>Việc người mới nên làm ngay lúc này.</summary>
    public QuestNow? Next => First.FirstOrDefault(q => !q.IsDone);
}

/// <summary>
/// Sổ việc của làng người chơi. Không giao việc và không phạt: chỉ nhìn những gì người chơi vừa làm, đủ thì tự ghi là xong. Nhờ vậy ai
/// chơi theo ý mình vẫn thấy sổ đầy dần, còn ai chưa biết làm gì thì mở ra là có.
/// </summary>
/// <param name="regions">Mọi vùng đang chạy.</param>
/// <param name="findHome">Vùng có nhà người chơi, và ô cửa nhà.</param>
internal sealed class QuestSystem(
    GameData data, GameState game, CalendarSystem calendar, LevelSystem levels, FriendshipSystem friends, IReadOnlyList<Region> regions, Func<(Region Home, Tile Door)> findHome, List<IGameEvent> events)
{
    private readonly ToolBox _tools = new(data, game, own: null);
    private int _seen;   // đã đọc tới sự kiện thứ mấy trong danh sách chung

    private string Village => game.NguoiChoi.LangId;

    private SoViec? Book => game.SoViecList.Find(b => b.LangId == Village);

    private IEnumerable<Region> InVillage => regions.Where(r => r.State.LangId == Village);

    /// <summary>
    /// Mở sổ nếu làng chưa có. Bản lưu từ trước khi có sổ thì người chơi đã biết chơi rồi: bỏ qua các việc đầu tiên, và những gì làng đã
    /// có sẵn thì ghi là xong, không báo tin và không thưởng.
    /// </summary>
    public void Open()
    {
        if (data.CanBang.SoViec == null || Book != null) return;
        SoViec book = new(Village, xong: [], dem: [], homNay: [], ngayGoiY: 0, hoiTham: [], gop: []);
        game.SoViecList.Add(book);
        if (game is { Ngay: 1, BuocTrongNgay: 0 }) return;
        book.XongList.AddRange(data.NhiemVu.Values.Where(q => q.Chuong == 0 || q.Chuong <= levels.LevelOf(Village) && RuleIds.VillageGoals.Contains(q.Dich.Loai) && IsReached(q)).Select(q => q.Id));
    }

    public QuestBook? View => Book is not { } book ? null : new QuestBook(
        IsLearning(book) ? [.. FirstSteps.Select(q => Now(book, q))] : [],
        IsLearning(book) ? [] : [.. data.NhiemVu.Values.Where(q => q.Don == null && (q.Chuong == levels.LevelOf(Village) || IsOpen(q) && !book.XongList.Contains(q.Id))).Select(q => Now(book, q))],
        IsLearning(book) ? [] : [.. data.NhiemVu.Values.Where(q => q.Don is { } teller && IsOpen(q) && !book.XongList.Contains(q.Id) && LivesHere(teller)).Take(data.CanBang.SoViec!.LoiDon)],
        [.. TodaysTasks(book).Select(t => new TaskNow(data.ViecNgay[t.Id], t.Xong ? data.ViecNgay[t.Id].Dich.So : Math.Min(CountOf(data.ViecNgay[t.Id].Dich) - t.Goc, data.ViecNgay[t.Id].Dich.So), t.Xong))],
        [.. data.ViecChung.Values.Select(p => new ProjectNow(p, PartsHeard(p), data.MachChuyen[p.Mach].Khi?.CoNguoi is not { } teller || LivesHere(teller), IsOpen(p), Missing(book, p), Offers(book, p), IsBuilt(p)))]);

    /// <summary>
    /// Chỗ cần tới cho việc đầu tiên đang làm, ở vùng này. Null khi hết việc đầu tiên, khi việc ấy không ở một chỗ nào, hoặc chỗ ấy ở
    /// vùng khác.
    /// </summary>
    public Tile? Guide(Region here)
    {
        if (Book is not { } book || !IsLearning(book) || FirstSteps.First(q => !book.XongList.Contains(q.Id)) is not { } quest) return null;
        TrangThaiNguoiChoi player = game.NguoiChoi;
        return Places(quest.Dich, here).OrderBy(t => Math.Pow(t.X + 0.5 - player.X, 2) + Math.Pow(t.Y + 0.5 - player.Y, 2)).Select(t => (Tile?)t).FirstOrDefault();
    }

    /// <summary>Đọc những gì vừa xảy ra kể từ lần trước.</summary>
    public void Observe()
    {
        if (Book is not { } book || _seen == events.Count) return;
        for (; _seen < events.Count; _seen++) Count(book, events[_seen]);
        Settle(book);
        _seen = events.Count;   // những sự kiện của chính sổ thì khỏi đọc lại
    }

    /// <summary>Danh sách sự kiện vừa được lấy đi.</summary>
    public void Forget() => _seen = 0;

    /// <summary>Sáng ra: đặt những món đồ đã góp đủ, rồi gợi ý việc hôm nay.</summary>
    public void Morning()
    {
        if (Book is not { } book) return;
        Observe();
        book.HoiThamList.Clear();
        foreach (ViecChung project in data.ViecChung.Values.Where(p => IsOpen(p) && Missing(book, p).Count == 0 && !IsBuilt(p))) Build(project);
        Settle(book);
        Suggest(book);
        _seen = events.Count;
    }

    // ---- Hỏi thăm và góp việc chung ----

    /// <summary>Hỏi thăm một người, mỗi người mỗi ngày tính một lần.</summary>
    public void Greet(string person)
    {
        if (Book is not { } book || book.HoiThamList.Contains(person)) return;
        book.HoiThamList.Add(person);
        events.Add(new VillagerGreeted(person));
    }

    public Result CheckContribute(string projectId, string item) =>
        Book is not { } book || !data.ViecChung.TryGetValue(projectId, out ViecChung? project) || !IsOpen(project) || !Missing(book, project).ContainsKey(item) ? Result.KHONG_CO_GI
        : Offer(book, project, item) > 0 ? Result.OK
        : item == RuleIds.Xu ? Result.THIEU_XU : Result.THIEU_VAT_LIEU;

    /// <summary>Chỉ gọi khi <see cref="CheckContribute"/> cho phép.</summary>
    public void Contribute(string projectId, string item)
    {
        SoViec book = Book!;
        ViecChung project = data.ViecChung[projectId];
        int amount = Offer(book, project, item);
        if (item == RuleIds.Xu)
        {
            game.Xu -= amount;
            events.Add(new MoneyChanged(game.Xu));
        }
        else findHome().Home.Stock.Take(new Dictionary<string, int> { [item] = amount });
        int index = book.GopList.FindIndex(g => g.Viec == projectId && g.Mon == item);
        if (index < 0) book.GopList.Add(new DaGopViec(projectId, item, amount));
        else book.GopList[index] = book.GopList[index] with { So = book.GopList[index].So + amount };
        events.Add(new ProjectHelped(projectId, item, amount));
        if (Missing(book, project).Count > 0) return;
        events.Add(new ProjectFunded(projectId));
        foreach (string teller in data.MachChuyen[project.Mach].Ky.SelectMany(part => part.Noi).Distinct().Where(LivesHere)) friends.AddPoints(teller, project.Diem);
    }

    /// <summary>Một lần bấm góp được bao nhiêu: phần dư của kho, sau khi chừa mức để dành.</summary>
    private int Offer(SoViec book, ViecChung project, string item) => Math.Min(Missing(book, project).GetValueOrDefault(item),
        item == RuleIds.Xu ? Math.Min(game.Xu, data.CanBang.SoViec!.LoXu) : findHome().Home.Stock.Spare(item));

    private OrderedDictionary<string, int> Offers(SoViec book, ViecChung project) => new((IsOpen(project) ? Missing(book, project) : []).Keys
        .Select(item => KeyValuePair.Create(item, Offer(book, project, item))).Where(offer => offer.Value > 0));

    private static OrderedDictionary<string, int> Missing(SoViec book, ViecChung project) => new(project.Can
        .Select(c => KeyValuePair.Create(c.Key, c.Value - (book.GopList.Find(g => g.Viec == project.Id && g.Mon == c.Key)?.So ?? 0))).Where(m => m.Value > 0));

    /// <summary>Không còn chỗ nào đặt thì sáng mai thử lại.</summary>
    private void Build(ViecChung project)
    {
        Region home = findHome().Home;
        Tile gathering = home.GatheringPlace;
        Tile anchor = home.State.OfVillage.FirstOrDefault(c => c.Loai == project.Gan && IsFinished(c)) is { } near ? data.CongTrinh[near.Loai].AccessAt(near.O) : gathering;
        int margin = data.CanBang.SoViec!.ChuaCho;
        if (home.Buildings.PlaceNear(project.Id, anchor, t => Math.Abs(t.X - gathering.X) <= margin && Math.Abs(t.Y - gathering.Y) <= margin / 2) is { } thing)
            events.Add(new ProjectBuilt(project.Id, thing.Id));
    }

    // ---- Đếm và ghi xong ----

    private void Count(SoViec book, IGameEvent e)
    {
        switch (e)
        {
            case ActionDone done: Add($"{RuleIds.Viec}.{done.ActionId}"); break;
            case FishCaught caught:
                Add(RuleIds.CauCa);
                if (data.Ca.Any(fish => fish.Mon == caught.ItemId && fish.MuaRoi)) Add($"{RuleIds.CauCa}.{RuleIds.CaMua}");
                break;
            case MealPlanned: Add($"{RuleIds.Viec}.{RuleIds.MoiCom}"); break;
            case AnimalPetted: Add(RuleIds.VuotVe); break;
            case GiftGiven: Add(RuleIds.TangQua); break;
            case RequestDone: Add(RuleIds.GiupNho); break;
            case GoodsSold: Add(RuleIds.BanHang); break;
            case VillagerGreeted greeted:
                Add(RuleIds.NoiChuyen);
                Add($"{RuleIds.NoiChuyen}.{greeted.VillagerId}");
                break;
            case StoryHeard { Last: true } heard:
                foreach (ViecChung project in data.ViecChung.Values.Where(p => p.Mach == heard.ThreadId)) events.Add(new ProjectOpened(project.Id));
                break;
        }

        void Add(string counter)
        {
            int index = book.DemList.FindIndex(c => c.Viec == counter);
            if (index < 0) book.DemList.Add(new DemViec(counter, 1));
            else book.DemList[index] = book.DemList[index] with { So = book.DemList[index].So + 1 };
        }
    }

    /// <summary>Ghi xong mọi việc vừa đủ. Xong việc này có thể mở ra việc kế đã đủ sẵn, nên các việc đầu tiên xét lần lượt.</summary>
    private void Settle(SoViec book)
    {
        if (IsLearning(book))
        {
            foreach (NhiemVu step in FirstSteps.Where(q => !book.XongList.Contains(q.Id)))
            {
                if (!IsReached(step)) return;
                Finish(book, step);
            }
            events.Add(new FirstStepsDone());
            Suggest(book);
        }
        foreach (NhiemVu quest in data.NhiemVu.Values.Where(q => q.Chuong > 0 && IsOpen(q) && !book.XongList.Contains(q.Id) && IsReached(q))) Finish(book, quest);
        for (int i = 0; i < book.HomNayList.Count; i++)
        {
            ViecHomNay task = book.HomNayList[i];
            ViecNgay def = data.ViecNgay[task.Id];
            if (task.Xong || book.NgayGoiY != game.Ngay || CountOf(def.Dich) - task.Goc < def.Dich.So) continue;
            book.HomNayList[i] = task with { Xong = true };
            events.Add(new DailyTaskDone(def.Id));
            Reward(def.Nguoi, data.CanBang.SoViec!.Diem, def.Thuong);
        }
    }

    private void Finish(SoViec book, NhiemVu quest)
    {
        book.XongList.Add(quest.Id);
        events.Add(new QuestDone(quest.Id));
        Reward(quest.Nguoi, quest.Diem, quest.Thuong);
    }

    /// <summary>Đồ nhẹ vào túi, thứ khác vào thẳng kho, hết chỗ thì để trước cửa nhà người chơi.</summary>
    private void Reward(string? person, int points, IReadOnlyDictionary<string, int>? goods)
    {
        if (person != null && LivesHere(person)) friends.AddPoints(person, points);
        if (goods == null) return;
        (Region home, Tile door) = findHome();
        Dictionary<string, int> outside = [];
        foreach ((string item, int amount) in goods)
        {
            int stored = data.Mon[item].Loai == RuleIds.DoNhe ? 0 : Math.Min(amount, home.Stock.RoomFor(item));
            if (stored > 0) home.Stock.Add(item, stored);
            if (stored < amount) outside[item] = amount - stored;
        }
        home.Storage.Receive(outside, door);
    }

    private IEnumerable<NhiemVu> FirstSteps => data.NhiemVu.Values.Where(q => q.Chuong == 0);

    private bool IsLearning(SoViec book) => FirstSteps.Any(q => !book.XongList.Contains(q.Id));

    /// <summary>Việc của làng ở cấp này đã hiện ra.</summary>
    private bool IsOpen(NhiemVu quest) => quest.Chuong > 0 && quest.Chuong <= levels.LevelOf(Village);

    private QuestNow Now(SoViec book, NhiemVu quest) => book.XongList.Contains(quest.Id) ? new QuestNow(quest, quest.Dich.So, IsDone: true) : new QuestNow(quest, Math.Min(CountOf(quest.Dich), quest.Dich.So), IsDone: false);

    private bool IsReached(NhiemVu quest) => CountOf(quest.Dich) >= quest.Dich.So;

    private int CountOf(Dich goal) => goal.Loai switch
    {
        // Chỗ ngủ của mình thì bậc nào cũng tính, kể cả khi lều đã lên thành nhà.
        RuleIds.DatNha when data.CongTrinh[goal.Ten!].ChoNgu => Buildings.Count(c => c.Chu == null && data.CongTrinh[c.Loai].ChoNgu),
        RuleIds.DatNha => Buildings.Count(c => c.Loai == goal.Ten),
        RuleIds.DungXong => Buildings.Count(c => c.Loai == goal.Ten && IsFinished(c)),
        RuleIds.HoMoi => levels.HouseholdsOf(Village),
        RuleIds.CapLang => levels.LevelOf(Village),
        RuleIds.ThanThiet => data.DanLang.Keys.Count(person => friends.LevelOf(person) >= goal.Muc),
        RuleIds.NgheHet => data.MachChuyen.Values.Count(m => HeardOf(m.Id) == m.Ky.Count),
        RuleIds.GopChung => data.ViecChung.Values.Count(p => Missing(Book!, p).Count == 0),
        RuleIds.DonXongNen => InVillage.Sum(r => r.State.NenHoangList.Count(n => n.Lop == data.NenHoang[data.BanDo[r.State.BanDo].NenHoang.First(spot => spot.O == n.O).Loai].Lop.Count)),
        RuleIds.QuaNgay => game.Ngay,
        _ => Book!.DemList.Find(c => c.Viec == goal.Counter())?.So ?? 0,
    };

    private IEnumerable<TrangThaiCongTrinh> Buildings => InVillage.SelectMany(r => r.State.OfVillage);

    private bool IsFinished(TrangThaiCongTrinh c) => data.CongTrinh[c.Loai].IsFinished(c.DemDaQua);

    private bool LivesHere(string person) => InVillage.Any(r => r.State.DanLangList.Exists(v => v.Loai == person));

    private int HeardOf(string thread) => game.ChuyenDaNgheList.Find(h => h.LangId == Village && h.Mach == thread)?.Ky ?? 0;

    private int PartsHeard(ViecChung project) => HeardOf(project.Mach);

    private bool IsOpen(ViecChung project) => PartsHeard(project) == data.MachChuyen[project.Mach].Ky.Count;

    private bool IsBuilt(ViecChung project) => Buildings.Any(c => c.Loai == project.Id);

    // ---- Việc hôm nay ----

    private IEnumerable<ViecHomNay> TodaysTasks(SoViec book) => book.NgayGoiY == game.Ngay ? book.HomNayList : [];

    /// <summary>
    /// Chọn vài việc mà hôm nay làm được thật, mỗi người gợi ý một việc nếu đủ người, và tránh những việc vừa gợi ý hôm qua. Suy từ ngày nên
    /// cùng một ván thì cùng gợi ý.
    /// </summary>
    private void Suggest(SoViec book)
    {
        ChiSoSoViec rules = data.CanBang.SoViec!;
        if (IsLearning(book) || game.Ngay < rules.TuNgay || book.NgayGoiY == game.Ngay) return;
        string[] lastTime = [.. book.HomNayList.Select(t => t.Id)];
        List<ViecNgay> fitting = [.. data.ViecNgay.Values.Where(Fits).OrderBy(t => lastTime.Contains(t.Id)).ThenBy(t => Dice.Roll(game.Ngay, Dice.NumberOf(t.Id)))];
        book.HomNayList.Clear();
        book.NgayGoiY = game.Ngay;
        while (book.HomNayList.Count < rules.MoiNgay && fitting.Count > 0)
        {
            // Hai việc cùng một đích, như cùng đi cắt cỏ, thì chỉ lấy một.
            ViecNgay next = fitting.MinBy(t => book.HomNayList.Count(chosen => data.ViecNgay[chosen.Id].Nguoi == t.Nguoi))!;
            fitting.RemoveAll(t => t.Dich.Counter() == next.Dich.Counter());
            book.HomNayList.Add(new ViecHomNay(next.Id, CountOf(next.Dich), Xong: false));
        }
    }

    private bool Fits(ViecNgay task)
    {
        if (InVillage.FirstOrDefault(r => r.State.DanLangList.Exists(v => v.Loai == task.Nguoi && !v.MoiVe)) is not { } region) return false;
        return (task.Khi == null || region.Conditions.Fits(task.Khi, region.State.DanLangList.Find(v => v.Loai == task.Nguoi)!)) && CanDoToday(task.Dich);
    }

    private bool CanDoToday(Dich goal) => goal.Loai switch
    {
        RuleIds.Viec => _tools.Has(data.CanBang.CanCongCu.GetValueOrDefault(goal.Ten!)) && EnoughFor(goal),
        RuleIds.CauCa => _tools.Has(data.CanBang.CanCongCu.GetValueOrDefault(RuleIds.CauCa)),
        RuleIds.VuotVe => WithinReach.Sum(r => r.State.VatNuoiList.Count) >= goal.So,
        RuleIds.NoiChuyen => goal.Ten is { } person ? LivesHere(person) : InVillage.Sum(r => r.State.DanLangList.Count(v => data.DanLang[v.Loai].Loi != null)) >= goal.So,
        RuleIds.GiupNho => InVillage.Any(r => r.Requests.Open.Count(request => r.Stock.Has(request.Mon)) >= goal.So),
        RuleIds.BanHang => calendar.BoatIsHere || WithinReach.Any(r => r.Actions.IsMarketDay),
        _ => true,
    };

    /// <summary>Ngoài kia có đủ chỗ để làm việc này chừng ấy lần. Gieo thì trong túi cũng phải đủ hạt.</summary>
    private bool EnoughFor(Dich goal) => goal.Ten switch
    {
        RuleIds.CatKho or RuleIds.Nhat => true,
        RuleIds.DonNen => WithinReach.SelectMany(r => r.Map.Ruins).Any(ruin => ruin.HitsLeft >= goal.So),
        RuleIds.Gieo => WithinReach.Sum(r => Places(goal, r).Count()) >= goal.So && game.NguoiChoi.TuiList.Where(s => data.CropFrom(s.Mon) is { } crop && calendar.IsInSeason(crop)).Sum(s => s.So) >= goal.So,
        _ => WithinReach.Sum(r => Places(goal, r).Count()) >= goal.So,
    };

    /// <summary>Các vùng đi bộ tới được từ nhà.</summary>
    private IEnumerable<Region> WithinReach
    {
        get
        {
            List<Region> reached = [findHome().Home];
            for (int i = 0; i < reached.Count; i++)
                reached.AddRange(reached[i].Ways.Open.Select(way => regions.First(r => (r.State.LangId, r.State.VungId) == (Village, way.Vung))).Where(r => !reached.Contains(r)).Distinct().ToArray());
            return reached;
        }
    }

    /// <summary>Những ô ở vùng này làm được việc ấy ngay bây giờ.</summary>
    private IEnumerable<Tile> Places(Dich goal, Region here)
    {
        VillageMap map = here.Map;
        IEnumerable<Tile> tiles = new TileSize(map.Cols, map.Rows).TilesFrom(new Tile(0, 0));
        IEnumerable<Tile> doors = here.State.OfVillage.Where(c => IsFinished(c) && data.CongTrinh[c.Loai].Cua != null).Select(c => data.CongTrinh[c.Loai].DoorAt(c.O));
        return (goal.Loai, goal.Ten) switch
        {
            (RuleIds.NoiChuyen, { } person) => here.State.DanLangList.Where(v => v.Loai == person)
                .Select(v => here.Villagers.IsHome(v) ? data.CongTrinh[here.State.CongTrinhList.Find(c => c.Id == v.Nha)!.Loai].DoorAt(here.State.CongTrinhList.Find(c => c.Id == v.Nha)!.O) : v.O),
            (RuleIds.QuaNgay, _) => findHome() is var (home, door) && home == here ? [door] : [],
            (RuleIds.Viec, RuleIds.CatKho) => game.NguoiChoi.Tay is { } hand ? here.Storage.Accepting(hand.Mon).Select(c => data.CongTrinh[c.Loai].DoorAt(c.O)) : here.State.DongList.Select(d => d.O),
            (RuleIds.Viec, RuleIds.Nhat) => here.State.DongList.Select(d => d.O),
            (RuleIds.Viec, RuleIds.ChoAn) => here.Animals.CoopDoors().Where(here.Animals.CanFeed),
            (RuleIds.Viec, RuleIds.LamXuong) => doors.Where(here.Workshops.CanStart),
            (RuleIds.Viec, RuleIds.DonNen) => map.Ruins.SelectMany(r => r.Def.FootprintAt(r.O)),
            (RuleIds.Viec, RuleIds.Gieo) => tiles.Where(t => !game.IsOnPlot(data, here.State, t) && here.Fields.CanSow(t)),
            (RuleIds.Viec, RuleIds.Gat) => here.State.RuongList.Select(c => c.O).Where(t => !game.IsOnPlot(data, here.State, t) && here.Fields.CanHarvest(t)),
            (RuleIds.Viec, RuleIds.Tuoi) => here.State.RuongList.Select(c => c.O).Where(here.Fields.CanWater),
            (RuleIds.Viec, RuleIds.BonPhan) => here.State.RuongList.Select(c => c.O).Where(here.Fields.CanFertilize),
            (RuleIds.Viec, { } action) => tiles.Where(t => map.ResourceAt(t)?.Viec == action && _tools.Has(map.ResourceAt(t)!.CanCongCu)),
            _ => [],
        };
    }
}
