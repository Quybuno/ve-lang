// Thư viện dùng chung để vẽ hình nghề (.lam.png 48x128 và .ganh.png 192x128)
// cho Về Làng theo đúng docs/ART_UI_SPEC.md và art_src/de_bai/agy_nghe.md.
const fs = require('fs');
const path = require('path');
const P = require('../../tools/hinh/png.js');
const M = require('../../tools/hinh/mau.js');

const ROOT = path.resolve(__dirname, '../..');
const ART_DIR = path.join(ROOT, 'game/art');
const SOAT_DIR = path.join(ROOT, 'art_src/soat');

const O = '#2A1A12';
const FW = 24, FH = 32;
const DIRS4 = [[1, 0], [-1, 0], [0, 1], [0, -1]];

// Dải màu được phép dùng thêm theo art_src/de_bai/agy_nghe.md (mục 4.2: gỗ, tre, đất, rơm).
const EXTRA_PALETTE = new Set([
  O,
  ...M.go,
  ...M.goToi,
  ...M.tre,
  ...M.treKho,
  ...M.dat,
  ...M.vach,
  ...M.tranh,
]);

const SKIN = ['#8A4A30', '#C67C52', '#EBAC7C', '#FFD3A6'];
const BOB8 = [0, 1, 0, -1, 0, 1, 0, -1];

function loadChar(id) {
  const still = P.load(path.join(ART_DIR, id + '.png'));
  const walk = P.load(path.join(ART_DIR, id + '.di.png'));
  const allowed = new Set([...EXTRA_PALETTE, ...still.colors().keys(), ...walk.colors().keys()]);
  return { id, still, walk, allowed };
}

function cropFrame(sheet, col, row) {
  return sheet.crop(col * FW, row * FH, FW, FH);
}

// Vẽ một lớp pixel mới kèm viền 1px #2A1A12 xung quanh những ô trống (hoặc thỏa over).
function lay(dst, layer, over = () => true) {
  for (let y = 0; y < dst.h; y++) {
    for (let x = 0; x < dst.w; x++) {
      if (!layer.get(x, y) && DIRS4.some(([a, b]) => {
        const c = layer.get(x + a, y + b);
        return c && c !== O;
      }) && over(x, y)) {
        dst.set(x, y, O);
      }
    }
  }
  dst.put(layer, 0, 0);
  return dst;
}

// Vẽ lớp pixel rồi vá viền ngoài #2A1A12 ở những điểm tiếp xúc nền trong suốt.
function sealOutline(p) {
  const snap = p.crop(0, 0, p.w, p.h);
  for (let y = 0; y < p.h; y++) {
    for (let x = 0; x < p.w; x++) {
      if (!snap.get(x, y) && DIRS4.some(([a, b]) => {
        const c = snap.get(x + a, y + b);
        return c && c !== O;
      })) {
        p.set(x, y, O);
      }
    }
  }
  return p;
}

// Vẽ đoạn thẳng Bresenham với bề dày r (1 hoặc 2).
function line(p, x0, y0, x1, y1, c, thick = 1) {
  x0 = Math.round(x0); y0 = Math.round(y0);
  x1 = Math.round(x1); y1 = Math.round(y1);
  let dx = Math.abs(x1 - x0), sx = x0 < x1 ? 1 : -1;
  let dy = -Math.abs(y1 - y0), sy = y0 < y1 ? 1 : -1;
  let err = dx + dy;
  while (true) {
    p.set(x0, y0, c);
    if (thick >= 2) {
      p.set(x0 + 1, y0, c);
      p.set(x0, y0 + 1, c);
    }
    if (x0 === x1 && y0 === y1) break;
    const e2 = 2 * err;
    if (e2 >= dy) { err += dy; x0 += sx; }
    if (e2 <= dx) { err += dx; y0 += sy; }
  }
  return p;
}

// Hình chữ nhật bo hoặc đặc.
function box(p, x, y, w, h, c) {
  return p.rect(Math.round(x), Math.round(y), Math.round(w), Math.round(h), c);
}

// Hình elip đặc tâm (cx, cy), bán kính (rx, ry).
function ellipse(p, cx, cy, rx, ry, c) {
  for (let y = Math.floor(cy - ry); y <= Math.ceil(cy + ry); y++) {
    for (let x = Math.floor(cx - rx); x <= Math.ceil(cx + rx); x++) {
      const nx = (x - cx) / rx, ny = (y - cy) / ry;
      if (nx * nx + ny * ny <= 1.0) p.set(x, y, c);
    }
  }
  return p;
}

// Chép đầu (từ y=0..neckY) của khung nguồn vào đích với độ lệch (dx, dy).
// Có thể giữ thêm các pixel râu hoặc phần tóc nằm ngay dưới neckY bằng pred.
function copyHead(dst, src, neckY, dx = 0, dy = 0, pred = null) {
  for (let y = 0; y < FH; y++) {
    for (let x = 0; x < FW; x++) {
      const c = src.get(x, y);
      if (!c) continue;
      if (y <= neckY || (pred && pred(x, y, c))) {
        dst.set(x + dx, y + dy, c);
      }
    }
  }
  return dst;
}

// Chép một vùng hình chữ nhật (có thể lọc màu) kèm dịch chuyển.
function copyRegion(dst, src, x0, y0, x1, y1, dx = 0, dy = 0, pred = null) {
  for (let y = y0; y <= y1; y++) {
    for (let x = x0; x <= x1; x++) {
      const c = src.get(x, y);
      if (!c) continue;
      if (!pred || pred(x, y, c)) dst.set(x + dx, y + dy, c);
    }
  }
  return dst;
}

// Vẽ cánh tay gấp khúc 2 đoạn (vai -> khuỷu -> bàn tay), có màu tay áo và da.
function drawArm(layer, sx, sy, ex, ey, hx, hy, sleeveDark, sleeveLight, skinDark, skinLight, width = 2) {
  const seg = (x0, y0, x1, y1, cDark, cLight) => {
    const steps = Math.max(Math.abs(x1 - x0), Math.abs(y1 - y0), 1);
    for (let i = 0; i <= steps; i++) {
      const t = i / steps;
      const x = Math.round(x0 + (x1 - x0) * t);
      const y = Math.round(y0 + (y1 - y0) * t);
      layer.set(x, y, cLight);
      if (width >= 2) {
        // Bóng ở phía dưới/phải (sáng từ trên trái)
        layer.set(x, y + 1, cDark);
        if (Math.abs(y1 - y0) >= Math.abs(x1 - x0)) {
          layer.set(x + 1, y, cDark);
        }
      }
    }
  };
  seg(sx, sy, ex, ey, sleeveDark, sleeveLight);
  seg(ex, ey, hx, hy, sleeveDark, sleeveLight);
  // Bàn tay 2x2
  layer.set(Math.round(hx), Math.round(hy), skinLight);
  layer.set(Math.round(hx) + 1, Math.round(hy), skinDark);
  layer.set(Math.round(hx), Math.round(hy) + 1, skinDark);
  return layer;
}

// Kiểm tra nghiêm ngặt toàn bộ yêu cầu của agy_chung.md và agy_nghe.md.
function validateSheet(pic, charInfo, isGanh) {
  const expW = isGanh ? 192 : 48;
  const expH = 128;
  const errors = [];
  if (pic.w !== expW || pic.h !== expH) {
    errors.push(`Sai kích thước: ${pic.w}x${pic.h}, cần ${expW}x${expH}`);
  }
  // Kiểm tra alpha 0 hoặc 255
  let badAlpha = 0;
  for (let i = 3; i < pic.d.length; i += 4) {
    if (pic.d[i] !== 0 && pic.d[i] !== 255) badAlpha++;
  }
  if (badAlpha) errors.push(`Có ${badAlpha} điểm ảnh nửa trong suốt`);

  // Kiểm tra bảng màu
  const badColors = [];
  for (const c of pic.colors().keys()) {
    if (!charInfo.allowed.has(c)) badColors.push(c);
  }
  if (badColors.length) {
    errors.push(`Màu ngoài bảng cho phép: ${badColors.join(' ')}`);
  }

  // Kiểm tra từng khung 24x32
  const cols = isGanh ? 8 : 2;
  for (let r = 0; r < 4; r++) {
    for (let c = 0; c < cols; c++) {
      const f = cropFrame(pic, c, r);
      const b = f.box();
      if (b.w <= 0 || b.h <= 0) {
        errors.push(`Khung (${c},${r}) trống`);
        continue;
      }
      if (b.y + b.h - 1 < 30) {
        errors.push(`Khung (${c},${r}) đáy ở y=${b.y + b.h - 1}, không sát cạnh dưới`);
      }
      if (isGanh) {
        const ref = cropFrame(charInfo.walk, c, r);
        const rb = ref.box();
        if (b.y < rb.y) {
          errors.push(`Khung (${c},${r}) cao hơn đỉnh nón/tóc (y=${b.y} < chuẩn ${rb.y})`);
        }
      }
      // Kiểm tra hở viền ngoài: không có điểm màu (khác #2A1A12) nằm sát ô trong suốt
      let openPx = 0;
      for (let y = 0; y < FH; y++) {
        for (let x = 0; x < FW; x++) {
          const col = f.get(x, y);
          if (col && col !== O) {
            if (DIRS4.some(([dx, dy]) => {
              const nx = x + dx, ny = y + dy;
              if (nx < 0 || nx >= FW || ny < 0 || ny >= FH) return false; // mép khung chấp nhận được với đồ dài sát mép
              return !f.get(nx, ny);
            })) openPx++;
          }
        }
      }
      if (openPx > 0) {
        errors.push(`Khung (${c},${r}) hở viền ${openPx} điểm`);
      }
    }
  }
  return errors;
}

// Tạo ảnh soát phóng x6 trên nền cỏ #9CBC50:
// Trên: đứng chuẩn (1 cột) | .lam (2 cột) | bóng đen .lam (2 cột)
// Dưới: .ganh (8 cột) | bóng đen .ganh khung 0 & 4 (2 cột)
function savePreview(id, charInfo, lamPic, ganhPic, tag = '') {
  fs.mkdirSync(SOAT_DIR, { recursive: true });
  const Z = 6;
  const GAP = 4; // px gốc giữa các khối
  const topW = FW + GAP + lamPic.w + GAP + lamPic.w;
  const botW = ganhPic.w + GAP + FW * 2;
  const totalW = Math.max(topW, botW) + 8;
  const totalH = FH * 4 + GAP * 2 + FH * 4 + 8;

  const canvas = new P(totalW, totalH).rect(0, 0, totalW, totalH, '#9CBC50');

  const putSil = (src, dx, dy) => {
    for (let y = 0; y < src.h; y++) {
      for (let x = 0; x < src.w; x++) {
        if (src.get(x, y)) canvas.set(dx + x, dy + y, O);
      }
    }
  };

  // Khối trên: y=4
  const ox = 4, oy1 = 4;
  for (let r = 0; r < 4; r++) {
    canvas.put(cropFrame(charInfo.still, 0, r), ox, oy1 + r * FH);
  }
  const lamX = ox + FW + GAP;
  canvas.put(lamPic, lamX, oy1);
  putSil(lamPic, lamX + lamPic.w + GAP, oy1);

  // Đường kẻ mảnh tách hai khối
  const oy2 = oy1 + FH * 4 + GAP * 2;
  canvas.rect(0, oy2 - GAP, totalW, 1, '#6A903B');

  // Khối dưới: .ganh 8 cột + bóng đen cột 0 và cột 4
  canvas.put(ganhPic, ox, oy2);
  for (let r = 0; r < 4; r++) {
    putSil(cropFrame(ganhPic, 0, r), ox + ganhPic.w + GAP, oy2 + r * FH);
    putSil(cropFrame(ganhPic, 4, r), ox + ganhPic.w + GAP + FW, oy2 + r * FH);
  }

  const out = path.join(SOAT_DIR, `${id}${tag ? '_' + tag : ''}_x6.png`);
  canvas.scale(Z).save(out);
  return out;
}

// Lưu ảnh soát riêng từng tệp phóng x6 cho thật rõ chi tiết.
function saveSinglePreview(name, pic, refStill, tag = '') {
  fs.mkdirSync(SOAT_DIR, { recursive: true });
  const Z = 6;
  const GAP = 4;
  const showSilCols = pic.w === 48 ? [0, 1] : [0, 2, 4, 6];
  const silW = showSilCols.length * FW;
  const totalW = 4 + FW + GAP + pic.w + GAP + silW + 4;
  const totalH = 4 + pic.h + 4;
  const canvas = new P(totalW, totalH).rect(0, 0, totalW, totalH, '#9CBC50');
  for (let r = 0; r < 4; r++) {
    canvas.put(cropFrame(refStill, 0, r), 4, 4 + r * FH);
  }
  const px = 4 + FW + GAP;
  canvas.put(pic, px, 4);
  const sx = px + pic.w + GAP;
  for (let r = 0; r < 4; r++) {
    showSilCols.forEach((col, i) => {
      const f = cropFrame(pic, col, r);
      for (let y = 0; y < FH; y++) {
        for (let x = 0; x < FW; x++) {
          if (f.get(x, y)) canvas.set(sx + i * FW + x, 4 + r * FH + y, O);
        }
      }
    });
  }
  const out = path.join(SOAT_DIR, `${name}${tag ? '_' + tag : ''}_x6.png`);
  canvas.scale(Z).save(out);
  return out;
}

module.exports = {
  ROOT, ART_DIR, SOAT_DIR, P, M, O, FW, FH, DIRS4, SKIN, BOB8,
  loadChar, cropFrame, lay, sealOutline, line, box, ellipse,
  copyHead, copyRegion, drawArm, validateSheet, savePreview, saveSinglePreview,
};
