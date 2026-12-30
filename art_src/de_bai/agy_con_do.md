# Đợt Antigravity 30/12: xong gì, còn gì

## Vì sao dừng

Năm tiến trình `agy -p` chạy song song, khoảng 08:29 tới 08:45 ngày 30/12 (giờ Việt Nam), đều dừng vì **hạn 5 giờ của Gemini** (lúc kiểm tra còn 0%, reset 13:22). Hạn tuần lúc đó còn 25%, reset 09:19. Thông báo agy in ra:

    error: Individual quota reached. Please upgrade your subscription to increase your limits. Resets in 4h39m19s.
    AGY_ERROR: RESOURCE_EXHAUSTED (code 429)

Xem hạn trước khi chạy: `agy usage`. Trong khoảng này hạn 5 giờ đi từ 98% xuống 0% còn hạn tuần từ 53% xuống 25% (có cả phần các luồng khác dùng).

## Đã xong, đã vào `game/art`

- Tre: `bui_tre`, `bui_tre.2`, `bui_tre.3`, `luy_tre`. Cành gãy của `bui_tre.3` nhìn như cục nâu nên Claude đã thay bằng một thân non.
- Cây: `cay_da`, `cay_buoi.xong`, `cay_go.2`, `cay_go.3` (đủ biến thể mùa đang có), `cay_go.5`, `cay_go.6`, `cay_go.8`.
- Mang hàng (`<id>.ganh.png`): anh_doan, ba_to, chi_sen, chi_tham, chu_kha, co_may, co_nep, cu_ti, ong_gom.
- Làm nghề (`<id>.lam.<viec>.png`): chu_kha (deo_go), ong_gom (nhao_dat), co_may (rai_thoc), co_nep (nau_an), cu_ti (tha_dieu), chi_tham (cham_ruong).

## Còn dở

- Chưa vẽ: `bac_dien`, `ong_chai`, `thay_khue` (cả mang hàng và làm nghề). Đề bài `agy_chung.md` + `agy_nghe.md` dùng lại được.
- Vẽ rồi, chưa cắm: `art_src/cho_ghep/{ba_to,anh_doan,chi_sen}.lam.png` (rót nước, vác bao, buộc thúng). Ba người này chưa có việc trong game khớp dáng đó.
- `ba_to`, `chi_sen`, `cu_ti` hiện không gánh hàng trong game, nên hình `.ganh` của họ chưa hiện.
- `cay_gao`: giữ bản cũ. Bản mới vẽ hoa mùa xuân thành từng chùm như lá thu, mất dáng hoa gạo.
- Rà cảnh vật (`agy_canh.md`) mới làm tới cây. Chưa rà: các cây còn lại, bụi và đá, `canh.*`, đồ trong làng, công trình nhỏ.

## Đợt chiều 30/12

- Xong, đã vào `game/art`: bac_dien, ong_chai, thay_khue (mang hàng và làm nghề); ngọn ba bụi tre; lúa nếp và ba món nếp; ga_con, vit_con, heo_con, trau_con; Phố chợ: roi_nuoc, tranh_ca, trau_dat, bốn mảnh bản đồ giấy, biển tên, hai dấu lạ.
- `quat_giay`: ba bản đều không ra cái quạt, chưa vào game (hai bản đầu ở `art_src/cho_ghep/`). Lúa nếp lúc chín đã vẽ lại vàng óng, đã vào game.
- Mã vẽ `art_src/ve/pho_hang_la.js` còn chứa bản cũ của quat_giay và trau_dat; chạy lại sẽ ghi đè bản đã vẽ lại (`trau_dat.js`, `quat_giay.js`).
- Chạy `agy -p --mode auto`: lượt sửa ngọn tre có một lệnh bị từ chối vì không hỏi quyền được; hình vẫn ghi đủ.
