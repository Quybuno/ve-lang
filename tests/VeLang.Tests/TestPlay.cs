using VeLang.Core;
using VeLang.Data;

namespace VeLang.Tests;

/// <summary>Các thao tác chung để dựng tình huống trong kiểm thử.</summary>
internal static class TestPlay
{
    /// <summary>Đặt người chơi giữa một ô, quay mặt về một hướng.</summary>
    public static void PutPlayer(this Simulation sim, int x, int y, Huong facing)
    {
        (sim.State.NguoiChoi.X, sim.State.NguoiChoi.Y) = (x + 0.5, y + 0.5);
        sim.State.NguoiChoi.Huong = facing;
    }

    /// <summary>Đứng yên thêm một số bước.</summary>
    public static void Wait(this Simulation sim, int steps)
    {
        for (int i = 0; i < steps; i++) sim.Step(default);
    }

    /// <summary>Bấm E và chờ làm xong. Trả về tên việc đã làm, null nếu không có gì để làm.</summary>
    public static string? PressE(this Simulation sim)
    {
        string? action = sim.PeekInteract()?.ActionId;
        sim.Execute(new Interact());
        while (sim.State.NguoiChoi.DangLam != null) sim.Step(default);
        return action;
    }

    /// <summary>Tổng một món trên đất, trên tay, trên vai và trong mọi kho.</summary>
    public static int Total(this GameState state, string item) =>
        state.Dong.Where(d => d.Mon == item).Sum(d => d.So)
        + (state.NguoiChoi.Tay is { } hand && hand.Mon == item ? hand.So : 0)
        + state.DanLang.Sum(v => v.Viec is { TrangThai: TrangThaiViec.DangGanh } job && job.Mon == item ? job.So : 0)
        + state.CongTrinh.Sum(c => c.Ton?.GetValueOrDefault(item) ?? 0);
}
