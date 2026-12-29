using System;
using System.Collections.Generic;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Toàn bộ chuyển động và cách vẽ của câu cá: quăng, chờ, rỉa mồi, cắn, giật, ghì, nhấc cá về tay, giật sớm và để lỡ.
/// Chỉ là chuyện nhìn; mọi mốc thời gian đều đếm theo bước của lõi cộng phần lẻ <c>part</c> để dừng khi game dừng.
/// </summary>
public sealed class FishingMotion
{
    // Thời lượng từng pha (giây).
    private const float CastBackEnd = 0.15f;
    private const float CastWhipEnd = 0.27f;
    private const float CastTouchdown = 0.40f;
    private const float CastEnd = 0.50f;
    private const float CastSplashLife = 0.35f;
    private const float NibbleWindow = 1.20f;
    private const float NibblePulse = 0.22f;
    private const float BiteBlend = 0.08f;
    private const float BitePlunge = 0.07f;
    private const float BiteRippleCycle = 0.46f;
    private const float CatchJerkEnd = 0.10f;
    private const float CatchFightEnd = 0.65f;
    private const float CatchLiftEnd = 1.05f;
    private const float CatchEnd = 1.20f;
    private const float CatchDipEnd = 1.14f;
    private const float EarlyPullEnd = 0.25f;
    private const float EarlyLiftEnd = 0.12f;
    private const float MissEnd = 0.25f;
    private const float RecastLiftEnd = 0.08f;

    // Tư thế cần câu: góc cán (rad) và độ cong ngọn (rad).
    private const float WaitBend = 0.14f;
    private const float CastBackSwing = -1.55f;
    private const float BehindSwing = -0.6f;
    private const float CastBackBend = -0.18f;
    private const float CastWhipSwing = 0.24f;
    private const float CastWhipBend = 0.36f;
    private const float BiteSwing = 0.10f;
    private const float BiteBend = 0.78f;
    private const float JerkSwing = -0.74f;
    private const float JerkBend = 1.82f;
    private const float FightEndSwing = -0.80f;
    private const float FightEndBend = 1.88f;
    private const float LiftEndSwing = -0.42f;
    private const float LiftEndBend = 0.12f;
    private const float LowerEndSwing = 0.32f;
    private const float EarlySwing = -0.42f;

    /// <summary>Quay mặt ra thì cần đang chúc xuống nước, phải hất một vòng rộng hơn mới lên quá vai.</summary>
    private const float DownRaise = 2.6f;

    private const float EarlyBend = -0.08f;

    // Hình dáng cần, dây, phao, cá và mặt nước (px).
    private const float RodButtRatio = 0.55f;
    private const float RodTipRatio = 0.45f;

    /// <summary>Đường cong đi tắt qua khuỷu nên cần càng cong trông càng ngắn; dài thêm chừng này cho mỗi rad để bù lại.</summary>
    private const float BendStretch = 0.14f;
    private const float RodThickUntil = 0.45f;
    private const float RodBaseBand = 0.35f;
    private const float RodMidBand = 0.70f;
    private const float WaterShiftPx = 3f;
    private const float FarShiftSidePx = 11f;
    private const float FarShiftUpPx = 18f;
    private const float WaitSagPx = 4.5f;
    private const float DanglePx = 6f;
    private const float CastArcPx = 14f;
    private const float EarlyArcPx = 10f;
    private const float FightDriftPx = 3.5f;
    private const float FishArcPx = 22f;
    private const float FishLoadHeightPx = 26f;
    private const float FishLineOffsetPx = 3f;
    private const float LineWidth = 0.5f;
    private const int FloatPx = 3;
    private const int FallbackFishPx = 6;
    private const int RodSamples = 32;
    private const int LineSegments = 6;

    // Màu đúng bảng tre khô, viền và nước của ART_UI_SPEC.md.
    private static readonly Color RodBaseColor = new("#A67B3C");
    private static readonly Color RodMidColor = new("#CDA254");
    private static readonly Color RodTipColor = new("#E9C87C");
    private static readonly Color RodOutlineColor = new("#2A1A12");
    private static readonly Color LineColor = new(Colors.White, 0.6f);
    private static readonly Color WaterLight = new("#B0D6D8");
    private static readonly Color WaterBright = new("#E6F5EC");

    // Đầu cần ở tư thế chờ cho từng hướng, tính từ tay cầm. Hướng xuống chếch sang phải cho khỏi che mặt.
    private static readonly Vector2 RestTipRight = new(17f, -14f);
    private static readonly Vector2 RestTipUp = new(9f, -23f);
    private static readonly Vector2 RestTipDown = new(14f, 9f);
    private static readonly float LengthSide = RestTipRight.Length();
    private static readonly float LengthUp = RestTipUp.Length();
    private static readonly float LengthDown = RestTipDown.Length();
    private static readonly float AngleRight = MathF.Atan2(RestTipRight.Y, RestTipRight.X);
    private static readonly float AngleUp = MathF.Atan2(RestTipUp.Y, RestTipUp.X);
    private static readonly float AngleDown = MathF.Atan2(RestTipDown.Y, RestTipDown.X);

    private enum Phase { None, Cast, Wait, Bite, Catch, EarlyPull, Miss }

    private readonly record struct RodPose(float Swing, float Bend, float Side = 0f);

    private readonly record struct VisualFrame(
        RodPose Rod,
        Vector2 LineEnd,
        float LineSag,
        bool DrawLine,
        bool ShowBobber,
        bool BobberSunk,
        Vector2 BobberPos,
        bool ShowFish,
        Vector2 FishPos,
        bool FishFlip);

    private sealed class Angler(int seed)
    {
        public int Seed { get; } = seed;
        public Phase Phase;
        public int StartStep;
        public int CastTouchStep = -10000;
        public int PendingStopStep;
        public Tile WaterTile;
        public CauCa? LastLine;
        public SoHang? LastHand;
        public RodPose FromRod = new(0f, WaitBend);
        public Vector2 FromBobber;
        public bool LiftBobberOnCast;
        public string? CaughtItem;
        public string? CaughtFishKey;
        public bool AddedToHand;
        public int CatchExpectedCount;
        public SoHang? HiddenHand;
        public bool RecastAfterCatch;
        public Tile RecastTile;
        public double CatchStartX;
        public double CatchStartY;
        public Huong CatchStartFacing;
        public string? CatchRegionId;
    }

    private readonly GameData _data;
    private readonly ISimulation _sim;
    private readonly Dictionary<string, Angler> _anglers = [];
    private readonly List<string> _toRemove = [];
    private readonly Vector2I[] _rodPts = new Vector2I[64];
    private readonly float[] _rodU = new float[64];
    private readonly Vector2[] _linePts = new Vector2[LineSegments + 1];
    private VillageMap _map;
    private int _day;
    private int _steps;
    private readonly float _stepsPerSecond;
    private readonly int _catchLiftSteps;
    private readonly int _catchEndSteps;
    private readonly int _castEndSteps;
    private readonly int _earlyEndSteps;
    private readonly int _missEndSteps;

    public FishingMotion(GameData data, ISimulation sim)
    {
        _data = data;
        _sim = sim;
        _map = sim.Map;
        _day = sim.State.Ngay;
        _stepsPerSecond = data.CanBang.BuocMoiGiay;
        _catchLiftSteps = Steps(CatchLiftEnd);
        _catchEndSteps = Steps(CatchEnd);
        _castEndSteps = Steps(CastEnd);
        _earlyEndSteps = Steps(EarlyPullEnd);
        _missEndSteps = Steps(MissEnd);
        SyncInitial();
    }

    /// <summary>Gọi sau mỗi bước của lõi, trước <see cref="OnEvents"/>.</summary>
    public void OnStepped()
    {
        _steps++;
        if (_map != _sim.Map || _day != _sim.State.Ngay)
        {
            (_map, _day) = (_sim.Map, _sim.State.Ngay);
            _anglers.Clear();
            SyncInitial();
            return;
        }
        FlushPendingStops();
        AdvanceAll();
    }

    public void OnEvents(IReadOnlyList<IGameEvent> events)
    {
        if (_map != _sim.Map || _day != _sim.State.Ngay)
        {
            (_map, _day) = (_sim.Map, _sim.State.Ngay);
            _anglers.Clear();
            SyncInitial();
        }
        // Dọn những người đã dừng câu từ bước trước mà không có FishCaught.
        FlushPendingStops(olderThanCurrent: true);

        foreach (IGameEvent e in events)
        {
            string id;
            IGameEvent what;
            bool isCompanion = e is CompanionDid;
            if (e is CompanionDid did)
            {
                if (did.RegionId != _sim.Region.VungId) continue;
                id = did.CompanionId;
                what = did.What;
            }
            else
            {
                id = StandingView.PlayerKey;
                what = e;
            }

            if (what is LineCast cast) HandleLineCast(id, cast.Tile, isCompanion);
            else if (what is FishBit bit) HandleFishBit(id, bit.Tile);
            else if (what is FishCaught caught) HandleFishCaught(id, caught.ItemId, caught.Tile);
        }

        SnapshotBodies();
    }

    /// <summary>Cả người ngả ra sau, nhào tới hay nhún 1 px khi câu cá.</summary>
    public Vector2 LeanOf(string id, Huong facing, float part)
    {
        if (ActiveOf(id) is not { } a) return Vector2.Zero;
        float t = Elapsed(a, part);
        Vector2 ahead = WorkMotion.Ahead(facing);
        return a.Phase switch
        {
            Phase.Cast => t < CastBackEnd ? -ahead : t < CastWhipEnd ? ahead : Vector2.Zero,
            Phase.Bite => ahead,
            Phase.EarlyPull => t < EarlyLiftEnd ? -ahead : Vector2.Zero,
            Phase.Catch => CatchLean(a, ahead, t),
            _ => Vector2.Zero,
        };
    }

    /// <summary>Hàng để vẽ trên đầu và hiện trên nhãn <c>_hand</c>: cá còn đang bay thì chưa cộng thêm.</summary>
    public SoHang? ShownHand(string id, SoHang? actual)
    {
        if (actual == null || ActiveOf(id) is not { } a) return actual;
        if (a.Phase != Phase.Catch || !a.AddedToHand || _steps - a.StartStep >= _catchLiftSteps) return actual;
        if (actual.Mon != a.CaughtItem) return actual;
        if (actual.So <= 1) return null;
        if (a.HiddenHand == null || a.HiddenHand.Mon != actual.Mon || a.HiddenHand.So != actual.So - 1)
            a.HiddenHand = actual with { So = actual.So - 1 };
        return a.HiddenHand;
    }

    /// <summary>Thêm cần, dây, phao, cá bay và mặt nước vào danh sách xếp theo chân của <see cref="StandingView"/>.</summary>
    public void Add(List<(float Foot, Action Draw)> standing, CanvasItem on, Pictures pictures, DisplayData display,
        string id, Vector2 foot, Huong facing, CauCa? line, float part)
    {
        Angler? a = ActiveOf(id);
        if (a == null)
        {
            // Vừa nạp bản lưu hoặc mới vào vùng có người đang câu sẵn.
            if (line == null) return;
            a = GetOrCreate(id);
            a.WaterTile = line.O;
            a.Phase = line.IsBiting() ? Phase.Bite : Phase.Wait;
            a.StartStep = _steps;
            a.FromRod = new RodPose(0f, WaitBend);
            a.LastLine = line;
        }
        else if (a.Phase != Phase.Catch && line == null)
        {
            _anglers.Remove(id);
            return;
        }

        Vector2 lean = LeanOf(id, facing, part);
        Vector2 hand = (foot + lean + StandingView.HandOf(facing)).Round();
        Vector2 water = WaterPoint(a.WaterTile, facing);
        VisualFrame frame = EvaluateFrame(a, line, hand, foot, facing, water, part);
        float t = Elapsed(a, part);

        // Mặt nước (vòng loang, bọt, phao) vẽ trước cần để dây nối gọn lên phao; quay lưng thì người che khúc cần gần tay.
        float waterSort = facing == Huong.Xuong ? foot.Y + 0.05f : MathF.Min(water.Y, foot.Y - 0.2f);
        standing.Add((waterSort, () => DrawWaterLayer(on, pictures, display, a, line, facing, water, frame, t, part)));

        // Quay lưng, hoặc cần đang ngả ra sau vai lúc quăng, thì người che cần.
        bool behind = facing == Huong.Len || a.Phase == Phase.Cast && frame.Rod.Swing < BehindSwing && facing != Huong.Xuong;
        float rodSort = behind ? foot.Y - 0.1f : foot.Y + 0.1f;
        standing.Add((rodSort, () => DrawRodAndLine(on, hand, facing, frame)));

        if (frame.ShowFish)
        {
            // Cá vọt lên trên không nên luôn thấy rõ ở cả bốn hướng.
            standing.Add((foot.Y + 0.2f, () => DrawFlyingFish(on, pictures, display, a, frame, t)));
        }
    }

    private void SyncInitial()
    {
        SyncBody(StandingView.PlayerKey, _sim.State.NguoiChoi);
        foreach (TrangThaiBanChoi b in _sim.State.BanChoi ?? [])
            if (b.Than.VungId == _sim.Region.VungId) SyncBody(b.Id, b.Than);
    }

    private void SyncBody(string id, TrangThaiNguoiChoi body)
    {
        if (body.CauCa is not { } line) return;
        Angler a = GetOrCreate(id);
        a.WaterTile = line.O;
        a.Phase = line.IsBiting() ? Phase.Bite : Phase.Wait;
        a.StartStep = _steps;
        a.FromRod = new RodPose(0f, WaitBend);
        a.LastLine = line;
        a.LastHand = body.Tay;
    }

    private void AdvanceAll()
    {
        _toRemove.Clear();
        foreach ((string id, Angler a) in _anglers)
        {
            TrangThaiNguoiChoi? body = BodyOf(id);
            if (body == null || body.VungId != _sim.Region.VungId)
            {
                _toRemove.Add(id);
                continue;
            }

            if (a.Phase == Phase.Catch)
            {
                // Đi khỏi chỗ, quay mặt, làm việc khác, đặt cá xuống đất hoặc hết pha thì kết thúc ngay.
                bool left = body.X != a.CatchStartX || body.Y != a.CatchStartY || body.Huong != a.CatchStartFacing
                    || body.VungId != a.CatchRegionId || body.DangLam != null;
                bool dropped = a.AddedToHand && (body.Tay == null || body.Tay.Mon != a.CaughtItem || body.Tay.So < a.CatchExpectedCount);
                if (left || dropped)
                {
                    _toRemove.Add(id);
                    continue;
                }
                int catchAge = _steps - a.StartStep;
                if (a.RecastAfterCatch && catchAge >= _catchLiftSteps)
                {
                    // Người chơi máy câu tiếp: nhấc cá vào tay xong thì nối liền sang pha quăng mới.
                    if (body.CauCa == null)
                    {
                        _toRemove.Add(id);
                        continue;
                    }
                    a.FromRod = CatchLiftPose(1f);
                    a.WaterTile = a.RecastTile;
                    a.LiftBobberOnCast = false;
                    a.RecastAfterCatch = false;
                    a.AddedToHand = false;
                    a.CaughtItem = null;
                    a.CaughtFishKey = null;
                    a.HiddenHand = null;
                    a.Phase = Phase.Cast;
                    a.StartStep = _steps;
                    a.CastTouchStep = _steps + Steps(CastTouchdown);
                    continue;
                }
                if (catchAge >= _catchEndSteps) _toRemove.Add(id);
                continue;
            }

            if (body.CauCa == null)
            {
                // Có thể sự kiện FishCaught của người chơi máy sắp tới ngay sau OnStepped trong cùng bước này.
                if (a.PendingStopStep == 0) a.PendingStopStep = _steps;
                continue;
            }

            a.PendingStopStep = 0;
            int age = _steps - a.StartStep;
            if (a.Phase == Phase.EarlyPull && age >= _earlyEndSteps)
            {
                a.FromRod = new RodPose(EarlySwing, EarlyBend);
                a.LiftBobberOnCast = false;
                a.Phase = Phase.Cast;
                a.StartStep = _steps;
                a.CastTouchStep = _steps + Steps(CastTouchdown);
            }
            else if (a.Phase == Phase.Miss && age >= _missEndSteps)
            {
                a.FromRod = new RodPose(0f, WaitBend);
                a.FromBobber = WaterPoint(a.WaterTile, body.Huong);
                a.LiftBobberOnCast = true;
                a.Phase = Phase.Cast;
                a.StartStep = _steps;
                a.CastTouchStep = _steps + Steps(CastTouchdown);
            }
            else if (a.Phase == Phase.Cast && age >= _castEndSteps)
            {
                a.Phase = Phase.Wait;
                a.StartStep = _steps;
            }
        }
        for (int i = 0; i < _toRemove.Count; i++) _anglers.Remove(_toRemove[i]);
    }

    private void FlushPendingStops(bool olderThanCurrent = false)
    {
        _toRemove.Clear();
        foreach ((string id, Angler a) in _anglers)
            if (a.PendingStopStep > 0 && (!olderThanCurrent || a.PendingStopStep < _steps)) _toRemove.Add(id);
        for (int i = 0; i < _toRemove.Count; i++) _anglers.Remove(_toRemove[i]);
    }

    private Angler? ActiveOf(string id)
    {
        if (!_anglers.TryGetValue(id, out Angler? a)) return null;
        if (a.PendingStopStep > 0)
        {
            _anglers.Remove(id);
            return null;
        }
        return a;
    }

    private void HandleLineCast(string id, Tile tile, bool isCompanion)
    {
        Angler a = GetOrCreate(id);
        a.PendingStopStep = 0;

        // Người chơi máy giật được cá và thả tiếp trong cùng một bước: giữ pha giật-nhấc cho tới khi cá về tay rồi mới quăng lại.
        if (isCompanion && a.Phase == Phase.Catch && a.StartStep == _steps)
        {
            a.RecastAfterCatch = true;
            a.RecastTile = tile;
            return;
        }

        CauCa? prev = a.LastLine;
        TrangThaiNguoiChoi? body = BodyOf(id);
        Huong facing = body?.Huong ?? Huong.Xuong;
        Vector2 water = WaterPoint(tile, facing);

        // Giữ đúng tư thế hiện tại của cần để pha sau nối liền không nhảy.
        RodPose currentRod = CurrentRodPose(a, prev, part: 0f);
        a.WaterTile = tile;
        a.RecastAfterCatch = false;
        a.AddedToHand = false;
        a.CaughtItem = null;
        a.CaughtFishKey = null;
        a.HiddenHand = null;

        if (prev == null || a.Phase == Phase.Catch)
        {
            // Thả mới, hoặc bấm E thả tiếp khi cá còn đang bay: cá vào tay ngay và quăng luôn.
            a.FromRod = a.Phase == Phase.Catch ? currentRod : new RodPose(0f, WaitBend);
            a.LiftBobberOnCast = false;
            a.Phase = Phase.Cast;
            a.StartStep = _steps;
            a.CastTouchStep = _steps + Steps(CastTouchdown);
        }
        else if (prev.Cho > 0)
        {
            // Giật sớm khi phao chưa chìm.
            a.FromRod = currentRod;
            a.FromBobber = water;
            a.Phase = Phase.EarlyPull;
            a.StartStep = _steps;
        }
        else
        {
            // Để lỡ, cá đi mất, lõi tự thả lại.
            a.FromRod = currentRod;
            a.FromBobber = water;
            a.Phase = Phase.Miss;
            a.StartStep = _steps;
        }
    }

    private void HandleFishBit(string id, Tile tile)
    {
        Angler a = GetOrCreate(id);
        a.PendingStopStep = 0;
        a.RecastAfterCatch = false;
        a.FromRod = CurrentRodPose(a, a.LastLine, part: 0f);
        a.WaterTile = tile;
        a.Phase = Phase.Bite;
        a.StartStep = _steps;
    }

    private void HandleFishCaught(string id, string itemId, Tile tile)
    {
        Angler a = GetOrCreate(id);
        a.PendingStopStep = 0;
        a.RecastAfterCatch = false;
        TrangThaiNguoiChoi? body = BodyOf(id);
        a.FromRod = CurrentRodPose(a, a.LastLine, part: 0f);
        a.WaterTile = tile;
        a.CaughtItem = itemId;
        a.CaughtFishKey = $"mon.{itemId}";
        a.HiddenHand = null;
        a.Phase = Phase.Catch;
        a.StartStep = _steps;
        a.LastLine = null;

        if (body != null)
        {
            // Chỉ ẩn cá trên tay khi con vừa câu thật sự đã cộng vào tay (không phải rơi xuống đất vì khác loài).
            SoHang? now = body.Tay;
            SoHang? before = a.LastHand;
            a.AddedToHand = now != null && now.Mon == itemId && now.So == (before?.Mon == itemId ? before.So : 0) + 1;
            a.CatchExpectedCount = now?.So ?? 0;
            a.CatchStartX = body.X;
            a.CatchStartY = body.Y;
            a.CatchStartFacing = body.Huong;
            a.CatchRegionId = body.VungId;
        }
    }

    private void SnapshotBodies()
    {
        SnapshotOne(StandingView.PlayerKey, _sim.State.NguoiChoi);
        foreach (TrangThaiBanChoi b in _sim.State.BanChoi ?? [])
            if (b.Than.VungId == _sim.Region.VungId) SnapshotOne(b.Id, b.Than);
    }

    private void SnapshotOne(string id, TrangThaiNguoiChoi body)
    {
        if (!_anglers.TryGetValue(id, out Angler? a)) return;
        a.LastLine = body.CauCa;
        a.LastHand = body.Tay;
        // Nếu người chơi đặt cá vừa câu xuống đất (Q) khi cá còn bay thì kết thúc ngay, tránh vừa bay vừa nằm đất.
        if (a.Phase == Phase.Catch && a.AddedToHand && (body.Tay == null || body.Tay.Mon != a.CaughtItem || body.Tay.So < a.CatchExpectedCount))
            _anglers.Remove(id);
    }

    private Angler GetOrCreate(string id)
    {
        if (!_anglers.TryGetValue(id, out Angler? a))
        {
            a = new Angler(StableHash(id));
            TrangThaiNguoiChoi? body = BodyOf(id);
            a.LastHand = body?.Tay;
            _anglers[id] = a;
        }
        return a;
    }

    private TrangThaiNguoiChoi? BodyOf(string id)
    {
        if (id == StandingView.PlayerKey) return _sim.State.NguoiChoi;
        IReadOnlyList<TrangThaiBanChoi>? list = _sim.State.BanChoi;
        if (list == null) return null;
        for (int i = 0; i < list.Count; i++)
            if (list[i].Id == id) return list[i].Than;
        return null;
    }

    private RodPose CurrentRodPose(Angler a, CauCa? line, float part)
    {
        float t = Elapsed(a, part);
        return a.Phase switch
        {
            Phase.Cast => CastRodPose(a, t),
            Phase.Wait => WaitRodPose(a, line, part),
            Phase.Bite => BiteRodPose(a, t),
            Phase.Catch => CatchRodPose(a, t),
            Phase.EarlyPull => EarlyPullRodPose(a, t),
            Phase.Miss => MissRodPose(a, t),
            _ => new RodPose(0f, WaitBend),
        };
    }

    private VisualFrame EvaluateFrame(Angler a, CauCa? line, Vector2 hand, Vector2 foot, Huong facing, Vector2 water, float part)
    {
        float t = Elapsed(a, part);
        return a.Phase switch
        {
            Phase.Cast => EvaluateCast(a, hand, facing, water, t),
            Phase.Wait => EvaluateWait(a, line, water, part),
            Phase.Bite => EvaluateBite(a, water, t),
            Phase.Catch => EvaluateCatch(a, foot, facing, water, t),
            Phase.EarlyPull => EvaluateEarlyPull(a, hand, facing, water, t),
            Phase.Miss => EvaluateMiss(a, water, t),
            _ => new VisualFrame(new RodPose(0f, WaitBend), water, WaitSagPx, true, true, false, water, false, Vector2.Zero, false),
        };
    }

    private VisualFrame EvaluateCast(Angler a, Vector2 hand, Huong facing, Vector2 water, float t)
    {
        RodPose rod = CastRodPose(a, t);
        Vector2 tip = RodTipOf(hand, facing, rod);
        Vector2 ahead = WorkMotion.Ahead(facing);

        if (t < CastBackEnd)
        {
            float u = t / CastBackEnd;
            // Dây ngắn đung đưa ở đầu cần khi ngả ra sau vai.
            Vector2 dangle = tip + new Vector2(-ahead.X * 2f * u, DanglePx);
            bool lifting = a.LiftBobberOnCast && t < RecastLiftEnd;
            float liftU = lifting ? EaseOutCubic(t / RecastLiftEnd) : 1f;
            Vector2 bobber = lifting ? a.FromBobber.Lerp(dangle, liftU) : dangle;
            float sag = lifting ? Mathf.Lerp(WaitSagPx, 1f, liftU) : 1f;
            return new VisualFrame(rod, bobber, sag, true, true, false, bobber, false, Vector2.Zero, false);
        }

        if (t < CastTouchdown)
        {
            // Phao rời đầu cần ở khoảng giữa cú vụt và bay vòng cung xuống nước.
            float launchAt = CastBackEnd + (CastWhipEnd - CastBackEnd) * 0.35f;
            if (t < launchAt)
            {
                float w = (t - CastBackEnd) / (launchAt - CastBackEnd);
                Vector2 bobber = tip + new Vector2(-ahead.X * Mathf.Lerp(2f, 1.5f, w), DanglePx * Mathf.Lerp(1f, 0.8f, w));
                return new VisualFrame(rod, bobber, 1f, true, true, false, bobber, false, Vector2.Zero, false);
            }
            float u = Mathf.Clamp((t - launchAt) / (CastTouchdown - launchAt), 0f, 1f);
            Vector2 launchTip = RodTipOf(hand, facing, CastRodPose(a, launchAt)) + new Vector2(-ahead.X * 1.5f, DanglePx * 0.8f);
            Vector2 bobberPos = launchTip.Lerp(water, u) + new Vector2(0f, -4f * CastArcPx * u * (1f - u));
            return new VisualFrame(rod, bobberPos, Mathf.Lerp(1f, 1.5f, u), true, true, false, bobberPos, false, Vector2.Zero, false);
        }

        // Sau khi chạm nước: phao nhún nhẹ rồi nổi bình thường, dây bắt đầu võng về tư thế chờ.
        float after = Mathf.Clamp((t - CastTouchdown) / (CastEnd - CastTouchdown), 0f, 1f);
        float settleDip = MathF.Sin(after * MathF.PI) * (1f - after) * 1.5f;
        Vector2 landed = water + new Vector2(0f, settleDip);
        return new VisualFrame(rod, landed, Mathf.Lerp(1.5f, WaitSagPx, EaseOutCubic(after)), true, true, false, landed, false, Vector2.Zero, false);
    }

    private RodPose CastRodPose(Angler a, float t)
    {
        if (t < CastBackEnd)
        {
            float u = EaseOutQuad(t / CastBackEnd);
            return new RodPose(
                Mathf.Lerp(a.FromRod.Swing, CastBackSwing, u),
                Mathf.Lerp(a.FromRod.Bend, CastBackBend, u),
                Mathf.Lerp(a.FromRod.Side, 0f, u));
        }
        if (t < CastWhipEnd)
        {
            float u = (t - CastBackEnd) / (CastWhipEnd - CastBackEnd);
            // Vụt nhanh tới trước; ngọn trễ lại rồi bật quá đà ở cuối cú vụt.
            float swing = Mathf.Lerp(CastBackSwing, CastWhipSwing, EaseOutCubic(u));
            float lag = -0.58f * MathF.Sin(u * MathF.PI);
            float bend = Mathf.Lerp(CastBackBend, CastWhipBend, u * u) + lag;
            return new RodPose(swing, bend);
        }
        float v = Mathf.Clamp((t - CastWhipEnd) / (CastEnd - CastWhipEnd), 0f, 1f);
        float decay = (1f - v) * (1f - v);
        float ring = MathF.Cos(v * MathF.PI * 2.5f);
        return new RodPose(CastWhipSwing * decay * ring, WaitBend + (CastWhipBend - WaitBend) * decay * ring);
    }

    private VisualFrame EvaluateWait(Angler a, CauCa? line, Vector2 water, float part)
    {
        float settle = Mathf.Clamp(Elapsed(a, part) / 0.20f, 0f, 1f);
        float timeSec = (_steps + part) / _stepsPerSecond;
        float bob = MathF.Sin(timeSec * 3.8f + (a.Seed & 15)) * 0.8f * settle;
        float nibbleDip = NibbleStrength(a, line, part);
        RodPose rod = WaitRodPose(a, line, part);
        // Rỉa mồi chỉ nhún 1 px, không chìm hẳn.
        Vector2 bobber = water + new Vector2(0f, nibbleDip > 0f ? MathF.Round(nibbleDip) : bob);
        float sag = Mathf.Lerp(WaitSagPx, 1.8f, nibbleDip);
        return new VisualFrame(rod, bobber, sag, true, true, false, bobber, false, Vector2.Zero, false);
    }

    private RodPose WaitRodPose(Angler a, CauCa? line, float part)
    {
        float settle = Mathf.Clamp(Elapsed(a, part) / 0.20f, 0f, 1f);
        float timeSec = (_steps + part) / _stepsPerSecond;
        float breath = MathF.Sin(timeSec * 2.1f + (a.Seed & 31)) * settle;
        float nibble = NibbleStrength(a, line, part);
        return new RodPose(breath * 0.015f, WaitBend + breath * 0.02f + nibble * 0.14f);
    }

    private VisualFrame EvaluateBite(Angler a, Vector2 water, float t)
    {
        RodPose rod = BiteRodPose(a, t);
        float blend = EaseOutCubic(Mathf.Clamp(t / BiteBlend, 0f, 1f));
        float jitter = HashSigned(a.Seed, _steps / 2, 11) * 0.6f * blend;
        Vector2 entry = water + new Vector2(jitter, 1f * blend);
        // Dây giật thẳng trong 0.08 giây đầu; phao chìm mất (chỉ thoáng hình chìm ở vài khung đầu lúc bị kéo xuống).
        return new VisualFrame(rod, entry, Mathf.Lerp(WaitSagPx, 0f, blend), true, t < BitePlunge, true, entry, false, Vector2.Zero, false);
    }

    private RodPose BiteRodPose(Angler a, float t)
    {
        float u = EaseOutCubic(Mathf.Clamp(t / BiteBlend, 0f, 1f));
        float vibe = HashSigned(a.Seed, _steps / 2, 13) * 0.09f * u;
        return new RodPose(
            Mathf.Lerp(a.FromRod.Swing, BiteSwing, u),
            Mathf.Lerp(a.FromRod.Bend, BiteBend, u) + vibe,
            Mathf.Lerp(a.FromRod.Side, HashSigned(a.Seed, _steps / 2, 17) * 0.5f, u));
    }

    private VisualFrame EvaluateCatch(Angler a, Vector2 foot, Huong facing, Vector2 water, float t)
    {
        RodPose rod = CatchRodPose(a, t);

        if (t < CatchJerkEnd)
        {
            return new VisualFrame(rod, water, 0f, true, false, true, water, false, Vector2.Zero, false);
        }

        if (t < CatchFightEnd)
        {
            Vector2 pullPoint = FightWaterPoint(a, facing, water, (t - CatchJerkEnd) / (CatchFightEnd - CatchJerkEnd));
            return new VisualFrame(rod, pullPoint, 0f, true, false, true, pullPoint, false, Vector2.Zero, false);
        }

        if (_steps - a.StartStep < _catchLiftSteps)
        {
            float u = Mathf.Clamp((t - CatchFightEnd) / (CatchLiftEnd - CatchFightEnd), 0f, 1f);
            Vector2 from = FightWaterPoint(a, facing, water, 1f);
            // Đáp đúng chân hình món trên đầu người chơi (FrameBodyPx = 26) để lúc vào tay không bị nhảy hình.
            Vector2 to = foot + new Vector2(0f, -FishLoadHeightPx);
            float wriggle = MathF.Sin(u * MathF.PI * 6f) * (1f - u * 0.6f);
            Vector2 fishPos = from.Lerp(to, EaseOutQuad(u)) + new Vector2(wriggle, -4f * FishArcPx * u * (1f - u));
            Vector2 lineEnd = fishPos + new Vector2(0f, -FishLineOffsetPx * u);
            bool flip = ((int)(u * 8f) + (a.Seed & 1)) % 2 == 0;
            return new VisualFrame(rod, lineEnd, 1.5f * u, true, false, true, water, true, fishPos, flip);
        }

        // Xong: cá đã vào tay, hạ cần xuống rồi thôi.
        return new VisualFrame(rod, Vector2.Zero, 0f, false, false, false, Vector2.Zero, false, Vector2.Zero, false);
    }

    private RodPose CatchRodPose(Angler a, float t)
    {
        if (t < CatchJerkEnd) return CatchJerkPose(a, t / CatchJerkEnd);
        if (t < CatchFightEnd) return CatchFightPose(a, (t - CatchJerkEnd) / (CatchFightEnd - CatchJerkEnd));
        if (t < CatchLiftEnd) return CatchLiftPose((t - CatchFightEnd) / (CatchLiftEnd - CatchFightEnd));
        return CatchDonePose((t - CatchLiftEnd) / (CatchEnd - CatchLiftEnd));
    }

    private static RodPose CatchJerkPose(Angler a, float u)
    {
        float e = EaseOutCubic(Mathf.Clamp(u, 0f, 1f));
        return new RodPose(
            Mathf.Lerp(a.FromRod.Swing, JerkSwing, e),
            Mathf.Lerp(a.FromRod.Bend, JerkBend, e),
            Mathf.Lerp(a.FromRod.Side, 0f, e));
    }

    private RodPose CatchFightPose(Angler a, float u)
    {
        u = Mathf.Clamp(u, 0f, 1f);
        // Nhả ra một chút ở giữa rồi kéo căng lại hơn ở cuối pha ghì.
        float give = 0.32f * MathF.Sin(u * MathF.PI * 1.4f) * (1f - u);
        float swing = Mathf.Lerp(JerkSwing, FightEndSwing, u) + give;
        float bend = Mathf.Lerp(JerkBend, FightEndBend, u) - give * 0.6f;
        float env = MathF.Sin(u * MathF.PI);
        float tremor = HashSigned(a.Seed, _steps / 2, 23) * 0.11f * env;
        float side = MathF.Sin(u * MathF.PI * 3.5f + (a.Seed & 7)) * 1.2f * env;
        return new RodPose(swing, bend + tremor, side);
    }

    private static RodPose CatchLiftPose(float u)
    {
        u = Mathf.Clamp(u, 0f, 1f);
        float decay = (1f - u) * (1f - u);
        // Bật thẳng lại nhanh, quá đà ra sau rồi rung tắt dần.
        float swing = Mathf.Lerp(FightEndSwing, LiftEndSwing, EaseOutCubic(u)) + 0.10f * decay * MathF.Sin(u * MathF.PI * 2f);
        float bend = LiftEndBend + (FightEndBend - LiftEndBend) * decay * MathF.Cos(u * MathF.PI * 2.5f);
        return new RodPose(swing, bend);
    }

    private static RodPose CatchDonePose(float u)
    {
        float e = EaseOutQuad(Mathf.Clamp(u, 0f, 1f));
        return new RodPose(Mathf.Lerp(LiftEndSwing, LowerEndSwing, e), Mathf.Lerp(LiftEndBend, WaitBend, e));
    }

    private Vector2 CatchLean(Angler a, Vector2 ahead, float t)
    {
        if (t < CatchJerkEnd) return -ahead * 2f;
        if (t < CatchFightEnd)
        {
            Vector2 perp = new(-ahead.Y, ahead.X);
            float jitter = HashSigned(a.Seed, _steps / 3, 29) > 0f ? 1f : 0f;
            return -ahead * 2f + perp * (jitter * (HashSigned(a.Seed, _steps / 3, 31) >= 0f ? 1f : -1f));
        }
        if (t < CatchLiftEnd)
        {
            float u = (t - CatchFightEnd) / 0.18f;
            return u < 0.5f ? -ahead * 2f : u < 1f ? -ahead : Vector2.Zero;
        }
        return t < CatchDipEnd ? Vector2.Down : Vector2.Zero;
    }

    private VisualFrame EvaluateEarlyPull(Angler a, Vector2 hand, Huong facing, Vector2 water, float t)
    {
        RodPose rod = EarlyPullRodPose(a, t);
        Vector2 tip = RodTipOf(hand, facing, rod);
        Vector2 target = tip + new Vector2(0f, DanglePx);
        float u = EaseOutQuad(Mathf.Clamp(t / EarlyPullEnd, 0f, 1f));
        // Phao bật khỏi mặt nước không có cá rồi bay về đầu cần để quăng lại.
        Vector2 bobber = water.Lerp(target, u) + new Vector2(0f, -4f * EarlyArcPx * u * (1f - u));
        return new VisualFrame(rod, bobber, 1.5f * (1f - u), true, true, false, bobber, false, Vector2.Zero, false);
    }

    private static RodPose EarlyPullRodPose(Angler a, float t)
    {
        float u = EaseOutCubic(Mathf.Clamp(t / EarlyLiftEnd, 0f, 1f));
        if (t < EarlyLiftEnd)
            return new RodPose(
                Mathf.Lerp(a.FromRod.Swing, EarlySwing, u),
                Mathf.Lerp(a.FromRod.Bend, 0.22f, u),
                Mathf.Lerp(a.FromRod.Side, 0f, u));
        float v = Mathf.Clamp((t - EarlyLiftEnd) / (EarlyPullEnd - EarlyLiftEnd), 0f, 1f);
        return new RodPose(EarlySwing, Mathf.Lerp(0.22f, EarlyBend, EaseOutQuad(v)));
    }

    private VisualFrame EvaluateMiss(Angler a, Vector2 water, float t)
    {
        RodPose rod = MissRodPose(a, t);
        float u = Mathf.Clamp(t / MissEnd, 0f, 1f);
        // Phao nổi bật lên rồi lắng xuống mặt nước.
        float pop = -3.5f * MathF.Sin(u * MathF.PI) * (1f - u * 0.4f);
        Vector2 bobber = water + new Vector2(0f, pop);
        return new VisualFrame(rod, bobber, Mathf.Lerp(0f, WaitSagPx, u), true, true, false, bobber, false, Vector2.Zero, false);
    }

    private static RodPose MissRodPose(Angler a, float t)
    {
        float u = Mathf.Clamp(t / MissEnd, 0f, 1f);
        float decay = (1f - u) * (1f - u);
        // Hết cá kéo nên ngọn cần nảy bật lại rồi rung tắt dần.
        float swing = a.FromRod.Swing * (1f - EaseOutQuad(u));
        float bend = WaitBend + (a.FromRod.Bend - WaitBend) * decay * MathF.Cos(u * MathF.PI * 2f);
        return new RodPose(swing, bend, a.FromRod.Side * (1f - u));
    }

    private Vector2 FightWaterPoint(Angler a, Huong facing, Vector2 water, float u)
    {
        u = Mathf.Clamp(u, 0f, 1f);
        Vector2 ahead = WorkMotion.Ahead(facing);
        Vector2 perp = new(-ahead.Y, ahead.X);
        float ramp = MathF.Sin(MathF.Min(1f, u * 4f) * MathF.PI * 0.5f);
        float drift = MathF.Sin(u * MathF.PI * 3.5f + (a.Seed & 7) * 0.7f) * FightDriftPx * ramp;
        float surge = MathF.Sin(u * MathF.PI * 2f) * 1.2f * ramp;
        return water + perp * drift + ahead * surge;
    }

    /// <summary>Độ nhún rỉa mồi từ 0 tới 1 trong 1.2 giây cuối trước khi phao chìm.</summary>
    private float NibbleStrength(Angler a, CauCa? line, float part)
    {
        if (line == null || line.Cho <= 0) return 0f;
        float left = (line.Cho - part) / _stepsPerSecond;
        if (left <= 0f || left > NibbleWindow) return 0f;
        float into = NibbleWindow - left;
        int count = (Hash(a.Seed, a.StartStep, 5) & 1) == 0 ? 3 : 2;
        for (int i = 0; i < count; i++)
        {
            float at = NibbleAt(count, i);
            if (into >= at && into < at + NibblePulse)
                return MathF.Sin((into - at) / NibblePulse * MathF.PI);
        }
        return 0f;
    }

    private static float NibbleAt(int count, int index) => count == 2
        ? (index == 0 ? 0.24f : 0.72f)
        : (index == 0 ? 0.14f : index == 1 ? 0.52f : 0.88f);

    private void DrawWaterLayer(CanvasItem on, Pictures pictures, DisplayData display, Angler a, CauCa? line,
        Huong facing, Vector2 water, VisualFrame frame, float t, float part)
    {
        // Vòng loang và tóe nước khi phao vừa chạm mặt nước sau cú quăng.
        if (a.Phase == Phase.Cast && t >= CastTouchdown)
            DrawLandingSplash(on, a, water, t - CastTouchdown);
        else if (a.Phase == Phase.Wait)
        {
            float sinceTouch = (_steps - a.CastTouchStep + part) / _stepsPerSecond;
            if (sinceTouch >= 0f && sinceTouch < CastSplashLife)
                DrawLandingSplash(on, a, water, sinceTouch);
            DrawNibbleRipples(on, a, line, water, part);
        }
        else if (a.Phase == Phase.Bite)
        {
            for (int i = 0; i < 2; i++)
            {
                float u = (t / BiteRippleCycle + i * 0.5f) % 1f;
                DrawRipple(on, water, Mathf.Lerp(2f, 7f, u), u < 0.45f ? WaterBright : WaterLight);
            }
        }
        else if (a.Phase == Phase.EarlyPull)
        {
            float u = Mathf.Clamp(t / EarlyPullEnd, 0f, 1f);
            DrawRipple(on, water, Mathf.Lerp(2f, 5.5f, u), u < 0.4f ? WaterBright : WaterLight);
            DrawSplashDrops(on, a.Seed, a.StartStep, water, t, 3, 9f, 18f);
        }
        else if (a.Phase == Phase.Miss)
        {
            float u = Mathf.Clamp(t / MissEnd, 0f, 1f);
            DrawRipple(on, water, Mathf.Lerp(2f, 5f, u), u < 0.4f ? WaterBright : WaterLight);
        }
        else if (a.Phase == Phase.Catch)
        {
            DrawCatchWater(on, a, facing, water, t);
        }

        if (frame.ShowBobber) DrawBobber(on, pictures, display, frame.BobberPos, frame.BobberSunk);
    }

    private void DrawLandingSplash(CanvasItem on, Angler a, Vector2 water, float age)
    {
        float u = Mathf.Clamp(age / CastSplashLife, 0f, 1f);
        DrawRipple(on, water, Mathf.Lerp(2f, 6f, u), u < 0.4f ? WaterBright : WaterLight);
        DrawSplashDrops(on, a.Seed, a.CastTouchStep, water, age, 3, 8f, 16f);
    }

    private void DrawNibbleRipples(CanvasItem on, Angler a, CauCa? line, Vector2 water, float part)
    {
        if (line == null || line.Cho <= 0) return;
        float left = (line.Cho - part) / _stepsPerSecond;
        if (left <= 0f || left > NibbleWindow) return;
        float into = NibbleWindow - left;
        int count = (Hash(a.Seed, a.StartStep, 5) & 1) == 0 ? 3 : 2;
        for (int i = 0; i < count; i++)
        {
            float age = into - NibbleAt(count, i);
            if (age >= 0f && age < 0.28f)
            {
                float u = age / 0.28f;
                DrawRipple(on, water, Mathf.Lerp(2f, 4.5f, u), u < 0.45f ? WaterBright : WaterLight);
            }
        }
    }

    private void DrawCatchWater(CanvasItem on, Angler a, Huong facing, Vector2 water, float t)
    {
        // Giật: tóe nước mạnh.
        if (t < 0.34f)
        {
            float u = Mathf.Clamp(t / 0.34f, 0f, 1f);
            DrawRipple(on, water, Mathf.Lerp(2f, 8.5f, u), u < 0.4f ? WaterBright : WaterLight);
            DrawSplashDrops(on, a.Seed, a.StartStep, water, t, 5, 14f, 28f);
        }

        // Ghì: đầu dây chạy qua lại, mặt nước sủi bọt.
        if (t >= CatchJerkEnd && t < CatchFightEnd)
        {
            float u = (t - CatchJerkEnd) / (CatchFightEnd - CatchJerkEnd);
            Vector2 at = FightWaterPoint(a, facing, water, u);
            float ringU = (t * 4.5f) % 1f;
            DrawRipple(on, at, Mathf.Lerp(2f, 5f, ringU), ringU < 0.45f ? WaterBright : WaterLight);
            DrawFoam(on, a.Seed, at);
        }

        // Nhấc: mặt nước loang vòng lớn chỗ cá vọt lên.
        if (t >= CatchFightEnd && t < CatchFightEnd + 0.45f)
        {
            float u = (t - CatchFightEnd) / 0.45f;
            Vector2 exit = FightWaterPoint(a, facing, water, 1f);
            DrawRipple(on, exit, Mathf.Lerp(3f, 11f, u), u < 0.35f ? WaterBright : WaterLight);
            DrawSplashDrops(on, a.Seed, a.StartStep + 7, exit, t - CatchFightEnd, 4, 12f, 24f);
        }
    }

    private void DrawRodAndLine(CanvasItem on, Vector2 hand, Huong facing, VisualFrame frame)
    {
        int count = BuildRodPixels(hand, facing, frame.Rod);
        if (count == 0) return;

        if (frame.DrawLine)
        {
            Vector2 tip = new(_rodPts[count - 1].X + 0.5f, _rodPts[count - 1].Y + 0.5f);
            DrawFishingLine(on, tip, frame.LineEnd, frame.LineSag);
        }

        // Vẽ viền tối một phía dưới trước, rồi vẽ thân tre đè lên để không bị viền cắt đứt.
        for (int i = 0; i < count; i++)
        {
            Vector2I off = OutlineOffset(i, count, facing);
            on.DrawRect(new Rect2(_rodPts[i].X + off.X, _rodPts[i].Y + off.Y, 1, 1), RodOutlineColor);
        }
        for (int i = 0; i < count; i++)
        {
            float u = _rodU[i];
            Color color = u < RodBaseBand ? RodBaseColor : u < RodMidBand ? RodMidColor : RodTipColor;
            if (u < RodThickUntil)
            {
                Vector2I thick = ThickOffset(i, count, facing);
                on.DrawRect(new Rect2(_rodPts[i].X + thick.X, _rodPts[i].Y + thick.Y, 1, 1), color);
            }
            on.DrawRect(new Rect2(_rodPts[i].X, _rodPts[i].Y, 1, 1), color);
        }
    }

    private void DrawFishingLine(CanvasItem on, Vector2 from, Vector2 to, float sag)
    {
        Vector2 mid = (from + to) * 0.5f + new Vector2(0f, sag);
        for (int i = 0; i <= LineSegments; i++)
        {
            float u = (float)i / LineSegments;
            float inv = 1f - u;
            _linePts[i] = inv * inv * from + 2f * inv * u * mid + u * u * to;
        }
        on.DrawPolyline(_linePts, LineColor, LineWidth);
    }

    private void DrawBobber(CanvasItem on, Pictures pictures, DisplayData display, Vector2 pos, bool sunk)
    {
        Vector2 at = pos.Round();
        if (pictures.Find("phao") is { } bob)
        {
            Vector2 size = new(bob.GetWidth() / 2f, bob.GetHeight());
            on.DrawTextureRectRegion(bob, new Rect2((at - size / 2f).Round(), size), new Rect2(sunk ? size.X : 0f, 0f, size));
        }
        else
        {
            Color color = new(display.MauTam["phao"]);
            on.DrawRect(new Rect2(at - new Vector2(FloatPx / 2, FloatPx / 2), FloatPx, sunk ? 1 : FloatPx), color);
        }
    }

    private void DrawFlyingFish(CanvasItem on, Pictures pictures, DisplayData display, Angler a, VisualFrame frame, float t)
    {
        Vector2 at = frame.FishPos.Round();
        if (a.CaughtFishKey != null && pictures.Find(a.CaughtFishKey) is { } picture)
        {
            Vector2 size = new(WorldView.TilePx, picture.GetHeight());
            // Gốc ở điểm giữa cạnh dưới giống Pictures.DrawColumn để lúc cá vào tay trùng khít từng điểm ảnh.
            Vector2 corner = (at - new Vector2(size.X / 2f, size.Y)).Round();
            // Godot lật hình tại chỗ khi bề rộng âm, nên góc giữ nguyên.
            Rect2 dest = new(corner, new Vector2(frame.FishFlip ? -size.X : size.X, size.Y));
            on.DrawTextureRectRegion(picture, dest, new Rect2(0, 0, size));
        }
        else if (a.CaughtFishKey != null)
        {
            Color color = new(display.MauTam.GetValueOrDefault(a.CaughtFishKey, "#E6F5EC"));
            on.DrawRect(new Rect2(at - new Vector2(FallbackFishPx / 2f, FallbackFishPx), FallbackFishPx, FallbackFishPx), color);
        }

        // Vài giọt nước nhỏ rơi từ cá khi đang bay.
        float liftAge = t - CatchFightEnd;
        for (int i = 0; i < 3; i++)
        {
            float dropAge = liftAge - i * 0.09f;
            if (dropAge < 0f || dropAge > 0.20f) continue;
            float dx = HashSigned(a.Seed, a.StartStep + i, 41) * 3f;
            float dy = dropAge * 26f - FishLineOffsetPx + 2f;
            on.DrawRect(new Rect2(MathF.Round(at.X + dx), MathF.Round(at.Y + dy), 1, 1), i == 0 ? WaterBright : WaterLight);
        }
    }

    /// <summary>Vòng loang bẹt nằm ngang (cao bằng nửa rộng), vẽ bằng chấm 1 px không khử răng cưa.</summary>
    private static void DrawRipple(CanvasItem on, Vector2 center, float rx, Color color)
    {
        float ry = rx * 0.5f;
        int steps = Math.Clamp((int)(rx * 10f), 16, 64);
        int lastX = int.MinValue, lastY = int.MinValue, firstX = int.MinValue, firstY = int.MinValue;
        for (int i = 0; i < steps; i++)
        {
            float angle = i * Mathf.Tau / steps;
            int x = (int)MathF.Round(center.X + rx * MathF.Cos(angle));
            int y = (int)MathF.Round(center.Y + ry * MathF.Sin(angle));
            if (x == lastX && y == lastY) continue;
            if (i == steps - 1 && x == firstX && y == firstY) continue;
            if (firstX == int.MinValue) (firstX, firstY) = (x, y);
            (lastX, lastY) = (x, y);
            on.DrawRect(new Rect2(x, y, 1, 1), color);
        }
    }

    private void DrawSplashDrops(CanvasItem on, int seed, int stepSeed, Vector2 origin, float age, int count, float spread, float lift)
    {
        if (age < 0f || age > 0.30f) return;
        const float gravity = 150f;
        for (int i = 0; i < count; i++)
        {
            float vx = HashSigned(seed, stepSeed + i, 53) * spread;
            float vy = -(lift * (0.65f + Hash01(seed, stepSeed + i, 59) * 0.45f));
            float x = origin.X + vx * age;
            float y = origin.Y + vy * age + 0.5f * gravity * age * age;
            if (y > origin.Y + 2f) continue;
            on.DrawRect(new Rect2(MathF.Round(x), MathF.Round(y), 1, 1), i % 2 == 0 ? WaterBright : WaterLight);
        }
    }

    private void DrawFoam(CanvasItem on, int seed, Vector2 at)
    {
        int tick = _steps / 3;
        for (int i = 0; i < 3; i++)
        {
            float dx = HashSigned(seed, tick + i, 67) * 3.5f;
            float dy = HashSigned(seed, tick + i, 71) * 1.8f;
            on.DrawRect(new Rect2(MathF.Round(at.X + dx), MathF.Round(at.Y + dy), 1, 1), i == 0 ? WaterBright : WaterLight);
        }
    }

    /// <summary>Tính ba điểm của đường cong cần câu (gốc, khuỷu, ngọn) cho bốn hướng; quay trái là lật của quay phải.</summary>
    private static (Vector2 P0, Vector2 P1, Vector2 P2) RodBezier(Vector2 hand, Huong facing, RodPose pose)
    {
        float stretch = 1f + BendStretch * MathF.Abs(pose.Bend);
        if (facing == Huong.Len)
        {
            float buttAngle = AngleUp - pose.Swing * 0.85f;
            float tipAngle = buttAngle - pose.Bend * 0.75f;
            Vector2 butt = Dir(buttAngle) * (LengthUp * stretch * RodButtRatio);
            Vector2 tip = Dir(tipAngle) * (LengthUp * stretch * RodTipRatio) + new Vector2(pose.Side, MathF.Max(0f, pose.Bend) * 1.8f);
            return (hand, hand + butt, hand + butt + tip);
        }
        if (facing == Huong.Xuong)
        {
            float buttAngle = AngleDown + pose.Swing * (pose.Swing < 0f ? DownRaise : 1f);
            float tipAngle = buttAngle + pose.Bend;
            Vector2 butt = Dir(buttAngle) * (LengthDown * stretch * RodButtRatio);
            Vector2 tip = Dir(tipAngle) * (LengthDown * stretch * RodTipRatio) + new Vector2(pose.Side, 0f);
            return (hand, hand + butt, hand + butt + tip);
        }
        float sideButtAngle = AngleRight + pose.Swing;
        float sideTipAngle = sideButtAngle + pose.Bend;
        Vector2 sideButt = Dir(sideButtAngle) * (LengthSide * stretch * RodButtRatio);
        Vector2 sideTip = Dir(sideTipAngle) * (LengthSide * stretch * RodTipRatio) + new Vector2(0f, pose.Side);
        if (facing == Huong.Trai)
        {
            sideButt.X = -sideButt.X;
            sideTip.X = -sideTip.X;
        }
        return (hand, hand + sideButt, hand + sideButt + sideTip);
    }

    private static Vector2 RodTipOf(Vector2 hand, Huong facing, RodPose pose) => RodBezier(hand, facing, pose).P2;

    /// <summary>Rải các chấm 1 px nối liền không hở trên tọa độ nguyên dọc theo đường cong cần câu.</summary>
    private int BuildRodPixels(Vector2 hand, Huong facing, RodPose pose)
    {
        (Vector2 p0, Vector2 p1, Vector2 p2) = RodBezier(hand, facing, pose);
        int count = 0;
        int curX = (int)MathF.Round(p0.X), curY = (int)MathF.Round(p0.Y);
        PushRodPixel(ref count, curX, curY, 0f);

        for (int s = 1; s <= RodSamples; s++)
        {
            float u = (float)s / RodSamples;
            float inv = 1f - u;
            Vector2 p = inv * inv * p0 + 2f * inv * u * p1 + u * u * p2;
            int tx = (int)MathF.Round(p.X), ty = (int)MathF.Round(p.Y);
            while (curX != tx || curY != ty)
            {
                int dx = tx - curX, dy = ty - curY;
                if (Math.Abs(dx) >= Math.Abs(dy)) curX += Math.Sign(dx);
                if (Math.Abs(dy) >= Math.Abs(dx)) curY += Math.Sign(dy);
                PushRodPixel(ref count, curX, curY, u);
            }
        }
        return count;
    }

    private void PushRodPixel(ref int count, int x, int y, float u)
    {
        if (count >= _rodPts.Length) return;
        if (count > 0 && _rodPts[count - 1].X == x && _rodPts[count - 1].Y == y) return;
        _rodPts[count] = new Vector2I(x, y);
        _rodU[count] = u;
        count++;
    }

    private Vector2I OutlineOffset(int i, int count, Huong facing)
    {
        Vector2I prev = _rodPts[Math.Max(0, i - 1)], next = _rodPts[Math.Min(count - 1, i + 1)];
        int dx = Math.Abs(next.X - prev.X), dy = Math.Abs(next.Y - prev.Y);
        if (dx >= dy) return new Vector2I(0, 1);
        return new Vector2I(facing == Huong.Trai ? -1 : 1, 0);
    }

    private Vector2I ThickOffset(int i, int count, Huong facing)
    {
        Vector2I prev = _rodPts[Math.Max(0, i - 1)], next = _rodPts[Math.Min(count - 1, i + 1)];
        int dx = Math.Abs(next.X - prev.X), dy = Math.Abs(next.Y - prev.Y);
        if (dx >= dy) return new Vector2I(0, -1);
        return new Vector2I(facing == Huong.Trai ? 1 : -1, 0);
    }

    /// <summary>
    /// Chỗ phao nằm: tâm ô nước dời ra xa người. Ô kế cũng là nước thì quăng xa hơn, để phao không nằm sát chân hay khuất sau đầu;
    /// quay mặt ra thì không, vì phía dưới là nhãn của phím E.
    /// </summary>
    private Vector2 WaterPoint(Tile waterTile, Huong facing)
    {
        Vector2 ahead = WorkMotion.Ahead(facing);
        Tile next = new(waterTile.X + (int)ahead.X, waterTile.Y + (int)ahead.Y);
        bool open = facing != Huong.Xuong && _map.Contains(next) && _map.GroundAt(next).Cau;
        float shift = !open ? WaterShiftPx : facing == Huong.Len ? FarShiftUpPx : FarShiftSidePx;
        return new Vector2(waterTile.X + 0.5f, waterTile.Y + 0.5f) * WorldView.TilePx + ahead * shift;
    }

    private float Elapsed(Angler a, float part) => MathF.Max(0f, (_steps - a.StartStep + part) / _stepsPerSecond);

    private int Steps(float seconds) => Math.Max(1, Mathf.RoundToInt(seconds * _data.CanBang.BuocMoiGiay));

    private static Vector2 Dir(float angle) => new(MathF.Cos(angle), MathF.Sin(angle));

    private static float EaseOutQuad(float u) => 1f - (1f - u) * (1f - u);

    private static float EaseOutCubic(float u)
    {
        float inv = 1f - u;
        return 1f - inv * inv * inv;
    }

    private static int StableHash(string text)
    {
        uint h = 2166136261u;
        for (int i = 0; i < text.Length; i++) h = unchecked((h ^ text[i]) * 16777619u);
        return unchecked((int)h);
    }

    private static uint Hash(int seed, int step, int salt)
    {
        uint x = unchecked((uint)(seed * 374761393 + step * 668265263 + salt * 1442695041));
        x = unchecked((x ^ (x >> 13)) * 1274126177u);
        return x ^ (x >> 16);
    }

    private static float Hash01(int seed, int step, int salt) => (Hash(seed, step, salt) & 0xFFFF) / 65536f;

    private static float HashSigned(int seed, int step, int salt) => Hash01(seed, step, salt) * 2f - 1f;
}
