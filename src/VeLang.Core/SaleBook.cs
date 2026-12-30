using VeLang.Data;

namespace VeLang.Core;

/// <summary>
/// Hạn mua mỗi phiên, mục 5 của KINH_TE.md: trong hạn trả đủ giá, quá hạn còn một phần. Mỗi chỗ mỗi ngày là một phiên,
/// nên chỉ dòng của hôm nay còn tính.
/// </summary>
internal static class SaleBook
{
    public const string Boat = "thuyen", Town = "pho";

    public static int Sold(this GameState game, string place, string key) =>
        game.DaBanList.Find(s => s.Noi == place && s.Mon == key && s.Ngay == game.Ngay)?.So ?? 0;

    public static void Note(this GameState game, string place, string key, int amount)
    {
        int before = game.Sold(place, key);
        game.DaBanList.RemoveAll(s => s.Ngay != game.Ngay || s.Noi == place && s.Mon == key);
        game.DaBanList.Add(new DaBan(place, key, before + amount, game.Ngay));
    }

    /// <summary>Chỗ này còn mua đủ giá chừng này đơn vị hôm nay.</summary>
    public static int FullPriceLeft(this GameState game, Thuyen prices, string place, string item) =>
        Math.Max(0, prices.LimitOf(item) - game.Sold(place, prices.LimitKey(item)));

    /// <summary>Ghi một chuyến bán vào sổ và trả về số xu được.</summary>
    public static int SellAt(this GameState game, Thuyen prices, string place, string item, int price, int amount)
    {
        int total = prices.Total(price, game.FullPriceLeft(prices, place, item), amount);
        if (prices.LimitOf(item) != int.MaxValue) game.Note(place, prices.LimitKey(item), amount);
        return total;
    }
}
