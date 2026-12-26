namespace VeLang.Core;

/// <summary>
/// Con số trông như ngẫu nhiên, nhưng cùng những số đưa vào thì luôn ra đúng một kết quả. Nhờ vậy cùng chuỗi lệnh thì cùng ván chơi,
/// mà không phải lưu gì thêm.
/// </summary>
internal static class Dice
{
    /// <summary>Từ 0 tới dưới 1.</summary>
    public static double Roll(params ReadOnlySpan<int> seeds)
    {
        uint mixed = 2166136261;
        foreach (int seed in seeds)
        {
            mixed = unchecked((mixed ^ (uint)seed) * 2654435761);
            mixed ^= mixed >> 15;
        }
        mixed = unchecked(mixed * 2246822519);
        mixed ^= mixed >> 13;
        mixed = unchecked(mixed * 3266489917);
        return (mixed ^ (mixed >> 16)) / (uint.MaxValue + 1.0);
    }

    /// <summary>Đổi một id thành số, máy nào cũng ra cùng một số.</summary>
    public static int NumberOf(string id) => id.Aggregate(17, (number, c) => unchecked(number * 31 + c));
}
