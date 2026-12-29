# Về Làng: ART_UI_SPEC

Bản 29/12/2026. Quy chuẩn hình, màu, kích thước ô, màn hình. Nhãn trạng thái (`[tạm]`, `[đề xuất]`, `[mở]`): xem đầu `GDD.md`. Bản vẽ tham chiếu: canvas "Demo đồ họa Về Làng".

## 1. Quy chuẩn pixel

| Hằng số | Giá trị |
|---|---|
| `TILE_PX` | 16 |
| Góc nhìn | Từ trên xuống, chếch 3/4 |
| Khung thiết kế màn hình | 1920 × 1080 |
| Phóng khi đi lại | ×3 `[đề xuất]`: 1 ô = 48 px màn hình, thấy 40 × 22.5 ô |
| Phóng trong màn Dựng nhà | ×6 `[đề xuất]`: 1 ô = 96 px màn hình, thấy 20 × 11.25 ô |
| Lọc hình | Nearest, chỉ phóng số nguyên |
| Viền ngoài mọi hình | 1 px, `#2A1A12`; tán cây dùng bậc 0 của dải lá `[đề xuất]` |

**Bắt buộc:**

- Dữ liệu và luật chơi chỉ dùng đơn vị ô. Đổi ô sang pixel ở một chỗ duy nhất qua `TILE_PX`, trong lớp presentation.
- Một công trình có đúng một hướng nhìn, mặt tiền quay xuống dưới, về phía người chơi. Nút Xoay chỉ lật trái phải. Riêng hàng rào tre có thêm hình dọc `hang_rao_tre_doc` 1 × 3 ô (16 × 52 px).
- Gốc hình là điểm giữa cạnh dưới của nền. Vật có cạnh dưới thấp hơn vẽ đè lên vật cao hơn.
- Mái được đua ra ngoài nền tối đa 8 px mỗi bên và 16 px phía trên; riêng cổng làng 32 px phía trên `[đề xuất]`. Phần đua ra không chặn đường.
- Mỗi chất liệu dùng đúng dải màu của nó ở mục 4. Không thêm màu ngoài bảng.
- Mảng màu rõ. Không rắc chấm nhiễu trên mặt đường, mái nhà, tán cây. Không khử răng cưa, không chuyển màu mịn.
- Ánh sáng ban ngày từ trên bên trái `[đề xuất]`.

Nhân vật và vật nuôi ở 16 px một ô `[đề xuất]`:

| Hình | Khung hình (px) | Phần vẽ (px) |
|---|---|---|
| Người | 24 × 32, chân ở giữa cạnh dưới | 18 × 26, đội nón thì 24 × 26 |
| Trâu | 32 × 24 | 32 × 22 |
| Heo | 24 × 16 | 22 × 13 |
| Gà | 16 × 16 | 11 × 11 |
| Vịt | 16 × 16 | 12 × 8 |

Động tác người (theo khung "Dáng đi và động tác"):

| Động tác | Số hình | Một vòng (giây) |
|---|---|---|
| Đi: xuống, lên, trái, phải | 8 mỗi hướng, tờ riêng `<tên>.di.png` 192 × 128, bốn hàng theo thứ tự đó `[đề xuất]` | theo quãng đường, 2.4 ô một vòng `[đề xuất]` |
| Gánh hàng | 4 | 0.8 |
| Cuốc đất | 2 | 1.0 |
| Tưới cây | 2 | 0.7 |
| Cào thóc | 2 | 1.2 |

## 2. Bối cảnh: làng đồng bằng Bắc Bộ

**Bắt buộc dùng:** nhà tranh vách đất hoặc tre; nhà ngói ba gian tường vôi vàng; đình làng mái ngói đỏ trầm, cong vừa phải, không kiểu cung đình; cây đa; lũy tre xanh ở viền trên; cây chuối; đường gạch đỏ hoặc đường đất vàng nhạt; giếng xây gạch; chum nước; cầu gỗ; ao sen; quán nước chè mái lá; sạp chợ mái tranh bày thúng mẹt.

**Vật nuôi được phép:** trâu đen, gà, vịt (ở ao, ruộng), heo.

**Thú rừng được phép (thêm 29/12/2026):** thỏ, dúi, gà rừng, chim; hươu, lợn rừng ở vùng sâu. Không vẽ máu, không vẽ xác. Hổ chỉ có dấu chân và lời kể.

**Cấm tuyệt đối:** nhà châu Âu, tháp đồng hồ, cối xay gió, đài phun nước, nhà mái xanh dương, xanh lá hoặc hồng, cây thông, hoa anh đào hồng, đồng oải hương, cầu đá, đường đá cuội kiểu Tây, sạp chợ bạt sọc, bò sữa, cừu.

## 3. Bố cục

- Mái chỉ có hai tông: đỏ ngói đất nung trầm và vàng nâu rơm.
- Nền cỏ ít chi tiết, tương phản thấp, để công trình và nhân vật nổi lên.
- Mỗi khung hình chừa ít nhất 30 tới 35 % diện tích trống: sân đất, sân gạch, bãi cỏ, mặt sông phẳng.
- Hai cụm công trình cách nhau ít nhất 2 tới 3 ô (32 tới 48 px ở 16 px một ô).

Phân khu vùng `lang_cu` khi làng đã lớn. Khu và thứ bắt buộc có là đã chốt; tọa độ là `[đề xuất]`, tính trên khung 40 × 23 ô, đã soát cách cụm từ 2 ô trở lên:

| Khu | Bắt buộc có | Vị trí tham chiếu: ô (x, y) rộng × cao |
|---|---|---|
| Bắc | Lũy tre làm ranh giới, một lối đất nhỏ lên đồi tre | lũy tre hàng 0 và 1; lối đất cột 13, hàng 0 tới 12 |
| Trung tâm Bắc: đời sống, tụ họp | Đình có sân gạch rộng phía trước; chếch sang phải là cây đa, giếng, quán nước bà Tơ | `dinh_lang` (14, 3) 9 × 5; sân gạch trước đình (15, 8) 8 × 4; cây đa (29, 5) 3 × 3; `quan_nuoc` (29, 8) 3 × 2; `gieng` (25, 10) 2 × 2 |
| Tây: dân cư, xây dựng | Chỉ 2 tới 3 nhà thưa: một nhà ngói, một nhà tranh, một nhà tranh đang dựng khung; hàng rào tre; đường gạch nối ra trục chính | `nha_ngoi_ba_gian` (1, 3) 5 × 3; `nha_tranh` (8, 5) 4 × 3; `nha_tranh` đang dựng (1, 8) 4 × 3 |
| Trung tâm Nam: kho bãi, sản xuất | Sân phơi cạnh kho thóc; kho chung; sân rộng trước kho có xe trâu chở hàng; lò gạch nhỏ tách riêng về phía bờ sông | `san_phoi` (11, 16) 4 × 3; `kho_thoc` (16, 16) 4 × 3; `kho_chung` (22, 16) 5 × 3; sạp chợ (29, 16) 3 × 2; `lo_gach` (29, 20) 3 × 2 |
| Tây Nam: nông trại, nước | Ruộng lúa có mương nhỏ dẫn từ sông; ao sen có vịt; một chuồng gà rào tre | `ao_ca` (0, 15) 4 × 3; `chuong_ga` (6, 15) 3 × 2; ruộng lúa (0, 20) 9 × 3 |
| Đông: sông | Sông chảy dọc, một cầu gỗ sang đất trống để mở rộng, không xếp nhà ở đó | sông cột 33 tới 36; `cau_go` (32, 12) 5 × 2; đất trống từ cột 37 |

**Bản đồ đang dùng (chủ dự án chọn phương án A "Làng ven sông" ngày 26/12/2026).** Tọa độ thật nằm trong `tools/ban_do/lang_goc/lang_cu.json` (bản đồ game chạy là bản nới rộng `game/data/ban_do/lang_cu.json`, sinh bằng `node tools/ban_do/rong.js`); bảng trên là đích khi làng đã lớn, chỗ nào lệch thì theo bản đồ thật.

- Nhà mình (8, 8); kho nhỏ (16, 15), sân kho chạy ngang hàng 17 và 18; cây đa (25, 5); nhà bà Tơ (29, 6).
- Ruộng cạn (6, 14) 6 × 4; ruộng nước (1, 20) 8 × 3. Sông bắt đầu từ cột 35 tới 37, uốn theo từng hàng.
- Chừa đất: đình làng (14, 3) 9 × 5; kho thóc và kho chung bên phải kho nhỏ, hàng 14 tới 16; xóm mới hàng 19 tới 21, quay mặt ra đường hàng 22.
- Từ đợt ba của Mốc 4, bản đồ dài thêm 14 hàng về phía nam (40 × 38 ô) để đủ chỗ cho công trình cấp 2 và 3: đường đất cột 14 đi xuống, đường ngang hàng 29 `[đề xuất]`. 24 hàng đầu giữ nguyên.
- Mương và đường gạch vẽ thành một dải 16 hình 16 × 16, số thứ tự là tổng các cạnh có nối: trên 1, phải 2, dưới 4, trái 8 `[đề xuất]`.
- Mép lũy tre lượn theo bậc ba ô, vì hình lũy tre rộng ba ô.
- Rừng, suối, cây cối `[đề xuất]`:
  - Cùng một thứ có nhiều hình thì đặt tên `cay_go.2.png`, `cay_go.3.png`; hình theo mùa là `cay_go.2.xuan.png`. Game tự chọn hình theo tọa độ ô, không ghi vào bản đồ và bản lưu.
  - `cay_gao`, `cay_co_thu` làm mốc nhận đường, `cay_chuoi` trồng bên nhà. `suoi` câu cá được; `cau_tre` và `da_loi` nằm trên suối, đi qua được.
  - Cây và bụi vẽ lệch khỏi tâm ô một chút cho khỏi thẳng hàng. Cây che người chơi thì mờ đi.
  - Cảnh vật chỉ để ngắm (dương xỉ, lau, hoa dại, lá súng) khai ở `canh_vat.json`, hình là `canh.<tên>.png`, không chặn đường.
- Bản chơi cùng bot có bản đồ rộng 120 × 96 ô, ghép cả ba phương án quy hoạch theo lựa chọn của chủ dự án ngày 27/12/2026: đầm ở giữa, suối uốn có cầu tre, đường cong với ngõ nhỏ, 15 mảnh đất khác cỡ, không chia ô đều. Làng của người chơi giữ nguyên ở góc trên phải.

Trục chính là đường gạch hàng 13, cột 0 tới 31, dẫn thẳng ra cầu. Mương nước ở hàng 22, từ sông vào ruộng.

## 4. Bảng màu

Bậc 0 là tối nhất, bậc 5 là sáng nhất. Màu chính của mảng lớn là bậc 3; riêng nước là bậc 2.

### 4.1 Theo mùa

| Nhóm | Mùa | 0 tối | 1 | 2 | 3 chính | 4 | 5 sáng |
|---|---|---|---|---|---|---|---|
| Cỏ | Xuân | `#4F7631` | `#6A903B` | `#87AA46` | `#9CBC50` | `#B4CE64` | `#D5E58C` |
| Cỏ | Hạ | `#3E7A3B` | `#559243` | `#6CA94A` | `#83BB54` | `#A4CF69` | `#CDE794` |
| Cỏ | Thu | `#77782E` | `#95933A` | `#B1AA46` | `#C4BB55` | `#D9CE70` | `#EFE6A0` |
| Cỏ | Đông | `#5F7350` | `#788A5E` | `#909E6C` | `#A3AE7C` | `#BAC395` | `#DADFBE` |
| Tán lá | Xuân | `#1C331C` | `#2B4C22` | `#3F6B28` | `#5C8D2F` | `#86B43B` | `#BEDB5E` |
| Tán lá | Hạ | `#17331F` | `#225026` | `#31702C` | `#4B9335` | `#76B842` | `#B2DD62` |
| Tán lá | Thu | `#2A3A20` | `#46552A` | `#6B7434` | `#97943F` | `#C2B553` | `#E6DA84` |
| Tán lá | Đông | `#20352C` | `#34503E` | `#4E6B50` | `#6E8A63` | `#98AD80` | `#C6D3A8` |
| Lúa | Xuân | `#24491F` | `#35692A` | `#4F8D30` | `#74B43A` | `#A2D24C` | `#D8F07E` |
| Lúa | Hạ | `#1D4A24` | `#2A6A2C` | `#3F8C35` | `#5FAE3F` | `#8CCB4E` | `#C6EA7C` |
| Lúa | Thu | `#8A5A1E` | `#B07A28` | `#D09A36` | `#E6B94C` | `#F4D673` | `#FFF0B0` |
| Nước ruộng lúa | Xuân | `#4E7A64` | `#6A9A84` | `#8DB8A0` | `#B0D2B8` | `#D8EBD0` | - |
| Đất lên luống | Đông | `#4A332B` | `#63453A` | `#7C5848` | `#946D58` | `#AE8870` | - |
| Su hào, bắp cải | Đông | `#24503F` | `#3D7050` | `#639A64` | `#96C480` | `#CBE8AE` | - |

### 4.2 Dùng chung mọi mùa

| Chất liệu | 0 tối | 1 | 2 | 3 chính | 4 | 5 sáng |
|---|---|---|---|---|---|---|
| Đất, đường đất | `#8A5836` | `#B0733F` | `#CC8B50` | `#E0A462` | `#EDBB7E` | `#F8D7A4` |
| Gạch sân, đường gạch | `#51261E` | `#7E3B2A` | `#A5553A` | `#C47450` | `#DE9A72` | `#F0BE98` |
| Nước sông, ao | `#234E70` | `#326B92` | `#4C8BB0` | `#79B0C6` | `#B0D6D8` | `#E6F5EC` |
| Mái ngói | `#54211A` | `#813322` | `#A7472B` | `#C55F37` | `#DC8050` | `#EFAA78` |
| Mái tranh, rơm | `#59381A` | `#875B26` | `#B47F33` | `#D7A346` | `#EFC768` | `#FBE49C` |
| Tường vôi vàng | `#8D6A43` | `#BC955E` | `#DAB97C` | `#EED79F` | `#F9ECC4` | `#FFFAE6` |
| Vách đất | `#6A4A30` | `#8F6840` | `#B38955` | `#CFA76F` | `#E3C28D` | `#F2DBB0` |
| Gỗ | `#3A2217` | `#5D3922` | `#835330` | `#AB733F` | `#CF9756` | `#EDBF7D` |
| Gỗ tối | `#2E1A14` | `#47291B` | `#673E26` | `#885733` | `#AB7746` | `#CC9C64` |
| Tre tươi | `#1C3F20` | `#2B5E28` | `#437F2F` | `#69A43A` | `#9CCB4B` | `#D5EC86` |
| Tre khô | `#4B3218` | `#77542A` | `#A67B3C` | `#CDA254` | `#E9C87C` | `#FAE7B0` |
| Đá | `#46424A` | `#6A6670` | `#8D8990` | `#AFABAC` | `#CDC9C4` | `#E9E5DC` |
| Vữa, bờ nóc | `#5F523F` | `#8F816A` | `#B8AA8B` | `#D9CDAB` | `#F1E9CB` | `#FFFBEA` |
| Thóc | `#8C5A20` | `#BC8428` | `#DDAA38` | `#F2CB58` | `#FBE48C` | `#FFF6C8` |

Người: da `#8A4A30` `#C67C52` `#EBAC7C` `#FFD3A6`; nón lá `#865A2B` `#BD8A45` `#E2B765` `#F7DC97` `#FFF3CB`; màu tóc và màu áo ở mục 6.3.

### 4.3 Lớp phủ theo mùa và theo giờ

| Khi | Nhân (đỏ, lục, lam) | Thêm |
|---|---|---|
| Xuân | 0.93 cả ba, rồi cộng 7 % `#E0ECE2` | Mưa phùn `#F0FAF6`, nét mảnh nghiêng trái, đậm 45 % |
| Hạ | 1.05, 1.03, 0.92 | Cộng (5, 4, 0) |
| Thu | 1.05, 0.99, 0.90 | Lá rơi `#E0A23A` `#D9742F` `#EFC457` |
| Đông | 0.95, 0.97, 1.00 | Sương `#EEF1EA`, ba lớp, mỗi lớp 12 tới 14 % |
| Chiều muộn | Từ 1.13, 0.95, 0.66 (mép tây) tới 0.96, 0.79, 0.78 (mép đông), chia khoảng 9 nấc | Nước đổi sang `#33466E` `#48608A` `#6480A4` `#9FB2BE` `#F0CD9C` `#FFEDBE`; cửa nhà có người sáng `#FFDC82` `#FBBE55` `#E8963A`; khói bếp |

**Màu trời theo giờ `[đề xuất]`.** Số đang chạy nằm trong `game/data/anh_sang.json`; giữa hai mốc thì chuyển dần. Mọi thứ trên bản đồ nhân với màu này; chữ, bảng, bản đồ nhỏ, lưới và bóng nhà đang đặt thì không.

| Giờ | Màu | Giờ | Màu |
|---|---|---|---|
| 06:00 | `#E3D0D8` | 18:00 | `#F5BC90` |
| 07:00 | `#FFF3E4` | 18:45 | `#B78CA0` |
| 08:00 tới 16:00 | `#FFFFFF` | 19:30 | `#7F7FB2` |
| 17:00 | `#FFE6BE` | 20:30 | `#6070AC` |
| | | từ 22:00 | `#54649F` |

- Đèn màu `#FFE3B0`, quầng bẹt, bốn nấc phẳng màu, không chuyển mịn. Bán kính tính bằng ô: nhà có người 3.5, quán nước 4.5, đèn ngày hội 2.5, quanh người chơi 3 và mờ hơn.
- Đèn nhà, quán và hội lên từ `gio_len_den`. Quầng quanh người chơi để đêm vẫn làm việc được.
- Game dùng một màu cho cả màn hình thay cho chín nấc từ tây sang đông ở dòng Chiều muộn, và chưa đổi màu nước riêng.

## 5. Kích thước ô lưới

- Nền tính theo cột × hàng. Cột cửa đếm từ 0, từ trái sang. Ô cửa nằm ngay dưới nền ở cột đó và phải đi tới được.
- Không ghi "đi qua được" nghĩa là chặn đường.
- Cột Nguồn: "ảnh mẫu" là ảnh chủ dự án gửi; "tài liệu" là tệp mẫu trong tài liệu ý tưởng; "Dựng nhà" là số đã hiện trên màn Dựng nhà; "toàn cảnh" đo từ hình toàn cảnh `[đề xuất]`; "đề xuất" là chưa có hình `[đề xuất]`.

| `id` | Ô (cột × hàng) | Nền ở 16 px | Cột cửa | Mái | Nguồn | Ghi chú |
|---|---|---|---|---|---|---|
| `nha_tranh` | 4 × 3 | 64 × 48 | 1 | tranh | Dựng nhà |  |
| `nha_ngoi_ba_gian` | 5 × 3 | 80 × 48 | 2 | ngói | ảnh mẫu |  |
| `san_phoi` | 4 × 3 | 64 × 48 | - | - | đề xuất | đi qua được |
| `kho_thoc` | 4 × 3 | 64 × 48 | 1 | tranh | tài liệu | mặt trước mở, thấy đống thóc |
| `kho_chung` | 5 × 3 | 80 × 48 | 2 | tranh | toàn cảnh | hiên thoáng, không tường kín |
| `chuong_ga` | 3 × 2 | 48 × 32 | 1 | tranh | toàn cảnh |  |
| `ao_ca` | 4 × 3 | 64 × 48 | - | - | toàn cảnh |  |
| `chuong_heo` | 4 × 3 | 64 × 48 | 1 | tranh | đề xuất |  |
| `chuong_trau` | 4 × 3 | 64 × 48 | 1 | tranh | Dựng nhà |  |
| `xuong_moc` | 4 × 3 | 64 × 48 | 1 | tranh | đề xuất |  |
| `lo_gach` | 3 × 2 | 48 × 32 | 1 | - | toàn cảnh | ống khói gạch, dáng nón cụt |
| `coi_xay` | 3 × 3 | 48 × 48 | 1 | tranh | đề xuất | cối đá, cấm vẽ cối xay gió |
| `bep_lang` | 4 × 3 | 64 × 48 | 1 | tranh | đề xuất |  |
| `gieng` | 2 × 2 | 32 × 32 | 0 | - | Dựng nhà | thành giếng xây gạch |
| `muong_nuoc` | 1 × 1 | 16 × 16 | - | - | theo ô | nối liền các ô kề nhau |
| `cau_go` | 5 × 2 | 80 × 32 | - | - | toàn cảnh | đi qua được, đặt ngang sông |
| `duong_gach` | 1 × 1 | 16 × 16 | - | - | theo ô | đi qua được, nối liền các ô kề nhau |
| `quan_nuoc` | 3 × 2 | 48 × 32 | 1 | tranh | Dựng nhà |  |
| `cho_lang` | 6 × 4 | 96 × 64 | 2 | tranh | đề xuất | gồm các sạp 3 × 2 |
| `dinh_lang` | 9 × 5 | 144 × 80 | 4 | ngói | toàn cảnh | cần thêm sân gạch trống phía trước |
| `hang_rao_tre` | 3 × 1 | 48 × 16 | - | - | Dựng nhà |  |
| `cay_buoi` | 2 × 2 | 32 × 32 | - | - | Dựng nhà |  |
| `cong_lang` | 3 × 1 | 48 × 16 | - | ngói | Dựng nhà | ô giữa đi qua được |

## 6. Màn hình

### 6.1 Quy ước chung

- Tọa độ ghi `(x, y) rộng × cao`, tính bằng px từ góc trên trái của khung 1920 × 1080.
- Mọi chữ lấy từ bảng chữ theo khóa. Có hai ngôn ngữ Việt và Anh, bấm để đổi; tiếng Việt là mặc định. Bản tiếng Anh và chỗ đặt nút đổi: `[mở]`.
- Chữ nhỏ nhất 24 px. Mọi nút dùng được bằng cả chuột và bàn phím. Mục đang chọn khác rõ về nền hoặc viền, không chỉ đổi màu chữ. `[đề xuất]`

| Thành phần | Bộ gỗ và giấy: 6.2, 6.3, 6.4 | Bộ trong game: 6.5 |
|---|---|---|
| Phông | Handjet, độ đậm 600 tới 800 | Barlow Semi Condensed, độ đậm 600 tới 700 |
| Chữ chính | `#3B1F22` | `#4A2C1A` trên giấy, `#FFF8E8` trên nền tối |
| Tiêu đề, nhấn | `#7A1F2B` | `#FFD65A` trên nền tối |
| Chữ trên gỗ | `#FFF3D2`, rê chuột `#FFE08A`, đang chọn `#3F1A16` | - |
| Nền giấy | `#F7E8C2` | `#F5DFB0`, viền trong `#FDF1CF` |
| Viền | `#8A5F3E`, đường kẻ `#C9A56C` | `#96633A`, viền ngoài `#3E2415` |
| Bảng nền tối | - | `rgba(43, 30, 21, 0.92)`, viền `#7A5534` |
| Đủ, cảnh báo, lỗi | - | `#A6EC66`, `#FFC078`, `#FFA488` |

Hai bộ này chưa thống nhất. Màn mới làm theo bộ trong game `[đề xuất]`.

### 6.2 Màn hình mở đầu

| Phần tử | Khung | Hành vi |
|---|---|---|
| Logo "Về Làng" | (820, 0) 864 × 348 | |
| Chơi tiếp | (1488, 628) 340 × 64 | Nạp bản lưu gần nhất. Chưa có bản lưu thì mờ, không bấm được `[đề xuất]` |
| Về làng mới | (1486, 712) 340 × 64 | Sang màn Tạo nhân vật |
| Cài đặt | (1494, 796) 340 × 64 | `[mở]` chưa có bản vẽ |
| Thoát | (1492, 880) 340 × 64 | Đóng game |

Chữ nút 48 px. Nút Chơi tiếp chữ `#3F1A16`, ba nút còn lại `#FFF3D2`.

### 6.3 Tạo nhân vật

Khung trái (96, 96) 720 × 888: chân dung 552 × 588; dưới là ba hình nhỏ 104 × 132 nhìn trước, nghiêng, sau. Khung phải (848, 96) 976 × 888, tiêu đề "Bạn là ai khi về làng?" cỡ 64 px. Mỗi lựa chọn đổi hình bên trái ngay.

| Hàng | Lựa chọn |
|---|---|
| Tên | Ô nhập 412 × 72, tối đa 14 ký tự, mặc định "Mai" |
| Gương mặt | Mềm mại, Góc cạnh |
| Kiểu tóc | Buộc hai bên, Cắt ngắn, Xõa dài, Búi cao |
| Màu tóc | Đen `#2C222F`, Nâu `#6F463C`, Hung `#A35A36` |
| Màu áo | Chàm `#3F5A8C`, Xanh lá `#4A8A58`, Đỏ `#B9373A`, Nghệ `#CC8D38`, Nâu sồng `#6B4336` |
| Nón lá | Để ở nhà, Đội luôn |
| Nút | Đổi ngẫu nhiên; Về làng (vào game) |

### 6.4 Sổ làng

Cuốn sổ mở (80, 80) 1760 × 944. Tọa độ dưới đây tính từ góc trên trái cuốn sổ. Nút đóng ở (1800, 44) 88 × 88 của khung hình.

| Phần tử | Khung | Nội dung |
|---|---|---|
| Tiêu đề, số người | (72, 40), (72, 110) | "Sổ làng"; "Đã về 6 trên 12 người" |
| Lưới dân làng | (72, 176) rộng 720 | 4 cột × 3 hàng, ô 160 × 196, cách 24. Người chưa về hiện bóng mờ và chữ "Chưa về", không bấm được |
| Chân dung | (912, 32) 368 × 392 | Người đang chọn |
| Tên, nghề | (1296, 48), (1296, 118) | Cỡ 64 px và 38 px |
| Thân thiết | (1296, 180) | 5 bông sen 72 px, sáng theo mức |
| Thích | (1296, 302) | 3 món, biểu tượng 72 px |
| Một ngày thường | (924, 448) | 4 dòng: Sáng, Trưa, Chiều, Tối |
| Mảnh giấy ghim | (912, 712) 784 × 176 | Lời nhờ hiện tại |

### 6.5 Dựng nhà

Mở màn này thì giờ trong game dừng.

| Phần tử | Khung | Nội dung |
|---|---|---|
| Giờ | (28, 26) 196 × 76 | "16:20", chữ 38 px |
| Mùa | (244, 26) 190 × 76 | "Xuân", chữ 38 px |
| Lưới ô | ô 96 px | Hiện trên vùng đặt được; bản vẽ là 7 × 5 ô tại (236, 200) |
| Bóng công trình | theo ô | Hình mờ của công trình, nằm trên các ô nó chiếm |
| Nhãn bóng | 372 × 124, ngay trên bóng | Biểu tượng; tên; "Kích thước: 5 × 3 ô"; một dòng trạng thái |
| Tầm công trình | vòng `#FFDF66` | Ví dụ "Phạm vi giếng" |
| Kho chung | (1588, 176) rộng 272 | Mỗi vật liệu một dòng: "Gỗ 120: Đủ" hoặc "Rơm 40: Thiếu 12" |
| Nút | (1620, 740) rộng 272 | Đặt công trình; Xoay; Thu hồi (phím R) |
| Thanh công trình | (332, 908) 1256 × 156 | 8 ô mỗi trang, nhiều hơn thì sang trang bằng nút ở hai đầu hoặc phím Q, E `[đề xuất]`; ô đang chọn nền `#FFEDB0` viền `#FFCF1F`, ô thường nền `#F0CF98` viền `#B98350` |

Trạng thái của bóng:

| Trạng thái | Điều kiện | Màu | Dòng chữ |
|---|---|---|---|
| Đặt được | Không vướng, đủ vật liệu | Bóng `#5FD98A`, ô `rgba(150, 240, 90, 0.38)`, viền `#EBFFB8` | "Có nước, 4 đêm là xong"; công trình không phải nhà: "Dựng trong 2 đêm" |
| Cảnh báo, vẫn đặt được | Nhà ở ngoài tầm giếng | Như trên, chữ `#FFC078` | "Xa giếng, chưa có nước" |
| Vướng | Chồng lên thứ khác | Bóng `#E2452E`, ô `rgba(226, 69, 46, 0.34)`, viền `#FFB59A` | "Vướng công trình khác" |
| Thiếu hàng | Kho không đủ | Như trên | "Kho thiếu gỗ, rơm" |

Điều khiển: rê chuột hoặc phím mũi tên để dời bóng, bấm hoặc Enter để đặt. Đặt xong trừ vật liệu ngay, bóng ẩn tới lần di chuyển kế tiếp.

### 6.6 Màn chưa có bản vẽ `[mở]`

Màn đang chơi, trò chuyện, kho, cài đặt. Trong Mốc 1 chỉ dùng HUD tối thiểu tả ở `MILESTONE_1_PLAN.md`.

### 6.7 Sổ việc `[đề xuất]`

Phím J, đang mở thì giờ dừng. Khung (140, 84) 1640 × 912, theo bộ trong game.

| Phần tử | Nội dung |
|---|---|
| Đầu trang | "Sổ việc làng", số xu, nút Đóng |
| Con đường của làng | Dải cao 108 px, năm ô bằng nhau, hình công trình đứng sát mép dưới. Cấp đã tới: nền `#9CBC50`, hình đủ màu. Cấp chưa tới: nền chiều `#DE9A72`, hình tô đen 80 % |
| Hai dòng dưới dải | Cấp kế và cấp cuối: một câu gợi, rồi còn cần gì |
| Trang trái | Việc đầu tiên; xong rồi thì Hôm nay, Nghe đồn, Việc của làng, Lời nhờ |
| Trang phải | Chín việc chung, hình phóng ×2 trong ô 112 × 88. Chưa nghe hết chuyện thì chỉ là bóng đen trên nền chiều |
| Mũi tên chỉ chỗ | Vàng `#FFD65A`, nhún trên đầu người hoặc ô cần tới; ngoài màn hình thì nằm ở mép |

Hình của chín món phải nhận ra được khi tô đen cả hình.

## 7. Điểm lệch đã biết

1. Bản vẽ trên canvas dùng 48 px một ô, chuẩn dự án là 16 px một ô. Canvas chỉ là mẫu về bố cục, dáng, màu; không nhập thẳng hình từ canvas vào game.
2. Hình Toàn cảnh có chỗ hai cụm chỉ cách nhau khoảng 1.3 ô, chưa đạt luật 2 ô. Tọa độ ở mục 3 đã giãn lại cho đủ.
3. Chân dung và người nhỏ trong Tạo nhân vật, Sổ làng, Dáng đi còn theo nét cũ, sẽ vẽ lại.
4. Giếng vẽ xây gạch nhưng giá là 50 đá, vì cấp 1 chưa có gạch.
