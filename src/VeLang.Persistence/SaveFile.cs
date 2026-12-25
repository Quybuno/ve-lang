using System.Text.Json;
using VeLang.Core;

namespace VeLang.Persistence;

/// <summary>Cả bản lưu chính lẫn bản trước đó đều hỏng. Hai tệp đã được cất riêng, không bị xóa.</summary>
public sealed class DamagedSaveException(Exception inner) : Exception("Bản lưu hỏng.", inner);

/// <summary>
/// Bản lưu trên đĩa, phần Lưu ở mục 3 của MILESTONE_1_PLAN.md. Lúc nào trên đĩa cũng còn ít nhất một bản trọn vẹn,
/// kể cả khi máy tắt giữa lúc ghi.
/// </summary>
public static class SaveFile
{
    public static void Save(string path, GameState state)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        using (FileStream file = File.Create(Temporary(path)))
        {
            file.Write(System.Text.Encoding.UTF8.GetBytes(GameStateJson.ToJson(state)));
            file.Flush(flushToDisk: true);
        }
        if (File.Exists(path)) File.Move(path, Previous(path), overwrite: true);
        File.Move(Temporary(path), path, overwrite: true);
    }

    /// <summary>Đọc bản chính, hỏng hoặc không có thì đọc bản trước đó. Null nếu chưa từng lưu.</summary>
    /// <param name="check">Kiểm thêm trạng thái vừa đọc, không dùng được thì ném <see cref="InvalidStateException"/>.</param>
    /// <exception cref="NewerSaveException">Bản lưu thuộc bản game mới hơn. Mọi tệp giữ nguyên.</exception>
    /// <exception cref="DamagedSaveException">Không bản nào dùng được.</exception>
    public static GameState? Load(string path, Action<GameState>? check = null)
    {
        List<string> damaged = [];
        Exception? error = null;
        GameState? found = null;
        foreach (string file in (string[])[path, Previous(path)])
        {
            if (found != null || !File.Exists(file)) continue;
            try
            {
                GameState state = GameStateJson.FromJson(File.ReadAllText(file));
                check?.Invoke(state);
                found = state;
            }
            catch (Exception e) when (e is JsonException or InvalidStateException)
            {
                damaged.Add(file);
                error ??= e;
            }
        }
        // Cất riêng để lần lưu sau không đưa bản hỏng vào chỗ của bản trước đó.
        foreach (string file in damaged) File.Move(file, file + ".hong", overwrite: true);
        return found != null || error == null ? found : throw new DamagedSaveException(error);
    }

    /// <summary>Xóa mọi bản lưu để chơi lại từ đầu.</summary>
    public static void Delete(string path)
    {
        foreach (string file in (string[])[path, Previous(path), Temporary(path)]) File.Delete(file);
    }

    private static string Temporary(string path) => path + ".tmp";
    private static string Previous(string path) => path + ".bak";
}
