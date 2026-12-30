// Lô 1 nửa đầu phố chợ (art_src/de_bai/pho_cho.md):
// Sáu ngôi nhà 80x64: nha_pho_xen.xong, lo_ren.xong, nha_may_ao.xong, quan_rieu.xong, nha_pho.xong, nha_pho_2.xong.
// Vẽ hoàn toàn bằng mã, dùng lại tools/hinh/{png,mau,khung}.js.
// Chạy: node art_src/nguon/pho_cho_lo1.js

const P = require('../../tools/hinh/png.js');
const M = require('../../tools/hinh/mau.js');
const { from } = require('../../tools/hinh/khung.js');
const path = require('path');
const fs = require('fs');

const ROOT = path.join(__dirname, '../..');
const ART = path.join(ROOT, 'game/art');
const XEM = path.join(ROOT, 'art_src/xem_thu/pho_cho_lo1.png');
const SCRATCH = require('path').join(require('os').tmpdir(), 'pho_cho_lo1');

const O = M.vien[0]; // #2A1A12

// Màu mục 4.1 (bổ sung đầy đủ) + mục 6.3 (màu tóc, màu áo)
const EXTRA = {
  tocDen: '#2C222F', tocNau: '#6F463C', tocHung: '#A35A36',
  aoCham: '#3F5A8C', aoXanh: '#4A8A58', aoDo: '#B9373A', aoNghe: '#CC8D38', aoNau: '#6B4336',
  laThu: ['#2A3A20', '#46552A', '#6B7434', '#97943F', '#C2B553', '#E6DA84'],
  suHao: ['#24503F', '#3D7050', '#639A64', '#96C480', '#CBE8AE'],
  nonLa: ['#865A2B', '#BD8A45', '#E2B765', '#F7DC97', '#FFF3CB'],
};

const VALID_COLORS = new Set([
  O,
  ...M.co, ...M.la, ...M.laHa, ...EXTRA.laThu, ...EXTRA.suHao, ...EXTRA.nonLa,
  ...M.dat, ...M.gach, ...M.nuoc, ...M.ngoi, ...M.tranh,
  ...M.voi, ...M.vach, ...M.go, ...M.goToi, ...M.tre,
  ...M.treKho, ...M.stone, ...M.vua, ...M.thoc, ...M.da,
  ...M.cham, ...M.toc,
  EXTRA.tocDen, EXTRA.tocNau, EXTRA.tocHung,
  EXTRA.aoCham, EXTRA.aoXanh, EXTRA.aoDo, EXTRA.aoNghe, EXTRA.aoNau,
]);

// Phóng nguyên nhanh trực tiếp trên buffer RGBA
function fastScale(pic, k) {
  const o = new P(pic.w * k, pic.h * k);
  const src = pic.d, dst = o.d, sw = pic.w, dw = o.w;
  for (let y = 0; y < pic.h; y++) {
    const rowStart = y * k * dw * 4;
    for (let x = 0; x < sw; x++) {
      const si = (y * sw + x) * 4;
      const r = src[si], g = src[si + 1], b = src[si + 2], a = src[si + 3];
      for (let kx = 0; kx < k; kx++) {
        const di = rowStart + (x * k + kx) * 4;
        dst[di] = r; dst[di + 1] = g; dst[di + 2] = b; dst[di + 3] = a;
      }
    }
    const rowBytes = dw * 4;
    for (let ky = 1; ky < k; ky++) {
      dst.copy(dst, rowStart + ky * rowBytes, rowStart, rowStart + rowBytes);
    }
  }
  return o;
}

function verify(name, pic) {
  if (pic.w !== 80 || pic.h !== 64) throw new Error(`${name}: sai cỡ ${pic.w}x${pic.h}`);
  let bottomPx = 0;
  for (let y = 0; y < pic.h; y++) {
    for (let x = 0; x < pic.w; x++) {
      const i = (y * pic.w + x) * 4;
      const a = pic.d[i + 3];
      if (a !== 0 && a !== 255) throw new Error(`${name} (${x},${y}): alpha=${a}`);
      if (a === 255) {
        const hex = pic.get(x, y);
        if (!VALID_COLORS.has(hex)) throw new Error(`${name} (${x},${y}): màu ngoài bảng ${hex}`);
        if (y === 63) bottomPx++;
      }
    }
  }
  if (bottomPx === 0) throw new Error(`${name}: không chạm đáy y=63`);
  return pic;
}

// Vẽ bờ nóc vữa (bờ nóc truyền thống có đầu hồi nhô nhẹ hai đầu)
function drawRidge(p, x0, x1, y, endCap = true) {
  p.rect(x0, y, x1 - x0 + 1, 1, O);
  p.rect(x0, y + 4, x1 - x0 + 1, 1, O);
  for (let x = x0; x <= x1; x++) {
    const shaded = x >= x1 - 8;
    p.set(x, y + 1, shaded ? M.vua[3] : M.vua[4]);
    p.set(x, y + 2, shaded ? M.vua[2] : M.vua[3]);
    p.set(x, y + 3, shaded ? M.vua[0] : M.vua[1]);
  }
  if (endCap) {
    for (const ex of [x0 - 1, x1 - 2]) {
      p.rect(ex, y + 1, 4, 3, O);
      const hi = ex === x0 - 1;
      p.set(ex + 1, y + 1, hi ? M.vua[5] : M.vua[4]);
      p.set(ex + 2, y + 1, M.vua[4]);
      p.set(ex + 1, y + 2, hi ? M.vua[4] : M.vua[3]);
      p.set(ex + 2, y + 2, M.vua[3]);
      p.set(ex + 1, y + 3, hi ? M.vua[3] : M.vua[2]);
      p.set(ex + 2, y + 3, M.vua[2]);
      p.set(ex + 1, y, O);
      p.set(ex + 2, y, O);
      p.set(ex, y + 4, O);
      p.set(ex + 3, y + 4, O);
    }
  } else {
    p.rect(x0, y, 1, 5, O);
    p.rect(x1, y, 1, 5, O);
  }
}

// Vẽ mặt mái ngói mũi hài / ngói vẩy xếp hàng so le (cỡ viên 5x4 px giống nha_ngoi_ba_gian.xong.png).
function drawTileRoof(p, yTop, yBot, leftFn, rightFn, opts = {}) {
  const { sootFn = null, shadeWidth = 11, borderLeft = true, borderRight = true, borderBottom = true, pitch = 5, rowH = 4 } = opts;
  for (let y = yTop; y <= yBot; y++) {
    const l = Math.round(leftFn(y));
    const r = Math.round(rightFn(y));
    const dy = y - yTop;
    const course = Math.floor(dy / rowH);
    const ly = dy % rowH;
    const stagger = (course % 2) * 2;

    for (let x = l; x <= r; x++) {
      const lx = ((x + stagger) % pitch + pitch) % pitch;
      const shaded = x > r - shadeWidth;
      const soot = sootFn ? sootFn(x, y, course) : 0;

      let tier;
      if (ly === 0) {
        tier = lx === pitch - 1 ? 1 : (shaded ? 3 : 4);
      } else if (ly === 1) {
        tier = lx === pitch - 1 ? 1 : (shaded ? 2 : 3);
      } else if (ly === 2) {
        if (lx === 1 || lx === 2) tier = shaded ? 2 : 3;
        else if (lx === 0 || lx === 3) tier = shaded ? 1 : 2;
        else tier = 1;
      } else {
        tier = (lx === 1 || lx === 2) ? 1 : 0;
        if (tier === 0 && !shaded) tier = 1;
      }

      let col;
      if (soot >= 2) {
        col = tier >= 3 ? M.goToi[2] : tier === 2 ? M.goToi[1] : M.goToi[0];
      } else if (soot === 1) {
        col = tier >= 4 ? M.ngoi[2] : tier === 3 ? M.ngoi[1] : tier === 2 ? M.ngoi[0] : M.goToi[0];
      } else {
        col = M.ngoi[Math.max(0, Math.min(5, tier))];
      }
      p.set(x, y, col);
    }

    if (borderLeft) p.set(l - 1, y, O);
    if (borderRight) p.set(r + 1, y, O);
  }
  if (borderBottom) {
    const l = Math.round(leftFn(yBot));
    const r = Math.round(rightFn(yBot));
    p.rect(l - (borderLeft ? 1 : 0), yBot + 1, r - l + 1 + (borderLeft ? 1 : 0) + (borderRight ? 1 : 0), 1, O);
  }
}

// Vẽ tường vôi vàng có loang ẩm tự nhiên (mảng rõ, không chấm nhiễu)
function drawLimeWall(p, x0, y0, x1, y1, opts = {}) {
  const { eaveShadow = true, patches = [] } = opts;
  for (let y = y0; y <= y1; y++) {
    for (let x = x0; x <= x1; x++) {
      let col = M.voi[3];
      if (eaveShadow && y === y0) col = M.goToi[0];
      else if (eaveShadow && y <= y0 + 2) col = M.voi[1];
      else if (eaveShadow && y === y0 + 3) col = M.voi[2];
      else if (y >= y1 - 2) col = M.voi[2];
      else if (x >= x1 - 1) col = M.voi[2];
      p.set(x, y, col);
    }
  }
  for (const [px, py, pw, ph, lvl] of patches) {
    for (let j = py; j < py + ph; j++) {
      for (let i = px; i < px + pw; i++) {
        if (i >= x0 && i <= x1 && j > y0 + 1 && j <= y1) {
          p.set(i, j, M.voi[lvl]);
        }
      }
    }
  }
}

// Vẽ cột gỗ tròn 4 px (#Hg#)
function drawWoodCol(p, x, y0, y1, dark = false) {
  for (let y = y0; y <= y1; y++) {
    p.set(x, y, O);
    p.set(x + 1, y, dark ? M.go[3] : M.go[4]);
    p.set(x + 2, y, dark ? M.go[1] : M.go[2]);
    p.set(x + 3, y, O);
  }
}

// Vẽ bậc gạch nền ở đáy (y=60..63), chừa khoảng cửa mở (doorX0..doorX1) thông tới đáy
function drawBrickBase(p, x0, x1, doorX0 = -1, doorX1 = -1) {
  for (let x = x0; x <= x1; x++) {
    if (x >= doorX0 && x <= doorX1) continue;
    p.set(x, 60, O);
    p.set(x, 63, O);
    if (x === x0 || x === x1 || x === doorX0 - 1 || x === doorX1 + 1) {
      p.set(x, 61, O);
      p.set(x, 62, O);
    } else {
      const joint = (x - x0) % 7 === 0;
      p.set(x, 61, joint ? M.gach[1] : M.gach[4]);
      p.set(x, 62, joint ? M.gach[1] : M.gach[3]);
    }
  }
}

// Vẽ cửa sổ chấn song gỗ kiểu Bắc Bộ
function drawWoodWindow(p, x, y, w, h, bars = 3) {
  p.rect(x, y, w, h, O);
  p.rect(x + 1, y + 1, w - 2, h - 2, M.goToi[0]);
  const inner = w - 2;
  for (let i = 1; i <= bars; i++) {
    const bx = x + 1 + Math.round((inner * i) / (bars + 1)) - 1;
    p.rect(bx, y + 1, 1, h - 2, M.go[3]);
  }
  p.rect(x + 1, y + Math.floor(h / 2), w - 2, 1, M.go[2]);
  p.rect(x - 1, y + h, w + 2, 1, O);
}

// ============================================================================
// 1. NHA_PHO_XEN (80x64) — Nhà bà Xuyến, hàng xén
// Bóng dáng: mái ngói thấp đua rộng loe mái hiên sát hai mép (nóc thấp y=12..16,
// mái vẩy đua hết 0..79 ở y=34), chõng hàng nhỏ nhô nhẹ ra trước hiên phải,
// lòng quán tối treo dãy cuộn chỉ màu, quạt nan, gương tròn, túi hạt sáng bật lên.
// ============================================================================
function drawNhaPhoXen() {
  const p = new P(80, 64);

  // Tường trái vôi vàng loang ẩm (x=8..19)
  drawLimeWall(p, 9, 35, 19, 60, {
    patches: [[10, 42, 5, 5, 2], [13, 52, 5, 6, 2], [10, 56, 3, 4, 1]],
  });
  drawWoodCol(p, 8, 35, 60);
  drawLimeWall(p, 67, 35, 70, 60, { patches: [[67, 50, 3, 8, 1]] });
  drawWoodCol(p, 68, 35, 60, true);

  // Khung cửa ván lùa mở rộng (x=19..67), cánh ván lùa xếp gọn sang hai bên
  p.rect(19, 35, 49, 2, O);
  p.rect(20, 36, 47, 1, M.go[3]);
  // Ván cửa lùa trái (x=19..23)
  p.rect(19, 37, 5, 25, O);
  p.rect(20, 38, 1, 23, M.go[4]);
  p.rect(21, 38, 1, 23, M.go[2]);
  p.rect(22, 38, 1, 23, M.go[3]);
  p.rect(20, 46, 3, 1, M.go[1]);
  p.rect(20, 54, 3, 1, M.go[1]);
  // Ván cửa lùa phải (x=64..67)
  p.rect(64, 37, 4, 23, O);
  p.rect(65, 38, 1, 21, M.go[3]);
  p.rect(66, 38, 1, 21, M.go[1]);

  // Lòng quán tối sâu (x=24..63, y=37..62) làm nền nổi cho đồ treo sáng
  p.rect(24, 37, 40, 26, M.goToi[0]);
  for (let x = 27; x < 63; x += 6) p.rect(x, 39, 1, 22, M.goToi[1]);
  p.rect(24, 37, 40, 2, O);

  // Lối vào x=24..39 thông tới đáy
  p.rect(24, 60, 16, 3, M.dat[1]);
  p.rect(25, 60, 14, 1, M.dat[2]);
  p.rect(24, 63, 16, 1, O);
  drawBrickBase(p, 8, 71, 24, 39);

  // Kệ hậu mờ trong quán (tông trầm để không tranh với hàng treo phía trước)
  p.rect(25, 54, 14, 1, M.go[1]);
  p.rect(26, 51, 3, 3, M.voi[2]).set(26, 51, M.voi[3]);
  p.rect(31, 52, 3, 2, M.gach[2]).set(31, 52, M.gach[3]);
  p.rect(35, 51, 3, 3, M.treKho[2]).set(35, 51, M.treKho[3]);

  // Dây treo 1 px không bọc viền
  p.rect(25, 39, 38, 1, M.treKho[4]);

  // 1) Cuộn chỉ màu (4 màu rực rỡ: đỏ, vàng, chàm, xanh lá — có sợi dây buộc mảnh)
  const spools = [
    [25, EXTRA.aoDo, M.ngoi[4]],
    [28, M.thoc[3], M.thoc[5]],
    [31, EXTRA.aoCham, M.nuoc[4]],
    [34, EXTRA.aoXanh, M.laHa[4]],
  ];
  for (const [sx, cMid, cHi] of spools) {
    p.set(sx + 1, 40, M.treKho[3]);
    p.rect(sx, 41, 2, 5, cMid);
    p.rect(sx, 41, 1, 4, cHi);
    p.rect(sx, 41, 2, 1, M.vua[4]);
    p.rect(sx, 45, 2, 1, M.vua[3]);
  }

  // 2) Quạt nan (lá bầu nan tre sáng, cán tre dọc rõ)
  p.put(from([
    '..###..',
    '.#545#.',
    '#54345#',
    '#43234#',
    '#43234#',
    '.#323#.',
    '..#2#..',
    '...2...',
    '...1...',
  ], { '5': M.treKho[5], '4': M.treKho[4], '3': M.treKho[3], '2': M.treKho[2], '1': M.treKho[1] }), 38, 40);

  // 3) Gương tròn khung gỗ sẫm, mặt kính xanh bạc sáng chéo cực rõ
  p.put(from([
    '..###..',
    '.#g54g#',
    '#g5543g',
    '#g5433g',
    '#g433cg',
    '.#g3gg#',
    '..###..',
  ], { g: M.go[3], '5': M.nuoc[5], '4': M.nuoc[4], '3': M.nuoc[3], c: M.nuoc[2] }), 46, 40);

  // 4) Hai túi hạt giống treo tách rời hẳn nhau 1 px (túm cổ buộc dây, nhãn màu)
  p.put(from([
    '..k..',
    '.#4#.',
    '#5g4#',
    '#4g3#',
    '.###.',
  ], { k: M.treKho[4], '5': M.vua[5], '4': M.vua[4], '3': M.vua[3], g: M.laHa[4] }), 53, 40);
  p.put(from([
    '..k..',
    '.#4#.',
    '#5r4#',
    '#4r3#',
    '.###.',
  ], { k: M.treKho[4], '5': M.vua[5], '4': M.vua[4], '3': M.vua[3], r: EXTRA.aoDo }), 58, 41);

  // Cửa sổ nhỏ bên tường trái
  drawWoodWindow(p, 12, 42, 6, 9, 2);

  // Chõng hàng nhỏ trước hiên bên phải (x=42..72, nhô ra 1 px mép phải tạo dáng quán phố!)
  p.rect(42, 52, 31, 1, O);
  p.rect(42, 53, 1, 10, O);
  p.rect(72, 53, 1, 10, O);
  p.rect(43, 53, 29, 2, M.treKho[4]);
  p.rect(43, 53, 29, 1, M.treKho[5]);
  p.rect(43, 55, 29, 1, O);
  p.rect(43, 56, 29, 3, M.treKho[2]);
  for (let x = 44; x < 72; x += 3) {
    p.rect(x, 56, 2, 3, M.treKho[3]);
    p.set(x, 56, M.treKho[4]);
  }
  p.rect(43, 59, 29, 1, O);
  p.rect(43, 60, 3, 3, M.treKho[3]).rect(45, 60, 1, 3, M.treKho[1]).rect(46, 60, 1, 3, O);
  p.rect(69, 60, 3, 3, M.treKho[2]).rect(71, 60, 1, 3, M.treKho[1]).rect(68, 60, 1, 3, O);
  p.rect(47, 60, 21, 2, M.goToi[0]);
  p.rect(42, 63, 31, 1, O);

  // Hàng sáng bày trên chõng (2 mẹt hàng màu + hũ nắp đỏ)
  p.put(from([
    '.#####.',
    '#r5y4b#',
    '#44332#',
    '.#####.',
  ], { r: EXTRA.aoDo, y: M.thoc[4], b: EXTRA.aoCham, '5': M.vua[5], '4': M.treKho[4], '3': M.treKho[3], '2': M.treKho[2] }), 44, 49);
  p.put(from([
    '.###.',
    '#rrr#',
    '#543#',
    '.###.',
  ], { r: EXTRA.aoDo, '5': M.vua[5], '4': M.vua[4], '3': M.vua[3] }), 54, 49);
  p.put(from([
    '.######.',
    '#5g5y4r#',
    '#443322#',
    '.######.',
  ], { g: M.laHa[4], y: M.thoc[4], r: EXTRA.aoDo, '5': M.vua[5], '4': M.treKho[4], '3': M.treKho[3], '2': M.treKho[2] }), 61, 49);

  // Mái ngói THẤP ĐUA RỘNG có độ loe mái hiên rõ rệt (nóc y=12..16 -> thấp hẳn so với các nhà khác!)
  drawTileRoof(p, 17, 34,
    y => y < 27 ? 15 - (y - 17) * 0.85 : 6 - (y - 27) * 0.78,
    y => y < 27 ? 64 + (y - 17) * 0.85 : 73 + (y - 27) * 0.78,
    { shadeWidth: 12 }
  );
  // Nếp gãy mái hiên đua ra ở y=27
  for (let x = 7; x <= 72; x++) if (p.get(x, 27) === M.ngoi[1]) p.set(x, 27, M.ngoi[0]);
  drawRidge(p, 15, 64, 12, true);

  return verify('nha_pho_xen', p);
}

// ============================================================================
// 2. LO_REN (80x64) — Lò rèn ông Bễ
// Bóng dáng: mái ngói cao dốc gọn hơn (nóc y=8..12) + ỐNG KHÓI GẠCH trồi cao bên phải-giữa
// + vệt khói ám sẫm loang tự nhiên trên ngói, lòng lò rất tối, than đỏ sáng nhất,
// đe trên khúc gỗ, hai ống bễ gỗ đứng, hàng dao cuốc treo dưới hiên.
// ============================================================================
function drawLoRen() {
  const p = new P(80, 64);

  // Trụ gạch ám khói bên trái & cột gỗ bên phải
  p.rect(8, 34, 4, 29, O);
  for (let y = 35; y < 63; y++) {
    const seam = y % 4 === 0;
    p.set(9, y, seam ? M.gach[0] : M.gach[2]);
    p.set(10, y, seam ? M.gach[0] : M.gach[1]);
  }
  drawWoodCol(p, 68, 34, 62, true);

  // Lòng lò RẤT TỐI (nền sâu nhất để than đỏ & thép rèn bật lên!)
  p.rect(12, 34, 56, 29, M.goToi[0]);
  p.rect(12, 34, 56, 3, O);
  for (let y = 39; y < 55; y += 5) {
    for (let x = 14; x < 66; x += 9) p.rect(x, y, 5, 1, M.goToi[1]);
  }
  p.rect(12, 59, 56, 4, M.goToi[1]);
  // Lối đi đất nện rõ ở cột cửa x=24..39 thông tới đáy
  p.rect(24, 59, 16, 4, M.dat[0]);
  p.rect(26, 60, 12, 2, M.dat[1]);
  p.rect(8, 63, 64, 1, O);

  // Hắt sáng đỏ ấm quanh đống than lên vách hậu tối
  for (let y = 39; y <= 50; y++) {
    for (let x = 40; x <= 56; x++) {
      const d = Math.hypot(x - 48, (y - 48) * 1.1);
      if (d < 8.5) p.set(x, y, d < 5.5 ? M.ngoi[1] : M.ngoi[0]);
    }
  }

  // Đe sắt trên khúc gỗ bên trái (x=12..23)
  p.put(from([
    '.######.',
    '#544432#',
    '#343221#',
    '#323121#',
    '#323211#',
    '#322121#',
    '#323121#',
    '#222110#',
    '#212110#',
    '#211100#',
    '.######.',
  ], { '5': M.go[5], '4': M.go[4], '3': M.go[3], '2': M.go[2], '1': M.go[1], '0': M.go[0] }), 14, 52);
  p.put(from([
    '..#########',
    '##55555444#',
    '#332222211#',
    '...##111##.',
    '....#211#..',
    '...#22110#.',
    '..########.',
  ], { '5': M.stone[5], '4': M.stone[4], '3': M.stone[3], '2': M.stone[2], '1': M.stone[1], '0': M.stone[0] }), 12, 46);
  // Búa rèn tựa cạnh khúc gỗ
  p.rect(22, 56, 1, 5, M.go[3]);
  p.rect(21, 55, 3, 2, M.stone[3]).set(21, 55, M.stone[5]);

  // Hàng dao cuốc treo dưới hiên (thép sáng nổi bật trên lòng lò tối!)
  p.rect(13, 36, 54, 1, M.go[2]);
  // Kìm rèn (x=15..19)
  p.put(from(['.c.c.', '..4..', '.5#4.', '.4.3.', '.3.2.'], { c: M.go[3], '5': M.stone[5], '4': M.stone[4], '3': M.stone[3], '2': M.stone[2] }), 15, 37);
  // Dao quắm cong mũi (x=22..26)
  p.put(from(['..c..', '..c..', '..4#.', '.54#.', '543#.', '42##.'], { c: M.go[4], '5': M.stone[5], '4': M.stone[4], '3': M.stone[3], '2': M.stone[2] }), 22, 37);
  // Dao phay bản rộng (x=28..31)
  p.put(from(['.c.', '.c.', '54#', '54#', '43#', '42#'], { c: M.go[4], '5': M.stone[5], '4': M.stone[4], '3': M.stone[3], '2': M.stone[2] }), 28, 37);
  // Lưỡi cuốc to vuông vức có cổ tra cán (x=33..38)
  p.put(from(['..c..', '.#c#.', '#543#', '#543#', '#432#', '.###.'], { c: M.go[4], '5': M.stone[5], '4': M.stone[4], '3': M.stone[3], '2': M.stone[2] }), 33, 37);

  // Lò than đỏ (x=40..55, y=44..62) — CHỖ SÁNG NHẤT CẢ ẢNH!
  p.rect(40, 51, 16, 12, O);
  for (let y = 52; y <= 61; y++) {
    for (let x = 41; x <= 54; x++) {
      const row = Math.floor((y - 52) / 3);
      const seam = (y - 52) % 3 === 2 || ((x - 41 + row * 3) % 5 === 0);
      p.set(x, y, seam ? M.gach[0] : (x < 48 ? M.gach[2] : M.gach[1]));
    }
  }
  p.rect(45, 56, 6, 6, O);
  p.rect(46, 57, 4, 4, M.goToi[0]);
  p.rect(47, 59, 2, 2, M.ngoi[1]);
  p.put(from([
    '....r..y....',
    '...rY4r.....',
    '..rY55Yr....',
    '.rO5555Or...',
    'rOY5555YOr..',
    'RROY44YORR..',
    'dRROYYORRd..',
    '.dddddddd...',
  ], {
    '5': M.thoc[5], '4': M.thoc[4], Y: M.thoc[3],
    O: M.ngoi[4], r: EXTRA.aoDo, R: M.ngoi[2], d: M.ngoi[0],
  }), 42, 44);
  p.set(46, 42, M.thoc[4]);
  p.set(50, 40, M.ngoi[4]);

  // Ống gió nối bễ vào lò
  p.rect(55, 53, 3, 3, O);
  p.rect(55, 54, 3, 1, M.stone[3]);

  // Hai ống bễ gỗ đứng (x=57..66) với hai cần thụt tay chữ T cao thấp khác nhau
  p.rect(57, 37, 5, 1, O);
  p.rect(58, 38, 3, 1, M.treKho[4]);
  p.rect(59, 39, 1, 4, M.treKho[4]);
  p.rect(58, 39, 1, 4, O);
  p.rect(60, 39, 1, 4, O);
  p.rect(57, 43, 5, 19, O);
  for (let y = 44; y <= 60; y++) {
    const hoop = y === 46 || y === 53 || y === 59;
    p.set(58, y, hoop ? M.goToi[0] : M.go[4]);
    p.set(59, y, hoop ? M.goToi[1] : M.go[3]);
    p.set(60, y, hoop ? M.goToi[0] : M.go[2]);
  }
  p.rect(58, 44, 3, 1, M.go[5]);

  p.rect(62, 40, 5, 1, O);
  p.rect(63, 41, 3, 1, M.treKho[3]);
  p.rect(64, 42, 1, 2, M.treKho[3]);
  p.rect(62, 43, 5, 19, O);
  for (let y = 44; y <= 60; y++) {
    const hoop = y === 46 || y === 53 || y === 59;
    p.set(63, y, hoop ? M.goToi[0] : M.go[3]);
    p.set(64, y, hoop ? M.goToi[1] : M.go[2]);
    p.set(65, y, hoop ? M.goToi[0] : M.go[1]);
  }
  p.rect(63, 44, 3, 1, M.go[4]);

  // Mái ngói cao dốc hơn nhà xén (nóc y=8..12, mái y=13..33, gọn x=5..74) + vệt khói ám sẫm theo từng hàng ngói tự nhiên!
  const sootFn = (x, y, course) => {
    // Đám ám khói vát chéo tự nhiên theo gió từ chân ống khói (48,14) loang xuống và hơi tạt sang trái/phải theo hàng ngói
    const wave = ((course * 7) % 5) - 2; // lệch theo từng hàng ngói để mép khói không tròn vo như hình học
    const cx = 48 - (y - 14) * 0.25 + wave * 1.1;
    const dx = Math.abs(x - cx);
    const dy = y - 14;
    const darkW = dy < 10 ? 7.5 - dy * 0.12 : Math.max(0, 6.5 - (dy - 10) * 0.6);
    const midW = dy < 13 ? 13.0 - dy * 0.15 : Math.max(0, 11.0 - (dy - 13) * 0.7);
    if (dx < darkW) return 2;
    if (dx < midW) return 1;
    return 0;
  };
  drawTileRoof(p, 13, 33,
    y => 13 - (y - 13) * 0.40,
    y => 66 + (y - 13) * 0.40,
    { sootFn, shadeWidth: 10 }
  );
  drawRidge(p, 13, 66, 8, true);

  // Ống khói gạch cao hẳn lên y=2..15 + làn khói mảnh tách nhẹ phía trên
  p.put(from([
    '....54...',
    '..543....',
  ], { '5': M.stone[5], '4': M.stone[4], '3': M.stone[3] }), 47, 0);
  p.rect(43, 2, 11, 3, O);
  p.rect(44, 3, 9, 1, M.gach[2]);
  p.rect(44, 3, 4, 1, M.gach[3]);
  p.rect(47, 3, 3, 1, M.goToi[0]);
  p.rect(44, 5, 9, 11, O);
  for (let y = 5; y <= 14; y++) {
    const row = Math.floor((y - 5) / 3);
    for (let x = 45; x <= 51; x++) {
      const seam = (y - 5) % 3 === 2 || ((x - 45 + row * 2) % 4 === 0);
      const topSoot = y <= 8;
      if (seam) p.set(x, y, M.goToi[0]);
      else if (topSoot) p.set(x, y, x < 48 ? M.gach[1] : M.goToi[1]);
      else p.set(x, y, x < 48 ? M.gach[3] : M.gach[2]);
    }
  }
  p.rect(43, 14, 11, 2, O);
  p.rect(44, 14, 9, 1, M.vua[2]);

  return verify('lo_ren', p);
}

// ============================================================================
// 3. NHA_MAY_AO (80x64) — Nhà may cô Thoa
// Bóng dáng: mái đầu hồi phẳng vuông vức, sào tre ngang chìa rõ phơi 3 tấm vải
// chàm sẫm - nâu sồng - vàng nghệ rủ dài có nếp, chum nhuộm miệng màu chàm bên phải.
// ============================================================================
function drawNhaMayAo() {
  const p = new P(80, 64);

  drawLimeWall(p, 9, 34, 63, 60, {
    patches: [[10, 54, 6, 5, 2], [44, 55, 7, 4, 2]],
  });
  drawWoodCol(p, 8, 34, 60);
  drawWoodCol(p, 62, 34, 60, true);
  drawWoodWindow(p, 12, 42, 9, 10, 3);
  drawBrickBase(p, 8, 65, 24, 39);

  // Cửa cột 1 (x=24..39) mở một cánh, lối thông tới đáy
  p.rect(24, 38, 16, 25, O);
  p.rect(25, 39, 14, 1, M.go[3]);
  p.rect(25, 40, 9, 21, M.goToi[0]);
  p.rect(26, 42, 7, 17, M.goToi[1]);
  p.rect(34, 40, 5, 21, O);
  p.rect(35, 41, 3, 19, M.go[2]);
  p.rect(35, 41, 1, 19, M.go[4]);
  p.rect(36, 43, 2, 6, M.goToi[1]);
  p.rect(36, 51, 2, 7, M.goToi[1]);
  p.rect(24, 61, 16, 2, M.dat[2]);
  p.rect(25, 61, 14, 1, M.dat[3]);
  p.rect(24, 63, 16, 1, O);

  // Mái đầu hồi (bờ vữa dọc hai bên mái)
  drawTileRoof(p, 11, 33, () => 11, () => 62, { shadeWidth: 10, borderLeft: false, borderRight: false });
  drawRidge(p, 10, 63, 6, false);
  for (let y = 7; y <= 34; y++) {
    p.set(7, y, O);
    p.set(8, y, y < 12 ? M.vua[5] : M.vua[4]);
    p.set(9, y, y < 12 ? M.vua[4] : M.vua[3]);
    p.set(10, y, O);
    p.set(63, y, O);
    p.set(64, y, y < 12 ? M.vua[3] : M.vua[2]);
    p.set(65, y, M.vua[1]);
    p.set(66, y, O);
  }
  p.rect(7, 5, 4, 2, O); p.rect(8, 6, 2, 1, M.vua[5]);
  p.rect(63, 5, 4, 2, O); p.rect(64, 6, 2, 1, M.vua[3]);
  p.rect(7, 34, 4, 1, O);
  p.rect(63, 34, 4, 1, O);

  // Sào tre ngang trước hiên bên phải phơi 3 tấm vải chàm, nâu, nghệ
  // Hai cọc tre chạc chống (x=40..42 và x=63..65)
  p.rect(40, 38, 1, 24, O); p.rect(41, 38, 1, 24, M.treKho[4]); p.rect(42, 38, 1, 24, O);
  p.set(41, 45, M.treKho[1]); p.set(41, 53, M.treKho[1]); p.rect(40, 62, 3, 1, O);
  p.rect(63, 38, 1, 24, O); p.rect(64, 38, 1, 24, M.treKho[3]); p.rect(65, 38, 1, 24, O);
  p.set(64, 46, M.treKho[1]); p.set(64, 54, M.treKho[1]); p.rect(63, 62, 3, 1, O);

  // Sào tre ngang chìa dài ra tới x=73 tạo bóng dáng ngang sắc nét
  p.rect(38, 35, 36, 1, O);
  p.rect(38, 36, 36, 1, M.treKho[5]);
  p.rect(38, 37, 36, 1, M.treKho[3]);
  p.rect(38, 38, 36, 1, O);
  p.set(38, 36, O); p.set(38, 37, O);
  p.set(73, 36, O); p.set(73, 37, O);
  for (const knot of [45, 54, 62, 69]) { p.set(knot, 36, M.treKho[1]); p.set(knot, 37, M.treKho[0]); }

  const drawCloth = (x, yTop, w, h, cHi, cMid, cSh, cDeep, waveShift = 0) => {
    p.rect(x, yTop, w, 1, O);
    for (let j = 1; j <= h; j++) {
      const y = yTop + j;
      p.set(x, y, O);
      p.set(x + w - 1, y, O);
      for (let i = 1; i < w - 1; i++) {
        let col = cMid;
        if (j === 1) col = cHi;
        else if (j === 2) col = cMid;
        else if (i === 1) col = cHi;
        else if (i === 3) col = cSh;
        else if (i === 4 && w >= 7) col = cHi;
        else if (i === w - 2) col = cDeep;
        if (j === h - 1 && i % 2 === 1) col = cSh;
        p.set(x + i, y, col);
      }
    }
    for (let i = 0; i < w; i++) {
      const wave = (i === 2 + waveShift || i === 3 + waveShift) ? 1 : 0;
      p.set(x + i, yTop + h + wave, O);
      if (wave === 1 && i > 0 && i < w - 1) p.set(x + i, yTop + h, cSh);
    }
  };
  // Chàm chuẩn (indigo đậm sắc nét), nâu sồng ấm, vàng nghệ sáng!
  drawCloth(41, 35, 7, 21, M.nuoc[3], EXTRA.aoCham, M.nuoc[1], M.nuoc[0], 0);
  drawCloth(48, 35, 7, 23, M.go[3], EXTRA.aoNau, M.goToi[1], M.goToi[0], 1);
  drawCloth(55, 35, 8, 19, M.thoc[4], EXTRA.aoNghe, M.tranh[2], M.tranh[1], 0);

  // Chum nhuộm miệng màu chàm bên phải (x=64..75, y=49..63 — miệng nước chàm xanh đậm rực rỡ + giọt chảy!)
  p.put(from([
    '..########..',
    '.#44BBBB21#.',
    '#4#BccBBBB#1',
    '#4#BBBBbBB#1',
    '.##332211##.',
    '#4433221b00#',
    '#4433221b00#',
    '#3332211b00#',
    '#3322211100#',
    '#3222111000#',
    '.#22111000#.',
    '.#11100000#.',
    '..#100000#..',
    '...######...',
  ], {
    '4': M.go[4], '3': M.go[3], '2': M.go[2], '1': M.go[1], '0': M.go[0],
    b: M.nuoc[0], B: EXTRA.aoCham, c: M.nuoc[4],
  }), 64, 50);

  return verify('nha_may_ao', p);
}

// ============================================================================
// 4. QUAN_RIEU (80x64) — Quán bún riêu bà Riêu
// Bóng dáng: MÁI TRANH THẤP rơm chảy mềm tự nhiên theo chiều dốc mái (không thớ ngang,
// không sọc gỗ cứng), BA MẶT TRỐNG thoáng nhìn xuyên nền, NỒI ĐỒNG TO BỐC KHÓI bên trái,
// CHÕNG TRE BÀY BÁT + HAI GHẾ CON tách bạch bên phải. Lối x=25..38 thông tới đáy.
// ============================================================================
function drawQuanRieu() {
  const p = new P(80, 64);

  // 1) Hai cột tre hậu hơi lùi vào trong & tối hơn (tạo chiều sâu không gian mở 3 mặt)
  for (const [bx, c1, c2] of [[14, M.treKho[2], M.treKho[1]], [64, M.treKho[1], M.treKho[0]]]) {
    p.rect(bx, 36, 1, 21, O);
    p.rect(bx + 1, 36, 1, 21, c1);
    p.rect(bx + 2, 36, 1, 21, c2);
    p.rect(bx + 3, 36, 1, 21, O);
    p.set(bx + 1, 44, O); p.set(bx + 2, 44, O);
    p.set(bx + 1, 51, O); p.set(bx + 2, 51, O);
    p.rect(bx, 57, 4, 1, O);
  }
  // Xà tre ngang sát dưới rìa mái tranh
  p.rect(9, 35, 62, 3, O);
  p.rect(10, 36, 60, 1, M.treKho[2]);
  for (let x = 16; x < 64; x += 12) p.set(x, 36, M.treKho[0]);

  // Hai cột tre tiền (trái x=9..12, phải x=67..70) chạm đáy y=63
  for (const [fx, lit] of [[9, true], [67, false]]) {
    p.rect(fx, 35, 1, 29, O);
    p.rect(fx + 1, 35, 1, 28, lit ? M.treKho[4] : M.treKho[3]);
    p.rect(fx + 2, 35, 1, 28, lit ? M.treKho[2] : M.treKho[1]);
    p.rect(fx + 3, 35, 1, 29, O);
    for (const ky of [43, 51, 58]) {
      p.set(fx + 1, ky, M.treKho[0]);
      p.set(fx + 2, ky, M.treKho[0]);
    }
    p.rect(fx, 63, 4, 1, O);
  }

  // 2) BÊN TRÁI (x=12..25): NỒI ĐỒNG TO BỐC KHÓI TRÊN BẾP ĐẤT
  p.put(from([
    '.##########.',
    '#4333333221#',
    '#3322222211#',
    '#32######11#',
    '#32#r454#11#',
    '#32#RO4R#11#',
    '#22#0rr0#10#',
    '#21######00#',
    '.##########.',
  ], {
    '4': M.gach[4], '3': M.gach[3], '2': M.gach[2], '1': M.gach[1], '0': M.gach[0],
    '5': M.thoc[5], r: EXTRA.aoDo, R: M.ngoi[2], O: M.ngoi[4],
  }), 13, 55);

  // Nồi đồng to tròn ánh đồng vàng-đỏ ấm nổi bật + mặt riêu cua đỏ + muôi gỗ
  p.put(from([
    '..........##..',
    '.........#gG#.',
    '..########g#..',
    '.#55rOrOr54#..',
    '#5454O3gO321#.',
    '.##4433321##..',
    '#55444332210#.',
    '#55443332210#.',
    '#44433322110#.',
    '#34333222100#.',
    '.#332221100#..',
    '..#2211100#...',
    '...#######....',
  ], {
    '5': M.thoc[5], '4': M.tranh[4], '3': M.tranh[3], '2': M.tranh[2], '1': M.tranh[1], '0': M.go[0],
    r: EXTRA.aoDo, O: M.ngoi[4], g: M.go[3], G: M.go[5],
  }), 12, 43);

  // Hai dải khói trắng ngà mỏng uốn mềm bay lên từ nồi đồng (không bọc viền!)
  p.put(from([
    '..5...4..',
    '.54..54..',
    '..4...5..',
    '.54..4...',
    '..4..54..',
    '...4..4..',
    '..5......',
  ], { '5': M.vua[5], '4': M.vua[4] }), 14, 36);

  // 3) BÊN PHẢI (x=39..66): CHÕNG TRE BÀY BÁT + HAI GHẾ CON (chân tách bạch rõ rệt!)
  p.rect(39, 47, 28, 1, O);
  p.rect(39, 48, 1, 11, O);
  p.rect(66, 48, 1, 11, O);
  p.rect(40, 48, 26, 2, M.treKho[4]);
  p.rect(40, 48, 26, 1, M.treKho[5]);
  p.rect(40, 50, 26, 1, O);
  p.rect(40, 51, 26, 2, M.treKho[3]);
  for (let x = 42; x < 66; x += 3) p.rect(x, 51, 1, 2, M.treKho[1]);
  p.rect(40, 53, 26, 1, O);
  // Chỉ vẽ 2 chân chính ở hai đầu chõng (x=40..41 và x=64..65) để khoảng giữa thoáng sạch cho 2 ghế con!
  for (const [lx, lit] of [[40, true], [64, false]]) {
    p.rect(lx, 54, 1, 5, lit ? M.treKho[4] : M.treKho[3]);
    p.rect(lx + 1, 54, 1, 5, lit ? M.treKho[2] : M.treKho[1]);
    p.rect(lx - 1, 54, 1, 5, O);
    p.rect(lx + 2, 54, 1, 5, O);
    p.rect(lx - 1, 59, 4, 1, O);
  }
  // Thanh giằng ngang dưới gầm chõng
  p.rect(42, 55, 21, 1, M.treKho[2]);

  // Bát bún riêu men trắng + đĩa rau sống + ống đũa trên chõng
  const bowl = from([
    '.#####.',
    '#5rOr5#',
    '#55g54#',
    '.#443#.',
    '..###..',
  ], { '5': M.vua[5], '4': M.vua[4], '3': M.vua[2], r: EXTRA.aoDo, O: M.ngoi[4], g: M.laHa[4] });
  p.put(bowl, 41, 43);
  p.put(bowl, 49, 43);
  p.put(from([
    '..###..',
    '.#gGG#.',
    '#gGLGg#',
    '#54433#',
    '.#####.',
  ], { g: M.laHa[2], G: M.laHa[3], L: M.laHa[5], '5': M.vua[5], '4': M.vua[4], '3': M.vua[2] }), 56, 43);
  p.put(from([
    '.k.k.',
    '.###.',
    '#432#',
    '#432#',
    '#321#',
    '.###.',
  ], { k: M.treKho[5], '4': M.treKho[4], '3': M.treKho[3], '2': M.treKho[2], '1': M.treKho[1] }), 62, 42);

  // Hai ghế con gỗ đứng tách bạch rõ nét phía trước chõng (x=42..50 và x=54..62, chạm đáy y=63)
  const stool = from([
    '#########',
    '#5555444#',
    '#3333222#',
    '#########',
    '.#42.#31#',
    '.#42.#31#',
    '.#31.#21#',
    '.###.###.',
  ], { '5': M.go[5], '4': M.go[4], '3': M.go[3], '2': M.go[2], '1': M.go[1] });
  p.put(stool, 42, 56);
  p.put(stool, 54, 56);

  // 4) MÁI TRANH THẤP (y=13..35): rơm mềm tự nhiên CHẠY THEO CHIỀU DỐC MÁI,
  // các bó rơm so le giữa 3 tầng lợp chồng (nhìn như tranh rơm thật của nha_tranh.xong, không cứng như ván gỗ!)
  const leftEdge = y => Math.round(16 - (y - 16) * 0.85);
  const rightEdge = y => Math.round(63 + (y - 16) * 0.85);

  const jag = (u, seed) => {
    const k = Math.floor(u / 3);
    const v = ((k * 7 + seed * 13) % 5);
    return v === 0 ? 1 : v === 3 ? -1 : 0;
  };

  for (let y = 16; y <= 35; y++) {
    const l = Math.max(1, leftEdge(y));
    const r = Math.min(78, rightEdge(y));
    const span = Math.max(1, r - l);
    for (let x = l; x <= r; x++) {
      // Tọa độ u cố định dọc theo tia dốc mái tỏa nhẹ ra hai bên -> sợi rơm chạy đúng chiều dốc mái!
      const norm = (x - 39.5) / (span / 2);
      const u = 39.5 + norm * 24;
      const iu = Math.round(u);

      const cut1 = 22 + jag(iu, 1);
      const cut2 = 28 + jag(iu, 2);
      const cut3 = 34 + jag(iu, 3);
      if (y > cut3) continue;

      // Xác định tầng lợp (0, 1, 2) và so le bó rơm giữa các tầng để mềm mại tự nhiên
      const tierIdx = y <= cut1 ? 0 : (y <= cut2 ? 1 : 2);
      const su = iu + tierIdx * 2; // so le bó rơm giữa các lớp lợp!
      const bWidth = (Math.floor(su / 4) % 2 === 0) ? 4 : 3;
      const bPos = ((su % bWidth) + bWidth) % bWidth;
      const bId = Math.floor(su / 3);

      const shadedRight = x > r - 13;
      const sunlitLeft = x < l + 18 && y < 27;

      let lvl;
      if (y === cut1 + 1 || y === cut2 + 1) {
        // Bóng đậm ngay dưới mép chồng tầng rơm (giống nha_tranh.xong)
        lvl = shadedRight ? 0 : (bPos === 0 ? 2 : 1);
      } else if (y === cut1 || y === cut2) {
        // Mép ngọn rơm sáng lợp chồng
        lvl = bPos === bWidth - 1 ? 2 : (shadedRight ? 2 : 4);
      } else if (y === cut3) {
        lvl = bPos === bWidth - 1 ? 0 : (shadedRight ? 1 : 2);
      } else if (y === cut3 - 1) {
        lvl = bPos === bWidth - 1 ? 1 : (shadedRight ? 1 : 3);
      } else {
        // Sợi rơm dọc mềm: phần lớn là mảng vàng ấm (3-4), chỉ có rãnh sợi nhẹ (2) cách 3-4 px,
        // tránh đường sọc đều tăm tắp gây cảm giác ván gỗ!
        const streak = (bPos === bWidth - 1) && ((y + bId) % 3 !== 0);
        if (streak) lvl = shadedRight ? 1 : 2;
        else if (bPos === 0) lvl = shadedRight ? 2 : (sunlitLeft ? 5 : 4);
        else lvl = shadedRight ? 2 : ((bId % 2 === 0) ? 3 : 4);
      }
      p.set(x, y, M.tranh[Math.max(0, Math.min(5, lvl))]);
    }
  }

  // Nóc mái tranh buộc tre ép (y=13..16, x=15..64)
  p.rect(16, 13, 48, 1, O);
  p.rect(15, 14, 50, 2, M.tranh[4]);
  p.rect(15, 15, 50, 1, M.tranh[3]);
  for (let x = 54; x <= 64; x++) { p.set(x, 14, M.tranh[2]); p.set(x, 15, M.tranh[1]); }
  p.set(15, 14, O); p.set(15, 15, O);
  p.set(64, 14, O); p.set(64, 15, O);
  for (const kx of [21, 30, 39, 48, 57]) {
    p.rect(kx, 13, 2, 4, M.treKho[2]);
    p.set(kx, 13, O); p.set(kx + 1, 13, O);
    p.set(kx, 14, M.treKho[3]);
  }

  // Viền ngoài 1 px #2A1A12 quanh mái tranh
  const roofMask = new P(80, 64);
  for (let y = 12; y <= 35; y++) for (let x = 0; x < 80; x++) {
    const c = p.get(x, y);
    if (c) roofMask.set(x, y, c);
  }
  for (let y = 12; y <= 36; y++) {
    for (let x = 0; x < 80; x++) {
      if (roofMask.get(x, y)) continue;
      if ([[1, 0], [-1, 0], [0, 1], [0, -1]].some(([dx, dy]) => roofMask.get(x + dx, y + dy))) {
        if (y <= 35 || !p.get(x, y)) p.set(x, y, O);
      }
    }
  }

  return verify('quan_rieu', p);
}

// ============================================================================
// 5. NHA_PHO (80x64) — Nhà phố ở 1 (cửa khép, tường hồi bậc thang + GIÀN TRẦU LÁ TIM XANH che nửa hiên)
// ============================================================================
function drawNhaPho() {
  const p = new P(80, 64);

  drawLimeWall(p, 9, 34, 70, 60, {
    patches: [[10, 52, 6, 6, 2], [44, 46, 12, 12, 2], [52, 42, 16, 16, 1]],
  });
  drawWoodCol(p, 8, 34, 60);
  drawWoodCol(p, 68, 34, 60, true);
  drawBrickBase(p, 8, 71, 24, 39);

  // Cửa sổ chấn song gỗ bên trái & cửa sổ râm sau giàn trầu
  drawWoodWindow(p, 13, 42, 8, 10, 2);
  drawWoodWindow(p, 47, 45, 9, 9, 3);

  // Cửa gỗ KHÉP hai cánh cột 1 (x=24..39, thông tới đáy y=63)
  p.rect(24, 38, 16, 26, O);
  p.rect(25, 39, 14, 1, M.go[3]);
  for (const [dx, w] of [[25, 6], [32, 7]]) {
    p.rect(dx, 40, w, 21, M.go[2]);
    p.rect(dx, 40, 1, 21, M.go[4]);
    p.rect(dx + 1, 40, 1, 21, M.go[3]);
    p.rect(dx + 2, 42, w - 3, 7, M.goToi[1]);
    p.rect(dx + 2, 51, w - 3, 8, M.goToi[1]);
  }
  p.rect(31, 40, 1, 21, O);
  p.set(30, 50, M.thoc[3]);
  p.set(32, 50, M.thoc[3]);
  p.rect(24, 61, 16, 2, M.vua[2]);
  p.rect(25, 61, 14, 1, M.vua[3]);
  p.rect(24, 63, 16, 1, O);

  // Mái ngói giữa hai tường hồi bậc thang (Phố cổ Bắc Bộ)
  drawTileRoof(p, 11, 33, () => 12, () => 67, { shadeWidth: 11, borderLeft: false, borderRight: false });
  drawRidge(p, 11, 68, 6, false);

  const drawStepGable = (isLeft) => {
    const segs = isLeft
      ? [[9, 12, 4, 14], [7, 11, 14, 24], [5, 11, 24, 34]]
      : [[67, 70, 4, 14], [68, 72, 14, 24], [68, 74, 24, 34]];
    for (const [x0, x1, y0, y1] of segs) {
      for (let y = y0; y <= y1; y++) {
        for (let x = x0; x <= x1; x++) {
          const isEdge = x === x0 || x === x1 || y === y0 || y === y1;
          if (isEdge) p.set(x, y, O);
          else if (y === y0 + 1) p.set(x, y, isLeft ? M.ngoi[3] : M.ngoi[2]);
          else p.set(x, y, isLeft ? (x === x0 + 1 ? M.vua[5] : M.vua[4]) : (x === x1 - 1 ? M.vua[1] : M.vua[2]));
        }
      }
    }
    for (let i = 0; i < 2; i++) {
      const yJoin = segs[i][3];
      const ix0 = Math.max(segs[i][0], segs[i + 1][0]) + 1;
      const ix1 = Math.min(segs[i][1], segs[i + 1][1]) - 1;
      for (let x = ix0; x <= ix1; x++) p.set(x, yJoin, isLeft ? M.vua[4] : M.vua[2]);
    }
  };
  drawStepGable(true);
  drawStepGable(false);

  // GIÀN TRẦU LÁ TIM XANH CHE NỬA HIÊN BÊN PHẢI (nhô mái giàn rõ tới x=77 để bóng dáng khác hẳn!)
  // Bồn gạch trồng trầu chân tường phải (x=62..72, y=57..63)
  p.rect(62, 57, 11, 7, O);
  p.rect(63, 58, 9, 1, M.dat[1]);
  for (let y = 59; y <= 62; y++) {
    for (let x = 63; x <= 71; x++) {
      const seam = y === 61 || (x - 63) % 4 === 0;
      p.set(x, y, seam ? M.gach[1] : (x < 68 ? M.gach[3] : M.gach[2]));
    }
  }

  // Hai cọc tre chống giàn trầu (x=41..43 và x=70..72)
  p.rect(41, 38, 1, 25, O); p.rect(42, 38, 1, 24, M.treKho[4]); p.rect(43, 38, 1, 25, O);
  p.set(42, 47, M.treKho[1]); p.set(42, 55, M.treKho[1]); p.rect(41, 63, 3, 1, O);
  p.rect(70, 38, 1, 20, O); p.rect(71, 38, 1, 20, M.treKho[3]); p.rect(72, 38, 1, 20, O);

  // Khung giàn tre chìa rõ sang phải (x=40..77, y=34..38) — lộ nan tre vàng ở hai đầu và kẽ lá!
  p.rect(40, 34, 38, 1, O);
  p.rect(40, 35, 38, 1, M.treKho[5]);
  p.rect(40, 36, 38, 1, M.treKho[3]);
  p.rect(40, 37, 38, 1, M.treKho[1]);
  p.rect(40, 38, 38, 1, O);
  p.set(77, 35, O); p.set(77, 36, O); p.set(77, 37, O);
  for (let x = 44; x <= 74; x += 6) p.rect(x, 35, 1, 3, M.treKho[0]);

  // Thân dây leo quấn cột phải từ bồn gạch
  for (let y = 40; y <= 57; y++) {
    const vx = 68 + Math.round(Math.sin(y * 0.55) * 2);
    p.set(vx, y, M.laHa[1]);
    p.set(vx + 1, y, M.laHa[3]);
  }

  // Lá trầu HÌNH TIM xanh bóng (dải laHa) — rõ 2 thùy tim sáng và đầu nhọn chĩa xuống!
  const HEART_COL = {
    '0': M.laHa[0], '1': M.laHa[1], '2': M.laHa[2], '3': M.laHa[3], '4': M.laHa[4], '5': M.laHa[5],
  };
  const heartL = from([
    '.##.##.',
    '#55#43#',
    '#45432#',
    '.#342#.',
    '..#21#.',
    '...##..',
  ], HEART_COL);
  const heartS = from([
    '.#.#.',
    '#543#',
    '#432#',
    '.#21#',
    '..#..',
  ], HEART_COL);
  const heartR = from([
    '.##.##.',
    '#44#32#',
    '#34321#',
    '.#231#.',
    '..#10#.',
    '...##..',
  ], HEART_COL);

  // Nền tán lá tối nhẹ trên giàn (chừa vài kẽ thoáng lộ nan tre vàng!)
  p.rect(42, 32, 33, 4, M.laHa[1]);
  p.rect(41, 31, 34, 1, O);

  // Hàng lá trên nóc giàn (vươn ra tới x=77 cho bóng dáng giàn trầu cực rõ!)
  p.put(heartL, 41, 30);
  p.put(heartL, 48, 29);
  p.put(heartL, 55, 30);
  p.put(heartR, 62, 30);
  p.put(heartR, 69, 30);
  // Hàng lá rủ xuống che nửa trên hiên phải (chừa vài khoảng nhỏ lộ thanh tre vàng y=35..37)
  p.put(heartS, 39, 36);
  p.put(heartL, 44, 36);
  p.put(heartL, 52, 36);
  p.put(heartR, 60, 36);
  p.put(heartR, 67, 36);
  p.put(heartS, 73, 35);
  // Dây lá hình tim buông mềm bên trái giàn và rậm dọc cột phải
  p.put(heartS, 41, 41);
  p.put(heartS, 53, 42);
  p.put(heartR, 65, 42);
  p.put(heartS, 71, 42);
  p.put(heartR, 64, 48);
  p.put(heartS, 69, 49);
  p.put(heartS, 65, 53);

  return verify('nha_pho', p);
}

// ============================================================================
// 6. NHA_PHO_2 (80x64) — Nhà phố ở 2 (TẦNG GÁC XÉP THẤP CÓ CHẤN SONG GỖ TIỆN, MÁI HAI LỚP!)
// ============================================================================
function drawNhaPho2() {
  const p = new P(80, 64);

  // 1) TẦNG TRỆT (y=42..63, x=8..71)
  drawLimeWall(p, 9, 42, 70, 60, {
    patches: [[10, 54, 8, 5, 2], [44, 55, 10, 4, 2], [60, 50, 8, 8, 2]],
  });
  drawWoodCol(p, 8, 42, 60);
  drawWoodCol(p, 68, 42, 60, true);
  drawBrickBase(p, 8, 71, 24, 39);

  // Cửa bức bàn 3 cánh cân đối chuẩn pixel trong cột cửa x=24..39 (1+4+1+4+1+4+1 = 16 px!)
  p.rect(24, 44, 16, 20, O);
  p.rect(25, 45, 14, 1, M.go[3]); // lanh tô
  for (const px of [25, 30, 35]) {
    p.rect(px, 46, 4, 15, M.go[2]);
    p.rect(px, 46, 1, 15, M.go[4]);
    p.rect(px + 1, 47, 2, 4, M.goToi[1]); // ô thoáng trên
    p.rect(px + 1, 53, 2, 1, M.goToi[0]); // chốt
  }
  p.rect(29, 46, 1, 15, O);
  p.rect(34, 46, 1, 15, O);
  // Bậc thềm phẳng thông tới đáy y=63
  p.rect(24, 61, 16, 2, M.vua[2]);
  p.rect(25, 61, 14, 1, M.vua[3]);
  p.rect(24, 63, 16, 1, O);

  // Cửa sổ chấn song nhỏ bên trái (x=13..21, y=47..56)
  drawWoodWindow(p, 13, 47, 8, 9, 2);

  // Cửa sổ chớp gỗ khép đôi bên phải (x=45..63, y=46..57)
  p.rect(45, 46, 18, 11, O);
  for (const sx of [46, 55]) {
    p.rect(sx, 47, 7, 9, M.go[2]);
    p.rect(sx, 47, 1, 9, M.go[4]);
    for (let ly = 48; ly <= 54; ly += 2) {
      p.rect(sx + 1, ly, 5, 1, M.goToi[1]);
      p.rect(sx + 1, ly + 1, 5, 1, M.go[3]);
    }
  }
  p.rect(53, 47, 2, 9, O);
  p.set(53, 47, M.go[3]);
  p.rect(44, 57, 20, 1, O);

  // 2) MÁI DƯỚI XÒE RỘNG (y=29..41, x=2..77)
  drawTileRoof(p, 29, 41,
    y => 12 - (y - 29) * 0.85,
    y => 67 + (y - 29) * 0.85,
    { shadeWidth: 11 }
  );

  // 3) TẦNG GÁC XÉP THẤP (y=18..29, x=13..66)
  drawLimeWall(p, 14, 18, 65, 28, {
    eaveShadow: true,
    patches: [[15, 23, 5, 4, 2], [59, 22, 5, 5, 1]],
  });
  drawWoodCol(p, 13, 18, 28);
  drawWoodCol(p, 63, 18, 28, true);

  // Cửa sổ gác xép rộng (x=21..58, y=19..28) với 7 CON TIỆN GỖ TIỆN CÂN ĐỐI TÁCH RÕ!
  p.rect(21, 19, 38, 10, O);
  p.rect(22, 20, 36, 8, M.goToi[0]);
  p.rect(22, 20, 36, 1, M.go[3]);
  p.rect(22, 27, 36, 1, M.go[3]);
  p.rect(20, 28, 40, 1, O);

  // 7 con tiện cách đều 5 px (bx = 25, 30, 35, 40, 45, 50, 55) — cân đối tuyệt đối,
  // khe tối 2 px giữa các bầu tiện để từng con tiện sáng bật lên ở cả cỡ 3x!
  for (let bx = 25; bx <= 55; bx += 5) {
    // Đế tiện trên & dưới (3 px nhẹ sát xà)
    p.set(bx - 1, 21, M.go[3]); p.set(bx, 21, M.go[4]); p.set(bx + 1, 21, M.go[1]);
    p.set(bx - 1, 26, M.go[2]); p.set(bx, 26, M.go[3]); p.set(bx + 1, 26, M.go[1]);
    // Cổ thắt mảnh 1 px
    p.set(bx, 22, M.go[4]);
    p.set(bx, 25, M.go[3]);
    // Bầu tiện phình tròn 3 px ở giữa (y=23..24) với điểm sáng go[5]
    p.set(bx - 1, 23, M.go[5]); p.set(bx, 23, M.go[4]); p.set(bx + 1, 23, M.go[2]);
    p.set(bx - 1, 24, M.go[4]); p.set(bx, 24, M.go[3]); p.set(bx + 1, 24, M.go[1]);
  }

  // 4) MÁI TRÊN HẸP (y=6..17, nóc y=1..5)
  drawTileRoof(p, 6, 17,
    y => 18 - (y - 6) * 0.65,
    y => 61 + (y - 6) * 0.65,
    { shadeWidth: 9 }
  );
  drawRidge(p, 18, 61, 1, true);

  return verify('nha_pho_2', p);
}

// ============================================================================
// Xuất cả 6 PNG vào game/art/ + art_src/xem_thu/pho_cho_lo1.png + nháp 3x/6x/bóng đen
// ============================================================================
fs.mkdirSync(ART, { recursive: true });
fs.mkdirSync(SCRATCH, { recursive: true });
fs.mkdirSync(path.dirname(XEM), { recursive: true });

const built = {
  'nha_pho_xen.xong': drawNhaPhoXen(),
  'lo_ren.xong': drawLoRen(),
  'nha_may_ao.xong': drawNhaMayAo(),
  'quan_rieu.xong': drawQuanRieu(),
  'nha_pho.xong': drawNhaPho(),
  'nha_pho_2.xong': drawNhaPho2(),
};

for (const [name, pic] of Object.entries(built)) {
  pic.save(path.join(ART, name + '.png'));
}

const ref = n => P.load(path.join(ART, n + '.png'));

// Bảng xem thử chính (phóng 6x vào art_src/xem_thu/pho_cho_lo1.png):
// 6 nhà mới đặt ngay cạnh 4 nhà mẫu (nha_ngoi_ba_gian, nha_tranh, xuong_moc, quan_nuoc) trên nền cỏ #9CBC50
const xemSheet = new P(372, 224).rect(0, 0, 372, 224, M.co[3]);
xemSheet.put(built['nha_pho_xen.xong'], 8, 8);
xemSheet.put(built['lo_ren.xong'], 96, 8);
xemSheet.put(built['nha_may_ao.xong'], 184, 8);
xemSheet.put(ref('nha_ngoi_ba_gian.xong'), 272, 8);

xemSheet.put(built['quan_rieu.xong'], 8, 80);
xemSheet.put(built['nha_pho.xong'], 96, 80);
xemSheet.put(built['nha_pho_2.xong'], 184, 80);
xemSheet.put(ref('nha_tranh.xong'), 280, 80);

xemSheet.put(ref('xuong_moc.xong'), 8, 152);
xemSheet.put(ref('quan_nuoc.xong'), 96, 168);

// Bảng bóng đen (silhouette) 6 nhà mới xếp 3x2
const toBlack = pic => {
  const o = new P(pic.w, pic.h);
  for (let y = 0; y < pic.h; y++) for (let x = 0; x < pic.w; x++) if (pic.get(x, y)) o.set(x, y, O);
  return o;
};
const sil = new P(272, 152).rect(0, 0, 272, 152, M.co[3]);
sil.put(toBlack(built['nha_pho_xen.xong']), 8, 8);
sil.put(toBlack(built['lo_ren.xong']), 96, 8);
sil.put(toBlack(built['nha_may_ao.xong']), 184, 8);
sil.put(toBlack(built['quan_rieu.xong']), 8, 80);
sil.put(toBlack(built['nha_pho.xong']), 96, 80);
sil.put(toBlack(built['nha_pho_2.xong']), 184, 80);

fastScale(xemSheet, 3).save(path.join(SCRATCH, 'final_3x.png'));
fastScale(sil, 3).save(path.join(SCRATCH, 'final_sil_3x.png'));
fastScale(xemSheet, 6).save(XEM);

// Lưu thêm 2 ảnh 6x tách hàng để soi siêu rõ từng điểm ảnh
const r1 = new P(272, 80).rect(0, 0, 272, 80, M.co[3]);
r1.put(built['nha_pho_xen.xong'], 8, 8);
r1.put(built['lo_ren.xong'], 96, 8);
r1.put(built['nha_may_ao.xong'], 184, 8);
fastScale(r1, 6).save(path.join(SCRATCH, 'final_r1_6x.png'));

const r2 = new P(272, 80).rect(0, 0, 272, 80, M.co[3]);
r2.put(built['quan_rieu.xong'], 8, 8);
r2.put(built['nha_pho.xong'], 96, 8);
r2.put(built['nha_pho_2.xong'], 184, 8);
fastScale(r2, 6).save(path.join(SCRATCH, 'final_r2_6x.png'));

console.log('Đã hoàn tất 6 PNG vào game/art/ và ảnh soát art_src/xem_thu/pho_cho_lo1.png');
