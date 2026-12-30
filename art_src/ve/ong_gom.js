// Vẽ ong_gom.lam.png (48x128: ngồi xổm nặn chum trên bàn xoay)
// và ong_gom.ganh.png (192x128: quang gánh hai chiếc chum gốm).
const path = require('path');
const C = require('./chung_nghe.js');
const { P, M, O, FW, FH, BOB8, lay, sealOutline, line, box, copyHead, cropFrame } = C;

const ch = C.loadChar('ong_gom');

// Bảng màu của Ông Gốm
const SH_D = '#6A4A30', SH_M = '#8F6840', SH_L = '#B38955';
const PT_D = '#2C222F', PT_M = '#3B2F42', PT_L = '#51465C';
const TW_D = '#8F816A', TW_M = '#B8AA8B', TW_L = '#D9CDAB';
const SK_D = '#C67C52', SK_M = '#EBAC7C', SK_L = '#FFD3A6';
const SD_D = '#47291B';
const BD_D = '#CDC9C4', BD_L = '#E9E5DC';
const WH_D = '#6A6670', WH_M = '#8D8990', WH_L = '#CDC9C4';
const CLAY = M.dat;     // 0:#8A5836 1:#B0733F 2:#CC8B50 3:#E0A462 4:#EDBB7E 5:#F8D7A4
const CLAY_D = M.go[1]; // #5D3922
const POLE = M.treKho;
const ROPE_D = M.go[0], ROPE_L = M.go[2];
const BASE_D = M.goToi[1], BASE_M = M.goToi[2];

const BEARD_SET = new Set([BD_D, BD_L]);
const keepBeard = (x, y, c) => y <= 18 && (BEARD_SET.has(c) || (c === O && y <= 18 && x >= 8 && x <= 16));

function drawTowelBlock(p, x, y, h = 5) {
  for (let j = 0; j < h; j++) {
    p.set(x, y + j, j === h - 1 ? TW_D : TW_L);
    p.set(x + 1, y + j, j === h - 1 ? TW_D : TW_L);
    p.set(x + 2, y + j, j === h - 1 ? TW_D : TW_M);
  }
}

// Bàn xoay gốm: đĩa đá xám trên đế gỗ tối, vệt sáng chạy hẳn từ trái sang phải để thấy đang xoay
function drawWheel(layer, cx, yDisk, phase) {
  box(layer, cx - 2, yDisk + 2, 5, 2, BASE_D);
  box(layer, cx - 3, yDisk + 4, 7, 1, BASE_M);
  for (let x = cx - 4; x <= cx + 4; x++) {
    const edge = Math.abs(x - cx) === 4;
    layer.set(x, yDisk, edge ? WH_M : WH_L);
    layer.set(x, yDisk + 1, edge ? WH_D : WH_M);
    if (!edge) layer.set(x, yDisk + 2, WH_D);
  }
  const mx = phase ? cx + 1 : cx - 2;
  layer.set(mx, yDisk + 1, BD_L);
  layer.set(mx + 1, yDisk + 1, BD_L);
  layer.set(phase ? cx - 2 : cx + 2, yDisk, WH_D);
}

// Chiếc chum đất sét trên bàn xoay (phase 0: khối bầu thấp; phase 1: vuốt cao rõ cổ thắt + miệng loe!)
function drawChumOnWheel(layer, cx, yBase, tall) {
  if (!tall) {
    box(layer, cx - 2, yBase, 5, 1, CLAY_D);
    box(layer, cx - 3, yBase - 2, 7, 2, CLAY[1]);
    box(layer, cx - 2, yBase - 2, 3, 2, CLAY[2]);
    layer.set(cx - 2, yBase - 2, CLAY[4]);
    layer.set(cx + 3, yBase - 1, CLAY_D);
    box(layer, cx - 2, yBase - 3, 5, 1, CLAY[2]);
    layer.set(cx - 2, yBase - 3, CLAY[3]);
    layer.set(cx + 2, yBase - 3, CLAY[0]);
    box(layer, cx - 2, yBase - 4, 5, 1, CLAY[3]);
    layer.set(cx, yBase - 4, CLAY_D);
  } else {
    box(layer, cx - 2, yBase, 5, 1, CLAY_D);
    box(layer, cx - 3, yBase - 3, 7, 3, CLAY[1]);
    box(layer, cx - 2, yBase - 3, 3, 2, CLAY[2]);
    layer.set(cx - 2, yBase - 3, CLAY[5]); // ánh bóng đất ướt trên trái
    layer.set(cx - 1, yBase - 3, CLAY[4]);
    layer.set(cx - 2, yBase - 2, CLAY[3]);
    layer.set(cx + 3, yBase - 1, CLAY_D);
    // Vai thu gọn + cổ thắt rõ ràng
    box(layer, cx - 2, yBase - 4, 5, 1, CLAY[2]);
    layer.set(cx - 2, yBase - 4, CLAY[3]);
    box(layer, cx - 1, yBase - 5, 3, 1, CLAY[0]);
    layer.set(cx - 1, yBase - 5, CLAY[2]);
    // Miệng chum loe rộng 5px (vành sáng, lòng tối)
    box(layer, cx - 2, yBase - 6, 5, 1, CLAY[3]);
    layer.set(cx - 2, yBase - 6, CLAY[4]);
    layer.set(cx, yBase - 6, CLAY_D);
    layer.set(cx + 2, yBase - 6, CLAY[0]);
  }
}

// =============== 1. ONG_GOM.LAM.PNG (48x128) ===============
function buildLamFrame(row, col) {
  const f = new P(FW, FH);
  const still = cropFrame(ch.still, 0, row);
  const shape = col === 1;

  if (row === 0) {
    // XUỐNG: Ngồi xổm bo tròn hai đầu gối, râu trắng thoáng hoàn toàn trên miệng chum!
    const legs = new P(FW, FH);
    // Hai đầu gối bo tròn trên-ngoài (không vuông khối)
    box(legs, 4, 22, 3, 2, PT_L);
    box(legs, 3, 24, 4, 5, PT_M); box(legs, 3, 24, 1, 5, PT_D);
    box(legs, 17, 22, 3, 2, PT_L);
    box(legs, 17, 24, 4, 5, PT_M); box(legs, 20, 24, 1, 5, PT_D);
    // Bàn chân đạp đất
    box(legs, 3, 29, 4, 2, SD_D); legs.set(4, 29, SK_M);
    box(legs, 17, 29, 4, 2, SD_D); legs.set(19, 29, SK_M);
    lay(f, legs);

    const ty = shape ? 17 : 18;
    const torso = new P(FW, FH);
    box(torso, 6, ty, 12, 6, SH_M);
    box(torso, 6, ty, 2, 6, SH_D);
    box(torso, 16, ty, 2, 6, SH_D);
    box(torso, 8, ty, 3, 2, SH_L);
    drawTowelBlock(torso, 14, ty, 4);
    lay(f, torso);

    // Bàn xoay + chum đặt giữa hai đầu gối (đĩa y=26, miệng chum cao nhất y=20)
    const pot = new P(FW, FH);
    drawWheel(pot, 12, 26, shape);
    drawChumOnWheel(pot, 12, 26, shape);
    lay(f, pot);

    // Hai tay ôm nặn hai bên thân/cổ chum (không chạm râu!)
    const arms = new P(FW, FH);
    const hy = shape ? 21 : 23;
    line(arms, 6, ty + 2, 8, hy, SH_M, 2);
    box(arms, 8, hy, 2, 2, SK_L); arms.set(9, hy + 1, SK_M);
    line(arms, 17, ty + 2, 15, hy, SH_D, 2);
    box(arms, 14, hy, 2, 2, SK_M); arms.set(14, hy, SK_L);
    lay(f, arms);

    // Đầu + râu trắng hạ 2-3px (đáy râu y=19..20 -> giữ nguyên trọn bộ râu + viền!)
    const head = new P(FW, FH);
    copyHead(head, still, 15, 0, shape ? 2 : 3, keepBeard);
    f.put(head, 0, 0);
  } else if (row === 1) {
    // LÊN: Ngồi xổm hơi chếch trái (x=2..13), bàn xoay + chum đất sáng rực rõ nét bên phải (cx=17)!
    const pot = new P(FW, FH);
    drawWheel(pot, 17, 22, shape);
    drawChumOnWheel(pot, 17, 22, shape);
    lay(f, pot);

    // Chỉ một tay phải vươn gọn tới chạm mép trái của chum (KHÔNG vẽ đè cắt ngang thân chum!)
    const hy = shape ? 18 : 20;
    const arm = new P(FW, FH);
    line(arm, 11, 20, 14, hy, SH_M, 2);
    box(arm, 13, hy, 2, 2, SK_L);
    lay(f, arm);

    // Dáng ngồi xổm quay lưng rõ hai gối chĩa hai bên và hai gót chân sát nhau
    const legs = new P(FW, FH);
    box(legs, 3, 24, 11, 4, PT_M); box(legs, 3, 24, 11, 1, PT_D);
    box(legs, 2, 25, 2, 3, PT_L); // đầu gối trái nhô nhẹ
    box(legs, 13, 25, 2, 3, PT_D); // đầu gối phải
    box(legs, 4, 28, 3, 2, SD_D); legs.set(5, 29, SK_D);
    box(legs, 10, 28, 3, 2, SD_D); legs.set(11, 29, SK_D);
    box(legs, 4, 30, 3, 1, SD_D); box(legs, 10, 30, 3, 1, SD_D);
    lay(f, legs);

    const ty = shape ? 18 : 19;
    const torso = new P(FW, FH);
    box(torso, 4, ty, 9, 6, SH_M);
    box(torso, 4, ty, 2, 6, SH_D);
    box(torso, 11, ty, 2, 6, SH_D);
    box(torso, 6, ty, 4, 2, SH_L);
    drawTowelBlock(torso, 4, ty, 5);
    lay(f, torso);

    const head = new P(FW, FH);
    copyHead(head, still, 15, -3, shape ? 3 : 4);
    f.put(head, 0, 0);
  } else {
    // TRÁI (row 2) và PHẢI (row 3) — Ông Gốm lùi 1px cho thoáng khoảng cỏ giữa gối/râu và chiếc chum!
    const isLeft = row === 2;
    const buildRight = () => {
      const s = new P(FW, FH);
      const refR = cropFrame(ch.still, 0, 3);

      // 1. Bàn xoay + chum đặt gọn bên phải (cx=18, đĩa y=26, đế y=30)
      const pot = new P(FW, FH);
      drawWheel(pot, 18, 26, shape);
      drawChumOnWheel(pot, 18, 26, shape);
      lay(s, pot);

      // 2. Chân xa ngồi xổm
      const farLeg = new P(FW, FH);
      box(farLeg, 5, 25, 6, 4, PT_D);
      box(farLeg, 7, 29, 4, 2, SD_D); farLeg.set(9, 29, SK_D);
      lay(s, farLeg);

      // 3. Chân gần ngồi xổm chữ Z rõ đầu gối co cao
      const nearLeg = new P(FW, FH);
      box(nearLeg, 3, 25, 6, 4, PT_M);
      box(nearLeg, 6, 23, 4, 4, PT_L);
      box(nearLeg, 3, 26, 2, 3, PT_D);
      box(nearLeg, 3, 29, 4, 2, SD_D); nearLeg.set(5, 29, SK_M);
      lay(s, nearLeg);

      // 4. Tay xa ôm phía bên kia của chum
      const hy = shape ? 21 : 23;
      const ty = shape ? 19 : 20;
      const farArm = new P(FW, FH);
      line(farArm, 8, ty + 1, 17, hy, SH_D, 2);
      box(farArm, 17, hy, 2, 2, SK_D);
      lay(s, farArm);

      // 5. Lưng cong nhẹ ngồi xổm
      const torso = new P(FW, FH);
      const rowsT = [
        [4, 9], [3, 9], [2, 9], [2, 8], [2, 8], [3, 7],
      ];
      rowsT.forEach(([a, b], r) => {
        for (let x = a; x <= b; x++) {
          torso.set(x, ty + r, x === a ? SH_D : (r <= 1 && x >= b - 2 ? SH_L : SH_M));
        }
      });
      lay(s, torso);

      // 6. Tay gần vươn ngang ôm nặn chum (tạo khoảng thoáng đẹp dưới cằm & râu!)
      const nearArm = new P(FW, FH);
      line(nearArm, 6, ty + 1, 10, ty + 3, SH_M, 2);
      line(nearArm, 10, ty + 3, 15, hy, SH_L, 2);
      box(nearArm, 15, hy, 2, 2, SK_L); nearArm.set(16, hy + 1, SK_M);
      lay(s, nearArm);

      if (isLeft) {
        const tw = new P(FW, FH);
        drawTowelBlock(tw, 4, ty, 5);
        lay(s, tw);
      }

      // 7. Đầu + râu trắng (lùi dx=-4 cho thoáng hẳn với miệng chum!)
      const head = new P(FW, FH);
      copyHead(head, refR, 15, -4, shape ? 3 : 4, keepBeard);
      s.put(head, 0, 0);

      sealOutline(s);
      return isLeft ? s.flip() : s;
    };
    return buildRight();
  }

  return sealOutline(f);
}

// =============== 2. ONG_GOM.GANH.PNG (192x128) ===============
// Quang gánh hai chiếc chum gốm men đất nung bóng, cổ thắt miệng loe rõ dáng chum!
function drawChumInQuang(layer, cx, topY) {
  // Dây quang chữ V mảnh buông xuống ôm hai bên vai chum
  line(layer, cx, topY, cx - 2, topY + 5, ROPE_D, 1);
  line(layer, cx, topY, cx + 2, topY + 5, ROPE_D, 1);
  layer.set(cx, topY, ROPE_L);

  // Miệng chum loe 3px
  box(layer, cx - 1, topY + 2, 3, 1, CLAY[4]);
  layer.set(cx, topY + 2, CLAY_D);
  // Cổ chum thắt gọn 1px tối (làm nổi bật dáng chum cổ thắt!)
  layer.set(cx, topY + 3, CLAY[1]);
  layer.set(cx - 1, topY + 3, CLAY[0]);
  // Bầu chum phình tròn rộng 5px (cx-2..cx+2, y=topY+4..topY+7) với điểm sáng bóng gốm!
  box(layer, cx - 2, topY + 4, 5, 3, CLAY[1]);
  layer.set(cx - 2, topY + 4, CLAY[3]);
  layer.set(cx - 1, topY + 4, CLAY[5]); // đốm sáng bóng men gốm!
  layer.set(cx - 1, topY + 5, CLAY[3]);
  layer.set(cx, topY + 4, CLAY[2]);
  layer.set(cx + 2, topY + 5, CLAY_D);
  layer.set(cx + 2, topY + 6, CLAY_D);
  // Đai quang mây đan đỡ bụng dưới chum
  for (let x = cx - 2; x <= cx + 2; x++) layer.set(x, topY + 7, ROPE_L);
  // Đáy chum thu tròn
  box(layer, cx - 1, topY + 8, 3, 1, CLAY_D);
  layer.set(cx - 1, topY + 8, CLAY[0]);
}

function drawLightPole(layer, yMid) {
  for (let x = 2; x <= 21; x++) {
    const t = Math.abs(x - 11.5) / 9.5;
    const sag = t > 0.72 ? 1 : 0;
    const y = yMid + sag;
    layer.set(x, y, t < 0.5 ? POLE[4] : POLE[3]);
    layer.set(x, y + 1, POLE[1]);
  }
  layer.set(1, yMid + 1, POLE[2]);
  layer.set(22, yMid + 1, POLE[1]);
}

function clearOuterArms(p, y0, y1) {
  for (let y = y0; y <= y1; y++) {
    for (let x = 0; x <= 6; x++) {
      const c = p.get(x, y);
      if (c && (c === SH_D || c === SH_M || c === SH_L || c === SK_D || c === SK_M || c === SK_L || c === O)) p.set(x, y, null);
    }
    for (let x = 17; x <= 23; x++) {
      const c = p.get(x, y);
      if (c && (c === SH_D || c === SH_M || c === SH_L || c === SK_D || c === SK_M || c === SK_L || c === O)) p.set(x, y, null);
    }
  }
}

function buildGanhFrame(row, col) {
  const base = cropFrame(ch.walk, col, row);
  const bob = BOB8[col];
  const loadBob = BOB8[(col + 7) % 8];
  const headTop = base.box().y;
  const yMid = Math.max(headTop + 11, 17 + loadBob); // hạ 1px để râu trắng ở y=15..17 hoàn toàn thoáng!

  if (row === 0) {
    // XUỐNG
    const f = base.crop(0, 0, FW, FH);
    clearOuterArms(f, 18 + bob, 23);
    sealOutline(f);

    const gear = new P(FW, FH);
    drawLightPole(gear, yMid);
    drawChumInQuang(gear, 3, yMid + 1);
    drawChumInQuang(gear, 20, yMid + 1);

    const out = new P(FW, FH);
    lay(out, gear);
    for (let y = 0; y < FH; y++) {
      for (let x = 6; x <= 17; x++) {
        const c = f.get(x, y);
        if (c) out.set(x, y, c);
      }
    }
    // Hai tay nắm hơi xích ra ngoài (x=4..5 và 18..19) để lộ trọn khăn vai trái!
    const arms = new P(FW, FH);
    line(arms, 7, 19 + bob, 5, yMid + 1, SH_M, 2);
    box(arms, 4, yMid, 2, 2, SK_L);
    line(arms, 16, 19 + bob, 18, yMid + 1, SH_D, 2);
    box(arms, 18, yMid, 2, 2, SK_M);
    lay(out, arms);
    return sealOutline(out);
  } else if (row === 1) {
    // LÊN
    const f = base.crop(0, 0, FW, FH);
    clearOuterArms(f, 18 + bob, 23);
    sealOutline(f);

    const arms = new P(FW, FH);
    line(arms, 7, 19 + bob, 5, yMid + 1, SH_M, 2);
    box(arms, 4, yMid, 2, 2, SK_L);
    line(arms, 16, 19 + bob, 18, yMid + 1, SH_D, 2);
    box(arms, 18, yMid, 2, 2, SK_M);
    lay(f, arms);

    const gear = new P(FW, FH);
    drawChumInQuang(gear, 3, yMid + 1);
    drawChumInQuang(gear, 20, yMid + 1);
    drawLightPole(gear, yMid);
    lay(f, gear);

    for (let y = 0; y <= 15 + bob; y++) {
      for (let x = 0; x < FW; x++) {
        const c = base.get(x, y);
        if (c) f.set(x, y, c);
      }
    }
    return sealOutline(f);
  } else {
    // TRÁI (row 2 — có khăn trên vai gần) và PHẢI (row 3)
    const isLeft = row === 2;
    const f = base.crop(0, 0, FW, FH);

    for (let y = 18 + bob; y <= 23 + bob; y++) {
      for (let x = 9; x <= 14; x++) {
        const c = f.get(x, y);
        if (c === SK_D || c === SK_M || c === SK_L) f.set(x, y, SH_M);
      }
    }

    const gear = new P(FW, FH);
    drawChumInQuang(gear, 3, yMid + 1);
    drawChumInQuang(gear, 20, yMid + 1);
    drawLightPole(gear, yMid);
    lay(f, gear);

    // Giữ đầu + râu trắng CÓ VIỀN tách sạch với đòn gánh bên dưới!
    const headBeard = new P(FW, FH);
    for (let y = 0; y <= 18 + bob; y++) {
      for (let x = 0; x < FW; x++) {
        const c = base.get(x, y);
        if (c && (y <= 15 + bob || BEARD_SET.has(c))) headBeard.set(x, y, c);
      }
    }
    lay(f, headBeard, (x, y) => y >= 15 + bob);

    if (isLeft) {
      f.set(11, yMid + 2, TW_L); f.set(12, yMid + 2, TW_L); f.set(13, yMid + 2, TW_M);
      f.set(11, yMid + 3, TW_D); f.set(12, yMid + 3, TW_M);
    }

    const arm = new P(FW, FH);
    if (isLeft) {
      line(arm, 12, 21 + bob, 9, 21 + bob, SH_D, 2);
      line(arm, 9, 21 + bob, 7, yMid + 1, SH_M, 2);
      box(arm, 6, yMid, 2, 2, SK_L);
    } else {
      line(arm, 11, 21 + bob, 14, 21 + bob, SH_D, 2);
      line(arm, 14, 21 + bob, 16, yMid + 1, SH_M, 2);
      box(arm, 16, yMid, 2, 2, SK_L);
    }
    lay(f, arm);
    return sealOutline(f);
  }
}

function run(tag = 'v2') {
  const lam = new P(FW * 2, FH * 4);
  for (let r = 0; r < 4; r++) for (let c = 0; c < 2; c++) lam.put(buildLamFrame(r, c), c * FW, r * FH);

  const ganh = new P(FW * 8, FH * 4);
  for (let r = 0; r < 4; r++) for (let c = 0; c < 8; c++) ganh.put(buildGanhFrame(r, c), c * FW, r * FH);

  const e1 = C.validateSheet(lam, ch, false);
  const e2 = C.validateSheet(ganh, ch, true);
  console.log('ong_gom.lam errors:', e1.length ? e1 : 'OK');
  console.log('ong_gom.ganh errors:', e2.length ? e2 : 'OK');

  lam.save(path.join(C.ART_DIR, 'ong_gom.lam.png'));
  ganh.save(path.join(C.ART_DIR, 'ong_gom.ganh.png'));

  const p1 = C.saveSinglePreview('ong_gom.lam', lam, ch.still, tag);
  const p2 = C.saveSinglePreview('ong_gom.ganh', ganh, ch.still, tag);
  console.log('Previews:', p1, p2);
}

run(process.argv[2] || 'v2');
