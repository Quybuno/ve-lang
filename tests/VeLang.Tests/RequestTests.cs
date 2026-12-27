using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;
using static VeLang.Tests.LevelThreeTests;

namespace VeLang.Tests;

/// <summary>Đầu việc M4-T20: lời nhờ dán ở bảng cạnh quán nước, chạy trên dữ liệu thật.</summary>
public class RequestTests
{
    private const string BaTo = "ba_to", Snails = "oc_luoc", Firewood = "cui_quan";
    private static readonly GameData Data = GameData.Load(RealData.Files());

    [Fact]
    public void No_stall_no_requests()
    {
        Simulation sim = Stocked();
        for (int day = 0; day < 6; day++) sim.Execute(new Sleep());
        Assert.Null(sim.RequestBoard);
        Assert.Empty(sim.Requests);
        Assert.Null(sim.State.LoiNho);
    }

    [Fact]
    public void Notes_come_every_other_day_and_stay_until_someone_helps()
    {
        Simulation sim = WithStall();
        List<int> days = [];
        for (int day = 0; day < 10; day++)
        {
            sim.DrainEvents();
            sim.Execute(new Sleep());
            if (sim.DrainEvents().OfType<RequestPosted>().Any()) days.Add(sim.State.Ngay);
        }
        // Mùa xuân bà Tơ chỉ có hai lời nhờ; giấy cũ vẫn còn nguyên sau nhiều ngày.
        Assert.Equal([2, 4], days);
        Assert.Equal([Firewood, Snails], sim.Requests.Select(r => r.Id).Order());
        Assert.All(sim.Requests, r => Assert.Equal(BaTo, r.Nguoi));
        StateCheck.Run(Data, sim.State);
        Assert.Equal(GameStateJson.ToJson(sim.State), GameStateJson.ToJson(GameStateJson.FromJson(GameStateJson.ToJson(sim.State))));
    }

    [Fact]
    public void Board_is_read_with_the_action_key_beside_the_stall()
    {
        Simulation sim = WithStall();
        Tile board = sim.RequestBoard!.Value;
        Assert.True(sim.Map.IsWalkable(board));
        Assert.DoesNotContain(ChoreSystem.SeatsFromCenter.Select(s => new Tile(Stall(sim).X + s.X, Stall(sim).Y + s.Y)), seat => seat == board);
        sim.PutPlayer(board.X, board.Y + 1, Huong.Len);
        Assert.Equal(new Hint(RuleIds.XemLoiNho, board), sim.PeekInteract());
        Assert.Equal(Result.CHON_MON, sim.Execute(new Interact()));
    }

    [Fact]
    public void Helping_takes_the_goods_once_and_brings_people_closer()
    {
        Simulation sim = WithStall();
        sim.State.LoiNhoList.Add(new DaDanLoiNho("lang_chinh", Snails, Xong: false));
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new HelpRequest(Snails)));             // chưa gặp bà Tơ
        Meet(sim);
        Assert.Equal(Snails, Assert.Single(sim.TalkHere()!.Requests).Id);
        Assert.Equal(Result.THIEU_VAT_LIEU, sim.Execute(new HelpRequest(Snails)));
        Fill(sim, ("oc", 8));
        sim.DrainEvents();
        Assert.Equal(Result.OK, sim.Execute(new HelpRequest(Snails)));
        Assert.Equal((2, 1), (sim.InStock("oc"), sim.State.Total("che")));
        Assert.Equal(new ThanThiet(BaTo, Data.CanBang.LoiNho!.Diem, NgayTang: 0), Assert.Single(sim.State.ThanThiet));
        Assert.Equal([new RequestDone(Snails), new FriendshipRaised(BaTo, 1)], sim.DrainEvents().Where(e => e is RequestDone or FriendshipRaised));
        Assert.Empty(sim.Requests);
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new HelpRequest(Snails)));
        // Giúp rồi vẫn tặng quà được trong ngày.
        sim.State.NguoiChoi.Tay = new SoHang("oc", 1);
        Assert.Equal(Result.OK, sim.Execute(new GiveGift("oc")));
        StateCheck.Run(Data, sim.State);
    }

    /// <summary>Giúp hết rồi thì được nhờ lại từ đầu, không bao giờ cạn việc.</summary>
    [Fact]
    public void Old_requests_come_back_after_everything_is_done()
    {
        Simulation sim = WithStall();
        foreach (string id in (string[])[Snails, Firewood]) sim.State.LoiNhoList.Add(new DaDanLoiNho("lang_chinh", id, Xong: true));
        sim.Execute(new Sleep());
        Assert.Single(sim.Requests);
        Assert.Single(sim.State.LoiNho!);
    }

    /// <summary>Lời nhờ trái mùa vẫn dán đó mà không chiếm chỗ của lời nhờ mới.</summary>
    [Fact]
    public void Out_of_season_notes_stay_without_blocking()
    {
        Simulation sim = WithStall();
        foreach (string id in (string[])["uop_sen", "rau_vit", "trua_nang"]) sim.State.LoiNhoList.Add(new DaDanLoiNho("lang_chinh", id, Xong: false));
        sim.Execute(new Sleep());
        Assert.Equal(4, sim.Requests.Count);
    }

    [Fact]
    public void Every_villager_asks_for_something_and_every_season_has_enough()
    {
        Assert.Equal(Data.DanLang.Keys.Order(), Data.LoiNho.Values.Select(r => r.Nguoi).Distinct().Order());
        Assert.All(Data.ThoiTiet.CacMua, season => Assert.True(Data.LoiNho.Values.Count(r => r.Mua?.Contains(season) != false) >= Data.ThoiTiet.SoNgayMotMua / Data.CanBang.LoiNho!.CachNgay));
    }

    [Theory]
    [InlineData("\"nguoi\": \"ba_to\", \"mon\": {\"oc\": 6}", "\"nguoi\": \"x\", \"mon\": {\"oc\": 6}", "[0].nguoi")]
    [InlineData("{\"oc\": 6}", "{\"x\": 6}", "[0].mon.x")]
    [InlineData("{\"oc\": 6}", "{}", "[0].mon")]
    [InlineData("{\"oc\": 6}", "{\"hat_ngo\": 6}", "[0].mon")]
    [InlineData("\"mon\": {\"oc\": 6}", "\"mua\": [\"x\"], \"mon\": {\"oc\": 6}", "[0].mua")]
    [InlineData("\"mon\": {\"oc\": 6}", "\"can\": \"x\", \"mon\": {\"oc\": 6}", "[0].can")]
    public void Bad_requests_are_reported(string from, string to, string key)
    {
        const string file = "data/loi_nho.json";
        Dictionary<string, string> files = RealData.Files();
        Assert.Contains(from, files[file]);
        files[file] = files[file].Replace(from, to);
        Assert.Contains(Assert.Throws<DataException>(() => GameData.Load(files)).Errors, e => (e.File, e.Key) == (file, key));
    }

    /// <summary>Ván mới chỉ có bà Tơ, thêm một quán nước đã xong.</summary>
    private static Simulation WithStall()
    {
        Simulation sim = Stocked();
        Put(sim, "quan_nuoc", new Tile(24, 14));
        return sim;
    }

    private static Tile Stall(Simulation sim) => Door(sim.State.CongTrinh.Single(c => c.Loai == "quan_nuoc"));

    private static void Meet(Simulation sim)
    {
        Tile seat = Stall(sim);
        VillagerSystem.PutAt(sim.State.DanLang.Single(v => v.Loai == BaTo), seat);
        sim.PutPlayer(seat.X, seat.Y + 1, Huong.Len);
    }
}
