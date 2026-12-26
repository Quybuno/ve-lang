using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>
/// Đầu việc M3-T7: tặng quà để thân thiết, vuốt ve và đặt tên cho gà. Bà Tơ ngồi ở (29, 8), thích trứng, mức 1 cần 3 điểm, mức 2 cần 9.
/// Chuồng gà cửa (25, 10) có sẵn một con.
/// </summary>
public class FriendshipTests
{
    private const string BaTo = "ba_to", Elder = "data/dan_lang/ba_to.json";
    private static readonly GameData Data = GameData.Load(Files());
    private static readonly Tile Seat = new(29, 8), CoopDoor = new(25, 10);

    [Fact]
    public void Every_gift_earns_points_and_liked_ones_earn_more()
    {
        foreach (string item in Data.Mon.Values.Where(m => m.Loai != RuleIds.DoNhe).Select(m => m.Id))
        {
            Simulation sim = Holding(item, 2);
            Assert.Equal(item, sim.TalkHere()!.Gift);
            Assert.Equal(Result.OK, sim.Execute(new GiveGift(item)));
            Assert.Equal(new ThanThiet(BaTo, item == "trung" ? 3 : 1, NgayTang: 1), Assert.Single(sim.State.ThanThiet));
            Assert.Equal(new SoHang(item, 1), sim.State.NguoiChoi.Tay);
            Assert.Contains(new GiftGiven(BaTo, item, item == "trung"), sim.DrainEvents());
        }
    }

    [Fact]
    public void One_gift_a_day_and_the_hand_empties()
    {
        Simulation sim = Holding("go", 1);
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new GiveGift("trung")));                // không cầm món này
        Assert.Equal(Result.OK, sim.Execute(new GiveGift("go")));
        Assert.Null(sim.State.NguoiChoi.Tay);
        sim.State.NguoiChoi.Tay = new SoHang("go", 1);
        Assert.Null(sim.TalkHere()!.Gift);
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new GiveGift("go")));
        sim.Execute(new Sleep());
        MeetElder(sim);
        Assert.Equal(Result.OK, sim.Execute(new GiveGift("go")));
        Assert.Equal(new ThanThiet(BaTo, 2, NgayTang: 2), Assert.Single(sim.State.ThanThiet));
        StateCheck.Run(Data, sim.State);
        Assert.Equal(GameStateJson.ToJson(sim.State), GameStateJson.ToJson(GameStateJson.FromJson(GameStateJson.ToJson(sim.State))));
    }

    [Fact]
    public void Each_level_opens_a_story_once()
    {
        Simulation sim = Holding("trung", 9);
        List<int> raised = [];
        for (int day = 1; day <= 4; day++)
        {
            Assert.Equal((day > 1, day > 3), (sim.TalkHere()!.Lines.Contains("muc_1"), sim.TalkHere()!.Lines.Contains("muc_2")));
            sim.Execute(new GiveGift("trung"));
            raised.AddRange(sim.DrainEvents().OfType<FriendshipRaised>().Select(e => e.Level));
            sim.Execute(new Sleep());
            MeetElder(sim);
        }
        Assert.Equal([1, 2], raised);
        Assert.Equal(2, sim.FriendshipWith(BaTo));
    }

    [Theory]
    [InlineData(8, true)]    // cửa nhà bà (33, 6), cửa chuồng (25, 10): xa nhất theo một chiều là 8
    [InlineData(7, false)]
    public void Living_near_what_they_like_opens_a_story(int range, bool near)
    {
        Dictionary<string, string> files = Files();
        files["data/can_bang.json"] = files["data/can_bang.json"].Replace("\"tam_thich_gan\": 8", $"\"tam_thich_gan\": {range}");
        Simulation sim = Simulation.NewGame(GameData.Load(files));
        MeetElder(sim);
        Assert.Equal(near, sim.TalkHere()!.Lines.Contains("gan"));
    }

    [Theory]
    [InlineData("\"thich\": [\"trung\"]", "\"thich\": [\"x\"]", "thich[0]")]
    [InlineData("\"thich_gan\": \"chuong_ga\"", "\"thich_gan\": \"x\"", "thich_gan")]
    [InlineData("\"thich_gan\": \"chuong_ga\", ", "", "loi[2].khi.gan_thu_thich")]
    [InlineData("\"than_thiet\": 2", "\"than_thiet\": 3", "loi[1].khi.than_thiet")]
    public void Bad_likes_are_reported(string from, string to, string key)
    {
        Dictionary<string, string> files = Files();
        files[Elder] = files[Elder].Replace(from, to);
        Assert.Contains(Assert.Throws<DataException>(() => GameData.Load(files)).Errors, e => (e.File, e.Key) == (Elder, key));
    }

    [Fact]
    public void Everybody_in_the_real_village_has_two_stories_for_friends_and_something_they_like()
    {
        GameData real = GameData.Load(RealData.Files());
        Assert.All(real.DanLang.Values, d =>
        {
            Assert.NotEmpty(d.Thich!);
            Assert.Equal([1, 2], d.Loi!.Select(l => l.Khi?.ThanThiet).OfType<int>().Order());
        });
    }

    [Fact]
    public void Hungry_hen_waits_in_front_and_is_petted_once_a_day_for_nothing_but_fun()
    {
        Simulation sim = Simulation.NewGame(Data);
        TrangThaiVatNuoi hen = sim.State.VatNuoi[0];
        Tile place = sim.PlaceOf(hen)!.Value;
        Assert.Equal(new Tile(24, 10), place);
        sim.PutPlayer(place.X, place.Y + 1, Huong.Len);
        Assert.Equal((RuleIds.VuotVe, hen), (sim.PeekInteract()!.Value.ActionId, sim.PeekInteract()!.Value.Animal));
        int eggs = sim.State.Total("trung");
        Assert.Equal(Result.OK, sim.Execute(new Interact()));
        Assert.Equal([new AnimalPetted(hen.Id)], sim.DrainEvents());
        Assert.True(hen.DaVuotVe);
        Assert.Null(sim.PeekInteract());
        sim.Execute(new Sleep());
        Assert.False(hen.DaVuotVe);
        Assert.Equal(eggs, sim.State.Total("trung"));
    }

    [Theory]
    [InlineData("Mơ", true)]
    [InlineData("Hạt Mít", true)]
    [InlineData("", false)]
    [InlineData(" Mơ", false)]
    [InlineData("Con gà mái ghẹ nhà mình", false)]
    public void Hen_keeps_a_proper_name(string name, bool ok)
    {
        Simulation sim = Simulation.NewGame(Data);
        TrangThaiVatNuoi hen = sim.State.VatNuoi[0];
        Assert.Equal(ok ? Result.OK : Result.KHONG_CO_GI, sim.Execute(new NameAnimal(hen.Id, name)));
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new NameAnimal(9999, "Mơ")));
        Assert.Equal(ok ? name : null, GameStateJson.FromJson(GameStateJson.ToJson(sim.State)).Vung[0].VatNuoi[0].Ten);
    }

    /// <summary>Ăn rồi thì đi quanh sân, luôn ở chỗ người chơi tới được; xẩm tối thì vào chuồng.</summary>
    [Fact]
    public void Fed_hen_wanders_near_the_coop_until_dusk()
    {
        Simulation sim = Simulation.NewGame(Data);
        TrangThaiVatNuoi hen = sim.State.VatNuoi[0];
        hen.DaAn = true;
        HashSet<Tile> seen = [];
        while (Data.CanBang.TimeAt(sim.State.BuocTrongNgay) < Data.CanBang.GioLenDen)
        {
            Tile t = sim.PlaceOf(hen)!.Value;
            seen.Add(t);
            Assert.True(sim.Map.IsWalkable(t) && t != CoopDoor && Math.Abs(t.X - CoopDoor.X) <= 2 && t.Y >= CoopDoor.Y && t.Y <= CoopDoor.Y + 2);
            sim.Wait(100);
        }
        Assert.True(seen.Count > 5, $"Chỉ thấy ở {seen.Count} chỗ.");
        Assert.Null(sim.PlaceOf(hen));
    }

    private static Simulation Holding(string item, int amount)
    {
        Simulation sim = Simulation.NewGame(Data);
        MeetElder(sim);
        sim.State.NguoiChoi.Tay = new SoHang(item, amount);
        return sim;
    }

    private static void MeetElder(Simulation sim)
    {
        VillagerSystem.PutAt(sim.State.DanLang[0], Seat);
        sim.PutPlayer(Seat.X, Seat.Y + 1, Huong.Len);
    }

    private static Dictionary<string, string> Files()
    {
        Dictionary<string, string> files = PeopleTests.AddPeople(TestWorld.Files());
        files[Elder] = files[Elder].Replace("\"lich\"", "\"thich\": [\"trung\"], \"thich_gan\": \"chuong_ga\", \"lich\"").Replace("\"loi\": [",
            "\"loi\": [{\"id\": \"muc_1\", \"khi\": {\"than_thiet\": 1}}, {\"id\": \"muc_2\", \"khi\": {\"than_thiet\": 2}}, {\"id\": \"gan\", \"khi\": {\"gan_thu_thich\": true}}, ");
        return files;
    }
}
