using Godot;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>Biểu tượng nhỏ trong các bảng: dùng chung hình với thứ nằm ngoài làng, để nhìn đống hàng là nhận ra dòng của nó trong kho. Chưa có hình thì là ô màu.</summary>
public sealed class Icons(DisplayData display, Pictures pictures)
{
    private const int TallestPx = 66;

    /// <param name="key">Khóa trong <c>mau_tam.json</c>, như <c>mon.go</c> hoặc <c>ga</c>.</param>
    /// <param name="squarePx">Cạnh của ô màu. Hình thật phóng số nguyên lần sao cho gần cỡ này nhất.</param>
    public Control Small(string key, int squarePx)
    {
        if (pictures.Find(key) is not { } picture) return Placed(new ColorRect { Color = new Color(display.MauTam[key]), CustomMinimumSize = new Vector2(squarePx, squarePx) });
        int zoom = Mathf.RoundToInt((float)squarePx / WorldView.TilePx);
        // Món hàng có hình cho từng mức nhiều ít thì lấy hình đầy nhất, dễ nhận ra nhất.
        if (Pictures.IsFlat(picture)) return Placed(Showing(OneTile(picture, Pictures.Columns(picture) - 1), zoom));
        return Placed(Showing(picture, zoom));
    }

    /// <summary>Công trình lúc đã xong, null khi chưa có hình. Hình cao quá thì thu còn một nửa, để tên và giá bên dưới vẫn nằm trong ô.</summary>
    public Control? Building(CongTrinh def) => FinishedPicture(def) is { } picture ? Placed(Showing(picture, picture.GetHeight() > TallestPx ? 0.5f : 1)) : null;

    /// <summary>Hình lúc đã xong; hình ghép của mương, đường thì chỉ lấy ô đứng một mình.</summary>
    public Texture2D? FinishedPicture(CongTrinh def)
    {
        Texture2D? picture = pictures.Find($"{def.Id}.{def.Hinh[^1]}");
        return picture != null && Pictures.IsJoined(picture) ? OneTile(picture, 0) : picture;
    }

    private static AtlasTexture OneTile(Texture2D picture, int column) =>
        new() { Atlas = picture, Region = new Rect2(column * WorldView.TilePx, 0, WorldView.TilePx, WorldView.TilePx) };

    private static TextureRect Showing(Texture2D picture, float zoom) =>
        new() { Texture = picture, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, CustomMinimumSize = picture.GetSize() * zoom };

    private static Control Placed(Control icon)
    {
        icon.SizeFlagsHorizontal = icon.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        icon.MouseFilter = Control.MouseFilterEnum.Ignore;
        return icon;
    }
}
