# Sông

- Tệp: `game/art/song.png`, 64 × 64, bộ ghép mép.
- Mẫu nét: `duong_dat.png`, chỉ lấy độ gọn của mảng màu.
- Là gì: mặt sông phẳng. Ở làng cũ sông giáp cỏ; ở bãi sông thì giáp bãi cát và cầu bến.

## Khuôn

- 16 ô hình, mỗi ô 16 × 16, xếp 4 × 4. Ô số `n` ở cột `n % 4`, hàng `n / 4`. Mỗi ô phủ lên chỗ bốn ô đất gặp nhau, chia thành bốn góc 8 × 8.
- Số thứ tự là tổng của: 8 nếu góc trên trái là nước, 4 góc trên phải, 2 góc dưới trái, 1 góc dưới phải. Ô 0 trống hẳn, ô 15 toàn nước.
- **Góc nào là nước thì tô đặc cả 8 × 8. Góc nào không phải thì để trong suốt cả 8 × 8.** Bờ và mép vẽ ở phía trong góc nước. Không vẽ cỏ.
- Khác với `duong_dat.png`, hình đó có vẽ cả cỏ. Công cụ vẽ ra bộ có cỏ thì xóa cỏ đi rồi lấp cho kín góc nước.
- Lý do phải trong suốt: cầu bến chỉ rộng một ô và có nước hai bên, hình có vẽ cỏ sẽ phủ kín cả cầu.
- Gợn nước ở mọi ô phải nối khớp nhau ở mép. Ô 15 lặp lại hàng trăm lần, nên phải thật ít chi tiết.

## Phải có

- Nước phẳng, mỗi ô một hai nét gợn ngang ngắn.
- Dọc bờ, phía trong góc nước: một đường nước sáng 1 px, rồi một dải nước sẫm 2 tới 3 px. Dùng được với cả cỏ, cát và cầu.

## Màu

`#326B92` `#4C8BB0` `#79B0C6` `#B0D6D8`. Màu chính là `#4C8BB0`, chiếm ít nhất 80 %.

## Cấm

Sóng bạc đầu, đá giữa sông, lá súng, sen, cá, thuyền.
