using System;
using System.Collections.Generic;
using Godot;
using VeLang.Core;

namespace VeLang.Game;

/// <summary>
/// Hình thật trong <c>res://art</c>. Tên tệp trùng khóa của <c>mau_tam.json</c>, như <c>cay_go.png</c>; công trình thì theo từng hình,
/// như <c>nha_tranh.khung.png</c>. Chưa có hình thì nơi gọi vẽ ô màu, nên hình thêm dần được từng cái mà không phải sửa mã.
/// </summary>
public sealed class Pictures
{
    /// <summary>Bộ ghép nền có 4 × 4 ô hình.</summary>
    public const int SheetSide = 4;

    private readonly Dictionary<string, Texture2D?> _found = [];
    private VillageMap? _map;
    private IReadOnlyList<Landmark> _landmarks = [];

    public Texture2D? Find(string key)
    {
        if (_found.TryGetValue(key, out Texture2D? picture)) return picture;
        string path = $"res://art/{key}.png";
        return _found[key] = ResourceLoader.Exists(path) ? GD.Load<Texture2D>(path) : null;
    }

    /// <summary>Nền chặn đường có hình đứng, như cây đa, trên bản đồ đang hiện.</summary>
    public IReadOnlyList<Landmark> LandmarksOn(VillageMap map)
    {
        if (_map != map) (_map, _landmarks) = (map, Landmark.Find(map, id => Find(id) is { } picture && !IsFlat(picture) && !IsSheet(picture)));
        return _landmarks;
    }

    /// <summary>Hình nằm sát đất: một hàng gồm các ô 16 × 16. Cao hơn thế là thứ đứng.</summary>
    public static bool IsFlat(Texture2D picture) => picture.GetHeight() == WorldView.TilePx;

    /// <summary>Bộ ghép một loại nền với cỏ.</summary>
    public static bool IsSheet(Texture2D picture) => picture.GetWidth() == SheetSide * WorldView.TilePx && picture.GetHeight() == picture.GetWidth();

    /// <summary>Số hình trong một tệp xếp nhiều hình rộng một ô cạnh nhau.</summary>
    public static int Columns(Texture2D picture) => Math.Max(1, picture.GetWidth() / WorldView.TilePx);

    /// <summary>Món hàng: một hình, hoặc mỗi mức nhiều ít một hình.</summary>
    /// <param name="level">Mức cao thấp của đống, đếm từ 1.</param>
    public static void DrawItem(CanvasItem on, Texture2D picture, Vector2 foot, int level = 1) =>
        DrawColumn(on, picture, Math.Min(level, Columns(picture)) - 1, foot);

    /// <summary>Vẽ một hình trong tệp xếp nhiều hình rộng một ô, gốc là điểm giữa cạnh dưới.</summary>
    public static void DrawColumn(CanvasItem on, Texture2D picture, int column, Vector2 foot)
    {
        Vector2 size = new(WorldView.TilePx, picture.GetHeight());
        on.DrawTextureRectRegion(picture, new Rect2(foot - new Vector2(size.X / 2, size.Y), size), new Rect2(column * size.X, 0, size));
    }

    /// <summary>Vẽ hình có gốc là điểm giữa cạnh dưới, mục 1 của ART_UI_SPEC.md.</summary>
    /// <param name="foot">Chỗ đặt gốc hình.</param>
    public static void DrawStanding(CanvasItem on, Texture2D picture, Vector2 foot, Color tint) =>
        on.DrawTexture(picture, foot - new Vector2(picture.GetWidth() / 2f, picture.GetHeight()), tint);
}
