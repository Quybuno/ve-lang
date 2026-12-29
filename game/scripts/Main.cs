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
    private PlayerView _player = null!;
    private StandingView _standing = null!;
    private WorkMotion _motion = null!;
    private FishingMotion _fishing = null!;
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
    private CompanionFeed? _feed;
    private CompanionBoard? _board;
    private MiniMap _miniMap = null!;
    private BodyBar _body = null!;
    private QuestPanel _quests = null!;
    private RegionSign _sign = null!;
    private readonly Pictures _pictures = new();
    private VillagerTalk _chat = null!;
    private CompanionLog? _log;
    private Replay? _replay;

    /// <summary>Bậc kho lúc nãy, để kho vừa lên bậc thì báo.</summary>
    private int _storeLevel;

    /// <summary>
    /// Bản cùng chơi thử: có người chơi máy, lưu ở ô riêng. Bật bằng thẻ <c>cung_choi</c> trong khuôn xuất bản,
    /// hoặc bằng <c>-- --cung-choi</c> khi chạy từ Godot.
    /// </summary>
    private static bool Together => OS.HasFeature("cung_choi") || OS.GetCmdlineUserArgs().Contains("--cung-choi");

    public override void _Ready()
    {
        Dictionary<string, string> files = DataFiles.ReadAll(Together);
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
        _save = new SaveSlot(data, Together);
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
        _standing.Setup(data, _display, _pictures, _sim, _player, _motion, _fishing);
        GetNode<SpeechView>("Sky/Speech").Setup(data, _display, _sim, _standing);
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
        _sign = new RegionSign();
        _hud.AddChild(_sign);
        _hud.MoveChild(_sign, 0);
        _sign.Setup(_display, _pictures, _player);
        _hud.Sign = _sign;
        _look = new LookPanel();
        _hud.AddChild(_look);
        _look.Setup(data, _display, _pictures);
        _files = new FriendFiles();
        AddChild(_files);
        AddSettingsButtons();
        _chat = new VillagerTalk();
        GetNode("Sky").AddChild(_chat);
        _chat.Setup(_data, _display, _pictures, _sim, _standing, _hud.ShowNews);
        if (Together) SetUpCompanions();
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

    /// <summary>Ở làng mình thì đổi dáng, gửi làng, mở tệp bạn gửi; ở làng bạn thì chỉ có về. Bản cùng chơi thử không gửi làng cho ai.</summary>
    private void AddSettingsButtons()
    {
        if (!Together && _replay == null) _files.Setup(_data, _display, _hud.ShowNews, OnOpened);
        if (_sim!.Visiting != null)
        {
            _volume.AddButton(_display.Chu["tham.ve"], GoHome);
            return;
        }
        _volume.AddButton(_display.Chu["nut.doi_dang"], () => _look.Open(_sim.State.NhanVat, _display.Chu["nut.xong"], canCancel: true, ChangeLook));
        if (Together || _replay != null) return;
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
        _tags.Setup(_data, _display, _sim!, _standing, _player);
        _feed = new CompanionFeed();
        GetNode("Sky").AddChild(_feed);
        _feed.Setup(_display);
        _board = new CompanionBoard();
        _hud.AddChild(_board);
        _board.Setup(_data, _display, _sim!, _feed);
        _log = new CompanionLog(_data, _display, _sim!);
        _hud.ExtraHelp = "    " + _display.Chu["hud.phim_bot"];
        int settlers = _sim!.State.BanChoi?.Count(b => _data.BanChoi.PlotOf(b.Id) != null) ?? 0;
        _hud.ShowNews(_display.Text("tin.cung_choi", ("giup", (_sim.State.BanChoi?.Count ?? 0) - settlers), ("tu_lap", settlers)));
    }

    /// <summary>Đang hỏi hoặc đang dựng nhà thì giờ trong game dừng.</summary>
    private bool Paused => _hud.Asking || _build.Active || _choice.Visible || _volume.Visible || _look.Visible || _quests.Visible || _files.Asking;

    public override void _Process(double delta)
    {
        if (_sim == null) return;
        float part = Paused ? 1 : (float)Engine.GetPhysicsInterpolationFraction();
        _player.ShowAt(part);
        _standing.ShowAt(part);
        _miniMap.Visible = !_build.Active && _board is not { Visible: true };
        _body.Visible = _miniMap.Visible && _sim?.Body != null;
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
        if (Input.IsPhysicalKeyPressed(Key.E) && _sim.PeekInteract() is { } hint && !RuleIds.AskingActions.Contains(hint.ActionId) && !RuleIds.FishingActions.Contains(hint.ActionId) && hint.ActionId != RuleIds.VuotVe) Work();
        Step(new MoveInput(Axis(Key.A, Key.Left, Key.D, Key.Right), Axis(Key.W, Key.Up, Key.S, Key.Down)));
    }

    private void Step(MoveInput move)
    {
        _sim!.Step(move);
        _player.OnStepped();
        _standing.OnStepped();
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
            case Key.E when _sim.PeekInteract()?.ActionId == RuleIds.MuaBan: Trade(); break;
            case Key.E when _sim.PeekInteract()?.ActionId == RuleIds.NauAn: ChooseDish(); break;
            case Key.E when _sim.PeekInteract()?.ActionId == RuleIds.XemLoiNho: ReadRequests(); break;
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
            case Key.J when !_build.Active && _sim.Quests != null:
                _sound.Play(SoundData.MoBang);
                _quests.Open();
                break;
            case Key.T when _board != null && !_build.Active: AskHelpers(); break;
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

    /// <summary>Nấu món gì ở bếp lửa đang đứng trước. Món còn thiếu đồ vẫn bày ra, kèm thứ còn thiếu, để biết mai cần kiếm gì.</summary>
    private void ChooseDish()
    {
        _sound.Play(SoundData.MoBang);
        _choice.Open(_display.Chu["hoi.nau_an"], _display.Chu["nut.thoi"], () => [.. (_sim!.DishesHere() ?? []).Select(d =>
            new Choice(_display.Chu[$"mon_an.{d.Dish.Id}"], _display.DishDetail(d, _data), () => _hud.ShowResult(Execute(new Cook(d.Dish.Id))), $"mon_an.{d.Dish.Id}", d.IsReady))],
            note: () => _display.Chu["hoi.nau_an_cach"]);
    }

    /// <summary>Nhờ người giúp làng: mấy dòng đầu là nhờ cả nhóm, mấy dòng sau là riêng từng người, bấm bớt thêm để đổi việc.</summary>
    private void AskHelpers()
    {
        _sound.Play(SoundData.MoBang);
        string?[] wishes = [.. _data.BanChoi.Nho.Keys, null];
        TrangThaiBanChoi[] helpers = [.. (_sim!.State.BanChoi ?? []).Where(b => _data.BanChoi.PlotOf(b.Id) == null)];
        string NameOf(string? wish) => _display.Chu[wish == null ? "nho.tu_do" : $"nho.{wish}"];
        _choice.Open(_display.Chu["hoi.nho"], _display.Chu["nut.xong"], () =>
        [
            .. wishes.Select(wish => new Choice($"{_display.Chu["nho.ca_nhom"]}: {NameOf(wish).ToLowerInvariant()}", helpers.All(b => b.Nho == wish) ? "✓" : "", () => Execute(new AskHelpers(null, wish)))),
            .. helpers.Select(b => new Choice(_display.Chu[CompanionLook.Key(b.Id)], NameOf(b.Nho), () => { },
                Adjust: change => Execute(new AskHelpers(b.Id, wishes[(System.Array.IndexOf(wishes, b.Nho) + change + wishes.Length) % wishes.Length])))),
        ], stays: true, note: () => _display.Chu["nho.ghi_chu"]);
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
        _choice.Open(_display.Chu[_sim!.ShopHere()?.IsMarket == true ? "tin.cho_lang" : "hoi.mua_ban"], _display.Chu["nut.thoi"], menu.Choices, stays: true, menu.Note);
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
        // Tin vui lớn nhất hiện trước, cùng lúc với nhạc mừng của nó.
        foreach (VillageLevelUp up in events.OfType<VillageLevelUp>()) _hud.ShowLevelUp(up.Level);
        foreach (VillagerArrived arrived in events.OfType<VillagerArrived>()) _hud.ShowArrival(arrived.VillagerId);
        foreach (CompanionFinished done in events.OfType<CompanionFinished>().Where(d => d.Owner == null))
            _hud.ShowNews(_display.Text("tin.ban_dung_giup", ("ten", string.Join(", ", done.Helpers.Select(id => _display.Chu[CompanionLook.Key(id)]))), ("nha", _display.Chu[$"cong_trinh.{done.DefId}"].ToLowerInvariant())));
        foreach (SeasonStarted season in events.OfType<SeasonStarted>())
        {
            _pictures.SetSeason(season.Season);
            _hud.ShowNews(_display.Chu[$"tin.sang_mua.{season.Season}"]);
        }
        if (_sim.StoreLevel > _storeLevel) _hud.ShowNews(_display.Chu[$"nang_kho.{_data.CanBang.NangKho![_sim.StoreLevel - 1].Id}"]);
        _storeLevel = _sim.StoreLevel;
        if (morning && _sim.IsRaining) _hud.ShowNews(_display.Chu["tin.mua"]);
        if (morning && _sim.BoatIsHere) _hud.ShowNews(_display.Chu["tin.thuyen"]);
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
        if (events.Any(e => e is BecameHungry) && !morning) _hud.ShowNews(_display.Chu["tin.doi"]);
        TellQuests(events);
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
