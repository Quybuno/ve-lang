# Đề bài: săn và hái ở Đồi tre (bước 4)

Người chơi rình thú, đặt bẫy, hái măng nấm, chẻ tre làm cung. Làm theo skill `.agents/skills/ve-hinh-ve-lang`. Mọi tệp để trong `game/art/`. Chủ dự án dặn: hình phải đẹp nhất và ít đại trà nhất, nhìn là biết đồng bằng Bắc Bộ. Không vẽ máu, không vẽ xác, không vẽ con vật đau.

## Thú và dấu

| Tệp | Kích thước | Phải có | Dải màu |
|---|---|---|---|
| `thu.tho_rung.png` | 48 × 16 | Ba hình 16 × 16, quay mặt sang phải: cúi ăn cỏ; ngẩng đầu dựng hai tai (dáng phải đổi rõ so với cúi, nhìn từ xa là biết nó đang nghe); phóng chạy | Vách đất, vữa (đuôi trắng) |
| `thu.ga_rung.png` | 48 × 16 | Ba dáng như trên. Gà rừng trống: mào đỏ, cườm cổ vàng, đuôi dài ánh xanh, khác hẳn `ga.png` nhà | Mái ngói, thóc, tre tươi bậc 0 và 1 |
| `thu.chim_cu.png` | 48 × 16 | Ba dáng: mổ hạt; ngóc cổ; vỗ cánh bay. Chim cu gáy có vòng cườm chấm ở gáy | Đá, vách đất, vữa |
| `vet.tho_rung.png` | 16 × 16 | Vệt chân thỏ nhảy trên cỏ: từng cụm bốn dấu nhỏ, nền trong suốt | Đất |
| `vet.dui.png` | 16 × 16 | Vệt dúi: đùn đất nhỏ và mẩu rễ tre gặm dở | Đất, tre khô |
| `bay.png` | 32 × 16 | Hai hình: lồng bẫy tre đan đang giương (hở cửa, có mồi cỏ); lồng đã sập cửa, rung nhẹ, chỉ thấy bóng kín bên trong | Tre khô, tre tươi |

## Cây hái

Mỗi tệp 16 × 16, nằm sát đất, nhìn khác nhau ngay cả khi thu nhỏ.

| Tệp | Phải có | Dải màu |
|---|---|---|
| `bui_mang.png` | Hai búp măng nhọn mọc lệch, bẹ xếp lớp | Tre khô, tre tươi |
| `cum_nam.png` | Ba cây nấm rừng cao thấp, mũ tròn | Vữa, mái tranh |
| `cay_la_thuoc.png` | Bụi lá răng cưa có vài hoa tím trắng nhỏ | Tán lá xuân, vữa |

## Món (16 × 16, một hình)

| Tệp | Phải có |
|---|---|
| `mon.thit_rung.png` | Gói thịt bọc lá chuối, buộc lạt |
| `mon.da_thu.png` | Tấm da cuộn, buộc dây |
| `mon.mang.png` | Một búp măng đã bóc bẹ gốc |
| `mon.nam.png` | Hai cây nấm |
| `mon.la_thuoc.png` | Nắm lá buộc lạt |
| `mon.bay_tre.png` | Bẫy tre thu nhỏ |
| `mon_an.thit_nuong.png` | Thịt kẹp thanh tre nướng |
| `mon_an.canh_mang.png` | Bát sành canh măng |
| `mon_an.nam_xao.png` | Đĩa nấm xào rau |
| `mon_an.nuoc_la.png` | Bát nước lá màu hổ phách |

## Chỗ làm đồ

| Tệp | Kích thước | Phải có | Mẫu nét |
|---|---|---|---|
| `ban_che_tre.xong.png` | 32 × 24 | Bàn chẻ tre ngoài trời: hai mễ gỗ gác cây tre chẻ đôi, con dao quắm, nan tre vót dở, vỏ bào | `gian_dieu.xong.png` |
| `ban_moc.xong.png` | 32 × 24 | Bàn mộc trong nhà: mặt gỗ dày, cái đục, cuộn da, cây cung tre đang lên dây | `ban_ghe_trong.xong.png` |
| `gian.xuong.png` | 80 × 64 | Phần thêm vẽ chồng lên nhà khi có gian Xưởng: bó tre dựng bên hông trái, tấm da căng trên khung. Phần còn lại trong suốt | `gian.buong_chua.png` |
| `san_xuong.png` | 32 × 16 | Hai ô nền đất nện có vỏ bào, mảnh tre | `san_bep.png` |
| `cua_xuong.png` | 32 × 16 | Ngưỡng cửa sang xưởng, cùng cách vẽ với `cua_bep.png` | `cua_bep.png` |
| `dang.giuong_cung.png` | 48 × 96 | Cây cung tre trong tay người, hai cột: kéo căng, vừa buông; bốn hàng cùng thứ tự với các tệp `dang.*.png` đang có | `dang.chat_tre.png` |

## Luật chung

Màu chỉ lấy ở mục 4 của `docs/ART_UI_SPEC.md`; viền ngoài 1 px `#2A1A12`; sáng từ trên bên trái; góc nhìn chếch 3/4; nền trong suốt, độ trong chỉ 0 hoặc 255.

Được dùng tối đa 8 lượt PixelLab và 4 lượt SpriteAI, ưu tiên ba con thú và `bay.png`; lượt nào ra không đẹp thì vẽ bằng mã. Mã vẽ để trong `tools/hinh/san_hai.js`. Ghi số lượt đã dùng khi báo xong.

## Xong khi

1. Phóng to 6 lần cạnh hình mẫu, ghép thành `art_src/xem_thu/san_hai.png`.
2. Nhìn ở cỡ ba lần, không đọc tên tệp mà đoán ra con gì, món gì, và phân biệt được dáng cúi với dáng ngẩng.
3. `ArtTests` sẽ báo tên lạ cho tới khi phần engine gộp vào: chỉ cần không có lỗi về màu và độ trong.
