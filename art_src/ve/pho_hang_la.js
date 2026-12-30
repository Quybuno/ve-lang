// Vẽ 4 món hàng lạ Phố chợ (mới hoàn toàn, không dùng pho_cho_lo3.js):
// - roi_nuoc.xong.png (16 x 30)
// - tranh_ca.xong.png (16 x 32)
// - quat_giay.xong.png (16 x 24)
// - trau_dat.xong.png (16 x 24)
// Chạy: node art_src/ve/pho_hang_la.js [round_tag]

const fs = require('fs');
const path = require('path');
const P = require('../../tools/hinh/png.js');
const M = require('../../tools/hinh/mau.js');

const ROOT = path.join(__dirname, '../..');
const ART = path.join(ROOT, 'game/art');
const SOAT = path.join(ROOT, 'art_src/soat');
fs.mkdirSync(SOAT, { recursive: true });

// Bảng màu hợp lệ mục 4 & 6.3 của docs/ART_UI_SPEC.md
const VALID = new Set([
  M.vien[0],
  ...M.co, ...M.la, ...M.laHa, ...M.dat, ...M.tranh, ...M.vach, ...M.go, ...M.goToi,
  ...M.treKho, ...M.da, ...M.gach, ...M.nuoc, ...M.ngoi, ...M.voi, ...M.thoc, ...M.tre,
  ...M.stone, ...M.vua,
  '#3E7A3B', '#559243', '#6CA94A', '#83BB54', '#A4CF69', '#CDE794',
  '#77782E', '#95933A', '#B1AA46', '#C4BB55', '#D9CE70', '#EFE6A0',
  '#5F7350', '#788A5E', '#909E6C', '#A3AE7C', '#BAC395', '#DADFBE',
  '#2A3A20', '#46552A', '#6B7434', '#97943F', '#C2B553', '#E6DA84',
  '#20352C', '#34503E', '#4E6B50', '#6E8A63', '#98AD80', '#C6D3A8',
  '#24491F', '#35692A', '#4F8D30', '#74B43A', '#A2D24C', '#D8F07E',
  '#1D4A24', '#2A6A2C', '#3F8C35', '#5FAE3F', '#8CCB4E', '#C6EA7C',
  '#8A5A1E', '#B07A28', '#D09A36', '#E6B94C', '#F4D673', '#FFF0B0',
  '#4E7A64', '#6A9A84', '#8DB8A0', '#B0D2B8', '#D8EBD0',
  '#4A332B', '#63453A', '#7C5848', '#946D58', '#AE8870',
  '#24503F', '#3D7050', '#639A64', '#96C480', '#CBE8AE',
  '#865A2B', '#BD8A45', '#E2B765', '#F7DC97', '#FFF3CB',
  '#2C222F', '#6F463C', '#A35A36', '#3F5A8C', '#4A8A58', '#B9373A', '#CC8D38', '#6B4336',
]);

const O = M.vien[0];
const RED = '#B9373A';
const TOC = '#2C222F';

function validate(name, p, w, h) {
  if (p.w !== w || p.h !== h) throw new Error(`${name}: size ${p.w}x${p.h} != ${w}x${h}`);
  for (let y = 0; y < h; y++) {
    for (let x = 0; x < w; x++) {
      const i = (y * w + x) * 4;
      const a = p.d[i + 3];
      if (a !== 0 && a !== 255) throw new Error(`${name} (${x},${y}) alpha=${a}`);
      if (a === 255) {
        const c = p.get(x, y);
        if (!VALID.has(c)) throw new Error(`${name} (${x},${y}) invalid color ${c}`);
      }
    }
  }
}

function fromGrid(rows, pal, w, h) {
  if (rows.length !== h) throw new Error(`rows=${rows.length} != h=${h}`);
  const p = new P(w, h);
  for (let y = 0; y < h; y++) {
    const r = rows[y];
    if (r.length !== w) throw new Error(`row ${y} len=${r.length} != w=${w}`);
    for (let x = 0; x < w; x++) {
      const ch = r[x];
      if (ch === '.' || ch === ' ') continue;
      const c = ch === '#' ? O : pal[ch];
      if (!c) throw new Error(`unknown char '${ch}' at (${x},${y})`);
      p.set(x, y, c);
    }
  }
  return p;
}

// 1. roi_nuoc.xong.png (16 x 30) — Vòng 4 (hoàn thiện miệng cười cân, hai tay dang sinh động, sóng cuộn rõ)
function drawRoiNuoc() {
  const pal = {
    t: TOC,           // tóc đen
    s: M.da[3],       // da sơn bóng sáng
    d: M.da[2],       // da chính
    a: M.da[1],       // da bóng
    k: M.da[0],       // bóng sâu da
    R: M.ngoi[4],     // sơn son sáng
    r: RED,           // sơn son đỏ chính
    m: M.ngoi[1],     // sơn son tối
    g: M.thoc[4],     // thếp vàng sáng
    y: M.thoc[2],     // thếp vàng tối
    W: M.nuoc[5],     // bọt sóng trắng
    w: M.nuoc[4],     // sóng sáng
    b: M.nuoc[2],     // sóng xanh
    B: M.nuoc[1],     // sóng tối
    G: M.goToi[2],    // đế gỗ
    e: M.goToi[1],    // đế gỗ tối
  };
  const rows = [
    '.......##.......', // 0 đỉnh chỏm tóc đào
    '......#tt#......', // 1 chỏm tóc tròn
    '......#rr#......', // 2 dây đỏ thắt gọn
    '....###tt###....', // 3 đầu tròn rộng
    '...#ttssssat#...', // 4
    '...#ts#ss#da#...', // 5 mắt cười tươi
    '...#ssddddaa#...', // 6 má phính
    '.##.#sdrraa#....', // 7 tay trái giơ cao vẫy + miệng cười cân giữa
    '#ss#..##aa##.##.', // 8 cổ thắt rõ + tay phải dang lên
    '#sda###rgrr##da#', // 9 cả hai tay dang rộng hết 16 px
    '.#sdarRRrrRRdaa#', // 10
    '..###rRRgRRRda#.', // 11 khe hở dưới hai nách rõ
    '....#rRRRRrm###.', // 12 bụng tròn sơn son thếp vàng
    '....#rRrrrrm#...', // 13
    '....#rRrrrrm#...', // 14
    '....#ggggggy#...', // 15 đai thếp vàng
    '....#rRRrrrm#...', // 16 khố sơn son
    '....#rrggrmm#...', // 17
    '....#rm##mm#....', // 18 tách hai đùi
    '....#da##ak#....', // 19 hai chân rối
    '....#da##ak#....', // 20
    '.##.#da##ak#.##.', // 21 hai đầu sóng cuộn nhô cong
    '#WW##da##ak##WW#', // 22 ngọn sóng bạc đầu
    '#WwbWww##wwWbwW#', // 23 bệ sóng cuộn xoắn
    '.#wbWwwWWwwWbw#.', // 24
    '#WbbwwWWWWwwbbW#', // 25 chân sóng tràn hai bên
    '#bBbbbwwwwbbbBb#', // 26
    '.#BBBBbbbbBBBB#.', // 27
    '..#GGGGGGeeee#..', // 28 đế gỗ
    '...##########...', // 29
  ];
  const p = fromGrid(rows, pal, 16, 30);
  validate('roi_nuoc.xong', p, 16, 30);
  return p;
}

// 2. tranh_ca.xong.png (16 x 32) — Vòng 4 (râu cá nối mượt, đầu & mắt cá sắc nét, trăng tròn sáng)
function drawTranhCa() {
  const pal = {
    L: M.go[4],       // sào gỗ sáng
    l: M.go[3],       // sào gỗ chính
    g: M.go[1],       // sào gỗ tối
    p: M.vua[5],      // giấy điệp sáng
    q: M.vua[4],      // giấy điệp nhạt
    v: M.vua[3],      // bóng sào trên giấy
    S: M.nuoc[5],     // nền trời xanh thật nhạt
    s: M.nuoc[4],     // nền trời dịu
    Y: M.thoc[5],     // mặt trăng sáng
    y: M.thoc[3],     // mặt trăng vàng
    o: M.thoc[2],     // viền vàng / râu & vây cá
    R: M.ngoi[4],     // cá chép bắt sáng
    r: RED,           // cá chép đỏ chính
    m: M.ngoi[1],     // sống lưng / bóng cá
    f: M.voi[5],      // bụng cá sáng
    W: M.nuoc[4],     // sóng sáng
    b: M.nuoc[2],     // sóng xanh
    B: M.nuoc[1],     // sóng đậm
    c: M.treKho[2],   // dây treo
  };
  const rows = [
    '.......##.......', // 0
    '......#cc#......', // 1 dây chữ V hở thoáng
    '.....#c..c#.....', // 2
    '....#c....c#....', // 3
    '################', // 4 sào gỗ trên rộng 16 px
    '#Lllllllllllllg#', // 5
    '##gggggggggggg##', // 6 thân tranh hẹp hơn sào
    '.#vvvvvvvssssv#.', // 7 bóng sào + nền trời xanh
    '.#SSSSSSssYYss#.', // 8 mặt trăng tròn 4x4
    '.#SSSSSSsYYyys#.', // 9
    '.#SSSSSSsYyyos#.', // 10
    '.#ppppSSssyoSs#.', // 11
    '.#ppppppoopppp#.', // 12 râu cá vàng vươn nhẹ lên trăng
    '.#pppRR#Ropppp#.', // 13 đầu cá chép ngẩng lên nhìn trăng
    '.#ppRRfRrrpppp#.', // 14 cổ cá + vây lưng
    '.#ppRffRrrropp#.', // 15 thân cá uốn cong mềm
    '.#ppRffRrrrmpp#.', // 16
    '.#pppRffrrrmpp#.', // 17
    '.#pppoRfRrmppp#.', // 18 vây bụng vàng
    '.#pppppRrmpppp#.', // 19 eo đuôi thắt thon
    '.#pppprrmRoppp#.', // 20 đuôi xòe chẽ hai
    '.#ppprRppprRpp#.', // 21 hai cánh đuôi chẽ rộng
    '.#qppppppppppq#.', // 22 khoảng giấy thoáng
    '.#WWbWWbbWWbWW#.', // 23 mặt nước sóng xanh
    '.#bWWbbyyybbWb#.', // 24 bóng trăng vàng phản chiếu
    '.#bBBBBBBBBBBb#.', // 25
    '##gggggggggggg##', // 26
    '#Lllllllllllllg#', // 27 sào gỗ dưới
    '######gggg######', // 28
    '......#yr#......', // 29 tua đỏ
    '......#rm#......', // 30
    '.......##.......', // 31
  ];
  const p = fromGrid(rows, pal, 16, 32);
  validate('tranh_ca.xong', p, 16, 32);
  return p;
}

// 3. quat_giay.xong.png (16 x 24) — Vòng 4 (vòm cung tròn mềm hơn, nan quạt tỏa sắc nét hơn)
function drawQuatGiay() {
  const pal = {
    p: M.vua[5],      // giấy quạt sáng
    q: M.vua[4],      // giấy quạt chính
    v: M.vua[3],      // bóng giấy quạt
    R: M.ngoi[4],     // viền son sáng / mặt trời
    r: RED,           // viền son đỏ
    l: M.la[3],       // lá tre vẽ trên quạt
    L: M.la[2],       // cành tre đậm
    T: M.treKho[4],   // nan tre sáng
    t: M.treKho[3],   // nan tre chính
    k: M.treKho[1],   // rãnh nan tre tối
    G: M.go[4],       // giá gỗ sáng
    g: M.go[3],       // giá gỗ chính
    d: M.go[1],       // giá gỗ tối
    y: M.thoc[4],     // chốt đồng
  };
  const rows = [
    '................', // 0
    '................', // 1
    '................', // 2
    '................', // 3
    '.....######.....', // 4 đỉnh vòm bán nguyệt cong mượt
    '...##RRRRRR##...', // 5 viền son đỏ mép ngoài
    '.##RRppppppRR##.', // 6
    '#RRppplppRRppqR#', // 7 họa tiết cành tre + mặt trời đỏ
    '#RppTpLppRRpTqR#', // 8 nếp gấp nan tỏa đều từ tâm!
    '#RppkppkppkppvR#', // 9 đường nan đậm sắc nét
    '#rTppkpTppkpTvr#', // 10
    '#rTtkTtktTkTtvr#', // 11 chân lá giấy rộng hết 16 px
    '#kTtkTtTtTkTttk#', // 12 hàng nan tre lộ rõ dọc đáy quạt
    '###kTtkTtTtkT###', // 13 thu gọn mạnh -> dáng quạt nửa vòng rõ rệt
    '...##kTtTtk##...', // 14 nan hội tụ về chốt
    '.....#tTtk#.....', // 15
    '.....#t#yk#.....', // 16 chốt quạt đồng
    '....#GGyygg#....', // 17 ngàm đỡ nhỏ
    '.....#Gggd#.....', // 18 trụ giá thanh mảnh
    '....#GGggdd#....', // 19
    '..##GGGggddd##..', // 20 đế giá gỗ cong vững chãi
    '.#GGGggggggddd#.', // 21
    '.#ddd######ddd#.', // 22 hai mấu chân đế thanh thoát
    '.#####....#####.', // 23 chạm đáy y=23
  ];
  const p = fromGrid(rows, pal, 16, 24);
  validate('quat_giay.xong', p, 16, 24);
  return p;
}

// 4. trau_dat.xong.png (16 x 24) — Vòng 4 (nâng cậu bé + sáo lên 1 px -> hở thoáng rõ giữa sáo và cặp sừng cong!)
function drawTrauDat() {
  const pal = {
    L: M.gach[5],     // đất nung sáng nhất
    h: M.gach[4],     // đất nung sáng
    c: M.gach[3],     // đất nung chính
    s: M.gach[2],     // đất nung tối vừa
    d: M.gach[1],     // đất nung tối
    k: M.gach[0],     // mắt / rãnh khắc
    B: M.dat[5],      // đất nung sáng hơn cho cậu bé
    b: M.dat[4],      // thân cậu bé
    a: M.dat[2],      // bóng cậu bé
    f: M.treKho[5],   // sáo tre sáng
    t: M.treKho[3],   // sáo tre chính
  };
  const rows = [
    '.........##.....', // 0 chỏm tóc nhỏ
    '.......##BB##...', // 1 đầu tròn rõ của cậu bé
    '......#BBBba#...', // 2
    '......#B#BBa#...', // 3 mặt nghiêng trái
    '..#####BBbaa#...', // 4 sáo ngang đặt dưới cằm
    '.#ffft#bBba#....', // 5 cây sáo tre mảnh + tay cầm sáo!
    '..#####Bbaa#....', // 6 khoảng trời hở rõ giữa sáo và cặp sừng bên dưới!
    '.......#bbaa#...', // 7 eo & lưng cậu bé
    '.##..#.#bbaa#...', // 8 ngọn cặp sừng trâu cong chữ U tách biệt hoàn toàn với sáo!
    '#Lh#.#h#Bbaa##..', // 9 cặp sừng cong vút lên
    '#hc#.#c#Bbaaccs#', // 10 gốc sừng gắn trán trâu + lưng trâu tròn
    '.#hc#Lhcbhccccs#', // 11 đầu trâu + chân cậu bé vắt hông
    '#Lhcckccbhccccs#', // 12 mắt trâu + thân trâu ngang mập
    '#hcccccccbaccsd#', // 13 mõm trâu + mông trâu + đuôi
    '#cckccss#cccsdd#', // 14 mũi trâu
    '.#ccsss#hcccssd#', // 15 hàm trâu
    '..#####hccccsdd#', // 16 ngực & bụng tròn mập
    '...#Lhcccsssdd#.', // 17
    '...#hcsssddddk#.', // 18
    '...#cck####ddk#.', // 19 khe hở dưới bụng rộng tách hai cặp chân
    '...#csd#..#ddk#.', // 20 chân trước & chân sau ngắn chắc
    '...#csd#..#ddk#.', // 21
    '...#kkk#..#kkk#.', // 22 móng trâu
    '...#####..#####.', // 23 chạm đáy y=23
  ];
  const p = fromGrid(rows, pal, 16, 24);
  validate('trau_dat.xong', p, 16, 24);
  return p;
}

function makeSheet(items, tag) {
  const scale = 6;
  const pad = 16;
  const refs = [
    ['tranh_ga.xong', P.load(path.join(ART, 'tranh_ga.xong.png'))],
    ['den_keo_quan.xong', P.load(path.join(ART, 'den_keo_quan.xong.png'))],
    ['trong_com.xong', P.load(path.join(ART, 'trong_com.xong.png'))],
    ['binh_men.xong', P.load(path.join(ART, 'binh_men.xong.png'))],
  ];
  const cols = Math.max(items.length, refs.length);
  const cellW = 16 * scale + pad;
  const cellH = 32 * scale + pad;
  const W = cols * cellW + pad;
  const H = 3 * cellH + pad;
  const bg = new P(W, H).rect(0, 0, W, H, M.co[3]);

  items.forEach(([name, pic], i) => {
    bg.put(pic.scale(scale), pad + i * cellW, pad + (32 - pic.h) * scale);
  });
  items.forEach(([name, pic], i) => {
    const sil = new P(pic.w, pic.h);
    for (let y = 0; y < pic.h; y++)
      for (let x = 0; x < pic.w; x++)
        if (pic.get(x, y)) sil.set(x, y, O);
    bg.put(sil.scale(scale), pad + i * cellW, pad + cellH + (32 - pic.h) * scale);
  });
  refs.forEach(([name, pic], i) => {
    bg.put(pic.scale(scale), pad + i * cellW, pad + 2 * cellH + (32 - pic.h) * scale);
  });

  const out = path.join(SOAT, `pho_hang_la_${tag}.png`);
  bg.save(out);
  console.log('Saved review:', out);
}

const tag = process.argv[2] || 'r4';
const items = [
  ['roi_nuoc.xong', drawRoiNuoc()],
  ['tranh_ca.xong', drawTranhCa()],
  ['quat_giay.xong', drawQuatGiay()],
  ['trau_dat.xong', drawTrauDat()],
];

for (const [name, pic] of items) {
  pic.save(path.join(ART, `${name}.png`));
  console.log('Wrote game/art/' + name + '.png');
}
makeSheet(items, tag);
