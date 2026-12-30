namespace VeLang.Data;

/// <summary>
/// Chữ và màu tạm, mục 6.6. Tách khỏi <see cref="GameData"/> để lõi không bao giờ thấy chữ hiển thị và màu.
/// </summary>
public sealed record DisplayData(IReadOnlyDictionary<string, string> Chu, IReadOnlyDictionary<string, string> MauTam)
{
    internal const string ChuFile = "data/chu/vi.json", MauFile = "data/mau_tam.json", CanhVatFile = "data/canh_vat.json", AnhSangFile = "data/anh_sang.json";

    /// <summary>Cây cỏ làm cảnh rắc trên đất trống. Không có tệp thì không có gì để rắc.</summary>
    public IReadOnlyList<CanhVat> CanhVat { get; private init; } = [];

    /// <summary>Màu trời theo giờ và quầng đèn ban đêm. Không có tệp thì trời sáng cả ngày.</summary>
    public AnhSang? AnhSang { get; private init; }

    // Mã lỗi có chữ. KHONG_CO_GI và DANG_BAN không hiện chữ nên không có ở đây.
    private static readonly string[] ErrorCodes =
        ["KHO_DAY", "KHO_KHONG_NHAN", "CON_UOT", "CHUA_DU_CAP", "THIEU_THUC_AN", "THIEU_NGUYEN_LIEU", "HET_HAT", "SAI_MUA", "TAY_BAN", "HET_SUC", "CHUA_DOI", "TUI_DAY", "DE_QUA_DEM", "THIEU_XU", "HET_CHO_NUOI", "HET_CHO_KHO", "VUNG_KHONG_DUNG_NHA", "SAI_CHO_CAU", "NGOAI_BAN_DO", "O_KHONG_XAY_DUOC", "VUONG", "CHAN_DUONG", "THIEU_VAT_LIEU"];
    private static readonly string[] OtherTexts =
    [
        "tin.mo_dau", "tin.cung_choi", "tin.ban_dung_giup", "nhat_ky.kho_lang", "nhat_ky.kho_rieng", "nhat_ky.ban_hang", "nhat_ky.dat_nha", "nhat_ky.xong_nha", "ban_choi_noi.kho_day", "ban_choi_noi.nha_cua", "ban_choi_noi.dat_cua",
        "bang.tieu_de", "bang.hom_nay", "bang.gia_tai", "bang.nghi", "bang.dong", "hud.phim_bot", "tin.da_ghi", "hang_xom.nguoi_moi", "hang_xom.tieu_de", "hang_xom.bac.1", "hang_xom.bac.2", "hang_xom.bac.3", "hang_xom.ngay.0", "hang_xom.ngay.1", "hang_xom.ngay.2", "hang_xom.ngay.xa", "hang_xom.nho", "hang_xom.hoi_viec", "hang_xom.thoi_nho", "hang_xom.tang", "hang_xom.dua", "hang_xom.noi", "hang_xom.quay_lai", "hang_xom.nha_chua_biet", "hang_xom.dat_chua_biet", "tin.khong_ai", "bang.hang_xom", "bang.dang_giup", "bang.da_nho", "bang.chuyen.tuoi", "bang.chuyen.tang", "bang.chuyen.giup", "bang.chuyen.sang_giup", "hang_xom.chung.lan_dau", "hang_xom.chung.chao", "hang_xom.chung.nhan", "hang_xom.chung.thoi", "hang_xom.chung.qua_thich", "hang_xom.chung.qua", "hang_xom.chung.xin", "hang_xom.chung.cam_on", "hang_xom.chung.loi.DA_GIUP", "hang_xom.chung.loi.CHUA_CO_NHA", "hang_xom.chung.loi.CHUA_QUEN", "hang_xom.chung.loi.CHUA_RANH", "hang_xom.chung.loi.KHONG_THICH", "hang_xom.chung.loi.NO_CONG", "hang_xom.chung.nho.tuoi", "hang_xom.chung.nho.tang", "hang_xom.chung.nho.giup", "hang_xom.chung.nho.sang_giup", "hang_xom.chung.goi_y", "ban_choi_noi.ban", "tin.dan_ve", "tin.quang_ganh", "tin.len_cap", "tin.ban_luu_cu", "tin.tep_cu", "tin.luu_hong", "tin.luu_moi_hon", "tin.luu_loi", "tin.mua", "tin.do_cu", "tin.cong_cu", "tin.duoc_cho", "tin.thuyen", "hud.xu", "hoi.mua_ban", "thuyen.thu_mua", "thuyen.con", "thuyen.kho_het", "thuyen.ban", "thuyen.gia", "thuyen.ghi_chu", "thuyen.ngay_toi", "cho.phien", "cho.ngay_thuong", "tin.hop_cho", "tin.cho_lang", "ket.tieu_de", "ket.loi", "ket.xong", "hud.ngay", "ngay.mua_sau", "viec.gieo_moc_lai", "viec.mua_ban_cho", "hud.ngay_mua", "hud.nam", "hud.phim", "hud.phim_tay", "hud.phim_dung", "hud.ban_do",
        "hoi.ngu", "nut.ngu", "hoi.lay_hang", "hoi.choi_lai", "nut.choi_lai", "nut.thoi", "nut.nghe_tiep", "nut.dua", "nut.tang", "nut.gop", "hoi.thieu_gop", "nut.de_sau", "hoi.dat_ten", "tin.dat_ten", "tin.than_hon", "hoi.than_thiet", "nut.xong",
        "nhan_vat.tieu_de", "nhan_vat.ten", "nhan_vat.guong_mat", "nhan_vat.kieu_toc", "nhan_vat.mau_toc", "nhan_vat.mau_ao", "nhan_vat.non", "nhan_vat.non_khong", "nhan_vat.non_co",
        "nut.ngau_nhien", "nut.ve_lang", "nut.doi_dang",
        "tham.gui_lang", "tham.mo_tep", "tham.ve", "tham.hoi_qua", "tham.ghi_chu_qua", "tham.kho_rong", "tham.loai_tep", "tham.ten_tep_lang", "tham.ten_tep_qua", "tham.dang_tham", "tham.chao",
        "tin.da_gui_lang", "tin.da_goi_qua", "tin.nhan_qua", "tin.tep_hong", "tin.tep_moi_hon", "tin.tep_loi", "hud.phim_tham",
        "am.tieu_de", "am.nhac", "am.nen", "am.dong",
        "dung.kich_thuoc", "dung.so_dem", "dung.so_dem_giup", "dung.doi", "dung.cap", "dung.mo_cap_ke", "dung.mo_cap_xa", "nhan.giay", "nhan.con_cho", "nhan.sap_ve",
        "muc_tieu.gom_hang", "muc_tieu.dat_nha", "muc_tieu.cho_nha", "muc_tieu.len_cap", "muc_tieu.ho",
        "chieu_lai.nhan", "hud.xa_kho", "kho.de_danh", "kho.ghi_chu", "thuyen.de_danh",
    ];
    private static readonly string[] OtherColors =
        ["ruong_uot", "cua", "cua_so_sang", "nguoi_choi", "xe_trau", "xe_day", "thuyen", "cay_non", "bong_duoc", "bong_hong", "tam_kho", "can_cau", "phao", "chau_hoa", "hoa", "ke_ky_vat", "bang_loi_nho", "manh_giay", "khoi_bep", "day_thung",
            "leu_dam", "vach_leu", "gio_hang", "gio_hang_rong", "the_cong"];

    /// <summary>Màu của một công trình: tìm theo <c>id.hinh</c> trước, không có thì theo <c>id</c>.</summary>
    public string? BuildingColor(string id, string stage) =>
        MauTam.TryGetValue($"{id}.{stage}", out string? color) || MauTam.TryGetValue(id, out color) ? color : null;

    /// <exception cref="DataException">Thiếu tệp, thiếu khóa hoặc màu sai dạng.</exception>
    public static DisplayData Load(IReadOnlyDictionary<string, string> files, GameData data)
    {
        List<DataError> errors = [];
        var json = new JsonFiles(files, errors);
        var texts = json.Read<Dictionary<string, string>>(ChuFile);
        var colors = json.Read<Dictionary<string, string>>(MauFile);
        if (texts == null || colors == null) throw new DataException(errors);

        List<Source<CanhVat>> scenery = files.ContainsKey(CanhVatFile) ? json.ReadList<CanhVat>(CanhVatFile) : [];
        foreach (Source<CanhVat> s in scenery)
        {
            foreach (string ground in s.Def.Nen.Where(id => !data.ODat.ContainsKey(id))) errors.Add(new DataError(s.File, s.Key("nen"), $"Không có ô đất \"{ground}\"."));
            if (s.Def.Phan is not (> 0 and <= 1) || s.Def.Cum is not (> 0 and <= 1)) errors.Add(new DataError(s.File, s.Key("phan"), "phan và cum phải lớn hơn 0, không quá 1."));
        }
        AnhSang? light = files.ContainsKey(AnhSangFile) ? json.Read<AnhSang>(AnhSangFile) : null;
        if (light != null) CheckLight(light, errors);
        DisplayData display = new(texts, colors) { CanhVat = [.. scenery.Select(s => s.Def)], AnhSang = light };
        IEnumerable<string> textKeys =
        [
            .. data.CongTrinh.Keys.Select(id => $"cong_trinh.{id}"),
            .. data.CongTrinh.Keys.Where(id => data.CanBang.DungDuoc.Contains(data.ListedAs(id))).Select(id => $"mo_ta.{id}"),
            .. data.CongTrinh.Keys.Where(id => !data.CanBang.DungDuoc.Contains(data.ListedAs(id))).Concat(data.ODat.Values.Where(o => !o.Di).Select(o => o.Id)).Concat(RuleIds.Sights).Select(id => $"xem.{id}"),
            .. data.CanBang.DungDuoc.SelectMany(id => data.CongTrinh[id].ChiPhi.Keys).Distinct().Select(item => $"nguon.{item}"),
            .. data.Mon.Keys.Select(id => $"mon.{id}"),
            .. data.DanLang.Keys.Select(id => $"dan_lang.{id}"),
            .. data.DanLang.Values.SelectMany(d => (d.Loi ?? []).Select(line => $"noi.{d.Id}.{line.Id}")),
            .. data.DanLang.Values.SelectMany(d => d.NhanDoCu ?? []).Select(item => $"chuyen.{item}"),
            .. data.VatNuoi.Keys.SelectMany(id => (string[])[$"vat_nuoi.{id}", $"ten_goi.{id}"]),
            .. data.DanLang.Values.Where(d => d.Loi != null).SelectMany(d => (string[])[$"qua.{d.Id}.thich", $"qua.{d.Id}.khac", $"chao.{d.Id}", $"khach.{d.Id}"]),
            .. data.CanBang.ThanThiet.Moc == null ? [] : (string[])["tin.than.trong_hoa", "tin.than.bieu_qua", "tin.than.sang_choi", "tin.than.ky_vat", "tin.bieu", "tin.toi_sang_choi",
                .. data.DanLang.Values.Where(d => d.Loi != null).SelectMany(d => (string[])[$"ky_vat.{d.Id}", $"{RuleIds.SangChoi}.{d.Id}"])],
            .. data.DanLang.Values.Where(d => d.VeKhi != null && data.DanLang.Values.Any(host => host.DonNguoiMoi)).SelectMany(d => (string[])[$"don.{d.Id}", $"dap.{d.Id}"]),
            .. data.ThoiTiet.CacMua.SelectMany(season => (string[])[$"mua.{season}", $"tin.sang_mua.{season}"]),
            .. data.DangNguoi.GuongMat.Select(id => $"guong_mat.{id}"), .. data.DangNguoi.KieuToc.Select(id => $"kieu_toc.{id}"),
            .. data.DangNguoi.MauToc.Select(id => $"mau_toc.{id}"), .. data.DangNguoi.EveryShirt.Select(id => $"mau_ao.{id}"),
            .. data.CongTrinh.Values.Where(c => c.CheBien != null).Select(c => $"{RuleIds.LamXuong}.{c.Id}"),
            .. (data.CanBang.NangKho ?? []).Select(step => $"nang_kho.{step.Id}"),
            .. data.CapLang.Select(level => $"cap_lang.{level.Id}"),
            .. data.BanDo.Values.Select(m => $"vung.{m.VungId}").Distinct(),
            .. data.BanDo.Values.SelectMany(m => m.LoiDi).Where(way => way.MoKhi != null).Select(way => $"xem.{RuleIds.LoiDong}{way.Vung}").Distinct(),
            .. data.CanBang.GiayLam.Keys.Concat(RuleIds.AskingActions).Concat(RuleIds.FishingActions).Append(RuleIds.VuotVe).Select(id => $"viec.{id}"),
            .. data.CongCu.Keys.Select(id => $"cong_cu.{id}"),
            .. data.CongCu.Values.Where(t => !t.CoSan).Select(t => $"thieu.{t.Id}"),
            .. data.DanLang.Values.SelectMany(d => (d.Tang ?? []).Select(g => $"tang.{d.Id}.{g.CongCu}")),
            .. data.NenHoang.Values.SelectMany(n => n.Lop).Select(l => $"lop.{l.Id}"),
            .. data.BanChoi.Nguoi.Select(n => $"ban_choi.{n.Id}"),
            .. data.BanChoi.Nho.Keys.Select(wish => $"nho.{wish}"),
            .. data.TaiNguyen.Values.Select(r => r.Viec).Concat(RuleIds.CompanionWork).Concat(RuleIds.CompanionPastimes).Concat([RuleIds.CatKho, RuleIds.Phoi]).Distinct().SelectMany(id => (string[])[$"ban_choi_noi.{id}", $"dang.{id}"]),
            .. data.NgayHoi.Values.SelectMany(f => f.Ngay == null ? (string[])[$"reo.{f.Id}"] : [$"tin.truoc_hoi.{f.Id}", $"tin.ngay_hoi.{f.Id}", $"reo.{f.Id}"]),
            .. data.CanBang.DoiCong == null ? [] : (string[])[$"viec.{RuleIds.MoiCom}", RuleIds.GatChung, "tin.gat_chung", "tin.gat_xong", "tin.com_toi_nay", "tin.com_toi_mai", "loi.THIEU_COM"],
            .. data.MachChuyen.Values.SelectMany(m => m.Ky.Select((_, i) => $"mach.{m.Id}.{i + 1}").Prepend($"mach.{m.Id}")),
            .. data.MachChuyen.Values.Where(m => m.Dau != null).Select(m => $"dau.{m.Id}"),
            .. data.BanDo.Values.SelectMany(m => m.Dau).Where(d => d.Ten != null).Select(d => $"dau.{d.Ten}"),
            .. data.CanBang.DungDuoc.Where(id => data.CongTrinh[id].CapLang > 1).Select(id => $"goi.{id}"),
            .. data.DanLang.Values.Where(d => d.VeKhi is { OCung: null }).Select(d => $"nhan.{d.Id}"),
            .. data.MachChuyen.Count == 0 ? [] : (string[])["mach.moi", "mach.cho", "tin.nghe_xong_mach"],
            .. data.LoiNho.Keys.SelectMany(id => (string[])[$"loi_nho.{id}", $"giup_xong.{id}"]),
            .. data.CanBang.NhaMinh is not { } home ? [] : (string[])["loi.DA_CO_NHA", "loi.CHUA_CO_LEU", "loi.NHA_NHO", "loi.DANG_DUNG_DO", "loi.CHUA_DU_GIAN", "loi.CHUA_CO_GIAN", "loi.SAI_GIAN", "nha.tieu_de", "nha.ghi_chu", "nha.nut", "nha.da_qua", "nha.dang_o", "nha.dang_dung", "nha.da_co", "nha.len_bac_truoc", "nha.xuong", "nha.de_sau",
                .. home.Gian.Select(g => $"gian.{g.Id}")],
            .. data.CanBang.SoViec == null ? [] : (string[])["so.tieu_de", "so.dau_tien", "so.hom_nay", "so.cua_lang", "so.viec_chung", "so.loi_nho", "so.mai_co", "so.chua_co_viec_chung", "so.nghe_duoc", "so.con_thieu", "so.gop",
                "so.gop_du", "so.dong", "so.xong_het", "so.phim", "so.con_viec", "so.con_nua", "so.chua_ve", "so.sap_toi", "so.con_xa", "so.can", "so.con_can", "so.thuong", "so.than", "so.nghe_don", "tin.thi_ra", "so.mo", "so.duoc_may", "so.da_xong", "so.xu", "so.ghi_chu", "tin.xong_viec", "tin.xong_viec_thuong", "tin.xong_dau_tien", "tin.mo_viec_chung", "tin.gop_du", "tin.da_dat"],
            .. data.NhiemVu.Keys.Select(id => $"nhiem_vu.{id}"), .. data.NhiemVu.Values.Where(q => q.Chuong == 0).Select(q => $"nhiem_vu.{q.Id}.cach"), .. data.NhiemVu.Values.Where(q => q.Don != null).Select(q => $"nhiem_vu.{q.Id}.don"),
            .. data.ViecNgay.Keys.SelectMany(id => (string[])[$"viec_ngay.{id}", $"viec_ngay.{id}.noi"]),
            .. data.ViecChung.Keys.SelectMany(id => (string[])[$"viec_chung.{id}", $"viec_chung.{id}.goi", $"viec_chung.{id}.mo", $"mo_ta.{id}"]), .. data.CanBang.SoViec == null ? [] : data.CapLang.Select(level => $"cap_lang.{level.Id}.goi"),
            .. data.CanBang.SinhTon == null ? [] : (string[])["hoi.nau_an", "hoi.nau_an_cach", "bua.no_vua", "bua.no_lau", "bua.ca", "bua.con_thieu", "nut.nhan_bat", "tin.doi", "tin.an_xong", "tin.an_xong_loi", "hud.phim_an",
                .. RuleIds.MealGains.Select(gain => $"bua.{gain}")],
            .. data.MonAn.Keys.Select(id => $"mon_an.{id}"),
            .. data.DanLang.Values.Where(d => d.MoiAn != null).SelectMany(d => (string[])[$"moi_an.{d.Id}", $"moi_an.{d.Id}.xong"]),
            .. data.CanBang.LoiNho == null ? [] : (string[])["hoi.loi_nho", "hoi.chua_co_loi_nho", "hoi.loi_nho_cach_giup", "nut.giup", "loi_nho.du", "loi_nho.thieu", "tin.loi_nho"],
            .. data.NgayHoi.Values.SelectMany(f => f.Gop).SelectMany(g => (string[])[$"gop.{g.Id}", $"cam_on.{g.Id}"]),
            .. data.CanBang.LangSong == null ? [] : (string[])["gio.tieu_de", "gio.con", "gio.can", "gio.thieu", "gio.het", "buoi.nhan", "buoi.thoi", "buoi.dang", "buoi.moi", "the.dua", "the.treo",
                "tin.xong_buoi", "tin.ganh_toi", "tin.tay_nghe", "tay_nghe.bac.0", "tay_nghe.bac.1", "tay_nghe.bac.2", "so.tay_nghe", "so.the",
                .. data.DanLang.Values.SelectMany(d => (d.LoiLeu ?? []).Select(line => $"noi.{d.Id}.{line}")),
                .. data.DanLang.Values.Where(d => d.GioHang != null).SelectMany(d => (string[])[$"sang.{d.Id}.xin", $"sang.{d.Id}.cho"]),
                .. data.DanLang.Values.Where(d => d.Buoi != null).Select(d => $"buoi.{d.Id}"), .. data.DanLang.Values.Where(d => d.TraThe != null).Select(d => $"the.{d.Id}"),
                .. data.TayNghe.Keys.SelectMany(id => (string[])[$"tay_nghe.{id}", $"tay_nghe.{id}.cach"]),
                .. data.ChuyenNgay.Keys.SelectMany(id => (string[])[$"chuyen_ngay.{id}.canh", $"chuyen_ngay.{id}.ke", $"chuyen_ngay.{id}.co_mat"])],
            .. ErrorCodes.Select(code => $"loi.{code}"),
            .. data.Thuyen.Han == null ? [] : (string[])["thuyen.con_mua", "thuyen.qua_han"],
            .. !data.VatNuoi.Values.Any(a => a.Ap != null) && !data.CongTrinh.Values.Any(c => c.NoiChuong != null) ? [] : (string[])[
                $"viec.{RuleIds.XemChuong}", "chuong.so", "chuong.con_non", "chuong.o_trung", "chuong.con_dem", "chuong.cho_cho", "chuong.ap", "chuong.nop", "chuong.noi", "chuong.noi_gia", "tin.no_con"],
            .. !data.VatNuoi.Values.Any(a => a.BanSong != null || a.BanThit != null) ? [] : (string[])["pho.ban_song", "pho.ban_thit", "pho.ban_that", "pho.du_tuoi", "tin.ban_con", "loi.HET_HAN", "loi.CON_CO_TEN"],
            .. !data.CongCu.Values.Any(t => t.Cung != null) ? [] : (string[])["loi.CUNG_HONG", "chuong.con_phat", "pho.sua_cung", "tin.cung_hong_tre", "tin.cung_hong_xu"],
            .. data.DanLang.Values.Where(d => d.ViecVat?.Any(c => c.Gan == RuleIds.GanNguoi) == true || d.Lich.Any(l => l.Lam == RuleIds.TuHop)).Select(d => $"{RuleIds.TanGau}.{d.Id}"),
            .. OtherTexts,
        ];
        foreach (string key in textKeys)
            if (string.IsNullOrWhiteSpace(texts.GetValueOrDefault(key))) errors.Add(new DataError(ChuFile, key, "Thiếu chữ."));
        foreach (MachChuyen thread in data.MachChuyen.Values)
            foreach ((int i, KyChuyen part) in thread.Ky.Index())
                if (texts.TryGetValue($"mach.{thread.Id}.{i + 1}", out string? told) && told.Split('|').Length != part.Noi.Count)
                    errors.Add(new DataError(ChuFile, $"mach.{thread.Id}.{i + 1}", $"Phải có đúng {part.Noi.Count} câu, mỗi người trong noi một câu."));

        IEnumerable<string> colorKeys =
        [
            .. data.ODat.Keys, .. data.TaiNguyen.Keys, .. data.VatNuoi.Keys, .. data.DanLang.Keys,
            .. data.Mon.Keys.Select(id => $"mon.{id}"),
            .. data.NenHoang.Values.SelectMany(n => n.Lop).Select(l => $"lop.{l.Id}"),
            .. data.NgayHoi.Values.SelectMany(f => f.Bay).Select(d => $"hoi.{d.Hinh}"),
            .. data.BanChoi.Nguoi.SelectMany(n => (string[])[$"ban_choi.{n.Id}", $"ban_choi.{n.Id}.toc"]),
            .. data.DangNguoi.MauToc.Select(id => $"mau_toc.{id}"), .. data.DangNguoi.EveryShirt.Select(id => $"mau_ao.{id}"),
            .. OtherColors,
        ];
        foreach (string key in colorKeys)
            if (!colors.ContainsKey(key)) errors.Add(new DataError(MauFile, key, "Thiếu màu."));
        foreach (CongTrinh c in data.CongTrinh.Values)
            foreach (string stage in c.Hinh)
                if (display.BuildingColor(c.Id, stage) == null) errors.Add(new DataError(MauFile, $"{c.Id}.{stage}", "Thiếu màu."));
        foreach ((string key, string color) in colors)
            if (!IsColor(color))
                errors.Add(new DataError(MauFile, key, $"Màu \"{color}\" phải có dạng #RRGGBB."));

        if (errors.Count > 0) throw new DataException(errors);
        return display;
    }

    private static bool IsColor(string color) => color.Length == 7 && color[0] == '#' && color.Skip(1).All(char.IsAsciiHexDigit);

    private static void CheckLight(AnhSang light, List<DataError> errors)
    {
        if (light.MauTheoGio.Count == 0) errors.Add(new DataError(AnhSangFile, "mau_theo_gio", "Phải có ít nhất một mốc giờ."));
        foreach ((int i, MauTroi sky) in light.MauTheoGio.Index())
        {
            if (!IsColor(sky.Mau)) errors.Add(new DataError(AnhSangFile, $"mau_theo_gio[{i}].mau", $"Màu \"{sky.Mau}\" phải có dạng #RRGGBB."));
            if (i > 0 && sky.Tu <= light.MauTheoGio[i - 1].Tu) errors.Add(new DataError(AnhSangFile, $"mau_theo_gio[{i}].tu", "Các mốc phải xếp theo giờ tăng dần."));
        }
        if (!IsColor(light.Den)) errors.Add(new DataError(AnhSangFile, "den", $"Màu \"{light.Den}\" phải có dạng #RRGGBB."));
        if (light.Quang is not { Nha: > 0, TuHop: > 0, Hoi: > 0, NguoiChoi: > 0 }) errors.Add(new DataError(AnhSangFile, "quang", "Bán kính quầng sáng phải lớn hơn 0."));
    }
}

/// <summary>Màu trời theo giờ, mục 4.3 của ART_UI_SPEC.md. Mọi thứ trên bản đồ nhân với màu này, chỗ có đèn thì ngả về màu đèn.</summary>
/// <param name="MauTheoGio">Các mốc xếp theo giờ. Giữa hai mốc thì chuyển dần, trước mốc đầu và sau mốc cuối thì giữ nguyên.</param>
/// <param name="Quang">Bán kính các quầng sáng, tính bằng ô.</param>
public sealed record AnhSang(IReadOnlyList<MauTroi> MauTheoGio, string Den, QuangSang Quang)
{
    /// <summary>Hai mốc kẹp giờ này, và đã đi được mấy phần từ mốc trước sang mốc sau.</summary>
    /// <param name="minutes">Số phút từ nửa đêm, có phần lẻ để màu đổi mượt.</param>
    public (string From, string To, double Part) At(double minutes)
    {
        int next = MauTheoGio.Index().FirstOrDefault(m => m.Item.Tu.Minutes > minutes, (MauTheoGio.Count, null!)).Index;
        if (next == 0) return (MauTheoGio[0].Mau, MauTheoGio[0].Mau, 0);
        MauTroi from = MauTheoGio[next - 1];
        if (next == MauTheoGio.Count) return (from.Mau, from.Mau, 0);
        MauTroi to = MauTheoGio[next];
        return (from.Mau, to.Mau, (minutes - from.Tu.Minutes) / (to.Tu.Minutes - from.Tu.Minutes));
    }
}

/// <summary>Từ giờ này trời có màu này.</summary>
public sealed record MauTroi(ClockTime Tu, string Mau);

/// <param name="Nha">Trước cửa nhà có người ở.</param>
/// <param name="TuHop">Quán nước, nơi tối cả làng ra ngồi.</param>
/// <param name="Hoi">Đèn của ngày hội.</param>
/// <param name="NguoiChoi">Quanh người chơi, để tối vẫn làm việc được.</param>
public sealed record QuangSang(double Nha, double TuHop, double Hoi, double NguoiChoi);

/// <summary>Một thứ cây cỏ chỉ để nhìn, hình là <c>canh.id.png</c>. Không chặn đường, không lấy được.</summary>
/// <param name="Nen">Mọc trên những nền này.</param>
/// <param name="Phan">Phần số ô có nó, từ 0 tới 1, tính trong những đám có mọc.</param>
/// <param name="Cum">Phần diện tích có đám. 1 là mọc đều khắp nơi.</param>
/// <param name="GanNuoc">Chỉ mọc sát mép nước.</param>
public sealed record CanhVat(string Id, IReadOnlyList<string> Nen, double Phan, double Cum = 1, bool GanNuoc = false)
{
    /// <summary>Khóa hình, ghép sẵn vì mỗi khung hình hỏi cả nghìn lần.</summary>
    public string Key { get; } = "canh." + Id;
}
