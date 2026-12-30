namespace VeLang.Data;

/// <summary>Kiểm chéo theo mục 6.1 của MILESTONE_1_PLAN.md.</summary>
internal sealed class GameDataValidator(GameData data, DataSources sources, List<DataError> errors)
{
    /// <summary>Các ô đi tới được từ lối vào của từng bản đồ đúng kích thước, để kiểm lối đi giữa hai vùng.</summary>
    private readonly Dictionary<BanDo, IReadOnlyDictionary<Tile, int>> _reached = new(ReferenceEqualityComparer.Instance);

    public void Run()
    {
        CheckCanBang();
        CheckThoiTiet();
        CheckThuyen();
        CheckMon();
        CheckCongCu();
        CheckSan();
        CheckCa();
        CheckCapLang();
        CheckBanChoi();
        CheckDangNguoi();
        CheckPhoCho();
        foreach (TayNghe skill in data.TayNghe.Values)
            Check(skill.Viec.Count > 0 && skill.Bac.Count > 0 && skill.Bac.SequenceEqual(skill.Bac.Order()) && skill.Giam * skill.Bac.Count < 1, GameData.TayNgheFile, skill.Id, "Phải có việc, bậc tăng dần và còn lại hơn 0 phần.");
        foreach (ChuyenNgay story in data.ChuyenNgay.Values)
        {
            foreach (string person in story.Nguoi.Append(story.Cho)) Exists(data.DanLang, person, GameData.ChuyenNgayFile, story.Id, "dân làng");
            Check(story.Tu < story.Den && data.DanLang.GetValueOrDefault(story.Cho)?.GioHang != null, GameData.ChuyenNgayFile, story.Id, "Giờ phải trước sau, và người ở chỗ có chuyện phải có giỏ hàng.");
            if (story.CongTrinh is { } built) Exists(data.CongTrinh, built, GameData.ChuyenNgayFile, story.Id, "công trình");
        }
        CheckSymbols();
        foreach (Source<ODat> s in sources.ODat)
            foreach ((string season, string other) in s.Def.TheoMua ?? new Dictionary<string, string>())
            {
            if (s.Def.Tren is { } below && Exists(data.ODat, below, s.File, s.Key("tren"), "ô đất"))
                Check(data.ODat[below].Tren == null, s.File, s.Key("tren"), "Không chồng quá hai nền.");
                string key = s.Key($"theo_mua.{season}");
                OneOf(RuleIds.Seasons, season, s.File, key, "mùa");
                if (Exists(data.ODat, other, s.File, key, "ô đất"))
                    Check(data.ODat[other] with { KyHieu = s.Def.KyHieu, Id = s.Def.Id, Ngap = s.Def.Ngap, TheoMua = s.Def.TheoMua } == s.Def, s.File, key, "Hai nền chỉ được khác nhau ở ngap, không thì sang mùa có người bị kẹt.");
            }
        foreach (Source<TaiNguyen> s in sources.TaiNguyen)
        {
            Exists(data.CanBang.GiayLam, s.Def.Viec, s.File, s.Key("viec"), "việc trong giay_lam");
            Amounts(s.Def.Ra, s.File, s.Key("ra"));
            Exists(data.ODat, s.Def.Nen, s.File, s.Key("nen"), "ô đất");
            if (s.Def.MocLai is { } again) Check(again.SoDem > 0 != again.SauMua, s.File, s.Key("moc_lai"), "Phải có đúng một trong hai: so_dem lớn hơn 0, hoặc sau_mua.");
            if (s.Def.MocLai?.Phan is { } share) Check(share is > 0 and < 1 && s.Def is { Di: true, MocLai.SoDem: 1 }, s.File, s.Key("moc_lai.phan"), "Phải lớn hơn 0 và nhỏ hơn 1, đi cùng so_dem là 1, và chỗ đó phải đi qua được.");
            if (s.Def.CanCongCu is { } tool) Exists(data.CongCu, tool, s.File, s.Key("can_cong_cu"), "công cụ");
        }
        foreach (Source<CongTrinh> s in sources.CongTrinh) CheckCongTrinh(s);
        foreach (Source<Cay> s in sources.Cay)
        {
            Check(s.Def.Mua.Count > 0, s.File, "mua", "Phải có ít nhất một mùa.");
            for (int i = 0; i < s.Def.Mua.Count; i++) OneOf(RuleIds.Seasons, s.Def.Mua[i], s.File, $"mua[{i}]", "mùa");
            Check(s.Def.Mua.Any(data.ThoiTiet.CacMua.Contains), s.File, "mua", "Phải có ít nhất một mùa đã có trong game.");
            Positive(s.Def.SoDemChin, s.File, "so_dem_chin");
            Check(s.Def.SoDemChin <= data.ThoiTiet.SoNgayMotMua, s.File, "so_dem_chin", "Dài hơn cả một mùa thì gieo không bao giờ kịp chín.");
            Check(s.Def.MocLaiSau is null || s.Def.MocLaiSau >= 1 && s.Def.MocLaiSau <= s.Def.SoDemChin, s.File, "moc_lai_sau", "Phải từ 1 tới so_dem_chin.");
            if (Exists(data.Mon, s.Def.Hat, s.File, "hat", "món")) Check(IsLight(s.Def.Hat), s.File, "hat", $"Hạt giống phải là món \"{RuleIds.DoNhe}\".");
            Check(data.ODat.Values.Any(o => o.Gieo && o.Ngap == s.Def.Ngap), s.File, "ngap", "Không có ô ruộng nào gieo được cây này.");
            Check(sources.Cay.Count(other => other.Def.Hat == s.Def.Hat) == 1, s.File, "hat", "Hai cây không được dùng chung một loại hạt.");
            Amounts(s.Def.Ra, s.File, "ra");
            IReadOnlyList<ChamCay> cares = s.Def.Cham ?? [];
            Check(cares.DistinctBy(c => c.Viec).Count() == cares.Count, s.File, "cham", "Hai việc chăm trùng tên.");
            for (int i = 0; i < cares.Count; i++)
            {
                Exists(data.CanBang.GiayLam, cares[i].Viec, s.File, $"cham[{i}].viec", "việc trong giay_lam");
                Check(!RuleIds.TimedActions.Contains(cares[i].Viec) && data.TaiNguyen.Values.All(t => t.Viec != cares[i].Viec), s.File, $"cham[{i}].viec", "Tên này đã là một việc khác.");
                Check(cares[i].TuDem >= 0 && cares[i].TuDem <= cares[i].DenDem && cares[i].DenDem < s.Def.SoDemChin, s.File, $"cham[{i}]", "Phải là một khoảng đêm trước khi cây chín.");
                Amounts(cares[i].Them, s.File, $"cham[{i}].them");
                if (cares[i].CanVat is { } animal) Exists(data.VatNuoi, animal, s.File, $"cham[{i}].can_vat", "vật nuôi");
            }
        }
        foreach (Source<VatNuoi> s in sources.VatNuoi)
        {
            if (Exists(data.CongTrinh, s.Def.Chuong, s.File, "chuong", "công trình"))
                Check(data.CongTrinh[s.Def.Chuong].Nuoi?.ContainsKey(s.Def.Id) == true, s.File, "chuong",
                    $"\"{s.Def.Chuong}\" không nuôi \"{s.Def.Id}\".");
            Amounts(s.Def.An, s.File, "an");
            for (int i = 0; i < s.Def.AnThay?.Count; i++) Amounts(s.Def.AnThay[i], s.File, $"an_thay[{i}]");
            Check(s.Def.Foods().All(food => food.Count > 0 && food.Keys.All(item => !IsLight(item) && !IsWet(item))), s.File, "an", "Thức ăn lấy từ kho nên phải là món kho nhận.");
            Check(s.Def.CayThem >= 0, s.File, "cay_them", "Không được âm.");
            Amounts(s.Def.Ra, s.File, "ra");
            Positive(s.Def.AnChung, s.File, "an_chung");
            Check(s.Def.NgayNon >= 0 && s.Def.TuoiGiong >= 0 && s.Def.HanSong >= 0 && s.Def.HanThit >= 0, s.File, "tuoi_giong", "Không được âm.");
            if (s.Def.Ap is { } nest)
            {
                Exists(data.Mon, nest.Mon, s.File, "ap.mon", "món");
                Check(nest is { So: > 0, Dem: > 0, Con: > 0 }, s.File, "ap", "Số trứng, số đêm và số con phải lớn hơn 0.");
            }
            Check(s.Def.De is null or { NgayAn: > 0, Con: > 0, Me: > 0 }, s.File, "de", "Số ngày, số con và số mẹ phải lớn hơn 0.");
        }
        foreach (Source<NenHoang> s in sources.NenHoang) CheckNenHoang(s);
        foreach (Source<DanLang> s in sources.DanLang) CheckDanLang(s);
        CheckNgayHoi();
        CheckLoiNho();
        CheckMachChuyen();
        CheckSoViec();
        CheckSinhTon();
        CheckNhaMinh();
        Check(sources.BanDo.Count > 0, GameData.BanDoFolder, "", "Phải có ít nhất một bản đồ.");
        Check(data.BanDo.Values.Any(data.HasBed), GameData.BanDoFolder, "",
            "Phải có một bản đồ đặt sẵn công trình có cho_ngu, để ván mới bắt đầu ở đó.");
        foreach (IGrouping<(string, string), Source<BanDo>> same in sources.BanDo.GroupBy(s => (s.Def.LangId, s.Def.VungId)))
            foreach (Source<BanDo> s in same.Skip(1)) Fail(s.File, "vung_id", $"Vùng \"{s.Def.VungId}\" của làng này đã có bản đồ khác.");
        foreach (Source<BanDo> s in sources.BanDo) CheckBanDo(s);
        foreach (Source<BanDo> s in sources.BanDo) CheckLoiDi(s);
    }

    private void CheckBanChoi()
    {
        const string file = GameData.BanChoiFile;
        BanChoi b = data.BanChoi;
        Check(b.ChuaLai is >= 0 and <= 1, file, "chua_lai", "Phải từ 0 tới 1.");
        Check(b.DuTru >= 0, file, "du_tru", "Không được âm.");
        Check(b.ChuaXu >= 0, file, "chua_xu", "Không được âm.");
        Check(b.DuTruRieng >= 0, file, "du_tru_rieng", "Không được âm.");
        Amounts(b.GiuKho, file, "giu_kho");
        Amounts(b.KhoDau, file, "kho_dau");
        Positive(b.CongMoiNac, file, "cong_moi_nac");
        Check(b.DuXu >= 0, file, "du_xu", "Không được âm.");
        foreach (string action in RuleIds.TimedActions.Concat(data.TaiNguyen.Values.Select(t => t.Viec)).Append(RuleIds.PhuDung).Distinct())
            Check(b.GiayLam.GetValueOrDefault(action) > 0, file, $"giay_lam.{action}", "Phải có và lớn hơn 0.");
        Positive(b.GiayMocLai, file, "giay_moc_lai");
        foreach (string item in b.BanDau.Keys)
            Check(data.Mon.TryGetValue(item, out Mon? light) && light.Loai == RuleIds.DoNhe, file, $"ban_dau.{item}", "Phải là một món đồ nhẹ.");
        for (int i = 0; i < b.DuDinh.Count; i++) OneOf([.. data.CanBang.DungDuoc], b.DuDinh[i], file, $"du_dinh[{i}]", "công trình");
        for (int i = 0; i < b.Dat.Count; i++)
        {
            string key = $"dat[{i}]";
            ManhDat plot = b.Dat[i];
            Check(new TileSize(plot.Ruong.KichThuoc.Cols, plot.Ruong.KichThuoc.Rows).TilesFrom(plot.Ruong.O).Append(plot.Kho).All(plot.Khu.Contains), file, key, "Ruộng và kho phải nằm trong mảnh đất.");
            string[] fit = [.. data.CanBang.DungDuoc.Where(id => data.CongTrinh.GetValueOrDefault(id) is { Kho: null })];   // hàng riêng không vào kho
            for (int j = 0; j < plot.Dung.Count; j++) OneOf(fit, plot.Dung[j].Loai, file, $"{key}.dung[{j}].loai", "công trình");
        }
        for (int i = 0; i < b.CongCu.Count; i++) Exists(data.CongCu, b.CongCu[i], file, $"cong_cu[{i}]", "công cụ");
        Check(b.TranhNguoiChoi >= 0, file, "tranh_nguoi_choi", "Không được âm.");
        Positive(b.GiayKet, file, "giay_ket");
        string[] activities = [.. data.TaiNguyen.Values.Select(t => t.Viec), .. RuleIds.CompanionWork, .. RuleIds.CompanionPastimes];
        foreach ((string wish, IReadOnlyList<string> work) in b.Nho)
            for (int i = 0; i < work.Count; i++) OneOf(activities, work[i], file, $"nho.{wish}[{i}]", "việc");
        Check(b.SoNguoi >= 1 && b.SoNguoi <= b.Nguoi.Count && b.Nguoi.Take(b.SoNguoi).All(p => p.Dat != null), file, "so_nguoi", "Phải từ 1 tới số người, và những người đầu ấy đều có đất.");
        Check(b.Quen.Muc is [> 0, _] && b.Quen.Muc[0] < b.Quen.Muc[1], file, "quen.muc", "Phải là hai số tăng dần.");
        Positive(b.Quen.GioGiup, file, "quen.gio_giup");
        Positive(b.Quen.XinNhieuNhat, file, "quen.xin_nhieu_nhat");
        for (int i = 0; i < b.Nguoi.Count; i++)
        {
            NguoiBanChoi p = b.Nguoi[i];
            string key = $"nguoi[{i}]";
            Check(p.CanQuen is >= 0 and <= 3 && p.ChoNo >= 1, file, $"{key}.can_quen", "can_quen từ 0 tới 3, cho_no ít nhất 1.");
            Check(p.Ranh == null || p.Ranh is [_, _] && p.Ranh[0] < p.Ranh[1], file, $"{key}.ranh", "Phải là hai giờ, giờ sau muộn hơn.");
            foreach (string wish in p.KhongNhan ?? []) OneOf([.. b.Nho.Keys], wish, file, $"{key}.khong_nhan", "lời nhờ");
            foreach (string item in p.Qua ?? []) Exists(data.Mon, item, file, $"{key}.qua", "món");
            Check(b.Nguoi.Count(other => other.Id == p.Id) == 1, file, $"{key}.id", $"Id \"{p.Id}\" bị trùng.");
            Check(p.Dat == null || p.Dat >= 1 && p.Dat <= b.Dat.Count && b.Nguoi.Count(other => other.Dat == p.Dat) == 1, file, $"{key}.dat", $"Phải từ 1 tới {b.Dat.Count}, mỗi người một mảnh.");
            Check(p.GiayNghi is [>= 0, _] && p.GiayNghi[0] <= p.GiayNghi[1], file, $"{key}.giay_nghi", "Phải là hai số giây, số sau không nhỏ hơn số trước.");
            Check(p.Thich.Count > 0, file, $"{key}.thich", "Phải có ít nhất một thứ.");
            foreach ((string activity, double weight) in p.Thich)
            {
                OneOf(activities, activity, file, $"{key}.thich.{activity}", "việc");
                Positive(weight, file, $"{key}.thich.{activity}");
            }
        }
    }

    private void CheckPhoCho()
    {
        if (data.PhoCho is not { } town) return;
        const string file = GameData.PhoChoFile;
        BanDo[] maps = [.. data.BanDo.Values.Where(m => m.VungId == town.Vung)];
        Check(maps.Length > 0, file, "vung", $"Không có vùng \"{town.Vung}\".");
        foreach (NguoiPho p in town.Nguoi)
        {
            Check(p.Tu < p.Den, file, p.Id, "Giờ phải trước sau.");
            foreach (string item in p.Thich.Concat(p.Can?.Keys ?? []))
                Check(data.Mon.ContainsKey(item), file, p.Id, $"Không có món \"{item}\".");
            Check(p.Can?.Keys.All(k => p.Tra?.ContainsKey(k) == true) != false, file, p.Id, "Món đang cần phải có giá trả.");
        }
        foreach (MonLa thing in town.HangLa.Mon)
            Check(data.CongTrinh.TryGetValue(thing.Id, out CongTrinh? c) && c.TrongNha && thing.Gia > 0, file, "hang_la", $"\"{thing.Id}\" phải là đồ trong nhà, giá lớn hơn 0.");
        Check(town.HangLa.MoiPhien > 0 && town.HangLa.Mon.Count >= 2 * town.HangLa.MoiPhien, file, "hang_la", "Phải đủ món để hai phiên liền không lặp.");
        foreach ((string season, IReadOnlyList<string> items) in town.HangHiem.Mon)
            Check(items.Count >= 2 * town.HangHiem.SoMon && items.All(data.Thuyen.ThuMua.ContainsKey), file, $"hang_hiem.{season}", "Cần đủ món, và món nào thuyền cũng mua.");
        Check(town.Ren.CongCu.All(data.CongCu.ContainsKey) && town.Ren.Gia.Count > 0 && town.Ren.Giam is > 0 and < 0.5, file, "ren", "Công cụ, giá hoặc mức giảm sai.");
        Check(data.CongCu.ContainsKey(town.May.AoBong), file, "may", "Không có công cụ áo bông.");
        Check(data.MonAn.ContainsKey(town.An.Mon) && town.An.Gia > 0, file, "an", "Không có món ăn này.");
        Check(town.Sap.Mon.Keys.All(data.Mon.ContainsKey), file, "sap", "Sạp bán món lạ.");
        foreach ((string seed, HangSap goods) in town.Giong ?? new Dictionary<string, HangSap>())
            Check(data.CropFrom(seed) != null && goods is { So: > 0, Gia: > 0 }, file, $"giong.{seed}", "Phải là hạt của một loại cây, số và giá lớn hơn 0.");
    }

    private void CheckDangNguoi()
    {
        const string file = GameData.DangNguoiFile;
        DangNguoi d = data.DangNguoi;
        Check(!string.IsNullOrWhiteSpace(d.Ten) && d.Ten.Length <= d.TenDaiNhat, file, "ten", "Phải có, và không dài hơn ten_dai_nhat.");
        foreach ((string key, IReadOnlyList<string> options) in ((string, IReadOnlyList<string>)[])[("guong_mat", d.GuongMat), ("kieu_toc", d.KieuToc), ("mau_toc", d.MauToc), ("mau_ao", d.MauAo)])
            Check(options.Count > 0 && options.Distinct().Count() == options.Count, file, key, "Phải có ít nhất một lựa chọn, không trùng nhau.");
    }

    private void CheckCanBang()
    {
        const string file = GameData.CanBangFile;
        CanBang c = data.CanBang;
        Positive(c.BuocMoiGiay, file, "buoc_moi_giay");
        Positive(c.BuocMoiPhutGame, file, "buoc_moi_phut_game");
        Check(c.GioDay < c.GioDung, file, "gio_dung", "Phải sau gio_day.");
        Check(c.GioDay <= c.GioLenDen && c.GioLenDen <= c.GioDung, file, "gio_len_den", "Phải nằm giữa gio_day và gio_dung.");
        Check(c.GioDay <= c.GioKhoiBep.From && c.GioKhoiBep.From < c.GioKhoiBep.To && c.GioKhoiBep.To <= c.GioDung, file, "gio_khoi_bep", "Giờ sau phải muộn hơn giờ trước, và cả hai nằm giữa gio_day và gio_dung.");
        Check(c.GioDay <= c.SangTham.GioDen && c.SangTham.GioDen < c.GioDung, file, "sang_tham.gio_den", "Phải nằm giữa gio_day và gio_dung.");
        Positive(c.SangTham.QuaNhieuNhat, file, "sang_tham.qua_nhieu_nhat");
        Positive(c.NguoiChoi.TocDo, file, "nguoi_choi.toc_do");
        Positive(c.NguoiChoi.SucGanh, file, "nguoi_choi.suc_ganh");
        Box box = c.NguoiChoi.HopChan;
        Check(box is { Width: > 0 and < 1, Height: > 0 and < 1 }, file, "nguoi_choi.hop_chan",
            "Mỗi cạnh phải lớn hơn 0 và nhỏ hơn 1 ô, để đi lọt khe rộng 1 ô.");
        Positive(c.DanLang.TocDo, file, "dan_lang.toc_do");
        Positive(c.DanLang.SucGanh, file, "dan_lang.suc_ganh");
        Positive(c.DanLang.BuocTimViec, file, "dan_lang.buoc_tim_viec");
        Positive(c.DanLang.GiayDonNguoi, file, "dan_lang.giay_don_nguoi");
        Positive(c.DanLang.GiayLamRuong, file, "dan_lang.giay_lam_ruong");
        Check(c.BanKinhGopDong >= 0, file, "ban_kinh_gop_dong", "Không được âm.");
        Check(c.BacDong.Count > 0 && c.BacDong[0] > 0 && c.BacDong.Zip(c.BacDong.Skip(1)).All(p => p.First < p.Second),
            file, "bac_dong", "Phải là các số dương tăng dần.");

        string[] hunting = c.San == null ? [] : [RuleIds.DatBay, RuleIds.GoBay, RuleIds.GiuongCung];
        foreach (string action in RuleIds.TimedActions.Concat(hunting))
            Check(c.GiayLam.ContainsKey(action), file, $"giay_lam.{action}", "Thiếu số giây của việc này.");
        foreach ((string action, double seconds) in c.GiayLam)
        {
            Check(RuleIds.TimedActions.Contains(action) || hunting.Contains(action) || data.TaiNguyen.Values.Any(t => t.Viec == action) || data.AllCare.Any(care => care.Viec == action),
                file, $"giay_lam.{action}", "Không có việc nào tên như vậy.");
            Positive(seconds, file, $"giay_lam.{action}");
        }
        foreach ((string action, string tool) in c.CanCongCu)
        {
            Check(RuleIds.TimedActions.Contains(action) || hunting.Contains(action) || action == RuleIds.CauCa || data.AllCare.Any(care => care.Viec == action), file, $"can_cong_cu.{action}", "Không có việc nào tên như vậy; việc trên tài nguyên thì ghi ở tài nguyên.");
            Exists(data.CongCu, tool, file, $"can_cong_cu.{action}", "công cụ");
        }
        Check(c.CauCa.GiayCho is [> 0, _] && c.CauCa.GiayCho[0] <= c.CauCa.GiayCho[1], file, "cau_ca.giay_cho", "Phải là hai số giây lớn hơn 0, số nhỏ trước.");
        Positive(c.CauCa.GiayCan, file, "cau_ca.giay_can");
        if (c.CauCa.Bong is { } shadow)
        {
            Check(shadow.OMoiBong > 0 && shadow.ItNhat >= 0 && shadow.GioOLai > 0 && shadow.TamNgang >= 0, file, "cau_ca.bong", "Số ô mỗi bóng và số giờ ở lại phải lớn hơn 0.");
            Check(shadow.GiayCan is [> 0, _] && shadow.GiayCan[0] <= shadow.GiayCan[1], file, "cau_ca.bong.giay_can", "Phải là hai số giây lớn hơn 0, số nhỏ trước.");
        }
        if (c.CauCa.Keo is { } fight)
            Check(fight.NhipVua > 0 && fight.NhipTo > 0 && fight.GiayGianh > 0 && fight.GiayBot > 0 && fight.GiayDo > 0 && fight.LoBot > 0
                && fight.GiayVung is [> 0, _] && fight.GiayVung[0] <= fight.GiayVung[1], file, "cau_ca.keo", "Số nhịp và số giây phải lớn hơn 0.");
        ChiSoThanThiet bond = c.ThanThiet;
        Check(bond.DiemKhac > 0 && bond.DiemThich >= bond.DiemKhac, file, "than_thiet.diem_thich", "Món nào cũng phải được điểm, và món thích không ít hơn món khác.");
        Check(bond.Muc.Count > 0 && bond.Muc[0] > 0 && bond.Muc.Zip(bond.Muc.Skip(1)).All(p => p.First < p.Second), file, "than_thiet.muc", "Phải là các số dương tăng dần.");
        Positive(bond.TamThichGan, file, "than_thiet.tam_thich_gan");
        if (bond.Moc is { } marks)
        {
            Check(new[] { marks.TrongHoa, marks.BieuQua, marks.SangChoi, marks.KyVat }.All(level => level >= 1 && level <= bond.Muc.Count), file, "than_thiet.moc", $"Mức phải từ 1 tới {bond.Muc.Count}.");
            Positive(marks.CachNgay, file, "than_thiet.moc.cach_ngay");
        }
        Positive(c.Tui.SoLoai, file, "tui.so_loai");
        Positive(c.Tui.MoiLoai, file, "tui.moi_loai");
        Amounts(c.BanDau, file, "ban_dau");
        Check(c.BanDau.Count <= c.Tui.SoLoai, file, "ban_dau", $"Túi chỉ có {c.Tui.SoLoai} ô.");
        foreach ((string item, int amount) in c.BanDau.Where(g => data.Mon.ContainsKey(g.Key)))
            Check(IsLight(item) && amount <= c.Tui.MoiLoai, file, $"ban_dau.{item}", $"Phải là món \"{RuleIds.DoNhe}\", tối đa {c.Tui.MoiLoai}.");
        Amounts(c.GiuLai, file, "giu_lai");
        if (c.PhanBon is { } dung) Check(IsLight(dung) && data.CropFrom(dung) == null, file, "phan_bon", $"Phải là món \"{RuleIds.DoNhe}\", không phải hạt giống.");
        IReadOnlyList<BacKho> steps = c.NangKho ?? [];
        for (int i = 0; i < steps.Count; i++)
        {
            Check(steps[i].Can.Count > 0 && steps[i].Can.All(n => n.Value > 0 && (c.DungDuoc.Contains(n.Key) || data.Thuyen.BanVatNuoi.ContainsKey(n.Key))), file, $"nang_kho[{i}].can", "Phải là công trình dựng được hoặc con vật mua được, số lượng lớn hơn 0.");
            Check(steps[i].HeSo >= (i == 0 ? 1 : steps[i - 1].HeSo) && steps[i].Tam >= (i == 0 ? 0 : steps[i - 1].Tam) && steps[i].SucGanh >= (i == 0 ? c.DanLang.SucGanh : steps[i - 1].SucGanh), file, $"nang_kho[{i}]", "Bậc sau không được kém bậc trước.");
        }
        for (int i = 0; i < c.DungDuoc.Count; i++) Exists(data.CongTrinh, c.DungDuoc[i], file, $"dung_duoc[{i}]", "công trình");
        if (c.DoiCong is { } share)
        {
            Positive(share.ItNhat, file, "doi_cong.it_nhat");
            Positive(share.ItNguoi, file, "doi_cong.it_nguoi");
            Positive(share.GiayGat, file, "doi_cong.giay_gat");
            Positive(share.Diem, file, "doi_cong.diem");
            Check(c.GioDay <= share.Tu && share.Tu < share.Den && share.Den <= c.GioDung, file, "doi_cong.tu", "Phải trước den, và cả hai nằm giữa gio_day và gio_dung.");
            Check(data.Cay.Values.Any(crop => crop.DoiCong), file, "doi_cong", "Không cây nào có doi_cong.");
            Check(share.Com.Count > 0, file, "doi_cong.com", "Phải có ít nhất một cách nấu.");
            for (int i = 0; i < share.Com.Count; i++)
            {
                Check(share.Com[i].Count > 0 && share.Com[i].Keys.All(item => !IsLight(item) && !IsWet(item)), file, $"doi_cong.com[{i}]", "Phải là món lấy được từ kho.");
                Amounts(share.Com[i], file, $"doi_cong.com[{i}]");
            }
            if (Exists(data.NgayHoi, share.Tiec, file, "doi_cong.tiec", "bữa trong ngay_hoi.json"))
                Check(data.NgayHoi[share.Tiec] is { Ngay: null } feast && share.MoiTruoc < feast.Buoi[^1].Tu, file, "doi_cong.tiec", "Phải là một bữa không theo lịch, và moi_truoc phải trước lúc tan.");
        }
        if (c.KeChuyen is { } telling)
        {
            Positive(telling.GiayMoiCau, file, "ke_chuyen.giay_moi_cau");
            Positive(telling.Tam, file, "ke_chuyen.tam");
            Positive(telling.MoCungLuc, file, "ke_chuyen.mo_cung_luc");
        }
        for (int i = 0; i < c.TamTrang?.Count; i++)
            foreach (string doing in c.TamTrang[i].Lam ?? []) OneOf(RuleIds.ScheduleActions, doing, file, $"tam_trang[{i}].lam", "việc trong lịch");
    }

    private void CheckNhaMinh()
    {
        if (data.CanBang.NhaMinh is not { } home) return;
        const string file = GameData.CanBangFile;
        Check(home.NguNho is > 0 and <= 1, file, "nha_minh.ngu_nho", "Phải lớn hơn 0 và không quá 1.");
        Check(home.Bac.Count > 0, file, "nha_minh.bac", "Phải có ít nhất một bậc.");
        for (int i = 0; i < home.Bac.Count; i++)
        {
            BacNha bac = home.Bac[i];
            if (!Exists(data.CongTrinh, bac.CongTrinh, file, $"nha_minh.bac[{i}].cong_trinh", "công trình")) continue;
            CongTrinh def = data.CongTrinh[bac.CongTrinh];
            Check(def.ChoNgu, file, $"nha_minh.bac[{i}].cong_trinh", "Bậc nhà phải có cho_ngu.");
            Check(def.KichThuoc == data.CongTrinh.GetValueOrDefault(home.Bac[0].CongTrinh)?.KichThuoc, file, $"nha_minh.bac[{i}].cong_trinh", "Mọi bậc phải cùng kích thước để lên bậc không vướng.");
            Check(bac.Ngu is > 0 and <= 1 && bac.NguMua is null or > 0 and <= 1, file, $"nha_minh.bac[{i}].ngu", "Phải lớn hơn 0 và không quá 1.");
        }
        HashSet<string> rooms = [];
        for (int i = 0; i < home.Gian.Count; i++)
        {
            GianNha room = home.Gian[i];
            Check(IsNewRoom(room), file, $"nha_minh.gian[{i}].id", "Id gian bị trùng.");
            Amounts(room.ChiPhi, file, $"nha_minh.gian[{i}].chi_phi");
            Check(room.SoDem > 0, file, $"nha_minh.gian[{i}].so_dem", "Phải lớn hơn 0.");
            Check(room.Sau == null || rooms.Contains(room.Sau), file, $"nha_minh.gian[{i}].sau", "Gian đi trước phải ghi trước gian này.");
        }

        bool IsNewRoom(GianNha room) => rooms.Add(room.Id);
    }

    private void CheckSinhTon()
    {
        const string file = GameData.CanBangFile;
        if (data.CanBang.SinhTon is not { } s)
        {
            Check(data.MonAn.Count == 0 && data.CongTrinh.Values.All(c => !c.NauAn) && data.DanLang.Values.All(d => d.MoiAn == null), file, "sinh_ton", "Có món ăn, bếp lửa hoặc người mời ăn thì phải có sinh_ton.");
            return;
        }
        Check(0 < s.Doi && s.Doi < s.BungDay && s.BungDau >= s.Doi && s.BungDau <= s.BungDay, file, "sinh_ton.doi", "Phải lớn hơn 0, nhỏ hơn bung_day, và bung_dau nằm giữa hai số ấy.");
        Check(s.QuaDem >= 0, file, "sinh_ton.qua_dem", "Không được âm.");
        foreach ((string key, double value) in ((string, double)[])[("doi_di", s.DoiDi), ("hoi_khi_lam", s.HoiKhiLam), ("hoi_kem", s.HoiKem), ("ngu_doi", s.NguDoi)])
            Check(value is > 0 and <= 1, file, $"sinh_ton.{key}", "Phải lớn hơn 0 và không quá 1: đói, mệt chỉ làm chậm lại chứ không bao giờ làm kẹt.");
        Check(s.DoiLam >= 1, file, "sinh_ton.doi_lam", "Đói thì làm lâu hơn, nên phải từ 1.");
        Check(s.HoiBenBep >= 1, file, "sinh_ton.hoi_ben_bep", "Phải từ 1.");
        Positive(s.SucDay, file, "sinh_ton.suc_day");
        Positive(s.HoiMoiGio, file, "sinh_ton.hoi_moi_gio");
        Positive(s.TamBep, file, "sinh_ton.tam_bep");
        for (int i = 0; i < s.MuaRet.Count; i++) OneOf(RuleIds.Seasons, s.MuaRet[i], file, $"sinh_ton.mua_ret[{i}]", "mùa");
        double dearest = data.MonAn.Values.Select(d => d.LoiThe).Where(g => g?.Loai == RuleIds.BenSuc).Select(g => g!.HeSo).Append(1).Max();
        foreach ((string action, double cost) in s.TonSuc)
        {
            Exists(data.CanBang.GiayLam, action, file, $"sinh_ton.ton_suc.{action}", "việc trong giay_lam");
            Check(cost > 0 && cost * dearest <= s.SucDay, file, $"sinh_ton.ton_suc.{action}", "Phải lớn hơn 0 và không quá suc_day.");
        }
        foreach ((string item, BuaAn bite) in s.AnNgay)
        {
            if (Exists(data.Mon, item, file, $"sinh_ton.an_ngay.{item}", "món")) Check(!IsLight(item) && !IsWet(item), file, $"sinh_ton.an_ngay.{item}", "Phải là món ôm trên tay được và đã ráo.");
            CheckNo(bite, file, $"sinh_ton.an_ngay.{item}");
        }
        foreach (Source<MonAn> m in sources.MonAn)
        {
            Amounts(m.Def.Vao, m.File, m.Key("vao"));
            Check(m.Def.Ca >= 0 && (m.Def.Ca > 0 || m.Def.Vao.Count > 0), m.File, m.Key("vao"), "Phải nấu bằng ít nhất một thứ.");
            Check(m.Def.Vao.Keys.All(item => !IsLight(item) && !IsWet(item)), m.File, m.Key("vao"), "Nguyên liệu lấy từ kho nên phải là món kho nhận.");
            Check(!data.Mon.ContainsKey(m.Def.Id) && !data.DanLang.ContainsKey(m.Def.Id), m.File, m.Key("id"), "Trùng id của một món hàng hoặc một người.");
            CheckNo(m.Def, m.File, m.Key("no"));
            if (m.Def.LoiThe is not { } gain) continue;
            OneOf(RuleIds.MealGains, gain.Loai, m.File, m.Key("loi_the.loai"), "lợi thế");
            Check(gain.Phut > 0 && (gain.Loai == RuleIds.BenSuc ? gain.HeSo is > 0 and < 1 : gain.HeSo > 1), m.File, m.Key("loi_the"), "phut phải lớn hơn 0; he_so của ben_suc phải nhỏ hơn 1, của hai loại kia phải lớn hơn 1.");
        }
        Check(data.MonAn.Count == 0 || data.CongTrinh.Values.Any(c => c is { NauAn: true, Cua: not null }), GameData.MonAnFile, "", "Có món ăn mà không có bếp lửa nào để nấu.");
        foreach (Source<DanLang> d in sources.DanLang.Where(d => d.Def.MoiAn != null))
        {
            CheckNo(d.Def.MoiAn!, d.File, "moi_an");
            Check(d.Def.Loi != null, d.File, "moi_an", "Phải bắt chuyện được thì mới mời ăn được.");
        }
        // Không có ai mời ăn thì ván xui có thể đói mãi: vẫn chơi được, chỉ là chậm.

        void CheckNo(IMonNo food, string where, string key) => Check(food is { No: >= 0, Suc: >= 0 } && food.No + food.Suc > 0, where, key, "no và suc không được âm, và phải có ít nhất một cái lớn hơn 0.");
    }

    private void CheckThoiTiet()
    {
        const string file = GameData.ThoiTietFile;
        ThoiTiet w = data.ThoiTiet;
        Positive(w.SoNgayMotMua, file, "so_ngay_mot_mua");
        Check(w.CacMua.Count > 0 && w.CacMua.Distinct().Count() == w.CacMua.Count, file, "cac_mua", "Phải có ít nhất một mùa, không mùa nào trùng.");
        for (int i = 0; i < w.CacMua.Count; i++) OneOf(RuleIds.Seasons, w.CacMua[i], file, $"cac_mua[{i}]", "mùa");
        CheckDays(w.NgayMua, file, "ngay_mua");
    }

    private void CheckThuyen()
    {
        const string file = GameData.ThuyenFile;
        Thuyen boat = data.Thuyen;
        CheckDays(boat.NgayGhe, file, "ngay_ghe");
        Positive(boat.LoThuMua, file, "lo_thu_mua");
        Positive(boat.LoBan, file, "lo_ban");
        Positive(boat.LoBanVatLieu, file, "lo_ban_vat_lieu");
        Amounts(boat.ThuMua, file, "thu_mua");
        Amounts(boat.Ban, file, "ban");
        Amounts(boat.LoRieng ?? new Dictionary<string, int>(), file, "lo_rieng");
        foreach (string item in boat.LoRieng?.Keys ?? [])
            Check(boat.Ban.ContainsKey(item), file, $"lo_rieng.{item}", "Thuyền không bán món này.");
        foreach (string item in boat.ThuMua.Keys.Where(data.Mon.ContainsKey))
            Check(data.CongTrinh.Values.Any(c => c.Kho?.Loai.Contains(data.Mon[item].Loai) == true), file, $"thu_mua.{item}", "Hàng bán lấy từ kho, mà không kho nào nhận món này.");
        foreach (string item in boat.Ban.Keys.Where(data.Mon.ContainsKey))
            Check(!IsWet(item), file, $"ban.{item}", "Không kho nào nhận món còn ướt.");
        foreach ((string animal, int price) in boat.BanVatNuoi)
        {
            Exists(data.VatNuoi, animal, file, $"ban_vat_nuoi.{animal}", "vật nuôi");
            Positive(price, file, $"ban_vat_nuoi.{animal}");
        }
        foreach ((int i, HanMua limit) in (boat.Han ?? []).Index())
        {
            Positive(limit.So, file, $"han[{i}].so");
            foreach (string item in limit.Mon) Check(data.Mon.ContainsKey(item), file, $"han[{i}].mon", $"Không có món \"{item}\".");
        }
        Check(boat.HanMacDinh >= 0, file, "han_mac_dinh", "Không được âm.");
        Check(boat.QuaHan is null or [> 0, > 0] && (boat.QuaHan is not [var part, var whole] || part <= whole), file, "qua_han", "Phải là hai số dương, số đầu không lớn hơn số sau.");
        if (boat.NgayGhe.Values.Any(days => days.Count > 0))
            Check(data.BanDo.Values.Any(m => m.BenDo != null), file, "ngay_ghe", "Có ngày thuyền ghé thì phải có một bản đồ có ben_do.");
    }

    /// <summary>Những ngày trong mùa viết sẵn, theo từng mùa.</summary>
    private void CheckDays(IReadOnlyDictionary<string, IReadOnlyList<int>> daysOfSeasons, string file, string key)
    {
        foreach ((string season, IReadOnlyList<int> days) in daysOfSeasons)
        {
            OneOf(RuleIds.Seasons, season, file, $"{key}.{season}", "mùa");
            for (int i = 0; i < days.Count; i++)
                Check(days[i] >= 1 && days[i] <= data.ThoiTiet.SoNgayMotMua, file, $"{key}.{season}[{i}]", $"Phải từ 1 tới {data.ThoiTiet.SoNgayMotMua}.");
        }
    }

    private void CheckMon()
    {
        foreach (Source<Mon> s in sources.Mon)
            Check(s.Def.Loai is RuleIds.DoNhe or RuleIds.DoUot != data.CongTrinh.Values.Any(c => c.Kho?.Loai.Contains(s.Def.Loai) == true), s.File, s.Key("loai"),
                $"Loại \"{s.Def.Loai}\" phải có kho nhận; riêng {RuleIds.DoNhe} và {RuleIds.DoUot} thì không kho nào được nhận.");
    }

    /// <summary>Công cụ không có sẵn mà không ai tặng thì việc cần nó không bao giờ làm được.</summary>
    private void CheckCongCu()
    {
        foreach (Source<CongCu> s in sources.CongCu)
        {
            if (s.Def.Cau is { } rod)
            {
                if (rod.Mua is { } price)
                {
                    Exists(data.DanLang, price.Cua, s.File, s.Key("cau.mua.cua"), "dân làng");
                    Positive(price.Xu, s.File, s.Key("cau.mua.xu"));
                    if (price.Do is { } goods) Amounts(goods, s.File, s.Key("cau.mua.do"));
                }
                if (rod.Sua is { } mend) Amounts(mend.Do, s.File, s.Key("cau.sua.do"));
            }
            if (s.Def.Cung is { } bow)
            {
                Positive(bow.Tam, s.File, s.Key("cung.tam"));
                Positive(bow.Ben, s.File, s.Key("cung.ben"));
                Amounts(bow.Sua.Do, s.File, s.Key("cung.sua.do"));
                if (bow.Mua is { } sale)
                {
                    Check(data.PhoCho?.Nguoi.Any(p => p.Id == sale.Cua && p.Ban.Contains(RuleIds.BanCung)) == true, s.File, s.Key("cung.mua.cua"), $"Ở phố không có \"{sale.Cua}\" bán cung.");
                    Positive(sale.Xu, s.File, s.Key("cung.mua.xu"));
                }
            }
            Check(s.Def.CoSan || data.PhoCho?.May.AoBong == s.Def.Id || data.DoNghe.Values.Any(m => m.CongCu == s.Def.Id) || data.DanLang.Values.Any(d => d.Tang?.Any(g => g.CongCu == s.Def.Id) == true) || s.Def.Cau?.Mua != null || s.Def.Cung?.Mua != null, s.File, s.Key("co_san"), $"Không có sẵn thì phải làm được ở bàn, mua được hoặc có người tặng \"{s.Def.Id}\".");
        }
    }

    private void CheckCa()
    {
        foreach (Source<Ca> s in sources.Ca)
        {
            OneOf(RuleIds.FishSizes, s.Def.Co, s.File, $"{s.Def.Mon}.co", "cỡ cá");
            Check(s.Def.Nang >= 0, s.File, $"{s.Def.Mon}.nang", "Không được âm.");
            if (s.Def.Cu is { } legend)
            {
                Check(legend.Nhip > 0, s.File, $"{s.Def.Mon}.cu.nhip", "Phải lớn hơn 0.");
                Exists(data.CongCu, legend.Can, s.File, $"{s.Def.Mon}.cu.can", "công cụ");
            }
            if (s.Def.Dai is { } length) Check(length is [> 0, _] && length[0] <= length[1], s.File, $"{s.Def.Mon}.dai", "Phải là hai độ dài lớn hơn 0, số nhỏ trước.");
            Exists(data.Mon, s.Def.Mon, s.File, s.Key("mon"), "món");
            Check(data.CongTrinh.Values.Any(c => c.Kho?.Loai.Contains(data.Mon.GetValueOrDefault(s.Def.Mon)?.Loai ?? "") == true), s.File, s.Key("mon"), "Cá thì ôm tay, nên phải có kho nhận.");
            Check(s.Def.Nuoc.Count > 0, s.File, s.Key("nuoc"), "Phải có ít nhất một loại nước.");
            for (int i = 0; i < s.Def.Nuoc.Count; i++)
                Check(data.ODat.GetValueOrDefault(s.Def.Nuoc[i])?.Cau == true, s.File, s.Key($"nuoc[{i}]"), $"\"{s.Def.Nuoc[i]}\" không phải ô đất có cau.");
            Check(s.Def.Mua.Count > 0, s.File, s.Key("mua"), "Phải có ít nhất một mùa.");
            for (int i = 0; i < s.Def.Mua.Count; i++) OneOf(RuleIds.Seasons, s.Def.Mua[i], s.File, s.Key($"mua[{i}]"), "mùa");
            Check(s.Def.Gio is null or [_, _] && !(s.Def.Gio is [var from, var to] && from >= to), s.File, s.Key("gio"), "Phải là hai giờ, giờ sớm trước.");
            Positive(s.Def.HeSo, s.File, s.Key("he_so"));
        }
        if (errors.Count > 0) return;

        // Nắng hay mưa, giờ nào cũng phải có con cắn, không thì người chơi đứng chờ mãi. Ngày nắng là lúc ít loài nhất.
        IReadOnlyList<string> seasons = data.ThoiTiet.CacMua;
        foreach (Source<ODat> s in sources.ODat.Where(s => s.Def.Cau))
        {
            Check(!s.Def.Di, s.File, s.Key("cau"), "Chỗ câu thì phải là nước, không đi lên được.");
            Check(data.Ca.Count > 0, GameData.CaFile, "", $"\"{s.Def.Id}\" câu được mà chưa có loài cá nào.");
            foreach (string season in seasons)
                for (int minute = data.CanBang.GioDay.Minutes; minute <= data.CanBang.GioDung.Minutes; minute++)
                {
                    ClockTime now = new(minute);
                    if (Check(data.Ca.Any(f => f.Bites(s.Def.Id, season, now, raining: false)), GameData.CaFile, "", $"Không loài nào cắn ở \"{s.Def.Id}\" mùa \"{season}\" lúc {now}, ngày nắng.")) continue;
                    break;
                }
        }
    }

    /// <summary>Cấp sau phải lên được bằng những thứ dựng được từ cấp trước, nếu không thì làng kẹt lại mãi.</summary>
    private void CheckCapLang()
    {
        Check(data.CapLang.Count > 0, GameData.CapLangFile, "", "Phải có ít nhất một cấp.");
        for (int i = 0; i < sources.CapLang.Count; i++)
        {
            Source<CapLang> s = sources.CapLang[i];
            Check(s.Def.HoMoi >= 0, s.File, s.Key("ho_moi"), "Không được âm.");
            if (s.Def.Hinh is { } sign) Exists(data.CongTrinh, sign, s.File, s.Key("hinh"), "công trình");
            Check(i > 0 || s.Def is { HoMoi: 0, CongTrinh.Count: 0 }, s.File, s.Key("ho_moi"), "Cấp đầu tiên không được có điều kiện.");
            foreach ((string id, int amount) in s.Def.CongTrinh)
            {
                Positive(amount, s.File, s.Key($"cong_trinh.{id}"));
                if (Exists(data.CongTrinh, id, s.File, s.Key($"cong_trinh.{id}"), "công trình"))
                    Check(data.CongTrinh[id].CapLang <= i && data.CanBang.DungDuoc.Contains(id), s.File, s.Key($"cong_trinh.{id}"), "Phải dựng được từ cấp trước.");
            }
        }
    }

    private void CheckLoiNho()
    {
        const string file = GameData.LoiNhoFile;
        if (data.CanBang.LoiNho is { } rules)
        {
            Positive(rules.NhieuNhat, GameData.CanBangFile, "loi_nho.nhieu_nhat");
            Positive(rules.CachNgay, GameData.CanBangFile, "loi_nho.cach_ngay");
            Positive(rules.Diem, GameData.CanBangFile, "loi_nho.diem");
        }
        foreach (Source<LoiNho> s in sources.LoiNho)
        {
            LoiNho r = s.Def;
            if (Exists(data.DanLang, r.Nguoi, file, s.Key("nguoi"), "dân làng")) Check(data.DanLang[r.Nguoi].Loi != null, file, s.Key("nguoi"), "Phải bắt chuyện được thì mới đưa hàng được.");
            Check(r.Mon.Count > 0, file, s.Key("mon"), "Phải nhờ ít nhất một món.");
            Amounts(r.Mon, file, s.Key("mon"));
            Check(r.Mon.Keys.All(item => !data.Mon.TryGetValue(item, out Mon? def) || def.Loai != RuleIds.DoNhe), file, s.Key("mon"), "Đồ nhẹ nằm trong túi, không lấy từ kho được.");
            Amounts(r.Tra ?? new Dictionary<string, int>(), file, s.Key("tra"));
            foreach (string season in r.Mua ?? []) OneOf(data.ThoiTiet.CacMua, season, file, s.Key("mua"), "mùa đã có trong game");
            if (r.Can is { } building) Exists(data.CongTrinh, building, file, s.Key("can"), "công trình");
        }
    }

    /// <summary>Hội họp ngoài trời nên tránh ngày mưa. Buổi đầu đúng giờ sáng, buổi cuối ai cũng về nhà.</summary>
    private void CheckNgayHoi()
    {
        const string file = GameData.NgayHoiFile;
        foreach (Source<NgayHoi> s in sources.NgayHoi)
        {
            NgayHoi f = s.Def;
            if (f is { Mua: { } season, Ngay: { } day })
            {
                OneOf(data.ThoiTiet.CacMua, season, file, s.Key("mua"), "mùa đã có trong game");
                Check(day >= 1 && day <= data.ThoiTiet.SoNgayMotMua, file, s.Key("ngay"), $"Phải từ 1 tới {data.ThoiTiet.SoNgayMotMua}.");
                Check(data.ThoiTiet.NgayMua.GetValueOrDefault(season)?.Contains(day) != true, file, s.Key("ngay"), "Trùng ngày mưa.");
                Check(data.NgayHoi.Values.Count(other => (other.Mua, other.Ngay) == (f.Mua, f.Ngay)) == 1, file, s.Key("ngay"), "Một ngày chỉ có một hội.");
            }
            else Check(f is { Mua: null, Ngay: null, Gop.Count: 0, MoiNha: null } && data.CanBang.DoiCong?.Tiec == f.Id, file, s.Key("ngay"), "Không có mua và ngay thì phải là bữa cơm mới của doi_cong, không góp gì, không có quà sáng hôm sau.");
            if (Exists(data.DanLang, f.ChuTri, file, s.Key("chu_tri"), "dân làng")) Check(data.DanLang[f.ChuTri].Loi != null, file, s.Key("chu_tri"), "Người chủ trì phải bắt chuyện được.");
            for (int i = 0; i < f.Can.Count; i++) Exists(data.CongTrinh, f.Can[i], file, s.Key($"can[{i}]"), "công trình");
            NeededPlace(f.Tai, s.Key("tai"));

            Check(f.Buoi.Count > 1 && (f.Ngay == null || f.Buoi[0].Tu == data.CanBang.GioDay) && f.Buoi[^1].Kieu == RuleIds.ONha, file, s.Key("buoi"), $"Buổi đầu phải đúng gio_day ({data.CanBang.GioDay}), buổi cuối phải là {RuleIds.ONha}.");
            for (int i = 0; i < f.Buoi.Count; i++)
            {
                BuoiHoi part = f.Buoi[i];
                string key = s.Key($"buoi[{i}]");
                OneOf(RuleIds.FestivalParts, part.Kieu, file, $"{key}.kieu", "kiểu buổi hội");
                if (i > 0) Check(f.Buoi[i - 1].Tu < part.Tu, file, $"{key}.tu", "Phải xếp theo giờ tăng dần.");
                if (part.Tai is { } place) NeededPlace(place, $"{key}.tai");
                foreach (string person in (part.Rieng?.Keys ?? []).Append(part.DanDau ?? f.ChuTri)) Exists(data.DanLang, person, file, key, "dân làng");
            }

            for (int i = 0; i < f.Gop.Count; i++)
            {
                GopHoi gift = f.Gop[i];
                string key = s.Key($"gop[{i}]");
                Check(data.NgayHoi.Values.SelectMany(other => other.Gop).Count(g => g.Id == gift.Id) == 1, file, $"{key}.id", $"Id \"{gift.Id}\" bị trùng.");
                Check(gift.Xu >= 0 && (gift.Xu > 0 || gift.Mon is { Count: > 0 }), file, key, "Phải góp xu hoặc góp món.");
                Amounts(gift.Mon ?? new Dictionary<string, int>(), file, $"{key}.mon");
                Check(f.Bay.Any(d => d.Gop == gift.Id), file, key, "Góp xong phải thấy bày thêm một thứ gì đó.");
            }
            for (int i = 0; i < f.Bay.Count; i++)
            {
                DoBay thing = f.Bay[i];
                string key = s.Key($"bay[{i}]");
                if (thing.Tai is { } place) NeededPlace(place, $"{key}.tai");
                Check(thing.Gop == null || f.Gop.Any(g => g.Id == thing.Gop), file, $"{key}.gop", $"Hội này không có thứ góp \"{thing.Gop}\".");
            }
            Amounts(f.MoiNha ?? new Dictionary<string, int>(), file, s.Key("moi_nha"));

            void NeededPlace(string building, string key) => Check(f.Ngay == null ? data.CongTrinh.ContainsKey(building) : f.Can.Contains(building), file, key, $"\"{building}\" phải có trong can, không thì tới ngày chưa chắc đã có.");
        }
    }

    private void CheckSan()
    {
        ChiSoSan? hunt = data.CanBang.San;
        Check(hunt != null || data.ThuRung.Count == 0, GameData.CanBangFile, "san", "Có thú rừng thì phải có san.");
        if (hunt != null)
        {
            Check(IsLight(hunt.Bay), GameData.CanBangFile, "san.bay", "Phải là một món bỏ túi.");
            Check(hunt is { DiKhe: > 0 and <= 1, TamBan: > 0, TamChay: > 0, GioTroLai: > 0, BayNhieuNhat: > 0, VeLaiDem: > 0 }
                && hunt is { GiayMo: > 0, GiayNgoKhiNgam: > 0, GiayChuaRo: >= 0, TrungTrenVet: >= 0 and <= 1, TrungChoKhac: >= 0 and <= 1 }
                && hunt.GiayAn is [> 0, _] && hunt.GiayAn[0] <= hunt.GiayAn[1] && hunt.GiayNgo is [> 0, _] && hunt.GiayNgo[0] <= hunt.GiayNgo[1]
                && hunt.TamKhit is [>= 0, _] && hunt.TamKhit[0] < hunt.TamKhit[1] && hunt.GiayKhit is [> 0, > 0] && hunt.GiayKhit[0] >= hunt.GiayKhit[1],
                GameData.CanBangFile, "san", "Có số không hợp lệ.");
        }
        foreach (ThuRung animal in data.ThuRung.Values)
        {
            Amounts(animal.Ra, GameData.ThuRungFile, $"{animal.Id}.ra");
            Check(animal.SoCon > 0 && (animal.Cung || animal.Bay) && animal.Vet >= 0, GameData.ThuRungFile, animal.Id, "so_con phải lớn hơn 0, và phải bắn hoặc bẫy được.");
            Check(!animal.Cung || animal is { TamMat: > 0, TamTai: > 0, Gio.Count: > 0 }, GameData.ThuRungFile, animal.Id, "Bắn được thì phải có tam_mat, tam_tai, gio.");
            if (animal.Gan is { } near) Check(data.TaiNguyen.ContainsKey(near), GameData.ThuRungFile, $"{animal.Id}.gan", "Không có tài nguyên nào tên như vậy.");
        }
        foreach (DoNghe made in data.DoNghe.Values)
        {
            Amounts(made.Vao, GameData.DoNgheFile, $"{made.Id}.vao");
            Check(made.Vao.Count > 0 && made.Vao.Keys.All(item => !IsLight(item)), GameData.DoNgheFile, $"{made.Id}.vao", "Nguyên liệu lấy từ kho nên phải là món kho nhận.");
            Check(made.Mon == null != (made.CongCu == null), GameData.DoNgheFile, made.Id, "Ghi đúng một trong mon, cong_cu.");
            if (made.Mon is { } item) Check(IsLight(item), GameData.DoNgheFile, $"{made.Id}.mon", "Phải là một món bỏ túi.");
            if (made.CongCu is { } tool) Exists(data.CongCu, tool, GameData.DoNgheFile, $"{made.Id}.cong_cu", "công cụ");
        }
        foreach (CongTrinh bench in data.CongTrinh.Values)
            foreach (string made in bench.LamDo ?? [])
                Exists(data.DoNghe, made, GameData.CongTrinhFolder + bench.Id + ".json", "lam_do", "món làm ở bàn");
        foreach (BanDo map in data.BanDo.Values)
            foreach (string animal in map.Thu)
                Exists(data.ThuRung, animal, GameData.BanDoFolder + map.Id + ".json", "thu", "loài thú");
        foreach (TaiNguyen resource in data.TaiNguyen.Values)
            foreach (string season in resource.Mua ?? [])
                OneOf(RuleIds.Seasons, season, GameData.TaiNguyenFile, $"{resource.Id}.mua", "mùa");
    }

    private bool IsLight(string item) => data.Mon.GetValueOrDefault(item)?.Loai == RuleIds.DoNhe;

    private bool IsWet(string item) => data.Mon.GetValueOrDefault(item)?.Loai == RuleIds.DoUot;

    private void CheckSymbols()
    {
        HashSet<char> seen = [];
        IEnumerable<(string File, string Key, char Symbol)> symbols =
            sources.ODat.Select(s => (s.File, s.Key("ky_hieu"), s.Def.KyHieu))
                .Concat(sources.TaiNguyen.Select(s => (s.File, s.Key("ky_hieu"), s.Def.KyHieu)));
        foreach ((string file, string key, char symbol) in symbols)
            Check(seen.Add(symbol), file, key, $"Ký hiệu \"{symbol}\" bị trùng.");
    }

    private void CheckCongTrinh(Source<CongTrinh> s)
    {
        CongTrinh c = s.Def;
        Check(c.KichThuoc is { Cols: > 0, Rows: > 0 }, s.File, "kich_thuoc", "Mỗi cạnh phải lớn hơn 0.");
        Check(c.Cua is not { } door || door >= 0 && door < c.KichThuoc.Cols, s.File, "cua", $"Phải từ 0 tới nhỏ hơn số cột ({c.KichThuoc.Cols}).");
        Check(c.Cua != null || c is { Nguoi: null, ChoNgu: false, NguNho: false, Nuoi: null, Kho: null, TuHop: false } && (c.DiQua || c.CotDiQua != null || c.Rao), s.File, "cua", "Chỉ công trình đi qua được, không phải nhà, kho, chuồng hay quán, mới không cần cửa.");
        Check(!c.DiQua || c is { ChoNgu: false, Nguoi: null, Nuoi: null, Kho: null }, s.File, "di_qua", "Nhà, kho và chuồng thì không đi qua được.");
        Check(c.CotDiQua is not { } gap || gap >= 0 && gap < c.KichThuoc.Cols && c is { DiQua: false, Cua: null }, s.File, "cot_di_qua", $"Phải từ 0 tới nhỏ hơn số cột ({c.KichThuoc.Cols}), và không đi cùng di_qua hay cua.");
        Check(!c.Rao || c is { Cua: null, DiQua: false, CotDiQua: null }, s.File, "rao", "Hàng rào không đi cùng cua, di_qua hay cot_di_qua.");
        Check(c.SoDem >= 0, s.File, "so_dem", "Không được âm.");
        Check(c.Hinh.Count == c.SoDem + 1, s.File, "hinh", $"Phải có đúng so_dem + 1 = {c.SoDem + 1} phần tử, đang có {c.Hinh.Count}.");
        Check(c.CapLang >= 1 && c.CapLang <= data.CapLang.Count, s.File, "cap_lang", $"Phải từ 1 tới {data.CapLang.Count}, là số cấp trong cap_lang.json.");
        Amounts(c.ChiPhi, s.File, "chi_phi");
        if (c.Nguoi is { } people) Positive(people, s.File, "nguoi");
        foreach ((string animal, int capacity) in c.Nuoi ?? new Dictionary<string, int>())
        {
            Exists(data.VatNuoi, animal, s.File, $"nuoi.{animal}", "vật nuôi");
            Positive(capacity, s.File, $"nuoi.{animal}");
        }
        if (c.NoiChuong is { } wider)
        {
            Positive(wider.Gia, s.File, "noi_chuong.gia");
            Check(wider.Them.Values.All(n => n > 0), s.File, "noi_chuong.them", "Số con thêm phải lớn hơn 0.");
            Check(wider.Them.Keys.All(a => c.Nuoi?.ContainsKey(a) == true), s.File, "noi_chuong.them", "Chỉ nới cho con chuồng này đang nuôi.");
        }
        if (c.Kho is { } storage)
        {
            Check(storage.Loai.Count > 0, s.File, "kho.loai", "Phải nhận ít nhất một loại.");
            for (int i = 0; i < storage.Loai.Count; i++)
                Check(data.Mon.Values.Any(m => m.Loai == storage.Loai[i]), s.File, $"kho.loai[{i}]",
                    $"Không món nào thuộc loại \"{storage.Loai[i]}\".");
            Positive(storage.SucChua, s.File, "kho.suc_chua");
            Positive(storage.Tam, s.File, "kho.tam");
        }
        if (c.Phoi is { } drying)
        {
            Check(c.DiQua, s.File, "phoi", "Sân phơi phải có di_qua, để người bước lên trải hàng được.");
            foreach ((string wet, string dry) in drying)
            {
                if (Exists(data.Mon, wet, s.File, $"phoi.{wet}", "món")) Check(IsWet(wet), s.File, $"phoi.{wet}", $"Chỉ phơi món \"{RuleIds.DoUot}\".");
                if (Exists(data.Mon, dry, s.File, $"phoi.{wet}", "món")) Check(!IsWet(dry) && !IsLight(dry), s.File, $"phoi.{wet}", $"\"{dry}\" phải là món kho nhận được.");
            }
        }
        if (c.CheBien is { } work)
        {
            Positive(work.SoMe, s.File, "che_bien.so_me");
            Check(work.CongThuc.Count > 0, s.File, "che_bien.cong_thuc", "Phải làm được ít nhất một món.");
            for (int i = 0; i < work.CongThuc.Count; i++)
            {
                (IReadOnlyDictionary<string, int> from, IReadOnlyDictionary<string, int> into) = work.CongThuc[i];
                Amounts(from, s.File, $"che_bien.cong_thuc[{i}].vao");
                Amounts(into, s.File, $"che_bien.cong_thuc[{i}].ra");
                Check(from.Count > 0 && into.Count > 0 && from.Keys.Concat(into.Keys).All(item => !IsLight(item) && !IsWet(item)), s.File, $"che_bien.cong_thuc[{i}]", "Nguyên liệu lấy từ kho, hàng làm ra lại về kho, nên đều phải là món kho nhận.");
            }
            Check(work.DuLaNghi is not <= 0, s.File, "che_bien.du_la_nghi", "Phải lớn hơn 0.");
            Amounts(work.DeLai ?? new Dictionary<string, int>(), s.File, "che_bien.de_lai");
        }
        foreach ((string season, IReadOnlyDictionary<string, int> gifts) in c.MoiSang ?? new Dictionary<string, IReadOnlyDictionary<string, int>>())
        {
            OneOf(RuleIds.Seasons, season, s.File, $"moi_sang.{season}", "mùa");
            Amounts(gifts, s.File, $"moi_sang.{season}");
        }
        Check(c.Cua != null || c is { CheBien: null, MoiSang: null }, s.File, "cua", "Hàng làm ra nằm ở cửa, nên phải có cửa.");
        Check(!c.ThaTrenNen || c.Nuoi != null, s.File, "tha_tren_nen", "Chỉ dùng cho chỗ nuôi con vật.");
        Check(c.DanNuoc is null || c is { DanNuoc: > 0, DiQua: true }, s.File, "dan_nuoc", "Phải lớn hơn 0, và mương thì bước qua được.");
        Check(c.DiNhanh >= 1 && (c.DiNhanh == 1 || c.DiQua), s.File, "di_nhanh", "Không được nhỏ hơn 1, và chỉ đường đi qua được mới có.");
        Check(!c.BacCau || c is { DiQua: true, Cua: null }, s.File, "bac_cau", "Cầu thì đi qua được và không có cửa.");
        if (c.PhienCho is { } market)
        {
            Check(c.Cua != null, s.File, "cua", "Mua bán ở cửa chợ, nên phải có cửa.");
            CheckDays(market.NgayHop, s.File, "phien_cho.ngay_hop");
            Check(market.GiaHon >= 1, s.File, "phien_cho.gia_hon", "Không được nhỏ hơn 1.");
            Amounts(market.ThuMua, s.File, "phien_cho.thu_mua");
            Amounts(market.Ban, s.File, "phien_cho.ban");
            foreach (string item in market.ThuMua.Keys) Check(!data.Thuyen.ThuMua.ContainsKey(item), s.File, $"phien_cho.thu_mua.{item}", "Thuyền đã mua món này, chợ lấy theo giá ấy.");
            foreach (string item in market.ThuMua.Keys.Where(data.Mon.ContainsKey))
                Check(!IsLight(item) && !IsWet(item), s.File, $"phien_cho.thu_mua.{item}", "Hàng bán lấy từ kho, nên phải là món kho nhận.");
        }
        if (c.Nuoc is { } water)
        {
            Positive(water.Tam, s.File, "nuoc.tam");
            Positive(water.ThemO, s.File, "nuoc.them_o");
        }
    }

    private void CheckNenHoang(Source<NenHoang> s)
    {
        Check(s.Def.KichThuoc is { Cols: > 0, Rows: > 0 }, s.File, "kich_thuoc", "Mỗi cạnh phải lớn hơn 0.");
        Check(s.Def.Lop.Count > 0, s.File, "lop", "Phải có ít nhất một lớp.");
        for (int i = 0; i < s.Def.Lop.Count; i++)
        {
            Positive(s.Def.Lop[i].Nhat, s.File, $"lop[{i}].nhat");
            Amounts(s.Def.Lop[i].Ra, s.File, $"lop[{i}].ra");
        }
    }

    private void CheckDanLang(Source<DanLang> s)
    {
        CongTrinhCoSan[] homes = [.. data.BanDo.Values.SelectMany(m => m.CongTrinh).Where(c => c.DanLang?.Contains(s.Def.Id) == true)];
        if (s.Def.VeKhi is { CongTrinh: var building })
        {
            if (Exists(data.CongTrinh, building, s.File, "ve_khi.cong_trinh", "công trình"))
                Check(data.CanBang.DungDuoc.Contains(building), s.File, "ve_khi.cong_trinh", $"\"{building}\" không có trong dung_duoc nên người này không bao giờ về được.");
            Check(homes.Length == 0, s.File, "ve_khi", "Người đã có nhà sẵn trên bản đồ thì không dọn về nữa.");
            if (s.Def.VeKhi.OCung is { } host && Exists(data.DanLang, host, s.File, "ve_khi.o_cung", "dân làng"))
                Check(data.DanLang[host].VeKhi?.OCung == null, s.File, "ve_khi.o_cung", "Phải là người đứng đầu hộ, không phải người ở cùng ai khác.");
        }
        else Check(homes.Length == 1, s.File, "ve_khi", $"Không có ve_khi thì phải ở sẵn trong đúng một căn nhà trên bản đồ, đang có {homes.Length}.");

        Check(s.Def.BotDem >= 0, s.File, "bot_dem", "Không được âm.");
        Check(s.Def.BotDem == 0 || s.Def.Lich.Any(l => l.Lam == RuleIds.DungNha), s.File, "bot_dem", $"Người giúp dựng nhà phải có buổi {RuleIds.DungNha} trong lịch, để người chơi thấy được.");
        Check(s.Def.ThemSucGanh >= 0, s.File, "them_suc_ganh", "Không được âm.");
        IReadOnlyList<string> relics = s.Def.NhanDoCu ?? [];
        for (int i = 0; i < relics.Count; i++)
            if (Exists(data.Mon, relics[i], s.File, $"nhan_do_cu[{i}]", "món"))
                Check(IsLight(relics[i]) && data.DanLang.Values.Sum(d => d.NhanDoCu?.Count(r => r == relics[i]) ?? 0) == 1, s.File, $"nhan_do_cu[{i}]", $"Phải là món \"{RuleIds.DoNhe}\" và chỉ một người nhận.");
        foreach ((string relic, IReadOnlyDictionary<string, int> gifts) in s.Def.DapLe ?? new Dictionary<string, IReadOnlyDictionary<string, int>>())
        {
            Check(relics.Contains(relic), s.File, $"dap_le.{relic}", "Không có trong nhan_do_cu.");
            Amounts(gifts, s.File, $"dap_le.{relic}");
            Check(gifts.Keys.All(IsLight), s.File, $"dap_le.{relic}", $"Chỉ cho được món \"{RuleIds.DoNhe}\", vì đồ cho thì vào túi.");
        }
        Check(!s.Def.DonNguoiMoi || data.DanLang.Values.Count(d => d.DonNguoiMoi) == 1, s.File, "don_nguoi_moi", "Cả làng chỉ một người ra đón.");
        CheckLoi(s, relics);
        IReadOnlyList<string> likes = s.Def.Thich ?? [];
        for (int i = 0; i < likes.Count; i++) Exists(data.Mon, likes[i], s.File, $"thich[{i}]", "món");
        if (s.Def.ThichGan is { } near) Exists(data.CongTrinh, near, s.File, "thich_gan", "công trình");
        if (s.Def.TrongXuong is { } shop && Exists(data.CongTrinh, shop, s.File, "trong_xuong", "công trình"))
            Check(data.CongTrinh[shop].CheBien != null && data.DanLang.Values.Count(d => d.TrongXuong == shop) == 1, s.File, "trong_xuong", "Phải là xưởng, và mỗi loại xưởng một người trông.");
        if (s.Def.NgoiCho is { } market && Exists(data.CongTrinh, market, s.File, "ngoi_cho", "công trình")) Check(data.CongTrinh[market].PhienCho != null, s.File, "ngoi_cho", "Phải là chợ.");
        foreach ((string season, IReadOnlyDictionary<string, int> gifts) in s.Def.MoiSang ?? new Dictionary<string, IReadOnlyDictionary<string, int>>())
        {
            OneOf(RuleIds.Seasons, season, s.File, $"moi_sang.{season}", "mùa");
            Amounts(gifts, s.File, $"moi_sang.{season}");
        }
        IReadOnlyList<QuaCongCu> tools = s.Def.Tang ?? [];
        Check(tools.Count == 0 || s.Def.Loi != null, s.File, "loi", "Người tặng công cụ thì phải bắt chuyện được.");
        for (int i = 0; i < tools.Count; i++)
        {
            if (Exists(data.CongCu, tools[i].CongCu, s.File, $"tang[{i}].cong_cu", "công cụ")) Check(!data.CongCu[tools[i].CongCu].CoSan, s.File, $"tang[{i}].cong_cu", "Đã có sẵn thì không cần ai tặng.");
            Check(tools[i].SauNgay >= 0, s.File, $"tang[{i}].sau_ngay", "Không được âm.");
        }

        if (s.Def.GioHang is { } basket)
        {
            foreach ((IReadOnlyDictionary<string, int> goods, string key) in new[] { (basket.Ra, "ra"), (basket.Can, "can"), (basket.Them, "them"), (basket.Ban, "ban"), (basket.Tra, "tra") })
                Amounts(goods, s.File, $"gio_hang.{key}");
            Check(basket.Ra.Keys.Concat(basket.Them.Keys).All(basket.Ban.ContainsKey), s.File, "gio_hang.ban", "Món nào có trong giỏ cũng phải có giá.");
            Check(basket.Can.Keys.All(basket.Tra.ContainsKey), s.File, "gio_hang.tra", "Món đang cần phải có giá trả.");
            Check(basket.Can.Count == 0 || basket.GioLay != null, s.File, "gio_hang.gio_lay", "Đang cần món gì thì phải có giờ đi lấy.");
        }
        if (s.Def.TraThe is { } way) OneOf([RuleIds.TraDung, RuleIds.TraTuoi, RuleIds.TraGanh], way, s.File, "tra_the", "cách giúp");
        if (s.Def.Buoi is { } shift) Check(shift.So > 0 && shift.Viec.Count > 0 && s.Def.TraThe != null, s.File, "buoi", "Phải có việc, số lần lớn hơn 0 và cách giúp lại.");

        Amounts(s.Def.Bieu ?? new Dictionary<string, int>(), s.File, "bieu");
        IReadOnlyList<ViecVat> chores = s.Def.ViecVat ?? [];
        if (s.Def.ThichViec is { } favorite) Check(chores.Any(chore => chore.Dang == favorite), s.File, "thich_viec", $"Không có việc vặt nào tên \"{favorite}\".");
        for (int i = 0; i < chores.Count; i++) OneOf([.. RuleIds.ChorePlaces, .. data.CongTrinh.Keys], chores[i].Gan, s.File, $"viec_vat[{i}].gan", "nơi làm việc vặt");
        CheckSchedule(s, s.Def.Lich, "lich");
        if (s.Def.LichMua is { } rainy) CheckSchedule(s, rainy, "lich_mua");
    }

    private void CheckSchedule(Source<DanLang> s, IReadOnlyList<MucLich> schedule, string key)
    {
        Check(schedule.Count > 0 && schedule[0].Tu == data.CanBang.GioDay, s.File, schedule.Count > 0 ? $"{key}[0].tu" : key,
            $"Dòng đầu phải đúng gio_day ({data.CanBang.GioDay}).");
        for (int i = 0; i < schedule.Count; i++)
        {
            OneOf(RuleIds.ScheduleActions, schedule[i].Lam, s.File, $"{key}[{i}].lam", "việc trong lịch");
            if (i > 0) Check(schedule[i - 1].Tu < schedule[i].Tu, s.File, $"{key}[{i}].tu", "Lịch phải xếp theo giờ tăng dần.");
        }
    }

    private void CheckLoi(Source<DanLang> s, IReadOnlyList<string> relics)
    {
        Check(relics.Count == 0 || s.Def.Loi != null, s.File, "loi", "Người nhận đồ cũ thì phải bắt chuyện được.");
        if (s.Def.Loi is not { } lines) return;
        Check(lines.Any(l => l.Khi == null), s.File, "loi", "Phải có ít nhất một câu lúc nào nói cũng hợp.");
        Check(lines.DistinctBy(l => l.Id).Count() == lines.Count, s.File, "loi", "Hai câu trùng id.");
        for (int i = 0; i < lines.Count; i++)
        {
            if (lines[i].Khi is not { } when) continue;
            CheckKhi(when, s.Def, s.File, $"loi[{i}].khi");
        }
    }

    /// <param name="person">Người nói câu ấy, null khi không của riêng ai.</param>
    private void CheckKhi(KhiNao when, DanLang? person, string file, string key)
    {
        Check(when != new KhiNao(), file, key, "Không có điều kiện nào thì bỏ hẳn khóa khi.");
        Check(when.TuNgay is null or > 0 && when.DenNgay is null or > 0 && !(when.TuNgay > when.DenNgay), file, key, "Ngày phải từ 1, và tu_ngay không sau den_ngay.");
        Check(when.TrongMua == null || !(when.TuNgay > data.ThoiTiet.SoNgayMotMua || when.DenNgay > data.ThoiTiet.SoNgayMotMua), file, key, "Có trong_mua thì ngày đếm trong mùa, không dài hơn một mùa.");
        if (when.TrongMua is { } season) OneOf(data.ThoiTiet.CacMua, season, file, $"{key}.trong_mua", "mùa đã có trong game");
        if (when.CoCongTrinh is { } has) Exists(data.CongTrinh, has, file, $"{key}.co_cong_trinh", "công trình");
        if (when.ChuaCoCongTrinh is { } lacks) Exists(data.CongTrinh, lacks, file, $"{key}.chua_co_cong_trinh", "công trình");
        if (when.CoNguoi is { } here) Exists(data.DanLang, here, file, $"{key}.co_nguoi", "dân làng");
        if (when.ChuaCoNguoi is { } absent) Exists(data.DanLang, absent, file, $"{key}.chua_co_nguoi", "dân làng");
        Check(when.ThanThiet is null || when.ThanThiet >= 1 && when.ThanThiet <= data.CanBang.ThanThiet.Muc.Count, file, $"{key}.than_thiet", $"Phải từ 1 tới {data.CanBang.ThanThiet.Muc.Count}.");
        Check(!when.GanThuThich || person?.ThichGan != null, file, $"{key}.gan_thu_thich", "Người này chưa có thich_gan.");
        if (when.Hoi is { } today) Exists(data.NgayHoi, today, file, $"{key}.hoi", "ngày hội");
        if (when.TruocHoi is { } tomorrow) Exists(data.NgayHoi, tomorrow, file, $"{key}.truoc_hoi", "ngày hội");
        if (when.DaTrao is { } given)
            Check(data.DanLang.Values.Any(d => d.NhanDoCu?.Contains(given) == true), file, $"{key}.da_trao", $"Không ai nhận \"{given}\".");
    }

    /// <summary>Dấu lạ phải có đúng một chỗ nằm: cửa một loại công trình, hoặc một ô ghi trong bản đồ.</summary>
    private void CheckDau(DauLa sign, Source<MachChuyen> s)
    {
        string key = s.Key("dau");
        if (sign.Khi is { } when)
        {
            CheckKhi(when, person: null, s.File, $"{key}.khi");
            Check(when.ThanThiet == null, s.File, $"{key}.khi.than_thiet", "Dấu lạ không của riêng ai nên không xét thân thiết.");
        }
        Check(!(sign.Tu >= sign.Den), s.File, $"{key}.den", "Phải sau giờ bắt đầu.");
        Check(sign.HetKy is null || sign.HetKy >= 1 && sign.HetKy <= s.Def.Ky.Count, s.File, $"{key}.het_ky", $"Phải từ 1 tới {s.Def.Ky.Count}.");
        BanDo[] maps = [.. data.BanDo.Values.Where(m => m.Dau.Any(placed => placed.Mach == s.Def.Id))];
        if (sign.CongTrinh is { } kind)
        {
            Exists(data.CongTrinh, kind, s.File, $"{key}.cong_trinh", "công trình");
            Check(maps.Length == 0, s.File, $"{key}.cong_trinh", "Đã ghi công trình thì đừng ghi chỗ nằm trong bản đồ.");
        }
        else Check(maps.Length > 0, s.File, key, "Chưa bản đồ nào ghi chỗ nằm của dấu này.");
        Check(maps.SelectMany(m => m.Dau).Where(d => d.Mach == s.Def.Id).All(d => d.TuKy >= 0 && d.TuKy < s.Def.Ky.Count), s.File, key, "tu_ky trong bản đồ phải từ 0 và nhỏ hơn số kỳ.");
    }

    private void CheckMachChuyen()
    {
        foreach (Source<MachChuyen> s in sources.MachChuyen)
        {
            if (s.Def.Dau is { } sign) CheckDau(sign, s);
            Check(data.CanBang.KeChuyen != null, GameData.CanBangFile, "ke_chuyen", "Có chuyện thì phải có nhịp kể.");
            Check(s.Def.Ky.Count > 0, s.File, s.Key("ky"), "Phải có ít nhất một kỳ.");
            for (int i = 0; i < s.Def.Ky.Count; i++)
            {
                KyChuyen part = s.Def.Ky[i];
                string key = s.Key($"ky[{i}]");
                Check(part.Noi.Count > 0, s.File, $"{key}.noi", "Phải có người nói.");
                if (!part.Noi.All(person => Exists(data.DanLang, person, s.File, $"{key}.noi", "dân làng")) || part.Noi.Count == 0) continue;
                Check(part.Noi.All(person => data.DanLang[person].Lich.Any(l => l.Lam == RuleIds.TuHop)), s.File, $"{key}.noi", $"Ai cũng phải có buổi {RuleIds.TuHop}, không thì không bao giờ ngồi đủ mặt.");
                if (s.Def.Khi is { } opens) CheckKhi(opens, data.DanLang[part.Noi[0]], s.File, s.Key("khi"));
                if (part.Khi is { } when) CheckKhi(when, data.DanLang[part.Noi[0]], s.File, $"{key}.khi");
            }
        }
    }

    /// <summary>Lối đi phải dẫn tới một chỗ đứng được ở vùng khác cùng làng, và ở đó phải có lối quay lại.</summary>
    private void CheckSoViec()
    {
        const string rulesFile = GameData.CanBangFile;
        if (data.CanBang.SoViec is { } rules)
        {
            Positive(rules.MoiNgay, rulesFile, "so_viec.moi_ngay");
            Positive(rules.TuNgay, rulesFile, "so_viec.tu_ngay");
            Positive(rules.Diem, rulesFile, "so_viec.diem");
            Positive(rules.LoXu, rulesFile, "so_viec.lo_xu");
            Positive(rules.LoiDon, rulesFile, "so_viec.loi_don");
            Check(rules.ChuaCho >= 0, rulesFile, "so_viec.chua_cho", "Không được âm.");
        }
        else Check(sources.NhiemVu.Count + sources.ViecNgay.Count + sources.ViecChung.Count == 0, rulesFile, "so_viec", "Có việc trong sổ thì phải có các số của sổ.");

        foreach (Source<NhiemVu> s in sources.NhiemVu)
        {
            NhiemVu q = s.Def;
            Check(q.Chuong >= 0 && q.Chuong <= data.CapLang.Count, s.File, s.Key("chuong"), $"Phải từ 0 tới {data.CapLang.Count}.");
            CheckDich(q.Dich, s.File, s.Key("dich"));
            Check(q.Diem >= 0 && (q.Nguoi == null) == (q.Diem == 0), s.File, s.Key("diem"), "Có nguoi thì diem phải lớn hơn 0, không có thì bỏ cả hai.");
            if (q.Nguoi is { } friend) Exists(data.DanLang, friend, s.File, s.Key("nguoi"), "dân làng");
            if (q.Don is { } teller && Exists(data.DanLang, teller, s.File, s.Key("don"), "dân làng")) Check(q.Chuong > 0, s.File, s.Key("don"), "Việc đầu tiên thì phải nói rõ, không để thành lời đồn.");
            Amounts(q.Thuong ?? new Dictionary<string, int>(), s.File, s.Key("thuong"));
        }
        foreach (Source<ViecNgay> s in sources.ViecNgay)
        {
            ViecNgay task = s.Def;
            CheckDich(task.Dich, s.File, s.Key("dich"));
            Check(RuleIds.CountedGoals.Contains(task.Dich.Loai), s.File, s.Key("dich.loai"), "Việc hôm nay phải là việc đếm được trong một ngày.");
            if (Exists(data.DanLang, task.Nguoi, s.File, s.Key("nguoi"), "dân làng") && task.Khi is { } when) CheckKhi(when, data.DanLang[task.Nguoi], s.File, s.Key("khi"));
            Amounts(task.Thuong ?? new Dictionary<string, int>(), s.File, s.Key("thuong"));
        }
        foreach (Source<ViecChung> s in sources.ViecChung)
        {
            ViecChung project = s.Def;
            Exists(data.MachChuyen, project.Mach, s.File, s.Key("mach"), "mạch chuyện");
            if (Exists(data.CongTrinh, project.Id, s.File, s.Key("id"), "công trình"))
                Check(data.CongTrinh[project.Id] is { SoDem: 0, ChiPhi.Count: 0 } && !data.CanBang.DungDuoc.Contains(project.Id), s.File, s.Key("id"), "Món đồ phải có so_dem 0, chi_phi rỗng và không nằm trong dung_duoc.");
            Check(project.Can.Count > 0, s.File, s.Key("can"), "Phải góp ít nhất một thứ.");
            Amounts(new Dictionary<string, int>(project.Can.Where(c => c.Key != RuleIds.Xu)), s.File, s.Key("can"));
            Check(project.Can.All(c => c.Value > 0 && (!data.Mon.TryGetValue(c.Key, out Mon? item) || item.Loai != RuleIds.DoNhe)), s.File, s.Key("can"), "Số phải lớn hơn 0, và đồ nhẹ thì không lấy từ kho được.");
            Positive(project.Diem, s.File, s.Key("diem"));
            if (project.Gan is { } near) Exists(data.CongTrinh, near, s.File, s.Key("gan"), "công trình");
        }
        Check(!data.Mon.ContainsKey(RuleIds.Xu), GameData.MonFile, "", $"Id \"{RuleIds.Xu}\" dành cho tiền.");
    }

    private void CheckDich(Dich goal, string file, string key)
    {
        Positive(goal.So, file, $"{key}.so");
        OneOf([.. RuleIds.CountedGoals, .. RuleIds.VillageGoals], goal.Loai, file, $"{key}.loai", "loại đích");
        Check((goal.Loai == RuleIds.ThanThiet) == (goal.Muc != null) && !(goal.Muc < 1) && !(goal.Muc > data.CanBang.ThanThiet.Muc.Count), file, $"{key}.muc", $"Riêng {RuleIds.ThanThiet} phải có muc, từ 1 tới {data.CanBang.ThanThiet.Muc.Count}.");
        switch (goal.Loai)
        {
            case RuleIds.Viec:
                Check(goal.Ten is RuleIds.MoiCom or RuleIds.NauAn || goal.Ten != null && data.CanBang.GiayLam.ContainsKey(goal.Ten), file, $"{key}.ten", $"Phải là một việc trong giay_lam, {RuleIds.MoiCom} hoặc {RuleIds.NauAn}.");
                break;
            case RuleIds.DatNha or RuleIds.DungXong:
                Check(goal.Ten != null && data.CanBang.DungDuoc.Contains(goal.Ten), file, $"{key}.ten", "Phải là một công trình trong dung_duoc.");
                break;
            case RuleIds.NoiChuyen:
                Check(goal.Ten == null || data.DanLang.TryGetValue(goal.Ten, out DanLang? person) && person.Loi != null, file, $"{key}.ten", "Phải là một người bắt chuyện được.");
                break;
            case RuleIds.CauCa:
                Check(goal.Ten is null or RuleIds.CaMua, file, $"{key}.ten", $"Chỉ nhận \"{RuleIds.CaMua}\".");
                break;
            default:
                Check(goal.Ten == null, file, $"{key}.ten", "Loại này không có ten.");
                break;
        }
        if (goal.Loai == RuleIds.CapLang) Check(goal.So <= data.CapLang.Count, file, $"{key}.so", "Làng không có cấp này.");
        if (goal.Loai == RuleIds.GopChung) Check(goal.So <= data.ViecChung.Count, file, $"{key}.so", "Không có đủ chừng ấy việc chung.");
        if (goal.Loai == RuleIds.NgheHet) Check(goal.So <= data.MachChuyen.Count, file, $"{key}.so", "Không có đủ chừng ấy mạch chuyện.");
        if (goal.Loai == RuleIds.DonXongNen) Check(goal.So <= data.BanDo.Values.Sum(m => m.NenHoang.Count), file, $"{key}.so", "Không có đủ chừng ấy nền hoang.");
    }

    private void CheckLoiDi(Source<BanDo> s)
    {
        for (int i = 0; i < s.Def.LoiDi.Count; i++)
        {
            LoiDi way = s.Def.LoiDi[i];
            string key = $"loi_di[{i}]";
            BanDo? target = data.MapsOf(s.Def.LangId).FirstOrDefault(m => m.VungId == way.Vung && m != s.Def);
            if (target == null)
            {
                Fail(s.File, $"{key}.vung", $"Làng này không có vùng nào khác tên \"{way.Vung}\".");
                continue;
            }
            if (way.MoKhi is { } when)
            {
                Check(when != new MoKhi(), s.File, $"{key}.mo_khi", "Không có điều kiện nào thì bỏ hẳn khóa mo_khi.");
                Check(when.CapLang is null || when.CapLang >= 1 && when.CapLang <= data.CapLang.Count, s.File, $"{key}.mo_khi.cap_lang", $"Phải từ 1 tới {data.CapLang.Count}.");
                if (when.CongTrinh is { } bridge && Exists(data.CongTrinh, bridge, s.File, $"{key}.mo_khi.cong_trinh", "công trình"))
                    Check(data.CongTrinh[bridge].BacCau && data.CanBang.DungDuoc.Contains(bridge), s.File, $"{key}.mo_khi.cong_trinh", "Phải là cầu, và dựng được.");
            }
            Check(target.LoiDi.Any(back => back.Vung == s.Def.VungId), s.File, $"{key}.vung", $"Vùng \"{way.Vung}\" không có lối quay lại.");
            // Bản đồ kia có lỗi thì chưa biết chỗ nào đi được; lỗi đó đã được báo riêng.
            // Đường về đi lên một cây cầu thì lúc chưa có cầu cũng chưa tới được.
            if (target.LoiDi.Any(back => back.Vung == s.Def.VungId && back.MoKhi?.CongTrinh != null)) Check(target.LoiDi.All(other => other.O != way.Toi), s.File, $"{key}.toi", "Không được là một lối đi.");
            else if (_reached.TryGetValue(target, out IReadOnlyDictionary<Tile, int>? reached))
                Check(reached.ContainsKey(way.Toi) && target.LoiDi.All(other => other.O != way.Toi), s.File, $"{key}.toi",
                    $"Ô [{way.Toi.X}, {way.Toi.Y}] của vùng \"{way.Vung}\" phải đi tới được và không phải là một lối đi.");
        }
    }

    private void CheckBanDo(Source<BanDo> s)
    {
        BanDo map = s.Def;
        int errorsBefore = errors.Count;
        Dictionary<char, ODat> grounds = data.ODat.Values.DistinctBy(o => o.KyHieu).ToDictionary(o => o.KyHieu);
        Dictionary<char, TaiNguyen> resources = data.TaiNguyen.Values.DistinctBy(t => t.KyHieu).ToDictionary(t => t.KyHieu);

        Check(map.Nen.Count == map.KichThuoc.Rows, s.File, "nen", $"Phải có {map.KichThuoc.Rows} hàng, đang có {map.Nen.Count}.");
        for (int y = 0; y < map.Nen.Count; y++)
        {
            string row = map.Nen[y];
            Check(row.Length == map.KichThuoc.Cols, s.File, $"nen[{y}]", $"Phải có {map.KichThuoc.Cols} cột, đang có {row.Length}.");
            foreach (char symbol in row.Distinct())
                Check(grounds.ContainsKey(symbol) || resources.ContainsKey(symbol), s.File, $"nen[{y}]", $"Ký hiệu lạ \"{symbol}\".");
        }
        if (errors.Count > errorsBefore) return;

        HashSet<Tile> occupied = [], walkable = [];
        List<(Tile Tile, string Key)> places = [(map.LoiVao, "loi_vao"), (map.DiemNghi, "diem_nghi")];
        for (int i = 0; i < map.CongTrinh.Count; i++)
        {
            CongTrinhCoSan placed = map.CongTrinh[i];
            string key = $"cong_trinh[{i}]";
            if (!Exists(data.CongTrinh, placed.Loai, s.File, $"{key}.loai", "công trình")) continue;
            CongTrinh def = data.CongTrinh[placed.Loai];
            HashSet<Tile> blocked = [.. def.BlockedAt(placed.O)];
            foreach (Tile t in def.FootprintAt(placed.O))
            {
                if (!blocked.Contains(t)) walkable.Add(t);
                Check(InMap(t) && grounds.TryGetValue(map.Nen[t.Y][t.X], out ODat? g) && def.FitsOn(g), s.File, $"{key}.o",
                    $"Ô [{t.X}, {t.Y}] không dựng được.");
                Check(occupied.Add(t), s.File, $"{key}.o", $"Ô [{t.X}, {t.Y}] đã có công trình khác.");
            }
            if (!def.Rao) places.Add((def.AccessAt(placed.O), $"{key}.o"));
            CheckContents(s.File, key, placed, def);
        }

        List<(Tile[] Around, string Key)> ruins = [];
        for (int i = 0; i < map.NenHoang.Count; i++)
        {
            NenCoSan placed = map.NenHoang[i];
            string key = $"nen_hoang[{i}]";
            if (Exists(data.Mon, placed.DoCu, s.File, $"{key}.do_cu", "món")) Check(IsLight(placed.DoCu), s.File, $"{key}.do_cu", $"Đồ cũ phải là món \"{RuleIds.DoNhe}\".");
            if (!Exists(data.NenHoang, placed.Loai, s.File, $"{key}.loai", "nền hoang")) continue;
            Tile[] ground = [.. data.NenHoang[placed.Loai].FootprintAt(placed.O)];
            foreach (Tile t in ground)
            {
                Check(InMap(t) && grounds.TryGetValue(map.Nen[t.Y][t.X], out ODat? g) && g.Xay, s.File, $"{key}.o",
                    $"Ô [{t.X}, {t.Y}] phải là đất trống dựng được nhà.");
                Check(occupied.Add(t), s.File, $"{key}.o", $"Ô [{t.X}, {t.Y}] đã có thứ khác.");
            }
            ruins.Add(([.. ground.SelectMany(Paths.Neighbors)], $"{key}.o"));
        }

        for (int i = 0; i < map.Dau.Count; i++)
        {
            DauCoSan sign = map.Dau[i];
            (string thread, Tile at) = (sign.Mach, sign.O);
            if (Exists(data.MachChuyen, thread, s.File, $"dau[{i}].mach", "mạch chuyện")) Check(data.MachChuyen[thread].Dau != null, s.File, $"dau[{i}].mach", $"Mạch \"{thread}\" không có dấu lạ.");
            Check(map.Dau.Take(i).All(other => other.Mach != thread || other.Ten != sign.Ten), s.File, $"dau[{i}].mach", $"Dấu của \"{thread}\" đã có chỗ rồi.");
            Check(InMap(at) && !occupied.Contains(at), s.File, $"dau[{i}].o", $"Ô [{at.X}, {at.Y}] nằm ngoài bản đồ hoặc đã có thứ khác.");
        }

        for (int i = 0; i < map.LoiDi.Count; i++)
        {
            (Tile exit, _, _, MoKhi? when) = map.LoiDi[i];
            if (when?.CongTrinh == null) places.Add((exit, $"loi_di[{i}].o"));   // chờ cầu thì chưa đi tới được
            else Check(InMap(exit), s.File, $"loi_di[{i}].o", "Nằm ngoài bản đồ.");
        }

        if (map.BenDo is { } pier) places.Add((pier, "ben_do"));
        foreach ((string person, Tile seat) in map.ChoNghi)
        {
            Exists(data.DanLang, person, s.File, $"cho_nghi.{person}", "dân làng");
            places.Add((seat, $"cho_nghi.{person}"));
        }

        // Mọi nơi phải đi tới được từ lối vào.
        IReadOnlyDictionary<Tile, int> reached =
            Paths.DistancesFrom(map.LoiVao, t => InMap(t) && (!occupied.Contains(t) || walkable.Contains(t)) && Walkable(map.Nen[t.Y][t.X]));
        foreach ((Tile t, string key) in places)
            Check(reached.ContainsKey(t), s.File, key, $"Ô [{t.X}, {t.Y}] không đi tới được từ loi_vao.");
        foreach ((Tile[] around, string key) in ruins)
            Check(around.Any(reached.ContainsKey), s.File, key, "Không có chỗ nào đứng cạnh nền này mà đi tới được từ loi_vao.");
        _reached[map] = reached;

        bool Walkable(char symbol) => grounds.TryGetValue(symbol, out ODat? g) ? g.Di : resources[symbol].Di;
        bool InMap(Tile t) => t.X >= 0 && t.Y >= 0 && t.X < map.KichThuoc.Cols && t.Y < map.KichThuoc.Rows;
    }

    private void CheckContents(string file, string key, CongTrinhCoSan placed, CongTrinh def)
    {
        if (placed.Ton is { } stock)
        {
            Amounts(stock, file, $"{key}.ton");
            Check(def.Kho != null, file, $"{key}.ton", $"\"{def.Id}\" không phải kho.");
            if (def.Kho is { } storage)
            {
                foreach (string item in stock.Keys.Where(data.Mon.ContainsKey))
                    Check(storage.Loai.Contains(data.Mon[item].Loai), file, $"{key}.ton.{item}", "Kho không nhận loại này.");
                Check(stock.Values.Sum(n => (long)n) <= storage.SucChua, file, $"{key}.ton", $"Quá sức chứa {storage.SucChua}.");
            }
        }
        IReadOnlyList<string> people = placed.DanLang ?? [];
        Check(people.Count <= (def.Nguoi ?? 0), file, $"{key}.dan_lang", $"\"{def.Id}\" chỉ ở được {def.Nguoi ?? 0} người.");
        for (int i = 0; i < people.Count; i++) Exists(data.DanLang, people[i], file, $"{key}.dan_lang[{i}]", "dân làng");
        IReadOnlyList<string> animals = placed.VatNuoi ?? [];
        for (int i = 0; i < animals.Count; i++)
            if (Exists(data.VatNuoi, animals[i], file, $"{key}.vat_nuoi[{i}]", "vật nuôi"))
                Check(animals.Take(i + 1).Count(a => a == animals[i]) <= (def.Nuoi?.GetValueOrDefault(animals[i]) ?? 0),
                    file, $"{key}.vat_nuoi[{i}]", $"\"{def.Id}\" không còn chỗ nuôi \"{animals[i]}\".");
    }

    private void Amounts(IReadOnlyDictionary<string, int> amounts, string file, string key)
    {
        foreach ((string item, int amount) in amounts)
        {
            Exists(data.Mon, item, file, $"{key}.{item}", "món");
            Positive(amount, file, $"{key}.{item}");
        }
    }

    private bool Exists<T>(IReadOnlyDictionary<string, T> table, string id, string file, string key, string kind) =>
        Check(table.ContainsKey(id), file, key, $"Không có {kind} \"{id}\".");

    private void OneOf(IReadOnlyList<string> allowed, string id, string file, string key, string kind) =>
        Check(allowed.Contains(id), file, key, $"Không có {kind} \"{id}\"; chỉ nhận {string.Join(", ", allowed)}.");

    private void Positive(double value, string file, string key) => Check(value > 0, file, key, "Phải lớn hơn 0.");

    private void Fail(string file, string key, string message) => errors.Add(new DataError(file, key, message));

    private bool Check(bool ok, string file, string key, string message)
    {
        if (!ok) Fail(file, key, message);
        return ok;
    }
}
