# Đề bài: thêm rừng và suối vào Đồi tre, Bãi sông

Sửa mảng `nen` của `game/data/ban_do/doi_tre.json` và `game/data/ban_do/bai_song.json`. Không đổi khóa nào khác, không đổi số hàng, số cột.

**Luật cứng** (bản lưu của người chơi đang dùng hai bản đồ này):
- Chỉ được thay ô `.` bằng ký hiệu mới, và ô `,` bằng `H` hoặc `+` ở chỗ đường cắt suối. Mọi ô khác giữ nguyên.
- Mọi ô đi được phải còn nối liền với nhau, nhất là các ô ở `loi_vao`, `loi_di`, `diem_nghi`, `ben_do`, các ô `toi` của vùng khác trỏ tới, và mọi cây, tre, đá phải còn ít nhất một ô kề đi tới được.

Ký hiệu mới: `u` suối (không đi được), `H` cầu tre trên suối, `+` đá lội trên suối, `f` nền rừng (đi được), `T` cây gỗ, `r` cỏ tranh, `L` cây cổ thụ (hình rộng 6 ô, cách nhau từ 6 ô), `G` cây gạo (như L), `C` bụi chuối.

- **Đồi tre**: một con suối rộng 1 tới 2 ô uốn lượn từ khu đá phía đông bắc xuống phía tây nam, không thẳng hàng; cầu tre ở chỗ cắt đường, thêm một chỗ đá lội. Hai mảng rừng rậm nền `f`, cây dày từng đám và có trảng trống; 2 cây `L`.
- **Bãi sông**: suối rộng 1 ô từ mép trên chảy ra sông, cắt hàng cát ở cột không có `o`, `s`; có một chỗ đá lội. Rừng thưa ở góc trên trái và trên phải, 3 tới 5 `C` gần nước, 1 cây `G`.
- Không rải đều: cây tụ thành đám to nhỏ khác nhau, giữa các đám để trống. Còn ít nhất 40 % ô trống.

Kiểm: `dotnet test tests/VeLang.Tests --filter "FullyQualifiedName~DataTests|FullyQualifiedName~GameContentTests|FullyQualifiedName~LevelFive|FullyQualifiedName~RegionTests|FullyQualifiedName~TradeTests"` phải qua hết. Không sửa kiểm thử.
