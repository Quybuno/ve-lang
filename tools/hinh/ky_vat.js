// Kệ bày kỷ vật cạnh nhà người chơi, mười hai kỷ vật của dân làng và bảng lời nhờ (Mốc 4, đợt năm), vẽ hẳn bằng mã.
// Chạy: node tools/hinh/ky_vat.js, rồi mở Godot để nhập hình. Chỉ ghi những tệp có tên ở dưới, không đụng hình nào khác.
const P = require('./png.js'), M = require('./mau.js'), { from, outline } = require('./khung.js'), path = require('path');
const G = M.go, K = M.treKho, H = M.laHa, N = M.nuoc, T = M.ngoi, V = M.vua, S = M.stone, R = M.tranh, D = M.dat, Y = M.thoc;
const save = (p, n) => p.save(path.join(__dirname, '../../game/art', n + '.png'));

// ---- Kệ: bốn cột, ba tầng, mỗi ngăn 10 × 10, mái tranh nhỏ che mưa ----
{
  const p = new P(44, 38);
  p.rect(3, 4, 38, 30, G[1]);
  for (let x = 3; x < 41; x += 5) p.rect(x, 4, 1, 30, G[0]);
  for (const y of [13, 23, 33]) p.rect(2, y, 40, 1, G[4]).rect(2, y + 1, 40, 1, G[2]);
  for (const x of [1, 41]) p.rect(x, 4, 2, 33, G[3]).rect(x + 1, 4, 1, 33, G[2]);
  for (let y = 0; y < 4; y++) for (let x = 3 - y; x < 41 + y; x++) p.set(x, y + 1, R[y === 3 ? 1 : (x * 3 + y) % 5 === 0 ? 2 : 4 - (y >> 1)]);
  save(outline(p), 'ke_ky_vat');
}

// ---- Kỷ vật: khung 8 × 8 kể cả viền, đứng sát đáy khung ----
const keep = (id, rows, colors) => { const p = new P(8, 8); p.put(from(rows, colors), 1, 7 - rows.length); save(outline(p), 'ky_vat.' + id); };
keep('ba_to', ['uUUUUu', 'uwUUUd', '.uUUd.', '..ud..'], { u: N[4], U: N[3], w: N[5], d: N[1] });
keep('chu_kha', ['a...a.', 'aaaa..', 'aObbbb', '.bbbbb', '.b..c.', '.b..c.'], { a: G[5], b: G[4], c: G[3], O: G[0] });
keep('co_may', ['.r....', 'yee..e', '.eeeee', '.eTee.', '..ee..', '..dd..'], { r: '#B9373A', y: Y[3], e: T[4], T: T[5], d: T[2] });
keep('anh_doan', ['.kKkK.', 'kd..dK', 'Kk..kK', 'kKkKkK', '.dkKd.'], { k: K[4], K: K[3], d: K[2] });
keep('bac_dien', ['..kk..', '.yYy..', '.yYyy.', 'yYyyyo', 'oooooo', '..dd..'], { k: K[2], y: Y[3], Y: Y[5], o: Y[1], d: Y[0] });
keep('ong_gom', ['wwwww.', 'dDDDww', 'eDbbDe', '.eDDe.', '..ee..'], { w: D[5], d: D[1], D: D[4], e: D[3], b: N[2] });
keep('chi_sen', ['..oo..', '..YY..', '.yYyo.', 'yYyyyo', 'yYyyoo', 'oooooo'], { y: Y[3], Y: Y[5], o: Y[0] });
keep('ong_chai', ['..ss..', '.sSSs.', 'sSwSSn', 'sSSSnn', '.nSnn.', '..nn..'], { s: N[4], S: N[5], w: V[5], n: N[3] });
keep('co_nep', ['....hh', '...hh.', '..hh..', 'cchh..', 'cCCc..', '.cc...'], { h: G[5], c: G[3], C: G[2] });
keep('cu_ti', ['..rr..', '.ryyr.', 'ryyyyr', '.ryyr.', '..rr..', '..b.b.'], { r: '#B9373A', y: '#FFDC82', b: '#FBBE55' });
keep('chi_tham', ['....tT', '...tO.', '..tT..', '.OT...', 'tT....'], { t: H[5], T: H[4], O: H[1] });
keep('thay_khue', ['gggggg', 'rrrrrr', 'rrOOrr', 'rOrOrr', 'rrOOOr', 'gggggg'], { g: G[4], r: '#B9373A', O: '#FFDC82' });

// ---- Bảng lời nhờ cạnh quán nước, và mảnh giấy dán trên bảng ----
{
  const p = new P(24, 28);
  p.rect(2, 6, 20, 12, G[4]).rect(2, 6, 20, 1, G[5]);
  for (const y of [9, 13]) p.rect(2, y, 20, 1, G[3]);
  p.rect(2, 17, 20, 1, G[2]);
  for (const x of [4, 18]) p.rect(x, 18, 2, 9, G[3]).rect(x + 1, 18, 1, 9, G[1]);
  for (let y = 0; y < 4; y++) for (let x = 4 - y; x < 20 + y; x++) p.set(x, y + 1, R[y === 3 ? 1 : (x * 3 + y) % 5 === 0 ? 2 : 4 - (y >> 1)]);
  save(outline(p), 'bang_loi_nho');
}
save(from(['wwrrww', 'wwwwww', 'wiiiiw', 'wwwwww', 'wiiiww', 'wwwwww', 'vvvvvv'], { w: V[5], i: V[1], r: '#B9373A', v: V[3] }), 'manh_giay');
