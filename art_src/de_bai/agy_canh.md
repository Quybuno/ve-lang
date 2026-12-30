# Rà và vẽ lại hình đại trà

Tự dựng bảng ảnh (phóng x4, nền cỏ) mọi hình cảnh vật trong `game/art/` rồi NHÌN, chấm điểm từng hình, chọn những hình trông đại trà, máy móc, đầy chấm nhiễu nhất và vẽ lại đè lên, giữ nguyên tên và kích thước. Ưu tiên thứ người chơi thấy nhiều nhất: cây cối (`cay_*`), bụi, đá, cỏ, hoa dại (`canh.*`), đồ vật trong làng, rồi công trình nhỏ.

Vẽ xong hình nào ghi ngay, làm lần lượt hết hình này tới hình khác cho tới khi không còn thời gian, càng nhiều càng tốt nhưng mỗi hình phải tốt hơn hẳn bản cũ; không chắc hơn thì giữ bản cũ.

KHÔNG đụng: `bui_tre*`, `luy_tre*` (tiến trình khác đang vẽ), hình người, `khoe.*`, `mon.*` cá, mọi hình liên quan tới cá trê, cá trắm, Phố chợ.

Trước khi giao chạy `dotnet test tests/VeLang.Tests --filter ArtTests` (dotnet.exe 64-bit trong `C:\Program Files\dotnet`). Ghi danh sách hình đã đổi vào `art_src/soat/da_ve_lai.md`. Chú ý: hình có biến thể theo mùa (`.xuan`, ...) hoặc nhiều dáng (`.2`, `.3`) thì sửa đồng bộ; game tự đổi 12 màu cỏ lá mùa xuân sang màu mùa khác.
