using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Giờ, ngày, việc lớn trước mắt, bảng kho, hàng trên tay, tên việc của phím E, tin mới và câu hỏi trước khi ngủ.
/// Khung ở mục 6.5 của ART_UI_SPEC.md.
/// </summary>
public partial class Hud : CanvasLayer
{
    private const double MessageSeconds = 2, SignSeconds = 6, NewsSeconds = 6, SecondsPerLetter = 0.06;
    private const int HelpGap = 12;

    /// <summary>Đứng cách kho chừng này ô thì bảng kho mở ra đủ từng món.</summary>
    private const int StorageTiles = 4;

    /// <summary>Bảng kho nhiều món hơn chừng này thì chia hai cột, không thì dài quá màn hình.</summary>
    private const int GoodsPerColumn = 12;
    private const int CellsPerGood = 3;
    private const float StorageRight = 1860;

    private readonly Dictionary<string, Label> _amounts = [];
    private readonly Queue<string> _waitingNews = [];

    /// <summary>Vật liệu mà ít nhất một công trình dựng được cần tới. Đang dựng nhà thì bảng kho chỉ kể các món này.</summary>
    private readonly HashSet<string> _materials = [];
    private GameData _data = null!;
    private DisplayData _display = null!;
    private ISimulation? _sim;
    private PlayerView _player = null!;
    private FishingMotion _fishing = null!;
    private SoHang? _shownHand;
    private Label _clock = null!, _day = null!, _money = null!, _hand = null!, _actionName = null!, _message = null!, _goal = null!, _news = null!, _question = null!;
    private Control _storage = null!, _action = null!, _ask = null!, _goalPanel = null!, _newsPanel = null!, _storageTitle = null!;
    private GridContainer _storageItems = null!;
    private BuildPanel _build = null!;
    private BagBar _bag = null!;
    private ChoicePanel _choice = null!;
    private Label _help = null!;
    private Button _yes = null!, _no = null!;
    private Action? _onYes;
    private double _messageLeft, _newsLeft;
    private static readonly Color SignColor = new("#FFF8E8");
    private bool _signShown;
    private int _signRow;
    private bool _onlyMaterials;

    /// <summary>Nhắc thêm sau các phím thường dùng, rỗng nếu không có gì.</summary>
    public string ExtraHelp { get; set; } = "";

    /// <summary>Biển tên vùng treo giữa mép trên. Lúc nó hiện thì dòng nhắc việc nhường chỗ.</summary>
    public RegionSign? Sign { get; set; }

    /// <summary>Đang chờ trả lời. Trong lúc này giờ trong game dừng.</summary>
    public bool Asking => _ask.Visible;

    public override void _Ready()
    {
        _clock = GetNode<Label>("Top/Clock/Label");
        _day = GetNode<Label>("Top/Day/Label");
        _money = GetNode<Label>("Top/Money/Label");
        _storage = GetNode<Control>("Storage");
        _storageTitle = GetNode<Control>("Storage/Rows/Titles/Title");
        _storageItems = GetNode<GridContainer>("Storage/Rows/Items");
        _hand = GetNode<Label>("Hand");
        _action = GetNode<Control>("Action");
        _actionName = GetNode<Label>("Action/Label");
        _message = GetNode<Label>("Action/Message");
        _goalPanel = GetNode<Control>("Top/Goal");
        _goal = GetNode<Label>("Top/Goal/Label");
        _newsPanel = GetNode<Control>("Top/News");
        _news = GetNode<Label>("Top/News/Label");
        _ask = GetNode<Control>("Ask");
        _question = GetNode<Label>("Ask/Panel/Rows/Question");
        _yes = GetNode<Button>("Ask/Panel/Rows/Buttons/Yes");
        _build = GetNode<BuildPanel>("Build");
        _help = GetNode<Label>("Help");
        _bag = GetNode<BagBar>("Bag");
        _choice = GetNode<ChoicePanel>("Choice");
        _yes.Pressed += () =>
        {
            _ask.Hide();
            _onYes?.Invoke();
        };
        _no = GetNode<Button>("Ask/Panel/Rows/Buttons/No");
        _no.Pressed += _ask.Hide;
    }

    public void Setup(GameData data, DisplayData display, Icons icons, ISimulation sim, PlayerView player, FishingMotion fishing)
    {
        (_data, _display, _sim, _player, _fishing) = (data, display, sim, player, fishing);
        _no.Text = display.Chu["nut.thoi"];
        _materials.UnionWith(data.CanBang.DungDuoc.SelectMany(id => data.CongTrinh[id].ChiPhi.Keys));
        AddStorageRows(_storageItems, icons);
        OnChanged();
        Show();
    }

    /// <summary>Gọi khi hàng trong kho, hàng trên tay hoặc công trình có thể đã thay đổi.</summary>
    public void OnChanged()
    {
        _goal.Text = GoalText();
        _money.Text = _display.Text("hud.xu", ("xu", _sim!.State.Xu));
        ShowStorages([.. Buildings().Where(c => c.Ton != null && _data.CongTrinh[c.Loai].IsFinished(c.DemDaQua))]);

        RefreshHand();
        _bag.ShowBag(_sim.State.NguoiChoi.Tui, _sim.State.NguoiChoi.DangChon);
    }

    /// <summary>Cập nhật nhãn hàng trên tay; khi cá còn đang bay thì giữ số cũ cho tới khi cá về tới tay.</summary>
    private SoHang? RefreshHand()
    {
        SoHang? hand = _fishing.ShownHand(StandingView.PlayerKey, _sim!.State.NguoiChoi.Tay);
        if (hand != _shownHand)
        {
            _shownHand = hand;
            if (hand != null) _hand.Text = $"{_display.Chu[$"mon.{hand.Mon}"]} {hand.So}";
        }
        return hand;
    }

    /// <summary>Mỗi kho một dòng tên và chỗ đã dùng, bên dưới là lượng từng món cộng của mọi kho.</summary>
    private void ShowStorages(TrangThaiCongTrinh[] storages)
    {
        _storage.Visible = storages.Length > 0;
        Node titles = _storageTitle.GetParent();
        while (titles.GetChildCount() < storages.Length) titles.AddChild(_storageTitle.Duplicate());
        for (int i = 0; i < titles.GetChildCount(); i++)
        {
            Control title = titles.GetChild<Control>(i);
            title.Visible = i < storages.Length;
            if (!title.Visible) continue;
            title.GetNode<Label>("Name").Text = _display.Chu[$"cong_trinh.{storages[i].Loai}"];
            title.GetNode<Label>("Room").Text = $"{storages[i].Ton!.Values.Sum()}/{_sim!.Upgraded(_data.CongTrinh[storages[i].Loai].Kho!).SucChua}";
        }
        LayOutGoods();
    }

    /// <summary>Món nào hết thì ẩn cả dòng, để bảng ngắn và chỉ nói điều đang có.</summary>
    private void LayOutGoods()
    {
        int shown = 0;
        foreach ((string item, Label amount) in _amounts)
        {
            int left = _sim!.InStock(item);
            bool visible = left > 0 && (!_onlyMaterials || _materials.Contains(item));
            if (visible) shown++;
            amount.Text = left.ToString();
            for (int i = amount.GetIndex() - CellsPerGood + 1; i <= amount.GetIndex(); i++) _storageItems.GetChild<Control>(i).Visible = visible;
        }
        _storageItems.Columns = shown > GoodsPerColumn ? 2 * CellsPerGood : CellsPerGood;
        _storage.ResetSize();
        _storage.Position = new Vector2(StorageRight - _storage.Size.X, _storage.Position.Y);
    }

    /// <summary>Ở xa kho thì bảng chỉ còn tên kho và chỗ đã dùng, cần gì thì nhìn biển gỗ và đống hàng.</summary>
    private void ShowGoods(bool all, bool onlyMaterials)
    {
        if (_storageItems.Visible == all && _onlyMaterials == onlyMaterials) return;
        (_storageItems.Visible, _onlyMaterials) = (all, onlyMaterials);
        LayOutGoods();
    }

    private bool IsNearStorage() => _sim!.Region.CongTrinh.Any(c => c.Ton != null && _data.CongTrinh[c.Loai] is var def && def.IsFinished(c.DemDaQua)
        && new Rect2(c.O.X, c.O.Y, def.KichThuoc.Cols, def.KichThuoc.Rows).Grow(StorageTiles).HasPoint(new Vector2((float)_sim.State.NguoiChoi.X, (float)_sim.State.NguoiChoi.Y)));

    /// <summary>Nhà cửa của cả làng, vì đứng ở vùng nào cũng cần biết kho còn gì.</summary>
    private IEnumerable<TrangThaiCongTrinh> Buildings() =>
        _sim!.State.Vung.Where(v => v.LangId == _sim.Region.LangId).SelectMany(v => v.CongTrinh);

    /// <summary>Nhắc cách đón hộ đầu tiên: gom hàng, đặt nhà, chờ nhà cao dần. Có nhà rồi thì nhắc còn thiếu gì để làng lên cấp.</summary>
    private string GoalText()
    {
        if (_sim!.Visiting is { } visit) return _display.Text("tham.dang_tham", ("ten", visit.Host.Ten));
        if (_sim.Quests is { Next: { } step })
            return $"{_display.Progress($"nhiem_vu.{step.Def.Id}", step.Count, step.Def.Dich.Steps())}\n{_display.Chu[$"nhiem_vu.{step.Def.Id}.cach"]}";
        string goal = BigGoalText();
        if (_sim.Quests is not { } book) return goal;
        int left = book.Today.Count(t => !t.IsDone);
        string reminder = left > 0 ? _display.Text("so.con_viec", ("so", left)) : _display.Chu["so.mo"];
        return goal == "" ? reminder : $"{goal}\n{reminder}";
    }

    /// <summary>Căn nhà đầu tiên, rồi tới cấp kế tiếp của làng.</summary>
    private string BigGoalText()
    {
        string? house = _data.CanBang.DungDuoc.FirstOrDefault(id => _data.CongTrinh[id].Nguoi != null);
        return house == null ? "" : BuildGoalText(house) ?? LevelGoalText();
    }

    /// <summary>Còn phải làm gì để có công trình này, null nếu đã có.</summary>
    private string? BuildGoalText(string id)
    {
        (string, object) name = ("ten", _display.Chu[$"cong_trinh.{id}"]);
        TrangThaiCongTrinh[] built = [.. Buildings().Where(c => _data.ListedAs(c.Loai) == id)];
        if (built.Any(c => _data.CongTrinh[id].IsFinished(c.DemDaQua))) return null;
        if (built.Length > 0) return _display.Text("muc_tieu.cho_nha", name);
        IReadOnlyDictionary<string, int> missing = _sim!.Missing(id);
        return missing.Count == 0
            ? _display.Text("muc_tieu.dat_nha", name)
            : _display.Text("muc_tieu.gom_hang", name, ("mon", _display.Goods(missing)));
    }

    /// <summary>Ví dụ "Để làng thành Xóm có khói bếp, còn thiếu 1 hộ dọn về, kho thóc". Ở cấp cao nhất thì nhắc công trình chưa có, có đủ rồi thì rỗng.</summary>
    private string LevelGoalText()
    {
        if (_sim!.NextLevel is not { } next) return _data.CanBang.DungDuoc.Select(BuildGoalText).FirstOrDefault(text => text != null) ?? "";
        return _display.Text("muc_tieu.len_cap", ("ten", LevelName(next.LevelId)), ("thieu", _display.LevelNeeds(next.Households, next.Buildings)));
    }

    private string LevelName(string id) => _display.Chu[$"cap_lang.{id}"];

    /// <summary>Báo vì sao không làm được. Mã không có trong bảng chữ thì không cần báo.</summary>
    /// <returns>Có hiện lời báo hay không.</returns>
    public bool ShowResult(Result result)
    {
        if (result == Result.THIEU_CONG_CU)
        {
            ShowMessage(_display.Chu[$"thieu.{_sim!.MissingTool()}"]);
            return true;
        }
        string item = _sim!.State.NguoiChoi.Tay?.Mon ?? "";
        bool wet = result == Result.KHO_KHONG_NHAN && _data.Mon[item].Loai == RuleIds.DoUot;
        if (!_display.Chu.ContainsKey($"loi.{result}")) return false;
        string what = result is Result.THIEU_THUC_AN or Result.THIEU_NGUYEN_LIEU ? _display.Needs(_data.CongTrinh[_sim.LookingAt()!], _data) : result == Result.THIEU_COM ? _display.MealNeeds(_data) : item == "" ? "" : _display.Item(item);
        ShowMessage(_display.Text(wet ? "loi.CON_UOT" : $"loi.{result}", ("mon", what)));
        return true;
    }

    /// <summary>Phím E không có việc gì thì nói một câu về thứ trước mặt, để không ai tưởng game bị đơ.</summary>
    public void ShowSight(string id) => ShowMessage(_display.Sight(id, _data, _sim!));

    /// <summary>Tới gần một dấu lạ hoặc mảnh giấy nhắn. Câu này không phải bấm phím mới thấy, nên hiện lâu hơn và nằm cạnh tên việc của phím E.</summary>
    /// <param name="row">Hàng ô của dấu lạ, để khung chữ tránh che chính nó.</param>
    public void ShowSign(string text, int row)
    {
        (_message.Text, _messageLeft, _signShown, _signRow) = (text, SignSeconds, true, row);
        _message.AddThemeColorOverride("font_color", SignColor);   // không phải lời báo lỗi nên không dùng màu cam
    }

    private void ShowMessage(string text)
    {
        // Câu dài thì để lâu hơn cho kịp đọc.
        (_message.Text, _messageLeft, _signShown) = (text, Math.Max(MessageSeconds, text.Length * SecondsPerLetter), false);
        _message.RemoveThemeColorOverride("font_color");
    }

    /// <summary>Hỏi một câu, đồng ý mới làm. Nút Thôi hoặc Esc là không làm gì.</summary>
    /// <param name="careful">Việc không lấy lại được: để sẵn nút Thôi, lỡ tay bấm Enter cũng không sao.</param>
    public void Ask(string question, string yes, Action onYes, bool careful = false)
    {
        _onYes = onYes;
        _question.Text = _display.Chu[question];
        _yes.Text = _display.Chu[yes];
        _ask.Show();
        (careful ? _no : _yes).GrabFocus();
    }

    /// <summary>Báo một tin ở giữa phía trên màn hình, tự ẩn sau vài giây. Nhiều tin một lúc thì lần lượt từng tin.</summary>
    public void ShowNews(string text) => _waitingNews.Enqueue(text);

    /// <summary>Sang ngày mới thì tin hôm qua đã cũ.</summary>
    public void ForgetNews()
    {
        _waitingNews.Clear();
        _newsLeft = 0;
    }

    /// <summary>Báo có hộ vừa dọn về, và món quà họ mang theo nếu có.</summary>
    public void ShowArrival(string villagerId)
    {
        (string, object) name = ("ten", _display.Chu[$"dan_lang.{villagerId}"]);
        ShowNews(_display.Text("tin.dan_ve", name));
        if (_data.DanLang[villagerId].ThemSucGanh > 0) ShowNews(_display.Text("tin.quang_ganh", name, ("so", _sim!.CarryLimit)));
    }

    /// <param name="level">Cấp mới, đếm từ 1.</param>
    public void ShowLevelUp(int level) => ShowNews(_display.Text("tin.len_cap", ("ten", LevelName(_data.CapLang[level - 1].Id))));

    public void ShowRelic(string item) => ShowNews(_display.Text("tin.do_cu", ("mon", _display.Item(item))));

    /// <summary>Không chơi được: chỉ còn một lời báo giữa màn hình.</summary>
    public void Block(string text)
    {
        foreach (Node child in GetChildren())
            if (child is Control control) control.Visible = control == _ask;
        _question.Text = text;
        GetNode<Control>("Ask/Panel/Rows/Buttons").Hide();
        Show();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (_sim == null || !Asking || @event is not InputEventKey { Pressed: true, PhysicalKeycode: Key.Escape }) return;
        _ask.Hide();
        GetViewport().SetInputAsHandled();
    }

    public override void _Process(double delta)
    {
        if (_sim == null) return;
        _clock.Text = _data.CanBang.TimeAt(_sim.State.BuocTrongNgay).ToString();
        string date = _display.Text(_sim.IsRaining ? "hud.ngay_mua" : "hud.ngay", ("mua", _display.Chu[$"mua.{_sim.Season}"]), ("ngay", _data.ThoiTiet.DayOfSeason(_sim.State.Ngay)));
        // Năm đầu thì chưa cần nói năm nào.
        int year = _data.ThoiTiet.YearOf(_sim.State.Ngay);
        _day.Text = year > 1 ? _display.Text("hud.nam", ("nam", year), ("ngay", date)) : date;

        // Biển tên vùng treo cùng chỗ, nên tin chờ biển kéo lên rồi mới hiện, không mất giây nào.
        bool signing = Sign is { Showing: true };
        if (!signing) _newsLeft -= delta;
        if (!signing && _newsLeft <= 0 && _waitingNews.TryDequeue(out string? news)) (_news.Text, _newsLeft) = (news, NewsSeconds);
        _newsPanel.Visible = !signing && _newsLeft > 0;
        // Cùng hàng với giờ và ngày để không che cây cối. Tin mới cần chỗ thì nhường.
        _goalPanel.Visible = _goal.Text != "" && !_build.Visible && !_newsPanel.Visible && !signing;

        // Nhắc phím nằm sát đáy màn hình, hoặc ngay trên thanh công trình khi đang dựng nhà.
        bool building = _build.Visible;
        _help.Text = _display.Chu[building ? "hud.phim_dung" : _sim.Visiting != null ? "hud.phim_tham" : _sim.State.NguoiChoi.Tay != null ? "hud.phim_tay" : "hud.phim"] + (building ? "" : (_sim.Check(new EatHeld()) == Result.KHONG_CO_GI ? "" : $"    {_display.Chu["hud.phim_an"]}") + ExtraHelp);
        _help.OffsetTop = _help.OffsetBottom = building ? -_build.CoveredHeight - HelpGap : -HelpGap;

        SoHang? hand = RefreshHand();
        _hand.Visible = hand != null && !building && !_fishing.IsPlayerShowcasing;
        if (_hand.Visible) Place(_hand, _player.AboveHand, above: true);

        // Lời báo chỉ hiện khi phím E không làm được gì, nên dùng chung một khung với tên việc.
        _messageLeft -= delta;
        _bag.Visible = !building;
        ShowGoods(building || _choice.Visible || IsNearStorage(), building);
        bool canWork = !Asking && !building && !_choice.Visible;
        Hint? hint = canWork ? _sim.PeekInteract() : null;
        if (_sim.Fight is { Size: >= 2, Bubbling: false }) hint = null; // đang quẫy, bấm là bị phạt
        _action.Visible = hint != null || (_messageLeft > 0 && canWork);
        if (!_action.Visible) return;
        _actionName.Visible = hint != null;
        _message.Visible = hint == null || (_signShown && _messageLeft > 0);
        // Dân sẽ không gánh giúp thì phải nói ngay lúc nhặt, không thì người chơi cứ để đó mà chờ.
        if (hint is { } h) _actionName.Text = $"E: {_display.Action(h, _data, _sim)}" + (h.ActionId == RuleIds.Nhat && _sim.IsTooFarToHaul(h.Tile) ? $"\n{_display.Chu["hud.xa_kho"]}" : "");

        // Ngay dưới ô được tác động, và không bao giờ che người chơi hay công trình phía trên.
        Tile player = new(Mathf.FloorToInt(_sim.State.NguoiChoi.X), Mathf.FloorToInt(_sim.State.NguoiChoi.Y));
        if (_signShown && _messageLeft > 0 && _signRow > player.Y)
        {
            // Dấu lạ nằm phía dưới thì khung chữ lên trên đầu, trên cả món đang ôm.
            Place(_action, _player.AboveHand - new Vector2(0, _hand.Visible ? _hand.Size.Y : 0), above: true);
            return;
        }
        Tile target = hint?.Tile ?? player;
        Vector2 below = new Vector2(target.X + 0.5f, Math.Max(target.Y, player.Y) + 1) * WorldView.TilePx;
        Place(_action, GetViewport().GetCanvasTransform() * below, above: false);
    }

    /// <summary>Đặt một khung ngay trên hoặc ngay dưới một điểm của màn hình, canh giữa và không lọt ra ngoài.</summary>
    private void Place(Control control, Vector2 point, bool above)
    {
        const int gap = 8;
        control.ResetSize();
        Vector2 corner = point + new Vector2(-control.Size.X / 2, above ? -control.Size.Y : gap);
        control.Position = corner.Clamp(Vector2.Zero, GetViewport().GetVisibleRect().Size - control.Size).Round();
    }

    /// <summary>Mỗi món một dòng: biểu tượng, tên, lượng tồn. Thứ tự và màu giống các cột hàng trên nền kho.</summary>
    private void AddStorageRows(Control rows, Icons icons)
    {
        foreach (string item in _data.Mon.Values.Where(m => m.Loai is not (RuleIds.DoNhe or RuleIds.DoUot)).Select(m => m.Id))
        {
            rows.AddChild(icons.Small($"mon.{item}", 24));
            rows.AddChild(new Label { Text = _display.Chu[$"mon.{item}"], SizeFlagsHorizontal = Control.SizeFlags.ExpandFill });
            rows.AddChild(_amounts[item] = new Label { HorizontalAlignment = HorizontalAlignment.Right });
        }
    }
}
