// Vẽ 2 dấu lạ sạp vắng (16 x 16), cùng kiểu game/art/dau.sap_vang.png:
// - dau.sap_vang_chan.png: mấy vết chân trần còn ướt
// - dau.sap_vang_thu.png: con thú gỗ đẽo nhỏ bằng ngón tay, có sừng hươu, chân ngắn như nghé
// Chạy: node art_src/ve/dau_sap_vang.js [round_tag]

const fs = require('fs');
const path = require('path');
const P = require('../../tools/hinh/png.js');
const M = require('../../tools/hinh/mau.js');

const ROOT = path.join(__dirname, '../..');
const ART = path.join(ROOT, 'game/art');
const SOAT = path.join(ROOT, 'art_src/soat');
fs.mkdirSync(SOAT, { recursive: true });

const O = M.vien[0];
const VALID = new Set([
  O, ...M.nuoc, ...M.go, ...M.goToi, ...M.dat, ...M.treKho, ...M.co, ...M.la, ...M.laHa, ...M.vua,
]);

function validate(name, p) {
  if (p.w !== 16 || p.h !== 16) throw new Error(`${name}: ${p.w}x${p.h}`);
  for (let y = 0; y < 16; y++) {
    for (let x = 0; x < 16; x++) {
      const i = (y * 16 + x) * 4;
      const a = p.d[i + 3];
      if (a !== 0 && a !== 255) throw new Error(`${name} (${x},${y}) alpha=${a}`);
      if (a === 255) {
        const c = p.get(x, y);
        if (!VALID.has(c)) throw new Error(`${name} (${x},${y}) invalid ${c}`);
      }
    }
  }
}

function fromGrid(rows, pal) {
  const p = new P(16, 16);
  for (let y = 0; y < 16; y++) {
    for (let x = 0; x < 16; x++) {
      const ch = rows[y][x];
      if (ch === '.' || ch === ' ') continue;
      const c = ch === '#' ? O : pal[ch];
      if (!c) throw new Error(`unknown '${ch}' at (${x},${y})`);
      p.set(x, y, c);
    }
  }
  return p;
}

// 1. dau.sap_vang_chan.png (16 x 16) — Vòng 3
// Ba vết chân trần hoàn chỉnh còn ướt (cùng ngôn ngữ & màu nước NUOC[0..4] như dau.sap_vang.png):
// mỗi vết có ngón cái cao bên trong + hàng ngón nhỏ hạ dần ra ngoài + ức bàn chân ánh ướt + eo lõm + gót tròn,
// xếp bước so le tiến lên hướng rừng già, điểm 2 giọt nước đọng, KHÔNG có mảnh vụn cụt ở mép!
function drawSapVangChan() {
  const pal = {
    D: M.nuoc[0], // #234E70 mép ướt sâu
    d: M.nuoc[1], // #326B92 nước đọng vừa
    m: M.nuoc[2], // #4C8BB0 bóng ướt chính
    s: M.nuoc[3], // #79B0C6 ánh ướt sáng
    H: M.nuoc[4], // #B0D6D8 đốm phản chiếu nước ướt (y hệt dau.sap_vang.png)
  };
  const rows = [
    '................', // 0
    '..m.m...........', // 1 vết 1 (trên-trái, chân trái): ngón chân gọn 1 px như dau.sap_vang.png
    '.mHmD....m.m....', // 2 ức bàn chân 1 + ngón chân 2 (giữa-phải, chân phải)
    '.mmdD...DmHm....', // 3 lòng bàn chân 1 + ức bàn chân 2 (đối xứng chân phải!)
    '..mdD...Ddmm....', // 4 eo chân 1 + lòng bàn chân 2
    '..mdD...Ddm.....', // 5 gót chân 1 + eo chân 2
    '...dD...Ddm.....', // 6 + gót chân 2
    '........Dd......', // 7
    '...m.m..........', // 8 vết 3 (dưới-trái, chân trái tiếp bước)
    '..mHmD.....s....', // 9 ức bàn chân 3 + giọt nước nhỏ rơi
    '..mmdD..........', // 10 lòng bàn chân 3
    '...mdD...m.m....', // 11 eo chân 3 + vết 4 (góc dưới-phải, chân phải)
    '...mdD..DmHm....', // 12 gót chân 3 + ức bàn chân 4
    '....dD..Ddmm....', // 13 + lòng bàn chân 4
    '........Ddm.....', // 14 gót chân 4
    '................', // 15
  ];
  const p = fromGrid(rows, pal);
  validate('dau.sap_vang_chan', p);
  return p;
}

// 2. dau.sap_vang_thu.png (16 x 16) — Vòng 3
// Con thú gỗ đẽo nhỏ bằng ngón tay:
// - Cặp sừng hươu chẽ nhánh thanh thoát tách sạch phía trên mõm (nhận ra sừng hươu ngay cả khi tô đen!)
// - Mắt khắc sắc nét (#), mặt vát dao đẽo sáng rõ trên sống lưng và vai (GO[1..5])
// - Thân nghé tròn nhỏ gọn + 4 chân ngắn chắc như nghé + đuôi nhỏ!
function drawSapVangThu() {
  const pal = {
    L: M.go[5],    // cạnh gỗ mới đẽo sáng nhất
    h: M.go[4],    // mặt đẽo sáng
    m: M.go[3],    // thớ gỗ chính
    s: M.go[2],    // mặt vát tối vừa
    d: M.go[1],    // bóng gỗ
    k: M.go[0],    // rãnh khắc sâu
  };
  const rows = [
    '..##.....##.....', // 0 hai đầu sừng hươu vươn xòe thanh thoát!
    '.#L#.##..#h#....', // 1 nhánh phụ chẽ sừng hươu rõ rệt
    '..#h##L##hs#....', // 2 thân sừng tụ về trán, tách thoáng khỏi mõm!
    '...##hhms#......', // 3 đỉnh đầu hươu
    '..#LLhmms#......', // 4 đầu hươu nhỏ hướng trái
    '.#Lh#mmms####...', // 5 mõm vát gỗ + mắt khắc đen sắc nét + cổ ngắn
    '..####hmsLhhms#.', // 6 sống lưng vát dao sáng rõ
    '.....#hLhhmmmsd#', // 7 thân nghé nhỏ gọn chắc nịch
    '.....#hhmmmsddd#', // 8
    '.....#hmmmsddd##', // 9 + đuôi gỗ nhỏ xinh
    '.....#mmsddddd#.', // 10 bụng tròn & đuôi liền khối không rãnh đen
    '.....#ms####dd#.', // 11 tách hai cặp CHÂN NGẮN NHƯ NGHÉ!
    '.....#sd#..#dk#.', // 12 chân ngắn mập
    '.....####..####.', // 13
    '................', // 14
    '................', // 15
  ];
  // Căn giữa-dưới cho đáy chân nằm ở y=14 (gần cạnh dưới như dau.sap_vang.png!)
  const shifted = ['................', ...rows.slice(0, 15)];
  const p = fromGrid(shifted, pal);
  validate('dau.sap_vang_thu', p);
  return p;
}

function makeReview(chan, thu, tag) {
  const ref = P.load(path.join(ART, 'dau.sap_vang.png'));
  const items = [
    ['dau.sap_vang (ref)', ref],
    ['dau.sap_vang_chan', chan],
    ['dau.sap_vang_thu', thu],
  ];
  const s = 6, pad = 16;
  const cw = 16 * s + pad, ch = 16 * s + pad;
  const W = items.length * cw + pad;
  const H = 3 * ch + pad;
  const sheet = new P(W, H).rect(0, 0, W, H, M.co[3]);
  sheet.rect(0, ch, W, ch, M.dat[3]);

  items.forEach(([name, pic], i) => {
    const x = pad + i * cw;
    sheet.put(pic.scale(s), x, pad);
    sheet.put(pic.scale(s), x, pad + ch);
    const sil = new P(16, 16);
    for (let y = 0; y < 16; y++)
      for (let px = 0; px < 16; px++)
        if (pic.get(px, y)) sil.set(px, y, O);
    sheet.put(sil.scale(s), x, pad + ch * 2);
  });

  const out = path.join(SOAT, `dau_sap_vang_${tag}.png`);
  sheet.save(out);
  console.log('Saved review:', out);
}

const tag = process.argv[2] || 'r3';
const chan = drawSapVangChan();
const thu = drawSapVangThu();
chan.save(path.join(ART, 'dau.sap_vang_chan.png'));
thu.save(path.join(ART, 'dau.sap_vang_thu.png'));
console.log('Wrote game/art/dau.sap_vang_chan.png and dau.sap_vang_thu.png');
makeReview(chan, thu, tag);
