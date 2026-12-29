using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>Đói, sức và bữa ăn, mục 2 của MILESTONE_6_PLAN.md. Số đọc từ dữ liệu thật để cân lại mà không phải sửa kiểm thử.</summary>
public class SurvivalTests
{
    private const string Chop = "chat_cay";
    private static readonly GameData Data = GameData.Load(RealData.Files());
    private static readonly ChiSoSinhTon Rules = Data.CanBang.SinhTon!;

    private static readonly MonAn Plain = Data.MonAn.Values.First(d => d.Ca == 0 && d.LoiThe == null);
    private static readonly MonAn Fishy = Data.MonAn.Values.First(d => d.Ca > 0);

    // ---- Bụng ----

    [Fact]
    public void Belly_empties_by_the_hour_and_hunger_is_told_once()
    {
        Simulation sim = InTheOpen();
        Player(sim).Bung = Rules.Doi + 1;
        sim.DrainEvents();
        sim.Wait(3 * Data.CanBang.BuocMoiPhutGame);
        Assert.Equal(Rules.Doi - 2, Player(sim).Bung);
        Assert.True(sim.Body!.Hungry);
        Assert.Single(sim.DrainEvents().OfType<BecameHungry>());
    }

    [Fact]
    public void Hunger_only_slows_walking()
    {
        Assert.Equal(Rules.DoiDi, Walked(hungry: true) / Walked(hungry: false), 3);

        static double Walked(bool hungry)
        {
            Simulation sim = InTheOpen();
            Player(sim).Bung = hungry ? 0 : Rules.BungDay;
            double from = Player(sim).X;
            for (int i = 0; i < 30; i++) sim.Step(new MoveInput(1, 0));
            return Player(sim).X - from;
        }
    }

    [Fact]
    public void Starving_for_days_takes_nothing_away()
    {
        Simulation sim = InTheOpen();
        Player(sim).Tay = new SoHang("go", 7);
        Dictionary<string, int> before = Goods(sim);
        for (int i = 0; i < 4; i++)
        {
            Player(sim).Bung = 0;
            Assert.Equal(Result.OK, sim.Execute(new Sleep()));
        }
        Assert.Equal(5, sim.State.Ngay);
        Assert.Equal(before["go"], sim.State.Total("go"));
        Assert.Equal(before["ngo"], sim.State.Total("ngo"));
        Assert.True(sim.Body!.Strength >= Rules.NguDoi - 1e-9);
    }

    // ---- Sức ----

    [Fact]
    public void Heavy_work_is_refused_when_spent_and_a_rest_brings_it_back()
    {
        Simulation sim = InTheOpen();
        Tile tree = NextToATree(sim);
        Player(sim).Suc = 0;
        Assert.Equal(Result.HET_SUC, sim.Execute(new Interact()));
        Assert.Null(Player(sim).DangLam);
        Assert.DoesNotContain(tree, sim.State.DaLay);

        int steps = 0;
        while (sim.Check(new Interact()) == Result.HET_SUC && steps++ < 60 * 60) sim.Step(default);
        Assert.InRange(steps, 1, 60 * 20);   // đứng thở chưa tới 20 giây thật
        Assert.Equal(Chop, sim.PressE());
        Assert.Contains(tree, sim.State.DaLay);
    }

    [Fact]
    public void Light_work_never_needs_strength()
    {
        string[] light = [RuleIds.Nhat, RuleIds.CatKho, RuleIds.Tuoi, RuleIds.Gat, RuleIds.ChoAn, RuleIds.NauAn];
        Assert.Empty(light.Intersect(Rules.TonSuc.Keys));
    }

    [Fact]
    public void Fire_warms_and_rest_beats_running_around()
    {
        Simulation open = InTheOpen(), fire = InTheOpen(), busy = InTheOpen();
        AtHearth(fire);
        foreach (Simulation sim in (Simulation[])[open, fire, busy]) Player(sim).Suc = 0;
        open.Wait(600);
        fire.Wait(600);
        for (int i = 0; i < 600; i++) busy.Step(new MoveInput(i / 60 % 2 == 0 ? 1 : -1, 0));
        Assert.True(fire.Body!.ByFire);
        Assert.False(open.Body!.ByFire);
        Assert.True(fire.Body.Strength > open.Body.Strength);
        Assert.True(open.Body.Strength > busy.Body!.Strength);
    }

    // ---- Nấu và ăn ----

    [Fact]
    public void Cooking_takes_the_goods_from_the_store_and_fills_the_belly()
    {
        Simulation sim = InTheOpen();
        AtHearth(sim);
        Stock(sim, Plain);
        Player(sim).Bung = 0;
        Player(sim).Suc = 0;
        Assert.Equal(RuleIds.NauAn, sim.PeekInteract()?.ActionId);
        Dictionary<string, int> before = Goods(sim);
        Assert.Equal(Result.OK, sim.Execute(new Cook(Plain.Id)));
        Assert.Equal(Plain.No, Player(sim).Bung);
        Assert.Equal(Plain.Suc, Player(sim).Suc!.Value, 6);
        foreach (string item in Data.Mon.Keys) Assert.Equal(before[item] - Plain.Vao.GetValueOrDefault(item), sim.State.Total(item));
        Assert.Contains(new MealEaten(Plain.Id), sim.DrainEvents());
    }

    [Fact]
    public void Any_kind_of_fish_goes_into_the_pot()
    {
        foreach (string fish in Data.Mon.Keys.Where(Data.IsFish))
        {
            Simulation sim = InTheOpen();
            AtHearth(sim);
            Stock(sim, Fishy);
            Player(sim).Bung = 0;
            Assert.Equal(Result.THIEU_NGUYEN_LIEU, sim.Check(new Cook(Fishy.Id)));
            Assert.Equal(Fishy.Ca, sim.DishesHere()!.Single(d => d.Dish.Id == Fishy.Id).MissingFish);
            Store(sim)[fish] = Fishy.Ca;
            Assert.Equal(Result.OK, sim.Execute(new Cook(Fishy.Id)));
            Assert.Equal(0, sim.State.Total(fish));
        }
    }

    [Fact]
    public void Good_dish_gives_a_boost_that_wears_off()
    {
        Simulation sim = InTheOpen();
        AtHearth(sim);
        Stock(sim, Fishy);
        Store(sim)[Data.Mon.Keys.First(Data.IsFish)] = Fishy.Ca;
        Player(sim).Bung = 0;
        sim.Execute(new Cook(Fishy.Id));
        Assert.Equal(Fishy.Id, sim.Body!.Meal);
        sim.Wait((Fishy.LoiThe!.Phut + 1) * Data.CanBang.BuocMoiPhutGame);
        Assert.Null(sim.Body!.Meal);
    }

    [Fact]
    public void Food_in_hand_is_eaten_one_piece_at_a_time_and_only_when_it_helps()
    {
        Simulation sim = InTheOpen();
        string food = Rules.AnNgay.Keys.First();
        Assert.Equal(Result.KHONG_CO_GI, sim.Check(new EatHeld()));
        Player(sim).Tay = new SoHang(food, 2);
        Player(sim).Bung = Rules.BungDay;
        Assert.Equal(Result.CHUA_DOI, sim.Execute(new EatHeld()));
        Player(sim).Bung = 0;
        Assert.Equal(Result.OK, sim.Execute(new EatHeld()));
        Assert.Equal(new SoHang(food, 1), Player(sim).Tay);
        Assert.Equal(Result.OK, sim.Execute(new EatHeld()));
        Assert.Null(Player(sim).Tay);
        Assert.Equal(2 * Rules.AnNgay[food].No, Player(sim).Bung);
        Player(sim).Tay = new SoHang("go", 1);
        Assert.Equal(Result.KHONG_CO_GI, sim.Check(new EatHeld()));
    }

    // ---- Không bao giờ kẹt ----

    [Fact]
    public void Hungry_player_is_offered_one_free_bowl_a_day()
    {
        Simulation sim = InTheOpen();
        DanLang host = Data.DanLang.Values.First(d => d.MoiAn != null);
        TrangThaiDanLang person = sim.Region.DanLang.Single(p => p.Loai == host.Id);
        for (int i = 0; i < 60 * 120 && sim.IsHome(person); i++) sim.Step(default);
        Dictionary<string, int> before = Goods(sim);

        Meet(sim, person);
        Player(sim).Bung = Rules.BungDay;
        Assert.NotEqual(Result.OK, sim.Check(new AcceptMeal()));
        Player(sim).Bung = 0;
        Assert.Equal(Result.OK, sim.Execute(new AcceptMeal()));
        Assert.Equal(host.MoiAn!.No, Player(sim).Bung);
        Assert.Equal(before, Goods(sim));
        Player(sim).Bung = 0;
        Assert.NotEqual(Result.OK, sim.Check(new AcceptMeal()));
    }

    // ---- Lưu, tắt được ----

    [Fact]
    public void Body_survives_a_save()
    {
        Simulation sim = InTheOpen();
        AtHearth(sim);
        Stock(sim, Fishy);
        Store(sim)[Data.Mon.Keys.First(Data.IsFish)] = Fishy.Ca;
        Player(sim).Bung = 0;
        sim.Execute(new Cook(Fishy.Id));
        sim.Wait(777);
        string json = GameStateJson.ToJson(sim.State);
        Simulation loaded = new(Data, GameStateJson.FromJson(json));
        sim.Wait(5000);
        loaded.Wait(5000);
        Assert.Equal(GameStateJson.ToJson(sim.State), GameStateJson.ToJson(loaded.State));
    }

    [Fact]
    public void Without_the_rules_nobody_gets_hungry()
    {
        Simulation sim = Simulation.NewGame(GameData.Load(TestWorld.Files()));
        sim.Wait(10_000);
        Assert.Null(sim.Body);
        Assert.Null(Player(sim).Bung);
        Assert.Null(sim.DishesHere());
    }

    // ---- Dựng tình huống ----

    private static TrangThaiNguoiChoi Player(Simulation sim) => sim.State.NguoiChoi;

    private static Dictionary<string, int> Goods(Simulation sim) => Data.Mon.Keys.ToDictionary(id => id, sim.State.Total);

    private static Simulation InTheOpen()
    {
        Simulation sim = Simulation.NewGame(Data);
        sim.PutPlayer(20, 13, Huong.Phai);
        return sim;
    }

    private static Tile NextToATree(Simulation sim)
    {
        for (int y = 3; y < 20; y++)
            for (int x = 1; x < 30; x++)
                if (sim.Map.ResourceAt(new Tile(x, y))?.Viec == Chop && sim.Map.IsWalkable(new Tile(x, y + 1)))
                {
                    sim.PutPlayer(x, y + 1, Huong.Len);
                    return new Tile(x, y);
                }
        throw new InvalidOperationException("Bản đồ không có cây nào tới được.");
    }

    private static void AtHearth(Simulation sim)
    {
        TrangThaiCongTrinh hearth = sim.State.CongTrinh.First(c => Data.CongTrinh[c.Loai].NauAn);
        Tile door = Data.CongTrinh[hearth.Loai].DoorAt(hearth.O);
        sim.PutPlayer(door.X, door.Y, Huong.Len);
    }

    private static IDictionary<string, int> Store(Simulation sim) => sim.State.CongTrinhList.First(c => c.TonKho != null).TonKho!;

    private static void Stock(Simulation sim, MonAn dish)
    {
        foreach ((string item, int amount) in dish.Vao) Store(sim)[item] = amount;
    }

    private static void Meet(Simulation sim, TrangThaiDanLang person)
    {
        foreach ((int dx, int dy, Huong facing) in (ReadOnlySpan<(int, int, Huong)>)[(0, 1, Huong.Len), (0, -1, Huong.Xuong), (-1, 0, Huong.Phai), (1, 0, Huong.Trai)])
        {
            sim.PutPlayer(person.O.X + dx, person.O.Y + dy, facing);
            if (sim.PeekInteract() is { } hint && hint.VillagerId == person.Loai) return;
        }
        throw new InvalidOperationException($"Không đứng cạnh {person.Loai} được.");
    }
}
