using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>Đầu việc M2-T6: sân phơi. Sân rộng 4 × 3 ở (3, 16), đi qua được, không có cửa.</summary>
public class DryingTests
{
    private const string Yard = "data/cong_trinh/san_phoi.json", Items = "data/mon.json", Map = "data/ban_do/lang_cu_m1.json", Weather = "data/thoi_tiet.json", Balance = "data/can_bang.json";
    private static readonly GameData Data = GameData.Load(AddYard(TestWorld.Files()));
    private static readonly Tile Corner = new(3, 16), Spot = new(4, 16);

    [Fact]
    public void Wet_rice_spread_on_a_sunny_day_is_dry_in_the_morning()
    {
        Simulation sim = AtTheYard();
        Assert.Equal(new Hint(RuleIds.Phoi, Spot), sim.PeekInteract());
        Assert.Equal(RuleIds.Phoi, sim.PressE());
        Assert.Null(sim.State.NguoiChoi.Tay);
        Assert.Equal([("lua_tuoi", 7, Spot)], Piles(sim));
        sim.Execute(new Sleep());
        Assert.Equal([("thoc", 7, Spot)], Piles(sim));
        sim.PutPlayer(Spot.X, Spot.Y, Huong.Xuong);       // sân đi qua được nên đứng ngay trên đống thóc
        Assert.Equal(RuleIds.Nhat, sim.PressE());
        Assert.Equal(new SoHang("thoc", 7), sim.State.NguoiChoi.Tay);
    }

    [Fact]
    public void Rice_in_the_rain_waits_and_loses_nothing()
    {
        Simulation sim = AtTheYard(GameData.Load(AddYard(Raining(TestWorld.Files()))));
        sim.PressE();
        sim.Execute(new Sleep());
        Assert.Equal([("lua_tuoi", 7, Spot)], Piles(sim));
        sim.Execute(new Sleep());                          // ngày 2 nắng
        Assert.Equal([("thoc", 7, Spot)], Piles(sim));
    }

    /// <summary>Lúa để ngoài ruộng: dân gánh ra sân, mỗi ô một gánh, sáng sau thành thóc.</summary>
    [Theory]
    [InlineData(33, 0)]
    [InlineData(127, 7)]   // sân 12 ô, mỗi ô 10
    public void Villagers_spread_the_rice(int harvested, int left)
    {
        Simulation sim = Simulation.NewGame(Data);
        TrangThaiCongTrinh home = sim.State.CongTrinh[0];
        Tile door = new(18, 10), field = new(10, 18);
        sim.State.DanLangList.Add(new TrangThaiDanLang("chu_kha", home.Id, door, door, 0, moiVe: false, viec: null, ngayVe: 1));
        sim.State.DongList.Add(new TrangThaiDong(sim.State.IdKe++, field, "lua_tuoi", harvested));
        while (sim.State.BuocTrongNgay < Data.CanBang.BuocMoiNgay) sim.Step(default);
        Assert.Equal(left, sim.State.Dong.Where(d => d.O == field).Sum(d => d.So));
        Assert.All(Piles(sim).Where(p => p.Item3 != field), p => Assert.InRange(p.Item2, 1, 10));
        sim.Execute(new Sleep());
        Assert.Equal((harvested - left, left), (sim.State.Total("thoc"), sim.State.Total("lua_tuoi")));
    }

    /// <summary>Giữ phím E thì trải xong phải thôi, không hốt lên lại.</summary>
    [Fact]
    public void Drying_goods_stay_on_the_yard()
    {
        Simulation sim = AtTheYard();
        sim.PressE();
        Assert.Null(sim.PeekInteract());
        sim.State.NguoiChoi.Tay = new SoHang("lua_tuoi", 2);
        Assert.Equal(RuleIds.Phoi, sim.PressE());          // tay còn chỗ, nhưng trải tiếp chứ không nhặt
        Assert.Equal([("lua_tuoi", 9, Spot)], Piles(sim));
    }

    [Fact]
    public void Goods_that_need_no_drying_are_not_put_on_the_yard()
    {
        Simulation sim = AtTheYard();
        sim.State.NguoiChoi.Tay = new SoHang("rom", 3);
        Assert.Null(sim.PeekInteract());
    }

    [Fact]
    public void Rice_dries_only_on_a_finished_yard()
    {
        Simulation sim = AtTheYard();
        sim.State.CongTrinh[3].DemDaQua = 0;
        Assert.Null(sim.PeekInteract());
        sim.State.DongList.Add(new TrangThaiDong(90, Spot, "lua_tuoi", 3));
        sim.State.DongList.Add(new TrangThaiDong(91, new Tile(10, 20), "lua_tuoi", 3));
        sim.State.IdKe = 92;
        sim.Execute(new Sleep());                          // sân xong đúng đêm nay, ngày qua chưa phơi được
        Assert.Equal(["lua_tuoi", "lua_tuoi"], sim.State.Dong.Select(d => d.Mon));
        sim.Execute(new Sleep());
        Assert.Equal([("lua_tuoi", 3, new Tile(10, 20)), ("thoc", 3, Spot)], Piles(sim));
    }

    [Fact]
    public void Storage_refuses_wet_rice_and_says_so()
    {
        Simulation sim = AtTheYard();
        sim.PutPlayer(18, 10, Huong.Len);
        Assert.Equal(Result.KHO_KHONG_NHAN, sim.Execute(new Interact()));
        sim.PutPlayer(25, 10, Huong.Len);                  // cửa chuồng gà không phải kho, nên không có gì để từ chối
        sim.State.VatNuoi[0].DaAn = true;
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new Interact()));
    }

    [Fact]
    public void People_walk_across_the_yard_and_nothing_can_be_built_on_it()
    {
        Simulation sim = AtTheYard();
        Assert.True(Data.CongTrinh["san_phoi"].FootprintAt(Corner).All(sim.Map.IsWalkable));
        sim.State.CongTrinh[1].TonKho!["go"] = 60;
        sim.State.CongTrinh[1].TonKho!["rom"] = 40;
        Assert.Equal(Result.VUONG, sim.Check(new PlaceBuilding("nha_tranh", new Tile(3, 18))));
        Assert.Equal(Result.OK, sim.Check(new PlaceBuilding("nha_tranh", new Tile(3, 19))));
        Assert.Equal(Result.OK, sim.Check(new MoveBuilding(sim.State.CongTrinh[3].Id, new Tile(3, 17))));
    }

    /// <summary>Sân nằm cuối một hẻm rộng 4 ô, vào từ phía dưới: nhà đặt lấp hẻm thì cửa nhà vẫn thoáng nhưng không ai lên sân được nữa.</summary>
    [Fact]
    public void Yard_must_stay_reachable()
    {
        Dictionary<string, string> files = AddYard(TestWorld.Files());
        string[] lines = files[Map].Replace("\"o\": [3, 16]", "\"o\": [4, 13]").Split('\n');
        int firstRow = Array.FindIndex(lines, l => l.Contains("\"nen\"")) + 1;
        for (int y = 12; y <= 19; y++)
            for (int x = 3; x <= 8; x++)
                if (y == 12 || x is 3 or 8) lines[firstRow + y] = lines[firstRow + y].Remove(5 + x, 1).Insert(5 + x, "~");
        files[Map] = string.Join('\n', lines);
        Simulation sim = Simulation.NewGame(GameData.Load(files));
        (sim.State.CongTrinh[1].TonKho!["go"], sim.State.CongTrinh[1].TonKho!["rom"]) = (60, 40);
        PlaceBuilding inTheAlley = new("nha_tranh", new Tile(4, 16));
        Assert.Equal(Result.CHAN_DUONG, sim.Check(inTheAlley));
        Assert.Equal(Result.OK, sim.Execute(new MoveBuilding(4, new Tile(20, 19))));
        Assert.Equal(Result.OK, sim.Execute(inTheAlley));
        Assert.Equal(Result.CHAN_DUONG, sim.Check(new MoveBuilding(4, new Tile(4, 13))));   // dời sân vào lại cũng không được
    }

    [Fact]
    public void Yard_survives_saving()
    {
        Simulation sim = AtTheYard();
        sim.PressE();
        GameState loaded = GameStateJson.FromJson(GameStateJson.ToJson(sim.State));
        StateCheck.Run(Data, loaded);
        Assert.Equal(Piles(sim), Piles(new Simulation(Data, loaded)));
    }

    [Theory]
    [InlineData("\"di_qua\": true, ", "", "cua")]
    [InlineData("\"di_qua\": true, ", "\"cua\": 1, ", "phoi")]
    [InlineData("\"di_qua\": true, ", "\"di_qua\": true, \"nguoi\": 2, ", "di_qua")]
    [InlineData("{\"lua_tuoi\": \"thoc\"}", "{\"rom\": \"thoc\"}", "phoi.rom")]
    [InlineData("{\"lua_tuoi\": \"thoc\"}", "{\"lua_tuoi\": \"hat_ngo\"}", "phoi.lua_tuoi")]
    [InlineData("{\"lua_tuoi\": \"thoc\"}", "{\"lua_tuoi\": \"x\"}", "phoi.lua_tuoi")]
    public void Bad_yard_is_reported(string find, string replace, string key)
    {
        Dictionary<string, string> files = AddYard(TestWorld.Files());
        Assert.Contains(find, files[Yard]);
        files[Yard] = files[Yard].Replace(find, replace);
        Assert.Contains(Assert.Throws<DataException>(() => GameData.Load(files)).Errors, e => e.File == Yard && e.Key == key);
    }

    /// <summary>Thêm lúa tươi, thóc và một sân phơi đã xong, người chơi dời được.</summary>
    internal static Dictionary<string, string> AddYard(Dictionary<string, string> files)
    {
        files[Yard] =
            """
            {"id": "san_phoi", "nhom": "kho_bai", "kich_thuoc": [4, 3], "di_qua": true, "chi_phi": {"go": 1}, "so_dem": 1, "cap_lang": 1,
             "phoi": {"lua_tuoi": "thoc"}, "hinh": ["nen", "xong"]}
            """;
        files[Items] = files[Items].Insert(1, "{\"id\": \"thoc\", \"loai\": \"do_kho\"}, {\"id\": \"lua_tuoi\", \"loai\": \"do_uot\"},");
        files[Map] = files[Map].Replace("\"vat_nuoi\": [\"ga\"]}", "\"vat_nuoi\": [\"ga\"]}, {\"loai\": \"san_phoi\", \"o\": [3, 16]}");
        files[Balance] = files[Balance].Replace("\"dung_duoc\": [", "\"dung_duoc\": [\"san_phoi\", ");
        return files;
    }

    private static Dictionary<string, string> Raining(Dictionary<string, string> files)
    {
        files[Weather] = files[Weather].Replace("{}", "{\"xuan\": [1]}");
        return files;
    }

    /// <summary>Đứng trên bãi cỏ phía trên sân, quay xuống sân, tay cầm 7 lúa tươi.</summary>
    private static Simulation AtTheYard(GameData? data = null)
    {
        Simulation sim = Simulation.NewGame(data ?? Data);
        sim.PutPlayer(Spot.X, Spot.Y - 1, Huong.Xuong);
        sim.State.NguoiChoi.Tay = new SoHang("lua_tuoi", 7);
        return sim;
    }

    private static (string, int, Tile)[] Piles(Simulation sim) => [.. sim.State.Dong.Select(d => (d.Mon, d.So, d.O))];
}
