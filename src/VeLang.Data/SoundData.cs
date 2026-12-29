namespace VeLang.Data;

/// <summary>
/// Lúc nào phát tiếng gì, to chừng nào: <c>data/tieng.json</c>. Tách khỏi <see cref="GameData"/> để lõi không bao giờ thấy tiếng.
/// Mọi <c>am</c> tính bằng dB so với tệp gốc, 0 là giữ nguyên. Tên tệp không kèm đuôi, nằm ở <c>game/audio</c>.
/// </summary>
/// <param name="Tieng">Tiếng của một việc vừa xảy ra. Khóa có dạng ở <see cref="KnownKeys"/>; khóa nào không khai thì việc đó im lặng.</param>
/// <param name="Nen">Tiếng nền lặp mãi khi còn đúng lúc.</param>
/// <param name="Diem">Tiếng thỉnh thoảng mới có, như chim, gà, ếch.</param>
public sealed record SoundData(IReadOnlyDictionary<string, Tieng> Tieng, IReadOnlyList<TiengNen> Nen, IReadOnlyList<TiengDiem> Diem, NhacNen Nhac)
{
    internal const string File = "data/tieng.json";

    /// <summary>Đang làm việc này, việc này vừa có kết quả, chân đang bước trên nền này.</summary>
    public const string Lam = "lam.", Xong = "xong.", Buoc = "buoc.";

    /// <summary>Dân làng đang làm động tác này ở gần, như <c>deo_go</c>.</summary>
    public const string Dang = "dang.";

    public const string DatXuong = "dat_xuong", DatNha = "dat_nha", Xu = "xu", Nut = "nut", MoBang = "mo_bang", KhongDuoc = "khong_duoc", An = "an",
        Sang = "sang", NhaXong = "nha_xong", DanVe = "dan_ve", LenCap = "len_cap", DoCu = "do_cu", ThaCau = "tha_cau", CaCan = "ca_can", CauDuoc = "cau_duoc", DuocTang = "duoc_tang", VuotVe = "vuot_ve", ThanHon = "than_hon";

    /// <summary>Mọi tên tệp được nhắc tới, mỗi tên một lần.</summary>
    public IEnumerable<string> Files =>
        Tieng.Values.SelectMany(t => t.Tep).Concat(Nen.Select(n => n.Tep)).Concat(Diem.SelectMany(d => d.Tep)).Concat(Nhac.Bai.Select(b => b.Tep)).Distinct();

    /// <exception cref="DataException">Thiếu tệp, khóa lạ, hoặc nhắc tới id không có.</exception>
    public static SoundData Load(IReadOnlyDictionary<string, string> files, GameData data)
    {
        List<DataError> errors = [];
        SoundData? sounds = new JsonFiles(files, errors).Read<SoundData>(File);
        if (sounds == null) throw new DataException(errors);

        HashSet<string> known = [.. KnownKeys(data)], regions = [.. data.BanDo.Values.Select(m => m.VungId)];
        foreach ((string key, Tieng sound) in sounds.Tieng)
        {
            if (!known.Contains(key)) Add($"tieng.{key}", "Không có việc nào phát tiếng này.");
            if (sound.Tep.Count == 0) Add($"tieng.{key}.tep", "Phải có ít nhất một tệp.");
            if (sound.Nhip <= 0) Add($"tieng.{key}.nhip", "Phải lớn hơn 0.");
            if (sound.Tam <= 0) Add($"tieng.{key}.tam", "Phải lớn hơn 0.");
            if (sound.Cho < 0) Add($"tieng.{key}.cho", "Không được âm.");
        }
        for (int i = 0; i < sounds.Nen.Count; i++) CheckTime($"nen[{i}]", sounds.Nen[i].Khi);
        for (int i = 0; i < sounds.Diem.Count; i++)
        {
            TiengDiem call = sounds.Diem[i];
            if (call.Tep.Count == 0) Add($"diem[{i}].tep", "Phải có ít nhất một tệp.");
            CheckRange($"diem[{i}].cach", call.Cach);
            CheckTime($"diem[{i}]", call.Khi);
            if (call.Gan is not { } near) continue;
            if (((string?[])[near.VatNuoi, near.Dau, near.LoiDi]).Count(kind => kind != null) != 1) Add($"diem[{i}].gan", "Ghi đúng một trong vat_nuoi, dau, loi_di.");
            if (near.VatNuoi is { } animal && !data.VatNuoi.ContainsKey(animal)) Add($"diem[{i}].gan.vat_nuoi", $"Không có vật nuôi \"{animal}\".");
            if (near.Dau is { } sign && data.MachChuyen.GetValueOrDefault(sign)?.Dau == null) Add($"diem[{i}].gan.dau", $"Mạch chuyện \"{sign}\" không có dấu lạ.");
            if (near.LoiDi is { } way && !regions.Contains(way)) Add($"diem[{i}].gan.loi_di", $"Không có vùng \"{way}\".");
            if (near.Tam <= 0) Add($"diem[{i}].gan.tam", "Phải lớn hơn 0.");
        }
        CheckRange("nhac.nghi", sounds.Nhac.Nghi);
        for (int i = 0; i < sounds.Nhac.Bai.Count; i++) CheckTime($"nhac.bai[{i}]", sounds.Nhac.Bai[i].Khi);

        if (errors.Count > 0) throw new DataException(errors);
        return sounds;

        void Add(string key, string problem) => errors.Add(new DataError(File, key, problem));

        void CheckRange(string key, IReadOnlyList<double> range)
        {
            if (range is not [> 0, _] || range[0] > range[1]) Add(key, "Phải là hai số giây lớn hơn 0, số nhỏ trước.");
        }

        void CheckTime(string key, KhiPhat? when)
        {
            if (when?.Vung is { } region && !regions.Contains(region)) Add($"{key}.khi.vung", $"Không có vùng \"{region}\".");
            if (when?.TrongMua is { } season && !data.ThoiTiet.CacMua.Contains(season)) Add($"{key}.khi.trong_mua", $"Mùa \"{season}\" chưa có trong game.");
            if (when is { Tu: { } from, Den: { } to } && from >= to) Add($"{key}.khi.den", "Phải sau giờ bắt đầu.");
        }
    }

    /// <summary>Đang làm việc này thì cứ mấy bước của lõi lại kêu một nhát; null nếu chỉ kêu lúc bắt đầu.</summary>
    public int? StepsBetween(string action, int stepsPerSecond) =>
        Tieng.GetValueOrDefault(Lam + action)?.Nhip is { } seconds ? Math.Max(1, (int)Math.Round(seconds * stepsPerSecond)) : null;

    private static IEnumerable<string> KnownKeys(GameData data) =>
    [
        .. data.CanBang.GiayLam.Keys.Select(id => Lam + id),
        .. data.CanBang.GiayLam.Keys.Select(id => Xong + id),
        .. data.ODat.Values.Where(soil => soil.Di).Select(soil => Buoc + soil.Id),
        Dang + RuleIds.DungNha, Dang + RuleIds.Tuoi, Dang + RuleIds.Gat, .. data.DanLang.Values.SelectMany(d => d.ViecVat ?? []).Where(c => c.Dang != null).Select(c => Dang + c.Dang),
        DatXuong, DatNha, Xu, Nut, MoBang, KhongDuoc, An, Sang, NhaXong, DanVe, LenCap, DoCu, ThaCau, CaCan, CauDuoc, DuocTang, VuotVe, ThanHon,
    ];
}

/// <param name="Tep">Nhiều tệp thì mỗi lần lấy một, không lặp lại tệp vừa phát.</param>
/// <param name="Nhip">Việc kéo dài thì cứ chừng này giây phát lại một lần; không ghi thì chỉ phát lúc bắt đầu.</param>
/// <param name="Tam">Tiếng của người khác: xa chừng này ô thì hết nghe thấy.</param>
/// <param name="Cho">Chờ chừng này giây rồi mới phát, để không đè lên tiếng đi trước.</param>
public sealed record Tieng(IReadOnlyList<string> Tep, double Am, double? Nhip = null, double Cho = 0, double Tam = 8);

public sealed record TiengNen(string Tep, double Am, KhiPhat? Khi = null);

/// <param name="Cach">Nghỉ từ mấy tới mấy giây giữa hai lần.</param>
/// <param name="Gan">Chỉ nghe thấy khi đứng gần, càng xa càng nhỏ.</param>
public sealed record TiengDiem(IReadOnlyList<string> Tep, double Am, IReadOnlyList<double> Cach, KhiPhat? Khi = null, GanCho? Gan = null);

/// <summary>Tiếng phát ra từ đâu, ghi đúng một nơi.</summary>
/// <param name="Tam">Số ô, xa hơn thì không nghe thấy.</param>
/// <param name="VatNuoi">Từ chuồng của con vật này.</param>
/// <param name="Dau">Từ dấu lạ của mạch chuyện này, chỉ trong giờ của dấu.</param>
/// <param name="LoiDi">Từ lối sang vùng này.</param>
public sealed record GanCho(double Tam, string? VatNuoi = null, string? Dau = null, string? LoiDi = null);

/// <param name="Nghi">Khoảng lặng giữa hai bài, từ mấy tới mấy giây.</param>
public sealed record NhacNen(IReadOnlyList<double> Nghi, IReadOnlyList<TiengNen> Bai);

/// <summary>Điều kiện để phát. Không ghi mục nào thì mục đó thế nào cũng được.</summary>
/// <param name="Den">Không tính đúng giờ này, trừ 24:00 vì đồng hồ dừng ở đó.</param>
public sealed record KhiPhat(ClockTime? Tu = null, ClockTime? Den = null, bool? Mua = null, string? Vung = null, string? TrongMua = null)
{
    public bool Fits(ClockTime now, bool raining, string region, string season) =>
        now.IsWithin(Tu, Den)
        && (Mua is not { } rain || rain == raining) && (Vung == null || Vung == region) && (TrongMua == null || TrongMua == season);
}
