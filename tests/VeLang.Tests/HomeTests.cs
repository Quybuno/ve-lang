using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>Nhà mình trên làng thật: ngủ nhờ, lều, nhà tranh, thêm gian (MILESTONE_6_PLAN mục 4).</summary>
public class HomeTests
{
    private static GameData Data { get; } = GameData.Load(RealData.TogetherFiles());

    private static Simulation Stocked()
    {
        Simulation sim = Simulation.NewGame(Data);
        OrderedDictionary<string, int> stock = sim.State.CongTrinh.First(c => c.Ton != null).TonKho!;
        stock.Clear();
        foreach ((string item, int amount) in new[] { ("go", 200), ("rom", 100), ("da", 30), ("tre", 10) }) stock[item] = amount;
        return sim;
    }

    /// <summary>Đi ngủ lúc bụng no, sức cạn, rồi xem sáng dậy đầy tới đâu.</summary>
    private static double Rest(Simulation sim)
    {
        TrangThaiNguoiChoi player = sim.State.NguoiChoi;
        (player.Bung, player.Suc) = (Data.CanBang.SinhTon!.BungDay, 0);
        Assert.Equal(Result.OK, sim.Execute(new Sleep()));
        return player.Suc!.Value / Data.CanBang.SinhTon.SucDay;
    }

    private static TrangThaiCongTrinh? Home(Simulation sim) => sim.State.Vung.SelectMany(v => v.CongTrinh).FirstOrDefault(c => Data.CongTrinh[c.Loai].ChoNgu);

    private static PlaceBuilding Tent(Simulation sim)
    {
        BanDo map = Data.BanDo[sim.Region.BanDo];
        return map.KichThuoc.TilesFrom(new Tile(0, 0)).Where(t => t.X >= 85).Select(t => new PlaceBuilding("leu", t)).First(c => sim.Check(c) == Result.OK);
    }

    private static Simulation WithTent()
    {
        Simulation sim = Stocked();
        Assert.Equal(Result.OK, sim.Execute(Tent(sim)));
        sim.Execute(new Sleep());
        return sim;
    }

    private static void Build(Simulation sim, string id, int nights)
    {
        Assert.Equal(Result.OK, sim.Execute(new ExtendHome(id)));
        for (int i = 0; i < nights; i++) sim.Execute(new Sleep());
    }

    [Fact]
    public void The_first_nights_are_spent_on_the_tea_ladys_porch()
    {
        Simulation sim = Stocked();
        Assert.Null(Home(sim));
        TrangThaiCongTrinh host = sim.State.CongTrinh.First(c => Data.CongTrinh[c.Loai].NguNho);
        Tile door = Data.CongTrinh[host.Loai].DoorAt(host.O);
        Assert.Equal((door.X + 0.5, door.Y + 0.5), (sim.State.NguoiChoi.X, sim.State.NguoiChoi.Y));
        Assert.Equal(Result.CHUA_CO_LEU, sim.Check(new ExtendHome("bep")));
        Assert.Equal(Data.CanBang.NhaMinh!.NguNho, Rest(sim), 3);
    }

    [Fact]
    public void A_tent_is_ready_next_morning_leaks_in_the_rain_and_is_the_only_home()
    {
        Simulation sim = WithTent();
        TrangThaiCongTrinh tent = Home(sim)!;
        Assert.Equal(("leu", 1), (tent.Loai, tent.DemDaQua));
        Assert.Equal(Result.DA_CO_NHA, sim.Check(Tent(Simulation.NewGame(Data)) with { }));
        bool dry = false, wet = false;
        for (int day = 0; day < 40 && !(dry && wet); day++)
        {
            bool rain = sim.IsRaining;
            Assert.Equal(rain ? 0.65 : 0.8, Rest(sim), 3);
            (dry, wet) = (dry || !rain, wet || rain);
        }
        Assert.True(dry && wet);
    }

    [Fact]
    public void The_house_grows_one_step_at_a_time_and_says_what_is_missing()
    {
        Simulation sim = WithTent();
        Assert.Equal(Result.NHA_NHO, sim.Check(new ExtendHome("bep")));
        Assert.Equal(Result.KHONG_CO_GI, sim.Check(new ExtendHome("nha_minh_ngoi")));
        Assert.Equal(Result.OK, sim.Execute(new ExtendHome("nha_nguoi_choi")));
        Assert.Equal(Result.DANG_DUNG_DO, sim.Check(new ExtendHome("bep")));
        sim.Execute(new Sleep());
        Assert.Equal("leu", Home(sim)!.Loai);   // đang dựng thì lều vẫn ở được
        sim.Execute(new Sleep());
        Assert.Equal("nha_nguoi_choi", Home(sim)!.Loai);
        Assert.Equal(0.9, Rest(sim), 3);
        Assert.Equal(Result.CHUA_CO_GIAN, sim.Check(new ExtendHome("buong_chua")));
        Assert.Equal(Result.CHUA_DU_GIAN, sim.Check(new ExtendHome("nha_minh_ngoi")));
        foreach (string room in (string[])["bep", "gian_giua", "buong_chua"]) Build(sim, room, 1);
        Assert.Equal(["bep", "gian_giua", "buong_chua"], sim.State.Nha!.Gian);
        Assert.Equal(Result.THIEU_VAT_LIEU, sim.Check(new ExtendHome("nha_minh_ngoi")));
        StateCheck.Run(Data, sim.Snapshot());
    }

    [Fact]
    public void Saving_halfway_through_keeps_the_rooms()
    {
        Simulation sim = WithTent();
        Build(sim, "nha_nguoi_choi", 2);
        Assert.Equal(Result.OK, sim.Execute(new ExtendHome("hien")));
        Simulation again = new(Data, GameStateJson.FromJson(GameStateJson.ToJson(sim.Snapshot())));
        sim.Execute(new Sleep());
        again.Execute(new Sleep());
        Assert.Equal(["hien"], again.State.Nha!.Gian);
        Assert.Equal(GameStateJson.ToJson(sim.Snapshot()), GameStateJson.ToJson(again.Snapshot()));
    }
}
