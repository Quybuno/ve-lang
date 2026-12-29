// Hình của nhà mình (mục 4 của MILESTONE_6_PLAN.md): lều, nhà tranh, nhà ngói, phần thêm của từng gian, sàn vách và đồ trong nhà.
// Chạy: node tools/hinh/nha_minh.js, rồi mở Godot để nhập hình. Chỉ ghi những tệp có tên ở dưới, không đụng hình nào khác.
const P = require('./png.js'), M = require('./mau.js'), { from, outline } = require('./khung.js'), path = require('path');
const O = M.vien[0], T = M.tranh, N = M.ngoi, V = M.vach, W = M.voi, G = M.go, D = M.goToi, K = M.treKho, B = M.gach, S = M.stone;
const file = n => path.join(__dirname, '../../game/art', n + '.png'), save = (p, n) => p.save(file(n));
const hash = (x, y) => ((x * 73 ^ y * 151) >>> 2) % 7;

// ---- Ba bậc nhà, khung 80 × 64: nền 5 × 3 ô, mái đua lên trên; cửa ở cột 2, tức giữa hình ----
const walls = (p, wall, post) => {
  p.rect(8, 36, 64, 28, wall[3]).rect(8, 36, 64, 2, wall[1]).rect(8, 58, 64, 6, wall[2]);
  for (const x of [8, 26, 51, 69]) p.rect(x, 36, 3, 28, post[2]).rect(x, 36, 1, 28, post[3]);
  p.rect(33, 43, 14, 21, D[1]).rect(34, 44, 12, 20, D[0]).rect(40, 44, 1, 20, D[2]).set(38, 54, G[4]).set(43, 54, G[4]);
  for (const x of [14, 56]) { p.rect(x, 44, 10, 9, D[1]); for (let i = 1; i < 9; i += 2) p.rect(x + i, 45, 1, 7, G[2]); p.rect(x, 48, 10, 1, G[2]); }
};
const slope = y => Math.round(12 - (y - 6) / 30 * 11);   // mép trái của mái ở hàng y
const thatch = p => {
  for (let y = 6; y <= 37; y++) for (let x = slope(Math.min(y, 36)); x < 80 - slope(Math.min(y, 36)); x++) {
    if (y === 37 && hash(x, 1) < 3) continue;   // mép rơm xơ
    const row = (y - 6) % 7, h = hash(x, (y - 6) / 7 | 0);
    p.set(x, y, row === 6 ? T[1] : row === 5 && h < 3 ? T[1] : h === 0 ? T[2] : h === 4 ? T[4] : T[3]);
  }
  p.rect(12, 3, 56, 4, T[2]).rect(12, 3, 56, 1, T[4]); for (let x = 16; x < 68; x += 12) p.rect(x, 2, 3, 6, K[2]);
};
const tiles = p => {
  for (let y = 6; y <= 36; y++) for (let x = slope(y); x < 80 - slope(y); x++) {
    const r = (y - 6) / 6 | 0, s = (x + r % 2 * 3) % 7;
    p.set(x, y, (y - 6) % 6 === 5 || s === 0 ? N[1] : (y - 6) % 6 === 0 ? N[4] : N[3]);
  }
  p.rect(12, 2, 56, 5, M.vua[3]).rect(12, 2, 56, 1, M.vua[5] || M.vua[4]).rect(12, 6, 56, 1, M.vua[1]);
  p.rect(2, 36, 76, 1, N[0]);
};
const house = (wall, post, roof) => { const p = new P(80, 64); walls(p, wall, post); roof(p); return outline(p); };
save(house(V, G, thatch), 'nha_nguoi_choi.xong');
save(house(W, G, tiles), 'nha_minh_ngoi.xong');

const ground = () => { const p = new P(80, 48).rect(4, 4, 72, 42, M.dat[2]); for (let y = 4; y < 46; y++) for (let x = 4; x < 76; x++) if (hash(x, y) === 0) p.set(x, y, M.dat[1]);
  for (const [x, y] of [[4, 2], [38, 2], [72, 2], [4, 40], [38, 40], [72, 40]]) p.rect(x, y, 4, 8, G[2]).rect(x, y, 4, 2, G[4]); return outline(p); };
const frame = () => { const p = new P(80, 64);
  for (const x of [8, 26, 51, 69]) p.rect(x, 24, 3, 40, K[2]).rect(x, 24, 1, 40, K[3]);
  p.rect(6, 24, 68, 3, K[2]).rect(6, 42, 68, 2, K[1]);
  for (let i = 0; i <= 34; i++) p.rect(6 + i, 24 - (i * 20 / 34 | 0), 2, 2, K[3]).rect(72 - i, 24 - (i * 20 / 34 | 0), 2, 2, K[2]);
  return outline(p); };
for (const id of ['nha_nguoi_choi', 'nha_minh_ngoi']) { save(ground(), id + '.nen'); save(frame(), id + '.khung'); }
{ const p = new P(80, 64).put(frame(), 0, 0); const roof = new P(80, 64); tiles(roof); p.put(outline(roof), 0, 0); save(p, 'nha_minh_ngoi.mai'); }

// Lều: hai mái rơm chụm trên cọc tre, cửa tam giác ở giữa.
{ const p = new P(80, 64);
  for (let y = 24; y < 64; y++) { const half = 3 + Math.round((y - 24) * 25 / 39);
    for (let x = 40 - half; x <= 40 + half; x++) { const h = hash(x - (y >> 1), y >> 3); p.set(x, y, (y - 24) % 8 === 7 ? T[1] : h === 0 ? T[2] : h === 4 ? T[4] : x < 40 ? T[3] : T[2]); }
    const door = Math.round((y - 38) * 9 / 25); if (y >= 38) p.rect(40 - door, y, door * 2 + 1, 1, D[0]); }
  for (let i = 0; i < 8; i++) p.set(40 - i / 2 | 0, 23 - i, K[2]).set((40 - i / 2 | 0) + 1, 23 - i, K[3]).set(40 + (i / 2 | 0), 23 - i, K[2]);
  save(outline(p), 'leu.xong'); save(ground(), 'leu.nen'); }

// Phần thêm của từng gian, vẽ chồng lên nhà: gian nào đã dựng thì ngoài đường thấy ngay.
{ const p = new P(80, 64).rect(15, 4, 9, 14, B[2]).rect(15, 4, 3, 14, B[3]).rect(13, 2, 13, 3, B[1]);
  for (const y of [8, 13]) p.rect(15, y, 9, 1, B[1]);
  const q = outline(p); for (const [x, y] of [[25, 1], [28, 0], [27, 2]]) q.rect(x, y, 2, 2, S[4]); save(q, 'gian.bep'); }
{ const p = new P(80, 64).rect(29, 39, 22, 4, B[1]).rect(30, 40, 20, 2, M.thoc[3]); for (const x of [29, 48]) p.rect(x, 45, 3, 16, B[2]).rect(x + 1, 47, 1, 12, M.thoc[3]); save(outline(p), 'gian.gian_giua'); }
{ const p = new P(80, 64); for (let y = 33; y < 42; y++) for (let x = 3; x < 77; x++) p.set(x, y, y === 41 && hash(x, 3) < 3 ? null : y === 33 ? T[4] : hash(x, y >> 2) === 0 ? T[1] : T[3]);
  for (const x of [4, 73]) p.rect(x, 42, 3, 22, K[2]).rect(x, 42, 1, 22, K[3]);
  p.rect(52, 57, 18, 3, K[3]).rect(53, 60, 2, 4, K[1]).rect(67, 60, 2, 4, K[1]); save(outline(p), 'gian.hien'); }
{ const jar = (p, x, y) => p.rect(x + 2, y, 6, 2, B[1]).rect(x + 1, y + 2, 8, 2, B[3]).rect(x, y + 4, 10, 7, B[2]).rect(x + 1, y + 5, 2, 4, B[4]).rect(x + 2, y + 11, 6, 2, B[1]);
  const p = new P(80, 64); jar(p, 68, 50); jar(p, 1, 50); p.rect(62, 56, 7, 7, T[2]).rect(62, 56, 7, 2, T[4]); save(outline(p), 'gian.buong_chua'); }

// ---- Sàn, vách, ngưỡng cửa: mỗi thứ hai ô 16 × 16 ----
const floor = (name, draw) => { const p = new P(32, 16); for (let i = 0; i < 2; i++) for (let y = 0; y < 16; y++) for (let x = 0; x < 16; x++) p.set(i * 16 + x, y, draw(x, y, i)); save(p, name); };
const earth = (x, y, i) => hash(x + i * 16, y) === 0 ? V[2] : hash(y, x + i * 5) === 3 && x % 5 === 0 ? V[4] : V[3];
const brick = (x, y, i) => y % 8 === 7 || (x + (y >> 3) * 4 + i * 2) % 8 === 7 ? B[2] : B[3];
const plank = (x, y, i) => x % 4 === 3 ? G[2] : y === (x >> 2) * 5 % 16 ? G[2] : hash(x, y + i) === 0 ? G[3] : G[4];
const mat = (x, y, i) => (x + y * 3) % 8 === 0 ? T[2] : y % 4 === 3 ? T[3] : T[4];
floor('san_buong_ngu', earth); floor('san_bep', brick); floor('san_gian_giua', plank); floor('san_buong_chua', mat);
for (const [name, base] of [['cua_bep', brick], ['cua_gian_giua', plank], ['cua_buong_chua', mat]]) floor(name, (x, y, i) => y < 2 || y > 13 ? D[2] : base(x, y, i));
floor('vach_nha', (x, y) => y < 2 ? D[1] : y === 8 ? K[1] : x % 4 === 0 ? K[1] : x % 4 === 1 ? K[3] : K[2]);
floor('ngoai_nha', () => O);
floor('ngach_cua', (x, y) => x < 2 || x > 13 ? D[1] : y > 11 ? D[2] : y % 4 === 3 ? G[1] : G[2]);

// ---- Đồ trong nhà ----
const piece = (w, h, draw, name) => { const p = new P(w, h); draw(p); save(outline(p), name + '.xong'); };
piece(16, 32, p => { p.rect(1, 3, 14, 27, K[2]); for (let x = 2; x < 15; x += 3) p.rect(x, 4, 1, 25, K[3]); p.rect(1, 3, 14, 2, K[4]).rect(1, 28, 14, 2, K[1]).rect(3, 6, 10, 5, T[4]).rect(1, 30, 3, 2, K[1]).rect(12, 30, 3, 2, K[1]); }, 'chong_tre');
piece(32, 32, p => { p.rect(1, 1, 30, 6, G[2]).rect(1, 1, 30, 2, G[4]).rect(2, 7, 28, 22, G[3]).rect(5, 8, 10, 6, W[5]).rect(17, 8, 10, 6, W[5]).rect(3, 16, 26, 12, M.cham[0]).rect(3, 16, 26, 3, W[4]).rect(1, 29, 4, 3, D[2]).rect(27, 29, 4, 3, D[2]); }, 'giuong_go');
piece(16, 24, p => { p.rect(2, 10, 12, 13, B[2]).rect(2, 10, 12, 3, B[4]).rect(5, 15, 6, 8, D[0]).rect(6, 18, 4, 5, '#C55F37').rect(7, 20, 2, 3, M.thoc[3]).rect(4, 6, 8, 5, D[2]).rect(5, 5, 6, 1, S[3]); }, 'bep_dat');
piece(16, 16, p => { p.rect(4, 2, 8, 2, K[3]).rect(3, 4, 10, 2, B[3]).rect(2, 6, 12, 7, B[2]).rect(3, 7, 2, 4, B[4]).rect(4, 13, 8, 2, B[1]).rect(6, 8, 4, 4, '#B9373A').rect(7, 9, 2, 2, M.thoc[4]); }, 'chum_gao');
piece(32, 16, p => { p.rect(8, 2, 16, 5, G[3]).rect(8, 2, 16, 2, G[4]).rect(10, 7, 2, 7, D[2]).rect(20, 7, 2, 7, D[2]).rect(1, 8, 6, 3, G[2]).rect(2, 11, 1, 4, D[2]).rect(5, 11, 1, 4, D[2]).rect(25, 8, 6, 3, G[2]).rect(26, 11, 1, 4, D[2]).rect(29, 11, 1, 4, D[2]).rect(14, 0, 4, 3, W[4]); }, 'ban_ghe_trong');
piece(16, 24, p => { p.rect(7, 12, 2, 10, D[2]).rect(4, 21, 8, 2, D[1]).rect(5, 10, 6, 3, B[2]).rect(6, 4, 4, 6, M.thoc[4]).rect(7, 2, 2, 3, '#E8963A').rect(7, 6, 2, 3, M.thoc[5]); }, 'den_dau');
piece(32, 16, p => { p.rect(1, 3, 30, 11, T[4]); for (let x = 3; x < 30; x += 4) p.rect(x, 3, 1, 11, T[3]); p.rect(1, 4, 30, 1, '#B9373A').rect(1, 12, 30, 1, '#B9373A'); }, 'chieu_coi');
{ const p = P.load(file('chau_hoa')); save(new P(16, 16).put(p, (16 - p.w) >> 1, 16 - p.h), 'chau_hoa_trong.xong'); }
