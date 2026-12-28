# Đề bài: dáng đi xuống và đi lên mềm hơn

Người làm: Antigravity. Người soát: Claude Code, xem trong game thật.

**Chỉ được sửa một tệp: `tools/hinh/dang_di_doc.js`.** Các tệp `game/art/*.di.png` do lệnh dưới tạo ra, không vẽ tay. Không đụng tệp nào khác, không dùng PixelLab hay SpriteAI, không cài gói, không commit.

```
node tools/hinh/dang_di.js                     tạo lại hình của 28 người
node tools/hinh/soat_dang_di.js xem_thu.png    soát lỗi và ghi tờ xem thử, soát xong thì xóa xem_thu.png
```

## Đang ra sao

Đi ngang đã có tám hình, gối gập, tay vung, người nhún (hàm `side` trong `tools/hinh/dang_di.js`, đọc để lấy cách làm). Đi xuống và đi lên vẫn chỉ có bốn hình, hai hình trong đó là dáng đứng, tay và thân cứng đờ. `dang_di_doc.js` hiện chỉ lặp lại bốn hình ấy.

## Cần làm

Viết lại hàm `module.exports = (frames, build, back)` để trả về mảng tám hình `P` cỡ 24 × 32, dựng từ `frames[0]` là hình đứng yên. `back` đúng là quay lưng (đi lên). `build.neck` là hàng cuối của đầu, `build.hip[1]` là hàng đầu của quần, `build.short` là số hàng chân ngắn đi của người thấp, `build.above` là màu nằm trên tay như râu, khăn, tóc xõa. Số đo lấy từ hình nhìn nghiêng nên có thể lệch một hàng, xem hình mà chỉnh.

Tám pha một vòng. Bên A là bên trái màn hình, bên B là bên phải; pha k + 4 là pha k đổi bên.

| Pha | Thân | Chân A | Chân B | Tay A | Tay B |
|---|---|---|---|---|---|
| 0 | đứng cao 0 | bước tới gần người xem: bàn chân ở hàng cuối, ống quần dài đủ | ở phía xa: bàn chân cao hơn 2 hàng, ống quần ngắn lại | ra sau: ngắn đi 1 hàng | ra trước: dài thêm 1 hàng, vào trong 1 cột |
| 1 | hạ 1 | trụ, bàn chân hàng cuối | nhấc, cao hơn 2 hàng | như pha 0, gần thân hơn | như pha 0, gần thân hơn |
| 2 | cao 0 | trụ | co gối, cao hơn 3 hàng, ống quần ngắn nhất | buông | buông |
| 3 | lên 1 | trụ, duỗi thẳng | đưa tới, cao hơn 1 hàng | bắt đầu ra trước | bắt đầu ra sau |

- Đi lên thì xa gần đổi chỗ: chân bước tới là chân ở xa nên cao hơn, chân sau ở gần người xem nên ở hàng cuối và thấy đế dép.
- Đầu và thân giữ nguyên từng điểm ảnh, chỉ dời theo cột Thân. Không vẽ lại mặt, tóc, nón, khăn, râu. Thân dời thì cổ và hông không được hở.
- Tay sẵn có trong hình đứng phải được tách ra và vẽ lại; không để còn hai lớp tay.
- Hai bàn chân luôn cách nhau, không dính thành một khối. Mỗi hình có ít nhất một bàn chân ở hàng cuối.

## Quy tắc hình

- Chỉ dùng màu đã có trong `<tên>.png` của chính người đó. Viền ngoài 1 điểm màu `#2A1A12`; hình đứng có vài chỗ hở sẵn, đừng hở thêm. Không có điểm nửa trong suốt.
- Người có bóng áo, quần khác nhau, cu Tí mặc quần đùi, cô Mây đội nón, bà Tơ thấp, chú Kha vắt khăn: một hàm phải chạy đúng cho cả 28 người. Lấy màu áo từ hình, đừng ghi cứng theo tên.

## Xong khi

- `soat_dang_di.js` báo "Đạt: 28 người".
- `git status` chỉ thấy `tools/hinh/dang_di_doc.js` và các tệp `game/art/*.di.png` thay đổi.
- Mở tờ xem thử, tự nhìn cả 28 người: tay thấy vung, gối thấy co, không ai mất tay, thủng bụng hay gãy cổ.
