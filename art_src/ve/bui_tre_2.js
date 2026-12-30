// Vẽ game/art/bui_tre.2.png (40x50):
// Bụi non thưa, thân mảnh vươn gần thẳng, lệch trái, có một hai búp măng nhọn ở gốc, lá ít.
// Vòng 3: búp măng thuôn nhọn mượt sắc nét, bỏ nhánh thừa lạc lõng, thân thưa đều có khe thoáng,
// độ nghiêng lệch trái thanh thoát, bóng cỏ gọn đẹp.
const path = require('path');
const {
  Pic, B, K, C, O,
  drawCulm, drawLeafFan,
  drawShoot, drawGnarledBase, drawGroundShadow, drawFallenLeaf,
} = require('./tre_lib.js');

function buildBuiTre2() {
  const W = 40, H = 50;
  const p = new Pic(W, H);

  // 1. Bóng đổ tiếp đất gọn rõ (y: 45..48, chừa y=49 trống)
  drawGroundShadow(p, 21.0, 46.5, 11.8, 2.0, C[2]);

  // 2. Thân tre non phía sau (mảnh, vươn thẳng hơi nghiêng trái)
  drawCulm(p, [[22.5, 46], [22, 32], [20, 19], [16.5, 9]], {
    wBase: 2, taperAt: 0.42, nodeStep: 6.2, nodeOffset: 4.5, darkness: 1, sheathFrac: 0.14,
  });

  // 3. Ba thân tre non tiền cảnh: thân mảnh, vươn gần thẳng và lệch trái rõ ràng, có khe hở giữa thân!
  // Thân chính cao nhất (vươn thẳng thanh thoát, ngọn uốn mềm sang trái)
  drawCulm(p, [[19.5, 46], [18, 29], [15.5, 13], [11.5, 4]], {
    wBase: 2, taperAt: 0.52, nodeStep: 6.4, nodeOffset: 3.0, sheathFrac: 0.15,
  });
  // Thân mảnh bên trái (nghiêng lệch trái thanh thoát, hở hẳn với thân chính)
  drawCulm(p, [[17, 46], [14, 34], [11, 23], [7, 15]], {
    wBase: 2, taperAt: 0.42, nodeStep: 5.8, nodeOffset: 2.0, sheathFrac: 0.14,
  });
  // Thân mảnh bên phải (vươn gần thẳng, ngọn hơi nghiêng nhẹ trái đồng điệu với cả bụi)
  drawCulm(p, [[24.5, 46], [25.5, 34], [25.5, 24], [23.5, 17]], {
    wBase: 2, taperAt: 0.42, nodeStep: 5.8, nodeOffset: 5.2, sheathFrac: 0.14,
  });

  // 4. Gốc tre non nhỏ gọn + HAI búp măng hình nón sắc nhọn ở gốc!
  drawGnarledBase(p, [
    { x: 18.0, y: 46.2, rx: 1.8, ry: 1.3, maxY: 47 },
    { x: 21.0, y: 46.0, rx: 2.2, ry: 1.5, maxY: 47 },
    { x: 24.0, y: 46.2, rx: 1.8, ry: 1.3, maxY: 47 },
  ], O);
  // Búp măng lớn thuôn nhọn bên phải gốc (nghiêng nhẹ phải để lộ dáng nón sắc trong bóng đen!)
  drawShoot(p, 28, 46, 11, 1.8, O, 2.0);
  // Búp măng nhỏ nhọn bên trái gốc
  drawShoot(p, 13.5, 46, 7, -1.2, O, 1.5);
  // Lá khô mảnh rụng trên bóng cỏ
  drawFallenLeaf(p, 9, 47, 1, true);
  drawFallenLeaf(p, 30, 47, 1, false);
  drawFallenLeaf(p, 19, 47, 1, false);

  // 5. Lá ít, thưa mảnh: 4 chùm gọn thanh ở đầu ngọn, chừa toàn bộ thân non đốt tre rõ rệt!
  // Chùm lá đỉnh cao nhất lệch trái
  drawLeafFan(p, 11.5, 5, [
    { ox: -1, oy: 1, len: 6.8, ang: 145, droop: 2.4, belly: true, tone: 3, brightTop: true },
    { ox: -1, oy: 0, len: 6.4, ang: 176, droop: 2.8, belly: false, tone: 4, brightTop: false },
    { ox: 0, oy: 1, len: 5.4, ang: 106, droop: 0.8, belly: false, tone: 2, brightTop: false },
    { ox: 1, oy: 0, len: 4.8, ang: 28, droop: 2.0, belly: false, tone: 3, brightTop: false },
  ]);

  // Chùm lá nhỏ ở ngọn thân sau
  drawLeafFan(p, 17, 10, [
    { ox: 1, oy: 0, len: 5.8, ang: 24, droop: 2.2, belly: true, tone: 3, brightTop: false },
    { ox: 0, oy: 1, len: 5.0, ang: 74, droop: 0.8, belly: false, tone: 2, brightTop: false },
    { ox: 1, oy: -1, len: 4.4, ang: -12, droop: 2.0, belly: false, tone: 4, brightTop: true },
  ]);

  // Chùm lá mảnh ở ngọn nghiêng trái
  drawLeafFan(p, 7.5, 15, [
    { ox: 0, oy: 0, len: 5.6, ang: 155, droop: 2.2, belly: false, tone: 4, brightTop: true },
    { ox: 0, oy: 1, len: 5.8, ang: 118, droop: 1.2, belly: true, tone: 3, brightTop: false },
    { ox: 1, oy: 1, len: 4.6, ang: 84, droop: 0.5, belly: false, tone: 2, brightTop: false },
  ]);

  // Chùm lá nhỏ ở ngọn thân phải
  drawLeafFan(p, 24.5, 17, [
    { ox: 1, oy: 0, len: 6.4, ang: 28, droop: 2.4, belly: true, tone: 3, brightTop: true },
    { ox: 1, oy: 1, len: 5.5, ang: 65, droop: 1.0, belly: false, tone: 2, brightTop: false },
    { ox: 0, oy: -1, len: 4.6, ang: -10, droop: 2.0, belly: false, tone: 4, brightTop: false },
  ]);

  return p;
}

const outPath = path.join(__dirname, '../../game/art/bui_tre.2.png');
buildBuiTre2().save(outPath);
console.log('Saved', outPath);
