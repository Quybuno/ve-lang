// Bản đồ rộng của bản cùng chơi: giữ nguyên làng của bản chơi một mình ở góc trên phải, thêm phía tây mười lăm mảnh đất cho người
// chơi máy tự lập, thêm phía nam rừng thưa để họ lấy gỗ, cỏ, tre, đá mà không đụng tới cây cỏ trong làng.
// Sửa game/data/ban_do/*.json thì chạy lại: node tools/ban_do/rong.js. Tệp này ghi đè bốn bản đồ trong game/data_cung_choi/ban_do và hai
// khóa dat_lang, dat của game/data/ban_choi.json.
const fs = require('fs'), path = require('path');
const root = path.join(__dirname, '../../game'), read = f => JSON.parse(fs.readFileSync(path.join(root, f), 'utf8'));

const village = read('data/ban_do/lang_cu.json'), [VW, VH] = village.kich_thuoc;
const OX = 50, W = OX + VW, H = 58;                       // làng dời sang phải OX ô
const COLS = [0, 12, 26, 38], ROWS = [3, 15, 27, 39];     // góc trên trái mỗi mảnh; giữa cột hai và ba là đường dọc
const PLOT_W = 12, PLOT_H = 9, LANES = [13, 25, 37, 49], LANE_X = 24;
const SKIP = [3, 3];                                      // mảnh thứ mười sáu để làm rừng

// Bừa nhưng lần nào chạy cũng ra một kết quả.
let seed = 20261227;
const random = () => { seed ^= seed << 13; seed ^= seed >>> 17; seed ^= seed << 5; return (seed >>> 0) / 4294967296; };

const map = Array.from({ length: H }, () => Array(W).fill('.'));
const put = (x, y, c) => { map[y][x] = c; };
for (let y = 0; y < VH; y++) for (let x = 0; x < VW; x++) put(OX + x, y, village.nen[y][x]);
for (let y = 0; y < 2; y++) for (let x = 0; x < OX; x++) put(x, y, 'B');
for (let y = VH; y < H; y++) for (let x = OX + 27 + [0, 0, 1, 1, 2, 1, 1, 0][y % 8]; x < W; x++) put(x, y, '~');

// ---- Đường ----
for (const y of LANES) for (let x = 0; x < OX; x++) put(x, y, ',');
for (let y = LANES[0]; y < H - 2; y++) { put(LANE_X, y, ','); put(LANE_X + 1, y, ','); }
for (let x = OX; x < OX + 14; x++) put(x, LANES[3], ',');  // vào rừng phía nam làng

// ---- Mảnh đất ----
// Mỗi mẫu tính từ góc trên trái của mảnh; mảnh ở cột lẻ thì lật trái phải để xóm không đều tăm tắp.
const plots = [];
for (const [r, y0] of ROWS.entries()) for (const [c, x0] of COLS.entries()) {
  if (r === SKIP[0] && c === SKIP[1]) continue;
  const at = (x, y, w = 1) => [x0 + (c % 2 ? PLOT_W - x - w : x), y0 + y];
  const place = { nha: ['nha_tranh', at(0, 1, 4)], ga: ['chuong_ga', at(7, 6, 3)], gieng: ['gieng', at(5, 6, 2)], rao: ['hang_rao_tre', at(0, 8, 3)], buoi: ['cay_buoi', at(10, 1, 2)], ngoi: ['nha_ngoi_ba_gian', at(5, 1, 5)],
    chum: ['chum_nuoc', at(10, 4)], rao2: ['hang_rao_tre', at(9, 8, 3)], buoi2: ['cay_buoi', at(10, 6, 2)] };
  // Ai cũng dựng nhà trước, sau đó mỗi nhà một thứ tự.
  const orders = [['nha', 'ga', 'gieng', 'rao', 'buoi', 'ngoi'], ['nha', 'rao', 'ga', 'gieng', 'ngoi', 'buoi'], ['nha', 'gieng', 'ga', 'rao', 'buoi', 'ngoi'], ['nha', 'ga', 'rao', 'gieng', 'ngoi', 'buoi']];
  const field = at(0, 5, 4);
  for (let y = 0; y < 3; y++) for (let x = 0; x < 4; x++) put(field[0] + x, field[1] + y, '#');
  plots.push({ khu: { o: [x0, y0], kich_thuoc: [PLOT_W, PLOT_H] }, ruong: { o: field, kich_thuoc: [4, 3] }, kho: at(4, 5), dung: [...orders[(r + c) % 4], 'chum', 'rao2', 'buoi2'].map(k => ({ loai: place[k][0], o: place[k][1] })) });
}

// ---- Rừng thưa ----
const inPlot = (x, y) => plots.some(p => x >= p.khu.o[0] && x < p.khu.o[0] + PLOT_W && y >= p.khu.o[1] && y < p.khu.o[1] + PLOT_H);
const near = (x, y, blocked) => { for (let dy = -1; dy <= 1; dy++) for (let dx = -1; dx <= 1; dx++) if (blocked.includes(map[y + dy]?.[x + dx])) return true; return false; };
const wild = (x, y) => y >= VH ? !(x < OX && y < LANES[2]) : x < OX && y >= 2;
for (let y = 2; y < H; y++) for (let x = 0; x < W; x++) {
  if (map[y][x] !== '.' || !wild(x, y) || inPlot(x, y)) continue;
  const forest = y > LANES[3] || x >= OX || x >= COLS[SKIP[1]] && y > LANES[2], roll = random();
  // Cây, tre, đá chặn đường, nên hai thứ ấy không đứng sát nhau và không đứng sát đường.
  const solid = !near(x, y, ['T', 't', 'm', ',']);
  if (forest) put(x, y, solid && roll < 0.3 ? 'T' : solid && roll < 0.38 ? 'm' : solid && roll < 0.46 ? 't' : roll > 0.55 ? 'r' : roll > 0.52 ? 'v' : '.');
  else if (roll > 0.72) put(x, y, 'r');
  else if (roll < 0.08 && solid) put(x, y, 'T');
}

// Chỗ nào bị cây với đá vây kín thì dọn một thứ đi cho có đường vào.
for (let done = false; !done;) {
  const seen = new Set(), next = [[0, LANES[0]]], solid = 'BTtmD~';
  while (next.length) {
    const [x, y] = next.pop();
    if (x < 0 || y < 0 || x >= W || y >= H || solid.includes(map[y][x]) || seen.has(y * W + x)) continue;
    seen.add(y * W + x);
    next.push([x + 1, y], [x - 1, y], [x, y + 1], [x, y - 1]);
  }
  done = true;
  for (let y = 0; y < H && done; y++) for (let x = 0; x < W && done; x++)
    if (wild(x, y) && 'Ttm'.includes(map[y][x]) && [[1, 0], [-1, 0], [0, 1], [0, -1]].some(([dx, dy]) => map[y + dy]?.[x + dx] && !solid.includes(map[y + dy][x + dx]) && !seen.has((y + dy) * W + x + dx))) { put(x, y, '.'); done = false; }
}

// ---- Ghi ra ----
const shift = ([x, y]) => [x + OX, y], compact = v => JSON.stringify(v).replace(/([:,])/g, '$1 ').replace(/(\d), (?=\d)/g, '$1, ');
const write = (file, d) => {
  const body = Object.entries(d).map(([k, v]) => k === 'nen' ? `  "nen": [\n${v.map(l => `    "${l}"`).join(',\n')}\n  ]`
    : Array.isArray(v) && typeof v[0] === 'object' ? `  "${k}": [\n${v.map(e => '    ' + compact(e)).join(',\n')}\n  ]` : `  "${k}": ${compact(v)}`);
  fs.writeFileSync(path.join(root, file), `{\n${body.join(',\n')}\n}\n`);
};
write('data_cung_choi/ban_do/lang_cu.json', {
  ...village, kich_thuoc: [W, H],
  loi_di: village.loi_di.map(way => ({ ...way, o: shift(way.o) })), diem_nghi: shift(village.diem_nghi),
  cho_nghi: Object.fromEntries(Object.entries(village.cho_nghi).map(([who, t]) => [who, shift(t)])),
  nen_hoang: village.nen_hoang.map(n => ({ ...n, o: shift(n.o) })), cong_trinh: village.cong_trinh.map(c => ({ ...c, o: shift(c.o) })),
  nen: map.map(row => row.join('')),
});
for (const id of ['bai_song', 'doi_tre', 'dong_ben_song']) {
  const region = read(`data/ban_do/${id}.json`);
  write(`data_cung_choi/ban_do/${id}.json`, { ...region, loi_di: region.loi_di.map(way => way.vung === village.vung_id ? { ...way, toi: shift(way.toi) } : way) });
}
const settings = path.join(root, 'data/ban_choi.json'), text = fs.readFileSync(settings, 'utf8');
const block = `"dat_lang": ${compact({ o: [OX, 0], kich_thuoc: [VW, VH] })},\n  "dat": [\n${plots.map(p => '    ' + compact(p)).join(',\n')}\n  ],\n  "nguoi"`;
fs.writeFileSync(settings, text.replace(/"dat_lang"[\s\S]*?"nguoi"/, () => block));
console.log(`${W} x ${H} ô, ${plots.length} mảnh đất`, Object.fromEntries([...'Trmtv'].map(c => [c, map.flat().filter(x => x === c).length])));
