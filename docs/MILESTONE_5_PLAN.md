# Về Làng: MILESTONE_5_PLAN

Bản 29/12/2026. Mốc 5 trả lời một câu hỏi: **làng có hồn chưa, hay mới chỉ có nhà**. Nhãn trạng thái: xem đầu `GDD.md`. Mọi con số trong file này là `[tạm]`, nằm trong JSON.

Chủ dự án giao Claude chọn phương án ngày 28/12/2026, sau khi đọc thiết kế rút từ sáu game (Littlewood, Sakuna, Fields of Mistria, Roots of Pacha, The Sims, A Space for the Unbound). Chỉ lấy cách nghĩ, không lấy tên, hình, lời của game nào. Luật kiến trúc ở mục 2 của `MILESTONE_1_PLAN.md` giữ nguyên.

## 1. Đích

Nét riêng của Về Làng là **làm cùng nhau**: lúa chín thì cả làng đổi công ra gặt, gặt xong thì ngồi chung một mâm, ngồi chung thì kể chuyện. Ba việc nối thành một vòng, và cả ba chỉ có khi người chơi đã dựng nhà cho người ta về.

| Đợt | Làm | Trạng thái |
|---|---|---|
| Một | Chuyện nối kỳ, hình tâm trạng, việc mỗi người thích | Mã đã xong |
| Hai | Chăm lúa, đổi công gặt, bữa cơm mới | Mã đã xong |
| Ba | Làng xa đặt hàng, đổi hàng lấy hàng, thuyền báo trước chuyến sau | Chưa làm |
| Bốn | Rừng già mở dần, cồn cát giữa sông | Chưa làm |
| Năm | Sổ việc làng: dạy người mới, đích tăng dần, gợi ý mỗi ngày, việc chung | Mã đã xong |

- Đợt một và hai được làm trước khi có người chơi thử Mốc 4, vì chúng sửa chỗ yếu nhất mà không cần bản đồ mới.
- Đợt năm chủ dự án yêu cầu ngày 28/12/2026, vì chăn nuôi trồng trọt dư nhiều mà không có chỗ tiêu, và người mới chưa biết phải làm gì.
- Đợt ba và bốn làm sau khi có người thật chơi thử Mốc 4 và các đợt đã xong.

## 2. Bốn câu đã chốt

| Câu | Chọn | Vì sao |
|---|---|---|
| Bắt đầu lúc nào | Đợt một và hai ngay, đợt ba và bốn chờ người chơi thử | Làm thêm vùng mới khi chưa ai chơi thử thì dễ sai lớn |
| Chăm lúa khéo thì được gì | Thêm lúa, nhìn đống là thấy | Không chấm điểm, kho không thêm món |
| Rừng và núi | Một vùng mở dần, cuối đường là khe đá ngoài trời | Làng nhỏ cần chỗ quen thuộc |
| Ra nước xa tới đâu | Cồn cát giữa sông | Bối cảnh là làng ven sông; biển để sau |

Bỏ ý nuôi mèo: `GDD.md` mục 7 chỉ cho vẽ trâu, gà, vịt, heo.

## 3. Đợt một: làng có hồn `[đề xuất]`

### 3.1 Chuyện nối kỳ

- Tối dân ngồi quanh quán nước hoặc gốc đa, một nhóm hai tới bốn người nói qua lại 4 tới 6 câu, mỗi câu 5 giây. Người chơi chỉ cần đứng trong 6 ô.
- Mỗi tối một kỳ. Chưa nghe thì kỳ đó chờ tối sau, không mất. Cùng lúc mở nhiều nhất hai mạch.
- Có mạch nào đang chờ thì người kể hé một câu để người chơi biết mà lại gần.
- Mạch mở khi có người về hoặc có công trình, theo khóa `khi`. Chín mạch, 34 kỳ, ở `mach_chuyen.json`; lời ở `chu/vi.json`.

| Mạch | Mở khi |
|---|---|
| Ngọn đèn của ông giáo | chú Kha về |
| Con gà gáy nhầm giờ | cô Mây về |
| Con diều sáo | anh Đoàn về |
| Cái bàn dài | ông Gốm về |
| Cái lục lạc của con Mực | chị Thắm về |
| Người cuối cùng sang đò | ông Chài về |
| Bát cơm trong chạn | cu Tí về |
| Đôi câu đối ở cổng làng | thầy Khuê về, có cổng làng |
| Bữa cơm mới | tối ăn cơm mới |

### 3.2 Tâm trạng, không có thanh số

- Ba hình nhỏ trên đầu: nốt nhạc khi làm việc mình thích, bát chè lúc 10 giờ ngày nắng, cái võng lúc nghỉ trưa ngày nắng.
- Suy từ giờ, trời và việc đang làm, nên không lưu gì. Không phạt, không ai bỏ dở việc.
- Mỗi người có một việc vặt ưa thích (`thich_viec`), rảnh là hay làm hơn.

### Dấu lạ và những thứ hé dần

Chủ dự án chọn ngày 29/12/2026, sau khi gửi video về khoảng trống thông tin. Mã đã xong, xem dòng "Dấu lạ" trong `PROGRESS.md`.

- **Dấu lạ:** khai ở khóa `dau` của mạch trong `mach_chuyen.json`, chỗ đặt ở khóa `dau` của bản đồ. `SignSystem` suy ra dấu nào đang hiện từ ngày, giờ, trời, công trình và số kỳ đã kể, nên không thêm gì vào bản lưu. Kể tới kỳ `het_ky` thì dấu thôi gợi.
- **Thêm một dấu:** một khóa `dau` trong mạch, một dòng trong bản đồ, một câu `dau.<id>` trong `chu/vi.json`; hình `dau.<id>.png` và tiếng `gan.dau` trong `tieng.json` thì tùy.
- **Thanh công trình, nhà trống:** câu gợi ở `goi.<id công trình>`, giấy nhắn ở `nhan.<id dân làng>`. Mỗi nhà trống một người, theo đúng thứ tự sẽ dọn về; giấy ghi công trình người ấy đang chờ, còn cách mở công trình đó thì xem ở thanh công trình.
- **Chưa chọn:** bản đồ nhỏ mở dần theo bước chân, thuyền chỉ kê món đã gặp, thêm đồ cũ ở vùng khác.

## 4. Đợt hai: lúa có nghề `[đề xuất]`

### 4.1 Chăm lúa

| Đêm | Việc | Được |
|---|---|---|
| 1 tới 3 | Lùa vịt xuống ruộng, cần có vịt | Thêm 1 lúa mỗi cây |
| 4, 5 | Tháo nước, ruộng thành bùn | Thêm 1 lúa mỗi cây |

Bỏ qua cả hai thì vẫn được 4 lúa mỗi cây như trước. Cô Mây lùa vịt, bác Điền tháo nước nếu người chơi chưa làm.

### 4.2 Đổi công gặt

- Sáng có từ 6 ô lúa chín và ít nhất 3 người trong làng thì từ 6:30 tới 11:00 cả làng ra ruộng gặt cùng, mỗi người 18 giây một ô, để người chơi kịp ra làm chung.
- Gặt chung không mất công ai: hàng vẫn rơi thành đống trên ruộng như người chơi tự gặt. Ngày mưa và ngày hội thì thôi.

### 4.3 Bữa cơm mới

- Gặt chung xong, tới chỗ tụ họp bấm E để mời cả làng: nấu 4 gạo, không có thì 6 thóc, hoặc 8 ngô. Mời trước 19:00 thì ăn ngay tối đó; tối đó mưa hoặc có hội thì dời sang ngày khô gần nhất.
- Từ 17:00 có mâm cơm, chiếu, đèn lồng, bó lúa, và chuyện riêng của bữa cơm. Mời xong ai cũng thân thêm 1 điểm.
- Không mời thì không sao, vụ sau lại có.

## 5. Đợt ba: buôn bán có chuyện `[đề xuất]`

- **Làng xa đặt hàng.** Chị Sen đem về một lá thư, mỗi mùa hai hoặc ba lá, ví dụ làng chài mất mùa cần 20 gạo. Không hạn chót, gom dần được. Xong thì nhận món lạ của làng ấy và một lá thư cảm ơn.
- **Đổi hàng lấy hàng.** Mỗi chuyến thuyền treo ba cặp đổi có sẵn, như 10 gạo lấy một cái chum. Không có thanh so giá, vì đó là bảng số.
- **Báo trước.** Lái thuyền nói chuyến sau chở gì.

## 6. Đợt bốn: rừng già và cồn cát `[đề xuất]`

| Lớp rừng | Mở khi | Làm gì |
|---|---|---|
| Bìa rừng | Làng cấp 3 | Hái măng, nấm, lá thuốc theo mùa và theo mưa |
| Rừng sâu | Cả làng góp gỗ, tre làm lối và cái lán | Tìm giống cây lạ, gặp dân đi dạo, nghe chuyện cũ |
| Khe đá | Làng cấp 4 | Xếp máng tre dẫn suối, mở lối tắt và chỗ ngắm cảnh. Xếp sai thì xếp lại |

- Lối mở bằng thứ chắc chắn kiếm được, không bằng món rơi hiếm. Khe đá ở ngoài trời, không phải hầm mỏ.
- Ông Chài chở thuyền nan ra cồn cát vào buổi sáng, về lúc nào cũng được. Có cá sông lớn, cói, tổ chim để ngắm. Không săn, không bẫy.

## 7. Đợt năm: sổ việc làng `[đề xuất]`

Mọi việc khai trong `nhiem_vu.json`, `viec_ngay.json`, `viec_chung.json`; số ở khóa `so_viec` của `can_bang.json`.

### 7.1 Học từ đâu

| Game | Lấy | Tránh |
|---|---|---|
| [Stardew Valley](https://stardewvalleywiki.com/Quests) | Mỗi việc đầu dạy một thao tác; bảng nhờ bỏ qua không bị phạt | Hạn chót |
| [Animal Crossing: New Horizons](https://pixelpoppers.com/2020/03/nook-miles-and-binge-playing/) | Việc nhỏ trùng với thứ vốn đang làm | Danh sách dài phải gạch cho hết |
| [Fields of Mistria](https://fieldsofmistria.wiki.gg/wiki/Town_improvement) | Góp hàng và tiền, sáng sau thấy làng đổi khác | - |
| Zelda: Breath of the Wild, qua video ở mục 2 của `GDD.md` | Thấy đích xa từ đầu, tự tìm đường | Bày hết, hoặc giấu hết |
| [Nghiên cứu về việc hằng ngày](https://research-portal.uu.nl/en/publications/daily-quests-or-daily-pests-the-benefits-and-pitfalls-of-engageme/) | Có người thêm hứng | Có người thấy bị ép, nên không có chuỗi ngày, không thưởng cho làm đủ bộ |

### 7.2 Luật

- **Việc đầu tiên:** đếm mọi việc ngay từ đầu nên ai chơi theo ý mình cũng không phải làm lại. Bản lưu cũ thì bỏ qua phần này.
- **Việc của làng:** khóa `chuong` là cấp làng. Đích nhìn vào làng (hộ, công trình, thân thiết) thì đạt sẵn là tự xong.
- **Hôm nay:** từ ngày 3, chỉ chọn việc làm được ngay hôm đó, không lặp hôm qua. Xong thì thân thêm 1 điểm với người gợi ý.
- **Nghe đồn:** việc có khóa `don`. Sổ chỉ ghi câu nói, cùng lúc nhiều nhất hai câu, người nói phải đang ở làng. Làm trúng thì báo "Thì ra là vậy!".
- **Việc chung:** nghe trọn mạch chuyện thì mở. Góp dần bằng xu và hàng, không đụng vào mức giữ lại của kho. Góp đủ thì sáng mai món đồ đứng trong làng, ưu tiên chỗ không bị cây hay nhà che, dời được bằng phím B, dân có câu nói riêng.

### 7.3 Chín việc chung

| Món | Chuyện | Góp |
|---|---|---|
| Đèn con cò | Ngọn đèn của ông giáo | 60 xu, 10 gỗ, 20 rơm |
| Ổ gà chạm hoa | Con gà gáy nhầm giờ | 80 xu, 15 gỗ, 10 trứng |
| Giàn diều sáo | Con diều sáo | 100 xu, 20 tre |
| Cái bàn dài | Cái bàn dài | 200 xu, 40 gỗ, 20 gạch |
| Cọc trâu của con Mực | Cái lục lạc của con Mực | 200 xu, 10 gỗ, 40 rơm, 20 thóc |
| Con đò cũ | Người cuối cùng sang đò | 300 xu, 40 gỗ, 20 tre, 5 cá rô |
| Chạn cơm phần | Bát cơm trong chạn | 300 xu, 30 tre, 20 gạo |
| Bảng câu đối | Đôi câu đối ở cổng làng | 400 xu, 20 gỗ, 40 gạch, 20 ngói |
| Bếp nồi cơm chung | Bữa cơm mới | 300 xu, 40 đá, 30 gạo |

Tổng 1940 xu, là chỗ tiêu chính của tiền từ giữa năm. Máy chơi thử một năm 58 ngày, tối nào cũng ra nghe chuyện: góp xong món đầu ngày 13, món thứ hai ngày 19, cả năm được năm món, từ ngày 41 tới 52 hầu như không dư quá 150 xu, trừ hai ngày có 460 xu. Lần đo đầu, khi món nào cũng cần nhiều gỗ và máy còn giữ gỗ để dựng nhà, máy chỉ góp xong một món và dư tới 1420 xu. Ba món còn dở vì máy không tự đi chặt tre; người thật lên Đồi tre là có.

## 8. Đầu việc

- [x] **M5-T1. Chuyện nối kỳ.** Xong khi: lỡ một tối không mất kỳ nào; lưu giữa chuyện rồi nạp thì kể tiếp đúng câu.
- [x] **M5-T2. Tâm trạng, việc ưa thích.** Xong khi: không thêm gì vào bản lưu; không làm chậm việc thật.
- [x] **M5-T3. Chăm lúa.** Xong khi: bỏ qua thì sản lượng như cũ; hàng không tự sinh.
- [x] **M5-T4. Đổi công, bữa cơm mới.** Xong khi: người chơi vẫn gặt được phần mình; kho thiếu gạo, thóc, ngô thì báo rõ.
- [x] **M5-T5. Hình cho hai đợt đầu.** Antigravity vẽ, Claude soát.
- [ ] **M5-T6. Người thật chơi thử.** Hỏi hai câu: có nhớ được chuyện nào không, có ra gặt cùng làng không.
- [x] **M5-T7. Mỗi mạch chuyện xong để lại một vật trong làng.** Làm trong đợt năm, là việc chung.
- [ ] **M5-T8. Đợt ba.**
- [ ] **M5-T9. Đợt bốn.**
- [x] **M5-T10. Sổ việc làng.** Xong khi: người mới lúc nào cũng có một việc rõ ràng; bỏ qua mọi gợi ý vẫn chơi được như trước; góp việc chung không làm mất hàng, không chặn đường.

## 9. Rủi ro

| Rủi ro | Cách giữ |
|---|---|
| Lúa nhiều hơn làm xu thừa | Kiểm thử cả năm giữ mức xu; thừa thì hạ giá thóc trong `thuyen.json` |
| Dân gặt hết phần người chơi | `giay_gat` để chậm; ô người chơi đang gặt dở thì dân để lại |
| Chuyện thành thứ phải đọc cho xong | Không có danh sách, không phần trăm, không thưởng cho việc nghe hết |
| Sổ việc thành danh sách phải làm cho hết | Không hiện phần trăm, không đỏ, không hạn; đủ thì tự xong |
| Thêm nội dung khi chưa ai chơi thử | Dừng sau đợt năm, chờ M5-T6 |
