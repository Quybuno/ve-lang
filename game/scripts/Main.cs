using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Game;

/// <summary>
/// Cảnh gốc: nạp dữ liệu, mở bản lưu, đưa phím vào lõi đúng số bước mỗi giây, báo cho phần hình khi có thay đổi,
/// lưu khi sang ngày mới và khi đóng cửa sổ.
/// </summary>
public partial class Main : Node2D
{
    /// <summary>Mỗi lần bấm nút thêm bớt ở cửa kho thì mức để dành đổi chừng này.</summary>
    private const int KeepStep = 5;

    /// <summary>Đặt tên cho con vật thì đưa ra chừng này tên.</summary>
    private const int NamesOffered = 7;

    /// <summary>Làng bạn sắp sang chơi, để lại đây cho cảnh nạp lại đọc. Null là ở làng mình.</summary>
    private static GameState? _villageToVisit;

    /// <summary>Làng đang hiện trên màn hình.</summary>
    private Simulation? _sim;

    /// <summary>Làng của người chơi, thứ duy nhất được ghi ra bản lưu. Chính là <see cref="_sim"/>, trừ khi đang sang làng bạn.</summary>
    private Simulation? _own;
    private GameData _data = null!;
    private DisplayData _display = null!;
    private SaveSlot _save = null!;
    private WorldView _world = null!;
    private WildView _traces = null!, _wild = null!;
    private PlayerView _player = null!;
    private SpeechView _speech = null!;
    private StandingView _standing = null!;
    private WorkMotion _motion = null!;
    private FishingMotion _fishing = null!;
    private FishShowcase _showcase = null!;
    private Hud _hud = null!;
    private BuildView _build = null!;
    private BagBar _bag = null!;
    private ChoicePanel _choice = null!;
    private TalkMenu _talk = null!;
    private SoundPlayer _sound = null!;
    private SignWatch? _signs;
    private VolumePanel _volume = null!;
    private LookPanel _look = null!;
    private FriendFiles _files = null!;
    private CompanionTags? _tags;
    private NeighbourTalk? _neighbours;
    private CompanionFeed? _feed;
    private CompanionBoard? _board;
    private MiniMap _miniMap = null!;
    private BodyBar _body = null!;
    private QuestPanel _quests = null!;
    private FishBook _fishBook = null!;
    private PaperMap _paperMap = null!;
    private RegionSign _sign = null!;
    private ExitNames _exits = null!;
    private readonly Pictures _pictures = new();
    private VillagerTalk _chat = null!;
    private CompanionLog? _log;
    private Replay? _replay;

    /// <summary>Bậc kho lúc nãy, để kho vừa lên bậc thì báo.</summary>
    private int _storeLevel;

    public override void _Ready()
    {
        Dictionary<string, string> files = DataFiles.ReadAll(Replay.Requested);
        GameData data;
        SoundData sounds;
        try
        {
            _data = data = GameData.Load(files);
            _display = DisplayData.Load(files, data);
            sounds = SoundData.Load(files, data);
        }
        catch (DataException e)
        {
            GD.PrintErr($"Dữ liệu sai:\n{e.Message}");
            GetTree().Quit(1);
            return;
        }

        Engine.PhysicsTicksPerSecond = data.CanBang.BuocMoiGiay;
        Engine.PhysicsJitterFix = 0;   // game tự nội suy giữa hai bước; để Godot chỉnh nhịp bước thêm lần nữa thì hình lúc nhanh lúc chậm
        _hud = GetNode<Hud>("Hud");
        _save = new SaveSlot(data);
        (_sim, string? news) = _save.Open();
        if (_sim == null)
        {
            _hud.Block(_display.Chu[news!]);
            return;
        }
        // Chiếu lại thì chơi trên ván mới, và không ghi đè bản lưu của người chơi.
        if ((_replay = Replay.FromCommandLine(_display, _hud)) != null) _sim = Simulation.NewGame(data);
        _own = _sim;
        if (_villageToVisit is { } village) _sim = Simulation.VisitTo(data, village, _own.State.NhanVat);
        _storeLevel = _sim.StoreLevel;
        _pictures.SetSeason(_sim.Season);
        if (_sim.Visiting is { } visit) PlayerLook.Apply(_pictures, _display, visit.Host, StandingView.HostKey);
        PlayerLook.Apply(_pictures, _display, _sim.State.NhanVat);
        Icons icons = new(_display, _pictures);
        _world = GetNode<WorldView>("World");
        _player = GetNode<PlayerView>("Player");
        _world.Setup(data, _display, _pictures, _sim);
        GetNode<TargetView>("Target").Setup(data, _sim);
        _player.Setup(data, _pictures, _sim);
        _standing = GetNode<StandingView>("Standing");
        _motion = new WorkMotion(data, sounds, _sim);
        _fishing = new FishingMotion(data, _sim);
        _world.Fishing = _fishing;
        _standing.Setup(data, _display, _pictures, _sim, _player, _motion, _fishing);
        // Dấu chân và bẫy nằm trên nền, dưới mọi thứ đứng; thú và cung vẽ trên cùng.
        _traces = new WildView(data, _display, _pictures, _sim, ground: true);
        AddChild(_traces);
        MoveChild(_traces, _world.GetIndex() + 1);
        _wild = new WildView(data, _display, _pictures, _sim, ground: false);
        AddChild(_wild);
        MoveChild(_wild, _player.GetIndex() + 1);
        (_speech = GetNode<SpeechView>("Sky/Speech")).Setup(data, _display, _sim, _standing);
        _choice = GetNode<ChoicePanel>("Hud/Choice");
        _choice.Setup(icons);
        _bag = GetNode<BagBar>("Hud/Bag");
        _bag.Setup(_display, icons);
        _bag.Picked += item => Execute(new SelectItem(item));
        WeatherView weather = GetNode<WeatherView>("Sky/Weather");
        weather.Setup(_data, _sim);
        if (_display.AnhSang is { } light)
        {
            NightView night = new();
            AddChild(night);
            MoveChild(night, _player.GetIndex() + 1);   // trên mọi thứ của bản đồ, dưới lưới và bóng nhà đang đặt
            night.Setup(data, light, _sim, _standing, weather);
        }
        _hud.Setup(data, _display, icons, _sim, _player, _fishing);
        _build = GetNode<BuildView>("Build");
        BuildPanel panel = GetNode<BuildPanel>("Hud/Build");
        panel.Setup(data, _display, icons);
        _standing.Wanted = new WantedGoods(data, _sim);
        _build.Setup(data, _display, _pictures, _sim, _standing, _player, panel, Execute);
        panel.HomeAsked += ChooseHome;
        Volumes.Load();
        _sound = GetNode<SoundPlayer>("Sound");
        _sound.Setup(data, sounds, _sim);
        _signs = new SignWatch(data, _display, _sim, _hud);
        _standing.Struck += _sound.PlayWork;
        _volume = GetNode<VolumePanel>("Hud/Volume");
        _volume.Setup(_display, () => _sound.Play(SoundData.Nut));
        _miniMap = new MiniMap();
        _hud.AddChild(_miniMap);
        _hud.MoveChild(_miniMap, 0);   // dưới mọi bảng khác
        _miniMap.Setup(data, _display, _sim);
        _body = new BodyBar();
        _hud.AddChild(_body);
        _hud.MoveChild(_body, 0);
        _body.Setup(_display, _pictures, _sim);
        GuideArrow arrow = new();
        GetNode("Sky").AddChild(arrow);
        arrow.Setup(_sim, _standing, () => !Paused);
        _quests = new QuestPanel();
        _hud.AddChild(_quests);
        _quests.Setup(_data, _display, icons, _sim, Execute);
        _fishBook = new FishBook();
        _hud.AddChild(_fishBook);
        _fishBook.Setup(_data, _display, _pictures, _sim);
        _paperMap = new PaperMap();
        _hud.AddChild(_paperMap);
        _paperMap.Setup(_data, _display, _pictures, _sim);
        PlayerLook.ApplyMarketGoers(_pictures, _display, _data.DangNguoi);
        _sign = new RegionSign();
        _hud.AddChild(_sign);
        _hud.MoveChild(_sign, 0);
        _sign.Setup(_display, _pictures, _player, _sim.Region.VungId);
        _hud.Sign = _sign;
        _exits = new ExitNames();
        GetNode("Sky").AddChild(_exits);
        _exits.Setup(_display, _sim, _player);
        _look = new LookPanel();
        _hud.AddChild(_look);
        _look.Setup(data, _display, _pictures);
        _files = new FriendFiles();
        AddChild(_files);
        AddSettingsButtons();
        _chat = new VillagerTalk();
        GetNode("Sky").AddChild(_chat);
        _chat.Setup(_data, _display, _pictures, _sim, _standing, _hud.ShowNews);
        _showcase = new FishShowcase();
        GetNode("Sky").AddChild(_showcase);
        _showcase.Setup(_data, _display, _pictures, _sim, _standing, _player, _fishing);
        SetUpCompanions();
        _talk = new TalkMenu(data, _display, _sim, _choice, Execute);
        System.GC.Collect();   // lần dọn bộ nhớ đầu tiên sau khi nạp dữ liệu mất vài chục mili giây, làm luôn ở đây để lúc đang đi không khựng
        if (news != null) _hud.ShowNews(_display.Chu[news]);
        if (_sim.Visiting != null)
        {
            HostView host = new();
            GetNode("Sky").AddChild(host);
            host.Setup(_display, _sim, _standing);
            return;
        }
        if (_sim.State is not { Ngay: 1, BuocTrongNgay: 0 }) return;
        if (_replay != null) _hud.ShowNews(_display.Chu["tin.mo_dau"]);
        else
            _look.Open(_sim.State.NhanVat, _display.Chu["nut.ve_lang"], canCancel: false, look =>
            {
                ChangeLook(look);
                _hud.ShowNews(_display.Chu["tin.mo_dau"]);
            });
    }

    /// <summary>Ở làng mình thì đổi dáng, gửi làng, mở tệp bạn gửi; ở làng bạn thì chỉ có về.</summary>
    private void AddSettingsButtons()
    {
        if (_replay == null) _files.Setup(_data, _display, _hud.ShowNews, OnOpened);
        if (_sim!.Visiting != null)
        {
            _volume.AddButton(_display.Chu["tham.ve"], GoHome);
            return;
        }
        _volume.AddButton(_display.Chu["nut.doi_dang"], () => _look.Open(_sim.State.NhanVat, _display.Chu["nut.xong"], canCancel: true, ChangeLook));
        if (_replay != null) return;
        _volume.AddButton(_display.Chu["tham.gui_lang"], SendVillage);
        _volume.AddButton(_display.Chu["tham.mo_tep"], _files.AskWhatToOpen);
    }

    private void SendVillage()
    {
        if (_own!.State.MaLang == null) _own.Execute(new SetVillageCode(NewCode()));
        _files.AskWhereToSave("tham.ten_tep_lang", _own.State.NhanVat.Ten, path =>
        {
            VillageFile.SaveVillage(path, _own.Snapshot());
            SaveOwn();   // mã làng phải nằm trong bản lưu, không thì quà bạn gửi về sẽ lạc
        }, () => _display.Chu["tin.da_gui_lang"]);
    }

    private void OnOpened(OpenedFile file)
    {
        if (file is OpenedGift { Gift: var gift })
        {
            if (_hud.ShowResult(Execute(new OpenGift(gift)))) return;
            SaveOwn();
            _hud.ShowNews(_display.Text("tin.nhan_qua", ("ten", gift.NguoiGui.Ten), ("mon", $"{gift.So} {_display.Item(gift.Mon)}")));
            return;
        }
        if (!SaveOwn()) return;
        _villageToVisit = ((OpenedVillage)file).Village;
        GetTree().ReloadCurrentScene();
    }

    private void GoHome()
    {
        _villageToVisit = null;
        GetTree().ReloadCurrentScene();
    }

    /// <summary>Chọn một món trong kho làng mình, gói thành tệp để gửi lại cho bạn.</summary>
    private void LeaveGift(Visit visit)
    {
        _sound.Play(SoundData.MoBang);
        int most = _data.CanBang.SangTham.QuaNhieuNhat;
        _choice.Open(_display.Text("tham.hoi_qua", ("ten", visit.Host.Ten)), _display.Chu["nut.thoi"], () =>
        [
            .. from item in _data.Mon.Keys
               let amount = Mathf.Min(_own!.InStock(item), most)
               where amount > 0
               select new Choice(_display.Chu[$"mon.{item}"], $"{amount}", () => PackGift(visit, item, amount), $"mon.{item}"),
        ], note: () => _data.Mon.Keys.Any(item => _own!.InStock(item) > 0) ? _display.Text("tham.ghi_chu_qua", ("so", most)) : _display.Chu["tham.kho_rong"]);
    }

    /// <summary>Ghi xong tệp quà rồi mới trừ kho, để bấm thôi hoặc ổ đĩa lỗi thì không mất gì.</summary>
    private void PackGift(Visit visit, string item, int amount) =>
        _files.AskWhereToSave("tham.ten_tep_qua", _own!.State.NhanVat.Ten, path =>
        {
            VillageFile.SaveGift(path, new QuaTham(NewCode(), visit.Code, _own.State.NhanVat, item, amount));
            _own.Execute(new PackGift(item, amount));
            SaveOwn();
        }, () => _display.Text("tin.da_goi_qua", ("ten", visit.Host.Ten), ("mon", $"{amount} {_display.Item(item)}")));

    private static string NewCode() => System.Guid.NewGuid().ToString("N");

    /// <returns>Sai nếu không ghi được; đã báo cho người chơi.</returns>
    private bool SaveOwn()
    {
        if (_save.Write(_own!) is not { } problem) return true;
        _hud.ShowNews(_display.Chu[problem]);
        return false;
    }

    private void ChangeLook(NhanVat look)
    {
        if (Execute(new ChangeLook(look)) == Result.OK) PlayerLook.Apply(_pictures, _display, look);
    }

    public override void _Notification(int what)
    {
        if (what == NotificationWMCloseRequest && _own != null && _replay == null) _save.Write(_own);
    }

    public override void _ExitTree() => _log?.Dispose();

    private void SetUpCompanions()
    {
        CompanionLook.AddTo(_pictures, _data, _display);
        _tags = new CompanionTags();
        GetNode("Sky").AddChild(_tags);
        _tags.Setup(_data, _display, _sim!, _standing, _player, _pictures);
        _feed = new CompanionFeed();
        GetNode("Sky").AddChild(_feed);
        _feed.Setup(_display, _sim!);
        _board = new CompanionBoard();
        _hud.AddChild(_board);
        _board.Setup(_data, _display, _sim!, _feed);
        if (_sim!.Visiting == null) _log = new CompanionLog(_data, _display, _sim);
        _hud.ExtraHelp = "    " + _display.Chu["hud.phim_bot"];
        if (_sim.Visiting != null) return;
        _neighbours = new NeighbourTalk(_data, _display, _sim, _choice, Execute);
        _hud.ShowNews(_display.Text("tin.cung_choi", ("so", _sim.State.BanChoi?.Count ?? 0)));
    }

    /// <summary>Đang hỏi hoặc đang dựng nhà thì giờ trong game dừng.</summary>
    private bool Paused => _hud.Asking || _build.Active || _choice.Visible || _volume.Visible || _look.Visible || _quests.Visible || _fishBook.Visible || _paperMap.Visible || _files.Asking;

    public override void _Process(double delta)
    {
        if (_sim == null) return;
        float part = Paused ? 1 : (float)Engine.GetPhysicsInterpolationFraction();
        _player.ShowAt(part);
        _standing.ShowAt(part);
        _world.ShowAt(part);
        _showcase.ShowAt(part);
        _miniMap.Visible = !_build.Active && _board is not { Visible: true };
        _body.Visible = _miniMap.Visible && _sim?.Body != null;
        _exits.Visible = !Paused && !_sign.Showing;   // vừa sang vùng thì để biển tên vùng nói trước
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_sim == null || Paused) return;
        if (_replay != null)
        {
            if (!_replay.Advance(_data, Execute, Step)) GetTree().Quit();
            return;
        }
        // Giữ E thì làm tiếp việc kế, trừ việc phải hỏi trước, vuốt ve, và câu cá vì phải bấm đúng lúc. Bấm một cái ngắn hơn mọi việc nên vẫn chỉ làm một việc.
        if (Input.IsPhysicalKeyPressed(Key.E) && _sim.PeekInteract() is { } hint && !RuleIds.AskingActions.Contains(hint.ActionId) && !RuleIds.FishingActions.Contains(hint.ActionId) && hint.ActionId is not (RuleIds.VuotVe or RuleIds.GiuongCung or RuleIds.BanTen or RuleIds.DatBay)) Work();
        Step(new MoveInput(Axis(Key.A, Key.Left, Key.D, Key.Right), Axis(Key.W, Key.Up, Key.S, Key.Down), Khe: Input.IsPhysicalKeyPressed(Key.Shift)));
    }

    private void Step(MoveInput move)
    {
        _sim!.Step(move);
        _player.OnStepped();
        _standing.OnStepped();
        _wild.OnStepped();
        _motion.OnStepped();
        _fishing.OnStepped();
        _sound.OnStepped();
        _signs!.OnStepped();
        _chat.OnStepped(1.0 / _data.CanBang.BuocMoiGiay);
        _tags?.OnStepped();
        _log?.OnStepped();
        HandleEvents();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (_sim == null || _hud.Asking || _files.Asking || @event is not InputEventKey { Pressed: true, Echo: false } key) return;
        switch (key.PhysicalKeycode)
        {
            case Key.B when _build.Active: _build.Close(); break;
            case Key.B when _sim.Visiting != null: _hud.ShowResult(Result.LANG_BAN); break;
            case Key.B when !_data.BanDo[_sim.Region.BanDo].DungNha: _hud.ShowResult(Result.VUNG_KHONG_DUNG_NHA); break;
            case Key.B: _build.Open(); break;
            case Key.E when _build.Active: break;
            case Key.E when _sim.PeekInteract()?.ActionId == RuleIds.Ngu: _hud.Ask("hoi.ngu", "nut.ngu", () => Work()); break;
            case Key.E when _sim.PeekInteract()?.ActionId == RuleIds.LayHang: ChooseGoods(); break;
            // Trong nhà, bấm vào vách hay gian còn bỏ trống thì mở bảng Nhà mình.
            case Key.E when _sim.Map.IsIndoors && _sim.PeekInteract() == null && _sim.LookingAt() is { } sight && (sight == RuleIds.GianChua || _data.ODat.ContainsKey(sight)): ChooseHome(); break;
            case Key.E when _sim.PeekInteract()?.ActionId == RuleIds.MuaBan: Trade(); break;
            case Key.E when _sim.StallHere() != null: VisitStall(); break;
            case Key.N when !_build.Active && _sim.Visiting == null && _sim.Town != null:
                _sound.Play(SoundData.MoBang);
                _paperMap.Open();
                break;
            case Key.E when _sim.PeekInteract()?.ActionId == RuleIds.NauAn: ChooseDish(); break;
            case Key.E when _sim.PeekInteract()?.ActionId == RuleIds.LamDo: ChooseGear(); break;
            case Key.E when _sim.PeekInteract()?.ActionId == RuleIds.XemLoiNho: ReadRequests(); break;
            case Key.E when _sim.PeekInteract()?.ActionId == RuleIds.XemChuong: ChooseCoop(); break;
            case Key.E when _sim.PeekInteract()?.ActionId == RuleIds.VeLang: GoHome(); break;
            case Key.E when _sim.PeekInteract()?.ActionId == RuleIds.GuiQua: LeaveGift(_sim.Visiting!); break;
            case Key.E when _sim.TalkHere() is { } talk:
                _sound.Play(SoundData.MoBang);
                _talk.Open(talk);
                break;
            case Key.E: if (!Work()) _sound.Play(SoundData.KhongDuoc); break;
            case Key.Q when !_build.Active: if (Execute(new PutDown()) == Result.OK) _sound.Play(SoundData.DatXuong); break;
            case Key.F when !_build.Active:
                if (Execute(new EatHeld()) is var eaten and not Result.OK)
                {
                    _hud.ShowResult(eaten);
                    _sound.Play(SoundData.KhongDuoc);
                }
                break;
            case Key.Escape when _board is { Visible: true }: _board.Hide(); break;
            case Key.Escape when !_build.Active: _volume.Open(); break;
            case >= Key.Key1 and <= Key.Key9 when !_build.Active: _bag.PickSlot((int)(key.PhysicalKeycode - Key.Key1)); break;
            case Key.Tab when _board != null && !_build.Active: _board.Toggle(); break;
            case Key.M when _miniMap.Visible: _miniMap.Toggle(); break;
            case Key.C when !_build.Active && _sim.Visiting == null:
                _sound.Play(SoundData.MoBang);
                _fishBook.Open();
                break;
            case Key.J when !_build.Active && _sim.Quests != null:
                _sound.Play(SoundData.MoBang);
                _quests.Open();
                break;
            case Key.T when _neighbours != null && !_build.Active:
                if (_neighbours.Open()) _sound.Play(SoundData.MoBang);
                else _hud.ShowNews(_display.Chu["tin.khong_ai"]);
                break;
            case Key.F9 when _log != null:
                _log.Mark(GetViewport());
                _hud.ShowNews(_display.Chu["tin.da_ghi"]);
                break;
            case Key.F8 when _log != null: _log.OpenFolder(); break;
            case Key.F10 when !_build.Active && _sim.Visiting == null: _hud.Ask("hoi.choi_lai", "nut.choi_lai", StartOver, careful: true); break;
        }
    }

    /// <summary>Làm việc mà phím E đang báo, không được thì nói vì sao.</summary>
    /// <returns>Sai nếu có lời báo vì sao không được.</returns>
    private bool Work()
    {
        Result result = Execute(new Interact());
        if (result == Result.KHONG_CO_GI && !_signs!.ReadAgain() && _sim!.LookingAt() is { } sight) _hud.ShowSight(sight);
        return !_hud.ShowResult(result);
    }

    /// <summary>Hỏi muốn lấy món nào trong kho đang đứng trước.</summary>
    private void ChooseGoods()
    {
        _sound.Play(SoundData.MoBang);
        IReadOnlyDictionary<string, int> stock = _sim!.StockHere()!;
        _choice.Open(_display.Chu["hoi.lay_hang"], _display.Chu["nut.thoi"], () =>
        [
            .. _data.Mon.Keys.Where(item => stock.GetValueOrDefault(item) > 0).Select(item => new Choice(_display.Chu[$"mon.{item}"], KeepText(stock[item], _sim.KeepOf(item)),
                () => Execute(new TakeGoods(item)), $"mon.{item}", Adjust: change => Execute(new SetKeep(item, Mathf.Max(0, _sim.KeepOf(item) + change * KeepStep))))),
        ], note: () => _display.Chu["kho.ghi_chu"]);
    }

    private void ChooseHome()
    {
        _sound.Play(SoundData.MoBang);
        _choice.Open(_display.Chu["nha.tieu_de"], _display.Chu["nut.thoi"],
            () => HomeMenu.Choices(_data, _display, _sim!, id => _build.Open(id), id => _hud.ShowResult(Execute(new ExtendHome(id)))),
            note: () => _display.Chu["nha.ghi_chu"]);
    }

    /// <summary>Nấu món gì ở bếp lửa đang đứng trước. Món còn thiếu đồ vẫn bày ra, kèm thứ còn thiếu, để biết mai cần kiếm gì.</summary>
    private void ChooseDish()
    {
        _sound.Play(SoundData.MoBang);
        _choice.Open(_display.Chu["hoi.nau_an"], _display.Chu["nut.thoi"], () => [.. (_sim!.DishesHere() ?? []).Select(d =>
            new Choice(_display.Chu[$"mon_an.{d.Dish.Id}"], _display.DishDetail(d, _data), () => _hud.ShowResult(Execute(new Cook(d.Dish.Id))), $"mon_an.{d.Dish.Id}", d.IsReady))],
            note: () => _display.Chu["hoi.nau_an_cach"]);
    }

    /// <summary>Cửa chuồng: còn mấy chỗ, ổ trứng, và nới chuồng.</summary>
    private void ChooseCoop()
    {
        _sound.Play(SoundData.MoBang);
        _choice.Open(_display.Chu[$"cong_trinh.{_sim!.CoopHere()!.BuildingId}"], _display.Chu["nut.thoi"], CoopRows, stays: true,
            note: () => _display.Text("thuyen.ghi_chu", ("xu", _sim.State.Xu)));
    }

    private IReadOnlyList<Choice> CoopRows()
    {
        if (_sim!.CoopHere() is not { } coop) return [];
        List<Choice> rows = [];
        foreach (CoopKind kind in coop.Kinds)
        {
            string name = _display.Chu[$"vat_nuoi.{kind.Species}"];
            string count = _display.Text("chuong.so", ("so", kind.Count), ("cho", kind.Capacity));
            if (kind.Young > 0) count += " · " + _display.Text("chuong.con_non", ("so", kind.Young));
            rows.Add(new Choice(name, count, () => { }, Enabled: false));
            if (kind.NestNights is { } nights)
                rows.Add(new Choice(_display.Chu["chuong.o_trung"], nights > 0 ? _display.Text("chuong.con_dem", ("dem", nights)) : _display.Chu["chuong.cho_cho"], () => { }, Enabled: false));
            else if (kind.Brood is { } nest)
            {
                Result result = _sim.Check(new SetBrood(kind.Species));
                string eggs = _display.Item(nest.Mon).ToLowerInvariant();
                string detail = _display.Text("chuong.nop", ("so", nest.So), ("mon", eggs), ("dem", nest.Dem), ("con", nest.Con));
                if (result != Result.OK && _display.Chu.ContainsKey($"loi.{result}")) detail += ": " + _display.Text($"loi.{result}", ("mon", eggs)).ToLowerInvariant();
                rows.Add(new Choice(_display.Text("chuong.ap", ("con", name.ToLowerInvariant())), detail, () => Execute(new SetBrood(kind.Species)), $"mon.{nest.Mon}", result == Result.OK));
            }
        }
        if (coop.WidenPrice is { } price)
        {
            Result result = _sim.Check(new WidenCoop());
            string extra = string.Join(", ", _data.CongTrinh[coop.BuildingId].NoiChuong!.Them.Select(t => $"{t.Value} {_display.Chu[$"vat_nuoi.{t.Key}"].ToLowerInvariant()}"));
            string detail = _display.Text("chuong.noi_gia", ("xu", price), ("them", extra));
            if (result == Result.THIEU_XU) detail += ": " + _display.Chu["loi.THIEU_XU"].ToLowerInvariant();
            rows.Add(new Choice(_display.Chu["chuong.noi"], detail, () => Execute(new WidenCoop()), Enabled: result == Result.OK));
        }
        return rows;
    }

    /// <summary>Bàn làm đồ: mỗi dòng một món, chọn là làm xong liền.</summary>
    private void ChooseGear()
    {
        _sound.Play(SoundData.MoBang);
        _choice.Open(_display.Chu["hoi.lam_do"], _display.Chu["nut.thoi"], () => [.. _sim!.Crafts().Select(c =>
        {
            bool isTool = c.Made.CongCu != null;
            string name = _display.Chu[isTool ? $"cong_cu.{c.Made.CongCu}" : $"mon.{c.Made.Mon}"];
            string detail = c.IsOwned ? _display.Chu["lam_do.da_co"] : $"{_display.Goods(c.Made.Vao)}. {_display.Chu[$"mo_ta.{c.Made.Id}"]}";
            return new Choice(name, detail, () => _hud.ShowResult(Execute(new Craft(c.Made.Id))), isTool ? null : $"mon.{c.Made.Mon}", c.IsReady && !c.IsOwned);
        }),
        // Cung mòn thì sửa ngay ở bàn này, bằng đồ trong kho.
        .. _sim.Bows.Where(b => b.RepairGoods.Count > 0 && b.Left < b.Bow.Ben).Select(b =>
            new Choice(_display.Text("pho.sua_cung", ("ten", _display.Chu[$"cong_cu.{b.ToolId}"].ToLowerInvariant())), $"{_display.Goods(b.RepairGoods)} · {_display.Text("chuong.con_phat", ("so", b.Left))}",
                () => Execute(new RepairRod(b.ToolId, WithGoods: true)), Enabled: _sim.Check(new RepairRod(b.ToolId, WithGoods: true)) == Result.OK))], stays: true);
    }

    /// <summary>Bảng ở quán: mỗi dòng một lời nhờ, chọn thì đọc cả mảnh giấy. Muốn giúp thì tìm gặp người đó.</summary>
    private void ReadRequests()
    {
        _sound.Play(SoundData.MoBang);
        LoiNho? reading = _sim!.Requests.FirstOrDefault();
        _choice.Open(_display.Chu["hoi.loi_nho"], _display.Chu["nut.thoi"],
            () => [.. _sim.Requests.Select(r => new Choice(NameAndGoods(r), _display.Chu[IsReady(r) ? "loi_nho.du" : "loi_nho.thieu"], () => reading = r))], stays: true,
            note: () => reading == null ? _display.Chu["hoi.chua_co_loi_nho"] : $"“{_display.Chu[$"loi_nho.{reading.Id}"]}”\n\n{_display.Text("hoi.loi_nho_cach_giup", ("ten", _display.Chu[$"dan_lang.{reading.Nguoi}"]))}");

        string NameAndGoods(LoiNho r) => $"{_display.Chu[$"dan_lang.{r.Nguoi}"]}: {_display.Goods(r.Mon)}";
        bool IsReady(LoiNho r) => r.Mon.All(m => _sim.InStock(m.Key) >= m.Value);
    }

    private string KeepText(int left, int keep) => keep == 0 ? left.ToString() : _display.Text("kho.de_danh", ("con", left), ("so", keep));

    private void Trade()
    {
        _sound.Play(SoundData.MoBang);
        TradeMenu menu = new(_data, _display, _sim!, Execute);
        string title = _sim!.ShopHere() is { Person: { } owner } ? _display.Text("gio.tieu_de", ("ten", _display.Chu[$"dan_lang.{owner}"]))
            : _display.Chu[_sim.ShopHere()?.IsMarket == true ? "tin.cho_lang" : "hoi.mua_ban"];
        _choice.Open(title, _display.Chu["nut.thoi"], menu.Choices, stays: true, menu.Note);
    }

    /// <summary>Đứng lại ở một quầy ngoài phố.</summary>
    private void VisitStall()
    {
        _sound.Play(SoundData.MoBang);
        TownMenu menu = new(_data, _display, _pictures, _sim!, Execute);
        Execute(new GreetStall());
        _choice.Open(menu.Title(), _display.Chu["nut.thoi"], menu.Choices, stays: true, menu.Note, menu.Face);
    }

    /// <summary>Đình làng vừa xong: một lời khép lại cốt truyện chính, đóng bảng là chơi tiếp.</summary>
    private void TellEnding()
    {
        TrangThaiDanLang[] people = [.. _sim!.State.Vung.SelectMany(v => v.DanLang)];
        _choice.Open(_display.Chu["ket.tieu_de"], _display.Chu["ket.xong"], () => [], note: () => _display.Text("ket.loi", ("ngay", _sim.State.Ngay), ("nguoi", people.Length), ("ho", people.Select(p => p.Nha).Distinct().Count())));
    }

    /// <summary>Con vật chưa có tên thì hỏi tên, vài tên chưa con nào dùng.</summary>
    private void ChooseName(TrangThaiVatNuoi animal)
    {
        HashSet<string?> used = [.. _sim!.State.Vung.SelectMany(v => v.VatNuoi).Select(a => a.Ten)];
        _choice.Open(_display.Chu["hoi.dat_ten"], _display.Chu["nut.de_sau"], () =>
        [
            .. _display.Chu[$"ten_goi.{animal.Loai}"].Split('|').Where(name => !used.Contains(name)).Take(NamesOffered).Select(name => new Choice(name, "", () =>
            {
                if (Execute(new NameAnimal(animal.Id, name)) == Result.OK) _hud.ShowNews(_display.Text("tin.dat_ten", ("ten", name)));
            })),
        ]);
    }

    /// <summary>Chỉ có trong Mốc 1, để chơi thử lại từ đầu.</summary>
    private void StartOver()
    {
        _sim = _own = null;
        _save.Delete();
        GetTree().ReloadCurrentScene();
    }

    private Result Execute(ICommand command)
    {
        Hint? hint = _log == null ? null : _sim!.PeekInteract();
        Result result = _sim!.Execute(command);
        if (result != Result.OK) _log?.OnRefused(command, hint, result);
        HandleEvents();
        return result;
    }

    private void HandleEvents()
    {
        IReadOnlyList<IGameEvent> events = _sim!.DrainEvents();
        if (events.Count == 0) return;
        bool morning = events.Any(e => e is DayStarted);
        if (morning) _hud.ForgetNews();
        foreach (AnimalSold sold in events.OfType<AnimalSold>())
            _hud.ShowNews(_display.Text("tin.ban_con", ("con", _display.Chu[$"vat_nuoi.{sold.AnimalId}"].ToLowerInvariant()), ("xu", sold.Xu)));
        foreach (AnimalsBorn born in events.OfType<AnimalsBorn>())
            _hud.ShowNews(_display.Text("tin.no_con", ("so", born.Count), ("con", _display.Chu[$"vat_nuoi.{born.AnimalId}"].ToLowerInvariant())));
        foreach (ArrowShot shot in events.OfType<ArrowShot>()) _wild.Shoot(shot.Tile, shot.Hit);
        foreach (GearMade made in events.OfType<GearMade>())
            _hud.ShowNews(_display.Text("tin.lam_xong", ("ten", _display.Chu[_data.DoNghe[made.Id] is { CongCu: { } tool } ? $"cong_cu.{tool}" : $"mon.{_data.DoNghe[made.Id].Mon}"])));
        // Tin vui lớn nhất hiện trước, cùng lúc với nhạc mừng của nó.
        foreach (VillageLevelUp up in events.OfType<VillageLevelUp>()) _hud.ShowLevelUp(up.Level);
        foreach (VillagerArrived arrived in events.OfType<VillagerArrived>()) _hud.ShowArrival(arrived.VillagerId);
        foreach (CompanionFinished done in events.OfType<CompanionFinished>().Where(d => d.Owner == null))
            _hud.ShowNews(_display.Text("tin.ban_dung_giup", ("ten", string.Join(", ", done.Helpers.Select(id => CompanionLook.Name(_display, _sim!, id)))), ("nha", _display.Chu[$"cong_trinh.{done.DefId}"].ToLowerInvariant())));
        foreach (SeasonStarted season in events.OfType<SeasonStarted>())
        {
            _pictures.SetSeason(season.Season);
            _hud.ShowNews(_display.Chu[$"tin.sang_mua.{season.Season}"]);
        }
        if (_sim.StoreLevel > _storeLevel) _hud.ShowNews(_display.Chu[$"nang_kho.{_data.CanBang.NangKho![_sim.StoreLevel - 1].Id}"]);
        _storeLevel = _sim.StoreLevel;
        if (morning && _sim.IsRaining) _hud.ShowNews(_display.Chu["tin.mua"]);
        if (morning && _sim.BoatIsHere) _hud.ShowNews(_display.Chu["tin.thuyen"]);
        if (morning && _sim.Town is { IsMarketDay: true }) _hud.ShowNews(_display.Chu["tin.phien_pho"]);
        foreach (ScarceRumoured rumour in events.OfType<ScarceRumoured>()) _hud.ShowNews(_display.Text("tin.don_hiem", ("mon", TownMenu.Names(_display, rumour.Items))));
        foreach (RecipeLearned recipe in events.OfType<RecipeLearned>()) _hud.ShowNews(_display.Text("tin.hoc_nau", ("ten", _display.Chu[$"mon_an.{recipe.DishId}"].ToLowerInvariant())));
        foreach (WareDelivered ware in events.OfType<WareDelivered>()) _hud.ShowNews(_display.Text("tin.hang_ve", ("ten", _display.Chu[$"cong_trinh.{ware.Id}"].ToLowerInvariant())));
        if (morning && _sim.Festival is { } festival) _hud.ShowNews(_display.Chu[$"{(festival.Now == null ? "tin.truoc_hoi" : "tin.ngay_hoi")}.{festival.Def.Id}"]);
        foreach (NeighborGiftLeft left in events.OfType<NeighborGiftLeft>())
            _hud.ShowNews(_display.Text("tin.bieu", ("ten", _display.Chu[$"dan_lang.{left.VillagerId}"]), ("mon", _display.Goods(left.Goods))));
        foreach (NeighborWillCall caller in events.OfType<NeighborWillCall>())
            _hud.ShowNews(_display.Text("tin.toi_sang_choi", ("ten", _display.Chu[$"dan_lang.{caller.VillagerId}"])));
        foreach (RequestPosted posted in events.OfType<RequestPosted>())
            _hud.ShowNews(_display.Text("tin.loi_nho", ("ten", _display.Chu[$"dan_lang.{_data.LoiNho[posted.RequestId].Nguoi}"])));
        foreach (SharedHarvestCalled _ in events.OfType<SharedHarvestCalled>()) _hud.ShowNews(_display.Chu["tin.gat_chung"]);
        foreach (SharedHarvestDone _ in events.OfType<SharedHarvestDone>()) _hud.ShowNews(_display.Chu["tin.gat_xong"]);
        if (events.OfType<MealPlanned>().FirstOrDefault() is { } meal) _hud.ShowNews(_display.Chu[meal.Tonight ? "tin.com_toi_nay" : "tin.com_toi_mai"]);
        if (morning && _sim.State.Vung.Any(v => v.VuGat?.NgayCom == _sim.State.Ngay)) _hud.ShowNews(_display.Chu["tin.com_toi_nay"]);
        foreach (StoryHeard story in events.OfType<StoryHeard>().Where(s => s.Last)) _hud.ShowNews(_display.Text("tin.nghe_xong_mach", ("mach", _display.Chu[$"mach.{story.ThreadId}"])));
        foreach (MealEaten eating in events.OfType<MealEaten>())
            if (_display.MealNews(eating.FoodId, _data) is { } eaten) _hud.ShowNews(eaten);
        if (events.OfType<FishTooStrong>().LastOrDefault() is { } strong) _hud.ShowNews(_display.Chu[strong.Broken ? "tin.can_hong_bo" : "tin.can_yeu"]);
        if (events.OfType<RodBroke>().LastOrDefault() is { } broke)
            _hud.ShowNews(_display.Text(_data.CongCu[broke.ToolId].Cung is not { } bow ? "tin.can_hong" : bow.Sua.Do.Count > 0 ? "tin.cung_hong_tre" : "tin.cung_hong_xu", ("ten", _display.Chu[$"cong_cu.{broke.ToolId}"])));
        else if (events.OfType<RodWorn>().LastOrDefault() is { } worn) _hud.ShowNews(_display.Text("tin.can_mon", ("ten", _display.Chu[$"cong_cu.{worn.ToolId}"])));
        if (events.Any(e => e is BecameHungry) && !morning) _hud.ShowNews(_display.Chu["tin.doi"]);
        TellQuests(events);
        TellVillage(events);
        if (!morning) foreach (BasketTaken taken in events.OfType<BasketTaken>()) _speech.OnErrand(taken);
        if (morning && _sim.IsMarketDay) _hud.ShowNews(_display.Chu["tin.hop_cho"]);
        if (events.OfType<StoryCompleted>().Any()) TellEnding();
        foreach (RuinLayerCleared cleared in events.OfType<RuinLayerCleared>())
            if (cleared.Relic is { } relic) _hud.ShowRelic(relic);
        foreach (FriendshipRaised raised in events.OfType<FriendshipRaised>())
            _hud.ShowNews(_display.Text(FriendshipNews(raised.Level), ("ten", _display.Chu[$"dan_lang.{raised.VillagerId}"]), ("mon", _display.Chu.GetValueOrDefault($"ky_vat.{raised.VillagerId}", ""))));
        foreach (AnimalPetted petted in events.OfType<AnimalPetted>())
        {
            _standing.Hop(petted.Id);
            if (_replay == null && _sim.Region.VatNuoi.First(a => a.Id == petted.Id) is { Ten: null } unnamed) ChooseName(unnamed);
        }
        foreach (ToolGiven gift in events.OfType<ToolGiven>())
            _hud.ShowNews(_display.Text("tin.cong_cu", ("ten", _display.Chu[$"dan_lang.{gift.VillagerId}"]), ("cong_cu", _display.Chu[$"cong_cu.{gift.ToolId}"].ToLowerInvariant())));
        RegionEntered? entered = events.OfType<RegionEntered>().LastOrDefault();
        if (morning || entered != null) _player.OnMovedAway();
        if (entered != null) _sign.OnEntered(entered);
        if (morning && _replay == null) SaveOwn();
        _sound.OnEvents(events);
        _motion.OnEvents(events);
        _fishing.OnEvents(events);
        _log?.OnEvents(events);
        _tags?.OnEvents(events);
        _feed?.OnEvents(events);
        // Đồ trên đất và người thì StandingView vẽ lại từng khung hình, nên nền chỉ cần vẽ lại khi một việc ở ngay vùng này vừa xong.
        if (events.Any(e => e is not (CompanionStuck or CompanionDid or CompanionStored or CompanionTraded) || e is CompanionDid { What: ActionDone } did && did.RegionId == _sim.Region.VungId))
        {
            _world.OnChanged();
            _miniMap.OnGroundChanged();
        }
        _hud.OnChanged();
    }

    /// <summary>Tin của làng tự sống: buổi giúp xong, hàng gánh ra kho, tay nghề lên và chuyện trong ngày.</summary>
    private void TellVillage(IReadOnlyList<IGameEvent> events)
    {
        foreach (ShiftDone done in events.OfType<ShiftDone>()) _hud.ShowNews(_display.Text("tin.xong_buoi", ("ten", _display.Chu[$"dan_lang.{done.VillagerId}"])));
        foreach (GoodsCarried carried in events.OfType<GoodsCarried>()) _hud.ShowNews(_display.Text("tin.ganh_toi", ("ten", _display.Chu[$"dan_lang.{carried.VillagerId}"])));
        foreach (SkillRaised raised in events.OfType<SkillRaised>())
            _hud.ShowNews(_display.Text("tin.tay_nghe", ("nghe", _display.Chu[$"tay_nghe.{raised.SkillId}"].ToLowerInvariant()), ("bac", _display.Chu[$"tay_nghe.bac.{raised.Level}"])));
        foreach (HappeningSeen seen in events.OfType<HappeningSeen>()) _hud.ShowNews(_display.Chu[$"chuyen_ngay.{seen.Id}.canh"]);
        foreach (HappeningTold told in events.OfType<HappeningTold>()) _hud.ShowNews(_display.Chu[$"chuyen_ngay.{told.Id}.{(told.Present ? "co_mat" : "ke")}"]);
    }

    /// <summary>Tin của sổ việc. Xong nhiều việc cùng lúc thì gộp một tin, để không phải chờ đọc cả hàng dài.</summary>
    private void TellQuests(IReadOnlyList<IGameEvent> events)
    {
        List<(string Name, IReadOnlyDictionary<string, int>? Goods)> done =
        [
            .. events.OfType<QuestDone>().Where(q => _data.NhiemVu[q.QuestId].Don == null).Select(q => (_display.Chu[$"nhiem_vu.{q.QuestId}"], _data.NhiemVu[q.QuestId].Thuong)),
            .. events.OfType<DailyTaskDone>().Select(t => (_display.Chu[$"viec_ngay.{t.TaskId}"], _data.ViecNgay[t.TaskId].Thuong)),
        ];
        if (done.Count > 0)
        {
            string names = string.Join(", ", done.Select((d, i) => i == 0 ? d.Name : d.Name.ToLowerInvariant()));
            Dictionary<string, int> goods = done.SelectMany(d => d.Goods ?? new Dictionary<string, int>()).GroupBy(g => g.Key).ToDictionary(g => g.Key, g => g.Sum(x => x.Value));
            _hud.ShowNews(goods.Count == 0 ? _display.Text("tin.xong_viec", ("viec", names)) : _display.Text("tin.xong_viec_thuong", ("viec", names), ("mon", _display.Goods(goods))));
        }
        foreach (QuestDone found in events.OfType<QuestDone>().Where(q => _data.NhiemVu[q.QuestId].Don != null)) _hud.ShowNews(_display.Text("tin.thi_ra", ("viec", _display.Chu[$"nhiem_vu.{found.QuestId}"])));
        if (events.Any(e => e is FirstStepsDone)) _hud.ShowNews(_display.Chu["tin.xong_dau_tien"]);
        foreach (ProjectOpened opened in events.OfType<ProjectOpened>()) _hud.ShowNews(_display.Text("tin.mo_viec_chung", ("viec", _display.Chu[$"viec_chung.{opened.ProjectId}"].ToLowerInvariant())));
        foreach (ProjectFunded funded in events.OfType<ProjectFunded>()) _hud.ShowNews(_display.Text("tin.gop_du", ("ten", _display.Chu[$"cong_trinh.{funded.ProjectId}"].ToLowerInvariant())));
        foreach (ProjectBuilt built in events.OfType<ProjectBuilt>()) _hud.ShowNews(_display.Text("tin.da_dat", ("ten", _display.Chu[$"cong_trinh.{built.ProjectId}"])));
    }

    /// <summary>Mức nào có thay đổi thì nói rõ thay đổi đó, để người chơi biết mà chờ.</summary>
    private string FriendshipNews(int level) => _data.CanBang.ThanThiet.Moc switch
    {
        { } steps when level == steps.TrongHoa => "tin.than.trong_hoa",
        { } steps when level == steps.BieuQua => "tin.than.bieu_qua",
        { } steps when level == steps.SangChoi => "tin.than.sang_choi",
        { } steps when level == steps.KyVat => "tin.than.ky_vat",
        _ => "tin.than_hon",
    };

    private static int Axis(Key minus, Key minusArrow, Key plus, Key plusArrow) =>
        (Pressed(plus, plusArrow) ? 1 : 0) - (Pressed(minus, minusArrow) ? 1 : 0);

    // Theo vị trí phím, để WASD đúng chỗ trên mọi kiểu bàn phím.
    private static bool Pressed(Key a, Key b) => Input.IsPhysicalKeyPressed(a) || Input.IsPhysicalKeyPressed(b);
}
