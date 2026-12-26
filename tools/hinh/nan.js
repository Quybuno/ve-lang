// Đưa hình gốc của công cụ vẽ về đúng bảng màu, viền và cách xếp của game.
const P = require('./png.js'), M = require('./mau.js'), fs = require('fs'), O = M.vien[0], out = __dirname + '/../../game/art/';
const rgb = c => [1, 3, 5].map(i => parseInt(c.slice(i, i + 2), 16));
const lab = c => { let [r, g, b] = rgb(c).map(v => { v /= 255; return v > .04045 ? ((v + .055) / 1.055) ** 2.4 : v / 12.92; }); const f = t => t > .008856 ? Math.cbrt(t) : 7.787 * t + 16 / 116; const x = f((.4124 * r + .3576 * g + .1805 * b) / .9505), y = f(.2126 * r + .7152 * g + .0722 * b), z = f((.0193 * r + .1192 * g + .9505 * b) / 1.089); return [116 * y - 16, 500 * (x - y), 200 * (y - z)]; };
const near = (c, list) => { const a = lab(c); let best = list[0], d = 1e9; for (const k of list) { const b = lab(k), e = (a[0] - b[0]) ** 2 + (a[1] - b[1]) ** 2 + (a[2] - b[2]) ** 2; if (e < d) { d = e; best = k; } } return best; };
const map = (p, f) => { const o = new P(p.w, p.h); for (let y = 0; y < p.h; y++) for (let x = 0; x < p.w; x++) { const c = p.get(x, y); if (c) o.set(x, y, f(c, x, y)); } return o; };
const outer = (p, x, y) => [[1, 0], [-1, 0], [0, 1], [0, -1]].some(([a, b]) => !p.get(x + a, y + b));
module.exports = { near, map, outer, lab };
if (require.main !== module) return;
// Nhà: mái chỉ dùng dải tranh, thân nhà dùng vách, gỗ, tre khô.
{ const p = P.load('goc/nha_1.png'), body = [O, ...M.vach, ...M.go, ...M.goToi, ...M.treKho.slice(0, 5)]; map(p, (c, x, y) => outer(p, x, y) ? O : near(c, y < 36 || y < 39 && (x < 8 || x > 71) ? [O, ...M.tranh] : body)).save(out + 'nha_tranh.xong.png'); }
// Cây: viền tán là bậc tối nhất của lá, viền thân là viền chung; hạ xuống cho chạm đáy hình.
{ const p = P.load('goc/cay_1.png'), b = p.box(), q = new P(p.w, p.h).put(p, 0, p.h - b.y - b.h), leaf = c => { const [, a] = lab(c); return a < -8; }; map(q, (c, x, y) => leaf(c) ? outer(q, x, y) ? M.la[0] : near(c, M.la) : outer(q, x, y) ? O : near(c, M.go)).save(out + 'cay_go.png'); }
// Nền: tách cỏ và đất theo sắc, rồi xếp bậc theo độ sáng so với màu chính.
{ const p = P.load('goc/nen_1.png'), meta = JSON.parse(fs.readFileSync('goc/nen_1.json')).tileset_data.tiles, isGrass = c => { const [r, , b] = rgb(c); return b < r * .52; };
  const main = f => { const n = {}; for (const [c, k] of p.colors()) if (isGrass(c) === f) { const l = Math.round(lab(c)[0]); n[l] = (n[l] || 0) + k; } return +Object.entries(n).sort((a, b) => b[1] - a[1])[0][0]; };
  const g = main(true), d = main(false); console.log('độ sáng chính: cỏ', g, 'đất', d);
  const q = map(p, c => { const l = lab(c)[0]; if (isGrass(c)) return M.co[l - g < -2 ? 2 : l - g > 2 ? 4 : 3]; return M.dat[l - d < -11 ? 1 : l - d < -4 ? 2 : 3]; });
  const sheet = new P(64, 64); for (const t of meta) { const k = t.corners, b = t.bounding_box, on = v => v === 'lower' ? 1 : 0, n = 8 * on(k.NW) + 4 * on(k.NE) + 2 * on(k.SW) + on(k.SE); sheet.put(q, n % 4 * 16, (n >> 2) * 16, b.x, b.y, 16, 16); if (n === 0) q.crop(b.x, b.y, 16, 16).save(out + 'co.png'); } sheet.save(out + 'duong_dat.png'); }
