# Nghiên cứu Luật chơi & Cách chơi (Gameplay Benchmark) cho "Về Làng"

Tài liệu này phân tích luật chơi (rules), cơ chế (mechanics) và vòng lặp (core loop) của các tựa game thành công cùng thể loại để làm cơ sở tinh chỉnh `GDD.md` và `MILESTONE_1_PLAN.md`.

**Định vị của Về Làng:** Nằm ở giao điểm của 3 nhánh game:
1. **Cozy Farming & Social** (Stardew Valley, Fields of Mistria, Roots of Pacha)
2. **Chill Village Building** (Littlewood, Animal Crossing)
3. **Light Logistics / Colony Sim** (Banished, Timberborn)

---

## 1. Phân tích các tựa game tham chiếu

### 1.1. Littlewood *(Gần nhất với triết lý "Chill & Xây làng" của Về Làng)*
* **Cốt lõi:** Không chiến đấu, không áp lực. Người chơi xây dựng lại thị trấn từ con số 0, thiết kế địa hình, dựng nhà cho dân dọn về.
* **Luật chơi nổi bật:**
  * **Công cụ tự động (Context-sensitive Auto-tool):** Không cần đổi công cụ trên thanh hotbar. Đứng trước cây bấm nút tương tác là tự vung rìu, đứng trước đá tự vung cuốc, ra bờ nước tự câu cá.
  * **Dời nhà miễn phí:** Có thể nhấc và đặt lại nhà cửa bất cứ lúc nào mà không tốn tài nguyên.
  * **Điều kiện đón dân & yêu cầu nhà ở:** Mỗi dân làng có điều kiện dọn về riêng (xây đủ công trình) và có mong muốn về vị trí nhà (gần quán nước, xa xưởng ồn ào...).
* **Áp dụng cho Về Làng:** Rất khớp với lối điều khiển 1 nút `E` ở Mốc 1. Nếu thêm công cụ (rìu, cuốc, cần câu) ở Mốc 2, nên dùng kiểu **mở khóa sở hữu rồi tự động rút ra khi bấm `E`** thay vì ép người chơi bấm phím số đổi đồ liên tục.

### 1.2. Stardew Valley *(Chuẩn mực về vòng lặp nông trại & nhịp ngày)*
* **Cốt lõi:** Trồng trọt theo mùa, chăm vật nuôi, tặng quà tăng thân thiết, nâng cấp dần để giảm việc tay chân.
* **Luật chơi nổi bật:**
  * **Chuỗi giải phóng sức lao động:** Tưới tay từng ô $\rightarrow$ Nâng cấp bình tưới tưới nhiều ô $\rightarrow$ Hệ thống tự tưới (Sprinkler).
  * **Nhịp ngày & Thời gian:** Thời gian trôi liên tục (khoảng 14 phút thật/ngày), có lịch trình dân làng rõ ràng theo giờ và theo thời tiết.
  * **Tặng quà & Thân thiết:** Mỗi dân làng có danh sách món thích/ghét, tăng tim mở khóa câu chuyện và thay đổi nhỏ trong làng.
* **Điểm Về Làng CẦN TRÁNH (theo Trụ cột 2):** Không ngất lúc 2:00 sáng, không phạt mất tiền/đồ khi mệt, không hầm mỏ/quái vật.

### 1.3. Roots of Pacha *(Chuẩn mực về "Không chiến đấu" & Tiến trình cộng đồng)*
* **Cốt lõi:** Xây dựng bộ lạc thời tiền sử, hoàn toàn không có chiến đấu.
* **Luật chơi nổi bật:**
  * **Tiến trình bằng Ý tưởng / Công trình cộng đồng:** Không chỉ cày tiền mua đồ; cả làng cùng đóng góp tài nguyên để mở khóa công nghệ mới (mương dẫn nước, cối xay, thuần hóa thú).
  * **Mương dẫn nước (Irrigation):** Đào rãnh dẫn nước từ nguồn tự nhiên vào ruộng để tự động tưới — rất sát với cơ chế `muong_nuoc` của Về Làng.
  * **Vật nuôi không giết mổ:** Thuần hóa, đặt tên, vuốt ve, lấy sản phẩm hằng ngày (trứng, sữa, sức kéo).
* **Áp dụng cho Về Làng:** Học cách thiết kế **Cấp làng** gắn với công trình chung và dân làng cùng tham gia làm việc, tạo cảm giác "cả làng cùng lớn lên".

### 1.4. Fields of Mistria *(Chuẩn mực về "Làng sống động")*
* **Cốt lõi:** Khôi phục một thị trấn bị tàn phá, kết hợp nông trại và đời sống cộng đồng.
* **Luật chơi nổi bật:**
  * **Xây dựng qua từng giai đoạn:** Công trình cần đóng góp vật liệu rồi chờ hoàn thiện, khi xong có sự kiện nhỏ mừng khánh thành.
  * **Lời nhờ không áp lực:** Bảng nhiệm vụ của dân làng không có hạn chót (no deadline), làm lúc nào cũng được.
  * **Tương tác nhóm:** Dân làng tự tụ tập vào tối cuối tuần (như quán nước bà Tơ trong Về Làng) để trò chuyện với nhau, không chỉ đứng im một chỗ chờ người chơi tới nói chuyện.

### 1.5. Banished / Timberborn *(Chuẩn mực về Kho bãi & Vận chuyển không băng chuyền)*
* **Cốt lõi:** Quản lý tài nguyên trực quan, dân tự động khuân vác và sản xuất theo chuỗi.
* **Luật chơi nổi bật:**
  * **Kho bãi trực quan (Visual Stockpile):** Nhìn vào sân kho thấy ngay đống gỗ, đống rơm cao hay thấp để biết thiếu gì mà không cần mở bảng số liệu.
  * **Hệ thống giữ chỗ (Reservation System):** Khi một dân làng nhận lệnh đi lấy 10 gỗ ở đống A, 10 gỗ đó được đánh dấu "đã giữ chỗ" để người khác không chạy trùng tới cùng một đống.
  * **Bán kính kho (Storage Radius) & Mức giữ lại (Reserve Limit):** Công trình nằm trong tầm kho mới được phục vụ tự động; người chơi đặt mức tối thiểu để xưởng không ăn hết nguyên liệu dự trữ.
* **Áp dụng cho Về Làng:** Toàn bộ hệ thống `kho_moc1`, `bac_dong`, `tam` và cơ chế `di_lay` / `dang_ganh` trong `MILESTONE_1_PLAN.md` đã bám rất sát chuẩn này.

---

## 2. Ma trận Luật chơi & Quyết định thiết kế cho Về Làng

Bảng dưới đây tổng hợp các nhóm luật chơi chính để Claude Code đối chiếu khi chỉnh sửa `GDD.md` và mã nguồn:

| Nhóm luật | Lựa chọn phổ biến ở game cùng dòng | Khuyến nghị cho **Về Làng** |
| :--- | :--- | :--- |
| **1. Công cụ (Rìu, cuốc, cần câu)** | *A:* Hotbar chọn tay (Stardew)<br>*B:* Sở hữu mở khóa, tự rút khi bấm `E` (Littlewood) | **Chọn B (Auto-tool):** Giữ đúng tinh thần chill và điều khiển 1 nút `E`. Trong JSON thêm khóa `can_cong_cu` (từ Mốc 2). |
| **2. Hành trang / Túi đồ** | *A:* Túi đồ nhiều ô (Stardew)<br>*B:* Bê trên tay + Kho trực quan (Overcooked / Banished) | **Giữ B cho Mốc 1** (bê 1 món tối đa 10 đơn vị). Từ Mốc 2 có thể mở rộng thành "Gánh" hoặc "Xe đẩy" chứ không cần làm túi đồ 36 ô phức tạp. |
| **3. Thời gian & Thể lực** | *A:* Hết giờ ngất, phạt tiền<br>*B:* Không ngất, mệt chỉ làm chậm lại | **Giữ B:** Tuyệt đối không phạt. 24:00 đồng hồ dừng, người chơi tự chọn lúc đi ngủ để qua đêm. |
| **4. Tưới cây & Mùa vụ** | *A:* Quên tưới cây chết<br>*B:* Quên tưới cây đứng yên, không chết | **Giữ B:** Không gây ức chế. Quên cho gà ăn thì không có trứng, không bệnh, không chết. |
| **5. Dựng & Dời công trình** | *A:* Tốn tiền/đợi thợ mới dời được<br>*B:* Dời miễn phí bất cứ lúc nào (Littlewood) | **Giữ B:** Dời nhà miễn phí, giữ nguyên tiến độ `dem_da_qua`, khuyến khích người chơi quy hoạch lại làng thoải mái. |
| **6. Tự động hóa** | *A:* Băng chuyền, máy móc (Factorio)<br>*B:* Dân làng tự khuân vác & chăm sóc | **Giữ B:** Xây nhà $\rightarrow$ Đón dân $\rightarrow$ Dân gánh bớt việc tay chân (Chú Kha khuân hàng, Cô Mây trông gà, Anh Đoàn đánh xe trâu). |
| **7. Cảm giác tay (Game Feel)** | *A:* Bấm nút xong số nhảy ngay<br>*B:* Có thanh tiến độ ngắn, rung nhẹ, âm thanh, vật phẩm nảy ra đất | **Bắt buộc làm B:** Ngay cả ở Mốc 1 (ô màu), khi chặt cây/gặt ngô nên có thanh tiến độ nhỏ và hiệu ứng đống hàng rơi ra đất để tạo cảm giác "đã tay". |

---

## 3. Gợi ý cụ thể cho Claude Code khi tinh chỉnh Gameplay

Khi dùng tài liệu này để rà soát `GDD.md` và `MILESTONE_1_PLAN.md`, Claude Code nên ưu tiên kiểm tra và đề xuất 4 điểm sau:

1. **Chuẩn hóa cơ chế "Điều kiện công cụ" cho Mốc 2+:**
   * Thiết kế sẵn cấu trúc dữ liệu mở rộng trong `tai_nguyen.json` (ví dụ trường tùy chọn `"can_cong_cu": "riu"`) theo hướng **Context-sensitive Auto-tool** (chỉ cần sở hữu, không cần chọn hotbar). Mốc 1 vẫn giữ `null` để không phá phạm vi.
2. **Tối ưu vòng lặp 20 phút đầu ở Mốc 1:**
   * Theo `MILESTONE_1_PLAN.md`, bản đồ Mốc 1 hiện chỉ có đúng 10 cây gỗ và 12 bụi cỏ tranh (vừa đủ 1 `nha_tranh`), không mọc lại. Nếu người chơi thử dựng xong nhà trong 5–10 phút, họ sẽ hết việc để làm trước mốc 20 phút.
   * *Đề xuất:* Cân nhắc cho phép dựng thêm 1 công trình nhỏ (ví dụ `chuong_ga` thứ hai) hoặc cho cỏ/cây mọc lại chậm sau vài ngày nếu muốn test độ cuốn trong trọn 20 phút.
3. **Đảm bảo "Phản hồi trực quan" (Visual Feedback) cho kho & dân làng:**
   * Học theo Banished/Littlewood: Khi Chú Kha đang `di_lay` hoặc `dang_ganh`, cần hiển thị rõ cục hàng nhỏ trên vai nhân vật (dùng màu từ `mon.*` trong `mau_tam.json`) để người chơi *nhìn thấy* thành quả của việc dựng nhà ngay lập tức.
4. **Giữ nguyên tắc "Chặn lỗi mềm" (Soft Fail):**
   * Mọi hành động không hợp lệ (`KHO_DAY`, `THIEU_THUC_AN`, `THIEU_VAT_LIEU`, `CHAN_DUONG`) chỉ báo lý do ngắn gọn bằng chữ/màu, tuyệt đối không làm kẹt trạng thái (soft-lock) của người chơi hay dân làng.