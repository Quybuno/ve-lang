# Về Làng: KINH_TE

Bản 30/12/2026. Kinh tế của cả game. Chủ dự án duyệt cả bảng ngày 30/12/2026. Nhãn: xem đầu `GDD.md`. Mọi con số là `[tạm]`, nằm trong JSON. Chưa có dòng mã nào; đầu việc ở mục 8.

Vòng chính: làm ra hàng → bán lấy xu → xu đổi ra đồ mở được việc mới.

## 1. Luật chung

1. Đồ cơ bản không tốn xu: cần tre, cung tre, rìu, cuốc lúc nào cũng có. Hết sạch xu vẫn chơi tiếp được.
2. Xu mua đồ mở ra thứ mới, không bán món nào chỉ để số to hơn.
3. Mỗi phiên mua có hạn. Trong hạn trả đủ giá, quá hạn còn hai phần ba, làm tròn, ít nhất 1 xu. Phiên sau lại đủ giá.
4. Chỉ cần câu và cung có độ bền. Hỏng thì sửa, không mất. Rìu và cuốc không mòn.
5. Không tăng giá dựng nhà, không thu thuế, không bán thêm ruộng. Mua xong bán lại ngay thì luôn lỗ.

## 2. Số đo trước khi đổi

`AutoPlayer` kiểu người mới, 56 ngày, trên nhánh Phố chợ ngày 30/12/2026. Máy không đi săn, không ra phố. Đơn vị: xu.

| Nguồn | Xuân | Hạ | Thu | Đông | Cả năm |
|---|---|---|---|---|---|
| Trồng trọt | 960 | 770 | 680 | 1.030 | 3.440 |
| Đồ làm ra | 0 | 360 | 930 | 650 | 1.940 |
| Trứng | 40 | 130 | 390 | 210 | 770 |
| Cá, cua, ốc | 30 | 40 | 250 | 120 | 440 |
| Rau rừng | 20 | 0 | 0 | 0 | 20 |
| Tổng | 1.050 | 1.300 | 2.250 | 2.010 | 6.610 |

- Ba mùa đầu, con giống và ngô cho gà tốn 1.420 xu, trứng bán được 560. Câu cá ra khoảng 4 xu một phút.
- Hết năm đầu tiêu gần hết xu. Thêm nguồn thu thì phải thêm chỗ tiêu.

## 3. Vật nuôi: bán sống và bán thịt

Chủ dự án chốt ngày 30/12/2026: bán sống để nuôi và bán thịt để ăn. Câu này thay lệnh cấm giết mổ vật nuôi cũ, chỉ trong việc bán. Vẫn không có cảnh mổ, không vẽ máu, không vẽ xác.

| Con | Mua giống | Bán sống: ngày tuổi, giá | Bán thịt: ngày tuổi, giá | Sinh con |
|---|---|---|---|---|
| `ga` | 40 | 6 ngày, 34 | 10 ngày, 46 | 4 trứng vào ổ, 3 đêm nở 3 con |
| `vit` | 30 | 6 ngày, 26 | 10 ngày, 33 | như gà |
| `heo` | 60 | 4 ngày, 48 | 14 ngày, 140 | heo nái ăn đủ 7 ngày đẻ 3 con |
| `trau` | 150 | nghé 8 ngày, 110; trâu lớn 120 | không bán thịt | hai trâu ăn đủ 10 ngày có 1 nghé |

- Ngày tuổi chỉ tăng ngày nào được ăn. Quên cho ăn thì đứng yên, không hại gì.
- Con non chưa phải cho ăn: gà, vịt, nghé ba ngày đầu, heo hai ngày đầu; những ngày đó vẫn tính là được ăn. Con non chưa đẻ trứng, chưa cày.
- Con giống mua ở thuyền về là đã tới tuổi bán sống.
- Chuồng hết chỗ thì chưa sinh, trứng trong ổ còn nguyên.
- Một ngô nuôi hai con gà, làm tròn lên.
- Ngày phiên, bán với lái buôn ở Phố chợ. Sáng hôm sau họ tới tận chuồng dắt đi, người chơi không phải lùa ra chợ. Tiền trả lúc bán.
- Con đã đặt tên thì hỏi lại một câu trước khi bán.
- Bán sống thì vài con về nhà hàng xóm, còn gặp lại `[đề xuất]`.

## 4. Giá các hàng khác

Giữ giá đang chạy trong `thuyen.json` và `cho_lang.json`, trừ cá:

| Cá | Giá mới | Giá cũ |
|---|---|---|
| Nhỏ | giữ, 1 tới 3 | 1 tới 3 |
| Vừa | cá trê, cá mè, cá trôi 4; lươn, cá ngão 6 | 2 tới 4 |
| To | cá chép 12, cá quả 14, trắm cỏ 15, cá chiên 18, trắm đen 20 | 3 tới 5 |
| `cu_tram` | 120 | 40 |

- `ao_ca` mùa xuân đang cho mỗi sáng một `ca_chep`: đổi sang `ca_diec`, không thì ao tự đẻ ra tiền.
- Cá to và vật nuôi bán từng con, không theo `lo_thu_mua`.

## 5. Bán ở đâu, hạn mỗi phiên

| Chỗ | Ngày | Mua | Giá |
|---|---|---|---|
| Thuyền | như `thuyen.json` | như hiện nay | giá gốc |
| Phố chợ | 3, 6, 9, 12 | mọi hàng và vật nuôi | giá gốc; hai món đang hiếm gấp rưỡi |
| Chợ làng | như `cho_lang.json` | như hiện nay | như hiện nay |
| Hàng xóm, người ở phố | mỗi ngày | đúng món đang cần | như hiện nay |

| Hàng | Hạn đủ giá, mỗi chỗ mỗi phiên |
|---|---|
| Thóc, gạo, ngô, đậu, lạc, rơm, gỗ, rau muống | 40 |
| Rau quả khác, trứng, cá nhỏ, cua, ốc, đồ hái | 12 |
| Cá vừa, thịt rừng, da, bàn ghế, cơm, bánh, tương | 6 |
| Cá to | 4 con, tính chung mọi loài |
| Gà, vịt | mỗi loài 1 con sống, 2 con thịt |
| Heo | 1 con sống, 1 con thịt |
| Nghé, trâu lớn | 1 con |

- Vật nuôi hết hạn thì lái buôn thôi mua. Món khác vẫn bán được với hai phần ba giá.
- Bảng bán ghi rõ "Hôm nay còn mua 12". Hạn riêng của hàng hiếm, 12 đơn vị, giữ như cũ.
- Chợ làng ngày không họp phiên mà có người ngồi thì mỗi ngày tính là một phiên `[đề xuất]`.

## 6. Xu đổi ra gì

| Món | Giá | Mở ra |
|---|---|---|
| Cần trúc dài, cần của ông Chài | 150; 400 và 10 tre | kéo được cá to, cụ trắm; luật ở `CAU_CA.md` mục 3.11 |
| Cung sừng, ông Bễ làm | 220 | bắn xa 9 ô thay vì 7; hươu ở bước sau cần cung này |
| Nới chuồng gà | 90 | thêm 3 gà |
| Nới ao | 90 | thêm 2 vịt |
| Nới chuồng heo | 180 | thêm 2 heo |
| Nới chuồng trâu | 150 | thêm 1 chỗ, cho nghé |
| Mạ nếp, bà Xuyến bán 12 khóm mỗi phiên | 6 | thóc nếp bán 8, thóc thường 5 |
| Rèn, áo bông, nhuộm, đồ lạ, bún riêu, việc chung | như đã có | rìu rèn sau này dọn lối vào Rừng già `[đề xuất]` |

| Cung | Độ bền | Sửa |
|---|---|---|
| Cung tre | 80 phát | 2 tre |
| Cung sừng | 200 phát | 25 xu |

Cung sừng hỏng thì tạm dùng cung tre. Độ bền và giá sửa cần câu: `CAU_CA.md` mục 3.11.

## 7. Nhịp mong muốn trong năm đầu

| Mùa | Kiếm mỗi ngày trước khi đổi | Đích ước tính |
|---|---|---|
| Xuân | 75 | 85 |
| Hạ | 95 | 130 |
| Thu | 160 | 220 |
| Đông | 145 | 210 |

- Cả năm kiếm khoảng 9.000 xu, mua hết mọi thứ cần khoảng 10.000. Cả hai là ước tính, phải đo lại.
- Câu cá to bằng cần xịn được chừng 20 tới 30 xu một phút, ngang làm ruộng.
- Năm hai sẽ lại dư xu vì đồ một lần đã mua hết. Chờ hàng mới ở Rừng già, không vá bằng thuế hay tăng giá.

**Đo ngày 30/12/2026** (KT-T6, `EconomyYearTests`, đặt biến `DO_KINH_TE=1`), xu mỗi ngày: xuân 72, hạ 143, thu 219, đông 237; cả năm 9.382. Hạn mua ở mục 5 là số đã giảm sau khi đo (trước đó 20, 10, gà vịt 2 và 4, heo 2 và 2, đo được 11.203). Xuân thấp vì máy để trứng ấp đàn; đông còn cao hơn đích 13 %. Giá chưa đổi thêm.

## 8. Đầu việc

Làm sau khi Phố chợ và cần câu đã vào `dev`. Mỗi việc một PR.

- [x] **KT-T1. Giá cá và hạn mua.** Giá mục 4, hạn mục 5 cho thuyền và chợ làng, bảng bán ghi hạn còn lại. Hạn đã dùng nằm trong bản lưu.
  - Xong khi: bán tới hạn được đủ giá, quá hạn được hai phần ba, phiên sau đủ lại; bán làm nhiều lần hay một lần đều ra cùng số xu; ao mùa xuân không cho cá to.
- [x] **KT-T2. Phố chợ mua mọi hàng ngày phiên.** Hàng hiếm vẫn gấp rưỡi, trong hạn riêng.
  - Xong khi: ngày thường không mua; không có vòng mua đi bán lại sinh lời giữa thuyền, phố, chợ làng, hàng xóm.
- [x] **KT-T3. Vật nuôi lớn lên, sinh con, bán hai loại.** Số nằm trong `vat_nuoi/*.json`.
  - Xong khi: tuổi chỉ tăng khi được ăn; chuồng đầy thì không sinh; mua xong bán ngay luôn lỗ; sáng hôm sau con vật mới rời chuồng; con có tên thì hỏi lại; bản lưu cũ mở được, con đang có tính là con lớn.
- [x] **KT-T4. Nới chuồng.** Trả xu, chuồng không đổi kích thước nền.
- [x] **KT-T5. Cung sừng, độ bền cung, mạ nếp.** Cần hình mới: cung sừng, lúa nếp, con non của bốn loài. Thiếu hình thì game vẽ ô màu.
- [x] **KT-T6. Đo lại.** `AutoPlayer` biết bán vật nuôi, ra phố, mua đồ mới. So với mục 7; lệch quá một phần mười thì sửa hạn mua trước, giá sau.
