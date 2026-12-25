# Về Làng: PROGRESS

Trạng thái các đầu việc ở mục 5 của `MILESTONE_1_PLAN.md`. Cập nhật sau mỗi đầu việc.

| Đầu việc | Trạng thái | Ghi chú |
|---|---|---|
| T0. Khung dự án | Xong 25/12/2026 | Có kiểm thử giữ ranh giới bốn lớp (`LayerTests`); đã chạy cảnh trống bằng Godot 4.8 trên Linux, chế độ không màn hình |
| T1. Dữ liệu | Xong 25/12/2026 | `GameData.Load`, `DisplayData.Load`; kiểm thử sửa sai từng id trong các tệp luật (`DataTests`) |
| T2. Bản đồ và đi lại | Xong 25/12/2026 | `VillageMap`, `MovementSystem`; đã chạy game thật trên Linux và bấm phím thử (`MovementTests`) |
| T3. Đồng hồ và ngủ | Xong 26/12/2026 | `TimeSystem`, `Execute`, `Check`, `PeekInteract`, `DrainEvents`; HUD giờ, ngày, viền ô phím E, câu hỏi trước khi ngủ; đã chạy game thật trên Windows và bấm phím thử (`TimeTests`) |
| T4. Hàng và kho | Chưa làm | |
| T5. Ngô và gà | Chưa làm | |
| T6. Dựng và dời nhà | Chưa làm | |
| T7. Dân làng về | Chưa làm | |
| T8. Chở hàng | Chưa làm | |
| T9. Lưu và nạp | Chưa làm | |
| T10. Bản chơi thử | Chưa làm | |

## Lệnh

Cần .NET SDK 10 và Godot 4.8 bản .NET. Chạy từ thư mục gốc của repo:

```bash
dotnet build VeLang.sln
```

```bash
dotnet test tests/VeLang.Tests
```

## Làm tiếp từ đâu

- Việc kế tiếp: làm T4 trên nhánh `feature/` mới tách từ `dev`. T3 đã gộp vào `dev`.
- Nhánh: `main` giữ tài liệu, định hướng và luật (quy ước ghi ở `CLAUDE.md`); `dev` gom các đầu việc đã xong; mỗi đầu việc một nhánh `feature/<tên>`; `deploy` để phát hành, chưa tạo.
- Định hướng rút từ Stardew Valley nằm ở `docs/STARDEW_RESEARCH.md` mục 1 và mục 8, đang chờ chủ dự án duyệt. Chưa duyệt thì vẫn làm theo `GDD.md`.
- Đã chạy game trên Linux (T2) và Windows 11 (T3). Trên Windows, nếu `dotnet` báo không có SDK dù đã cài thì bản x86 đang đứng trước trong PATH; đưa `C:\Program Files\dotnet\` lên trước `C:\Program Files (x86)\dotnet\`.
- `ISimulation` còn thiếu `Missing` và `Snapshot`; lệnh, mã kết quả, sự kiện ở mục 2.4 của kế hoạch thêm dần theo đầu việc, `GameState` cũng vậy.
- `Execute` đang coi mọi lệnh hợp lệ là đi ngủ, vì tới T3 phím E chỉ có việc `ngu`. T4 phải tách theo việc.
- MCP vẽ pixel art để dành cho Mốc 2; Mốc 1 chỉ dùng ô màu.
