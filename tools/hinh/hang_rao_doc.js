// Hàng rào tre dọc (16 × 52): nền 1 × 3 ô, 4 px trên cùng đua lên. Cọc cùng cỡ và chất vẽ với hàng rào ngang,
// xếp theo chiều sâu; giữa hai cọc hở ra thanh nẹp và nền đất, để nhìn là rào chứ không thành cột hay thang.
// Antigravity phác, Claude chỉnh. Chạy: node tools/hinh/hang_rao_doc.js, rồi mở Godot để nhập hình.
const P = require('./png.js'), M = require('./mau.js'), path = require('path');
const O = M.vien[0], T = M.treKho;

const p = new P(16, 52);
// Thanh nẹp chạy suốt ở giữa, hẹp hơn cọc; chạm cả hai mép để hai đoạn trên dưới nối liền.
p.rect(6, 0, 4, 52, O).rect(7, 0, 1, 52, T[4]).rect(8, 0, 1, 52, T[2]);
// Ba cọc, mỗi ô một cọc, cao thấp so le 1 px như hàng ngang; thân cao hơn bề ngang để ra cọc, không ra mắt xích.
for (let i = 0; i < 3; i++) {
  const top = i === 1 ? 2 : 1, y = i * 16 + top, h = 15 - top;   // chân cọc ở cùng một độ cao trong ô
  p.rect(5, y, 6, h, O)
    .rect(6, y + 1, 4, h - 2, T[3]).rect(6, y + 1, 1, h - 2, T[5]).rect(9, y + 1, 1, h - 2, T[2])
    .rect(6, y + 7, 4, 1, T[1]);   // đốt tre, cũng là chỗ lạt buộc như hàng ngang
}

p.save(path.join(__dirname, '../../game/art/hang_rao_tre_doc.xong.png'));
