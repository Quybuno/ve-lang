using VeLang.Data;

namespace VeLang.Core;

/// <summary>Mọi kho của một làng gộp lại, để dựng nhà ở vùng nào cũng dùng được vật liệu của làng. Kho trong chính vùng đó bị lấy trước.</summary>
/// <param name="regions">Danh sách các vùng đang chạy, có thể chưa đủ lúc tạo ra đối tượng này.</param>
internal sealed class VillageStock(GameData data, GameState game, TrangThaiVung here, IReadOnlyList<Region> regions)
{
    public int InStock(string item) => Storages().Sum(s => s.InStock(item));

    /// <summary>Mức để dành của một món.</summary>
    public int KeepOf(string item) => game.GiuLaiList.Find(k => k.LangId == here.LangId && k.Mon == item)?.So ?? data.CanBang.GiuLai.GetValueOrDefault(item);

    public void SetKeep(string item, int amount)
    {
        game.GiuLaiList.RemoveAll(k => k.LangId == here.LangId && k.Mon == item);
        game.GiuLaiList.Add(new MucGiu(here.LangId, item, amount));
    }

    /// <summary>Phần đem bán được. Người chơi tự lấy, dựng nhà và cho vật nuôi ăn thì không bị mức này chặn.</summary>
    public int Spare(string item) => Math.Max(0, InStock(item) - KeepOf(item));

    public bool Has(IReadOnlyDictionary<string, int> goods) => goods.All(g => InStock(g.Key) >= g.Value);

    /// <summary>Chỉ gọi khi <see cref="Has"/>.</summary>
    public void Take(IReadOnlyDictionary<string, int> goods)
    {
        foreach (string item in data.Mon.Keys)
        {
            int left = goods.GetValueOrDefault(item);
            foreach (StorageSystem storage in Storages()) left -= storage.TakeUpTo(item, left);
        }
    }

    /// <summary>Các kho còn nhận thêm được bao nhiêu món này, đã chừa chỗ cho hàng dân làng đang chở về.</summary>
    public int RoomFor(string item) => Storages().Sum(s => s.RoomFor(item));

    /// <summary>Hàng mua về vào thẳng kho. Chỉ gọi khi <see cref="RoomFor"/> còn đủ.</summary>
    public void Add(string item, int amount)
    {
        foreach (StorageSystem storage in Storages()) amount -= storage.AddUpTo(item, amount);
    }

    private IEnumerable<StorageSystem> Storages() =>
        regions.Where(r => r.State.LangId == here.LangId).OrderBy(r => r.State != here).Select(r => r.Storage);
}
