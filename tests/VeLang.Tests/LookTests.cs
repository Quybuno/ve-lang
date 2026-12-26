using VeLang.Core;
using VeLang.Data;

namespace VeLang.Tests;

/// <summary>Tên và dáng vẻ người chơi (M3-T12).</summary>
public class LookTests
{
    private static readonly NhanVat Chosen = new("Đậu Đỏ", "goc_canh", "bui_cao", "hung", "nghe", DoiNon: true);

    [Fact]
    public void A_new_game_starts_with_the_first_choice_of_every_list()
    {
        Simulation sim = Simulation.NewGame(GameData.Load(RealData.Files()));
        Assert.Equal(new NhanVat("Mai", "mem_mai", "buoc_hai_ben", "den", "cham", DoiNon: false), sim.State.NhanVat);
    }

    [Fact]
    public void The_chosen_look_is_kept_in_the_save()
    {
        GameData data = GameData.Load(RealData.Files());
        Simulation sim = Simulation.NewGame(data);
        Assert.Equal(Result.OK, sim.Execute(new ChangeLook(Chosen)));

        GameState loaded = Persistence.GameStateJson.FromJson(Persistence.GameStateJson.ToJson(sim.State));
        Assert.Equal(Chosen, new Simulation(data, loaded).State.NhanVat);
    }

    public static TheoryData<NhanVat> Refused =>
    [
        Chosen with { Ten = "" }, Chosen with { Ten = "   " }, Chosen with { Ten = " Mai" }, Chosen with { Ten = "Mai\nMai" }, Chosen with { Ten = new string('a', 15) },
        Chosen with { GuongMat = "la" }, Chosen with { KieuToc = "la" }, Chosen with { MauToc = "la" }, Chosen with { MauAo = "la" },
    ];

    [Theory]
    [MemberData(nameof(Refused))]
    public void A_look_that_is_not_in_the_lists_changes_nothing_and_a_save_with_it_is_refused(NhanVat look)
    {
        GameData data = GameData.Load(RealData.Files());
        Simulation sim = Simulation.NewGame(data);
        NhanVat before = sim.State.NhanVat;
        Assert.NotEqual(Result.OK, sim.Execute(new ChangeLook(look)));
        Assert.Equal(before, sim.State.NhanVat);

        string save = Persistence.GameStateJson.ToJson(sim.State);
        string edited = save.Replace(LookJson(before), LookJson(look));
        Assert.NotEqual(save, edited);
        Assert.Throws<InvalidStateException>(() => StateCheck.Run(data, Persistence.GameStateJson.FromJson(edited)));
    }

    /// <summary>Đoạn của bản lưu nói về dáng vẻ này.</summary>
    private static string LookJson(NhanVat look)
    {
        Simulation sim = Simulation.NewGame(GameData.Load(RealData.Files()));
        sim.State.NhanVat = look;
        string save = Persistence.GameStateJson.ToJson(sim.State);
        int start = save.IndexOf("\"nhan_vat\"", StringComparison.Ordinal);
        return save[start..(save.IndexOf('}', start) + 1)];
    }
}
