using System.Text.Json;
using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>Đổi trạng thái sang JSON và ngược lại. Ghi ra tệp: xem <see cref="SaveFileTests"/>.</summary>
public class SaveTests
{
    private const string NewGameSave =
        """
        {"phien_ban":23,"ngay":1,"buoc_trong_ngay":0,"id_ke":5,"xu":0,"do_cu_da_trao":[],"cong_cu":[],"giu_lai":[],"than_thiet":[],
        "nhan_vat":{"ten":"Mai","guong_mat":"mem_mai","kieu_toc":"buoc_hai_ben","mau_toc":"den","mau_ao":"cham","doi_non":false},
        "nguoi_choi":{"lang_id":"lang_chinh","vung_id":"lang_cu","x":10.5,"y":10.5,"huong":"xuong","tay":null,"dang_lam":null,"tui":[{"mon":"hat_ngo","so":99}],"dang_chon":null,"cau_ca":null,"so_lan_cau":0},
        "vung":[{"lang_id":"lang_chinh","vung_id":"lang_cu","ban_do":"lang_cu_m1",
        "cong_trinh":[
        {"id":1,"loai":"nha_nguoi_choi","o":[9,7],"dem_da_qua":0},
        {"id":2,"loai":"kho_moc1","o":[17,7],"dem_da_qua":0,"ton":{"ngo":5}},
        {"id":3,"loai":"chuong_ga","o":[24,8],"dem_da_qua":1}],
        "dong":[],"ruong":[],"da_lay":[],"nen_hoang":[],"vat_nuoi":[{"id":4,"loai":"ga","chuong":3,"da_an":false,"da_vuot_ve":false}],"dan_lang":[],"thu":[],"con_thu":[],"bay":[]}]}
        """;

    /// <summary>Cùng ván mới ấy, như bản Mốc 1 đã ghi ra.</summary>
    private const string NewGameSaveOfMilestone1 =
        """
        {"phien_ban":1,"lang_id":"lang_chinh","vung_id":"lang_cu","ban_do":"lang_cu_m1","ngay":1,"buoc_trong_ngay":0,"id_ke":5,
        "nguoi_choi":{"x":10.5,"y":10.5,"huong":"xuong","tay":null,"dang_lam":null},
        "cong_trinh":[
        {"id":1,"loai":"nha_nguoi_choi","o":[9,7],"dem_da_qua":0},
        {"id":2,"loai":"kho_moc1","o":[17,7],"dem_da_qua":0,"ton":{"ngo":5}},
        {"id":3,"loai":"chuong_ga","o":[24,8],"dem_da_qua":1}],
        "dong":[],"ruong":[],"da_lay":[],"vat_nuoi":[{"id":4,"loai":"ga","chuong":3,"da_an":false}],"dan_lang":[]}
        """;

    private static readonly GameData Data = GameData.Load(TestWorld.Files());

    /// <summary>Bản mới trồng thêm cây đúng chỗ có hàng và người chơi đang đứng: mở ván thì dời sang bên, không bỏ cả ván.</summary>
    [Fact]
    public void Opening_an_old_save_steps_aside_for_a_new_tree()
    {
        GameData data = GameData.Load(TestWorld.Files());
        BanDo map = data.BanDo["lang_cu_m1"];
        Tile tree = map.KichThuoc.TilesFrom(new Tile(0, 0)).First(t => map.Nen[t.Y][t.X] == 'T');
        string save = NewGameSave.Replace("\"x\":10.5,\"y\":10.5", $"\"x\":{tree.X}.5,\"y\":{tree.Y}.5")
            .Replace("\"dong\":[]", $$"""\"dong\":[{"id":4,"o":[{{tree.X}},{{tree.Y}}],"mon":"go","so":3}]""".Replace("\\", ""))
            .Replace("{\"id\":4,\"loai\":\"ga\"", "{\"id\":5,\"loai\":\"ga\"").Replace("\"id_ke\":5", "\"id_ke\":6");
        Assert.Throws<InvalidStateException>(() => StateCheck.Run(data, GameStateJson.FromJson(save)));

        GameState opened = GameStateJson.FromJson(save);
        StateCheck.Run(data, opened, fitToMap: true);
        StateCheck.Run(data, opened);
        Assert.Equal(3, opened.Vung[0].Dong[0].So);
        Assert.InRange(Math.Abs(opened.Vung[0].Dong[0].O.X - tree.X) + Math.Abs(opened.Vung[0].Dong[0].O.Y - tree.Y), 1, 2);
    }

    [Fact]
    public void New_game_is_written_with_the_keys_of_the_plan() =>
        Assert.Equal(NewGameSave.ReplaceLineEndings(""), GameStateJson.ToJson(Simulation.NewGame(Data).State));

    [Fact]
    public void Loaded_game_continues_exactly_like_the_one_never_saved()
    {
        Simulation played = Simulation.NewGame(Data);
        played.PutPlayer(13, 4, Huong.Len);
        played.PressE();                                   // chặt cây (13, 3)
        played.PressE();                                   // nhặt gỗ
        played.PutPlayer(18, 10, Huong.Xuong);
        played.PressE();                                   // cất gỗ
        played.PutPlayer(21, 15, Huong.Len);
        for (int i = 0; i < 2; i++) played.PressE();       // cắt cỏ (21, 14), nhặt rơm
        played.PutPlayer(23, 15, Huong.Len);
        played.PressE();                                   // cắt cỏ (23, 14), để rơm lại trên đất
        for (int i = 0; i < 7; i++) played.Step(new MoveInput(1, 1));
        played.PutPlayer(13, 13, Huong.Xuong);
        for (int i = 0; i < 2; i++) played.PressE();       // gieo, tưới (13, 14)
        played.PutPlayer(25, 11, Huong.Len);
        played.PressE();                                   // cho gà ăn
        played.PutPlayer(15, 4, Huong.Len);
        played.Execute(new Interact());                    // đang chặt dở cây (15, 3)
        played.Wait(42);
        played.DrainEvents();

        string json = GameStateJson.ToJson(played.State);
        Assert.Contains("\"tay\":{\"mon\":\"rom\",\"so\":2},\"dang_lam\":{\"viec\":\"chat_cay\",\"o\":[15,3],\"buoc_lam\":42}", json);
        Assert.Contains("\"ton\":{\"ngo\":4,\"go\":10}", json);
        Assert.Contains("\"ruong\":[{\"o\":[13,14],\"cay\":\"ngo\",\"lon\":0,\"da_tuoi\":true,\"da_bon\":false}]", json);
        Assert.Contains("\"da_an\":true", json);
        Assert.Contains("\"dong\":[{\"id\":", json);

        Simulation loaded = new(Data, GameStateJson.FromJson(json));
        Assert.Equal(json, GameStateJson.ToJson(loaded.State));
        foreach (Simulation sim in (Simulation[])[played, loaded])
        {
            sim.Wait(60);
            for (int i = 0; i < 50; i++) sim.Step(new MoveInput(-1, 1));
            sim.Execute(new Sleep());
        }
        Assert.Equal(GameStateJson.ToJson(played.State), GameStateJson.ToJson(loaded.State));
        Assert.Equal(played.DrainEvents(), loaded.DrainEvents());
        Assert.Equal(3, loaded.State.DaLay.Count - 1); // cây dở tay đã chặt xong sau khi nạp
    }

    [Fact]
    public void Save_of_milestone_1_becomes_a_save_with_regions() =>
        // Mốc 1 gieo không tốn hạt nên bản lưu cũ chưa có túi.
        Assert.Equal(NewGameSave.ReplaceLineEndings("").Replace("{\"mon\":\"hat_ngo\",\"so\":99}", ""), GameStateJson.ToJson(GameStateJson.FromJson(NewGameSaveOfMilestone1)));

    /// <summary>Bản lưu của Mốc 2: chưa có công cụ, câu cá và ngày dân về.</summary>
    [Fact]
    public void Save_of_milestone_2_keeps_everything_and_can_go_on()
    {
        Simulation sim = Simulation.NewGame(Data, withCompanions: true);
        sim.State.DanLangList.Add(new TrangThaiDanLang("chu_kha", 1, new Tile(10, 10), new Tile(10, 10), 0, moiVe: false, viec: null, ngayVe: 1));
        string now = GameStateJson.ToJson(sim.State);
        string old = now.Replace("\"phien_ban\":23", "\"phien_ban\":2").Replace(",\"giu_lai\":[],\"than_thiet\":[]", "").Replace(",\"da_vuot_ve\":false", "").Replace(",\"cong_cu\":[]", "").Replace(",\"cau_ca\":null,\"so_lan_cau\":0", "").Replace(",\"ngay_ve\":1", "");
        Assert.DoesNotContain("cau_ca", old);
        Assert.DoesNotContain("ngay_ve", old);
        GameState upgraded = GameStateJson.FromJson(old);
        Assert.Equal(now, GameStateJson.ToJson(upgraded));
        upgraded.DanLangList.Clear();   // chú Kha ở đây không có nhà thật, chỉ để thử khóa ngay_ve
        StateCheck.Run(Data, upgraded);
    }

    [Theory]
    [InlineData("\"ban_do\":\"lang_cu_m1\",")]
    [InlineData("\"dong\":[],")]
    [InlineData("\"da_lay\":[],")]
    [InlineData("\"ngay\":1,")]
    [InlineData("\"nguoi_choi\":{\"x\":10.5,\"y\":10.5,\"huong\":\"xuong\",\"tay\":null,\"dang_lam\":null},")]
    public void Damaged_save_of_milestone_1_is_refused(string missing)
    {
        string save = NewGameSaveOfMilestone1.ReplaceLineEndings("");
        Assert.Equal(2, save.Split(missing).Length);
        Assert.ThrowsAny<JsonException>(() => GameStateJson.FromJson(save.Replace(missing, "")));
    }

    [Theory]
    [InlineData("\"ngay\":1,", "")]                              // thiếu khóa
    [InlineData("\"dong\":[],", "")]
    [InlineData("\"tay\":null,", "")]
    [InlineData("\"ngay\":1,", "\"ngay\":1,\"la\":2,")]          // khóa lạ
    [InlineData("\"ngay\":1,", "\"ngay\":1,\"ngay\":2,")]        // khóa lặp
    [InlineData("\"ngay\":1,", "\"ngay\":\"1\",")]               // sai kiểu
    [InlineData("\"huong\":\"xuong\"", "\"huong\":\"cheo\"")]
    [InlineData("\"huong\":\"xuong\"", "\"huong\":2")]
    [InlineData("\"o\":[9,7]", "\"o\":[9]")]
    [InlineData("\"dong\":[]", "\"dong\":null")]
    [InlineData("\"phien_ban\":23,", "")]                         // không rõ phiên bản
    [InlineData("\"phien_ban\":23,", "\"phien_ban\":0,")]
    [InlineData("\"phien_ban\":23,", "\"phien_ban\":\"9\",")]
    [InlineData("\"phien_ban\":23,", "\"phien_ban\":1,")]         // nội dung không phải của phiên bản ấy
    [InlineData("\"bay\":[]}]}", "\"bay\":[]}]")]              // tệp bị cắt cụt
    public void Damaged_save_is_refused(string find, string replace)
    {
        Assert.Equal(2, NewGameSave.Split(find).Length); // chỗ sửa phải có đúng một
        Assert.ThrowsAny<JsonException>(() => GameStateJson.FromJson(NewGameSave.Replace(find, replace)));
    }

    [Theory]
    [InlineData("")]
    [InlineData("null")]
    [InlineData("[]")]
    [InlineData("1")]
    public void Text_that_is_not_a_save_is_refused(string text) =>
        Assert.ThrowsAny<JsonException>(() => GameStateJson.FromJson(text));
}
