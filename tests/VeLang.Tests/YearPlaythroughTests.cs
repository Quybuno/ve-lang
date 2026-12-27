using System.Text.RegularExpressions;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Tests;

/// <summary>
/// Máy chơi liền xuân, hạ, thu, 42 ngày, để giữ đích ở mục 6 của MILESTONE_3_PLAN.md và mục 4 của MILESTONE_4_PLAN.md: sang mùa nào cũng
/// vẫn có việc, có chuyện mới.
/// </summary>
public class YearPlaythroughTests
{
    private const int Season = 14, Seasons = 3;
    private static readonly string[] BuildOrder =
        ["nha_tranh", "san_phoi", "chuong_ga", "gieng", "nha_tranh", "kho_thoc", "kho_chung", "cong_lang", "nha_tranh", "quan_nuoc", "nha_tranh"];
    private static readonly GameData Data = GameData.Load(RealData.Files());

    // Một ván dài dùng chung cho mọi kiểm thử ở đây.
    private static readonly Lazy<(List<PlayedDay> Days, AutoPlayer Player)> Year = new(() =>
    {
        AutoPlayer player = new(Data, PlaythroughTests.Newcomer, BuildOrder);
        return (player.Play(Season * Seasons), player);
    });

    [Fact]
    public void Summer_keeps_the_newcomer_busy()
    {
        Assert.True(Year.Value.Days.Take(Season).Any(d => d.News.Contains("bac_dien về")), $"Hộ làm ruộng phải về trước khi sang hạ.\n{Report}");
        KeepsBusy(1, "gieo rau_muong", "gieo dua_hau", "câu ca_me", "câu ca_qua", "mua ngo");
        Stores(1, "rau_muong", "dua_hau");
    }

    [Fact]
    public void Autumn_keeps_the_newcomer_busy()
    {
        KeepsBusy(2, "gieo khoai_lang", "gieo bi_do", "câu ca_bong", "câu ca_chach");
        Stores(2, "khoai_lang", "bi_do", "thoc");   // hạt lạc mua từ chuyến thuyền cuối hạ, nhưng bí và khoai đã kín ruộng cạn
        Assert.Contains(Year.Value.Player.Sim.State.DanLang, v => v.Loai == "anh_doan");
    }

    [Fact]
    public void The_village_is_still_sound_after_three_seasons()
    {
        GameState state = Year.Value.Player.Sim.State;
        StateCheck.Run(Data, state);
        Assert.DoesNotContain(state.Vung.SelectMany(v => v.Ruong), c => !Data.Cay[c.Cay].Mua.Contains(Year.Value.Player.Sim.Season) && c.Lon < Data.Cay[c.Cay].SoDemChin);
    }

    /// <summary>Có lúc trong mùa, món này về kho được ít nhất một gánh. Bác Điền hay gặt trước người chơi nên không đếm lượt gặt.</summary>
    private static void Stores(int season, params string[] items) => Assert.All(items, item => Assert.True(
        Year.Value.Days.Skip(season * Season).Take(Season).Any(d => Regex.Match(d.Stock, $@"\b{item} (\d+)") is { Success: true } m && int.Parse(m.Groups[1].Value) >= Data.CanBang.NguoiChoi.SucGanh),
        $"Mùa này không có {item}.\n{Report}"));

    private static string Report => PlaythroughTests.Report(Year.Value.Days);

    private static void KeepsBusy(int season, params string[] expected)
    {
        List<PlayedDay> days = [.. Year.Value.Days.Skip(season * Season).Take(Season)];
        Assert.True(days.All(d => d.Minutes >= 8), $"Có ngày trống việc.\n{Report}");
        Assert.True(days.Zip(days.Skip(1)).All(p => p.First.News.Count + p.Second.News.Count > 0), $"Hai ngày liền không có gì mới.\n{Report}");
        string[] news = [.. days.SelectMany(d => d.News)];
        Assert.True(expected.All(news.Contains), $"Thiếu: {string.Join(", ", expected.Except(news))}.\n{Report}");
    }
}
