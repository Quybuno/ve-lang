using System.Text.Json;
using System.Text.Json.Nodes;
using VeLang.Data;

namespace VeLang.Tests;

public class DataTests
{
    private const string CanBang = "data/can_bang.json", Mon = "data/mon.json", ODat = "data/o_dat.json",
        TaiNguyen = "data/tai_nguyen.json", NhaTranh = "data/cong_trinh/nha_tranh.json", ChuongGa = "data/cong_trinh/chuong_ga.json",
        KhoMoc1 = "data/cong_trinh/kho_moc1.json", Ngo = "data/cay/ngo.json", Ga = "data/vat_nuoi/ga.json",
        ChuKha = "data/dan_lang/chu_kha.json", LangCu = "data/ban_do/lang_cu_m1.json", Chu = "data/chu/vi.json", Mau = "data/mau_tam.json";

    [Fact]
    public void Loads_every_file()
    {
        Dictionary<string, string> files = TestWorld.Files();
        Assert.Equal(23, files.Count);

        GameData data = GameData.Load(files);
        DisplayData display = DisplayData.Load(files, data);

        Assert.Equal(new ClockTime(6 * 60), data.CanBang.GioDay);
        Assert.Equal(new ClockTime(24 * 60), data.CanBang.GioDung);
        Assert.Equal(new Box(0.6, 0.4), data.CanBang.NguoiChoi.HopChan);
        Assert.Equal(["go", "rom", "ngo", "trung", "ca_ro", "hat_ngo"], data.Mon.Keys);
        Assert.Equal('~', data.ODat["song"].KyHieu);
        Assert.Equal(10, data.TaiNguyen["cay_go"].Ra["go"]);
        Assert.Equal(new TileSize(4, 3), data.CongTrinh["nha_tranh"].KichThuoc);
        Assert.Equal(60, data.CongTrinh["nha_tranh"].ChiPhi["go"]);
        Assert.Equal(2, data.CongTrinh["nha_tranh"].Nguoi);
        Assert.True(data.CongTrinh["nha_nguoi_choi"].ChoNgu);
        Assert.Equal(500, data.CongTrinh["kho_moc1"].Kho?.SucChua);
        Assert.Equal(6, data.CongTrinh["chuong_ga"].Nuoi?["ga"]);
        Assert.Equal(2, data.Cay["ngo"].SoDemChin);
        Assert.Equal(1, data.VatNuoi["ga"].An["ngo"]);
        Assert.Equal(new MucLich(new ClockTime(20 * 60), "o_nha"), data.DanLang["chu_kha"].Lich[^1]);
        BanDo map = data.BanDo["lang_cu_m1"];
        Assert.Equal(new Tile(0, 11), map.LoiVao);
        Assert.Equal(5, map.CongTrinh[1].Ton?["ngo"]);
        Assert.Equal(new Tile(18, 10), data.CongTrinh["kho_moc1"].DoorAt(map.CongTrinh[1].O));
        Assert.Equal("Nhà tranh", display.Chu["cong_trinh.nha_tranh"]);
        Assert.Equal("#885733", display.BuildingColor("nha_tranh", "khung"));
        Assert.Equal("#A7472B", display.BuildingColor("nha_nguoi_choi", "xong"));
    }

    /// <summary>
    /// Giữ ý đồ của các con số trong Mốc 1: phải làm ruộng mới đủ rơm dựng nhà, và trồng nhiều cũng không làm kho
    /// hết chỗ cho vật liệu, vì chưa có cách lấy hàng ra.
    /// </summary>
    [Fact]
    public void First_house_needs_one_harvest_and_storage_has_room_for_two()
    {
        GameData data = GameData.Load(TestWorld.Files());
        string tiles = string.Concat(data.BanDo["lang_cu_m1"].Nen);
        int Count(char symbol) => tiles.Count(c => c == symbol);
        IReadOnlyDictionary<string, int> cost = data.CongTrinh["nha_tranh"].ChiPhi, corn = data.Cay["ngo"].Ra;
        int plots = Count(data.ODat["ruong"].KyHieu);
        int wood = Count(data.TaiNguyen["cay_go"].KyHieu) * data.TaiNguyen["cay_go"].Ra["go"];
        int grass = Count(data.TaiNguyen["co_tranh"].KyHieu) * data.TaiNguyen["co_tranh"].Ra["rom"];

        Assert.True(wood >= cost["go"]);
        Assert.InRange(cost["rom"], grass + 1, grass + plots * corn["rom"]);
        Assert.True(data.CongTrinh["kho_moc1"].Kho!.SucChua >= 2 * plots * corn.Values.Sum() + cost.Values.Sum());
    }

    [Theory]
    // Id trỏ tới thứ không có.
    [InlineData(CanBang, "{\"hat_ngo\": 99}", "{\"x\": 99}", "ban_dau.x")]
    [InlineData(CanBang, "{\"hat_ngo\": 99}", "{\"go\": 9}", "ban_dau.go")]
    [InlineData(CanBang, "{\"hat_ngo\": 99}", "{\"hat_ngo\": 100}", "ban_dau.hat_ngo")]
    [InlineData(CanBang, "\"so_loai\": 12", "\"so_loai\": 0", "tui.so_loai")]
    [InlineData(Ngo, "\"hat_ngo\"", "\"x\"", "hat")]
    [InlineData(Ngo, "\"hat_ngo\"", "\"go\"", "hat")]
    [InlineData(KhoMoc1, "\"do_tuoi\"", "\"do_nhe\"", "[4].loai", Mon)]
    [InlineData(CanBang, "[\"nha_tranh\"]", "[\"x\"]", "dung_duoc[0]")]
    [InlineData(CanBang, "\"gat\"", "\"x\"", "giay_lam.gat")]
    [InlineData(CanBang, "\"gat\"", "\"x\"", "giay_lam.x")]
    [InlineData(Mon, "\"id\": \"trung\", \"loai\": \"do_tuoi\"", "\"id\": \"trung\", \"loai\": \"x\"", "[3].loai")]
    [InlineData(TaiNguyen, "\"cat_co\"", "\"x\"", "[1].viec")]
    [InlineData(TaiNguyen, "{\"rom\": 2}", "{\"x\": 2}", "[1].ra.x")]
    [InlineData(NhaTranh, "\"go\"", "\"x\"", "chi_phi.x")]
    [InlineData(ChuongGa, "\"ga\"", "\"x\"", "nuoi.x")]
    [InlineData(KhoMoc1, "\"do_tuoi\"", "\"x\"", "kho.loai[1]")]
    [InlineData(Ngo, "\"xuan\"", "\"x\"", "mua[0]")]
    [InlineData(Ngo, "\"rom\": 2", "\"x\": 2", "ra.x")]
    [InlineData(Ga, "\"chuong_ga\"", "\"x\"", "chuong")]
    [InlineData(Ga, "\"chuong_ga\"", "\"nha_tranh\"", "chuong")]
    [InlineData(Ga, "\"trung\"", "\"x\"", "ra.x")]
    [InlineData(ChuKha, "\"nha_tranh\"", "\"x\"", "ve_khi.cong_trinh")]
    [InlineData(ChuKha, "\"nha_tranh\"", "\"chuong_ga\"", "ve_khi.cong_trinh")]      // không dựng được nên không bao giờ có
    [InlineData(ChuKha, "\"o_nha\"", "\"x\"", "lich[4].lam")]
    [InlineData(LangCu, "\"chuong_ga\"", "\"x\"", "cong_trinh[2].loai")]
    [InlineData(LangCu, "{\"ngo\": 5}", "{\"x\": 5}", "cong_trinh[1].ton.x")]
    [InlineData(LangCu, "[\"ga\"]", "[\"x\"]", "cong_trinh[2].vat_nuoi[0]")]
    // Các luật còn lại ở mục 6.1.
    [InlineData(Mon, "\"rom\"", "\"go\"", "[1].id")]
    [InlineData(Mon, "\"rom\"", "\"Rơm\"", "[1].id")]
    [InlineData(ODat, "\"ky_hieu\": \"#\"", "\"ky_hieu\": \".\"", "[2].ky_hieu")]
    [InlineData(TaiNguyen, "\"T\"", "\"B\"", "[0].ky_hieu")]
    [InlineData(ODat, "\"id\": \"co\"", "\"id\": \"x\"", "[0].nen", TaiNguyen)]
    [InlineData(NhaTranh, "\"nen\", ", "", "hinh")]
    [InlineData(NhaTranh, "\"cua\": 1", "\"cua\": 4", "cua")]
    [InlineData(NhaTranh, "\"go\": 60", "\"go\": 0", "chi_phi.go")]
    [InlineData(ChuKha, "06:00", "07:00", "lich[0].tu")]
    [InlineData(ChuKha, "13:00", "11:00", "lich[2].tu")]
    [InlineData(CanBang, "[1, 20, 50, 100]", "[1, 50, 20, 100]", "bac_dong")]
    [InlineData(CanBang, "[0.6, 0.4]", "[1.0, 0.4]", "nguoi_choi.hop_chan")]
    [InlineData(LangCu, "[40, 24]", "[40, 25]", "nen")]
    [InlineData(LangCu, "\".............######.................~~~~\"", "\".............######.................~~~\"", "nen[17]")]
    [InlineData(LangCu, "T.T.T.T.T.T", "T.T.?.T.T.T", "nen[3]")]
    [InlineData(LangCu, "\"o\": [24, 8]", "\"o\": [20, 8]", "cong_trinh[2].o")]
    [InlineData(LangCu, "\"o\": [24, 8]", "\"o\": [38, 8]", "cong_trinh[2].o")]
    [InlineData(LangCu, "\"o\": [24, 8]", "\"o\": [24, 23]", "cong_trinh[2].o")]
    [InlineData(LangCu, "\"o\": [24, 8]", "\"o\": [24, 10]", "cong_trinh[2].o")]
    [InlineData(LangCu, "\"diem_nghi\": [30, 9]", "\"diem_nghi\": [30, 8]", "diem_nghi")]
    [InlineData(LangCu, "\"loi_vao\": [0, 11]", "\"loi_vao\": [0, 1]", "loi_vao")]
    [InlineData(LangCu, "{\"ngo\": 5}", "{\"ngo\": 501}", "cong_trinh[1].ton")]
    // JSON sai dạng.
    [InlineData(Ngo, "\"so_dem_chin\"", "\"so_dem\"", "so_dem")]
    [InlineData(Ngo, "\"so_dem_chin\": 2,", "", "")]
    [InlineData(Ngo, "\"so_dem_chin\": 2", "\"so_dem_chin\": \"2\"", "so_dem_chin")]
    [InlineData(Ngo, "[\"xuan\"]", "[null]", "mua[0]")]
    [InlineData(Ngo, "\"mua\"", "// chú thích\n\"mua\"", "")]
    [InlineData(CanBang, "24:00", "24:01", "gio_dung")]
    [InlineData(CanBang, "\"gio_len_den\": \"17:00\"", "\"gio_len_den\": \"05:59\"", "gio_len_den")]
    [InlineData(LangCu, "\"loi_vao\": [0, 11]", "\"loi_vao\": [0, 11, 2]", "loi_vao")]
    [InlineData(LangCu, "\"loi_vao\": [0, 11]", "\"loi_vao\": [0, 1.5]", "loi_vao")]
    // Chữ và màu.
    [InlineData(Chu, "\"cong_trinh.nha_tranh\"", "\"x\"", "cong_trinh.nha_tranh")]
    [InlineData(Chu, "\"viec.ngu\"", "\"x\"", "viec.ngu")]
    [InlineData(Chu, "\"muc_tieu.gom_hang\"", "\"x\"", "muc_tieu.gom_hang")]
    [InlineData(Mau, "\"nha_tranh.khung\"", "\"x\"", "nha_tranh.khung")]
    [InlineData(Mau, "\"mon.go\"", "\"x\"", "mon.go")]
    [InlineData(Mau, "\"#9CBC50\"", "\"xanh\"", "co")]
    public void Bad_data_is_reported_with_file_and_key(string file, string find, string replace, string key, string? reportedIn = null)
    {
        Dictionary<string, string> files = TestWorld.Files();
        Assert.Equal(2, files[file].Split(find).Length); // chỗ sửa phải có đúng một
        files[file] = files[file].Replace(find, replace);

        DataException e = Assert.Throws<DataException>(() => LoadAll(files));

        Assert.Contains(e.Errors, x => x.File == (reportedIn ?? file) && x.Key == key);
        Assert.Contains(reportedIn ?? file, e.Message);
    }

    /// <summary>Sửa sai lần lượt từng chuỗi là id trong mọi tệp luật; không chỗ nào được lọt.</summary>
    [Fact]
    public void Breaking_any_single_id_is_caught()
    {
        // Những chuỗi không trỏ tới đâu nên không có gì để kiểm.
        string[] free = ["nhom", "lang_id", "vung_id", "nen", "gio_day", "gio_dung", "gio_len_den", "tu", "ky_hieu", "ten"];
        List<string> missed = [];
        int tried = 0;
        foreach ((string file, string text) in TestWorld.Files())
        {
            if (file is Chu or Mau) continue;
            int count = Strings(JsonNode.Parse(text)!).Count;
            for (int i = 0; i < count; i++)
            {
                JsonNode root = JsonNode.Parse(text)!;
                JsonValue target = Strings(root)[i];
                string path = target.GetPath();
                if (free.Any(k => path.EndsWith("." + k) || path.Contains($".{k}["))) continue;
                // Id bản đồ và id cây chưa có nơi nào dùng; hình của công trình có màu chung theo id thì không cần màu riêng.
                if (path == "$.id" && file is LangCu or Ngo || path.StartsWith("$.hinh") && file != NhaTranh) continue;

                tried++;
                target.ReplaceWith(target.GetValue<string>() + "_sai");
                Dictionary<string, string> files = TestWorld.Files();
                files[file] = root.ToJsonString();
                if (Record.Exception(() => LoadAll(files)) is not DataException) missed.Add($"{file} {path}");
            }
        }
        Assert.Empty(missed);
        Assert.True(tried > 40, $"Chỉ thử {tried} chỗ.");
    }

    [Fact]
    public void Missing_and_unknown_files_are_reported()
    {
        Dictionary<string, string> files = TestWorld.Files();
        files.Remove(Mon);
        files["data/cong_trnh/gieng.json"] = "{}";
        DataException e = Assert.Throws<DataException>(() => GameData.Load(files));
        Assert.Equal([("data/cong_trnh/gieng.json", ""), (Mon, "")], e.Errors.Select(x => (x.File, x.Key)));
    }

    [Fact]
    public void Needs_a_map_with_a_bed_to_start_on()
    {
        const string home = "data/cong_trinh/nha_nguoi_choi.json";
        Dictionary<string, string> files = TestWorld.Files();
        files[home] = files[home].Replace("\"cho_ngu\": true", "\"cho_ngu\": false");
        DataException e = Assert.Throws<DataException>(() => GameData.Load(files));
        Assert.Equal("data/ban_do/", Assert.Single(e.Errors).File);
    }

    [Fact]
    public void Order_does_not_depend_on_file_enumeration()
    {
        Dictionary<string, string> files = TestWorld.Files();
        var reversed = files.Reverse().ToDictionary();
        Assert.Equal(GameData.Load(files).CongTrinh.Keys, GameData.Load(reversed).CongTrinh.Keys);
    }

    [Theory]
    [InlineData("05:00", "#000000", "#000000", 0)]
    [InlineData("12:00", "#000000", "#FFFFFF", 0.5)]
    [InlineData("18:00", "#FFFFFF", "#FFFFFF", 0)]
    [InlineData("23:00", "#FFFFFF", "#FFFFFF", 0)]
    public void Sky_color_moves_between_the_hours_around_it(string time, string from, string to, double part)
    {
        AnhSang light = new([new(new ClockTime(6 * 60), "#000000"), new(new ClockTime(18 * 60), "#FFFFFF")], "#FFFFFF", new(1, 1, 1, 1));
        Assert.Equal((from, to, part), light.At(JsonSerializer.Deserialize<ClockTime>($"\"{time}\"").Minutes));
    }

    /// <summary>Trưa sáng hẳn; 21:30 tối thật nhưng chưa tới mức không thấy đường làm việc.</summary>
    [Fact]
    public void Night_is_dark_but_still_playable()
    {
        Dictionary<string, string> files = RealData.Files();
        AnhSang light = DisplayData.Load(files, GameData.Load(files)).AnhSang!;
        Assert.Equal(1, Brightness(12 * 60));
        Assert.InRange(Brightness(21 * 60 + 30), 0.3, 0.55);

        double Brightness(int minutes)
        {
            (string from, string to, double part) = light.At(minutes);
            return Of(from) * (1 - part) + Of(to) * part;
        }
        static double Of(string color) => Convert.FromHexString(color[1..]).Average(b => b / 255.0);
    }

    [Theory]
    [InlineData("\"tu\": \"07:00\"", "\"tu\": \"05:00\"", "mau_theo_gio[1].tu")]
    [InlineData("\"den\": \"#", "\"den\": \"", "den")]
    [InlineData("\"nha\": 3.5", "\"nha\": 0", "quang")]
    public void Bad_light_data_is_reported(string right, string wrong, string key)
    {
        Dictionary<string, string> files = RealData.Files();
        string text = files["data/anh_sang.json"];
        Assert.Contains(right, text);
        files["data/anh_sang.json"] = text.Replace(right, wrong);
        Assert.Contains(Assert.Throws<DataException>(() => LoadAll(files)).Errors, e => e.File == "data/anh_sang.json" && e.Key == key);
    }

    [Fact]
    public void Values_round_trip_through_json()
    {
        Assert.Equal("[3,-4]", JsonSerializer.Serialize(new Tile(3, -4)));
        Assert.Equal(new Tile(3, -4), JsonSerializer.Deserialize<Tile>("[3,-4]"));
        Assert.Equal("\"06:05\"", JsonSerializer.Serialize(new ClockTime(365)));
    }

    private static void LoadAll(Dictionary<string, string> files) => DisplayData.Load(files, GameData.Load(files));

    private static List<JsonValue> Strings(JsonNode node) => node switch
    {
        JsonObject o => [.. o.SelectMany(p => Strings(p.Value!))],
        JsonArray a => [.. a.SelectMany(n => Strings(n!))],
        JsonValue v when v.GetValueKind() == JsonValueKind.String => [v],
        _ => [],
    };
}
