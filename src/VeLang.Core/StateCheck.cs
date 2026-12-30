using VeLang.Data;

namespace VeLang.Core;

/// <summary>Trạng thái đọc từ bản lưu không dùng được với dữ liệu của bản game này.</summary>
public sealed class InvalidStateException(string message) : Exception(message);

/// <summary>
/// Kiểm một trạng thái vừa đọc từ bản lưu trước khi chơi tiếp: mọi id đều còn trong dữ liệu, mọi ô nằm trong bản đồ,
/// mọi chỗ nhắc tới nhau đều khớp, nhà cửa và ruộng còn hợp với bản đồ. Bố cục bản đồ đổi rồi mà cứ nạp bản lưu cũ thì
/// nhà nằm giữa đường hoặc dưới sông, dân đứng kẹt mà game không báo gì. Số lượng vượt mức vì dữ liệu vừa chỉnh lại thì cho qua,
/// <see cref="Simulation"/> tự hạ xuống cho vừa.
/// </summary>
public static class StateCheck
{
    /// <param name="fitToMap">
    /// Bản mới có thêm cây, thêm suối vào đúng chỗ có hàng, có người đứng thì dời sang ô trống gần nhất, để người chơi không mất cả ván vì
    /// một cái cây. Chỉ dùng lúc mở ván.
    /// </param>
    /// <exception cref="InvalidStateException">Nêu chỗ sai đầu tiên.</exception>
    public static void Run(GameData data, GameState state, bool fitToMap = false)
    {
        if (state.LangSong is { } living) CheckLivingVillage(data, living);
        Require(state.NguoiChoi.TayNghe?.All(s => data.TayNghe.ContainsKey(s.Mon) && s.So > 0) != false, "tay_nghe");
        Require(state is { Ngay: > 0, BuocTrongNgay: >= 0, Xu: >= 0 }, "ngay, buoc_trong_ngay, xu");
        Require((state.DaBan ?? []).All(s => s is { So: > 0 } && s.Ngay > 0 && s.Ngay <= state.Ngay), "da_ban");
        Require(state.Vung.DistinctBy(v => (v.LangId, v.VungId)).Count() == state.Vung.Count, "vung: một vùng hai lần");
        int[] ids = [.. state.Vung.SelectMany(v => (int[])[.. v.CongTrinh.Select(c => c.Id), .. v.Dong.Select(d => d.Id), .. v.VatNuoi.Select(a => a.Id)])];
        Require(ids.Distinct().Count() == ids.Length && ids.All(id => id > 0 && id < state.IdKe), "id, id_ke");
        Require(state.Vung.SelectMany(v => v.DanLang).CountBy(v => v.Loai).All(n => n.Value == 1), "dan_lang: một người hai lần");
        Require(state.NhanVat.FitsIn(data.DangNguoi), "nhan_vat");
        Require(state.DoCuDaTrao.All(data.Mon.ContainsKey) && state.DoCuDaTrao.Distinct().Count() == state.DoCuDaTrao.Count, "do_cu_da_trao");
        Require(state.CongCu.All(data.CongCu.ContainsKey) && state.CongCu.Distinct().Count() == state.CongCu.Count, "cong_cu");
        Require(state.GiuLai.All(k => data.Mon.ContainsKey(k.Mon) && k.So >= 0) && state.GiuLai.DistinctBy(k => (k.LangId, k.Mon)).Count() == state.GiuLai.Count, "giu_lai");
        Require(state.ThanThiet.All(t => (data.DanLang.ContainsKey(t.Nguoi) || data.PhoCho?.Nguoi.Any(p => p.Id == t.Nguoi) == true) && t.Diem >= 0 && t.NgayTang <= state.Ngay) && state.ThanThiet.DistinctBy(t => t.Nguoi).Count() == state.ThanThiet.Count, "than_thiet");
        Require((state.MaLang == null || QuaTham.IsCode(state.MaLang)) && state.QuaDaMoList.All(QuaTham.IsCode), "ma_lang, qua_da_mo");
        Require(state.GopHoiList.All(g => data.NgayHoi.Values.Any(f => f.Gop.Any(gift => gift.Id == g.Gop))) && state.GopHoiList.Distinct().Count() == state.GopHoiList.Count, "gop_hoi");
        Require(state.LoiNhoList.All(r => data.LoiNho.ContainsKey(r.Id)) && state.LoiNhoList.DistinctBy(r => (r.LangId, r.Id)).Count() == state.LoiNhoList.Count, "loi_nho");
        Require(state.ChuyenDaNgheList.All(h => data.MachChuyen.TryGetValue(h.Mach, out MachChuyen? thread) && h.Ky >= 1 && h.Ky <= thread.Ky.Count && h.Ngay <= state.Ngay) && state.ChuyenDaNgheList.DistinctBy(h => (h.LangId, h.Mach)).Count() == state.ChuyenDaNgheList.Count, "chuyen_da_nghe");
        Require(state.SoViecList.DistinctBy(b => b.LangId).Count() == state.SoViecList.Count, "so_viec: một làng hai sổ");
        foreach (SoViec book in state.SoViecList) CheckBook(data, book);
        // Kỳ đang kể dở mà bản mới viết ngắn lại thì thôi, tối nay kể lại.
        if (state.DangKe is { } telling && !(data.CanBang.KeChuyen is { } pace && telling is { Ky: >= 1, Buoc: >= 0 } && data.MachChuyen.TryGetValue(telling.Mach, out MachChuyen? told) && telling.Ky <= told.Ky.Count
            && telling.Buoc < told.Ky[telling.Ky - 1].Noi.Count * pace.GiayMoiCau * data.CanBang.BuocMoiGiay)) state.DangKe = null;
        foreach (TrangThaiVung region in state.Vung) CheckRegion(data, state, region, fitToMap);
        Require(state.Vung.Any(v => v.CongTrinh.Any(c => data.CongTrinh[c.Loai] is { ChoNgu: true } or { NguNho: true })), "cong_trinh: không có chỗ ngủ");
        if (state.Nha is { } home) Require(data.CanBang.NhaMinh is { } rules && home.Gian.Concat(home.DangDung == null ? [] : [home.DangDung]).All(id => rules.Gian.Any(g => g.Id == id) || rules.Bac.Any(b => b.CongTrinh == id)), "nha: gian hoặc bậc lạ");
        CheckPlayer(data, state, state.NguoiChoi, "nguoi_choi", fitToMap);
        foreach (TrangThaiBanChoi companion in state.BanChoiList) CheckCompanion(data, state, companion, fitToMap);
        Require(state.BanChoiList.DistinctBy(b => b.Id).Count() == state.BanChoiList.Count, "ban_choi: một người hai lần");
    }

    /// <summary>Bản mới bỏ đi việc nào thì sổ bỏ dòng ấy, không vì thế mà mất cả ván.</summary>
    private static void CheckLivingVillage(GameData data, TrangThaiLangSong living)
    {
        Require(living.Gio.All(g => data.DanLang.ContainsKey(g.Nguoi) && IsAmount(data, g.Mon, g.So)) && living.Gio.DistinctBy(g => (g.Nguoi, g.Mon)).Count() == living.Gio.Count, "lang_song.gio");
        Require(living.The.All(t => data.DanLang.ContainsKey(t.Mon) && t.So > 0) && living.Hen.All(data.DanLang.ContainsKey), "lang_song.the");
        Require(living.Tro.All(t => data.DanLang.ContainsKey(t.Loai)), "lang_song.tro");
        Require(living.Buoi is not { } shift || data.DanLang.GetValueOrDefault(shift.Nguoi)?.Buoi is { } def && shift.Xong >= 0 && shift.Xong < def.So, "lang_song.buoi");
    }

    private static void CheckBook(GameData data, SoViec book)
    {
        book.XongList.RemoveAll(id => !data.NhiemVu.ContainsKey(id));
        book.HomNayList.RemoveAll(task => !data.ViecNgay.ContainsKey(task.Id));
        book.HoiThamList.RemoveAll(person => !data.DanLang.ContainsKey(person));
        Require(book.XongList.Distinct().Count() == book.XongList.Count && book.HoiThamList.Distinct().Count() == book.HoiThamList.Count, "so_viec: một dòng ghi hai lần");
        Require(book.DemList.All(c => c.So > 0) && book.DemList.DistinctBy(c => c.Viec).Count() == book.DemList.Count, "so_viec.dem");
        Require(book.NgayGoiY >= 0 && book.HomNayList.All(task => task.Goc >= 0) && book.HomNayList.DistinctBy(task => task.Id).Count() == book.HomNayList.Count, "so_viec.hom_nay");
        Require(book.GopList.All(g => g.So > 0 && (g.Mon == RuleIds.Xu || data.Mon.ContainsKey(g.Mon)) && data.ViecChung.ContainsKey(g.Viec)) && book.GopList.DistinctBy(g => (g.Viec, g.Mon)).Count() == book.GopList.Count, "so_viec.gop");
    }

    private static void CheckRegion(GameData data, GameState game, TrangThaiVung state, bool fitToMap)
    {
        Require(data.BanDo.TryGetValue(state.BanDo, out BanDo? map) && (map.LangId, map.VungId) == (state.LangId, state.VungId), "ban_do");
        bool InMap(Tile t) => t.X >= 0 && t.Y >= 0 && t.X < map!.KichThuoc.Cols && t.Y < map.KichThuoc.Rows;

        foreach (TrangThaiCongTrinh c in state.CongTrinh)
        {
            Require(data.CongTrinh.TryGetValue(c.Loai, out CongTrinh? def) && def.FootprintAt(c.O).All(InMap) && InMap(def.AccessAt(c.O))
                && c.DemDaQua >= 0 && (c.Ton == null) == (def.Kho == null)
                && (c.Ton ?? new Dictionary<string, int>()).All(s => data.Mon.ContainsKey(s.Key) && s.Value >= 0)
                && (c.Me == null || def.CheBien != null && c.Me.Count > 0 && c.Me.All(s => IsAmount(data, s.Key, s.Value)))
                && (c.Chu == null || data.BanChoi.Nguoi.Any(n => n.Id == c.Chu && n.Dat != null)) && c.Cong is not < 0, $"cong_trinh {c.Id}");
        }
        foreach (TrangThaiDong d in state.Dong) Require(InMap(d.O) && IsAmount(data, d.Mon, d.So), $"dong {d.Id}");
        foreach (TrangThaiRuong r in state.Ruong) Require(InMap(r.O) && data.Cay.TryGetValue(r.Cay, out Cay? crop) && r.Lon >= 0 && (r.DaCham ?? []).All(done => crop.Cham?.Any(care => care.Viec == done) == true), $"ruong {r.O}");
        Require(state.VuGat is null or { NgayGat: > 0 } && !(state.VuGat?.NgayGat > game.Ngay) && !(state.VuGat?.NgayCom < state.VuGat?.NgayGat), "vu_gat");
        Require(state.Ruong.DistinctBy(r => r.O).Count() == state.Ruong.Count, "ruong: hai cây trên một ô");
        Require(state.DaLay.All(t => InMap(t.O) && data.TaiNguyen.Values.Any(r => r.KyHieu == map!.Nen[t.O.Y][t.O.X])) && state.DaLay.DistinctBy(t => t.O).Count() == state.DaLay.Count, "da_lay");
        Require(state.NenHoang.All(n => n is { Lop: >= 0, Nhat: >= 0 } && map!.NenHoang.Any(p => p.O == n.O)) && state.NenHoang.DistinctBy(n => n.O).Count() == state.NenHoang.Count, "nen_hoang");
        Require(state.Thu.All(s => data.ThuRung.ContainsKey(s.Mon) && s.So >= 0) && state.Thu.DistinctBy(s => s.Mon).Count() == state.Thu.Count, "thu");
        Require(state.ConThu.All(a => data.ThuRung.ContainsKey(a.Loai) && InMap(a.O) && a.ConLai >= 0) && state.ConThu.DistinctBy(a => a.Loai).Count() == state.ConThu.Count, "con_thu");
        Require(state.Bay.All(b => InMap(b.O) && (b.Thu == null || data.ThuRung.ContainsKey(b.Thu))) && state.Bay.DistinctBy(b => b.O).Count() == state.Bay.Count, "bay");
        foreach (TrangThaiVatNuoi a in state.VatNuoi)
            Require(data.VatNuoi.ContainsKey(a.Loai) && Building(a.Chuong)?.Nuoi?.ContainsKey(a.Loai) == true && (a.Ten == null || AnimalSystem.IsName(a.Ten)) && a is { Tuoi: not < 0, Cho: not < 0 }, $"vat_nuoi {a.Id}");
        Require((state.Ap ?? []).All(n => n is { Dem: >= 0, So: > 0 } && data.VatNuoi.GetValueOrDefault(n.Loai)?.Ap != null && Building(n.Chuong)?.Nuoi?.ContainsKey(n.Loai) == true), "ap");
        foreach (TrangThaiDanLang v in state.DanLang)
        {
            Require(data.DanLang.ContainsKey(v.Loai) && Building(v.Nha)?.Nguoi != null && InMap(v.O) && v is { BuocDi: >= 0, NgayVe: > 0 }
                && v.NoiChuyen is null or > 0 && (v.NoiChuyen == null || v.O == v.OToi)
                && (v.O == v.OToi ? v.BuocDi == 0 : InMap(v.OToi) && Paths.Neighbors(v.O).Contains(v.OToi)), $"dan_lang {v.Loai}");
            if (v.Viec is { } job)
                Require(IsAmount(data, job.Mon, job.So) && Building(job.Kho) is { } to && (to.Kho != null || to.Phoi?.ContainsKey(job.Mon) == true)
                    && job.DaGom >= 0 && job.Stops().All(s => s.So > 0 && state.Dong.Any(d => d.Id == s.Dong && d.Mon == job.Mon && d.So >= s.So)),
                    $"dan_lang {v.Loai}: viec");
        }

        CheckLayout(data, game, state, map!, fitToMap);

        CongTrinh? Building(int id) => state.CongTrinh.FirstOrDefault(c => c.Id == id) is { } c ? data.CongTrinh[c.Loai] : null;
    }

    /// <summary>Mọi thứ trong vùng còn nằm đúng loại đất và còn đường đi tới. Chỉ gọi khi mọi id và ô của vùng đã đúng.</summary>
    private static void CheckLayout(GameData data, GameState game, TrangThaiVung state, BanDo def, bool fitToMap)
    {
        VillageMap map = new(data, game, state);
        if (fitToMap) StepAside(state, def, map);
        // Công trình có sẵn mà người chơi không dời được thì phải ở đúng chỗ của nó trong bản đồ.
        foreach (CongTrinhCoSan placed in def.CongTrinh.Where(c => !data.CanBang.DungDuoc.Contains(data.ListedAs(c.Loai))))
            Require(state.CongTrinh.Any(c => c.Loai == placed.Loai && c.O == placed.O), $"cong_trinh: {placed.Loai} không còn ở chỗ của bản đồ");

        HashSet<Tile> built = [];
        foreach (TrangThaiCongTrinh c in state.CongTrinh)
            Require(data.CongTrinh[c.Loai].FootprintAt(c.O).All(t => built.Add(t) && data.CongTrinh[c.Loai].FitsOn(map.GroundAt(t)) && map.ResourceAt(t) == null && map.RuinOn(t) == null), $"cong_trinh {c.Id}: nằm chỗ không dựng được");
        foreach (TrangThaiRuong r in state.Ruong)
            // Cây chín chờ gặt thì có thể còn từ mùa trước, lúc ruộng còn ngập hoặc còn khô.
            Require(map.GroundAt(r.O) is { Gieo: true } soil && (soil.Ngap == data.Cay[r.Cay].Ngap || r.Lon >= data.Cay[r.Cay].SoDemChin && data.GroundOf(def.Nen[r.O.Y][r.O.X]).TheoMua != null)
                && !built.Contains(r.O), $"ruong {r.O}: không phải ruộng của cây này");
        foreach (TrangThaiDong d in state.Dong) Require(map.IsWalkable(d.O), $"dong {d.Id}: nằm chỗ không đi được");
        Require(new AccessSystem(data, state, map).StaysOpen([], state.DanLang.SelectMany(v => (Tile[])[v.O, v.OToi]), oldSave: true), "ban_do: có nơi không còn đường tới");
    }

    private static void StepAside(TrangThaiVung state, BanDo def, VillageMap map)
    {
        foreach (TrangThaiDong pile in state.DongList.Where(d => !map.IsWalkable(d.O))) pile.O = NearestOpen(map, def, pile.O);
        foreach (TrangThaiDanLang person in state.DanLangList.Where(v => !map.IsWalkable(v.O) || !map.IsWalkable(v.OToi)))
        {
            person.O = person.OToi = NearestOpen(map, def, person.O);
            person.BuocDi = 0;
        }
    }

    /// <summary>Ô đi được gần nhất mà từ lối vào còn đường tới.</summary>
    private static Tile NearestOpen(VillageMap map, BanDo def, Tile from)
    {
        int[,] reached = Paths.StepsTo(def.LoiVao, map.Cols, map.Rows, map.IsWalkable);
        return new TileSize(map.Cols, map.Rows).TilesFrom(new Tile(0, 0)).Where(t => reached[t.X, t.Y] >= 0)
            .MinBy(t => ((t.X - from.X) * (t.X - from.X) + (t.Y - from.Y) * (t.Y - from.Y), t.Y, t.X));
    }

    /// <summary>Kiểm sau cùng, vì muốn biết chỗ nào đi được thì phải dựng bản đồ từ một vùng đã đúng.</summary>
    private static void CheckPlayer(GameData data, GameState state, TrangThaiNguoiChoi player, string where, bool fitToMap)
    {
        TrangThaiVung? region = state.Vung.FirstOrDefault(v => (v.LangId, v.VungId) == (player.LangId, player.VungId));
        Require(region != null, $"{where}: vùng đang đứng không có trong bản lưu");
        VillageMap map = new(data, state, region);
        if (fitToMap && map.Contains(new Tile((int)player.X, (int)player.Y)) && !map.IsWalkable(new Tile((int)player.X, (int)player.Y)))
        {
            Tile free = NearestOpen(map, data.BanDo[region.BanDo], new Tile((int)player.X, (int)player.Y));
            (player.X, player.Y, player.DangLam, player.CauCa) = (free.X + 0.5, free.Y + 0.5, null, null);
        }
        Require(player.Tay is not { } hand || IsAmount(data, hand.Mon, hand.So), $"{where}.tay");
        Require(player.Tui.All(s => IsAmount(data, s.Mon, s.So) && data.Mon[s.Mon].Loai == RuleIds.DoNhe) && player.Tui.DistinctBy(s => s.Mon).Count() == player.Tui.Count, $"{where}.tui");
        Require(!(player.Bung < 0) && !(player.Suc < 0) && (player.Bung == null) == (player.Suc == null) && player.Bua is null or { Con: > 0 } && !(player.NgayMoiAn > state.Ngay), $"{where}: bung, suc, bua");
        Require(player.DangChon == null || player.Tui.Any(s => s.Mon == player.DangChon), $"{where}.dang_chon");
        Require(player.DangLam is not { } work || (data.CanBang.GiayLam.ContainsKey(work.Viec) && map.Contains(work.O) && work.BuocLam >= 0), $"{where}.dang_lam");
        Require(player.Ngam is null || data.CanBang.San != null && data.ThuRung.ContainsKey(player.Ngam.Loai) && player.Ngam.Buoc >= 0, $"{where}.ngam");
        Require(player.SoLanCau >= 0 && (player.CauCa is not { } line || player.DangLam == null && map.Contains(line.O) && map.GroundAt(line.O).Cau && data.IsFish(line.Mon) && line.Co is >= 0 and <= 2 && line.Nhip >= 0 && line.Buoc >= 0 && line.Do >= 0 && (!line.Keo || line.Co > 0 && data.CanBang.CauCa.Keo != null)), $"{where}.cau_ca");
        Require((state.SoCa ?? []).All(c => data.IsFish(c.Mon) && c.So > 0 && c.DaiNhat >= 0) && (state.SoCa ?? []).DistinctBy(c => c.Mon).Count() == (state.SoCa ?? []).Count, "so_ca");
        Require(player.X >= 0 && player.Y >= 0 && player.X < map.Cols && player.Y < map.Rows
            && map.IsWalkable(new Tile((int)player.X, (int)player.Y)), $"{where}: đứng ở chỗ không đi được");
    }

    private static void CheckCompanion(GameData data, GameState state, TrangThaiBanChoi companion, bool fitToMap)
    {
        string where = $"ban_choi {companion.Id}";
        Require(data.BanChoi.Nguoi.Any(n => n.Id == companion.Id) && companion is { Hat: > 0, Cho: >= 0, SoViec: >= 0 }, where);
        CheckPlayer(data, state, companion.Than, where, fitToMap);
        Require(companion.Nha == null || state.VungList.Exists(v => v.CongTrinhList.Exists(c => c.Id == companion.Nha && data.CongTrinh[c.Loai].Nguoi != null)), $"{where}: nha");
        Require((companion.Kho ?? new Dictionary<string, int>()).All(s => IsAmount(data, s.Key, s.Value)) && companion.Xu is not < 0, $"{where}: kho, xu");
        Require(companion.Nho == null || data.BanChoi.Nho.ContainsKey(companion.Nho), $"{where}: nho");
        Require(companion.Than.DangLam == null || companion.YDinh != null, $"{where}: dang_lam");
        Require((companion.GiupDen == null) == (companion.Nho == null) && companion.GiupDen is not < 0 && (companion.DangGiup == null || companion.Nho != null), $"{where}: giup_den");
        Require(companion.Xin == null || IsAmount(data, companion.Xin.Mon, companion.Xin.So), $"{where}: xin");
        if (companion.QuanHe is { } bond)
            Require(bond is { Diem: >= 0, NgayNoi: >= 0, NgayTuoi: >= 0, NgayTang: >= 0, NgayGiup: >= 0 } && (bond.KyNiem ?? []).Count <= NeighbourSystem.Memories
                && (bond.KyNiem ?? []).All(m => m != null && Memory.All.Contains(m.Loai) && (m.Mon == null || data.Mon.ContainsKey(m.Mon) || data.BanChoi.Nho.ContainsKey(m.Mon))), $"{where}: quan_he");
        if (companion.YDinh is not { } plan) return;
        BanDo? map = data.BanDo.Values.FirstOrDefault(m => (m.LangId, m.VungId) == (companion.Than.LangId, plan.VungId));
        Require(map != null && plan.Buoc >= 0 && plan.O is { X: >= 0, Y: >= 0 } && plan.O.X < map.KichThuoc.Cols && plan.O.Y < map.KichThuoc.Rows
            && (RuleIds.CompanionPastimes.Contains(plan.Viec) || RuleIds.CompanionWork.Contains(plan.Viec) || data.CanBang.GiayLam.ContainsKey(plan.Viec)), $"{where}: y_dinh");
    }

    private static bool IsAmount(GameData data, string item, int amount) => data.Mon.ContainsKey(item) && amount > 0;

    private static void Require([System.Diagnostics.CodeAnalysis.DoesNotReturnIf(false)] bool ok, string where)
    {
        if (!ok) throw new InvalidStateException($"Bản lưu sai ở {where}.");
    }
}
