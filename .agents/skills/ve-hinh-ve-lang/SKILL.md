---
name: ve-hinh-ve-lang
description: Vẽ, sửa hoặc soát hình pixel (cây, nhà, người, vật nuôi, nền đất, món hàng) cho game Về Làng. Dùng mỗi khi tạo hay đổi tệp PNG trong game/art.
---
# Vẽ hình cho Về Làng

1. Đọc đề bài trong `art_src/de_bai/` nếu có. Đọc `docs/ART_UI_SPEC.md`: mục 1 (quy chuẩn pixel), mục 2 (thứ bắt buộc và thứ cấm vẽ), mục 4 (bảng màu), và mục 3 của `docs/ART_WORKFLOW.md` (danh sách soát).
2. Mở hình đã duyệt gần loại nhất làm mẫu nét: cây thì `cay_go.png`, `cay_go.4.png`; nhà thì `nha_tranh.xong.png`; người thì `nguoi_choi.png`.
3. Chọn cách vẽ:
   - Bằng mã hoặc sửa điểm ảnh: không tốn gì, ưu tiên. `tools/hinh/png.js` đọc và ghi PNG, `tools/hinh/mau.js` có sẵn bảng màu, `tools/hinh/rung.js` là ví dụ vẽ cây.
   - Bằng MCP PixelLab hoặc SpriteAI: trừ lượt của chủ dự án. Chỉ dùng khi đề bài ghi rõ được bao nhiêu lượt. Hết số đó thì dừng và báo.
4. Hình vẽ ra từ MCP phải chỉnh lại: đưa về bảng màu, cắt đúng khung, bỏ điểm nửa trong suốt, viền 1 px.
5. Soát trước khi giao:
   - Đúng tên, đúng kích thước đề bài ghi. Gốc hình là điểm giữa cạnh dưới.
   - Độ trong chỉ 0 hoặc 255. Màu chỉ lấy trong bảng. Hình cây không chạm mép khung.
   - Phóng to 6 lần trên nền cỏ `#9CBC50`, đặt cạnh hình mẫu rồi nhìn. Lạc nét thì vẽ lại.
   - Chạy `dotnet test tests/VeLang.Tests --filter ArtTests`.
6. Chỉ sửa tệp trong đề bài. Không sửa mã C#, JSON. Không chạy `node tools/hinh/ve.js --ghi-de`, vì lệnh đó ghi đè hình đã sửa tay.
7. Khi giao, liệt kê từng tệp, cách vẽ, số lượt đã dùng, và hình nào còn chưa ưng.
