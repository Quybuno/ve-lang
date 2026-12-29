# Đề bài: hàng rào tre dọc

Vẽ một hình: `game/art/hang_rao_tre_doc.xong.png`, nền trong suốt.

- Đây là `game/art/hang_rao_tre.xong.png` (48 × 20) xoay dọc: rào chạy từ trên xuống, nền 1 × 3 ô (16 × 48 px).
- Cỡ 16 × 52 px: 4 px trên cùng là phần đua lên, chân rào chạm cạnh dưới hình.
- Góc nhìn từ trên xuống chếch 3/4: thấy đầu cọc xếp dọc theo chiều sâu, cọc dưới che chân cọc trên; thanh tre và nút lạt chạy dọc. Không phải hình ngang đem quay 90 độ.
- Hai đoạn đặt nối nhau trên dưới phải liền, không hở và không lộ đường ghép.
- Đoạn ngang đặt cạnh ô trên cùng hoặc dưới cùng phải ra góc rào tự nhiên.
- Dải màu tre khô của `ART_UI_SPEC.md` mục 4.2, viền `#2A1A12`, cọc cùng bề dày và chất vẽ với hình ngang.
- Yêu cầu: hình đẹp nhất, ít đại trà nhất, nhìn là biết rào tre buộc lạt của làng Bắc Bộ.
- Vẽ bằng script `tools/hinh/hang_rao_doc.js` (dùng `tools/hinh/khung.js`). Chỉ thêm hai tệp đó.
