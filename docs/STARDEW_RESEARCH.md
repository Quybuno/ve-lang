# Về Làng: STARDEW_RESEARCH

Bản 26/12/2026. Nghiên cứu Stardew Valley để làm nền cho Về Làng, và định hướng rút ra từ đó. Đây là tài liệu tham khảo, không phải luật chơi: điều gì muốn thành luật thì phải ghi vào `GDD.md`. Nhãn `[đề xuất]`, `[mở]`: xem đầu `GDD.md`.

**Độ tin cậy.** Wiki chính thức, Nexus Mods và StrategyWiki chặn truy cập tự động, nên số liệu lấy qua trích đoạn của công cụ tìm kiếm, chưa mở được trang gốc để đọc trọn. Trước khi dùng số nào để cân bằng game thì mở trang nguồn xem lại. Chỗ là suy luận của người viết thì ghi rõ "suy luận".

## 1. Định hướng

Chủ dự án duyệt ngày 26/12/2026: câu định hướng ngay dưới đây, ba điều phát triển thêm, lộ trình bốn mốc, và cách cùng chơi (mỗi người một làng, sang thăm nhau). Bốn điều này đã thành luật trong `GDD.md`. Chi tiết còn lại của mục 1 vẫn là `[đề xuất]`.

**Về Làng giữ nhịp chơi của Stardew Valley, nhưng thứ lớn lên là cả ngôi làng, và việc nhẹ đi nhờ người dọn về chứ không nhờ máy.**

Nền lấy từ Stardew là nhịp chơi, không phải danh sách tính năng: tối nào cũng có thứ đáng chờ sáng mai, và vài ngày lại mở ra một điều mới.

### 1.1 Ba điều phát triển thêm

| Stardew Valley | Về Làng | Vì sao |
|---|---|---|
| Vòi tưới, máy móc làm thay người chơi | Người dọn về làm thay, mỗi hộ nhận một việc | Mod tự động hóa được tải hàng triệu lượt (mục 4), nên nhu cầu bớt việc là thật. Mình đáp bằng một người hàng xóm có tên, có nhà |
| Trung tâm cộng đồng: một tòa nhà, phục hồi bằng gói quà | Cả ngôi làng, phục hồi bằng từng căn nhà | Mỗi bước tiến đều thấy được trên bản đồ |
| Hầm mỏ: chỗ để khám phá sau khi tưới xong | Nền nhà hoang: dọn từng lớp, tìm lại đồ cũ và chuyện của người từng ở | Bỏ hầm mỏ mà không thay bằng gì thì ngày bị trống (mục 1.5) |

**Nền nhà hoang** chạy thế này. Mỗi nền có vài lớp: cỏ dại, đá vụn, gạch vỡ. Dọn lớp nào được vật liệu lớp đó, làm dở thì mai làm tiếp. Lớp cuối có một món đồ cũ như viên gạch hoa, cái chum, nồi đồng. Mang cho bà Tơ thì được nghe chuyện nhà ấy và biết con cháu họ đang ở đâu; hộ dọn về sau này có thể chính là họ. Không quái, không câu đố, không mất gì. GDD đã có sẵn nền nhà hoang (mục 4.2) và đá lấy từ nền nhà cũ (mục 8), nên chỉ thêm các lớp và chuyện kể.

### 1.2 Mỗi người về thì bớt một việc, thêm một thứ

| Người về | Việc nhẹ đi | Thứ mới |
|---|---|---|
| Chú Kha | Dựng nhà cùng người chơi; riêng Mốc 1 thì gánh hàng | Bản vẽ, quang gánh, gàu đôi |
| Cô Mây | Cho gà ăn, nhặt trứng | Nuôi vịt |
| Anh Đoàn | Gánh hàng về kho | Xe trâu |
| Ông Gốm | Đào đất, nung gạch | Gạch, ngói, hoa văn |
| Chị Sen | Đem hàng đi bán | Hạt giống lạ, tin làng khác |
| Một hộ làm ruộng, chưa có trong GDD | Tưới, gặt | Ruộng lúa lớn |

Tưới là việc lặp lại mỗi ngày, vậy mà sáu người đã có hồ sơ không ai đỡ. Một trong sáu người còn lại nên là người làm ruộng.

### 1.3 Không phạt, nhưng vẫn phải chọn

Stardew có nhịp vì giờ ngắn và sức có hạn: không làm hết được nên phải chọn. Về Làng không phạt gì, nên muốn giữ nhịp thì việc đáng làm phải nhiều hơn giờ có. Đích nhắm: mỗi ngày có khoảng năm việc muốn làm và đủ giờ cho ba, bỏ lại việc nào cũng không mất gì.

Cách đo khi chơi thử: cuối mỗi ngày hỏi "còn việc gì định làm mà chưa làm?". Nhiều lần trả lời "không còn gì" nghĩa là ngày đang trống.

### 1.4 Ba chặng của một ván

| Chặng | Cấp làng | Người chơi là | Phải cảm thấy |
|---|---|---|---|
| Một mình | 1 | Người làm tất cả: tưới, chặt, gánh | Hơi vất vả, nên mừng khi có người về |
| Có người | 2, 3 | Người chọn dựng gì trước, tức là đón ai trước | Mỗi hộ về là một việc nhẹ hẳn |
| Cả làng | 4, 5 | Người lo việc làng: chợ phiên, lễ hội, đình | Nhìn lại thấy chính mình đã dựng nên chỗ này |

### 1.5 Hai rủi ro lớn nhất

1. **Ngày quá trống.** Đo từ `game/data` với người chơi hoàn hảo, luôn đi đường ngắn nhất, trong khi một ngày dài 15 phút. Số đo lấy trước khi đổi rơm và ngô ngày 26/12/2026; số mới không làm ngày đầy hơn, nên kết luận vẫn vậy:

   | Việc | Thời gian |
   |---|---|
   | Gom đủ gỗ và rơm cho một căn nhà, gieo và tưới hết 24 ô | 1,3 phút |
   | Dọn sạch cả bản đồ, gieo và tưới hết 24 ô | 2,0 phút |
   | Từ ngày 2: tưới hết 24 ô | 17 giây |

   Suy luận: người thật chậm hơn nhiều nhưng vẫn hết việc sớm, đi ngủ sớm và bỏ lỡ phần làng sống động, như cảnh chú Kha gánh hàng và nhà sáng đèn buổi tối.
2. **Bị coi là bản sao của Fields of Mistria.** Game này ra bản đầy đủ ngày 5/8/2026, cũng xây lại làng [24][31]. Bảng so sánh trong tài liệu ý tưởng chưa có nó. Ba chỗ khác của mình là người dọn về theo từng căn nhà, người làm việc thật với hàng hóa thấy bằng mắt, và bối cảnh Bắc Bộ. Cả ba phải thấy được trong mười phút đầu.

### 1.6 Lộ trình

Cổng qua mốc trong GDD giữ nguyên.

| Mốc | Câu hỏi phải trả lời | Thêm so với GDD |
|---|---|---|
| 1 | Dựng nhà rồi thấy người dọn về có vui không? | Ghi giờ đi ngủ, thử ngày ngắn hơn |
| 2 | Trong hai tuần đầu, sáng nào người chơi cũng muốn dậy xem không? | Nền nhà hoang, túi nhỏ, quang gánh, thuyền buôn |
| 3 | Bạn bè có muốn khoe làng cho nhau xem không? | Thăm làng bạn, hộ làm ruộng, tạo nhân vật |
| 4 | Chơi trọn một năm có đoạn nào cạn việc không? | Không thêm gì, chỉ làm đủ nội dung đã có trong GDD |

## 2. Đối chiếu số liệu

| Hệ thống | Stardew Valley | Về Làng hiện tại | Nhận xét |
|---|---|---|---|
| Một ngày | 6:00 tới 2:00, khoảng 14 phút; 10 phút trong game là 7 giây [1] | 6:00 tới 24:00, 15 phút; 10 phút trong game là 8,3 giây | Gần như nhau |
| Mùa, năm | 28 ngày, 4 mùa; một năm khoảng 26 giờ | 14 ngày, 4 mùa; một năm 14 giờ | Mùa ngắn bằng nửa, nên cây chỉ hợp từ 3 tới 8 đêm `[đề xuất]` |
| Thể lực | 270 lúc đầu, mỗi nhát 2, tức khoảng 135 nhát; hết sức thì không chạy được [2][3] | Mốc 1 không có; sau này mệt chỉ làm chậm | Cố ý khác |
| Thức khuya | 2:00 thì ngất; ngất ngoài nhà mất 10 % tiền, tối đa 1.000 [2] | Không phạt | Cố ý khác |
| Cây đầu tiên | Củ cải: 4 ngày, hạt 20, bán 35 [4] | Ngô trong Mốc 1: 2 đêm, ra 3 ngô và 2 rơm | Mốc 1 cố ý nhanh để buổi chơi thử 20 phút kịp thấy người dọn về; Mốc 2 nên về khoảng 4 đêm `[đề xuất]` |
| Quên tưới | Cây đứng yên, không chết [4] | Như vậy | Giống |
| Sang mùa mới | Cây trái mùa chết, kể cả cây đã chín [4] | Chưa nói | `[mở]`, xem mục 8 |
| Lúa | 8 ngày, còn 6 ngày nếu cách nước không quá 3 ô; cối xay trả gạo sáng hôm sau [5] | Cây chính; ruộng ngập; cho thóc và rơm | Với Stardew là cây phụ, với mình là linh hồn |
| Bớt việc tưới | Vòi tưới 4, 8, 24 ô [6] | Mương, trâu cày | Phần phát triển thêm; nên có cả người làm ruộng |
| Khám phá | Hầm mỏ 120 tầng, cứ 5 tầng có thang máy để hôm sau đi tiếp [20]; đồng, sắt, vàng nằm ở tầng sâu dần [34] | Tài liệu ý tưởng thay bằng khai thác gỗ, đá, đất sét | Thiếu chỗ để khám phá, xem mục 1.1 |
| Dụng cụ | Bốn bậc nâng cấp, 2.000 tới 25.000 và 5 thỏi kim loại, chờ 2 ngày [3] | Chưa có | Thiếu mục tiêu tầm trung |
| Mang đồ | Túi 12 ô, nâng lên 24 rồi 36 [7] | Tay ôm một món, 10 đơn vị | Khác biệt lớn nhất khi cầm chơi |
| Cất đồ | Rương 36 ô, đặt đâu cũng được [8] | Nhà kho có tầm phục vụ, có người chở | Phần phát triển thêm |
| Bán hàng | Bỏ vào thùng, ngủ dậy có tiền [9] | Chưa nói bán ở đâu trước khi có chợ ở cấp 4 | Thiếu |
| Dựng nhà | 2 tới 3 ngày; dời miễn phí và xong ngay [10][11] | 1 tới 6 đêm; dời miễn phí | Giống |
| Thân thiết | 250 điểm một tim; tặng 1 lần mỗi ngày, 2 lần mỗi tuần; món rất thích +80, thích +45, sinh nhật nhân 8; nói chuyện +20 [12] | 5 mức, chưa có điểm | Dùng làm số khởi điểm |
| Lịch dân làng | Đổi theo mùa, thời tiết, thứ trong tuần, độ thân [13] | Ba lịch: ngày thường, ngày mưa, ngày hội | Đủ cho 12 người |
| Mục tiêu dài | Trung tâm cộng đồng: 6 phòng, 30 gói quà [14] | 5 cấp làng, kết ở đình | Cả ngôi làng là "trung tâm cộng đồng" |
| Cỡ hình | Ô 16 × 16, người 16 × 32, chân dung 64 × 64 [15] | Ô 16 × 16, người trong khung 24 × 32 | Cùng cỡ ô |
| Phím | Chuột trái hoặc C dùng dụng cụ, chuột phải hoặc X hành động, E mở túi [16] | E làm mọi việc | Người quen Stardew sẽ bấm nhầm |

## 3. Vì sao người chơi muốn chơi thêm một ngày

1. **Nhiều hẹn giờ lệch nhau.** Củ cải 4 ngày, khoai tây 6 ngày, nâng dụng cụ 2 ngày, dựng chuồng 2 tới 3 ngày, tiền bán hàng tới sau một đêm. Tối nào cũng có ít nhất một thứ sắp xong. Game chỉ lưu khi ngủ, nên lúc dậy người chơi đã thấy ngay kết quả và việc mới [17].
2. **Mở dần.** Tháng đầu có nhịp đều:

   | Ngày xuân | Điều mới |
   |---|---|
   | 1 | 500 đồng, 15 hạt củ cải [18] |
   | 2 | Thư mời ra biển, được tặng cần câu [19] |
   | 5 | Hầm mỏ mở; từ hôm nay có thể vào trung tâm cộng đồng [20][21] |
   | 13 | Hội trứng |
   | 24 | Hội khiêu vũ hoa |

3. **Mục tiêu ba tầng.** Ngắn: luống cây. Vừa: túi to hơn, chuồng, dụng cụ. Dài: trung tâm cộng đồng. Một bài phân tích gọi đây là khám phá, mục tiêu gần, mục tiêu cuối, luân phiên trao nhau [22].
4. **Việc nhẹ dần.** Từ tưới từng ô tới vòi tưới 24 ô.
5. **Không có trạng thái thua**, nên người chơi dám thử [22].
6. **Dân làng có đời sống riêng.** Người chơi quen giờ giấc của từng người.

**Suy luận:** thứ lấp đầy một ngày của Stardew là hầm mỏ, câu cá và dân làng, không phải việc đồng áng. 135 nhát dụng cụ chỉ mất vài phút. Hầm mỏ còn nuôi mục tiêu tầm trung, vì kim loại để nâng dụng cụ lấy ở đó.

## 4. Điểm yếu và chỗ để phát triển thêm

| Người chơi nói | Bằng chứng | Về Làng đáp lại |
|---|---|---|
| Ngày ngắn, bị đồng hồ hối | Phàn nàn hay gặp trên diễn đàn Steam; có người bỏ game vì căng thẳng [23]. Fields of Mistria cũng bị Polygon chê ngày ngắn [24] | Không phạt, chỉnh được tốc độ thời gian |
| Dọn rương, tiếp liệu cho máy mãi cũng chán | Mod Automate khoảng 7,5 triệu lượt tải, Tractor Mod khoảng 7 triệu, Chests Anywhere khoảng 4,7 triệu [25] | Kho thật và người chở hàng |
| Lời thoại lặp lại | Diễn đàn Steam, phần lớn từ 2016 và 2017 [26] | Ít người, lời thoại đổi theo tình trạng của làng |
| Từ năm thứ hai, thứ ba thì hết việc hay | Cùng nguồn [26] | Làng lớn dần tới đình; vẫn cần nghĩ thêm cho sau đó `[mở]` |
| Muốn nhiều nội dung và nhân vật hơn | Mod Stardew Valley Expanded khoảng 22,7 triệu lượt tải [25] | Mỗi căn nhà xong là có người mới |
| Người chơi lập bảng tính để tối ưu | Tác giả nói việc này "not entirely in the spirit of the game" [27] | Trụ cột 4: nhìn sân kho là hiểu |

## 5. Bài học từ cách tác giả làm game

- **Một người, bốn năm rưỡi, khoảng 10 giờ mỗi ngày** [27][28]. Mình không làm đủ mọi thứ của Stardew rồi thêm dựng làng được. Phải chọn ít và làm kỹ.
- **"The game needs to be fun"** [28]. Cảm giác chơi đi trước nội dung và hình ảnh.
- **Sửa điều mình không thích ở game gốc.** Stardew ra đời vì tác giả muốn khắc phục các vấn đề của Harvest Moon và thêm mục đích cho chế đồ, nhiệm vụ [28]. Về Làng cũng nên đi từ điều mình thấy thiếu ở Stardew.
- **Không giết mổ, nấu ăn cố ý không sinh lời** [27]. Luật phục vụ cảm xúc, không phục vụ lợi nhuận.
- **Chơi mạng tới muộn.** Game ra 26/2/2016, chơi mạng trên PC ra 1/8/2018 sau vài lần lùi [27][29]. Muốn nhiều người vào chung một làng thì phải quyết từ sớm.
- **Tác giả tiếc vì không chuẩn bị nền tốt hơn cho các bản cập nhật** [30]. Giữ lõi tách khỏi hình và nội dung nằm trong JSON là đúng hướng.

## 6. Bài học từ các game đi sau

| Game | Kết quả | Bài học |
|---|---|---|
| Fields of Mistria | Metacritic khoảng 88, khen nhân vật và lời thoại [24][31] | Xây lại làng làm trục tiến triển là hướng đã được chứng minh. PC Gamer lại mong game thôi lấy yếu tố của Stardew và "doing its own thing" [24] |
| Roots of Pacha | Metacritic 82, khen "unique and refreshing" [32] | Giữ khung Stardew nhưng đổi hẳn bối cảnh thì vẫn thấy mới |

- **Bỏ đánh nhau thì được khen, thay bằng câu đố thì bị chê.** Roots of Pacha không có đánh nhau. Trang tổng hợp ý kiến người chơi ghi đây là điểm được thích, còn câu đố trong hang thì "generally disliked" [35]. Một bài đánh giá lại thấy câu đố vui, nhưng đi tới hang thì như việc vặt [36]. Vì vậy nền nhà hoang phải ngắn, ở gần, có bất ngờ, và không có câu đố.
- **Nhẹ nhàng quá cũng bị chê.** Một bài đánh giá Fields of Mistria nói người thích giới hạn có ý nghĩa sẽ thấy game quá hiền [31]. Về Làng cần có lựa chọn đáng cân nhắc, ví dụ đặt kho ở đâu, dựng gì trước.

## 7. Lấy gì, đổi gì, thêm gì, bỏ gì

| | Nội dung |
|---|---|
| **Lấy làm nền** | Nhịp ngày và lưu khi ngủ; trồng theo mùa; chăn nuôi; câu cá; quà tặng và lịch dân làng; lễ hội; nhiều hẹn giờ lệch nhau; mở dần; không có trạng thái thua |
| **Đổi** | Rương thành nhà kho; trung tâm cộng đồng thành cả ngôi làng; vòi tưới thành mương, trâu và người; hầm mỏ thành nền nhà hoang `[đề xuất]`; phạt mệt, phạt khuya thành chỉ chậm lại |
| **Thêm** | Dân dọn về theo từng căn nhà; người làm việc thật; hàng đi trên đường; lúa nước, trâu, đình, chợ Tết; thăm làng bạn `[đề xuất]` |
| **Bỏ** | Đánh quái, ngất, mất đồ |
| **Để sau bản đầu** | Kết hôn, nhiều người trong một làng cùng lúc |

## 8. Đề xuất đưa vào GDD `[đề xuất]`

Đã vào `GDD.md` ngày 26/12/2026: số 3, 6, 10, 11. Số 4 và 9 nằm ở câu hỏi mở của `GDD.md`, số 1 nằm ở T10 của `MILESTONE_1_PLAN.md`. Các số còn lại chờ chốt trước mốc của chúng.

| # | Đề xuất | Học từ | Mốc | Cái giá |
|---|---|---|---|---|
| 1 | Ghi lại giờ đi ngủ từng ngày và lý do dừng chơi; thử ngày 15 phút và ngày 6 phút | Ngày đầy việc | 1, ở T10 | Vài dòng mã; đổi `buoc_moi_phut_game` từ 50 xuống 20 lúc chơi thử. Giữ hẳn ngày 6 phút thì phải sửa `TimeTests` và `MILESTONE_1_PLAN.md`, vì cả hai ghi đúng 54000 bước |
| 2 | Trong 14 ngày đầu, sáng nào cũng có ít nhất một điều mới | Mở dần | 2 | Phải viết kịch bản trước |
| 3 | Nền nhà hoang nhiều lớp, có đồ cũ và chuyện kể (mục 1.1) | Hầm mỏ | 2 | Tài nguyên dọn nhiều lần; 2 tới 3 mẩu chuyện cho Mốc 2, khoảng 8 cho bản đầu |
| 4 | Túi nhỏ cho đồ nhẹ (hạt giống, quà, cần câu); gỗ, rơm, thóc, gạch vẫn phải gánh | Túi đồ | 2 | Thêm một màn túi đồ |
| 5 | Dụng cụ do dân làng làm: chú Kha đóng quang gánh (gánh 10 lên 20), gàu đôi | Nâng dụng cụ | 2 | Hai món đồ |
| 6 | Thuyền buôn ghé bến: mua hàng dư, bán hạt giống | Thùng giao hàng | 2 | Một màn mua bán |
| 7 | Lời thoại đổi theo công trình và người mới về | Chỗ yếu của Stardew | 2 trở đi | Nhiều công viết, nên làm kỹ từng người |
| 8 | Chuột phải và X cũng làm việc như E | Phím quen tay | 2 | Rất nhỏ |
| 9 | Sang mùa không mất cây: cây chín chờ gặt, cây non trả lại hạt | Trụ cột 2 | 3 | Nhỏ |
| 10 | Một hộ làm ruộng nhận tưới và gặt (mục 1.2) | Vòi tưới | 3 | Một hồ sơ nhân vật; dân làng phải biết làm việc trên ruộng |
| 11 | Thăm làng bạn: mỗi người một làng, qua bến đò sang xem và để lại quà | Chơi mạng | 3 | Gửi và đọc bản lưu của nhau; chưa chơi chung một làng cùng lúc |

Để có chỗ cho các mục trên: dời màn Tạo nhân vật sang Mốc 3, hoãn bản tiếng Anh và trang Steam.

**Nhịp mẫu cho mùa đầu của Mốc 2,** khớp số đêm và điều kiện hiện có trong GDD:

| Ngày | Điều mới |
|---|---|
| 1 | Bà Tơ đón, cho hạt ngô; gom gỗ và rơm |
| 2 | Đặt móng nhà tranh đầu tiên |
| 3 | Ra bãi sông, học câu cá |
| 4 | Nhà xong, chú Kha về; muộn nhất khoảng 45 phút chơi |
| 5 | Gặt vụ ngô đầu, thuyền buôn ghé lần đầu |
| 6 | Dựng chuồng gà và nhà tranh thứ hai |
| 7 | Chuồng gà xong, đón gà |
| 8 | Nhà thứ hai xong, cô Mây về |
| 9 | Dựng kho thóc |
| 10 | Dọn xong một nền nhà hoang, nghe chuyện nhà ấy |
| 11 | Kho thóc xong, làng lên cấp 2. Đây là điểm kết của Mốc 2; đồi tre thuộc Mốc 3 |

Ba ngày cuối mùa chưa có gì mới `[mở]`.

## 9. Ranh giới bản quyền

- Cách chơi không được bảo hộ; hình và chữ thì có, theo Cục Bản quyền Mỹ [33]. Học luật chơi được, không lấy hình, nhạc, lời thoại, nhân vật, bản đồ, tên gọi.
- Không đưa ảnh chụp hay hình của Stardew Valley vào PixelLab, SpriteAI làm mẫu, và không ghi tên game đó trong câu lệnh vẽ `[đề xuất]`.
- Không dịch ngược mã của Stardew Valley để chép.

## 10. Nguồn

Đọc hoặc trích ngày 26/12/2026.

1. https://stardewvalleywiki.com/Day_Cycle
2. https://stardewvalleywiki.com/Energy
3. https://stardewvalleywiki.com/Tools
4. https://stardewvalleywiki.com/Crops
5. https://stardewvalleywiki.com/Rice_Shoot và https://stardewvalleywiki.com/Mill
6. https://stardewvalleywiki.com/Sprinkler
7. https://stardewvalleywiki.com/Inventory
8. https://www.gameskinny.com/tips/how-to-make-a-big-chest-in-stardew-valley-1-6/
9. https://stardewvalleywiki.com/Shipping_Bin
10. https://stardewvalleywiki.com/Carpenter%27s_Shop
11. https://dotesports.com/general/news/how-to-move-buildings-in-stardew-valley
12. https://stardewvalleywiki.com/Friendship và https://stardewvalleywiki.com/Gifts
13. https://www.bisecthosting.com/blog/stardew-valley-spring-schedule-npc-guide-marriage-candidates-locations-time
14. https://stardewvalleywiki.com/Bundles
15. https://stardewvalleywiki.com/Modding:Maps và https://forums.stardewvalley.net/threads/sprite-size-first-time-modding-sv.7128/latest
16. https://stardewvalleywiki.com/Controls
17. https://deeprootdepths.substack.com/p/examining-the-design-principles-of (bài ý kiến)
18. https://www.stardewvalleywiki.com/Getting_Started
19. https://stardewvalleywiki.com/Bamboo_Pole
20. https://stardewvalleywiki.com/The_Mines
21. https://www.bisecthosting.com/blog/stardew-valley-community-center-guide-bundles-unlock
22. https://kinglink-reviews.com/2020/02/23/how-stardew-valley-work-the-three-main-phases-of-farm-simulators/ (bài ý kiến)
23. https://steamcommunity.com/app/413150/discussions/0/2264689848039857057/ và các chủ đề tương tự
24. https://en.wikipedia.org/wiki/Fields_of_Mistria
25. https://www.nexusmods.com/games/stardewvalley/mods?sort=downloads&timeRange=allTime (số gần đúng, lấy từ nhiều thời điểm)
26. https://steamcommunity.com/app/413150/discussions/0/3075370188230115338/ và các chủ đề tương tự
27. https://en.wikipedia.org/wiki/Stardew_Valley và https://en.wikipedia.org/wiki/Eric_Barone
28. https://gamedeveloper.com/business/the-4-years-of-self-imposed-crunch-that-went-into-i-stardew-valley-i-
29. https://gematsu.com/2018/07/stardew-valley-pc-multiplayer-update-launches-august-1
30. https://www.gamesradar.com/games/simulation/stardew-valley-creator-wishes-hed-known-how-popular-it-would-be-so-he-could-have-made-my-life-easier-for-making-all-these-updates/
31. https://finalboss.io/fields-of-mistria-review-1-0-makes-its-village-the-real-progression-system và các bài đánh giá bản 1.0 khác
32. https://en.wikipedia.org/wiki/Roots_of_Pacha
33. https://www.copyright.gov/register/tx-games.html
34. https://www.thegamer.com/stardew-valley-mining-guide/ và https://stardewvalleywiki.com/Mining
35. https://vaporlens.app/app/1245560/roots_of_pacha.md (trang tổng hợp ý kiến, không ghi cách làm và số bài đánh giá)
36. https://gamegrin.com/reviews/roots-of-pacha-review
