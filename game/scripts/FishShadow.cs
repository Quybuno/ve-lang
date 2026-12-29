using System;
using System.Collections.Generic;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Bóng cá nhìn từ trên dưới mặt nước: 3 cỡ theo độ hiếm (<c>HeSo</c> thấp là hiếm và to), dáng riêng cho tôm và lươn,
/// đuôi quẫy theo nhịp và cắt chặt trong ô nước để không bơi lên bờ. Dùng lại một bảng điểm ảnh nhỏ nên không cấp phát mỗi khung hình.
/// </summary>
public sealed class FishShadow
{
    /// <summary>Cỡ bóng cá theo bậc hiếm 1, 2, 3 (px chiều dài).</summary>
    private const float SmallLength = 7f, MediumLength = 11f, LargeLength = 15f;
    private const float SmallWidth = 1.6f, MediumWidth = 2.3f, LargeWidth = 3.1f;
    private const float GiantLength = 25f, GiantWidth = 5.4f;
    private const float EelLength = 16f, EelHalfWidth = 1.15f;
    private const float ShrimpLength = 8.5f, ShrimpHalfWidth = 1.6f;

    /// <summary>Lùi khỏi mép bờ chừng này điểm ảnh để bóng không lem lên cỏ hay đất.</summary>
    private const int BankMarginPx = 2;

    /// <summary>Ô đệm dùng lại để mỗi điểm ảnh mờ chỉ tô một lần, tránh chồng đục.</summary>
    private const int StampSide = 60;
    private const int StampHalf = StampSide / 2;

    private static readonly Color ShadowTint = new("#122B3E");
    private readonly byte[] _stamp = new byte[StampSide * StampSide];

    /// <summary>Xác định cỡ và số sao (1: nhỏ/thường, 2: vừa, 3: to/hiếm) từ <c>HeSo</c> trong <c>data.Ca</c>.</summary>
    public static int TierOf(GameData data, string? mon)
    {
        if (string.IsNullOrEmpty(mon)) return 1;
        IReadOnlyList<Ca> fish = data.Ca;
        for (int i = 0; i < fish.Count; i++)
        {
            if (fish[i].Mon != mon) continue;
            return fish[i].Cu != null ? 4 : fish[i].Size() + 1;
        }
        return 1;
    }

    /// <summary>Kiểm tra một điểm ảnh bản đồ có nằm trong lòng nước (không chạm mép bờ) hay không.</summary>
    public static bool IsWaterPixel(VillageMap map, int px, int py)
    {
        int tx = FloorDiv(px, WorldView.TilePx);
        int ty = FloorDiv(py, WorldView.TilePx);
        if (!IsWaterTile(map, tx, ty)) return false;

        int lx = px - tx * WorldView.TilePx;
        int ly = py - ty * WorldView.TilePx;
        if (lx < BankMarginPx && !IsWaterTile(map, tx - 1, ty)) return false;
        if (lx >= WorldView.TilePx - BankMarginPx && !IsWaterTile(map, tx + 1, ty)) return false;
        if (ly < BankMarginPx && !IsWaterTile(map, tx, ty - 1)) return false;
        if (ly >= WorldView.TilePx - BankMarginPx && !IsWaterTile(map, tx, ty + 1)) return false;
        return true;
    }

    /// <summary>Tìm góc hướng ra vùng nước thoáng quanh phao để cá bơi tới từ xa hoặc vút đi không đâm vào bờ.</summary>
    public static float PickWaterAngle(VillageMap map, Vector2 origin, float fallbackAngle, int seed)
    {
        const int directions = 12;
        int bestScore = -1;
        float bestAngle = fallbackAngle;
        int start = Math.Abs(seed) % directions;

        for (int i = 0; i < directions; i++)
        {
            int idx = (start + i) % directions;
            float angle = idx * (MathF.Tau / directions);
            float dx = MathF.Cos(angle), dy = MathF.Sin(angle);
            int score = 0;
            if (IsWaterPixel(map, (int)MathF.Round(origin.X + dx * 8f), (int)MathF.Round(origin.Y + dy * 8f))) score += 2;
            if (IsWaterPixel(map, (int)MathF.Round(origin.X + dx * 16f), (int)MathF.Round(origin.Y + dy * 16f))) score += 3;
            if (IsWaterPixel(map, (int)MathF.Round(origin.X + dx * 24f), (int)MathF.Round(origin.Y + dy * 24f))) score += 3;
            if (score > bestScore)
            {
                bestScore = score;
                bestAngle = angle;
            }
        }
        return bestAngle;
    }

    /// <summary>
    /// Vẽ một bóng cá nhìn từ trên.
    /// <paramref name="mouthPos"/> là vị trí mõm cá, <paramref name="heading"/> là hướng mõm đang quay tới (rad).
    /// </summary>
    public void Draw(CanvasItem on, VillageMap map, Vector2 mouthPos, float heading, string? mon, int tier, float wagPhase, float wagAmp, float alpha)
    {
        if (alpha <= 0.01f) return;

        int originX = (int)MathF.Round(mouthPos.X) - StampHalf;
        int originY = (int)MathF.Round(mouthPos.Y) - StampHalf;
        Array.Clear(_stamp);

        int minX = StampSide, maxX = -1, minY = StampSide, maxY = -1;
        // Hướng từ mõm dọc về phía đuôi.
        float bx = -MathF.Cos(heading), by = -MathF.Sin(heading);
        float px = -by, py = bx;

        if (mon == "luon")
            StampEel(mouthPos, originX, originY, bx, by, px, py, wagPhase, wagAmp, ref minX, ref maxX, ref minY, ref maxY);
        else if (mon == "tom")
            StampShrimp(mouthPos, originX, originY, bx, by, px, py, wagPhase, wagAmp, ref minX, ref maxX, ref minY, ref maxY);
        else
            StampFish(mouthPos, originX, originY, bx, by, px, py, tier, wagPhase, wagAmp, ref minX, ref maxX, ref minY, ref maxY);

        if (maxX < minX) return;

        Color edgeCol = new(ShadowTint, alpha * 0.72f);
        Color coreCol = new(ShadowTint, MathF.Min(0.68f, alpha));

        for (int sy = minY; sy <= maxY; sy++)
        {
            int wy = originY + sy;
            int row = sy * StampSide;
            for (int sx = minX; sx <= maxX; sx++)
            {
                byte v = _stamp[row + sx];
                if (v == 0) continue;
                int wx = originX + sx;
                if (!IsWaterPixel(map, wx, wy)) continue;
                on.DrawRect(new Rect2(wx, wy, 1, 1), v >= 2 ? coreCol : edgeCol);
            }
        }
    }

    private void StampFish(Vector2 mouth, int ox, int oy, float bx, float by, float px, float py, int tier,
        float wagPhase, float wagAmp, ref int minX, ref int maxX, ref int minY, ref int maxY)
    {
        float length = tier >= 4 ? GiantLength : tier >= 3 ? LargeLength : tier == 2 ? MediumLength : SmallLength;
        float maxHalfW = tier >= 4 ? GiantWidth : tier >= 3 ? LargeWidth : tier == 2 ? MediumWidth : SmallWidth;
        int steps = (int)MathF.Ceiling(length * 2f);

        for (int i = 0; i <= steps; i++)
        {
            float u = (float)i / steps;
            float dist = u * length;
            // Đuôi quẫy tăng dần về sau, mõm giữ ổn định.
            float sway = MathF.Sin(wagPhase - u * 3.2f) * wagAmp * (u * u) * (length * 0.17f);
            float halfW = FishHalfWidth(u, maxHalfW);

            float cx = mouth.X + bx * dist + px * sway;
            float cy = mouth.Y + by * dist + py * sway;
            StampSlice(cx, cy, ox, oy, px, py, halfW, u < 0.78f ? (byte)2 : (byte)1, ref minX, ref maxX, ref minY, ref maxY);

            // Hai vây ngực mảnh ở vai cho cá vừa và to.
            if (tier >= 2 && u >= 0.28f && u <= 0.42f)
            {
                float finOut = halfW + (tier >= 3 ? tier - 1.5f : 1.0f) * MathF.Sin((u - 0.28f) / 0.14f * MathF.PI);
                Plot(cx + px * finOut, cy + py * finOut, ox, oy, 1, ref minX, ref maxX, ref minY, ref maxY);
                Plot(cx - px * finOut, cy - py * finOut, ox, oy, 1, ref minX, ref maxX, ref minY, ref maxY);
            }
        }
    }

    private static float FishHalfWidth(float u, float maxHalfW)
    {
        if (u < 0.26f) return maxHalfW * MathF.Sin((u / 0.26f) * MathF.PI * 0.5f);
        if (u < 0.74f)
        {
            float k = (u - 0.26f) / 0.48f;
            return maxHalfW * (1f - 0.72f * k * k);
        }
        // Đuôi cá xòe ra cuối cùng.
        float t = (u - 0.74f) / 0.26f;
        return maxHalfW * (0.28f + 0.52f * t);
    }

    /// <summary>Lươn: thân dài mảnh uốn sóng chữ S rõ dọc cả mình.</summary>
    private void StampEel(Vector2 mouth, int ox, int oy, float bx, float by, float px, float py,
        float wagPhase, float wagAmp, ref int minX, ref int maxX, ref int minY, ref int maxY)
    {
        int steps = 32;
        for (int i = 0; i <= steps; i++)
        {
            float u = (float)i / steps;
            float dist = u * EelLength;
            float sway = MathF.Sin(wagPhase - u * 5.8f) * (1.2f + wagAmp * 1.4f) * (0.25f + 0.75f * u);
            float halfW = u < 0.10f ? EelHalfWidth * (0.5f + 5f * u)
                : u < 0.75f ? EelHalfWidth
                : EelHalfWidth * MathF.Max(0.25f, 1f - (u - 0.75f) / 0.25f);

            float cx = mouth.X + bx * dist + px * sway;
            float cy = mouth.Y + by * dist + py * sway;
            StampSlice(cx, cy, ox, oy, px, py, halfW, u < 0.85f ? (byte)2 : (byte)1, ref minX, ref maxX, ref minY, ref maxY);
        }
    }

    /// <summary>Tôm: thân nhỏ cong chữ C nhẹ, hai sợi râu vươn về trước và đuôi quạt nhỏ.</summary>
    private void StampShrimp(Vector2 mouth, int ox, int oy, float bx, float by, float px, float py,
        float wagPhase, float wagAmp, ref int minX, ref int maxX, ref int minY, ref int maxY)
    {
        int steps = 18;
        float curlSign = 1f;
        float twitch = MathF.Sin(wagPhase * 1.4f) * wagAmp * 0.55f;

        for (int i = 0; i <= steps; i++)
        {
            float u = (float)i / steps;
            float dist = u * ShrimpLength;
            // Dáng cong mềm chữ C đặc trưng của tôm.
            float curve = curlSign * (MathF.Sin(u * MathF.PI) * 1.8f + u * u * (1.1f + twitch));
            float halfW = u < 0.35f ? ShrimpHalfWidth * (0.45f + u * 1.55f)
                : u < 0.82f ? ShrimpHalfWidth * (1f - (u - 0.35f) * 0.85f)
                : ShrimpHalfWidth * (0.6f + (u - 0.82f) * 3.2f);

            float cx = mouth.X + bx * dist + px * curve;
            float cy = mouth.Y + by * dist + py * curve;
            StampSlice(cx, cy, ox, oy, px, py, halfW, u < 0.82f ? (byte)2 : (byte)1, ref minX, ref maxX, ref minY, ref maxY);
        }

        // Hai sợi râu mảnh nhô nhẹ phía trước mõm tôm.
        for (int side = -1; side <= 1; side += 2)
        {
            for (int k = 1; k <= 3; k++)
            {
                float fx = mouth.X - bx * k + px * (side * k * 0.7f);
                float fy = mouth.Y - by * k + py * (side * k * 0.7f);
                Plot(fx, fy, ox, oy, 1, ref minX, ref maxX, ref minY, ref maxY);
            }
        }
    }

    private void StampSlice(float cx, float cy, int ox, int oy, float px, float py, float halfW, byte coreVal,
        ref int minX, ref int maxX, ref int minY, ref int maxY)
    {
        int n = Math.Max(0, (int)MathF.Ceiling(halfW * 2f));
        if (n == 0)
        {
            Plot(cx, cy, ox, oy, coreVal, ref minX, ref maxX, ref minY, ref maxY);
            return;
        }
        for (int j = -n; j <= n; j++)
        {
            float frac = (float)j / n;
            float w = frac * halfW;
            byte val = MathF.Abs(frac) < 0.55f ? coreVal : (byte)1;
            Plot(cx + px * w, cy + py * w, ox, oy, val, ref minX, ref maxX, ref minY, ref maxY);
        }
    }

    private void Plot(float wx, float wy, int ox, int oy, byte val, ref int minX, ref int maxX, ref int minY, ref int maxY)
    {
        int sx = (int)MathF.Round(wx) - ox;
        int sy = (int)MathF.Round(wy) - oy;
        if ((uint)sx >= StampSide || (uint)sy >= StampSide) return;
        int idx = sy * StampSide + sx;
        if (val > _stamp[idx]) _stamp[idx] = val;
        if (sx < minX) minX = sx;
        if (sx > maxX) maxX = sx;
        if (sy < minY) minY = sy;
        if (sy > maxY) maxY = sy;
    }

    private static bool IsWaterTile(VillageMap map, int tx, int ty)
    {
        Tile t = new(tx, ty);
        return map.Contains(t) && map.GroundAt(t).Cau;
    }

    private static int FloorDiv(int a, int b) => a >= 0 ? a / b : -((-a + b - 1) / b);
}
