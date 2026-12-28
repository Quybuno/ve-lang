// Hình làng cấp 4 và 5 (Mốc 4, đợt bốn), vẽ hẳn bằng mã: đình, chợ, bếp, nhà ngói ba gian, cầu gỗ, tre, đá, rau rừng, món nấu, sáu người mới.
// Chạy: node tools/hinh/cap5.js, rồi mở Godot để nhập hình. Chỉ ghi những tệp có tên ở dưới, không đụng hình nào khác.
const P = require('./png.js'), M = require('./mau.js'), { from, outline, levels } = require('./khung.js'), path = require('path');
const O = M.vien[0], S = M.stone, G = M.go, D = M.goToi, K = M.treKho, B = M.gach, E = M.dat, R = M.tranh, H = M.laHa, N = M.nuoc, T = M.ngoi, V = M.vua, W = M.voi, file = n => path.join(__dirname, '../../game/art', n + '.png');
const save = (p, n) => p.save(file(n)), art = n => P.load(file(n));

// ---- Đồ chung cho nhà to ----
// Mái: nửa bề rộng ở mỗi hàng, tính từ giữa ra. Mái đình thì hai đầu dưới cong hất lên.
const slope = (top, bottom, high) => y => Math.round(top + (bottom - top) * (y / (high - 1)) ** 1.15);
function tiled(p, cx, y0, high, half) {
  for (let y = 0; y < high; y++) for (let w = half(y), x = -w; x < w; x++) {
    const edge = x < -w + 1 || x >= w - 1, band = Math.floor((high - 1 - y) / 4), row = 3 - (high - 1 - y) % 4, joint = (x + 400 + (band % 2) * 2) % 5 === 0;
    const shade = x > w * 0.72 ? 1 : 0;
    p.set(cx + x, y0 + y, edge ? O : row === 0 ? T[1] : row === 1 ? T[(joint ? 1 : 4) - (joint ? 0 : shade)] : row === 2 ? T[(joint ? 1 : 3) - (joint ? 0 : shade)] : T[joint ? 1 : 2]);
  }
  const w = half(high - 1);
  return p.rect(cx - w, y0 + high, w * 2, 1, O);
}
const ridge = (p, cx, y, half) => p.rect(cx - half - 1, y - 4, half * 2 + 2, 5, O).rect(cx - half, y - 3, half * 2, 1, V[4]).rect(cx - half, y - 2, half * 2, 1, V[3]).rect(cx - half, y - 1, half * 2, 1, V[1]);
const pillar = (p, x, y, h, w = 4) => { p.rect(x, y, w, h, O).rect(x + 1, y, w - 2, h, G[2]).rect(x + 1, y, 1, h, G[4]); return p.rect(x - 1, y + h - 3, w + 2, 3, O).rect(x, y + h - 2, w, 1, S[4]); };
// Khung nhà: cột, xà, kèo và đòn tay.
function rafters(p, cx, y0, high, half) {
  for (let y = 9; y < high - 4; y += 11) { const w = half(y); p.rect(cx - w, y0 + y - 1, w * 2, 3, O).rect(cx - w + 1, y0 + y, w * 2 - 2, 1, K[4]); }
  const low = half(high - 1), many = Math.round(low / 9);
  for (let i = -many; i <= many; i++) for (let y = 0; y < high; y++) { const x = cx + Math.round(i / many * (half(y) - 2)); p.set(x - 1, y0 + y, O).set(x, y0 + y, G[4]).set(x + 1, y0 + y, O); }
  const t = half(0);
  return p.rect(cx - low, y0 + high - 2, low * 2, 4, O).rect(cx - low + 1, y0 + high - 1, low * 2 - 2, 2, G[4]).rect(cx - low + 1, y0 + high, low * 2 - 2, 1, G[3]).rect(cx - t - 1, y0 - 3, t * 2 + 2, 4, O).rect(cx - t, y0 - 2, t * 2, 2, G[4]);
}
const ladder = (p, x, y, h) => { p.rect(x, y, 3, h, O).rect(x + 1, y, 1, h - 1, G[5]).rect(x + 8, y, 3, h, O).rect(x + 9, y, 1, h - 1, G[5]); for (let j = y + 3; j < y + h - 2; j += 6) p.rect(x + 2, j, 7, 3, O).rect(x + 2, j + 1, 7, 1, G[5]); return p; };
// Nền mới san: đất, viền đá hoặc gạch, chân tảng kê cột, cọc và dây giăng.
function plot(w, h, stones, brim = S) {
  const p = new P(w, h).rect(0, 0, w, h, O).rect(1, 1, w - 2, h - 2, brim[3]).rect(1, 1, w - 2, 1, brim[4]).rect(1, h - 3, w - 2, 2, brim[1]);
  for (let x = 8; x < w - 2; x += 9) p.rect(x, 1, 1, 3, brim[1]).rect(x + 3, h - 5, 1, 4, brim[1]);
  for (let y = 8; y < h - 4; y += 7) p.rect(1, y, 3, 1, brim[1]).rect(w - 4, y, 3, 1, brim[1]);
  p.rect(4, 4, w - 8, h - 9, O).rect(5, 5, w - 10, h - 11, E[2]);
  for (let i = 0; i < w * h / 160; i++) p.rect(9 + i * 37 % (w - 26), 8 + i * 13 % (h - 20), 4 + i % 3, 1, E[i % 2 ? 1 : 3]);
  for (const [x, y] of stones) p.rect(x - 3, y - 2, 6, 5, O).rect(x - 2, y - 1, 4, 3, S[3]).rect(x - 2, y - 1, 4, 1, S[5]);
  return p;
}
const spots = (xs, ys) => ys.flatMap(y => xs.map(x => [x, y]));
// Đang lợp: nửa trái đã xong như nhà thật, nửa phải còn trơ khung.
const halfDone = (frame, whole, x, roof) => { const p = new P(frame.w, frame.h).put(frame, 0, 0); for (let y = 0; y < roof; y++) for (let i = 0, end = x - (y >> 2) % 2 * 3; i < frame.w; i++) if (i < end) p.set(i, y, whole.get(i, y)); return p; };
const lattice = (p, x, y, w, h) => { p.rect(x, y, w, h, O).rect(x + 1, y + 1, w - 2, h - 2, D[0]); for (let i = x + 3; i < x + w - 1; i += 3) p.rect(i, y + 1, 1, h - 2, G[3]); return p.rect(x + 1, y + (h >> 1), w - 2, 1, G[3]).rect(x - 1, y + h, w + 2, 1, O); };
const doors = (p, x, y, w, h) => { p.rect(x, y, w, h, O); const n = Math.round((w - 1) / 6); for (let i = 0; i < n; i++) { const a = x + 1 + Math.round(i * (w - 1) / n), b = x + Math.round((i + 1) * (w - 1) / n); p.rect(a, y + 1, b - a, h - 1, G[2]).rect(a, y + 1, 1, h - 1, G[3]).rect(a + 1, y + 3, Math.max(1, b - a - 2), 5, D[1]).rect(a + 1, y + 10, Math.max(1, b - a - 2), 1, D[1]); } return p; };

// ---- Nhà ngói ba gian: tường vôi vàng, cửa bức bàn ở gian giữa, chấn song hai bên ----
{ const CX = 48, HIGH = 32, half = slope(32, 47, HIGH), p = new P(96, 64), body = q => { for (const x of [9, 30, 62, 83]) pillar(q, x, 36, 27); return q; };
  p.rect(9, 36, 78, 27, O).rect(10, 37, 76, 22, W[3]).rect(10, 37, 76, 3, W[1]).rect(10, 40, 76, 1, W[2]).rect(10, 57, 76, 3, W[2]).rect(8, 60, 80, 4, O).rect(9, 61, 78, 2, B[3]).rect(9, 61, 78, 1, B[4]);
  for (let x = 14; x < 86; x += 8) p.rect(x, 61, 1, 2, B[1]);
  lattice(p, 15, 43, 13, 11); lattice(p, 68, 43, 13, 11); doors(p, 34, 40, 28, 20);
  for (const x of [9, 30, 62, 83]) p.rect(x, 36, 4, 25, O).rect(x + 1, 37, 2, 24, G[2]).rect(x + 1, 37, 1, 24, G[4]);
  p.rect(9, 36, 78, 2, D[0]); tiled(p, CX, 5, HIGH - 1, half); ridge(p, CX, 5, 32);
  p.put(from(['.##.', '#yy#', '#xy#', '#xx#', '####'], { y: V[4], x: V[3] }), 14, 1).put(from(['.##.', '#yy#', '#xy#', '#xx#', '####'], { y: V[4], x: V[3] }), 78, 1);
  save(p, 'nha_ngoi_ba_gian.xong');
  const f = new P(96, 64).rect(8, 58, 80, 6, O).rect(9, 59, 78, 4, E[2]).rect(9, 59, 78, 1, E[4]).rect(9, 62, 78, 1, B[2]);
  body(f); rafters(f, CX, 5, HIGH - 1, half); save(f, 'nha_ngoi_ba_gian.khung');
  const m = new P(96, 64).rect(8, 58, 80, 6, O).rect(9, 59, 78, 4, E[2]).rect(9, 59, 78, 1, E[4]).rect(9, 62, 78, 1, B[2]); for (let x = 12; x < 30; x++) for (let y = 40; y < 58; y++) m.set(x, y, y % 4 === 3 || (x + (y >> 2) % 2 * 3) % 7 === 0 ? B[1] : B[3]);
  body(m); rafters(m, CX, 5, HIGH - 1, half); const half2 = halfDone(m, p, 54, 37); ladder(half2, 66, 18, 45); save(half2, 'nha_ngoi_ba_gian.mai');
  save(plot(80, 48, spots([10, 30, 50, 70], [11, 34]), B), 'nha_ngoi_ba_gian.nen'); }

// ---- Đình làng: mái ngói lớn, bốn góc cong, bờ nóc đội mặt trời, hiên cột gỗ trên bệ đá ----
{ const CX = 80, HIGH = 50, base = slope(46, 74, HIGH), TOP = 10, p = new P(160, 96), columns = [15, 38, 61, 95, 118, 141];
  const floor = q => { q.rect(8, 86, 144, 10, O).rect(9, 87, 142, 8, S[3]).rect(9, 87, 142, 1, S[5]).rect(9, 91, 142, 1, S[1]).rect(9, 94, 142, 1, S[1]); for (let x = 20; x < 150; x += 14) q.rect(x, 88, 1, 3, S[1]).rect(x - 7, 92, 1, 2, S[1]);
    return q.rect(64, 87, 32, 9, O).rect(65, 88, 30, 2, S[5]).rect(65, 91, 30, 2, S[4]).rect(65, 94, 30, 2, S[3]).rect(65, 90, 30, 1, S[1]).rect(65, 93, 30, 1, S[1]); };
  const wing = (q, sign) => { for (let i = 0; i < 20; i++) { const up = Math.round((i / 19) ** 2 * 11), x = sign > 0 ? CX + 60 + i : CX - 61 - i, y = TOP + HIGH - up; q.rect(x, y - 3, 1, 4, V[i < 17 ? 3 : 4]).set(x, y - 3, V[5]).set(x, y, V[1]).set(x, y + 1, O).set(x, y - 4, O); } const e = sign > 0 ? CX + 79 : CX - 80; return q.rect(e, TOP + HIGH - 17, 1, 8, O); };
  floor(p).rect(14, 58, 132, 29, D[0]);
  for (const [x, w] of [[19, 19], [42, 19], [99, 19], [122, 19]]) doors(p, x, 63, w, 24);
  p.rect(65, 62, 30, 25, D[0]).rect(72, 78, 16, 2, O).rect(73, 78, 14, 1, T[3]).rect(74, 80, 2, 7, T[1]).rect(84, 80, 2, 7, T[1]).put(from(['..#..', '.#y#.', '#yoy#', '#yyy#', '#####'], { y: M.thoc[3], o: M.thoc[5] }), 77, 73);   // hương án, bát hương
  for (const x of columns) pillar(p, x, 58, 29);
  p.rect(14, 58, 132, 3, O).rect(15, 59, 130, 1, G[3]);
  tiled(p, CX, TOP, HIGH, base); wing(p, 1); wing(p, -1); ridge(p, CX, TOP, 46);
  // Hoành phi và mặt trời trên nóc, hai đầu bờ nóc cuộn lên.
  p.rect(66, 58, 28, 8, O).rect(67, 59, 26, 6, T[1]).rect(67, 59, 26, 1, M.thoc[2]).rect(67, 64, 26, 1, M.thoc[2]); for (const x of [71, 78, 85]) p.rect(x, 60, 4, 4, M.thoc[3]).set(x + 1, 61, T[1]).set(x + 2, 62, T[1]);
  p.put(from(['....#....', '..#.#.#..', '...###...', '#.#yyy#.#', '.##yoy##.', '..#yyy#..', '#yy###yy#', '#########'], { y: M.thoc[3], o: M.thoc[5] }), 76, 0);
  const curl = from(['..###..', '.#yyy#.', '#yy##y#', '#y#..#.', '#yy#...', '.#yy###', '..#yyyy', '...####'], { y: V[4] }); p.put(curl, 32, 0).put(curl.flip(), 121, 0);
  save(p, 'dinh_lang.xong');
  const posts = q => { for (const x of columns) pillar(q, x, 58, 29); return q; }, half = y => base(y);
  const f = rafters(posts(floor(new P(160, 96))), CX, TOP, HIGH, half); save(f, 'dinh_lang.khung');
  const m = wing(halfDone(f, p, 92, 57), -1); ladder(m, 108, 40, 47); m.put(art('mon.ngoi').crop(48, 0, 16, 16), 128, 78); save(m, 'dinh_lang.mai');
  save(plot(144, 80, spots([14, 38, 60, 84, 106, 130], [14, 38, 62])), 'dinh_lang.nen'); }

// ---- Chợ: dãy quán mái tranh dài, thúng mẹt bày trên sân gạch ----
const wide = (p, w) => { const h = p.w >> 1, o = new P(w, p.h), gap = w - p.w; o.put(p, 0, 0, 0, 0, h, p.h); for (let x = 0; x < gap; x += 16) o.put(p, h + x, 0, h - 16, 0, Math.min(16, gap - x), p.h); return o.put(p, h + gap, 0, h, 0, h, p.h); };
const wicker = (a, b, c) => from(['...####...', '.##abab##.', '#abcabcba#', '#bcabcabc#', '##########', '#kKkKkKkK#', '.########.'], { a, b, c, k: K[4], K: K[2] });
const flat = (a, b) => from(['..########..', '.#kababbak#.', '#kbabababak#', '#kkbabbabkk#', '.##kkkkkk##.', '...######...'], { a, b, k: K[4] });
const yard = (p, y, h) => { for (let j = y; j < y + h; j++) for (let x = 8; x < 104; x++) { const row = j >> 2; p.set(x, j, j % 4 === 3 || (x + row % 2 * 4) % 8 === 7 ? B[3] : B[4]); } return p.rect(8, y, 1, h, O).rect(103, y, 1, h, O).rect(8, y + h - 1, 96, 1, O); };
{ const p = new P(112, 80); yard(p, 56, 24); p.put(wide(art('kho_chung.xong'), 112), 0, 0).rect(12, 37, 88, 22, D[0]);
  for (let x = 12; x < 100; x += 4) p.rect(x, 37, 1, 10, D[1]);
  p.rect(12, 50, 88, 9, O).rect(12, 51, 88, 2, G[4]).rect(12, 53, 88, 5, G[2]); for (let x = 16; x < 100; x += 6) p.rect(x, 53, 1, 5, D[1]);
  p.rect(41, 50, 14, 9, D[0]);   // lối vào giữa hai quầy
  for (const [q, x, y] of [[wicker(H[3], H[4], H[2]), 14, 45], [wicker(T[3], T[4], T[2]), 27, 45], [wicker(M.thoc[3], M.thoc[4], M.thoc[2]), 58, 45], [wicker(V[5], V[4], V[3]), 74, 45], [wicker(B[3], B[4], B[2]), 87, 45]]) p.put(q, x, y);
  for (const [x, c] of [[18, T[3]], [25, N[3]], [32, M.thoc[3]], [64, H[4]], [71, T[4]], [90, N[2]]]) p.rect(x, 37, 5, 7, O).rect(x + 1, 37, 3, 6, c);   // vải treo
  for (const x of [38, 55, 71]) p.rect(x, 36, 3, 23, G[2]).rect(x, 36, 1, 23, G[3]).rect(x + 2, 36, 1, 23, G[1]);
  for (const [q, x, y] of [[flat(H[3], H[4]), 13, 64], [flat(M.da[3], M.da[2]), 27, 68], [flat(T[3], M.thoc[3]), 62, 65], [flat(S[3], N[3]), 77, 69], [flat(B[2], B[3]), 89, 64]]) p.put(q, x, y);
  save(p, 'cho_lang.xong');
  const f = new P(112, 80); yard(f, 56, 24).put(wide(art('kho_chung.khung'), 112), 0, 0); save(f, 'cho_lang.khung');
  const m = new P(112, 80); yard(m, 56, 24).put(wide(art('kho_chung.mai'), 112), 0, 0); save(m, 'cho_lang.mai');
  save(plot(96, 64, spots([12, 36, 60, 84], [12, 38]), B), 'cho_lang.nen'); }

// ---- Bếp làng: bếp đất hai lò, nồi to, chum tương, bó củi ----
{ const p = art('chuong_heo.xong'), TOP_Y = 37, SILL = 59; p.rect(12, TOP_Y, 56, SILL - TOP_Y, M.vach[1]); for (let x = 12; x < 68; x += 7) p.rect(x, TOP_Y + 4 + x % 5, 4, 1, M.vach[2]); p.rect(12, TOP_Y, 56, 3, D[0]);
  p.rect(40, 50, 26, 9, O).rect(41, 51, 24, 7, B[3]).rect(41, 51, 24, 1, B[4]);
  for (const x of [43, 55]) p.put(from(['.######.', '#oyyyyo#', '#yywwyy#', '#kgkgkg#'], { o: T[3], y: M.thoc[3], w: M.thoc[5], k: G[1], g: G[3] }), x, 54);
  p.put(from(['....##....', '.########.', '#ssssssss#', '##########', '#dcbbbbba#', '#cbbbbbba#', '.#bbbbba#.'], { s: S[3], d: S[2], c: S[1], b: S[0], a: D[0] }), 42, 44).put(from(['.wwwwww..', '#wVwwVww#', '#########', '#dcbbbba#', '#cbbbbba#', '.#bbbba#.'], { w: V[5], V: V[4], d: S[2], c: S[1], b: S[0], a: D[0] }), 54, 45);
  p.rect(12, 44, 14, 3, O).rect(12, 45, 14, 1, G[4]); for (const x of [13, 18, 22]) p.rect(x, 41, 4, 3, O).rect(x + 1, 41, 2, 2, x === 18 ? N[4] : V[5]);   // chạn bát
  p.put(from(['..####..', '.#ssss#.', '#dccccb#', '#dccccb#', '#cccbbb#', '#cccbba#', '.#bbba#.', '..####..'], { s: S[4], d: B[3], c: B[1], b: B[0], a: B[0] }), 14, 51);
  for (let i = 0; i < 3; i++) for (let j = 0; j < 3 - i; j++) p.put(from(['.##.', '#dc#', '#cb#', '.##.'], { d: G[5], c: G[4], b: G[2] }), 24 + j * 3 + i, 55 - i * 3);
  p.rect(37, TOP_Y - 1, 3, 23, G[2]).rect(37, TOP_Y - 1, 1, 23, G[3]).rect(39, TOP_Y - 1, 1, 23, G[1]);
  save(p, 'bep_lang.xong'); save(art('chuong_heo.khung'), 'bep_lang.khung'); save(plot(64, 48, spots([10, 32, 54], [12, 34]), B), 'bep_lang.nen'); }

// ---- Cầu gỗ bắc ngang: cọc, dầm, ván lát dọc dòng nước, lan can hai bên ----
{ const pile = (p, x) => p.rect(x, 0, 4, 36, O).rect(x + 1, 1, 2, 34, G[2]).rect(x + 1, 1, 1, 34, G[3]).rect(x + 1, 1, 2, 1, G[5]), rail = (p, y) => p.rect(0, y, 80, 4, O).rect(0, y + 1, 80, 1, G[5]).rect(0, y + 2, 80, 1, G[3]);
  const deck = (p, from, to) => { for (let x = from; x < to; x += 5) { const c = (x / 5 * 7) % 5; p.rect(x, 7, 5, 24, G[c === 0 ? 4 : 3]).rect(x, 7, 1, 24, G[1]).rect(x + 1, 7, 4, 1, G[5]).set(x + 3, 9, G[1]).set(x + 3, 28, G[1]); if (c === 2) p.rect(x + 2, 14, 1, 9, G[2]); } return p; };
  const nen = new P(80, 36); for (const x of [2, 26, 50, 74]) pile(nen, x); save(nen, 'cau_go.nen');
  const k = new P(80, 36); for (const y of [9, 26]) k.rect(0, y, 80, 4, O).rect(0, y + 1, 80, 2, G[2]).rect(0, y + 1, 80, 1, G[4]); k.rect(0, 6, 36, 26, O); deck(k, 0, 35); for (const x of [2, 26, 50, 74]) pile(k, x); save(k, 'cau_go.khung');
  const p = new P(80, 36); p.rect(0, 6, 80, 28, O); deck(p, 0, 80); rail(p, 3); rail(p, 29); for (const x of [2, 26, 50, 74]) p.rect(x, 0, 4, 9, O).rect(x + 1, 1, 2, 7, G[3]).rect(x + 1, 1, 2, 1, G[5]).rect(x, 26, 4, 10, O).rect(x + 1, 27, 2, 8, G[3]).rect(x + 1, 27, 2, 1, G[5]); save(p, 'cau_go.xong'); }

// ---- Đồi tre: bụi tre, tảng đá, chỗ rau rừng ----
// Bụi tre cắt từ lũy tre của làng, tán tròn lại, gốc chụm vào.
{ const hedge = art('luy_tre'), p = new P(32, 44), C = M.tre;
  for (let y = 0; y < 43; y++) for (let x = 1; x < 31; x++) {
    const u = (x - 15.5) / 14.5, v = (y - 14) / 13, bump = 0.12 * Math.sin(x * 1.3 + y * 0.7), crown = u * u + v * v < 1 + bump, stem = y >= 20 && Math.abs(x - 15.5) < 7.5 + (43 - y) * 0.12;
    if (crown || stem) p.set(x, y, y < 24 ? hedge.get(x + 4, y + 5) ?? C[3] : hedge.get(x + 6, y + 4));
  }
  const o = new P(32, 44).put(p, 0, 0); for (let y = 0; y < 44; y++) for (let x = 0; x < 32; x++) if (!p.get(x, y) && [[1, 0], [-1, 0], [0, 1], [0, -1]].some(([i, j]) => p.get(x + i, y + j))) o.set(x, y, C[0]);
  // bui_tre.png nay do Antigravity vẽ, không lưu đè ở đây nữa.
}
save(from([
  '........######..........', '......##eeeeee##........', '....##eeeddddddc##......', '...#eeedddddddcccb#.....', '..#eeddddcddddccbbb##...', '.#eedddccccdddcbbbbbb#..', '.#eddddcbbccccccbbbaa###', '#eedddccbbbbccccbbaa#dd#', '#edddcccbbbbbcccbba#edcb', '#dddcccbbabbbbccbba#dcb#',
  '#ddccccbbaabbbbcbaa#cbb#', '#dcccccbbbaabbbbba#cbba#', '#cccccbbbbbaabbbaa#bbaa#', '.#ccbbbbbbbbaaaaa#.####.', '..################......'], { a: S[0], b: S[1], c: S[2], d: S[3], e: S[4] }), 'mo_da');
{ const s = new P(32, 16), C = M.la; [[[2, 8], [8, 5], [9, 10]], [[1, 5], [6, 9], [10, 6]]].forEach((list, i) => { const f = new P(16, 16); for (const [x, y] of list) f.put(from(['.c.d.', 'cbdcd', '.bcb.', '.aba.'], { a: C[2], b: C[3], c: C[4], d: C[5] }), x, y); s.put(outline(f), i * 16, 0); }); save(s, 'cho_rau'); }

// ---- Món mới, bốn mức ----
const piles = [[[4, 9]], [[0, 9], [8, 9]], [[0, 9], [8, 9], [4, 4]], [[0, 9], [8, 9], [4, 5], [1, 1], [8, 1]]];
const greens = from(['.#c#d#..', '#cd#cd#.', '#bcdcbd#', '.#bcbc#.', '..#rr#..', '..#gg#..', '...##...'], { b: H[2], c: H[3], d: H[5], r: K[3], g: H[4] });
save(levels(greens, piles), 'mon.rau_rung');
save(levels(from(['..####..', '.#wwww#.', '#wwVwww#', '########', '#nccccn#', '.#cccb#.', '..####..'], { w: V[5], V: V[4], n: N[2], c: N[5], b: N[4] }), piles), 'mon.com_trang');
save(levels(from(['########', '#dcrccb#', '#ccrccb#', '#rrrrrr#', '#ccrcbb#', '#cbrbba#', '########'], { a: H[1], b: H[2], c: H[3], d: H[4], r: K[4] }), piles), 'mon.banh_chung');
save(levels(from(['..####..', '.#rrrr#.', '.######.', '#dccccb#', '#dccccb#', '#ccccbb#', '.######.'], { r: T[2], d: B[3], c: B[1], b: B[0] }), piles), 'mon.tuong');

// ---- Sáu người mới: lấy dáng người đã có, đổi tóc, áo, thêm khăn ----
const FW = 24, FH = 32, frames = s => [0, 1, 2, 3].flatMap(row => [0, 1, 2, 3].map(col => ({ row, x: col * FW, y: row * FH, top: s.crop(col * FW, row * FH, FW, FH).box().y })));
function person(source, colors, extra = () => {}) {
  const old = art(source), s = new P(96, 128).put(old, 0, 0);
  for (const f of frames(old)) for (let y = 0; y < FH; y++) for (let x = 0; x < FW; x++) {
    const c = old.get(f.x + x, f.y + y), row = y - f.top;
    const to = colors[c]; if (!to) continue;
    const made = typeof to === 'string' ? to : row < to.above ? to.color : to.below; if (made) s.set(f.x + x, f.y + y, made);
  }
  for (const f of frames(old)) extra(s, f, old);
  return s;
}
const split = (color, above, below) => ({ color, above, below });   // khăn trên đầu và áo cùng màu gốc thì tách theo hàng
// Ông Chài: nón lá, tóc bạc, áo chàm bạc màu.
save(person('bac_dien', { '#B47F33': '#4C8BB0', '#875B26': '#326B92', '#46424A': S[3], '#6A6670': S[4], '#3B2F42': '#5D3922', '#51465C': '#835330' }), 'ong_chai');
// Chị Sen: nón lá, áo đỏ.
save(person('co_may', { '#6BA877': T[3], '#4A8A58': '#B9373A', '#356541': T[1] }), 'chi_sen');
// Cô Nếp: tóc đen, khăn đỏ, áo chàm, tạp dề sáng ở mặt trước.
save(person('ba_to', { '#AFABAC': '#3B2F42', '#CDC9C4': '#51465C', '#8D8990': '#3B2F42', '#6A6670': '#2C222F', '#E9E5DC': '#51465C', '#46424A': '#2C222F', '#6B4336': split(T[1], 13, '#2D4167'), '#8D5D48': split(T[2], 13, '#3F5A8C') }, (s, f) => {
  if (f.row === 0) s.rect(f.x + 9, f.y + f.top + 16, 6, 6, V[4]).rect(f.x + 9, f.y + f.top + 21, 6, 1, V[2]);
}), 'co_nep');
// Thầy Khuê: khăn xếp, tóc râu bạc, áo dài trắng ngà.
save(person('ong_gom', { [M.vach[0]]: V[2], [M.vach[1]]: V[4], [M.vach[2]]: V[5], '#D9CDAB': V[4], '#B8AA8B': V[3], '#8F816A': V[2] }, (s, f) => {
  const y = f.y + f.top;
  for (let i = 0; i < FW; i++) for (let j = 0; j < 4; j++) { const c = s.get(f.x + i, y + j); if (c && c !== O) s.set(f.x + i, y + j, j === 1 ? '#51465C' : '#2C222F'); }
}), 'thay_khue');
// Chị Thắm: tóc buộc hai bên, áo xanh lá mạ.
save(person('nguoi_choi.buoc_hai_ben.mem_mai', { '#3F5A8C': '#8CCB4E', '#2D4167': '#5FAE3F', '#6B4336': '#3B2F42', '#47291B': '#2C222F' }), 'chi_tham');
// Cu Tí: dáng người nhỏ, bớt sáu hàng ở mình và chân, áo vàng nghệ.
{ const tall = person('nguoi_choi.cat_ngan.mem_mai', { '#3F5A8C': M.thoc[2], '#2D4167': M.thoc[1], '#6B4336': '#3F5A8C', '#47291B': '#2D4167' }), s = new P(96, 128), drop = new Set([12, 15, 17, 19, 21]);
  for (const f of frames(tall)) for (let y = FH - 1, to = FH - 1; y >= f.top; y--) if (!drop.has(y - f.top)) s.put(tall, f.x, f.y + to--, f.x, f.y + y, FW, 1);
  save(s, 'cu_ti'); }

// Đầu cầu bên kia sông: ván lát như mặt cầu, hai bên có nẹp.
{ const p = new P(16, 16); for (let x = 0; x < 16; x += 4) p.rect(x, 0, 4, 16, G[x === 8 ? 4 : 3]).rect(x, 0, 1, 16, G[1]).set(x + 2, 2, G[1]).set(x + 2, 13, G[1]); save(p, 'van_cau'); }
