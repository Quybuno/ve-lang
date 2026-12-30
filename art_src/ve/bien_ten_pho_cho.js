// Vẽ biển tên Phố chợ: game/art/bien_ten.pho_cho.png (208 x 72)
// Theo art_src/de_bai/bien_ten.md, pho_cho.md, agy_pho.md:
// - Chất liệu Phố chợ: mái cổng chợ ngói âm dương hai tầng có đầu đao cong & chóp búp sen,
//   hai trụ cổng gạch trát vôi vàng, mặt bảng sơn son trầm phẳng yên (3 bậc NGOI[0..2], KHÔNG chữ)
//   ở x 28..179, y 28..53, chiếc nón lá nghiêng đúng dáng Bắc Bộ có quai lụa đỏ bên trái,
//   mẹt hàng tre tròn bày bó rau, cam bưởi và quả hồng bên phải.
// - Dây treo chạm hàng 0, cân hai bên quanh cột 104 (x = 54 và x = 154).
// - Dáng ngoài khác hẳn 4 tấm bien_ten kia.
// Chạy: node art_src/ve/bien_ten_pho_cho.js [round_tag]

const fs = require('fs');
const path = require('path');
const P = require('../../tools/hinh/png.js');
const M = require('../../tools/hinh/mau.js');
const { outline } = require('../../tools/hinh/khung.js');

const ROOT = path.join(__dirname, '../..');
const ART = path.join(ROOT, 'game/art');
const SOAT = path.join(ROOT, 'art_src/soat');
fs.mkdirSync(SOAT, { recursive: true });

const W = 208, H = 72;
const FACE = { x0: 28, x1: 179, y0: 28, y1: 53 };
const O = M.vien[0];
const RED = '#B9373A';

const GO = M.go, GT = M.goToi, NGOI = M.ngoi, GACH = M.gach, VUA = M.vua;
const VOI = M.voi, LA = M.la, CO = M.co, TRE = M.tre, TK = M.treKho;
const THOC = M.thoc, DAT = M.dat, STONE = M.stone;
const NON = '#865A2B #BD8A45 #E2B765 #F7DC97 #FFF3CB'.split(' ');

const VALID = new Set([
  O, RED, ...GO, ...GT, ...NGOI, ...GACH, ...VUA, ...VOI, ...LA, ...CO,
  ...TRE, ...TK, ...THOC, ...DAT, ...STONE, ...NON, ...M.tranh, ...M.vach, ...M.nuoc,
]);

const clamp = (v, lo, hi) => (v < lo ? lo : v > hi ? hi : v);
const inFace = (x, y) => x >= FACE.x0 && x <= FACE.x1 && y >= FACE.y0 && y <= FACE.y1;
const layer = () => new P(W, H);

function fillEllipse(p, cx, cy, rx, ry, fn, guardFace = true) {
  const x0 = Math.floor(cx - rx - 1), x1 = Math.ceil(cx + rx + 1);
  const y0 = Math.floor(cy - ry - 1), y1 = Math.ceil(cy + ry + 1);
  for (let y = y0; y <= y1; y++) {
    for (let x = x0; x <= x1; x++) {
      const nx = (x - cx) / rx, ny = (y - cy) / ry;
      if (nx * nx + ny * ny <= 1.0) {
        if (guardFace && inFace(x, y)) continue;
        const c = typeof fn === 'function' ? fn(x, y, nx, ny) : fn;
        if (c) p.set(x, y, c);
      }
    }
  }
}

function stampWithShadow(base, obj, sdx, sdy, shadowCol, innerOutline = true, guardFace = true) {
  if (shadowCol) {
    for (let y = 0; y < H; y++) {
      for (let x = 0; x < W; x++) {
        if (!obj.get(x, y)) continue;
        const sx = x + sdx, sy = y + sdy;
        if (sx < 0 || sx >= W || sy < 0 || sy >= H) continue;
        if (guardFace && inFace(sx, sy)) continue;
        if (base.get(sx, sy)) base.set(sx, sy, shadowCol);
      }
    }
  }
  if (innerOutline) {
    for (let y = 0; y < H; y++) {
      for (let x = 0; x < W; x++) {
        if (obj.get(x, y) || !base.get(x, y)) continue;
        if (guardFace && inFace(x, y)) continue;
        if ([[1, 0], [-1, 0], [0, 1], [0, -1]].some(([dx, dy]) => obj.get(x + dx, y + dy))) {
          base.set(x, y, O);
        }
      }
    }
  }
  for (let y = 0; y < H; y++) {
    for (let x = 0; x < W; x++) {
      const c = obj.get(x, y);
      if (!c || (guardFace && inFace(x, y))) continue;
      base.set(x, y, c);
    }
  }
}

function drawRope(p, cx, y0, y1, tilt = 1) {
  const rope = layer();
  for (let y = y0; y <= y1; y++) {
    for (let dx = -2; dx <= 2; dx++) {
      const x = cx + dx;
      const phase = (((y + dx * tilt) % 4) + 4) % 4;
      let idx;
      if (phase === 0) idx = dx <= -1 ? 1 : 0;
      else if (phase === 1) idx = dx === -2 ? 4 : dx === -1 ? 5 : dx === 0 ? 4 : dx === 1 ? 2 : 1;
      else if (phase === 2) idx = dx === -2 ? 3 : dx === -1 ? 4 : dx === 0 ? 3 : dx === 1 ? 2 : 0;
      else idx = dx <= 0 ? 2 : 1;
      rope.set(x, y, TK[clamp(idx, 0, 5)]);
    }
  }
  // Vòng buộc song mây dày ôm bờ nóc cánh
  for (let dy = -1; dy <= 4; dy++) {
    const hw = dy === -1 || dy === 4 ? 2 : 3;
    for (let dx = -hw; dx <= hw; dx++) {
      const idx = (dy === 1 || dy === 3) ? 0 : dx <= -1 ? 4 : dx === 0 ? 3 : dx === 1 ? 2 : 1;
      rope.set(cx + dx, y1 + dy, TK[idx]);
    }
  }
  stampWithShadow(p, rope, 1, 1, NGOI[0], true, true);
}

function drawTile(p, x0, yTop, h, ramp, shadeShift = 0) {
  const pick = i => ramp[clamp(i + shadeShift, 0, 5)];
  for (let r = 0; r < h - 1; r++) {
    for (let c = 0; c < 4; c++) {
      const idx = r === h - 2 ? 0 : c === 0 ? 0 : c === 1 ? (r < 2 ? 2 : 1) : c === 2 ? (r < 2 ? 3 : 2) : 1;
      p.set(x0 + c, yTop + r, pick(idx));
    }
  }
  const capH = h + 1;
  for (let r = 0; r < capH; r++) {
    for (let c = 0; c < 6; c++) {
      if (r === capH - 1 && (c === 0 || c === 5)) continue;
      if (r === capH - 1 && (c === 1 || c === 4)) { p.set(x0 + 4 + c, yTop + r, pick(0)); continue; }
      let idx;
      if (r >= capH - 3) {
        const rr = r - (capH - 3);
        idx = rr === 0 ? (c === 0 ? 1 : c <= 2 ? 5 : c <= 3 ? 4 : c === 4 ? 2 : 0)
            : rr === 1 ? (c === 0 ? 0 : c === 1 ? 4 : c <= 3 ? 2 : 0) : 0;
      } else {
        idx = c === 0 ? 1 : c === 1 ? (r <= 2 ? 5 : 4) : c === 2 ? (r <= 2 ? 4 : 3) : c === 3 ? 3 : c === 4 ? 1 : 0;
      }
      p.set(x0 + 4 + c, yTop + r, pick(idx));
    }
  }
}

function drawBienTenPhoCho() {
  const p = layer();

  // ---- 1. MẶT BẢNG HIỆU CỔNG CHỢ SƠN SON TRẦM (x=25..182, y=24..61) ----
  // Mặt chữ x 28..179, y 28..53: đúng 3 bậc kề NGOI[0], NGOI[1], NGOI[2], phẳng yên, vân ngang mảnh!
  const grainSegs = [
    [31, 36, 54], [31, 88, 108], [31, 142, 162],
    [34, 62, 76], [34, 118, 134],
    [39, 34, 52], [39, 78, 98], [39, 128, 148], [39, 160, 174],
    [43, 56, 70], [43, 106, 122], [43, 150, 166],
    [48, 38, 56], [48, 86, 106], [48, 136, 156],
    [51, 66, 80], [51, 116, 130],
  ];
  const isGrain = (x, y) => grainSegs.some(([gy, a, b]) => y === gy && x >= a && x <= b);

  for (let y = 24; y <= 61; y++) {
    for (let x = 25; x <= 182; x++) {
      const dxC = Math.abs(x - 104);
      const botY = dxC < 34 ? 61 : dxC < 56 ? 60 : dxC < 72 ? 58 : 57;
      if (y > botY) continue;

      if (inFace(x, y)) {
        let c = NGOI[1];
        if (y === 28 || y === 53) c = NGOI[0];
        else if (y === 37 || y === 46) c = NGOI[0];
        else if (isGrain(x, y)) c = NGOI[2];
        p.set(x, y, c);
      } else {
        if (y <= 27) {
          p.set(x, y, y === 24 ? GO[4] : y === 25 ? GO[3] : y === 26 ? GO[1] : GO[0]);
        } else if (y >= 54) {
          const fromBot = botY - y;
          let col = GO[fromBot === 0 ? 0 : fromBot === 1 ? 1 : y === 54 ? 4 : y === 55 ? 3 : 2];
          // Đường chỉ thếp vàng liền mạch sắc nét (không rắc chấm xen kẽ!)
          if (y === 55 && x >= 34 && x <= 173) col = x < 104 ? THOC[3] : THOC[2];
          if (y === 56 && x >= 74 && x <= 134) col = GO[1];
          p.set(x, y, col);
        } else {
          const edge = x < 28 ? (x - 25) : (182 - x);
          p.set(x, y, GO[edge === 0 ? 4 : edge === 1 ? 3 : 1]);
        }
      }
    }
  }
  // Hoa văn búp sen chạm gỗ gọn gàng ở đáy giữa yếm bảng (x=95..113, y=58..63)
  fillEllipse(p, 104, 60, 9.5, 3.3, (x, y, nx, ny) => {
    if (ny > 0.55) return GO[0];
    if (Math.abs(nx) < 0.22 && ny > -0.35 && ny < 0.25) return THOC[4];
    if (Math.abs(nx) < 0.42 && ny < 0.1) return GO[5];
    return ny < 0 ? GO[4] : GO[2];
  }, true);

  // ---- 2. HAI TRỤ CỔNG CHỢ GẠCH TRÁT VÔI VÀNG (x=15..24 và x=183..192, ngoài FACE!) ----
  for (const [px0, side] of [[15, -1], [183, 1]]) {
    const pil = layer();
    // Chân đế gạch đỏ (y=57..63)
    for (let y = 57; y <= 63; y++) {
      for (let x = px0 - 1; x <= px0 + 10; x++) {
        let idx = y === 57 ? 4 : y === 58 ? 3 : y <= 61 ? 2 : 1;
        if (x === px0 - 1) idx = Math.min(5, idx + 1);
        if (x >= px0 + 9) idx = Math.max(0, idx - 1);
        if (y === 60 && (x - px0) % 4 === 0) idx = 0;
        pil.set(x, y, GACH[idx]);
      }
    }
    // Thân trụ vôi vàng cổ kính, lộ mảng gạch đỏ bong vữa (giống cong_cho.xong.png)
    for (let y = 24; y <= 56; y++) {
      for (let x = px0; x <= px0 + 9; x++) {
        const dx = x - px0;
        let col = VOI[dx <= 1 ? 5 : dx <= 5 ? 4 : dx <= 7 ? 3 : 2];
        if (y <= 26) col = VOI[dx <= 2 ? 3 : 1];
        const brickPatch = (side < 0 && y >= 47 && y <= 54 && dx >= 1 && dx <= 6)
                        || (side > 0 && y >= 30 && y <= 38 && dx >= 2 && dx <= 7);
        if (brickPatch) {
          const mortar = (y % 3 === 0) || ((dx + (y / 3 | 0) * 2) % 4 === 0);
          col = mortar ? VUA[3] : GACH[dx <= 4 ? 3 : 2];
        }
        pil.set(x, y, col);
      }
    }
    // Đầu trụ vữa giật cấp cổ điển
    for (let y = 21; y <= 24; y++) {
      const pad = y <= 22 ? 2 : 1;
      for (let x = px0 - pad; x <= px0 + 9 + pad; x++) {
        const idx = y === 21 ? 4 : y === 22 ? 3 : y === 23 ? 2 : 1;
        pil.set(x, y, VUA[x > px0 + 7 ? Math.max(0, idx - 1) : idx]);
      }
    }
    // Búp vữa đèn lồng đá/vữa cổ trên đỉnh trụ phải (tạo cân bằng cổ kính với nón lá bên trái)
    if (side > 0) {
      fillEllipse(pil, px0 + 5, 18, 3.6, 3.5, (x, y, nx, ny) => nx + ny < -0.2 ? VUA[4] : ny < 0.3 ? VUA[3] : VUA[1], true);
      pil.set(px0 + 5, 14, VUA[4]);
      pil.set(px0 + 4, 15, VUA[4]); pil.set(px0 + 5, 15, VUA[3]);
    }
    stampWithShadow(p, pil, side < 0 ? 1 : -1, 1, GO[0], true, true);
  }

  // ---- 3. MÁI CỔNG CHỢ NGÓI ÂM DƯƠNG HAI TẦNG + BỜ NÓC VỮA GIÀ (cùng độ cổ kính với bien_ten.lang_cu!) ----
  const roof = layer();
  for (let x = 38; x <= 169; x++) { roof.set(x, 23, GO[3]); roof.set(x, 24, GO[1]); }
  for (let i = 0; i < 3; i++) {
    drawTile(roof, 38 + i * 10, 14, 9, NGOI, i === 1 ? -1 : 0);
    drawTile(roof, 140 + i * 10, 14, 9, NGOI, i === 2 ? -1 : 0);
  }
  // Cổ diêm cổng chợ (x=66..141, y=19..23) có chấn song gỗ nhỏ
  for (let y = 19; y <= 23; y++) {
    for (let x = 66; x <= 141; x++) {
      roof.set(x, y, y === 19 ? GO[0] : y <= 21 ? VOI[4] : VOI[3]);
    }
    for (let sx = 74; sx <= 134; sx += 12) {
      if (y >= 20 && y <= 22) { roof.set(sx, y, GO[1]); roof.set(sx + 1, y, GO[2]); }
    }
  }
  // Tầng mái giữa 8 nhịp ngói âm dương
  for (let i = 0; i < 8; i++) {
    drawTile(roof, 64 + i * 10, 10, 9, NGOI, (i === 2 || i === 6) ? -1 : 0);
  }
  // Bờ nóc vữa già (VUA[1..4], vài vệt nứt nhỏ, không chói trắng!) + đầu đao cong hai bên
  const cracks = new Set([46, 82, 128, 160]);
  for (let x = 35; x <= 64; x++) {
    const lift = x < 43 ? Math.round((43 - x) * 0.45) : 0;
    for (let dy = 0; dy < 3; dy++) {
      const idx = cracks.has(x) ? (dy === 0 ? 1 : 0) : (dy === 0 ? (x < 48 ? 4 : 3) : dy === 1 ? 2 : 1);
      roof.set(x, 12 - lift + dy, VUA[idx]);
    }
  }
  for (let x = 143; x <= 172; x++) {
    const lift = x > 164 ? Math.round((x - 164) * 0.45) : 0;
    for (let dy = 0; dy < 3; dy++) {
      const idx = cracks.has(x) ? (dy === 0 ? 1 : 0) : (dy === 0 ? (x > 162 ? 4 : 3) : dy === 1 ? 2 : 1);
      roof.set(x, 12 - lift + dy, VUA[idx]);
    }
  }
  for (let x = 59; x <= 148; x++) {
    const lift = x < 64 ? Math.round((64 - x) * 0.55) : x > 143 ? Math.round((x - 143) * 0.55) : 0;
    for (let dy = 0; dy < 3; dy++) {
      const idx = cracks.has(x) ? (dy === 0 ? 1 : 0) : (dy === 0 ? (x % 11 < 4 ? 4 : 3) : dy === 1 ? 3 : 1);
      roof.set(x, 8 - lift + dy, VUA[idx]);
    }
  }
  // Chóp búp sen cổ giữa nóc (VUA[2..4] + nụ đất nung/vàng trầm THOC[2..4])
  fillEllipse(roof, 104, 6.5, 5.5, 2.8, (x, y, nx, ny) => nx + ny < 0 ? VUA[4] : VUA[2], true);
  fillEllipse(roof, 104, 4.0, 2.3, 2.2, (x, y, nx, ny) => nx < 0 ? THOC[4] : THOC[2], true);
  roof.set(104, 2, THOC[4]);
  // Vài chấm rêu cổ thật nhỏ ở kẽ đầu đao (tăng nét cổ kính đồng bộ với làng)
  roof.set(42, 11, LA[3]); roof.set(43, 12, LA[2]);
  roof.set(164, 11, LA[3]); roof.set(163, 12, LA[2]);

  stampWithShadow(p, roof, 0, 2, NGOI[0], true, true);

  // ---- 4. HAI DÂY TREO THỪNG VẶN CÂN QUANH CỘT 104 (x=54 và x=154, chạm hàng 0!) ----
  drawRope(p, 54, 0, 12, 1);
  drawRope(p, 154, 0, 12, -1);

  // ---- 5. CHIẾC NÓN LÁ BẮC BỘ DÁNG RỘNG NGHIÊNG + QUAI LỤA ĐỎ BÊN TRÁI (x=1..27, y=18..57, ngoài FACE!) ----
  // Tỉ lệ chuẩn nón lá Việt Nam (góc chóp tù duyên dáng ~100°, rộng vành 27 px, cao chóp 16 px — KHÔNG nhọn như mũ phù thủy!)
  // Quai lụa đỏ xuất phát TỪ DƯỚI LÒNG NÓN (không đè lên mặt lá trước!)
  const hat = layer();
  const apex = [13, 19], rimL = [1, 34], rimR = [26, 42];
  const rimCx = (rimL[0] + rimR[0]) * 0.5, rimCy = (rimL[1] + rimR[1]) * 0.5;
  const rx = Math.hypot(rimR[0] - rimL[0], rimR[1] - rimL[1]) * 0.5;
  const ang = Math.atan2(rimR[1] - rimL[1], rimR[0] - rimL[0]);
  const ca = Math.cos(ang), sa = Math.sin(ang);

  // 5a. Vẽ QUAI NÓN LỤA ĐỎ trước (nằm ở lớp sau chui ra từ lòng nón!)
  for (let i = 0; i <= 28; i++) {
    const t = i / 28;
    const qx = Math.round(6 + t * 14);
    const qy = Math.round(37 + Math.sin(t * Math.PI) * 16 + t * 3);
    if (qx <= 26) {
      hat.set(qx, qy, t < 0.45 ? NGOI[4] : RED);
      hat.set(qx, qy + 1, t < 0.45 ? RED : NGOI[1]);
    }
  }
  // Đáy quai nón thắt nơ nhỏ xinh ở đáy vòng (x=13, y=54..56)
  hat.set(13, 55, NGOI[4]); hat.set(14, 55, RED); hat.set(13, 56, NGOI[1]);

  // 5b. Mặt lòng nón tối bên dưới vành (hình elip nghiêng theo vành nón)
  for (let y = 28; y <= 46; y++) {
    for (let x = 1; x <= 27; x++) {
      const dx = x - rimCx, dy = y - rimCy;
      const lx = dx * ca + dy * sa, ly = -dx * sa + dy * ca;
      const d = (lx / rx) ** 2 + (ly / 4.2) ** 2;
      if (d <= 1.0 && ly >= -0.8) {
        hat.set(x, y, d > 0.72 ? NON[1] : NON[0]);
      }
    }
  }
  // 5c. Thân chóp nón lá rộng duyên dáng (vẽ đè lên đầu quai nón -> quai nón chui tự nhiên từ dưới vành ra!)
  for (let y = 18; y <= 44; y++) {
    for (let x = 1; x <= 27; x++) {
      const dx = x - rimCx, dy = y - rimCy;
      const lx = dx * ca + dy * sa, ly = -dx * sa + dy * ca;
      const ax = apex[0] - rimCx, ay = apex[1] - rimCy;
      const alen = Math.hypot(ax, ay);
      const along = ((x - rimCx) * ax + (y - rimCy) * ay) / (alen * alen);
      const perp = ((x - rimCx) * (-ay) + (y - rimCy) * ax) / alen;
      const maxPerp = rx * (1 - along * 0.94);
      const inCone = along >= 0 && along <= 1.02 && Math.abs(perp) <= maxPerp + 0.35;
      const inRimCurve = along < 0 && along > -0.18 && (lx / rx) ** 2 + (ly / 3.4) ** 2 <= 1.0 && ly <= 1.6;
      if (!inCone && !inRimCurve) continue;

      const ringDist = Math.hypot(x - apex[0], y - apex[1]);
      const isRing = (Math.round(ringDist) % 4 === 0) && ringDist > 3.5 && ringDist < 19;
      const isRim = along < 0.1;
      let idx;
      if (isRim) {
        idx = perp < 0 ? 2 : 1; // cạp vành nón tre
      } else {
        if (perp < -maxPerp * 0.35) idx = 4;
        else if (perp < maxPerp * 0.08) idx = 3;
        else if (perp < maxPerp * 0.55) idx = 2;
        else idx = 1;
        if (isRing) idx = Math.max(0, idx - 1);
      }
      if (ringDist < 2.2) idx = 4; // chóp nón sáng
      hat.set(x, y, NON[clamp(idx, 0, 4)]);
    }
  }
  stampWithShadow(p, hat, 2, 2, GO[0], true, true);

  // ---- 6. MẸT HÀNG TRE TRÒN BÀY RAU CỦ QUẢ BÊN PHẢI (x=180..206, y=42..69, TUYỆT ĐỐI KHÔNG VÀO FACE!) ----
  const met = layer();
  const mcx = 193, mcy = 56, mrx = 13.0, mry = 12.2;
  // Vành cạp mẹt tre mịn, có mối buộc lạt gọn theo chu kỳ góc (KHÔNG sọc ca-rô nhiễu!)
  fillEllipse(met, mcx, mcy, mrx, mry, (x, y, nx, ny) => {
    const r = Math.hypot(nx, ny);
    if (r > 0.78) {
      const a = Math.atan2(ny, nx);
      const knot = Math.abs(Math.sin(a * 6)) > 0.96; // 12 mối lạt buộc đều quanh cạp mẹt!
      if (knot) return TK[1];
      const lit = -(nx * 0.5 + ny * 0.8);
      return lit > 0.35 ? TK[5] : lit > -0.05 ? TK[4] : lit > -0.45 ? TK[3] : TK[2];
    }
    // Lòng mẹt đan nan tối ấm để làm nổi bật rau củ quả bên trên
    const weave = (((x >> 1) + (y >> 1)) % 2 === 0);
    return weave ? TK[1] : TK[0];
  }, true);

  // Các món hàng trên mẹt: từng món vẽ thành lớp riêng có viền tách rõ ràng!
  // 6a. Bó rau cải xanh mướt (góc trên-trái lòng mẹt) có cuống trắng buộc lạt!
  const veg = layer();
  fillEllipse(veg, mcx - 4.5, mcy - 3.0, 4.6, 3.6, (x, y, nx, ny) =>
    nx + ny < -0.25 ? LA[5] : ny < 0.2 ? LA[4] : ny < 0.6 ? LA[3] : LA[1], true);
  fillEllipse(veg, mcx - 1.8, mcy - 4.8, 3.4, 2.5, (x, y, nx, ny) =>
    nx + ny < -0.1 ? TRE[4] : ny < 0.4 ? TRE[3] : LA[2], true);
  // Cuống rau sáng + dây lạt vàng buộc ngang bó rau
  veg.set(mcx - 7, mcy - 1, VOI[5]); veg.set(mcx - 6, mcy - 1, VOI[4]);
  veg.set(mcx - 5, mcy - 2, THOC[4]); veg.set(mcx - 5, mcy - 1, THOC[3]);
  stampWithShadow(met, veg, 0, 1, TK[0], true, true);

  // 6b. Ba quả cam / bưởi vàng óng xếp cụm gọn gàng góc trên-phải lòng mẹt (mỗi quả có viền tách rõ!)
  for (const [fx, fy, fr] of [[mcx + 4.8, mcy - 3.0, 3.0], [mcx + 5.2, mcy + 2.0, 3.1], [mcx + 1.0, mcy + 0.4, 2.8]]) {
    const frt = layer();
    fillEllipse(frt, fx, fy, fr, fr * 0.9, (x, y, nx, ny) =>
      nx + ny < -0.35 ? THOC[5] : nx + ny < 0.15 ? THOC[4] : ny < 0.6 ? THOC[3] : THOC[1], true);
    frt.set(Math.round(fx), Math.round(fy - fr + 1), LA[2]); // cuống xanh nhỏ xíu
    stampWithShadow(met, frt, 0, 1, TK[0], true, true);
  }

  // 6c. Hai quả hồng / cà chua đỏ mọng góc dưới-trái lòng mẹt
  for (const [rx, ry, rr] of [[mcx - 4.2, mcy + 3.8, 3.0], [mcx + 0.2, mcy + 5.2, 2.8]]) {
    const pers = layer();
    fillEllipse(pers, rx, ry, rr, rr * 0.88, (x, y, nx, ny) =>
      nx + ny < -0.3 ? NGOI[5] : nx + ny < 0.2 ? NGOI[4] : ny < 0.6 ? RED : NGOI[1], true);
    pers.set(Math.round(rx), Math.round(ry - rr + 1), LA[1]);
    stampWithShadow(met, pers, 0, 1, TK[0], true, true);
  }

  stampWithShadow(p, met, -2, 2, GO[0], true, true);

  const out = outline(p);

  // Kiểm tra nghiêm ngặt mọi quy chuẩn!
  let faceColors = new Set();
  for (let y = 0; y < H; y++) {
    for (let x = 0; x < W; x++) {
      const i = (y * W + x) * 4;
      const a = out.d[i + 3];
      if (a !== 0 && a !== 255) throw new Error(`alpha=${a} at (${x},${y})`);
      if (a === 255) {
        const c = out.get(x, y);
        if (!VALID.has(c)) throw new Error(`invalid color ${c} at (${x},${y})`);
        if (inFace(x, y)) faceColors.add(c);
      } else if (inFace(x, y)) {
        throw new Error(`transparent pixel inside FACE at (${x},${y})`);
      }
    }
  }
  if (faceColors.size > 3) throw new Error(`FACE has ${faceColors.size} colors (>3): ${[...faceColors].join(',')}`);
  const topCols = [];
  for (let x = 0; x < W; x++) if (out.get(x, 0)) topCols.push(x);
  console.log('FACE colors:', [...faceColors], '| top row:', topCols[0], '..', topCols[topCols.length - 1]);
  return out;
}

// Vẽ chữ mẫu pixel thật nhỏ CHỈ TRÊN ẢNH SOÁT (không ghi vào game/art!) để kiểm độ rõ của mặt chữ
function drawMockText(pic) {
  const copy = new P(pic.w, pic.h).put(pic, 0, 0);
  const FG = '#FFF3D2';
  // Pixel font 5x7 đơn giản chỉ cho chữ "PHO CHO"
  const glyphs = {
    P: ['1111.', '1...1', '1...1', '1111.', '1....', '1....', '1....'],
    H: ['1...1', '1...1', '1...1', '11111', '1...1', '1...1', '1...1'],
    O: ['.111.', '1...1', '1...1', '1...1', '1...1', '1...1', '.111.'],
    C: ['.1111', '1....', '1....', '1....', '1....', '1....', '.1111'],
    ' ': ['...', '...', '...', '...', '...', '...', '...'],
  };
  const str = 'PHO CHO';
  let ox = 62, oy = 34;
  for (const ch of str) {
    const g = glyphs[ch];
    for (let y = 0; y < g.length; y++) {
      for (let x = 0; x < g[y].length; x++) {
        if (g[y][x] === '1') {
          for (let dy = -1; dy <= 2; dy++)
            for (let dx = -1; dx <= 2; dx++)
              copy.set(ox + x * 2 + dx, oy + y * 2 + dy, O);
        }
      }
    }
    ox += (g[0].length + 1) * 2;
  }
  ox = 62;
  for (const ch of str) {
    const g = glyphs[ch];
    for (let y = 0; y < g.length; y++)
      for (let x = 0; x < g[y].length; x++)
        if (g[y][x] === '1') copy.rect(ox + x * 2, oy + y * 2, 2, 2, FG);
    ox += (g[0].length + 1) * 2;
  }
  return copy;
}

function makeReview(phoCho, tag) {
  const others = ['lang_cu', 'bai_song', 'doi_tre', 'dong_ben_song'].map(id => [id, P.load(path.join(ART, `bien_ten.${id}.png`))]);

  // 1. Phóng x6: trên không chữ, dưới viết thử chữ lên mặt chữ
  const pad = 16;
  const z6 = new P(W * 6 + pad * 2, H * 6 * 2 + pad * 3).rect(0, 0, W * 6 + pad * 2, H * 6 * 2 + pad * 3, M.co[3]);
  z6.put(phoCho.scale(6), pad, pad);
  z6.put(drawMockText(phoCho).scale(6), pad, H * 6 + pad * 2);
  z6.save(path.join(SOAT, `bien_ten_pho_cho_6x_${tag}.png`));

  // 2. So sánh cả năm tấm (màu + bóng đen)
  const all = [...others, ['pho_cho', phoCho]];
  const s = 3;
  const cw = W * s + pad * 2, ch = H * s + pad;
  const comp = new P(cw * 2, ch * all.length + pad).rect(0, 0, cw * 2, ch * all.length + pad, M.co[3]);
  all.forEach(([id, pic], idx) => {
    const y = pad + idx * ch;
    comp.put(pic.scale(s), pad, y);
    const sil = new P(W, H);
    for (let py = 0; py < H; py++)
      for (let px = 0; px < W; px++)
        if (pic.get(px, py)) sil.set(px, py, O);
    comp.put(sil.scale(s), cw + pad, y);
  });
  comp.save(path.join(SOAT, `bien_ten_5_tam_${tag}.png`));
  console.log('Saved bien_ten review sheets for', tag);
}

const tag = process.argv[2] || 'r2';
const sign = drawBienTenPhoCho();
sign.save(path.join(ART, 'bien_ten.pho_cho.png'));
console.log('Wrote game/art/bien_ten.pho_cho.png');
makeReview(sign, tag);
