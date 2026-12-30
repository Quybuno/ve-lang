// Bà Tơ (bán nước chè):
// - ba_to.lam.png (48x128): nghiêng ấm đất rót nước vào bát
// - ba_to.ganh.png (192x128): gánh một đầu nồi nước, một đầu chõng bát
const H = require('./nghe_chung.js');
const { P, M, O, FW, FH, loadChar, getFrame, line, layOutlined, blit, sealOutline, extractHead, clearRegion, drawArm, saveAndInspect } = H;

const ch = loadChar('ba_to');

const SHIRT_D = '#47291B', SHIRT_M = '#6B4336', SHIRT_L = '#8D5D48';
const PANT_D = '#2C222F', PANT_L = '#3B2F42';
const SKIN_S = '#8A4A30', SKIN_D = '#C67C52', SKIN_M = '#EBAC7C', SKIN_L = '#FFD3A6';
const BOWL_D = '#8D8990', BOWL_M = '#AFABAC', BOWL_L = '#CDC9C4', BOWL_H = '#E9E5DC';
// Ấm đất nung tông đất sáng ấm (dat[0..4]) để tách biệt rõ khỏi áo nâu sồng!
const POT_0 = M.dat[0], POT_1 = M.dat[1], POT_2 = M.dat[2], POT_3 = M.dat[3], POT_4 = M.dat[4];
const POLE_D = M.treKho[1], POLE_M = M.treKho[2], POLE_L = M.treKho[3], POLE_H = M.treKho[4];
const ROPE_D = M.go[1], ROPE_L = M.treKho[2];
const TEA_D = M.tre[3], TEA_L = M.tre[4], TEA_H = M.tranh[5];

// Ấm đất nung Bắc Bộ: bầu đất nung ấm sáng, nắp có núm, vòi dài rõ, quai cong
function drawTeapot(cx, cy, dir = 1, tilt = 0) {
  const p = new P(FW, FH);
  if (!tilt) {
    p.rect(cx - 2, cy - 1, 5, 3, POT_2);
    p.rect(cx - 1, cy + 2, 3, 1, POT_1);
    p.set(cx - 1, cy - 1, POT_4);
    p.set(cx,     cy - 1, POT_3);
    p.set(cx - 1, cy,     POT_3);
    p.set(cx + 2, cy + 1, POT_0);
    // Nắp + núm
    p.rect(cx - 1, cy - 2, 3, 1, POT_3);
    p.set(cx, cy - 3, POT_4);
    // Vòi ấm vươn cong lên
    p.set(cx + dir * 3, cy,     POT_2);
    p.set(cx + dir * 3, cy - 1, POT_3);
    p.set(cx + dir * 4, cy - 2, POT_4);
    // Quai ấm gọn (chỉ ra 3px để không chạm mép khung)
    p.set(cx - dir * 3, cy - 1, POT_1);
    p.set(cx - dir * 3, cy,     POT_1);
    p.set(cx - dir * 3, cy + 1, POT_0);
  } else {
    p.rect(cx - 2, cy - 1, 5, 3, POT_2);
    p.rect(cx - 1, cy + 2, 3, 1, POT_1);
    p.set(cx - 1, cy - 1, POT_4);
    p.set(cx,     cy - 1, POT_3);
    p.set(cx - 1, cy,     POT_3);
    p.set(cx + 2, cy + 1, POT_0);
    // Nắp nghiêng theo chiều rót
    p.set(cx,           cy - 2, POT_3);
    p.set(cx + dir * 1, cy - 2, POT_4);
    p.set(cx + dir * 2, cy - 2, POT_3);
    // Vòi chúc thẳng xuống rót
    p.set(cx + dir * 3, cy,     POT_3);
    p.set(cx + dir * 4, cy + 1, POT_4);
    // Quai hếch lên sau
    p.set(cx - dir * 3, cy - 2, POT_2);
    p.set(cx - dir * 3, cy - 1, POT_1);
    p.set(cx - dir * 3, cy,     POT_0);
  }
  return p;
}

// Bát nước chè sành sứ (miệng rộng 5px, có mặt trà xanh vàng khi đầy)
function drawBowl(cx, cy, filled = false) {
  const p = new P(FW, FH);
  p.set(cx - 2, cy, BOWL_H);
  p.set(cx - 1, cy, filled ? TEA_L : BOWL_L);
  p.set(cx,     cy, filled ? TEA_H : BOWL_H);
  p.set(cx + 1, cy, filled ? TEA_D : BOWL_M);
  p.set(cx + 2, cy, BOWL_L);
  p.set(cx - 2, cy + 1, BOWL_L);
  p.set(cx - 1, cy + 1, BOWL_H);
  p.set(cx,     cy + 1, BOWL_L);
  p.set(cx + 1, cy + 1, BOWL_M);
  p.set(cx + 2, cy + 1, BOWL_D);
  p.set(cx - 1, cy + 2, BOWL_M);
  p.set(cx,     cy + 2, BOWL_D);
  p.set(cx + 1, cy + 2, BOWL_D);
  return p;
}

// Dòng nước chè rót tự nhiên (rơi cong gần thẳng đứng, mượt và không tạo viền đôi dày trên áo)
function paintTeaStream(dst, x0, y0, x1, y1, addOutlineInAir = true) {
  const pts = [];
  const steps = Math.max(Math.abs(x1 - x0), Math.abs(y1 - y0), 1);
  for (let i = 0; i <= steps; i++) {
    const t = i / steps;
    const x = Math.round(x0 + (x1 - x0) * Math.pow(t, 0.75));
    const y = Math.round(y0 + (y1 - y0) * t);
    pts.push([x, y, i]);
  }
  if (addOutlineInAir) {
    for (const [x, y] of pts) {
      for (const [a, b] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) {
        if (!dst.get(x + a, y + b)) dst.set(x + a, y + b, O);
      }
    }
  }
  for (const [x, y, i] of pts) {
    dst.set(x, y, i % 2 === 0 ? TEA_H : TEA_L);
  }
}

// Thân áo nâu sồng bà Tơ có nếp vải tự nhiên (khớp ba_to.png)
function drawFrontTorso(ty, shiftX = 0, back = false) {
  const p = new P(FW, FH);
  p.rect(8 + shiftX, ty, 8, 1, back ? SHIRT_M : PANT_D);
  p.rect(7 + shiftX, ty + 1, 10, 5, SHIRT_M);
  // Mảng sáng trên-trái tự nhiên
  p.rect(8 + shiftX, ty + 1, 5, 2, SHIRT_L);
  p.rect(8 + shiftX, ty + 4, 6, 2, SHIRT_L);
  // Nếp ngang thắt lưng mảnh nhẹ (chỉ bên trong)
  p.rect(8 + shiftX, ty + 3, 8, 1, SHIRT_M);
  p.set(14 + shiftX, ty + 3, SHIRT_D);
  p.set(15 + shiftX, ty + 3, SHIRT_D);
  p.rect(15 + shiftX, ty + 1, 2, 4, SHIRT_D);
  return p;
}

// Nồi nước chè đất tròn gọn 4×4 treo quang (cho .ganh — gọn gàng tách khỏi thân!)
function drawTeaPotLoad(cx, poleY, loadY) {
  const p = new P(FW, FH);
  // Dây quang chữ V mảnh
  line(p, cx, poleY + 1, cx - 1, loadY + 1, ROPE_L);
  line(p, cx, poleY + 1, cx + 2, loadY + 1, ROPE_D);
  // Núm & nắp nồi
  p.set(cx, loadY - 1, POT_4);
  p.set(cx + 1, loadY - 1, POT_3);
  p.rect(cx - 1, loadY, 4, 1, POT_3);
  p.set(cx - 1, loadY, POT_4);
  // Bầu nồi tròn 4×3 + đáy bo 2px
  p.rect(cx - 1, loadY + 1, 4, 3, POT_2);
  p.set(cx - 1, loadY + 1, POT_4);
  p.set(cx,     loadY + 1, POT_3);
  p.set(cx + 2, loadY + 2, POT_1);
  p.set(cx + 2, loadY + 3, POT_0);
  p.set(cx,     loadY + 4, POT_1);
  p.set(cx + 1, loadY + 4, POT_0);
  return p;
}

// Chõng tre phẳng xếp chồng bát gọn gàng (đáy phẳng sạch sẽ, KHÔNG có răng cưa!)
function drawBowlRackLoad(cx, poleY, loadY) {
  const p = new P(FW, FH);
  // Dây quang rẽ xuống hai mép chõng phẳng
  line(p, cx, poleY + 1, cx - 2, loadY + 3, ROPE_L);
  line(p, cx, poleY + 1, cx + 2, loadY + 3, ROPE_D);
  // Chồng bát sành trắng-xám 2 tầng rõ nét trên mặt chõng
  p.set(cx - 1, loadY + 1, BOWL_H);
  p.set(cx,     loadY + 1, BOWL_L);
  p.set(cx + 1, loadY + 1, BOWL_M);
  p.set(cx - 2, loadY + 2, BOWL_H);
  p.set(cx - 1, loadY + 2, BOWL_L);
  p.set(cx,     loadY + 2, BOWL_H);
  p.set(cx + 1, loadY + 2, BOWL_L);
  p.set(cx + 2, loadY + 2, BOWL_D);
  // Mâm tre phẳng dày 2px: viền sáng trên + nan tối dưới (đáy phẳng lì!)
  p.rect(cx - 2, loadY + 3, 5, 1, POLE_L);
  p.set(cx - 2, loadY + 3, POLE_H);
  p.set(cx + 2, loadY + 3, POLE_M);
  p.rect(cx - 2, loadY + 4, 5, 1, POLE_D);
  p.set(cx - 1, loadY + 4, POLE_M);
  p.set(cx + 1, loadY + 4, POLE_M);
  return p;
}

// ============================================================
// 1. DỰNG ba_to.lam.png (48x128)
// ============================================================
function buildLam() {
  const sheet = new P(48, 128);

  // --- ROW 0: XUỐNG ---
  for (let col = 0; col < 2; col++) {
    const f = new P(FW, FH);
    const still = getFrame(ch.still, 0, 0);
    const head = extractHead(still, 18);
    const lean = col === 1 ? 1 : 0;

    // Chân trụ rộng vững, col 1 dồn trọng tâm chùn gối
    const legs = new P(FW, FH);
    legs.rect(7, 25 + lean, 10, 2, PANT_D);
    legs.rect(8, 26 + lean, 8, 1, PANT_L);
    legs.rect(6, 27 + lean, 4, 2 - lean, PANT_L);
    legs.rect(6, 27 + lean, 1, 2 - lean, PANT_D);
    legs.rect(14, 27 + lean, 4, 2 - lean, PANT_L);
    legs.rect(17, 27 + lean, 1, 2 - lean, PANT_D);
    legs.set(6, 29, PANT_D); legs.set(7, 29, PANT_D); legs.set(8, 29, PANT_D);
    legs.set(6, 30, SKIN_M); legs.set(7, 30, SKIN_S); legs.set(8, 30, SHIRT_M);
    legs.set(15, 29, PANT_D); legs.set(16, 29, PANT_D); legs.set(17, 29, PANT_D);
    legs.set(15, 30, SHIRT_M); legs.set(16, 30, SKIN_S); legs.set(17, 30, SKIN_M);
    layOutlined(f, legs);

    layOutlined(f, drawFrontTorso(19 + lean, lean, false));
    blit(f, head, lean, lean);

    // Tay trái nâng ấm đất sang bên trái ngực
    const armL = new P(FW, FH);
    drawArm(armL, 7 + lean, 21, col === 0 ? 4 : 5, col === 0 ? 22 : 21, SHIRT_D, SHIRT_L, SKIN_D, SKIN_L, true);
    layOutlined(f, armL);

    // Tay phải bưng bát hứng ngay dưới vòi ấm
    const armR = new P(FW, FH);
    drawArm(armR, 16 + lean, 21 + lean, col === 0 ? 18 : 16, col === 0 ? 25 : 26, SHIRT_D, SHIRT_M, SKIN_D, SKIN_M, true);
    layOutlined(f, armR);

    // Bát nước chè: col 0 ở (19,24), col 1 đưa vào dưới vòi ấm (14,25)
    const bowl = drawBowl(col === 0 ? 19 : 14, col === 0 ? 24 : 25, col === 1);
    layOutlined(f, bowl);

    // Ấm đất: col 0 ở (6,21), col 1 nâng & nghiêng gần tâm (8,20) với vòi ở (12,21)
    const pot = drawTeapot(col === 0 ? 6 : 8, col === 0 ? 21 : 20, 1, col);
    layOutlined(f, pot);

    // Dòng nước chè chảy cong mềm từ vòi (12,21) xuống lòng bát (14,25) — không bị viền đen đôi trên áo!
    if (col === 1) {
      paintTeaStream(f, 12, 22, 14, 25, true);
    }

    sealOutline(f);
    sheet.put(f, col * FW, 0 * FH);
  }

  // --- ROW 1: LÊN ---
  for (let col = 0; col < 2; col++) {
    const f = new P(FW, FH);
    const still = getFrame(ch.still, 0, 1);
    const head = extractHead(still, 18);
    const lean = col === 1 ? 1 : 0;

    const legs = new P(FW, FH);
    legs.rect(7, 25 + lean, 10, 2, PANT_D);
    legs.rect(6, 27 + lean, 4, 2 - lean, PANT_L);
    legs.rect(14, 27 + lean, 4, 2 - lean, PANT_L);
    legs.rect(6, 29, 3, 2, SHIRT_M);
    legs.rect(15, 29, 3, 2, SHIRT_M);
    legs.set(6, 30, SHIRT_D); legs.set(17, 30, SHIRT_D);
    layOutlined(f, legs);

    // Bát (bên phải ngoài vai x=19) và ấm đất (bên trái ngoài vai x=5, cách mép x=0 ít nhất 1px!)
    const bowl = drawBowl(19, col === 0 ? 23 : 24, col === 1);
    layOutlined(f, bowl);
    const pot = drawTeapot(5, col === 0 ? 20 : 19, 1, col);
    layOutlined(f, pot);

    const armL = new P(FW, FH);
    drawArm(armL, 7, 21 + lean, 5, col === 0 ? 21 : 20, SHIRT_D, SHIRT_L, SKIN_D, SKIN_L, true);
    layOutlined(f, armL);
    const armR = new P(FW, FH);
    drawArm(armR, 16, 21 + lean, 18, col === 0 ? 24 : 25, SHIRT_D, SHIRT_M, SKIN_D, SKIN_M, true);
    layOutlined(f, armR);

    layOutlined(f, drawFrontTorso(19 + lean, 0, true));
    blit(f, head, 0, lean);

    // Khói trà/bọt nhỏ bốc lên trên miệng bát khi vừa rót xong (col 1) -> rõ hành động ở góc sau lưng!
    if (col === 1) {
      f.set(19, 22, BOWL_H);
      f.set(20, 21, BOWL_L);
    }

    sealOutline(f);
    sheet.put(f, col * FW, 1 * FH);
  }

  // --- ROW 3: PHẢI ---
  const rightFrames = [];
  for (let col = 0; col < 2; col++) {
    const f = new P(FW, FH);
    const still = getFrame(ch.still, 0, 3);
    const head = extractHead(still, 18);
    const lean = col === 1 ? 1 : 0;

    // 1. Tay xa đưa ra trước đỡ bát chè
    const farArm = new P(FW, FH);
    drawArm(farArm, 10, 22 + lean, col === 0 ? 17 : 18, col === 0 ? 25 : 26, SHIRT_D, SHIRT_M, SKIN_D, SKIN_M, true);
    layOutlined(f, farArm);

    // 2. Hai chân bước trụ vững
    const legs = new P(FW, FH);
    legs.rect(6, 25 + lean, 3, 2, PANT_D);
    legs.rect(4, 27 + lean, 3, 2 - lean, PANT_D);
    legs.set(3, 29, PANT_D); legs.set(4, 29, PANT_D); legs.set(5, 29, PANT_D);
    legs.set(3, 30, SHIRT_D); legs.set(4, 30, SHIRT_M); legs.set(5, 30, SKIN_D);
    legs.rect(9, 25 + lean, 4, 2, PANT_L);
    legs.rect(10, 27 + lean, 3, 2 - lean, PANT_L);
    legs.set(10, 29, PANT_D); legs.set(11, 29, PANT_D); legs.set(12, 29, PANT_D);
    legs.set(10, 30, SHIRT_M); legs.set(11, 30, SKIN_S); legs.set(12, 30, SKIN_M); legs.set(13, 30, SKIN_L);
    layOutlined(f, legs);

    // 3. Thân áo khom lưng về trước
    const torso = new P(FW, FH);
    const ty = 19 + lean;
    torso.rect(6 + lean, ty, 6, 2, SHIRT_L);
    torso.rect(5, ty + 2, 7, 4, SHIRT_M);
    torso.rect(5, ty + 2, 2, 4, SHIRT_D);
    torso.rect(10 + lean, ty + 1, 2, 4, SHIRT_L);
    layOutlined(f, torso);

    // 4. Đầu cụ lùi nhẹ và cúi 1px khi rót -> trọn gương mặt hiền!
    blit(f, head, -1 + lean, lean);

    // 5. Bát nước chè ở phía trước-dưới
    const bowl = drawBowl(19, col === 0 ? 24 : 25, col === 1);
    layOutlined(f, bowl);

    // 6. Tay gần cầm quai ấm đất
    const nearArm = new P(FW, FH);
    drawArm(nearArm, 8, 21 + lean, col === 0 ? 11 : 12, col === 0 ? 22 : 21, SHIRT_D, SHIRT_L, SKIN_D, SKIN_L, true);
    layOutlined(f, nearArm);

    // 7. Ấm đất nung ấm sáng nổi rõ phía trước ngực
    const pot = drawTeapot(col === 0 ? 14 : 15, col === 0 ? 21 : 20, 1, col);
    layOutlined(f, pot);

    // 8. Dòng nước chè rót rõ giữa không trung từ vòi (19, 21) thẳng xuống bát (19, 25)!
    if (col === 1) {
      paintTeaStream(f, 19, 22, 19, 25, true);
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
// 2. DỰNG ba_to.ganh.png (192x128)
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

      // Đòn gánh tre mảnh 1px cong mềm (x=1..22, vẫn chừa khoảng sạch với tải gọn!)
      const pole = new P(FW, FH);
      for (let x = 1; x <= 22; x++) {
        const sag = (x <= 4 || x >= 19) ? 1 : 0;
        pole.set(x, poleY + sag, x < 12 ? POLE_H : POLE_L);
      }

      // Nâng tải lên 1px (loadY=23+loadBob) và tách hai đầu ra x=3 và x=20 -> hở rõ khe trống giữa thân và quang gánh!
      const leftCX = 3, rightCX = 20;
      const loadY = 23 + loadBob;
      const leftLoad = back ? drawBowlRackLoad(leftCX, poleY + 1, loadY) : drawTeaPotLoad(leftCX, poleY + 1, loadY);
      const rightLoad = back ? drawTeaPotLoad(rightCX, poleY + 1, loadY) : drawBowlRackLoad(rightCX, poleY + 1, loadY);

      blit(f, body);
      layOutlined(f, leftLoad);
      layOutlined(f, rightLoad);
      layOutlined(f, pole);

      // Giữ trọn phần đầu (và búi tóc sau gáy ở row 1)
      const headLimit = back ? 20 + bob : 18 + bob;
      for (let y = 0; y <= headLimit; y++) {
        for (let x = 5; x <= 19; x++) {
          const c = base.get(x, y);
          if (back && y > 17 + bob && (x < 9 || x > 14)) continue;
          if (c) f.set(x, y, c);
        }
      }

      // Hai tay giơ nắm đòn gánh hai bên vai
      const arms = new P(FW, FH);
      drawArm(arms, 8, 22 + bob, 6, poleY + 1, SHIRT_D, SHIRT_L, SKIN_D, SKIN_L, true);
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
    // Đung đưa nhẹ ±1px theo bước chân (chẵn/lẻ nhịp)
    const swing = (k === 1 || k === 2) ? 1 : ((k === 5 || k === 6) ? -1 : 0);

    // Xóa sạch phần tay vung thò ra trước/sau trong ba_to.di.png
    const cleanWalk = clearRegion(base, (x, y, c) =>
      y >= 19 && y <= 26 && (x <= 7 || x >= 15) &&
      (c === SKIN_L || c === SKIN_M || c === SKIN_D || c === SHIRT_D || c === SHIRT_M || c === SHIRT_L)
    );

    const f = new P(FW, FH);
    const poleY = 19 + bob;
    const loadY = 23 + loadBob;

    blit(f, cleanWalk);

    // Đầu sau: chõng bát phẳng; Đầu trước: nồi nước chè tròn có nắp (có đung đưa nhịp nhàng!)
    layOutlined(f, drawBowlRackLoad(4 + Math.min(0, swing), poleY + 1, loadY));
    layOutlined(f, drawTeaPotLoad(19 + Math.max(0, swing), poleY + 1, loadY));

    // Đòn gánh tre mảnh 1px chạy dọc ngang vai (x=2..21)
    const pole = new P(FW, FH);
    for (let x = 2; x <= 21; x++) {
      const sag = (x <= 4 || x >= 19) ? 1 : 0;
      pole.set(x, poleY + sag, x < 14 ? POLE_H : POLE_L);
    }
    layOutlined(f, pole);

    // Giữ trọn mặt, cằm, khăn trên vai (y <= 18 + bob)
    for (let y = 0; y <= 18 + bob; y++) {
      for (let x = 4; x <= 18; x++) {
        const c = base.get(x, y);
        if (c) f.set(x, y, c);
      }
    }

    // Tay gần cong khuỷu rõ ràng đưa lên nắm chắc đòn gánh trước vai
    const arm = new P(FW, FH);
    drawArm(arm, 10, 21 + bob, 11, 23 + bob, SHIRT_D, SHIRT_L, SHIRT_D, SHIRT_L, true);
    drawArm(arm, 11, 23 + bob, 14, poleY, SHIRT_D, SHIRT_L, SKIN_D, SKIN_L, true);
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
