// Vẽ thay_khue.lam.doc_sach.png (48x128: cầm bút lông viết trên giấy điều)
// và thay_khue.ganh.png (192x128: ôm chồng sách, vai đeo tay nải).
const fs = require('fs');
const path = require('path');
const P = require('../../tools/hinh/png.js');
const M = require('../../tools/hinh/mau.js');

const ROOT = path.resolve(__dirname, '../..');
const ART_DIR = path.join(ROOT, 'game/art');
const SOAT_DIR = path.join(ROOT, 'art_src/soat');
const O = '#2A1A12';
const GRASS = '#9CBC50';
const FW = 24, FH = 32;
const DIRS4 = [[1, 0], [-1, 0], [0, 1], [0, -1]];

const still = P.load(path.join(ART_DIR, 'thay_khue.png'));
const walk = P.load(path.join(ART_DIR, 'thay_khue.di.png'));

// Bảng màu chuẩn của Thầy Khuê
const SH_L = '#F1E9CB', SH_M = '#D9CDAB', SH_D = '#B8AA8B';
const PT_0 = '#2C222F', PT_1 = '#3B2F42', PT_2 = '#51465C';
const SK_D = '#C67C52', SK_M = '#EBAC7C', SK_L = '#FFD3A6';
const SD_D = '#47291B';
const BD_W = '#FFFBEA', BD_L = '#E9E5DC', BD_D = '#CDC9C4';
const INK_0 = '#2C222F', INK_1 = '#6A6670';
const DESK = M.goToi;
const GO = M.go;
const PAPER = M.dat;
const BRUSH = M.treKho;
const TIE = M.tranh;

const ALLOWED = new Set([
  O, ...M.go, ...M.goToi, ...M.tre, ...M.treKho, ...M.dat, ...M.tranh,
  ...still.colors().keys(), ...walk.colors().keys(),
]);

const BOB_UD = [0, 1, 0, -1, 0, 1, 0, -1];
const BOB_LR = [-1, 0, 1, 0, -1, 0, 1, 0];
const BEARD_SET = new Set([BD_W, BD_L, BD_D]);

function getFrame(sheet, col, row) {
  return sheet.crop(col * FW, row * FH, FW, FH);
}

function lay(dst, layer, over = () => true) {
  for (let y = 0; y < FH; y++) {
    for (let x = 0; x < FW; x++) {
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

function sealOutline(f) {
  const snap = f.crop(0, 0, FW, FH);
  for (let y = 0; y < FH; y++) {
    for (let x = 0; x < FW; x++) {
      if (!snap.get(x, y) && DIRS4.some(([a, b]) => {
        const c = snap.get(x + a, y + b);
        return c && c !== O;
      })) {
        f.set(x, y, O);
      }
    }
  }
  return f;
}

function cleanOrphans(f) {
  const snap = f.crop(0, 0, FW, FH);
  for (let y = 0; y < FH; y++) {
    for (let x = 0; x < FW; x++) {
      if (snap.get(x, y) === O) {
        const hasColor = DIRS4.some(([a, b]) => {
          const c = snap.get(x + a, y + b);
          return c && c !== O;
        });
        if (!hasColor) f.set(x, y, null);
      }
    }
  }
  return f;
}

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

function copyHeadWithBeard(dst, row, dx = 0, dy = 0) {
  const src = getFrame(still, 0, row);
  for (let y = 0; y <= 18; y++) {
    for (let x = 0; x < FW; x++) {
      const c = src.get(x, y);
      if (!c) continue;
      if (y <= 15) {
        dst.set(x + dx, y + dy, c);
      } else if (y <= 17 && (BEARD_SET.has(c) || (c === O && row === 0 && x >= 9 && x <= 14))) {
        dst.set(x + dx, y + dy, c);
      }
    }
  }
}

function drawScholarDeskFront(layer, x0, x1, topY, writing = false, widePaper = false) {
  for (let x = x0; x <= x1; x++) {
    layer.set(x, topY, x < (x0 + x1) / 2 ? DESK[3] : DESK[2]);
    layer.set(x, topY + 1, DESK[1]);
    layer.set(x, topY + 2, DESK[0]);
  }
  for (let y = topY + 3; y <= 30; y++) {
    const out = y >= 29 ? 1 : 0;
    layer.set(x0 + 1 - out, y, DESK[2]);
    layer.set(x0 + 2 - out, y, DESK[0]);
    layer.set(x1 - 2 + out, y, DESK[1]);
    layer.set(x1 - 1 + out, y, DESK[0]);
  }
  // Tờ giấy điều rộng sáng rực rủ nhẹ qua mép trước bàn
  const px0 = widePaper ? x0 + 1 : x0 + 3;
  const px1 = widePaper ? x1 - 2 : x1 - 5;
  for (let x = px0; x <= px1; x++) {
    layer.set(x, topY - 1, x <= px0 + 4 ? PAPER[5] : PAPER[4]);
    layer.set(x, topY, x <= px0 + 4 ? PAPER[4] : PAPER[3]);
    layer.set(x, topY + 1, x <= px0 + 4 ? PAPER[3] : PAPER[2]);
    layer.set(x, topY + 2, x <= px0 + 3 ? PAPER[3] : PAPER[2]);
    layer.set(x, topY + 3, PAPER[1]);
  }
  if (!widePaper) {
    layer.set(px0 - 1, topY, BRUSH[2]);
    layer.set(px1 + 1, topY, BRUSH[1]);
  }
  // Nét chữ thư pháp mực tàu đen sắc nét trên nền giấy điều sáng!
  layer.set(px0 + 2, topY, INK_0);
  layer.set(px0 + 2, topY + 1, INK_0);
  layer.set(px0 + 3, topY + 1, INK_0);
  if (writing) {
    layer.set(px0 + 5, topY, INK_0);
    layer.set(px0 + 6, topY, INK_0);
    layer.set(px0 + 6, topY + 1, INK_0);
    layer.set(px0 + 5, topY + 2, INK_0);
    layer.set(px0 + 8, topY, INK_0);
    layer.set(px0 + 8, topY + 1, INK_0);
  }
  if (!widePaper) {
    layer.set(x1 - 3, topY - 1, INK_1);
    layer.set(x1 - 2, topY - 1, INK_0);
    layer.set(x1 - 3, topY, INK_0);
    layer.set(x1 - 2, topY, INK_0);
  }
}

function drawScholarDeskSide(layer, x0, x1, topY, writing = false) {
  for (let x = x0; x <= x1; x++) {
    layer.set(x, topY, x <= x0 + 3 ? DESK[3] : DESK[2]);
    layer.set(x, topY + 1, DESK[1]);
    layer.set(x, topY + 2, DESK[0]);
  }
  for (let y = topY + 3; y <= 30; y++) {
    layer.set(x0 + 1, y, DESK[2]);
    layer.set(x0 + 2, y, DESK[0]);
    layer.set(x1 - 2, y, DESK[1]);
    layer.set(x1 - 1, y, DESK[0]);
  }
  for (let x = x0 + 2; x <= x1 - 2; x++) layer.set(x, 28, DESK[1]);

  for (let x = x0 + 1; x <= x1 - 2; x++) {
    layer.set(x, topY - 1, x <= x0 + 4 ? PAPER[5] : PAPER[4]);
    layer.set(x, topY, PAPER[3]);
    if (x >= x0 + 2 && x <= x1 - 3) {
      layer.set(x, topY + 1, PAPER[2]);
      layer.set(x, topY + 2, PAPER[1]);
    }
  }
  layer.set(x0 + 3, topY - 1, INK_0);
  layer.set(x0 + 3, topY, INK_0);
  if (writing) {
    layer.set(x0 + 5, topY - 1, INK_0);
    layer.set(x0 + 5, topY, INK_0);
    layer.set(x0 + 6, topY, INK_0);
  }
  layer.set(x1 - 1, topY - 1, INK_1);
  layer.set(x1, topY - 1, INK_0);
}

// Bút lông thanh mảnh (cán tre sáng rõ, đầu lông trắng chấm mực tàu đen)
function drawCalligraphyBrush(layer, tipX, tipY, topX, topY) {
  line(layer, tipX, tipY, topX, topY, BRUSH[3], 1);
  layer.set(topX, topY, BRUSH[5]);
  const mx = Math.round(tipX + (topX - tipX) * 0.22);
  const my = Math.round(tipY + (topY - tipY) * 0.22);
  layer.set(mx, my, BD_W);
  layer.set(tipX, tipY, INK_0);
}

// =============== 1. THAY_KHUE.LAM.DOC_SACH.PNG (48x128) ===============
function buildLamFrame(row, col) {
  const f = new P(FW, FH);
  const write = col === 1;

  if (row === 0) {
    // XUỐNG
    const legs = new P(FW, FH);
    legs.rect(7, 25, 3, 4, PT_2).rect(7, 25, 1, 4, PT_1);
    legs.rect(14, 25, 3, 4, PT_2).rect(16, 25, 1, 4, PT_1);
    legs.rect(7, 29, 3, 2, SD_D).set(8, 29, SK_L);
    legs.rect(14, 29, 3, 2, SD_D).set(15, 29, SK_L);
    lay(f, legs);

    const torso = new P(FW, FH);
    const ty = write ? 18 : 17;
    torso.rect(7, ty, 10, 7, SH_L);
    torso.rect(7, ty, 2, 7, SH_M);
    torso.rect(15, ty, 2, 7, SH_D);
    torso.rect(11, ty + 1, 1, 6, SH_D);
    lay(f, torso);

    const head = new P(FW, FH);
    copyHeadWithBeard(head, 0, 0, write ? 2 : 0);
    f.put(head, 0, 0);

    const desk = new P(FW, FH);
    drawScholarDeskFront(desk, 2, 21, 24, write, false);
    lay(f, desk);

    if (!write) {
      const brush = new P(FW, FH);
      drawCalligraphyBrush(brush, 17, 19, 21, 10);
      lay(f, brush);

      const arms = new P(FW, FH);
      line(arms, 7, 19, 6, 23, SH_L, 2);
      arms.rect(5, 22, 2, 2, SK_L).set(6, 23, SK_M);
      line(arms, 16, 19, 18, 17, SH_M, 2);
      arms.rect(18, 16, 2, 2, SK_L).set(19, 17, SK_M);
      lay(f, arms);
    } else {
      // RA TAY: Bút lông nghiêng chếch ra ngoài phải -> đuôi bút thoát hẳn ra nền cỏ, bóng đen cực rõ!
      const brush = new P(FW, FH);
      drawCalligraphyBrush(brush, 12, 24, 19, 15);
      lay(f, brush);

      const arms = new P(FW, FH);
      line(arms, 7, 20, 6, 23, SH_L, 2);
      arms.rect(5, 22, 2, 2, SK_L).set(6, 23, SK_M);
      line(arms, 16, 20, 14, 21, SH_M, 2);
      arms.rect(13, 20, 2, 2, SK_L).set(14, 21, SK_M);
      lay(f, arms);
    }
  } else if (row === 1) {
    // LÊN: Tờ giấy điều trải rộng (widePaper=true) lộ rõ màu giấy điều sáng hai bên thân thầy!
    const desk = new P(FW, FH);
    drawScholarDeskFront(desk, 2, 21, 22, write, true);
    lay(f, desk);

    const brush = new P(FW, FH);
    if (!write) drawCalligraphyBrush(brush, 18, 18, 21, 10);
    else drawCalligraphyBrush(brush, 17, 21, 21, 15);
    lay(f, brush);

    const legs = new P(FW, FH);
    legs.rect(7, 23, 10, 3, PT_1).rect(7, 23, 10, 1, PT_0);
    legs.rect(7, 25, 3, 4, PT_1).rect(7, 25, 1, 4, PT_0);
    legs.rect(14, 25, 3, 4, PT_1).rect(16, 25, 1, 4, PT_0);
    legs.rect(7, 29, 3, 2, SD_D).set(8, 29, SK_D);
    legs.rect(14, 29, 3, 2, SD_D).set(15, 29, SK_D);
    lay(f, legs);

    const torso = new P(FW, FH);
    const ty = write ? 18 : 17;
    torso.rect(7, ty, 10, 7, SH_L);
    torso.rect(7, ty, 2, 7, SH_M);
    torso.rect(15, ty, 2, 7, SH_D);
    lay(f, torso);

    const arms = new P(FW, FH);
    if (!write) {
      line(arms, 16, 18, 19, 16, SH_M, 2);
      arms.rect(18, 15, 2, 2, SK_M);
      line(arms, 6, 19, 5, 21, SH_M, 2);
    } else {
      line(arms, 16, 19, 18, 20, SH_M, 2);
      arms.rect(17, 19, 2, 2, SK_M);
      line(arms, 6, 20, 5, 22, SH_M, 2);
    }
    lay(f, arms);

    const head = new P(FW, FH);
    copyHeadWithBeard(head, 1, 0, write ? 2 : 0);
    f.put(head, 0, 0);
  } else {
    // TRÁI (row 2) và PHẢI (row 3)
    const buildRight = () => {
      const s = new P(FW, FH);
      const farLeg = new P(FW, FH);
      const fx = write ? 9 : 8;
      farLeg.rect(fx, 24, 3, 5, PT_1).rect(fx, 24, 1, 5, PT_0);
      farLeg.rect(fx, 29, 4, 2, SD_D).set(fx + 1, 29, SK_M);
      lay(s, farLeg);

      const nearLeg = new P(FW, FH);
      const nx = write ? 3 : 4;
      nearLeg.rect(nx, 24, 3, 5, PT_2).rect(nx, 24, 1, 5, PT_1);
      nearLeg.rect(nx, 29, 4, 2, SD_D).set(nx + 1, 29, SK_L);
      lay(s, nearLeg);

      const desk = new P(FW, FH);
      drawScholarDeskSide(desk, 13, 22, 23, write);
      lay(s, desk);

      const torso = new P(FW, FH);
      const rowsT = write
        ? [[7, 13], [6, 12], [5, 11], [5, 11], [4, 10], [4, 10]]
        : [[5, 11], [5, 11], [5, 11], [4, 10], [4, 10], [4, 10]];
      const ty = write ? 19 : 17;
      rowsT.forEach(([a, b], r) => {
        for (let x = a; x <= b; x++) torso.set(x, ty + r, x <= a + 1 ? SH_D : (x >= b - 1 ? SH_L : SH_M));
      });
      lay(s, torso);

      const head = new P(FW, FH);
      copyHeadWithBeard(head, 3, write ? -1 : -3, write ? 3 : 0);
      s.put(head, 0, 0);

      const brush = new P(FW, FH);
      const arm = new P(FW, FH);
      if (!write) {
        // LẤY ĐÀ: Đầu bút lông nhấc gọn lên trên giấy 3px (y=17), không bị sợi đen thòng xuống bàn!
        drawCalligraphyBrush(brush, 16, 17, 19, 9);
        lay(s, brush);
        line(arm, 9, 18, 13, 18, SH_L, 2);
        line(arm, 13, 18, 16, 15, SH_L, 2);
        arm.rect(16, 14, 2, 2, SK_L).set(17, 15, SK_M);
        lay(s, arm);
      } else {
        // RA TAY: Hạ tay phóng ngòi bút chạm hẳn xuống tờ giấy điều!
        drawCalligraphyBrush(brush, 17, 22, 20, 14);
        lay(s, brush);
        line(arm, 10, 20, 14, 21, SH_L, 2);
        line(arm, 14, 21, 17, 20, SH_L, 2);
        arm.rect(17, 19, 2, 2, SK_L).set(18, 20, SK_M);
        lay(s, arm);
      }
      return sealOutline(s);
    };
    const rPic = buildRight();
    return row === 2 ? rPic.flip() : rPic;
  }
  return sealOutline(f);
}

// =============== 2. THAY_KHUE.GANH.PNG (192x128) ===============
// Chồng 3 cuốn sách cổ xếp lệch tự nhiên + dải thẻ đánh dấu nhỏ xinh, tách biệt hoàn toàn khỏi áo dài!
function drawBookStack(layer, x0, topY, w = 8, stagger = true) {
  const s1 = stagger ? 1 : 0;
  // Cuốn 1 (trên cùng): bìa nâu đất son + trang giấy trắng kem
  for (let x = x0 + s1; x < x0 + w; x++) {
    layer.set(x, topY, x < x0 + 4 ? PAPER[3] : PAPER[1]);
    layer.set(x, topY + 1, x === x0 + s1 ? PAPER[0] : (x === x0 + w - 1 ? BD_D : BD_W));
  }
  // Cuốn 2 (giữa): bìa gỗ lim + trang giấy sáng + thẻ đánh dấu vàng nhỏ 1px!
  for (let x = x0; x < x0 + w - s1; x++) {
    layer.set(x, topY + 2, x < x0 + 3 ? GO[3] : GO[2]);
    layer.set(x, topY + 3, x === x0 ? GO[1] : (x === x0 + w - s1 - 1 ? BD_D : BD_W));
  }
  layer.set(x0 + 2, topY + 3, TIE[4]); // thẻ kẹp sách cổ tinh tế
  // Cuốn 3 (dưới cùng): bìa gỗ tối chắc chắn
  for (let x = x0; x < x0 + w; x++) {
    layer.set(x, topY + 4, x < x0 + 4 ? DESK[3] : DESK[2]);
    layer.set(x, topY + 5, x === x0 ? DESK[1] : (x === x0 + w - 1 ? DESK[0] : SH_L));
  }
}

function drawTayNaiBack(layer, x0, topY) {
  line(layer, x0 + 8, topY, x0 + 2, topY + 5, PAPER[3], 2);
  layer.set(x0 + 8, topY, PAPER[5]);
  layer.set(x0 + 9, topY, PAPER[2]);
  layer.set(x0, topY + 3, PAPER[5]); layer.set(x0 + 1, topY + 3, PAPER[3]);
  for (let r = 0; r < 5; r++) {
    const a = r === 0 || r === 4 ? 1 : 0;
    const b = r === 0 || r === 4 ? 5 : 6;
    for (let i = a; i <= b; i++) {
      let c;
      if (r <= 1 && i <= 2) c = PAPER[4];
      else if (r <= 2 && i <= 4) c = PAPER[3];
      else if (r === 4 || i === b) c = PAPER[1];
      else c = PAPER[2];
      layer.set(x0 + i, topY + 4 + r, c);
    }
  }
  layer.set(x0 + 2, topY + 5, PAPER[0]);
  layer.set(x0 + 3, topY + 6, PAPER[0]);
}

function drawTayNaiSide(layer, shoulderX, topY, facingRight) {
  const dir = facingRight ? -1 : 1;
  layer.set(shoulderX, topY, PAPER[5]);
  layer.set(shoulderX + dir, topY, PAPER[3]);
  layer.set(shoulderX + dir * 2, topY + 1, PAPER[3]);
  layer.set(shoulderX + dir * 3, topY + 2, PAPER[2]);
  const cx = shoulderX + dir * 5;
  const cy = topY + 5;
  layer.set(cx - dir, cy - 3, PAPER[5]);
  layer.set(cx, cy - 3, PAPER[3]);
  for (let dy = -2; dy <= 2; dy++) {
    const half = Math.abs(dy) === 2 ? 1 : 2;
    for (let dx = -half; dx <= half; dx++) {
      const x = cx + dx;
      const y = cy + dy;
      let c;
      if (dy <= -1 && dx <= 0) c = PAPER[4];
      else if (dy <= 0) c = PAPER[3];
      else if (dy === 2 || dx === half) c = PAPER[1];
      else c = PAPER[2];
      layer.set(x, y, c);
    }
  }
  layer.set(cx - 1, cy + 3, PAPER[1]);
  layer.set(cx, cy + 3, PAPER[0]);
  layer.set(cx + 1, cy + 3, PAPER[0]);
}

function clearOuterArms(p, y0, y1) {
  for (let y = y0; y <= y1; y++) {
    for (let x = 0; x <= 6; x++) {
      const c = p.get(x, y);
      if (c && (c === SH_L || c === SH_M || c === SH_D || c === SK_D || c === SK_M || c === SK_L || c === PT_0 || c === O)) p.set(x, y, null);
    }
    for (let x = 17; x <= 23; x++) {
      const c = p.get(x, y);
      if (c && (c === SH_L || c === SH_M || c === SH_D || c === SK_D || c === SK_M || c === SK_L || c === PT_0 || c === O)) p.set(x, y, null);
    }
  }
  cleanOrphans(p);
}

function buildGanhFrame(row, col) {
  const base = getFrame(walk, col, row);
  const bob = row <= 1 ? BOB_UD[col] : BOB_LR[col];
  const loadBob = row <= 1 ? BOB_UD[(col + 7) % 8] : BOB_LR[(col + 7) % 8];

  if (row === 0) {
    // XUỐNG: Chồng sách xếp lệch tự nhiên (stagger=true) có viền tách rõ khỏi áo + tay nải buộc nút bên hông phải!
    const f = base.crop(0, 0, FW, FH);
    clearOuterArms(f, 18 + bob, 25);
    sealOutline(f);

    const out = new P(FW, FH);
    const bagBehind = new P(FW, FH);
    // Tai nút sáng + bọc tay nải ngồi thấp hơn 1px cho vai thoáng đẹp
    bagBehind.set(18, 18 + loadBob, PAPER[5]);
    bagBehind.set(19, 18 + loadBob, PAPER[2]);
    for (let r = 0; r < 6; r++) {
      const w = (r === 0 || r === 5) ? 3 : 4;
      for (let i = 0; i < w; i++) {
        bagBehind.set(17 + i, 19 + loadBob + r, r <= 1 ? PAPER[4] : (r <= 3 ? PAPER[3] : PAPER[1]));
      }
    }
    lay(out, bagBehind);

    out.put(f, 0, 0);

    // Quai vải tay nải vắt chéo qua vai phải xuống bọc tay nải
    line(out, 14, 16 + bob, 17, 19 + bob, PAPER[4], 1);
    line(out, 15, 16 + bob, 18, 19 + bob, PAPER[2], 1);

    // Chồng sách cổ xếp lệch tự nhiên (rộng 7px, stagger=true) nổi khối tách khỏi áo dài!
    const books = new P(FW, FH);
    drawBookStack(books, 8, 19 + loadBob, 7, true);
    lay(out, books);

    const arms = new P(FW, FH);
    line(arms, 6, 19 + bob, 7, 22 + bob, SH_L, 2);
    arms.rect(7, 21 + bob, 2, 2, SK_L).set(8, 22 + bob, SK_M);
    line(arms, 16, 19 + bob, 15, 22 + bob, SH_M, 2);
    arms.rect(14, 21 + bob, 2, 2, SK_M).set(14, 21 + bob, SK_L);
    lay(out, arms);

    for (let y = 0; y <= 17 + Math.max(0, bob); y++) {
      for (let x = 0; x < FW; x++) {
        const c = base.get(x, y);
        if (c && (y <= 15 + Math.max(0, bob) || BEARD_SET.has(c))) out.set(x, y, c);
      }
    }
    return sealOutline(out);
  } else if (row === 1) {
    // LÊN
    const f = base.crop(0, 0, FW, FH);
    clearOuterArms(f, 18 + bob, 25);
    sealOutline(f);

    const out = new P(FW, FH);
    const booksBehind = new P(FW, FH);
    booksBehind.rect(5, 20 + loadBob, 2, 5, GO[2]).set(5, 21 + loadBob, BD_W).set(5, 23 + loadBob, BD_W);
    booksBehind.rect(17, 20 + loadBob, 2, 5, GO[1]).set(18, 21 + loadBob, BD_W).set(18, 23 + loadBob, BD_W);
    lay(out, booksBehind);

    out.put(f, 0, 0);

    const arms = new P(FW, FH);
    arms.rect(6, 19 + bob, 2, 4, SH_L).set(6, 19 + bob, SH_M);
    arms.rect(16, 19 + bob, 2, 4, SH_M).set(17, 19 + bob, SH_D);
    lay(out, arms);

    const bag = new P(FW, FH);
    drawTayNaiBack(bag, 7, 16 + loadBob);
    lay(out, bag);

    for (let y = 0; y <= 15 + bob; y++) {
      for (let x = 0; x < FW; x++) {
        const c = base.get(x, y);
        if (c) out.set(x, y, c);
      }
    }
    return sealOutline(out);
  } else {
    // TRÁI (row 2) và PHẢI (row 3)
    const isLeft = row === 2;
    const f = base.crop(0, 0, FW, FH);
    for (let y = 19 + bob; y <= 24 + bob; y++) {
      for (let x = 8; x <= 15; x++) {
        const c = f.get(x, y);
        if (c === SK_D || c === SK_M || c === SK_L) f.set(x, y, SH_L);
      }
    }

    const bag = new P(FW, FH);
    drawTayNaiSide(bag, isLeft ? 13 : 10, 16 + loadBob, !isLeft);
    lay(f, bag);

    const books = new P(FW, FH);
    drawBookStack(books, isLeft ? 2 : 15, 18 + loadBob, 7, true);
    lay(f, books);

    if (isLeft) { f.set(12, 17 + bob, PAPER[4]); f.set(11, 18 + bob, PAPER[3]); }
    else { f.set(11, 17 + bob, PAPER[4]); f.set(12, 18 + bob, PAPER[3]); }

    for (let y = 0; y <= 17 + Math.max(0, bob); y++) {
      for (let x = 0; x < FW; x++) {
        const c = base.get(x, y);
        if (c && (y <= 15 + Math.max(0, bob) || BEARD_SET.has(c))) f.set(x, y, c);
      }
    }

    const arm = new P(FW, FH);
    if (isLeft) {
      line(arm, 12, 19 + bob, 11, 22 + bob, SH_L, 2);
      line(arm, 11, 22 + bob, 7, 23 + bob, SH_L, 2);
      arm.rect(5, 22 + bob, 2, 2, SK_L).set(6, 23 + bob, SK_M);
    } else {
      line(arm, 11, 19 + bob, 12, 22 + bob, SH_L, 2);
      line(arm, 12, 22 + bob, 16, 23 + bob, SH_L, 2);
      arm.rect(17, 22 + bob, 2, 2, SK_L).set(18, 23 + bob, SK_M);
    }
    lay(f, arm);
    return sealOutline(f);
  }
}

function validate(sheet, isGanh) {
  const expW = isGanh ? 192 : 48, expH = 128;
  const cols = expW / FW;
  const errs = [];
  if (sheet.w !== expW || sheet.h !== expH) errs.push(`size ${sheet.w}x${sheet.h}`);
  for (let i = 3; i < sheet.d.length; i += 4) {
    if (sheet.d[i] !== 0 && sheet.d[i] !== 255) { errs.push('semi-alpha'); break; }
  }
  const bad = [...sheet.colors().keys()].filter(c => !ALLOWED.has(c));
  if (bad.length) errs.push('bad colors: ' + bad.join(' '));
  for (let r = 0; r < 4; r++) {
    for (let c = 0; c < cols; c++) {
      const f = getFrame(sheet, c, r);
      const b = f.box();
      if (b.y + b.h - 1 < 30) errs.push(`(${c},${r}) bot=${b.y + b.h - 1}`);
      if (isGanh) {
        const rb = getFrame(walk, c, r).box();
        if (b.y < rb.y) errs.push(`(${c},${r}) higher than hat: ${b.y} < ${rb.y}`);
      }
      let open = 0;
      for (let y = 0; y < FH; y++) for (let x = 0; x < FW; x++) {
        const px = f.get(x, y);
        if (px && px !== O) {
          if (DIRS4.some(([dx, dy]) => {
            const nx = x + dx, ny = y + dy;
            return nx >= 0 && nx < FW && ny >= 0 && ny < FH && !f.get(nx, ny);
          })) open++;
        }
      }
      if (open) errs.push(`(${c},${r}) open=${open}`);
    }
  }
  return errs;
}

function saveReview(name, sheet, tag) {
  fs.mkdirSync(SOAT_DIR, { recursive: true });
  const Z = 6, GAP = 4;
  const silCols = sheet.w === 48 ? [0, 1] : [0, 2, 4, 6];
  const W = 4 + FW + GAP + sheet.w + GAP + silCols.length * FW + 4;
  const H = 4 + sheet.h + 4;
  const canvas = new P(W, H).rect(0, 0, W, H, GRASS);
  for (let r = 0; r < 4; r++) canvas.put(getFrame(still, 0, r), 4, 4 + r * FH);
  const px = 4 + FW + GAP;
  canvas.put(sheet, px, 4);
  const sx = px + sheet.w + GAP;
  for (let r = 0; r < 4; r++) {
    silCols.forEach((col, i) => {
      const f = getFrame(sheet, col, r);
      for (let y = 0; y < FH; y++) for (let x = 0; x < FW; x++) {
        if (f.get(x, y)) canvas.set(sx + i * FW + x, 4 + r * FH + y, O);
      }
    });
  }
  const out = path.join(SOAT_DIR, `${name}.${tag}_x6.png`);
  canvas.scale(Z).save(out);
  return out;
}

const tag = process.argv[2] || 'r3';
const lam = new P(FW * 2, FH * 4);
for (let r = 0; r < 4; r++) for (let c = 0; c < 2; c++) lam.put(buildLamFrame(r, c), c * FW, r * FH);
const ganh = new P(FW * 8, FH * 4);
for (let r = 0; r < 4; r++) for (let c = 0; c < 8; c++) ganh.put(buildGanhFrame(r, c), c * FW, r * FH);

const e1 = validate(lam, false);
const e2 = validate(ganh, true);
console.log('thay_khue.lam.doc_sach:', e1.length ? e1 : 'OK');
console.log('thay_khue.ganh:', e2.length ? e2 : 'OK');

lam.save(path.join(ART_DIR, 'thay_khue.lam.doc_sach.png'));
ganh.save(path.join(ART_DIR, 'thay_khue.ganh.png'));
console.log('Review lam:', saveReview('thay_khue.lam.doc_sach', lam, tag));
console.log('Review ganh:', saveReview('thay_khue.ganh', ganh, tag));
