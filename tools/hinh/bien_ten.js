// Bốn tấm biển tên vùng (208 × 72) và bản phác hai dáng (phóng 4 lần, cạnh nhau).
// Chạy: node tools/hinh/bien_ten.js [lang_cu|bai_song|doi_tre|dong_ben_song ...]
// Không dùng Math.random(), không gọi MCP. Chỉ dùng bảng màu mục 4 của docs/ART_UI_SPEC.md và viền #2A1A12.
const fs = require('fs');
const path = require('path');
const P = require('./png.js');
const M = require('./mau.js');
const { outline } = require('./khung.js');

const W = 208, H = 72;
const FACE = { x0: 28, x1: 179, y0: 28, y1: 53 };
const O = M.vien[0]; // #2A1A12

const ART_DIR = path.join(__dirname, '../../game/art');
const SKETCH_DIR = path.join(__dirname, '../../art_src/phac/bien_ten');

// Các dải màu chuẩn mục 4 của docs/ART_UI_SPEC.md (lá & cỏ dùng dải Xuân).
const GO = M.go, GT = M.goToi, NGOI = M.ngoi, GACH = M.gach, VUA = M.vua;
const LA = M.la, CO = M.co, TRE = M.tre, TK = M.treKho, TRANH = M.tranh, THOC = M.thoc;
const DAT = M.dat, VACH = M.vach, NUOC = M.nuoc, STONE = M.stone;

// ---- Hàm trợ giúp tất định ----
const clamp = (v, lo, hi) => (v < lo ? lo : v > hi ? hi : v);
const lerp = (a, b, t) => a + (b - a) * t;
const inFace = (x, y) => x >= FACE.x0 && x <= FACE.x1 && y >= FACE.y0 && y <= FACE.y1;
const layer = () => new P(W, H);

function line(p, x0, y0, x1, y1, c, r = 0, guardFace = false) {
  const dx = x1 - x0, dy = y1 - y0;
  const steps = Math.max(Math.abs(dx), Math.abs(dy), 1) * 2;
  for (let i = 0; i <= steps; i++) {
    const x = Math.round(x0 + (dx * i) / steps);
    const y = Math.round(y0 + (dy * i) / steps);
    if (r <= 0) {
      if (!guardFace || !inFace(x, y)) p.set(x, y, c);
    } else {
      for (let oy = -r; oy <= r; oy++)
        for (let ox = -r; ox <= r; ox++)
          if (ox * ox + oy * oy <= r * r + 0.35) {
            if (!guardFace || !inFace(x + ox, y + oy)) p.set(x + ox, y + oy, c);
          }
    }
  }
}

function fillEllipse(p, cx, cy, rx, ry, fn, guardFace = false) {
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

// Vẽ từ bảng ký tự pixel thủ công.
function putArt(p, ox, oy, rows, pal, flipX = false, guardFace = false) {
  for (let y = 0; y < rows.length; y++) {
    const r = rows[y];
    for (let x = 0; x < r.length; x++) {
      const ch = r[x];
      if (ch === '.' || ch === ' ') continue;
      const c = ch === '#' ? O : pal[ch];
      if (!c) continue;
      const px = flipX ? ox + (r.length - 1 - x) : ox + x;
      const py = oy + y;
      if (guardFace && inFace(px, py)) continue;
      p.set(px, py, c);
    }
  }
}

// Ghép một lớp đối tượng lên nền với bóng đổ (dx, dy) lên pixel bên dưới và viền tách lớp 1 px CHỈ trên nền đã có
// (để không tạo viền kép 2 px ở biên ngoài khi gọi outline(p) một lần cuối cùng!).
function stampWithShadow(base, obj, shadowDx, shadowDy, shadowColor, addInnerOutline = true, guardFace = true) {
  if (shadowColor) {
    for (let y = 0; y < H; y++) {
      for (let x = 0; x < W; x++) {
        if (!obj.get(x, y)) continue;
        const sx = x + shadowDx, sy = y + shadowDy;
        if (sx < 0 || sx >= W || sy < 0 || sy >= H) continue;
        if (guardFace && inFace(sx, sy)) continue;
        if (base.get(sx, sy)) base.set(sx, sy, shadowColor);
      }
    }
  }
  if (addInnerOutline) {
    for (let y = 0; y < H; y++) {
      for (let x = 0; x < W; x++) {
        if (obj.get(x, y)) continue;
        if (!base.get(x, y)) continue; // chỉ viền tách ở phần chồng lên nền có sẵn; biên ngoài để bước outline(p) lo đúng 1 px!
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
      if (!c) continue;
      if (guardFace && inFace(x, y)) continue;
      base.set(x, y, c);
    }
  }
}

// Dây thừng vặn từng múi chéo từ y0 tới y1 quanh trục cx (rộng 5 px).
function drawTwistedRope(p, cx, y0, y1, ramp, tilt = 1, guardFace = true) {
  const hw = 2;
  for (let y = y0; y <= y1; y++) {
    for (let dx = -hw; dx <= hw; dx++) {
      const x = cx + dx;
      if (guardFace && inFace(x, y)) continue;
      const phase = (((y + dx * tilt) % 5) + 5) % 5;
      let idx;
      if (phase === 0) idx = 0;
      else if (phase === 1) idx = dx <= -1 ? 4 : dx === 0 ? 3 : 2;
      else if (phase === 2) idx = dx <= -1 ? 5 : dx === 0 ? 4 : 2;
      else if (phase === 3) idx = dx <= -1 ? 4 : dx === 0 ? 3 : 1;
      else idx = dx <= 0 ? 2 : 1;
      if (dx === hw && idx > 1) idx -= 1;
      p.set(x, y, ramp[clamp(idx, 0, 5)]);
    }
  }
}

// Nút thắt chão quấn quanh cạp mạn thuyền có khối 3D, vòng dây ôm gọn cạp và đầu dây rũ mềm.
function drawRopeKnot(p, cx, cy, ramp, tailDir = 1) {
  const k = layer();
  // Hai vòng chão quấn gọn sát dưới cạp mạn thuyền (mảng liền khối, không rắc chấm).
  for (let dy = 0; dy <= 3; dy++) {
    for (let dx = -3; dx <= 3; dx++) {
      if (Math.abs(dx) === 3 && dy >= 3) continue;
      const shade = dx <= -2 ? 4 : dx <= 0 ? 3 : dx === 1 ? 2 : 1;
      const v = clamp(shade - (dy >= 2 ? 1 : 0), 0, 5);
      k.set(cx + dx, cy + dy, ramp[v]);
    }
  }
  // Rãnh dây vắt chéo giữa vòng ôm cạp mạn.
  k.set(cx - 1, cy + 2, ramp[0]);
  k.set(cx, cy + 3, ramp[0]);
  k.set(cx + 1, cy + 2, ramp[1]);

  // Đầu dây tưa rũ mềm gọn gàng sang một bên.
  for (let i = 0; i < 4; i++) {
    const tx = cx + tailDir * (3 + i);
    const ty = cy + 1 + Math.floor(i * 0.65);
    k.set(tx, ty, ramp[i < 2 ? 3 : 2]);
    k.set(tx, ty + 1, ramp[i < 2 ? 2 : 1]);
  }

  // Nút thắt chính tròn chắc ngồi gọn trên gờ cạp mạn.
  fillEllipse(k, cx, cy - 1, 3.8, 3.0, (x, y, nx, ny) => {
    const d = (x - cx) + (y - (cy - 1)) * 0.85;
    const band = (((Math.round(d) % 3) + 3) % 3);
    if (band === 0 && ny > -0.25) return ramp[0];
    if (nx < -0.15 && ny < 0.05) return ramp[5];
    if (ny < 0.15 && nx < 0.35) return ramp[4];
    if (ny < 0.55) return ramp[3];
    if (ny < 0.8) return ramp[1];
    return ramp[0];
  });
  k.set(cx - 2, cy - 3, ramp[5]);
  k.set(cx - 1, cy - 3, ramp[5]);
  k.set(cx + 1, cy - 2, ramp[4]);
  k.set(cx, cy, ramp[0]);
  stampWithShadow(p, k, 1, 1, GT[0], true, true);
}

// ---- Lá trầu hình tim có gân (vẽ thủ công từng điểm ảnh, rõ thùy tim, mũi nhọn và gân lá) ----
const BETEL_PAL = { '5': LA[5], '4': LA[4], '3': LA[3], '2': LA[2], '1': LA[1], '0': LA[0] };

// Lá trầu lớn (11 × 11): hình tim rõ ràng, gân giữa và gân bên sáng bậc 4-5, mép dưới tối bậc 1.
const BETEL_LARGE = [
  '..44...33..',
  '.4544.3432.',
  '45435453321',
  '44353534221',
  '34334542211',
  '.334353221.',
  '.233453211.',
  '..2334221..',
  '...22321...',
  '....221....',
  '.....1.....'
];

// Lá trầu vừa nghiêng (10 × 9): hai thùy tim ở trên-trái, mũi hướng xuống-phải.
const BETEL_MED = [
  '..44..33..',
  '.45443432.',
  '4435453221',
  '3433543211',
  '.33453221.',
  '..234321..',
  '...2321...',
  '....21....',
  '.....1....'
];

// Lá trầu nằm ngang dọc đố dưới (10 × 8): thùy tim ở trái, mũi vươn sang phải.
const BETEL_SIDE = [
  '..3443....',
  '.4543432..',
  '.44353432.',
  '..35554321',
  '.34343321.',
  '.3323221..',
  '..22211...',
  '...11.....'
];

// Lá trầu nhỏ (8 × 8): lá non đầu nhánh.
const BETEL_SMALL = [
  '.44..33.',
  '45434321',
  '34353221',
  '.345321.',
  '..3421..',
  '...221..',
  '....1...'
];

// ---- Một cặp ngói âm dương chuẩn Bắc Bộ: máng âm trũng + ống ngói dương tròn vòm + mũi ngói tròn ở mép dưới ----
// Bề rộng một nhịp = 12 px (5 px máng âm + 7 px ống ngói dương nổi cong).
function drawYinYangUnit(p, x0, yTop, h, ramp, opts = {}) {
  const {
    chipped = false,
    tilt = 0,
    panOnly = false,
    capOnly = false,
    maxIdx = 5,
    shadeShift = 0,
    capDrop = 0
  } = opts;
  const pick = idx => ramp[clamp(idx + shadeShift, 0, maxIdx)];

  // 1. Máng âm (ngói âm lõm ở bên trái: col 0..4), hơi lùi sâu hơn ống dương 1 px ở chân mái!
  if (!capOnly) {
    const panH = h - 1;
    for (let r = 0; r < panH; r++) {
      const y = yTop + r;
      const dx = Math.round((r / panH) * tilt);
      for (let c = 0; c < 5; c++) {
        const x = x0 + c + dx;
        if (chipped && r >= panH - 3 && c >= 3) continue;
        // Máng lõm: mép trái chịu bóng ống trước (0-1), đáy máng sẫm (1-2), mép phải bắt sáng nhẹ (2-3).
        let idx;
        if (r === panH - 1) idx = 0; // gờ dưới máng âm
        else if (c === 0) idx = 0;
        else if (c === 1) idx = r < 2 ? 2 : 1;
        else if (c === 2) idx = r < 2 ? 3 : 2;
        else if (c === 3) idx = r < 3 ? 3 : 2;
        else idx = 1; // sát chân ống dương bên phải (bóng hắt nhẹ)
        p.set(x, y, pick(idx));
      }
    }
  }
  if (panOnly) return;

  // 2. Ống ngói dương (lồi bán trụ, col 5..11 = 7 px), nhô cong xuống sâu hơn máng âm 2 px thành mũi ngói tròn!
  const capH = h + 1 + capDrop;
  for (let r = 0; r < capH; r++) {
    const y = yTop + r;
    const dx = Math.round((r / capH) * tilt);
    for (let c = 0; c < 7; c++) {
      const x = x0 + 5 + c + dx;
      // Viên sứt: giữ nguyên 60% thân trên ống ngói dương, mẻ vát sắc mất góc dưới-phải & nửa miệng ngói!
      const chipLine = (r - 5) * 1.1 + (c - 1) * 0.95;
      if (chipped && r >= 5 && chipLine >= 3.6) continue;
      // Mũi ngói tròn (hình bán nguyệt ở 3 hàng dưới cùng).
      if (r === capH - 1 && (c === 0 || c === 6)) continue;
      if (r === capH - 1 && (c === 1 || c === 5)) { p.set(x, y, pick(0)); continue; }

      let idx;
      if (chipped && r >= 5 && chipLine >= 2.2) {
        // Mép đất nung mới gãy lộ cạnh sáng sắc nét dọc vết mẻ!
        idx = c <= 3 ? 5 : 4;
      } else if (r >= capH - 3) {
        // Mặt miệng ống ngói tròn (mặt trước của viên ngói âm dương).
        const rimRow = r - (capH - 3); // 0 đỉnh vòm, 1 tâm miệng, 2 đáy vòm
        if (rimRow === 0) idx = c === 0 ? 1 : c <= 2 ? 5 : c <= 4 ? 4 : c === 5 ? 2 : 0;
        else if (rimRow === 1) idx = c === 0 ? 0 : c === 1 ? 4 : c === 2 ? 2 : c <= 4 ? 1 : 0;
        else idx = 0;
      } else {
        // Thân ống trụ tròn bắt nắng trên-trái: col 1-2 sáng bậc 5-4, col 3-4 bậc 3, col 5-6 sẫm bậc 1-0!
        if (c === 0) idx = r < 2 ? 2 : 1;
        else if (c === 1) idx = r <= 2 ? 5 : 4;
        else if (c === 2) idx = r === 0 ? 5 : r <= 3 ? 4 : 3;
        else if (c === 3) idx = r <= 1 ? 4 : 3;
        else if (c === 4) idx = r <= 1 ? 3 : 2;
        else if (c === 5) idx = 1;
        else idx = 0;
      }
      p.set(x, y, pick(idx));
    }
  }
}

// ============================================================================
// 1. LÀNG CŨ (lang_cu)
// ============================================================================

// Đường võng nhẹ của bờ nóc & hàng ngói cổng làng cũ: võng sâu nhất 3 px về phía viên ngói sứt (x ≈ 126),
// được dây song mây phải (x = 158) níu lên nhẹ 1 px rồi xệ xuống ở đầu sập bên phải.
function langCuSag(x) {
  if (x <= 22) return 0;
  if (x <= 126) {
    const t = (x - 22) / (126 - 22);
    return 3.0 * (t * t * (3 - 2 * t));
  }
  if (x <= 158) {
    const t = (x - 126) / (158 - 126);
    return 3.0 - 1.0 * (t * t * (3 - 2 * t));
  }
  return 2.0 + Math.min(2.0, (x - 158) * 0.22);
}

// Dây song mây vặn chạm hàng 0, ngồi lên bờ nóc có vòng buộc nhiều lượt và bóng đổ xuống bờ nóc + ngói.
function drawLangCuRattanHanger(p, hx, ridgeY, tilt = 1) {
  const rope = layer();

  // 1. Đoạn dây song mây vặn 2 tao dày (rộng 5 px: hx-2..hx+2) từ hàng 0 xuống tới mặt trên bờ nóc.
  const shaftBot = ridgeY - 1;
  for (let y = 0; y <= shaftBot; y++) {
    for (let dx = -2; dx <= 2; dx++) {
      const x = hx + dx;
      const phase = (((y + dx * tilt) % 4) + 4) % 4;
      let idx;
      if (phase === 0) idx = dx <= -1 ? 1 : 0; // khe vặn sâu giữa hai tao mây
      else if (phase === 1) idx = dx === -2 ? 4 : dx === -1 ? 5 : dx === 0 ? 4 : dx === 1 ? 2 : 1;
      else if (phase === 2) idx = dx === -2 ? 3 : dx === -1 ? 4 : dx === 0 ? 3 : dx === 1 ? 2 : 0;
      else idx = dx <= 0 ? 2 : 1;
      rope.set(x, y, TK[clamp(idx, 0, 5)]);
    }
  }

  // 2. Vòng buộc song mây dày ngồi vắt qua bờ nóc (rộng 9 px ôm bờ nóc, thắt gọn xuống khe máng âm).
  // Gồm 3 vòng dây mây quấn chặt quanh bờ nóc với rãnh thắt rõ khối và nút buộc gài gọn bên hông.
  for (let dy = -1; dy <= 7; dy++) {
    const y = ridgeY + dy;
    const hw = dy <= 3 ? 4 : dy <= 5 ? 3 : 2;
    for (let dx = -hw; dx <= hw; dx++) {
      const x = hx + dx;
      if (dy === -1 && Math.abs(dx) === 4) continue;
      if (dy === 7 && Math.abs(dx) === 2) continue;

      let idx;
      if (dy === 1 || dy === 4) {
        idx = dx <= -1 ? 1 : 0; // rãnh giữa các lượt dây quấn
      } else if (dy === 7) {
        idx = dx <= 0 ? 1 : 0;
      } else {
        const topBand = dy === -1 || dy === 0 || dy === 2;
        if (dx === -hw) idx = topBand ? 2 : 1;
        else if (dx <= -1) idx = topBand ? 5 : 4;
        else if (dx === 0) idx = topBand ? 4 : 3;
        else if (dx === 1) idx = topBand ? 3 : 2;
        else if (dx === 2) idx = topBand ? 2 : 1;
        else idx = 0;
      }
      rope.set(x, y, TK[clamp(idx, 0, 5)]);
    }
  }

  // Nút thắt tròn gọn ghẽ ép sát bên hông vòng buộc (không chĩa gai lơ lửng).
  const knotSide = hx < 104 ? -1 : 1;
  const kx = hx + knotSide * 4;
  rope.set(kx, ridgeY + 4, TK[knotSide < 0 ? 4 : 2]);
  rope.set(kx, ridgeY + 5, TK[knotSide < 0 ? 2 : 0]);
  rope.set(kx + knotSide, ridgeY + 4, TK[knotSide < 0 ? 3 : 1]);
  rope.set(kx + knotSide, ridgeY + 5, TK[0]);

  // 3. Bóng đổ từ dây song mây và vòng buộc hắt rõ xuống bờ nóc (VUA) và hàng ngói (NGOI) phía dưới-phải!
  const vuaSet = new Set(VUA);
  const ngoiSet = new Set(NGOI);
  const stoneSet = new Set(STONE);
  for (let y = 0; y < H; y++) {
    for (let x = 0; x < W; x++) {
      if (!rope.get(x, y)) continue;
      for (const [sdx, sdy] of [[1, 1], [2, 1], [3, 1], [1, 2], [2, 2], [1, 3]]) {
        const sx = x + sdx, sy = y + sdy;
        if (sx < 0 || sx >= W || sy < 0 || sy >= H || inFace(sx, sy)) continue;
        if (rope.get(sx, sy)) continue;
        const under = p.get(sx, sy);
        if (!under) continue;
        const deep = sdx <= 2 && sdy <= 2;
        if (vuaSet.has(under)) p.set(sx, sy, deep ? VUA[0] : VUA[1]);
        else if (ngoiSet.has(under)) p.set(sx, sy, deep ? NGOI[0] : NGOI[1]);
        else if (stoneSet.has(under)) p.set(sx, sy, STONE[0]);
        else if (under !== O) p.set(sx, sy, GT[0]);
      }
    }
  }

  // 4. Dán lớp dây song mây lên trên bờ nóc với viền tách lớp 1 px ở phần chồng lên nền.
  stampWithShadow(p, rope, 0, 0, null, true, true);
}

function drawLangCuA() {
  const p = layer();

  // --- A1. Thân ván cửa cũ gãy bậc thang bên phải (dáng sập không cân xứng) ---
  const plankRightEdge = y => {
    if (y < 28) return 182;
    if (y < 36) return 188 - ((y - 28) >> 2);
    if (y === 36) return 184;
    if (y < 45) return 196 - Math.abs(y - 40);
    if (y === 45) return 183;
    if (y < 54) return 186 - ((y - 46) >> 1);
    return 174 - Math.floor((y - 54) * 1.6);
  };

  // Vân gỗ ngang mảnh, tự nhiên cho mặt chữ (không lặp chu kỳ máy móc).
  const grainSegments = [
    [31, 34, 48], [31, 72, 90], [31, 122, 138], [31, 156, 170],
    [33, 52, 63], [33, 102, 114], [33, 142, 150],
    [39, 32, 44], [39, 66, 86], [39, 110, 128], [39, 148, 166],
    [42, 48, 60], [42, 94, 104], [42, 134, 144], [42, 168, 176],
    [48, 36, 54], [48, 80, 96], [48, 118, 136], [48, 154, 172],
    [51, 58, 70], [51, 104, 112], [51, 140, 150]
  ];
  const isGrain = (x, y) => grainSegments.some(([gy, a, b]) => y === gy && x >= a && x <= b);

  for (let y = 21; y <= 62; y++) {
    const rx = plankRightEdge(y);
    const lx = 26;
    for (let x = lx; x <= rx; x++) {
      if (inFace(x, y)) {
        // Mặt chữ yên tĩnh: đúng 3 bậc kề nhau của GO (0, 1, 2).
        let c = GO[1];
        if (y === 28) c = GO[0]; // bóng mái hắt đều xuống mép trên mặt chữ
        else if (y === 36 || y === 45) c = GO[0]; // hai rãnh ghép ván liền mạch
        else if (isGrain(x, y)) c = GO[2]; // sọc vân gỗ ngang mảnh, tự nhiên
        p.set(x, y, c);
      } else {
        let idx = 2;
        if (y <= 27) {
          // Bóng đổ dưới hàng ngói võng theo từng mũi ngói âm dương phía trên.
          const sagPx = Math.round(langCuSag(x));
          const tilePhase = ((x - 12) % 12 + 12) % 12;
          const deep = tilePhase >= 5 && tilePhase <= 11;
          const shadowBottom = 23 + sagPx + (deep ? 1 : 0);
          idx = y <= shadowBottom ? 0 : 1;
        } else if (y === 54) {
          idx = x < 116 ? 4 : 3;
        } else if (y === 55) {
          idx = x < 102 ? 5 : x < 148 ? 4 : 3;
        } else if (y >= 56 && y <= 59) {
          idx = y === 56 ? 3 : 2;
          if (y === 57 && ((x >= 44 && x <= 68) || (x >= 108 && x <= 134))) idx = 3;
        } else if (y === 60) {
          idx = 1;
        } else if (y >= 61) {
          idx = 0;
        } else {
          // Đầu ván gãy bên phải (x > 179): lộ thớ gỗ sáng chỗ mẻ.
          if (y === 36 || y === 45) idx = 0;
          else if (x >= rx - 1) idx = 4;
          else if (x === rx - 2) idx = 3;
          else idx = (y % 4 === 1 && x >= rx - 5) ? 3 : 2;
        }
        p.set(x, y, GO[clamp(idx, 0, 5)]);
      }
    }
  }

  // Lỗ mộng vuông vỡ lộ ở góc dưới phải (x = 153..159, y = 55..60) & vết nứt cổ giữa đố dưới.
  p.rect(154, 56, 4, 4, GT[0]);
  p.set(154, 56, GO[1]);
  p.set(153, 56, GO[5]); p.set(153, 57, GO[4]); p.set(153, 58, GO[3]);
  line(p, 92, 54, 90, 62, GT[0]);
  line(p, 93, 54, 91, 61, GO[5]);

  // --- A2. MỘT thanh đố đứng rõ khối bên trái (x = 16..25) + đầu mộng gỗ + chốt mộng sạch, không lẫn rác gỗ ---
  for (let y = 21; y <= 63; y++) {
    for (let x = 16; x <= 25; x++) {
      let idx = x === 16 ? 4 : x === 17 ? 5 : x <= 21 ? 3 : x <= 23 ? 2 : x === 24 ? 1 : 0;
      if (x === 19 && (y >= 36 && y <= 41)) idx = 2;
      if (x === 21 && (y >= 46 && y <= 50)) idx = 2;
      if (y <= 24) idx = Math.max(0, idx - 2);
      if (y === 62) idx = Math.max(0, idx - 1);
      if (y === 63) idx = Math.max(0, idx - 2);
      p.set(x, y, GO[clamp(idx, 0, 5)]);
    }
    // Khe hèm mộng sắc nét tách hẳn thanh đố đứng khỏi mảng ván ngang (tại x = 26, ngoài FACE!).
    p.set(26, y, y <= 27 ? O : GT[0]);
  }
  // Rãnh ghép đố ngang dưới vào đố đứng tại x = 25..26, y = 54..61.
  for (let y = 54; y <= 61; y++) p.set(25, y, GT[0]);

  // MỘT đầu mộng gỗ thò ra trái rõ ràng, hoàn toàn thoáng sạch (x = 8..15, y = 28..33) + chốt gỗ vuông trên thân đố!
  for (let y = 28; y <= 33; y++) {
    for (let x = 8; x <= 15; x++) {
      let idx = y === 28 ? 5 : y === 29 ? 4 : y <= 31 ? 3 : y === 32 ? 1 : 0;
      if (x === 8) idx = Math.max(0, idx - 1);
      if (x === 15 && y >= 29) idx = Math.max(0, idx - 1);
      p.set(x, y, GO[clamp(idx, 0, 5)]);
    }
  }
  p.set(15, 33, GT[0]);
  p.rect(19, 29, 4, 4, GT[0]);
  p.set(19, 29, GO[5]); p.set(20, 29, GO[4]); p.set(21, 29, GO[3]);
  p.set(19, 30, GO[4]); p.set(20, 30, GO[3]); p.set(21, 30, GO[2]);
  p.set(19, 31, GO[2]); p.set(20, 31, GO[1]); p.set(21, 31, GO[0]);

  // --- A3. Xà mái võng nhẹ theo mái & các thanh rui gãy lộ ra bên phải (chỗ mái cổng đã sập!) ---
  for (let x = 14; x <= 186; x++) {
    const sy = 17 + Math.round(langCuSag(x));
    for (let dy = 0; dy < 5; dy++) {
      if (!inFace(x, sy + dy)) p.set(x, sy + dy, GT[4 - dy]);
    }
  }
  // Lộ nhẹ thanh mè gỗ trầm sau góc sứt của viên ngói i = 9 (x = 127..132, y = 20..21) để thấy chiều sâu mái sập.
  p.rect(128, 20, 4, 1, GO[2]);
  p.rect(128, 21, 4, 1, GO[1]);
  // Ba đầu rui / mè gỗ gãy chĩa chúc nhẹ liền mạch từ dưới mái sập bên phải (x = 166..199, y = 14..26).
  for (let i = 0; i < 16; i++) {
    const rx = 166 + i, ry = 15 + Math.floor(i * 0.22);
    p.set(rx, ry, GO[4]); p.set(rx, ry + 1, GO[2]); p.set(rx, ry + 2, GO[0]);
  }
  for (let i = 0; i < 22; i++) {
    const rx = 176 + i, ry = 17 + Math.floor(i * 0.2);
    p.set(rx, ry, GO[4]); p.set(rx, ry + 1, GO[2]); p.set(rx, ry + 2, GO[0]);
  }
  for (let i = 0; i < 14; i++) {
    const rx = 175 + i, ry = 21 + Math.floor(i * 0.22);
    p.set(rx, ry, GO[3]); p.set(rx, ry + 1, GO[1]); p.set(rx, ry + 2, GO[0]);
  }

  // --- A4. Hàng ngói âm dương võng 1..3 px về phía viên sứt, từng viên so le 1 px & nghiêng nhẹ ---
  const roof = layer();
  // Mũi ngói rìa trái dưới đầu đao (chỉ ống dương gọn gàng tại x = 6..12).
  drawYinYangUnit(roof, 1, 10, 11, NGOI, { capOnly: true, tilt: -1, shadeShift: -1 });

  // 13 nhịp ngói từ x = 12 tới x = 167:
  // - i = 3 (x = 48..59): máng âm 48..52 trùng tâm dây song mây trái x = 50!
  // - i = 4 (x = 60..71): viên ngói THAY KHÁC MÀU (STONE cổ xám, hạ độ chói cho già dặn).
  // - i = 9 (x = 120..131): viên ngói SỨT mẻ sắc góc dưới-phải ngay đáy độ võng!
  // - i = 12 (x = 156..167): máng âm 156..160 trùng tâm dây song mây phải x = 158, ống dương xệ nghiêng vào chỗ sập!
  const tileStagger = [-1, 0, -1, 0, 1, 0, -1, 0, 1, 0, -1, 0, 1];
  const tileTilt    = [-1, 0,  0, 0, 0, 0,  1, 1, 1, 1, -1, 0, 2];
  const tileCapDrop = [ 0, 0,  1, 0, 0, 1,  0, 0, 0, 1,  0, 1, 0];
  const tileShade   = [ 0, 0, -1, 0, 0, 0,  0,-1, 0, 0,  0,-1, 0];

  for (let i = 0; i < 13; i++) {
    const tx = 12 + i * 12;
    const cx = tx + 6;
    const sagPx = Math.round(langCuSag(cx));
    const isReplaced = i === 4;
    const isChipped = i === 9;
    const yTop = 10 + sagPx + tileStagger[i];
    drawYinYangUnit(roof, tx, yTop, 11, isReplaced ? STONE : NGOI, {
      chipped: isChipped,
      tilt: tileTilt[i],
      maxIdx: isReplaced ? 4 : 5,
      shadeShift: isReplaced ? -1 : tileShade[i],
      capDrop: tileCapDrop[i]
    });
  }
  stampWithShadow(p, roof, 0, 2, GT[0], true, true);

  // --- A5. Bờ nóc vữa già (bậc 2, 3 làm chính, bậc 4 vài điểm bắt sáng, bậc 0, 1 chỗ nứt) võng theo mái + đầu đao trái ---
  const ridge = layer();
  const crackXs = new Set([38, 86, 124, 146]);
  const glintXs = new Set([25, 26, 27, 67, 68, 69, 102, 103, 141, 142]);
  // Kéo đầu bờ nóc gãy qua x = 167 (5 px bên phải vòng buộc x = 158) để lộ rõ mẩu bờ nóc vỡ & lõi gạch sau bóng dây!
  for (let x = 14; x <= 167; x++) {
    let ry = 8 + Math.round(langCuSag(x));
    if (x < 22) ry = 8 - Math.floor((22 - x) * 0.25);
    const chippedTop = (x >= 123 && x <= 126) || x === 86 || x >= 165;
    const startDy = chippedTop ? 1 : 0;
    const hR = x >= 166 ? 3 : 4;
    for (let dy = startDy; dy < hR; dy++) {
      let idx;
      if (crackXs.has(x) || (x === 125 && dy <= 2)) {
        idx = dy <= 1 ? 0 : 1; // vết nứt vữa tối bậc 0, 1
      } else if (x >= 164) {
        // Đầu bờ nóc gãy vỡ lộ vữa xám già & lõi gạch đỏ trầm bên trong!
        if (x === 166 && dy === 1) { ridge.set(x, ry + dy, GACH[3]); continue; }
        if (x === 166 && dy === 2) { ridge.set(x, ry + dy, GACH[2]); continue; }
        if (x === 167 && dy === 2) { ridge.set(x, ry + dy, GACH[1]); continue; }
        idx = dy === 0 ? 3 : dy === 1 ? 2 : dy === 2 ? 1 : 0;
      } else if (dy === 0) {
        idx = glintXs.has(x) ? 4 : (x % 9 === 0 ? 2 : 3);
      } else if (dy === 1) {
        idx = (x % 11 === 3 || x === 39 || x === 87 || x === 122) ? 2 : 3;
      } else if (dy === 2) {
        idx = (x % 7 === 0 || x === 37 || x === 127) ? 1 : 2;
      } else {
        idx = (x % 5 === 0) ? 0 : 1;
      }
      ridge.set(x, ry + dy, VUA[clamp(idx, 0, 5)]);
    }
  }

  // Đầu đao cong vừa phải kiểu cổng làng Bắc Bộ bên trái (cao nhất tại y = 2 -> viền tại y = 1, KHÔNG chạm hàng 0!).
  const daoRows = [
    '..43.........',
    '.4332........',
    '.3212........',
    '.221.........',
    '..3322.......',
    '...24332.....',
    '....1333222..',
    '.....02222222',
    '......0111111'
  ];
  putArt(ridge, 4, 2, daoRows, {
    '4': VUA[4], '3': VUA[3], '2': VUA[2], '1': VUA[1], '0': VUA[0]
  }, false, true);

  // Dán bờ nóc đè lên chân trên hàng ngói với bóng đổ 1 px xuống ngói (NGOI[0]).
  stampWithShadow(p, ridge, 0, 1, NGOI[0], true, true);

  // --- A6. Rêu bám từng mảng tự nhiên, không đều tăm tắp: hốc đầu đao, kẽ ngói đá, chỗ võng sứt & đố dưới ---
  const mossPatches = [
    // Mảng rêu lớn bám hốc cong gốc đầu đao & tràn xuống bờ nóc trái
    [12, 7, ['.43..', '4321.', '32210', '.21..']],
    // Mảng rêu nhỏ bám khe nứt x = 38
    [37, 9, ['.43', '321', '.1.']],
    // Mảng rêu kẽ bên trái & dưới phải viên ngói đá thay màu
    [57, 9, ['.433.', '43221', '3221.', '.21..']],
    [70, 15, ['43.', '321', '.21']],
    // Mảng rêu dày ẩm ở chỗ bờ nóc võng & nứt gần viên ngói sứt (không che vết mẻ sáng của viên sứt!)
    [112, 10, ['..433..', '.43221.', '322110.', '.211...']],
    // Rêu trong khe nứt đố dưới & sát lỗ mộng vỡ dưới phải
    [89, 57, ['.43.', '321.']],
    [146, 56, ['.433.', '3221.']]
  ];
  for (const [mx, my, rows] of mossPatches) {
    putArt(p, mx, my, rows, BETEL_PAL, false, true);
  }

  // --- A7. Hai dây song mây vặn chạm hàng 0, cân quanh cột 104 (x = 50 và x = 158), ngồi lên bờ nóc có vòng buộc & bóng đổ ---
  drawLangCuRattanHanger(p, 50, 8 + Math.round(langCuSag(50)), 1);
  drawLangCuRattanHanger(p, 158, 8 + Math.round(langCuSag(158)), -1);
  // Chút rêu bám đầu vỡ bờ nóc ngoài bóng dây song mây phải
  putArt(p, 165, 13, ['43.', '321'], BETEL_PAL, false, true);

  // --- A8. Dây trầu quấn vòng quanh thanh đố đứng (2 vòng vắt trước + luồn sau) + lá trầu nổi hẳn phía trước với bóng đổ ---
  // 8a. Các đoạn thân trầu ló ra khe mép sau (x = 25..26, ngoài FACE!) ở chỗ dây quấn vòng ra lưng đố đứng.
  p.set(25, 50, LA[0]); p.set(26, 50, LA[1]); p.set(26, 49, LA[0]);
  p.set(25, 37, LA[0]); p.set(26, 37, LA[1]); p.set(26, 36, LA[0]);

  // 8b. Hai vòng thân trầu vắt chéo PHÍA TRƯỚC thanh đố đứng (đều thấy rõ!) & cành bò dọc đố dưới.
  const vineFront = layer();
  // Gốc trầu uốn mềm gọn gàng ôm chân đố đứng (không thò que thẳng xuống quá đáy đố!)
  line(vineFront, 12, 63, 15, 58, LA[2], 0, true);
  line(vineFront, 11, 62, 14, 57, LA[4], 0, true);
  // Vòng quấn 1 (vắt chéo rõ trên mặt đố đứng từ trái (15,57) lên phải (25,51), ngay trên lá góc dưới!)
  line(vineFront, 15, 56, 25, 50, LA[4], 0, true);
  line(vineFront, 15, 57, 25, 51, LA[2], 0, true);
  line(vineFront, 16, 58, 25, 52, LA[0], 0, true);
  // Cành nhánh bò từ vòng quấn 1 dọc theo đố dưới sang lá ngang bên phải
  line(vineFront, 23, 55, 31, 59, LA[4], 0, true);
  line(vineFront, 23, 56, 31, 60, LA[2], 0, true);
  // Vòng quấn 2 (ló lại bên trái ở y=44 rồi vắt chéo trước đố đứng từ (15,44) lên (25,37))
  line(vineFront, 15, 43, 25, 36, LA[4], 0, true);
  line(vineFront, 15, 44, 25, 37, LA[2], 0, true);
  line(vineFront, 16, 45, 25, 38, LA[0], 0, true);
  // Đọt ngọn trầu ló trên đầu mộng (chừa trống hoàn toàn đầu mộng y=28..33!) rồi bò lên mép mái ngói
  line(vineFront, 15, 26, 20, 22, LA[4], 0, true);
  line(vineFront, 16, 26, 21, 22, LA[2], 0, true);
  stampWithShadow(p, vineFront, 1, 2, GT[0], true, true);

  // 8c. Năm lá trầu hình tim ở lớp tiền cảnh riêng, nổi hẳn phía trước với bóng đổ 2 px sắc nét lên thân gỗ!
  const leaves = layer();
  putArt(leaves, 6, 40, BETEL_LARGE, BETEL_PAL, false, true);   // lá lớn rủ bên trái, mép phải đổ bóng sắc lên đố đứng!
  putArt(leaves, 15, 56, BETEL_MED, BETEL_PAL, true, true);     // lá vừa nổi bật góc dưới đố đứng (chừa thấy rõ vòng quấn 1!)
  putArt(leaves, 29, 56, BETEL_SIDE, BETEL_PAL, false, true);   // lá nằm ngang vươn dọc thanh đố dưới (y >= 56, ngoài FACE!)
  putArt(leaves, 5, 55, BETEL_SMALL, BETEL_PAL, false, true);   // lá nhỏ rủ góc dưới cùng gọn gàng
  putArt(leaves, 16, 18, BETEL_SMALL, BETEL_PAL, false, true);  // lá non đậu trên mép mái ngói (chừa thoáng trên đầu mộng!)
  stampWithShadow(p, leaves, 2, 2, GT[0], true, true);

  return outline(p);
}

// Dáng B (PHÁC THẢO ĐỐI CHỨNG): Mảnh cổng còn trụ gạch rêu bên trái, mái ngói thẳng gãy đôi, nhánh trầu bên phải.
function drawLangCuB() {
  const p = layer();
  for (const hx of [54, 154]) {
    p.rect(hx - 1, 0, 3, 14, STONE[3]).rect(hx - 1, 0, 1, 14, STONE[5]).rect(hx + 1, 0, 1, 14, STONE[1]);
  }
  for (let y = 18; y <= 67; y++) {
    const lx = y < 24 ? 12 : (y > 60 ? 6 : 8);
    for (let x = lx; x <= 26; x++) {
      const mortar = (y % 5 === 0) || ((x + ((y / 5) | 0) * 5) % 9 === 0);
      p.set(x, y, mortar ? VUA[2] : GACH[x < 14 ? 4 : x < 21 ? 3 : 1]);
    }
  }
  for (let y = 24; y <= 58; y++) {
    for (let x = 27; x <= 186; x++) {
      p.set(x, y, inFace(x, y) ? GO[y === 38 ? 0 : 1] : GO[y < 28 ? 0 : y > 55 ? 0 : 2]);
    }
  }
  const roof = layer();
  for (let i = 0; i < 14; i++) {
    drawYinYangUnit(roof, 10 + i * 12, 11, 12, i === 8 ? STONE : NGOI, { chipped: i === 4 });
  }
  stampWithShadow(p, roof, 0, 2, GT[0], true, true);
  const vine = layer();
  line(vine, 185, 65, 192, 28, LA[2], 1, true);
  putArt(vine, 187, 41, BETEL_LARGE, BETEL_PAL, true, true);
  putArt(vine, 185, 29, BETEL_MED, BETEL_PAL, true, true);
  putArt(vine, 178, 55, BETEL_MED, BETEL_PAL, false, true);
  stampWithShadow(p, vine, -1, 2, GT[0], true, true);
  return outline(p);
}

// ============================================================================
// 2. BÃI SÔNG (bai_song)
// ============================================================================

// ---- Đồ dùng riêng cho Bãi sông (bai_song) ----

// Phao lưới hình trụ bầu dục nghiêng theo góc dây giềng (có cỡ to nhỏ khác nhau).
function drawNetFloat(p, cx, cy, rx, ry, angle, ramp, hasBand = true) {
  const fl = layer();
  const cosA = Math.cos(angle), sinA = Math.sin(angle);
  const pad = Math.ceil(Math.max(rx, ry)) + 2;
  for (let y = Math.floor(cy - pad); y <= Math.ceil(cy + pad); y++) {
    for (let x = Math.floor(cx - pad); x <= Math.ceil(cx + pad); x++) {
      if (x < 180 && y < 54) continue;
      const dx = x - cx, dy = y - cy;
      const lx = dx * cosA + dy * sinA;
      const ly = -dx * sinA + dy * cosA;
      const nx = lx / rx, ny = ly / ry;
      if (nx * nx + ny * ny > 1.0) continue;
      if (hasBand && Math.abs(lx) < 0.72) {
        fl.set(x, y, ny < -0.1 ? VUA[5] : ny < 0.35 ? VUA[4] : VUA[2]);
      } else {
        // Sáng từ trên-trái theo tọa độ thế giới (dx, dy).
        const light = -(dx * 0.45 + dy * 0.85) / Math.max(rx, ry);
        let idx;
        if (light > 0.35) idx = 5;
        else if (light > 0.05) idx = 4;
        else if (light > -0.3) idx = 3;
        else if (light > -0.6) idx = 2;
        else idx = 1;
        fl.set(x, y, ramp[idx]);
      }
    }
  }
  stampWithShadow(p, fl, 1, 1, GT[0], true, true);
}

// Vẽ lưới đánh cá vắt qua mép mạn lái phải (CHỈ ở x >= 180 hoặc y >= 54):
// vải lưới gom thành nếp mềm ôm nghiêng theo gờ mạn, rủ thành 3 múi mềm, mắt lưới thưa 4-5 px nhìn xuyên thấy gỗ & nền trong suốt,
// dây giềng võng nối phao to nhỏ hợp lý.
function drawBaiSongNet(p, hullTop, hullBot) {
  const inNetAllowed = (x, y) => (x >= 180 || y >= 54) && !inFace(x, y);

  // Ba múi rủ mềm:
  // Múi 1 (dưới bụng lái, nối êm từ đúng mép đáy lườn x=167, y=63): x = 167..182, võng xuống y = 67
  // Múi 2 (múi chính giữa dưới): x = 182..198, võng xuống y = 68
  // Múi 3 (múi ngoài bên phải rủ cong từ cạp mạn x=196 xuống x=203 rồi về nút (198, 57))
  const swag1Bot = x => {
    // Múi 1 bắt đầu tại (167, 63) ngay sát đáy lườn, võng xuống (175, 67), lên nút (182, 61).
    const t = clamp((x - 167) / 15, 0, 1);
    const chord = lerp(63.0, 61.0, t);
    const sag = 4.6 * Math.sin(t * Math.PI);
    return Math.round(chord + sag);
  };
  const swag2Bot = x => {
    const t = clamp((x - 182) / 16, 0, 1);
    const chord = lerp(61.0, 58.0, t);
    const sag = 8.4 * Math.sin(t * Math.PI);
    return Math.round(chord + sag);
  };
  const netBottomAt = x => {
    if (x < 167 || x > 203) return -1;
    if (x <= 182) return swag1Bot(x);
    if (x <= 198) return swag2Bot(x);
    const t = (x - 198) / 5;
    return Math.round(58 - 12 * t);
  };

  // Mép trái uốn chữ S mềm từ chỗ vắt trên mạn (x=184) rủ nghiêng sang trái về (181, 53) rồi mở ra Múi 1!
  const netLeftAt = y => {
    if (y < 54) {
      const t = clamp((y - 16) / 38, 0, 1);
      const curve = 184.5 - 3.5 * Math.pow(t, 0.85) + Math.sin(t * Math.PI * 1.4) * 1.0;
      return Math.max(181, Math.round(curve));
    }
    if (y <= 63) return Math.max(167, Math.round(181 - (y - 54) * 1.75));
    const t = clamp((y - 63) / 5, 0, 1);
    return Math.round(167 + 5 * t * t);
  };
  const netRightAt = y => {
    if (y < 14) return 196;
    if (y <= 46) {
      const t = (y - 14) / 32;
      return Math.round(196 + 7.0 * Math.sin(t * Math.PI * 0.88));
    }
    const t = clamp((y - 46) / 22, 0, 1);
    return Math.round(203 - 11 * t * t);
  };

  const inNetBody = (x, y) => {
    if (!inNetAllowed(x, y)) return false;
    let topY;
    if (x >= 182 && x <= 196) topY = hullTop(x) + 1;
    else if (x < 182) topY = Math.max(54, hullBot(x));
    else topY = hullTop(196) + 2 + Math.round((x - 196) * 1.3);
    if (y < topY) return false;
    const botY = netBottomAt(x);
    if (botY < 0 || y > botY) return false;
    const lx = netLeftAt(y), rx = netRightAt(y);
    return x >= lx && x <= rx;
  };

  // 1) Mắt lưới chéo thưa (bước 8 -> cách 4.5-5.6 px), uốn mềm theo độ võng từng múi!
  const P_STEP = 8;
  const meshCoord = (x, y) => {
    const sag = x < 182
      ? 2.2 * Math.sin(clamp((x - 167) / 15, 0, 1) * Math.PI)
      : 2.8 * Math.sin(clamp((x - 182) / 16, 0, 1) * Math.PI);
    // Phía trên gần gờ mạn hơi gom hướng tâm về chỗ vắt x=190.
    const pinch = y < 30 ? (190 - x) * 0.14 * (1 - (y - 14) / 16) : 0;
    const mx = Math.round(x + Math.sin((y - 20) * 0.11) * 1.0 + pinch);
    const my = Math.round(y - Math.max(0, sag) * 0.5);
    return [mx, my];
  };

  const netMesh = layer();
  for (let y = 15; y <= 68; y++) {
    for (let x = 167; x <= 203; x++) {
      if (!inNetBody(x, y)) continue;
      const [mx, my] = meshCoord(x, y);
      const step = x < 181 ? 6 : P_STEP;
      const d1 = (((mx + my) % step) + step) % step;
      const d2 = (((mx - my) % step) + step) % step;
      if (d1 === 0 || d2 === 0) {
        const isKnot = (d1 === 0 && d2 === 0);
        const c = isKnot ? VUA[4] : d1 === 0 ? VUA[3] : VUA[2];
        netMesh.set(x, y, c);
        if (inNetAllowed(x + 1, y + 1) && p.get(x + 1, y + 1)) {
          p.set(x + 1, y + 1, GT[0]);
        }
      }
    }
  }
  p.put(netMesh, 0, 0);

  // 2) Phần vải lưới gom thành nếp mềm ôm tự nhiên qua gờ cạp mạn thuyền (x = 182..197).
  // Bất đối xứng mềm mại (phồng ở giữa, vuốt mỏng hai mép, nếp gấp chạy chéo theo hướng vắt - không thành 3 viên thẳng đều!).
  const folds = layer();
  for (let x = 182; x <= 197; x++) {
    const ty = hullTop(x);
    const t = (x - 182) / 15; // 0 trái -> 1 phải
    const arch = Math.sin(t * Math.PI); // phồng tự nhiên ở giữa chỗ gom, vuốt gọn hai đầu!
    const topLift = arch > 0.35 ? 1 : 0;
    const dropLen = Math.round(1.5 + arch * 2.5);
    for (let y = ty - topLift; y <= ty + dropLen; y++) {
      if (!inNetAllowed(x, y)) continue;
      const dy = y - (ty - topLift);
      // Ba nếp gấp chéo nhẹ (vải lưới xếp lớp nghiêng khi vắt qua mạn cong).
      const foldPhase = (x - 182) + dy * 1.15;
      const isCrease = Math.abs(foldPhase - 5.2) < 0.85 || Math.abs(foldPhase - 10.8) < 0.85;
      let idx;
      if (isCrease) {
        idx = dy === 0 ? 1 : 0;
      } else if (dy === 0) {
        idx = (t > 0.15 && t < 0.72) ? 4 : 3;
      } else if (dy === 1) {
        idx = t < 0.65 ? 3 : 2;
      } else if (dy === 2) {
        idx = 2;
      } else {
        idx = 1;
      }
      folds.set(x, y, VUA[clamp(idx, 0, 4)]);
    }
  }
  stampWithShadow(p, folds, 0, 1, GT[0], true, true);

  // 3) Dây giềng mảnh ấm nối liền 3 múi võng và viền mép rủ mềm của tấm lưới.
  const hem = layer();
  // Mép rủ bên trái cong chữ S mềm từ chỗ vắt (184, hullTop+2) xuống nối thẳng vào nút phao (182, 60)!
  for (let y = hullTop(184) + 2; y <= 60; y++) {
    const lx = y <= 54 ? netLeftAt(y) : Math.round(lerp(181, 182, (y - 54) / 6));
    if (inNetAllowed(lx, y)) hem.set(lx, y, y <= 54 ? VUA[2] : VUA[3]);
  }
  // Dây giềng dưới nối Múi 1 (168..182, bắt đầu êm ngay sát đáy lườn cong) & Múi 2 (182..198).
  for (let x = 168; x <= 198; x++) {
    const by = netBottomAt(x);
    if (by < 0) continue;
    if (x < 181 && by < hullBot(x)) continue;
    if (inNetAllowed(x, by - 1) && (x >= 181 || by - 1 >= hullBot(x))) hem.set(x, by - 1, VUA[3]);
    if (inNetAllowed(x, by)) hem.set(x, by, VUA[1]);
  }
  // Dây giềng bên phải (Múi 3) cong từ (198, 58) lên (203, 46) về chỗ vắt (196, hullTop(196)+1).
  for (let y = hullTop(196) + 1; y <= 58; y++) {
    const rx = netRightAt(y);
    if (inNetAllowed(rx, y)) hem.set(rx, y, y < 38 ? VUA[3] : VUA[2]);
    if (y > 46 && inNetAllowed(rx - 1, y)) hem.set(rx - 1, y, VUA[1]);
  }
  stampWithShadow(p, hem, 1, 1, GT[0], false, true);

  // 4) Phao lưới xâu dọc theo dây giềng võng (cỡ to nhỏ hợp lý, xoay theo độ dốc dây).
  drawNetFloat(p, 174, 67, 2.5, 1.5, 0.04, NGOI, true);   // phao vừa ở đáy múi 1
  drawNetFloat(p, 182, 61, 1.9, 1.3, -0.30, TK, false);   // phao bấc gỗ nhỏ ở nút gom giữa hai múi
  drawNetFloat(p, 190, 68, 3.1, 1.8, 0.02, NGOI, true);   // phao lớn chính ở đáy múi 2
  drawNetFloat(p, 199, 56, 2.2, 1.4, -0.82, NGOI, true);  // phao vừa ở góc nối lên múi 3
  drawNetFloat(p, 202, 41, 1.8, 1.2, -1.42, TK, false);   // phao nhỏ trên dây biên phải
}

// Vẽ con ốc nhồi bám mạn mũi trái: vỏ hình giọt có đỉnh nhọn chếch trên-trái,
// 2-3 vòng xoắn rõ bằng nét cong, một vệt sáng bóng, miệng vỏ tối có vành và cái chân mềm bám gỗ.
function drawOcNhoi(p, ox, oy) {
  const snail = layer();
  // 'H': vệt sáng bóng (VUA[5]), '5'..'0': vỏ ốc nhồi nâu vàng (TK[5..0]), 'g': nét cong rãnh xoắn (GT[0]),
  // 'm': miệng vỏ tối (O), 'f'/'s'/'d'/'k': chân ốc mềm bám gỗ tông ấm dịu (VACH[3], VACH[2], VACH[1], VACH[0])
  const rows = [
    '.0..............', // 0: đỉnh chóp nhọn chếch trên-trái
    '.130............', // 1: vòng xoắn chóp nhỏ
    '..24g...........', // 2: bắt đầu nét cong vòng xoắn 1
    '..g0320.........', // 3: nét cong rãnh xoắn 1 + vòng thứ hai
    '..245420........', // 4: vòng xoắn thứ hai bắt sáng
    '..1343g20.......', // 5: bắt đầu nét cong vòng xoắn 2
    '.2g00g4310......', // 6: nét cong rãnh xoắn 2 tách rõ vòng thân lớn!
    '.24H543210......', // 7: vòng thân hình giọt phình tròn + vệt sáng bóng (H5)
    '.23H4332103.....', // 8: vệt sáng cong + vành miệng vỏ (3) bên phải
    '.12332210m2..f..', // 9: miệng vỏ tối (m) + râu trên mảnh nhô lên
    '..122110mmfs....', // 10: miệng vỏ (mm) + đầu ốc thò ra
    '...01100mffssdf.', // 11: chân ốc thò ra từ miệng vỏ + râu dưới vươn trước
    '...ddddffffssd..', // 12: đế chân mềm bám phẳng sát vào ván gỗ!
    '....kkdddddkk...'  // 13: bóng tiếp xúc chân ốc trên ván gỗ
  ];
  putArt(snail, ox, oy, rows, {
    'H': VUA[5],
    '5': TK[5], '4': TK[4], '3': TK[3], '2': TK[2], '1': TK[1], '0': TK[0],
    'g': GT[0],
    'm': O,
    'f': VACH[3], 's': VACH[2], 'd': VACH[1], 'k': VACH[0]
  }, false, true);
  stampWithShadow(p, snail, 1, 2, GT[0], true, true);
}

// Vẽ viền rong bám rũ thành cụm có chủ ý dọc đáy ngấm nước (bố cục nhịp tự nhiên, có viền nối mảnh).
function drawWaterMoss(p, hullBot) {
  const moss = layer();
  // 1) Viền rong ẩm mảnh bám liền dọc đáy lườn ngập nước (x = 26..158), dày mỏng tự nhiên theo cụm.
  for (let x = 26; x <= 158; x++) {
    const by = hullBot(x);
    if (inFace(x, by)) continue;
    // Viền mảnh liên tục (ngắt nhẹ vài nhịp tự nhiên) để các cụm rong hòa thành một dải sống động.
    const gap = (x >= 50 && x <= 55) || (x >= 91 && x <= 97) || (x >= 122 && x <= 126);
    if (gap) continue;
    moss.set(x, by, LA[0]);
    if ((x % 3) !== 0 && !inFace(x, by - 1)) moss.set(x, by - 1, LA[1]);
  }

  // 2) Bốn cụm rong rũ không đều nhau (to-nhỏ-nhỏ-vừa), tua thon hơi xuôi theo dòng nước sang phải.
  const clusters = [
    // [tâm x, bán kính đệm, danh sách tua [dx, len, lean]]
    [37, 4, [[-3, 3, 0.2], [1, 4, 0.4]]],
    [72, 7, [[-6, 3, 0.1], [-2, 6, 0.4], [2, 5, 0.6], [6, 3, 0.7]]],
    [113, 4, [[-2, 3, 0.3], [2, 4, 0.5]]],
    [141, 6, [[-4, 3, 0.2], [0, 5, 0.5], [4, 4, 0.6]]]
  ];

  for (const [cx, rad, strands] of clusters) {
    // Đệm rêu ẩm ôm sát lườn trên mỗi cụm tua (tông rêu nước trầm LA[0..2], chỉ điểm nhẹ LA[3] trên góc sáng).
    for (let dx = -rad; dx <= rad; dx++) {
      const x = cx + dx;
      const by = hullBot(x);
      const hPad = Math.max(0, Math.round(2.4 - (Math.abs(dx) / rad) * 2.1));
      for (let dy = -hPad; dy <= 0; dy++) {
        const y = by + dy;
        if (inFace(x, y)) continue;
        let idx;
        if (dy === -hPad && dx < 0 && hPad >= 2) idx = 3;
        else if (dy < 0) idx = dx <= 1 ? 2 : 1;
        else idx = 1;
        moss.set(x, y, LA[idx]);
      }
    }
    // Các tua rong rũ mềm thon dần xuống ngọn (giữ y <= 70).
    for (const [dx, len, lean] of strands) {
      const sx = cx + dx;
      const y0 = hullBot(sx);
      for (let i = 0; i < len; i++) {
        const y = Math.min(70, y0 + i);
        const x = Math.round(sx + lean * (i / Math.max(1, len - 1)));
        if (inFace(x, y)) continue;
        const tone = i === 0 ? 2 : i < len - 1 ? 1 : 0;
        moss.set(x, y, LA[tone]);
        if (i < len - 2) moss.set(x - 1, y, LA[i === 0 ? 2 : 1]);
      }
    }
  }

  stampWithShadow(p, moss, 1, 1, GT[0], false, true);
}

function drawBaiSongA() {
  const p = layer();

  // --- B0. Đường cong liền khối của mạn đò (chênh 15 px ở mũi trái, 12 px ở lái phải; đáy cong sâu như lưng thuyền) ---
  const hullTop = x => {
    const u = (x - 104) / 100;
    if (u < 0) return Math.round(24.2 - 15.2 * Math.pow(-u, 2.05));
    return Math.round(24.2 - 12.4 * Math.pow(u, 2.05));
  };
  const hullBot = x => {
    const u = (x - 104) / 100;
    const a = Math.abs(u);
    if (u < 0) return Math.round(67.0 - 10.0 * u * u - 44.0 * Math.pow(a, 9));
    return Math.round(67.0 - 9.5 * u * u - 38.5 * Math.pow(a, 9));
  };

  // Đường ghép ván chạy cong theo dáng thuyền, riêng trong mặt chữ (x 28..179) thì gần như ngang!
  const seamTop = x => {
    const u = (x - 104) / 100;
    const a = Math.abs(u);
    const bend = a > 0.2 ? Math.pow((a - 0.2) / 0.8, 2.0) : 0;
    return Math.round(28.0 - (u < 0 ? 11.5 : 10.0) * bend);
  };
  const seamMid = x => {
    const u = (x - 104) / 100;
    const a = Math.abs(u);
    const outer = a > 0.65 ? Math.pow((a - 0.65) / 0.35, 2.1) : 0;
    return Math.round(41.0 - 1.5 * u * u - (u < 0 ? 15.0 : 12.5) * outer);
  };
  const seamLow = x => {
    const u = (x - 104) / 100;
    const a = Math.abs(u);
    const outer = a > 0.68 ? Math.pow((a - 0.68) / 0.32, 2.1) : 0;
    return Math.round(52.5 - 1.6 * u * u - (u < 0 ? 19.0 : 15.0) * outer);
  };

  // Mép dải ngấm nước sẫm liền, gợn sóng đều tự nhiên (sâu nhất ở bụng thuyền, thu dần lên mũi và lái).
  const waterTop = x => {
    const u = (x - 104) / 100;
    const depth = Math.max(2.2, 8.2 - 7.4 * u * u);
    const wave = Math.sin(x * 0.24) * 1.05;
    return Math.round(hullBot(x) - depth + wave);
  };

  // --- B1. Hai sợi chão vặn thừng chạm hàng 0, cân đối quanh cột 104 (x = 48 và x = 160) ---
  drawTwistedRope(p, 48, 0, hullTop(48) + 2, TK, 1, true);
  drawTwistedRope(p, 160, 0, hullTop(160) + 2, TK, -1, true);

  // Vân gỗ ngang mảnh, không lặp chu kỳ máy móc cho mặt chữ mạn đò.
  const boatGrain = [
    [31, 35, 53], [31, 81, 101], [31, 130, 151],
    [35, 57, 72], [35, 108, 123], [35, 157, 173],
    [44, 33, 49], [44, 73, 91], [44, 118, 136], [44, 153, 169],
    [48, 52, 67], [48, 97, 113], [48, 140, 152]
  ];
  const isBoatGrain = (x, y) => boatGrain.some(([gy, a, b]) => y === gy && x >= a && x <= b);

  // --- B2. Thân mạn đò gỗ cong liền khối từ mũi trái (x=4) tới lái phải (x=203) ---
  for (let x = 4; x <= 203; x++) {
    const ty = hullTop(x);
    const by = hullBot(x);
    if (by < ty) continue;
    const s0 = seamTop(x);
    const s1 = seamMid(x);
    const s2 = seamLow(x);
    const wy = waterTop(x);

    for (let y = ty; y <= by; y++) {
      if (inFace(x, y)) {
        // Mặt chữ phẳng yên: CHỈ 3 bậc kề nhau của GT (1, 2, 3).
        let c = GT[2];
        if (y === 28 && y <= ty + 4) c = GT[1];      // bóng sát cạp mạn đoạn trũng giữa
        else if (y === s1 || y === s2) c = GT[1];    // đường ghép ván gần như ngang
        else if (isBoatGrain(x, y)) c = GT[3];       // vân gỗ ngang mảnh
        p.set(x, y, c);
        continue;
      }

      // 1) Cạp mạn thuyền trên (bắt sáng nắng trên-trái, chạy cong liền từ mũi tới lái).
      if (y <= ty + 3) {
        const d = y - ty;
        let idx = d === 0 ? 5 : d === 1 ? 4 : d === 2 ? 3 : 1;
        if (x > 164) idx = Math.max(1, idx - 1);
        if (x < 18 && d <= 1) idx = 5;
        p.set(x, y, GO[idx]);
      } else if (y === ty + 4) {
        p.set(x, y, GT[0]); // bóng sâu ngay dưới gờ cạp mạn
      } else if (y >= wy) {
        // 2) Dải ngấm nước sẫm liền, mép gợn sóng đều (không vệt xanh nước lẻ tẻ!).
        const dyW = y - wy;
        if (dyW === 0) p.set(x, y, GT[1]);       // mép ẩm chuyển tiếp sóng đều
        else if (dyW === 1) p.set(x, y, GO[0]);  // dải gỗ ngậm nước sẫm ấm
        else p.set(x, y, GT[0]);                 // lườn ngấm nước sâu nhất
      } else {
        // 3) Các tấm ván mạn cong: chuyển sắc mượt qua hai nấc (GT[4] -> GT[3] -> GT[2]) theo độ cong mũi/lái, KHÔNG nhảy bậc gắt!
        const bowInner = x < 16 - Math.max(0, y - 20) * 0.2;
        const bowMid = x < 24 - Math.max(0, y - 20) * 0.25;
        const sternSun = x > 192 && y < s1;
        let idx = 2; // đồng tông GT[2] với mặt chữ ở vùng chuyển tiếp!
        if (y === s0 || y === s1 || y === s2) {
          idx = (x < 22 || x > 185 || y < 27) ? 0 : 1;
        } else if (y === s0 + 1 && y < 27 && x < 165) {
          idx = 3;
        } else if ((y === s1 + 1 || y === s2 + 1) && (x < 21 || x > 186)) {
          idx = x < 16 ? 4 : 3;
        } else if (bowInner && y < s1) {
          idx = 4; // sống mũi cong đón nắng nhất
        } else if (bowMid) {
          idx = 3; // chuyển tiếp mượt sang thân thuyền
        } else if (sternSun) {
          idx = 3; // phần lái vểnh bắt chút nắng
        } else if (y < s0 && x < 54) {
          idx = 3; // tấm ván trên cùng phía mũi sáng nhẹ hơn
        }
        p.set(x, y, GT[clamp(idx, 0, 5)]);
      }
    }
  }

  // Mũi đò trái vút cong liền mạch (x = 2..8).
  for (let i = 0; i < 6; i++) {
    const px = 7 - i;
    const py = hullTop(Math.max(4, px)) - (i >= 4 ? 1 : 0);
    p.set(px, py, GO[5]);
    p.set(px, py + 1, GO[4]);
    if (i < 4) p.set(px, py + 2, GO[2]);
  }
  // Lái đò phải vểnh gọn sắc nét (x = 201..205), thò rõ dáng đuôi thuyền ra ngoài tấm lưới!
  const sternTop = hullTop(203);
  for (let i = 0; i < 4; i++) {
    const px = 202 + i;
    const py = sternTop - (i >= 2 ? 1 : 0);
    p.set(px, py, i <= 1 ? GO[5] : GO[4]);
    p.set(px, py + 1, i <= 2 ? GO[4] : GO[3]);
    if (i < 3) p.set(px, py + 2, GO[2]);
  }
  for (let y = sternTop + 2; y <= hullBot(203) - 2; y++) {
    p.set(203, y, y <= sternTop + 5 ? GO[3] : GO[2]);
  }

  // Đinh mộc đóng dọc cạp mạn thuyền cong.
  for (const rx of [19, 36, 70, 104, 138, 174, 199]) {
    const ry = hullTop(rx) + 2;
    p.set(rx, ry, GO[5]);
    p.set(rx + 1, ry + 1, GT[0]);
  }

  // --- B3. Hai nút thắt chão lớn quấn chắc quanh cạp mạn cong tại x = 48 và x = 160 ---
  for (const hx of [48, 160]) {
    const ky = hullTop(hx) + 1;
    drawRopeKnot(p, hx, ky, TK, hx < 104 ? -1 : 1);
  }

  // --- B4. Viền rong bám rũ thành cụm có chủ ý dọc đáy ngấm nước ---
  drawWaterMoss(p, hullBot);

  // --- B5. Lưới đánh cá vắt qua mép mạn lái phải (múi mềm, mắt thưa, dây giềng + phao) ---
  drawBaiSongNet(p, hullTop, hullBot);

  // --- B6. Con ốc nhồi bám mạn mũi trái ---
  drawOcNhoi(p, 10, 27);

  return outline(p);
}

// Dáng B (PHÁC THẢO ĐỐI CHỨNG): Mạn đò đối xứng hơn treo dưới mái chèo vắt ngang, lưới bên trái, ốc góc phải.
function drawBaiSongB() {
  const p = layer();
  drawTwistedRope(p, 52, 0, 17, TK, 1, true);
  drawTwistedRope(p, 156, 0, 17, TK, -1, true);
  for (let x = 32; x <= 194; x++) {
    p.rect(x, 14, 1, 4, GO[3]).set(x, 14, GO[5]).set(x, 17, GO[1]);
  }
  fillEllipse(p, 20, 16, 16, 5, (x, y, nx, ny) => GO[ny < -0.2 ? 5 : ny < 0.3 ? 3 : 1]);
  for (let x = 14; x <= 194; x++) {
    const edge = x < 28 ? Math.floor((28 - x) * 0.7) : x > 180 ? Math.floor((x - 180) * 0.7) : 0;
    const ty = 22 + Math.floor(edge * 0.25), by = 60 - edge;
    for (let y = ty; y <= by; y++) {
      if (inFace(x, y)) p.set(x, y, GT[y >= 50 ? 1 : 2]);
      else p.set(x, y, y <= ty + 2 ? GO[4] : y >= by - 4 ? GT[0] : GT[2]);
    }
  }
  const net = layer();
  for (let y = 24; y <= 65; y++) for (let x = 8; x <= 25; x++) if ((x + y) % 6 === 0 || (x - y + 42) % 6 === 0) net.set(x, y, VUA[3]);
  p.put(net, 0, 0);
  const sn = layer();
  fillEllipse(sn, 189, 44, 5, 4.5, (x, y, nx, ny) => DAT[ny < 0 ? 4 : 2]);
  stampWithShadow(p, sn, 1, 1, GT[0], true, true);
  return outline(p);
}

// ============================================================================
// 3. ĐỒI TRE (doi_tre)
// ============================================================================

function drawHorizontalBambooPole(obj, x0, x1, yTop, h, nodes, cutLeft = true, cutRight = true) {
  for (let x = x0; x <= x1; x++) {
    for (let dy = 0; dy < h; dy++) {
      const y = yTop + dy;
      if (cutLeft && x - x0 < dy * 0.85) continue;
      if (cutRight && x1 - x < (h - 1 - dy) * 0.85) continue;

      let idx = dy === 0 ? 4 : dy === 1 ? 5 : dy === 2 ? 4 : dy === 3 ? 3 : dy === 4 ? 2 : dy === 5 ? 1 : 0;

      // Mặt cắt vát chéo lộ lòng ống tre rỗng sáng ấm.
      if (cutLeft && x - x0 >= Math.floor(dy * 0.85) && x - x0 <= Math.floor(dy * 0.85) + 2 && dy >= 1 && dy <= h - 2) {
        obj.set(x, y, dy <= 2 ? TK[5] : dy <= 4 ? TK[3] : TK[1]);
        continue;
      }
      if (cutRight && x1 - x >= Math.floor((h - 1 - dy) * 0.85) && x1 - x <= Math.floor((h - 1 - dy) * 0.85) + 2 && dy >= 1 && dy <= h - 2) {
        obj.set(x, y, dy <= 2 ? TK[4] : dy <= 4 ? TK[2] : TK[0]);
        continue;
      }

      let isNode = false;
      for (const nx of nodes) {
        if (x === nx) { obj.set(x, y, dy <= 1 ? TRE[2] : TRE[0]); isNode = true; break; }
        if (x === nx - 1) { obj.set(x, y, TRE[clamp(idx + 1, 0, 5)]); isNode = true; break; }
        if (x === nx + 1) { obj.set(x, y, TRE[clamp(idx - 1, 0, 5)]); isNode = true; break; }
      }
      if (!isNode) obj.set(x, y, TRE[idx]);
    }
    for (const nx of nodes) {
      if (x === nx) {
        obj.set(x, yTop - 1, TRE[4]);
        obj.set(x, yTop + h, TRE[0]);
      }
    }
  }
}

function drawBambooLeaf(obj, x0, y0, len, angle, width = 1.7) {
  const cosA = Math.cos(angle), sinA = Math.sin(angle);
  const steps = Math.ceil(len * 3);
  for (let i = 0; i <= steps; i++) {
    const t = i / steps;
    const dist = t * len;
    const hw = Math.sin(Math.pow(t, 0.72) * Math.PI) * width;
    const cx = x0 + cosA * dist;
    const cy = y0 + sinA * dist + t * t * 2.2;
    for (let s = -Math.ceil(hw + 0.5); s <= Math.ceil(hw + 0.5); s++) {
      if (Math.abs(s) > hw + 0.25) continue;
      const px = Math.round(cx - sinA * s);
      const py = Math.round(cy + cosA * s);
      if (inFace(px, py)) continue;
      let idx;
      if (t > 0.78) idx = 4;
      else if (s < 0) idx = t < 0.45 ? 5 : 4;
      else if (Math.abs(s) < 0.5) idx = 3;
      else idx = 2;
      obj.set(px, py, LA[idx]);
    }
  }
}

function drawLatBinding(obj, cx, yTop, h, w = 8) {
  for (let dy = -1; dy <= h; dy++) {
    const y = yTop + dy;
    const t = dy / Math.max(1, h - 1);
    const d1 = Math.round(lerp(-w / 2, w / 2, t));
    const d2 = Math.round(lerp(w / 2, -w / 2, t));
    for (let ox = -1; ox <= 1; ox++) {
      obj.set(cx + d2 + ox, y, ox === -1 ? TK[4] : ox === 0 ? TK[3] : TK[1]);
    }
    for (let ox = -1; ox <= 1; ox++) {
      const idx = dy <= 1 ? 5 : ox === -1 ? 5 : ox === 0 ? 4 : 2;
      obj.set(cx + d1 + ox, y, TK[idx]);
    }
  }
  obj.set(cx + Math.floor(w / 2) + 1, yTop + 1, TK[4]);
  obj.set(cx + Math.floor(w / 2) + 2, yTop + 2, TK[2]);
}

function drawDoiTreA() {
  const p = layer();

  // --- C1. Hai ống tre đứng làm thanh treo cân quanh cột 104 (x = 49 và x = 159), chạm hàng 0 ---
  for (const hx of [49, 159]) {
    for (let y = 0; y <= 24; y++) {
      const isNode = y === 9;
      for (let dx = -2; dx <= 2; dx++) {
        let idx = dx === -2 ? 4 : dx === -1 ? 5 : dx === 0 ? 3 : dx === 1 ? 2 : 1;
        if (isNode) idx = dx <= 0 ? 2 : 0;
        else if (y === 8) idx = clamp(idx + 1, 0, 5);
        else if (y === 10) idx = clamp(idx - 1, 0, 5);
        p.set(hx + dx, y, TRE[idx]);
      }
      if (isNode) {
        p.set(hx - 3, y, TRE[3]);
        p.set(hx + 3, y, TRE[0]);
      }
    }
  }
  // Một chồi lá nhỏ nhú bên đốt ống treo trái (y = 6..13) phá nhẹ vẻ đối xứng cứng.
  const bud = layer();
  drawBambooLeaf(bud, 46, 9, 8, -2.55, 1.3);
  stampWithShadow(p, bud, 1, 1, TRE[0], true, true);

  // --- C2. Phên nan tre đan chéo có đầu nan thò thụt tự nhiên ở hai bên (không còn viền hộp chữ nhật!) ---
  // Mép trái/phải của từng nan tre ngang thò thụt dài ngắn rõ rệt (từ 14..23 bên trái, 182..196 bên phải).
  const slatLeft = [19, 15, 21, 17, 22, 16, 20, 18, 21];
  const slatRight = [189, 196, 185, 193, 187, 195, 184, 191, 186];

  for (let y = 24; y <= 57; y++) {
    const slatIdx = clamp(Math.floor((y - 24) / 4), 0, slatLeft.length - 1);
    const localY = (y - 24) % 4;
    const xL = slatLeft[slatIdx];
    const xR = slatRight[slatIdx];

    for (let x = xL; x <= xR; x++) {
      // Đan nong đôi (twill chéo êm): nan ngang dài 6 px đè qua nan dọc 2 px, dịch bậc 3 px mỗi hàng nan ->
      // nhìn rõ kết cấu phên nan tre đan chéo mà vẫn thật êm, phẳng ngang cho mặt chữ!
      const shift = slatIdx * 3;
      const phase = ((x + shift) % 8 + 8) % 8;
      const isHorizOver = phase < 5;

      if (inFace(x, y)) {
        // Mặt chữ: CHỈ bậc 0, 1, 2 của TK (bậc 1 và 2 là chính, bậc 0 chỉ là bóng ống tre ở y=28).
        let c;
        if (y === 28) c = TK[0];
        else if (isHorizOver) c = (localY <= 1) ? TK[2] : TK[1];
        else c = (phase === 5 && localY === 1) ? TK[2] : TK[1];
        p.set(x, y, c);
      } else {
        // Ngoài mặt chữ: chuyển tiếp mượt mà từ lòng phên sang các đầu nan thò ra hai bên!
        const nearOuterEdge = (x < 24 || x > 183);
        let idx;
        if (y <= 26) idx = 0; // bóng ống tre trên
        else if (y >= 55) idx = 0; // bóng ống tre dưới
        else if (nearOuterEdge) {
          // Đầu nan đan lộ ra ngoài bắt nắng sáng hơn, có khe sẫm giữa các nan ngang (localY === 3).
          if (localY === 3) idx = 0;
          else if (isHorizOver) idx = localY === 0 ? 4 : localY === 1 ? 3 : 2;
          else idx = phase === 5 ? 3 : 1;
          if (x === xL && localY < 3) idx = Math.min(5, idx + 1);
        } else {
          // Vùng chuyển tiếp sát x=24..27 và x=180..183: cùng sắc độ với lòng phên để KHÔNG bị vệt hộp!
          if (isHorizOver) idx = (localY <= 1) ? 2 : 1;
          else idx = (phase === 5 && localY === 1) ? 2 : 1;
        }
        p.set(x, y, TK[clamp(idx, 0, 5)]);
      }
    }
  }

  // --- C3. Hai ống tre tươi nằm ngang nẹp trên và dưới, LỆCH ĐẦU MẠNH (ống trên vươn trái, ống dưới vươn phải!) ---
  const poles = layer();
  // Ống trên: x = 3..189 (vươn xa sang trái, vát chéo sắc!), đốt ở 30, 72, 114, 156, 184.
  drawHorizontalBambooPole(poles, 3, 189, 19, 7, [30, 72, 114, 156, 184], true, false);
  // Ống dưới: x = 18..203 (vươn xa sang phải, vát chéo sắc!), đốt ở 48, 92, 134, 174.
  drawHorizontalBambooPole(poles, 18, 203, 55, 7, [48, 92, 134, 174], false, true);
  stampWithShadow(p, poles, 0, 2, TK[0], true, true);

  // --- C4. Bốn mối buộc lạt chéo ở hai trục treo x=49, 159 (rõ nét, không quá dày đặc) ---
  const ties = layer();
  drawLatBinding(ties, 49, 19, 7, 8);
  drawLatBinding(ties, 159, 19, 7, 8);
  drawLatBinding(ties, 49, 55, 7, 7);
  drawLatBinding(ties, 159, 55, 7, 7);
  stampWithShadow(p, ties, 1, 1, TRE[0], true, true);

  // --- C5. Nhánh lá tre xòe rộng mọc ra từ đầu phải ống tre trên (y >= 3 để viền KHÔNG chạm hàng 0!) ---
  const branch = layer();
  line(branch, 184, 20, 193, 12, TRE[3], 0, true);
  line(branch, 184, 21, 193, 13, TRE[1], 0, true);
  line(branch, 193, 12, 200, 8, TRE[4], 0, true);
  line(branch, 190, 16, 196, 25, TRE[2], 0, true);
  // Bảy lá tre thon dài nhọn mũi vươn thoáng, đỉnh lá giữ tại y >= 2!
  drawBambooLeaf(branch, 191, 13, 12, -1.02, 1.8);  // vươn lên cao (dừng ở y ~ 3)
  drawBambooLeaf(branch, 193, 11, 13, -0.32, 1.8);  // vươn sang phải-trên
  drawBambooLeaf(branch, 189, 13, 12, -2.38, 1.65); // xòe ngược chếch lên trái
  drawBambooLeaf(branch, 194, 15, 12, 0.22, 1.75);  // vươn ngang phải
  drawBambooLeaf(branch, 194, 19, 14, 0.68, 1.8);   // rủ dài chéo xuống phải
  drawBambooLeaf(branch, 191, 23, 13, 1.05, 1.65);  // rủ xuống sát biên phải
  drawBambooLeaf(branch, 185, 19, 11, -2.6, 1.5);   // lá thấp trên ống tre
  stampWithShadow(p, branch, 1, 2, TRE[0], true, true);

  // --- C6. Búp măng mập + một mầm măng nhỏ cạnh gốc ở góc dưới trái (x = 3..26, y = 32..70) ---
  const shoot = layer();
  // Mầm măng con nhỏ nấp bên trái gốc (x = 4..11, y = 51..69) tăng dáng cụm tự nhiên!
  for (let y = 51; y <= 69; y++) {
    const t = (y - 51) / 18;
    const hw = Math.pow(t, 0.8) * 4.2;
    for (let x = Math.round(7 - hw); x <= Math.round(7 + hw); x++) {
      if (t < 0.3) shoot.set(x, y, x < 7 ? TRE[5] : TRE[3]);
      else shoot.set(x, y, x < 6 ? TK[4] : x < 8 ? GO[3] : GO[1]);
    }
  }
  // Búp măng chính mập, bẹ măng chồng lớp rõ ràng, ngọn xanh non ló đỉnh!
  const sx = 16, yTip = 32, yBase = 69;
  for (let y = yTip; y <= yBase; y++) {
    const t = (y - yTip) / (yBase - yTip);
    const hw = Math.pow(t, 0.78) * 10.2;
    const xL = Math.round(sx - hw), xR = Math.round(sx + hw);
    for (let x = xL; x <= xR; x++) {
      if (inFace(x, y)) continue;
      const nx = (x - sx) / Math.max(1, hw);
      if (t < 0.28) {
        shoot.set(x, y, TRE[nx < -0.1 ? 5 : nx < 0.35 ? 4 : 3]);
      } else {
        const layer1 = y - (43 + Math.abs(x - sx) * 0.9);
        const layer2 = y - (51 + (x - sx) * 0.85);
        const layer3 = y - (59 - (x - sx) * 0.8);
        const isEdge = Math.abs(layer1) < 1.1 || (Math.abs(layer2) < 1.1 && x >= sx - 3) || (Math.abs(layer3) < 1.1 && x <= sx + 4);
        const isUnder = (layer1 >= 1.1 && layer1 < 2.2) || (layer2 >= 1.1 && layer2 < 2.2 && x >= sx - 3) || (layer3 >= 1.1 && layer3 < 2.2 && x <= sx + 4);
        if (isEdge) shoot.set(x, y, GT[0]);
        else if (isUnder) shoot.set(x, y, nx < 0 ? GO[2] : GT[1]);
        else {
          const stripe = (Math.round(nx * 6) % 2) === 0;
          let c = nx < -0.35 ? (stripe ? TK[5] : TK[4])
            : nx < 0.1 ? (stripe ? TK[4] : TK[3])
            : nx < 0.5 ? (stripe ? GO[3] : GO[2])
            : GO[1];
          if (y >= yBase - 2) c = GT[y === yBase ? 0 : 1];
          shoot.set(x, y, c);
        }
      }
    }
  }
  drawBambooLeaf(shoot, 13, 41, 7, -2.25, 1.3);
  drawBambooLeaf(shoot, 19, 44, 6, -0.55, 1.2);
  stampWithShadow(p, shoot, 2, 1, GT[0], true, true);

  return outline(p);
}

// Dáng B (PHÁC THẢO ĐỐI CHỨNG): Hai ống tre đứng kẹp hai bên khung lục giác, lá trên trái, măng dưới phải.
function drawDoiTreB() {
  const p = layer();
  for (const hx of [56, 152]) {
    p.rect(hx - 1, 0, 3, 21, TK[3]).rect(hx - 1, 0, 1, 21, TK[5]);
  }
  for (let y = 21; y <= 60; y++) {
    const cut = y < 26 ? (26 - y) : y > 55 ? (y - 55) : 0;
    for (let x = 22 + cut; x <= 186 - cut; x++) {
      const wv = ((Math.floor(x / 4) + Math.floor(y / 3)) % 2 === 0);
      p.set(x, y, inFace(x, y) ? TK[wv ? 2 : 1] : TK[wv ? 3 : 1]);
    }
  }
  const poles = layer();
  for (const bx of [19, 183]) {
    for (let y = 10; y <= 65; y++) {
      for (let dx = 0; dx < 6; dx++) {
        const node = y === 24 || y === 42 || y === 58;
        poles.set(bx + dx, y, TRE[node ? 0 : dx === 1 ? 5 : dx <= 2 ? 4 : dx <= 4 ? 2 : 1]);
      }
    }
  }
  stampWithShadow(p, poles, 1, 1, TK[0], true, true);
  const br = layer();
  drawBambooLeaf(br, 19, 14, 14, -2.5, 1.8);
  drawBambooLeaf(br, 21, 11, 13, -1.8, 1.7);
  drawBambooLeaf(br, 18, 18, 11, 2.7, 1.6);
  stampWithShadow(p, br, 1, 1, TRE[0], true, true);
  const sh = layer();
  for (let y = 40; y <= 68; y++) {
    const hw = ((y - 40) / 28) * 9;
    for (let x = Math.round(191 - hw); x <= Math.round(191 + hw); x++) {
      sh.set(x, y, y < 48 ? TRE[4] : GO[x < 191 ? 4 : 2]);
    }
  }
  stampWithShadow(p, sh, -1, 1, GT[0], true, true);
  return outline(p);
}

// ============================================================================
// 4. ĐỒNG BÊN KIA SÔNG (dong_ben_song)
// ============================================================================

// Vẽ một bông lúa chín cong trĩu nặng: chuỗi hạt thóc bầu (2×3 px) xếp xen kẽ rõ từng hạt, rãnh tối tách từng hạt!
function drawRicePanicle(obj, x0, y0, bendX, len, numGrains, layerTone = 'front') {
  // layerTone: 'back' (bông sau tối dịu), 'mid' (bông giữa ấm), 'front' (bông trước rực nắng)
  const pal = layerTone === 'front'
    ? { hi: THOC[5], mid: THOC[4], lo: THOC[2], gap: THOC[0] }
    : layerTone === 'mid'
      ? { hi: THOC[4], mid: THOC[3], lo: THOC[1], gap: THOC[0] }
      : { hi: THOC[3], mid: THOC[2], lo: THOC[1], gap: GO[0] };

  // Cuống bông uốn cong mềm ra ngoài rồi cụp xuống đầu bông.
  const pos = t => ({
    x: Math.round(x0 + bendX * Math.sin(t * Math.PI * 0.82)),
    y: Math.round(y0 + Math.pow(t, 1.12) * len)
  });

  // Lót rãnh bóng liên tục dọc lõi bông để giữa các hạt có chiều sâu, không lủng lỗ nền cỏ!
  for (let i = 0; i <= 24; i++) {
    const { x, y } = pos(i / 24);
    for (let ox = -1; ox <= 1; ox++) {
      if (!inFace(x + ox, y)) obj.set(x + ox, y, pal.gap);
    }
  }

  // Đặt từng hạt thóc bầu dục rõ nét xếp xương cá hai bên sống bông!
  for (let g = 0; g < numGrains; g++) {
    const t = (g + 0.35) / numGrains;
    const { x: gx, y: gy } = pos(t);
    const side = (g % 2 === 0) ? -1 : 1;
    // Hạt chính ở phía `side`: bầu 2×3 px (mũi trên sáng hi, thân mid, chân lo).
    const px = gx + side;
    const py = gy;
    if (!inFace(px, py)) obj.set(px, py, pal.hi);
    if (!inFace(px + side, py + 1)) obj.set(px + side, py + 1, pal.mid);
    if (!inFace(px, py + 1)) obj.set(px, py + 1, pal.mid);
    if (!inFace(px, py + 2)) obj.set(px, py + 2, pal.lo);
    // Hạt đối xứng bên kia cuống, lùi xuống 1 px cho nhịp xương cá thật!
    const qx = gx - side;
    if (!inFace(qx, py + 1)) obj.set(qx, py + 1, side > 0 ? pal.hi : pal.mid);
    if (!inFace(qx, py + 2)) obj.set(qx, py + 2, pal.lo);
  }
  // Hạt mũi bông lúa cuối cùng rũ xuống.
  const tip = pos(1.0);
  if (!inFace(tip.x, tip.y)) obj.set(tip.x, tip.y, pal.hi);
  if (!inFace(tip.x, tip.y + 1)) obj.set(tip.x, tip.y + 1, pal.mid);
  if (!inFace(tip.x, tip.y + 2)) obj.set(tip.x, tip.y + 2, pal.lo);
}

// Vẽ một lượm lúa chín trĩu bông: gốc rạ xòe trên nút buộc, cuống rơm bó chặt tỏa xuống,
// và 6 bông lúa chín nặng hạt xếp lớp đan xen rõ từng hạt trĩu sâu xuống!
function drawRiceSheaf(obj, cx, yTie, dir, fullness = 1.0) {
  // 1. Gốc rạ cắt bằng xòe gọn phía trên nút buộc.
  for (let i = -3; i <= 3; i++) {
    const xTop = cx + i * 2 + dir;
    line(obj, cx + Math.round(i * 0.5), yTie, xTop, yTie - 6, TRANH[i < 0 ? 4 : i <= 1 ? 3 : 2], 0, true);
    if (i <= 0 && !inFace(xTop, yTie - 6)) obj.set(xTop, yTie - 6, TRANH[5]);
  }

  // 2. Cổ bó rơm (yTie + 1 .. yTie + 15): từng cọng rơm vàng uốn xòe đều từ nút thắt, có rãnh tối tách cọng!
  const neckH = 15;
  for (let dy = 1; dy <= neckH; dy++) {
    const t = dy / neckH;
    const hw = 3.2 + t * 5.8 * fullness;
    const xL = Math.round(cx - hw), xR = Math.round(cx + hw);
    for (let x = xL; x <= xR; x++) {
      if (inFace(x, yTie + dy)) continue;
      // Chiếu sáng cong theo mặt trụ bó rơm + sọc cọng rơm tỏa hướng tâm từ nút buộc.
      const ang = (x - cx) / Math.max(1, hw);
      const stalkId = Math.round(ang * 5);
      const isGroove = Math.abs(ang * 5 - stalkId) > 0.36;
      let idx;
      if (isGroove) idx = ang > 0.2 ? 0 : 1;
      else if (ang < -0.35) idx = 5;
      else if (ang < 0.05) idx = 4;
      else if (ang < 0.45) idx = 3;
      else idx = 2;
      // Chuyển tối dần ở phần cuối cổ rơm để bông lúa xếp phía trước bật nổi rực rỡ!
      if (t > 0.72) idx = Math.max(0, idx - 1);
      obj.set(x, yTie + dy, TRANH[clamp(idx, 0, 5)]);
    }
  }

  // 3. Bảy bông lúa trĩu nặng xếp ba lớp (sau -> giữa -> giữa-trung tâm -> trước), thành bó lúa đầy đặn, không hở kẽ đôi!
  // Lớp sau (tạo độ dày sâu cho lượm lúa):
  drawRicePanicle(obj, cx - Math.round(5 * fullness), yTie + 12, -5.0 * fullness, Math.round(25 * fullness), 7, 'back');
  drawRicePanicle(obj, cx + Math.round(5 * fullness), yTie + 12, 5.0 * fullness, Math.round(26 * fullness), 7, 'back');
  drawRicePanicle(obj, cx, yTie + 12, dir * 1.2 * fullness, Math.round(31 * fullness), 8, 'back');
  // Lớp giữa (ôm sát bụng bó lúa):
  drawRicePanicle(obj, cx - Math.round(3 * fullness), yTie + 10, -4.2 * fullness, Math.round(29 * fullness), 8, 'mid');
  drawRicePanicle(obj, cx + Math.round(3 * fullness), yTie + 10, 4.2 * fullness, Math.round(30 * fullness), 8, 'mid');
  // Lớp trước (ba bông chính rực nắng, bông giữa rũ thấp nhất làm trục nặng hạt!):
  drawRicePanicle(obj, cx - Math.round(2 * fullness), yTie + 12, -2.5 * fullness, Math.round(32 * fullness), 8, 'front');
  drawRicePanicle(obj, cx + Math.round(2 * fullness), yTie + 12, 2.5 * fullness, Math.round(32 * fullness), 8, 'front');
  drawRicePanicle(obj, cx, yTie + 11, dir * 1.5 * fullness, Math.round(36 * fullness), 9, 'front');

  // 4. Dây rơm buộc chặt eo lượm lúa (có bề dày 3D và bóng đổ bên dưới).
  for (let dx = -4; dx <= 4; dx++) {
    const x = cx + dx;
    if (inFace(x, yTie)) continue;
    obj.set(x, yTie - 1, dx < 0 ? GO[5] : dx <= 1 ? GO[4] : GO[2]);
    obj.set(x, yTie, dx < 0 ? GO[3] : GO[1]);
    obj.set(x, yTie + 1, GO[0]);
  }
}

// Con cò trắng nhỏ thanh thoát: cổ cong chữ S rõ rệt, chỏm lông gáy mảnh, mỏ vàng dài nhọn,
// cánh xếp có bóng dịu và hai chân mảnh tách rời (cao 15 px đặt tại oy = 2 -> viền ngoài trên cùng ở y = 1!).
function drawWhiteEgret(obj, ox, oy, flipX = false) {
  const rows = [
    '.........WW.........', // 0: đỉnh đầu trắng
    '.......wWWebbbbb....', // 1: lông gáy, đầu nhỏ, mắt đen, mỏ vàng dài nhọn!
    '........WwBBB.......', // 2: cằm + mép dưới mỏ
    '.......WWw..........', // 3: cổ uốn lùi mạnh về sau (nét cong trên chữ S)
    '......WWg...........', // 4: đỉnh lưng cong chữ S về bên trái
    '.......WWw..........', // 5: cổ uốn vòng sang phải
    '........WWw.........', // 6: ức cong về trước
    '....wWWWWWWw........', // 7: lưng sáng nắng + ngực trắng
    '..wWWWWWWWww........', // 8: thân thuôn gọn
    '.wWWWWWwwgwg........', // 9: nếp cánh xếp
    'wWWwwgggggd.........', // 10: đuôi nhọn bên trái + bụng bóng dịu
    '..dggdddgd..........', // 11: gầm bụng
    '.....k....k.........', // 12: hai chân mảnh TÁCH RỜI nhau 4 px!
    '....k.....k.........', // 13: khớp gối gập duyên dáng
    '.....k...k..........'  // 14: cổ chân đậu gọn lên đòn xóc!
  ];
  putArt(obj, ox, oy, rows, {
    W: VUA[5], w: STONE[5], g: STONE[4], d: STONE[3],
    b: THOC[4], B: THOC[2], k: GO[1], e: O
  }, flipX, true);
}

function drawDongBenSongA() {
  const p = layer();

  // Đường cong đàn hồi của đòn xóc (hơi hạ xuống 1 px so với bản cũ để con cò ở trên có đủ khoảng thở dưới hàng 0!).
  const poleY = x => {
    const u = (x - 104) / 92;
    return Math.round(15 + 3.6 * u * u);
  };

  // --- D1. Hai dây treo cân đối quanh cột 104 (x = 62 và x = 146), chạm hàng 0 ---
  for (const hx of [62, 146]) {
    const py = poleY(hx);
    for (let y = 0; y <= py + 4; y++) {
      const twist = ((y + (hx < 104 ? 0 : 2)) % 3) === 0;
      p.set(hx - 1, y, twist ? TK[5] : TK[4]);
      p.set(hx, y, twist ? TK[3] : TK[2]);
      p.set(hx + 1, y, TK[0]);
    }
    for (let y = py + 3; y <= 24; y++) {
      p.set(hx - 1, y, TK[4]);
      p.set(hx, y, TK[2]);
    }
  }

  // --- D2. Chiếc mẹt tre nong dài (hình bầu dục bo tròn 2 đầu) + cạp mây 3D quấn mối mượt mà ---
  const cy = 41.5, ry = 19.5, flatHalf = 65;
  const metDist = (x, y) => {
    const dx = Math.max(0, Math.abs(x - 104) - flatHalf);
    const dy = y - cy;
    return Math.hypot(dx / 19.0, dy / ry);
  };

  for (let y = 21; y <= 62; y++) {
    for (let x = 19; x <= 189; x++) {
      const d = metDist(x, y);
      if (d > 1.0) continue;

      // Kết cấu nan mẹt nằm ngang mảnh, so le từng hàng 10 px (KHÔNG tạo sọc dọc gắt!).
      const rowShift = ((y >> 1) * 5) % 11;
      const inHorizStrip = (((x + rowShift) % 11) < 8);
      const isWeaveRow = (y % 2 === 0);

      if (inFace(x, y)) {
        // Mặt chữ thật phẳng, yên: chỉ 3 bậc kề nhau của TK (0, 1, 2; chủ yếu 1 và 2).
        let c;
        if (y === 28) c = TK[0]; // bóng dịu ngay dưới cạp mây trên
        else if (isWeaveRow) c = inHorizStrip ? TK[2] : TK[1];
        else c = TK[1];
        p.set(x, y, c);
        continue;
      }

      if (d >= 0.77) {
        // Vành cạp mây dày có khối tròn 3D và mối lạt quấn chéo (dùng GO[1]/TK[0] thay vì vạch đen gắt!).
        const rimPos = (d - 0.77) / 0.23;
        const wrapPhase = (((Math.round(x + (y - cy) * 0.75)) % 9) + 9) % 9;
        if (wrapPhase === 0) {
          p.set(x, y, y < cy ? GO[1] : GT[0]);
        } else if (wrapPhase === 1) {
          p.set(x, y, y < cy ? TK[5] : TK[3]);
        } else {
          let idx;
          if (y < cy) {
            idx = rimPos < 0.22 ? 2 : rimPos < 0.62 ? 5 : rimPos < 0.85 ? 4 : 3;
          } else {
            idx = rimPos < 0.24 ? 4 : rimPos < 0.55 ? 3 : rimPos < 0.82 ? 1 : 0;
          }
          if (x > 165 && y >= cy && idx > 0) idx -= 1;
          p.set(x, y, TK[clamp(idx, 0, 5)]);
        }
      } else {
        // Lòng mẹt ngay sát vành cạp mây: chuyển tiếp êm mượt vào bóng hõm của lòng mẹt!
        if (y <= 27 || (d > 0.68 && y < cy)) p.set(x, y, TK[0]);
        else if (isWeaveRow) p.set(x, y, inHorizStrip ? TK[2] : TK[1]);
        else p.set(x, y, TK[1]);
      }
    }
  }
  // Nút quang gánh bám vành cạp mây trên tại x = 62 và x = 146.
  for (const hx of [62, 146]) {
    p.rect(hx - 2, 22, 5, 4, TK[3]);
    p.rect(hx - 2, 22, 5, 1, TK[5]);
    p.rect(hx - 2, 25, 5, 1, TK[0]);
    p.set(hx - 3, 23, O); p.set(hx + 3, 23, O);
  }

  // --- D3. Đòn xóc gánh nằm ngang vồng cong tự nhiên (x = 8..200) ---
  const pole = layer();
  for (let x = 8; x <= 200; x++) {
    const py = poleY(x);
    const distEnd = Math.min(x - 8, 200 - x);
    const thick = distEnd < 4 ? 2 : distEnd < 10 ? 3 : 4;
    const yOff = Math.floor((4 - thick) / 2);
    for (let dy = 0; dy < thick; dy++) {
      const y = py + yOff + dy;
      let idx = dy === 0 ? 5 : dy === 1 ? 4 : dy === 2 ? 2 : 0;
      if (x === 19 || x === 189) idx = Math.max(0, idx - 2);
      pole.set(x, y, GO[idx]);
    }
  }
  for (const hx of [62, 146]) {
    const py = poleY(hx);
    for (let dy = -1; dy <= 4; dy++) {
      pole.set(hx - 1, py + dy, dy <= 1 ? TK[5] : TK[3]);
      pole.set(hx, py + dy, dy <= 1 ? TK[4] : TK[2]);
      pole.set(hx + 1, py + dy, TK[1]);
    }
  }
  stampWithShadow(p, pole, 0, 2, GT[0], true, true);

  // --- D4. Hai lượm lúa chín trĩu bông từng hạt treo hai đầu đòn (trái x=15, phải x=193) ---
  const sheafL = layer();
  drawRiceSheaf(sheafL, 15, 23, -1, 0.94);
  stampWithShadow(p, sheafL, 2, 1, GT[0], true, true);

  const sheafR = layer();
  drawRiceSheaf(sheafR, 193, 22, 1, 1.04);
  stampWithShadow(p, sheafR, -1, 2, GT[0], true, true);

  // --- D5. Con cò trắng nhỏ cổ cong chữ S đậu đầu đòn trái (y = 2..16, viền trên tại y = 1, KHÔNG chạm hàng 0!) ---
  const egret = layer();
  drawWhiteEgret(egret, 27, 2, false);
  // Ghép con cò với viền ngoài 1 px gọn gàng (chân mảnh vẫn tách rõ 2 ống chân!).
  stampWithShadow(p, egret, 1, 1, GO[0], true, true);

  return outline(p);
}

// Dáng B (PHÁC THẢO ĐỐI CHỨNG): Đòn xóc thẳng, mẹt nông vát góc lớn, cò đậu đầu đòn phải quay trái.
function drawDongBenSongB() {
  const p = layer();
  for (const hx of [58, 150]) {
    p.rect(hx - 1, 0, 3, 22, TK[3]).rect(hx - 1, 0, 1, 22, TK[5]);
  }
  for (let y = 23; y <= 59; y++) {
    const cut = y < 29 ? Math.round((29 - y) * 1.4) : y > 53 ? Math.round((y - 53) * 1.4) : 0;
    for (let x = 22 + cut; x <= 186 - cut; x++) {
      const rim = y <= 26 || y >= 56 || x <= 25 + cut || x >= 183 - cut;
      p.set(x, y, inFace(x, y) ? TK[(x + y) % 2 === 0 ? 2 : 1] : rim ? TK[y < 41 ? 4 : 1] : TK[1]);
    }
  }
  const pole = layer();
  pole.rect(8, 16, 192, 4, GO[3]).rect(8, 16, 192, 1, GO[5]).rect(8, 19, 192, 1, GO[0]);
  stampWithShadow(p, pole, 0, 2, GT[0], true, true);
  const sl = layer(); drawRiceSheaf(sl, 16, 21, -1, 0.9); stampWithShadow(p, sl, 1, 1, GT[0], true, true);
  const sr = layer(); drawRiceSheaf(sr, 192, 21, 1, 0.9); stampWithShadow(p, sr, -1, 1, GT[0], true, true);
  const eg = layer(); drawWhiteEgret(eg, 161, 2, true); stampWithShadow(p, eg, -1, 1, GO[0], true, true);
  return outline(p);
}

// ============================================================================
// XUẤT BẢN PHÁC 4× CẠNH NHAU & TỆP CHÍNH 208 × 72
// ============================================================================

function makeSketchSheet(picA, picB) {
  const scale = 4;
  const pad = 16;
  const sw = W * scale, sh = H * scale;
  const silScale = 2;
  const silH = H * silScale;
  const out = new P(sw * 2 + pad * 3, sh + silH + pad * 3);
  out.rect(0, 0, out.w, out.h, CO[3]);
  out.rect(sw + pad + Math.floor(pad / 2) - 1, pad, 2, sh + silH + pad, CO[1]);

  out.put(picA.scale(scale), pad, pad);
  out.put(picB.scale(scale), sw + pad * 2, pad);

  const toSil = src => {
    const s = new P(src.w, src.h);
    for (let y = 0; y < src.h; y++)
      for (let x = 0; x < src.w; x++)
        if (src.get(x, y)) s.set(x, y, O);
    return s;
  };
  const silOffset = Math.floor((sw - W * silScale) / 2);
  out.put(toSil(picA).scale(silScale), pad + silOffset, sh + pad * 2);
  out.put(toSil(picB).scale(silScale), sw + pad * 2 + silOffset, sh + pad * 2);
  return out;
}

const REGIONS = {
  lang_cu: { final: drawLangCuA, alt: drawLangCuB },
  bai_song: { final: drawBaiSongA, alt: drawBaiSongB },
  doi_tre: { final: drawDoiTreA, alt: drawDoiTreB },
  dong_ben_song: { final: drawDongBenSongA, alt: drawDongBenSongB }
};

function main() {
  const args = process.argv.slice(2);
  const targets = args.length ? args : Object.keys(REGIONS);
  for (const name of targets) {
    if (!REGIONS[name]) {
      console.error(`Không có vùng "${name}". Các vùng hợp lệ: ${Object.keys(REGIONS).join(', ')}`);
      process.exit(1);
    }
  }
  fs.mkdirSync(ART_DIR, { recursive: true });
  fs.mkdirSync(SKETCH_DIR, { recursive: true });

  for (const name of targets) {
    const picA = REGIONS[name].final();
    const picB = REGIONS[name].alt();
    const outArt = path.join(ART_DIR, `bien_ten.${name}.png`);
    const outSketch = path.join(SKETCH_DIR, `${name}.png`);
    picA.save(outArt);
    makeSketchSheet(picA, picB).save(outSketch);
    console.log(`Đã ghi: ${path.relative(process.cwd(), outArt)} và ${path.relative(process.cwd(), outSketch)}`);
  }
}

if (require.main === module) main();
module.exports = { REGIONS, FACE, W, H };
