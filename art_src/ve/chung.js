// Tiện ích chung cho đợt vẽ hình nghề (.lam.png, .ganh.png)
const fs = require('fs');
const path = require('path');
const P = require('../../tools/hinh/png.js');
const M = require('../../tools/hinh/mau.js');

const ROOT = path.join(__dirname, '../..');
const ART = path.join(ROOT, 'game/art');
const SOAT = path.join(ROOT, 'art_src/soat');
const O = M.vien[0]; // '#2A1A12'
const FW = 24, FH = 32;
const DIRS = [[1, 0], [-1, 0], [0, 1], [0, -1]];

// Dải màu bổ sung cho đạo cụ theo mục 4.2: gỗ, tre, đất, rơm
const PROP_COLORS = [
  O,
  ...M.go, ...M.goToi,
  ...M.tre, ...M.treKho,
  ...M.dat,
  ...M.tranh,
];

function loadArt(name) {
  return P.load(path.join(ART, name + '.png'));
}

function saveArt(pic, name) {
  pic.save(path.join(ART, name + '.png'));
}

function getFrame(sheet, col, row) {
  return sheet.crop(col * FW, row * FH, FW, FH);
}

function putFrame(sheet, frame, col, row) {
  sheet.put(frame, col * FW, row * FH);
}

function near4(p, x, y) {
  for (const [dx, dy] of DIRS) {
    if (p.get(x + dx, y + dy)) return true;
  }
  return false;
}

function near4Color(p, x, y) {
  for (const [dx, dy] of DIRS) {
    const c = p.get(x + dx, y + dy);
    if (c && c !== O) return true;
  }
  return false;
}

// Thêm viền 1 px #2A1A12 quanh toàn bộ hình (chỉ ở chỗ trống)
function addOutline(p, xMin = 0, yMin = 0, xMax = FW - 1, yMax = FH - 1) {
  const src = p.crop(0, 0, p.w, p.h);
  for (let y = yMin; y <= yMax; y++) {
    for (let x = xMin; x <= xMax; x++) {
      if (!src.get(x, y) && near4Color(src, x, y)) {
        p.set(x, y, O);
      }
    }
  }
  return p;
}

// Đặt một lớp kèm viền 1 px #2A1A12 quanh lớp đó, chỉ vẽ viền ở nơi over(x,y) đúng
function lay(dst, layer, over = () => true) {
  for (let y = 0; y < layer.h; y++) {
    for (let x = 0; x < layer.w; x++) {
      if (!layer.get(x, y) && near4(layer, x, y) && over(x, y)) {
        dst.set(x, y, O);
      }
    }
  }
  dst.put(layer, 0, 0);
  return dst;
}

// Đặt lớp không thêm viền
function putShift(dst, src, dx, dy) {
  for (let y = 0; y < src.h; y++) {
    for (let x = 0; x < src.w; x++) {
      const c = src.get(x, y);
      if (c) dst.set(x + dx, y + dy, c);
    }
  }
  return dst;
}

function line(p, x0, y0, x1, y1, c) {
  x0 = Math.round(x0); y0 = Math.round(y0);
  x1 = Math.round(x1); y1 = Math.round(y1);
  const dx = Math.abs(x1 - x0), dy = Math.abs(y1 - y0);
  const sx = x0 < x1 ? 1 : -1, sy = y0 < y1 ? 1 : -1;
  let err = dx - dy;
  while (true) {
    p.set(x0, y0, c);
    if (x0 === x1 && y0 === y1) break;
    const e2 = 2 * err;
    if (e2 > -dy) { err -= dy; x0 += sx; }
    if (e2 < dx) { err += dx; y0 += sy; }
  }
  return p;
}

function ellipse(p, cx, cy, rx, ry, colorFn) {
  const x0 = Math.floor(cx - rx - 1), x1 = Math.ceil(cx + rx + 1);
  const y0 = Math.floor(cy - ry - 1), y1 = Math.ceil(cy + ry + 1);
  for (let y = y0; y <= y1; y++) {
    for (let x = x0; x <= x1; x++) {
      const nx = (x - cx) / rx, ny = (y - cy) / ry;
      if (nx * nx + ny * ny <= 1.0) {
        const c = typeof colorFn === 'function' ? colorFn(x, y, nx, ny) : colorFn;
        if (c) p.set(x, y, c);
      }
    }
  }
  return p;
}

function clearRect(p, x, y, w, h) {
  for (let j = y; j < y + h; j++)
    for (let i = x; i < x + w; i++)
      p.set(i, j, null);
  return p;
}

// Xóa màu trong danh sách ở vùng chọn (hữu ích khi bỏ tay vung cũ trong .di.png)
function clearIf(p, x0, y0, x1, y1, pred) {
  for (let y = y0; y <= y1; y++) {
    for (let x = x0; x <= x1; x++) {
      const c = p.get(x, y);
      if (c && pred(c, x, y)) p.set(x, y, null);
    }
  }
  return p;
}

// Bỏ điểm viền mồ côi (không kề điểm màu nào)
function cleanOrphanOutline(p) {
  const src = p.crop(0, 0, p.w, p.h);
  for (let y = 0; y < p.h; y++) {
    for (let x = 0; x < p.w; x++) {
      if (src.get(x, y) === O) {
        let hasColor = false;
        for (let dy = -1; dy <= 1; dy++) {
          for (let dx = -1; dx <= 1; dx++) {
            if (!dx && !dy) continue;
            const c = src.get(x + dx, y + dy);
            if (c && c !== O) hasColor = true;
          }
        }
        if (!hasColor) p.set(x, y, null);
      }
    }
  }
  return p;
}

// Vẽ ảnh soát x6 trên nền cỏ #9CBC50 kèm hình đứng chuẩn và bóng đen tô đặc
function renderReview(id, kind, tag = '') {
  fs.mkdirSync(SOAT, { recursive: true });
  const still = loadArt(id);
  const sheet = loadArt(`${id}.${kind}`);
  const Z = 6;
  const cols = sheet.w / FW;
  const gap = 4; // px trước khi phóng
  // Cột 0: hình đứng mẫu; tiếp theo: toàn bộ khung sheet; cuối cùng: bóng đen của khung 0 (và khung 1 nếu lam, hoặc khung 2 nếu ganh)
  const silCols = kind === 'lam' ? [0, 1] : [0, 2];
  const totalPxW = FW + gap + sheet.w + gap + silCols.length * FW;
  const totalPxH = FH * 4;
  const out = new P(totalPxW * Z, totalPxH * Z).rect(0, 0, totalPxW * Z, totalPxH * Z, '#9CBC50');

  const blit = (src, pxX, pxY, silhouette = false) => {
    for (let y = 0; y < src.h; y++) {
      for (let x = 0; x < src.w; x++) {
        const c = src.get(x, y);
        if (c) out.rect((pxX + x) * Z, (pxY + y) * Z, Z, Z, silhouette ? O : c);
      }
    }
  };

  for (let r = 0; r < 4; r++) {
    // Hình mẫu bên trái
    blit(getFrame(still, 0, r), 0, r * FH, false);
    // Đường phân cách nhẹ
    out.rect((FW + 1) * Z, r * FH * Z, 2, FH * Z, '#87AA46');
    // Tờ hình chính
    for (let c = 0; c < cols; c++) {
      blit(getFrame(sheet, c, r), FW + gap + c * FW, r * FH, false);
    }
    // Bóng đen soát dáng
    out.rect((FW + gap + sheet.w + 1) * Z, r * FH * Z, 2, FH * Z, '#87AA46');
    silCols.forEach((sc, idx) => {
      blit(getFrame(sheet, sc, r), FW + gap + sheet.w + gap + idx * FW, r * FH, true);
    });
  }
  const fname = `${id}.${kind}${tag ? '.' + tag : ''}.png`;
  const full = path.join(SOAT, fname);
  out.save(full);
  return full;
}

// Kiểm tra tự động kích thước, bảng màu, alpha, chạm đáy, hở viền, giới hạn đỉnh đầu
function validate(id, kind, extraColors = [], opts = {}) {
  const still = loadArt(id);
  const walk = loadArt(`${id}.di`);
  const sheet = loadArt(`${id}.${kind}`);
  const expW = kind === 'lam' ? 48 : 192;
  const expH = 128;
  const issues = [];

  if (sheet.w !== expW || sheet.h !== expH) {
    issues.push(`Sai kích thước: ${sheet.w}x${sheet.h}, cần ${expW}x${expH}`);
  }

  const allowed = new Set([
    ...still.colors().keys(),
    ...walk.colors().keys(),
    ...PROP_COLORS,
    ...extraColors,
  ]);

  // Kiểm tra alpha 0 hoặc 255
  let badAlpha = 0;
  for (let i = 3; i < sheet.d.length; i += 4) {
    if (sheet.d[i] !== 0 && sheet.d[i] !== 255) badAlpha++;
  }
  if (badAlpha) issues.push(`Có ${badAlpha} điểm nửa trong suốt`);

  // Kiểm tra bảng màu
  const badColors = [...sheet.colors().keys()].filter(c => !allowed.has(c));
  if (badColors.length) issues.push(`Màu ngoài bảng cho phép: ${badColors.join(', ')}`);

  // Soát từng khung 24x32
  const cols = sheet.w / FW;
  for (let r = 0; r < 4; r++) {
    const stillBox = getFrame(still, 0, r).box();
    for (let c = 0; c < cols; c++) {
      const f = getFrame(sheet, c, r);
      const b = f.box();
      if (b.y + b.h < 31) issues.push(`Hàng ${r} cột ${c}: chân không chạm đáy (bot=${b.y + b.h - 1})`);
      if (opts.noHigherThanHead && b.y < stillBox.y - (opts.headTol ?? 1)) {
        issues.push(`Hàng ${r} cột ${c}: cao hơn đỉnh đầu (${b.y} < ${stillBox.y})`);
      }
      // Hở viền (điểm màu không phải O chạm nền trong suốt ở 4 hướng trong khung)
      let openPx = 0;
      for (let y = 0; y < FH; y++) {
        for (let x = 0; x < FW; x++) {
          const px = f.get(x, y);
          if (px && px !== O) {
            for (const [dx, dy] of DIRS) {
              const nx = x + dx, ny = y + dy;
              if (nx >= 0 && nx < FW && ny >= 0 && ny < FH && !f.get(nx, ny)) {
                openPx++;
                break;
              }
            }
          }
        }
      }
      if (openPx > (opts.maxOpen ?? 4)) {
        issues.push(`Hàng ${r} cột ${c}: hở viền ${openPx} điểm`);
      }
    }
  }
  return issues;
}

module.exports = {
  P, M, O, FW, FH, DIRS, PROP_COLORS,
  loadArt, saveArt, getFrame, putFrame,
  near4, near4Color, addOutline, lay, putShift,
  line, ellipse, clearRect, clearIf, cleanOrphanOutline,
  renderReview, validate,
};
