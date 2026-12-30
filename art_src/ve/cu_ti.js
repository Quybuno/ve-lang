// Vẽ cu_ti.lam.png (48x128: giật dây diều)
// và cu_ti.ganh.png (192x128: ôm khư khư cái giỏ to quá người)
const C = require('./chung.js');
const { P, M, O, FW, FH, loadArt, saveArt, getFrame, putFrame, addOutline, lay, line, clearIf, cleanOrphanOutline, renderReview, validate } = C;

const SHIRT_D = '#BC8428', SHIRT_L = '#DDAA38';
const SHORT_D = '#2D4167', SHORT_L = '#3F5A8C';
const SKIN_D = '#C67C52', SKIN_M = '#EBAC7C', SKIN_L = '#FFD3A6';
const WHITE = '#FFFBEA';
const SOLE_D = '#2E1A14', SANDAL = '#835330';

const TRE_0 = M.treKho[0], TRE_1 = M.treKho[1], TRE_2 = M.treKho[2], TRE_3 = M.treKho[3], TRE_4 = M.treKho[4], TRE_5 = M.treKho[5];
const ROM_2 = M.tranh[2], ROM_3 = M.tranh[3], ROM_4 = M.tranh[4], ROM_5 = M.tranh[5];

const still = loadArt('cu_ti');
const walk = loadArt('cu_ti.di');

function extractHead(row) {
  const src = getFrame(still, 0, row);
  const h = new P(FW, FH);
  for (let y = 11; y <= 21; y++) {
    for (let x = 0; x < FW; x++) {
      const c = src.get(x, y);
      if (c) h.set(x, y, c);
    }
  }
  return h;
}

// Diều giấy hình thoi sắc cạnh nghiêng 45° kèm đuôi lụa mảnh phất bay (tách nét cả trên bóng đen!)
function drawDiamondKite(p, cx, cy, tugged) {
  const layer = new P(FW, FH);
  // Hình thoi 5x5 cân đối, xương chữ thập tre rõ
  const pts = [
    [0, -2, WHITE],
    [-1, -1, WHITE], [0, -1, TRE_3], [1, -1, ROM_5],
    [-2, 0, WHITE], [-1, 0, TRE_3], [0, 0, TRE_2], [1, 0, ROM_4], [2, 0, ROM_3],
    [-1, 1, ROM_4], [0, 1, TRE_2], [1, 1, ROM_3],
    [0, 2, ROM_2],
  ];
  for (const [dx, dy, c] of pts) {
    layer.set(cx + dx, cy + dy, c);
  }
  lay(p, layer);

  // Đuôi diều mảnh 1px uốn sóng (dùng O + nơ giấy sáng nhỏ, tạo dáng thanh thoát không bị cục!)
  if (!tugged) {
    p.set(cx + 1, cy + 3, O);
    p.set(cx + 2, cy + 4, O);
    p.set(cx + 3, cy + 4, O);
    p.set(cx + 3, cy + 5, O);
    p.set(cx + 2, cy + 6, O);
    // Nơ giấy nhỏ sáng nằm kẹp trong nét mảnh
    p.set(cx + 2, cy + 3, O);
  } else {
    // Giật căng: đuôi quất ngang bay vút sang phải!
    p.set(cx + 1, cy + 2, O);
    p.set(cx + 2, cy + 2, O);
    p.set(cx + 3, cy + 1, O);
    p.set(cx + 4, cy + 1, O);
    p.set(cx + 4, cy + 2, O);
  }
}

// Ống tre quấn dây diều (sáng trắng rõ cuộn dây giữa hai đầu tre)
function drawSpool(p, x, y) {
  const layer = new P(FW, FH);
  layer.set(x, y, TRE_3).set(x, y + 1, TRE_1);
  layer.set(x + 1, y, WHITE).set(x + 1, y + 1, ROM_5);
  layer.set(x + 2, y, TRE_2).set(x + 2, y + 1, TRE_0);
  lay(p, layer);
}

// ========================= 1. cu_ti.lam.png (48x128) =========================
function buildLam() {
  const sheet = new P(FW * 2, FH * 4);

  // --- HÀNG 0: QUAY XUỐNG ---
  for (let col = 0; col < 2; col++) {
    const f = new P(FW, FH);
    const tug = col === 1;
    const bx = tug ? -3 : -2;
    const by = tug ? 1 : 0;

    // Diều ở góc trên-phải, dây căng chéo 45° rõ rệt ở cả 2 khung!
    const kiteX = tug ? 17 : 18;
    const kiteY = tug ? 4 : 3;
    const handX = tug ? 11 : 14;
    const handY = tug ? 23 : 19;
    line(f, handX, handY, kiteX - 1, kiteY + 1, O);
    drawDiamondKite(f, kiteX, kiteY, tug);

    const legs = new P(FW, FH);
    if (!tug) {
      legs.rect(5, 26, 4, 2, SHORT_L).set(5, 26, SHORT_D);
      legs.rect(11, 26, 4, 2, SHORT_L).set(14, 26, SHORT_D);
      legs.rect(6, 28, 2, 1, SKIN_M).rect(5, 29, 3, 2, SANDAL).set(5, 30, SOLE_D);
      legs.rect(12, 28, 2, 1, SKIN_M).rect(12, 29, 3, 2, SANDAL).set(14, 30, SOLE_D);
    } else {
      legs.rect(4, 26, 4, 2, SHORT_L).set(4, 26, SHORT_D);
      legs.rect(11, 26, 4, 2, SHORT_L).set(14, 26, SHORT_D);
      legs.rect(4, 28, 2, 1, SKIN_M).rect(3, 29, 3, 2, SANDAL).set(3, 30, SOLE_D);
      legs.rect(13, 28, 2, 1, SKIN_M).rect(13, 29, 4, 2, SANDAL).set(16, 30, SOLE_D);
    }
    lay(f, legs);

    const torso = new P(FW, FH);
    const tx = 8 + bx, ty = 21 + by;
    torso.rect(tx, ty, 8, 5, SHIRT_L);
    torso.rect(tx, ty, 8, 1, SHIRT_D);
    torso.rect(tx, ty + 4, 8, 1, SHIRT_D);
    torso.rect(tx + 3, ty + 1, 1, 3, SHIRT_D);
    lay(f, torso);

    const head = extractHead(0);
    for (let y = 11; y <= 21; y++) for (let x = 0; x < FW; x++) {
      const c = head.get(x, y);
      if (c) f.set(x + bx, y + by, c);
    }

    if (!tug) {
      const armL = new P(FW, FH);
      armL.rect(3, 21, 3, 3, SHIRT_L).set(3, 21, SHIRT_D);
      armL.rect(4, 23, 2, 2, SKIN_L);
      lay(f, armL);
      drawSpool(f, 5, 23);

      const armR = new P(FW, FH);
      armR.rect(13, 21, 2, 2, SHIRT_L).set(14, 21, SHIRT_D);
      armR.rect(14, 19, 2, 2, SKIN_L).set(15, 20, SKIN_M);
      lay(f, armR);
    } else {
      const armL = new P(FW, FH);
      armL.rect(2, 22, 3, 3, SHIRT_L).set(2, 22, SHIRT_D);
      armL.rect(3, 24, 3, 2, SKIN_L);
      lay(f, armL);
      drawSpool(f, 4, 24);

      const armR = new P(FW, FH);
      armR.rect(11, 22, 3, 2, SHIRT_L).set(13, 22, SHIRT_D);
      armR.rect(10, 23, 3, 2, SKIN_L).set(12, 24, SKIN_M);
      lay(f, armR);
    }

    addOutline(f);
    putFrame(sheet, f, col, 0);
  }

  // --- HÀNG 1: QUAY LÊN ---
  for (let col = 0; col < 2; col++) {
    const f = new P(FW, FH);
    const tug = col === 1;
    const bx = tug ? -3 : -2;
    const by = tug ? 1 : 0;

    const kiteX = tug ? 17 : 18;
    const kiteY = tug ? 4 : 3;
    const handX = tug ? 12 : 15;
    const handY = tug ? 23 : 18;
    line(f, handX, handY, kiteX - 1, kiteY + 1, O);
    drawDiamondKite(f, kiteX, kiteY, tug);

    const legs = new P(FW, FH);
    if (!tug) {
      legs.rect(5, 26, 4, 2, SHORT_L).set(5, 26, SHORT_D);
      legs.rect(11, 26, 4, 2, SHORT_L).set(14, 26, SHORT_D);
      legs.rect(6, 28, 2, 1, SKIN_M).rect(5, 29, 3, 2, SANDAL).set(5, 30, SOLE_D);
      legs.rect(12, 28, 2, 1, SKIN_M).rect(12, 29, 3, 2, SANDAL).set(14, 30, SOLE_D);
    } else {
      legs.rect(4, 26, 4, 2, SHORT_L).set(4, 26, SHORT_D);
      legs.rect(11, 26, 4, 2, SHORT_L).set(14, 26, SHORT_D);
      legs.rect(4, 28, 2, 1, SKIN_M).rect(3, 29, 3, 2, SANDAL).set(3, 30, SOLE_D);
      legs.rect(13, 28, 2, 1, SKIN_M).rect(13, 29, 4, 2, SANDAL).set(16, 30, SOLE_D);
    }
    lay(f, legs);

    const torso = new P(FW, FH);
    const tx = 8 + bx, ty = 21 + by;
    torso.rect(tx, ty, 8, 5, SHIRT_L);
    torso.rect(tx, ty, 8, 1, SHIRT_D);
    torso.rect(tx, ty + 4, 8, 1, SHIRT_D);
    lay(f, torso);

    const armL = new P(FW, FH);
    armL.rect(tx - 3, ty + 1, 3, 3, SHIRT_D);
    armL.rect(tx - 3, ty + 4, 2, 2, SKIN_M);
    lay(f, armL);
    drawSpool(f, Math.max(1, tx - 3), ty + 3);

    const armR = new P(FW, FH);
    if (!tug) {
      armR.rect(13, 20, 2, 2, SHIRT_L).set(14, 20, SHIRT_D);
      armR.rect(14, 18, 2, 2, SKIN_M).set(14, 18, SKIN_L);
    } else {
      armR.rect(12, 22, 3, 2, SHIRT_L).set(14, 22, SHIRT_D);
      armR.rect(12, 23, 2, 2, SKIN_M);
    }
    lay(f, armR);

    const head = extractHead(1);
    for (let y = 11; y <= 21; y++) for (let x = 0; x < FW; x++) {
      const c = head.get(x, y);
      if (c) f.set(x + bx, y + by, c);
    }

    addOutline(f);
    putFrame(sheet, f, col, 1);
  }

  // --- HÀNG 3: QUAY PHẢI & HÀNG 2: QUAY TRÁI ---
  for (const row of [3, 2]) {
    const faceRight = row === 3;
    for (let col = 0; col < 2; col++) {
      const f = new P(FW, FH);
      const tug = col === 1;

      const kiteX = tug ? 17 : 18;
      const kiteY = tug ? 4 : 3;
      const pullX = tug ? 11 : 15;
      const pullY = tug ? 23 : 20;
      line(f, pullX, pullY, kiteX - 1, kiteY + 1, O);
      drawDiamondKite(f, kiteX, kiteY, tug);

      const backLeg = new P(FW, FH);
      const frontLeg = new P(FW, FH);
      if (!tug) {
        backLeg.rect(5, 26, 3, 2, SHORT_D).rect(5, 28, 2, 1, SKIN_D).rect(4, 29, 3, 2, SOLE_D);
        frontLeg.rect(9, 26, 3, 2, SHORT_L).rect(9, 28, 2, 1, SKIN_M).rect(9, 29, 4, 2, SANDAL).set(9, 30, SOLE_D);
      } else {
        backLeg.rect(3, 26, 3, 2, SHORT_D).rect(3, 28, 2, 1, SKIN_D).rect(2, 29, 3, 2, SOLE_D);
        frontLeg.rect(9, 26, 4, 2, SHORT_L).rect(11, 28, 2, 1, SKIN_M).rect(11, 29, 4, 2, SANDAL).set(11, 30, SOLE_D);
      }
      lay(f, backLeg);
      lay(f, frontLeg);

      const farArm = new P(FW, FH);
      if (!tug) {
        farArm.rect(11, 21, 3, 2, SHIRT_D).rect(14, 20, 2, 2, SKIN_D);
      } else {
        farArm.rect(9, 22, 3, 2, SHIRT_D).rect(11, 22, 2, 2, SKIN_D);
      }
      lay(f, farArm);

      const torso = new P(FW, FH);
      const ty = tug ? 22 : 21;
      for (let r = 0; r < 5; r++) {
        const bx = tug ? (4 + Math.floor(r * 0.45)) : (6 + Math.floor((4 - r) * 0.25));
        torso.rect(bx, ty + r, 5, 1, SHIRT_L);
        torso.set(bx, ty + r, SHIRT_D);
        if (r === 4) torso.rect(bx, ty + r, 5, 1, SHIRT_D);
      }
      lay(f, torso);

      const head = extractHead(3);
      const hx = tug ? -5 : -3;
      const hy = tug ? 1 : 0;
      for (let y = 11; y <= 21; y++) for (let x = 0; x < FW; x++) {
        const c = head.get(x, y);
        if (c) f.set(x + hx, y + hy, c);
      }

      const nearArm = new P(FW, FH);
      if (!tug) {
        nearArm.rect(9, 22, 4, 2, SHIRT_L).set(9, 23, SHIRT_D);
        nearArm.rect(13, 21, 2, 2, SKIN_L).set(14, 22, SKIN_M);
        lay(f, nearArm);
        drawSpool(f, 15, 20);
      } else {
        nearArm.rect(5, 22, 4, 2, SHIRT_L).set(5, 23, SHIRT_D);
        nearArm.rect(9, 23, 3, 2, SKIN_L).set(11, 24, SKIN_M);
        lay(f, nearArm);
        drawSpool(f, 10, 22);
      }

      addOutline(f);
      putFrame(sheet, faceRight ? f : f.flip(), col, row);
    }
  }

  saveArt(sheet, 'cu_ti.lam');
}

// ========================= 2. cu_ti.ganh.png (192x128) =========================
const BOB = [0, 1, 0, -1];

function drawBigBasket(p, cx, topY, halfW = 6, h = 6, roundFront = false) {
  const layer = new P(FW, FH);
  for (let r = 0; r < h; r++) {
    let wL = halfW, wR = halfW;
    if (r === 0) { wL = halfW; wR = halfW; }
    else if (r === h - 1) { wL = halfW - 2; wR = halfW - 2; }
    else if (r === h - 2) { wL = halfW - 1; wR = halfW - 1; }
    else if (roundFront && r >= 1 && r <= h - 3) { wR = halfW + 1; }

    for (let dx = -wL; dx <= wR; dx++) {
      const x = cx + dx, y = topY + r;
      let c;
      if (r === 0) {
        c = dx < 0 ? TRE_5 : (dx < Math.floor(wR / 2) ? TRE_4 : TRE_2);
      } else if (r === 1) {
        c = dx < 0 ? TRE_2 : TRE_1;
      } else if (r === h - 1) {
        c = TRE_0;
      } else {
        const band = (r % 2 === 0);
        const rib = ((dx + 12) % 3 === 0);
        if (dx <= -Math.floor(wL / 2)) {
          c = rib ? TRE_3 : (band ? TRE_4 : TRE_3);
        } else if (dx <= 1) {
          c = rib ? TRE_2 : (band ? TRE_3 : TRE_2);
        } else {
          c = rib ? TRE_0 : (band ? TRE_2 : TRE_1);
        }
      }
      layer.set(x, y, c);
    }
  }
  lay(p, layer);
}

function buildGanh() {
  const sheet = new P(FW * 8, FH * 4);

  for (let row = 0; row < 4; row++) {
    for (let k = 0; k < 8; k++) {
      const f = getFrame(walk, k, row);
      const bob = BOB[k % 4];
      const delayBob = Math.min(bob + 1, Math.max(bob - 1, BOB[(k + 3) % 4]));

      if (row === 0) {
        clearIf(f, 3, 21, 7, 27, () => true);
        clearIf(f, 16, 21, 20, 27, () => true);
        cleanOrphanOutline(f);

        // Giỏ luôn thấp dưới cằm (22 + bob -> không bao giờ che má/mắt, vẫn to rộng quá người và để lộ quần đùi xanh!)
        const bTop = 21 + Math.max(bob, delayBob);
        drawBigBasket(f, 12, bTop, 6, 6, false);

        const arms = new P(FW, FH);
        arms.rect(4, 22 + bob, 2, 3, SHIRT_L).set(4, 22 + bob, SHIRT_D);
        arms.rect(5, bTop + 2, 2, 2, SKIN_L).set(6, bTop + 3, SKIN_M);
        arms.rect(18, 22 + bob, 2, 3, SHIRT_L).set(19, 22 + bob, SHIRT_D);
        arms.rect(17, bTop + 2, 2, 2, SKIN_L).set(17, bTop + 3, SKIN_M);
        lay(f, arms);
      } else if (row === 1) {
        clearIf(f, 3, 21, 7, 27, () => true);
        clearIf(f, 16, 21, 20, 27, () => true);
        cleanOrphanOutline(f);

        const bTop = 21 + Math.max(bob, delayBob);
        const backCopy = f.crop(0, 0, FW, FH);
        const basketSide = new P(FW, FH);
        for (let r = 0; r < 6; r++) {
          const shrink = r === 5 ? 2 : (r === 4 ? 1 : 0);
          const xL = 3 + shrink, xR = 20 - shrink;
          for (let x = xL; x <= 7; x++) {
            const band = (r % 2 === 0);
            basketSide.set(x, bTop + r, r === 0 ? (x === xL ? TRE_3 : TRE_5) : (r === 1 ? TRE_2 : (band ? TRE_3 : TRE_2)));
          }
          for (let x = 16; x <= xR; x++) {
            const band = (r % 2 === 0);
            basketSide.set(x, bTop + r, r === 0 ? (x === xR ? TRE_1 : TRE_3) : (r === 1 ? TRE_1 : (band ? TRE_2 : TRE_1)));
          }
        }
        lay(f, basketSide);
        f.put(backCopy, 0, 0);

        const arms = new P(FW, FH);
        arms.rect(5, 22 + bob, 3, 2, SHIRT_L).set(5, 23 + bob, SHIRT_D);
        arms.rect(16, 22 + bob, 3, 2, SHIRT_L).set(18, 23 + bob, SHIRT_D);
        lay(f, arms);
      } else {
        const base = row === 3 ? f : f.flip();
        const savedHead = base.crop(0, 10, FW, 12);

        clearIf(base, 5, 21, 9, 27, (c) => c === SHIRT_D || c === SHIRT_L || c === SKIN_D || c === SKIN_M || c === SKIN_L);
        clearIf(base, 14, 21, 20, 27, (c) => c === SHIRT_D || c === SHIRT_L || c === SKIN_D || c === SKIN_M || c === SKIN_L);
        cleanOrphanOutline(base);

        for (let y = 22 + bob; y <= 25 + bob; y++) {
          for (let x = 8; x <= 13; x++) {
            const c = base.get(x, y);
            if (!c || c === SKIN_L || c === SKIN_M || c === SKIN_D) {
              base.set(x, y, x <= 9 ? SHIRT_D : SHIRT_L);
            }
          }
        }

        base.put(savedHead, 0, 10);

        const bTop = 20 + delayBob;
        drawBigBasket(base, 17, bTop, 4, 7, true);

        // Tay gần ôm vòng mềm (khuỷu trễ xuống rồi cẳng tay ôm nâng bụng giỏ, không thẳng đơ!)
        const nearArm = new P(FW, FH);
        nearArm.rect(9, 22 + bob, 3, 2, SHIRT_L).set(9, 23 + bob, SHIRT_D);
        nearArm.rect(11, 23 + bob, 3, 2, SHIRT_L).set(11, 24 + bob, SHIRT_D);
        nearArm.rect(14, 23 + delayBob, 3, 2, SKIN_L).set(16, 24 + delayBob, SKIN_M);
        lay(base, nearArm);

        addOutline(base);
        putFrame(sheet, row === 3 ? base : base.flip(), k, row);
        continue;
      }

      addOutline(f);
      putFrame(sheet, f, k, row);
    }
  }

  saveArt(sheet, 'cu_ti.ganh');
}

buildLam();
buildGanh();

const lamIssues = validate('cu_ti', 'lam');
const ganhIssues = validate('cu_ti', 'ganh', [], { noHigherThanHead: true, headTol: 1 });
console.log('cu_ti.lam issues:', lamIssues.length ? lamIssues : 'OK');
console.log('cu_ti.ganh issues:', ganhIssues.length ? ganhIssues : 'OK');
console.log('Review lam:', renderReview('cu_ti', 'lam', 'r3'));
console.log('Review ganh:', renderReview('cu_ti', 'ganh', 'r3'));
