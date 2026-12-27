// Hình của Mốc 4, vẽ hẳn bằng mã: cây, cá mùa thu, quán nước, anh Đoàn.
// Chạy: node tools/hinh/moc4.js, rồi mở Godot để nhập hình. Chỉ ghi những tệp có tên ở dưới, không đụng hình nào khác.
const P = require('./png.js'), M = require('./mau.js'), { from, levels, sheet, seedBag } = require('./khung.js'), path = require('path');
const O = M.vien[0], S = M.stone, H = M.laHa, G = M.go, K = M.treKho, file = n => path.join(__dirname, '../../game/art', n + '.png');
const save = (p, n) => p.save(file(n)), art = n => P.load(file(n));

// ---- Cá, mỗi mức đống thêm một con ----
const FISH = {
  ca_bong: [['..#####.....', '.#dfdfd##.##', '#edmmdmmm#f#', '#mmmmmmmmff#', '.#lllll##.##', '..#####.....'], { d: M.vua[0], m: M.vua[2], l: M.vua[4], f: M.vua[1], e: O }],
  ca_chach: [['..##########..', '.#dmdmdmdmdm##', '#emdddddddddf#', '.#lllllllll###', '..#########...'], { d: G[1], m: M.vua[1], l: M.vua[3], f: G[2], e: M.vua[4] }],
};
for (const [id, [rows, colors]] of Object.entries(FISH)) {
  const f = from(rows, colors), g = f.flip(), l = 16 - f.w, b = 16 - f.h, s = new P(64, 16);
  s.put(f, l >> 1, b); s.put(f, 16, b).put(g, 16 + l, b - 4);
  s.put(f, 32, b).put(g, 32 + l, b - 3).put(f, 32 + (l >> 1), b - 7);
  s.put(g, 48 + l, b).put(f, 48, b - 3).put(g, 48 + l, b - 6).put(f, 48 + (l >> 1), 0);
  save(s, 'mon.' + id);
}
// Lươn: mình dài uốn khúc, bụng vàng.
const eel = from(['.....#####....', '.###dbbbbb#...', '#edbbb###bb##.', '#llll#...#bbb#', '.####.....#lb#', '...........##.'], { d: M.goToi[2], b: M.goToi[3], l: M.thoc[2], e: M.vua[5] });
save(levels(eel, [[[1, 10]], [[0, 10], [2, 6]], [[0, 10], [2, 7], [0, 3]], [[0, 10], [2, 7], [0, 4], [2, 0]]]), 'mon.luon');

// ---- Cây ngoài ruộng. Lá bằng dải mùa hạ để không bị đổi màu theo mùa cùng với cỏ ----
const LEAVES = { a: H[1], b: H[2], c: H[3], d: H[4], e: H[5] }, sprout = from(['ed.de', '.dcd.', '..c..', '..b..'], LEAVES);

// Khoai lang, năm hình: dây bò sát đất, lá hình tim, hoa tím nhạt, tới lứa thì củ đội đất nhô lên.
{ const heart = from(['ed.dc', 'dcdcb', '.cbb.', '..a..'], LEAVES), tuber = from(['.###.', '#pqq#', '#rpq#', '.###.'], { p: M.gach[3], q: M.gach[2], r: M.gach[4] });
  const vines = [null, [[2, 10], [8, 11]], [[1, 7], [7, 9], [3, 12], [11, 11]], [[1, 4], [7, 5], [11, 8], [3, 8], [0, 11], [7, 11]], [[1, 1], [7, 2], [11, 5], [4, 5], [0, 7], [8, 8]]];
  save(sheet(5, 16, (c, f) => {
    if (c === 0) { f.put(sprout, 5, 11); return; }
    if (c === 4) f.put(tuber, 1, 11).put(tuber, 10, 12).put(tuber, 5, 12);
    for (const [x, y] of vines[c]) f.set(x + 1, y + 4, H[1]).set(x + 2, y + 4, H[1]).put(heart, x, y);
    if (c === 3) for (const [x, y] of [[6, 3], [13, 6]]) f.rect(x, y, 2, 2, '#F0BE98').set(x, y, '#DE9A72');
  }), 'khoai_lang');
  const one = from(['..#####..', '.#rpppq##', '#rppppqq#', '#pppqpq#.', '.######..'], { p: M.gach[2], q: M.gach[1], r: M.gach[4] });
  save(levels(one, [[[3, 11]], [[0, 11], [7, 10]], [[0, 11], [7, 11], [3, 7]], [[0, 11], [7, 11], [0, 7], [7, 7], [3, 3]]]), 'mon.khoai_lang'); }

// Lạc, năm hình: bụi thấp lá tròn, hoa vàng, tới lứa thì củ lộ quanh gốc.
{ const leaf = from(['.ed.', 'edcb', '.cb.'], LEAVES), pod = from(['.##.##.', '#qp#qp#', '#ppppr#', '.##.##.'], { p: K[3], q: K[5], r: K[2] });
  const bush = [null, [[4, 9], [8, 10], [6, 7]], [[2, 9], [10, 9], [4, 6], [8, 6], [6, 10]], [[1, 8], [11, 8], [3, 5], [9, 5], [6, 3], [5, 8], [8, 9]], [[1, 5], [11, 5], [3, 2], [9, 2], [6, 0], [5, 5], [8, 6]]];
  save(sheet(5, 16, (c, f) => {
    if (c === 0) { f.put(sprout, 5, 11); return; }
    f.rect(7, 9, 2, 6, H[1]);
    for (const [x, y] of bush[c]) f.put(leaf, x, y);
    if (c === 3) for (const [x, y] of [[4, 11], [11, 11], [8, 7]]) f.rect(x, y, 2, 2, '#F2CB58').set(x, y, '#FBE48C');
    if (c === 4) f.put(pod, 0, 11).put(pod, 9, 11).put(pod, 5, 12);
  }), 'lac');
  save(levels(pod, [[[5, 12]], [[1, 12], [8, 12]], [[1, 12], [8, 12], [4, 9]], [[1, 12], [8, 12], [0, 9], [9, 9], [4, 7], [5, 4]]]), 'mon.lac'); }

// Bí đỏ, năm hình như dưa hấu: mầm, bò dây, ra hoa, quả non, quả chín. Hái xong thì về lại lúc ra hoa.
const pumpkin = from(['....#g#...', '..##gg##..', '.#cbacbab#', '#cbabcbaba', '#bbabbbaba', '#bbabbbab#', '.#babbab#.', '..######..'], { a: M.ngoi[3], b: M.ngoi[4], c: M.ngoi[5], g: H[2] });
{ const leaf = from(['.edd.', 'edcdc', 'dcbcb', 'cb.ba', '.a...'], LEAVES), young = from(['.aa.', 'aeda', 'adca', '.aa.'], LEAVES);
  save(sheet(5, 16, (c, f) => {
    if (c === 0) { f.put(sprout, 5, 11); return; }
    for (const [x, y] of [[2, 14], [3, 13], [4, 13], [5, 12], [6, 11], [7, 11], [8, 10], [9, 9], [10, 9], [11, 8]]) f.set(x, y, H[2]);
    f.put(leaf, 0, 9).put(leaf, 6, 6); if (c === 1) return;
    f.put(leaf, 11, 4).put(leaf, 2, 4).put(leaf, 11, 11);
    if (c < 4) for (const [x, y] of c === 2 ? [[7, 3], [7, 13], [14, 9]] : [[14, 9]]) f.rect(x, y, 2, 2, '#F2CB58').set(x + 1, y + 1, '#DDAA38');
    if (c === 3) f.put(young, 6, 11); if (c === 4) f.put(pumpkin, 3, 8); }), 'bi_do'); }
save(levels(pumpkin, [[[3, 8]], [[0, 8], [6, 8]], [[0, 8], [6, 8], [3, 3]], [[0, 8], [6, 8], [0, 3], [6, 3], [3, 0]]]), 'mon.bi_do');

for (const [id, patch, seed] of [['day_khoai', H[4], H[2]], ['hat_lac', M.gach[3], M.gach[1]], ['hat_bi_do', M.ngoi[4], M.vua[4]]]) save(seedBag(patch, seed), 'mon.' + id);

// ---- Quán nước: mái và cột của kho nhỏ, lòng quán sáng hơn, trước quán là cái chõng tre bày ấm chè, bát, lọ kẹo ----
{ const p = art('kho_nho.xong'), IN = 26;
  p.rect(12, IN + 1, 40, 16, M.goToi[1]);                                                    // vách sau trong bóng mái
  for (let x = 14; x < 52; x += 4) p.rect(x, IN + 1, 1, 16, M.goToi[2]);
  p.rect(12, IN + 1, 40, 2, M.goToi[0]);
  p.put(from(['#######', '#rrrrr#', '#ryyyr#', '#rrrrr#', '#######', '.#...#.'], { r: M.ngoi[2], y: M.thoc[4] }), 14, IN + 2);   // tấm vải đỏ treo cửa
  p.put(from(['..#..', '.#k#.', '#yyo#', '#yoy#', '#oyy#', '.#o#.', '..#..'], { k: G[2], y: M.thoc[3], o: M.thoc[2] }), 43, IN + 2);  // nải chuối
  p.rect(8, 35, 48, 13, O).rect(9, 36, 46, 2, K[4]).rect(9, 38, 46, 1, K[2]).rect(9, 39, 46, 8, K[1]);                               // chõng
  for (let x = 10; x < 54; x += 3) p.rect(x, 39, 2, 8, K[3]).rect(x, 39, 1, 8, K[4]);
  p.rect(9, 42, 46, 1, K[1]);
  p.put(from(['...##....', '..#gg#...', '.######.#', '#gGggg##b', '#ggggg#b.', '#ggggg##.', '.#####...'], { g: M.gach[2], G: M.gach[4], b: M.gach[2] }), 24, 30);                                          // ấm đất
  for (const x of [35, 41]) p.put(from(['.####.', '#wwww#', '.#ww#.', '..##..'], { w: M.vua[4] }), x, 33);                         // bát
  p.put(from(['.###.', '#ccc#', '#yry#', '#ryr#', '#yry#', '.###.'], { c: K[3], y: M.thoc[4], r: M.ngoi[4] }), 47, 31);            // lọ kẹo lạc
  p.put(from(['#####', '#ccb#', '#ccb#', '#cbb#', '#bbb#', '.###.'], { c: K[4], b: K[2] }), 14, 31);                               // giỏ ủ ấm
  save(p, 'quan_nuoc.xong'); }
// Đang dựng: nền đất nện, bốn chân cột, bó lá lợp và mấy cây tre.
{ const p = new P(48, 32).rect(0, 0, 48, 32, O).rect(1, 1, 46, 30, M.dat[2]).rect(1, 1, 46, 1, M.dat[4]).rect(1, 30, 46, 1, M.dat[1]);
  for (const [x, y, w] of [[12, 6, 5], [30, 4, 4], [20, 26, 6], [36, 24, 5], [8, 17, 4], [27, 13, 5]]) p.rect(x, y, w, 1, M.dat[x % 3 ? 3 : 1]);
  for (const x of [4, 39]) for (const y of [4, 23]) p.rect(x, y, 5, 5, O).rect(x + 1, y + 1, 3, 3, G[3]).rect(x + 1, y + 1, 3, 1, G[4]);
  const straw = from(['.##########.', '#dccdrcdccd#', '#cbccrbccbc#', '#bcbbrcbbab#', '.##########.'], { a: M.tranh[1], b: M.tranh[2], c: M.tranh[3], d: M.tranh[4], r: K[1] });
  p.put(straw, 12, 11).put(straw, 14, 15);
  const pole = from(['################', '#edddadddaddddb#', '################'], { a: M.tre[1], b: M.tre[2], d: M.tre[3], e: M.tre[5] });
  p.put(pole, 27, 17).put(pole, 25, 19);
  save(p, 'quan_nuoc.nen'); }

// ---- Anh Đoàn: dáng người chơi tóc ngắn, mặt góc cạnh; áo nâu nhạt sờn vai, khăn đỏ buộc trán ----
{ const s = art('nguoi_choi.cat_ngan.goc_canh'), FW = 24, FH = 32, hair = ['#3B2F42', '#51465C', '#2C222F'], shirt = { '#3F5A8C': M.vua[2], '#2D4167': M.vua[1] };
  for (let cy = 0; cy < 4; cy++) for (let cx = 0; cx < 4; cx++) {
    const top = s.crop(cx * FW, cy * FH, FW, FH).box().y;
    for (let y = 0; y < FH; y++) for (let x = 0; x < FW; x++) {
      const px = cx * FW + x, py = cy * FH + y, c = s.get(px, py), row = y - top;
      if (shirt[c]) s.set(px, py, shirt[c]);
      if ((row === 3 || row === 4) && c && c !== O) s.set(px, py, row === 3 ? M.ngoi[3] : M.ngoi[2]);
    }
    if (cy === 1) s.rect(cx * FW + 11, cy * FH + top + 5, 2, 3, M.ngoi[2]);   // đuôi khăn sau gáy
  }
  save(s, 'anh_doan'); }
