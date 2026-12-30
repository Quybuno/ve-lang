// Vẽ trau_dat.xong.png (16x26): Con trâu đất nung có trẻ ngồi trên lưng thổi sáo, bệ gỗ thấp.
// Chỉ dùng màu trong docs/ART_UI_SPEC.md mục 4 & 6.3, viền ngoài 1px #2A1A12, alpha 0 hoặc 255.
const fs = require('fs');
const path = require('path');
const Pic = require('../../tools/hinh/png.js');
const M = require('../../tools/hinh/mau.js');
const { auditPic } = require('./soat.js');

const ROOT = path.resolve(__dirname, '../..');
const OUT = path.join(ROOT, 'game/art/trau_dat.xong.png');
const SOAT_DIR = path.join(ROOT, 'art_src/soat');

// Palette aliases (all verified in ART_UI_SPEC.md section 4 & 6.3)
const O = M.vien[0];       // #2A1A12 outline
const N0 = M.ngoi[0];      // #54211A deep terracotta shadow
const N1 = M.ngoi[1];      // #813322 dark terracotta
const N2 = M.ngoi[2];      // #A7472B mid-dark terracotta
const N3 = M.ngoi[3];      // #C55F37 main terracotta
const N4 = M.ngoi[4];      // #DC8050 lit terracotta
const N5 = M.ngoi[5];      // #EFAA78 bright highlight terracotta

const G0 = M.go[0];        // #3A2217 wood dark
const G1 = M.go[1];        // #5D3922 wood shadow
const G2 = M.go[2];        // #835330 wood mid
const G3 = M.go[3];        // #AB733F wood main
const G4 = M.go[4];        // #CF9756 wood lit

// Horn contrasting two-tone (ivory/cream from Vua/Da)
const H1 = M.vua[2];       // #B8AA8B horn shade
const H2 = M.vua[4];       // #F1E9CB horn bright
const H3 = M.vua[5];       // #FFFBEA horn specular

// Boy colors (distinct from terracotta!)
const SK1 = M.da[1];       // #C67C52 skin shade
const SK2 = M.da[2];       // #EBAC7C skin main
const SK3 = M.da[3];       // #FFD3A6 skin bright
const HAIR = M.toc[0];     // #2C222F black hair
const SH1 = M.nuoc[0];     // #234E70 indigo shirt shade
const SH2 = M.cham[0];     // #3F5A8C indigo shirt main
const SH3 = M.nuoc[2];     // #4C8BB0 indigo shirt lit
const PT1 = M.goToi[1];    // #47291B dark brown pants
const PT2 = M.goToi[2];    // #673E26 mid brown pants

// Bamboo flute (Tre tươi / Tre khô)
const FL1 = M.treKho[2];   // #A67B3C bamboo shade
const FL2 = M.treKho[4];   // #E9C87C bamboo lit
const FL3 = M.treKho[5];   // #FAE7B0 bamboo bright

function drawGrid(rows, map) {
  const h = rows.length;
  const w = rows[0].length;
  const p = new Pic(w, h);
  for (let y = 0; y < h; y++) {
    if (rows[y].length !== w) throw new Error(`Row ${y} length ${rows[y].length} != ${w}`);
    for (let x = 0; x < w; x++) {
      const ch = rows[y][x];
      if (ch !== '.' && ch !== ' ') {
        const col = map[ch];
        if (!col) throw new Error(`Unknown pixel char '${ch}' at (${x},${y})`);
        p.set(x, y, col);
      }
    }
  }
  return p;
}

const PAL = {
  'O': O,
  '0': N0, '1': N1, '2': N2, '3': N3, '4': N4, '5': N5,
  'a': G0, 'b': G1, 'c': G2, 'd': G3, 'e': G4,
  'h': H1, 'H': H2, 'I': H3,
  's': SK1, 'S': SK2, 'K': SK3,
  'T': HAIR,
  'u': SH1, 'U': SH2, 'V': SH3,
  'p': PT1, 'P': PT2,
  'f': FL1, 'F': FL2, 'L': FL3,
};

// 16 wide x 25 tall (y = 0..24), bottom edge y=24 is bottom of plinth
// Round 6: Flat-horizontal, plump terracotta buffalo back (no upward rump slope!),
// sleek low 3px wooden plinth, wide sweeping crescent horns with 2px open sky below flute,
// compact village boy with crisp chỏm tóc, round head, horizontal bamboo flute & indigo shirt.
const GRID = [
  '...........OO...', // 0  chỏm tóc nhỏ nhô giữa đỉnh đầu
  '..........OTTO..', // 1  tóc chỏm rõ nét
  '.........OOTTOO.', // 2  đỉnh đầu tròn
  '.........OKSTTO.', // 3  trán + mặt bé nhìn trái
  '.....OOOOOKsSO..', // 4  viền trên sáo + má/cằm tròn
  '....OFLFLFKVUO..', // 5  ống sáo tre ngang + tay cầm + cổ áo chàm
  '.....OOOOOVUuO..', // 6  viền dưới sáo + áo chàm hơi nghiêng
  '..........OVUuO.', // 7  khoảng trời thoáng 2px dưới sáo + thân áo chàm
  '..........OVuuO.', // 8  hông áo chàm tách rõ khỏi lưng trâu
  '..OO.OO...OpPO..', // 9  đỉnh sừng lưỡi liềm cong vào + đùi bé
  '.OHO.OHO.OO44OO.', // 10 nhánh trên sừng cong chữ C + lưng trâu nằm ngang đều
  'OIHO.OHhO544pP2O', // 11 sừng phình rộng nhất (9px) + cẳng chân vắt + lưng ngang
  'OHHhOOhHO544OO2O', // 12 cung dưới sừng lưỡi liềm + lưng trâu dài mập ngang
  '.OOhHHhO4443321O', // 13 gốc sừng nối trán cúi + thân trâu ngang 16px
  '..OO44O44433321O', // 14 trán trâu cúi thấp + sườn trâu đất nung
  '.O443O444333221O', // 15 mắt trâu + đầu cúi thấp + bụng mập + gốc đuôi
  'O44333443332211O', // 16 mõm trâu cúi sát trái + bụng tròn + đuôi
  'O32O2233332211OO', // 17 lỗ mũi + bóng bụng + đuôi rủ
  'O211222222211O1O', // 18 cằm trâu cúi thấp + bụng dưới + đuôi
  '.OOO1122OO111O1O', // 19 dưới mõm + viền gầm bụng ngang + chỏm đuôi
  '...O3O2O..O3O2OO', // 20 bốn chân ngắn mập, khe bụng rộng
  '...O2O1O..O2O1O.', // 21 bốn chân ngắn
  '.OO1OO1OOOO1OO1O', // 22 móng chân đặt chắc trên mặt bệ gỗ
  'OeedddddddcccccO', // 23 mặt trên bệ gỗ thấp (sáng từ trên trái)
  'ObbbaaaaaaaaaaaO', // 24 cạnh trước bệ gỗ thấp -> viền đáy ở hàng 25
  '.OOOOOOOOOOOOOO.', // 25 viền đáy bệ
];

function makeReview(sprite, roundTag) {
  const grass = M.co[3]; // #9CBC50
  const ref1 = Pic.load(path.join(ROOT, 'game/art/trong_com.xong.png'));
  const ref2 = Pic.load(path.join(ROOT, 'game/art/khay_tra.xong.png'));

  const sil = new Pic(sprite.w, sprite.h);
  for (let y = 0; y < sprite.h; y++)
    for (let x = 0; x < sprite.w; x++)
      if (sprite.get(x, y)) sil.set(x, y, O);

  const pad = 8;
  const maxH = Math.max(sprite.h, ref1.h, ref2.h) + 12;
  const W = pad + sprite.w + pad + sil.w + pad + ref1.w + pad + ref2.w + pad;
  const c = new Pic(W, maxH).rect(0, 0, W, maxH, grass);
  const gy = maxH - 6;
  let x = pad;
  for (const im of [sprite, sil, ref1, ref2]) {
    c.put(im, x, gy - im.h);
    x += im.w + pad;
  }
  fs.mkdirSync(SOAT_DIR, { recursive: true });
  const outReview = path.join(SOAT_DIR, `trau_dat_${roundTag}_x6.png`);
  c.scale(6).save(outReview);
  return outReview;
}

const pic = drawGrid(GRID, PAL);
pic.save(OUT);
const report = auditPic(OUT, { allowEdges: true });
const round = process.argv[2] || 'r1';
const reviewPath = makeReview(pic, round);
console.log(JSON.stringify({ report, reviewPath }, null, 2));
