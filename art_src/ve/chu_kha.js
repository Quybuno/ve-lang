// Vẽ chu_kha.lam.png (48x128: đẩy bào trên thanh gỗ kê mễ)
// và chu_kha.ganh.png (192x128: vác bó ván trên vai, cưa giắt lưng).
const path = require('path');
const C = require('./chung_nghe.js');
const { P, M, O, FW, FH, BOB8, lay, sealOutline, line, box, copyHead, cropFrame } = C;

const ch = C.loadChar('chu_kha');

// Bảng màu của Chú Kha + gỗ/thép (thép dùng xám có sẵn trong chu_kha.png)
const SH_D = '#51261E', SH_M = '#7E3B2A', SH_L = '#A5553A';
const PT_D = '#2C222F', PT_M = '#3B2F42', PT_L = '#51465C';
const TW_D = '#8F816A', TW_M = '#B8AA8B', TW_L = '#D9CDAB';
const SK_D = '#C67C52', SK_M = '#EBAC7C', SK_L = '#FFD3A6';
const SD_D = '#47291B';
const W = M.go;      // gỗ sáng/chính
const WD = M.goToi;  // gỗ tối
const ST_D = '#3B2F42', ST_M = '#51465C', ST_L = '#D9CDAB'; // lưỡi bào/cưa

function drawTowelBlock(p, x, y, h = 5) {
  for (let j = 0; j < h; j++) {
    p.set(x, y + j, j === h - 1 ? TW_D : TW_L);
    p.set(x + 1, y + j, j === h - 1 ? TW_D : TW_L);
    p.set(x + 2, y + j, j === h - 1 ? TW_D : TW_M);
  }
}

// Vẽ cái bào gỗ (6x2) tối hơn mặt ván cho nổi bật, kèm lưỡi sáng và phoi bào cuộn tròn
function drawPlane(layer, x, y, dir, pushing) {
  for (let i = 0; i < 6; i++) {
    layer.set(x + i, y, i <= 1 ? WD[3] : (i === 5 ? WD[0] : WD[2]));
    layer.set(x + i, y + 1, WD[1]);
  }
  const mid = x + (dir > 0 ? 3 : 2);
  // Nêm gỗ và lưỡi thép nhô lên
  layer.set(mid, y - 1, ST_L);
  layer.set(mid - dir, y - 1, WD[0]);
  layer.set(mid - dir, y - 2, WD[2]);
  // Mấu tay nắm phía sau
  layer.set(dir > 0 ? x + 1 : x + 4, y - 1, WD[3]);
  // Phoi bào cuộn tròn khi đẩy (hình móc cong rõ nét)
  if (pushing) {
    layer.set(mid, y - 2, W[4]);
    layer.set(mid + dir, y - 3, W[5]);
    layer.set(mid + dir * 2, y - 3, W[5]);
    layer.set(mid + dir * 2, y - 2, W[4]);
    layer.set(mid + dir * 3, y - 2, W[3]);
  }
}

// Mễ gỗ + thanh ván nhìn chính diện (thoáng gầm để thấy rõ hai chân Chú Kha)
function drawBenchFront(layer, yTop, legBotY) {
  // Chân chữ A thanh gọn ở hai đầu (x=2..4 và x=19..21)
  for (let y = yTop + 3; y <= legBotY; y++) {
    const t = (y - (yTop + 3)) / Math.max(1, legBotY - (yTop + 3));
    const lx = Math.round(4 - t * 1.6);
    const rx = Math.round(19 + t * 1.6);
    layer.set(lx, y, WD[3]); layer.set(lx + 1, y, WD[1]);
    layer.set(rx - 1, y, WD[2]); layer.set(rx, y, WD[1]);
  }
  // Thanh gỗ kê mễ dày 3px (x=2..21)
  for (let x = 2; x <= 21; x++) {
    layer.set(x, yTop, x < 15 ? W[5] : W[4]);
    layer.set(x, yTop + 1, x < 11 ? W[4] : W[3]);
    layer.set(x, yTop + 2, W[1]);
  }
  // Đầu thanh gỗ hai bên có vệt tối tạo khối 3/4
  layer.set(2, yTop + 1, W[3]); layer.set(21, yTop, W[3]); layer.set(21, yTop + 1, W[2]);
}

// Mễ gỗ + thanh ván nhìn ngang (bên phải x=12..22, để hở khoảng cỏ với chân Chú Kha!)
function drawBenchSide(layer) {
  const x0 = 12, x1 = 22, yTop = 22;
  for (let y = yTop + 3; y <= 30; y++) {
    const t = (y - (yTop + 3)) / 5;
    const lx = Math.round(x0 + 2 - t * 0.8);
    const rx = Math.round(x1 - 2 + t * 0.8);
    layer.set(lx, y, WD[3]); layer.set(lx + 1, y, WD[1]);
    layer.set(rx - 1, y, WD[2]); layer.set(rx, y, WD[1]);
  }
  for (let x = x0 + 2; x <= x1 - 2; x++) layer.set(x, 27, WD[1]);
  for (let x = x0; x <= x1; x++) {
    layer.set(x, yTop, x < 19 ? W[5] : W[4]);
    layer.set(x, yTop + 1, W[3]);
    layer.set(x, yTop + 2, W[1]);
  }
}

// =============== 1. CHU_KHA.LAM.PNG (48x128) ===============
function buildLamFrame(row, col) {
  const f = new P(FW, FH);
  const still = cropFrame(ch.still, 0, row);
  const push = col === 1;

  if (row === 0) {
    // XUỐNG: Đứng trụ rộng sau mễ gỗ, mặt thoáng phía trên, đẩy bào dứt khoát từ trái sang phải
    const hx = push ? 2 : -2;
    const hy = push ? 2 : 1;
    // Hai chân trụ rộng thấy rõ dưới gầm mễ
    const legs = new P(FW, FH);
    box(legs, 7, 25, 3, 4, PT_M); box(legs, 7, 25, 1, 4, PT_D);
    box(legs, 14, 25, 3, 4, PT_M); box(legs, 16, 25, 1, 4, PT_D);
    box(legs, 6, 29, 4, 2, SD_D); legs.set(7, 29, SK_M); legs.set(8, 29, SK_D);
    box(legs, 14, 29, 4, 2, SD_D); legs.set(15, 29, SK_M); legs.set(16, 29, SK_D);
    lay(f, legs);

    // Mễ gỗ + thanh ván ở phía trước (y=23..30) cho mặt Chú Kha thoáng hoàn toàn
    const bench = new P(FW, FH);
    drawBenchFront(bench, 23, 30);
    lay(f, bench);

    // Thân cúi về trước + khăn vắt vai trái rõ nét
    const torso = new P(FW, FH);
    const tx = 7 + hx, ty = 16 + (push ? 1 : 0);
    box(torso, tx + 1, ty, 8, 6, SH_M);
    box(torso, tx, ty + 1, 10, 5, SH_M);
    box(torso, tx, ty + 1, 2, 5, SH_D);
    box(torso, tx + 8, ty + 1, 2, 5, SH_D);
    box(torso, tx + 4, ty, 1, 6, SH_D);
    torso.set(tx + 2, ty + 1, SH_L); torso.set(tx + 3, ty + 1, SH_L);
    drawTowelBlock(torso, tx + 7, ty, 5);
    lay(f, torso);

    const head = new P(FW, FH);
    copyHead(head, still, 15, hx, hy);
    f.put(head, 0, 0);

    // Cái bào trên mặt ván (y=21 -> phoi bào lên tới y=18, hoàn toàn dưới cằm y=17!)
    const planeX = push ? 13 : 4;
    const planeY = 21;
    const plane = new P(FW, FH);
    drawPlane(plane, planeX, planeY, 1, push);
    lay(f, plane);

    // Hai tay vươn rõ tới nắm bào
    const arms = new P(FW, FH);
    const lHandX = planeX, rHandX = planeX + 4;
    line(arms, tx + 1, ty + 2, lHandX, planeY, SH_M, 2);
    line(arms, tx + 8, ty + 2, rHandX, planeY, SH_M, 2);
    box(arms, lHandX, planeY, 2, 2, SK_M); arms.set(lHandX, planeY, SK_L);
    box(arms, rHandX, planeY, 2, 2, SK_M); arms.set(rHandX, planeY, SK_L);
    lay(f, arms);
    // Phoi bào cuộn sáng vọt lên phía trước bào khi đẩy (vẽ sau tay để nổi rõ!)
    if (push) {
      const curl = new P(FW, FH);
      curl.set(planeX + 4, planeY - 1, W[4]);
      curl.set(planeX + 5, planeY - 2, W[5]);
      curl.set(planeX + 6, planeY - 2, W[5]);
      curl.set(planeX + 6, planeY - 1, W[4]);
      curl.set(planeX + 7, planeY - 1, W[3]);
      lay(f, curl);
    }
  } else if (row === 1) {
    // LÊN: Mễ gỗ gọn ở trên (y=16..22), Chú Kha cúi lưng đẩy bào rõ thanh ván và phoi bào
    const hx = push ? 2 : -2;
    const hy = push ? 3 : 2;
    const bench = new P(FW, FH);
    drawBenchFront(bench, 16, 22);
    lay(f, bench);

    const planeX = push ? 14 : 3;
    const planeY = 14;
    const plane = new P(FW, FH);
    drawPlane(plane, planeX, planeY, 1, push);
    lay(f, plane);

    const tx = 7 + hx, ty = 18 + (push ? 1 : 0);
    const arms = new P(FW, FH);
    line(arms, tx + 1, ty + 1, planeX + 1, planeY + 1, SH_D, 2);
    line(arms, tx + 8, ty + 1, planeX + 4, planeY + 1, SH_M, 2);
    box(arms, planeX, planeY + 1, 2, 1, SK_M);
    box(arms, planeX + 4, planeY + 1, 2, 1, SK_M);
    lay(f, arms);

    // Chân trụ rộng + cạp quần liền khối
    const legs = new P(FW, FH);
    box(legs, 7, 23, 10, 3, PT_M);
    box(legs, 7, 23, 10, 1, PT_D);
    box(legs, 7, 25, 3, 4, PT_M); box(legs, 7, 25, 1, 4, PT_D);
    box(legs, 14, 25, 3, 4, PT_M); box(legs, 16, 25, 1, 4, PT_D);
    box(legs, 7, 29, 3, 2, SD_D); legs.set(8, 29, SK_D);
    box(legs, 14, 29, 3, 2, SD_D); legs.set(15, 29, SK_D);
    lay(f, legs);

    // Lưng bo vai tự nhiên + khăn vai trái (bên trái màn hình)
    const torso = new P(FW, FH);
    box(torso, tx + 1, ty, 8, 5, SH_M);
    box(torso, tx, ty + 1, 10, 4, SH_M);
    box(torso, tx, ty + 1, 2, 4, SH_D);
    box(torso, tx + 8, ty + 1, 2, 4, SH_D);
    box(torso, tx + 2, ty, 5, 2, SH_L);
    drawTowelBlock(torso, tx + 1, ty, 5);
    lay(f, torso);

    const head = new P(FW, FH);
    copyHead(head, still, 15, hx, hy);
    f.put(head, 0, 0);
  } else {
    // TRÁI (row 2) và PHẢI (row 3)
    const dir = row === 3 ? 1 : -1;
    const buildSide = (isLeft) => {
      const s = new P(FW, FH);
      const refR = cropFrame(ch.still, 0, 3);
      // 1. Mễ gỗ + thanh ván bên phải (x=12..22) — chừa 1-2px khoảng cỏ với chân!
      const bench = new P(FW, FH);
      drawBenchSide(bench);
      lay(s, bench);

      // 2. Chân xa bước tới trụ (x=6..9, cách mễ gỗ 2px cỏ thoáng!), chân gần đạp mạnh phía sau (x=2..5)
      const farLeg = new P(FW, FH);
      box(farLeg, 6, 24, 3, 5, PT_D);
      box(farLeg, 7, 29, 3, 2, SD_D); farLeg.set(8, 29, SK_D);
      lay(s, farLeg);

      const nearLeg = new P(FW, FH);
      const bx = push ? 3 : 2;
      for (let r = 0; r < 5; r++) {
        const lx = Math.round(5 - r * 0.55 + (push ? 0.5 : 0));
        nearLeg.set(lx, 24 + r, PT_D);
        nearLeg.set(lx + 1, 24 + r, PT_M);
        nearLeg.set(lx + 2, 24 + r, PT_L);
      }
      box(nearLeg, bx, 29, 3, 2, SD_D); nearLeg.set(bx + 1, 29, SK_M);
      lay(s, nearLeg);

      // 3. Tay xa nắm phía trước cái bào
      const planeX = push ? 16 : 12;
      const planeY = 20;
      const shX = push ? 9 : 7, shY = push ? 18 : 17;
      const farArm = new P(FW, FH);
      line(farArm, shX + 1, shY + 1, planeX + 4, planeY, SH_D, 2);
      farArm.set(planeX + 4, planeY, SK_D);
      lay(s, farArm);

      // 4. Lưng nghiêng mượt, không răng cưa
      const torso = new P(FW, FH);
      const rowsT = [
        [shX - 2, shX + 3],
        [shX - 3, shX + 3],
        [shX - 3, shX + 3],
        [shX - 4, shX + 2],
        [shX - 4, shX + 2],
        [shX - 4, shX + 1],
        [shX - 3, shX + 1],
      ];
      rowsT.forEach(([a, b], r) => {
        for (let x = a; x <= b; x++) {
          const c = x === a ? SH_D : (r <= 2 && x >= b - 2 ? SH_L : SH_M);
          torso.set(x, shY + r, c);
        }
      });
      lay(s, torso);

      // 5. Cái bào + phoi bào cuộn trên mặt ván (cách cằm rõ ràng!)
      const plane = new P(FW, FH);
      drawPlane(plane, planeX, planeY, 1, push);
      lay(s, plane);

      // 6. Tay gần đẩy chắc vào đuôi bào
      const nearArm = new P(FW, FH);
      const elbX = push ? 11 : 8, elbY = push ? 21 : 21;
      line(nearArm, shX - 1, shY + 1, elbX, elbY, SH_M, 2);
      line(nearArm, elbX, elbY, planeX, planeY, SH_L, 2);
      box(nearArm, planeX, planeY, 2, 2, SK_M); nearArm.set(planeX, planeY, SK_L);
      lay(s, nearArm);

      if (isLeft) {
        const tw = new P(FW, FH);
        drawTowelBlock(tw, shX - 2, shY, 5);
        lay(s, tw);
      }

      // 7. Đầu cúi vừa phải nhìn xuống đường bào
      const head = new P(FW, FH);
      copyHead(head, refR, 15, push ? -2 : -4, push ? 3 : 2);
      s.put(head, 0, 0);

      sealOutline(s);
      return isLeft ? s.flip() : s;
    };
    return buildSide(dir < 0);
  }

  return sealOutline(f);
}

// =============== 2. CHU_KHA.GANH.PNG (192x128) ===============
function drawSaw(layer, x0, y0, x1, y1, handleAtStart = true) {
  const steps = Math.max(Math.abs(x1 - x0), Math.abs(y1 - y0), 1);
  for (let i = 0; i <= steps; i++) {
    const t = i / steps;
    const x = Math.round(x0 + (x1 - x0) * t);
    const y = Math.round(y0 + (y1 - y0) * t);
    layer.set(x, y, ST_L);
    layer.set(x, y + 1, i % 2 === 0 ? ST_M : ST_D);
  }
  const hx = handleAtStart ? x0 : x1;
  const hy = handleAtStart ? y0 : y1;
  // Tay cầm cưa chữ D bằng gỗ
  box(layer, hx - 1, hy - 1, 3, 2, W[3]);
  layer.set(hx, hy - 1, W[4]);
  layer.set(hx - 1, hy, W[1]);
}

function drawPlankBundleSide(layer, x0, y0, x1, y1) {
  const steps = Math.max(Math.abs(x1 - x0), 1);
  for (let i = 0; i <= steps; i++) {
    const t = i / steps;
    const x = Math.round(x0 + (x1 - x0) * t);
    const y = Math.round(y0 + (y1 - y0) * t);
    const isRope = Math.abs(t - 0.5) < 0.06 || Math.abs(t - 0.22) < 0.05;
    if (isRope) {
      layer.set(x, y, WD[1]);
      layer.set(x, y + 1, WD[0]);
      layer.set(x, y + 2, WD[1]);
      layer.set(x, y + 3, WD[0]);
    } else {
      layer.set(x, y, W[5]);
      layer.set(x, y + 1, W[3]);
      layer.set(x, y + 2, W[4]);
      layer.set(x, y + 3, W[1]);
    }
  }
}

function drawPlankBundleEnd(layer, x, y) {
  for (let r = 0; r < 5; r++) {
    for (let i = 0; i < 6; i++) {
      const rope = i === 2 || i === 3;
      let c;
      if (rope && (r === 0 || r === 4)) c = WD[0];
      else if (r === 0) c = W[5];
      else if (r === 1) c = i < 4 ? W[4] : W[3];
      else if (r === 2) c = W[2];
      else if (r === 3) c = i < 4 ? W[4] : W[2];
      else c = W[1];
      layer.set(x + i, y + r, c);
    }
  }
  layer.set(x + 2, y + 1, WD[1]); layer.set(x + 2, y + 2, WD[0]); layer.set(x + 2, y + 3, WD[1]);
}

// Xóa cánh tay buông ở một phía của ảnh đứng/đi trước khi vẽ cánh tay giơ lên đỡ ván
function clearSideArm(p, x0, x1, y0, y1) {
  for (let y = y0; y <= y1; y++) {
    for (let x = x0; x <= x1; x++) {
      const c = p.get(x, y);
      if (c && (c === SH_D || c === SH_M || c === SH_L || c === SK_D || c === SK_M || c === SK_L || c === O)) {
        p.set(x, y, null);
      }
    }
  }
}

function buildGanhFrame(row, col) {
  const base = cropFrame(ch.walk, col, row);
  const f = base.crop(0, 0, FW, FH);
  const bob = BOB8[col];
  const loadBob = BOB8[(col + 7) % 8];
  const headTop = base.box().y;

  if (row === 0) {
    // XUỐNG: Xóa tay trái buông ở bên phải (chỉ y<=23, không đụng quần!), giơ tay ôm dưới bó ván
    clearSideArm(f, 17, 21, 18 + bob, 23);
    sealOutline(f);

    // Cưa giắt lưng bên hông phải của Chú Kha (trái màn hình x=3..7, gắn sát eo)
    const saw = new P(FW, FH);
    drawSaw(saw, 7, 21 + bob, 3, 25 + bob, true);
    lay(f, saw, (x, y) => !f.get(x, y) || x <= 7);

    // Bó ván đặt sát vai trái (x=15..20, y=15..19 — KHÔNG che má!)
    const by = Math.max(headTop + 8, 15 + loadBob);
    const armUp = new P(FW, FH);
    // Khuỷu cong lên đỡ dưới bó ván
    line(armUp, 16, 20 + bob, 19, 21 + bob, SH_M, 2);
    line(armUp, 19, 21 + bob, 18, by + 4, SH_M, 2);
    box(armUp, 17, by + 4, 2, 2, SK_M); armUp.set(17, by + 4, SK_L);
    lay(f, armUp);

    const planks = new P(FW, FH);
    drawPlankBundleEnd(planks, 15, by);
    lay(f, planks);
  } else if (row === 1) {
    // LÊN: Xóa tay trái buông bên trái màn hình (chỉ y<=23, không đụng quần!)
    clearSideArm(f, 3, 6, 18 + bob, 23);
    sealOutline(f);

    const by = Math.max(headTop + 8, 15 + loadBob);
    const armUp = new P(FW, FH);
    line(armUp, 7, 20 + bob, 4, 21 + bob, SH_M, 2);
    line(armUp, 4, 21 + bob, 5, by + 4, SH_M, 2);
    box(armUp, 5, by + 4, 2, 2, SK_M); armUp.set(5, by + 4, SK_L);
    lay(f, armUp);

    const planks = new P(FW, FH);
    drawPlankBundleEnd(planks, 3, by);
    lay(f, planks);

    // Cưa giắt chéo ngang cạp quần sau lưng (y=22..25)
    const saw = new P(FW, FH);
    drawSaw(saw, 9, 22 + bob, 17, 25 + bob, true);
    lay(f, saw);
  } else if (row === 2) {
    // TRÁI: Vai trái là vai gần! Bó ván đặt trên khăn đệm vai, lộ 2px khăn lót dưới ván!
    const yFront = Math.max(headTop + 9, 15 + loadBob);
    const yBack = yFront + 3;

    // Cưa giắt lưng sau (gắn sát thắt lưng x=14..20, y=22..26)
    const saw = new P(FW, FH);
    drawSaw(saw, 14, 22 + bob, 20, 26 + bob, true);
    lay(f, saw, (x, y) => !base.get(x, y) || x >= 15);

    // Bó ván trên vai gần (dài x=1..22, dưới cằm y=15)
    const planks = new P(FW, FH);
    drawPlankBundleSide(planks, 1, yFront, 22, yBack);
    lay(f, planks);

    // Khăn vải mộc lót dưới bó ván vẫn ló ra rõ trên vai gần
    f.set(11, yFront + 5, TW_L); f.set(12, yFront + 5, TW_L); f.set(13, yFront + 5, TW_M);
    f.set(11, yFront + 6, TW_D); f.set(12, yFront + 6, TW_M);

    // Tay gần gập khuỷu giơ lên nắm đỡ mặt dưới phía trước bó ván
    const arm = new P(FW, FH);
    line(arm, 11, 22 + bob, 8, 22 + bob, SH_D, 2);
    line(arm, 8, 22 + bob, 7, yFront + 4, SH_M, 2);
    box(arm, 6, yFront + 3, 2, 2, SK_L); arm.set(7, yFront + 4, SK_M);
    lay(f, arm);
  } else {
    // PHẢI: Bó ván đặt trên vai xa (sau đầu/thân), lộ rõ đầu trước và đuôi sau ở đúng tầm vai (y=15..18)!
    const yFront = Math.max(headTop + 9, 15 + loadBob);
    const yBack = yFront + 3;

    const behind = new P(FW, FH);
    drawPlankBundleSide(behind, 1, yBack, 22, yFront);
    const out = new P(FW, FH);
    lay(out, behind);
    out.put(base, 0, 0);

    // Bàn tay xa giữ phía trước dưới bó ván
    const frontHand = new P(FW, FH);
    line(frontHand, 14, 20 + bob, 17, yFront + 4, SH_D, 2);
    box(frontHand, 16, yFront + 3, 2, 2, SK_M);
    lay(out, frontHand, (x, y) => !base.get(x, y) || x >= 15);

    // Cưa giắt thắt lưng sau (x=3..10, y=22..26)
    const saw = new P(FW, FH);
    drawSaw(saw, 10, 22 + bob, 4, 26 + bob, true);
    lay(out, saw);

    return sealOutline(out);
  }

  return sealOutline(f);
}

function run(tag = 'v2') {
  const lam = new P(FW * 2, FH * 4);
  for (let r = 0; r < 4; r++) for (let c = 0; c < 2; c++) lam.put(buildLamFrame(r, c), c * FW, r * FH);

  const ganh = new P(FW * 8, FH * 4);
  for (let r = 0; r < 4; r++) for (let c = 0; c < 8; c++) ganh.put(buildGanhFrame(r, c), c * FW, r * FH);

  const e1 = C.validateSheet(lam, ch, false);
  const e2 = C.validateSheet(ganh, ch, true);
  console.log('chu_kha.lam errors:', e1.length ? e1 : 'OK');
  console.log('chu_kha.ganh errors:', e2.length ? e2 : 'OK');

  lam.save(path.join(C.ART_DIR, 'chu_kha.lam.png'));
  ganh.save(path.join(C.ART_DIR, 'chu_kha.ganh.png'));

  const p1 = C.saveSinglePreview('chu_kha.lam', lam, ch.still, tag);
  const p2 = C.saveSinglePreview('chu_kha.ganh', ganh, ch.still, tag);
  console.log('Previews:', p1, p2);
}

run(process.argv[2] || 'v2');
