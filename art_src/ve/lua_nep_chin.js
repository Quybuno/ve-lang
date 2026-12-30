// Vẽ lại DUY NHẤT khung cuối (khung 6, lúc chín, x=96..111) của game/art/lua_nep.png (112x24).
// Giữ nguyên từng điểm ảnh 6 khung đầu (x=0..95).
// Khung chín CHỈ dùng dải Lúa mùa Thu (ART_UI_SPEC mục 4.1):
// #8A5A1E #B07A28 #D09A36 #E6B94C #F4D673 #FFF0B0 — màu chính bậc 3 và 4.
const fs = require('fs');
const path = require('path');
const crypto = require('crypto');
const Pic = require('../../tools/hinh/png.js');
const { auditPic } = require('./soat.js');

const ROOT = path.resolve(__dirname, '../..');
const LUA_NEP_PATH = path.join(ROOT, 'game/art/lua_nep.png');
const LUA_REF_PATH = path.join(ROOT, 'game/art/lua.png');
const SOAT_DIR = path.join(ROOT, 'art_src/soat');

// Dải Lúa mùa Thu (ART_UI_SPEC mục 4.1) — ĐÚNG 6 màu này
const LUA_THU = [
  '#8A5A1E', // 0 tối nhất (chỉ dùng rất ít ở khe gốc)
  '#B07A28', // 1 bóng ấm dưới bụng bông & chân gốc
  '#D09A36', // 2 vàng sậm chuyển khối 3D & rãnh hạt
  '#E6B94C', // 3 CHÍNH — vàng óng đậm
  '#F4D673', // 4 CHÍNH — vàng óng sáng
  '#FFF0B0', // 5 sáng nhất — ánh nắng óng trên đỉnh hạt tròn mẩy
];
const ALLOWED_F6 = new Set(LUA_THU);
const EXPECTED_LEFT6_HASH = '4927391e3c97ae4faeb99d874710d4dd3f1277e0f5dc375de98192ab17a50f5a';

const PAL = {
  '0': LUA_THU[0],
  '1': LUA_THU[1],
  '2': LUA_THU[2],
  '3': LUA_THU[3],
  '4': LUA_THU[4],
  '5': LUA_THU[5],
};

// Vòng 4 (chốt):
// - 3 khóm thân mập tách thoáng CÂN ĐỐI y như khung 5: trái x=3..4, giữa x=7..8(9), phải x=12..13 (hết dính bết giữa!)
// - 3 chùm bông to nặng trĩu cong rũ xuống rõ ràng, tách khe trời sạch sẽ, hạt tròn mẩy nổi chấm nắng bậc 5 & bóng ấm 2/1
// - Không còn điểm ảnh rời lơ lửng; màu chính bậc 3 (#E6B94C) & bậc 4 (#F4D673) chiếm ~70% cho vẻ VÀNG ÓNG rực rỡ
const FRAME6 = [
  '................', // 0
  '......554.......', // 1  đỉnh tròn bông giữa rực sáng
  '.....544543.....', // 2  bông giữa phình tròn mập uốn cong sang phải
  '.....4324543....', // 3  hạt tròn mẩy nổi khối rõ trên vòm bông giữa
  '.544...3.4542...', // 4  vòm bông trái (x=1..3) | khe trời | cổ & bông giữa rũ nặng
  '54543..43344.54.', // 5  bông trái uốn mạnh + bông giữa trĩu mẩy | khe trời | vòm bông phải
  '45423..43232.543', // 6  hạt tròn mẩy bông trái + đuôi tròn bông giữa | khe trời | bông phải
  '443.43.43.2.4454', // 7  khe hở rõ dưới vòm bông trái & tách hẳn bông giữa với bông phải!
  '342.43.43...3244', // 8  đầu bông trái tròn mẩy (x=0..2) + 3 thân tách đều + bông phải rũ
  '.31.43.43...3243', // 9  đuôi rũ tròn đầy của bông trái + đầu bông phải tròn mẩy (x=14..15)
  '....43.43...3232', // 10 3 thân mập thoáng đều (khe x=5..6 và x=9..11), đuôi bông phải gọn
  '..5443.432..322.', // 11 lá vàng óng uốn mềm bên trái
  '.44343.432.432..', // 12 lá bản rộng mềm mại bên trái & lá nhỏ phải
  '....43.432.432..', // 13 3 thân mập tách rõ, sáng bậc 4/3 chủ đạo
  '...433.432..32..', // 14
  '...43..432..43..', // 15 thân trái 2px (x=3..4), giữa 3px (x=7..9), phải 2px (x=12..13)
  '...43..432..43..', // 16
  '...43..432..32..', // 17
  '...33..432..32..', // 18
  '...32..332..32..', // 19 chuyển ấm nhẹ gần gốc
  '...32..321..21..', // 20 gốc rơm vàng ấm
  '...21..210..21..', // 21 chân gốc khớp khung 5 tại y=21
  '................', // 22
  '................', // 23
];

function drawFrame(rows) {
  if (rows.length !== 24) throw new Error(`Expected 24 rows, got ${rows.length}`);
  const p = new Pic(16, 24);
  for (let y = 0; y < 24; y++) {
    if (rows[y].length !== 16) throw new Error(`Row ${y} len ${rows[y].length} != 16`);
    for (let x = 0; x < 16; x++) {
      const ch = rows[y][x];
      if (ch !== '.') {
        const col = PAL[ch];
        if (!col) throw new Error(`Unknown char ${ch} at (${x},${y})`);
        p.set(x, y, col);
      }
    }
  }
  return p;
}

function hashLeft6(pic) {
  const crop = pic.crop(0, 0, 96, 24);
  return crypto.createHash('sha256').update(crop.d).digest('hex');
}

function makeSilhouette(pic) {
  const s = new Pic(pic.w, pic.h);
  for (let y = 0; y < pic.h; y++)
    for (let x = 0; x < pic.w; x++)
      if (pic.get(x, y)) s.set(x, y, '#2A1A12');
  return s;
}

function makeReview(fullNep, roundTag) {
  const grass = '#9CBC50';
  const refLua = Pic.load(LUA_REF_PATH);

  const luaF6 = refLua.crop(96, 0, 16, 24);
  const nepF5 = fullNep.crop(80, 0, 16, 24);
  const nepF6 = fullNep.crop(96, 0, 16, 24);
  const nepF6Sil = makeSilhouette(nepF6);
  const luaF6Sil = makeSilhouette(luaF6);

  const pad = 6;
  const W = 112 + pad * 2;
  const H = pad + 24 + pad + 24 + pad + 24 + pad;
  const c = new Pic(W, H).rect(0, 0, W, H, grass);
  c.put(refLua, pad, pad);
  c.put(fullNep, pad, pad * 2 + 24);

  const y3 = pad * 3 + 48;
  let x = pad;
  for (const im of [luaF6, nepF5, nepF6, nepF6Sil, luaF6Sil]) {
    c.put(im, x, y3);
    x += im.w + 6;
  }

  const big = c.scale(6);
  const extraH = 90;
  const out = new Pic(big.w, big.h + extraH).rect(0, 0, big.w, big.h + extraH, grass);
  out.put(big, 0, 0);
  out.put(luaF6, 24, big.h + 30);
  out.put(nepF6, 52, big.h + 30);
  out.put(nepF6Sil, 80, big.h + 30);
  out.put(luaF6.scale(3), 130, big.h + 10);
  out.put(nepF5.scale(3), 196, big.h + 10);
  out.put(nepF6.scale(3), 262, big.h + 10);
  out.put(nepF6Sil.scale(3), 328, big.h + 10);

  fs.mkdirSync(SOAT_DIR, { recursive: true });
  const outPath = path.join(SOAT_DIR, `lua_nep_chin_${roundTag}_x6.png`);
  out.save(outPath);
  return outPath;
}

const orig = Pic.load(LUA_NEP_PATH);
if (orig.w !== 112 || orig.h !== 24) throw new Error(`Unexpected size ${orig.w}x${orig.h}`);
const beforeHash = hashLeft6(orig);
if (beforeHash !== EXPECTED_LEFT6_HASH) {
  throw new Error(`Left 6 frames hash mismatch! Got ${beforeHash}`);
}

const f6 = drawFrame(FRAME6);
const f6Colors = f6.colors();
let totalPx = 0, main34Px = 0;
for (const [hex, cnt] of f6Colors.entries()) {
  if (!ALLOWED_F6.has(hex)) throw new Error(`Khung 6 có màu ngoài dải Lúa mùa Thu: ${hex}`);
  totalPx += cnt;
  if (hex === LUA_THU[3] || hex === LUA_THU[4]) main34Px += cnt;
}

const out = new Pic(112, 24);
out.put(orig.crop(0, 0, 96, 24), 0, 0);
out.put(f6, 96, 0);

const afterHash = hashLeft6(out);
if (afterHash !== EXPECTED_LEFT6_HASH) throw new Error('Frames 0..5 changed!');

out.save(LUA_NEP_PATH);
const report = auditPic(LUA_NEP_PATH, { allowEdges: true });
const round = process.argv[2] || 'r4';
const reviewPath = makeReview(out, round);

console.log(JSON.stringify({
  left6Hash: afterHash,
  f6TotalPx: totalPx,
  f6Main34Pct: Math.round((main34Px / totalPx) * 100),
  f6Colors: Object.fromEntries(f6Colors),
  report,
  reviewPath,
}, null, 2));
