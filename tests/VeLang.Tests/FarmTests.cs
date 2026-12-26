using VeLang.Core;
using VeLang.Data;

namespace VeLang.Tests;

/// <summary>Ngô và gà. Ruộng từ (13, 14) tới (18, 17), cửa chuồng gà ở (25, 10), kho có sẵn 5 ngô.</summary>
public class FarmTests
{
    private static readonly GameData Data = GameData.Load(TestWorld.Files());
    private static readonly Tile Plot = new(13, 14);

    [Fact]
    public void Corn_watered_two_nights_gives_corn_and_straw()
    {
        Simulation sim = AtPlot();
        Assert.Equal(new Hint("gieo", Plot, "hat_ngo"), sim.PeekInteract());
        sim.PressE();
        Assert.Equal((Plot, "ngo", 0, false), Crop(sim));

        for (int night = 1; night <= 2; night++)
        {
            Assert.Equal("tuoi", sim.PressE());
            Assert.True(sim.State.Ruong[0].DaTuoi);
            Assert.Null(sim.PeekInteract()); // hôm nay tưới rồi thì thôi
            Sleep(sim);
            Assert.Equal((Plot, "ngo", night, false), Crop(sim));
        }

        sim.DrainEvents();
        Assert.Equal("gat", sim.PressE());
        Assert.Empty(sim.State.Ruong);
        Assert.Equal([("rom", 2, Plot), ("ngo", 3, Plot)], sim.State.Dong.Select(d => (d.Mon, d.So, d.O)));
        Assert.Equal(new ActionDone("gat", Plot), sim.DrainEvents()[^1]);
        Assert.Equal("nhat", sim.PeekInteract()?.ActionId);
    }

    [Theory]
    [InlineData("11", 2)]
    [InlineData("101", 3)]  // bỏ tưới một ngày thì chín chậm một ngày
    [InlineData("0011", 4)] // bỏ tưới lâu cũng không chết
    public void Skipping_water_only_delays_the_harvest(string watered, int ripeAfter)
    {
        Simulation sim = AtPlot();
        sim.PressE();
        int nights = 0;
        foreach (char day in watered)
        {
            Assert.NotEqual("gat", sim.PeekInteract()?.ActionId);
            if (day == '1') Assert.Equal("tuoi", sim.PressE());
            Sleep(sim);
            nights++;
        }
        Assert.Equal((ripeAfter, "gat"), (nights, sim.PeekInteract()?.ActionId));
        Sleep(sim); // cây chín để lại qua đêm vẫn còn nguyên
        Assert.Equal((Plot, "ngo", 2, false), Crop(sim));
    }

    [Fact]
    public void Nothing_is_sown_under_a_pile_or_outside_the_field()
    {
        Simulation sim = AtPlot();
        sim.State.DongList.Add(new TrangThaiDong(sim.State.IdKe++, Plot, "go", 1));
        sim.State.NguoiChoi.Tay = new SoHang("rom", 1); // không nhặt được, nên cũng không có gì để làm
        Assert.Null(sim.PeekInteract());
        sim.PutPlayer(5, 13, Huong.Xuong);
        Assert.Null(sim.PeekInteract());
    }

    [Fact]
    public void Sowing_works_while_carrying_goods()
    {
        Simulation sim = AtPlot();
        sim.State.NguoiChoi.Tay = new SoHang("ngo", 10);
        Assert.Equal("gieo", sim.PressE());
        Assert.Equal(new SoHang("ngo", 10), sim.State.NguoiChoi.Tay);
    }

    [Fact]
    public void Fed_hen_lays_one_egg_by_morning()
    {
        Simulation sim = AtCoop();
        sim.State.VatNuoi[0].DaVuotVe = true;
        Assert.Equal(new Hint("cho_an", new Tile(25, 10)), sim.PeekInteract());
        sim.PressE();
        Assert.Equal((true, 4), (sim.State.VatNuoi[0].DaAn, Corn(sim)));
        Assert.Contains(new StorageChanged(2, "ngo", 4), sim.DrainEvents());
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new Interact())); // ăn rồi thì thôi

        Sleep(sim);
        TrangThaiDong egg = Assert.Single(sim.State.Dong);
        Assert.Equal((new Tile(25, 10), "trung", 1), (egg.O, egg.Mon, egg.So));
        Assert.False(sim.State.VatNuoi[0].DaAn);
    }

    [Fact]
    public void Forgotten_hen_lays_nothing_and_stays_well()
    {
        Simulation sim = AtCoop();
        for (int i = 0; i < 3; i++) Sleep(sim);
        Assert.Empty(sim.State.Dong);
        Assert.Equal((1, 5), (sim.State.VatNuoi.Count, Corn(sim)));
        Assert.Equal("cho_an", sim.PeekInteract()?.ActionId);
    }

    [Fact]
    public void Empty_storage_says_there_is_no_food()
    {
        Simulation sim = AtCoop();
        sim.State.CongTrinh[1].TonKho!["ngo"] = 0;
        Assert.Null(sim.PeekInteract());
        Assert.Equal(Result.THIEU_THUC_AN, sim.Check(new Interact()));
        Assert.Equal(Result.THIEU_THUC_AN, sim.Execute(new Interact()));
        Assert.False(sim.State.VatNuoi[0].DaAn);
    }

    [Fact]
    public void One_visit_feeds_as_many_hens_as_the_corn_allows()
    {
        Dictionary<string, string> files = TestWorld.Files();
        const string map = "data/ban_do/lang_cu_m1.json";
        files[map] = files[map].Replace("[\"ga\"]", "[\"ga\", \"ga\", \"ga\"]").Replace("{\"ngo\": 5}", "{\"ngo\": 2}");
        Simulation sim = Simulation.NewGame(GameData.Load(files));
        sim.PutPlayer(25, 11, Huong.Len);
        Assert.Equal("cho_an", sim.PressE());
        Assert.Equal([true, true, false], sim.State.VatNuoi.Select(a => a.DaAn));
        Assert.Equal((0, Result.THIEU_THUC_AN), (Corn(sim), sim.Check(new Interact())));
        Sleep(sim);
        Assert.Equal(2, Assert.Single(sim.State.Dong).So);
    }

    /// <summary>Đứng trên bờ ruộng, nhìn xuống <see cref="Plot"/>.</summary>
    private static Simulation AtPlot()
    {
        Simulation sim = Simulation.NewGame(Data);
        sim.PutPlayer(13, 13, Huong.Xuong);
        return sim;
    }

    private static Simulation AtCoop()
    {
        Simulation sim = Simulation.NewGame(Data);
        sim.PutPlayer(25, 11, Huong.Len);
        return sim;
    }

    /// <summary>Ngủ một đêm rồi đứng lại chỗ cũ.</summary>
    private static void Sleep(Simulation sim)
    {
        TrangThaiNguoiChoi player = sim.State.NguoiChoi;
        (double x, double y) = (player.X, player.Y);
        Assert.Equal(Result.OK, sim.Execute(new Sleep()));
        (player.X, player.Y) = (x, y);
    }

    private static (Tile, string, int, bool) Crop(Simulation sim)
    {
        TrangThaiRuong crop = Assert.Single(sim.State.Ruong);
        return (crop.O, crop.Cay, crop.Lon, crop.DaTuoi);
    }

    private static int Corn(Simulation sim) => sim.State.CongTrinh[1].Ton!["ngo"];
}
