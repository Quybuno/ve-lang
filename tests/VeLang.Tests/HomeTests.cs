using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>Nhà mình trên làng thật: ngủ nhờ, lều, nhà tranh, thêm gian (MILESTONE_6_PLAN mục 4).</summary>
public class HomeTests
{
    private static GameData Data { get; } = GameData.Load(RealData.TogetherFiles());

    private static Simulation Stocked(bool neighbours = false)
    {
        Simulation sim = Simulation.NewGame(Data, neighbours);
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

    private static Simulation WithTent(bool neighbours = false)
    {
        Simulation sim = Stocked(neighbours);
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

    private static Simulation InNewHouse()
    {
        Simulation sim = WithTent();
        Build(sim, "nha_nguoi_choi", 2);
        Assert.Equal(RuleIds.VaoNha, sim.PeekInteract()?.ActionId);
        Assert.Equal(Result.OK, sim.Execute(new Interact()));
        Assert.Equal("nha_minh", sim.State.NguoiChoi.VungId);
        return sim;
    }

    private static void Stand(Simulation sim, int x, int y) => sim.PutPlayer("lang_chinh", "nha_minh", new Tile(x, y));

    [Fact]
    public void A_tent_is_slept_at_the_door_but_a_house_is_walked_into_and_out_of()
    {
        Assert.Equal(RuleIds.Ngu, WithTent().PeekInteract()?.ActionId);
        Simulation sim = InNewHouse();
        // Lùi xuống ngưỡng cửa thì ra lại đúng cửa ngoài.
        for (int i = 0; i < 120 && sim.State.NguoiChoi.VungId == "nha_minh"; i++) sim.Step(new MoveInput(0, 1));
        TrangThaiCongTrinh home = Home(sim)!;
        Tile door = Data.CongTrinh[home.Loai].DoorAt(home.O);
        Assert.Equal(("lang_cu", door.X + 0.5, door.Y + 0.5), (sim.State.NguoiChoi.VungId, sim.State.NguoiChoi.X, sim.State.NguoiChoi.Y));
        Assert.Equal(RuleIds.VaoNha, sim.PeekInteract()?.ActionId);
    }

    [Fact]
    public void The_bamboo_bed_is_there_and_sleeping_on_it_wakes_outside()
    {
        Simulation sim = InNewHouse();
        Stand(sim, 14, 11);   // ngay dưới chõng
        Assert.Equal(RuleIds.Ngu, sim.PeekInteract()?.ActionId);
        int day = sim.State.Ngay;
        Assert.Equal(Result.OK, sim.Execute(new Interact()));
        Assert.Equal((day + 1, "lang_cu"), (sim.State.Ngay, sim.State.NguoiChoi.VungId));
    }

    [Fact]
    public void Furniture_needs_its_room_and_a_wooden_bed_and_stove_help()
    {
        Simulation sim = InNewHouse();
        Stand(sim, 16, 12);
        Assert.Equal(Result.O_KHONG_XAY_DUOC, sim.Check(new PlaceBuilding("leu", new Tile(14, 9))) is var r && r == Result.DA_CO_NHA ? Result.O_KHONG_XAY_DUOC : r);
        Assert.Equal(Result.CHUA_CO_GIAN, sim.Check(new PlaceBuilding("chau_hoa_trong", new Tile(9, 10))));
        for (int x = 8; x < 13; x++) Assert.False(sim.Map.IsWalkable(new Tile(x, 11)));
        OrderedDictionary<string, int> stock = sim.Region.CongTrinh.FirstOrDefault(c => c.Ton != null)?.TonKho
            ?? sim.State.Vung.SelectMany(v => v.CongTrinh).First(c => c.Ton != null).TonKho!;
        (stock["dat_set"], stock["da"], stock["go"], stock["rom"]) = (40, 40, 200, 100);
        Assert.Equal(Result.SAI_GIAN, sim.Check(new PlaceBuilding("bep_dat", new Tile(18, 9))));
        Assert.Equal(Result.OK, sim.Execute(new PlaceBuilding("giuong_go", new Tile(17, 9))));
        sim.Execute(new Sleep());
        Assert.Equal(1.0, Rest(sim), 3);   // nhà tranh 90 %, giường gỗ thêm 10 %
        Build(sim, "bep", 1);
        sim.Execute(new Interact());
        Stand(sim, 12, 12);
        Assert.True(sim.Map.IsWalkable(new Tile(13, 11)));
        Assert.Equal(Result.OK, sim.Execute(new PlaceBuilding("bep_dat", new Tile(10, 9))));
        Stand(sim, 10, 10);
        Assert.Equal(RuleIds.NauAn, sim.PeekInteract()?.ActionId);
        StateCheck.Run(Data, sim.Snapshot());
        Simulation again = new(Data, GameStateJson.FromJson(GameStateJson.ToJson(sim.Snapshot())));
        Assert.Equal(GameStateJson.ToJson(sim.Snapshot()), GameStateJson.ToJson(again.Snapshot()));
        Assert.Equal(RuleIds.NauAn, again.PeekInteract()?.ActionId);
    }

    [Fact]
    public void Neighbours_you_know_drop_by_the_porch_at_dusk()
    {
        Simulation sim = WithTent(neighbours: true);
        Build(sim, "nha_nguoi_choi", 2);
        Build(sim, "hien", 1);
        TrangThaiBanChoi friend = sim.State.BanChoiList.First(b => !b.IsHelping);
        friend.QuanHe = new QuanHe(NgayNoi: sim.State.Ngay, Diem: 50);
        TrangThaiCongTrinh home = Home(sim)!;
        Tile door = Data.CongTrinh[home.Loai].DoorAt(home.O);
        sim.State.BuocTrongNgay = (Data.BanChoi.Quen.GioTuTap.Minutes - Data.CanBang.GioDay.Minutes) * Data.CanBang.BuocMoiPhutGame;
        double Away() => Math.Max(Math.Abs(friend.Than.X - door.X - 0.5), Math.Abs(friend.Than.Y - door.Y - 0.5));
        bool came = false;
        for (int i = 0; i < 60 * 60 * 4 && !came; i++)
        {
            sim.Step(default);
            came = friend.Than.VungId == "lang_cu" && Away() <= 3;
        }
        Assert.True(came, $"Còn cách {Away()} ô ở {friend.Than.VungId}.");
    }
}
