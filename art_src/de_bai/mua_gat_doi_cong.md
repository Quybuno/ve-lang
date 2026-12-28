# Đề bài: mùa gặt đổi công

Hình cho phần mới: thả vịt vào ruộng, tháo nước, cả làng đổi công gặt lúa rồi ăn bữa cơm mới, và hình nhỏ trên đầu cho biết dân đang thấy sao. Làm theo skill `.agents/skills/ve-hinh-ve-lang`. Mọi tệp để trong `game/art/`.

| Tệp | Kích thước | Phải có | Dải màu | Mẫu nét |
|---|---|---|---|---|
| `tam_trang.khat.png` | 16 × 16 | Bong bóng nghĩ màu giấy `#F7E8C2`, viền 1 px, đuôi nhỏ ở giữa cạnh dưới; trong đó là bát nước chè xanh | Vữa, tre tươi | `manh_giay.png` |
| `tam_trang.met.png` | 16 × 16 | Cùng bong bóng; trong đó là cái võng mắc giữa hai cọc | Tre khô, gỗ | như trên |
| `tam_trang.vui.png` | 16 × 16 | Cùng bong bóng; trong đó là một nốt nhạc | Gỗ tối | như trên |
| `hoi.mam_com.png` | 32 × 22 | Mâm cơm mới đặt trên chiếu: nồi cơm gạo mới còn bốc hơi, đĩa cá, đĩa rau luộc, bát đũa xếp quanh | Thóc, vữa, gạch sân, tre tươi | `hoi.mam_xoi.png`, `hoi.mam_qua.png` |
| `hoi.bo_lua.png` | 16 × 20 | Một bó lúa chín dựng đứng, buộc lạt ở giữa, bông trĩu sang hai bên | Lúa thu, mái tranh | `hoi.dong_lua.png` |
| `hoi.quang_ganh.png` | 32 × 20 | Đôi quang gánh đặt xuống đất, hai thúng đầy lúa, đòn gánh gác ngang | Tre khô, lúa thu | `hoi.dong_lua.png` |
| `ruong_rao.png` | 32 × 16, hai ô 16 × 16 | Mặt ruộng vừa tháo nước: bùn sẫm còn ướt, vài vệt nước mảnh, vết chân; lấp kín cả ô, ghép cạnh nhau không lộ đường kẻ | Đất lên luống, nước ruộng lúa bậc 1 | `ruong_uot.png`, `ruong_nuoc.png` |
| `dang.tha_vit.png` | 48 × 96 | Cây sào tre dài buộc mảnh vải ở ngọn để lùa vịt | Tre khô, gạch sân | `dang.tuoi.png` |
| `dang.thao_nuoc.png` | 48 × 96 | Cái cuốc khơi bờ ruộng, lưỡi dính bùn | Gỗ, đá | `dang.don_nen.png` |

`dang.*` là công cụ cầm tay: khung 24 × 24, hai cột (giơ lên, bổ xuống), bốn hàng theo thứ tự xuống, lên, trái, phải. Tay cầm nằm ở giữa khung, giống hệt cách xếp của hình mẫu.

Luật chung: màu chỉ lấy ở mục 4 của `docs/ART_UI_SPEC.md`; viền ngoài 1 px; sáng từ trên bên trái; nền trong suốt, độ trong chỉ 0 hoặc 255. Hình `tam_trang.*` phải nhận ra được khi phóng ba lần, nên bỏ chi tiết thừa.

Cách vẽ: mỗi hình thử theo cách nào đẹp nhất. Được dùng tối đa 6 lượt PixelLab và 6 lượt SpriteAI cho `hoi.mam_com`, `hoi.quang_ganh`, `hoi.bo_lua`, rồi chỉnh lại cho đúng bảng màu và khung. Các hình còn lại vẽ bằng mã, để mã trong `tools/hinh/doi_cong.js`.

Xong khi:

1. Tự soát theo mục 5 của skill, phóng to 6 lần cạnh hình mẫu, ghép thành một ảnh `art_src/xem_thu/mua_gat_doi_cong.png`.
2. Chưa ưng hình nào thì sửa tiếp, không giao hình lạc nét.
3. `ArtTests` sẽ báo tên lạ cho tới khi phần engine gộp vào: chỉ cần không có lỗi về màu, khung và độ trong.
