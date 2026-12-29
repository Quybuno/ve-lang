// Hàng rào tre dọc (16 × 52): nền 1 × 3 ô, 4 px trên cùng đua lên, góc nhìn 3/4 thấy đầu cọc xếp theo chiều sâu.
// Chạy: node tools/hinh/hang_rao_doc.js, rồi mở Godot để nhập hình. Chỉ ghi đúng game/art/hang_rao_tre_doc.xong.png.
const P = require('./png.js'), M = require('./mau.js'), { from } = require('./khung.js'), path = require('path');
const O = M.vien[0], T = M.treKho, K = { 0: T[0], 1: T[1], 2: T[2], 3: T[3], 4: T[4], 5: T[5] };

// Đầu cọc tre cắt rỗng ruột nhìn chếch 3/4 (hai kiểu hơi khác nhau để cọc có nét chẻ tay).
const capA = from(['.####.', '#5104#', '#5442#'], K);
const capB = from(['.####.', '#5003#', '#5432#'], K);
// Đốt tre ngang thân cọc, dịu như hình rào ngang.
const node = from(['2111'], K);
// Nút lạt buộc vắt qua hai thanh nẹp và thân cọc, có mối xoắn lệch một bên (luân phiên phải / trái).
const latRight = from([
  '........#.',
  '545432232#',
  '312121011#',
  '2.2110.1#.',
], K);
const latLeft = from([
  '.#........',
  '#454534223',
  '#231221101',
  '.#2.2110.1',
], K);

const p = new P(16, 52);
// Hai thanh tre nẹp chạy dọc hai bên (trái đón sáng, phải khuất bóng), chốt đốt theo chu kỳ 24 px để nối trên dưới không lộ vết.
const railJoints = new Set([2, 15, 26, 39, 50]);
const railHi = new Set([3, 16, 27, 40]);
for (let y = 2; y <= 50; y++) {
  const joint = railJoints.has(y), hi = railHi.has(y);
  p.set(3, y, O).set(4, y, joint ? O : hi ? T[5] : T[4]);
  p.set(11, y, joint ? O : hi ? T[3] : T[2]).set(12, y, O);
}

// Bốn cọc tre xếp từ trên xuống, cao thấp so le 1 px như hình ngang; cọc dưới che chân cọc trên.
const tops = [0, 13, 24, 37];
for (let i = 0; i < tops.length; i++) {
  const yt = tops[i], yb = i === 3 ? 51 : tops[i + 1] + 2;
  // Thân cọc rộng 6 px (x = 5..10), cùng bề dày và dải sáng với hang_rao_tre.xong.png.
  p.rect(5, yt + 1, 6, yb - yt, O)
    .rect(6, yt + 1, 1, yb - yt - 1, T[5])
    .rect(7, yt + 1, 2, yb - yt - 1, T[3])
    .rect(9, yt + 1, 1, yb - yt - 1, T[2]);
  // Đầu cọc rỗng ruột.
  p.put(i % 2 === 0 ? capA : capB, 5, yt);
  // Đốt tre trên các thân dài (đốt ở y = 48 của cọc cuối hiện khi đứng lẻ và bị đầu cọc đoạn dưới che kín khi nối).
  if (i % 2 === 0) p.put(node, 6, yt + 10);
  else if (i === 3) p.put(node, 6, 48);
  // Nút lạt buộc kẹp nẹp tre vào cọc, mối xoắn luân phiên phải / trái.
  p.put(i % 2 === 0 ? latRight : latLeft, i % 2 === 0 ? 4 : 2, yt + 4);
}

p.save(path.join(__dirname, '../../game/art/hang_rao_tre_doc.xong.png'));
