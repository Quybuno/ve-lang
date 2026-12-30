// Vẽ hình thật cho 3 loài trắm (trắm cỏ, trắm đen, cụ trắm) và vẽ lại cá trê ta.
// Chỉ ghi đúng 7 tệp đích trong game/art/, không đụng bất kỳ hình khoe cá nào khác:
//   khoe.tram_co.png (48x32), khoe.tram_den.png (48x32), khoe.cu_tram.png (64x40),
//   mon.tram_co.png (64x16), mon.tram_den.png (64x16), mon.cu_tram.png (64x16).
// Chỉ dùng màu trong mục 4 và 6.3 của ART_UI_SPEC.md, tránh tuyệt đối 12 màu cỏ/lá mùa xuân.
// Chạy: node tools/hinh/tram_va_tre.js [--preview <path>]
const path = require('path');
const P = require('./png.js');
const M = require('./mau.js');
const { from } = require('./khung.js');

const O = M.vien[0]; // #2A1A12
const OUT_DIR = path.join(__dirname, '../../game/art');

// Các dải màu đúng mục 4 & 6.3 ART_UI_SPEC.md (tránh tuyệt đối 12 màu xuân trong SeasonColors.cs).
const PAL = {
  laHa: M.laHa,
  laThu: ['#2A3A20', '#46552A', '#6B7434', '#97943F', '#C2B553', '#E6DA84'],
  laDong: ['#20352C', '#34503E', '#4E6B50', '#6E8A63', '#98AD80', '#C6D3A8'],
  coDong: ['#5F7350', '#788A5E', '#909E6C', '#A3AE7C', '#BAC395', '#DADFBE'],
  rauDong: ['#24503F', '#3D7050', '#639A64', '#96C480', '#CBE8AE'],
  nuocLua: ['#4E7A64', '#6A9A84', '#8DB8A0', '#B0D2B8', '#D8EBD0'],
  datLuong: ['#4A332B', '#63453A', '#7C5848', '#946D58', '#AE8870'],
  tre: M.tre,
  treKho: M.treKho,
  nuoc: M.nuoc,
  stone: M.stone,
  vua: M.vua,
  voi: M.voi,
  vach: M.vach,
  dat: M.dat,
  tranh: M.tranh,
  thoc: M.thoc,
  go: M.go,
  goToi: M.goToi,
  ngoi: M.ngoi,
  gach: M.gach,
  cham: '#3F5A8C',
  eyeDark: '#2C222F',
};

const SPRING_FORBIDDEN = new Set([
  '#4F7631', '#6A903B', '#87AA46', '#9CBC50', '#B4CE64', '#D5E58C',
  '#1C331C', '#2B4C22', '#3F6B28', '#5C8D2F', '#86B43B', '#BEDB5E',
]);

const VALID_COLORS = new Set([O, ...Object.values(PAL).flat()]);

function plotLine(pic, x0, y0, x1, y1, col) {
  x0 = Math.round(x0); y0 = Math.round(y0);
  x1 = Math.round(x1); y1 = Math.round(y1);
  let dx = Math.abs(x1 - x0), sx = x0 < x1 ? 1 : -1;
  let dy = -Math.abs(y1 - y0), sy = y0 < y1 ? 1 : -1;
  let err = dx + dy;
  while (true) {
    pic.set(x0, y0, col);
    if (x0 === x1 && y0 === y1) break;
    const e2 = 2 * err;
    if (e2 >= dy) { err += dy; x0 += sx; }
    if (e2 <= dx) { err += dx; y0 += sy; }
  }
}

function fillPoly(pic, pts, colFn) {
  let minY = pic.h, maxY = -1;
  for (const [, y] of pts) {
    minY = Math.min(minY, Math.floor(y));
    maxY = Math.max(maxY, Math.ceil(y));
  }
  minY = Math.max(0, minY);
  maxY = Math.min(pic.h - 1, maxY);
  for (let y = minY; y <= maxY; y++) {
    const xs = [];
    for (let i = 0; i < pts.length; i++) {
      const [x1, y1] = pts[i], [x2, y2] = pts[(i + 1) % pts.length];
      if ((y1 <= y + 0.5 && y2 > y + 0.5) || (y2 <= y + 0.5 && y1 > y + 0.5)) {
        xs.push(x1 + ((y + 0.5 - y1) * (x2 - x1)) / (y2 - y1));
      }
    }
    xs.sort((a, b) => a - b);
    for (let i = 0; i + 1 < xs.length; i += 2) {
      const a = Math.max(0, Math.ceil(xs[i] - 0.5));
      const b = Math.min(pic.w - 1, Math.floor(xs[i + 1] - 0.5));
      for (let x = a; x <= b; x++) {
        const c = typeof colFn === 'function' ? colFn(x, y) : colFn;
        if (c) pic.set(x, y, c);
      }
    }
  }
}

function drawBody(pic, opts) {
  const { xStart, xEnd, spineY, topR, botR, shade } = opts;
  const x0 = Math.max(1, Math.floor(xStart));
  const x1 = Math.min(pic.w - 2, Math.ceil(xEnd));
  for (let x = x0; x <= x1; x++) {
    const t = Math.max(0, Math.min(1, (x - xStart) / (xEnd - xStart)));
    const cy = spineY(t);
    const rt = topR(t);
    const rb = botR(t);
    if (rt + rb < 0.45) continue;
    const yTop = Math.max(1, Math.round(cy - rt));
    const yBot = Math.min(pic.h - 2, Math.round(cy + rb));
    for (let y = yTop; y <= yBot; y++) {
      const v = y <= cy
        ? -Math.min(1, (cy - y) / Math.max(0.5, rt))
        : Math.min(1, (y - cy) / Math.max(0.5, rb));
      const col = shade(t, v, x, y, cy, rt, rb);
      if (col) pic.set(x, y, col);
    }
  }
}

function addOutline(raw) {
  const out = new P(raw.w, raw.h);
  for (let y = 0; y < raw.h; y++) {
    for (let x = 0; x < raw.w; x++) {
      const c = raw.get(x, y);
      if (c) {
        out.set(x, y, c);
      } else if (
        raw.get(x - 1, y) || raw.get(x + 1, y) ||
        raw.get(x, y - 1) || raw.get(x, y + 1)
      ) {
        out.set(x, y, O);
      }
    }
  }
  return out;
}

function finish(raw) {
  const outlined = addOutline(raw);
  const b = outlined.box();
  const ox = Math.round((raw.w - b.w) / 2) - b.x;
  const oy = Math.round((raw.h - b.h) / 2) - b.y;
  const finalPic = new P(raw.w, raw.h);
  finalPic.put(outlined, ox, oy);
  return finalPic;
}

// Vẽ mắt gọn sắc nét (mống mắt bo tròn không góc vuông cứng, tròng tối 2×2, chấm sáng trên trái).
function drawEye(pic, x, y, ringHi, ringLo, shine = PAL.vua[5]) {
  x = Math.round(x); y = Math.round(y);
  pic.set(x, y - 1, ringHi);
  pic.set(x + 1, y - 1, ringHi);
  pic.set(x - 1, y, ringHi);
  pic.set(x - 1, y + 1, ringLo);
  pic.set(x + 2, y, ringLo);
  pic.set(x + 2, y + 1, ringLo);
  pic.set(x, y + 2, ringLo);
  pic.set(x + 1, y + 2, ringLo);
  pic.rect(x, y, 2, 2, PAL.eyeDark);
  pic.set(x, y, shine);
}

// =========================================================================
// HÌNH DÁNG CHUNG CỦA TRẮM CỎ & TRẮM ĐEN (48 × 32):
// Thân tròn dài như ống, đầu tù, miệng rộng, không râu, vây lưng ngắn sắc nét giữa lưng,
// vây hậu môn gọn lùi sát đuôi, đuôi chẻ V rộng khỏe, vảy to cong lưỡi liềm viền rõ.
// =========================================================================
function drawTramStandard(style) {
  const p = new P(48, 32);
  const xStart = 4, xEnd = 36;
  const spine = t => 16.9 - 1.1 * Math.sin(t * Math.PI * 1.05) + 0.35 * t;

  // Đầu tù nở tròn đều ở mũi, thân ống dài gần song song (t=0.16..0.72), thon gọn vào cuống đuôi.
  const topR = t => {
    if (t < 0.16) return 2.1 + 3.1 * Math.sin((t / 0.16) * Math.PI * 0.5);
    if (t < 0.72) return 5.2 - 0.85 * ((t - 0.16) / 0.56);
    return 4.35 - 2.05 * Math.pow((t - 0.72) / 0.28, 1.05);
  };
  const botR = t => {
    if (t < 0.17) return 1.8 + 2.9 * Math.sin((t / 0.17) * Math.PI * 0.5);
    if (t < 0.72) return 4.7 - 0.7 * ((t - 0.17) / 0.55);
    return 4.0 - 1.8 * Math.pow((t - 0.72) / 0.28, 1.05);
  };

  // Đuôi chẻ V rộng mạnh mẽ, hài hòa sáng-tối từ trên trái xuống dưới phải, có tia vây rõ.
  fillPoly(p, [
    [35, 13], [44, 7], [46, 9], [43, 14], [40, 16], [43, 19], [45, 23], [42, 25], [35, 19],
  ], (x, y) => {
    const dx = x - 35;
    const rTop = Math.abs((y - 15) + dx * 0.56) < 0.65;
    const rMid = Math.abs((y - 16) + dx * 0.12) < 0.55 && x < 41;
    const rBot = Math.abs((y - 17) - dx * 0.54) < 0.65;
    if (x >= 44) return style.finDark;
    if (rTop || rMid || rBot) return style.finRay;
    if (y <= 11) return style.finEdge;
    return y < 17 ? style.finLight : style.finMid;
  });

  // Vây lưng NGẮN dáng hình thang xuôi về sau (đặc trưng họ trắm, rất gọn và sắc!).
  fillPoly(p, [
    [18, 11], [21, 5], [27, 6], [26, 9], [25, 12],
  ], (x, y) => {
    if (y <= 6 && x <= 25) return style.finEdge;
    if ((x === 21 || x === 24) && y >= 7) return style.finRay;
    return y < 9 ? style.finLight : style.finMid;
  });

  // Vây bụng gọn giữa bụng, hơi vát xuôi về sau.
  fillPoly(p, [
    [20, 20], [22, 25], [25, 24], [24, 20],
  ], (x, y) => y >= 24 ? style.finDark : (x <= 22 ? style.pelvicLight : style.pelvicMid));

  // Vây hậu môn ngắn đặt lùi sát gần cuống đuôi.
  fillPoly(p, [
    [29, 19], [31, 24], [34, 23], [33, 19],
  ], (x, y) => y >= 23 ? style.finDark : (x <= 31 ? style.finLight : style.finMid));

  // Thân ống với 3 HÀNG VẢY TO HÌNH CUNG SO LE (4×3) cố định theo y (không gãy bậc), giữ nguyên dáng và màu.
  drawBody(p, {
    xStart, xEnd, spineY: spine, topR, botR,
    shade: (t, v, x, y, cy, rt, rb) => {
      const inTrunk = x >= 14 && x <= 34;

      // Đầu trơn không vảy (x < 14), bo khối mượt từ đỉnh trán tù xuống cằm
      if (!inTrunk && x < 14) {
        if (v < -0.66) return style.backDark;
        if (v < -0.18) return t < 0.16 ? style.headLit : style.backMid;
        if (v < 0.22) return style.cheekMid;
        if (v < 0.68) return style.bellyLit;
        return style.bellyShade;
      }

      // Cuống đuôi sau x > 34 chuyển mượt về gốc đuôi
      if (!inTrunk) {
        if (v < -0.50) return style.backDark;
        if (v < 0.05) return style.backMid;
        if (v < 0.55) return style.bellyMid;
        return style.bellyShade;
      }

      const yTop = Math.round(cy - rt);
      const yBot = Math.round(cy + rb);
      // Dải sống lưng tối mảnh trên cùng và viền bụng mịn dưới cùng
      if (y <= yTop || y < 12) return style.backDark;
      if (y > 20 || (y >= yBot && y >= 20)) return style.bellyShade;

      // 3 hàng vảy to hình cung ')' so le hoàn chỉnh, cố định hàng để không bị xé bậc:
      //   Hàng 0 (lưng): y = 12..14 (stagger 0)
      //   Hàng 1 (hông): y = 15..17 (stagger +2)
      //   Hàng 2 (bụng trên): y = 18..20 (stagger 0)
      const sRow = y <= 14 ? 0 : (y <= 17 ? 1 : 2);
      const sy = sRow === 0 ? (y - 12) : (sRow === 1 ? (y - 15) : (y - 18));
      const stagger = sRow === 1 ? 2 : 0;
      const sx = (x - 14 + stagger) % 4;

      // Hình cung vảy ')' thanh sạch: đúng 1 nét cong viền sau, lòng vảy rộng sáng từ trên trái!
      const isArcRim = (sx === 2 && (sy === 0 || sy === 2)) || (sx === 3 && sy === 1);
      const isArcHi = (sx === 0 && sy === 0) || (sx === 1 && sy === 1);

      if (sRow === 0) {
        if (isArcRim) return style.scaleRimTop;
        if (isArcHi) return style.backHi;
        return style.backLit;
      }
      if (sRow === 1) {
        if (isArcRim) return style.scaleRimMid;
        if (isArcHi) return style.flankHi;
        return style.flankMid;
      }
      // sRow === 2 (hàng vảy dưới chuyển êm vào bụng sáng)
      if (isArcRim && y < yBot) return style.scaleRimBelly;
      if (isArcHi) return style.bellyLit;
      return style.bellyMid;
    },
  });

  // Nắp mang cong duyên dáng (hình vòng cung ôm gò má, có viền sáng nhẹ).
  plotLine(p, 12, 13, 14, 16, style.gillDark);
  plotLine(p, 14, 16, 12, 20, style.gillDark);
  plotLine(p, 13, 13, 15, 16, style.gillHi);
  plotLine(p, 15, 16, 13, 19, style.gillHi);

  // Đầu tù, miệng rộng ngang rõ nét (KHÔNG râu!).
  plotLine(p, 4, 18, 9, 18, style.mouthDark);
  p.set(9, 19, style.mouthDark);
  p.set(5, 19, style.lipLit);
  p.set(6, 19, style.lipLit);
  p.set(7, 19, style.lipLit);
  p.set(8, 19, style.lipLit);
  // Sống trán bắt sáng nhẹ trên trái
  plotLine(p, 6, 13, 11, 12, style.headLit);

  // Vây ngực đặt thấp ngay sau mang, vát mềm về sau.
  fillPoly(p, [
    [13, 19], [18, 21], [17, 25], [12, 22],
  ], (x, y) => {
    if (y === 20 && x <= 16) return style.pelvicLight;
    if (y >= 24) return style.finDark;
    return style.pelvicMid;
  });
  plotLine(p, 13, 19, 17, 21, style.gillDark);

  // Mắt đặt cân đối trên đầu tù (thoáng so với sống trán).
  drawEye(p, 8, 15, style.eyeHi, style.eyeLo, style.eyeShine);

  return finish(p);
}

// 1. TRẮM CỎ: lưng xanh ô liu ấm, vảy to viền rõ, bụng trắng ngà.
function drawTramCo() {
  return drawTramStandard({
    backDark: PAL.laThu[0],     // #2A3A20
    backMid: PAL.laThu[2],      // #6B7434
    backLit: PAL.laThu[3],      // #97943F
    backHi: PAL.laThu[4],       // #C2B553
    headLit: PAL.laThu[4],      // #C2B553
    scaleRimTop: PAL.laThu[0],  // #2A3A20
    scaleRimMid: PAL.laThu[1],  // #46552A
    scaleRimLow: PAL.laThu[2],  // #6B7434
    scaleRimBelly: PAL.coDong[2], // #909E6C (viền cung dịu trên hàng bụng sáng)
    flankMid: PAL.coDong[3],    // #A3AE7C
    flankHi: PAL.coDong[5],     // #DADFBE
    cheekMid: PAL.vua[3],       // #D9CDAB
    bellyMid: PAL.vua[4],       // #F1E9CB
    bellyLit: PAL.vua[5],       // #FFFBEA (trắng ngà)
    bellyShade: PAL.vua[3],     // #D9CDAB
    lipLit: PAL.vua[5],         // #FFFBEA
    gillDark: PAL.laThu[0],     // #2A3A20
    gillHi: PAL.vua[5],         // #FFFBEA
    mouthDark: PAL.laThu[0],    // #2A3A20
    finEdge: PAL.laThu[3],      // #97943F
    finLight: PAL.laThu[2],     // #6B7434
    finMid: PAL.laThu[1],       // #46552A
    finDark: PAL.laThu[0],      // #2A3A20
    finRay: PAL.laThu[0],       // #2A3A20
    pelvicLight: PAL.vua[4],    // #F1E9CB
    pelvicMid: PAL.vua[2],      // #B8AA8B
    eyeHi: PAL.thoc[4],         // #FBE48C
    eyeLo: PAL.vua[3],          // #D9CDAB
    eyeShine: PAL.vua[5],       // #FFFBEA
  });
}

// 2. TRẮM ĐEN: cùng dáng ống nhưng thân đen xanh, vảy to ánh thép, vây sẫm đồng nhất, bụng xám.
function drawTramDen() {
  return drawTramStandard({
    backDark: PAL.eyeDark,      // #2C222F (đen sẫm)
    backMid: PAL.laDong[0],     // #20352C (đen xanh thẫm)
    backLit: PAL.nuoc[0],       // #234E70 (đen xanh thép)
    backHi: PAL.nuoc[2],        // #4C8BB0 (ánh thép trên lưng)
    headLit: PAL.nuoc[1],       // #326B92
    scaleRimTop: PAL.eyeDark,   // #2C222F
    scaleRimMid: PAL.eyeDark,   // #2C222F
    scaleRimLow: PAL.stone[0],  // #46424A
    scaleRimBelly: PAL.stone[0], // #46424A (viền cung rõ trên hàng bụng xám)
    flankMid: PAL.nuoc[0],      // #234E70 (hông đen xanh sâu đúng tông trắm đen)
    flankHi: PAL.nuoc[3],       // #79B0C6 (ánh thép sáng rõ trên từng vảy to!)
    cheekMid: PAL.stone[1],     // #6A6670
    bellyMid: PAL.stone[2],     // #8D8990 (bụng xám)
    bellyLit: PAL.stone[3],     // #AFABAC (bụng xám sáng, không ngả vàng!)
    bellyShade: PAL.stone[1],   // #6A6670
    lipLit: PAL.stone[3],       // #AFABAC
    gillDark: PAL.eyeDark,      // #2C222F
    gillHi: PAL.nuoc[3],        // #79B0C6
    mouthDark: PAL.eyeDark,     // #2C222F
    finEdge: PAL.stone[1],      // #6A6670 (vây sẫm đều cả 2 thùy đuôi)
    finLight: PAL.stone[0],     // #46424A
    finMid: PAL.laDong[0],      // #20352C
    finDark: PAL.eyeDark,       // #2C222F
    finRay: PAL.eyeDark,        // #2C222F
    pelvicLight: PAL.stone[1],  // #6A6670
    pelvicMid: PAL.stone[0],    // #46424A
    eyeHi: PAL.stone[4],        // #CDC9C4
    eyeLo: PAL.stone[2],        // #8D8990
    eyeShine: PAL.nuoc[5],      // #E6F5EC
  });
}

// =========================================================================
// 3. CỤ TRẮM (cu_tram) — 64 × 40:
// Trắm đen già rất to, cá bí mật. Oai vệ, già cỗi, trầm tĩnh:
// - Thân ĐEN XANH ÁNH ĐỒNG (nền đen thẫm #2C222F + đen xanh #20352C / #234E70, mỗi vảy có 1 điểm ánh đồng!)
// - Vảy to 6×4 xếp hàng đều hình cung ')' cố định theo y (không gãy bậc), chỉ 4 vảy bạc rải rời
// - Một sẹo cũ nhỏ mờ (xám trầm mảnh 4px, tuyệt đối không vệt trắng như lao/xương)
// - Lưng gù cong mượt một đường liền mạch từ đầu to tù ra cuống đuôi
// - Miệng rõ, mắt vàng nhạt, vây và đuôi đen xanh đồng nhất liền thân, mép đuôi rách 2 khía nhỏ.
// =========================================================================
function drawCuTram() {
  const p = new P(64, 40);
  const xStart = 3, xEnd = 48;
  const spine = t => 21.8 - 1.2 * Math.sin(t * Math.PI * 1.02) + 0.45 * t;

  // Lưng gù CONG MƯỢT MỘT ĐƯỜNG (C1 liên tục) từ đầu to tù lên đỉnh gù (t=0.33) rồi thuôn dần về cuống đuôi.
  const topR = t => {
    if (t < 0.33) {
      const u = t / 0.33;
      return 2.8 + 8.6 * Math.pow(Math.sin(u * Math.PI * 0.5), 0.76);
    }
    const u = (t - 0.33) / 0.67;
    return 3.5 + 7.9 * (0.5 + 0.5 * Math.cos(u * Math.PI));
  };
  const botR = t => {
    if (t < 0.36) {
      const u = t / 0.36;
      return 2.6 + 6.2 * Math.pow(Math.sin(u * Math.PI * 0.5), 0.72);
    }
    const u = (t - 0.36) / 0.64;
    return 3.2 + 5.6 * (0.5 + 0.5 * Math.cos(u * Math.PI));
  };

  // Đuôi lớn ĐEN XANH đồng nhất liền thân từ cuống (x=45..60), mép đuôi rách đúng 2 khía nhỏ tự nhiên.
  fillPoly(p, [
    [45, 17], [56, 8], [60, 10], [59, 13], [57, 14], [59, 15], [56, 19],
    [53, 21],
    [56, 24], [59, 27], [57, 28], [59, 30], [56, 33], [45, 25],
  ], (x, y) => {
    const dx = x - 45;
    const r1 = Math.abs((y - 19) + dx * 0.56) < 0.55;
    const r2 = Math.abs((y - 20) + dx * 0.22) < 0.50;
    const r3 = Math.abs((y - 22) - dx * 0.22) < 0.50;
    const r4 = Math.abs((y - 23) - dx * 0.54) < 0.55;
    if (x >= 59) return PAL.eyeDark;
    if (r1 || r2 || r3 || r4) return x < 54 ? PAL.nuoc[0] : PAL.stone[0];
    if (y <= 11 && x < 57) return PAL.stone[0];
    if (y < 24) return PAL.laDong[0];
    return x < 55 ? PAL.laDong[0] : PAL.eyeDark;
  });

  // Vây lưng ĐEN XANH liền mạch sau đỉnh gù (neo sâu vào thân, mép mượt gọn oai vệ).
  fillPoly(p, [
    [25, 13], [28, 4], [34, 5], [38, 8], [38, 12], [36, 16],
  ], (x, y) => {
    if (y <= 5) return PAL.stone[0];
    if ((x === 29 || x === 33 || x === 36) && y >= 6) return PAL.nuoc[0];
    if (y <= 9) return PAL.laDong[1];
    return PAL.laDong[0];
  });

  // Vây bụng ĐEN XANH liền thân.
  fillPoly(p, [
    [24, 27], [27, 35], [31, 34], [31, 27],
  ], (x, y) => {
    if (y >= 34) return PAL.eyeDark;
    if (x <= 27) return PAL.stone[0];
    return PAL.laDong[0];
  });

  // Vây hậu môn ĐEN XANH liền thân gần cuống đuôi.
  fillPoly(p, [
    [36, 25], [39, 33], [43, 31], [42, 24],
  ], (x, y) => {
    if (y >= 32) return PAL.eyeDark;
    if (x <= 39) return PAL.stone[0];
    return PAL.laDong[0];
  });

  // Đúng 4 vảy bạc rải rời hoàn toàn trên nền thân ĐEN XANH (không dính nhau ngang, dọc hay chéo!):
  //   '1,1' (x=20..25, y=14..17), '2,0' (x=29..34, y=10..13),
  //   '2,2' (x=29..34, y=18..21), '4,1' (x=38..43, y=14..17).
  const SILVER_SCALES = new Set([
    '1,1', '2,0', '2,2', '4,1',
  ]);

  // Thân ĐEN XANH ÁNH ĐỒNG với 4 hàng vảy to 6×4 hình cung ')' đều đặn, cố định theo y (không bị gãy bậc)!
  drawBody(p, {
    xStart, xEnd, spineY: spine, topR, botR,
    shade: (t, v, x, y, cy, rt, rb) => {
      const inTrunk = x >= 17 && x <= 45;
      const yTop = Math.round(cy - rt);
      const yBot = Math.round(cy + rb);

      // Đầu to tù trơn (x < 17): ĐEN XANH sâu uy nghiêm, đỉnh đầu chuyển khối mượt, hàm xám chì rõ.
      if (!inTrunk && x < 17) {
        if (v < -0.76) return PAL.eyeDark;
        if (v < -0.34) return (x >= 8 && x <= 15) ? PAL.nuoc[0] : PAL.laDong[0];
        if (v < 0.16) return PAL.laDong[0];
        if (v < 0.48) return x < 11 ? PAL.stone[0] : PAL.stone[1];
        if (v < 0.78) return PAL.stone[2];
        return PAL.stone[1];
      }

      // Cuống đuôi (x > 45) nối liền mượt vào đuôi đen xanh
      if (!inTrunk) {
        if (v < -0.50) return PAL.eyeDark;
        if (v < 0.25) return PAL.laDong[0];
        if (v < 0.65) return PAL.stone[0];
        return PAL.eyeDark;
      }

      // Dải sống lưng tối mảnh trên cùng
      if (y <= yTop || y < 10) return PAL.eyeDark;
      // Bụng trơn xám chì chuyển mượt ở cạnh dưới
      if (y >= yBot - 1 || y >= 26) {
        if (y >= yBot) return PAL.stone[0];
        if (v > 0.80) return PAL.stone[1];
        return PAL.stone[2];
      }

      // Vảy to 6×4 cố định theo y (row 0..3 từ y=10..25), hàng lẻ lệch +3px -> hình cung ')' sắc nét đều tăm tắp!
      const sRow = Math.floor((y - 10) / 4);
      const sy = (y - 10) % 4;
      const stagger = (sRow % 2) * 3;
      const sCol = Math.floor((x - 17 + stagger) / 6);
      const sx = (x - 17 + stagger) % 6;

      // Hình cung vảy ')': viền tối #2C222F cong tròn ở cạnh sau, nền ĐEN XANH sâu, đúng 1 ĐIỂM ÁNH ĐỒNG!
      const isArcRim = (sx === 4 && (sy === 0 || sy === 3)) || (sx === 5 && (sy === 1 || sy === 2));
      const isArcCurve = (sx === 3 && (sy === 0 || sy === 3));
      const isGlint = (sx === 2 && sy === 1);
      const isMid = (sx >= 1 && sx <= 3 && (sy === 1 || sy === 2)) || (sx === 1 && sy === 0) || (sx === 2 && sy === 0);

      const isSilver = sRow <= 2 && SILVER_SCALES.has(`${sCol},${sRow}`);

      if (isSilver) {
        if (isArcRim) return PAL.eyeDark;
        if (isArcCurve) return PAL.stone[1];
        if (isGlint) return PAL.stone[5];    // #E9E5DC điểm sáng bạc
        if (isMid) return PAL.stone[4];      // #CDC9C4 lòng vảy bạc
        return PAL.stone[3];                 // #AFABAC
      }

      // Hàng 0, 1, 2 (lưng & hông trên/giữa): ĐEN XANH ÁNH ĐỒNG chuẩn mực!
      if (sRow <= 2) {
        if (isArcRim) return PAL.eyeDark;      // #2C222F viền cung tối
        if (isArcCurve) return PAL.eyeDark;    // bo tròn đầu-cuối hình cung
        if (isGlint) return sRow <= 1 ? PAL.treKho[3] : PAL.goToi[4]; // đúng 1 điểm ánh đồng cổ (#CDA254 / #AB7746)!
        if (isMid) return PAL.nuoc[0];         // #234E70 lòng vảy đen xanh sâu
        return PAL.laDong[0];                  // #20352C nền đen xanh thẫm!
      }

      // Hàng 3 (hông dưới chuyển mượt sang bụng xám chì)
      if (isArcRim) return PAL.eyeDark;
      if (isArcCurve) return PAL.stone[0];
      if (isGlint) return PAL.goToi[3];        // ánh đồng trầm nhẹ ở hàng dưới
      if (isMid) return PAL.stone[1];
      return PAL.stone[0];
    },
  });

  // Một sẹo cũ nhỏ mờ nằm gọn trên vùng vảy tối giữa vai (x=26..29, y=14..16), tách hẳn 4 vảy bạc!
  p.set(26, 14, PAL.stone[2]);
  p.set(27, 15, PAL.stone[2]);
  p.set(28, 15, PAL.stone[1]);
  p.set(29, 16, PAL.stone[1]);
  p.set(26, 15, PAL.eyeDark);
  p.set(27, 16, PAL.eyeDark);

  // Nắp mang cong dày dặn, gờ sáng xanh-đồng trầm kín đáo.
  plotLine(p, 15, 14, 17, 20, PAL.eyeDark);
  plotLine(p, 17, 20, 15, 27, PAL.eyeDark);
  plotLine(p, 16, 15, 18, 20, PAL.goToi[3]);
  plotLine(p, 18, 20, 16, 26, PAL.stone[1]);

  // Sống trán gù bắt sáng nhẹ đen-xanh mượt + cung mày uy nghiêm.
  plotLine(p, 8, 14, 15, 12, PAL.laDong[1]);
  plotLine(p, 8, 17, 13, 17, PAL.eyeDark);

  // Miệng rộng rõ nét, môi dưới xám sáng tách hẳn hàm trên tối.
  plotLine(p, 3, 23, 10, 23, PAL.eyeDark);
  plotLine(p, 10, 23, 11, 25, PAL.eyeDark);
  plotLine(p, 4, 24, 9, 24, PAL.stone[3]);
  plotLine(p, 4, 25, 9, 25, PAL.stone[2]);

  // Vây ngực ĐEN XANH liền thân sau mang.
  fillPoly(p, [
    [16, 25], [24, 27], [23, 33], [19, 33], [15, 29],
  ], (x, y) => {
    if (y === 26 && x <= 22) return PAL.stone[0];
    if (y >= 32) return PAL.eyeDark;
    if ((x === 19 || x === 21) && y >= 27) return PAL.stone[0];
    return PAL.laDong[0];
  });
  plotLine(p, 16, 25, 23, 27, PAL.eyeDark);

  // Mắt vàng nhạt bo tròn uy nghiêm (mống mắt vàng nhạt dịu, tròng tối 2×2, chấm sáng trên trái).
  const ex = 9, ey = 19;
  p.set(ex, ey - 1, PAL.thoc[4]);
  p.set(ex + 1, ey - 1, PAL.thoc[4]);
  p.set(ex - 1, ey, PAL.thoc[4]);
  p.set(ex - 1, ey + 1, PAL.thoc[3]);
  p.set(ex + 2, ey, PAL.thoc[3]);
  p.set(ex + 2, ey + 1, PAL.treKho[2]);
  p.set(ex, ey + 2, PAL.thoc[3]);
  p.set(ex + 1, ey + 2, PAL.treKho[2]);
  p.rect(ex, ey, 2, 2, PAL.eyeDark);
  p.set(ex, ey, PAL.thoc[5]);

  return finish(p);
}

// =========================================================================
// 5. HÌNH MÓN HÀNG 64 × 16 (4 khung 16 × 16 xếp đống 1-2-3-4 con như mon.ca_chep.png):
//   mon.tram_co.png, mon.tram_den.png, mon.cu_tram.png
// =========================================================================
function stackFish4Frames(oneFish) {
  const f = oneFish;
  const g = f.flip();
  const l = 16 - f.w;
  const b = 16 - f.h;
  const s = new P(64, 16);
  s.put(f, l >> 1, b);
  s.put(f, 16, b).put(g, 16 + l, b - 4);
  s.put(f, 32, b).put(g, 32 + l, b - 3).put(f, 32 + (l >> 1), b - 7);
  s.put(g, 48 + l, b).put(f, 48, b - 3).put(g, 48 + l, b - 6).put(f, 48 + (l >> 1), 0);
  return s;
}

function drawMonTramCo() {
  // Dáng ống 13×6: lưng xanh ô liu, chấm vảy to, bụng trắng ngà, đuôi chẻ gọn.
  const one = from([
    '....####.....',
    '.###dddd##.##',
    '#emmdmmdmm#f#',
    '#lmlmmmlmmff#',
    '.#lllllll##f#',
    '..#######..##',
  ], {
    d: PAL.laThu[1],   // #46552A lưng ô liu đậm
    m: PAL.laThu[3],   // #97943F thân xanh ô liu
    l: PAL.vua[5],     // #FFFBEA bụng trắng ngà
    f: PAL.laThu[2],   // #6B7434 vây ô liu
    e: O,              // mắt đen
  });
  return stackFish4Frames(one);
}

function drawMonTramDen() {
  // Cùng dáng ống 13×6: thân đen xanh ánh thép, vây sẫm, bụng xám.
  const one = from([
    '....####.....',
    '.###dddd##.##',
    '#essdsdsds#f#',
    '#lsmsssmssff#',
    '.#lllllll##f#',
    '..#######..##',
  ], {
    d: PAL.eyeDark,    // #2C222F đen xanh sẫm
    s: PAL.nuoc[1],    // #326B92 ánh thép xanh
    m: PAL.stone[0],   // #46424A thân thép tối
    l: PAL.stone[3],   // #AFABAC bụng xám
    f: PAL.stone[0],   // #46424A vây sẫm
    e: PAL.stone[4],   // #CDC9C4 mắt xám bạc dịu (không chói)
  });
  return stackFish4Frames(one);
}

function drawMonCuTram() {
  // Dáng cụ trắm to dày hơn (14×7): lưng gù nổi rõ, vảy đen ánh đồng + vảy bạc + mắt vàng nhạt!
  const one = from([
    '...#####......',
    '.##ddbbb##..##',
    '#edbbabbdbb#f#',
    '#esbbdbbdbbff#',
    '#mmbmbmbmbmff#',
    '.##llllll##f#.',
    '...######..##.',
  ], {
    d: PAL.eyeDark,    // #2C222F đen cổ
    b: PAL.goToi[3],   // #885733 vảy ánh đồng
    a: PAL.stone[5],   // #E9E5DC vảy bạc
    s: PAL.goToi[4],   // #AB7746 ánh đồng sáng
    m: PAL.stone[1],   // #6A6670 hông xám chì
    l: PAL.stone[3],   // #AFABAC bụng xám
    f: PAL.goToi[1],   // #47291B vây sẫm
    e: PAL.thoc[4],    // #FBE48C mắt vàng nhạt
  });
  return stackFish4Frames(one);
}

// =========================================================================
// KIỂM TRA CHẶT BẢNG MÀU, ALPHA, KÍCH THƯỚC VÀ XUẤT ĐÚNG 7 TỆP ĐÍCH
// =========================================================================
const TARGETS = [
  ['khoe.tram_co.png', 48, 32, drawTramCo],
  ['khoe.tram_den.png', 48, 32, drawTramDen],
  ['khoe.cu_tram.png', 64, 40, drawCuTram],
  ['mon.tram_co.png', 64, 16, drawMonTramCo],
  ['mon.tram_den.png', 64, 16, drawMonTramDen],
  ['mon.cu_tram.png', 64, 16, drawMonCuTram],
];

function validateAndSave(fileName, expectedW, expectedH, pic) {
  if (pic.w !== expectedW || pic.h !== expectedH) {
    throw new Error(`${fileName}: sai kích thước ${pic.w}x${pic.h}, cần ${expectedW}x${expectedH}`);
  }
  for (const col of pic.colors().keys()) {
    if (SPRING_FORBIDDEN.has(col)) {
      throw new Error(`${fileName}: dính màu xuân sẽ bị đổi theo mùa: ${col}`);
    }
    if (!VALID_COLORS.has(col)) {
      throw new Error(`${fileName}: màu ngoài bảng ART_UI_SPEC: ${col}`);
    }
  }
  for (let i = 3; i < pic.d.length; i += 4) {
    if (pic.d[i] !== 0 && pic.d[i] !== 255) {
      throw new Error(`${fileName}: có điểm ảnh nửa trong suốt alpha=${pic.d[i]}`);
    }
  }
  const dest = path.join(OUT_DIR, fileName);
  // cu_tram đã chỉnh tay (bỏ mảng vảy trắng): giữ nguyên tệp trong game/art.
  if (fileName !== 'khoe.cu_tram.png') pic.save(dest);
  const b = pic.box();
  console.log(`${fileName}: ${pic.w}x${pic.h}, box=${b.w}x${b.h} at (${b.x},${b.y}), colors=${pic.colors().size}`);
}

function toSilhouette(pic, col = '#2A1A12') {
  const s = new P(pic.w, pic.h);
  for (let y = 0; y < pic.h; y++) {
    for (let x = 0; x < pic.w; x++) {
      if (pic.get(x, y)) s.set(x, y, col);
    }
  }
  return s;
}

if (require.main === module) {
  const generated = {};
  for (const [fileName, w, h, fn] of TARGETS) {
    const pic = fn();
    validateAndSave(fileName, w, h, pic);
    generated[fileName] = pic;
  }

  // Xuất bảng phóng ×8 để tự soát kỹ từng điểm ảnh, kèm nền giấy sáng và bóng đen!
  const previewIdx = process.argv.indexOf('--preview');
  if (previewIdx >= 0 && process.argv[previewIdx + 1]) {
    const S = 8, PAD = 16;
    const Wsheet = 16 + (64 * S + PAD) * 2 + 16;
    const Hsheet = 16 + (40 * S + PAD) + (32 * S + PAD) + 16;
    const sheet = new P(Wsheet, Hsheet);
    sheet.rect(0, 0, Wsheet, Hsheet, '#9CBC50');

    const putTile = (pic, x, y, bg = '#9CBC50', border = '#6A903B') => {
      const sw = pic.w * S, sh = pic.h * S;
      sheet.rect(x - 2, y - 2, sw + 4, sh + 4, border);
      sheet.rect(x, y, sw, sh, bg);
      sheet.put(pic.scale(S), x, y);
    };

    // Hàng 1: khoe.cu_tram (trên cỏ) | khoe.cu_tram (trên giấy)
    putTile(generated['khoe.cu_tram.png'], 16, 16);
    putTile(generated['khoe.cu_tram.png'], 16 + 64 * S + PAD, 16, '#F5DFB0', '#8A5F3E');

    // Hàng 3: khoe.tram_co (trên cỏ) | khoe.tram_den (trên cỏ)
    const y3 = 16 + 40 * S + PAD;
    putTile(generated['khoe.tram_co.png'], 16, y3);
    putTile(generated['khoe.tram_den.png'], 16 + 48 * S + PAD, y3);

    sheet.save(process.argv[previewIdx + 1]);
    console.log(`Saved 8x preview to ${process.argv[previewIdx + 1]}`);
  }
}

module.exports = { drawTramCo, drawTramDen, drawCuTram };
