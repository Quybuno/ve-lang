using System.Text.Json;
using System.Text.Json.Nodes;
using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>Bản lưu trên đĩa: mất điện giữa lúc ghi, tệp hỏng, bản lưu của bản game mới hơn, bản lưu không khớp dữ liệu.</summary>
public sealed class SaveFileTests : IDisposable
{
    private static readonly GameData Data = GameData.Load(TestWorld.Files());

    /// <summary>Bản lưu mẫu của Mốc 1, phiên bản 1.</summary>
    internal static readonly string Sample = ReadSample();

    private readonly string _folder = Directory.CreateTempSubdirectory("velang").FullName;
    private string Main => Path.Combine(_folder, "luu", "o_1.json");
    private string Previous => Main + ".bak";

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    [Fact]
    public void Each_save_keeps_the_one_before()
    {
        Assert.Null(SaveFile.Load(Main));
        foreach (int day in (int[])[1, 2, 3]) SaveFile.Save(Main, OnDay(day));
        Assert.Equal((3, 2), (Day(Main), Day(Previous)));
        Assert.Equal(3, SaveFile.Load(Main)!.Ngay);
        Assert.Equal(["o_1.json", "o_1.json.bak"], Files());

        SaveFile.Delete(Main);
        Assert.Empty(Files());
        Assert.Null(SaveFile.Load(Main));
    }

    [Theory]
    [InlineData("half_temporary", 2)]    // đang ghi dở .tmp
    [InlineData("before_last_move", 1)]  // bản cũ đã thành .bak, .tmp chưa kịp đổi tên
    [InlineData("half_main", 1)]         // tệp chính chỉ ghi được một nửa
    [InlineData("empty_main", 1)]
    [InlineData("zeros", 1)]             // mất điện, ổ đĩa để lại toàn số không
    public void Power_cut_leaves_a_playable_save(string accident, int day)
    {
        foreach (int d in (int[])[1, 2]) SaveFile.Save(Main, OnDay(d));
        string whole = File.ReadAllText(Main);
        switch (accident)
        {
            case "half_temporary": File.WriteAllText(Main + ".tmp", whole[..(whole.Length / 2)]); break;
            case "before_last_move": File.Move(Main, Main + ".tmp"); break;
            case "half_main": File.WriteAllText(Main, whole[..(whole.Length / 2)]); break;
            case "empty_main": File.WriteAllText(Main, ""); break;
            case "zeros": File.WriteAllBytes(Main, new byte[whole.Length]); break;
        }
        Assert.Equal(day, SaveFile.Load(Main, s => StateCheck.Run(Data, s))!.Ngay);

        // Lưu tiếp rồi lại hỏng lần nữa vẫn không mất bản tốt.
        SaveFile.Save(Main, OnDay(7));
        Assert.Equal(day == 2 ? 2 : 1, Day(Previous));
        Assert.Equal(7, SaveFile.Load(Main)!.Ngay);
    }

    [Fact]
    public void Two_damaged_files_are_put_aside_not_deleted()
    {
        foreach (int d in (int[])[1, 2]) SaveFile.Save(Main, OnDay(d));
        File.WriteAllText(Main, "hỏng 1");
        File.WriteAllText(Previous, "hỏng 2");
        Assert.Throws<DamagedSaveException>(() => SaveFile.Load(Main));
        Assert.Equal(["o_1.json.bak.hong", "o_1.json.hong"], Files());
        Assert.Equal("hỏng 1", File.ReadAllText(Main + ".hong"));
        Assert.Null(SaveFile.Load(Main)); // lần mở sau là ván mới, không báo lại
    }

    [Fact]
    public void Newer_save_is_refused_and_left_alone()
    {
        foreach (int d in (int[])[1, 2]) SaveFile.Save(Main, OnDay(d));
        string newer = File.ReadAllText(Main).Replace("\"phien_ban\":10", "\"phien_ban\":109");
        File.WriteAllText(Main, newer);
        Assert.Throws<NewerSaveException>(() => SaveFile.Load(Main)); // không lặng lẽ quay về bản cũ
        Assert.Equal(newer, File.ReadAllText(Main));
        Assert.Equal(["o_1.json", "o_1.json.bak"], Files());
    }

    [Fact]
    public void Old_save_is_upgraded_one_version_at_a_time()
    {
        string current = GameStateJson.ToJson(OnDay(4)).Replace("\"ngay\":4", "\"hom\":3");
        string old = current.Replace("\"phien_ban\":10", "\"phien_ban\":1");
        Action<JsonObject>[] upgrades =
        [
            save => { save["ngay"] = save["hom"]!.GetValue<int>(); save.Remove("hom"); },
            save => save["ngay"] = save["ngay"]!.GetValue<int>() + 1,
        ];
        Assert.Equal(4, GameStateJson.FromJson(old, upgrades).Ngay);
        string second = old.Replace("\"hom\"", "\"ngay\"").Replace("\"phien_ban\":1", "\"phien_ban\":2");
        Assert.Equal(4, GameStateJson.FromJson(second, upgrades).Ngay);
        Assert.Throws<NewerSaveException>(() => GameStateJson.FromJson(second.Replace("\"phien_ban\":2", "\"phien_ban\":4"), upgrades));
        Assert.ThrowsAny<JsonException>(() => GameStateJson.FromJson(current)); // không còn bậc nâng nào thì cấu trúc cũ là lỗi
    }

    [Fact]
    public void Sample_save_of_the_plan_loads_and_plays_on()
    {
        GameState state = GameStateJson.FromJson(Sample);
        StateCheck.Run(Data, state);
        JsonNode old = JsonNode.Parse(Sample)!, now = JsonNode.Parse(GameStateJson.ToJson(state))!;
        foreach (string key in (string[])["ngay", "buoc_trong_ngay", "id_ke"]) Assert.Equal(old[key]!.ToJsonString(), now[key]!.ToJsonString());
        old["vat_nuoi"]![0]!["da_vuot_ve"] = false;
        foreach (JsonNode? crop in old["ruong"]!.AsArray()) crop!["da_bon"] = false;
        foreach (string key in (string[])["lang_id", "vung_id", "ban_do", "cong_trinh", "dong", "ruong", "vat_nuoi"])
            Assert.Equal(old[key]!.ToJsonString(), now["vung"]![0]![key]!.ToJsonString());
        old["dan_lang"]![0]!["ngay_ve"] = 1;   // bản cũ không ghi ngày về
        old["dan_lang"]![0]!["viec"]!["da_gom"] = 0;
        Assert.Equal(old["dan_lang"]!.ToJsonString(), now["vung"]![0]!["dan_lang"]!.ToJsonString());
        Assert.Equal(old["da_lay"]!.AsArray().Select(t => $"{{\"o\":{t!.ToJsonString()},\"ngay\":5}}"), now["vung"]![0]!["da_lay"]!.AsArray().Select(t => t!.ToJsonString()));
        // Số hàng khớp luật bảo toàn như phần giải thích ở mục 7.
        Assert.Equal((20, 32, 76, 1), (state.Total("go"), state.Total("rom"), state.Total("ngo"), state.Total("trung")));

        Simulation sim = new(Data, state);
        sim.Execute(new Sleep());
        Assert.Equal((6, 20), (sim.State.Ngay, sim.State.CongTrinh[1].Ton!["go"])); // chuyến đang gánh và đống còn lại đều về kho
        Assert.Empty(sim.State.Dong);
    }

    [Fact]
    public void Snapshot_does_not_change_with_the_game()
    {
        Simulation sim = new(Data, GameStateJson.FromJson(Sample));
        GameState copy = sim.Snapshot();
        string before = GameStateJson.ToJson(copy);
        Assert.Equal(GameStateJson.ToJson(sim.State), before);
        sim.PutPlayer(13, 13, Huong.Xuong);
        sim.PressE();
        sim.Execute(new Sleep());
        Assert.NotEqual(before, GameStateJson.ToJson(sim.State));
        Assert.Equal(before, GameStateJson.ToJson(copy));
    }

    [Theory]
    [InlineData("\"ban_do\":\"lang_cu_m1\"", "\"ban_do\":\"lang_khac\"")]
    [InlineData("\"vung_id\":\"lang_cu\"", "\"vung_id\":\"bai_song\"")]
    [InlineData("\"ngay\":5", "\"ngay\":0")]
    [InlineData("\"id_ke\":22", "\"id_ke\":21")]
    [InlineData("\"id\":20,", "\"id\":3,")]
    [InlineData("\"loai\":\"nha_tranh\"", "\"loai\":\"nha_la\"")]
    [InlineData("\"loai\":\"nha_tranh\"", "\"loai\":\"chuong_ga\"")]       // Chú Kha ở chuồng gà
    [InlineData("\"loai\":\"nha_nguoi_choi\"", "\"loai\":\"nha_tranh\"")]  // không còn chỗ ngủ
    [InlineData("\"o\":[3,6]", "\"o\":[3,22]")]
    [InlineData("\"dem_da_qua\":2", "\"dem_da_qua\":-1")]
    [InlineData(",\"ton\":{\"go\":0,\"rom\":32,\"ngo\":76,\"trung\":1}", "")]
    [InlineData("\"rom\":32", "\"rom\":-1")]
    [InlineData("\"rom\":32", "\"vang\":32")]
    [InlineData("\"mon\":\"go\",\"so\":10}],", "\"mon\":\"go\",\"so\":0}],")]
    [InlineData("\"o\":[13,14]", "\"o\":[14,14]")]
    [InlineData("[16,5]", "[16,50]")]
    [InlineData("\"chuong\":3", "\"chuong\":2")]
    [InlineData("\"loai\":\"ga\"", "\"loai\":\"bo\"")]
    [InlineData("\"nha\":20", "\"nha\":21")]
    [InlineData("\"o_toi\":[21,4]", "\"o_toi\":[22,4]")]
    [InlineData("\"kho\":2", "\"kho\":3")]
    [InlineData("\"tay\":null", "\"tay\":{\"mon\":\"go\",\"so\":0}")]
    [InlineData("\"dang_lam\":null", "\"dang_lam\":{\"viec\":\"cau_ca\",\"o\":[1,1],\"buoc_lam\":1}")]
    [InlineData("\"x\":23.5", "\"x\":37.5")]                               // giữa sông
    [InlineData("\"x\":23.5", "\"x\":-1")]
    public void Save_that_does_not_fit_the_data_is_refused(string find, string replace)
    {
        string sample = JsonNode.Parse(Sample)!.ToJsonString();
        Assert.Equal(2, sample.Split(find).Length); // chỗ sửa phải có đúng một
        GameState state = GameStateJson.FromJson(sample.Replace(find, replace));
        Assert.Throws<InvalidStateException>(() => StateCheck.Run(Data, state));
    }

    /// <summary>Bố cục bản đồ đổi mà bản lưu cũ không còn hợp thì phải từ chối, không để nhà nằm giữa đường và dân đứng kẹt.</summary>
    [Theory]
    [InlineData(6, 3, "...T")]      // cây mọc giữa căn nhà tranh đã dựng
    [InlineData(6, 3, ",,,,")]      // đường làng chạy qua căn nhà
    [InlineData(14, 13, "..")]      // chỗ đang có ngô không còn là ruộng
    [InlineData(3, 21, "~")]        // đống gỗ nằm dưới sông
    [InlineData(9, 0, "~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~")] // sông cắt đôi làng, dân không về nhà được
    public void Save_that_no_longer_fits_the_map_is_refused(int row, int column, string ground)
    {
        GameState state = GameStateJson.FromJson(Sample);
        state.First.DaLayList.RemoveAll(t => t.O.Y == row && t.O.X >= column && t.O.X < column + ground.Length);   // để lỗi không rơi vào phép kiểm da_lay
        BanDo map = Data.BanDo["lang_cu_m1"];
        string[] rows = [.. map.Nen];
        rows[row] = rows[row][..column] + ground + rows[row][(column + ground.Length)..];
        GameData changed = Data with { BanDo = new Dictionary<string, BanDo> { [map.Id] = map with { Nen = rows } } };
        Assert.Throws<InvalidStateException>(() => StateCheck.Run(changed, state));
    }

    [Fact]
    public void Save_is_refused_when_the_map_moves_the_players_house()
    {
        BanDo map = Data.BanDo["lang_cu_m1"];
        CongTrinhCoSan[] moved = [.. map.CongTrinh.Select(c => c.Loai == "nha_nguoi_choi" ? c with { O = new Tile(9, 6) } : c)];
        GameData changed = Data with { BanDo = new Dictionary<string, BanDo> { [map.Id] = map with { CongTrinh = moved } } };
        Assert.Throws<InvalidStateException>(() => StateCheck.Run(changed, GameStateJson.FromJson(Sample)));
    }

    [Fact]
    public void Shorter_day_does_not_break_an_old_save()
    {
        Dictionary<string, string> files = TestWorld.Files();
        files["data/can_bang.json"] = files["data/can_bang.json"].Replace("\"buoc_moi_phut_game\": 50", "\"buoc_moi_phut_game\": 20");
        GameData shorter = GameData.Load(files);
        GameState state = GameStateJson.FromJson(Sample.Replace("\"buoc_trong_ngay\": 1482", "\"buoc_trong_ngay\": 50000"));
        StateCheck.Run(shorter, state);
        Assert.Equal(shorter.CanBang.BuocMoiNgay, new Simulation(shorter, state).State.BuocTrongNgay);
    }

    /// <summary>Nhà tranh từng cần hai đêm, giờ chỉ một. Căn đã xong và căn đang dựng dở đều thành nhà đã xong, hộ mới vẫn về được.</summary>
    [Theory]
    [InlineData(2)]
    [InlineData(1)]
    [InlineData(0)]
    public void House_from_the_time_it_took_longer_still_works(int nights)
    {
        Dictionary<string, string> files = TestWorld.Files();
        const string house = "data/cong_trinh/nha_tranh.json";
        files[house] = files[house].Replace("\"so_dem\": 2", "\"so_dem\": 1").Replace("\"khung\", ", "");
        GameData faster = GameData.Load(files);
        GameState state = Simulation.NewGame(Data).State;
        state.CongTrinhList.Add(new TrangThaiCongTrinh(state.IdKe++, "nha_tranh", new Tile(3, 6), nights));
        state = GameStateJson.FromJson(GameStateJson.ToJson(state));
        StateCheck.Run(faster, state);

        Simulation sim = new(faster, state);
        Assert.Equal(Math.Min(nights, 1), sim.State.CongTrinh[^1].DemDaQua);
        sim.Execute(new Sleep());
        Assert.Equal("chu_kha", Assert.Single(sim.State.DanLang).Loai);
        StateCheck.Run(faster, sim.State);
    }

    /// <summary>Khối JSON ở mục 7 của kế hoạch, đọc thẳng từ tài liệu để hai bên không bao giờ lệch nhau.</summary>
    private static string ReadSample()
    {
        string plan = File.ReadAllText(Path.Combine(RealData.RepoFolder, "docs", "MILESTONE_1_PLAN.md"));
        const string open = "```json";
        int start = plan.IndexOf(open, plan.IndexOf("## 7. Bản lưu mẫu", StringComparison.Ordinal), StringComparison.Ordinal) + open.Length;
        return plan[start..plan.IndexOf("```", start, StringComparison.Ordinal)];
    }

    private static GameState OnDay(int day)
    {
        GameState state = Simulation.NewGame(Data).State;
        state.Ngay = day;
        return state;
    }

    private static int Day(string file) => GameStateJson.FromJson(File.ReadAllText(file)).Ngay;

    private string[] Files() => [.. Directory.GetFiles(Path.GetDirectoryName(Main)!).Select(f => Path.GetFileName(f)).Order(StringComparer.Ordinal)];
}
