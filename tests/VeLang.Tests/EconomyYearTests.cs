using System.Text.RegularExpressions;
using VeLang.Data;
using Xunit.Abstractions;

namespace VeLang.Tests;

/// <summary>
/// KT-T6: máy chơi trọn năm đầu trên làng gốc có nối phố chợ, đo số xu bán được mỗi mùa và so với đích ở mục 7 của KINH_TE.md.
/// </summary>
public class EconomyYearTests(ITestOutputHelper output)
{
    private const int Season = 14, Seasons = 4;

    private static GameData Data()
    {
        Dictionary<string, string> files = RealData.Files(), real = RealData.TogetherFiles();
        foreach (string name in new[] { "data/pho_cho.json", "data/cong_cu.json", "data/mach_chuyen.json", "data/cay/lua_nep.json" }) files[name] = real[name];
        // Phố nối vào mép tây của làng gốc, ngay đầu đường đất.
        files["data/ban_do/pho_cho.json"] = real["data/ban_do/pho_cho.json"].Replace("[1, 32]", "[1, 13]");
        files["data/ban_do/lang_cu.json"] = new Regex("\"loi_di\":\\s*\\[").Replace(files["data/ban_do/lang_cu.json"],
            "$0 {\"o\": [0, 13], \"vung\": \"pho_cho\", \"toi\": [54, 16]},", 1);
        return GameData.Load(files);
    }

    /// <summary>Một lượt mất chừng 13 phút và chỉ để đọc số, nên đặt biến <c>DO_KINH_TE=1</c> mới chạy.</summary>
    [Fact]
    public void First_year_income_is_measured()
    {
        if (Environment.GetEnvironmentVariable("DO_KINH_TE") != "1") return;
        AutoPlayer player = new(Data(), PlaythroughTests.Newcomer, YearPlaythroughTests.BuildOrder, joinsEvenings: true);
        List<PlayedDay> days = player.Play(Season * Seasons);
        for (int season = 0; season < Seasons; season++)
        {
            var sold = player.Income.Where(i => (i.Day - 1) / Season == season).ToList();
            output.WriteLine($"mùa {season + 1}: {sold.Sum(i => i.Xu)} xu, {sold.Sum(i => i.Xu) / (double)Season:0} mỗi ngày");
            output.WriteLine(string.Join(", ", sold.GroupBy(i => i.What).OrderByDescending(g => g.Sum(i => i.Xu)).Select(g => $"{g.Key} {g.Sum(i => i.Xu)}")));
        }
        output.WriteLine($"cả năm {player.Income.Sum(i => i.Xu)} xu, còn {player.Sim.State.Xu} xu");
        output.WriteLine(string.Join(", ", days.SelectMany(d => d.News).Where(n => n.StartsWith("nới") || n.StartsWith("ấp") || n.StartsWith("mua") || n.StartsWith("bán"))));
        output.WriteLine(PlaythroughTests.Report(days));
    }
}
