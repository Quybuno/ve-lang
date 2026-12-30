using VeLang.Data;

namespace VeLang.Core;

/// <summary>Thân thiết với dân làng: mỗi người mỗi ngày nhận một món, điểm chỉ tăng, đủ điểm thì lên mức.</summary>
internal sealed class FriendshipSystem(GameData data, GameState game, List<IGameEvent> events)
{
    /// <summary>Đếm từ 0 là chưa thân.</summary>
    public int LevelOf(string person) => Of(person) is { } bond ? data.CanBang.ThanThiet.LevelAt(bond.Diem) : 0;

    /// <summary>Hôm nay người này còn nhận quà, và món này không phải đồ cũ đang có người chờ.</summary>
    public bool Accepts(string person, string item) => Of(person)?.NgayTang != game.Ngay && !data.DanLang.Values.Any(d => d.NhanDoCu?.Contains(item) == true);

    /// <summary>Chỉ gọi khi <see cref="Accepts"/>.</summary>
    public void Receive(string person, string item) => Receive(person, item, data.DanLang[person].Thich?.Contains(item) == true);

    /// <summary>Như trên, cho người không phải dân làng, như người ở phố.</summary>
    public void Receive(string person, string item, bool liked)
    {
        ChiSoThanThiet rules = data.CanBang.ThanThiet;
        events.Add(new GiftGiven(person, item, liked));
        Raise(person, liked ? rules.DiemThich : rules.DiemKhac, game.Ngay);
    }

    /// <summary>Thân thêm nhờ việc khác, không tính là đã tặng quà hôm nay.</summary>
    public void AddPoints(string person, int points) => Raise(person, points, Of(person)?.NgayTang ?? 0);

    private void Raise(string person, int points, int giftDay)
    {
        int before = LevelOf(person), index = game.ThanThietList.FindIndex(t => t.Nguoi == person);
        ThanThiet bond = new(person, (index < 0 ? 0 : game.ThanThietList[index].Diem) + points, giftDay);
        if (index < 0) game.ThanThietList.Add(bond);
        else game.ThanThietList[index] = bond;
        if (LevelOf(person) > before) events.Add(new FriendshipRaised(person, LevelOf(person)));
    }

    /// <summary>Sáng nay người này để quà trước cửa nhà người chơi.</summary>
    public bool LeavesGiftToday(string person) => data.CanBang.ThanThiet.Moc is { } steps && LevelOf(person) >= steps.BieuQua && data.DanLang[person].Bieu != null && TurnOf(person, steps) == 0;

    /// <summary>Hôm nay người này muốn sang chơi, còn có đi được không thì xem lịch và trời.</summary>
    public bool WantsToCall(string person) => data.CanBang.ThanThiet.Moc is { } steps && LevelOf(person) >= steps.SangChoi && TurnOf(person, steps) == steps.CachNgay / 2;

    /// <summary>Mỗi người lệch nhau một ngày, để quà và khách rải đều. Suy từ ngày nên không phải lưu.</summary>
    private int TurnOf(string person, MocThan steps) => (game.Ngay + data.DanLang.Keys.Count(id => string.CompareOrdinal(id, person) < 0)) % steps.CachNgay;

    private ThanThiet? Of(string person) => game.ThanThietList.Find(t => t.Nguoi == person);
}
