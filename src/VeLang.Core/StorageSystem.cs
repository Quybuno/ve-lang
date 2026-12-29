using VeLang.Data;

namespace VeLang.Core;

/// <summary>Nơi duy nhất cộng, trừ hàng trên đất, trên tay, trên vai và trong kho, để hàng không tự sinh, không tự mất.</summary>
/// <param name="player">Người có tay và túi mà các việc nhặt, cất, lấy ở đây nói tới.</param>
internal sealed class StorageSystem(GameData data, GameState game, TrangThaiNguoiChoi player, TrangThaiVung state, VillageMap map, BagSystem bag, HelpSystem help, List<IGameEvent> events)
{
    /// <summary>Hàng mới làm ra rơi xuống một ô: gộp vào đống cùng món gần nhất, không có đống nào gần thì thành đống mới.</summary>
    public void Drop(IReadOnlyDictionary<string, int> goods, Tile t)
    {
        // Theo thứ tự trong mon.json, để id của đống mới không phụ thuộc cách đọc JSON.
        foreach (string item in data.Mon.Keys)
        {
            if (!goods.TryGetValue(item, out int amount)) continue;
            TrangThaiDong? pile = state.DongList
                .Where(d => d.Mon == item && Distance(d.O, t) <= data.CanBang.BanKinhGopDong)
                .MinBy(d => (Distance(d.O, t), d.Id));
            if (pile == null) state.DongList.Add(pile = new TrangThaiDong(game.IdKe++, t, item, 0));
            pile.So += amount;
            events.Add(new PileChanged(pile.Id));
        }
    }

    public bool CanPickUp(Tile t) => PileFor(t) != null;

    /// <summary>Nhặt cho đầy tay, đồ nhẹ thì cho đầy ô túi, hoặc hết đống.</summary>
    public void PickUp(Tile t)
    {
        TrangThaiDong pile = PileFor(t)!;
        int amount = Math.Min(pile.So, RoomToCarry(pile.Mon));
        TakeFrom(pile, amount);
        if (bag.Holds(pile.Mon)) bag.Add(pile.Mon, amount);
        else player.Tay = new SoHang(pile.Mon, (player.Tay?.So ?? 0) + amount);
    }

    /// <summary>Trên ô có đồ nhẹ mà túi không còn chỗ.</summary>
    public bool BagIsFull(Tile t) => state.DongList.Exists(d => d.O == t && bag.Holds(d.Mon) && bag.RoomFor(d.Mon) == 0);

    /// <summary>Ô cửa một kho còn hàng, và tay đang trống.</summary>
    public bool CanTakeOut(Tile t) => StockToTake(t)?.Values.Any(n => n > 0) == true;

    public bool CanTakeOut(Tile t, string item) => StockToTake(t)?.GetValueOrDefault(item) > 0;

    /// <summary>Lấy một món trong kho cho đầy tay.</summary>
    public void TakeOut(Tile t, string item)
    {
        TrangThaiCongTrinh storage = map.BuildingAtDoor(t)!;
        int amount = Math.Min(storage.TonKho![item], RoomInHand(item));
        storage.TonKho[item] -= amount;
        player.Tay = new SoHang(item, amount);
        events.Add(new StorageChanged(storage.Id, item, storage.TonKho[item]));
    }

    public bool CanStore(Tile t) => StorageFor(t) is { } storage && RoomIn(storage) > 0;

    /// <summary>Ô này là cửa kho nhận món đang cầm, nhưng kho đã hết chỗ.</summary>
    public bool IsFull(Tile t) => StorageFor(t) is { } storage && RoomIn(storage) <= 0;

    /// <summary>Ô này là cửa một kho, nhưng kho không nhận loại hàng đang cầm.</summary>
    public bool Refuses(Tile t) => player.Tay is { } hand && map.BuildingAtDoor(t) is { TonKho: not null } storage && !Accepts(storage, hand.Mon);

    /// <summary>Đồ người ta cho: đồ nhẹ vào túi, thứ khác và phần túi không nhét hết thì nằm dưới chân.</summary>
    public void Receive(IReadOnlyDictionary<string, int> gifts, Tile t)
    {
        foreach (string item in data.Mon.Keys)
        {
            if (!gifts.TryGetValue(item, out int amount)) continue;
            int kept = bag.Holds(item) ? Math.Min(amount, bag.RoomFor(item)) : 0;
            if (kept > 0) bag.Add(item, kept);
            if (kept < amount) Drop(new Dictionary<string, int> { [item] = amount - kept }, t);
        }
    }

    /// <summary>Một món vừa bắt được: lên tay, tay không cầm thêm được thì rơi xuống ô này.</summary>
    public void TakeInHand(string item, Tile t)
    {
        if (RoomInHand(item) > 0) player.Tay = new SoHang(item, (player.Tay?.So ?? 0) + 1);
        else Drop(new Dictionary<string, int> { [item] = 1 }, t);
    }

    /// <summary>Đặt hết hàng trên tay xuống đúng ô này.</summary>
    public void PutDown(Tile t)
    {
        SoHang hand = player.Tay!;
        player.Tay = null;
        PutOn(t, hand.Mon, hand.So);
    }

    /// <summary>Cả đống hàng biến thành món khác, nằm nguyên chỗ cũ.</summary>
    public void Turn(TrangThaiDong pile, string into)
    {
        int amount = pile.So;
        TakeFrom(pile, amount);
        PutOn(pile.O, into, amount);
    }

    /// <summary>Cất vừa đủ chỗ, phần dư ở lại trên tay.</summary>
    public void Store(Tile t)
    {
        TrangThaiCongTrinh storage = StorageFor(t)!;
        SoHang hand = player.Tay!;
        int amount = Math.Min(hand.So, RoomIn(storage));
        AddTo(storage, hand.Mon, amount);
        player.Tay = amount == hand.So ? null : hand with { So = hand.So - amount };
    }

    /// <summary>Dân làng lấy phần hàng đã giữ ở đống này lên vai, còn đống phải ghé thì đi tiếp.</summary>
    public void Load(TrangThaiDanLang v)
    {
        ViecCho job = v.Viec!;
        TakeFrom(state.DongList.Find(d => d.Id == job.Dong)!, job.So);
        v.Viec = job.With(job.DaGom + job.So, [.. job.GheThem ?? []]);
        events.Add(new HaulPicked(v.Loai, job.Mon, job.So));
    }

    /// <summary>Dân làng cất hàng trên vai vào kho, hoặc trải ra sân phơi. Chỗ đã được giữ từ lúc nhận việc nên luôn đủ.</summary>
    public void Unload(TrangThaiDanLang v)
    {
        ViecCho job = v.Viec!;
        if (BuildingById(job.Kho) is { TonKho: not null } to) AddTo(to, job.Mon, job.So);
        else PutOn(UnloadingSpot(job.Kho), job.Mon, job.So);
        v.Viec = null;
        events.Add(new HaulDelivered(v.Loai, job.Mon, job.So));
    }

    /// <summary>Các kho nhận một món.</summary>
    public IEnumerable<TrangThaiCongTrinh> Accepting(string item) => Storages().Where(s => Accepts(s, item));

    /// <summary>Mọi nơi dân làng mang món này tới được: kho nhận nó, hoặc sân phơi nếu nó còn ướt.</summary>
    public IEnumerable<TrangThaiCongTrinh> Destinations(string item) => Accepting(item).Concat(
        state.OfVillage.Where(c => data.CongTrinh[c.Loai] is var def && def.Phoi?.ContainsKey(item) == true && def.IsFinished(c.DemDaQua)));

    /// <summary>Chỗ còn hứa được cho một chuyến chở mới: trừ mọi chuyến đang đi lấy và đang gánh về.</summary>
    public int RoomToPromise(TrangThaiCongTrinh storage) => RoomIn(storage) - Coming(storage, job => job.ToPickUp());

    public int RoomToPromise(int storageId) => RoomToPromise(BuildingById(storageId));

    /// <summary>Nơi đứng để cất: cửa kho, hoặc ô ít hàng nhất trên sân phơi.</summary>
    public Tile UnloadingSpot(int buildingId)
    {
        TrangThaiCongTrinh building = BuildingById(buildingId);
        CongTrinh def = data.CongTrinh[building.Loai];
        return def.Kho != null ? def.DoorAt(building.O)
            : def.FootprintAt(building.O).MinBy(t => (state.DongList.Where(d => d.O == t).Sum(d => d.So), t.Y, t.X));
    }

    /// <summary>Mọi kho của vùng cộng lại có đủ các món này.</summary>
    public bool Has(IReadOnlyDictionary<string, int> goods) => goods.All(g => InStock(g.Key) >= g.Value);

    public int InStock(string item) => Storages().Sum(s => s.TonKho!.GetValueOrDefault(item));

    /// <summary>Lấy hàng ra dùng, kho đứng trước trong danh sách bị lấy trước. Chỉ gọi khi <see cref="Has"/>.</summary>
    public void Take(IReadOnlyDictionary<string, int> goods)
    {
        foreach (string item in data.Mon.Keys) TakeUpTo(item, goods.GetValueOrDefault(item));
    }

    /// <summary>Lấy một món ra dùng, thiếu thì lấy hết phần đang có.</summary>
    /// <returns>Lượng đã lấy được.</returns>
    public int TakeUpTo(string item, int wanted)
    {
        int left = wanted;
        foreach (TrangThaiCongTrinh storage in Storages())
        {
            int amount = Math.Min(left, storage.TonKho!.GetValueOrDefault(item));
            if (amount == 0) continue;
            left -= amount;
            storage.TonKho![item] -= amount;
            events.Add(new StorageChanged(storage.Id, item, storage.TonKho[item]));
        }
        return wanted - left;
    }

    /// <summary>Các kho trong vùng còn nhận thêm được bao nhiêu món này.</summary>
    public int RoomFor(string item) => Accepting(item).Sum(s => Math.Max(0, RoomToPromise(s)));

    /// <summary>Cất thẳng vào kho, kho nhận ít loại hơn trước, đầy thì sang kho kế.</summary>
    /// <returns>Lượng đã cất được.</returns>
    public int AddUpTo(string item, int wanted)
    {
        int left = wanted;
        foreach (TrangThaiCongTrinh storage in Accepting(item).OrderBy(s => data.CongTrinh[s.Loai].Kho!.Loai.Count).ToArray())
        {
            int amount = Math.Min(left, Math.Max(0, RoomToPromise(storage)));
            if (amount == 0) continue;
            left -= amount;
            AddTo(storage, item, amount);
        }
        return wanted - left;
    }

    /// <summary>Ô cửa của kho đầu tiên, null nếu làng chưa có kho.</summary>
    public Tile? FirstDoor() => Storages().FirstOrDefault() is { } s ? data.CongTrinh[s.Loai].DoorAt(s.O) : null;

    /// <summary>Các kho đã dựng xong.</summary>
    private IEnumerable<TrangThaiCongTrinh> Storages() =>
        state.CongTrinhList.Where(c => c.TonKho != null && data.CongTrinh[c.Loai].IsFinished(c.DemDaQua));

    private OrderedDictionary<string, int>? StockToTake(Tile t) => player.Tay == null ? map.BuildingAtDoor(t)?.TonKho : null;

    /// <summary>Đống đầu tiên trên ô mà người chơi mang thêm được. Hàng đang phơi thì để yên, không thì giữ phím E sẽ trải ra rồi lại hốt lên.</summary>
    private TrangThaiDong? PileFor(Tile t) => state.DongList.Find(d => d.O == t && map.DriesInto(t, d.Mon) == null && RoomToCarry(d.Mon) > 0);

    /// <summary>Đặt hàng xuống đúng một ô, chỉ gộp với đống cùng món đã nằm sẵn trên ô đó.</summary>
    private void PutOn(Tile t, string item, int amount)
    {
        TrangThaiDong? pile = state.DongList.Find(d => d.O == t && d.Mon == item);
        if (pile == null) state.DongList.Add(pile = new TrangThaiDong(game.IdKe++, t, item, 0));
        pile.So += amount;
        events.Add(new PileChanged(pile.Id));
    }

    private int RoomToCarry(string item) => bag.Holds(item) ? bag.RoomFor(item) : RoomInHand(item);

    /// <summary>Tay trống thì mang được cả gánh, đang cầm cùng món thì tới khi đầy, đang cầm món khác thì không.</summary>
    public int RoomInHand(string item)
    {
        int capacity = player == game.NguoiChoi ? help.PlayerCarryLimit : help.CarryLimit;
        return player.Tay is not { } hand ? capacity : hand.Mon == item ? capacity - hand.So : 0;
    }

    /// <summary>Kho có ô cửa ở đây và nhận món đang cầm.</summary>
    private TrangThaiCongTrinh? StorageFor(Tile t) =>
        player.Tay is { } hand && map.BuildingAtDoor(t) is { } building && Accepts(building, hand.Mon) ? building : null;

    private bool Accepts(TrangThaiCongTrinh building, string item) =>
        data.CongTrinh[building.Loai].Kho?.Loai.Contains(data.Mon[item].Loai) == true;

    private TrangThaiCongTrinh BuildingById(int id) => state.CongTrinhList.Find(c => c.Id == id)!;

    /// <summary>Chỗ còn trống, chừa sẵn cho hàng đang trên vai dân làng về kho này.</summary>
    private int RoomIn(TrangThaiCongTrinh storage) => Capacity(storage) - Coming(storage, job => job.OnShoulder());

    /// <summary>Sân phơi thì mỗi ô vừa một gánh của dân làng.</summary>
    private int Capacity(TrangThaiCongTrinh building)
    {
        if (building.TonKho is { } stock) return help.Upgraded(data.CongTrinh[building.Loai].Kho!, state.LangId).SucChua - stock.Values.Sum();
        Tile[] yard = [.. data.CongTrinh[building.Loai].FootprintAt(building.O)];
        return yard.Length * data.CanBang.DanLang.SucGanh - state.DongList.Where(d => yard.Contains(d.O)).Sum(d => d.So);
    }

    private int Coming(TrangThaiCongTrinh storage, Func<ViecCho, int> amount) =>
        state.DanLangList.Sum(v => v.Viec is { } job && job.Kho == storage.Id ? amount(job) : 0);

    private void TakeFrom(TrangThaiDong pile, int amount)
    {
        pile.So -= amount;
        if (pile.So == 0) state.DongList.Remove(pile);
        events.Add(new PileChanged(pile.Id));
    }

    private void AddTo(TrangThaiCongTrinh storage, string item, int amount)
    {
        OrderedDictionary<string, int> stock = storage.TonKho!;
        stock[item] = stock.GetValueOrDefault(item) + amount;
        events.Add(new StorageChanged(storage.Id, item, stock[item]));
    }

    private static int Distance(Tile a, Tile b) => Math.Max(Math.Abs(a.X - b.X), Math.Abs(a.Y - b.Y));
}
