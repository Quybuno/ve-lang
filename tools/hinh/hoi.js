// Hình của ngày hội (Mốc 4, đợt năm), vẽ hẳn bằng mã: đồ bày hoi.*.png và đồ cầm tay lúc chuẩn bị dang.*.png.
// Chạy: node tools/hinh/hoi.js, rồi mở Godot để nhập hình. Chỉ ghi những tệp có tên ở dưới, không đụng hình nào khác.
const P = require('./png.js'), M = require('./mau.js'), { from, outline, tool, handle, held } = require('./khung.js'), path = require('path');
const O = M.vien[0], G = M.go, K = M.treKho, B = M.gach, H = M.laHa, N = M.nuoc, T = M.ngoi, V = M.vua, W = M.voi, S = M.stone, R = M.tranh;
const save = (p, n) => p.save(path.join(__dirname, '../../game/art', n + '.png'));
const RED = '#B9373A', DEEP = T[1], GLOW = '#FFDC82', FLAME = '#FBBE55', EMBER = '#E8963A', PINK = B[5], ROSE = T[5];
const rowsOf = (p, x0, y0, rows, colors) => p.put(from(rows, colors), x0, y0);
const pole = (p, x, y, h) => { for (let i = 0; i < h; i++) p.set(x, y + i, K[i % 6 === 5 ? 2 : 4]).set(x + 1, y + i, K[i % 6 === 5 ? 1 : 2]); return p; };
const line = (p, x0, y0, x1, y1, c) => { const n = Math.max(Math.abs(x1 - x0), Math.abs(y1 - y0)) * 2; for (let i = 0; i <= n; i++) p.set(Math.round(x0 + (x1 - x0) * i / n), Math.round(y0 + (y1 - y0) * i / n), c); return p; };
// Đa giác tô đặc, để vẽ ngôi sao.
const fill = (p, pts, color) => { for (let y = 0; y < p.h; y++) for (let x = 0; x < p.w; x++) { let inside = false; for (let i = 0, j = pts.length - 1; i < pts.length; j = i++) { const [a, b] = pts[i], [c, d] = pts[j]; if ((b > y + 0.5) !== (d > y + 0.5) && x + 0.5 < (c - a) * (y + 0.5 - b) / (d - b) + a) inside = !inside; } if (inside) p.set(x, y, typeof color === 'function' ? color(x, y) : color); } return p; };
const star = (cx, cy, r, inner = 0.42) => Array.from({ length: 10 }, (_, i) => { const a = -Math.PI / 2 + i * Math.PI / 5, l = i % 2 ? r * inner : r; return [cx + l * Math.cos(a), cy + l * Math.sin(a)]; });

// ---- Đèn ----
const LANTERN = ['..gggg..', '.rRRRRr.', 'rRyRRyRr', 'rRyRRyRr', 'rRyRRyRr', '.rRRRRr.', '..gggg..', '...yy...', '...y.y..'];
{ const p = new P(20, 40); pole(p, 4, 4, 36); p.rect(3, 4, 13, 1, K[3]).rect(13, 5, 1, 4, G[1]); rowsOf(p, 10, 9, LANTERN, { g: G[3], r: DEEP, R: RED, y: GLOW }); p.rect(2, 38, 6, 2, K[2]); save(outline(p), 'hoi.den_long'); }
// Đèn ông sao cầm tay: khung tre tròn, sao năm cánh, cán dài.
const starLamp = (p, cx, cy, r) => { for (let a = 0; a < 64; a++) p.set(Math.round(cx + r * Math.cos(a / 32 * Math.PI) - 0.5), Math.round(cy + r * Math.sin(a / 32 * Math.PI) - 0.5), K[3]); return fill(p, star(cx, cy, r), (x, y) => x + y < cx + cy ? RED : T[3]); };
{ const p = new P(18, 28); pole(p, 8, 14, 13); starLamp(p, 9, 9, 7.5); p.rect(8, 8, 2, 2, GLOW); save(outline(p), 'hoi.den_ong_sao'); }
{ const p = new P(32, 48); pole(p, 15, 24, 24); p.rect(12, 45, 8, 2, K[2]); starLamp(p, 16, 16, 14); fill(p, star(16, 16, 7), GLOW); for (const x of [6, 25]) p.rect(x, 27, 1, 6, GLOW).rect(x - 1, 32, 3, 2, RED); save(outline(p), 'hoi.sao_lon'); }
// Đèn cá chép: đầu quay trái, vảy hai màu, đuôi xòe.
{ const p = new P(48, 48); pole(p, 14, 20, 28); pole(p, 32, 20, 28); const C = [T[1], T[3], T[4], EMBER, FLAME, GLOW];
  for (let y = 0; y < 22; y++) for (let x = 0; x < 34; x++) { const u = (x - 16) / 16, v = (y - 11) / (9.5 - Math.max(0, x - 18) * 0.35); if (u * u + v * v > 1) continue;
    const scale = x > 8 && ((x + (Math.floor(y / 3) % 2) * 2) % 4 === 0 || y % 3 === 0 && (x + (Math.floor(y / 3) % 2) * 2) % 4 !== 2); p.set(x + 3, y + 5, v > 0.45 ? (scale ? C[4] : C[5]) : scale ? C[1] : x <= 8 ? C[3] : C[v < -0.4 ? 2 : 3]); }
  fill(p, [[33, 16], [46, 6], [43, 16], [46, 27]], (x, y) => (x + y) % 4 ? T[3] : FLAME); fill(p, [[14, 7], [20, 1], [28, 7]], (x, y) => x % 3 ? T[3] : FLAME); fill(p, [[16, 25], [20, 32], [25, 25]], T[3]);
  p.rect(7, 13, 4, 4, V[5]).rect(8, 14, 2, 2, O).rect(3, 17, 3, 1, O).rect(12, 9, 1, 12, T[1]); save(outline(p), 'hoi.den_ca_chep'); }
// Đèn hoa sen thả nước: cánh quanh ngọn nến.
save(from(['....yy....', '....ff....', '.#..ww..#.', '#p#pPPp#p#', '#PpPPPPpP#', '.#rPrrPr#.', '#gGgggGGg#', '.########.'], { y: GLOW, f: FLAME, w: V[5], p: M.dat[5], P: PINK, r: ROSE, g: H[3], G: H[2] }), 'hoi.den_sen');
// Đuốc và đống lửa.
const FIRE = ['...f...', '..ff...', '..fyf..', '.fyyf.f', '.fyyyff', 'ffyYyyf', 'eyYYYye', '.eyYye.'], HEAT = { f: EMBER, y: FLAME, Y: GLOW, e: T[3] };
{ const p = new P(14, 38); p.rect(6, 12, 2, 25, G[3]).rect(7, 12, 1, 25, G[2]).rect(4, 9, 6, 4, K[2]).rect(4, 9, 6, 1, K[4]).rect(3, 35, 8, 2, S[2]); rowsOf(p, 3, 1, FIRE, HEAT); save(outline(p), 'hoi.duoc'); }
{ const p = new P(24, 22); rowsOf(p, 8, 3, FIRE, HEAT); rowsOf(p, 4, 7, FIRE, HEAT); rowsOf(p, 12, 6, FIRE, HEAT); line(p, 3, 19, 19, 14, G[3]); line(p, 4, 14, 20, 19, G[2]); line(p, 3, 20, 20, 15, G[1]); p.rect(3, 20, 4, 1, S[2]).rect(17, 20, 4, 1, S[2]); save(outline(p), 'hoi.dong_lua'); }

// ---- Sân hội ----
// Cờ hội: năm màu lồng nhau, tua răng cưa.
const FLAG = [N[1], M.thoc[4], H[3], T[4], RED];
const flag = (p, x, y, w, h) => { for (let j = 0; j < h; j++) for (let i = 0; i < w; i++) { const d = Math.min(j, h - 1 - j, w - 1 - i); if (d === 0 && (i + j) % 3 === 0) continue; p.set(x + i, y + j + Math.round(Math.sin(i / 4)), FLAG[Math.min(4, Math.floor(d / (h / 10)))]); } return p; };
{ const p = new P(28, 48); pole(p, 3, 3, 44); flag(p, 5, 4, 19, 19); p.rect(3, 2, 2, 2, M.thoc[4]).rect(1, 45, 6, 2, S[2]); save(outline(p), 'hoi.co_hoi'); }
// Cột cờ giữa sân: cột tre cao, đế đá, lá cờ đỏ dài.
{ const p = new P(36, 72); pole(p, 5, 3, 62); pole(p, 6, 20, 45); flag(p, 8, 6, 24, 24); p.rect(4, 1, 4, 3, M.thoc[4]).rect(1, 65, 13, 3, S[3]).rect(1, 65, 13, 1, S[4]).rect(0, 68, 15, 3, S[2]).rect(0, 68, 15, 1, S[3]); const q = new P(38, 72).put(p, 2, 0); save(outline(q), 'hoi.cot_co'); }
// Cây đu: bốn cây tre chụm đầu, bàn đu treo giữa.
{ const p = new P(48, 60); for (const d of [0, 1]) { line(p, 4 + d, 58, 14 + d, 6, K[d ? 2 : 4]); line(p, 18 + d, 58, 13 + d, 6, K[d ? 1 : 3]); line(p, 43 + d, 58, 33 + d, 6, K[d ? 2 : 4]); line(p, 29 + d, 58, 34 + d, 6, K[d ? 1 : 3]); }
  p.rect(11, 6, 27, 2, K[4]).rect(11, 8, 27, 1, K[2]).rect(19, 9, 1, 36, K[3]).rect(28, 9, 1, 36, K[3]).rect(19, 45, 10, 2, G[4]).rect(19, 47, 10, 1, G[2]); for (const x of [14, 34]) p.rect(x - 1, 4, 3, 5, RED); save(outline(p), 'hoi.cay_du'); }
// Trống hội trên giá, mặt trống quay ra trước.
{ const p = new P(28, 32); for (let y = 0; y < 22; y++) for (let x = 0; x < 24; x++) { const d = Math.hypot(x - 11.5, y - 10.5); if (d < 10.8) p.set(x + 2, y + 2, d > 9 ? T[1] : d > 8 ? (Math.round(Math.atan2(y - 10.5, x - 11.5) * 5) % 2 ? M.thoc[3] : T[2]) : d < 3 ? RED : d < 4 ? V[3] : x + y < 20 ? V[5] : V[4]); }
  line(p, 5, 22, 3, 30, G[3]); line(p, 6, 22, 4, 30, G[2]); line(p, 22, 22, 24, 30, G[3]); line(p, 21, 22, 23, 30, G[2]); p.rect(4, 26, 20, 2, G[3]); save(outline(p), 'hoi.trong_hoi'); }
// Câu đối đỏ chữ vàng treo giá.
{ const p = new P(12, 34); p.rect(1, 1, 10, 2, G[3]).rect(2, 3, 8, 27, RED).rect(2, 3, 1, 27, T[3]).rect(2, 29, 8, 1, T[1]).rect(1, 30, 10, 2, G[3]); for (const y of [6, 13, 20]) rowsOf(p, 3, y, ['yyyyyy', '..yy..', '.yyyy.', 'y.yy.y', '..yy..'], { y: GLOW }); save(outline(p), 'hoi.cau_doi'); }
// Sạp hàng nhỏ: mái tranh hai cột, thúng quả, vải.
{ const p = new P(36, 36); for (let y = 0; y < 9; y++) for (let x = 6 - Math.round(y * 0.6); x < 30 + Math.round(y * 0.6); x++) p.set(x, y + 1, R[y === 8 ? 1 : (x * 3 + y) % 5 === 0 ? 2 : y < 3 ? 5 : y < 6 ? 4 : 3]);
  for (const x of [3, 31]) p.rect(x, 10, 2, 24, G[3]).rect(x + 1, 10, 1, 24, G[2]); p.rect(2, 22, 32, 3, G[4]).rect(2, 25, 32, 7, RED).rect(2, 31, 32, 1, T[1]); for (let x = 4; x < 33; x += 5) p.rect(x, 25, 1, 6, T[3]);
  const basket = (x, c, d) => rowsOf(p, x, 16, ['.ccdc..', 'cdccdc.', 'ccdcccd', 'kKkKkKk', '.kKkKk.'].map(r => r.padEnd(7, '.')), { c, d, k: K[3], K: K[1] }); basket(5, EMBER, FLAME); basket(14, H[4], H[3]); basket(23, RED, T[4]); save(outline(p), 'hoi.sap_hang'); }

// ---- Mâm cỗ ----
const TABLE = ['aaaaaaaaaaaaaaaa', 'bbbbbbbbbbbbbbbb', '.c............c.', '.c............c.', '.c............c.'], WOOD = { a: G[4], b: G[2], c: G[3] };
const tray = (name, top, colors) => { const p = new P(20, top.length + 7); rowsOf(p, 2, top.length + 1, TABLE, WOOD); rowsOf(p, 2, 1, top, colors); save(outline(p), 'hoi.' + name); };
tray('mam_qua', ['......gg........', '.....HhHH..r....', '....HhHHHHrRr...', '.yyyHHHHHHrrr...', 'yYyyyHHHHooo.vv.', '.yyyyyHH.oOovVvv', '..dddddddddddd..', '...DDDDDDDDDD...'], { g: H[2], H: H[4], h: H[5], r: RED, R: T[5], y: M.thoc[3], Y: M.thoc[5], o: EMBER, O: FLAME, v: T[1], V: T[2], d: B[3], D: B[1] });
tray('mam_banh', ['....cCcc.cCcc...', '....kkkk.kkkk...', '.cCcc.cCcc.cCcc.', '.kkkk.kkkk.kkkk.', '..dddddddddddd..', '...DDDDDDDDDD...'], { c: B[4], C: V[5], k: B[2], d: V[4], D: V[2] });
tray('mam_xoi', ['.......rr.......', '.....rRrrr......', '....rrrRrrrr....', '...rRrrrrrRrr...', '..rrrrRrrrrrrr..', '..dddddddddddd..', '...DDDDDDDDDD...'], { r: T[3], R: T[5], d: H[3], D: H[2] });
tray('am_che', ['...bbbb.........', '..bBBbbb.b......', '.k.bbbb.b..w..w.', '..bbbbbb..www.ww', '..BbbbbB...w..w.'], { b: T[2], B: T[4], k: T[1], w: V[5] });
// Chiếu trải dưới đất, nằm sát nền.
{ const p = new P(28, 14); for (let y = 0; y < 12; y++) for (let x = 0; x < 26; x++) p.set(x + 1, y + 1, y < 1 || y > 10 || x < 1 || x > 24 ? T[2] : (y === 3 || y === 8) ? T[3] : R[(x + y) % 3 ? 4 : 3]); save(outline(p), 'hoi.chieu_coi'); }

// ---- Bếp Tết ----
// Nồi bánh chưng trên mấy hòn gạch, lửa ở dưới.
{ const p = new P(30, 36); p.rect(5, 9, 20, 2, S[3]).rect(13, 7, 4, 2, S[2]).rect(4, 11, 22, 14, S[1]).rect(5, 11, 5, 14, S[2]).rect(6, 12, 2, 11, S[3]).rect(21, 11, 5, 14, S[0]).rect(2, 13, 2, 4, S[2]).rect(26, 13, 2, 4, S[2]);
  p.rect(4, 26, 4, 8, B[3]).rect(22, 26, 4, 8, B[2]).rect(8, 25, 14, 9, G[0]); for (const x of [8, 13]) p.put(from(FIRE, HEAT), x, 26); save(outline(p), 'hoi.noi_banh'); }
// Chồng bánh chưng buộc lạt.
{ const cake = ['HhrhhrhH', 'hhrhhrhg', 'rrrrrrrr', 'hhrhhrhg', 'HgrggrgH'], C = { H: H[4], h: H[3], g: H[2], r: K[4] }, p = new P(22, 24), put = (x, y) => p.rect(x - 1, y - 1, 10, 7, O).put(from(cake, C), x, y); put(1, 17); put(12, 17); put(6, 11); put(7, 5); save(outline(p), 'hoi.chong_banh'); }
// Cây quất trong chậu sành: tán tròn, sai quả vàng.
{ const p = new P(28, 38); for (let y = 0; y < 26; y++) for (let x = 0; x < 26; x++) { const d = Math.hypot((x - 12.5) / 11.5, (y - 13) / 12.5); if (d < 0.95 + 0.07 * Math.sin(y * 1.9 + x * 1.3)) p.set(x + 1, y + 1, H[(x * 5 + y * 3) % 7 === 0 ? 4 : d > 0.8 && x > 8 || y > 21 ? 1 : x < 12 ? 3 : 2]); }
  for (const [x, y] of [[13, 4], [10, 8], [16, 9], [7, 13], [13, 12], [19, 14], [10, 17], [16, 18], [5, 18], [21, 19], [12, 21]]) p.rect(x, y, 2, 2, EMBER).set(x, y, GLOW);
  p.rect(13, 25, 2, 4, G[2]).rect(7, 28, 14, 3, B[4]).rect(8, 31, 12, 5, B[3]).rect(17, 31, 3, 5, B[2]).rect(8, 35, 12, 1, B[1]).rect(11, 32, 6, 2, RED); save(outline(p), 'hoi.cay_quat'); }

// ---- Đồ trên tay ----
const HANDS = {
  // Dán đèn: ngôi sao nan tre đang dán dở.
  lam_den: held(['...k...', '..krk..', 'kkrrrkk', '.krrrk.', '..krk..', '.k...k.'], { k: K[4], r: RED }, null),
  viet_chu: held(['....g..', '...gG..', 'rrrgrrr', 'ryrOryr', 'rrrrrrr', 'ryryryr', 'rrrrrrr'], { g: K[4], G: K[2], r: RED, y: GLOW, O }, null),
  bay_mam: held(['..o.h..', '.oOohh.', 'yooohHh', 'ddddddd', '.DDDDD.'], { o: EMBER, O: FLAME, h: H[4], H: H[5], y: M.thoc[4], d: B[3], D: B[1] }, null),
  hai_sen: held(['.p...p.', 'pPp.pPp', '.g.p.g.', '.gpPpg.', '..ggg..', '...g...'], { p: PINK, P: ROSE, g: H[3] }, null),
  tha_den: held(['...y...', '.p.f.p.', 'pPpwpPp', 'rPPPPPr', '.ggggg.'], { y: GLOW, f: FLAME, p: M.dat[5], P: PINK, r: ROSE, w: V[5], g: H[3] }, null),
  goi_banh: held(['hhrrhhh', 'hHrrHhh', 'rrrrrrr', 'hhrrhhg', 'hgrrggg'], { h: H[3], H: H[4], g: H[2], r: K[4] }, null),
  // Hát: hai nốt nhạc bay lên bên cạnh.
  hat: tool(({ f, hit, row }) => { const x = row === 3 ? 15 : 14, y = hit ? 2 : 5, c = V[5]; for (const [i, j] of [[0, 0], [5, 3]]) f.rect(x + i + 1, y + j, 1, 5, c).rect(x + i - 1, y + j + 4, 2, 2, c).rect(x + i + 1, y + j, 2, 1, c); }),
};
for (const [action, p] of Object.entries(HANDS)) save(p, 'dang.' + action);
