using System.Text.RegularExpressions;
using VeLang.Data;

namespace VeLang.Tests;

/// <summary>
/// <c>data/tieng.json</c> khớp với các tệp trong <c>game/audio</c>, và tệp nào cũng có ghi nguồn. Phải soát ở đây, vì sai tên thì
/// game không báo gì, chỉ im lặng.
/// </summary>
public partial class SoundTests
{
    private static readonly string Folder = Path.Combine(RealData.RepoFolder, "game", "audio");
    private static readonly GameData Data = GameData.Load(RealData.Files());

    private static string[] FilesOnDisk() => [.. Directory.EnumerateFiles(Folder, "*.ogg").Select(f => Path.GetFileNameWithoutExtension(f)).Order(StringComparer.Ordinal)];

    [Fact]
    public void Every_named_file_exists_and_every_file_is_used() =>
        Assert.Equal(FilesOnDisk(), SoundData.Load(RealData.Files(), Data).Files.Order(StringComparer.Ordinal));

    [Fact]
    public void Every_file_has_a_source_and_a_licence()
    {
        string[] listed = [.. SourceRow().Matches(File.ReadAllText(Path.Combine(Folder, "NGUON.md"))).Select(m => m.Groups[1].Value)];
        Assert.Equal(FilesOnDisk(), listed.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Music_plays_at_every_hour()
    {
        SoundData sounds = SoundData.Load(RealData.Files(), Data);
        for (int minute = Data.CanBang.GioDay.Minutes; minute <= Data.CanBang.GioDung.Minutes; minute++)
            Assert.Contains(sounds.Nhac.Bai, song => song.Khi?.Fits(new ClockTime(minute), raining: false, "lang_cu", "xuan") ?? true);
    }

    [Theory]
    [InlineData("17:59", false, "lang_cu", false)]
    [InlineData("18:00", false, "lang_cu", true)]
    [InlineData("19:59", false, "lang_cu", true)]
    [InlineData("20:00", false, "lang_cu", false)]
    [InlineData("19:00", true, "lang_cu", false)]
    [InlineData("19:00", false, "bai_song", false)]
    public void Condition_checks_time_rain_and_region(string now, bool raining, string region, bool fits) =>
        Assert.Equal(fits, new KhiPhat(Time("18:00"), Time("20:00"), Mua: false, Vung: "lang_cu").Fits(Time(now), raining, region, "xuan"));

    [Fact]
    public void Night_sound_goes_on_when_the_clock_stops_at_midnight() =>
        Assert.True(new KhiPhat(Time("19:00"), Time("24:00")).Fits(Time("24:00"), raining: false, "lang_cu", "ha"));

    /// <summary>Tiếng và dáng bổ tới của người chơi cùng lấy nhịp ở đây.</summary>
    [Fact]
    public void Only_work_with_a_beat_strikes_again()
    {
        SoundData sounds = SoundData.Load(RealData.Files(), Data);
        Assert.Equal(30, sounds.StepsBetween("chat_cay", stepsPerSecond: 60));
        Assert.Null(sounds.StepsBetween("cat_co", stepsPerSecond: 60));
        Assert.Null(sounds.StepsBetween("viec_khong_co", stepsPerSecond: 60));
        // Nhịp ngắn hơn một bước thì vẫn phải là một bước, không được là 0.
        Assert.Equal(1, sounds.StepsBetween("chat_cay", stepsPerSecond: 1));
    }

    [Theory]
    [InlineData("\"lam.chat_cay\"", "\"lam.chat_da\"", "tieng.lam.chat_da")]
    [InlineData("\"buoc.co\"", "\"buoc.song\"", "tieng.buoc.song")]
    [InlineData("\"vung\": \"bai_song\"", "\"vung\": \"bai_bien\"", "nen[3].khi.vung")]
    [InlineData("\"trong_mua\": \"ha\"", "\"trong_mua\": \"mua_xuan\"", "diem[6].khi.trong_mua")]   // mùa chưa có trong game
    [InlineData("\"vat_nuoi\": \"ga\"", "\"vat_nuoi\": \"bo\"", "diem[3].gan.vat_nuoi")]
    [InlineData("\"cach\": [7, 20]", "\"cach\": [20, 7]", "diem[0].cach")]
    [InlineData("\"nghi\": [60, 150]", "\"nghi\": [60]", "nhac.nghi")]
    [InlineData("\"tu\": \"13:00\", \"den\": \"19:00\"", "\"tu\": \"13:00\", \"den\": \"12:00\"", "nhac.bai[1].khi.den")]
    [InlineData("\"nhip\": 0.5", "\"nhip\": 0", "tieng.lam.chat_cay.nhip")]
    [InlineData("\"nhip\": 0.5", "\"nhjp\": 0.5", "nhjp")]
    public void Wrong_value_is_reported_with_file_and_key(string right, string wrong, string key)
    {
        Dictionary<string, string> files = RealData.Files();
        Assert.Contains(right, files["data/tieng.json"]);
        files["data/tieng.json"] = files["data/tieng.json"].Replace(right, wrong);
        DataException e = Assert.Throws<DataException>(() => SoundData.Load(files, Data));
        Assert.Contains("data/tieng.json", e.Message);
        Assert.Contains(key, e.Message);
    }

    private static ClockTime Time(string text) => new(int.Parse(text[..2]) * 60 + int.Parse(text[3..]));

    [GeneratedRegex(@"^\| `(\w+)\.ogg` \| [^|]+ \| [^|]+ \|\r?$", RegexOptions.Multiline)]
    private static partial Regex SourceRow();
}
