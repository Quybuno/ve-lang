# Luật chung cho đợt vẽ 30/12

- Đọc `docs/ART_UI_SPEC.md` mục 1, 2, 4 và `.agents/skills/ve-hinh-ve-lang/SKILL.md`.
- Vẽ bằng mã (Python PIL đã cài, hoặc `tools/hinh/png.js` + `tools/hinh/mau.js`). KHÔNG dùng PixelLab, SpriteAI.
- Chỉ dùng màu trong bảng ở mục 4 và 6.3, viền ngoài 1 px `#2A1A12` (tán lá dùng bậc 0 của dải lá), alpha chỉ 0 hoặc 255, sáng từ trên trái, góc nhìn chếch 3/4. Mảng màu rõ, không rắc chấm nhiễu, không khử răng cưa.
- Yêu cầu cao nhất: đẹp nhất có thể, ít đại trà nhất, có chất làng đồng bằng Bắc Bộ. Nhìn dáng (tô đen) là nhận ra.
- Ghi từng hình xong vào `game/art/` ngay, không đợi xong cả bộ. Mã sinh hình để trong `art_src/ve/`.
- Sau mỗi hình: phóng x6 trên nền cỏ `#9CBC50`, mở ảnh ra NHÌN, tự chê ít nhất ba điểm, sửa rồi nhìn lại. Làm ít nhất ba vòng như vậy. Ảnh soát để ngoài repo hoặc trong `art_src/soat/`.
- Chỉ sửa `game/art/` và `art_src/`. Không sửa C#, JSON, không commit, không đụng worktree khác.
