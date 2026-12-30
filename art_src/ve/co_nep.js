// Vẽ co_nep.lam.png (48x128: quấy nồi đất bằng đũa cả)
// và co_nep.ganh.png (192x128: đội mẹt, cắp rổ bát bên hông)
const C = require('./chung.js');
const { P, M, O, FW, FH, loadArt, saveArt, getFrame, putFrame, addOutline, lay, line, clearIf, cleanOrphanOutline, renderReview, validate } = C;

const SHIRT_D = '#2D4167', SHIRT_L = '#3F5A8C';
const PANT_D = '#2C222F', PANT_L = '#3B2F42';
const SKIN_D = '#C67C52', SKIN_M = '#EBAC7C', SKIN_L = '#FFD3A6';
const APRON_L = '#F1E9CB', APRON_D = '#B8AA8B';
const FOOT_D = '#47291B';

const POT_0 = '#813322', POT_1 = '#A7472B', POT_2 = '#B0733F', POT_3 = '#CC8B50', POT_4 = '#E0A462';
const TRE_0 = M.treKho[0], TRE_1 = M.treKho[1], TRE_2 = M.treKho[2], TRE_3 = M.treKho[3], TRE_4 = M.treKho[4], TRE_5 = M.treKho[5];
const GO_1 = M.goToi[1];

const still = loadArt('co_nep');
const walk = loadArt('co_nep.di');

function extractHead(row) {
  const src = getFrame(still, 0, row);
  const h = new P(FW, FH);
  for (let y = 0; y <= 18; y++) {
    for (let x = 0; x < FW; x++) {
      const c = src.get(x, y);
      if (c) h.set(x, y, c);
    }
  }
  return h;
}

// Nồi đất tròn đáy bằng, miệng rõ viền, lòng trắng kem cơm/cháo
function drawPot(p, cx, botY, stirPhase) {
  const layer = new P(FW, FH);
  for (let x = cx - 3; x <= cx + 3; x++) {
    const edge = Math.abs(x - cx) === 3;
    layer.set(x, botY - 5, edge ? POT_3 : ((x + stirPhase) % 2 === 0 ? APRON_L : APRON_D));
  }
  for (let x = cx - 3; x <= cx + 3; x++) {
    const d = x - cx;
    layer.set(x, botY - 4, d <= -2 ? POT_4 : d <= 0 ? POT_3 : d === 1 ? POT_2 : POT_0);
  }
  for (let x = cx - 4; x <= cx + 4; x++) {
    const d = x - cx;
    layer.set(x, botY - 3, d === -3 ? POT_4 : d <= -1 ? POT_3 : d <= 1 ? POT_1 : POT_0);
  }
  for (let x = cx - 4; x <= cx + 4; x++) {
    const d = x - cx;
    layer.set(x, botY - 2, d === -3 ? POT_3 : d <= -1 ? POT_2 : d <= 1 ? POT_1 : POT_0);
  }
  for (let x = cx - 3; x <= cx + 3; x++) {
    const d = x - cx;
    layer.set(x, botY - 1, d <= -1 ? POT_1 : POT_0);
  }
  for (let x = cx - 2; x <= cx + 2; x++) {
    layer.set(x, botY, GO_1);
  }
  lay(p, layer);
}

// Đũa cả tre dài, rõ bản dẹt
function drawDuaCa(p, x0, y0, x1, y1) {
  const layer = new P(FW, FH);
  line(layer, x0, y0, x1, y1, TRE_3);
  const dx = x1 >= x0 ? 1 : -1;
  const mx = Math.round((x0 + x1) / 2), my = Math.round((y0 + y1) / 2);
  line(layer, x0 - dx, y0, mx - dx, my, TRE_4);
  layer.set(x0, y0, TRE_5);
  layer.set(x0 - dx, y0, TRE_5);
  layer.set(x1, y1, TRE_1);
  lay(p, layer);
}

// ========================= 1. co_nep.lam.png (48x128) =========================
function buildLam() {
  const sheet = new P(FW * 2, FH * 4);

  // --- HÀNG 0: QUAY XUỐNG ---
  for (let col = 0; col < 2; col++) {
    const f = new P(FW, FH);
    const leanX = col === 0 ? 1 : -1;
    const leanY = col === 0 ? 1 : 2;

    // Chân trụ rộng vững, có khe tách
    const legs = new P(FW, FH);
    legs.rect(4, 25, 4, 4, PANT_L).rect(4, 25, 1, 4, PANT_D);
    legs.rect(16, 25, 4, 4, PANT_L).rect(19, 25, 1, 4, PANT_D);
    legs.rect(4, 29, 3, 2, FOOT_D).set(5, 29, SKIN_M);
    legs.rect(17, col === 0 ? 29 : 28, 3, 2, FOOT_D).set(18, col === 0 ? 29 : 28, SKIN_M);
    lay(f, legs);

    // Thân cúi về trước kèm tạp dề kem
    const torso = new P(FW, FH);
    const tx = 7 + leanX, ty = 18 + leanY;
    torso.rect(tx, ty, 10, 7, SHIRT_L);
    torso.rect(tx, ty, 10, 1, SHIRT_D);
    torso.rect(tx, ty + 1, 1, 6, SHIRT_D);
    torso.rect(tx + 9, ty + 1, 1, 6, SHIRT_D);
    torso.rect(tx + 2, ty + 2, 6, 4, APRON_L);
    torso.rect(tx + 2, ty + 6, 6, 1, APRON_D);
    lay(f, torso);

    // Đầu cúi nhẹ (không bị đũa che mặt)
    const head = extractHead(0);
    for (let y = 0; y <= 18; y++) for (let x = 0; x < FW; x++) {
      const c = head.get(x, y);
      if (c) f.set(x + leanX, y + leanY, c);
    }

    // Nồi đất đặt vững ở giữa trước chân (lay tự tách viền rõ với tạp dề)
    drawPot(f, 12, 30, col);

    // Tay trái giữ chắc vành nồi
    const armL = new P(FW, FH);
    armL.rect(4 + (col === 0 ? 1 : 0), 20 + col, 3, 3, SHIRT_L).set(4 + (col === 0 ? 1 : 0), 20 + col, SHIRT_D);
    armL.rect(6, 23 + col, 3, 2, SKIN_M).set(6, 23 + col, SKIN_L);
    lay(f, armL);

    // Đũa cả + tay phải biên độ rộng, tách bóng rõ giữa 2 khung
    if (col === 0) {
      drawDuaCa(f, 22, 14, 13, 25);
      const armR = new P(FW, FH);
      armR.rect(16, 19, 3, 2, SHIRT_L).set(18, 19, SHIRT_D);
      armR.rect(18, 17, 2, 3, SKIN_L).set(19, 19, SKIN_M);
      lay(f, armR);
    } else {
      drawDuaCa(f, 20, 19, 10, 25);
      const armR = new P(FW, FH);
      armR.rect(15, 21, 3, 2, SHIRT_L).set(17, 21, SHIRT_D);
      armR.rect(14, 22, 3, 2, SKIN_L).set(16, 23, SKIN_M);
      lay(f, armR);
    }

    addOutline(f);
    putFrame(sheet, f, col, 0);
  }

  // --- HÀNG 1: QUAY LÊN ---
  for (let col = 0; col < 2; col++) {
    const f = new P(FW, FH);
    const leanX = col === 0 ? -2 : -1;
    const leanY = col === 0 ? 1 : 2;

    // Nồi đất đặt hơi lệch phải, đáy vững ở y=30
    drawPot(f, 17, 30, col);

    // Đũa cả rõ nét, tách khỏi đầu
    if (col === 0) {
      drawDuaCa(f, 22, 15, 16, 25);
    } else {
      drawDuaCa(f, 21, 18, 18, 25);
    }

    // Chân trụ
    const legs = new P(FW, FH);
    legs.rect(5 + leanX, 26, 3, 4, PANT_L).rect(5 + leanX, 26, 1, 4, PANT_D);
    legs.rect(10 + leanX, 26, 3, 4, PANT_L).rect(12 + leanX, 26, 1, 4, PANT_D);
    legs.rect(5 + leanX, 29, 3, 2, FOOT_D);
    legs.rect(10 + leanX, col === 0 ? 29 : 28, 3, 2, FOOT_D);
    lay(f, legs);

    // Thân lưng nghiêng về phía nồi
    const torso = new P(FW, FH);
    const tx = 4 + leanX, ty = 18 + leanY;
    torso.rect(tx, ty, 10, 7, SHIRT_L);
    torso.rect(tx, ty, 10, 1, SHIRT_D);
    torso.rect(tx, ty + 1, 1, 6, SHIRT_D);
    torso.rect(tx + 9, ty + 1, 1, 6, SHIRT_D);
    torso.rect(tx + 4, ty + 2, 2, 4, SHIRT_D);
    lay(f, torso);

    // Tay phải cong nhẹ ở khuỷu (vai -> khuỷu trễ -> cổ tay nâng cầm đũa), không thẳng đơ!
    const armR = new P(FW, FH);
    if (col === 0) {
      armR.rect(12, 20, 3, 2, SHIRT_L).set(12, 21, SHIRT_D);
      armR.rect(15, 19, 2, 3, SHIRT_L);
      armR.rect(17, 18, 2, 2, SKIN_M).set(17, 18, SKIN_L);
    } else {
      armR.rect(13, 21, 3, 2, SHIRT_L).set(13, 22, SHIRT_D);
      armR.rect(16, 20, 2, 3, SHIRT_L);
      armR.rect(18, 20, 2, 2, SKIN_M).set(18, 20, SKIN_L);
    }
    lay(f, armR);

    // Tay trái chống hông
    const armL = new P(FW, FH);
    armL.rect(2 + leanX, 20 + leanY, 2, 4, SHIRT_D).set(2 + leanX, 24 + leanY, SKIN_D);
    lay(f, armL);

    // Đầu quay lưng cúi nhẹ
    const head = extractHead(1);
    for (let y = 0; y <= 18; y++) for (let x = 0; x < FW; x++) {
      const c = head.get(x, y);
      if (c) f.set(x + leanX - 1, y + leanY, c);
    }

    addOutline(f);
    putFrame(sheet, f, col, 1);
  }

  // --- HÀNG 3: QUAY PHẢI & HÀNG 2: QUAY TRÁI ---
  for (const row of [3, 2]) {
    const faceRight = row === 3;
    for (let col = 0; col < 2; col++) {
      const f = new P(FW, FH);
      const leanX = col === 0 ? -3 : -2;
      const leanY = col === 0 ? 1 : 2;

      // 1. Nồi đất tròn đáy bằng (không điểm hơi rời rạc)
      drawPot(f, 17, 30, col);

      // 2. Hai chân trụ gọn gàng (ống quần thu nhẹ xuống cổ chân)
      const backLeg = new P(FW, FH);
      const bxLeg = col === 0 ? 4 : 3;
      backLeg.rect(bxLeg + 1, 25, 3, 2, PANT_D);
      backLeg.rect(bxLeg, 27, 2, 2, PANT_D);
      backLeg.rect(bxLeg, 29, 3, 2, FOOT_D);
      lay(f, backLeg);

      const frontLeg = new P(FW, FH);
      const fxLeg = col === 0 ? 9 : 10;
      frontLeg.rect(fxLeg, 25, 3, 3, PANT_L).rect(fxLeg, 25, 1, 3, PANT_D);
      frontLeg.rect(fxLeg, 28, 2, 1, PANT_L);
      frontLeg.rect(fxLeg, 29, 4, 2, FOOT_D).set(fxLeg + 2, 29, SKIN_M);
      lay(f, frontLeg);

      // 3. Tay xa giữ vành nồi
      const farArm = new P(FW, FH);
      farArm.rect(11, 22 + col, 3, 2, SHIRT_D);
      farArm.rect(13, 23 + col, 2, 2, SKIN_D);
      lay(f, farArm);

      // 4. Thân cúi chếch về trước
      const torso = new P(FW, FH);
      const ty = 18 + leanY;
      for (let r = 0; r < 7; r++) {
        const xOff = Math.floor((6 - r) * 0.35);
        const bx = 5 + (col === 1 ? 1 : 0) + xOff;
        torso.rect(bx, ty + r, 6, 1, SHIRT_L);
        torso.set(bx, ty + r, SHIRT_D);
        if (r >= 2 && r <= 6) {
          torso.set(bx + 5, ty + r, r === 6 ? APRON_D : APRON_L);
        }
      }
      lay(f, torso);

      // 5. Đầu (giữ nguyên nét co_nep.png row 3)
      const head = extractHead(3);
      for (let y = 0; y <= 18; y++) for (let x = 0; x < FW; x++) {
        const c = head.get(x, y);
        if (c) f.set(x + leanX, y + leanY, c);
      }

      // 6. Đũa cả rõ dài + tay gần quấy dứt khoát
      if (col === 0) {
        drawDuaCa(f, 15, 14, 18, 25);
        const nearArm = new P(FW, FH);
        nearArm.rect(9, 19, 4, 2, SHIRT_L).set(9, 19, SHIRT_D);
        nearArm.rect(13, 18, 2, 2, SKIN_L).set(14, 19, SKIN_M);
        lay(f, nearArm);
      } else {
        drawDuaCa(f, 21, 16, 16, 25);
        const nearArm = new P(FW, FH);
        nearArm.rect(11, 20, 5, 2, SHIRT_L).set(11, 20, SHIRT_D);
        nearArm.rect(16, 20, 3, 2, SKIN_L).set(18, 21, SKIN_M);
        lay(f, nearArm);
      }

      addOutline(f);
      putFrame(sheet, faceRight ? f : f.flip(), col, row);
    }
  }

  saveArt(sheet, 'co_nep.lam');
}

// ========================= 2. co_nep.ganh.png (192x128) =========================
const BOB = [0, 1, 0, -1];

function drawMet(p, cx, yTop) {
  const layer = new P(FW, FH);
  for (let x = cx - 7; x <= cx + 7; x++) {
    const dist = Math.abs(x - cx);
    if (dist <= 6) {
      const bright = x < cx ? ((x % 2 === 0) ? TRE_5 : TRE_4) : ((x % 2 === 0) ? TRE_4 : TRE_3);
      layer.set(x, yTop, bright);
    }
    layer.set(x, yTop + 1, dist >= 6 ? TRE_1 : (x < cx ? TRE_3 : TRE_2));
  }
  lay(p, layer);
}

function drawRoBat(p, cx, cy) {
  const layer = new P(FW, FH);
  for (let x = cx - 2; x <= cx + 2; x++) {
    layer.set(x, cy - 3, x <= cx ? APRON_L : APRON_D);
  }
  layer.set(cx - 2, cy - 2, APRON_D);
  layer.set(cx - 1, cy - 2, APRON_L);
  layer.set(cx, cy - 2, APRON_L);
  layer.set(cx + 1, cy - 2, APRON_D);
  layer.set(cx + 2, cy - 2, APRON_D);
  for (let x = cx - 3; x <= cx + 3; x++) {
    layer.set(x, cy - 1, x < cx ? TRE_4 : TRE_2);
  }
  for (let x = cx - 3; x <= cx + 3; x++) {
    layer.set(x, cy, ((x + cy) % 2 === 0) ? TRE_3 : TRE_1);
  }
  for (let x = cx - 2; x <= cx + 2; x++) {
    layer.set(x, cy + 1, ((x + cy) % 2 === 0) ? TRE_2 : TRE_0);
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

      // Đỉnh đầu hiện tại -> đặt ruột mẹt tại headBox.y + 1 để viền trên mẹt BẰNG ĐÚNG đỉnh tóc (0px cao hơn!)
      const headBox = f.crop(0, 0, FW, 18).box();
      const metY = Math.max(6, headBox.y + 1);

      if (row === 0) {
        clearIf(f, 3, 18, 7, 27, () => true);
        clearIf(f, 16, 18, 21, 27, () => true);
        cleanOrphanOutline(f);

        // Vẽ lại tạp dề sạch hoàn toàn (không bị sứt mép trái ở khung 3, 7!)
        for (let y = 21 + bob; y <= 26 + bob; y++) {
          f.set(8, y, SHIRT_L);
          f.set(15, y, SHIRT_L);
        }
        f.rect(9, 22 + bob, 6, 4, APRON_L);
        f.rect(9, 26 + bob, 6, 1, APRON_D);

        for (let y = 19 + bob; y <= 25 + bob; y++) {
          if (f.get(8, y) && f.get(8, y) !== O) f.set(7, y, O);
          if (f.get(15, y) && f.get(15, y) !== O) f.set(16, y, O);
        }

        drawMet(f, 12, metY);

        // Tay phải cong mềm đỡ vành mẹt
        const armUp = new P(FW, FH);
        armUp.rect(5, 18 + bob, 3, 2, SHIRT_L).set(5, 19 + bob, SHIRT_D);
        armUp.rect(3, 15 + bob, 2, 4, SHIRT_L).set(3, 15 + bob, SHIRT_D);
        armUp.rect(4, 11 + bob, 2, 4, SHIRT_L).set(4, 11 + bob, SHIRT_D);
        armUp.rect(5, metY + 2, 2, Math.max(2, 11 + bob - (metY + 1)), SKIN_M);
        armUp.rect(5, metY + 1, 2, 2, SKIN_L);
        lay(f, armUp);

        drawRoBat(f, 17, 23 + delayBob);

        const armHip = new P(FW, FH);
        armHip.rect(15, 19 + bob, 3, 2, SHIRT_L).set(17, 19 + bob, SHIRT_D);
        armHip.rect(17, 21 + bob, 2, 2, SKIN_L).set(18, 22 + bob, SKIN_M);
        lay(f, armHip);
      } else if (row === 1) {
        clearIf(f, 3, 18, 7, 27, () => true);
        clearIf(f, 16, 18, 21, 27, () => true);
        cleanOrphanOutline(f);

        for (let y = 19 + bob; y <= 25 + bob; y++) {
          if (f.get(8, y) && f.get(8, y) !== O) f.set(7, y, O);
          if (f.get(15, y) && f.get(15, y) !== O) f.set(16, y, O);
        }

        drawMet(f, 12, metY);

        const armUp = new P(FW, FH);
        armUp.rect(16, 18 + bob, 3, 2, SHIRT_D);
        armUp.rect(19, 15 + bob, 2, 4, SHIRT_L);
        armUp.rect(18, 11 + bob, 2, 4, SHIRT_L);
        armUp.rect(17, metY + 1, 2, Math.max(2, 11 + bob - metY), SKIN_M);
        lay(f, armUp);

        drawRoBat(f, 6, 23 + delayBob);

        const armHip = new P(FW, FH);
        armHip.rect(6, 19 + bob, 3, 2, SHIRT_L).set(6, 19 + bob, SHIRT_D);
        armHip.rect(5, 21 + bob, 2, 2, SKIN_M);
        lay(f, armHip);
      } else {
        // QUAY PHẢI (row 3) & QUAY TRÁI (row 2)
        const base = row === 3 ? f : f.flip();
        // Lưu riêng đầu gốc để không bao giờ bị tay xa vẽ đè lên mắt/mũi!
        const savedHead = base.crop(0, 0, FW, 19);

        clearIf(base, 5, 19, 8, 26, (c) => c === SHIRT_D || c === SHIRT_L || c === SKIN_D || c === SKIN_M || c === SKIN_L);
        clearIf(base, 14, 19, 19, 26, (c) => c === SHIRT_D || c === SHIRT_L || c === SKIN_D || c === SKIN_M || c === SKIN_L);
        cleanOrphanOutline(base);

        for (let y = 19 + bob; y <= 24 + bob; y++) {
          for (let x = 9; x <= 14; x++) {
            const c = base.get(x, y);
            if (!c || c === SKIN_L || c === SKIN_M || c === SKIN_D) {
              base.set(x, y, x <= 10 ? SHIRT_D : SHIRT_L);
            }
          }
        }

        const pHeadBox = base.crop(0, 0, FW, 18).box();
        const pMetY = Math.max(6, pHeadBox.y + 1);

        if (row === 3) {
          // Quay phải: rổ bát nhô trước bụng, tay gần gập khuỷu gọn lên đỡ vành sau mẹt
          drawRoBat(base, 16, 23 + delayBob);
          drawMet(base, 12, pMetY);
          const armUp = new P(FW, FH);
          armUp.rect(9, 19 + bob, 3, 2, SHIRT_L).set(9, 20 + bob, SHIRT_D);
          armUp.rect(7, 16 + bob, 2, 4, SHIRT_L).set(7, 16 + bob, SHIRT_D);
          armUp.rect(8, 12 + bob, 2, 4, SHIRT_L).set(8, 12 + bob, SHIRT_D);
          armUp.rect(8, pMetY + 1, 2, Math.max(2, 12 + bob - pMetY), SKIN_L);
          lay(base, armUp);
          addOutline(base);
          putFrame(sheet, base, k, row);
        } else {
          // Quay trái (vẽ trên quay phải rồi flip):
          // Tay xa cong ra phía trước mặt (x=18..19) VÀ đặt SAU lớp đầu nên KHÔNG BAO GIỜ che mắt/mũi!
          const farUp = new P(FW, FH);
          farUp.rect(14, 19 + bob, 4, 2, SHIRT_D);
          farUp.rect(18, 14 + bob, 2, 6, SHIRT_D);
          farUp.rect(17, pMetY + 1, 2, Math.max(2, 14 + bob - pMetY), SKIN_D);
          lay(base, farUp);

          // Đè lại mặt/đầu sạch sẽ lên trên tay xa để mắt mũi rõ 100%!
          base.put(savedHead, 0, 0);

          // Mẹt trên đỉnh đầu
          drawMet(base, 12, pMetY);

          // Rổ bát cắp bên hông gần
          drawRoBat(base, 13, 23 + delayBob);

          // Tay gần ôm rổ
          const armHug = new P(FW, FH);
          armHug.rect(9, 19 + bob, 3, 3, SHIRT_L).set(9, 19 + bob, SHIRT_D);
          armHug.rect(10, 22 + bob, 4, 2, SKIN_L).set(13, 23 + bob, SKIN_M);
          lay(base, armHug);
          addOutline(base);
          putFrame(sheet, base.flip(), k, row);
        }
        continue;
      }

      addOutline(f);
      putFrame(sheet, f, k, row);
    }
  }

  saveArt(sheet, 'co_nep.ganh');
}

buildLam();
buildGanh();

const lamIssues = validate('co_nep', 'lam');
const ganhIssues = validate('co_nep', 'ganh', [], { noHigherThanHead: true, headTol: 1 });
console.log('co_nep.lam issues:', lamIssues.length ? lamIssues : 'OK');
console.log('co_nep.ganh issues:', ganhIssues.length ? ganhIssues : 'OK');
console.log('Review lam:', renderReview('co_nep', 'lam', 'r3'));
console.log('Review ganh:', renderReview('co_nep', 'ganh', 'r3'));
