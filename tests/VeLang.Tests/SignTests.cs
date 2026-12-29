using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>Khoảng trống thông tin, trên dữ liệu thật: dấu lạ thấy trước khi có người kể, giấy nhắn ở nhà trống, chữ không nói lộ ai sắp về.</summary>
public class SignTests
{
    private const string Lamp = "ngon_den", Kite = "dieu_sao", Cock = "ga_gay_nham", Bell = "con_muc", Boat = "con_do";
    private static readonly GameData Data = GameData.Load(RealData.Files());

    [Fact]
    public void The_lamp_burns_from_the_first_night_and_only_at_night()
    {
        Simulation sim = LevelThreeTests.Stocked();
        Assert.False(SignOf(sim, Lamp)!.Active);
        At(sim, 19, 0);
        Assert.True(SignOf(sim, Lamp) is { Active: true, Lit: true, Explained: false });
    }

    [Fact]
    public void Signs_come_before_anyone_can_tell_their_story()
    {
        Simulation sim = LevelThreeTests.Stocked();
        while (sim.State.Ngay < 3 || sim.IsRaining) sim.Execute(new Sleep());
        At(sim, 20, 0);
        Assert.DoesNotContain(sim.Region.DanLang, v => v.Loai == Data.MachChuyen[Kite].Khi!.CoNguoi);
        Assert.True(SignOf(sim, Kite)!.Active);
        Assert.Null(SignOf(sim, Bell));   // chưa ai làm ruộng thì chưa có tiếng lục lạc
        Assert.Null(SignOf(sim, Cock));
    }

    [Fact]
    public void Rain_hushes_the_kite_but_not_the_lamp()
    {
        Simulation sim = LevelThreeTests.Stocked();
        while (sim.State.Ngay < 3 || !sim.IsRaining) sim.Execute(new Sleep());
        At(sim, 20, 0);
        Assert.False(SignOf(sim, Kite)!.Active);
        Assert.True(SignOf(sim, Lamp)!.Active);
    }

    [Fact]
    public void Hearing_the_story_ends_its_sign_but_the_lamp_stays_lit()
    {
        Simulation sim = LevelThreeTests.Stocked();
        foreach (string thread in (string[])[Kite, Lamp])
            sim.State.ChuyenDaNgheList.Add(new DaNgheChuyen(sim.Region.LangId, thread, Data.MachChuyen[thread].Ky.Count, 1));
        while (sim.State.Ngay < 3) sim.Execute(new Sleep());
        At(sim, 20, 0);
        Assert.Null(SignOf(sim, Kite));
        Assert.True(SignOf(sim, Lamp) is { Lit: true, Explained: true });
    }

    [Fact]
    public void A_sign_at_a_building_follows_that_building()
    {
        Simulation sim = LevelThreeTests.Stocked();
        TrangThaiCongTrinh coop = Put(sim, "chuong_ga"), home = Put(sim, "nha_tranh");
        LevelThreeTests.Move(sim, "co_may", home);
        At(sim, 22, 0);
        Assert.Equal(Data.CongTrinh[coop.Loai].AccessAt(coop.O), SignOf(sim, Cock)!.Tile);
    }

    [Fact]
    public void Building_on_the_spot_hides_the_sign()
    {
        Simulation sim = LevelThreeTests.Stocked();
        Tile spot = SignOf(sim, Lamp)!.Tile;
        LevelThreeTests.Put(sim, "chum_nuoc", spot);
        sim.Wait(Data.CanBang.BuocMoiPhutGame);
        Assert.Null(SignOf(sim, Lamp));
    }

    [Fact]
    public void Looking_at_signs_and_letters_changes_nothing()
    {
        Simulation looked = LevelThreeTests.Stocked(), left = LevelThreeTests.Stocked();
        foreach (Simulation sim in (Simulation[])[looked, left]) Put(sim, "nha_tranh");
        for (int i = 0; i < 3000; i++)
        {
            looked.Step(default);
            left.Step(default);
            _ = (looked.Signs, looked.LetterAt(looked.Region.CongTrinh[^1].Id));
        }
        Assert.Equal(GameStateJson.ToJson(left.State), GameStateJson.ToJson(looked.State));
    }

    [Fact]
    public void Each_empty_house_has_its_own_letter_naming_what_is_still_missing()
    {
        Simulation sim = LevelThreeTests.Stocked();
        TrangThaiCongTrinh first = Put(sim, "nha_tranh"), second = Put(sim, "nha_tranh");
        // Nhà tranh đã có nên chú Kha về ngay sáng mai; người kế tiếp còn chờ chuồng gà.
        Assert.Equal(new HouseLetter("chu_kha", null), sim.LetterAt(first.Id));
        Assert.Equal(new HouseLetter("co_may", "chuong_ga"), sim.LetterAt(second.Id));

        sim.Execute(new Sleep());
        TrangThaiCongTrinh taken = sim.Region.CongTrinh.Single(c => c.Id == sim.Region.DanLang.Single(v => v.Loai == "chu_kha").Nha);
        Assert.Null(sim.LetterAt(taken.Id));
        Assert.Equal("co_may", sim.LetterAt(taken.Id == first.Id ? second.Id : first.Id)!.VillagerId);
    }

    [Fact]
    public void An_unfinished_or_ordinary_building_has_no_letter()
    {
        Simulation sim = LevelThreeTests.Stocked();
        TrangThaiCongTrinh home = Put(sim, "nha_tranh"), coop = Put(sim, "chuong_ga");
        home.DemDaQua = 0;
        Assert.Null(sim.LetterAt(home.Id));
        Assert.Null(sim.LetterAt(coop.Id));
    }

    /// <summary>Biết là sẽ có người về, còn ai về thì để người chơi gặp mới biết.</summary>
    [Fact]
    public void Hints_never_name_the_person_who_will_come()
    {
        DisplayData display = DisplayData.Load(RealData.Files(), Data);
        string[] names = [.. Data.DanLang.Values.Where(d => d.VeKhi != null).Select(d => display.Chu[$"dan_lang.{d.Id}"])];
        foreach ((string key, string text) in display.Chu.Where(t => t.Key.StartsWith("mo_ta.") || t.Key.StartsWith("goi.") || t.Key.StartsWith("nhan.") || t.Key.StartsWith("dau.")))
            Assert.True(names.All(name => !text.Contains(name, StringComparison.OrdinalIgnoreCase)), $"{key}: {text}");
    }

    [Theory]
    [InlineData("mach_chuyen.json", "\"het_ky\": 4", "\"het_ky\": 5", "dau.het_ky")]
    [InlineData("mach_chuyen.json", "\"cong_trinh\": \"chuong_ga\"", "\"cong_trinh\": \"chuong_vit\"", "dau.cong_trinh")]
    [InlineData("ban_do/bai_song.json", "\"mach\": \"con_do\"", "\"mach\": \"phan_com\"", "dau[0].mach")]
    [InlineData("ban_do/lang_cu.json", "\"o\": [5, 7]", "\"o\": [5, 5]", "dau[0].o")]
    public void Bad_signs_are_reported_with_file_and_key(string file, string good, string bad, string key)
    {
        Dictionary<string, string> files = RealData.Files();
        Assert.Contains(good, files[$"data/{file}"]);
        files[$"data/{file}"] = files[$"data/{file}"].Replace(good, bad);
        DataException error = Assert.Throws<DataException>(() => GameData.Load(files));
        Assert.Contains(error.Errors, e => e.File == $"data/{file}" && e.Key.Contains(key));
    }

    private static Sign? SignOf(Simulation sim, string thread) => sim.Signs.SingleOrDefault(s => s.ThreadId == thread);

    private static void At(Simulation sim, int hour, int minute) =>
        sim.State.BuocTrongNgay = LevelThreeTests.StepAt(hour) + minute * Data.CanBang.BuocMoiPhutGame;

    private static TrangThaiCongTrinh Put(Simulation sim, string id) => LevelThreeTests.Put(sim, id,
        new TileSize(sim.Map.Cols, sim.Map.Rows).TilesFrom(new Tile(0, 0)).Where(t => LevelThreeTests.FitsFree(sim, id, t)).MinBy(t => ChoreSystem.Distance(t, new Tile(20, 25))));
}
