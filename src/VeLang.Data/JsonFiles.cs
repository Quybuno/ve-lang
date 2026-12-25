using System.Text.Json;

namespace VeLang.Data;

/// <summary>Một định nghĩa kèm nơi đọc ra nó, để báo lỗi đúng tệp và khóa.</summary>
internal readonly record struct Source<T>(string File, string Prefix, T Def)
{
    public string Key(string key) => Prefix == "" ? key : $"{Prefix}.{key}";
}

/// <summary>Đổi chữ JSON thành record. Khóa lạ, khóa thiếu, khóa lặp và null đều là lỗi.</summary>
internal sealed class JsonFiles(IReadOnlyDictionary<string, string> files, List<DataError> errors)
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerOptions.Strict)
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
    };

    public T? Read<T>(string file) where T : class
    {
        if (!files.TryGetValue(file, out string? text))
        {
            errors.Add(new DataError(file, "", "Thiếu tệp."));
            return null;
        }
        try
        {
            T? value = JsonSerializer.Deserialize<T>(text, Options);
            using JsonDocument doc = JsonDocument.Parse(text);
            if (FindNull(doc.RootElement, "$") is { } path)
            {
                errors.Add(new DataError(file, TrimPath(path), "Không được để null."));
                return null;
            }
            return value;
        }
        catch (JsonException e)
        {
            errors.Add(new DataError(file, TrimPath(e.Path), $"JSON sai: {e.Message}"));
            return null;
        }
    }

    public List<Source<T>> ReadList<T>(string file) =>
        [.. (Read<List<T>>(file) ?? []).Select((def, i) => new Source<T>(file, $"[{i}]", def))];

    /// <summary>Đọc mọi tệp trong thư mục, xếp theo tên để thứ tự không phụ thuộc máy.</summary>
    public List<Source<T>> ReadFolder<T>(string folder) where T : class
    {
        List<Source<T>> found = [];
        foreach (string file in files.Keys.Where(f => f.StartsWith(folder, StringComparison.Ordinal)).Order(StringComparer.Ordinal))
            if (Read<T>(file) is { } def) found.Add(new Source<T>(file, "", def));
        return found;
    }

    private static string TrimPath(string? path) => (path ?? "").TrimStart('$').TrimStart('.');

    private static string? FindNull(JsonElement element, string path) => element.ValueKind switch
    {
        JsonValueKind.Null => path,
        JsonValueKind.Object => element.EnumerateObject()
            .Select(p => FindNull(p.Value, $"{path}.{p.Name}")).FirstOrDefault(p => p != null),
        JsonValueKind.Array => element.EnumerateArray()
            .Select((e, i) => FindNull(e, $"{path}[{i}]")).FirstOrDefault(p => p != null),
        _ => null,
    };
}
