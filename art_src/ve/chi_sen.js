// Chị Sen (buôn chuyến):
// - chi_sen.lam.png (48x128): đếm xâu tiền, buộc thúng hàng
// - chi_sen.ganh.png (192x128): gánh hai thúng đậy lá sen
const H = require('./nghe_chung.js');
const { P, M, O, FW, FH, loadChar, getFrame, line, layOutlined, blit, sealOutline, extractHead, clearRegion, drawArm, saveAndInspect } = H;

const ch = loadChar('chi_sen');

const SHIRT_D = '#813322', SHIRT_M = '#B9373A', SHIRT_L = '#C55F37';
const PANT_D = '#2C222F', PANT_L = '#3B2F42';
const SKIN_S = '#8A4A30', SKIN_D = '#C67C52', SKIN_M = '#EBAC7C', SKIN_L = '#FFD3A6';

const LOTUS_0 = M.tre[1], LOTUS_1 = M.tre[2], LOTUS_2 = M.tre[3], LOTUS_3 = M.tre[4], LOTUS_4 = M.tre[5];
const BAM_0 = M.go[1], BAM_D = M.treKho[1], BAM_M = M.treKho[2], BAM_L = M.treKho[3], BAM_H = M.treKho[4];
const COIN_D = M.tranh[1], COIN_M = M.tranh[3], COIN_L = M.tranh[4], COIN_H = M.tranh[5];
const ROPE_D = M.go[1], ROPE_L = M.treKho[2];

// Thúng tre đặt đất đậy tàu lá sen xanh mượt + nút buộc lạt rõ khi tied=true
function drawGroundThung(cx, cy, tied = false, bowShift = 0) {
  const p = new P(FW, FH);
  p.rect(cx - 2, cy - 2, 5, 1, LOTUS_3);
  p.set(cx - 1, cy - 2, LOTUS_4);
  p.set(cx + 2, cy - 2, LOTUS_2);
  p.rect(cx - 3, cy - 1, 7, 2, LOTUS_2);
  p.set(cx - 3, cy - 1, LOTUS_3);
  p.set(cx - 2, cy - 1, LOTUS_4);
  p.set(cx,     cy - 1, LOTUS_1);
  p.set(cx + 2, cy - 1, LOTUS_1);
  p.set(cx + 3, cy - 1, LOTUS_0);
  p.set(cx - 3, cy, LOTUS_1);
  p.set(cx - 1, cy, LOTUS_2);
  p.set(cx + 1, cy, LOTUS_1);
  p.set(cx + 3, cy, LOTUS_0);
  if (tied) {
    p.rect(cx - 3, cy + 1, 7, 1, BAM_H);
    p.set(cx + 2, cy + 1, BAM_L);
    p.set(cx + 3, cy + 1, BAM_M);
    // Tai nơ lạt buộc nhô rõ trên chóp lá sen
    const bx = cx + bowShift;
    p.set(bx - 1, cy - 3, BAM_H);
    p.set(bx,     cy - 2, BAM_H);
    p.set(bx + 1, cy - 3, BAM_L);
  }
  const bodyY = tied ? cy + 2 : cy + 1;
  const bodyH = tied ? 1 : 2;
  p.rect(cx - 3, bodyY, 7, bodyH, BAM_M);
  p.set(cx - 3, bodyY, BAM_L);
  p.set(cx - 2, bodyY, BAM_H);
  p.set(cx - 1, bodyY, BAM_D);
  p.set(cx + 1, bodyY, BAM_D);
  p.set(cx + 3, bodyY, BAM_0);
  if (!tied) {
    p.set(cx - 2, bodyY + 1, BAM_L);
    p.set(cx,     bodyY + 1, BAM_D);
    p.set(cx + 2, bodyY + 1, BAM_0);
    p.set(cx + 3, bodyY + 1, BAM_0);
  }
  p.rect(cx - 2, cy + 3, 5, 1, BAM_D);
  p.set(cx + 1, cy + 3, BAM_0);
  p.set(cx + 2, cy + 3, BAM_0);
  return p;
}

// Xâu tiền đồng cổ (dây đỏ trên tay + vòng tiền đồng rỗng giữa óng ánh!)
function drawXauTien(cx, topY) {
  const p = new P(FW, FH);
  p.set(cx, topY, SHIRT_M);
  p.set(cx - 1, topY + 1, COIN_H);
  p.set(cx + 1, topY + 1, COIN_M);
  p.set(cx - 1, topY + 2, COIN_L);
  p.set(cx + 1, topY + 2, COIN_H);
  p.set(cx - 1, topY + 3, COIN_H);
  p.set(cx + 1, topY + 3, COIN_D);
  p.set(cx,     topY + 4, COIN_H);
  p.set(cx - 1, topY + 4, COIN_M);
  p.set(cx + 1, topY + 4, COIN_D);
  return p;
}

// Thúng tre đậy lá sen xanh treo quang (có chế độ compact=true rộng 4px cho hàng đi xuống/lên để hở khe thoáng với hông!)
// anchorX là điểm buộc dây quang cố định trên đòn gánh; cx là tâm bụng thúng (có thể đung đưa ±1px!)
function drawThungLaSenLoad(anchorX, cx, poleY, loadY, compact = false) {
  const p = new P(FW, FH);
  if (compact) {
    // Rộng 4px (cx-1..cx+2): gọn gàng, hở khe thoáng rõ ràng với thân và chừa lề x=0/23!
    line(p, anchorX, poleY + 1, cx - 1, loadY + 2, ROPE_L);
    line(p, anchorX, poleY + 1, cx + 2, loadY + 2, ROPE_D);
    // Tàu lá sen xanh vòm tròn 3px
    p.set(cx,     loadY - 1, LOTUS_4);
    p.set(cx + 1, loadY - 1, LOTUS_3);
    p.rect(cx - 1, loadY, 4, 1, LOTUS_2);
    p.set(cx - 1, loadY, LOTUS_3);
    p.set(cx,     loadY, LOTUS_4);
    p.set(cx + 2, loadY, LOTUS_0);
    // Mép lá sen rủ lượn
    p.set(cx - 1, loadY + 1, LOTUS_2);
    p.set(cx,     loadY + 1, BAM_H);
    p.set(cx + 1, loadY + 1, LOTUS_1);
    p.set(cx + 2, loadY + 1, LOTUS_0);
    // Bụng thúng tre đan 4×2
    p.rect(cx - 1, loadY + 2, 4, 2, BAM_M);
    p.set(cx - 1, loadY + 2, BAM_L);
    p.set(cx + 1, loadY + 2, BAM_D);
    p.set(cx + 2, loadY + 2, BAM_0);
    p.set(cx - 1, loadY + 3, BAM_D);
    p.set(cx + 2, loadY + 3, BAM_0);
    // Đáy thúng bo tròn
    p.set(cx,     loadY + 4, BAM_D);
    p.set(cx + 1, loadY + 4, BAM_0);
  } else {
    // Rộng 5px (cx-2..cx+2) cho dáng đi nghiêng trái/phải với dây quang nghiêng theo con lắc!
    line(p, anchorX, poleY + 1, cx - 2, loadY + 2, ROPE_L);
    line(p, anchorX, poleY + 1, cx + 2, loadY + 2, ROPE_D);
    p.rect(cx - 1, loadY - 1, 3, 1, LOTUS_3);
    p.set(cx - 1, loadY - 1, LOTUS_4);
    p.rect(cx - 2, loadY, 5, 1, LOTUS_2);
    p.set(cx - 2, loadY, LOTUS_3);
    p.set(cx - 1, loadY, LOTUS_4);
    p.set(cx + 1, loadY, LOTUS_1);
    p.set(cx + 2, loadY, LOTUS_0);
    p.set(cx - 2, loadY + 1, LOTUS_2);
    p.set(cx,     loadY + 1, LOTUS_1);
    p.set(cx + 2, loadY + 1, LOTUS_0);
    p.set(cx - 1, loadY + 1, BAM_H);
    p.set(cx + 1, loadY + 1, BAM_L);
    p.rect(cx - 2, loadY + 2, 5, 2, BAM_M);
    p.set(cx - 2, loadY + 2, BAM_L);
    p.set(cx - 1, loadY + 2, BAM_D);
    p.set(cx + 1, loadY + 2, BAM_D);
    p.set(cx + 2, loadY + 2, BAM_0);
    p.set(cx - 2, loadY + 3, BAM_D);
    p.set(cx,     loadY + 3, BAM_D);
    p.set(cx + 2, loadY + 3, BAM_0);
    p.rect(cx - 1, loadY + 4, 3, 1, BAM_0);
    p.set(cx - 1, loadY + 4, BAM_D);
  }
  return p;
}

function drawChiSenTorso(ty, shiftX = 0, back = false) {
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
// 1. DỰNG chi_sen.lam.png (48x128)
// ============================================================
function buildLam() {
  const sheet = new P(48, 128);

  // --- ROW 0: XUỐNG ---
  for (let col = 0; col < 2; col++) {
    const f = new P(FW, FH);
    const still = getFrame(ch.still, 0, 0);
    const head = extractHead(still, 17);
    const lean = col === 1 ? 2 : 0;

    layOutlined(f, drawFrontLegs(Math.min(1, lean), 1));
    layOutlined(f, drawChiSenTorso(19 + lean, col === 0 ? 1 : 0, false));
    blit(f, head, col === 0 ? 1 : 0, lean);

    // Thúng tre đậy lá sen xanh (tai nơ lệch +1 sang phải ở col 1 để lộ trọn giữa 2 bàn tay!)
    layOutlined(f, drawGroundThung(5, 27, col === 1, 1));

    if (col === 0) {
      const armL = new P(FW, FH);
      drawArm(armL, 8, 20, 6, 25, SHIRT_D, SHIRT_L, SKIN_D, SKIN_L, true);
      layOutlined(f, armL);

      const armR = new P(FW, FH);
      drawArm(armR, 17, 20, 20, 18, SHIRT_D, SHIRT_M, SKIN_D, SKIN_L, true);
      layOutlined(f, armR);
      layOutlined(f, drawXauTien(20, 19));
    } else {
      const armL = new P(FW, FH);
      drawArm(armL, 7, 22, 3, 27, SHIRT_D, SHIRT_L, SKIN_D, SKIN_L, true);
      layOutlined(f, armL);

      const armR = new P(FW, FH);
      drawArm(armR, 15, 22, 13, 25, SHIRT_D, SHIRT_M, SHIRT_D, SHIRT_M, true);
      drawArm(armR, 13, 25, 8, 27, SHIRT_D, SHIRT_M, SKIN_D, SKIN_L, true);
      layOutlined(f, armR);
    }

    sealOutline(f);
    sheet.put(f, col * FW, 0 * FH);
  }

  // --- ROW 1: LÊN ---
  for (let col = 0; col < 2; col++) {
    const f = new P(FW, FH);
    const still = getFrame(ch.still, 0, 1);
    const head = extractHead(still, 17);
    const lean = col === 1 ? 2 : 0;

    layOutlined(f, drawFrontLegs(Math.min(1, lean), 1));
    layOutlined(f, drawGroundThung(5, 26, col === 1, 0));

    if (col === 0) {
      const armL = new P(FW, FH);
      drawArm(armL, 8, 20, 6, 25, SHIRT_D, SHIRT_L, SKIN_D, SKIN_L, true);
      layOutlined(f, armL);

      const armR = new P(FW, FH);
      drawArm(armR, 17, 20, 20, 18, SHIRT_D, SHIRT_M, SKIN_D, SKIN_L, true);
      layOutlined(f, armR);
      layOutlined(f, drawXauTien(20, 19));
    } else {
      const armL = new P(FW, FH);
      drawArm(armL, 7, 22, 4, 25, SHIRT_D, SHIRT_L, SKIN_D, SKIN_L, true);
      layOutlined(f, armL);
      const armR = new P(FW, FH);
      drawArm(armR, 15, 22, 13, 25, SHIRT_D, SHIRT_M, SKIN_D, SKIN_M, true);
      layOutlined(f, armR);
    }

    layOutlined(f, drawChiSenTorso(19 + lean, col === 0 ? 1 : 0, true));
    for (let y = 18; y <= 22; y++) {
      for (let x = 9; x <= 14; x++) {
        const c = still.get(x, y);
        if (c === PANT_D || c === PANT_L || c === '#51465C') f.set(x + (col === 0 ? 1 : 0), y + lean, c);
      }
    }
    blit(f, head, col === 0 ? 1 : 0, lean);

    sealOutline(f);
    sheet.put(f, col * FW, 1 * FH);
  }

  // --- ROW 3: PHẢI ---
  const rightFrames = [];
  for (let col = 0; col < 2; col++) {
    const f = new P(FW, FH);
    const still = getFrame(ch.still, 0, 3);
    const head = extractHead(still, 17);
    const lean = col === 1 ? 2 : 0;

    // 1. Hai chân trụ vững
    const legs = new P(FW, FH);
    legs.rect(4, 25 + Math.min(1, lean), 4, 2, PANT_D);
    legs.rect(3, 27 + Math.min(1, lean), 3, 2 - Math.min(1, lean), PANT_D);
    legs.rect(2, 29, 3, 1, PANT_D);
    legs.set(2, 30, SKIN_S); legs.set(3, 30, SKIN_D); legs.set(4, 30, SKIN_S);
    legs.rect(8, 25 + Math.min(1, lean), 4, 2, PANT_L);
    legs.rect(9, 27 + Math.min(1, lean), 3, 2 - Math.min(1, lean), PANT_L);
    legs.rect(9, 29, 3, 1, PANT_D);
    legs.set(9, 30, SKIN_S); legs.set(10, 30, SKIN_L); legs.set(11, 30, SKIN_M);
    layOutlined(f, legs);

    // 2. Thân áo đỏ gấc cúi gập về phía thúng ở col 1
    const torso = new P(FW, FH);
    const ty = 19 + lean;
    torso.rect(5 + (col === 1 ? 1 : 0), ty, 7, 2, SHIRT_L);
    torso.rect(5, ty + 2, 7, 4 - (col === 1 ? 1 : 0), SHIRT_M);
    torso.rect(5, ty + 2, 2, 4 - (col === 1 ? 1 : 0), SHIRT_D);
    torso.rect(10 + (col === 1 ? 1 : 0), ty + 1, 2, 3, SHIRT_L);
    layOutlined(f, torso);

    blit(f, head, col === 0 ? -1 : 0, lean);

    // 3. Thúng tre đậy lá sen đặt trước chân
    layOutlined(f, drawGroundThung(18, 27, col === 1, 0));

    if (col === 0) {
      // Col 0: tay gần nâng xâu tiền đồng óng ánh rủ ở x=18, y=19..23 (thoáng hẳn khỏi nón và tay!)
      const farArm = new P(FW, FH);
      drawArm(farArm, 11, 21, 14, 22, SHIRT_D, SHIRT_D, SKIN_D, SKIN_M, true);
      layOutlined(f, farArm);

      const nearArm = new P(FW, FH);
      drawArm(nearArm, 8, 20, 16, 18, SHIRT_D, SHIRT_L, SKIN_D, SKIN_L, true);
      layOutlined(f, nearArm);
      layOutlined(f, drawXauTien(18, 19));
    } else {
      // Col 1: tay xa (đỏ sẫm) vươn sang mép xa thúng; tay gần (đỏ sáng) gập khuỷu gọn xuống buộc mép gần — KHÔNG bị sọc song song!
      const farArm = new P(FW, FH);
      drawArm(farArm, 12, 22, 19, 25, SHIRT_D, SHIRT_D, SKIN_D, SKIN_D, false);
      layOutlined(f, farArm);

      const nearArm = new P(FW, FH);
      drawArm(nearArm, 8, 22, 11, 26, SHIRT_D, SHIRT_L, SHIRT_D, SHIRT_L, true);
      drawArm(nearArm, 11, 26, 15, 27, SHIRT_D, SHIRT_L, SKIN_D, SKIN_L, true);
      layOutlined(f, nearArm);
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
// 2. DỰNG chi_sen.ganh.png (192x128)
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

      const body = clearRegion(base, (x, y) => y >= 19 && y <= 27 && (x <= 7 || x >= 16));
      const f = new P(FW, FH);
      const poleY = 18 + bob;
      const loadY = 23 + loadBob;

      // Đòn gánh tre mảnh x=2..21 (lề sạch ở x=0 và x=23)
      const pole = new P(FW, FH);
      for (let x = 2; x <= 21; x++) {
        const sag = (x <= 4 || x >= 19) ? 1 : 0;
        pole.set(x, poleY + sag, x < 12 ? BAM_H : BAM_L);
      }

      blit(f, body);
      // Dùng dáng thúng gọn 4px ở x=3 (x=2..5) và x=19 (x=18..21) -> hở khe thoáng rõ với hông VÀ giữ lề sạch ngoài khung!
      layOutlined(f, drawThungLaSenLoad(3, 3, poleY + 1, loadY, true));
      layOutlined(f, drawThungLaSenLoad(20, 19, poleY + 1, loadY, true));
      layOutlined(f, pole);

      const headLimit = back ? 20 + bob : 17 + bob;
      for (let y = 0; y <= headLimit; y++) {
        for (let x = 2; x <= 21; x++) {
          const c = base.get(x, y);
          if (back && y > 17 + bob && (x < 9 || x > 14)) continue;
          if (c) f.set(x, y, c);
        }
      }

      const arms = new P(FW, FH);
      drawArm(arms, 8, 22 + bob, 6, poleY + 1, SHIRT_D, SHIRT_L, SKIN_D, SKIN_M, true);
      drawArm(arms, 15, 22 + bob, 17, poleY + 1, SHIRT_D, SHIRT_M, SKIN_D, SKIN_M, true);
      layOutlined(f, arms);

      sealOutline(f);
      sheet.put(f, k * FW, row * FH);
    }
  }

  // --- ROW 3 (PHẢI) & ROW 2 (TRÁI) ---
  for (let k = 0; k < 8; k++) {
    const base = getFrame(ch.walk, k, 3);
    const bob = BOB[k % 4];
    const loadBob = BOB[(k + 3) % 4];
    const swing = (k === 1 || k === 2) ? 1 : ((k === 5 || k === 6) ? -1 : 0);

    const cleanWalk = clearRegion(base, (x, y, c) =>
      y >= 19 && y <= 26 && (
        (x <= 8 || x >= 15) && (c === SKIN_L || c === SKIN_M || c === SKIN_D || c === SHIRT_D || c === SHIRT_M || c === SHIRT_L)
        || (y >= 22 && y <= 25 && (c === SKIN_L || c === SKIN_M || c === SKIN_D))
      )
    );
    // Vá gọn thân áo đỏ ở eo nếu phần bàn tay cũ để lại lỗ trống
    for (let y = 21 + bob; y <= 24 + bob; y++) {
      for (let x = 10; x <= 13; x++) {
        if (!cleanWalk.get(x, y)) cleanWalk.set(x, y, x === 10 ? SHIRT_D : SHIRT_M);
      }
    }

    const f = new P(FW, FH);
    const poleY = 19 + bob;
    const loadY = 23 + loadBob;

    blit(f, cleanWalk);

    // Dây quang buộc cố định tại đòn gánh (x=4 và x=19), bụng thúng đung đưa con lắc tự nhiên ±1px!
    layOutlined(f, drawThungLaSenLoad(4, 4 + Math.min(0, swing), poleY + 1, loadY, false));
    layOutlined(f, drawThungLaSenLoad(19, 19 + Math.max(0, swing), poleY + 1, loadY, false));

    const pole = new P(FW, FH);
    for (let x = 2; x <= 21; x++) {
      const sag = (x <= 4 || x >= 19) ? 1 : 0;
      pole.set(x, poleY + sag, x < 14 ? BAM_H : BAM_L);
    }
    layOutlined(f, pole);

    for (let y = 0; y <= 17 + bob; y++) {
      for (let x = 2; x <= 21; x++) {
        const c = base.get(x, y);
        if (c) f.set(x, y, c);
      }
    }

    const arm = new P(FW, FH);
    drawArm(arm, 10, 21 + bob, 11, 23 + bob, SHIRT_D, SHIRT_L, SHIRT_D, SHIRT_L, true);
    drawArm(arm, 11, 23 + bob, 14, poleY, SHIRT_D, SHIRT_L, SKIN_D, SKIN_M, true);
    layOutlined(f, arm);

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
