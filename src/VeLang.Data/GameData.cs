namespace VeLang.Data;

/// <summary>
/// Toàn bộ luật và danh mục đã kiểm. Duyệt các bảng luôn ra đúng một thứ tự:
/// theo thứ tự trong tệp, hoặc theo tên tệp nếu mỗi định nghĩa một tệp.
/// </summary>
public sealed record GameData(
    CanBang CanBang,
    ThoiTiet ThoiTiet,
    Thuyen Thuyen,
    IReadOnlyList<CapLang> CapLang,
    IReadOnlyDictionary<string, Mon> Mon,
    IReadOnlyDictionary<string, CongCu> CongCu,
    IReadOnlyList<Ca> Ca,
    IReadOnlyDictionary<string, ODat> ODat,
    IReadOnlyDictionary<string, TaiNguyen> TaiNguyen,
    IReadOnlyDictionary<string, CongTrinh> CongTrinh,
    IReadOnlyDictionary<string, Cay> Cay,
    IReadOnlyDictionary<string, NenHoang> NenHoang,
    IReadOnlyDictionary<string, VatNuoi> VatNuoi,
    IReadOnlyDictionary<string, DanLang> DanLang,
    IReadOnlyDictionary<string, BanDo> BanDo,
    BanChoi BanChoi,
    DangNguoi DangNguoi,
    IReadOnlyDictionary<string, NgayHoi> NgayHoi,
    IReadOnlyDictionary<string, LoiNho> LoiNho,
    IReadOnlyDictionary<string, MachChuyen> MachChuyen,
    IReadOnlyDictionary<string, NhiemVu> NhiemVu,
    IReadOnlyDictionary<string, ViecNgay> ViecNgay,
    IReadOnlyDictionary<string, ViecChung> ViecChung,
    IReadOnlyDictionary<string, MonAn> MonAn,
    IReadOnlyDictionary<string, ThuRung> ThuRung,
    IReadOnlyDictionary<string, DoNghe> DoNghe,
    IReadOnlyDictionary<string, TayNghe> TayNghe,
    IReadOnlyDictionary<string, ChuyenNgay> ChuyenNgay)
{
    internal const string CanBangFile = "data/can_bang.json", MonFile = "data/mon.json",
        ODatFile = "data/o_dat.json", TaiNguyenFile = "data/tai_nguyen.json", ThoiTietFile = "data/thoi_tiet.json", ThuyenFile = "data/thuyen.json",
        CapLangFile = "data/cap_lang.json", BanChoiFile = "data/ban_choi.json", CongCuFile = "data/cong_cu.json", CaFile = "data/ca.json", DangNguoiFile = "data/dang_nguoi.json", NgayHoiFile = "data/ngay_hoi.json", LoiNhoFile = "data/loi_nho.json", MachChuyenFile = "data/mach_chuyen.json",
        NhiemVuFile = "data/nhiem_vu.json", ViecNgayFile = "data/viec_ngay.json", ViecChungFile = "data/viec_chung.json", MonAnFile = "data/mon_an.json", ThuRungFile = "data/thu_rung.json", DoNgheFile = "data/do_nghe.json",
        TayNgheFile = "data/tay_nghe.json", ChuyenNgayFile = "data/chuyen_ngay.json", PhoChoFile = "data/pho_cho.json";
    internal const string CongTrinhFolder = "data/cong_trinh/", CayFolder = "data/cay/", NenHoangFolder = "data/nen_hoang/", VatNuoiFolder = "data/vat_nuoi/",
        DanLangFolder = "data/dan_lang/", BanDoFolder = "data/ban_do/";

    private static readonly string[] KnownFiles =
        [CanBangFile, ThoiTietFile, ThuyenFile, CapLangFile, BanChoiFile, DangNguoiFile, NgayHoiFile, LoiNhoFile, MachChuyenFile, NhiemVuFile, ViecNgayFile, ViecChungFile, MonAnFile, ThuRungFile, DoNgheFile, TayNgheFile, ChuyenNgayFile, PhoChoFile, DisplayData.CanhVatFile, DisplayData.AnhSangFile, MonFile, CongCuFile, CaFile, ODatFile, TaiNguyenFile, DisplayData.ChuFile, DisplayData.MauFile, SoundData.File];
    private static readonly string[] KnownFolders = [CongTrinhFolder, CayFolder, NenHoangFolder, VatNuoiFolder, DanLangFolder, BanDoFolder];

    /// <summary>Bản đồ có sẵn chỗ ngủ cho người chơi hay không.</summary>
    public bool HasBed(BanDo map) => map.CongTrinh.Any(c => CongTrinh.TryGetValue(c.Loai, out CongTrinh? def) && (def.ChoNgu || def.NguNho));

    /// <summary>Mọi việc chăm cây, xem <see cref="Data.Cay.Cham"/>.</summary>
    public IEnumerable<ChamCay> AllCare => Cay.Values.SelectMany(c => c.Cham ?? []);

    /// <summary>Người chơi dời loại công trình này được: thứ dựng được, và món đồ của việc chung.</summary>
    /// <summary>Bên trong nhà mà công trình này mở cửa vào được, null nếu chỉ ngủ được ngoài cửa.</summary>
    public BanDo? Interior(string village, string building) =>
        CanBang.NhaMinh is { Trong: { } region } home && home.Bac.Skip(1).Any(b => b.CongTrinh == building)
            ? MapsOf(village).FirstOrDefault(m => m.VungId == region) : null;

    /// <summary>Phố chợ, null nếu làng này chưa có phố.</summary>
    public PhoCho? PhoCho { get; init; }

    public bool CanMove(string building) => CongTrinh.GetValueOrDefault(building)?.TrongNha == true || CanBang.DungDuoc.Contains(ListedAs(building)) || ViecChung.ContainsKey(building) || CanBang.NhaMinh?.Bac.Any(b => b.CongTrinh == building) == true;

    /// <summary>Id ghi trong <c>dung_duoc</c>: chính nó, hoặc cái gốc nếu đây là bản quay hướng kia.</summary>
    public string ListedAs(string building) =>
        CanBang.DungDuoc.Contains(building) ? building : CongTrinh.GetValueOrDefault(building)?.Xoay ?? building;

    /// <summary>Cây mọc từ hạt này, null nếu món này không phải hạt giống.</summary>
    public Cay? CropFrom(string seed) => Cay.Values.FirstOrDefault(c => c.Hat == seed);

    /// <summary>Món này là cá câu được.</summary>
    public bool IsFish(string item) => Ca.Any(f => f.Mon == item);

    /// <summary>Nền đất của một ký hiệu trên bản đồ; ký hiệu của tài nguyên thì là nền nằm dưới nó.</summary>
    public ODat GroundOf(char symbol) =>
        TaiNguyen.Values.FirstOrDefault(t => t.KyHieu == symbol) is { } resource ? ODat[resource.Nen] : ODat.Values.First(o => o.KyHieu == symbol);

    /// <summary>Như trên, mà trong một mùa.</summary>
    public ODat GroundOf(char symbol, string season) =>
        GroundOf(symbol) is var ground && ground.TheoMua?.GetValueOrDefault(season) is { } other ? ODat[other] : ground;

    /// <summary>Các vùng của một làng.</summary>
    public IEnumerable<BanDo> MapsOf(string village) => BanDo.Values.Where(m => m.LangId == village);

    /// <summary>Ô trên trái duy nhất đặt được cây cầu này: đầu bên phải chạm đúng các lối đi đang chờ nó. Null nếu vùng này không có.</summary>
    public Tile? BridgeSpot(string map, string bridge) =>
        BanDo[map].LoiDi.Where(way => way.MoKhi?.CongTrinh == bridge).Select(way => way.O).ToArray() is { Length: > 0 } ends
            ? new Tile(ends.Max(t => t.X) - CongTrinh[bridge].KichThuoc.Cols + 1, ends.Min(t => t.Y)) : null;

    /// <summary>Những ô mà người từ vùng khác sang sẽ đứng.</summary>
    public IEnumerable<Tile> ArrivalTiles(BanDo map, IReadOnlyCollection<string> except) =>
        MapsOf(map.LangId).Where(m => !except.Contains(m.VungId)).SelectMany(m => m.LoiDi).Where(way => way.Vung == map.VungId).Select(way => way.Toi);

    /// <param name="files">Khóa là đường dẫn như <c>data/cay/ngo.json</c>, giá trị là nội dung tệp.</param>
    /// <exception cref="DataException">Có tệp thiếu, thừa hoặc sai.</exception>
    public static GameData Load(IReadOnlyDictionary<string, string> files)
    {
        List<DataError> errors = [];
        foreach (string file in files.Keys.Order(StringComparer.Ordinal))
            if (!KnownFiles.Contains(file) && !KnownFolders.Any(d => file.StartsWith(d, StringComparison.Ordinal)))
                errors.Add(new DataError(file, "", "Tệp lạ, không thuộc danh mục nào."));

        var json = new JsonFiles(files, errors);
        var sources = new DataSources(
            json.Read<CanBang>(CanBangFile)!,
            json.Read<ThoiTiet>(ThoiTietFile)!,
            json.Read<Thuyen>(ThuyenFile)!,
            json.ReadList<CapLang>(CapLangFile),
            json.ReadList<Mon>(MonFile),
            json.ReadList<CongCu>(CongCuFile),
            json.ReadList<Ca>(CaFile),
            json.ReadList<ODat>(ODatFile),
            json.ReadList<TaiNguyen>(TaiNguyenFile),
            json.ReadFolder<CongTrinh>(CongTrinhFolder),
            json.ReadFolder<Cay>(CayFolder),
            json.ReadFolder<NenHoang>(NenHoangFolder),
            json.ReadFolder<VatNuoi>(VatNuoiFolder),
            json.ReadFolder<DanLang>(DanLangFolder),
            json.ReadFolder<BanDo>(BanDoFolder),
            json.Read<BanChoi>(BanChoiFile)!,
            json.Read<DangNguoi>(DangNguoiFile)!,
            json.ReadList<NgayHoi>(NgayHoiFile),
            json.ReadList<LoiNho>(LoiNhoFile),
            files.ContainsKey(MachChuyenFile) ? json.ReadList<MachChuyen>(MachChuyenFile) : [],
            files.ContainsKey(NhiemVuFile) ? json.ReadList<NhiemVu>(NhiemVuFile) : [],
            files.ContainsKey(ViecNgayFile) ? json.ReadList<ViecNgay>(ViecNgayFile) : [],
            files.ContainsKey(ViecChungFile) ? json.ReadList<ViecChung>(ViecChungFile) : [],
            files.ContainsKey(MonAnFile) ? json.ReadList<MonAn>(MonAnFile) : [],
            files.ContainsKey(ThuRungFile) ? json.ReadList<ThuRung>(ThuRungFile) : [],
            files.ContainsKey(DoNgheFile) ? json.ReadList<DoNghe>(DoNgheFile) : [],
            files.ContainsKey(TayNgheFile) ? json.ReadList<TayNghe>(TayNgheFile) : [],
            files.ContainsKey(ChuyenNgayFile) ? json.ReadList<ChuyenNgay>(ChuyenNgayFile) : []);
        // Thiếu một tệp thì kiểm chéo chỉ sinh ra lỗi giả, nên dừng ở đây.
        if (errors.Count > 0) throw new DataException(errors);

        GameData data = new(
            sources.CanBang, sources.ThoiTiet, sources.Thuyen, [.. Index(sources.CapLang, errors).Values],
            Index(sources.Mon, errors), Index(sources.CongCu, errors), [.. sources.Ca.Select(s => s.Def)],
            Index(sources.ODat, errors), Index(sources.TaiNguyen, errors),
            Index(sources.CongTrinh, errors), Index(sources.Cay, errors), Index(sources.NenHoang, errors), Index(sources.VatNuoi, errors),
            Index(sources.DanLang, errors), Index(sources.BanDo, errors), sources.BanChoi, sources.DangNguoi,
            Index(sources.NgayHoi, errors), Index(sources.LoiNho, errors), Index(sources.MachChuyen, errors),
            Index(sources.NhiemVu, errors), Index(sources.ViecNgay, errors), Index(sources.ViecChung, errors), Index(sources.MonAn, errors),
            Index(sources.ThuRung, errors), Index(sources.DoNghe, errors),
            Index(sources.TayNghe, errors), Index(sources.ChuyenNgay, errors))
        { PhoCho = files.ContainsKey(PhoChoFile) ? json.Read<PhoCho>(PhoChoFile) : null };
        if (errors.Count > 0) throw new DataException(errors);
        new GameDataValidator(data, sources, errors).Run();
        if (errors.Count > 0) throw new DataException(errors);
        return data;
    }

    private static OrderedDictionary<string, T> Index<T>(List<Source<T>> sources, List<DataError> errors) where T : IDefinition
    {
        OrderedDictionary<string, T> index = new(StringComparer.Ordinal);
        foreach (Source<T> s in sources)
        {
            if (!IsSnakeCase(s.Def.Id)) errors.Add(new DataError(s.File, s.Key("id"), $"Id \"{s.Def.Id}\" phải là snake_case không dấu."));
            if (!index.TryAdd(s.Def.Id, s.Def)) errors.Add(new DataError(s.File, s.Key("id"), $"Id \"{s.Def.Id}\" bị trùng."));
        }
        return index;
    }

    private static bool IsSnakeCase(string id) =>
        id.Length > 0 && char.IsAsciiLetterLower(id[0]) && id.All(c => char.IsAsciiLetterLower(c) || char.IsAsciiDigit(c) || c == '_');
}

internal sealed record DataSources(
    CanBang CanBang,
    ThoiTiet ThoiTiet,
    Thuyen Thuyen,
    List<Source<CapLang>> CapLang,
    List<Source<Mon>> Mon,
    List<Source<CongCu>> CongCu,
    List<Source<Ca>> Ca,
    List<Source<ODat>> ODat,
    List<Source<TaiNguyen>> TaiNguyen,
    List<Source<CongTrinh>> CongTrinh,
    List<Source<Cay>> Cay,
    List<Source<NenHoang>> NenHoang,
    List<Source<VatNuoi>> VatNuoi,
    List<Source<DanLang>> DanLang,
    List<Source<BanDo>> BanDo,
    BanChoi BanChoi,
    DangNguoi DangNguoi,
    List<Source<NgayHoi>> NgayHoi,
    List<Source<LoiNho>> LoiNho,
    List<Source<MachChuyen>> MachChuyen,
    List<Source<NhiemVu>> NhiemVu,
    List<Source<ViecNgay>> ViecNgay,
    List<Source<ViecChung>> ViecChung,
    List<Source<MonAn>> MonAn,
    List<Source<ThuRung>> ThuRung,
    List<Source<DoNghe>> DoNghe,
    List<Source<TayNghe>> TayNghe,
    List<Source<ChuyenNgay>> ChuyenNgay);
