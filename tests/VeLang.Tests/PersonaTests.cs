using VeLang.Core;
using VeLang.Data;

namespace VeLang.Tests;

/// <summary>
/// Hai mươi kiểu người chơi thử, mỗi người một ván hai tuần, để giữ những chỗ đã sửa sau lần đo ngày 26/12/2026. Số đo của họ là
/// suy đoán về người chơi, không thay được người thật.
/// </summary>
public class PersonaTests
{
    private static GameData Data { get; } = GameData.Load(RealData.Files());

    [Fact]
    public void Everyone_gets_the_first_household_and_always_an_answer()
    {
        PersonaDay[][] games = new PersonaDay[Persona.Twenty.Length][];
        Parallel.For(0, games.Length, i =>
        {
            PlayTrace trace = new($"{Persona.Twenty[i].Name}, {Persona.Twenty[i].Kind}");
            PersonaPlayer player = new(Data, Persona.Twenty[i], seed: 100 + i) { Trace = trace };
            games[i] = [.. player.Play(14)];
            // Muốn xem một ván trong game: GHI_VAN=thư_mục dotnet test, rồi chiếu lại như lời tả ở game/scripts/Replay.cs.
            if (Environment.GetEnvironmentVariable("GHI_VAN") is { } folder) trace.Save(Path.Combine(folder, $"{Persona.Twenty[i].Name}.txt"));
            StateCheck.Run(Data, player.Sim.State);
        });

        for (int i = 0; i < games.Length; i++)
        {
            string who = Persona.Twenty[i].Name;
            Assert.True(games[i].TakeWhile(d => !d.News.Contains("chu_kha về")).Sum(d => d.Minutes) <= 75, $"{who} đợi hộ đầu tiên quá lâu.");
            // Bấm vào thứ gì thấy được thì game cũng phải nói một câu.
            Assert.DoesNotContain(games[i].SelectMany(d => d.Refused.Keys), what => what.Contains("(im)"));
        }
        foreach (int day in Enumerable.Range(1, 14))
            Assert.True(games.Count(g => g[day - 1].News.Count == 0) <= games.Length / 4, $"Ngày {day}: quá nhiều người không thấy gì mới.");
    }

    [Fact]
    public void Looking_at_something_tells_what_it_is()
    {
        GameData data = GameData.Load(TestWorld.Files());
        Simulation sim = Simulation.NewGame(data);
        TrangThaiNguoiChoi player = sim.State.NguoiChoi;

        (player.X, player.Y, player.Huong) = (29.5, 8.5, Huong.Phai);
        Assert.Equal("cay_da", sim.LookingAt());

        (player.X, player.Y, player.Huong) = (5.5, 13.5, Huong.Xuong);
        Assert.Null(sim.LookingAt());

        sim.State.RuongList.Add(new TrangThaiRuong(new Tile(13, 14), "ngo", lon: 0, daTuoi: true));
        (player.X, player.Y) = (13.5, 13.5);
        Assert.Equal(RuleIds.CayDangLon, sim.LookingAt());

        sim.State.RuongList[0].DaTuoi = false;
        Assert.Null(sim.LookingAt());   // còn việc tưới thì phím E đã nói
    }
}
