using System.Text.Json;
using System.Text.Json.Nodes;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Persistence;

/// <summary>Thứ có trong một tệp bạn gửi: cả ngôi làng để sang chơi, hoặc một gói quà.</summary>
public abstract record OpenedFile;
public sealed record OpenedVillage(GameState Village) : OpenedFile;
public sealed record OpenedGift(QuaTham Gift) : OpenedFile;

/// <summary>Tệp làng từ trước khi làng rộng ra: bản đồ khác hẳn nên không sang chơi được, bạn cần gửi lại tệp mới.</summary>
public sealed class OldVillageException() : Exception("Tệp làng thuộc bản game cũ.");

/// <summary>
/// Tệp <c>.velang</c> để bạn bè gửi nhau, không cần máy chủ. Tệp do người khác đưa nên không tin gì bên trong: đọc xong phải kiểm hết,
/// và chỉ đọc chứ không bao giờ sửa, dời hay xóa tệp ấy.
/// </summary>
public static class VillageFile
{
    public const string Extension = "velang";

    private const string VersionKey = "tep_ve_lang", VillageKey = "lang", GiftKey = "qua";
    private const int Version = 1;

    /// <summary>Phiên bản bản lưu đầu tiên dùng bản đồ rộng.</summary>
    private const int FirstWideVillage = 18;

    /// <summary>Tệp làng thật chỉ vài chục KB. Lớn hơn mức này thì chắc chắn không phải.</summary>
    private const long LargestFile = 8 * 1024 * 1024;

    /// <param name="village">Đã có mã làng, để quà biết đường về.</param>
    public static void SaveVillage(string path, GameState village) => Write(path, VillageKey, JsonNode.Parse(GameStateJson.ToJson(village))!);

    public static void SaveGift(string path, QuaTham gift) => Write(path, GiftKey, GameStateJson.GiftToNode(gift));

    /// <exception cref="NewerSaveException">Tệp thuộc bản game mới hơn.</exception>
    /// <exception cref="DamagedSaveException">Tệp hỏng, bị sửa, hoặc không phải tệp của game.</exception>
    /// <exception cref="OldVillageException">Tệp làng thuộc bản game cũ.</exception>
    /// <exception cref="IOException">Không đọc được tệp.</exception>
    public static OpenedFile Open(string path, GameData data)
    {
        if (new FileInfo(path).Length > LargestFile) throw new DamagedSaveException(new JsonException("Tệp quá lớn."));
        string text = File.ReadAllText(path);
        try
        {
            return Read(text, data);
        }
        // Tệp ngoài có thể sai theo đủ mọi kiểu, kiểu nào cũng chỉ là một tệp không dùng được.
        catch (Exception e) when (e is not NewerSaveException and not OldVillageException)
        {
            throw new DamagedSaveException(e);
        }
    }

    private static OpenedFile Read(string text, GameData data)
    {
        JsonObject file = JsonNode.Parse(text, documentOptions: new JsonDocumentOptions { AllowDuplicateProperties = false })!.AsObject();
        int version = file[VersionKey]!.GetValue<int>();
        if (version > Version) throw new NewerSaveException(version);
        if (file[GiftKey] is { } giftNode)
        {
            QuaTham gift = GameStateJson.GiftFromNode(giftNode);
            return gift.FitsIn(data) ? new OpenedGift(gift) : throw new InvalidStateException("qua");
        }
        if (file[VillageKey]!["phien_ban"]!.GetValue<int>() is >= 1 and < FirstWideVillage) throw new OldVillageException();
        GameState village = GameStateJson.FromJson(file[VillageKey]!.ToJsonString());
        StateCheck.Run(data, village);
        if (village.MaLang == null) throw new InvalidStateException("ma_lang");
        // Dạo thử một vòng ngắn: làng nào làm game hỏng thì phải biết từ đây, khi người chơi còn ở làng mình.
        Simulation trial = Simulation.VisitTo(data, village, village.NhanVat);
        for (int i = 0; i < data.CanBang.BuocMoiGiay; i++) trial.Step(default);
        return new OpenedVillage(village);
    }

    private static void Write(string path, string key, JsonNode content) =>
        File.WriteAllText(path, new JsonObject { [VersionKey] = Version, [key] = content }.ToJsonString());
}
