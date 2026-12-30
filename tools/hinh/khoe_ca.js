// Vẽ 13 hình cá khoe 48 × 32 (game/art/khoe.<mon>.png) cho game Về Làng.
// Chỉ dùng màu trong mục 4 và 6.3 của ART_UI_SPEC.md, tránh 12 màu cỏ/lá mùa xuân để Pictures không đổi màu cá theo mùa.
// Chạy: node tools/hinh/khoe_ca.js [--preview <path>]
const path = require('path');
const P = require('./png.js');
const M = require('./mau.js');

const W = 48, H = 32;
const O = M.vien[0]; // #2A1A12
const OUT_DIR = path.join(__dirname, '../../game/art');

// Các dải màu an toàn (không trùng 12 màu xuân trong SeasonColors.cs).
const PAL = {
  laHa: M.laHa,
  laThu: ['#2A3A20', '#46552A', '#6B7434', '#97943F', '#C2B553', '#E6DA84'],
  laDong: ['#20352C', '#34503E', '#4E6B50', '#6E8A63', '#98AD80', '#C6D3A8'],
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
  non: ['#865A2B', '#BD8A45', '#E2B765', '#F7DC97', '#FFF3CB'],
  eyeDark: '#2C222F',
  crimson: '#B9373A',
};

const SPRING_FORBIDDEN = new Set([
  '#4F7631', '#6A903B', '#87AA46', '#9CBC50', '#B4CE64', '#D5E58C',
  '#1C331C', '#2B4C22', '#3F6B28', '#5C8D2F', '#86B43B', '#BEDB5E',
]);

function makeCanvas() { return new P(W, H); }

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
  let minY = H, maxY = -1;
  for (const [, y] of pts) { minY = Math.min(minY, Math.floor(y)); maxY = Math.max(maxY, Math.ceil(y)); }
  minY = Math.max(0, minY); maxY = Math.min(H - 1, maxY);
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
      const b = Math.min(W - 1, Math.floor(xs[i + 1] - 0.5));
      for (let x = a; x <= b; x++) {
        const c = typeof colFn === 'function' ? colFn(x, y) : colFn;
        if (c) pic.set(x, y, c);
      }
    }
  }
}

// Vẽ thân cá theo đường sống lưng (spine) và độ dày trên/dưới, tạo khối sáng tối 3-4 bậc ánh sáng trên trái.
function drawBody(pic, opts) {
  const { xStart, xEnd, spineY, topR, botR, shade } = opts;
  const x0 = Math.max(1, Math.floor(xStart));
  const x1 = Math.min(W - 2, Math.ceil(xEnd));
  for (let x = x0; x <= x1; x++) {
    const t = Math.max(0, Math.min(1, (x - xStart) / (xEnd - xStart)));
    const cy = spineY(t);
    const rt = topR(t);
    const rb = botR(t);
    if (rt + rb < 0.45) continue;
    const yTop = Math.max(1, Math.round(cy - rt));
    const yBot = Math.min(H - 2, Math.round(cy + rb));
    for (let y = yTop; y <= yBot; y++) {
      const v = y <= cy ? -Math.min(1, (cy - y) / Math.max(0.5, rt)) : Math.min(1, (y - cy) / Math.max(0.5, rb));
      const col = shade(t, v, x, y, cy, rt, rb);
      if (col) pic.set(x, y, col);
    }
  }
}

// Vẽ mắt rõ có tròng đậm và chấm sáng góc trên trái.
function drawEye(pic, x, y, ringCol, big = false) {
  x = Math.round(x); y = Math.round(y);
  if (big) {
    pic.set(x, y - 1, ringCol);
    pic.set(x + 1, y - 1, ringCol);
    pic.set(x - 1, y, ringCol);
    pic.set(x - 1, y + 1, ringCol);
    pic.set(x + 2, y, ringCol);
    pic.set(x, y + 2, ringCol);
    pic.set(x + 1, y + 2, ringCol);
    pic.rect(x, y, 2, 2, PAL.eyeDark);
    pic.set(x, y, PAL.vua[5]);
  } else {
    pic.set(x, y - 1, ringCol);
    pic.set(x - 1, y, ringCol);
    pic.set(x + 1, y, ringCol);
    pic.set(x, y + 1, ringCol);
    pic.rect(x, y, 2, 2, PAL.eyeDark);
    pic.set(x, y, PAL.vua[5]);
  }
}

// Viền ngoài 1 px #2A1A12 quanh mọi điểm ảnh, căn gốc hình đúng giữa khung 48 × 32.
function finish(raw) {
  const b = raw.box();
  const ox = Math.round((W - b.w) / 2) - b.x;
  const oy = Math.round((H - b.h) / 2) - b.y;
  const centered = new P(W, H);
  centered.put(raw, ox, oy);

  const out = new P(W, H);
  for (let y = 0; y < H; y++) {
    for (let x = 0; x < W; x++) {
      const c = centered.get(x, y);
      if (c) {
        out.set(x, y, c);
      } else if (
        centered.get(x - 1, y) || centered.get(x + 1, y) ||
        centered.get(x, y - 1) || centered.get(x, y + 1)
      ) {
        out.set(x, y, O);
      }
    }
  }
  return out;
}

// =========================================================================
// 1. CÁ RÔ ĐỒNG (ca_ro): thân bầu chắc hơi ngẩng, vây lưng gai dài, đốm mang đen, màu rêu vàng.
// =========================================================================
function drawCaRo() {
  const p = makeCanvas();
  const spine = t => 17.5 - 2.6 * Math.sin(t * Math.PI) - 1.8 * Math.pow(t, 2);
  const topR = t => t < 0.25 ? 1.5 + 6.4 * Math.sin((t / 0.25) * Math.PI * 0.5)
    : t < 0.72 ? 7.9 - 2.2 * ((t - 0.25) / 0.47)
    : 5.7 - 3.5 * ((t - 0.72) / 0.28);
  const botR = t => t < 0.24 ? 1.5 + 5.2 * Math.sin((t / 0.24) * Math.PI * 0.5)
    : t < 0.70 ? 6.7 - 1.5 * ((t - 0.24) / 0.46)
    : 5.2 - 3.0 * ((t - 0.70) / 0.30);

  // Đuôi bầu hếch lên nhẹ, nan vây tỏa đều (không nhiễu hạt).
  fillPoly(p, [[34, 12], [43, 6], [44, 12], [41, 14], [44, 18], [41, 21], [34, 17]], (x, y) => {
    const ray = Math.abs((y - 14) - (x - 34) * -0.45) < 0.7 || Math.abs((y - 15) - (x - 34) * 0.35) < 0.7;
    if (ray) return PAL.laThu[1];
    return y < 14 ? PAL.laThu[3] : PAL.laThu[2];
  });

  // Vây lưng gai dài nổi bật.
  for (let x = 13; x <= 33; x++) {
    const t = (x - 6) / 30;
    const baseY = Math.round(spine(t) - topR(t));
    const spike = (x % 2 === 0) ? 5 : 3;
    for (let dy = 1; dy <= spike; dy++) {
      p.set(x, baseY - dy, dy >= spike - 1 ? PAL.laThu[4] : dy >= 2 ? PAL.laThu[2] : PAL.laThu[1]);
    }
  }

  // Vây hậu môn gai dưới bụng.
  for (let x = 22; x <= 33; x++) {
    const t = (x - 6) / 30;
    const baseY = Math.round(spine(t) + botR(t));
    const spike = (x % 2 === 0) ? 4 : 2;
    for (let dy = 1; dy <= spike; dy++) {
      p.set(x, baseY + dy, dy === spike ? PAL.thoc[3] : PAL.laThu[1]);
    }
  }

  // Thân bầu chắc, ánh sáng trên trái, vằn rêu mảnh dọc hông.
  drawBody(p, {
    xStart: 6, xEnd: 36, spineY: spine, topR, botR,
    shade: (t, v, x) => {
      const bar = t > 0.30 && t < 0.86 && ((x - 16) % 5 === 0 || (x - 16) % 5 === 1) && v < 0.30;
      if (v < -0.68) return PAL.laThu[0];
      if (v < -0.22) return bar ? PAL.laThu[1] : (t < 0.55 ? PAL.laThu[3] : PAL.laThu[2]);
      if (v < 0.22) return bar ? PAL.laThu[2] : (t < 0.52 ? PAL.laThu[4] : PAL.laThu[3]);
      if (v < 0.62) return PAL.thoc[3];
      return v < 0.86 ? PAL.thoc[4] : PAL.thoc[5];
    },
  });

  // Miệng khẽ mở, nắp mang và chấm đen đặc trưng cá rô.
  plotLine(p, 6, 17, 8, 17, PAL.laThu[0]);
  plotLine(p, 14, 13, 15, 20, PAL.laThu[0]);
  plotLine(p, 15, 13, 16, 19, PAL.laThu[4]);
  p.rect(14, 15, 2, 2, O);
  // Vây ngực vàng rơm.
  fillPoly(p, [[15, 19], [20, 21], [19, 25], [14, 22]], (x, y) => y < 22 ? PAL.thoc[4] : PAL.thoc[2]);
  drawEye(p, 10, 14, PAL.thoc[4], true);
  return finish(p);
}

// =========================================================================
// 2. CÁ DIẾC (ca_diec): thân cao vồng lưng tròn trịa, ánh bạc-ngà vảy mịn, vây ngực đào, đuôi chẻ sâu.
// =========================================================================
function drawCaDiec() {
  const p = makeCanvas();
  const spine = t => 17.5 - 2.2 * Math.sin(t * Math.PI) - 1.8 * Math.pow(t, 2);
  const topR = t => t < 0.38 ? 1.4 + 9.0 * Math.sin((t / 0.38) * Math.PI * 0.5)
    : 10.4 - 8.2 * Math.pow((t - 0.38) / 0.62, 1.15);
  const botR = t => t < 0.34 ? 1.4 + 7.6 * Math.sin((t / 0.34) * Math.PI * 0.5)
    : 9.0 - 7.0 * Math.pow((t - 0.34) / 0.66, 1.15);

  // Đuôi chẻ sâu mảnh mai, có nan vây mảnh.
  fillPoly(p, [[33, 11], [44, 4], [41, 12], [38, 13], [43, 20], [40, 21], [33, 16]], (x, y) => {
    if (y < 10) return PAL.stone[4];
    if (y < 15) return PAL.stone[2];
    return PAL.stone[1];
  });

  // Vây lưng cao cong uyển chuyển.
  fillPoly(p, [[15, 8], [20, 2], [28, 4], [32, 10]], (x, y) => {
    if (y <= 4) return PAL.stone[5];
    return x % 3 === 0 ? PAL.stone[1] : PAL.stone[3];
  });

  // Vây bụng cam đào, vây hậu môn bạc xám.
  fillPoly(p, [[18, 24], [22, 28], [24, 24]], (x, y) => y < 26 ? PAL.ngoi[5] : PAL.ngoi[3]);
  fillPoly(p, [[26, 22], [30, 26], [33, 20]], PAL.stone[2]);

  // Thân cao tròn ánh bạc sáng khối rõ, vảy cong lấp lánh nhẹ ở mảng giữa.
  drawBody(p, {
    xStart: 6, xEnd: 35, spineY: spine, topR, botR,
    shade: (t, v, x, y) => {
      const row = Math.floor(y / 3);
      const sx = (x + (row % 2) * 2) % 4;
      const sy = y % 3;
      const scaleRim = t > 0.30 && t < 0.85 && v > -0.55 && v < 0.35 && sx === 0 && sy === 1;
      const scaleShine = t > 0.30 && t < 0.82 && v > -0.35 && v < 0.25 && sx === 2 && sy === 0;
      if (v < -0.72) return PAL.stone[1];
      if (v < -0.32) return scaleRim ? PAL.stone[1] : (t < 0.5 ? PAL.stone[3] : PAL.stone[2]);
      if (v < 0.18) return scaleShine ? PAL.vua[5] : scaleRim ? PAL.stone[2] : PAL.stone[4];
      if (v < 0.58) return PAL.stone[5];
      return PAL.vua[5];
    },
  });

  // Nắp mang bạc sáng.
  plotLine(p, 13, 12, 14, 21, PAL.stone[1]);
  plotLine(p, 14, 12, 15, 20, PAL.vua[5]);
  // Vây ngực ánh cam đào.
  fillPoly(p, [[14, 20], [19, 23], [17, 26], [13, 22]], (x, y) => y < 23 ? PAL.ngoi[5] : PAL.ngoi[3]);
  p.set(6, 17, PAL.stone[1]);
  drawEye(p, 9, 15, PAL.vua[5], true);
  return finish(p);
}

// =========================================================================
// 3. CÁ CHÉP (ca_chep): oai vệ uốn cong, vảy vàng đỏ rõ, 2 sợi râu tách nét, vây đỏ cam tia gọn.
// =========================================================================
function drawCaChep() {
  const p = makeCanvas();
  const spine = t => 18.0 - 4.0 * Math.sin(t * Math.PI * 1.15) + 1.5 * t;
  const topR = t => t < 0.30 ? 2.0 + 6.5 * Math.sin((t / 0.30) * Math.PI * 0.5)
    : 8.5 - 6.0 * Math.pow((t - 0.30) / 0.70, 1.1);
  const botR = t => t < 0.28 ? 1.8 + 5.8 * Math.sin((t / 0.28) * Math.PI * 0.5)
    : 7.6 - 5.3 * Math.pow((t - 0.28) / 0.72, 1.15);

  // Đuôi lớn xòe đỏ vàng có tia vây gọn (không chấm caro).
  fillPoly(p, [[35, 13], [45, 6], [46, 10], [41, 16], [45, 23], [42, 25], [35, 18]], (x, y) => {
    if (x > 42) return PAL.ngoi[2];
    const ray = Math.abs((y - 15) - (x - 35) * -0.55) < 0.65 || Math.abs((y - 16) - (x - 35) * 0.45) < 0.65;
    if (ray) return PAL.ngoi[2];
    return y < 13 ? PAL.thoc[4] : PAL.ngoi[4];
  });

  // Vây lưng uốn lượn dài, viền vàng trên cùng.
  fillPoly(p, [[15, 9], [19, 4], [29, 5], [35, 11], [33, 13], [16, 11]], (x, y) => {
    if (y <= 6) return PAL.thoc[4];
    return x % 3 === 0 ? PAL.ngoi[2] : PAL.ngoi[4];
  });

  // Vây bụng và hậu môn đỏ cam.
  fillPoly(p, [[18, 22], [22, 28], [25, 26], [23, 21]], (x, y) => y < 25 ? PAL.ngoi[4] : PAL.ngoi[2]);
  fillPoly(p, [[28, 21], [32, 26], [34, 23], [33, 19]], PAL.ngoi[3]);

  // Thân cá chép vảy vàng đỏ nổi khối 4 bậc.
  drawBody(p, {
    xStart: 6, xEnd: 37, spineY: spine, topR, botR,
    shade: (t, v, x, y) => {
      const row = Math.floor(y / 3);
      const sx = (x + (row % 2) * 2) % 4;
      const sy = y % 3;
      const isScaleEdge = t > 0.28 && t < 0.88 && (sx === 0 || (sy === 2 && sx === 1));
      const isScaleGlint = t > 0.28 && t < 0.84 && sx === 2 && sy === 0;
      if (v < -0.62) return isScaleEdge ? PAL.ngoi[0] : PAL.ngoi[1];
      if (v < -0.18) return isScaleEdge ? PAL.ngoi[1] : isScaleGlint ? PAL.thoc[4] : PAL.ngoi[3];
      if (v < 0.26) return isScaleEdge ? PAL.ngoi[2] : isScaleGlint ? PAL.thoc[5] : PAL.ngoi[4];
      if (v < 0.64) return isScaleEdge ? PAL.tranh[2] : PAL.thoc[3];
      return v < 0.86 ? PAL.thoc[4] : PAL.thoc[5];
    },
  });

  // Nắp mang vàng rực.
  plotLine(p, 13, 12, 14, 21, PAL.ngoi[1]);
  plotLine(p, 14, 13, 15, 20, PAL.thoc[4]);
  // Vây ngực rộng xòe.
  fillPoly(p, [[13, 20], [19, 23], [17, 27], [12, 23]], (x, y) => y < 23 ? PAL.thoc[4] : PAL.ngoi[3]);
  // Hai sợi râu chép tách nét gọn gàng ở khóe miệng!
  plotLine(p, 6, 19, 3, 22, PAL.thoc[3]);
  p.set(2, 23, PAL.ngoi[4]);
  plotLine(p, 9, 21, 8, 24, PAL.ngoi[3]);
  // Mắt to long lanh.
  drawEye(p, 10, 15, PAL.thoc[5], true);
  return finish(p);
}

// =========================================================================
// 4. CÁ TRÊ (ca_tre): cá trê đồng quay trái, đầu bẹt miệng rộng, thân thon dài cong mềm như đang quẫy,
//    da trơn nâu xám ô liu đậm, bụng vàng nhạt, vây lưng & vây hậu môn thấp chạy dài, đuôi quạt tròn tách cuống,
//    4 sợi râu 1px liền nét cong mềm (2 trên lướt ngược trên đầu, 2 dưới ngắn rủ dưới cằm), không bọc viền dày.
// =========================================================================
function drawCaTre() {
  const p = makeCanvas();
  // Đường sống lưng cong mềm chữ S như đang quẫy (đầu hơi chếch, lưng giữa uốn lên, đuôi lượn xuống).
  const xStart = 6, xEnd = 34;
  const spine = t => 18.8 - 3.0 * Math.sin(t * Math.PI * 1.08) + 0.5 * t;
  // Đầu bẹt dốc thấp, thân thon dài thu gọn mượt về cuống đuôi hẹp ở x=34..35.
  const topR = t => t < 0.30
    ? 0.8 + 2.1 * Math.pow(t / 0.30, 0.78)
    : 2.9 - 1.9 * Math.pow((t - 0.30) / 0.70, 0.95);
  const botR = t => t < 0.32
    ? 0.9 + 2.3 * Math.sin((t / 0.32) * Math.PI * 0.5)
    : 3.2 - 2.2 * Math.pow((t - 0.32) / 0.68, 0.92);

  // Vây lưng thấp chạy dài gần hết thân (x=16..32), chỉ cao 1-2px ôm mượt theo sống lưng, dừng rõ trước cuống đuôi.
  const dorsalOuterY = [
    13, 12, 12, 12, 12, 12, 12, 12, 12, 13, 13, 13, 14, 14, 15, 15, 16,
  ]; // tương ứng x = 16..32
  for (let i = 0; i < dorsalOuterY.length; i++) {
    const x = 16 + i;
    const t = (x - xStart) / (xEnd - xStart);
    const yBase = Math.round(spine(t) - topR(t));
    const yOuter = dorsalOuterY[i];
    for (let y = yOuter; y < yBase; y++) {
      const isOuter = (y === yOuter);
      const isRay = (x % 3 === 0);
      const col = isOuter
        ? (x < 26 ? PAL.vua[1] : PAL.vua[0])
        : (isRay ? PAL.datLuong[0] : PAL.vua[0]);
      p.set(x, y, col);
    }
  }

  // Vây hậu môn thấp chạy dài gần hết thân dưới (x=21..32), mép dưới uốn mượt, dừng rõ trước cuống đuôi.
  const analOuterY = [
    21, 21, 21, 21, 21, 21, 22, 22, 22, 22, 22, 21,
  ]; // tương ứng x = 21..32
  for (let i = 0; i < analOuterY.length; i++) {
    const x = 21 + i;
    const t = (x - xStart) / (xEnd - xStart);
    const yBase = Math.round(spine(t) + botR(t));
    const yOuter = analOuterY[i];
    for (let y = yBase + 1; y <= yOuter; y++) {
      const isOuter = (y === yOuter);
      const isRay = (x % 3 === 1);
      const col = isOuter
        ? PAL.vua[0]
        : (isRay ? PAL.datLuong[0] : PAL.vua[1]);
      p.set(x, y, col);
    }
  }

  // Đuôi tròn hình quạt tách rõ bằng cuống đuôi hẹp (x=34..35), mở quạt mềm rồi bo tròn ở x=36..43.
  const pedY = spine(1.0); // ~20.0
  const fanCx = 39.2;
  const fanCy = pedY - 0.6;
  for (let y = 14; y <= 26; y++) {
    for (let x = 36; x <= 43; x++) {
      const dx = x - 34.9;
      const dy = (y - pedY) + 0.14 * dx;
      const halfSpan = 1.0 + dx * 0.72;
      const ex = (x - fanCx) / 4.2;
      const ey = (y - fanCy) / 4.1;
      const e2 = ex * ex + ey * ey;
      if (Math.abs(dy) <= halfSpan && e2 <= 1.0) {
        let col;
        if (dy < -1.1) {
          col = (x <= 40 && e2 > 0.55) ? PAL.vua[2] : PAL.vua[1];
        } else if (dy < 2.4) {
          col = PAL.vua[0];
        } else {
          col = PAL.datLuong[0];
        }
        p.set(x, y, col);
      }
    }
  }
  // Ba tia vây quạt mảnh tỏa đều từ gốc cuống đuôi (liền nét, không chấm nhiễu).
  plotLine(p, 37, 19, 41, 17, PAL.datLuong[0]);
  plotLine(p, 37, 20, 42, 19, PAL.datLuong[0]);
  plotLine(p, 37, 20, 41, 22, PAL.datLuong[0]);

  // Thân thon dài da trơn nâu xám ô liu đậm (sáng trên trái), bụng vàng nhạt mịn, mảng rõ ít màu.
  drawBody(p, {
    xStart, xEnd, spineY: spine, topR, botR,
    shade: (t, v) => {
      if (v < -0.66) return PAL.laThu[0];
      // Dải bóng mượt da trơn phía trên trái dọc đầu và lưng trên
      if (v < -0.22) {
        if (t > 0.08 && t < 0.64 && v > -0.50) return PAL.vua[1];
        return t < 0.55 ? PAL.laThu[1] : PAL.vua[0];
      }
      // Hông nâu xám ô liu đậm (chuyển êm về cuống đuôi)
      if (v < 0.16) return t < 0.72 ? PAL.vua[0] : PAL.datLuong[0];
      if (v < 0.36) return t < 0.76 ? PAL.vua[2] : PAL.vua[0];
      // Bụng vàng nhạt mượt (sáng hơn ở phần trước-trên bụng, êm dần về sau)
      if (t > 0.84) return PAL.vua[0];
      if (v < 0.68) return t < 0.68 ? PAL.voi[4] : PAL.voi[3];
      return t < 0.70 ? PAL.voi[3] : PAL.vua[2];
    },
  });

  // Cuống đuôi hẹp nối thân với đuôi quạt (x=34..35), tạo eo tách rõ trên & dưới.
  const py = Math.round(pedY);
  p.set(35, py - 1, PAL.vua[0]);
  p.set(35, py, PAL.datLuong[0]);
  p.set(35, py + 1, PAL.datLuong[0]);
  p.set(34, py, PAL.datLuong[0]);

  // Đường rãnh mảnh dọc gốc vây lưng giúp vây tách rõ khỏi lưng.
  for (let x = 18; x <= 31; x++) {
    const t = (x - xStart) / (xEnd - xStart);
    p.set(x, Math.round(spine(t) - topR(t)), PAL.laThu[0]);
  }

  // Đầu bẹt, miệng rộng ngang mõm với môi dưới vàng nhạt, nắp mang gọn nhẹ.
  plotLine(p, 6, 19, 10, 19, PAL.datLuong[0]);
  p.set(7, 20, PAL.voi[4]);
  p.set(8, 20, PAL.voi[4]);
  p.set(9, 20, PAL.voi[3]);
  plotLine(p, 14, 15, 15, 18, PAL.datLuong[0]);
  p.set(15, 15, PAL.vua[1]);
  p.set(15, 16, PAL.vua[1]);

  // Vây ngực nhỏ gọn sau mang, vát xuôi mềm về sau.
  fillPoly(p, [[15, 19], [20, 20], [19, 22], [16, 22], [14, 20]], (x, y) => {
    if (y === 19 || (y === 20 && x <= 18)) return PAL.vua[2];
    return y === 21 ? PAL.vua[1] : PAL.vua[0];
  });

  // Mắt nhỏ đặt cao gần mõm: tròng tối 2×2 có chấm sáng trên trái rõ nét.
  p.rect(10, 16, 2, 2, O);
  p.set(10, 16, PAL.vua[5]);

  // Viền thân 1px #2A1A12 quanh toàn bộ thân, vây, đuôi (KHÔNG bọc quanh râu).
  const outlined = new P(W, H);
  for (let y = 0; y < H; y++) {
    for (let x = 0; x < W; x++) {
      const c = p.get(x, y);
      if (c) {
        outlined.set(x, y, c);
      } else if (
        p.get(x - 1, y) || p.get(x + 1, y) ||
        p.get(x, y - 1) || p.get(x, y + 1)
      ) {
        outlined.set(x, y, O);
      }
    }
  }

  // Vẽ 4 sợi râu cá trê sau khi viền thân: rộng đúng 1px, liền nét, cong mềm một chiều,
  // tách thoáng hoàn toàn nhau (không dính góc chéo), mọc từ mép miệng, không gấp khúc, không đốt.
  const drawWhisker = pts => {
    for (const [x, y] of pts) outlined.set(x, y, O);
  };
  // Râu trên 1 (dài hơn): mọc từ mép trên miệng, uốn cong mềm lướt ngược về sau phía trên đầu.
  drawWhisker([
    [4, 17], [3, 16], [3, 15], [3, 14], [4, 13], [5, 12], [6, 11], [7, 10],
    [8, 9], [9, 9], [10, 8], [11, 8], [12, 7], [13, 7], [14, 7], [15, 7], [16, 7],
  ]);
  // Râu trên 2 (ngắn hơn chút): mọc từ mép trên miệng, uốn cong mềm lướt ngược song song phía trên đầu.
  drawWhisker([
    [6, 15], [6, 14], [7, 13], [8, 12], [9, 11], [10, 11],
    [11, 10], [12, 10], [13, 10], [14, 10], [15, 10],
  ]);
  // Râu dưới 1: mọc từ mép dưới miệng, ngắn hơn râu trên, rủ cong mềm dưới cằm.
  drawWhisker([
    [4, 21], [4, 22], [5, 23], [6, 24], [7, 25], [8, 25],
  ]);
  // Râu dưới 2: mọc từ mép dưới miệng, ngắn hơn nữa, rủ cong mềm dưới cằm.
  drawWhisker([
    [7, 22], [8, 23], [9, 23], [10, 23],
  ]);

  // Căn giữa toàn bộ hình (gồm cả râu) trong khung 48 × 32.
  const b = outlined.box();
  const ox = Math.round((W - b.w) / 2) - b.x;
  const oy = Math.round((H - b.h) / 2) - b.y;
  const finalPic = new P(W, H);
  finalPic.put(outlined, ox, oy);
  return finalPic;
}

// =========================================================================
// 5. CÁ MÈ (ca_me): ĐẦU RẤT TO tròn trịa, mắt đặt THẤP, lưng xanh lam bạc, đuôi bật nhẹ.
// =========================================================================
function drawCaMe() {
  const p = makeCanvas();
  const spine = t => 17.0 - 2.0 * Math.sin(t * Math.PI) - 2.2 * Math.pow(t, 2);
  // Đầu phình to mượt từ mũi tròn, rồi thon nhanh về đuôi!
  const topR = t => t < 0.30 ? 1.8 + 8.0 * Math.sin((t / 0.30) * Math.PI * 0.5)
    : 9.8 - 7.8 * Math.pow((t - 0.30) / 0.70, 0.95);
  const botR = t => t < 0.32 ? 1.8 + 7.2 * Math.sin((t / 0.32) * Math.PI * 0.5)
    : 9.0 - 7.0 * Math.pow((t - 0.32) / 0.68, 1.0);

  // Đuôi chẻ vươn lên linh hoạt.
  fillPoly(p, [[35, 11], [45, 5], [42, 13], [45, 20], [35, 16]], (x, y) => y < 13 ? PAL.nuoc[3] : PAL.nuoc[1]);
  // Vây lưng ngắn lùi sau đỉnh đầu.
  fillPoly(p, [[22, 7], [27, 3], [31, 8]], (x, y) => y < 6 ? PAL.nuoc[3] : PAL.nuoc[1]);
  // Vây bụng và hậu môn.
  fillPoly(p, [[21, 22], [25, 27], [27, 22]], PAL.stone[4]);
  fillPoly(p, [[29, 20], [33, 24], [36, 17]], PAL.stone[3]);

  drawBody(p, {
    xStart: 4, xEnd: 37, spineY: spine, topR, botR,
    shade: (t, v) => {
      const isHead = t < 0.38;
      if (v < -0.62) return PAL.nuoc[0];
      if (v < -0.22) return isHead ? PAL.nuoc[2] : PAL.nuoc[1];
      if (v < 0.16) return isHead ? PAL.nuoc[4] : PAL.nuoc[3];
      if (v < 0.56) return PAL.nuoc[5];
      return PAL.vua[5];
    },
  });

  // Nắp mang cong rất lớn đặc trưng cá mè đầu to.
  plotLine(p, 16, 10, 18, 16, PAL.nuoc[0]);
  plotLine(p, 18, 16, 15, 23, PAL.nuoc[0]);
  plotLine(p, 17, 11, 19, 16, PAL.nuoc[5]);
  // Vây ngực dài dưới mang.
  fillPoly(p, [[15, 21], [22, 24], [20, 27], [14, 23]], (x, y) => y < 24 ? PAL.nuoc[4] : PAL.stone[2]);
  // Miệng khẽ mở.
  plotLine(p, 4, 16, 7, 17, PAL.nuoc[0]);
  // Mắt đặt THẤP và có viền trắng rõ (cách mép mũi đủ thoáng).
  drawEye(p, 10, 18, PAL.vua[5], true);
  return finish(p);
}

// =========================================================================
// 6. TÔM ĐỒNG (tom): dáng cong chữ C, vỏ đốt trong xanh-đào, râu cong thanh mảnh, đuôi quạt cam, chân nhỏ.
// =========================================================================
function drawTom() {
  const p = makeCanvas();

  // Một cặp râu dài thanh thoát uốn vồng qua trên lưng.
  for (let i = 0; i <= 38; i++) {
    const u = i / 38;
    const ax = 12 + u * 31;
    const ay = 12 - Math.sin(u * Math.PI * 0.85) * 9 - u * 1.5;
    p.set(Math.round(ax), Math.round(ay), u < 0.45 ? PAL.ngoi[4] : PAL.ngoi[3]);
  }
  // Râu ngắn thứ hai mảnh hơn vươn nhẹ lên trước.
  plotLine(p, 10, 11, 6, 7, PAL.ngoi[4]);
  plotLine(p, 6, 7, 4, 7, PAL.ngoi[5]);

  // Đầu ngực tôm có chủy nhọn sang trái.
  fillPoly(p, [[6, 14], [13, 10], [22, 10], [24, 16], [19, 20], [11, 19], [9, 15]], (x, y) => {
    if (y < 12) return PAL.nuocLua[2];
    if (y < 15) return x < 16 ? PAL.nuocLua[4] : PAL.ngoi[5];
    if (y < 18) return PAL.nuocLua[3];
    return PAL.nuocLua[1];
  });

  // Năm đốt bụng cong chữ C.
  const segs = [
    { cx: 25, cy: 13, rx: 4.0, ry: 4.5 },
    { cx: 30, cy: 15, rx: 3.8, ry: 4.2 },
    { cx: 34, cy: 18, rx: 3.4, ry: 3.8 },
    { cx: 36, cy: 22, rx: 3.0, ry: 3.2 },
    { cx: 33, cy: 25, rx: 2.6, ry: 2.4 },
  ];
  for (let s = 0; s < segs.length; s++) {
    const { cx, cy, rx, ry } = segs[s];
    for (let y = Math.floor(cy - ry); y <= Math.ceil(cy + ry); y++) {
      for (let x = Math.floor(cx - rx); x <= Math.ceil(cx + rx); x++) {
        const dx = (x - cx) / rx, dy = (y - cy) / ry;
        if (dx * dx + dy * dy > 1) continue;
        let col;
        if (dy < -0.45) col = PAL.vua[5];
        else if (dy < 0.05) col = PAL.nuocLua[4];
        else if (dy < 0.5) col = PAL.ngoi[5];
        else col = PAL.ngoi[3];
        if (dx < -0.68) col = PAL.ngoi[2];
        p.set(x, y, col);
      }
    }
  }

  // Đuôi tôm xòe quạt cam đỏ hướng vào trong.
  fillPoly(p, [[32, 25], [25, 29], [23, 27], [28, 24]], (x, y) => y < 27 ? PAL.ngoi[4] : PAL.ngoi[2]);
  fillPoly(p, [[32, 26], [29, 30], [27, 29], [30, 25]], PAL.ngoi[3]);

  // Chân bơi và càng mảnh dưới ngực (tách thưa để thoáng).
  plotLine(p, 13, 19, 8, 24, PAL.ngoi[4]);
  plotLine(p, 8, 24, 6, 23, PAL.ngoi[3]);
  plotLine(p, 17, 20, 14, 25, PAL.ngoi[3]);
  plotLine(p, 21, 19, 19, 24, PAL.ngoi[3]);

  // Mắt tôm đen nhô trên cuống, chấm sáng trắng rõ!
  p.rect(10, 11, 3, 3, PAL.eyeDark);
  p.set(10, 11, PAL.vua[5]);
  return finish(p);
}

// =========================================================================
// 7. CÁ QUẢ / LÓC (ca_qua): thân dài săn chắc đầu rắn uốn cong, ĐỐM ĐEN LỚN nổi rõ trên hông rêu xám, đuôi mái chèo.
// =========================================================================
function drawCaQua() {
  const p = makeCanvas();
  // Uốn cong mạnh kiểu đang quẫy!
  const spine = t => 18.5 - 3.6 * Math.sin(t * Math.PI * 1.15) - 1.5 * Math.pow(t, 2);
  const topR = t => t < 0.22 ? 1.5 + 3.0 * Math.sin((t / 0.22) * Math.PI * 0.5)
    : t < 0.78 ? 4.5 - 0.7 * ((t - 0.22) / 0.56)
    : 3.8 - 1.3 * ((t - 0.78) / 0.22);
  const botR = t => t < 0.22 ? 1.4 + 2.8 * Math.sin((t / 0.22) * Math.PI * 0.5)
    : t < 0.78 ? 4.2 - 0.6 * ((t - 0.22) / 0.56)
    : 3.6 - 1.2 * ((t - 0.78) / 0.22);

  // Đuôi mái chèo tròn lớn có sọc cong.
  fillPoly(p, [[38, 10], [45, 9], [46, 14], [45, 19], [38, 18]], (x, y) => {
    return (x === 41 || x === 44) ? PAL.laDong[0] : (y < 14 ? PAL.laDong[3] : PAL.laDong[2]);
  });

  // Vây lưng dài gần hết lưng và vây hậu môn dài.
  for (let x = 15; x <= 38; x++) {
    const t = (x - 4) / 36;
    const yt = Math.round(spine(t) - topR(t));
    p.rect(x, yt - 3, 1, 3, x % 3 === 0 ? PAL.laDong[1] : PAL.laDong[3]);
    if (x >= 23) {
      const yb = Math.round(spine(t) + botR(t));
      p.rect(x, yb + 1, 1, 3, x % 3 === 0 ? PAL.vua[1] : PAL.vua[3]);
    }
  }

  // Thân săn chắc với ĐỐM ĐEN LỚN tương phản rõ trên hông xanh xám sáng!
  const spots = [16, 21, 26, 31, 36];
  drawBody(p, {
    xStart: 4, xEnd: 40, spineY: spine, topR, botR,
    shade: (t, v, x, y) => {
      let inSpot = false;
      for (let i = 0; i < spots.length; i++) {
        const dx = x - spots[i];
        const sy = spine((spots[i] - 4) / 36) + (i % 2 === 0 ? -0.4 : 0.6);
        const dy = y - sy;
        if (dx * dx / 4.5 + dy * dy / 5.5 < 1) { inSpot = true; break; }
      }
      if (v < -0.62) return PAL.laDong[0];
      if (inSpot && v < 0.45) return PAL.laDong[0];
      if (v < -0.20) return PAL.laDong[3];
      if (v < 0.25) return PAL.laDong[4];
      if (v < 0.65) return PAL.vua[4];
      return PAL.vua[5];
    },
  });

  // Hàm săn mồi rộng dài, nắp mang rõ.
  plotLine(p, 4, 19, 10, 20, PAL.laDong[0]);
  plotLine(p, 13, 14, 14, 21, PAL.laDong[0]);
  fillPoly(p, [[14, 19], [19, 21], [17, 25], [13, 22]], PAL.vua[3]);
  drawEye(p, 8, 16, PAL.ngoi[4], false);
  return finish(p);
}

// =========================================================================
// 8. CÁ BỐNG (ca_bong): nhỏ nhắn đáng yêu, mắt lồi trên cao, HAI vây lưng tách rời, vây ngực quạt nan rõ.
// =========================================================================
function drawCaBong() {
  const p = makeCanvas();
  const spine = t => 19.0 - 3.2 * Math.sin(t * Math.PI) - 2.2 * Math.pow(t, 2);
  const topR = t => t < 0.26 ? 2.4 + 3.2 * Math.sin((t / 0.26) * Math.PI * 0.5)
    : 5.6 - 3.6 * Math.pow((t - 0.26) / 0.74, 0.9);
  const botR = t => t < 0.28 ? 2.0 + 2.8 * Math.sin((t / 0.28) * Math.PI * 0.5)
    : 4.8 - 2.9 * Math.pow((t - 0.28) / 0.72, 1.0);

  // Đuôi quạt tròn xòe vui mắt, có hai vạch cong nâu (không caro).
  fillPoly(p, [[34, 12], [42, 7], [44, 12], [42, 18], [34, 16]], (x, y) => {
    const arc = Math.abs(x - 38) <= 0.6 || Math.abs(x - 41) <= 0.6;
    if (arc && y % 2 === 0) return PAL.vach[1];
    return y < 13 ? PAL.vach[4] : PAL.vach[3];
  });

  // HAI vây lưng tách rời kinh điển của cá bống!
  fillPoly(p, [[15, 11], [18, 6], [22, 7], [22, 11]], (x, y) => y < 9 ? PAL.vach[4] : PAL.vach[1]);
  fillPoly(p, [[24, 10], [27, 6], [33, 8], [33, 12]], (x, y) => y < 9 ? PAL.vach[4] : PAL.vach[2]);
  fillPoly(p, [[24, 19], [28, 23], [33, 18]], PAL.vach[3]);

  // Thân cát vàng nâu có các khoang yên ngựa sẫm.
  drawBody(p, {
    xStart: 6, xEnd: 36, spineY: spine, topR, botR,
    shade: (t, v, x) => {
      const band = (x >= 15 && x <= 18) || (x >= 23 && x <= 26) || (x >= 30 && x <= 33);
      if (v < -0.55) return band ? PAL.go[0] : PAL.vach[0];
      if (v < -0.05) return band ? PAL.vach[1] : PAL.vach[3];
      if (v < 0.45) return band ? PAL.vach[2] : PAL.vach[4];
      return PAL.voi[5];
    },
  });

  // Vây ngực xòe rộng như cánh quạt có nan vây gọn.
  fillPoly(p, [[14, 18], [21, 21], [18, 27], [12, 24]], (x, y) => {
    const ray = (y - x === 6) || (y - x === 9);
    if (ray) return PAL.vach[1];
    return y < 23 ? PAL.vach[4] : PAL.vach[3];
  });
  p.set(6, 19, PAL.go[0]); p.set(7, 19, PAL.vach[0]);
  // Mắt lồi đặt cao trên đỉnh đầu!
  p.rect(9, 11, 4, 4, PAL.vach[3]);
  drawEye(p, 10, 12, PAL.voi[5], true);
  return finish(p);
}

// =========================================================================
// 9. LƯƠN (luon): thân trụ tròn bóng CUỘN CHỮ S mềm mại, lưng nâu đồng đốm mịn, bụng vàng nghệ sáng!
// =========================================================================
function drawLuon() {
  const p = makeCanvas();
  const samples = 200;
  for (let i = 0; i <= samples; i++) {
    const t = i / samples;
    const cx = 6 + t * 38;
    const cy = 16.5 - 8.5 * Math.sin(t * Math.PI * 2.15 - 0.25) * (1 - 0.14 * t);
    const rad = t < 0.08 ? 2.2 + (t / 0.08) * 1.5
      : t < 0.72 ? 3.7 - 0.5 * ((t - 0.08) / 0.64)
      : 3.2 * (1 - (t - 0.72) / 0.28) + 0.6;

    for (let dy = -Math.ceil(rad); dy <= Math.ceil(rad); dy++) {
      for (let dx = -Math.ceil(rad); dx <= Math.ceil(rad); dx++) {
        const d = Math.hypot(dx, dy);
        if (d > rad) continue;
        const x = Math.round(cx + dx), y = Math.round(cy + dy);
        const ny = dy / Math.max(1, rad);
        let col;
        if (ny < -0.58) col = PAL.treKho[0];
        else if (ny < -0.10) col = ((x * 5 + y * 3) % 9 === 0) ? PAL.treKho[0] : PAL.treKho[2];
        else if (ny < 0.28) col = PAL.treKho[3];
        else if (ny < 0.68) col = PAL.thoc[3];
        else col = PAL.thoc[5];
        p.set(x, y, col);
      }
    }
  }

  plotLine(p, 5, 20, 8, 20, PAL.treKho[0]);
  plotLine(p, 11, 15, 11, 19, PAL.treKho[0]);
  drawEye(p, 7, 17, PAL.thoc[5], false);
  return finish(p);
}

// =========================================================================
// 10. CÁ CHẠCH (ca_chach): thân mảnh thuôn dài lượn sóng, SỌC VẰN ĐẬM đều khắp thân, mõm nhọn râu ngắn gọn!
// =========================================================================
function drawCaChach() {
  const p = makeCanvas();
  const spine = t => 16.5 - 2.8 * Math.sin(t * Math.PI * 1.5);
  const topR = t => t < 0.14 ? 0.9 + 2.1 * (t / 0.14)
    : t < 0.80 ? 3.0 - 0.5 * ((t - 0.14) / 0.66)
    : 2.5 - 1.5 * ((t - 0.80) / 0.20);
  const botR = t => t < 0.14 ? 0.8 + 1.8 * (t / 0.14)
    : t < 0.80 ? 2.6 - 0.4 * ((t - 0.14) / 0.66)
    : 2.2 - 1.3 * ((t - 0.80) / 0.20);

  // Hàng gai lưng nhỏ và vây đuôi thuôn gọn.
  for (let x = 15; x <= 42; x++) {
    const t = (x - 5) / 38;
    const yt = Math.round(spine(t) - topR(t));
    if (x < 31 && x % 3 === 0) p.set(x, yt - 1, PAL.tranh[1]);
    if (x >= 31) p.rect(x, yt - 2, 1, 2, PAL.tranh[2]);
    if (x >= 32) {
      const yb = Math.round(spine(t) + botR(t));
      p.rect(x, yb + 1, 1, 2, PAL.tranh[2]);
    }
  }
  fillPoly(p, [[41, 16], [45, 17], [45, 19], [41, 20]], PAL.tranh[2]);

  // Thân mảnh vàng rơm có sọc vằn nâu đậm đều khắp thân.
  drawBody(p, {
    xStart: 6, xEnd: 43, spineY: spine, topR, botR,
    shade: (t, v, x) => {
      const stripe = t > 0.18 && t < 0.94 && ((x % 4) === 0 || (x % 4) === 1);
      if (v < -0.45) return stripe ? PAL.go[0] : PAL.tranh[1];
      if (v < 0.15) return stripe ? PAL.go[1] : PAL.tranh[4];
      if (v < 0.58) return stripe ? PAL.tranh[2] : PAL.tranh[5];
      return PAL.vua[5];
    },
  });

  // Hai sợi râu ngắn tách nét gọn gàng ở mõm nhọn!
  plotLine(p, 5, 16, 3, 15, PAL.tranh[4]);
  plotLine(p, 6, 19, 3, 21, PAL.tranh[3]);
  p.rect(13, 18, 3, 2, PAL.tranh[3]);
  drawEye(p, 9, 15, PAL.vua[5], false);
  return finish(p);
}

// =========================================================================
// 11. CÁ TRÔI (ca_troi): dáng thoi thon khỏe đang bật cong, lưng xanh ngọc mượt, hông bạc sáng, VÂY ĐỎ GẠCH!
// =========================================================================
function drawCaTroi() {
  const p = makeCanvas();
  const spine = t => 17.5 - 3.2 * Math.sin(t * Math.PI) - 1.4 * Math.pow(t, 2);
  const topR = t => t < 0.34 ? 1.5 + 5.7 * Math.sin((t / 0.34) * Math.PI * 0.5)
    : 7.2 - 5.2 * Math.pow((t - 0.34) / 0.66, 1.15);
  const botR = t => t < 0.34 ? 1.4 + 5.0 * Math.sin((t / 0.34) * Math.PI * 0.5)
    : 6.4 - 4.6 * Math.pow((t - 0.34) / 0.66, 1.15);

  // Đuôi chẻ lớn đỏ gạch đặc trưng cá trôi.
  fillPoly(p, [[35, 12], [45, 5], [42, 13], [45, 22], [35, 17]], (x, y) => {
    if (x > 41) return PAL.ngoi[1];
    return y < 14 ? PAL.ngoi[4] : PAL.ngoi[3];
  });

  // Vây lưng tam giác xanh ngọc.
  fillPoly(p, [[17, 9], [22, 3], [28, 6], [29, 10]], (x, y) => y < 6 ? PAL.rauDong[2] : PAL.rauDong[1]);
  // Vây bụng và hậu môn đỏ cam.
  fillPoly(p, [[19, 21], [23, 27], [26, 21]], (x, y) => y < 24 ? PAL.ngoi[4] : PAL.ngoi[2]);
  fillPoly(p, [[29, 19], [33, 24], [35, 18]], PAL.ngoi[3]);

  // Thân thoi thon gọn, mảng màu mượt rõ không chấm nhiễu.
  drawBody(p, {
    xStart: 5, xEnd: 37, spineY: spine, topR, botR,
    shade: (t, v) => {
      if (v < -0.64) return PAL.rauDong[0];
      if (v < -0.22) return t < 0.55 ? PAL.rauDong[2] : PAL.rauDong[1];
      if (v < 0.22) return t < 0.55 ? PAL.stone[5] : PAL.stone[4];
      if (v < 0.62) return PAL.stone[5];
      return PAL.vua[5];
    },
  });

  plotLine(p, 13, 13, 14, 20, PAL.rauDong[0]);
  plotLine(p, 14, 13, 15, 19, PAL.vua[5]);
  fillPoly(p, [[14, 19], [20, 22], [18, 26], [13, 22]], (x, y) => y < 23 ? PAL.ngoi[5] : PAL.ngoi[3]);
  p.set(5, 17, PAL.rauDong[0]);
  drawEye(p, 9, 15, PAL.ngoi[5], true);
  return finish(p);
}

// =========================================================================
// 12. CÁ NGÃO (ca_ngao): mình BẠC DẸT như lưỡi dao cong lên, MIỆNG HẾCH lên trời rõ rệt, đuôi én chẻ sâu!
// =========================================================================
function drawCaNgao() {
  const p = makeCanvas();
  const spine = t => 14.5 + 3.0 * Math.sin(t * Math.PI) - 2.5 * (1 - t);
  const topR = t => t < 0.18 ? 1.0 + 1.6 * (t / 0.18)
    : 2.6 - 1.3 * ((t - 0.18) / 0.82);
  const botR = t => t < 0.24 ? 1.5 + 5.0 * Math.sin((t / 0.24) * Math.PI * 0.5)
    : 6.5 - 5.0 * Math.pow((t - 0.24) / 0.76, 1.05);

  // Đuôi én chẻ rất sâu.
  fillPoly(p, [[35, 13], [46, 5], [41, 14], [46, 23], [35, 17]], (x, y) => {
    if (y < 12) return PAL.nuoc[4];
    if (y < 17) return PAL.nuoc[2];
    return PAL.nuoc[1];
  });

  // Vây lưng nhọn dựng thẳng.
  fillPoly(p, [[19, 12], [23, 5], [27, 13]], (x, y) => y < 9 ? PAL.nuoc[4] : PAL.nuoc[2]);
  // Vây hậu môn dài dọc bụng cong.
  fillPoly(p, [[21, 22], [35, 18], [33, 23], [22, 26]], (x, y) => y < 23 ? PAL.nuoc[4] : PAL.stone[3]);

  // Thân bạc ánh gương sáng nổi bật.
  drawBody(p, {
    xStart: 4, xEnd: 37, spineY: spine, topR, botR,
    shade: (t, v) => {
      const sheen = Math.abs(v - (-0.05 + 0.12 * Math.sin(t * Math.PI))) < 0.22;
      if (v < -0.58) return PAL.nuoc[1];
      if (v < -0.22) return PAL.nuoc[3];
      if (sheen) return PAL.vua[5];
      if (v < 0.42) return PAL.nuoc[5];
      if (v < 0.75) return PAL.stone[4];
      return PAL.stone[5];
    },
  });

  // Miệng hếch lên trời sắc nét!
  plotLine(p, 3, 10, 6, 14, PAL.nuoc[0]);
  plotLine(p, 3, 11, 5, 15, PAL.nuoc[4]);
  p.set(3, 10, PAL.vua[5]);
  plotLine(p, 11, 13, 13, 20, PAL.nuoc[1]);
  fillPoly(p, [[12, 19], [18, 22], [16, 24], [11, 21]], PAL.nuoc[4]);
  drawEye(p, 8, 13, PAL.vua[5], true);
  return finish(p);
}

// =========================================================================
// 13. CÁ CHIÊN (ca_chien): dáng hầm hố đầu rộng, DA SẦN VÀNG XÁM mảng loang rõ, râu tách gọn, đuôi có sợi dài!
// =========================================================================
function drawCaChien() {
  const p = makeCanvas();
  const spine = t => 17.5 - 2.4 * Math.sin(t * Math.PI * 1.1) + 0.5 * t;
  const topR = t => t < 0.28 ? 2.0 + 4.5 * Math.sin((t / 0.28) * Math.PI * 0.5)
    : 6.5 - 4.4 * Math.pow((t - 0.28) / 0.72, 1.0);
  const botR = t => t < 0.28 ? 1.8 + 3.8 * Math.sin((t / 0.28) * Math.PI * 0.5)
    : 5.6 - 3.6 * Math.pow((t - 0.28) / 0.72, 1.0);

  // Đuôi chẻ bất đối xứng, thùy trên kéo dài thành sợi, mảng xám-vàng rõ (không caro).
  fillPoly(p, [[34, 14], [43, 8], [46, 5], [41, 14], [40, 17], [43, 23], [34, 19]], (x, y) => {
    const band = (x === 37 || x === 38) || (x === 41 && y > 16);
    if (band) return PAL.stone[1];
    return y < 14 ? PAL.tranh[3] : PAL.stone[2];
  });

  // Vây lưng cao mạnh mẽ + vây mỡ sau lưng.
  fillPoly(p, [[15, 11], [19, 4], [24, 9], [23, 12]], (x, y) => y < 7 ? PAL.tranh[4] : (x < 20 ? PAL.tranh[2] : PAL.stone[1]));
  fillPoly(p, [[28, 12], [32, 9], [35, 13]], PAL.tranh[2]);
  fillPoly(p, [[27, 20], [31, 25], [34, 19]], PAL.stone[2]);

  // Thân chắc nịch, DA SẦN VÀNG XÁM bằng các mảng loang và cụm u sần 2×2 rõ nét!
  drawBody(p, {
    xStart: 5, xEnd: 36, spineY: spine, topR, botR,
    shade: (t, v, x, y) => {
      const saddle = (x >= 16 && x <= 21) || (x >= 27 && x <= 32);
      const bx = Math.floor(x / 2), by = Math.floor(y / 2);
      const ridge = ((bx * 3 + by * 5) % 4 === 0);
      if (v < -0.58) return saddle ? PAL.stone[0] : PAL.tranh[0];
      if (v < -0.05) {
        if (saddle) return ridge ? PAL.stone[2] : PAL.stone[1];
        return ridge ? PAL.tranh[4] : PAL.tranh[2];
      }
      if (v < 0.45) {
        if (saddle) return ridge ? PAL.tranh[3] : PAL.stone[2];
        return ridge ? PAL.tranh[5] : PAL.tranh[3];
      }
      return v < 0.78 ? PAL.vua[3] : PAL.vua[4];
    },
  });

  // Vây ngực lớn xòe rộng, nan vây gọn.
  fillPoly(p, [[12, 20], [20, 23], [17, 27], [10, 23]], (x, y) => {
    const band = (x === 14 || x === 17) && y >= 22;
    return band ? PAL.stone[1] : (y < 23 ? PAL.tranh[4] : PAL.tranh[3]);
  });
  // Râu dày chắc tách nét gọn gàng ở mép miệng bẹt.
  plotLine(p, 6, 19, 2, 22, PAL.tranh[3]);
  plotLine(p, 9, 21, 7, 25, PAL.tranh[2]);
  plotLine(p, 5, 18, 9, 19, PAL.stone[0]);
  drawEye(p, 10, 15, PAL.thoc[4], false);
  return finish(p);
}

const ALL = [
  ['ca_ro', drawCaRo],
  ['ca_diec', drawCaDiec],
  ['ca_chep', drawCaChep],
  ['ca_tre', drawCaTre],
  ['ca_me', drawCaMe],
  ['tom', drawTom],
  ['ca_qua', drawCaQua],
  ['ca_bong', drawCaBong],
  ['luon', drawLuon],
  ['ca_chach', drawCaChach],
  ['ca_troi', drawCaTroi],
  ['ca_ngao', drawCaNgao],
  ['ca_chien', drawCaChien],
];

const VALID_COLORS = new Set([O, PAL.eyeDark, PAL.crimson, ...Object.values(PAL).flat()]);

const pics = [];
for (const [id, fn] of ALL) {
  const pic = fn();
  if (pic.w !== W || pic.h !== H) throw new Error(`${id}: sai kích thước ${pic.w}x${pic.h}`);
  for (const col of pic.colors().keys()) {
    if (SPRING_FORBIDDEN.has(col)) throw new Error(`${id}: dính màu xuân sẽ bị đổi theo mùa: ${col}`);
    if (!VALID_COLORS.has(col)) throw new Error(`${id}: màu ngoài bảng: ${col}`);
  }
  for (let i = 3; i < pic.d.length; i += 4) {
    if (pic.d[i] !== 0 && pic.d[i] !== 255) throw new Error(`${id}: có điểm nửa trong suốt alpha=${pic.d[i]}`);
  }
  const dest = path.join(OUT_DIR, `khoe.${id}.png`);
  // ca_tre đã chỉnh tay đuôi, ca_ro lệch với mã: giữ nguyên hai tệp trong game/art.
  if (id !== 'ca_tre' && id !== 'ca_ro') pic.save(dest);
  const b = pic.box();
  console.log(`khoe.${id}.png: box=${b.w}x${b.h} at (${b.x},${b.y}), colors=${pic.colors().size}`);
  pics.push([id, pic]);
}

const previewIdx = process.argv.indexOf('--preview');
if (previewIdx >= 0 && process.argv[previewIdx + 1]) {
  const SCALE = 6, COLS = 4, ROWS = Math.ceil(pics.length / COLS), PAD = 16;
  const cw = W * SCALE + PAD, ch = H * SCALE + PAD;
  const sheet = new P(COLS * cw + PAD, ROWS * ch + PAD);
  sheet.rect(0, 0, sheet.w, sheet.h, '#9CBC50');
  pics.forEach(([, pic], i) => {
    const col = i % COLS, row = Math.floor(i / COLS);
    const x = PAD + col * cw, y = PAD + row * ch;
    sheet.rect(x - 2, y - 2, W * SCALE + 4, H * SCALE + 4, '#87AA46');
    sheet.rect(x, y, W * SCALE, H * SCALE, '#9CBC50');
    sheet.put(pic.scale(SCALE), x, y);
  });
  sheet.save(process.argv[previewIdx + 1]);
  console.log(`Saved 6x preview to ${process.argv[previewIdx + 1]}`);
}
