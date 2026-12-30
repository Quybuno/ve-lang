// Lô 4 Phố chợ (art_src/de_bai/pho_cho.md):
// - ban_do_giay.png (640 × 400)
// - ban_do_giay.{pho_cho,lang_cu,doi_tre,bai_song,dong_ben_song}.png (144 × 96)
// - bien_ten.pho_cho.png (208 × 72)
// - ảnh soát toàn cảnh: art_src/xem_thu/pho_cho_lo4.png
// Chạy: node art_src/nguon/pho_cho_lo4.js [tên ...]
// Chỉ dùng màu mục 4 + mục 6.3 của docs/ART_UI_SPEC.md và viền #2A1A12. Độ trong chỉ 0 hoặc 255.

const fs = require('fs');
const path = require('path');
const P = require('../../tools/hinh/png.js');
const M = require('../../tools/hinh/mau.js');
const { outline } = require('../../tools/hinh/khung.js');

const ROOT = path.join(__dirname, '../..');
const ART = path.join(ROOT, 'game/art');
const XEM = path.join(ROOT, 'art_src/xem_thu/pho_cho_lo4.png');
const SCRATCH = require('path').join(require('os').tmpdir(), 'pho_cho_lo4');

// ---- Bảng màu đầy đủ từ ART_UI_SPEC.md mục 4 & 6.3 ----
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
  vien: M.vien[0], // #2A1A12
};

const VALID_COLORS = new Set([PAL.vien]);
for (const [k, v] of Object.entries(PAL)) {
  if (Array.isArray(v)) v.forEach(c => VALID_COLORS.add(c));
}

// Viết tắt các dải màu hay dùng cho bản đồ giấy & biển tên
const VUA = PAL.vua, TK = PAL.treKho, GT = PAL.goToi, GO = PAL.go;
const NUOC = PAL.nuoc, NR = PAL.nuocRuong, NGOI = PAL.ngoi, GACH = PAL.gach;
const TRANH = PAL.tranh, VOI = PAL.voi, VACH = PAL.vach, DAT = PAL.dat;
const LA = PAL.laXuan, LD = PAL.laDong, CO = PAL.coXuan, CD = PAL.coDong, CT = PAL.coThu;
const TRE = PAL.tre, THOC = PAL.thoc, STONE = PAL.stone, NON = PAL.nonLa;
const DO_GAO = '#B9373A'; // màu áo đỏ mục 6.3 — hoa gạo đỏ, quai nón
const O = PAL.vien;

// Tọa độ năm vùng trên tờ giấy 640 × 400 (đúng đề bài pho_cho.md)
const REGION_RECTS = {
  pho_cho:       { x: 40,  y: 160, w: 144, h: 96 },
  lang_cu:       { x: 248, y: 160, w: 144, h: 96 },
  doi_tre:       { x: 248, y: 36,  w: 144, h: 96 },
  bai_song:      { x: 328, y: 280, w: 144, h: 96 },
  dong_ben_song: { x: 472, y: 160, w: 144, h: 96 },
};
const RUNG_GIA_RECT = { x: 48, y: 28, w: 168, h: 104 };

// ---- Kiểm tra nghiêm ngặt kích thước, alpha, bảng màu ----
function validate(name, pic, w, h) {
  if (pic.w !== w || pic.h !== h) throw new Error(`${name}: sai cỡ ${pic.w}x${pic.h}, cần ${w}x${h}`);
  for (let y = 0; y < h; y++) {
    for (let x = 0; x < w; x++) {
      const i = (y * w + x) * 4;
      const a = pic.d[i + 3];
      if (a !== 0 && a !== 255) throw new Error(`${name} (${x},${y}): alpha=${a}`);
      if (a === 255) {
        const hex = pic.get(x, y);
        if (!VALID_COLORS.has(hex)) throw new Error(`${name} (${x},${y}): màu ngoài bảng ${hex}`);
      }
    }
  }
}

// ---- Hàm toán học & nhiễu tất định ----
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
  const a = hash2(xi, yi, seed), b = hash2(xi + 1, yi, seed);
  const c = hash2(xi, yi + 1, seed), d = hash2(xi + 1, yi + 1, seed);
  return lerp(lerp(a, b, u), lerp(c, d, u), v);
}

function fbm(x, y, seed = 0, oct = 3) {
  let sum = 0, amp = 0.5, freq = 1, norm = 0;
  for (let i = 0; i < oct; i++) {
    sum += vnoise(x * freq, y * freq, seed + i * 31) * amp;
    norm += amp;
    amp *= 0.5;
    freq *= 2.03;
  }
  return sum / norm;
}

// ---- Bộ bút lông mực nho & màu nước nhạt (dùng chung cho tờ giấy và cả 5 vùng) ----
function inAnyRegionRect(x, y, pad = 0) {
  for (const r of Object.values(REGION_RECTS)) {
    if (x >= r.x - pad && x < r.x + r.w + pad && y >= r.y - pad && y < r.y + r.h + pad) return true;
  }
  return false;
}

function dotBrush(p, cx, cy, r, c, guard = null) {
  const ix = Math.round(cx), iy = Math.round(cy);
  if (r <= 0.55) {
    if (!guard || guard(ix, iy)) p.set(ix, iy, c);
    return;
  }
  const lim = Math.ceil(r);
  for (let dy = -lim; dy <= lim; dy++) {
    for (let dx = -lim; dx <= lim; dx++) {
      if (dx * dx + dy * dy <= r * r + 0.15) {
        const px = ix + dx, py = iy + dy;
        if (!guard || guard(px, py)) p.set(px, py, c);
      }
    }
  }
}

// Nét bút lông có độ dày mỏng tự nhiên và chỗ khô ngắt quãng (dry-brush breaks).
function brushPolyline(p, pts, opts = {}) {
  const {
    color = GT[1],
    dryColor = GT[2],
    minW = 0.5,
    maxW = 1.15,
    taper = 0.18,
    dry = 0.14,
    seed = 1,
    guard = null,
    stepPx = 0.5,
  } = opts;
  if (pts.length < 2) return;
  // Tính tổng chiều dài đường gấp khúc
  const segLens = [];
  let total = 0;
  for (let i = 0; i < pts.length - 1; i++) {
    const l = Math.hypot(pts[i + 1][0] - pts[i][0], pts[i + 1][1] - pts[i][1]);
    segLens.push(l);
    total += l;
  }
  if (total < 0.001) return;
  let dist = 0;
  for (let i = 0; i < pts.length - 1; i++) {
    const [x0, y0] = pts[i], [x1, y1] = pts[i + 1];
    const l = segLens[i];
    const steps = Math.max(1, Math.ceil(l / stepPx));
    for (let s = 0; s <= steps; s++) {
      const f = s / steps;
      const x = lerp(x0, x1, f), y = lerp(y0, y1, f);
      const t = (dist + f * l) / total;
      // Độ dày thay đổi: mảnh ở hai đầu, đậm nhẹ ở giữa và biến thiên theo mực bút
      let env = 1.0;
      if (taper > 0) {
        if (t < taper) env = smoothstep(0, taper, t);
        else if (t > 1 - taper) env = smoothstep(1, 1 - taper, t);
      }
      const wave = vnoise(t * 7.5 + seed * 1.7, seed * 0.37, seed + 13);
      const dryVal = vnoise(t * 16.0 + seed * 2.3, seed * 0.91, seed + 47);
      if (dry > 0 && dryVal < dry && t > 0.08 && t < 0.92) continue; // chỗ khô ngắt quãng
      const w = lerp(minW, maxW, env * (0.45 + 0.55 * wave));
      const c = (dryVal < dry + 0.14 || env < 0.35) ? dryColor : color;
      dotBrush(p, x, y, w * 0.55, c, guard);
    }
    dist += l;
  }
}

// Đường cong Bezier bậc 2 trả về danh sách điểm
function quadPts(x0, y0, cx, cy, x1, y1, n = 24) {
  const out = [];
  for (let i = 0; i <= n; i++) {
    const t = i / n, mt = 1 - t;
    out.push([mt * mt * x0 + 2 * mt * t * cx + t * t * x1, mt * mt * y0 + 2 * mt * t * cy + t * t * y1]);
  }
  return out;
}

// Đa giác màu nước phẳng (scanline fill)
function fillPoly(p, pts, colorFn, guard = null) {
  let minY = 1e9, maxY = -1e9;
  for (const [, y] of pts) { minY = Math.min(minY, Math.floor(y)); maxY = Math.max(maxY, Math.ceil(y)); }
  minY = Math.max(0, minY); maxY = Math.min(p.h - 1, maxY);
  for (let y = minY; y <= maxY; y++) {
    const xs = [];
    for (let i = 0; i < pts.length; i++) {
      const [x1, y1] = pts[i], [x2, y2] = pts[(i + 1) % pts.length];
      if ((y1 <= y && y2 > y) || (y2 <= y && y1 > y)) {
        xs.push(x1 + ((y - y1) * (x2 - x1)) / (y2 - y1));
      }
    }
    xs.sort((a, b) => a - b);
    for (let k = 0; k + 1 < xs.length; k += 2) {
      const a = Math.max(0, Math.ceil(xs[k]));
      const b = Math.min(p.w - 1, Math.floor(xs[k + 1]));
      for (let x = a; x <= b; x++) {
        if (guard && !guard(x, y)) continue;
        const c = typeof colorFn === 'function' ? colorFn(x, y) : colorFn;
        if (c) p.set(x, y, c);
      }
    }
  }
}

// Hình elip hữu cơ (có gợn sóng nhẹ cho mảng màu nước, ao đầm, tán cây, vết ố phẳng)
function fillOrganicBlob(p, cx, cy, rx, ry, colorFn, opts = {}) {
  const { wobble = 0.14, freq = 3.2, seed = 1, guard = null } = opts;
  const x0 = Math.max(0, Math.floor(cx - rx * (1 + wobble) - 2));
  const x1 = Math.min(p.w - 1, Math.ceil(cx + rx * (1 + wobble) + 2));
  const y0 = Math.max(0, Math.floor(cy - ry * (1 + wobble) - 2));
  const y1 = Math.min(p.h - 1, Math.ceil(cy + ry * (1 + wobble) + 2));
  for (let y = y0; y <= y1; y++) {
    for (let x = x0; x <= x1; x++) {
      if (guard && !guard(x, y)) continue;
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

// Vẽ viền bút lông quanh một mảng tán / bờ nước hữu cơ
function strokeOrganicBlob(p, cx, cy, rx, ry, opts = {}) {
  const {
    wobble = 0.14, freq = 3.2, seed = 1, a0 = 0, a1 = Math.PI * 2,
    steps = 44, ...brushOpts
  } = opts;
  const pts = [];
  for (let i = 0; i <= steps; i++) {
    const ang = lerp(a0, a1, i / steps);
    const rMod = 1 + wobble * (Math.sin(ang * freq + seed * 1.7) * 0.55 + Math.cos(ang * (freq + 1.8) - seed * 2.1) * 0.45);
    pts.push([cx + Math.cos(ang) * rx * rMod, cy + Math.sin(ang) * ry * rMod]);
  }
  brushPolyline(p, pts, { seed, ...brushOpts });
}

// Vẽ một cụm cỏ / nét bờ nhỏ bằng 2-3 phẩy bút lông mảnh (giúp mép vùng tan dần vào giấy!)
function inkGrassTuft(p, x, y, scale = 1, c1 = GT[2], c2 = GT[3], seed = 1) {
  const h = Math.round(3.5 * scale);
  brushPolyline(p, [[x - 2 * scale, y], [x - 3 * scale, y - h + 1]], { color: c2, dryColor: c2, minW: 0.45, maxW: 0.65, dry: 0, seed });
  brushPolyline(p, [[x, y], [x + 0.5, y - h - 1]], { color: c1, dryColor: c2, minW: 0.5, maxW: 0.75, dry: 0, seed: seed + 3 });
  brushPolyline(p, [[x + 2 * scale, y], [x + 3.2 * scale, y - h + 1]], { color: c2, dryColor: c2, minW: 0.45, maxW: 0.65, dry: 0, seed: seed + 7 });
}

// ---- Hình mẫu thu nhỏ thống nhất tỉ lệ cho CẢ 5 VÙNG trên bản đồ giấy ----
// Nhà tranh Bắc Bộ thu nhỏ kiểu mực nho + màu nước nhạt (tỉ lệ thống nhất ~22-26 px rộng)
function drawInkThatchHouse(p, cx, by, opts = {}) {
  const { w = 22, wallH = 7, roofH = 9, seed = 1, flip = false } = opts;
  const hw = w >> 1;
  const roofTopY = by - wallH - roofH;
  const eaveY = by - wallH;
  const topW = Math.round(hw * 0.55);

  // Vách đất nhạt + cột gỗ mảnh
  fillPoly(p, [
    [cx - hw + 2, eaveY], [cx + hw - 2, eaveY],
    [cx + hw - 2, by], [cx - hw + 2, by]
  ], (x, y) => {
    if (y <= eaveY + 1) return VACH[3]; // bóng mái
    return x < cx + 2 ? VACH[5] : VACH[4];
  });
  // Cửa nhỏ giữa nhà
  const doorX = cx + (flip ? 2 : -3);
  p.rect(doorX, by - 5, 4, 5, GT[2]);
  p.rect(doorX + 1, by - 4, 2, 4, GT[1]);
  // Nét mực tường và nền đất
  brushPolyline(p, [[cx - hw + 2, eaveY + 1], [cx - hw + 2, by], [cx + hw - 2, by], [cx + hw - 2, eaveY + 1]],
    { color: GT[1], dryColor: GT[2], minW: 0.5, maxW: 0.85, taper: 0.05, dry: 0.1, seed: seed + 2 });

  // Mái tranh dốc hình thang, tô màu nước rơm nhạt, thớ rơm chạy theo chiều dốc mái!
  fillPoly(p, [
    [cx - topW, roofTopY], [cx + topW, roofTopY],
    [cx + hw + 1, eaveY + 1], [cx - hw - 1, eaveY + 1]
  ], (x, y) => {
    const t = (y - roofTopY) / Math.max(1, roofH);
    const side = (x - cx) / Math.max(1, hw);
    if (t > 0.82) return TRANH[3];
    if (side < 0.15) return TRANH[5];
    if (side < 0.58) return TRANH[4];
    return TRANH[3];
  });
  // Nét thớ rơm ngắn chạy theo CHIỀU DỐC MÁI (tuyệt đối không kẻ ngang thành ổ bánh mì!)
  for (let i = -2; i <= 2; i++) {
    const tx0 = cx + i * (topW * 0.44);
    const bx0 = cx + i * (hw * 0.46);
    brushPolyline(p, [[tx0, roofTopY + 2], [bx0, eaveY]],
      { color: GT[3], dryColor: TRANH[2], minW: 0.45, maxW: 0.6, taper: 0.1, dry: 0.25, seed: seed + i * 5 });
  }
  // Viền bút lông quanh mái tranh (gỗ tối bậc 1-2, bờ nóc & diềm mái hơi gợn)
  brushPolyline(p, [
    [cx - hw - 1, eaveY + 1], [cx - topW, roofTopY], [cx + topW, roofTopY], [cx + hw + 1, eaveY + 1]
  ], { color: GT[1], dryColor: GT[2], minW: 0.6, maxW: 1.05, taper: 0.08, dry: 0.08, seed: seed + 11 });
  brushPolyline(p, [[cx - hw - 1, eaveY + 1], [cx + hw + 1, eaveY + 1]],
    { color: GT[1], dryColor: GT[2], minW: 0.55, maxW: 0.9, taper: 0.05, dry: 0.12, seed: seed + 17 });
}

// Nhà ngói Bắc Bộ thu nhỏ (mái ngói đỏ trầm nhạt, tường vôi vàng nhạt, bờ nóc vữa)
function drawInkTileHouse(p, cx, by, opts = {}) {
  const { w = 26, wallH = 8, roofH = 9, seed = 1, openShop = false } = opts;
  const hw = w >> 1;
  const roofTopY = by - wallH - roofH;
  const eaveY = by - wallH;
  const topW = Math.round(hw * 0.72);

  // Tường vôi vàng nhạt
  fillPoly(p, [
    [cx - hw + 2, eaveY], [cx + hw - 2, eaveY],
    [cx + hw - 2, by], [cx - hw + 2, by]
  ], (x, y) => {
    if (y <= eaveY + 1) return VOI[2];
    return x < cx + 3 ? VOI[5] : VOI[4];
  });
  // Cửa ván mở (nhà phố) hoặc cửa gỗ khép
  if (openShop) {
    p.rect(cx - 5, by - 5, 10, 5, GT[2]);
    p.rect(cx - 4, by - 4, 8, 4, GT[1]);
    p.rect(cx - 5, by - 6, 10, 1, GO[3]);
  } else {
    p.rect(cx - 2, by - 5, 4, 5, GT[2]);
    p.rect(cx - 1, by - 4, 2, 4, GT[1]);
    p.rect(cx - hw + 4, by - 5, 2, 3, GT[2]);
    p.rect(cx + hw - 6, by - 5, 2, 3, GT[2]);
  }
  brushPolyline(p, [[cx - hw + 2, eaveY + 1], [cx - hw + 2, by], [cx + hw - 2, by], [cx + hw - 2, eaveY + 1]],
    { color: GT[1], dryColor: GT[2], minW: 0.5, maxW: 0.85, taper: 0.05, dry: 0.1, seed: seed + 3 });

  // Mái ngói đỏ trầm nhạt
  fillPoly(p, [
    [cx - topW, roofTopY], [cx + topW, roofTopY],
    [cx + hw + 1, eaveY + 1], [cx - hw - 1, eaveY + 1]
  ], (x, y) => {
    const side = (x - cx) / Math.max(1, hw);
    const t = (y - roofTopY) / Math.max(1, roofH);
    if (t > 0.82) return NGOI[2];
    if (side < 0.05) return NGOI[5];
    if (side < 0.55) return NGOI[4];
    return NGOI[3];
  });
  // Gân rãnh ngói chạy dọc theo dốc mái
  for (let i = -3; i <= 3; i++) {
    const tx0 = cx + i * (topW * 0.31);
    const bx0 = cx + i * (hw * 0.32);
    brushPolyline(p, [[tx0, roofTopY + 1], [bx0, eaveY]],
      { color: NGOI[2], dryColor: GT[3], minW: 0.4, maxW: 0.55, taper: 0.05, dry: 0.22, seed: seed + i * 7 });
  }
  // Bờ nóc vữa sáng mảnh
  p.rect(cx - topW, roofTopY - 1, topW * 2 + 1, 2, VUA[4]);
  // Viền bút lông quanh mái ngói
  brushPolyline(p, [
    [cx - hw - 1, eaveY + 1], [cx - topW, roofTopY], [cx + topW, roofTopY], [cx + hw + 1, eaveY + 1]
  ], { color: GT[1], dryColor: GT[2], minW: 0.6, maxW: 1.05, taper: 0.06, dry: 0.06, seed: seed + 13 });
  brushPolyline(p, [[cx - hw - 1, eaveY + 1], [cx + hw + 1, eaveY + 1]],
    { color: GT[1], dryColor: GT[2], minW: 0.55, maxW: 0.9, taper: 0.05, dry: 0.1, seed: seed + 19 });
}

// ============================================================================
// 1. VÙNG LÀNG CŨ: ban_do_giay.lang_cu.png (144 × 96)
// Đặt ở (248, 160). Hình chủ to: Cây đa cổ thụ (rễ phụ rủ) và Đầm nước sen;
// kèm hai nhà tranh nhỏ, ruộng lúa gọn gàng, mép tan vào giấy bằng nét thưa.
// ============================================================================
function drawRegionLangCu() {
  const p = new P(144, 96);

  // 1. ĐẦM NƯỚC lớn (góc dưới-trái, x=14..82, y=54..84) — một trong hai hình chủ!
  fillOrganicBlob(p, 48, 69, 32, 13.5, (x, y, d, dx, dy) => {
    if (d > 0.86) return NR[3];
    if (dy < -0.25 && d > 0.55) return NUOC[3];
    return d < 0.45 ? NUOC[5] : NUOC[4];
  }, { wobble: 0.15, freq: 3.1, seed: 23 });
  // Viền bờ đầm bằng nét bút lông không khép kín cứng nhắc (có chỗ khô đứt mềm)
  strokeOrganicBlob(p, 48, 69, 32, 13.5, {
    wobble: 0.15, freq: 3.1, seed: 23, a0: -2.9, a1: 2.8,
    color: GT[2], dryColor: GT[3], minW: 0.55, maxW: 1.0, dry: 0.18
  });
  // Sóng lăn tăn mảnh trên mặt đầm
  brushPolyline(p, quadPts(26, 67, 36, 65, 45, 67, 14), { color: NUOC[2], dryColor: NUOC[3], minW: 0.45, maxW: 0.7, dry: 0.15, seed: 31 });
  brushPolyline(p, quadPts(49, 73, 59, 71, 69, 73, 14), { color: NUOC[2], dryColor: NUOC[3], minW: 0.45, maxW: 0.7, dry: 0.15, seed: 37 });
  brushPolyline(p, quadPts(32, 76, 41, 75, 48, 76, 12), { color: NR[2], dryColor: NUOC[3], minW: 0.4, maxW: 0.6, dry: 0.2, seed: 41 });
  // Vài lá sen nhỏ và 2 búp sen hồng nhạt trên mặt đầm
  for (const [lx, ly, rx, ry] of [[31, 64, 4.2, 2.2], [38, 71, 3.8, 2.0], [60, 65, 4.5, 2.3], [67, 69, 3.4, 1.8]]) {
    fillOrganicBlob(p, lx, ly, rx, ry, (x, y, d) => d < 0.65 ? LD[3] : LD[2], { wobble: 0.08, seed: lx });
    p.set(lx + 1, ly, GT[2]);
  }
  p.set(34, 62, DO_GAO); p.set(34, 61, NGOI[4]); p.set(33, 62, NGOI[4]);
  p.set(62, 63, DO_GAO); p.set(62, 62, NGOI[4]);
  // Khóm cỏ ven bờ đầm phía trái-dưới (mép tan tự nhiên)
  inkGrassTuft(p, 15, 68, 1.1, GT[2], LD[2], 51);
  inkGrassTuft(p, 21, 80, 1.0, GT[2], GT[3], 53);
  inkGrassTuft(p, 74, 82, 0.9, GT[2], GT[3], 57);

  // 2. Ô RUỘNG LÚA nhỏ gọn phía dưới-phải (x=86..132, y=64..86)
  const plotPts = [
    [[86, 65], [108, 64], [105, 74], [83, 74]],
    [[110, 64], [131, 65], [128, 75], [107, 74]],
    [[84, 76], [106, 76], [103, 85], [81, 84]],
    [[108, 76], [129, 77], [125, 86], [105, 85]],
  ];
  const plotFills = [CO[4], CT[4], CO[5], NR[3]];
  plotPts.forEach((poly, i) => {
    fillPoly(p, poly, plotFills[i]);
    const yMid = Math.round((poly[0][1] + poly[2][1]) * 0.5);
    const xL = poly[0][0] + 3, xR = poly[1][0] - 4;
    brushPolyline(p, [[xL, yMid - 1], [xR, yMid - 1]], { color: LD[3], dryColor: CD[3], minW: 0.4, maxW: 0.55, dry: 0.35, seed: 60 + i });
    brushPolyline(p, [[xL - 1, yMid + 2], [xR - 1, yMid + 2]], { color: LD[3], dryColor: CD[3], minW: 0.4, maxW: 0.55, dry: 0.35, seed: 70 + i });
    brushPolyline(p, [...poly, poly[0]], {
      color: GT[2], dryColor: GT[3], minW: 0.5, maxW: 0.8, taper: 0.08, dry: i % 2 === 1 ? 0.25 : 0.14, seed: 80 + i
    });
  });

  // 3. Lối đất mảnh nối trong làng (uốn gọn quanh trước nhà và gốc đa, không chọc qua tán cây!)
  brushPolyline(p, quadPts(10, 50, 44, 49, 75, 55, 22), { color: GT[3], dryColor: VACH[3], minW: 0.45, maxW: 0.7, dry: 0.38, seed: 91 });
  brushPolyline(p, quadPts(56, 48, 57, 29, 63, 12, 16), { color: GT[3], dryColor: VACH[3], minW: 0.45, maxW: 0.65, dry: 0.44, seed: 95 });

  // 4. HAI NHÀ TRANH nhỏ (tỉ lệ thống nhất với cả 5 vùng)
  drawInkThatchHouse(p, 38, 43, { w: 24, wallH: 7, roofH: 9, seed: 101 });
  drawInkThatchHouse(p, 114, 59, { w: 22, wallH: 6, roofH: 8, seed: 109, flip: true });

  // 5. CÂY ĐA CỔ THỤ TO NỔI BẬT (hình chủ số 1: x=60..120, y=8..56)
  fillPoly(p, [
    [82, 34], [93, 34], [95, 48], [101, 55], [92, 54], [88, 56], [83, 53], [76, 55], [81, 47]
  ], (x, y) => x < 87 ? GO[3] : x < 91 ? GO[2] : GT[2]);
  brushPolyline(p, [[82, 34], [81, 47], [76, 55]], { color: GT[1], dryColor: GT[2], minW: 0.7, maxW: 1.25, dry: 0.06, seed: 121 });
  brushPolyline(p, [[93, 34], [95, 48], [101, 55]], { color: GT[1], dryColor: GT[2], minW: 0.7, maxW: 1.25, dry: 0.06, seed: 123 });
  brushPolyline(p, [[86, 39], [86, 50], [83, 54]], { color: GT[2], dryColor: GT[3], minW: 0.5, maxW: 0.85, dry: 0.15, seed: 125 });
  brushPolyline(p, [[90, 41], [91, 52], [93, 55]], { color: GT[2], dryColor: GT[3], minW: 0.5, maxW: 0.85, dry: 0.15, seed: 127 });
  for (const [rx, ry0, ry1] of [[70, 35, 53], [74, 36, 52], [100, 36, 52], [105, 35, 50], [110, 34, 46]]) {
    brushPolyline(p, [[rx, ry0], [rx + (rx < 88 ? -1 : 1), ry1]], {
      color: GT[2], dryColor: GT[3], minW: 0.5, maxW: 0.85, taper: 0.12, dry: 0.12, seed: rx * 3
    });
  }
  brushPolyline(p, [[83, 36], [69, 32]], { color: GT[1], dryColor: GT[2], minW: 0.65, maxW: 1.0, dry: 0.05, seed: 131 });
  brushPolyline(p, [[92, 36], [108, 32]], { color: GT[1], dryColor: GT[2], minW: 0.65, maxW: 1.0, dry: 0.05, seed: 133 });

  const banyanLobes = [
    [66, 29, 13, 9, 141],
    [110, 29, 13, 9, 143],
    [76, 22, 15, 10, 145],
    [100, 22, 15, 10, 147],
    [88, 17, 17, 10.5, 149],
    [88, 29, 18, 9.5, 151],
  ];
  for (const [cx, cy, rx, ry, sd] of banyanLobes) {
    fillOrganicBlob(p, cx, cy, rx, ry, (x, y, d, dx, dy) => {
      const lit = dx * 0.45 + dy * 0.75;
      if (lit < -0.25) return CO[4];
      if (lit < 0.25) return LD[4];
      if (lit < 0.65) return LD[3];
      return LD[2];
    }, { wobble: 0.13, freq: 3.4, seed: sd });
  }
  strokeOrganicBlob(p, 88, 17, 17, 10.5, { wobble: 0.13, freq: 3.4, seed: 149, a0: -2.75, a1: -0.35, color: GT[1], dryColor: GT[2], minW: 0.6, maxW: 1.15, dry: 0.12 });
  strokeOrganicBlob(p, 76, 22, 15, 10, { wobble: 0.13, freq: 3.4, seed: 145, a0: -3.0, a1: -1.3, color: GT[1], dryColor: GT[2], minW: 0.55, maxW: 1.05, dry: 0.14 });
  strokeOrganicBlob(p, 100, 22, 15, 10, { wobble: 0.13, freq: 3.4, seed: 147, a0: -1.4, a1: 0.2, color: GT[1], dryColor: GT[2], minW: 0.55, maxW: 1.05, dry: 0.14 });
  strokeOrganicBlob(p, 66, 29, 13, 9, { wobble: 0.13, freq: 3.4, seed: 141, a0: 1.1, a1: 3.8, color: GT[1], dryColor: GT[2], minW: 0.6, maxW: 1.1, dry: 0.14 });
  strokeOrganicBlob(p, 110, 29, 13, 9, { wobble: 0.13, freq: 3.4, seed: 143, a0: -0.6, a1: 2.1, color: GT[1], dryColor: GT[2], minW: 0.6, maxW: 1.1, dry: 0.14 });
  strokeOrganicBlob(p, 88, 29, 18, 9.5, { wobble: 0.13, freq: 3.4, seed: 151, a0: 0.35, a1: 2.75, color: GT[1], dryColor: GT[2], minW: 0.65, maxW: 1.15, dry: 0.16 });
  brushPolyline(p, quadPts(71, 21, 79, 18, 86, 21, 12), { color: GT[2], dryColor: LD[2], minW: 0.45, maxW: 0.8, dry: 0.18, seed: 161 });
  brushPolyline(p, quadPts(91, 22, 99, 19, 106, 23, 12), { color: GT[2], dryColor: LD[2], minW: 0.45, maxW: 0.8, dry: 0.18, seed: 163 });

  // 6. Vài nét cỏ thưa quanh mép để hình tan tự nhiên vào giấy
  inkGrassTuft(p, 18, 36, 0.9, GT[2], GT[3], 171);
  inkGrassTuft(p, 52, 19, 0.85, GT[2], GT[3], 173);
  inkGrassTuft(p, 126, 36, 0.9, GT[2], GT[3], 175);
  inkGrassTuft(p, 134, 62, 0.85, GT[2], GT[3], 177);

  validate('ban_do_giay.lang_cu', p, 144, 96);
  return p;
}

// ============================================================================
// 2. VÙNG PHỐ CHỢ: ban_do_giay.pho_cho.png (144 × 96)
// Đặt ở (40, 160). Hình chủ to: Cổng chợ mái ngói cong và Cây gạo hoa đỏ rực;
// kèm dãy phố nhà ngói thấp, một lều chợ nhỏ, đường gạch dẫn về phía làng.
// ============================================================================
function drawRegionPhoCho() {
  const p = new P(144, 96);

  // 1. Vài vệt đường phố/gạch mảnh ở sân chợ (tạo không gian phố mà không đóng khung vuông)
  brushPolyline(p, quadPts(28, 79, 68, 77, 130, 74, 28), { color: GT[3], dryColor: GACH[4], minW: 0.5, maxW: 0.8, dry: 0.34, seed: 701 });
  brushPolyline(p, quadPts(46, 84, 82, 82, 122, 80, 22), { color: GT[3], dryColor: VACH[3], minW: 0.45, maxW: 0.7, dry: 0.4, seed: 703 });
  // Vài gạch ngắn gợi mặt đường gạch phố huyện
  for (const [gx, gy] of [[56, 75], [70, 74], [84, 76], [96, 74], [112, 72], [122, 75]]) {
    brushPolyline(p, [[gx, gy], [gx + 4, gy]], { color: GACH[3], dryColor: GT[3], minW: 0.45, maxW: 0.65, dry: 0, seed: gx });
  }

  // 2. DÃY PHỐ NHÀ NGÓI bên phải (cùng tỉ lệ nhà với Làng cũ!)
  drawInkTileHouse(p, 108, 49, { w: 26, wallH: 8, roofH: 9, seed: 711, openShop: true });
  drawInkTileHouse(p, 126, 61, { w: 24, wallH: 8, roofH: 8, seed: 717, openShop: true });

  // Lều chợ mái tranh nhỏ bày mẹt hàng ở góc dưới-phải
  drawInkThatchHouse(p, 107, 73, { w: 20, wallH: 6, roofH: 7, seed: 721 });
  // Hai chấm mẹt hàng màu nhạt trước lều chợ
  fillOrganicBlob(p, 100, 75, 3.2, 1.8, (x, y, d) => d < 0.6 ? THOC[4] : TK[3], { wobble: 0.05, seed: 723 });
  fillOrganicBlob(p, 110, 76, 3.0, 1.7, (x, y, d) => d < 0.6 ? CO[4] : TK[3], { wobble: 0.05, seed: 725 });

  // 3. CÂY GẠO HOA ĐỎ TO NỔI BẬT (bên trái, x=12..58, y=8..76 — dáng cành tầng ngang chuẩn cay_gao.xuan.png!)
  // Thân cây gạo thẳng thon màu xám bạc nhạt có bạnh gốc
  fillPoly(p, [
    [31, 20], [36, 20], [38, 63], [43, 73], [35, 72], [32, 74], [24, 73], [29, 63]
  ], (x, y) => x < 33 ? STONE[4] : x < 36 ? STONE[3] : STONE[2]);
  brushPolyline(p, [[31, 20], [29, 63], [24, 73]], { color: GT[1], dryColor: GT[2], minW: 0.7, maxW: 1.2, dry: 0.08, seed: 731 });
  brushPolyline(p, [[36, 20], [38, 63], [43, 73]], { color: GT[1], dryColor: GT[2], minW: 0.7, maxW: 1.2, dry: 0.08, seed: 733 });
  brushPolyline(p, [[33, 30], [33, 66]], { color: STONE[2], dryColor: GT[3], minW: 0.45, maxW: 0.7, dry: 0.25, seed: 735 });

  // Các tầng cành cây gạo vươn ngang-chếch lên đặc trưng (4 tầng rõ ràng!)
  const gaoBranches = [
    [[30, 50], [18, 45], [12, 41]],
    [[37, 49], [49, 44], [55, 40]],
    [[30, 38], [19, 32], [14, 27]],
    [[36, 37], [48, 31], [54, 26]],
    [[31, 27], [22, 21], [18, 16]],
    [[35, 26], [44, 20], [49, 15]],
    [[33, 21], [33, 12]],
  ];
  for (let i = 0; i < gaoBranches.length; i++) {
    brushPolyline(p, gaoBranches[i], { color: GT[1], dryColor: GT[2], minW: 0.65, maxW: 1.2, taper: 0.15, dry: 0.06, seed: 740 + i });
  }
  // Vài chùm lá non xanh nhạt điểm ở ngọn cành (như cay_gao.xuan.png)
  for (const [lx, ly, rx, ry] of [[18, 42, 6, 3.5], [49, 41, 6, 3.5], [22, 19, 5.5, 3.5], [45, 19, 5.5, 3.5], [33, 13, 6.5, 4]]) {
    fillOrganicBlob(p, lx, ly, rx, ry, (x, y, d, dx, dy) => dy < 0 ? CO[4] : LD[3], { wobble: 0.14, seed: lx + ly });
    strokeOrganicBlob(p, lx, ly, rx, ry, { wobble: 0.14, seed: lx + ly, a0: -2.8, a1: -0.2, color: GT[2], dryColor: LD[2], minW: 0.45, maxW: 0.8, dry: 0.2 });
  }
  // CHÙM HOA GẠO ĐỎ RỰC dọc cành (dùng màu áo đỏ #B9373A + ngói sáng #DC8050 + nhị vàng nhạt — nhận ra ngay từ xa!)
  const blossoms = [
    [13, 41, 3.2], [20, 44, 3.5], [26, 47, 3.0],
    [44, 45, 3.2], [51, 42, 3.4], [55, 39, 2.8],
    [15, 27, 3.2], [22, 31, 3.5], [28, 35, 3.0],
    [41, 34, 3.2], [48, 30, 3.4], [54, 26, 2.9],
    [18, 16, 3.0], [25, 20, 3.2], [33, 11, 3.6], [33, 18, 3.0],
    [42, 19, 3.2], [49, 15, 3.0], [34, 28, 2.9],
  ];
  for (const [bx, by, br] of blossoms) {
    fillOrganicBlob(p, bx, by, br, br * 0.85, (x, y, d, dx, dy) => {
      if (d < 0.35) return NGOI[4];
      return (dx + dy < 0) ? NGOI[3] : DO_GAO;
    }, { wobble: 0.18, freq: 5, seed: bx * 7 + by });
    p.set(Math.round(bx), Math.round(by), NGOI[5]);
  }
  // Vài bông gạo đỏ rơi lác đác dưới gốc cây
  for (const [fx, fy] of [[21, 74], [28, 76], [39, 75], [45, 73]]) {
    p.set(fx, fy, DO_GAO); p.set(fx + 1, fy, NGOI[4]);
  }

  // 4. CỔNG CHỢ TO NỔI BẬT (trung tâm, x=48..96, y=30..75 — hình chủ số 2!)
  const gx = 72;
  // Hai trụ cổng gạch trát vôi vàng có chân đế gạch đỏ
  for (const side of [-1, 1]) {
    const px0 = side < 0 ? gx - 18 : gx + 9;
    // Đế trụ gạch đỏ
    p.rect(px0 - 1, 70, 11, 5, GACH[3]);
    p.rect(px0 - 1, 70, 11, 1, GACH[4]);
    // Thân trụ vôi vàng
    p.rect(px0, 48, 9, 22, side < 0 ? VOI[5] : VOI[4]);
    p.rect(px0 + 7, 48, 2, 22, VOI[3]);
    // Ô trang trí dọc giả câu đối (chỉ nét khung gạch trầm, KHÔNG có chữ!)
    p.rect(px0 + 2, 52, 5, 14, VUA[4]);
    p.rect(px0 + 3, 54, 3, 10, GACH[3]);
    p.rect(px0 + 4, 55, 1, 8, VOI[4]);
    // Viền bút lông trụ cổng
    brushPolyline(p, [[px0, 48], [px0, 74], [px0 + 9, 74], [px0 + 9, 48]],
      { color: GT[1], dryColor: GT[2], minW: 0.65, maxW: 1.05, taper: 0.05, dry: 0.08, seed: 760 + side });
  }
  // Xà ngang cổng trên lối đi trống (giữa 2 trụ để thoáng cho người đi lọt!)
  p.rect(gx - 9, 48, 18, 7, VOI[4]);
  p.rect(gx - 7, 49, 14, 5, NGOI[2]);
  // Ba hoa văn tròn nhỏ (giống cong_lang.xong.png, không phải chữ)
  for (const dx of [-4, 0, 4]) { p.set(gx + dx, 51, VOI[5]); p.set(gx + dx, 52, THOC[4]); }
  brushPolyline(p, [[gx - 18, 48], [gx + 18, 48]], { color: GT[1], dryColor: GT[2], minW: 0.65, maxW: 1.0, dry: 0.05, seed: 765 });
  brushPolyline(p, [[gx - 9, 55], [gx + 9, 55]], { color: GT[1], dryColor: GT[2], minW: 0.6, maxW: 0.95, dry: 0.05, seed: 766 });

  // Mái ngói cổng chợ cong duyên dáng có đầu đao nhẹ và bờ nóc vữa
  fillPoly(p, [
    [gx - 14, 34], [gx + 14, 34],
    [gx + 24, 48], [gx - 24, 48]
  ], (x, y) => {
    const side = (x - gx) / 24;
    const t = (y - 34) / 14;
    if (t > 0.85) return NGOI[2];
    if (side < -0.1) return NGOI[5];
    if (side < 0.45) return NGOI[4];
    return NGOI[3];
  });
  // Gân ngói chạy dọc theo dốc mái
  for (let i = -4; i <= 4; i++) {
    brushPolyline(p, [[gx + i * 3.1, 35], [gx + i * 5.0, 47]],
      { color: NGOI[2], dryColor: GT[3], minW: 0.45, maxW: 0.65, dry: 0.2, seed: 770 + i });
  }
  // Bờ nóc vữa + đỉnh nhô nhẹ giữa nóc + hai góc mái hơi vểnh
  p.rect(gx - 14, 32, 29, 2, VUA[5]);
  p.rect(gx - 2, 30, 5, 3, VUA[5]);
  brushPolyline(p, [[gx - 26, 46], [gx - 24, 48], [gx - 14, 33], [gx - 2, 33], [gx, 30], [gx + 2, 33], [gx + 14, 33], [gx + 24, 48], [gx + 26, 46]],
    { color: GT[1], dryColor: GT[2], minW: 0.7, maxW: 1.15, taper: 0.06, dry: 0.06, seed: 781 });
  brushPolyline(p, [[gx - 25, 48], [gx + 25, 48]],
    { color: GT[1], dryColor: GT[2], minW: 0.65, maxW: 1.0, dry: 0.08, seed: 783 });

  // 5. Vài nét cỏ mảnh ở các rìa để mép hình tan dần vào giấy
  inkGrassTuft(p, 15, 69, 0.9, GT[2], GT[3], 791);
  inkGrassTuft(p, 134, 70, 0.9, GT[2], GT[3], 793);
  inkGrassTuft(p, 92, 31, 0.85, GT[2], GT[3], 795);

  validate('ban_do_giay.pho_cho', p, 144, 96);
  return p;
}

// ============================================================================
// 3. VÙNG ĐỒI TRE: ban_do_giay.doi_tre.png (144 × 96)
// Đặt ở (248, 36). Hình chủ to: Đồi tầng xếp lớp, cụm tre cao mảnh có đốt & lá nhọn,
// và con suối uốn lượn chảy qua khe đồi.
// ============================================================================
function drawRegionDoiTre() {
  const p = new P(144, 96);

  // Hàm vẽ một thân tre mảnh có đốt và chùm lá tre nhọn đặc trưng (KHÔNG vẽ thành tán tròn!)
  function drawBambooCulm(x0, y0, x1, y1, bow, colorStem, seed) {
    const cx = (x0 + x1) * 0.5 + bow, cy = (y0 + y1) * 0.5;
    const pts = quadPts(x0, y0, cx, cy, x1, y1, 20);
    // Thân tre xanh nhạt + nét mực mảnh
    brushPolyline(p, pts, { color: colorStem, dryColor: LD[3], minW: 1.0, maxW: 1.45, taper: 0.12, dry: 0.04, seed });
    brushPolyline(p, pts, { color: GT[2], dryColor: GT[3], minW: 0.45, maxW: 0.65, taper: 0.15, dry: 0.25, seed: seed + 1 });
    // Các mấu đốt tre ngang mảnh dọc thân
    for (let k = 4; k < pts.length - 3; k += 4) {
      const [nx, ny] = pts[k];
      p.set(Math.round(nx - 1), Math.round(ny), GT[1]);
      p.set(Math.round(nx), Math.round(ny), GT[1]);
      p.set(Math.round(nx + 1), Math.round(ny), GT[2]);
    }
    // Chùm lá tre thon nhọn xòe ra từ 2-3 đốt ngọn!
    const nodes = [pts[pts.length - 1], pts[pts.length - 5], pts[pts.length - 9]];
    const leafAngles = [-2.55, -2.05, -0.75, -0.25, 0.35];
    nodes.forEach(([nx, ny], ni) => {
      if (!nx) return;
      const count = ni === 0 ? 4 : 3;
      for (let j = 0; j < count; j++) {
        const ang = leafAngles[(j + ni + seed) % leafAngles.length] + (hash2(j, ni, seed) - 0.5) * 0.3;
        const len = 7 + (j % 3) * 2.5;
        const lx = nx + Math.cos(ang) * len;
        const ly = ny + Math.sin(ang) * len + 2.2;
        const mx = (nx + lx) * 0.5, my = (ny + ly) * 0.5 - 1.2;
        const lCol = (j + ni) % 2 === 0 ? LA[3] : TRE[3];
        brushPolyline(p, quadPts(nx, ny, mx, my, lx, ly, 8), {
          color: lCol, dryColor: LD[2], minW: 0.55, maxW: 1.05, taper: 0.35, dry: 0.05, seed: seed + ni * 11 + j
        });
        // Viền gân lá mảnh bằng mực nhạt
        brushPolyline(p, quadPts(nx, ny, mx, my, lx, ly, 6), {
          color: GT[2], dryColor: GT[3], minW: 0.4, maxW: 0.5, taper: 0.3, dry: 0.45, seed: seed + 50 + j
        });
      }
    });
  }

  // 1. ĐỒI TẦNG XẾP LỚP (3 ngọn đồi lồng nhau kiểu tranh sơn thủy nhạt)
  // Tầng đồi xa (trên-giữa & phải, màu sương cỏ đông nhạt)
  const hillFar = [[28, 46], ...quadPts(28, 46, 70, 14, 118, 44, 24), [118, 56], [28, 56]];
  fillPoly(p, hillFar, (x, y) => y < 32 ? CD[5] : CD[4]);
  brushPolyline(p, quadPts(26, 46, 70, 14, 120, 44, 26), { color: GT[3], dryColor: VUA[1], minW: 0.55, maxW: 1.0, taper: 0.2, dry: 0.2, seed: 801 });

  // Tầng đồi giữa bên trái (rộng, nơi cụm tre chính đứng sừng sững!)
  const hillLeft = [[10, 66], ...quadPts(10, 66, 42, 30, 82, 62, 24), [76, 78], [16, 76]];
  fillPoly(p, hillLeft, (x, y) => {
    const t = (y - 38) / 38;
    return t < 0.38 ? CO[5] : t < 0.72 ? CD[4] : CD[3];
  });
  brushPolyline(p, quadPts(9, 66, 42, 30, 82, 62, 26), { color: GT[1], dryColor: GT[2], minW: 0.65, maxW: 1.15, taper: 0.16, dry: 0.14, seed: 805 });
  // Vài nét sườn đồi mảnh
  brushPolyline(p, quadPts(20, 58, 38, 49, 58, 59, 16), { color: GT[3], dryColor: CD[2], minW: 0.45, maxW: 0.65, dry: 0.28, seed: 807 });

  // Tầng đồi giữa-phải (hạ dốc xuống khe suối)
  const hillRight = [[78, 62], ...quadPts(78, 62, 108, 36, 136, 66, 22), [132, 80], [82, 80]];
  fillPoly(p, hillRight, (x, y) => (y - 44) < 18 ? CO[5] : CD[4]);
  brushPolyline(p, quadPts(78, 62, 108, 36, 136, 66, 24), { color: GT[2], dryColor: GT[3], minW: 0.6, maxW: 1.05, taper: 0.18, dry: 0.16, seed: 809 });
  brushPolyline(p, quadPts(94, 62, 110, 54, 126, 64, 14), { color: GT[3], dryColor: CD[2], minW: 0.45, maxW: 0.65, dry: 0.3, seed: 811 });

  // 2. CON SUỐI uốn lượn mềm mại chảy từ khe đồi trên xuống góc dưới-phải!
  const streamCenter = t => {
    const y = lerp(34, 88, t);
    const x = 76 + Math.sin(t * Math.PI * 2.1 + 0.4) * 11 + t * 18;
    return [x, y];
  };
  const sLeft = [], sRight = [];
  for (let i = 0; i <= 28; i++) {
    const t = i / 28;
    const [sx, sy] = streamCenter(t);
    const hw = lerp(2.6, 8.2, t);
    sLeft.push([sx - hw, sy]);
    sRight.push([sx + hw, sy]);
  }
  const streamPoly = [...sLeft, ...sRight.slice().reverse()];
  fillPoly(p, streamPoly, (x, y) => {
    const t = clamp((y - 34) / 54, 0, 1);
    const [sx] = streamCenter(t);
    const hw = lerp(2.6, 8.2, t);
    const u = Math.abs(x - sx) / Math.max(1, hw);
    if (u < 0.38) return NUOC[5];
    if (u < 0.78) return NUOC[4];
    return NUOC[3];
  });
  // Bờ suối nét bút lông mảnh (đứt dần về cuối để tan vào giấy)
  brushPolyline(p, sLeft, { color: GT[2], dryColor: GT[3], minW: 0.55, maxW: 0.95, taper: 0.14, dry: 0.16, seed: 821 });
  brushPolyline(p, sRight, { color: GT[2], dryColor: GT[3], minW: 0.55, maxW: 0.95, taper: 0.14, dry: 0.18, seed: 823 });
  // Sóng chảy xuôi dòng và 3 hòn đá cuội nhỏ bên bờ suối
  for (const [t0, t1, off] of [[0.18, 0.45, -0.5], [0.48, 0.76, 1.5], [0.68, 0.92, -2.0]]) {
    const pts = [];
    for (let i = 0; i <= 10; i++) {
      const [sx, sy] = streamCenter(lerp(t0, t1, i / 10));
      pts.push([sx + off, sy]);
    }
    brushPolyline(p, pts, { color: NUOC[2], dryColor: NUOC[3], minW: 0.4, maxW: 0.65, taper: 0.2, dry: 0.15, seed: 830 + Math.round(t0 * 100) });
  }
  for (const [rx, ry, rw, rh] of [[73, 58, 3.6, 2.2], [87, 68, 4.2, 2.4], [81, 79, 3.4, 2.0]]) {
    fillOrganicBlob(p, rx, ry, rw, rh, (x, y, d, dx, dy) => dy < 0 ? STONE[4] : STONE[3], { wobble: 0.1, seed: rx });
    strokeOrganicBlob(p, rx, ry, rw, rh, { wobble: 0.1, seed: rx, a0: -2.9, a1: 2.6, color: GT[2], dryColor: GT[3], minW: 0.45, maxW: 0.75, dry: 0.15 });
  }

  // 3. CỤM TRE CAO RÕ ĐỐT VÀ LÁ NHỌN (hình chủ chính trên hai sườn đồi!)
  // Cụm tre lớn bên đồi trái (7 thân cong vươn duyên dáng, cao rõ rệt!)
  drawBambooCulm(26, 67, 17, 22, -4, TRE[3], 841);
  drawBambooCulm(33, 68, 28, 12, -3, TRE[4], 845);
  drawBambooCulm(39, 69, 39, 10, 2,  TRE[3], 849);
  drawBambooCulm(46, 68, 52, 14, 5,  TRE[4], 853);
  drawBambooCulm(52, 66, 62, 24, 5,  LA[3],  857);
  drawBambooCulm(22, 65, 13, 34, -4, LD[3],  861);
  drawBambooCulm(58, 67, 68, 34, 4,  LD[3],  865);

  // Cụm tre thứ hai bên đồi phải (4 thân thanh thoát cân bố cục!)
  drawBambooCulm(104, 57, 99, 20, -3, TRE[3], 871);
  drawBambooCulm(110, 58, 111, 16, 1, TRE[4], 875);
  drawBambooCulm(116, 59, 123, 22, 4, TRE[3], 879);
  drawBambooCulm(121, 61, 131, 32, 4, LD[3],  883);

  // 4. Nét cỏ đồi thưa làm tan mép dưới & hai bên vào giấy
  inkGrassTuft(p, 20, 76, 1.0, GT[2], GT[3], 891);
  inkGrassTuft(p, 48, 79, 0.95, GT[2], GT[3], 893);
  inkGrassTuft(p, 66, 83, 0.9, GT[2], GT[3], 895);
  inkGrassTuft(p, 124, 79, 0.9, GT[2], GT[3], 897);

  validate('ban_do_giay.doi_tre', p, 144, 96);
  return p;
}

// ============================================================================
// 4. VÙNG BÃI SÔNG: ban_do_giay.bai_song.png (144 × 96)
// Đặt ở (328, 280), nằm ngay khúc uốn của con sông bên phải.
// Hình chủ to: Bãi cát cong rộng, bến đò cọc gỗ, và Con đò có mui cong rõ ràng!
// ============================================================================
function drawRegionBaiSong() {
  const p = new P(144, 96);

  // 1. VÙNG NƯỚC SÔNG bên phải-dưới (tan mềm sang phải để ăn liền với dòng sông lớn trên tờ giấy!)
  fillOrganicBlob(p, 96, 62, 42, 24, (x, y, d, dx, dy) => {
    if (d > 0.94) return null;
    if (dx > 0.55 && d > 0.72) return NUOC[5];
    return d < 0.52 ? NUOC[5] : NUOC[4];
  }, { wobble: 0.14, freq: 3, seed: 901 });
  // Sóng nước mảnh chảy về phía sông lớn bên phải
  for (const [wx, wy, wlen, sd] of [[68, 77, 22, 903], [96, 81, 24, 905], [108, 44, 20, 907], [116, 68, 18, 909], [84, 38, 16, 911]]) {
    brushPolyline(p, quadPts(wx, wy, wx + wlen * 0.5, wy - 2, wx + wlen, wy, 12),
      { color: NUOC[2], dryColor: NUOC[3], minW: 0.45, maxW: 0.7, taper: 0.25, dry: 0.18, seed: sd });
  }

  // 2. BÃI CÁT BỒI CONG RỘNG (bên trái và trên-giữa, x=12..94, y=22..78) — hình chủ số 1!
  fillOrganicBlob(p, 49, 51, 38, 25, (x, y, d, dx, dy) => {
    if (d > 0.95) return null;
    if (d > 0.76) return DAT[4]; // dải cát ẩm sát mép nước
    return (dx + dy < 0.15) ? VOI[5] : DAT[5];
  }, { wobble: 0.15, freq: 3.1, seed: 915 });
  // Đường mép bãi cát tiếp giáp mặt nước bằng nét bút lông uốn mềm (bỏ thoáng phía tây để tan vào giấy!)
  strokeOrganicBlob(p, 49, 51, 38, 25, {
    wobble: 0.15, freq: 3.1, seed: 915, a0: -0.95, a1: 2.35,
    color: GT[2], dryColor: GT[3], minW: 0.6, maxW: 1.05, taper: 0.16, dry: 0.15
  });
  // Đường gợn cồn cát phẳng mảnh đặc trưng của bãi bồi
  brushPolyline(p, quadPts(24, 48, 44, 41, 66, 46, 18), { color: DAT[3], dryColor: GT[3], minW: 0.45, maxW: 0.7, taper: 0.22, dry: 0.24, seed: 919 });
  brushPolyline(p, quadPts(28, 60, 48, 56, 65, 62, 18), { color: DAT[3], dryColor: GT[3], minW: 0.45, maxW: 0.65, taper: 0.22, dry: 0.28, seed: 921 });

  // Khóm lau sậy cao rủ bên mép trái bãi cát (tạo hồn bãi sông Bắc Bộ!)
  for (const [rx, ry, h, lean, sd] of [
    [18, 52, 20, -4, 925], [22, 54, 24, -2, 927], [26, 51, 22, 2, 929],
    [30, 55, 18, 4, 931], [35, 36, 17, -3, 933], [39, 37, 19, 2, 935]
  ]) {
    const tx = rx + lean, ty = ry - h;
    brushPolyline(p, quadPts(rx, ry, rx + lean * 0.3, ry - h * 0.6, tx, ty, 12),
      { color: LD[2], dryColor: GT[2], minW: 0.5, maxW: 0.75, taper: 0.2, dry: 0.08, seed: sd });
    // Bông lau trắng-vàng mềm ở ngọn
    brushPolyline(p, [[tx, ty], [tx + Math.sign(lean || 1) * 3, ty - 2]],
      { color: VUA[5], dryColor: VUA[3], minW: 1.0, maxW: 1.4, taper: 0.2, dry: 0, seed: sd + 1 });
    p.set(Math.round(tx), Math.round(ty - 1), GT[3]);
  }
  // Vài bụi cỏ cát mảnh phía trên (chỗ lối từ làng xuống bến)
  inkGrassTuft(p, 52, 26, 0.9, GT[2], GT[3], 937);
  inkGrassTuft(p, 26, 72, 0.95, GT[2], GT[3], 939);

  // 3. BẾN ĐÒ (cầu ván gỗ ngắn và cọc buộc đò vươn từ bãi cát ra mặt nước, x=56..84, y=38..52)
  // Cọc gỗ cắm dưới nước
  for (const [px, py] of [[66, 48], [74, 48], [82, 47], [60, 44]]) {
    brushPolyline(p, [[px, py - 3], [px, py + 5]], { color: GT[1], dryColor: GT[2], minW: 0.75, maxW: 1.05, dry: 0, seed: px });
  }
  // Mặt ván bến đò
  fillPoly(p, [[56, 42], [84, 41], [85, 48], [56, 49]], (x, y) => y < 45 ? GO[4] : GO[3]);
  brushPolyline(p, [[56, 42], [84, 41], [85, 48], [56, 49]], { color: GT[1], dryColor: GT[2], minW: 0.6, maxW: 0.95, dry: 0.08, seed: 943 });
  for (let x = 60; x <= 81; x += 4) {
    brushPolyline(p, [[x, 42], [x, 48]], { color: GT[2], dryColor: GT[3], minW: 0.45, maxW: 0.6, dry: 0.1, seed: x + 3 });
  }
  // Cọc buộc đò cao ở đầu bến (x=82) + dây thừng 1 px mảnh chùng nối tới mũi đò!
  brushPolyline(p, [[82, 35], [82, 47]], { color: GT[1], dryColor: GT[2], minW: 0.8, maxW: 1.1, dry: 0, seed: 945 });
  brushPolyline(p, quadPts(82, 38, 86, 49, 77, 57, 14), { color: GT[2], dryColor: GT[3], minW: 0.45, maxW: 0.6, dry: 0.15, seed: 947 });

  // 4. CON ĐÒ LỚN NỔI BẬT (x=68..134, y=45..76) — hình chủ số 2, nhìn một cái nhận ra ngay!
  // Bóng nước dưới đáy đò
  fillOrganicBlob(p, 102, 72, 27, 4.5, (x, y, d) => d < 0.7 ? NUOC[3] : NUOC[4], { wobble: 0.08, seed: 951 });
  // Sào đẩy tre gác chéo phía lái đò
  brushPolyline(p, [[114, 58], [136, 43]], { color: TK[3], dryColor: TK[2], minW: 0.8, maxW: 1.0, dry: 0.05, seed: 953 });
  brushPolyline(p, [[114, 58], [136, 43]], { color: GT[2], dryColor: GT[3], minW: 0.4, maxW: 0.5, dry: 0.3, seed: 954 });

  // Mui thuyền cót tre uốn vòm cao đặc trưng của đò sông Bắc Bộ (giống thuyen.png!)
  const canopyPts = [
    [88, 61], ...quadPts(88, 61, 91, 44, 103, 44, 10),
    ...quadPts(103, 44, 115, 44, 118, 61, 10)
  ];
  fillPoly(p, canopyPts, (x, y) => {
    if (x < 97) return TK[5];
    if (x < 109) return TK[4];
    return TK[3];
  });
  // Miệng vòm tối bên trong mui đò (nhìn nghiêng 3/4 về mũi trái)
  fillPoly(p, [[88, 61], ...quadPts(88, 61, 90, 49, 95, 49, 8), [95, 61]], GT[2]);
  // Các nan nẹp tre uốn cong dọc mui đò
  for (const cx of [96, 103, 110]) {
    brushPolyline(p, quadPts(cx, 61, cx + 1, 51, cx, 45, 10), { color: GT[2], dryColor: TK[2], minW: 0.5, maxW: 0.8, dry: 0.12, seed: cx });
  }
  brushPolyline(p, canopyPts, { color: GT[1], dryColor: GT[2], minW: 0.65, maxW: 1.1, taper: 0.05, dry: 0.06, seed: 957 });

  // Thân đò gỗ cong vút hai đầu mũi-lái
  const hullPts = [
    [71, 54], [79, 59], [103, 60], [125, 59], [133, 53],
    [129, 64], [121, 70], [103, 72], [84, 70], [75, 64]
  ];
  fillPoly(p, hullPts, (x, y) => {
    if (y <= 60) return GO[4]; // cạp mạn bắt sáng
    if (y <= 65) return GO[3];
    return GO[2]; // lườn đò sẫm gần mặt nước
  });
  // Nét ghép ván mạn cong & viền bút lông sắc nét
  brushPolyline(p, quadPts(76, 63, 103, 66, 128, 63, 18), { color: GT[2], dryColor: GT[3], minW: 0.45, maxW: 0.7, dry: 0.14, seed: 961 });
  brushPolyline(p, [...hullPts, hullPts[0]], { color: GT[1], dryColor: GT[2], minW: 0.7, maxW: 1.2, taper: 0.04, dry: 0.06, seed: 963 });
  // Sóng rẽ nước mảnh dưới lườn đò
  brushPolyline(p, quadPts(76, 72, 102, 75, 127, 72, 18), { color: NUOC[2], dryColor: GT[3], minW: 0.45, maxW: 0.75, taper: 0.2, dry: 0.16, seed: 965 });

  validate('ban_do_giay.bai_song', p, 144, 96);
  return p;
}

// ============================================================================
// 5. VÙNG ĐỒNG BÊN SÔNG: ban_do_giay.dong_ben_song.png (144 × 96)
// Đặt ở (472, 160), ngay bên bờ đông của sông lớn.
// Hình chủ to: Bờ nước thẳng-mềm chạy dọc cạnh trái + Cánh đồng lúa lớn thẳng hàng
// với bờ nước (nhiều thửa ruộng đều tăm tắp, mương thẳng, chòi canh nhỏ và cò trắng).
// ============================================================================
function drawRegionDongBenSong() {
  const p = new P(144, 96);

  // 1. BỜ NƯỚC chạy dọc bên trái (x=6..26, y=12..86), thẳng hàng tự nhiên với sông lớn bên trái!
  const bankX = y => 22 + Math.sin((y - 16) * 0.055) * 2.2;
  const bankPts = [];
  for (let y = 12; y <= 84; y += 2) {
    const bx = bankX(y);
    bankPts.push([bx, y]);
    // Dải nước ven bờ bên trái bờ đê (tan dần sang mép trái x=5..bx)
    const wSpan = 10 + Math.round(Math.sin(y * 0.09) * 2.5);
    const fadeEdge = (y < 18 || y > 78) ? 5 : 0;
    for (let x = Math.max(4, Math.round(bx - wSpan + fadeEdge)); x < Math.round(bx); x++) {
      const dist = bx - x;
      p.set(x, y, dist < 3 ? NUOC[3] : dist < 7 ? NUOC[4] : NUOC[5]);
      if (y + 1 <= 84) p.set(x, y + 1, dist < 3 ? NUOC[3] : dist < 7 ? NUOC[4] : NUOC[5]);
    }
  }
  // Nét sóng mảnh dọc bờ nước bên trái
  brushPolyline(p, quadPts(13, 24, 15, 36, 13, 46, 12), { color: NUOC[2], dryColor: NUOC[3], minW: 0.45, maxW: 0.65, taper: 0.25, dry: 0.16, seed: 1001 });
  brushPolyline(p, quadPts(14, 56, 16, 67, 13, 77, 12), { color: NUOC[2], dryColor: NUOC[3], minW: 0.45, maxW: 0.65, taper: 0.25, dry: 0.16, seed: 1003 });
  // Đường bờ nước bằng nét bút lông mực gỗ tối bậc 1-2
  brushPolyline(p, bankPts, { color: GT[1], dryColor: GT[2], minW: 0.75, maxW: 1.25, taper: 0.12, dry: 0.1, seed: 1005 });

  // Con đê cỏ hẹp thẳng song song ngay sát bờ nước (x = bx..bx+6)
  const dykeRight = bankPts.map(([bx, y]) => [bx + 6, y]);
  fillPoly(p, [...bankPts, ...dykeRight.slice().reverse()], (x, y) => (x - bankX(y)) < 3 ? CO[5] : CD[4]);
  brushPolyline(p, dykeRight, { color: GT[2], dryColor: GT[3], minW: 0.5, maxW: 0.8, taper: 0.15, dry: 0.2, seed: 1007 });

  // 2. CÁNH ĐỒNG LỚN THẲNG HÀNG VỚI BỜ NƯỚC (x=31..134, y=15..83)
  // Lưới 4 hàng × 3 cột thửa ruộng chữ nhật thẳng hàng tăm tắp, thẳng song song với bờ nước!
  const cols = [31, 65, 99, 131];
  const rows = [16, 33, 50, 67, 83];
  const cellColors = [
    [CO[4],  CT[4],  CO[5]],
    [CT[5],  CO[4],  NR[3]],
    [CO[5],  THOC[4],CO[4]],
    [NR[3],  CO[5],  CT[4]],
  ];
  const cellStyles = [
    ['rice', 'gold', 'rice'],
    ['gold', 'rice', 'water'],
    ['rice', 'gold', 'rice'],
    ['water','rice', 'gold'],
  ];

  for (let r = 0; r < 4; r++) {
    for (let c = 0; c < 3; c++) {
      // Bỏ góc trên-phải và dưới-phải một chút để mép cánh đồng tan tự nhiên, không cắt vuông đơ!
      const x0 = cols[c] + 1;
      const x1 = cols[c + 1] - 1 - (c === 2 && (r === 0 || r === 3) ? 6 : 0);
      const y0 = rows[r] + 1 + (r === 0 && c === 2 ? 3 : 0);
      const y1 = rows[r + 1] - 1 - (r === 3 && c === 2 ? 3 : 0);
      const poly = [[x0, y0], [x1, y0], [x1, y1], [x0, y1]];
      fillPoly(p, poly, cellColors[r][c]);

      // Họa tiết hàng lúa thẳng tắp bên trong từng thửa ruộng (nhìn là biết đồng lúa, không phải ô vuông trống!)
      const st = cellStyles[r][c];
      const lineCol = st === 'rice' ? LD[3] : st === 'gold' ? CT[2] : NUOC[3];
      for (let ly = y0 + 3; ly <= y1 - 3; ly += 4) {
        brushPolyline(p, [[x0 + 3, ly], [x1 - 3, ly]], {
          color: lineCol, dryColor: lineCol, minW: 0.4, maxW: 0.55, taper: 0.1, dry: 0.32, seed: 1020 + r * 17 + c * 5 + ly
        });
      }
    }
  }

  // Các bờ ruộng ngang và dọc thẳng hàng sắc nét bằng nét bút lông (tan thưa dần ra rìa phải/trên/dưới!)
  for (let r = 0; r < rows.length; r++) {
    const ry = rows[r];
    const xStart = 30;
    const xEnd = (r === 0 || r === rows.length - 1) ? 123 : 134;
    brushPolyline(p, [[xStart, ry], [xEnd, ry]], {
      color: (r === 0 || r === rows.length - 1) ? GT[2] : GT[1],
      dryColor: GT[3], minW: 0.55, maxW: 0.95, taper: 0.12, dry: (r === 0 || r === rows.length - 1) ? 0.28 : 0.12, seed: 1050 + r
    });
  }
  for (let c = 0; c < cols.length; c++) {
    const cx = cols[c];
    const yStart = c === cols.length - 1 ? 22 : 14;
    const yEnd = c === cols.length - 1 ? 77 : 85;
    brushPolyline(p, [[cx, yStart], [cx, yEnd]], {
      color: c === cols.length - 1 ? GT[2] : GT[1],
      dryColor: GT[3], minW: 0.55, maxW: 0.95, taper: 0.12, dry: c === cols.length - 1 ? 0.3 : 0.12, seed: 1060 + c
    });
  }

  // Mương dẫn nước nhỏ chạy ngang từ bờ sông vào giữa cánh đồng tại y=49..51
  brushPolyline(p, [[26, 50], [100, 50]], { color: NUOC[3], dryColor: NUOC[4], minW: 1.0, maxW: 1.3, dry: 0.08, seed: 1071 });

  // 3. Một chòi canh đồng mái tranh thật nhỏ ở góc trên-phải & hai chấm cò trắng nhỏ cho hồn đồng quê!
  drawInkThatchHouse(p, 114, 31, { w: 15, wallH: 5, roofH: 6, seed: 1075 });
  // Hai con cò trắng bé xíu đậu trên bờ ruộng (trắng VUA[5] + chân mảnh GT[2])
  for (const [ex, ey] of [[52, 65], [84, 31]]) {
    p.set(ex, ey, VUA[5]); p.set(ex + 1, ey, VUA[5]); p.set(ex + 2, ey - 1, VUA[5]); p.set(ex + 3, ey - 1, THOC[3]);
    p.set(ex, ey + 1, GT[2]); p.set(ex + 1, ey + 1, GT[2]);
  }
  // Vài khóm lau/cỏ dọc bờ đê và mép đồng
  inkGrassTuft(p, 25, 22, 0.9, GT[2], GT[3], 1081);
  inkGrassTuft(p, 25, 76, 0.95, GT[2], GT[3], 1083);
  inkGrassTuft(p, 134, 48, 0.85, GT[2], GT[3], 1085);

  validate('ban_do_giay.dong_ben_song', p, 144, 96);
  return p;
}

// ============================================================================
// 6. TỜ GIẤY BẢN ĐỒ: ban_do_giay.png (640 × 400)
// Giấy dó cũ mép sờn không đều, nếp gấp chữ thập bậc màu nhẹ, vết ố phẳng màu,
// không rắc chấm, chừa trống 5 khung vùng không viền, sông bên phải có nét sóng mảnh,
// đường cái đứt đoạn nối các vùng, Rừng già góc trên trái (48,28) 168×104,
// la bàn cánh sen tám cánh góc dưới trái.
// ============================================================================

// Trục sông bên phải: uốn lượn tự nhiên từ trên xuống, lách giữa lang_cu (x<=391) & dong_ben_song (x>=472),
// rồi uốn vòng sang đông ôm quanh bai_song (x<=471, y>=280) — không hề cắt vào 5 khung trống!
function riverCenterX(y) {
  // Dùng nội suy Catmull-Rom / piecewise smooth qua các mốc chọn kỹ
  const pts = [
    [0, 474],
    [40, 458],
    [95, 439],
    [145, 430],
    [185, 428],
    [225, 434],
    [248, 444],
    [258, 454],
    [270, 476],
    [284, 496],
    [315, 514],
    [352, 507],
    [400, 488],
  ];
  if (y <= pts[0][0]) return pts[0][1];
  for (let i = 0; i < pts.length - 1; i++) {
    const [y0, x0] = pts[i], [y1, x1] = pts[i + 1];
    if (y <= y1) {
      const t = (y - y0) / (y1 - y0);
      const s = t * t * (3 - 2 * t);
      return lerp(x0, x1, s);
    }
  }
  return pts[pts.length - 1][1];
}

function riverHalfW(y) {
  if (y < 140) return lerp(20, 18.5, y / 140);
  if (y < 245) return 17.5 + Math.sin((y - 140) * 0.04) * 1.2;
  if (y < 285) return 15.8; // hơi thu gọn nhẹ qua khúc cua giữa dong_ben_song và bai_song để chừa khoảng giấy sạch
  return lerp(16.5, 22.5, (y - 285) / 115);
}

// Hình dáng tờ giấy dó mép sờn không đều (có vài vết mẻ nhỏ và vết sờn ở 4 đầu nếp gấp)
function paperMask(x, y) {
  const W = 640, H = 400;
  // Mép gợn nhẹ + rách sờn nhỏ tất định (không đối xứng máy móc)
  const topEdge = 9
    + Math.sin(x * 0.023 + 0.4) * 2.2
    + Math.sin(x * 0.071 + 1.9) * 1.3
    + (fbm(x * 0.09, 1.3, 5, 2) - 0.5) * 4.5
    + (Math.abs(x - 320) < 5 ? (5 - Math.abs(x - 320)) * 0.85 : 0) // mẻ nhỏ ở đầu nếp gấp đứng
    + (Math.abs(x - 148) < 4 ? (4 - Math.abs(x - 148)) * 0.9 : 0)
    + (Math.abs(x - 534) < 5 ? (5 - Math.abs(x - 534)) * 0.7 : 0);

  const botEdge = H - 10
    - Math.sin(x * 0.019 + 2.1) * 2.3
    - Math.sin(x * 0.067 + 0.7) * 1.4
    - (fbm(x * 0.09, 7.7, 9, 2) - 0.5) * 4.5
    - (Math.abs(x - 320) < 5 ? (5 - Math.abs(x - 320)) * 0.9 : 0) // mẻ nhỏ ở chân nếp gấp đứng
    - (Math.abs(x - 212) < 4 ? (4 - Math.abs(x - 212)) * 0.95 : 0)
    - (Math.abs(x - 456) < 4 ? (4 - Math.abs(x - 456)) * 0.75 : 0);

  const leftEdge = 10
    + Math.sin(y * 0.029 + 1.1) * 2.4
    + Math.sin(y * 0.083 + 2.4) * 1.3
    + (fbm(2.1, y * 0.09, 13, 2) - 0.5) * 4.6
    + (Math.abs(y - 200) < 5 ? (5 - Math.abs(y - 200)) * 0.9 : 0) // mẻ nhỏ ở đầu nếp gấp ngang
    + (Math.abs(y - 96) < 4 ? (4 - Math.abs(y - 96)) * 0.85 : 0);

  const rightEdge = W - 11
    - Math.sin(y * 0.027 + 0.3) * 2.4
    - Math.sin(y * 0.079 + 1.5) * 1.3
    - (fbm(8.4, y * 0.09, 17, 2) - 0.5) * 4.6
    - (Math.abs(y - 200) < 5 ? (5 - Math.abs(y - 200)) * 0.85 : 0) // mẻ nhỏ ở đuôi nếp gấp ngang
    - (Math.abs(y - 310) < 5 ? (5 - Math.abs(y - 310)) * 0.8 : 0);

  // Bo mòn tự nhiên ở 4 góc giấy cũ
  let cornerCut = 0;
  const corners = [[10, 9], [W - 11, 9], [10, H - 10], [W - 11, H - 10]];
  for (const [cx, cy] of corners) {
    const dx = Math.abs(x - cx), dy = Math.abs(y - cy);
    if (dx < 14 && dy < 14) {
      const d = (14 - dx) + (14 - dy);
      if (d > 16) cornerCut = Math.max(cornerCut, d - 16);
    }
  }
  const margin = Math.min(x - leftEdge, rightEdge - x, y - topEdge, botEdge - y) - cornerCut;
  return margin;
}

// Vẽ Rừng già trong khung (48, 28) 168 × 104: cây lớn chồng lớp mực đậm nhạt, sương che chân, không thấy lối
function drawRungGia(p, guardPaper) {
  const { x: rx, y: ry, w: rw, h: rh } = RUNG_GIA_RECT;
  const inBox = (x, y) => x >= rx && x < rx + rw && y >= ry && y < ry + rh && guardPaper(x, y);

  // 1. Nền sương núi mờ phía sau (mảng mực loãng phẳng màu)
  fillOrganicBlob(p, rx + 84, ry + 52, 74, 38, (x, y, d) => {
    if (d > 0.92) return null;
    return d < 0.62 ? CD[4] : VUA[3];
  }, { wobble: 0.14, freq: 3.1, seed: 201, guard: inBox });

  // 2. Lớp cây xa nhất (mực nhạt mờ: LD[4] / VUA[2] / GT[4], cao nhấp nhô)
  const farTrees = [
    [rx + 28, ry + 30, 18, 13, 211],
    [rx + 56, ry + 22, 22, 15, 213],
    [rx + 88, ry + 19, 24, 15, 215],
    [rx + 120, ry + 24, 22, 14, 217],
    [rx + 144, ry + 33, 17, 12, 219],
  ];
  for (const [cx, cy, trX, trY, sd] of farTrees) {
    fillOrganicBlob(p, cx, cy, trX, trY, (x, y, d, dx, dy) => {
      return dy < 0.15 ? LD[4] : LD[3];
    }, { wobble: 0.15, freq: 3.8, seed: sd, guard: inBox });
    strokeOrganicBlob(p, cx, cy, trX, trY, {
      wobble: 0.15, freq: 3.8, seed: sd, a0: -2.8, a1: -0.35,
      color: VUA[1], dryColor: GT[4], minW: 0.55, maxW: 0.95, dry: 0.2, guard: inBox
    });
  }

  // Dải sương mỏng ngăn lớp cây xa và lớp cây giữa
  fillOrganicBlob(p, rx + 84, ry + 48, 72, 9, VUA[4], { wobble: 0.12, freq: 4, seed: 223, guard: inBox });

  // 3. Lớp cây giữa (cây cổ thụ lớn, thân đậm vừa, tán dày đan kín)
  const midTrees = [
    [rx + 24, ry + 54, 19, 14, 231, 78],
    [rx + 52, ry + 44, 23, 16, 233, 80],
    [rx + 84, ry + 40, 26, 17, 235, 82],
    [rx + 116, ry + 46, 24, 16, 237, 81],
    [rx + 144, ry + 56, 18, 13, 239, 77],
  ];
  // Thân cây lớp giữa (chìm vào sương ở phía dưới)
  for (const [cx, cy, , , sd, botY] of midTrees) {
    fillPoly(p, [[cx - 3, cy + 8], [cx + 3, cy + 8], [cx + 4, ry + botY], [cx - 4, ry + botY]],
      x => x < cx ? GT[3] : GT[2], inBox);
    brushPolyline(p, [[cx - 3, cy + 8], [cx - 4, ry + botY]], { color: GT[2], dryColor: GT[3], minW: 0.6, maxW: 1.0, dry: 0.14, seed: sd, guard: inBox });
    brushPolyline(p, [[cx + 3, cy + 8], [cx + 4, ry + botY]], { color: GT[2], dryColor: GT[3], minW: 0.6, maxW: 1.0, dry: 0.14, seed: sd + 1, guard: inBox });
  }
  for (const [cx, cy, trX, trY, sd] of midTrees) {
    fillOrganicBlob(p, cx, cy, trX, trY, (x, y, d, dx, dy) => {
      const lit = dx * 0.4 + dy * 0.7;
      if (lit < -0.25) return LD[3];
      if (lit < 0.35) return LD[2];
      return LD[1];
    }, { wobble: 0.16, freq: 3.6, seed: sd, guard: inBox });
    strokeOrganicBlob(p, cx, cy, trX, trY, {
      wobble: 0.16, freq: 3.6, seed: sd, a0: -2.9, a1: 0.1,
      color: GT[2], dryColor: GT[3], minW: 0.6, maxW: 1.15, dry: 0.14, guard: inBox
    });
  }

  // 4. Lớp cây tiền cảnh lớn nhất (mực đậm nhất GT[1] / LD[1..2], không hề có lối vào!)
  const fgTrees = [
    [rx + 36, ry + 66, 21, 14, 251, 92],
    [rx + 74, ry + 60, 25, 16, 253, 95],
    [rx + 108, ry + 62, 24, 15, 255, 94],
    [rx + 136, ry + 70, 19, 13, 257, 90],
  ];
  for (const [cx, cy, , , sd, botY] of fgTrees) {
    // Thân to uốn nhẹ, sẫm đậm
    const lean = sd === 251 ? -2 : sd === 257 ? 2 : 0;
    fillPoly(p, [
      [cx - 4, cy + 8], [cx + 4, cy + 8],
      [cx + 6 + lean, ry + botY], [cx - 6 + lean, ry + botY]
    ], x => x < cx ? GT[2] : GT[1], inBox);
    brushPolyline(p, [[cx - 4, cy + 8], [cx - 5 + lean, ry + botY]], { color: GT[1], dryColor: GT[2], minW: 0.7, maxW: 1.25, dry: 0.1, seed: sd, guard: inBox });
    brushPolyline(p, [[cx + 4, cy + 8], [cx + 5 + lean, ry + botY]], { color: GT[1], dryColor: GT[2], minW: 0.7, maxW: 1.25, dry: 0.1, seed: sd + 2, guard: inBox });
  }
  for (const [cx, cy, trX, trY, sd] of fgTrees) {
    fillOrganicBlob(p, cx, cy, trX, trY, (x, y, d, dx, dy) => {
      const lit = dx * 0.4 + dy * 0.75;
      if (lit < -0.22) return LD[2];
      if (lit < 0.35) return LD[1];
      return GT[1];
    }, { wobble: 0.16, freq: 3.9, seed: sd, guard: inBox });
    strokeOrganicBlob(p, cx, cy, trX, trY, {
      wobble: 0.16, freq: 3.9, seed: sd, a0: -2.95, a1: 0.25,
      color: GT[1], dryColor: GT[2], minW: 0.65, maxW: 1.25, dry: 0.12, guard: inBox
    });
    // Đường gợn tán dưới
    strokeOrganicBlob(p, cx, cy, trX, trY, {
      wobble: 0.16, freq: 3.9, seed: sd, a0: 0.5, a1: 2.6,
      color: GT[1], dryColor: GT[2], minW: 0.55, maxW: 1.0, dry: 0.22, guard: inBox
    });
  }

  // 5. SƯƠNG CHE CHÂN RỪNG: nhiều dải mây sương phẳng màu lượn ngang che mất gốc cây & lối vào!
  const mistBands = [
    [rx + 46, ry + 84, 38, 7.5, VUA[4], 271],
    [rx + 114, ry + 86, 42, 8.0, VUA[4], 273],
    [rx + 82, ry + 91, 66, 8.5, VUA[5], 275],
    [rx + 54, ry + 96, 44, 6.5, VUA[4], 277],
    [rx + 118, ry + 95, 40, 6.5, VUA[4], 279],
  ];
  for (const [mx, my, mrx, mry, col, sd] of mistBands) {
    fillOrganicBlob(p, mx, my, mrx, mry, (x, y, d) => d < 0.72 ? col : VUA[4], {
      wobble: 0.15, freq: 4.5, seed: sd, guard: inBox
    });
  }
  // Nét mực rất nhạt viền nhẹ làn sương (phong cách mây sương tranh cổ)
  brushPolyline(p, quadPts(rx + 22, ry + 88, rx + 62, ry + 83, rx + 98, ry + 89, 24),
    { color: VUA[2], dryColor: VUA[3], minW: 0.45, maxW: 0.7, dry: 0.28, seed: 281, guard: inBox });
  brushPolyline(p, quadPts(rx + 78, ry + 94, rx + 118, ry + 89, rx + 150, ry + 95, 24),
    { color: VUA[2], dryColor: VUA[3], minW: 0.45, maxW: 0.7, dry: 0.28, seed: 283, guard: inBox });
}

// Vẽ La bàn cánh sen tám cánh (góc dưới trái, tâm (114, 326), KHÔNG chữ viết)
function drawLotusCompass(p, cx, cy, guardPaper) {
  // 1. Hai vòng tròn đồng tâm nét bút lông mảnh + 16 vạch chia
  strokeOrganicBlob(p, cx, cy, 36, 36, { wobble: 0.015, freq: 3, seed: 301, steps: 72, color: GT[2], dryColor: GT[3], minW: 0.55, maxW: 0.95, dry: 0.14, guard: guardPaper });
  strokeOrganicBlob(p, cx, cy, 31.5, 31.5, { wobble: 0.012, freq: 4, seed: 303, steps: 64, color: GT[3], dryColor: VUA[1], minW: 0.45, maxW: 0.75, dry: 0.2, guard: guardPaper });

  for (let i = 0; i < 16; i++) {
    const a = (i * Math.PI) / 8;
    const r0 = i % 2 === 0 ? 29.5 : 31.5;
    const r1 = 36.2;
    brushPolyline(p, [[cx + Math.cos(a) * r0, cy + Math.sin(a) * r0], [cx + Math.cos(a) * r1, cy + Math.sin(a) * r1]],
      { color: GT[2], dryColor: GT[3], minW: 0.45, maxW: 0.7, dry: 0.05, seed: 310 + i, guard: guardPaper });
  }

  // Hàm vẽ một cánh sen thuôn nhọn có 2 nửa sáng-tối và sống cánh giữa
  function drawPetal(angle, len, halfW, colLeft, colRight, inkCol, seed) {
    const ca = Math.cos(angle), sa = Math.sin(angle);
    const nx = -sa, ny = ca; // pháp tuyến bên trái cánh
    const pt = (along, side) => [cx + ca * along + nx * side, cy + sa * along + ny * side];

    // Nửa trái cánh sen (đón sáng)
    const leftPoly = [];
    const rightPoly = [];
    const steps = 14;
    for (let i = 0; i <= steps; i++) {
      const t = i / steps;
      const along = lerp(6, len, t);
      // Dáng cánh sen bầu mềm ở 35% rồi vuốt thắt thanh thoát thành mũi nhọn
      const profile = Math.sin(Math.pow(t, 0.78) * Math.PI);
      const w = halfW * profile * (1 - 0.18 * t);
      leftPoly.push(pt(along, -w));
      rightPoly.push(pt(along, w));
    }
    const leftFull = [pt(6, 0), ...leftPoly, pt(len, 0)];
    const rightFull = [pt(6, 0), ...rightPoly, pt(len, 0)];

    fillPoly(p, leftFull, colLeft, guardPaper);
    fillPoly(p, rightFull, colRight, guardPaper);

    // Viền mực bút lông quanh cánh sen và gân giữa
    brushPolyline(p, leftPoly, { color: inkCol, dryColor: GT[2], minW: 0.55, maxW: 1.0, taper: 0.1, dry: 0.08, seed, guard: guardPaper });
    brushPolyline(p, rightPoly, { color: inkCol, dryColor: GT[2], minW: 0.55, maxW: 1.0, taper: 0.1, dry: 0.08, seed: seed + 1, guard: guardPaper });
    brushPolyline(p, [pt(7, 0), pt(len - 2, 0)], { color: GT[2], dryColor: GT[3], minW: 0.45, maxW: 0.7, taper: 0.1, dry: 0.12, seed: seed + 2, guard: guardPaper });
  }

  // 2. Bốn cánh sen phụ (Đông Bắc, Đông Nam, Tây Nam, Tây Bắc) vẽ sau
  for (let i = 0; i < 4; i++) {
    const a = -Math.PI / 4 + (i * Math.PI) / 2;
    drawPetal(a, 29, 7.2, VUA[4], TK[3], GT[2], 330 + i * 5);
  }

  // 3. Bốn cánh sen chính (Đông, Nam, Tây; riêng cánh Bắc cao thon hơn và nhuộm đỏ son trầm để chỉ hướng Bắc không cần chữ!)
  drawPetal(0, 39, 9.2, VUA[5], GT[3], GT[1], 360);           // Đông
  drawPetal(Math.PI / 2, 39, 9.2, VUA[5], GT[3], GT[1], 365); // Nam
  drawPetal(Math.PI, 39, 9.2, VUA[5], GT[3], GT[1], 370);     // Tây
  drawPetal(-Math.PI / 2, 47, 10.2, NGOI[4], DO_GAO, GT[1], 375); // Bắc — cánh sen đỏ lớn nhất!

  // Chóp nụ sen nhỏ phía trên đỉnh cánh Bắc (dấu hướng Bắc cổ điển, không chữ)
  fillOrganicBlob(p, cx, cy - 50, 2.2, 3.0, (x, y, d, dx) => dx < 0 ? NGOI[4] : DO_GAO, { wobble: 0.05, seed: 381, guard: guardPaper });
  dotBrush(p, cx, cy - 53, 0.7, GT[1], guardPaper);

  // 4. Đài sen tròn ở tâm la bàn
  fillOrganicBlob(p, cx, cy, 8.2, 8.2, (x, y, d, dx, dy) => {
    if (d > 0.72) return GT[2];
    if (dx + dy < 0) return THOC[4];
    return THOC[3];
  }, { wobble: 0.03, seed: 385, guard: guardPaper });
  strokeOrganicBlob(p, cx, cy, 8.2, 8.2, { wobble: 0.03, seed: 385, steps: 32, color: GT[1], dryColor: GT[2], minW: 0.6, maxW: 0.95, dry: 0.05, guard: guardPaper });
  // Hạt sen nhỏ xếp vòng trong đài sen
  p.set(cx, cy, GT[1]);
  for (let i = 0; i < 6; i++) {
    const a = (i * Math.PI) / 3;
    p.set(Math.round(cx + Math.cos(a) * 3.6), Math.round(cy + Math.sin(a) * 3.6), GT[2]);
  }
}

function drawBanDoGiay() {
  const W = 640, H = 400;
  const p = new P(W, H);

  // 1. Tính mặt nạ tờ giấy dó sờn mép + nền giấy + vết ố phẳng + nếp gấp chữ thập
  const mask = new Float32Array(W * H);
  // Bốn vết ố lớn hình loang phẳng màu (đặt tự nhiên gần các góc/mép, KHÔNG rắc chấm!)
  const stains = [
    { cx: 560, cy: 62,  rx: 58, ry: 34, seed: 41, colIn: TK[5], colRim: VUA[3] },
    { cx: 74,  cy: 346, rx: 64, ry: 38, seed: 47, colIn: VUA[3], colRim: TK[4] },
    { cx: 576, cy: 332, rx: 52, ry: 42, seed: 53, colIn: VUA[3], colRim: VUA[2] },
    { cx: 298, cy: 18,  rx: 46, ry: 22, seed: 59, colIn: TK[5], colRim: VUA[3] },
    { cx: 238, cy: 290, rx: 38, ry: 26, seed: 61, colIn: TK[5], colRim: VUA[3] },
  ];

  // Nếp gấp chữ thập hơi lượn tự nhiên ~1 px
  const foldXAt = y => 320 + Math.sin(y * 0.018) * 1.1;
  const foldYAt = x => 200 + Math.cos(x * 0.015) * 1.1;

  for (let y = 0; y < H; y++) {
    const fx = foldXAt(y);
    for (let x = 0; x < W; x++) {
      const m = paperMask(x, y);
      mask[y * W + x] = m;
      if (m < 0) continue;

      // Màu giấy dó nền (từ dải Vữa & Tre khô): mảng lớn ấm đều, không chấm nhiễu
      let col = VUA[4]; // #F1E9CB chủ đạo

      // Thớ giấy dó cực nhẹ theo từng mảng rộng (phẳng màu, không rắc chấm)
      const broad = fbm(x * 0.012, y * 0.016, 7, 2);
      if (broad > 0.62) col = VUA[5];
      else if (broad < 0.34) col = TK[5];

      // Các vết ố loang lớn phẳng màu (có viền đọng nước mảnh ở rìa vết ố)
      for (const st of stains) {
        const dx = (x - st.cx) / st.rx, dy = (y - st.cy) / st.ry;
        const ang = Math.atan2(dy, dx);
        const mod = 1 + 0.18 * Math.sin(ang * 3 + st.seed) + 0.12 * Math.cos(ang * 5 - st.seed * 1.3);
        const d = Math.hypot(dx, dy) / mod;
        if (d <= 1.0) {
          col = d > 0.87 ? st.colRim : st.colIn;
        }
      }

      // Mép sờn già màu sẫm nhẹ dần ra biên ngoài
      if (m < 1.3) col = GT[2];       // viền mép giấy sờn mảnh bằng mực gỗ tối bậc 2
      else if (m < 2.8) col = VUA[1]; // gờ giấy sờn tối
      else if (m < 6.5) col = VUA[2]; // dải ố vàng cũ quanh rìa
      else if (m < 14.0) {
        const edgeWob = fbm(x * 0.04, y * 0.04, 19, 2) * 5.0;
        if (m < 9.5 + edgeWob) col = VUA[3];
      }

      // Hai nếp gấp chữ thập bậc màu nhẹ (sáng 1 bậc bên trái/trên, tối 1 bậc bên phải/dưới)
      if (m >= 2.8) {
        const fy = foldYAt(x);
        const dxF = x - fx;
        const dyF = y - fy;
        // Nếp gấp dọc
        if (dxF >= -2.5 && dxF < -0.5) col = VUA[5];
        else if (dxF >= -0.5 && dxF < 1.4) col = (m < 12) ? VUA[2] : VUA[3];
        // Nếp gấp ngang (đè dịu lên nếp dọc, giao điểm chữ thập hơi sẫm bậc màu nhẹ)
        if (dyF >= -2.3 && dyF < -0.4) {
          if (!(dxF >= -0.5 && dxF < 1.4)) col = VUA[5];
        } else if (dyF >= -0.4 && dyF < 1.5) {
          col = (Math.abs(dxF) < 2.2 || m < 12) ? VUA[2] : VUA[3];
        }
      }

      p.set(x, y, col);
    }
  }

  const guardPaper = (x, y) => x >= 0 && y >= 0 && x < W && y < H && mask[y * W + x] >= 2.6;
  const guardOutsideRegions = (x, y) => guardPaper(x, y) && !inAnyRegionRect(x, y, 0);

  // 2. SÔNG BÊN PHẢI chảy từ mép trên xuống mép dưới (tuyệt đối ngoài 5 khung vùng!)
  const leftBankPts = [], rightBankPts = [];
  for (let y = 8; y <= H - 8; y++) {
    const cx = riverCenterX(y);
    const hw = riverHalfW(y);
    const wobL = Math.sin(y * 0.09 + 1.2) * 1.4;
    const wobR = Math.cos(y * 0.08 + 0.5) * 1.4;
    const xL = Math.round(cx - hw + wobL);
    const xR = Math.round(cx + hw + wobR);
    if (y % 4 === 0) {
      leftBankPts.push([xL, y]);
      rightBankPts.push([xR, y]);
    }
    for (let x = xL; x <= xR; x++) {
      if (!guardOutsideRegions(x, y)) continue;
      const u = (x - xL) / Math.max(1, xR - xL); // 0 bờ trái .. 1 bờ phải
      // Màu nước sông nhạt hài hòa với giấy dó: sáng giữa, đậm dịu hai bên bờ
      let c = NUOC[4];
      if (u < 0.14 || u > 0.88) c = NUOC[3];
      else if (u > 0.34 && u < 0.62) c = NUOC[5];
      p.set(x, y, c);
    }
  }
  // Bờ sông bằng nét bút lông gỗ tối bậc 1-2 (có chỗ khô đứt mềm)
  brushPolyline(p, leftBankPts, { color: GT[1], dryColor: GT[2], minW: 0.7, maxW: 1.3, taper: 0.03, dry: 0.11, seed: 401, guard: guardOutsideRegions });
  brushPolyline(p, rightBankPts, { color: GT[1], dryColor: GT[2], minW: 0.7, maxW: 1.3, taper: 0.03, dry: 0.11, seed: 403, guard: guardOutsideRegions });
  // Bóng bờ bên trong nước và dải cỏ ven bờ rất nhẹ
  for (let y = 18; y < H - 18; y += 22) {
    const cx = riverCenterX(y), hw = riverHalfW(y);
    // Nét sóng mảnh uốn lượn theo dòng chảy!
    const wy = y + ((y * 7) % 9);
    const off = (((y / 22) | 0) % 2 === 0 ? -4 : 3);
    const pts = [];
    for (let i = 0; i <= 14; i++) {
      const yy = wy + i * 1.1;
      const xx = riverCenterX(yy) + off + Math.sin(i * 0.7 + y) * 1.8;
      pts.push([xx, yy]);
    }
    brushPolyline(p, pts, { color: NUOC[2], dryColor: NUOC[3], minW: 0.45, maxW: 0.7, taper: 0.2, dry: 0.18, seed: 410 + y, guard: guardOutsideRegions });
    // Vài sóng ngang mảnh đôi
    const w2x = cx - hw * 0.35 + ((y * 13) % 10);
    brushPolyline(p, quadPts(w2x - 5, y + 6, w2x, y + 4.5, w2x + 5, y + 6, 8),
      { color: NUOC[2], dryColor: GT[4], minW: 0.4, maxW: 0.6, dry: 0.2, seed: 450 + y, guard: guardOutsideRegions });
  }
  // Nét sóng đôi dài hơn ở khúc sông rộng phía dưới-phải
  for (const [sy, off] of [[295, -5], [322, 6], [348, -4], [368, 5]]) {
    const pts = [];
    for (let i = 0; i <= 16; i++) {
      const yy = sy + i * 1.2;
      pts.push([riverCenterX(yy) + off + Math.sin(i * 0.6) * 2.0, yy]);
    }
    brushPolyline(p, pts, { color: NUOC[2], dryColor: NUOC[3], minW: 0.45, maxW: 0.75, taper: 0.22, dry: 0.15, seed: 480 + sy, guard: guardOutsideRegions });
  }

  // 3. CẦU GỖ NHỎ bắc ngang sông giữa Làng cũ (391) và Đồng bên sông (472) tại y = 204..212
  const byBridge = 208;
  const bxL = Math.round(riverCenterX(byBridge) - riverHalfW(byBridge)) - 3;
  const bxR = Math.round(riverCenterX(byBridge) + riverHalfW(byBridge)) + 3;
  fillPoly(p, [[bxL, byBridge - 3], [bxR, byBridge - 3], [bxR, byBridge + 3], [bxL, byBridge + 3]],
    (x, y) => y < byBridge ? GO[4] : GO[3], guardOutsideRegions);
  // Lan can và nan ván cầu vẽ bằng mực bút lông mảnh
  brushPolyline(p, [[bxL, byBridge - 4], [bxR, byBridge - 4]], { color: GT[1], dryColor: GT[2], minW: 0.6, maxW: 0.95, dry: 0.05, seed: 501, guard: guardOutsideRegions });
  brushPolyline(p, [[bxL, byBridge + 3], [bxR, byBridge + 3]], { color: GT[1], dryColor: GT[2], minW: 0.6, maxW: 0.95, dry: 0.05, seed: 502, guard: guardOutsideRegions });
  for (let x = bxL + 4; x < bxR - 2; x += 5) {
    brushPolyline(p, [[x, byBridge - 4], [x, byBridge + 4]], { color: GT[2], dryColor: GT[2], minW: 0.45, maxW: 0.65, dry: 0, seed: x, guard: guardOutsideRegions });
  }
  // Cọc cầu đứng dưới nước
  for (const px of [bxL + 8, Math.round((bxL + bxR) / 2), bxR - 8]) {
    brushPolyline(p, [[px, byBridge + 3], [px, byBridge + 7]], { color: GT[1], dryColor: GT[2], minW: 0.6, maxW: 0.9, dry: 0, seed: px + 7, guard: guardOutsideRegions });
  }

  // 4. ĐƯỜNG CÁI ĐỨT ĐOẠN nối các vùng (dùng nét bút lông ngắt đoạn dài 6-8 px, không chạm vào 5 khung vùng!)
  function drawDashedRoad(pts, seed) {
    // Nền lối đất thật nhạt dưới vạch đứt
    brushPolyline(p, pts, { color: VUA[3], dryColor: TK[5], minW: 2.2, maxW: 2.8, taper: 0.15, dry: 0.08, seed: seed + 100, guard: guardOutsideRegions });
    // Các đoạn nét mực đứt đều tự nhiên
    const segs = [];
    let acc = 0;
    for (let i = 0; i < pts.length - 1; i++) {
      const [x0, y0] = pts[i], [x1, y1] = pts[i + 1];
      const l = Math.hypot(x1 - x0, y1 - y0);
      const n = Math.max(1, Math.ceil(l / 0.6));
      for (let s = 0; s < n; s++) {
        const t = s / n;
        segs.push([lerp(x0, x1, t), lerp(y0, y1, t), acc + t * l]);
      }
      acc += l;
    }
    const dashLen = 6.5, gapLen = 5.5, period = dashLen + gapLen;
    let cur = [];
    for (const [x, y, d] of segs) {
      if ((d % period) < dashLen) {
        cur.push([x, y]);
      } else if (cur.length >= 2) {
        brushPolyline(p, cur, { color: GT[1], dryColor: GT[2], minW: 0.75, maxW: 1.15, taper: 0.2, dry: 0.06, seed: seed + Math.round(d), guard: guardOutsideRegions });
        cur = [];
      } else {
        cur = [];
      }
    }
    if (cur.length >= 2) {
      brushPolyline(p, cur, { color: GT[1], dryColor: GT[2], minW: 0.75, maxW: 1.15, taper: 0.2, dry: 0.06, seed: seed + 99, guard: guardOutsideRegions });
    }
  }

  // 4a. Phố chợ (184, 211) ↔ Làng cũ (247, 210)
  drawDashedRoad(quadPts(186, 212, 216, 206, 246, 210, 28), 520);
  // 4b. Làng cũ (314, 159) ↔ Đồi tre (318, 132)
  drawDashedRoad(quadPts(314, 158, 310, 145, 319, 133, 18), 530);
  // 4c. Làng cũ (340, 256) ↔ Bãi sông (372, 279)
  drawDashedRoad(quadPts(340, 257, 355, 268, 372, 278, 18), 540);
  // 4d. Làng cũ (392, 208) → Cầu gỗ → Đồng bên sông (471, 208)
  drawDashedRoad([[393, 208], [bxL - 1, 208]], 550);
  drawDashedRoad([[bxR + 1, 208], [470, 208]], 560);

  // 5. RỪNG GIÀ góc trên trái (48, 28) 168 × 104
  drawRungGia(p, guardPaper);

  // 6. LA BÀN CÁNH SEN TÁM CÁNH góc dưới trái (tâm 114, 326)
  drawLotusCompass(p, 114, 326, guardPaper);

  // 7. Vài nét chấm phá cảnh quê thật mảnh ở các khoảng lề trống (đồi xa mờ góc trên-phải, khóm lau ven sông)
  // Dãy núi/đồi mờ cực nhạt góc trên phải (x=505..606, y=42..92)
  brushPolyline(p, quadPts(504, 82, 536, 56, 572, 76, 26), { color: VUA[1], dryColor: VUA[2], minW: 0.55, maxW: 1.0, taper: 0.2, dry: 0.22, seed: 601, guard: guardOutsideRegions });
  brushPolyline(p, quadPts(548, 72, 578, 48, 608, 74, 24), { color: VUA[2], dryColor: VUA[3], minW: 0.5, maxW: 0.9, taper: 0.2, dry: 0.25, seed: 605, guard: guardOutsideRegions });
  // Đôi cánh chim nhỏ bay xa bằng 2 phẩy mực nhạt
  for (const [bx, by] of [[538, 44], [552, 38], [563, 45]]) {
    brushPolyline(p, [[bx - 4, by + 1], [bx - 1, by - 1], [bx, by + 1], [bx + 2, by - 1], [bx + 5, by + 1]],
      { color: GT[3], dryColor: VUA[1], minW: 0.4, maxW: 0.55, dry: 0, seed: bx, guard: guardOutsideRegions });
  }
  // Vài bụi cỏ / khóm lau mảnh rải thưa ven sông & bên đường (ngoài 5 khung!)
  for (const [gx, gy, sc] of [
    [408, 108, 1.0], [478, 118, 1.1], [212, 224, 0.95], [228, 196, 0.9],
    [328, 146, 0.9], [542, 312, 1.1], [558, 344, 1.0], [472, 380, 0.95],
    [256, 336, 1.0], [278, 316, 0.9],
  ]) {
    if (guardOutsideRegions(gx, gy)) inkGrassTuft(p, gx, gy, sc, GT[2], GT[3], gx + gy);
  }

  validate('ban_do_giay', p, W, H);
  return p;
}

// ---- Chạy xuất ảnh & tạo ảnh soát nhanh ----
function main() {
  fs.mkdirSync(ART, { recursive: true });
  fs.mkdirSync(SCRATCH, { recursive: true });

  const langCu = drawRegionLangCu();
  langCu.save(path.join(ART, 'ban_do_giay.lang_cu.png'));
  console.log('Đã ghi game/art/ban_do_giay.lang_cu.png');

  const paper = drawBanDoGiay();
  paper.save(path.join(ART, 'ban_do_giay.png'));
  console.log('Đã ghi game/art/ban_do_giay.png');

  // Xuất ảnh soát nháp: lang_cu ở 3x trên #9CBC50 và bản ghép ban_do_giay + lang_cu ở 1x/2x
  const lcPreview = new P(144 + 16, 96 + 16).rect(0, 0, 144 + 16, 96 + 16, CO[3]);
  lcPreview.put(langCu, 8, 8);
  lcPreview.scale(3).save(path.join(SCRATCH, 'step1_lang_cu_3x.png'));

  const comp = new P(640, 400).put(paper, 0, 0);
  comp.put(langCu, REGION_RECTS.lang_cu.x, REGION_RECTS.lang_cu.y);
  comp.save(path.join(SCRATCH, 'step1_map_comp_1x.png'));
  comp.crop(40, 16, 190, 130).scale(3).save(path.join(SCRATCH, 'step1_rung_gia_3x.png'));
  comp.crop(56, 266, 120, 120).scale(3).save(path.join(SCRATCH, 'step1_compass_3x.png'));
  console.log('Đã xuất ảnh soát bước 1 vào scratchpad.');
}

if (require.main === module) main();
