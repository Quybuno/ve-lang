using System;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Trời sáng tối theo giờ, theo <c>data/anh_sang.json</c>. Vẽ một tấm màu nhỏ, mỗi điểm bằng một điểm ảnh của hình pixel: nền là màu trời,
/// chỗ có đèn ngả về màu đèn. Rồi nhân tấm đó lên bản đồ trong một lần vẽ, nên bao nhiêu nhà lên đèn cũng không nặng thêm mấy.
/// Chữ và các bảng nằm ở lớp trên nên vẫn sáng.
/// </summary>
public partial class NightView : Node2D
{
    /// <summary>Tấm màu rộng hơn màn hình chừng này mỗi bên, vì góc của nó làm tròn về đúng điểm ảnh của hình.</summary>
    private const int Margin = 2;

    /// <summary>Quầng sáng: hình có sẵn bán kính chừng này, bẹt theo góc nhìn chếch, chia mấy nấc phẳng màu chứ không chuyển mịn.</summary>
    private const int GlowRadius = 64;
    private const float Flatten = 0.75f;
    private static readonly (float Radius, float Alpha)[] GlowSteps = [(0.45f, 0.95f), (0.62f, 0.72f), (0.8f, 0.45f), (1, 0.2f)];

    private readonly SubViewport _sheet = new() { Disable3D = true, RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled };
    private readonly Node2D _painter = new();
    private readonly ImageTexture _glow = GlowTexture();
    private GameData _data = null!;
    private AnhSang _light = null!;
    private ISimulation _sim = null!;
    private StandingView _standing = null!;
    private WeatherView _weather = null!;
    private Color _sky = Colors.White, _lamp;
    private Vector2I _corner;

    public void Setup(GameData data, AnhSang light, ISimulation sim, StandingView standing, WeatherView weather)
    {
        (_data, _light, _sim, _standing, _weather, _lamp) = (data, light, sim, standing, weather, new Color(light.Den));
        Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Mul };
        ProcessPriority = 1;   // sau khi mọi người đã đứng vào chỗ và camera đã dời
        _painter.Draw += Paint;
        _sheet.AddChild(_painter);
        AddChild(_sheet);
    }

    /// <summary>Ban ngày thì không vẽ gì.</summary>
    public override void _Process(double delta)
    {
        (string from, string to, double done) = _light.At(_data.CanBang.GioDay.Minutes + (double)_sim.State.BuocTrongNgay / _data.CanBang.BuocMoiPhutGame);
        _sky = new Color(from).Lerp(new Color(to), (float)done);
        _weather.Modulate = new Color(_sky, _sky.Luminance);   // mưa, lá, sương cũng tối theo trời, và mỏng đi cho khỏi che đèn
        Visible = _sky != Colors.White;
        _sheet.RenderTargetUpdateMode = Visible ? SubViewport.UpdateMode.Always : SubViewport.UpdateMode.Disabled;
        if (!Visible) return;

        GetViewport().GetCamera2D().ForceUpdateScroll();
        Transform2D toMap = GetViewport().GetCanvasTransform().AffineInverse();
        _corner = (Vector2I)(toMap * Vector2.Zero).Floor() - new Vector2I(Margin, Margin);
        Vector2I size = (Vector2I)(GetViewportRect().Size * toMap.Scale).Ceil() + 2 * new Vector2I(Margin, Margin);
        if (_sheet.Size != size) _sheet.Size = size;
        _painter.Position = -_corner;
        _painter.QueueRedraw();
        QueueRedraw();
    }

    public override void _Draw() => DrawTextureRect(_sheet.GetTexture(), new Rect2(_corner, _sheet.Size), tile: false);

    private void Paint()
    {
        Rect2 seen = new(_corner, _sheet.Size);
        _painter.DrawRect(seen, _sky);
        float reach = (float)Math.Max(_light.Quang.TuHop, _light.Quang.Nha) * WorldView.TilePx;
        foreach ((Vector2 center, double tiles, float strength) in _standing.LightsIn(seen.Grow(reach), _light.Quang))
        {
            Vector2 half = (new Vector2(1, Flatten) * (float)tiles * WorldView.TilePx).Round();
            _painter.DrawTextureRect(_glow, new Rect2(center.Round() - half, half * 2), tile: false, new Color(_lamp, strength));
        }
    }

    private static ImageTexture GlowTexture()
    {
        using Image image = Image.CreateEmpty(2 * GlowRadius, 2 * GlowRadius, false, Image.Format.Rgba8);
        for (int y = 0; y < 2 * GlowRadius; y++)
            for (int x = 0; x < 2 * GlowRadius; x++)
            {
                float away = new Vector2(x + 0.5f - GlowRadius, y + 0.5f - GlowRadius).Length() / GlowRadius;
                int step = Array.FindIndex(GlowSteps, s => away <= s.Radius);
                image.SetPixel(x, y, new Color(1, 1, 1, step < 0 ? 0 : GlowSteps[step].Alpha));
            }
        return ImageTexture.CreateFromImage(image);
    }
}
