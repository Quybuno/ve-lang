// Vẽ game/art/luy_tre.png (48x48) theo art_src/de_bai/luy_tre.md:
// Vòng 3:
// - Phá nhịp lặp ngang: đường đỉnh lá cao thấp bất đối xứng rõ giữa 3 khóm (y=1..8), rèm lá rủ cao thấp khác nhau (y=19..28).
// - Hai thân tre khô vàng lệch khoảng cách, lệch độ nghiêng và dịu màu hơn (K[1..2], chấm rất ít K[3]) để không thành hàng sọc khi lặp 10+ lần.
// - Chân gốc tre ôm dọc chân thân (y=43..47) kèm vài chiếc lá khô rụng mảnh, không tạo khối nâu ngang.
// - Đúng 8 màu đề bài, y=8..39 kín 100%, nối khớp hoàn toàn x=47 <-> x=0.
const path = require('path');
const {
  Pic, B, K,
  drawCulm, drawLeafFan,
} = require('./tre_lib.js');

const B_BG = [B[0], B[1], B[2], B[3], B[4], B[4]];
const K_BG = [B[0], K[1], K[2], K[3], K[3], K[3]];

function drawLeafMass(target, cx, cy, rx, ry, tone, { wrapX = true } = {}) {
  const W = target.w, H = target.h;
  for (let y = Math.floor(cy - ry); y <= Math.ceil(cy + ry); y++) {
    if (y < 0 || y >= H) continue;
    for (let dx = -Math.ceil(rx); dx <= Math.ceil(rx); dx++) {
      const u = dx / rx, v = (y - cy) / ry;
      if (u * u + v * v <= 1.0) {
        const x = wrapX ? ((Math.round(cx + dx) % W) + W) % W : Math.round(cx + dx);
        if (x >= 0 && x < W) target.set(x, y, B_BG[tone]);
      }
    }
  }
}

function hedgeSpray(dir, scale = 1.0, hiTone = 3, midTone = 2, loTone = 1, addTipHi = false) {
  const s = scale;
  if (dir === 'left') {
    return [
      { ox: 1, oy: 1, len: 6.2 * s, ang: 78, droop: 0.6 * s, belly: true, tone: loTone, brightTop: false },
      { ox: 0, oy: 1, len: 7.4 * s, ang: 112, droop: 1.0 * s, belly: true, tone: midTone, brightTop: false },
      { ox: -1, oy: 0, len: 8.2 * s, ang: 148, droop: 2.4 * s, belly: true, tone: midTone, brightTop: false },
      { ox: -1, oy: -1, len: 7.0 * s, ang: 178, droop: 2.6 * s, belly: true, tone: hiTone, brightTop: addTipHi },
      { ox: 0, oy: -1, len: 5.5 * s, ang: 210, droop: 2.2 * s, belly: false, tone: hiTone, brightTop: addTipHi },
    ];
  }
  if (dir === 'right') {
    return [
      { ox: -1, oy: 1, len: 6.2 * s, ang: 102, droop: 0.6 * s, belly: true, tone: loTone, brightTop: false },
      { ox: 0, oy: 1, len: 7.4 * s, ang: 68, droop: 1.0 * s, belly: true, tone: midTone, brightTop: false },
      { ox: 1, oy: 0, len: 8.2 * s, ang: 32, droop: 2.4 * s, belly: true, tone: midTone, brightTop: false },
      { ox: 1, oy: -1, len: 7.0 * s, ang: 2, droop: 2.6 * s, belly: true, tone: hiTone, brightTop: addTipHi },
      { ox: 0, oy: -1, len: 5.5 * s, ang: -30, droop: 2.2 * s, belly: false, tone: hiTone, brightTop: addTipHi },
    ];
  }
  return [
    { ox: 0, oy: 1, len: 6.5 * s, ang: 88, droop: 0.5 * s, belly: true, tone: loTone, brightTop: false },
    { ox: -1, oy: 1, len: 7.4 * s, ang: 126, droop: 1.6 * s, belly: true, tone: midTone, brightTop: false },
    { ox: 1, oy: 1, len: 7.4 * s, ang: 54, droop: 1.6 * s, belly: true, tone: midTone, brightTop: false },
    { ox: -1, oy: 0, len: 7.6 * s, ang: 162, droop: 2.6 * s, belly: true, tone: hiTone, brightTop: addTipHi },
    { ox: 1, oy: 0, len: 7.6 * s, ang: 18, droop: 2.6 * s, belly: true, tone: hiTone, brightTop: false },
  ];
}

function buildLuyTre() {
  const W = 48, H = 48;
  const p = new Pic(W, H);

  // 1. Nền bóng sâu kín hoàn toàn ở y=8..47
  for (let y = 8; y < H; y++) {
    for (let x = 0; x < W; x++) {
      p.set(x, y, B_BG[0]);
    }
  }

  // 2. Lớp thân tre sâu tít phía sau (B[1], đốt mờ)
  const deepCulms = [
    [[2, 47], [2, 34], [1.5, 22], [1, 12]],
    [[11, 47], [11.5, 35], [12, 23], [13, 13]],
    [[18, 47], [17.5, 34], [17, 22], [16, 11]],
    [[29, 47], [29.5, 34], [30, 22], [31, 12]],
    [[37, 47], [37, 35], [36.5, 23], [36, 13]],
    [[44, 47], [44.5, 34], [45, 22], [46, 12]],
  ];
  for (let i = 0; i < deepCulms.length; i++) {
    drawCulm(p, deepCulms[i], {
      ramp: B_BG, outlineColor: B_BG[0],
      wBase: 2, taperAt: 0.95, nodeStep: 7.0, nodeOffset: 2.5 + (i % 3) * 2.0,
      sheathFrac: 0, darkness: 2, wrapX: true,
    });
  }

  // 3. Ba khóm tre chính (bất đối xứng về mật độ, góc ngả và vị trí thân khô!)
  // Khóm 1 (tâm ~x=7, khóm thấp rậm lá rủ xuống sâu hơn):
  drawCulm(p, [[5.5, 47], [5, 36], [4, 25], [2.5, 15]], {
    ramp: B_BG, outlineColor: B_BG[0],
    wBase: 2, taperAt: 0.78, nodeStep: 6.4, nodeOffset: 3.0, sheathFrac: 0, darkness: 1, wrapX: true,
  });
  drawCulm(p, [[8, 47], [8, 35], [8.5, 24], [9.5, 14]], {
    ramp: B_BG, outlineColor: B_BG[0],
    wBase: 3, thickBaseAt: 0.35, taperAt: 0.80, nodeStep: 6.6, nodeOffset: 5.0, sheathFrac: 0, darkness: 1, wrapX: true,
  });
  // Thân khô vàng 1 (hơi nghiêng trái, màu dịu K[1..2], không quá chói!)
  drawCulm(p, [[13, 47], [12.5, 37], [11.5, 27], [10.5, 18]], {
    ramp: [B[0], K[1], K[1], K[2], K[3], K[3]], outlineColor: B_BG[0],
    wBase: 2, taperAt: 0.82, nodeStep: 6.2, nodeOffset: 3.8, sheathFrac: 0, darkness: 1, wrapX: true,
  });

  // Khóm 2 (tâm ~x=24, khóm CAO và THOÁNG thân nhất):
  drawCulm(p, [[21, 47], [20.5, 34], [19.5, 21], [18, 10]], {
    ramp: B_BG, outlineColor: B_BG[0],
    wBase: 2, taperAt: 0.78, nodeStep: 6.5, nodeOffset: 2.2, sheathFrac: 0, darkness: 1, wrapX: true,
  });
  drawCulm(p, [[24, 47], [24, 33], [24.5, 20], [26, 9]], {
    ramp: B_BG, outlineColor: B_BG[0],
    wBase: 3, thickBaseAt: 0.38, taperAt: 0.80, nodeStep: 6.6, nodeOffset: 4.6, sheathFrac: 0, darkness: 1, wrapX: true,
  });
  drawCulm(p, [[27.5, 47], [28, 34], [29, 22], [30.5, 12]], {
    ramp: B_BG, outlineColor: B_BG[0],
    wBase: 2, taperAt: 0.78, nodeStep: 6.2, nodeOffset: 3.2, sheathFrac: 0, darkness: 1, wrapX: true,
  });
  // Một thân xanh mảnh giữa khóm 2 & 3 (x=34)
  drawCulm(p, [[34, 47], [34.5, 35], [35, 23], [36, 13]], {
    ramp: B_BG, outlineColor: B_BG[0],
    wBase: 2, taperAt: 0.75, nodeStep: 6.0, nodeOffset: 4.8, sheathFrac: 0, darkness: 1, wrapX: true,
  });

  // Khóm 3 (tâm ~x=44..47 vắt qua mép nối x=47 <-> x=0, cao vừa):
  drawCulm(p, [[40.5, 47], [40, 35], [39.5, 23], [38.5, 13]], {
    ramp: B_BG, outlineColor: B_BG[0],
    wBase: 2, taperAt: 0.78, nodeStep: 6.4, nodeOffset: 5.4, sheathFrac: 0, darkness: 1, wrapX: true,
  });
  // Thân khô vàng 2 (nằm sâu hơn bên phải ở x=43 -> 44, mỏng & tối hơn thân khô 1 để phá nhịp lặp!)
  drawCulm(p, [[43, 47], [43.5, 37], [44, 27], [45, 19]], {
    ramp: [B[0], K[1], K[1], K[2], K[2], K[3]], outlineColor: B_BG[0],
    wBase: 2, taperAt: 0.75, nodeStep: 6.5, nodeOffset: 2.0, sheathFrac: 0, darkness: 1, wrapX: true,
  });
  drawCulm(p, [[46, 47], [46.5, 34], [47, 21], [48.5, 11]], {
    ramp: B_BG, outlineColor: B_BG[0],
    wBase: 3, thickBaseAt: 0.35, taperAt: 0.80, nodeStep: 6.6, nodeOffset: 3.2, sheathFrac: 0, darkness: 1, wrapX: true,
  });

  // 4. Bẹ gốc ôm dọc chân thân (y=43..47) + vài lá khô rụng mảnh (không tạo vệt gạch nâu!)
  const sheaths = [
    [7, 44, 4], [23, 44, 4], [45, 44, 4],
  ];
  for (const [sx, sy, sh] of sheaths) {
    for (let dy = 0; dy < sh; dy++) {
      const y = sy + dy;
      const w = dy >= 2 ? 3 : 2;
      for (let dx = 0; dx < w; dx++) {
        const x = (sx + dx) % W;
        p.set(x, y, dx === 0 && dy < 2 ? K_BG[2] : K_BG[1]);
      }
    }
  }
  // Lá tre khô rụng mỏng lác đác sát đất (chỉ vài sợi mảnh 2-3px)
  const fallen = [[2, 46], [15, 47], [20, 46], [31, 47], [37, 46], [42, 47]];
  for (const [lx, ly] of fallen) {
    p.set(lx % W, ly, K_BG[2]);
    p.set((lx + 1) % W, ly, K_BG[3]);
    p.set((lx + 2) % W, Math.min(47, ly + 1), K_BG[1]);
  }

  // 5. Lớp đệm tán lá tối (B[1]/B[2]) lượn cao thấp theo 3 khóm (KHÔNG đều nhau!)
  const pads = [
    [7, 14, 6.5, 4.5, 1], [15, 15, 6.0, 4.0, 1],
    [24, 10, 7.5, 4.8, 1], [33, 13, 6.5, 4.2, 1],
    [44, 12, 7.0, 4.5, 1],
    [8, 12, 5.0, 3.2, 2], [24, 8, 6.0, 3.8, 2], [45, 10, 5.5, 3.4, 2],
  ];
  for (const [cx, cy, rx, ry, tone] of pads) {
    drawLeafMass(p, cx, cy, rx, ry, tone, { wrapX: true });
  }

  // 6. Các chùm lá tre nhọn rủ tầng giữa — rủ cao thấp khác nhau rõ rệt để phá đường ngang giữa tán và thân!
  const midSprays = [
    [4, 17, 'left', 0.94, 2, 2, 1],
    [12, 19, 'right', 0.92, 2, 2, 1],  // Khóm 1 rủ thấp xuống y~26-27
    [20, 14, 'left', 0.88, 2, 2, 1],   // Khóm 2 cao thoáng lộ thân dài
    [30, 15, 'right', 0.90, 2, 2, 1],
    [38, 17, 'left', 0.92, 2, 2, 1],   // Khóm 3 rủ tầm trung
    [46, 16, 'right', 0.92, 2, 2, 1],
  ];
  for (const [sx, sy, dir, sc, h, m, l] of midSprays) {
    drawLeafFan(p, sx, sy, hedgeSpray(dir, sc, h, m, l, false), {
      ramp: B_BG, outlineColor: B_BG[0], wrapX: true,
    });
  }

  // 7. Đường đỉnh ngọn tre (y=1..12): ba khóm có độ cao & hướng nghiêng tự nhiên khác nhau!
  const topSprays = [
    // Khóm 1 (thấp nhất, đỉnh ~y=5, nghiêng trái nhẹ)
    [7, 7, 'left', 0.94, 3, 2, 1, false],
    [14, 9, 'right', 0.88, 3, 2, 1, false],
    // Khóm 2 (CAO NHẤT, vươn tới y=1..2 với 1 ngọn cong rủ sang phải mềm mại!)
    [23, 3, 'right', 1.02, 3, 2, 1, true],
    [20, 6, 'left', 0.92, 3, 2, 1, false],
    [32, 7, 'right', 0.92, 3, 2, 1, false],
    // Khóm 3 (trung-cao ~y=3..4, vắt qua mép x=47 <-> x=0, nghiêng trái tự nhiên)
    [40, 8, 'left', 0.90, 3, 2, 1, false],
    [46, 4.5, 'left', 0.98, 3, 2, 1, true],
    [1, 7, 'right', 0.86, 3, 2, 1, false],
  ];
  for (const [sx, sy, dir, sc, h, m, l, hi] of topSprays) {
    drawLeafFan(p, sx, sy, hedgeSpray(dir, sc, h, m, l, hi), {
      ramp: B_BG, outlineColor: B_BG[0], wrapX: true,
    });
  }

  // 8. Chùm lá rủ sâu ở khóm 1 (y=23..28) và khóm 3 (y=22..26) để rèm tán nhấp nhô tự nhiên
  drawLeafFan(p, 9, 23, [
    { ox: 0, oy: 0, len: 5.8, ang: 52, droop: 1.4, belly: true, tone: 2, brightTop: false },
    { ox: -1, oy: 0, len: 5.5, ang: 108, droop: 0.6, belly: false, tone: 1, brightTop: false },
  ], { ramp: B_BG, outlineColor: B_BG[0], wrapX: true });
  drawLeafFan(p, 43, 21, [
    { ox: 0, oy: 0, len: 5.6, ang: 132, droop: 1.4, belly: true, tone: 2, brightTop: false },
    { ox: 1, oy: 0, len: 5.0, ang: 78, droop: 0.6, belly: false, tone: 1, brightTop: false },
  ], { ramp: B_BG, outlineColor: B_BG[0], wrapX: true });

  // Kiểm tra y=8..39 kín hoàn toàn
  let holes = 0;
  for (let y = 8; y <= 39; y++) {
    for (let x = 0; x < W; x++) {
      if (!p.get(x, y)) holes++;
    }
  }
  if (holes > 0) console.warn(`WARNING: ${holes} transparent pixels in y=8..39!`);

  return p;
}

const outPath = path.join(__dirname, '../../game/art/luy_tre.png');
buildLuyTre().save(outPath);
console.log('Saved', outPath);
