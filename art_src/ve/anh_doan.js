// Vẽ anh_doan.lam.png (48x128: khom lưng xốc bao lên vai)
// và anh_doan.ganh.png (192x128: đòn gánh cong trĩu hai quang nặng).
const path = require('path');
const C = require('./chung_nghe.js');
const { P, M, O, FW, FH, BOB8, lay, sealOutline, line, box, copyHead, cropFrame } = C;

const ch = C.loadChar('anh_doan');

// Màu của Anh Đoàn
const SH_D = '#8F816A', SH_M = '#B8AA8B';
const PT_D = '#2E1A14', PT_M = '#47291B', PT_L = '#6B4336';
const SK_D = '#C67C52', SK_M = '#EBAC7C', SK_L = '#FFD3A6';
const SD_L = '#835330';
// Bao tải (rơm/tranh + vách đất) và đòn gánh/quang (tre khô + gỗ)
const SACK = M.tranh;   // 0:#59381A 1:#875B26 2:#B47F33 3:#D7A346 4:#EFC768 5:#FBE49C
const BURL = M.vach;    // 0:#6A4A30 1:#8F6840 2:#B38955 3:#CFA76F 4:#E3C28D 5:#F2DBB0
const POLE = M.treKho;  // 0:#4B3218 1:#77542A 2:#A67B3C 3:#CDA254 4:#E9C87C 5:#FAE7B0
const ROPE_D = M.go[0], ROPE_L = M.go[2];

// Vẽ bao tải vải bố phồng nặng, có nếp gấp vải và tai buộc miệng bao
function drawSack(layer, cx, cy, rx, ry, earSide = 0) {
  for (let y = Math.floor(cy - ry); y <= Math.ceil(cy + ry); y++) {
    for (let x = Math.floor(cx - rx); x <= Math.ceil(cx + rx); x++) {
      const nx = (x - cx) / rx, ny = (y - cy) / ry;
      const dist = nx * nx + (ny > 0 ? ny * ny * 0.85 : ny * ny * 1.05);
      if (dist <= 1.0) {
        let c;
        if (nx < -0.15 && ny < 0.15) c = SACK[4];
        else if (ny < 0.3 && nx < 0.45) c = SACK[3];
        else if (ny < 0.65) c = SACK[2];
        else c = SACK[1];
        layer.set(x, y, c);
      }
    }
  }
  // Nếp nhăn vải bao tải tạo cảm giác nặng mềm
  const my = Math.round(cy);
  layer.set(Math.round(cx - 1), my + 1, SACK[1]);
  layer.set(Math.round(cx), my + 1, SACK[1]);
  layer.set(Math.round(cx + 1), my, SACK[1]);
  // Dây buộc cổ bao + hai tai buộc
  const ty = Math.round(cy - ry);
  const ex = Math.round(cx + earSide * (rx * 0.48));
  layer.set(ex - 1, ty, SACK[0]); layer.set(ex, ty, SACK[0]); layer.set(ex + 1, ty, SACK[0]);
  layer.set(ex - 1, ty - 1, SACK[3]); layer.set(ex + 1, ty - 1, SACK[2]);
  // Hai góc đáy bao hơi trĩu
  layer.set(Math.round(cx - rx + 0.5), Math.round(cy + ry - 1), SACK[1]);
  layer.set(Math.round(cx + rx - 0.5), Math.round(cy + ry - 1), SACK[0]);
}

// =============== 1. ANH_DOAN.LAM.PNG (48x128) ===============
function buildLamFrame(row, col) {
  const f = new P(FW, FH);
  const still = cropFrame(ch.still, 0, row);
  const lift = col === 1;

  if (row === 0) {
    // XUỐNG
    if (!lift) {
      // Khom lưng sâu ôm bao tải trước gối — mặt giữ thoáng 100% trên miệng bao!
      const legs = new P(FW, FH);
      box(legs, 4, 23, 4, 6, PT_L); box(legs, 4, 23, 1, 6, PT_M);
      box(legs, 16, 23, 4, 6, PT_L); box(legs, 19, 23, 1, 6, PT_M);
      box(legs, 4, 29, 4, 2, SD_L); legs.set(5, 29, SK_L); legs.set(6, 29, SK_M);
      box(legs, 16, 29, 4, 2, SD_L); legs.set(17, 29, SK_M); legs.set(18, 29, SK_L);
      lay(f, legs);

      const torso = new P(FW, FH);
      box(torso, 6, 17, 12, 6, SH_M);
      box(torso, 6, 17, 2, 6, SH_D);
      box(torso, 16, 17, 2, 6, SH_D);
      box(torso, 11, 18, 1, 5, SH_D);
      lay(f, torso);

      // Bao tải nặng đặt thấp ở y=21..29 (cằm ở y=19 -> thoáng hoàn toàn!)
      const sack = new P(FW, FH);
      drawSack(sack, 11.5, 25.5, 4.8, 3.8, 0);
      lay(f, sack);

      // Hai cánh tay ôm vòng chặt hai bên bụng bao
      const arms = new P(FW, FH);
      line(arms, 6, 19, 6, 25, SH_M, 2);
      line(arms, 17, 19, 16, 25, SH_D, 2);
      box(arms, 7, 25, 2, 2, SK_L); arms.set(8, 26, SK_M);
      box(arms, 15, 25, 2, 2, SK_M); arms.set(15, 25, SK_L);
      lay(f, arms);

      const head = new P(FW, FH);
      copyHead(head, still, 16, 0, 3);
      f.put(head, 0, 0);
    } else {
      // RA TAY: Đứng trụ rộng lấy thế cân bằng, nghiêng người xốc bao tải cao lên vai trái!
      const legs = new P(FW, FH);
      box(legs, 5, 23, 12, 3, PT_L); box(legs, 5, 23, 12, 1, PT_M);
      box(legs, 4, 25, 4, 4, PT_L); box(legs, 4, 25, 1, 4, PT_M);
      box(legs, 13, 25, 4, 4, PT_L); box(legs, 16, 25, 1, 4, PT_M);
      box(legs, 4, 29, 4, 2, SD_L); legs.set(5, 29, SK_L);
      box(legs, 13, 29, 4, 2, SD_L); legs.set(14, 29, SK_L);
      lay(f, legs);

      // Thân hơi nghiêng sang trái (màn hình) để gánh sức nặng bên phải
      const torso = new P(FW, FH);
      for (let r = 0; r < 7; r++) {
        const shift = r < 3 ? -1 : 0;
        for (let x = 6 + shift; x <= 15 + shift; x++) {
          const edge = x <= 7 + shift || x >= 14 + shift;
          torso.set(x, 16 + r, edge ? SH_D : SH_M);
        }
      }
      box(torso, 10, 17, 1, 6, SH_D);
      lay(f, torso);

      const head = new P(FW, FH);
      copyHead(head, still, 16, -2, 0);
      f.put(head, 0, 0);

      // Bao tải to xốc cao trên vai trái (x=13..22, y=9..19)
      const sack = new P(FW, FH);
      drawSack(sack, 17.5, 14.5, 4.4, 4.6, 0.35);
      lay(f, sack);

      // Tay trái đỡ gầm bao, tay phải vòng chéo lên giữ chắc hông bao (dưới cằm, không che mặt!)
      const arms = new P(FW, FH);
      line(arms, 15, 20, 19, 19, SH_D, 2);
      box(arms, 18, 18, 2, 2, SK_M);
      line(arms, 5, 19, 10, 18, SH_M, 2);
      line(arms, 10, 18, 13, 17, SH_M, 2);
      box(arms, 12, 16, 2, 2, SK_L);
      lay(f, arms);
    }
  } else if (row === 1) {
    // LÊN
    if (!lift) {
      // Bao tải to lộ rõ hai bên sườn và giữa hai đầu gối khi Anh Đoàn cúi ôm!
      const sack = new P(FW, FH);
      drawSack(sack, 11.5, 24.5, 8.2, 4.4, 0);
      lay(f, sack);

      const legs = new P(FW, FH);
      box(legs, 6, 23, 12, 3, PT_L); box(legs, 6, 23, 12, 1, PT_M);
      box(legs, 6, 25, 3, 4, PT_L); box(legs, 6, 25, 1, 4, PT_M);
      box(legs, 15, 25, 3, 4, PT_L); box(legs, 17, 25, 1, 4, PT_M);
      box(legs, 6, 29, 3, 2, SD_L); legs.set(7, 29, SK_D);
      box(legs, 15, 29, 3, 2, SD_L); legs.set(16, 29, SK_D);
      lay(f, legs);

      // Lưng cúi thấp + hai cánh tay mở nhẹ vòng ôm lấy hông bao hai bên
      const torso = new P(FW, FH);
      box(torso, 6, 17, 12, 6, SH_M);
      box(torso, 6, 17, 2, 6, SH_D);
      box(torso, 16, 17, 2, 6, SH_D);
      line(torso, 5, 18, 4, 22, SH_M, 2);
      line(torso, 18, 18, 19, 22, SH_D, 2);
      torso.set(3, 23, SK_M); torso.set(20, 23, SK_D);
      lay(f, torso);

      const head = new P(FW, FH);
      copyHead(head, still, 16, 0, 3);
      f.put(head, 0, 0);
    } else {
      // RA TAY quay lưng: Đứng trụ rộng, xốc bao tải to cao trên vai trái (bên trái màn hình)
      const legs = new P(FW, FH);
      box(legs, 7, 23, 12, 3, PT_L); box(legs, 7, 23, 12, 1, PT_M);
      box(legs, 7, 25, 4, 4, PT_L); box(legs, 7, 25, 1, 4, PT_M);
      box(legs, 15, 25, 4, 4, PT_L); box(legs, 18, 25, 1, 4, PT_M);
      box(legs, 7, 29, 4, 2, SD_L); legs.set(8, 29, SK_D);
      box(legs, 15, 29, 4, 2, SD_L); legs.set(17, 29, SK_D);
      lay(f, legs);

      const torso = new P(FW, FH);
      for (let r = 0; r < 7; r++) {
        const shift = r < 3 ? 1 : 0;
        for (let x = 8 + shift; x <= 17 + shift; x++) {
          const edge = x <= 9 + shift || x >= 16 + shift;
          torso.set(x, 16 + r, edge ? SH_D : SH_M);
        }
      }
      lay(f, torso);

      const head = new P(FW, FH);
      copyHead(head, still, 16, 2, 0);
      f.put(head, 0, 0);

      const sack = new P(FW, FH);
      drawSack(sack, 6.5, 14.5, 4.4, 4.6, -0.35);
      lay(f, sack);

      const arms = new P(FW, FH);
      line(arms, 8, 20, 4, 19, SH_M, 2);
      box(arms, 4, 18, 2, 2, SK_L);
      line(arms, 18, 19, 13, 16, SH_D, 2);
      box(arms, 11, 15, 2, 2, SK_M);
      lay(f, arms);
    }
  } else {
    // TRÁI (row 2) và PHẢI (row 3)
    const buildRight = () => {
      const s = new P(FW, FH);
      const refR = cropFrame(ch.still, 0, 3);
      if (!lift) {
        // KHOM LƯNG SÂU: Chân chùng tấn rộng, lưng gập cong về trước, ôm bao tải nặng!
        const farLeg = new P(FW, FH);
        box(farLeg, 8, 24, 3, 5, PT_M);
        box(farLeg, 9, 29, 3, 2, SD_L); farLeg.set(10, 29, SK_D);
        lay(s, farLeg);

        const nearLeg = new P(FW, FH);
        for (let r = 0; r < 5; r++) {
          const lx = Math.round(5 - r * 0.55);
          nearLeg.set(lx, 24 + r, PT_M);
          nearLeg.set(lx + 1, 24 + r, PT_L);
          nearLeg.set(lx + 2, 24 + r, PT_L);
        }
        box(nearLeg, 3, 29, 3, 2, SD_L); nearLeg.set(4, 29, SK_M); nearLeg.set(3, 30, PT_M);
        lay(s, nearLeg);

        const torso = new P(FW, FH);
        const rowsT = [
          [6, 12], [5, 13], [4, 12], [4, 11], [4, 10], [5, 9],
        ];
        rowsT.forEach(([a, b], r) => {
          for (let x = a; x <= b; x++) torso.set(x, 18 + r, x <= a + 1 ? SH_D : SH_M);
        });
        lay(s, torso);

        const sack = new P(FW, FH);
        drawSack(sack, 17, 24.5, 4.3, 4.5, -0.3);
        lay(s, sack);

        const arm = new P(FW, FH);
        line(arm, 9, 20, 13, 24, SH_M, 2);
        line(arm, 13, 24, 16, 25, SH_M, 2);
        box(arm, 15, 24, 2, 2, SK_L); arm.set(16, 25, SK_M);
        lay(s, arm);

        const head = new P(FW, FH);
        copyHead(head, refR, 16, 0, 4);
        s.put(head, 0, 0);
      } else {
        // RA TAY: Chân bước tấn trước-sau vững vàng, vác bao tải nặng phồng trên vai/lưng!
        const farLeg = new P(FW, FH);
        for (let r = 0; r < 5; r++) {
          const lx = Math.round(12 + r * 0.55);
          farLeg.set(lx, 24 + r, PT_D);
          farLeg.set(lx + 1, 24 + r, PT_M);
          farLeg.set(lx + 2, 24 + r, PT_M);
        }
        box(farLeg, 14, 29, 3, 2, SD_L); farLeg.set(15, 29, SK_D); farLeg.set(14, 30, PT_M);
        lay(s, farLeg);

        const nearLeg = new P(FW, FH);
        for (let r = 0; r < 5; r++) {
          const lx = Math.round(9 - r * 0.55);
          nearLeg.set(lx, 24 + r, PT_M);
          nearLeg.set(lx + 1, 24 + r, PT_L);
          nearLeg.set(lx + 2, 24 + r, PT_L);
        }
        box(nearLeg, 6, 29, 3, 2, SD_L); nearLeg.set(7, 29, SK_L); nearLeg.set(6, 30, PT_M);
        lay(s, nearLeg);

        const torso = new P(FW, FH);
        for (let r = 0; r < 7; r++) {
          const off = r < 3 ? 1 : 0;
          for (let x = 8 + off; x <= 14 + off; x++) {
            torso.set(x, 17 + r, x <= 9 + off ? SH_D : SH_M);
          }
        }
        lay(s, torso);

        const head = new P(FW, FH);
        copyHead(head, refR, 16, 3, 1);
        s.put(head, 0, 0);

        // Bao tải phồng to vắt trên vai/lưng (x=2..12, y=10..19)
        const sack = new P(FW, FH);
        drawSack(sack, 7, 14.8, 4.7, 4.5, 0.5);
        lay(s, sack);

        const arm = new P(FW, FH);
        line(arm, 12, 19, 14, 17, SH_M, 2);
        line(arm, 14, 17, 11, 15, SH_M, 2);
        box(arm, 10, 14, 2, 2, SK_L); arm.set(11, 15, SK_M);
        lay(s, arm);
      }
      return sealOutline(s);
    };
    const rPic = buildRight();
    return row === 2 ? rPic.flip() : rPic;
  }

  return sealOutline(f);
}

// =============== 2. ANH_DOAN.GANH.PNG (192x128) ===============
// Đòn gánh tre cong trĩu nặng rõ dây quang chữ V + hai thúng/quang nặng thấp gần gối.
function drawHeavyQuang(layer, cx, topY) {
  // Dây quang chữ V dài 3px thoáng nền cỏ bên trong -> cực kỳ ra chất quang gánh Bắc Bộ!
  line(layer, cx, topY, cx - 2, topY + 3, ROPE_D, 1);
  line(layer, cx, topY, cx + 2, topY + 3, ROPE_D, 1);
  layer.set(cx, topY, ROPE_L);
  // Đống bao/hàng chất đầy nhô trên miệng quang (rộng 5px: cx-2..cx+2)
  box(layer, cx - 2, topY + 3, 5, 2, SACK[3]);
  box(layer, cx - 1, topY + 2, 3, 1, SACK[4]);
  layer.set(cx + 2, topY + 4, SACK[2]);
  // Thúng/quang đan tre nặng nề bên dưới (cx-2..cx+2, cao 4px -> chạm y=27..28)
  box(layer, cx - 2, topY + 5, 5, 2, POLE[3]);
  layer.set(cx - 2, topY + 5, POLE[4]); layer.set(cx - 1, topY + 5, POLE[4]);
  layer.set(cx + 2, topY + 5, POLE[2]); layer.set(cx + 2, topY + 6, POLE[1]);
  box(layer, cx - 2, topY + 7, 5, 1, POLE[1]);
  box(layer, cx - 1, topY + 8, 3, 1, POLE[0]);
  // Cạp mây ngang miệng thúng
  for (let x = cx - 2; x <= cx + 2; x++) layer.set(x, topY + 5, ROPE_L);
}

// Đòn gánh cong trĩu vòng cung rõ nét (giữa yMid, hai đầu x=2 & x=21 trĩu xuống yMid+3)
function drawBowedPole(layer, yMid) {
  for (let x = 2; x <= 21; x++) {
    const t = (x - 11.5) / 9.5;
    const sag = Math.round(t * t * 3.2);
    const y = yMid + sag;
    layer.set(x, y, Math.abs(t) < 0.45 ? POLE[4] : POLE[3]);
    layer.set(x, y + 1, POLE[1]);
  }
  layer.set(1, yMid + 3, POLE[2]);
  layer.set(22, yMid + 3, POLE[1]);
}

function clearOuterArms(p, y0, y1) {
  for (let y = y0; y <= y1; y++) {
    for (let x = 0; x <= 6; x++) {
      const c = p.get(x, y);
      if (c && (c === SH_D || c === SH_M || c === SK_D || c === SK_M || c === SK_L || c === O)) p.set(x, y, null);
    }
    for (let x = 17; x <= 23; x++) {
      const c = p.get(x, y);
      if (c && (c === SH_D || c === SH_M || c === SK_D || c === SK_M || c === SK_L || c === O)) p.set(x, y, null);
    }
  }
}

function buildGanhFrame(row, col) {
  const base = cropFrame(ch.walk, col, row);
  const bob = BOB8[col];
  const loadBob = BOB8[(col + 7) % 8];
  const headTop = base.box().y;
  const yMid = Math.max(headTop + 10, 16 + loadBob); // đặt đúng vai (dưới cằm/gáy mọi khung!)

  if (row === 0) {
    // XUỐNG
    const f = base.crop(0, 0, FW, FH);
    clearOuterArms(f, 18 + bob, 23);
    sealOutline(f);

    const gear = new P(FW, FH);
    drawBowedPole(gear, yMid);
    drawHeavyQuang(gear, 3, yMid + 3);
    drawHeavyQuang(gear, 20, yMid + 3);

    const out = new P(FW, FH);
    lay(out, gear);
    for (let y = 0; y < FH; y++) {
      for (let x = 6; x <= 17; x++) {
        const c = f.get(x, y);
        if (c) out.set(x, y, c);
      }
    }
    // Hai tay nắm gọn gần vai để lộ rõ đoạn cong trĩu của đòn gánh ra tới hai đầu!
    const arms = new P(FW, FH);
    line(arms, 7, 19 + bob, 6, yMid + 1, SH_M, 2);
    box(arms, 5, yMid, 2, 2, SK_L);
    line(arms, 16, 19 + bob, 17, yMid + 1, SH_D, 2);
    box(arms, 17, yMid, 2, 2, SK_M);
    lay(out, arms);
    return sealOutline(out);
  } else if (row === 1) {
    // LÊN
    const f = base.crop(0, 0, FW, FH);
    clearOuterArms(f, 18 + bob, 23);
    sealOutline(f);

    const arms = new P(FW, FH);
    line(arms, 7, 19 + bob, 6, yMid + 1, SH_M, 2);
    box(arms, 5, yMid, 2, 2, SK_L);
    line(arms, 16, 19 + bob, 17, yMid + 1, SH_D, 2);
    box(arms, 17, yMid, 2, 2, SK_M);
    lay(f, arms);

    const gear = new P(FW, FH);
    drawHeavyQuang(gear, 3, yMid + 3);
    drawHeavyQuang(gear, 20, yMid + 3);
    drawBowedPole(gear, yMid);
    lay(f, gear);

    for (let y = 0; y <= 16 + bob; y++) {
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

    // Dọn sạch nét tay buông cũ trên thân áo trước khi vẽ tay gập giữ đòn gánh
    for (let y = 18 + bob; y <= 23 + bob; y++) {
      for (let x = 9; x <= 14; x++) {
        const c = f.get(x, y);
        if (c === SK_D || c === SK_M || c === SK_L || c === O) {
          // Chỉ xóa nét viền tay bên trong thân, giữ viền ngoài thân
          const inBody = f.get(x - 1, y) && f.get(x + 1, y);
          if (inBody) f.set(x, y, SH_M);
        }
      }
    }

    const gear = new P(FW, FH);
    drawHeavyQuang(gear, 3, yMid + 3);
    drawHeavyQuang(gear, 20, yMid + 3);
    drawBowedPole(gear, yMid);
    lay(f, gear);

    // Giữ đầu & khăn trán đỏ hoàn toàn thoáng trên đòn gánh
    for (let y = 0; y <= 15 + bob; y++) {
      for (let x = 0; x < FW; x++) {
        const c = base.get(x, y);
        if (c) f.set(x, y, c);
      }
    }

    // Tay gần gập khuỷu giơ lên nắm chắc đoạn trước đòn gánh
    const arm = new P(FW, FH);
    if (isLeft) {
      line(arm, 12, 20 + bob, 9, 20 + bob, SH_D, 2);
      line(arm, 9, 20 + bob, 7, yMid + 2, SH_M, 2);
      box(arm, 6, yMid + 1, 2, 2, SK_L);
    } else {
      line(arm, 11, 20 + bob, 14, 20 + bob, SH_D, 2);
      line(arm, 14, 20 + bob, 16, yMid + 2, SH_M, 2);
      box(arm, 16, yMid + 1, 2, 2, SK_L);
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
  console.log('anh_doan.lam errors:', e1.length ? e1 : 'OK');
  console.log('anh_doan.ganh errors:', e2.length ? e2 : 'OK');

  lam.save(path.join(C.ART_DIR, 'anh_doan.lam.png'));
  ganh.save(path.join(C.ART_DIR, 'anh_doan.ganh.png'));

  const p1 = C.saveSinglePreview('anh_doan.lam', lam, ch.still, tag);
  const p2 = C.saveSinglePreview('anh_doan.ganh', ganh, ch.still, tag);
  console.log('Previews:', p1, p2);
}

run(process.argv[2] || 'v2');
