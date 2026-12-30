// Sinh bộ 4 hình vật nuôi con: ga_con.png, vit_con.png, heo_con.png, trau_con.png
// Vòng 3:
// - ga_con: sửa hai bàn chân cùng hướng về bên phải đúng chiều đứng, gọn mỏ nhọn sắc nét, thêm nếp cánh bông mềm.
// - vit_con: xóa đốm nâu lạc dưới má, làm mượt ức vàng nối mỏ dẹt, nhấn sáng chỏm đuôi & chân màng cân trọng tâm.
// - heo_con: 4 chân lùn tách rõ ràng như heo.png, bụng lợn ỉ xệ tròn hồng ấm (không vệt nâu sẫm bẩn), mõm ngắn hếch.
// - trau_con: đủ 4 chân dài lóng ngóng tách nét rõ ràng (thân nâng cao 1px để chân dài mảnh đúng dáng nghé),
//   đầu to tròn 3/4 cân hai tai ngang mềm, hai u sừng nhỏ tinh tế.
const Pic = require('../../tools/hinh/png.js');
const M = require('../../tools/hinh/mau.js');
const { saveArt, fromGrid, makeCompareSheet } = require('./kinhte_soat.js');

const O = M.vien[0];   // #2A1A12
const TH = M.thoc;     // #8C5A20 #BC8428 #DDAA38 #F2CB58 #FBE48C #FFF6C8
const TR = M.tranh;    // #59381A #875B26 #B47F33 #D7A346 #EFC768 #FBE49C
const NG = M.ngoi;     // #54211A #813322 #A7472B #C55F37 #DC8050 #EFAA78
const DA = M.da;       // #8A4A30 #C67C52 #EBAC7C #FFD3A6
const ST = M.stone;    // #46424A #6A6670 #8D8990 #AFABAC #CDC9C4 #E9E5DC
const GT = M.goToi;    // #2E1A14 #47291B #673E26 #885733 #AB7746 #CC9C64
const NO = ['#865A2B', '#BD8A45', '#E2B765', '#F7DC97', '#FFF3CB'];

// 1. ga_con.png (16x16): Gà con lông tơ vàng, đầu to tròn tách cổ rõ, đuôi bông nhỏ, mỏ nhọn, chân ngắn quay phải.
function buildGaCon() {
  return fromGrid([
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '.......oooo.....',
    '......oWLLyo....',
    '......oLLyoyo...',
    '....oo.oLyyybo..',
    '...oLyooyyydo...',
    '...oLyyydyyyo...',
    '....oyyddyyo....',
    '.....oooooo.....',
    '......b..b......',
    '......bb.bb.....',
  ], {
    o: O,
    W: TH[5], // #FFF6C8 sáng đỉnh đầu
    L: TH[4], // #FBE48C vàng tơ sáng
    y: TH[3], // #F2CB58 vàng tơ chính
    d: TH[2], // #DDAA38 bóng cánh & bụng
    b: NG[4], // #DC8050 mỏ nhọn & chân ngắn cam
  });
}

// 2. vit_con.png (16x16): Vịt con lông tơ vàng nâu (vịt cỏ), thân thấp thuôn dài, mỏ dẹt cân đối, chân màng, quay phải.
function buildVitCon() {
  return fromGrid([
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '........oooo....',
    '.......oBBnBo...',
    '.......oLyoyoo..',
    '...oo..oLLyobbo.',
    '..oynoooLLyycoo.',
    '..oBnnNNLyyo....',
    '...oBnnLLyo.....',
    '....oooooo......',
    '.....bb.bb......',
  ], {
    o: O,
    L: TH[4], // #FBE48C má & ức vàng tơ sáng
    y: TR[4], // #EFC768 bụng & chỏm đuôi vàng ấm
    N: TR[3], // #D7A346 lưng vàng nâu sáng
    n: TR[2], // #B47F33 lưng vàng nâu chính
    B: TR[1], // #875B26 chỏm đầu & cánh nâu vàng đậm
    b: NG[4], // #DC8050 mặt trên mỏ dẹt & chân vịt
    c: NG[3], // #C55F37 bóng dưới mỏ dẹt
  });
}

// 3. heo_con.png (24x16): Lợn ỉ con — phần vẽ nhỏ hơn hẳn heo.png (~19x10, căn giữa khung 24px),
// đủ 4 chân lùn chạm đáy y=15, lưng võng nhẹ, bụng ỉ xệ hồng ấm trĩu thấp giữa hai cặp chân, mõm ngắn hếch.
function buildHeoCon() {
  return fromGrid([
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '.................ooo....',
    '.......ooooo....oLppo...',
    '......oLLPPpooooLPppo...',
    '....ooLPPPPPPPPPpopoo...',
    '...o..oLPPPPPPPPPPpppo..',
    '......oPPPPPPPPPpPPpdo..',
    '......oPPppppppppPpoo...',
    '.......opoppppddpopo....',
    '.......opoopoooopopo....',
    '.......ooo.oo..oo.oo....',
  ], {
    o: O,
    L: DA[3], // #FFD3A6 sáng lưng & trán
    P: DA[2], // #EBAC7C da heo chính giống heo.png
    p: DA[1], // #C67C52 bóng bụng xệ & mõm
    d: DA[0], // #8A4A30 chấm mũi & nếp bụng dưới
  });
}

// 4. trau_con.png (32x24): Con nghé — phần vẽ nhỏ hơn hẳn trau.png (~27x18, căn giữa khung 32px),
// đủ 4 chân dài lóng ngóng có viền 1px #2A1A12 kín cả hai mép mỗi chân, chạm đáy y=23, đầu to tai ngang mềm, hai u sừng nhỏ.
function buildTrauCon() {
  return fromGrid([
    '................................',
    '................................',
    '................................',
    '................................',
    '................................',
    '................................',
    '...................oo..oo.......',
    '..................oUooooUo......',
    '...............ooooGgggggoooo...',
    '..............oGGggggggggggGGo..',
    '......oooooooooogggggggggggooo..',
    '.....oGGGgggGGggogWggggWggo.....',
    '....oGGggggggggggogggggggo......',
    '...o.oggggggggggggggmmmmgo......',
    '...o.ogggggddggggggoommmo.......',
    '...o..ogdddddgggddo..ooo........',
    '......ogddooodggddo.............',
    '......ogdodo..odogdo............',
    '.....ogo.odo..odo.ogo...........',
    '.....ogo.odo..odo.ogo...........',
    '.....ogo.odo..odo.ogo...........',
    '.....ogo.odo..odo.ogo...........',
    '.....odo.odo..odo.odo...........',
    '.....ooo.ooo..ooo.ooo...........',
  ], {
    o: O,
    U: ST[3], // #AFABAC hai u nhỏ nơi sắp nhú sừng
    G: ST[1], // #6A6670 mảng sáng lưng & trán nghé
    g: ST[0], // #46424A da nghé đen xám chính
    d: GT[0], // #2E1A14 bóng bụng, chân trong & móng
    m: ST[2], // #8D8990 mõm xám nhạt
    W: NO[4], // #FFF3CB mắt sáng giống trau.png
  });
}

function run(roundTag = 'r3') {
  saveArt(buildGaCon(), 'ga_con.png', 16, 16);
  saveArt(buildVitCon(), 'vit_con.png', 16, 16);
  saveArt(buildHeoCon(), 'heo_con.png', 24, 16);
  saveArt(buildTrauCon(), 'trau_con.png', 32, 24);

  const out = makeCompareSheet([
    { ref: 'ga.png', target: 'ga_con.png' },
    { ref: 'vit.png', target: 'vit_con.png' },
    { ref: 'heo.png', target: 'heo_con.png' },
    { ref: 'trau.png', target: 'trau_con.png' },
  ], `kinhte_vat_nuoi_${roundTag}_x6.png`, 6);
  console.log('Done', roundTag, '->', out);
}

run(process.argv[2] || 'r3');
