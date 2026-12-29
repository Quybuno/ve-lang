# Đề bài: dấu lạ trong làng

Ba vật nhỏ để người chơi đi ngang phải dừng lại tự hỏi "ai làm thế này?". Hình không giải thích gì, chỉ hé một chi tiết trái ngược: chỗ hoang mà có người vừa chăm. Làm theo skill `.agents/skills/ve-hinh-ve-lang`. Tệp cuối để trong `game/art/`.

| Tệp | Kích thước | Dải màu | Mẫu nét |
|---|---|---|---|
| `dau.ngon_den.png` | 16 × 24 | Vách đất, vữa, đá, gỗ tối; lửa `#FFDC82` và `#E8963A` | `hoi.den_long.png`, `chum_nuoc.xong.png` |
| `dau.con_do.png` | 48 × 24 | Gỗ, gỗ tối, tre khô, nước | `thuyen.png`, `canh.da_noi.png` |
| `giay_nhan.png` | 8 × 8 | Vữa, gỗ tối | `manh_giay.png` |

## 1. `dau.ngon_den.png`: có người chăm

- Đèn dầu cũ treo trên một cành tre khẳng khiu cắm nghiêng bên thềm nhà hoang.
- **Cũ:** cành tre khô, bạc màu, cong tự nhiên, gầy 1 tới 2 px lõi, có một vết nứt tối chạy dọc và một mấu gãy. Không thẳng, không có thanh ngang vuông góc như cột đèn lồng ngày hội.
- **Được chăm:** chụp đèn sạch bong, có một vệt sáng `#FFFBEA`; dưới chân cành là cái chén dầu nhỏ 4 tới 5 px, miệng chén sáng, còn dầu.
- Ngọn lửa hai, ba điểm ảnh trong chụp đèn. Chụp đèn phải đủ to để thấy lửa, khoảng 6 × 7 px. Không vẽ quầng sáng, game tự vẽ.
- Không vẽ giá đèn hình con cò và không vẽ con chim nào: món đó làm sau trong chuyện.

## 2. `dau.con_do.png`: còn chờ ai

- Con đò gỗ mục nằm chéo ở mép nước: mũi bên trái hếch cao, thân dốc xuống, đuôi bên phải chìm hẳn dưới nước. Đường mép thuyền phải nghiêng rõ, không nằm ngang.
- Phần chìm mất dần sau vài nét gợn nước ngang `#B0D6D8`, `#79B0C6`; không vẽ mảng nước vuông vì hình đặt lên ô nước có sẵn.
- Thiếu đúng một tấm ván ở mạn: lỗ dài, tối, thấy một thanh sườn bên trong. Gỗ bạc, không sơn.
- Một cọc tre thấp bên trái. Dây thừng màu tre khô sáng chùng nhẹ từ mũi đò tới cọc, quấn hai vòng đều và một nút gọn, đuôi dây cắt bằng. Nút thắt là chỗ mới nhất, sáng nhất trong hình.
- Mũi đò có dáng riêng, nhìn bóng đen là nhận ra: không được là hình trăng khuyết đối xứng như `thuyen.png`.
- Không có mui, không có hàng, không có mái chèo.

## 3. `giay_nhan.png`: mảnh giấy ở khe cửa

- Mảnh giấy hơi lệch, một góc dưới cong lên thấy mặt sau tối hơn, hai nét chữ ngắn dài khác nhau. Không có ghim đỏ, để khác `manh_giay.png`.
- Nhìn ở cỡ ba lần, đặt trên cánh cửa gỗ `nha_tranh.xong.png`, phải hiểu ngay là mảnh giấy, không phải viên gạch hay cửa sổ.

## Luật chung

- Màu chỉ lấy ở mục 4 của `docs/ART_UI_SPEC.md`; viền ngoài 1 px `#2A1A12`; độ trong chỉ 0 hoặc 255; sáng từ trên bên trái; gốc hình là giữa cạnh dưới. Dây thừng và gợn nước mảnh 1 px thì không bọc viền, vì viền làm chúng thành khối.
- Không rắc ô bàn cờ, không rắc chấm nhiễu. Không vẽ bóng đổ, nền cỏ hay nền nước.
- **Không dùng lượt PixelLab hay SpriteAI nào.** Vẽ bằng mã trong `tools/hinh/dau_la.js` (dùng lại `khung.js`, `mau.js`, `png.js`), chạy lại phải ra đúng hình cũ.
- Không sửa C#, JSON.

## Hai phương án

Mỗi hình vẽ hai phương án khác hẳn nhau về dáng, không phải đổi màu. Gợi ý, được làm khác nếu đẹp hơn:

| Hình | A | B |
|---|---|---|
| Ngọn đèn | Cành cong như cần câu, đèn treo thòng ở đầu ngọn | Cành có chạc chữ Y, đèn nằm lọt trong chạc |
| Con đò | Mũi vểnh cao, đầu mũi loe bẹt như mỏ vịt | Mũi vuốt nhọn, có một cọc mũi đứng để buộc dây |
| Giấy nhắn | Giấy đứng, nghiêng phải, cong góc dưới phải | Giấy ngang gấp đôi, nửa trong khe, góc trái cong |

## Xong khi

1. Phóng 3 lần và 12 lần ra xem từng phương án, cạnh hình mẫu, kèm bóng đen của con đò.
2. Chọn một phương án mỗi hình, ghi rõ vì sao. Chỉ phương án được chọn vào `game/art/`.
3. `ArtTests` sẽ báo tên lạ cho tới khi engine khai tên: chỉ cần không có lỗi nào khác.
