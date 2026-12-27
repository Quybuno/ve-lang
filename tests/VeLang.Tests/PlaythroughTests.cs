using VeLang.Core;
using VeLang.Data;

namespace VeLang.Tests;

/// <summary>
/// Máy chơi trọn hai tuần trên dữ liệu thật để giữ nhịp ở mục 3 của MILESTONE_2_PLAN.md và đích ở MILESTONE_3_PLAN.md. Chỉnh số trong
/// <c>game/data</c> mà kiểm thử này báo sai thì nhịp đã lệch: xem lại số trước, đừng vội sửa kiểm thử.
/// </summary>
public class PlaythroughTests
{
    private const int TwoWeeks = 14;
    private static readonly string[] BuildOrder = ["nha_tranh", "san_phoi", "chuong_ga", "gieng", "nha_tranh", "kho_thoc", "kho_chung", "cong_lang", "nha_tranh", "quan_nuoc", "nha_tranh", "xuong_moc", "chuong_heo"];

    /// <summary>Người mới: vừa đi vừa nghĩ, đi vòng, đọc kỹ, tới 21:00 thì về ngủ, dựng gì mới gom hàng cho món đó.</summary>
    internal static readonly PlayStyle Newcomer = new(ThinkSeconds: 3, Detour: 1.6, ReadSeconds: 12, BedHour: 21, PlansAhead: 1);

    /// <summary>Không ai chơi nhanh hơn được thế này: không nghĩ, không đi vòng, gom hàng trước cho mọi công trình.</summary>
    internal static readonly PlayStyle Perfect = new(ThinkSeconds: 0, Detour: 1, ReadSeconds: 2, BedHour: 24, PlansAhead: 8);

    [Fact]
    public void Newcomer_always_has_something_to_wake_up_for()
    {
        (List<PlayedDay> days, AutoPlayer player) = Play(Newcomer);
        double beforeFirstHousehold = days.TakeWhile(d => !d.News.Contains("chu_kha về")).Sum(d => d.Minutes);
        InWindow(days, "chu_kha về", 2, 2);
        Assert.True(beforeFirstHousehold <= 20, $"Hộ đầu tiên về sau {beforeFirstHousehold:0} phút.\n{Report(days)}");
        InWindow(days, "co_may về", 5, 8);
        InWindow(days, "làng cấp 2", 6, TwoWeeks);
        InWindow(days, "gặt lua", 6, TwoWeeks);
        InWindow(days, "xong cong_lang", 10, TwoWeeks);
        Assert.True(days.All(d => d.News.Count > 0), $"Có ngày không có gì mới.\n{Report(days)}");
        Assert.True(player.Sim.State.Xu <= 250, $"Hết hai tuần còn dư nhiều xu mà không có gì để mua.\n{Report(days)}");
        Assert.True(days.Take(5).All(d => d.Minutes > 5), $"Tuần đầu có ngày chưa làm gì đã hết việc.\n{Report(days)}");
        Assert.True(days.Skip(5).All(d => d.Minutes > 7.5), $"Tuần hai có ngày trống việc.\n{Report(days)}");
        Assert.DoesNotContain(days, d => d.News.Contains("kho đầy"));
    }

    /// <summary>Gánh gom thì dân làng đỡ đi những chuyến gần như trống. Trứng mỗi sáng chỉ vài quả nên không tính.</summary>
    [Fact]
    public void Villagers_carry_nearly_full_loads()
    {
        (List<PlayedDay> days, AutoPlayer player) = Play(Newcomer);
        HaulDelivered[] hauls = [.. player.Hauls.Where(h => !Data.VatNuoi.Values.Any(a => a.Ra.ContainsKey(h.ItemId)))];
        string table = string.Join("; ", hauls.GroupBy(h => h.ItemId).Select(g => $"{g.Key} {g.Count()} chuyến, mỗi chuyến {g.Average(h => h.Amount):0.0}"));
        Assert.True(hauls.Average(h => h.Amount) > 7, $"Trung bình {hauls.Average(h => h.Amount):0.0}: {table}\n{Report(days)}");
        Assert.Contains(hauls, h => h.ItemId == "lua_tuoi");
    }

    [Fact]
    public void Even_a_perfect_player_cannot_use_everything_up_at_once()
    {
        (List<PlayedDay> days, _) = Play(Perfect);
        InWindow(days, "chu_kha về", 2, 3);
        InWindow(days, "làng cấp 2", 6, 10);
        int[] relics = [.. Data.Mon.Keys.Select(item => days.FindIndex(d => d.News.Contains($"chuyện {item}"))).Where(day => day >= 0)];
        Assert.True(relics.Length == 3 && relics.Distinct().Count() == 3 && relics.Max() >= 6, $"Đồ cũ lộ ra quá sớm hoặc cùng một ngày.\n{Report(days)}");
    }

    private static GameData Data { get; } = GameData.Load(RealData.Files());

    private static (List<PlayedDay> Days, AutoPlayer Player) Play(PlayStyle style)
    {
        AutoPlayer player = new(Data, style, BuildOrder);
        List<PlayedDay> days = player.Play(TwoWeeks);
        StateCheck.Run(Data, player.Sim.State);
        return (days, player);
    }

    private static void InWindow(List<PlayedDay> days, string news, int first, int last)
    {
        int day = days.Find(d => d.News.Contains(news))?.Day ?? int.MaxValue;
        Assert.True(day >= first && day <= last, $"\"{news}\" phải ở ngày {first} tới {last}, đang là {(day == int.MaxValue ? "không bao giờ" : $"ngày {day}")}.\n{Report(days)}");
    }

    internal static string Report(IEnumerable<PlayedDay> days) =>
        string.Join("\n", days.Select(d => $"{d.Day,2} {d.Minutes,5:0.0} phút, ngủ {d.BedTime} | {string.Join("; ", d.News)} | {d.Stock}"));
}
