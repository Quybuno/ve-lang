using VeLang.Data;

namespace VeLang.Game;

/// <summary>Số trông như ngẫu nhiên nhưng ô nào cũng luôn ra đúng số của ô đó, để cảnh vật lệch hàng mà không nhảy lung tung.</summary>
public static class Scatter
{
    private const int Range = 0x10000;

    /// <param name="salt">Mỗi việc dùng một số khác nhau, kẻo các lần tung trùng nhau.</param>
    public static int Of(Tile t, int salt = 0)
    {
        uint mixed = unchecked((uint)(t.X * 374761393 + t.Y * 668265263 + salt * 1442695041));
        mixed = unchecked((mixed ^ (mixed >> 13)) * 1274126177u);
        return (int)((mixed ^ (mixed >> 16)) & (Range - 1));
    }

    /// <summary>Trúng với khả năng từ 0 tới 1.</summary>
    public static bool Hits(Tile t, int salt, double chance) => Of(t, salt) < chance * Range;
}
