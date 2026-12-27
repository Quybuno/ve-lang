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
// Công cụ trên tay: khung 24 × 24, tay cầm ở giữa. Hai cột: giơ lên, bổ xuống. Bốn hàng như hình người: quay xuống, lên, trái, phải.
const HAND = 12, WAYS = [[[0.25, -1], [0.15, 1]], [[0.35, -1], [0.15, -0.8]], null, [[0.55, -1], [0.85, 0.55]]];
const tool = draw => { const s = new P(48, 96); WAYS.forEach((pair, r) => pair?.forEach(([a, b], c) => {
  const n = Math.hypot(a, b), u = [a / n, b / n], v = r === 3 ? [-u[1], u[0]] : [Math.abs(u[1]), u[0]], f = new P(24, 24);   // u dọc cán, v về phía lưỡi
  const dot = (along, side, color) => f.set(Math.round(HAND + u[0] * along + v[0] * side), Math.round(HAND + u[1] * along + v[1] * side), color);
  const bar = (a0, a1, s0, s1, color) => { for (let i = a0; i <= a1; i += 0.25) for (let j = s0; j <= s1; j += 0.25) dot(i, j, color); };
  draw({ f, bar, dot, hit: c === 1, row: r }); const g = outline(f); s.put(g, c * 24, r * 24); if (r === 3) s.put(g.flip(), c * 24 - 1, 2 * 24); })); return s; };
const handle = (t, to, from = -2) => t.bar(from, to, 0, 0, M.go[4]);
// Đồ bưng trước ngực thì luôn đứng thẳng, bổ xuống là nghiêng đổ ra.
const held = (rows, colors, spill) => tool(({ f, hit, row }) => { const p = from(rows, colors), x = row === 3 ? 13 : 7 - (p.w >> 1), y = 11 + (hit ? 2 : 0); f.put(p, x, y);   // tay vẽ lệch 5 px sang phải, nên đồ bưng lùi lại cho giữa ngực
  if (hit && spill && row !== 1) for (const [a, b] of [[1, 1], [3, 3], [5, 1], [7, 4]]) f.set(Math.min(22, x + a), y + p.h + b, spill); });
module.exports = { from, outline, levels, sheet, seedBag, tool, handle, held };
