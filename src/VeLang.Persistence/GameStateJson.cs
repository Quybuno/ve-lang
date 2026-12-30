using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using VeLang.Core;

namespace VeLang.Persistence;

/// <summary>Bản lưu do một bản game mới hơn ghi ra, bản này không hiểu được và không được ghi đè lên.</summary>
public sealed class NewerSaveException(int version) : Exception($"Bản lưu có phien_ban {version}, mới hơn bản game này.");

/// <summary>
/// Đổi <see cref="GameState"/> thành JSON của bản lưu ở mục 7 của MILESTONE_1_PLAN.md và ngược lại.
/// Chỉ đổi chữ, không mở tệp. Khóa thiếu, khóa lạ, khóa lặp đều là lỗi, để bản lưu hỏng không âm thầm mất dữ liệu.
/// </summary>
public static class GameStateJson
{
    private const string VersionKey = "phien_ban";

    /// <summary>
    /// Các bậc nâng bản lưu cũ: phần tử đầu nâng từ phiên bản 1 lên 2, phần tử sau từ 2 lên 3. Đổi cấu trúc bản lưu
    /// thì thêm một bậc ở cuối, không sửa bậc cũ.
    /// </summary>
    private static readonly IReadOnlyList<Action<JsonObject>> Upgrades = [MoveIntoRegions, AddTools, AllowSeveralStops, AddKeepLevels, AddFriendship, AllowWelcome, AddLook, AllowVisits, AllowWorkshops, AllowNewRegions, AllowFestivals, AllowRequests, AllowSharedHarvest, AllowQuestBook, AllowHunger, JoinVillages, AllowOwnHouse, AllowHunting, AllowLivingVillage, AllowFishBook, AllowTown, AllowRodWear, AllowEconomy];

    private static readonly JsonSerializerOptions Options = new(JsonSerializerOptions.Strict)
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower, allowIntegerValues: false) },
        TypeInfoResolver = new DefaultJsonTypeInfoResolver { Modifiers = { SkipNullOptionals } },
    };

    public static string ToJson(GameState state)
    {
        JsonObject save = JsonSerializer.SerializeToNode(state, Options)!.AsObject();
        save.Insert(0, VersionKey, Upgrades.Count + 1);
        return save.ToJsonString();
    }

    internal static JsonNode GiftToNode(QuaTham gift) => JsonSerializer.SerializeToNode(gift, Options)!;

    internal static QuaTham GiftFromNode(JsonNode node) => node.Deserialize<QuaTham>(Options)!;

    /// <exception cref="JsonException">Bản lưu hỏng.</exception>
    /// <exception cref="NewerSaveException">Bản lưu thuộc bản game mới hơn.</exception>
    public static GameState FromJson(string json) => FromJson(json, Upgrades);

    internal static GameState FromJson(string json, IReadOnlyList<Action<JsonObject>> upgrades)
    {
        JsonNode? node = JsonNode.Parse(json, documentOptions: new JsonDocumentOptions { AllowDuplicateProperties = false });
        if (node is not JsonObject save) throw new JsonException("Bản lưu phải là một đối tượng JSON.");
        if (save[VersionKey] is not JsonValue value || !value.TryGetValue(out int version) || version < 1)
            throw new JsonException($"Bản lưu phải có {VersionKey} là số từ 1.");
        if (version > upgrades.Count + 1) throw new NewerSaveException(version);
        save.Remove(VersionKey);
        foreach (Action<JsonObject> upgrade in upgrades.Skip(version - 1)) upgrade(save);
        return save.Deserialize<GameState>(Options)!;
    }

    /// <summary>1 lên 2: bản lưu một vùng của Mốc 1 thành danh sách vùng, người chơi ghi rõ mình ở vùng nào.</summary>
    private static void MoveIntoRegions(JsonObject save)
    {
        JsonObject region = [];
        foreach (string key in (string[])["lang_id", "vung_id", "ban_do", "cong_trinh", "dong", "ruong", "da_lay", "vat_nuoi", "dan_lang"])
        {
            if (!save.Remove(key, out JsonNode? value)) throw new JsonException($"Bản lưu thiếu {key}.");
            region[key] = value;
        }
        if (save["nguoi_choi"] is not JsonObject player) throw new JsonException("Bản lưu thiếu nguoi_choi.");
        foreach (string key in (string[])["lang_id", "vung_id"]) player[key] = region[key]?.DeepClone();
        // Bản cũ không ghi ngày chặt, nên coi như vừa chặt hôm nay.
        if (region["da_lay"] is not JsonArray taken || save["ngay"] is not JsonNode day) throw new JsonException("Bản lưu thiếu da_lay hoặc ngay.");
        region["da_lay"] = new JsonArray([.. taken.Select(t => new JsonObject { ["o"] = t?.DeepClone(), ["ngay"] = day.DeepClone() })]);
        region["nen_hoang"] = new JsonArray();
        player["tui"] = new JsonArray();
        player["dang_chon"] = null;
        save["xu"] = 0;
        save["do_cu_da_trao"] = new JsonArray();
        save["vung"] = new JsonArray(region);
    }

    /// <summary>2 lên 3: công cụ được tặng, câu cá, và ngày mỗi người dọn về.</summary>
    private static void AddTools(JsonObject save)
    {
        if (save["nguoi_choi"] is not JsonObject player || save["vung"] is not JsonArray regions) throw new JsonException("Bản lưu thiếu nguoi_choi hoặc vung.");
        save["cong_cu"] = new JsonArray();
        foreach (JsonObject body in (JsonObject[])[player, .. (save["ban_choi"] as JsonArray ?? []).Select(b => b?["than"]).OfType<JsonObject>()])
        {
            body["cau_ca"] = null;
            body["so_lan_cau"] = 0;
        }
        // Bản cũ không ghi ngày về, nên coi như đã ở đây từ đầu: ai có quà thì tặng được ngay.
        foreach (JsonObject person in regions.SelectMany(v => v?["dan_lang"] as JsonArray ?? []).OfType<JsonObject>()) person["ngay_ve"] = 1;
    }

    /// <summary>3 lên 4: một chuyến gánh ghé được nhiều đống. Khóa mới đều bỏ trống được nên việc đang dở giữ nguyên, chỉ để bản game cũ biết mà từ chối.</summary>
    private static void AllowSeveralStops(JsonObject save) { }

    /// <summary>4 lên 5: mức để dành của từng món, bản cũ chưa chỉnh gì.</summary>
    private static void AddKeepLevels(JsonObject save) => save["giu_lai"] = new JsonArray();

    /// <summary>5 lên 6: điểm thân thiết. Tên con vật và đã vuốt ve đều bỏ trống được, bản cũ thì chưa con nào có.</summary>
    private static void AddFriendship(JsonObject save) => save["than_thiet"] = new JsonArray();

    /// <summary>6 lên 7: người ra đón đứng nói chuyện với hộ mới. Khóa mới bỏ trống được, chỉ để bản game cũ biết mà từ chối.</summary>
    private static void AllowWelcome(JsonObject save) { }

    /// <summary>7 lên 8: tên và dáng vẻ người chơi. Bản cũ ai cũng như nhau, nên giữ đúng dáng ấy.</summary>
    private static void AddLook(JsonObject save) => save["nhan_vat"] = new JsonObject
    {
        ["ten"] = "Mai", ["guong_mat"] = "mem_mai", ["kieu_toc"] = "buoc_hai_ben", ["mau_toc"] = "den", ["mau_ao"] = "cham", ["doi_non"] = false,
    };

    /// <summary>8 lên 9: mã làng và các gói quà đã mở. Khóa mới bỏ trống được, chỉ để bản game cũ biết mà từ chối.</summary>
    private static void AllowVisits(JsonObject save) { }

    /// <summary>9 lên 10: mẻ hàng đang làm trong xưởng, và cây đã bón phân. Khóa mới bỏ trống được, chỉ để bản game cũ biết mà từ chối.</summary>
    private static void AllowWorkshops(JsonObject save) { }

    /// <summary>10 lên 11: làng có thêm vùng, vùng nào bản lưu chưa có thì lúc nạp tự thêm. Không khóa nào đổi, chỉ để bản game cũ biết mà từ chối.</summary>
    private static void AllowNewRegions(JsonObject save) { }

    /// <summary>11 lên 12: đồ đã góp cho ngày hội. Khóa mới bỏ trống được, chỉ để bản game cũ biết mà từ chối.</summary>
    private static void AllowFestivals(JsonObject save) { }

    /// <summary>12 lên 13: lời nhờ dán ở quán. Khóa mới bỏ trống được, chỉ để bản game cũ biết mà từ chối.</summary>
    private static void AllowRequests(JsonObject save) { }

    /// <summary>13 lên 14: việc chăm lúa, buổi gặt chung, chuyện nối kỳ. Khóa mới bỏ trống được, chỉ để bản game cũ biết mà từ chối.</summary>
    private static void AllowSharedHarvest(JsonObject save) { }

    /// <summary>14 lên 15: sổ việc. Bản lưu cũ chưa có sổ, lúc nạp làng tự mở sổ và coi như đã qua các việc đầu tiên.</summary>
    private static void AllowQuestBook(JsonObject save) { }

    /// <summary>15 lên 16: bụng, sức và bữa ngon. Khóa mới bỏ trống được, lúc nạp người chơi bắt đầu với bụng khá no.</summary>
    private static void AllowHunger(JsonObject save) { }

    /// <summary>16 lên 17: hai bản gộp làm một trên bản đồ rộng. Cấu trúc không đổi, chỉ để bản game cũ biết mà từ chối.</summary>
    private static void JoinVillages(JsonObject save) { }

    /// <summary>17 lên 18: thêm các gian nhà mình, bỏ trống được nên không phải đổi gì.</summary>
    private static void AllowOwnHouse(JsonObject save) { }

    /// <summary>18 lên 19: thêm thú rừng, bẫy và lúc giương cung, bỏ trống được nên không phải đổi gì.</summary>
    private static void AllowHunting(JsonObject save) { }

    /// <summary>19 lên 20: làng tự sống và tay nghề. Khóa mới bỏ trống được, lúc nạp làng tự dựng lều và đổ giỏ.</summary>
    private static void AllowLivingVillage(JsonObject save) { }

    /// <summary>20 lên 21: kéo cá, bóng cá đã mất và sổ cá. Khóa mới bỏ trống được, chỉ để bản game cũ biết mà từ chối.</summary>
    private static void AllowFishBook(JsonObject save) { }

    /// <summary>21 lên 22: phố chợ, công cụ đã rèn, món đã học. Khóa mới bỏ trống được.</summary>
    private static void AllowTown(JsonObject save) { }

    /// <summary>22 lên 23: độ mòn của cần câu. Khóa bỏ trống được.</summary>
    private static void AllowRodWear(JsonObject save) { }

    /// <summary>23 lên 24: hạn mua mỗi phiên, tuổi vật nuôi, ổ trứng, chuồng nới. Khóa mới bỏ trống được.</summary>
    private static void AllowEconomy(JsonObject save) { }

    /// <summary>Khóa không bắt buộc, như <c>ton</c> của công trình không phải kho, thì không ghi ra khi là null.</summary>
    private static void SkipNullOptionals(JsonTypeInfo type)
    {
        foreach (JsonPropertyInfo property in type.Properties)
            if (property.AssociatedParameter is { HasDefaultValue: true })
                property.ShouldSerialize = (_, value) => value != null;
    }
}
