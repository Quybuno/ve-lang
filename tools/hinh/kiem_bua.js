// Hình của bữa ăn (Mốc 6, bước 1): sáu món, bát cơm vơi dần, bếp lửa ba ông đầu rau.
// Chạy: node tools/hinh/kiem_bua.js -> ghi vào game/art và art_src/xem_thu/kiem_bua.png.
const P = require('./png.js'), M = require('./mau.js'), { from, outline } = require('./khung.js'), path = require('path');
const ART = path.join(__dirname, '../../game/art'), O = M.vien[0];
const B = M.vua, C = M.nuoc, Y = M.thoc, G = M.tre, R = M.ngoi, W = M.voi, S = M.stone, K = M.goToi, E = M.go, T = M.tranh, L = M.la, D = M.da;

// ---- Sáu món, 16 × 16: ba món nước trong ba thứ bát khác nhau, ba món khô trên lá, đĩa, mẹt ----
const KEY = {
  a: B[1], b: B[2], c: B[3], d: B[4], e: B[5],                 // sành trắng
  x: C[1], X: C[2],                                            // men chàm
  y: Y[1], z: Y[2], Y: Y[3], Z: Y[4],                          // ngô, lòng đỏ
  g: G[1], h: G[2], j: G[3], k: G[4],                          // lá, rau
  r: R[1], s: R[2], t: R[3], u: R[4], v: R[5],                 // cua, đất nung
  w: W[2], q: W[4], Q: W[5],                                   // cháo, lòng trắng
  m: E[1], n: E[2], o: E[3], p: E[4], P: E[5],                 // gỗ, vỏ bánh
  f: S[1], F: S[2], i: S[3], l: S[4],                          // cá
  A: T[1], H: T[2], I: T[3], J: T[4],                          // mẹt tre
};
const DISHES = {
  // Hai bắp ngô luộc còn áo lá, gác chéo nhau.
  ngo_luoc: [
    '................', '...........##...', '..........#ZZ#..', '...##....#ZYYz#.', '..#ZZ#..#ZYzYY#.', '..#YYZ##ZYYYz#..', '..#zYYYZYzYY##..', '...#YzYYYYz#k#..',
    '...##YYzYY#jjk#.', '..#k#zYYY#hjj#..', '.#kjj#zY#hjh#...', '.#jjhh##ghh#....', '..#hhg#.#gg#....', '...#gg#..##.....', '....##..........', '................'],
  // Bát canh rau xanh, có hai lá nổi lên mép.
  canh_rau: [
    '................', '................', '......##........', '.....#kj#.##....', '...###jhj#kj#...', '..#dd#hkjhjh##..', '.#dkjhjhhkjhkd#.', '.#ejhkjkjhjhje#.',
    '.#cdehjhkjhedc#.', '.#bcddeeeeddcb#.', '..#XxXbccbXxX#..', '..#bcXxXxXxcb#..', '...#bbccccbb#...', '....##abba##....', '.....#aaaa#.....', '......####......'],
  // Trứng rán hai lòng đỏ trên đĩa.
  trung_ran: [
    '................', '................', '................', '.....######.....', '...##qqqqqq##...', '..#qQQQqqQQQq#..', '.#dqQYZqQQQQqd#.', '.#eqYZYYQYZQqe#.',
    '.#eqzYYzQYYYqe#.', '.#deqzzqqzYzed#.', '..#ddwqqqwwdd#..', '...##ddeedd##...', '.....######.....', '................', '................', '................'],
  // Cháo trắng sánh, khúc cá và hành.
  chao_ca: [
    '................', '...#...#........', '..#l#.#.........', '..#il##..##.....', '..#FilF##il##...', '..##fFiiiill##..', '.#dq##FFiiFqqd#.', '.#eQqqj##fqQqe#.',
    '.#cdqQqkqqjqdc#.', '.#bcddeeeeddcb#.', '..#XxXbccbXxX#..', '..#bcXxXxXxcb#..', '...#bbccccbb#...', '....##abba##....', '.....#aaaa#.....', '......####......'],
  // Nồi đất canh cua, càng cua thò lên.
  canh_cua: [
    '................', '..##........##..', '.#uu#......#uu#.', '.#t#u#....#u#t#.', '.#ss#.####.#ss#.', '..#st#ttuu#ts#..', '..###tuvuut###..', '.#tjk#s##s#kjt#.',
    '.#uhkjjkkjjkhu#.', '#rtuuuuuuuuuutr#', '#rr##########rr#', '.#rsttuuttttsr#.', '.#rrsttttttssr#.', '..#rrssssssrr#..', '...##rrrrrr##...', '.....######.....'],
  // Ba chiếc bánh khoai rán vàng xếp trên mẹt lá.
  banh_khoai: [
    '................', '................', '......####......', '....##PPPp##....', '...#PPpPPppo#...', '...#pppPppon#...', '..###oppon###...', '.#PPP#####PPp#..',
    '#PPpPPp##PPpPpo#', '#ppPppo##ppPppn#', 'A#oppon##oppon#A', '#k####hjjh###kj#', '#HjkkjjkjjkjjkH#', '.#AHHIIJJIIHHA#.', '..##AAHHHHAA##..', '....########....'],
};
const dish = {};
for (const [id, rows] of Object.entries(DISHES)) {
  rows.forEach((r, y) => { if (r.length !== 16) throw new Error(`${id} hàng ${y}: ${r.length}`); });
  dish[id] = from(rows, KEY).save(path.join(ART, `mon_an.${id}.png`));
}

// ---- Bát cơm vơi dần, năm hình 16 × 16: từ hết tới đầy ----
const BOWL = ['.#bcddeeeeddcb#.', '..#XxXbccbXxX#..', '..#bcXxXxXxcb#..', '...#bbccccbb#...', '....##abba##....', '......####......'];
const RICE = [
  ['...##########...', '.##aaaaaaaaaa##.', '.#abbbbbbbbbba#.'],
  ['...##########...', '.##aaaaaaaaaa##.', '.#abwqqqqqqwba#.'],
  ['...##########...', '.##awqqqqqqwa##.', '.#wqqQqqqQqqqw#.'],
  ['.....######.....', '...##qQQQqq##...', '.##qQQqQQQqqq##.', '.#wqqQqqqQqqqw#.'],
  ['......####......', '....##QQQQ##....', '...#qQQqQQQq#...', '..#qQQqQQQqQq#..', '.#wqQQQqQqQqqw#.', '.#wqqQqqqQqqqw#.'],
];
const bowl = new P(80, 16);
RICE.forEach((top, i) => bowl.put(from([...top, ...BOWL], KEY), i * 16, 15 - top.length - BOWL.length));
bowl.save(path.join(ART, 'bat_com.png'));

// ---- Bếp lửa 24 × 30: nồi đất đen trên ba hòn đầu rau, củi đang cháy ----
const FIRE = { ...KEY, '1': K[0], '2': K[1], '3': K[2], '4': K[3], '5': R[2], '6': R[4], '7': Y[3], '8': Y[5] };
const HEARTH = [
  '..........####..........',
  '.........#4433#.........',
  '......####3322####......',
  '....##443333333322##....',
  '...#44333333333333222#..',
  '...##################...',
  '..##344433333333322211#.',
  '.#3#34443333333332221#1#',
  '.#3#34433333333332221#1#',
  '..##33433333333322211##.',
  '...#33333333333322211#..',
  '...#23333333333222211#..',
  '....#223333333222211#...',
  '.....##22222222111##....',
  '..#######1111111######..',
  '.#ilii##6##11##6##iiFf#.',
  '#iliiF#676##.#676#iiFFf#',
  '#iiiFF#6776##67876#iFFf#',
  '#iiFFf#67876678876#FFFf#',
  '#iFFff#5688778886556Fff#',
  '.#Fff#p#568888865#Po#f#.',
  '..###Poo#5688865#ooon#..',
  '...#oonn##56665##nonnm#.',
  '...#nmm##n#555#nn##mm##.',
  '....##.#mnn###nnmm#.##..',
  '........########........',
];
HEARTH.forEach((r, y) => { if (r.length !== 24) throw new Error(`bếp hàng ${y}: ${r.length}`); });
const hearth = from(HEARTH, FIRE).save(path.join(ART, 'bep_lua.xong.png'));

// ---- Xem thử ----
const v = new P(6 * 20 + 8, 80).rect(0, 0, 200, 80, M.co[3]);
Object.values(dish).forEach((p, i) => v.put(p, 4 + i * 20, 4));
for (let i = 0; i < 5; i++) v.put(bowl, 4 + i * 20, 26, i * 16, 0, 16, 16);
v.put(hearth, 6, 48); v.put(P.load(path.join(ART, 'chum_nuoc.xong.png')), 40, 48); v.put(P.load(path.join(ART, 'mon.com_trang.png')), 70, 52, 48, 0, 16, 16);
v.scale(6).save(path.join(__dirname, '../../art_src/xem_thu/kiem_bua.png'));
