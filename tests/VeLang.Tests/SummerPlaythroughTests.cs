using VeLang.Core;
using VeLang.Data;

namespace VeLang.Tests;

/// <summary>Máy chơi trọn xuân và hạ, 28 ngày, để giữ đích của đợt hai ở mục 6 của MILESTONE_3_PLAN.md: sang hạ rồi vẫn có việc, có chuyện mới.</summary>
public class SummerPlaythroughTests
{
    private const int Spring = 14, TwoSeasons = 28;
    private static readonly string[] BuildOrder = ["nha_tranh", "san_phoi", "chuong_ga", "gieng", "nha_tranh", "kho_thoc", "kho_chung", "cong_lang", "nha_tranh"];

    [Fact]
    public void Summer_keeps_the_newcomer_busy()
    {
        GameData data = GameData.Load(RealData.Files());
        AutoPlayer player = new(data, PlaythroughTests.Newcomer, BuildOrder);
        List<PlayedDay> days = player.Play(TwoSeasons), summer = [.. days.Skip(Spring)];
        StateCheck.Run(data, player.Sim.State);
        string report = PlaythroughTests.Report(days);
        Assert.True(days.Take(Spring).Any(d => d.News.Contains("bac_dien về")), $"Hộ làm ruộng phải về trước khi sang hạ.\n{report}");
        Assert.True(summer.All(d => d.Minutes >= 8), $"Mùa hạ có ngày trống việc.\n{report}");
        Assert.True(summer.Zip(summer.Skip(1)).All(p => p.First.News.Count + p.Second.News.Count > 0), $"Hai ngày liền không có gì mới.\n{report}");
        string[] news = [.. summer.SelectMany(d => d.News)];
        Assert.True(((string[])["gieo rau_muong", "gieo dua_hau", "gặt rau_muong", "gặt dua_hau", "câu ca_me", "câu ca_qua", "mua ngo"]).All(news.Contains), report);
        Assert.DoesNotContain(player.Sim.State.Vung.SelectMany(v => v.Ruong), c => !data.Cay[c.Cay].Mua.Contains("xuan") && c.Lon < data.Cay[c.Cay].SoDemChin);
    }
}
