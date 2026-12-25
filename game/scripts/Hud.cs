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
    private const double MessageSeconds = 2, NewsSeconds = 6;
    private const int HelpGap = 12;

    private readonly Dictionary<string, Label> _amounts = [];
    private readonly Queue<string> _waitingNews = [];
    private GameData _data = null!;
    private DisplayData _display = null!;
    private ISimulation? _sim;
    private PlayerView _player = null!;
    private Label _clock = null!, _day = null!, _money = null!, _storageName = null!, _storageRoom = null!, _hand = null!, _actionName = null!, _message = null!, _goal = null!, _news = null!, _question = null!;
    private Control _storage = null!, _action = null!, _ask = null!, _goalPanel = null!, _newsPanel = null!;
    private BuildPanel _build = null!;
    private BagBar _bag = null!;
    private ChoicePanel _choice = null!;
    private Label _help = null!;
    private Button _yes = null!, _no = null!;
    private Action? _onYes;
    private double _messageLeft, _newsLeft;

    /// <summary>Đang chờ trả lời. Trong lúc này giờ trong game dừng.</summary>
    public bool Asking => _ask.Visible;

    public override void _Ready()
    {
        _clock = GetNode<Label>("Top/Clock/Label");
        _day = GetNode<Label>("Top/Day/Label");
        _money = GetNode<Label>("Top/Money/Label");
        _storage = GetNode<Control>("Storage");
        _storageName = GetNode<Label>("Storage/Rows/Title/Name");
        _storageRoom = GetNode<Label>("Storage/Rows/Title/Room");
        _hand = GetNode<Label>("Hand");
        _action = GetNode<Control>("Action");
        _actionName = GetNode<Label>("Action/Label");
        _message = GetNode<Label>("Action/Message");
        _goalPanel = GetNode<Control>("Top/Goal");
        _goal = GetNode<Label>("Top/Goal/Label");
        _newsPanel = GetNode<Control>("News");
        _news = GetNode<Label>("News/Label");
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

    public void Setup(GameData data, DisplayData display, ISimulation sim, PlayerView player)
    {
        (_data, _display, _sim, _player) = (data, display, sim, player);
        _no.Text = display.Chu["nut.thoi"];
        AddStorageRows(GetNode<Control>("Storage/Rows/Items"));
        OnChanged();
        Show();
    }

    /// <summary>Gọi khi hàng trong kho, hàng trên tay hoặc công trình có thể đã thay đổi.</summary>
    public void OnChanged()
    {
        _goal.Text = GoalText();
        _money.Text = _display.Text("hud.xu", ("xu", _sim!.State.Xu));
        TrangThaiCongTrinh? storage = Buildings().FirstOrDefault(c => c.Ton != null);
        _storage.Visible = storage != null;
        if (storage != null)
        {
            _storageName.Text = _display.Chu[$"cong_trinh.{storage.Loai}"];
            _storageRoom.Text = $"{storage.Ton!.Values.Sum()}/{_data.CongTrinh[storage.Loai].Kho!.SucChua}";
            // Món nào hết thì ẩn cả dòng, để bảng ngắn và chỉ nói điều đang có.
            foreach ((string item, Label amount) in _amounts)
            {
                int left = storage.Ton.GetValueOrDefault(item);
                amount.Text = left.ToString();
                for (int i = amount.GetIndex() - 2; i <= amount.GetIndex(); i++) amount.GetParent().GetChild<Control>(i).Visible = left > 0;
            }
        }

        SoHang? hand = _sim.State.NguoiChoi.Tay;
        if (hand != null) _hand.Text = $"{_display.Chu[$"mon.{hand.Mon}"]} {hand.So}";
        _bag.ShowBag(_sim.State.NguoiChoi.Tui, _sim.State.NguoiChoi.DangChon);
    }

    /// <summary>Nhà cửa của cả làng, vì đứng ở vùng nào cũng cần biết kho còn gì.</summary>
    private IEnumerable<TrangThaiCongTrinh> Buildings() =>
        _sim!.State.Vung.Where(v => v.LangId == _sim.Region.LangId).SelectMany(v => v.CongTrinh);

    /// <summary>Nhắc cách đón hộ đầu tiên: gom hàng, đặt nhà, chờ nhà cao dần. Có nhà rồi thì thôi, chữ rỗng.</summary>
    private string GoalText()
    {
        string? house = _data.CanBang.DungDuoc.FirstOrDefault(id => _data.CongTrinh[id].Nguoi != null);
        if (house == null) return "";
        (string, object) name = ("ten", _display.Chu[$"cong_trinh.{house}"]);
        if (Buildings().FirstOrDefault(c => c.Loai == house) is { } built)
            return _data.CongTrinh[house].IsFinished(built.DemDaQua) ? "" : _display.Text("muc_tieu.cho_nha", name);
        IReadOnlyDictionary<string, int> missing = _sim!.Missing(house);
        return missing.Count == 0
            ? _display.Text("muc_tieu.dat_nha", name)
            : _display.Text("muc_tieu.gom_hang", name, ("mon", _display.Goods(missing)));
    }

    /// <summary>Báo vì sao không làm được. Mã không có trong bảng chữ thì không cần báo.</summary>
    public void ShowResult(Result result)
    {
        if (_display.Chu.TryGetValue($"loi.{result}", out string? text)) (_message.Text, _messageLeft) = (text, MessageSeconds);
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

    /// <summary>Báo có hộ vừa dọn về.</summary>
    public void ShowArrival(string villagerId) =>
        ShowNews(_display.Text("tin.dan_ve", ("ten", _display.Chu[$"dan_lang.{villagerId}"])));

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
        _day.Text = _display.Text(_sim.IsRaining ? "hud.ngay_mua" : "hud.ngay", ("ngay", _sim.State.Ngay));

        _newsLeft -= delta;
        if (_newsLeft <= 0 && _waitingNews.TryDequeue(out string? news)) (_news.Text, _newsLeft) = (news, NewsSeconds);
        _newsPanel.Visible = _newsLeft > 0;
        // Cùng hàng với giờ và ngày để không che cây cối. Tin mới cần chỗ thì nhường.
        _goalPanel.Visible = _goal.Text != "" && !_build.Visible && !_newsPanel.Visible;

        // Nhắc phím nằm sát đáy màn hình, hoặc ngay trên thanh công trình khi đang dựng nhà.
        bool building = _build.Visible;
        _help.Text = _display.Chu[building ? "hud.phim_dung" : "hud.phim"];
        _help.OffsetTop = _help.OffsetBottom = building ? -_build.CoveredHeight - HelpGap : -HelpGap;

        _hand.Visible = _sim.State.NguoiChoi.Tay != null && !building;
        if (_hand.Visible) Place(_hand, _player.AboveHand, above: true);

        // Lời báo chỉ hiện khi phím E không làm được gì, nên dùng chung một khung với tên việc.
        _messageLeft -= delta;
        _bag.Visible = !building;
        bool canWork = !Asking && !building && !_choice.Visible;
        Hint? hint = canWork ? _sim.PeekInteract() : null;
        _action.Visible = hint != null || (_messageLeft > 0 && canWork);
        if (!_action.Visible) return;
        _actionName.Visible = hint != null;
        _message.Visible = hint == null;
        if (hint is { } h) _actionName.Text = $"E: {_display.Action(h, _data, _sim.Map)}";

        // Ngay dưới ô được tác động, và không bao giờ che người chơi hay công trình phía trên.
        Tile player = new(Mathf.FloorToInt(_sim.State.NguoiChoi.X), Mathf.FloorToInt(_sim.State.NguoiChoi.Y));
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

    /// <summary>Mỗi món một dòng: ô màu, tên, lượng tồn. Thứ tự và màu giống các cột hàng trên nền kho.</summary>
    private void AddStorageRows(Control rows)
    {
        foreach (string item in _data.Mon.Values.Where(m => m.Loai != RuleIds.DoNhe).Select(m => m.Id))
        {
            rows.AddChild(new ColorRect
            {
                Color = new Color(_display.MauTam[$"mon.{item}"]),
                CustomMinimumSize = new Vector2(24, 24),
                SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            });
            rows.AddChild(new Label { Text = _display.Chu[$"mon.{item}"], SizeFlagsHorizontal = Control.SizeFlags.ExpandFill });
            rows.AddChild(_amounts[item] = new Label { HorizontalAlignment = HorizontalAlignment.Right });
        }
    }
}
