# Đề bài: quăng câu, cá cắn, giật cần như thật

Người làm: Antigravity. Người soát: Claude Code, quay lại trong game thật rồi xem từng hình.

Người chơi thấy câu cá "đơ": cần câu là một hình đứng yên, giật cần thì cần và phao biến mất ngay, cá hiện luôn trên đầu. Cần làm cho lúc giật cần có sức nặng: cần cong, dây căng, cá vùng vẫy rồi bay khỏi nước về tay.

**Chỉ là chuyện nhìn. Không đổi luật câu cá, không sửa gì trong `src/` và `tests/`.** Lõi trao cá ngay khi bấm; phần hiển thị kể lại chuyện đó trong một giây.

## Được sửa

| Tệp | Sửa gì |
|---|---|
| `game/scripts/FishingMotion.cs` | Tệp mới, chứa toàn bộ chuyển động và cách vẽ. Đọc `WorkMotion.cs` để lấy cách làm |
| `game/scripts/StandingView.cs` | Chỉ `AddFishingLine`, `RodTip` (chuyển sang tệp mới), hai chỗ gọi nó, và thêm tham số `Vector2 lean = default` cho `AddPerson` |
| `game/scripts/Main.cs` | Tạo `FishingMotion`, gọi `OnStepped`, `OnEvents` cạnh `_motion` |
| `game/scripts/Hud.cs` | Nhãn hàng trên tay (`_hand`) chờ cá về tới tay mới hiện số mới |

Luồng khác đang sửa phần đi lại và camera, nên đừng đụng `PlayerView.cs` và đừng dọn dẹp chỗ không liên quan. Không cài gói, không vẽ PNG mới, không dùng PixelLab hay SpriteAI, không commit.

## Dữ liệu lấy từ đâu

- `TrangThaiNguoiChoi.CauCa` (null khi không câu): `O` là ô nước, `Cho` là số bước còn lại tới lúc phao chìm, từ 0 trở xuống là cá đang cắn. 60 bước một giây.
- Sự kiện: `LineCast(Tile)` vừa thả, `FishBit(Tile)` phao vừa chìm, `FishCaught(ItemId, Tile)` được cá. Của người chơi máy thì bọc trong `CompanionDid` (xem `WorkMotion.OnEvents`), mã người ở trong đó. Giữ chuyển động riêng cho từng người theo id, chỉ vẽ người ở vùng đang hiện.
- `LineCast` có ba trường hợp, phân biệt bằng `CauCa` nhìn thấy ở bước trước: null là thả mới; `Cho > 0` là người chơi giật sớm; `Cho <= 0` là để lỡ, cá đi mất, lõi tự thả lại.
- `CauCa` thành null mà không có `FishCaught` là người chơi bỏ đi: thu câu, không diễn gì.
- Thời gian đếm bằng bước của lõi cộng phần lẻ `part` (`StandingView.ShowAt`), để mượt ở 144 hình một giây và dừng khi game dừng. Không dùng `delta`, Tween hay đồng hồ máy.

## Diễn biến

Cần câu là một đoạn tre cong được, có độ cong đổi liên tục. Mọi pha dùng chung một cách vẽ, không nhảy hình khi đổi pha. Pha sau bắt đầu đúng từ chỗ pha trước dừng.

| Pha | Giây | Cần câu | Dây, phao | Người |
|---|---|---|---|---|
| Quăng | 0 tới 0.15 | ngả ra sau vai | dây ngắn đung đưa ở đầu cần | ngả ra sau 1 px |
| | 0.15 tới 0.27 | vụt tới trước, ngọn cần trễ lại rồi bật quá đà | phao rời đầu cần | nhào tới 1 px |
| | 0.27 tới 0.5 | rung tắt dần về tư thế chờ | phao bay vòng cung xuống nước, chạm nước có tóe nước và một vòng loang | về chỗ |
| Chờ | | gần thẳng, ngọn hơi trĩu, thở rất nhẹ | dây chùng thành đường võng; phao nhấp nhô | đứng yên |
| Rỉa mồi | 1.2 giây cuối trước khi chìm | ngọn cần gật nhẹ theo | phao giật giật hai ba cái, mỗi cái nhún 1 px và một vòng loang nhỏ, **không chìm hẳn** | |
| Cắn | tới khi bấm | ngọn cần bị kéo gập xuống phía phao, rung | dây căng thẳng; phao chìm mất, chỗ đó loang nước liên tục | nhích tới 1 px |
| Giật | 0 tới 0.1 | hất ngược lên, thân cần cong mạnh như cánh cung vì cá ghì, ngọn vẫn chỉ về nước | dây căng, tóe nước mạnh | ngả ra sau 2 px |
| Ghì | 0.1 tới 0.45 | cong sâu, rung, nhả ra một chút rồi kéo lại | đầu dây dưới nước chạy qua lại 3 tới 4 px, nước sủi bọt | rung nhẹ 1 px, vẫn ngả sau |
| Nhấc | 0.45 tới 0.85 | bật thẳng lại, quá đà, rung tắt dần | cá (hình `mon.<ItemId>.png`) vọt khỏi nước, bay vòng cung về tay, vẫn dính dây, quẫy qua lại, nhỏ vài giọt nước; mặt nước loang vòng lớn | trở về, nhún 1 px khi cá tới tay |
| Xong | 0.85 tới 1.0 | cần hạ xuống rồi thôi | | |

- **Giật sớm:** cần hất lên nhẹ, không cong nặng, phao bay khỏi nước không có cá, trong 0.25 giây, rồi quăng lại.
- **Để lỡ:** phao nổi bật lên, ngọn cần nảy lại vì hết nặng, 0.25 giây, rồi quăng lại như trên.
- **Bấm E thả tiếp khi cá còn đang bay:** cá vào tay ngay, bắt đầu quăng luôn. Người chơi đi khi cá còn bay cũng vậy: kết thúc ngay, không để cần lơ lửng theo người.
- Cá còn đang bay thì chưa vẽ trên đầu người. Tay đã có cá từ trước thì vẫn vẽ cá cũ, chỉ nhãn số chờ. Không nơi nào được có hai con cho một lần câu.
- Nhanh ở đầu, chậm ở cuối (ease out) cho hất cần và bật lại; lực căng phải thấy được: cong nhiều nhất ở lúc giật và ghì.

## Cách vẽ

- Tay cầm ở `HandOf(facing)`, cần dài bằng hình hiện tại (từ tay tới `RodTip`). Hướng xuống cần đang rất ngắn vì nhìn từ trước; cho dài khoảng 12 px, chếch sang bên, để thấy được độ cong và không che mặt.
- Bốn hướng đều phải đúng. Quay lưng thì người che khúc cần gần tay. Quay trái là lật của quay phải.
- Cần vẽ bằng các chấm 1 px đặt ở tọa độ nguyên, chấm nối liền không hở, gốc dày 2 px, ngọn 1 px, không khử răng cưa. Màu tre khô `#A67B3C` ở gốc, `#E9C87C` ở ngọn, viền `#2A1A12` một phía dưới. Dây giữ kiểu hiện tại: trắng, mờ 0.6, dày 0.5, nhưng thành đường nhiều khúc để võng được.
- Giọt nước, bọt, vòng loang: chấm và vòng bẹt nằm ngang (cao bằng nửa rộng), màu `#B0D6D8`, `#E6F5EC`. Vài giọt, đừng rắc nhiều.
- Phao vẫn nằm trong ô `O`, dời ra xa người chừng 3 px so với tâm ô cho đỡ sát chân. Hình là `phao.png` như cũ, chưa có hình thì vẽ ô màu như mã cũ đang làm.
- Vị trí ngẫu nhiên (giọt nước, rung) tính từ số bước và mã người, không dùng `Random`, để hình nào vẽ lại cũng như cũ.
- Không cấp phát nhiều mỗi khung hình: có 20 người chơi máy cùng câu.

## Kiểu mã

Theo tệp bên cạnh: C# 14, chú thích tiếng Việt ngắn nói vì sao, tên tiếng Anh, số đặt thành hằng có tên ở đầu lớp, mỗi pha một hàm nhỏ. Không để lại mã thừa, mã gỡ lỗi.

## Xong khi

- `dotnet build game/VeLang.csproj` không lỗi, không cảnh báo.
- `dotnet test tests/VeLang.Tests --filter "LayerTests|ArtTests|FishingTests|SoundTests"` qua hết.
- `git status` chỉ thấy bốn tệp ở bảng trên.
- Đọc lại mã một lượt, tự trả lời: mỗi pha nối vào pha sau có nhảy không, bốn hướng có đúng không, bỏ đi giữa chừng có sót gì không.
