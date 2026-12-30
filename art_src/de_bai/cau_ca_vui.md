# Đề bài: câu cá có cảm giác như game câu cá vui (bóng cá, dấu "!", giằng co, khoe cá)

Người làm: Antigravity. Người soát: Claude Code, quay lại trong game thật.
Đọc trước: `art_src/de_bai/giat_can_cau.md`, `game/scripts/FishingMotion.cs`, `.agents/skills/ve-hinh-ve-lang`, `docs/ART_UI_SPEC.md` mục 1, 2, 4.

Người chơi muốn câu cá vui như Play Together: nhìn thấy cá bơi tới, giật mình khi cá cắn, giằng co, rồi khoe con cá vừa câu. **Học cách làm, không chép hình hay chữ của game khác.**

**Chỉ là chuyện nhìn. Luật câu, giờ chờ, cửa sổ 1 giây và tỉ lệ cá giữ nguyên; không sửa gì trong `src/` và `game/data/`.**

## Được sửa
- `game/scripts/FishingMotion.cs` và tệp mới `game/scripts/FishShadow.cs`, `game/scripts/FishShowcase.cs`.
- `game/scripts/Main.cs`, `game/scripts/Hud.cs`, `game/scripts/StandingView.cs`, `game/scripts/WorldView.cs` chỉ đúng chỗ cần nối vào (luồng khác đang sửa dev, đừng dọn dẹp chỗ không liên quan).
- `tests/VeLang.Tests/ArtTests.cs`: chỉ thêm luật tên hình `khoe.<mon>` (48 × 32).
- Hình mới `game/art/khoe.<mon>.png` (cùng `.import` do Godot tạo) và `tools/hinh/khoe_ca.js` nếu vẽ bằng mã.

## 1. Bóng cá dưới nước (vẽ bằng mã, không cần PNG)
- Bóng sẫm, mờ, hình cá nhìn từ trên, đuôi quẫy theo nhịp; nằm dưới phao, dưới cả vòng loang, chỉ trên ô nước (đừng để bơi lên bờ).
- Cỡ theo loài đang cắn (`CauCa.Mon`, độ hiếm lấy từ `data.Ca` cùng `Mon`, `HeSo` thấp là hiếm và to): 3 cỡ, chừng 7, 11, 15 px dài. `tom` và `luon` dáng riêng (nhỏ cong; dài uốn lượn).
- Sau khi phao chạm nước, bóng hiện ra từ xa, bơi vòng lại gần dần. Trong 1.2 giây rỉa mồi: mỗi cái nhún phao (`NibbleAt`) là một lần cá chạm mõm vào phao rồi lùi. Cá cắn: lao tới, phao chìm. Lúc ghì: quẫy mạnh, đổi hướng theo đầu dây, nước sủi. Giật sớm hoặc để lỡ: cá vút đi và tan.
- Người chơi máy câu cũng có bóng cá.

## 2. Dấu "!" khi cá cắn
- Hình "!" pixel to trên đầu người câu (vàng viền đậm `#2A1A12`), bật ra nảy to rồi co lại, nhấp nháy nhẹ tới khi giật hoặc lỡ. Không che mặt người, không đè nhãn tên.
- Cả người hơi giật mình 1 px lên lúc hiện.

## 3. Giằng co
- Dây đổi màu theo lực căng: trắng mờ, rồi vàng, rồi cam đỏ khi căng nhất; rung.
- Thời gian ghì theo cỡ cá: nhỏ 0.5 giây, vừa 0.8, to 1.2. Các pha sau (nhấc, xong) dời theo đúng khoảng đó, không nhảy hình. Không thêm thanh lực hay nút bấm nào, vì người chơi không phải làm gì thêm.
- Cá to thì tóe nước nhiều hơn.

## 4. Khoe cá (chỉ người chơi)
- Khi cá về tới tay: một tấm khoe phía trên đầu, khoảng 1.6 giây: tia sáng quay chậm phía sau, hình cá to `khoe.<mon>.png` phóng đúng bằng tỉ lệ camera (điểm ảnh to đều, Nearest), tên cá (`display.Chu["mon.<mon>"]`), 1 tới 3 ngôi sao theo độ hiếm (cùng cỡ ở mục 1). Màu tia theo độ hiếm. Nảy ra có đà, mờ dần khi tắt.
- Không chặn thao tác. Đi, bấm E thả tiếp hay làm việc khác thì tắt ngay. Trong lúc khoe, đừng hiện thêm nhãn số cá trùng lên tấm khoe. Không chồng lên HUD; ở sát mép màn hình thì đẩy vào trong.
- Không bịa thông số (cân nặng, chiều dài), không chữ "kỷ lục" hay "mới".

## 5. Mười ba hình cá khoe (48 × 32, nền trong suốt)
`ca_ro` cá rô đồng, `ca_diec` cá diếc, `ca_chep` cá chép (vảy vàng đỏ, có râu), `ca_tre` cá trê (râu dài), `ca_me` cá mè (đầu to), `tom` tôm đồng, `ca_qua` cá quả/lóc (thân dài, đốm), `ca_bong` cá bống, `luon` lươn (cuộn chữ S), `ca_chach` cá chạch (sọc, râu ngắn), `ca_troi` cá trôi, `ca_ngao` cá ngão (mình bạc dẹt, miệng hếch), `ca_chien` cá chiên (da sần, vàng xám).
- Vẽ cho **đẹp nhất, ít đại trà nhất**: mỗi loài nhận ra ngay, có khối sáng tối 3 tới 4 bậc, bụng sáng, vây, mắt có đốm sáng, tư thế hơi cong đang quẫy; không phải một thân cá tô lại màu.
- Được dùng khả năng vẽ ảnh của bạn hoặc PixelLab làm phác (tối đa 8 lượt PixelLab, báo số đã dùng), rồi **phải chỉnh lại thành pixel thật**: khung đúng 48 × 32, không điểm nửa trong suốt, viền 1 px `#2A1A12`, ít màu, ánh sáng trên trái. Không chấp nhận ảnh thu nhỏ còn nhòe.
- Gốc hình giữa khung.

## Kiểu mã
C# 14, chú thích tiếng Việt ngắn, tên tiếng Anh, số đặt thành hằng. Thời gian đếm bằng bước lõi cộng `part` như `FishingMotion`, không `delta`/Tween/`Random`. Không cấp phát mỗi khung hình nhiều: có 20 người chơi máy.

## Xong khi
- `dotnet build game/VeLang.csproj` không lỗi không cảnh báo.
- `dotnet test tests/VeLang.Tests --filter "LayerTests|ArtTests|FishingTests|SoundTests"` qua.
- Tự nhìn 13 hình phóng ×6 trên nền `#9CBC50`, hình nào na ná nhau thì vẽ lại.

## 6. Hụt cá to (chỉ hiệu ứng, luật giữ nguyên)
- Game đã có hụt: giật sớm, hoặc để quá 1 giây. Khi con vừa hụt là cỡ to (hoặc vừa, làm nhẹ hơn), đọc `Mon` của `CauCa` trước đó: cá to quẫy vọt nửa thân khỏi mặt nước, đập đuôi tóe nước lớn, lặn rồi bóng vút đi và tan; dây chùng quất ngược, cần bật thẳng rồi rung; người ngả ra sau 2 px rồi chùng xuống; chữ "Sổng mất!" trên đầu khoảng 1 giây (khóa mới `tin.song_ca` trong game/data/chu/vi.json, được phép thêm đúng khóa này), chỉ cho người chơi.
- Cá nhỏ giữ như cũ. Không chặn thao tác, quăng lại ngay.
