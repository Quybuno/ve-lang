using VeLang.Core;
using VeLang.Data;

namespace VeLang.Tests;

/// <summary>Đầu việc M2-T6: giếng. Giếng rộng 2 × 2 ở (10, 15), tâm (11, 16), tầm 4 ô nên phủ tới cột 15 của ruộng.</summary>
public class WellTests
{
    private const string Well = "data/cong_trinh/gieng.json", Map = "data/ban_do/lang_cu_m1.json";
    private static readonly GameData Data = GameData.Load(AddWell(TestWorld.Files()));

    [Fact]
    public void Near_a_well_one_watering_wets_the_row_in_front()
    {
        Simulation sim = WithCrops();
        sim.PutPlayer(14, 15, Huong.Xuong);
        Assert.Equal(RuleIds.Tuoi, sim.PressE());
        Assert.Equal([new(13, 16), new(14, 16), new(15, 16)], Wet(sim));
    }

    [Fact]
    public void Row_lies_across_the_way_the_player_faces()
    {
        Simulation sim = WithCrops();
        sim.PutPlayer(13, 16, Huong.Phai);
        sim.PressE();
        Assert.Equal([new(14, 15), new(14, 16), new(14, 17)], Wet(sim));
    }

    [Fact]
    public void Farther_away_only_the_faced_tile_gets_wet()
    {
        Simulation sim = WithCrops();
        sim.PutPlayer(16, 15, Huong.Xuong);                // ô (16, 16) cách tâm giếng 5 ô
        sim.PressE();
        Assert.Equal([new(16, 16)], Wet(sim));
        sim.PutPlayer(15, 15, Huong.Xuong);                // ô (15, 16) vừa đúng mép tầm
        sim.PressE();
        Assert.Equal([new(14, 16), new(15, 16), new(16, 16)], Wet(sim));
    }

    [Fact]
    public void Unfinished_well_gives_no_water()
    {
        Simulation sim = WithCrops();
        sim.State.CongTrinh[3].DemDaQua = 0;
        sim.PutPlayer(14, 15, Huong.Xuong);
        sim.PressE();
        Assert.Equal([new(14, 16)], Wet(sim));
    }

    [Fact]
    public void Ripe_and_empty_neighbours_are_left_alone()
    {
        Simulation sim = WithCrops();
        sim.State.RuongList.Find(r => r.O == new Tile(13, 16))!.Lon = 2;
        sim.State.RuongList.RemoveAll(r => r.O == new Tile(15, 16));
        sim.PutPlayer(14, 15, Huong.Xuong);
        sim.PressE();
        Assert.Equal([new(14, 16)], Wet(sim));
    }

    [Theory]
    [InlineData("\"tam\": 4", "\"tam\": 0", "nuoc.tam")]
    [InlineData("\"them_o\": 1", "\"them_o\": 0", "nuoc.them_o")]
    public void Bad_well_is_reported(string find, string replace, string key)
    {
        Dictionary<string, string> files = AddWell(TestWorld.Files());
        files[Well] = files[Well].Replace(find, replace);
        Assert.Contains(Assert.Throws<DataException>(() => GameData.Load(files)).Errors, e => e.File == Well && e.Key == key);
    }

    /// <summary>Thêm một cái giếng đã đào xong cạnh ruộng.</summary>
    internal static Dictionary<string, string> AddWell(Dictionary<string, string> files)
    {
        files[Well] =
            """
            {"id": "gieng", "nhom": "ha_tang", "kich_thuoc": [2, 2], "cua": 0, "chi_phi": {"go": 1}, "so_dem": 1, "cap_lang": 1,
             "nuoc": {"tam": 4, "them_o": 1}, "hinh": ["nen", "xong"]}
            """;
        files[Map] = files[Map].Replace("\"vat_nuoi\": [\"ga\"]}", "\"vat_nuoi\": [\"ga\"]}, {\"loai\": \"gieng\", \"o\": [10, 15]}");
        return files;
    }

    /// <summary>Ngô non phủ kín ba hàng ruộng 15, 16, 17.</summary>
    private static Simulation WithCrops()
    {
        Simulation sim = Simulation.NewGame(Data);
        for (int y = 15; y <= 17; y++)
            for (int x = 13; x <= 18; x++)
                sim.State.RuongList.Add(new TrangThaiRuong(new Tile(x, y), "ngo", lon: 0, daTuoi: false));
        return sim;
    }

    private static Tile[] Wet(Simulation sim) => [.. sim.State.Ruong.Where(r => r.DaTuoi).Select(r => r.O)];
}
