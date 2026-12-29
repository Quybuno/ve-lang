# Đề bài: bốn tấm biển tên vùng

Người vẽ: Antigravity. Người soát: Claude Code, chụp trong game thật rồi xem.

Bước sang vùng khác thì một tấm biển thả xuống từ mép trên màn hình, đung đưa nhẹ, vài giây sau kéo lên. Chủ dự án dặn: **đẹp nhất, ít đại trà nhất có thể**. Tấm ván gỗ chữ nhật treo hai sợi dây thì game nào cũng có, nên không vẽ như vậy. Mỗi vùng một tấm làm từ đúng thứ của vùng đó; che chữ đi vẫn đoán được là vùng nào.

## Tệp

| Tệp trong `game/art/` | Vùng | Chất liệu, chi tiết riêng |
|---|---|---|
| `bien_ten.lang_cu.png` | Làng cũ | Mảnh cổng làng đã sập: ván cửa cũ mộng gỗ, trên đầu còn một hàng ngói âm dương đỏ trầm, một viên sứt, một viên thay khác màu; rêu ở kẽ, một nhánh trầu leo từ góc dưới lên |
| `bien_ten.bai_song.png` | Bãi sông | Mảnh mạn đò cũ hơi cong như lưng thuyền, nước ăn sẫm mép dưới; treo bằng chão vặn thừng thắt nút; một góc vắt lưới có phao, một con ốc bám |
| `bien_ten.doi_tre.png` | Đồi tre | Phên nan tre đan chéo, nẹp hai ống tre tươi có đốt, buộc lạt; một đầu ống mọc ra nhánh lá tre, một búp măng ở góc dưới |
| `bien_ten.dong_ben_song.png` | Đồng bên kia sông | Đòn xóc gánh nằm ngang làm thanh treo, hai đầu là hai lượm lúa chín trĩu bông; mặt biển là chiếc mẹt tre nong dài, cạp mây; một con cò trắng nhỏ đậu ở đầu đòn |

## Khung

- Mỗi tệp đúng **208 × 72**, nền trong suốt, độ trong chỉ 0 hoặc 255. Game phóng ×3.
- Dây hoặc thanh treo chạm mép trên của tệp (hàng 0) để trông như treo từ ngoài màn hình xuống. Hai chỗ treo cân hai bên quanh cột 104, tấm biển đung đưa quanh điểm giữa cạnh trên.
- **Mặt chữ**: vùng x `28..179`, y `28..53` phải phẳng, yên: tối đa ba bậc màu kề nhau, vân mảnh nằm ngang, không chi tiết trang trí nào lấn vào. Game viết tên vùng màu `#FFF3D2` viền `#2A1A12` ở đó, nên mặt chữ dùng bậc tối tới vừa của dải (chỗ mẹt tre và phên thì dùng bậc 1, 2). **Trong hình không có chữ.**
- Dáng ngoài không được là hình chữ nhật: bóng đen của bốn tấm đặt cạnh nhau phải khác hẳn nhau.
- Chỉ dùng màu trong mục 4 của `docs/ART_UI_SPEC.md` (dải của đúng chất liệu, lá theo dải Xuân) và viền ngoài 1 px `#2A1A12`. Sáng từ trên bên trái. Không rắc chấm nhiễu, không khử răng cưa.
- Không vẽ thứ nào trong danh sách cấm ở mục 2 của tệp đó.

## Cách làm

1. Đọc `.agents/skills/ve-hinh-ve-lang/SKILL.md`. Xem `cong_lang.xong.png`, `thuyen.png`, `bui_tre.png`, `ruong` và `lua.png` trong `game/art/` để cùng nét.
2. Mỗi tấm phác **ít nhất hai dáng khác hẳn nhau**, phóng to 4 lần đặt cạnh nhau, chọn cái ít giống game khác hơn. Để bản phác ở `art_src/phac/bien_ten/`.
3. Vẽ bằng mã trong một tệp mới `tools/hinh/bien_ten.js` (dùng `png.js`, `mau.js`, `khung.js`), chạy lại bao nhiêu lần cũng ra như cũ. Được dùng PixelLab nhiều nhất 4 lượt cho cả bốn tấm nếu mã vẽ không đủ đẹp; hình từ PixelLab phải chỉnh về bảng màu và đúng khung.
4. Phóng to 6 lần trên nền cỏ `#9CBC50`, viết thử tên vùng lên mặt chữ, nhìn lại. Tấm nào trông trống, lệch nét hoặc bằng phẳng như một khối màu thì vẽ lại.
5. `dotnet test tests/VeLang.Tests --filter ArtTests` qua hết.

Chỉ thêm bốn PNG, tệp `.import` của chúng, `tools/hinh/bien_ten.js` và `art_src/phac/bien_ten/`. Không sửa C#, JSON, `ArtTests`.

Khi giao: tên nhánh, số lượt đã dùng, tấm nào yếu nhất và vì sao.
