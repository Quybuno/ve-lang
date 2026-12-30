// Vẽ game/art/bui_tre.3.png (48x62):
// Vòng 3:
// - Thu gọn đầu cánh phải vào trong khung (x<=45, hoàn toàn không chạm mép).
// - Thêm lá tre nhỏ nhọn 4..5px mọc so le ở đoạn cần câu trên hai cánh chính và đầu ngọn thân sau bgRight (bỏ nét trơ như râu).
// - Chấm nhẹ 1 lá sáng nhỏ trên thân non thấp ở giữa cho nổi lớp mà vẫn giữ lòng chữ V thoáng rộng rõ nét.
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
      droop: s.droop ?? 1.2,
      tone: s.tone ?? 3,
      full: s.full ?? false,
      hi: s.hi ?? true,
      slim: s.slim ?? false,
    };
  });
  drawCleanSprig(p, leaves, { ramp, outlineColor });
}

function buildBuiTre3() {
  const W = 48, H = 62;
  const p = new Pic(W, H);

  // 1. Bóng đổ tiếp đất rộng cân giữa đáy
  drawGroundShadow(p, 24.0, 58.5, 13.8, 2.2, C[2]);

  // 2. Thân tre lớp sau hai cánh V (tách độ cao rõ khỏi thân chính, ngọn cong rủ mềm có lá bóng so le)
  const bgLeft = drawBambooCulm(p, [[21.5, 58], [17, 42], [12.5, 27], [6, 26]], {
    wBase: 2, taper2At: 0.44, taper1At: 0.68, whipAt: 0.83,
    nodeStep: 6.4, nodeOffset: 4.5, darkness: 1, sheathFrac: 0.14,
  });
  const bgRight = drawBambooCulm(p, [[26.5, 58], [31, 39], [35.5, 21], [42, 23]], {
    wBase: 2, taper2At: 0.44, taper1At: 0.68, whipAt: 0.83,
    nodeStep: 6.4, nodeOffset: 3.5, darkness: 1, sheathFrac: 0.14,
  });

  // Lá bóng lớp sau mọc so le hướng ra ngoài (giữ lòng chữ V thoáng, không để đầu ngọn trơ)
  branchOnCulm(p, bgLeft, 0.62, 3.8, 152, 1.2, [
    { t: 0.45, len: 4.2, ang: 122, droop: 1.0, tone: 1, hi: false },
    { t: 0.95, len: 4.0, ang: 148, droop: 1.1, tone: 2, hi: false },
  ]);
  {
    const tip = bgLeft.pointAt(0.90);
    drawCleanSprig(p, [
      { x: tip.x, y: tip.y, len: 3.8, ang: 126, droop: 1.0, tone: 1, slim: true },
    ]);
  }
  branchOnCulm(p, bgRight, 0.60, 3.8, 26, 1.2, [
    { t: 0.45, len: 4.2, ang: 58, droop: 1.0, tone: 1, hi: false },
    { t: 0.95, len: 4.0, ang: 32, droop: 1.1, tone: 2, hi: false },
  ]);
  {
    const a = bgRight.pointAt(0.80);
    const b = bgRight.pointAt(0.94);
    drawCleanSprig(p, [
      { x: a.x, y: a.y, len: 4.2, ang: 56, droop: 1.0, tone: 1, hi: false },
      { x: b.x, y: b.y, len: 3.6, ang: 44, droop: 1.0, tone: 2, slim: true },
    ]);
  }

  // 3. Các thân tre tiền cảnh XÒE CHỮ V RÕ RỆT hai phía, ngọn vót thon 1px cong cần câu bất đối xứng!
  // --- Cánh trái chính: vươn cao (đỉnh y~7) rồi cong cần câu duyên dáng sang trái (4, 16) ---
  const cLeftMain = drawBambooCulm(p, [[21.5, 58], [17.5, 32], [14.5, 1], [4, 16]], {
    wBase: 3, thickBaseAt: 0.13, taper2At: 0.42, taper1At: 0.66, whipAt: 0.80,
    nodeStep: 6.6, nodeOffset: 3.2, sheathFrac: 0.16,
  });
  // --- Cánh trái thấp (y~34..40, bất đối xứng với bên phải) ---
  const cLeftLow = drawBambooCulm(p, [[20, 58], [14.5, 47], [9.5, 36], [4, 39]], {
    wBase: 2, taper2At: 0.44, taper1At: 0.68, whipAt: 0.83,
    nodeStep: 5.8, nodeOffset: 5.0, sheathFrac: 0.15,
  });

  // --- Cánh phải chính: CAO NHẤT CẢ BỘ (đỉnh y=2..3!), vòm cần câu bay vút rồi rủ mềm sang phải (43.5, 13) ---
  const cRightMain = drawBambooCulm(p, [[26.5, 58], [30.5, 22], [34, -14], [43.5, 13]], {
    wBase: 3, thickBaseAt: 0.13, taper2At: 0.38, taper1At: 0.64, whipAt: 0.79,
    nodeStep: 6.6, nodeOffset: 4.0, sheathFrac: 0.16,
  });
  // --- Cánh phải tầm trung (y~26..31, gọn trong khung x<=45) ---
  const cRightMid = drawBambooCulm(p, [[28, 58], [33.5, 43], [38, 27], [43, 31]], {
    wBase: 2, taper2At: 0.44, taper1At: 0.68, whipAt: 0.83,
    nodeStep: 6.0, nodeOffset: 2.2, sheathFrac: 0.15,
  });

  // 4. Thân non xanh ở giữa, thấp hẳn (~y=35) để giữ lòng chữ V thoáng rộng (KHÔNG cành gãy nâu!)
  const cMidYoung = drawBambooCulm(p, [[23.5, 58], [23.5, 49], [24, 41], [27, 36]], {
    wBase: 2, taper2At: 0.46, taper1At: 0.70, whipAt: 0.84,
    nodeStep: 6.0, nodeOffset: 2.8, sheathFrac: 0.14,
  });

  // 5. Gốc tre già chắc khỏe (chụm giữa đáy) + búp măng nhọn + lá khô rụng
  drawGnarledBase(p, [
    { x: 19.5, y: 58.0, rx: 2.2, ry: 1.6, maxY: 59 },
    { x: 22.8, y: 57.5, rx: 2.8, ry: 2.1, maxY: 59 },
    { x: 26.2, y: 57.6, rx: 2.7, ry: 2.0, maxY: 59 },
    { x: 29.0, y: 58.2, rx: 1.9, ry: 1.4, maxY: 59 },
  ], O);
  drawShoot(p, 16.5, 58, 8, -1.2, O, 1.5);
  drawFallenLeaf(p, 11, 58, 1, true);
  drawFallenLeaf(p, 17, 59, 1, false);
  drawFallenLeaf(p, 32, 58, 1, true);
  drawFallenLeaf(p, 29, 59, -1, false);

  // 6. Cành nhỏ & LÁ TRE NHỎ NHỌN (3..6px) MỌC SO LE dọc nửa trên hai cánh V — thoáng rỗng ở giữa!
  // --- Thân non thấp ở giữa: gọn mảnh, thêm 1 lá sáng nhỏ phía trên-trái cho tách lớp ---
  {
    const a = cMidYoung.pointAt(0.68);
    const b = cMidYoung.pointAt(0.84);
    const c = cMidYoung.pointAt(0.96);
    drawCleanSprig(p, [
      { x: a.x, y: a.y, len: 3.8, ang: 144, droop: 1.0, tone: 4 },
      { x: b.x, y: b.y, len: 4.0, ang: 36, droop: 1.1, tone: 3 },
      { x: c.x, y: c.y, len: 3.5, ang: 58, droop: 0.9, tone: 2, slim: true },
    ]);
  }

  // --- Cánh trái chính (cLeftMain): đón nắng trên-trái, lá bay thoáng về phía trái ---
  branchOnCulm(p, cLeftMain, 0.44, 4.0, 152, 1.2, [
    { t: 0.38, len: 4.4, ang: 124, droop: 1.1, tone: 3 },
    { t: 0.92, len: 4.6, ang: 156, droop: 1.3, tone: 4 },
  ]);
  {
    const pIn = cLeftMain.pointAt(0.58);
    drawCleanSprig(p, [
      { x: pIn.x, y: pIn.y, len: 4.0, ang: 48, droop: 1.0, tone: 2, hi: false },
    ]);
  }
  // Dọc đoạn cong cần câu trái (0.68..0.97): lá so le đầy đặn tự nhiên mà vẫn hở nền thoáng!
  branchOnCulm(p, cLeftMain, 0.67, 4.2, 174, 1.3, [
    { t: 0.32, len: 4.8, ang: 138, droop: 1.2, tone: 4, full: true },
    { t: 0.88, len: 4.4, ang: 162, droop: 1.3, tone: 4 },
  ]);
  {
    const a = cLeftMain.pointAt(0.79);
    const b = cLeftMain.pointAt(0.88);
    const c = cLeftMain.pointAt(0.96);
    drawCleanSprig(p, [
      { x: a.x, y: a.y, len: 4.6, ang: 120, droop: 1.0, tone: 3, full: true },
      { x: b.x, y: b.y, len: 4.4, ang: 146, droop: 1.2, tone: 3 },
      { x: c.x, y: c.y, len: 3.6, ang: 126, droop: 1.0, tone: 2, slim: true },
    ]);
  }

  // --- Cánh trái thấp (cLeftLow): gọn mảnh, rủ lệch trái ---
  branchOnCulm(p, cLeftLow, 0.56, 3.6, 156, 1.1, [
    { t: 0.42, len: 4.2, ang: 128, droop: 1.0, tone: 3 },
    { t: 0.94, len: 4.2, ang: 158, droop: 1.2, tone: 4 },
  ]);
  {
    const a = cLeftLow.pointAt(0.80);
    const b = cLeftLow.pointAt(0.96);
    drawCleanSprig(p, [
      { x: a.x, y: a.y, len: 4.0, ang: 132, droop: 1.0, tone: 3 },
      { x: b.x, y: b.y, len: 3.6, ang: 118, droop: 1.0, tone: 2, slim: true },
    ]);
  }

  // --- Cánh phải chính (cRightMain): CAO NHẤT, vòm cần câu thoáng vút lên y=2..3 rồi rủ phải (giữ x<=45!) ---
  branchOnCulm(p, cRightMain, 0.44, 4.0, 22, 1.2, [
    { t: 0.38, len: 4.4, ang: 56, droop: 1.0, tone: 2, hi: false },
    { t: 0.92, len: 4.6, ang: 28, droop: 1.2, tone: 3 },
  ]);
  {
    const pIn = cRightMain.pointAt(0.56);
    drawCleanSprig(p, [
      { x: pIn.x, y: pIn.y, len: 4.2, ang: 136, droop: 1.0, tone: 3 },
    ]);
  }
  // Sống vòm cao nhất và cần câu phải (0.65..0.97): lá so le đầy đặn tự nhiên, rủ chéo mềm!
  {
    const p1 = cRightMain.pointAt(0.65);
    const p2 = cRightMain.pointAt(0.74);
    drawCleanSprig(p, [
      { x: p1.x, y: p1.y, len: 4.8, ang: -6, droop: 1.4, tone: 4, full: true },
      { x: p2.x, y: p2.y, len: 4.6, ang: 26, droop: 1.3, tone: 3 },
    ]);
  }
  {
    const a = cRightMain.pointAt(0.81);
    const b = cRightMain.pointAt(0.89);
    const c = cRightMain.pointAt(0.96);
    drawCleanSprig(p, [
      { x: a.x, y: a.y, len: 4.8, ang: 62, droop: 0.9, tone: 2, full: true, hi: false },
      { x: b.x, y: b.y, len: 4.2, ang: 40, droop: 1.2, tone: 3 },
      { x: c.x, y: c.y, len: 3.6, ang: 68, droop: 0.9, tone: 2, slim: true },
    ]);
  }

  // --- Cánh phải tầm trung (cRightMid): xòe rộng sang phải, thoáng nền, giữ x<=45 ---
  branchOnCulm(p, cRightMid, 0.52, 3.8, 18, 1.2, [
    { t: 0.40, len: 4.2, ang: 56, droop: 1.0, tone: 2, hi: false },
    { t: 0.92, len: 4.2, ang: 30, droop: 1.2, tone: 3 },
  ]);
  {
    const a = cRightMid.pointAt(0.78);
    const b = cRightMid.pointAt(0.94);
    drawCleanSprig(p, [
      { x: a.x, y: a.y, len: 4.4, ang: 64, droop: 0.9, tone: 2, hi: false },
      { x: b.x, y: b.y, len: 3.6, ang: 58, droop: 0.9, tone: 2, slim: true },
    ]);
  }

  return p;
}

const outPath = path.join(__dirname, '../../game/art/bui_tre.3.png');
buildBuiTre3().save(outPath);
console.log('Saved', outPath);
