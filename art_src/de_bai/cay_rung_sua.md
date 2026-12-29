# Đề bài: vẽ lại mấy hình rừng còn yếu

Hình nháp đã có trong `game/art/` (vẽ bằng `tools/hinh/rung.js`). Các cây gỗ `cay_go.*`, `cay_gao*`, `cay_co_thu`, đá `mo_da.*` đã đạt: **không sửa**, lấy làm mẫu nét.
Chỉ vẽ lại bảy hình dưới đây, ghi đè đúng tên, đúng kích thước:

| Tệp trong `game/art/` | Kích thước | Đang hỏng chỗ nào, cần thế nào | Dải màu |
|---|---|---|---|
| `bui_tre.png` | 44 × 58 | Tán bị cắt vuông ở mép khung, lá nhiễu, gốc như cái giỏ. Cần khóm tre: 6 tới 8 thân thấy rõ, chụm ở gốc rồi ngả cong ra, ngọn rủ, lá thành từng chùm, tán không chạm mép khung | Tre tươi |
| `bui_tre.2.png` | 40 × 50 | Như trên, khóm nhỏ và thưa hơn | Tre tươi |
| `bui_tre.3.png` | 48 × 62 | Như trên, khóm to, lệch một bên | Tre tươi |
| `cay_chuoi.png` | 48 × 52 | Tàu lá quá nhỏ và cứng. Cần lá to, dài, rủ, có gân giữa, mép rách vài chỗ; một buồng chuối | Tre tươi, tre khô |
| `canh.duong_xi.png` | 24 × 16 | Nhìn như con nhện. Cần bụi dương xỉ 5 tới 7 lá xòe | Tán lá xuân |
| `canh.khoai_nuoc.png` | 24 × 20 | Lá thành khối góc cạnh. Cần 3 tới 4 lá khoai hình tim trên cuống | Tán lá xuân |
| `canh.sen_sung.png` | 48 × 16, ba hình 16 × 16 | Lá súng vỡ hình. Cần lá tròn khuyết một góc, hình thứ ba có hoa trắng hồng | Tán lá xuân |

Luật chung: màu lấy đúng dải ở mục 4 của `docs/ART_UI_SPEC.md`; viền ngoài 1 px bằng bậc 0 của dải lá; sáng từ trên bên trái; nền trong suốt, không có điểm ảnh nửa trong suốt; gốc cây ở giữa cạnh dưới. Không dùng lượt vẽ PixelLab hay SpriteAI: vẽ bằng mã hoặc sửa điểm ảnh.
Vẽ xong thì phóng to 6 lần cạnh `cay_go.png` và `cay_go.4.png` trên nền `#9CBC50`, tự xem lại, chưa đạt thì sửa tiếp.
