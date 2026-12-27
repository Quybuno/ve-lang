// Đồ dùng chung cho các tệp vẽ hình bằng mã (moc3.js, moc4.js).
const P = require('./png.js'), M = require('./mau.js'), path = require('path'), O = M.vien[0];

// Vẽ từ chữ: mỗi ký tự một điểm ảnh, dấu chấm là trống.
const from = (rows, colors) => { const p = new P(Math.max(...rows.map(r => r.length)), rows.length); rows.forEach((r, y) => [...r].forEach((c, x) => { if (c !== '.') p.set(x, y, c === '#' ? O : colors[c]); })); return p; };
// Viền 1 px quanh mọi thứ đã vẽ.
const outline = p => { const o = new P(p.w, p.h).put(p, 0, 0); for (let y = 0; y < p.h; y++) for (let x = 0; x < p.w; x++) if (!p.get(x, y) && [[1, 0], [-1, 0], [0, 1], [0, -1]].some(([a, b]) => p.get(x + a, y + b))) o.set(x, y, O); return o; };
// Bốn mức của đống hàng cạnh nhau: mỗi mức là danh sách góc trên trái của từng con, vẽ từ sau ra trước.
const levels = (one, places) => { const s = new P(64, 16); places.forEach((list, i) => list.forEach(([x, y]) => s.put(one, i * 16 + x, y))); return s; };
// Cây ngoài ruộng: mỗi hình một khung 16 px, lá viền bằng bậc tối của dải lá như các cây khác.
const sheet = (columns, h, draw) => { const s = new P(columns * 16, h); for (let c = 0; c < columns; c++) { const f = new P(16, h); draw(c, f); s.put(f, c * 16, 0); } return s; };
// Túi hạt: dùng lại túi hạt đậu, đổi màu miếng vải dán và hạt.
const seedBag = (patch, seed) => {
  const p = P.load(path.join(__dirname, '../../game/art/mon.hat_dau_nanh.png')), green = ['#96C480', '#639A64'];
  for (let y = 0; y < p.h; y++) for (let x = 0; x < p.w; x++) { const i = green.indexOf(p.get(x, y)); if (i >= 0) p.set(x, y, [patch, seed][i]); }
  return p;
};
module.exports = { from, outline, levels, sheet, seedBag };
