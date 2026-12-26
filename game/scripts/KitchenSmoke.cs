using System.Collections.Generic;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Khói bếp trên mái những nhà có dân ở: vào giờ nấu cơm chiều, và một lúc từ khi hộ mới về tới cửa. Có hình <c>khoi_bep.png</c>
/// thì dùng, không thì vài ô màu bay lên.
/// </summary>
public sealed class KitchenSmoke(GameData data, ISimulation sim)
{
    private const string Key = "khoi_bep";
    private const int FrameWidth = 16, Puffs = 4, Rise = 22, RidgePx = 5;
    private const double WelcomeSeconds = 60, SecondsPerRise = 3, SecondsPerFrame = 0.2;

    /// <summary>Khói bốc ở phía phải mái, để không che cửa và tên người đứng trước cửa.</summary>
    private const float Across = 0.7f;

    private readonly HashSet<string> _arriving = [];
    private readonly Dictionary<int, int> _welcomed = [];
    private int _day, _steps;

    /// <summary>Gọi sau mỗi bước của lõi: ai vừa được chào ở cửa thì nhà người đó lên khói.</summary>
    public void OnStepped()
    {
        _steps++;
        if (_day != sim.State.Ngay)
        {
            _day = sim.State.Ngay;
            _arriving.Clear();
            _welcomed.Clear();
        }
        foreach (TrangThaiDanLang v in sim.Region.DanLang)
        {
            if (v.MoiVe && v.NoiChuyen == null) _arriving.Add(v.Loai);
            else if (_arriving.Remove(v.Loai)) _welcomed[v.Nha] = _steps + (int)(WelcomeSeconds * data.CanBang.BuocMoiGiay);
        }
    }

    /// <summary>Nhà này đang có bếp đỏ lửa.</summary>
    /// <param name="livedIn">Có dân hoặc người chơi máy ở. Nhà của chính người chơi thì không, vì họ đang ở ngoài đồng.</param>
    public bool RisesFrom(TrangThaiCongTrinh house, bool livedIn) => livedIn
        && (data.CanBang.GioKhoiBep.Contains(data.CanBang.TimeAt(sim.State.BuocTrongNgay)) || _welcomed.GetValueOrDefault(house.Id) > _steps);

    /// <param name="roof">Khung chữ nhật từ đỉnh mái xuống tới chân nhà.</param>
    public void Draw(CanvasItem on, Texture2D? picture, int houseId, Rect2 roof, Color color)
    {
        Vector2 from = new(Mathf.Round(roof.Position.X + roof.Size.X * Across), roof.Position.Y + RidgePx);
        // Mỗi nhà một nhịp, để cả làng không nhả khói đều tăm tắp.
        double time = (double)_steps / data.CanBang.BuocMoiGiay + houseId * 0.7;
        if (picture != null)
        {
            Pictures.DrawColumn(on, picture, (int)(time / SecondsPerFrame) % (picture.GetWidth() / FrameWidth), from);
            return;
        }
        for (int i = 0; i < Puffs; i++)
        {
            float age = (float)((time / SecondsPerRise + (double)i / Puffs) % 1);
            int size = 3 + (int)(age * 3);
            // Lên cao thì to ra, dạt theo gió và nhạt đi từng nấc, không chuyển màu mịn.
            Vector2 center = from + new Vector2(Mathf.Round(age * age * 8), -Mathf.Round(age * Rise));
            on.DrawRect(new Rect2((center - new Vector2(size, size) / 2).Round(), size, size), new Color(color, age < 0.4f ? 0.85f : age < 0.75f ? 0.6f : 0.3f));
        }
    }
}
