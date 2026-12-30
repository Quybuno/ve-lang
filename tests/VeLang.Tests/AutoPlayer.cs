using VeLang.Core;
using VeLang.Data;

namespace VeLang.Tests;

/// <summary>Một kiểu người chơi.</summary>
/// <param name="ThinkSeconds">Đứng nghĩ mấy giây giữa hai việc.</param>
/// <param name="Detour">Đi vòng: quãng đường thật dài gấp mấy lần đường ngắn nhất.</param>
/// <param name="ReadSeconds">Mỗi bảng, mỗi khung trò chuyện đọc mất mấy giây. Lúc đó giờ trong game dừng.</param>
/// <param name="BedHour">Tới giờ này thì về ngủ dù còn việc.</param>
/// <param name="PlansAhead">Gom hàng trước cho mấy công trình.</param>
internal sealed record PlayStyle(double ThinkSeconds, double Detour, double ReadSeconds, int BedHour, int PlansAhead);

/// <summary>Một ngày đã chơi.</summary>
/// <param name="Minutes">Số phút thật đã ngồi chơi, không tính lúc ngủ.</param>
/// <param name="BedTime">Đi ngủ lúc mấy giờ trong game.</param>
/// <param name="News">Những điều lần đầu thấy trong ngày, theo thứ tự.</param>
internal sealed record PlayedDay(int Day, double Minutes, ClockTime BedTime, IReadOnlyList<string> News, string Stock);

/// <summary>
/// Máy chơi thử biết hết dữ liệu, để đo nhịp game. Luôn làm việc gấp nhất trước, hết việc thì đi ngủ, nên nhanh hơn người
/// thật. Muốn đo chỗ khó hiểu thì dùng <see cref="PersonaPlayer"/>.
/// </summary>
/// <param name="joinsEvenings">Tối ra nghe chuyện rồi góp phần dư vào việc chung. Người chơi mặc định xong việc là đi ngủ.</param>
internal sealed class AutoPlayer(GameData data, PlayStyle style, IReadOnlyList<string> buildOrder, bool withCompanions = false, bool joinsEvenings = false)
    : RobotPlayer(data, style.Detour, withCompanions)
{
    private const string Corn = "ngo", CornSeed = "hat_ngo", CornSeason = "xuan";
    private const int CornForAnimals = 20, KeepForBuildings = 2, AFewGoods = 20;

    /// <summary>Câu được chừng này con là nghỉ. Cá không bao giờ hết, câu tới tối thì ngày nào cũng dài như nhau và không đo được gì.</summary>
    private const int FishPerDay = 10;
    private const int TreatsPerTrip = 3, LongWorkLevel = 3;
    private const double ReactSeconds = 0.4;
    private const int StoriesFrom = 17 * 60 + 30, StoriesTo = 20 * 60;

    private readonly HashSet<string> _seen = [], _toldToday = [], _giftedToday = [];
    private readonly List<string> _news = [];
    // Có nhà phải tự dựng thì cái lều đi trước mọi thứ.
    private readonly List<string> _toBuild = [.. data.CanBang.NhaMinh is { } home && !buildOrder.Contains(home.Bac[0].CongTrinh) ? buildOrder.Prepend(home.Bac[0].CongTrinh) : buildOrder];
    private bool _tradedToday, _marketToday;
    private int _fishToday;

    /// <summary>Chỗ kẹt của người chơi máy, và số lần họ làm từng việc.</summary>
    public List<CompanionStuck> Problems { get; } = [];
    public Dictionary<string, int> Did { get; } = [];

    /// <summary>Ngày nào xong việc nào trong sổ, và tổng số việc hôm nay đã làm.</summary>
    public List<(int Day, string Quest)> Quests { get; } = [];
    public int TasksDone { get; private set; }

    /// <summary>Mọi chuyến dân làng đã gánh xong.</summary>
    public List<HaulDelivered> Hauls { get; } = [];

    /// <summary>Tiền bán được: ngày, món hoặc loài, số xu.</summary>
    public List<(int Day, string What, int Xu)> Income { get; } = [];

    private bool _wentToTown;
    private int _tendDay;

    public List<PlayedDay> Play(int days)
    {
        List<PlayedDay> log = [];
        for (int day = 1; day <= days; day++) log.Add(PlayDay());
        return log;
    }

    private PlayedDay PlayDay()
    {
        (_seconds, _tradedToday, _marketToday, _fishToday, _wentToTown) = (0, false, false, 0, false);
        _toldToday.Clear();
        // Đã có chỗ ngủ của mình thì thôi dựng lều.
        _startedHomeless |= _sim.State.Ngay == 1 && !Village.CongTrinh.Any(c => c.Chu == null && _data.CongTrinh[c.Loai].ChoNgu);
        if (Village.CongTrinh.Any(c => _data.CongTrinh[c.Loai].ChoNgu)) _toBuild.RemoveAll(id => _data.CongTrinh[id].ChoNgu);
        _giftedToday.Clear();
        if (_sim.IsRaining) See("mưa");
        if (_sim.BoatIsHere) News($"thuyền ghé");
        if (_sim.State.Total("thoc") > 0) See("mẻ thóc đầu tiên");
        if (joinsEvenings)
        {
            while (Now.Minutes < StoriesFrom && DoSomething()) Think();
            Listen();
        }
        while (Now.Minutes < style.BedHour * 60 && DoSomething()) Think();

        if (Hand is { } stuck) News($"đi ngủ mà tay còn ôm {stuck.Mon}");
        Go(Main, HomeDoor());
        ReadEvents();
        PlayedDay day = new(_sim.State.Ngay, _seconds / 60, Now, [.. _news], Stock());
        _news.Clear();
        _sim.Execute(new Sleep());
        ReadEvents();
        return day;
    }

    /// <summary>Việc gấp nhất lúc này. False là hôm nay hết việc.</summary>
    private bool DoSomething() =>
        FillHand() || PutAway() || LayDown() || EatWhenHungry() || GiveRelic() || Greet() || Harvest() || Sow() || Water() || Fertilize() || Feed() || RunWorkshops() || Place() || BuildHome() || VisitTown() || TendCoops() || Trade() || Market() || Tackle() || Gift() || Dig() || Haul() || FishBeforeLongWork() || Gather() || Catch() || Fish() || WaitForHelper() || Place();

    // ---- Từng việc ----

    private bool PutAway()
    {
        if (Hand is not { } hand) return false;
        if (_data.Mon[hand.Mon].Loai == RuleIds.DoUot)
            return Yards().SelectMany(c => _data.CongTrinh[c.Loai].FootprintAt(c.O)).Any(t => Do(RuleIds.Phoi, Main, t));
        return Storages(hand.Mon).OrderBy(c => Distance(c.O)).Any(c => Do(RuleIds.CatKho, Main, _data.CongTrinh[c.Loai].DoorAt(c.O)));
    }

    /// <summary>Không kho nào còn chỗ cho món đang ôm thì đặt xuống cho rảnh tay.</summary>
    private bool LayDown() => Hand is { } hand && !CanPutAway(hand.Mon) && _sim.Execute(new PutDown()) == Result.OK && See("kho đầy");

    /// <summary>Tay còn chỗ mà cùng món nằm ngay gần thì nhặt luôn cho đầy.</summary>
    private bool FillHand() =>
        Hand is { } hand && hand.So < _sim.CarryLimit
        && Piles(_sim.Region).Where(d => d.Mon == hand.Mon && Distance(d.O) <= 8).OrderBy(d => Distance(d.O)).ToArray().Any(d => Do(RuleIds.Nhat, Here.VungId, d.O));

    private bool Haul()
    {
        if (Hand != null) return false;
        IReadOnlyDictionary<string, int> wanted = Shortage(1);
        foreach ((TrangThaiVung region, TrangThaiDong pile) in _sim.State.Vung.SelectMany(v => Piles(v).Select(d => (v, d)))
            .Where(p => CanPutAway(p.d.Mon))
            .OrderBy(p => !wanted.ContainsKey(p.d.Mon)).ThenBy(p => p.v != _sim.Region).ThenBy(p => Distance(p.d.O)).ToArray())
            if (Do(RuleIds.Nhat, region.VungId, pile.O)) return true;
        return false;
    }

    private bool Harvest() => Crops().Where(IsRipe).Any(c => Do(RuleIds.Gat, Main, c.O) && See($"gặt {c.Cay}"));

    private bool Water() => !_sim.IsRaining && Crops().Where(c => !IsRipe(c) && !c.DaTuoi && !_data.Cay[c.Cay].Ngap).Any(c => Do(RuleIds.Tuoi, Main, c.O));

    // Giống chỉ phố có thì gieo trước, không thì giống thường lấp hết ruộng.
    private bool Sow() => _data.Cay.Values.OrderByDescending(c => _data.PhoCho?.Giong?.ContainsKey(c.Hat) == true).Any(crop => crop.Mua.Contains(_sim.Season) && InBag(crop.Hat) > 0 && FreeFields(crop.Ngap).Any(t =>
        _sim.Execute(new SelectItem(crop.Hat)) == Result.OK && Do(RuleIds.Gieo, Main, t) && See($"gieo {crop.Id}")));

    private bool Fertilize() => _data.CanBang.PhanBon is { } manure && InBag(manure) > 0
        && Crops().Where(c => !IsRipe(c) && !c.DaBon).Any(c => Do(RuleIds.BonPhan, Main, c.O) && See("bón phân"));

    /// <summary>Món nào làng đã dư tới mức người trông xưởng cũng nghỉ thì không làm thêm.</summary>
    private bool RunWorkshops() => Finished(Village).Where(c => _data.CongTrinh[c.Loai].CheBien != null && c.Me == null).OrderBy(c => Distance(c.O))
        .Any(c => _data.CongTrinh[c.Loai].CheBien!.CongThuc.Any(r => !(_sim.InStock(r.Ra.Keys.First()) >= _data.CongTrinh[c.Loai].CheBien!.DuLaNghi) && r.Vao.All(g => _sim.InStock(g.Key) >= g.Value)) && Do(RuleIds.LamXuong, Main, _data.CongTrinh[c.Loai].DoorAt(c.O)) && See($"làm {c.Loai}"));

    private bool Feed() => Finished(Village).Where(c => Village.VatNuoi.Any(a => a.Chuong == c.Id && !a.DaAn && _data.VatNuoi[a.Loai].Foods().Any(f => f.All(g => _sim.InStock(g.Key) >= g.Value)))).Any(c => Do(RuleIds.ChoAn, Main, _data.CongTrinh[c.Loai].DoorAt(c.O)));

    private bool Dig() => _data.BanDo[Village.BanDo].NenHoang.Where(n => Village.NenHoang.FirstOrDefault(p => p.O == n.O) is not { } dug
            || dug.Lop < _data.NenHoang[n.Loai].Lop.Count && !(_data.NenHoang[n.Loai].QuaDem && dug.NgayXongLop == _sim.State.Ngay))
        .Any(n => _data.NenHoang[n.Loai].KichThuoc.TilesFrom(n.O).Any(t => Do(RuleIds.DonNen, Main, t)));

    private bool GiveRelic()
    {
        if (_sim.State.NguoiChoi.Tui.FirstOrDefault(s => Collector(s.Mon) != null) is not { } relic || !MeetPerson(Collector(relic.Mon)!)) return false;
        Read();
        return _sim.Execute(new GiveRelic(relic.Mon)) == Result.OK && See($"chuyện {relic.Mon}");
    }

    /// <summary>Mỗi ngày chào mỗi người một câu.</summary>
    /// <summary>Đủ tiền thì mua cần tốt hơn của người bán; cần mòn quá nửa thì đưa họ sửa. Mỗi ngày một lần.</summary>
    private bool Tackle()
    {
        if (_tackleDay == _sim.State.Ngay) return false;
        RodView? buy = _sim.Rods.FirstOrDefault(r => !r.Owned && r.Rod.Mua is { } price && (_sim.State.SoCa?.Count ?? 0) >= price.SoLoai
            && _sim.State.Xu - SavingsForBuildings() >= price.Xu && (price.Do ?? new Dictionary<string, int>()).All(g => _sim.InStock(g.Key) >= g.Value));
        RodView? mend = _sim.Rods.LastOrDefault(r => r.Owned && r.Left * 2 < r.Rod.Ben && _sim.State.Xu >= r.RepairXu);
        string? seller = _data.CongCu.Values.Select(t => t.Cau?.Mua?.Cua).FirstOrDefault(c => c != null);
        if (buy == null && mend == null || Village.DanLang.All(p => p.Loai != seller)) return false;
        _tackleDay = _sim.State.Ngay;
        if (!MeetPerson(seller!)) return true;
        Read();
        if (buy != null && _sim.Execute(new BuyRod(buy.ToolId)) == Result.OK) See($"mua {buy.ToolId}");
        if (mend != null && _sim.Execute(new RepairRod(mend.ToolId, WithGoods: false)) == Result.OK) See($"sửa {mend.ToolId}");
        return true;
    }

    private int _tackleDay;

    private bool Greet()
    {
        if (Village.DanLang.FirstOrDefault(p => _data.DanLang[p.Loai].Loi != null && !_toldToday.Contains(p.Loai)) is not { } person) return false;
        _toldToday.Add(person.Loai);
        if (!MeetPerson(person.Loai)) return true;
        Read();
        _sim.Execute(new GreetVillager());
        if (_sim.TalkHere()?.Tool is { } tool && _sim.Execute(new TakeTool(tool)) == Result.OK) See($"được {tool}");
        foreach (LoiNho request in _sim.TalkHere()?.Requests ?? [])
            if (Spare(request.Mon) && _sim.Execute(new HelpRequest(request.Id)) == Result.OK) See($"giúp {request.Id}");
        foreach (GopHoi gift in _sim.TalkHere()?.FestivalGifts ?? [])
            if (CanSpare(gift) && _sim.Execute(new GiveToFestival(gift.Id)) == Result.OK) See($"góp {gift.Id}");
        // Chuyện chỉ kể ngày mưa là chuyện mới; các câu khác nhắc việc nên không tính.
        if (_sim.TalkHere()?.Lines[0] is { } line && _data.DanLang[person.Loai].Loi!.First(l => l.Id == line).Khi is { TuNgay: not null, DenNgay: not null } or { TuNgay: not null, Mua: true } or { ThanThiet: not null }) See($"nghe {line}");
        return true;
    }

    /// <summary>Ra gốc đa hay quán nước ngồi tới khi nghe xong kỳ tối nay, không có ai kể thì tới giờ tan.</summary>
    private void Listen()
    {
        if (Here.VungId != Main && !Go(Main, HomeDoor())) return;
        while (Now.Minutes < StoriesFrom) Step(default);
        int heard = _sim.State.ChuyenDaNghe?.Sum(h => h.Ky) ?? 0;
        while (Now.Minutes < StoriesTo && (_sim.State.ChuyenDaNghe?.Sum(h => h.Ky) ?? 0) == heard)
        {
            if (Now.Minutes % 10 == 0 && _sim.WaitingStory?.Speaker is { } teller) MeetPerson(teller);
            Step(default);
        }
        Contribute();
    }

    /// <summary>Góp mọi thứ còn dư sau khi để dành cho các công trình sắp dựng.</summary>
    private void Contribute()
    {
        foreach (string id in _sim.Quests!.Projects.Where(p => p.IsOpen).Select(p => p.Def.Id).ToArray())
        {
            Read();
            while (_sim.Quests.Projects.Single(p => p.Def.Id == id) is var project
                && project.Offers.FirstOrDefault(offer => LeftOver(offer.Key, project.Missing[offer.Key]) >= offer.Value) is { Key: { } item })
                if (_sim.Execute(new Contribute(id, item)) != Result.OK) break;
        }

        // Còn thiếu chút ít thì góp luôn, không ai để dành từng khúc gỗ mà bỏ dở cái đèn.
        int LeftOver(string item, int missing) => item == RuleIds.Xu ? _sim.State.Xu - SavingsForBuildings()
            : _sim.InStock(item) - (missing <= AFewGoods ? 0 : _toBuild.Take(KeepForBuildings).Sum(building => _data.CongTrinh[building].ChiPhi.GetValueOrDefault(item)));
    }

    /// <summary>Chỉ góp cho hội phần dư, sau khi để dành cho các công trình sắp dựng.</summary>
    private bool CanSpare(GopHoi gift) => _sim.State.Xu - SavingsForBuildings() >= gift.Xu && Spare(gift.Mon ?? new Dictionary<string, int>());

    private bool Spare(IReadOnlyDictionary<string, int> goods) =>
        goods.All(m => _sim.InStock(m.Key) - _toBuild.Take(KeepForBuildings).Sum(id => _data.CongTrinh[id].ChiPhi.GetValueOrDefault(m.Key)) >= m.Value);

    /// <summary>Số xu cần giữ để mua ở thuyền phần vật liệu còn thiếu của các công trình sắp dựng.</summary>
    private int SavingsForBuildings() =>
        _toBuild.Take(KeepForBuildings).Sum(id => _data.CongTrinh[id].ChiPhi.Sum(c => _data.Thuyen.Ban.GetValueOrDefault(c.Key) * Math.Max(0, c.Value - Owned(c.Key))));

    /// <summary>Mỗi ngày mang cho mỗi người một món họ thích đang có trong kho, nhiều nhất thì lấy trước. Không có thì thôi.</summary>
    private bool Gift()
    {
        if (Hand != null || Village.DanLang.FirstOrDefault(p => !_giftedToday.Contains(p.Loai) && !_sim.IsHome(p) && LikedInStock(p.Loai) != null) is not { } person) return false;
        _giftedToday.Add(person.Loai);
        string item = LikedInStock(person.Loai)!;
        TrangThaiCongTrinh stock = Finished(Village).First(c => c.Ton?.GetValueOrDefault(item) > 0);
        if (!FaceTile(Main, _data.CongTrinh[stock.Loai].DoorAt(stock.O))) return true;
        Read();
        if (_sim.Execute(new TakeGoods(item)) != Result.OK || !MeetPerson(person.Loai)) return true;   // không gặp thì cất lại vào kho
        Read();
        if (_sim.Execute(new GiveGift(item)) != Result.OK) return true;
        See($"tặng {person.Loai} {item}");
        if (_sim.FriendshipWith(person.Loai) is >= 3 and var level) See($"{person.Loai} thân mức {level}");
        return true;
    }

    private string? LikedInStock(string person) => _data.DanLang[person].Thich?.Where(m => _sim.InStock(m) > 0).MaxBy(_sim.InStock);

    /// <summary>Dư hàng thì lên nhà, thêm gian.</summary>
    private bool _startedHomeless;

    /// <summary>Lo nhà mình khi chẳng thiếu gì cho công trình kế, hoặc đã đón được hộ đầu tiên rồi.</summary>
    // Máy không đi săn nên không dựng gian chỉ để làm đồ săn.
    private bool BuildHome() => _data.CanBang.NhaMinh is { } home && (Shortage(2).Count == 0 || _startedHomeless && Village.DanLang.Count > 0)
        && home.Bac.Select(b => b.CongTrinh).Concat(home.Gian.Where(g => !_data.CongTrinh.Values.Any(c => c.Gian == g.Id && c.LamDo != null)).Select(g => g.Id)).Any(id => _sim.Execute(new ExtendHome(id)) == Result.OK && See($"dựng {id}"));

    private bool Place()
    {
        if (NextToBuild is not { } next || _sim.Missing(next).Count > 0) return false;
        if (!RegionsFor(_data.CongTrinh[next]).Any(region => GoToSite(next, region))) return false;
        Tile site = SiteFor(next)!.Value;
        Read();
        _sim.Execute(new PlaceBuilding(next, site));
        _toBuild.Remove(next);
        News($"đặt {next}");
        return true;
    }

    /// <summary>Trong làng trước, hết chỗ mới sang sông. Nhà ở thì dựng cùng bên với nơi làm của hộ đang chờ về.</summary>
    private IEnumerable<string> RegionsFor(CongTrinh def)
    {
        IEnumerable<TrangThaiVung> open = _sim.State.Vung.Where(v => CanReach(v.VungId) && _data.BanDo[v.BanDo].DungNha).OrderBy(v => v.VungId != Main);
        if (def.Nguoi != null && _data.DanLang.Values.Where(d => d.VeKhi is { OCung: null } && _sim.State.Vung.All(v => v.DanLang.All(p => p.Loai != d.Id))).OrderBy(d => d.VeKhi!.ThuTu)
            .SelectMany(d => open.Where(v => Finished(v).Any(c => c.Loai == d.VeKhi!.CongTrinh))).FirstOrDefault() is { } work)
            open = open.OrderBy(v => v != work);
        return open.Select(v => v.VungId).ToArray();
    }

    private bool GoToSite(string id, string region)
    {
        if (region == Main ? !Go(Main, HomeDoor()) : Here.VungId != region && !Go(region, Entrance(region))) return false;
        return SiteFor(id) != null;
    }

    /// <summary>Chỗ đặt được gần kho nhất, không có kho thì gần lối vào vùng.</summary>
    private Tile? SiteFor(string id)
    {
        BanDo map = _data.BanDo[Here.BanDo];
        Tile center = Here.CongTrinh.FirstOrDefault(c => c.Ton != null)?.O ?? map.LoiVao;
        return new TileSize(map.KichThuoc.Cols, map.KichThuoc.Rows).TilesFrom(new Tile(0, 0)).OrderBy(t => Math.Abs(t.X - center.X) + Math.Abs(t.Y - center.Y))
            .Where(t => _sim.Check(new PlaceBuilding(id, t)) == Result.OK).Select(t => (Tile?)t).FirstOrDefault();
    }

    /// <summary>
    /// Ngày phiên ở phố: bán cho lái buôn phần hàng dư còn được đủ giá và con vật đã lớn, mua giống chỉ phố có.
    /// Phần quá hạn để lại cho thuyền và chợ làng, mỗi nơi một hạn riêng.
    /// </summary>
    private bool VisitTown()
    {
        if (_data.PhoCho is not { } town || _sim.Town is not { IsMarketNow: true } || _wentToTown || Hand != null || !CanReach(town.Vung)
            || town.Nguoi.FirstOrDefault(p => p.LaiBuon) is not { } trader) return false;
        _wentToTown = true;
        if (!FaceTile(town.Vung, trader.O) || _sim.StallHere() is not { } stall) return true;
        Read();
        // Hàng đang hiếm trước; hết phần giá cao thì món đó về giá thường.
        for (int round = 0; round < 2; round++)
            foreach (Want want in _sim.StallHere()!.Wants)
                if (Math.Min(Spare([want.Item])[want.Item], want.Full ?? want.Amount) is > 0 and var amount && _sim.Execute(new SellWare(want.Item, amount)) == Result.OK)
                    See("bán ở phố");
        foreach (AnimalSale sale in _sim.StallHere()!.Animals ?? [])
        {
            VatNuoi def = _data.VatNuoi[sale.Species];
            // Giữ lại đàn để đẻ và lấy trứng: gà vịt ba con, heo một nái, trâu một đôi.
            int keep = def.Ap != null ? 3 : def.BanThit == null ? 2 : 1;
            if (Village.VatNuoi.Count(a => a.Loai == sale.Species && a.DaBan != true) <= keep) continue;
            bool meat = def.BanThit != null;
            if (_sim.Execute(new SellAnimal(sale.Id, meat, Confirmed: true)) == Result.OK) See($"bán {sale.Species}");
        }
        foreach ((string seed, _) in town.Giong ?? new Dictionary<string, HangSap>())
            if (_data.CropFrom(seed) is { } crop && crop.Mua.Contains(_sim.Season))
                while (InBag(seed) < FreeFields(crop.Ngap).Count() && _sim.Execute(new BuyWare($"{RuleIds.BanHat}:{seed}")) == Result.OK) See($"mua {seed}");
        return true;
    }

    /// <summary>Có chợ phố để bán thì ấp trứng cho đàn đông, dư xu thì nới chuồng. Mỗi ngày một lượt.</summary>
    private bool TendCoops()
    {
        if (_data.PhoCho == null || _tendDay == _sim.State.Ngay || Hand != null) return false;
        bool Wants(TrangThaiCongTrinh coop)
        {
            CongTrinh def = _data.CongTrinh[coop.Loai];
            bool widen = coop.Noi != true && def.NoiChuong is { } more && _sim.State.Xu - SavingsForBuildings() >= more.Gia;
            bool brood = Village.VatNuoi.Where(a => a.Chuong == coop.Id).GroupBy(a => a.Loai)
                .Any(g => _data.VatNuoi[g.Key].Ap is { } eggs && _sim.InStock(eggs.Mon) >= eggs.So && g.Count() < def.CapacityOf(g.Key, coop.Noi == true));
            return widen || brood;
        }
        if (Finished(Village).FirstOrDefault(Wants) is not { } target) return false;
        _tendDay = _sim.State.Ngay;
        if (!FaceTile(Main, _data.CongTrinh[target.Loai].DoorAt(target.O)) || _sim.CoopHere() is not { } here) return true;
        Read();
        foreach (CoopKind kind in here.Kinds)
            if (kind.Brood != null && _sim.Execute(new SetBrood(kind.Species)) == Result.OK) See($"ấp {kind.Species}");
        if (here.WidenPrice is { } price && !here.Widened && _sim.State.Xu - SavingsForBuildings() >= price && _sim.Execute(new WidenCoop()) == Result.OK)
            See($"nới {here.BuildingId}");
        return true;
    }

    /// <summary>Ngày phiên thì đem phần dư ra chợ một lần.</summary>
    private bool Market()
    {
        if (!_sim.IsMarketDay || _marketToday || MarketPlace() is not var (region, market)) return false;
        _marketToday = true;
        if (!FaceTile(region.VungId, _data.CongTrinh[market.Loai].DoorAt(market.O)) || _sim.ShopHere() is not { IsMarket: true } shop) return false;
        Read();
        if (Sell(shop.ThuMua)) See("bán ở chợ");
        return true;
    }

    private (TrangThaiVung Region, TrangThaiCongTrinh Market)? MarketPlace() => _sim.State.Vung.Where(v => CanReach(v.VungId))
        .SelectMany(v => Finished(v).Where(c => _data.CongTrinh[c.Loai].PhienCho != null).Select(c => ((TrangThaiVung, TrangThaiCongTrinh)?)(v, c))).FirstOrDefault();

    private bool Sell(IReadOnlyDictionary<string, int> prices) =>
        Spare(prices.Keys).Count(s => s.Value > 0 && _sim.Execute(new SellGoods(s.Key, s.Value)) == Result.OK) > 0;

    /// <summary>Mỗi chuyến thuyền ra bến một lần: bán phần dư nếu làng chưa có chợ, rồi mua mạ, hạt đậu, vật liệu cho công trình kế tiếp, gà theo số tiền có.</summary>
    private bool Trade()
    {
        if (!_sim.BoatIsHere || _tradedToday) return false;
        Dictionary<string, int> spare = MarketPlace() == null ? Spare(_data.Thuyen.ThuMua.Keys) : [];
        if (spare.Sum(s => s.Value * _data.Thuyen.ThuMua[s.Key]) + _sim.State.Xu == 0) return false;
        _tradedToday = true;
        (TrangThaiVung region, Tile pier) = _sim.State.Vung.Select(v => (v, _data.BanDo[v.BanDo].BenDo)).Where(p => p.BenDo != null).Select(p => (p.v, p.BenDo!.Value)).First();
        if (!Go(region.VungId, pier)) return false;
        Read();
        if (MarketPlace() == null && Sell(_data.Thuyen.ThuMua)) See("bán hàng");
        foreach (Cay crop in _data.Cay.Values.OrderByDescending(c => c.Ngap))
        {
            string season = crop.Mua.Contains(_sim.Season) ? _sim.Season : crop.Mua[0];
            int fields = _data.BanDo[Village.BanDo].Nen.Sum(row => row.Count(c => _data.GroundOf(c, season) is { Gieo: true } ground && ground.Ngap == crop.Ngap));
            while (InBag(crop.Hat) + Crops().Count(c => c.Cay == crop.Id) + _data.Thuyen.LoBan <= fields && crop.Hat != CornSeed
                && _sim.Execute(new BuyItem(crop.Hat, _data.Thuyen.LoBan)) == Result.OK) See($"mua {crop.Hat}");
        }
        if (NextToBuild is { } next)
            foreach (string item in _sim.Missing(next).Keys)
                while (_sim.Missing(next).ContainsKey(item) && _sim.Execute(new BuyItem(item, _data.Thuyen.LoBanVatLieu)) == Result.OK) See($"mua {item}");
        while (Village.VatNuoi.Count > 0 && _sim.Season != CornSeason && _sim.InStock(Corn) < CornForAnimals && _sim.Execute(new BuyItem(Corn, _data.Thuyen.LotOf(_data.Mon[Corn]))) == Result.OK) See($"mua {Corn}");
        foreach (string animal in _data.Thuyen.BanVatNuoi.Keys)
            while (_sim.Execute(new BuyAnimal(animal)) == Result.OK) See($"mua {animal}");
        BuyTreats();
        return true;
    }

    /// <summary>
    /// Còn xu sau khi để dành cho công trình kế tiếp thì mua thứ làm đẹp làng, mỗi loại vài món một chuyến: thứ gì làng chưa có thì trước.
    /// Mua xong là đặt ngay, không chờ công trình đang gom.
    /// </summary>
    private void BuyTreats()
    {
        Dictionary<string, int> boat = _data.Thuyen.Ban.ToDictionary();
        int saving = SavingsForBuildings();
        bool Buy(string item) => _sim.State.Xu - saving >= boat[item] * _data.Thuyen.LotOf(_data.Mon[item])
            && _sim.Execute(new BuyItem(item, _data.Thuyen.LotOf(_data.Mon[item]))) == Result.OK && See($"mua {item}");
        // Có sẵn nhiều hơn phần mọi thứ sắp dựng cần thì khỏi mua.
        bool IsSpare(string item, int amount) => _sim.InStock(item) >= amount + _toBuild.Sum(id => _data.CongTrinh[id].ChiPhi.GetValueOrDefault(item));

        foreach (string liked in _data.DanLang.Values.SelectMany(d => d.Thich ?? []).Where(boat.ContainsKey).Distinct())
            for (int i = 0; i < TreatsPerTrip; i++) Buy(liked);
        for (int i = 0; i < TreatsPerTrip; i++)
            foreach (string id in _data.CanBang.DungDuoc.Where(id => _data.CongTrinh[id] is { SoDem: 0 } def && def.CapLang <= _sim.Level && def.ChiPhi.Keys.All(boat.ContainsKey)))
                if (_data.CongTrinh[id].ChiPhi.All(cost => IsSpare(cost.Key, cost.Value) || Buy(cost.Key))) _toBuild.Insert(0, id);
    }

    /// <summary>Gom món còn thiếu cho công trình kế tiếp, rồi các công trình sau nữa tùy người chơi tính xa tới đâu.</summary>
    private bool Gather()
    {
        for (int ahead = 1; ahead <= style.PlansAhead; ahead++)
            foreach (string item in Shortage(ahead).Keys.Concat(ahead == style.PlansAhead ? ForWorkshops() : []))
                foreach (TaiNguyen resource in _data.TaiNguyen.Values.Where(r => r.Ra.ContainsKey(item)))
                    foreach (TrangThaiVung region in _sim.State.Vung.Where(v => CanReach(v.VungId)).OrderBy(v => v != _sim.Region))
                        if (Nearest(region, resource).Any(t => Do(resource.Viec, region.VungId, t))) return true;
        return false;
    }

    /// <summary>Nguyên liệu nhặt ngoài đất được mà xưởng đang thiếu cho một ngày làm, như đất sét cho lò gạch.</summary>
    private IEnumerable<string> ForWorkshops() => Finished(Village).Select(c => _data.CongTrinh[c.Loai].CheBien).OfType<CheBien>()
        .SelectMany(work => work.CongThuc.SelectMany(r => r.Vao).Where(g => Owned(g.Key) < g.Value * work.SoMe)).Select(g => g.Key).Distinct();

    /// <summary>Cua ốc: gần trước, hết vùng này thì sang vùng kia.</summary>
    private bool Catch() => Hand == null && _sim.State.Vung.Where(v => CanReach(v.VungId)).OrderBy(v => v != _sim.Region).Any(region =>
        _data.TaiNguyen.Values.Where(r => r.MocLai?.Phan != null && !r.Ra.ContainsKey("la_thuoc")).Any(r => (r.CanCongCu == null || _sim.State.CongCu.Contains(r.CanCongCu)) && Nearest(region, r).Any(t => Do(r.Viec, region.VungId, t) && See($"bắt {r.Ra.Keys.First()}"))));

    /// <summary>Từ cấp 3, gom vật liệu là việc cả ngày không hết. Đang có loài chưa câu được bao giờ thì thử câu đã, được rồi mới đi gom.</summary>
    private bool FishBeforeLongWork() => _sim.Level >= LongWorkLevel && Hand == null && HasNewFish() && Fish(HasNewFish);

    private bool HasNewFish() => _data.Ca.Any(f => !_seen.Contains($"câu {f.Mon}") && (f.Size() == 0 || _sim.Rods.Any(r => r.Owned && r.Left > 0)) && f.Nuoc.Any(water => f.Bites(water, _sim.Season, Now, _sim.IsRaining)));

    /// <summary>Câu ở chỗ gần nhất trong làng, được con nào thì cất con đó khi đổi loài hoặc đầy tay. Hết muốn câu thì thôi sớm.</summary>
    private bool Fish(Func<bool>? wants = null)
    {
        if (_fishToday >= FishPerDay || !_sim.State.CongCu.Contains(_data.CanBang.CanCongCu[RuleIds.CauCa]) || Here.VungId != Main && !Go(Main, HomeDoor())) return false;
        // Hàng rào, cây cảnh có khi quây kín một đoạn bờ, nên chỉ tính chỗ đi tới được.
        IReadOnlyDictionary<Tile, int> reach = Paths.DistancesFrom(Standing, IsPassable);
        Tile[] water = [.. new TileSize(_sim.Map.Cols, _sim.Map.Rows).TilesFrom(new Tile(0, 0))
            .Where(t => _sim.Map.GroundAt(t).Cau && Paths.Neighbors(t).Any(reach.ContainsKey))];
        // Cần mòn thì sửa bằng tre nếu kho có; không thì đành câu cá nhỏ.
        foreach (RodView rod in _sim.Rods.Where(r => r.Owned && r.Left * 2 < r.Rod.Ben))
            if (_sim.Execute(new RepairRod(rod.ToolId, WithGoods: true)) == Result.OK) See($"sửa {rod.ToolId}");
        while (_fishToday < FishPerDay && wants?.Invoke() != false && Aim(water))
        {
            _sim.Execute(new Interact());
            if (_sim.State.NguoiChoi.CauCa == null)   // cần hỏng, con vừa và to bỏ đi
            {
                _fishToday++;
                continue;
            }
            while (_sim.State.NguoiChoi.CauCa?.IsBiting() == false) Step(default);
            Wait(ReactSeconds);
            string hooked = _sim.State.NguoiChoi.CauCa!.Mon;
            _sim.Execute(new Interact());
            while (_sim.Fight is { } fight)   // cá vừa bấm đều tay, cá to đợi sủi bọt
            {
                if (fight.Size >= 2) while (_sim.Fight is { Bubbling: false }) Step(default);
                Wait(ReactSeconds);
                if (_sim.Fight != null) _sim.Execute(new Interact());
            }
            See($"câu {hooked}");
            _fishToday++;
            Think();
        }
        return true;
    }

    /// <summary>Như người chơi thật: tìm chỗ đứng quăng được vào bóng cá; không thấy bóng nào thì quăng chỗ nước gần nhất.</summary>
    private bool Aim(Tile[] water)
    {
        bool OnShadow() => _sim.PeekInteract() is { ActionId: RuleIds.CauCa } hint && _sim.Shadows.Any(s => s.Tile == hint.Tile);
        if (OnShadow()) return true;
        IEnumerable<Tile> near = water.Where(t => _sim.Shadows.Any(s => Math.Max(Math.Abs(s.Tile.X - t.X), Math.Abs(s.Tile.Y - t.Y)) <= 2)).OrderBy(Distance).Take(4);
        if (near.Any(t => FaceTile(Main, t) && OnShadow())) return true;
        return water.OrderBy(Distance).Take(3).Any(t => FaceTile(Main, t) && _sim.PeekInteract()?.ActionId == RuleIds.CauCa);
    }

    /// <summary>Chỉ còn thiếu đúng món dân làng đang gánh về thì đứng chờ, không ai đi ngủ lúc đó.</summary>
    private bool WaitForHelper()
    {
        if (NextToBuild is not { } next || Village.DanLang.All(p => p.Viec == null)) return false;
        IReadOnlyDictionary<string, int> missing = _sim.Missing(next);
        if (missing.Count == 0 || missing.Any(m => Village.DanLang.Where(p => p.Viec?.Mon == m.Key).Sum(p => p.Viec!.OnShoulder() + p.Viec.ToPickUp()) < m.Value)) return false;
        for (int i = 0; i < _data.CanBang.BuocMoiGiay; i++) Step(default);
        return true;
    }

    // ---- Tính toán ----

    private string? NextToBuild => _toBuild.FirstOrDefault(id => _data.CongTrinh[id].CapLang <= _sim.Level);

    /// <summary>Món còn thiếu cho chừng đó công trình kế tiếp, đã trừ hàng nằm trên đất và trên tay.</summary>
    private Dictionary<string, int> Shortage(int buildings) => _toBuild.Take(buildings).SelectMany(id => _data.CongTrinh[id].ChiPhi)
        .GroupBy(c => c.Key).Select(g => (g.Key, Left: g.Sum(c => c.Value) - Owned(g.Key))).Where(m => m.Left > 0).ToDictionary(m => m.Key, m => m.Left);

    /// <summary>Hàng của làng và của mình, không tính kho, tay, đất và đống rơi ngoài làng của hàng xóm.</summary>
    private int Owned(string item) => _sim.State.Total(item) - (_sim.State.BanChoi ?? []).Sum(b => (b.Than.Tay?.Mon == item ? b.Than.Tay.So : 0) + (b.Kho?.GetValueOrDefault(item) ?? 0))
        - _sim.State.Vung.Sum(v => v.Dong.Where(d => d.Mon == item && (IsNeighbours(v, d.O) || v == Village && _sim.State.BanChoi != null && !_data.BanChoi.DatLang.Contains(d.O))).Sum(d => d.So));

    /// <summary>Phần trong kho không cần cho việc dựng nhà, nấu ăn và nuôi gà, làm tròn xuống theo lô bán.</summary>
    private Dictionary<string, int> Spare(IEnumerable<string> items)
    {
        Dictionary<string, int> needed = _toBuild.Take(KeepForBuildings).SelectMany(id => _data.CongTrinh[id].ChiPhi).GroupBy(c => c.Key).ToDictionary(g => g.Key, g => g.Sum(c => c.Value));
        needed[Corn] = needed.GetValueOrDefault(Corn) + CornForAnimals;
        foreach (CheBien work in _sim.State.Vung.SelectMany(Finished).Select(c => _data.CongTrinh[c.Loai].CheBien).OfType<CheBien>())
            foreach ((string item, int keep) in work.DeLai ?? new Dictionary<string, int>())
                needed[item] = Math.Max(needed.GetValueOrDefault(item), keep + work.CongThuc.Sum(r => r.Vao.GetValueOrDefault(item)) * work.SoMe);
        return items.ToDictionary(item => item, item => Math.Max(0, _sim.InStock(item) - needed.GetValueOrDefault(item)) / _data.Thuyen.LoThuMua * _data.Thuyen.LoThuMua);
    }

    private void Think() => Wait(style.ThinkSeconds);

    private void Read() => _seconds += style.ReadSeconds;

    protected override void Step(MoveInput move)
    {
        base.Step(move);
        if (_withCompanions) ReadEvents();
    }

    // ---- Sổ ghi ----

    private void ReadEvents()
    {
        foreach (IGameEvent e in _sim.DrainEvents())
        {
            if (e is CompanionStuck stuck) Problems.Add(stuck);
            if (e is CompanionDid { What: ActionDone done }) Did[done.ActionId] = Did.GetValueOrDefault(done.ActionId) + 1;
            if (e is HaulDelivered haul) Hauls.Add(haul);
            if (e is GoodsSold goods) Income.Add((_sim.State.Ngay, goods.ItemId, goods.Earned));
            if (e is AnimalSold animal) Income.Add((_sim.State.Ngay, animal.AnimalId, animal.Xu));
            if (e is QuestDone { QuestId: var quest }) { Quests.Add((_sim.State.Ngay, quest)); News($"việc {quest}"); }
            if (e is StoryHeard { ThreadId: var thread }) News($"nghe {thread}");
            if (e is DailyTaskDone) TasksDone++;
            if (e is ProjectFunded { ProjectId: var project }) { Quests.Add((_sim.State.Ngay, $"góp đủ {project}")); News($"góp đủ {project}"); }
            if (e is VillagerArrived { VillagerId: var person }) News($"{person} về");
            if (e is VillageLevelUp { Level: var level }) News($"làng cấp {level}");
            if (e is BuildingChanged { BuildingId: var id } && _sim.State.Vung.SelectMany(Finished).FirstOrDefault(c => c.Id == id) is { } built) News($"xong {built.Loai}");
        }
    }

    private void News(string what) => _news.Add(what);

    /// <summary>Chỉ lần đầu mới là chuyện mới.</summary>
    private bool See(string what)
    {
        if (_seen.Add(what)) News(what);
        return true;
    }

    private string Stock() => string.Join(" ", _data.Mon.Keys.Where(m => _sim.InStock(m) > 0).Select(m => $"{m} {_sim.InStock(m)}")) + $", {_sim.State.Xu} xu";
}
