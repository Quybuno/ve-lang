// Hình của Mốc 3, vẽ hẳn bằng mã: cá, cua, ốc, cần câu, phao, biển gỗ, chậu hoa, ghế, và công cụ trên tay khi làm việc.
// Chạy: node tools/hinh/moc3.js, rồi mở Godot để nhập hình. Chỉ ghi những tệp có tên ở dưới, không đụng hình nào khác.
const P = require('./png.js'), M = require('./mau.js'), path = require('path'), O = M.vien[0], S = M.stone, G = M.go;
const save = (p, n) => p.save(path.join(__dirname, '../../game/art', n + '.png'));

// Vẽ từ chữ: mỗi ký tự một điểm ảnh, dấu chấm là trống.
const from = (rows, colors) => { const p = new P(Math.max(...rows.map(r => r.length)), rows.length); rows.forEach((r, y) => [...r].forEach((c, x) => { if (c !== '.') p.set(x, y, c === '#' ? O : colors[c]); })); return p; };
// Viền 1 px quanh mọi thứ đã vẽ.
const outline = p => { const o = new P(p.w, p.h).put(p, 0, 0); for (let y = 0; y < p.h; y++) for (let x = 0; x < p.w; x++) if (!p.get(x, y) && [[1, 0], [-1, 0], [0, 1], [0, -1]].some(([a, b]) => p.get(x + a, y + b))) o.set(x, y, O); return o; };
// Bốn mức của đống hàng cạnh nhau: mỗi mức là danh sách góc trên trái của từng con, vẽ từ sau ra trước.
const levels = (one, places) => { const s = new P(64, 16); places.forEach((list, i) => list.forEach(([x, y]) => s.put(one, i * 16 + x, y))); return s; };

// Cá: đầu quay trái. d lưng, m thân, l bụng, e mắt, f vây.
const FISH = {
  ca_ro: [['...####....', '..#dddf#.##', '.#emddmm#f#', '.#mmmmmmff#', '..#lllm#.##', '...####....'], { d: M.tre[1], m: '#6B7434', l: M.thoc[2], f: M.tre[2], e: M.vua[4] }],
  ca_diec: [['...#####...', '..#ddddd#.#', '.#emmmmmm#f', '.#mlmlmmmff', '..#lllll#.#', '...#####...'], { d: S[1], m: S[3], l: S[5], f: S[2], e: M.vien[0] }],
  ca_chep: [['...#####....', '..#ddfdd#.##', '.#emmmmmm#f#', '#lmmdmdmmff#', '.#llmmmmm#f#', '..#######.##'], { d: M.ngoi[2], m: M.ngoi[4], l: M.ngoi[5], f: M.ngoi[3], e: M.vien[0] }],
  ca_me: [['....#####...', '..##ddddd#.#', '.#emmmmmmm#f', '#lmlmlmmmmff', '.#llllllm#.#', '..#######...'], { d: S[2], m: S[4], l: S[5], f: S[3], e: M.vien[0] }],
  ca_qua: [['..#########..#', '##ddfddfdddd#f', '#emmdmmdmmmmff', '#llllmlllmmm#f', '.##########..#'], { d: M.vien[0], m: M.vua[0], l: M.vua[2], f: M.vua[1], e: M.vua[4] }],
  ca_tre: [['#..#######...', '.##dddddddd##', '#.#emmmmmmmf#', '.#lllllmmmm##', '#..########..'], { d: M.goToi[1], m: M.goToi[2], l: M.vua[1], f: M.goToi[3], e: M.vua[4] }],
};
for (const [id, [rows, colors]] of Object.entries(FISH)) {
  const f = from(rows, colors), g = f.flip(), h = f.h, l = 16 - f.w, b = 16 - h, s = new P(64, 16);
  s.put(f, l >> 1, b); s.put(f, 16, b).put(g, 16 + l, b - 4);
  s.put(f, 32, b).put(g, 32 + l, b - 3).put(f, 32 + (l >> 1), b - 7);
  s.put(g, 48 + l, b).put(f, 48, b - 3).put(g, 48 + l, b - 6).put(f, 48 + (l >> 1), 0);
  save(s, 'mon.' + id);
}

const crab = from(['.##...##.', '#ab#.#ab#', '.##e#e##.', '.#abbba#.', '#.#aaa#.#', '.#.###.#.'], { a: M.ngoi[2], b: M.ngoi[4], e: M.vua[4] });
save(levels(crab, [[[3, 10]], [[0, 10], [7, 10]], [[0, 10], [7, 10], [3, 5]], [[0, 10], [7, 10], [0, 5], [7, 5], [3, 0]]]), 'mon.cua');
const snail = from(['..##..', '.#bc#.', '#bab#.', '#abba#', '.####.'], { a: M.goToi[2], b: M.goToi[4], c: M.goToi[5] });
save(levels(snail, [[[5, 11]], [[2, 11], [8, 11]], [[2, 11], [8, 11], [5, 7]], [[0, 11], [5, 11], [10, 11], [2, 7], [8, 7], [5, 3]]]), 'mon.oc');

// Chỗ cua ngoài ruộng nước: con cua nhô lên cạnh hang, có gợn nước. Chỗ ốc trên cát: hai con ốc và vệt bò.
save(new P(16, 16).rect(3, 12, 10, 1, '#D8EBD0').rect(1, 10, 2, 1, '#D8EBD0').rect(13, 9, 2, 1, '#D8EBD0').put(crab, 4, 5), 'cho_cua');
save(new P(16, 16).rect(3, 8, 5, 1, M.dat[3]).rect(2, 9, 2, 1, M.dat[3]).rect(7, 13, 5, 1, M.dat[3]).put(snail, 7, 3).put(snail.flip(), 2, 9), 'cho_oc');

// Phao: trái là đang nổi, phải là đang chìm.
save(new P(12, 6).put(from(['..#...', '.#r#..', '#rrr#.', '#www#.', '.###..'], { r: M.ngoi[2], w: M.vua[4] }), 0, 0).put(from(['.wwww.', 'w.##.w', '.wwww.'], { w: M.nuoc[4] }), 6, 2), 'phao');

// Chậu hoa mười giờ.
save(from(['...##.##..', '..#rr#yr#.', '.##ry#rr##', '#rr##g##y#', '#yr#gGg#r#', '.##gGgGg#.', '..######..', '..#cbbb#..', '..#cbba#..', '...####...'], { r: '#B9373A', y: '#F5C645', g: M.la[3], G: M.la[4], a: M.gach[1], b: M.gach[2], c: M.gach[4] }), 'chau_hoa');

// Ghế đẩu tre.
save(from(['.############.', '#cccccccccccb#', '#bbbbbbbbbbba#', '.############.', '.#a#......#a#.', '.#a#......#a#.', '.###......###.'], { a: M.treKho[1], b: M.treKho[3], c: M.treKho[4] }), 'ghe');

// Biển gỗ: 4 px mép trái, 16 px lặp lại cho mỗi món, 4 px mép phải. Bốn hàng trên cùng là dây treo.
{ const p = new P(24, 22), rope = M.treKho[3]; p.rect(0, 4, 24, 18, O).rect(1, 5, 22, 16, G[4]).rect(1, 5, 22, 1, G[5]).rect(1, 20, 22, 1, G[3]).rect(1, 12, 22, 1, G[3]);
  for (const x of [1, 21]) p.rect(x, 0, 2, 5, O).rect(x, 0, 1, 5, rope).set(x, 6, G[1]); save(p, 'bien_go'); }

// Công cụ trên tay: khung 24 × 24, tay cầm ở giữa. Hai cột: giơ lên, bổ xuống. Bốn hàng như hình người: quay xuống, lên, trái, phải.
const HAND = 12, WAYS = [[[0.25, -1], [0.15, 1]], [[0.35, -1], [0.15, -0.8]], null, [[0.55, -1], [0.85, 0.55]]];
const tool = draw => { const s = new P(48, 96); WAYS.forEach((pair, r) => pair?.forEach(([a, b], c) => {
  const n = Math.hypot(a, b), u = [a / n, b / n], v = r === 3 ? [-u[1], u[0]] : [Math.abs(u[1]), u[0]], f = new P(24, 24);   // u dọc cán, v về phía lưỡi
  const dot = (along, side, color) => f.set(Math.round(HAND + u[0] * along + v[0] * side), Math.round(HAND + u[1] * along + v[1] * side), color);
  const bar = (a0, a1, s0, s1, color) => { for (let i = a0; i <= a1; i += 0.25) for (let j = s0; j <= s1; j += 0.25) dot(i, j, color); };
  draw({ f, bar, dot, hit: c === 1, row: r }); const g = outline(f); s.put(g, c * 24, r * 24); if (r === 3) s.put(g.flip(), c * 24 - 1, 2 * 24); })); return s; };
const handle = (t, to, from = -2) => t.bar(from, to, 0, 0, G[4]);
const axe = tool(t => { handle(t, 9); t.bar(6, 9, 1, 3, S[3]); t.bar(5.5, 9.5, 4, 4, S[5]); });
const hoe = tool(t => { handle(t, 9); t.bar(8.5, 9.5, -1, 0, G[1]); t.bar(8.5, 9.5, 1, 5, S[2]); t.bar(9.5, 9.5, 2, 5, S[4]); });
const sickle = tool(t => { handle(t, 3, -1); for (let k = 0; k <= 1; k += 0.04) { const a = Math.PI * k; t.dot(4 + 3 * (1 - Math.cos(a)), 3.4 * Math.sin(a), S[k > 0.5 ? 5 : 3]); } });
const hammer = tool(t => { handle(t, 5, -1); t.bar(5, 7, -2, 2, S[2]); t.bar(5, 5, -2, 2, S[4]); });
const broom = tool(t => { handle(t, 6, -5); t.bar(6, 6.5, -1, 1, M.ngoi[2]); t.bar(7, 10, -2, 2, M.tranh[4]); t.bar(9, 10, -2, -2, M.tranh[2]); t.bar(8, 10, 0.5, 0.5, M.tranh[2]); });
const rake = tool(t => { handle(t, 9, -4); t.bar(9, 9.5, -4, 4, G[2]); for (const j of [-4, -1.3, 1.3, 4]) t.bar(10, 10.5, j, j, G[4]); });
// Đồ bưng trước ngực thì luôn đứng thẳng, bổ xuống là nghiêng đổ ra.
const held = (rows, colors, spill) => tool(({ f, hit, row }) => { const p = from(rows, colors), x = row === 3 ? 13 : 7 - (p.w >> 1), y = 11 + (hit ? 2 : 0); f.put(p, x, y);   // tay vẽ lệch 5 px sang phải, nên đồ bưng lùi lại cho giữa ngực
  if (hit && spill && row !== 1) for (const [a, b] of [[1, 1], [3, 3], [5, 1], [7, 4]]) f.set(Math.min(22, x + a), y + p.h + b, spill); });
const bucket = held(['waaaaw', 'gcccbg', 'gccbbg', '.gcbg.'], { w: G[1], a: M.nuoc[3], g: G[2], b: G[3], c: G[4] }, M.nuoc[4]);
const basket = held(['yYyYyYy', 'bcbcbca', 'cbcbcba', '.bcbca.'], { y: M.thoc[3], Y: M.thoc[4], a: M.treKho[1], b: M.treKho[3], c: M.treKho[4] }, M.thoc[3]);
const creel = held(['.b...b.', '.bbbbb.', 'cbcbcba', 'bcbcbca', '.bcbca.'], { a: M.treKho[1], b: M.treKho[2], c: M.treKho[4] }, null);
const USES = { chat_cay: axe, cat_co: sickle, gat: sickle, dao_dat: hoe, don_nen: hoe, cham_ruong: hoe, tuoi: bucket, gieo: basket, cho_an: basket, rai_thoc: basket, bat: creel, phoi: rake, deo_go: hammer, phu_dung: hammer, dung_nha: hammer, quet_san: broom };
for (const [action, p] of Object.entries(USES)) save(p, 'dang.' + action);

// Cần câu, mỗi khung 24 × 48, tay cầm ở (12, 24): quay xuống, lên, trái, phải. Ngọn cần ở đúng chỗ mã buộc dây, StandingView.RodTip.
{ const s = new P(24, 192); [[4, 4], [3, -19], [-10, -11], [10, -11]].forEach(([x, y], r) => { const f = new P(24, 48), n = Math.max(Math.abs(x), Math.abs(y)) * 2;
  for (let i = -4; i <= n; i++) { const k = i / n; f.set(Math.round(12 + x * k), Math.round(24 + y * k), M.treKho[i < n / 3 ? 2 : 4]); } s.put(outline(f), 0, r * 48); }); save(s, 'can_cau'); }

// Cây bưởi đang mùa hoa: tán là mấy cụm lá tròn sáng ở trên bên trái, chấm hoa trắng. Nền 32 × 32, tán đua 8 px mỗi bên và 16 px phía trên.
{ const p = new P(48, 48), L = M.la, blobs = [[12, 21, 11], [36, 21, 11], [24, 12, 11], [32, 28, 9], [17, 28, 9], [24, 22, 10]];
  p.rect(20, 32, 8, 14, G[2]).rect(20, 32, 3, 14, G[3]).rect(26, 32, 2, 14, G[1]).rect(17, 44, 4, 3, G[2]).rect(27, 44, 4, 3, G[1]);
  for (const [cx, cy, r] of blobs) for (let y = -r; y <= r; y++) for (let x = -r; x <= r; x++) { if (x * x + y * y > r * r) continue; const s = Math.hypot(x + r * 0.35, y + r * 0.45) / r + ((x * 7 + y * 13 + x * y) & 3) * 0.05; p.set(cx + x, cy + y, L[s < 0.35 ? 5 : s < 0.72 ? 4 : s < 1.12 ? 3 : s < 1.42 ? 2 : 1]); }
  for (const [x, y] of [[15, 9], [27, 6], [9, 17], [21, 15], [34, 13], [40, 20], [14, 26], [29, 23], [24, 31], [36, 29], [5, 23]]) p.rect(x, y, 2, 2, M.vua[4]).set(x + 1, y + 1, M.vua[3]);
  const o = outline(p); for (let y = 0; y < 48; y++) for (let x = 0; x < 48; x++) if (o.get(x, y) === O && y < 37) o.set(x, y, L[0]); save(o, 'cay_buoi.xong'); }

// Hàng rào tre: cọc đứng, hai thanh ngang buộc lạt. Rộng đúng ba ô để hai đoạn đặt cạnh nhau thì liền.
{ const p = new P(48, 20), T = M.treKho; for (const y of [6, 12]) p.rect(0, y, 48, 4, O).rect(0, y + 1, 48, 1, T[4]).rect(0, y + 2, 48, 1, T[2]);
  for (let x = 1; x < 48; x += 8) { const top = x % 16 === 1 ? 1 : 2; p.rect(x, top, 6, 19 - top, O).rect(x + 1, top + 1, 4, 18 - top, T[3]).rect(x + 1, top + 1, 1, 18 - top, T[5]).rect(x + 4, top + 1, 1, 18 - top, T[2]).rect(x + 1, 10, 4, 1, T[1]).rect(x, 19, 6, 1, O); } save(p, 'hang_rao_tre.xong'); }

const pole = from(['.##############.', '#cbbabbbabbbabb#', '.##############.'], { a: M.tre[1], b: M.tre[3], c: M.tre[5] });
save(levels(pole, [[[0, 13]], [[0, 13], [0, 11]], [[0, 13], [0, 11], [0, 9]], [[0, 13], [0, 11], [0, 9], [0, 7], [0, 5]]]), 'mon.tre');
save(new P(16, 16).put(outline(from(['..........', '....cc.bb.', '.cc.bbbba.', '.bbbbbba..', '..bba.a...', '...ggaa...', '....g.....', '..eeeeee..', '..edddde..', '...eddd...', '...eddd...', '..........'], { a: M.la[1], b: M.la[3], c: M.la[4], g: G[3], d: M.gach[2], e: M.gach[4] })), 3, 4), 'mon.cay_giong_buoi');
save(new P(16, 16).put(outline(from(['..........', '.bbbbbbbb.', '.bcccccca.', '.rrrrrrrr.', '.bccggcca.', '.bcggGgca.', '.bccggcca.', '.baaaaaaa.', '..........'], { a: M.voi[2], b: M.voi[4], c: M.voi[3], r: M.ngoi[2], g: M.la[2], G: M.la[4] })), 3, 7), 'mon.che');

// Chum nước sành, miệng đầy nước; đem về kho thì là cái chum không.
const jar = water => from(['...######...', '..#ghhhhg#..', water ? '.#gwwWwwwg#.' : '.#gddddddg#.', '.##gggggg##.', '.#ccbbbbaa#.', '#cccbbbbbaa#', '#ccbbbbbbaa#', '#cbbbbbbbaa#', '#bggggggggg#', '#bbbbbbbaaa#', '.#bbbbbaaa#.', '.#abbbaaaa#.', '..#aaaaaa#..', '...######...'],
  { a: M.goToi[1], b: M.goToi[2], c: M.goToi[4], g: M.goToi[3], h: M.goToi[4], w: M.nuoc[2], W: M.nuoc[4], d: M.goToi[0] });
save(new P(16, 16).put(jar(true), 2, 2), 'chum_nuoc.xong'); save(new P(16, 16).put(jar(false), 2, 2), 'mon.chum');

// Mùa hạ. Cây vẽ bằng dải lá mùa hạ, vì Pictures chỉ đổi màu cây cỏ có sẵn từ xuân.
const H = M.laHa;
// Tôm: thân cong, râu dài. Mỗi mức thêm mấy con.
const shrimp = from(['#......##.', '.#.####bb#', '..#abab#c#', '.#abab##..', '#ea##.....', '.##.......'], { a: M.ngoi[4], b: M.ngoi[5], c: M.ngoi[3], e: M.vien[0] });
save(levels(shrimp, [[[3, 10]], [[0, 10], [6, 9]], [[0, 10], [6, 10], [3, 6]], [[0, 10], [6, 10], [0, 6], [6, 5], [3, 2]]]), 'mon.tom');

// Cây ngoài ruộng: mỗi hình một khung 16 px, lá viền bằng bậc tối của dải lá như các cây khác.
const sheet = (columns, h, draw) => { const s = new P(columns * 16, h); for (let c = 0; c < columns; c++) { const f = new P(16, h); draw(c, f); s.put(f, c * 16, 0); } return s; };
const LEAVES = { a: H[1], b: H[2], c: H[3], d: H[4], e: H[5] };

// Rau muống trên ruộng nước, bốn hình: mới cấy, gốc vừa cắt, đang lên, cắt được. Lá hình mũi tên, có gợn nước dưới gốc.
{ const small = from(['.d.', 'dca', 'b.a'], LEAVES), big = from(['..e..', '.edc.', 'eddcb', 'dc.ba', 'b...a'], LEAVES);
  const plants = [[[3, 13, 0], [10, 14, 0]], [[1, 14, 0], [6, 13, 0], [11, 14, 0]], [[6, 5, 1], [1, 8, 1], [10, 8, 1], [4, 12, 0], [9, 12, 0]], [[6, 0, 1], [1, 3, 1], [11, 3, 1], [4, 6, 1], [8, 7, 1], [0, 10, 1], [11, 10, 1], [6, 12, 0]]];
  save(sheet(4, 20, (c, f) => { f.rect(1, 18, 5, 1, '#D8EBD0').rect(9, 19, 5, 1, '#D8EBD0');
    for (const [x, y, k] of plants[c]) { for (let i = y + 2; i < 19; i++) f.set(x + (k ? 2 : 1), i, H[i % 3 ? 3 : 1]); }
    for (const [x, y, k] of plants[c]) f.put(k ? big : small, x, y); }), 'rau_muong'); }

// Dưa hấu bò sát đất, năm hình: nảy mầm, bò dây, ra hoa, đậu quả non, quả chín.
const melon = from(['...####...', '.##cbcb##.', '#cbabcabc#', '#babcbabb#', '#bacbbabb#', '#babbcaba#', '.##abab##.', '...####...'], { a: H[1], b: H[3], c: H[5] });
{ const leaf = from(['.ed..', 'eddc.', 'dcdcb', '.cb.b', '..a..'], LEAVES), young = from(['.aa.', 'aeca', 'acba', '.aa.'], LEAVES);
  save(sheet(5, 16, (c, f) => {
    if (c === 0) { f.put(from(['ed.de', '.dcd.', '..c..', '..b..'], LEAVES), 5, 11); return; }
    for (const [x, y] of [[3, 14], [4, 13], [5, 12], [6, 12], [7, 11], [8, 10], [9, 10], [10, 9], [11, 8]]) f.set(x, y, H[2]);
    f.put(leaf, 1, 10).put(leaf, 6, 7); if (c === 1) return;
    f.put(leaf, 10, 4).put(leaf, 2, 5).put(leaf, 11, 11);
    if (c < 4) for (const [x, y] of c === 2 ? [[7, 5], [8, 13], [14, 9]] : [[14, 9]]) f.rect(x, y, 2, 2, '#F2CB58').set(x, y, '#FBE48C');
    if (c === 3) f.put(young, 6, 11); if (c === 4) f.put(melon, 3, 8); }), 'dua_hau'); }
save(levels(melon, [[[3, 8]], [[0, 8], [6, 8]], [[0, 8], [6, 8], [3, 3]], [[0, 8], [6, 8], [0, 3], [6, 3], [3, 0]]]), 'mon.dua_hau');

// Mớ rau muống buộc lạt.
const bunch = from(['.##.##.##.', '#cb#bc#cb#', '#bcbcbbcb#', '.#bbabbb#.', '..#tttt#..', '..#dede#..', '.#dedede#.', '..######..'], { a: H[1], b: H[3], c: H[4], t: M.treKho[4], d: H[2], e: H[5] });
save(levels(bunch, [[[3, 8]], [[0, 8], [6, 8]], [[0, 8], [6, 8], [3, 4]], [[0, 8], [6, 8], [0, 3], [6, 3], [3, 0]]]), 'mon.rau_muong');
// Túi hạt: dùng lại túi hạt đậu, đổi màu miếng vải dán.
for (const [id, patch, seed] of [['hat_rau_muong', H[3], H[4]], ['hat_dua_hau', M.ngoi[3], M.vien[0]]]) {
  const p = P.load(path.join(__dirname, '../../game/art/mon.hat_dau_nanh.png')), green = ['#96C480', '#639A64'];
  for (let y = 0; y < p.h; y++) for (let x = 0; x < p.w; x++) { const i = green.indexOf(p.get(x, y)); if (i >= 0) p.set(x, y, [patch, seed][i]); }
  save(p, 'mon.' + id);
}

const art = n => P.load(path.join(__dirname, '../../game/art', n + '.png')), may = art('co_may'), FW = 24, FH = 32;
// Đội nón của cô Mây lên một khung hình người. Nâng nón lên cho hở mặt, và bỏ bớt hai hàng giữa nón để người không cao thêm.
const wearHat = (s, cx, cy) => {
  const from = may.crop(cx * FW, cy * FH, FW, FH), top = from.box().y, isHat = c => ['#865A2B', '#BD8A45', '#E2B765', '#F7DC97', '#FFF3CB'].includes(c);
  for (let y = 0; y < FH; y++) for (let x = 0; x < FW; x++) {
    const c = from.get(x, y), row = y - top, edge = c === O && [[1, 0], [-1, 0], [0, 1], [0, -1]].some(([a, b]) => isHat(from.get(x + a, y + b)));
    if ((isHat(c) || edge) && row !== 3 && row !== 5) s.set(cx * FW + x, cy * FH + y - 3 + (row < 3 ? 2 : row < 5 ? 1 : 0), c);
  }
};
const frames = f => { for (let cy = 0; cy < 4; cy++) for (let cx = 0; cx < 4; cx++) f(cx, cy); };

// Bác Điền: dáng chú Kha, áo nghệ bạc màu, tóc muối tiêu, đội nón.
{
  const kha = art('chu_kha'), s = new P(kha.w, kha.h);
  const shirt = { '#51261E': M.tranh[1], '#7E3B2A': M.tranh[2], '#A5553A': M.tranh[3] }, hair = { '#2C222F': S[0], '#3B2F42': S[1], '#51465C': S[2] };
  frames((cx, cy) => {
    const head = kha.crop(cx * FW, cy * FH, FW, FH), top = head.box().y;
    for (let y = 0; y < FH; y++) for (let x = 0; x < FW; x++) { const c = head.get(x, y); if (c) s.set(cx * FW + x, cy * FH + y, (y < top + 11 ? hair[c] : shirt[c]) || (y >= top + 9 && shirt[c]) || c); }
    wearHat(s, cx, cy);
  });
  save(s, 'bac_dien');
}

// Người chơi: mọi kiểu tóc × gương mặt × nón, sửa từng điểm trên hình gốc nguoi_choi.png (tóc buộc hai bên, mặt mềm mại).
// Màu tóc và màu áo thì game tự đổi. Mỗi hàng ghi đủ 24 điểm của khung đứng yên; khung nhấc chân thì cả đầu dời lên theo.
// O viền, a b c tóc vừa sáng tối, d e f da, g tròng mắt, h i áo sáng tối.
{
  const base = art('nguoi_choi'), K = { O, a: '#3B2F42', b: '#51465C', c: '#2C222F', d: '#FFD3A6', e: '#EBAC7C', f: '#C67C52', g: '#FFFBEA', h: '#3F5A8C', i: '#2D4167' }, TOP = 6;
  const short = {
    front: { 14: '......OeeeddddeeeO......', 15: '.......OOedeedeOO.......', 16: '.........OOffOO.........' },
    back: { 13: '......OfccccccccfO......', 14: '.......OccccccccO.......', 15: '........OOeeeeOO........', 16: '.........OOffOO.........' },
    side: { 13: '.......OdOgeefccO.......', 14: '.......OddeeeecO........', 15: '........OdeeeeO.........', 16: '.........OOffOO.........' },
  };
  const HAIR = {
    buoc_hai_ben: { front: {}, back: {}, side: {} },
    cat_ngan: { ...short, front: { ...short.front, 10: '......OcaccccddecO......', 11: '......OccdccddddcO......' } },
    xoa_dai: {
      front: { 14: '.....OcaeeddddeeacO.....', 15: '.....OcaOedeedeOacO.....', 16: '.....OcacOOffOOcacO.....', 17: '.....OcaOiieeiiOacO.....', 18: '.....OcaOhhihhhOacO.....', 19: '.....OcchhhihhhhccO.....', 20: '.....OhOihhihhhiOhO.....' },
      back: { 14: '.....OcaccccccccacO.....', 15: '.....OcaccccccccacO.....', 16: '.....OccaccccccaccO.....', 17: '.....OccccccccccccO.....', 18: '.....OccaccccccaccO.....', 19: '.....OccccccccccccO.....', 20: '.....OOccccccccccOO.....', 21: '.....OhOccccccccOhO.....', 22: '.....OiiOOccccOOiiO.....' },
      side: { 14: '.......OddeeeccccO......', 15: '........OdeeecaccO......', 16: '.........OOffcaccO......', 17: '.........OeeicaccO......', 18: '........OOhhicaccO......', 19: '........OhhihcaccO......', 20: '.......OihiihcccO.......', 21: '.......OhhhihhOOO.......' },
    },
    bui_cao: { ...short, front: { ...short.front, 10: '......OcaeddddeacO......', 11: '......OceddddddecO......' } },
  };
  const bun = { 2: '..........OOOO..........', 3: '.........OabbaO.........', 4: '.........OaaaaO.........', 5: '.........OccccO.........', 6: '.........OhhhhO.........' };
  const bunSide = Object.fromEntries(Object.entries(bun).map(([y, r]) => [y, '.' + r.slice(0, 23)]));
  for (const [style, hair] of Object.entries(HAIR)) for (const face of ['mem_mai', 'goc_canh']) for (const hat of [false, true]) {
    const s = new P(base.w, base.h).put(base, 0, 0);
    frames((cx, cy) => {
      const up = base.crop(cx * FW, cy * FH, FW, FH).box().y - TOP, side = cy > 1, at = (x, y) => [cx * FW + (cy === 3 ? FW - 1 - x : x), cy * FH + y + up];
      const draw = rows => { for (const [y, row] of Object.entries(rows)) { if (row.length !== FW) throw new Error(`${style} hàng ${y} dài ${row.length}`); [...row].forEach((c, x) => s.set(...at(x, +y), c === '.' ? null : K[c])); } };
      const dot = (x, y, c, onlyEmpty) => { if (!onlyEmpty || !s.get(...at(x, y))) s.set(...at(x, y), K[c]); };
      draw(side ? hair.side : cy ? hair.back : hair.front);
      if (style === 'bui_cao' && !hat) draw(side ? bunSide : bun);
      if (face === 'goc_canh' && cy !== 1) {                                    // cằm vuông, lông mày đậm
        if (side) { dot(8, 15, 'd'); dot(7, 15, 'O'); dot(8, 16, 'O', true); dot(11, 12, 'c'); }
        else { for (const x of [8, 15]) { dot(x, 15, 'e'); dot(x, 16, 'O', true); dot(x, 12, 'c'); } for (const x of [7, 16]) dot(x, 15, 'O', true); }
      }
      if (hat) wearHat(s, cx, cy);
    });
    save(s, `nguoi_choi.${style}.${face}${hat ? '.non' : ''}`);
  }
}
