using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Màn dựng nhà: bóng công trình đi theo chuột hoặc phím, đặt xuống, nhấc nhà đã đặt lên để dời.
/// Đang mở thì giờ trong game dừng. Được hay không là do lõi trả lời.
/// </summary>
public partial class BuildView : Node2D
{
    // Màu của bóng và lưới, mục 6.5 của ART_UI_SPEC.md.
    private static readonly Color
        GoodTile = new(150 / 255f, 240 / 255f, 90 / 255f, 0.38f), GoodEdge = new("#EBFFB8"),
        BadTile = new(226 / 255f, 69 / 255f, 46 / 255f, 0.34f), BadEdge = new("#FFB59A"),
        GridLine = new(1, 1, 1, 0.16f);

    private const double CameraSeconds = 0.25;

    /// <summary>
    /// Tầm đặt quanh chỗ người chơi đứng, tính bằng ô. Vừa trong khung màn hình ở ×3 (40 × 22.5 ô, trừ thanh công trình),
    /// nên camera đứng yên theo người chơi mà ô nào trong tầm cũng thấy và bấm được, dù bản đồ rộng bao nhiêu.
    /// </summary>
    private const int ReachX = 16, ReachUp = 8, ReachDown = 6;

    private GameData _data = null!;
    private DisplayData _display = null!;
    private ISimulation? _sim;
    private Pictures _pictures = null!;
    private StandingView _standing = null!;
    private BuildPanel _panel = null!;
    private Func<ICommand, Result> _execute = null!;
    private PlayerView _player = null!;
    private Camera2D _camera = null!;

    private string _defId = "";
    private TrangThaiCongTrinh? _moving;
    private bool _turned;   // cái đang dời sẽ đặt xuống theo hướng kia
    private Tile _pointer, _grab;
    private bool _justPlaced;
    private float _open;
    private Tile _center;

    // Thứ đang hiện: nền của bóng, hoặc của căn nhà mà con trỏ đang chỉ và có thể nhấc lên.
    private CongTrinh? _shown;
    private int _shownNights;
    private Tile _shownAt;
    private bool _good, _locked;
    private string _status = "";

    public bool Active => Visible;

    /// <param name="execute">Gửi lệnh vào lõi rồi báo cho các phần hình khác.</param>
    public void Setup(GameData data, DisplayData display, Pictures pictures, ISimulation sim, StandingView standing, PlayerView player, BuildPanel panel, Func<ICommand, Result> execute)
    {
        (_data, _display, _pictures, _sim, _standing, _player, _panel, _execute) = (data, display, pictures, sim, standing, player, panel, execute);
        _camera = player.GetNode<Camera2D>("Camera");
        panel.Picked += Pick;
    }

    public void Open()
    {
        Tile feet = new(Mathf.FloorToInt(_sim!.State.NguoiChoi.X), Mathf.FloorToInt(_sim.State.NguoiChoi.Y));
        Visible = _panel.Visible = true;
        _panel.Use(_sim.Map.IsIndoors && _data.CanBang.NhaMinh?.Do is { } furniture ? furniture : _data.CanBang.DungDuoc);
        _panel.ShowLevel(_sim.Level);
        _center = feet;
        Pick(Math.Max(0, _panel.List.ToList().IndexOf(_standing.Wanted!.Viewed ?? "")));
        // Bóng bắt đầu với cửa ở ngay chân người chơi, để người dùng phím không phải tìm.
        CongTrinh picked = _data.CongTrinh[_defId];
        Tile corner = picked.Rao ? new Tile(picked.KichThuoc.Cols / 2, picked.KichThuoc.Rows) : picked.AccessAt(new Tile(0, 0));
        PointAt(new Tile(feet.X - corner.X + _grab.X, feet.Y - corner.Y + _grab.Y));
    }

    /// <summary>Mở màn dựng nhà với sẵn một công trình trong tay.</summary>
    public void Open(string defId)
    {
        _standing.Wanted!.Viewed = defId;
        Open();
    }

    public void Close()
    {
        PutDown();
        Visible = _panel.Visible = false;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!Active) return;
        switch (@event)
        {
            case InputEventMouseMotion motion when (motion.ButtonMask & MouseButtonMask.Left) != 0 && _moving == null && _data.CongTrinh[_defId].KichThuoc == new TileSize(1, 1):
                PaveTo(TileUnder(@event));
                break;
            case InputEventMouseMotion:
                PointAt(TileUnder(@event));
                break;
            case InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left }:
                PointAt(TileUnder(@event));
                Confirm();
                break;
            case InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Right }:
                PointAt(TileUnder(@event));
                Turn();
                break;
            case InputEventKey { Pressed: true } key when HandleKey(key):
                GetViewport().SetInputAsHandled();
                break;
        }
    }

    private bool HandleKey(InputEventKey key)
    {
        switch (key.PhysicalKeycode)
        {
            case Key.A or Key.Left: PointAt(_pointer with { X = _pointer.X - 1 }); return true;
            case Key.D or Key.Right: PointAt(_pointer with { X = _pointer.X + 1 }); return true;
            case Key.W or Key.Up: PointAt(_pointer with { Y = _pointer.Y - 1 }); return true;
            case Key.S or Key.Down: PointAt(_pointer with { Y = _pointer.Y + 1 }); return true;
            case Key.Enter or Key.KpEnter when !key.Echo: Confirm(); return true;
            case Key.Escape when !key.Echo:
                if (_moving != null) PutDown();
                else Close();
                return true;
            case Key.X when !key.Echo: Turn(); return true;
            case Key.H when !key.Echo:
                Close();
                _panel.AskHome();
                return true;
            case Key.Q when !key.Echo: _panel.TurnPage(-1); return true;
            case Key.E when !key.Echo: _panel.TurnPage(1); return true;
            case >= Key.Key1 and < Key.Key1 + BuildPanel.Slots when !key.Echo && _panel.IndexAt((int)(key.PhysicalKeycode - Key.Key1)) is { } index:
                Pick(index);
                return true;
            default: return false;
        }
    }

    /// <summary>Chọn một công trình trên thanh. Đang cầm nhà để dời thì trả nó về chỗ cũ.</summary>
    private void Pick(int index)
    {
        _defId = _panel.List[index];
        _panel.Select(index);
        _standing.Wanted!.Viewed = _defId;
        PutDown();
        // Cầu chỉ có một chỗ bắc được, nên đưa bóng tới đó luôn.
        if (_data.CongTrinh[_defId].BacCau && _data.BridgeSpot(_sim!.Region.BanDo, _defId) is { } spot) PointAt(new Tile(spot.X + _grab.X, spot.Y + _grab.Y));
    }

    private void PutDown()
    {
        _moving = null;
        _turned = false;
        TileSize size = _data.CongTrinh[_defId].KichThuoc;
        _grab = new Tile(size.Cols / 2, size.Rows / 2);
        _justPlaced = false;
        Refresh();
    }

    /// <summary>Công trình đang ở trong tay: cái đang dời, không thì cái đang chọn trên thanh.</summary>
    private string HeldId => _moving == null ? _defId : _turned ? _data.CongTrinh[_moving.Loai].Xoay! : _moving.Loai;

    /// <summary>Xoay thứ đang cầm. Đang chỉ vào cái đã đặt thì nhấc nó lên rồi xoay, trừ cái vừa đặt xong.</summary>
    private void Turn()
    {
        if (_moving == null && !_justPlaced && MovableUnderPointer() is { } under)
        {
            if (_data.CongTrinh[under.Loai].Xoay == null) return;
            _moving = under;
        }
        if (_data.CongTrinh[HeldId].Xoay is not { } other) return;
        if (_moving == null) _defId = other;
        else _turned = !_turned;
        TileSize size = _data.CongTrinh[HeldId].KichThuoc;
        _grab = new Tile(size.Cols / 2, size.Rows / 2);
        _justPlaced = false;
        Refresh();
    }

    private void PointAt(Tile t)
    {
        Rect2I reach = Reach();
        t = new Tile(Mathf.Clamp(t.X, reach.Position.X, reach.End.X - 1), Mathf.Clamp(t.Y, reach.Position.Y, reach.End.Y - 1));
        if (t == _pointer) return;
        _pointer = t;
        _justPlaced = false; // vừa đặt xong thì bóng ẩn tới lần di chuyển này
        Refresh();
    }

    /// <summary>Các ô đặt được: quanh chỗ người chơi đứng, và nằm trong bản đồ.</summary>
    private Rect2I Reach()
    {
        int left = Math.Max(0, _center.X - ReachX), top = Math.Max(0, _center.Y - ReachUp);
        int right = Math.Min(_sim!.Map.Cols, _center.X + ReachX + 1), bottom = Math.Min(_sim.Map.Rows, _center.Y + ReachDown + 1);
        return new Rect2I(left, top, right - left, bottom - top);
    }

    /// <summary>Đặt, thả nhà đang dời, hoặc nhấc căn nhà dưới con trỏ lên.</summary>
    private void Confirm()
    {
        if (_justPlaced)
        {
            _justPlaced = false;
            Refresh();
        }
        else if (_moving == null && MovableUnderPointer() is { } building)
        {
            _moving = building;
            _grab = new Tile(_pointer.X - building.O.X, _pointer.Y - building.O.Y);
            Refresh();
        }
        else if (_execute(GhostCommand()) == Result.OK)
        {
            if (_moving == null) _standing.Wanted!.Viewed = null;
            PutDown();
            _justPlaced = true;
            Refresh();
        }
    }

    /// <summary>Giữ chuột rê đi thì đặt liền một mạch, như đường gạch, mương. Chuột đi nhanh cũng không sót ô nào.</summary>
    private void PaveTo(Tile goal)
    {
        while (_pointer != goal)
        {
            Tile before = _pointer;
            int dx = goal.X - _pointer.X, dy = goal.Y - _pointer.Y;
            PointAt(Math.Abs(dx) >= Math.Abs(dy) ? _pointer with { X = _pointer.X + Math.Sign(dx) } : _pointer with { Y = _pointer.Y + Math.Sign(dy) });
            if (_pointer == before) return;   // ra tới mép bản đồ
            if (MovableUnderPointer() == null && _sim!.Check(GhostCommand()) == Result.OK) Confirm();
        }
    }

    private TrangThaiCongTrinh? MovableUnderPointer() =>
        _sim!.Map.BuildingOn(_pointer) is { } building && _data.CanMove(building.Loai) ? building : null;

    private ICommand GhostCommand()
    {
        Tile origin = new(_pointer.X - _grab.X, _pointer.Y - _grab.Y);
        return _moving == null ? new PlaceBuilding(_defId, origin) : new MoveBuilding(_moving.Id, origin, _turned);
    }

    /// <summary>Tính lại thứ đang hiện, sau khi con trỏ, công trình đang cầm hoặc kho thay đổi.</summary>
    private void Refresh()
    {
        _standing.LiftedId = _moving?.Id;
        QueueRedraw();
        _shown = null;
        _locked = false;
        _panel.HideInfo();
        if (!Active || _justPlaced) return;

        if (_moving == null && MovableUnderPointer() is { } building)
        {
            (_shown, _shownNights, _shownAt, _good) = (_data.CongTrinh[building.Loai], building.DemDaQua, building.O, true);
            _status = _display.Text("dung.doi");
        }
        else
        {
            _shown = _data.CongTrinh[HeldId];
            _shownNights = _moving?.DemDaQua ?? _shown.SoDem;
            _shownAt = new Tile(_pointer.X - _grab.X, _pointer.Y - _grab.Y);
            Result result = _sim!.Check(GhostCommand());
            _good = result == Result.OK;
            _locked = _moving == null && _shown.CapLang > _sim.Level;
            _status = _locked ? _display.HowToUnlock(_shown, _data, _sim)
                : result != Result.OK ? _display.Text($"loi.{result}", ("mon", _display.Goods(_sim.Missing(_shown.Id))), ("ten", _display.Chu[$"cap_lang.{_data.CapLang[_shown.CapLang - 1].Id}"])) + SourcesText(result)
                : _moving != null ? _display.Text("dung.doi")
                : _sim.NightsToBuild(_shown.Id) is var nights && nights < _shown.SoDem ? _display.Text("dung.so_dem_giup", ("dem", nights))
                : nights == 0 ? _display.Text("dung.so_dem_ngay")
                : _display.Text("dung.so_dem", ("dem", nights));
        }
        if (_shown.Xoay != null && !_locked) _status += "\n" + _display.Text("dung.xoay");
        PlaceInfo();
    }

    /// <summary>Kho thiếu gì thì nói luôn kiếm ở đâu, mỗi món một dòng.</summary>
    private string SourcesText(Result result) =>
        result == Result.THIEU_VAT_LIEU ? string.Concat(_sim!.Missing(_shown!.Id).Keys.Select(item => "\n" + _display.Chu[$"nguon.{item}"])) : "";

    private void PlaceInfo() => _panel.ShowInfo(_shown!, _status, _good, _locked, GetViewport().GetCanvasTransform() * WorldView.GroundRect(_shown!, _shownAt));

    public override void _Process(double delta)
    {
        if (_sim == null || (!Active && _open == 0)) return;
        MoveCamera((float)delta);
        if (_shown != null && Active) PlaceInfo();
    }

    /// <summary>
    /// Đang dựng nhà thì camera vẫn ở chỗ người chơi, chỉ xuống thấp thêm nửa thanh công trình để người chơi nằm giữa phần màn hình
    /// không bị thanh che. Không chạy theo con trỏ: bản đồ rộng thì con trỏ nhích một chút đã đi rất xa.
    /// </summary>
    private void MoveCamera(float delta)
    {
        _open = Mathf.MoveToward(_open, Active ? 1 : 0, delta / (float)CameraSeconds);
        float covered = _panel.CoveredHeight / _camera.Zoom.Y;
        _camera.LimitBottom = Mathf.RoundToInt(_sim!.Map.Rows * WorldView.TilePx + covered * _open);
        // Làm tròn về điểm ảnh màn hình, để hình pixel không rung khi camera dừng ở nửa điểm.
        _camera.GlobalPosition = _player.Snap(_player.GlobalPosition + new Vector2(0, covered / 2 * _open));
    }

    public override void _Draw()
    {
        if (_sim == null) return;
        DrawGrid();
        bool well = _shown?.Nuoc != null;
        foreach (TrangThaiCongTrinh c in _sim.Region.CongTrinh)
            if (c != _moving) DrawRange(_data.CongTrinh[c.Loai], c.O, well);
        if (_shown == null) return;
        DrawRange(_shown, _shownAt, well);
        DrawPilesInReach(_shown, _shownAt);

        Rect2 ground = WorldView.GroundRect(_shown, _shownAt);
        Color edge = _good ? GoodEdge : BadEdge;
        Color tint = new(_display.MauTam[_good ? "bong_duoc" : "bong_hong"]);
        Texture2D? picture = _pictures.Find($"{_shown.Id}.{_shown.Hinh[_shownNights]}");
        if (picture == null || Pictures.IsJoined(picture)) DrawRect(ground, new Color(tint, 0.45f));
        else Pictures.DrawStanding(this, picture, new Vector2(ground.GetCenter().X, ground.End.Y), new Color(_locked ? BuildPanel.Silhouette : tint, 0.8f));
        foreach (Tile t in _shown.FootprintAt(_shownAt).Union(_shown.Rao ? [] : [_shown.AccessAt(_shownAt)]))
        {
            Rect2 cell = new(t.X * WorldView.TilePx, t.Y * WorldView.TilePx, WorldView.TilePx, WorldView.TilePx);
            DrawRect(cell, _good ? GoodTile : BadTile);
            DrawRect(cell.Grow(-0.5f), new Color(edge, 0.5f), filled: false, width: 1);
        }
        if (picture == null && _shown.Cua != null) DrawRect(StandingView.DoorRect(_shown, _shownAt), new Color(_display.MauTam["cua"]));
        DrawRect(ground.Grow(-0.5f), edge, filled: false, width: 1);
    }

    /// <summary>Vòng tầm của kho; riêng khi đang cầm giếng thì là vòng tầm nước.</summary>
    private void DrawRange(CongTrinh def, Tile origin, bool well)
    {
        if ((well ? def.Nuoc?.Tam : def.Kho?.Tam) is { } range)
            DrawArc(WorldView.GroundRect(def, origin).GetCenter(), (float)range * WorldView.TilePx, 0, Mathf.Tau, 96, new Color(_display.MauTam["tam_kho"]), 1);
    }

    /// <summary>Đang cầm kho thì tô những đống hàng mà từ chỗ này dân sẽ gánh về được.</summary>
    private void DrawPilesInReach(CongTrinh def, Tile origin)
    {
        if (def.Kho is not { } storage) return;
        Color color = new(_display.MauTam["tam_kho"]);
        foreach (Tile t in _sim!.Region.Dong.Where(d => storage.Loai.Contains(_data.Mon[d.Mon].Loai) && def.Reaches(origin, d.O, storage.Tam)).Select(d => d.O).Distinct())
        {
            DrawRect(WorldView.TileRect(t), new Color(color, 0.35f));
            DrawRect(WorldView.TileRect(t).Grow(-0.5f), color, filled: false, width: 1);
        }
    }

    /// <summary>Kẻ ô trên mọi nền dựng được công trình đang cầm.</summary>
    private void DrawGrid()
    {
        Rect2I reach = Reach();
        // Một lần vẽ cho cả lưới, và chỉ trong tầm đặt: vẽ từng ô cho cả bản đồ rộng thì mỗi lần con trỏ nhích là hàng nghìn lệnh vẽ.
        List<Vector2> lines = [];
        for (int y = reach.Position.Y; y < reach.End.Y; y++)
            for (int x = reach.Position.X; x < reach.End.X; x++)
                if (_sim!.Map.GroundAt(new Tile(x, y)) is var ground && (_shown?.FitsOn(ground) ?? ground.Xay))
                {
                    Vector2 corner = new(x * WorldView.TilePx + 0.5f, y * WorldView.TilePx + 0.5f);
                    lines.AddRange([corner, corner + new Vector2(WorldView.TilePx, 0), corner, corner + new Vector2(0, WorldView.TilePx),
                        corner + new Vector2(WorldView.TilePx, 0), corner + new Vector2(WorldView.TilePx, WorldView.TilePx),
                        corner + new Vector2(0, WorldView.TilePx), corner + new Vector2(WorldView.TilePx, WorldView.TilePx)]);
                }
        if (lines.Count > 0) DrawMultiline([.. lines], GridLine, 1);
        DrawRect(new Rect2(reach.Position * WorldView.TilePx, reach.Size * WorldView.TilePx).Grow(-0.5f), new Color(GridLine, 0.5f), filled: false, width: 1);
    }

    private Tile TileUnder(InputEvent mouse)
    {
        Vector2 at = ((InputEventMouse)MakeInputLocal(mouse)).Position / WorldView.TilePx;
        return new Tile(Mathf.FloorToInt(at.X), Mathf.FloorToInt(at.Y));
    }
}
