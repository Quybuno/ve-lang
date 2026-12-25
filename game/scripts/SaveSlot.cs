using System;
using System.IO;
using Godot;
using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Game;

/// <summary>Ô lưu duy nhất của Mốc 1.</summary>
public sealed class SaveSlot(GameData data)
{
    private readonly string _path = ProjectSettings.GlobalizePath("user://luu/o_1.json");

    /// <summary>
    /// Chơi tiếp bản lưu, không có thì mở ván mới. <c>Game</c> là null khi không được chơi, vì chơi là sẽ ghi đè mất bản lưu.
    /// </summary>
    /// <returns><c>News</c> là khóa của lời báo cần hiện, null nếu mọi thứ bình thường.</returns>
    public (Simulation? Game, string? News) Open()
    {
        try
        {
            GameState? saved = SaveFile.Load(_path, state => StateCheck.Run(data, state));
            return (saved == null ? Simulation.NewGame(data) : new Simulation(data, saved), null);
        }
        catch (DamagedSaveException e)
        {
            GD.PrintErr(e.InnerException?.Message);
            return (Simulation.NewGame(data), "tin.luu_hong");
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
