using System;
using System.Collections.Generic;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Toàn bộ chuyển động và cách vẽ của câu cá: quăng, chờ, rỉa mồi, cắn, giật, ghì, nhấc cá về tay, giật sớm, để lỡ,
/// bóng cá dưới nước, hiệu ứng hụt cá to và trạng thái khoe cá của người chơi.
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
    private const float NibbleLungeLead = 0.12f;
    private const float BiteBlend = 0.08f;
    private const float BiteStartleEnd = 0.10f;
    private const float BitePlunge = 0.07f;
    private const float BiteRippleCycle = 0.46f;
    private const float CatchJerkEnd = 0.10f;
    private const float FightSmallDuration = 0.50f;
    private const float FightMediumDuration = 0.80f;
    private const float FightLargeDuration = 1.20f;
    private const float CatchLiftDuration = 0.40f;
    private const float CatchDoneDuration = 0.15f;
    private const float CatchDipAfterLift = 0.09f;
    private const float EarlyPullEnd = 0.25f;
    private const float EarlyLiftEnd = 0.12f;
    private const float MissEnd = 0.25f;
    private const float MedMissEnd = 0.36f;
    private const float BigMissEnd = 0.48f;
    private const float MissRecoilEnd = 0.20f;
    private const float RecastLiftEnd = 0.08f;
    private const float ShowcaseDuration = 2.60f;
    private const float ReeledFightDuration = 0.15f;
    private const float EscapeNoticeDuration = 1.00f;
    private const float ShadowAppearDelay = 0.15f;
    private const float ShadowFadeInSec = 0.35f;
    private const float FleeDurationSec = 0.45f;
    private const float MedBreachDuration = 0.26f;
    private const float BigBreachDuration = 0.34f;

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
    private const float BigMissSnapSwing = -0.52f;
    private const float MedMissSnapSwing = -0.32f;
    private const float BigMissSnapBend = -0.24f;
    private const float MedMissSnapBend = -0.12f;

    /// <summary>Quay mặt ra thì cần đang chúc xuống nước, phải hất một vòng rộng hơn mới lên quá vai.</summary>
    private const float DownRaise = 2.6f;

    private const float EarlyBend = -0.08f;

    // Hình dáng cần, dây, phao, cá, bóng cá và mặt nước (px).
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
    private const float LineTautWidth = 0.85f;
    private const float ApproachStartDist = 24f;
    private const float HoverDist = 4.5f;
    private const float ShadowBaseAlpha = 0.44f;
    private const float SmallFleeSpeed = 48f;
    private const float BigFleeSpeed = 58f;
    private const int FloatPx = 3;
    private const int FallbackFishPx = 6;
    private const int RodSamples = 32;
    private const int LineSegments = 8;

    // Màu đúng bảng tre khô, viền, dây căng và nước của ART_UI_SPEC.md.
    private static readonly Color RodBaseColor = new("#A67B3C");
    private static readonly Color RodMidColor = new("#CDA254");
    private static readonly Color RodTipColor = new("#E9C87C");
    private static readonly Color RodOutlineColor = new("#2A1A12");
    private static readonly Color LineColor = new(Colors.White, 0.6f);
    private static readonly Color LineWarnColor = new("#FFD65A", 0.88f);
    private static readonly Color LineStrainColor = new("#E85A34", 0.96f);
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
        bool FishFlip,
        float LineTension = 0f,
        float LineWhip = 0f);

    private struct FleeState
    {
        public bool Active;
        public int StartStep;
        public Vector2 StartPos;
        public float Angle;
        public float Speed;
        public string? Mon;
        public int Tier;
    }

    private struct BreachState
    {
        public bool Active;
        public int StartStep;
        public float Duration;
        public Vector2 WaterPos;
        public string? Mon;
        public int Tier;
        public float DartAngle;
    }

    private sealed class Angler(int seed)
    {
        public int Seed { get; } = seed;
        public Phase Phase;
        public int StartStep;
        public int CastTouchStep = -10000;
        public int PendingStopStep;
        public Tile WaterTile;
        /// <summary>Phao thả cạnh một bóng cá thì rơi đúng ô đó.</summary>
        public bool OnShadow;
        /// <summary>Đã giằng co bằng tay rồi thì lúc lên không giằng co lại.</summary>
        public bool WasReeled;
        public int Length;
        public bool Leader, NewSpecies, Record;
        public CauCa? LastLine;
        public SoHang? LastHand;
        public RodPose FromRod = new(0f, WaitBend);
        public Vector2 FromBobber;
        public bool LiftBobberOnCast;
        public string? FishMon;
        public int FishTier = 1;
        public float ApproachDuration = 1.6f;
        public float ApproachAngle;
        public float DartAngle;
        public float FightEnd = CatchJerkEnd + FightSmallDuration;
        public float LiftEnd = CatchJerkEnd + FightSmallDuration + CatchLiftDuration;
        public float CatchEnd = CatchJerkEnd + FightSmallDuration + CatchLiftDuration + CatchDoneDuration;
        public int CatchLiftSteps;
        public int CatchEndSteps;
        public int MissTier = 1;
        public float MissDuration = MissEnd;
        public int MissEndSteps;
        public string? CaughtItem;
        public string? CaughtFishKey;
        public bool AddedToHand;
        public int CatchExpectedCount;
        public SoHang? HiddenHand;
        public bool ShowcaseTriggered;
        public bool RecastAfterCatch;
        public Tile RecastTile;
        public double CatchStartX;
        public double CatchStartY;
        public Huong CatchStartFacing;
        public string? CatchRegionId;
        public FleeState Flee;
        public BreachState Breach;
    }

    private struct ShowcaseState
    {
        public bool Active;
        public string ItemId;
        public int Tier;
        public int StartStep;
        public double StartX;
        public double StartY;
        public Huong StartFacing;
        public string? StartRegionId;
        public SoHang? StartHand;
        public int Length;
        public bool Leader, NewSpecies, Record;
    }

    private struct EscapeNoticeState
    {
        public bool Active;
        public int StartStep;
        public int Tier;
    }

    private readonly GameData _data;
    private readonly ISimulation _sim;
    private readonly FishShadow _shadow = new();
    private readonly Dictionary<string, Angler> _anglers = [];
    private readonly List<string> _toRemove = [];
    private readonly Vector2I[] _rodPts = new Vector2I[64];
    private readonly float[] _rodU = new float[64];
    private readonly Vector2[] _linePts = new Vector2[LineSegments + 1];
    private VillageMap _map;
    private int _day;
    private int _steps;
    private readonly float _stepsPerSecond;
    private readonly int _castEndSteps;
    private readonly int _earlyEndSteps;
    private readonly int _missEndSteps;
    private readonly int _showcaseSteps;
    private readonly int _escapeNoticeSteps;
    private ShowcaseState _showcase;
    private FleeState _lost;
    private EscapeNoticeState _escapeNotice;

    public FishingMotion(GameData data, ISimulation sim)
    {
        _data = data;
        _sim = sim;
        _map = sim.Map;
        _day = sim.State.Ngay;
        _stepsPerSecond = data.CanBang.BuocMoiGiay;
        _castEndSteps = Steps(CastEnd);
        _earlyEndSteps = Steps(EarlyPullEnd);
        _missEndSteps = Steps(MissEnd);
        _showcaseSteps = Steps(ShowcaseDuration);
        _escapeNoticeSteps = Steps(EscapeNoticeDuration);
        SyncInitial();
    }

    /// <summary>Đang hiện tấm khoe cá của người chơi nên <see cref="Hud"/> tạm ẩn nhãn số cá trên tay.</summary>
    public bool IsPlayerShowcasing => _showcase.Active;

    /// <summary>Gọi sau mỗi bước của lõi, trước <see cref="OnEvents"/>.</summary>
    public void OnStepped()
    {
        _steps++;
        if (_map != _sim.Map || _day != _sim.State.Ngay)
        {
            (_map, _day) = (_sim.Map, _sim.State.Ngay);
            _anglers.Clear();
            _showcase.Active = false;
            _escapeNotice.Active = false;
            SyncInitial();
            return;
        }
        FlushPendingStops();
        AdvanceAll();
        AdvanceOverlays();
    }

    public void OnEvents(IReadOnlyList<IGameEvent> events)
    {
        if (_map != _sim.Map || _day != _sim.State.Ngay)
        {
            (_map, _day) = (_sim.Map, _sim.State.Ngay);
            _anglers.Clear();
            _showcase.Active = false;
            _escapeNotice.Active = false;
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
                // Người chơi thả câu lại hay làm việc khác thì tắt khoe cá ngay.
                if (e is LineCast or ActionDone or RegionEntered or DayStarted) _showcase.Active = false;
                if (e is RegionEntered or DayStarted) _escapeNotice.Active = false;
            }

            if (what is LineCast cast) HandleLineCast(id, cast.Tile, isCompanion);
            else if (what is FishBit bit) HandleFishBit(id, bit.Tile);
            else if (what is FishCaught caught) HandleFishCaught(id, caught);
            else if (what is FishEscaped escaped) HandleEscape(id, escaped);
        }

        SnapshotBodies();
    }

    /// <summary>Cả người ngả ra sau, nhào tới, giật mình 1 px lên khi cá cắn, hay chùng xuống lúc hụt cá to.</summary>
    public Vector2 LeanOf(string id, Huong facing, float part)
    {
        if (ActiveOf(id) is not { } a) return Vector2.Zero;
        float t = Elapsed(a, part);
        Vector2 ahead = WorkMotion.Ahead(facing);
        return a.Phase switch
        {
            Phase.Cast => t < CastBackEnd ? -ahead : t < CastWhipEnd ? ahead : Vector2.Zero,
            Phase.Bite => t < BiteStartleEnd ? new Vector2(ahead.X, -1f) : ahead,
            Phase.EarlyPull => MissLean(a, ahead, t, isEarly: true),
            Phase.Miss => MissLean(a, ahead, t, isEarly: false),
            Phase.Catch => CatchLean(a, ahead, t),
            _ => Vector2.Zero,
        };
    }

    /// <summary>Hàng để vẽ trên đầu và hiện trên nhãn <c>_hand</c>: cá còn đang bay thì chưa cộng thêm.</summary>
    public SoHang? ShownHand(string id, SoHang? actual)
    {
        if (actual == null || ActiveOf(id) is not { } a) return actual;
        if (a.Phase != Phase.Catch || !a.AddedToHand || _steps - a.StartStep >= a.CatchLiftSteps) return actual;
        if (actual.Mon != a.CaughtItem) return actual;
        if (actual.So <= 1) return null;
        if (a.HiddenHand == null || a.HiddenHand.Mon != actual.Mon || a.HiddenHand.So != actual.So - (a.Leader ? 2 : 1))
            a.HiddenHand = actual with { So = actual.So - (a.Leader ? 2 : 1) };
        return a.HiddenHand;
    }

    /// <summary>Duyệt mọi người đang có cá cắn trong vùng hiện tại để <see cref="FishShowcase"/> vẽ dấu "!".</summary>
    public void ForEachBiting(float part, Action<string, float> visit)
    {
        foreach ((string id, Angler a) in _anglers)
        {
            if (a.PendingStopStep > 0 || a.Phase != Phase.Bite || a.LastLine is { Keo: true }) continue;
            visit(id, Elapsed(a, part));
        }
    }

    /// <summary>Thông tin tấm khoe cá hiện tại của người chơi, để <see cref="FishShowcase"/> vẽ.</summary>
    public bool TryGetShowcase(float part, out string itemId, out int tier, out float age, out float duration)
    {
        if (!_showcase.Active)
        {
            itemId = "";
            tier = 1;
            age = 0f;
            duration = ShowcaseDuration;
            return false;
        }
        itemId = _showcase.ItemId;
        tier = _showcase.Tier;
        age = MathF.Max(0f, (_steps - _showcase.StartStep + part) / _stepsPerSecond);
        duration = ShowcaseDuration;
        return age < duration;
    }

    /// <summary>Chiều dài và các dấu của con đang khoe.</summary>
    public (int Length, bool Leader, bool NewSpecies, bool Record) ShowcaseMarks => (_showcase.Length, _showcase.Leader, _showcase.NewSpecies, _showcase.Record);

    /// <summary>Thông tin chữ "Sổng mất!" khi người chơi hụt cá vừa hoặc to.</summary>
    public bool TryGetEscapeNotice(float part, out int tier, out float age, out float duration)
    {
        if (!_escapeNotice.Active)
        {
            tier = 1;
            age = 0f;
            duration = EscapeNoticeDuration;
            return false;
        }
        tier = _escapeNotice.Tier;
        age = MathF.Max(0f, (_steps - _escapeNotice.StartStep + part) / _stepsPerSecond);
        duration = EscapeNoticeDuration;
        return age < duration;
    }

    /// <summary>Vẽ toàn bộ bóng cá dưới nước trong vùng hiện tại (gọi từ <see cref="WorldView"/> nên nằm dưới phao và vòng loang).</summary>
    public void DrawShadows(CanvasItem on, float part)
    {
        DrawIdleShadows(on, part);
        foreach ((string id, Angler a) in _anglers)
        {
            // Bóng cá vừa sổng đang vút đi (độc lập với pha hiện tại để không bị cắt ngang khi quăng lại).
            if (a.Flee.Active) DrawFleeShadow(on, a, part);

            if (a.PendingStopStep > 0) continue;
            TrangThaiNguoiChoi? body = BodyOf(id);
            if (body == null || body.VungId != _sim.Region.VungId) continue;

            // Cá vừa/to đang vọt khỏi mặt nước thì chưa hiện bóng chìm.
            if (a.Breach.Active) continue;

            Vector2 water = AnglerWater(a, body.Huong);
            DrawActiveShadow(on, a, body.CauCa, body.Huong, water, part);
        }
    }

    /// <summary>Các bóng cá của lõi đang lượn chờ mồi. Con đang cắn câu do pha câu vẽ.</summary>
    private void DrawIdleShadows(CanvasItem on, float part)
    {
        float time = (_steps + part) / _stepsPerSecond;
        int? hooked = _sim.State.NguoiChoi.CauCa?.Bong;
        foreach (VeLang.Core.FishShadow s in _sim.Shadows)
        {
            if (s.Key == hooked) continue;
            float phase = (s.Key % 97) * 0.65f, speed = s.Size >= 3 ? 0.35f : 0.7f - 0.1f * s.Size;
            float around = time * speed + phase;
            Vector2 centre = new Vector2(s.Tile.X + 0.5f, s.Tile.Y + 0.5f) * WorldView.TilePx;
            Vector2 mouth = centre + new Vector2(MathF.Cos(around) * 5f, MathF.Sin(around) * 3f);
            float heading = MathF.Atan2(MathF.Cos(around) * 3f, -MathF.Sin(around) * 5f);
            _shadow.Draw(on, _map, mouth, heading, null, s.Size + 1, time * (s.Size >= 3 ? 3f : 5f) + phase, 0.8f, ShadowBaseAlpha);
        }
        if (_lost.Active)
        {
            float age = (_steps - _lost.StartStep + part) / _stepsPerSecond;
            if (age < FleeDurationSec)
            {
                float u = age / FleeDurationSec;
                _shadow.Draw(on, _map, _lost.StartPos + Dir(_lost.Angle) * _lost.Speed * age, _lost.Angle, null, _lost.Tier, time * 24f, 1.8f, ShadowBaseAlpha * (1f - u));
            }
            else _lost.Active = false;
        }
    }

    /// <summary>Thêm cần, dây, phao, cá bay, cá sổng vọt lên và mặt nước vào danh sách xếp theo chân của <see cref="StandingView"/>.</summary>
    public void Add(List<(float Foot, Action Draw)> standing, CanvasItem on, Pictures pictures, DisplayData display,
        string id, Vector2 foot, Huong facing, CauCa? line, float part)
    {
        Angler? a = ActiveOf(id);
        if (a == null)
        {
            // Vừa nạp bản lưu hoặc mới vào vùng có người đang câu sẵn.
            if (line == null) return;
            a = GetOrCreate(id);
            InitLineState(a, line, facing);
            a.Phase = line.IsBiting() ? Phase.Bite : Phase.Wait;
            a.StartStep = _steps;
            a.FromRod = new RodPose(0f, WaitBend);
            a.LastLine = line;
        }
        else if (a.Phase != Phase.Catch && line == null)
        {
            if (!a.Breach.Active && !a.Flee.Active) _anglers.Remove(id);
            return;
        }

        // Bọt sủi trên đầu cá to: tín hiệu để bấm.
        if (line is { Keo: true } && id == StandingView.PlayerKey && _sim.Fight is { Bubbling: true })
            standing.Add((AnglerWater(a, facing).Y + 0.3f, () => DrawBubbles(on, AnglerWater(a, facing), part)));

        Vector2 lean = LeanOf(id, facing, part);
        Vector2 hand = (foot + lean + StandingView.HandOf(facing)).Round();
        Vector2 water = AnglerWater(a, facing);
        VisualFrame frame = EvaluateFrame(a, line, hand, foot, facing, water, part);
        float t = Elapsed(a, part);

        // Mặt nước (vòng loang, bọt, cá sổng vọt nửa thân, phao) vẽ trước cần để dây nối gọn lên phao.
        float waterSort = facing == Huong.Xuong ? foot.Y + 0.05f : MathF.Min(water.Y, foot.Y - 0.2f);
        standing.Add((waterSort, () => DrawWaterLayer(on, pictures, display, a, line, facing, water, frame, t, part)));

        // Quay lưng, hoặc cần đang ngả ra sau vai lúc quăng, thì người che cần.
        bool behind = facing == Huong.Len || a.Phase == Phase.Cast && frame.Rod.Swing < BehindSwing && facing != Huong.Xuong;
        float rodSort = behind ? foot.Y - 0.1f : foot.Y + 0.1f;
        standing.Add((rodSort, () => DrawRodAndLine(on, a, hand, facing, frame)));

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
        InitLineState(a, line, body.Huong);
        a.Phase = line.IsBiting() ? Phase.Bite : Phase.Wait;
        a.StartStep = _steps;
        a.FromRod = new RodPose(0f, WaitBend);
        a.LastLine = line;
        a.LastHand = body.Tay;
    }

    private void InitLineState(Angler a, CauCa line, Huong facing)
    {
        a.WaterTile = line.O;
        a.FishMon = line.Mon;
        a.FishTier = TierOfLine(line);
        a.OnShadow = line.Bong != null;
        a.WasReeled = false;
        float waitSec = MathF.Max(0f, line.Cho / _stepsPerSecond);
        a.ApproachDuration = MathF.Max(0.45f, waitSec - CastTouchdown - NibbleWindow);
        Vector2 water = WaterPoint(line.O, facing);
        Vector2 ahead = WorkMotion.Ahead(facing);
        float fallback = MathF.Atan2(ahead.Y, ahead.X);
        a.ApproachAngle = FishShadow.PickWaterAngle(_map, water, fallback, a.Seed + _steps * 7);
        a.DartAngle = FishShadow.PickWaterAngle(_map, water, a.ApproachAngle + 0.8f, a.Seed + _steps * 13 + 5);
    }

    /// <summary>Cỡ để vẽ: theo bóng đang ăn mồi, con đầu đàn to hơn loài một cỡ; 4 là cụ trắm.</summary>
    private int TierOfLine(CauCa line)
    {
        int species = FishShadow.TierOf(_data, line.Mon);
        return species >= 4 ? species : line.Bong != null ? Math.Min(3, species + (line.DauDan ? 1 : 0)) : species;
    }

    private void AdvanceAll()
    {
        _toRemove.Clear();
        foreach ((string id, Angler a) in _anglers)
        {
            AdvanceTransientEffects(a);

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

                // Cá vừa tới tay người chơi: bật tấm khoe cá ngay.
                if (id == StandingView.PlayerKey && !a.ShowcaseTriggered && catchAge >= a.CatchLiftSteps && a.CaughtItem != null)
                {
                    a.ShowcaseTriggered = true;
                    StartShowcase(a.CaughtItem, a.FishTier, body, a);
                }

                if (a.RecastAfterCatch && catchAge >= a.CatchLiftSteps)
                {
                    // Người chơi máy câu tiếp: nhấc cá vào tay xong thì nối liền sang pha quăng mới.
                    if (body.CauCa == null)
                    {
                        _toRemove.Add(id);
                        continue;
                    }
                    a.FromRod = CatchLiftPose(1f);
                    InitLineState(a, body.CauCa, body.Huong);
                    a.WaterTile = a.RecastTile;
                    a.LiftBobberOnCast = false;
                    a.RecastAfterCatch = false;
                    a.AddedToHand = false;
                    a.CaughtItem = null;
                    a.CaughtFishKey = null;
                    a.HiddenHand = null;
                    a.ShowcaseTriggered = false;
                    a.Phase = Phase.Cast;
                    a.StartStep = _steps;
                    a.CastTouchStep = _steps + Steps(CastTouchdown);
                    continue;
                }
                if (catchAge >= a.CatchEndSteps) _toRemove.Add(id);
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
            if (a.Phase == Phase.EarlyPull && age >= a.MissEndSteps)
            {
                a.FromRod = EarlyPullRodPose(a, a.MissDuration);
                a.LiftBobberOnCast = false;
                a.Phase = Phase.Cast;
                a.StartStep = _steps;
                a.CastTouchStep = _steps + Steps(CastTouchdown);
            }
            else if (a.Phase == Phase.Miss && age >= a.MissEndSteps)
            {
                a.FromRod = MissRodPose(a, a.MissDuration);
                a.FromBobber = AnglerWater(a, body.Huong);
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

    private void AdvanceTransientEffects(Angler a)
    {
        if (a.Breach.Active)
        {
            float age = (_steps - a.Breach.StartStep) / _stepsPerSecond;
            if (age >= a.Breach.Duration)
            {
                // Cá to lặn xong thì bóng vút đi và tan.
                a.Breach.Active = false;
                a.Flee = new FleeState
                {
                    Active = true,
                    StartStep = _steps,
                    StartPos = a.Breach.WaterPos,
                    Angle = a.Breach.DartAngle,
                    Speed = BigFleeSpeed,
                    Mon = a.Breach.Mon,
                    Tier = a.Breach.Tier,
                };
            }
        }
        if (a.Flee.Active && (_steps - a.Flee.StartStep) / _stepsPerSecond >= FleeDurationSec)
            a.Flee.Active = false;
    }

    private void AdvanceOverlays()
    {
        if (_showcase.Active)
        {
            TrangThaiNguoiChoi me = _sim.State.NguoiChoi;
            bool interrupted = me.X != _showcase.StartX || me.Y != _showcase.StartY || me.Huong != _showcase.StartFacing
                || me.VungId != _showcase.StartRegionId || me.DangLam != null || me.CauCa != null || me.Tay != _showcase.StartHand;
            if (interrupted || _steps - _showcase.StartStep >= _showcaseSteps) _showcase.Active = false;
        }
        if (_escapeNotice.Active && _steps - _escapeNotice.StartStep >= _escapeNoticeSteps)
            _escapeNotice.Active = false;
    }

    private void StartShowcase(string itemId, int tier, TrangThaiNguoiChoi me, Angler from)
    {
        _escapeNotice.Active = false;
        _showcase = new ShowcaseState
        {
            Active = true,
            ItemId = itemId,
            Tier = tier,
            StartStep = _steps,
            StartX = me.X,
            StartY = me.Y,
            StartFacing = me.Huong,
            StartRegionId = me.VungId,
            StartHand = me.Tay,
            Length = from.Length,
            Leader = from.Leader,
            NewSpecies = from.NewSpecies,
            Record = from.Record,
        };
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
        Vector2 prevShadowPos = EstimateShadowPos(a, prev, facing, water, part: 0f);
        float prevDartAngle = a.DartAngle;

        a.RecastAfterCatch = false;
        a.AddedToHand = false;
        a.CaughtItem = null;
        a.CaughtFishKey = null;
        a.HiddenHand = null;
        a.ShowcaseTriggered = false;

        if (prev == null || a.Phase == Phase.Catch)
        {
            // Thả mới, hoặc bấm E thả tiếp khi cá còn đang bay: cá vào tay ngay và quăng luôn.
            a.FromRod = a.Phase == Phase.Catch ? currentRod : new RodPose(0f, WaitBend);
            a.LiftBobberOnCast = false;
            a.Phase = Phase.Cast;
            a.StartStep = _steps;
            a.CastTouchStep = _steps + Steps(CastTouchdown);
            a.MissTier = 1;
        }
        else
        {
            string? missedMon = prev.Mon;
            int missedTier = FishShadow.TierOf(_data, missedMon);
            bool isEarly = prev.Cho > 0;

            a.FromRod = currentRod;
            a.FromBobber = water;
            a.MissTier = missedTier;
            a.Phase = isEarly ? Phase.EarlyPull : Phase.Miss;
            a.StartStep = _steps;

            if (missedTier >= 2)
            {
                // Hụt cá to (hoặc vừa, nhẹ hơn): vọt nửa thân khỏi nước, đập đuôi tóe nước lớn, rồi lặn vút đi.
                a.MissDuration = missedTier >= 3 ? BigMissEnd : MedMissEnd;
                a.MissEndSteps = Steps(a.MissDuration);
                a.Breach = new BreachState
                {
                    Active = true,
                    StartStep = _steps,
                    Duration = missedTier >= 3 ? BigBreachDuration : MedBreachDuration,
                    WaterPos = water,
                    Mon = missedMon,
                    Tier = missedTier,
                    DartAngle = prevDartAngle,
                };
                a.Flee.Active = false;

                if (id == StandingView.PlayerKey)
                    _escapeNotice = new EscapeNoticeState { Active = true, StartStep = _steps, Tier = missedTier };
            }
            else
            {
                // Cá nhỏ giữ như cũ, bóng vút đi và tan.
                a.MissDuration = isEarly ? EarlyPullEnd : MissEnd;
                a.MissEndSteps = isEarly ? _earlyEndSteps : _missEndSteps;
                if (!string.IsNullOrEmpty(missedMon))
                {
                    a.Flee = new FleeState
                    {
                        Active = true,
                        StartStep = _steps,
                        StartPos = prevShadowPos,
                        Angle = prevDartAngle,
                        Speed = SmallFleeSpeed,
                        Mon = missedMon,
                        Tier = 1,
                    };
                }
            }
        }

        // Cập nhật thông tin con cá của lần thả mới vừa được lõi tạo ra.
        if (body?.CauCa is { } nextLine) InitLineState(a, nextLine, facing);
        else a.WaterTile = tile;
    }

    private void HandleFishBit(string id, Tile tile)
    {
        Angler a = GetOrCreate(id);
        a.PendingStopStep = 0;
        a.RecastAfterCatch = false;
        a.FromRod = CurrentRodPose(a, a.LastLine, part: 0f);
        a.WaterTile = tile;
        if (BodyOf(id)?.CauCa is { } line)
        {
            a.FishMon = line.Mon;
            a.FishTier = FishShadow.TierOf(_data, line.Mon);
        }
        a.Phase = Phase.Bite;
        a.StartStep = _steps;
    }

    /// <summary>Sổng lúc đang kéo: bóng vút đi, chữ "Sổng mất!".</summary>
    private void HandleEscape(string id, FishEscaped e)
    {
        if (!_anglers.TryGetValue(id, out Angler? a)) return;
        TrangThaiNguoiChoi? body = BodyOf(id);
        Huong facing = body?.Huong ?? Huong.Xuong;
        _lost = new FleeState
        {
            Active = true, StartStep = _steps, StartPos = AnglerWater(a, facing), Angle = a.DartAngle,
            Speed = BigFleeSpeed, Mon = null, Tier = Math.Max(2, a.FishTier),
        };
        if (id == StandingView.PlayerKey) _escapeNotice = new EscapeNoticeState { Active = true, StartStep = _steps, Tier = e.Size + 1 };
        _anglers.Remove(id);
    }

    private void HandleFishCaught(string id, FishCaught caught)
    {
        string itemId = caught.ItemId;
        Tile tile = caught.Tile;
        Angler a = GetOrCreate(id);
        a.PendingStopStep = 0;
        a.RecastAfterCatch = false;
        a.Breach.Active = false;
        TrangThaiNguoiChoi? body = BodyOf(id);
        a.FromRod = CurrentRodPose(a, a.LastLine, part: 0f);
        a.WaterTile = tile;
        a.FishMon = itemId;
        a.FishTier = a.LastLine is { } held ? TierOfLine(held) : FishShadow.TierOf(_data, itemId);
        a.WasReeled = a.LastLine is { Keo: true };
        (a.Length, a.Leader, a.NewSpecies, a.Record) = (caught.Length, caught.Leader, caught.NewSpecies, caught.Record);
        a.CaughtItem = itemId;
        a.CaughtFishKey = $"mon.{itemId}";
        a.HiddenHand = null;
        a.ShowcaseTriggered = false;

        // Thời gian ghì theo cỡ cá: nhỏ 0.5 giây, vừa 0.8, to 1.2; các pha sau dời theo đúng khoảng đó.
        float fightSec = a.WasReeled ? ReeledFightDuration : a.FishTier >= 3 ? FightLargeDuration : a.FishTier == 2 ? FightMediumDuration : FightSmallDuration;
        a.FightEnd = CatchJerkEnd + fightSec;
        a.LiftEnd = a.FightEnd + CatchLiftDuration;
        a.CatchEnd = a.LiftEnd + CatchDoneDuration;
        a.CatchLiftSteps = Steps(a.LiftEnd);
        a.CatchEndSteps = Steps(a.CatchEnd);

        a.Phase = Phase.Catch;
        a.StartStep = _steps;
        a.LastLine = null;

        if (body != null)
        {
            // Chỉ ẩn cá trên tay khi con vừa câu thật sự đã cộng vào tay (không phải rơi xuống đất vì khác loài).
            SoHang? now = body.Tay;
            SoHang? before = a.LastHand;
            a.AddedToHand = now != null && now.Mon == itemId && now.So == (before?.Mon == itemId ? before.So : 0) + (caught.Leader ? 2 : 1);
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
            Phase.Bite => line is { Keo: true } ? EvaluateReel(a, line, facing, water, part) : EvaluateBite(a, water, t),
            Phase.Catch => EvaluateCatch(a, foot, facing, water, t),
            Phase.EarlyPull => EvaluateEarlyPull(a, hand, facing, water, t),
            Phase.Miss => EvaluateMiss(a, hand, facing, water, t),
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
        return new VisualFrame(rod, bobber, sag, true, true, false, bobber, false, Vector2.Zero, false, LineTension: nibbleDip * 0.18f);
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
        // Dây căng dần sang vàng khi cá kéo chìm phao.
        float tension = 0.42f * blend;
        return new VisualFrame(rod, entry, Mathf.Lerp(WaitSagPx, 0f, blend), true, t < BitePlunge, true, entry, false, Vector2.Zero, false, LineTension: tension);
    }

    /// <summary>Đang giằng co theo tay người chơi: phao chạy qua lại, dây vàng, đỏ khi kéo sai.</summary>
    private VisualFrame EvaluateReel(Angler a, CauCa line, Huong facing, Vector2 water, float part)
    {
        float time = (_steps + part) / _stepsPerSecond;
        bool calm = _sim.Fight is { Bubbling: true };
        Vector2 point = FightWaterPoint(a, facing, water, calm ? 0.5f : 0.15f + 0.7f * (0.5f + 0.5f * MathF.Sin(time * 2.3f)));
        float strain = line.Do > 0 ? 1f : calm ? 0.45f : 0.62f + 0.08f * MathF.Sin(time * 13f);
        float shake = HashSigned(a.Seed, _steps / 2, 23) * (line.Do > 0 ? 0.16f : calm ? 0.03f : 0.1f);
        RodPose rod = new(Mathf.Lerp(BiteSwing, JerkSwing, 0.6f), Mathf.Lerp(BiteBend, JerkBend, calm ? 0.45f : 0.75f) + shake, shake * 6f);
        return new VisualFrame(rod, point, 0f, true, false, true, point, false, Vector2.Zero, false, LineTension: strain);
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
        float peakTension = a.FishTier >= 3 ? 1.0f : a.FishTier == 2 ? 0.88f : 0.72f;

        if (t < CatchJerkEnd)
        {
            float u = EaseOutCubic(Mathf.Clamp(t / CatchJerkEnd, 0f, 1f));
            return new VisualFrame(rod, water, 0f, true, false, true, water, false, Vector2.Zero, false,
                LineTension: Mathf.Lerp(0.45f, peakTension, u));
        }

        if (t < a.FightEnd)
        {
            float fightU = (t - CatchJerkEnd) / (a.FightEnd - CatchJerkEnd);
            Vector2 pullPoint = FightWaterPoint(a, facing, water, fightU);
            // Lực căng nhấp nhô theo từng cú giằng co, dâng cao nhất lúc cá vùng mạnh và ngay trước khi nhấc.
            float waves = a.FishTier >= 3 ? 3.5f : a.FishTier == 2 ? 2.5f : 1.5f;
            float surge = 0.5f + 0.5f * MathF.Cos(fightU * MathF.Tau * waves);
            float tension = Mathf.Lerp(peakTension * 0.58f, peakTension, surge * 0.7f + fightU * 0.3f);
            return new VisualFrame(rod, pullPoint, 0f, true, false, true, pullPoint, false, Vector2.Zero, false, LineTension: tension);
        }

        if (_steps - a.StartStep < a.CatchLiftSteps)
        {
            float u = Mathf.Clamp((t - a.FightEnd) / CatchLiftDuration, 0f, 1f);
            Vector2 from = FightWaterPoint(a, facing, water, 1f);
            // Đáp đúng chân hình món trên đầu người chơi (FrameBodyPx = 26) để lúc vào tay không bị nhảy hình.
            Vector2 to = foot + new Vector2(0f, -FishLoadHeightPx);
            float wriggle = MathF.Sin(u * MathF.PI * 6f) * (1f - u * 0.6f);
            Vector2 fishPos = from.Lerp(to, EaseOutQuad(u)) + new Vector2(wriggle, -4f * FishArcPx * u * (1f - u));
            Vector2 lineEnd = fishPos + new Vector2(0f, -FishLineOffsetPx * u);
            bool flip = ((int)(u * 8f) + (a.Seed & 1)) % 2 == 0;
            return new VisualFrame(rod, lineEnd, 1.5f * u, true, false, true, water, true, fishPos, flip,
                LineTension: (1f - u) * 0.55f);
        }

        // Xong: cá đã vào tay, hạ cần xuống rồi thôi.
        return new VisualFrame(rod, Vector2.Zero, 0f, false, false, false, Vector2.Zero, false, Vector2.Zero, false);
    }

    private RodPose CatchRodPose(Angler a, float t)
    {
        if (t < CatchJerkEnd) return CatchJerkPose(a, t / CatchJerkEnd);
        if (t < a.FightEnd) return CatchFightPose(a, (t - CatchJerkEnd) / (a.FightEnd - CatchJerkEnd));
        if (t < a.LiftEnd) return CatchLiftPose((t - a.FightEnd) / CatchLiftDuration);
        return CatchDonePose((t - a.LiftEnd) / CatchDoneDuration);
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
        float cycles = a.FishTier >= 3 ? 2.8f : a.FishTier == 2 ? 2.0f : 1.4f;
        // Nhả ra rồi kéo lại theo từng nhịp giằng co; ở hai đầu u=0 và u=1 đều về 0 để nối pha không nhảy.
        float env = MathF.Sin(u * MathF.PI);
        float give = 0.30f * MathF.Sin(u * MathF.PI * cycles) * env;
        float swing = Mathf.Lerp(JerkSwing, FightEndSwing, u) + give;
        float bend = Mathf.Lerp(JerkBend, FightEndBend, u) - give * 0.55f + (a.FishTier - 1) * 0.08f * env;
        float tremor = HashSigned(a.Seed, _steps / 2, 23) * (0.10f + 0.03f * a.FishTier) * env;
        float side = MathF.Sin(u * MathF.PI * (cycles * 2.2f) + (a.Seed & 7)) * (1.1f + 0.35f * a.FishTier) * env;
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
        if (t < a.FightEnd)
        {
            Vector2 perp = new(-ahead.Y, ahead.X);
            float jitter = HashSigned(a.Seed, _steps / 3, 29) > 0f ? 1f : 0f;
            return -ahead * 2f + perp * (jitter * (HashSigned(a.Seed, _steps / 3, 31) >= 0f ? 1f : -1f));
        }
        if (t < a.LiftEnd)
        {
            float u = (t - a.FightEnd) / 0.18f;
            return u < 0.5f ? -ahead * 2f : u < 1f ? -ahead : Vector2.Zero;
        }
        return t < a.LiftEnd + CatchDipAfterLift ? Vector2.Down : Vector2.Zero;
    }

    private static Vector2 MissLean(Angler a, Vector2 ahead, float t, bool isEarly)
    {
        if (a.MissTier >= 2)
        {
            // Hụt cá to/vừa: người ngả ra sau 2 px (vừa thì 1 px) rồi chùng xuống.
            float back = a.MissTier >= 3 ? 2f : 1f;
            return t < MissRecoilEnd ? -ahead * back : Vector2.Down;
        }
        return isEarly && t < EarlyLiftEnd ? -ahead : Vector2.Zero;
    }

    private VisualFrame EvaluateEarlyPull(Angler a, Vector2 hand, Huong facing, Vector2 water, float t)
    {
        RodPose rod = EarlyPullRodPose(a, t);
        Vector2 tip = RodTipOf(hand, facing, rod);
        Vector2 target = tip + new Vector2(0f, DanglePx);
        float u = EaseOutQuad(Mathf.Clamp(t / a.MissDuration, 0f, 1f));
        if (a.MissTier >= 2)
        {
            // Dây chùng quất ngược mạnh về đầu cần.
            float whip = MathF.Sin(u * MathF.PI * 2.5f) * (1f - u) * (a.MissTier >= 3 ? 6.5f : 4.0f);
            Vector2 bobber = water.Lerp(target, u) + new Vector2(0f, -4f * (EarlyArcPx + 4f) * u * (1f - u));
            return new VisualFrame(rod, bobber, 2.5f * (1f - u), true, true, false, bobber, false, Vector2.Zero, false, LineWhip: whip);
        }
        Vector2 normalBob = water.Lerp(target, u) + new Vector2(0f, -4f * EarlyArcPx * u * (1f - u));
        return new VisualFrame(rod, normalBob, 1.5f * (1f - u), true, true, false, normalBob, false, Vector2.Zero, false);
    }

    private static RodPose EarlyPullRodPose(Angler a, float t)
    {
        if (a.MissTier >= 2) return BigSnapRodPose(a, t);
        float u = EaseOutCubic(Mathf.Clamp(t / EarlyLiftEnd, 0f, 1f));
        if (t < EarlyLiftEnd)
            return new RodPose(
                Mathf.Lerp(a.FromRod.Swing, EarlySwing, u),
                Mathf.Lerp(a.FromRod.Bend, 0.22f, u),
                Mathf.Lerp(a.FromRod.Side, 0f, u));
        float v = Mathf.Clamp((t - EarlyLiftEnd) / (EarlyPullEnd - EarlyLiftEnd), 0f, 1f);
        return new RodPose(EarlySwing, Mathf.Lerp(0.22f, EarlyBend, EaseOutQuad(v)));
    }

    private VisualFrame EvaluateMiss(Angler a, Vector2 hand, Huong facing, Vector2 water, float t)
    {
        RodPose rod = MissRodPose(a, t);
        float u = Mathf.Clamp(t / a.MissDuration, 0f, 1f);
        if (a.MissTier >= 2)
        {
            // Hụt cá to/vừa: dây chùng quất ngược, phao bắn tung lên cao rồi rơi xuống mặt nước.
            float whip = MathF.Sin(u * MathF.PI * 3f) * (1f - u) * (a.MissTier >= 3 ? 7.5f : 4.5f);
            float pop = -(a.MissTier >= 3 ? 9.5f : 6.0f) * MathF.Sin(u * MathF.PI) * (1f - u * 0.25f);
            Vector2 tip = RodTipOf(hand, facing, rod);
            Vector2 kickPos = water.Lerp(tip, 0.22f * MathF.Sin(u * MathF.PI)) + new Vector2(0f, pop);
            return new VisualFrame(rod, kickPos, Mathf.Lerp(0.5f, WaitSagPx + 2f, u), true, true, false, kickPos, false, Vector2.Zero, false, LineWhip: whip);
        }
        // Cá nhỏ: phao nổi bật lên rồi lắng xuống mặt nước như cũ.
        float smallPop = -3.5f * MathF.Sin(u * MathF.PI) * (1f - u * 0.4f);
        Vector2 bobber = water + new Vector2(0f, smallPop);
        return new VisualFrame(rod, bobber, Mathf.Lerp(0f, WaitSagPx, u), true, true, false, bobber, false, Vector2.Zero, false);
    }

    private static RodPose MissRodPose(Angler a, float t)
    {
        if (a.MissTier >= 2) return BigSnapRodPose(a, t);
        float u = Mathf.Clamp(t / MissEnd, 0f, 1f);
        float decay = (1f - u) * (1f - u);
        // Hết cá kéo nên ngọn cần nảy bật lại rồi rung tắt dần.
        float swing = a.FromRod.Swing * (1f - EaseOutQuad(u));
        float bend = WaitBend + (a.FromRod.Bend - WaitBend) * decay * MathF.Cos(u * MathF.PI * 2f);
        return new RodPose(swing, bend, a.FromRod.Side * (1f - u));
    }

    /// <summary>Cần bật thẳng ngược lên rồi rung mạnh tắt dần khi cá to/vừa sổng mất.</summary>
    private static RodPose BigSnapRodPose(Angler a, float t)
    {
        float u = Mathf.Clamp(t / a.MissDuration, 0f, 1f);
        float snapEnd = 0.28f;
        float snapSwing = a.MissTier >= 3 ? BigMissSnapSwing : MedMissSnapSwing;
        float snapBend = a.MissTier >= 3 ? BigMissSnapBend : MedMissSnapBend;
        if (u < snapEnd)
        {
            float e = EaseOutCubic(u / snapEnd);
            return new RodPose(
                Mathf.Lerp(a.FromRod.Swing, snapSwing, e),
                Mathf.Lerp(a.FromRod.Bend, snapBend, e),
                Mathf.Lerp(a.FromRod.Side, 0f, e));
        }
        float v = (u - snapEnd) / (1f - snapEnd);
        float decay = (1f - v) * (1f - v);
        float ring = MathF.Cos(v * MathF.PI * 3.5f);
        return new RodPose(
            snapSwing * decay * MathF.Cos(v * MathF.PI * 1.5f),
            WaitBend + (snapBend - WaitBend) * decay * ring);
    }

    private Vector2 FightWaterPoint(Angler a, Huong facing, Vector2 water, float u)
    {
        u = Mathf.Clamp(u, 0f, 1f);
        Vector2 ahead = WorkMotion.Ahead(facing);
        Vector2 perp = new(-ahead.Y, ahead.X);
        float ramp = MathF.Sin(MathF.Min(1f, u * 4f) * MathF.PI * 0.5f);
        float cycles = a.FishTier >= 3 ? 5.2f : a.FishTier == 2 ? 4.0f : 3.2f;
        float driftScale = FightDriftPx + (a.FishTier - 1) * 1.1f;
        float drift = MathF.Sin(u * MathF.PI * cycles + (a.Seed & 7) * 0.7f) * driftScale * ramp;
        float surge = MathF.Sin(u * MathF.PI * (cycles * 0.6f)) * (1.2f + 0.4f * a.FishTier) * ramp;
        return water + perp * drift + ahead * surge;
    }

    /// <summary>Độ nhún rỉa mồi từ 0 tới 1 trong 1.2 giây cuối trước khi phao chìm.</summary>
    private float NibbleStrength(Angler a, CauCa? line, float part)
    {
        if (line == null || line.Cho <= 0) return 0f;
        float left = (line.Cho - part) / _stepsPerSecond;
        if (left <= 0f || left > NibbleWindow) return 0f;
        float into = NibbleWindow - left;
        int count = NibbleCount(a);
        for (int i = 0; i < count; i++)
        {
            float at = NibbleAt(count, i);
            if (into >= at && into < at + NibblePulse)
                return MathF.Sin((into - at) / NibblePulse * MathF.PI);
        }
        return 0f;
    }

    private static int NibbleCount(Angler a) => (Hash(a.Seed, a.StartStep, 5) & 1) == 0 ? 3 : 2;

    private static float NibbleAt(int count, int index) => count == 2
        ? (index == 0 ? 0.24f : 0.72f)
        : (index == 0 ? 0.14f : index == 1 ? 0.52f : 0.88f);

    // -------------------------------------------------------------------------
    // Bóng cá dưới nước (Section 1)
    // -------------------------------------------------------------------------

    private void DrawActiveShadow(CanvasItem on, Angler a, CauCa? line, Huong facing, Vector2 water, float part)
    {
        if (string.IsNullOrEmpty(a.FishMon)) return;
        float timeSec = (_steps + part) / _stepsPerSecond;

        if (a.Phase == Phase.Cast)
        {
            float t = Elapsed(a, part);
            if (t < CastTouchdown + ShadowAppearDelay) return;
            DrawApproachShadow(on, a, line, water, part, timeSec);
            return;
        }

        if (a.Phase == Phase.Wait)
        {
            DrawApproachShadow(on, a, line, water, part, timeSec);
            return;
        }

        if (a.Phase == Phase.Bite)
        {
            float t = Elapsed(a, part);
            float lunge = EaseOutCubic(Mathf.Clamp(t / BitePlunge, 0f, 1f));
            float dist = Mathf.Lerp(HoverDist, 0f, lunge);
            Vector2 pos = water + Dir(a.ApproachAngle) * dist;
            float heading = a.ApproachAngle + MathF.PI + MathF.Sin(timeSec * 18f) * 0.16f;
            _shadow.Draw(on, _map, pos, heading, a.FishMon, a.FishTier, timeSec * 14f, 1.35f, ShadowBaseAlpha);
            return;
        }

        if (a.Phase == Phase.Catch)
        {
            float t = Elapsed(a, part);
            if (t >= a.FightEnd) return; // Cá đã vọt khỏi mặt nước.
            float fightU = t < CatchJerkEnd ? 0f : (t - CatchJerkEnd) / (a.FightEnd - CatchJerkEnd);
            Vector2 pos = FightWaterPoint(a, facing, water, fightU);
            Vector2 prevPos = FightWaterPoint(a, facing, water, MathF.Max(0f, fightU - 0.03f));
            Vector2 vel = pos - prevPos;
            Vector2 away = WorkMotion.Ahead(facing);
            // Cá đổi hướng theo đầu dây đang kéo qua lại.
            Vector2 dir = vel.LengthSquared() > 0.01f ? (vel.Normalized() * 0.78f + away * 0.22f) : away;
            float heading = MathF.Atan2(dir.Y, dir.X);
            float wagFreq = 16f + a.FishTier * 2.5f;
            _shadow.Draw(on, _map, pos, heading, a.FishMon, a.FishTier, timeSec * wagFreq, 1.65f, ShadowBaseAlpha * 1.1f);
        }
    }

    private void DrawApproachShadow(CanvasItem on, Angler a, CauCa? line, Vector2 water, float part, float timeSec)
    {
        float sinceTouch = (_steps - a.CastTouchStep + part) / _stepsPerSecond;
        float visibleAge = sinceTouch - ShadowAppearDelay;
        if (visibleAge <= 0f) return;

        float fade = Mathf.Clamp(visibleAge / ShadowFadeInSec, 0f, 1f);
        float left = line != null ? MathF.Max(0f, (line.Cho - part) / _stepsPerSecond) : 99f;

        if (left <= NibbleWindow && line != null && line.Cho > 0)
        {
            // Trong 1.2 giây rỉa mồi: mỗi lần nhún phao là một lần cá lao mõm chạm phao rồi lùi lại.
            float into = NibbleWindow - left;
            int count = NibbleCount(a);
            float dist = HoverDist;
            float wagBoost = 0f;
            for (int i = 0; i < count; i++)
            {
                float at = NibbleAt(count, i);
                if (into >= at - NibbleLungeLead && into < at)
                {
                    float u = (into - (at - NibbleLungeLead)) / NibbleLungeLead;
                    dist = Mathf.Lerp(HoverDist, 0.5f, EaseOutQuad(u));
                    wagBoost = 0.8f;
                    break;
                }
                if (into >= at && into < at + NibblePulse)
                {
                    float u = (into - at) / NibblePulse;
                    dist = Mathf.Lerp(0.5f, HoverDist + 0.8f, EaseOutCubic(u));
                    wagBoost = 1.0f * (1f - u);
                    break;
                }
            }
            float orbit = MathF.Sin(into * 2.6f + (a.Seed & 7)) * 0.22f;
            float angle = a.ApproachAngle + orbit;
            Vector2 pos = water + Dir(angle) * dist;
            float heading = angle + MathF.PI;
            _shadow.Draw(on, _map, pos, heading, a.FishMon, a.FishTier, timeSec * (6.5f + wagBoost * 6f), 0.75f + wagBoost * 0.65f, ShadowBaseAlpha * fade);
            return;
        }

        // Bơi vòng từ xa lại gần dần sau khi phao chạm nước.
        float uApproach = Mathf.Clamp(visibleAge / a.ApproachDuration, 0f, 1f);
        float eased = EaseOutQuad(uApproach);
        float curDist = Mathf.Lerp(ApproachStartDist, HoverDist, eased);
        float sweepSign = (a.Seed & 1) == 0 ? 1f : -1f;
        float angleNow = a.ApproachAngle + sweepSign * 0.65f * (1f - eased);
        Vector2 mouthNow = water + Dir(angleNow) * curDist;

        // Hướng bơi tiếp tuyến với đường cong vòng vào phao.
        float nextU = Mathf.Clamp(uApproach + 0.04f, 0f, 1f);
        float nextEased = EaseOutQuad(nextU);
        Vector2 mouthNext = water + Dir(a.ApproachAngle + sweepSign * 0.65f * (1f - nextEased)) * Mathf.Lerp(ApproachStartDist, HoverDist, nextEased);
        Vector2 tangent = mouthNext - mouthNow;
        float headingNow = tangent.LengthSquared() > 0.001f ? MathF.Atan2(tangent.Y, tangent.X) : angleNow + MathF.PI;

        _shadow.Draw(on, _map, mouthNow, headingNow, a.FishMon, a.FishTier, timeSec * 5.5f, 0.75f, ShadowBaseAlpha * fade);
    }

    private void DrawBubbles(CanvasItem on, Vector2 water, float part)
    {
        float time = (_steps + part) / _stepsPerSecond;
        for (int i = 0; i < 7; i++)
        {
            float life = (time * 2.2f + i * 0.37f) % 1f;
            Vector2 at = water + new Vector2((i - 3) * 2.6f + MathF.Sin(time * 5f + i) * 1.2f, 3f - life * 9f);
            float size = life < 0.5f ? 2f : 3f;
            on.DrawRect(new Rect2(at.Round() - Vector2.One, Vector2.One * (size + 2f)), new Color(RodOutlineColor, 0.55f * (1f - life)));
            on.DrawRect(new Rect2(at.Round(), Vector2.One * size), new Color(WaterBright, 1f - life * 0.6f));
        }
    }

    private void DrawFleeShadow(CanvasItem on, Angler a, float part)
    {
        float age = (_steps - a.Flee.StartStep + part) / _stepsPerSecond;
        if (age < 0f || age >= FleeDurationSec) return;
        float u = age / FleeDurationSec;
        float dist = a.Flee.Speed * age * (1f - 0.25f * u);
        Vector2 pos = a.Flee.StartPos + Dir(a.Flee.Angle) * dist;
        float alpha = ShadowBaseAlpha * (1f - u) * (1f - u);
        float timeSec = (_steps + part) / _stepsPerSecond;
        _shadow.Draw(on, _map, pos, a.Flee.Angle, a.Flee.Mon, a.Flee.Tier, timeSec * 24f, 1.8f, alpha);
    }

    private Vector2 EstimateShadowPos(Angler a, CauCa? line, Huong facing, Vector2 water, float part)
    {
        if (a.Phase == Phase.Bite) return water;
        if (a.Phase == Phase.Wait && line != null && line.Cho > 0)
        {
            float left = (line.Cho - part) / _stepsPerSecond;
            if (left <= NibbleWindow) return water + Dir(a.ApproachAngle) * HoverDist;
            float sinceTouch = MathF.Max(0f, (_steps - a.CastTouchStep + part) / _stepsPerSecond - ShadowAppearDelay);
            float u = EaseOutQuad(Mathf.Clamp(sinceTouch / a.ApproachDuration, 0f, 1f));
            return water + Dir(a.ApproachAngle) * Mathf.Lerp(ApproachStartDist, HoverDist, u);
        }
        return water + WorkMotion.Ahead(facing) * 4f;
    }

    // -------------------------------------------------------------------------
    // Mặt nước, cá sổng vọt lên, cần, dây và cá bay
    // -------------------------------------------------------------------------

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
                DrawRipple(on, water, Mathf.Lerp(2f, 7f + (a.FishTier - 1) * 1.5f, u), u < 0.45f ? WaterBright : WaterLight);
            }
        }
        else if (a.Phase == Phase.EarlyPull && a.MissTier == 1)
        {
            float u = Mathf.Clamp(t / EarlyPullEnd, 0f, 1f);
            DrawRipple(on, water, Mathf.Lerp(2f, 5.5f, u), u < 0.4f ? WaterBright : WaterLight);
            DrawSplashDrops(on, a.Seed, a.StartStep, water, t, 3, 9f, 18f);
        }
        else if (a.Phase == Phase.Miss && a.MissTier == 1)
        {
            float u = Mathf.Clamp(t / MissEnd, 0f, 1f);
            DrawRipple(on, water, Mathf.Lerp(2f, 5f, u), u < 0.4f ? WaterBright : WaterLight);
        }
        else if (a.Phase == Phase.Catch)
        {
            DrawCatchWater(on, a, facing, water, t);
        }

        // Cá to/vừa sổng vọt nửa thân khỏi mặt nước và đập đuôi tóe nước lớn.
        if (a.Breach.Active) DrawEscapeBreach(on, pictures, display, a, part);

        if (frame.ShowBobber) DrawBobber(on, pictures, display, frame.BobberPos, frame.BobberSunk);
    }

    private void DrawEscapeBreach(CanvasItem on, Pictures pictures, DisplayData display, Angler a, float part)
    {
        float age = (_steps - a.Breach.StartStep + part) / _stepsPerSecond;
        if (age < 0f || age >= a.Breach.Duration) return;
        float u = age / a.Breach.Duration;
        bool big = a.Breach.Tier >= 3;
        Vector2 origin = a.Breach.WaterPos;

        // Vòng loang kép và bọt tóe mạnh khi cá đập đuôi.
        float maxR = big ? 14f : 10f;
        DrawRipple(on, origin, Mathf.Lerp(2.5f, maxR, u), u < 0.4f ? WaterBright : WaterLight);
        if (u > 0.25f)
        {
            float u2 = (u - 0.25f) / 0.75f;
            DrawRipple(on, origin, Mathf.Lerp(2f, maxR * 0.85f, u2), u2 < 0.45f ? WaterBright : WaterLight);
        }
        DrawSplashDrops(on, a.Seed, a.Breach.StartStep, origin, age, big ? 12 : 7, big ? 19f : 13f, big ? 36f : 26f);
        DrawFoam(on, a.Seed, origin, big ? 6 : 4);

        // Nửa thân cá vọt khỏi mặt nước rồi lặn lại (cắt gọn ở đường mặt nước).
        float rise = MathF.Sin(u * MathF.PI);
        float maxShow = big ? 10f : 7f;
        float visibleH = MathF.Round(rise * maxShow);
        if (visibleH < 2f) return;

        float wiggle = MathF.Sin(u * MathF.PI * 5f) * (big ? 2.2f : 1.4f);
        bool flip = ((int)(u * 6f) + (a.Seed & 1)) % 2 == 0;
        Vector2 at = (origin + new Vector2(wiggle, 0f)).Round();

        string key = $"mon.{a.Breach.Mon}";
        if (pictures.Find(key) is { } picture)
        {
            float texH = picture.GetHeight();
            float srcH = MathF.Min(texH, visibleH);
            Vector2 destSize = new(flip ? -WorldView.TilePx : WorldView.TilePx, srcH);
            Vector2 corner = new(MathF.Round(at.X - WorldView.TilePx * 0.5f), MathF.Round(at.Y - srcH));
            on.DrawTextureRectRegion(picture, new Rect2(corner, destSize), new Rect2(0f, 0f, WorldView.TilePx, srcH));
        }
        else
        {
            Color col = new(display.MauTam.GetValueOrDefault(key, "#E6F5EC"));
            on.DrawRect(new Rect2(at.X - 4f, at.Y - visibleH, 8f, visibleH), col);
        }
        // Dải bọt trắng ngay cổ nước nơi thân cá chồi lên.
        on.DrawRect(new Rect2(at.X - 4f, at.Y - 1f, 8f, 1f), WaterBright);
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
        int count = NibbleCount(a);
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
        int tier = a.FishTier;

        // Giật: cá to tóe nước nhiều và cao hơn.
        if (t < 0.34f)
        {
            float u = Mathf.Clamp(t / 0.34f, 0f, 1f);
            float maxR = tier >= 3 ? 12f : tier == 2 ? 10f : 8.5f;
            int drops = tier >= 3 ? 12 : tier == 2 ? 8 : 5;
            DrawRipple(on, water, Mathf.Lerp(2f, maxR, u), u < 0.4f ? WaterBright : WaterLight);
            if (tier >= 2 && u > 0.2f)
                DrawRipple(on, water, Mathf.Lerp(2f, maxR * 0.72f, (u - 0.2f) / 0.8f), WaterLight);
            DrawSplashDrops(on, a.Seed, a.StartStep, water, t, drops, 13f + tier * 2.5f, 26f + tier * 4.5f);
        }

        // Ghì: đầu dây chạy qua lại, cá càng to nước càng sủi mạnh và bắn giọt.
        if (t >= CatchJerkEnd && t < a.FightEnd)
        {
            float u = (t - CatchJerkEnd) / (a.FightEnd - CatchJerkEnd);
            Vector2 at = FightWaterPoint(a, facing, water, u);
            float ringU = (t * (4.2f + tier * 0.6f)) % 1f;
            DrawRipple(on, at, Mathf.Lerp(2f, 4.5f + tier * 1.4f, ringU), ringU < 0.45f ? WaterBright : WaterLight);
            DrawFoam(on, a.Seed, at, tier >= 3 ? 7 : tier == 2 ? 5 : 3);
            if (tier >= 2)
            {
                float sprayAge = (t - CatchJerkEnd) % 0.22f;
                int spraySeed = a.StartStep + (int)((t - CatchJerkEnd) / 0.22f) * 11;
                DrawSplashDrops(on, a.Seed, spraySeed, at, sprayAge, tier >= 3 ? 5 : 3, 10f + tier * 2f, 16f + tier * 3f);
            }
        }

        // Nhấc: mặt nước loang vòng lớn chỗ cá vọt lên.
        if (t >= a.FightEnd && t < a.FightEnd + 0.45f)
        {
            float u = (t - a.FightEnd) / 0.45f;
            Vector2 exit = FightWaterPoint(a, facing, water, 1f);
            float maxR = tier >= 3 ? 16f : tier == 2 ? 13.5f : 11f;
            DrawRipple(on, exit, Mathf.Lerp(3f, maxR, u), u < 0.35f ? WaterBright : WaterLight);
            if (tier >= 3 && u > 0.18f)
                DrawRipple(on, exit, Mathf.Lerp(2.5f, maxR * 0.7f, (u - 0.18f) / 0.82f), WaterLight);
            DrawSplashDrops(on, a.Seed, a.StartStep + 7, exit, t - a.FightEnd, tier >= 3 ? 11 : tier == 2 ? 7 : 4, 11f + tier * 2.5f, 22f + tier * 4f);
        }
    }

    private void DrawRodAndLine(CanvasItem on, Angler a, Vector2 hand, Huong facing, VisualFrame frame)
    {
        int count = BuildRodPixels(hand, facing, frame.Rod);
        if (count == 0) return;

        if (frame.DrawLine)
        {
            Vector2 tip = new(_rodPts[count - 1].X + 0.5f, _rodPts[count - 1].Y + 0.5f);
            DrawFishingLine(on, a.Seed, tip, frame.LineEnd, frame.LineSag, frame.LineTension, frame.LineWhip);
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

    private void DrawFishingLine(CanvasItem on, int seed, Vector2 from, Vector2 to, float sag, float tension, float whip)
    {
        Vector2 mid = (from + to) * 0.5f + new Vector2(0f, sag);
        Vector2 delta = to - from;
        float len = delta.Length();
        Vector2 perp = len > 0.01f ? new Vector2(-delta.Y / len, delta.X / len) : Vector2.Right;

        for (int i = 0; i <= LineSegments; i++)
        {
            float u = (float)i / LineSegments;
            float inv = 1f - u;
            Vector2 pt = inv * inv * from + 2f * inv * u * mid + u * u * to;

            if (i > 0 && i < LineSegments)
            {
                float env = MathF.Sin(u * MathF.PI);
                // Dây căng thì rung theo lực căng.
                if (tension > 0.30f)
                {
                    float jitter = HashSigned(seed, _steps * 3 + i, 83) * tension * 0.95f * env;
                    pt += perp * jitter;
                }
                // Dây chùng quất ngược thành sóng hình chữ S khi sổng cá to.
                if (whip != 0f)
                {
                    float wave = MathF.Sin(u * MathF.Tau) * whip * env;
                    pt += perp * wave;
                }
            }
            _linePts[i] = pt;
        }

        Color col = tension <= 0.5f
            ? LineColor.Lerp(LineWarnColor, tension * 2f)
            : LineWarnColor.Lerp(LineStrainColor, (tension - 0.5f) * 2f);
        float width = Mathf.Lerp(LineWidth, LineTautWidth, tension);
        on.DrawPolyline(_linePts, col, width);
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
        float liftAge = t - a.FightEnd;
        int drops = a.FishTier >= 3 ? 5 : 3;
        for (int i = 0; i < drops; i++)
        {
            float dropAge = liftAge - i * 0.07f;
            if (dropAge < 0f || dropAge > 0.22f) continue;
            float dx = HashSigned(a.Seed, a.StartStep + i, 41) * (3f + a.FishTier * 0.6f);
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
        if (age < 0f || age > 0.34f) return;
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

    private void DrawFoam(CanvasItem on, int seed, Vector2 at, int count = 3)
    {
        int tick = _steps / 3;
        for (int i = 0; i < count; i++)
        {
            float dx = HashSigned(seed, tick + i, 67) * (3.2f + count * 0.35f);
            float dy = HashSigned(seed, tick + i, 71) * (1.6f + count * 0.18f);
            on.DrawRect(new Rect2(MathF.Round(at.X + dx), MathF.Round(at.Y + dy), 1, 1), i % 2 == 0 ? WaterBright : WaterLight);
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
    private Vector2 AnglerWater(Angler a, Huong facing) =>
        a.OnShadow ? new Vector2(a.WaterTile.X + 0.5f, a.WaterTile.Y + 0.5f) * WorldView.TilePx : WaterPoint(a.WaterTile, facing);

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
