// Ba dấu lạ trong làng: ngọn đèn (16 × 24), con đò (48 × 24), giấy nhắn (8 × 8), vẽ hoàn toàn bằng mã.
// Chạy: node tools/hinh/dau_la.js (chỉ ghi ba tệp chọn vào game/art/).
// Chạy: node tools/hinh/dau_la.js --nhap <thư mục> (ghi thêm sáu phương án A/B đúng kích thước gốc).
const fs = require('fs'), path = require('path');
const P = require('./png.js'), M = require('./mau.js'), { from, outline } = require('./khung.js');

const O = M.vien[0];
const V = M.vua, S = M.stone, D = M.vach, G = M.go, T = M.goToi, K = M.treKho, N = M.nuoc, R = M.tranh, Y = M.thoc;
const FIRE_HI = '#FFDC82', FIRE_LO = '#E8963A';

// Chén dầu nhỏ (5 × 3 lõi) cho phương án B (giữ nguyên).
const oilSaucerB = (p, x, y) => {
  p.set(x, y, V[5]).set(x + 1, y, D[4]).set(x + 2, y, T[2]).set(x + 3, y, T[1]).set(x + 4, y, V[5]);
  p.set(x, y + 1, V[4]).set(x + 1, y + 1, S[4]).set(x + 2, y + 1, S[3]).set(x + 3, y + 1, S[2]).set(x + 4, y + 1, S[1]);
  p.set(x + 1, y + 2, S[3]).set(x + 2, y + 2, S[2]).set(x + 3, y + 2, S[1]);
  return p;
};

// ============================================================================
// 1. NGỌN ĐÈN (16 × 24)
// ============================================================================

// Phương án A: cành tre khô xỉn cong tự nhiên như cần câu, đèn dầu Hoa Kỳ sạch sáng treo bằng quai dây mảnh 1 px, chén dầu vữa còn dầu vàng dưới chân.
function ngonDenA() {
  const p = new P(16, 24);

  // Thân cành tre khô xỉn (chỉ dùng tre khô bậc 1-2 và vách đất bậc 1-2; KHÔNG dùng vữa bậc 3 trở lên).
  // Gốc cắm thẳng xuống đất (lõi 2 px tại x = 3..4, không phình thành khối).
  for (let y = 10; y <= 22; y++) {
    p.set(3, y, y % 5 === 0 ? K[1] : D[2]);
    p.set(4, y, y % 5 === 0 ? K[0] : D[1]);
  }
  // Vết nứt tối 4 px chạy dọc giữa thân (y = 14..17).
  for (let y = 14; y <= 17; y++) p.set(4, y, T[0]);
  // Mấu gãy nhọn 2 px chìa ra bên trái.
  p.set(2, 15, D[2]).set(1, 14, K[2]);

  // Ngọn cành mảnh 1 px uốn cong mềm sang phải rồi rủ nhẹ phía trên đèn (cong thấp đủ chỗ cho đèn cao ~10 px).
  const arch = [
    [3, 9, K[2]], [3, 8, K[2]], [4, 7, D[2]], [4, 6, D[2]], [5, 5, K[2]],
    [6, 4, K[2]], [7, 3, D[2]], [8, 3, K[2]], [9, 3, K[1]], [10, 3, K[1]], [11, 4, D[1]],
  ];
  for (const [x, y, c] of arch) p.set(x, y, c);

  // Đèn dầu Hoa Kỳ (rộng 7 px gồm viền tại x = 8..14, cao ~10 px tại y = 6..15):
  // Phần 2: nắp kim loại hẹp 3 px (đá bậc 1).
  p.set(10, 7, S[1]).set(11, 7, S[1]).set(12, 7, S[1]);

  // Phần 3: bóng thuỷ tinh phình giữa 5 px ruột (y = 8..12), nền ấm #FBE49C (không dùng xám),
  // vệt kính lau sạch #FFFBEA bên trái, ngọn lửa #FFDC82 trên / #E8963A dưới chính giữa và cao hơn bầu dầu 1 px.
  p.set(10, 8, V[5]).set(11, 8, R[5]).set(12, 8, R[5]);
  p.set(9, 9, V[5]).set(10, 9, R[5]).set(11, 9, FIRE_HI).set(12, 9, R[5]).set(13, 9, R[4]);
  p.set(9, 10, V[5]).set(10, 10, R[5]).set(11, 10, FIRE_LO).set(12, 10, R[5]).set(13, 10, R[4]);
  p.set(9, 11, R[5]).set(10, 11, R[5]).set(11, 11, FIRE_LO).set(12, 11, R[5]).set(13, 11, R[4]);
  p.set(10, 12, R[5]).set(11, 12, R[4]).set(12, 12, R[4]);

  // Phần 4: cổ bấc hẹp 3 px + bầu dầu gỗ tối đáy phẳng rộng 5 px (y = 13..15).
  p.set(10, 13, S[2]).set(11, 13, S[1]).set(12, 13, S[0]);
  p.set(9, 14, T[4]).set(10, 14, T[3]).set(11, 14, T[2]).set(12, 14, T[1]).set(13, 14, T[0]);
  p.set(9, 15, T[3]).set(10, 15, T[2]).set(11, 15, T[2]).set(12, 15, T[1]).set(13, 15, T[0]);

  // Chén dầu nhỏ dưới chân (x = 9..13, y = 20..22): cách gốc cành ít nhất 2 px (x = 6..7 trống hoàn toàn).
  // Miệng chén sáng thấy mặt dầu #DDAA38, thân chén bằng vữa.
  p.set(9, 20, V[5]).set(10, 20, Y[2]).set(11, 20, Y[2]).set(12, 20, Y[2]).set(13, 20, V[4]);
  p.set(9, 21, V[4]).set(10, 21, V[3]).set(11, 21, V[3]).set(12, 21, V[2]).set(13, 21, V[1]);
  p.set(10, 22, V[2]).set(11, 22, V[2]).set(12, 22, V[1]);

  const out = outline(p);
  // Phần 1 của đèn: quai dây 1 px không viền nối từ đầu cành (11,4) xuống nắp kim loại (11,7).
  out.set(11, 5, S[1]).set(11, 6, S[1]);
  return out;
}

// Phương án B (giữ nguyên): cành tre khô chạc chữ Y xòe lệch hoang dã, đèn dầu ngồi lọt trong hõm chạc, chén dầu bên chân.
function ngonDenB() {
  const p = new P(16, 24);
  const trunk = [
    [5, 22], [5, 21], [5, 20], [5, 19], [4, 18], [4, 17], [4, 16], [4, 15], [5, 14], [5, 13], [6, 12],
  ];
  for (const [x, y] of trunk) p.set(x, y, V[3]).set(x + 1, y, D[1]);
  p.set(5, 20, V[1]).set(6, 20, T[1]);
  for (const y of [15, 16, 17, 18]) p.set(5, y, T[0]);
  p.set(3, 17, V[2]).set(2, 16, D[2]).set(3, 16, V[3]);

  const leftFork = [[5, 12], [4, 11], [3, 10], [2, 9], [2, 8], [1, 7], [1, 6], [1, 5]];
  for (const [x, y] of leftFork) p.set(x, y, y < 9 ? V[4] : V[3]);
  const rightFork = [[8, 12], [9, 11], [10, 10], [11, 9], [12, 8], [13, 8]];
  for (const [x, y] of rightFork) p.set(x, y, y < 10 ? V[3] : V[2]);

  p.set(6, 2, T[3]).set(7, 2, T[2]).set(8, 2, T[1]);
  p.set(6, 3, V[5]).set(7, 3, S[4]).set(8, 3, S[2]);
  p.set(5, 4, V[5]).set(6, 4, S[4]).set(7, 4, FIRE_HI).set(8, 4, S[2]).set(9, 4, S[1]);
  p.set(5, 5, V[5]).set(6, 5, S[3]).set(7, 5, FIRE_HI).set(8, 5, S[2]).set(9, 5, S[1]);
  p.set(5, 6, S[4]).set(6, 6, S[3]).set(7, 6, FIRE_LO).set(8, 6, S[2]).set(9, 6, S[1]);
  p.set(6, 7, S[4]).set(7, 7, T[3]).set(8, 7, T[1]);
  p.set(5, 8, D[4]).set(6, 8, D[3]).set(7, 8, T[3]).set(8, 8, T[2]).set(9, 8, T[1]);
  p.set(5, 9, D[3]).set(6, 9, T[3]).set(7, 9, T[2]).set(8, 9, T[1]).set(9, 9, T[0]);
  p.set(6, 10, T[3]).set(7, 10, T[2]).set(8, 10, T[1]);
  p.set(6, 11, T[2]).set(7, 11, T[1]).set(8, 11, T[0]);

  oilSaucerB(p, 10, 20);
  return outline(p);
}

// ============================================================================
// 2. CON ĐÒ (48 × 24)
// ============================================================================

function drawStakeCore(p) {
  for (let y = 13; y <= 21; y++) {
    p.set(2, y, y === 13 ? K[3] : y === 18 ? K[1] : K[2]);
    p.set(3, y, y === 13 ? K[2] : y === 18 ? K[0] : K[1]);
  }
}

function drawRopeAndKnot(p, ropePts) {
  for (const y of [15, 17]) {
    p.set(1, y, K[4]).set(2, y, K[5]).set(3, y, K[5]).set(4, y, K[4]);
  }
  p.set(4, 15, K[5]).set(5, 15, K[5]);
  p.set(4, 16, K[4]).set(5, 16, K[5]);
  p.set(5, 17, K[4]).set(5, 18, K[4]);
  for (let i = 0; i < ropePts.length; i++) {
    const [x, y] = ropePts[i];
    p.set(x, y, i < ropePts.length - 1 ? K[5] : K[4]);
  }
}

function drawHullBoat(p, bowStyle) {
  const yNear = x => {
    const t = (x - 14) / 27;
    return Math.round(7.5 + t * 11.0 + Math.sin(t * Math.PI) * 1.1);
  };
  const yFar = x => {
    const t = (x - 14) / 27;
    const spread = Math.sin(Math.min(1, Math.max(0, t)) * Math.PI) * 3.6;
    return Math.round(yNear(x) - 1.2 - spread);
  };
  const yBot = x => {
    const t = (x - 13) / 28;
    const belly = Math.sin(Math.min(1, Math.max(0, t)) * Math.PI) * 3.4;
    return Math.min(20, Math.round(11.5 + t * 8.6 + belly));
  };

  if (bowStyle === 'A') {
    for (let x = 8; x <= 15; x++) {
      p.set(x, 4, x <= 12 ? T[5] : T[4]);
      p.set(x, 5, x <= 11 ? T[4] : T[3]);
    }
    for (let x = 10; x <= 15; x++) p.set(x, 6, T[2]);
    p.set(12, 7, T[3]).set(13, 7, T[3]).set(14, 7, T[2]);
    p.set(12, 8, T[2]).set(13, 8, T[2]).set(14, 8, T[2]);
    p.set(13, 9, T[2]).set(14, 9, T[1]);
    p.set(13, 10, T[1]).set(14, 10, T[1]);
    p.set(14, 11, T[1]);
  } else {
    p.set(8, 5, T[5]).set(9, 5, T[5]);
    p.set(9, 6, T[4]).set(10, 6, T[4]).set(11, 6, T[3]).set(12, 6, T[3]);
    p.set(10, 7, T[3]).set(11, 7, T[3]).set(12, 7, T[2]).set(13, 7, T[2]).set(14, 7, T[2]);
    p.set(11, 8, T[2]).set(12, 8, T[2]).set(13, 8, T[2]).set(14, 8, T[1]);
    p.set(12, 9, T[2]).set(13, 9, T[1]).set(14, 9, T[1]);
    p.set(13, 10, T[1]).set(14, 10, T[1]);
    p.set(14, 11, T[1]);
    for (let y = 3; y <= 7; y++) p.set(15, y, y <= 4 ? T[5] : T[4]);
  }

  for (let x = 14; x <= 38; x++) {
    const yf = yFar(x), yn = yNear(x);
    if (yf >= 18) continue;
    p.set(x, yf, x > 34 ? T[2] : T[4]);
    for (let y = yf + 1; y < yn; y++) {
      if (y >= 18) continue;
      if (x >= 32 && y >= 15) p.set(x, y, y === 15 ? N[2] : N[1]);
      else p.set(x, y, y === yf + 1 ? T[1] : T[0]);
    }
  }
  for (const bx of [22, 30]) {
    const yf = yFar(bx), yn = yNear(bx);
    for (let y = yf + 1; y < yn; y++) {
      p.set(bx, y, T[4]);
      if (bx === 22) p.set(bx + 1, y, T[2]);
    }
  }

  for (let x = 14; x <= 40; x++) {
    const yn = yNear(x), yb = yBot(x);
    if (yn >= 19) continue;
    for (let y = yn; y <= yb; y++) {
      if (y >= 20) continue;
      if (x >= 37 && y >= 18) continue;
      const d = y - yn;
      let col;
      if (bowStyle === 'A') {
        // Ván trên và ván dưới liền mạch sạch sẽ, không lỗ lấm tấm nào khác ngoài khe ván thiếu.
        if (d === 0) col = x > 34 ? T[3] : T[5];
        else if (d === 1) col = x > 34 ? T[2] : T[4];
        else if (d === 2 || d === 3) col = x > 33 ? T[2] : T[3];
        else if (d === 4) col = T[3];
        else col = T[2];
      } else {
        if (d === 0) col = x > 34 ? T[3] : T[5];
        else if (d === 1) col = x > 34 ? T[2] : T[4];
        else if (d === 2) col = x > 33 ? T[2] : T[3];
        else if (d === 3) col = T[3];
        else if (d === 4) col = T[2];
        else col = T[1];
      }
      p.set(x, y, col);
    }
  }

  if (bowStyle === 'A') {
    // MỘT khe dài liền mạch theo chiều dốc mạn (x = 19..28: dài 10 px, cao đúng 2 px, gỗ tối bậc 0 và 1).
    for (let x = 19; x <= 28; x++) {
      const hy = yNear(x) + 2;
      p.set(x, hy, T[0]);
      p.set(x, hy + 1, T[1]);
    }
    // Chỉ bị cắt bởi MỘT thanh sườn dọc 1 px sáng hơn bên trong (x = 24), tối hơn mạn ngoài một bậc để rõ chiều sâu.
    const hy24 = yNear(24) + 2;
    p.set(24, hy24, T[3]).set(24, hy24 + 1, T[2]);
  } else {
    // Giữ nguyên phương án B.
    for (let x = 20; x <= 29; x++) {
      const yn = yNear(x), hy = yn + 2;
      p.set(x, hy, O);
      if (x >= 21 && x <= 28) p.set(x, hy + 1, T[0]);
    }
    const yn = yNear(24);
    p.set(24, yn + 2, T[3]).set(25, yn + 2, T[2]);
    p.set(24, yn + 3, T[3]).set(25, yn + 3, T[1]);
  }
}

function drawWaterRipples(p) {
  for (let x = 35; x <= 43; x++) {
    if (p.get(x, 18) === O && x >= 38) p.set(x, 18, null);
    if (p.get(x, 19) === O) p.set(x, 19, null);
    if (p.get(x, 20) === O) p.set(x, 20, null);
  }
  const ripples = [
    [35, 42, 17, N[4]],
    [38, 45, 19, N[4]],
    [33, 37, 19, N[3]],
    [29, 36, 21, N[4]],
    [38, 44, 21, N[3]],
    [19, 26, 21, N[3]],
    [26, 31, 23, N[3]],
    [36, 41, 23, N[4]],
    [1, 4, 22, N[4]],
  ];
  for (const [x0, x1, y, c] of ripples) {
    for (let x = x0; x <= x1; x++) p.set(x, y, c);
  }
}

function conDoA() {
  const core = new P(48, 24);
  drawStakeCore(core);
  drawHullBoat(core, 'A');
  const p = outline(core);
  const rope = [[6, 15], [7, 15], [8, 14], [9, 13], [10, 12], [10, 11], [11, 10], [11, 9], [11, 8], [11, 7]];
  drawRopeAndKnot(p, rope);
  drawWaterRipples(p);
  return p;
}

function conDoB() {
  const core = new P(48, 24);
  drawStakeCore(core);
  drawHullBoat(core, 'B');
  const p = outline(core);
  const rope = [[6, 15], [7, 15], [8, 14], [9, 13], [10, 12], [10, 11], [11, 10], [12, 9], [12, 8], [13, 7], [13, 6], [14, 5], [15, 4]];
  drawRopeAndKnot(p, rope);
  p.set(15, 4, K[5]);
  drawWaterRipples(p);
  return p;
}

// ============================================================================
// 3. GIẤY NHẮN (8 × 8)
// ============================================================================

// Phương án A (chọn từ biến thể v3): hai mép trái/phải thẳng đứng liền, mép trên/dưới lệch nhẹ 1 px kiểu xoay tờ giấy,
// góc trên phải gập chéo lộ 2 px mặt sau #D9CDAB, hai nét chữ nhạt #B8AA8B (3 px và 2 px canh trái) cách mọi mép >= 1 px giấy.
function giayNhanA() {
  return from([
    '.#####..',
    '#WWWWf#.',
    '#WtttWf#',
    '#WWWWWW#',
    '#WttWWW#',
    '#WWWWWW#',
    '.###www#',
    '....###.',
  ], { W: V[5], w: V[4], f: V[3], t: V[2] });
}

// Phương án B (giữ nguyên): giấy ngang gấp đôi, mép phải gài sâu trong khe cửa, góc dưới trái cong lên.
function giayNhanB() {
  return from([
    '........',
    '.#####..',
    '#WWWWw#.',
    '#Wtttwv#',
    '#WWcccv#',
    '#cWttwv#',
    '.#bdwwv#',
    '..#####.',
  ], { W: V[5], w: V[4], v: V[2], t: V[0], c: V[3], d: V[2], b: V[1] });
}

const OPTIONS = {
  ngon_den: { A: ngonDenA, B: ngonDenB },
  con_do: { A: conDoA, B: conDoB },
  giay_nhan: { A: giayNhanA, B: giayNhanB },
};

const PICKED = {
  'dau.ngon_den': 'A',
  'dau.con_do': 'A',
  'giay_nhan': 'A',
};

if (require.main === module) {
  const args = process.argv.slice(2);
  const nhapIdx = args.indexOf('--nhap');
  const nhapDir = nhapIdx >= 0 ? args[nhapIdx + 1] : null;
  const artDir = path.join(__dirname, '../../game/art');

  const built = {};
  for (const [k, pair] of Object.entries(OPTIONS)) {
    built[k] = { A: pair.A(), B: pair.B() };
  }

  built.ngon_den[PICKED['dau.ngon_den']].save(path.join(artDir, 'dau.ngon_den.png'));
  built.con_do[PICKED['dau.con_do']].save(path.join(artDir, 'dau.con_do.png'));
  built.giay_nhan[PICKED['giay_nhan']].save(path.join(artDir, 'giay_nhan.png'));

  if (nhapDir) {
    fs.mkdirSync(nhapDir, { recursive: true });
    for (const [k, pair] of Object.entries(built)) {
      pair.A.save(path.join(nhapDir, `${k}.A.png`));
      pair.B.save(path.join(nhapDir, `${k}.B.png`));
    }
  }
}

module.exports = { OPTIONS, PICKED };
