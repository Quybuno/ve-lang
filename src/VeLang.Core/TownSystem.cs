using VeLang.Data;

namespace VeLang.Core;

/// <summary>Một dòng bán ở quầy trước mặt.</summary>
/// <param name="Id">Đưa lại cho lệnh mua hoặc mặc cả, dạng <c>loại:khóa</c>.</param>
/// <param name="Kind">Một trong <c>hat</c>, <c>hang_la</c>, <c>ren</c>, <c>may</c>, <c>nhuom</c>, <c>an</c>, <c>tin</c>, <c>sap</c>.</param>
/// <param name="Key">Món, đồ, công cụ, màu hoặc món ăn.</param>
/// <param name="Left">Còn chừng này, -1 là không giới hạn.</param>
/// <param name="Mood">Người bán còn bớt được tới đâu: <c>con_du</c>, <c>gan_sat</c>, <c>het_co</c>, <c>doi</c>. Null khi chưa trả giá, hoặc món không mặc cả.</param>
/// <param name="CanWalk">Còn làm bộ bỏ đi được.</param>
public sealed record Ware(string Id, string Kind, string Key, int Price, int Left, bool CanHaggle, bool CanWalk, string? Mood);

/// <summary>Món người này đang mua.</summary>
/// <param name="Amount">Còn nhận chừng này.</param>
/// <param name="Full">Lái buôn mua mọi hàng: còn chừng này đơn vị đủ giá hôm nay, mua mấy cũng được. Null là chỉ mua đúng món đang cần.</param>
public sealed record Want(string Item, int Price, int Amount, int? Full = null);

/// <summary>Một con của làng mà lái buôn chịu mua.</summary>
/// <param name="LivePrice">Giá bán sống ở tuổi này, null nếu chưa bán được.</param>
/// <param name="LiveLeft">Phiên này còn mua sống chừng này con loài ấy.</param>
public sealed record AnimalSale(int Id, string Species, string? Name, int? LivePrice, int LiveLeft, int? MeatPrice, int MeatLeft);

/// <summary>Quầy đang đứng trước mặt ở phố.</summary>
/// <param name="Person">Id người bán, <see cref="RuleIds.SapVang"/> là cái sạp không người.</param>
/// <param name="Scarce">Hôm nay người này mua hàng đang hiếm.</param>
/// <param name="News">Tin vừa nghe hôm nay, null khi chưa nghe.</param>
public sealed record Stall(
    string Person, bool IsMarket, int Friendship, string? Line, IReadOnlyList<Ware> Wares, IReadOnlyList<Want> Wants, bool Scarce, string? GiftItem, string? News,
    IReadOnlyList<AnimalSale>? Animals = null);

/// <summary>Phố chợ lúc này.</summary>
/// <param name="People">Người đang đứng ở vùng này, rỗng khi không ở phố.</param>
/// <param name="NextMarketDay">Ngày phiên kế tiếp.</param>
/// <param name="SapIsBare">Sạp không người đã hết hàng.</param>
/// <param name="Visited">Những vùng đã đặt chân tới.</param>
public sealed record TownNow(IReadOnlyList<TownPerson> People, bool IsMarketNow, bool IsMarketDay, int NextMarketDay, bool SapIsBare, IReadOnlyList<string> Visited);

/// <summary>Người đang đứng ở phố lúc này, để phần hình vẽ.</summary>
public sealed record TownPerson(string Id, Tile Tile, string? Dang = null);

/// <summary>
/// Phố chợ: phiên chợ, năm người ở phố, mặc cả, hàng lạ, hàng đang hiếm, rèn, may, hàng quà, tin đồn và cái sạp không người.
/// Mục 7 của MILESTONE_6_PLAN.md. Mọi thứ đổi theo ngày suy từ số ngày và <see cref="Dice"/>, nên cùng bản lưu thì cùng kết quả.
/// </summary>
internal sealed class TownSystem(
    GameData data, GameState game, TimeSystem time, CalendarSystem calendar, FriendshipSystem friends, BagSystem bag, List<IGameEvent> events)
{
    private const int NotTold = 0;

    private PhoCho Town => data.PhoCho!;

    public bool IsOn => data.PhoCho != null;

    public TrangThaiPho State => game.Pho!;

    public void Open()
    {
        if (!IsOn) return;
        game.Pho ??= new TrangThaiPho(ngay: game.Ngay);
        Today();
    }

    /// <summary>Sang ngày khác thì bỏ mọi thứ chỉ tính trong một ngày.</summary>
    private void Today()
    {
        if (State.Ngay == game.Ngay) return;
        State.Ngay = game.Ngay;
        State.TraGiaList.Clear();
        State.DaMuaList.Clear();
        State.DaDuaList.Clear();
        State.DaChaoList.Clear();
        State.Tin = NotTold;
    }

    // ---- Lịch ----

    private int DayOfSeason(int day) => data.ThoiTiet.DayOfSeason(day);

    public bool IsMarketDay(int day) => IsOn && Town.NgayPhien.Contains(DayOfSeason(day));

    public bool IsMarketNow => IsMarketDay(game.Ngay) && time.Now >= Town.Tu && time.Now < Town.Den;

    public int NextMarketDay
    {
        get
        {
            int day = game.Ngay + 1;
            while (!IsMarketDay(day)) day++;
            return day;
        }
    }

    /// <summary>Số phiên đã họp trước ngày này, đếm từ đầu ván.</summary>
    private int MarketIndex(int day) => Enumerable.Range(1, day - 1).Count(IsMarketDay);

    // ---- Người ----

    private bool Here(TrangThaiVung region) => IsOn && region.VungId == Town.Vung;

    private bool IsOut(NguoiPho p) => time.Now >= p.Tu && time.Now < p.Den;

    public IReadOnlyList<TownPerson> People(TrangThaiVung region) => !Here(region) ? [] :
        [.. Town.Nguoi.Where(IsOut).Select(p => new TownPerson(p.Id, p.O, p.Dang)), .. IsMarketNow ? (TownPerson[])[new TownPerson(RuleIds.SapVang, Town.Sap.O)] : []];

    /// <summary>Id người, hoặc cái sạp, ở ô này.</summary>
    public string? At(TrangThaiVung region, Tile t) => !Here(region) ? null : People(region).FirstOrDefault(p => p.Tile == t)?.Id;

    private NguoiPho? Person(string id) => Town.Nguoi.FirstOrDefault(p => p.Id == id);

    public bool SapIsBare => Town.Sap.Mon.All(g => Sold(g.Key) >= g.Value.So);

    // ---- Hàng ----

    public IReadOnlyList<MonLa> NewWares(int day)
    {
        if (!IsMarketDay(day)) return [];
        int count = Town.HangLa.Mon.Count, first = MarketIndex(day) * Town.HangLa.MoiPhien;
        return [.. Enumerable.Range(first, Town.HangLa.MoiPhien).Select(i => Town.HangLa.Mon[i % count])];
    }

    /// <summary>Những món phố đang hiếm ở phiên rơi vào ngày này.</summary>
    public IReadOnlyList<string> Scarce(int day)
    {
        if (!IsMarketDay(day) || !Town.HangHiem.Mon.TryGetValue(data.ThoiTiet.SeasonOf(day), out IReadOnlyList<string>? items)) return [];
        int first = MarketIndex(day) * Town.HangHiem.SoMon;
        return [.. Enumerable.Range(first, Town.HangHiem.SoMon).Select(i => items[i % items.Count])];
    }

    private int ScarcePrice(string item) => (int)Math.Ceiling(data.Thuyen.ThuMua[item] * Town.HangHiem.Gap);

    private int Sold(string id) => State.DaMuaList.Find(s => s.Mon == id)?.So ?? 0;

    private int Given(string item) => State.DaDuaList.Find(s => s.Mon == item)?.So ?? 0;

    private static void Count(List<SoHang> list, string key, int amount)
    {
        int index = list.FindIndex(s => s.Mon == key);
        if (index < 0) list.Add(new SoHang(key, amount));
        else list[index] = list[index] with { So = list[index].So + amount };
    }

    private int Forged(string tool) => game.NguoiChoi.Ren?.FirstOrDefault(s => s.Mon == tool)?.So ?? 0;

    /// <summary>Giá niêm yết của một món mặc cả được, null nếu người này không bán nó lúc này.</summary>
    private (int Price, int Left)? Listed(NguoiPho p, string kind, string key)
    {
        double friendly = 1 - p.GiamThan * Math.Min(2, friends.LevelOf(p.Id));
        int? price = null;
        int left = 1;
        switch (kind)
        {
            case RuleIds.BanHangLa when NewWares(game.Ngay).FirstOrDefault(w => w.Id == key) is { } thing:
                price = thing.Gia;
                left = State.HangDaMua.Contains(key) ? 0 : 1;
                break;
            case RuleIds.BanRen when Town.Ren.CongCu.Contains(key) && Forged(key) < Town.Ren.Gia.Count:
                price = Town.Ren.Gia[Forged(key)];
                break;
            case RuleIds.BanMay when key == Town.May.AoBong:
                price = Town.May.GiaAoBong;
                left = game.CongCu.Contains(key) ? 0 : 1;
                break;
        }
        return price is { } value ? ((int)Math.Round(value * friendly), left) : null;
    }

    private int Seed(string id) => Dice.NumberOf(id);

    /// <summary>Giá thấp nhất người này chịu bán hôm nay.</summary>
    private int Floor(NguoiPho p, string id, int price)
    {
        double roll = Dice.Roll(game.Ngay, Seed(p.Id), Seed(id));
        return (int)Math.Ceiling(price * (1 - p.BotToiDa * (0.5 + roll / 2)));
    }

    private int Patience(NguoiPho p, string id) =>
        p.KienNhan + (friends.LevelOf(p.Id) >= 2 ? 1 : 0) - (Dice.Roll(game.Ngay, Seed(id), Seed(p.Id)) < 0.3 ? 1 : 0);

    private TraGia? Talked(string id) => State.TraGiaList.Find(t => t.Mon == id);

    private string Mood(NguoiPho p, string id, int price, TraGia talk)
    {
        if (talk.Doi) return RuleIds.MatDoi;
        int floor = Floor(p, id, price);
        if (talk.Gia <= floor || talk.Lan >= Patience(p, id)) return RuleIds.HetCo;
        return talk.Gia - floor <= (price - floor) * 0.35 ? RuleIds.GanSat : RuleIds.ConDu;
    }

    private Ware Haggled(NguoiPho p, string kind, string key)
    {
        (int price, int left) = Listed(p, kind, key)!.Value;
        string id = $"{kind}:{key}";
        TraGia? talk = Talked(id);
        return new Ware(id, kind, key, talk?.Gia ?? price, left, CanHaggle: left > 0 && talk?.Doi != true,
            CanWalk: left > 0 && talk is { Doi: false, Goi: false }, talk == null ? null : Mood(p, id, price, talk));
    }

    private static Ware Fixed(string kind, string key, int price, int left = -1) => new($"{kind}:{key}", kind, key, price, left, CanHaggle: false, CanWalk: false, Mood: null);

    private IEnumerable<Ware> WaresOf(NguoiPho p)
    {
        foreach (string kind in p.Ban)
            switch (kind)
            {
                case RuleIds.BanHat:
                    foreach ((string seed, int price) in data.Thuyen.Ban)
                        if (data.CropFrom(seed) is { } crop && calendar.IsInSeason(crop))
                            yield return Fixed(kind, seed, (int)Math.Ceiling(price * Town.Hat.Gap));
                    // Hạt chỉ người này có, mỗi phiên một số khóm.
                    if (IsMarketNow)
                        foreach ((string seed, HangSap goods) in Town.Giong ?? new Dictionary<string, HangSap>())
                            if (data.CropFrom(seed) is { } crop && calendar.IsInSeason(crop))
                                yield return Fixed(kind, seed, goods.Gia, goods.So - Sold(seed));
                    break;
                case RuleIds.BanCung:
                    foreach (CongCu bow in data.CongCu.Values.Where(t => t.Cung?.Mua?.Cua == p.Id))
                        if (!game.CongCuList.Contains(bow.Id))
                        {
                            // Đã cầm cung thì người ta mới làm cho cây tốt hơn.
                            if (data.CongCu.Values.Any(t => t.Cung != null && game.CongCuList.Contains(t.Id))) yield return Fixed(kind, bow.Id, bow.Cung!.Mua!.Xu);
                        }
                        else if (bow.Cung!.Sua.Xu > 0 && RodSystem.WearOf(game, bow.Id) is > 0 and var wear)
                            yield return Fixed(RuleIds.SuaCung, bow.Id, (bow.Cung.Sua.Xu * wear + bow.Cung.Ben - 1) / bow.Cung.Ben);
                    break;
                case RuleIds.BanHangLa:
                    foreach (MonLa thing in NewWares(game.Ngay)) yield return Haggled(p, kind, thing.Id);
                    break;
                case RuleIds.BanRen:
                    foreach (string tool in Town.Ren.CongCu)
                        if (Listed(p, kind, tool) != null) yield return Haggled(p, kind, tool);
                    break;
                case RuleIds.BanMay:
                    yield return Haggled(p, kind, Town.May.AoBong);
                    foreach (string color in data.DangNguoi.EveryShirt)
                        if (color != game.NhanVat.MauAo) yield return Fixed(RuleIds.BanNhuom, color, Town.May.GiaNhuom);
                    break;
                case RuleIds.BanAn:
                    yield return Fixed(kind, Town.An.Mon, Town.An.Gia);
                    break;
                case RuleIds.BanTin:
                    yield return Fixed(kind, RuleIds.BanTin, Town.Tin.Gia, State.Tin == NotTold ? 1 : 0);
                    break;
            }
    }

    /// <summary>Giá gốc của mọi món làng bán được: giá thuyền, cộng những món chỉ chợ mua.</summary>
    private IEnumerable<KeyValuePair<string, int>> BasePrices() =>
        data.Thuyen.ThuMua.Concat(data.CongTrinh.Values.SelectMany(c => c.PhienCho?.ThuMua ?? new Dictionary<string, int>()));

    private bool IsTrader(NguoiPho p) => IsMarketNow && p.LaiBuon;

    private IEnumerable<Want> WantsOf(NguoiPho p)
    {
        // Ngày phiên, lái buôn mua mọi hàng, hàng đang hiếm thì giá cao trong hạn riêng; ngày thường ai cần món nào thì mua món ấy.
        if (IsTrader(p))
        {
            HashSet<string> taken = [];
            foreach (string item in Scarce(game.Ngay))
                if (Town.HangHiem.NhieuNhat - Given(item) is > 0 and var room && taken.Add(item))
                    yield return new Want(item, ScarcePrice(item), room);
            foreach ((string item, int price) in BasePrices())
                if (taken.Add(item)) yield return new Want(item, price, int.MaxValue, game.FullPriceLeft(data.Thuyen, SaleBook.Town, item));
        }
        else
            foreach ((string item, int need) in p.Can ?? new Dictionary<string, int>())
                if (Given(item) < need) yield return new Want(item, p.Tra![item], need - Given(item));
    }

    /// <summary>Con vật trong chuồng của làng mà lái buôn chịu mua, chưa bán.</summary>
    private IEnumerable<AnimalSale> AnimalsForSale()
    {
        foreach (TrangThaiVung region in game.VungList.Where(v => v.LangId == game.NguoiChoi.LangId))
            foreach (TrangThaiVatNuoi animal in region.VatNuoiList.Where(a => a.DaBan != true && region.CongTrinhList.Find(c => c.Id == a.Chuong)!.Chu == null))
            {
                VatNuoi def = data.VatNuoi[animal.Loai];
                int age = animal.Tuoi ?? def.TuoiGiong;
                int? live = def.LivePrice(age), meat = def.MeatPrice(age);
                if (live != null || meat != null)
                    yield return new AnimalSale(animal.Id, animal.Loai, animal.Ten,
                        live, Math.Max(0, def.HanSong - game.Sold(SaleBook.Town, LiveKey(animal.Loai))), meat, Math.Max(0, def.HanThit - game.Sold(SaleBook.Town, MeatKey(animal.Loai))));
            }
    }

    private static string LiveKey(string species) => "song." + species;

    private static string MeatKey(string species) => "thit." + species;

    public Stall? StallAt(TrangThaiVung region, Tile t)
    {
        if (At(region, t) is not { } id) return null;
        Today();
        if (id == RuleIds.SapVang)
            return new Stall(id, IsMarket: true, Friendship: 0, Line: null,
                [.. Town.Sap.Mon.Select(g => Fixed(RuleIds.SapVang, g.Key, g.Value.Gia, g.Value.So - Sold(g.Key)))], [], Scarce: false, GiftItem: null, News: null);
        NguoiPho p = Person(id)!;
        string line = p.Loi[(game.Ngay + Seed(id) % 7 + 7) % p.Loi.Count];
        string? held = game.NguoiChoi.Tay?.Mon;
        return new Stall(id, IsMarketNow, friends.LevelOf(id), line, [.. WaresOf(p)], [.. WantsOf(p)], IsMarketNow && p.Ban.Contains(RuleIds.BanHat),
            held != null && friends.Accepts(id, held) ? held : null, p.Ban.Contains(RuleIds.BanTin) && State.Tin != NotTold ? News : null,
            IsTrader(p) ? [.. AnimalsForSale()] : null);
    }

    /// <summary>
    /// Tin người hát xẩm kể hôm nay: ngày chẵn báo hàng phiên tới đang hiếm, ngày lẻ là một câu đồn. Trả về khóa chữ,
    /// hoặc <c>hiem:món,món</c>.
    /// </summary>
    private string News => game.Ngay % 2 == 0
        ? $"{RuleIds.TinHiem}{string.Join(',', Scarce(NextMarketDay))}"
        : $"tin_don.pho.{1 + State.Tin % Town.Tin.Don}";

    // ---- Lệnh ----

    public Result Check(ICommand command, Stall stall, VillageStock stock, SurvivalSystem survival) => command switch
    {
        BuyWare c => stall.Wares.FirstOrDefault(w => w.Id == c.Ware) is not { } ware || ware.Left == 0 ? Result.KHONG_CO_GI
            : ware.Kind == RuleIds.BanAn && survival.CheckEatOut(ware.Key) is var eat && eat != Result.OK ? eat
            : ware.Kind == RuleIds.BanHat && bag.RoomFor(ware.Key) < 1 ? Result.TUI_DAY
            : ware.Kind == RuleIds.SapVang && stock.RoomFor(ware.Key) < 1 ? Result.HET_CHO_KHO
            : game.Xu < ware.Price ? Result.THIEU_XU
            : Result.OK,
        Haggle c => stall.Wares.Any(w => w.Id == c.Ware && w.CanHaggle) ? Result.OK : Result.KHONG_CO_GI,
        WalkAway c => stall.Wares.Any(w => w.Id == c.Ware && w.CanWalk) ? Result.OK : Result.KHONG_CO_GI,
        SellWare c => stall.Wants.FirstOrDefault(w => w.Item == c.ItemId) is { } want && c.Amount > 0 && c.Amount <= want.Amount && stock.Spare(c.ItemId) >= c.Amount ? Result.OK : Result.KHONG_CO_GI,
        SellAnimal c => stall.Animals?.FirstOrDefault(a => a.Id == c.Id) is not { } animal || (c.Meat ? animal.MeatPrice : animal.LivePrice) == null ? Result.KHONG_CO_GI
            : (c.Meat ? animal.MeatLeft : animal.LiveLeft) <= 0 ? Result.HET_HAN
            : animal.Name != null && !c.Confirmed ? Result.CON_CO_TEN
            : Result.OK,
        GiftStall => stall.GiftItem != null ? Result.OK : Result.KHONG_CO_GI,
        _ => throw new ArgumentException($"Không phải lệnh ở phố: {command}.", nameof(command)),
    };

    /// <summary>Chỉ gọi khi <see cref="Check"/> cho phép.</summary>
    public void Execute(ICommand command, Stall stall, VillageStock stock, SurvivalSystem survival)
    {
        switch (command)
        {
            case BuyWare c:
                Buy(stall.Person, stall.Wares.First(w => w.Id == c.Ware), stock, survival);
                break;
            case Haggle c:
                Bargain(stall.Person, stall.Wares.First(w => w.Id == c.Ware));
                break;
            case WalkAway c:
                Walk(stall.Person, stall.Wares.First(w => w.Id == c.Ware));
                break;
            case SellWare c:
                Want want = stall.Wants.First(w => w.Item == c.ItemId);
                stock.Take(new Dictionary<string, int> { [c.ItemId] = c.Amount });
                int earned = want.Price * c.Amount;
                if (want.Full != null) earned = game.SellAt(data.Thuyen, SaleBook.Town, c.ItemId, want.Price, c.Amount);
                else Count(State.DaDuaList, c.ItemId, c.Amount);
                Pay(earned);
                events.Add(new GoodsSold(c.ItemId, c.Amount, earned));
                break;
            case SellAnimal c:
                AnimalSale sale = stall.Animals!.First(a => a.Id == c.Id);
                int price = (c.Meat ? sale.MeatPrice : sale.LivePrice)!.Value;
                game.VungList.SelectMany(v => v.VatNuoiList).First(a => a.Id == c.Id).DaBan = true;
                game.Note(SaleBook.Town, c.Meat ? MeatKey(sale.Species) : LiveKey(sale.Species), 1);
                Pay(price);
                events.Add(new AnimalSold(c.Id, sale.Species, c.Meat, price));
                break;
            case GiftStall:
                SoHang hand = game.NguoiChoi.Tay!;
                game.NguoiChoi.Tay = hand.So > 1 ? hand with { So = hand.So - 1 } : null;
                friends.Receive(stall.Person, hand.Mon, Person(stall.Person)!.Thich.Contains(hand.Mon));
                break;
        }
    }

    /// <summary>Trò chuyện lần đầu trong ngày thì thân thêm một chút.</summary>
    public void Greet(string person)
    {
        if (person == RuleIds.SapVang || State.DaChaoList.Contains(person)) return;
        State.DaChaoList.Add(person);
        friends.AddPoints(person, 1);
    }

    private void Buy(string person, Ware ware, VillageStock stock, SurvivalSystem survival)
    {
        Pay(-ware.Price);
        switch (ware.Kind)
        {
            case RuleIds.BanHat:
                bag.Add(ware.Key, 1);
                if (Town.Giong?.ContainsKey(ware.Key) == true) Count(State.DaMuaList, ware.Key, 1);
                break;
            case RuleIds.BanCung:
                game.CongCuList.Add(ware.Key);
                break;
            case RuleIds.SuaCung:
                RodSystem.SetWear(game, ware.Key, 0);
                events.Add(new RodRepaired(ware.Key));
                break;
            case RuleIds.BanHangLa:
                State.HangDaMuaList.Add(ware.Key);
                State.HangChoList.Add(ware.Key);
                break;
            case RuleIds.BanRen:
                game.NguoiChoi.Forge(ware.Key);
                break;
            case RuleIds.BanMay:
                game.CongCuList.Add(ware.Key);
                break;
            case RuleIds.BanNhuom:
                game.NhanVat = game.NhanVat with { MauAo = ware.Key };
                break;
            case RuleIds.BanAn:
                survival.EatOut(ware.Key);
                State.SoBat++;
                if (State.SoBat >= Town.An.HocSau && game.NguoiChoi.Learn(ware.Key)) events.Add(new RecipeLearned(ware.Key));
                break;
            case RuleIds.BanTin:
                State.Tin = game.Ngay;
                events.Add(new NewsHeard(News));
                break;
            case RuleIds.SapVang:
                stock.Add(ware.Key, 1);
                Count(State.DaMuaList, ware.Key, 1);
                break;
        }
        State.TraGiaList.RemoveAll(t => t.Mon == ware.Id);
        events.Add(new WareBought(person, ware.Kind, ware.Key, ware.Price));
    }

    private void Keep(TraGia talk)
    {
        State.TraGiaList.RemoveAll(t => t.Mon == talk.Mon);
        State.TraGiaList.Add(talk);
    }

    private void Bargain(string person, Ware ware)
    {
        NguoiPho p = Person(person)!;
        int price = Listed(p, ware.Kind, ware.Key)!.Value.Price, floor = Floor(p, ware.Id, price);
        TraGia talk = Talked(ware.Id) ?? new TraGia(ware.Id, price, Lan: 0, Doi: false, Goi: false);
        // Đã hết cỡ mà còn ép thì dỗi: về lại giá niêm yết, mai mới bớt tiếp.
        talk = talk.Gia <= floor || talk.Lan >= Patience(p, ware.Id)
            ? talk with { Gia = price, Doi = true }
            : talk with { Gia = talk.Gia - Math.Max(1, (talk.Gia - floor + 2) / 3), Lan = talk.Lan + 1 };
        Keep(talk);
        events.Add(new Bargained(person, Mood(p, ware.Id, price, talk), talk.Gia));
    }

    private void Walk(string person, Ware ware)
    {
        NguoiPho p = Person(person)!;
        int price = Listed(p, ware.Kind, ware.Key)!.Value.Price, floor = Floor(p, ware.Id, price);
        TraGia talk = Talked(ware.Id)!;
        bool called = talk.Gia > floor && Dice.Roll(game.Ngay, Seed(ware.Id), talk.Lan) < 0.6;
        Keep(talk with { Gia = called ? floor + (talk.Gia - floor) / 4 : talk.Gia, Goi = true });
        events.Add(new CalledBack(person, called));
    }

    private void Pay(int amount)
    {
        game.Xu += amount;
        events.Add(new MoneyChanged(game.Xu));
    }

    // ---- Bước, đêm ----

    public void Step(Func<bool> playerAtGathering)
    {
        if (!IsOn) return;
        string region = game.NguoiChoi.VungId;
        if (!State.DaToiList.Contains(region)) State.DaToiList.Add(region);
        // Chiều hôm trước phiên, ra chỗ tụ họp thì nghe người ta nói ngoài phố đang hiếm gì.
        if (State.NgayDon != game.Ngay && time.Now >= Town.Den && IsMarketDay(game.Ngay + 1) && playerAtGathering())
        {
            State.NgayDon = game.Ngay;
            events.Add(new ScarceRumoured([.. Scarce(game.Ngay + 1)]));
        }
    }

    /// <summary>Hàng lạ mua hôm trước được đem về nhà. Chưa có chỗ bày thì nằm chờ tiếp.</summary>
    public void Morning(Func<string, bool> deliver)
    {
        if (!IsOn) return;
        Today();
        foreach (string thing in State.HangChoList.ToArray())
            if (deliver(thing))
            {
                State.HangChoList.Remove(thing);
                events.Add(new WareDelivered(thing));
            }
    }
}
