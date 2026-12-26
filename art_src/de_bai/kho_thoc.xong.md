# Kho thóc

- Tệp: `game/art/kho_thoc.xong.png`, 80 × 64.
- Mẫu nét: `nha_tranh.xong.png`.
- Là gì: kho chứa ngô, thóc, đậu, rơm. Dựng xong là điều kiện để làng lên cấp 2, nên phải bề thế hơn kho nhỏ.

## Khuôn

- Nền 64 × 48, ở x 8..71, y 16..63. Mái ra hết hai bên và phía trên.
- **Khung để hàng: x 12..67, y 29..52.** Tô đặc một màu `#3A2217`, không vẽ gì trong đó. Game vẽ bốn cột hàng lên khung này.
- Mái và xà ngang chỉ nằm trong y 0..28. Cột chống chỉ nằm ngoài khung, ở x 8..11 và x 68..71.
- Dưới khung, y 53..63: sàn gỗ kê trên đá tảng để tránh ẩm. Ở x 24..39 là bậc lên, chỗ đứng để cất hàng.

## Phải có

- Mái tranh dày hai dốc, đầu hồi đan phên tre.
- Cột gỗ to, sàn kê cao, chân đá tảng.

## Màu

- Mái tranh: `#59381A` `#875B26` `#B47F33` `#D7A346` `#EFC768`
- Gỗ: `#3A2217` `#5D3922` `#835330` `#AB733F` `#CF9756`
- Phên tre: `#77542A` `#A67B3C` `#CDA254`
- Đá: `#6A6670` `#8D8990` `#AFABAC`

## Cấm

Vẽ sẵn thóc, ngô, rơm. Dáng kho tròn hoặc kho gỗ sơn đỏ kiểu Tây.

## Engine

Đã sẵn sàng: mỗi cột 14 px, mỗi nấc 6 px. Game tự bật khi thấy khung trên tô màu `#3A2217` từ chín phần mười trở lên. Chưa đủ thì hàng vẫn xếp theo hình tạm, sẽ lệch chỗ.
