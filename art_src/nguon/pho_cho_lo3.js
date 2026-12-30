// Lô 3 đề bài Phố chợ (art_src/de_bai/pho_cho.md):
// 12 món hàng lạ bày trong nhà (*.xong.png) + mon.mat_ong.png, mon_an.bun_rieu.png, dau.sap_vang.png.
// Vẽ hoàn toàn bằng mã từ lưới ký tự từng điểm ảnh, dùng lại tools/hinh/{png,mau,khung}.js.
// Chạy: node art_src/nguon/pho_cho_lo3.js [--nhap <thu_muc_nhap>]

const P = require('../../tools/hinh/png.js');
const M = require('../../tools/hinh/mau.js');
const { from } = require('../../tools/hinh/khung.js');
const path = require('path');
const fs = require('fs');

const ROOT = path.join(__dirname, '../..');
const ART = path.join(ROOT, 'game/art');
const XEM = path.join(ROOT, 'art_src/xem_thu/pho_cho_lo3.png');

// Các màu hợp lệ bổ sung từ ART_UI_SPEC.md mục 4.1, 4.2, 4.3 và 6.3 (màu tóc, màu áo).
const EXTRA = {
  tocDen: '#2C222F', tocNau: '#6F463C', tocHung: '#A35A36',
  aoCham: '#3F5A8C', aoXanh: '#4A8A58', aoDo: '#B9373A', aoNghe: '#CC8D38', aoNau: '#6B4336',
  non: ['#865A2B', '#BD8A45', '#E2B765', '#F7DC97', '#FFF3CB'],
  denSang: '#FFDC82', denVang: '#FBBE55', denCam: '#E8963A', denQuang: '#FFE3B0',
};

// Tập hợp toàn bộ màu hợp lệ trong ART_UI_SPEC.md mục 1, 4 và 6.3.
const VALID_COLORS = new Set([
  M.vien[0],
  ...M.co, ...M.la, ...M.laHa, ...M.dat, ...M.gach, ...M.nuoc, ...M.ngoi, ...M.tranh,
  ...M.voi, ...M.vach, ...M.go, ...M.goToi, ...M.tre, ...M.treKho, ...M.stone, ...M.vua,
  ...M.thoc, ...M.da, ...M.cham, ...M.toc,
  EXTRA.tocDen, EXTRA.tocNau, EXTRA.tocHung,
  EXTRA.aoCham, EXTRA.aoXanh, EXTRA.aoDo, EXTRA.aoNghe, EXTRA.aoNau,
  ...EXTRA.non,
  EXTRA.denSang, EXTRA.denVang, EXTRA.denCam, EXTRA.denQuang,
]);

function grid(name, w, h, rows, colors) {
  if (rows.length !== h) throw new Error(`${name}: số hàng ${rows.length} !== ${h}`);
  rows.forEach((r, y) => {
    if (r.length !== w) throw new Error(`${name} hàng ${y}: số cột ${r.length} !== ${w} ("${r}")`);
    for (let x = 0; x < w; x++) {
      const ch = r[x];
      if (ch !== '.' && ch !== '#' && !(ch in colors)) {
        throw new Error(`${name} (${x},${y}): ký tự chưa khai màu '${ch}'`);
      }
    }
  });
  const pic = from(rows, colors);
  for (let y = 0; y < h; y++) {
    for (let x = 0; x < w; x++) {
      const i = (y * w + x) * 4;
      const a = pic.d[i + 3];
      if (a !== 0 && a !== 255) throw new Error(`${name} (${x},${y}): alpha ${a}`);
      if (a === 255) {
        const hex = pic.get(x, y);
        if (!VALID_COLORS.has(hex)) throw new Error(`${name} (${x},${y}): màu ngoài bảng ${hex}`);
      }
    }
  }
  return pic;
}

const out = {};

// ============================================================================
// 1. RỐI NƯỚC — roi_nuoc.xong.png (16 × 32)
// Chú Tễu bụng phệ sơn son, hai chỏm tóc trái đào, khố đỏ viền vàng,
// tay trái giơ cao vẫy, tay phải dang ra, đứng trên bệ sóng nước cuộn bọt.
// ============================================================================
out['roi_nuoc.xong'] = grid('roi_nuoc.xong', 16, 32, [
  '................', // y=0
  '...##......##...', // y=1  hai chỏm tóc trái đào
  '..#tt#....#tt#..', // y=2
  '...#r######r#...', // y=3  dải buộc đỏ, đỉnh đầu tròn
  '...#33322221#...', // y=4
  '.##.#332221#....', // y=5  bàn tay trái giơ cao
  '#32##3#22#1#....', // y=6  đôi mắt vui
  '#32##3m22m1#....', // y=7  má hồng
  '#21#.#2001#.....', // y=8  miệng cười
  '.#21#.#11#......', // y=9  cổ
  '.#21########....', // y=10 vai
  '..#223332221##..', // y=11 ngực + tay phải dang ra
  '...##3332221#2#.', // y=12
  '...#33332221#21#', // y=13 bụng phệ tròn nhô ra
  '..#333332221##1#', // y=14
  '..#333322221#.#.', // y=15
  '..#332202211#...', // y=16 rốn chú Tễu
  '..#222221110#...', // y=17 bụng dưới tròn
  '...#yYYYYyy#....', // y=18 thắt lưng vàng
  '...#rRRRRrr#....', // y=19 khố đỏ
  '...#21#RR#10#...', // y=20 hai đùi trần + vạt khố đỏ rủ giữa
  '...#21#Rr#10#...', // y=21
  '...#21#rR#10#...', // y=22
  '...#10#yY#00#...', // y=23 viền vàng vạt khố
  '.###10####00###.', // y=24 đầu sóng cuộn quanh chân
  '#FFe#FFddFF#eFF#', // y=25 bọt sóng trắng cuộn cao hai bên
  '#FeddedwwdeddeF#', // y=26 sóng xanh lam cuộn
  '#dwwdwbbwbwdwwb#', // y=27
  '.#wbbwbbabwbbba#', // y=28
  '.##############.', // y=29 viền bệ gỗ
  '.#GGGGggkkkkss#.', // y=30 bệ gỗ sơn tối
  '..############..', // y=31
], {
  t: EXTRA.tocDen,
  '0': M.da[0], '1': M.da[1], '2': M.da[2], '3': M.da[3],
  m: M.ngoi[4],
  R: EXTRA.aoDo, r: M.ngoi[1],
  y: M.thoc[4], Y: M.thoc[3],
  a: M.nuoc[0], b: M.nuoc[1], w: M.nuoc[2], d: M.nuoc[3], e: M.nuoc[4], F: M.nuoc[5],
  G: M.go[4], g: M.go[3], k: M.go[1], s: M.go[0],
});

// ============================================================================
// 2. TRANH ĐÀN GÀ — tranh_ga.xong.png (16 × 26)
// Tranh Đông Hồ đàn gà mẹ con: khổ vuông rộng treo sào tre hai đầu, giấy điệp
// sáng, gà mẹ ở giữa, đàn gà con vàng xoay vòng quanh mẹ, không chữ.
// ============================================================================
out['tranh_ga.xong'] = grid('tranh_ga.xong', 16, 26, [
  '................', // y=0
  '.......s........', // y=1  móc treo
  '.....s...s......', // y=2  dây treo 1 px không bọc viền
  '...s.......s....', // y=3
  '################', // y=4  sào tre trên đua rộng 16 px
  '#BbbbBBBBbbbbbb#', // y=5
  '##kkkkkkkkkkkk##', // y=6
  '.#qPPPPPPPPPPq#.', // y=7  giấy điệp sáng
  '.#PPyYPPPPPPpP#.', // y=8  gà con 1 (trên trái)
  '.#Po#YPPPyY#pP#.', // y=9  gà con 2 (trên lưng mẹ)
  '.#PPPPPRRPYyPP#.', // y=10 mào đỏ gà mẹ
  '.#PPPPg#gPPPTp#.', // y=11 đầu gà mẹ + đuôi cong
  '.#PPPogGgPPtTp#.', // y=12 cổ gà mẹ + đuôi đậm
  '.#PPPPGGgGGtPp#.', // y=13 lưng gà mẹ
  '.#PyYPPGGggTpp#.', // y=14 gà con 3 (trái) + mình gà mẹ
  '.#P#YoPggdd#pp#.', // y=15
  '.#PPPPP#ddddpp#.', // y=16
  '.#PPPPPPkPkPpp#.', // y=17 chân gà mẹ
  '.#PPyYPPkPkPPp#.', // y=18 gà con 4 (dưới trái)
  '.#PP#YoPPPyYpp#.', // y=19 gà con 5 (dưới phải)
  '.#PPPPPpPPY#op#.', // y=20
  '.#qppppppppppq#.', // y=21 mép dưới giấy điệp
  '################', // y=22 sào tre dưới đua rộng 16 px
  '#BbbbBBBBbbbbbb#', // y=23
  '#kkkkkkkkkkkkkk#', // y=24
  '.##############.', // y=25
], {
  s: M.go[1],
  B: M.treKho[4], b: M.treKho[3], k: M.treKho[1],
  P: M.voi[5], p: M.voi[4], q: M.voi[3],
  R: EXTRA.aoDo,
  g: M.ngoi[4], G: M.ngoi[3], d: M.ngoi[1],
  t: M.goToi[1], T: M.goToi[0],
  y: M.thoc[4], Y: M.thoc[3], o: M.ngoi[3],
});

// ============================================================================
// 3. TRANH CÁ CHÉP — tranh_ca.xong.png (16 × 32)
// Tranh Lý ngư vọng nguyệt: cuộn tranh dọc cao mảnh (16 × 32), trục gỗ tròn
// hai đầu nhô rộng + tua lụa đỏ đáy, giấy điệp sáng, mặt trăng tròn trên nền
// mây lam, một con cá chép đỏ cam uốn cong lớn ngắm trăng, không chữ.
// ============================================================================
out['tranh_ca.xong'] = grid('tranh_ca.xong', 16, 32, [
  '.......s........', // y=0
  '......s.s.......', // y=1  dây treo 1 px không bọc viền
  '.....s...s......', // y=2
  '....s.....s.....', // y=3
  '################', // y=4  trục gỗ trên
  '#WWwwWWWWWWwwWW#', // y=5
  '###kkkkkkkkkk###', // y=6
  '..#PbbmmbbPPP#..', // y=7  vầng mây lam quanh mặt trăng
  '..#PbMMMmbbPP#..', // y=8  mặt trăng tròn sáng
  '..#PbMMMmbbPP#..', // y=9
  '..#PbbmmbbPPP#..', // y=10
  '..#PPPPPPPPpP#..', // y=11 giấy điệp sáng
  '..#PP#rrPPPPP#..', // y=12 đầu cá chép ngước ngắm trăng
  '..#Pr#RRrPPPP#..', // y=13 mắt cá + má đỏ son
  '..#PPrrRRRPPP#..', // y=14 thân cá uốn cong lớn sang phải
  '..#PPPyYRRRrP#..', // y=15 bụng vàng + vây lưng đỏ
  '..#PPPPyYRRrP#..', // y=16
  '..#PPPPyYRRRP#..', // y=17
  '..#PPPyYRRRdP#..', // y=18
  '..#PPyYRRddPP#..', // y=19
  '..#P#RRddPPPP#..', // y=20 cuống đuôi uốn ngược sang trái
  '..#PdRRrRPPPP#..', // y=21 đuôi cá rẽ thùy
  '..#PrRPRrPPPP#..', // y=22
  '..#pbbBBBBbbp#..', // y=23 sóng nước xanh lam
  '..#pBBbbbbBBp#..', // y=24
  '..#ppPPPPPPpp#..', // y=25
  '################', // y=26 trục gỗ dưới
  '#WWwwWWWWWWwwWW#', // y=27
  '#kkkkkkkkkkkkkk#', // y=28
  '######RRRR######', // y=29 tua đỏ đáy cuộn tranh
  '......#Rr#......', // y=30
  '......####......', // y=31
], {
  s: M.go[1],
  W: M.go[3], w: M.go[4], k: M.go[0],
  P: M.voi[5], p: M.voi[4],
  b: M.nuoc[4], B: M.nuoc[2],
  m: M.nuoc[3], M: M.thoc[5],
  R: EXTRA.aoDo, r: M.ngoi[4], d: M.ngoi[1],
  y: M.thoc[4], Y: M.thoc[3],
});

// ============================================================================
// 4. ĐÈN KÉO QUÂN — den_keo_quan.xong.png (16 × 32)
// Đèn kéo quân lục giác Bắc Bộ (không kiểu đèn lồng tròn Trung Quốc):
// chóp nhọn sáu cạnh, thân cao thấy 3 mặt giấy sáng ngăn bằng nan tre đứng,
// bóng người cưỡi ngựa sẫm nổi trên mặt giữa, đáy lục giác và 3 dải tua hở.
// ============================================================================
out['den_keo_quan.xong'] = grid('den_keo_quan.xong', 16, 32, [
  '.......##.......', // y=0
  '......#YY#......', // y=1
  '.....##yy##.....', // y=2
  '....#RYYYYR#....', // y=3  chóp lục giác
  '...#rRyyyyRr#...', // y=4
  '..#BRRrrrrRRB#..', // y=5
  '.#BBbYYYYYYbBB#.', // y=6  góc chóp nhô
  '################', // y=7  vành trên
  '.#LLbWWWWWWbGG#.', // y=8  3 mặt sáng ngăn bởi 2 nan tre dọc (x=4, x=11)
  '.#LLbWWWWWWbGG#.', // y=9
  '.#LLbWW##WWbGG#.', // y=10 đầu người cưỡi ngựa
  '.#LLbW###WWbGG#.', // y=11 cầm giáo nghiêng trái
  '.#LLbWW##WWbGG#.', // y=12 thân người cưỡi
  '.#LLb##s#WWbGG#.', // y=13 đầu ngựa hướng trái
  '.#LLb#####WbGs#.', // y=14 lưng ngựa phi + bóng đoàn quân mặt phải
  '.#LLbW####WbGs#.', // y=15
  '.#LLb#W#WW#bGs#.', // y=16 chân ngựa đang phi
  '.#LLb#WW#W#bGG#.', // y=17
  '.#LLbWWWWWWbGG#.', // y=18
  '.#LLbWWWWWWbGG#.', // y=19
  '.#LLbLLWWGGbGG#.', // y=20 ánh đèn ấm phía dưới
  '################', // y=21 vành đáy
  '.#BBbRRRRRRbBB#.', // y=22
  '..#bYYYYYYYYb#..', // y=23
  '..############..', // y=24
  '..#R#..##..#R#..', // y=25 3 chùm tua đỏ-vàng hở nhau
  '..#r#.#YY#.#r#..', // y=26
  '..#Y#.#RR#.#Y#..', // y=27
  '..#R#.#Rr#.#R#..', // y=28
  '...#..#YY#..#...', // y=29
  '......#RR#......', // y=30
  '......####......', // y=31
], {
  Y: M.thoc[4], y: M.thoc[3],
  R: EXTRA.aoDo, r: M.ngoi[1],
  B: M.treKho[4], b: M.treKho[1],
  W: M.vua[5], L: EXTRA.denSang, G: M.tranh[4],
  s: M.goToi[1],
});

// ============================================================================
// 5. LỒNG CHIM — long_chim.xong.png (16 × 32)
// Lồng chim tre vòm tròn treo trên cọc cong bên trái; vòm nan tre mở thấy hở
// xuyên nền; bên trong là chú chim chào mào có mào đen, má trắng, chấm đỏ.
// ============================================================================
out['long_chim.xong'] = grid('long_chim.xong', 16, 32, [
  '....######......', // y=0  cần cong vươn phải
  '..##BBBBBB##....', // y=1
  '.#BB######BB#...', // y=2  móc treo
  '.#b#.....#k#....', // y=3
  '.#B#....####....', // y=4  chóp lồng
  '.#B#...#BBBB#...', // y=5  vòm nan tre
  '.#k#..#B.b..B#..', // y=6  khe hở xuyên nền
  '.#B#.#B..b...B#.', // y=7
  '.#B#.#b.b..b.b#.', // y=8
  '.#k#.#BBBBBBBB#.', // y=9  vành đai ngang
  '.#B#.#B.b..b.B#.', // y=10 nan thưa thấy hở
  '.#B#.#B.b#tb.B#.', // y=11 mào nhọn chào mào
  '.#k#.#B.b#t#bB#.', // y=12 đầu đen
  '.#B#.#B.#twR#Y#.', // y=13 má trắng, chấm tai đỏ, mỏ vàng
  '.#B#.#B#gGGwwB#.', // y=14 lưng nâu, ngực kem
  '.#k#.#B#ggwwwB#.', // y=15
  '.#B#.#B#t#gg#B#.', // y=16 đuôi chúc xuống
  '.#B#.#B.t#k#bB#.', // y=17 chân đậu cầu
  '.#k#.#BkkkkkkB#.', // y=18 cầu đậu
  '.#B#.#B.b..b.B#.', // y=19
  '.#B#.#BBBBBBBB#.', // y=20 đáy lồng tre
  '.#k#.#bBBBBBBb#.', // y=21
  '.#B#..#bbbbbb#..', // y=22
  '.#B#..##....##..', // y=23 hai chân đế nhỏ của lồng treo
  '.#k#............', // y=24 khoảng hở dưới lồng
  '.#B#............', // y=25
  '.#B#............', // y=26
  '.#k#............', // y=27
  '.#B#............', // y=28
  '##B##...........', // y=29 chân đế cọc
  '#bbb#...........', // y=30
  '#####...........', // y=31
], {
  B: M.treKho[4], b: M.treKho[2], k: M.treKho[1],
  t: EXTRA.tocDen,
  w: M.vua[5], R: EXTRA.aoDo, Y: M.thoc[4],
  G: M.go[3], g: M.go[2],
});

// ============================================================================
// 6. BÌNH MEN LAM — binh_men.xong.png (16 × 32)
// Bình gốm men lam cổ thắt bụng phình vẽ hoa cúc dây lam, đặt trên đôn gỗ nhỏ.
// ============================================================================
out['binh_men.xong'] = grid('binh_men.xong', 16, 32, [
  '................', // y=0
  '....########....', // y=1  miệng loe
  '...#WwwIIbbw#...', // y=2
  '....#WWbbcc#....', // y=3
  '.....#WWwc#.....', // y=4  cổ thắt mảnh!
  '.....#WbIc#.....', // y=5  chỉ lam trên cổ
  '.....#WWwc#.....', // y=6
  '.....#WWwc#.....', // y=7
  '.....#WWwc#.....', // y=8
  '.....#WbIc#.....', // y=9  chỉ lam chân cổ
  '....#WWWwwc#....', // y=10 vai mở rộng
  '...#WWbIIbWc#...', // y=11 diềm cánh sen lam
  '..#WWbWwwWbIc#..', // y=12
  '..#WWWwwwwwwc#..', // y=13 bụng phình tròn
  '.#WWWwIDDIwwwc#.', // y=14 hoa cúc dây lam
  '.#WWbWDIIDbWcc#.', // y=15 bông cúc lam đậm
  '.#WWIIbWWbIIcc#.', // y=16 nhụy sáng giữa cánh lam
  '.#WWwIIDDIIwcc#.', // y=17 dây lá uốn sang hai bên
  '.#WWbWDIIDbWcc#.', // y=18
  '.#WWWbIwwIbIcc#.', // y=19 cuống lá cúc dây
  '.#WWWwwwwwwccc#.', // y=20
  '..#WWbIIIIbcc#..', // y=21 viền lam dưới bụng
  '..#WWWwwwwccc#..', // y=22
  '...#WWwwwwcc#...', // y=23
  '...#WWbIIbcc#...', // y=24
  '....#WWwwcc#....', // y=25 chân gốm
  '...##########...', // y=26 đôn gỗ chạm
  '..#GGGGggdddd#..', // y=27
  '..#ggggdddddd#..', // y=28
  '..#gg######dd#..', // y=29
  '..#dd#....#ss#..', // y=30
  '..####....####..', // y=31
], {
  W: M.vua[5], w: M.nuoc[5], c: M.nuoc[4],
  b: M.nuoc[2], I: M.nuoc[1], D: M.nuoc[0],
  G: M.goToi[4], g: M.goToi[2], d: M.goToi[1], s: M.goToi[0],
});

// ============================================================================
// 7. QUẠT GIẤY — quat_giay.xong.png (16 × 24)
// Quạt giấy lớn xòe rộng trên giá gỗ: cánh quạt giấy sáng viền đỏ, nửa dưới
// lộ rõ các nan tre tỏa hình rẻ quạt về chốt đồng, đặt trên giá gỗ.
// ============================================================================
out['quat_giay.xong'] = grid('quat_giay.xong', 16, 24, [
  '................', // y=0
  '....########....', // y=1  vòng cung trên quạt xòe
  '..##RRRRRRRR##..', // y=2  viền đỏ son
  '.#RRPPqPPqPPRR#.', // y=3  giấy sáng có nếp gấp nan nhẹ
  '#RPPqPPqPPqPPPR#', // y=4
  '#PPqPRPqPPqPPqP#', // y=5  nhánh hoa đào nhỏ góc trái
  '#PPqPLLPqPPqPpP#', // y=6  lá xanh nhỏ
  '#PPqPPqPPqPPqPp#', // y=7
  '#BPqPPqPPqPPqPB#', // y=8  hai nan cái bên mép
  '.#BBbPbPbPbPBB#.', // y=9  chuyển xuống vùng nan tre hở
  '.#B.b.b.b.b..B#.', // y=10 nan tre xòe tách hở rõ!
  '..#B.b.bb.b.B#..', // y=11
  '...#B.b..b.B#...', // y=12 nan tụ dần về chốt
  '....#BbbbbB#....', // y=13
  '....##bYYb##....', // y=14 chốt quạt
  '...#GG#YY#GG#...', // y=15 ngàm giá gỗ đỡ quạt
  '...#gg####gg#...', // y=16
  '....##gggg##....', // y=17 cổ giá gỗ
  '.....#ggdd#.....', // y=18
  '.....#ggdd#.....', // y=19
  '....#GGggdd#....', // y=20 chân đế loe
  '...#GGggggdd#...', // y=21
  '...#dddddddd#...', // y=22
  '...##########...', // y=23
], {
  R: EXTRA.aoDo,
  P: M.voi[5], p: M.voi[4], q: M.voi[3],
  L: M.la[3],
  B: M.treKho[4], b: M.treKho[2],
  Y: M.thoc[4],
  G: M.goToi[4], g: M.goToi[2], d: M.goToi[1],
});

// ============================================================================
// 8. CHUÔNG GIÓ — chuong_gio.xong.png (16 × 32)
// Chuông gió năm ống tre dài ngắn thả hở (khe trống xuyên nền giữa mỗi ống),
// chụp gáo dừa treo trên cọc gỗ mảnh bên trái, lá gỗ đón gió treo giữa đáy.
// ============================================================================
out['chuong_gio.xong'] = grid('chuong_gio.xong', 16, 32, [
  '................', // y=0
  '.###########....', // y=1  tay cọc vươn ngang
  '#GGGGGGGGGGg#...', // y=2
  '#G#######d#k#...', // y=3
  '#g#.....##k##...', // y=4
  '#G#...##GGggG##.', // y=5  chụp gáo dừa
  '#g#..#GGggdddd#.', // y=6
  '#G#..#dddddddd#.', // y=7
  '#g#...########..', // y=8
  '#G#..s.s.s.s.s..', // y=9  5 sợi dây treo 1 px không bọc viền
  '#g#..T.T.T.T.T..', // y=10 5 ống tre sáng thả hở (x=5,7,9,11,13)
  '#G#..B.B.B.B.B..', // y=11
  '#g#..B.B.B.B.B..', // y=12
  '#G#..n.B.B.B.n..', // y=13 đốt tre
  '#g#..B.T.T.T.B..', // y=14
  '#G#..B.n.B.n.B..', // y=15
  '#g#..T.B.B.B.k..', // y=16 ống 5 ngắn nhất
  '#G#..k.B.n.B....', // y=17 ống 1
  '#g#....B.B.B....', // y=18
  '#G#....T.B.T....', // y=19
  '#g#....B.B.k....', // y=20 ống 4
  '#G#....k.T......', // y=21 ống 2
  '#g#......B......', // y=22 ống 3 dài nhất
  '#G#......n......', // y=23
  '#g#......k......', // y=24
  '#G#......s......', // y=25 dây treo lá đón gió
  '#g#.....###.....', // y=26 lá gỗ sơn son đón gió
  '#G#....#RYR#....', // y=27
  '#g#....#rRr#....', // y=28
  '##G##...###.....', // y=29 chân đế cọc gỗ
  '#ggdd#..........', // y=30
  '######..........', // y=31
], {
  G: M.go[4], g: M.go[3], d: M.go[1],
  s: M.treKho[1],
  T: M.treKho[5], B: M.treKho[4], n: M.treKho[2], k: M.vien[0],
  R: EXTRA.aoDo, r: M.ngoi[1], Y: M.thoc[4],
});

// ============================================================================
// 9. KHAY TRÀ — khay_tra.xong.png (16 × 24)
// Khay sơn mài đỏ viền vàng, ấm đất vòi cong + quai cầm, hai chén hạt mít
// đặt trên đôn gỗ thấp có xà giằng hở gầm.
// ============================================================================
out['khay_tra.xong'] = grid('khay_tra.xong', 16, 24, [
  '................', // y=0
  '................', // y=1
  '.....###........', // y=2  núm nắp ấm đất
  '....#AAA#.......', // y=3  nắp ấm
  '...#######......', // y=4
  '.###LAAaa###....', // y=5  vòi ấm + thân ấm + quai cầm
  '#LA#LAAaaa#a#...', // y=6
  '.##aLAAaaa#a#...', // y=7
  '..#aAAAaa###W##.', // y=8  hai chén hạt mít bên phải
  '..#aaaaaa##Ww#W#', // y=9
  '##R######R#bW#b#', // y=10 vành khay sơn mài đỏ son
  '#RYRRRRRRYRRRRR#', // y=11 khay sơn mài ánh vàng kim
  '.#rrrrrrrrrrrr#.', // y=12
  '.##############.', // y=13 mặt đôn gỗ thấp
  '.#GGGGggggdddd#.', // y=14
  '.#ggggdddddddd#.', // y=15 yếm đôn
  '..#gg##dd##dd#..', // y=16
  '..#gg#....#dd#..', // y=17 hai chân trước hở gầm
  '..#gg#....#dd#..', // y=18
  '..#gg######dd#..', // y=19 xà ngang giằng chân đôn
  '..#GGggggdddd#..', // y=20
  '..#gg######dd#..', // y=21
  '..#dd#....#ss#..', // y=22
  '..####....####..', // y=23
], {
  L: M.gach[4], A: M.gach[3], a: M.gach[1],
  W: M.vua[5], w: M.thoc[3], b: M.nuoc[2],
  R: EXTRA.aoDo, r: M.ngoi[1], Y: M.thoc[4],
  G: M.goToi[4], g: M.goToi[2], d: M.goToi[1], s: M.goToi[0],
});

// ============================================================================
// 10. CHIẾU HOA — chieu_hoa.xong.png (32 × 16)
// Chiếu cói in hoa đỏ Bắc Bộ (32 × 16): hai mép ngắn có tua sợi cói nhỏ,
// viền đỏ xung quanh, bông hoa đỏ lớn giữa chiếu kèm lá xanh, hai bông phụ
// đối xứng hai bên trên nền cói vàng sáng mịn.
// ============================================================================
const CHIEU_LEFT = [
  '................', // y=0
  '................', // y=1
  '..##############', // y=2
  '.#RRRRRRRRRRRRRR', // y=3
  '#TcRCTCCCCTCCCCT', // y=4
  '.#cRCCCCCCCCgRRR', // y=5
  '#TcRCgRRgCCRrHHH', // y=6
  '.#cRCRYYRCCgRHYY', // y=7
  '#TcRCRYYRCCgRHYY', // y=8
  '.#cRCgRRgCCRrHHH', // y=9
  '#TcRCCCCCCCCgRRR', // y=10
  '.#cRCTCCCCTCCCCT', // y=11
  '#TcRCCCCCCCCCCCC', // y=12
  '.#cRTCCCCTCCCCTC', // y=13
  '.#rrrrrrrrrrrrrr', // y=14
  '..##############', // y=15
];
out['chieu_hoa.xong'] = grid(
  'chieu_hoa.xong', 32, 16,
  CHIEU_LEFT.map(half => half + [...half].reverse().join('')),
  {
    T: M.treKho[5], C: M.treKho[4], c: M.treKho[3],
    R: EXTRA.aoDo, r: M.ngoi[1], H: M.ngoi[4],
    Y: M.thoc[4],
    g: M.la[3],
  }
);

// ============================================================================
// 11. TRỐNG CƠM — trong_com.xong.png (16 × 22)
// Trống cơm thon dài nằm ngang (mặt da sáng chấm cơm trái, thân đỏ dây căng
// chữ V sáng), đặt trên giá gỗ chéo chữ X hở tam giác phía dưới.
// ============================================================================
out['trong_com.xong'] = grid('trong_com.xong', 16, 22, [
  '................', // y=0
  '................', // y=1
  '................', // y=2
  '....########....', // y=3
  '.###HHYRRHYH###.', // y=4
  '#WW#HRRYRRYR#ww#', // y=5
  '#WWH#RYRRYRR#ww#', // y=6
  '#WkW#YRRYRRY#dw#', // y=7  chấm cơm trên mặt da trống
  '#WwW#rYrRrYr#dw#', // y=8
  '#ddW#rrYrrYr#dd#', // y=9
  '.####rrrrrrr###.', // y=10
  '...##G#####G##..', // y=11 ngàm giá chéo
  '...#GG#...#gg#..', // y=12
  '....#GG#.#gg#...', // y=13
  '.....#GG#gg#....', // y=14
  '......#Ggg#.....', // y=15 chốt chữ X
  '.....#GG#gg#....', // y=16
  '....#GG#.#gg#...', // y=17
  '...#GG#...#gg#..', // y=18
  '..#GG#.....#ff#.', // y=19
  '..#ff#.....#ss#.', // y=20
  '..####.....####.', // y=21
], {
  W: M.vua[5], w: M.vua[4], d: M.vua[2], k: M.dat[0],
  H: M.ngoi[4], R: EXTRA.aoDo, r: M.ngoi[1],
  Y: M.treKho[5],
  G: M.go[4], g: M.go[3], f: M.go[1], s: M.go[0],
});

// ============================================================================
// 12. TRÂU ĐẤT NUNG — trau_dat.xong.png (16 × 22)
// Tượng đất nung con trâu có trẻ mục đồng ngồi lưng thổi sáo: tông đất nung
// ấm, ống sáo chìa rõ ra trước mặt trẻ, sừng trâu cong, bốn chân tách rõ.
// ============================================================================
out['trau_dat.xong'] = grid('trau_dat.xong', 16, 22, [
  '................', // y=0
  '........##......', // y=1  chỏm tóc mục đồng
  '.......#43#.....', // y=2  đầu mục đồng đất nung
  '......#5432#....', // y=3
  '....###4132#....', // y=4  mặt quay trái ngậm sáo
  '...#544432#.....', // y=5  ống sáo chìa chéo rõ!
  '..#54###432#....', // y=6  tay cầm sáo
  '.##....#4321#...', // y=7  sừng trâu cong lên
  '#54#..##3321#...', // y=8  cặp sừng cong + lưng mục đồng
  '#43####43221#...', // y=9  trán trâu + chân trẻ ngồi lưng
  '.#4334443222##..', // y=10 sống lưng trâu tròn mập
  '#5413344332221#.', // y=11 mắt trâu + vai
  '#4333333322211##', // y=12 mõm trâu + hông + gốc đuôi
  '#3221#3322211#1#', // y=13 bụng + đuôi buông phải
  '.####33222111#1#', // y=14
  '....#32221111#0#', // y=15
  '....#22111110##.', // y=16
  '....#22#####10#.', // y=17 bốn chân tách rõ gầm bụng
  '....#21#...#10#.', // y=18
  '....#10#...#10#.', // y=19
  '....#10#...#00#.', // y=20
  '....####...####.', // y=21
], {
  '0': M.gach[0], '1': M.gach[1], '2': M.gach[2],
  '3': M.gach[3], '4': M.gach[4], '5': M.gach[5],
});

// ============================================================================
// 13. MẬT ONG — mon.mat_ong.png (16 × 16)
// Hũ sành nhỏ màu nâu bóng, nút lá chuối xanh xoắn buộc lạt vàng trên miệng,
// mật ong vàng óng tràn qua vành và nhỏ giọt dài xuống thân hũ.
// ============================================================================
out['mon.mat_ong'] = grid('mon.mat_ong', 16, 16, [
  '................', // y=0
  '......####......', // y=1  chóp nút lá chuối xoắn
  '.....#LLll#.....', // y=2
  '....#Llaala#....', // y=3
  '...##kkkkkk##...', // y=4  lạt tre vàng buộc nút lá
  '..#HYYYYYggdd#..', // y=5  vành miệng hũ sành + mật vàng tràn
  '..#HYYyYYyddd#..', // y=6
  '.#GGYYy#Yyddd#..', // y=7  hai giọt mật vàng chảy xuống thân hũ nâu
  '.#GGHYy#yGddd#..', // y=8
  '.#GgYYy#GGdds#..', // y=9
  '.#gg#Yy#ggdds#..', // y=10
  '.#gg#oo#ggdss#..', // y=11 đuôi giọt mật hổ phách
  '..#gg##ggdsss#..', // y=12
  '...#ddddssss#...', // y=13 đáy hũ sành
  '....########....', // y=14
  '................', // y=15
], {
  L: M.la[4], l: M.la[3], a: M.la[1],
  k: M.treKho[4],
  H: M.thoc[5], Y: M.thoc[4], y: M.thoc[3], o: EXTRA.denCam,
  G: M.goToi[4], g: M.goToi[2], d: M.goToi[1], s: M.goToi[0],
});

// ============================================================================
// 14. BÚN RIÊU — mon_an.bun_rieu.png (16 × 16)
// Bát bún riêu men trắng chỉ lam Bắc Bộ: hai làn hơi nóng, gạch cua vàng cam
// vun lên, bún trắng, cà chua đỏ và hành lá xanh tươi.
// ============================================================================
out['mon_an.bun_rieu'] = grid('mon_an.bun_rieu', 16, 16, [
  '................', // y=0
  '.....W....w.....', // y=1  hơi nóng bốc nhẹ
  '......w..W......', // y=2
  '....######......', // y=3  riêu gạch cua vun cao
  '..##CCGCgC###...', // y=4
  '.#WWcCGCgRRgc#..', // y=5  bún trắng + gạch cua + cà chua đỏ + hành lá xanh
  '#WWwwcGGcRRgGc#.', // y=6
  '#WwwgcRRcggGcc#.', // y=7
  '#WWWWwwwwwwwwv#.', // y=8  vành bát men trắng
  '.#WWWwwwwwwwvv#.', // y=9
  '.#WWbbBBBBbbvv#.', // y=10 chỉ lam quanh thân bát
  '..#WWwwwwwwvv#..', // y=11
  '..##wvvvvvuu##..', // y=12
  '....#vuuuuv#....', // y=13 chân đế bát
  '.....######.....', // y=14
  '................', // y=15
], {
  W: M.vua[5], w: M.vua[4], v: M.vua[3], u: M.vua[2],
  b: M.nuoc[3], B: M.nuoc[1],
  G: M.thoc[4], C: M.ngoi[4], c: M.ngoi[3],
  R: EXTRA.aoDo,
  g: M.tre[4],
});

// ============================================================================
// 15. DẤU SẠP VẮNG — dau.sap_vang.png (16 × 16)
// Hai vết chân ướt (không bọc viền đen như vet.tho_rung.png, sắc xanh nước
// lấp lánh ánh ướt) và một gói lá chuối buộc lạt vàng rơi góc dưới phải.
// ============================================================================
out['dau.sap_vang'] = grid('dau.sap_vang', 16, 16, [
  '................', // y=0
  '....b.b.n.......', // y=1  ngón chân ướt (vết trên)
  '...BWBb.........', // y=2  lòng bàn chân ướt ánh sáng W
  '...BBbn.........', // y=3
  '....Bbn.........', // y=4  eo bàn chân
  '....BBn.........', // y=5  gót chân
  '.....bn...###...', // y=6  góc gói lá chuối rơi
  '..b.b.n..#LLl##.', // y=7  ngón chân vết dưới + mép lá gói
  '.BWBb...#LlKYl#.', // y=8  gói lá buộc dây lạt vàng
  '.BBbn..#LlgKYg#.', // y=9
  '..Bbn..#lgKYgg#.', // y=10
  '..BBn..#gKYgga#.', // y=11
  '...bn..#KYggaa#.', // y=12
  '.......#lggaa#..', // y=13
  '........#####...', // y=14
  '................', // y=15
], {
  n: M.nuoc[0], B: M.nuoc[1], b: M.nuoc[2], W: M.nuoc[4],
  L: M.laHa[5], l: M.laHa[4], g: M.laHa[3], a: M.laHa[1],
  K: M.treKho[5], Y: M.treKho[3],
});

// ============================================================================
// GHI TOÀN BỘ 15 PNG VÀO game/art/
// ============================================================================
fs.mkdirSync(ART, { recursive: true });
for (const [name, pic] of Object.entries(out)) {
  pic.save(path.join(ART, name + '.png'));
}

// ============================================================================
// TẠO ẢNH SOÁT art_src/xem_thu/pho_cho_lo3.png (phóng 6× trên nền cỏ #9CBC50,
// kèm hình mẫu đối chiếu và hàng bóng đen tô kín để soát bóng dáng từng món)
// ============================================================================
const ref = n => P.load(path.join(ART, n + '.png'));
const silhouette = p => {
  const s = new P(p.w, p.h);
  for (let y = 0; y < p.h; y++) {
    for (let x = 0; x < p.w; x++) {
      if (p.get(x, y)) s.set(x, y, M.vien[0]);
    }
  }
  return s;
};

const standNames = [
  'roi_nuoc.xong', 'tranh_ga.xong', 'tranh_ca.xong', 'den_keo_quan.xong',
  'long_chim.xong', 'binh_men.xong', 'quat_giay.xong', 'chuong_gio.xong',
  'khay_tra.xong', 'trong_com.xong', 'trau_dat.xong', 'chieu_hoa.xong',
];
const smallNames = ['mon.mat_ong', 'mon_an.bun_rieu', 'dau.sap_vang'];
const refNames = [
  'den_dau.xong', 'chieu_coi.xong', 'chau_hoa', 'hoi.den_long',
  'mon_an.canh_cua', 'dau.ngon_den', 'vet.tho_rung',
  'ky_vat.ong_gom', 'ky_vat.ba_to', 'ky_vat.thay_khue', 'ky_vat.cu_ti',
];

const W_PRE = 286, H_PRE = 136;
const preview = new P(W_PRE, H_PRE).rect(0, 0, W_PRE, H_PRE, M.co[3]);

// Hàng 1 (y đáy = 38): 12 món bày trong nhà (màu đủ)
let x = 6;
for (const n of standNames) {
  const p = out[n];
  preview.put(p, x, 38 - p.h);
  x += p.w + 5;
}

// Hàng 2 (y đáy = 76): Bóng đen tô kín của 12 món bày trong nhà
x = 6;
for (const n of standNames) {
  const p = silhouette(out[n]);
  preview.put(p, x, 76 - p.h);
  x += p.w + 5;
}

// Hàng 3 (y đáy = 128): 3 món 16×16 (đủ màu + bóng đen) đặt cạnh các hình mẫu chuẩn
x = 6;
for (const n of smallNames) {
  const p = out[n];
  preview.put(p, x, 102 - p.h);
  preview.put(silhouette(p), x, 126 - p.h);
  x += p.w + 6;
}
x += 8;
for (const n of refNames) {
  const p = ref(n);
  preview.put(p, x, 126 - p.h);
  x += p.w + 5;
}

fs.mkdirSync(path.dirname(XEM), { recursive: true });
preview.scale(6).save(XEM);

// Xuất bản nháp 3×, 6× và nền gỗ trong nhà vào thư mục scratchpad
const nhapIdx = process.argv.indexOf('--nhap');
if (nhapIdx >= 0 && process.argv[nhapIdx + 1]) {
  const dir = process.argv[nhapIdx + 1];
  fs.mkdirSync(dir, { recursive: true });
  preview.scale(3).save(path.join(dir, 'soat_3x.png'));
  preview.scale(6).save(path.join(dir, 'soat_6x.png'));

  const indoor = new P(286, 46).rect(0, 0, 286, 46, M.vach[3]);
  let ix = 6;
  for (const n of standNames) {
    const p = out[n];
    indoor.put(p, ix, 40 - p.h);
    ix += p.w + 5;
  }
  indoor.scale(6).save(path.join(dir, 'trong_nha_6x.png'));
  indoor.scale(3).save(path.join(dir, 'trong_nha_3x.png'));
}

console.log(`Đã ghi ${Object.keys(out).length} tệp PNG vào game/art/ và art_src/xem_thu/pho_cho_lo3.png.`);
