# Về Làng: MILESTONE_4_PLAN

Bản 27/12/2026. Mốc 4 trả lời một câu hỏi: **chơi trọn một năm trong làng có liền mạch, có lớn lên thật không**. Nhãn trạng thái: xem đầu `GDD.md`. Mọi con số trong file này là `[tạm]`, nằm trong JSON.

Luật kiến trúc ở mục 2 của `MILESTONE_1_PLAN.md` giữ nguyên.

## 1. Đích và chỗ đang đứng

Theo `GDD.md` mục 10: bản đầu có 20 công trình, 12 nhân vật, bốn mùa, năm cấp làng, không thêm tính năng mới. Qua cổng khi chơi trọn một năm trong game mà không lỗi chặn, không kẹt vật liệu.

| Phần | Bản đầu cần | Đã có sau Mốc 3 | Còn thiếu |
|---|---|---|---|
| Mùa | 4 | 2 | thu, đông |
| Cấp làng | 5 | 2 | 3, 4, 5 |
| Công trình ở mục 5.1 của `GDD.md` | 20 | 6 | 14 |
| Nhân vật | 12 | 4 | anh Đoàn, ông Gốm, chị Sen, năm người chưa có hồ sơ |

Mốc 3 đã làm xong nhưng chủ dự án chưa nghiệm thu, và chưa có bạn bè nào chơi thử. Góp ý từ hai việc đó được sửa trước, rồi mới tới đợt kế tiếp ở dưới.

## 2. Chia đợt `[đề xuất]`

| Đợt | Làm | Xong đợt khi |
|---|---|---|
| Một | Mùa thu, quán nước, anh Đoàn | 42 ngày chơi liền; mùa thu ngày nào cũng có ít nhất 8 phút việc |
| Hai | Mùa đông | Một năm đủ bốn mùa, 56 ngày, sang năm thứ hai vẫn chơi tiếp được |
| Ba | Cấp 3: `ao_ca` và sen, `chuong_heo`, `xuong_moc`, `lo_gach`, `coi_xay`, `chuong_trau`, `muong_nuoc`, `duong_gach`; ông Gốm; nâng cấp kho | Làng tự làm được gạch, ngói, gạo; bí và khoai có chỗ dùng là nuôi heo |
| Bốn | Cấp 4 và 5: `cau_go`, `nha_ngoi_ba_gian`, `bep_lang`, `cho_lang`, `dinh_lang`; vùng `doi_tre`, `dong_ben_song`; chị Sen và những người còn lại | Dựng được đình làng |
| Năm | Bốn ngày hội, thân thiết đủ năm mức, lời nhờ, cân lại cả năm | Cổng Mốc 4 |

- Làm đủ bốn mùa trước rồi mới tới cấp 3, để giá vật liệu và nhịp dựng nhà chỉ phải cân một lần trên cả năm.
- Mỗi đợt xong là một bản chơi được. Có góp ý thì sửa trước khi sang đợt sau.

**Phải hỏi chủ dự án trước khi làm,** vì `GDD.md` còn để `[mở]`:

| Câu | Cần trước đợt |
|---|---|
| Năm người chưa có hồ sơ là ai, làm nghề gì (bác Điền đang là người thứ sáu, `[đề xuất]`) | Bốn |
| Lịch ngày hội của dân làng | Năm |

## 3. Luật của đợt một

Cả mục này là `[đề xuất]`.

### 3.1 Mùa thu

Thêm `thu` vào `cac_mua`. Đổi mùa, cây non trả hạt, hạt bán đúng lúc: theo mục 7.1 của `MILESTONE_3_PLAN.md`, không đổi luật nào. Hết thu thì quay lại xuân cho tới khi có mùa đông.

| Cây | Ruộng | Đêm chín | Cho | Riêng |
|---|---|---|---|---|
| `lua` | nước | 6 | như vụ xuân | Vụ mùa, theo câu 7 ở `GDD.md` mục 11 |
| `khoai_lang` | cạn | 4 | 3 khoai | Rẻ, nhanh |
| `lac` | cạn | 5 | 4 lạc | Hạt đắt hơn, cất được ở kho thóc |
| `bi_do` | cạn | 6 | 1 bí đỏ | Hái xong dây lại ra quả sau 3 đêm. Trồng sớm được nhiều lứa |

- Cá: cá rô vẫn còn; thêm cá bống cả ngày, lươn từ 16:00, cá chạch ngày mưa.
- Mưa ít hơn hạ: ba ngày. Thuyền ghé bốn chuyến, có bán ngô cho gà.
- Cỏ và tán lá đổi sang dải màu mùa thu, ngày tạnh có lá rơi theo mục 4.3 của `ART_UI_SPEC.md`.
- Mỗi người trong làng có ít nhất hai chuyện mùa thu. Bà Tơ kể chuyện phá cỗ ngày trước, để dành chỗ cho hội Trung thu ở đợt năm.
- Chỗ dùng ngoài việc bán: khoai là quà bác Điền thích, lạc là quà bà Tơ thích, bí để dành cho heo ở đợt ba.

### 3.2 Quán nước

- Số theo `GDD.md` mục 5.1: cấp 2, 40 gỗ, 20 rơm, 1 đêm. Khóa mới của công trình: `tu_hop`.
- Có quán thì giờ nghỉ trưa và tối cả làng ra ngồi trước quán, bà Tơ ngồi đó cả ngày. Chưa có, hoặc quán đang dựng dở, thì vẫn ở gốc đa. Dời quán thì mọi người theo quán.
- Lời nhờ dán ở quán là việc của đợt năm.

### 3.3 Anh Đoàn

- Về khi có kho chung và một căn nhà trống, sau bác Điền. Cả ngày gánh hàng, kể cả buổi sáng lúc chú Kha bận dựng nhà.
- Thích cá: cá rô, cá mè, cá bống. Cơm trắng và bánh chưng chờ bếp làng.
- Đánh xe trâu là việc của đợt ba.

### 3.4 Thanh công trình

Quán nước là món thứ mười một, thanh chỉ có mười ô. Thanh chia trang, mỗi trang tám ô như mục 6.5 của `ART_UI_SPEC.md`; hai nút ở hai đầu thanh, hoặc phím Q và E, để sang trang.

## 4. Đầu việc đợt một

Cách làm và các kiểm thử chung như các mốc trước.

- [ ] **M4-T1. Mùa thu.**
  - Xong khi: ngày 29 là ngày 1 mùa thu; lúa cấy được vụ thứ hai; bí hái xong ra quả tiếp; bản lưu cũ mở chơi tiếp được.
- [ ] **M4-T2. Quán nước, thanh công trình chia trang.**
  - Xong khi: có quán thì trưa và tối dân ra quán, dời quán thì theo quán, đang dựng dở thì vẫn ở gốc đa; mọi công trình chọn được bằng cả chuột và phím.
- [ ] **M4-T3. Anh Đoàn.**
  - Xong khi: về đúng điều kiện, ba hộ trước vẫn về đúng lúc như cũ; hàng không sai.
- [ ] **M4-T4. Đo lại và xuất bản chơi thử.**
  - Xong khi: máy chơi thử 42 ngày, ngày nào của mùa thu cũng có ít nhất 8 phút việc và không có hai ngày liền không có gì mới; nhịp mùa xuân không lệch; bản Windows đã xuất.

## 5. Đợt hai: mùa đông

Cả mục này là `[đề xuất]`.

### 5.1 Luật

| Cây | Ruộng | Đêm chín | Cho | Riêng |
|---|---|---|---|---|
| `su_hao` | cạn | 4 | 2 su hào | Rẻ, nhanh; chú Kha thích |
| `bap_cai` | cạn | 5 | 1 bắp cải | Bán được giá; cô Mây thích |
| `ca_chua` | cạn | 6 | 3 cà chua | Hái xong ra quả tiếp sau 3 đêm |

- Ruộng nước cạn trong mùa đông và trồng rau được như ruộng cạn, như vụ đông ngoài Bắc. Sang xuân nước vào lại, cây đông còn non thì trả hạt như mọi lần đổi mùa.
- Ruộng cạn nước thì cua nghỉ theo, sang xuân có lại. Ốc ở bãi sông vẫn bắt được.
- Cá: cá diếc buổi sáng, cá trôi cả ngày, cá ngạo từ 16:00, cá chiên ngày mưa. Cá rô nghỉ.
- Mưa ba ngày, thuyền ghé bốn chuyến. Sương dày lúc sáng sớm, tan gần hết buổi trưa, từ 17:00 lại xuống, theo mục 4.3 của `ART_UI_SPEC.md`.
- Bà Tơ kể chuyện nồi bánh chưng ngày trước, để dành chỗ cho chợ Tết ở đợt năm.
- Hết đông là sang năm thứ hai: ngày vẫn đếm liền, màn hình ghi thêm năm. Câu chuyện theo mùa thì năm nào cũng nghe lại được.

### 5.2 Đầu việc

- [ ] **M4-T5. Mùa đông.**
  - Xong khi: ngày 43 là ngày 1 mùa đông; ruộng nước cạn và gieo được rau, ngày 57 có nước lại; bản lưu cũ mở chơi tiếp được.
- [ ] **M4-T6. Năm thứ hai, đo lại, xuất bản chơi thử.**
  - Xong khi: máy chơi thử 60 ngày, ngày đông nào cũng có ít nhất 8 phút việc, không có hai ngày liền không có gì mới, sang xuân năm hai cấy lúa lại được; bản Windows đã xuất.

## 6. Đợt ba: làng cấp 3

Cả mục này là `[đề xuất]`, làm xong 27/12/2026.

### 6.1 Luật

| Công trình | Làm gì |
|---|---|
| `xuong_moc` | 4 gỗ ra một bộ bàn ghế, tối đa 3 bộ một ngày. Có xưởng là có xe đẩy |
| `lo_gach` | 2 đất sét ra 4 gạch hoặc 2 ngói, tối đa 5 mẻ một ngày, làm món làng đang có ít hơn |
| `coi_xay` | 2 thóc ra 2 gạo và 1 cám, tối đa 10 mẻ một ngày |
| `ao_ca` | Sáng nào cũng có vài con cá, mùa hạ thì có hoa sen. Thả được 4 vịt |
| `chuong_heo`, `chuong_trau` | Nuôi 4 heo, 2 trâu; mỗi con mỗi sáng cho 1 phân bón |
| `muong_nuoc` | Nối liền từ sông, ao, giếng hay ruộng nước thì ruộng cách mương 2 ô khỏi phải tưới |
| `duong_gach` | Đi nhanh gấp 1.4 lần |

- Xưởng: ra cửa bấm E, nguyên liệu trừ thẳng trong kho, sáng mai hàng nằm ở cửa. Có người trông thì người đó làm thay: chú Kha xưởng mộc, bác Điền cối xay, ông Gốm lò gạch. Chú Kha chừa lại 100 gỗ, ông Gốm nghỉ khi đã có 150 gạch hoặc ngói.
- Heo ăn cám, cà chua, khoai, bí, rau muống, su hào: món nào kho đang dư nhiều nhất thì ăn món đó. **Heo và trâu không thịt, không bán lại**, chỉ cho phân bón và sức kéo, theo mục 2 của `GDD.md`.
- Bón phân một lần thì cây lớn thêm một đêm. Có trâu thì gieo một nhát được ba ô.
- Nâng kho theo công trình của cả làng, không theo từng kho như mục 5.4 của `GDD.md`: xe đẩy thì chứa gấp 2.5, tầm 18 ô, gánh 20; có trâu và 12 ô đường gạch thì xe trâu chứa gấp 6, tầm 26 ô, gánh 40.
- Thuyền bán thêm đá, vịt, heo, trâu; mua gạo, bàn ghế, trứng vịt, hoa sen.
- Cà chua mỗi lần hái còn 2 quả, giá lên 4 xu, phần thừa để nuôi heo.

### 6.2 Đầu việc

- [x] **M4-T7. Đất mới, công trình cấp 3.**
  - Xong khi: đủ chỗ cho mọi công trình cấp 2, 3 và năm căn nhà mà không phải chặt cây; bản lưu cũ mở chơi tiếp được.
- [x] **M4-T8. Heo, vịt, trâu, ông Gốm, xe chở hàng.**
  - Xong khi: hàng không tự sinh, không tự mất qua mọi xưởng; bốn hộ trước vẫn về đúng lúc như cũ.
- [x] **M4-T9. Hình cấp 3.**
- [x] **M4-T10. Đo lại đợt ba, xuất bản chơi thử.**
  - Xong khi: máy chơi thử 60 ngày lên cấp 3, đón ông Gốm, có trâu; không lúc nào trong năm đầu dư quá 500 xu.

### 6.3 Còn yếu, để đợt bốn

- Sau khi mua trâu (khoảng ngày 38) không còn gì lớn để dựng, nên mùa đông vẫn chưa có công trình hay người mới.
- Sang xuân năm hai số xu dư lại lên khoảng 650. Nhà ngói, chợ và đình ở cấp 4, 5 là chỗ tiêu.

## 7. Rủi ro

| Rủi ro | Cách giữ |
|---|---|
| Mùa thu chỉ là mùa hạ đổi màu | Có hộ mới, có quán để tụ họp; phần lớn lên thật nằm ở đợt ba, nên không kéo dài đợt hai |
| Làm tiếp nhiều nội dung khi chưa có người thật chơi thử | Mỗi đợt là một bản chơi được; góp ý được sửa trước đợt kế |
| Kho và bảng mua bán dài thêm | Cây, cá trái mùa không hiện hạt ở thuyền; bảng đã cuộn được |
