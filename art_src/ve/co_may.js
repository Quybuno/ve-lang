// Cô Mây (nuôi gà vịt):
// - co_may.lam.png (48x128): ôm mẹt, vung tay rải thóc
// - co_may.ganh.png (192x128): cắp rổ trứng bên hông, tay kia cầm sào lùa vịt
const H = require('./nghe_chung.js');
const { P, M, O, FW, FH, loadChar, getFrame, layOutlined, blit, sealOutline, extractHead, clearRegion, drawArm, saveAndInspect } = H;

const ch = loadChar('co_may');

const SHIRT_D = '#356541', SHIRT_M = '#4A8A58', SHIRT_L = '#6BA877';
const PANT_D = '#2C222F', PANT_L = '#3B2F42';
const SKIN_S = '#8A4A30', SKIN_D = '#C67C52', SKIN_M = '#EBAC7C', SKIN_L = '#FFD3A6';
const RED = '#B9373A';

const BAM_0 = M.go[1], BAM_D = M.treKho[1], BAM_M = M.treKho[2], BAM_L = M.treKho[3], BAM_H = M.treKho[4];
const GRAIN_D = M.tranh[2], GRAIN_M = M.tranh[3], GRAIN_L = M.tranh[4], GRAIN_H = M.tranh[5];
const EGG_D = M.dat[3], EGG_M = M.tranh[5], EGG_H = M.treKho[5];
const LEAF_D = M.tre[2], LEAF_M = M.tre[3], LEAF_L = M.tre[4];

// Mẹt tre rộng dẹt đựng đầy thóc vàng rực
function drawMetThoc(cx, cy) {
  const p = new P(FW, FH);
  p.rect(cx - 2, cy - 1, 5, 1, GRAIN_H);
  p.set(cx + 2, cy - 1, GRAIN_L);
  p.rect(cx - 3, cy, 7, 1, GRAIN_L);
  p.set(cx - 2, cy, GRAIN_H);
  p.set(cx + 2, cy, GRAIN_M);
  // Vành mẹt tre nâu ấm tách rõ khỏi thóc vàng
  p.set(cx - 4, cy, BAM_M);
  p.set(cx + 4, cy, BAM_D);
  p.rect(cx - 3, cy + 1, 7, 1, BAM_M);
  p.set(cx - 3, cy + 1, BAM_L);
  p.set(cx - 1, cy + 1, BAM_L);
  p.set(cx + 2, cy + 1, BAM_D);
  p.set(cx + 3, cy + 1, BAM_0);
  p.rect(cx - 2, cy + 2, 5, 1, BAM_0);
  p.set(cx - 1, cy + 2, BAM_D);
  return p;
}

// Rổ tre đan nâu đậm đựng 3 quả trứng trắng ngà nổi bật (tương phản rõ giữa trứng sáng & rổ tre đậm!)
function drawRoTrung(cx, cy) {
  const p = new P(FW, FH);
  // 3 quả trứng tròn sáng rực nhô cao khỏi miệng rổ
  p.set(cx - 2, cy - 1, EGG_H);
  p.set(cx - 2, cy,     EGG_M);
  p.set(cx - 1, cy - 2, EGG_H);
  p.set(cx,     cy - 2, EGG_H);
  p.set(cx - 1, cy - 1, EGG_H);
  p.set(cx,     cy - 1, EGG_M);
  p.set(cx - 1, cy,     EGG_D);
  p.set(cx,     cy,     EGG_M);
  p.set(cx + 1, cy - 1, EGG_H);
  p.set(cx + 2, cy - 1, EGG_M);
  p.set(cx + 1, cy,     EGG_M);
  p.set(cx + 2, cy,     EGG_D);
  // Cạp miệng rổ tre đậm tạo đường phân tách sắc nét giữa trứng & thân rổ!
  p.rect(cx - 3, cy + 1, 6, 1, BAM_D);
  p.set(cx - 3, cy + 1, BAM_L);
  p.set(cx - 2, cy + 1, BAM_M);
  p.set(cx + 2, cy + 1, BAM_0);
  // Thân rổ đan nan nâu mật ong đậm (nổi bật tuyệt đối dưới trứng sáng!)
  p.rect(cx - 2, cy + 2, 5, 2, BAM_M);
  p.set(cx - 2, cy + 2, BAM_L);
  p.set(cx - 1, cy + 2, BAM_0);
  p.set(cx + 1, cy + 2, BAM_0);
  p.set(cx + 2, cy + 2, BAM_0);
  p.set(cx - 2, cy + 3, BAM_D);
  p.set(cx,     cy + 3, BAM_0);
  p.set(cx + 1, cy + 3, BAM_D);
  p.set(cx + 2, cy + 3, BAM_0);
  // Đáy rổ bo gọn
  p.rect(cx - 1, cy + 4, 3, 1, BAM_0);
  return p;
}

// Sào tre lùa vịt mảnh thanh thoát, có nút buộc vải đỏ & 2 lá tre nhỏ ở ngọn
function drawSaoLuaVit(x0, y0, x1, y1, tasselDir = 1) {
  const p = new P(FW, FH);
  const steps = Math.max(Math.abs(x1 - x0), Math.abs(y1 - y0), 1);
  for (let i = 0; i <= steps; i++) {
    const t = i / steps;
    const x = Math.round(x0 + (x1 - x0) * t);
    const y = Math.round(y0 + (y1 - y0) * t);
    p.set(x, y, i % 4 === 0 ? BAM_D : (i % 2 === 0 ? BAM_H : BAM_L));
  }
  p.set(x1, y1, RED);
  p.set(x1 + tasselDir, y1 - 1, LEAF_L);
  p.set(x1 + tasselDir, y1 + 1, LEAF_M);
  return p;
}

// Vẽ các hạt thóc thon 2×1px bay theo vòng cung rải (không bị hình dấu cộng `+`!)
function drawFlyingGrainSeeds(dst, seeds) {
  for (const [gx, gy, dx, dy] of seeds) {
    const g = new P(FW, FH);
    g.set(gx, gy, GRAIN_H);
    g.set(gx + dx, gy + dy, GRAIN_M);
    layOutlined(dst, g);
  }
}

function drawCoMayTorso(ty, shiftX = 0, back = false) {
  const p = new P(FW, FH);
  p.rect(8 + shiftX, ty, 8, 1, back ? SHIRT_M : SHIRT_D);
  p.rect(7 + shiftX, ty + 1, 10, 5, SHIRT_M);
  p.rect(8 + shiftX, ty + 1, 4, 4, SHIRT_L);
  p.rect(15 + shiftX, ty + 1, 2, 4, SHIRT_D);
  if (!back) {
    p.set(11 + shiftX, ty, SKIN_M);
    p.set(12 + shiftX, ty, SKIN_M);
    p.set(11 + shiftX, ty + 1, SHIRT_D);
    p.set(12 + shiftX, ty + 1, SHIRT_D);
    p.rect(8 + shiftX, ty + 4, 8, 1, SHIRT_L);
  }
  return p;
}

function drawFrontLegs(lean = 0, shiftX = 0) {
  const legs = new P(FW, FH);
  legs.rect(7 + shiftX, 25 + lean, 10, 2, PANT_D);
  legs.rect(6 + shiftX, 27 + lean, 4, 2 - lean, PANT_L);
  legs.rect(6 + shiftX, 27 + lean, 1, 2 - lean, PANT_D);
  legs.rect(14 + shiftX, 27 + lean, 4, 2 - lean, PANT_L);
  legs.rect(17 + shiftX, 27 + lean, 1, 2 - lean, PANT_D);
  legs.rect(6 + shiftX, 29, 3, 1, PANT_D);
  legs.rect(15 + shiftX, 29, 3, 1, PANT_D);
  legs.set(6 + shiftX, 30, SKIN_S); legs.set(7 + shiftX, 30, SKIN_L); legs.set(8 + shiftX, 30, SKIN_S);
  legs.set(15 + shiftX, 30, SKIN_S); legs.set(16 + shiftX, 30, SKIN_L); legs.set(17 + shiftX, 30, SKIN_S);
  return legs;
}

// ============================================================
// 1. DỰNG co_may.lam.png (48x128)
// ============================================================
function buildLam() {
  const sheet = new P(48, 128);

  // --- ROW 0: XUỐNG ---
  for (let col = 0; col < 2; col++) {
    const f = new P(FW, FH);
    const still = getFrame(ch.still, 0, 0);
    const head = extractHead(still, 17);
    const lean = col === 1 ? 1 : 0;

    layOutlined(f, drawFrontLegs(lean, col === 0 ? -1 : 0));
    layOutlined(f, drawCoMayTorso(19 + lean, col === 0 ? -1 : 0, false));
    blit(f, head, col === 0 ? -1 : 0, lean);

    const armL = new P(FW, FH);
    drawArm(armL, 7, 20 + lean, 4, 23 + lean, SHIRT_D, SHIRT_L, SKIN_D, SKIN_L, true);
    layOutlined(f, armL);

    layOutlined(f, drawMetThoc(col === 0 ? 5 : 6, 23 + lean));

    const armR = new P(FW, FH);
    if (col === 0) {
      drawArm(armR, 15, 20, 10, 22, SHIRT_D, SHIRT_M, SKIN_D, SKIN_L, true);
      layOutlined(f, armR);
      f.set(9, 22, GRAIN_H);
      f.set(10, 21, GRAIN_L);
    } else {
      drawArm(armR, 16, 21, 18, 22, SHIRT_D, SHIRT_L, SHIRT_D, SHIRT_L, true);
      drawArm(armR, 18, 22, 20, 19, SHIRT_D, SHIRT_L, SKIN_D, SKIN_L, true);
      layOutlined(f, armR);
      // Hạt thóc hình thuôn 2px văng theo cung rải tự nhiên!
      drawFlyingGrainSeeds(f, [[21, 17, 1, 0], [21, 22, 1, 1], [18, 25, 1, 0]]);
    }

    sealOutline(f);
    sheet.put(f, col * FW, 0 * FH);
  }

  // --- ROW 1: LÊN ---
  for (let col = 0; col < 2; col++) {
    const f = new P(FW, FH);
    const still = getFrame(ch.still, 0, 1);
    const head = extractHead(still, 17);
    const lean = col === 1 ? 1 : 0;

    layOutlined(f, drawFrontLegs(lean, 0));

    // Đẩy mẹt ra rõ hơn bên trái (cx=5, y=21+lean) và nâng nhẹ 1px cho dễ thấy từ sau lưng!
    layOutlined(f, drawMetThoc(5, 21 + lean));

    const armL = new P(FW, FH);
    drawArm(armL, 7, 20 + lean, 4, 22 + lean, SHIRT_D, SHIRT_L, SKIN_D, SKIN_L, true);
    layOutlined(f, armL);

    const armR = new P(FW, FH);
    if (col === 0) {
      drawArm(armR, 16, 20, 18, 23, SHIRT_D, SHIRT_M, SKIN_D, SKIN_M, true);
      layOutlined(f, armR);
    } else {
      drawArm(armR, 16, 21, 18, 20, SHIRT_D, SHIRT_L, SHIRT_D, SHIRT_L, true);
      drawArm(armR, 18, 20, 20, 18, SHIRT_D, SHIRT_L, SKIN_D, SKIN_L, true);
      layOutlined(f, armR);
      drawFlyingGrainSeeds(f, [[21, 16, 1, 0], [21, 21, 1, 1], [19, 24, 1, 0]]);
    }

    layOutlined(f, drawCoMayTorso(19 + lean, 0, true));
    for (let y = 18; y <= 22; y++) {
      for (let x = 9; x <= 14; x++) {
        const c = still.get(x, y);
        if (c === PANT_D || c === PANT_L || c === '#51465C') f.set(x, y + lean, c);
      }
    }
    blit(f, head, 0, lean);

    sealOutline(f);
    sheet.put(f, col * FW, 1 * FH);
  }

  // --- ROW 3: PHẢI ---
  const rightFrames = [];
  for (let col = 0; col < 2; col++) {
    const f = new P(FW, FH);
    const still = getFrame(ch.still, 0, 3);
    const head = extractHead(still, 17);
    const lean = col === 1 ? 1 : 0;

    if (col === 1) {
      const farArm = new P(FW, FH);
      drawArm(farArm, 10, 21, 14, 24, SHIRT_D, SHIRT_M, SKIN_D, SKIN_M, true);
      layOutlined(f, farArm);
    }

    const legs = new P(FW, FH);
    legs.rect(5, 25 + lean, 4, 2, PANT_D);
    legs.rect(4 + lean, 27 + lean, 3, 2 - lean, PANT_D);
    legs.rect(3 + lean, 29, 3, 1, PANT_D);
    legs.set(3 + lean, 30, SKIN_S); legs.set(4 + lean, 30, SKIN_D); legs.set(5 + lean, 30, SKIN_S);
    legs.rect(9 + lean, 25 + lean, 4, 2, PANT_L);
    legs.rect(10 + lean, 27 + lean, 3, 2 - lean, PANT_L);
    legs.rect(10 + lean, 29, 3, 1, PANT_D);
    legs.set(10 + lean, 30, SKIN_S); legs.set(11 + lean, 30, SKIN_L); legs.set(12 + lean, 30, SKIN_M);
    layOutlined(f, legs);

    // Thân áo rướn rõ về phía trước ở col 1 (vai tiến thêm 1px so với hông)
    const torso = new P(FW, FH);
    const ty = 19 + lean;
    const sx = col === 0 ? -1 : 1;
    torso.rect(7 + sx + (col === 1 ? 1 : 0), ty, 7, 2, SHIRT_L);
    torso.rect(6 + sx, ty + 2, 7, 4, SHIRT_M);
    torso.rect(6 + sx, ty + 2, 2, 4, SHIRT_D);
    torso.rect(11 + sx, ty + 1, 2, 4, SHIRT_L);
    layOutlined(f, torso);

    blit(f, head, sx, lean);

    layOutlined(f, drawMetThoc(13, col === 0 ? 23 : 24));

    const nearArm = new P(FW, FH);
    if (col === 0) {
      drawArm(nearArm, 8, 20, 12, 22, SHIRT_D, SHIRT_L, SKIN_D, SKIN_L, true);
      layOutlined(f, nearArm);
      f.set(13, 22, GRAIN_H);
    } else {
      // Tay vung thấp hơn vành nón 1px -> tách thoáng dưới vành nón, rải 3 hạt thóc hình thuôn!
      drawArm(nearArm, 10, 21, 14, 21, SHIRT_D, SHIRT_L, SHIRT_D, SHIRT_L, true);
      drawArm(nearArm, 14, 21, 18, 19, SHIRT_D, SHIRT_L, SKIN_D, SKIN_L, true);
      layOutlined(f, nearArm);
      drawFlyingGrainSeeds(f, [[20, 18, 1, 0], [21, 21, 1, 1], [19, 25, 1, 0]]);
    }

    sealOutline(f);
    rightFrames.push(f);
    sheet.put(f, col * FW, 3 * FH);
  }

  // --- ROW 2: TRÁI ---
  for (let col = 0; col < 2; col++) {
    const f = rightFrames[col].flip();
    sealOutline(f);
    sheet.put(f, col * FW, 2 * FH);
  }

  return sheet;
}

// ============================================================
// 2. DỰNG co_may.ganh.png (192x128)
// ============================================================
function buildGanh() {
  const sheet = new P(192, 128);
  const BOB = [0, 1, 0, -1];

  // --- ROW 0 (XUỐNG) & ROW 1 (LÊN) ---
  for (const row of [0, 1]) {
    const back = row === 1;
    for (let k = 0; k < 8; k++) {
      const base = getFrame(ch.walk, k, row);
      const bob = BOB[k % 4];
      const loadBob = BOB[(k + 3) % 4];
      const poleSwing = (k === 1 || k === 2) ? 1 : ((k === 5 || k === 6) ? -1 : 0);

      const body = clearRegion(base, (x, y) => y >= 19 && y <= 27 && (x <= 7 || x >= 16));
      const f = new P(FW, FH);
      blit(f, body);

      if (!back) {
        // Rổ trứng cắp sát hông trái (cx=5), tay ôm cong gọn vào đáy rổ
        layOutlined(f, drawRoTrung(5, 22 + loadBob));
        const armL = new P(FW, FH);
        drawArm(armL, 8, 20 + bob, 6, 24 + loadBob, SHIRT_D, SHIRT_L, SKIN_D, SKIN_L, true);
        layOutlined(f, armL);

        const tipX = 21, tipY = 16 + bob + (poleSwing < 0 ? 1 : 0);
        const buttX = 18, buttY = 29 + Math.min(0, bob);
        layOutlined(f, drawSaoLuaVit(buttX, buttY, tipX, tipY, 1));
        const armR = new P(FW, FH);
        drawArm(armR, 15, 20 + bob, 19, 23 + bob, SHIRT_D, SHIRT_M, SKIN_D, SKIN_M, true);
        layOutlined(f, armR);
      } else {
        const tipX = 2, tipY = 16 + bob + (poleSwing < 0 ? 1 : 0);
        const buttX = 5, buttY = 29 + Math.min(0, bob);
        layOutlined(f, drawSaoLuaVit(buttX, buttY, tipX, tipY, -1));
        const armL = new P(FW, FH);
        drawArm(armL, 8, 20 + bob, 4, 23 + bob, SHIRT_D, SHIRT_L, SKIN_D, SKIN_L, true);
        layOutlined(f, armL);

        layOutlined(f, drawRoTrung(18, 22 + loadBob));
        const armR = new P(FW, FH);
        drawArm(armR, 15, 20 + bob, 17, 24 + loadBob, SHIRT_D, SHIRT_M, SKIN_D, SKIN_M, true);
        layOutlined(f, armR);
      }

      for (let y = 0; y <= 14 + bob; y++) {
        for (let x = 2; x <= 21; x++) {
          const c = base.get(x, y);
          if (c) f.set(x, y, c);
        }
      }

      sealOutline(f);
      sheet.put(f, k * FW, row * FH);
    }
  }

  // --- ROW 3 (PHẢI) & ROW 2 (TRÁI) ---
  for (let k = 0; k < 8; k++) {
    const base = getFrame(ch.walk, k, 3);
    const bob = BOB[k % 4];
    const loadBob = BOB[(k + 3) % 4];
    const tipBob = (k === 1 || k === 2) ? 1 : ((k === 5 || k === 6) ? -1 : 0);

    const cleanWalk = clearRegion(base, (x, y, c) =>
      y >= 19 && y <= 26 && (x <= 8 || x >= 15) &&
      (c === SKIN_L || c === SKIN_M || c === SKIN_D || c === SHIRT_D || c === SHIRT_M || c === SHIRT_L)
    );

    const f = new P(FW, FH);

    // 1. Sào lùa vịt nâng đuôi lên y=22+bob để hoàn toàn thoáng phía trên chân sau đang bước!
    layOutlined(f, drawSaoLuaVit(5, 22 + bob, 21, 16 + bob + tipBob, 1));

    // 2. Thân + bước chân 8 khung
    blit(f, cleanWalk);

    // 3. Tay xa nắm sào phía trước ngực
    const farArm = new P(FW, FH);
    drawArm(farArm, 13, 20 + bob, 16, 19 + bob, SHIRT_D, SHIRT_M, SKIN_D, SKIN_M, true);
    layOutlined(f, farArm);

    // 4. Rổ trứng đan nan nâu đậm + 3 quả trứng trắng ngà nhô rõ bên hông gần!
    layOutlined(f, drawRoTrung(14, 22 + loadBob));

    // 5. Tay gần cong ôm sau-dưới đáy rổ
    const nearArm = new P(FW, FH);
    drawArm(nearArm, 9, 20 + bob, 10, 24 + loadBob, SHIRT_D, SHIRT_L, SHIRT_D, SHIRT_L, true);
    drawArm(nearArm, 10, 24 + loadBob, 13, 25 + loadBob, SHIRT_D, SHIRT_L, SKIN_D, SKIN_L, true);
    layOutlined(f, nearArm);

    for (let y = 0; y <= 13 + bob; y++) {
      for (let x = 2; x <= 21; x++) {
        const c = base.get(x, y);
        if (c) f.set(x, y, c);
      }
    }

    sealOutline(f);
    sheet.put(f, k * FW, 3 * FH);

    const leftF = f.flip();
    sealOutline(leftF);
    sheet.put(leftF, k * FW, 2 * FH);
  }

  return sheet;
}

const tag = process.argv[2] || 'r3';
saveAndInspect(ch, 'lam', buildLam(), tag);
saveAndInspect(ch, 'ganh', buildGanh(), tag);
