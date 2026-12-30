// Vẽ ong_chai.lam.cau_ca.png (48x128: vung quăng chài)
// và ong_chai.ganh.png (192x128: vai vắt lưới, hông đeo giỏ cá).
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

const still = P.load(path.join(ART_DIR, 'ong_chai.png'));
const walk = P.load(path.join(ART_DIR, 'ong_chai.di.png'));

// Bảng màu chuẩn của Ông Chài
const SH_D = '#326B92', SH_M = '#4C8BB0';
const PT_D = '#5D3922', PT_L = '#835330';
const SD_D = '#47291B';
const SK_D = '#C67C52', SK_M = '#EBAC7C', SK_L = '#FFD3A6';
const TW_D = '#8F816A', TW_M = '#B8AA8B', TW_L = '#D9CDAB';
// Lưới chài (sợi đay mảng rõ, gân chéo liên tục bằng NET_D, viền chì đen — không chấm đốm)
const NET_H = '#D9CDAB', NET_M = '#B8AA8B', NET_D = '#8F816A';
const NET_S = '#5D3922';
const LEAD = '#2C222F';
// Giỏ cá tre đan + dây đeo + đuôi cá ánh bạc xanh
const BAM = M.treKho;
const STRAP_L = M.go[2];
const FISH_L = '#CDC9C4', FISH_M = '#AFABAC', FISH_B = '#4C8BB0';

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

// Bó chài gom gọn lấy đà: nếp gấp sợi chài liền nét (không chấm đốm) + viền chì đen lượn đáy!
function drawBundledNet(layer, cx, topY, h = 9) {
  for (let r = 0; r < h; r++) {
    const half = r <= 1 ? 1 : (r <= 4 ? 2 : 3);
    const y = topY + r;
    for (let dx = -half; dx <= half; dx++) {
      const x = cx + dx;
      let c;
      if (r === h - 1) {
        c = (dx === -half || dx === 0 || dx === half) ? LEAD : NET_S;
      } else if (r === 0) {
        c = dx <= 0 ? NET_H : NET_M;
      } else {
        // Sọc nếp gấp dọc + 2 vòng gân lưới liền ngang nhẹ nhàng
        if (r === 3 || r === 6) c = dx < 0 ? NET_M : NET_D;
        else if (dx === -half) c = NET_H;
        else if (dx === 0) c = NET_D;
        else if (dx === half) c = NET_D;
        else c = dx < 0 ? NET_H : NET_M;
      }
      layer.set(x, y, c);
    }
  }
  // Hạt chì chài rủ lượn dưới đáy
  layer.set(cx - 2, topY + h, LEAD);
  layer.set(cx, topY + h, LEAD);
  layer.set(cx + 2, topY + h, LEAD);
}

// Tấm chài bung xòe hình nón/rẻ quạt từ tay vung thẳng ra trước với miệng vòng cung mềm + gân tỏa!
function drawFlaredNetSide(layer, apexX, apexY, maxReachX, topY, botY) {
  const spanX = Math.max(1, maxReachX - apexX);
  const midY = (topY + botY) / 2;
  const halfH = Math.max(1, (botY - topY) / 2);
  for (let x = apexX; x <= maxReachX; x++) {
    const t = (x - apexX) / spanX; // 0 ở tay -> 1 ở miệng chài
    const y0 = Math.round(apexY + (topY - apexY) * Math.pow(t, 0.88));
    const y1 = Math.round(apexY + (botY - apexY) * Math.pow(t, 0.82));
    for (let y = y0; y <= y1; y++) {
      const ny = (y - midY) / halfH;
      // Bo nhẹ 1px ở 2 góc cực đỉnh & cực đáy miệng chài để cong tự nhiên (không vuông thành tường!)
      if (x === maxReachX && Math.abs(ny) > 0.78) continue;
      const isOuter = (x === maxReachX) || (x === maxReachX - 1 && Math.abs(ny) > 0.78);
      let c;
      if (isOuter) {
        c = (y % 2 === 0) ? LEAD : NET_S;
      } else {
        // 3 đường gân chài tỏa từ đỉnh tay + 2 vòng gân cung dọc theo lưới (liền nét, không đốm!)
        const dy = y - apexY, dx = x - apexX;
        const onRay = (dx >= 1) && (
          Math.abs(dy) === 0 ||
          Math.abs(dy * 2 - dx) <= 0 ||
          Math.abs(dy * 2 + dx) <= 0
        );
        const onArc = (dx === 3 || dx === 6);
        if (onArc) c = ny < 0.2 ? NET_D : NET_S;
        else if (onRay) c = ny < 0.3 ? NET_H : NET_M;
        else c = ny < -0.15 ? NET_H : (ny < 0.45 ? NET_M : NET_D);
      }
      layer.set(x, y, c);
    }
  }
  // Hạt chì chài rủ sắc nét quanh miệng nón
  layer.set(maxReachX - 1, botY, LEAD);
  layer.set(maxReachX - 3, botY, LEAD);
  layer.set(maxReachX - 1, topY, LEAD);
}

// Tấm chài bung xòe nhìn trước/sau: dáng chuông cong mở rộng, gân vòng cung liền nét, viền chì sắc!
function drawFlaredNetFront(layer, apexX, apexY, leftX, rightX, botY) {
  const h = Math.max(1, botY - apexY);
  for (let y = apexY; y <= botY; y++) {
    const t = (y - apexY) / h;
    const xL = Math.round(apexX + (leftX - apexX) * Math.pow(t, 0.72));
    const xR = Math.round(apexX + (rightX - apexX) * Math.pow(t, 0.75));
    for (let x = xL; x <= xR; x++) {
      const nx = (x - (xL + xR) / 2) / Math.max(1, (xR - xL) / 2);
      let c;
      if (y === botY) {
        c = ((x - xL) % 2 === 0) ? LEAD : NET_S;
      } else {
        // Vòng gân ngang mềm + gân tỏa dọc liền nét
        const onRing = (y === apexY + 3 || y === apexY + 6);
        const onRib = (Math.abs(x - Math.round((xL + xR) / 2)) === 0 && y > apexY + 1);
        if (onRing) c = nx < 0 ? NET_D : NET_S;
        else if (onRib) c = NET_D;
        else if (nx < -0.2) c = NET_H;
        else if (nx < 0.35) c = NET_M;
        else c = NET_D;
      }
      layer.set(x, y, c);
    }
  }
  layer.set(leftX + 1, botY + 1, LEAD);
  layer.set(Math.round((leftX + rightX) / 2), botY + 1, LEAD);
  layer.set(rightX - 1, botY + 1, LEAD);
}

// =============== 1. ONG_CHAI.LAM.CAU_CA.PNG (48x128) ===============
function buildLamFrame(row, col) {
  const f = new P(FW, FH);
  const cast = col === 1;

  if (row === 0) {
    // XUỐNG
    if (!cast) {
      const legs = new P(FW, FH);
      legs.rect(7, 23, 11, 3, PT_D);
      legs.rect(6, 25, 4, 4, PT_L).rect(6, 25, 1, 4, PT_D);
      legs.rect(15, 25, 4, 4, PT_L).rect(18, 25, 1, 4, PT_D);
      legs.rect(6, 29, 4, 2, SD_D).set(7, 29, SK_L).set(8, 29, SK_M);
      legs.rect(15, 29, 4, 2, SD_D).set(16, 29, SK_M).set(17, 29, SK_L);
      lay(f, legs);

      const torso = new P(FW, FH);
      torso.rect(8, 16, 10, 7, SH_M);
      torso.rect(8, 16, 2, 7, SH_D);
      torso.rect(16, 16, 2, 7, SH_D);
      torso.rect(12, 17, 1, 6, SH_D);
      drawTowel(torso, 15, 16, 5);
      lay(f, torso);

      const head = new P(FW, FH);
      copyHead(head, 0, 1, 0, 15);
      f.put(head, 0, 0);

      const net = new P(FW, FH);
      drawBundledNet(net, 4, 16, 9);
      lay(f, net);

      const arms = new P(FW, FH);
      line(arms, 8, 18, 5, 17, SH_M, 2);
      arms.rect(4, 16, 2, 2, SK_L).set(5, 17, SK_M);
      line(arms, 16, 19, 9, 20, SH_D, 2);
      arms.rect(7, 19, 2, 2, SK_M).set(7, 19, SK_L);
      lay(f, arms);
    } else {
      // RA TAY: Dịch người sang trái 1px, vung tấm chài bung rộng hẳn bên phải -> khe hở thoáng giữa chân và chài!
      const legs = new P(FW, FH);
      legs.rect(3, 24, 9, 2, PT_D);
      legs.rect(2, 25, 3, 4, PT_L).rect(2, 25, 1, 4, PT_D);
      legs.rect(9, 25, 3, 4, PT_L).rect(11, 25, 1, 4, PT_D);
      legs.rect(2, 29, 3, 2, SD_D).set(3, 29, SK_L);
      legs.rect(9, 29, 3, 2, SD_D).set(10, 29, SK_L);
      lay(f, legs);

      const torso = new P(FW, FH);
      torso.rect(3, 18, 10, 6, SH_M);
      torso.rect(3, 18, 2, 6, SH_D);
      torso.rect(11, 18, 2, 6, SH_D);
      drawTowel(torso, 10, 18, 4);
      lay(f, torso);

      const head = new P(FW, FH);
      copyHead(head, 0, -2, 2, 15);
      f.put(head, 0, 0);

      // Chài bung xòe ở x=15..22, y=16..26 (khe hở sạch x=13..14 giữa chân và mép chài!)
      const net = new P(FW, FH);
      drawFlaredNetFront(net, 17, 16, 15, 22, 26);
      lay(f, net);

      const arms = new P(FW, FH);
      line(arms, 4, 20, 9, 21, SH_M, 2);
      arms.rect(9, 20, 2, 2, SK_L);
      line(arms, 12, 19, 16, 17, SH_M, 2);
      arms.rect(16, 16, 2, 2, SK_L).set(17, 17, SK_M);
      lay(f, arms);
    }
  } else if (row === 1) {
    // LÊN
    if (!cast) {
      const net = new P(FW, FH);
      drawBundledNet(net, 4, 16, 9);
      lay(f, net);

      const legs = new P(FW, FH);
      legs.rect(7, 23, 11, 3, PT_D);
      legs.rect(6, 25, 4, 4, PT_L).rect(6, 25, 1, 4, PT_D);
      legs.rect(15, 25, 4, 4, PT_L).rect(18, 25, 1, 4, PT_D);
      legs.rect(6, 29, 4, 2, SD_D).set(7, 29, SK_D);
      legs.rect(15, 29, 4, 2, SD_D).set(17, 29, SK_D);
      lay(f, legs);

      const torso = new P(FW, FH);
      torso.rect(8, 16, 10, 7, SH_M);
      torso.rect(8, 16, 2, 7, SH_D);
      torso.rect(16, 16, 2, 7, SH_D);
      drawTowel(torso, 8, 16, 5);
      lay(f, torso);

      const arms = new P(FW, FH);
      line(arms, 7, 18, 5, 17, SH_M, 2);
      arms.rect(4, 16, 2, 2, SK_M);
      line(arms, 18, 18, 19, 21, SH_D, 2);
      lay(f, arms);

      const head = new P(FW, FH);
      copyHead(head, 1, 1, 0, 15);
      f.put(head, 0, 0);
    } else {
      const net = new P(FW, FH);
      drawFlaredNetFront(net, 17, 14, 15, 22, 25);
      lay(f, net);

      const legs = new P(FW, FH);
      legs.rect(3, 24, 9, 2, PT_D);
      legs.rect(2, 25, 3, 4, PT_L).rect(2, 25, 1, 4, PT_D);
      legs.rect(9, 25, 3, 4, PT_L).rect(11, 25, 1, 4, PT_D);
      legs.rect(2, 29, 3, 2, SD_D).set(3, 29, SK_D);
      legs.rect(9, 29, 3, 2, SD_D).set(10, 29, SK_D);
      lay(f, legs);

      const torso = new P(FW, FH);
      torso.rect(3, 18, 10, 6, SH_M);
      torso.rect(3, 18, 2, 6, SH_D);
      torso.rect(11, 18, 2, 6, SH_D);
      drawTowel(torso, 4, 18, 5);
      lay(f, torso);

      const arms = new P(FW, FH);
      line(arms, 12, 19, 16, 16, SH_M, 2);
      arms.rect(15, 15, 2, 2, SK_M);
      line(arms, 3, 19, 2, 21, SH_D, 2);
      lay(f, arms);

      const head = new P(FW, FH);
      copyHead(head, 1, -2, 2, 15);
      f.put(head, 0, 0);
    }
  } else {
    // TRÁI (row 2) và PHẢI (row 3)
    const buildRight = (withTowel) => {
      const s = new P(FW, FH);
      if (!cast) {
        const farLeg = new P(FW, FH);
        for (let r = 0; r < 5; r++) {
          const lx = Math.round(14 + r * 0.5);
          farLeg.set(lx, 24 + r, PT_D);
          farLeg.set(lx + 1, 24 + r, PT_L);
          farLeg.set(lx + 2, 24 + r, PT_L);
        }
        farLeg.rect(16, 29, 3, 2, SD_D).set(17, 29, SK_M);
        lay(s, farLeg);

        const nearLeg = new P(FW, FH);
        for (let r = 0; r < 5; r++) {
          const lx = Math.round(10 - r * 0.5);
          nearLeg.set(lx, 24 + r, PT_D);
          nearLeg.set(lx + 1, 24 + r, PT_L);
          nearLeg.set(lx + 2, 24 + r, PT_L);
        }
        nearLeg.rect(7, 29, 3, 2, SD_D).set(8, 29, SK_L);
        lay(s, nearLeg);

        const torso = new P(FW, FH);
        for (let r = 0; r < 7; r++) {
          const off = r < 3 ? -1 : 0;
          for (let x = 10 + off; x <= 16 + off; x++) {
            torso.set(x, 17 + r, x <= 11 + off ? SH_D : SH_M);
          }
        }
        if (withTowel) drawTowel(torso, 12, 17, 5);
        lay(s, torso);

        const head = new P(FW, FH);
        copyHead(head, 3, 2, 1, 15);
        s.put(head, 0, 0);

        const net = new P(FW, FH);
        drawBundledNet(net, 5, 17, 9);
        lay(s, net);

        const arm = new P(FW, FH);
        line(arm, 11, 19, 7, 19, SH_M, 2);
        arm.rect(6, 18, 2, 2, SK_L).set(7, 19, SK_M);
        lay(s, arm);
      } else {
        const farLeg = new P(FW, FH);
        for (let r = 0; r < 5; r++) {
          const lx = Math.round(9 + r * 0.5);
          farLeg.set(lx, 24 + r, PT_D);
          farLeg.set(lx + 1, 24 + r, PT_L);
          farLeg.set(lx + 2, 24 + r, PT_L);
        }
        farLeg.rect(11, 29, 3, 2, SD_D).set(12, 29, SK_M);
        lay(s, farLeg);

        const nearLeg = new P(FW, FH);
        for (let r = 0; r < 5; r++) {
          const lx = Math.round(5 - r * 0.5);
          nearLeg.set(lx, 24 + r, PT_D);
          nearLeg.set(lx + 1, 24 + r, PT_L);
          nearLeg.set(lx + 2, 24 + r, PT_L);
        }
        nearLeg.rect(2, 29, 3, 2, SD_D).set(3, 29, SK_L);
        lay(s, nearLeg);

        const torso = new P(FW, FH);
        const rowsT = [[7, 13], [6, 13], [5, 12], [5, 11], [5, 10], [6, 10]];
        rowsT.forEach(([a, b], r) => {
          for (let x = a; x <= b; x++) torso.set(x, 18 + r, x <= a + 1 ? SH_D : SH_M);
        });
        if (withTowel) drawTowel(torso, 7, 18, 4);
        lay(s, torso);

        // Nón chài bung xòe hình phễu mềm mại từ bàn tay (x=14,y=19) tỏa rộng tới x=22 (y=13..27)!
        const net = new P(FW, FH);
        drawFlaredNetSide(net, 14, 19, 22, 13, 26);
        lay(s, net);

        const arm = new P(FW, FH);
        line(arm, 9, 19, 14, 19, SH_M, 2);
        arm.rect(14, 18, 2, 2, SK_L).set(15, 19, SK_M);
        lay(s, arm);

        const head = new P(FW, FH);
        copyHead(head, 3, -2, 2, 15);
        s.put(head, 0, 0);
      }
      return sealOutline(s);
    };
    const rPic = buildRight(row === 2);
    return row === 2 ? rPic.flip() : rPic;
  }
  return sealOutline(f);
}

// =============== 2. ONG_CHAI.GANH.PNG (192x128) ===============
function drawFishCreel(layer, cx, topY) {
  // Đuôi cá chẻ chữ V ánh bạc xanh ló rõ ở miệng giỏ
  layer.set(cx - 1, topY - 2, FISH_L);
  layer.set(cx + 1, topY - 2, FISH_M);
  layer.set(cx, topY - 1, FISH_B);
  layer.set(cx - 1, topY - 1, FISH_L);
  // Cổ giỏ thắt gọn (3px)
  layer.set(cx - 1, topY, BAM[4]);
  layer.set(cx, topY, BAM[3]);
  layer.set(cx + 1, topY, BAM[1]);
  // Thân giỏ tròn bầu đan tre
  for (let r = 1; r <= 4; r++) {
    const half = r === 4 ? 1 : 2;
    const band = r % 2 === 1;
    for (let dx = -half; dx <= half; dx++) {
      let c;
      if (dx <= -1) c = band ? BAM[4] : BAM[3];
      else if (dx === 0) c = band ? BAM[3] : BAM[2];
      else c = band ? BAM[2] : BAM[1];
      layer.set(cx + dx, topY + r, c);
    }
  }
  layer.set(cx - 1, topY + 5, BAM[1]);
  layer.set(cx, topY + 5, BAM[0]);
  layer.set(cx + 1, topY + 5, BAM[0]);
}

// Lưới chài vắt vai mềm mại với nếp gấp dọc + vòng gân liền nét (không chấm đốm!) + hạt chì đáy
function drawDrapedNetFront(layer, x0, topY, dir = 1) {
  const rows = [
    [0, 2],
    [0, 2],
    [0, 2],
    [0, 3],
    [0, 3],
    [0, 3],
    [-1, 3],
    [-1, 3],
  ];
  rows.forEach(([a, b], r) => {
    const y = topY + r;
    const xL = dir > 0 ? x0 + a : x0 - b;
    const xR = dir > 0 ? x0 + b : x0 - a;
    for (let x = xL; x <= xR; x++) {
      let c;
      if (r === rows.length - 1) {
        c = ((x - xL) % 2 === 0) ? LEAD : NET_S;
      } else if (r === 0) {
        c = x === xL ? NET_H : NET_M;
      } else {
        // Sọc nếp vải dọc + 2 vòng gân ngang thanh thoát
        const band = (r === 3 || r === 6);
        if (band) c = x === xL ? NET_M : NET_D;
        else if (x === xL) c = NET_H;
        else if (x === xR) c = NET_D;
        else c = NET_M;
      }
      layer.set(x, y, c);
    }
  });
  const fx = dir > 0 ? x0 : x0 - 2;
  layer.set(fx, topY + rows.length, LEAD);
  layer.set(fx + 2, topY + rows.length, LEAD);
}

// Lưới chài vắt vai nhìn nghiêng: đuôi trước ngắn, đuôi sau rủ chéo mềm ra sau lưng với nếp gấp liền nét!
function drawDrapedNetSide(layer, shoulderX, topY, facingRight) {
  const dir = facingRight ? -1 : 1;
  const frontX = shoulderX - dir * 1;
  layer.set(frontX, topY, NET_H); layer.set(frontX - dir, topY + 1, NET_M);
  layer.set(frontX, topY + 1, NET_H); layer.set(frontX, topY + 2, NET_D);
  layer.set(frontX, topY + 3, LEAD);

  const spine = [
    [0, 2],
    [1, 3],
    [2, 4],
    [2, 4],
    [2, 5],
    [2, 5],
    [3, 6],
    [3, 6],
    [3, 7],
  ];
  spine.forEach(([d0, d1], r) => {
    const y = topY + r;
    for (let d = d0; d <= d1; d++) {
      const x = shoulderX + dir * d;
      let c;
      if (r === spine.length - 1) {
        c = ((d - d0) % 2 === 0) ? LEAD : NET_S;
      } else if (r <= 1) {
        c = d === d0 ? NET_H : NET_M;
      } else {
        const band = (r === 3 || r === 6);
        if (band) c = d === d0 ? NET_M : NET_D;
        else if (d === d0) c = NET_H;
        else if (d === d1) c = NET_D;
        else c = NET_M;
      }
      layer.set(x, y, c);
    }
  });
  layer.set(shoulderX + dir * 4, topY + spine.length, LEAD);
  layer.set(shoulderX + dir * 6, topY + spine.length, LEAD);
}

function clearOuterArms(p, y0, y1) {
  for (let y = y0; y <= y1; y++) {
    for (let x = 0; x <= 6; x++) {
      const c = p.get(x, y);
      if (c && (c === SH_D || c === SH_M || c === SK_D || c === SK_M || c === SK_L || c === LEAD || c === O)) p.set(x, y, null);
    }
    for (let x = 17; x <= 23; x++) {
      const c = p.get(x, y);
      if (c && (c === SH_D || c === SH_M || c === SK_D || c === SK_M || c === SK_L || c === LEAD || c === O)) p.set(x, y, null);
    }
  }
  cleanOrphans(p);
}

function buildGanhFrame(row, col) {
  const base = getFrame(walk, col, row);
  const bob = row <= 1 ? BOB_UD[col] : BOB_LR[col];
  const loadBob = row <= 1 ? BOB_UD[(col + 7) % 8] : BOB_LR[(col + 7) % 8];

  if (row === 0) {
    // XUỐNG: Giỏ cá tách gọn bên hông trái (cx=4), lưới vắt vai tách rõ bên phải (x0=17) -> bóng đen siêu sạch!
    const f = base.crop(0, 0, FW, FH);
    clearOuterArms(f, 18 + bob, 25);
    sealOutline(f);

    line(f, 14, 17 + bob, 7, 22 + bob, STRAP_L, 1);

    const creel = new P(FW, FH);
    drawFishCreel(creel, 4, 22 + loadBob);
    lay(f, creel);

    const net = new P(FW, FH);
    drawDrapedNetFront(net, 17, 16 + loadBob, 1);
    lay(f, net);

    for (let y = 0; y <= 15 + Math.max(0, bob); y++) {
      for (let x = 0; x < FW; x++) {
        const c = base.get(x, y);
        if (c) f.set(x, y, c);
      }
    }

    const arms = new P(FW, FH);
    line(arms, 8, 18 + bob, 6, 21 + bob, SH_M, 2);
    arms.rect(5, 20 + bob, 2, 2, SK_L).set(6, 21 + bob, SK_M);
    line(arms, 15, 19 + bob, 16, 17 + bob, SH_D, 2);
    arms.rect(16, 16 + bob, 2, 2, SK_M).set(16, 16 + bob, SK_L);
    lay(f, arms);
    return sealOutline(f);
  } else if (row === 1) {
    // LÊN
    const f = base.crop(0, 0, FW, FH);
    clearOuterArms(f, 18 + bob, 25);
    sealOutline(f);

    line(f, 9, 17 + bob, 16, 22 + bob, STRAP_L, 1);

    const arms = new P(FW, FH);
    line(arms, 8, 19 + bob, 6, 17 + bob, SH_M, 2);
    arms.rect(5, 16 + bob, 2, 2, SK_M);
    line(arms, 16, 19 + bob, 18, 21 + bob, SH_D, 2);
    arms.rect(17, 21 + bob, 2, 2, SK_D);
    lay(f, arms);

    const net = new P(FW, FH);
    drawDrapedNetFront(net, 6, 16 + loadBob, -1);
    lay(f, net);

    const creel = new P(FW, FH);
    drawFishCreel(creel, 19, 22 + loadBob);
    lay(f, creel);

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

    if (isLeft) line(f, 13, 17 + bob, 8, 22 + bob, STRAP_L, 1);
    else line(f, 10, 17 + bob, 15, 22 + bob, STRAP_L, 1);

    const net = new P(FW, FH);
    drawDrapedNetSide(net, isLeft ? 12 : 11, 16 + loadBob, !isLeft);
    lay(f, net);

    // Giỏ cá nhích 1px ra trước-hông để tạo khấc eo tách bạch trên bóng đen!
    const creel = new P(FW, FH);
    drawFishCreel(creel, isLeft ? 7 : 16, 22 + loadBob);
    lay(f, creel);

    for (let y = 0; y <= 15 + bob; y++) {
      for (let x = 0; x < FW; x++) {
        const c = base.get(x, y);
        if (c) f.set(x, y, c);
      }
    }

    const arm = new P(FW, FH);
    if (isLeft) {
      line(arm, 12, 19 + bob, 10, 18 + bob, SH_M, 2);
      arm.rect(9, 17 + bob, 2, 2, SK_L).set(10, 18 + bob, SK_M);
    } else {
      line(arm, 11, 19 + bob, 13, 18 + bob, SH_M, 2);
      arm.rect(13, 17 + bob, 2, 2, SK_L).set(14, 18 + bob, SK_M);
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
console.log('ong_chai.lam.cau_ca:', e1.length ? e1 : 'OK');
console.log('ong_chai.ganh:', e2.length ? e2 : 'OK');

lam.save(path.join(ART_DIR, 'ong_chai.lam.cau_ca.png'));
ganh.save(path.join(ART_DIR, 'ong_chai.ganh.png'));
console.log('Review lam:', saveReview('ong_chai.lam.cau_ca', lam, tag));
console.log('Review ganh:', saveReview('ong_chai.ganh', ganh, tag));
