// Hình Lô 2 phần b (Phố chợ): 9 chân dung mặc cả 64×64 (ba_xuyen, ong_be, co_thoa × vui, nghi, doi)
// và 3 tờ động tác 48×96 (dang.ren, dang.may, dang.keo_nhi).
// Vẽ hoàn toàn bằng mã, dùng lại tools/hinh/{png,mau,khung}.js.
// Chạy: node art_src/nguon/pho_cho_lo2b.js [--nhap <thu_muc_nhap>]

const P = require('../../tools/hinh/png.js');
const M = require('../../tools/hinh/mau.js');
const { from, outline } = require('../../tools/hinh/khung.js');
const path = require('path');
const fs = require('fs');

const ROOT = path.join(__dirname, '../..');
const ART = path.join(ROOT, 'game/art');
const XEM = path.join(ROOT, 'art_src/xem_thu/pho_cho_lo2b.png');

const O = M.vien[0]; // #2A1A12

const EXTRA = {
  sparkHi: '#FFDC82',
  sparkMid: '#FBBE55',
  sparkLo: '#E8963A',
  hairBlk: '#2C222F',
  hairBrn: '#6F463C',
  hairAub: '#A35A36',
  shirtInd: '#3F5A8C',
  shirtIndDk: '#2D4480',
  shirtGrn: '#4A8A58',
  shirtRed: '#B9373A',
  shirtNghe: '#CC8D38',
  shirtNau: '#6B4336',
  non: ['#865A2B', '#BD8A45', '#E2B765', '#F7DC97', '#FFF3CB'],
  laThu: ['#2A3A20', '#46552A', '#6B7434', '#97943F', '#C2B553', '#E6DA84'],
};

const VALID_COLORS = new Set([
  O,
  ...M.co, ...M.la, ...M.laHa, ...EXTRA.laThu,
  ...M.dat, ...M.gach, ...M.nuoc, ...M.ngoi, ...M.tranh,
  ...M.voi, ...M.vach, ...M.go, ...M.goToi, ...M.tre,
  ...M.treKho, ...M.stone, ...M.vua, ...M.thoc, ...M.da,
  ...M.cham, ...M.toc, ...EXTRA.non,
  EXTRA.sparkHi, EXTRA.sparkMid, EXTRA.sparkLo,
  EXTRA.hairBlk, EXTRA.hairBrn, EXTRA.hairAub,
  EXTRA.shirtInd, EXTRA.shirtIndDk, EXTRA.shirtGrn,
  EXTRA.shirtRed, EXTRA.shirtNghe, EXTRA.shirtNau,
]);

function validate(name, pic, w, h) {
  if (pic.w !== w || pic.h !== h) throw new Error(`${name}: cỡ ${pic.w}×${pic.h} != ${w}×${h}`);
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
  return pic;
}

// ---- Công cụ vẽ hình khối pixel hữu cơ ----
function fillPoly(p, pts, colorFn) {
  let minY = p.h, maxY = 0;
  for (const [, y] of pts) { minY = Math.min(minY, Math.floor(y)); maxY = Math.max(maxY, Math.ceil(y)); }
  minY = Math.max(0, minY); maxY = Math.min(p.h - 1, maxY);
  for (let y = minY; y <= maxY; y++) {
    const sy = y + 0.5, xs = [];
    for (let i = 0, j = pts.length - 1; i < pts.length; j = i++) {
      const [x1, y1] = pts[i], [x2, y2] = pts[j];
      if ((y1 > sy) !== (y2 > sy)) xs.push(x1 + (sy - y1) * (x2 - x1) / (y2 - y1));
    }
    xs.sort((a, b) => a - b);
    for (let k = 0; k < xs.length; k += 2) {
      const x0 = Math.max(0, Math.ceil(xs[k] - 0.5));
      const x1 = Math.min(p.w - 1, Math.floor(xs[k + 1] - 0.5));
      for (let x = x0; x <= x1; x++) {
        const c = typeof colorFn === 'function' ? colorFn(x, y) : colorFn;
        if (c) p.set(x, y, c);
      }
    }
  }
}

function fillProfile(p, spans, colorFn) {
  for (let s = 0; s < spans.length - 1; s++) {
    const [y0, l0, r0] = spans[s], [y1, l1, r1] = spans[s + 1];
    const yStart = Math.max(0, Math.round(y0)), yEnd = Math.min(p.h - 1, Math.round(y1));
    for (let y = yStart; y <= yEnd; y++) {
      const t = y1 === y0 ? 0 : (y - y0) / (y1 - y0);
      const xL = Math.round(l0 + (l1 - l0) * t);
      const xR = Math.round(r0 + (r1 - r0) * t);
      const cx = (xL + xR) / 2, hw = Math.max(1, (xR - xL) / 2);
      for (let x = Math.max(0, xL); x <= Math.min(p.w - 1, xR); x++) {
        const c = typeof colorFn === 'function' ? colorFn(x, y, (x - cx) / hw, xL, xR) : colorFn;
        if (c) p.set(x, y, c);
      }
    }
  }
}

function stroke(p, x0, y0, x1, y1, color, r = 0) {
  const n = Math.max(Math.abs(x1 - x0), Math.abs(y1 - y0)) * 2 + 1;
  for (let i = 0; i <= n; i++) {
    const x = Math.round(x0 + (x1 - x0) * i / n);
    const y = Math.round(y0 + (y1 - y0) * i / n);
    if (r <= 0) p.set(x, y, color);
    else {
      for (let dy = -r; dy <= r; dy++) for (let dx = -r; dx <= r; dx++) {
        if (dx * dx + dy * dy <= r * r + 0.25) p.set(x + dx, y + dy, color);
      }
    }
  }
}

function stamp(p, x0, y0, rows, colors, flipX = false) {
  const w = Math.max(...rows.map(r => r.length));
  rows.forEach((row, ry) => {
    for (let rx = 0; rx < row.length; rx++) {
      const ch = row[rx];
      if (ch === '.' || ch === ' ') continue;
      const col = ch === '#' ? O : colors[ch];
      if (!col) continue;
      const x = flipX ? x0 + (w - 1 - rx) : x0 + rx;
      p.set(x, y0 + ry, col);
    }
  });
}

// Vẽ cánh tay gập khúc liền mạch (không cắt vạch đen ở khuỷu/cổ tay!): vẽ vào lớp phụ có khớp tròn mượt,
// tô bóng 4 bậc theo ánh sáng trên-trái, rồi tự viền 1 px quanh phần nổi lên trên thân.
function drawBentArm(p, pts, radii, ramp, opts = {}) {
  const layer = new P(p.w, p.h);
  // 1. Vẽ thân các đoạn và khớp tròn liền mạch
  for (let i = 0; i < pts.length - 1; i++) {
    const [x0, y0] = pts[i], [x1, y1] = pts[i + 1];
    const r0 = radii[i], r1 = radii[i + 1];
    const dx = x1 - x0, dy = y1 - y0, len = Math.hypot(dx, dy) || 1;
    const steps = Math.ceil(len * 2.5);
    for (let s = 0; s <= steps; s++) {
      const t = s / steps;
      const cx = x0 + dx * t, cy = y0 + dy * t, r = r0 + (r1 - r0) * t;
      const rCeil = Math.ceil(r);
      for (let oy = -rCeil; oy <= rCeil; oy++) for (let ox = -rCeil; ox <= rCeil; ox++) {
        const px = Math.round(cx + ox), py = Math.round(cy + oy);
        const dist = Math.hypot(px - cx, py - cy);
        if (dist <= r + 0.15) {
          // Hướng pháp tuyến cục bộ -> ánh sáng trên trái (-0.65, -0.75)
          const lit = (-(px - cx) * 0.65 - (py - cy) * 0.75) / (r || 1);
          const c = lit > 0.42 ? ramp[3] : lit < -0.45 ? ramp[0] : lit < -0.05 ? ramp[1] : ramp[2];
          layer.set(px, py, c);
        }
      }
    }
  }
  // 2. Viền 1 px quanh cả cánh tay (trừ đầu gốc vai nếu skipStart=true và đáy y=63)
  const out = new P(p.w, p.h).put(layer, 0, 0);
  const [sx, sy] = pts[0], sr = radii[0] + 1.4;
  const [ex, ey] = pts[pts.length - 1], er = radii[radii.length - 1] + 1.4;
  for (let y = 0; y < p.h; y++) for (let x = 0; x < p.w; x++) {
    if (layer.get(x, y)) continue;
    if (![[1, 0], [-1, 0], [0, 1], [0, -1]].some(([a, b]) => layer.get(x + a, y + b))) continue;
    if (opts.openStart && Math.hypot(x - sx, y - sy) <= sr) continue;
    if (opts.openEnd && Math.hypot(x - ex, y - ey) <= er) continue;
    out.set(x, y, O);
  }
  p.put(out, 0, 0);
}

function silhouette(pic) {
  const s = new P(pic.w, pic.h);
  for (let y = 0; y < pic.h; y++) for (let x = 0; x < pic.w; x++) {
    if (pic.get(x, y)) s.set(x, y, O);
  }
  return s;
}

function grid(name, w, h, rows, colors) {
  if (rows.length !== h) throw new Error(`${name}: ${rows.length} hàng != ${h}`);
  rows.forEach((r, y) => { if (r.length !== w) throw new Error(`${name} hàng ${y}: ${r.length} cột != ${w}`); });
  return validate(name, from(rows, colors), w, h);
}

const DA = {
  0: M.da[0], 1: M.da[1], 2: M.da[2], 3: M.da[3],
  blush: M.gach[4], lip: M.gach[2], lipL: M.gach[3],
  w: M.vua[5], ws: M.vua[3], iris: M.goToi[1],
};

// ============================================================================
// 1. BÀ XUYẾN (Hàng xén, ngoài năm mươi)
// ============================================================================
const BX = {
  k0: O, k1: EXTRA.hairBlk, k2: M.stone[0], k3: M.stone[1],
  g1: M.stone[1], g2: M.stone[2], g3: M.stone[4],
  a0: M.goToi[1], a1: M.goToi[2], a2: M.goToi[3], a3: M.goToi[4],
  y0: M.voi[2], y1: M.voi[3], y2: M.voi[4], y3: M.voi[5],
  s0: M.tre[2], s1: M.tre[3], s2: M.tre[4], s3: M.tre[5],
  r0: M.ngoi[1], r1: M.ngoi[2], r2: M.ngoi[3],
  d0: DA[0], d1: DA[1], d2: DA[2], d3: DA[3],
  b: DA.blush, m: DA.lip, M: DA.lipL, w: DA.w, W: DA.ws, i: DA.iris,
};
const BX_SLEEVE = [BX.a0, BX.a1, BX.a2, BX.a3];

function drawBaXuyenHead(p, hx, hy, mood) {
  const faceRight = mood !== 'doi';

  // 1. Vành khăn vấn nhung đen truyền thống (ống nhung cuộn phồng vòng quanh đầu + búi gọn sau gáy)
  const halo = faceRight ? [
    [hy - 13, hx - 7,  hx + 8],
    [hy - 11, hx - 12, hx + 11],
    [hy - 8,  hx - 15, hx + 13],
    [hy - 5,  hx - 16, hx + 13],
    [hy - 1,  hx - 15, hx + 11],
    [hy + 3,  hx - 14, hx + 9],
    [hy + 7,  hx - 13, hx + 7],
    [hy + 10, hx - 10, hx + 4],
  ] : [
    [hy - 13, hx - 8,  hx + 7],
    [hy - 11, hx - 11, hx + 12],
    [hy - 8,  hx - 13, hx + 15],
    [hy - 5,  hx - 13, hx + 16],
    [hy - 1,  hx - 11, hx + 15],
    [hy + 3,  hx - 9,  hx + 14],
    [hy + 7,  hx - 7,  hx + 13],
    [hy + 10, hx - 4,  hx + 10],
  ];
  fillProfile(p, halo, (x, y, nx) => {
    const ry = y - (hy - 13);
    if (ry <= 7) {
      if (ry <= 2 && nx < 0.3) return BX.k3;
      if (ry <= 4 && nx < 0.45) return BX.k2;
      if (ry === 7) return BX.k0;
      return nx > 0.5 ? BX.k0 : BX.k1;
    }
    return nx < -0.35 ? BX.k2 : BX.k1;
  });

  // Búi đuôi khăn vấn sau gáy
  if (faceRight) {
    fillPoly(p, [[hx - 17, hy + 2], [hx - 12, hy + 1], [hx - 11, hy + 9], [hx - 16, hy + 9]], (x, y) => y < hy + 4 ? BX.k2 : BX.k1);
    stroke(p, hx - 13, hy + 1, hx - 12, hy + 9, BX.k0);
    // Nếp xoắn nhung trên vành khăn
    stroke(p, hx - 13, hy - 9, hx + 10, hy - 9, BX.k3);
    stroke(p, hx - 15, hy - 6, hx + 12, hy - 6, BX.k0);
    stroke(p, hx - 9, hy - 12, hx - 12, hy - 6, BX.k0);
    stroke(p, hx + 2, hy - 12, hx + 4, hy - 6, BX.k0);
  } else {
    fillPoly(p, [[hx + 12, hy + 1], [hx + 17, hy + 2], [hx + 16, hy + 9], [hx + 11, hy + 9]], (x, y) => y < hy + 4 ? BX.k2 : BX.k1);
    stroke(p, hx + 12, hy + 1, hx + 11, hy + 9, BX.k0);
    stroke(p, hx - 10, hy - 9, hx + 13, hy - 9, BX.k3);
    stroke(p, hx - 12, hy - 6, hx + 15, hy - 6, BX.k0);
    stroke(p, hx - 4, hy - 12, hx - 2, hy - 6, BX.k0);
    stroke(p, hx + 9, hy - 12, hx + 12, hy - 6, BX.k0);
  }

  // 2. Khuôn mặt phụ nữ trung niên Bắc Bộ (gò má duyên 3/4, cằm mềm gọn)
  const faceSpans = faceRight ? [
    [hy - 5,  hx - 8, hx + 8],
    [hy - 1,  hx - 8, hx + 9],
    [hy + 2,  hx - 8, hx + 9],
    [hy + 5,  hx - 8, hx + 10],
    [hy + 8,  hx - 7, hx + 9],
    [hy + 11, hx - 5, hx + 7],
    [hy + 13, hx - 3, hx + 4],
    [hy + 14, hx - 1, hx + 2],
  ] : [
    [hy - 5,  hx - 8,  hx + 8],
    [hy - 1,  hx - 9,  hx + 8],
    [hy + 2,  hx - 10, hx + 8],
    [hy + 5,  hx - 10, hx + 8],
    [hy + 8,  hx - 9,  hx + 7],
    [hy + 11, hx - 7,  hx + 5],
    [hy + 13, hx - 5,  hx + 2],
    [hy + 14, hx - 3,  hx - 1],
  ];
  fillProfile(p, faceSpans, (x, y, nx, xL, xR) => {
    const ry = y - hy;
    if (ry <= -4) return BX.d1;
    if (faceRight) {
      if (x >= xR - 1 || ry >= 13) return BX.d1;
      if (x <= xL + 4 && ry < 9) return BX.d3;
      if (nx < 0.2 && ry < 8 && ry >= -2) return BX.d3;
      if (nx > 0.55 || ry >= 11) return BX.d1;
      return BX.d2;
    } else {
      if (x >= xR - 3 || ry >= 13) return BX.d1;
      if (nx < -0.1 && ry < 9 && ry >= -2) return BX.d3;
      if (nx > 0.35 || ry >= 11) return BX.d1;
      return BX.d2;
    }
  });

  // 3. Tóc rẽ ngôi mượt có dải sợi muối tiêu tự nhiên ở thái dương (không sọc kẻ!)
  if (faceRight) {
    fillPoly(p, [[hx - 10, hy - 5], [hx + 1, hy - 6], [hx - 3, hy - 3], [hx - 9, hy - 1]], () => BX.k1);
    fillPoly(p, [[hx + 2, hy - 6], [hx + 10, hy - 5], [hx + 10, hy - 2], [hx + 5, hy - 4]], () => BX.k1);
    // Hai lọn sợi bạc mảnh tự nhiên ôm theo đường ngôi tóc xuống thái dương
    stroke(p, hx - 2, hy - 5, hx - 8, hy - 3, BX.g2);
    stroke(p, hx - 6, hy - 3, hx - 9, hy + 0, BX.g3);
    p.set(hx - 8, hy + 1, BX.g1);
    p.set(hx + 7, hy - 4, BX.g2); p.set(hx + 9, hy - 3, BX.g3); p.set(hx + 9, hy - 2, BX.g1);
    // Tai trái + khuyên tai ngà nhỏ
    stamp(p, hx - 11, hy + 2, [
      '.##.',
      '#32#',
      '#20#',
      '#10#',
      '.#w#',
      '..##',
    ], { 0: BX.d0, 1: BX.d1, 2: BX.d2, 3: BX.d3, w: BX.w });
  } else {
    fillPoly(p, [[hx - 10, hy - 5], [hx - 1, hy - 6], [hx - 5, hy - 3], [hx - 10, hy - 2]], () => BX.k1);
    fillPoly(p, [[hx + 0, hy - 6], [hx + 10, hy - 5], [hx + 9, hy - 1], [hx + 3, hy - 3]], () => BX.k1);
    stroke(p, hx + 2, hy - 5, hx + 8, hy - 3, BX.g2);
    stroke(p, hx + 6, hy - 3, hx + 9, hy + 0, BX.g3);
    p.set(hx + 8, hy + 1, BX.g1);
    p.set(hx - 8, hy - 4, BX.g2);
    // Tai phải + khuyên tai ngà
    stamp(p, hx + 7, hy + 2, [
      '.##.',
      '#21#',
      '#01#',
      '#01#',
      '#w#.',
      '##..',
    ], { 0: BX.d0, 1: BX.d1, 2: BX.d2, 3: BX.d3, w: BX.w });
  }

  // 4. Nét mặt & đường viền cằm sạch mịn
  if (mood === 'vui') {
    p.rect(hx - 6, hy + 5, 3, 2, BX.b);
    p.rect(hx + 5, hy + 5, 3, 2, BX.b);
    stroke(p, hx - 5, hy - 2, hx - 2, hy - 2, BX.k2); p.set(hx - 6, hy - 1, BX.k2);
    stroke(p, hx + 4, hy - 2, hx + 7, hy - 2, BX.k2); p.set(hx + 8, hy - 1, BX.k2);
    stamp(p, hx - 6, hy + 1, ['.###.', '#333#', '1...1'], { 3: BX.d3, 1: BX.d1 });
    stamp(p, hx + 3, hy + 1, ['.###.', '#333#', '1...1'], { 3: BX.d3, 1: BX.d1 });
    p.set(hx + 1, hy + 2, BX.d3); p.set(hx + 2, hy + 3, BX.d3); p.set(hx + 2, hy + 4, BX.d3);
    p.set(hx + 1, hy + 5, BX.d1); p.set(hx + 2, hy + 5, BX.d0); p.set(hx + 3, hy + 5, BX.d1);
    p.set(hx - 3, hy + 6, BX.d1); p.set(hx - 4, hy + 7, BX.d1); p.set(hx + 5, hy + 6, BX.d1);
    stamp(p, hx - 2, hy + 7, ['0.....0', '.mwwwm.', '..mMm..'], { 0: BX.d0, m: BX.m, M: BX.M, w: BX.w });
    // Đường cằm mềm mại (bóng d0 ở giữa, viền O ôm hai mép hàm)
    stroke(p, hx - 5, hy + 12, hx - 2, hy + 14, O);
    stroke(p, hx - 1, hy + 14, hx + 2, hy + 14, BX.d0);
    stroke(p, hx + 3, hy + 14, hx + 6, hy + 12, O);
  } else if (mood === 'nghi') {
    stroke(p, hx - 3, hy - 3, hx + 3, hy - 3, BX.d1);
    p.set(hx + 0, hy - 1, BX.d0); p.set(hx + 2, hy - 1, BX.d0);
    stroke(p, hx - 6, hy + 0, hx - 1, hy + 1, BX.k1);
    stroke(p, hx + 3, hy + 1, hx + 7, hy + 0, BX.k1);
    stamp(p, hx - 6, hy + 2, ['#####', 'w#iww', '11111'], { w: BX.w, i: BX.i, 1: BX.d1 });
    stamp(p, hx + 3, hy + 2, ['####', 'w#iw', '1111'], { w: BX.w, i: BX.i, 1: BX.d1 });
    p.set(hx + 1, hy + 3, BX.d3); p.set(hx + 2, hy + 4, BX.d3); p.set(hx + 2, hy + 5, BX.d2);
    p.set(hx + 1, hy + 6, BX.d1); p.set(hx + 2, hy + 6, BX.d0);
    p.set(hx - 4, hy + 7, BX.d1); p.set(hx + 5, hy + 7, BX.d1);
    stamp(p, hx - 1, hy + 8, ['.mm0m.', '..11..'], { m: BX.m, 0: BX.d0, 1: BX.d1 });
    stroke(p, hx - 5, hy + 12, hx - 2, hy + 14, O);
    stroke(p, hx - 1, hy + 14, hx + 2, hy + 14, BX.d0);
    stroke(p, hx + 3, hy + 14, hx + 6, hy + 12, O);
  } else {
    stroke(p, hx - 8, hy - 1, hx - 5, hy + 0, BX.k1);
    stroke(p, hx - 2, hy + 0, hx + 3, hy - 1, BX.k1);
    stamp(p, hx - 8, hy + 1, ['####', '#iwW', '111.'], { w: BX.w, W: BX.W, i: BX.i, 1: BX.d1 });
    stamp(p, hx - 2, hy + 1, ['#####', '#iwwW', '.1111'], { w: BX.w, W: BX.W, i: BX.i, 1: BX.d1 });
    p.set(hx - 5, hy + 2, BX.d3); p.set(hx - 6, hy + 3, BX.d3); p.set(hx - 7, hy + 4, BX.d3);
    p.set(hx - 6, hy + 5, BX.d0); p.set(hx - 5, hy + 5, BX.d1);
    p.set(hx - 1, hy + 6, BX.d1);
    stamp(p, hx - 6, hy + 7, ['.mmmm.', '0....0'], { m: BX.m, 0: BX.d0 });
    stroke(p, hx - 6, hy + 12, hx - 3, hy + 14, O);
    stroke(p, hx - 2, hy + 14, hx + 1, hy + 13, BX.d0);
    stroke(p, hx + 2, hy + 13, hx + 5, hy + 11, O);
  }
}

function drawBaXuyenBody(p, cx, topY, mood) {
  const neckX = mood === 'doi' ? cx + 1 : cx - 1;
  fillProfile(p, [
    [topY - 2, neckX - 3, neckX + 3],
    [topY + 5, neckX - 4, neckX + 4],
  ], (x, y, nx) => y <= topY ? BX.d0 : nx > 0.3 ? BX.d1 : nx < -0.25 ? BX.d3 : BX.d2);

  const bodySpans = mood === 'vui' ? [
    [topY + 2,  cx - 10, cx + 11],
    [topY + 6,  cx - 16, cx + 15],
    [topY + 13, cx - 19, cx + 17],
    [topY + 21, cx - 19, cx + 18],
    [63,        cx - 19, cx + 18],
  ] : mood === 'nghi' ? [
    [topY + 1,  cx - 11, cx + 10],
    [topY + 5,  cx - 16, cx + 15],
    [topY + 12, cx - 17, cx + 17],
    [topY + 21, cx - 17, cx + 18],
    [63,        cx - 17, cx + 18],
  ] : [
    [topY + 0,  cx - 9,  cx + 12],
    [topY + 4,  cx - 13, cx + 17],
    [topY + 11, cx - 15, cx + 19],
    [topY + 20, cx - 15, cx + 19],
    [63,        cx - 15, cx + 19],
  ];

  fillProfile(p, bodySpans, (x, y, nx) => {
    const ry = y - topY;
    const fold = Math.sin((x - cx) * 0.4 + ry * 0.22);
    if (nx < -0.45 && ry < 14) return BX.a3;
    if (nx < -0.1 && ry < 9) return BX.a3;
    if (nx > 0.55) return BX.a0;
    if (nx > 0.22 || (ry > 15 && fold < -0.45)) return BX.a1;
    return BX.a2;
  });

  // Phần da chân cổ mềm nối liền xuống mép yếm trắng ngà
  fillProfile(p, [
    [topY + 0, neckX - 3, neckX + 3],
    [topY + 5, neckX - 4, neckX + 4],
  ], (x, y, nx) => y <= topY ? BX.d0 : nx > 0.3 ? BX.d1 : nx < -0.25 ? BX.d3 : BX.d2);

  const yemX = mood === 'doi' ? cx - 4 : cx + 1;
  fillProfile(p, [
    [topY + 5,  yemX - 4, yemX + 4],
    [topY + 8,  yemX - 6, yemX + 6],
    [topY + 17, yemX - 5, yemX + 5],
    [63,        yemX - 4, yemX + 4],
  ], (x, y, nx) => {
    if (y === topY + 5) return BX.y3;
    if (nx < -0.25) return BX.y3;
    if (nx > 0.45) return BX.y0;
    if (nx > 0.15) return BX.y1;
    return BX.y2;
  });
  stroke(p, yemX - 4, topY + 5, neckX - 3, topY + 1, BX.y3);
  stroke(p, yemX + 4, topY + 5, neckX + 3, topY + 1, BX.y1);
  stroke(p, yemX - 6, topY + 5, yemX - 5, 63, BX.a0);
  stroke(p, yemX - 7, topY + 5, yemX - 6, 63, BX.a3);
  stroke(p, yemX + 6, topY + 5, yemX + 5, 63, BX.a0);

  // Thắt lưng hoa lý + góc túi trầu đỏ
  for (let x = cx - 15; x <= cx + 15; x++) {
    const curve = Math.round(Math.sin((x - cx) * 0.12) * 1.2);
    const y0 = 58 + curve;
    for (let y = y0; y <= 63; y++) {
      if (!p.get(x, y)) continue;
      if (y === y0) p.set(x, y, BX.a0);
      else if (y === y0 + 1) p.set(x, y, x < cx ? BX.s3 : BX.s2);
      else if (y <= y0 + 3) p.set(x, y, x < cx - 2 ? BX.s2 : x > cx + 5 ? BX.s0 : BX.s1);
      else p.set(x, y, x < cx ? BX.s1 : BX.s0);
    }
  }
  if (mood !== 'doi') {
    fillPoly(p, [[cx - 11, 58], [cx - 5, 57], [cx - 4, 63], [cx - 12, 63]], (x, y) => y < 60 ? BX.r2 : x < cx - 8 ? BX.r1 : BX.r0);
    stroke(p, cx - 12, 58, cx - 5, 57, O);
    stroke(p, cx - 5, 57, cx - 4, 63, O);
    stroke(p, cx - 12, 58, cx - 12, 63, O);
    p.rect(cx - 2, 58, 4, 3, BX.s3).rect(cx - 2, 61, 4, 2, BX.s1);
  }
}

function makeBaXuyen(mood) {
  const p = new P(64, 64);
  if (mood === 'vui') {
    drawBaXuyenBody(p, 26, 36, 'vui');
    drawBaXuyenHead(p, 25, 19, 'vui');
    // Cánh tay áo tứ thân cong mềm mượt liền mạch + bàn tay mở thanh thoát nối liền cổ tay!
    drawBentArm(p, [[44, 63], [49, 49], [50, 39]], [4.0, 3.5, 2.8], BX_SLEEVE, { openStart: true, openEnd: true });
    // Mép cổ tay áo + cổ tay & bàn tay mở 5 ngón duyên dáng
    stamp(p, 44, 27, [
      '......##.##...',
      '.....#32#32#..',
      '...###32#32##.',
      '..#32#32232#2#',
      '..#3223222221#',
      '...#32222221#.',
      '.###3222221#..',
      '#332222221#...',
      '.##222221#....',
      '...#3221#.....',
      '...#3211#.....',
      '..#aabb00#....',
    ], { 0: BX.a0, 1: BX.d1, 2: BX.d2, 3: BX.d3, a: BX.a3, b: BX.a2 });
  } else if (mood === 'nghi') {
    drawBaXuyenBody(p, 35, 40, 'nghi');
    drawBaXuyenHead(p, 36, 23, 'nghi');
    // Cánh tay trái chống cằm liền mạch mượt (khuỷu nhô trái tạo bóng tam giác rõ rệt!)
    drawBentArm(p, [[16, 63], [9, 50], [27, 39]], [3.8, 3.3, 2.6], BX_SLEEVE, { openStart: true, openEnd: true });
    stamp(p, 24, 32, [
      '......##..',
      '.....#32#.',
      '..####32#.',
      '.#332#21#.',
      '.#322221#.',
      '.#222111#.',
      '..#2111#..',
      '...####...',
    ], { 1: BX.d1, 2: BX.d2, 3: BX.d3 });
    // Tay phải bấm đốt ngón tay tính nhẩm
    drawBentArm(p, [[51, 63], [47, 52]], [3.5, 2.7], BX_SLEEVE, { openStart: true, openEnd: true });
    stamp(p, 40, 44, [
      '...##.##..',
      '..#32#32#.',
      '..#32221#.',
      '.##22121#.',
      '#3221121#.',
      '#221111#..',
      '.######...',
    ], { 1: BX.d1, 2: BX.d2, 3: BX.d3 });
  } else {
    drawBaXuyenBody(p, 33, 37, 'doi');
    // Hai tay khoanh tự nhiên có độ cong nhẹ của khuỷu, không cắt vạch thẳng
    drawBentArm(p, [[19, 54], [34, 56], [46, 57]], [3.7, 3.8, 3.9], [BX.a0, BX.a0, BX.a1, BX.a2], { openStart: true, openEnd: true });
    drawBentArm(p, [[50, 54], [37, 51], [21, 48]], [4.2, 4.0, 3.4], BX_SLEEVE, { openStart: true, openEnd: true });
    stamp(p, 15, 45, [
      '..####.',
      '.#3321#',
      '#32211#',
      '#22110#',
      '.#####.',
    ], { 0: BX.d0, 1: BX.d1, 2: BX.d2, 3: BX.d3 });
    drawBaXuyenHead(p, 31, 20, 'doi');
  }
  return validate(`mat.ba_xuyen.${mood}`, outline(p), 64, 64);
}

// ============================================================================
// 2. ÔNG BỄ (Thợ rèn)
// ============================================================================
const OB = {
  r0: M.ngoi[0], r1: M.ngoi[1], r2: EXTRA.shirtRed, r3: M.ngoi[3], r4: M.ngoi[4],
  h0: O, h1: EXTRA.hairBlk, h2: M.stone[0], h3: M.stone[1],
  c0: EXTRA.hairBlk, c1: EXTRA.shirtIndDk, c2: EXTRA.shirtInd, c3: M.nuoc[2],
  l0: M.go[0], l1: M.go[1], l2: M.go[2], l3: M.go[3], l4: M.go[4],
  brass: M.thoc[3],
  d0: DA[0], d1: DA[1], d2: DA[2], d3: DA[3],
  w: DA.w, W: DA.ws, i: DA.iris,
};
const OB_ARM = [OB.d0, OB.d1, OB.d2, OB.d3];

function drawOngBeHead(p, hx, hy, mood) {
  const faceRight = mood !== 'doi';

  // Đuôi khăn đỏ bay nhẹ sau gáy + nút buộc tròn
  if (faceRight) {
    fillPoly(p, [[hx - 13, hy - 4], [hx - 19, hy - 2], [hx - 17, hy + 2], [hx - 11, hy - 1]], (x, y) => y < hy - 2 ? OB.r3 : OB.r2);
    fillPoly(p, [[hx - 13, hy - 2], [hx - 17, hy + 5], [hx - 13, hy + 6], [hx - 11, hy + 0]], (x, y) => x < hx - 14 ? OB.r2 : OB.r1);
    stroke(p, hx - 13, hy - 4, hx - 19, hy - 2, O);
    stroke(p, hx - 17, hy + 5, hx - 13, hy + 6, O);
  } else {
    fillPoly(p, [[hx + 12, hy - 4], [hx + 19, hy - 2], [hx + 17, hy + 2], [hx + 11, hy - 1]], (x, y) => y < hy - 2 ? OB.r3 : OB.r2);
    fillPoly(p, [[hx + 12, hy - 2], [hx + 17, hy + 5], [hx + 13, hy + 6], [hx + 10, hy + 0]], (x, y) => y < hy + 2 ? OB.r2 : OB.r1);
    stroke(p, hx + 12, hy - 4, hx + 19, hy - 2, O);
    stroke(p, hx + 17, hy + 5, hx + 13, hy + 6, O);
  }

  // Mái tóc đen dày
  fillProfile(p, [
    [hy - 13, hx - 7,  hx + 6],
    [hy - 11, hx - 11, hx + 10],
    [hy - 8,  hx - 13, hx + 12],
    [hy - 5,  hx - 13, hx + 12],
    [hy + 2,  hx - 12, hx + 11],
  ], (x, y, nx) => {
    const ry = y - (hy - 13);
    if (ry <= 2 && nx < 0.2) return OB.h3;
    if (ry <= 5 && nx < 0.35) return OB.h2;
    return OB.h1;
  });
  p.rect(hx - 5, hy - 14, 3, 2, OB.h2);
  p.rect(hx + 1, hy - 14, 4, 2, OB.h1);

  // Khuôn mặt rộng vững chãi
  const faceSpans = faceRight ? [
    [hy - 4,  hx - 9,  hx + 10],
    [hy + 0,  hx - 10, hx + 11],
    [hy + 4,  hx - 10, hx + 11],
    [hy + 8,  hx - 9,  hx + 11],
    [hy + 12, hx - 8,  hx + 10],
    [hy + 15, hx - 5,  hx + 7],
    [hy + 16, hx - 2,  hx + 4],
  ] : [
    [hy - 4,  hx - 10, hx + 9],
    [hy + 0,  hx - 11, hx + 10],
    [hy + 4,  hx - 11, hx + 10],
    [hy + 8,  hx - 11, hx + 9],
    [hy + 12, hx - 10, hx + 8],
    [hy + 15, hx - 7,  hx + 5],
    [hy + 16, hx - 4,  hx + 2],
  ];
  fillProfile(p, faceSpans, (x, y, nx, xL, xR) => {
    const ry = y - hy;
    if (ry <= -3) return OB.d1;
    if (faceRight) {
      if (x >= xR - 1 || ry >= 13) return OB.d0;
      if (nx < 0.05 && ry < 7 && ry >= -1) return OB.d3;
      if (nx > 0.45 || ry >= 10) return OB.d1;
      return OB.d2;
    } else {
      if (x >= xR - 3 || ry >= 13) return OB.d0;
      if (nx < -0.15 && ry < 7 && ry >= -1) return OB.d3;
      if (nx > 0.25 || ry >= 10) return OB.d1;
      return OB.d2;
    }
  });

  // Khăn đỏ buộc trán cong ôm theo khối đầu + nút thắt ở bên
  const bandL = faceRight ? hx - 13 : hx - 11;
  const bandR = faceRight ? hx + 11 : hx + 13;
  for (let x = bandL; x <= bandR; x++) {
    const sag = Math.round(Math.sin((x - hx) * 0.14) * 0.8);
    const y0 = hy - 7 + sag;
    p.set(x, y0 - 1, O);
    p.set(x, y0, x < hx + 2 ? OB.r4 : OB.r2);
    p.set(x, y0 + 1, x < hx - 2 ? OB.r3 : x > hx + 6 ? OB.r1 : OB.r2);
    p.set(x, y0 + 2, x > hx + 3 ? OB.r1 : OB.r2);
    p.set(x, y0 + 3, OB.r0);
  }

  // Râu quai nón rậm & ria mép
  if (faceRight) {
    fillPoly(p, [
      [hx - 10, hy + 4], [hx - 7, hy + 4], [hx - 6, hy + 11],
      [hx + 7, hy + 11], [hx + 9, hy + 5], [hx + 11, hy + 5],
      [hx + 11, hy + 12], [hx + 8, hy + 16], [hx - 5, hy + 16], [hx - 9, hy + 13],
    ], (x, y) => {
      if (y >= hy + 15) return OB.h0;
      if (x < hx - 3 && y < hy + 13 && (y - hy) % 2 === 0) return OB.h2;
      return OB.h1;
    });
    fillPoly(p, [[hx - 4, hy + 7], [hx + 7, hy + 7], [hx + 8, hy + 9], [hx - 5, hy + 9]], (x, y) => y === hy + 7 && x < hx + 2 ? OB.h2 : OB.h1);
    stamp(p, hx - 13, hy + 0, ['.##.', '#32#', '#20#', '#10#', '.#1#', '..##'], { 0: OB.d0, 1: OB.d1, 2: OB.d2, 3: OB.d3 });
  } else {
    fillPoly(p, [
      [hx - 11, hy + 5], [hx - 9, hy + 5], [hx - 7, hy + 11],
      [hx + 5, hy + 11], [hx + 7, hy + 4], [hx + 10, hy + 4],
      [hx + 9, hy + 13], [hx + 5, hy + 16], [hx - 7, hy + 16], [hx - 11, hy + 12],
    ], (x, y) => {
      if (y >= hy + 15) return OB.h0;
      if (x < hx - 3 && (y - hy) % 2 === 0) return OB.h2;
      return OB.h1;
    });
    fillPoly(p, [[hx - 9, hy + 7], [hx + 2, hy + 7], [hx + 3, hy + 9], [hx - 9, hy + 9]], (x, y) => y === hy + 7 && x < hx - 2 ? OB.h2 : OB.h1);
    stamp(p, hx + 9, hy + 0, ['.##.', '#21#', '#01#', '#01#', '#1#.', '##..'], { 0: OB.d0, 1: OB.d1, 2: OB.d2, 3: OB.d3 });
  }

  // Nét mặt
  if (mood === 'vui') {
    p.rect(hx - 7, hy - 2, 6, 2, OB.h1).rect(hx - 7, hy - 2, 3, 1, OB.h2);
    p.rect(hx + 3, hy - 2, 6, 2, OB.h1).rect(hx + 3, hy - 2, 3, 1, OB.h2);
    stamp(p, hx - 7, hy + 1, ['.####.', '#3333#', '1....1'], { 3: OB.d3, 1: OB.d1 });
    stamp(p, hx + 3, hy + 1, ['.####.', '#3333#', '1....1'], { 3: OB.d3, 1: OB.d1 });
    p.rect(hx + 0, hy + 2, 2, 4, OB.d3); p.rect(hx + 2, hy + 3, 1, 3, OB.d2); p.rect(hx - 1, hy + 5, 4, 1, OB.d0);
    stamp(p, hx - 3, hy + 9, ['0wwwwww0', '.0wwww0.', '..0000..'], { 0: O, w: OB.w });
  } else if (mood === 'nghi') {
    stroke(p, hx - 4, hy - 3, hx + 4, hy - 3, OB.d0);
    p.rect(hx - 7, hy - 1, 6, 2, OB.h1); p.set(hx - 1, hy + 0, OB.h1);
    p.rect(hx + 3, hy - 1, 6, 2, OB.h1); p.set(hx + 2, hy + 0, OB.h1);
    p.set(hx + 0, hy - 1, OB.d0); p.set(hx + 1, hy - 1, OB.d0);
    stamp(p, hx - 7, hy + 1, ['######', 'w#iwww', '111111'], { w: OB.w, i: OB.i, 1: OB.d1 });
    stamp(p, hx + 3, hy + 1, ['#####', 'w#iww', '11111'], { w: OB.w, i: OB.i, 1: OB.d1 });
    p.rect(hx + 0, hy + 2, 2, 4, OB.d3); p.rect(hx - 1, hy + 6, 4, 1, OB.d0);
    p.rect(hx - 2, hy + 10, 5, 1, OB.d1); p.rect(hx - 1, hy + 9, 4, 1, O);
  } else {
    p.rect(hx - 10, hy - 2, 5, 2, OB.h1);
    p.rect(hx - 3, hy - 1, 6, 2, OB.h1);
    p.set(hx - 4, hy + 0, OB.d0);
    stamp(p, hx - 10, hy + 1, ['####', '#iwW', '111.'], { w: OB.w, W: OB.W, i: OB.i, 1: OB.d1 });
    stamp(p, hx - 3, hy + 1, ['#####', '#iwwW', '.1111'], { w: OB.w, W: OB.W, i: OB.i, 1: OB.d1 });
    p.rect(hx - 7, hy + 2, 2, 4, OB.d3); p.rect(hx - 8, hy + 5, 3, 1, OB.d0);
    p.rect(hx - 7, hy + 10, 5, 1, OB.d1); p.set(hx - 8, hy + 10, O); p.set(hx - 2, hy + 10, O);
  }
}

function drawOngBeBody(p, cx, topY, mood) {
  const neckX = mood === 'doi' ? cx + 1 : cx - 1;
  fillProfile(p, [
    [topY - 2, neckX - 5, neckX + 5],
    [topY + 4, neckX - 7, neckX + 7],
  ], (x, y, nx) => y <= topY ? OB.d0 : nx > 0.3 ? OB.d1 : nx < -0.25 ? OB.d3 : OB.d2);

  const spans = mood === 'vui' ? [
    [topY + 1,  cx - 16, cx + 16],
    [topY + 5,  cx - 24, cx + 22],
    [topY + 12, cx - 26, cx + 23],
    [topY + 21, cx - 25, cx + 23],
    [63,        cx - 25, cx + 23],
  ] : mood === 'nghi' ? [
    [topY + 0,  cx - 16, cx + 15],
    [topY + 5,  cx - 23, cx + 23],
    [topY + 12, cx - 24, cx + 24],
    [63,        cx - 23, cx + 24],
  ] : [
    [topY - 1,  cx - 13, cx + 17],
    [topY + 4,  cx - 19, cx + 25],
    [topY + 12, cx - 21, cx + 26],
    [63,        cx - 21, cx + 26],
  ];

  fillProfile(p, spans, (x, y, nx) => {
    const ry = y - topY;
    const isArm = (nx < -0.66 || nx > 0.66) && ry > 10;
    if (isArm) {
      if (nx < 0) return x < cx - 22 ? OB.d3 : x > cx - 18 ? OB.d1 : OB.d2;
      return x > cx + 21 ? OB.d0 : OB.d1;
    }
    if (nx < -0.35 && ry < 11) return OB.c3;
    if (nx > 0.45) return OB.c0;
    if (nx > 0.1 || ry > 18) return OB.c1;
    return OB.c2;
  });

  for (const side of [-1, 1]) {
    const sx = cx + side * 18;
    if (sx > 2 && sx < 61) stroke(p, sx - 5, topY + 11, sx + 5, topY + 12, O);
  }

  // Tạp dề da thợ rèn
  const apX = mood === 'doi' ? cx - 4 : cx + 0;
  for (const off of [-9, 9]) {
    const xTop = apX + off + (off < 0 ? -1 : 1);
    const xBot = apX + off;
    fillPoly(p, [[xTop - 2, topY + 2], [xTop + 2, topY + 2], [xBot + 2, topY + 11], [xBot - 2, topY + 11]],
      (x) => x <= xBot - 1 ? OB.l4 : x >= xBot + 1 ? OB.l0 : OB.l2);
    stroke(p, xTop - 2, topY + 2, xBot - 2, topY + 11, O);
    stroke(p, xTop + 2, topY + 2, xBot + 2, topY + 11, O);
  }
  fillProfile(p, [
    [topY + 10, apX - 12, apX + 12],
    [topY + 15, apX - 14, apX + 14],
    [63,        apX - 15, apX + 15],
  ], (x, y, nx) => {
    const ry = y - (topY + 10);
    if (ry === 0) return O;
    if (ry === 1) return nx < 0.2 ? OB.l4 : OB.l3;
    if (nx < -0.35) return OB.l3;
    if (nx > 0.55) return OB.l0;
    if (nx > 0.2) return OB.l1;
    return OB.l2;
  });
  stroke(p, apX - 12, topY + 10, apX - 15, 63, O);
  stroke(p, apX + 12, topY + 10, apX + 15, 63, O);
  p.rect(apX - 10, topY + 12, 2, 2, OB.brass);
  p.rect(apX + 8, topY + 12, 2, 2, OB.brass);
}

function makeOngBe(mood) {
  const p = new P(64, 64);
  if (mood === 'vui') {
    drawOngBeBody(p, 26, 36, 'vui');
    drawOngBeHead(p, 25, 19, 'vui');
    // Cánh tay trần lực lưỡng cong mượt liền mạch từ khuỷu lên cổ tay to khỏe (không bị cắt cổ tay!)
    drawBentArm(p, [[46, 63], [52, 48], [53, 34]], [4.8, 4.4, 3.6], OB_ARM, { openStart: true, openEnd: true });
    // Bàn tay thợ rèn to dày 5 ngón xòe tách rõ liền mạch với cổ tay!
    stamp(p, 45, 22, [
      '.....##.##....',
      '....#32#32#...',
      '..###32#32###.',
      '.#32#32232#21#',
      '.#32232222221#',
      '..#3222222211#',
      '.##322222211#.',
      '#33222222111#.',
      '#3222222111#..',
      '.###322211#...',
      '....#32211#...',
      '....#32211#...',
      '....#32211#...',
    ], { 1: OB.d1, 2: OB.d2, 3: OB.d3 });
  } else if (mood === 'nghi') {
    drawOngBeBody(p, 35, 39, 'nghi');
    drawOngBeHead(p, 36, 22, 'nghi');
    // Cánh tay trần to liền mạch vắt từ khuỷu nhô trái lên nắm râu cằm!
    drawBentArm(p, [[14, 63], [8, 49], [28, 38]], [4.7, 4.3, 3.4], OB_ARM, { openStart: true, openEnd: true });
    stamp(p, 24, 32, [
      '.....####.',
      '..####322#',
      '.#332#321#',
      '.#3222211#',
      '.#2221110#',
      '..#21110#.',
      '...#####..',
    ], { 0: OB.d0, 1: OB.d1, 2: OB.d2, 3: OB.d3 });
  } else {
    drawOngBeBody(p, 32, 36, 'doi');
    // Hai cánh tay trần lực lưỡng khoanh chặt trước tạp dề da — cong cơ bắp liền mạch!
    drawBentArm(p, [[16, 55], [33, 57], [48, 58]], [4.4, 4.6, 4.8], [OB.d0, OB.d0, OB.d1, OB.d2], { openStart: true, openEnd: true });
    drawBentArm(p, [[53, 55], [36, 50], [18, 47]], [5.0, 4.6, 4.0], OB_ARM, { openStart: true, openEnd: true });
    stamp(p, 12, 44, [
      '.#####.',
      '#33221#',
      '#32211#',
      '#22110#',
      '.#####.',
    ], { 0: OB.d0, 1: OB.d1, 2: OB.d2, 3: OB.d3 });
    drawOngBeHead(p, 29, 19, 'doi');
  }
  return validate(`mat.ong_be.${mood}`, outline(p), 64, 64);
}

// ============================================================================
// 3. CÔ THOA (Thợ may, trẻ)
// ============================================================================
const CT = {
  h0: O, h1: EXTRA.hairBlk, h2: M.stone[0], h3: M.stone[1],
  tie: M.ngoi[2],
  g0: M.tre[1], g1: M.tre[2], g2: M.tre[3], g3: M.tre[4], g4: M.tre[5],
  y0: M.tranh[1], y1: M.tranh[2], y2: EXTRA.shirtNghe, y3: M.tranh[4],
  t0: M.tranh[0], t1: M.tranh[3], t2: M.tranh[4], t3: M.tranh[5], t4: M.voi[5],
  d0: DA[0], d1: DA[1], d2: DA[2], d3: DA[3],
  b: DA.blush, m: DA.lip, M: DA.lipL, w: DA.w, W: DA.ws, i: DA.iris,
};
const CT_SLEEVE = [CT.g0, CT.g1, CT.g2, CT.g3];

function drawDuoiGa(p, ax, ay, dir) {
  const pts = [
    [ax, ay],
    [ax + dir * 7, ay + 4],
    [ax + dir * 10, ay + 12],
    [ax + dir * 11, ay + 21],
    [ax + dir * 6, ay + 25],
    [ax + dir * 4, ay + 16],
    [ax + dir * 2, ay + 8],
    [ax - dir * 1, ay + 3],
  ];
  fillPoly(p, pts, (x, y) => {
    const ry = y - ay;
    if (ry > 20) return CT.h1;
    if (dir < 0 && x < ax - 4 && ry < 14) return CT.h2;
    if (dir > 0 && x < ax + 6 && ry < 12) return CT.h2;
    return CT.h1;
  });
  stroke(p, ax + dir * 4, ay + 5, ax + dir * 7, ay + 16, CT.h2);
  stroke(p, ax + dir * 5, ay + 7, ax + dir * 7, ay + 12, CT.h3);
  p.rect(ax + (dir < 0 ? -2 : 0), ay + 1, 3, 2, CT.tie);
}

function drawCoThoaHead(p, hx, hy, mood) {
  const faceRight = mood !== 'doi';

  if (faceRight) drawDuoiGa(p, hx - 10, hy + 4, -1);
  else drawDuoiGa(p, hx + 10, hy + 4, +1);

  fillProfile(p, [
    [hy - 12, hx - 6,  hx + 6],
    [hy - 10, hx - 10, hx + 10],
    [hy - 6,  hx - 12, hx + 12],
    [hy + 0,  hx - 12, hx + 11],
    [hy + 6,  hx - 11, hx + 9],
    [hy + 9,  hx - 9,  hx + 5],
  ], (x, y, nx) => {
    const ry = y - (hy - 12);
    if (ry >= 2 && ry <= 4 && nx < 0.25 && nx > -0.65) return CT.h3;
    if (ry <= 6 && nx < 0.4) return CT.h2;
    return CT.h1;
  });

  const faceSpans = faceRight ? [
    [hy - 5,  hx - 7, hx + 8],
    [hy - 1,  hx - 8, hx + 9],
    [hy + 3,  hx - 8, hx + 9],
    [hy + 6,  hx - 7, hx + 9],
    [hy + 9,  hx - 6, hx + 7],
    [hy + 12, hx - 3, hx + 4],
    [hy + 13, hx - 1, hx + 2],
  ] : [
    [hy - 5,  hx - 8, hx + 7],
    [hy - 1,  hx - 9, hx + 8],
    [hy + 3,  hx - 9, hx + 8],
    [hy + 6,  hx - 9, hx + 7],
    [hy + 9,  hx - 7, hx + 6],
    [hy + 12, hx - 4, hx + 3],
    [hy + 13, hx - 2, hx + 0],
  ];
  fillProfile(p, faceSpans, (x, y, nx, xL, xR) => {
    const ry = y - hy;
    if (ry <= -4) return CT.d2;
    if (faceRight) {
      if (x >= xR - 1 || ry >= 12) return CT.d1;
      if (nx < 0.3 && ry < 9) return CT.d3;
      if (nx > 0.6 || ry >= 11) return CT.d1;
      return CT.d2;
    } else {
      if (x >= xR - 2 || ry >= 12) return CT.d1;
      if (nx < 0.05 && ry < 9) return CT.d3;
      if (nx > 0.4 || ry >= 11) return CT.d1;
      return CT.d2;
    }
  });

  if (faceRight) {
    fillPoly(p, [[hx - 10, hy - 6], [hx + 0, hy - 7], [hx - 4, hy - 2], [hx - 9, hy + 2]], (x, y) => y < hy - 3 ? CT.h2 : CT.h1);
    fillPoly(p, [[hx + 1, hy - 7], [hx + 10, hy - 5], [hx + 10, hy - 1], [hx + 5, hy - 4]], () => CT.h1);
    stamp(p, hx - 10, hy + 2, ['.##.', '#32#', '#20#', '.#1#', '..##'], { 0: CT.d0, 1: CT.d1, 2: CT.d2, 3: CT.d3 });
  } else {
    fillPoly(p, [[hx - 10, hy - 5], [hx - 1, hy - 7], [hx - 5, hy - 4], [hx - 10, hy - 1]], () => CT.h1);
    fillPoly(p, [[hx + 0, hy - 7], [hx + 10, hy - 6], [hx + 9, hy + 2], [hx + 4, hy - 2]], (x, y) => y < hy - 3 ? CT.h2 : CT.h1);
    stamp(p, hx + 6, hy + 2, ['.##.', '#21#', '#01#', '#1#.', '##..'], { 0: CT.d0, 1: CT.d1, 2: CT.d2, 3: CT.d3 });
  }

  // Nét mặt & đường cằm chuyển mềm sang cổ (d0 ở cằm, không cắt rời đầu!)
  if (mood === 'vui') {
    p.rect(hx - 6, hy + 5, 3, 2, CT.b);
    p.rect(hx + 5, hy + 5, 3, 2, CT.b);
    stroke(p, hx - 5, hy - 2, hx - 2, hy - 2, CT.h1);
    stroke(p, hx + 4, hy - 2, hx + 7, hy - 2, CT.h1);
    stamp(p, hx - 6, hy + 1, ['.###.', '#333#'], { 3: CT.d3 });
    stamp(p, hx + 3, hy + 1, ['.###.', '#333#'], { 3: CT.d3 });
    p.set(hx + 1, hy + 2, CT.d3); p.set(hx + 2, hy + 3, CT.d3); p.set(hx + 2, hy + 4, CT.d1);
    stamp(p, hx - 2, hy + 7, ['m....m', '.mwwm.', '..MM..'], { m: CT.m, M: CT.M, w: CT.w });
    stroke(p, hx - 5, hy + 11, hx - 3, hy + 13, O);
    stroke(p, hx - 2, hy + 13, hx + 3, hy + 13, CT.d0);
    stroke(p, hx + 4, hy + 12, hx + 6, hy + 10, O);
  } else if (mood === 'nghi') {
    p.rect(hx - 5, hy + 5, 2, 1, CT.b);
    stroke(p, hx - 5, hy - 1, hx - 1, hy + 0, CT.h1);
    stroke(p, hx + 3, hy + 0, hx + 7, hy - 1, CT.h1);
    p.set(hx + 1, hy - 1, CT.d1);
    // Mắt liếc rõ xuống dưới-phải nhìn đầu thước vải!
    stamp(p, hx - 6, hy + 1, ['#####', 'ww#iw', 'ww##w'], { w: CT.w, i: CT.i });
    stamp(p, hx + 3, hy + 1, ['####', 'ww#i', 'ww##'], { w: CT.w, i: CT.i });
    p.set(hx + 1, hy + 3, CT.d3); p.set(hx + 2, hy + 4, CT.d3); p.set(hx + 2, hy + 5, CT.d1);
    stamp(p, hx - 1, hy + 8, ['.mmm.', '..M..'], { m: CT.m, M: CT.M });
    stroke(p, hx - 5, hy + 11, hx - 3, hy + 13, O);
    stroke(p, hx - 2, hy + 13, hx + 3, hy + 13, CT.d0);
    stroke(p, hx + 4, hy + 12, hx + 6, hy + 10, O);
  } else {
    p.rect(hx - 3, hy + 5, 2, 2, CT.b);
    stroke(p, hx - 8, hy - 1, hx - 5, hy + 0, CT.h1);
    stroke(p, hx - 2, hy + 0, hx + 3, hy - 1, CT.h1);
    stamp(p, hx - 8, hy + 1, ['####', '#iwW', '##w.'], { w: CT.w, W: CT.W, i: CT.i });
    stamp(p, hx - 2, hy + 1, ['####.', '#iwwW', '##ww.'], { w: CT.w, W: CT.W, i: CT.i });
    p.set(hx - 5, hy + 2, CT.d3); p.set(hx - 6, hy + 3, CT.d3); p.set(hx - 6, hy + 4, CT.d1);
    stamp(p, hx - 6, hy + 7, ['.mmmm.', 'M....M'], { m: CT.m, M: CT.M });
    stroke(p, hx - 6, hy + 11, hx - 4, hy + 13, O);
    stroke(p, hx - 3, hy + 13, hx + 1, hy + 12, CT.d0);
    stroke(p, hx + 2, hy + 12, hx + 5, hy + 10, O);
  }
}

function drawCoThoaBody(p, cx, topY, mood) {
  // Cổ thanh mảnh nhưng nối liền tự nhiên với xương quai xanh & vai
  const neckX = mood === 'doi' ? cx + 0 : cx - 1;
  fillProfile(p, [
    [topY - 4, neckX - 3, neckX + 4],
    [topY + 4, neckX - 4, neckX + 5],
  ], (x, y, nx) => y <= topY - 1 ? CT.d0 : nx > 0.35 ? CT.d1 : nx < -0.2 ? CT.d3 : CT.d2);

  const spans = mood === 'vui' ? [
    [topY + 2,  cx - 9,  cx + 10],
    [topY + 6,  cx - 14, cx + 14],
    [topY + 13, cx - 16, cx + 15],
    [63,        cx - 16, cx + 15],
  ] : mood === 'nghi' ? [
    [topY + 1,  cx - 9,  cx + 9],
    [topY + 5,  cx - 14, cx + 14],
    [topY + 12, cx - 15, cx + 15],
    [63,        cx - 15, cx + 15],
  ] : [
    [topY + 1,  cx - 8,  cx + 10],
    [topY + 5,  cx - 12, cx + 14],
    [topY + 13, cx - 13, cx + 15],
    [63,        cx - 12, cx + 14],
  ];

  fillProfile(p, spans, (x, y, nx) => {
    const ry = y - topY;
    if (nx < -0.4 && ry < 12) return CT.g3;
    if (nx < -0.15 && ry < 7) return CT.g4;
    if (nx > 0.55) return CT.g0;
    if (nx > 0.2) return CT.g1;
    return CT.g2;
  });

  // Da chân cổ & xương quai xanh phía trên cổ yếm nghệ (không để lộ mảng xanh áo ở giữa cổ!)
  const yemX = mood === 'doi' ? cx - 3 : cx + 1;
  fillProfile(p, [
    [topY - 2, neckX - 3, neckX + 4],
    [topY + 5, yemX - 5,  yemX + 5],
  ], (x, y, nx) => y <= topY - 1 ? CT.d0 : nx > 0.35 ? CT.d1 : nx < -0.2 ? CT.d3 : CT.d2);

  // Yếm nghệ cổ cánh nhạn giữa ngực
  fillProfile(p, [
    [topY + 5,  yemX - 4, yemX + 4],
    [topY + 9,  yemX - 6, yemX + 6],
    [topY + 18, yemX - 5, yemX + 5],
    [63,        yemX - 4, yemX + 4],
  ], (x, y, nx) => {
    if (y === topY + 5) return CT.y3;
    if (nx < -0.2) return CT.y3;
    if (nx > 0.45) return CT.y0;
    if (nx > 0.15) return CT.y1;
    return CT.y2;
  });
  stroke(p, yemX - 4, topY + 5, neckX - 3, topY + 1, CT.y3);
  stroke(p, yemX + 4, topY + 5, neckX + 4, topY + 1, CT.y1);
  stroke(p, yemX - 6, topY + 5, yemX - 5, 63, CT.g0);
  stroke(p, yemX + 6, topY + 5, yemX + 5, 63, CT.g0);

  // THƯỚC VẢI VÀNG NHẠT VẮT CỔ mềm mại (vòng ôm quanh cổ, không bọc viền đen cứng hai bên!)
  const tapeL = mood === 'doi' ? cx - 8 : cx - 7;
  const tapeR = mood === 'doi' ? cx + 3 : cx + 8;
  stroke(p, neckX - 4, topY + 1, tapeL, topY + 4, CT.t3, 1);
  stroke(p, neckX + 4, topY + 1, tapeR, topY + 4, CT.t2, 1);
  for (const [tx, endY] of [[tapeL, 63], [tapeR, mood === 'nghi' ? 51 : 60]]) {
    for (let y = topY + 3; y <= endY; y++) {
      const sway = Math.round(Math.sin((y - topY) * 0.18) * 0.9);
      const x = tx + sway;
      if (x < 2 || x > 61) continue;
      p.set(x - 1, y, CT.g0); // bóng mềm cạnh áo xanh (không dùng viền đen cứng!)
      p.set(x, y, CT.t4);
      p.set(x + 1, y, CT.t3);
      p.set(x + 2, y, (y - topY) % 3 === 0 ? CT.t0 : CT.t1); // vạch chia thước sắc nét 1 px!
      p.set(x + 3, y, CT.y0);
    }
    if (endY < 63) {
      const sway = Math.round(Math.sin((endY - topY) * 0.18) * 0.9);
      p.rect(tx + sway, endY + 1, 3, 1, CT.t0);
    }
  }
}

function makeCoThoa(mood) {
  const p = new P(64, 64);
  if (mood === 'vui') {
    drawCoThoaBody(p, 28, 37, 'vui');
    drawCoThoaHead(p, 27, 20, 'vui');
    drawBentArm(p, [[43, 63], [48, 49], [50, 38]], [3.2, 2.8, 2.3], CT_SLEEVE, { openStart: true, openEnd: true });
    stamp(p, 44, 27, [
      '.....##.##..',
      '....#32#32#.',
      '..###32#32##',
      '.#32#32232#1#',
      '.#322322221#',
      '..#3222221#.',
      '.##322221#..',
      '#3222221#...',
      '.##3221#....',
      '...#321#....',
      '...#g20#....',
    ], { 0: CT.g0, 1: CT.d1, 2: CT.d2, 3: CT.d3, g: CT.g3 });
  } else if (mood === 'nghi') {
    drawCoThoaBody(p, 35, 40, 'nghi');
    drawCoThoaHead(p, 36, 23, 'nghi');
    drawBentArm(p, [[19, 63], [12, 51], [29, 39]], [3.1, 2.7, 2.2], CT_SLEEVE, { openStart: true, openEnd: true });
    stamp(p, 27, 33, [
      '.....##..',
      '....#32#.',
      '.####32#.',
      '#332#21#.',
      '#322221#.',
      '.#2211#..',
      '..####...',
    ], { 1: CT.d1, 2: CT.d2, 3: CT.d3 });
    drawBentArm(p, [[51, 63], [47, 53]], [3.0, 2.4], CT_SLEEVE, { openStart: true, openEnd: true });
    stamp(p, 40, 47, [
      '..##.##..',
      '.#32#32#.',
      '.#32221#.',
      '#322111#.',
      '.######..',
    ], { 1: CT.d1, 2: CT.d2, 3: CT.d3 });
  } else {
    drawCoThoaBody(p, 32, 37, 'doi');
    // Chống nạnh mượt hai bên tạo đôi cánh khuỷu siêu rõ!
    drawBentArm(p, [[21, 43], [11, 54], [21, 61]], [2.9, 2.7, 2.4], CT_SLEEVE, { openStart: true, openEnd: true });
    drawBentArm(p, [[44, 43], [54, 54], [44, 61]], [3.0, 2.8, 2.4], CT_SLEEVE, { openStart: true, openEnd: true });
    stamp(p, 18, 59, ['.####.', '#3321#', '#2211#', '.####.'], { 1: CT.d1, 2: CT.d2, 3: CT.d3 });
    stamp(p, 40, 59, ['.####.', '#2211#', '#2110#', '.####.'], { 0: CT.d0, 1: CT.d1, 2: CT.d2 });
    drawCoThoaHead(p, 30, 20, 'doi');
  }
  return validate(`mat.co_thoa.${mood}`, outline(p), 64, 64);
}

// ============================================================================
// 4. BA TỜ ĐỘNG TÁC 48 × 96 (khung 24 × 24, 2 cột, 4 hàng xuống/lên/trái/phải; trái = lật phải)
// ============================================================================
function packAction(name, down0, down1, up0, up1, right0, right1) {
  const s = new P(48, 96);
  s.put(down0, 0, 0).put(down1, 24, 0);
  s.put(up0, 0, 24).put(up1, 24, 24);
  s.put(right0.flip(), 0, 48).put(right1.flip(), 24, 48);
  s.put(right0, 0, 72).put(right1, 24, 72);
  return validate(name, s, 48, 96);
}

// ---- 4.1 dang.ren.png: búa thợ rèn giơ lên, rồi nện xuống đe nhỏ có phôi sắt đỏ và tia lửa #FFDC82 #E8963A ----
// Tia lửa 1 px KHÔNG bọc viền đen để sáng rực tự nhiên!
const REN_COL = {
  // Cán gỗ
  g: M.go[2], G: M.go[4], d: M.go[1],
  // Đầu búa & đe sắt
  '0': M.stone[0], '1': M.stone[1], '2': M.stone[2], '3': M.stone[3], '4': M.stone[4], '5': M.stone[5],
  // Khúc gỗ kê đe
  w: M.goToi[2], W: M.goToi[3],
  // Phôi sắt nung đỏ & tia lửa lò rèn (#FFDC82, #FBBE55, #E8963A)
  r: M.ngoi[2], R: M.ngoi[3],
  o: EXTRA.sparkLo, y: EXTRA.sparkMid, Y: EXTRA.sparkHi,
};

function makeDangRen() {
  // Hàng 3 (Phải): tay cầm ở (12,12); búa giơ cao chếch trước-trên khỏi mặt; đe nhỏ mũi nhọn đặt trước mặt (x=13..22, y=15..22).
  const right0 = grid('dang.ren.phai0', 24, 24, [
    '........#####...........',
    '.......#54431#..........',
    '.......#43220#..........',
    '.......###G###..........',
    '.........#G#............',
    '.........#Gg#...........',
    '..........#Gg#..........',
    '..........#Gg#..........',
    '...........#Gg#.........',
    '...........#Gg#.........',
    '............#Gg#........',
    '............#g#.........',
    '............##..........',
    '........................',
    '........................',
    '..............####......',
    '.............#roYo#.....',
    '...........#########....',
    '..........#43332210##...',
    '...........###210###....',
    '.............#100#......',
    '............#WWwwW#.....',
    '............#######.....',
    '........................',
  ], REN_COL);
  const right1 = grid('dang.ren.phai1', 24, 24, [
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '................o.......',
    '.............o...Y..o...',
    '..............Y...y.....',
    '............o..Y.o...Y..',
    '.............y.###..o...',
    '.............##543#..Y..',
    '.......#####.#4321#.....',
    '......#GGGGg##3210#Y....',
    '.......#####.YoYYo#.....',
    '.............#roYo#.....',
    '...........#########....',
    '..........#43332210##...',
    '...........###210###....',
    '.............#100#......',
    '............#WWwwW#.....',
    '............#######.....',
    '........................',
    '........................',
  ], REN_COL);

  // Hàng 0 (Xuống): tay phải ở (12,12), đe đặt chếch giữa-trước mặt (x=4..14, y=16..22).
  const down0 = grid('dang.ren.xuong0', 24, 24, [
    '........................',
    '............#####.......',
    '...........#54431#......',
    '...........#43220#......',
    '...........###G###......',
    '.............#G#........',
    '............#Gg#........',
    '............#Gg#........',
    '...........#Gg#.........',
    '...........#Gg#.........',
    '..........#Gg#..........',
    '..........#g#...........',
    '..........##............',
    '........................',
    '........................',
    '.......####.............',
    '......#roYo#............',
    '....#########...........',
    '...#43332210##..........',
    '....###210###...........',
    '......#100#.............',
    '.....#WWwwW#............',
    '.....#######............',
    '........................',
  ], REN_COL);
  const down1 = grid('dang.ren.xuong1', 24, 24, [
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '.......o.....o..........',
    '........Y...y...........',
    '....o....Y.o....o.......',
    '.....y....Y....y........',
    '......#####.............',
    '.....#54431#..Y.........',
    '.....#43220#####........',
    '.....#3210#GGGGg#.......',
    '.....YoYYo#.####........',
    '......#roYo#............',
    '....#########...........',
    '...#43332210##..........',
    '....###210###...........',
    '......#100#.............',
    '.....#WWwwW#............',
    '.....#######............',
    '........................',
    '........................',
  ], REN_COL);

  // Hàng 1 (Lên): vẽ sau người -> dời búa & tia lửa lên cao-phải (x=13..22) để không bị lưng người che!
  const up0 = grid('dang.ren.len0', 24, 24, [
    '........................',
    '.............#####......',
    '............#54431#.....',
    '............#43220#.....',
    '............###G###.....',
    '..............#G#.......',
    '.............#Gg#.......',
    '.............#Gg#.......',
    '............#Gg#........',
    '............#Gg#........',
    '...........#Gg#.........',
    '...........#g#..........',
    '...........##...........',
    '........................',
    '........................',
    '.............####.......',
    '............#roYo#......',
    '...........########.....',
    '..........#4332210#.....',
    '...........##210##......',
    '............#100#.......',
    '...........#WWwwW#......',
    '...........#######......',
    '........................',
  ], REN_COL);
  const up1 = grid('dang.ren.len1', 24, 24, [
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '................o.......',
    '..............o..Y..o...',
    '...............Y..y.....',
    '.............o..Y..Y....',
    '..............#####.....',
    '.............#54431#....',
    '..........####43220#....',
    '.........#GGGG3210#.....',
    '..........###YoYYo#.....',
    '.............#roYo#.....',
    '...........########.....',
    '..........#4332210#.....',
    '...........##210##......',
    '............#100#.......',
    '...........#WWwwW#......',
    '...........#######......',
    '........................',
    '........................',
    '........................',
  ], REN_COL);

  return packAction('dang.ren', down0, down1, up0, up1, right0, right1);
}

// ---- 4.2 dang.may.png: tấm vải gập góc vuông vắn có đường khâu trắng + kim bạc mảnh kéo sợi chỉ sáng 1 px KHÔNG bọc viền ----
const MAY_COL = {
  // Tấm vải đỏ gập mép (vuông vắn có nếp gập rõ & viền gấu sáng T, không tròn như quả!)
  r: M.ngoi[1], R: EXTRA.shirtRed, l: M.ngoi[3], L: M.ngoi[4],
  // Kim khâu bạc mảnh (1 px ruột bạc sáng, sắc nét)
  s: M.stone[1], S: M.stone[3], W: M.stone[5],
  // Sợi chỉ trắng ngà 1 px KHÔNG viền!
  t: M.vua[5], T: M.voi[4],
};

function makeDangMay() {
  // Hàng 3 (Phải): tấm vải vuông gập nếp trước mặt (x=10..19, y=13..20); Col 0 kim mảnh đâm vào nếp vải; Col 1 kim kéo sợi chỉ vút lên cao-phải!
  const right0 = grid('dang.may.phai0', 24, 24, [
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '................t.......',
    '...............t.t......',
    '...............#t.t.....',
    '..............#W#..t....',
    '.............#W#...t....',
    '............#W#...t.....',
    '..........###W#####.....',
    '.........#LLlRlRRR#.....',
    '.........#LRtRtRRR#.....',
    '.........#lRRRRrRR#.....',
    '.........#lRRrrrRR#.....',
    '.........#TTTTTTTr#.....',
    '..........########......',
    '........................',
    '........................',
    '........................',
    '........................',
  ], MAY_COL);
  const right1 = grid('dang.may.phai1', 24, 24, [
    '........................',
    '........................',
    '........................',
    '....................#...',
    '...................#W#..',
    '..................#W#...',
    '.................#W#....',
    '.................#t.....',
    '..................t.....',
    '.................t......',
    '................t.......',
    '...............t........',
    '..............t.........',
    '..........####t####.....',
    '.........#LLlRtRRR#.....',
    '.........#LRtRtRRR#.....',
    '.........#lRRRRrRR#.....',
    '.........#lRRrrrRR#.....',
    '.........#TTTTTTTr#.....',
    '..........########......',
    '........................',
    '........................',
    '........................',
    '........................',
  ], MAY_COL);

  // Hàng 0 (Xuống): tấm vải vuông gập góc trước ngực (x=4..14, y=13..19), kim mảnh đâm xuống (col 0) vs kéo chỉ vút lên-phải (col 1)!
  const down0 = grid('dang.may.xuong0', 24, 24, [
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '..............t.........',
    '.............t.t........',
    '............#t..t.......',
    '...........#W#...t......',
    '..........#W#....t......',
    '.........#W#....t.......',
    '.....####W#####t........',
    '....#LLlRlRRR#..........',
    '....#LRtRtRRR#..........',
    '....#lRRRRrRR#..........',
    '....#lRRrrrRR#..........',
    '....#TTTTTTTr#..........',
    '.....########...........',
    '........................',
    '........................',
    '........................',
    '........................',
  ], MAY_COL);
  const down1 = grid('dang.may.xuong1', 24, 24, [
    '........................',
    '........................',
    '........................',
    '.................#......',
    '................#W#.....',
    '...............#W#......',
    '..............#W#.......',
    '..............#t........',
    '...............t........',
    '..............t.........',
    '.............t..........',
    '............t...........',
    '...........t............',
    '.....#####t####.........',
    '....#LLlRtRRR#..........',
    '....#LRtRtRRR#..........',
    '....#lRRRRrRR#..........',
    '....#lRRrrrRR#..........',
    '....#TTTTTTTr#..........',
    '.....########...........',
    '........................',
    '........................',
    '........................',
    '........................',
  ], MAY_COL);

  // Hàng 1 (Lên): vẽ sau người -> đặt ở mép phải (x=13..22) để thấy rõ tay kéo kim chỉ vút lên!
  const up0 = grid('dang.may.len0', 24, 24, [
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '..................t.....',
    '.................t.t....',
    '................#t..t...',
    '...............#W#..t...',
    '..............#W#...t...',
    '.............#W#...t....',
    '............##W####.....',
    '...........#LLlRlR#.....',
    '...........#LRtRRR#.....',
    '...........#TTTTTr#.....',
    '............######......',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
  ], MAY_COL);
  const up1 = grid('dang.may.len1', 24, 24, [
    '........................',
    '........................',
    '....................#...',
    '...................#W#..',
    '..................#W#...',
    '.................#W#....',
    '.................#t.....',
    '..................t.....',
    '.................t......',
    '................t.......',
    '...............t........',
    '..............t.........',
    '.............t..........',
    '............#t#####.....',
    '...........#LLlRlR#.....',
    '...........#LRtRRR#.....',
    '...........#TTTTTr#.....',
    '............######......',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
    '........................',
  ], MAY_COL);

  return packAction('dang.may', down0, down1, up0, up1, right0, right1);
}

// ---- 4.3 dang.keo_nhi.png: đàn nhị thanh mảnh dựng đứng bên trái người (không che mặt!), cần gỗ #5D3922 1 px lõi, hai trục mảnh, bầu đàn #AB733F mặt da sáng, vĩ tre kéo ra / đẩy vào ----
const NHI_COL = {
  n: M.go[0], N: M.go[1], g: M.go[2],
  b: M.go[2], B: M.go[3], L: M.go[4], f: M.vua[4], F: M.vua[5],
  k: M.treKho[2], K: M.treKho[4], s: M.vua[5],
};

function makeDangKeoNhi() {
  // Hàng 3 (Phải): đàn nhị thanh mảnh dựng hẳn trước người (cần ở x=16, không chạm mặt!), vĩ tre kéo ra phải (col 0) vs đẩy vào trái (col 1)!
  const right0 = grid('dang.keo_nhi.phai0', 24, 24, [
    '........................',
    '................#.......',
    '...............#N#......',
    '.............###N#......',
    '............#g#gN#......',
    '.............###N#......',
    '.............###N#s.....',
    '............#g#gN#s.....',
    '.............###N#s.....',
    '...............#N#s.....',
    '...............#N#s.....',
    '...............#N#s.....',
    '..............##N#s####.',
    '.............#KK#sKKKKK#',
    '..............##s#sssss#',
    '...............#N#......',
    '..............##N###....',
    '.............#LBBbF#....',
    '.............#LBBbF#....',
    '.............#BBbbF#....',
    '..............#####.....',
    '...............#n#......',
    '................#.......',
    '........................',
  ], NHI_COL);
  const right1 = grid('dang.keo_nhi.phai1', 24, 24, [
    '........................',
    '................#.......',
    '...............#N#......',
    '.............###N#......',
    '............#g#gN#......',
    '.............###N#......',
    '.............###N#s.....',
    '............#g#gN#s.....',
    '.............###N#s.....',
    '...............#N#s.....',
    '...............#N#s.....',
    '...............#N#s.....',
    '.........#######N#s.....',
    '........#KKKKKKK#sKK#...',
    '........#sssssss#s##....',
    '...............#N#......',
    '..............##N###....',
    '.............#LBBbF#....',
    '.............#LBBbF#....',
    '.............#BBbbF#....',
    '..............#####.....',
    '...............#n#......',
    '................#.......',
    '........................',
  ], NHI_COL);

  // Hàng 0 (Xuống): đàn nhị dựng gọn bên ĐÙI TRÁI / SƯỜN TRÁI người chơi (cần x=3 -> person x=8, KHÔNG CHE MẶT!), vĩ kéo dài sang phải (col 0) vs đẩy sâu sang trái (col 1)!
  const down0 = grid('dang.keo_nhi.xuong0', 24, 24, [
    '........................',
    '...#....................',
    '..#N#...................',
    '###N#...................',
    '#g#N#...................',
    '###N#...................',
    '###N#s..................',
    '#g#N#s..................',
    '###N#s..................',
    '..#N#s..................',
    '..#N#s..................',
    '..#N#s..................',
    '..#N#s###########.......',
    '.#K#sKKKKKKKKKKKK#......',
    '..#s#ssssssssssss#......',
    '..#N#...................',
    '.##N###.................',
    '#LBFFBb#................',
    '#LBffBb#................',
    '#BBffbb#................',
    '.######.................',
    '...#n#..................',
    '....#...................',
    '........................',
  ], NHI_COL);
  const down1 = grid('dang.keo_nhi.xuong1', 24, 24, [
    '........................',
    '...#....................',
    '..#N#...................',
    '###N#...................',
    '#g#N#...................',
    '###N#...................',
    '###N#s..................',
    '#g#N#s..................',
    '###N#s..................',
    '..#N#s..................',
    '..#N#s..................',
    '..#N#s..................',
    '.##N#s#####.............',
    '#KK#sKKKKKK#............',
    '#ss#sssssss#............',
    '..#N#...................',
    '.##N###.................',
    '#LBFFBb#................',
    '#LBffBb#................',
    '#BBffbb#................',
    '.######.................',
    '...#n#..................',
    '....#...................',
    '........................',
  ], NHI_COL);

  // Hàng 1 (Lên): vẽ sau lưng -> cần đàn thanh mảnh & hai trục nhô rõ bên phải vai (cần x=15) và vĩ tre kéo ra/đẩy vào rõ rệt!
  const up0 = grid('dang.keo_nhi.len0', 24, 24, [
    '...............#........',
    '..............#N#.......',
    '..............#N###.....',
    '..............#N#g#.....',
    '..............#N###.....',
    '..............#N###.....',
    '..............#N#g#.....',
    '..............#N###.....',
    '..............#N#.......',
    '..............#N#.......',
    '..............#N#.......',
    '..............#N#######.',
    '.............#K#KKKKKKK#',
    '..............##sssssss#',
    '..............#N#.......',
    '.............##N##......',
    '............#LBBBb#.....',
    '............#LBBBb#.....',
    '............#BBbbb#.....',
    '.............#####......',
    '..............#n#.......',
    '...............#........',
    '........................',
    '........................',
  ], NHI_COL);
  const up1 = grid('dang.keo_nhi.len1', 24, 24, [
    '...............#........',
    '..............#N#.......',
    '..............#N###.....',
    '..............#N#g#.....',
    '..............#N###.....',
    '..............#N###.....',
    '..............#N#g#.....',
    '..............#N###.....',
    '..............#N#.......',
    '..............#N#.......',
    '..............#N#.......',
    '..........#####N###.....',
    '.........#KKKK#KKKK#....',
    '.........#ssss#ssss#....',
    '..............#N#.......',
    '.............##N##......',
    '............#LBBBb#.....',
    '............#LBBBb#.....',
    '............#BBbbb#.....',
    '.............#####......',
    '..............#n#.......',
    '...............#........',
    '........................',
    '........................',
  ], NHI_COL);

  return packAction('dang.keo_nhi', down0, down1, up0, up1, right0, right1);
}

// ============================================================================
// GHI CẢ 12 TỆP PNG VÀO game/art/ & TẠO ẢNH SOÁT
// ============================================================================
const out = {
  'mat.ba_xuyen.vui': makeBaXuyen('vui'),
  'mat.ba_xuyen.nghi': makeBaXuyen('nghi'),
  'mat.ba_xuyen.doi': makeBaXuyen('doi'),
  'mat.ong_be.vui': makeOngBe('vui'),
  'mat.ong_be.nghi': makeOngBe('nghi'),
  'mat.ong_be.doi': makeOngBe('doi'),
  'mat.co_thoa.vui': makeCoThoa('vui'),
  'mat.co_thoa.nghi': makeCoThoa('nghi'),
  'mat.co_thoa.doi': makeCoThoa('doi'),
  'dang.ren': makeDangRen(),
  'dang.may': makeDangMay(),
  'dang.keo_nhi': makeDangKeoNhi(),
};

fs.mkdirSync(ART, { recursive: true });
for (const [id, pic] of Object.entries(out)) {
  pic.save(path.join(ART, `${id}.png`));
}

// Xuất ảnh soát chính art_src/xem_thu/pho_cho_lo2b.png (phóng 3× gọn đẹp, đủ cả 9 mặt + bóng đen + 3 dáng + mẫu!)
const ref = n => P.load(path.join(ART, `${n}.png`));
const preview = new P(436, 218).rect(0, 0, 436, 218, M.co[3]);
const people = ['ba_xuyen', 'ong_be', 'co_thoa'];
const moods = ['vui', 'nghi', 'doi'];
people.forEach((who, r) => {
  moods.forEach((m, c) => {
    const pic = out[`mat.${who}.${m}`];
    preview.put(pic, 4 + c * 68, 4 + r * 68);
  });
});
// Cột giữa-phải: 3 dáng mới + 2 dáng mẫu (dang.giuong_cung, dang.hat)
preview.put(out['dang.ren'], 212, 4);
preview.put(out['dang.may'], 266, 4);
preview.put(out['dang.keo_nhi'], 320, 4);
preview.put(ref('dang.giuong_cung'), 376, 4);
preview.put(ref('dang.hat'), 376, 110);
// Hàng dưới cột phải: ghép thử 3 dáng lên người thật ở hướng xuống & phải
const testPeople = [
  ['dang.ren', ref('anh_doan')],
  ['dang.may', ref('co_may')],
  ['dang.keo_nhi', ref('ba_to')],
];
testPeople.forEach(([act, person], i) => {
  const bx = 212 + i * 54;
  // Xuống: col 0, col 1
  preview.put(person, bx, 114, 0, 0, 24, 32).put(out[act], bx + 5, 114 + 11, 0, 0, 24, 24);
  preview.put(person, bx + 26, 114, 0, 0, 24, 32).put(out[act], bx + 26 + 5, 114 + 11, 24, 0, 24, 24);
  // Phải: col 0, col 1
  preview.put(person, bx, 164, 0, 96, 24, 32).put(out[act], bx + 3, 164 + 11, 0, 72, 24, 24);
  preview.put(person, bx + 26, 164, 0, 96, 24, 32).put(out[act], bx + 26 + 3, 164 + 11, 24, 72, 24, 24);
});

fs.mkdirSync(path.dirname(XEM), { recursive: true });
preview.scale(3).save(XEM);

// Xuất ảnh soát nháp chi tiết 3× & 6× (cả mặt, bóng đen, và ghép 4 hướng của cả 3 dáng lên người thật!)
const nhapIdx = process.argv.indexOf('--nhap');
if (nhapIdx >= 0 && process.argv[nhapIdx + 1]) {
  const dir = process.argv[nhapIdx + 1];
  fs.mkdirSync(dir, { recursive: true });

  // 1. 9 chân dung + bóng đen (3× và từng người 6×)
  const allP = new P(424, 212).rect(0, 0, 424, 212, M.co[3]);
  const refs = [ref('ba_to').crop(0, 0, 24, 32), ref('anh_doan').crop(0, 0, 24, 32), ref('co_may').crop(0, 0, 24, 32)];
  people.forEach((who, r) => {
    const one = new P(240, 140).rect(0, 0, 240, 140, M.co[3]);
    moods.forEach((m, c) => {
      const pic = out[`mat.${who}.${m}`];
      one.put(pic, 4 + c * 68, 4).put(silhouette(pic), 4 + c * 68, 72);
      allP.put(pic, 4 + c * 68, 4 + r * 68).put(silhouette(pic), 214 + c * 68, 4 + r * 68);
    });
    one.put(refs[r], 210, 20);
    one.scale(6).save(path.join(dir, `${who}_6x.png`));
  });
  allP.scale(3).save(path.join(dir, 'portraits_all_3x.png'));

  // 2. Ba tờ động tác đứng cạnh mẫu (3× và 6×)
  const actSheet = new P(272, 108).rect(0, 0, 272, 108, M.co[3]);
  actSheet.put(out['dang.ren'], 4, 6);
  actSheet.put(out['dang.may'], 56, 6);
  actSheet.put(out['dang.keo_nhi'], 108, 6);
  actSheet.put(ref('dang.giuong_cung'), 166, 6);
  actSheet.put(ref('dang.hat'), 218, 6);
  actSheet.scale(3).save(path.join(dir, 'dang_3x.png'));
  actSheet.scale(6).save(path.join(dir, 'dang_6x.png'));

  // 3. Ghép cả 3 động tác lên người thật đủ 4 hướng × 2 nhịp đúng tọa độ StandingView.cs (6×)
  const offsets = [[5, 11], [5, 11], [-3, 11], [3, 11]];
  const overlay = new P(280, 152).rect(0, 0, 280, 152, M.co[3]);
  testPeople.forEach(([act, person], aIdx) => {
    const bx = 6 + aIdx * 92;
    for (let row = 0; row < 4; row++) {
      for (let col = 0; col < 2; col++) {
        const px = bx + col * 42, py = 6 + row * 36;
        const [ox, oy] = offsets[row];
        if (row === 1) {
          overlay.put(out[act], px + ox, py + oy, col * 24, row * 24, 24, 24);
          overlay.put(person, px, py, 0, row * 32, 24, 32);
        } else {
          overlay.put(person, px, py, 0, row * 32, 24, 32);
          overlay.put(out[act], px + ox, py + oy, col * 24, row * 24, 24, 24);
        }
      }
    }
  });
  overlay.scale(6).save(path.join(dir, 'dang_overlay_6x.png'));
}

console.log('Đã ghi đủ 12 PNG và art_src/xem_thu/pho_cho_lo2b.png.');
