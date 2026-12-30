// Vẽ game/art/bui_tre.2.png (40x50):
// Vòng 3:
// - Chuốt lại đường cong đầu ngọn cMain thanh thoát đều tay, bỏ bóng giống đầu chim, để lộ rõ mũi cần câu 1px cong mềm.
// - Tách sạch khe hở giữa cMain, bgCulm và cRight (nâng cRight lên y~12, nắn nhánh phải gọn hơn để không dính nút ở giữa).
// - Mở rộng khe thoáng giữa cLeft và cMain để dáng tre non thưa mảnh và hai búp măng nổi bật rõ nét.
const path = require('path');
const {
  Pic, B, C, O,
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
      droop: s.droop ?? 1.1,
      tone: s.tone ?? 3,
      full: s.full ?? false,
      hi: s.hi ?? true,
      slim: s.slim ?? false,
    };
  });
  drawCleanSprig(p, leaves, { ramp, outlineColor });
}

function buildBuiTre2() {
  const W = 40, H = 50;
  const p = new Pic(W, H);

  // 1. Bóng đổ tiếp đất gọn rõ
  drawGroundShadow(p, 21.0, 46.5, 11.8, 2.0, C[2]);

  // 2. Thân tre non lớp sau (vươn thẳng thanh thoát, hơi ngả trái, ngọn vót 1px)
  const bgCulm = drawBambooCulm(p, [[22, 46], [21.5, 30], [20, 15], [14.5, 10]], {
    wBase: 2, taper2At: 0.36, taper1At: 0.66, whipAt: 0.82,
    nodeStep: 6.2, nodeOffset: 4.5, darkness: 1, sheathFrac: 0.14,
  });
  {
    const a = bgCulm.pointAt(0.84);
    drawCleanSprig(p, [
      { x: a.x, y: a.y, len: 3.8, ang: 136, droop: 1.0, tone: 2, slim: true },
    ]);
  }

  // 3. Ba thân tre non tiền cảnh: vươn gần thẳng, nghiêng lệch trái thanh thoát, đầu vót 1px cong cần câu!
  // Thân chính cao nhất (đỉnh y~4, đường cong cần câu mở rộng đều mềm sang trái tới (5, 9))
  const cMain = drawBambooCulm(p, [[19.5, 46], [18.5, 25], [15.5, 1], [5, 9]], {
    wBase: 2, taper2At: 0.42, taper1At: 0.68, whipAt: 0.82,
    nodeStep: 6.4, nodeOffset: 3.0, sheathFrac: 0.15,
  });
  // Thân mảnh bên trái (tách thoáng khỏi cMain, vươn lệch trái rồi rủ nhẹ tới (3.5, 18))
  const cLeft = drawBambooCulm(p, [[17, 46], [13.5, 34], [9.5, 18], [3.5, 18]], {
    wBase: 2, taper2At: 0.38, taper1At: 0.66, whipAt: 0.82,
    nodeStep: 5.8, nodeOffset: 2.0, sheathFrac: 0.14,
  });
  // Thân mảnh bên phải (vươn gần thẳng, cao tới y~12, tách rõ khe thoáng với thân sau, ngả nhẹ sang trái)
  const cRight = drawBambooCulm(p, [[25, 46], [26.5, 33], [27, 19], [23.5, 12]], {
    wBase: 2, taper2At: 0.38, taper1At: 0.66, whipAt: 0.82,
    nodeStep: 5.8, nodeOffset: 5.2, sheathFrac: 0.14,
  });

  // 4. Gốc tre non + HAI búp măng nhọn sắc nét + lá khô rụng
  drawGnarledBase(p, [
    { x: 18.0, y: 46.2, rx: 1.8, ry: 1.3, maxY: 47 },
    { x: 21.0, y: 46.0, rx: 2.2, ry: 1.5, maxY: 47 },
    { x: 24.0, y: 46.2, rx: 1.8, ry: 1.3, maxY: 47 },
  ], O);
  drawShoot(p, 28, 46, 11, 1.8, O, 2.0);
  drawShoot(p, 13.5, 46, 7, -1.2, O, 1.5);
  drawFallenLeaf(p, 9, 47, 1, true);
  drawFallenLeaf(p, 30, 47, 1, false);
  drawFallenLeaf(p, 19, 47, 1, false);

  // 5. Lá ít, thưa mảnh, nhọn (3..5px) mọc SO LE dọc nửa trên thân — thoáng nền, không dính cục!
  // --- Thân chính (cMain): sáng trên-trái ---
  branchOnCulm(p, cMain, 0.56, 3.6, 156, 1.1, [
    { t: 0.42, len: 4.0, ang: 128, droop: 1.0, tone: 3 },
    { t: 0.94, len: 4.2, ang: 158, droop: 1.2, tone: 4 },
  ]);
  branchOnCulm(p, cMain, 0.66, 3.8, 16, 1.1, [
    { t: 0.42, len: 4.0, ang: 48, droop: 1.0, tone: 2, hi: false },
    { t: 0.94, len: 4.0, ang: 20, droop: 1.2, tone: 3 },
  ]);
  // Dọc đoạn cần câu đỉnh cMain (0.76..0.96): lá mảnh rủ so le, để lộ rõ đường cong mảnh 1px!
  {
    const a = cMain.pointAt(0.75);
    const b = cMain.pointAt(0.86);
    const c = cMain.pointAt(0.96);
    drawCleanSprig(p, [
      { x: a.x, y: a.y, len: 4.4, ang: 148, droop: 1.2, tone: 4 },
      { x: b.x, y: b.y, len: 4.2, ang: 126, droop: 1.0, tone: 3 },
      { x: c.x, y: c.y, len: 3.6, ang: 138, droop: 1.0, tone: 2, slim: true },
    ]);
  }

  // --- Thân bên trái (cLeft): mảnh thưa, tách rõ khe nền ---
  branchOnCulm(p, cLeft, 0.58, 3.6, 158, 1.1, [
    { t: 0.42, len: 4.0, ang: 130, droop: 1.0, tone: 3 },
    { t: 0.94, len: 4.2, ang: 162, droop: 1.2, tone: 4 },
  ]);
  {
    const a = cLeft.pointAt(0.80);
    const b = cLeft.pointAt(0.95);
    drawCleanSprig(p, [
      { x: a.x, y: a.y, len: 4.2, ang: 144, droop: 1.1, tone: 3 },
      { x: b.x, y: b.y, len: 3.6, ang: 126, droop: 1.0, tone: 2, slim: true },
    ]);
  }

  // --- Thân bên phải (cRight): tách thoáng khỏi cMain, lá vươn nhẹ sang phải ---
  branchOnCulm(p, cRight, 0.56, 4.0, 20, 1.2, [
    { t: 0.40, len: 4.4, ang: 56, droop: 1.0, tone: 2, hi: false },
    { t: 0.92, len: 4.4, ang: 28, droop: 1.2, tone: 3 },
  ]);
  branchOnCulm(p, cRight, 0.76, 3.8, 14, 1.2, [
    { t: 0.42, len: 4.2, ang: 46, droop: 1.1, tone: 3 },
    { t: 0.94, len: 3.8, ang: 22, droop: 1.2, tone: 3, slim: true },
  ]);
  {
    const tip = cRight.pointAt(0.94);
    drawCleanSprig(p, [
      { x: tip.x, y: tip.y, len: 3.8, ang: 142, droop: 1.0, tone: 3, slim: true },
    ]);
  }

  return p;
}

const outPath = path.join(__dirname, '../../game/art/bui_tre.2.png');
buildBuiTre2().save(outPath);
console.log('Saved', outPath);
