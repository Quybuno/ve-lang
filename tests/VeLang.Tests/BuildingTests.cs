using VeLang.Core;
using VeLang.Data;

namespace VeLang.Tests;

/// <summary>Đặt, dựng qua đêm và dời nhà. Nhà tranh rộng 4 × 3 ô, cửa ở cột 1, cần 60 gỗ và 40 rơm.</summary>
public class BuildingTests
{
    private const string House = "nha_tranh";
    private static readonly GameData Data = GameData.Load(TestWorld.Files());
    private static readonly Tile Free = new(3, 6);

    [Fact]
    public void House_rises_overnight_and_is_done_on_the_second_morning()
    {
        Simulation sim = WithMaterials(go: 70, rom: 41);
        Assert.Empty(sim.Missing(House));
        Assert.Equal(Result.OK, sim.Execute(new PlaceBuilding(House, Free)));

        TrangThaiCongTrinh house = sim.State.CongTrinh[^1];
        Assert.Equal((5, House, Free, 0), (house.Id, house.Loai, house.O, house.DemDaQua));
        Assert.Null(house.Ton);
        Assert.Equal((10, 1), (Stock(sim, "go"), Stock(sim, "rom")));
        Assert.Equal([new StorageChanged(2, "go", 10), new StorageChanged(2, "rom", 1), new BuildingChanged(5, "nen")], sim.DrainEvents());
        Assert.All(Data.CongTrinh[House].FootprintAt(Free), t => Assert.False(sim.Map.IsWalkable(t)));

        foreach (string stage in (string[])["khung", "xong"])
        {
            sim.Execute(new Sleep());
            Assert.Contains(new BuildingChanged(5, stage), sim.DrainEvents());
        }
        sim.Execute(new Sleep());
        Assert.DoesNotContain(sim.DrainEvents(), e => e is BuildingChanged);
        Assert.Equal((4, 2), (sim.State.Ngay, house.DemDaQua));
    }

    [Theory]
    [InlineData(-1, 6, Result.NGOAI_BAN_DO)]
    [InlineData(37, 4, Result.NGOAI_BAN_DO)]
    [InlineData(3, 22, Result.NGOAI_BAN_DO)]
    [InlineData(35, 2, Result.O_KHONG_XAY_DUOC)]      // sông
    [InlineData(3, 9, Result.O_KHONG_XAY_DUOC)]       // đường đất
    [InlineData(10, 12, Result.O_KHONG_XAY_DUOC)]     // ruộng
    [InlineData(6, 5, Result.VUONG)]                  // nhà mình
    [InlineData(12, 2, Result.VUONG)]                 // cây gỗ
    [InlineData(20, 15, Result.VUONG)]                // cỏ tranh
    [InlineData(20, 19, Result.VUONG)]                // đống hàng ở (23, 21)
    [InlineData(28, 18, Result.VUONG)]                // người chơi đứng ở (30, 19)
    [InlineData(28, 6, Result.O_KHONG_XAY_DUOC)]      // cây đa
    [InlineData(3, 6, Result.OK)]
    [InlineData(5, 7, Result.OK)]                     // sát vách nhà mình
    [InlineData(32, 21, Result.CHAN_DUONG)]           // cửa ra ngoài bản đồ
    public void Ghost_says_the_first_thing_that_is_wrong(int x, int y, Result expected)
    {
        Simulation sim = WithMaterials(go: 60, rom: 40);
        sim.State.DongList.Add(new TrangThaiDong(sim.State.IdKe++, new Tile(23, 21), "go", 1));
        sim.PutPlayer(30, 19, Huong.Xuong);
        Assert.Equal(expected, sim.Check(new PlaceBuilding(House, new Tile(x, y))));
        Assert.Equal(expected, sim.Execute(new PlaceBuilding(House, new Tile(x, y))));
        Assert.Equal(expected == Result.OK ? 4 : 3, sim.State.CongTrinh.Count);
        Assert.Equal(expected == Result.OK ? 0 : 60, Stock(sim, "go"));
    }

    [Theory]
    [InlineData(30.30, 0)] // hộp chân rộng 0.6 vừa chạm vạch ô, chưa lấn sang
    [InlineData(30.29, 1)]
    public void House_may_not_touch_the_feet_of_the_player(double x, int blocked)
    {
        Simulation sim = WithMaterials(go: 60, rom: 40);
        sim.PutPlayer(30, 19, Huong.Xuong);
        sim.State.NguoiChoi.X = x;
        Assert.Equal(blocked == 1 ? Result.VUONG : Result.OK, sim.Check(new PlaceBuilding(House, new Tile(26, 18))));
    }

    [Fact]
    public void House_on_the_resting_place_is_refused()
    {
        Dictionary<string, string> files = TestWorld.Files();
        const string map = "data/ban_do/lang_cu_m1.json";
        files[map] = files[map].Replace("\"diem_nghi\": [30, 9]", "\"diem_nghi\": [5, 15]");
        Simulation sim = WithMaterials(60, 40, GameData.Load(files));
        Assert.Equal(Result.CHAN_DUONG, sim.Check(new PlaceBuilding(House, new Tile(3, 14))));
        Assert.Equal(Result.OK, sim.Check(new PlaceBuilding(House, new Tile(6, 14))));
    }

    [Fact]
    public void Region_closed_to_building_refuses_every_house()
    {
        Dictionary<string, string> files = TestWorld.Files();
        const string map = "data/ban_do/lang_cu_m1.json";
        files[map] = files[map].Replace("\"diem_nghi\"", "\"dung_nha\": false,\n  \"diem_nghi\"");
        Assert.Equal(Result.VUNG_KHONG_DUNG_NHA, WithMaterials(60, 40, GameData.Load(files)).Check(new PlaceBuilding(House, new Tile(3, 6))));
    }

    [Fact]
    public void House_that_closes_the_last_way_is_refused()
    {
        // Một hàng tre chắn ngang bản đồ ở hàng 10, chỉ chừa một cửa rộng bốn ô ở cột 6 tới 9, vừa bằng căn nhà.
        Dictionary<string, string> files = TestWorld.Files();
        const string map = "data/ban_do/lang_cu_m1.json";
        files[map] = files[map].ReplaceLineEndings("\n")
            .Replace("\"....................................~~~~\",\n    \",,,,,,", "\"BBBBBB....BBBBBBBBBBBBBBBBBBBBBBBBBB~~~~\",\n    \",,,,,,")
            .Replace("\"diem_nghi\": [30, 9]", "\"diem_nghi\": [2, 20]")
            .Replace("\"o\": [9, 7]", "\"o\": [5, 13]").Replace("\"o\": [17, 7]", "\"o\": [20, 18]").Replace("\"o\": [24, 8]", "\"o\": [28, 18]");
        GameData data = GameData.Load(files);
        Simulation sim = WithMaterials(60, 40, data);
        sim.PutPlayer(7, 5, Huong.Xuong); // phía trên hàng tre
        Assert.Equal(Result.CHAN_DUONG, sim.Check(new PlaceBuilding(House, new Tile(6, 8))));
        Assert.Equal(Result.OK, sim.Check(new PlaceBuilding(House, new Tile(7, 7))));
        sim.PutPlayer(7, 12, Huong.Xuong); // phía dưới thì không ai bị nhốt
        Assert.Equal(Result.OK, sim.Check(new PlaceBuilding(House, new Tile(6, 8))));
    }

    [Theory]
    [InlineData(60, 39, "rom", 1)]
    [InlineData(0, 40, "go", 60)]
    public void Missing_materials_are_named(int go, int rom, string item, int amount)
    {
        Simulation sim = WithMaterials(go, rom);
        Assert.Equal(new Dictionary<string, int> { [item] = amount }, sim.Missing(House));
        Assert.Equal(Result.THIEU_VAT_LIEU, sim.Execute(new PlaceBuilding(House, Free)));
        Assert.Equal((go, rom, 3), (Stock(sim, "go"), Stock(sim, "rom"), sim.State.CongTrinh.Count));
        Assert.Equal(["go", "rom"], Simulation.NewGame(Data).Missing(House).Keys); // theo thứ tự của mon.json
    }

    [Fact]
    public void Moving_is_free_and_keeps_the_progress()
    {
        Simulation sim = WithMaterials(go: 60, rom: 40);
        sim.Execute(new PlaceBuilding(House, Free));
        sim.Execute(new Sleep());
        sim.DrainEvents();

        Tile near = new(4, 6); // chồng lên chính chỗ cũ của nó
        Assert.Equal(Result.OK, sim.Execute(new MoveBuilding(5, near)));
        Assert.Equal((near, 1), (sim.State.CongTrinh[3].O, sim.State.CongTrinh[3].DemDaQua));
        Assert.Equal([new BuildingChanged(5, "khung")], sim.DrainEvents());
        Assert.True(sim.Map.IsWalkable(Free));
        Assert.False(sim.Map.IsWalkable(new Tile(7, 6)));

        Assert.Equal(Result.VUONG, sim.Execute(new MoveBuilding(5, new Tile(8, 6))));
        Assert.Equal(near, sim.State.CongTrinh[3].O);
        sim.Execute(new Sleep());
        Assert.Contains(new BuildingChanged(5, "xong"), sim.DrainEvents());
    }

    [Fact]
    public void Only_listed_buildings_can_be_placed_or_moved()
    {
        Simulation sim = WithMaterials(go: 500, rom: 0);
        Assert.Throws<ArgumentException>(() => sim.Execute(new PlaceBuilding("chuong_ga", Free)));
        Assert.Throws<ArgumentException>(() => sim.Execute(new MoveBuilding(2, Free)));
        Assert.Throws<ArgumentException>(() => sim.Execute(new MoveBuilding(99, Free)));
    }

    [Fact]
    public void New_building_needs_only_data()
    {
        Dictionary<string, string> files = TestWorld.Files();
        files["data/cong_trinh/kho_nho.json"] =
            """
            {"id": "kho_nho", "nhom": "kho_bai", "kich_thuoc": [2, 1], "cua": 0, "chi_phi": {"go": 10}, "so_dem": 1, "cap_lang": 1,
             "kho": {"loai": ["do_kho", "do_tuoi", "vat_lieu"], "suc_chua": 20, "tam": 5}, "hinh": ["nen", "xong"]}
            """;
        files["data/can_bang.json"] = files["data/can_bang.json"].Replace("[\"nha_tranh\"]", "[\"nha_tranh\", \"kho_nho\"]");
        files["data/chu/vi.json"] = files["data/chu/vi.json"].Insert(1, "\"cong_trinh.kho_nho\": \"Kho nhỏ\", \"mo_ta.kho_nho\": \"Cất hàng\",");
        files["data/mau_tam.json"] = files["data/mau_tam.json"].Insert(1, "\"kho_nho\": \"#5D3922\",");
        GameData data = GameData.Load(files);
        Assert.Equal("Kho nhỏ", DisplayData.Load(files, data).Chu["cong_trinh.kho_nho"]);

        Simulation sim = WithMaterials(10, 0, data);
        Assert.Equal(Result.OK, sim.Execute(new PlaceBuilding("kho_nho", Free)));
        sim.PutPlayer(3, 7, Huong.Len); // cửa của kho mới
        sim.State.NguoiChoi.Tay = new SoHang("ngo", 4);
        Assert.Empty(sim.State.CongTrinh[3].Ton!);
        Assert.Null(sim.PeekInteract()); // đang dựng thì chưa cất được

        sim.Execute(new Sleep());
        sim.PutPlayer(3, 7, Huong.Len);
        Assert.Equal("cat_kho", sim.PressE());
        Assert.Equal(4, sim.State.CongTrinh[3].Ton!["ngo"]);
        Assert.Equal(["xong"], sim.DrainEvents().OfType<BuildingChanged>().Where(e => e.BuildingId == 5).Select(e => e.Stage).Except(["nen"]));
    }

    [Fact]
    public void Gate_stands_on_the_road_and_lets_people_through_the_middle()
    {
        GameData data = GameData.Load(AddGate(TestWorld.Files()));
        Simulation sim = WithMaterials(10, 0, data);
        Tile left = new(4, 11), middle = new(5, 11), right = new(6, 11);        // hàng 11 là đường đất
        Assert.Equal(Result.O_KHONG_XAY_DUOC, sim.Check(new PlaceBuilding(House, left)));
        Assert.Equal(Result.O_KHONG_XAY_DUOC, sim.Check(new PlaceBuilding("cong", new Tile(13, 14))));   // ruộng
        Assert.Equal(Result.O_KHONG_XAY_DUOC, sim.Check(new PlaceBuilding("cong", new Tile(36, 11))));   // sông
        Assert.Equal(Result.CHAN_DUONG, sim.Check(new PlaceBuilding("cong", new Tile(18, 10))));         // trụ chắn cửa kho
        Assert.Equal(Result.CHAN_DUONG, sim.Check(new PlaceBuilding("cong", new Tile(0, 11))));          // trụ chắn lối vào làng
        Assert.Equal(Result.OK, sim.Check(new PlaceBuilding("cong", new Tile(17, 10))));                 // lòng cổng ngay cửa kho

        Assert.Equal(Result.OK, sim.Execute(new PlaceBuilding("cong", left)));
        Assert.Equal((false, true, false), (sim.Map.IsWalkable(left), sim.Map.IsWalkable(middle), sim.Map.IsWalkable(right)));
        Assert.Equal(Result.VUONG, sim.Check(new PlaceBuilding("cong", new Tile(5, 11))));
        sim.PutPlayer(middle.X, middle.Y - 1, Huong.Xuong);
        for (int i = 0; i < 40; i++) sim.Step(new MoveInput(0, 1));
        Assert.True(sim.State.NguoiChoi.Y > middle.Y + 1);
        StateCheck.Run(data, sim.State);

        sim.PutPlayer(20, 19, Huong.Xuong);
        Assert.Equal(Result.OK, sim.Execute(new MoveBuilding(sim.State.CongTrinh[^1].Id, new Tile(4, 12))));
        Assert.True(sim.Map.IsWalkable(left));
        Assert.False(sim.Map.IsWalkable(new Tile(4, 12)));
    }

    [Theory]
    [InlineData("\"cot_di_qua\": 1", "\"cot_di_qua\": 3", "cot_di_qua")]
    [InlineData("\"cot_di_qua\": 1", "\"cot_di_qua\": 1, \"di_qua\": true", "cot_di_qua")]
    [InlineData("\"cot_di_qua\": 1", "\"cot_di_qua\": 1, \"cua\": 1", "cot_di_qua")]
    [InlineData("\"cot_di_qua\": 1", "\"cot_di_qua\": 1, \"nguoi\": 2", "cua")]
    [InlineData("\"cot_di_qua\": 1, ", "", "cua")]
    public void Bad_gate_is_reported(string find, string replace, string key)
    {
        Dictionary<string, string> files = AddGate(TestWorld.Files());
        files[Gate] = files[Gate].Replace(find, replace);
        DataException e = Assert.Throws<DataException>(() => GameData.Load(files));
        Assert.Contains((Gate, key), e.Errors.Select(x => (x.File, x.Key)));
    }

    private const string Gate = "data/cong_trinh/cong.json";

    private static Dictionary<string, string> AddGate(Dictionary<string, string> files)
    {
        files[Gate] =
            """
            {"id": "cong", "nhom": "doi_song", "kich_thuoc": [3, 1], "cot_di_qua": 1, "tren_duong": true, "chi_phi": {"go": 10}, "so_dem": 1, "cap_lang": 1, "hinh": ["nen", "xong"]}
            """;
        files["data/can_bang.json"] = files["data/can_bang.json"].Replace("[\"nha_tranh\"]", "[\"nha_tranh\", \"cong\"]");
        return files;
    }

    private static Simulation WithMaterials(int go, int rom, GameData? data = null)
    {
        Simulation sim = Simulation.NewGame(data ?? Data);
        OrderedDictionary<string, int> stock = sim.State.CongTrinh[1].TonKho!;
        (stock["go"], stock["rom"]) = (go, rom);
        return sim;
    }

    private static int Stock(Simulation sim, string item) => sim.State.CongTrinh[1].Ton![item];
}
