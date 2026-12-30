using System;
using System.Collections.Generic;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Các hiệu ứng câu cá vẽ ở lớp <c>Sky</c>: dấu "!" pixel to trên đầu người đang có cá cắn, tấm khoe cá của người chơi
/// (tia sáng quay theo độ hiếm, hình <c>khoe.&lt;mon&gt;.png</c> phóng đúng tỉ lệ camera Nearest, tên cá, 1 tới 3 sao),
/// và chữ "Sổng mất!" khi người chơi hụt cá vừa hoặc to.
/// Toàn bộ thời gian lấy từ <see cref="FishingMotion"/> theo bước lõi cộng <c>part</c>, không dùng <c>delta</c>/Tween/<c>Random</c>.
/// </summary>
public partial class FishShowcase : Node2D
{
    private const int FishSpriteW = 48, FishSpriteH = 32;
    private const int NameFontSize = 28, EscapeFontSize = 26, TextOutline = 8;
    private const float NameTagClearance = 34f;
    private const float ShowcasePopSec = 0.22f;
    private const float ShowcaseFadeStart = 2.25f;
    private const int DetailFontSize = 24;
    private const float BitePopSec = 0.18f;
    private const float RaySpinSpeed = 0.72f;
    private const int RayCount = 8;

    // Biên an toàn tránh chồng lên các mảng HUD (Top, BodyBar, Storage, MiniMap, Bag/Help).
    private const float SafeMarginX = 24f;
    private const float SafeTop = 122f;
    private const float SafeBodyBarRight = 290f;
    private const float SafeBodyBarBottom = 192f;
    private const float SafeRightPanel = 304f;
    private const float SafeBottom = 128f;

    // Dấu "!" pixel 7 × 13 (kể cả viền #2A1A12).
    private static readonly string[] ExclamationArt =
    [
        ".#####.",
        "#HHHHH#",
        "#HYYYH#",
        "#HYYYH#",
        "#YYYYY#",
        ".#YYY#.",
        ".#YDY#.",
        ".#DDD#.",
        "..###..",
        ".......",
        "..###..",
        ".#HYD#.",
        "..###..",
    ];

    // Ngôi sao pixel 7 × 7 (kể cả viền #2A1A12).
    private static readonly string[] StarArt =
    [
        "...#...",
        "..#H#..",
        "##HYY##",
        "#HYYYY#",
        ".#YDY#.",
        ".#D#D#.",
        ".#...#.",
    ];

    private static readonly Color OutlineColor = new("#2A1A12");
    private static readonly Color GoldBright = new("#FFF6C8");
    private static readonly Color GoldMain = new("#FFD65A");
    private static readonly Color GoldShade = new("#DDAA38");
    private static readonly Color NameLight = new("#FFF8E8");
    private static readonly Color EscapeBigColor = new("#FFA488");
    private static readonly Color EscapeMedColor = new("#FFC078");
    private static readonly Color RibbonBg = new("#2B1E15", 0.84f);
    private static readonly Color RibbonEdge = new("#96633A", 0.92f);
    private static readonly Color Tier1Ray = new("#FFF3D2", 0.42f);
    private static readonly Color Tier2Ray = new("#FFD65A", 0.52f);
    private static readonly Color Tier3Ray = new("#FF9F43", 0.60f);
    private static readonly Color Tier3InnerRay = new("#FFF6C8", 0.50f);

    private GameData _data = null!;
    private DisplayData _display = null!;
    private Pictures _pictures = null!;
    private ISimulation? _sim;
    private StandingView _standing = null!;
    private PlayerView _player = null!;
    private FishingMotion _fishing = null!;
    private Font _font = null!;
    private float _part;

    // Bộ đệm vẽ tia sáng và callback duyệt người cắn để không cấp phát mỗi khung hình.
    private readonly Vector2[] _rayTri = new Vector2[3];
    private readonly Action<string, float> _visitBiting;
    private Transform2D _toScreen;
    private float _zoom = 3f;
    private Vector2 _viewportSize;

    public FishShowcase()
    {
        _visitBiting = DrawBiteForAngler;
        TextureFilter = TextureFilterEnum.Nearest;
    }

    public void Setup(GameData data, DisplayData display, Pictures pictures, ISimulation sim, StandingView standing, PlayerView player, FishingMotion fishing)
    {
        _data = data;
        (_display, _pictures, _sim, _standing, _player, _fishing) = (display, pictures, sim, standing, player, fishing);
        _font = ThemeDB.GetProjectTheme().DefaultFont ?? ThemeDB.FallbackFont;
    }

    /// <summary>Cập nhật phần lẻ của bước hiện tại và vẽ lại (gọi từ <c>Main._Process</c> cạnh <c>StandingView</c>).</summary>
    public void ShowAt(float part)
    {
        _part = part;
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_sim == null) return;
        _toScreen = GetViewport().GetCanvasTransform();
        _zoom = MathF.Max(1f, MathF.Round(_toScreen.Scale.X));
        _viewportSize = GetViewportRect().Size;

        // 1. Dấu "!" trên đầu mọi người câu đang có cá cắn.
        _fishing.ForEachBiting(_part, _visitBiting);

        // 2. Chữ "Sổng mất!" trên đầu người chơi khi vừa hụt cá vừa hoặc to.
        if (_fishing.TryGetEscapeNotice(_part, out int escTier, out float escAge, out float escDur))
            DrawEscapeNotice(escTier, escAge, escDur);

        // 3. Tấm khoe cá phía trên đầu người chơi.
        if (_fishing.TryGetShowcase(_part, out string itemId, out int tier, out float age, out float dur))
            DrawShowcase(itemId, Math.Min(tier, 3), age, dur);

        // 4. Nhịp kéo khi đang giằng co.
        if (_sim.Fight is { } fight) DrawFight(fight);
    }

    private void DrawBiteForAngler(string id, float elapsed)
    {
        if (!TryScreenHeadOf(id, out Vector2 head)) return;

        // Bật ra nảy to rồi co lại, sau đó nhấp nháy nhẹ.
        float scale;
        if (elapsed < BitePopSec)
        {
            float u = elapsed / BitePopSec;
            scale = u < 0.42f
                ? Mathf.Lerp(0.45f, 1.42f, EaseOutQuad(u / 0.42f))
                : Mathf.Lerp(1.42f, 1.0f, EaseOutQuad((u - 0.42f) / 0.58f));
        }
        else
        {
            scale = 1.0f + 0.06f * MathF.Sin((elapsed - BitePopSec) * 14f);
        }

        bool flash = elapsed >= BitePopSec && MathF.Sin((elapsed - BitePopSec) * 18f) > 0.25f;
        float bobY = elapsed >= BitePopSec ? MathF.Round(MathF.Sin((elapsed - BitePopSec) * 14f)) * (_zoom * 0.5f) : 0f;

        float px = MathF.Max(1f, MathF.Round(_zoom * scale));
        float artW = ExclamationArt[0].Length * px;
        float artH = ExclamationArt.Length * px;

        float x = Mathf.Clamp(MathF.Round(head.X - artW * 0.5f), SafeMarginX, _viewportSize.X - artW - SafeMarginX);
        float y = MathF.Max(8f, MathF.Round(head.Y - NameTagClearance - artH + bobY));
        DrawPixelBitmap(ExclamationArt, new Vector2(x, y), px, flash ? GoldBright : GoldMain, GoldBright, GoldShade, 1f);
    }

    private void DrawEscapeNotice(int tier, float age, float duration)
    {
        if (!_display.Chu.TryGetValue("tin.song_ca", out string? text)) return;
        Vector2 head = _toScreen * (_player.Position - new Vector2(0, _standing.PlayerHeight));

        float u = Mathf.Clamp(age / duration, 0f, 1f);
        float pop = age < 0.16f ? MathF.Sin((age / 0.16f) * MathF.PI * 0.5f) : 1f;
        float alpha = u > 0.72f ? 1f - EaseInQuad((u - 0.72f) / 0.28f) : 1f;
        float rise = 10f * pop + 18f * u;

        Vector2 size = _font.GetStringSize(text, fontSize: EscapeFontSize);
        float x = Mathf.Clamp(head.X - size.X * 0.5f, SafeMarginX, _viewportSize.X - size.X - SafeMarginX);
        float y = MathF.Max(SafeTop, head.Y - NameTagClearance - rise);
        Vector2 baseline = new Vector2(x, y - size.Y + _font.GetAscent(EscapeFontSize)).Round();

        Color mainCol = new(tier >= 3 ? EscapeBigColor : EscapeMedColor, alpha);
        Color outCol = new(OutlineColor, alpha);
        DrawStringOutline(_font, baseline, text, fontSize: EscapeFontSize, size: TextOutline, modulate: outCol);
        DrawString(_font, baseline, text, fontSize: EscapeFontSize, modulate: mainCol);
    }

    private void DrawShowcase(string itemId, int tier, float age, float duration)
    {
        float popU = Mathf.Clamp(age / ShowcasePopSec, 0f, 1f);
        float popEase = EaseOutBack(popU);
        float fadeU = age > ShowcaseFadeStart ? Mathf.Clamp((age - ShowcaseFadeStart) / (duration - ShowcaseFadeStart), 0f, 1f) : 0f;
        float alpha = 1f - EaseInQuad(fadeU);
        if (alpha <= 0.01f) return;

        // Kích thước tấm khoe: hình cá phóng đúng số nguyên bằng tỉ lệ camera (điểm ảnh đều nhau, Nearest).
        Texture2D? bigPic = _pictures.Find($"khoe.{itemId}");
        float fishW = (bigPic?.GetWidth() ?? FishSpriteW) * _zoom;
        float fishH = (bigPic?.GetHeight() ?? FishSpriteH) * _zoom;
        string name = _display.Chu.GetValueOrDefault($"mon.{itemId}", itemId);
        Vector2 nameSize = _font.GetStringSize(name, fontSize: NameFontSize);
        float starPx = _zoom;
        float starW = StarArt[0].Length * starPx;
        float starH = StarArt.Length * starPx;
        float starsGap = 6f;
        float starsRowW = tier * starW + (tier - 1) * starsGap;

        string detail = Detail(itemId);
        Vector2 detailSize = _font.GetStringSize(detail, fontSize: DetailFontSize);
        float cardW = MathF.Max(MathF.Max(fishW + 24f, detailSize.X + 24f), MathF.Max(nameSize.X + 36f, starsRowW + 24f));
        float cardH = fishH + 10f + nameSize.Y + 8f + starH + 10f + detailSize.Y + 6f;

        Vector2 playerHead = _toScreen * (_player.Position - new Vector2(0, _standing.PlayerHeight));
        float desiredCx = playerHead.X;
        float desiredBottom = playerHead.Y - NameTagClearance - 8f;
        Vector2 cardTopLeft = ClampShowcaseRect(desiredCx, desiredBottom, cardW, cardH, playerHead);

        // Nảy ra có đà từ dưới lên, mờ dần và trôi nhẹ lên khi tắt.
        float popOffsetY = (1f - popEase) * 26f - fadeU * 14f;
        Vector2 origin = new Vector2(MathF.Round(cardTopLeft.X), MathF.Round(cardTopLeft.Y + popOffsetY));
        Vector2 fishCenter = new Vector2(MathF.Round(origin.X + cardW * 0.5f), MathF.Round(origin.Y + fishH * 0.5f));

        // 1. Tia sáng quay chậm phía sau, màu theo độ hiếm.
        float rayScale = MathF.Max(0.25f, popEase);
        DrawRarityRays(fishCenter, tier, age, rayScale, alpha);

        // 2. Hình cá khoe to 48 × 32 phóng nguyên đúng bằng tỉ lệ camera (Nearest).
        Vector2 fishCorner = new Vector2(MathF.Round(fishCenter.X - fishW * 0.5f), MathF.Round(fishCenter.Y - fishH * 0.5f));
        Color tint = new(1f, 1f, 1f, alpha);
        if (bigPic != null)
        {
            DrawTextureRect(bigPic, new Rect2(fishCorner, fishW, fishH), tile: false, modulate: tint);
        }
        else if (_pictures.Find($"mon.{itemId}") is { } fallback)
        {
            float side = WorldView.TilePx * _zoom * 2f;
            Vector2 fc = new Vector2(MathF.Round(fishCenter.X - side * 0.5f), MathF.Round(fishCenter.Y - side * 0.5f));
            DrawTextureRectRegion(fallback, new Rect2(fc, side, side), new Rect2(0, 0, WorldView.TilePx, fallback.GetHeight()), tint);
        }

        // 3. Tên cá gọn gàng trên dải nền tối để đọc rõ trên mọi nền (cỏ, sông, đêm).
        float nameTop = MathF.Round(origin.Y + fishH + 8f);
        Rect2 ribbon = new(MathF.Round(fishCenter.X - nameSize.X * 0.5f - 14f), nameTop - 3f, MathF.Round(nameSize.X + 28f), MathF.Round(nameSize.Y + 6f));
        DrawRect(ribbon, new Color(RibbonBg, RibbonBg.A * alpha));
        DrawRect(ribbon, new Color(tier >= 3 ? GoldMain : RibbonEdge, alpha * 0.9f), filled: false, width: 2f);

        Vector2 baseline = new Vector2(MathF.Round(fishCenter.X - nameSize.X * 0.5f), MathF.Round(nameTop + _font.GetAscent(NameFontSize)));
        Color nameCol = new(tier >= 3 ? GoldMain : NameLight, alpha);
        DrawStringOutline(_font, baseline, name, fontSize: NameFontSize, size: TextOutline, modulate: new Color(OutlineColor, alpha));
        DrawString(_font, baseline, name, fontSize: NameFontSize, modulate: nameCol);

        // 4. 1 tới 3 ngôi sao pixel theo độ hiếm.
        float starsTop = MathF.Round(ribbon.End.Y + 6f);
        float startX = MathF.Round(fishCenter.X - starsRowW * 0.5f);
        for (int i = 0; i < tier; i++)
        {
            float sx = startX + i * (starW + starsGap);
            float twinkle = tier >= 3 && MathF.Sin(age * 10f + i * 2.1f) > 0.35f ? 1f : 0f;
            DrawPixelBitmap(StarArt, new Vector2(sx, starsTop), starPx, twinkle > 0f ? GoldBright : GoldMain, GoldBright, GoldShade, alpha);
        }

        // 5. Dài, nặng và dấu loài mới, kỷ lục, đầu đàn.
        Vector2 detailAt = new(MathF.Round(fishCenter.X - detailSize.X * 0.5f), MathF.Round(starsTop + starH + 4f + _font.GetAscent(DetailFontSize)));
        DrawStringOutline(_font, detailAt, detail, fontSize: DetailFontSize, size: TextOutline, modulate: new Color(OutlineColor, alpha));
        DrawString(_font, detailAt, detail, fontSize: DetailFontSize, modulate: new Color(NameLight, alpha));
    }

    private string Detail(string itemId)
    {
        (int length, bool leader, bool newSpecies, bool record) = _fishing.ShowcaseMarks;
        string text = FishText.Size(_display, _data, itemId, length);
        if (leader) text += "  " + _display.Chu["so_ca.dau_dan"];
        if (newSpecies) text += "  " + _display.Chu["so_ca.loai_moi"];
        else if (record) text += "  " + _display.Chu["so_ca.ky_luc"];
        return text;
    }

    /// <summary>Chấm nhịp trên đầu người kéo, kèm chữ nhắc với cá to.</summary>
    private void DrawFight(FishFight fight)
    {
        Vector2 head = _toScreen * (_player.Position - new Vector2(0, _standing.PlayerHeight));
        float dot = _zoom * 5f, gap = _zoom * 2f, width = fight.Needed * dot + (fight.Needed - 1) * gap;
        Vector2 at = new(MathF.Round(head.X - width * 0.5f), MathF.Max(SafeTop, MathF.Round(head.Y - NameTagClearance - dot - _zoom * 6f)));
        for (int i = 0; i < fight.Needed; i++)
        {
            Rect2 pip = new(at.X + i * (dot + gap), at.Y, dot, dot);
            DrawRect(pip.Grow(_zoom), OutlineColor);
            DrawRect(pip, i < fight.Beats ? GoldMain : new Color(NameLight, 0.45f));
        }
        if (fight.Size < 2) return;
        string text = _display.Chu[fight.Red ? "tin.day_do" : fight.Bubbling ? "tin.bam_di" : "tin.cho_bot"];
        Vector2 size = _font.GetStringSize(text, fontSize: EscapeFontSize);
        Vector2 baseline = new(MathF.Round(head.X - size.X * 0.5f), at.Y - 10f);
        DrawStringOutline(_font, baseline, text, fontSize: EscapeFontSize, size: TextOutline, modulate: OutlineColor);
        DrawString(_font, baseline, text, fontSize: EscapeFontSize, modulate: fight.Red ? EscapeBigColor : fight.Bubbling ? GoldBright : NameLight);
    }

    private void DrawRarityRays(Vector2 center, int tier, float age, float scale, float alpha)
    {
        Color mainRay = tier >= 3 ? Tier3Ray : tier == 2 ? Tier2Ray : Tier1Ray;
        Color outerCol = new(mainRay, mainRay.A * alpha);
        float outerRadius = (tier >= 3 ? 86f : tier == 2 ? 78f : 70f) * scale;
        float halfAngle = tier >= 3 ? 0.21f : 0.17f;
        float baseAngle = age * RaySpinSpeed;

        // Quầng sáng mềm phía tâm.
        DrawCircle(center, outerRadius * 0.46f, new Color(tier >= 3 ? GoldMain : NameLight, 0.24f * alpha));

        for (int i = 0; i < RayCount; i++)
        {
            float a = baseAngle + i * (MathF.Tau / RayCount);
            float r = i % 2 == 0 ? outerRadius : outerRadius * 0.78f;
            float w = i % 2 == 0 ? halfAngle : halfAngle * 0.72f;
            _rayTri[0] = center;
            _rayTri[1] = center + new Vector2(MathF.Cos(a - w), MathF.Sin(a - w)) * r;
            _rayTri[2] = center + new Vector2(MathF.Cos(a + w), MathF.Sin(a + w)) * r;
            DrawColoredPolygon(_rayTri, outerCol);
        }

        if (tier >= 3)
        {
            // Lớp tia vàng sáng quay ngược nhẹ và vài đốm sao cho cá hiếm 3 sao.
            Color innerCol = new(Tier3InnerRay, Tier3InnerRay.A * alpha);
            float innerR = outerRadius * 0.66f;
            for (int i = 0; i < RayCount; i++)
            {
                float a = -baseAngle * 0.65f + i * (MathF.Tau / RayCount) + 0.2f;
                _rayTri[0] = center;
                _rayTri[1] = center + new Vector2(MathF.Cos(a - 0.10f), MathF.Sin(a - 0.10f)) * innerR;
                _rayTri[2] = center + new Vector2(MathF.Cos(a + 0.10f), MathF.Sin(a + 0.10f)) * innerR;
                DrawColoredPolygon(_rayTri, innerCol);
            }

            for (int i = 0; i < 4; i++)
            {
                float sa = baseAngle * 1.1f + i * (MathF.Tau / 4f) + 0.4f;
                float sr = (62f + 8f * MathF.Sin(age * 6f + i * 1.7f)) * scale;
                Vector2 sp = (center + new Vector2(MathF.Cos(sa), MathF.Sin(sa)) * sr).Round();
                Color sc = new(GoldBright, (0.65f + 0.35f * MathF.Sin(age * 9f + i * 2f)) * alpha);
                float p = _zoom;
                DrawRect(new Rect2(sp.X - p, sp.Y, p * 3f, p), sc);
                DrawRect(new Rect2(sp.X, sp.Y - p, p, p * 3f), sc);
            }
        }
    }

    private Vector2 ClampShowcaseRect(float desiredCx, float desiredBottom, float w, float h, Vector2 playerHead)
    {
        float minX = SafeMarginX;
        float maxX = MathF.Max(minX, _viewportSize.X - SafeRightPanel - w);
        float x = Mathf.Clamp(desiredCx - w * 0.5f, minX, maxX);

        float minY = x < SafeBodyBarRight ? SafeBodyBarBottom : SafeTop;
        float maxY = MathF.Max(minY, _viewportSize.Y - SafeBottom - h);
        float y = Mathf.Clamp(desiredBottom - h, minY, maxY);

        // Nếu người chơi đứng sát mép trên khiến tấm khoe bị đẩy xuống đè lên đầu, dịch ngang né sang bên thoáng hơn.
        if (y + h > playerHead.Y - 12f && x < playerHead.X + 44f && x + w > playerHead.X - 44f)
        {
            float leftAlt = playerHead.X - 54f - w;
            float rightAlt = playerHead.X + 54f;
            if (leftAlt >= minX) x = leftAlt;
            else if (rightAlt <= maxX) x = rightAlt;
        }
        return new Vector2(x, y);
    }

    private bool TryScreenHeadOf(string id, out Vector2 head)
    {
        if (id == StandingView.PlayerKey)
        {
            head = _toScreen * (_player.Position - new Vector2(0, _standing.PlayerHeight));
            return true;
        }
        if (_sim?.State.BanChoi is { } list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                TrangThaiBanChoi b = list[i];
                if (b.Id != id || b.Than.VungId != _sim.Region.VungId) continue;
                head = _toScreen * (_standing.PositionOf(b) - new Vector2(0, _standing.HeightOf(b)));
                return true;
            }
        }
        head = Vector2.Zero;
        return false;
    }

    private void DrawPixelBitmap(string[] rows, Vector2 topLeft, float px, Color main, Color bright, Color shade, float alpha)
    {
        Color o = new(OutlineColor, alpha);
        Color m = new(main, alpha);
        Color h = new(bright, alpha);
        Color d = new(shade, alpha);
        for (int r = 0; r < rows.Length; r++)
        {
            string row = rows[r];
            for (int c = 0; c < row.Length; c++)
            {
                char ch = row[c];
                if (ch == '.') continue;
                Color col = ch switch
                {
                    '#' => o,
                    'H' => h,
                    'D' => d,
                    _ => m,
                };
                DrawRect(new Rect2(topLeft.X + c * px, topLeft.Y + r * px, px, px), col);
            }
        }
    }

    private static float EaseOutQuad(float u) => 1f - (1f - u) * (1f - u);

    private static float EaseInQuad(float u) => u * u;

    private static float EaseOutBack(float u)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        float t = u - 1f;
        return 1f + c3 * t * t * t + c1 * t * t;
    }
}
