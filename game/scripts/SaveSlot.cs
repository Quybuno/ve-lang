using System;
using System.IO;
using Godot;
using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Game;

/// <summary>Ô lưu của ván một mình, hoặc của bản cùng chơi thử. Hai ván nằm ở hai tệp nên không đụng tới nhau.</summary>
/// <param name="together">Đang ở bản cùng chơi thử, có người chơi máy trong làng.</param>
public sealed class SaveSlot(GameData data, bool together)
{
    private readonly string _path = ProjectSettings.GlobalizePath(together ? "user://luu/cung_choi.json" : "user://luu/o_1.json");

    /// <summary>
    /// Chơi tiếp bản lưu, không có thì mở ván mới. <c>Game</c> là null khi không được chơi, vì chơi là sẽ ghi đè mất bản lưu.
    /// </summary>
    /// <returns><c>News</c> là khóa của lời báo cần hiện, null nếu mọi thứ bình thường.</returns>
    public (Simulation? Game, string? News) Open()
    {
        try
        {
            GameState? saved = SaveFile.Load(_path, state => StateCheck.Run(data, state, fitToMap: true));
            return (saved == null ? Simulation.NewGame(data, together) : new Simulation(data, saved, together), null);
        }
        catch (DamagedSaveException e)
        {
            GD.PrintErr(e.InnerException?.Message);
            return (Simulation.NewGame(data, together), "tin.luu_hong");
        }
        catch (NewerSaveException)
        {
            return (null, "tin.luu_moi_hon");
        }
        catch (Exception e) when (IsDiskProblem(e))
        {
            GD.PrintErr(e.Message);
            return (null, "tin.luu_loi");
        }
    }

    /// <returns>Khóa của lời báo nếu không ghi được, null nếu đã ghi xong.</returns>
    public string? Write(ISimulation game)
    {
        try
        {
            SaveFile.Save(_path, game.Snapshot());
            return null;
        }
        catch (Exception e) when (IsDiskProblem(e))
        {
            GD.PrintErr(e.Message);
            return "tin.luu_loi";
        }
    }

    public void Delete() => SaveFile.Delete(_path);

    private static bool IsDiskProblem(Exception e) => e is IOException or UnauthorizedAccessException;
}
