# Về Làng: MILESTONE_6_PLAN

Bản 30/12/2026. Thế giới mở: người chơi sống tự do trong làng, vừa làm ruộng vừa lo bữa ăn, săn bắn hái lượm, dựng nhà mình và khám phá. Nhãn trạng thái: xem đầu `GDD.md`. Mọi con số là `[tạm]`, nằm trong JSON.

Bản thiết kế đầy đủ, kể cả các game tham khảo cho từng phần: https://claude.ai/artifact/24SppwhSd8qU8w6mfuPxok

## 1. Phạm vi

Chủ dự án chọn "Làm bước 1 tới 4" lúc 10:30 ngày 29/12/2026. Mỗi bước gửi một bản chơi và hỏi một câu. Câu trả lời là "không" thì sửa bước đó trước, không làm bước kế.

| Bước | Nội dung | Câu hỏi khi chơi thử | Bản lưu cũ |
|---|---|---|---|
| 1. Kiếm bữa | Bụng, sức, bếp lửa, sáu món ăn, hái rau dại | Lo bữa ăn có làm ngày vui hơn, hay chỉ phiền? | Mở được |
| 2. Một làng chung | Gộp bản một mình và bản cùng bot; 8 bot lúc đầu, có tính nết, nhớ chuyện, biết từ chối | Nhớ được tên ba bot không? | Bỏ |
| 3. Nhà mình | Đêm đầu ngủ hiên nhà bà Tơ, chọn mảnh đất, dựng lều rồi thêm từng gian, vào trong nhà, bày đồ | Có muốn dựng thêm gian nữa không? | Bỏ |
| 4. Săn và hái ở Đồi tre | Bẫy tre, cung tre, dấu chân, măng, nấm, da, gùi | Lúc giương cung có hồi hộp không? | Mở được |
| 5. Làng tự sống | Ba hộ ở ngoài đầm từ đầu, giỏ hàng trước cửa, buổi giúp và thẻ công, tay nghề, chuyện trong ngày | Có thấy làng vẫn sống khi mình không làm gì không? | Mở được |
| 6. Phố chợ | Vùng mới phía tây, năm người ở phố, phiên chợ ba ngày một lần, mặc cả, hàng lạ, bản đồ giấy | Có tự đi ra chợ khi không ai bảo không? | Mở được |

Lúc 23:16 cùng ngày chủ dự án bảo làm tiếp, hiểu là làm bước 5. Sáng 30/12/2026 chủ dự án lại bảo làm tiếp, hiểu là làm bước 6. Bước 7 và 8 (Rừng già, vùng xa) chưa được chọn.

**Vẫn cấm:** thanh máu, mana, ngất, chết, mất đồ, cảnh giết mổ (bán thịt vật nuôi thì được từ 30/12/2026, xem `KINH_TE.md`), hạn chót cho lời nhờ, dùng lại nội dung game khác.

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

## 4. Bước 3: Nhà mình

Bước này trả lời: **có muốn dựng thêm gian nữa không**. Mọi con số là `[tạm]`, lời thoại là `[đề xuất]`.

### 4.1 Đêm đầu ngủ nhờ

- Ván mới không có nhà sẵn. Người chơi bắt đầu ở cửa nhà bà Tơ, bếp lửa dời về gần gốc đa. Bấm E ở cửa nhà bà Tơ thì ngủ nhờ hiên. Ngủ nhờ bao lâu cũng được, chỉ là sáng dậy sức không đầy.
- Kho có sẵn đủ gỗ và rơm cho một cái lều, nên dựng được ngay từ phút đầu mà không làm chậm nhà của hộ đầu tiên.

### 4.2 Lều, nhà tranh, nhà ngói

- Chọn chỗ bằng màn dựng nhà (B), đặt ở bất cứ đâu trên đất làng. Nền luôn 5 × 3 ô từ lúc còn là lều, nên về sau thêm gian không bao giờ vướng. Mỗi người một nhà; dời miễn phí, đồ trong nhà đi theo.
- Không dùng 15 mảnh đất chia sẵn: mảnh còn trống đều ở phía tây nam, cách kho làng hơn 60 ô.
- Có cái mới thì tốt hơn chứ không bắt buộc, không nợ, không hạn chót.

| Bậc | Cần | Đêm | Sáng dậy đầy sức tới | Được gì |
|---|---|---|---|---|
| Ngủ nhờ | - | - | 70 % | |
| Lều | 10 gỗ, 6 rơm | 1 | 80 %, đêm mưa 65 % vì dột | Chỗ ngủ của mình, ngủ ngay ở cửa |
| Nhà tranh | 50 gỗ, 40 rơm | 2 | 90 % | Vào được trong nhà, thêm được gian |
| Nhà ngói | 80 gạch, 60 ngói, 60 gỗ; đã có ba gian | 3 | 100 % | Mùa đông ngủ dậy không kém |

Giường gỗ cho thêm 10 %, tối đa 100 %. Đói mà ngủ thì vẫn theo `ngu_doi`. Đêm không bao giờ làm mất sức đang có.

### 4.3 Thêm gian

Nhà tranh có sẵn buồng ngủ ở giữa. Mỗi lần dựng một gian, qua đêm thì xong; đang dựng gian này thì chưa đặt gian khác. Trong nhà thấy ngay vách ngăn của gian chưa dựng, ngoài đường thấy nhà dài ra.

| Gian | Dựng khi | Cần | Đêm | Lo việc gì |
|---|---|---|---|---|
| Bếp | Có nhà tranh | 30 gỗ, 20 rơm | 1 | Đặt được bếp trong nhà: món nấu ở đây no lâu hơn một phần tư |
| Gian giữa | Có nhà tranh | 40 gỗ, 20 rơm | 1 | Bày kỷ vật dân làng tặng và bộ bàn ghế |
| Hiên | Có nhà tranh | 30 gỗ, 10 tre | 1 | Chiều tối hàng xóm từ bậc quen trở lên qua ngồi chơi |
| Buồng chứa | Có gian giữa | 40 gỗ, 30 đá | 1 | Đặt được chum gạo, thêm chỗ cho kho làng |
| Xưởng | Có bếp | để ở bước 4 | - | Làm bẫy, cung. Bước 3 chỉ hiện bóng đen và câu "để dành cho nghề đi rừng" |

- Theo luật khoảng trống thông tin: bảng Nhà mình bày đủ bậc và gian từ ngày đầu, ghi rõ giá và cách mở, phần chưa mở là bóng đen.
- Mở bảng bằng ô đầu tiên của màn dựng nhà, hoặc bấm E vào vách ngăn trong nhà.

### 4.4 Trong nhà

- Từ nhà tranh, bấm E ở cửa thì vào nhà; đi ra mép cửa thì về lại đúng cửa ngoài, kể cả khi vừa dời nhà. Ngủ thì bấm E ở giường. Sáng dậy đứng ngoài cửa như trước, để nhìn làng ngay.
- Trong nhà là một vùng riêng (`nha_minh`), bản đồ cố định gồm bốn gian một hàng. Gian chưa dựng thì không đi vào, không đặt đồ được. Dân làng và bot không vào.
- Giờ vẫn chạy. Trong nhà không mưa, không rét.
- Đồ đặt bằng màn dựng nhà, chỉ hiện đồ trong nhà khi đứng trong nhà. Dời miễn phí. Chõng tre có sẵn khi nhà tranh xong và không bỏ đi được, nên không bao giờ mất chỗ ngủ.

| Đồ | Đặt ở | Cần | Việc |
|---|---|---|---|
| Chõng tre | Đâu cũng được | có sẵn | Ngủ |
| Giường gỗ | Đâu cũng được | 40 gỗ | Ngủ, thêm 10 % sức |
| Bếp đất | Gian bếp | 20 đất sét, 10 đá | Nấu ăn, ấm |
| Chum gạo | Buồng chứa | 20 đất sét | Chứa 60, tính chung với kho làng |
| Bàn ghế | Đâu cũng được | 1 bộ bàn ghế, hoặc 30 gỗ | Ngồi chơi |
| Đèn dầu, chậu hoa, chiếu cói | Đâu cũng được | 5 tới 10 gỗ hoặc rơm | Để đẹp, đèn thì sáng |

### 4.5 Mã và dữ liệu

| Lớp | Tệp |
|---|---|
| data | `nha_minh` trong `can_bang.json` (bậc, gian, giá, đêm, phần sức, đồ trong nhà); bản đồ `ban_do/nha_minh.json`; khóa `ngu_nho`, `trong_nha`, `gian`, `giuong`, `nau_no` của công trình; khóa `gian` của ô đất; khóa `trong_nha`, `cua_ra` của bản đồ |
| core | `HomeSystem`: bậc, gian đang dựng, chỗ ngủ, vào ra; lệnh `ExtendHome(id)`; mọi chỗ đang tìm "công trình đầu tiên có `cho_ngu`" chuyển về hỏi một hàm duy nhất |
| persistence | Bản lưu 18, thêm `nha` (gian đã có và đang dựng), tệp `user://luu/nha.json`. Bản lưu 17 không mở tiếp được, được cất riêng |
| presentation | Bảng Nhà mình, cảnh trong nhà; hình vẽ bằng mã trong `tools/hinh/nha_minh.js`, ghép từ từng gian nên mọi tổ hợp đều có hình |

### 4.6 Xong khi

- Kiểm thử: ngủ nhờ được từ đêm đầu; mỗi bậc cho đúng phần sức, đêm mưa và mùa đông đúng luật; không đặt được nhà thứ hai; thiếu hàng hoặc chưa đủ điều kiện thì nói rõ; gian chưa dựng thì không vào, không đặt đồ được; dời nhà rồi ra vào vẫn đúng cửa; không bao giờ mất chỗ ngủ; bảo toàn hàng, tất định, lưu rồi nạp vẫn đúng, kể cả khi lưu lúc đang ở trong nhà.
- Hộ đầu tiên vẫn về ngày 2 hoặc 3.
- Máy chơi mười bốn ngày: có nhà tranh trong tuần đầu, và luôn còn một gian hoặc một món đồ đáng dựng.
- Mở game thật: ngủ nhờ, đặt lều, lên nhà tranh, vào nhà, thêm gian, bày đồ, hàng xóm qua ngồi hiên.

**Chưa làm ở bước này `[đề xuất]`:** nhờ hàng xóm dựng nhà mình, chum nước cho ngày nắng, tay nghề, xưởng.

## 5. Bước 4: Săn và hái ở Đồi tre

Bước này trả lời: **lúc giương cung có hồi hộp không**. Mọi con số là `[tạm]`, lời thoại là `[đề xuất]`. Bản lưu 18 mở được.

### 5.1 Làm đồ

- Bàn chẻ tre đặt ngoài trời bằng màn dựng nhà: làng cấp 2, 10 gỗ, xong ngay. Bấm E thì chọn món để làm, làm xong liền.
- Gian Xưởng mở ở bước này: cần có bếp, 40 gỗ, 20 tre, 1 đêm. Nằm bên trái gian bếp, bản đồ trong nhà cũ giữ nguyên chỗ. Trong xưởng đặt được bàn mộc, làm thêm hai món từ da.

| Món | Làm ở | Cần | Việc |
|---|---|---|---|
| Bẫy tre | Bàn chẻ tre, bàn mộc | 4 tre, 2 rơm | Đồ nhẹ trong túi, gỡ ra dùng lại mãi |
| Cung tre | Bàn chẻ tre, bàn mộc | 8 tre, 4 rơm | Công cụ, có là dùng mãi |
| Gùi | Bàn mộc | 10 tre, 4 da thú | Công cụ, ôm được 20 thay vì 10 |
| Áo da | Bàn mộc | 6 da thú | Công cụ, mưa và mùa đông không còn làm chậm hồi sức |

Không đếm tên: tên bắn ra coi như nhặt lại được, để không thêm việc sổ sách.

### 5.2 Đi khẽ và con thú

Giữ Shift là đi khẽ: chậm một nửa, không gây tiếng. Con thú chỉ có ba dáng, nhìn là biết:

| Dáng | Kéo dài | Người chơi làm gì được |
|---|---|---|
| Cúi ăn | 2.5 tới 5 giây | Đi khẽ lại gần |
| Ngẩng đầu, có dấu trên đầu | 1.2 tới 2.2 giây | Đứng im. Nửa giây đầu nó chưa nhìn rõ, sau đó còn nhúc nhích trong tầm mắt là nó chạy |
| Chạy | tới khi khuất | Thôi con này. Hai giờ sau nó ra ăn ở chỗ khác |

- Đi thường trong tầm tai thì nó ngẩng đầu ngay. Lại sát dưới 1.2 ô thì nó chạy.
- Chỉ người chơi làm thú sợ. Hàng xóm đi ngang không tính, để không mất con thú vì người khác.

| Thú | Giờ ra ăn | Tầm mắt, tầm tai (ô) | Bắt bằng | Được |
|---|---|---|---|---|
| Thỏ rừng | 06:00 tới 10:00, 16:00 tới 20:00 | 6, 5 | bẫy, cung | 2 thịt, 1 da |
| Dúi | không thấy mặt, chỉ có dấu | - | bẫy | 2 thịt, 1 da |
| Gà rừng | 06:00 tới 11:00, 15:00 tới 18:00 | 6, 6 | cung | 2 thịt |
| Chim cu | 08:00 tới 17:00 | 7, 6 | cung | 1 thịt |

### 5.3 Giương cung

1. Đang đi khẽ, có cung, quay mặt về phía con thú trong 7 ô, giữa hai bên không có cây chắn: E là giương cung. Không đi khẽ thì E vẫn là chặt, hái như cũ, nên hai việc không giẫm nhau.
2. Vòng ngắm quanh con thú khép lại trong 1 giây, đứng khít một lát rồi tay mỏi, vòng mở ra và khép lại từ đầu.
3. Bấm E lúc vòng khít thì trúng. Khít bao lâu tùy khoảng cách: 0.9 giây khi trong 2 ô, còn 0.35 giây khi xa 7 ô. Vì vậy lại gần là đáng công.
4. Con thú ngẩng đầu trong lúc mình giương cung thì chỉ còn 1 giây, quá là nó chạy. Bắt đầu giương khi nó đang ngẩng thì nó chạy luôn.
5. Trượt thì nó chạy, không mất gì khác. Trúng thì nó hóa thành đống thịt và da tại chỗ, như cây chặt xong thành gỗ. Không vẽ máu, không vẽ xác. Mỗi lần giương tốn chút sức.

### 5.4 Bẫy và dấu chân

- Mỗi sáng dấu chân thỏ và dấu dúi hiện ra ở chỗ mới, mỗi vệt vài ô. Dúi hay ở gần bụi tre.
- Chọn bẫy trong túi, bấm E ở ô đất trống trong Đồi tre để đặt. Nhiều nhất bốn cái cùng lúc.
- Qua đêm: đặt trên vệt chân thì 85 % có con ấy, đặt đại thì 20 %. Không có gì thì bẫy vẫn nằm đó.
- Có thú thì bấm E gỡ bẫy: thịt và da rơi thành đống, bẫy về túi. Để mấy ngày cũng không hỏng, không mất.

### 5.5 Thú thưa dần

Mỗi loài có một số con: thỏ 4, dúi 3, gà rừng 4, chim cu 5. Bắt một con thì bớt một, cứ hai đêm về lại một. Không loài nào hết hẳn. Tính ra mỗi ngày được khoảng bốn thịt, nên săn không thay được ruộng.

### 5.6 Hái lượm và món ăn

| Thứ hái | Ở đâu | Mùa | Có lại |
|---|---|---|---|
| Măng | Cạnh bụi tre | xuân, hạ | Sau mỗi trận mưa, cần cuốc |
| Nấm | Trong rừng | xuân, thu | Sau mỗi trận mưa |
| Lá thuốc | Rải rác | quanh năm | Mỗi sáng một phần, như rau rừng |

| Món | Cần | Lợi thế |
|---|---|---|
| Thịt nướng | 1 thịt | No lâu |
| Canh măng | 1 thịt, 2 măng | No trọn ngày, làm việc đỡ tốn sức |
| Nấm xào | 2 nấm, 1 rau rừng | Hồi sức nhanh |
| Nước lá | 2 lá thuốc | Hồi nhiều sức ngay, không no |

Thuyền mua thịt 4 xu, da 6 xu, măng 2, nấm 3, lá thuốc 2.

### 5.7 Mã và dữ liệu

| Lớp | Tệp |
|---|---|
| data | `thu_rung.json` (loài, giờ, tầm, số con, cách bắt), `do_nghe.json` (món làm ở bàn), khối `san` trong `can_bang.json`; khóa `lam_do` của công trình, `mua` của tài nguyên, `suc_ganh` và `am` của công cụ, `thu` của bản đồ |
| core | `WildSystem` (thú, dấu chân, bẫy, ngắm), `CraftSystem`; `MoveInput` thêm đi khẽ; lệnh `Craft(id)`. Thú chỉ chạy khi người chơi ở trong vùng; dấu chân suy từ ngày nên không lưu |
| persistence | Bản lưu 19: số con mỗi loài, thú đang ra, bẫy, lần ngắm. Bản 18 nâng lên được |
| presentation | Vẽ thú, dấu chân, bẫy, vòng ngắm, tên bay, dấu trên đầu; bảng làm đồ; tiếng cung. Hình vẽ bằng mã |

### 5.8 Xong khi

- Kiểm thử: đi thường thì thú chạy, đi khẽ rồi đứng im đúng lúc thì tới gần được; bấm lúc vòng khít thì trúng, sớm hay muộn thì trượt; cây chắn thì không ngắm được; bẫy trên vệt chân bắt nhiều hơn đặt đại; bắt nhiều thì thưa, nghỉ thì về lại; bẫy không bao giờ mất; gùi ôm 20; áo da hết rét; đúng mùa mới có măng, nấm; bảo toàn hàng, tất định, lưu rồi nạp đúng cả khi đang giương cung; bản lưu 18 mở được.
- Máy đi săn biết chờ thì bắn trúng phần lớn, máy đi thẳng tới thì gần như không được con nào.
- Mở game thật: làm bẫy, đặt bẫy, sáng gỡ, làm cung, rình và bắn một con gà rừng.

**Chưa làm ở bước này `[đề xuất]`:** mật ong và đuốc, hàng xóm đi săn cùng, phơi thịt, hươu và lợn rừng (rừng già, bước 7).

## 6. Bước 5: Làng tự sống

Bước này trả lời: **có thấy làng vẫn sống khi mình không làm gì không**. Mọi con số là `[tạm]`, lời thoại, tên chuyện và danh sách nghề là `[đề xuất]`. Bản lưu 19 mở được.

Ba luật chung:

1. Dân làm nghề của mình, làm cho nhau trước, có người chơi hay không cũng vậy.
2. Dân không làm hộ phần của người chơi: công trình mới, vùng mới, cấp làng vẫn phải có người chơi.
3. Thứ gì dân làm ra cũng thấy được trên bản đồ: có người đi, có chỗ đứng, có giỏ hàng. Không mở bảng số để biết.

### 6.1 Ba hộ ở ngoài đầm

- Từ ngày đầu đã có bốn hộ: bà Tơ trong làng; ông Chài, cô Nếp với cu Tí, chị Sen với thầy Khuê ở ba túp lều quanh đầm lớn.
- Họ chưa phải người trong làng. Muốn họ dọn vào thì vẫn cần đúng công trình và một căn nhà trống như bảng ở `GDD.md` mục 9, và chính họ nói ra điều đó khi trò chuyện. Vì vậy cấp làng, thứ tự người về, nhịp chơi đều giữ nguyên.
- Dọn vào làng thì túp lều được dỡ đi, độ thân với người chơi giữ nguyên.
- Khi còn ở lều: làm nghề ở gần lều, tối vào gốc đa ngồi với cả làng, khuya về lều. Chưa gánh hàng cho làng, chưa đỡ việc, chưa dán lời nhờ, chưa kể chuyện nối kỳ. Có bộ lời thoại riêng.

### 6.2 Giỏ hàng trước cửa

- Mỗi người có nghề có một giỏ hàng cạnh cửa. Mỗi sáng giỏ thêm một ít hàng thật, đầy thì thôi.
- Mỗi người cần một món của người khác. Mỗi người có giờ đi lấy riêng, rải từ 8 giờ sáng tới 5 giờ chiều, để buổi nào cũng thấy có người sang nhà nhau (đổi 30/12/2026, trước đó dồn hết vào giờ nghỉ trưa). Tới nơi thì nói một câu xin, chủ giỏ ở gần thì đáp một câu. Hôm nào có món mình cần thì sáng sau làm được nhiều hơn.

| Người | Mỗi sáng | Cần | Có thì thêm |
|---|---|---|---|
| Bà Tơ | 4 nước chè | 1 cá rô | 2 nước chè |
| Ông Chài | 4 cá rô | 1 cơm trắng | 2 cá rô |
| Cô Nếp | 4 cơm trắng | 1 cá rô | 2 cơm trắng |
| Chị Sen | 3 gạch | 1 nước chè | 3 gạch |
| Chú Kha | 3 tre | 1 cơm trắng | 3 tre |
| Cô Mây | 1 trứng | 1 gạo | 2 trứng |
| Bác Điền | 2 gạo | 1 nước chè | 1 gạo |
| Anh Đoàn | 4 gỗ | 1 cơm trắng | 4 gỗ |
| Ông Gốm | 3 gạch | 1 nước chè | 2 ngói |

- Giỏ đầy nhất bằng đúng một ngày làm, nên mua không thay được việc tự làm.
- Người chơi bấm E ở giỏ thì mua được, trả xu vào ống tre, chủ đi vắng cũng mua được. Giá cao hơn giá thuyền trả, nên không mua đi bán lại kiếm lời được.
- Món họ đang cần thì bán lại cho họ ngay ở giỏ, giá hơn thuyền. Bán đủ thì coi như họ đã có món đó cho sáng mai.
- Vậy thứ gì cũng có hai cách: tự làm, hoặc mua, đổi với người làm nghề đó.
- Giỏ chỉ lấy từ công của chủ nó, không đụng kho làng.

### 6.3 Buổi giúp và thẻ công

- Trò chuyện với người có nghề thì có thêm mục "Giúp một buổi", ghi rõ việc gì, mấy lần, ví dụ "Câu hộ hai con cá". Nhận hay không tùy, không hạn chót, bỏ giữa chừng không sao. Mỗi lúc một buổi, mỗi người mỗi ngày một buổi.
- Hàng làm ra trong buổi vẫn là của người chơi. Xong buổi thì sáng sau giỏ của người ấy được phần thêm, và mình có một **thẻ công** của họ: thẻ tre ghi tên, treo ở hiên nhà mình.
- Đưa thẻ lại thì họ giúp mình một buổi:

| Ai | Trả thẻ thì |
|---|---|
| Chú Kha, ông Gốm, anh Đoàn | Đêm nay mọi công trình và gian nhà đang dựng cao thêm một đêm |
| Bác Điền, cô Mây | Sáng mai cả ruộng được tưới sẵn |
| Ông Chài, cô Nếp, chị Sen, bà Tơ | Sáng mai gánh tới kho một gánh hàng của nghề mình |

- Hàng xóm người chơi máy đã có nợ công từ bước 2, luật giữ nguyên: đáp lời xin của họ thì được một công, nhờ họ thì mất một công. Công còn dư hiện chung thành thẻ treo ở hiên.
- Không đếm nợ của người chơi với dân làng: chưa có thẻ thì chưa nhờ được, không ai đòi.

### 6.4 Tay nghề

- Không có màn chọn nghề. Làm việc nào nhiều thì tay nghề ấy lên, không bao giờ tụt.

| Nghề | Tính khi |
|---|---|
| Ruộng | Gieo, tưới, gặt |
| Chài | Câu được cá, bắt cua ốc |
| Rừng | Hái, đào măng, gỡ bẫy có thú, bắn trúng |
| Mộc | Chặt cây, chặt tre, làm đồ ở bàn |
| Đất | Đập đá, đào đất sét, dọn nền hoang |
| Bếp | Nấu ăn |

- Ba bậc: mới làm, quen tay, thạo. Lên một bậc thì việc của nghề đó tốn ít sức hơn và nhanh hơn một phần sáu.
- Số lần để lên bậc `[tạm]`: ruộng 40 và 140, chài 15 và 50, rừng 20 và 70, mộc 30 và 100, đất 20 và 70, bếp 10 và 35.
- Làm đúng nghề trong buổi giúp người có nghề ấy thì tính gấp đôi, vì vừa làm vừa học.
- Sổ việc có một dải sáu nghề: tên, bậc, một vạch đầy dần, và câu nói rõ làm gì thì lên. Không hiện số.

### 6.5 Chuyện trong ngày

- Từ ngày 2, mỗi ngày có tối đa một chuyện nhỏ, ở một chỗ, trong khoảng hai giờ. Người trong chuyện tới đó đứng, nói với nhau. Ví dụ: ông Chài kéo được mẻ cá lớn, cu Tí làm đứt dây diều, chú Kha đóng xong cái bàn cho thầy Khuê.
- Người chơi ở gần đó lúc ấy thì coi như có mặt: được thân thêm một chút với những người đó.
- Vắng mặt thì tối ngồi gốc đa có người kể lại. Có mặt thì lời kể có nhắc mình. Không ra gốc đa cũng không mất gì.
- Chuyện nào cần người nào, công trình nào thì ghi trong dữ liệu; chưa đủ thì chưa tới lượt. Kể lại một vòng sau khi hết chuyện mới.
- Không báo trước trên màn hình. Chỉ thấy người tụ lại ở đằng xa, theo luật khoảng trống thông tin.

### 6.6 Mã và dữ liệu

| Lớp | Tệp |
|---|---|
| data | Khóa mới của dân làng: `gio_hang`, `buoi`, `tra_the`, `loi_leu`; lều khai ở `leu` của bản đồ; `lang_song` trong `can_bang.json`; `tay_nghe.json`; `chuyen_ngay.json` |
| core | `LivingVillageSystem` (lều, giỏ hàng, sang nhà nhau, buổi giúp, thẻ, chuyện trong ngày), `Skills`; mua bán ở giỏ dùng lại `TradeSystem`; lệnh `AcceptShift`, `DropShift`, `SpendTag` |
| persistence | Bản lưu 20: giỏ, thẻ, buổi đang giúp, tay nghề, chuyện hôm nay. Bản 19 nâng lên được, lều tự dựng nếu chỗ còn trống |
| presentation | Lều, giỏ hàng cạnh cửa, thẻ ở hiên, hai mục mới trong bảng trò chuyện, dải tay nghề trong sổ |

### 6.7 Xong khi

- Kiểm thử: người chơi đứng yên mười ngày thì giỏ vẫn đầy vơi, người vẫn sang nhà nhau, ngày nào cũng có việc xảy ra; người ở lều không tính vào hộ mới và dọn vào làng đúng lúc như trước; mua, bán ở giỏ đúng tiền đúng hàng và không có vòng mua đi bán lại sinh lời; buổi giúp đếm đúng việc, thẻ chỉ dùng một lần; tay nghề không tụt và đúng mức bớt sức; có mặt với vắng mặt cho hai lời kể khác nhau; bảo toàn hàng, tất định, lưu rồi nạp; bản lưu 19 mở được.
- Máy chơi mười bốn ngày và một năm không lệch nhịp quá một phần mười so với bước 4.
- Mở game thật: đứng yên một ngày trong game và ghi lại những gì thấy được.

**Chưa làm ở bước này `[đề xuất]`:** hình riêng cho từng nghề trong sổ, tiếng riêng, tay nghề mở món khó hơn, hàng xóm người chơi máy mua bán ở giỏ, vườn riêng của từng hộ.

## 7. Bước 6: Phố chợ

Bước này trả lời: **có tự đi ra chợ khi không ai bảo không**. Vì vậy sổ việc không có việc nào bảo ra chợ; mọi lời gọi đều nằm trong thế giới. Mọi con số là `[tạm]`, tên người, lời thoại, danh sách hàng là `[đề xuất]`.

Luật cho vùng mới, theo bản thiết kế: có người để gặp, có một việc chỉ ở đó mới làm được, có một điều lạ chưa ai giải thích.

### 7.1 Học của ai

| Game | Cách của họ | Về Làng áp dụng |
|---|---|---|
| Stardew Valley, xe hàng rong [1] | Hai ngày mỗi tuần, mỗi lần mười món khác nhau, mỗi món một hoặc năm cái | Ba ngày một phiên, mỗi phiên ba món lạ, mỗi món một cái |
| Kingdom Come: Deliverance 2 [2] | Hai bên đưa giá qua lại; ép quá thì người bán hết kiên nhẫn, bỏ mua bán và mất tiếng | Mặc cả bằng lời; ép quá thì hôm ấy giữ giá cũ, không mất tiếng, không bị ghét |
| Potionomics [3] | Mỗi khách một mức kiên nhẫn, nhìn dấu hiệu của khách mà chọn | Năm người năm tính; đọc nét mặt và câu nói, không có thanh số |
| Chợ quê Bắc Bộ [4] | Họp theo ngày trong tháng, có hàng quà, là chỗ gặp nhau chuyện trò | Ngày phiên cố định, có hàng quà, gặp cả hàng xóm ngoài chợ |

Nguồn: [1] [Stardew Valley Wiki](https://stardewvalleywiki.com/Traveling_Cart); [2] [VideoGamer](https://www.videogamer.com/guides/kingdom-come-deliverance-2-haggle-how-to); [3] [Gamepur](https://www.gamepur.com/guides/how-haggling-works-in-potionomics); [4] [Nhân Dân, "Chợ quê"](https://nhandan.vn/cho-que-post170805.html).

### 7.2 Đường ra phố

- Vùng `pho_cho`, 56 × 34 ô, mở từ ngày đầu. Đi theo đường cái về phía tây, ra khỏi mép bản đồ làng cũ. Từ giữa làng ra tới chợ mất khoảng một phút thật.
- Trong phố: một con phố nhà ngói thấp, cổng chợ, hai dãy lều quán mái tranh, cây gạo cuối chợ. Không dựng nhà ở đây.
- Phiên chợ họp ngày 3, 6, 9, 12 mỗi mùa, từ 06:00 tới 17:00. Ngày thường phố vẫn mở, chỉ có năm người ở phố.
- **Lời gọi:** sáng ngày phiên, vài người hàng xóm quẩy gánh đi về phía tây, trưa mới về. Tối hôm trước, ở gốc đa có người nói ngoài phố đang hiếm món gì.

### 7.3 Năm người ở phố

| Người | Nghề | Ở đó mới có | Tính khi mặc cả |
|---|---|---|---|
| Bà Xuyến | Hàng xén | Hạt giống mùa này, ngày nào cũng bán, đắt gấp đôi thuyền; ngày phiên có thêm ba món lạ | Bớt được nhiều, chịu nghe lâu |
| Ông Bễ | Thợ rèn | Rèn lại rìu, cuốc | Bớt được ít, nóng tính |
| Cô Thoa | Thợ may | Nhuộm áo, may áo bông | Thích được hỏi thăm: thân thì bớt nhiều |
| Bà Riêu | Hàng quà | Bún riêu, bánh đúc ăn tại chỗ | Không mặc cả, bát nào cũng một giá |
| Ông Nhị | Hát xẩm | Bỏ một xu thì nghe một câu hát và một tin | Không bán gì |

- Họ ở phố mãi, không dọn về làng, không tính vào hộ mới, không đỡ việc trong làng.
- Trò chuyện, tặng quà, thân thiết dùng lại luật đang có.
- **Rèn lại:** rìu 120 xu, cuốc 120 xu; lần hai 260 xu. Mỗi lần thì việc của món đó nhanh hơn và đỡ sức một phần năm. Công cụ vẫn là của mình, không phải gửi lại.
- **Nhuộm áo** 25 xu, có thêm ba màu ngoài năm màu lúc đầu. **Áo bông** 150 xu, ấm như áo da, cho người không đi săn.
- **Bún riêu** 6 xu, no 900 phút, thêm sức. Ăn ba lần thì bà Riêu dạy nấu, từ đó tự nấu được ở bếp nhà.
- **Tin của ông Nhị:** phiên tới phố hiếm món gì, hoặc một câu úp mở về điều lạ. Mỗi ngày một tin.

### 7.4 Mặc cả

Việc chỉ ở phố mới có. Áp dụng cho hàng lạ, rèn, may; không áp dụng cho hạt giống và hàng quà.

1. Mỗi món có giá niêm yết, là giá phải chăng: mua luôn không thiệt, mặc cả là tùy ý. Giá sàn thấp hơn niêm yết từ một nửa tới đủ mức bớt của người bán (12 tới 30 %), người chơi không thấy.
2. Có ba câu để chọn:

| Câu | Chuyện xảy ra |
|---|---|
| "Mua luôn" | Trả đúng giá đang nói |
| "Bớt chút đi" | Giá xuống một phần ba quãng còn lại tới sàn, người bán bớt kiên nhẫn |
| "Thôi, tôi đi đây" | Một lần mỗi món. Người bán còn muốn bán thì gọi giật lại với giá gần sàn, không thì để đi thật |

3. Câu đáp và nét mặt cho biết còn bớt được không. Có ba loại: còn dư, gần sát, hết cỡ. Mỗi người có cách nói riêng, nghe quen thì đoán đúng. Không hiện phần trăm, không hiện kiên nhẫn.
4. Ép quá thì người bán dỗi: hôm ấy món đó về lại giá niêm yết, không bớt nữa. Mai lại như thường, không giảm thân.
5. Thân từ mức 2 thì họ nghe thêm được một lần. Riêng cô Thoa còn rẻ đi theo mức thân, tới hai mức.
6. Kết quả suy từ ngày, người, món qua `Dice`, nên mở lại bản lưu cũng ra như cũ.

### 7.5 Hàng lạ và hàng đang hiếm

- **Hàng lạ:** mười hai món đồ bày trong nhà, làm kiểu đồ thủ công miền Bắc, ví dụ con rối nước, tranh in ván gỗ, đèn cá chép giấy, lồng chim tre. Giá thật 40 tới 160 xu. Mỗi phiên ba món, mỗi món một cái, không lặp lại món phiên trước. Mua về thì sáng hôm sau nằm ở nhà mình, dời được. Đủ mười hai món thì quay vòng.
- **Hàng đang hiếm:** mỗi phiên phố cần hai món, trả gấp rưỡi thuyền, mỗi món tới 12 đơn vị, lấy từ kho làng như khi bán cho thuyền. Chỉ chọn trong những món làng đang làm ra được ở mùa ấy.
- Ngoài hai thứ đó, ngày thường mỗi người ở phố cần một món như giỏ hàng ở mục 6.2. Vì vậy thuyền buôn vẫn là chỗ bán chính.

### 7.6 Điều lạ: cái sạp không người bán

- Dưới cây gạo cuối chợ, phiên nào cũng có một cái mẹt lá với hàng của rừng: mật ong, nấm, lá thuốc, và một ống tre để bỏ tiền. Không ai biết của ai.
- Mua được như giỏ hàng. Mật ong là món mới, ăn thì ấm người khi mưa rét, chỉ ở đây có.
- Có một mạch chuyện bốn kỳ kể ở gốc đa (bà Tơ, chú Kha; từ ngày 3, khi chú Kha đã về). Dấu ở phố hiện trước lời kể: lá gói lạ từ đầu, rồi sau mỗi kỳ thêm vết chân ướt, con thú đẽo bằng gỗ, vết chân về phía rừng. Chưa có việc chung đi kèm.
- Hết bốn kỳ vẫn chưa nói đó là ai. Vết chân đi về phía Rừng già, là vùng của bước 7.

### 7.7 Bản đồ giấy

- Phím N, có từ ngày đầu, do thầy Khuê vẽ. Mở thì giờ dừng.
- Ghi tên và địa hình mọi vùng đang có, lối nối giữa chúng, cách mở lối còn khóa, và ngày chợ họp. Vùng chưa tới thì nét mực nhạt. Vùng đã tới thì tô màu, thêm tên người đã gặp ở đó.
- Rừng già hiện là một mảng mực mờ, ghi "Lối vào chưa dọn". Các vùng xa hơn chưa vẽ, vì chưa làm.
- Không đánh dấu hỏi, không ghi có gì chưa thấy.

### 7.8 Mã và dữ liệu

| Lớp | Tệp |
|---|---|
| data | Bản đồ `ban_do/pho_cho.json`; `pho_cho.json` (ngày phiên, năm người và tính mặc cả, hàng lạ, hàng hiếm, giá rèn, giá may, quán bún, sạp không người); mười hai món trong nhà ở `cong_trinh`; món `mat_ong`, món ăn `bun_rieu`, `ao_bong` trong `cong_cu.json` |
| core | `TownSystem` (ngày phiên, hàng lạ, hàng hiếm, mặc cả, rèn, may, hàng quà, tin); lệnh `BuyWare`, `Haggle`, `WalkAway`, `SellWare`, `GiftStall` |
| persistence | Bản lưu 22: vùng mới, món đang mặc cả hôm nay, hàng lạ đã mua, công cụ đã rèn, vùng đã tới. Bản 21 nâng lên được |
| presentation | Bảng mặc cả, bản đồ giấy, cảnh phố, người đi chợ, bong bóng lời |

### 7.9 Xong khi

- Kiểm thử: chợ họp đúng ngày; mặc cả không bao giờ xuống dưới sàn, không lên quá giá nói thách, cùng ngày cùng món ra cùng kết quả; dỗi thì hôm sau hết; hàng lạ không lặp hai phiên liền; hàng hiếm bán đúng tiền và đúng hạn mức; không có vòng mua đi bán lại sinh lời; rèn, may, học nấu còn nguyên sau khi lưu; bảo toàn hàng; bản lưu 21 mở được.
- Máy chơi mười bốn ngày và một năm không lệch nhịp quá một phần mười so với bước 5.
- Mở game thật: đi từ làng ra chợ ngày phiên và ngày thường, đo thời gian đi, mặc cả đủ ba kết cục.

**Chưa làm ở bước này `[đề xuất]`:** mở sạp của chính mình, xe trâu chở ra chợ, trò chơi ngày phiên, chợ đêm.

## 8. Đầu việc

- [x] **M6-T1.** Bụng, sức, bữa ăn trong lõi, bản lưu 16, kiểm thử.
- [x] **M6-T2.** Bếp lửa, sáu món, bà Tơ mời, rau dại ở Bãi sông, việc đầu tiên "nấu một bữa".
- [x] **M6-T3.** Màn hình, hình, tiếng, chữ.
- [x] **M6-T4.** Đo lại nhịp, đóng bản chơi bước 1.
- [x] **M6-T5a.** Gộp hai bản: bản đồ, dữ liệu, ô lưu, khuôn xuất bản, sang thăm.
- [x] **M6-T5b.** Lõi: tám người có đất, độ quen, trí nhớ, nhờ và từ chối, xin; bản lưu 17; kiểm thử.
- [x] **M6-T5c.** Màn hình: phím T, lời thoại riêng, bảng cả xóm, tên ẩn khi chưa quen.
- [x] **M6-T5d.** Đo nhịp, đóng bản chơi bước 2.
- [x] **M6-T6a.** Lõi: ngủ nhờ, ba bậc nhà, thêm gian, phần sức khi ngủ, bản lưu 18, kiểm thử.
- [x] **M6-T6b.** Trong nhà: vùng riêng, ra vào, đồ đạc và việc của từng món, hàng xóm qua hiên.
- [x] **M6-T6c.** Màn hình: bảng Nhà mình, cảnh trong nhà, hình ghép theo gian, việc đầu tiên trong sổ.
- [x] **M6-T6d.** Đo nhịp, đóng bản chơi bước 3.
- [x] **M6-T7.** Bước 4: săn và hái ở Đồi tre. T7a: luật trong lõi. T7b: màn hình, hình thú và bẫy, việc trong sổ. T7c: đo nhịp, mở game, gửi bản chơi.
- [x] **M6-T8a.** Lõi: lều ngoài đầm, giỏ hàng, sang nhà nhau, mua bán ở giỏ, bản lưu 20, kiểm thử.
- [x] **M6-T8b.** Lõi: buổi giúp, thẻ công, tay nghề, chuyện trong ngày, kiểm thử.
- [x] **M6-T8c.** Màn hình, hình, tiếng, chữ, lời thoại.
- [x] **M6-T8d.** Đo nhịp, mở game, gửi bản chơi bước 5.
- [ ] **M6-T9a.** Chỉnh bước 5: giờ sang lấy hàng rải cả ngày, câu nói khi lấy.
- [ ] **M6-T9b.** Lõi: vùng `pho_cho`, năm người, phiên chợ, mặc cả, hàng lạ, hàng hiếm, rèn, may, bản lưu 22, kiểm thử.
- [ ] **M6-T9c.** Màn hình: bảng mặc cả, bản đồ giấy, người đi chợ, cảnh phố, chữ, tiếng.
- [ ] **M6-T9d.** Hình của phố do Antigravity vẽ.
- [ ] **M6-T9e.** Đo nhịp, mở game, gửi bản chơi bước 6.
