// Vẽ quat_giay.xong.png (16x22): Quạt giấy lớn xòe nửa vòng trên giá hai chạc gỗ mảnh.
// Chỉ dùng màu trong docs/ART_UI_SPEC.md mục 4 & 6.3, viền ngoài 1px #2A1A12, alpha 0 hoặc 255.
const fs = require('fs');
const path = require('path');
const Pic = require('../../tools/hinh/png.js');
const M = require('../../tools/hinh/mau.js');
const { auditPic } = require('./soat.js');

const ROOT = path.resolve(__dirname, '../..');
const OUT = path.join(ROOT, 'game/art/quat_giay.xong.png');
const SOAT_DIR = path.join(ROOT, 'art_src/soat');

// Palette (strictly from ART_UI_SPEC.md section 4 & 6.3)
const O = M.vien[0];       // #2A1A12 outline

// Paper pleats (Vôi vàng - alternating lit/shaded folds)
const P5 = M.voi[5];       // #FFFAE6 brightest paper pleat (lit top-left)
const P4 = M.voi[4];       // #F9ECC4 bright paper pleat
const P3 = M.voi[3];       // #EED79F mid paper pleat
const P2 = M.voi[2];       // #DAB97C shaded paper pleat
const P1 = M.voi[1];       // #BC955E deep fold crease on paper

// Floral branch motif on paper (simple plum/peach branch)
const B0 = M.goToi[1];     // #47291B dark twig
const FL = '#B9373A';      // Đỏ (mục 6.3) blossom
const F2 = M.ngoi[4];      // #DC8050 soft blossom highlight
const LF = M.la[3];        // #5C8D2F tiny green leaf

// Exposed bamboo/wood fan ribs (Tre khô / Gỗ)
const R4 = M.treKho[4];    // #E9C87C lit exposed rib
const R3 = M.treKho[3];    // #CDA254 mid exposed rib
const R2 = M.treKho[2];    // #A67B3C shaded exposed rib
const R1 = M.treKho[1];    // #77542A dark exposed rib

// Wooden forked stand & pivot (Gỗ / Gỗ tối)
const W4 = M.go[4];        // #CF9756 wood lit
const W3 = M.go[3];        // #AB733F wood main
const W2 = M.go[2];        // #835330 wood mid
const W1 = M.go[1];        // #5D3922 wood dark
const W0 = M.go[0];        // #3A2217 wood deepest
const PIN = M.thoc[4];     // #FBE48C brass/gold pivot pin highlight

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
  '5': P5, '4': P4, '3': P3, '2': P2, '1': P1,
  't': B0, 'f': FL, 'F': F2, 'g': LF,
  'r': R1, 'R': R2, 'k': R3, 'K': R4,
  '0': W0, 'w': W1, 'W': W2, 'd': W3, 'D': W4,
  'p': PIN,
};

// 16 wide x 22 tall (y = 0..21), bottom edge y=21 is bottom of stand feet
// Round 5: Ultra-slender 1px wooden X-fork stand (no chunky bell-bottom legs!),
// stronger color contrast between pale pleated paper & rich warm wooden exposed ribs,
// true angled radiating ribs converging on a crisp ringed brass pivot pin, sharp serrated
// zig-zag fan rim, clean peach-blossom twig on bright upper-right pleats.
const GRID = [
  '.......OO.......', // 0  đỉnh răng cưa giữa nhọn sắc
  '....OO.O5O.OO...', // 1  ba đỉnh răng cưa xếp nếp rõ
  '..OO54O534O42OO.', // 2  mép răng cưa uốn theo cung bán nguyệt
  '.O543543534f322O', // 3  nếp giấy sáng tối xen kẽ tỏa chéo + hoa đỏ
  'O542543532tF312O', // 4  cành hoa mảnh đơn giản trên nền giấy sáng
  'O43243242t4g211O', // 5  nếp gấp sáng tối rõ từng múi + lá xanh
  'O321321K0D02121O', // 6  vòm cung trong của giấy lộ rõ cụm NAN GỖ TRẦN!
  'O210K0D0d0W0d11O', // 7  nan gỗ màu gỗ ấm sáng rõ cả hai bên, tương phản với giấy!
  'OKD0D0d0W0d0WWWO', // 8  các nan gỗ tỏa rõ từ đinh chốt, sáng trên trái
  '.OOOKD0d0W0dWOO.', // 9  hai thanh nan cái ngoài xiên thoải về chốt
  '...OOdDKpWdWOO..', // 10 nan gỗ chụm thẳng vào ĐINH CHỐT sáng
  '....ODWOpOWwO...', // 11 hai chạc gỗ mảnh đỡ hai bên chốt quạt!
  '.....ODwOwWO....', // 12 eo ngàm chữ X mảnh (không cột to!)
  '......ODOWO.....', // 13 khớp chéo mảnh đối xứng có viền dưới rõ
  '.....ODO.OwO....', // 14 khe trống sáng mở rộng ngay dưới chốt
  '....ODO...OwO...', // 15 hai chân giá gỗ mảnh 1px gỗ đều đặn
  '....OdO...OwO...', // 16 khe tam giác rộng thoáng
  '...ODO.....OwO..', // 17 chân giá mảnh nhẹ nhàng như trong_com
  '...OdO.....O0O..', // 18 chân giá mảnh
  '..ODdO.....Ow0O.', // 19 bàn chân gọn chắc
  '..OwwO.....O00O.', // 20 đế chân
  '...OO.......OO..', // 21 viền đáy chạm mép dưới nền
];

function makeReview(sprite, roundTag) {
  const grass = M.co[3]; // #9CBC50
  const ref1 = Pic.load(path.join(ROOT, 'game/art/trong_com.xong.png'));
  const ref2 = Pic.load(path.join(ROOT, 'game/art/trau_dat.xong.png'));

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
  const outReview = path.join(SOAT_DIR, `quat_giay_${roundTag}_x6.png`);
  c.scale(6).save(outReview);
  return outReview;
}

const pic = drawGrid(GRID, PAL);
pic.save(OUT);
const report = auditPic(OUT, { allowEdges: true });
const round = process.argv[2] || 'r1';
const reviewPath = makeReview(pic, round);
console.log(JSON.stringify({ report, reviewPath }, null, 2));
