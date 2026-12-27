// Soát dáng đi trong game/art/<tên>.di.png. Chạy: node tools/hinh/soat_dang_di.js [tệp PNG để ghi tờ xem thử, phóng 6 lần]
// Tờ xem thử: mỗi người một hàng, tám hình đi xuống rồi tám hình đi lên.
const P = require('./png.js'), fs = require('fs'), path = require('path'), ART = path.join(__dirname, '../../game/art');
const FW = 24, FH = 32, ROWS = ['xuống', 'lên', 'trái', 'phải'], errors = [];
const names = fs.readdirSync(ART).filter(f => f.endsWith('.di.png')).map(f => f.slice(0, -7));
const cells = p => { const out = []; for (let y = 0; y < FH; y++) for (let x = 0; x < FW; x++) out.push(p.get(x, y) || ''); return out; };
const open = f => f.filter((c, i) => c && c !== '#2A1A12' && [i % FW ? i - 1 : -1, i % FW < FW - 1 ? i + 1 : -1, i - FW, i + FW].some(j => f[j] === '')).length;
for (const name of names) {
  const walk = P.load(path.join(ART, name + '.di.png')), still = P.load(path.join(ART, name + '.png')), known = new Set();
  for (let y = 0; y < FH * 4; y++) for (let x = 0; x < FW * 4; x++) known.add(still.get(x, y) || '');
  for (const row of [0, 1]) {
    const frames = [...Array(8).keys()].map(k => cells(walk.crop(k * FW, row * FH, FW, FH))), bad = text => errors.push(`${name}, đi ${ROWS[row]}: ${text}`);
    const standing = cells(still.crop(0, row * FH, FW, FH));
    if (new Set(frames.map(f => f.join())).size < 8) bad('tám hình phải khác nhau hết');
    frames.forEach((f, k) => {
      const strange = [...new Set(f)].filter(c => !known.has(c));
      if (strange.length) bad(`hình ${k} có màu ngoài tệp ${name}.png: ${strange.join(' ')}`);
      if (!f.slice(-FW).some(c => c)) bad(`hình ${k} không có chân nào chạm hàng cuối`);
      if (open(f) > open(standing) + 2) bad(`hình ${k} hở viền ${open(f)} điểm, hình đứng chỉ hở ${open(standing)}`);
      const parts = f.map(c => !!c), queue = [parts.indexOf(true)]; parts[queue[0]] = false;
      while (queue.length) { const i = queue.pop(); for (const j of [i % FW ? i - 1 : -1, i % FW < FW - 1 ? i + 1 : -1, i - FW, i + FW]) if (parts[j]) { parts[j] = false; queue.push(j); } }
      if (parts.includes(true)) bad(`hình ${k} có mảnh rời khỏi người`);
    });
  }
}
if (process.argv[2]) {
  const Z = 6, sheet = new P(FW * 16 * Z, FH * names.length * Z).rect(0, 0, FW * 16 * Z, FH * names.length * Z, '#9CBC50');
  names.forEach((name, n) => { const walk = P.load(path.join(ART, name + '.di.png')); for (let y = 0; y < FH; y++) for (let x = 0; x < FW * 16; x++) { const c = walk.get(x % (FW * 8), y + (x < FW * 8 ? 0 : FH)); if (c) sheet.rect(x * Z, (n * FH + y) * Z, Z, Z, c); } });
  sheet.save(process.argv[2]);
}
console.log(errors.length ? errors.join('\n') + `\n${errors.length} lỗi` : `Đạt: ${names.length} người`);
process.exitCode = errors.length ? 1 : 0;
