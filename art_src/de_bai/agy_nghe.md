# Hình làm việc và mang hàng riêng cho từng nghề

Mỗi người được giao hai tệp mới trong `game/art/`:

1. `<id>.lam.<viec>.png` 48×128 (`<viec>` là tên việc có hình `dang.<viec>.png`, ví dụ `chu_kha.lam.deo_go.png`; game chỉ vẽ khi người đó đang làm đúng việc ấy): lúc đang làm nghề. 2 cột (khung 1 lấy đà, khung 2 ra tay), 4 hàng theo thứ tự xuống, lên, trái, phải. Mỗi khung 24×32, chân ở giữa cạnh dưới. Vẽ CẢ NGƯỜI trong tư thế làm việc kèm đồ nghề (không phải chỉ dán công cụ lên hình đứng: thân cúi, tay với, chân trụ đổi theo việc).
2. `<id>.ganh.png` 192×128: dáng đi khi mang hàng. Bố cục y hệt `<id>.di.png` (8 cột vòng đi × 4 hàng xuống, lên, trái, phải). Có đồ mang riêng của nghề (đòn gánh, quang, thúng, giỏ, tay nải...), đồ nhún theo bước, tay giữ đồ. Game vẽ thêm biểu tượng món hàng trên đỉnh đầu, nên đừng vẽ gì cao hơn nón/tóc.

Giữ đúng người: cùng mặt, tóc, nón, màu áo, chiều cao như `<id>.png` và `<id>.di.png`. Chỉ dùng màu đã có trong hai tệp đó cộng dải gỗ, tre, đất, rơm của mục 4.2. Phần vẽ nằm trọn trong khung 24×32, không tràn sang khung bên.

| id | Người, nghề | Làm việc | Mang hàng |
|---|---|---|---|
| ba_to | Bà Tơ, bán nước chè | nghiêng ấm đất rót nước vào bát | gánh một đầu nồi nước, một đầu chõng bát |
| chu_kha | Chú Kha, thợ mộc | đẩy bào trên thanh gỗ kê mễ | vác bó ván trên vai, cưa giắt lưng |
| co_may | Cô Mây, nuôi gà vịt | ôm mẹt, vung tay rải thóc | cắp rổ trứng bên hông, tay kia cầm sào lùa vịt |
| anh_doan | Anh Đoàn, khuân vác | khom lưng xốc bao lên vai | đòn gánh cong trĩu hai quang nặng |
| ong_gom | Ông Gốm, thợ gốm | ngồi xổm nặn chum trên bàn xoay | quang gánh hai chiếc chum gốm |
| chi_sen | Chị Sen, buôn chuyến | đếm xâu tiền, buộc thúng hàng | gánh hai thúng đậy lá sen |
| bac_dien | Bác Điền, làm ruộng | bổ cuốc | đòn xóc xiên hai bó lúa |
| ong_chai | Ông Chài, chài lưới | vung quăng chài | vai vắt lưới, hông đeo giỏ cá |
| co_nep | Cô Nếp, bếp | quấy nồi đất bằng đũa cả | đội mẹt, cắp rổ bát bên hông |
| cu_ti | Cu Tí, trẻ con | giật dây diều | ôm khư khư cái giỏ to quá người |
| chi_tham | Chị Thắm, chăm ruộng và vật nuôi | cúi hái rau bỏ giỏ | đeo gùi mây sau lưng |
| thay_khue | Thầy Khuê, thầy đồ | cầm bút lông viết trên giấy điều | ôm chồng sách, vai đeo tay nải |

`ArtTests` đã biết hai đuôi này.
