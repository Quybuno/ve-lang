// Tiện ích vẽ tre pixel art sắc nét cho Về Làng:
// - Thân tre mảnh gọn theo đường tâm sạch (không nhòe nét), đốt tre sắc rõ.
// - Chùm lá tre gồm từng lưỡi lá nhọn dài cong rủ, có khe hở giữa các đầu lá để bóng đen nhận ra ngay.
// - Mảng màu sạch, sáng từ trên trái, không chấm nhiễu, chuẩn bảng màu mục 4.
const Pic = require('../../tools/hinh/png.js');
const M = require('../../tools/hinh/mau.js');

const B = M.tre;       // Tre tươi: 0:#1C3F20 1:#2B5E28 2:#437F2F 3:#69A43A 4:#9CCB4B 5:#D5EC86
const K = M.treKho;    // Tre khô:  0:#4B3218 1:#77542A 2:#A67B3C 3:#CDA254 4:#E9C87C 5:#FAE7B0
const G = M.go;        // Gỗ:       0:#3A2217 1:#5D3922 2:#835330 3:#AB733F 4:#CF9756 5:#EDBF7D
const T = M.goToi;     // Gỗ tối:   0:#2E1A14 1:#47291B 2:#673E26 3:#885733 4:#AB7746 5:#CC9C64
const C = M.co;        // Cỏ xuân:  0:#4F7631 1:#6A903B 2:#87AA46 3:#9CBC50 4:#B4CE64 5:#D5E58C
const L = M.la;        // Tán lá:   0:#1C331C 1:#2B4C22 2:#3F6B28 3:#5C8D2F 4:#86B43B 5:#BEDB5E
const O = M.vien[0];   // Viền chuẩn: #2A1A12

// Tạo viền 1px 4 hướng quanh hình
function outline4(pic, color, { wrapX = false } = {}) {
  const out = new Pic(pic.w, pic.h).put(pic, 0, 0);
  const dirs = [[1, 0], [-1, 0], [0, 1], [0, -1]];
  for (let y = 0; y < pic.h; y++) {
    for (let x = 0; x < pic.w; x++) {
      if (pic.get(x, y)) continue;
      for (const [dx, dy] of dirs) {
        let nx = x + dx, ny = y + dy;
        if (wrapX) nx = (nx + pic.w) % pic.w;
        if (pic.get(nx, ny)) {
          out.set(x, y, color);
          break;
        }
      }
    }
  }
  return out;
}

// Bezier bậc 3
function cubic(pts, t) {
  const u = 1 - t;
  const x = u*u*u*pts[0][0] + 3*u*u*t*pts[1][0] + 3*u*t*t*pts[2][0] + t*t*t*pts[3][0];
  const y = u*u*u*pts[0][1] + 3*u*u*t*pts[1][1] + 3*u*t*t*pts[2][1] + t*t*t*pts[3][1];
  const dx = 3*u*u*(pts[1][0]-pts[0][0]) + 6*u*t*(pts[2][0]-pts[1][0]) + 3*t*t*(pts[3][0]-pts[2][0]);
  const dy = 3*u*u*(pts[1][1]-pts[0][1]) + 6*u*t*(pts[2][1]-pts[1][1]) + 3*t*t*(pts[3][1]-pts[2][1]);
  return { x, y, dx, dy };
}

// Tạo đường pixel tâm sạch (không trùng pixel liên tiếp, mỗi bước tăng đúng độ dài cung)
function traceCenterline(pts, steps = 320) {
  const out = [];
  let acc = 0;
  let prevF = cubic(pts, 0);
  let lastX = null, lastY = null;
  for (let i = 0; i <= steps; i++) {
    const t = i / steps;
    const p = cubic(pts, t);
    if (i > 0) acc += Math.hypot(p.x - prevF.x, p.y - prevF.y);
    prevF = p;
    const rx = Math.round(p.x), ry = Math.round(p.y);
    if (rx !== lastX || ry !== lastY) {
      out.push({ x: rx, y: ry, fx: p.x, fy: p.y, dx: p.dx, dy: p.dy, s: acc, t });
      lastX = rx; lastY = ry;
    }
  }
  return { pts: out, total: acc };
}

// Vẽ thân tre mảnh sắc nét:
// - widthMap(frac): trả về số nguyên 1, 2, hoặc 3 (mặc định 2px ở gốc -> 1px ở ngọn cong cần câu).
// - Đốt tre rõ ràng: 1px vòng tối ngang thân + 1px chấm sáng bên trái ngay trên đốt.
function drawCulm(target, bezPts, opts = {}) {
  const {
    ramp = B,
    outlineColor = null,
    wBase = 2,          // 2 hoặc 3 px ở gốc
    taperAt = 0.62,     // tỉ lệ chiều dài bắt đầu thu còn 1px
    thickBaseAt = 0.14, // nếu wBase=3, phần phình gốc chiếm bao nhiêu
    nodeStep = 6.2,
    nodeOffset = 3.5,
    sheathFrac = 0.16,  // phần bẹ tre màu nâu khô bọc sát gốc
    darkness = 0,       // 0 = tiền cảnh, 1 = lớp sau tối hơn 1 bậc
    wrapX = false,
  } = opts;

  const W = target.w, H = target.h;
  const layer = new Pic(W, H);
  const { pts, total } = traceCenterline(bezPts, 360);

  const put = (x, y, col) => {
    if (wrapX) x = ((x % W) + W) % W;
    if (x >= 0 && x < W && y >= 0 && y < H) layer.set(x, y, col);
  };

  // Chọn chính xác chỉ số các điểm đốt (tránh đốt bị lem thành 2 hàng)
  const nodeIndices = new Set();
  const hiIndices = new Set();
  let nextNodeS = nodeOffset;
  for (let i = 0; i < pts.length; i++) {
    if (pts[i].s >= nextNodeS && pts[i].s < total - 3) {
      nodeIndices.add(i);
      if (i + 1 < pts.length) hiIndices.add(i + 1);
      nextNodeS += nodeStep;
    }
  }

  for (let i = 0; i < pts.length; i++) {
    const pt = pts[i];
    const frac = pt.s / Math.max(1, total);
    let w = 1;
    if (wBase >= 3 && frac < thickBaseAt) w = 3;
    else if (wBase >= 2 && frac < taperAt) w = 2;
    else w = 1;

    const isNode = nodeIndices.has(i);
    const isHi = hiIndices.has(i);
    const isSheath = sheathFrac > 0 && frac < sheathFrac;

    // Xác định hướng mở rộng độ dày (vuông góc thân, nhưng bám trục X/Y để pixel gọn không răng cưa)
    const horizontal = Math.abs(pt.dx) > Math.abs(pt.dy) * 1.15;
    // Khi thân đi đứng -> mở rộng sang phải (+x); khi thân cong gần ngang -> mở rộng xuống dưới (+y)
    const sx = horizontal ? 0 : 1;
    const sy = horizontal ? 1 : 0;

    const cHi = ramp[Math.min(5, Math.max(1, 5 - darkness))];
    const cLight = ramp[Math.max(1, 4 - darkness)];
    const cMid = ramp[Math.max(1, 3 - darkness)];
    const cDark = ramp[Math.max(1, 2 - darkness)];
    const cNode = ramp[Math.max(0, 1 - darkness)];

    if (w === 1) {
      const col = isNode ? cDark : (isHi ? cHi : (frac > 0.85 ? cMid : cLight));
      put(pt.x, pt.y, col);
    } else if (w === 2) {
      if (isSheath && !isNode) {
        put(pt.x, pt.y, K[Math.max(1, 3 - darkness)]);
        put(pt.x + sx, pt.y + sy, K[Math.max(1, 2 - darkness)]);
      } else if (isNode) {
        put(pt.x, pt.y, cDark);
        put(pt.x + sx, pt.y + sy, cNode);
      } else if (isHi) {
        put(pt.x, pt.y, cHi);
        put(pt.x + sx, pt.y + sy, cMid);
      } else {
        put(pt.x, pt.y, cLight);
        put(pt.x + sx, pt.y + sy, cMid);
      }
    } else {
      // w === 3 (gốc tre già chắc khỏe)
      if (isSheath && !isNode) {
        put(pt.x - sx, pt.y - sy, K[Math.max(1, 4 - darkness)]);
        put(pt.x, pt.y, K[Math.max(1, 3 - darkness)]);
        put(pt.x + sx, pt.y + sy, K[Math.max(1, 1 - darkness)]);
      } else if (isNode) {
        put(pt.x - sx, pt.y - sy, cDark);
        put(pt.x, pt.y, cNode);
        put(pt.x + sx, pt.y + sy, cNode);
      } else if (isHi) {
        put(pt.x - sx, pt.y - sy, cHi);
        put(pt.x, pt.y, cLight);
        put(pt.x + sx, pt.y + sy, cDark);
      } else {
        put(pt.x - sx, pt.y - sy, cLight);
        put(pt.x, pt.y, cMid);
        put(pt.x + sx, pt.y + sy, cDark);
      }
    }
  }

  // Viền 1px quanh thân
  const outlined = outline4(layer, outlineColor || ramp[0], { wrapX });
  target.put(outlined, 0, 0);
  return { pts, total };
}

// Vẽ cành mảnh 1px không viền nặng
function drawTwig(target, x0, y0, x1, y1, col = B[0], { wrapX = false } = {}) {
  const n = Math.max(Math.abs(x1 - x0), Math.abs(y1 - y0), 1);
  for (let i = 0; i <= n; i++) {
    const t = i / n;
    let x = Math.round(x0 + (x1 - x0) * t);
    const y = Math.round(y0 + (y1 - y0) * t);
    if (wrapX) x = ((x % target.w) + target.w) % target.w;
    target.set(x, y, col);
  }
}

// Vẽ MỘT lưỡi lá tre nhọn dài sắc nét (dạng mũi mác mảnh cong rủ, vuốt nhọn 1px ở đầu).
// Không phình béo tròn — đúng dáng lá tre mảnh mai.
function drawBlade(layer, x0, y0, len, angDeg, droop, belly, tone, ramp = B, { wrapX = false, brightTop = true } = {}) {
  const rad = angDeg * Math.PI / 180;
  const dx = Math.cos(rad) * len;
  const dy = Math.sin(rad) * len;
  const steps = Math.max(12, Math.ceil(len * 4));
  const W = layer.w, H = layer.h;

  const put = (px, py, col) => {
    let x = Math.round(px), y = Math.round(py);
    if (wrapX) x = ((x % W) + W) % W;
    if (x >= 0 && x < W && y >= 0 && y < H) layer.set(x, y, col);
  };

  for (let i = 0; i <= steps; i++) {
    const t = i / steps;
    const cx = x0 + dx * t;
    const cy = y0 + dy * t + droop * t * t;
    // Lá tre rộng nhất ở t ~ 0.28..0.42 rồi vuốt nhọn dần về 1px ở t > 0.62
    const wide = belly && t > 0.14 && t < 0.56;
    let col = ramp[tone];
    if (t > 0.72) {
      col = ramp[Math.max(1, tone - 1)];
    } else if (brightTop && t < 0.42 && tone >= 3) {
      col = ramp[Math.min(5, tone + 1)];
    }
    put(cx, cy, col);

    if (wide) {
      // Mở rộng đúng 1px về phía dưới-phải (hoặc vuông góc hướng lá) để lá có thân mảnh 2px ở bụng
      const tdx = dx;
      const tdy = dy + 2 * droop * t;
      const horiz = Math.abs(tdx) >= Math.abs(tdy);
      const bx = horiz ? 0 : 1;
      const by = horiz ? 1 : 0;
      put(cx + bx, cy + by, ramp[Math.max(1, tone - 1)]);
    }
  }
}

// Vẽ một chùm lá tre thưa-rõ (3 đến 5 lưỡi lá nhọn xòe quạt rủ xuống, CÓ KHE HỞ GIỮA CÁC ĐẦU LÁ!)
function drawLeafFan(target, cx, cy, blades, opts = {}) {
  const { ramp = B, outlineColor = null, wrapX = false } = opts;
  const layer = new Pic(target.w, target.h);
  // Vẽ lá tối trước, lá sáng sau
  const sorted = [...blades].sort((a, b) => a.tone - b.tone);
  for (const bl of sorted) {
    drawBlade(
      layer,
      cx + (bl.ox || 0),
      cy + (bl.oy || 0),
      bl.len,
      bl.ang,
      bl.droop ?? 2.0,
      bl.belly ?? true,
      bl.tone,
      ramp,
      { wrapX, brightTop: bl.brightTop ?? true }
    );
  }
  const outlined = outline4(layer, outlineColor || ramp[0], { wrapX });
  target.put(outlined, 0, 0);
}

// Các kiểu chùm lá tre đặc trưng (đều có đầu lá nhọn tách rời, KHÔNG tạo cục tròn!)
// style: 'rightArch' (rủ mạnh sang phải), 'leftArch' (rủ sang trái), 'droopDown' (rủ thõng xuống), 'crown' (xòe chóp nhỏ), 'drySmall' (chùm lá khô ít)
function bambooFan(style, scale = 1.0, shade = 0) {
  const s = scale;
  const hi = Math.max(2, 4 - shade);
  const mid = Math.max(1, 3 - shade);
  const lo = Math.max(1, 2 - shade);

  if (style === 'rightArch') {
    // 4-5 lưỡi lá dài rủ mạnh sang phải-dưới, góc giãn rộng để có khe hở giữa đầu lá
    return [
      { ox: 0, oy: 1, len: 6.5 * s, ang: 95, droop: 0.6 * s, belly: false, tone: lo, brightTop: false },
      { ox: 1, oy: 1, len: 8.5 * s, ang: 58, droop: 1.8 * s, belly: true, tone: mid, brightTop: false },
      { ox: 1, oy: 0, len: 9.5 * s, ang: 25, droop: 3.4 * s, belly: true, tone: mid, brightTop: true },
      { ox: 0, oy: -1, len: 8.2 * s, ang: -8, droop: 3.2 * s, belly: true, tone: hi, brightTop: true },
      { ox: -1, oy: -1, len: 5.5 * s, ang: -38, droop: 2.0 * s, belly: false, tone: hi, brightTop: true },
    ];
  }
  if (style === 'leftArch') {
    return [
      { ox: 0, oy: 1, len: 6.5 * s, ang: 86, droop: 0.6 * s, belly: false, tone: lo, brightTop: false },
      { ox: -1, oy: 1, len: 8.5 * s, ang: 122, droop: 1.8 * s, belly: true, tone: mid, brightTop: false },
      { ox: -1, oy: 0, len: 9.5 * s, ang: 155, droop: 3.4 * s, belly: true, tone: hi, brightTop: true },
      { ox: 0, oy: -1, len: 8.0 * s, ang: 188, droop: 3.2 * s, belly: true, tone: hi, brightTop: true },
      { ox: 1, oy: -1, len: 5.2 * s, ang: 218, droop: 2.0 * s, belly: false, tone: hi, brightTop: true },
    ];
  }
  if (style === 'droopDown') {
    // Chùm lá rủ thõng ở đầu ngọn cong cần câu
    return [
      { ox: -1, oy: 0, len: 7.5 * s, ang: 118, droop: 1.4 * s, belly: true, tone: mid, brightTop: false },
      { ox: 0, oy: 1, len: 8.2 * s, ang: 88, droop: 0.5 * s, belly: true, tone: lo, brightTop: false },
      { ox: 1, oy: 0, len: 8.5 * s, ang: 56, droop: 2.0 * s, belly: true, tone: mid, brightTop: true },
      { ox: 0, oy: -1, len: 7.0 * s, ang: 22, droop: 3.2 * s, belly: false, tone: hi, brightTop: true },
    ];
  }
  if (style === 'crown') {
    // Chùm lá đỉnh vươn mảnh 2 bên, tạo dáng nhọn mở
    return [
      { ox: -1, oy: 1, len: 7.5 * s, ang: 145, droop: 2.6 * s, belly: true, tone: hi, brightTop: true },
      { ox: 1, oy: 1, len: 8.2 * s, ang: 35, droop: 2.8 * s, belly: true, tone: mid, brightTop: true },
      { ox: -1, oy: 0, len: 6.5 * s, ang: 195, droop: 2.4 * s, belly: false, tone: hi, brightTop: true },
      { ox: 1, oy: 0, len: 7.0 * s, ang: -15, droop: 2.8 * s, belly: true, tone: hi, brightTop: true },
      { ox: 0, oy: 1, len: 5.5 * s, ang: 92, droop: 0.5 * s, belly: false, tone: lo, brightTop: false },
    ];
  }
  // 'sparseRight' hoặc 'sparseLeft' cho bụi non / cành phụ
  if (style === 'sparseLeft') {
    return [
      { ox: 0, oy: 0, len: 7.2 * s, ang: 148, droop: 2.2 * s, belly: true, tone: hi, brightTop: true },
      { ox: -1, oy: 1, len: 6.0 * s, ang: 112, droop: 1.2 * s, belly: false, tone: mid, brightTop: false },
      { ox: 0, oy: -1, len: 5.8 * s, ang: 185, droop: 2.4 * s, belly: false, tone: hi, brightTop: true },
    ];
  }
  return [
    { ox: 0, oy: 0, len: 7.2 * s, ang: 32, droop: 2.2 * s, belly: true, tone: mid, brightTop: true },
    { ox: 1, oy: 1, len: 6.0 * s, ang: 68, droop: 1.2 * s, belly: false, tone: lo, brightTop: false },
    { ox: 0, oy: -1, len: 5.8 * s, ang: -5, droop: 2.4 * s, belly: false, tone: hi, brightTop: true },
  ];
}

// Vẽ búp măng tre hình nón thuôn nhọn mượt mà, có bẹ vằn hình chữ V (không bị khấc ở cổ!)
function drawShoot(target, cx, baseY, height = 9, lean = 0, outlineCol = O, maxHalfOverride = null) {
  const layer = new Pic(target.w, target.h);
  const maxHalf = maxHalfOverride ?? Math.max(1.4, height * 0.20);
  for (let i = 0; i < height; i++) {
    const y = baseY - i;
    const t = i / Math.max(1, height - 1);
    // Thuôn tuyến tính đều từ gốc đến đỉnh nhọn 1px (t=1 => half=0)
    const half = maxHalf * (1 - t);
    const mid = cx + lean * t;
    const x0 = Math.round(mid - half);
    const x1 = Math.round(mid + half);
    for (let x = x0; x <= x1; x++) {
      const u = x1 === x0 ? 0.25 : (x - x0) / (x1 - x0);
      let col;
      if (t >= 0.72) {
        // Mũi măng non xanh sáng
        col = t >= 0.88 ? B[5] : B[4];
      } else if ((i === 2 && u > 0.25 && u < 0.85) || (i === 5 && u > 0.15 && u < 0.75)) {
        // Mép bẹ măng chồng chéo
        col = K[1];
      } else if (u < 0.35) {
        col = K[4];
      } else if (u < 0.75) {
        col = K[3];
      } else {
        col = K[2];
      }
      layer.set(x, y, col);
    }
  }
  target.put(outline4(layer, outlineCol), 0, 0);
}

// Vẽ cụm gốc rễ tre sần tự nhiên (từng múi gốc + rễ bò nhỏ bám đất, KHÔNG thành khối chữ nhật!)
function drawGnarledBase(target, nodes, outlineCol = O) {
  // nodes: mảng các { x, y, rx, ry, col } tạo dáng gốc tre nhấp nhô tự nhiên
  const layer = new Pic(target.w, target.h);
  for (const nd of nodes) {
    for (let y = Math.floor(nd.y - nd.ry); y <= Math.ceil(nd.y + nd.ry); y++) {
      for (let x = Math.floor(nd.x - nd.rx); x <= Math.ceil(nd.x + nd.rx); x++) {
        const u = (x - nd.x) / nd.rx;
        const v = (y - nd.y) / nd.ry;
        if (u * u + v * v <= 1.0 && y <= nd.maxY) {
          let col;
          if (u + v * 0.7 < -0.35) col = K[3];
          else if (u < 0.15) col = G[3];
          else if (u < 0.55) col = G[2];
          else col = G[1];
          layer.set(x, y, col);
        }
      }
    }
  }
  target.put(outline4(layer, outlineCol), 0, 0);
}

// Vẽ bóng đổ tiếp đất màu cỏ đậm (không viền)
function drawGroundShadow(target, cx, cy, rx, ry, color = C[2]) {
  for (let y = Math.floor(cy - ry - 1); y <= Math.ceil(cy + ry + 1); y++) {
    for (let x = Math.floor(cx - rx - 1); x <= Math.ceil(cx + rx + 1); x++) {
      const u = (x + 0.5 - cx) / rx;
      const v = (y + 0.5 - cy) / ry;
      if (u * u + v * v <= 1.0) {
        target.set(x, y, color);
      }
    }
  }
}

// Vẽ lá khô rụng quanh gốc (1 chiếc mảnh 3px sạch)
function drawFallenLeaf(target, x, y, dir = 1, bright = true) {
  target.set(x, y, bright ? K[4] : K[3]);
  target.set(x + dir, y, bright ? K[3] : K[2]);
  target.set(x + dir * 2, y + 1, K[1]);
}

// ============================================================================
// BỘ VẼ NGỌN TRE THẬT (vót thon cần câu 1px + cành nhỏ so le + lá nhọn 3..6px)
// ============================================================================

// Lấy điểm theo tỉ lệ chiều dài cung frac (0..1) trên đường tâm đã truy vết
function sampleCulm(culmRes, frac) {
  const { pts, total } = culmRes;
  if (!pts.length) return { x: 0, y: 0, fx: 0, fy: 0, dx: 0, dy: -1, s: 0, t: 0 };
  const targetS = Math.max(0, Math.min(1, frac)) * total;
  let best = pts[pts.length - 1];
  for (let i = 0; i < pts.length; i++) {
    if (pts[i].s >= targetS) {
      best = pts[i];
      break;
    }
  }
  return best;
}

// Vẽ thân tre vót thon dần 5 nấc mượt mà:
//   gốc 3px (+viền) -> thân dưới 2px (+viền) -> thân giữa 1px (+viền)
//   -> ngọn trên 2px (1px sáng + 1px tối) -> đầu cần câu 1px mảnh cong rủ!
function drawBambooCulm(target, bezPts, opts = {}) {
  const {
    ramp = B,
    outlineColor = null,
    wBase = 2,
    thickBaseAt = 0.14,
    taper2At = 0.44,    // thu từ 2px lõi xuống 1px lõi (có viền)
    taper1At = 0.70,    // thu từ 1px lõi+viền xuống ngọn mảnh 2px (1px thân + 1px tối)
    whipAt = 0.84,      // thu xuống đầu cần câu đúng 1px!
    nodeStep = 6.2,
    nodeOffset = 3.5,
    sheathFrac = 0.15,
    darkness = 0,
    wrapX = false,
  } = opts;

  const W = target.w, H = target.h;
  const thickLayer = new Pic(W, H);   // phần thân có viền 4 hướng
  const slimLayer = new Pic(W, H);    // phần ngọn thon 2px -> 1px không bị phình viền
  const { pts, total } = traceCenterline(bezPts, 420);
  const outCol = outlineColor || ramp[0];

  const put = (layer, x, y, col) => {
    if (wrapX) x = ((x % W) + W) % W;
    if (x >= 0 && x < W && y >= 0 && y < H) layer.set(x, y, col);
  };

  const nodeIndices = new Set();
  const hiIndices = new Set();
  let nextNodeS = nodeOffset;
  for (let i = 0; i < pts.length; i++) {
    if (pts[i].s >= nextNodeS && pts[i].s < total * 0.82) {
      nodeIndices.add(i);
      if (i + 1 < pts.length) hiIndices.add(i + 1);
      nextNodeS += nodeStep;
    }
  }

  const cHi = ramp[Math.min(5, Math.max(1, 5 - darkness))];
  const cLight = ramp[Math.max(1, 4 - darkness)];
  const cMid = ramp[Math.max(1, 3 - darkness)];
  const cDark = ramp[Math.max(1, 2 - darkness)];
  const cNode = ramp[Math.max(0, 1 - darkness)];

  for (let i = 0; i < pts.length; i++) {
    const pt = pts[i];
    const frac = pt.s / Math.max(1, total);
    const isNode = nodeIndices.has(i);
    const isHi = hiIndices.has(i);
    const isSheath = sheathFrac > 0 && frac < sheathFrac;
    const horizontal = Math.abs(pt.dx) > Math.abs(pt.dy) * 1.15;
    const sx = horizontal ? 0 : 1;
    const sy = horizontal ? 1 : 0;

    if (frac >= whipAt) {
      // Đầu cần câu đúng 1px cong rủ mềm mại
      const col = frac > 0.92 ? outCol : (darkness > 0 ? outCol : cNode);
      put(slimLayer, pt.x, pt.y, col);
    } else if (frac >= taper1At) {
      // Đoạn vót thon 2px: mặt trên-trái sáng nhẹ, cạnh dưới-phải là màu viền tối
      const litCol = isNode ? cNode : (darkness > 0 ? cDark : cMid);
      put(slimLayer, pt.x, pt.y, litCol);
      put(slimLayer, pt.x + sx, pt.y + sy, outCol);
    } else if (wBase >= 3 && frac < thickBaseAt) {
      if (isSheath && !isNode) {
        put(thickLayer, pt.x - sx, pt.y - sy, K[Math.max(1, 4 - darkness)]);
        put(thickLayer, pt.x, pt.y, K[Math.max(1, 3 - darkness)]);
        put(thickLayer, pt.x + sx, pt.y + sy, K[Math.max(1, 1 - darkness)]);
      } else if (isNode) {
        put(thickLayer, pt.x - sx, pt.y - sy, cDark);
        put(thickLayer, pt.x, pt.y, cNode);
        put(thickLayer, pt.x + sx, pt.y + sy, cNode);
      } else if (isHi) {
        put(thickLayer, pt.x - sx, pt.y - sy, cHi);
        put(thickLayer, pt.x, pt.y, cLight);
        put(thickLayer, pt.x + sx, pt.y + sy, cDark);
      } else {
        put(thickLayer, pt.x - sx, pt.y - sy, cLight);
        put(thickLayer, pt.x, pt.y, cMid);
        put(thickLayer, pt.x + sx, pt.y + sy, cDark);
      }
    } else if (wBase >= 2 && frac < taper2At) {
      if (isSheath && !isNode) {
        put(thickLayer, pt.x, pt.y, K[Math.max(1, 3 - darkness)]);
        put(thickLayer, pt.x + sx, pt.y + sy, K[Math.max(1, 2 - darkness)]);
      } else if (isNode) {
        put(thickLayer, pt.x, pt.y, cDark);
        put(thickLayer, pt.x + sx, pt.y + sy, cNode);
      } else if (isHi) {
        put(thickLayer, pt.x, pt.y, cHi);
        put(thickLayer, pt.x + sx, pt.y + sy, cMid);
      } else {
        put(thickLayer, pt.x, pt.y, cLight);
        put(thickLayer, pt.x + sx, pt.y + sy, cMid);
      }
    } else {
      // Thân giữa mảnh 1px lõi (+ viền 1px)
      const col = isNode ? cNode : (isHi ? cHi : cLight);
      put(thickLayer, pt.x, pt.y, col);
    }
  }

  const outlined = outline4(thickLayer, outCol, { wrapX });
  // Vẽ phần thân dày có viền trước, rồi nối phần ngọn thon 2px -> 1px lên sạch sẽ
  target.put(outlined, 0, 0);
  target.put(slimLayer, 0, 0);
  return { pts, total, pointAt: (f) => sampleCulm({ pts, total }, f) };
}

// Vẽ cành tre nhỏ 1px cong nhẹ mọc từ đốt thân, trả về danh sách điểm dọc cành
function drawCurvedTwig(target, x0, y0, len, angDeg, droop = 1.2, col = B[0]) {
  const rad = angDeg * Math.PI / 180;
  const dx = Math.cos(rad) * len;
  const dy = Math.sin(rad) * len;
  const steps = Math.max(10, Math.ceil(len * 4));
  const pts = [];
  let lastX = null, lastY = null;
  for (let i = 0; i <= steps; i++) {
    const t = i / steps;
    const fx = x0 + dx * t;
    const fy = y0 + dy * t + droop * t * t;
    const x = Math.round(fx), y = Math.round(fy);
    if (x !== lastX || y !== lastY) {
      if (x >= 0 && x < target.w && y >= 0 && y < target.h) target.set(x, y, col);
      pts.push({ x, y, t });
      lastX = x; lastY = y;
    }
  }
  return {
    pts,
    pointAt: (f) => {
      const idx = Math.max(0, Math.min(pts.length - 1, Math.round(f * (pts.length - 1))));
      return pts[idx] || { x: Math.round(x0), y: Math.round(y0), t: f };
    },
  };
}

// Vẽ MỘT lá tre nhỏ nhọn dài 3..6px cong rủ xuống:
// - Lõi mảnh đúng 1px dài (len - 1.5)px để sau khi viền 1px B[0] lá vẫn thon gọn (~2.5px) và vuốt nhọn 1px ở mũi!
// - Mũi lá dài 1..2px bằng màu viền B[0]/B[1] vươn ra tạo đầu nhọn thật sự, không bị tù tròn.
// - Nếu slim=true: lá mảnh 1px thuần (dùng cho lá xa/lá đầu ngọn rất nhỏ 3..4px, giúp hở nền thoáng).
function drawSmallLeaf(target, x0, y0, len, angDeg, droop = 1.2, opts = {}) {
  const {
    ramp = B,
    outlineColor = null,
    tone = 3,          // 1..4 (3 là chính, 4 cho lá đón sáng trên-trái, 2 cho tầng giữa, 1 cho bóng sâu)
    slim = false,      // true = lá siêu mảnh 1px không phình viền
    tipLen = 1.3,      // phần đầu mũi nhọn 1px ở chóp lá
  } = opts;

  const outCol = outlineColor || ramp[0];
  const rad = angDeg * Math.PI / 180;
  const dx = Math.cos(rad) * len;
  const dy = Math.sin(rad) * len;
  const steps = Math.max(12, Math.ceil(len * 5));

  const trace = [];
  let lx = null, ly = null;
  for (let i = 0; i <= steps; i++) {
    const t = i / steps;
    const rx = Math.round(x0 + dx * t);
    const ry = Math.round(y0 + dy * t + droop * t * t);
    if (rx !== lx || ry !== ly) {
      trace.push({ x: rx, y: ry, t });
      lx = rx; ly = ry;
    }
  }
  if (trace.length === 0) return;

  if (slim) {
    // Lá mảnh 1px (hoặc 1px thân + 1px bóng ở giữa cho lá >=4px): giữ cực gọn và nhọn
    const n = trace.length;
    for (let i = 0; i < n; i++) {
      const pt = trace[i];
      let col;
      if (i === n - 1) col = outCol;
      else if (i === 0) col = ramp[Math.max(1, tone - 1)];
      else col = ramp[Math.min(3, tone)]; // tối đa bậc 3 nếu đứng trần trên cỏ #9CBC50
      target.set(pt.x, pt.y, col);
    }
    return;
  }

  // Lá tiêu chuẩn 3..6px: lõi mảnh 1px được viền B[0] 4 hướng, cộng mũi nhọn 1px kéo dài
  const core = new Pic(target.w, target.h);
  const tipCutoff = Math.max(0.45, 1 - tipLen / Math.max(2, len));
  const n = trace.length;
  for (let i = 0; i < n; i++) {
    const pt = trace[i];
    if (pt.t <= tipCutoff && i < n - 1) {
      const col = (i <= 1 && tone >= 3)
        ? ramp[Math.min(4, tone + (tone === 3 ? 0 : 0))]
        : (pt.t > tipCutoff * 0.65 ? ramp[Math.max(1, tone - 1)] : ramp[tone]);
      core.set(pt.x, pt.y, col);
    }
  }
  const outlined = outline4(core, outCol);
  // Nối mũi lá nhọn 1px bằng outCol (không viền phồng thêm)
  for (let i = 0; i < n; i++) {
    const pt = trace[i];
    if (pt.t > tipCutoff || i === n - 1) {
      outlined.set(pt.x, pt.y, outCol);
    }
  }
  // Nối 1px cuống vào cành nếu điểm đầu chưa có
  outlined.set(trace[0].x, trace[0].y, trace.length > 2 ? ramp[Math.max(1, tone - 1)] : outCol);
  target.put(outlined, 0, 0);
}

// Vẽ một cụm lá nhỏ mọc SO LE dọc theo một cành hoặc đoạn thân tre (KHÔNG xòe tỏa từ 1 điểm!)
// Mỗi mục trong specs: { x, y, len, ang, droop, tone, slim }
// Tối ưu vẽ: vẽ lõi tất cả lá cùng nhóm theo thứ tự tối -> sáng, có viền sạch không đè bẹp mũi nhọn.
function drawBambooSprig(target, leaves, opts = {}) {
  const { ramp = B, outlineColor = null } = opts;
  const sorted = [...leaves].sort((a, b) => (a.tone ?? 2) - (b.tone ?? 2));
  for (const lf of sorted) {
    drawSmallLeaf(target, lf.x, lf.y, lf.len, lf.ang, lf.droop ?? 1.2, {
      ramp,
      outlineColor,
      tone: lf.tone ?? 3,
      slim: lf.slim ?? false,
      tipLen: lf.tipLen ?? 1.3,
    });
  }
}

// Vẽ một chùm lá tre nhỏ (2..3 lá nhọn 3..6px mọc SO LE dọc cành nhỏ):
// Vẽ lõi xanh các lá chung một lớp trước rồi mới viền ngoài 1px B[0] và vút mũi nhọn 1px,
// nhờ vậy mảng xanh sạch rõ như luy_tre.png (không bị viền đen chen giữa làm rối mắt/mạng nhện),
// mà vẫn giữ từng mũi lá nhọn mảnh tách rời và hở nền giữa các nhánh!
function drawCleanSprig(target, leaves, opts = {}) {
  const { ramp = B, outlineColor = null, twig = null } = opts;
  const outCol = outlineColor || ramp[0];
  const core = new Pic(target.w, target.h);
  const tips = [];

  // Vẽ cành nhỏ (nếu có) trực tiếp lên target trước để nối vào thân sạch
  if (twig) {
    drawCurvedTwig(target, twig.x0, twig.y0, twig.len, twig.ang, twig.droop ?? 1.2, twig.col || outCol);
  }

  // Sắp lá tối trước, sáng sau để lá sáng đón nắng trên-trái nổi lên
  const sorted = [...leaves].sort((a, b) => (a.tone ?? 2) - (b.tone ?? 2));
  for (const lf of sorted) {
    const len = lf.len;
    const rad = lf.ang * Math.PI / 180;
    const dx = Math.cos(rad) * len;
    const dy = Math.sin(rad) * len;
    const droop = lf.droop ?? 1.2;
    const tone = lf.tone ?? 3;
    const steps = Math.max(12, Math.ceil(len * 5));

    const trace = [];
    let lx = null, ly = null;
    for (let i = 0; i <= steps; i++) {
      const t = i / steps;
      const rx = Math.round(lf.x + dx * t);
      const ry = Math.round(lf.y + dy * t + droop * t * t);
      if (rx !== lx || ry !== ly) {
        trace.push({ x: rx, y: ry, t });
        lx = rx; ly = ry;
      }
    }
    if (!trace.length) continue;

    const n = trace.length;
    if (lf.slim) {
      // Lá siêu mảnh 1px ở đầu ngọn/lớp xa: ghi thẳng vào tips (không viền phồng)
      for (let i = 0; i < n; i++) {
        const col = i === n - 1 ? outCol : (i === 0 ? ramp[Math.max(1, tone - 1)] : ramp[Math.min(2, tone)]);
        tips.push({ x: trace[i].x, y: trace[i].y, col });
      }
      continue;
    }

    // Lõi lá sạch: dài (n - 1) px, có thể mở thêm 1px bụng ở giữa cho lá chính (wide=true) để mảng xanh rõ nét
    const coreEnd = Math.max(1, n - 1);
    const horiz = Math.abs(dx) >= Math.abs(dy + droop);
    const bx = horiz ? 0 : 1;
    const by = horiz ? 1 : 0;

    for (let i = 0; i < coreEnd; i++) {
      const pt = trace[i];
      const frac = i / Math.max(1, coreEnd - 1);
      let col;
      if (frac < 0.35 && tone >= 3 && lf.hi !== false) {
        col = ramp[Math.min(4, tone + (tone === 3 ? 1 : 0))];
      } else if (frac > 0.72) {
        col = ramp[Math.max(1, tone - 1)];
      } else {
        col = ramp[tone];
      }
      core.set(pt.x, pt.y, col);

      // Bụng lá rất mảnh (chỉ 1..2 px giữa nếu lf.full=true, vẫn giữ mũi nhọn 1px)
      if (lf.full && n >= 5 && i >= 1 && i <= Math.floor(coreEnd * 0.55)) {
        core.set(pt.x + bx, pt.y + by, ramp[Math.max(1, tone - 1)]);
      }
    }
    // Mũi lá nhọn 1px vượt ra ngoài lõi
    const last = trace[n - 1];
    tips.push({ x: last.x, y: last.y, col: outCol });
    if (n >= 5 && lf.sharpTip) {
      const prev = trace[n - 2];
      // Đảm bảo mũi lá nối liền mạch vào lõi
      tips.push({ x: prev.x, y: prev.y, col: ramp[Math.max(1, tone - 1)] });
    }
  }

  const outlined = outline4(core, outCol);
  for (const tp of tips) {
    if (!core.get(tp.x, tp.y)) {
      outlined.set(tp.x, tp.y, tp.col);
    }
  }
  target.put(outlined, 0, 0);
}

module.exports = {
  Pic, M, B, K, G, T, C, L, O,
  outline4, cubic, traceCenterline,
  drawCulm, drawTwig, drawBlade, drawLeafFan, bambooFan,
  drawShoot, drawGnarledBase, drawGroundShadow, drawFallenLeaf,
  sampleCulm, drawBambooCulm, drawCurvedTwig, drawSmallLeaf, drawBambooSprig, drawCleanSprig,
};
