using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>Ô màu của dân làng, hàng đang gánh trên đầu, và xe trâu theo sau người vừa dọn về. Người đang ở trong nhà thì không vẽ.</summary>
public partial class VillagerView : Node2D
{
    private const int SizePx = 10, CartPx = 12, LoadPx = 6;

    private GameData _data = null!;
    private DisplayData _display = null!;
    private ISimulation? _sim;
    private float _part;

    public void Setup(GameData data, DisplayData display, ISimulation sim) => (_data, _display, _sim) = (data, display, sim);

    /// <param name="part">Đã qua mấy phần của bước hiện tại, từ 0 tới 1, để hình đi mượt giữa hai bước.</param>
    public void ShowAt(float part)
    {
        _part = part;
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_sim == null) return;
        foreach (TrangThaiDanLang v in _sim.Region.DanLang)
        {
            if (_sim.IsHome(v)) continue;
            Vector2 way = new(v.OToi.X - v.O.X, v.OToi.Y - v.O.Y);
            float walked = v.BuocDi == 0 ? 0 : (v.BuocDi - 1 + _part) / _data.CanBang.BuocMoiO;
            Vector2 center = (new Vector2(v.O.X + 0.5f, v.O.Y + 0.5f) + way * walked) * WorldView.TilePx;
            if (v.MoiVe) DrawSquare(center - way * WorldView.TilePx, CartPx, "xe_trau");
            DrawSquare(center, SizePx, v.Loai);
            if (v.Viec is { TrangThai: TrangThaiViec.DangGanh } job)
                DrawSquare(center - new Vector2(0, (SizePx + LoadPx) / 2 + 1), LoadPx, $"mon.{job.Mon}");
        }
    }

    private void DrawSquare(Vector2 center, int size, string color) =>
        DrawRect(new Rect2(center - new Vector2(size, size) / 2, size, size), new Color(_display.MauTam[color]));
}
