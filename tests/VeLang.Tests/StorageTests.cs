using VeLang.Core;
using VeLang.Data;

namespace VeLang.Tests;

/// <summary>Chặt cây, cắt cỏ, đống hàng, tay và kho. Cây gỗ ở (13, 3), cỏ tranh từ (21, 14), cửa kho ở (18, 10).</summary>
public class StorageTests
{
    private static readonly GameData Data = GameData.Load(TestWorld.Files());

    [Theory]
    [InlineData(13, 4, 13, 3, "chat_cay", 90, "go", 10)]
    [InlineData(21, 15, 21, 14, "cat_co", 36, "rom", 2)]
    public void Gathering_takes_its_time_then_drops_goods_on_the_spot(
        int x, int y, int targetX, int targetY, string action, int steps, string item, int amount)
    {
        Simulation sim = StandingOn(x, y, Huong.Len);
        Tile target = new(targetX, targetY);
        Assert.Equal(new Hint(action, target), sim.PeekInteract());
        Assert.Equal(Result.OK, sim.Execute(new Interact()));

        for (int i = 0; i < steps - 1; i++) sim.Step(new MoveInput(1, 1)); // đang làm thì không đi được
        Assert.Equal((x + 0.5, y + 0.5), (sim.State.NguoiChoi.X, sim.State.NguoiChoi.Y));
        Assert.Equal(new ViecDangLam(action, target, steps - 1), sim.State.NguoiChoi.DangLam);
        Assert.Empty(sim.State.Dong);
        Assert.Empty(sim.DrainEvents());

        sim.Step(default);
        Assert.Null(sim.State.NguoiChoi.DangLam);
        TrangThaiDong pile = Assert.Single(sim.State.Dong);
        Assert.Equal((target, item, amount), (pile.O, pile.Mon, pile.So));
        Assert.Null(sim.Map.ResourceAt(target));
        Assert.True(sim.Map.IsWalkable(target));
        Assert.Equal([target], sim.State.DaLay);
        Assert.Equal([new PileChanged(pile.Id), new ActionDone(action, target)], sim.DrainEvents());

        sim.Step(new MoveInput(1, 0));
        Assert.True(sim.State.NguoiChoi.X > x + 0.5);
    }

    [Fact]
    public void Busy_player_can_do_nothing_else()
    {
        Simulation sim = StandingOn(13, 4, Huong.Len);
        sim.Execute(new Interact());
        Assert.Null(sim.PeekInteract());
        foreach (ICommand command in (ICommand[])[new Interact(), new Sleep()])
        {
            Assert.Equal(Result.DANG_BAN, sim.Check(command));
            Assert.Equal(Result.DANG_BAN, sim.Execute(command));
        }
        Assert.Equal((1, 0), (sim.State.Ngay, sim.State.NguoiChoi.DangLam!.BuocLam));
    }

    [Theory]
    [InlineData("chat_cay", 90)]
    [InlineData("cat_co", 36)]
    [InlineData("gieo", 24)]
    [InlineData("tuoi", 24)]
    [InlineData("gat", 30)]
    [InlineData("nhat", 18)]
    [InlineData("cat_kho", 18)]
    [InlineData("cho_an", 24)]
    public void Seconds_become_whole_steps(string action, int steps) => Assert.Equal(steps, Data.CanBang.StepsFor(action));

    /// <summary>Cắt lần lượt các bụi cỏ rồi xem hàng dồn thành những đống nào.</summary>
    [Theory]
    [InlineData("21,14 23,14", "21,14=4")]                                 // cách 2 ô thì gộp
    [InlineData("21,14 25,14", "21,14=2 25,14=2")]                         // cách 4 ô thì không
    [InlineData("21,14 24,15", "21,14=2 24,15=2")]                         // cách 3 ô thì không
    [InlineData("21,14 25,14 23,14", "21,14=4 25,14=2")]                   // cách đều thì vào đống có id nhỏ hơn
    [InlineData("21,14 24,15 23,14", "21,14=2 24,15=4")]                   // vào đống gần hơn dù id lớn hơn
    [InlineData("22,15 21,14 23,14 24,15 21,16 23,16", "22,15=12")]
    public void Goods_join_the_nearest_pile_of_the_same_item(string cut, string expected)
    {
        Simulation sim = Simulation.NewGame(Data);
        foreach (Tile t in Tiles(cut))
        {
            sim.PutPlayer(t.X, t.Y, Huong.Xuong);
            Assert.Equal("cat_co", sim.PressE());
        }
        Assert.Equal(expected, string.Join(" ", sim.State.Dong.Select(d => $"{d.O.X},{d.O.Y}={d.So}")));
        Assert.Equal(sim.State.Dong.Select(d => d.Id).Order(), sim.State.Dong.Select(d => d.Id));
    }

    [Fact]
    public void Different_items_never_share_a_pile()
    {
        Simulation sim = Simulation.NewGame(Data);
        sim.State.DongList.Add(new TrangThaiDong(sim.State.IdKe++, new Tile(21, 14), "go", 10));
        sim.PutPlayer(22, 15, Huong.Xuong);
        Assert.Equal("cat_co", sim.PressE());
        Assert.Equal([("go", 10), ("rom", 2)], sim.State.Dong.Select(d => (d.Mon, d.So)));
    }

    [Theory]
    [InlineData(null, 0, 25, 10, 15)]    // tay trống: lấy đầy tay
    [InlineData(null, 0, 4, 4, 0)]       // đống nhỏ: lấy hết, đống biến mất
    [InlineData("rom", 7, 25, 10, 22)]   // cùng món: lấy thêm cho đủ 10
    [InlineData("rom", 7, 3, 10, 0)]
    public void Picking_up_fills_the_hand(string? held, int heldAmount, int pile, int handAfter, int pileAfter)
    {
        Simulation sim = NextToPile("rom", pile, held, heldAmount);
        int id = sim.State.Dong[0].Id;
        Assert.Equal("nhat", sim.PressE());
        Assert.Equal(new SoHang("rom", handAfter), sim.State.NguoiChoi.Tay);
        Assert.Equal(pileAfter, sim.State.Dong.Sum(d => d.So));
        Assert.Equal(pileAfter == 0 ? 0 : 1, sim.State.Dong.Count);
        Assert.Equal([new PileChanged(id), new ActionDone("nhat", new Tile(5, 12))], sim.DrainEvents());
    }

    [Theory]
    [InlineData("rom", 10)] // đầy tay
    [InlineData("go", 1)]   // khác món
    public void Cannot_pick_up_with_a_full_hand_or_another_item(string held, int amount)
    {
        Simulation sim = NextToPile("rom", 5, held, amount);
        Assert.Null(sim.PeekInteract());
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new Interact()));
        Assert.Equal((new SoHang(held, amount), 5), (sim.State.NguoiChoi.Tay, sim.State.Dong[0].So));
    }

    [Fact]
    public void Faced_tile_comes_before_the_tile_underfoot_and_piles_before_grass()
    {
        Simulation sim = StandingOn(21, 14, Huong.Phai); // đứng trên cỏ, trước mặt là ô trống
        Assert.Equal(new Hint("cat_co", new Tile(21, 14)), sim.PeekInteract());
        AddPile(sim, 21, 14, "rom", 1);
        Assert.Equal(new Hint("nhat", new Tile(21, 14)), sim.PeekInteract());
        AddPile(sim, 22, 14, "go", 1);
        Assert.Equal(new Hint("nhat", new Tile(22, 14)), sim.PeekInteract());
    }

    [Fact]
    public void Two_piles_on_one_tile_are_taken_oldest_first_unless_the_hand_wants_the_other()
    {
        Simulation sim = NextToPile("ngo", 12, null, 0);
        AddPile(sim, 5, 12, "rom", 3);
        sim.PressE();
        Assert.Equal(new SoHang("ngo", 10), sim.State.NguoiChoi.Tay);
        sim.State.NguoiChoi.Tay = new SoHang("rom", 1);
        sim.PressE();
        Assert.Equal(new SoHang("rom", 4), sim.State.NguoiChoi.Tay);
        Assert.Equal([("ngo", 2)], sim.State.Dong.Select(d => (d.Mon, d.So)));
    }

    [Fact]
    public void Pile_taken_away_while_picking_up_leaves_the_hand_empty()
    {
        Simulation sim = NextToPile("rom", 5, null, 0);
        sim.Execute(new Interact());
        sim.State.DongList.Clear();
        sim.Wait(18);
        Assert.Null(sim.State.NguoiChoi.DangLam);
        Assert.Null(sim.State.NguoiChoi.Tay);
        Assert.Empty(sim.DrainEvents());
    }

    [Theory]
    [InlineData(18, 11, Huong.Len)]   // ô cửa ở trước mặt
    [InlineData(18, 10, Huong.Xuong)] // đứng ngay ô cửa
    public void Storing_moves_the_hand_into_the_storage(int x, int y, Huong facing)
    {
        Simulation sim = StandingOn(x, y, facing);
        sim.State.NguoiChoi.Tay = new SoHang("ngo", 7);
        Assert.Equal(new Hint("cat_kho", new Tile(18, 10)), sim.PeekInteract());
        sim.PressE();
        Assert.Null(sim.State.NguoiChoi.Tay);
        Assert.Equal(12, Storage(sim).Ton!["ngo"]);
        Assert.Equal([new StorageChanged(2, "ngo", 12), new ActionDone("cat_kho", new Tile(18, 10))], sim.DrainEvents());
        Assert.Equal(Result.CHON_MON, sim.Execute(new Interact())); // tay trống thì chỉ còn việc lấy hàng ra
    }

    [Fact]
    public void Full_storage_leaves_the_rest_in_the_hand()
    {
        Simulation sim = StandingOn(18, 10, Huong.Xuong);
        Storage(sim).TonKho!["go"] = 500 - 5 - 3; // có sẵn 5 ngô, còn đúng 3 chỗ
        sim.State.NguoiChoi.Tay = new SoHang("rom", 10);
        Assert.Equal("cat_kho", sim.PressE());
        Assert.Equal(new SoHang("rom", 7), sim.State.NguoiChoi.Tay);
        Assert.Equal(500, Storage(sim).Ton!.Values.Sum());

        sim.DrainEvents();
        Assert.Null(sim.PeekInteract());
        Assert.Equal(Result.KHO_DAY, sim.Check(new Interact()));
        Assert.Equal(Result.KHO_DAY, sim.Execute(new Interact()));
        sim.Wait(60);
        Assert.Equal((new SoHang("rom", 7), 3), (sim.State.NguoiChoi.Tay, Storage(sim).Ton!["rom"]));
        Assert.Empty(sim.DrainEvents());
    }

    /// <summary>Kho đầy thì đặt hàng xuống đất cho rảnh tay, đúng ô đang đứng, chỉ gộp với đống cùng món trên chính ô đó.</summary>
    [Fact]
    public void Goods_in_hand_can_be_laid_down_anywhere()
    {
        Simulation sim = StandingOn(20, 20, Huong.Phai);
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new PutDown()));                     // tay trống
        AddPile(sim, 21, 20, "go", 1);
        sim.State.NguoiChoi.Tay = new SoHang("go", 7);
        Assert.Equal(Result.OK, sim.Execute(new PutDown()));
        Assert.Null(sim.State.NguoiChoi.Tay);
        Assert.Equal([(new Tile(21, 20), 1), (new Tile(20, 20), 7)], sim.State.Dong.Select(d => (d.O, d.So)));
        Assert.Equal([new PileChanged(sim.State.Dong[1].Id)], sim.DrainEvents());

        sim.State.NguoiChoi.Tay = new SoHang("go", 2);
        sim.Execute(new PutDown());
        sim.State.NguoiChoi.Tay = new SoHang("rom", 3);
        sim.Execute(new PutDown());
        Assert.Equal([("go", 1), ("go", 9), ("rom", 3)], sim.State.Dong.Select(d => (d.Mon, d.So)));

        sim.State.NguoiChoi.Tay = new SoHang("go", 1);
        sim.Execute(new Interact());                                                      // đang nhặt đống bên cạnh
        Assert.Equal(Result.DANG_BAN, sim.Execute(new PutDown()));
    }

    [Fact]
    public void Storage_only_takes_the_kinds_it_lists()
    {
        Dictionary<string, string> files = TestWorld.Files();
        const string storage = "data/cong_trinh/kho_moc1.json";
        files["data/cong_trinh/kho_go.json"] = files[storage].Replace("kho_moc1", "kho_go");
        files[storage] = files[storage].Replace(", \"vat_lieu\"", "");
        Simulation sim = Simulation.NewGame(GameData.Load(files));
        sim.PutPlayer(18, 10, Huong.Xuong);
        sim.State.NguoiChoi.Tay = new SoHang("go", 1);
        Assert.Equal(Result.KHO_KHONG_NHAN, sim.Execute(new Interact()));
        sim.State.NguoiChoi.Tay = new SoHang("rom", 1);
        Assert.Equal("cat_kho", sim.PressE());
    }

    [Fact]
    public void Hand_keeps_its_goods_overnight()
    {
        Simulation sim = StandingOn(5, 12, Huong.Xuong);
        sim.State.NguoiChoi.Tay = new SoHang("go", 4);
        sim.Execute(new Sleep());
        Assert.Equal((2, new SoHang("go", 4)), (sim.State.Ngay, sim.State.NguoiChoi.Tay));
    }

    /// <summary>Chiều cao cột hàng trên nền kho đổi ở đúng các ngưỡng 1, 20, 50, 100.</summary>
    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(19, 1)]
    [InlineData(20, 2)]
    [InlineData(49, 2)]
    [InlineData(50, 3)]
    [InlineData(99, 3)]
    [InlineData(100, 4)]
    [InlineData(500, 4)]
    public void Stack_grows_at_each_threshold(int amount, int height) => Assert.Equal(height, Data.CanBang.StackHeight(amount));

    private static Simulation StandingOn(int x, int y, Huong facing)
    {
        Simulation sim = Simulation.NewGame(Data);
        sim.PutPlayer(x, y, facing);
        return sim;
    }

    /// <summary>Đứng ở (5, 11) quay xuống đống hàng ở (5, 12), quanh đó không có gì khác.</summary>
    private static Simulation NextToPile(string item, int amount, string? held, int heldAmount)
    {
        Simulation sim = StandingOn(5, 11, Huong.Xuong);
        AddPile(sim, 5, 12, item, amount);
        sim.State.NguoiChoi.Tay = held == null ? null : new SoHang(held, heldAmount);
        return sim;
    }

    private static void AddPile(Simulation sim, int x, int y, string item, int amount) =>
        sim.State.DongList.Add(new TrangThaiDong(sim.State.IdKe++, new Tile(x, y), item, amount));

    private static TrangThaiCongTrinh Storage(Simulation sim) => sim.State.CongTrinh.Single(c => c.Ton != null);

    private static IEnumerable<Tile> Tiles(string text) =>
        text.Split(' ').Select(t => t.Split(',')).Select(p => new Tile(int.Parse(p[0]), int.Parse(p[1])));
}
