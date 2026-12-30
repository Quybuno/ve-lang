// Vẽ game/art/bui_tre.png (44x58):
// Vòng 4:
// - Mở bỏ vòng khuyên khép kín ở đỉnh vòm cMain1 (để đầu cần câu vút cao lên y=4..5 rồi rủ thoáng sang phải).
// - Nắn lại đường cong thân tre vàng khô bên trái mềm mại tự nhiên, bỏ góc gãy khấp khiểng.
// - Nới thoáng khe nền giữa thân chính ở đoạn giữa để silhouette tách thân, tách lá sắc nét như tre làng Bắc Bộ.
const path = require('path');
const {
  Pic, B, K, C, O,
  drawBambooCulm, drawCurvedTwig, drawCleanSprig,
  drawShoot, drawGnarledBase, drawGroundShadow, drawFallenLeaf,
} = require('./tre_lib.js');

function branchOnCulm(p, culm, frac, twigLen, twigAng, twigDroop, leafSpecs, opts = {}) {
  const { ramp = B, outlineColor = null } = opts;
  const outCol = outlineColor || ramp[0];
  const origin = culm.pointAt(frac);
  const tw = drawCurvedTwig(p, origin.x, origin.y, twigLen, twigAng, twigDroop, outCol);
  const leaves = leafSpecs.map(s => {
    const pt = tw.pointAt(s.t);
    return {
      x: pt.x + (s.ox || 0),
      y: pt.y + (s.oy || 0),
      len: s.len,
      ang: s.ang,
      droop: s.droop ?? 1.2,
      tone: s.tone ?? 3,
      full: s.full ?? false,
      hi: s.hi ?? true,
      slim: s.slim ?? false,
    };
  });
  drawCleanSprig(p, leaves, { ramp, outlineColor });
}

function buildBuiTre() {
  const W = 44, H = 58;
  const p = new Pic(W, H);

  // 1. Bóng đổ tiếp đất gọn rõ
  drawGroundShadow(p, 20.5, 54.5, 13.0, 2.2, C[2]);

  // 2. Lớp thân tre sau (tối hơn 1 bậc) — tạo chiều sâu sum suê dưới vòm
  const bgLeft = drawBambooCulm(p, [[17.5, 53], [15.5, 34], [13.5, 18], [9, 12]], {
    wBase: 2, taper2At: 0.42, taper1At: 0.68, whipAt: 0.84,
    nodeStep: 6.4, nodeOffset: 4.0, darkness: 1, sheathFrac: 0.14,
  });
  const bgRight = drawBambooCulm(p, [[22.5, 53], [24, 27], [28.5, 7], [37.5, 15]], {
    wBase: 2, taper2At: 0.42, taper1At: 0.66, whipAt: 0.82,
    nodeStep: 6.4, nodeOffset: 5.0, darkness: 1, sheathFrac: 0.14,
  });

  // Lá bóng lớp sau mọc so le (tông trầm B[1..2] đồng điệu luy_tre.png)
  branchOnCulm(p, bgRight, 0.52, 4.4, 20, 1.3, [
    { t: 0.35, len: 4.4, ang: 56, droop: 1.0, tone: 1, full: true, hi: false },
    { t: 0.90, len: 4.2, ang: 34, droop: 1.3, tone: 2, hi: false },
  ]);
  branchOnCulm(p, bgRight, 0.72, 4.2, 26, 1.4, [
    { t: 0.38, len: 4.6, ang: 62, droop: 1.0, tone: 1, hi: false },
    { t: 0.92, len: 4.0, ang: 40, droop: 1.2, tone: 2, hi: false },
  ]);

  // 3. Thân tre vàng khô nổi bật ở sườn trái: uốn cong mềm sang trái, vót thon 1px cùng vài lá khô mảnh
  const dryCulm = drawBambooCulm(p, [[15, 53], [12.5, 39], [9.5, 25], [3.5, 23]], {
    ramp: K, outlineColor: O,
    wBase: 2, taper2At: 0.52, taper1At: 0.76, whipAt: 0.88,
    nodeStep: 6.0, nodeOffset: 3.0, sheathFrac: 0,
  });
  branchOnCulm(p, dryCulm, 0.68, 3.4, 146, 1.2, [
    { t: 0.45, len: 3.8, ang: 122, droop: 0.9, tone: 3, hi: false },
    { t: 0.95, len: 3.8, ang: 146, droop: 1.1, tone: 4, hi: false },
  ], { ramp: K, outlineColor: O });

  // 4. Các thân tre tươi tiền cảnh: chụm gốc, vót thon 1px và CONG rủ cần câu đổ sang phải!
  // Thân chính #1: cao vút bề thế (đỉnh vòm y~4..5!), uốn vòng cung mềm rồi rủ cần câu xuống (39.5, 14)
  const cMain1 = drawBambooCulm(p, [[19, 54], [17.5, 15], [24, -10], [39.5, 14]], {
    wBase: 3, thickBaseAt: 0.14, taper2At: 0.40, taper1At: 0.66, whipAt: 0.82,
    nodeStep: 6.5, nodeOffset: 3.2, sheathFrac: 0.15,
  });
  // Thân chính #2: vươn cao vừa rồi vươn xa nhất sang phải ở tầng giữa (41.5, 26)
  const cMain2 = drawBambooCulm(p, [[21, 54], [22.5, 32], [29.5, 11], [41.5, 26]], {
    wBase: 2, taper2At: 0.44, taper1At: 0.68, whipAt: 0.84,
    nodeStep: 6.4, nodeOffset: 5.4, sheathFrac: 0.16,
  });
  // Thân chính #3: nhánh thấp gọn bên phải-dưới (xòe nhẹ tới 37.5, 37)
  const cMain3 = drawBambooCulm(p, [[23, 54], [26.5, 42], [31.5, 32], [37.5, 37]], {
    wBase: 2, taper2At: 0.46, taper1At: 0.70, whipAt: 0.84,
    nodeStep: 5.8, nodeOffset: 2.6, sheathFrac: 0.15,
  });
  // Thân giữ trụ bên trái: vươn thanh cao (đỉnh y~8) rồi cong cần câu nhẹ sang trái (5, 12)
  const cLeft = drawBambooCulm(p, [[17, 54], [15.5, 28], [14.5, 4], [5, 12]], {
    wBase: 2, taper2At: 0.44, taper1At: 0.68, whipAt: 0.83,
    nodeStep: 6.2, nodeOffset: 4.5, sheathFrac: 0.15,
  });

  // 5. Gốc tre già sần, bẹ, búp măng nhọn & lá khô rụng quanh gốc
  drawGnarledBase(p, [
    { x: 14.5, y: 54.0, rx: 2.1, ry: 1.6, maxY: 55 },
    { x: 18.0, y: 53.6, rx: 2.6, ry: 2.0, maxY: 55 },
    { x: 22.0, y: 53.8, rx: 2.7, ry: 1.8, maxY: 55 },
    { x: 25.0, y: 54.2, rx: 1.8, ry: 1.3, maxY: 55 },
  ], O);
  drawShoot(p, 27, 54, 9, 1.4, O);
  p.set(17, 50, K[4]); p.set(18, 51, K[3]);
  p.set(21, 50, K[3]); p.set(22, 51, K[2]);
  drawFallenLeaf(p, 9, 54, 1, true);
  drawFallenLeaf(p, 13, 55, 1, false);
  drawFallenLeaf(p, 29, 54, 1, true);
  drawFallenLeaf(p, 26, 55, -1, false);

  // 6. Cành nhỏ & LÁ TRE NHỎ NHỌN (3..6px) MỌC SO LE SUỐT NỬA TRÊN THÂN — thoáng hở nền, không khép vòng!
  // --- Thân bên trái (cLeft): đón nắng trên-trái ---
  branchOnCulm(p, cLeft, 0.48, 4.4, 152, 1.2, [
    { t: 0.35, len: 4.6, ang: 126, droop: 1.1, tone: 3 },
    { t: 0.90, len: 4.8, ang: 156, droop: 1.3, tone: 3, full: true },
  ]);
  branchOnCulm(p, cLeft, 0.62, 3.8, 28, 1.2, [
    { t: 0.45, len: 4.0, ang: 58, droop: 1.0, tone: 2, hi: false },
    { t: 0.92, len: 3.8, ang: 34, droop: 1.2, tone: 3 },
  ]);
  branchOnCulm(p, cLeft, 0.74, 4.4, 178, 1.4, [
    { t: 0.30, len: 4.8, ang: 138, droop: 1.2, tone: 4, full: true },
    { t: 0.85, len: 4.4, ang: 162, droop: 1.4, tone: 4 },
  ]);
  {
    const a = cLeft.pointAt(0.88);
    const b = cLeft.pointAt(0.97);
    drawCleanSprig(p, [
      { x: a.x, y: a.y, len: 4.4, ang: 122, droop: 1.0, tone: 3 },
      { x: b.x, y: b.y, len: 3.8, ang: 138, droop: 1.2, tone: 2, slim: true },
    ]);
  }

  // --- Thân chính #1 (cMain1): vòm cao nhất đổ phải, lá rủ thoáng theo chiều cần câu ---
  branchOnCulm(p, cMain1, 0.48, 4.2, -10, 1.2, [
    { t: 0.40, len: 4.4, ang: 48, droop: 1.0, tone: 2, hi: false },
    { t: 0.92, len: 4.6, ang: 24, droop: 1.2, tone: 3 },
  ]);
  branchOnCulm(p, cMain1, 0.57, 4.0, 162, 1.2, [
    { t: 0.38, len: 4.4, ang: 130, droop: 1.1, tone: 3 },
    { t: 0.90, len: 4.2, ang: 156, droop: 1.3, tone: 4 },
  ]);
  // Sống vòm cao nhất (0.67): 2 lá nhỏ bay theo gió phải (không vòng xuống chạm lại thân!)
  {
    const p1 = cMain1.pointAt(0.65);
    const p2 = cMain1.pointAt(0.72);
    drawCleanSprig(p, [
      { x: p1.x, y: p1.y, len: 4.6, ang: -10, droop: 1.4, tone: 4, full: true },
      { x: p2.x, y: p2.y, len: 4.6, ang: 20, droop: 1.4, tone: 3 },
    ]);
  }
  // Đoạn uốn cần câu đổ xuống phải (0.79..0.97): lá rủ chéo mềm so le, lộ rõ đầu vót 1px
  branchOnCulm(p, cMain1, 0.79, 4.2, 34, 1.3, [
    { t: 0.34, len: 4.6, ang: 64, droop: 0.9, tone: 2, full: true, hi: false },
    { t: 0.90, len: 4.4, ang: 40, droop: 1.2, tone: 3 },
  ]);
  {
    const a = cMain1.pointAt(0.89);
    const b = cMain1.pointAt(0.97);
    drawCleanSprig(p, [
      { x: a.x, y: a.y, len: 4.4, ang: 32, droop: 1.3, tone: 3 },
      { x: b.x, y: b.y, len: 4.0, ang: 58, droop: 1.0, tone: 2, slim: true },
    ]);
  }

  // --- Thân chính #2 (cMain2): vòm tầng giữa vươn xa nhất sang phải ---
  branchOnCulm(p, cMain2, 0.48, 4.0, 22, 1.2, [
    { t: 0.38, len: 4.4, ang: 62, droop: 1.0, tone: 2, hi: false },
    { t: 0.90, len: 4.6, ang: 34, droop: 1.3, tone: 3 },
  ]);
  branchOnCulm(p, cMain2, 0.65, 4.4, -4, 1.4, [
    { t: 0.34, len: 4.8, ang: 38, droop: 1.2, tone: 3, full: true },
    { t: 0.88, len: 4.4, ang: 18, droop: 1.4, tone: 3 },
  ]);
  branchOnCulm(p, cMain2, 0.81, 4.0, 44, 1.2, [
    { t: 0.36, len: 4.6, ang: 68, droop: 0.8, tone: 2, hi: false },
    { t: 0.90, len: 4.0, ang: 46, droop: 1.1, tone: 2 },
  ]);
  {
    const tip = cMain2.pointAt(0.95);
    drawCleanSprig(p, [
      { x: tip.x, y: tip.y, len: 3.8, ang: 58, droop: 1.0, tone: 2, slim: true },
    ]);
  }

  // --- Thân chính #3 (cMain3): nhánh thấp gọn bên phải ---
  branchOnCulm(p, cMain3, 0.52, 3.8, 16, 1.2, [
    { t: 0.40, len: 4.2, ang: 56, droop: 1.0, tone: 2, hi: false },
    { t: 0.92, len: 4.2, ang: 30, droop: 1.2, tone: 3 },
  ]);
  {
    const a = cMain3.pointAt(0.78);
    const b = cMain3.pointAt(0.95);
    drawCleanSprig(p, [
      { x: a.x, y: a.y, len: 4.2, ang: 64, droop: 0.9, tone: 2, hi: false },
      { x: b.x, y: b.y, len: 3.8, ang: 52, droop: 1.0, tone: 2, slim: true },
    ]);
  }

  return p;
}

const outPath = path.join(__dirname, '../../game/art/bui_tre.png');
buildBuiTre().save(outPath);
console.log('Saved', outPath);
