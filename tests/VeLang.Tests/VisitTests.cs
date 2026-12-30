using System.Text.Json.Nodes;
using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>Sang thăm làng nhau bằng tệp làng, và quà gửi lại (M3-T13).</summary>
public sealed class VisitTests : IDisposable
{
    private static readonly GameData Data = GameData.Load(RealData.Files());
    private static readonly NhanVat Lan = NhanVat.DefaultOf(Data) with { Ten = "Lan", MauAo = "do" }, Nam = NhanVat.DefaultOf(Data) with { Ten = "Nam", DoiNon = true };

    private readonly string _folder = Directory.CreateTempSubdirectory("ve-lang-tham-").FullName;

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    private string PathOf(string name) => Path.Combine(_folder, name + "." + VillageFile.Extension);

    /// <summary>Làng của Lan sau vài ngày, đã có mã, có người ở và có hàng trong kho.</summary>
    private static Simulation LansVillage()
    {
        AutoPlayer player = new(Data, PlaythroughTests.Newcomer, ["nha_tranh", "san_phoi", "chuong_ga"]);
        player.Play(3);
        Simulation sim = (Simulation)player.Sim;
        Assert.Equal(Result.OK, sim.Execute(new ChangeLook(Lan)));
        Assert.Equal(Result.OK, sim.Execute(new SetVillageCode("lang1")));
        return sim;
    }

    private static Simulation NamsVillage()
    {
        Simulation sim = Simulation.NewGame(Data);
        sim.Execute(new ChangeLook(Nam));
        sim.State.VungList.SelectMany(v => v.CongTrinhList).First(c => c.TonKho != null).TonKho!["trung"] = 8;
        return sim;
    }

    [Fact]
    public void A_friend_opens_the_file_and_arrives_by_boat_in_their_own_clothes()
    {
        Simulation lan = LansVillage();
        VillageFile.SaveVillage(PathOf("lan"), lan.Snapshot());

        GameState village = Assert.IsType<OpenedVillage>(VillageFile.Open(PathOf("lan"), Data)).Village;
        Assert.Equal(GameStateJson.ToJson(lan.State), GameStateJson.ToJson(village));

        Simulation visit = Simulation.VisitTo(Data, village, Nam);
        Assert.Equal((Lan, "lang1"), (visit.Visiting!.Host, visit.Visiting.Code));
        Assert.Equal(Nam, visit.State.NhanVat);
        Assert.Equal("bai_song", visit.Region.VungId);
        Assert.Equal(RuleIds.VeLang, visit.PeekInteract()?.ActionId);
        Assert.Equal(new ClockTime(8 * 60), Data.CanBang.TimeAt(visit.State.BuocTrongNgay));
        Assert.Null(visit.State.NguoiChoi.Tay);
        Assert.Empty(visit.State.NguoiChoi.Tui);
    }

    [Fact]
    public void A_guest_can_only_walk_talk_and_leave_a_gift_wherever_they_go()
    {
        Simulation visit = Simulation.VisitTo(Data, LansVillage().Snapshot(), Nam);
        ICommand[] commands =
        [
            new Sleep(), new PutDown(), new ChangeLook(Lan), new SetVillageCode("khac"), new PackGift("gach", 1), new OpenGift(new QuaTham("q", "lang1", Nam, "go", 1)), new SelectItem("hat_ngo"),
            new TakeGoods("go"), new SetKeep("go", 1), new SellGoods("go", 1), new BuyItem("tra", 1), new BuyAnimal("ga"), new PlaceBuilding("nha_tranh", new Tile(20, 9)), new MoveBuilding(1, new Tile(20, 9)),
        ];
        HashSet<string> seen = [];
        for (int region = 0; region < visit.State.Vung.Count; region++)
        {
            BanDo map = Data.BanDo[visit.Region.BanDo];
            string before = Everything(visit);
            for (int y = 0; y < map.KichThuoc.Rows; y++)
                for (int x = 0; x < map.KichThuoc.Cols; x++)
                {
                    visit.PutPlayer(x, y, Huong.Xuong);
                    if (visit.PeekInteract() is { } hint) seen.Add(hint.ActionId);
                    Assert.NotEqual(Result.OK, visit.Execute(new Interact()));
                    foreach (ICommand command in commands) Assert.Equal(Result.LANG_BAN, visit.Execute(command));
                }
            Assert.Equal(before, Everything(visit));

            // Đi tiếp sang vùng bên cạnh.
            LoiDi way = map.LoiDi[0];
            visit.PutPlayer(way.O.X, way.O.Y, Huong.Xuong);
            visit.Step(default);
            Assert.Equal(way.Vung, visit.Region.VungId);
        }
        Assert.Equal([RuleIds.GuiQua, RuleIds.NoiChuyen, RuleIds.VeLang], seen.Order());
    }

    [Fact]
    public void Everyone_in_the_village_has_a_word_for_the_guest_and_nothing_to_hand_over()
    {
        Simulation visit = Simulation.VisitTo(Data, LansVillage().Snapshot(), Nam);
        LoiDi way = Data.BanDo[visit.Region.BanDo].LoiDi[0];
        visit.PutPlayer(way.O.X, way.O.Y, Huong.Xuong);
        visit.Step(default);
        TrangThaiDanLang person = visit.Region.DanLang.First(v => !visit.IsHome(v));
        visit.PutPlayer(person.O.X, person.O.Y - 1, Huong.Xuong);

        Conversation talk = visit.TalkHere()!;
        Assert.Equal(person.Loai, talk.VillagerId);
        Assert.Empty(talk.Lines);
        Assert.Null(talk.Tool);
    }

    [Fact]
    public void A_gift_leaves_one_store_and_lands_at_the_other_door_once()
    {
        Simulation lan = LansVillage(), nam = NamsVillage();
        Visit visit = Simulation.VisitTo(Data, lan.Snapshot(), nam.State.NhanVat).Visiting!;
        int before = lan.State.Total("trung");

        Assert.Equal(Result.KHONG_CO_GI, nam.Execute(new PackGift("trung", 6)));   // quá một gói
        Assert.Equal(Result.KHONG_CO_GI, nam.Execute(new PackGift("gach", 1)));      // kho không có
        VillageFile.SaveGift(PathOf("qua"), new QuaTham("goi1", visit.Code, Nam, "trung", 5));
        Assert.Equal(Result.OK, nam.Execute(new PackGift("trung", 5)));
        Assert.Equal(3, nam.State.Total("trung"));

        QuaTham gift = Assert.IsType<OpenedGift>(VillageFile.Open(PathOf("qua"), Data)).Gift;
        Assert.Equal(Result.QUA_LANG_KHAC, nam.Execute(new OpenGift(gift)));
        Assert.Equal(Result.OK, lan.Execute(new OpenGift(gift)));
        Assert.Equal(before + 5, lan.State.Total("trung"));

        // Lưu rồi mở lại, gói quà ấy vẫn không mở được lần nữa.
        GameState saved = GameStateJson.FromJson(GameStateJson.ToJson(lan.State));
        StateCheck.Run(Data, saved);
        Assert.Equal(Result.QUA_DA_MO, new Simulation(Data, saved).Execute(new OpenGift(gift)));
    }

    [Fact]
    public void A_village_keeps_its_first_code()
    {
        Simulation lan = LansVillage();
        Assert.Equal(Result.KHONG_CO_GI, lan.Execute(new SetVillageCode("lang2")));
        Assert.Equal(Result.KHONG_CO_GI, NamsVillage().Execute(new SetVillageCode("có dấu")));
    }

    [Fact]
    public void A_village_from_before_the_wide_map_is_turned_away()
    {
        VillageFile.SaveVillage(PathOf("lan"), LansVillage().Snapshot());
        File.WriteAllText(PathOf("cu"), File.ReadAllText(PathOf("lan")).Replace("\"phien_ban\":23", "\"phien_ban\":17"));
        Assert.Throws<OldVillageException>(() => VillageFile.Open(PathOf("cu"), Data));
    }

    [Fact]
    public void A_village_with_its_neighbours_can_be_visited()
    {
        GameData wide = GameData.Load(RealData.TogetherFiles());
        Simulation home = Simulation.NewGame(wide, withCompanions: true);
        Assert.Equal(Result.OK, home.Execute(new SetVillageCode("0123456789abcdef0123456789abcdef")));
        VillageFile.SaveVillage(PathOf("dong"), home.Snapshot());
        GameState village = Assert.IsType<OpenedVillage>(VillageFile.Open(PathOf("dong"), wide)).Village;
        Simulation visit = Simulation.VisitTo(wide, village, Nam);
        for (int i = 0; i < 1200; i++) visit.Step(default);
        Assert.Equal(home.State.BanChoi!.Count, visit.State.BanChoi!.Count);
    }

    [Fact]
    public void A_file_from_a_newer_game_says_so()
    {
        VillageFile.SaveVillage(PathOf("lan"), LansVillage().Snapshot());
        string text = File.ReadAllText(PathOf("lan"));
        foreach (string newer in (string[])[text.Replace("\"tep_ve_lang\":1", "\"tep_ve_lang\":2"), text.Replace("\"phien_ban\":23", "\"phien_ban\":121")])
        {
            Assert.NotEqual(text, newer);
            File.WriteAllText(PathOf("moi"), newer);
            Assert.Throws<NewerSaveException>(() => VillageFile.Open(PathOf("moi"), Data));
        }
    }

    /// <summary>Cắt cụt, sai chữ, thiếu khóa, giá trị lạ ở bất cứ đâu: hoặc vẫn mở được, hoặc báo hỏng, không bao giờ là lỗi khác. Tệp giữ nguyên.</summary>
    [Fact]
    public void Any_damage_to_a_file_is_reported_as_damage()
    {
        VillageFile.SaveVillage(PathOf("lan"), LansVillage().Snapshot());
        VillageFile.SaveGift(PathOf("qua"), new QuaTham("goi1", "lang1", Nam, "trung", 5));
        List<string> broken = ["", "null", "[]", "{}", "không phải JSON", "{\"tep_ve_lang\":1}", "{\"tep_ve_lang\":1,\"lang\":null}", "{\"tep_ve_lang\":1,\"lang\":[]}", GameStateJson.ToJson(LansVillage().State)];
        int certain = broken.Count;
        foreach (string file in (string[])["lan", "qua"])
        {
            string text = File.ReadAllText(PathOf(file));
            for (int cut = 1; cut < 20; cut++) broken.Insert(certain++, text[..(text.Length * cut / 20)]);
            foreach (string path in Paths(JsonNode.Parse(text)!))
                foreach (string value in (string[])["null", "-1", "999999999", "\"la\"", "[null]", "{}"])
                    broken.Add(Changed(text, path, value));
        }
        string target = PathOf("hong");
        foreach ((int i, string text) in broken.Index())
        {
            File.WriteAllText(target, text);
            Exception? error = Record.Exception(() => VillageFile.Open(target, Data));
            Assert.True(error is DamagedSaveException || i >= certain && error is null or NewerSaveException, $"{text[..Math.Min(text.Length, 200)]}\n{error}");
        }
        Assert.Equal(broken[^1], File.ReadAllText(target));
        Assert.True(broken.Count > 300, $"Chỉ thử {broken.Count} kiểu.");
    }

    /// <summary>Mỗi dạng đường dẫn một lần: phần tử đầu của danh sách đại diện cho cả danh sách.</summary>
    private static IEnumerable<string> Paths(JsonNode node)
    {
        IEnumerable<JsonNode?> children = node switch { JsonObject o => o.Select(p => p.Value), JsonArray a => a.Take(1), _ => [] };
        return children.OfType<JsonNode>().SelectMany(child => Paths(child).Prepend(child.GetPath()));
    }

    private static string Changed(string text, string path, string value)
    {
        JsonNode root = JsonNode.Parse(text)!;
        Find(root).ReplaceWith(JsonNode.Parse(value));
        return root.ToJsonString();

        JsonNode Find(JsonNode node) => node.GetPath() == path ? node
            : (node switch { JsonObject o => o.Select(p => p.Value), JsonArray a => a.Take(1), _ => [] }).OfType<JsonNode>().Select(Find).FirstOrDefault(found => found != null)!;
    }

    /// <summary>Cả ván, trừ chỗ khách đang đứng.</summary>
    private static string Everything(Simulation visit)
    {
        visit.PutPlayer(0, 0, Huong.Xuong);
        return GameStateJson.ToJson(visit.State);
    }
}
