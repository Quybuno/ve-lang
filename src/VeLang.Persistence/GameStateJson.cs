using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using VeLang.Core;

namespace VeLang.Persistence;

/// <summary>
/// Đổi <see cref="GameState"/> thành JSON của bản lưu ở mục 7 của MILESTONE_1_PLAN.md và ngược lại.
/// Chỉ đổi chữ, không mở tệp. Khóa thiếu, khóa lạ, khóa lặp đều là lỗi, để bản lưu hỏng không âm thầm mất dữ liệu.
/// </summary>
public static class GameStateJson
{
    private const string VersionKey = "phien_ban";
    private const int Version = 1;

    private static readonly JsonSerializerOptions Options = new(JsonSerializerOptions.Strict)
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower, allowIntegerValues: false) },
        TypeInfoResolver = new DefaultJsonTypeInfoResolver { Modifiers = { SkipNullOptionals } },
    };

    public static string ToJson(GameState state)
    {
        JsonObject save = JsonSerializer.SerializeToNode(state, Options)!.AsObject();
        save.Insert(0, VersionKey, Version);
        return save.ToJsonString();
    }

    /// <exception cref="JsonException">Bản lưu hỏng, hoặc thuộc phiên bản mà bản game này không đọc được.</exception>
    public static GameState FromJson(string json)
    {
        JsonNode? node = JsonNode.Parse(json, documentOptions: new JsonDocumentOptions { AllowDuplicateProperties = false });
        if (node is not JsonObject save) throw new JsonException("Bản lưu phải là một đối tượng JSON.");
        if (save[VersionKey] is not JsonValue value || !value.TryGetValue(out int version) || version != Version)
            throw new JsonException($"Bản lưu phải có {VersionKey} là {Version}.");
        save.Remove(VersionKey);
        return save.Deserialize<GameState>(Options)!;
    }

    /// <summary>Khóa không bắt buộc, như <c>ton</c> của công trình không phải kho, thì không ghi ra khi là null.</summary>
    private static void SkipNullOptionals(JsonTypeInfo type)
    {
        foreach (JsonPropertyInfo property in type.Properties)
            if (property.AssociatedParameter is { HasDefaultValue: true })
                property.ShouldSerialize = (_, value) => value != null;
    }
}
