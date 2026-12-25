using System.Collections.Generic;
using Godot;

namespace VeLang.Game;

/// <summary>
/// Hình thật trong <c>res://art</c>. Tên tệp trùng khóa của <c>mau_tam.json</c>, như <c>cay_go.png</c>; công trình thì theo từng hình,
/// như <c>nha_tranh.khung.png</c>. Chưa có hình thì nơi gọi vẽ ô màu, nên hình thêm dần được từng cái mà không phải sửa mã.
/// </summary>
public sealed class Pictures
{
    private readonly Dictionary<string, Texture2D?> _found = [];

    public Texture2D? Find(string key)
    {
        if (_found.TryGetValue(key, out Texture2D? picture)) return picture;
        string path = $"res://art/{key}.png";
        return _found[key] = ResourceLoader.Exists(path) ? GD.Load<Texture2D>(path) : null;
    }

    /// <summary>Vẽ hình có gốc là điểm giữa cạnh dưới, mục 1 của ART_UI_SPEC.md.</summary>
    /// <param name="foot">Chỗ đặt gốc hình.</param>
    public static void DrawStanding(CanvasItem on, Texture2D picture, Vector2 foot, Color tint) =>
        on.DrawTexture(picture, foot - new Vector2(picture.GetWidth() / 2f, picture.GetHeight()), tint);
}
