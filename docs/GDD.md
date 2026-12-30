# Về Làng: GDD

Bản 30/12/2026, sửa theo hướng thế giới mở. Luật chơi và nội dung. Hình, màu, màn hình: xem `ART_UI_SPEC.md`. Việc làm ngay: xem `MILESTONE_1_PLAN.md`; trong Mốc 1, số của file đó được ưu tiên.

Nhãn dùng chung cho cả ba file:

| Nhãn | Nghĩa | Người viết mã |
|---|---|---|
| không có nhãn | Đã chốt | Làm đúng, không tự đổi |
| `[tạm]` | Số khởi điểm, chưa cân bằng | Dùng luôn, để trong JSON |
| `[đề xuất]` | Chủ dự án chưa duyệt | Dùng được, để ở một chỗ dễ đổi |
| `[mở]` | Chưa quyết | Không tự làm, hỏi lại |

## 1. Ý tưởng cốt lõi

- **Định hướng mới (chủ dự án chốt 29/12/2026):** thế giới mở, người chơi là một người trong làng, sống tự do: làm ruộng, lo bữa ăn, săn bắn hái lượm, dựng nhà mình, đi khám phá. Dân làng giữ nghề cố định, người chơi thì không bị buộc vào nghề nào. Chơi một mình cùng những người chơi máy cư xử như người thật. Thiết kế và các bước làm: `MILESTONE_6_PLAN.md`. Phần cũ dưới đây trái với mục này thì theo mục này.
- Vòng chơi chính: cần ăn, cần ấm nên phải đi; săn bắn hái lượm cho thịt, da, lá thuốc; ruộng và nhà biến những thứ đó thành cuộc sống tốt hơn; đồ nghề mới mở ra nơi mới.
- **Định hướng nền (chốt 26/12/2026):** giữ nhịp chơi của Stardew Valley, nhưng thứ lớn lên là cả ngôi làng, và việc nhẹ đi nhờ người dọn về chứ không nhờ máy. Lý do và số liệu: `STARDEW_RESEARCH.md`.
- Game nông trại và dựng làng, 2D pixel, chơi đơn, nhịp chậm, bối cảnh làng quê đồng bằng Bắc Bộ. "Về Làng" là tên tạm.
- Người chơi về một ngôi làng gần như bỏ hoang, trồng trọt, chăn nuôi và tự dựng lại nhà cửa, kho bãi để dân quay về.
- Ngôi làng là thứ người chơi chăm, nông trại là nguồn nuôi nó. Mỗi căn nhà dựng xong có một hộ dọn về, mang theo nghề mới, món hàng mới, chuyện mới.

## 2. Bốn trụ cột

Tính năng nào trái một trong bốn điều này thì không làm.

| # | Trụ cột | Luật bắt buộc |
|---|---|---|
| 1 | Xây là để có người dùng | Công trình phải làm cuộc sống trong làng thay đổi thấy được |
| 2 | Tự do mà có cái để lo (đổi 29/12/2026) | Có đói, mệt, mưa rét, và chúng chỉ làm chậm lại. Không thua, không chết, không mất đồ, không đếm ngược |
| 3 | Rộng dần mà sống (đổi 29/12/2026) | Mở từng vùng một, vùng nào mở ra cũng phải có người, có việc, có lịch riêng |
| 4 | Kho bãi tạo nhịp, không tạo việc sổ sách | Nhìn sân kho là biết thiếu gì, không cần mở bảng số |

**Cấm:**

- Đánh nhau với người, hầm mỏ, quái vật. Săn thú rừng bằng đồ tự làm thì được (đổi 29/12/2026), không vẽ máu.
- Thanh máu, mana.
- Ngất, chết hoặc mất đồ khi đói, mệt, rét, thức khuya. Đói, mệt, rét chỉ làm chậm lại; hết sức thì còn việc nhẹ để làm.
- Cảnh giết mổ. Vật nuôi bán được hai loại, bán sống để nuôi và bán thịt để ăn (chủ dự án chốt 30/12/2026), lái buôn dắt đi, không chiếu cảnh mổ, xem `KINH_TE.md` mục 3. Quên cho ăn thì con vật chỉ ngừng cho sản phẩm.
- Hàng hỏng mất. Đồ tươi để lâu chỉ giảm về hạng thường.
- Băng chuyền, bộ lọc nhiều lớp, bảng thống kê bắt buộc phải xem.
- Hạn chót cho lời nhờ của dân làng.
- Dùng lại hình, nhạc, lời thoại, tên gọi của Stardew Valley hay game khác.

**Giữ như Stardew Valley:** trồng theo mùa và tưới mỗi ngày, chăn nuôi, câu cá (trò nhỏ, đơn giản hơn), tặng quà để thân thiết, lễ hội, lưu khi ngủ. Quan trọng nhất là nhịp: tối nào cũng có thứ đáng chờ sáng mai.

**Phát triển thêm:**

| Stardew Valley | Về Làng |
|---|---|
| Vòi tưới, máy móc làm thay người chơi | Mỗi hộ dọn về đỡ một việc: gánh hàng, trông gà, tưới ruộng (mục 9) |
| Phục hồi một tòa nhà cộng đồng | Phục hồi cả làng, từng căn nhà |
| Hầm mỏ để khám phá | Nền nhà hoang: dọn từng lớp, tìm đồ cũ, nghe bà Tơ kể chuyện người từng ở (mục 8.1) |

**Nét riêng (chốt 28/12/2026):** làm cùng nhau. Lúa chín thì cả làng đổi công ra gặt, gặt xong ngồi chung một mâm cơm mới, ngồi chung thì kể chuyện. Xem `MILESTONE_5_PLAN.md`.

**Không phạt, nhưng vẫn phải chọn:** mỗi ngày có khoảng năm việc muốn làm và đủ giờ cho ba, bỏ lại việc nào cũng không mất gì `[đề xuất]`.

**Khoảng trống thông tin (chủ dự án chọn hướng này ngày 29/12/2026, theo video "Triết lý thiết kế game #1" của Ngô Trọng):** người chơi chỉ tò mò khi đã biết một phần. Áp dụng cho mọi màn hình và mọi nội dung mới:

| Cho biết | Giấu đi |
|---|---|
| Có cái gì ở đằng xa, ví dụ bóng đen của đình làng | Nó ra sao khi tới nơi |
| Được gì khi làm xong | Chuyện gì xảy ra trên đường |
| Muốn mở thì phải làm gì, ghi rõ | Mẹo hay, để dân làng nói úp mở rồi tự thử |

Không bày hết mọi thứ từ phút đầu, cũng không để toàn dấu chấm hỏi. Việc ngay trước mắt thì luôn nói rõ.

**Để sau bản đầu:** kết hôn, sinh con, nhiều người chơi chung một làng cùng lúc, bản điện thoại.

## 3. Vòng lặp chơi

1. Làm đồng, chăm vật nuôi, nhặt gỗ và đá, dọn nền nhà hoang.
2. Đưa hàng về kho. Phần dư đem bán.
3. Dựng công trình bằng vật liệu trong kho. Nhà cao dần qua từng đêm.
4. Dân mới dọn về, mỗi căn nhà đón một hộ.
5. Làng có nghề mới, mở bản vẽ và món hàng mới.
6. Việc tay chân nhẹ đi vì dân làng lo chở hàng, trông gà, tưới ruộng. Quay lại bước 1.

- Ngày mẫu: sáng xem nhà đêm qua dựng tới đâu, tưới vườn, nhặt trứng; trưa chặt tre hoặc đào đất sét; chiều cất kho, đặt móng nhà mới; tối ghé quán nước rồi ngủ.
- Mục tiêu đo được: hộ đầu tiên dọn về trong một giờ chơi đầu.
- Việc chỉ để thư giãn, không cho thưởng: nằm võng, uống nước chè, thả diều, chụp ảnh làng.

### 3.1 Một nút E và công cụ

- Mọi việc tay chân dùng một nút E, game tự chọn việc theo ô trước mặt. Không có thanh chọn công cụ.
- Rìu, cuốc, gàu có sẵn từ đầu. Chỉ việc mới mới cần thêm công cụ, như cần câu và giỏ bắt cua ốc.
- Có công cụ là dùng được mãi: không hỏng, không mất, không chiếm ô túi. Riêng cần câu và cung có độ bền, hỏng thì sửa bằng xu hoặc tre, không bao giờ mất (chủ dự án yêu cầu ngày 30/12/2026, `CAU_CA.md` mục 3.11, `KINH_TE.md` mục 6).
- Công cụ mới do dân làng tặng, không bán bằng xu `[đề xuất]`; riêng cần câu tốt hơn thì mua của ông Chài. Rèn lại công cụ đang có cho tốt hơn thì trả xu cho thợ rèn ngoài phố chợ `[đề xuất]`. Thân hơn thì được đồ đỡ việc hơn, ví dụ gàu đôi, liềm gặt ba ô `[đề xuất]`.
- Xong mỗi nhát phải thấy đã tay: thanh tiến độ, tiếng, cây rung nhẹ, hàng nảy ra rồi rơi thành đống `[đề xuất]`.

### 3.2 Sổ việc làng

Phím J. Trả lời câu "giờ làm gì", không giao việc: làm đủ thì tự xong, không phải đi nhận hay đi trả. Không hạn chót, không chuỗi ngày, bỏ qua không mất gì. Chi tiết: `MILESTONE_5_PLAN.md` mục 7.

| Phần | Làm gì |
|---|---|
| Việc đầu tiên | Mười bước dạy chơi, mỗi lần hiện một bước, có mũi tên chỉ chỗ |
| Con đường của làng | Năm cấp làng bày ra từ ngày đầu, cấp chưa tới là bóng đen kèm cách lên |
| Việc của làng | Đích của cấp hiện giờ, lên cấp thì có đích mới |
| Hôm nay | Mỗi sáng ba gợi ý của ba người làng |
| Nghe đồn | Câu nói úp mở của dân làng về một mẹo hay |
| Việc chung | Nghe trọn một chuyện kể buổi tối thì cả làng góp xu và hàng làm một món đồ, sáng hôm sau đứng trong làng |

## 4. Thế giới

### 4.1 Nhiều làng

- Thế giới mở gồm nhiều làng.
- Cấu trúc: làng (`lang_id`) → vùng (`vung_id`) → bản đồ ô lưới. Mỗi vùng là một bản đồ riêng nối với vùng bên cạnh, không làm một bản đồ liền mạch.
- Mọi trạng thái lưu có `lang_id` và `vung_id` ngay từ Mốc 1. Cấm viết mã theo kiểu chỉ có một làng.
- Tới hết Mốc 4 chỉ làm nội dung cho một làng, `lang_chinh`, để không trái trụ cột 3 `[đề xuất]`. Lối sang làng khác là bến đò ở Bãi sông `[đề xuất]`.
- **Cùng chơi (chốt 26/12/2026):** mỗi người chơi có làng riêng và sang thăm làng của nhau. Bản đầu chưa chơi chung một làng cùng lúc.
- Khi sang thăm thì đi đò, dạo chơi và để lại quà, không sửa được làng bạn. Hai bên gửi nhau tệp làng, không cần máy chủ `[đề xuất]`.
- `[mở]` Số làng, tên và nghề riêng từng làng, cách đi và thời gian đi, có được dựng nhà ở làng khác không, kho các làng có nối nhau không.

### 4.2 Các vùng của `lang_chinh`

| `vung_id` | Vùng | Có gì | Mở khi |
|---|---|---|---|
| `lang_cu` | Làng cũ | Đất dựng nhà, nông trại, nền nhà hoang (mục 8.1); cây dại, đá vụn, cỏ tranh đủ cho cấp 1 | Từ đầu |
| `bai_song` | Bãi sông | Đất sét, chỗ câu cá, bến đò | Từ đầu |
| `doi_tre` | Đồi tre | Nhiều gỗ, tre, mỏ đá, rau rừng | Làng cấp 2 |
| `dong_ben_song` | Đồng bên kia sông | Ruộng lớn, đất dựng xóm thứ hai | Có cầu gỗ |
| `pho_cho` | Phố chợ | Phiên chợ ba ngày một lần, thợ rèn, thợ may, hàng lạ; không dựng nhà | Từ đầu |

- Người chơi đi bộ qua lại tự do giữa các vùng đã mở.
- Dân ở vùng khác chỉ tính theo lịch. Chỉ người trong vùng đang hiện trên màn hình mới tìm đường từng ô.

### 4.3 Thời gian `[tạm]`

| Đơn vị | Giá trị |
|---|---|
| 1 ngày | 15 phút thật |
| 1 mùa | 14 ngày |
| 1 năm | 4 mùa, 56 ngày, 14 giờ chơi |

Người chơi chỉnh được tốc độ thời gian. Giờ dừng khi đang đặt nhà.

### 4.4 Cấp làng

| Cấp | Tên | Điều kiện | Mở công trình |
|---|---|---|---|
| 1 | Xóm hoang | Bắt đầu game | `nha_tranh`, `san_phoi`, `kho_thoc`, `chuong_ga`, `gieng` |
| 2 | Xóm có khói bếp | 2 hộ mới, kho thóc | `kho_chung`, `cong_lang` `[đề xuất]`, `ao_ca`, `chuong_heo`, `xuong_moc`, `quan_nuoc` |
| 3 | Làng nhỏ | 4 hộ mới, kho chung, quán nước | `chuong_trau`, `lo_gach`, `coi_xay`, `muong_nuoc`, `cau_go`, `duong_gach` |
| 4 | Làng nghề | 6 hộ mới, đủ xưởng mộc, lò gạch, cối xay | `nha_ngoi_ba_gian`, `bep_lang`, `cho_lang` |
| 5 | Làng có hội | 8 hộ mới, chợ, hai nhà ngói | `dinh_lang` |

- "Hộ mới" không tính bà Tơ. Cấp tính theo hộ và công trình, không theo tiền.
- Tiền dùng cho hạt giống, con giống, hàng ở chợ.
- Dựng xong đình làng là hết cốt truyện chính, sau đó chơi tiếp tự do.

### 4.5 Âm thanh

- Tiếng nền theo giờ và thời tiết: gà gáy, ve, ếch sau mưa, gió qua tre.
- Nhạc thưa, có khoảng lặng, điểm sáo và đàn tranh.
- Tiếng của làng (cưa, cối xay, trẻ con) dày lên theo số dân.

## 5. Công trình

### 5.1 Hai mươi công trình của bản đầu

Chi phí và số đêm là `[tạm]`. Kích thước ô: `ART_UI_SPEC.md` mục 5.

| `id` | Tên | `nhom` | Cấp làng | Chi phí | Đêm | Tác dụng |
|---|---|---|---|---|---|---|
| `nha_tranh` | Nhà tranh | `nha_o` | 1 | 60 gỗ, 40 rơm | 1 | Đón một hộ, tối đa 2 người |
| `nha_ngoi_ba_gian` | Nhà ngói ba gian | `nha_o` | 4 | 120 gỗ, 80 gạch, 60 ngói | 4 | Đón một hộ, tối đa 4 người, có sân riêng |
| `san_phoi` | Sân phơi | `kho_bai` | 1 | 30 đất sét | 1 | Phơi thóc và rơm trước khi nhập kho |
| `kho_thoc` | Kho thóc | `kho_bai` | 1 | 80 gỗ, 30 rơm | 2 | Chứa nông sản khô |
| `kho_chung` | Kho chung | `kho_bai` | 2 | 100 gỗ, 40 đá | 3 | Chứa vật liệu, đồ tươi, hàng làm ra |
| `chuong_ga` | Chuồng gà | `chan_nuoi` | 1 | 50 gỗ, 20 rơm | 1 | Nuôi tối đa 6 gà |
| `ao_ca` | Ao cá | `chan_nuoi` | 2 | 40 đá | 2 | Nuôi cá, thả vịt, trồng sen |
| `chuong_heo` | Chuồng heo | `chan_nuoi` | 2 | 70 gỗ, 30 đá | 2 | Nuôi tối đa 4 heo, cho phân bón |
| `chuong_trau` | Chuồng trâu | `chan_nuoi` | 3 | 90 gỗ, 40 đá | 2 | Nuôi tối đa 2 trâu để cày ruộng, kéo xe |
| `xuong_moc` | Xưởng mộc | `san_xuat` | 2 | 80 gỗ, 20 đá | 2 | Làm đồ nội thất, hàng rào, xe đẩy |
| `lo_gach` | Lò gạch | `san_xuat` | 3 | 80 đá, 40 đất sét | 2 | Nung đất sét thành gạch, ngói |
| `coi_xay` | Cối xay | `san_xuat` | 3 | 60 gỗ, 60 đá | 2 | Xay thóc thành gạo, và cám cho heo, gà |
| `bep_lang` | Bếp làng | `san_xuat` | 4 | 40 gỗ, 60 gạch | 2 | Nấu món ăn, làm bánh, ủ tương |
| `gieng` | Giếng | `ha_tang` | 1 | 50 đá | 1 | Cấp nước cho nhà và vườn xung quanh |
| `muong_nuoc` | Mương nước | `ha_tang` | 3 | 2 đá mỗi ô | 1 | Dẫn nước ra ruộng lúa, khỏi tưới tay |
| `cau_go` | Cầu gỗ | `ha_tang` | 3 | 60 gỗ | 2 | Mở vùng Đồng bên kia sông |
| `duong_gach` | Đường gạch | `ha_tang` | 3 | 2 gạch mỗi ô | 0 | Người và xe đi nhanh hơn |
| `quan_nuoc` | Quán nước | `doi_song` | 2 | 40 gỗ, 20 rơm | 1 | Chỗ dân làng tụ tập, nơi nhận chuyện mới |
| `cho_lang` | Chợ | `doi_song` | 4 | 80 gỗ, 60 gạch | 3 | Họp chợ phiên, bán giá tốt hơn |
| `dinh_lang` | Đình làng | `doi_song` | 5 | 200 gỗ, 150 gạch, 120 ngói | 6 | Mở hội làng, mốc kết của bản đầu |

### 5.2 Món thêm từ màn Dựng nhà `[đề xuất]`

| `id` | Tên | Chi phí | Đêm |
|---|---|---|---|
| `hang_rao_tre` | Hàng rào tre | 10 tre | 0 |
| `cay_buoi` | Cây bưởi | 1 cây giống | 0 |
| `cong_lang` | Cổng làng | 60 gạch, 20 ngói | 2 |

### 5.3 Luật dựng

- Đặt theo ô lưới từ bản vẽ có sẵn. Người chơi chọn mái, tường, sân, cổng, hàng rào; không đặt từng viên gạch.
- Vật liệu trừ thẳng từ kho gần nhất, người chơi không phải ôm tới nơi.
- Bốn hình: `nen`, `khung`, `mai`, `xong`. Trong JSON, `hinh` ghi hình hiện sau từng đêm, gồm `so_dem` + 1 phần tử; công trình dựng nhanh thì bỏ bớt hình giữa.
- Dời công trình miễn phí, không giới hạn số lần, giữ nguyên tiến độ.
- Thu hồi thì hoàn đủ vật liệu `[đề xuất]`.
- Mỗi công trình có một hướng nhìn, mặt tiền quay về phía người chơi. Nút Xoay chỉ lật trái phải. Riêng hàng rào tre xoay được dọc (1 × 3 ô), phím X hoặc chuột phải, không có ô cửa nên nối thành dãy và quây góc được (chủ dự án yêu cầu ngày 29/12/2026).
- Khi đặt, lưới hiện đường đi, nguồn nước, tầm kho.
- Thanh công trình bày đủ mọi công trình từ ngày đầu, tới tận đình làng (chốt 29/12/2026). Công trình chưa tới cấp hiện bóng đen, một câu gợi và cách mở; công dụng và người sẽ về thì để người chơi tự thấy. Thứ đã mở thì luôn hiện đủ giá, số đêm, vật liệu còn thiếu.
- Lối đi còn khóa nói điều nghe thấy, nhìn thấy từ bên này và cách mở, ví dụ "Sau rặng tre nghe có tiếng suối". Nhà trống có mảnh giấy của người muốn về, kèm thứ cần dựng, không ghi tên (chốt 29/12/2026).
- Nhà ở cần nước, đường đi, chỗ tụ họp gần đó. Thiếu thì vẫn đặt được và dân vẫn ở, chỉ ít ra ngoài hơn.
- Nhà tranh chỉ dựng 1 đêm, để hộ đầu tiên về ngay sáng ngày 2 khi người chơi đặt nhà trong ngày 1.
- Hộ mới đến bằng xe trâu hoặc đò, có một cảnh ngắn, rồi bắt đầu làm việc. Bà Tơ ra tận cửa nhà mới đón, hai người nói với nhau một câu, nhà lên khói bếp `[đề xuất]`.
- Công trình nào xong thì sáng đó dân làng ra đứng quanh ngó và mừng một lúc, rồi mới đi làm `[đề xuất]`.
- `[mở]` Tầm cấp nước của giếng.

### 5.4 Kho và vận chuyển

| `loai` | Món | Kho nhận |
|---|---|---|
| `do_kho` | thóc, ngô, rơm | `kho_thoc` |
| `do_tuoi` | rau, trứng, cá | `kho_chung` |
| `vat_lieu` | gỗ, đá, gạch, ngói | `kho_chung` |

Hàng làm ra (đồ mộc, bánh, tương) vào `kho_chung`. Loại của từng món ghi trong `mon.json` `[đề xuất]`.

| Cấp kho | Sức chứa (đơn vị) | Tầm (ô) | Cách chở | Điều kiện |
|---|---|---|---|---|
| 1 | 200 | 12 | Gánh tay | Có sẵn khi dựng kho |
| 2 | 500 | 18 | Xe đẩy | Có xưởng mộc |
| 3 | 1200 | 26 | Xe trâu | Có chuồng trâu và đường gạch |

- Công trình trong tầm kho tự lấy nguyên liệu và tự trả hàng về kho.
- Mỗi lần chở là một việc có nơi lấy, nơi trả, người nhận. Giữ chỗ hàng trước khi đi để hai người không lấy trùng.
- Phải thấy hàng đi trên đường: gánh, xe đẩy, xe trâu. Đường tốt thì đi nhanh hơn.
- Đống hàng cao thấp theo lượng tồn. Biển gỗ trước kho treo hình ba món đang thiếu.
- Bảng số thu gọn, đứng gần kho mới mở `[đề xuất]`. Biển gỗ tính theo công trình kế tiếp người chơi muốn dựng `[đề xuất]`.
- Mức giữ lại: người chơi đặt số tối thiểu cho từng món ngay ở cửa kho, để dân làng và việc bán hàng không dùng mất. Ngô có sẵn một mức đủ nuôi gà `[đề xuất]`.
- Dân gánh chưa đầy thì tiện đường gom thêm đống cùng món `[đề xuất]`.
- Dân gánh cả lúa tươi ra sân phơi, khô rồi gánh thóc về kho `[đề xuất]`.
- Đống nằm ngoài tầm kho thì game nói rõ "Xa kho, dân không gánh tới" `[đề xuất]`.
- Kho đầy thì xưởng tạm nghỉ, không phạt.
- Chuỗi mẫu: ruộng lúa → `san_phoi` → `kho_thoc` → `coi_xay` → `bep_lang` → `cho_lang`. Đầu game người chơi tự làm cả chuỗi, sau đó giao dần từng khâu cho dân.

### 5.5 Thuyền buôn

Giá, hạn mua mỗi phiên, bán ở đâu, xu đổi ra gì cho cả game: `KINH_TE.md`, chủ dự án duyệt ngày 30/12/2026.

- Ghé bến đò ở `bai_song` từ làng cấp 1, mua hàng dư và bán hạt giống. Có chợ thì bán ở chợ được giá hơn.
- Trước khi làng có lò gạch, gạch và ngói mua của thuyền, hàng vào thẳng kho `[đề xuất]`.
- `[mở]` Mấy ngày ghé một lần, giá mua, giá bán.

## 6. Cây trồng

| Mùa | Cây | Luật riêng |
|---|---|---|
| `xuan` | `lua` lúa, `ngo` ngô, `dau_nanh` đậu nành | Lúa cần ruộng ngập nước, cho cả thóc và rơm |
| `ha` | `rau_muong` rau muống, `dua_hau` dưa hấu, `sen` sen | Rau muống cắt xong mọc lại. Sen trồng trong `ao_ca` |
| `thu` | `khoai_lang` khoai lang, `bi_do` bí đỏ, `lac` lạc | Dây khoai và bí làm thức ăn cho heo |
| `dong` | `su_hao` su hào, `bap_cai` bắp cải, `ca_chua` cà chua | Mùa đông vẫn trồng được |
| Lâu năm | `chuoi` chuối, `buoi` bưởi, `tre` tre | |

- Lúa có hai lần chăm: lùa vịt xuống ruộng khi lúa non, tháo nước khi lúa đứng cái. Mỗi lần thêm lúa, bỏ qua thì vẫn được như thường `[đề xuất]`.
- Lúa chín thì cả làng đổi công ra gặt, rồi ăn bữa cơm mới `[đề xuất]`.
- Việc nhẹ dần: tưới tay → mương nước → trâu cày cả luống. Có hộ làm ruộng về thì họ nhận tưới và gặt (mục 9).
- Mỗi món phải có chỗ dùng trong làng, không chỉ để bán.
- `[mở]` Số ngày chín, sản lượng, giá bán. Riêng ngô có số `[tạm]` trong Mốc 1.

## 7. Vật nuôi

| `id` | Con | Nuôi ở | Cho | Vai trò |
|---|---|---|---|---|
| `ga` | Gà | `chuong_ga`, tối đa 6 | Trứng mỗi ngày | Nguồn thu đầu game |
| `vit` | Vịt | `ao_ca` | Trứng | Thả ruộng bắt sâu, lúa tốt hơn |
| `heo` | Heo | `chuong_heo`, tối đa 4 | Phân bón, heo giống | Ăn cám và rau thừa |
| `trau` | Trâu | `chuong_trau`, tối đa 2 | Sức kéo | Cày ruộng, kéo xe hàng |
| `ca` | Cá | `ao_ca` | Cá tươi | Nguyên liệu cho bếp làng |

- Vật nuôi trong làng vẽ trên hình chỉ gồm trâu đen, gà, vịt, heo; thú rừng thì xem mục 8.2. Cấm bò sữa, cừu và mọi loài khác. Cá không vẽ thành con riêng, chỉ có gợn nước trong ao `[đề xuất]`.
- Vuốt ve, đặt tên, thả rông trong sân phải có ngay từ bản đầu.
- Chuồng ở gần kho thì có người mang thức ăn tới.

## 8. Tài nguyên

| `id` | Lấy ở đâu | Có lại khi |
|---|---|---|
| `go`, `tre` | Chặt cây, để lại gốc | Vài ngày sau; số ngày `[mở]` |
| `da` | Nền nhà cũ lúc đầu, sau đó mỏ lộ thiên trên đồi | `[mở]` |
| `dat_set` | Đào ở bãi sông | Sau mỗi trận mưa |
| `rom` | Cắt cỏ dại, cỏ tranh lúc đầu, sau đó từ vụ lúa | Theo vụ |

### 8.1 Nền nhà hoang

Chỗ để khám phá, thay cho hầm mỏ. Có từ Mốc 2.

- Mỗi nền có vài lớp như cỏ dại, đá vụn, gạch vỡ. Dọn lớp nào được vật liệu của lớp đó. Làm dở thì mai làm tiếp.
- Lớp cuối có một món đồ cũ, ví dụ viên gạch hoa, cái chum, nồi đồng. Mang cho bà Tơ thì được nghe chuyện người từng ở đó.
- Không quái, không câu đố, không mất gì. Nền phải ngắn, ở gần và có bất ngờ.
- Con cháu nhà ấy có thể chính là một hộ dọn về sau này `[đề xuất]`.
- `[mở]` Số nền, số lớp, vật liệu mỗi lớp, nền dọn xong dùng làm gì.

### 8.2 Câu cá, bắt cua ốc

Việc mới để lấp tuần hai, làm trước thân thiết và đồi tre. Có từ Mốc 3.

- Câu cá (chủ dự án chốt 29/12/2026, theo cách câu của Play Together): nhìn bóng cá mà quăng, chờ cắn thì giật, cá vừa và to phải kéo và có thể sổng, câu được thì ghi vào sổ cá. Sổng chỉ mất con cá đó. Luật và số: `CAU_CA.md`.
- Mỗi vùng nước, mùa, giờ, trời có loài riêng. Ngày mưa có cá riêng, để cơn mưa thành tin vui `[đề xuất]`.
- Cua, ốc nằm ở ruộng nước và bãi sông, sáng nào cũng có chỗ mới `[đề xuất]`.
- Cá, cua, ốc là `do_tuoi`: ôm tay, cất kho, bán, đem tặng, sau này nấu ở bếp làng.
- Săn thú rừng làm ở bước 4 của `MILESTONE_6_PLAN.md`: thỏ, dúi, gà rừng, chim trước; hươu, lợn rừng về sau.
- `[mở]` Tên loài và giá của các mùa sau xuân.

### 8.3 Đói, sức và bữa ăn

Chủ dự án chốt mức vừa ngày 29/12/2026. Số nằm trong `sinh_ton` của `can_bang.json` và `mon_an.json`.

- Bụng vơi dần theo giờ. Đói thì đi chậm, làm chậm, không ngất, không mất gì.
- Việc nặng như chặt cây, cuốc nền, đào đất tốn sức. Hết sức thì chỉ còn làm việc nhẹ; đứng nghỉ, ăn, ngủ thì hồi lại.
- Mưa và mùa đông làm hồi sức chậm, trừ khi đội nón hoặc đứng gần bếp lửa.
- Nấu ở bếp lửa bằng đồ trong kho thì no lâu hơn ăn sống. Món ngon cho thêm một lợi thế trong vài giờ.
- Màn hình chỉ có một bát cơm vơi dần và một thanh sức, không có số.
- Không bao giờ kẹt: đang đói thì bà Tơ mời một bát mỗi ngày, không lấy tiền `[đề xuất]`.

## 9. Dân làng

Bản đầu có 12 nhân vật: bà Tơ ở sẵn, 11 người về cùng 8 hộ. Mỗi hộ cần một căn nhà trống. Sáu người dưới đây đã có hồ sơ. Sáu người còn lại chưa được chủ dự án chốt; game đang dùng bác Điền, ông Chài, cô Nếp, cu Tí, chị Thắm, thầy Khuê `[đề xuất]`, xem `MILESTONE_4_PLAN.md` mục 7.2.

- Từ ngày đầu, ông Chài, cô Nếp với cu Tí, chị Sen với thầy Khuê đã ở lều ngoài đầm, làm nghề và tối vào gốc đa ngồi. Họ chỉ dọn vào làng khi có đủ công trình và nhà trống như bảng dưới `[đề xuất]`. Giỏ hàng, thẻ công, tay nghề, chuyện trong ngày: `MILESTONE_6_PLAN.md` mục 6.
- Ngoài phố chợ có thêm năm người, ở đó mãi, không tính vào hộ mới: bà Xuyến, ông Bễ, cô Thoa, bà Riêu, ông Nhị `[đề xuất]`, xem `MILESTONE_6_PLAN.md` mục 7.
- Mỗi hộ dọn về phải đỡ người chơi một việc: chú Kha dựng nhà (riêng Mốc 1 thì gánh hàng), cô Mây trông gà vịt, anh Đoàn gánh hàng, ông Gốm lo gạch ngói, chị Sen đem hàng đi bán.
- Tưới là việc phải làm mỗi ngày mà chưa ai đỡ, nên một trong sáu người còn lại là người làm ruộng, nhận tưới và gặt. Mốc 3 tạm gọi là bác Điền, về khi có kho thóc `[đề xuất]`, xem `MILESTONE_3_PLAN.md` mục 7.2.

| `id` | Tên | Nghề | Về khi có | Mang lại | Thích |
|---|---|---|---|---|---|
| `ba_to` | Bà Tơ | Bán nước chè | Ở sẵn từ đầu | Dạy cách chơi, kể chuyện làng | hoa sen, nước chè, bánh chưng |
| `chu_kha` | Chú Kha | Thợ mộc | Nhà tranh đầu tiên | Sửa nhà, mở bản vẽ mới | gỗ, tre, cơm trắng |
| `co_may` | Cô Mây | Nuôi gia cầm | Chuồng gà | Trông gà vịt khi người chơi đi xa | thóc, rau muống, trứng |
| `anh_doan` | Anh Đoàn | Khuân vác | Kho chung | Hàng tự về kho, sau này đánh xe trâu | cơm trắng, cá, bánh chưng |
| `ong_gom` | Ông Gốm | Thợ gốm | Lò gạch | Gạch, ngói, hoa văn trang trí | đất sét, nước chè, gỗ |
| `chi_sen` | Chị Sen | Buôn chuyến | Chợ | Hạt giống lạ, tin tức từ làng khác | hoa sen, xu, cá |

Lịch ngày thường:

| `id` | Sáng | Trưa | Chiều | Tối |
|---|---|---|---|---|
| `ba_to` | Mở quán dưới gốc đa | Nghỉ trưa trên võng | Kể chuyện làng ngày trước | Đóng quán, về nhà |
| `chu_kha` | Dựng nhà cùng người chơi | Ăn cơm ở quán nước | Đóng bàn ghế ở xưởng | Về nhà tranh |
| `co_may` | Cho gà ăn | Nhặt trứng | Lùa vịt ra ruộng | Ghé quán nước |
| `anh_doan` | Gánh thóc về kho | Ngủ trưa ở sân kho | Chở gạch ra công trình | Ngồi quán nước |
| `ong_gom` | Đào đất ở bãi sông | Nhào đất | Canh lửa lò gạch | Uống chè một mình |
| `chi_sen` | Sang làng bên lấy hàng | Qua đò về làng | Bày hàng ở chợ | Tính sổ ở nhà |

- Lúc rảnh trong giờ làm thì dân làm việc vặt đúng nghề: đẽo gỗ, quét sân, rải thóc, đứng nói chuyện. Việc vặt chỉ để nhìn, không sinh ra hàng.
- Tối dân tụ ở quán nước, chưa có quán thì ở gốc đa, nói chuyện với nhau rồi mới về nhà. Có những chuyện kể nối kỳ, mỗi tối một kỳ, lỡ thì chờ tối sau `[đề xuất]`.
- Chuyện nào có dấu trong làng thì dấu hiện trước, lời kể đến sau (chốt 29/12/2026). Năm dấu đầu: đèn cháy ở nhà hoang, sáo diều đêm, gà gáy lúc nửa đêm, tiếng lục lạc, con đò mục còn buộc dây `[đề xuất]`. Dấu không bao giờ dẫn tới thứ đáng sợ, bỏ qua cũng không sao.
- Hình nhỏ trên đầu cho biết ai đang vui, khát hay mệt. Không có thanh số, không phạt `[đề xuất]`.
- Mỗi người có ba lịch: ngày thường, ngày mưa, ngày hội. Ngày mưa thì trú dưới hiên gần chỗ làm `[đề xuất]`. Lịch ngày hội chốt ngày 27/12/2026, xem `MILESTONE_4_PLAN.md` mục 8.
- Thân thiết 5 mức. Mỗi mức mở một chuyện riêng và một thay đổi thấy được.
- Lời nhờ dán ở quán nước, không hạn chót, bỏ qua không bị giận.
- Nhà gần nhau thì hay sang chơi.
- Mỗi hộ thích ở gần một thứ, ví dụ cô Mây thích gần chuồng gà. Đúng ý thì mở thêm một chuyện, không đúng thì không sao `[đề xuất]`.

| Mùa | Ngày hội | Cần có |
|---|---|---|
| `xuan` | Hội làng | `dinh_lang` |
| `ha` | Đêm hoa sen | `ao_ca` có sen |
| `thu` | Rước đèn Trung thu | `quan_nuoc` |
| `dong` | Chợ Tết, gói bánh chưng | `cho_lang` và `bep_lang` |

## 10. Lộ trình

Chưa qua cổng thì không thêm nội dung. Muốn thêm một tính năng thì bỏ một tính năng.

| Mốc | Nội dung | Qua cổng khi |
|---|---|---|
| 1 | Ô vuông màu: một loại cây, một con gà, một kho, một nhà, một dân làng | Người chơi thử muốn chơi tiếp sau 20 phút mà không cần nhắc |
| 2 | Một mùa, làng cấp 1, hai tuần đầu thật hay; nền nhà hoang, thuyền buôn; hình và âm thanh đúng chất lượng phát hành | Người lạ đón được hộ đầu tiên trong một giờ, không cần hướng dẫn |
| 3 | Câu cá, cua ốc, dân làng có việc vặt và tối tụ họp, thân thiết mức đầu; sau đó demo công khai: làng cấp 1 và 2, hai mùa, trang Steam; hộ làm ruộng; bạn bè sang thăm làng nhau | Phần lớn người chơi demo đi hết nội dung và hỏi khi nào có bản đầy đủ |
| 4 | Bản đầu: 20 công trình, 12 nhân vật, bốn mùa, năm cấp làng; không thêm tính năng mới | Chơi trọn một năm trong game mà không lỗi chặn, không kẹt vật liệu |
| 5 | Làng có hồn: chuyện nối kỳ, chăm lúa, đổi công, bữa cơm mới; sau đó buôn bán có chuyện, rừng già, cồn cát | Người chơi thử nhớ và kể lại được một chuyện trong làng `[đề xuất]` |
| 6 | Thế giới mở: bữa ăn và sức, một làng chung với người chơi máy, nhà mình, săn hái; sáu bước đầu chủ dự án đã chọn làm, bước 7 và 8 chưa chọn | Mỗi bước một bản chơi và một câu hỏi, xem `MILESTONE_6_PLAN.md` |
| 7 | Phát hành, sửa theo phản hồi, sau đó mới tính phần mở rộng | - |

Mốc 5 chia năm đợt, đợt một, hai và năm làm trước khi có người chơi thử Mốc 4 theo lựa chọn chủ dự án giao ngày 28/12/2026, xem `MILESTONE_5_PLAN.md`. Mốc 4 chia năm đợt, xem `MILESTONE_4_PLAN.md` `[đề xuất]`. Mốc 3 chia hai đợt, xem `MILESTONE_3_PLAN.md`. Để có chỗ cho các phần mới: dời màn Tạo nhân vật sang đợt hai của Mốc 3, hoãn bản tiếng Anh và trang Steam, demo chỉ gửi bạn bè `[đề xuất]`.

## 11. Câu hỏi mở

1. Nhiều làng: mọi điểm `[mở]` ở mục 4.1.
2. (Đã chốt 25/12/2026) Dùng C#, nên không làm bản demo chạy trên trình duyệt.
3. (Đã chốt 26/12/2026) Làm để chủ dự án và mọi người cùng chơi cho vui, nên phải làm thật tốt.
4. (Đã chốt 26/12/2026) Chủ dự án, Claude Code, Antigravity và Gemini làm hết. Claude Code làm engine; đồ họa, bố cục, nhân vật do Gemini, Antigravity và Claude cùng làm, xem `ART_WORKFLOW.md`. Hình dựng bằng ba MCP đã cài: PixelLab, SpriteAI, Godot.
5. Tên chính thức. "Về Làng" chưa được kiểm tra trùng tên.
6. Cấp 1 chưa có chỗ cất gỗ và đá: chỉ `kho_chung` nhận, mà nó mở ở cấp 2 và cần 100 gỗ lấy từ kho. Cho sẵn một kho nhỏ nhận mọi thứ từ đầu game `[đề xuất]`. Cần chốt trước Mốc 2.
7. Nhà tranh nào cũng cần 40 rơm, mà lúa chỉ có vụ xuân. Cho lúa hai vụ, xuân và thu, như vụ chiêm và vụ mùa `[đề xuất]`. Mốc 3 đang làm theo hướng này.
8. Mang hạt giống, quà, cần câu bằng gì. Có túi nhỏ cho đồ nhẹ; gỗ, rơm, thóc, gạch vẫn phải gánh `[đề xuất]`. Cần chốt trước Mốc 2.
9. Sang mùa mới thì cây còn trên ruộng ra sao. Cây chín chờ gặt, cây non trả lại hạt `[đề xuất]`. Mốc 3 đang làm theo hướng này, xem `MILESTONE_3_PLAN.md` mục 7.1.
