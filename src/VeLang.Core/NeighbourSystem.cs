using VeLang.Data;

namespace VeLang.Core;

/// <summary>
/// Chuyện giữa người chơi và hàng xóm là người chơi máy: quen dần, họ nhớ gì, nhờ thì có khi bị từ chối, và thỉnh thoảng họ xin lại.
/// Đi đứng làm lụng là việc của <see cref="CompanionSystem"/>.
/// </summary>
internal sealed class NeighbourSystem(GameData data, GameState game, List<IGameEvent> events)
{
    /// <summary>Đứng cách chừng này ô thì nói chuyện được.</summary>
    private const int Reach = 2;

    /// <summary>Mỗi người nhớ chừng này chuyện gần nhất.</summary>
    public const int Memories = 5;

    /// <summary>Các bậc: chưa quen mặt, biết tên, quen, thân.</summary>
    public const int Stranger = 0, Known = 1, Close = 3;

    private QuenLuat Rules => data.BanChoi.Quen;

    public TrangThaiBanChoi? Find(string id) => game.BanChoiList.Find(b => b.Id == id);

    public bool IsNear(TrangThaiBanChoi b) => (b.Than.LangId, b.Than.VungId) == (game.NguoiChoi.LangId, game.NguoiChoi.VungId)
        && Math.Max(Math.Abs(b.Than.X - game.NguoiChoi.X), Math.Abs(b.Than.Y - game.NguoiChoi.Y)) <= Reach;

    /// <summary>Người đứng gần nhất, đủ gần để nói chuyện.</summary>
    public string? Here() => game.BanChoiList.Where(IsNear)
        .MinBy(b => Math.Pow(b.Than.X - game.NguoiChoi.X, 2) + Math.Pow(b.Than.Y - game.NguoiChoi.Y, 2))?.Id;

    /// <summary>Chưa nói chuyện lần nào thì chưa biết tên, dù đã tưới ruộng hộ.</summary>
    public int LevelOf(TrangThaiBanChoi b) => b.QuanHe is not { NgayNoi: > 0 } bond ? Stranger : Known + Rules.Muc.Count(need => bond.Diem >= need);

    private ClockTime Now => new(data.CanBang.GioDay.Minutes + game.BuocTrongNgay / data.CanBang.BuocMoiPhutGame);

    // ---- Chuyện trò ----

    public void Greet(TrangThaiBanChoi b)
    {
        QuanHe bond = b.QuanHe ?? new QuanHe();
        if (bond.NgayNoi != game.Ngay) bond = bond with { Diem = bond.Diem + Rules.DiemNoi, NgayNoi = game.Ngay };
        KyNiem? told = bond.KyNiem?.LastOrDefault(m => !m.DaNhac);
        if (told != null) bond = bond with { KyNiem = [.. bond.KyNiem!.Select(m => m == told ? m with { DaNhac = true } : m)] };
        b.QuanHe = bond;
        events.Add(new CompanionGreeted(b.Id, told));
    }

    public bool CanGift(TrangThaiBanChoi b) => game.NguoiChoi.Tay != null && b.QuanHe?.NgayTang != game.Ngay && IsNear(b);

    /// <summary>Tặng một phần hàng đang ôm. Hàng sang kho riêng của họ.</summary>
    public void Gift(TrangThaiBanChoi b)
    {
        SoHang hand = game.NguoiChoi.Tay!;
        game.NguoiChoi.Tay = hand.So > 1 ? hand with { So = hand.So - 1 } : null;
        b.KhoRieng[hand.Mon] = b.KhoRieng.GetValueOrDefault(hand.Mon) + 1;
        bool liked = data.BanChoi.PersonOf(b.Id).Qua?.Contains(hand.Mon) == true;
        QuanHe bond = b.QuanHe ?? new QuanHe();
        b.QuanHe = Remember(bond with { Diem = bond.Diem + (liked ? Rules.DiemThich : Rules.DiemTang), NgayTang = game.Ngay }, Memory.Gift, hand.Mon);
        events.Add(new CompanionGifted(b.Id, hand.Mon, liked));
    }

    /// <summary>Người chơi vừa tưới một ô trên đất của ai.</summary>
    public void Watered(Tile t)
    {
        foreach (TrangThaiBanChoi b in game.BanChoiList)
        {
            if (data.BanChoi.PlotOf(b.Id)?.Khu.Contains(t) != true) continue;
            QuanHe bond = b.QuanHe ?? new QuanHe();
            if (bond.NgayTuoi != game.Ngay) b.QuanHe = Remember(bond with { Diem = bond.Diem + Rules.DiemTuoi, NgayTuoi = game.Ngay }, Memory.Water, null);
        }
    }

    /// <summary>Trùng loại và trùng món thì chỉ ghi lại ngày mới.</summary>
    private QuanHe Remember(QuanHe bond, string kind, string? item)
    {
        KyNiem[] kept = [.. (bond.KyNiem ?? []).Where(m => m.Loai != kind || m.Mon != item), new KyNiem(kind, item, game.Ngay, DaNhac: false)];
        return bond with { KyNiem = [.. kept.TakeLast(Memories)] };
    }

    // ---- Nhờ vả ----

    /// <summary>Lý do đầu tiên khiến họ chưa nhận lời.</summary>
    public Result CheckAsk(TrangThaiBanChoi b, string wish, bool hasHouse)
    {
        NguoiBanChoi who = data.BanChoi.PersonOf(b.Id);
        if (b.QuanHe?.NgayGiup == game.Ngay) return Result.DA_GIUP;
        if (!hasHouse) return Result.CHUA_CO_NHA;
        if (LevelOf(b) < who.CanQuen) return Result.CHUA_QUEN;
        if (who.Ranh is [var from, var to] && (Now < from || Now >= to)) return Result.CHUA_RANH;
        if (who.KhongNhan?.Contains(wish) == true && LevelOf(b) < Close) return Result.KHONG_THICH;
        return (b.QuanHe?.NoCong ?? 0) >= who.ChoNo ? Result.NO_CONG : Result.OK;
    }

    /// <summary>Chỉ gọi khi <see cref="CheckAsk"/> trả về OK.</summary>
    public void Accept(TrangThaiBanChoi b, string wish)
    {
        QuanHe bond = b.QuanHe ?? new QuanHe();
        b.QuanHe = Remember(bond with { NgayGiup = game.Ngay, NoCong = bond.NoCong + 1 }, Memory.Helped, wish);
        (b.Nho, b.GiupDen) = (wish, game.BuocTrongNgay + Rules.GioGiup * 60 * data.CanBang.BuocMoiPhutGame);
    }

    // ---- Họ xin ----

    /// <summary>Người chơi đưa được chừng này món đang xin, từ tay mình hoặc từ kho làng.</summary>
    public int Offer(TrangThaiBanChoi b, VillageStock stock) => b.Xin is not { } wanted || !IsNear(b) ? 0
        : Math.Min(wanted.So, game.NguoiChoi.Tay is { } hand && hand.Mon == wanted.Mon ? hand.So : stock.InStock(wanted.Mon));

    public void Give(TrangThaiBanChoi b, VillageStock stock)
    {
        SoHang wanted = b.Xin!;
        int amount = Offer(b, stock);
        if (game.NguoiChoi.Tay is { } hand && hand.Mon == wanted.Mon) game.NguoiChoi.Tay = hand.So > amount ? hand with { So = hand.So - amount } : null;
        else stock.Take(new Dictionary<string, int> { [wanted.Mon] = amount });
        b.KhoRieng[wanted.Mon] = b.KhoRieng.GetValueOrDefault(wanted.Mon) + amount;
        b.Xin = wanted.So > amount ? wanted with { So = wanted.So - amount } : null;
        QuanHe bond = b.QuanHe ?? new QuanHe();
        // Đưa đủ mới tính là trả một công, đưa từng phần thì họ vẫn nhớ.
        if (b.Xin == null) bond = bond with { Diem = bond.Diem + Rules.DiemGiup, NoCong = bond.NoCong - 1 };
        b.QuanHe = Remember(bond, Memory.Given, wanted.Mon);
        events.Add(new CompanionGiven(b.Id, wanted.Mon, amount));
    }

    /// <summary>Sáng ra nhiều nhất một người xin thêm, mỗi ngày tới lượt người khác.</summary>
    /// <param name="lacking">Món mà căn nhà kế tiếp của người này còn thiếu, null nếu không thiếu gì.</param>
    public void Morning(Func<TrangThaiBanChoi, SoHang?> lacking)
    {
        foreach (TrangThaiBanChoi b in game.BanChoiList)
            if (b.Xin != null && lacking(b)?.Mon != b.Xin.Mon) b.Xin = null;
        for (int i = 0; i < game.BanChoiList.Count; i++)
        {
            TrangThaiBanChoi b = game.BanChoiList[(game.Ngay + i) % game.BanChoiList.Count];
            if (b.Xin != null || lacking(b) is not { } short_) continue;
            b.Xin = short_ with { So = Math.Min(short_.So, Rules.XinNhieuNhat) };
            events.Add(new CompanionRequested(b.Id, b.Xin.Mon, b.Xin.So));
            return;
        }
    }
}
