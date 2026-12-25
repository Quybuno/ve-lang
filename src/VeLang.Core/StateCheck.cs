using VeLang.Data;

namespace VeLang.Core;

/// <summary>Trạng thái đọc từ bản lưu không dùng được với dữ liệu của bản game này.</summary>
public sealed class InvalidStateException(string message) : Exception(message);

/// <summary>
/// Kiểm một trạng thái vừa đọc từ bản lưu trước khi chơi tiếp: mọi id đều còn trong dữ liệu, mọi ô nằm trong bản đồ,
/// mọi chỗ nhắc tới nhau đều khớp. Số lượng vượt mức vì dữ liệu vừa chỉnh lại thì cho qua.
/// </summary>
public static class StateCheck
{
    /// <exception cref="InvalidStateException">Nêu chỗ sai đầu tiên.</exception>
    public static void Run(GameData data, GameState state)
    {
        Require(data.BanDo.TryGetValue(state.BanDo, out BanDo? map) && (map.LangId, map.VungId) == (state.LangId, state.VungId), "ban_do");
        Require(state is { Ngay: > 0, BuocTrongNgay: >= 0 }, "ngay, buoc_trong_ngay");
        bool InMap(Tile t) => t.X >= 0 && t.Y >= 0 && t.X < map!.KichThuoc.Cols && t.Y < map.KichThuoc.Rows;
        bool IsAmount(string item, int amount) => data.Mon.ContainsKey(item) && amount > 0;

        int[] ids = [.. state.CongTrinh.Select(c => c.Id), .. state.Dong.Select(d => d.Id), .. state.VatNuoi.Select(a => a.Id)];
        Require(ids.Distinct().Count() == ids.Length && ids.All(id => id > 0 && id < state.IdKe), "id, id_ke");

        foreach (TrangThaiCongTrinh c in state.CongTrinh)
        {
            Require(data.CongTrinh.TryGetValue(c.Loai, out CongTrinh? def) && def.FootprintAt(c.O).All(InMap) && InMap(def.DoorAt(c.O))
                && c.DemDaQua >= 0 && c.DemDaQua <= def.SoDem && (c.Ton == null) == (def.Kho == null)
                && (c.Ton ?? new Dictionary<string, int>()).All(s => data.Mon.ContainsKey(s.Key) && s.Value >= 0), $"cong_trinh {c.Id}");
        }
        Require(state.CongTrinh.Any(c => data.CongTrinh[c.Loai].ChoNgu), "cong_trinh: không có chỗ ngủ");
        foreach (TrangThaiDong d in state.Dong) Require(InMap(d.O) && IsAmount(d.Mon, d.So), $"dong {d.Id}");
        foreach (TrangThaiRuong r in state.Ruong) Require(InMap(r.O) && data.Cay.ContainsKey(r.Cay) && r.Lon >= 0, $"ruong {r.O}");
        Require(state.Ruong.DistinctBy(r => r.O).Count() == state.Ruong.Count, "ruong: hai cây trên một ô");
        Require(state.DaLay.All(InMap), "da_lay");
        foreach (TrangThaiVatNuoi a in state.VatNuoi)
            Require(data.VatNuoi.ContainsKey(a.Loai) && Building(a.Chuong)?.Nuoi?.ContainsKey(a.Loai) == true, $"vat_nuoi {a.Id}");
        foreach (TrangThaiDanLang v in state.DanLang)
        {
            Require(data.DanLang.ContainsKey(v.Loai) && Building(v.Nha)?.Nguoi != null && InMap(v.O) && v.BuocDi >= 0
                && (v.O == v.OToi ? v.BuocDi == 0 : InMap(v.OToi) && Paths.Neighbors(v.O).Contains(v.OToi)), $"dan_lang {v.Loai}");
            if (v.Viec is { } job)
                Require(IsAmount(job.Mon, job.So) && Building(job.Kho)?.Kho != null
                    && (job.TrangThai == TrangThaiViec.DangGanh || state.Dong.Any(d => d.Id == job.Dong && d.Mon == job.Mon && d.So >= job.So)),
                    $"dan_lang {v.Loai}: viec");
        }
        Require(state.DanLang.DistinctBy(v => v.Loai).Count() == state.DanLang.Count, "dan_lang: một người hai lần");

        TrangThaiNguoiChoi player = state.NguoiChoi;
        Require(player.Tay is not { } hand || IsAmount(hand.Mon, hand.So), "nguoi_choi.tay");
        Require(player.DangLam is not { } work || (data.CanBang.GiayLam.ContainsKey(work.Viec) && InMap(work.O) && work.BuocLam >= 0), "nguoi_choi.dang_lam");
        // Kiểm sau cùng, vì muốn biết chỗ nào đi được thì phải dựng bản đồ từ mọi thứ ở trên.
        Require(player.X >= 0 && player.Y >= 0 && player.X < map.KichThuoc.Cols && player.Y < map.KichThuoc.Rows
            && new VillageMap(data, state).IsWalkable(new Tile((int)player.X, (int)player.Y)), "nguoi_choi: đứng ở chỗ không đi được");

        CongTrinh? Building(int id) => state.CongTrinh.FirstOrDefault(c => c.Id == id) is { } c ? data.CongTrinh[c.Loai] : null;
    }

    private static void Require([System.Diagnostics.CodeAnalysis.DoesNotReturnIf(false)] bool ok, string where)
    {
        if (!ok) throw new InvalidStateException($"Bản lưu sai ở {where}.");
    }
}
