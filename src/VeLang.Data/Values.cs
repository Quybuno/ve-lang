using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace VeLang.Data;

/// <summary>Một ô trên bản đồ. JSON ghi <c>[x, y]</c>, gốc trên trái, y xuống dưới.</summary>
[JsonConverter(typeof(TileConverter))]
public readonly record struct Tile(int X, int Y);

/// <summary>Kích thước tính bằng ô. JSON ghi <c>[cột, hàng]</c>.</summary>
[JsonConverter(typeof(TileSizeConverter))]
public readonly record struct TileSize(int Cols, int Rows)
{
    /// <summary>Mọi ô của một hình chữ nhật cỡ này, từng hàng một, khi ô trên trái là <paramref name="origin"/>.</summary>
    public IEnumerable<Tile> TilesFrom(Tile origin)
    {
        for (int y = 0; y < Rows; y++)
            for (int x = 0; x < Cols; x++)
                yield return new Tile(origin.X + x, origin.Y + y);
    }
}

/// <summary>Hộp va chạm tính bằng ô. JSON ghi <c>[rộng, cao]</c>.</summary>
[JsonConverter(typeof(BoxConverter))]
public readonly record struct Box(double Width, double Height);

/// <summary>Giờ trong ngày, từ 00:00 tới 24:00. JSON ghi <c>"HH:MM"</c>.</summary>
[JsonConverter(typeof(ClockTimeConverter))]
public readonly record struct ClockTime(int Minutes) : IComparable<ClockTime>
{
    /// <summary>Đồng hồ dừng ở đây, nên khoảng giờ nào kéo tới 24:00 thì tính cả 24:00.</summary>
    public static readonly ClockTime Midnight = new(24 * 60);

    /// <summary>Nằm trong khoảng này không. Đầu nào không ghi thì đầu đó không giới hạn.</summary>
    public bool IsWithin(ClockTime? from, ClockTime? to) => !(this < from) && (to is not { } end || this < end || end == Midnight);

    public int CompareTo(ClockTime other) => Minutes.CompareTo(other.Minutes);
    public static bool operator <(ClockTime a, ClockTime b) => a.Minutes < b.Minutes;
    public static bool operator >(ClockTime a, ClockTime b) => a.Minutes > b.Minutes;
    public static bool operator <=(ClockTime a, ClockTime b) => a.Minutes <= b.Minutes;
    public static bool operator >=(ClockTime a, ClockTime b) => a.Minutes >= b.Minutes;
    public override string ToString() => $"{Minutes / 60:00}:{Minutes % 60:00}";
}

/// <summary>Một khoảng giờ trong ngày, tính cả giờ đầu, không tính giờ cuối. JSON ghi <c>["HH:MM", "HH:MM"]</c>.</summary>
[JsonConverter(typeof(ClockRangeConverter))]
public readonly record struct ClockRange(ClockTime From, ClockTime To)
{
    public bool Contains(ClockTime time) => From <= time && time < To;
}

internal sealed class TileConverter : JsonConverter<Tile>
{
    public override Tile Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
    {
        (double x, double y) = Pair.Read(ref reader, wholeNumbers: true);
        return new Tile((int)x, (int)y);
    }

    public override void Write(Utf8JsonWriter writer, Tile value, JsonSerializerOptions options) =>
        Pair.Write(writer, value.X, value.Y);
}

internal sealed class TileSizeConverter : JsonConverter<TileSize>
{
    public override TileSize Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
    {
        (double cols, double rows) = Pair.Read(ref reader, wholeNumbers: true);
        return new TileSize((int)cols, (int)rows);
    }

    public override void Write(Utf8JsonWriter writer, TileSize value, JsonSerializerOptions options) =>
        Pair.Write(writer, value.Cols, value.Rows);
}

internal sealed class BoxConverter : JsonConverter<Box>
{
    public override Box Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
    {
        (double width, double height) = Pair.Read(ref reader, wholeNumbers: false);
        return new Box(width, height);
    }

    public override void Write(Utf8JsonWriter writer, Box value, JsonSerializerOptions options) =>
        Pair.Write(writer, value.Width, value.Height);
}

internal static class Pair
{
    public static (double, double) Read(ref Utf8JsonReader reader, bool wholeNumbers)
    {
        if (reader.TokenType != JsonTokenType.StartArray) throw new JsonException("Phải là mảng hai số.");
        double a = Number(ref reader, wholeNumbers);
        double b = Number(ref reader, wholeNumbers);
        if (!reader.Read() || reader.TokenType != JsonTokenType.EndArray) throw new JsonException("Phải có đúng hai số.");
        return (a, b);
    }

    public static void Write(Utf8JsonWriter writer, double a, double b)
    {
        writer.WriteStartArray();
        writer.WriteNumberValue(a);
        writer.WriteNumberValue(b);
        writer.WriteEndArray();
    }

    private static double Number(ref Utf8JsonReader reader, bool whole)
    {
        if (!reader.Read() || reader.TokenType != JsonTokenType.Number) throw new JsonException("Phải có đúng hai số.");
        if (!whole) return reader.GetDouble();
        return reader.TryGetInt32(out int value) ? value : throw new JsonException("Phải là số nguyên.");
    }
}

internal sealed class ClockRangeConverter : JsonConverter<ClockRange>
{
    public override ClockRange Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
    {
        ClockTime[] ends = JsonSerializer.Deserialize<ClockTime[]>(ref reader, options) ?? [];
        return ends.Length == 2 ? new ClockRange(ends[0], ends[1]) : throw new JsonException("Phải có đúng hai giờ, từ và đến.");
    }

    public override void Write(Utf8JsonWriter writer, ClockRange value, JsonSerializerOptions options) =>
        JsonSerializer.Serialize<ClockTime[]>(writer, [value.From, value.To], options);
}

internal sealed class ClockTimeConverter : JsonConverter<ClockTime>
{
    public override ClockTime Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String && reader.GetString() is { Length: 5 } s && s[2] == ':'
            && int.TryParse(s.AsSpan(0, 2), NumberStyles.None, CultureInfo.InvariantCulture, out int hour)
            && int.TryParse(s.AsSpan(3, 2), NumberStyles.None, CultureInfo.InvariantCulture, out int minute)
            && minute < 60 && hour * 60 + minute <= 24 * 60)
        {
            return new ClockTime(hour * 60 + minute);
        }
        throw new JsonException("Giờ phải có dạng \"HH:MM\", từ 00:00 tới 24:00.");
    }

    public override void Write(Utf8JsonWriter writer, ClockTime value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.ToString());
}
