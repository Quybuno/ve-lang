// Dáng đi xuống và đi lên của một người, tám hình một vòng. Chạy qua dang_di.js. Đề bài: art_src/de_bai/dang_di_doc.md
// frames: bốn hình 24 x 32 đang có của hướng đó, hình đầu là đứng yên. build: số đo của người đó trong bảng PEOPLE. back: quay lưng.
const P = require('./png.js'), O = '#2A1A12', FW = 24, FH = 32;
const SKIN = ['#FFD3A6', '#EBAC7C', '#C67C52', '#8A4A30'];
const BOB = [0, 1, 0, -1];
const DIRS = [[1, 0], [-1, 0], [0, 1], [0, -1]];

const light = c => [1, 3, 5].reduce((n, i, k) => n + parseInt(c.slice(i, i + 2), 16) * [3, 6, 1][k], 0);
const near4 = (p, x, y) => DIRS.some(([a, b]) => p.get(x + a, y + b));

function lay(f, layer, over = () => true) {
  for (let y = 0; y < FH; y++) for (let x = 0; x < FW; x++)
    if (!layer.get(x, y) && near4(layer, x, y) && over(x, y)) f.set(x, y, O);
  f.put(layer, 0, 0);
}

function topShades(counts, fallback) {
  const top = Object.entries(counts).sort((a, b) => b[1] - a[1]).slice(0, 2).map(e => e[0]);
  if (!top.length) return fallback;
  return (top.length < 2 ? [top[0], top[0]] : top).sort((a, b) => light(a) - light(b));
}

function sampleRect(p, x0, x1, y0, y1, skip) {
  const n = {};
  for (let y = y0; y <= y1; y++) for (let x = x0; x <= x1; x++) {
    const c = p.get(x, y);
    if (c && c !== O && !skip.has(c)) n[c] = (n[c] || 0) + 1;
  }
  return n;
}

function analyze(still, frames, build, back) {
  const above = new Set(build.above || []);
  const skinSet = new Set(SKIN);
  const allColors = new Set();
  for (const fr of frames) for (let y = 0; y < FH; y++) for (let x = 0; x < FW; x++) {
    const c = fr.get(x, y); if (c) allColors.add(c);
  }
  const has = c => allColors.has(c);

  // Tìm hai bàn chân độc lập cho từng bên (vì một số hình đứng quay lưng hai chân lệch 1 hàng).
  const findFoot = (x0, x1) => {
    let by = FH - 1;
    while (by > 24 && !Array.from({ length: x1 - x0 + 1 }, (_, i) => still.get(x0 + i, by)).some(Boolean)) by--;
    const row = by - 1, xs = [];
    for (let x = x0; x <= x1; x++) { const c = still.get(x, row); if (c && c !== O) xs.push(x); }
    return { botY: by, row, x0: xs.length ? xs[0] : x0 + 2, x1: xs.length ? xs[xs.length - 1] : x1 - 2 };
  };
  const fL = findFoot(5, 11), fR = findFoot(12, 18);
  const botY = Math.max(fL.botY, fR.botY, FH - 1);
  let footLX0 = fL.x0, footLX1 = fL.x1, footRX0 = fR.x0, footRX1 = fR.x1;
  // Giữ hai bàn chân cân và cách nhau rõ ràng, không dính thành một khối.
  if (footLX1 >= footRX0 - 1) { footLX1 = Math.min(footLX1, 10); footRX0 = Math.max(footRX0, 13); }
  const footW = Math.min(3, Math.max(2, Math.min(footLX1 - footLX0 + 1, footRX1 - footRX0 + 1)));
  if (footLX1 - footLX0 + 1 > footW) footLX0 = footLX1 - footW + 1;
  if (footRX1 - footRX0 + 1 > footW) footRX1 = footRX0 + footW - 1;

  // Màu dép/chân từ chính hình đứng.
  const footCount = {};
  for (const [fx0, fx1, fr] of [[footLX0, footLX1, fL.row], [footRX0, footRX1, fR.row]]) {
    for (let y = fr - 1; y <= fr; y++) {
      for (let x = fx0; x <= fx1; x++) {
        const c = still.get(x, y);
        if (c && c !== O && (y === fr || skinSet.has(c) || footCount[c])) footCount[c] = (footCount[c] || 0) + 1;
      }
    }
  }
  const footColors = new Set(Object.keys(footCount));
  const minFootRow = Math.min(fL.row, fR.row);
  let footTop = minFootRow;
  for (let x = footLX0; x <= footLX1; x++) {
    const c = still.get(x, minFootRow - 1);
    if (c && c !== O && footColors.has(c)) { footTop = minFootRow - 1; break; }
  }
  const shoeShades = topShades(footCount, ['#C67C52', '#EBAC7C']);

  // Màu quần: lấy ở 1-2 hàng ngay trên bàn chân (dưới cả áo và tạp dề).
  const skipPant = new Set([...above, ...skinSet]);
  let pantCount = sampleRect(still, Math.max(6, footLX0 - 1), Math.min(17, footRX1 + 1), Math.max(build.hip[1], footTop - 2), footTop - 1, skipPant);
  if (!Object.keys(pantCount).length) pantCount = sampleRect(still, 7, 16, build.hip[1], footTop - 1, new Set(above));
  const pant = topShades(pantCount, ['#2C222F', '#3B2F42']);
  const pantSet = new Set([...Object.keys(pantCount), ...pant]);

  // Tìm hàng đầu của quần (hipY) trong hình đứng.
  let hipY = build.hip[1];
  const rowHasPant = y => {
    let cnt = 0;
    for (let x = footLX0; x <= footRX1; x++) if (pantSet.has(still.get(x, y))) cnt++;
    return cnt >= 2;
  };
  while (hipY > build.hip[1] - 1 && rowHasPant(hipY - 1)) hipY--;
  while (hipY < footTop - 1 && !rowHasPant(hipY)) hipY++;

  // Màu đế dép (đi lên): ưu tiên màu tối của dép/da/nâu có sẵn trong tệp người đó, vẫn nổi trên nền quần.
  const darkShoeCandidates = [...allColors].filter(c => c !== O && (footColors.has(c) || skinSet.has(c))).sort((a, b) => light(a) - light(b));
  const soleDark = darkShoeCandidates.find(c => light(c) < light(shoeShades[0])) || shoeShades[0];
  const soleLight = shoeShades[1];

  // Tìm hai bàn tay ở hai mép ngoài quanh eo (x <= 7 bên trái, x >= 16 bên phải, luôn trên bàn chân).
  const shY = Math.max(build.neck + 1, build.shoulder[1] - 1);
  const handMaxY = Math.min(footTop - 2, hipY + 2);
  const findHand = (x0, x1, fromLeft) => {
    let hx0 = 99, hx1 = -1, hy0 = 99, hy1 = -1;
    const cols = {};
    for (let y = shY; y <= handMaxY; y++) {
      for (let x = x0; x <= x1; x++) {
        const c = still.get(x, y);
        if (c && skinSet.has(c) && !above.has(c)) {
          hx0 = Math.min(hx0, x); hx1 = Math.max(hx1, x);
          hy0 = Math.min(hy0, y); hy1 = Math.max(hy1, y);
          cols[c] = (cols[c] || 0) + 1;
        }
      }
    }
    if (hx1 < hx0) return null;
    // Giữ độ rộng bàn tay tối đa 2 điểm ở phía ngoài để không lấn vào thân.
    if (hx1 - hx0 > 1) { if (fromLeft) hx1 = hx0 + 1; else hx0 = hx1 - 1; }
    return { x0: hx0, x1: hx1, y0: hy0, y1: hy1, colors: cols };
  };
  const handL = findHand(4, 7, true) || { x0: 6, x1: 6, y0: hipY - 1, y1: hipY, colors: {} };
  const handR = findHand(16, 19, false) || { x0: 17, x1: 17, y0: hipY - 1, y1: hipY, colors: {} };

  // Ranh giới giữa thân và tay.
  const torsoL = handL.x1 + 1;
  const torsoR = handR.x0 - 1;

  // Tìm hàng trên cùng của tay áo (đi ngược từ bàn tay lên).
  const findArmTop = (x0, x1, yStart) => {
    let top = yStart;
    for (let y = yStart - 1; y >= Math.max(build.neck, shY - 2); y--) {
      let ok = false;
      for (let x = x0; x <= x1; x++) {
        const c = still.get(x, y);
        if (c && c !== O && !skinSet.has(c) && !above.has(c)) ok = true;
      }
      if (ok) top = y; else break;
    }
    return top;
  };
  const armTopL = findArmTop(handL.x0, handL.x1, handL.y0);
  const armTopR = findArmTop(handR.x0, handR.x1, handR.y0);
  const armTop = Math.min(armTopL, armTopR, shY);

  // Màu tay áo: lấy từ chính tay áo trên hình, bổ sung từ thân áo (không cứng theo tên).
  const skipShirt = new Set([...above, ...skinSet, ...pantSet]);
  const sleeveCount = {};
  for (const [ax0, ax1, top, bot] of [[handL.x0, handL.x1, armTopL, handL.y0 - 1], [handR.x0, handR.x1, armTopR, handR.y0 - 1]]) {
    const s = sampleRect(still, ax0, ax1, top, bot, skipShirt);
    for (const [k, v] of Object.entries(s)) sleeveCount[k] = (sleeveCount[k] || 0) + v;
  }
  const torsoCount = sampleRect(still, torsoL + 1, torsoR - 1, Math.max(build.neck + 1, armTop), hipY - 1, skipShirt);
  let sleeve = topShades(sleeveCount, []);
  if (!sleeve.length) {
    sleeve = topShades(torsoCount, build.shirt || ['#2D4167', '#3F5A8C']);
  } else if (sleeve[0] === sleeve[1]) {
    const baseL = light(sleeve[0]);
    const other = Object.keys(torsoCount).filter(c => c !== sleeve[0]).sort((a, b) => Math.abs(light(a) - baseL) - Math.abs(light(b) - baseL))[0];
    if (other) sleeve = [sleeve[0], other].sort((a, b) => light(a) - light(b));
    else if (build.shirt && build.shirt.every(has)) sleeve = [...build.shirt].sort((a, b) => light(a) - light(b));
  }

  // Màu bàn tay (tối và sáng, đều nằm trong hình người đó).
  const handCount = { ...handL.colors };
  for (const [k, v] of Object.entries(handR.colors)) handCount[k] = (handCount[k] || 0) + v;
  let handShades = topShades(handCount, ['#EBAC7C', '#FFD3A6']);
  if (handShades[0] === handShades[1]) {
    const darkerSkin = [...allColors].filter(c => skinSet.has(c) && light(c) < light(handShades[0])).sort((a, b) => light(b) - light(a))[0];
    if (darkerSkin) handShades = [darkerSkin, handShades[1]];
  }

  // Hai ống quần trái/phải.
  const legLX0 = Math.max(torsoL + 1, footLX0);
  const legLX1 = Math.min(11, Math.max(footLX1, legLX0 + 2));
  const legRX1 = Math.min(torsoR - 1, footRX1);
  const legRX0 = Math.max(12, Math.min(footRX0, legRX1 - 2));

  // Tách hình đứng thành lớp đầu (giữ nguyên 100%), thân (bỏ tay đứng và quần), lớp trên tay (tóc xõa/khăn/râu).
  const headLayer = new P(FW, FH);
  const torsoLayer = new P(FW, FH);
  const aboveLayer = new P(FW, FH);
  const aboveOut = new P(FW, FH);
  const headCut = Math.max(build.neck, armTop - 1);

  for (let y = 0; y < FH; y++) {
    for (let x = 0; x < FW; x++) {
      const c = still.get(x, y);
      if (!c) continue;
      if (y <= headCut) {
        headLayer.set(x, y, c);
      } else if (above.has(c)) {
        aboveLayer.set(x, y, c);
      } else if (y < hipY) {
        if (x >= torsoL && x <= torsoR) {
          torsoLayer.set(x, y, c);
        } else if (c === O && DIRS.some(([a, b]) => above.has(still.get(x + a, y + b)))) {
          aboveOut.set(x, y, O);
        }
      } else if (y < footTop && x > torsoL && x < torsoR && !pantSet.has(c) && !skinSet.has(c) && c !== O) {
        // Giữ vạt áo / tạp dề rủ qua cạp quần (ví dụ cô Nếp).
        torsoLayer.set(x, y, c);
        if (still.get(x, y + 1) === O) torsoLayer.set(x, y + 1, O);
        if (still.get(x - 1, y) === O && x - 1 >= torsoL) torsoLayer.set(x - 1, y, O);
        if (still.get(x + 1, y) === O && x + 1 <= torsoR) torsoLayer.set(x + 1, y, O);
      }
    }
  }
  // Giữ mép thân liền nét khi tay dời đi.
  for (let y = headCut + 1; y < hipY; y++) {
    for (const [edgeX, inX] of [[torsoL, torsoL + 1], [torsoR, torsoR - 1]]) {
      if (!torsoLayer.get(edgeX, y) && torsoLayer.get(inX, y) && torsoLayer.get(inX, y) !== O) {
        torsoLayer.set(edgeX, y, O);
      }
    }
  }

  return {
    botY, footTop, hipY, armTop, headCut,
    footL: [footLX0, footLX1], footR: [footRX0, footRX1],
    legL: [legLX0, legLX1], legR: [legRX0, legRX1],
    armL: [handL.x0, handL.x1, armTopL, handL.y0, handL.y1],
    armR: [handR.x0, handR.x1, armTopR, handR.y0, handR.y1],
    torsoL, torsoR,
    pant, shoe: shoeShades, sole: [soleDark, soleLight], sleeve, hand: handShades,
    headLayer, torsoLayer, aboveLayer, aboveOut,
    short: build.short || 0,
  };
}

// Vẽ một chân (ống quần + bàn chân) lên lớp riêng.
function makeLeg(info, side, lift, role, bob, back) {
  const p = new P(FW, FH);
  const isL = side === 'A';
  const [lx0, lx1] = isL ? info.legL : info.legR;
  const [fx0, fx1] = isL ? info.footL : info.footR;
  const [pDark, pLight] = info.pant;
  const [sDark, sLight] = info.shoe;
  const [soleD, soleL] = info.sole;

  const footBot = info.botY - 1 - lift;
  const footH = lift >= 3 ? 1 : (role === 'lift' ? 1 : 2);
  const footTop = footBot - footH + 1;
  const pantTop = info.hipY + Math.min(0, bob);
  const pantBot = footTop - 1;

  // Ống quần: khi xa hoặc co gối thì ngắn lại và hơi thu gọn; khi co gối mặt trước thì sáng đầu gối.
  for (let y = pantTop; y <= pantBot; y++) {
    const nearBot = y === pantBot;
    let a = lx0, b = lx1;
    if (lift >= 2 && nearBot && b - a >= 2) {
      if (isL) a++; else b--;
    }
    for (let x = a; x <= b; x++) {
      let c;
      if (role === 'far' || role === 'lift') {
        c = pDark;
      } else if (role === 'bent') {
        if (!back) c = nearBot ? pLight : pDark;
        else c = y === pantTop ? pDark : (x === (isL ? a : b) ? pDark : pLight);
      } else {
        const outer = isL ? x === a : x === b;
        c = outer && b > a ? pDark : pLight;
      }
      p.set(x, y, c);
    }
  }

  // Bàn chân: giữ gọn bên mình để hai bàn chân luôn tách nhau rõ ràng.
  let fa = fx0, fb = fx1;
  if (lift >= 2 && fb - fa >= 2) {
    if (isL) fa++; else fb--;
  }
  for (let y = footTop; y <= footBot; y++) {
    for (let x = fa; x <= fb; x++) {
      let c;
      if (role === 'sole') {
        // Quay lưng thấy đế dép: mặt đế tối, viền gót sáng hơn cho dễ nhận ra đế dép.
        c = (y === footBot && footH > 1) ? soleD : (x === fa || x === fb ? soleL : soleD);
      } else if (role === 'far' || role === 'lift') {
        c = sDark;
      } else if (role === 'bent' && back) {
        // Co gối quay lưng: lộ rõ đế dép hướng về người xem.
        c = (x === fa || x === fb) && fb > fa ? soleL : soleD;
      } else {
        c = y === footTop ? sLight : sDark;
      }
      p.set(x, y, c);
    }
  }

  return { layer: p, footTop, footBot, fa, fb, showSep: lift >= 2 || role === 'sole' };
}

// Vẽ một cánh tay (tay áo + bàn tay) lên lớp riêng.
function makeArm(info, side, pose, bob) {
  const p = new P(FW, FH);
  const isL = side === 'A';
  const dir = isL ? 1 : -1; // +dir là vào trong về phía thân
  const [ax0, ax1, aTop, hTop, hBot] = isL ? info.armL : info.armR;
  const [slDark, slLight] = info.sleeve;
  const [hDark, hLight] = info.hand;

  const yTop = aTop + bob;
  const baseLen = hBot - aTop + 1;
  const totalLen = Math.max(2, baseLen + pose.len);
  const yBot = yTop + totalLen - 1;
  const baseHandH = Math.min(2, Math.max(1, hBot - hTop + 1));
  const handH = totalLen <= 3 ? 1 : (pose.compactHand ? 1 : baseHandH);
  const handStart = yBot - handH + 1;

  const origW = ax1 - ax0 + 1;
  const w = pose.trimOuter && origW > 1 ? origW - 1 : origW;
  const baseX = pose.trimOuter && origW > 1 && isL ? ax0 + 1 : ax0;

  for (let y = yTop; y <= yBot; y++) {
    const r = y - yTop;
    const isHand = y >= handStart;
    const lower = r >= Math.max(1, Math.floor((totalLen - handH) / 2));
    const shift = (isHand ? pose.dxHand : lower ? pose.dxLower : pose.dxUpper) * dir;
    for (let i = 0; i < w; i++) {
      const x = baseX + i + shift;
      let c;
      if (isHand) {
        c = pose.shade === 'dark' ? hDark : (y === yBot && handH > 1 ? hDark : hLight);
      } else {
        if (pose.shade === 'dark') c = slDark;
        else if (pose.shade === 'light') c = slLight;
        else c = (y === yTop || (w > 1 && i === (isL ? 0 : w - 1))) ? slDark : slLight;
      }
      p.set(x, y, c);
    }
  }
  return { layer: p, yTop, yBot };
}

// Bảng pha cho chân (pha 0..3; pha 4..7 tự đổi bên A <-> B).
const LEG_DOWN = [
  { A: [0, 'near'], B: [2, 'far']  },
  { A: [0, 'near'], B: [2, 'lift'] },
  { A: [0, 'near'], B: [3, 'bent'] },
  { A: [0, 'near'], B: [1, 'near'] },
];
const LEG_UP = [
  { A: [2, 'far'],  B: [0, 'sole'] },
  { A: [0, 'near'], B: [1, 'sole'] },
  { A: [0, 'near'], B: [3, 'bent'] },
  { A: [0, 'near'], B: [2, 'far']  },
];

// Bảng pha cho tay: mượt, không gãy cổ tay, pha 1 gần thân hơn pha 0.
const ARM_FAR_0  = { len: -1, dxUpper: 0, dxLower: 0, dxHand: 0, shade: 'dark',  front: false };
const ARM_FAR_1  = { len: -1, dxUpper: 0, dxLower: 0, dxHand: 0, shade: 'dark',  front: false, trimOuter: true, compactHand: true };
const ARM_NEAR_0 = { len:  1, dxUpper: 0, dxLower: 1, dxHand: 1, shade: 'light', front: true  };
const ARM_NEAR_1 = { len:  1, dxUpper: 1, dxLower: 1, dxHand: 1, shade: 'light', front: true  };
const ARM_IDLE   = { len:  0, dxUpper: 0, dxLower: 0, dxHand: 0, shade: 'mid',   front: false };
const ARM_TO_FWD = { len:  0, dxUpper: 0, dxLower: 0, dxHand: 1, shade: 'light', front: true  };
const ARM_TO_BCK = { len: -1, dxUpper: 0, dxLower: 0, dxHand: 0, shade: 'dark',  front: false, compactHand: true };

const ARM_DOWN = [
  { A: ARM_FAR_0,  B: ARM_NEAR_0 },
  { A: ARM_FAR_1,  B: ARM_NEAR_1 },
  { A: ARM_IDLE,   B: ARM_IDLE   },
  { A: ARM_TO_FWD, B: ARM_TO_BCK },
];
const ARM_UP = [
  { A: ARM_NEAR_0, B: ARM_FAR_0  },
  { A: ARM_NEAR_1, B: ARM_FAR_1  },
  { A: ARM_IDLE,   B: ARM_IDLE   },
  { A: ARM_TO_BCK, B: ARM_TO_FWD },
];

module.exports = (frames, build, back) => {
  const still = frames[0];
  const info = analyze(still, frames, build, back);
  const legTable = back ? LEG_UP : LEG_DOWN;
  const armTable = back ? ARM_UP : ARM_DOWN;
  const out = [];

  for (let k = 0; k < 8; k++) {
    const p = k % 4, swap = k >= 4, bob = BOB[p];
    const legSpec = legTable[p], armSpec = armTable[p];
    const specA = swap ? legSpec.B : legSpec.A;
    const specB = swap ? legSpec.A : legSpec.B;
    const aPose = swap ? armSpec.B : armSpec.A;
    const bPose = swap ? armSpec.A : armSpec.B;

    const f = new P(FW, FH);

    // 1. Tay phía sau thân.
    const armA = makeArm(info, 'A', aPose, bob);
    const armB = makeArm(info, 'B', bPose, bob);
    if (!aPose.front) lay(f, armA.layer);
    if (!bPose.front) lay(f, armB.layer);

    // 2. Hai chân: vẽ chân xa (nhấc cao hơn) trước, chân gần sau.
    const legA = makeLeg(info, 'A', specA[0], specA[1], bob, back);
    const legB = makeLeg(info, 'B', specB[0], specB[1], bob, back);
    const [firstLeg, secondLeg] = specA[0] >= specB[0] ? [legA, legB] : [legB, legA];

    // Cầu nối hông/cạp quần để khi thân nhún lên (bob = -1) hông không hở.
    const pelvis = new P(FW, FH);
    const pelTop = info.hipY + Math.min(0, bob);
    const pelBot = info.hipY + (info.short >= 2 ? 0 : 1);
    for (let y = pelTop; y <= pelBot; y++) {
      for (let x = info.legL[0]; x <= info.legR[1]; x++) {
        pelvis.set(x, y, y === pelTop ? info.pant[0] : info.pant[1]);
      }
    }
    lay(f, pelvis);
    for (const lg of [firstLeg, secondLeg]) {
      lay(f, lg.layer);
      // Tách viền ngang giữa ống quần và bàn chân khi co gối hoặc lộ đế dép (chừa ít nhất 1 hàng quần cho người mặc quần đùi).
      if (lg.showSep && lg.footTop - 1 > pelTop) {
        for (let x = lg.fa; x <= lg.fb; x++) f.set(x, lg.footTop - 1, O);
      }
    }
    // Đường ngăn giữa hai ống quần phía dưới cạp để luôn thấy hai chân tách nhau.
    const splitX = Math.floor((info.legL[1] + info.legR[0]) / 2);
    for (let y = pelBot + 1; y <= info.botY; y++) {
      const hasL = f.get(splitX, y), hasR = f.get(splitX + 1, y);
      if (hasL && hasR && hasL !== O && hasR !== O) f.set(splitX, y, O);
    }

    // 3. Thân áo (giữ nguyên từng điểm ảnh, chỉ dời theo bob).
    f.put(info.torsoLayer, 0, bob);

    // 4. Tay vung ra trước (vào trong 1 cột đè lên mép thân).
    const putFrontArm = (arm, side) => {
      const dir = side === 'A' ? 1 : -1;
      lay(f, arm.layer, (x, y) => {
        const cur = f.get(x, y);
        if (!cur) return true;
        if (y >= arm.yTop + 1 && (arm.layer.get(x - dir, y) || arm.layer.get(x, y - 1))) return true;
        return false;
      });
    };
    if (aPose.front) putFrontArm(armA, 'A');
    if (bPose.front) putFrontArm(armB, 'B');

    // 5. Lớp nằm trên tay (tóc xõa, khăn vắt vai, râu) và toàn bộ đầu.
    f.put(info.aboveOut, 0, bob);
    f.put(info.aboveLayer, 0, bob);
    f.put(info.headLayer, 0, bob);

    // 6. Vá viền ngoài 1 điểm ở vùng thân/tay/chân để không hở thêm so với hình đứng.
    const bare = f.crop(0, 0, FW, FH);
    const guardY = info.headCut + bob + 1;
    for (let y = Math.max(0, guardY); y < FH; y++) {
      for (let x = 0; x < FW; x++) {
        if (!bare.get(x, y) && DIRS.some(([a, b]) => { const c = bare.get(x + a, y + b); return c && c !== O; })) {
          f.set(x, y, O);
        }
      }
    }

    out.push(f);
  }
  return out;
};
