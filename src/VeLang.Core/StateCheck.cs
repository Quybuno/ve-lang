using VeLang.Data;

namespace VeLang.Core;

/// <summary>Trạng thái đọc từ bản lưu không dùng được với dữ liệu của bản game này.</summary>
public sealed class InvalidStateException(string message) : Exception(message);

/// <summary>
/// Kiểm một trạng thái vừa đọc từ bản lưu trước khi chơi tiếp: mọi id đều còn trong dữ liệu, mọi ô nằm trong bản đồ,
/// mọi chỗ nhắc tới nhau đều khớp, nhà cửa và ruộng còn hợp với bản đồ. Bố cục bản đồ đổi rồi mà cứ nạp bản lưu cũ thì
/// nhà nằm giữa đường hoặc dưới sông, dân đứng kẹt mà game không báo gì. Số lượng vượt mức vì dữ liệu vừa chỉnh lại thì cho qua.
/// </summary>
public static class StateCheck
{
    /// <exception cref="InvalidStateException">Nêu chỗ sai đầu tiên.</exception>
    public static void Run(GameData data, GameState state)
    {
        Require(state is { Ngay: > 0, BuocTrongNgay: >= 0, Xu: >= 0 }, "ngay, buoc_trong_ngay, xu");
        Require(state.Vung.DistinctBy(v => (v.LangId, v.VungId)).Count() == state.Vung.Count, "vung: một vùng hai lần");
        int[] ids = [.. state.Vung.SelectMany(v => (int[])[.. v.CongTrinh.Select(c => c.Id), .. v.Dong.Select(d => d.Id), .. v.VatNuoi.Select(a => a.Id)])];
        Require(ids.Distinct().Count() == ids.Length && ids.All(id => id > 0 && id < state.IdKe), "id, id_ke");
        Require(state.Vung.SelectMany(v => v.DanLang).CountBy(v => v.Loai).All(n => n.Value == 1), "dan_lang: một người hai lần");
        Require(state.DoCuDaTrao.All(data.Mon.ContainsKey) && state.DoCuDaTrao.Distinct().Count() == state.DoCuDaTrao.Count, "do_cu_da_trao");
        foreach (TrangThaiVung region in state.Vung) CheckRegion(data, region);
        Require(state.Vung.Any(v => v.CongTrinh.Any(c => data.CongTrinh[c.Loai].ChoNgu)), "cong_trinh: không có chỗ ngủ");
        CheckPlayer(data, state);
    }

    private static void CheckRegion(GameData data, TrangThaiVung state)
    {
        Require(data.BanDo.TryGetValue(state.BanDo, out BanDo? map) && (map.LangId, map.VungId) == (state.LangId, state.VungId), "ban_do");
        bool InMap(Tile t) => t.X >= 0 && t.Y >= 0 && t.X < map!.KichThuoc.Cols && t.Y < map.KichThuoc.Rows;

        foreach (TrangThaiCongTrinh c in state.CongTrinh)
        {
            Require(data.CongTrinh.TryGetValue(c.Loai, out CongTrinh? def) && def.FootprintAt(c.O).All(InMap) && InMap(def.AccessAt(c.O))
                && c.DemDaQua >= 0 && c.DemDaQua <= def.SoDem && (c.Ton == null) == (def.Kho == null)
                && (c.Ton ?? new Dictionary<string, int>()).All(s => data.Mon.ContainsKey(s.Key) && s.Value >= 0), $"cong_trinh {c.Id}");
        }
        foreach (TrangThaiDong d in state.Dong) Require(InMap(d.O) && IsAmount(data, d.Mon, d.So), $"dong {d.Id}");
        foreach (TrangThaiRuong r in state.Ruong) Require(InMap(r.O) && data.Cay.ContainsKey(r.Cay) && r.Lon >= 0, $"ruong {r.O}");
        Require(state.Ruong.DistinctBy(r => r.O).Count() == state.Ruong.Count, "ruong: hai cây trên một ô");
        Require(state.DaLay.All(t => InMap(t.O) && data.TaiNguyen.Values.Any(r => r.KyHieu == map!.Nen[t.O.Y][t.O.X])) && state.DaLay.DistinctBy(t => t.O).Count() == state.DaLay.Count, "da_lay");
        Require(state.NenHoang.All(n => n is { Lop: >= 0, Nhat: >= 0 } && map!.NenHoang.Any(p => p.O == n.O)) && state.NenHoang.DistinctBy(n => n.O).Count() == state.NenHoang.Count, "nen_hoang");
        foreach (TrangThaiVatNuoi a in state.VatNuoi)
            Require(data.VatNuoi.ContainsKey(a.Loai) && Building(a.Chuong)?.Nuoi?.ContainsKey(a.Loai) == true, $"vat_nuoi {a.Id}");
        foreach (TrangThaiDanLang v in state.DanLang)
        {
            Require(data.DanLang.ContainsKey(v.Loai) && Building(v.Nha)?.Nguoi != null && InMap(v.O) && v.BuocDi >= 0
                && (v.O == v.OToi ? v.BuocDi == 0 : InMap(v.OToi) && Paths.Neighbors(v.O).Contains(v.OToi)), $"dan_lang {v.Loai}");
            if (v.Viec is { } job)
                Require(IsAmount(data, job.Mon, job.So) && Building(job.Kho)?.Kho != null
                    && (job.TrangThai == TrangThaiViec.DangGanh || state.Dong.Any(d => d.Id == job.Dong && d.Mon == job.Mon && d.So >= job.So)),
                    $"dan_lang {v.Loai}: viec");
        }

        CheckLayout(data, state, map!);

        CongTrinh? Building(int id) => state.CongTrinh.FirstOrDefault(c => c.Id == id) is { } c ? data.CongTrinh[c.Loai] : null;
    }

    /// <summary>Mọi thứ trong vùng còn nằm đúng loại đất và còn đường đi tới. Chỉ gọi khi mọi id và ô của vùng đã đúng.</summary>
    private static void CheckLayout(GameData data, TrangThaiVung state, BanDo def)
    {
        VillageMap map = new(data, state);
        // Công trình có sẵn mà người chơi không dời được thì phải ở đúng chỗ của nó trong bản đồ.
        foreach (CongTrinhCoSan placed in def.CongTrinh.Where(c => !data.CanBang.DungDuoc.Contains(c.Loai)))
            Require(state.CongTrinh.Any(c => c.Loai == placed.Loai && c.O == placed.O), $"cong_trinh: {placed.Loai} không còn ở chỗ của bản đồ");

        HashSet<Tile> built = [];
        foreach (TrangThaiCongTrinh c in state.CongTrinh)
            Require(data.CongTrinh[c.Loai].FootprintAt(c.O).All(t => built.Add(t) && data.CongTrinh[c.Loai].FitsOn(map.GroundAt(t)) && map.ResourceAt(t) == null && map.RuinOn(t) == null), $"cong_trinh {c.Id}: nằm chỗ không dựng được");
        foreach (TrangThaiRuong r in state.Ruong)
            Require(map.GroundAt(r.O) is { Gieo: true } soil && soil.Ngap == data.Cay[r.Cay].Ngap && !built.Contains(r.O), $"ruong {r.O}: không phải ruộng của cây này");
        foreach (TrangThaiDong d in state.Dong) Require(map.IsWalkable(d.O), $"dong {d.Id}: nằm chỗ không đi được");
        Require(new AccessSystem(data, state, map).StaysOpen([], state.DanLang.SelectMany(v => (Tile[])[v.O, v.OToi])), "ban_do: có nơi không còn đường tới");
    }

    /// <summary>Kiểm sau cùng, vì muốn biết chỗ nào đi được thì phải dựng bản đồ từ một vùng đã đúng.</summary>
    private static void CheckPlayer(GameData data, GameState state)
    {
        TrangThaiNguoiChoi player = state.NguoiChoi;
        TrangThaiVung? region = state.Vung.FirstOrDefault(v => (v.LangId, v.VungId) == (player.LangId, player.VungId));
        Require(region != null, "nguoi_choi: vùng đang đứng không có trong bản lưu");
        VillageMap map = new(data, region);
        Require(player.Tay is not { } hand || IsAmount(data, hand.Mon, hand.So), "nguoi_choi.tay");
        Require(player.Tui.All(s => IsAmount(data, s.Mon, s.So) && data.Mon[s.Mon].Loai == RuleIds.DoNhe) && player.Tui.DistinctBy(s => s.Mon).Count() == player.Tui.Count, "nguoi_choi.tui");
        Require(player.DangChon == null || player.Tui.Any(s => s.Mon == player.DangChon), "nguoi_choi.dang_chon");
        Require(player.DangLam is not { } work || (data.CanBang.GiayLam.ContainsKey(work.Viec) && map.Contains(work.O) && work.BuocLam >= 0), "nguoi_choi.dang_lam");
        Require(player.X >= 0 && player.Y >= 0 && player.X < map.Cols && player.Y < map.Rows
            && map.IsWalkable(new Tile((int)player.X, (int)player.Y)), "nguoi_choi: đứng ở chỗ không đi được");
    }

    private static bool IsAmount(GameData data, string item, int amount) => data.Mon.ContainsKey(item) && amount > 0;

    private static void Require([System.Diagnostics.CodeAnalysis.DoesNotReturnIf(false)] bool ok, string where)
    {
        if (!ok) throw new InvalidStateException($"Bản lưu sai ở {where}.");
    }
}
