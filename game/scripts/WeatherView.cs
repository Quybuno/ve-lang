using System;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>Mưa phùn phủ cả màn hình trong ngày mưa, lá rơi trong ngày thu tạnh ráo, sương trong ngày đông, theo bảng lớp phủ ở mục 4.3 của ART_UI_SPEC.md.</summary>
public partial class WeatherView : Control
{
    private const int Drops = 220;
    private const float Fall = 900, Slant = -0.22f, Length = 26;

    private static readonly Color Drop = new("#F0FAF6", 0.45f), Haze = new("#E0ECE2", 0.14f);

    private const string LeafSeason = "thu";
    private const int Leaves = 16;
    private const float LeafFall = 55, LeafDrift = -30, LeafSway = 34, LeafMargin = 40, LeafPixel = 3;

    private static readonly Color[] LeafColors = [new("#E0A23A"), new("#D9742F"), new("#EFC457")];

    // Mỗi lớp sương: phần mặt đất nó phủ, trôi mấy pixel một giây, và những giờ nó hiện. Sáng sớm đủ ba lớp, trưa chỉ còn một.
    private const string FogSeason = "dong";
    private const float FogAlpha = 0.13f, FogFadeMinutes = 45;
    private const int FogPixel = 6, FogWidth = 320, FogHeight = 180;

    private static readonly Color Fog = new("#EEF1EA");
    private static readonly (float Cover, float Drift, int Until, int From)[] FogLayers =
        [(0.5f, 9, 24 * 60, 0), (0.45f, -14, 10 * 60 + 30, 17 * 60), (0.4f, 22, 9 * 60, 24 * 60)];

    private readonly Texture2D?[] _fog = new Texture2D?[FogLayers.Length];
    private GameData _data = null!;
    private ISimulation? _sim;
    private double _time;

    public void Setup(GameData data, ISimulation sim) => (_data, _sim) = (data, sim);

    public override void _Ready() => TextureRepeat = TextureRepeatEnum.Enabled;

    public override void _Process(double delta)
    {
        if (_sim == null) return;
        Visible = _sim.IsRaining || _sim.Season is LeafSeason or FogSeason;
        if (!Visible) return;
        _time += delta;
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_sim!.IsRaining) DrawRain();
        else if (_sim.Season == LeafSeason) DrawLeaves();
        else DrawFog();
    }

    /// <summary>Từng mảng sương phẳng màu trôi ngang, nằm yên trên mặt đất khi người chơi bước đi.</summary>
    private void DrawFog()
    {
        int now = _data.CanBang.TimeAt(_sim!.State.BuocTrongNgay).Minutes;
        Vector2 ground = GetViewport().CanvasTransform.Origin;
        for (int i = 0; i < FogLayers.Length; i++)
        {
            (float cover, float drift, int until, int from) = FogLayers[i];
            float strength = Mathf.Clamp(Math.Max(until - now, now - from) / FogFadeMinutes, 0, 1);
            if (strength == 0) continue;
            _fog[i] ??= FogTexture(i, cover);
            Vector2 at = ((ground + new Vector2((float)_time * drift, 0)) / FogPixel).Round();
            DrawTextureRectRegion(_fog[i], new Rect2(Vector2.Zero, Size), new Rect2(-at, Size / FogPixel), new Color(Fog, FogAlpha * strength));
        }
    }

    /// <summary>Mảng sương bẹt theo chiều ngang, ghép liền được bốn phía. Chỉ có chỗ có và chỗ không, không chuyển màu mịn.</summary>
    private static ImageTexture FogTexture(int seed, float cover)
    {
        using FastNoiseLite noise = new() { Seed = seed + 1, Frequency = 0.02f, FractalOctaves = 3 };
        using Image shades = noise.GetSeamlessImage(FogWidth, FogHeight * 3);
        using Image mask = Image.CreateEmpty(FogWidth, FogHeight, false, Image.Format.Rgba8);
        for (int y = 0; y < FogHeight; y++)
            for (int x = 0; x < FogWidth; x++)
                mask.SetPixel(x, y, shades.GetPixel(x, y * 3).R > 1 - cover ? Colors.White : Colors.Transparent);
        return ImageTexture.CreateFromImage(mask);
    }

    /// <summary>Lá chao qua chao lại, lúc ngang lúc dọc, thưa thôi để không rối mắt.</summary>
    private void DrawLeaves()
    {
        Vector2 room = Size + new Vector2(2, 2) * LeafMargin;
        for (int i = 0; i < Leaves; i++)
        {
            float place = i * 0.61803f % 1, speed = 0.75f + i * 0.37f % 0.5f;
            double turn = _time * (0.9 + speed) + i;
            double x = place * room.X + _time * LeafDrift * speed + Math.Sin(turn) * LeafSway, y = i * 137.5 + _time * LeafFall * speed;
            Vector2 at = new Vector2(Mathf.PosMod((float)x, room.X), Mathf.PosMod((float)y, room.Y)) - new Vector2(LeafMargin, LeafMargin);
            bool flat = Math.Cos(turn) > 0;
            DrawRect(new Rect2(at.Snapped(LeafPixel), (flat ? new Vector2(3, 2) : new Vector2(2, 3)) * LeafPixel), LeafColors[i % LeafColors.Length]);
        }
    }

    private void DrawRain()
    {
        DrawRect(new Rect2(Vector2.Zero, Size), Haze);
        float height = Size.Y + Length, width = Size.X - height * Slant;
        for (int i = 0; i < Drops; i++)
        {
            // Mỗi giọt một chỗ và một tốc độ cố định, suy từ số thứ tự.
            float place = i * 0.61803f % 1, speed = 0.8f + i * 0.37f % 0.4f;
            float y = (float)((i * 137.5 + _time * Fall * speed) % height);
            Vector2 at = new(place * width + y * Slant, y - Length);
            DrawLine(at, at + new Vector2(Slant, 1) * Length, Drop, 2);
        }
    }
}
