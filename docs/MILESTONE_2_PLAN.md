# Về Làng: MILESTONE_2_PLAN

Bản 26/12/2026. Mốc 2 trả lời một câu hỏi: **trong hai tuần đầu, sáng nào người chơi cũng muốn dậy xem không**. Nhãn trạng thái: xem đầu `GDD.md`. Mọi con số trong file này là `[tạm]`, nằm trong JSON. Chỗ nào `GDD.md` để `[mở]` mà file này chọn một cách làm thì đó là `[đề xuất]`, gom hết ở mục 2 để chủ dự án đổi khi cần.

Luật kiến trúc ở mục 2 của `MILESTONE_1_PLAN.md` giữ nguyên.

## 1. Phạm vi

**Làm:** một mùa xuân 14 ngày, làng từ cấp 1 lên cấp 2, hai vùng `lang_cu` và `bai_song`, ba nền nhà hoang, thuyền buôn, ba loại cây, năm công trình cấp 1, kho chung và cổng làng ở cấp 2, bà Tơ, Chú Kha, Cô Mây, hình và tiếng thật.

**Không làm trong Mốc 2:** thân thiết, lời nhờ, tặng quà, câu cá, vịt, sen, lễ hội, thể lực, mùa khác, tạo nhân vật, sổ làng, thu hồi, xoay, chọn mái tường, vùng `doi_tre` và `dong_ben_song`, làng khác, bản tiếng Anh, trang Steam.

**Cổng sang Mốc 3:** người lạ đón được hộ đầu tiên trong một giờ, không cần hướng dẫn.

**Trước đó còn cổng Mốc 1:** người chơi thử muốn chơi tiếp sau 20 phút. Ngày 26/12/2026 chủ dự án dặn làm liên tục, không dừng giữa các bước, nên Mốc 2 làm song song với việc chờ chơi thử thay vì đợi như `GDD.md` mục 10. Đổi lại, kết quả chơi thử có thể bắt sửa số hoặc bỏ bớt phần đã làm. Bản dùng để chơi thử cổng Mốc 1 giờ là bản Mốc 2 còn vẽ bằng ô màu (`xuat/VeLang-moc2.zip`): nó có đủ mọi thứ của Mốc 1, và Mốc 1 chỉ có một căn nhà nên người chơi hết việc trước 20 phút. Mã Mốc 1 vẫn còn ở `fee8936`.

## 2. Các điểm đã chọn để làm được `[đề xuất]`

| Câu hỏi | Chọn | Vì sao |
|---|---|---|
| Cấp 1 cất gỗ, đá ở đâu (GDD mục 11, câu 6) | Có sẵn một kho nhỏ nhận mọi thứ, chứa 300 | Không có thì người chơi kẹt ngay ngày đầu. Máy chơi thử với kho 200 thì người chơi chậm kẹt hẳn từ ngày 10: kho đầy mà vẫn thiếu 10 gỗ để dựng kho thóc |
| Tay đang ôm hàng mà kho đầy | Bấm Q để đặt hàng xuống ô đang đứng, lúc nào cũng được | Trước đó tay bị kẹt, không nhặt được thứ khác |
| Mang đồ nhẹ (câu 8) | Túi 12 loại cho hạt giống và đồ cũ, mỗi loại tối đa 99. Hàng nặng vẫn ôm tay | Giữ được cảnh gánh hàng, bớt đi lại vô ích |
| Lấy hàng ra khỏi kho | Đứng ở cửa kho, tay trống, bấm E thì chọn món | Mốc 1 chưa có cách nào |
| Thuyền buôn ghé khi nào | Ngày 4, 7, 10, 13 của mỗi mùa, đậu cả ngày ở bến `bai_song` | Theo nếp chợ phiên, ba ngày một lần. Trước đó là ngày 3, 8, 13, tuần hai có những ngày trống |
| Bán hàng thế nào | Chọn món ngay tại thuyền, mỗi lần bán 10, hàng trừ thẳng từ kho làng; mua hạt mỗi lần 5, mua gà từng con và gà vào thẳng chuồng | Gánh từng 10 đơn vị sang vùng khác thì quá mệt |
| Tầm của giếng | 8 ô từ tâm giếng | Một giếng phủ một xóm nhỏ |
| Giếng giúp gì khi tưới | Ruộng trong tầm giếng: tưới một lần ướt ba ô, ô trước mặt và hai ô hai bên | Giếng phải đỡ việc thấy ngay, mà vẫn còn việc tưới cho người làm ruộng về sau |
| Kho chuyên và kho nhỏ cùng nhận một món | Dân gánh vào kho nhận ít loại hơn, tức kho thóc trước kho nhỏ | Hàng khô tự tìm kho thóc, không phải cài đặt gì |
| Kho chung ở cấp 2 | Đưa luôn vào Mốc 2: 100 gỗ, 40 đá, 3 đêm, chứa 200 | Lên cấp phải mở ra một thứ dùng được, không chỉ đổi tên làng. Cần 120 gỗ thì tuần hai phải chờ cây mọc lại mới dựng được |
| Cuối tuần hai tiêu xu vào đâu | Cổng làng ở cấp 2: 60 gạch, 20 ngói, 2 đêm; thuyền bán gạch 3 xu, ngói 5 xu, mỗi lần 20, vào thẳng kho | Thiếu nó thì cuối tuần hai dư hơn 400 xu và ngày 14 trống. Lần thuyền ghé ngày 13 mua đủ thì sáng ngày 14 cổng xong, khép lại hai tuần |
| Cổng làng đặt ở đâu | Trên cỏ hoặc ngang đường đi; ô giữa đi qua được, hai trụ hai bên chặn | Cổng phải bắc qua đường thì mới ra cổng |
| Ngày mưa có gì | Mỗi ngày mưa từ tuần đầu, bà Tơ kể một chuyện mưa ngày xưa | Ngày mưa khỏi tưới nên ít việc, có thì giờ nghe chuyện |
| Cây gỗ, cỏ tranh mọc lại | Sau 4 ngày | Đủ gỗ cho bốn công trình trong hai tuần |
| Đất sét có lại | Sáng sau ngày mưa | Theo GDD mục 8 |
| Mưa | Viết sẵn theo ngày trong JSON: ngày 2, 6, 9, 12 | Không dùng số ngẫu nhiên trong lõi; ngày mưa khỏi tưới nên có giờ làm việc khác |
| Số nền, số lớp | Ba nền sâu dần: 3, 5, 9 lớp, mỗi nền một món đồ cũ ở lớp cuối. Mỗi nền một ngày chỉ dọn xong được một lớp (`"qua_dem": true`) | Dọn hết một nền chỉ tốn khoảng 20 giây, không giữ lại thì ngày đầu đã lộ hết đồ cũ. Ba nền cùng ba lớp thì cả ba món lộ ra ngay ngày 3; sâu dần thì sớm nhất là ngày 3, 5, 9 |
| Bà Tơ đáp lễ khi nhận đồ cũ | Viên gạch hoa được 24 mạ, cái chum được 24 hạt đậu, vừa kín ruộng; nồi đồng không có quà | Ngày 3 người chơi chưa có xu nào để mua mạ, ruộng nước bỏ trống tới ngày 8. Quà là đồ của chính chuyện bà kể |
| Nền dọn xong dùng làm gì | Thành bãi cỏ, dựng nhà mới lên được | Nhà mới mọc trên nền cũ |
| Việc của Chú Kha | Sáng dựng nhà, chiều gánh hàng; không có gì đang dựng thì sáng cũng gánh. Có chú thì công trình bớt một đêm, ít nhất một đêm | GDD giao chú việc dựng nhà; Anh Đoàn tới cấp 2 mới về |
| Đôi quang gánh (sức mang 10 lên 20) | Có ngay khi Chú Kha về, không phải xin hay mua | Hộ đầu tiên về phải thấy nhẹ việc ngay sáng hôm đó |
| Việc của Cô Mây | Sáng và chiều: cho mọi chuồng ăn trước, rồi mang trứng về kho, dù chuồng ở ngoài tầm kho. Không gánh thứ khác | Người chơi đặt chuồng ở đâu cũng được đỡ việc |
| Hộ nào về lúc nào | Làng đã có công trình người ấy chờ, dựng xong, và còn một nhà trống | Mỗi hộ cần một căn nhà, như GDD mục 9 |
| Chỗ ngồi nghỉ | Mỗi người một chỗ riêng, ghi ở `cho_nghi` của bản đồ | Ba người không đứng chồng lên nhau |
| Tên người xưa trong chuyện bà Tơ | Ông giáo Thụ, bà Cả Nhàn, bác Lực | Chuyện phải có tên người mới ra chuyện. Đổi trong `chu/vi.json` |
| Đồ cũ đưa rồi thì đi đâu | Bà Tơ bày cạnh chỗ ngồi | Việc mình làm phải để lại dấu thấy được |
| Tiền | `xu`, bắt đầu với 0 | |
| Dựng nhà ở bãi sông | Không, chỉ dựng ở làng cũ | Dân về ở theo nhà, mà mọi việc làng đang ở `lang_cu`. Vùng nào cấm thì bản đồ ghi `"dung_nha": false` |
| Bản lưu của Mốc 1 | Không chơi tiếp được trên bản đồ mới; game cất riêng thành tệp `.hong` rồi mở ván mới | Bản đồ `lang_cu_m1` đã thay bằng `lang_cu`, nhà cửa cũ sẽ nằm đè lên ruộng và đường |
| Dân ở vùng khác (GDD mục 4.2 ghi: chỉ tính theo lịch, không tìm đường từng ô) | Vùng nào cũng chạy đủ mọi bước | Chỉ tính theo lịch thì người chơi vừa sang sông là việc gánh hàng trong làng dừng lại. Với hai vùng và ba người thì máy vẫn thừa sức; đông dân hơn thì xem lại |
| Dựng nhà ở vùng không có kho | Lấy vật liệu từ mọi kho của làng, kho cùng vùng trước | GDD mục 5.3: vật liệu trừ thẳng từ kho, không phải ôm tới nơi |

## 3. Nhịp hai tuần

Sáng nào cũng phải có một điều mới. Bảng này là đích để cân số, không phải kịch bản ép người chơi theo.

Bảng dưới là số đo của máy ngày 26/12/2026: `AutoPlayer` chơi kiểu người mới (nghĩ 3 giây giữa hai việc, đi vòng 1,6 lần, đọc kỹ, 21:00 về ngủ). `PlaythroughTests` giữ nhịp này: chỉnh số trong `game/data` làm lệch nhịp thì kiểm thử báo ngay. Bảng ghi trước đó cho cả hai tuần khoảng 150 phút là sai, vì máy cứ đi vòng quanh các nền đã dọn xong; đo đúng thì chỉ khoảng 90 phút.

| Ngày | Trời | Điều mới | Phút thật |
|---|---|---|---|
| 1 | Nắng | Bà Tơ chỉ việc; gom gỗ, cắt cỏ tranh, gieo ngô; đặt nhà tranh đầu tiên | 14 |
| 2 | Mưa | Khỏi tưới; đặt sân phơi, chuồng gà | 12 |
| 3 | Nắng | Chú Kha về, có quang gánh; viên gạch hoa, bà Tơ cho mạ, cấy lúa | 8 |
| 4 | Nắng | Thuyền ghé lần đầu; đào giếng | 12 |
| 5 | Nắng | Ngô chín; cái chum, bà Tơ cho hạt đậu; đặt nhà tranh thứ hai, kho thóc | 13 |
| 6 | Mưa | Cô Mây về; làng lên cấp 2; bà Tơ kể chuyện mưa; đặt kho chung | 4 |
| 7 | Nắng | Thuyền lần hai: bán hàng lần đầu, mua gạch | 4 |
| 8 | Nắng | Kho chung xong; bà Tơ kể chuyện | 3 |
| 9 | Mưa | Lúa chín; cái nồi đồng; bà Tơ kể chuyện mưa | 7 |
| 10 | Nắng | Đậu chín; thuyền lần ba: mua mạ, hạt, ngói, gà; đặt cổng làng | 8 |
| 11 | Nắng | Cổng làng xong; mẻ thóc đầu tiên; bà Tơ kể chuyện | 2 |
| 12 | Mưa | Bà Tơ kể chuyện mưa | 1 |
| 13 | Nắng | Thuyền lần bốn: bán thóc | 3 |
| 14 | Nắng | Bà Tơ kể chuyện khép lại hai tuần | 2 |

Hết ngày 14 máy còn khoảng 515 xu mà chưa có gì để mua. Sau ngày 10 thì ngày nào cũng ngắn: tăng chi phí công trình đã đo thử và không làm ngày dài thêm, nên việc mới của Mốc 3 (câu cá, bắt cua ốc) mới là cách chữa.

**Hai mươi kiểu chơi khác nhau.** `Persona` là 20 tính cách (nhanh, chậm, ít đọc, thích ruộng, thích đi dạo…), mỗi kiểu chơi ba ván 14 ngày. Đây là số của máy, không thay được người chơi thử.

| 60 ván | Trước khi sửa | Sau khi sửa |
|---|---|---|
| Ngày trống, không có gì mới | 7 % số ngày; riêng tuần hai 9 %, có ngày tới 43 % số ván | 0 % |
| Bấm E mà game im lặng | gần như ván nào cũng gặp, 10 loại vật | không còn |
| Đi tìm mà không biết đất sét lấy ở đâu | 23 ván | 12 ván |
| Thời gian chơi tuần hai | 42 phút | 47 phút |
| Cả ván | 110 phút | 117 phút |

Hộ đầu tiên về ở sáng ngày 3, sau khoảng 26 phút, trong hạn 45 phút. Muốn vậy, rơm của căn nhà đầu phải có đủ từ cỏ tranh: 20 bụi, mỗi bụi 2 rơm.

## 4. Luật mới

**Vùng.** Mỗi vùng là một bản đồ, có đồng hồ chung. Bản đồ ghi `"loi_di": [{"o": [20, 23], "vung": "bai_song", "toi": [9, 4]}]`: chân bước vào ô `o` thì sang ngay vùng `vung`, đứng ở ô `toi` của vùng đó. Hai vùng phải có lối qua lại nhau. Không dựng được thứ gì chặn mất ô `o` và ô `toi`. Ngủ ở đâu thì sáng ra cũng đứng trước nhà mình. Vùng không có người chơi vẫn chạy đủ mọi bước, để kết quả không phụ thuộc người chơi đứng ở đâu.

**Kho và tay.** Cửa kho, tay trống, bấm E: chọn món trong bảng, lấy cho đầy tay; giờ dừng khi bảng mở. Quang gánh nâng sức mang từ 10 lên 20. Bấm Q thì đặt hết hàng trên tay xuống ô đang đứng, chỉ gộp với đống cùng món trên chính ô đó; không tốn thời gian.

**Túi.** Món có `"loai": "do_nhe"` tự vào túi khi nhặt, không ôm trên tay, không vào kho. Phím 1 tới 9 chọn món dùng trước. Túi đầy thì đồ nằm lại trên đất.

**Cây.** Gieo một ô tốn một hạt: hạt đang chọn trong túi, hạt đó không hợp ô ruộng thì lấy hạt hợp đầu tiên. Tên việc gieo ghi luôn mấy đêm chín và được gì. Trời mưa thì mọi ô coi như đã tưới. Ruộng nước lúc nào cũng ngập nên lúa không cần tưới, và chỉ lúa mới gieo được ở đó.

**Trời.** `thoi_tiet.json` ghi sẵn các ngày mưa của từng mùa, hết 14 ngày thì lặp lại. Sáng ngày mưa có tin báo.

**Mọc lại.** Tài nguyên ghi `"moc_lai": {"so_dem": 4}` hoặc `{"sau_mua": true}`. Chỗ có công trình, đống hàng, ô cửa, lối đi, hoặc mọc lên thì bít mất đường, thì chưa mọc; đêm sau xét lại.

| `id` | Đêm | Ruộng | Ra | Hạt |
|---|---|---|---|---|
| `ngo` | 4 | cạn | 3 ngô, 2 rơm | có sẵn 24 |
| `dau_nanh` | 5 | cạn | 4 đậu nành | thuyền bán |
| `lua` | 6 | nước | 4 lúa tươi, 5 rơm | thuyền bán mạ |

**Phơi.** Lúa tươi đổ lên `san_phoi`, qua một ngày nắng thì thành thóc. Mưa thì chưa khô, không hỏng. Kho không nhận lúa tươi. Lúa đang phơi thì chưa nhặt lên được; khô rồi thì là đống thóc như mọi đống hàng, người chơi hoặc dân gánh về kho. Đi qua sân phơi được.

**Nền nhà hoang.** Đứng cạnh nền, giữ E. Dọn tới đâu lớp dưới lộ ra tới đó. Làm dở lớp nào thì mai làm tiếp lớp đó; xong một lớp thì lớp dưới phải để qua đêm. Hàng rơi dưới chân người dọn. Nền chưa dọn xong thì chặn đường và không dựng nhà lên được; dọn xong là bãi cỏ.

| Nền | Các lớp, từ trên xuống | Món đồ cũ |
|---|---|---|
| `nen_nha_cu` | cỏ dại 4 rơm; đá vụn 20 đá; gạch vỡ 10 đá | viên gạch hoa |
| `nen_nha_sap` | cỏ dại 4 rơm; mái rơm sập 8 rơm; xà gỗ mục 30 gỗ; đá vụn 20 đá; gạch vỡ 10 đá | cái chum sành |
| `nen_nha_lon` | cỏ dại 4 rơm; mái rơm sập 8 rơm; xà gỗ mục 20 gỗ; đá vụn 15 đá; gạch vỡ 15 đá; xà gỗ mục 20 gỗ; đá vụn 15 đá; tro bếp 8 hạt đậu nành; nền đất nện 10 đất sét | cái nồi đồng |

Mỗi lớp 6 tới 10 nhát. Mang đồ cũ cho bà Tơ thì nghe một chuyện, và có khi được quà; quà vào túi, túi đầy thì rơi dưới chân. Ba nền cho 90 đá, vừa đủ một cái giếng và một kho chung.

**Thuyền buôn.** Đứng cuối cầu bến, bấm E thì mở bảng mua bán, giờ dừng khi bảng mở. Món nào làng chưa có vẫn hiện, để biết thuyền thu mua gì. Chưa có chuồng gà, hoặc chuồng đầy, thì không mua gà được. Sáng ngày thuyền ghé có tin báo.

| Bán | Xu | Mua | Xu |
|---|---|---|---|
| ngô, trứng | 3, 4 | hạt ngô | 1 |
| thóc, đậu nành | 5, 4 | mạ, hạt đậu | 2, 3 |
| gỗ, rơm | 2, 1 | gạch, ngói | 3, 5 |
| | | gà | 40 |

**Cấp làng.** Đọc điều kiện từ `data/cap_lang.json`: 2 hộ mới và `kho_thoc`. Công trình có `cap_lang` cao hơn cấp hiện tại thì hiện mờ, kèm điều kiện mở. Cấp tính lại từ số hộ và số công trình đã xong, không ghi trong bản lưu; sáng ra đủ điều kiện thì có tin báo. Bà Tơ không tính là hộ mới.

**Người.** Đứng trước mặt ai thì bấm E để nghe, giờ dừng khi khung trò chuyện mở; bấm "Nghe tiếp" để nghe câu khác. Mỗi câu trong `dan_lang/*.json` có thể kèm điều kiện `khi`: ngày, trời mưa, thuyền ghé, đang dựng, có hoặc chưa có công trình, người, đồ cũ đã đưa. Câu xếp trên được nói trước, và phải có ít nhất một câu lúc nào cũng nói được. Việc khác trên cùng ô, như cất hàng ở cửa kho, luôn đứng trước trò chuyện. Bà Tơ ở sẵn từ đầu, ban ngày ngồi dưới gốc đa. Có món đồ cũ trong túi thì khung trò chuyện có thêm nút đưa; đưa rồi thì nghe chuyện của món đó.

## 5. Đổi trong mã và dữ liệu

```text
src/VeLang.Core/     Region.cs (các hệ thống của một vùng), CalendarSystem (mưa và ngày thuyền ghé), RuinSystem, TradeSystem, BagSystem, DryingSystem, LevelSystem, HelpSystem (người đỡ việc gì), TalkSystem
game/data/           thoi_tiet.json, thuyen.json, cap_lang.json, nen_hoang/, ban_do/lang_cu.json, ban_do/bai_song.json
game/art/            hình thật, tên tệp trùng id; thiếu hình thì vẽ ô màu như Mốc 1
game/audio/          tiếng và nhạc
```

**Bản lưu phiên bản 2.** Mọi thứ thuộc một vùng dời vào danh sách `vung`, mỗi phần tử có `lang_id` và `vung_id`; người chơi có `lang_id`, `vung_id` riêng. Ván chơi có thêm `xu` là tiền và `do_cu_da_trao` là các món đồ cũ đã đưa. Bản lưu của Mốc 1 phải nâng lên được.

```json
{
  "phien_ban": 2,
  "ngay": 5,
  "buoc_trong_ngay": 1482,
  "id_ke": 22,
  "nguoi_choi": {"lang_id": "lang_chinh", "vung_id": "lang_cu", "x": 23.5, "y": 4.5, "huong": "len", "tay": null, "dang_lam": null},
  "vung": [
    {
      "lang_id": "lang_chinh", "vung_id": "lang_cu", "ban_do": "lang_cu_m1",
      "cong_trinh": [], "dong": [], "ruong": [], "da_lay": [], "vat_nuoi": [], "dan_lang": []
    }
  ]
}
```

## 6. Đầu việc

Cách làm và các kiểm thử chung như Mốc 1. Mỗi đầu việc một nhánh từ `dev`.

- [x] **M2-T1. Nhiều vùng.** Trạng thái theo vùng, lối đi giữa hai vùng, bản lưu phiên bản 2.
  - Xong khi: mọi kiểm thử Mốc 1 vẫn qua; bản lưu mẫu của Mốc 1 nâng lên rồi chơi tiếp giống hệt; sang vùng bên rồi quay lại thì không mất gì; việc ở vùng vắng người chơi vẫn chạy như khi có mặt.
- [x] **M2-T2. Tay, túi, kho.** Lấy hàng khỏi kho, túi đồ nhẹ, chọn hạt để gieo.
  - Xong khi: bảo toàn hàng tính cả túi; đầy túi thì đồ nằm lại trên đất.
- [x] **M2-T3. Trời, đất, cây.** Mưa, mọc lại, đất sét, ruộng nước, ba loại cây, hai bản đồ mới.
  - Xong khi: ngày mưa khỏi tưới; lúa chỉ gieo được ở ruộng nước; cây gỗ mọc lại không đè lên công trình hay người.
- [x] **M2-T4. Nền nhà hoang.**
  - Xong khi: dọn dở, ngủ, mai làm tiếp đúng chỗ; dọn xong dựng nhà lên được.
- [x] **M2-T5. Thuyền buôn.**
  - Xong khi: mua bán không tạo ra hay làm mất hàng và xu; ngày thuyền không ghé thì bến trống.
- [x] **M2-T6. Công trình cấp 1 và cấp làng.** `san_phoi`, `kho_thoc`, `chuong_ga`, `gieng`, và `kho_chung`, `cong_lang` của cấp 2.
  - Xong khi: hàng khô tự tìm kho thóc; đủ điều kiện thì sáng hôm sau làng lên cấp.
- [x] **M2-T7. Người làng.** Bà Tơ, Cô Mây, Chú Kha dựng nhà buổi sáng, khung trò chuyện.
  - Xong khi: Cô Mây về rồi thì cả ngày không cần tới chuồng mà gà vẫn được ăn, trứng vẫn về kho.
- [ ] **M2-T8. Hình thật.** Theo mục 7. Chỗ cắm hình xong 26/12/2026; đủ hình tạm cho hai vùng, hình nào vẽ lại xem mục "Hình tạm" của `PROGRESS.md`.
- [x] **M2-T9. Tiếng.** Theo mục 7.
- [ ] **M2-T10. Cân số và bản chơi thử.** Máy chơi thử trọn 14 ngày để so với mục 3, rồi người thật chơi. Phần máy xong 26/12/2026; còn chờ người thật, và làm lại một lượt sau khi có hình và tiếng.

## 7. Hình và tiếng

Theo `ART_UI_SPEC.md`. Giá tra ngày 26/12/2026, tính bằng lượt vẽ của PixelLab. Tài khoản có 40 lượt dùng thử, đã dùng 20, còn 20; hết thì mỗi ngày được 5 lượt. SpriteAI có 15 lượt.

| Nhóm | Số hình | Lượt |
|---|---|---|
| Nền: cỏ và đường, cỏ và ruộng, cỏ và nước | 3 bộ | 3 |
| Cây, cỏ tranh, lũy tre, cây đa, đống hàng, đồ cũ, thuyền | khoảng 16 | 16 |
| Nhà mình, kho nhỏ, nhà tranh ba hình, bốn công trình cấp 1 | khoảng 11 | 11 |
| Người: người chơi, bà Tơ, Chú Kha, Cô Mây | 4 | 8 |
| Dáng đi bốn hướng cho bốn người | 16 | 32 tới 64 |
| Vẽ lại hình chưa đạt | - | khoảng 30 |
| **Cộng** | | **khoảng 100 tới 130** |

- Lô thử nét đi trước, tối đa 10 lượt: một nhà tranh, một cây, một bộ nền cỏ và đường, một người chơi đứng yên. Vẽ một lượt hết 5, còn 5 để vẽ lại hình chưa đạt. Ghép thử vào game, chủ dự án duyệt nét rồi mới vẽ tiếp.
- Đổi màu về đúng bảng màu mục 4 của `ART_UI_SPEC.md` bằng mã của mình, không tốn lượt.
- Dáng đi có thể tự chỉnh từng khung bằng công cụ sửa điểm ảnh miễn phí của PixelLab, để khỏi tốn 32 tới 64 lượt.
- Chỗ cắm hình: thả tệp PNG vào `game/art/`, đúng tên là game dùng ngay, thiếu tệp nào thì chỗ đó vẫn là ô màu. `ArtTests` soát tên và kích thước.

| Hình | Tên tệp | Cách xếp |
|---|---|---|
| Nền lặp lại, đất đã tưới, lớp của nền hoang | `co.png`, `ruong_uot.png`, `lop.co_dai.png` | 1 tới 4 ô 16 × 16 xếp hàng ngang; mỗi chỗ trên bản đồ dùng một ô, để mặt đất không lặp thành hàng |
| Nền ghép mép với cỏ | `duong_dat.png` | 64 × 64, 16 ô hình. Số thứ tự là tổng của 8 (trên trái), 4 (trên phải), 2 (dưới trái), 1 (dưới phải) cho những góc là đường. Góc không phải đường để trong suốt. Hai nền ghép giáp nhau thì nền đứng sau trong `o_dat.json` nằm trên |
| Cây chặn đường | `cay_go.png` | Tối đa 48 × 64, gốc ở giữa cạnh dưới |
| Bụi đi qua được | `co_tranh.png` | Như nền lặp lại, hoặc một bụi đứng tối đa 24 × 32 |
| Cây đa, lũy tre | `cay_da.png` | Tối đa 112 × 112, đứng ở cạnh dưới của cụm ô. Cụm rộng hơn hình thì xếp nhiều hình cạnh nhau |
| Cây trồng | `ngo.png` | Mỗi hình rộng 16, cao tới 32; xếp từ mới gieo tới chín, hình cuối là lúc chín |
| Món hàng, đồ cũ | `mon.go.png` | 16 × 16; một hình, hoặc bốn hình cho bốn mức của đống. Dùng cho đống trên đất, hàng đội đầu và mọi bảng |
| Thuyền | `thuyen.png` | Rộng 80, cao 32 tới 64 |
| Công trình | `nha_tranh.khung.png` | Mỗi hình một tệp; bằng nền, cộng tối đa 8 px mỗi bên và 16 px phía trên. Lòng cửa rộng 8, cao 17 ở giữa cột cửa, dưới còn 1 px ngưỡng cửa; buổi tối game tô đèn đúng chỗ đó |
| Người | `nguoi_choi.png` | Khung 24 × 32; 4 hàng là xuống, lên, trái, phải; 4 cột là dáng đi. Chỉ có 1 hàng hoặc 1 cột cũng dùng được |
| Vật nuôi, xe trâu | `ga.png` | Tối đa 32 × 24 |

- Hàng trong kho: hình kho chừa một khung tô đặc `#3A2217`, cách hai mép nền 4 px, đáy cao hơn chân 11 px, cao nửa bề sâu của nền. Game thấy khung đó thì vẽ mỗi món một cột vào trong. Hình tạm chưa có khung thì hàng xếp bằng hình món hàng.
- Tiếng và nhạc `[đề xuất]`: tiếng động từ kho miễn phí giấy phép CC0, nhạc tự soạn, không nâng gói PixelLab. Đàn tranh tạm thay bằng koto.
