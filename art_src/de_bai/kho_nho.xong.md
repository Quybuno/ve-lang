# Kho nhỏ

- Tệp: `game/art/kho_nho.xong.png`, 64 × 48.
- Mẫu nét: `nha_tranh.xong.png`.
- Là gì: lán kho có sẵn từ đầu, nhận mọi thứ. Nhìn vào phải biết còn nhiều hay ít hàng, nên mặt trước để trống hẳn.

## Khuôn

- Nền 48 × 32, ở x 8..55, y 16..47. Mái ra hết hai bên và phía trên.
- **Khung để hàng: x 12..51, y 21..36.** Tô đặc một màu `#3A2217`, không vẽ gì trong đó. Game vẽ tám cột hàng lên khung này.
- Mái và xà ngang chỉ nằm trong y 0..20. Cột chống chỉ nằm ngoài khung, ở x 8..11 và x 52..55.
- Dưới khung, y 37..47: sàn ván. Ở x 24..39 có một bậc gỗ sáng màu, là chỗ đứng để cất hàng.

## Phải có

- Mái tranh một dốc về phía trước, cột gỗ thô, sàn ván kê cao.

## Màu

- Mái tranh: `#59381A` `#875B26` `#B47F33` `#D7A346` `#EFC768`
- Gỗ: `#3A2217` `#5D3922` `#835330` `#AB733F` `#CF9756`

## Cấm

Vẽ sẵn bao, thúng, đống hàng. Cánh cửa, tường kín phía trước.

## Engine

Đã sẵn sàng: mỗi cột 5 px, mỗi nấc 4 px. Game tự bật khi thấy khung trên tô màu `#3A2217` từ chín phần mười trở lên. Chưa đủ thì hàng vẫn xếp theo hình tạm, sẽ lệch chỗ.
