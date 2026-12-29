# Đề bài: chín món đồ của việc chung

Nghe hết một chuyện kể tối thì cả làng góp hàng làm một món đồ nhắc lại chuyện đó, rồi món đồ đứng luôn trong làng. Người chơi nhìn thấy chúng cả năm, nên hình phải đẹp ngang nhà cửa. Làm theo skill `.agents/skills/ve-hinh-ve-lang`. Mọi tệp để trong `game/art/`.

| Tệp | Kích thước | Phải có | Dải màu | Mẫu nét |
|---|---|---|---|---|
| `den_con_co.xong.png` | 24 × 32 | Giá gỗ chạm hình con cò nhìn ngang, đứng một chân, cổ cong chữ S, mỏ dài ngậm dây treo đèn lồng sáng; đèn hở hẳn khỏi thân và chân | Gỗ, tre khô, vữa, thóc bậc 3 tới 5 | `hoi.den_long.png`, `hoi.den_ca_chep.png` |
| `o_ga_cham.xong.png` | 32 × 28 | Ổ gà bằng gỗ có mái nhỏ hai dốc, trán mái chạm một bông hoa, trong lót rơm có hai quả trứng; chân kê cao | Gỗ, mái tranh, vữa | `chuong_ga.xong.png` |
| `gian_dieu.xong.png` | 48 × 32 | Giàn tre hai cọc một xà, gác một con diều sáo to hình trăng khuyết căng giấy, dưới bụng diều có ba ống sáo tre dài ngắn khác nhau | Tre khô, vữa, gạch sân | `hoi.sao_lon.png`, `hang_rao_tre.xong.png` |
| `ban_dai.xong.png` | 48 × 26 | Bàn gỗ dài, mỗi chân kê một viên gạch đỏ, hai ghế băng hai bên; trên bàn một ấm chè và ba cái bát | Gỗ, gạch sân, vữa | `ghe.png`, `hoi.am_che.png`, `quan_nuoc.xong.png` |
| `coc_trau.xong.png` | 32 × 32 | Một cọc gỗ già hơi nghiêng, ngọn chạc như cặp sừng trâu; tay gỗ ngắn treo lục lạc đồng hở nền bốn phía; dây thừng võng một đường xuống bó cỏ đứng riêng | Gỗ tối, thóc (đồng), tre tươi | `chuong_trau.xong.png` |
| `do_cu.xong.png` | 56 × 28 | Con đò gỗ cũ kéo lên cạn làm chỗ ngồi chờ: lòng đò gác hai tấm ván ngang, mái chèo dựng bên mạn, mũi đò có chậu hoa dại | Gỗ, gỗ tối, tre tươi | `thuyen.png` |
| `chan_com.xong.png` | 32 × 32 | Chạn tre hai tầng cánh lưới, trong thấy bát đũa xếp ngay ngắn và một phần cơm đậy lồng bàn; bốn chân đặt trong bốn cái bát nhỏ | Tre khô, vữa, gỗ | `ke_ky_vat.png` |
| `bang_cau_doi.xong.png` | 40 × 32 | Khung gỗ có mái ngói nhỏ, treo hai vế câu đối giấy đỏ dọc hai bên, giữa là nghiên mực và bút lông; chữ chỉ là vài nét mực, không đọc được | Gỗ, gạch sân, mái ngói, gỗ tối | `hoi.cau_doi.png`, `cong_lang.xong.png` |
| `noi_com_chung.xong.png` | 40 × 30 | Nồi đồng tròn to hai tai, vung đẩy lệch, một làn hơi; đặt trên ba ông đầu rau rời nhau, khe giữa thấy lửa; muôi gỗ dài dựa chéo; không có ống đũa | Thóc (đồng), đá, gạch sân, vữa | `hoi.noi_banh.png`, `hoi.mam_com.png` |

Luật chung: màu chỉ lấy ở mục 4 của `docs/ART_UI_SPEC.md`; viền ngoài 1 px `#2A1A12`; sáng từ trên bên trái; góc nhìn chếch 3/4; nền trong suốt, độ trong chỉ 0 hoặc 255. Gốc hình là giữa cạnh dưới: chân đồ vật phải chạm hàng điểm ảnh cuối cùng. Vật phải đầy khung, không để thừa hàng trống ở dưới và hai bên.

Cách vẽ: mỗi hình thử theo cách nào đẹp nhất. Được dùng tối đa 6 lượt PixelLab và 5 lượt SpriteAI cho cả chín hình, ưu tiên `do_cu`, `gian_dieu`, `ban_dai`, `noi_com_chung`; vẽ xong phải đưa về đúng bảng màu và khung. Hình còn lại vẽ bằng mã, để mã trong `tools/hinh/viec_chung.js`.

Xong khi:

1. Tự soát theo mục 5 của skill, phóng to 6 lần cạnh hình mẫu, ghép thành một ảnh `art_src/xem_thu/viec_chung.png`.
2. Nhìn hình ở cỡ ba lần, không đọc tên tệp mà vẫn đoán ra món gì. Chưa đoán ra thì vẽ lại.
3. `ArtTests` sẽ báo tên lạ cho tới khi phần engine gộp vào: chỉ cần không có lỗi về màu, khung và độ trong.
