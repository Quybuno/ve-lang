// Hình của phần mùa gặt đổi công, vẽ bằng mã theo art_src/de_bai/mua_gat_doi_cong.md.
// Chạy: node tools/hinh/doi_cong.js. Chỉ ghi chín tệp của đề bài, không đụng hình khác.
const P = require('./png.js'), M = require('./mau.js'), { from, outline, tool } = require('./khung.js'), path = require('path'), fs = require('fs');
const O = M.vien[0], G = M.go, D = M.goToi, K = M.treKho, T = M.tre, B = M.gach, V = M.vua, S = M.stone, R = M.tranh, Y = M.thoc;
// Bảng màu mục 4.1 (không có sẵn trong mau.js) và màu giấy của bong bóng nghĩ trong đề bài.
const LUA_THU = ['#8A5A1E', '#B07A28', '#D09A36', '#E6B94C', '#F4D673', '#FFF0B0'];
const DAT_LUONG = ['#4A332B', '#63453A', '#7C5848', '#946D58', '#AE8870'];
const NUOC_RUONG_1 = '#6A9A84';
const GIAY = '#F7E8C2';

const save = (p, n) => p.save(path.join(__dirname, '../../game/art', n + '.png'));

// ---- 1-3. Bong bóng tâm trạng (16 × 16): nền giấy #F7E8C2, viền 1 px, đuôi kín ở giữa cạnh dưới ----
const BUBBLE = [
  '................',
  '..############..',
  '.#hhpppppppppp#.',
  '#hppppppppppppd#',
  '#hppppppppppppd#',
  '#pppppppppppppd#',
  '#pppppppppppppd#',
  '#pppppppppppppd#',
  '#pppppppppppppd#',
  '#pppppppppppppd#',
  '#ppppppppppppdd#',
  '.#ppdddddddddd#.',
  '..#####pp#####..',
  '......#pd#......',
  '.......##.......',
  '................',
];
// Đưa đuôi chạm sát đáy khung (y = 15) để gốc hình rơi đúng giữa cạnh dưới.
const bubble = (iconRows, colors, ox = 2, oy = 4) => {
  const q = new P(16, 16);
  q.put(from(BUBBLE, { p: GIAY, h: V[5], d: V[3] }), 0, 1);
  if (iconRows) q.put(from(iconRows, colors), ox, oy);
  return q;
};

// tam_trang.khat (16 × 16): bát nước chè xanh gọn rõ khi phóng 3 lần (vữa + tre tươi).
save(bubble([
  '..oooooooo..',
  '.obgGGGggbo.',
  '.oGLLGGggbo.',
  '.oHbbbbbbho.',
  '..oHbbbhhho.',
  '...oHhhho...',
  '....oooo....',
], {
  o: V[0], b: V[4], H: V[5], h: V[2],
  g: T[2], G: T[3], L: T[5],
}, 2, 4), 'tam_trang.khat');

// tam_trang.met (16 × 16): hai cọc gỗ tối 1 px giữ nguyên (x=3, x=12, y=4..11),
// võng cong bậc thang 1 px rõ rệt từ y=6 xuống đáy y=10 (dày 2 px: tre khô bậc 3 + viền dưới bậc 0),
// người nằm rõ: đầu 3 × 3 px (tóc #2C222F trên & ngoài trái + da #EBAC7C) nhô trên mép võng, áo đỏ gạch 5 × 2 nằm theo đường cong, bàn chân 1 px da nhô ở đầu phải.
save(bubble([
  'G.hhh....G', // y=4: đỉnh cọc + hàng tóc trên của đầu 3×3
  'G.hss....G', // y=5: tóc bên ngoài + da mặt nhô hẳn lên trên võng
  'Gchss..scG', // y=6: dây buộc võng hai đầu + đáy đầu 3×3 + 1 px bàn chân da nhô đầu phải
  'GcKrrrrrcG', // y=7: võng bước xuống 1 px + hàng trên thân áo đỏ gạch 5 px
  'G.cKrrrKcG', // y=8: đường cong võng + hàng dưới thân áo ôm theo lòng võng
  'G..cKKKc.G', // y=9: lòng võng tre khô bậc 3 cong mềm
  'G...ccc..G', // y=10: viền dưới võng tre khô bậc 0 chạm y=10
  'G........G', // y=11: chân cọc
], {
  G: G[0],
  c: K[0], K: K[3],
  s: M.da[2], h: M.toc[0], r: B[2],
}, 3, 4), 'tam_trang.met');

// tam_trang.vui (16 × 16): một nốt nhạc đơn rõ nét, màu gỗ tối.
save(bubble([
  '.....mm.....',
  '.....mMM....',
  '.....m.MM...',
  '.....m..M...',
  '.....m......',
  '..MMmm......',
  '.MMmMm......',
  '..mmm.......',
], {
  m: D[0], M: D[2],
}, 2, 4), 'tam_trang.vui');

// ---- 4. hoi.mam_com (32 × 22): mâm cơm mới đặt trên chiếu ----
// Chiếu cói viền đỏ, mâm tròn ở giữa, nồi cơm gạo mới bốc hơi, đĩa rau luộc xanh, đĩa cá, bát đũa xếp quanh.
{
  const p = new P(32, 22);
  // Chiếu cói trải dưới (x=1..30, y=9..20), viền đỏ gạch sân, sợi cói vàng thóc.
  for (let y = 9; y <= 20; y++) {
    for (let x = 1; x <= 30; x++) {
      const border = y === 9 || y === 20 || x === 1 || x === 30;
      const stripe = y === 11 || y === 18;
      p.set(x, y, border ? B[2] : stripe ? B[3] : Y[(x + y) % 3 === 0 ? 2 : 3]);
    }
  }
  // Mâm tròn đặt trên chiếu (tâm 15.5, 14.2, bán kính 10.8 × 5.8).
  for (let y = 8; y <= 20; y++) {
    for (let x = 4; x <= 27; x++) {
      const u = (x - 15.5) / 10.8, v = (y - 14.2) / 5.7, r = u * u + v * v;
      if (r <= 1) {
        p.set(x, y, r > 0.78 ? (y < 14 ? B[3] : B[1]) : (y < 13 ? Y[4] : Y[2]));
      }
    }
  }
  // Bát cơm nhỏ xếp quanh mâm (3 bát trắng vữa) + 2 đôi đũa đặt gọn cạnh bát.
  const bowl = (bx, by) => {
    p.put(from([
      '.hhh.',
      'hWWWh',
      'hbbbv',
      '.vvv.',
    ], { h: V[1], W: V[5], b: V[4], v: V[2] }), bx, by);
  };
  bowl(2, 15);
  bowl(25, 15);
  bowl(25, 10);
  // Đôi đũa đặt trên chiếu bên trái (phía trước nồi cơm).
  p.rect(2, 11, 4, 1, B[1]).rect(2, 13, 4, 1, B[1]);
  p.set(2, 11, Y[4]).set(2, 13, Y[4]);

  // Nồi cơm gạo mới ở góc trên trái mâm (x=6..14, y=5..12): nồi đất nung tròn + cơm trắng vun cao.
  p.put(from([
    '..www..',
    '.wWWWw.',
    'bWWWWWb',
    'bBBBBB.',
    'bCCcccB',
    '.bcccB.',
    '..BBB..',
  ], {
    w: V[4], W: V[5],
    b: B[1], C: B[4], c: B[3], B: B[2],
  }), 7, 5);
  p.set(13, 8, B[1]); // mép miệng nồi phải

  // Đĩa rau luộc ở góc trên phải mâm (x=16..24, y=8..13): đĩa vữa + rau luộc xanh tươi.
  p.put(from([
    '..gGGGg..',
    '.gGGgGGg.',
    'vgGGGGggv',
    '.vVVVVVv.',
    '..vvvvv..',
  ], {
    g: T[2], G: T[4],
    v: V[1], V: V[5],
  }), 15, 8);
  p.set(18, 8, T[5]).set(20, 9, T[5]).set(17, 10, T[1]);

  // Đĩa cá ở giữa phía trước mâm (x=9..21, y=13..18): đĩa trắng sạch, con cá lưng sáng, chấm mắt rõ, đuôi chẻ nổi bật.
  p.put(from([
    '..vvvvvvvvv..',
    '.vVVVVVVVVVv.',
    'vVVlLLLLfVfVv',
    'vVeFFFFffVVVv',
    '.vVVbbbbVfVVv',
    '..vvvvvvvvv..',
  ], {
    v: V[1], V: V[5],
    e: B[0], l: Y[4], L: B[5], f: B[2], F: B[4], b: B[2],
  }), 9, 13);
  // Đuôi chẻ chữ V sắc nét trên nền đĩa trắng sạch: gốc đuôi (17,15), hai chĩa (18,14) & (18,16), khe trắng (18,15).
  p.set(17, 14, V[5]).set(17, 15, B[3]).set(17, 16, V[5]);
  p.set(18, 14, B[3]).set(18, 15, V[5]).set(18, 16, B[2]);
  p.set(19, 14, V[5]).set(19, 15, V[5]).set(19, 16, V[5]).set(19, 17, V[5]);
  p.set(20, 15, V[5]).set(20, 16, V[5]);

  // Viền ngoài 1 px quanh mâm cơm, sau đó thêm hơi cơm bốc lên nhẹ phía trên nồi.
  const out = outline(p);
  out.set(9, 3, V[5]).set(10, 2, V[5]).set(10, 1, V[4]);
  out.set(12, 3, V[5]).set(13, 2, V[4]);
  save(out, 'hoi.mam_com');
}

// ---- 5. hoi.bo_lua (16 × 20): bó lúa chín dựng đứng, buộc lạt giữa, thân rạ sọc dọc đáy cắt lởm chởm, bông rủ hai bên thấy hạt ----
{
  const L = LUA_THU;
  const p = new P(16, 20);
  // Bông lúa chín rủ thành từng chùm cong xuống hai bên (thấy rõ từng cụm hạt vàng sáng tối), KHÔNG ô bàn cờ.
  const top = [
    '...hH..Hh.....',
    '.hHHlhHHHlH...',
    'hHlHlhHlHllHd.',
    'Hl.d.HlHl.llHd',
    'l..d.lLll...ld',
    'd....dLLd....d',
    '.....dLLd.....',
    '.....dLLd.....',
  ];
  p.put(from(top, {
    h: L[5], H: L[4], L: L[3], l: L[2], d: L[1],
  }), 1, 1);
  // Nút lạt buộc thắt gọn ở eo (y=9..10, x=5..10), có đầu lạt nhỏ thò sang phải.
  p.rect(5, 9, 6, 2, R[0]).rect(5, 9, 4, 1, R[1]).set(6, 9, R[4]).set(7, 9, R[3]).set(11, 10, R[1]);
  // Thân rạ nửa dưới (y=11..18): các cọng thẳng đứng sọc dọc 1 px đậm nhạt xen nhau, loe nhẹ, đáy cắt lởm chởm từng cọng.
  // Mỗi cọng: [x ở eo, x ở đáy, màu cọng, y kết thúc ở đáy (17 hoặc 18 để cắt lởm chởm)].
  const stalks = [
    [5, 3, R[4], 18],
    [5, 4, R[2], 17],
    [6, 5, R[4], 18],
    [7, 6, R[3], 18],
    [7, 7, R[1], 17],
    [8, 8, R[3], 18],
    [9, 9, R[2], 18],
    [9, 10, R[1], 17],
    [10, 11, R[2], 18],
    [10, 12, R[1], 17],
  ];
  for (const [x0, x1, col, yEnd] of stalks) {
    for (let y = 11; y <= yEnd; y++) {
      const t = (y - 11) / 7;
      const x = Math.round(x0 + (x1 - x0) * t);
      p.set(x, y, col);
    }
  }
  // Lấp kín khe giữa eo mà vẫn giữ nguyên sọc dọc, chỉ mở lởm chởm ở đúng hàng đáy y=18.
  for (let y = 11; y <= 17; y++) {
    const left = Math.round(5 - (y - 11) * 2 / 6);
    const right = Math.round(10 + (y - 11) * 2 / 6);
    for (let x = left; x <= right; x++) {
      if (!p.get(x, y)) p.set(x, y, x < 7 ? R[3] : x < 10 ? R[2] : R[1]);
    }
  }
  // Đảm bảo bóng nhẹ ngay dưới dây buộc lạt.
  for (let x = 5; x <= 10; x++) p.set(x, 11, x < 8 ? R[2] : R[1]);
  save(outline(p), 'hoi.bo_lua');
}

// ---- 6. hoi.quang_ganh (32 × 20): đòn gánh mảnh ở y=1..4, 2 sợi dây quang 1 px không viền hở cỏ cao >= 5 px, thúng rộng 14 × 6 đan 2 nét ngang, lúa cao 2 px ----
{
  const p = new P(32, 20), L = LUA_THU;
  // Đòn gánh mảnh (y=1..3, viền ngoài ở y=0..4), cong vòm nhẹ.
  for (let x = 2; x <= 29; x++) {
    const arch = (x >= 11 && x <= 20) ? 0 : (x >= 6 && x <= 25) ? 1 : 2;
    const y = 1 + arch;
    p.set(x, y, x < 17 ? K[5] : K[4]);
    if (x >= 7 && x <= 24) p.set(x, y + 1, x % 7 === 0 ? K[1] : K[2]);
  }
  // Hai thúng rộng 14 px (gồm viền: trái x=1..14, phải x=17..30), vành ở y=13, cao 6 px (y=13..18, viền đáy ở y=19).
  const drawBasket = bx => {
    // Lúa vàng chín vun thấp, chỉ cao 2 px trên vành (y=11..12).
    p.put(from([
      '..hHHlHh..',
      'hHHlHHlHHl',
    ], { h: L[5], H: L[4], l: L[2] }), bx + 1, 11);
    // Thân thúng 12 px ruột (+ 2 px viền = 14 px), cao 6 px (y=13..18), đáy thu nhẹ, đan 2 nét ngang rõ ràng.
    p.put(from([
      'eeeeEEEEEEEk', // y=13: vành sáng rõ
      'KKKKKKKKkkkd', // y=14: thân trên
      'dddddddddddd', // y=15: nét đan ngang 1
      '.KKKKKKKKkd.', // y=16: thân giữa
      '.dddddddddd.', // y=17: nét đan ngang 2
      '..kkkddddd..', // y=18: đáy thu nhẹ sát đất
    ], { e: K[5], E: K[4], K: K[3], k: K[2], d: K[1] }), bx, 13);
  };
  drawBasket(2);
  drawBasket(18);

  // Viền ngoài 1 px quanh đòn gánh, đống lúa và hai thúng TRƯỚC khi vẽ dây quang (để dây quang không bị bọc viền tối).
  const out = outline(p);
  // Vẽ hai sợi dây quang 1 px màu tre khô bậc 0 (K[0]) toả chéo từ đầu đòn (y=4) xuống hai mép vành thúng (y=13).
  // Giữa hai sợi dây để trong suốt hoàn toàn để thấy cỏ xuyên qua (vùng trống cao 6-7 px từ y=4 tới y=10).
  const rope = (x0, y0, x1, y1) => {
    const steps = Math.max(Math.abs(x1 - x0), Math.abs(y1 - y0));
    for (let i = 0; i <= steps; i++) {
      const rx = Math.round(x0 + (x1 - x0) * i / steps);
      const ry = Math.round(y0 + (y1 - y0) * i / steps);
      if (!out.get(rx, ry)) out.set(rx, ry, K[0]);
    }
  };
  // Quang trái (đầu đòn x=7..8, y=4 -> mép vành x=2 và x=13, y=13)
  rope(7, 4, 2, 12);
  rope(8, 4, 13, 12);
  // Quang phải (đầu đòn x=23..24, y=4 -> mép vành x=18 và x=29, y=13)
  rope(23, 4, 18, 12);
  rope(24, 4, 29, 12);
  save(out, 'hoi.quang_ganh');
}

// ---- 7. ruong_rao (32 × 16, hai ô 16 × 16): nền phẳng 1 màu, 3-4 gợn bùn thấu kính nằm ngang thon hai đầu, 1 vũng nước cong có bờ tối dưới, vết chân bầu dục bỏ góc chỉ ở ô 2 ----
{
  const E = DAT_LUONG, W = NUOC_RUONG_1;
  const p = new P(32, 16);
  // Nền bùn ẩm một màu phẳng E[1].
  p.rect(0, 0, 32, 16, E[1]);

  // Gợn bùn hình thấu kính nằm ngang (dài 5..9 px, cao 1..2 px, hai đầu thon 1 px, không góc vuông), tự cuộn mượt trong 16 px.
  const lens = (ox, x0, y0, len, h, col) => {
    const put = (x, y) => p.set(ox + ((x % 16) + 16) % 16, ((y % 16) + 16) % 16, col);
    if (h === 1) {
      for (let i = 0; i < len; i++) put(x0 + i, y0);
    } else {
      // Hàng dưới rộng len, hàng trên thu 2 px mỗi bên (hoặc 1-2 px) để hai đầu thon đúng 1 px, không tạo góc vuông.
      const inset = len >= 7 ? 2 : 1;
      for (let i = inset; i < len - inset; i++) put(x0 + i, y0);
      for (let i = 0; i < len; i++) put(x0 + i, y0 + 1);
    }
  };
  // Vũng nước mảnh cong tự nhiên (dài 5..8 px, cao 1..2 px) + bờ bùn tối 1 px E[0] ngay phía dưới.
  const puddle = (ox, pts) => {
    const set = new Set(pts.map(([x, y]) => `${x},${y}`));
    for (const [x, y] of pts) {
      p.set(ox + ((x % 16) + 16) % 16, ((y % 16) + 16) % 16, W);
      if (!set.has(`${x},${y + 1}`)) {
        p.set(ox + ((x % 16) + 16) % 16, (((y + 1) % 16) + 16) % 16, E[0]);
      }
    }
  };
  // Vết chân hình bầu dục 2 × 3 px bỏ góc (chỉ 4 px xiên mềm, không góc vuông).
  const footprint = (ox, x, y) => {
    for (const [dx, dy] of [[1, 0], [0, 1], [1, 1], [0, 2]]) {
      p.set(ox + x + dx, y + dy, E[0]);
    }
  };

  // Ô 0 (x=0..15): 4 gợn bùn thấu kính độ dài khác nhau (5, 7, 8, 6 px), có gợn vắt qua mép ô + 1 vũng nước cong dài 7 px.
  lens(0, 13, 1, 7, 2, E[2]);   // vắt qua mép phải->trái (x=13..3), dài 7, cao 2
  lens(0, 6, 5, 8, 2, E[2]);    // giữa phải, dài 8, cao 2
  lens(0, 1, 10, 5, 1, E[2]);   // trái dưới, dài 5, cao 1
  lens(0, 9, 14, 6, 2, E[2]);   // vắt qua mép dưới->trên (y=14..15), dài 6, cao 2
  // Vũng nước cong tự nhiên (dáng uốn mềm, không giống mặt cười) dài 7 px (trái trên -> giữa).
  puddle(0, [[2, 4], [3, 4], [4, 4], [4, 5], [5, 5], [6, 5], [7, 5], [8, 5]]);

  // Ô 1 (x=16..31): 3 gợn bùn thấu kính độ dài và vị trí khác Ô 0 (9, 5, 7 px) + 1 vũng nước cong dài 6 px + cặp vết chân 2 × 3 bỏ góc.
  lens(16, 13, 1, 7, 2, E[2]);  // khớp mượt mép trái-phải với Ô 0 ở x=13..3, y=1..2
  lens(16, 4, 7, 9, 2, E[2]);   // giữa lệch xuống, dài 9, cao 2
  lens(16, 1, 13, 5, 1, E[2]);  // trái dưới, dài 5, cao 1
  lens(16, 9, 14, 6, 2, E[2]);  // khớp mượt mép dưới-trên với Ô 0 ở y=14..15
  // Vũng nước mảnh cong tự nhiên lệch chiều với Ô 0, dài 6 px (dưới phải).
  puddle(16, [[7, 12], [8, 12], [9, 12], [9, 11], [10, 11], [11, 11], [12, 11]]);
  // Hai vết chân bầu dục 2 × 3 px bỏ góc xếp so le (chỉ có ở Ô 1).
  footprint(16, 3, 3);
  footprint(16, 6, 5);

  save(p, 'ruong_rao');
}

// ---- 8. dang.tha_vit (48 × 96): cột giơ lên giữ nguyên; cột bổ xuống vải bay xuôi ngược về phía tay cầm (lệch ~30 độ, dài 6-7 px, cạnh buộc 3 px thon còn 1-2 px, có nếp lượn và khe cỏ giữa đuôi vải với sào) ----
save(tool(t => {
  // Sào tre khô mảnh dài hết khung 24 × 24, đầu ngọn nhô rõ phía trên chỗ buộc cờ.
  const aTip = t.row === 3 ? 9.0 : 9.6;
  t.bar(-8.6, aTip, 0, 0, K[4]);
  for (const n of [-6.5, -3.0, 0.5, 4.0, 7.0]) t.dot(n, 0, K[1]);
  t.dot(aTip, 0, K[5]);

  if (!t.hit) {
    // Cột 0 (giơ lên): giữ nguyên từng điểm ảnh so với vòng hai.
    const aTop = aTip - 1.2;
    const aMid = aTop - 2.0;
    const len = t.row === 3 ? 6.4 : 6.8;
    const waveAt = frac => 0.8 * Math.sin(frac * Math.PI * 1.85 + 0.2);
    for (let s = 0.5; s <= len; s += 0.25) {
      const frac = (s - 0.5) / (len - 0.5);
      const halfW = 2.0 * (1 - frac) + 0.55 * frac;
      const centerA = aMid + waveAt(frac);
      for (let da = -halfW; da <= halfW; da += 0.25) t.dot(centerA + da, s, B[3]);
    }
    for (let s = 1.2; s <= len - 0.8; s += 0.25) {
      const frac = (s - 0.5) / (len - 0.5);
      const centerA = aMid + waveAt(frac);
      t.dot(centerA + 0.35 * (1 - frac * 0.5), s, B[5]);
    }
    t.dot(aTop, 0, B[1]);
    t.dot(aTop - 4.0, 0, B[1]);
  } else {
    // Cột 1 (bổ xuống): vải bay xuôi ngược về phía tay cầm (-u), lệch ~33 độ so với thân sào,
    // dài 7 px, cạnh buộc cao 3 px (aTop - 2 tới aTop), thon còn 1-2 px, một nếp lượn,
    // tách đủ xa ở nửa sau (side tới ~4.3) để thấy rõ khe cỏ xanh giữa đuôi vải và thân sào.
    const aTop = aTip - 1.0;
    const aMid = aTop - 1.0; // tâm cạnh buộc cao 3 px
    const sideDir = t.row === 3 ? -1 : 1; // hàng 3 (phải) và lật sang hàng 2 (trái) bay ngược lên trên thân sào
    const len = 7.0;
    const cosA = 0.82, sinA = 0.57; // ~35 độ lệch khỏi hướng ngược tay cầm (-u)
    const alongOf = d => aMid - cosA * d;
    const sideOf = d => {
      const frac = d / len;
      // Tách thẳng ra ngoài tới side ~4.7 kèm 1 nếp lượn mềm để mở rõ khe cỏ 1-2 px giữa đuôi vải và thân sào.
      return sideDir * (0.4 + sinA * d + 0.5 * Math.sin(frac * Math.PI * 2.0) + 0.35 * frac);
    };
    // Cạnh buộc cao 3 px sát thân sào (aTop - 2 tới aTop).
    for (let a = aTop - 2.0; a <= aTop; a += 0.25) t.dot(a, sideDir * 0.7, B[3]);
    // Lượt 1: tô ruột dải vải gạch sân bậc 3 (B[3]), thon đều từ 3 px ở gốc còn 1-2 px ở đuôi.
    for (let d = 0.6; d <= len; d += 0.2) {
      const frac = (d - 0.6) / (len - 0.6);
      const halfW = 0.85 * (1 - frac) + 0.25 * frac;
      const ca = alongOf(d), cs = sideOf(d);
      for (let w = -halfW; w <= halfW; w += 0.2) {
        t.dot(ca + sinA * w, cs + sideDir * cosA * w, B[3]);
      }
    }
    // Lượt 2: vệt sáng gạch sân bậc 5 (B[5]) chạy dọc nếp lượn trên thân vải.
    for (let d = 1.4; d <= len - 1.0; d += 0.25) {
      const ca = alongOf(d), cs = sideOf(d);
      t.dot(ca + sinA * 0.2, cs + sideDir * cosA * 0.2, B[5]);
    }
    // Hai chấm nút buộc nhỏ trên thân sào (cạnh buộc 3 px).
    t.dot(aTop, 0, B[1]);
    t.dot(aTop - 2.0, 0, B[1]);
  }
}), 'dang.tha_vit');

// ---- 9. dang.thao_nuoc (48 × 96): cái cuốc khơi bờ ruộng, lưỡi đá/sắt sáng dính bùn ở mép ----
save(tool(t => {
  // Cán gỗ chắc tay, đúng góc cầm như dang.don_nen.
  t.bar(-2.5, 9, 0, 0, G[4]);
  t.bar(8.4, 9.4, -1, 0, G[1]);
  // Lưỡi cuốc đá/sắt sáng rõ (S[2..4]).
  t.bar(8.2, 9.4, 1, 5.0, S[2]);
  t.bar(9.1, 9.5, 1.4, 4.8, S[4]);
  t.bar(8.6, 9.0, 1.4, 3.2, S[3]);
  // Bùn tối dính dọc mép lưỡi cuốc (dùng bậc tối của dải gỗ).
  t.bar(8.2, 9.4, 4.0, 5.3, G[1]);
  t.bar(8.7, 9.4, 4.7, 5.3, G[0]);
  t.dot(8.3, 3.4, G[1]);
  // Khi bổ xuống (hit), một chấm bùn nhỏ văng ra cạnh mũi lưỡi.
  if (t.hit) {
    t.dot(10.6, 4.8, G[1]);
  }
}), 'dang.thao_nuoc');

// ---- Kiểm tra kích thước, độ trong và bảng màu ----
const ALLOWED = new Set([
  O, GIAY, ...M.toc,
  ...M.co, ...M.la, ...M.laHa, ...M.dat, ...M.tranh, ...M.vach, ...M.go, ...M.goToi, ...M.treKho,
  ...M.da, ...M.gach, ...M.nuoc, ...M.ngoi, ...M.voi, ...M.thoc, ...M.tre, ...M.stone, ...M.vua,
  ...LUA_THU, ...DAT_LUONG, NUOC_RUONG_1,
]);
const EXPECTED = [
  ['tam_trang.khat', 16, 16],
  ['tam_trang.met', 16, 16],
  ['tam_trang.vui', 16, 16],
  ['hoi.mam_com', 32, 22],
  ['hoi.bo_lua', 16, 20],
  ['hoi.quang_ganh', 32, 20],
  ['ruong_rao', 32, 16],
  ['dang.tha_vit', 48, 96],
  ['dang.thao_nuoc', 48, 96],
];
for (const [name, w, h] of EXPECTED) {
  const f = path.join(__dirname, '../../game/art', name + '.png');
  const p = P.load(f);
  if (p.w !== w || p.h !== h) throw new Error(`${name}: kích thước ${p.w}x${p.h}, cần ${w}x${h}`);
  let badAlpha = 0;
  for (let i = 3; i < p.d.length; i += 4) if (p.d[i] !== 0 && p.d[i] !== 255) badAlpha++;
  const badColors = [...p.colors().keys()].filter(c => !ALLOWED.has(c));
  console.log(`${name}.png: ${p.w}x${p.h}, màu=${p.colors().size}, alphaSai=${badAlpha}, màuNgoàiBảng=${badColors.join(',') || 'không'}`);
  if (badAlpha || badColors.length) throw new Error(`${name}: lỗi alpha hoặc màu ngoài bảng`);
}

// ---- Ghép ảnh xem thử phóng 6 lần đặt cạnh hình mẫu: art_src/xem_thu/mua_gat_doi_cong.png ----
{
  const art = n => P.load(path.join(__dirname, '../../game/art', n + '.png'));
  const view = new P(264, 224).rect(0, 0, 264, 224, M.co[3]);
  // Hàng 1: mẫu manh_giay cạnh 3 bong bóng tâm trạng (khat, met, vui)
  view.put(art('manh_giay'), 6, 11).put(art('tam_trang.khat'), 20, 6).put(art('tam_trang.met'), 42, 6).put(art('tam_trang.vui'), 64, 6);
  // Hàng 2: mẫu hoi.mam_xoi, hoi.mam_qua, hoi.chieu_coi cạnh hoi.mam_com
  view.put(art('hoi.mam_xoi'), 6, 36).put(art('hoi.mam_qua'), 30, 35).put(art('hoi.chieu_coi'), 54, 36).put(art('hoi.mam_com'), 88, 28);
  // Hàng 3: mẫu mon.rom (bó rơm) & mon.thoc (thúng thóc) cạnh hoi.bo_lua, hoi.quang_ganh
  view.put(art('mon.rom').crop(0, 0, 16, 16), 6, 66).put(art('mon.thoc').crop(48, 0, 16, 16), 24, 66).put(art('hoi.bo_lua'), 46, 62).put(art('hoi.quang_ganh'), 68, 62);
  // Hàng 4: mẫu ruong_uot, ruong_nuoc cạnh ruong_rao + lưới 6 × 4 ghép trộn hai ô ruong_rao
  view.put(art('ruong_uot'), 6, 92).put(art('ruong_nuoc').crop(48, 48, 16, 16), 44, 92).put(art('ruong_rao'), 66, 92);
  const r0 = art('ruong_rao').crop(0, 0, 16, 16), r1 = art('ruong_rao').crop(16, 0, 16, 16);
  const grid = [
    [0, 1, 1, 0, 1, 0],
    [1, 0, 0, 1, 0, 1],
    [0, 0, 1, 1, 0, 0],
    [1, 1, 0, 0, 1, 1],
  ];
  for (let gy = 0; gy < 4; gy++) for (let gx = 0; gx < 6; gx++) view.put(grid[gy][gx] ? r1 : r0, 6 + gx * 16, 118 + gy * 16);
  // Nửa phải: mẫu dang.tuoi cạnh dang.tha_vit; mẫu dang.don_nen cạnh dang.thao_nuoc
  view.put(art('dang.tuoi'), 134, 6).put(art('dang.tha_vit'), 190, 6);
  view.put(art('dang.don_nen'), 134, 116).put(art('dang.thao_nuoc'), 190, 116);
  const outDir = path.join(__dirname, '../../art_src/xem_thu');
  fs.mkdirSync(outDir, { recursive: true });
  view.scale(6).save(path.join(outDir, 'mua_gat_doi_cong.png'));
  console.log('Đã ghi art_src/xem_thu/mua_gat_doi_cong.png (phóng 6 lần).');
}
