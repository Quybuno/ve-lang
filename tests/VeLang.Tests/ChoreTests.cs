using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>Việc vặt trong giờ làm và tối tụ họp, M3-T4, trên dữ liệu thật.</summary>
public class ChoreTests
{
    private static readonly GameData Data = GameData.Load(RealData.Files());

    /// <summary>Bà Tơ, chú Kha, cô Mây đều đã ở làng, có một chuồng gà.</summary>
    private static Simulation Everyone(GameData data)
    {
        Simulation sim = Simulation.NewGame(data);
        (sim.State.CongTrinh[1].TonKho!["go"], sim.State.CongTrinh[1].TonKho!["rom"], sim.State.CongTrinh[1].TonKho!["ngo"]) = (170, 100, 60);
        foreach (string id in (string[])["nha_tranh", "nha_tranh", "chuong_ga"])
            Assert.Contains(data.BanDo["lang_cu"].KichThuoc.TilesFrom(new Tile(0, 0)), t => sim.Execute(new PlaceBuilding(id, t)) == Result.OK);
        while (sim.State.DanLang.Count < 3) sim.Execute(new Sleep());
        sim.Execute(new Sleep());
        return sim;
    }

    private static int StepAt(int hour) => (hour - 6) * 60 * Data.CanBang.BuocMoiPhutGame;

    [Fact]
    public void Nobody_stands_still_for_half_a_minute_while_free_at_work()
    {
        Simulation sim = Everyone(Data);
        HashSet<string> kinds = [];
        for (int day = 0; day < 3; day++)
        {
            Dictionary<string, (Tile At, int Steps)> still = [];
            while (sim.State.BuocTrongNgay < StepAt(17))
            {
                sim.Step(default);
                foreach (TrangThaiDanLang v in sim.State.DanLang.Where(v => Data.DanLang[v.Loai].ViecVat != null))
                {
                    if (sim.PoseOf(v) is { } pose) kinds.Add(pose.Kind);
                    bool resting = sim.State.BuocTrongNgay >= StepAt(11) && sim.State.BuocTrongNgay < StepAt(13);
                    (Tile at, int steps) = still.GetValueOrDefault(v.Loai);
                    steps = v.O == at && v.BuocDi == 0 && v.Viec == null && !resting ? steps + 1 : 0;
                    still[v.Loai] = (v.O, steps);
                    Assert.True(steps <= 30 * Data.CanBang.BuocMoiGiay, $"{v.Loai} đứng yên ở {v.O} quá 30 giây, ngày {sim.State.Ngay}, bước {sim.State.BuocTrongNgay}.");
                }
            }
            sim.Execute(new Sleep());
        }
        Assert.Superset(new HashSet<string> { "deo_go", "quet_san", "rai_thoc" }, kinds);
    }

    /// <summary>So hai ván y hệt, một ván tắt hết việc vặt: hàng về kho cùng số lượng và gần như cùng lúc.</summary>
    [Fact]
    public void Chores_neither_slow_the_hauling_nor_touch_any_goods()
    {
        Dictionary<string, string> files = RealData.Files();
        foreach (string person in (string[])["chu_kha", "co_may"])
        {
            string path = $"data/dan_lang/{person}.json";
            files[path] = System.Text.RegularExpressions.Regex.Replace(files[path], "  \"(thich_viec|viec_vat)\": .*\n", "");
            Assert.DoesNotContain("viec_vat", files[path]);
        }
        Simulation busy = Everyone(Data), idle = Everyone(GameData.Load(files));
        List<int> busySteps = Deliveries(busy), idleSteps = Deliveries(idle);
        Assert.True(idleSteps.Count >= 20, $"Chỉ có {idleSteps.Count} chuyến.");
        Assert.Equal(idleSteps.Count, busySteps.Count);
        Assert.True(busySteps.Average() <= idleSteps.Average() * 1.1, $"Trung bình một chuyến {busySteps.Average():0} bước, không có việc vặt thì {idleSteps.Average():0}.");
        Assert.All(Data.Mon.Keys, item => Assert.Equal(idle.State.Total(item), busy.State.Total(item)));

        static List<int> Deliveries(Simulation sim)
        {
            List<int> took = [];
            sim.DrainEvents();
            for (int day = 0; day < 3; day++)
            {
                while (sim.State.BuocTrongNgay < StepAt(16))
                {
                    int now = sim.State.BuocTrongNgay;
                    if (now >= StepAt(7) && now < StepAt(16) && (now < StepAt(11) || now >= StepAt(13)) && now % 2000 == 0)
                        sim.State.DongList.Add(new TrangThaiDong(sim.State.IdKe++, new Tile(20 + now / 2000 % 5, 14), "rom", 5));
                    int dropped = now / 2000 * 2000;
                    sim.Step(default);
                    took.AddRange(sim.DrainEvents().OfType<HaulDelivered>().Where(h => h.ItemId == "rom").Select(_ => sim.State.BuocTrongNgay - dropped));
                }
                sim.Execute(new Sleep());
                sim.DrainEvents();
            }
            return took;
        }
    }

    [Fact]
    public void Noon_rest_is_spent_sitting_down()
    {
        Simulation sim = Everyone(Data);
        while (sim.State.BuocTrongNgay < StepAt(12)) sim.Step(default);
        Assert.All(sim.State.DanLang, v => Assert.Equal((RuleIds.Ngoi, true), (sim.PoseOf(v)?.Kind, sim.PoseOf(v)?.Seated)));
    }

    [Fact]
    public void Evening_brings_everyone_together_except_in_the_rain()
    {
        Simulation sim = Everyone(Data);
        while (sim.IsRaining) sim.Execute(new Sleep());
        while (sim.State.BuocTrongNgay < StepAt(19)) sim.Step(default);
        Assert.Equal(3, sim.State.DanLang.Select(v => v.O).Distinct().Count());
        Assert.All(sim.State.DanLang, v => Assert.Equal((RuleIds.TanGau, true), (sim.PoseOf(v)?.Kind, sim.PoseOf(v)?.Seated)));

        while (!sim.IsRaining) sim.Execute(new Sleep());
        while (sim.State.BuocTrongNgay < StepAt(19)) sim.Step(default);
        Assert.All(sim.State.DanLang.Where(v => Data.DanLang[v.Loai].LichMua != null), v => Assert.True(sim.IsHome(v), $"{v.Loai} vẫn ở ngoài mưa."));
    }

    [Fact]
    public void Reloading_in_the_middle_of_a_chore_changes_nothing()
    {
        Simulation played = Everyone(Data);
        played.Wait(3333);
        Simulation loaded = new(Data, GameStateJson.FromJson(GameStateJson.ToJson(played.State)));
        foreach (Simulation sim in (Simulation[])[played, loaded]) sim.Wait(StepAt(18));
        Assert.Equal(GameStateJson.ToJson(played.State), GameStateJson.ToJson(loaded.State));
    }
}
