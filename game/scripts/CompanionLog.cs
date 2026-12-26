using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Nhật ký của bản cùng chơi thử, mỗi lần mở game một tệp trong <c>user://nhat_ky</c>: chỗ người chơi máy bị kẹt, việc người
/// chơi bấm mà không được, mỗi ngày ai làm bao nhiêu và game chạy mấy hình mỗi giây. Không ghi được thì thôi, không làm phiền ván chơi.
/// </summary>
public sealed class CompanionLog : IDisposable
{
    private readonly GameData _data;
    private readonly DisplayData _display;
    private readonly ISimulation _sim;
    private readonly string _folder = ProjectSettings.GlobalizePath("user://nhat_ky"), _name = $"{DateTime.Now:yyyy-MM-dd_HH-mm-ss}";
    private readonly StreamWriter? _file;
    private readonly HashSet<(string, CompanionProblem, string, Tile)> _known = [];
    private readonly Dictionary<string, int> _work = [], _refused = [];
    private int _steps, _marks, _day;
    private double _fpsSum, _fpsLeast = double.MaxValue;
    private int _fpsCount;

    public CompanionLog(GameData data, DisplayData display, ISimulation sim)
    {
        (_data, _display, _sim, _day) = (data, display, sim, sim.State.Ngay);
        try
        {
            Directory.CreateDirectory(_folder);
            _file = new StreamWriter(Path.Combine(_folder, _name + ".txt")) { AutoFlush = true };
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            GD.PrintErr(e.Message);
        }
        Write($"Bắt đầu với {sim.State.BanChoi?.Count ?? 0} người chơi máy. Máy: {OS.GetName()}, {RenderingServer.GetVideoAdapterName()}, màn hình {DisplayServer.WindowGetSize()}");
    }

    public void OnStepped()
    {
        // Ngày vừa đổi thì ghi tổng kết của ngày cũ.
        if (_sim.State.Ngay != _day) CloseDay();
        // Mỗi giây đo một lần, bỏ mấy giây đầu còn đang nạp hình.
        if (++_steps % _data.CanBang.BuocMoiGiay != 0 || _steps < 5 * _data.CanBang.BuocMoiGiay) return;
        double fps = Engine.GetFramesPerSecond();
        (_fpsSum, _fpsLeast, _fpsCount) = (_fpsSum + fps, Math.Min(_fpsLeast, fps), _fpsCount + 1);
    }

    public void OnEvents(IReadOnlyList<IGameEvent> events)
    {
        foreach (IGameEvent e in events)
        {
            if (e is CompanionDid { What: ActionDone done }) _work[done.ActionId] = _work.GetValueOrDefault(done.ActionId) + 1;
            if (e is CompanionStuck stuck && _known.Add((stuck.RegionId, stuck.Problem, stuck.Activity, stuck.Goal)))
                Write($"KẸT: {_display.Chu[CompanionLook.Key(stuck.CompanionId)]} {stuck.Problem}, định {stuck.Activity} ở {stuck.RegionId} {At(stuck.Goal)}, đang đứng {At(stuck.Standing)}");
        }
    }

    /// <summary>Người chơi vừa làm một việc mà game không cho.</summary>
    public void OnRefused(ICommand command, Hint? hint, Result result)
    {
        string what = $"{hint?.ActionId ?? command.GetType().Name}: {result}";
        _refused[what] = _refused.GetValueOrDefault(what) + 1;
        if (_refused[what] == 1) Write($"KHÔNG ĐƯỢC: bạn định {what}, {Where()}");
    }

    /// <summary>Người chơi thấy chỗ không ổn: chụp màn hình, ghi đang đứng đâu, và ai đang ở quanh đó.</summary>
    public void Mark(Viewport screen)
    {
        string picture = $"{_name}_{++_marks}.png";
        using Image shot = screen.GetTexture().GetImage();
        Error error = shot.SavePng(Path.Combine(_folder, picture));
        TrangThaiNguoiChoi player = _sim.State.NguoiChoi;
        IEnumerable<string> near = (_sim.State.BanChoi ?? []).Where(b => b.Than.VungId == player.VungId && Math.Abs(b.Than.X - player.X) + Math.Abs(b.Than.Y - player.Y) < 10)
            .Select(b => $"{_display.Chu[CompanionLook.Key(b.Id)]} ({b.YDinh?.Viec ?? "đang nghĩ"})");
        Write($"BẠN ĐÁNH DẤU: {Where()}, hình {(error == Error.Ok ? picture : error)}, gần đó có {string.Join(", ", near)}");
    }

    public void OpenFolder() => OS.ShellOpen(_folder);

    public void Dispose()
    {
        CloseDay();
        _file?.Dispose();
    }

    private void CloseDay()
    {
        string fps = _fpsCount == 0 ? "chưa đo" : $"trung bình {_fpsSum / _fpsCount:0}, thấp nhất {_fpsLeast:0}";
        IEnumerable<string> stock = _data.Mon.Keys.Where(m => _sim.InStock(m) > 0).Select(m => $"{_display.Item(m)} {_sim.InStock(m)}");
        Write($"HẾT NGÀY {_day}: người chơi máy làm {Counts(_work)}. Bạn bấm không được {Counts(_refused)}. Kho còn {string.Join(", ", stock)}. Số hình mỗi giây {fps}.");
        _work.Clear();
        _refused.Clear();
        (_day, _fpsSum, _fpsLeast, _fpsCount) = (_sim.State.Ngay, 0, double.MaxValue, 0);
    }

    private static string Counts(Dictionary<string, int> counts) => counts.Count == 0 ? "0 việc" : string.Join(", ", counts.Select(c => $"{c.Key} {c.Value}"));

    private static string At(Tile t) => $"({t.X}, {t.Y})";

    private string Where() => $"đứng ở {_sim.State.NguoiChoi.VungId} ({_sim.State.NguoiChoi.X:0.0}, {_sim.State.NguoiChoi.Y:0.0}), tay cầm {_sim.State.NguoiChoi.Tay?.Mon ?? "không"}";

    private void Write(string line)
    {
        try
        {
            _file?.WriteLine($"[ngày {_sim.State.Ngay} {_data.CanBang.TimeAt(_sim.State.BuocTrongNgay)}] {line}");
        }
        catch (IOException e)
        {
            GD.PrintErr(e.Message);
        }
    }
}
