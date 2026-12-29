using System.Text.Json.Nodes;
using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;
using static VeLang.Tests.TwoRegions;

namespace VeLang.Tests;

/// <summary>Đầu việc M2-T1: nhiều vùng, lối đi giữa hai vùng.</summary>
public class RegionTests
{
    private static readonly GameData Data = GameData.Load(Files());

    [Fact]
    public void Going_next_door_and_back_loses_nothing()
    {
        Simulation sim = Simulation.NewGame(Data);
        sim.PutPlayer(13, 4, Huong.Len);
        for (int i = 0; i < 2; i++) sim.PressE();          // chặt cây (13, 3), nhặt gỗ
        sim.PutPlayer(15, 4, Huong.Len);
        sim.PressE();                                      // chặt cây (15, 3), để gỗ lại trên đất
        sim.PutPlayer(13, 13, Huong.Xuong);
        for (int i = 0; i < 2; i++) sim.PressE();          // gieo, tưới
        string village = Part(sim, "vung");
        sim.DrainEvents();

        CrossTo(sim, VillageArrival, new MoveInput(0, 1));
        Assert.Equal("bai_song", sim.Region.VungId);
        Assert.Equal(new RegionEntered("lang_chinh", "bai_song"), Assert.Single(sim.DrainEvents()));
        Assert.Equal((RiversideArrival.X + 0.5, RiversideArrival.Y + 0.5), (sim.State.NguoiChoi.X, sim.State.NguoiChoi.Y));
        Assert.Equal(new SoHang("go", 10), sim.State.NguoiChoi.Tay);
        Assert.Equal((14, 12), (sim.Map.Cols, sim.Map.Rows));

        CrossTo(sim, RiversideExit with { Y = 1 }, new MoveInput(0, -1));
        Assert.Equal("lang_cu", sim.Region.VungId);
        Assert.Equal((VillageArrival.X + 0.5, VillageArrival.Y + 0.5), (sim.State.NguoiChoi.X, sim.State.NguoiChoi.Y));
        Assert.Equal(new SoHang("go", 10), sim.State.NguoiChoi.Tay);
        Assert.Equal(village, Part(sim, "vung"));
    }

    [Fact]
    public void Player_works_in_the_region_they_stand_in()
    {
        Simulation sim = Simulation.NewGame(Data);
        CrossTo(sim, VillageArrival, new MoveInput(0, 1));
        sim.PutPlayer(2, 7, Huong.Len);
        Assert.Equal("chat_cay", sim.PressE());
        Assert.Equal([new TaiNguyenDaLay(new Tile(2, 6), 1)], sim.State.Vung[1].DaLay);
        Assert.Equal(("go", 10), (sim.State.Vung[1].Dong[0].Mon, sim.State.Vung[1].Dong[0].So));
        Assert.Empty(sim.State.Vung[0].DaLay);

        // Ngủ ở đâu thì sáng ra cũng đứng trước nhà mình.
        sim.Execute(new Sleep());
        Assert.Equal(("lang_cu", 10.5, 10.5), (sim.Region.VungId, sim.State.NguoiChoi.X, sim.State.NguoiChoi.Y));
        Assert.Single(sim.State.Vung[1].Dong);
    }

    /// <summary>Bản lưu mẫu có Chú Kha đang gánh dở. Người chơi ở lại hay sang sông thì việc trong làng vẫn y như nhau.</summary>
    [Fact]
    public void Work_goes_on_in_the_region_left_behind()
    {
        GameState start = GameStateJson.FromJson(SaveFileTests.Sample);
        Simulation stays = new(Data, start.Copy()), leaves = new(Data, start.Copy());
        foreach (Simulation sim in (Simulation[])[stays, leaves]) sim.PutPlayer(VillageArrival.X, VillageArrival.Y, Huong.Xuong);
        stays.Wait(CrossTo(leaves, VillageArrival, new MoveInput(0, 1)));
        Assert.NotEqual(stays.Region.VungId, leaves.Region.VungId);

        bool delivered = false;
        for (int i = 0; i < 20000; i++)
        {
            stays.Step(default);
            leaves.Step(default);
            IReadOnlyList<IGameEvent> events = stays.DrainEvents();
            delivered |= events.Any(e => e is HaulDelivered);
            Assert.Equal(events, leaves.DrainEvents().Where(e => e is not RegionEntered));
        }
        Assert.True(delivered);
        Assert.Equal(Part(stays, "vung"), Part(leaves, "vung"));
        foreach (Simulation sim in (Simulation[])[stays, leaves]) sim.Execute(new Sleep());
        Assert.Equal(GameStateJson.ToJson(stays.State), GameStateJson.ToJson(leaves.State));
    }

    [Fact]
    public void Exits_name_the_region_on_the_other_side()
    {
        Simulation sim = RichVillage();
        Assert.Contains(sim.Exits, exit => exit.RegionId == "bai_song");
        CrossTo(sim, VillageArrival, new MoveInput(0, 1));
        Assert.All(sim.Exits, exit => Assert.Equal("lang_cu", exit.RegionId));
    }

    [Fact]
    public void Exits_and_arrivals_stay_open()
    {
        Simulation sim = RichVillage();
        CrossTo(sim, VillageArrival, new MoveInput(0, 1));
        sim.PutPlayer(13, 1, Huong.Xuong);
        Assert.Equal(Result.CHAN_DUONG, sim.Check(new PlaceBuilding("nha_tranh", new Tile(3, 0)))); // đè lên lối đi
        Assert.Equal(Result.CHAN_DUONG, sim.Check(new PlaceBuilding("nha_tranh", new Tile(8, 3)))); // đè lên ô vừa sang tới
        Assert.Equal(Result.OK, sim.Check(new PlaceBuilding("nha_tranh", new Tile(8, 6))));
    }

    [Fact]
    public void House_by_the_river_uses_the_storage_of_the_village()
    {
        Simulation sim = RichVillage();
        CrossTo(sim, VillageArrival, new MoveInput(0, 1));
        Assert.Empty(sim.Missing("nha_tranh"));
        Assert.Equal(Result.OK, sim.Execute(new PlaceBuilding("nha_tranh", new Tile(8, 6))));
        IReadOnlyDictionary<string, int> stock = sim.State.Vung[0].CongTrinh[1].Ton!;
        Assert.Equal((10, 5, 5), (stock["go"], stock["rom"], stock["ngo"]));
        Assert.Equal(50, sim.Missing("nha_tranh")["go"]);
        Assert.Equal(Result.THIEU_VAT_LIEU, sim.Check(new PlaceBuilding("nha_tranh", new Tile(0, 2))));

        for (int i = 0; i < 2; i++) sim.Execute(new Sleep());
        TrangThaiDanLang kha = Assert.Single(sim.State.Vung[1].DanLang);
        Assert.Equal(new Tile(0, 1), kha.O);
        sim.Wait(Data.CanBang.BuocMoiNgay); // vùng này không có kho nên cả ngày không có gì để gánh, tối vẫn về nhà
        Assert.Equal(new Tile(9, 9), kha.O);
        Assert.True(sim.IsHome(kha));
        Assert.Empty(sim.State.Vung[0].DanLang);
    }

    [Fact]
    public void Storage_next_door_only_gives_what_the_near_one_lacks()
    {
        GameState state = RichVillage().State;
        state.CongTrinhList[1].TonKho!["go"] = 50;
        state.Vung[1].CongTrinhList.Add(new TrangThaiCongTrinh(state.IdKe++, "kho_moc1", new Tile(8, 6), demDaQua: 0, new Dictionary<string, int> { ["go"] = 25, ["rom"] = 9 }));
        Simulation sim = new(Data, state);
        Assert.Equal(Result.OK, sim.Execute(new PlaceBuilding("nha_tranh", new Tile(3, 6))));
        Assert.Equal((0, 5), (sim.State.CongTrinh[1].Ton!["go"], sim.State.CongTrinh[1].Ton!["rom"]));
        Assert.Equal((15, 9), (sim.State.Vung[1].CongTrinh[0].Ton!["go"], sim.State.Vung[1].CongTrinh[0].Ton!["rom"]));
    }

    [Fact]
    public void One_person_moves_in_only_once_in_the_whole_village()
    {
        Simulation sim = RichVillage(houses: 2);
        Assert.Equal(Result.OK, sim.Execute(new PlaceBuilding("nha_tranh", new Tile(3, 6))));
        CrossTo(sim, VillageArrival, new MoveInput(0, 1));
        Assert.Equal(Result.OK, sim.Execute(new PlaceBuilding("nha_tranh", new Tile(8, 6))));
        for (int i = 0; i < 3; i++) sim.Execute(new Sleep());
        Assert.Equal(("chu_kha", 1, 0), (sim.State.Vung[0].DanLang[0].Loai, sim.State.Vung[0].DanLang.Count, sim.State.Vung[1].DanLang.Count));
    }

    [Fact]
    public void Region_born_after_the_save_joins_the_old_game()
    {
        GameState old = GameStateJson.FromJson(SaveFileTests.Sample);
        StateCheck.Run(Data, old);
        Simulation sim = new(Data, old);
        Assert.Equal(["lang_cu", "bai_song"], sim.State.Vung.Select(v => v.VungId));
        StateCheck.Run(Data, sim.State);
        Assert.Equal(GameStateJson.ToJson(sim.State), GameStateJson.ToJson(new Simulation(Data, GameStateJson.FromJson(GameStateJson.ToJson(sim.State))).State));
    }

    [Theory]
    [InlineData("\"vung_id\":\"bai_song\",\"ban_do\":\"bai_song_thu\"", "\"vung_id\":\"lang_cu\",\"ban_do\":\"lang_cu_m1\"")] // một vùng hai lần
    [InlineData("\"nguoi_choi\":{\"lang_id\":\"lang_chinh\",\"vung_id\":\"lang_cu\"", "\"nguoi_choi\":{\"lang_id\":\"lang_chinh\",\"vung_id\":\"doi_tre\"")]
    [InlineData("\"dong\":[]", "\"dong\":[{\"id\":2,\"o\":[1,1],\"mon\":\"go\",\"so\":1}]")]                                   // id đã có ở vùng kia
    public void Save_with_wrong_regions_is_refused(string find, string replace)
    {
        string save = GameStateJson.ToJson(new Simulation(Data, GameStateJson.FromJson(SaveFileTests.Sample)).State);
        Assert.Equal(2, save.Split(find).Length); // chỗ sửa phải có đúng một
        Assert.Throws<InvalidStateException>(() => StateCheck.Run(Data, GameStateJson.FromJson(save.Replace(find, replace))));
    }

    [Fact]
    public void One_person_in_two_regions_is_refused()
    {
        Simulation sim = new(Data, GameStateJson.FromJson(SaveFileTests.Sample));
        TrangThaiVung river = sim.State.Vung[1];
        river.CongTrinhList.Add(new TrangThaiCongTrinh(sim.State.IdKe++, "nha_tranh", new Tile(8, 6), demDaQua: 2));
        StateCheck.Run(Data, sim.State);
        river.DanLangList.Add(new TrangThaiDanLang("chu_kha", river.CongTrinh[0].Id, new Tile(9, 9), new Tile(9, 9), buocDi: 0, moiVe: false, viec: null, ngayVe: 1));
        Assert.Throws<InvalidStateException>(() => StateCheck.Run(Data, sim.State));
    }

    [Theory]
    [InlineData(Village, "\"vung\": \"bai_song\"", "\"vung\": \"x\"", "loi_di[0].vung")]
    [InlineData(Village, "\"vung\": \"bai_song\"", "\"vung\": \"lang_cu\"", "loi_di[0].vung")]
    [InlineData(Village, "\"o\": [20, 23]", "\"o\": [38, 23]", "loi_di[0].o")]
    [InlineData(Village, "\"toi\": [9, 4]", "\"toi\": [9, 11]", "loi_di[0].toi")]
    [InlineData(Village, "\"toi\": [9, 4]", "\"toi\": [9, 40]", "loi_di[0].toi")]
    [InlineData(Village, "\"toi\": [9, 4]", "\"toi\": [5, 0]", "loi_di[0].toi")]                                              // sang rồi về ngay
    [InlineData(Village, "\"loi_di\": [{\"o\": [20, 23], \"vung\": \"bai_song\", \"toi\": [9, 4]}],", "", "loi_di[0].vung", Riverside)] // không có đường về
    [InlineData(Riverside, "\"vung_id\": \"bai_song\"", "\"vung_id\": \"lang_cu\"", "vung_id")]
    public void Bad_exits_are_reported(string file, string find, string replace, string key, string? reportedIn = null)
    {
        Dictionary<string, string> files = Files();
        Assert.Equal(2, files[file].Split(find).Length); // chỗ sửa phải có đúng một
        files[file] = files[file].Replace(find, replace);
        DataException e = Assert.Throws<DataException>(() => GameData.Load(files));
        Assert.Contains(e.Errors, x => (x.File, x.Key) == (reportedIn ?? file, key) || key == "vung_id" && x.Key == key);
    }

    private static Simulation RichVillage(int houses = 1)
    {
        Simulation sim = Simulation.NewGame(Data);
        OrderedDictionary<string, int> stock = sim.State.CongTrinhList[1].TonKho!;
        (stock["go"], stock["rom"]) = (60 * houses + 10, 40 * houses + 5);
        return sim;
    }

    /// <summary>Đứng ở ô sát lối đi rồi bước qua. Trả về số bước đã đi.</summary>
    private static int CrossTo(Simulation sim, Tile from, MoveInput move)
    {
        sim.PutPlayer(from.X, from.Y, Huong.Xuong);
        TrangThaiVung before = sim.Region;
        int steps = 0;
        for (; sim.Region == before; steps++)
        {
            Assert.True(steps < 60, "Không sang được vùng bên.");
            sim.Step(move);
        }
        return steps;
    }

    private static string Part(Simulation sim, string key) => JsonNode.Parse(GameStateJson.ToJson(sim.State))![key]!.ToJsonString();
}
