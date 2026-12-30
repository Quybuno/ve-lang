// Vẽ game/art/bui_tre.png (44x58):
// Bụi già sum suê, hai ba ngọn cong đổ về bên phải như vòm, có một thân vàng khô.
// Vòng 4: mở sạch khe thoáng giữa ngọn trái và vòm phải, thêm lớp lá bóng giữa vòm cho cảm giác sum suê,
// bóng đổ mặt cỏ gọn rõ cùng lá khô rụng quanh gốc, hoàn toàn không chạm mép khung.
const path = require('path');
const {
  Pic, B, K, C, O,
  drawCulm, drawTwig, drawLeafFan,
  drawShoot, drawGnarledBase, drawGroundShadow, drawFallenLeaf,
} = require('./tre_lib.js');

function buildBuiTre() {
  const W = 44, H = 58;
  const p = new Pic(W, H);

  // 1. Bóng đổ tiếp đất gọn rõ như cay_chuoi.png (y: 53..56, x: 7..34)
  drawGroundShadow(p, 20.5, 54.5, 13.0, 2.2, C[2]);

  // 2. Lớp lá nền phía sau (tạo chiều sâu sum suê nhưng vẫn chừa khe hở dưới vòm)
  drawLeafFan(p, 26, 14, [
    { ox: 0, oy: 0, len: 6.5, ang: 42, droop: 2.2, belly: true, tone: 2, brightTop: false },
    { ox: 1, oy: -1, len: 6.8, ang: 12, droop: 2.6, belly: true, tone: 2, brightTop: false },
    { ox: -1, oy: 1, len: 5.5, ang: 78, droop: 1.0, belly: false, tone: 1, brightTop: false },
  ]);
  drawLeafFan(p, 11, 18, [
    { ox: 0, oy: 0, len: 6.0, ang: 145, droop: 2.2, belly: true, tone: 2, brightTop: false },
    { ox: 0, oy: 1, len: 5.2, ang: 112, droop: 1.2, belly: false, tone: 1, brightTop: false },
  ]);

  // 3. Thân tre lớp sau (tối hơn 1 bậc)
  drawCulm(p, [[17, 53], [14, 39], [10, 26], [6, 20]], {
    wBase: 2, taperAt: 0.52, nodeStep: 6.4, nodeOffset: 4.0, darkness: 1, sheathFrac: 0.14,
  });
  drawCulm(p, [[23, 53], [24, 35], [29, 21], [36, 23]], {
    wBase: 2, taperAt: 0.52, nodeStep: 6.4, nodeOffset: 5.0, darkness: 1, sheathFrac: 0.14,
  });

  // 4. Thân tre vàng khô nổi bật ở sườn trái (màu tre khô K, viền O)
  drawCulm(p, [[15, 53], [12.5, 40], [9.5, 28], [6.5, 19]], {
    ramp: K, outlineColor: O,
    wBase: 2, taperAt: 0.65, nodeStep: 6.0, nodeOffset: 3.0, sheathFrac: 0,
  });
  drawTwig(p, 10, 29, 6, 26, K[0]);
  drawLeafFan(p, 6, 26, [
    { ox: 0, oy: 0, len: 4.6, ang: 155, droop: 1.8, belly: false, tone: 4, brightTop: false },
    { ox: 0, oy: 1, len: 4.2, ang: 116, droop: 1.0, belly: false, tone: 3, brightTop: false },
  ], { ramp: K, outlineColor: O });

  // 5. Các thân tre tươi tiền cảnh: chụm gốc rồi XÒE cong vút hình cần câu đổ sang phải như vòm
  // Thân chính #1: vươn cao nhất rồi uốn vòng cung dài đổ sang phải
  drawCulm(p, [[19, 54], [17, 30], [20, 4], [35, 11]], {
    wBase: 3, thickBaseAt: 0.14, taperAt: 0.54, nodeStep: 6.5, nodeOffset: 3.2, sheathFrac: 0.16,
  });
  // Thân chính #2: cong đổ phải tầng giữa, cách thân #1 một khoảng hở đẹp
  drawCulm(p, [[21, 54], [22, 36], [28, 17], [38, 23]], {
    wBase: 2, taperAt: 0.58, nodeStep: 6.4, nodeOffset: 5.4, sheathFrac: 0.17,
  });
  // Thân chính #3: thấp hơn, xòe rộng sang phải-dưới
  drawCulm(p, [[23, 54], [27, 42], [32, 32], [37, 34]], {
    wBase: 2, taperAt: 0.55, nodeStep: 5.8, nodeOffset: 2.6, sheathFrac: 0.15,
  });
  // Thân giữ trụ bên trái: vươn hơi cong sang trái-trên
  drawCulm(p, [[17, 54], [15.5, 36], [14.5, 20], [12, 11]], {
    wBase: 2, taperAt: 0.58, nodeStep: 6.2, nodeOffset: 4.5, sheathFrac: 0.15,
  });

  // 6. Gốc tre sần sùi, bẹ ôm thân, búp măng nhọn & lá khô rụng quanh gốc
  drawGnarledBase(p, [
    { x: 14.5, y: 54.0, rx: 2.1, ry: 1.6, maxY: 55 },
    { x: 18.0, y: 53.6, rx: 2.6, ry: 2.0, maxY: 55 },
    { x: 22.0, y: 53.8, rx: 2.7, ry: 1.8, maxY: 55 },
    { x: 25.0, y: 54.2, rx: 1.8, ry: 1.3, maxY: 55 },
  ], O);
  drawShoot(p, 27, 54, 9, 1.4, O);
  p.set(17, 50, K[4]); p.set(18, 51, K[3]);
  p.set(21, 50, K[3]); p.set(22, 51, K[2]);
  // Lá khô rụng rõ nét trên bóng cỏ
  drawFallenLeaf(p, 9, 54, 1, true);
  drawFallenLeaf(p, 13, 55, 1, false);
  drawFallenLeaf(p, 29, 54, 1, true);
  drawFallenLeaf(p, 26, 55, -1, false);

  // 7. Chùm lá tre nhọn dài cong rủ — chừa sạch khe thoáng giữa ngọn trái và đỉnh vòm phải!
  // Chùm đỉnh trái-trên (đón sáng trên-trái)
  drawLeafFan(p, 12.5, 11, [
    { ox: 0, oy: 1, len: 6.2, ang: 108, droop: 0.8, belly: false, tone: 2, brightTop: false },
    { ox: -1, oy: 1, len: 8.0, ang: 142, droop: 2.4, belly: true, tone: 3, brightTop: false },
    { ox: -1, oy: 0, len: 8.2, ang: 172, droop: 3.4, belly: true, tone: 4, brightTop: true },
    { ox: 0, oy: -1, len: 6.4, ang: 212, droop: 3.0, belly: false, tone: 4, brightTop: true },
    { ox: 1, oy: 1, len: 4.8, ang: 65, droop: 1.0, belly: false, tone: 3, brightTop: false },
  ]);

  // Chùm đỉnh vòm cao nhất (đổ hẳn theo chiều vòm sang phải, KHÔNG bắc cầu sang trái!)
  drawLeafFan(p, 23.5, 6, [
    { ox: -1, oy: 1, len: 4.5, ang: 122, droop: 1.2, belly: false, tone: 3, brightTop: false },
    { ox: 0, oy: -1, len: 6.4, ang: -26, droop: 2.6, belly: false, tone: 4, brightTop: true },
    { ox: 1, oy: 0, len: 8.5, ang: 8, droop: 3.4, belly: true, tone: 4, brightTop: true },
    { ox: 1, oy: 1, len: 7.6, ang: 42, droop: 2.4, belly: true, tone: 3, brightTop: false },
    { ox: 0, oy: 1, len: 5.8, ang: 84, droop: 0.8, belly: false, tone: 2, brightTop: false },
  ]);

  // Chùm đầu cần câu cao đổ xuống bên phải
  drawLeafFan(p, 35, 11, [
    { ox: -1, oy: 1, len: 7.2, ang: 112, droop: 1.2, belly: false, tone: 2, brightTop: false },
    { ox: 0, oy: 1, len: 8.5, ang: 82, droop: 0.6, belly: true, tone: 2, brightTop: false },
    { ox: 1, oy: 0, len: 7.8, ang: 48, droop: 2.2, belly: true, tone: 3, brightTop: false },
    { ox: 0, oy: -1, len: 6.4, ang: 14, droop: 3.0, belly: true, tone: 4, brightTop: true },
  ]);

  // Chùm đầu cần câu tầng giữa bên phải
  drawLeafFan(p, 36, 22, [
    { ox: -1, oy: 1, len: 6.2, ang: 118, droop: 1.0, belly: false, tone: 2, brightTop: false },
    { ox: 0, oy: 1, len: 7.6, ang: 84, droop: 0.5, belly: true, tone: 2, brightTop: false },
    { ox: 1, oy: 0, len: 6.2, ang: 44, droop: 2.0, belly: true, tone: 3, brightTop: true },
    { ox: 0, oy: -1, len: 5.2, ang: 12, droop: 2.4, belly: false, tone: 4, brightTop: true },
  ]);

  // Chùm lá nhỏ ở ngọn thấp bên phải
  drawLeafFan(p, 35, 33, [
    { ox: 0, oy: 1, len: 5.8, ang: 86, droop: 0.5, belly: false, tone: 2, brightTop: false },
    { ox: 1, oy: 0, len: 5.8, ang: 45, droop: 1.8, belly: true, tone: 3, brightTop: false },
    { ox: 0, oy: -1, len: 4.8, ang: 12, droop: 2.2, belly: false, tone: 3, brightTop: true },
  ]);

  // Chùm lá nhỏ rủ phía trái-giữa
  drawLeafFan(p, 7, 19, [
    { ox: 0, oy: 0, len: 5.2, ang: 152, droop: 2.0, belly: false, tone: 4, brightTop: true },
    { ox: 0, oy: 1, len: 5.6, ang: 114, droop: 1.2, belly: true, tone: 3, brightTop: false },
    { ox: 1, oy: 1, len: 4.5, ang: 82, droop: 0.5, belly: false, tone: 2, brightTop: false },
  ]);

  return p;
}

const outPath = path.join(__dirname, '../../game/art/bui_tre.png');
buildBuiTre().save(outPath);
console.log('Saved', outPath);
