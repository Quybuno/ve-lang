// Hình cho bước 5 "Làng tự sống" (art_src/de_bai/lang_song.md):
// leu_dam (48x40), gio_hang (16x16), gio_hang_rong (16x16), the_cong (8x12).
// Vẽ hoàn toàn bằng mã từ lưới ký tự từng điểm ảnh, dùng lại tools/hinh/{png,mau,khung}.js.
// Chạy: node art_src/nguon/lang_song.js [--the 1|2|3] [--nhap <thu_muc_nhap>]

const P = require('../../tools/hinh/png.js');
const M = require('../../tools/hinh/mau.js');
const { from } = require('../../tools/hinh/khung.js');
const path = require('path');
const fs = require('fs');

const ROOT = path.join(__dirname, '../..');
const ART = path.join(ROOT, 'game/art');
const XEM = path.join(ROOT, 'art_src/xem_thu/lang_song.png');

// Màu mục 4.1 (Tán lá Thu), 4.3 (đốm than ấm #E8963A), và đỏ áo / hoi.den_long.png (#B9373A, #813322).
const LA_THU = ['#2A3A20', '#46552A', '#6B7434', '#97943F', '#C2B553', '#E6DA84'];
const THAN_DO = '#E8963A';
const DO_DEN_LONG = '#B9373A';

// Tập hợp toàn bộ màu hợp lệ trong ART_UI_SPEC.md (tự kiểm tra tuyệt đối không lệch màu).
const VALID_COLORS = new Set([
  M.vien[0], THAN_DO, DO_DEN_LONG,
  ...M.co, ...M.la, ...M.laHa, ...LA_THU,
  ...M.dat, ...M.gach, ...M.nuoc, ...M.ngoi, ...M.tranh,
  ...M.voi, ...M.vach, ...M.go, ...M.goToi, ...M.tre,
  ...M.treKho, ...M.stone, ...M.vua, ...M.thoc, ...M.da,
  ...M.cham, ...M.toc,
]);

function grid(name, w, h, rows, colors) {
  if (rows.length !== h) throw new Error(`${name}: số hàng ${rows.length} !== ${h}`);
  rows.forEach((r, y) => {
    if (r.length !== w) throw new Error(`${name} hàng ${y}: số cột ${r.length} !== ${w}`);
  });
  const pic = from(rows, colors);
  for (let y = 0; y < h; y++) {
    for (let x = 0; x < w; x++) {
      const i = (y * w + x) * 4;
      const a = pic.d[i + 3];
      if (a !== 0 && a !== 255) throw new Error(`${name} (${x},${y}): alpha ${a} không phải 0 hoặc 255`);
      if (a === 255) {
        const hex = pic.get(x, y);
        if (!VALID_COLORS.has(hex)) throw new Error(`${name} (${x},${y}): màu ngoài bảng ${hex}`);
      }
    }
  }
  return pic;
}

// ============================================================================
// 1. THẺ CÔNG (8 × 12) — BA BIẾN THỂ ĐỂ SO SÁNH DƯỚI MÁI HIÊN nha_tranh.xong
// Dáng thẻ có hai góc trên vát, dây đỏ #B9373A, bóng dây #813322,
// tre sáng L (#E9C87C), tre vừa M (#CDA254), đốt tre sẫm D (#77542A / #4B3218).
// ============================================================================
const THE_CONG_COL = {
  r: DO_DEN_LONG,   // #B9373A dây đỏ chính (hoi.den_long.png)
  R: M.ngoi[1],     // #813322 bóng dây đỏ thẫm
  L: M.treKho[4],   // #E9C87C tre sáng
  M: M.treKho[3],   // #CDA254 tre vừa
  D: M.treKho[1],   // #77542A đốt tre sẫm
  k: M.treKho[0],   // #4B3218 vạch khắc chéo sẫm
};

// Biến thể 1: Đúng sơ đồ chuẩn (đầu dây 1 px, nút 2 px, đuôi dây ngắn 3 px trước thẻ, đốt ngang)
const theCongV1 = grid('the_cong_v1', 8, 12, [
  '...r....', // y=0
  '...rR...', // y=1
  '..####..', // y=2
  '.#LrLM#.', // y=3
  '#LLrLMM#', // y=4
  '#LLRLMM#', // y=5
  '#LLLLMM#', // y=6
  '#DDDDDD#', // y=7
  '#LLLLMM#', // y=8
  '#LLLLMM#', // y=9
  '#LLLLMM#', // y=10
  '.######.', // y=11
], THE_CONG_COL);

// Biến thể 2: Thêm một vạch khắc chéo ngắn dưới đốt tre (y=9..10)
const theCongV2 = grid('the_cong_v2', 8, 12, [
  '...r....', // y=0
  '...rR...', // y=1
  '..####..', // y=2
  '.#LrLM#.', // y=3
  '#LLrLMM#', // y=4
  '#LLRLMM#', // y=5
  '#LLLLMM#', // y=6
  '#DDDDDD#', // y=7
  '#LLLLMM#', // y=8
  '#LLkLMM#', // y=9: vạch khắc chéo ngắn (trên)
  '#LkLLMM#', // y=10: vạch khắc chéo ngắn (dưới)
  '.######.', // y=11
], THE_CONG_COL);

// Biến thể 3 (ĐƯỢC CHỌN): Đuôi dây dài thêm 2 px lệch phải rủ mềm tới đốt tre (y=5..7)
const theCongV3 = grid('the_cong_v3', 8, 12, [
  '...r....', // y=0
  '...rR...', // y=1
  '..####..', // y=2
  '.#LrLM#.', // y=3
  '#LLrLMM#', // y=4
  '#LLRrMM#', // y=5: đuôi dây uốn mềm lệch phải
  '#LLLrMM#', // y=6: dài thêm 1 px lệch phải
  '#DDDRDD#', // y=7: dài thêm 2 px chạm đốt tre
  '#LLLLMM#', // y=8
  '#LLLLMM#', // y=9
  '#LLLLMM#', // y=10
  '.######.', // y=11
], THE_CONG_COL);

const THE_VARIANTS = [theCongV1, theCongV2, theCongV3];
const theIdx = process.argv.indexOf('--the');
const chosenThe = theIdx >= 0 && process.argv[theIdx + 1] ? parseInt(process.argv[theIdx + 1], 10) : 3;
const theCong = THE_VARIANTS[Math.max(0, Math.min(2, chosenThe - 1))];

// ============================================================================
// 2 & 3. GIỎ HÀNG TRỐNG (16 × 16 — CHỐT, GIỮ NGUYÊN 100%) VÀ GIỎ HÀNG ĐẦY (16 × 16)
// Từ y=10..15 trùng hẳn gio_hang_rong.
// Con cá bạc 16×7 đặt từ y=3..9 đè LÊN vành trước giỏ (có viền sẫm khép kín dưới bụng),
// dùng đúng màu cá bạc của mon.ca_me.png / mon.ca_troi.png (M.stone[1..5]).
// Phía sau cá (y=0..4): trái là gói lá chuối túm đầu 5 px rộng có lạt vàng;
// phải là hai ống tre xanh nhạt miệng vát, cao thấp lệch 2 px. Khe đuôi cá thấy trong suốt.
// ============================================================================
const GIO_COL = {
  // Tre khô (thân giỏ, vành cạp, tai quai, dây lạt)
  '0': M.treKho[0], '1': M.treKho[1], '2': M.treKho[2],
  '3': M.treKho[3], '4': M.treKho[4], '5': M.treKho[5],
  // Lòng giỏ tối ấm (chỉ dùng cho gio_hang_rong)
  d: M.goToi[0], D: M.goToi[1],
  // Cá bạc (màu mon.ca_me.png / mon.ca_troi.png: M.stone[1..5] + mắt #2A1A12)
  e: M.vien[0],   // #2A1A12 mắt sẫm
  g: M.stone[1],  // #6A6670 nắp mang (mon.ca_troi.png)
  s: M.stone[2],  // #8D8990 lưng sẫm vừa (mon.ca_me.png)
  S: M.stone[3],  // #AFABAC lưng (mon.ca_me.png)
  c: M.stone[4],  // #CDC9C4 chuyển bạc sáng (mon.ca_me.png)
  w: M.stone[5],  // #E9E5DC bụng gần trắng + 1 px sáng cạnh mắt
  // Gói lá chuối túm đầu (dải tán lá)
  a: M.la[1], G: M.la[2], l: M.la[3], L: M.la[4],
  // Hai ống tre xanh nhạt miệng vát (dải tre tươi sáng)
  T: M.tre[2], u: M.tre[3], U: M.tre[4], v: M.tre[5],
};

// Phần thân và chân giỏ (y=8..15) của gio_hang_rong
const GIO_THAN = [
  '.#555444333221#.', // y=8
  '..#2212221100#..', // y=9
  '...#44233120#...', // y=10
  '...#23312210#...', // y=11
  '..#4423321210#..', // y=12
  '..#2331221100#..', // y=13
  '...#32211000#...', // y=14
  '....########....', // y=15
];

// Giỏ trống — ĐÃ CHỐT, GIỮ NGUYÊN 100% TỪNG ĐIỂM ẢNH!
const GIO_RONG_ROWS = [
  '................', // y=0
  '................', // y=1
  '................', // y=2
  '................', // y=3
  '.##.########.##.', // y=4
  '#4##44433221##2#', // y=5
  '#4#dD0ddd00Dd#2#', // y=6
  '.##1201220110##.', // y=7
  ...GIO_THAN,
];

// Giỏ đầy:
// - y=0..4 phía sau cá:
//   + Bên trái (x=0..4): gói lá chuối túm đầu rộng 5 px có dây lạt vàng (54)
//   + Bên phải (x=6..12): hai ống tre xanh nhạt miệng vát (v/U), cao thấp lệch 2 px
//     (ống 1 đỉnh y=0 x=6..9, ống 2 đỉnh y=2 x=9..12)
// - y=3..9: con cá bạc 16×7 theo đúng sơ đồ, đè LÊN vành trước giỏ (y=8..9),
//   viền sẫm khép kín dưới bụng, khe đuôi cá ở (15,6) và (12..13,4) thấy trong suốt!
// - y=10..15: trùng hẳn gio_hang_rong!
const GIO_DAY_ROWS = [
  '..#...####......', // y=0: chóp túm gói lá chuối (x=2) + đỉnh ống tre 1 (x=6..9)
  '.#Lg#.#wU#......', // y=1: túm đầu gói lá + miệng cắt vát sáng ống 1 (wU)
  '#a54#.#Tu####...', // y=2: cổ gói lá 5 px (x=0..4) buộc lạt vàng (54) + đốt ống 1 (Tu) + đỉnh ống 2 lệch 2 px
  '#aLL######wU#...', // y=3: bụng lá + đỉnh lưng cá (x=4..9) + miệng cắt vát sáng & thân xanh nhạt ống 2 (wU)
  '..##ssssss##..##', // y=4: lưng cá + khe trên gốc đuôi trong suốt (x=12..13) + đỉnh thùy đuôi trên
  '.#wesgssssss##s#', // y=5: mắt sẫm e (x=3) có 1 px sáng w bên cạnh (x=2), nắp mang g, lưng s, thùy đuôi trên
  '#ssssgSSSSSSSS#.', // y=6: thân cá bạc + gốc đuôi + khe đuôi cá trong suốt ở x=15!
  '.#wwwgwwwwSS##S#', // y=7: bụng sáng gần trắng w, nắp mang g, thùy đuôi dưới S
  '.###wwwwww##21##', // y=8: cá đè lên vành trước giỏ (vành giỏ ló nhẹ x=1 và x=12..13) + đáy thùy đuôi dưới
  '..#2######100#..', // y=9: viền sẫm khép kín dưới bụng cá (x=4..9) đè lên cổ giỏ
  ...GIO_THAN.slice(2), // y=10..15: trùng 100% gio_hang_rong!
];

const gioRong = grid('gio_hang_rong', 16, 16, GIO_RONG_ROWS, GIO_COL);
const gioDay = grid('gio_hang', 16, 16, GIO_DAY_ROWS, GIO_COL);

// Kiểm tra trùng từng điểm ảnh phần thân dưới & chân (y=10..15)
for (let y = 10; y < 16; y++) {
  for (let x = 0; x < 16; x++) {
    if (gioDay.get(x, y) !== gioRong.get(x, y)) {
      throw new Error(`gio_hang và gio_hang_rong lệch nhau tại (${x},${y})`);
    }
  }
}

// ============================================================================
// 4. LỀU ĐẦM (48 × 40) — ĐÃ CHỐT, GIỮ NGUYÊN 100% TỪNG ĐIỂM ẢNH!
// ============================================================================
const LEU_COL = {
  '0': M.tranh[0], '1': M.tranh[1], '2': M.tranh[2],
  '3': M.tranh[3], '4': M.tranh[4], '5': M.tranh[5],
  a: LA_THU[0], b: LA_THU[1], c: LA_THU[2],
  d: LA_THU[3], e: LA_THU[4], f: LA_THU[5],
  g: M.go[1], G: M.go[2], h: M.go[3], H: M.go[4], J: M.go[5],
  o: M.go[0], O: M.vach[5],
  k: M.treKho[0], K: M.treKho[1], t: M.treKho[2],
  T: M.treKho[3], u: M.treKho[4], U: M.treKho[5],
  z: M.goToi[0], Z: M.goToi[1], x: M.goToi[2],
  D: M.dat[0], E: M.dat[1],
  p: M.gach[1], P: M.gach[2], q: M.gach[3], Q: M.gach[4],
  r: M.ngoi[2], R: M.ngoi[3],
  '*': THAN_DO,
  y: M.thoc[2], Y: M.thoc[3], w: M.thoc[4],
  s: M.stone[1], S: M.stone[2], m: M.stone[3], M: M.stone[4],
  n: M.vua[1], N: M.vua[2], v: M.vua[3], W: M.vua[4],
};

const LEU_A_ROWS = [
  '......................................#....#....',
  '.........................#....###########.#2#...',
  '..............#....#######5443544gGhOhGg44###...',
  '.......#..#####54435443443443243gGhJOgG34432##..',
  '..#..#####54435443543bcefcb33223gGhOJhG334322#..',
  '.###5443443443443432bcdeec32101gGHOhGg2233221#U#',
  '.#44344344333433212bcfeecb1010gGhOJhGg012210kTT#',
  '.#3323323310110112bcdeecb01344gGhJOgG134kTTuuU1#',
  '.#221210102344334bcfeecb2343kTTuuUUuuuTT4433220#',
  '.#10103443443442kTTuuUUuuuTTkGhOJhGgk3443443210#',
  '#UuuTT334433432bcdeecb44334gGhJOhGg334433210100#',
  '#k#44344333210bcfeecb332101gGhOJhGg101010234kTTU',
  '.#332332210102cdeec32101344gGHOhGg0234kTTuuU331#',
  '.#22121012344cfeecb0134432kTTuuUUuuuTT443443220#',
  '.#101034433kTTuuUUuuuTTk2gGhOJhGgk344344322101##',
  '#UuuTT3343bcdeecb3344332gGhJOhGg33221010100#0##.',
  '#k#332210bcfeecb22110102gGHOhGg1101#0#0###..#u2#',
  '.#221101bcdeec20100#00#gGhOJhGg#0###........#u2#',
  '.#0100#0#cfeeb#0##z#z##gGHOhG###............#u2#',
  '.#u2##0#bceeb##zzzzzzzzgGhOJh#zz#u2#........#u2#',
  '.#u2#KK#bceb#u2#zzzzzzzgG#O#g#zz#u2#Hh....Hh#u2#',
  '.#u2#Ktt#be##u2#zzzzzzzz##z##zzz#u2#..vHhW..#k1#',
  '.#k1#ttTT##t#u2#zxxxxxxxxxxxxxxz#u2#.v.n..v.#u2#',
  '.#u2#tTTttTT#k1#zzzzzzzzzzzzzzzz#k1#v.v..v.v#u2#',
  '.#u2#TTttTTt#u2#zzzzZZZZZZZZZZZz#u2#.n....n.#u2#',
  '.#u2#TttTTtt#u2#zzzZZZZZZZZZZZZz#u2#v.v..v.v#k1#',
  '.#k1#ttTTttT#u2#zzzZZZZZZZZZZZZz#u2#.v.n..v.#u2#',
  '.#u2#tTTttTT#k1#zzZZZZZZZZZZ###zZ#u2#..v..v.#u2#',
  '.#u2#TTttTTt#u2#zzZZZZZZZZZ#QqP#Z#k1#.v....v#u2#',
  '.#u2#TttTTtt#u2#zZZZZZZZZZ#Qqqqp##u2#..v..v.#k1#',
  '.#k1#ttTTttT#u2#zZZZZZZZZZZ#ppp#Z#u2#...nn..#u2#',
  '.#u2#tTTttTT#k1#zZZZZZZZZ#QQqqpp##u2#..####.#u2#',
  '.#u2#TTttTTt#u2#zZZZZZZZZ#Qqqppp##u2#..#zG#.#u2#',
  '.#u2#TttTTtt#u2#zZZZZZZZZZ#pppp#Z#u2#.#JhhG##k1#',
  '.#k1#ttTTttT#u2#zzrRRRRRrZMm#*#Mm#k1#.#Jhhg##u2#',
  '.#u2#tTTttTT#k1#zrwwwwwrZZsSz*zsS#u2#.#Hhhg##u2#',
  '.#u2#KKKKKKK#u2#rYYYYYrZZZ##DDD###u2#.#hhgg##u2#',
  '.#u2#########u2#rRRRRRrDDEDEDEDED#u2#..#gg#.#k1#',
  '.#u2#.......#u2#DEDEDDDEDEDEDDDDD#u2#..####.#u2#',
  '.####.......#########################.......####',
];

const leuDam = grid('leu_dam', 48, 40, LEU_A_ROWS, LEU_COL);

// Ghi 4 tệp PNG vào game/art/
fs.mkdirSync(ART, { recursive: true });
leuDam.save(path.join(ART, 'leu_dam.png'));
gioDay.save(path.join(ART, 'gio_hang.png'));
gioRong.save(path.join(ART, 'gio_hang_rong.png'));
theCong.save(path.join(ART, 'the_cong.png'));

// Tạo bảng xem thử phóng 6 lần đặt cạnh hình mẫu (art_src/xem_thu/lang_song.png)
const ref = n => P.load(path.join(ART, n + '.png'));
const preview = new P(292, 156).rect(0, 0, 292, 156, M.co[3]);

preview.put(leuDam, 8, 28);
preview.put(ref('nha_tranh.xong'), 68, 4);
preview.put(ref('ban_che_tre.xong'), 160, 36);
preview.put(ref('chum_nuoc.xong'), 200, 52);
preview.put(ref('bay'), 228, 52);

preview.put(gioDay, 8, 98);
preview.put(gioRong, 32, 98);
preview.put(theCong, 58, 102);
preview.put(ref('hoi.quang_ganh'), 80, 94);

preview.put(ref('nha_tranh.xong'), 116, 82);
preview.put(gioDay, 130, 130);
preview.put(gioRong, 160, 130);
preview.put(theCong, 152, 114);

preview.put(ref('thuyen'), 204, 98);

fs.mkdirSync(path.dirname(XEM), { recursive: true });
preview.scale(6).save(XEM);

// Xuất bản nháp để soi 3x và 12x + 3 biến thể thẻ công dưới mái hiên nha_tranh.xong
const nhapIdx = process.argv.indexOf('--nhap');
if (nhapIdx >= 0 && process.argv[nhapIdx + 1]) {
  const dir = process.argv[nhapIdx + 1];
  fs.mkdirSync(dir, { recursive: true });

  const small = new P(80, 24).rect(0, 0, 80, 24, M.co[3]);
  small.put(gioDay, 4, 4);
  small.put(gioRong, 24, 4);
  THE_VARIANTS.forEach((v, i) => small.put(v, 44 + i * 12, 6));
  small.scale(3).save(path.join(dir, 'vong_cuoi_do_nho_3x.png'));
  small.scale(12).save(path.join(dir, 'vong_cuoi_do_nho_12x.png'));

  const house = ref('nha_tranh.xong');
  const h3 = new P(3 * 84 + 4, 72).rect(0, 0, 3 * 84 + 4, 72, M.co[3]);
  THE_VARIANTS.forEach((v, i) => {
    const bx = 4 + i * 84;
    h3.put(house, bx, 4);
    h3.put(gioDay, bx + 14, 52);
    h3.put(gioRong, bx + 44, 52);
    h3.put(v, bx + 36, 37);
  });
  h3.scale(3).save(path.join(dir, 'vong_cuoi_3_bien_the_3x.png'));
  h3.scale(6).save(path.join(dir, 'vong_cuoi_3_bien_the_6x.png'));
}

console.log(`Đã ghi 4 PNG (thẻ công biến thể V${chosenThe}) và art_src/xem_thu/lang_song.png.`);
