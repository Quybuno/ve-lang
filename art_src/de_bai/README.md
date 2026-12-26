# Đề bài lô hình 1

Bản 26/12/2026. Mười bốn hình để gần kín vùng Làng cũ. Mọi đề bài là `[đề xuất]` cho tới khi chủ dự án duyệt. Ai làm bước nào: `docs/ART_WORKFLOW.md`.

## Luật chung cho mọi hình trong lô

1. Đọc theo thứ tự: tệp này, đề bài của hình, rồi mục 1, 2, 4 của `docs/ART_UI_SPEC.md`.
2. **Lượt vẽ.** Trong lời giao việc không có câu "Đã duyệt tối đa N lượt" thì chỉ báo cần mấy lượt, bằng công cụ nào, rồi dừng. Có câu đó thì không vẽ quá N lượt.
3. **Nét.** Theo các hình đã duyệt trong `game/art/`. Mỗi đề bài ghi hình nào làm mẫu.
4. **Tọa độ** trong đề bài tính bằng px từ góc trên trái của tệp, đếm từ 0; `28..35` là gồm cả hai đầu.
5. PNG RGBA. Mỗi điểm ảnh hoặc đặc hẳn hoặc trong suốt hẳn. Chỉ dùng màu ghi trong đề bài và màu viền `#2A1A12`. Công cụ vẽ ra màu khác thì đổi về màu gần nhất trong đề bài.
6. Vật đứng có viền ngoài 1 px, chạm cạnh dưới của tệp. Sáng từ trên bên trái. Không vẽ bóng đổ trên đất.
7. Trong hình không có chữ, không có người, không có nền cỏ.
8. Chỉ ghi vào `game/art/` và `art_src/`, trên nhánh `art/<tên>` tạo từ `dev`. Không sửa mã, JSON, kiểm thử. Ảnh gốc của công cụ vẽ để ở `art_src/goc/`.
9. Vẽ xong thì chạy `dotnet test tests/VeLang.Tests --filter ArtTests`, rồi báo: số lượt đã dùng, tệp đã ghi, chỗ nào chưa đúng đề bài. Không tự gộp vào `dev`.

## Danh sách, theo thứ tự nên vẽ

| # | Hình | Đề bài | Kích thước tệp | Lượt, ước tính |
|---|---|---|---|---|
| 1 | Nhà mình | [nha_nguoi_choi.xong](nha_nguoi_choi.xong.md) | 80 × 64 | 1 |
| 2 | Nhà bà Tơ | [nha_ba_to.xong](nha_ba_to.xong.md) | 80 × 64 | 1 |
| 3 | Cây đa | [cay_da](cay_da.md) | 96 × 96 | 1 |
| 4 | Lũy tre | [luy_tre](luy_tre.md) | 96 × 32 | 1 |
| 5 | Ruộng | [ruong](ruong.md) | 64 × 64 | 1 |
| 6 | Sông | [song](song.md) | 64 × 64 | 1 |
| 7 | Bà Tơ | [ba_to](ba_to.md) | 96 × 128 | 2 |
| 8 | Chú Kha | [chu_kha](chu_kha.md) | 96 × 128 | 2 |
| 9 | Cô Mây | [co_may](co_may.md) | 96 × 128 | 2 |
| 10 | Gà | [ga](ga.md) | 16 × 16 | 1 |
| 11 | Chuồng gà | [chuong_ga.xong](chuong_ga.xong.md) | 64 × 48 | 1 |
| 12 | Giếng | [gieng.xong](gieng.xong.md) | 32 × 40 | 1 |
| 13 | Kho nhỏ | [kho_nho.xong](kho_nho.xong.md) | 64 × 48 | 1 |
| 14 | Kho thóc | [kho_thoc.xong](kho_thoc.xong.md) | 80 × 64 | 1 |

Cộng 17 lượt nếu không phải vẽ lại. Số lượt lấy từ ước tính của lô thử nét, Antigravity phải báo lại trước khi vẽ.

## Việc của engine đi kèm

Hình 13 và 14 chỉ gộp sau khi Claude Code sửa chỗ vẽ cột hàng: hiện `StandingView.DrawStock` trải cột hàng kín bề ngang nền kho, nên sẽ đè lên mái và cột. Hai đề bài đó ghi sẵn khung để hàng mới.

## Cách giao qua Antigravity CLI

Chạy từ thư mục gốc của repo. Lần đầu chỉ hỏi giá:

```bash
agy -p "Đọc art_src/de_bai/README.md và art_src/de_bai/cay_da.md. Chỉ báo giá, chưa vẽ." --print-timeout 10m
```

Chủ dự án đồng ý rồi mới giao vẽ, ghi đúng số lượt được duyệt:

```bash
agy -p "Đọc art_src/de_bai/README.md và art_src/de_bai/cay_da.md rồi làm theo. Đã duyệt tối đa 2 lượt." --print-timeout 30m
```

Chạy kiểu này thì Antigravity không hỏi lại được. Việc nào cần xin phép mà chưa cho sẵn thì bị bỏ qua, dù lệnh vẫn báo chạy xong. Vì vậy phải đọc lời báo và xem tệp có thật hay không.
