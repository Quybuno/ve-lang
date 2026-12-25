using VeLang.Data;

namespace VeLang.Core;

/// <summary>Nơi duy nhất cộng, trừ hàng trên đất, trên tay và trong kho, để hàng không tự sinh, không tự mất.</summary>
internal sealed class StorageSystem(GameData data, GameState state, VillageMap map, List<IGameEvent> events)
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
            if (pile == null) state.DongList.Add(pile = new TrangThaiDong(state.IdKe++, t, item, 0));
            pile.So += amount;
            events.Add(new PileChanged(pile.Id));
        }
    }

    public bool CanPickUp(Tile t) => PileFor(t) != null;

    /// <summary>Nhặt cho đầy tay hoặc hết đống.</summary>
    public void PickUp(Tile t)
    {
        TrangThaiDong pile = PileFor(t)!;
        int amount = Math.Min(pile.So, RoomInHand(pile.Mon));
        pile.So -= amount;
        if (pile.So == 0) state.DongList.Remove(pile);
        state.NguoiChoi.Tay = new SoHang(pile.Mon, (state.NguoiChoi.Tay?.So ?? 0) + amount);
        events.Add(new PileChanged(pile.Id));
    }

    public bool CanStore(Tile t) => StorageFor(t) is { } storage && RoomIn(storage) > 0;

    /// <summary>Ô này là cửa kho nhận món đang cầm, nhưng kho đã hết chỗ.</summary>
    public bool IsFull(Tile t) => StorageFor(t) is { } storage && RoomIn(storage) <= 0;

    /// <summary>Cất vừa đủ chỗ, phần dư ở lại trên tay.</summary>
    public void Store(Tile t)
    {
        TrangThaiCongTrinh storage = StorageFor(t)!;
        OrderedDictionary<string, int> stock = storage.TonKho!;
        SoHang hand = state.NguoiChoi.Tay!;
        int amount = Math.Min(hand.So, RoomIn(storage));
        stock[hand.Mon] = stock.GetValueOrDefault(hand.Mon) + amount;
        state.NguoiChoi.Tay = amount == hand.So ? null : hand with { So = hand.So - amount };
        events.Add(new StorageChanged(storage.Id, hand.Mon, stock[hand.Mon]));
    }

    /// <summary>Mọi kho cộng lại có đủ các món này.</summary>
    public bool Has(IReadOnlyDictionary<string, int> goods) => goods.All(g => InStock(g.Key) >= g.Value);

    public int InStock(string item) => Storages().Sum(s => s.TonKho!.GetValueOrDefault(item));

    /// <summary>Lấy hàng ra dùng, kho đứng trước trong danh sách bị lấy trước. Chỉ gọi khi <see cref="Has"/>.</summary>
    public void Take(IReadOnlyDictionary<string, int> goods)
    {
        foreach (string item in data.Mon.Keys)
        {
            int left = goods.GetValueOrDefault(item);
            foreach (TrangThaiCongTrinh storage in Storages())
            {
                int amount = Math.Min(left, storage.TonKho!.GetValueOrDefault(item));
                if (amount == 0) continue;
                left -= amount;
                storage.TonKho![item] -= amount;
                events.Add(new StorageChanged(storage.Id, item, storage.TonKho[item]));
            }
        }
    }

    /// <summary>Ô cửa của kho đầu tiên, null nếu làng chưa có kho.</summary>
    public Tile? FirstDoor() => Storages().FirstOrDefault() is { } s ? data.CongTrinh[s.Loai].DoorAt(s.O) : null;

    /// <summary>Các kho đã dựng xong.</summary>
    private IEnumerable<TrangThaiCongTrinh> Storages() =>
        state.CongTrinhList.Where(c => c.TonKho != null && data.CongTrinh[c.Loai].IsFinished(c.DemDaQua));

    /// <summary>Đống đầu tiên trên ô mà tay nhặt được: tay trống, hoặc cùng món và chưa đầy.</summary>
    private TrangThaiDong? PileFor(Tile t) => state.DongList.Find(d => d.O == t && RoomInHand(d.Mon) > 0);

    private int RoomInHand(string item)
    {
        int capacity = data.CanBang.NguoiChoi.SucGanh;
        return state.NguoiChoi.Tay is not { } hand ? capacity : hand.Mon == item ? capacity - hand.So : 0;
    }

    /// <summary>Kho có ô cửa ở đây và nhận món đang cầm.</summary>
    private TrangThaiCongTrinh? StorageFor(Tile t) =>
        state.NguoiChoi.Tay is { } hand && map.BuildingAtDoor(t) is { } building
        && data.CongTrinh[building.Loai].Kho?.Loai.Contains(data.Mon[hand.Mon].Loai) == true
            ? building
            : null;

    private int RoomIn(TrangThaiCongTrinh storage) => data.CongTrinh[storage.Loai].Kho!.SucChua - storage.TonKho!.Values.Sum();

    private static int Distance(Tile a, Tile b) => Math.Max(Math.Abs(a.X - b.X), Math.Abs(a.Y - b.Y));
}
