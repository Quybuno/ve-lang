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

## 3. Bước 2 tới 4

Luật chi tiết viết vào đây ngay trước khi làm từng bước, sau khi có phản hồi của bước trước.

## 4. Đầu việc

- [x] **M6-T1.** Bụng, sức, bữa ăn trong lõi, bản lưu 16, kiểm thử.
- [x] **M6-T2.** Bếp lửa, sáu món, bà Tơ mời, rau dại ở Bãi sông, việc đầu tiên "nấu một bữa".
- [x] **M6-T3.** Màn hình, hình, tiếng, chữ.
- [x] **M6-T4.** Đo lại nhịp, đóng bản chơi bước 1.
- [ ] **M6-T5.** Bước 2: một làng chung.
- [ ] **M6-T6.** Bước 3: nhà mình.
- [ ] **M6-T7.** Bước 4: săn và hái ở Đồi tre.
