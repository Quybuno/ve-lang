// Vẽ 4 hình vùng bản đồ giấy (144 x 96) cùng nét mực nho + màu nước nhạt với ban_do_giay.lang_cu.png:
// - ban_do_giay.pho_cho.png       đặt ở (40, 160)
// - ban_do_giay.doi_tre.png       đặt ở (248, 36)
// - ban_do_giay.bai_song.png      đặt ở (328, 280)
// - ban_do_giay.dong_ben_song.png đặt ở (472, 160)
// Chạy: node art_src/ve/ban_do_vung.js [round_tag]

const fs = require('fs');
const path = require('path');
const P = require('../../tools/hinh/png.js');
const M = require('../../tools/hinh/mau.js');

const ROOT = path.join(__dirname, '../..');
const ART = path.join(ROOT, 'game/art');
const SOAT = path.join(ROOT, 'art_src/soat');
fs.mkdirSync(SOAT, { recursive: true });

const PAL = {
  coXuan: M.co,
  coHa:   '#3E7A3B #559243 #6CA94A #83BB54 #A4CF69 #CDE794'.split(' '),
  coThu:  '#77782E #95933A #B1AA46 #C4BB55 #D9CE70 #EFE6A0'.split(' '),
  coDong: '#5F7350 #788A5E #909E6C #A3AE7C #BAC395 #DADFBE'.split(' '),
  laXuan: M.la,
  laHa:   M.laHa,
  laThu:  '#2A3A20 #46552A #6B7434 #97943F #C2B553 #E6DA84'.split(' '),
  laDong: '#20352C #34503E #4E6B50 #6E8A63 #98AD80 #C6D3A8'.split(' '),
  luaXuan:'#24491F #35692A #4F8D30 #74B43A #A2D24C #D8F07E'.split(' '),
  luaHa:  '#1D4A24 #2A6A2C #3F8C35 #5FAE3F #8CCB4E #C6EA7C'.split(' '),
  luaThu: '#8A5A1E #B07A28 #D09A36 #E6B94C #F4D673 #FFF0B0'.split(' '),
  nuocRuong: '#4E7A64 #6A9A84 #8DB8A0 #B0D2B8 #D8EBD0'.split(' '),
  datLuong:  '#4A332B #63453A #7C5848 #946D58 #AE8870'.split(' '),
  rauDong:   '#24503F #3D7050 #639A64 #96C480 #CBE8AE'.split(' '),
  dat: M.dat, gach: M.gach, nuoc: M.nuoc, ngoi: M.ngoi, tranh: M.tranh,
  voi: M.voi, vach: M.vach, go: M.go, goToi: M.goToi, tre: M.tre,
  treKho: M.treKho, stone: M.stone, vua: M.vua, thoc: M.thoc, da: M.da,
  nonLa: '#865A2B #BD8A45 #E2B765 #F7DC97 #FFF3CB'.split(' '),
  toc: ['#2C222F', '#6F463C', '#A35A36'],
  ao: ['#3F5A8C', '#4A8A58', '#B9373A', '#CC8D38', '#6B4336'],
  vien: M.vien[0],
};

const VALID = new Set([PAL.vien]);
for (const v of Object.values(PAL)) if (Array.isArray(v)) v.forEach(c => VALID.add(c));

const VUA = PAL.vua, TK = PAL.treKho, GT = PAL.goToi, GO = PAL.go;
const NUOC = PAL.nuoc, NR = PAL.nuocRuong, NGOI = PAL.ngoi, GACH = PAL.gach;
const TRANH = PAL.tranh, VOI = PAL.voi, VACH = PAL.vach, DAT = PAL.dat;
const LA = PAL.laXuan, LD = PAL.laDong, CO = PAL.coXuan, CD = PAL.coDong, CT = PAL.coThu;
const TRE = PAL.tre, THOC = PAL.thoc, STONE = PAL.stone, NON = PAL.nonLa;
const DO_GAO = '#B9373A';

const REGION_RECTS = {
  pho_cho:       { x: 40,  y: 160 },
  lang_cu:       { x: 248, y: 160 },
  doi_tre:       { x: 248, y: 36  },
  bai_song:      { x: 328, y: 280 },
  dong_ben_song: { x: 472, y: 160 },
};

const clamp = (v, lo, hi) => (v < lo ? lo : v > hi ? hi : v);
const lerp = (a, b, t) => a + (b - a) * t;
const smoothstep = (e0, e1, x) => { const t = clamp((x - e0) / (e1 - e0), 0, 1); return t * t * (3 - 2 * t); };

function hash2(x, y, seed = 0) {
  let n = Math.imul(x | 0, 374761393) + Math.imul(y | 0, 668265263) + Math.imul(seed | 0, 1442695041);
  n = (n ^ (n >>> 13)) >>> 0;
  n = Math.imul(n, 1274126177) >>> 0;
  return ((n ^ (n >>> 16)) >>> 0) / 4294967295;
}
function vnoise(x, y, seed = 0) {
  const xi = Math.floor(x), yi = Math.floor(y);
  const xf = x - xi, yf = y - yi;
  const u = xf * xf * (3 - 2 * xf), v = yf * yf * (3 - 2 * yf);
  return lerp(
    lerp(hash2(xi, yi, seed), hash2(xi + 1, yi, seed), u),
    lerp(hash2(xi, yi + 1, seed), hash2(xi + 1, yi + 1, seed), u),
    v
  );
}

function validate(name, p) {
  if (p.w !== 144 || p.h !== 96) throw new Error(`${name}: ${p.w}x${p.h}`);
  for (let y = 0; y < 96; y++) {
    for (let x = 0; x < 144; x++) {
      const i = (y * 144 + x) * 4;
      const a = p.d[i + 3];
      if (a !== 0 && a !== 255) throw new Error(`${name} (${x},${y}) alpha=${a}`);
      if (a === 255) {
        const c = p.get(x, y);
        if (!VALID.has(c)) throw new Error(`${name} (${x},${y}) invalid ${c}`);
      }
    }
  }
}

function dotBrush(p, cx, cy, r, c) {
  const ix = Math.round(cx), iy = Math.round(cy);
  if (r <= 0.55) { p.set(ix, iy, c); return; }
  const lim = Math.ceil(r);
  for (let dy = -lim; dy <= lim; dy++)
    for (let dx = -lim; dx <= lim; dx++)
      if (dx * dx + dy * dy <= r * r + 0.15) p.set(ix + dx, iy + dy, c);
}

function brushPolyline(p, pts, opts = {}) {
  const {
    color = GT[1], dryColor = GT[2], minW = 0.5, maxW = 1.1,
    taper = 0.18, dry = 0.14, seed = 1, stepPx = 0.5,
  } = opts;
  if (pts.length < 2) return;
  const segLens = [];
  let total = 0;
  for (let i = 0; i < pts.length - 1; i++) {
    const l = Math.hypot(pts[i + 1][0] - pts[i][0], pts[i + 1][1] - pts[i][1]);
    segLens.push(l); total += l;
  }
  if (total < 0.001) return;
  let dist = 0;
  for (let i = 0; i < pts.length - 1; i++) {
    const [x0, y0] = pts[i], [x1, y1] = pts[i + 1];
    const l = segLens[i], steps = Math.max(1, Math.ceil(l / stepPx));
    for (let s = 0; s <= steps; s++) {
      const f = s / steps, x = lerp(x0, x1, f), y = lerp(y0, y1, f);
      const t = (dist + f * l) / total;
      let env = 1.0;
      if (taper > 0) {
        if (t < taper) env = smoothstep(0, taper, t);
        else if (t > 1 - taper) env = smoothstep(1, 1 - taper, t);
      }
      const wave = vnoise(t * 7.5 + seed * 1.7, seed * 0.37, seed + 13);
      const dryVal = vnoise(t * 16.0 + seed * 2.3, seed * 0.91, seed + 47);
      if (dry > 0 && dryVal < dry && t > 0.08 && t < 0.92) continue;
      const w = lerp(minW, maxW, env * (0.45 + 0.55 * wave));
      const c = (dryVal < dry + 0.14 || env < 0.35) ? dryColor : color;
      dotBrush(p, x, y, w * 0.55, c);
    }
    dist += l;
  }
}

function quadPts(x0, y0, cx, cy, x1, y1, n = 22) {
  const out = [];
  for (let i = 0; i <= n; i++) {
    const t = i / n, mt = 1 - t;
    out.push([mt * mt * x0 + 2 * mt * t * cx + t * t * x1, mt * mt * y0 + 2 * mt * t * cy + t * t * y1]);
  }
  return out;
}

function fillPoly(p, pts, colorFn) {
  let minY = 1e9, maxY = -1e9;
  for (const [, y] of pts) { minY = Math.min(minY, Math.floor(y)); maxY = Math.max(maxY, Math.ceil(y)); }
  minY = Math.max(0, minY); maxY = Math.min(p.h - 1, maxY);
  for (let y = minY; y <= maxY; y++) {
    const xs = [];
    for (let i = 0; i < pts.length; i++) {
      const [x1, y1] = pts[i], [x2, y2] = pts[(i + 1) % pts.length];
      if ((y1 <= y && y2 > y) || (y2 <= y && y1 > y)) xs.push(x1 + ((y - y1) * (x2 - x1)) / (y2 - y1));
    }
    xs.sort((a, b) => a - b);
    for (let k = 0; k + 1 < xs.length; k += 2) {
      const a = Math.max(0, Math.ceil(xs[k])), b = Math.min(p.w - 1, Math.floor(xs[k + 1]));
      for (let x = a; x <= b; x++) {
        const c = typeof colorFn === 'function' ? colorFn(x, y) : colorFn;
        if (c) p.set(x, y, c);
      }
    }
  }
}

function fillOrganicBlob(p, cx, cy, rx, ry, colorFn, opts = {}) {
  const { wobble = 0.14, freq = 3.2, seed = 1 } = opts;
  const x0 = Math.max(0, Math.floor(cx - rx * (1 + wobble) - 2));
  const x1 = Math.min(p.w - 1, Math.ceil(cx + rx * (1 + wobble) + 2));
  const y0 = Math.max(0, Math.floor(cy - ry * (1 + wobble) - 2));
  const y1 = Math.min(p.h - 1, Math.ceil(cy + ry * (1 + wobble) + 2));
  for (let y = y0; y <= y1; y++) {
    for (let x = x0; x <= x1; x++) {
      const dx = (x - cx) / rx, dy = (y - cy) / ry;
      const ang = Math.atan2(dy, dx);
      const rMod = 1 + wobble * (Math.sin(ang * freq + seed * 1.7) * 0.55 + Math.cos(ang * (freq + 1.8) - seed * 2.1) * 0.45);
      const d = Math.hypot(dx, dy) / rMod;
      if (d <= 1.0) {
        const c = typeof colorFn === 'function' ? colorFn(x, y, d, dx, dy) : colorFn;
        if (c) p.set(x, y, c);
      }
    }
  }
}

function strokeOrganicBlob(p, cx, cy, rx, ry, opts = {}) {
  const { wobble = 0.14, freq = 3.2, seed = 1, a0 = 0, a1 = Math.PI * 2, steps = 44, ...brushOpts } = opts;
  const pts = [];
  for (let i = 0; i <= steps; i++) {
    const ang = lerp(a0, a1, i / steps);
    const rMod = 1 + wobble * (Math.sin(ang * freq + seed * 1.7) * 0.55 + Math.cos(ang * (freq + 1.8) - seed * 2.1) * 0.45);
    pts.push([cx + Math.cos(ang) * rx * rMod, cy + Math.sin(ang) * ry * rMod]);
  }
  brushPolyline(p, pts, { seed, ...brushOpts });
}

function inkGrassTuft(p, x, y, scale = 1, c1 = GT[2], c2 = GT[3], seed = 1) {
  const h = Math.round(3.5 * scale);
  brushPolyline(p, [[x - 2 * scale, y], [x - 3 * scale, y - h + 1]], { color: c2, dryColor: c2, minW: 0.45, maxW: 0.65, dry: 0, seed });
  brushPolyline(p, [[x, y], [x + 0.5, y - h - 1]], { color: c1, dryColor: c2, minW: 0.5, maxW: 0.75, dry: 0, seed: seed + 3 });
  brushPolyline(p, [[x + 2 * scale, y], [x + 3.2 * scale, y - h + 1]], { color: c2, dryColor: c2, minW: 0.45, maxW: 0.65, dry: 0, seed: seed + 7 });
}

function drawInkThatchHouse(p, cx, by, opts = {}) {
  const { w = 22, wallH = 6, roofH = 8, seed = 1, flip = false } = opts;
  const hw = w >> 1, roofTopY = by - wallH - roofH, eaveY = by - wallH, topW = Math.round(hw * 0.55);
  fillPoly(p, [[cx - hw + 2, eaveY], [cx + hw - 2, eaveY], [cx + hw - 2, by], [cx - hw + 2, by]],
    (x, y) => y <= eaveY + 1 ? VACH[3] : (x < cx + 2 ? VACH[5] : VACH[4]));
  const doorX = cx + (flip ? 2 : -3);
  p.rect(doorX, by - 5, 4, 5, GT[2]);
  p.rect(doorX + 1, by - 4, 2, 4, GT[1]);
  brushPolyline(p, [[cx - hw + 2, eaveY + 1], [cx - hw + 2, by], [cx + hw - 2, by], [cx + hw - 2, eaveY + 1]],
    { color: GT[1], dryColor: GT[2], minW: 0.5, maxW: 0.85, taper: 0.05, dry: 0.1, seed: seed + 2 });
  fillPoly(p, [[cx - topW, roofTopY], [cx + topW, roofTopY], [cx + hw + 1, eaveY + 1], [cx - hw - 1, eaveY + 1]],
    (x, y) => {
      const t = (y - roofTopY) / Math.max(1, roofH), side = (x - cx) / Math.max(1, hw);
      if (t > 0.82) return TRANH[3];
      return side < 0.15 ? TRANH[5] : side < 0.58 ? TRANH[4] : TRANH[3];
    });
  for (let i = -2; i <= 2; i++) {
    brushPolyline(p, [[cx + i * topW * 0.44, roofTopY + 2], [cx + i * hw * 0.46, eaveY]],
      { color: GT[3], dryColor: TRANH[2], minW: 0.45, maxW: 0.6, taper: 0.1, dry: 0.25, seed: seed + i * 5 });
  }
  brushPolyline(p, [[cx - hw - 1, eaveY + 1], [cx - topW, roofTopY], [cx + topW, roofTopY], [cx + hw + 1, eaveY + 1]],
    { color: GT[1], dryColor: GT[2], minW: 0.6, maxW: 1.05, taper: 0.08, dry: 0.08, seed: seed + 11 });
  brushPolyline(p, [[cx - hw - 1, eaveY + 1], [cx + hw + 1, eaveY + 1]],
    { color: GT[1], dryColor: GT[2], minW: 0.55, maxW: 0.9, taper: 0.05, dry: 0.12, seed: seed + 17 });
}

function drawInkTileHouse(p, cx, by, opts = {}) {
  const { w = 26, wallH = 8, roofH = 9, seed = 1, openShop = true } = opts;
  const hw = w >> 1, roofTopY = by - wallH - roofH, eaveY = by - wallH, topW = Math.round(hw * 0.72);
  fillPoly(p, [[cx - hw + 2, eaveY], [cx + hw - 2, eaveY], [cx + hw - 2, by], [cx - hw + 2, by]],
    (x, y) => y <= eaveY + 1 ? VOI[2] : (x < cx + 3 ? VOI[5] : VOI[4]));
  if (openShop) {
    p.rect(cx - 5, by - 5, 10, 5, GT[2]);
    p.rect(cx - 4, by - 4, 8, 4, GT[1]);
    p.rect(cx - 5, by - 6, 10, 1, GO[3]);
  } else {
    p.rect(cx - 2, by - 5, 4, 5, GT[2]);
    p.rect(cx - 1, by - 4, 2, 4, GT[1]);
  }
  brushPolyline(p, [[cx - hw + 2, eaveY + 1], [cx - hw + 2, by], [cx + hw - 2, by], [cx + hw - 2, eaveY + 1]],
    { color: GT[1], dryColor: GT[2], minW: 0.5, maxW: 0.85, taper: 0.05, dry: 0.1, seed: seed + 3 });
  fillPoly(p, [[cx - topW, roofTopY], [cx + topW, roofTopY], [cx + hw + 1, eaveY + 1], [cx - hw - 1, eaveY + 1]],
    (x, y) => {
      const side = (x - cx) / Math.max(1, hw), t = (y - roofTopY) / Math.max(1, roofH);
      if (t > 0.82) return NGOI[2];
      return side < 0.05 ? NGOI[5] : side < 0.55 ? NGOI[4] : NGOI[3];
    });
  for (let i = -3; i <= 3; i++) {
    brushPolyline(p, [[cx + i * topW * 0.31, roofTopY + 1], [cx + i * hw * 0.32, eaveY]],
      { color: NGOI[2], dryColor: GT[3], minW: 0.4, maxW: 0.55, taper: 0.05, dry: 0.22, seed: seed + i * 7 });
  }
  p.rect(cx - topW, roofTopY - 1, topW * 2 + 1, 2, VUA[4]);
  brushPolyline(p, [[cx - hw - 1, eaveY + 1], [cx - topW, roofTopY], [cx + topW, roofTopY], [cx + hw + 1, eaveY + 1]],
    { color: GT[1], dryColor: GT[2], minW: 0.6, maxW: 1.05, taper: 0.06, dry: 0.06, seed: seed + 13 });
  brushPolyline(p, [[cx - hw - 1, eaveY + 1], [cx + hw + 1, eaveY + 1]],
    { color: GT[1], dryColor: GT[2], minW: 0.55, maxW: 0.9, taper: 0.05, dry: 0.1, seed: seed + 19 });
}

// ============================================================================
// 1. PHỐ CHỢ (Vòng 3): ban_do_giay.pho_cho.png (144 x 96)
// Sửa từ vòng 2:
// - Bỏ mảng vũng sáng dưới cổng chợ -> thay bằng vệt đường gạch ấm thanh thoát ăn khớp đường sang Làng cũ
// - Giãn dãy 3 nhà phố ngói sang phải 4 px để đầu đao mái cổng chợ thoáng sạch hoàn toàn
// - Thêm chi tiết nón lá & mẹt hàng trước lều chợ tạo không khí phiên chợ quê sống động
// ============================================================================
function drawPhoCho() {
  const p = new P(144, 96);

  // Vệt đường gạch phố huyện mảnh mềm nối qua cổng chợ ra mép phải (y≈52 ăn khớp đường sang Làng cũ!)
  brushPolyline(p, quadPts(20, 77, 74, 74, 136, 53, 28), { color: GT[3], dryColor: GACH[4], minW: 0.5, maxW: 0.85, dry: 0.28, seed: 701 });
  brushPolyline(p, quadPts(38, 82, 92, 78, 132, 61, 24), { color: GT[3], dryColor: VACH[3], minW: 0.45, maxW: 0.7, dry: 0.36, seed: 703 });
  for (const [gx, gy] of [[48, 76], [62, 74], [76, 73], [90, 70], [104, 65], [116, 60], [126, 55]]) {
    brushPolyline(p, [[gx, gy], [gx + 4, gy - 1]], { color: GACH[3], dryColor: GACH[4], minW: 0.45, maxW: 0.65, dry: 0, seed: gx });
  }

  // Dãy 3 nhà phố mái ngói xếp bậc thoáng sạch bên phải cổng chợ
  drawInkTileHouse(p, 102, 34, { w: 23, wallH: 7, roofH: 8, seed: 709, openShop: false });
  drawInkTileHouse(p, 121, 44, { w: 23, wallH: 8, roofH: 8, seed: 711, openShop: true });
  drawInkTileHouse(p, 131, 56, { w: 21, wallH: 7, roofH: 8, seed: 717, openShop: true });

  // Lều chợ mái tranh bày mẹt hàng & đôi nón lá ở góc dưới phải
  drawInkThatchHouse(p, 109, 79, { w: 20, wallH: 6, roofH: 7, seed: 721 });
  fillOrganicBlob(p, 99, 81, 3.2, 1.8, (x, y, d) => d < 0.6 ? THOC[4] : TK[3], { wobble: 0.05, seed: 723 });
  fillOrganicBlob(p, 109, 82, 3.0, 1.7, (x, y, d) => d < 0.6 ? CO[4] : TK[3], { wobble: 0.05, seed: 725 });
  fillOrganicBlob(p, 118, 80, 2.8, 1.6, (x, y, d) => d < 0.6 ? GACH[4] : TK[3], { wobble: 0.05, seed: 727 });
  // Một chiếc nón lá nhỏ bày bên lều chợ (x=91, y=77)
  fillPoly(p, [[91, 74], [95, 78], [87, 78]], (x, y) => x <= 91 ? NON[3] : NON[2]);
  brushPolyline(p, [[87, 78], [91, 74], [95, 78], [87, 78]], { color: GT[2], dryColor: GT[2], minW: 0.4, maxW: 0.6, dry: 0, seed: 729 });

  // CÂY GẠO HOA ĐỎ cổ thụ bên trái
  fillPoly(p, [[29, 19], [34, 19], [35, 58], [43, 73], [35, 71], [31, 74], [27, 71], [19, 73], [27, 58]],
    (x, y) => x < 31 ? VUA[3] : x < 34 ? STONE[3] : VUA[1]);
  brushPolyline(p, [[29, 19], [27, 58], [19, 73]], { color: GT[1], dryColor: GT[2], minW: 0.7, maxW: 1.25, dry: 0.06, seed: 731 });
  brushPolyline(p, [[34, 19], [35, 58], [43, 73]], { color: GT[1], dryColor: GT[2], minW: 0.7, maxW: 1.25, dry: 0.06, seed: 733 });
  brushPolyline(p, [[31, 28], [30, 62], [28, 72]], { color: GT[2], dryColor: VUA[1], minW: 0.45, maxW: 0.75, dry: 0.2, seed: 735 });
  brushPolyline(p, [[33, 48], [35, 65], [37, 71]], { color: GT[2], dryColor: VUA[1], minW: 0.45, maxW: 0.7, dry: 0.22, seed: 736 });

  const gaoBranches = [
    [[28, 49], [18, 45], [9, 41]],
    [[35, 48], [45, 44], [52, 40]],
    [[28, 37], [18, 32], [11, 27]],
    [[34, 36], [44, 31], [50, 26]],
    [[29, 26], [21, 20], [16, 15]],
    [[33, 25], [41, 19], [46, 14]],
    [[31, 20], [31, 11]],
  ];
  gaoBranches.forEach((b, i) =>
    brushPolyline(p, b, { color: GT[1], dryColor: GT[2], minW: 0.7, maxW: 1.25, taper: 0.14, dry: 0.05, seed: 740 + i })
  );
  for (const [lx, ly, rx, ry] of [[15, 42, 6, 3.2], [45, 41, 5.5, 3.0], [19, 18, 5, 3.0], [42, 18, 5, 3.0], [31, 13, 6.5, 3.5]]) {
    fillOrganicBlob(p, lx, ly, rx, ry, (x, y, d, dx, dy) => dy < 0 ? CO[4] : LD[3], { wobble: 0.16, seed: lx + ly });
  }
  const blossoms = [
    [10, 40, 3.6], [17, 43, 3.8], [23, 46, 3.2],
    [42, 44, 3.3], [49, 41, 3.6], [53, 38, 2.9],
    [12, 26, 3.5], [19, 30, 3.8], [25, 34, 3.1],
    [39, 33, 3.3], [46, 29, 3.6], [50, 25, 3.0],
    [16, 15, 3.2], [23, 18, 3.5], [31, 10, 4.0], [31, 17, 3.2],
    [40, 18, 3.4], [46, 14, 3.1], [32, 27, 3.0],
  ];
  for (const [bx, by, br] of blossoms) {
    fillOrganicBlob(p, bx, by, br, br * 0.82, (x, y, d, dx, dy) => d < 0.35 ? NGOI[4] : (dx + dy < 0 ? NGOI[3] : DO_GAO),
      { wobble: 0.2, freq: 5, seed: bx * 7 + by });
    p.set(Math.round(bx), Math.round(by), NGOI[5]);
  }
  for (const [fx, fy] of [[18, 75], [25, 77], [37, 75], [43, 73]]) {
    p.set(fx, fy, DO_GAO); p.set(fx + 1, fy, NGOI[4]);
  }

  // CỔNG CHỢ lớn ở trung tâm (thoáng hoàn toàn với dãy nhà bên phải)
  const gx = 69;
  for (const side of [-1, 1]) {
    const px0 = side < 0 ? gx - 18 : gx + 9;
    p.rect(px0 - 1, 69, 11, 5, GACH[3]);
    p.rect(px0 - 1, 69, 11, 1, GACH[4]);
    p.rect(px0, 47, 9, 22, side < 0 ? VOI[5] : VOI[4]);
    p.rect(px0 + 7, 47, 2, 22, VOI[3]);
    p.rect(px0 + 2, 51, 5, 14, VUA[4]);
    p.rect(px0 + 3, 53, 3, 10, GACH[3]);
    p.rect(px0 + 4, 54, 1, 8, VOI[4]);
    brushPolyline(p, [[px0, 47], [px0, 73], [px0 + 9, 73], [px0 + 9, 47]],
      { color: GT[1], dryColor: GT[2], minW: 0.65, maxW: 1.05, taper: 0.05, dry: 0.08, seed: 760 + side });
  }
  p.rect(gx - 9, 47, 18, 7, VOI[4]);
  p.rect(gx - 7, 48, 14, 5, NGOI[2]);
  for (const dx of [-4, 0, 4]) { p.set(gx + dx, 50, VOI[5]); p.set(gx + dx, 51, THOC[4]); }
  brushPolyline(p, [[gx - 18, 47], [gx + 18, 47]], { color: GT[1], dryColor: GT[2], minW: 0.65, maxW: 1.0, dry: 0.05, seed: 765 });
  brushPolyline(p, [[gx - 9, 54], [gx + 9, 54]], { color: GT[1], dryColor: GT[2], minW: 0.6, maxW: 0.95, dry: 0.05, seed: 766 });

  fillPoly(p, [[gx - 14, 33], [gx + 14, 33], [gx + 24, 47], [gx - 24, 47]], (x, y) => {
    const side = (x - gx) / 24, t = (y - 33) / 14;
    if (t > 0.85) return NGOI[2];
    return side < -0.1 ? NGOI[5] : side < 0.45 ? NGOI[4] : NGOI[3];
  });
  for (let i = -4; i <= 4; i++) {
    brushPolyline(p, [[gx + i * 3.1, 34], [gx + i * 5.0, 46]],
      { color: NGOI[2], dryColor: GT[3], minW: 0.45, maxW: 0.65, dry: 0.2, seed: 770 + i });
  }
  p.rect(gx - 14, 31, 29, 2, VUA[5]);
  p.rect(gx - 2, 29, 5, 3, VUA[5]);
  brushPolyline(p, [[gx - 26, 45], [gx - 24, 47], [gx - 14, 32], [gx - 2, 32], [gx, 29], [gx + 2, 32], [gx + 14, 32], [gx + 24, 47], [gx + 26, 45]],
    { color: GT[1], dryColor: GT[2], minW: 0.7, maxW: 1.15, taper: 0.06, dry: 0.06, seed: 781 });
  brushPolyline(p, [[gx - 25, 47], [gx + 25, 47]], { color: GT[1], dryColor: GT[2], minW: 0.65, maxW: 1.0, dry: 0.08, seed: 783 });

  inkGrassTuft(p, 13, 68, 0.9, GT[2], GT[3], 791);
  inkGrassTuft(p, 134, 75, 0.9, GT[2], GT[3], 793);
  inkGrassTuft(p, 85, 22, 0.85, GT[2], GT[3], 795);

  validate('ban_do_giay.pho_cho', p);
  return p;
}

// ============================================================================
// 2. ĐỒI TRE (Vòng 3): ban_do_giay.doi_tre.png (144 x 96)
// Sửa từ vòng 2:
// - Viền sống đồi đi ĐÚNG SÁT VÒM TRÊN của từng khối đồi bằng strokeOrganicBlob (không cắt ngang giữa thân đồi!)
// - Lá tre vẽ mảng gọn gàng (dry=0), mũi nhọn xanh mướt, không chấm vụn
// ============================================================================
function drawDoiTre() {
  const p = new P(144, 96);

  function drawBambooCulm(x0, y0, x1, y1, bow, stemMain, stemLit, seed) {
    const cx = (x0 + x1) * 0.5 + bow, cy = (y0 + y1) * 0.5;
    const pts = quadPts(x0, y0, cx, cy, x1, y1, 22);
    brushPolyline(p, pts, { color: stemMain, dryColor: stemLit, minW: 1.25, maxW: 1.75, taper: 0.08, dry: 0, seed });
    const litPts = pts.map(([x, y]) => [x - 0.6, y]);
    brushPolyline(p, litPts, { color: stemLit, dryColor: stemMain, minW: 0.45, maxW: 0.65, taper: 0.12, dry: 0, seed: seed + 1 });
    for (let k = 4; k < pts.length - 3; k += 4) {
      const [nx, ny] = pts[k];
      p.set(Math.round(nx - 1), Math.round(ny), LA[0]);
      p.set(Math.round(nx), Math.round(ny), TRE[0]);
      p.set(Math.round(nx + 1), Math.round(ny), TRE[1]);
    }
    // Chùm lá tre thon gọn liền mạch (dry=0 -> không rắc điểm rời!)
    const nodes = [pts[pts.length - 1], pts[pts.length - 5], pts[pts.length - 9]];
    const leafAngles = [-2.65, -2.15, -1.65, -0.85, -0.3, 0.25];
    nodes.forEach(([nx, ny], ni) => {
      if (!nx) return;
      const count = ni === 0 ? 5 : 4;
      for (let j = 0; j < count; j++) {
        const ang = leafAngles[(j + ni * 2 + seed) % leafAngles.length] + (hash2(j, ni, seed) - 0.5) * 0.22;
        const len = 7.5 + (j % 3) * 2.2;
        const lx = nx + Math.cos(ang) * len, ly = ny + Math.sin(ang) * len + 2.3;
        const mx = (nx + lx) * 0.5, my = (ny + ly) * 0.5 - 1.5;
        const cTop = (j + ni) % 2 === 0 ? CO[4] : TRE[4];
        const cMid = (j + ni) % 2 === 0 ? TRE[3] : LA[3];
        const cBase = LA[1];
        brushPolyline(p, quadPts(nx, ny, mx, my, lx, ly, 10), {
          color: cMid, dryColor: cBase, minW: 0.9, maxW: 1.5, taper: 0.35, dry: 0, seed: seed + ni * 13 + j
        });
        brushPolyline(p, quadPts(nx, ny - 0.5, mx, my - 0.5, lx, ly - 0.3, 8), {
          color: cTop, dryColor: cMid, minW: 0.45, maxW: 0.65, taper: 0.35, dry: 0, seed: seed + 41 + j
        });
      }
    });
  }

  // 1. ĐỒI TẦNG XẾP LỚP HỮU CƠ — viền mực khớp CHÍNH XÁC vòm trên của từng khối đồi!
  fillOrganicBlob(p, 73, 47, 44, 21, (x, y, d, dx, dy) => {
    if (dy > 0.45) return null;
    return dy < -0.15 ? CD[5] : CD[4];
  }, { wobble: 0.1, freq: 2.5, seed: 801 });
  strokeOrganicBlob(p, 73, 47, 44, 21, {
    wobble: 0.1, freq: 2.5, seed: 801, a0: -2.8, a1: -0.32,
    color: GT[3], dryColor: VUA[1], minW: 0.55, maxW: 0.95, taper: 0.18, dry: 0.16
  });

  // Đồi trái
  fillOrganicBlob(p, 44, 62, 36, 19, (x, y, d, dx, dy) => {
    if (d > 0.96) return null;
    if (dy < -0.22) return CO[5];
    if (dy < 0.25) return CO[4];
    if (dy < 0.65) return CD[4];
    return CD[3];
  }, { wobble: 0.11, freq: 2.8, seed: 805 });
  strokeOrganicBlob(p, 44, 62, 36, 19, {
    wobble: 0.11, freq: 2.8, seed: 805, a0: -2.92, a1: -0.15,
    color: GT[1], dryColor: GT[2], minW: 0.65, maxW: 1.1, taper: 0.15, dry: 0.12
  });

  // Đồi phải
  fillOrganicBlob(p, 108, 63, 29, 16, (x, y, d, dx, dy) => {
    if (d > 0.96) return null;
    if (dy < -0.18) return CO[5];
    return dy < 0.42 ? CD[4] : CD[3];
  }, { wobble: 0.12, freq: 2.7, seed: 809 });
  strokeOrganicBlob(p, 108, 63, 29, 16, {
    wobble: 0.12, freq: 2.7, seed: 809, a0: -2.85, a1: -0.18,
    color: GT[2], dryColor: GT[3], minW: 0.6, maxW: 1.0, taper: 0.18, dry: 0.14
  });

  // 2. CON SUỐI uốn lượn từ khe đồi giữa xuống dưới-phải
  const streamCenter = t => [78 + Math.sin(t * Math.PI * 2.0 + 0.35) * 9.5 + t * 17, lerp(34, 88, t)];
  const sLeft = [], sRight = [];
  for (let i = 0; i <= 28; i++) {
    const t = i / 28, [sx, sy] = streamCenter(t), hw = lerp(2.2, 7.8, t);
    sLeft.push([sx - hw, sy]); sRight.push([sx + hw, sy]);
  }
  fillPoly(p, [...sLeft, ...sRight.slice().reverse()], (x, y) => {
    const t = clamp((y - 34) / 54, 0, 1), [sx] = streamCenter(t), hw = lerp(2.2, 7.8, t);
    const u = Math.abs(x - sx) / Math.max(1, hw);
    return u < 0.38 ? NUOC[5] : u < 0.78 ? NUOC[4] : NUOC[3];
  });
  brushPolyline(p, sLeft, { color: GT[2], dryColor: GT[3], minW: 0.55, maxW: 0.95, taper: 0.16, dry: 0.16, seed: 821 });
  brushPolyline(p, sRight, { color: GT[2], dryColor: GT[3], minW: 0.55, maxW: 0.95, taper: 0.16, dry: 0.18, seed: 823 });
  for (const [t0, t1, off] of [[0.18, 0.46, -0.5], [0.46, 0.76, 1.4], [0.68, 0.92, -1.8]]) {
    const pts = [];
    for (let i = 0; i <= 10; i++) { const [sx, sy] = streamCenter(lerp(t0, t1, i / 10)); pts.push([sx + off, sy]); }
    brushPolyline(p, pts, { color: NUOC[2], dryColor: NUOC[3], minW: 0.4, maxW: 0.65, taper: 0.2, dry: 0.15, seed: 830 + Math.round(t0 * 100) });
  }
  for (const [rx, ry, rw, rh] of [[73, 57, 3.6, 2.2], [88, 68, 4.2, 2.4], [82, 79, 3.4, 2.0]]) {
    fillOrganicBlob(p, rx, ry, rw, rh, (x, y, d, dx, dy) => dy < 0 ? STONE[4] : STONE[3], { wobble: 0.1, seed: rx });
    strokeOrganicBlob(p, rx, ry, rw, rh, { wobble: 0.1, seed: rx, a0: -2.9, a1: 2.6, color: GT[2], dryColor: GT[3], minW: 0.45, maxW: 0.75, dry: 0.15 });
  }

  // Lối đất nhỏ nhẹ hướng xuống mép dưới x≈70
  brushPolyline(p, quadPts(61, 78, 67, 83, 71, 89, 14), { color: GT[3], dryColor: VACH[3], minW: 0.45, maxW: 0.65, dry: 0.42, seed: 839 });

  // 3. CỤM TRE XANH MƯỚT ĐẶC TRƯNG
  drawBambooCulm(23, 66, 15, 24, -4, TRE[2], TRE[4], 841);
  drawBambooCulm(31, 67, 26, 13, -3, TRE[3], TRE[5], 845);
  drawBambooCulm(38, 68, 38, 10, 2,  TRE[2], TRE[4], 849);
  drawBambooCulm(46, 67, 52, 14, 4,  TRE[3], TRE[5], 853);
  drawBambooCulm(54, 65, 63, 25, 4,  LA[2],  TRE[4], 857);
  drawBambooCulm(18, 67, 10, 36, -3, LA[2],  LA[4],  861);

  drawBambooCulm(104, 59, 98, 22, -3, TRE[2], TRE[4], 871);
  drawBambooCulm(111, 60, 112, 17, 1, TRE[3], TRE[5], 875);
  drawBambooCulm(118, 61, 125, 23, 4, TRE[2], TRE[4], 879);
  drawBambooCulm(124, 63, 133, 34, 4, LA[2],  TRE[4], 883);

  inkGrassTuft(p, 16, 76, 1.0, GT[2], LD[2], 891);
  inkGrassTuft(p, 38, 81, 0.95, GT[2], LD[2], 893);
  inkGrassTuft(p, 56, 82, 0.9, GT[2], GT[3], 895);
  inkGrassTuft(p, 116, 79, 0.95, GT[2], LD[2], 897);

  validate('ban_do_giay.doi_tre', p);
  return p;
}

// ============================================================================
// 3. BÃI SÔNG (Vòng 3): ban_do_giay.bai_song.png (144 x 96)
// Sửa từ vòng 2:
// - Bỏ vết cắt sáng chéo thẳng trên bãi cát -> dùng chóp cát đón nắng cong tròn hữu cơ mềm mại
// - Dây buộc đò thả chùng từ cọc đầu bến (98,49) qua mặt nước thoáng tới mũi đò (75,58) — KHÔNG cắt ngang ván bến!
// ============================================================================
function drawBaiSong() {
  const p = new P(144, 96);

  // 1. Vùng nước sông bên phải-dưới
  fillOrganicBlob(p, 98, 61, 41, 25, (x, y, d) => {
    if (d > 0.94) return null;
    if (d > 0.76) return NUOC[5];
    return d < 0.48 ? NUOC[5] : NUOC[4];
  }, { wobble: 0.16, freq: 3.1, seed: 901 });
  for (const [wx, wy, wlen, sd] of [[68, 79, 22, 903], [98, 82, 24, 905], [108, 43, 22, 907], [118, 69, 18, 909], [86, 37, 16, 911]]) {
    brushPolyline(p, quadPts(wx, wy, wx + wlen * 0.5, wy - 2, wx + wlen, wy, 12),
      { color: NUOC[2], dryColor: NUOC[3], minW: 0.45, maxW: 0.7, taper: 0.25, dry: 0.18, seed: sd });
  }

  // 2. Bãi cát bồi cong rộng bên trái (chóp đón nắng elip mềm tự nhiên, không vát đường thẳng!)
  fillOrganicBlob(p, 46, 54, 36, 23, (x, y, d, dx, dy) => {
    if (d > 0.95) return null;
    if (d > 0.74) return DAT[4];
    const litD = Math.hypot((dx + 0.28) * 1.15, (dy + 0.22) * 1.25);
    if (litD < 0.52) return VOI[5];
    return DAT[5];
  }, { wobble: 0.14, freq: 3.0, seed: 915 });
  strokeOrganicBlob(p, 46, 54, 36, 23, {
    wobble: 0.14, freq: 3.0, seed: 915, a0: -0.95, a1: 2.35,
    color: GT[2], dryColor: GT[3], minW: 0.6, maxW: 1.05, taper: 0.16, dry: 0.15
  });
  brushPolyline(p, quadPts(22, 52, 40, 46, 58, 50, 18), { color: DAT[3], dryColor: GT[3], minW: 0.45, maxW: 0.65, taper: 0.24, dry: 0.26, seed: 919 });
  brushPolyline(p, quadPts(26, 63, 45, 59, 62, 64, 18), { color: DAT[3], dryColor: GT[3], minW: 0.45, maxW: 0.65, taper: 0.24, dry: 0.28, seed: 921 });

  // Khóm lau sậy bên bờ cát
  for (const [rx, ry, h, lean, sd] of [
    [16, 55, 20, -4, 925], [21, 57, 24, -2, 927], [25, 54, 22, 2, 929],
    [29, 58, 18, 4, 931], [34, 39, 17, -3, 933], [39, 40, 19, 2, 935]
  ]) {
    const tx = rx + lean, ty = ry - h;
    brushPolyline(p, quadPts(rx, ry, rx + lean * 0.3, ry - h * 0.6, tx, ty, 12),
      { color: LA[2], dryColor: LD[2], minW: 0.55, maxW: 0.8, taper: 0.2, dry: 0.06, seed: sd });
    brushPolyline(p, [[tx, ty], [tx + Math.sign(lean || 1) * 3.2, ty - 2]],
      { color: VUA[5], dryColor: VUA[3], minW: 1.0, maxW: 1.4, taper: 0.2, dry: 0, seed: sd + 1 });
    p.set(Math.round(tx), Math.round(ty - 1), GT[3]);
  }
  inkGrassTuft(p, 48, 28, 0.9, GT[2], LD[2], 937);
  inkGrassTuft(p, 56, 31, 0.85, GT[2], GT[3], 938);
  inkGrassTuft(p, 24, 74, 0.95, GT[2], GT[3], 939);

  // 3. BẾN ĐÒ cọc gỗ vươn từ mép cát ra hẳn mặt nước
  for (const [px, py] of [[75, 48], [83, 49], [91, 49], [99, 48]]) {
    brushPolyline(p, [[px, py - 2], [px, py + 6]], { color: GT[1], dryColor: GT[2], minW: 0.75, maxW: 1.05, dry: 0, seed: px });
  }
  fillPoly(p, [[66, 43], [100, 42], [101, 49], [66, 50]], (x, y) => y < 46 ? GO[4] : GO[3]);
  brushPolyline(p, [[66, 43], [100, 42], [101, 49], [66, 50]], { color: GT[1], dryColor: GT[2], minW: 0.6, maxW: 0.95, dry: 0.08, seed: 943 });
  for (let x = 70; x <= 97; x += 4) {
    brushPolyline(p, [[x, 43], [x, 49]], { color: GT[2], dryColor: GT[3], minW: 0.45, maxW: 0.6, dry: 0.1, seed: x + 3 });
  }
  // Cọc buộc đò đầu bến + dây thừng chùng thả sạch trên mặt nước tới mũi đò!
  brushPolyline(p, [[99, 36], [99, 49]], { color: GT[1], dryColor: GT[2], minW: 0.85, maxW: 1.15, dry: 0, seed: 945 });
  brushPolyline(p, quadPts(98, 49, 88, 59, 75, 58, 14), { color: GT[2], dryColor: GT[3], minW: 0.45, maxW: 0.6, dry: 0.1, seed: 947 });

  // 4. CON ĐÒ MUI CÓT TRE THON DÀI DUYÊN DÁNG
  fillOrganicBlob(p, 105, 74, 27, 4.2, (x, y, d) => d < 0.7 ? NUOC[3] : NUOC[4], { wobble: 0.08, seed: 951 });
  brushPolyline(p, [[116, 61], [137, 46]], { color: TK[3], dryColor: TK[2], minW: 0.8, maxW: 1.0, dry: 0.05, seed: 953 });
  brushPolyline(p, [[116, 61], [137, 46]], { color: GT[2], dryColor: GT[3], minW: 0.4, maxW: 0.5, dry: 0.3, seed: 954 });

  const canopyPts = [[90, 63], ...quadPts(90, 63, 93, 51, 105, 51, 10), ...quadPts(105, 51, 117, 51, 120, 63, 10)];
  fillPoly(p, canopyPts, x => x < 100 ? TK[5] : x < 112 ? TK[4] : TK[3]);
  fillPoly(p, [[90, 63], ...quadPts(90, 63, 92, 54, 97, 54, 8), [97, 63]], GT[2]);
  for (const cx of [98, 105, 112]) {
    brushPolyline(p, quadPts(cx, 63, cx + 1, 56, cx, 52, 9), { color: GT[2], dryColor: TK[2], minW: 0.5, maxW: 0.75, dry: 0.12, seed: cx });
  }
  brushPolyline(p, canopyPts, { color: GT[1], dryColor: GT[2], minW: 0.65, maxW: 1.05, taper: 0.05, dry: 0.06, seed: 957 });

  const hullPts = [[73, 57], [82, 62], [105, 63], [127, 62], [135, 56], [131, 66], [122, 72], [105, 74], [86, 72], [77, 66]];
  fillPoly(p, hullPts, (x, y) => y <= 63 ? GO[4] : y <= 67 ? GO[3] : GO[2]);
  brushPolyline(p, quadPts(78, 66, 105, 69, 130, 66, 18), { color: GT[2], dryColor: GT[3], minW: 0.45, maxW: 0.7, dry: 0.14, seed: 961 });
  brushPolyline(p, [...hullPts, hullPts[0]], { color: GT[1], dryColor: GT[2], minW: 0.7, maxW: 1.15, taper: 0.04, dry: 0.06, seed: 963 });
  brushPolyline(p, quadPts(78, 74, 104, 77, 129, 74, 18), { color: NUOC[2], dryColor: GT[3], minW: 0.45, maxW: 0.75, taper: 0.2, dry: 0.16, seed: 965 });

  validate('ban_do_giay.bai_song', p);
  return p;
}

// ============================================================================
// 4. ĐỒNG BÊN SÔNG (Vòng 3): ban_do_giay.dong_ben_song.png (144 x 96)
// Sửa từ vòng 2:
// - Bỏ kiểu đê cột thẳng có cây đậu đỉnh -> vẽ con đê đất cỏ cong mềm (mặt đường đất DAT[5] trên sườn cỏ CO[5]/CD[4]),
//   mở lối nhỏ ăn thẳng từ cầu gỗ (y≈48), mương nước chỉ chảy từ bên trong đê (x=21..126) không đâm qua đê!
// - Khóm cây đầu đê đứng tự nhiên bên chân đê (gốc vững, 3 tán lá tròn nhiều lớp cùng nét cây đa Làng cũ!)
// ============================================================================
function drawDongBenSong() {
  const p = new P(144, 96);

  // 1. Con đê đất cỏ cong mềm dọc bờ bên kia (taper nhẹ ở 2 đầu cho tan vào giấy!)
  const dykeL = quadPts(15, 18, 9, 48, 14, 80, 24);
  const dykeR = quadPts(22, 20, 17, 48, 21, 79, 24);
  fillPoly(p, [...dykeL, ...dykeR.slice().reverse()], (x, y) => {
    const t = clamp((y - 18) / 62, 0, 1);
    const cx = lerp(18.5, 17.5, t) - Math.sin(t * Math.PI) * 5.2;
    if (Math.abs(x - cx) < 1.8) return DAT[5]; // lối đất mảnh trên đỉnh đê
    return x < cx ? CO[5] : CD[4];
  });
  brushPolyline(p, dykeL, { color: GT[2], dryColor: GT[3], minW: 0.55, maxW: 0.9, taper: 0.22, dry: 0.18, seed: 1005 });
  brushPolyline(p, dykeR, { color: GT[2], dryColor: GT[3], minW: 0.45, maxW: 0.8, taper: 0.22, dry: 0.22, seed: 1007 });

  // Lối đất nhỏ từ cầu gỗ (y≈48 bên trái) vượt qua thân đê vào cánh đồng
  brushPolyline(p, quadPts(6, 48, 14, 49, 22, 50, 10), { color: DAT[4], dryColor: VACH[4], minW: 2.0, maxW: 2.4, taper: 0.2, dry: 0.08, seed: 1008 });
  brushPolyline(p, quadPts(6, 47, 14, 48, 21, 49, 10), { color: GT[3], dryColor: DAT[3], minW: 0.45, maxW: 0.65, dry: 0.3, seed: 1009 });

  // 2. CÁNH ĐỒNG LÚA LỚN dáng hình bình hành chếch 3/4 (khớp nét ban_do_giay.lang_cu.png)
  const plots = [
    { pts: [[26, 22], [58, 20], [54, 34], [22, 35]], fill: CO[4],   kind: 'rice',  sd: 1011 },
    { pts: [[61, 20], [94, 19], [90, 33], [57, 34]], fill: CT[4],   kind: 'gold',  sd: 1012 },
    { pts: [[97, 20], [126, 22],[122, 34],[93, 33]], fill: CO[5],   kind: 'rice',  sd: 1013 },
    { pts: [[24, 37], [55, 36], [51, 47], [20, 48]], fill: CT[5],   kind: 'gold',  sd: 1014 },
    { pts: [[58, 36], [91, 35], [87, 47], [54, 47]], fill: CO[4],   kind: 'rice',  sd: 1015 },
    { pts: [[94, 35], [130, 36],[125, 48],[90, 47]], fill: NR[3],   kind: 'water', sd: 1016 },
    { pts: [[22, 54], [62, 54], [58, 67], [18, 67]], fill: CO[5],   kind: 'rice',  sd: 1017 },
    { pts: [[65, 54], [100, 54],[96, 67], [61, 67]], fill: THOC[4], kind: 'gold',  sd: 1018 },
    { pts: [[103, 54],[134, 55],[129, 67],[99, 67]], fill: CO[4],   kind: 'rice',  sd: 1019 },
    { pts: [[24, 70], [59, 70], [55, 83], [20, 82]], fill: NR[3],   kind: 'water', sd: 1020 },
    { pts: [[62, 70], [97, 70], [93, 84], [58, 83]], fill: CO[5],   kind: 'rice',  sd: 1021 },
    { pts: [[100, 70],[128, 71],[123, 82],[96, 83]], fill: CT[4],   kind: 'gold',  sd: 1022 },
  ];

  for (const pl of plots) {
    fillPoly(p, pl.pts, pl.fill);
    const lineCol = pl.kind === 'rice' ? LD[3] : pl.kind === 'gold' ? CT[2] : NUOC[3];
    for (const f of [0.32, 0.66]) {
      const lx0 = lerp(pl.pts[0][0], pl.pts[3][0], f) + 3, ly0 = lerp(pl.pts[0][1], pl.pts[3][1], f);
      const lx1 = lerp(pl.pts[1][0], pl.pts[2][0], f) - 3, ly1 = lerp(pl.pts[1][1], pl.pts[2][1], f);
      brushPolyline(p, [[lx0, ly0], [lx1, ly1]], {
        color: lineCol, dryColor: lineCol, minW: 0.4, maxW: 0.55, taper: 0.1, dry: 0.34, seed: pl.sd + Math.round(f * 100)
      });
    }
    brushPolyline(p, [...pl.pts, pl.pts[0]], {
      color: GT[2], dryColor: GT[3], minW: 0.5, maxW: 0.85, taper: 0.08, dry: 0.16, seed: pl.sd + 50
    });
  }

  // 3. Mương nước dẫn từ chân đê trong (x=21) vào giữa cánh đồng (không cắt ra ngoài đê!)
  const canalPts = quadPts(21, 51, 72, 50, 127, 51, 24);
  brushPolyline(p, canalPts, { color: NUOC[4], dryColor: NUOC[5], minW: 1.8, maxW: 2.2, taper: 0.14, dry: 0.04, seed: 1070 });
  brushPolyline(p, canalPts, { color: NUOC[2], dryColor: NUOC[3], minW: 0.45, maxW: 0.7, taper: 0.2, dry: 0.22, seed: 1071 });

  // 4. Chòi canh đồng mái tranh & khóm cây đầu đê (gốc vững, 3 tán lá mềm cùng nét cây đa Làng cũ)
  drawInkThatchHouse(p, 114, 30, { w: 18, wallH: 5, roofH: 7, seed: 1075 });

  // Cây đầu đê đứng gọn ở góc trên-trái bờ đê (x=18, gốc y=28)
  fillPoly(p, [[17, 21], [20, 21], [21, 28], [16, 28]], x => x < 19 ? GO[3] : GT[2]);
  brushPolyline(p, [[17, 21], [16, 28]], { color: GT[1], dryColor: GT[2], minW: 0.55, maxW: 0.85, dry: 0, seed: 1076 });
  brushPolyline(p, [[20, 21], [21, 28]], { color: GT[1], dryColor: GT[2], minW: 0.55, maxW: 0.85, dry: 0, seed: 1077 });
  for (const [cx, cy, rx, ry, sd] of [[13, 18, 5.5, 4, 1078], [23, 18, 5.5, 4, 1079], [18, 14, 6.5, 4.5, 1080]]) {
    fillOrganicBlob(p, cx, cy, rx, ry, (x, y, d, dx, dy) => (dx * 0.4 + dy * 0.7 < -0.1 ? CO[4] : dx * 0.4 + dy * 0.7 < 0.4 ? LD[4] : LD[3]), { wobble: 0.13, seed: sd });
    strokeOrganicBlob(p, cx, cy, rx, ry, { wobble: 0.13, seed: sd, a0: -2.9, a1: 0.35, color: GT[1], dryColor: GT[2], minW: 0.5, maxW: 0.85, dry: 0.15 });
  }

  // Ba con cò trắng nhỏ đậu trên bờ ruộng
  for (const [ex, ey] of [[44, 67], [78, 33], [112, 69]]) {
    p.set(ex, ey, VUA[5]); p.set(ex + 1, ey, VUA[5]); p.set(ex + 2, ey - 1, VUA[5]); p.set(ex + 3, ey - 1, THOC[3]);
    p.set(ex, ey + 1, GT[2]); p.set(ex + 1, ey + 1, GT[2]);
  }
  inkGrassTuft(p, 9, 36, 0.9, GT[2], LD[2], 1081);
  inkGrassTuft(p, 11, 74, 0.95, GT[2], LD[2], 1083);
  inkGrassTuft(p, 135, 45, 0.85, GT[2], GT[3], 1085);
  inkGrassTuft(p, 82, 87, 0.85, GT[2], GT[3], 1087);

  validate('ban_do_giay.dong_ben_song', p);
  return p;
}

const tag = process.argv[2] || 'r3';
const regions = {
  pho_cho: drawPhoCho(),
  doi_tre: drawDoiTre(),
  bai_song: drawBaiSong(),
  dong_ben_song: drawDongBenSong(),
};

for (const [id, pic] of Object.entries(regions)) {
  pic.save(path.join(ART, `ban_do_giay.${id}.png`));
  console.log(`Wrote game/art/ban_do_giay.${id}.png`);
}

const paper = P.load(path.join(ART, 'ban_do_giay.png'));
const langCu = P.load(path.join(ART, 'ban_do_giay.lang_cu.png'));
const comp = new P(paper.w, paper.h).put(paper, 0, 0);
comp.put(langCu, REGION_RECTS.lang_cu.x, REGION_RECTS.lang_cu.y);
for (const [id, pic] of Object.entries(regions)) {
  comp.put(pic, REGION_RECTS[id].x, REGION_RECTS[id].y);
}
comp.scale(2).save(path.join(SOAT, `ban_do_ghep_${tag}.png`));

function savePair6x(a, b, fname) {
  const pad = 16, s = 6;
  const w = 144 * s * 2 + pad * 3, h = 96 * s + pad * 2;
  const sheet = new P(w, h).rect(0, 0, w, h, M.co[3]);
  sheet.put(a.scale(s), pad, pad);
  sheet.put(b.scale(s), pad * 2 + 144 * s, pad);
  sheet.save(path.join(SOAT, fname));
}
savePair6x(regions.pho_cho, regions.doi_tre, `ban_do_6x_a_${tag}.png`);
savePair6x(regions.bai_song, regions.dong_ben_song, `ban_do_6x_b_${tag}.png`);
console.log('Saved review sheets for', tag);
