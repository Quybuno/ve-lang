using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Vùng đang đứng thu nhỏ: nền, cây, nhà và chấm chỉ người. Mọi thứ đọc từ bản đồ đang chơi nên đổi bản đồ thì hình tự đổi theo.
/// Dùng chung cho <see cref="MiniMap"/> và <see cref="CompanionBoard"/>.
/// </summary>
public sealed class MapPicture(GameData data, DisplayData display, ISimulation sim)
{
    private static readonly Color Dark = new("#2B1E15"), Light = new("#FFF8E8");

    private ImageTexture? _ground;
    private (string Map, string Season) _groundOf;

    /// <summary>Vừa có cây bị chặt hoặc mọc lại, nên lần vẽ sau phải tô lại nền.</summary>
    public void Forget() => _ground = null;

    /// <summary>Khung lớn nhất nằm giữa <paramref name="frame"/> mà mỗi ô vẫn là số nguyên điểm ảnh.</summary>
    /// <returns>Khung đó và số điểm ảnh của một ô.</returns>
    public (Rect2 Place, int Scale) Fit(Rect2 frame)
    {
        Vector2 tiles = new(sim.Map.Cols, sim.Map.Rows);
        int scale = Mathf.Max(1, (int)Mathf.Min(frame.Size.X / tiles.X, frame.Size.Y / tiles.Y));
        return (new Rect2(frame.Position + ((frame.Size - tiles * scale) / 2).Floor(), tiles * scale), scale);
    }

    public void Draw(CanvasItem canvas, Rect2 place, int scale)
    {
        if (_ground == null || _groundOf != (sim.Region.BanDo, sim.Season)) (_ground, _groundOf) = (PaintGround(), (sim.Region.BanDo, sim.Season));
        canvas.TextureFilter = CanvasItem.TextureFilterEnum.Nearest;
        canvas.DrawTextureRect(_ground, place, tile: false);
        foreach (TrangThaiCongTrinh c in sim.Region.CongTrinh)
        {
            CongTrinh def = data.CongTrinh[c.Loai];
            if (display.BuildingColor(c.Loai, def.Hinh[c.DemDaQua]) is not { } color) continue;
            Rect2 building = new(place.Position + new Vector2(c.O.X, c.O.Y) * scale, new Vector2(def.KichThuoc.Cols, def.KichThuoc.Rows) * scale);
            canvas.DrawRect(building, new Color(color));
            canvas.DrawRect(building, Dark, filled: false, width: 1);
        }
    }

    public static void DrawPerson(CanvasItem canvas, Rect2 place, int scale, TrangThaiNguoiChoi body, Color color, int size)
    {
        Rect2 dot = new((PointOf(place, scale, body) - new Vector2(size, size) / 2).Round(), new Vector2(size, size));
        canvas.DrawRect(dot.Grow(2), Light);
        canvas.DrawRect(dot, color);
    }

    public static Vector2 PointOf(Rect2 place, int scale, TrangThaiNguoiChoi body) => place.Position + new Vector2((float)body.X, (float)body.Y) * scale;

    /// <summary>Mỗi ô một điểm ảnh, màu lấy từ bảng ô màu rồi đổi sang màu cỏ cây của mùa.</summary>
    private ImageTexture PaintGround()
    {
        VillageMap map = sim.Map;
        var season = SeasonColors.For(sim.Season);
        Image image = Image.CreateEmpty(map.Cols, map.Rows, false, Image.Format.Rgb8);
        for (int y = 0; y < map.Rows; y++)
            for (int x = 0; x < map.Cols; x++)
            {
                Tile t = new(x, y);
                Color color = new(display.MauTam[map.ResourceAt(t)?.Id ?? map.GroundAt(t).Id]);
                image.SetPixel(x, y, season.TryGetValue(color.ToRgba32(), out Color now) ? now : color);
            }
        return ImageTexture.CreateFromImage(image);
    }
}
