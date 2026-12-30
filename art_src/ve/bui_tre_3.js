// Vẽ game/art/bui_tre.3.png (48x62):
// Bụi cao nhất, xòe chữ V hai phía, giữa rỗng, một cành gãy rủ xuống.
// Vòng 3: không chạm mép (x: 1..46), hai cánh chữ V cong vút cần câu bất đối xứng tự nhiên,
// cành gãy vươn dọc mép trong cánh trái rồi gãy gập rõ góc nhọn rủ sang khoảng rỗng giữa V (có khe cỏ thoáng tách biệt thân và cành gãy!).
const path = require('path');
const {
  Pic, B, K, C, O,
  drawCulm, drawLeafFan,
  drawShoot, drawGnarledBase, drawGroundShadow, drawFallenLeaf,
} = require('./tre_lib.js');

function buildBuiTre3() {
  const W = 48, H = 62;
  const p = new Pic(W, H);

  // 1. Bóng đổ tiếp đất rộng cân giữa đáy (x=24, y: 57..60, chừa y=61 trống)
  drawGroundShadow(p, 24.0, 58.5, 13.8, 2.2, C[2]);

  // 2. Lớp lá bóng phía sau ở hai cánh V (chừa khoảng giữa RỖNG sâu)
  drawLeafFan(p, 12, 16, [
    { ox: 0, oy: 0, len: 6.2, ang: 150, droop: 2.2, belly: true, tone: 2, brightTop: false },
    { ox: 0, oy: 1, len: 5.0, ang: 112, droop: 1.0, belly: false, tone: 1, brightTop: false },
  ]);
  drawLeafFan(p, 36, 13, [
    { ox: 0, oy: 0, len: 6.2, ang: 30, droop: 2.2, belly: true, tone: 2, brightTop: false },
    { ox: 0, oy: 1, len: 5.2, ang: 68, droop: 1.0, belly: false, tone: 1, brightTop: false },
  ]);

  // 3. Thân tre lớp sau hai cánh V (tối hơn 1 bậc)
  drawCulm(p, [[22, 58], [18, 41], [14, 25], [8, 17]], {
    wBase: 2, taperAt: 0.50, nodeStep: 6.4, nodeOffset: 4.5, darkness: 1, sheathFrac: 0.14,
  });
  drawCulm(p, [[26, 58], [30, 40], [34, 24], [40, 15]], {
    wBase: 2, taperAt: 0.50, nodeStep: 6.4, nodeOffset: 3.5, darkness: 1, sheathFrac: 0.14,
  });

  // 4. Các thân tre tiền cảnh XÒE CHỮ V RÕ RỆT hai phía, ngọn cong cần câu uyển chuyển, bất đối xứng!
  // --- Cánh trái: uốn vòm duyên dáng tỏa sang trái ---
  drawCulm(p, [[21.5, 58], [17, 36], [14, 12], [4.5, 11]], {
    wBase: 3, thickBaseAt: 0.13, taperAt: 0.52, nodeStep: 6.6, nodeOffset: 3.2, sheathFrac: 0.16,
  });
  // Thân trái thấp hơn (y=35, bất đối xứng với bên phải!)
  drawCulm(p, [[20, 58], [14.5, 47], [10, 38], [6.5, 35]], {
    wBase: 2, taperAt: 0.48, nodeStep: 5.8, nodeOffset: 5.0, sheathFrac: 0.15,
  });

  // --- Cánh phải: CAO NHẤT bụi (đỉnh y=2..3!), cong vút cần câu đổ sang phải ---
  drawCulm(p, [[26.5, 58], [30.5, 34], [33.5, 5], [43.5, 9]], {
    wBase: 3, thickBaseAt: 0.13, taperAt: 0.52, nodeStep: 6.6, nodeOffset: 4.0, sheathFrac: 0.16,
  });
  // Thân phải tầm trung (y=26, cao hơn thân thấp bên trái cho dáng sinh động!)
  drawCulm(p, [[28, 58], [33.5, 43], [38, 30], [42.5, 26]], {
    wBase: 2, taperAt: 0.48, nodeStep: 6.0, nodeOffset: 2.2, sheathFrac: 0.15,
  });

  // 5. CÀNH TRE GÃY RỦ XUỐNG — nổi bật trong khoảng rỗng chữ V với khe cỏ rõ giữa thân đứng và phần gãy rủ!
  // Thân mọc sát mép trong cánh trái vươn lên đến chỗ gãy ở (19, 23)
  drawCulm(p, [[22.5, 58], [21.5, 44], [20.5, 33], [19, 23]], {
    wBase: 2, taperAt: 0.62, nodeStep: 6.0, nodeOffset: 2.8, sheathFrac: 0.14,
  });
  // Đoạn gãy gập góc nhọn vắt ngang vào lòng chữ V rồi rủ xuống tự do ở (27.5, 38):
  // Khoảng giữa x=21..25, y=27..42 là NỀN CỎ TRỐNG -> bóng đen đọc ra ngay nét gãy gập!
  drawCulm(p, [[19, 23], [24, 24], [27, 30], [27.5, 38]], {
    ramp: B, outlineColor: B[0],
    wBase: 1, taperAt: 0, nodeStep: 5.5, nodeOffset: 3.0, sheathFrac: 0,
  });
  // Vết gãy xước lộ lõi vàng sáng + 1 mảnh xước chỉa lên ở (19, 22)
  p.set(19, 22, K[5]);
  p.set(18, 22, O);
  p.set(19, 23, K[4]);
  p.set(20, 23, K[5]);
  // Chùm lá vàng úa rủ thõng thẳng xuống từ đầu cành gãy ở (27.5, 38)
  drawLeafFan(p, 27.5, 38, [
    { ox: -1, oy: 0, len: 5.5, ang: 112, droop: 0.8, belly: false, tone: 3, brightTop: false },
    { ox: 0, oy: 1, len: 6.5, ang: 88, droop: 0.3, belly: true, tone: 2, brightTop: false },
    { ox: 1, oy: 0, len: 5.2, ang: 62, droop: 0.9, belly: false, tone: 4, brightTop: true },
  ], { ramp: K, outlineColor: O });

  // 6. Gốc tre già chắc khỏe (chụm giữa đáy x=19..29) + búp măng nhỏ + lá khô rụng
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

  // 7. Chùm lá tre nhọn rủ hai cánh chữ V (xòe duyên dáng theo đường cong cần câu, x: 1..46!)
  // --- Cánh trái ---
  // Chùm sống vòm trái (xòe ngang-rủ trái, đón sáng trên-trái)
  drawLeafFan(p, 12.5, 9.5, [
    { ox: -1, oy: 0, len: 7.4, ang: 170, droop: 3.0, belly: true, tone: 4, brightTop: true },
    { ox: -1, oy: 1, len: 7.0, ang: 140, droop: 2.4, belly: true, tone: 3, brightTop: false },
    { ox: 0, oy: -1, len: 5.0, ang: 215, droop: 2.2, belly: false, tone: 4, brightTop: true },
    { ox: 0, oy: 1, len: 5.5, ang: 105, droop: 0.8, belly: false, tone: 2, brightTop: false },
  ]);
  // Chùm đầu cần câu rủ trái (giữ x >= 2!)
  drawLeafFan(p, 6.5, 14, [
    { ox: 0, oy: 1, len: 7.2, ang: 108, droop: 0.8, belly: true, tone: 3, brightTop: false },
    { ox: -1, oy: 0, len: 4.4, ang: 152, droop: 1.8, belly: false, tone: 4, brightTop: true },
    { ox: 1, oy: 1, len: 5.4, ang: 80, droop: 0.5, belly: false, tone: 2, brightTop: false },
  ]);
  // Chùm ngọn trái thấp (giữ x >= 2)
  drawLeafFan(p, 7.5, 35, [
    { ox: 0, oy: 0, len: 4.6, ang: 154, droop: 1.8, belly: false, tone: 4, brightTop: true },
    { ox: 0, oy: 1, len: 5.8, ang: 114, droop: 0.9, belly: true, tone: 3, brightTop: false },
    { ox: 1, oy: 1, len: 4.6, ang: 82, droop: 0.5, belly: false, tone: 2, brightTop: false },
  ]);

  // --- Cánh phải (cao nhất, vòm cong cần câu rộng sang phải) ---
  drawLeafFan(p, 35, 5, [
    { ox: 0, oy: -1, len: 5.5, ang: -26, droop: 2.4, belly: false, tone: 4, brightTop: true },
    { ox: 1, oy: 0, len: 7.6, ang: 8, droop: 3.0, belly: true, tone: 4, brightTop: false },
    { ox: 1, oy: 1, len: 7.2, ang: 40, droop: 2.4, belly: true, tone: 3, brightTop: false },
    { ox: 0, oy: 1, len: 5.6, ang: 78, droop: 0.8, belly: false, tone: 2, brightTop: false },
  ]);
  // Chùm đầu cần câu rủ phải-trên (giữ x <= 45!)
  drawLeafFan(p, 41, 11, [
    { ox: 0, oy: 1, len: 7.4, ang: 82, droop: 0.6, belly: true, tone: 2, brightTop: false },
    { ox: 1, oy: 0, len: 4.8, ang: 46, droop: 1.8, belly: true, tone: 3, brightTop: false },
    { ox: -1, oy: 1, len: 5.4, ang: 112, droop: 0.8, belly: false, tone: 2, brightTop: false },
    { ox: 0, oy: -1, len: 4.2, ang: 12, droop: 1.8, belly: false, tone: 4, brightTop: true },
  ]);
  // Chùm ngọn phải tầng giữa (giữ x <= 45!)
  drawLeafFan(p, 41, 26, [
    { ox: 0, oy: 1, len: 6.2, ang: 86, droop: 0.5, belly: false, tone: 2, brightTop: false },
    { ox: 1, oy: 0, len: 4.6, ang: 48, droop: 1.6, belly: true, tone: 3, brightTop: false },
    { ox: 0, oy: -1, len: 4.0, ang: 16, droop: 2.0, belly: false, tone: 3, brightTop: true },
  ]);

  return p;
}

const outPath = path.join(__dirname, '../../game/art/bui_tre.3.png');
buildBuiTre3().save(outPath);
console.log('Saved', outPath);
