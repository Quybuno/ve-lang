using System.Text.RegularExpressions;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Tests;

/// <summary>
/// Máy chơi trọn một năm 56 ngày rồi sang xuân năm sau bốn ngày, để giữ đích ở mục 6 của MILESTONE_3_PLAN.md và mục 4, 7 của MILESTONE_4_PLAN.md: sang mùa nào cũng
/// vẫn có việc, có chuyện mới.
/// </summary>
public class YearPlaythroughTests
{
    private const int Season = 14, Seasons = 4, NextSpring = 4;
    internal static readonly string[] BuildOrder =
        ["nha_tranh", "san_phoi", "chuong_ga", "gieng", "nha_tranh", "kho_thoc", "kho_chung", "cong_lang", "nha_tranh", "quan_nuoc", "nha_tranh",
         "xuong_moc", "chuong_heo", "lo_gach", "nha_tranh", "ao_ca", "coi_xay", "chuong_trau", "cau_go", "nha_tranh", "bep_lang", "nha_ngoi_ba_gian", "cho_lang", "nha_ngoi_ba_gian", .. Enumerable.Repeat("duong_gach", 12), "dinh_lang"];
    private static readonly GameData Data = GameData.Load(RealData.Files());

    // Một ván dài dùng chung cho mọi kiểm thử ở đây. Cả năm thì ai rồi cũng biết ra ngồi nghe chuyện buổi tối, nên người này có ra.
    private static readonly Lazy<(List<PlayedDay> Days, AutoPlayer Player)> Year = new(() =>
    {
        AutoPlayer player = new(Data, PlaythroughTests.Newcomer, BuildOrder, joinsEvenings: true);
        return (player.Play(Season * Seasons + NextSpring), player);
    });

    [Fact]
    public void Summer_keeps_the_newcomer_busy()
    {
        Assert.True(Year.Value.Days.Take(Season).Any(d => d.News.Contains("bac_dien về")), $"Hộ làm ruộng phải về trước khi sang hạ.\n{Report}");
        KeepsBusy(1, "gieo rau_muong", "gieo dua_hau", "câu ca_me", "câu ca_qua", "mua ngo");
        Stores(1, 10, "rau_muong", "dua_hau");
    }

    [Fact]
    public void Autumn_keeps_the_newcomer_busy()
    {
        KeepsBusy(2, "gieo khoai_lang", "gieo bi_do", "câu ca_bong", "câu ca_chach");
        Stores(2, 10, "khoai_lang", "bi_do", "gao");   // thóc vụ hai gặt về là bác Điền xay ngay; hạt lạc mua từ chuyến thuyền cuối hạ, nhưng bí và khoai đã kín ruộng cạn
        Assert.Contains(Year.Value.Player.Sim.State.DanLang, v => v.Loai == "anh_doan");
    }

    [Fact]
    public void Winter_keeps_the_newcomer_busy()
    {
        KeepsBusy(3, "gieo su_hao", "gieo bap_cai", "gieo ca_chua", "câu ca_troi", "câu ca_chien");
        Stores(3, 1, "su_hao", "bap_cai", "ca_chua");   // cuối ngày chỉ còn vài món: thuyền mua, heo ăn, người làng nhận quà
    }

    /// <summary>Hết đông thì có nước vào ruộng, lại cấy lúa như năm đầu.</summary>
    [Fact]
    public void Second_year_starts_like_the_first()
    {
        PlayedDay[] days = [.. Year.Value.Days.Skip(Season * Seasons)];
        Assert.True(days.Length == NextSpring && days.All(d => d.Minutes >= 8), Report);
        Assert.True(Year.Value.Player.Sim.State.Vung.SelectMany(v => v.Ruong).Any(c => c.Cay == "lua" && c.Lon > 0), Report);
    }

    [Fact]
    public void The_village_is_still_sound_after_a_year()
    {
        GameState state = Year.Value.Player.Sim.State;
        StateCheck.Run(Data, state);
        Assert.DoesNotContain(state.Vung.SelectMany(v => v.Ruong), c => !Data.Cay[c.Cay].Mua.Contains(Year.Value.Player.Sim.Season) && c.Lon < Data.Cay[c.Cay].SoDemChin);
    }

    /// <summary>Làng cấp 3: có đủ xưởng, ông Gốm, trâu, và nông sản dư có chỗ dùng nên không nằm đầy kho.</summary>
    [Fact]
    public void Level_three_is_reached_and_used()
    {
        (List<PlayedDay> days, AutoPlayer player) = Year.Value;
        string[] news = [.. days.SelectMany(d => d.News)];
        string[] expected = ["làng cấp 3", "ong_gom về", "xong ao_ca", "xong coi_xay", "xong chuong_trau", "làm xuong_moc", "bón phân"];
        Assert.True(expected.All(news.Contains), $"Thiếu: {string.Join(", ", expected.Except(news))}.\n{Report}");
        Stores(2, 10, "gao");   // bác Điền xay, không phải người chơi
        Assert.Contains(player.Sim.State.Vung.SelectMany(v => v.VatNuoi), a => a.Loai == "trau");
        string[] kiln = ["gach", "ngoi"];
        Assert.All(kiln, item => Assert.True(player.Sim.InStock(item) <= 200, $"Dư {item}.\n{Report}"));
    }

    /// <summary>Đợt bốn: đủ người, có chợ, dựng xong đình trước khi hết năm đầu mà không kẹt vật liệu.</summary>
    [Fact]
    public void The_hall_is_finished_within_the_first_year()
    {
        (List<PlayedDay> days, AutoPlayer player) = Year.Value;
        // Lo bữa ăn tốn công và đồ trong kho nên đình làng chậm chừng một tuần; cho tới hết bốn ngày đầu xuân năm sau (Mốc 6 bước 1).
        string[] news = [.. days.Take(Season * Seasons + NextSpring).SelectMany(d => d.News)];
        string[] expected = ["xong cau_go", "làng cấp 4", "ong_chai về", "co_nep về", "cu_ti về", "bán ở chợ", "chi_sen về", "thay_khue về", "chi_tham về", "làng cấp 5", "xong dinh_lang"];
        Assert.True(expected.All(news.Contains), $"Thiếu: {string.Join(", ", expected.Except(news))}.\n{Report}");
        Assert.Equal(12, player.Sim.State.Vung.Sum(v => v.DanLang.Count));
    }

    /// <summary>
    /// Hàng dư có chỗ dùng: giúp theo lời nhờ, góp việc chung suốt năm, góp hội sau khi đã dựng đình. Hai hội trước còn đang để dành vật liệu nên người
    /// chơi máy chưa góp gì.
    /// </summary>
    [Fact]
    public void Requests_and_festivals_take_the_surplus()
    {
        string[] news = [.. Year.Value.Days.SelectMany(d => d.News)], gifts = [.. news.Where(n => n.StartsWith("góp "))], helps = [.. news.Where(n => n.StartsWith("giúp "))];
        Assert.True(gifts.Length >= 4 && helps.Length >= 2, $"Chỉ có: {string.Join(", ", gifts.Concat(helps))}.\n{Report}");
    }

    /// <summary>Thân dần suốt năm: cuối thu đã có người thân nhất, sang đông vẫn còn người lên mức.</summary>
    [Fact]
    public void Friendship_grows_all_year()
    {
        int[] days = [.. Year.Value.Days.Index().Where(d => d.Item.News.Any(n => n.Contains(" thân mức "))).Select(d => d.Index + 1)];
        int[] closest = [.. Year.Value.Days.Index().Where(d => d.Item.News.Any(n => n.EndsWith(" thân mức 5"))).Select(d => d.Index + 1)];
        Assert.True(closest is [> Season and <= 3 * Season, ..] && days.Any(d => d > 3 * Season), $"Lên mức ngày {string.Join(", ", days)}, thân nhất ngày {string.Join(", ", closest)}.\n{Report}");
    }

    /// <summary>
    /// Có tối trong mùa, kho còn ít nhất chừng này món đó, hoặc trong ngày đã đem giúp ai ít nhất chừng ấy. Bác Điền hay gặt trước người chơi
    /// nên không đếm lượt gặt.
    /// </summary>
    private static void Stores(int season, int atLeast, params string[] items) => Assert.All(items, item => Assert.True(
        Year.Value.Days.Skip(season * Season).Take(Season).Any(d => Regex.Match(d.Stock, $@"\b{item} (\d+)") is { Success: true } m && int.Parse(m.Groups[1].Value) >= atLeast
            || Data.LoiNho.Values.Any(r => r.Mon.GetValueOrDefault(item) >= atLeast && d.News.Contains($"giúp {r.Id}"))),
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
