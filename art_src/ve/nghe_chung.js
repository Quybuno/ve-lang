// Tiện ích chung để vẽ hình làm việc (<id>.lam.png) và mang hàng (<id>.ganh.png)
// Chỉ dùng màu trong (<id>.png ∪ <id>.di.png) cộng dải đất, gỗ, gỗ tối, tre tươi, tre khô, mái tranh/rơm (mục 4.2 ART_UI_SPEC.md).
const fs = require('fs');
const path = require('path');
const P = require('../../tools/hinh/png.js');
const M = require('../../tools/hinh/mau.js');

const ROOT = path.resolve(__dirname, '../..');
const ART = path.join(ROOT, 'game/art');
const SOAT = path.join(ROOT, 'art_src/soat');
const O = M.vien[0]; // '#2A1A12'
const GRASS = '#9CBC50';
const FW = 24, FH = 32;
const DIRS4 = [[1, 0], [-1, 0], [0, 1], [0, -1]];

const EXTRA_PALETTE = [
  ...M.dat,
  ...M.go,
  ...M.goToi,
  ...M.tre,
  ...M.treKho,
  ...M.tranh,
  O,
];

function loadChar(id) {
  const still = P.load(path.join(ART, id + '.png'));
  const walk = P.load(path.join(ART, id + '.di.png'));
  const allowed = new Set(EXTRA_PALETTE);
  for (const c of still.colors().keys()) allowed.add(c);
  for (const c of walk.colors().keys()) allowed.add(c);
  // Tìm hàng cao nhất của đầu/nón trong .di.png ở mỗi hàng để giữ trần cho .ganh
  const minY = [0, 1, 2, 3].map(r => {
    let m = FH;
    for (let k = 0; k < 8; k++) {
      const b = walk.crop(k * FW, r * FH, FW, FH).box();
      if (b.y < m) m = b.y;
    }
    return m;
  });
  return { id, still, walk, allowed, minY };
}

function getFrame(sheet, col, row) {
  return sheet.crop(col * FW, row * FH, FW, FH);
}

// Vẽ đoạn thẳng pixel (Bresenham)
function line(p, x0, y0, x1, y1, c) {
  x0 = Math.round(x0); y0 = Math.round(y0);
  x1 = Math.round(x1); y1 = Math.round(y1);
  let dx = Math.abs(x1 - x0), sx = x0 < x1 ? 1 : -1;
  let dy = -Math.abs(y1 - y0), sy = y0 < y1 ? 1 : -1;
  let err = dx + dy;
  while (true) {
    p.set(x0, y0, c);
    if (x0 === x1 && y0 === y1) break;
    const e2 = 2 * err;
    if (e2 >= dy) { err += dy; x0 += sx; }
    if (e2 <= dx) { err += dx; y0 += sy; }
  }
  return p;
}

// Vẽ hình elip đặc
function ellipse(p, cx, cy, rx, ry, c) {
  for (let y = Math.floor(cy - ry); y <= Math.ceil(cy + ry); y++) {
    for (let x = Math.floor(cx - rx); x <= Math.ceil(cx + rx); x++) {
      const nx = (x - cx) / (rx + 0.25);
      const ny = (y - cy) / (ry + 0.25);
      if (nx * nx + ny * ny <= 1) p.set(x, y, c);
    }
  }
  return p;
}

// Vẽ mảng hình chữ nhật bo góc nhẹ (bỏ 4 góc nếu w>=3 && h>=3)
function roundRect(p, x, y, w, h, c) {
  for (let j = 0; j < h; j++) {
    for (let i = 0; i < w; i++) {
      const corner = (i === 0 || i === w - 1) && (j === 0 || j === h - 1);
      if (w >= 3 && h >= 3 && corner) continue;
      p.set(x + i, y + j, c);
    }
  }
  return p;
}

// Vẽ một lớp kèm viền 1px #2A1A12 quanh lớp đó (không vẽ đè viền lên lớp hiện có nếu over=false)
function layOutlined(dst, layer, dx = 0, dy = 0, over = () => true) {
  const shifted = new P(dst.w, dst.h);
  shifted.put(layer, dx, dy);
  for (let y = 0; y < dst.h; y++) {
    for (let x = 0; x < dst.w; x++) {
      if (!shifted.get(x, y)) {
        const adj = DIRS4.some(([a, b]) => shifted.get(x + a, y + b));
        if (adj && over(x, y)) dst.set(x, y, O);
      }
    }
  }
  dst.put(shifted, 0, 0);
  return dst;
}

// Đặt lớp không thêm viền ngoài (ví dụ lớp đã có viền sẵn)
function blit(dst, src, dx = 0, dy = 0) {
  dst.put(src, dx, dy);
  return dst;
}

// Đảm bảo mọi điểm màu không phải viền ở rìa ngoài đều có viền #2A1A12 4-lân cận
function sealOutline(f) {
  const copy = f.crop(0, 0, f.w, f.h);
  for (let y = 0; y < f.h; y++) {
    for (let x = 0; x < f.w; x++) {
      if (!copy.get(x, y)) {
        const touchesColor = DIRS4.some(([a, b]) => {
          const c = copy.get(x + a, y + b);
          return c && c !== O;
        });
        if (touchesColor) f.set(x, y, O);
      }
    }
  }
  return f;
}

// Cắt đầu từ hình đứng (từ y=0 tới y=neckY inclusive), giữ nguyên 100% mặt/tóc/nón
function extractHead(stillFrame, neckY) {
  const h = new P(FW, FH);
  for (let y = 0; y <= neckY; y++) {
    for (let x = 0; x < FW; x++) {
      const c = stillFrame.get(x, y);
      if (c) h.set(x, y, c);
    }
  }
  return h;
}

// Cắt phần thân (không lấy cánh tay ở ngoài vùng [xMin..xMax]) từ hình đứng hoặc hình đi
function extractTorso(frame, y0, y1, xMin, xMax) {
  const t = new P(FW, FH);
  for (let y = y0; y <= y1; y++) {
    for (let x = xMin; x <= xMax; x++) {
      const c = frame.get(x, y);
      if (c) t.set(x, y, c);
    }
  }
  return t;
}

// Xóa hai cánh tay đứng/vung khỏi một khung hình đi (cho .ganh.png) để vẽ lại tay cầm đồ
// Vùng xóa xác định bởi hàm pred(x, y, color)
function clearRegion(frame, pred) {
  const out = frame.crop(0, 0, FW, FH);
  for (let y = 0; y < FH; y++) {
    for (let x = 0; x < FW; x++) {
      const c = out.get(x, y);
      if (c && pred(x, y, c)) out.set(x, y, null);
    }
  }
  // Xóa các điểm viền mồ côi không còn chạm pixel màu nào
  const snap = out.crop(0, 0, FW, FH);
  for (let y = 0; y < FH; y++) {
    for (let x = 0; x < FW; x++) {
      if (snap.get(x, y) === O) {
        const hasColor = DIRS4.some(([a, b]) => {
          const nc = snap.get(x + a, y + b);
          return nc && nc !== O;
        });
        if (!hasColor) out.set(x, y, null);
      }
    }
  }
  return out;
}

// Vẽ cánh tay nối hai điểm (x0,y0) -> (x1,y1) với tay áo + bàn tay ở cuối
function drawArm(layer, x0, y0, x1, y1, sleeveDark, sleeveLight, handDark, handLight, thick = true) {
  const dx = x1 - x0, dy = y1 - y0;
  const steps = Math.max(Math.abs(dx), Math.abs(dy), 1);
  for (let i = 0; i <= steps; i++) {
    const t = i / steps;
    const x = Math.round(x0 + dx * t);
    const y = Math.round(y0 + dy * t);
    const isHand = i >= steps - 1;
    if (isHand) {
      layer.set(x, y, handLight);
      if (thick) layer.set(x, y + 1, handDark);
    } else {
      layer.set(x, y, sleeveLight);
      if (thick) {
        if (Math.abs(dx) >= Math.abs(dy)) layer.set(x, y + 1, sleeveDark);
        else layer.set(x + 1, y, sleeveDark);
      }
    }
  }
  return layer;
}

// Vẽ bàn chân/chân đứng chắc (cho tư thế .lam)
function drawLegBlock(layer, x0, y0, x1, y1, pantDark, pantLight, shoeDark, shoeLight, w = 3) {
  const steps = Math.max(Math.abs(x1 - x0), Math.abs(y1 - y0), 1);
  for (let i = 0; i <= steps; i++) {
    const t = i / steps;
    const cx = Math.round(x0 + (x1 - x0) * t);
    const cy = Math.round(y0 + (y1 - y0) * t);
    const isShoe = i >= steps - 1;
    for (let ox = 0; ox < w; ox++) {
      const c = isShoe ? (ox === 0 ? shoeLight : shoeDark) : (ox === 0 ? pantLight : pantDark);
      layer.set(cx + ox, cy, c);
    }
  }
  return layer;
}

// Đếm số pixel màu bị hở viền (chạm trong suốt) trong 1 khung 24×32
function countOpenColor(frame) {
  let n = 0;
  for (let y = 0; y < FH; y++) {
    for (let x = 0; x < FW; x++) {
      const c = frame.get(x, y);
      if (!c || c === O) continue;
      if (DIRS4.some(([a, b]) => !frame.get(x + a, y + b))) n++;
    }
  }
  return n;
}

// Kiểm tra và xuất ảnh + ảnh soát x6 (kèm hình đứng gốc + bản tô đen silhouette)
function saveAndInspect(charInfo, kind, sheet, roundTag = 'r1') {
  const expectedW = kind === 'lam' ? 48 : 192;
  const expectedH = 128;
  const cols = expectedW / FW;
  const errors = [];

  if (sheet.w !== expectedW || sheet.h !== expectedH) {
    errors.push(`Sai kích thước: ${sheet.w}x${sheet.h}, cần ${expectedW}x${expectedH}`);
  }
  // Kiểm tra alpha chỉ 0 hoặc 255
  for (let i = 3; i < sheet.d.length; i += 4) {
    if (sheet.d[i] !== 0 && sheet.d[i] !== 255) {
      errors.push(`Alpha nửa trong suốt: ${sheet.d[i]}`);
      break;
    }
  }
  // Kiểm tra bảng màu
  const badColors = [];
  for (const c of sheet.colors().keys()) {
    if (!charInfo.allowed.has(c)) badColors.push(c);
  }
  if (badColors.length) errors.push(`Màu ngoài bảng: ${badColors.join(' ')}`);

  // Kiểm tra từng khung
  for (let r = 0; r < 4; r++) {
    for (let k = 0; k < cols; k++) {
      const f = getFrame(sheet, k, r);
      const b = f.box();
      if (b.w <= 0) errors.push(`Khung (${k},${r}) trống`);
      if (kind === 'ganh' && b.y < charInfo.minY[r]) {
        errors.push(`Khung (${k},${r}) cao hơn nón/tóc: y=${b.y} < minY=${charInfo.minY[r]}`);
      }
      if (b.y + b.h - 1 < 30) {
        errors.push(`Khung (${k},${r}) chân không chạm đáy: botY=${b.y + b.h - 1}`);
      }
      const open = countOpenColor(f);
      if (open > 0) {
        errors.push(`Khung (${k},${r}) hở viền ${open} px`);
      }
    }
  }

  // Ghi tệp chính vào game/art/
  const outPath = path.join(ART, `${charInfo.id}.${kind}.png`);
  sheet.save(outPath);

  // Tạo ảnh soát phóng x6 trên nền cỏ #9CBC50:
  // Hàng trên: [hình đứng gốc 1 cột] + [toàn bộ các cột của sheet]
  // Hàng dưới (riêng cho .lam, hoặc cột 0,2,4,6 cho .ganh): bản tô đen silhouette để soát dáng!
  fs.mkdirSync(SOAT, { recursive: true });
  const Z = 6;
  const pad = 2; // 2px khoảng cách giữa khối
  const silCols = kind === 'lam' ? 2 : 4; // cho .ganh lấy khung 0, 2, 4, 6 để tô đen
  const totalCols = 1 + cols + 1 + silCols; // [ref] [sheet...] [gap] [silhouettes...]
  const W = totalCols * FW;
  const H = 4 * FH;
  const preview = new P(W * Z, H * Z).rect(0, 0, W * Z, H * Z, GRASS);

  const drawScaled = (src, gx, gy, silhouette = false) => {
    for (let y = 0; y < FH; y++) {
      for (let x = 0; x < FW; x++) {
        const c = src.get(x, y);
        if (c) preview.rect((gx + x) * Z, (gy + y) * Z, Z, Z, silhouette ? O : c);
      }
    }
  };

  // Kẻ vạch mờ phân khung ở mức 1px thực (6px phóng) chỉ dùng cỏ tối hơn nhẹ để dễ nhìn tràn khung
  for (let r = 0; r < 4; r++) {
    // Reference standing frame
    drawScaled(getFrame(charInfo.still, 0, r), 0, r * FH, false);
    // Sheet frames
    for (let k = 0; k < cols; k++) {
      drawScaled(getFrame(sheet, k, r), (1 + k) * FW, r * FH, false);
    }
    // Silhouette frames
    for (let s = 0; s < silCols; s++) {
      const k = kind === 'lam' ? s : s * 2;
      drawScaled(getFrame(sheet, k, r), (1 + cols + 1 + s) * FW, r * FH, true);
    }
  }

  const soatPath = path.join(SOAT, `${charInfo.id}.${kind}.${roundTag}.png`);
  preview.save(soatPath);

  console.log(`[${charInfo.id}.${kind} ${roundTag}] saved -> ${path.relative(ROOT, outPath)} | preview -> ${path.relative(ROOT, soatPath)}`);
  if (errors.length) {
    console.log('  ISSUES (' + errors.length + '):');
    for (const e of errors.slice(0, 12)) console.log('   - ' + e);
    if (errors.length > 12) console.log(`   ... +${errors.length - 12} more`);
  } else {
    console.log('  CHECKS: ALL OK (size, alpha, palette, height, ground, outline)');
  }
  return errors;
}

module.exports = {
  P, M, O, FW, FH, DIRS4, ROOT, ART, SOAT,
  loadChar, getFrame, line, ellipse, roundRect,
  layOutlined, blit, sealOutline, extractHead, extractTorso,
  clearRegion, drawArm, drawLegBlock, saveAndInspect,
};
