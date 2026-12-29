# Về Làng: MILESTONE_6_PLAN

Bản 29/12/2026. Thế giới mở: người chơi sống tự do trong làng, vừa làm ruộng vừa lo bữa ăn, săn bắn hái lượm, dựng nhà mình và khám phá. Nhãn trạng thái: xem đầu `GDD.md`. Mọi con số là `[tạm]`, nằm trong JSON.

Bản thiết kế đầy đủ, kể cả các game tham khảo cho từng phần: https://claude.ai/artifact/24SppwhSd8qU8w6mfuPxok

## 1. Phạm vi

Chủ dự án chọn "Làm bước 1 tới 4" lúc 10:30 ngày 29/12/2026. Mỗi bước gửi một bản chơi và hỏi một câu. Câu trả lời là "không" thì sửa bước đó trước, không làm bước kế.

| Bước | Nội dung | Câu hỏi khi chơi thử | Bản lưu cũ |
|---|---|---|---|
| 1. Kiếm bữa | Bụng, sức, bếp lửa, sáu món ăn, hái rau dại | Lo bữa ăn có làm ngày vui hơn, hay chỉ phiền? | Mở được |
| 2. Một làng chung | Gộp bản một mình và bản cùng bot; 8 bot lúc đầu, có tính nết, nhớ chuyện, biết từ chối | Nhớ được tên ba bot không? | Bỏ |
| 3. Nhà mình | Đêm đầu ngủ hiên nhà bà Tơ, chọn mảnh đất, dựng lều rồi thêm từng gian, vào trong nhà, bày đồ | Có muốn dựng thêm gian nữa không? | Bỏ |
| 4. Săn và hái ở Đồi tre | Bẫy tre, cung tre, dấu chân, măng, nấm, da, gùi | Lúc giương cung có hồi hộp không? | Mở được |

Bước 5 tới 8 (làng tự sống, Phố chợ, Rừng già, vùng xa) chưa được chọn.

**Vẫn cấm:** thanh máu, mana, ngất, chết, mất đồ, giết mổ vật nuôi, hạn chót cho lời nhờ, dùng lại nội dung game khác.

## 2. Bước 1: Kiếm bữa

### 2.1 Luật

- **Bụng** đếm bằng số phút trong game còn no. Mỗi phút trôi thì bớt một phút, ngủ qua đêm thì bớt một khoản cố định, nên ngủ sớm không bị đói thêm. Hết khoản no thì về 0 rồi đứng yên.
- Bụng dưới mức `doi` thì đi chậm, làm việc lâu hơn, hồi sức chậm. Không có hại gì khác.
- **Sức** từ 0 tới `suc_day`. Việc nào tốn bao nhiêu ghi ở `ton_suc`; việc không ghi là việc nhẹ. Không đủ sức thì phím E báo mệt và làm việc nhẹ kế tiếp nếu có.
- Sức hồi từng bước: đứng nghỉ thì nhanh, đang đi hoặc làm việc nhẹ thì chậm. Mưa mà không đội nón, và mùa đông, thì hồi chậm; đứng gần bếp lửa thì không bị vậy mà còn hồi nhanh hơn. Ngủ dậy đầy sức, bụng rỗng thì chỉ hồi một phần.
- **Bếp lửa** (`bep_lua`) là công trình một ô, có sẵn cạnh nhà mình ở ván mới, bản lưu cũ thì tự dựng. Bấm E thì chọn món, nguyên liệu lấy từ kho của làng, nấu xong ăn luôn.
- Sáu món: ngô luộc, canh rau rừng, trứng rán, cháo cá, canh cua, bánh khoai. Ba món cuối cho thêm lợi thế trong tám giờ: cháo cá thì việc nặng tốn ít sức, canh cua thì hồi sức nhanh, bánh khoai thì đi nhanh. Món sau thay lợi thế của món trước.
- **Ăn ngay** (phím F): đang ôm món ăn được thì ăn một miếng, no ít hơn nấu.
- Đang đói thì bà Tơ mời một bát, mỗi ngày một lần, không lấy tiền.
- Rau dại mọc thêm ở Bãi sông, để có cái hái từ ngày đầu.
- Người chơi máy chưa biết đói ở bước này.
- Khách sang chơi làng bạn thì không đói, không mệt.

### 2.2 Hiển thị

- Dưới ô giờ: một bát cơm vơi dần, một thanh sức, hình món đang cho lợi thế. Không có số.
- Đói thì có một câu báo đúng một lần, bát cơm nhấp nháy nhẹ.
- Bảng chọn món ghi rõ cần gì, còn thiếu gì, no nhiều hay ít, được lợi gì. Theo luật khoảng trống thông tin: món chưa đủ đồ vẫn hiện.

### 2.3 Mã và dữ liệu

| Lớp | Tệp |
|---|---|
| data | `ChiSoSinhTon` trong `CanBang` (khóa `sinh_ton`, không có thì tắt cả phần này), `MonAn` đọc từ `mon_an.json`, khóa `nau_an` của công trình, khóa `moi_an` của dân làng |
| core | `SurvivalSystem`; lệnh `Cook`, `EatHeld`, `AcceptMeal`; mã `HET_SUC`, `CHUA_DOI`; sự kiện `MealEaten`, `BecameHungry` |
| persistence | Bản lưu 16: `bung`, `suc`, `bua`, `ngay_moi_an` của người chơi, đều bỏ trống được |
| presentation | `SurvivalBar`, `CookMenu`; hình vẽ bằng mã trong `tools/hinh/kiem_bua.js` |

### 2.4 Xong khi

- Kiểm thử: bụng vơi đúng số phút, ngủ sớm không đói thêm; đói thì đi và làm chậm đúng hệ số; hết sức thì từ chối việc nặng mà vẫn làm được việc nhẹ; đứng nghỉ thì làm lại được; món nào trừ đúng nguyên liệu; không bao giờ kẹt vì hết đồ ăn; không có `sinh_ton` thì mọi thứ y như cũ; bảo toàn hàng và lưu rồi nạp vẫn đúng.
- Máy chơi một năm vẫn đi hết nội dung, và nhịp các ngày đầu không chậm hơn trước quá một phần mười.

**Đo được (29/12/2026):** các ngày đầu như cũ; đình làng xong ngày 59 thay vì 51, nên bài chơi trọn năm cho tới hết bốn ngày đầu xuân năm sau. Để được vậy, món ăn no gấp đôi số khởi điểm và không tốn củi. `[tạm]`

## 3. Bước 2: Một làng chung

Bước này trả lời: **có nhớ được tên ba người bot không**. Mọi con số là `[tạm]`, lời thoại và tính nết là `[đề xuất]`.

### 3.1 Gộp hai bản

- Chỉ còn một bản: bản đồ rộng 120 × 96, luôn có người chơi máy. Bỏ thẻ `cung_choi`, bỏ khuôn xuất bản thứ hai, bỏ `game/data_cung_choi`.
- `game/data/ban_do/` là bản đồ rộng. Bản đồ làng gốc 40 × 38 dời sang `tools/ban_do/lang_goc/`, là đầu vào của `rong.js` và là bản đồ cho các bài kiểm thử luật.
- Ô lưu mới `user://luu/lang.json`, bản lưu phiên bản 17. Hai tệp cũ `o_1.json` và `cung_choi.json` để nguyên trên máy, không đọc, không xóa; lần đầu mở thì báo một câu.
- Sang thăm làng bạn dùng được như bản một mình. Tệp làng của phiên bản dưới 17 thì từ chối và nói rõ lý do.
- Cây cỏ mọc lại trong ngày chỉ áp dụng ngoài đất làng, để nhịp dựng làng không nhanh hơn chơi một mình.

### 3.2 Tám người bot

- `so_nguoi` trong `ban_choi.json` là 8, tăng được tới số người có đất. Ai cũng có mảnh đất, kho và tiền riêng. Không còn ai mặc nhiên giúp làng.
- Bot không đụng kho làng, không dựng công trình của làng. Ngoại lệ duy nhất là lúc người chơi nhờ và họ nhận lời: khi đó họ gom hàng về kho làng và đóng nhà người chơi đã đặt.
- Chiều tối, người ưa đông thì ra chỗ nghỉ của làng ngồi, để gặp được họ mà không phải đi tìm.

| `id` | Tính | Dễ thấy ở chỗ | Khi nhờ |
|---|---|---|---|
| `an` | Ít nói, khỏe, không ngồi yên được | Chặt cây | Nhận việc nặng ngay từ đầu |
| `binh` | Cẩn thận, lo xa | Ruộng nhà mình | Ruộng mình xong mới đi |
| `cuc` | Hay chuyện, thân nhanh | Bờ nước, bắt cua ốc | Dễ nhận lời |
| `khoa` | Tính toán, nhớ rõ ai nợ ai | Bến đò | Chỉ một lần chưa trả công |
| `loc` | Lười buổi sáng, mê câu | Bờ sông | Chỉ nhận câu cá, trừ khi đã thân |
| `man` | Nhút nhát, thương con vật | Chuồng gà | Phải quen trước |
| `son` | Tò mò, thích chuyện cũ | Nền hoang | Thích đào bới, ghét việc ruộng |
| `thao` | Hay hát, hay quên việc nhưng nhớ người | Đi khắp làng | Chỉ rảnh buổi chiều |

### 3.3 Quen dần

- Chưa nói chuyện lần nào thì trên đầu họ chỉ hiện "Người mới về", trong bảng cả xóm là bóng đen kèm một câu gợi chỗ hay gặp. Chào rồi mới biết tên.
- Đứng cạnh một người bot thì bấm **T** để nói chuyện. Dùng phím riêng vì họ đi lại khắp nơi, nếu dùng E thì hay bấm nhầm khi đang làm việc.
- Độ quen có điểm: chuyện trò 1 điểm mỗi ngày, tưới ruộng hộ 1 điểm mỗi ngày, tặng quà 2 điểm (đúng thứ thích 4 điểm, mỗi ngày một món), giúp đúng lời xin 5 điểm. Ba bậc: biết tên, quen, thân.
- Không điểm nào bị trừ.

### 3.4 Biết nhớ

- Mỗi người giữ năm chuyện gần nhất với người chơi: được tưới hộ, được tặng gì, được giúp gì, đã sang giúp việc gì. Trùng loại và trùng món thì chỉ ghi lại ngày mới.
- Câu chào lấy chuyện gần nhất chưa nhắc lại, có tên món và số ngày đã qua, ví dụ "Hôm kia cậu cho tớ rổ trứng, tớ còn để dành hai quả".
- Bảng cả xóm (Tab) ghi chuyện gần nhất dưới tên từng người.

### 3.5 Biết từ chối

- Nhờ được sáu việc như bản trước, nhờ từng người một, mỗi lần giúp trong ba giờ của game, mỗi người mỗi ngày nhận một lần.
- Xét lần lượt, dừng ở lý do đầu tiên; lý do nào cũng nói thành lời của chính người đó và nói rõ khi nào thì được:

| Mã | Khi |
|---|---|
| `DA_GIUP` | Hôm nay đã giúp rồi |
| `CHUA_CO_NHA` | Họ còn chưa dựng xong căn nhà đầu |
| `CHUA_QUEN` | Độ quen dưới `can_quen` của người đó |
| `CHUA_RANH` | Ngoài giờ rảnh của người đó |
| `KHONG_THICH` | Việc nằm trong `khong_nhan`, và chưa thân |
| `NO_CONG` | Họ đã giúp nhiều hơn mình giúp họ quá `cho_no` lần |

- Bị từ chối thì không mất gì, không giảm độ quen.
- Đang ôm hàng của mình thì họ cất về nhà trước rồi mới sang giúp; hết giờ mà còn ôm hàng của làng thì cất vào kho làng rồi mới về. Không món nào đổi chủ giữa đường.

### 3.6 Biết xin

- Mỗi sáng nhiều nhất một người bot xin người chơi một món mà căn nhà họ đang thiếu, tối đa mười phần. Trên đầu họ có hình món ấy.
- Không hạn chót. Họ tự kiếm đủ thì thôi xin. Đưa bằng hàng trên tay hoặc lấy từ kho làng khi đứng cạnh họ.
- Giúp một lần thì tính là trả một công.

### 3.7 Xong khi

- Mỗi mã từ chối có một kiểm thử; nhờ được, giúp đúng ba giờ rồi về; hàng riêng và hàng làng không lẫn; bảo toàn hàng, tất định, lưu rồi nạp vẫn đúng.
- Người chơi không nhờ ai thì bot không thêm món nào vào kho làng trong bảy ngày.
- Trong ngày đầu, một người chơi ngồi ở chỗ nghỉ dưới gốc đa gặp ít nhất ba người bot khác nhau.
- Máy chơi mười bốn ngày trên bản đồ rộng vẫn có việc mới mỗi ngày.
- Mở game thật: gặp, chào, nhờ, bị từ chối, tặng quà, xem bảng, sang thăm làng bạn.

**Chưa làm ở bước này `[đề xuất]`:** bot biết đói, rủ đi câu, tay nghề lên dần, thẻ công, người thứ chín trở đi dọn tới.

## 4. Bước 3 và 4

Luật chi tiết viết vào đây ngay trước khi làm từng bước.

## 5. Đầu việc

- [x] **M6-T1.** Bụng, sức, bữa ăn trong lõi, bản lưu 16, kiểm thử.
- [x] **M6-T2.** Bếp lửa, sáu món, bà Tơ mời, rau dại ở Bãi sông, việc đầu tiên "nấu một bữa".
- [x] **M6-T3.** Màn hình, hình, tiếng, chữ.
- [x] **M6-T4.** Đo lại nhịp, đóng bản chơi bước 1.
- [x] **M6-T5a.** Gộp hai bản: bản đồ, dữ liệu, ô lưu, khuôn xuất bản, sang thăm.
- [x] **M6-T5b.** Lõi: tám người có đất, độ quen, trí nhớ, nhờ và từ chối, xin; bản lưu 17; kiểm thử.
- [x] **M6-T5c.** Màn hình: phím T, lời thoại riêng, bảng cả xóm, tên ẩn khi chưa quen.
- [x] **M6-T5d.** Đo nhịp, đóng bản chơi bước 2.
- [ ] **M6-T6.** Bước 3: nhà mình.
- [ ] **M6-T7.** Bước 4: săn và hái ở Đồi tre.
