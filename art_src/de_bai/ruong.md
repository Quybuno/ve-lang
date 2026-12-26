# Ruộng cạn

- Tệp: `game/art/ruong.png`, 64 × 64, bộ ghép mép.
- Mẫu nét: `duong_dat.png`, để ruộng và đường trông cùng một thứ đất.
- Là gì: luống đất trồng ngô, đậu. Ban đầu trên bản đồ là mảnh 6 × 4 ô.

## Khuôn

- 16 ô hình, mỗi ô 16 × 16, xếp 4 × 4. Ô số `n` ở cột `n % 4`, hàng `n / 4`. Mỗi ô phủ lên chỗ bốn ô đất gặp nhau, chia thành bốn góc 8 × 8.
- Số thứ tự là tổng của: 8 nếu góc trên trái là ruộng, 4 góc trên phải, 2 góc dưới trái, 1 góc dưới phải. Ô 0 trống hẳn, ô 15 toàn ruộng.
- **Góc nào là ruộng thì tô đặc cả 8 × 8. Góc nào không phải thì để trong suốt cả 8 × 8.** Bờ và mép vẽ ở phía trong góc ruộng. Không vẽ cỏ.
- Khác với `duong_dat.png`, hình đó có vẽ cả cỏ. Công cụ vẽ ra bộ có cỏ thì xóa cỏ đi rồi lấp cho kín góc ruộng.
- Lý do phải kín góc: ô ruộng đã tưới được phủ một hình vuông 16 × 16 sẫm màu, ruộng vẽ tròn góc thì phần ướt sẽ lòi ra ngoài.
- Luống chạy ngang, lặp đúng 8 px một lần, để nối khớp giữa mọi ô hình.

## Phải có

- Rãnh sẫm và sống luống sáng, tương phản nhẹ, vì cây trồng đứng lên trên.
- Mép ngoài có viền đất sẫm 1 tới 2 px, để thấy rõ ranh giới với cỏ.

## Màu

`#8A5836` `#B0733F` `#CC8B50`, chỗ sáng chấm `#E0A462`. Màu chính là `#CC8B50`, sẫm hơn đường đất một bậc.

## Cấm

Cây con, cỏ dại, đá, hàng rào.
