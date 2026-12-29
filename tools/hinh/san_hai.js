// Hình săn và hái ở Đồi tre (Mốc 6, bước 4 — Đợt 1, 2 & 3), vẽ hoàn toàn bằng mã từ lưới ký tự từng điểm ảnh.
// Chạy: node tools/hinh/san_hai.js -> ghi 25 PNG vào game/art/ và art_src/xem_thu/san_hai.png.
const P = require('./png.js'), M = require('./mau.js'), { from } = require('./khung.js'), path = require('path'), fs = require('fs');
const ART = path.join(__dirname, '../../game/art');
const XEM = path.join(__dirname, '../../art_src/xem_thu/san_hai.png');

// Ghép các khung 16 × 16 thành một dải ngang, kiểm tra đúng cỡ từng hàng.
const strip = (id, frames, colors) => {
  const s = new P(frames.length * 16, 16);
  frames.forEach((rows, fi) => {
    if (rows.length !== 16) throw new Error(`${id} khung ${fi}: ${rows.length} hàng`);
    rows.forEach((r, y) => { if (r.length !== 16) throw new Error(`${id} khung ${fi} hàng ${y}: ${r.length} cột`); });
    s.put(from(rows, colors), fi * 16, 0);
  });
  return s;
};

const out = {};

// ---- 1. Thỏ rừng (48 × 16): cúi ăn cỏ, ngẩng nghe ngóng, phóng chạy ----
// Bảng màu: Vách đất (M.vach), Vữa (M.vua) cho đuôi trắng, viền #2A1A12.
const HARE_COL = {
  '0': M.vach[0], '1': M.vach[1], '2': M.vach[2], '3': M.vach[3], '4': M.vach[4], '5': M.vach[5],
  w: M.vua[5], v: M.vua[4], u: M.vua[3],
};
out['thu.tho_rung'] = strip('thu.tho_rung', [
  // Khung 0 — Cúi: đầu tròn nhô hẳn ra trước thân 5 px có mắt 1 px sẫm và mũi rõ, mép tai có lòng tai sáng, đùi sau cung sẫm, đuôi trắng 2×2.
  [
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '...####.........',
    '..#0332##.......',
    '..#0vv542#......',
    '...######3##....',
    '..#44320#443#...',
    '#ww#3202#44#4#..',
    '#vu#20320#4444#.',
    '.##103321#3340#.',
    '..#234321#23##..',
    '...######.##....',
  ],
  // Khung 1 — Ngẩng: đầu tròn, hai tai rộng 2 px ruột dựng hơi xoè thấy cỏ giữa, chóp sẫm bậc 0, ngực sáng, chân trước buông, tổng cao 15 px.
  [
    '................',
    '...##.....##....',
    '..#00#...#00#...',
    '..#35#...#53#...',
    '...#35#.#53#....',
    '....#34#43#.....',
    '....#######.....',
    '...#443443#.....',
    '...#4333#44#....',
    '...#332454#.....',
    '...#432355##....',
    '..#43212553#....',
    '.#ww#30244##....',
    '.#vu#20332#.....',
    '..###13432#.....',
    '.....######.....',
  ],
  // Khung 2 — Chạy: thân thuôn thấp không chân cao, cổ ngắn, chân sau to duỗi thẳng sau, chân trước ngắn vươn tới, tai 2 px ruột ép sau, đuôi trắng 2×2.
  [
    '................',
    '................',
    '................',
    '................',
    '................',
    '.....#####......',
    '....#03332#.....',
    '....#05543##....',
    '.##..#####43#...',
    '#ww###4434#43#..',
    '#vu#443223444#..',
    '.###32122233##..',
    '.#2321#####343#.',
    '#232##.....###..',
    '.###............',
    '................',
  ],
], HARE_COL);

// ---- 2. Gà rừng trống (48 × 16): cúi mổ, ngẩng cao cổ, chạy sải rộng ----
// Bảng màu: Mái ngói (M.ngoi), Thóc (M.thoc), Tre tươi bậc 0 và 1 (M.tre[0], M.tre[1]), viền #2A1A12.
const FOWL_COL = {
  r: M.ngoi[3], R: M.ngoi[2], d: M.ngoi[1], D: M.ngoi[0],
  y: M.thoc[4], Y: M.thoc[3], o: M.thoc[2], O: M.thoc[1],
  t: M.tre[0], T: M.tre[1],
};
out['thu.ga_rung'] = strip('thu.ga_rung', [
  // Khung 0 — Cúi: thân nằm ngang gọn, mỏ chạm đất, mào đỏ một dải, đuôi lưỡi hái vểnh cao ánh xanh.
  [
    '................',
    '................',
    '................',
    '..####..........',
    '.#TTTt#.........',
    '#t#tTTt#........',
    '#.#.#tTt#.......',
    '.....#tTt#......',
    '......#tt###....',
    '.....#dRrryY#...',
    '.....#dRRyYo#...',
    '......#DdyYorR..',
    '.......#DDy#yr..',
    '........###oY#..',
    '.......Y.Y..#o..',
    '.......YY.YY..O.',
  ],
  // Khung 1 — Ngẩng: cổ vươn thẳng rủ cườm vàng, mào đỏ một dải, thân thấp gọn, đuôi lưỡi hái hạ mượt.
  [
    '................',
    '................',
    '..........rrR...',
    '..........#rr#..',
    '.........#yYyy#.',
    '.........#yY#yYo',
    '.........#yYoR#.',
    '........#yYyo#..',
    '..####..#yYoY#..',
    '.#TTTT###rRyoO#.',
    '#t#tttttRRrDD#..',
    '#t#.#tt#dRdDD#..',
    '.#...###dDDD#...',
    '........####....',
    '.......Y.Y......',
    '.......YY.YY....',
  ],
  // Khung 2 — Chạy: đầu chúi ra trước, cổ và đuôi thành một đường ngang, hai chân sải rộng.
  [
    '................',
    '................',
    '................',
    '................',
    '................',
    '............rr..',
    '.#####.....#rry.',
    '#TTTTt#...#yY#yY',
    '#t#tttt###yYoR#.',
    '.#..##ttrRyoO#..',
    '.....#dRRrDD#...',
    '......#dDDD#....',
    '.......#..#.....',
    '......Y....Y....',
    '.....Y......Y...',
    '....YY......YY..',
  ],
], FOWL_COL);

// ---- 3. Chim cu gáy (48 × 16): mổ hạt, ngóc cổ, vỗ cánh bay ----
// Bảng màu: Đá (M.stone), Vách đất (M.vach), Vữa (M.vua), Gạch bậc 3–4 cho ngực hơi hồng đất, Ngói bậc 3 cho chân.
const DOVE_COL = {
  '0': M.stone[0], '1': M.stone[1], '2': M.stone[2], '3': M.stone[3], '4': M.stone[4],
  b: M.vach[2], B: M.vach[3],
  p: M.gach[4], P: M.gach[3],
  w: M.vua[5], v: M.vua[4],
  f: M.ngoi[3],
};
out['thu.chim_cu'] = strip('thu.chim_cu', [
  // Khung 0 — Mổ: thân tròn, đầu nhỏ chạm đất, đuôi chổng có mút trắng, vòng cườm 3 chấm sáng trên gáy sẫm.
  [
    '................',
    '................',
    '................',
    '................',
    '.#w#............',
    '#wv1#...........',
    '.#101##.........',
    '..#1bB4####.....',
    '...#bB43##w#....',
    '...#1b3#w#w#....',
    '...#1pp2#333#...',
    '....#ppp#33#3#..',
    '.....#PPP#332#..',
    '......####p320..',
    '.......f.f..#0..',
    '.......ff.ff.0..',
  ],
  // Khung 1 — Ngóc: thân tròn ngực hồng đất, cổ cao thon lại, vòng cườm 4 chấm trên gáy, đuôi mút trắng.
  [
    '................',
    '................',
    '.........###....',
    '........#343#...',
    '........#32#300.',
    '........#w#w#...',
    '........#w#w#...',
    '.......#33pp#...',
    '.....##B43pp#...',
    '....#B43b3ppp#..',
    '...#1b33b2ppp#..',
    '..#10#1b22pPP#..',
    '.#v0#.#12PPPP#..',
    '#wv#...######...',
    '.##....f.f......',
    '.......ff.ff....',
  ],
  // Khung 2 — Bay lướt ngang nhìn nghiêng: thân thoi nằm ngang 12 px, đầu mỏ phải 1 mắt, đuôi dài trái mút trắng, 1 cánh tam giác thon chếch lên sau, khe cỏ rõ giữa cánh và đuôi.
  [
    '................',
    '..##............',
    '..#0#...........',
    '...#04#.........',
    '....#143#.......',
    '.....#143#......',
    '......#033#.....',
    '.......#b32###..',
    '......##b3#w#3#.',
    '..####1b2#w#w#00',
    '#wv101b33#ppp3#.',
    '.#wv00#2pppp##..',
    '..#####PPPPP#...',
    '........####....',
    '................',
    '................',
  ],
], DOVE_COL);

// ---- 4. Vết chân thỏ (16 × 16): hai cụm bốn dấu chéo khung tách rõ, không bọc viền ----
// Bảng màu: Đất (M.dat). Mỗi cụm: 2 dấu sau dài song song phía trước, 2 dấu trước tròn nhỏ so le phía sau.
const TRACK_COL = { '0': M.dat[0], '1': M.dat[1], '2': M.dat[2] };
out['vet.tho_rung'] = strip('vet.tho_rung', [[
  '................',
  '...........210..',
  '..........101...',
  '.............210',
  '.........10.101.',
  '.........0......',
  '.......10.......',
  '................',
  '................',
  '....210.........',
  '...101..........',
  '......210.......',
  '..10.101........',
  '..0.............',
  '10..............',
  '................',
]], TRACK_COL);

// ---- 5. Vệt dúi (16 × 16): đùn đất tơi viền tối đáy, hai mẩu rễ tre tách rời gặm vát lộ lõi sáng ----
// Bảng màu: Đất (M.dat), Tre khô (M.treKho), viền #2A1A12.
const MOLE_COL = {
  '0': M.dat[0], '1': M.dat[1], '2': M.dat[2], '3': M.dat[3], '4': M.dat[4],
  a: M.treKho[0], b: M.treKho[1], c: M.treKho[2], d: M.treKho[3], e: M.treKho[4], f: M.treKho[5],
};
out['vet.dui'] = strip('vet.dui', [[
  '................',
  '................',
  '................',
  '.....231........',
  '...244321.1.....',
  '..343213210.....',
  '.2321022100.....',
  '.1210110000.###.',
  '1000000000.#eff#',
  '.########.#deca#',
  '.........#dcb#..',
  '..#####..#cb#...',
  '.#dcabef#.##....',
  '.#cbacfe#.......',
  '..######........',
  '................',
]], MOLE_COL);

// ---- 6. Bẫy tre (32 × 16): lồng tre đan úp hình chuông như cái nơm, có núm buộc, nan toả, hai vòng đai cong ----
// Bảng màu: Tre khô (M.treKho), Tre tươi (M.tre) cho nắm cỏ non, viền #2A1A12.
const TRAP_COL = {
  '0': M.treKho[0], '1': M.treKho[1], '2': M.treKho[2], '3': M.treKho[3], '4': M.treKho[4], '5': M.treKho[5],
  g: M.tre[1], G: M.tre[2], h: M.tre[3], H: M.tre[4], L: M.tre[5],
};
out['bay'] = strip('bay', [
  // Khung 0 — Giương: cùng lồng hình chuông nghiêng trái, vành phải nhấc khỏi đất 6 px chống bằng que chéo sáng, dưới tối, nắm cỏ xanh non giữa miệng.
  [
    '................',
    '....##..........',
    '...#43#.........',
    '..##00##........',
    '..#4#3#4#.......',
    '.#4#3#4#3#......',
    '.#43434342#.....',
    '#3#0#3#0#21#....',
    '#3#0#2#0#2#2#...',
    '#3232323#1#12#..',
    '#2#0#2#0#23432#.',
    '#2#0#1#232###51.',
    '#23232###00051..',
    '.###000LHh041...',
    '..##00HHhG41....',
    '...######03.....',
  ],
  // Khung 1 — Sập: cùng lồng úp kín phẳng chạm đáy lệch 1 px, lòng lồng tối đặc, que chống đổ nằm bên cạnh.
  [
    '................',
    '................',
    '.....##.........',
    '....#43#........',
    '...##00##.......',
    '..#4#3#4#2#.....',
    '.#4#3#4#3#2#....',
    '.#4343434321#...',
    '#3#0#3#0#2#0#...',
    '#3#0#2#0#2#0#...',
    '#2#0#2#0#1#0#...',
    '#32323232121#...',
    '#2#0#2#0#1#0#...',
    '#1#0#1#0#1#0#...',
    '#23232323211#543',
    '.###########.11.',
  ],
], TRAP_COL);

// ---- 7. Bụi măng (16 × 16): hai búp nhọn lệch cao thấp, bẹ ôm xếp lớp so le, chóp bẹ xanh ----
// Bảng màu: Tre khô (M.treKho), Tre tươi (M.tre), viền #2A1A12.
const SHOOT_COL = {
  '0': M.treKho[0], '1': M.treKho[1], '2': M.treKho[2], '3': M.treKho[3], '4': M.treKho[4], '5': M.treKho[5],
  g: M.tre[0], G: M.tre[1], h: M.tre[2], H: M.tre[3], L: M.tre[4],
};
out['bui_mang'] = strip('bui_mang', [[
  '................',
  '.....#..........',
  '....#L#.........',
  '....#LH#........',
  '...#h54#........',
  '...#L43H#..#....',
  '..#h332h#.#L#...',
  '..#43213#.#LH#..',
  '..#L2123#.#h4#..',
  '.#h34122##L32#..',
  '.#343211#h321#..',
  '.#232122#3212#..',
  '.#121231#2121#..',
  '.#112110#1210#..',
  '..#0100##010#...',
  '...####..###....',
]], SHOOT_COL);

// ---- 8. Cụm nấm (16 × 16): ba cây chụm gốc cao thấp, mũ nghiêng khác hướng, thấy chân nấm ----
// Bảng màu: Vữa (M.vua), Mái tranh (M.tranh), viền #2A1A12.
const MUSH_COL = {
  '0': M.vua[0], '1': M.vua[1], '2': M.vua[2], '3': M.vua[3], '4': M.vua[4], '5': M.vua[5],
  a: M.tranh[0], b: M.tranh[1], c: M.tranh[2], d: M.tranh[3], e: M.tranh[4], f: M.tranh[5],
};
out['cum_nam'] = strip('cum_nam', [[
  '................',
  '....####........',
  '...#fedc#.......',
  '..#eeddcc#......',
  '..#ddccbb#......',
  '..#a000aa###....',
  '...###54#edc#...',
  '.....#54#edcb#..',
  '.###..#43#ccbb#.',
  '#edc#.#43#a00a#.',
  '#ddcb##43##53#..',
  '#ccba##43#54#...',
  '.#00#.#43#42#...',
  '..#53##4342#....',
  '...##44332#.....',
  '.....#####......',
]], MUSH_COL);

// ---- 9. Cây lá thuốc (16 × 16): 5–6 lá to bản hình trứng nhọn đầu xoè từ gốc, gân giữa sáng, mép răng cưa 1 px, một chùm hoa nhỏ ở giữa trên cao ----
// Bảng màu: Tán lá xuân (M.la), Vữa (M.vua) do bảng mục 4.1–4.2 không có màu tím, viền #2A1A12.
const HERB_COL = {
  '0': M.la[0], '1': M.la[1], '2': M.la[2], '3': M.la[3], '4': M.la[4], '5': M.la[5],
  w: M.vua[5], v: M.vua[4], u: M.vua[3],
};
out['cay_la_thuoc'] = strip('cay_la_thuoc', [[
  '................',
  '.......wv.......',
  '......wvwv......',
  '......uvwu......',
  '.##....32....##.',
  '#45#..#43#..#34#',
  '.#453#453##353#.',
  '#4354#352#4523#.',
  '.#34303520342#..',
  '.##220242022##..',
  '#4532025202353#.',
  '.#354203202542#.',
  '#3423101101323#.',
  '.#22110000112#..',
  '..###110011##...',
  '.....######.....',
]], HERB_COL);

// ==== ĐỢT 2: MƯỜI MÓN 16 × 16 (mỗi món một bóng dáng riêng biệt) ====

// ---- 10. mon.thit_rung: gói lá chuối mở một góc phải lật ra ngoài, lộ khối thịt đỏ nâu gạch 1–3 rộng 6–7 px cao 4–5 px có dải mỡ mép trên và hai vệt mỡ #F0BE98 song song cong nhẹ, lá có gân song song ----
out['mon.thit_rung'] = strip('mon.thit_rung', [[
  '................',
  '..###....###....',
  '.#edc#..#cde#...',
  '..#dcb##bcd#....',
  '....#cbabc#.....',
  '....#KKKKk#.....',
  '..###dccc#####..',
  '.#edcc#FFFff##..',
  '.#dcc#33f22f1#..',
  '.#dcb#3f22f21#..',
  '.#dc##f22f21#d#.',
  '.#dcb#22111#dc#.',
  '.#ccbb#####cb#..',
  '..#bbaabbb###...',
  '...########.....',
  '................',
]], {
  a: M.laHa[1], b: M.laHa[2], c: M.laHa[3], d: M.laHa[4], e: M.laHa[5],
  k: M.treKho[2], K: M.treKho[4],
  '1': M.gach[1], '2': M.gach[2], '3': M.gach[3], f: M.gach[5], F: M.vua[4],
});

// ---- 11. mon.da_thu: tấm da trải dở, nửa trên cuộn tròn buộc một dây, nửa dưới phẳng sáng hơn có hai mẩu chân và mép lông xù ----
out['mon.da_thu'] = strip('mon.da_thu', [[
  '................',
  '..#####K####....',
  '.#32222K22#3#...',
  '.#21111k11#04#..',
  '..#####k#####...',
  '...#24555442#...',
  '..#2455554432#..',
  '...#35555543#...',
  '..#2455554432#..',
  '.#24555554432#..',
  '#234555544321#..',
  '#12#444443#21#..',
  '.##.#3232#.##...',
  '....##2#2#......',
  '......###.......',
  '................',
]], {
  '0': M.vach[0], '1': M.vach[1], '2': M.vach[2], '3': M.vach[3], '4': M.vach[4], '5': M.vach[5],
  k: M.treKho[3], K: M.treKho[5],
});

// ---- 12. mon.mang: búp măng mập ngắn hình nón nghiêng ~30 độ, 2/3 trên phủ ba lớp bẹ nâu xếp chéo chóp xanh, 1/3 dưới bóc màu ngà có hai vòng đốt cong và mặt cắt đáy bầu dục 2 px ----
out['mon.mang'] = strip('mon.mang', [[
  '................',
  '...........#....',
  '..........#L#...',
  '.........#LHh#..',
  '........#3420#..',
  '.......#03432#..',
  '......#342012#..',
  '.....#2343210#..',
  '....#1203212#...',
  '...#ww12012#....',
  '..#wqqvvw1#.....',
  '..#wwvvvu#......',
  '..#vqppvu#......',
  '...#wvvv#.......',
  '....####........',
  '................',
]], {
  '0': M.treKho[0], '1': M.treKho[1], '2': M.treKho[2], '3': M.treKho[3], '4': M.treKho[4],
  h: M.tre[2], H: M.tre[3], L: M.tre[4],
  q: M.voi[1], p: M.voi[2], u: M.voi[3], v: M.voi[4], w: M.voi[5],
});

// ---- 13. mon.nam: hai cây nấm đứng chụm gốc cắt sạch, cây to mũ tròn che nửa cây nhỏ, cây nhỏ ngả sang phải ----
out['mon.nam'] = strip('mon.nam', [[
  '................',
  '................',
  '...######.......',
  '..#ffeedc#......',
  '.#eeeddccb#.....',
  '.#dddcccbb#.....',
  '.#a00000a###....',
  '..###54#eedc#...',
  '....#54#ddccb#..',
  '....#54#ccbb#...',
  '....#43#000a#...',
  '....#43##53#....',
  '....#43454#.....',
  '....#######.....',
  '................',
  '................',
]], MUSH_COL);

// ---- 14. mon.la_thuoc: nắm lá răng cưa bó đứng, buộc lạt ngang, chùm hoa trắng ló ra ----
out['mon.la_thuoc'] = strip('mon.la_thuoc', [[
  '................',
  '........wv......',
  '...#...wvwv.....',
  '..#5#.#uvwu#....',
  '.#54#.#54#5#....',
  '..#45#453#54#...',
  '.#4530452043#...',
  '..#340342032#...',
  '...#2302302#....',
  '....#12121#.....',
  '....#KKKKk#.....',
  '....#kjjjk#.....',
  '....#21212#.....',
  '...#21#1#12#....',
  '...###.#.###....',
  '................',
]], {
  ...HERB_COL,
  j: M.treKho[1], k: M.treKho[3], K: M.treKho[4],
});

// ---- 15. mon.bay_tre: đúng cái lồng úp hình chuông ở phần A thu nhỏ, có núm và que chống gác ngang ----
out['mon.bay_tre'] = strip('mon.bay_tre', [[
  '................',
  '................',
  '.......##.......',
  '......#43#......',
  '.....##00##.....',
  '....#4#3#2#.....',
  '...#4#3#3#2#....',
  '...#4343421#....',
  '..#3#0#2#0#1#.##',
  '..#3#0#2#055#54#',
  '..#323255521#...',
  '..#2554#0#1#....',
  '.#54#0#1#0#1#...',
  '#4#232323211#...',
  '.#.##########...',
  '................',
]], TRAP_COL);

// ---- 16. mon_an.thit_nuong: ba miếng thịt vuông vức tách rõ cháy cạnh có chấm mỡ, thanh tre sáng lộ giữa các miếng và thò ra 3 px hai đầu ----
out['mon_an.thit_nuong'] = strip('mon_an.thit_nuong', [[
  '................',
  '.............#K.',
  '............#Kj.',
  '.........###K#..',
  '........#DrR#...',
  '........#RwD#...',
  '......###K##....',
  '.....#DrR#......',
  '.....#RwD#......',
  '...###K##.......',
  '..#DrR#.........',
  '..#RwD#.........',
  '..#K##..........',
  '.#K#............',
  '#K#.............',
  '.#..............',
]], {
  j: M.treKho[1], K: M.treKho[4],
  D: M.ngoi[0], R: M.ngoi[2], r: M.ngoi[3],
  w: M.vua[5],
});

// ---- 17. mon_an.canh_mang: bát sành nâu thành thấp đáy phẳng có đai men sáng, viền miệng kín, nước canh thóc bậc 2–3 rộng quá nửa miệng, ba lát măng tam giác răng lược (vữa 4 & thóc 4) rời nhau, hai chấm hành ----
out['mon_an.canh_mang'] = strip('mon_an.canh_mang', [[
  '................',
  '................',
  '................',
  '................',
  '...##########...',
  '..#tTvTTGTvTt#..',
  '.#dTvyvTTvyvTd#.',
  '.#etTTtTvTTtGe#.',
  '.#cdTTvyvTTtbc#.',
  '.#bccddddddccb#.',
  '..#deEEEEEEed#..',
  '..#bccddddccb#..',
  '...#abbbbbba#...',
  '....#aaaaaa#....',
  '.....######.....',
  '................',
]], {
  a: M.go[0], b: M.go[1], c: M.go[2], d: M.go[3], e: M.go[4], E: M.go[5],
  t: M.thoc[2], T: M.thoc[3], y: M.thoc[4],
  v: M.vua[4],
  G: M.tre[4],
});

// ---- 18. mon_an.nam_xao: đĩa nông rộng ngang, lát nấm bổ dọc hình cây nấm, rau xanh xen ----
out['mon_an.nam_xao'] = strip('mon_an.nam_xao', [[
  '................',
  '................',
  '................',
  '................',
  '....###..###....',
  '..##nMn##nMn##..',
  '.#d#mvmGhmvm#c#.',
  '#deGgvhnMnGvhcd#',
  '#cdgGhGmvmGhgbc#',
  '.#bcdeeeeeedcb#.',
  '..#bbccccccbb#..',
  '...##abbbba##...',
  '.....######.....',
  '................',
  '................',
  '................',
]], {
  a: M.vua[1], b: M.vua[2], c: M.vua[3], d: M.vua[4], e: M.vua[5],
  v: M.vua[5],
  m: M.tranh[1], M: M.tranh[3], n: M.tranh[4],
  g: M.tre[1], G: M.tre[3], h: M.tre[4],
});

// ---- 19. mon_an.nuoc_la: bát men trắng ngà tròn đầy (khác bát canh), nước hổ phách, một lá nhỏ nổi, hai sợi hơi ----
out['mon_an.nuoc_la'] = strip('mon_an.nuoc_la', [[
  '................',
  '.....w....v.....',
  '......w..w......',
  '.....v....w.....',
  '......v..v......',
  '................',
  '...##########...',
  '..#dOOoTToTTd#..',
  '.#deOoLGGToTcd#.',
  '.#deeOTgTToddc#.',
  '.#deeeddddccbc#.',
  '..#deedddccbb#..',
  '..#bcddccbbbb#..',
  '...##abbbba##...',
  '.....######.....',
  '................',
]], {
  a: M.vua[1], b: M.vua[2], c: M.vua[3], d: M.vua[4], e: M.vua[5],
  w: M.vua[5], v: M.vua[4],
  t: M.tranh[1], T: M.tranh[2], o: M.tranh[3], O: M.tranh[4],
  g: M.la[2], G: M.la[4], L: M.la[5],
});

// ==== ĐỢT 3: CHỖ LÀM ĐỒ, GIAN XƯỞNG, SÀN–CỬA XƯỞNG, DÁNG GIƯƠNG CUNG ====

const grid = (id, rows, colors, w, h) => {
  if (rows.length !== h) throw new Error(`${id}: ${rows.length} hàng (cần ${h})`);
  rows.forEach((r, y) => { if (r.length !== w) throw new Error(`${id} hàng ${y}: ${r.length} cột (cần ${w})`); });
  return from(rows, colors);
};

// ---- 20. ban_che_tre.xong (32 × 24): hai mễ gỗ chữ A cách rộng hai bên, cây tre xanh gác ngang chẻ toác đầu phải thấy lõi ngà, dao quắm mũi cong ghim chỗ chẻ, 3–4 nan vàng dựng bên mễ trái, vỏ bào cuộn dưới đất ----
out['ban_che_tre.xong'] = grid('ban_che_tre.xong', [
  '................................',
  '.....................###........',
  '....................#dc#........',
  '...................#cb#.........',
  '..................##S#..........',
  '.................#S54#..........',
  '...#............#5544#..........',
  '..#K#.#.........##54#...........',
  '.#K#k#K#.........#43#..######...',
  '.#k#K#k############3##43322##...',
  '.#K#k#443244324432#32232wwvw#...',
  '.#k#K#33213321332122101###ww#...',
  '.#K#k#2210221022101101222wwv#...',
  '.#k#d###..........##d##12122#...',
  '.#K#dc#c#........#dc#c#.#####...',
  '.#k#cb#b#........#cb#b#.........',
  '.#K#cb###........#cb###.........',
  '.#k#ccddc#......#ccddc#.........',
  '.#K#b####b#....#b####b#.........',
  '.#k#b#..#b#....#b#..#b#.........',
  '.#K#a#..#a#.wv.#a#..#a#.........',
  '.#k#a#.#a#.w#vw.#a#.#a#.........',
  '.#K#a#.#a#.v..wv#a#.#a#.........',
  '..####..##......##...##.........',
], {
  a: M.go[1], b: M.go[2], c: M.go[3], d: M.go[4],
  '0': M.tre[0], '1': M.tre[1], '2': M.tre[2], '3': M.tre[3], '4': M.tre[4],
  k: M.treKho[3], K: M.treKho[4],
  S: M.stone[5], '5': M.stone[4],
  w: M.vua[5], v: M.vua[4],
}, 32, 24);

// ---- 21. ban_moc.xong (32 × 24): bàn mộc mặt dày nhìn chếch, cái đục, cuộn da; cây cung tre dài cong hình cánh cung rõ dựng chéo trước bàn (nổi bật nhất), dây mắc một đầu buông mềm ----
out['ban_moc.xong'] = grid('ban_moc.xong', [
  '................................',
  '...................###..........',
  '.................##LK#..........',
  '...............##KK#w...........',
  '.............##K##..w...#####...',
  '............#K##...w...#32222#..',
  '.##########K#ddddd#w..#21k1#4#..',
  '#dddddddd#K#dddddd#v..#10k0#0#..',
  '#dc554#ba#K#ccccccv############.',
  '#dd54#cb#K#cccccccvccccccccccd#.',
  '#cccccc#0K#ccccccvcccccccccccc#.',
  '#bbbbbb#0K#bbbbbbvbbbbbbbbbbbb#.',
  '.##aa###K#aaaaaaavaaaaaaaaaaa##.',
  '..#ba#.#K#a#.....v........#ba#..',
  '..#ba#.#K#.......v........#ba#..',
  '..#ba#..#K#......v........#ba#..',
  '..#ba#..#K#.....v.........#ba#..',
  '..#ba#...#K#....w.........#ba#..',
  '..#ba#####K#...#w#########ba#...',
  '..#ba#####KK#..#bbbbbbbbbbba#...',
  '..#ba#....#KK#.#aaaaaaaaaaaa#...',
  '..#ba#.....#LK##a#........#a#...',
  '..#a#.......###.##........#a#...',
  '..###.....................###...',
], {
  a: M.goToi[1], b: M.go[2], c: M.go[3], d: M.go[4],
  '5': M.stone[5], '4': M.stone[4],
  '0': M.vach[0], '1': M.vach[1], '2': M.vach[2], '3': M.vach[3],
  k: M.treKho[2], K: M.treKho[4], L: M.treKho[5],
  w: M.vua[5], v: M.vua[4],
}, 32, 24);

// ---- 22. gian.xuong (80 × 64): vẽ chồng lên nha_nguoi_choi.xong.png — bó tre cao thấp x 0..10 y 30..63 có hai đai lạt; khung căng da tựa vách trái x 13..25 y 45..63 ----
{
  const p = new P(80, 64);
  const bambooBundle = grid('gian.xuong.tre', [
    '..##.......',
    '.#43#..##..',
    '.#32#.#43#.',
    '.#32###32#.',
    '#43#32#32#.',
    '#32#21#21##',
    '#21#32#324#',
    '#32#00#003#',
    '#00#32#322#',
    '#32#21#211#',
    '#21#32#322#',
    '#32#21#211#',
    '#21#32#322#',
    '#KKKKKKKKK#',
    '#kkkkkkkkk#',
    '#32#21#211#',
    '#21#32#322#',
    '#00#21#211#',
    '#32#00#002#',
    '#21#32#321#',
    '#32#21#212#',
    '#21#32#321#',
    '#32#21#212#',
    '#21#32#321#',
    '#KKKKKKKKK#',
    '#kkkkkkkkk#',
    '#32#21#211#',
    '#21#32#322#',
    '#32#21#211#',
    '#00#32#322#',
    '#21#00#001#',
    '#21#21#211#',
    '#11#11#111#',
    '.#########.',
  ], {
    '0': M.tre[0], '1': M.tre[1], '2': M.tre[2], '3': M.tre[3], '4': M.tre[4],
    k: M.treKho[2], K: M.treKho[4],
  }, 11, 34);
  const hideFrame = grid('gian.xuong.da', [
    '.##.......##.',
    '##K#######K##',
    '#dKKKKKKKKKd#',
    '.#K#v...v#K#.',
    '.#c#.#2#.#c#.',
    '.#c#v443v#c#.',
    '.#c##4543#c#.',
    '.#c#45543#c#.',
    '.#c#v443v#c#.',
    '.#c#45432#c#.',
    '.#c#44432#c#.',
    '.#c#v332v#c#.',
    '.#c#33322#c#.',
    '.#c#v2#2v#c#.',
    '.#c#v...v#c#.',
    '##K#######K##',
    '#dKKKKKKKKKd#',
    '.#b#.....#b#.',
    '.###.....###.',
  ], {
    b: M.go[1], c: M.go[2], d: M.go[3],
    K: M.treKho[4],
    '2': M.vach[2], '3': M.vach[3], '4': M.vach[4], '5': M.vach[5],
    v: M.vua[4],
  }, 13, 19);
  p.put(bambooBundle, 0, 30);
  p.put(hideFrame, 13, 45);
  out['gian.xuong'] = p;
}

// ---- 23 & 24. san_xuong & cua_xuong (32 × 16): hai ô đất nện lấp kín không chấm lẻ, 3–4 vệt đất nén ngang mờ dài 3–6 px, hai vỏ bào cuộn, một mảnh tre mỗi ô ----
const FLOOR_COL = {
  '2': M.vach[2], '3': M.vach[3], '4': M.vach[4],
  s: M.treKho[4], S: M.treKho[5],
  g: M.tre[2], G: M.tre[3],
};
const SAN_XUONG_ROWS = [
  [
    '3333333333333333',
    '3332222333333333',
    '3333333333333333',
    '3333333333444433',
    '333sS33333333333',
    '3332s33333333333',
    '3333333333333333',
    '3333333333GG3333',
    '332222233gG23333',
    '3333333333333333',
    '3333333333333333',
    '3333333333sS3333',
    '3333333333s23333',
    '3344444333333333',
    '3333333333222233',
    '3333333333333333',
  ],
  [
    '3333333333333333',
    '3333333344443333',
    '3333333333333333',
    '3333333333sS3333',
    '33333333332s3333',
    '3222223333333333',
    '3333333333333333',
    '333GG33333333333',
    '3332Gg3334444433',
    '3333333333333333',
    '3333333333333333',
    '3333sS3333333333',
    '3333s23332222233',
    '3333333333333333',
    '3333444333333333',
    '3333333333333333',
  ],
];
out['san_xuong'] = strip('san_xuong', SAN_XUONG_ROWS, FLOOR_COL);
{
  const cua = new P(32, 16).put(out['san_xuong'], 0, 0);
  cua.rect(0, 0, 32, 2, M.goToi[2]).rect(0, 14, 32, 2, M.goToi[2]);
  out['cua_xuong'] = cua;
}

// ---- 25. dang.giuong_cung (48 × 96): hai cột (kéo căng, vừa buông), bốn hàng (xuống, lên, trái, phải), khung 24 × 24, dây 1 px KHÔNG bọc viền ----
// Chú ý tọa độ StandingView.cs: Hàng xuống/lên tay vẽ lệch +5 px sang phải nên cung đặt lệch trái về x=7 cho giữa ngực người chơi;
// hàng trái/phải đặt tay cầm ở x=15 (trước tay phải 3 px) để cung vươn trước người, dây không cắt ngang mắt.
const BOW_COL = {
  k: M.treKho[2], K: M.treKho[4], L: M.treKho[5], g: M.go[1],
  s: M.vua[4], w: M.vua[5],
  a: M.go[3], A: M.stone[5], d: M.stone[2],
};
{
  // Hàng 3 (Phải): cung đứng dọc, tay cầm ở (15, 12), mũi tên chỉ sang phải.
  const rightDraw = grid('dang.giuong_cung.phai0', [
    '........................',
    '........................',
    '........................',
    '..........##............',
    '.........#K##...........',
    '..........s#K#..........',
    '..........s.#K#.........',
    '.........s...#K#........',
    '.........s....#K#.......',
    '........s.....#K#.......',
    '........s......#g#......',
    '......w.s......#g#...#..',
    '......wsa#aaaaa#g#aaaAd.',
    '......w.s......#g#...#..',
    '........s......#g#......',
    '........s.....#K#.......',
    '.........s....#K#.......',
    '.........s...#K#........',
    '..........s.#K#.........',
    '..........s#K#..........',
    '.........#K##...........',
    '..........##............',
    '........................',
    '........................',
  ], BOW_COL, 24, 24);
  const rightLoose = grid('dang.giuong_cung.phai1', [
    '........................',
    '........................',
    '............##..........',
    '...........#K#..........',
    '............s#K#........',
    '............s.#K#.......',
    '............s.#K#.......',
    '............s..#K#......',
    '............s..#K#......',
    '............s..#K#......',
    '............s..#g#......',
    '............s..#g#....#.',
    '............s..#g#.waaAd',
    '............s..#g#....#.',
    '............s..#g#......',
    '............s..#K#......',
    '............s..#K#......',
    '............s..#K#......',
    '............s.#K#.......',
    '............s.#K#.......',
    '............s#K#........',
    '...........#K#..........',
    '............##..........',
    '........................',
  ], BOW_COL, 24, 24);

  // Hàng 0 (Xuống): cung nằm ngang giữa ngực (tâm x=7 do tay vẽ lệch +5 px), mũi tên chỉ xuống.
  const downDraw = grid('dang.giuong_cung.xuong0', [
    '........................',
    '........................',
    '........................',
    '........................',
    '......w#w...............',
    '......waw...............',
    '.....ssass..............',
    '...ss..a..ss............',
    '.ss....a....ss..........',
    '##s....a....s##.........',
    '#KK#...a...#KK#.........',
    '.##KK#gga#KK##..........',
    '....##ggg##.............',
    '......#a#...............',
    '......#a#...............',
    '......#a#...............',
    '......#a#...............',
    '......#a#...............',
    '.....#dAd#..............',
    '......#A#...............',
    '.......#................',
    '........................',
    '........................',
    '........................',
  ], BOW_COL, 24, 24);
  const downLoose = grid('dang.giuong_cung.xuong1', [
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '##...........##.........',
    '#KsssssssssssK#.........',
    '.#KKK#ggg#KKK#..........',
    '....##ggg##.............',
    '.....#####..............',
    '........................',
    '........................',
    '......waw...............',
    '.......a................',
    '.......a................',
    '......#a#...............',
    '.....#dAd#..............',
    '......#A#...............',
    '.......#................',
    '........................',
  ], BOW_COL, 24, 24);

  // Hàng 1 (Lên): quay lưng nên người che giữa khung; cung mở rộng sang hai bên (x=1..20) để lộ rõ hai đầu cánh cung và mũi tên chỉ lên bên vai phải.
  const upDraw = grid('dang.giuong_cung.len0', [
    '..........#.............',
    '.........#A#............',
    '........#dAd#...........',
    '.........#a#............',
    '.........#a#............',
    '......###ggg###.........',
    '...###KKKggaKKK###......',
    '..#KK#....a....#KK#.....',
    '.#K##s....a....s##K#....',
    '..#..ss...a...ss..#.....',
    '.......ss.a.ss..........',
    '........ssass...........',
    '.........waw............',
    '.........w#w............',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
  ], BOW_COL, 24, 24);
  const upLoose = grid('dang.giuong_cung.len1', [
    '..........#.............',
    '.........#A#............',
    '........#dAd#...........',
    '.........#a#............',
    '..........a.............',
    '.........waw............',
    '........................',
    '.......#######..........',
    '...####KKgggKK####......',
    '.##KKK###ggg###KKK##....',
    '#KKsssssssssssssssKK#...',
    '.##...............##....',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
  ], BOW_COL, 24, 24);

  const bowSheet = new P(48, 96);
  // Hàng 0: Xuống
  bowSheet.put(downDraw, 0, 0).put(downLoose, 24, 0);
  // Hàng 1: Lên
  bowSheet.put(upDraw, 0, 24).put(upLoose, 24, 24);
  // Hàng 2: Trái (ảnh lật ngang của hàng phải)
  bowSheet.put(rightDraw.flip(), 0, 48).put(rightLoose.flip(), 24, 48);
  // Hàng 3: Phải
  bowSheet.put(rightDraw, 0, 72).put(rightLoose, 24, 72);
  out['dang.giuong_cung'] = bowSheet;
}

// Ghi tất cả PNG vào game/art/
for (const [id, pic] of Object.entries(out)) {
  pic.save(path.join(ART, `${id}.png`));
}

// ---- Xuất ảnh xem thử phóng 6 lần (art_src/xem_thu/san_hai.png) đủ cả 3 đợt cạnh hình mẫu ----
const ref = n => P.load(path.join(ART, `${n}.png`));
const preview = new P(264, 224).rect(0, 0, 264, 224, M.co[3]);

const putFrames = (pic, x0, y0, n) => {
  for (let i = 0; i < n; i++) preview.put(pic, x0 + i * 18, y0, i * 16, 0, 16, 16);
};
// Cột trái (x 4..120): Đợt 1 & Đợt 2 cạnh mẫu
putFrames(out['thu.tho_rung'], 4, 4, 3);
preview.put(ref('ga'), 68, 4);
preview.put(ref('vit'), 90, 4);

putFrames(out['thu.ga_rung'], 4, 24, 3);
preview.put(ref('ga'), 68, 24);

putFrames(out['thu.chim_cu'], 4, 44, 3);
preview.put(ref('vit'), 68, 44);

preview.put(out['vet.tho_rung'], 4, 66);
preview.put(out['vet.dui'], 24, 66);
putFrames(out['bay'], 48, 66, 2);

preview.put(out['bui_mang'], 4, 88);
preview.put(out['cum_nam'], 24, 88);
preview.put(out['cay_la_thuoc'], 44, 88);
preview.put(ref('canh.nam'), 66, 88, 16, 0, 16, 16);
preview.put(ref('canh.duong_xi'), 86, 88);

const wave2Raw = ['mon.thit_rung', 'mon.da_thu', 'mon.mang', 'mon.nam', 'mon.la_thuoc', 'mon.bay_tre'];
wave2Raw.forEach((id, i) => preview.put(out[id], 4 + i * 19, 110));

const wave2Cook = ['mon_an.thit_nuong', 'mon_an.canh_mang', 'mon_an.nam_xao', 'mon_an.nuoc_la'];
wave2Cook.forEach((id, i) => preview.put(out[id], 4 + i * 19, 134));
preview.put(ref('mon.banh_chung'), 82, 134, 0, 0, 16, 16);
preview.put(ref('mon_an.canh_rau'), 102, 134);

// Dưới trái (y 156..220): Đợt 3 — bàn chẻ tre, bàn mộc, sàn & cửa xưởng cạnh mẫu
preview.put(out['ban_che_tre.xong'], 4, 158);
preview.put(ref('gian_dieu.xong'), 40, 154);
preview.put(out['ban_moc.xong'], 4, 190);
preview.put(ref('ban_ghe_trong.xong'), 40, 196);
preview.put(out['san_xuong'], 78, 190);
preview.put(out['cua_xuong'], 78, 208);

// Cột phải (x 128..260): gian.xuong chồng lên nhà, cạnh dang.giuong_cung & dang.chat_tre
preview.put(ref('nha_nguoi_choi.xong'), 128, 4).put(out['gian.xuong'], 128, 4);
preview.put(ref('nha_nguoi_choi.xong'), 128, 72)
  .put(ref('gian.bep'), 128, 72).put(ref('gian.gian_giua'), 128, 72)
  .put(ref('gian.hien'), 128, 72).put(ref('gian.buong_chua'), 128, 72)
  .put(out['gian.xuong'], 128, 72);

preview.put(out['dang.giuong_cung'], 212, 4);
preview.put(ref('dang.chat_tre'), 212, 108);
preview.put(ref('san_bep'), 128, 146);
preview.put(ref('cua_bep'), 164, 146);
preview.put(out['san_xuong'], 128, 168);
preview.put(out['cua_xuong'], 164, 168);

fs.mkdirSync(path.dirname(XEM), { recursive: true });
preview.scale(6).save(XEM);

const idx = process.argv.indexOf('--nhap');
if (idx >= 0 && process.argv[idx + 1]) {
  const dir = process.argv[idx + 1];
  fs.mkdirSync(dir, { recursive: true });
  preview.scale(3).save(path.join(dir, 'san_hai_3x.png'));
  preview.scale(6).save(path.join(dir, 'san_hai_6x.png'));
  // Ảnh phóng 12 lần riêng phần sửa đợt 1–2 và bàn/sàn đợt 3
  preview.crop(0, 0, 124, 154).scale(12).save(path.join(dir, 'san_hai_12x_items.png'));
  preview.crop(0, 152, 120, 72).scale(12).save(path.join(dir, 'san_hai_12x_ban.png'));

  // Ghép thử gian.xuong với từng gian.* theo CẢ HAI thứ tự chồng
  const gianIds = ['gian.bep', 'gian.gian_giua', 'gian.hien', 'gian.buong_chua'];
  const tg = new P(4 * 84 + 4, 2 * 68 + 4).rect(0, 0, 4 * 84 + 4, 2 * 68 + 4, M.co[3]);
  gianIds.forEach((gid, i) => {
    const bx = 4 + i * 84;
    // Hàng 0: gian.xuong đè lên gian.*
    tg.put(ref('nha_nguoi_choi.xong'), bx, 4).put(ref(gid), bx, 4).put(out['gian.xuong'], bx, 4);
    // Hàng 1: gian.* đè lên gian.xuong
    tg.put(ref('nha_nguoi_choi.xong'), bx, 72).put(out['gian.xuong'], bx, 72).put(ref(gid), bx, 72);
  });
  tg.scale(3).save(path.join(dir, 'test_gian_3x.png'));

  // Ghép thử san_xuong 6 × 4 + cua_xuong
  const ts = new P(6 * 16 + 8, 5 * 16 + 12).rect(0, 0, 6 * 16 + 8, 5 * 16 + 12, M.co[3]);
  for (let r = 0; r < 4; r++) for (let c = 0; c < 6; c++) {
    const tile = ((r * 3 + c) % 2) * 16;
    ts.put(out['san_xuong'], 4 + c * 16, 4 + r * 16, tile, 0, 16, 16);
  }
  for (let c = 0; c < 6; c++) ts.put(out['cua_xuong'], 4 + c * 16, 4 + 4 * 16 + 4, (c % 2) * 16, 0, 16, 16);
  ts.scale(6).save(path.join(dir, 'test_san_6x.png'));

  // Ghép thử dang.giuong_cung lên nguoi_choi.png đúng tọa độ StandingView.cs (HandHeight=9, HandSide=5, HandAhead=3)
  const person = ref('nguoi_choi');
  const offsets = [[5, 11], [5, 11], [-3, 11], [3, 11]];   // xuống, lên, trái, phải
  const td = new P(4 * 34 + 8, 2 * 40 + 8).rect(0, 0, 4 * 34 + 8, 2 * 40 + 8, M.co[3]);
  for (let row = 0; row < 4; row++) {
    for (let col = 0; col < 2; col++) {
      const px = 8 + row * 34, py = 6 + col * 40;
      const [ox, oy] = offsets[row];
      if (row === 1) {
        // Quay lên: công cụ vẽ phía sau hoặc trước tùy dáng, kiểm cả tay cầm chạm cung
        td.put(out['dang.giuong_cung'], px + ox, py + oy, col * 24, row * 24, 24, 24);
        td.put(person, px, py, 0, row * 32, 24, 32);
      } else {
        td.put(person, px, py, 0, row * 32, 24, 32);
        td.put(out['dang.giuong_cung'], px + ox, py + oy, col * 24, row * 24, 24, 24);
      }
    }
  }
  td.scale(6).save(path.join(dir, 'test_dang_6x.png'));
}
console.log('Đã ghi 25 tệp PNG đợt 1, 2 & 3 và art_src/xem_thu/san_hai.png.');
