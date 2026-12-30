// Sinh bộ 4 hình lúa nếp: lua_nep.png, mon.ma_nep.png, mon.lua_nep_tuoi.png, mon.thoc_nep.png
// Vòng 3: thiết kế chi tiết từng khung lúa nếp (bụi đầy không rỗng giữa, thân cao mập, lá rộng bản uốn mượt,
// bông chín rũ nặng hạt tròn mẩy vàng mật ong), sắc nét ngọn lá mạ nếp, đồng bộ lạt đỏ nâu & thúng cạp hun khói.
const Pic = require('../../tools/hinh/png.js');
const M = require('../../tools/hinh/mau.js');
const { saveArt, outline1px, fromGrid, makeCompareSheet } = require('./kinhte_soat.js');

const O = M.vien[0]; // #2A1A12
const LH = ['#1D4A24', '#2A6A2C', '#3F8C35', '#5FAE3F', '#8CCB4E', '#C6EA7C'];
const LX = ['#24491F', '#35692A', '#4F8D30', '#74B43A', '#A2D24C', '#D8F07E'];
const TH = M.thoc;   // #8C5A20 #BC8428 #DDAA38 #F2CB58 #FBE48C #FFF6C8
const TR = M.tranh;  // #59381A #875B26 #B47F33 #D7A346 #EFC768 #FBE49C
const TK = M.treKho; // #4B3218 #77542A #A67B3C #CDA254 #E9C87C #FAE7B0
const GO = M.go;     // #3A2217 #5D3922 #835330 #AB733F #CF9756 #EDBF7D
const NG = M.ngoi;   // #54211A #813322 #A7472B #C55F37 #DC8050 #EFAA78
const DO = '#B9373A';

// 1. lua_nep.png (112x24): 7 khung 16x24 vẽ tay từng khung để dáng bụi đầy đặn,
// thân cao mập hơn lua.png, lá rộng bản vươn xòe, khi chín bông trĩu nặng hạt tròn mẩy vàng ngả mật.
function buildLuaNep() {
  const K = {
    '0': LH[0], // #1D4A24 xanh bóng sâu nhất
    '1': LH[1], // #2A6A2C xanh tối thân/gốc
    '2': LH[2], // #3F8C35 xanh chính đậm
    '3': LH[3], // #5FAE3F xanh lá nếp chính
    '4': LH[4], // #8CCB4E xanh sáng trên trái
    '5': LX[4], // #A2D24C viền sáng ngọn lá
    // Dải vàng mật (Thóc tối + Mái tranh ấm)
    'a': TR[0], // #59381A bóng thân rơm sâu
    'b': TR[1], // #875B26 thân rơm tối
    'c': TR[2], // #B47F33 thân rơm chính
    'd': TR[3], // #D7A346 lá rơm sáng ấm
    'm': TH[0], // #8C5A20 bóng hạt nếp mật đậm
    'n': TH[1], // #BC8428 hạt nếp mật trầm
    'g': TH[2], // #DDAA38 hạt nếp mật chính
    'h': TH[3], // #F2CB58 ánh mật sáng trên trái
    's': TH[4], // #FBE48C chấm bắt sáng trên hạt mẩy nhất
  };

  // Khung 0: Mới gieo — 3 mầm nếp mập khỏe (y=19..21)
  const f0 = [
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '.......5........',
    '..4...43....4...',
    '..32..32...32...',
    '..11..11...11...',
    '................',
    '................',
  ];

  // Khung 1: Mạ bén rễ — 3 bụi nhỏ lá rộng bản xanh mướt (y=15..21)
  const f1 = [
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '.......54.......',
    '..5...432...45..',
    '.43..4323..334..',
    '..23.3212.322...',
    '...222112221....',
    '..2321221221....',
    '..1111111110....',
    '................',
    '................',
  ];

  // Khung 2: Đẻ nhánh — 3 khóm thân mập gọn, lá bản rộng uốn xòe mượt hai bên (y=12..21)
  const f2 = [
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '....54....45....',
    '.5.432...432..4.',
    '434.321.4322.33.',
    '.23321..321.322.',
    '..2321.2321.221.',
    '..221..321..21..',
    '...21..221..21..',
    '...21..221..10..',
    '...10..110..10..',
    '...10..110..00..',
    '................',
    '................',
  ];

  // Khung 3: Đứng cái — thân cao mập uốn nhẹ, lá bản rộng cong duyên dáng (y=9..21)
  const f3 = [
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '................',
    '.....54...45....',
    '..54.432.432....',
    '.432.321.322..45',
    '32.2321.3212.334',
    '...231..321..221',
    '.43221.2321..21.',
    '322.21.2312.2210',
    '....21..221..21.',
    '...221..221..21.',
    '...21..231..210.',
    '...21..221..11..',
    '...10..120..10..',
    '...10..110..10..',
    '................',
    '................',
  ];

  // Khung 4: Làm đòng — thân cao mập vươn tới y=5, lá đòng rộng bản uốn cong tự nhiên (y=5..21)
  const f4 = [
    '................',
    '................',
    '................',
    '................',
    '................',
    '.....54...45....',
    '...5432..432....',
    '.543221..322..45',
    '432.221.3221.334',
    '32..231.3212.221',
    '....231..321..21',
    '.43221..2321.21.',
    '322.21.2312.2210',
    '....21..221..21.',
    '...221..321..21.',
    '...21..231..210.',
    '...21..221..210.',
    '...21..221..11..',
    '...10..120..10..',
    '...10..120..10..',
    '...10..110..10..',
    '...10..110..00..',
    '................',
    '................',
  ];

  // Khung 5: Trổ bông — thân cao mập xanh mướt, lá cờ rộng bản cong mượt, 3 bông mật mới trổ cúi cong tự nhiên (y=3..21)
  const f5 = [
    '................',
    '................',
    '................',
    '......hhg.......',
    '..hhg..ggnn..hh.',
    '.hgnn..32gn.gnnh',
    'gn.23..321..2nng',
    '...231.321..21n.',
    '.43221.2321.21.4',
    '322.21.2312.2232',
    '....21..221..21.',
    '...221..321..21.',
    '.43221.2321.21..',
    '322.21..221..210',
    '....21..221..21.',
    '...21..231..210.',
    '...21..221..11..',
    '...10..120..10..',
    '...10..120..10..',
    '...10..210..10..',
    '...10..110..10..',
    '...10..110..00..',
    '................',
    '................',
  ];

  // Khung 6: Chín rộ! Thân cao mập vàng mật tách khóm thoáng, lá rộng bản ngả rơm ấm,
  // 3 chùm bông trĩu nặng cong rũ xuống rõ từng hạt tròn mẩy vàng mật ong (y=2..21)!
  const f6 = [
    '................',
    '................',
    '......sgh.......',
    '.....hgggn......',
    '..shg.cgnng.sh..',
    '.hggn.bc.gngggn.',
    'hgnnm.cb..nmmgnm',
    'gnm.c.dc.cb..gnm',
    'nm.dcdcb.cb..mnm',
    '..dcb.cdcbdb..nm',
    '.dcbc.cdcbcbcd..',
    'cb.bc.cdcbcb.bc.',
    '...bc.gcbcbc....',
    '..dcb.cdcbcbcd..',
    '.cbbc.cdcbcbcb..',
    '..bbc.cdcb.bba..',
    '..bbc.cdcb.bba..',
    '..abc.cdcb.bba..',
    '..abc.cbcb.bba..',
    '..abb.abba.baa..',
    '..abb.abbb.baa..',
    '..aab.abaa.baa..',
    '................',
    '................',
  ];

  const frames = [f0, f1, f2, f3, f4, f5, f6];
  const sheet = new Pic(112, 24);
  frames.forEach((rows, idx) => {
    sheet.put(fromGrid(rows, K), idx * 16, 0);
  });
  return sheet;
}

// 2. mon.ma_nep.png (16x16): bó mạ nếp — các ngọn lá bản rộng nhọn rũ duyên dáng,
// buộc lạt đỏ đánh dấu giống nếp nổi rõ có nút thắt sang phải, gốc bó mạ xòe nhẹ tự nhiên.
function buildMaNep() {
  const inner = fromGrid([
    '................',
    '....5....4......',
    '.5..43..43...4..',
    '43..34..33..34..',
    '32.332.323.322..',
    '.2.233.232.22...',
    '....233221......',
    '.....2321.......',
    '....lrrrd.......',
    '....drrrdrr.....',
    '.....4332.......',
    '.....4321.......',
    '....443211......',
    '....332210......',
    '................',
    '................',
  ], {
    '0': LH[0], '1': LH[1], '2': LH[2], '3': LH[3], '4': LH[4], '5': LX[4],
    'l': NG[4], // #DC8050 ánh sáng trên trái của lạt đỏ
    'r': DO,    // #B9373A đỏ tươi lạt đánh dấu giống nếp
    'd': NG[1], // #813322 bóng lạt đỏ
  });
  const shifted = new Pic(16, 16).put(inner, 0, 1);
  return outline1px(shifted, O);
}

// 3. mon.lua_nep_tuoi.png (64x16): 4 mức đống (1, 2, 3, 6 bó)
// Giữ đúng dáng bó xòe trên - thắt giữa - xòe gốc như mon.lua_tuoi.png,
// bông nếp vàng mật mẩy trĩu cong ở 2 bên + lạt đỏ sáng gọn đồng bộ với mon.ma_nep.
function buildLuaNepTuoi() {
  const sheaf = fromGrid([
    '.oo.oo.',
    'oHMmMHmo'.slice(0, 7),
    'oHMmMmo',
    '.oLGGgo',
    '.olRdro',
    '.oLGggo',
    'oLLGggo',
    'ooooooo',
  ], {
    o: O,
    H: TH[3], // #F2CB58 sáng mật
    M: TH[2], // #DDAA38 mật chính
    m: TH[1], // #BC8428 mật đậm
    L: LH[4], // #8CCB4E lá sáng
    G: LH[3], // #5FAE3F lá chính
    g: LH[1], // #2A6A2C lá tối
    l: NG[4], // #DC8050 sáng lạt
    R: DO,    // #B9373A đỏ lạt nếp
    d: NG[1], // #813322 bóng lạt
  });
  // Chỉnh hàng 1..5 thật cân và sắc nét 7 cột:
  const sheafFinal = fromGrid([
    '.oo.oo.',
    'oHMoHmo',
    'oHMmMmo',
    '.oLGgo.',
    '.olRdo.',
    '.oLGgo.',
    'oLLGggo',
    'ooooooo',
  ], {
    o: O,
    H: TH[3],
    M: TH[2],
    m: TH[1],
    L: LH[4],
    G: LH[3],
    g: LH[1],
    l: NG[4],
    R: DO,
    d: NG[1],
  });

  const pyr = (w, h, dx, dy, rows) => {
    const o = [];
    rows.forEach((n, r) => {
      for (let k = 0; k < n; k++) {
        o.push([Math.round(8 - (n - 1) * dx / 2 - w / 2 + k * dx), 16 - h - r * dy]);
      }
    });
    return o;
  };
  const spots = [[[1]], [[2]], [[3, 1]], [[3, 2, 1]]].map(r => pyr(7, 8, 4, 4, r[0]));

  const sheet = new Pic(64, 16);
  spots.forEach((s, i) => {
    const cell = new Pic(16, 16);
    s.forEach(([x, y]) => cell.put(sheafFinal, x, y));
    sheet.put(cell, i * 16, 0);
  });
  return sheet;
}

// 4. mon.thoc_nep.png (64x16): 4 mức thúng thóc nếp — hạt tròn mẩy vàng mật đậm có từng gợn hạt êm,
// thúng cạp tre hun khói có độ cong trụ 3/4 rõ sáng trái tối phải.
function buildThocNep() {
  const sheet = new Pic(64, 16);
  for (let i = 0; i < 4; i++) {
    const x0 = i * 16;
    const topY = i === 0 ? 7 : 8 - i * 2;
    for (let y = topY; y < 10; y++) {
      let halfW;
      if (i === 0) {
        halfW = y === 7 ? 3 : 4;
      } else {
        const prog = (y - topY) / Math.max(1, 10 - topY);
        halfW = Math.min(6, Math.round(2.5 + Math.sqrt(prog) * 3.8));
      }
      sheet.rect(x0 + 8 - halfW, y, halfW * 2, 1, O);
      for (let k = 9 - halfW; k < 7 + halfW; k++) {
        const relX = k - 8;
        const relY = y - topY;
        let col = TH[2]; // vàng mật chính
        // Phân khối sáng trái - giữa mật - bóng phải mềm mượt
        if (relX <= -1 && relY <= Math.max(1, i)) {
          col = TH[3];
        } else if (relX >= 3 || (relX >= 2 && y >= 7)) {
          col = TH[0];
        } else if (relX >= 1 || y >= 8) {
          col = TH[1];
        }
        // Gợn hạt tròn mẩy nhẹ có chủ đích (tạo chất hạt nếp tròn, không thành mảng kim loại)
        if (i >= 1 && y === topY + 2 && (k === 5 || k === 8)) col = TH[2];
        if (i >= 1 && y === topY + 2 && (k === 6 || k === 9)) col = TH[1];
        if (i >= 2 && y === topY + 4 && (k === 5 || k === 8)) col = TH[1];
        if (i >= 2 && y === topY + 1 && k === 6) col = TH[3];
        if (i === 3 && y === topY + 1 && k === 7) col = TH[2]; // ngắt mảng sáng khỏi bị phẳng
        if (i === 3 && y === topY + 3 && k === 6) col = TH[3];
        if (i === 3 && y === topY + 1 && k === 6) col = TH[4]; // 1 điểm sáng mật trên đỉnh
        sheet.set(x0 + k, y, col);
      }
    }
    // Thúng tre cạp hun khói có khối trụ 3/4 rõ sáng trái tối phải
    sheet.rect(x0 + 1, 9, 14, 7, O);
    // Vành cạp tre hun (y=10): sáng gỗ bên trái -> trung tính -> tối phải + 2 mấu buộc mây
    sheet.rect(x0 + 2, 10, 4, 1, GO[3]);
    sheet.rect(x0 + 6, 10, 5, 1, GO[2]);
    sheet.rect(x0 + 11, 10, 3, 1, GO[1]);
    sheet.set(x0 + 4, 10, TK[4]).set(x0 + 10, 10, TK[3]);
    // Nan thúng đan sẫm màu tre hun khói (y=11..14)
    for (let y = 11; y < 15; y++) {
      for (let k = 2; k < 14; k++) {
        const weave = (k + y) % 2 === 0;
        let col;
        if (k <= 5) {
          col = weave ? TK[3] : TK[2];
        } else if (k <= 9) {
          col = weave ? TK[2] : TK[1];
        } else {
          col = weave ? TK[1] : TK[0];
        }
        sheet.set(x0 + k, y, col);
      }
    }
    sheet.set(x0 + 1, 15, null).set(x0 + 14, 15, null);
    sheet.set(x0 + 2, 15, O).set(x0 + 13, 15, O);
  }
  return sheet;
}

function run(roundTag = 'r3') {
  saveArt(buildLuaNep(), 'lua_nep.png', 112, 24);
  saveArt(buildMaNep(), 'mon.ma_nep.png', 16, 16);
  saveArt(buildLuaNepTuoi(), 'mon.lua_nep_tuoi.png', 64, 16);
  saveArt(buildThocNep(), 'mon.thoc_nep.png', 64, 16);

  const out = makeCompareSheet([
    { ref: 'lua.png', target: 'lua_nep.png' },
    { ref: 'mon.ma_lua.png', target: 'mon.ma_nep.png' },
    { ref: 'mon.lua_tuoi.png', target: 'mon.lua_nep_tuoi.png' },
    { ref: 'mon.thoc.png', target: 'mon.thoc_nep.png' },
  ], `kinhte_lua_nep_${roundTag}_x6.png`, 6);
  console.log('Done', roundTag, '->', out);
}

run(process.argv[2] || 'r3');
