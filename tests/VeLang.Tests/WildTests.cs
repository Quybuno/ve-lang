using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>Bước 4 của MILESTONE_6_PLAN.md: săn, bẫy, hái lượm và làm đồ.</summary>
public class WildTests
{
    private static GameData Data { get; } = GameData.Load(RealData.Files());

    private static BanDo Hill => Data.BanDo.Values.First(m => m.VungId == "doi_tre");

    /// <summary>Ván mới, người chơi đứng ở lối vào Đồi tre, có cung.</summary>
    private static Simulation OnTheHill()
    {
        Simulation sim = Simulation.NewGame(Data);
        sim.State.CongCuList.Add("cung");
        sim.PutPlayer("lang_chinh", "doi_tre", Hill.LoiVao);
        return sim;
    }

    private static TrangThaiThu? Animal(Simulation sim, string id) => sim.Region.ConThu.FirstOrDefault(a => a.Loai == id && a.RaLai == null);

    private static double Distance(Simulation sim, Tile t) =>
        Math.Sqrt(Math.Pow(t.X + 0.5 - sim.State.NguoiChoi.X, 2) + Math.Pow(t.Y + 0.5 - sim.State.NguoiChoi.Y, 2));

    /// <summary>Đứng bên trái hoặc bên kia con thú, cách chừng này ô, quay mặt vào nó. Trả false nếu bốn phía đều không đứng được.</summary>
    private static bool Face(Simulation sim, Tile animal, int away, bool clear = true, bool openPath = false)
    {
        foreach ((int dx, int dy, Huong way) in new[] { (-1, 0, Huong.Phai), (1, 0, Huong.Trai), (0, -1, Huong.Xuong), (0, 1, Huong.Len) })
        {
            Tile stand = new(animal.X + dx * away, animal.Y + dy * away);
            if (!sim.Map.IsWalkable(stand) || openPath && !Enumerable.Range(1, away - 1).All(k => sim.Map.IsWalkable(new Tile(animal.X + dx * k, animal.Y + dy * k)))) continue;
            sim.PutPlayer("lang_chinh", "doi_tre", stand);
            sim.State.NguoiChoi.Huong = way;
            sim.State.NguoiChoi.DiKhe = true;
            if (!clear || sim.PeekInteract()?.ActionId == "giuong_cung") return true;
        }
        return false;
    }

    private static void Wait(Simulation sim, Func<bool> done, int most = 2000)
    {
        for (int i = 0; i < most && !done(); i++) sim.Step(new MoveInput(0, 0, Khe: true));
        Assert.True(done(), "Chờ mãi không tới.");
    }

    /// <summary>Đứng cách con gà rừng đang cúi ăn chừng này ô mà giương được cung, rồi giương.</summary>
    private static (Simulation Sim, Tile At) Drawn(int away)
    {
        Simulation sim = OnTheHill();
        for (int tries = 0; tries < 200; tries++)
        {
            Wait(sim, () => Animal(sim, "ga_rung") is { Dang: DangThu.AN, ConLai: > 120 }, 200_000);
            Tile at = Animal(sim, "ga_rung")!.O;
            if (Face(sim, at, away))
            {
                Assert.Equal(at, sim.PeekInteract()!.Value.Tile);
                Assert.Equal(Result.OK, sim.Execute(new Interact()));
                return (sim, at);
            }
            Wait(sim, () => Animal(sim, "ga_rung")?.Dang != DangThu.AN, 1000);
        }
        throw new InvalidOperationException("Không tìm được chỗ đứng.");
    }

    [Fact]
    public void Animals_only_come_out_where_the_player_is()
    {
        Simulation sim = Simulation.NewGame(Data);
        for (int i = 0; i < 100; i++) sim.Step(default);
        Assert.All(sim.State.Vung, v => Assert.Empty(v.ConThu));

        sim = OnTheHill();
        sim.Step(default);
        Assert.Equal(["ga_rung", "tho_rung"], sim.Region.ConThu.Select(a => a.Loai).Order());   // 06:00 chim cu chưa ra, dúi không thấy mặt
        Assert.All(sim.Region.ConThu, a => Assert.True(Distance(sim, a.O) > Data.ThuRung[a.Loai].TamTai));
    }

    [Fact]
    public void Walking_up_scares_and_creeping_between_looks_does_not()
    {
        Simulation sim = OnTheHill();
        sim.Step(default);
        Tile at = Animal(sim, "ga_rung")!.O;
        Assert.True(Face(sim, at, 4, clear: false));
        Huong way = sim.State.NguoiChoi.Huong;
        (int dx, int dy) = way switch { Huong.Phai => (1, 0), Huong.Trai => (-1, 0), Huong.Xuong => (0, 1), _ => (0, -1) };

        sim.Step(new MoveInput(dx, dy));
        Assert.Equal(DangThu.NGE, Animal(sim, "ga_rung")!.Dang);                                 // đi thường trong tầm tai là nó ngẩng
        for (int i = 0; i < 200 && Animal(sim, "ga_rung") != null; i++) sim.Step(new MoveInput(dx, dy));
        Assert.Null(Animal(sim, "ga_rung"));                                                     // đi tiếp là nó chạy

        sim = OnTheHill();
        sim.Step(default);
        at = Animal(sim, "ga_rung")!.O;
        Assert.True(Face(sim, at, 4, clear: false));
        double from = Distance(sim, at);
        for (int i = 0; i < 3000 && Distance(sim, at) > 2; i++)
        {
            bool feeding = Animal(sim, "ga_rung")!.Dang == DangThu.AN;
            sim.Step(feeding ? new MoveInput(dx, dy, Khe: true) : new MoveInput(0, 0, Khe: true));
            if (Animal(sim, "ga_rung") == null) break;
        }
        Assert.NotNull(Animal(sim, "ga_rung"));
        Assert.True(Distance(sim, at) < from - 1);
    }

    [Fact]
    public void Shooting_on_the_tight_ring_hits_and_early_misses()
    {
        (Simulation sim, Tile at) = Drawn(3);
        Assert.Equal("ban_ten", sim.PeekInteract()!.Value.ActionId);
        Wait(sim, () => sim.Aim is { Khit: true });
        Assert.Equal(Result.OK, sim.Execute(new Interact()));
        Assert.Contains(sim.DrainEvents(), e => e is ArrowShot { Hit: true });
        Assert.Null(sim.Aim);
        Assert.Contains(sim.Region.Dong, d => d is { Mon: "thit_rung", So: 2 });
        Assert.Contains(sim.Region.Thu, s => s is { Mon: "ga_rung", So: 3 });

        (sim, at) = Drawn(3);
        sim.Step(new MoveInput(0, 0, Khe: true));
        Assert.False(sim.Aim!.Value.Khit);
        sim.Execute(new Interact());
        Assert.Contains(sim.DrainEvents(), e => e is ArrowShot { Hit: false });
        Assert.Null(Animal(sim, "ga_rung"));
        Assert.Empty(sim.Region.Dong);
        Assert.Empty(sim.Region.Thu);
    }

    [Fact]
    public void A_bow_is_lowered_by_a_step_and_an_alarmed_animal_leaves()
    {
        (Simulation sim, _) = Drawn(3);
        sim.Step(new MoveInput(0, 1, Khe: true));
        Assert.Null(sim.Aim);

        (sim, _) = Drawn(3);
        Wait(sim, () => sim.Aim == null, 1000);   // nó ngẩng đầu, quá một giây thì chạy
        Assert.Null(Animal(sim, "ga_rung"));
    }

    /// <summary>Đi săn gà rừng 60 lượt từ cách 6 ô, đếm số con bắn được.</summary>
    private static (int Hits, int Tries) Hunt(bool patient)
    {
        Simulation sim = OnTheHill();
        int hits = 0, open = 0;
        for (int tries = 0; tries < 60; tries++)
        {
            sim.PutPlayer("lang_chinh", "doi_tre", Hill.LoiVao);
            sim.Region.ThuList.Clear();
            sim.Region.ConThuList.Clear();
            sim.State.NguoiChoi.Suc = Data.CanBang.SinhTon!.SucDay;
            sim.State.BuocTrongNgay = 0;
            sim.Step(default);
            Tile at = Animal(sim, "ga_rung")!.O;
            // Chỉ tính lượt có đường thẳng trống: máy chỉ biết đi thẳng.
            if (!Face(sim, at, 6, clear: false, openPath: true)) { sim.State.Ngay++; continue; }
            open++;
            (int dx, int dy) = sim.State.NguoiChoi.Huong switch { Huong.Phai => (1, 0), Huong.Trai => (-1, 0), Huong.Xuong => (0, 1), _ => (0, -1) };
            for (int i = 0; i < 3000 && Animal(sim, "ga_rung") is { } bird; i++)
            {
                if (Distance(sim, at) <= 3 && (!patient || bird.Dang == DangThu.AN))
                {
                    if (sim.PeekInteract()?.ActionId != "giuong_cung") break;
                    sim.Execute(new Interact());
                    for (int k = 0; k < 120 && sim.Aim is { Khit: false }; k++) sim.Step(new MoveInput(0, 0, Khe: true));
                    if (sim.Aim != null) sim.Execute(new Interact());
                    break;
                }
                sim.Step(!patient ? new MoveInput(dx, dy) : bird.Dang == DangThu.AN ? new MoveInput(dx, dy, Khe: true) : new MoveInput(0, 0, Khe: true));
            }
            hits += sim.DrainEvents().Count(e => e is ArrowShot { Hit: true });
            sim.State.Ngay++;
        }
        return (hits, open);
    }

    [Fact]
    public void Patience_pays_and_rushing_does_not()
    {
        (int Hits, int Tries) patient = Hunt(patient: true), rushing = Hunt(patient: false);
        Assert.True(patient.Tries >= 15 && patient.Hits > patient.Tries * 2 / 3 && rushing.Hits <= rushing.Tries / 10,
            $"biết chờ {patient.Hits}/{patient.Tries}, đi thẳng {rushing.Hits}/{rushing.Tries}");
    }

    [Fact]
    public void Trees_block_the_shot()
    {
        Simulation sim = OnTheHill();
        sim.Step(default);
        BanDo map = Hill;
        // Một bụi tre có chỗ đứng ở cả hai bên: con thú bên này, người bên kia.
        Tile tree = map.KichThuoc.TilesFrom(new Tile(0, 0)).First(t => sim.Map.ResourceAt(t)?.Id == "bui_tre"
            && sim.Map.IsWalkable(new Tile(t.X - 1, t.Y)) && sim.Map.IsWalkable(new Tile(t.X + 1, t.Y)));
        sim.Region.ConThuList.Clear();
        sim.Region.ConThuList.Add(new TrangThaiThu("ga_rung", new Tile(tree.X + 1, tree.Y), DangThu.AN, 500, 0));
        sim.PutPlayer("lang_chinh", "doi_tre", new Tile(tree.X - 1, tree.Y));
        (sim.State.NguoiChoi.Huong, sim.State.NguoiChoi.DiKhe) = (Huong.Phai, true);
        Assert.NotEqual("giuong_cung", sim.PeekInteract()?.ActionId);
    }

    private static int TrapsCaught(bool onTrails)
    {
        Simulation sim = OnTheHill();
        int caught = 0;
        for (int day = 0; day < 20; day++)
        {
            sim.PutPlayer("lang_chinh", "doi_tre", Hill.LoiVao);
            sim.Region.BayList.Clear();
            sim.Region.ThuList.Clear();
            HashSet<Tile> trails = [.. sim.Tracks().SelectMany(v => v.O)];
            Tile[] open = [.. Hill.KichThuoc.TilesFrom(new Tile(0, 0)).Where(t => sim.Map.IsWalkable(t) && sim.Map.GroundAt(t).Xay && sim.Map.ResourceAt(t) == null)];
            sim.Region.BayList.AddRange(open.Where(t => trails.Contains(t) == onTrails).Take(4).Select(t => new TrangThaiBay(t)));
            Assert.Equal(Result.OK, sim.Execute(new Sleep()));
            caught += sim.State.Vung.First(v => v.VungId == "doi_tre").Bay.Count(b => b.Thu != null);
        }
        return caught;
    }

    [Fact]
    public void Traps_on_trails_catch_far_more()
    {
        int onTrails = TrapsCaught(onTrails: true), elsewhere = TrapsCaught(onTrails: false);
        Assert.True(onTrails > 2 * elsewhere && elsewhere > 0, $"trên vệt {onTrails}, chỗ khác {elsewhere}");
    }

    [Fact]
    public void A_trap_is_set_from_the_bag_and_comes_back_with_the_catch()
    {
        Simulation sim = OnTheHill();
        sim.State.NguoiChoi.TuiList.Clear();
        sim.State.NguoiChoi.TuiList.Add(new SoHang("bay_tre", 1));
        Tile trail = sim.Tracks().First(v => v.Loai == "dui").O[0];
        sim.PutPlayer("lang_chinh", "doi_tre", trail);
        sim.State.NguoiChoi.DangChon = null;
        sim.State.NguoiChoi.Huong = Huong.Phai;
        Assert.Equal("dat_bay", sim.PeekInteract()?.ActionId);
        sim.Execute(new Interact());
        while (sim.State.NguoiChoi.DangLam != null) sim.Step(default);
        Tile trap = Assert.Single(sim.Region.Bay).O;
        Assert.Empty(sim.State.NguoiChoi.Tui);

        sim.Region.BayList[0] = new TrangThaiBay(trap, "dui");
        Assert.Equal("go_bay", sim.PeekInteract()?.ActionId);
        sim.Execute(new Interact());
        while (sim.State.NguoiChoi.DangLam != null) sim.Step(default);
        Assert.Empty(sim.Region.Bay);
        Assert.Equal([new SoHang("bay_tre", 1)], sim.State.NguoiChoi.Tui);
        Assert.Contains(sim.Region.Dong, d => d is { Mon: "thit_rung", So: 2 });
        Assert.Contains(sim.Region.Dong, d => d is { Mon: "da_thu", So: 1 });
    }

    [Fact]
    public void A_hunted_herd_thins_and_comes_back_on_rest()
    {
        Simulation sim = OnTheHill();
        sim.Region.ThuList.Add(new SoHang("ga_rung", 0));
        sim.Step(default);
        Assert.Null(Animal(sim, "ga_rung"));
        sim.Execute(new Sleep());
        sim.Execute(new Sleep());
        Assert.Equal(1, sim.State.Vung.First(v => v.VungId == "doi_tre").Thu.Single(s => s.Mon == "ga_rung").So);
        for (int i = 0; i < 10; i++) sim.Execute(new Sleep());
        Assert.Empty(sim.State.Vung.First(v => v.VungId == "doi_tre").Thu);
    }

    [Fact]
    public void The_bench_makes_gear_from_the_village_store()
    {
        Simulation sim = Simulation.NewGame(Data);
        OrderedDictionary<string, int> stock = sim.State.CongTrinh.First(c => c.Ton != null).TonKho!;
        Tile site = Hill.KichThuoc.TilesFrom(new Tile(0, 0)).First(t => sim.Check(new PlaceBuilding("ban_che_tre", t)) is Result.CHUA_DU_CAP or Result.THIEU_VAT_LIEU or Result.OK);
        sim.Region.CongTrinhList.Add(new TrangThaiCongTrinh(sim.State.IdKe++, "ban_che_tre", site, 0, null));
        sim.PutPlayer("lang_chinh", "lang_cu", new Tile(site.X, site.Y + 1));
        sim.State.NguoiChoi.Huong = Huong.Len;

        Assert.Equal("lam_do", sim.PeekInteract()?.ActionId);
        Assert.Equal(Result.CHON_MON, sim.Execute(new Interact()));
        Assert.Equal(["bay_tre", "cung"], sim.Crafts().Select(c => c.Made.Id));
        stock.Clear();
        Assert.Equal(Result.THIEU_NGUYEN_LIEU, sim.Execute(new Craft("cung")));
        (stock["tre"], stock["rom"]) = (20, 10);
        Assert.Equal(Result.OK, sim.Execute(new Craft("cung")));
        Assert.Contains("cung", sim.State.CongCu);
        Assert.Equal((12, 6), (stock["tre"], stock["rom"]));
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new Craft("cung")));
        Assert.Equal(Result.OK, sim.Execute(new Craft("bay_tre")));
        Assert.Contains(new SoHang("bay_tre", 1), sim.State.NguoiChoi.Tui);
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new Craft("ao_da")));   // chỉ bàn mộc làm được
    }

    [Fact]
    public void A_basket_carries_more_and_a_hide_coat_keeps_out_the_cold()
    {
        Simulation sim = OnTheHill();
        int before = sim.CarryLimit;
        sim.State.CongCuList.Add("gui");
        Assert.Equal(before + 10, sim.CarryLimit);

        sim.State.Ngay = 3 * Data.ThoiTiet.SoNgayMotMua + 1;   // mùa đông
        Assert.True(sim.Body!.Cold);
        sim.State.CongCuList.Add("ao_da");
        Assert.False(sim.Body!.Cold);
    }

    [Fact]
    public void Bamboo_shoots_and_mushrooms_keep_their_season()
    {
        Simulation sim = OnTheHill();
        bool Has(string id) => Hill.KichThuoc.TilesFrom(new Tile(0, 0)).Any(t => sim.Map.ResourceAt(t)?.Id == id);
        Assert.True(Has("bui_mang") && Has("cum_nam") && Has("cay_la_thuoc"));
        sim.State.Ngay = 3 * Data.ThoiTiet.SoNgayMotMua + 1;
        sim.Map.Refresh();
        Assert.False(Has("bui_mang") || Has("cum_nam"));
        Assert.True(Has("cay_la_thuoc"));
    }

    [Fact]
    public void Saving_while_aiming_goes_on_exactly_the_same()
    {
        (Simulation sim, _) = Drawn(3);
        for (int i = 0; i < 10; i++) sim.Step(new MoveInput(0, 0, Khe: true));
        Simulation loaded = new(Data, GameStateJson.FromJson(GameStateJson.ToJson(sim.Snapshot())));
        foreach (Simulation s in new[] { sim, loaded })
        {
            Wait(s, () => s.Aim is { Khit: true });
            s.Execute(new Interact());
            for (int i = 0; i < 300; i++) s.Step(default);
        }
        Assert.Equal(GameStateJson.ToJson(sim.Snapshot()), GameStateJson.ToJson(loaded.Snapshot()));
    }
}
