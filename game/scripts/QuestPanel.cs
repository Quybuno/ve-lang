using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Sổ việc làng, phím J. Trang trái là việc của người chơi: các việc đầu tiên, sau đó là gợi ý hôm nay, lời nhờ ở quán và việc của làng. Trang
/// phải là chín việc chung, góp được ngay tại đây. Đang mở thì giờ trong game dừng.
/// </summary>
public partial class QuestPanel : Control
{
    private const int TitleSize = 48, HeadingSize = 34, SmallSize = 24, IconZoom = 2, ButtonHeight = 52, RoadHeight = 108;
    private static readonly Rect2 Frame = new(140, 84, 1640, 912);
    private static readonly Vector2 IconBox = new(112, 88);
    private static readonly Color Gold = new("#FFD65A"), Light = new("#FFF8E8"), Dim = new("#D9C7A6"), Good = new("#A6EC66"), Edge = new("#7A5534"),
        Day = new("#9CBC50"), Dusk = new("#DE9A72"), Shadow = new(0, 0, 0, 0.8f);

    private GameData _data = null!;
    private DisplayData _display = null!;
    private Icons _icons = null!;
    private ISimulation _sim = null!;
    private Func<ICommand, Result> _execute = null!;
    private VBoxContainer _road = null!, _left = null!, _right = null!;
    private ScrollContainer _rightScroll = null!;
    private Label _money = null!;
    private Button _close = null!;

    public void Setup(GameData data, DisplayData display, Icons icons, ISimulation sim, Func<ICommand, Result> execute)
    {
        (_data, _display, _icons, _sim, _execute) = (data, display, icons, sim, execute);
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        Hide();
        ColorRect shade = new() { Color = new Color("#2A1A12", 0.6f) };
        shade.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(shade);

        VBoxContainer rows = new();
        rows.AddThemeConstantOverride("separation", 16);
        HBoxContainer top = new();
        top.AddThemeConstantOverride("separation", 32);
        Label title = Line(_display.Chu["so.tieu_de"], Gold, TitleSize);
        title.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        top.AddChild(title);
        top.AddChild(_money = Line("", Light, HeadingSize));
        _money.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        _close = new Button { Text = _display.Chu["so.dong"] };
        _close.Pressed += Hide;
        top.AddChild(_close);
        rows.AddChild(top);
        rows.AddChild(_road = new VBoxContainer());

        HBoxContainer pages = new() { SizeFlagsVertical = SizeFlags.ExpandFill };
        pages.AddThemeConstantOverride("separation", 32);
        (ScrollContainer leftScroll, _left) = Page();
        (_rightScroll, _right) = Page();
        pages.AddChild(leftScroll);
        pages.AddChild(new ColorRect { Color = Edge, CustomMinimumSize = new Vector2(3, 0) });
        pages.AddChild(_rightScroll);
        rows.AddChild(pages);
        rows.AddChild(Line(_display.Chu["so.phim"], Dim));

        PanelContainer panel = new() { Position = Frame.Position, Size = Frame.Size, CustomMinimumSize = Frame.Size };
        MarginContainer margin = new();
        foreach (string side in (string[])["margin_left", "margin_right", "margin_top", "margin_bottom"]) margin.AddThemeConstantOverride(side, 16);
        margin.AddChild(rows);
        panel.AddChild(margin);
        AddChild(panel);
    }

    public void Open()
    {
        Show();
        _rightScroll.ScrollVertical = 0;
        Fill(focus: null);
    }

    /// <param name="focus">Nút vừa bấm, để góp tiếp mà không phải chọn lại. Null khi mới mở.</param>
    private void Fill(string? focus)
    {
        if (_sim.Quests is not { } book) return;
        _money.Text = _display.Text("so.xu", ("xu", _sim.State.Xu));
        Clear(_left);
        Clear(_right);
        Clear(_road);
        AddRoad();
        AddShift();
        if (book.First.Count > 0) AddFirstSteps(book);
        else
        {
            AddToday(book);
            AddRumours(book);
            AddVillage(book);
            AddRequests();
        }
        AddSkills();
        _right.AddChild(Line(_display.Chu["so.viec_chung"], Gold, HeadingSize));
        if (book.Projects.All(p => !p.IsOpen)) _right.AddChild(Line(_display.Chu["so.chua_co_viec_chung"], Light));
        // Việc góp được lên đầu, rồi tới chuyện đang nghe dở, món đã có xuống cuối. Món chưa mở thì thấy bóng, một câu gợi và cách mở: biết là
        // có, biết đi đâu, còn nó là gì thì nghe chuyện mới rõ.
        foreach (ProjectNow project in book.Projects.OrderBy(p => p.IsBuilt ? 3 : p.IsOpen ? 0 : p.PartsHeard > 0 ? 1 : 2)) _right.AddChild(ProjectRow(project));

        Button[] buttons = [.. _right.FindChildren("*", nameof(Button), owned: false).Cast<Button>()];
        (buttons.FirstOrDefault(b => focus != null && b.Name == focus) ?? buttons.FirstOrDefault() ?? _close).GrabFocus();
    }

    // ---- Con đường của làng ----

    /// <summary>
    /// Năm cấp của làng, bày ra từ ngày đầu như tòa nhà thấy từ xa: cấp chưa tới thì là bóng đen. Cấp kế và cấp cuối có một câu gợi và ghi rõ
    /// cần gì, còn lên tới nơi thì làng ra sao thì phải tự lên mới biết.
    /// </summary>
    private void AddRoad()
    {
        HBoxContainer steps = new();
        steps.AddThemeConstantOverride("separation", 0);
        for (int i = 0; i < _data.CapLang.Count; i++)
        {
            bool reached = i < _sim.Level;
            VBoxContainer step = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill };
            PanelContainer sky = new() { CustomMinimumSize = new Vector2(0, RoadHeight) };
            sky.AddThemeStyleboxOverride("panel", new StyleBoxFlat { BgColor = reached ? Day : Dusk });
            if (_data.CapLang[i].Hinh is { } sign && _icons.FinishedPicture(_data.CongTrinh[sign]) is { } picture)
                sky.AddChild(new TextureRect
                {
                    Texture = picture, SelfModulate = reached ? Colors.White : Shadow, StretchMode = TextureRect.StretchModeEnum.Keep,
                    SizeFlagsHorizontal = SizeFlags.ShrinkCenter, SizeFlagsVertical = SizeFlags.ShrinkEnd,
                });
            Label name = Line(_display.Chu[$"cap_lang.{_data.CapLang[i].Id}"], i == _sim.Level - 1 ? Gold : reached ? Good : Dim);
            name.HorizontalAlignment = HorizontalAlignment.Center;
            step.AddChild(sky);
            step.AddChild(name);
            steps.AddChild(step);
        }
        _road.AddChild(steps);
        if (_sim.NextLevel is not { } next) return;
        _road.AddChild(Line($"{Ahead("so.sap_toi", next.LevelId)}. {_display.Text("so.con_can", ("thieu", _display.LevelNeeds(next.Households, next.Buildings)))}", Light));
        CapLang last = _data.CapLang[^1];
        if (last.Id != next.LevelId) _road.AddChild(Line($"{Ahead("so.con_xa", last.Id)}. {_display.Text("so.can", ("thieu", _display.LevelNeeds(last.HoMoi, last.CongTrinh)))}", Dim));

        string Ahead(string key, string level) => _display.Text(key, ("ten", _display.Chu[$"cap_lang.{level}"]), ("goi", _display.Chu[$"cap_lang.{level}.goi"]));
    }

    // ---- Trang trái ----

    /// <summary>Buổi giúp đang dở, và thẻ công đang treo ở hiên.</summary>
    private void AddShift()
    {
        if (_sim.State.LangSong is not { } village) return;
        if (village.Buoi is { } doing && _data.DanLang[doing.Nguoi].Buoi is { } shift)
            _left.AddChild(Line(_display.Text("buoi.dang", ("ten", _display.Chu[$"dan_lang.{doing.Nguoi}"]), ("viec", _display.Chu[$"buoi.{doing.Nguoi}"]), ("xong", doing.Xong), ("can", shift.So)), Good));
        if (village.The.Count > 0)
            _left.AddChild(Line($"{_display.Chu["so.the"]}: {string.Join(", ", village.The.Select(t => t.So > 1 ? $"{_display.Chu[$"dan_lang.{t.Mon}"]} ×{t.So}" : _display.Chu[$"dan_lang.{t.Mon}"]))}", Light));
    }

    /// <summary>Tay nghề nói bằng chữ, không có số. Chưa thạo thì chỉ cách lên.</summary>
    private void AddSkills()
    {
        if (_data.CanBang.LangSong == null || _data.TayNghe.Count == 0) return;
        _left.AddChild(Line(_display.Chu["so.tay_nghe"], Gold, HeadingSize));
        foreach (TayNghe skill in _data.TayNghe.Values)
        {
            int level = Skills.LevelOf(_data, _sim.State.NguoiChoi, skill.Id);
            _left.AddChild(Line($"{_display.Chu[$"tay_nghe.{skill.Id}"]}: {_display.Chu[$"tay_nghe.bac.{level}"]}", level > 0 ? Good : Light));
            if (level >= skill.Bac.Count) continue;
            // Vạch đầy dần tới bậc kế, không hiện số.
            int from = level == 0 ? 0 : skill.Bac[level - 1];
            MarginContainer indent = new();
            indent.AddThemeConstantOverride("margin_left", 36);
            indent.AddChild(new ProgressBar
            {
                MinValue = from, MaxValue = skill.Bac[level], Value = Skills.Count(_sim.State.NguoiChoi, skill.Id), ShowPercentage = false, CustomMinimumSize = new Vector2(0, 10),
            });
            _left.AddChild(indent);
            _left.AddChild(Under(_display.Chu[$"tay_nghe.{skill.Id}.cach"], Dim));
        }
    }

    private void AddFirstSteps(QuestBook book)
    {
        _left.AddChild(Line(_display.Chu["so.dau_tien"], Gold, HeadingSize));
        // Chỉ nói rõ việc đang làm, và cho biết làm tới cuối thì được gì.
        foreach (QuestNow step in book.First.TakeWhile(q => q.IsDone)) _left.AddChild(Task($"nhiem_vu.{step.Def.Id}", step.Count, step.Def.Dich.Steps(), done: true, Good));
        if (book.Next is { } next)
        {
            _left.AddChild(Task($"nhiem_vu.{next.Def.Id}", next.Count, next.Def.Dich.Steps(), done: false, Light));
            _left.AddChild(Under(_display.Chu[$"nhiem_vu.{next.Def.Id}.cach"], Gold));
            _left.AddChild(Under(_display.Chu["so.con_nua"], Dim));
        }
        _left.AddChild(Under(_display.Chu["so.ghi_chu"], Dim));
    }

    private void AddToday(QuestBook book)
    {
        _left.AddChild(Line(_display.Chu["so.hom_nay"], Gold, HeadingSize));
        if (book.Today.Count == 0) _left.AddChild(Line(_display.Chu["so.mai_co"], Light));
        foreach (TaskNow task in book.Today)
        {
            _left.AddChild(Task($"viec_ngay.{task.Def.Id}", task.Count, task.Def.Dich.Steps(), task.IsDone, Light));
            if (!task.IsDone) _left.AddChild(Under($"{Person(task.Def.Nguoi)}: “{_display.Chu[$"viec_ngay.{task.Def.Id}.noi"]}”", Dim));
        }
        if (book.Today.Count > 0) _left.AddChild(Under(_display.Chu["so.ghi_chu"], Dim));
    }

    private void AddRequests()
    {
        if (_sim.Requests.Count == 0) return;
        _left.AddChild(Line(_display.Chu["so.loi_nho"], Gold, HeadingSize));
        foreach (LoiNho request in _sim.Requests)
            _left.AddChild(Marked("•", $"{Person(request.Nguoi)}: {_display.Goods(request.Mon)}", _display.Chu[request.Mon.All(m => _sim.InStock(m.Key) >= m.Value) ? "loi_nho.du" : "loi_nho.thieu"], Light));
    }

    private void AddVillage(QuestBook book)
    {
        _left.AddChild(Line(_display.Chu["so.cua_lang"], Gold, HeadingSize));
        QuestNow[] left = [.. book.Village.Where(q => !q.IsDone)];
        if (left.Length == 0) _left.AddChild(Line(_display.Chu["so.xong_het"], Good));
        foreach (QuestNow quest in left)
        {
            _left.AddChild(Task($"nhiem_vu.{quest.Def.Id}", quest.Count, quest.Def.Dich.Steps(), false, Light));
            if (RewardOf(quest.Def) is { Length: > 0 } reward) _left.AddChild(Under(reward, Dim));
        }
        if (book.Village.Count > left.Length) _left.AddChild(Under(_display.Text("so.da_xong", ("so", book.Village.Count - left.Length)), Good));
    }

    private string RewardOf(NhiemVu quest) => string.Join(". ", new[]
    {
        quest.Thuong is { } goods ? _display.Text("so.thuong", ("mon", _display.Goods(goods))) : "",
        quest.Nguoi is { } person ? _display.Text("so.than", ("ten", Person(person))) : "",
    }.Where(part => part != ""));

    /// <summary>Lời đồn chỉ có câu nói. Không ghi đích, không ghi đếm: tự thử ra mới vui.</summary>
    private void AddRumours(QuestBook book)
    {
        if (book.Rumours.Count == 0) return;
        _left.AddChild(Line(_display.Chu["so.nghe_don"], Gold, HeadingSize));
        foreach (NhiemVu rumour in book.Rumours) _left.AddChild(Marked("?", $"{Person(rumour.Don!)}: “{_display.Chu[$"nhiem_vu.{rumour.Id}.don"]}”", "", Light));
    }

    private Control Task(string key, int count, int all, bool done, Color color) =>
        Marked(done ? "✓" : "•", _display.Chu[key], done || all == 1 ? "" : $"{count}/{all}", done ? Good : color);

    // ---- Trang phải ----

    private Control ProjectRow(ProjectNow project)
    {
        string id = project.Def.Id;
        HBoxContainer row = new();
        row.AddThemeConstantOverride("separation", 20);
        Control icon = IconOf(_data.CongTrinh[id]);
        if (project.IsOpen) row.AddChild(icon);
        else
        {
            // Chưa nghe hết chuyện thì chỉ thấy bóng.
            icon.Modulate = Shadow;
            PanelContainer sky = new() { SizeFlagsVertical = SizeFlags.ShrinkCenter };
            sky.AddThemeStyleboxOverride("panel", new StyleBoxFlat { BgColor = Dusk });
            sky.AddChild(icon);
            row.AddChild(sky);
        }
        VBoxContainer words = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ShrinkCenter };
        words.AddThemeConstantOverride("separation", 4);
        row.AddChild(words);
        if (!project.IsOpen)
        {
            words.AddChild(Line(_display.Chu[$"viec_chung.{id}.goi"], Light));
            words.AddChild(Line(_display.Chu[project.CanHear ? $"viec_chung.{id}.mo" : "so.chua_ve"], Dim));
            if (project.PartsHeard > 0) words.AddChild(Line(_display.Text("so.nghe_duoc", ("so", project.PartsHeard), ("tong", _data.MachChuyen[project.Def.Mach].Ky.Count)), Good));
            return row;
        }
        words.AddChild(Line(_display.Chu[$"{(project.IsBuilt ? "cong_trinh" : "viec_chung")}.{id}"], project.IsBuilt ? Good : Light, 28));
        words.AddChild(Line(_display.Chu[$"mo_ta.{id}"], Dim));
        if (project.IsBuilt) return row;
        if (project.Missing.Count == 0)
        {
            words.AddChild(Line(_display.Chu["so.gop_du"], Good));
            return row;
        }
        words.AddChild(Line(_display.Text("so.con_thieu", ("mon", _display.GoodsOrMoney(project.Missing))), Light));
        if (project.Offers.Count == 0) return row;
        HFlowContainer buttons = new();
        buttons.AddThemeConstantOverride("h_separation", 12);
        foreach ((string item, int amount) in project.Offers)
        {
            Button give = new() { Name = $"{id}_{item}", Text = _display.Text("so.gop", ("mon", _display.GoodsOrMoney(new Dictionary<string, int> { [item] = amount }))), CustomMinimumSize = new Vector2(0, ButtonHeight) };
            give.AddThemeFontSizeOverride("font_size", SmallSize);
            string name = give.Name;
            give.Pressed += () =>
            {
                _execute(new Contribute(id, item));
                Callable.From(() => Fill(name)).CallDeferred();   // nút này đang phát tín hiệu, chưa bỏ đi được
            };
            buttons.AddChild(give);
        }
        words.AddChild(buttons);
        return row;
    }

    private Control IconOf(CongTrinh def)
    {
        CenterContainer box = new() { CustomMinimumSize = IconBox, SizeFlagsVertical = SizeFlags.ShrinkCenter };
        box.AddChild(_icons.FinishedPicture(def) is { } picture
            ? new TextureRect { Texture = picture, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, CustomMinimumSize = picture.GetSize() * IconZoom }
            : new ColorRect { Color = new Color(_display.MauTam[def.Id]), CustomMinimumSize = new Vector2(def.KichThuoc.Cols, def.KichThuoc.Rows) * WorldView.TilePx * IconZoom });
        return box;
    }

    // ---- Ghép dòng ----

    private string Person(string id) => _display.Chu[$"dan_lang.{id}"];

    private static (ScrollContainer, VBoxContainer) Page()
    {
        ScrollContainer scroll = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill, HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled, FollowFocus = true };
        VBoxContainer rows = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        rows.AddThemeConstantOverride("separation", 10);
        MarginContainer margin = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        margin.AddThemeConstantOverride("margin_right", 20);   // chừa chỗ cho thanh cuộn
        margin.AddChild(rows);
        scroll.AddChild(margin);
        return (scroll, rows);
    }

    private static void Clear(Control rows)
    {
        foreach (Node old in rows.GetChildren())
        {
            rows.RemoveChild(old);
            old.QueueFree();
        }
    }

    private static Label Line(string text, Color color, int size = SmallSize)
    {
        Label label = new() { Text = text, AutowrapMode = size == SmallSize ? TextServer.AutowrapMode.WordSmart : TextServer.AutowrapMode.Off };
        label.AddThemeColorOverride("font_color", color);
        label.AddThemeFontSizeOverride("font_size", size);
        return label;
    }

    /// <summary>Một việc: dấu, tên, và được mấy phần ở bên phải.</summary>
    private static Control Marked(string mark, string text, string detail, Color color)
    {
        HBoxContainer row = new();
        row.AddThemeConstantOverride("separation", 12);
        Label sign = Line(mark, color, 28), name = Line(text, color), end = Line(detail, color, 28);
        sign.CustomMinimumSize = new Vector2(24, 0);
        name.AddThemeFontSizeOverride("font_size", 28);
        name.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        row.AddChild(sign);
        row.AddChild(name);
        row.AddChild(end);
        return row;
    }

    /// <summary>Dòng nhỏ thụt vào dưới tên việc.</summary>
    private static Control Under(string text, Color color)
    {
        MarginContainer margin = new();
        margin.AddThemeConstantOverride("margin_left", 36);
        margin.AddChild(Line(text, color));
        return margin;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!Visible || @event is not InputEventKey { Pressed: true } key) return;
        // Mọi phím đều dừng ở đây, như ở bảng chọn.
        GetViewport().SetInputAsHandled();
        if (!key.Echo && key.PhysicalKeycode is Key.Escape or Key.J) Hide();
    }
}
