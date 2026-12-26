using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Màn Tạo nhân vật, mục 6.3 của ART_UI_SPEC.md: bên trái là hình người đang chọn, bên phải là các lựa chọn. Bấm gì thì hình đổi ngay,
/// kể cả ba hình nhỏ đang bước đi. Mở lúc bắt đầu ván mới, và mở lại được từ bảng cài đặt. Đang mở thì giờ trong game dừng.
/// </summary>
public partial class LookPanel : Control
{
    private const string PreviewKey = "nguoi_choi.dang_chon";
    private const int PortraitScale = 18, SmallScale = 4, StepsPerSecond = 5, LabelWidth = 176, RowHeight = 72, Gap = 8;
    private static readonly Rect2 Left = new(96, 96, 720, 888), Right = new(848, 96, 976, 888);
    private static readonly Vector2 PortraitSize = new(552, 588), SmallSize = new(104, 132);

    /// <summary>Ba hình nhỏ: nhìn trước, nghiêng, sau.</summary>
    private static readonly Huong[] SmallViews = [Huong.Xuong, Huong.Phai, Huong.Len];

    private readonly List<(AtlasTexture Frame, Huong Facing, bool Walks)> _views = [];
    private readonly List<Action> _refresh = [];
    private GameData _data = null!;
    private DisplayData _display = null!;
    private Pictures _pictures = null!;
    private NhanVat _look = null!;
    private LineEdit _name = null!;
    private Button _done = null!;
    private Action<NhanVat>? _onDone;
    private bool _canCancel;
    private double _time;

    public void Setup(GameData data, DisplayData display, Pictures pictures)
    {
        (_data, _display, _pictures) = (data, display, pictures);
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        Hide();
        ColorRect shade = new() { Color = new Color("#2A1A12", 0.8f) };
        shade.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(shade);
        AddChild(Preview());
        AddChild(Options());
    }

    /// <param name="done">Chữ trên nút đồng ý.</param>
    /// <param name="canCancel">Esc thì đóng, giữ dáng cũ. Lúc vào ván mới thì không, vì phải trả lời xong mới chơi.</param>
    public void Open(NhanVat look, string done, bool canCancel, Action<NhanVat> onDone)
    {
        (_look, _onDone, _canCancel, _done.Text, _name.Text) = (look, onDone, canCancel, done, look.Ten);
        Show();
        ShowLook();
        _name.GrabFocus();
        _name.CaretColumn = _name.Text.Length;
    }

    public override void _Process(double delta)
    {
        if (!Visible) return;
        _time += delta;
        foreach ((AtlasTexture frame, Huong facing, bool walks) in _views)
            frame.Region = new Rect2((walks ? (int)(_time * StepsPerSecond) % 4 : 0) * StandingView.FrameWidth, StandingView.RowOf(facing) * StandingView.FrameHeight, StandingView.FrameWidth, StandingView.FrameHeight);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!Visible || @event is not InputEventKey { Pressed: true } key) return;
        // Mọi phím đều dừng ở đây, như ở bảng chọn.
        GetViewport().SetInputAsHandled();
        if (_canCancel && key.PhysicalKeycode == Key.Escape && !key.Echo) Hide();
    }

    private Control Preview()
    {
        VBoxContainer rows = new() { Alignment = BoxContainer.AlignmentMode.Center };
        rows.AddThemeConstantOverride("separation", 32);
        rows.AddChild(View(Huong.Xuong, walks: false, PortraitSize, PortraitScale));
        HBoxContainer small = new() { Alignment = BoxContainer.AlignmentMode.Center };
        small.AddThemeConstantOverride("separation", 32);
        foreach (Huong facing in SmallViews) small.AddChild(View(facing, walks: true, SmallSize, SmallScale));
        rows.AddChild(small);
        return Framed(rows, Left);
    }

    /// <summary>Một khung có hình người trên nền cỏ, phóng số nguyên lần cho mọi điểm ảnh to bằng nhau.</summary>
    private Control View(Huong facing, bool walks, Vector2 size, int scale)
    {
        ColorRect ground = new() { Color = new Color(_display.MauTam["co"]), CustomMinimumSize = size, SizeFlagsHorizontal = SizeFlags.ShrinkCenter };
        AtlasTexture frame = new();
        _views.Add((frame, facing, walks));
        Vector2 person = new Vector2(StandingView.FrameWidth, StandingView.FrameHeight) * scale;
        ground.AddChild(new TextureRect
        {
            Texture = frame, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, Size = person,
            Position = new Vector2(Mathf.Round((size.X - person.X) / 2), size.Y - person.Y - Mathf.Min(scale, (size.Y - person.Y) / 2)),
        });
        return ground;
    }

    private Control Options()
    {
        VBoxContainer rows = new();
        rows.AddThemeConstantOverride("separation", 24);
        Label title = new() { Text = _display.Chu["nhan_vat.tieu_de"], HorizontalAlignment = HorizontalAlignment.Center };
        title.AddThemeFontSizeOverride("font_size", 64);
        title.AddThemeColorOverride("font_color", new Color("#FFD65A"));
        rows.AddChild(title);

        _name = new LineEdit { MaxLength = _data.DangNguoi.TenDaiNhat, CustomMinimumSize = new Vector2(412, RowHeight), SelectAllOnFocus = true };
        _name.AddThemeFontSizeOverride("font_size", 34);
        _name.TextChanged += _ => ShowLook();
        _name.TextSubmitted += _ => Finish();
        rows.AddChild(Row("ten", _name));
        rows.AddChild(Row("guong_mat", Choices("guong_mat", _data.DangNguoi.GuongMat, () => _look.GuongMat, id => _look = _look with { GuongMat = id })));
        rows.AddChild(Row("kieu_toc", Choices("kieu_toc", _data.DangNguoi.KieuToc, () => _look.KieuToc, id => _look = _look with { KieuToc = id })));
        rows.AddChild(Row("mau_toc", Choices("mau_toc", _data.DangNguoi.MauToc, () => _look.MauToc, id => _look = _look with { MauToc = id }, colors: true)));
        rows.AddChild(Row("mau_ao", Choices("mau_ao", _data.DangNguoi.MauAo, () => _look.MauAo, id => _look = _look with { MauAo = id }, colors: true)));
        rows.AddChild(Row("non", Choices("nhan_vat", ["non_khong", "non_co"], () => _look.DoiNon ? "non_co" : "non_khong", id => _look = _look with { DoiNon = id == "non_co" })));

        HBoxContainer buttons = new() { Alignment = BoxContainer.AlignmentMode.Center, SizeFlagsVertical = SizeFlags.ExpandFill };
        buttons.AddThemeConstantOverride("separation", 24);
        Button random = new() { Text = _display.Chu["nut.ngau_nhien"], CustomMinimumSize = new Vector2(320, RowHeight), SizeFlagsVertical = SizeFlags.ShrinkEnd };
        random.Pressed += Randomize;
        _done = new Button { CustomMinimumSize = new Vector2(320, RowHeight), SizeFlagsVertical = SizeFlags.ShrinkEnd };
        _done.Pressed += Finish;
        buttons.AddChild(random);
        buttons.AddChild(_done);
        rows.AddChild(buttons);
        return Framed(rows, Right);
    }

    private Control Row(string key, Control content)
    {
        HBoxContainer row = new();
        row.AddThemeConstantOverride("separation", 16);
        row.AddChild(new Label { Text = _display.Chu[$"nhan_vat.{key}"], CustomMinimumSize = new Vector2(LabelWidth, 0) });
        row.AddChild(content);
        return row;
    }

    /// <summary>Một hàng nút, chọn đúng một. Hàng màu thì mỗi nút có thêm một vạch màu ở dưới.</summary>
    private Control Choices(string group, IReadOnlyList<string> ids, Func<string> chosen, Action<string> choose, bool colors = false)
    {
        HBoxContainer row = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        row.AddThemeConstantOverride("separation", Gap);
        foreach (string id in ids)
        {
            Button button = new() { ThemeTypeVariation = "Slot", ToggleMode = true, Text = _display.Chu[$"{group}.{id}"], CustomMinimumSize = new Vector2(0, RowHeight), SizeFlagsHorizontal = SizeFlags.ExpandFill };
            button.AddThemeFontSizeOverride("font_size", 24);
            button.Pressed += () =>
            {
                choose(id);
                ShowLook();
            };
            if (colors)
            {
                ColorRect swatch = new() { Color = new Color(_display.MauTam[$"{group}.{id}"]), MouseFilter = MouseFilterEnum.Ignore };
                swatch.SetAnchorsAndOffsetsPreset(LayoutPreset.BottomWide);
                (swatch.OffsetLeft, swatch.OffsetRight, swatch.OffsetTop, swatch.OffsetBottom) = (12, -12, -20, -10);
                button.AddThemeConstantOverride("outline_size", 0);
                button.AddChild(swatch);
            }
            _refresh.Add(() => button.SetPressedNoSignal(chosen() == id));
            row.AddChild(button);
        }
        return row;
    }

    private static Control Framed(Control content, Rect2 area)
    {
        PanelContainer panel = new() { Position = area.Position, Size = area.Size, CustomMinimumSize = area.Size };
        MarginContainer margin = new();
        foreach (string side in (string[])["margin_left", "margin_right", "margin_top", "margin_bottom"]) margin.AddThemeConstantOverride(side, 16);
        margin.AddChild(content);
        panel.AddChild(margin);
        return panel;
    }

    private void ShowLook()
    {
        foreach (Action refresh in _refresh) refresh();
        PlayerLook.Apply(_pictures, _display, _look, PreviewKey);
        foreach ((AtlasTexture frame, _, _) in _views) frame.Atlas = _pictures.Find(PreviewKey);
        _done.Disabled = !Named().FitsIn(_data.DangNguoi);
    }

    private NhanVat Named() => _look with { Ten = _name.Text.Trim() };

    /// <summary>Đổi mọi thứ trừ cái tên.</summary>
    private void Randomize()
    {
        static string Any(IReadOnlyList<string> options) => options[Random.Shared.Next(options.Count)];
        DangNguoi options = _data.DangNguoi;
        NhanVat before = _look;
        while (_look == before)
            _look = new NhanVat(_look.Ten, Any(options.GuongMat), Any(options.KieuToc), Any(options.MauToc), Any(options.MauAo), Random.Shared.Next(2) == 0);
        ShowLook();
    }

    private void Finish()
    {
        if (_done.Disabled) return;
        Hide();
        _onDone?.Invoke(Named());
    }
}
