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
| Năm người chưa có hồ sơ là ai, làm nghề gì (bác Điền đang là người thứ sáu, `[đề xuất]`). Chưa có câu trả lời, đang dùng năm người ở mục 7.2 | Bốn |
| Lịch ngày hội của dân làng. Đã chốt ngày 27/12/2026, ở mục 8 | Năm |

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

## 7. Đợt bốn: làng cấp 4 và 5

Cả mục này là `[đề xuất]`, làm xong 27/12/2026.

### 7.1 Vùng và công trình

| Thứ mới | Luật |
|---|---|
| `doi_tre` | Lối đi ở chỗ hở của lũy tre phía bắc, mở khi làng lên cấp 2. Có tre, gỗ, mỏ đá, rau rừng |
| `dong_ben_song` | Mở khi có `cau_go`. Ruộng cạn, ruộng nước và đất dựng xóm thứ hai |
| `cau_go` | Chỉ đặt được đúng chỗ cuối đường phía đông; đang dựng thì chưa qua được |
| `nha_ngoi_ba_gian` | Đón một hộ như nhà tranh, đủ chỗ cho cả nhà bốn người |
| `bep_lang` | Xưởng: gạo ra cơm trắng, gạo với đậu ra bánh chưng, đậu ra tương |
| `cho_lang` | Ngày phiên (bốn, năm ngày mỗi mùa) mua giá hơn thuyền một phần tư. Ngày thường phải có người ngồi chợ mới mua bán được, theo giá thuyền. Chỉ chợ mua cơm, bánh chưng, tương |
| `dinh_lang` | Dựng 6 đêm. Sáng dựng xong thì hiện lời kết một lần, rồi chơi tiếp tự do |

- Lối chưa mở thì ra tới nơi bấm E, game nói đang chờ gì.
- Vật liệu dựng nhà lấy chung kho cả làng, dù đặt nhà ở vùng nào.
- Người mới chỉ về căn nhà ở cùng bên sông với nơi họ làm. Riêng ông Chài ở bên nào cũng được.

### 7.2 Người mới

Chị Sen theo `GDD.md`. Năm người còn lại do Claude soạn khi chủ dự án vắng, **chưa được duyệt**. Muốn đổi thì sửa tên và lời ở `game/data/chu/vi.json`, nghề và lịch ở `game/data/dan_lang/`, không phải sửa mã.

| `id` | Tên | Nghề | Về khi có | Đỡ việc gì |
|---|---|---|---|---|
| `ong_chai` | Ông Chài | Thả lưới | Cầu gỗ | Sáng nào cũng để vài con cá ở cửa, chiều gánh hàng |
| `co_nep` | Cô Nếp | Nấu bếp | Bếp làng | Trông bếp làng |
| `cu_ti` | Cu Tí | Con cô Nếp | Về cùng cô Nếp | Không đỡ việc, thả diều cho làng có tiếng trẻ con |
| `chi_tham` | Chị Thắm | Chăn trâu, con bác Điền | Chuồng trâu | Cho heo và trâu ăn |
| `thay_khue` | Thầy Khuê | Thầy đồ | Về cùng chị Sen | Không đỡ việc, giữ chuyện đình làng |

Người nhà (`o_cung`) ở chung, không cần thêm căn nhà và không tính thêm hộ, nên vẫn đúng 11 người cùng 8 hộ.

### 7.3 Đầu việc

- [x] **M4-T11. Đồi tre, bên kia sông, cầu.**
  - Xong khi: chưa mở thì không qua được và biết vì sao; dời, dựng cầu không nhốt ai bên kia; bản lưu cũ mở chơi tiếp được.
- [x] **M4-T12. Công trình cấp 4, 5, chợ phiên, đình.**
- [x] **M4-T13. Sáu người mới.**
- [x] **M4-T14. Hình cấp 4, 5.**
- [x] **M4-T15. Đo lại đợt bốn.**
  - Xong khi: máy chơi thử dựng xong đình trong năm đầu, đủ 12 người, không kẹt vật liệu. Đo được: cấp 4 ngày 24, đủ người và cấp 5 ngày 41, xong đình ngày 52.

### 7.4 Còn yếu, để đợt năm

- Xong đình rồi thì tiền dồn lên khoảng 1.700 xu tới ngày 60 mà không còn gì lớn để mua. Ngày hội là chỗ tiêu.
- Máy chơi không nghỉ tay, người thật sẽ chậm hơn. Cần người thật chơi mới biết đình có kịp trong năm đầu không, và chờ có chán không.

## 8. Đợt năm: ngày hội

Lịch ở 8.1 và 8.2 chủ dự án đã đồng ý ngày 27/12/2026, đã làm xong cùng ngày. Giá các thứ góp là `[tạm]`; bản làm xong chủ dự án chưa nghiệm thu.

### 8.1 Khung chung cho cả bốn ngày

| Giờ | Cả làng làm gì |
|---|---|
| 06:00 | Dọn dẹp, bày biện ở chỗ hội. Cho vật nuôi ăn sớm, các việc khác nghỉ một ngày |
| 11:00 | Ăn chung một bữa, ai cũng ngồi cùng chỗ |
| 13:00 | Trò của ngày hội đó |
| 17:00 | Lên đèn, cả làng tụ lại |
| 21:00 | Về nhà, muộn hơn ngày thường một tiếng |

- Chiều hôm trước bà Tơ nhắc một câu và chỗ hội đã treo đèn, để tối đi ngủ có thứ chờ sáng mai.
- Không bắt buộc, không thi thố, không hạn chót. Bỏ lỡ thì năm sau lại có. Cây không được tưới hôm đó chỉ đứng yên như thường.
- Người chơi góp được món trong kho hoặc góp xu; góp nhiều thì chỗ hội bày đẹp hơn. Đây là chỗ tiêu xu sau khi xong đình.
- Chưa có công trình cần thì hôm đó là ngày thường.

### 8.2 Bốn ngày hội

Ngày chọn sao cho không trùng mưa và không trùng ngày thuyền ghé.

| Ngày | Ở đâu | Sáng | Chiều | Tối |
|---|---|---|---|---|
| Hội làng, 8 xuân | Sân đình | Chú Kha dựng cột cờ, cô Nếp thổi xôi, thầy Khuê viết câu đối | Kéo co, đánh đu, chợ phiên dọn ra sân đình | Đốt đuốc, chị Thắm hát, bà Tơ kể chuyện làng |
| Đêm hoa sen, 12 hạ | Quanh ao cá | Ông Chài chèo thuyền hái sen, bà Tơ ướp chè | Nghỉ dưới bóng cây, uống chè sen | Thả đèn hoa sen trên ao, nghe ếch kêu |
| Rước đèn Trung thu, 14 thu | Quán nước ra tới bến đò | Bác Điền chẻ tre, cu Tí theo dán đèn ông sao | Bày mâm quả ở quán nước | Cu Tí dẫn đầu đám rước đèn, về phá cỗ |
| Chợ Tết, 14 đông | Chợ và bếp làng | Chị Sen bày hàng Tết, cả làng ra chợ | Gói bánh chưng ở bếp làng | Ngồi canh nồi bánh; sáng hôm sau, ngày đầu năm, mỗi nhà một cái |

- Hội làng cần `dinh_lang`, nên rơi vào mùa xuân năm hai, đúng lúc xong đình mà chưa có việc lớn kế tiếp.
- Hội không có đánh nhau, chọi gà hay chọi trâu, theo mục 2 của `GDD.md`.

### 8.3 Làm nhẹ tay

- Dùng lại chỗ ngồi tụ họp, động tác cầm đồ và bong bóng thoại đã có. Lịch hội là của cả làng, ghi chung trong `ngay_hoi.json`, không ghi riêng cho từng người.
- Chỗ khác với bảng 8.2: đám rước đèn đi tới lối xuống bến rồi quay về, vì dân không qua lại giữa các vùng; ông Chài hái sen quanh bờ ao, chưa có thuyền trên ao; sạp chợ ở sân đình chỉ để trang trí `[đề xuất]`.
- Công trình của hội dựng ở vùng khác, ví dụ đình ở bên kia sông, thì làng cũ làm hội ở chỗ vẫn hay tụ `[đề xuất]`.

### 8.4 Đầu việc

- [x] **M4-T16. Luật ngày hội.**
  - Xong khi: đủ công trình thì cả làng dự hội đúng giờ, ai cũng có chỗ; thiếu thì là ngày thường; góp một thứ thì trừ đúng một lần và chỗ hội bày thêm; lưu giữa chừng không lệch.
- [x] **M4-T17. Hình và lời ngày hội.**
- [x] **M4-T18. Đo lại đợt năm, phần ngày hội.**
- [x] **M4-T19. Thân thiết đủ năm mức.** Luật ở mục 8.5.
- [x] **M4-T20. Lời nhờ dán ở quán nước.** Luật ở mục 8.6.
- [x] **M4-T21. Cân lại cả năm.** Đo bằng máy chơi; còn chờ người chơi thử.

### 8.5 Thân thiết năm mức `[đề xuất]`

| Mức | Điểm `[tạm]` | Thay đổi thấy được, ngoài một chuyện riêng |
|---|---|---|
| 1 | 3 | Người đó cất tiếng chào khi lại gần |
| 2 | 9 | Trồng hoa hai bên cửa nhà mình |
| 3 | 24 | Cứ 8 ngày để quà một lần trước cửa nhà người chơi |
| 4 | 42 | Cứ 8 ngày sang ngồi trước cửa nhà người chơi một tối; mưa hoặc có hội thì thôi |
| 5 | 66 | Tặng một kỷ vật, bày trên kệ cạnh nhà người chơi |

Điểm chỉ tăng, không quà cáp gì cũng không giảm. Công cụ đỡ việc hơn (gàu đôi, liềm gặt ba ô) chưa làm.

### 8.6 Lời nhờ ở quán nước `[đề xuất]`

- Cạnh quán có một tấm bảng. Làng có quán thì hai ngày thêm một mảnh giấy, nhiều nhất ba mảnh cùng lúc `[tạm]`. Bấm E ở bảng để đọc.
- Mỗi mảnh là một người đang ở làng cần vài món trong kho, có lý do riêng. Gặp đúng người đó thì đưa, hàng lấy từ kho như khi góp hội.
- Giúp xong được nhiều điểm thân hơn tặng quà, có khi được đáp lại một món.
- Không hạn chót, không trừ điểm, không nhắc nhở. Giấy cứ dán đó tới khi giúp xong.

## 9. Rủi ro

| Rủi ro | Cách giữ |
|---|---|
| Mùa thu chỉ là mùa hạ đổi màu | Có hộ mới, có quán để tụ họp; phần lớn lên thật nằm ở đợt ba, nên không kéo dài đợt hai |
| Làm tiếp nhiều nội dung khi chưa có người thật chơi thử | Mỗi đợt là một bản chơi được; góp ý được sửa trước đợt kế |
| Kho và bảng mua bán dài thêm | Cây, cá trái mùa không hiện hạt ở thuyền; bảng đã cuộn được |
