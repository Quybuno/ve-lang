// Vẽ chi_tham.lam.png (48x128: cúi hái rau bỏ giỏ)
// và chi_tham.ganh.png (192x128: đeo gùi mây sau lưng)
const C = require('./chung.js');
const { P, M, O, FW, FH, loadArt, saveArt, getFrame, putFrame, addOutline, lay, clearIf, cleanOrphanOutline, renderReview, validate } = C;

const SHIRT_D = '#5FAE3F', SHIRT_L = '#8CCB4E';
const PANT_D = '#2C222F', PANT_L = '#3B2F42';
const SKIN_D = '#C67C52', SKIN_M = '#EBAC7C', SKIN_L = '#FFD3A6';
const SOLE_D = '#2E1A14', SANDAL = '#835330';

const RAU_0 = M.tre[0], RAU_1 = M.tre[1], RAU_2 = M.tre[2], RAU_3 = M.tre[3], RAU_4 = M.tre[4], RAU_5 = M.tre[5];
const MAY_0 = M.treKho[0], MAY_1 = M.treKho[1], MAY_2 = M.treKho[2], MAY_3 = M.treKho[3], MAY_4 = M.treKho[4], MAY_5 = M.treKho[5];
const GO_1 = M.go[1], GO_2 = M.go[2];

const still = loadArt('chi_tham');
const walk = loadArt('chi_tham.di');

function extractHead(row) {
  const src = getFrame(still, 0, row);
  const h = new P(FW, FH);
  for (let y = 6; y <= 16; y++) {
    for (let x = 0; x < FW; x++) {
      const c = src.get(x, y);
      if (c) h.set(x, y, c);
    }
  }
  return h;
}

function drawGioRau(p, cx, botY, fullExtra = false) {
  const layer = new P(FW, FH);
  for (let dx = -3; dx <= 3; dx++) {
    layer.set(cx + dx, botY - 4, dx < 0 ? RAU_3 : (dx <= 1 ? RAU_2 : RAU_1));
  }
  for (let dx = -2; dx <= 2; dx++) {
    layer.set(cx + dx, botY - 5, dx < 0 ? RAU_4 : (dx === 0 ? RAU_3 : RAU_2));
  }
  if (fullExtra) {
    layer.set(cx - 1, botY - 6, RAU_5);
    layer.set(cx, botY - 6, RAU_4);
    layer.set(cx + 1, botY - 6, RAU_2);
  }
  for (let dx = -3; dx <= 3; dx++) {
    layer.set(cx + dx, botY - 3, dx < 0 ? MAY_5 : (dx <= 1 ? MAY_3 : MAY_2));
  }
  for (let dx = -3; dx <= 3; dx++) {
    layer.set(cx + dx, botY - 2, dx < 0 ? MAY_3 : (dx <= 1 ? MAY_2 : MAY_1));
  }
  for (let dx = -2; dx <= 2; dx++) {
    layer.set(cx + dx, botY - 1, dx < 0 ? MAY_2 : MAY_1);
  }
  for (let dx = -2; dx <= 2; dx++) {
    layer.set(cx + dx, botY, MAY_0);
  }
  lay(p, layer);
}

function drawRauGround(p, cx, botY, picked = false) {
  const layer = new P(FW, FH);
  if (!picked) {
    layer.set(cx - 1, botY - 3, RAU_5).set(cx, botY - 3, RAU_4).set(cx + 1, botY - 3, RAU_3);
    layer.set(cx - 2, botY - 2, RAU_4).set(cx - 1, botY - 2, RAU_3).set(cx, botY - 2, RAU_3).set(cx + 1, botY - 2, RAU_2).set(cx + 2, botY - 2, RAU_1);
    layer.set(cx - 2, botY - 1, RAU_2).set(cx - 1, botY - 1, RAU_2).set(cx, botY - 1, RAU_1).set(cx + 1, botY - 1, RAU_1).set(cx + 2, botY - 1, RAU_0);
    layer.set(cx - 1, botY, RAU_0).set(cx, botY, RAU_0).set(cx + 1, botY, RAU_0);
  } else {
    layer.set(cx - 1, botY - 1, RAU_3).set(cx, botY - 1, RAU_2).set(cx + 1, botY - 1, RAU_1);
    layer.set(cx - 1, botY, RAU_1).set(cx, botY, RAU_0).set(cx + 1, botY, RAU_0);
  }
  lay(p, layer);
}

function drawRauBunch(p, cx, cy) {
  const layer = new P(FW, FH);
  layer.set(cx - 1, cy - 1, RAU_5).set(cx, cy - 1, RAU_4).set(cx + 1, cy - 1, RAU_3);
  layer.set(cx - 2, cy, RAU_4).set(cx - 1, cy, RAU_3).set(cx, cy, RAU_2).set(cx + 1, cy, RAU_2).set(cx + 2, cy, RAU_1);
  layer.set(cx - 1, cy + 1, RAU_2).set(cx, cy + 1, RAU_1).set(cx + 1, cy + 1, RAU_1);
  lay(p, layer);
}

// ========================= 1. chi_tham.lam.png (48x128) =========================
function buildLam() {
  const sheet = new P(FW * 2, FH * 4);

  // --- HÀNG 0: QUAY XUỐNG ---
  for (let col = 0; col < 2; col++) {
    const f = new P(FW, FH);
    const drop = col === 1;
    const hx = drop ? 0 : -1;
    const hy = drop ? 2 : 4;

    const legs = new P(FW, FH);
    legs.rect(6, 25, 3, 4, PANT_L).rect(6, 25, 1, 4, PANT_D);
    legs.rect(12, 25, 3, 4, PANT_L).rect(14, 25, 1, 4, PANT_D);
    legs.rect(6, 29, 3, 1, SKIN_M).rect(6, 30, 3, 1, SANDAL).set(6, 30, SOLE_D);
    legs.rect(12, 29, 3, 1, SKIN_M).rect(12, 30, 3, 1, SANDAL).set(14, 30, SOLE_D);
    lay(f, legs);

    drawRauGround(f, 3, 30, drop);
    drawGioRau(f, 18, 30, drop);

    const torso = new P(FW, FH);
    const tx = 7 + hx, ty = 17 + hy;
    torso.rect(tx, ty, 8, 6, SHIRT_L);
    torso.rect(tx, ty, 8, 1, SHIRT_D);
    torso.rect(tx, ty + 5, 8, 1, SHIRT_D);
    torso.rect(tx, ty + 1, 1, 4, SHIRT_D);
    torso.rect(tx + 7, ty + 1, 1, 4, SHIRT_D);
    lay(f, torso);

    const head = extractHead(0);
    for (let y = 6; y <= 16; y++) for (let x = 0; x < FW; x++) {
      const c = head.get(x, y);
      if (c) f.set(x + hx, y + hy, c);
    }

    if (!drop) {
      // Bàn tay mảnh 2x2 nắm gọn ngọn rau xanh (không thành khối vuông thô!)
      const armL = new P(FW, FH);
      armL.rect(4, 22, 3, 3, SHIRT_L).set(4, 22, SHIRT_D);
      armL.rect(3, 25, 2, 2, SKIN_L).set(4, 26, SKIN_M);
      lay(f, armL);

      const armR = new P(FW, FH);
      armR.rect(14, 22, 2, 3, SHIRT_L).set(15, 22, SHIRT_D);
      armR.rect(14, 24, 2, 2, SKIN_M);
      lay(f, armR);
    } else {
      // Tay trái chống nhẹ lên hông tự nhiên, tay phải thả nắm rau xanh vào giỏ
      const armL = new P(FW, FH);
      armL.rect(5, 20, 2, 2, SHIRT_L).set(5, 20, SHIRT_D);
      armL.rect(4, 21, 2, 2, SHIRT_L);
      armL.rect(5, 23, 2, 2, SKIN_L).set(6, 24, SKIN_M);
      lay(f, armL);

      drawRauBunch(f, 19, 22);
      const armR = new P(FW, FH);
      armR.rect(14, 20, 3, 2, SHIRT_L).set(16, 20, SHIRT_D);
      armR.rect(16, 20, 3, 2, SKIN_L).set(18, 21, SKIN_M);
      lay(f, armR);
    }

    addOutline(f);
    putFrame(sheet, f, col, 0);
  }

  // --- HÀNG 1: QUAY LÊN ---
  for (let col = 0; col < 2; col++) {
    const f = new P(FW, FH);
    const drop = col === 1;
    const hx = drop ? 0 : -1;
    const hy = drop ? 2 : 4;

    drawRauGround(f, 3, 30, drop);
    drawGioRau(f, 18, 30, drop);

    const legs = new P(FW, FH);
    legs.rect(6, 25, 3, 4, PANT_L).rect(6, 25, 1, 4, PANT_D);
    legs.rect(12, 25, 3, 4, PANT_L).rect(14, 25, 1, 4, PANT_D);
    legs.rect(6, 29, 3, 1, SKIN_M).rect(6, 30, 3, 1, SANDAL).set(6, 30, SOLE_D);
    legs.rect(12, 29, 3, 1, SKIN_M).rect(12, 30, 3, 1, SANDAL).set(14, 30, SOLE_D);
    lay(f, legs);

    const torso = new P(FW, FH);
    const tx = 7 + hx, ty = 17 + hy;
    torso.rect(tx, ty, 8, 6, SHIRT_L);
    torso.rect(tx, ty, 8, 1, SHIRT_D);
    torso.rect(tx, ty + 5, 8, 1, SHIRT_D);
    torso.rect(tx + 3, ty + 2, 2, 3, SHIRT_D);
    lay(f, torso);

    if (!drop) {
      const armL = new P(FW, FH);
      armL.rect(4, 22, 3, 3, SHIRT_L).set(4, 22, SHIRT_D);
      armL.rect(3, 25, 2, 2, SKIN_M);
      lay(f, armL);

      const armR = new P(FW, FH);
      armR.rect(14, 22, 2, 3, SHIRT_D);
      lay(f, armR);
    } else {
      const armL = new P(FW, FH);
      armL.rect(5, 20, 2, 2, SHIRT_D);
      armL.rect(4, 21, 2, 2, SHIRT_D);
      armL.rect(5, 23, 2, 2, SKIN_M);
      lay(f, armL);

      drawRauBunch(f, 19, 22);
      const armR = new P(FW, FH);
      armR.rect(14, 20, 3, 2, SHIRT_L).set(16, 20, SHIRT_D);
      armR.rect(16, 20, 3, 2, SKIN_M);
      lay(f, armR);
    }

    const head = extractHead(1);
    for (let y = 6; y <= 16; y++) for (let x = 0; x < FW; x++) {
      const c = head.get(x, y);
      if (c) f.set(x + hx, y + hy, c);
    }

    addOutline(f);
    putFrame(sheet, f, col, 1);
  }

  // --- HÀNG 3: QUAY PHẢI & HÀNG 2: QUAY TRÁI ---
  for (const row of [3, 2]) {
    const faceRight = row === 3;
    for (let col = 0; col < 2; col++) {
      const f = new P(FW, FH);
      const drop = col === 1;

      // Khóm rau tươi rậm rõ dưới đất ở x=13, giỏ rau đầy ở x=19
      drawRauGround(f, 13, 30, drop);
      drawGioRau(f, 19, 30, drop);

      const backLeg = new P(FW, FH);
      const frontLeg = new P(FW, FH);
      if (!drop) {
        backLeg.rect(3, 24, 3, 5, PANT_D).set(3, 29, SKIN_D).rect(2, 30, 3, 1, SOLE_D);
        frontLeg.rect(7, 24, 3, 5, PANT_L).rect(7, 24, 1, 5, PANT_D).rect(8, 29, 2, 1, SKIN_M).rect(7, 30, 4, 1, SANDAL).set(7, 30, SOLE_D);
      } else {
        backLeg.rect(4, 24, 3, 5, PANT_D).set(4, 29, SKIN_D).rect(3, 30, 3, 1, SOLE_D);
        frontLeg.rect(8, 24, 3, 5, PANT_L).rect(8, 24, 1, 5, PANT_D).rect(9, 29, 2, 1, SKIN_M).rect(8, 30, 4, 1, SANDAL).set(8, 30, SOLE_D);
      }
      lay(f, backLeg);
      lay(f, frontLeg);

      // Tay xa gọn sau thân (không vướng khoảng trống dưới khuỷu tay gần!)
      if (!drop) {
        const farArm = new P(FW, FH);
        farArm.rect(10, 23, 3, 2, SHIRT_D).rect(12, 25, 2, 2, SKIN_D);
        lay(f, farArm);
      }

      const torso = new P(FW, FH);
      const ty = drop ? 19 : 20;
      for (let r = 0; r < 6; r++) {
        const lean = drop ? Math.floor((5 - r) * 0.5) : Math.floor((5 - r) * 0.9);
        const bx = (drop ? 5 : 4) + lean;
        torso.rect(bx, ty + r, 6, 1, SHIRT_L);
        torso.set(bx, ty + r, SHIRT_D);
        if (r === 5) torso.rect(bx, ty + r, 6, 1, SHIRT_D);
      }
      lay(f, torso);

      const head = extractHead(3);
      const hx = drop ? -1 : 0;
      const hy = drop ? 2 : 4;
      for (let y = 6; y <= 16; y++) for (let x = 0; x < FW; x++) {
        const c = head.get(x, y);
        if (c) f.set(x + hx, y + hy, c);
      }

      if (!drop) {
        const nearArm = new P(FW, FH);
        nearArm.rect(9, 21, 3, 3, SHIRT_L).set(9, 21, SHIRT_D);
        nearArm.rect(11, 24, 2, 2, SHIRT_L);
        nearArm.rect(12, 26, 2, 2, SKIN_L).set(13, 27, SKIN_M);
        lay(f, nearArm);
      } else {
        drawRauBunch(f, 19, 22);
        const nearArm = new P(FW, FH);
        nearArm.rect(10, 20, 3, 2, SHIRT_L).set(10, 20, SHIRT_D);
        nearArm.rect(12, 21, 3, 2, SHIRT_L).set(12, 22, SHIRT_D);
        nearArm.rect(15, 20, 2, 2, SHIRT_L);
        nearArm.rect(17, 20, 2, 2, SKIN_L).set(18, 21, SKIN_M);
        lay(f, nearArm);
      }

      addOutline(f);
      putFrame(sheet, faceRight ? f : f.flip(), col, row);
    }
  }

  saveArt(sheet, 'chi_tham.lam');
}

// ========================= 2. chi_tham.ganh.png (192x128) =========================
const BOB = [0, 1, 0, -1];

// Gùi mây nhìn sau lưng cân đối tuyệt đối quanh tâm thân x=11.5 (x=7..16, rộng 10px)
function drawGuiBack(p, topY) {
  const layer = new P(FW, FH);
  const h = 10;
  for (let r = 0; r < h; r++) {
    const xL = r <= 1 ? 7 : (r <= 5 ? 8 : 9);
    const xR = r <= 1 ? 16 : (r <= 5 ? 15 : 14);
    for (let x = xL; x <= xR; x++) {
      const y = topY + r;
      let c;
      if (r === 0) {
        c = x <= 11 ? MAY_5 : (x <= 13 ? MAY_4 : MAY_2);
      } else if (r === 1) {
        c = (x === xL || x === xR) ? MAY_2 : (x <= 11 ? GO_2 : GO_1);
      } else if (r === 2) {
        c = x <= 11 ? MAY_4 : (x <= 13 ? MAY_3 : MAY_1);
      } else if (r === h - 1) {
        c = x <= 11 ? MAY_2 : MAY_1;
      } else {
        const band = (r % 2 === 0);
        const rib = (x === 10 || x === 13);
        if (rib) c = x <= 11 ? MAY_2 : MAY_0;
        else if (x <= 9) c = band ? MAY_4 : MAY_3;
        else if (x <= 12) c = band ? MAY_3 : MAY_2;
        else c = band ? MAY_2 : MAY_1;
      }
      layer.set(x, y, c);
    }
  }
  lay(p, layer);
}

function drawGuiSide(p, backX, topY) {
  const layer = new P(FW, FH);
  const h = 10;
  for (let r = 0; r < h; r++) {
    const xL = r === 0 ? backX - 1 : (r <= 2 ? backX : (r <= 6 ? backX + 1 : backX + 2));
    const xR = backX + 6;
    for (let x = xL; x <= xR; x++) {
      const y = topY + r;
      let c;
      if (r === 0) {
        c = x <= backX + 2 ? MAY_5 : MAY_3;
      } else if (r === 1) {
        c = (x === xL || x === xR) ? MAY_2 : GO_1;
      } else if (r === 2) {
        c = x <= backX + 3 ? MAY_4 : MAY_2;
      } else if (r === h - 1) {
        c = x <= backX + 4 ? MAY_2 : MAY_1;
      } else {
        const band = (r % 2 === 0);
        const rib = (x === backX + 3);
        if (rib) c = MAY_1;
        else if (x <= backX + 2) c = band ? MAY_4 : MAY_3;
        else if (x <= backX + 4) c = band ? MAY_3 : MAY_2;
        else c = band ? MAY_2 : MAY_1;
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
        const saved = f.crop(0, 0, FW, FH);
        clearIf(saved, 4, 18, 7, 25, () => true);
        clearIf(saved, 16, 18, 19, 25, () => true);
        cleanOrphanOutline(saved);

        const out = new P(FW, FH);
        // Cân đối tuyệt đối quanh tâm thân x=11.5: mép trái x=5..7, mép phải x=16..18!
        const gTop = 16 + delayBob;
        const guiBehind = new P(FW, FH);
        for (let r = 0; r < 9; r++) {
          const inset = r <= 1 ? 0 : (r <= 5 ? 1 : 2);
          const xL = 5 + inset, xR = 18 - inset;
          const band = (r % 2 === 0);
          for (let x = xL; x <= 7; x++) {
            guiBehind.set(x, gTop + r, r === 0 ? MAY_5 : (r === 1 ? MAY_3 : (band ? MAY_4 : MAY_3)));
          }
          for (let x = 16; x <= xR; x++) {
            guiBehind.set(x, gTop + r, r === 0 ? MAY_3 : (r === 1 ? MAY_1 : (band ? MAY_2 : MAY_1)));
          }
        }
        lay(out, guiBehind);
        out.put(saved, 0, 0);

        // Hai dây quai mây mảnh 1px thanh thoát rõ trên nền áo xanh mạ!
        const yS = 17 + bob;
        for (let r = 0; r < 6; r++) {
          out.set(9, yS + r, r % 2 === 0 ? MAY_5 : MAY_4);
          out.set(14, yS + r, r % 2 === 0 ? MAY_4 : MAY_3);
        }

        // Hai tay gọn nắm quai mây trước ngực
        const arms = new P(FW, FH);
        arms.rect(6, 19 + bob, 2, 4, SHIRT_L).set(6, 19 + bob, SHIRT_D);
        arms.rect(7, 21 + bob, 2, 2, SHIRT_L);
        arms.rect(8, 21 + bob, 2, 2, SKIN_L).set(9, 22 + bob, SKIN_M);

        arms.rect(16, 19 + bob, 2, 4, SHIRT_L).set(17, 19 + bob, SHIRT_D);
        arms.rect(15, 21 + bob, 2, 2, SHIRT_L);
        arms.rect(14, 21 + bob, 2, 2, SKIN_L).set(14, 22 + bob, SKIN_M);
        lay(out, arms);

        addOutline(out);
        putFrame(sheet, out, k, row);
      } else if (row === 1) {
        const savedHead = f.crop(0, 0, FW, 16);
        clearIf(f, 4, 18, 7, 25, () => true);
        clearIf(f, 16, 18, 19, 25, () => true);
        cleanOrphanOutline(f);

        const arms = new P(FW, FH);
        arms.rect(5, 19 + bob, 2, 3, SHIRT_L).set(5, 19 + bob, SHIRT_D);
        arms.rect(17, 19 + bob, 2, 3, SHIRT_L).set(18, 19 + bob, SHIRT_D);
        lay(f, arms);

        // Gùi mây cân đối x=7..16, đồng bộ mượt với thân
        drawGuiBack(f, 16 + bob);

        for (let y = 0; y <= 15 + bob; y++) {
          for (let x = 0; x < FW; x++) {
            const c = savedHead.get(x, y);
            if (c) f.set(x, y, c);
          }
        }

        addOutline(f);
        putFrame(sheet, f, k, row);
      } else {
        const base = row === 3 ? f : f.flip();
        const savedHead = base.crop(0, 0, FW, 17);

        clearIf(base, 5, 18, 9, 25, (c) => c === SHIRT_D || c === SHIRT_L || c === SKIN_D || c === SKIN_M || c === SKIN_L);
        clearIf(base, 14, 18, 19, 25, (c) => c === SHIRT_D || c === SHIRT_L || c === SKIN_D || c === SKIN_M || c === SKIN_L);
        cleanOrphanOutline(base);

        for (let y = 18 + bob; y <= 23 + bob; y++) {
          for (let x = 9; x <= 14; x++) {
            const c = base.get(x, y);
            if (!c || c === SKIN_L || c === SKIN_M || c === SKIN_D) {
              base.set(x, y, x <= 10 ? SHIRT_D : SHIRT_L);
            }
          }
        }

        drawGuiSide(base, 3, 15 + delayBob);

        base.set(9, 17 + bob, MAY_5);
        base.set(10, 18 + bob, MAY_5);
        base.set(11, 18 + bob, MAY_4);
        base.set(12, 19 + bob, MAY_5);
        base.set(12, 20 + bob, MAY_3);
        base.set(11, 21 + bob, MAY_2);

        base.put(savedHead, 0, 0);

        const nearArm = new P(FW, FH);
        nearArm.rect(9, 19 + bob, 2, 3, SHIRT_L).set(9, 19 + bob, SHIRT_D);
        nearArm.rect(10, 21 + bob, 3, 2, SHIRT_L).set(10, 22 + bob, SHIRT_D);
        nearArm.rect(13, 20 + bob, 2, 2, SKIN_L).set(14, 21 + bob, SKIN_M);
        lay(base, nearArm);

        addOutline(base);
        putFrame(sheet, row === 3 ? base : base.flip(), k, row);
      }
    }
  }

  saveArt(sheet, 'chi_tham.ganh');
}

buildLam();
buildGanh();

const lamIssues = validate('chi_tham', 'lam');
const ganhIssues = validate('chi_tham', 'ganh', [], { noHigherThanHead: true, headTol: 1 });
console.log('chi_tham.lam issues:', lamIssues.length ? lamIssues : 'OK');
console.log('chi_tham.ganh issues:', ganhIssues.length ? ganhIssues : 'OK');
console.log('Review lam:', renderReview('chi_tham', 'lam', 'r3'));
console.log('Review ganh:', renderReview('chi_tham', 'ganh', 'r3'));
