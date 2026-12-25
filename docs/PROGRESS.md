# Về Làng: PROGRESS

Trạng thái các đầu việc ở mục 5 của `MILESTONE_1_PLAN.md`. Cập nhật sau mỗi đầu việc.

| Đầu việc | Trạng thái | Ghi chú |
|---|---|---|
| T0. Khung dự án | Xong 25/12/2026 | Có kiểm thử giữ ranh giới bốn lớp (`LayerTests`); đã chạy cảnh trống bằng Godot 4.8 trên Linux, chế độ không màn hình |
| T1. Dữ liệu | Xong 25/12/2026 | `GameData.Load`, `DisplayData.Load`; kiểm thử sửa sai từng id trong các tệp luật (`DataTests`) |
| T2. Bản đồ và đi lại | Xong 25/12/2026 | `VillageMap`, `MovementSystem`; đã chạy game thật trên Linux và bấm phím thử (`MovementTests`) |
| T3. Đồng hồ và ngủ | Chưa làm | |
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

- Việc kế tiếp: gộp `feature/t2-ban-do-di-lai` vào `dev`, rồi làm T3 trên nhánh `feature/` mới tách từ `dev`.
- Nhánh: `dev` gom các đầu việc đã xong; mỗi đầu việc một nhánh `feature/<tên>`; `deploy` để phát hành, chưa tạo.
- Chưa thử trên Windows. Mới chạy game trên Linux.
- `ISimulation` mới có `State`, `Map`, `Step`. Các hàm còn lại ở mục 2.4 của kế hoạch thêm dần theo đầu việc, `GameState` cũng vậy.
- MCP vẽ pixel art để dành cho Mốc 2; Mốc 1 chỉ dùng ô màu.
