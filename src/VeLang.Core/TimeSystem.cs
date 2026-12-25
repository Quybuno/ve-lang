using VeLang.Data;

namespace VeLang.Core;

/// <summary>Đồng hồ trong ngày. Tới <c>gio_dung</c> thì đứng yên, không phạt gì.</summary>
internal sealed class TimeSystem(GameData data, GameState state)
{
    public bool DayIsOver => state.BuocTrongNgay >= data.CanBang.BuocMoiNgay;

    public ClockTime Now => data.CanBang.TimeAt(state.BuocTrongNgay);

    public void Step()
    {
        if (!DayIsOver) state.BuocTrongNgay++;
    }

    public void StartNextDay()
    {
        state.Ngay++;
        state.BuocTrongNgay = 0;
    }
}
