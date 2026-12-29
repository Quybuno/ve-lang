# Về Làng: MILESTONE_3_PLAN

Bản 26/12/2026. Mốc 3 trả lời một câu hỏi: **khi việc đồng đã nhẹ, người chơi còn muốn ở lại làng không**. Nhãn trạng thái: xem đầu `GDD.md`. Mọi con số trong file này là `[tạm]`, nằm trong JSON.

Luật kiến trúc ở mục 2 của `MILESTONE_1_PLAN.md` giữ nguyên.

## 1. Vì sao làm

Máy chơi thử kiểu người mới, sau khi sửa lỗi đi vòng quanh nền đã dọn, đi hết 14 ngày trong khoảng 88 phút, không phải hai tiếng rưỡi như mục 3 của `MILESTONE_2_PLAN.md`. Đây là máy, nên số phút chỉ để so sánh.

| Chỗ yếu | Số đo | Sửa bằng |
|---|---|---|
| Hộ đầu tiên về muộn | Sáng ngày 3, phút 25 | Nhà tranh 1 đêm: sáng ngày 2, phút 14 |
| Tuần hai hết việc | Ngày 6 tới 14 mỗi ngày 1 tới 5 phút, ngày 11 không có gì mới | Câu cá, bắt cua ốc |
| Dân làng đứng yên | Chú Kha 71 % giờ làm, cô Mây 96 % | Việc vặt, tối tụ họp |

Không tăng chi phí công trình để kéo dài giờ chơi.

## 2. Phạm vi

**Chủ dự án đã chốt ngày 26/12/2026:**

1. Nhà tranh dựng 1 đêm.
2. Tuần hai lấp bằng câu cá, bắt cua ốc trước; thân thiết và đồi tre sau.
3. Dân rảnh thì làm việc vặt để nhìn và tối tụ họp, không ra hàng.
4. Đồ cơ bản có sẵn, chỉ khóa việc mới.
5. Ghi vào `GDD.md`, `MILESTONE_1_PLAN.md` và file này.

Phần còn lại của file là `[đề xuất]`.

| Đợt | Làm | Xong đợt khi |
|---|---|---|
| Vá | Đo lại nhịp, nhà tranh 1 đêm, hàng nảy, báo xa kho, đón người mới | Chú Kha về sáng ngày 2 |
| Một | Công cụ, câu cá, cua ốc, việc vặt, tụ họp, gánh gom, biển gỗ, mức giữ lại, thân thiết mức đầu, vuốt ve gà | Ngày 6 tới 14 ngày nào cũng có điều mới và ít nhất 8 phút việc |
| Hai | Mùa hạ, hộ làm ruộng, tạo nhân vật, sang thăm làng nhau, bản demo | Cổng Mốc 3 ở `GDD.md` mục 10 |

**Không làm trong Mốc 3:** vùng `doi_tre` và `dong_ben_song`, lễ hội, cấp làng 3 trở lên, nâng cấp kho, mồi câu, cuộc thi câu, thể lực, bản tiếng Anh, trang Steam.

Chi tiết đợt hai ở mục 7, viết ngày 26/12/2026 sau khi chủ dự án chơi thử đợt một.

## 3. Luật mới

**Nhà tranh.** `so_dem` là 1, `hinh` là `["nen", "xong"]`. Chú Kha bớt một đêm nhưng ít nhất vẫn một đêm, nên nhà tranh không đổi thêm. Bản lưu cũ có `dem_da_qua` lớn hơn `so_dem` thì hạ xuống bằng `so_dem` khi nạp, trước khi `StateCheck` kiểm.

**Công cụ.** Bảng công cụ ở `data/cong_cu.json`. Tài nguyên hay việc nào cần thì ghi khóa `can_cong_cu`, bỏ trống là làm tay không. Lõi chỉ hỏi người chơi có công cụ đó chưa, không so sánh với id cụ thể.

```json
[
  {"id": "riu", "co_san": true},
  {"id": "cuoc", "co_san": true},
  {"id": "gau", "co_san": true},
  {"id": "can_cau", "co_san": false},
  {"id": "gio", "co_san": false}
]
```

- Chưa có công cụ mà bấm E thì trả `THIEU_CONG_CU`, hiện "Cần {ten}".
- Người tặng ghi trong `dan_lang/*.json`: `"tang": [{"cong_cu": "can_cau", "sau_ngay": 2}]`, tức hai ngày sau khi về. Tới ngày thì câu tặng đứng đầu khung trò chuyện, nghe xong là có.
- Chú Kha tặng cần câu, cô Mây tặng giỏ. Người chơi không nói chuyện thì quà vẫn chờ đó.
- Khi nạp dữ liệu phải báo lỗi nếu `can_cong_cu` không tồn tại, hoặc công cụ không có sẵn mà cũng không ai tặng.

**Câu cá.** Luật này đã thay bằng `CAU_CA.md` từ ngày 29/12/2026, giữ lại đây để biết bản đầu.

1. Đứng ở ô đi được, trước mặt là ô nền có `"cau"`, tay trống hoặc đang cầm đúng một loại cá chưa đầy, bấm E để thả câu. Lõi giữ trạng thái `cau_ca`; đi khỏi chỗ thì thu câu.
2. Chờ 3 tới 8 giây thật thì phao chìm trong 1 giây. Bấm E lúc đó là được cá. Khác loại với món đang cầm thì cá rơi thành đống dưới chân.
3. Bấm sớm hoặc bấm trượt thì thả câu lại, không mất gì.
4. Cá nào cắn và chờ bao lâu tính từ ngày, vùng, ô và số lần thả trong ngày, không dùng số ngẫu nhiên. Cùng chuỗi lệnh thì cùng kết quả.
5. Giữ E không tự giật cần. Việc này phải bấm hai lần.

`data/ca.json`, mỗi loài một dòng; `he_so` lớn thì hay gặp:

```json
[
  {"mon": "ca_ro", "nuoc": ["song"], "mua": ["xuan"], "he_so": 5},
  {"mon": "ca_diec", "nuoc": ["song"], "mua": ["xuan"], "gio": ["06:00", "12:00"], "he_so": 4},
  {"mon": "ca_chep", "nuoc": ["song"], "mua": ["xuan"], "gio": ["16:00", "24:00"], "he_so": 2},
  {"mon": "ca_tre", "nuoc": ["song"], "mua": ["xuan"], "mua_roi": true, "he_so": 6}
]
```

Mỗi vùng nước phải có ít nhất một loài cắn vào mọi giờ, mọi ngày của mùa đang làm. Bộ kiểm dữ liệu báo lỗi nếu thiếu.

**Cua, ốc.** Là tài nguyên như cỏ tranh: `"viec": "bat"`, `"can_cong_cu": "gio"`, mọc lại sau 1 đêm. Cua ở ruộng nước, ốc ở bãi sông. Mỗi sáng chỉ một phần số chỗ có con, chọn từ ngày và ô, để hôm nào cũng phải tìm.

**Việc vặt.** `dan_lang/*.json` có thêm `viec_vat`, mỗi dòng gồm động tác và nơi đứng:

```json
{"viec_vat": [{"dang": "deo_go", "gan": "kho"}, {"dang": "noi_chuyen", "gan": "nguoi"}]}
```

- Người đang `lam_viec`, `dung_nha` hoặc `cham_vat_nuoi` mà không có việc thật thì lần lượt làm các dòng này. Có việc thật thì bỏ ngay ở tâm ô kế tiếp.
- `gan` là loại nơi, như `kho`, `chuong`, `nguoi`, không phải id công trình.
- Lõi chỉ chọn chỗ đứng và động tác, không sinh hàng, không tốn hàng.

**Tối tụ họp.** Lịch có thêm việc `tu_hop`, từ 17:00 tới 20:00: ra chỗ ngồi của công trình có `"tu_hop": true`, chưa có thì ra `cho_nghi`. Hai người ngồi gần nhau thì hiện bong bóng nói chuyện. Ngày mưa dùng `lich_mua`; không ghi thì theo lịch thường.

**Người mới và nhà mới.** Người có `"don_nguoi_moi": true` ra cửa nhà mới đứng đợi khi có hộ `moi_ve`. Sáng có công trình vừa xong thì dân đang rảnh ra đứng quanh 20 giây thật rồi đi làm. Không khóa phím của người chơi.

**Gánh hàng.**

- Tới đống mà gánh chưa đầy thì ghé thêm đống cùng món trong vòng 6 ô đường đi, tối đa ba đống. Mọi đống trong chuyến đều được giữ chỗ từ lúc nhận việc.
- Lúa tươi có đích là sân phơi còn chỗ. Tới nơi thì đổ thành đống trên sân. Sân đầy thì để yên.
- Đống không kho nào với tới thì ô trước mặt hiện "Xa kho, dân không gánh tới". Màn dựng kho tô sáng các đống sẽ với tới.

**Mức giữ lại.** Đứng ở cửa kho, trong bảng lấy hàng có nút tăng giảm cho từng món. Mức tính cho cả làng. Bán cho thuyền và xưởng sau này không lấy quá mức; người chơi tự lấy và dựng nhà thì không bị chặn. Ngô có mức sẵn là 10.

**Biển gỗ.** Treo trước kho, hiện hình ba món đang thiếu nhiều nhất cho công trình người chơi xem gần nhất ở màn dựng nhà. Chưa xem gì thì lấy công trình đầu trong `dung_duoc` mà làng đủ cấp và chưa có.

**Thân thiết mức đầu.** Tặng mỗi người một món mỗi ngày. Món trong `thich` được 3 điểm, món khác 1 điểm, không món nào bị trừ. Đủ điểm thì lên mức, mỗi mức mở một chuyện và một thay đổi thấy được. Đợt một chỉ làm mức 1 và 2. Hộ nào ghi `thich_gan` mà nhà ở trong 8 ô của thứ đó thì mở thêm một chuyện.

**Gà.** Đứng trước con gà, bấm E để vuốt ve, mỗi con một lần mỗi ngày; lần đầu thì đặt tên. Chỉ để vui, không thêm trứng.

## 4. Đổi trong mã và dữ liệu

| Phần | Đổi |
|---|---|
| `ICommand` | `GiveGift`, `SetKeep`, `NameAnimal`. Câu cá, bắt cua ốc, vuốt ve vẫn đi qua `Interact` |
| `Result` | `THIEU_CONG_CU` |
| `IGameEvent` | `ToolGiven`, `FishBit`, `FishCaught`, `FriendshipRaised` |
| `ISimulation` | Một hàm chỉ đọc: đống này có kho nào với tới không |
| Bản lưu | `phien_ban` 3, nâng một lần ở M3-T1: `cong_cu`, `cau_ca`, `so_lan_cau`, `giu_lai`, `than_thiet`, `da_tang`, `vua_xong`, tên và `da_vuot_ve` của vật nuôi; `viec.dong` thành danh sách |
| `StateCheck` | Kiểm mọi khóa mới ở trên |
| Bảo toàn hàng | Cá, cua, ốc khai vào `Expect` là hàng sinh ra; quà tặng là hàng tiêu thụ. Hàng vẫn chỉ đi qua `StorageSystem` |
| Bấm bừa | Thêm mọi lệnh mới, cùng việc câu cá |
| Lưu rồi nạp | Lưu đúng lúc phao đang chìm, và lúc dân đang gánh dở ba đống |

## 5. Đầu việc

Cách làm và các kiểm thử chung như Mốc 1. Mỗi đầu việc một nhánh từ `dev`.

**Vá**

- [ ] **M3-T0. Đo lại và vá nhịp.** Sửa `AutoPlayer` để bỏ qua nền đã dọn sạch; nhà tranh 1 đêm; hàng nảy và cây rung khi xong nhát; báo xa kho; bà Tơ đón người mới; khói bếp buổi chiều.
  - Xong khi: `PlaythroughTests` theo số mới, chú Kha về sáng ngày 2; bản lưu cũ có nhà tranh đã xong hoặc đang dựng đều nạp được; bảng nhịp ở mục 3 của `MILESTONE_2_PLAN.md` ghi lại theo số đo mới.

**Đợt một**

- [ ] **M3-T1. Bản lưu 3 và công cụ.**
  - Xong khi: bản lưu phiên bản 1 và 2 nâng lên chơi tiếp được; thêm một công cụ mới chỉ cần sửa JSON; chặt cây, cuốc, tưới không đổi gì so với trước.
- [ ] **M3-T2. Câu cá.**
  - Xong khi: cùng chuỗi lệnh thì ra cùng con cá; bấm trượt không mất gì; ngày mưa câu được loài riêng.
- [ ] **M3-T3. Cua, ốc.**
  - Xong khi: hai ngày liền nhau chỗ có cua ốc khác nhau; bắt hết thì hôm sau vẫn có; dân không giẫm mất.
- [ ] **M3-T4. Việc vặt và tụ họp.**
  - Xong khi: trong giờ làm không ai đứng yên quá 30 giây thật khi không có việc; việc vặt không làm chậm việc gánh hàng và trông gà; tổng hàng không đổi so với khi tắt việc vặt.
- [ ] **M3-T5. Gánh hàng.** Gom chuyến, lúa tươi ra sân phơi.
  - Xong khi: chuyến gánh trung bình đầy hơn 7 trên 10 đơn vị; người chơi nhặt mất một đống giữa chuyến thì không kẹt; lúa tươi gặt xong không cần người chơi ôm ra sân.
- [ ] **M3-T6. Biển gỗ, mức giữ lại, bảng số thu gọn.**
  - Xong khi: bán hết ngô thì vẫn còn đủ mức cho gà ăn; nhìn kho biết thiếu gì mà không mở bảng.
- [ ] **M3-T7. Thân thiết mức đầu, gà.** Tặng quà, `thich_gan`, vuốt ve, đặt tên.
  - Xong khi: tặng món nào cũng không bị trừ điểm; mỗi người có ít nhất hai chuyện mới.
- [ ] **M3-T8. Hình và tiếng của đợt một.** Cần câu, phao, bốn loài cá, cua, ốc, biển gỗ, các dáng cuốc, tưới, gặt, câu, ngồi, đẽo gỗ, quét sân. Thiếu hình thì vẽ ô màu.
- [ ] **M3-T9. Đo lại đợt một.** `AutoPlayer` biết câu cá, bắt cua ốc, tặng quà.
  - Xong khi: ngày nào cũng có điều mới; ngày 6 tới 14 mỗi ngày ít nhất 8 phút việc; xu không dư quá 250 ở ngày 14.

**Đợt hai** (luật ở mục 7)

- [ ] **M3-T10. Mùa hạ.**
  - Xong khi: ngày 15 là ngày 1 mùa hạ; cây xuân đã chín còn nguyên, cây non trả lại hạt, tổng hàng khớp; hạt trái mùa không gieo được và game nói rõ vì sao; bản lưu cũ mở chơi tiếp được; máy chơi thử 28 ngày, mùa hạ ngày nào cũng có ít nhất 8 phút việc và không có hai ngày liền không có gì mới.
- [ ] **M3-T11. Hộ làm ruộng.**
  - Xong khi: có bác Điền thì ngày nắng mọi cây cạn được tưới xong trước 11:00 mà người chơi không đụng tay; cây chín được gặt trong ngày; việc gieo vẫn của người chơi; người chơi làm cùng một ô thì không ai kẹt, hàng không sai; cô Mây vẫn về đúng lúc như trước.
- [ ] **M3-T12. Tạo nhân vật**, theo `ART_UI_SPEC.md` mục 6.3.
  - Xong khi: tên và dáng vẻ lưu được, bản lưu cũ có dáng mặc định; mọi lựa chọn đổi hình ngay cả lúc đi lại.
- [ ] **M3-T13. Sang thăm làng nhau** bằng tệp làng.
  - Xong khi: xuất tệp từ máy này, mở trên máy kia, dạo được mà không sửa được gì, để lại một món quà; tệp hỏng hoặc của bản game mới hơn thì báo rõ, làng mình không hề gì.
- [ ] **M3-T14. Bản demo gửi bạn bè.**
  - Xong khi: bản Windows chơi từ ván mới tới hết mùa hạ không lỗi chặn, có tờ giấy một trang nói cách chơi và cách gửi góp ý.

## 6. Rủi ro

| Rủi ro | Cách giữ |
|---|---|
| Câu cá lời hơn trồng trọt, người chơi bỏ ruộng | Giá một giờ câu không cao hơn một giờ làm ruộng, đo bằng `AutoPlayer` |
| Quá nhiều việc mới cùng lúc | Làm đúng thứ tự, đo lại sau M3-T3 rồi mới sang việc kế |
| Thanh mua bán của thuyền đã đầy màn hình | Cho bảng cuộn khi thêm cá, cua, ốc |
| Kho đầy vì cá | Cá bán được ở thuyền; kho đầy thì cá nằm lại thành đống, không hỏng |

## 7. Luật của đợt hai

Cả mục này là `[đề xuất]`, chủ dự án chưa duyệt từng điểm. Mọi số là `[tạm]`, nằm trong JSON.

### 7.1 Mùa hạ

**Đổi mùa.** `thoi_tiet.json` có thêm `cac_mua`, là các mùa đã làm xong nội dung, hiện là `["xuan", "ha"]`. Hết mùa cuối trong danh sách thì quay về mùa đầu. Thêm mùa thu là thêm một chữ ở đây, không sửa mã. Ngày hiện trên màn hình đếm lại từ 1 mỗi mùa; ngày trong bản lưu vẫn đếm liền.

**Cây lúc sang mùa** (câu 9 ở `GDD.md` mục 11). Cây đã chín nằm yên chờ gặt, để bao lâu cũng được. Cây còn non mà trái mùa mới thì nhổ, mỗi cây trả một hạt vào túi; túi đầy thì hạt nằm tại ô.

**Lúa** (câu 7). `mua` là `["xuan", "thu"]`. Mùa thu chưa làm nên hiện chỉ có vụ xuân.

**Cây mới.**

| Cây | Ruộng | Đêm chín | Cho | Riêng |
|---|---|---|---|---|
| `rau_muong` | nước | 3 | 2 rau muống | Cắt xong mọc lại, 2 đêm sau cắt tiếp, tới hết hạ |
| `dua_hau` | cạn | 6 | 1 dưa hấu | Đắt nhất, tưới lâu nhất |

- Khóa mới của cây: `moc_lai_sau`, số đêm từ lúc cắt tới lúc chín lại. Không ghi là gặt xong thì hết.
- Rau muống trồng ở ruộng nước, để ruộng không bỏ trống khi hết lúa.
- Sen cần `ao_ca`, là công trình chưa có. Để thành việc riêng sau M3-T11 nếu mùa hạ còn thiếu việc.

**Thuyền buôn.** Chỉ bán hạt gieo hôm nay thì còn kịp chín, cộng với hạt của mùa sau nếu từ nay tới lúc sang mùa không còn chuyến nào. Bán thêm ngô hạt để gà không nhịn cả mùa hạ, vì ngô chỉ có vụ xuân.

**Cá mùa hạ.** Cá rô vẫn còn. Thêm cá mè cả ngày, tôm từ 16:00, cá quả ngày mưa. Cá diếc, cá chép, cá trê chờ xuân sau.

**Thấy và nghe.** Cỏ, tán lá, tre đổi sang dải màu mùa hạ ở `ART_UI_SPEC.md` mục 4.1, làm bằng cách đổi màu hình có sẵn. Ban ngày có tiếng ve. Bà Tơ, chú Kha, cô Mây có chuyện riêng cho mùa hạ, dùng điều kiện mới `trong_mua`.

### 7.2 Hộ làm ruộng

- Bác Điền (`bac_dien`), về khi làng có kho thóc và một căn nhà trống. Vì vậy bác thường là hộ thứ ba, quanh lúc sang hạ.
- Lịch có việc mới `lam_ruong`: tới từng ô cây cạn chưa tưới để tưới, từng ô đã chín để gặt. Hết việc ruộng thì gánh hàng như `lam_viec`. Bác không gieo, vì trồng gì là việc người chơi chọn.
- Mỗi ô mất khoảng 2 giây, lấy ở `giay_lam_ruong` trong `can_bang.json`. Bác tưới từng ô, không được thêm ô nhờ giếng. Ô người chơi đang làm dở thì bác bỏ qua.
- Lịch: sáng làm ruộng, 11:00 nghỉ, 13:00 làm ruộng, 17:00 tụ họp, 20:00 về nhà. Ngày mưa không phải tưới nên bác chỉ gặt và gánh.
- Thích dưa hấu, cá quả; thích ở gần giếng.

### 7.3 Thứ tự và cách đo

Làm xong M3-T11 thì đo cả hai mùa một lần rồi mới sang M3-T12. M3-T0 vào `dev` lúc nào thì đo lại nhịp mùa xuân một lần lúc đó.
