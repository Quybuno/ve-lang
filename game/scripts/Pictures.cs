using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Hình thật trong <c>res://art</c>. Tên tệp trùng khóa của <c>mau_tam.json</c>, như <c>cay_go.png</c>; công trình thì theo từng hình,
/// như <c>nha_tranh.khung.png</c>. Chưa có hình thì nơi gọi vẽ ô màu, nên hình thêm dần được từng cái mà không phải sửa mã.
/// </summary>
public sealed class Pictures
{
    private const string Folder = "res://art";

    /// <summary>Bộ ghép nền có 4 × 4 ô hình.</summary>
    public const int SheetSide = 4;

    /// <summary>Đám cây cùng dáng rộng chừng này ô.</summary>
    private const int GroveTiles = 4;

    private readonly Dictionary<string, Texture2D?> _found = [], _ofSeason = [];
    private readonly Dictionary<string, string[]> _variants = [];
    private string _season = "";
    private readonly Dictionary<Texture2D, bool> _filled = [];
    private IReadOnlyDictionary<uint, Color> _seasonColors = new Dictionary<uint, Color>();
    private VillageMap? _map;
    private IReadOnlyList<Landmark> _landmarks = [];

    /// <summary>Từ giờ cỏ cây mang màu mùa này. Món hàng thì giữ nguyên màu.</summary>
    public void SetSeason(string season)
    {
        _season = season;
        _seasonColors = SeasonColors.For(season);
        _ofSeason.Clear();
        // Nạp và đổi màu mọi hình ngay lúc mở game hay sang mùa. Để tới lúc hình hiện ra lần đầu mới nạp thì đang đi game khựng một cái.
        foreach (string file in ResourceLoader.ListDirectory(Folder))
            if (file.EndsWith(".png")) Find(file[..^".png".Length]);
    }

    public Texture2D? Find(string key)
    {
        if (key.StartsWith("mon.")) return Original(key);
        if (!_ofSeason.TryGetValue(key, out Texture2D? picture)) _ofSeason[key] = picture = (Original($"{key}.{_season}") ?? Original(key)) is { } original ? Recolored(original, _seasonColors) : null;
        return picture;
    }

    /// <summary>
    /// Dáng của một thứ mọc trên ô này. Thứ có nhiều dáng thì các hình sau đánh số, như <c>cay_go.2.png</c>; hình riêng của một mùa thì
    /// thêm tên mùa ở cuối, như <c>cay_go.2.xuan.png</c>. Cây gần nhau hay cùng một dáng, nên trong rừng có từng đám cau, đám cọ.
    /// </summary>
    public string VariantAt(string key, Tile t)
    {
        if (!_variants.TryGetValue(key, out string[]? all))
        {
            List<string> found = [key];
            while (Original($"{key}.{found.Count + 1}") != null) found.Add($"{key}.{found.Count + 1}");
            _variants[key] = all = [.. found];
        }
        return all.Length == 1 ? key : all[(Scatter.Of(t) % 3 != 0 ? Scatter.Of(new Tile(t.X / GroveTiles, t.Y / GroveTiles), 1) : Scatter.Of(t, 2)) % all.Length];
    }

    private Texture2D? Original(string key)
    {
        if (_found.TryGetValue(key, out Texture2D? picture)) return picture;
        string path = $"{Folder}/{key}.png";
        return _found[key] = ResourceLoader.Exists(path) ? GD.Load<Texture2D>(path) : null;
    }

    /// <summary>Thêm một hình bằng cách đổi vài màu của hình có sẵn. Chưa có hình gốc thì thôi, nơi gọi vẽ ô màu.</summary>
    public void AddRecolored(string key, string original, IReadOnlyDictionary<uint, Color> colors)
    {
        if (Original(original) is not { } picture) return;
        _found[key] = Recolored(picture, colors);
        _ofSeason.Remove(key);
    }

    /// <summary>Hình không có màu nào cần đổi thì trả lại chính nó.</summary>
    private static Texture2D Recolored(Texture2D picture, IReadOnlyDictionary<uint, Color> colors)
    {
        if (colors.Count == 0) return picture;
        using Image pixels = picture.GetImage();
        pixels.Convert(Image.Format.Rgba8);
        // Đọc ghi cả mảng một lần. Hỏi Godot từng điểm ảnh thì một tờ dáng đi mất cả chục mili giây, đủ làm game khựng khi có người mới bước vào màn hình.
        byte[] bytes = pixels.GetData();
        bool changed = false;
        for (int i = 0; i < bytes.Length; i += 4)
        {
            if (!colors.TryGetValue(BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(i)), out Color color)) continue;
            BinaryPrimitives.WriteUInt32BigEndian(bytes.AsSpan(i), color.ToRgba32());
            changed = true;
        }
        if (changed) pixels.SetData(pixels.GetWidth(), pixels.GetHeight(), pixels.HasMipmaps(), Image.Format.Rgba8, bytes);
        return changed ? ImageTexture.CreateFromImage(pixels) : picture;
    }

    /// <summary>Như <see cref="AddRecolored"/>, cho cả hình đi ngang của người đó.</summary>
    public void AddRecoloredPerson(string key, string original, IReadOnlyDictionary<uint, Color> colors)
    {
        AddRecolored(key, original, colors);
        AddRecolored(key + StandingView.Walking, original + StandingView.Walking, colors);
    }

    /// <summary>Tệp hình của một người: đang đi thì có tệp riêng, đứng hay làm việc thì dùng tệp chung.</summary>
    public Texture2D? WalkOf(string person, bool walking) =>
        (walking ? Find(person + StandingView.Walking) : null) ?? Find(person);

    /// <summary>Nền chặn đường có hình đứng, như cây đa, trên bản đồ đang hiện.</summary>
    public IReadOnlyList<Landmark> LandmarksOn(VillageMap map)
    {
        if (_map != map) (_map, _landmarks) = (map, Landmark.Find(map, id => Find(id) is { } picture && !IsFlat(picture) && !IsSheet(picture)));
        return _landmarks;
    }

    /// <summary>
    /// Vùng này trong hình có tô một màu hay không, để biết hình có chừa chỗ cho game vẽ thêm vào. Lệch dưới một phần mười thì vẫn tính là có.
    /// Mỗi hình chỉ hỏi một vùng, nên chỉ đọc điểm ảnh một lần.
    /// </summary>
    public bool IsFilled(Texture2D picture, Rect2 area, Color color)
    {
        if (_filled.TryGetValue(picture, out bool filled)) return filled;
        using Image pixels = picture.GetImage();
        Rect2I inside = ((Rect2I)area).Intersection(new Rect2I(Vector2I.Zero, pixels.GetSize()));
        int same = 0;
        for (int y = inside.Position.Y; y < inside.End.Y; y++)
            for (int x = inside.Position.X; x < inside.End.X; x++)
                if (pixels.GetPixel(x, y).ToRgba32() == color.ToRgba32()) same++;
        return _filled[picture] = same >= 0.9f * area.Area;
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

    /// <summary>
    /// Hình ghép của một ô nối với các ô kề, như mương, đường gạch: 16 hình cạnh nhau, số thứ tự là tổng các cạnh có nối,
    /// trên 1, phải 2, dưới 4, trái 8.
    /// </summary>
    public static bool IsJoined(Texture2D picture) => IsFlat(picture) && Columns(picture) == 16;

    /// <summary>Vẽ hình có gốc là điểm giữa cạnh dưới, mục 1 của ART_UI_SPEC.md.</summary>
    /// <param name="foot">Chỗ đặt gốc hình.</param>
    public static void DrawStanding(CanvasItem on, Texture2D picture, Vector2 foot, Color tint) => on.DrawTexture(picture, CornerOf(picture, foot), tint);

    /// <summary>Góc trên trái của hình khi gốc hình đặt ở <paramref name="foot"/>.</summary>
    public static Vector2 CornerOf(Texture2D picture, Vector2 foot) => foot - new Vector2(picture.GetWidth() / 2f, picture.GetHeight());
}
