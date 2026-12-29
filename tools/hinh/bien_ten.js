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

// Nút thắt chão dày có khối 3D và đầu dây tưa.
function drawRopeKnot(p, cx, cy, ramp, tailDir = 1) {
  const k = layer();
  for (let i = 0; i < 6; i++) {
    const tx = cx + tailDir * (4 + i);
    const ty = cy + 2 + Math.floor(i * 0.4);
    k.set(tx, ty - 1, ramp[i < 3 ? 3 : 2]);
    k.set(tx, ty, ramp[i < 4 ? 2 : 1]);
    if (i >= 4) k.set(tx, ty + 1, ramp[1]);
  }
  fillEllipse(k, cx, cy, 4.4, 3.8, (x, y, nx, ny) => {
    const d = (x - cx) + (y - cy) * 0.9;
    const band = (((Math.round(d) % 3) + 3) % 3);
    if (band === 0 && ny > -0.3) return ramp[0];
    if (nx < -0.15 && ny < 0.05) return ramp[5];
    if (ny < 0.15 && nx < 0.35) return ramp[4];
    if (ny < 0.55) return ramp[3];
    if (ny < 0.8) return ramp[1];
    return ramp[0];
  });
  k.set(cx - 2, cy - 2, ramp[5]);
  k.set(cx - 1, cy - 2, ramp[5]);
  k.set(cx + 1, cy - 1, ramp[4]);
  k.set(cx, cy + 1, ramp[0]);
  stampWithShadow(p, k, 1, 2, GT[0], true, true);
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
  const { chipped = false, tilt = 0, panOnly = false } = opts;
  // 1. Máng âm (ngói âm lõm ở bên trái: col 0..4), hơi lùi sâu hơn ống dương 1 px ở chân mái!
  const panH = h - 1;
  for (let r = 0; r < panH; r++) {
    const y = yTop + r;
    const dx = Math.round((r / panH) * tilt);
    for (let c = 0; c < 5; c++) {
      const x = x0 + c + dx;
      if (chipped && r >= Math.floor(panH * 0.45) && c >= 2) continue;
      // Máng lõm: mép trái chịu bóng ống trước (0-1), đáy máng sẫm (1-2), mép phải bắt sáng nhẹ (2-3).
      let idx;
      if (r === panH - 1) idx = 0; // gờ dưới máng âm
      else if (c === 0) idx = 0;
      else if (c === 1) idx = r < 2 ? 2 : 1;
      else if (c === 2) idx = r < 2 ? 3 : 2;
      else if (c === 3) idx = r < 3 ? 3 : 2;
      else idx = 1; // sát chân ống dương bên phải (bóng hắt nhẹ)
      p.set(x, y, ramp[clamp(idx, 0, 5)]);
    }
  }
  if (panOnly) return;

  // 2. Ống ngói dương (lồi bán trụ, col 5..11 = 7 px), nhô cong xuống sâu hơn máng âm 2 px thành mũi ngói tròn!
  const capH = h + 1;
  for (let r = 0; r < capH; r++) {
    const y = yTop + r;
    const dx = Math.round((r / capH) * tilt);
    for (let c = 0; c < 7; c++) {
      const x = x0 + 5 + c + dx;
      // Viên sứt: mẻ mất nửa dưới-phải ống ngói dương theo đường gãy chéo sắc!
      if (chipped && r >= 4 && c >= 2 && (r - 4) + (c - 2) >= 2) continue;
      // Mũi ngói tròn (hình bán nguyệt ở 3 hàng dưới cùng).
      if (r === capH - 1 && (c === 0 || c === 6)) continue;
      if (r === capH - 1 && (c === 1 || c === 5)) { p.set(x, y, ramp[0]); continue; }

      let idx;
      if (r >= capH - 3) {
        // Mặt miệng ống ngói tròn (mặt trước của viên ngói âm dương).
        const rimRow = r - (capH - 3); // 0 đỉnh vòm, 1 tâm miệng, 2 đáy vòm
        if (rimRow === 0) idx = c === 0 ? 1 : c <= 2 ? 5 : c <= 4 ? 4 : c === 5 ? 2 : 0;
        else if (rimRow === 1) idx = c === 0 ? 0 : c === 1 ? 4 : c === 2 ? 2 : c <= 4 ? 1 : 0;
        else idx = c >= 2 && c <= 4 ? 0 : 0;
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
      p.set(x, y, ramp[clamp(idx, 0, 5)]);
    }
  }
  // Cạnh đất nung gãy sáng ở chỗ viên ngói sứt!
  if (chipped) {
    p.set(x0 + 6, yTop + 5, ramp[5]);
    p.set(x0 + 6, yTop + 6, ramp[4]);
    p.set(x0 + 5, yTop + 7, ramp[5]);
    p.set(x0 + 5, yTop + 8, ramp[4]);
  }
}

// ============================================================================
// 1. LÀNG CŨ (lang_cu)
// ============================================================================

function drawLangCuA() {
  const p = layer();

  // --- A1. Hai thanh ngõng gỗ treo cổng cân quanh cột 104 (x = 50 và x = 158), chạm hàng 0 ---
  for (const hx of [50, 158]) {
    for (let y = 0; y <= 11; y++) {
      p.set(hx - 2, y, O);
      p.set(hx - 1, y, GT[4]);
      p.set(hx, y, GT[3]);
      p.set(hx + 1, y, GT[1]);
      p.set(hx + 2, y, O);
    }
    p.rect(hx - 3, 4, 7, 1, GT[5]);
    p.rect(hx - 3, 5, 7, 1, GT[2]);
    p.set(hx - 3, 6, GT[0]); p.set(hx + 3, 6, GT[0]);
  }

  // --- A2. Thân ván cửa cũ gãy bậc thang bên phải (dáng sập không cân xứng) ---
  const plankRightEdge = y => {
    if (y < 28) return 182;
    if (y < 36) return 188 - ((y - 28) >> 2);
    if (y === 36) return 184;
    if (y < 45) return 196 - Math.abs(y - 40);
    if (y === 45) return 183;
    if (y < 54) return 186 - ((y - 46) >> 1);
    return 174 - Math.floor((y - 54) * 1.6);
  };

  // Vẽ ván gỗ: vân gỗ ngang tự nhiên, không lặp chu kỳ máy móc.
  const grainSegments = [
    [31, 34, 48], [31, 72, 90], [31, 122, 138], [31, 156, 170],
    [33, 52, 63], [33, 102, 114], [33, 142, 150],
    [39, 32, 44], [39, 66, 86], [39, 110, 128], [39, 148, 166],
    [42, 48, 60], [42, 94, 104], [42, 134, 144], [42, 168, 176],
    [48, 36, 54], [48, 80, 96], [48, 118, 136], [48, 154, 172],
    [51, 58, 70], [51, 104, 112], [51, 140, 150]
  ];
  const isGrain = (x, y) => grainSegments.some(([gy, a, b]) => y === gy && x >= a && x <= b);

  for (let y = 23; y <= 62; y++) {
    const rx = plankRightEdge(y);
    const lx = y >= 55 ? 20 : 22;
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
        if (y <= 26) {
          // Bóng đổ lượn sóng theo từng mũi ngói âm dương phía trên!
          const tilePhase = ((x - 16) % 12 + 12) % 12;
          const deep = tilePhase >= 5 && tilePhase <= 10;
          idx = (y <= 25 || (y === 26 && deep)) ? 0 : 1;
        } else if (y === 27) {
          idx = 1;
        } else if (y === 54) {
          idx = x < 160 ? 4 : 3;
        } else if (y === 55) {
          idx = x < 150 ? 5 : 4;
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

  // --- A3. Đố dọc mộng gỗ bên trái + đầu mộng nhô ra + chốt gỗ vuông + rãnh nứt đố dưới ---
  for (let y = 21; y <= 64; y++) {
    for (let x = 16; x <= 26; x++) {
      let idx = x === 16 ? 4 : x === 17 ? 5 : x <= 21 ? 3 : x <= 24 ? 2 : x === 25 ? 1 : 0;
      if (y <= 25) idx = Math.max(0, idx - 2);
      if (y >= 62) idx = Math.max(0, idx - 2);
      p.set(x, y, GO[clamp(idx, 0, 5)]);
    }
  }
  // Hai đầu mộng gỗ thò ra trái (rõ khối 3D, không bị lá che mất đầu trên!).
  for (const ty of [27, 56]) {
    for (let y = ty; y <= ty + 5; y++) {
      for (let x = 9; x <= 15; x++) {
        let idx = y === ty ? 5 : y === ty + 1 ? 4 : y <= ty + 3 ? 3 : y === ty + 4 ? 1 : 0;
        if (x === 9) idx = Math.max(0, idx - 1);
        p.set(x, y, GO[clamp(idx, 0, 5)]);
      }
    }
    p.rect(19, ty + 1, 3, 3, GT[0]);
    p.set(19, ty + 1, GO[5]); p.set(20, ty + 1, GO[4]);
    p.set(19, ty + 2, GO[3]); p.set(20, ty + 2, GO[2]);
  }
  // Lỗ mộng vuông vỡ lộ ở góc dưới phải (x = 153..159, y = 55..60).
  p.rect(154, 56, 4, 4, GT[0]);
  p.set(154, 56, GO[1]);
  p.set(153, 56, GO[5]); p.set(153, 57, GO[4]); p.set(153, 58, GO[3]);
  // Vết nứt cổ ở giữa đố dưới.
  line(p, 92, 54, 90, 62, GT[0]);
  line(p, 93, 54, 91, 61, GO[5]);

  // --- A4. Xà mái và các thanh rui gãy lộ ra bên phải (chỗ mái cổng đã sập mất 2 viên ngói!) ---
  for (let x = 16; x <= 186; x++) {
    for (let dy = 0; dy < 5; dy++) {
      p.set(x, 18 + dy, GT[4 - dy]);
    }
  }
  // Ba đầu rui / mè gỗ gãy chĩa lệch ở bên phải (x = 166..199, y = 12..23) -> phá thẳng dáng chữ nhật!
  for (let i = 0; i < 20; i++) {
    const rx = 178 + i, ry = 14 + Math.floor(i * 0.18);
    p.set(rx, ry, GO[4]); p.set(rx, ry + 1, GO[2]); p.set(rx, ry + 2, GO[0]);
  }
  for (let i = 0; i < 14; i++) {
    const rx = 175 + i, ry = 19 + Math.floor(i * 0.22);
    p.set(rx, ry, GO[3]); p.set(rx, ry + 1, GO[1]); p.set(rx, ry + 2, GO[0]);
  }
  for (let i = 0; i < 10; i++) {
    const rx = 168 + i, ry = 11 + Math.floor(i * 0.15);
    p.set(rx, ry, GO[4]); p.set(rx, ry + 1, GO[1]);
  }

  // --- A5. Bờ nóc vôi vữa + đầu đao cong vểnh gọn đẹp bên trái (y >= 3 để viền KHÔNG chạm hàng 0!) ---
  for (let x = 15; x <= 162; x++) {
    const ridgeY = x < 26 ? 9 - Math.floor((26 - x) * 0.25) : 9;
    const hR = x > 156 ? 3 : 4;
    for (let dy = 0; dy < hR; dy++) {
      p.set(x, ridgeY + dy, VUA[dy === 0 ? 5 : dy === 1 ? 4 : dy === 2 ? 2 : 1]);
    }
  }
  // Đầu đao vểnh liền khối bên trái (vẽ pixel thủ công sắc nét, cao nhất tại y = 3!).
  const daoRows = [
    '..55.........',
    '.5445........',
    '.5425........',
    '.443.........',
    '..4544.......',
    '...35544.....',
    '....2455444..',
    '.....13444444',
    '.......122222'
  ];
  const dao = layer();
  putArt(dao, 4, 3, daoRows, { '5': VUA[5], '4': VUA[4], '3': VUA[3], '2': VUA[2], '1': VUA[1] }, false, true);
  stampWithShadow(p, dao, 1, 1, NGOI[0], true, true);

  // --- A6. Hàng ngói âm dương cong rõ từng máng âm + ống dương tròn, 1 viên thay đá xám, 1 viên sứt, bên phải sập dở ---
  const roof = layer();
  // 12 nhịp ngói nguyên vẹn từ x = 16 đến x = 160; nhịp thứ 13 (x = 160) hơi xệ sập, rồi trống lộ rui gãy bên phải!
  // Nhịp i = 4 (x = 64): viên ngói THAY KHÁC MÀU (STONE - ngói âm dương xám cổ vá vào mái đỏ!).
  // Nhịp i = 9 (x = 124): viên ngói SỨT mẻ rõ góc dưới phải, lộ xà gỗ tối bên dưới!
  // Nhịp i = 12 (x = 160): ngói sập nghiêng nhẹ, rơi rụng về mép gãy.
  for (let i = 0; i < 13; i++) {
    const tx = 16 + i * 12;
    const isReplaced = i === 4;
    const isChipped = i === 9;
    const yDrop = i === 12 ? 2 : i === 11 ? 1 : (i === 0 ? -1 : 0);
    drawYinYangUnit(roof, tx, 11 + yDrop, 12, isReplaced ? STONE : NGOI, {
      chipped: isChipped,
      tilt: i === 12 ? 2 : 0
    });
  }
  // Mũi ngói rìa trái nối vào dưới đầu đao.
  drawYinYangUnit(roof, 8, 12, 11, NGOI, { tilt: -1 });
  stampWithShadow(p, roof, 0, 2, GT[0], true, true);

  // --- A7. Rêu ở kẽ ngói, quanh viên ngói thay màu, cạnh vết sứt và kẽ mộng gỗ ---
  const mossClusters = [
    // [x, y, rows] — cụm rêu thủ công, có bóng sáng trên-trái (LA[4,3,2,1])
    [29, 12, ['.43.', '4321', '.21.']],
    [62, 11, ['.43.', '322.', '21..']], // kẽ bên trái viên ngói đá thay màu
    [76, 17, ['43.', '321', '.1.']],    // rêu bò dưới kẽ viên ngói thay màu
    [119, 13, ['.43', '432', '21.']],   // rêu mọc sát bên trái viên ngói sứt (không che vết sứt!)
    [158, 12, ['443.', '3221', '.21.']],// rêu ở mép mái sập
    [25, 25, ['43.', '21.']],           // kẽ mộng trên
    [90, 58, ['.43.', '321.']],         // rêu trong khe nứt đố dưới
    [146, 56, ['.433.', '3221.']]       // rêu sát lỗ mộng dưới phải
  ];
  for (const [mx, my, rows] of mossClusters) {
    putArt(p, mx, my, rows, BETEL_PAL, false, true);
  }

  // --- A8. Một nhánh trầu leo từ góc dưới trái lên mép mái — lá trầu hình tim thủ công có gân rõ nét! ---
  const vine = layer();
  // Thân dây trầu mảnh uốn lượn mềm mại dọc đố trái và vươn nhẹ sang đố dưới.
  const stemPts = [
    [22, 68], [19, 63], [16, 57], [17, 50], [20, 43], [17, 36], [19, 29], [23, 24]
  ];
  for (let i = 0; i < stemPts.length - 1; i++) {
    const [x0, y0] = stemPts[i], [x1, y1] = stemPts[i + 1];
    line(vine, x0, y0, x1, y1, LA[2], 0, true);
    line(vine, x0 - 1, y0, x1 - 1, y1, LA[4], 0, true);
  }
  line(vine, 18, 60, 31, 62, LA[2], 0, true);
  line(vine, 18, 59, 30, 61, LA[4], 0, true);

  // Sáu lá trầu hình tim sắc nét (tuyệt đối ngoài mặt chữ x 28..179, y 28..53!).
  putArt(vine, 7, 41, BETEL_LARGE, BETEL_PAL, false, true);   // lá lớn hình tim nhô ra trái
  putArt(vine, 15, 54, BETEL_LARGE, BETEL_PAL, true, true);   // lá lớn góc dưới đố gỗ
  putArt(vine, 7, 31, BETEL_MED, BETEL_PAL, false, true);     // lá vừa phía trên (để lộ đầu mộng gỗ y=27..32 ở bên!)
  putArt(vine, 28, 57, BETEL_SIDE, BETEL_PAL, false, true);   // lá nằm ngang vươn dọc thanh đố dưới (y >= 57!)
  putArt(vine, 16, 20, BETEL_SMALL, BETEL_PAL, false, true);  // lá non bò lên sát mép mái ngói
  putArt(vine, 5, 55, BETEL_SMALL, BETEL_PAL, false, true);   // lá nhỏ rủ góc dưới cùng

  stampWithShadow(p, vine, 2, 2, GT[0], true, true);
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

function drawBaiSongA() {
  const p = layer();

  const hullTop = x => {
    if (x < 28) {
      const t = (28 - x) / 23;
      return Math.round(23 - 10 * t * t);
    }
    if (x > 179) {
      const t = (x - 179) / 22;
      return Math.round(23 - 5.5 * t * t);
    }
    const u = (x - 104) / 76;
    return Math.round(24 - 1.2 * u * u);
  };

  const hullBot = x => {
    if (x < 28) {
      const t = (28 - x) / 23;
      return Math.round(57 - 38 * Math.pow(t, 1.55));
    }
    if (x > 179) {
      const t = (x - 179) / 22;
      return Math.round(57 - 27 * Math.pow(t, 1.45));
    }
    const u = (x - 104) / 76;
    return Math.round(63 - 6 * u * u);
  };

  // --- B1. Hai sợi chão vặn thừng chạm hàng 0, cân đối quanh cột 104 (x = 48 và x = 160) ---
  drawTwistedRope(p, 48, 0, 23, TK, 1, true);
  drawTwistedRope(p, 160, 0, 23, TK, -1, true);

  // Vân gỗ tự nhiên không lặp chu kỳ cho mặt chữ mạn đò.
  const boatGrain = [
    [32, 36, 54], [32, 82, 102], [32, 132, 152],
    [35, 58, 72], [35, 110, 124], [35, 158, 173],
    [43, 33, 49], [43, 74, 92], [43, 120, 138], [43, 154, 168],
    [46, 54, 68], [46, 98, 114], [46, 142, 152]
  ];
  const isBoatGrain = (x, y) => boatGrain.some(([gy, a, b]) => y === gy && x >= a && x <= b);

  // --- B2. Thân mạn đò gỗ cong, cạp mạn bắt sáng, mép dưới nước ăn sẫm liền mạch (KHÔNG chấm nhiễu!) ---
  for (let x = 5; x <= 201; x++) {
    const ty = hullTop(x);
    const by = hullBot(x);
    if (by < ty) continue;
    const seam1 = Math.round(lerp(ty, by, 0.36));
    const seam2 = Math.round(lerp(ty, by, 0.68));
    // Ngấn nước lượn sóng mềm liên tục (sẫm dần, không chấm rải rác).
    const wave = Math.round(Math.sin(x * 0.09) * 1.4 + Math.cos(x * 0.04) * 0.7);
    const waterY = by - 6 + wave;

    for (let y = ty; y <= by; y++) {
      if (inFace(x, y)) {
        // Mặt chữ yên tuyệt đối: chỉ 3 bậc kề nhau của GT (1, 2, 3).
        let c = GT[2];
        if (y === 28) c = GT[1]; // bóng dưới cạp mạn
        else if (y === 40) c = GT[1]; // đường ghép hai tấm ván cong liền mạch
        else if (y >= 51) c = GT[1]; // chớm tối ẩm ở đáy mặt chữ
        else if (y === 50 && x >= 56 && x <= 148) c = GT[1];
        else if (isBoatGrain(x, y)) c = GT[3];
        p.set(x, y, c);
        continue;
      }

      if (y <= ty + 3) {
        const d = y - ty;
        let idx = d === 0 ? 5 : d === 1 ? 4 : d === 2 ? 3 : 1;
        if (x > 168) idx = Math.max(1, idx - 1);
        p.set(x, y, GO[idx]);
      } else if (y === ty + 4) {
        p.set(x, y, GT[0]); // bóng đổ sâu của cạp mạn xuống mặt ván
      } else if (y >= waterY) {
        // Nước ăn sẫm mép dưới: mảng gỗ sẫm GT[0] liền khối + vệt bóng nước sông nằm ngang có chủ ý!
        const dyW = y - waterY;
        const wetGlint = (dyW === 1) && ((x >= 34 && x <= 44) || (x >= 72 && x <= 86) || (x >= 114 && x <= 126) || (x >= 146 && x <= 156));
        const dampMoss = (dyW === 2) && ((x >= 52 && x <= 57) || (x >= 134 && x <= 139));
        if (dyW === 0) p.set(x, y, GT[1]);
        else if (wetGlint) p.set(x, y, NUOC[0]); // vệt ngấn nước ẩm liền mạch (không rắc chấm!)
        else if (dampMoss) p.set(x, y, LA[0]);   // chút rêu nước sẫm dưới lườn
        else p.set(x, y, GT[0]);
      } else {
        // Ván mũi trái & đuôi phải ngoài mặt chữ.
        let idx = 3;
        if (y === seam1 || y === seam2) idx = 0;
        else if (y === seam1 + 1 || y === seam2 + 1) idx = 4;
        else if (x < 24) idx = y < ty + 9 ? 4 : 3;
        else idx = 2;
        p.set(x, y, GT[clamp(idx, 0, 5)]);
      }
    }
  }

  // Đầu mũi đò vút cong bên trái (x = 3..10, y = 11..18).
  const prow = layer();
  for (let i = 0; i < 8; i++) {
    prow.set(10 - i, 16 - Math.floor(i * 0.7), GO[5]);
    prow.set(10 - i, 17 - Math.floor(i * 0.7), GO[4]);
    prow.set(10 - i, 18 - Math.floor(i * 0.7), GO[2]);
  }
  stampWithShadow(p, prow, 1, 1, GT[0], false, true);

  // Chốt đinh gỗ đóng trên cạp mạn trên và lườn dưới.
  for (const rx of [22, 68, 104, 140, 182]) {
    const ry = hullTop(rx) + 2;
    p.set(rx, ry, GO[5]);
    p.set(rx + 1, ry + 1, GT[0]);
  }

  // --- B3. Hai nút thắt chão lớn bám chắc lấy cạp mạn thuyền tại x = 48 và x = 160 ---
  for (const hx of [48, 160]) {
    p.rect(hx - 2, 25, 4, 2, O);
    drawRopeKnot(p, hx, 22, TK, hx < 104 ? -1 : 1);
  }

  // --- B4. Góc phải vắt lưới đánh cá ĐƯỢC XẾP NẾP CONG TỰ NHIÊN (mắt lưới thoáng, KHÔNG viền kín lỗ, KHÔNG cắt thẳng đứng!) ---
  // Mép trái của tấm lưới lượn cong mềm tự nhiên ngoài mặt chữ (x >= 180 tại y 28..53) rồi rũ võng xuống dưới đáy đò!
  const netLeft = y => {
    if (y < 27) {
      // Vắt chéo từ trên cạp mạn tại x = 171 xuống (181, 27).
      const t = clamp((y - 17) / 10, 0, 1);
      return Math.round(171 + 10 * t);
    }
    if (y <= 53) {
      // Lượn cong nhẹ ra ngoài (181 -> 185 -> 181) như tấm lưới bị gió/trọng lực kéo võng!
      const u = (y - 40) / 13;
      return Math.round(185 - 4 * u * u);
    }
    // Dưới đáy mạn (y >= 54), lưới xòe thành túi rũ võng sang trái về x = 161 rồi thu về đáy túi!
    const t = clamp((y - 54) / 14, 0, 1);
    return Math.round(161 + 14 * Math.pow(Math.max(0, t - 0.35) / 0.65, 1.8));
  };
  const netRight = y => {
    if (y < 25) return 199;
    if (y <= 48) {
      const u = (y - 36) / 12;
      return Math.round(205 - 3 * u * u);
    }
    const t = clamp((y - 48) / 20, 0, 1);
    return Math.round(203 - 18 * t * t);
  };
  const netBottom = x => {
    // Đáy túi lưới cong võng hình dây xích (catenary) từ x = 161 tới x = 197.
    const u = (x - 179) / 18;
    return Math.round(68 - 7.5 * u * u);
  };

  // Lớp bóng lưới nhẹ chỉ đổ lên phần ván gỗ bên dưới (KHÔNG đổ lên không khí trống!).
  for (let y = 18; y <= 68; y++) {
    const x0 = netLeft(y), x1 = netRight(y);
    for (let x = x0; x <= x1; x++) {
      if (y > netBottom(x) || inFace(x, y)) continue;
      const d1 = (((x + y) % 6) + 6) % 6;
      const d2 = (((x - y) % 6) + 6) % 6;
      if (d1 === 0 || d2 === 0) {
        if (!inFace(x + 1, y + 1) && p.get(x + 1, y + 1)) p.set(x + 1, y + 1, GT[0]);
      }
    }
  }

  // Lớp lưới thật: mắt cáo 6×6 thoáng đẹp (nhìn xuyên thấy ván đò và nền cỏ!),
  // chỉ viền ngoài quanh các sợi dây biên và nếp gấp trên đỉnh, không lấp kín ô lưới bằng #2A1A12!
  const netRim = layer();
  const netMesh = layer();

  // 1) Nếp lưới vắt dày trên đỉnh cạp mạn (x = 171..199, y = 17..25).
  for (let x = 171; x <= 199; x++) {
    const fold = Math.round(Math.sin((x - 171) * 0.42) * 1.2);
    for (let dy = 0; dy <= 5; dy++) {
      const y = 18 + dy + (fold > 0 ? 1 : 0);
      if (inFace(x, y)) continue;
      netRim.set(x, y, VUA[dy === 0 ? 5 : dy === 1 ? 4 : dy <= 3 ? 3 : 1]);
    }
  }

  // 2) Mắt lưới chéo 6×6 thoáng, sáng nhẹ ở giao nút; dây viền biên mảnh 1 px tự nhiên!
  for (let y = 22; y <= 68; y++) {
    const x0 = netLeft(y), x1 = netRight(y);
    for (let x = x0; x <= x1; x++) {
      if (y > netBottom(x) || inFace(x, y)) continue;
      const d1 = (((x + y) % 6) + 6) % 6;
      const d2 = (((x - y) % 6) + 6) % 6;
      const isLeftRim = (x === x0);
      const isRightRim = (x === x1);
      const isBotRim = (y >= netBottom(x) - 1);
      if (isLeftRim || isRightRim || isBotRim) {
        netRim.set(x, y, (isLeftRim && y < 48) ? VUA[3] : isBotRim ? (y === netBottom(x) ? VUA[2] : VUA[4]) : VUA[2]);
      } else if (d1 === 0 || d2 === 0) {
        const isNode = (d1 === 0 && d2 === 0);
        netMesh.set(x, y, isNode ? VUA[5] : d1 === 0 ? VUA[4] : VUA[3]);
      }
    }
  }
  p.put(netMesh, 0, 0);
  // Bóng mảnh 1 px dưới sợi lưới treo ngoài không khí để rõ nét trên nền cỏ mà vẫn thoáng lỗ!
  for (let y = 22; y <= 68; y++) {
    for (let x = 160; x <= 205; x++) {
      if (netMesh.get(x, y) && !netMesh.get(x, y + 1) && !netRim.get(x, y + 1) && !p.get(x, y + 1) && !inFace(x, y + 1)) {
        p.set(x, y + 1, VUA[0]);
      }
    }
  }
  stampWithShadow(p, netRim, 1, 1, GT[0], true, true);

  // Phao lưới (4 quả phao gỗ sơn đỏ-trắng có khối trụ 3D xâu dọc mép trên và mép túi lưới).
  const floats = [
    [176, 18, false],
    [192, 19, false],
    [167, 63, true],
    [183, 66, true],
    [196, 56, true]
  ];
  for (const [fx, fy, small] of floats) {
    const fl = layer();
    fillEllipse(fl, fx, fy, small ? 3.2 : 3.8, small ? 2.2 : 2.6, (x, y, nx, ny) => {
      if (ny < -0.25 && nx < 0.25) return NGOI[5];
      if (ny < 0.15) return NGOI[4];
      if (ny < 0.55) return NGOI[3];
      return NGOI[1];
    });
    fl.set(fx, fy - 1, VUA[5]);
    fl.set(fx, fy, VUA[4]);
    fl.set(fx, fy + 1, VUA[2]);
    stampWithShadow(p, fl, 1, 1, GT[0], true, true);
  }

  // --- B5. Con ốc sông bám mũi đò trái (x = 9..25, y = 29..42) với vòng xoắn sắc nét ---
  const snail = layer();
  for (let x = 10; x <= 21; x++) {
    snail.set(x, 40, VACH[2]);
    snail.set(x, 41, VACH[1]);
  }
  snail.set(22, 39, VACH[3]); snail.set(23, 38, VACH[4]);
  snail.set(22, 40, VACH[2]); snail.set(24, 40, VACH[3]);

  const shellRows = [
    '....3443....',
    '..34555432..',
    '.345#222432.',
    '.45#443#221.',
    '34#45#14#21.',
    '34#3#54#321.',
    '33#23#23#10.',
    '.22#222#10..',
    '..11###100..',
    '...000000...'
  ];
  putArt(snail, 9, 30, shellRows, {
    '5': DAT[5], '4': DAT[4], '3': DAT[3], '2': DAT[2], '1': DAT[1], '0': DAT[0]
  }, false, true);
  stampWithShadow(p, snail, 1, 2, GT[0], true, true);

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
