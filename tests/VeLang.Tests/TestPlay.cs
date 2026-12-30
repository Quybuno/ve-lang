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

    /// <summary>Tổng một món ở mọi vùng: trên đất, trên tay, trong túi, trên vai và trong mọi kho, kể cả trên tay và trong đống hàng riêng của người chơi máy.</summary>
    public static int Total(this GameState state, string item) =>
        (state.NguoiChoi.Tay is { } hand && hand.Mon == item ? hand.So : 0)
        + state.NguoiChoi.Tui.Where(s => s.Mon == item).Sum(s => s.So)
        + (state.BanChoi ?? []).Sum(b => b.Than.Tay is { } load && load.Mon == item ? load.So : 0)
        + (state.BanChoi ?? []).Sum(b => b.Than.Tui.Where(s => s.Mon == item).Sum(s => s.So))
        + (state.BanChoi ?? []).Sum(b => b.Kho?.GetValueOrDefault(item) ?? 0)
        + (state.LangSong?.Gio.Where(g => g.Mon == item).Sum(g => g.So) ?? 0)
        + state.Vung.Sum(region => region.Dong.Where(d => d.Mon == item).Sum(d => d.So)
            + region.DanLang.Sum(v => v.Viec is { } job && job.Mon == item ? job.OnShoulder() : 0)
            + region.CongTrinh.Sum(c => c.Ton?.GetValueOrDefault(item) ?? 0));

    /// <summary>Phần lớn kiểm thử chỉ có một vùng, nên hỏi thẳng ván chơi là hỏi vùng đầu tiên.</summary>
    extension(GameState state)
    {
        public TrangThaiVung First => state.Vung[0];
        public string LangId => state.First.LangId;
        public string VungId => state.First.VungId;
        public string BanDo => state.First.BanDo;
        public IReadOnlyList<TrangThaiCongTrinh> CongTrinh => state.First.CongTrinh;
        public IReadOnlyList<TrangThaiDong> Dong => state.First.Dong;
        public IReadOnlyList<TrangThaiRuong> Ruong => state.First.Ruong;
        public IReadOnlyList<Tile> DaLay => [.. state.First.DaLay.Select(t => t.O)];
        public IReadOnlyList<TrangThaiVatNuoi> VatNuoi => state.First.VatNuoi;
        public IReadOnlyList<TrangThaiDanLang> DanLang => state.First.DanLang;
        public List<TrangThaiCongTrinh> CongTrinhList => state.First.CongTrinhList;
        public List<TrangThaiDong> DongList => state.First.DongList;
        public List<TrangThaiRuong> RuongList => state.First.RuongList;
        public List<TaiNguyenDaLay> DaLayList => state.First.DaLayList;
        public List<TrangThaiVatNuoi> VatNuoiList => state.First.VatNuoiList;
        public List<TrangThaiDanLang> DanLangList => state.First.DanLangList;
    }
}
