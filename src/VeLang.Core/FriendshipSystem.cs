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
    public void Receive(string person, string item)
    {
        ChiSoThanThiet rules = data.CanBang.ThanThiet;
        bool liked = data.DanLang[person].Thich?.Contains(item) == true;
        int before = LevelOf(person), index = game.ThanThietList.FindIndex(t => t.Nguoi == person);
        ThanThiet bond = new(person, (index < 0 ? 0 : game.ThanThietList[index].Diem) + (liked ? rules.DiemThich : rules.DiemKhac), game.Ngay);
        if (index < 0) game.ThanThietList.Add(bond);
        else game.ThanThietList[index] = bond;
        events.Add(new GiftGiven(person, item, liked));
        if (LevelOf(person) > before) events.Add(new FriendshipRaised(person, LevelOf(person)));
    }

    private ThanThiet? Of(string person) => game.ThanThietList.Find(t => t.Nguoi == person);
}
