namespace VeLang.Tests;

/// <summary>
/// Một ngôi làng nhỏ chỉ để kiểm luật, chép từ dữ liệu Mốc 1. Tách khỏi <see cref="RealData"/> để cân số hay sửa bản đồ
/// trong game không làm sai các kiểm thử luật.
/// </summary>
internal static class TestWorld
{
    public static Dictionary<string, string> Files() =>
        RealData.ReadFolder(Path.Combine(RealData.RepoFolder, "tests", "VeLang.Tests", "TestWorld"));
}
