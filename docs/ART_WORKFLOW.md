# Về Làng: ART_WORKFLOW

Bản 26/12/2026. Ai làm phần nào của hình, và hình đi từ ý tưởng vào game ra sao. Hình phải trông thế nào: `ART_UI_SPEC.md`. Tên tệp và kích thước: mục 7 của `MILESTONE_2_PLAN.md`. Nhãn trạng thái: xem đầu `GDD.md`.

Chủ dự án đã chốt: Claude Code làm engine; đồ họa, bố cục và nhân vật do Gemini, Antigravity và Claude cùng làm. Cách chia nhỏ giữa ba bên dưới đây là `[đề xuất]`.

## 1. Ai làm gì

| Vai | Làm | Giao ra | Không làm |
|---|---|---|---|
| **Gemini**: phác ý tưởng | Dáng nhân vật, dáng nhà, không khí từng khu, phác màn hình | Ảnh mẫu trong `art_src/mau/` | Hình cuối đưa vào game |
| **Antigravity**: dựng hình | Vẽ hình cuối bằng PixelLab, SpriteAI; xếp bố cục bản đồ và màn hình; ghép thử trong Godot | PNG trong `game/art/`, bản bố cục trong `art_src/bo_cuc/` | Sửa mã C#, JSON |
| **Claude**: chỉnh và soát hình | Viết đề bài cho từng hình; đưa màu về bảng màu, cắt khung, xếp dáng đi; soát trước khi gộp | Đề bài trong `art_src/de_bai/`, PNG đã chỉnh, nhận xét | Tự đổi nét đã duyệt |
| **Claude Code**: engine | Toàn bộ mã, JSON, kiểm thử, chỗ cắm hình; đưa bố cục đã duyệt vào bản đồ và màn hình | `src/`, `game/scripts/`, `game/scenes/`, `game/data/`, `tests/` | Vẽ hình mới |
| **Chủ dự án** | Chọn mẫu, duyệt nét, duyệt lượt vẽ | Lời duyệt | |

- Ảnh Gemini không đưa thẳng vào game: điểm ảnh của nó thường to nhỏ không đều và lẫn nhiều màu ngoài bảng. Chỉ dùng làm mẫu để vẽ lại.
- Claude và Claude Code có thể là cùng một công cụ. Mỗi phiên chỉ nhận một vai, và nói rõ vai đó khi bắt đầu.

## 2. Đường đi của một hình

1. **Đề bài.** Claude viết `art_src/de_bai/<tên hình>.md`: tên tệp, kích thước, dải màu, thứ phải có, thứ cấm vẽ.
2. **Mẫu.** Gemini phác 2 tới 4 mẫu, chủ dự án chọn một. Hình cùng loại với hình đã duyệt thì bỏ bước này, dùng luôn hình cũ làm mẫu.
3. **Vẽ.** Antigravity báo số lượt cần dùng và chờ chủ dự án đồng ý, rồi mới vẽ.
4. **Chỉnh.** Claude đưa màu về bảng màu, cắt đúng khung, xếp đúng thứ tự hình.
5. **Soát.** Chạy `dotnet test tests/VeLang.Tests --filter ArtTests`, rồi xem hình trong game cạnh các hình đã duyệt.
6. **Duyệt.** Chủ dự án xem ảnh chụp trong game. Được thì gộp vào `dev`.

Bố cục bản đồ đi tương tự: Antigravity giao ảnh và danh sách tọa độ ô theo mục 3 của `ART_UI_SPEC.md`, Claude Code nhập vào `tools/ban_do/lang_goc/` rồi chạy `node tools/ban_do/rong.js` và chạy kiểm thử. Bố cục màn hình ghi khung `(x, y) rộng × cao` như mục 6 của tệp đó, Claude Code dựng bằng mã.

## 3. Nét chuẩn

Năm hình ở lô thử nét trên `dev` là mẫu cho mọi hình sau: `nha_tranh.xong`, `cay_go`, `co`, `duong_dat`, `nguoi_choi`. Đưa hình gần loại nhất vào làm mẫu khi vẽ. Hình mới đặt cạnh năm hình này mà lạc nét thì vẽ lại, dù bản thân nó đẹp.

Danh sách soát, thiếu một ý là chưa đạt:

- [ ] Đúng tên, đúng kích thước, nền trong suốt nếu là vật đứng.
- [ ] Chỉ dùng màu trong mục 4 và màu viền ở mục 1 của `ART_UI_SPEC.md`; không có điểm ảnh nửa trong suốt.
- [ ] Viền ngoài 1 px, sáng từ trên bên trái, góc nhìn chếch 3/4.
- [ ] Không có thứ nào trong danh sách cấm ở mục 2 của `ART_UI_SPEC.md`.
- [ ] Người: bốn hướng cùng một dáng, cùng màu áo và tóc; chân đứng đúng giữa cạnh dưới.
- [ ] Không dùng hình của game khác làm mẫu, không ghi tên game khác trong câu lệnh vẽ.

## 4. Tránh giẫm chân nhau

- Hình làm ở nhánh `art/<tên>`, tạo từ `dev`, chỉ đụng tới `game/art/` và `art_src/`. Mã làm ở `feature/<tên>`.
- Mỗi lúc chỉ một công cụ sửa trong một thư mục làm việc. Muốn chạy song song thì mỗi bên một thư mục, tạo bằng `git worktree`.
- `art_src/` nằm ngoài `game/` để Godot không đóng gói ảnh mẫu vào bản phát hành.
- Commit PNG kèm tệp `.import` mà Godot tạo ra.
- Cần tên hình mới hoặc kích thước khác thì ghi vào đề bài và nhờ Claude Code sửa chỗ cắm trước, không tự đổi `ArtTests`.
