// Vẽ bac_dien.lam.cham_ruong.png (48x128: bổ cuốc)
// và bac_dien.ganh.png (192x128: đòn xóc xiên hai bó lúa).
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

const still = P.load(path.join(ART_DIR, 'bac_dien.png'));
const walk = P.load(path.join(ART_DIR, 'bac_dien.di.png'));

// Bảng màu chuẩn của Bác Điền
const SH_D = '#875B26', SH_M = '#B47F33';
const PT_0 = '#2C222F', PT_1 = '#3B2F42', PT_2 = '#51465C';
const TW_D = '#8F816A', TW_M = '#B8AA8B', TW_L = '#D9CDAB';
const SK_D = '#C67C52', SK_M = '#EBAC7C', SK_L = '#FFD3A6';
const SD_D = '#47291B';
const FE_0 = '#2C222F', FE_1 = '#46424A', FE_2 = '#6A6670', FE_3 = '#B8AA8B', FE_4 = '#D9CDAB';
const GO = M.go;
const TRE = M.tre;
const POLE = M.treKho;
const RICE = M.tranh;
const SOIL = M.dat;

const ALLOWED = new Set([
  O, ...M.go, ...M.goToi, ...M.tre, ...M.treKho, ...M.dat, ...M.tranh,
  ...still.colors().keys(), ...walk.colors().keys(),
]);

const BOB_UD = [0, 1, 0, -1, 0, 1, 0, -1];
const BOB_LR = [-1, 0, 1, 0, -1, 0, 1, 0];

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

function copyHead(dst, row, dx = 0, dy = 0, maxY = 15) {
  const src = getFrame(still, 0, row);
  for (let y = 0; y <= maxY; y++) {
    for (let x = 0; x < FW; x++) {
      const c = src.get(x, y);
      if (c) dst.set(x + dx, y + dy, c);
    }
  }
}

function drawTowel(p, x, y, h = 5) {
  for (let j = 0; j < h; j++) {
    p.set(x, y + j, j === h - 1 ? TW_D : TW_L);
    p.set(x + 1, y + j, j === h - 1 ? TW_D : TW_L);
    p.set(x + 2, y + j, j === h - 1 ? TW_D : TW_M);
  }
}

// Lưỡi cuốc bàn sắt bản to cong sắc đặc trưng nông cụ Bắc Bộ
function drawHoeBlade(layer, x, y, angle) {
  if (angle === 'upRight') {
    layer.set(x, y, GO[1]); layer.set(x + 1, y, GO[2]);
    // Bản cuốc cong dài 5px vươn sang trái-dưới
    layer.rect(x - 4, y - 1, 5, 2, FE_2);
    layer.set(x - 4, y - 1, FE_4); layer.set(x - 3, y - 1, FE_4); layer.set(x - 2, y - 1, FE_3);
    layer.set(x - 5, y, FE_4); layer.set(x - 4, y, FE_3); layer.set(x - 1, y, FE_1); layer.set(x, y, FE_0);
    layer.set(x - 5, y + 1, FE_3); layer.set(x - 4, y + 1, FE_2);
  } else if (angle === 'downFront') {
    layer.rect(x - 2, y - 1, 5, 1, FE_1);
    layer.rect(x - 2, y, 5, 2, FE_2);
    layer.set(x - 2, y, FE_4); layer.set(x - 1, y, FE_4); layer.set(x, y, FE_3);
    layer.set(x - 2, y + 1, FE_3); layer.set(x + 2, y + 1, FE_0);
  } else if (angle === 'upBackRight') {
    // Bản cuốc dài cong 5px vươn ngược ra sau đầu -> bóng đen nhận ra ngay cái cuốc!
    layer.set(x, y, GO[1]); layer.set(x + 1, y, GO[2]);
    layer.rect(x - 2, y, 2, 5, FE_2);
    layer.set(x - 2, y, FE_4); layer.set(x - 2, y + 1, FE_4); layer.set(x - 2, y + 2, FE_3);
    layer.set(x - 3, y + 3, FE_4); layer.set(x - 2, y + 3, FE_3);
    layer.set(x - 2, y + 4, FE_2); layer.set(x - 1, y + 4, FE_0);
  } else if (angle === 'downRight') {
    layer.set(x, y - 1, GO[1]);
    layer.rect(x - 1, y, 3, 3, FE_2);
    layer.set(x - 1, y, FE_4); layer.set(x, y, FE_3);
    layer.set(x - 1, y + 1, FE_3); layer.set(x + 1, y + 2, FE_0);
    layer.set(x - 2, y + 2, FE_4);
  }
}

function drawEarthSplash(f, mx, my, flyX, flyY) {
  const mound = new P(FW, FH);
  mound.rect(mx - 1, my, 3, 1, SOIL[2]);
  mound.set(mx - 1, my, SOIL[4]); mound.set(mx, my - 1, SOIL[3]);
  lay(f, mound);
  const clod = new P(FW, FH);
  clod.set(flyX, flyY, SOIL[4]);
  clod.set(flyX + 1, flyY, SOIL[2]);
  lay(f, clod);
}

// =============== 1. BAC_DIEN.LAM.CHAM_RUONG.PNG (48x128) ===============
function buildLamFrame(row, col) {
  const f = new P(FW, FH);
  const strike = col === 1;

  if (row === 0) {
    // XUỐNG
    if (!strike) {
      // LẤY ĐÀ: Chân trụ chắc, cuốc giơ cao bên phải đầu (vành nón đè sạch lên đoạn cán sau!)
      const hoeBack = new P(FW, FH);
      line(hoeBack, 13, 18, 20, 4, GO[3], 1);
      line(hoeBack, 14, 18, 21, 4, GO[1], 1);
      drawHoeBlade(hoeBack, 20, 3, 'upRight');
      lay(f, hoeBack);

      const legs = new P(FW, FH);
      legs.rect(6, 23, 11, 3, PT_1).rect(6, 23, 11, 1, PT_0);
      legs.rect(5, 25, 4, 4, PT_2).rect(5, 25, 1, 4, PT_1);
      legs.rect(14, 25, 4, 4, PT_2).rect(17, 25, 1, 4, PT_1);
      legs.rect(5, 29, 4, 2, SD_D).set(6, 29, SK_L).set(7, 29, SK_M);
      legs.rect(14, 29, 4, 2, SD_D).set(15, 29, SK_M).set(16, 29, SK_L);
      lay(f, legs);

      const torso = new P(FW, FH);
      torso.rect(6, 16, 10, 7, SH_M);
      torso.rect(6, 16, 2, 7, SH_D);
      torso.rect(14, 16, 2, 7, SH_D);
      torso.rect(10, 17, 1, 6, SH_D);
      drawTowel(torso, 13, 16, 5);
      lay(f, torso);

      const head = new P(FW, FH);
      copyHead(head, 0, -1, 0, 15);
      f.put(head, 0, 0);

      const hoeFront = new P(FW, FH);
      line(hoeFront, 12, 19, 17, 12, GO[3], 1);
      line(hoeFront, 13, 19, 18, 12, GO[1], 1);
      lay(f, hoeFront);

      // Cánh tay trái gập khuỷu tự nhiên vòng lên nắm cán cuốc
      const arms = new P(FW, FH);
      line(arms, 6, 18, 8, 20, SH_M, 2);
      line(arms, 8, 20, 11, 19, SH_M, 2);
      arms.rect(11, 18, 2, 2, SK_L).set(12, 19, SK_M);
      line(arms, 15, 17, 17, 13, SH_M, 2);
      arms.rect(16, 12, 2, 2, SK_L).set(17, 13, SK_M);
      lay(f, arms);
    } else {
      // RA TAY: Hơi nghiêng sang trái-trước để lưỡi cuốc bổ chếch sang phải-trước, bóng đen có khe thoáng giữa hai chân!
      const legs = new P(FW, FH);
      legs.rect(4, 23, 11, 3, PT_1).rect(4, 23, 11, 1, PT_0);
      legs.rect(4, 25, 3, 4, PT_2).rect(4, 25, 1, 4, PT_1);
      legs.rect(12, 25, 3, 4, PT_2).rect(14, 25, 1, 4, PT_1);
      legs.rect(3, 29, 4, 2, SD_D).set(4, 29, SK_L).set(5, 29, SK_M);
      legs.rect(12, 29, 4, 2, SD_D).set(13, 29, SK_M).set(14, 29, SK_L);
      lay(f, legs);

      const torso = new P(FW, FH);
      torso.rect(5, 18, 10, 6, SH_M);
      torso.rect(5, 18, 2, 6, SH_D);
      torso.rect(13, 18, 2, 6, SH_D);
      drawTowel(torso, 12, 18, 4);
      lay(f, torso);

      // Cuốc bổ chếch xuống đất ở bên phải (x=18..21, y=28..30) -> tách hoàn toàn khỏi hai chân!
      const hoe = new P(FW, FH);
      line(hoe, 12, 21, 19, 27, GO[3], 1);
      line(hoe, 12, 22, 19, 28, GO[1], 1);
      drawHoeBlade(hoe, 19, 29, 'downFront');
      lay(f, hoe);

      // Cục đất nhỏ bắn tung hẳn lên trên ở x=21, y=24 -> tách rõ trong bóng đen!
      const clod = new P(FW, FH);
      clod.set(20, 24, SOIL[4]); clod.set(21, 24, SOIL[2]);
      lay(f, clod);

      const arms = new P(FW, FH);
      line(arms, 5, 20, 9, 22, SH_M, 2);
      arms.rect(10, 21, 2, 2, SK_L).set(11, 22, SK_M);
      line(arms, 14, 20, 15, 23, SH_D, 2);
      arms.rect(14, 22, 2, 2, SK_M).set(14, 22, SK_L);
      lay(f, arms);

      const head = new P(FW, FH);
      copyHead(head, 0, -2, 3, 15);
      f.put(head, 0, 0);
    }
  } else if (row === 1) {
    // LÊN
    if (!strike) {
      const hoe = new P(FW, FH);
      line(hoe, 13, 18, 20, 4, GO[3], 1);
      line(hoe, 14, 18, 21, 4, GO[1], 1);
      drawHoeBlade(hoe, 20, 3, 'upRight');
      lay(f, hoe);

      const legs = new P(FW, FH);
      legs.rect(6, 23, 11, 3, PT_1).rect(6, 23, 11, 1, PT_0);
      legs.rect(5, 25, 4, 4, PT_1).rect(5, 25, 1, 4, PT_0);
      legs.rect(14, 25, 4, 4, PT_1).rect(17, 25, 1, 4, PT_0);
      legs.rect(5, 29, 4, 2, SD_D).set(6, 29, SK_D);
      legs.rect(14, 29, 4, 2, SD_D).set(16, 29, SK_D);
      lay(f, legs);

      const torso = new P(FW, FH);
      torso.rect(6, 16, 10, 7, SH_M);
      torso.rect(6, 16, 2, 7, SH_D);
      torso.rect(14, 16, 2, 7, SH_D);
      drawTowel(torso, 6, 16, 5);
      lay(f, torso);

      // Tay phải gập khuỷu vươn tự nhiên lên nắm cán cuốc, tay trái thu gọn trước ngực
      const arms = new P(FW, FH);
      line(arms, 15, 18, 18, 16, SH_M, 2);
      line(arms, 18, 16, 17, 13, SH_M, 2);
      arms.rect(16, 12, 2, 2, SK_M);
      line(arms, 5, 18, 5, 20, SH_D, 2);
      lay(f, arms);

      const head = new P(FW, FH);
      copyHead(head, 1, -1, 0, 15);
      f.put(head, 0, 0);
    } else {
      // RA TAY quay lưng: Dịch người sang trái 2px, cuốc bổ xuống bên phải, cục đất văng cao tách bạch!
      const hoe = new P(FW, FH);
      line(hoe, 15, 21, 19, 28, GO[3], 1);
      line(hoe, 16, 21, 20, 28, GO[1], 1);
      drawHoeBlade(hoe, 19, 29, 'downFront');
      lay(f, hoe);

      const clod = new P(FW, FH);
      clod.set(21, 23, SOIL[4]); clod.set(22, 23, SOIL[2]);
      lay(f, clod);

      const legs = new P(FW, FH);
      legs.rect(4, 24, 11, 2, PT_1).rect(4, 24, 11, 1, PT_0);
      legs.rect(4, 25, 3, 4, PT_1).rect(4, 25, 1, 4, PT_0);
      legs.rect(12, 25, 3, 4, PT_1).rect(14, 25, 1, 4, PT_0);
      legs.rect(3, 29, 4, 2, SD_D).set(4, 29, SK_D);
      legs.rect(12, 29, 4, 2, SD_D).set(14, 29, SK_D);
      lay(f, legs);

      const torso = new P(FW, FH);
      torso.rect(4, 18, 11, 6, SH_M);
      torso.rect(4, 18, 2, 6, SH_D);
      torso.rect(13, 18, 2, 6, SH_D);
      drawTowel(torso, 5, 18, 5);
      lay(f, torso);

      const arms = new P(FW, FH);
      line(arms, 14, 20, 17, 23, SH_M, 2);
      arms.rect(16, 22, 2, 2, SK_M);
      lay(f, arms);

      const head = new P(FW, FH);
      copyHead(head, 1, -2, 3, 15);
      f.put(head, 0, 0);
    }
  } else {
    // TRÁI (row 2) và PHẢI (row 3)
    const buildRight = (withTowel) => {
      const s = new P(FW, FH);
      if (!strike) {
        const farLeg = new P(FW, FH);
        for (let r = 0; r < 5; r++) {
          const lx = Math.round(13 + r * 0.5);
          farLeg.set(lx, 24 + r, PT_0);
          farLeg.set(lx + 1, 24 + r, PT_1);
          farLeg.set(lx + 2, 24 + r, PT_1);
        }
        farLeg.rect(15, 29, 3, 2, SD_D).set(16, 29, SK_M);
        lay(s, farLeg);

        const nearLeg = new P(FW, FH);
        for (let r = 0; r < 5; r++) {
          const lx = Math.round(9 - r * 0.5);
          nearLeg.set(lx, 24 + r, PT_1);
          nearLeg.set(lx + 1, 24 + r, PT_2);
          nearLeg.set(lx + 2, 24 + r, PT_2);
        }
        nearLeg.rect(6, 29, 3, 2, SD_D).set(7, 29, SK_L);
        lay(s, nearLeg);

        // Cuốc giơ cao phía sau đầu, lưỡi cuốc cong bản to rất rõ dáng cuốc!
        const hoe = new P(FW, FH);
        line(hoe, 10, 18, 4, 3, GO[3], 1);
        line(hoe, 11, 18, 5, 3, GO[1], 1);
        drawHoeBlade(hoe, 4, 2, 'upBackRight');
        lay(s, hoe);

        const torso = new P(FW, FH);
        for (let r = 0; r < 7; r++) {
          const off = r < 3 ? -1 : 0;
          for (let x = 9 + off; x <= 15 + off; x++) {
            torso.set(x, 17 + r, x <= 10 + off ? SH_D : SH_M);
          }
        }
        if (withTowel) drawTowel(torso, 11, 17, 5);
        lay(s, torso);

        const head = new P(FW, FH);
        copyHead(head, 3, 1, 1, 15);
        s.put(head, 0, 0);

        const arm = new P(FW, FH);
        line(arm, 10, 19, 7, 14, SH_M, 2);
        arm.rect(6, 13, 2, 2, SK_L).set(7, 14, SK_M);
        line(arm, 13, 19, 10, 18, SH_D, 2);
        arm.rect(9, 17, 2, 2, SK_M);
        lay(s, arm);
      } else {
        const farLeg = new P(FW, FH);
        for (let r = 0; r < 5; r++) {
          const lx = Math.round(10 + r * 0.5);
          farLeg.set(lx, 24 + r, PT_0);
          farLeg.set(lx + 1, 24 + r, PT_1);
          farLeg.set(lx + 2, 24 + r, PT_1);
        }
        farLeg.rect(12, 29, 3, 2, SD_D).set(13, 29, SK_M);
        lay(s, farLeg);

        const nearLeg = new P(FW, FH);
        for (let r = 0; r < 5; r++) {
          const lx = Math.round(6 - r * 0.5);
          nearLeg.set(lx, 24 + r, PT_1);
          nearLeg.set(lx + 1, 24 + r, PT_2);
          nearLeg.set(lx + 2, 24 + r, PT_2);
        }
        nearLeg.rect(3, 29, 3, 2, SD_D).set(4, 29, SK_L);
        lay(s, nearLeg);

        const torso = new P(FW, FH);
        const rowsT = [[8, 14], [7, 14], [6, 13], [5, 12], [5, 11], [6, 10]];
        rowsT.forEach(([a, b], r) => {
          for (let x = a; x <= b; x++) torso.set(x, 19 + r, x <= a + 1 ? SH_D : SH_M);
        });
        if (withTowel) drawTowel(torso, 8, 19, 4);
        lay(s, torso);

        const hoe = new P(FW, FH);
        line(hoe, 12, 21, 19, 27, GO[3], 1);
        line(hoe, 12, 22, 19, 28, GO[1], 1);
        drawHoeBlade(hoe, 19, 28, 'downRight');
        lay(s, hoe);

        drawEarthSplash(s, 21, 30, 21, 23);

        const arm = new P(FW, FH);
        line(arm, 10, 20, 14, 23, SH_M, 2);
        arm.rect(14, 23, 2, 2, SK_L).set(15, 24, SK_M);
        lay(s, arm);

        const head = new P(FW, FH);
        copyHead(head, 3, 1, 4, 15);
        s.put(head, 0, 0);
      }
      return sealOutline(s);
    };
    const rPic = buildRight(row === 2);
    return row === 2 ? rPic.flip() : rPic;
  }
  return sealOutline(f);
}

// =============== 2. BAC_DIEN.GANH.PNG (192x128) ===============
// Bó lúa gọn 4px chiều ngang (x0..x0+3) để tạo khe hở nền cỏ sắc nét giữa thân và bó lúa,
// đồng thời để mũi nhọn đòn xóc (x=1 và x=22) chọc thò hẳn ra ngoài hai bó lúa!
function drawRiceSheafCompact(layer, x0, cy) {
  // Gốc rạ cắt gọn phía trên (2px ở cy-3, 3px ở cy-2)
  layer.set(x0 + 1, cy - 3, RICE[5]); layer.set(x0 + 2, cy - 3, RICE[3]);
  layer.set(x0, cy - 2, RICE[5]); layer.set(x0 + 1, cy - 2, RICE[4]); layer.set(x0 + 2, cy - 2, RICE[3]); layer.set(x0 + 3, cy - 2, RICE[2]);
  // Eo bó lúa thắt gọn 2px + dây lạt tre xanh nổi bật (cy-1..cy)
  layer.set(x0 + 1, cy - 1, TRE[4]); layer.set(x0 + 2, cy - 1, TRE[2]);
  layer.set(x0 + 1, cy, RICE[4]); layer.set(x0 + 2, cy, RICE[2]);
  // Bông lúa nặng xòe rộng 4px phía dưới (cy+1..cy+4)
  layer.set(x0, cy + 1, RICE[5]); layer.set(x0 + 1, cy + 1, RICE[4]); layer.set(x0 + 2, cy + 1, RICE[3]); layer.set(x0 + 3, cy + 1, RICE[2]);
  layer.set(x0, cy + 2, RICE[4]); layer.set(x0 + 1, cy + 2, RICE[4]); layer.set(x0 + 2, cy + 2, RICE[2]); layer.set(x0 + 3, cy + 2, RICE[1]);
  layer.set(x0, cy + 3, RICE[3]); layer.set(x0 + 1, cy + 3, RICE[2]); layer.set(x0 + 2, cy + 3, RICE[2]); layer.set(x0 + 3, cy + 3, RICE[1]);
  // Tua bông rủ lượn tự nhiên
  layer.set(x0, cy + 4, RICE[2]); layer.set(x0 + 2, cy + 4, RICE[1]); layer.set(x0 + 3, cy + 4, RICE[0]);
  layer.set(x0 + 1, cy + 5, RICE[1]);
}

function drawDonXoc(layer, yPole, tilt = 0) {
  for (let x = 2; x <= 21; x++) {
    const dy = tilt ? Math.round(((x - 11.5) / 10) * tilt) : 0;
    const y = yPole + dy;
    layer.set(x, y, POLE[4]);
    layer.set(x, y + 1, POLE[2]);
  }
  const yL = yPole + (tilt ? Math.round(-tilt) : 0);
  const yR = yPole + (tilt ? Math.round(tilt) : 0);
  // Mũi tre vót nhọn thò rõ ở x=1 và x=22
  layer.set(1, yL, POLE[5]);
  layer.set(22, yR, POLE[3]);
}

function clearOuterArms(p, y0, y1) {
  for (let y = y0; y <= y1; y++) {
    for (let x = 0; x <= 7; x++) {
      const c = p.get(x, y);
      if (c && (c === SH_D || c === SH_M || c === SK_D || c === SK_M || c === SK_L || c === PT_0 || c === O)) p.set(x, y, null);
    }
    for (let x = 16; x <= 23; x++) {
      const c = p.get(x, y);
      if (c && (c === SH_D || c === SH_M || c === SK_D || c === SK_M || c === SK_L || c === PT_0 || c === O)) p.set(x, y, null);
    }
  }
  cleanOrphans(p);
}

function buildGanhFrame(row, col) {
  const base = getFrame(walk, col, row);
  const bob = row <= 1 ? BOB_UD[col] : BOB_LR[col];
  const loadBob = row <= 1 ? BOB_UD[(col + 7) % 8] : BOB_LR[(col + 7) % 8];
  const yPole = 16 + loadBob;

  if (row === 0) {
    // XUỐNG: Hai bó lúa ở x=2..5 và x=18..21, mũi nhọn đòn xóc chọc ra x=1 và x=22,
    // tạo khe thoáng sạch 2px (x=6..7 và x=16..17) giữa thân và hai bó lúa!
    const f = base.crop(0, 0, FW, FH);
    clearOuterArms(f, 18 + bob, 25);
    sealOutline(f);

    const gear = new P(FW, FH);
    drawDonXoc(gear, yPole, 0);
    drawRiceSheafCompact(gear, 2, yPole + 1);
    drawRiceSheafCompact(gear, 18, yPole + 1);
    // Tôn mũi nhọn đòn xóc thò hẳn ra ngoài hai bó lúa
    gear.set(1, yPole, POLE[5]);
    gear.set(22, yPole, POLE[3]);

    const out = new P(FW, FH);
    lay(out, gear);
    // Dán thân gọn gàng (x=8..15) để giữ khe hở cỏ xanh ở x=6..7 và x=16..17!
    for (let y = 0; y < FH; y++) {
      for (let x = 8; x <= 15; x++) {
        const c = f.get(x, y);
        if (c) out.set(x, y, c);
      }
    }
    // Giữ trọn vành nón & mặt (y=0..15)
    for (let y = 0; y <= 15 + Math.max(0, bob); y++) {
      for (let x = 0; x < FW; x++) {
        const c = base.get(x, y);
        if (c) out.set(x, y, c);
      }
    }
    // Hai tay gọn ngay sát vai nắm chặt đòn xóc
    const arms = new P(FW, FH);
    line(arms, 8, 19 + bob, 8, yPole + 1, SH_M, 2);
    arms.rect(7, yPole, 2, 2, SK_L).set(8, yPole + 1, SK_M);
    line(arms, 15, 19 + bob, 15, yPole + 1, SH_D, 2);
    arms.rect(15, yPole, 2, 2, SK_M).set(15, yPole, SK_L);
    lay(out, arms);
    return sealOutline(out);
  } else if (row === 1) {
    // LÊN
    const f = base.crop(0, 0, FW, FH);
    clearOuterArms(f, 18 + bob, 25);
    sealOutline(f);

    const arms = new P(FW, FH);
    line(arms, 8, 19 + bob, 8, yPole + 1, SH_M, 2);
    arms.rect(7, yPole, 2, 2, SK_L);
    line(arms, 15, 19 + bob, 15, yPole + 1, SH_D, 2);
    arms.rect(15, yPole, 2, 2, SK_M);
    lay(f, arms);

    const gear = new P(FW, FH);
    drawDonXoc(gear, yPole, 0);
    drawRiceSheafCompact(gear, 2, yPole + 1);
    drawRiceSheafCompact(gear, 18, yPole + 1);
    gear.set(1, yPole, POLE[5]);
    gear.set(22, yPole, POLE[3]);
    lay(f, gear);

    for (let y = 0; y <= 15 + bob; y++) {
      for (let x = 0; x < FW; x++) {
        const c = base.get(x, y);
        if (c) f.set(x, y, c);
      }
    }
    return sealOutline(f);
  } else {
    // TRÁI (row 2) và PHẢI (row 3)
    const isLeft = row === 2;
    const f = base.crop(0, 0, FW, FH);
    for (let y = 19 + bob; y <= 24 + bob; y++) {
      for (let x = 8; x <= 15; x++) {
        const c = f.get(x, y);
        if (c === SK_D || c === SK_M || c === SK_L) f.set(x, y, SH_M);
      }
    }

    const gear = new P(FW, FH);
    const tilt = isLeft ? 1 : -1;
    drawDonXoc(gear, yPole + 1, tilt);
    drawRiceSheafCompact(gear, 2, yPole + (isLeft ? 2 : 3));
    drawRiceSheafCompact(gear, 18, yPole + (isLeft ? 3 : 2));
    gear.set(1, yPole + 1 - tilt, POLE[5]);
    gear.set(22, yPole + 1 + tilt, POLE[3]);
    lay(f, gear);

    for (let y = 0; y <= 15 + bob; y++) {
      for (let x = 0; x < FW; x++) {
        const c = base.get(x, y);
        if (c) f.set(x, y, c);
      }
    }

    const arm = new P(FW, FH);
    if (isLeft) {
      line(arm, 12, 20 + bob, 9, 20 + bob, SH_D, 2);
      line(arm, 9, 20 + bob, 8, yPole + 2, SH_M, 2);
      arm.rect(7, yPole + 1, 2, 2, SK_L).set(8, yPole + 2, SK_M);
    } else {
      line(arm, 11, 20 + bob, 14, 20 + bob, SH_D, 2);
      line(arm, 14, 20 + bob, 15, yPole + 2, SH_M, 2);
      arm.rect(15, yPole + 1, 2, 2, SK_L).set(16, yPole + 2, SK_M);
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
console.log('bac_dien.lam.cham_ruong:', e1.length ? e1 : 'OK');
console.log('bac_dien.ganh:', e2.length ? e2 : 'OK');

lam.save(path.join(ART_DIR, 'bac_dien.lam.cham_ruong.png'));
ganh.save(path.join(ART_DIR, 'bac_dien.ganh.png'));
console.log('Review lam:', saveReview('bac_dien.lam.cham_ruong', lam, tag));
console.log('Review ganh:', saveReview('bac_dien.ganh', ganh, tag));
