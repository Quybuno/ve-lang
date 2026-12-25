using VeLang.Data;

namespace VeLang.Core;

/// <summary>Túi đồ nhẹ của người chơi: hạt giống, đồ cũ. Mỗi món một ô, theo thứ tự có được.</summary>
internal sealed class BagSystem(GameData data, TrangThaiNguoiChoi player, List<IGameEvent> events)
{
    /// <summary>Món này bỏ túi thay vì ôm trên tay.</summary>
    public bool Holds(string item) => data.Mon[item].Loai == RuleIds.DoNhe;

    /// <summary>Còn nhét thêm được bao nhiêu món này.</summary>
    public int RoomFor(string item)
    {
        ChiSoTui bag = data.CanBang.Tui;
        return Slot(item) is var slot and >= 0 ? bag.MoiLoai - player.TuiList[slot].So : player.TuiList.Count < bag.SoLoai ? bag.MoiLoai : 0;
    }

    /// <summary>Chỉ gọi khi <see cref="RoomFor"/> còn đủ.</summary>
    public void Add(string item, int amount)
    {
        int slot = Slot(item);
        SoHang now = new(item, amount + (slot < 0 ? 0 : player.TuiList[slot].So));
        if (slot < 0) player.TuiList.Add(now);
        else player.TuiList[slot] = now;
        events.Add(new BagChanged(item, now.So));
    }

    /// <summary>Chỉ gọi khi trong túi có đủ. Hết món đang chọn thì không chọn món nào nữa.</summary>
    public void Take(string item, int amount)
    {
        int slot = Slot(item);
        SoHang left = player.TuiList[slot] with { So = player.TuiList[slot].So - amount };
        if (left.So > 0) player.TuiList[slot] = left;
        else
        {
            player.TuiList.RemoveAt(slot);
            if (player.DangChon == item) player.DangChon = null;
        }
        events.Add(new BagChanged(item, left.So));
    }

    public bool CanSelect(string item) => Slot(item) >= 0;

    public void Select(string item) => player.DangChon = item;

    /// <summary>Món đầu tiên trong túi hợp với việc cần làm, món đang chọn được xét trước. Null nếu không có.</summary>
    public string? Pick(Func<string, bool> fits)
    {
        if (player.DangChon is { } selected && fits(selected)) return selected;
        return player.TuiList.Find(s => fits(s.Mon))?.Mon;
    }

    private int Slot(string item) => player.TuiList.FindIndex(s => s.Mon == item);
}
