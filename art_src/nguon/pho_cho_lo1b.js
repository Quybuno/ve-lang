// Hình Lô 1 nửa sau cho Phố chợ (art_src/de_bai/pho_cho.md):
// cong_cho.xong (64×48), leu_cho_trong.xong, leu_cho_rau.xong, leu_cho_gom.xong,
// leu_cho_vai.xong, leu_cho_tre.xong (64×48), sap_vang, sap_vang_rong (32×24), gach_pho (64×16).
// Vẽ hoàn toàn bằng mã, dùng lại tools/hinh/{png,mau,khung}.js.
// Chạy: node art_src/nguon/pho_cho_lo1b.js [--nhap <thu_muc_nhap>]

const P = require('../../tools/hinh/png.js');
const M = require('../../tools/hinh/mau.js');
const { from } = require('../../tools/hinh/khung.js');
const path = require('path');
const fs = require('fs');

const ROOT = path.join(__dirname, '../..');
const ART = path.join(ROOT, 'game/art');
const XEM = path.join(ROOT, 'art_src/xem_thu/pho_cho_lo1b.png');
const O = M.vien[0]; // #2A1A12

// Màu bổ sung hợp lệ trong ART_UI_SPEC.md mục 4.1, 4.2 (nón lá) và mục 6.3 (tóc, áo).
const EXTRA = {
  nonLa: ['#865A2B', '#BD8A45', '#E2B765', '#F7DC97', '#FFF3CB'],
  suHao: ['#24503F', '#3D7050', '#639A64', '#96C480', '#CBE8AE'],
  laThu: ['#2A3A20', '#46552A', '#6B7434', '#97943F', '#C2B553', '#E6DA84'],
  luaXuan: ['#24491F', '#35692A', '#4F8D30', '#74B43A', '#A2D24C', '#D8F07E'],
  luaThu: ['#8A5A1E', '#B07A28', '#D09A36', '#E6B94C', '#F4D673', '#FFF0B0'],
  ao: {
    cham: '#3F5A8C',
    xanhLa: '#4A8A58',
    do: '#B9373A',
    nghe: '#CC8D38',
    nauSong: '#6B4336',
  },
  toc: {
    den: '#2C222F',
    nau: '#6F463C',
    hung: '#A35A36',
  },
};

// Tập hợp toàn bộ màu hợp lệ theo ART_UI_SPEC.md mục 1, 4 và 6.3.
const VALID_COLORS = new Set([
  O,
  ...M.co, ...M.la, ...M.laHa, ...EXTRA.laThu, ...EXTRA.suHao,
  ...EXTRA.luaXuan, ...EXTRA.luaThu,
  ...M.dat, ...M.gach, ...M.nuoc, ...M.ngoi, ...M.tranh,
  ...M.voi, ...M.vach, ...M.go, ...M.goToi, ...M.tre,
  ...M.treKho, ...M.stone, ...M.vua, ...M.thoc, ...M.da,
  ...M.cham, ...M.toc,
  ...EXTRA.nonLa,
  ...Object.values(EXTRA.ao),
  ...Object.values(EXTRA.toc),
]);

function validate(name, pic, w, h) {
  if (pic.w !== w || pic.h !== h) {
    throw new Error(`${name}: cỡ ${pic.w}×${pic.h} !== ${w}×${h}`);
  }
  for (let y = 0; y < h; y++) {
    for (let x = 0; x < w; x++) {
      const i = (y * w + x) * 4;
      const a = pic.d[i + 3];
      if (a !== 0 && a !== 255) {
        throw new Error(`${name} (${x},${y}): alpha ${a} không phải 0 hoặc 255`);
      }
      if (a === 255) {
        const hex = pic.get(x, y);
        if (!VALID_COLORS.has(hex)) {
          throw new Error(`${name} (${x},${y}): màu ngoài bảng ${hex}`);
        }
      }
    }
  }
  return pic;
}

function grid(name, w, h, rows, colors) {
  if (rows.length !== h) throw new Error(`${name}: số hàng ${rows.length} !== ${h}`);
  rows.forEach((r, y) => {
    if (r.length !== w) throw new Error(`${name} hàng ${y}: số cột ${r.length} !== ${w}`);
  });
  return validate(name, from(rows, colors), w, h);
}

// ============================================================================
// 1. CỔNG CHỢ: cong_cho.xong.png (64 × 48)
// - Nền 48 × 16 (x=8..55, y=32..47). Ô giữa x=24..39 trong suốt hoàn toàn từ dưới biển (y=21..47).
// - Hai trụ gạch trát vôi vàng, mỗi trụ một mảng vữa tróc lộ 2-3 viên gạch nằm ngang
//   (góc dưới trụ trái, giữa trụ phải), không đốm tròn.
// - Mái ngói rộng phủ qua đỉnh cả hai trụ và đua ra mỗi bên 3 px (x=5..58, y=7..16, cao 10 px),
//   có bờ nóc vữa trắng và 3 hàng ngói so le. Dưới mái là tấm biển gỗ để trống không chữ.
// ============================================================================
function buildCongCho() {
  const p = new P(64, 48);

  // Vẽ một trụ cổng gạch trát vôi vàng + chân bệ gạch (không búp đỉnh trụ, không đồ treo bên trụ)
  function drawPillar(x0, isLeft) {
    // Chân bệ gạch (16 px: x0..x0+15, y=42..47)
    p.rect(x0, 42, 16, 6, O);
    p.rect(x0 + 1, 43, 14, 1, M.gach[4]); // gờ trên sáng
    p.rect(x0 + 1, 44, 14, 2, M.gach[3]); // thân gạch
    p.rect(x0 + 1, 46, 14, 1, M.gach[1]); // bóng chân
    // Mạch gạch dọc trên chân bệ & đổ bóng phải
    p.set(x0 + 5, 44, M.gach[2]).set(x0 + 5, 45, M.gach[2]);
    p.set(x0 + 10, 44, M.gach[2]).set(x0 + 10, 45, M.gach[2]);
    p.rect(x0 + 13, 43, 2, 4, M.gach[2]);
    p.set(x0 + 14, 46, M.gach[1]);

    // Thân trụ trát vôi vàng (x0+2..x0+13 => rộng 12 px, lòng vôi 10 px, y=16..42)
    const sx = x0 + 2;
    p.rect(sx, 16, 12, 26, O);
    p.rect(sx + 1, 17, 10, 24, M.voi[3]);       // vôi vàng chính
    p.rect(sx + 1, 17, 2, 24, M.voi[4]);        // sáng từ trên bên trái
    p.rect(sx + 9, 17, 2, 24, M.voi[2]);        // bóng cạnh phải
    p.set(sx + 10, 17, M.voi[1]);
    // Bóng mái ngói đổ xuống đỉnh trụ
    p.rect(sx + 1, 17, 10, 2, M.voi[1]);
    p.rect(sx + 1, 19, 10, 1, M.voi[2]);
    // Chân trụ hơi ẩm nhẹ ngay trên chân bệ
    p.rect(sx + 1, 40, 10, 1, M.voi[2]);

    // Mảng vữa tróc lộ 2-3 viên gạch nằm ngang (mỗi trụ ĐÚNG 1 mảng, dạng bậc ngang, không tròn)
    if (isLeft) {
      // Góc dưới trụ trái (y=34..39, bám mép trái sx+1..sx+8, 2 hàng gạch so le nằm ngang)
      // Hàng gạch trên (y=34..35): 1 viên nguyên rộng 4 px (sx+1..sx+4) + 1 nửa viên (sx+6..sx+8)
      p.rect(sx + 1, 34, 4, 1, M.gach[3]).set(sx + 1, 34, M.gach[4]);
      p.rect(sx + 1, 35, 4, 1, M.gach[2]).set(sx + 1, 35, M.gach[3]);
      p.set(sx + 5, 34, M.gach[1]).set(sx + 5, 35, M.gach[1]); // mạch dọc
      p.rect(sx + 6, 35, 3, 1, M.gach[3]).set(sx + 8, 35, M.gach[2]);
      p.set(sx + 6, 34, M.voi[1]).set(sx + 7, 34, M.voi[1]);   // mép vữa tróc bậc ngang
      p.set(sx + 9, 35, M.voi[1]);
      // Mạch ngang giữa hai hàng gạch (y=36)
      p.rect(sx + 1, 36, 8, 1, M.gach[1]);
      p.set(sx + 9, 36, M.voi[1]);
      // Hàng gạch dưới (y=37..38): nửa viên trái (sx+1..sx+2) + 1 viên nguyên rộng 5 px (sx+4..sx+8)
      p.rect(sx + 1, 37, 2, 1, M.gach[3]);
      p.rect(sx + 1, 38, 2, 1, M.gach[2]);
      p.set(sx + 3, 37, M.gach[1]).set(sx + 3, 38, M.gach[1]); // mạch dọc so le
      p.rect(sx + 4, 37, 5, 1, M.gach[3]).set(sx + 4, 37, M.gach[4]).set(sx + 8, 37, M.gach[2]);
      p.rect(sx + 4, 38, 5, 1, M.gach[2]).set(sx + 4, 38, M.gach[3]);
      p.set(sx + 9, 37, M.voi[1]).set(sx + 9, 38, M.voi[1]);
      // Mạch đáy (y=39)
      p.rect(sx + 1, 39, 6, 1, M.gach[1]);
      p.set(sx + 7, 39, M.voi[1]).set(sx + 8, 39, M.voi[1]);
    } else {
      // Giữa trụ phải (y=26..31, bám mép phải sx+3..sx+10, 2 hàng gạch so le nằm ngang)
      // Hàng gạch trên (y=26..27): 1 viên nguyên rộng 5 px (sx+4..sx+8) + gạch nối tới mép phải (sx+10)
      p.set(sx + 3, 26, M.voi[1]).set(sx + 3, 27, M.voi[1]);
      p.rect(sx + 4, 26, 5, 1, M.gach[3]).set(sx + 4, 26, M.gach[4]).set(sx + 8, 26, M.gach[2]);
      p.rect(sx + 4, 27, 5, 1, M.gach[2]).set(sx + 4, 27, M.gach[3]);
      p.set(sx + 9, 26, M.gach[1]).set(sx + 9, 27, M.gach[1]); // mạch dọc
      p.set(sx + 10, 26, M.gach[2]).set(sx + 10, 27, M.gach[2]);
      // Mạch ngang giữa hai hàng gạch (y=28)
      p.set(sx + 2, 28, M.voi[1]);
      p.rect(sx + 3, 28, 8, 1, M.gach[1]);
      // Hàng gạch dưới (y=29..30): viên trái (sx+3..sx+5) + viên phải rộng 4 px (sx+7..sx+10)
      p.set(sx + 2, 29, M.voi[1]).set(sx + 2, 30, M.voi[1]);
      p.rect(sx + 3, 29, 3, 1, M.gach[3]).set(sx + 3, 29, M.gach[4]);
      p.rect(sx + 3, 30, 3, 1, M.gach[2]);
      p.set(sx + 6, 29, M.gach[1]).set(sx + 6, 30, M.gach[1]); // mạch dọc so le
      p.rect(sx + 7, 29, 4, 1, M.gach[3]).set(sx + 9, 29, M.gach[2]).set(sx + 10, 29, M.gach[2]);
      p.rect(sx + 7, 30, 4, 1, M.gach[2]).set(sx + 10, 30, M.gach[1]);
      // Mạch đáy (y=31)
      p.set(sx + 4, 31, M.voi[1]);
      p.rect(sx + 5, 31, 6, 1, M.gach[1]);
    }
  }

  // Vẽ hai trụ trước: trái x=8..23, phải x=40..55 (giữ x=24..39 trống!)
  drawPillar(8, true);
  drawPillar(40, false);

  // Mái ngói rộng phủ qua đỉnh cả hai trụ và đua ra mỗi bên 3 px (chân trụ x=8..55 -> mái x=5..58, rộng 54 px).
  // Cao 10 px (y=7..16): bờ nóc vữa trắng (y=8) + 3 hàng ngói so le rõ ràng (y=10..11, 12..13, 14..15).
  // Vẽ hình thang mái: sống nóc x=10..53 (y=7..9), mở rộng đều ra diềm mái x=5..58 (y=15..16).
  // Viền trên bờ nóc (y=7) và bờ nóc vữa trắng (y=8) + chân bờ nóc (y=9)
  p.rect(10, 7, 44, 1, O);
  p.set(10, 8, O).set(53, 8, O);
  for (let x = 11; x <= 52; x++) {
    p.set(x, 8, x < 24 ? M.vua[5] : (x < 42 ? M.vua[4] : M.vua[3]));
  }
  p.rect(9, 9, 46, 1, O);

  // Ba hàng ngói so le (mỗi hàng 2 px: dòng trên mặt ngói sáng, dòng dưới gờ bóng ngói)
  // Hàng 1: y=10..11 (x=9..54 -> x=8..55), mạch dọc chia ngói mỗi 4 px lệch 0
  // Hàng 2: y=12..13 (x=7..56 -> x=7..56), mạch dọc so le +2 px
  // Hàng 3: y=14..15 (x=6..57 -> x=5..58), mạch dọc so le 0, diềm cong nhẹ
  const courses = [
    { yTop: 10, yBot: 11, xLTop: 9, xRTop: 54, xLBot: 8, xRBot: 55, phase: 0 },
    { yTop: 12, yBot: 13, xLTop: 7, xRTop: 56, xLBot: 7, xRBot: 56, phase: 2 },
    { yTop: 14, yBot: 15, xLTop: 6, xRTop: 57, xLBot: 5, xRBot: 58, phase: 0 },
  ];
  for (let ci = 0; ci < courses.length; ci++) {
    const c = courses[ci];
    // Dòng trên của hàng ngói
    p.set(c.xLTop, c.yTop, O).set(c.xRTop, c.yTop, O);
    for (let x = c.xLTop + 1; x < c.xRTop; x++) {
      const seam = ((x - c.phase) % 4 + 4) % 4 === 0;
      const hiEdge = ((x - c.phase) % 4 + 4) % 4 === 1;
      const rightShade = x > 44;
      const leftBright = x < 24;
      if (seam) {
        p.set(x, c.yTop, M.ngoi[1]);
      } else if (hiEdge && leftBright) {
        p.set(x, c.yTop, M.ngoi[4]);
      } else if (rightShade) {
        p.set(x, c.yTop, M.ngoi[2]);
      } else {
        p.set(x, c.yTop, leftBright ? M.ngoi[3] : (hiEdge ? M.ngoi[4] : M.ngoi[3]));
      }
    }
    // Dòng dưới của hàng ngói (mép đổ bóng tách hàng ngói trên với hàng dưới)
    p.set(c.xLBot, c.yBot, O).set(c.xRBot, c.yBot, O);
    for (let x = c.xLBot + 1; x < c.xRBot; x++) {
      const seam = ((x - c.phase) % 4 + 4) % 4 === 0;
      const rightShade = x > 44;
      if (ci < 2) {
        p.set(x, c.yBot, seam ? M.ngoi[0] : (rightShade ? M.ngoi[1] : M.ngoi[2]));
      } else {
        // Hàng diềm dưới cùng: mũi ngói tròn nhẹ có bóng dưới
        p.set(x, c.yBot, seam ? M.ngoi[0] : (x < 26 ? M.ngoi[2] : M.ngoi[1]));
      }
    }
  }
  // Viền dưới mái ngói (y=16, x=5..58)
  p.rect(5, 16, 54, 1, O);

  // Biển gỗ để trống không chữ (treo gọn ngay dưới mái, x=23..40, y=16..20 -> y=21..47 trong suốt 100%!)
  const sign = grid('cong_cho_bien', 18, 5, [
    '##################', // y=16: nối liền mép dưới mái
    '#5554444444443332#', // y=17: mép trên ván gỗ sáng
    '#4433333333333221#', // y=18: mặt biển gỗ trơn hoàn toàn không chữ
    '#3322222222222111#', // y=19: mép dưới gỗ
    '##################', // y=20: viền dưới -> từ y=21 trở xuống trong suốt 100%!
  ], {
    '1': M.go[1], '2': M.go[2], '3': M.go[3], '4': M.go[4], '5': M.go[5],
  });
  p.put(sign, 23, 16);

  // Kiểm tra cứng: ô giữa x=24..39 từ dưới biển (y=21..47) phải trong suốt 100%!
  for (let y = 21; y < 48; y++) {
    for (let x = 24; x <= 39; x++) {
      if (p.get(x, y) !== null) {
        throw new Error(`cong_cho.xong: ô đi qua (${x},${y}) không trong suốt!`);
      }
    }
  }
  return validate('cong_cho.xong', p, 64, 48);
}

// ============================================================================
// 2. LỀU CHỢ TRỐNG: leu_cho_trong.xong.png (64 × 48)
// - Nền 48 × 32 (x=8..55, y=16..47).
// - Mái tranh thấp hơi võng ở giữa, rơm chạy DỌC theo chiều dốc mái (hai lớp lợp chồng, không thớ ngang, không ô bàn cờ).
// - Bốn cột tre có đốt (2 cột sau lùi vào & tối hơn, 2 cột trước x=8..11 và x=52..55 chạm đáy y=47).
// - Chõng tre nan dọc có khung và thanh giằng phía dưới.
// ============================================================================
function buildLeuTrong() {
  const p = new P(64, 48);

  // --- Phần 1: Hai cột tre sau (lùi sâu hơn, đứng từ y=23..39, tông tối hơn tạo chiều sâu) ---
  function drawPost(x, y0, y1, light, mid, dark, joint) {
    p.rect(x, y0, 4, y1 - y0 + 1, O);
    for (let y = y0 + 1; y < y1; y++) {
      if ((y - y0) % 5 === 0) {
        p.set(x + 1, y, joint).set(x + 2, y, joint);
      } else {
        p.set(x + 1, y, light).set(x + 2, y, mid);
      }
    }
    p.set(x + 2, y1 - 1, dark);
  }
  drawPost(14, 23, 39, M.treKho[2], M.treKho[1], M.treKho[0], M.treKho[0]);
  drawPost(46, 23, 39, M.treKho[2], M.treKho[1], M.treKho[0], M.treKho[0]);

  // Xà ngang nối hai cột sau (y=24..26)
  p.rect(17, 24, 30, 3, O);
  p.rect(18, 25, 28, 1, M.treKho[1]);

  // Thanh giằng chéo từ cột trước vào cột sau dưới hiên
  for (let i = 0; i < 4; i++) {
    p.set(11 + i, 25, M.treKho[1]).set(11 + i, 26, O);
    p.set(49 + i, 25, M.treKho[1]).set(49 + i, 26, O);
  }

  // --- Phần 2: Chõng tre (x=13..50, y=33..46) ---
  // Hai chân sau của chõng (tối hơn)
  p.rect(17, 39, 3, 6, O).rect(18, 40, 1, 4, M.treKho[1]);
  p.rect(44, 39, 3, 6, O).rect(45, 40, 1, 4, M.treKho[1]);

  // Thanh giằng ngang dưới chõng (y=42..44)
  p.rect(15, 42, 34, 3, O);
  p.rect(16, 43, 32, 1, M.treKho[2]);
  p.rect(16, 43, 12, 1, M.treKho[3]);

  // Hai chân trước của chõng (x=14..16 và x=47..49, y=39..46)
  p.rect(14, 39, 3, 8, O).rect(15, 40, 1, 6, M.treKho[3]).set(15, 42, M.treKho[1]);
  p.rect(47, 39, 3, 8, O).rect(48, 40, 1, 6, M.treKho[2]).set(48, 42, M.treKho[0]);

  // Mặt chõng tre nhìn chếch 3/4 (x=13..50, y=33..40)
  p.rect(13, 33, 38, 8, O);
  // Khung tre mặt trên (sáng ở trên trái)
  p.rect(14, 34, 36, 1, M.treKho[4]);
  p.rect(40, 34, 10, 1, M.treKho[3]);
  // Các nan tre chạy dọc mặt chõng (y=35..37), rõ nan mà không bị ô bàn cờ
  for (let x = 14; x <= 49; x++) {
    const isGap = (x - 14) % 2 === 1;
    const bright = x < 34;
    const cTop = isGap ? M.treKho[1] : (bright ? M.treKho[4] : M.treKho[3]);
    const cMid = isGap ? M.treKho[2] : (bright ? M.treKho[3] : M.treKho[2]);
    const cBot = isGap ? M.treKho[1] : M.treKho[3];
    p.set(x, 35, cTop).set(x, 36, cMid).set(x, 37, cBot);
  }
  // Thành trước của khung chõng (y=38..39)
  p.rect(14, 38, 36, 1, M.treKho[3]);
  p.rect(14, 38, 18, 1, M.treKho[4]);
  p.rect(14, 39, 36, 1, M.treKho[1]);
  // Nút buộc mây hai góc khung chõng
  p.set(15, 38, M.treKho[0]).set(15, 39, M.treKho[0]);
  p.set(48, 38, M.treKho[0]).set(48, 39, M.treKho[0]);

  // --- Phần 3: Hai cột tre trước có đốt (x=8..11 và x=52..55, y=22..47) ---
  drawPost(8, 22, 47, M.treKho[4], M.treKho[3], M.treKho[2], M.treKho[0]);
  drawPost(52, 22, 47, M.treKho[3], M.treKho[2], M.treKho[1], M.treKho[0]);

  // Thanh đòn tay tre chạy ngang ngay dưới mép hiên trước (y=23..25, x=11..52)
  p.rect(11, 23, 42, 3, O);
  p.rect(11, 24, 24, 1, M.treKho[3]);
  p.rect(35, 24, 17, 1, M.treKho[2]);
  // Đốt tre trên đòn tay
  for (const x of [18, 27, 36, 45]) p.set(x, 24, M.treKho[0]);

  // --- Phần 4: Mái tranh thấp hơi võng, rơm chạy dọc chiều dốc mái ---
  // Mái phủ x=2..61, đỉnh võng nhẹ từ y=6 ở hai đầu xuống y=8 ở giữa (x=27..36),
  // diềm mái võng nhẹ từ y=21..22 ở hai đầu xuống y=23..24 ở giữa, tua rơm lởm chởm.
  // Hàm độ võng: 0 ở rìa, 2 ở giữa
  const sag = x => {
    const d = Math.abs(x - 31.5) / 29.5; // 0 ở giữa, 1 ở rìa
    if (d < 0.28) return 2;
    if (d < 0.62) return 1;
    return 0;
  };
  // Đường biên trên (sống mái) và biên dưới (diềm mái) theo x
  // Hình thang mái: sống mái x=11..52, nghiêng ra hai bên xuống diềm x=2..61
  const roofMask = Array.from({ length: 48 }, () => Array(64).fill(false));
  const topY = Array(64).fill(99);
  const botY = Array(64).fill(-1);

  for (let x = 2; x <= 61; x++) {
    let t;
    if (x < 12) {
      // Mép mái trái dốc xuống từ (12, 6) ra (2, 19)
      t = 6 + Math.round((12 - x) * 1.25);
    } else if (x > 51) {
      // Mép mái phải dốc xuống từ (51, 6) ra (61, 19)
      t = 6 + Math.round((x - 51) * 1.25);
    } else {
      t = 6 + sag(x);
    }
    // Diềm dưới hơi võng ở giữa + tua rơm chạy dọc từng lọn 2-3 px
    const tuft = ((x * 7 + (x >> 1) * 3) % 5 === 0) ? 1 : ((x % 4 === 2) ? 0 : -1);
    const b = 21 + sag(x) + (x <= 4 || x >= 59 ? -1 : tuft);
    topY[x] = t;
    botY[x] = Math.max(t + 2, b);
    for (let y = t; y <= botY[x]; y++) roofMask[y][x] = true;
  }

  // Đổ bóng gầm mái ngay dưới diềm mái trước
  for (let x = 4; x <= 59; x++) {
    const b = botY[x];
    if (b >= 0 && b + 1 < 48) {
      // Chỉ vẽ gầm mái chỗ không che đè cột trước ngoài cùng
      if (x >= 7 && x <= 56) p.set(x, b + 1, M.goToi[0]);
    }
  }

  // Tô từng cột rơm chạy DỌC theo chiều dốc mái (hai tầng lợp chồng!)
  // Mỗi lọn rơm rộng 2-3 px, hướng hơi xòe ra hai bên ở mép mái.
  for (let x = 2; x <= 61; x++) {
    const t = topY[x], b = botY[x];
    // Đường gờ giữa hai lớp tranh lợp chồng (chạy hơi võng theo mái, gợn lọn dọc)
    const midSeam = 14 + sag(x) + ((x % 3 === 0) ? 1 : 0);

    for (let y = t; y <= b; y++) {
      // Xác định hướng chạy dọc theo sườn mái (hơi xòe sang trái ở mép trái, phải ở mép phải)
      const tilt = x < 18 ? Math.floor((y - t) * 0.45) : (x > 45 ? -Math.floor((y - t) * 0.45) : 0);
      const strand = x + tilt;
      // Độ sáng nền theo ánh sáng trên-trái: trái sáng hơn, phải tối dần
      const lightBias = x < 24 ? 1 : (x > 44 ? -1 : 0);
      const tier = y <= midSeam ? 0 : 1; // 0 = lớp trên, 1 = lớp dưới
      const strandPhase = ((strand % 3) + 3) % 3; // 0 sáng, 1 chính, 2 rãnh dọc giữa các lọn

      let tone;
      if (y === t || y === t + 1) {
        // Sống mái (nẹp tre / lớp rơm đầu nóc)
        tone = x < 34 ? 4 : (x < 48 ? 3 : 2);
      } else if (y === midSeam) {
        // Bóng chân lớp tranh trên đổ xuống lớp dưới (mềm, đứt theo từng lọn rơm)
        tone = strandPhase === 2 ? 0 : (lightBias < 0 ? 1 : 1);
      } else if (y === midSeam - 1) {
        // Mép dưới lớp tranh trên
        tone = strandPhase === 2 ? 1 : (lightBias > 0 ? 3 : 2);
      } else if (y === b) {
        // Mút tua rơm dưới cùng tối hơn một nấc
        tone = strandPhase === 2 ? 0 : (lightBias < 0 ? 1 : 2);
      } else {
        // Thớ rơm chạy dọc rõ từng lọn (KHÔNG gạch ngang, KHÔNG ô bàn cờ)
        if (strandPhase === 0) {
          tone = tier === 0 ? (lightBias > 0 ? 5 : 4) : (lightBias > 0 ? 4 : 3);
        } else if (strandPhase === 1) {
          tone = tier === 0 ? (lightBias < 0 ? 2 : 3) : (lightBias < 0 ? 2 : 3);
        } else {
          // Rãnh bóng chạy dọc giữa hai lọn rơm
          tone = lightBias < 0 ? 1 : 2;
          // Một vài rãnh sâu hơn gần chân tầng
          if (y === midSeam - 2 || y === b - 1) tone = Math.max(1, tone - 1);
        }
        // Dịu tối dần về phía phải
        if (x > 50) tone = Math.max(1, tone - 1);
      }
      p.set(x, y, M.tranh[Math.max(0, Math.min(5, tone))]);
    }
  }

  // Thanh tre nẹp sống mái nằm ngang theo đường võng (từ x=12..51, dày 1 px ở y=topY+1, buộc lạt 3 chỗ)
  for (let x = 12; x <= 51; x++) {
    const ry = topY[x] + 1;
    p.set(x, ry, x < 34 ? M.treKho[4] : M.treKho[3]);
    p.set(x, ry + 1, M.tranh[1]); // bóng mảnh dưới thanh nẹp
  }
  for (const kx of [17, 32, 46]) {
    const ry = topY[kx] + 1;
    p.set(kx, ry, M.goToi[0]).set(kx, ry + 1, M.goToi[0]);
  }

  // Viền ngoài 1 px #2A1A12 quanh toàn bộ mái tranh
  for (let y = 0; y < 48; y++) {
    for (let x = 0; x < 64; x++) {
      if (!roofMask[y][x]) {
        const adj = (y > 0 && roofMask[y - 1][x]) || (y < 47 && roofMask[y + 1][x]) ||
                    (x > 0 && roofMask[y][x - 1]) || (x < 63 && roofMask[y][x + 1]);
        if (adj) p.set(x, y, O);
      }
    }
  }

  return validate('leu_cho_trong.xong', p, 64, 48);
}

// ============================================================================
// 3. LỀU CHỢ RAU: leu_cho_rau.xong.png (64 × 48)
// Dùng lại đúng khung leu_cho_trong, bày thấp phía trước:
// mẹt tròn, bó rau xanh, bí đỏ, cà chua.
// ============================================================================
function buildLeuRau(base) {
  const p = base.crop(0, 0, 64, 48);

  // Tiện ích: mẹt tre tròn nhìn chếch (dùng lại cho nhiều cỡ)
  const metRau1 = grid('met_rau_chong', 14, 9, [
    '....######....',
    '..##e44342##..',
    '.#4e43343212#.',
    '#e43234321210#',
    '#432k54212100#',
    '#3212k310100##',
    '.#b43222111#..',
    '..##b3221##...',
    '....#####.....',
  ], {
    '0': M.laHa[0], '1': M.laHa[1], '2': M.laHa[2], '3': M.laHa[3], '4': M.laHa[4], 'e': M.laHa[5],
    k: M.thoc[3], '5': M.thoc[4], b: M.treKho[4],
  });

  // Bí đỏ có múi rõ và cuống xanh (10 × 9)
  const biDo = grid('bi_do_to', 10, 9, [
    '....#g#...',
    '..##gG##..',
    '.#543432#.',
    '#54344321#',
    '#44344321#',
    '#43343321#',
    '#33233211#',
    '.#222211#.',
    '..######..',
  ], {
    '1': M.ngoi[1], '2': M.ngoi[2], '3': M.ngoi[3], '4': M.ngoi[4], '5': M.ngoi[5],
    g: M.laHa[2], G: M.laHa[4],
  });

  // Mẹt cà chua đỏ mọng trên chõng (13 × 8)
  const metCaChua = grid('met_ca_chua', 13, 8, [
    '...#######...',
    '.##g5r#5rg##.',
    '#5rR#rR#5rR#.',
    '#rR5r#rR5rR#.',
    '#b#rR5rR#r#b#',
    '.#b4#rR#32b#.',
    '..##43321##..',
    '....#####....',
  ], {
    r: EXTRA.ao.do, R: M.ngoi[1], '5': M.ngoi[5], g: M.laHa[3],
    b: M.treKho[4], '4': M.treKho[4], '3': M.treKho[3], '2': M.treKho[2], '1': M.treKho[1],
  });

  // Đặt hàng trên mặt chõng (y=29..38)
  p.put(metRau1, 13, 29);
  p.put(biDo, 28, 29);
  p.put(metCaChua, 38, 30);

  // Đặt hàng bày thấp ngay phía trước chõng (y=38..47)
  // Trước-trái: mẹt tròn lớn bày hai bó rau xanh có lạt buộc vàng (15 × 9)
  const metRauTruoc = grid('met_rau_truoc', 15, 9, [
    '....#######....',
    '..##5443432##..',
    '.#5434k543212#.',
    '#4432k5k321210#',
    '#32121k2121010#',
    '#c43222111100b#',
    '.#c443332221b#.',
    '..###43322###..',
    '.....#####.....',
  ], {
    '0': M.laHa[0], '1': M.laHa[1], '2': M.laHa[2], '3': M.laHa[3], '4': M.laHa[4], '5': M.laHa[5],
    k: M.thoc[4], b: M.treKho[2], c: M.treKho[4],
  });

  // Trước-giữa: quả bí đỏ nhỏ nằm cạnh (9 × 8)
  const biDoNho = grid('bi_do_nho', 9, 8, [
    '...#g#...',
    '.##gG##..',
    '#543432#.',
    '#4434321#',
    '#4333321#',
    '#3223211#',
    '.#22211#.',
    '..#####..',
  ], {
    '1': M.ngoi[1], '2': M.ngoi[2], '3': M.ngoi[3], '4': M.ngoi[4], '5': M.ngoi[5],
    g: M.laHa[2], G: M.laHa[4],
  });

  // Trước-phải: mẹt cà chua tươi đỏ rực (13 × 8)
  const metCaChuaTruoc = grid('met_ca_chua_truoc', 13, 8, [
    '...#######...',
    '.##5rg#g5r##.',
    '#5rR#5rR#rR#.',
    '#rR#5rR#5rR#.',
    '#c4#rR#rR#2b#',
    '.#c4332221b#.',
    '..###322###..',
    '.....###.....',
  ], {
    r: EXTRA.ao.do, R: M.ngoi[1], '5': M.ngoi[5], g: M.laHa[3],
    b: M.treKho[2], c: M.treKho[4], '4': M.treKho[4], '3': M.treKho[3], '2': M.treKho[2], '1': M.treKho[1],
  });

  p.put(metRauTruoc, 12, 39);
  p.put(biDoNho, 28, 40);
  p.put(metCaChuaTruoc, 38, 40);

  return validate('leu_cho_rau.xong', p, 64, 48);
}

// ============================================================================
// 4. LỀU CHỢ GỐM: leu_cho_gom.xong.png (64 × 48)
// Dùng lại đúng khung leu_cho_trong, bày:
// chum to nhỏ, chồng bát men trắng-lam, bình men lam dáng cao.
// ============================================================================
function buildLeuGom(base) {
  const p = base.crop(0, 0, 64, 48);

  // Chồng bát trắng men lam (4 chiếc chồng cao, 8 × 11)
  const chongBat4 = grid('chong_bat_4', 8, 11, [
    '.######.',
    '#554433#',
    '#b5544b#',
    '.######.',
    '#554432#',
    '#b5544b#',
    '.######.',
    '#554432#',
    '.#4432#.',
    '..#32#..',
    '..####..',
  ], {
    '2': M.vua[2], '3': M.vua[3], '4': M.vua[4], '5': M.vua[5], b: EXTRA.ao.cham,
  });

  // Chồng bát thấp hơn (3 chiếc, 8 × 9)
  const chongBat3 = grid('chong_bat_3', 8, 9, [
    '.######.',
    '#554433#',
    '#b5544b#',
    '.######.',
    '#554432#',
    '#b5544b#',
    '.#4432#.',
    '..#32#..',
    '..####..',
  ], {
    '2': M.vua[2], '3': M.vua[3], '4': M.vua[4], '5': M.vua[5], b: EXTRA.ao.cham,
  });

  // Bình men lam dáng cao cổ thon, bụng tròn vẽ hoa lam (9 × 13)
  const binhMenLam = grid('binh_men_lam', 9, 13, [
    '..#####..',
    '..#543#..',
    '...#b#...',
    '...#43#..',
    '..#5432#.',
    '.#55b4b2#',
    '#55b5b43#',
    '#54bb4b2#',
    '#443b321#',
    '.#43321#.',
    '..#321#..',
    '..#432#..',
    '..#####..',
  ], {
    '1': M.vua[1], '2': M.vua[2], '3': M.vua[3], '4': M.vua[4], '5': M.vua[5],
    b: EXTRA.ao.cham,
  });

  // Bình men lam thấp hơn bên phải (8 × 10)
  const binhMenNho = grid('binh_men_nho', 8, 10, [
    '..####..',
    '..#54#..',
    '.#54b2#.',
    '#55b4b2#',
    '#54bb32#',
    '#443b21#',
    '.#3321#.',
    '..#32#..',
    '.#4321#.',
    '.######.',
  ], {
    '1': M.vua[1], '2': M.vua[2], '3': M.vua[3], '4': M.vua[4], '5': M.vua[5],
    b: EXTRA.ao.cham,
  });

  // Bày chồng bát và bình men lam trên chõng
  p.put(chongBat4, 14, 27);
  p.put(chongBat3, 22, 29);
  p.put(binhMenLam, 31, 25);
  p.put(binhMenNho, 41, 28);

  // Chum to men da lươn đứng thấp phía trước-trái (11 × 13)
  const chumTo = grid('chum_to', 11, 13, [
    '..#######..',
    '.#4332210#.',
    '..##221##..',
    '.#5433221#.',
    '#544332210#',
    '#443332210#',
    '#433322210#',
    '#333222110#',
    '#332221100#',
    '.#2221100#.',
    '.#2211100#.',
    '..#11100#..',
    '..#######..',
  ], {
    '0': M.go[0], '1': M.go[1], '2': M.go[2], '3': M.go[3], '4': M.go[4], '5': M.go[5],
  });

  // Chum nhỏ đất nung đứng sát bên cạnh (8 × 9)
  const chumNho = grid('chum_nho', 8, 9, [
    '.######.',
    '#432210#',
    '.#3210#.',
    '#543210#',
    '#433210#',
    '#332210#',
    '.#2210#.',
    '.#2110#.',
    '..####..',
  ], {
    '0': M.gach[0], '1': M.gach[1], '2': M.gach[2], '3': M.gach[3], '4': M.gach[4], '5': M.gach[5],
  });

  // Vại / chậu gốm miệng rộng ở giữa-trước (9 × 7)
  const vaiGom = grid('vai_gom', 9, 7, [
    '.#######.',
    '#4300012#',
    '#4332211#',
    '#3322210#',
    '.#32210#.',
    '.#22110#.',
    '..#####..',
  ], {
    '0': M.gach[0], '1': M.gach[1], '2': M.gach[2], '3': M.gach[3], '4': M.gach[4],
  });

  // Chum vừa men nâu bên phải-trước (10 × 11)
  const chumVua = grid('chum_vua', 10, 11, [
    '..######..',
    '.#432210#.',
    '..#3210#..',
    '.#543221#.',
    '#54332210#',
    '#43322110#',
    '#33222100#',
    '.#322110#.',
    '.#221100#.',
    '..#1100#..',
    '..######..',
  ], {
    '0': M.go[0], '1': M.go[1], '2': M.go[2], '3': M.go[3], '4': M.go[4], '5': M.go[5],
  });

  p.put(chumTo, 12, 35);
  p.put(chumNho, 23, 39);
  p.put(vaiGom, 31, 41);
  p.put(chumVua, 40, 37);

  return validate('leu_cho_gom.xong', p, 64, 48);
}

// ============================================================================
// 5. LỀU CHỢ VẢI: leu_cho_vai.xong.png (64 × 48)
// Dùng lại đúng khung leu_cho_trong, bày:
// yếm đỏ, yếm nghệ và khăn treo dưới hiên; chồng vải gấp nhiều màu trên chõng & thấp phía trước.
// Dây yếm 1 px KHÔNG bọc viền hai bên!
// ============================================================================
function buildLeuVai(base) {
  const p = base.crop(0, 0, 64, 48);

  // --- Yếm và khăn treo dưới thanh đòn tay hiên (y=25..34) ---
  // Yếm đào đỏ (treo ở x=15..23, y=25..33): dây cổ 1 px không viền, thân hình thoi đặc trưng yếm Việt!
  const yemDo = grid('yem_do', 9, 9, [
    '...w.w...', // dây cổ 1 px không bọc viền
    '..w###w..', // cổ yếm
    '..#lrr#..',
    '.w#lrr#w.', // dây buộc lưng hai bên 1 px
    '#llrrrR#.',
    '#llrrrR#.',
    '.#lrrR#..',
    '..#rR#...',
    '...##....',
  ], {
    r: EXTRA.ao.do, l: M.ngoi[4], R: M.ngoi[1], w: M.vua[4],
  });
  p.put(yemDo, 14, 25);

  // Khăn chàm treo rủ (x=25..29, y=25..33)
  const khanCham = grid('khan_cham', 5, 9, [
    '#####',
    '#lcb#',
    '#lcb#',
    '#ccb#',
    '#ccb#',
    '#cbb#',
    '#cbb#',
    '#####',
    '.c.b.', // tua khăn 1 px
  ], {
    c: EXTRA.ao.cham, l: M.nuoc[3], b: M.nuoc[0],
  });
  p.put(khanCham, 25, 25);

  // Khăn trắng ngà viền đỏ treo rủ (x=32..36, y=25..32)
  const khanTrang = grid('khan_trang', 5, 8, [
    '#####',
    '#543#',
    '#543#',
    '#443#',
    '#432#',
    '#rrr#',
    '#####',
    '.4.3.',
  ], {
    '5': M.vua[5], '4': M.vua[4], '3': M.vua[3], '2': M.vua[2], r: EXTRA.ao.do,
  });
  p.put(khanTrang, 32, 25);

  // Yếm nghệ (x=39..47, y=25..33)
  const yemNghe = grid('yem_nghe', 9, 9, [
    '...w.w...',
    '..w###w..',
    '..#lyy#..',
    '.w#lyy#w.',
    '#llyyyD#.',
    '#llyyyD#.',
    '.#lyyD#..',
    '..#yD#...',
    '...##....',
  ], {
    y: EXTRA.ao.nghe, l: M.thoc[4], D: M.thoc[1], w: M.vua[4],
  });
  p.put(yemNghe, 39, 25);

  // --- Chồng vải gấp nhiều màu trên mặt chõng (y=33..39) ---
  // Tiện ích: một xấp vải gấp 10 × 6 gồm 2 khúc vải khác màu chồng lên nhau
  function fabricStack(topL, topM, topD, botL, botM, botD) {
    return grid('xap_vai', 11, 7, [
      '.#########.',
      '#LLLLMMMMD#',
      '#MMMMDDDDD#',
      '###########',
      '#llllmmmmb#',
      '#mmmmbbbbb#',
      '.#########.',
    ], { L: topL, M: topM, D: topD, l: botL, m: botM, b: botD });
  }
  // Trái: xanh lá trên, chàm dưới
  p.put(fabricStack(EXTRA.suHao[3], EXTRA.ao.xanhLa, EXTRA.suHao[0], M.nuoc[3], EXTRA.ao.cham, M.nuoc[0]), 14, 33);
  // Giữa: trắng ngà trên, đỏ đào dưới
  p.put(fabricStack(M.vua[5], M.vua[4], M.vua[2], M.ngoi[4], EXTRA.ao.do, M.ngoi[1]), 26, 33);
  // Phải: nghệ trên, nâu sồng dưới
  p.put(fabricStack(M.thoc[4], EXTRA.ao.nghe, M.thoc[1], M.go[3], EXTRA.ao.nauSong, M.go[0]), 38, 33);

  // --- Hàng vải bày thấp phía trước chõng (y=40..47): 3 cuộn vải nhiều màu đặt trên chiếu/mẹt thấp ---
  // Mẹt/tấm cói lót thấp
  p.rect(13, 45, 38, 3, O);
  p.rect(14, 46, 36, 1, M.treKho[3]);
  p.rect(14, 46, 18, 1, M.treKho[4]);

  // Cuộn vải nằm ngang có đầu xoắn (11 × 6)
  function clothBolt(hi, mid, lo) {
    return grid('cuon_vai', 11, 6, [
      '.########..',
      '#hhhhhhh##.',
      '#mmmmmmm#w#',
      '#mmmmmmm#m#',
      '#lllllll##.',
      '.########..',
    ], { h: hi, m: mid, l: lo, w: M.vua[4] });
  }
  p.put(clothBolt(M.nuoc[3], EXTRA.ao.cham, M.nuoc[0]), 14, 41);
  p.put(clothBolt(M.ngoi[4], EXTRA.ao.do, M.ngoi[1]), 26, 41);
  p.put(clothBolt(M.thoc[4], EXTRA.ao.nghe, M.thoc[1]), 38, 41);

  return validate('leu_cho_vai.xong', p, 64, 48);
}

// ============================================================================
// 6. LỀU CHỢ TRE: leu_cho_tre.xong.png (64 × 48)
// Dùng lại đúng khung leu_cho_trong, bày:
// nón lá xếp chồng (màu nón lá sáng tách nền), rổ rá treo dưới hiên (viền sẫm, lòng tối),
// lồng tre treo và lồng gà tre đặt thấp phía trước.
// ============================================================================
function buildLeuTre(base) {
  const p = base.crop(0, 0, 64, 48);

  // --- Rổ rá treo dưới hiên bên trái (x=13..24, y=25..33) ---
  // Hai dây treo 1 px không viền
  p.set(17, 25, M.go[1]).set(22, 25, M.go[1]);
  const roTreo = grid('ro_treo', 12, 8, [
    '..####......',
    '.#4321#.##..',
    '#41010#432#.',
    '#30101#310#.',
    '#31010#201#.',
    '.#210#2101#.',
    '..####101#..',
    '......###...',
  ], {
    '4': EXTRA.nonLa[4], '3': EXTRA.nonLa[3], '2': M.treKho[2], '1': M.treKho[1], '0': M.goToi[0],
  });
  p.put(roTreo, 13, 26);

  // --- Lồng tre (lồng chim vòm tròn) treo dưới hiên bên phải (x=40..49, y=24..34) ---
  const longTreo = grid('long_tre_treo', 10, 11, [
    '....##....', // móc treo
    '..##43##..', // đỉnh vòm
    '.#4g##g3#.', // nan vòm xanh tre tươi & kem tách nền
    '#4#g#4#g##',
    '#3#.#3#.#2',
    '#3#.#3#.#2',
    '#3g#g3g#g2', // đai ngang lồng
    '#3#.#3#.#2',
    '#44333221#', // đáy lồng
    '.#332211#.',
    '..######..',
  ], {
    '4': EXTRA.nonLa[4], '3': EXTRA.nonLa[3], '2': M.treKho[2], '1': M.treKho[1],
    g: M.tre[3],
  });
  p.put(longTreo, 40, 24);

  // --- Chồng nón lá cao trên chõng ở giữa (4 chiếc nón lá chồng lên nhau, 14 × 13) ---
  const chongNonCao = grid('chong_non_cao', 14, 13, [
    '......##......',
    '.....#43#.....',
    '....#4432#....',
    '...#443321#...',
    '..#44332210#..',
    '.#4332211000#.',
    '##############',
    '.#4433221100#.',
    '##############',
    '.#4433221100#.',
    '##############',
    '.#3322110000#.',
    '..##########..',
  ], {
    '0': EXTRA.nonLa[0], '1': EXTRA.nonLa[1], '2': EXTRA.nonLa[2],
    '3': EXTRA.nonLa[3], '4': EXTRA.nonLa[4],
  });
  p.put(chongNonCao, 25, 26);

  // --- Hàng bày thấp phía trước chõng (y=37..47) ---
  // Trước-trái: chồng 2 chiếc nón lá (13 × 9)
  const chongNonNho = grid('chong_non_nho', 13, 9, [
    '.....###.....',
    '....#443#....',
    '...#44332#...',
    '..#4433221#..',
    '.#433221100#.',
    '#############',
    '.#433221100#.',
    '..#2211000#..',
    '...#######...',
  ], {
    '0': EXTRA.nonLa[0], '1': EXTRA.nonLa[1], '2': EXTRA.nonLa[2],
    '3': EXTRA.nonLa[3], '4': EXTRA.nonLa[4],
  });
  p.put(chongNonNho, 12, 39);

  // Trước-giữa: lồng gà tre hình chuông (bu gà tre đan thưa có đai xanh tre tươi, 14 × 11)
  const buGa = grid('bu_ga_tre', 14, 11, [
    '....######....',
    '...#430032#...', // miệng trên hình vòng
    '..#4#g#3#g2#..',
    '.#4#0#3#0#21#.',
    '.#g4g3g3g2g1#.', // đai ngang tre xanh
    '#4#0#3#0#2#01#',
    '#3#0#3#0#2#01#',
    '#g3g3g2g2g1g1#', // đai ngang thứ hai
    '#3#0#2#0#1#00#',
    '#433222111000#', // vành chân lồng
    '.############.',
  ], {
    '4': EXTRA.nonLa[4], '3': EXTRA.nonLa[3], '2': M.treKho[2], '1': M.treKho[1],
    '0': M.goToi[0], g: M.tre[3],
  });
  p.put(buGa, 26, 37);

  // Trước-phải: chồng rổ rá cạp tre xanh (11 × 8)
  const roChong = grid('ro_chong', 11, 8, [
    '..#######..',
    '.#g43210g#.',
    '#g3201012g#',
    '#432211100#',
    '.#########.',
    '#g4332211g#',
    '.#3221100#.',
    '..#######..',
  ], {
    '4': EXTRA.nonLa[4], '3': EXTRA.nonLa[3], '2': M.treKho[2], '1': M.treKho[1],
    '0': M.goToi[0], g: M.tre[3],
  });
  p.put(roChong, 41, 40);

  return validate('leu_cho_tre.xong', p, 64, 48);
}

// ============================================================================
// 7 & 8. SẠP VẮNG & SẠP VẮNG RỖNG: sap_vang.png, sap_vang_rong.png (32 × 24)
// - Hòn đá tự nhiên (x=1..22, y=14..23), mẹt lá chuối đặt trên đá (x=1..22, y=9..17),
//   ống tre đứng bỏ tiền có khe bên phải (x=23..30, y=6..23).
// - sap_vang dùng lại đúng sap_vang_rong, đặt lên mẹt 3 món bóng dáng riêng:
//   hũ mật nút lá (trái), cụm nấm (giữa-trước), bó lá thuốc có hoa trắng (phải).
// ============================================================================
function buildSapVangPair() {
  const COL = {
    // Đá (hòn đá)
    s: M.stone[1], S: M.stone[2], m: M.stone[3], M: M.stone[4],
    // Tre khô (vành mẹt & ống tre bỏ tiền)
    '0': M.treKho[0], '1': M.treKho[1], '2': M.treKho[2],
    '3': M.treKho[3], '4': M.treKho[4], '5': M.treKho[5],
    // Lá chuối (nền trong mẹt, xanh đậm tán lá hạ để tách với món hàng)
    a: M.laHa[1], b: M.laHa[2], c: M.laHa[3], d: M.laHa[4], e: M.laHa[5],
  };

  // sap_vang_rong (32 × 24): mẹt lá chuối trên hòn đá + ống tre đứng bỏ tiền có khe trên nắp
  const rong = grid('sap_vang_rong', 32, 24, [
    '................................', // y=0
    '................................', // y=1
    '................................', // y=2
    '................................', // y=3
    '................................', // y=4
    '................................', // y=5
    '.........................####...', // y=6: miệng ống tre bỏ tiền
    '........................#5443#..', // y=7: mặt trên ống tre
    '........................#4###2#.', // y=8: khe bỏ tiền ngang rõ ràng (#2A1A12)
    '.....#############......#54321#.', // y=9: viền sau mẹt + mép trên thân ống
    '...##4433333332221##....#44321#.', // y=10: vành sau mẹt tre
    '..#43bccddddccbbb221#...#44321#.', // y=11: lòng lá chuối xanh
    '.#4bcdeeddddccbbba21#...#44321#.', // y=12: gân lá chuối sáng (ee)
    '.#4bcdccedddccbbba1#....#00000#.', // y=13: đốt tre đậm trên ống tiền
    '.#3bbcbbbeedccbaa21#....#54321#.', // y=14: đầu lá chuối gập nhẹ bên trái
    '..#443333333222111#.....#44321#.', // y=15: vành trước mẹt tre
    '.##M##############m#....#44321#.', // y=16: vai hòn đá ló hai bên dưới mẹt
    '#MMmmmmmMMMMmmmmmmSs#...#44321#.', // y=17: thân hòn đá sáng trên-trái
    '#MmmmmmmmmmmmmmmmSSs#...#44321#.', // y=18
    '#mmmmmmSSSSmmmmmSSss#...#00000#.', // y=19: đốt tre thứ hai
    '#mmmSSSSSSSmSSmSSsss#...#54321#.', // y=20
    '.#mSSSSSSSSSSSSSsss#....#44321#.', // y=21
    '.#sSSssssssssssssss#....#33211#.', // y=22: chân đá và chân ống tre
    '..##################.....#####..', // y=23: đáy ảnh
  ], COL);

  // sap_vang: sao y chang sap_vang_rong, đặt 3 món lên mẹt lá chuối
  const day = rong.crop(0, 0, 32, 24);

  // Món 1 (trái, x=2..10, y=3..14): Hũ mật ong đất nung có giọt mật vàng và nút lá xanh nghiêng
  const huMat = grid('sap_hu_mat', 9, 12, [
    '....##...', // y=3: chóp nút lá xanh
    '...#gG#..', // y=4: nút lá cuốn cắm miệng hũ
    '..##gG##.', // y=5: miệng hũ
    '.#yyyyy#.', // y=6: vành mật vàng sóng sánh
    '..#3y2#..', // y=7: cổ hũ có giọt mật chảy xuống
    '.#43Y21#.', // y=8: vai hũ sáng + giọt mật (Y)
    '#4332210#', // y=9: bụng hũ tròn
    '#3322210#', // y=10
    '#3222110#', // y=11
    '.#22110#.', // y=12
    '..#####..', // y=13
    '.........', // y=14
  ], {
    '0': M.gach[0], '1': M.gach[1], '2': M.gach[2], '3': M.gach[3], '4': M.gach[4],
    y: M.thoc[4], Y: M.thoc[5], g: M.la[3], G: M.la[5],
  });

  // Món 2 (giữa-trước, x=9..17, y=7..15): Cụm hai cây nấm (mũ nâu vàng sáng, thân trắng ngà tách hẳn nền lá chuối)
  const cumNam = grid('sap_cum_nam', 9, 9, [
    '..####...',
    '.#fedc#..',
    '#eedccb#.',
    '#a000a###',
    '.##54#dc#',
    '..#54#cb#',
    '..#43#0a#',
    '..#4354#.',
    '..######.',
  ], {
    '0': M.vua[0], '3': M.vua[3], '4': M.vua[4], '5': M.vua[5],
    a: M.tranh[0], b: M.tranh[1], c: M.tranh[2], d: M.tranh[3], e: M.tranh[4], f: M.tranh[5],
  });

  // Món 3 (phải, x=14..22, y=4..14): Bó lá thuốc xòe quạt tông xanh lam nhạt (Su hào) + chùm hoa trắng + dây buộc đỏ/vàng
  const boThuoc = grid('sap_bo_thuoc', 9, 11, [
    '...ww....', // hoa trắng nhỏ
    '..wvw....',
    '.##32##..', // ngọn lá răng xòe
    '#43#434#.',
    '#342432#.',
    '.#23231#.',
    '..#kKk#..', // dây lạt buộc ngang eo bó thuốc
    '..#212#..',
    '.#21#12#.', // gốc cành buộc xòe dưới
    '.###.###.',
    '.........',
  ], {
    '1': EXTRA.suHao[1], '2': EXTRA.suHao[2], '3': EXTRA.suHao[3], '4': EXTRA.suHao[4],
    w: M.vua[5], v: M.vua[4], k: M.thoc[3], K: M.thoc[5],
  });

  day.put(huMat, 2, 3);
  day.put(boThuoc, 14, 4);
  day.put(cumNam, 9, 7);

  // Kiểm tra cứng: toàn bộ ống tre (x=23..31) và thân hòn đá (y=16..23) trùng từng điểm ảnh!
  for (let y = 0; y < 24; y++) {
    for (let x = 23; x < 32; x++) {
      if (day.get(x, y) !== rong.get(x, y)) {
        throw new Error(`sap_vang và sap_vang_rong lệch nhau tại ống tre (${x},${y})`);
      }
    }
  }
  for (let y = 16; y < 24; y++) {
    for (let x = 0; x < 23; x++) {
      if (day.get(x, y) !== rong.get(x, y)) {
        throw new Error(`sap_vang và sap_vang_rong lệch nhau tại đá/mẹt (${x},${y})`);
      }
    }
  }

  return { day: validate('sap_vang', day, 32, 24), rong: validate('sap_vang_rong', rong, 32, 24) };
}

// ============================================================================
// 9. GẠCH PHỐ: gach_pho.png (64 × 16)
// - Bốn ô 16 × 16 xếp ngang, dải Gạch sân (chỉ dùng bậc 2, 3 và vài điểm nhấn nhẹ bậc 4),
//   tương phản thấp, ít chi tiết, ghép ngang dọc theo bất kỳ thứ tự nào đều không lộ mép!
// - Mọi viên gạch cắt ngang biên ô (x=0..2 và x=12..15 ở hàng 1 & 3) đều giữ đúng màu nền bậc 3.
// ============================================================================
function buildGachPho() {
  const s = new P(64, 16);
  const M2 = M.gach[2]; // #A5553A mạch vữa & gạch trầm nhẹ
  const M3 = M.gach[3]; // #C47450 nền gạch chính
  const M4 = M.gach[4]; // #DE9A72 mép gạch bắt sáng nhẹ trên-trái

  // Tạo 1 ô nền chuẩn (4 hàng gạch chữ nhật 7×3 + mạch 1 px, so le 4 px giống duong_gach)
  function baseTile() {
    const t = new P(16, 16).rect(0, 0, 16, 16, M3);
    // Mạch ngang ở y = 3, 7, 11, 15
    for (const y of [3, 7, 11, 15]) t.rect(0, y, 16, 1, M2);
    // Mạch dọc hàng chẵn (y=0..2, 8..10) ở x = 7, 15
    for (const y0 of [0, 8]) {
      t.rect(7, y0, 1, 3, M2);
      t.rect(15, y0, 1, 3, M2);
    }
    // Mạch dọc hàng lẻ (y=4..6, 12..14) ở x = 3, 11
    for (const y0 of [4, 12]) {
      t.rect(3, y0, 1, 3, M2);
      t.rect(11, y0, 1, 3, M2);
    }
    return t;
  }

  // Biến thể rất nhẹ CHỈ trên các viên gạch nằm trọn bên trong ô (không chạm mép ghép!)
  // Viên trọn vẹn trong ô:
  //   hàng 0 (y=0..2): trái x=0..6, phải x=8..14
  //   hàng 1 (y=4..6): giữa x=4..10
  //   hàng 2 (y=8..10): trái x=0..6, phải x=8..14
  //   hàng 3 (y=12..14): giữa x=4..10
  const tiles = [baseTile(), baseTile(), baseTile(), baseTile()];

  // Ô 0: nhẹ nhàng nhất — mép sáng nhẹ ở viên trên-phải, chút mòn góc ở viên giữa-trái
  tiles[0].rect(8, 0, 5, 1, M4);
  tiles[0].rect(5, 10, 2, 1, M2);

  // Ô 1: viên giữa hàng 1 ấm sáng nhẹ, viên hàng 2-phải có vệt mòn nhẹ
  tiles[1].rect(4, 4, 5, 1, M4).set(4, 5, M4);
  tiles[1].rect(12, 10, 2, 1, M2);
  tiles[1].set(1, 2, M2);

  // Ô 2: viên hàng 0-trái sáng mép trên, viên hàng 2-phải trầm nhẹ góc phải, viên hàng 3-giữa sáng nhẹ
  tiles[2].rect(0, 0, 4, 1, M4);
  tiles[2].rect(13, 8, 2, 2, M2);
  tiles[2].rect(4, 12, 4, 1, M4);

  // Ô 3: viên hàng 2-trái sáng mép trên, viên hàng 1-giữa có góc sờn, viên hàng 0-phải sờn cạnh dưới
  tiles[3].rect(0, 8, 5, 1, M4);
  tiles[3].rect(9, 6, 2, 1, M2);
  tiles[3].rect(12, 2, 2, 1, M2);

  tiles.forEach((t, i) => s.put(t, i * 16, 0));
  return validate('gach_pho', s, 64, 16);
}

fs.mkdirSync(ART, { recursive: true });
const congCho = buildCongCho();
const leuTrong = buildLeuTrong();
const leuRau = buildLeuRau(leuTrong);
const leuGom = buildLeuGom(leuTrong);
const leuVai = buildLeuVai(leuTrong);
const leuTre = buildLeuTre(leuTrong);
const { day: sapVang, rong: sapVangRong } = buildSapVangPair();
const gachPho = buildGachPho();

congCho.save(path.join(ART, 'cong_cho.xong.png'));
leuTrong.save(path.join(ART, 'leu_cho_trong.xong.png'));
leuRau.save(path.join(ART, 'leu_cho_rau.xong.png'));
leuGom.save(path.join(ART, 'leu_cho_gom.xong.png'));
leuVai.save(path.join(ART, 'leu_cho_vai.xong.png'));
leuTre.save(path.join(ART, 'leu_cho_tre.xong.png'));
sapVang.save(path.join(ART, 'sap_vang.png'));
sapVangRong.save(path.join(ART, 'sap_vang_rong.png'));
gachPho.save(path.join(ART, 'gach_pho.png'));

// Tạo bảng xem thử art_src/xem_thu/pho_cho_lo1b.png (phóng 6 lần trên nền cỏ #9CBC50 đặt cạnh hình mẫu)
{
  const ref = n => P.load(path.join(ART, n + '.png'));
  const preview = new P(292, 224).rect(0, 0, 292, 224, M.co[3]);
  // Hàng 1: cong_cho mới, người đứng qua cổng, cong_lang mẫu, sap_vang, sap_vang_rong
  preview.put(congCho, 6, 6);
  preview.put(ref('anh_doan').crop(0, 0, 24, 32), 76 + 20, 6 + 16);
  preview.put(congCho, 76, 6);
  preview.put(ref('cong_lang.xong'), 146, 6);
  preview.put(sapVang, 216, 18);
  preview.put(sapVangRong, 254, 18);
  // Hàng 2: 4 lều (trống, rau, gốm, vải)
  preview.put(leuTrong, 6, 62);
  preview.put(leuRau, 76, 62);
  preview.put(leuGom, 146, 62);
  preview.put(leuVai, 216, 62);
  // Hàng 3: lều tre, quan_nuoc mẫu, gach_pho 4×2 ghép thử
  preview.put(leuTre, 6, 118);
  preview.put(ref('quan_nuoc.xong'), 76, 118);
  const lay = [[0, 1, 2, 3, 1, 0, 3, 2], [2, 3, 0, 1, 3, 2, 1, 0], [1, 0, 3, 2, 0, 3, 2, 1]];
  for (let r = 0; r < 3; r++) for (let c = 0; c < 8; c++) {
    preview.put(gachPho, 152 + c * 16, 118 + r * 16, lay[r][c] * 16, 0, 16, 16);
  }
  // Hàng 4: dải gốc gach_pho (64×16) đặt cạnh duong_gach mẫu (64×16 đoạn đầu) & gio_hang
  preview.put(gachPho, 6, 180);
  preview.put(ref('duong_gach.xong'), 78, 180, 0, 0, 64, 16);
  preview.put(ref('gio_hang'), 152, 180);
  preview.put(ref('gio_hang_rong'), 172, 180);

  fs.mkdirSync(path.dirname(XEM), { recursive: true });
  preview.scale(6).save(XEM);
}

const nhapIdx = process.argv.indexOf('--nhap');
if (nhapIdx >= 0 && process.argv[nhapIdx + 1]) {
  const dir = process.argv[nhapIdx + 1];
  fs.mkdirSync(dir, { recursive: true });
  const congLang = P.load(path.join(ART, 'cong_lang.xong.png'));
  const nguoi = P.load(path.join(ART, 'anh_doan.png')).crop(0, 0, 24, 32);
  const sheet = new P(216, 60).rect(0, 0, 216, 60, M.co[3]);
  sheet.put(congCho, 6, 6);
  sheet.put(nguoi, 78 + 20, 6 + 16);
  sheet.put(congCho, 78, 6);
  sheet.put(congLang, 148, 6);
  sheet.scale(3).save(path.join(dir, 'cong_cho_v2_3x.png'));
  sheet.scale(6).save(path.join(dir, 'cong_cho_v2_6x.png'));
}
console.log('Đã ghi cong_cho.xong.png (sửa mới), giữ nguyên 8 PNG kia và ghi art_src/xem_thu/pho_cho_lo1b.png.');
