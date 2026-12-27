// Hình làng cấp 3 (Mốc 4, đợt ba), vẽ hẳn bằng mã: xưởng, chuồng, lò gạch, cối xay, ao, mương, đường gạch, vật nuôi, ông Gốm, xe đẩy, món mới.
// Chạy: node tools/hinh/cap3.js, rồi mở Godot để nhập hình. Chỉ ghi những tệp có tên ở dưới, không đụng hình nào khác.
const P = require('./png.js'), M = require('./mau.js'), { from, outline, levels } = require('./khung.js'), path = require('path');
const O = M.vien[0], S = M.stone, G = M.go, D = M.goToi, K = M.treKho, B = M.gach, E = M.dat, R = M.tranh, H = M.laHa, N = M.nuoc, file = n => path.join(__dirname, '../../game/art', n + '.png');
const save = (p, n) => p.save(file(n)), art = n => P.load(file(n));
// Bỏ một khúc ở giữa để hình hẹp lại.
const narrow = (p, left, right) => new P(left + right, p.h).put(p, 0, 0, 0, 0, left, p.h).put(p, left, 0, p.w - right, 0, right, p.h);

// ---- Nhà mái tranh, mặt trước mở: lấy mái, bệ, cột của kho chung, lòng nhà thì vẽ riêng ----
const TOP = 37, SILL = 59;
const post = (p, x) => p.rect(x, TOP - 1, 3, SILL - TOP + 1, G[2]).rect(x, TOP - 1, 1, SILL - TOP + 1, G[3]).rect(x + 2, TOP - 1, 1, SILL - TOP + 1, G[1]);
function hut(width, posts, inside) {
  const p = narrow(art('kho_chung.xong'), width / 2, width / 2);
  p.rect(12, TOP, width - 24, SILL - TOP, D[0]);
  inside(p);
  for (const x of posts) post(p, x);
  return p;
}
const wallOf = (p, x, w, dark, light) => { p.rect(x, TOP, w, SILL - TOP, dark); for (let i = x; i < x + w; i += 4) p.rect(i, TOP, 1, SILL - TOP, light); p.rect(x, TOP, w, 2, D[0]); };
const frame = width => narrow(art('kho_chung.khung'), width === 64 ? 28 : 40, width === 64 ? 36 : 40);
const ground = width => { const p = art('kho_chung.nen').rect(12, 17, 46, 16, E[2]); for (const [x, y, w] of [[15, 21, 6], [30, 25, 5], [18, 30, 4]]) p.rect(x, y, w, 1, E[3]); return narrow(p, width / 2, width / 2); };
const straw = from(['.##########.', '#dccdrcdccd#', '#cbccrbccbc#', '#bcbbrcbbab#', '.##########.'], { a: R[1], b: R[2], c: R[3], d: R[4], r: K[1] });

// Chuồng heo: rào tre thấp, máng gỗ, ổ rơm.
save(hut(80, [39], p => {
  wallOf(p, 12, 56, D[1], D[2]);
  p.rect(12, 53, 56, 6, R[2]).rect(12, 53, 56, 1, R[3]);
  for (let x = 13; x < 68; x += 5) p.rect(x, 52 + x % 3, 3, 1, R[4]);
  p.rect(12, 47, 56, 3, O).rect(12, 48, 56, 1, K[4]).rect(12, 54, 56, 3, O).rect(12, 55, 56, 1, K[4]);
  for (let x = 13; x < 67; x += 6) if (x < 22 || x > 32) p.rect(x, 44, 4, 15, O).rect(x + 1, 45, 2, 14, K[3]).rect(x + 1, 45, 1, 14, K[4]);
  p.rect(22, 44, 13, 15, D[0]).rect(22, 55, 13, 4, R[2]).rect(23, 55, 5, 1, R[4]);   // cửa để ngỏ
  p.put(from(['################', '#ddddddddddddcc#', '#aammamaamamaab#', '.#bbbbbbbbbbbb#.', '..############..'], { d: G[4], c: G[3], b: G[2], a: M.thoc[2], m: M.thoc[1] }), 46, 52);
}), 'chuong_heo.xong');

// Chuồng trâu: chấn song gỗ to, đụn rơm cao.
save(hut(80, [39], p => {
  wallOf(p, 12, 56, D[1], D[2]);
  p.rect(12, 55, 56, 4, R[2]).rect(12, 55, 56, 1, R[3]);
  const hay = from(['.......####.......', '.....##eedd##.....', '...##eedddccd##...', '..#eeddcddccdcc#..', '.#eddcdddccdccbc#.', '#eddcddcccdccbccb#', '#ddcddccbccbccbbb#', '#dcdccbccbccbbcbb#', '#cdccbccbccbcbbab#', '##################'], { a: R[0], b: R[1], c: R[2], d: R[3], e: R[4] });
  p.put(hay, 46, 48);
  p.put(from(['..##..', '.#ss#.', '#s..s#', '#s..s#', '.#ss#.', '..##..'], { s: K[3] }), 14, 40);   // cuộn thừng treo vách
  for (const y of [44, 51]) p.rect(12, y, 10, 4, O).rect(12, y + 1, 10, 2, G[2]).rect(12, y + 1, 10, 1, G[4]).rect(42, y, 26, 4, O).rect(42, y + 1, 26, 2, G[2]).rect(42, y + 1, 26, 1, G[4]);
  post(p, 22);
}), 'chuong_trau.xong');

// Xưởng mộc: vách ván, bàn bào có tấm ván và cái cưa, gỗ dựng góc, ghế đang đóng dở.
save(hut(80, [], p => {
  wallOf(p, 12, 56, G[1], D[2]);
  p.put(from(['##########..', '#sssssssss##', '.#s#s#s#s#g#', '..........##'], { s: S[4], g: G[3] }), 18, 40);   // cưa treo vách
  p.put(from(['..##..', '.#ss#.', '.#ss#.', '..#g#.', '..#g#.', '..#g#.', '...#..'], { s: S[3], g: G[4] }), 33, 39);        // đục
  for (const [x, h, c] of [[58, 21, 4], [62, 18, 3], [65, 20, 4]]) p.rect(x - 1, SILL - h, 5, h, O).rect(x, SILL - h + 1, 3, h - 1, G[c]).rect(x, SILL - h + 1, 1, h - 1, G[5]);
  p.rect(28, 48, 28, 4, O).rect(29, 49, 26, 1, G[5]).rect(29, 50, 26, 1, G[4]).rect(31, 52, 3, 7, O).rect(32, 52, 1, 7, G[3]).rect(50, 52, 3, 7, O).rect(51, 52, 1, 7, G[3]).rect(34, 54, 16, 2, G[2]);
  p.rect(34, 45, 17, 3, O).rect(35, 46, 15, 1, G[5]).put(from(['..##...', '.#gg#..', '#gggg##', '#######'], { g: G[3] }), 38, 42);   // ván và cái bào
  for (const [x, y] of [[36, 57], [41, 58], [45, 57], [27, 58]]) p.rect(x, y, 3, 1, G[5]);                                       // phoi bào
  p.put(from(['#####', '#ddd#', '#ccc#', '#####', '#c#c#', '#c#c#', '#c#c#', '#.#.#'], { d: G[5], c: G[4] }), 15, 51);
}), 'xuong_moc.xong');

// Cối xay thóc: hai thớt đá, cán gỗ dài, thúng thóc và thúng gạo hai bên. Không phải cối xay gió.
save(hut(64, [], p => {
  wallOf(p, 12, 40, D[1], D[2]);
  p.put(from(['....############....', '..##eeeeeeeeeedd##..', '.#eeeeeddddeeeeddd#.', '#eeeeedd##ddeeedddd#', '#ceeeeeddddeeedddcb#', '#cccceeeeeedddcccbb#', '#bccbccbccbccbccbbb#', '####################', '#eddddddddddddddccb#', '#ddcddcddcddcddccbb#', '#cccbccbccbccbccbba#', '.#bbbbbbbbbbbbbbaa#.', '..################..'], { a: S[0], b: S[1], c: S[2], d: S[3], e: S[4] }), 22, 45);
  p.rect(33, 40, 3, 9, O).rect(34, 40, 1, 8, G[4]).rect(33, 41, 18, 3, O).rect(34, 42, 16, 1, G[4]);                                 // cán
  const basket = (x, a, b) => p.put(from(['..####..', '.#bbba#.', '#bbbaba#', '########', '#kKkKkK#', '#KkKkKk#', '.######.'], { a, b, k: K[3], K: K[2] }), x, 52);
  basket(13, M.thoc[2], M.thoc[3]); basket(43, M.vua[3], M.vua[5]);
}), 'coi_xay.xong');
for (const [id, w] of [['chuong_heo', 80], ['chuong_trau', 80], ['xuong_moc', 80], ['coi_xay', 64]]) { save(frame(w), id + '.khung'); save(ground(w - 16), id + '.nen'); }

// ---- Lò gạch: nón cụt xây gạch, cửa lò đỏ lửa, gạch xếp bên cạnh ----
const bricks = (p, x, y, w, h, shade = 0) => { for (let j = 0; j < h; j++) for (let i = 0; i < w; i++) { const row = y + j >> 2, joint = (y + j) % 4 === 3 || (x + i + (row % 2) * 3) % 7 === 0; p.set(x + i, y + j, joint ? B[1] : i < w * .3 ? B[4 - shade] : i > w * .75 ? B[2 - shade] : B[3 - shade]); } };
const kiln = height => { const p = new P(64, 48); for (let y = 48 - height; y < 48; y++) { const half = Math.round(10 + y * .32); p.rect(29 - half, y, half * 2, 1, O); if (y < 47) bricks(p, 30 - half, y, half * 2 - 2, 1); } return p; };
const stack = from(['.############', '.#dddcdddcdd#', '#############', '#dddcdddcddd#', '#bbbabbbabbb#', '#############', '#dddcdddcddd#', '#bbbabbbabbb#', '#############'], { a: B[1], b: B[2], c: B[2], d: B[4] });
{ const p = kiln(44);
  p.rect(17, 2, 24, 4, O).rect(18, 3, 22, 2, B[2]).rect(18, 3, 22, 1, B[4]);
  p.rect(11, 20, 36, 3, O).rect(12, 21, 34, 1, B[4]);
  p.put(from(['....######....', '..##bbbbbb##..', '.#bb######bb#.', '#bb#oooooo#bb#', '#b#oorrrroo#b#', '#b#orryyrro#b#', '#b#rryyyyrr#b#', '#b#ryywwyyr#b#', '#b#ryywwyyr#b#', '#b#gkgkgkgk#b#', '##############'], { b: B[4], o: M.ngoi[1], r: M.ngoi[3], y: M.thoc[3], w: M.thoc[5], g: G[2], k: G[1] }), 22, 37);
  p.put(stack, 48, 39); save(p, 'lo_gach.xong'); }
{ const p = kiln(24); p.rect(29 - 17, 25, 34, 2, B[4]); p.put(from(['....######....', '..##oooooo##..', '.#oooooooooo#.', '#oooooooooooo#', '#oooooooooooo#', '#oooooooooooo#', '#oooooooooooo#', '##############'], { o: D[0] }), 22, 40); p.put(stack, 48, 39); save(p, 'lo_gach.khung'); }
{ const p = new P(48, 32).rect(0, 0, 48, 32, O).rect(1, 1, 46, 30, E[2]).rect(1, 1, 46, 1, E[4]); for (let y = 0; y < 26; y++) for (let x = 0; x < 36; x++) { const u = (x - 18) / 17, v = (y - 13) / 12, r = u * u + v * v; if (r <= 1) p.set(x + 2, y + 3, r > .88 ? O : r > .5 ? ((x >> 2) + (y >> 1)) % 3 ? B[3] : B[1] : E[1]); } p.put(stack, 34, 21, 0, 0, 13, 9); save(p, 'lo_gach.nen'); }

// ---- Ao: bờ đá, nước, lá sen, cầu ao bằng tre ở ngay cửa ----
function pond(step) {
  const p = new P(64, 48), oval = (x, y, grow) => { const u = Math.abs(x - 31.5) / (31.5 - grow), v = Math.abs(y - 23.5) / (23.5 - grow); return u ** 3.2 + v ** 3.2; };
  for (let y = 0; y < 48; y++) for (let x = 0; x < 64; x++) {
    if (oval(x, y, 0) > 1) continue;
    const rim = oval(x, y, 1) > 1 || oval(x, y, 5) <= 1 && oval(x, y, 6) > 1;
    if (rim) p.set(x, y, O);
    else if (oval(x, y, 5) > 1) p.set(x, y, step === 0 ? E[(x * 7 + y * 3) % 11 ? 2 : 1] : (x + (y >> 2) * 3) % 8 === 0 || y % 5 === 0 && (x < 6 || x > 57) ? S[1] : y > 24 ? S[3] : S[4]);
    else if (step === 2) p.set(x, y, y < 9 || oval(x, y, 7) > 1 && y < 24 ? N[1] : N[2]);
    else p.set(x, y, oval(x, y, 9) > 1 ? E[1] : E[0]);
  }
  if (step === 1) for (const [x, y, w] of [[18, 30, 14], [34, 24, 12], [22, 20, 9]]) p.rect(x, y, w, 1, N[2]).rect(x + 2, y + 1, w - 4, 1, N[2]);
  if (step < 2) return p;
  for (const [x, y, w] of [[14, 13, 7], [38, 11, 8], [26, 22, 6], [44, 27, 7], [12, 27, 5], [34, 35, 9]]) p.rect(x, y, w, 1, N[3]).rect(x + 2, y + 1, w - 4, 1, N[3]);
  const leaf = from(['..#####..', '.#eddddc#', '#edd.ddcb', '#dddddcc#', '.#cccbb#.', '..#####..'], { b: H[1], c: H[2], d: H[3], e: H[4] }), small = from(['.####.', '#eddc#', '#ddcb#', '.####.'], { b: H[1], c: H[2], d: H[3], e: H[4] });
  leaf.set(4, 2, H[1]);
  for (const [l, x, y] of [[leaf, 40, 14], [small, 49, 20], [leaf, 47, 30], [small, 38, 20], [small, 10, 16], [leaf, 11, 20]]) p.put(l, x, y);
  p.put(from(['..#.#..', '.#pep#.', '#pqeqp#', '#qpppq#', '.#ryr#.', '..###..'], { p: '#F0BE98', q: '#DE9A72', e: '#FFFAE6', r: '#C47450', y: '#FBE48C' }), 51, 24);
  p.rect(17, 33, 14, 15, O); for (let y = 34; y < 47; y += 3) p.rect(18, y, 12, 2, K[3]).rect(18, y, 12, 1, K[4]);
  return p;
}
save(pond(0), 'ao_ca.nen'); save(pond(1), 'ao_ca.khung'); save(pond(2), 'ao_ca.xong');

// ---- Mương và đường gạch: mười sáu hình, số thứ tự là tổng các cạnh có nối: trên 1, phải 2, dưới 4, trái 8 ----
const joined = draw => { const s = new P(256, 16); for (let m = 0; m < 16; m++) { const f = new P(16, 16); draw(f, m & 1, m & 2, m & 4, m & 8); s.put(f, m * 16, 0); } return s; };
const channel = wet => joined((f, up, right, down, left) => {
  const inside = (x, y, g) => x >= 5 - g && x <= 10 + g && y >= 5 - g && y <= 10 + g || up && x >= 5 - g && x <= 10 + g && y < 8 || down && x >= 5 - g && x <= 10 + g && y > 7 || left && y >= 5 - g && y <= 10 + g && x < 8 || right && y >= 5 - g && y <= 10 + g && x > 7;
  for (let y = 0; y < 16; y++) for (let x = 0; x < 16; x++) {
    if (inside(x, y, 0)) f.set(x, y, !wet ? E[1] : inside(x, y - 1, 0) || y === 0 ? N[2] : N[1]);
    else if (inside(x, y, 2)) f.set(x, y, (x * 5 + y * 3) % 7 === 0 ? S[2] : y > 8 ? S[3] : S[4]);
    else if (inside(x, y, 3)) f.set(x, y, S[1]);
  }
  if (wet) { if (left || right) f.rect(left ? 2 : 8, 8, 4, 1, N[3]); if (up || down) f.rect(7, up ? 3 : 11, 1, 3, N[3]); }
});
save(channel(true), 'muong_nuoc.xong'); save(channel(false), 'muong_nuoc.nen');
save(joined((f, up, right, down, left) => {
  for (let y = 0; y < 16; y++) for (let x = 0; x < 16; x++) { const row = y >> 2, joint = y % 4 === 3 || (x + (row % 2) * 4) % 8 === 7, tone = ((x + (row % 2) * 4 >> 3) * 5 + row * 3) % 7; f.set(x, y, joint ? B[2] : tone === 0 ? B[4] : B[3]); }
  if (!up) f.rect(0, 0, 16, 1, B[1]); if (!down) f.rect(0, 15, 16, 1, B[1]); if (!left) f.rect(0, 0, 1, 16, B[1]); if (!right) f.rect(15, 0, 1, 16, B[1]);
  for (const [a, b, x, y] of [[up, left, 0, 0], [up, right, 15, 0], [down, left, 0, 15], [down, right, 15, 15]]) if (!a && !b) f.set(x, y, null);
}), 'duong_gach.xong');

// ---- Vật nuôi ----
const PIG = { p: M.da[2], q: M.da[1], r: M.da[3], d: M.da[0], e: O };
save(new P(24, 16).put(from([
  '................##..##', '......########.#qq##q#', '....##rrrrrrrr##qpppq#', '#..#rrrpppppppprpppppp#', '.##rrpppppppppppprpepp##', '#.#rppppppppppppppppppqq', '..#pppppppppppppppppqdqd', '..#pppppppppppppqpppqqqq', '..#qppppppppppppqqpppp##', '..#qqppppppppppqqqqqq#..', '...#qqqqqqqqqqqqqq###...', '....#qp##qq##qp##qq#....', '....#q#.#q#.#q#..#q#....', '....###.###.###..###....'], PIG), 0, 2), 'heo');
const DUCK = { w: M.vua[5], v: M.vua[4], s: M.vua[2], y: M.ngoi[4], g: M.vua[3], e: O };
save(new P(16, 16).put(from(['........####..', '.......#wwww#.', '.......#wwewyy', '#......#wwwwy#', '##....##wwv#..', '#w####wwwwv#..', '#wwvvvvwwwv#..', '.#wsvvvswwv#..', '.#vwsssswvg#..', '..#gvvvvvg#...', '...########...', '....#y##y#....'], DUCK), 1, 4), 'vit');
// Trâu: dáng con trâu kéo xe đang có, bỏ xe, thêm thân cho đủ 32 × 24.
const BUFF = { a: S[0], b: '#2E1A14', c: S[1], h: S[4], g: S[2], e: '#FFF3CB' };
save(new P(32, 24).put(from([
  '....................##......##.', '...................#hh#....#hh#', '...................#h#......#h#', '...................#hh######hh#', '....###########.....#hhaaaahh#.', '..##ccccccccccc####.##aaaaaa##.', '.#aacccccccccccccaa#aaaaaaaaaa#', '#aaaaacccccccaaaaaaaa#aeaaaea#.', '#aaaaaaaaaaaaaaaaaaaa.#aaaaaa#.', '#baaaaaaaaaaaaaaaaaaa#.#aaaa#..', '#b#aaaaaaaaaaaaaaaaab#.#gggg#..', '#b#aaaaaaaaaaaaaaaabb#.#gbbg#..', '#b#baaaaaaaaaaaaaabbb#..####...', '#b##bbaaaaaaaabbbbbb#..........', '.#.#bbb##bbbbb##bbbb#..........', '...#ab#..#ab#.#ab#ab#..........', '...#ab#..#ab#.#ab#ab#..........', '...#ab#..#ab#.#ab#ab#..........', '...#cc#..#cc#.#cc#cc#..........', '...####..####.#######..........'].map(r => r.replace('aaaaaaaa.#', 'aaaaaaaaa#')), BUFF), 0, 4), 'trau');

// ---- Xe đẩy: thùng gỗ một bánh, hai càng ----
save(from(['##..............##', '#g##############g#', '.#GGGGGGGGGGGGGG#.', '.#gdggdggdggdggd#.', '.#gggggggggggggg#.', '..##############..', '...#..##kk##..#...', '...#.#kKKKKk#.#...', '...#.#kKooKk#.#...', '.....#kKKKKk#.....', '......######......'], { G: G[4], g: G[3], d: G[2], k: G[1], K: G[2], o: S[3] }), 'xe_day');

// ---- Món mới, bốn mức ----
const sack = (cloth, patch) => from(['..#rr#..', '.#cbbc#.', '#dccccb#', '#dcppcb#', '#dcppcb#', '#ccccbb#', '.######.'], { d: cloth[4], c: cloth[3], b: cloth[2], r: K[1], p: patch });
const piles = [[[4, 9]], [[0, 9], [8, 9]], [[0, 9], [8, 9], [4, 4]], [[0, 9], [8, 9], [4, 5], [1, 1], [8, 1]].slice(0, 5)];
save(levels(sack(M.vua, M.vua[5]), piles), 'mon.gao');
save(levels(sack(K, R[3]), piles), 'mon.cam');
const chair = from(['#####...', '#g#g#...', '#g#g#...', '#######.', '#GGGGGg#', '########', '#g#..#g#', '#g#..#g#', '###..###'], { G: G[4], g: G[3] });
const table = from(['###########', '#GGGGGGGGG#', '###########', '.#g#...#g#.', '.#g#...#g#.', '.#g#...#g#.', '.###...###.'], { G: G[5], g: G[3] });
save(levels(chair, [[[4, 7]], [[0, 7], [8, 7]], [], []]).put(table, 34, 9).put(chair, 36, 0).put(table, 50, 9).put(chair, 48, 0).put(chair, 56, 0), 'mon.ban_ghe');
const egg = from(['.##.', '#ec#', '#cb#', '#bb#', '.##.'], { e: '#E6F5EC', c: '#B0D6D8', b: '#79B0C6' });
save(levels(egg, [[[6, 11]], [[3, 11], [9, 11]], [[1, 11], [6, 11], [11, 11], [4, 8], [9, 8]], [[0, 11], [4, 11], [8, 11], [12, 11], [2, 8], [6, 8], [10, 8], [4, 5], [8, 5]]]), 'mon.trung_vit');
const lotus = from(['...#.#...', '..#pep#..', '#.#eqe#.#', 'p#qeeeq#p', '#pqpepqp#', '.#rqyqr#.', '..#####..', '....g....', '....g....'], { p: '#F0BE98', q: '#DE9A72', e: '#FFFAE6', r: '#C47450', y: '#FBE48C', g: H[2] });
save(levels(lotus, [[[3, 7]], [[0, 7], [7, 7]], [[0, 7], [7, 7], [3, 3]], [[0, 7], [7, 7], [0, 1], [7, 1], [3, 4]]]), 'mon.hoa_sen');
{ const heap = from(['......##......', '....##dc##....', '...#dccbcc#...', '..#dcgcccbb#..', '.#dcccbccgcb#.', '#dcbcccccbcbb#', '##############'], { d: E[1], c: G[2], b: G[1], g: R[3] }); save(new P(16, 16).put(heap, 1, 9), 'mon.phan_bon'); }

// ---- Ông Gốm: dáng chú Kha, tóc và râu bạc, áo vàng đất ----
{ const s = art('chu_kha'), FW = 24, FH = 32, skin = new Set(M.da), hair = { '#3B2F42': S[2], '#51465C': S[4], '#2C222F': S[1] }, shirt = { '#7E3B2A': M.vach[1], '#51261E': M.vach[0], '#A5553A': M.vach[2] };
  const old = s.crop(0, 0, s.w, s.h);
  for (let cy = 0; cy < 4; cy++) for (let cx = 0; cx < 4; cx++) {
    const top = old.crop(cx * FW, cy * FH, FW, FH).box().y;
    for (let y = 0; y < FH; y++) for (let x = 0; x < FW; x++) {
      const px = cx * FW + x, py = cy * FH + y, c = old.get(px, py), row = y - top;
      const eye = row > 3 && row < 9 && skin.has(old.get(px, py + 1)) && (skin.has(old.get(px - 1, py)) || skin.has(old.get(px + 1, py)));
      if (row < 10 && hair[c] && !eye) s.set(px, py, hair[c]);
      if (shirt[c]) s.set(px, py, shirt[c]);
    }
    const b = [[[9, 9, 5, 1], [10, 10, 3, 2]], null, [[7, 9, 3, 1], [7, 10, 2, 2]], [[14, 9, 3, 1], [15, 10, 2, 2]]][cy];
    if (b) for (const [x, y, w, h] of b) s.rect(cx * FW + x, cy * FH + top + y, w, h, S[5 - (h > 1 ? 1 : 0)]);
  }
  save(s, 'ong_gom'); }
// Nắm đất trên tay: tung lên thì tròn, nhấn xuống thì bẹt. Hai cột, bốn hàng như mọi công cụ.
{ const s = new P(48, 96), ball = from(['.###.', '#dcc#', '#ccb#', '.###.'], { d: B[3], c: B[1], b: B[0] }), flat = from(['.#####.', '#dcccb#', '.#####.'], { d: B[3], c: B[1], b: B[0] });
  for (let y = 0; y < 4; y++) s.put(ball, 10, y * 24 + 8).put(flat, 24 + 9, y * 24 + 13);
  save(s, 'dang.nhao_dat'); }
