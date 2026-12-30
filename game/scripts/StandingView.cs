using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Vẽ công trình, cây, đống hàng, thuyền, vật nuôi và người, bằng hình thật nếu có, không thì bằng ô màu. Thứ đứng cao vẽ theo thứ tự chân:
/// chân ở thấp hơn thì vẽ sau, nên mái nhà che được người đứng phía sau. Người đi liên tục nên khung hình nào cũng vẽ lại.
/// </summary>
public partial class StandingView : Node2D
{
    private const int BasketPx = 10, MaxTags = 5, TagStepPx = 9;

    /// <summary>Người đi chợ: bao nhiêu người, đi mấy ô một phút trong game, đoạn đường thấy được ở làng và ngoài phố.</summary>
    public const int MarketGoers = 4;
    public const string Goer = "di_cho_";
    private const double GoerPace = 0.45, GoerRoad = 24, GoerStreet = 40;
    private const int StockKindsShown = 3, ProgressWidth = 32;
    private static readonly Vector2I ScreenMargin = new(3, 4);

    /// <summary>Cây lệch khỏi giữa ô nhiều nhất chừng này điểm ảnh. Cây che người chơi thì mờ tới mức này, mép hình thì không tính.</summary>
    private const int MostOffGrid = 3, HidingEdge = 5;
    private const float HidingAlpha = 0.5f;
    private const int DoorWidth = 8, DoorHeight = 10, DoorwayHeight = 17, WindowPx = 8, AnimalPx = 6, CartPx = 12, LoadPx = 6;

    /// <summary>Hình công cụ: tay cầm ở giữa khung. Tay cao hơn chân chừng này, lệch sang bên cho khỏi che mặt.</summary>
    private const int ToolFrame = 24, HandHeight = 9, HandSide = 5, HandAhead = 3;

    /// <summary>Hình biển gỗ: bốn hàng trên là dây treo; hai mép rộng chừng này, khúc giữa lặp lại cho mỗi món.</summary>
    private const int BoardRope = 4, BoardEdge = 4;

    /// <summary>Người ngồi: thân hạ xuống chừng này nên chân chỉ còn thấy một khúc, ghế kê cao chừng này so với chân.</summary>
    private const int SitDrop = 4, StoolLift = 1;

    /// <summary>Hình món đội đầu thường chỉ cao chừng này trong khung 16 px, nên tên đặt ngay trên đó cho khỏi cách xa đầu.</summary>
    private const int LoadTagPx = 9;

    /// <summary>Hình kho thật để trống mặt trước: bệ gỗ cao 5 px, cột ngoài cùng rộng 4 px. Mỗi món cần ít nhất 11 px bề ngang.</summary>
    private const int SillHeight = 5, PostWidth = 4, StockStep = 11;

    /// <summary>Hình kho vẽ theo đề bài thì sàn kê cao 11 px, trên sàn là khung để hàng tô đặc một màu này.</summary>
    private const int FrameFloor = 11;
    private static readonly Color FrameColor = new("#3A2217");

    /// <summary>Biển gỗ trước kho: mỗi món một khoảng bằng hình của nó, cạnh trên cao hơn mép trên của nền kho.</summary>
    private const int BoardStep = 16, BoardHeight = 18, BoardAbove = 10;

    /// <summary>Hình đống hàng cỡ này thì đủ to để nhận ra từ xa.</summary>
    private const int BoardStack = 3;

    /// <summary>Thuyền đậu bên phải bến, tính bằng ô.</summary>
    private const int BoatWidth = 5, BoatHeight = 2;

    /// <summary>Trong một cụm sâu, như lũy tre chạy dọc mép làng, hàng sau cách hàng trước mấy ô.</summary>
    private const int RowsBetweenLandmarks = 2;

    // Người: ô màu, rồi khung hình thật và phần có vẽ trong khung, mục 1 của ART_UI_SPEC.md.
    private const int PersonPx = 10, FrameBodyPx = 26;

    /// <summary>Một khung trong tệp hình người.</summary>
    public const int FrameWidth = 24, FrameHeight = 32;
    private const double SecondsPerSwing = 0.8, HitFrom = 0.45, HitUntil = 0.7;

    /// <summary>Đi chừng này ô thì hết một vòng dáng đi, tức hai bước chân. Chân tính theo quãng đường nên ai đi nhanh thì bước nhanh.</summary>
    public const float StrideTiles = 2.4f;

    /// <summary>Đuôi tên của hình đi: bốn hàng như hình người, mỗi cột một hình của vòng đi.</summary>
    public const string Walking = ".di";

    /// <summary>Đuôi tên của hình mang hàng riêng theo nghề, xếp như hình đi.</summary>
    public const string Carrying = ".ganh";

    /// <summary>Đuôi tên của hình làm nghề, theo sau là tên việc: hai cột lấy đà và ra tay, bốn hàng như hình người.</summary>
    public const string Working = ".lam.";

    /// <summary>Người làm cùng một việc vung tay lệch nhau chừng này bước.</summary>
    private const int StrideOffset = 7;

    /// <summary>Vật nuôi đi mấy ô một giây; vuốt ve thì nảy cao chừng này trong chừng này giây.</summary>
    private const float AnimalSpeed = 2, HopPx = 5, HopSeconds = 0.4f;

    /// <summary>Chậu hoa đứng cách giữa cửa chừng này.</summary>
    private const int FlowerPx = 13;

    /// <summary>Chân từng mảnh giấy trên bảng lời nhờ, tính từ chân bảng.</summary>
    private static readonly Vector2[] NoteSpots = [new(-6, -11), new(0, -12), new(6, -11)];

    /// <summary>Kệ kỷ vật: bốn cột, ba tầng, rộng ba ô. Đáy tầng trên cùng cách chân kệ <see cref="ShelfTopPx"/>.</summary>
    private const int ShelfTiles = 3, ShelfColumns = 4, ShelfStepPx = 10, ShelfTopPx = 25, ShelfHeightPx = 38;

    /// <summary>Ngày hội: quầng sáng quanh đèn, đuôi dây kéo co thò ra sau người cuối, đèn cầm lệch sang bên chừng này.</summary>
    private const int GlowPx = 22, RopeTail = 8, HeldSide = 8;

    /// <summary>Quầng sáng quanh người chơi mờ hơn đèn nhà, để đi tới gần nhà vẫn thấy ấm hơn.</summary>
    private const float PlayerLight = 0.55f;

    /// <summary>Khóa của người chơi trong <c>mau_tam.json</c> và <c>res://art</c>.</summary>
    public const string PlayerKey = "nguoi_choi", HostKey = "chu_lang";

    /// <summary>Một người dân vừa bổ xuống một nhát: tên động tác, và chỗ đứng tính bằng ô.</summary>
    public event Action<string, Vector2>? Struck;

    private GameData _data = null!;
    private DisplayData _display = null!;
    private Pictures _pictures = null!;
    private PlayerView _player = null!;
    private WorkMotion _motion = null!;
    private FishingMotion _fishing = null!;
    private KitchenSmoke _smoke = null!;
    private ISimulation? _sim;
    private float _part, _feetPx;
    private int _steps;

    /// <summary>Hướng đi gần nhất của mỗi người dân, và bước mà họ đi hướng đó.</summary>
    private readonly Dictionary<string, (Vector2 Way, int Step)> _lastWays = [];

    /// <summary>Mỗi người đã đi mấy ô, theo tên hình của họ, để biết đang ở hình nào của dáng đi.</summary>
    private readonly Dictionary<string, float> _walked = [];

    /// <summary>Chỗ nằm của mỗi đống hàng đang hiện, để mẻ hàng đang nảy biết phải rơi vào đâu.</summary>
    private readonly Dictionary<int, Vector2> _pileFeet = [];

    /// <summary>Chỗ đứng của người chơi máy ở bước trước và bước này.</summary>
    private readonly Dictionary<string, (Vector2 Before, Vector2 Now)> _companions = [];

    /// <summary>Chỗ đứng đang vẽ của mỗi con vật trong ngày, để con nào đổi chỗ thì đi tới chứ không hiện ra ở đó.</summary>
    private readonly Dictionary<int, Vector2> _animals = [];
    private int _animalDay;

    /// <summary>Con vừa được vuốt ve và bước lúc đó.</summary>
    private (int Id, int Step)? _hop;

    /// <summary>Công trình đang được nhấc lên để dời thì vẽ mờ ở chỗ cũ.</summary>
    public int? LiftedId { get; set; }

    /// <summary>Món treo trên biển gỗ của kho.</summary>
    public WantedGoods? Wanted { get; set; }

    public void Setup(GameData data, DisplayData display, Pictures pictures, ISimulation sim, PlayerView player, WorkMotion motion, FishingMotion fishing)
    {
        (_data, _display, _pictures, _sim, _player, _motion, _fishing) = (data, display, pictures, sim, player, motion, fishing);
        _smoke = new KitchenSmoke(data, sim);
        _feetPx = FeetPx(data);
    }

    /// <summary>Từ tâm hộp va chạm xuống tới chân.</summary>
    public static float FeetPx(GameData data) => (float)(data.CanBang.NguoiChoi.HopChan.Height / 2 * WorldView.TilePx);

    /// <summary>Từ chân người chơi tới ngay trên món đang cầm trên đầu.</summary>
    public static float HeightWithLoad(Pictures pictures, string? item) =>
        BodyHeight(pictures.Find(PlayerKey)) + (pictures.Find($"mon.{item}")?.GetHeight() ?? LoadPx) + 2;

    private static int BodyHeight(Texture2D? person) => person == null ? PersonPx : FrameBodyPx;

    /// <summary>Gọi sau mỗi bước của lõi. Giờ dừng thì dáng đi cũng dừng.</summary>
    public void OnStepped()
    {
        _steps++;
        _smoke.OnStepped();
        foreach (TrangThaiDanLang v in _sim!.Region.DanLang.Concat(_sim.Campers))
        {
            if (v.OToi != v.O)
            {
                _lastWays[v.Loai] = (WayOf(v), _steps);
                Walk(v.Loai, 1f / _data.CanBang.StepsPerTile(_sim.Map.SpeedAt(v.OToi)));
            }
            if (Struck != null && (_steps + StrideOf(v)) % SwingSteps == (int)(SwingSteps * HitFrom) && _sim.PoseOf(v) is { } pose && IsWork(pose))
                Struck(pose.Kind, new Vector2(v.O.X + 0.5f, v.O.Y + 0.5f));
        }
        MoveAnimals();
        Walk(PlayerKey, _player.Moved);
        foreach (TrangThaiBanChoi b in _sim.State.BanChoi ?? [])
        {
            Vector2 now = CenterOf(b), before = _companions.TryGetValue(b.Id, out (Vector2, Vector2 Now) last) ? last.Now : now;
            // Sang vùng khác hoặc sang ngày mới thì tới thẳng nơi, không trượt.
            if (before.DistanceTo(now) > WorldView.TilePx / 2f) before = now;
            _companions[b.Id] = (before, now);
            Walk(CompanionLook.Key(b.Id), before.DistanceTo(now) / WorldView.TilePx);
        }
    }

    private void Walk(string id, float tiles) => _walked[id] = _walked.GetValueOrDefault(id) + tiles;

    /// <summary>Tâm hộp va chạm của một người chơi máy trên bản đồ, ở đúng khung hình này.</summary>
    public Vector2 PositionOf(TrangThaiBanChoi b) =>
        _player.Snap(_companions.TryGetValue(b.Id, out (Vector2 Before, Vector2 Now) at) ? at.Before.Lerp(at.Now, _part) : CenterOf(b));

    /// <summary>Ngay trên đầu một người dân đang đứng yên, trên bản đồ.</summary>
    public Vector2 HeadOf(TrangThaiDanLang v) => new Vector2(v.O.X + 0.5f, v.O.Y + 0.5f) * WorldView.TilePx - new Vector2(0, HeightAbove(v.Loai, load: null));

    /// <summary>Tâm hộp va chạm của một người dân trên bản đồ, ở đúng khung hình này.</summary>
    public Vector2 PositionOf(TrangThaiDanLang v)
    {
        // Vừa tới một ô thì BuocDi về 0, phần này âm: hình còn đi nốt bước cuối vào tâm ô đó.
        float walked = (v.BuocDi - 1 + _part) / _data.CanBang.StepsPerTile(_sim!.Map.SpeedAt(v.OToi));
        return _player.Snap((new Vector2(v.O.X + 0.5f, v.O.Y + 0.5f) + WayOf(v) * walked) * WorldView.TilePx);
    }

    /// <summary>Từ tâm hộp va chạm tới ngay trên đầu, hoặc trên món đang gánh.</summary>
    public float HeightOf(TrangThaiDanLang v) => HeightAbove(v.Loai, load: null) + (v.Viec?.OnShoulder() > 0 ? LoadTagPx : 0);

    /// <summary>Từ tâm hộp va chạm tới ngay trên đầu, hoặc trên món đang ôm.</summary>
    public float HeightOf(TrangThaiBanChoi b) => HeightAbove(CompanionLook.Key(b.Id), load: null) + (b.Than.Tay == null ? 0 : LoadTagPx);

    /// <summary>Như <see cref="HeightOf"/>, cho chính người chơi. Hàng trên tay họ còn có tên món ở trên nên phải cao hơn nữa.</summary>
    /// <summary>Đỉnh đầu chủ làng khi người chơi sang thăm.</summary>
    public Vector2 HeadOfHost(Visit visit) => CenterOf(visit.Door) - new Vector2(0, HeightAbove(HostKey, load: null));

    private static Vector2 CenterOf(Tile t) => new Vector2(t.X + 0.5f, t.Y + 0.5f) * WorldView.TilePx;

    public float PlayerHeight => HeightAbove(PlayerKey, _sim!.State.NguoiChoi.Tay) + (_sim.State.NguoiChoi.Tay == null ? 0 : WorldView.TilePx);

    private float HeightAbove(string id, SoHang? load) => (load == null ? BodyHeight(_pictures.Find(id)) : HeightWithLoad(_pictures, load.Mon)) - _feetPx;

    private static Vector2 CenterOf(TrangThaiBanChoi b) => new Vector2((float)b.Than.X, (float)b.Than.Y) * WorldView.TilePx;

    /// <param name="part">Đã qua mấy phần của bước hiện tại, từ 0 tới 1, để hình đi mượt giữa hai bước.</param>
    public void ShowAt(float part)
    {
        _part = part;
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_sim == null) return;
        // Đồ nằm sát đất không che ai: công trình đi qua được, ao, rồi hàng để trên đó.
        foreach (TrangThaiCongTrinh c in _sim.Region.CongTrinh)
            if (IsFlat(c)) DrawBuilding(c);
        _pileFeet.Clear();
        foreach (IGrouping<Tile, TrangThaiDong> piles in _sim.Region.Dong.GroupBy(d => d.O)) DrawPiles(piles.Key, [.. piles]);
        DrawOwnStocks();

        List<(float Foot, Action Draw)> standing = [];
        foreach (TrangThaiCongTrinh c in _sim.Region.CongTrinh)
            if (!IsFlat(c)) standing.Add((GroundOf(c).End.Y, () => DrawBuilding(c)));
        AddTrees(standing);
        AddCrops(standing);
        AddLandmarks(standing);
        AddBoat(standing);
        AddAnimals(standing);
        AddFlowers(standing);
        AddKeepsakes(standing);
        AddRequestBoard(standing);
        AddSigns(standing);
        AddLetters(standing);
        AddFestival(standing);
        AddVillageLife(standing);
        foreach (TrangThaiDanLang v in _sim.Region.DanLang)
            if (!_sim.IsHome(v)) AddVillager(standing, v);
        foreach (TrangThaiDanLang v in _sim.Campers) AddVillager(standing, v);
        AddTown(standing);
        foreach ((int i, TrangThaiBanChoi b) in (_sim.State.BanChoi ?? []).Index())
        {
            if (b.Than.VungId != _sim.Region.VungId) continue;
            bool walking = _companions.TryGetValue(b.Id, out (Vector2 Before, Vector2 Now) at) && at.Before != at.Now;
            AddPerson(standing, PositionOf(b), CompanionLook.Key(b.Id), b.Than.Huong, walking, _fishing.ShownHand(b.Id, b.Than.Tay)?.Mon,
                work: (b.Than.DangLam?.Viec ?? (b.DangLamThem ? b.YDinh!.Viec : null)) is { } action ? SwingOf(action, b.Than.Huong, i * StrideOffset) : null,
                lean: _fishing.LeanOf(b.Id, b.Than.Huong, _part));
            _fishing.Add(standing, this, _pictures, _display, b.Id, PositionOf(b) + new Vector2(0, _feetPx), b.Than.Huong, b.Than.CauCa, _part);
        }
        if (_sim.Visiting is { } visit && visit.RegionId == _sim.Region.VungId) AddPerson(standing, CenterOf(visit.Door), HostKey, Huong.Xuong, walking: false, load: null);
        TrangThaiNguoiChoi me = _sim.State.NguoiChoi;
        AddPerson(standing, _player.Position, PlayerKey, me.Huong, _player.Walking, _fishing.ShownHand(PlayerKey, me.Tay)?.Mon,
            work: _motion.SwingOf(me.DangLam, me.Huong), lean: _fishing.LeanOf(PlayerKey, me.Huong, _part));
        _fishing.Add(standing, this, _pictures, _display, PlayerKey, _player.Position + new Vector2(0, _feetPx), me.Huong, me.CauCa, _part);
        // Cùng chân thì giữ thứ tự đã thêm.
        foreach ((_, Action draw) in standing.OrderBy(s => s.Foot)) draw();
        foreach (TrangThaiCongTrinh c in _sim.Region.CongTrinh)
            if (_smoke.RisesFrom(c, HasPeople(c)) || _data.CongTrinh[c.Loai] is { NauAn: true } hearth && hearth.IsFinished(c.DemDaQua)) _smoke.Draw(this, _pictures.Find("khoi_bep"), c.Id, WithRoof(c), Color("khoi_bep"));
        foreach (TrangThaiCongTrinh c in _sim.Region.CongTrinh) DrawProgress(c);
        // Hàng đang nảy ở trên không nên không ai che.
        foreach ((TrangThaiDong pile, Vector2 offset) in _motion.Flying(_part)) DrawLoad(pile.Mon, _pileFeet[pile.Id] + offset);
    }

    /// <summary>Các cạnh mà ô mương hoặc ô đường này nối sang, xem <see cref="Pictures.IsJoined"/>. Mương còn nối vào chỗ có nước.</summary>
    private int JoinsOf(TrangThaiCongTrinh c, CongTrinh def)
    {
        Tile[] around = [new(c.O.X, c.O.Y - 1), new(c.O.X + 1, c.O.Y), new(c.O.X, c.O.Y + 1), new(c.O.X - 1, c.O.Y)];
        return around.Index().Where(side => _sim!.Map.BuildingOn(side.Item)?.Loai == c.Loai || def.DanNuoc != null && _sim.Map.HasWater(side.Item)).Sum(side => 1 << side.Index);
    }

    private bool IsFlat(TrangThaiCongTrinh c) => _data.CongTrinh[c.Loai] is { DiQua: true } or { ThaTrenNen: true };

    /// <summary>Tài nguyên chặn đường như cây gỗ, và bụi cỏ nào có hình cao hơn một ô. Còn lại thì nằm trong nền.</summary>
    private void AddTrees(List<(float, Action)> standing)
    {
        VillageMap map = _sim!.Map;
        // Bản đồ rộng có hàng nghìn bụi cây, nên chỉ xét phần đang thấy và chừng một cây quanh đó.
        Transform2D toMap = GetViewport().GetCanvasTransform().AffineInverse();
        Vector2I first = (Vector2I)(toMap * Vector2.Zero / WorldView.TilePx).Floor() - ScreenMargin, last = (Vector2I)(toMap * GetViewportRect().Size / WorldView.TilePx).Ceil() + ScreenMargin;
        for (int y = Math.Max(0, first.Y); y < Math.Min(map.Rows, last.Y); y++)
            for (int x = Math.Max(0, first.X); x < Math.Min(map.Cols, last.X); x++)
            {
                Tile t = new(x, y);
                string? kind = map.ResourceAt(t) is { } resource ? resource.Id : Scenery.At(map, _display.CanhVat, t);
                if (kind == null) continue;
                Texture2D? picture = _pictures.Find(kind);
                // Bụi thấp nằm trong nền, còn cây chưa có hình thì vẫn phải hiện ô màu.
                if (picture == null ? map.ResourceAt(t) is not { Di: false } : Pictures.IsFlat(picture)) continue;
                AddThing(standing, new Vector2(x + 0.5f, y + 1) * WorldView.TilePx + OffGrid(t) + _motion.ShakeAt(t), _pictures.VariantAt(kind, t), WorldView.TilePx, seeThrough: true);
            }
    }

    /// <summary>Cây mọc lệch khỏi giữa ô mấy điểm ảnh, để rừng không thẳng hàng. Vẫn nằm trong ô của nó.</summary>
    private static Vector2 OffGrid(Tile t) => new(Scatter.Of(t, 3) % (2 * MostOffGrid + 1) - MostOffGrid, -(Scatter.Of(t, 4) % (MostOffGrid + 2)));

    /// <summary>Hình cây trồng xếp từ lúc mới gieo tới lúc chín, hình cuối chỉ hiện khi đã chín. Chưa có hình thì ô màu nằm trong nền.</summary>
    private void AddCrops(List<(float, Action)> standing)
    {
        foreach (TrangThaiRuong crop in _sim!.Region.Ruong)
        {
            if (_pictures.Find(crop.Cay) is not { } picture) continue;
            int nights = _data.Cay[crop.Cay].SoDemChin, last = Pictures.Columns(picture) - 1;
            Vector2 foot = new Vector2(crop.O.X + 0.5f, crop.O.Y + 1) * WorldView.TilePx + _motion.ShakeAt(crop.O);
            standing.Add((foot.Y, () => Pictures.DrawColumn(this, picture, Math.Min(crop.Lon, nights) * last / nights, foot)));
        }
    }

    /// <summary>
    /// Cụm hẹp hơn hình thì một hình đứng giữa, như cây đa. Cụm rộng hơn thì chia thành các cột rộng bằng một hình, như lũy tre: mỗi cột
    /// đứng trên cạnh dưới của riêng nó nên mép lũy lượn vào ra được, và cột sâu thì xếp thêm hàng phía sau cho kín.
    /// Bản đồ vẽ mép lượn theo bậc rộng bằng một hình, kẻo ô đi được lại nằm dưới hình tre.
    /// </summary>
    private void AddLandmarks(List<(float, Action)> standing)
    {
        foreach (Landmark l in _pictures.LandmarksOn(_sim!.Map))
        {
            int cols = l.Right - l.Left, fitting = cols * WorldView.TilePx / _pictures.Find(l.Id)!.GetWidth(), copies = Math.Max(1, fitting);
            for (int i = 0; i < copies; i++)
            {
                int left = l.Left + i * cols / copies, right = l.Left + (i + 1) * cols / copies;
                HashSet<int> rows = [.. l.Tiles.Where(t => t.X >= left && t.X < right).Select(t => t.Y)];
                if (rows.Count == 0) continue;
                int bottom = rows.Max(), top = fitting > 0 ? rows.Min() : bottom;
                for (int y = bottom; y >= top; y -= RowsBetweenLandmarks)
                    if (rows.Contains(y)) AddThing(standing, new Vector2(Mathf.Round((left + right) * WorldView.TilePx / 2f), (y + 1) * WorldView.TilePx), l.Id, WorldView.TilePx, seeThrough: true);
            }
        }
    }

    private void AddBoat(List<(float, Action)> standing)
    {
        if (!_sim!.BoatIsHere || _data.BanDo[_sim.Region.BanDo].BenDo is not { } pier) return;
        Rect2 water = new Rect2(pier.X + 1, pier.Y - 1, BoatWidth, BoatHeight);
        water = new Rect2(water.Position * WorldView.TilePx, water.Size * WorldView.TilePx);
        standing.Add((water.End.Y, () =>
        {
            if (_pictures.Find("thuyen") is { } picture) Pictures.DrawStanding(this, picture, new Vector2(water.GetCenter().X, water.End.Y), Colors.White);
            else DrawRect(water, Color("thuyen"));
        }));
    }

    /// <summary>Con chưa ăn xếp hàng trước chuồng chờ, con ăn rồi thì kiếm ăn quanh sân hoặc ở trong chuồng. Nhìn từ xa là biết đã cho ăn chưa.</summary>
    private void AddAnimals(List<(float, Action)> standing)
    {
        foreach (TrangThaiVatNuoi animal in _sim!.Region.VatNuoi)
        {
            if (!_animals.TryGetValue(animal.Id, out Vector2 foot))
            {
                if (_sim.PlaceOf(animal) == null) continue;
                foot = FootOf(animal);   // giờ đang dừng mà vừa mở bản lưu hoặc sang vùng
            }
            float since = _hop is { } hop && hop.Id == animal.Id ? (float)(_steps - hop.Step) / _data.CanBang.BuocMoiGiay : 1;
            Vector2 jump = since < HopSeconds ? new Vector2(0, -HopPx * Mathf.Sin(since / HopSeconds * Mathf.Pi)) : Vector2.Zero;
            string id = animal.Loai;
            VatNuoi kind = _data.VatNuoi[id];
            bool young = (animal.Tuoi ?? kind.TuoiGiong) < kind.NgayNon;
            standing.Add((foot.Y, () =>
            {
                Vector2 at = (foot + jump).Round();
                // Con non có hình riêng tên <loài>_con; chưa vẽ thì là ô màu nhỏ hơn.
                if ((young ? _pictures.Find(id + "_con") : _pictures.Find(id)) is { } picture) Pictures.DrawStanding(this, picture, at, Colors.White);
                else
                {
                    float size = young ? AnimalPx * 0.6f : AnimalPx;
                    DrawSquare(at - new Vector2(0, size / 2f), size, Color(id));
                }
            }));
        }
    }

    /// <summary>Con vật vừa được vuốt ve thì nảy lên một cái.</summary>
    public void Hop(int animalId) => _hop = (animalId, _steps);

    private void MoveAnimals()
    {
        // Sáng ra con nào cũng đã ở chỗ mới, không chạy từ chỗ tối qua tới.
        if (_animalDay != _sim!.State.Ngay) _animals.Clear();
        _animalDay = _sim.State.Ngay;
        foreach (TrangThaiVatNuoi animal in _sim.Region.VatNuoi)
        {
            bool outside = _sim.PlaceOf(animal) != null;
            Vector2 goal = FootOf(animal);
            if (_animals.TryGetValue(animal.Id, out Vector2 now)) now = now.MoveToward(goal, AnimalSpeed * WorldView.TilePx / _data.CanBang.BuocMoiGiay);
            else if (outside) now = goal;
            else continue;
            if (!outside && now == goal) _animals.Remove(animal.Id);
            else _animals[animal.Id] = now;
        }
    }

    /// <summary>Chân con vật ở chỗ nó đang đứng hoặc đang muốn tới; ở trong chuồng thì là cửa chuồng.</summary>
    private Vector2 FootOf(TrangThaiVatNuoi animal)
    {
        TrangThaiCongTrinh coop = _sim!.Region.CongTrinh.First(c => c.Id == animal.Chuong);
        CongTrinh def = _data.CongTrinh[coop.Loai];
        Vector2 ofTile = new(WorldView.TilePx / 2f, (WorldView.TilePx + AnimalPx) / 2f);
        if (animal.DaAn) return (_sim.PlaceOf(animal) ?? def.DoorAt(coop.O)) is var t ? new Vector2(t.X, t.Y) * WorldView.TilePx + ofTile : default;
        int index = _sim.Region.VatNuoi.Where(a => a.Chuong == coop.Id).ToList().IndexOf(animal);
        Rect2 ground = GroundOf(coop);
        return new Vector2(ground.Position.X + (index + 0.5f) * ground.Size.X / def.Nuoi!.Keys.Sum(a => def.CapacityOf(a, coop.Noi == true)), ground.End.Y + ofTile.Y);
    }

    /// <summary>Ai đã đủ thân với người chơi thì trồng hoa hai bên cửa nhà.</summary>
    private void AddFlowers(List<(float, Action)> standing)
    {
        if (_data.CanBang.ThanThiet.Moc is not { } steps) return;
        foreach (TrangThaiDanLang v in _sim!.Region.DanLang)
        {
            if (_sim.FriendshipWith(v.Loai) < steps.TrongHoa) continue;
            TrangThaiCongTrinh house = _sim.Region.CongTrinh.First(c => c.Id == v.Nha);
            Tile door = _data.CongTrinh[house.Loai].DoorAt(house.O);
            foreach (int side in (int[])[-1, 1])
            {
                Vector2 foot = new Vector2(door.X + 0.5f, door.Y) * WorldView.TilePx + new Vector2(side * FlowerPx, 3);
                standing.Add((foot.Y, () => DrawFlowers(foot)));
            }
        }
    }

    /// <summary>
    /// Kỷ vật của những người thân nhất, bày trên một cái kệ sát nhà người chơi: bên phải, vướng thì sang trái. Mỗi người một ngăn cố định.
    /// </summary>
    private void AddKeepsakes(List<(float, Action)> standing)
    {
        if (_data.CanBang.ThanThiet.Moc is not { } steps || _sim!.Region.CongTrinh.FirstOrDefault(c => _data.CongTrinh[c.Loai].ChoNgu) is not { } home) return;
        (string Id, int Slot)[] given = [.. _data.DanLang.Keys.Index().Where(p => _sim.FriendshipWith(p.Item) >= steps.KyVat).Select(p => (p.Item, p.Index))];
        if (given.Length == 0) return;
        TileSize size = _data.CongTrinh[home.Loai].KichThuoc;
        int row = home.O.Y + size.Rows - 1;
        int left = ((int[])[home.O.X + size.Cols, home.O.X - ShelfTiles])
            .FirstOrDefault(x => Enumerable.Range(x, ShelfTiles).All(col => _sim.Map.IsWalkable(new Tile(col, row))), home.O.X + size.Cols);
        Vector2 foot = new Vector2(left + ShelfTiles / 2f, row + 1) * WorldView.TilePx;
        standing.Add((foot.Y, () => DrawShelf(foot, given)));
    }

    /// <summary>Dấu lạ nào có hình thì vẽ cả ngày, đèn chỉ cháy đúng giờ. Dấu chỉ có tiếng thì không có gì để vẽ.</summary>
    private void AddSigns(List<(float, Action)> standing)
    {
        foreach (Sign sign in _sim!.Signs)
        {
            Vector2 foot = new Vector2(sign.Tile.X + 0.5f, sign.Tile.Y + 1) * WorldView.TilePx;
            Texture2D? picture = _pictures.Find($"dau.{sign.Picture}");
            if (picture != null) standing.Add((foot.Y, () => Pictures.DrawStanding(this, picture, foot, Colors.White)));
            // Chưa có hình mà có màu trong mau_tam thì vẽ tạm một mảng nhỏ, để câu hiện ra không chỉ vào chỗ trống.
            else if (_display.MauTam.ContainsKey($"dau.{sign.Picture}")) standing.Add((foot.Y, () => DrawRect(new Rect2(foot - new Vector2(4, 8), new Vector2(8, 5)), Color($"dau.{sign.Picture}"))));
            if (sign.Lit) standing.Add((foot.Y, () => DrawGlow(picture == null ? foot : foot - new Vector2(0, picture.GetHeight() * 0.6f), 5, sign.Tile.X)));
        }
    }

    /// <summary>Người ở phố, cái sạp không người, và người đi chợ ngày phiên. Người đi chợ chỉ để nhìn cho đông.</summary>
    private void AddTown(List<(float, Action)> standing)
    {
        if (_sim!.Town is not { } town || _data.PhoCho is not { } rules) return;
        foreach (TownPerson p in town.People)
        {
            if (p.Id != RuleIds.SapVang)
            {
                AddPerson(standing, CenterOf(p.Tile), p.Id, Huong.Xuong, walking: false, load: null,
                    work: p.Dang is { } craft ? SwingOf(craft, Huong.Xuong, p.Tile.X * StrideOffset) : null);
                continue;
            }
            Vector2 foot = new Vector2(p.Tile.X + 0.5f, p.Tile.Y + 1) * WorldView.TilePx;
            string key = town.SapIsBare ? "sap_vang_rong" : "sap_vang";
            standing.Add((foot.Y, () =>
            {
                if (_pictures.Find(key) is { } picture) Pictures.DrawStanding(this, picture, foot, Colors.White);
                else DrawSquare(foot - new Vector2(0, PersonPx / 2f), PersonPx, Color(key));
            }));
        }
        if (town.IsMarketDay) AddMarketGoers(standing, rules.Vung);
    }

    /// <summary>
    /// Sáng ngày phiên người làng quẩy gánh đi về phía tây, trưa mới về; ngoài phố thì có người đi qua đi lại tới giờ tan chợ.
    /// Chỗ đứng suy từ giờ trong ngày, nên dừng giờ là họ dừng.
    /// </summary>
    private void AddMarketGoers(List<(float, Action)> standing, string townRegion)
    {
        double minute = _sim!.State.BuocTrongNgay / (double)_data.CanBang.BuocMoiPhutGame;   // tính từ giờ dậy
        bool atTown = _sim.Region.VungId == townRegion;
        if (!atTown && (_sim.Map.IsIndoors || !_data.BanDo[_sim.Region.BanDo].LoiDi.Any(way => way.Vung == townRegion))) return;
        for (int i = 0; i < MarketGoers; i++)
        {
            double x, y;
            bool west, away = false;
            if (atTown)
            {
                if (!_sim.Town!.IsMarketNow) return;
                double along = (minute * GoerPace + i * 17) % (GoerStreet * 2);
                west = along >= GoerStreet;
                x = 10 + (west ? GoerStreet * 2 - along : along);
                y = 15.5 + i % 3;
            }
            else
            {
                Tile gate = _data.BanDo[_sim.Region.BanDo].LoiDi.First(way => way.Vung == townRegion).O;
                double gone = (minute - 20 - i * 25) * GoerPace, back = (minute - 6 * 60 - i * 25) * GoerPace;
                west = gone < GoerRoad;
                away = back > 0;
                double along = away ? GoerRoad - back : gone;
                if (along < 0 || along > GoerRoad || !away && gone < 0) continue;
                west = !away;
                x = gate.X + GoerRoad - along;
                y = gate.Y + 1.5;
            }
            string key = $"{Goer}{i}";
            _walked[key] = (int)(x * WorldView.TilePx);
            AddPerson(standing, new Vector2((float)x, (float)y) * WorldView.TilePx, key, west ? Huong.Trai : Huong.Phai, walking: _sim.Town!.IsMarketDay, load: away || atTown && i % 2 == 0 ? "rau_muong" : "trung");
        }
    }

    /// <summary>Mảnh giấy cài ở cửa căn nhà chưa có ai về.</summary>
    private void AddLetters(List<(float, Action)> standing)
    {
        foreach (TrangThaiCongTrinh c in _sim!.Region.CongTrinh)
        {
            if (_data.CongTrinh[c.Loai] is not { Nguoi: not null, Cua: not null } def || _sim.LetterAt(c.Id) == null) continue;
            Rect2 door = DoorwayRect(def, c.O);
            Vector2 foot = new Vector2(door.GetCenter().X, door.GetCenter().Y + 3).Round();
            standing.Add((GroundOf(c).End.Y + 0.5f, () =>
            {
                if (_pictures.Find("giay_nhan") is { } note) Pictures.DrawStanding(this, note, foot, Colors.White);
                else DrawRect(new Rect2(foot - new Vector2(3, 6), 6, 6), Color("manh_giay"));
            }));
        }
    }

    /// <summary>Tấm bảng cạnh quán, bao nhiêu lời nhờ thì bấy nhiêu mảnh giấy, tới lúc kín bảng thì thôi.</summary>
    private void AddRequestBoard(List<(float, Action)> standing)
    {
        if (_sim!.RequestBoard is not { } tile) return;
        Vector2 foot = new Vector2(tile.X + 0.5f, tile.Y + 1) * WorldView.TilePx;
        int notes = Math.Min(_sim.Requests.Count, NoteSpots.Length);
        standing.Add((foot.Y, () =>
        {
            if (_pictures.Find("bang_loi_nho") is { } board) Pictures.DrawStanding(this, board, foot, Colors.White);
            else DrawRect(new Rect2(foot - new Vector2(11, 24), 22, 16), Color("bang_loi_nho"));
            foreach (Vector2 spot in NoteSpots.Take(notes))
                if (_pictures.Find("manh_giay") is { } note) Pictures.DrawStanding(this, note, foot + spot, Colors.White);
                else DrawRect(new Rect2(foot + spot - new Vector2(2, 6), 4, 6), Color("manh_giay"));
        }));
    }

    private void DrawShelf(Vector2 foot, IReadOnlyList<(string Id, int Slot)> keepsakes)
    {
        if (_pictures.Find("ke_ky_vat") is { } shelf) Pictures.DrawStanding(this, shelf, foot, Colors.White);
        else DrawRect(new Rect2(foot - new Vector2(22, ShelfHeightPx), 44, ShelfHeightPx), Color("ke_ky_vat"));
        foreach ((string id, int slot) in keepsakes)
        {
            Vector2 stand = foot + new Vector2((slot % ShelfColumns - (ShelfColumns - 1) / 2f) * ShelfStepPx, slot / ShelfColumns * ShelfStepPx - ShelfTopPx);
            if (_pictures.Find($"ky_vat.{id}") is { } picture) Pictures.DrawStanding(this, picture, stand, Colors.White);
            else DrawRect(new Rect2(stand - new Vector2(3, 6), 6, 6), Color(id));
        }
    }

    /// <summary>Lều ngoài đầm, giỏ hàng trước cửa và thẻ công treo ở hiên.</summary>
    private void AddVillageLife(List<(float, Action)> standing)
    {
        foreach (LeuCoSan hut in _sim!.Map.Huts)
        {
            Vector2 foot = new Vector2(hut.O.X + 1.5f, hut.O.Y + 2) * WorldView.TilePx;
            standing.Add((foot.Y, () => DrawHut(foot)));
        }
        foreach ((_, Tile tile, bool full) in _sim.Baskets)
        {
            string basket = full ? "gio_hang" : "gio_hang_rong";
            AddThing(standing, new Vector2(tile.X + 0.5f, tile.Y + 1) * WorldView.TilePx - new Vector2(0, 2), basket, BasketPx);
        }
        if (_sim.Porch is not { } porch) return;
        for (int i = 0; i < Math.Min(porch.Count, MaxTags); i++)
        {
            // Treo bên phải cửa, sát dưới mái; xếp sau chân nhà để không bị nhà che.
            Vector2 top = new((porch.Door.X + 1.2f) * WorldView.TilePx + i * TagStepPx, porch.Door.Y * WorldView.TilePx - 18);
            standing.Add((porch.Door.Y * WorldView.TilePx + 0.6f, () =>
            {
                if (_pictures.Find("the_cong") is { } tag) DrawTexture(tag, (top - new Vector2(tag.GetWidth() / 2f, 0)).Round());
                else
                {
                    DrawRect(new Rect2(top.Round(), 1, 4), Color("hoa"));
                    DrawRect(new Rect2(top.Round() + new Vector2(-2, 4), 5, 8), Color("the_cong"));
                }
            }));
        }
    }

    private void DrawHut(Vector2 foot)
    {
        if (_pictures.Find("leu_dam") is { } picture)
        {
            Pictures.DrawStanding(this, picture, foot, Colors.White);
            return;
        }
        DrawRect(new Rect2(foot - new Vector2(21, 18), 42, 18), Color("vach_leu"));
        DrawRect(new Rect2(foot - new Vector2(5, 14), 10, 14), Color("cua"));
        DrawColoredPolygon([foot + new Vector2(-24, -17), foot + new Vector2(-12, -38), foot + new Vector2(12, -38), foot + new Vector2(24, -17)], Color("leu_dam"));
    }

    private void DrawFlowers(Vector2 foot)
    {
        if (_pictures.Find("chau_hoa") is { } picture)
        {
            Pictures.DrawStanding(this, picture, foot, Colors.White);
            return;
        }
        DrawRect(new Rect2(foot + new Vector2(-3, -4), 6, 4), Color("chau_hoa"));
        DrawRect(new Rect2(foot + new Vector2(-4, -8), 8, 4), Color("cay_non"));
        foreach (Vector2 bloom in (Vector2[])[new(-4, -9), new(-1, -11), new(2, -8)]) DrawRect(new Rect2(foot + bloom, 2, 2), Color("hoa"));
    }

    private void AddVillager(List<(float, Action)> standing, TrangThaiDanLang v)
    {
        Vector2 way = WayOf(v), facingWay = way;
        Pose? pose = way == Vector2.Zero ? _sim!.PoseOf(v) : null;
        if (pose is { } doing) facingWay = new Vector2(doing.Toward.X - v.O.X, doing.Toward.Y - v.O.Y);
        else if (way == Vector2.Zero) facingWay = ToPartner(v);
        Vector2 center = PositionOf(v);
        if (v.MoiVe)
        {
            // Đứng chờ ở cửa thì xe vẫn đậu phía sau, trên lối vừa đi tới.
            Vector2 behind = way != Vector2.Zero ? way : _lastWays.TryGetValue(v.Loai, out (Vector2 Way, int) last) ? last.Way : Vector2.Right;
            AddThing(standing, center - behind * WorldView.TilePx + new Vector2(0, CartPx / 2f), "xe_trau", CartPx);
        }
        Huong facing = facingWay.X > 0 ? Huong.Phai : facingWay.X < 0 ? Huong.Trai : facingWay.Y < 0 ? Huong.Len : Huong.Xuong;
        int stride = StrideOf(v);
        string? load = v.Viec is { } job && job.OnShoulder() > 0 ? job.Mon : null;
        if (load != null && _sim!.StoreLevel > 0)
        {
            AddCart(standing, center, facing, load);
            load = null;
        }
        AddPerson(standing, center, v.Loai, facing, way != Vector2.Zero, load,
            work: pose is not { } p || !IsWork(p) ? null : p.Kind == RuleIds.KeoCo ? new Swing(p.Kind, new Vector2(TugSway(), 0), Hit: false) : SwingOf(p.Kind, facing, stride), seated: pose is { Seated: true });
        if (_sim!.Festival?.Now?.Cam is { } held && _sim.IsCelebrating(v) && _pictures.Find($"hoi.{held}") is { } lantern)
        {
            Vector2 foot = center + new Vector2(0, _feetPx);
            standing.Add((foot.Y, () => Pictures.DrawStanding(this, lantern, (foot + new Vector2(facing == Huong.Trai ? -HeldSide : HeldSide, -HandHeight + Mathf.Sin((_steps + stride) / 14f))).Round(), Colors.White)));
        }
    }

    /// <summary>Đồ bày của ngày hội. Tối thì dưới mỗi ngọn đèn có một quầng sáng, nằm sát đất nên không phủ lên ai.</summary>
    private void AddFestival(List<(float, Action)> standing)
    {
        if (_sim!.Festival is not { } festival) return;
        bool lit = _data.CanBang.TimeAt(_sim.State.BuocTrongNgay) >= _data.CanBang.GioLenDen;
        foreach ((int i, ThingOnShow thing) in festival.Things.Index())
        {
            Vector2 foot = new Vector2(thing.Tile.X + 0.5f, thing.Tile.Y + 1) * WorldView.TilePx;
            // Thả trên mặt nước thì mỗi ngọn lệch một chỗ và trôi nhẹ.
            if (thing.Def.Tren) foot = (foot + new Vector2(i * 5 % 13 - 6 + Mathf.Sin(_steps / 90f + i), i * 3 % 7 - 1 + Mathf.Sin(_steps / 60f + i))).Round();
            if (lit && thing.Def.Sang) DrawGlow(foot - new Vector2(0, 2), thing.Def.Tren ? GlowPx / 2 : GlowPx, i);
            AddThing(standing, foot, $"hoi.{thing.Def.Hinh}", LoadPx);
        }
        AddRope(standing);
    }

    /// <summary>
    /// Những chỗ có đèn trong khung nhìn, để <see cref="NightView"/> soi sáng: cửa nhà có người, quán nước, đèn ngày hội, và quanh người chơi.
    /// </summary>
    /// <param name="seen">Phần bản đồ đang thấy, đã nới rộng bằng quầng sáng to nhất.</param>
    public IEnumerable<(Vector2 Center, double Tiles, float Strength)> LightsIn(Rect2 seen, QuangSang sizes)
    {
        yield return (_player.Position, sizes.NguoiChoi, PlayerLight);
        if (_data.CanBang.TimeAt(_sim!.State.BuocTrongNgay) < _data.CanBang.GioLenDen) yield break;
        foreach (TrangThaiCongTrinh c in _sim.Region.CongTrinh)
        {
            CongTrinh def = _data.CongTrinh[c.Loai];
            Rect2 ground = GroundOf(c);
            if (!seen.Intersects(ground)) continue;
            if (def.TuHop && def.IsFinished(c.DemDaQua)) yield return (FootOf(ground), sizes.TuHop, 1);
            else if (def.Sang) yield return (ground.GetCenter(), sizes.Hoi, 1);
            else if (def.Cua != null && IsLivedIn(c, def)) yield return (DoorwayRect(def, c.O).GetCenter(), sizes.Nha, 1);
        }
        foreach (Sign sign in _sim.Signs)
            if (sign.Lit) yield return (CenterOf(sign.Tile), sizes.Hoi, 1);
        if (_sim.Festival is not { } festival) yield break;
        foreach (ThingOnShow thing in festival.Things)
            if (thing.Def.Sang) yield return (CenterOf(thing.Tile), thing.Def.Tren ? sizes.Hoi / 2 : sizes.Hoi, 1);
        if (festival.Now?.Cam == null) yield break;
        foreach (TrangThaiDanLang v in _sim.Region.DanLang)
            if (!_sim.IsHome(v) && _sim.IsCelebrating(v)) yield return (PositionOf(v), sizes.Hoi / 2, 1);
    }

    /// <summary>Hai vòng phẳng màu, chập chờn rất nhẹ.</summary>
    private void DrawGlow(Vector2 center, int size, int offset)
    {
        float radius = size + (_steps / 12 + offset) % 3;
        DrawSetTransform(center, 0, new Vector2(1, 0.6f));
        DrawCircle(Vector2.Zero, radius, new Color(Color("cua_so_sang"), 0.16f));
        DrawCircle(Vector2.Zero, radius * 0.6f, new Color(Color("cua_so_sang"), 0.2f));
        DrawSetTransform(Vector2.Zero);
    }

    /// <summary>Dây kéo co nối từ người đầu tới người cuối của hàng, nhích qua nhích lại, giữa dây buộc một dải đỏ.</summary>
    private void AddRope(List<(float, Action)> standing)
    {
        TrangThaiDanLang[] pulling = [.. _sim!.Region.DanLang.Where(v => _sim.PoseOf(v) is { Kind: RuleIds.KeoCo })];
        if (pulling.Length < 2) return;
        float y = CenterOf(pulling[0].O).Y + _feetPx - HandHeight;
        Vector2 from = new(CenterOf(pulling.MinBy(v => v.O.X)!.O).X - RopeTail, y), to = new(CenterOf(pulling.MaxBy(v => v.O.X)!.O).X + RopeTail, y);
        float sway = TugSway();
        standing.Add((y + HandHeight + 0.1f, () =>
        {
            DrawLine(from + new Vector2(sway, 0), to + new Vector2(sway, 0), Color("day_thung"), 2);
            DrawRect(new Rect2(((from + to) / 2 + new Vector2(sway - 1, -1)).Round(), 3, 6), Color("hoa"));
        }));
    }

    /// <summary>Dây co đang lệch về bên nào, tính bằng px. Không bên nào thắng.</summary>
    private float TugSway() => Mathf.Round(3 * Mathf.Sin(_steps / 40f) + Mathf.Sin(_steps / 11f));

    /// <summary>Kho đã lên bậc thì dân chở bằng xe, hàng nằm trên xe: xe đẩy đi trước người, xe trâu theo sau.</summary>
    private void AddCart(List<(float, Action)> standing, Vector2 center, Huong facing, string load)
    {
        string cart = _data.CanBang.NangKho![_sim!.StoreLevel - 1].Id;
        Vector2 foot = center + new Vector2(0, _feetPx) + WorkMotion.Ahead(facing) * WorldView.TilePx * (_sim.StoreLevel == 1 ? 1 : -1.5f);
        standing.Add((foot.Y, () =>
        {
            float bed = _pictures.Find(cart) is { } picture ? picture.GetHeight() / 2f : CartPx;
            DrawLoad(load, foot - new Vector2(0, bed));
        }));
        AddThing(standing, foot, cart, CartPx);
    }

    /// <summary>Ngồi và nói chuyện thì đứng yên, còn lại là đang làm gì đó bằng tay.</summary>
    private static bool IsWork(Pose pose) => !pose.Seated && pose.Kind != RuleIds.TanGau;

    /// <summary>Hướng về người đang nói chuyện cùng, bằng không khi không nói với ai.</summary>
    private Vector2 ToPartner(TrangThaiDanLang v) =>
        v.NoiChuyen != null && _sim!.Region.DanLang.FirstOrDefault(p => p != v && p.NoiChuyen != null) is { } partner
            ? new Vector2(partner.O.X - v.O.X, partner.O.Y - v.O.Y) : Vector2.Zero;

    /// <summary>
    /// Hướng đang đi, bằng không khi đứng yên. Tới tâm một ô thì lõi cho đứng một bước rồi mới chọn ô kế;
    /// bước đó vẫn vẽ như đang đi, không thì cứ qua mỗi ô người lại quay mặt ra trước một cái.
    /// </summary>
    private Vector2 WayOf(TrangThaiDanLang v) =>
        v.OToi != v.O ? new Vector2(v.OToi.X - v.O.X, v.OToi.Y - v.O.Y)
        : _lastWays.TryGetValue(v.Loai, out (Vector2 Way, int Step) last) && last.Step == _steps - 1 ? last.Way
        : Vector2.Zero;

    /// <param name="center">Tâm hộp va chạm ở chân.</param>
    /// <param name="load">Món đang cầm hoặc đang gánh, vẽ trên đầu.</param>
    /// <param name="work">Đang làm việc: cả người nhào tới trước rồi ngả về, công cụ trên tay giơ lên rồi bổ xuống.</param>
    private void AddPerson(List<(float, Action)> standing, Vector2 center, string id, Huong facing, bool walking, string? load, Swing? work = null, bool seated = false, Vector2 lean = default)
    {
        // Hình nghề đã vẽ sẵn dáng và đồ nghề, nên không nhào người và không chồng thêm công cụ.
        Texture2D? craft = work is { } job && !seated ? _pictures.Find(id + Working + job.Action) : null;
        Vector2 ground = center + new Vector2(0, _feetPx), foot = ground + (craft == null ? work?.Lean ?? Vector2.Zero : Vector2.Zero) + lean;
        standing.Add((ground.Y, () =>
        {
            if (craft != null)
            {
                Vector2 size = new(FrameWidth, FrameHeight);
                DrawTextureRectRegion(craft, new Rect2(foot - new Vector2(FrameWidth / 2f, FrameHeight), size), new Rect2(new Vector2(work!.Value.Hit ? 1 : 0, RowOf(facing)) * size, size));
                if (load != null) DrawLoad(load, foot - new Vector2(0, BodyHeight(craft)));
                return;
            }
            Texture2D? picture = (load != null && !seated ? _pictures.Find(id + Carrying) : null) ?? _pictures.WalkOf(id, walking);
            // Quay lưng lại thì người che công cụ.
            if (work is { } behind && facing == Huong.Len) DrawTool(behind, facing, foot);
            if (picture == null) DrawSquare(foot - new Vector2(0, PersonPx / 2f), PersonPx, Color(id));
            else if (seated) DrawSeated(picture, facing, foot);
            else DrawTextureRectRegion(picture, new Rect2(foot - new Vector2(FrameWidth / 2f, FrameHeight), FrameWidth, FrameHeight), FrameOf(picture, facing, walking ? _walked.GetValueOrDefault(id) : 0));
            if (work is { } ahead && facing != Huong.Len) DrawTool(ahead, facing, foot);
            if (load != null) DrawLoad(load, foot - new Vector2(0, BodyHeight(picture)));
        }));
    }

    /// <summary>Ngồi ghế đẩu: dùng lại hình đứng, hạ thân xuống và bỏ khúc chân dưới. Quay lưng lại thì thấy cả cái ghế.</summary>
    private void DrawSeated(Texture2D person, Huong facing, Vector2 foot)
    {
        Texture2D? stool = _pictures.Find("ghe");
        if (stool != null && facing != Huong.Len) Pictures.DrawStanding(this, stool, foot - new Vector2(0, StoolLift), Colors.White);
        Rect2 frame = FrameOf(person, facing, walked: 0);
        Vector2 size = new(FrameWidth, FrameHeight - SitDrop);
        DrawTextureRectRegion(person, new Rect2(foot - new Vector2(FrameWidth / 2f, size.Y), size), new Rect2(frame.Position, size));
        if (stool != null && facing == Huong.Len) Pictures.DrawStanding(this, stool, foot - new Vector2(0, StoolLift), Colors.White);
    }

    /// <summary>Tay cầm công cụ, tính từ chân.</summary>
    public static Vector2 HandOf(Huong facing) => new(facing switch { Huong.Trai => -HandAhead, Huong.Phai => HandAhead, _ => HandSide }, -HandHeight);

    /// <summary>Tệp hình công cụ xếp hai cột, giơ lên và bổ xuống, bốn hàng như hình người. Việc chưa có hình thì chỉ nhào người.</summary>
    private void DrawTool(Swing work, Huong facing, Vector2 foot)
    {
        if (_pictures.Find($"dang.{work.Action}") is not { } picture) return;
        Vector2 frame = new(ToolFrame, ToolFrame);
        DrawTextureRectRegion(picture, new Rect2((foot + HandOf(facing) - frame / 2).Round(), frame), new Rect2(new Vector2(work.Hit ? 1 : 0, RowOf(facing)) * frame, frame));
    }

    /// <summary>Một mẻ hàng đang được mang đi, hoặc đang nảy ra đất.</summary>
    private void DrawLoad(string item, Vector2 foot)
    {
        if (_pictures.Find($"mon.{item}") is { } picture) Pictures.DrawItem(this, picture, foot);
        else DrawSquare(foot - new Vector2(0, 1 + LoadPx / 2f), LoadPx, ItemColor(item));
    }

    /// <summary>Một nhịp làm việc: ngả về lấy đà, bổ tới, rồi về chỗ.</summary>
    private Swing SwingOf(string action, Huong facing, int stride)
    {
        double beat = (_steps + stride) % SwingSteps / (double)SwingSteps;
        bool hit = beat is >= HitFrom and < HitUntil;
        return new Swing(action, WorkMotion.Ahead(facing) * (hit ? 2 : beat < HitFrom ? -1 : 0), hit);
    }

    private int SwingSteps => (int)(_data.CanBang.BuocMoiGiay * SecondsPerSwing);

    // Người còn ở lều không nằm trong danh sách dân, khỏi lệch nhịp.
    private int StrideOf(TrangThaiDanLang v) => _sim!.Region.DanLang.Index().FirstOrDefault(p => p.Item == v).Index * StrideOffset;

    /// <summary>Mỗi hướng một hàng trong tệp hình người, công cụ và cần câu.</summary>
    public static int RowOf(Huong facing) => facing switch { Huong.Xuong => 0, Huong.Len => 1, Huong.Trai => 2, _ => 3 };

    /// <summary>Tệp hình người: mỗi hàng một hướng theo thứ tự xuống, lên, trái, phải; mỗi cột một hình của dáng đi. Chỉ có một hàng thì hướng nào cũng dùng hàng đó.</summary>
    /// <param name="walked">Đã đi mấy ô; đứng yên thì là 0, tức hình đầu tiên.</param>
    public static Rect2 FrameOf(Texture2D picture, Huong facing, float walked)
    {
        int columns = picture.GetWidth() / FrameWidth;
        return new Rect2((int)(walked / StrideTiles * columns) % columns * FrameWidth, RowOf(facing) % (picture.GetHeight() / FrameHeight) * FrameHeight, FrameWidth, FrameHeight);
    }

    /// <param name="seeThrough">Tán cây che mất thứ cần thấy thì mờ đi.</param>
    private void AddThing(List<(float, Action)> standing, Vector2 foot, string id, int squarePx, bool seeThrough = false) => standing.Add((foot.Y, () =>
    {
        if (_pictures.Find(id) is { } picture) Pictures.DrawStanding(this, picture, foot, seeThrough && Hides(picture, foot) ? new Color(Colors.White, HidingAlpha) : Colors.White);
        else DrawSquare(foot - new Vector2(0, squarePx / 2f), squarePx, Color(id));
    }));

    /// <summary>Che người chơi, con thú đang ra ăn hay cái bẫy đã đặt: ở rừng mấy thứ đó đều phải thấy.</summary>
    private bool Hides(Texture2D picture, Vector2 foot)
    {
        Rect2 area = new Rect2(Pictures.CornerOf(picture, foot), picture.GetSize()).Grow(-HidingEdge);
        bool Covers(Vector2 feet, float tall) => feet.Y < foot.Y && area.HasPoint(feet - new Vector2(0, tall / 2));
        return Covers(_player.Position + new Vector2(0, _feetPx), FrameBodyPx)
            || _sim.Region.ConThu.Any(a => a.IsOut && Covers(FootOf(a.O), WorldView.TilePx))
            || _sim.Region.Bay.Any(b => Covers(FootOf(b.O), WorldView.TilePx));
        static Vector2 FootOf(Tile t) => new((t.X + 0.5f) * WorldView.TilePx, (t.Y + 1) * WorldView.TilePx - 1);
    }

    private Texture2D? PictureOf(TrangThaiCongTrinh c) => _pictures.Find($"{c.Loai}.{_data.CongTrinh[c.Loai].Hinh[c.DemDaQua]}");

    private void DrawBuilding(TrangThaiCongTrinh c)
    {
        CongTrinh def = _data.CongTrinh[c.Loai];
        Rect2 ground = GroundOf(c);
        float alpha = c.Id == LiftedId ? 0.35f : 1;
        bool lit = _data.CanBang.TimeAt(_sim!.State.BuocTrongNgay) >= _data.CanBang.GioLenDen && IsLivedIn(c, def);
        if (PictureOf(c) is { } picture)
        {
            if (Pictures.IsJoined(picture)) Pictures.DrawColumn(this, picture, JoinsOf(c, def), FootOf(ground));
            else Pictures.DrawStanding(this, picture, FootOf(ground), new Color(1, 1, 1, alpha));
            if (def.ChoNgu && c.Chu == null) DrawRooms(c, def, FootOf(ground), alpha);
            if (lit) DrawRect(DoorwayRect(def, c.O), new Color(Color("cua_so_sang"), alpha));
        }
        else
        {
            Color color = new(new Color(_display.BuildingColor(c.Loai, def.Hinh[c.DemDaQua])!), alpha);
            if (def.CotDiQua == null) DrawRect(ground, color);
            else foreach (Tile t in def.BlockedAt(c.O)) DrawRect(WorldView.TileRect(t), color);
            if (def.Cua != null) DrawRect(DoorRect(def, c.O), new Color(Color("cua"), alpha));
            if (lit) DrawRect(WindowRect(def, ground), new Color(Color("cua_so_sang"), alpha));
        }
        if (c.Ton == null) return;
        Rect2 frame = StockFrame(ground);
        // Ô màu: cột hàng đứng ngay trên cửa, chừa 1 px ở trên và ở dưới, để cột cao nhất vẫn nằm gọn trong nền.
        if (PictureOf(c) is not { } front) DrawStock(new Rect2(ground.Position.X, ground.Position.Y + 1, ground.Size.X, ground.Size.Y - DoorHeight - 2), def.Kho!, c.Ton);
        else if (_pictures.IsFilled(front, new Rect2(frame.Position - Pictures.CornerOf(front, FootOf(ground)), frame.Size), FrameColor)) DrawStock(frame, def.Kho!, c.Ton);
        else DrawStockInside(ground, c.Ton);
        if (def.IsFinished(c.DemDaQua) && c == _sim.Region.CongTrinh.First(b => b.Ton != null)) DrawWantedBoard(ground);
    }

    /// <summary>Gian nào đã dựng thì thêm vào dáng nhà. Vẽ theo thứ tự trong dữ liệu, ngược lại, để hiên nằm trên cùng.</summary>
    private void DrawRooms(TrangThaiCongTrinh c, CongTrinh def, Vector2 foot, float alpha)
    {
        if (_data.CanBang.NhaMinh is not { } home || _sim!.State.Nha is not { } nha || !def.IsFinished(c.DemDaQua)) return;
        foreach (GianNha room in home.Gian.Reverse().OrderBy(g => g.Khach))
            if (nha.Gian.Contains(room.Id) && _pictures.Find($"gian.{room.Id}") is { } extra) Pictures.DrawStanding(this, extra, foot, new Color(1, 1, 1, alpha));
    }

    /// <summary>Biển gỗ treo ngang mái kho đầu tiên, để đứng xa cũng biết cần gom gì. Đủ hàng rồi thì cất biển đi.</summary>
    private void DrawWantedBoard(Rect2 ground)
    {
        IReadOnlyList<string> items = Wanted?.Items() ?? [];
        if (items.Count == 0) return;
        Vector2 size = new(items.Count * BoardStep + 2, BoardHeight);
        Rect2 board = new(new Vector2(ground.GetCenter().X - size.X / 2, ground.Position.Y - BoardAbove).Round(), size);
        if (_pictures.Find("bien_go") is { } wood) DrawBoard(wood, board, items.Count);
        else
        {
            DrawRect(board, new Color("#2A1A12"));
            DrawRect(board.Grow(-1), new Color("#CF9756"));
        }
        for (int i = 0; i < items.Count; i++)
        {
            Vector2 foot = new(board.Position.X + 1 + (i + 0.5f) * BoardStep, board.End.Y - 1);
            if (_pictures.Find($"mon.{items[i]}") is { } picture) Pictures.DrawItem(this, picture, foot, BoardStack);
            else DrawLoad(items[i], foot);
        }
    }

    /// <summary>Mép trái, mỗi món một khúc giữa, rồi mép phải.</summary>
    private void DrawBoard(Texture2D wood, Rect2 board, int items)
    {
        float height = wood.GetHeight(), x = board.GetCenter().X - items * BoardStep / 2f - BoardEdge, from = 0;
        for (int i = 0; i < items + 2; i++)
        {
            float width = i == 0 || i == items + 1 ? BoardEdge : BoardStep;
            DrawTextureRectRegion(wood, new Rect2(x, board.Position.Y - BoardRope, width, height), new Rect2(from, 0, width, height));
            x += width;
            from = i < items ? BoardEdge : BoardEdge + BoardStep;
        }
    }

    /// <summary>
    /// Khung để hàng trong <c>art_src/de_bai/kho_*.md</c>: lọt giữa hai cột chống, cao bằng nửa bề sâu của nền.
    /// Hình tạm không có khung này, nên hàng vẫn xếp như cũ cho tới khi hình mới về.
    /// </summary>
    private static Rect2 StockFrame(Rect2 ground)
    {
        Vector2 size = new(ground.Size.X - 2 * PostWidth, ground.Size.Y / 2);
        return new Rect2(ground.Position.X + PostWidth, ground.End.Y - FrameFloor - size.Y, size);
    }

    private static Vector2 FootOf(Rect2 ground) => new(ground.GetCenter().X, ground.End.Y);

    private Rect2 GroundOf(TrangThaiCongTrinh c) => WorldView.GroundRect(_data.CongTrinh[c.Loai], c.O);

    /// <summary>Nhà mình, nhà đã có hộ dọn về, hoặc nhà của người chơi máy.</summary>
    private bool IsLivedIn(TrangThaiCongTrinh c, CongTrinh def) => def.ChoNgu || HasPeople(c);

    private bool HasPeople(TrangThaiCongTrinh c) => _sim!.State.BanChoi?.Any(b => b.Nha == c.Id) == true || _sim!.Region.DanLang.Any(v => v.Nha == c.Id);

    /// <summary>Nền công trình, kéo lên tới đỉnh hình nếu có hình.</summary>
    private Rect2 WithRoof(TrangThaiCongTrinh c)
    {
        Rect2 ground = GroundOf(c);
        return PictureOf(c) is { } picture ? ground.Expand(new Vector2(ground.Position.X, Pictures.CornerOf(picture, FootOf(ground)).Y)) : ground;
    }

    /// <summary>Cửa sổ ngang hàng với cửa, ở cột ngoài cùng phía xa cửa hơn.</summary>
    private static Rect2 WindowRect(CongTrinh def, Rect2 ground)
    {
        int column = def.Cua * 2 < def.KichThuoc.Cols ? def.KichThuoc.Cols - 1 : 0;
        Vector2 corner = new(ground.Position.X + column * WorldView.TilePx, ground.End.Y - WorldView.TilePx);
        return new Rect2(corner + new Vector2(WorldView.TilePx - WindowPx, WorldView.TilePx - WindowPx) / 2, WindowPx, WindowPx);
    }

    /// <summary>Cửa là ô nhỏ ở cạnh dưới của nền, ngay trên ô cửa. Chỉ gọi khi có cửa.</summary>
    public static Rect2 DoorRect(CongTrinh def, Tile origin)
    {
        Tile door = def.DoorAt(origin);
        return new Rect2(door.X * WorldView.TilePx + (WorldView.TilePx - DoorWidth) / 2, door.Y * WorldView.TilePx - DoorHeight, DoorWidth, DoorHeight);
    }

    /// <summary>Lòng cửa trong hình thật: cùng cột với ô cửa, cao hơn, chừa 1 px ngưỡng cửa ở dưới. Hình nhà phải vẽ cửa khớp chỗ này để đèn tối nằm đúng trong cửa.</summary>
    private static Rect2 DoorwayRect(CongTrinh def, Tile origin)
    {
        Rect2 door = DoorRect(def, origin);
        return new Rect2(door.Position.X, door.End.Y - 1 - DoorwayHeight, DoorWidth, DoorwayHeight);
    }

    /// <summary>Mỗi món kho này nhận được một cột trong khung, theo thứ tự trong <c>mon.json</c>, cao theo lượng tồn.</summary>
    private void DrawStock(Rect2 frame, Kho def, IReadOnlyDictionary<string, int> stock)
    {
        string[] items = [.. _data.Mon.Values.Where(m => def.Loai.Contains(m.Loai)).Select(m => m.Id)];
        float columnWidth = frame.Size.X / items.Length;
        float blockHeight = frame.Size.Y / _data.CanBang.BacDong.Count;
        Vector2 foot = new(frame.Position.X, frame.End.Y);
        foreach (string item in items)
        {
            for (int i = _data.CanBang.StackHeight(stock.GetValueOrDefault(item)); i > 0; i--)
                DrawRect(new Rect2(foot.X + 1, foot.Y - i * blockHeight, columnWidth - 2, blockHeight - 1), ItemColor(item));
            foot.X += columnWidth;
        }
    }

    /// <summary>
    /// Kho có hình thật thì hàng xếp trong lòng kho, sau mặt trước để trống. Chỉ bày món đang có, theo thứ tự trong <c>mon.json</c>.
    /// Không đủ chỗ thì bày những món nhiều nhất; đủ mọi món đã có ở bảng kho.
    /// </summary>
    private void DrawStockInside(Rect2 ground, IReadOnlyDictionary<string, int> stock)
    {
        float width = ground.Size.X - 2 * PostWidth;
        HashSet<string> shown = [.. stock.Where(s => s.Value > 0).OrderByDescending(s => s.Value).ThenBy(s => s.Key, StringComparer.Ordinal).Take((int)width / StockStep).Select(s => s.Key)];
        string[] items = [.. _data.Mon.Keys.Where(shown.Contains)];
        for (int i = 0; i < items.Length; i++)
        {
            Vector2 foot = new(Mathf.Round(ground.Position.X + PostWidth + (i + 0.5f) * width / items.Length), ground.End.Y - SillHeight);
            if (_pictures.Find($"mon.{items[i]}") is { } picture) Pictures.DrawItem(this, picture, foot, _data.CanBang.StackHeight(stock[items[i]]));
            else DrawSquare(foot - new Vector2(0, LoadPx / 2f), LoadPx, ItemColor(items[i]));
        }
    }

    /// <summary>Đống hàng trên đất lớn dần theo lượng. Nhiều đống trên một ô thì chia nhau bề ngang.</summary>
    private void DrawPiles(Tile t, IReadOnlyList<TrangThaiDong> piles)
    {
        float width = (float)WorldView.TilePx / piles.Count;
        for (int i = 0; i < piles.Count; i++)
        {
            Vector2 center = new(t.X * WorldView.TilePx + (i + 0.5f) * width, (t.Y + 0.5f) * WorldView.TilePx);
            Vector2 foot = _pileFeet[piles[i].Id] = new Vector2(Mathf.Round(center.X), (t.Y + 1) * WorldView.TilePx);
            int level = _data.CanBang.StackHeight(_motion.ShownAmount(piles[i]));
            if (level == 0) continue;
            if (_pictures.Find($"mon.{piles[i].Mon}") is { } picture) Pictures.DrawItem(this, picture, foot, level);
            // Từ nửa bề ngang khi còn ít tới gần đầy khi đạt ngưỡng cao nhất.
            else DrawSquare(center, width * (3 + 4f * level / _data.CanBang.BacDong.Count) / 8, ItemColor(piles[i].Mon));
        }
    }

    /// <summary>Hàng riêng của người chơi máy chất ở một ô trên đất của họ: ba món nhiều nhất, xếp cạnh nhau.</summary>
    private void DrawOwnStocks()
    {
        if (!_data.HasBed(_data.BanDo[_sim!.Region.BanDo])) return;
        foreach (TrangThaiBanChoi b in _sim.State.BanChoi ?? [])
        {
            if (b.Kho is not { } stock || _data.BanChoi.PlotOf(b.Id) is not { } plot) continue;
            KeyValuePair<string, int>[] most = [.. stock.OrderByDescending(s => s.Value).Take(StockKindsShown)];
            for (int i = 0; i < most.Length; i++)
            {
                Vector2 foot = new((plot.Kho.X + (i + 1f) / (most.Length + 1)) * WorldView.TilePx, (plot.Kho.Y + 1) * WorldView.TilePx);
                int level = _data.CanBang.StackHeight(most[i].Value);
                if (_pictures.Find($"mon.{most[i].Key}") is { } picture) Pictures.DrawItem(this, picture, foot.Round(), level);
                else DrawSquare(foot - new Vector2(0, WorldView.TilePx / 2f), 4 + level, ItemColor(most[i].Key));
            }
        }
    }

    /// <summary>Thanh nhỏ trên công trình còn dở: người chơi máy đã đóng được mấy phần của nấc này.</summary>
    private void DrawProgress(TrangThaiCongTrinh c)
    {
        if (c.Cong is not { } done) return;
        Rect2 roof = WithRoof(c), bar = new(new Vector2(roof.GetCenter().X - ProgressWidth / 2f, roof.Position.Y - 5).Round(), new Vector2(ProgressWidth, 4));
        DrawRect(bar, new Color("#2A1A12"));
        DrawRect(new Rect2(bar.Position + Vector2.One, new Vector2((ProgressWidth - 2f) * done / _data.BanChoi.CongMoiNac, 2)), new Color("#FFD65A"));
    }

    private void DrawSquare(Vector2 center, float size, Color color) => DrawRect(new Rect2(center - new Vector2(size, size) / 2, size, size), color);

    private Color Color(string key) => new(_display.MauTam[key]);

    private Color ItemColor(string item) => Color($"mon.{item}");
}
