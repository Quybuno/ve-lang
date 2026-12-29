using System.Collections.Generic;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Biển tên vùng: sang vùng khác thì thả xuống từ mép trên màn hình, đung đưa rồi đứng yên, lát sau kéo lên. Mỗi vùng một hình
/// <c>bien_ten.&lt;vung_id&gt;.png</c>; chưa có hình thì vẽ khung tối như các bảng khác.
/// Để ít che bản đồ: chỉ lần đầu tới một vùng mới thả biển lớn, các lần sau biển nhỏ hơn, sát mép trên và đi nhanh hơn;
/// người chơi đang đi thì biển mờ bớt.
/// </summary>
public partial class RegionSign : Node2D
{
    private const int SmallestFont = 24;
    private const float DropSeconds = 0.45f, LiftSeconds = 0.3f;

    /// <summary>Độ rõ khi người chơi đang đi, và đổi từ rõ sang mờ nhanh chừng này mỗi giây.</summary>
    private const float WalkingAlpha = 0.65f, FadePerSecond = 3;

    /// <param name="Lift">Kéo biển lên sát mép chừng này điểm ảnh của hình, giấu bớt dây treo.</param>
    private sealed record Look(int Scale, int FontSize, int Outline, float Stay, int Lift);

    private static readonly Look Big = new(3, 52, 12, 1.4f, 0), Small = new(2, 34, 10, 0.9f, 8);

    /// <summary>Biển rơi quá đà chừng này phần chiều cao rồi mới nảy về.</summary>
    private const float Overshoot = 1.1f;

    /// <summary>Đung đưa: góc lúc đầu, số vòng mỗi giây, tắt dần nhanh hay chậm.</summary>
    private const float SwingDegrees = 2.6f, SwingsPerSecond = 0.9f, SwingFade = 1.7f;

    /// <summary>Nửa bề ngang và bề cao của người chơi trên màn hình, kèm một khoảng hở.</summary>
    private const float PlayerHalfWidth = 48, PlayerHeight = 96;

    private static readonly Vector2 Size = new(208, 72);

    /// <summary>Phần mặt biển để viết tên, tính trong hình. Đề bài vẽ ở <c>art_src/de_bai/bien_ten.md</c>.</summary>
    private static readonly Rect2 Face = new(28, 28, 152, 26);
    private static readonly Color Words = new("#FFF3D2"), Dark = new("#2A1A12"), Board = new("#2B1E15"), Edge = new("#7A5534");

    private DisplayData _display = null!;
    private Pictures _pictures = null!;
    private Font _font = null!;
    private PlayerView _player = null!;
    private Texture2D? _picture;
    private string _name = "";
    private Look _look = Big;
    private float _age = float.MaxValue;
    private float? _center;

    /// <summary>Những vùng đã tới trong lần mở game này.</summary>
    private readonly HashSet<string> _seen = [];

    /// <summary>Biển đang ở trên màn hình, thứ khác ở mép trên nên nhường chỗ.</summary>
    public bool Showing => _age < DropSeconds + _look.Stay + LiftSeconds;

    public void Setup(DisplayData display, Pictures pictures, PlayerView player, string startRegion)
    {
        _seen.Add(startRegion);
        (_display, _pictures, _player, _font) = (display, pictures, player, ThemeDB.GetProjectTheme().DefaultFont ?? ThemeDB.FallbackFont);
        Hide();
    }

    public void OnEntered(RegionEntered entered)
    {
        _look = _seen.Add(entered.RegionId) ? Big : Small;
        (_name, _picture, _age, _center) = (_display.Chu[$"vung.{entered.RegionId}"], _pictures.Find($"bien_ten.{entered.RegionId}"), 0, null);
        QueueRedraw();   // vẽ một lần, sau đó chỉ dời và xoay cả tấm
    }

    public override void _Process(double delta)
    {
        if (!Showing) return;
        _age += (float)delta;
        if (Showing) Hang();
        float alpha = _player.Walking ? WalkingAlpha : 1;
        Modulate = new Color(1, 1, 1, Mathf.MoveToward(Modulate.A, alpha, FadePerSecond * (float)delta));
        Visible = Showing;
    }

    private void Hang()
    {
        _center ??= CenterClearOfPlayer();
        float height = Size.Y * _look.Scale, landed = _age - DropSeconds, lifting = landed - _look.Stay;
        float down = landed < 0 ? Drop(_age / DropSeconds) : lifting < 0 ? 1 : 1 - Mathf.Pow(lifting / LiftSeconds, 2);
        Position = new Vector2(_center.Value, (down - 1) * height - _look.Lift * _look.Scale).Round();
        RotationDegrees = SwingDegrees * Mathf.Exp(-SwingFade * _age) * Mathf.Cos(Mathf.Tau * SwingsPerSecond * _age);
    }

    /// <summary>
    /// Giữa màn hình. Vào vùng từ phía bắc thì người chơi đứng ngay sát mép trên, nên biển né sang một bên để không che.
    /// Hỏi lúc đã sang khung hình mới, vì camera lúc đó mới tới nơi.
    /// </summary>
    private float CenterClearOfPlayer()
    {
        float middle = GetViewportRect().Size.X / 2, reach = Size.X * _look.Scale / 2 + PlayerHalfWidth;
        Vector2 player = _player.GetGlobalTransformWithCanvas().Origin;
        if (player.Y - PlayerHeight > (Size.Y - _look.Lift) * _look.Scale || Mathf.Abs(player.X - middle) > reach) return middle;
        return player.X + (player.X < middle + PlayerHalfWidth ? reach : -reach);
    }

    /// <summary>Từ 0 tới 1, vượt quá 1 một chút rồi về.</summary>
    private static float Drop(float part) => 1 + (Overshoot + 1) * Mathf.Pow(part - 1, 3) + Overshoot * Mathf.Pow(part - 1, 2);

    public override void _Draw()
    {
        Vector2 corner = new(-Size.X * _look.Scale / 2, 0);
        Rect2 face = new(corner + Face.Position * _look.Scale, Face.Size * _look.Scale);
        if (_picture != null) DrawTextureRect(_picture, new Rect2(corner, Size * _look.Scale), tile: false);
        else
        {
            DrawRect(face, Board);
            DrawRect(face, Edge, filled: false, width: _look.Scale);
        }

        int size = _look.FontSize;
        while (size > SmallestFont && _font.GetStringSize(_name, fontSize: size).X + _look.Outline > face.Size.X) size -= 2;
        Vector2 baseline = new Vector2(face.GetCenter().X - _font.GetStringSize(_name, fontSize: size).X / 2, face.GetCenter().Y - _font.GetHeight(size) / 2 + _font.GetAscent(size)).Round();
        DrawStringOutline(_font, baseline, _name, fontSize: size, size: _look.Outline, modulate: Dark);
        DrawString(_font, baseline, _name, fontSize: size, modulate: Words);
    }
}
