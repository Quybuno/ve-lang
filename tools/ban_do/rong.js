// Bản đồ rộng của game: giữ nguyên làng gốc ở góc trên phải, thêm phía tây và phía nam các xóm nhỏ quanh ao,
// ruộng nước, suối và rừng cho mười lăm người chơi máy tự lập.
// Sửa tools/ban_do/lang_goc/*.json (làng gốc) thì chạy lại: node tools/ban_do/rong.js. Tệp này ghi đè bốn bản đồ trong game/data/ban_do và hai
// khóa dat_lang, dat của game/data/ban_choi.json. Hình của làng nằm trong quy_hoach.js; thêm "--ra=thư mục" thì chỉ ghi nháp ra đó.
const fs = require('fs'), path = require('path');
const option = name => process.argv.find(a => a.startsWith(`--${name}=`))?.split('=')[1];
const plan = require('./quy_hoach.js'), draft = option('ra');
const root = path.join(__dirname, '../../game'), read = f => JSON.parse(fs.readFileSync(path.join(root, f), 'utf8'));
const origin = id => JSON.parse(fs.readFileSync(path.join(__dirname, 'lang_goc', `${id}.json`), 'utf8'));

const village = origin('lang_cu'), [VW, VH] = village.kich_thuoc, [W, H] = plan.co, OX = W - VW;   // làng ở sát góc trên phải
// Trong game thật người chơi tự dựng nhà (MILESTONE_6_PLAN mục 4): bỏ nhà có sẵn, bếp lửa dời về gốc đa, kho thêm vừa đủ một cái lều.
village.cong_trinh = village.cong_trinh.filter(c => c.loai !== 'nha_nguoi_choi').map(c => c.loai === 'bep_lua' ? { ...c, o: [28, 8] } : c.loai === 'kho_nho' ? { ...c, ton: { ...c.ton, go: c.ton.go + 10, rom: c.ton.rom + 6 } } : c);
const SOLID = 'BTtmD~uCGL';

// Bừa nhưng lần nào chạy cũng ra một kết quả.
let seed = plan.hat;
const random = () => { seed ^= seed << 13; seed ^= seed >>> 17; seed ^= seed << 5; return (seed >>> 0) / 4294967296; };
// Gò cao thấp thoai thoải từ 0 tới 1: chỗ cao thì cây dày, chỗ thấp thì thưa.
const lattice = Array.from({ length: 40 * 40 }, random), smooth = t => t * t * (3 - 2 * t);
const hills = (x, y, size = 6) => { const u = x / size + 5, v = y / size + 5, i = Math.floor(u), j = Math.floor(v), a = smooth(u - i), b = smooth(v - j), at = (p, q) => lattice[(q % 40) * 40 + p % 40]; return (at(i, j) * (1 - a) + at(i + 1, j) * a) * (1 - b) + (at(i, j + 1) * (1 - a) + at(i + 1, j + 1) * a) * b; };

const map = Array.from({ length: H }, () => Array(W).fill('.')), inside = (x, y) => x >= 0 && y >= 0 && x < W && y < H;
const get = (x, y) => inside(x, y) ? map[y][x] : null, put = (x, y, c) => { if (inside(x, y)) map[y][x] = c; };
const isVillage = (x, y) => x >= OX && y < VH;
for (let y = 0; y < VH; y++) for (let x = 0; x < VW; x++) put(OX + x, y, village.nen[y][x]);
const near = (x, y, r, kinds) => { for (let j = -r; j <= r; j++) for (let i = -r; i <= r; i++) if (kinds.includes(get(x + i, y + j) ?? ' ')) return true; return false; };

// Đường cong trơn đi qua mọi điểm đã cho.
const curve = points => { const out = []; for (let i = 0; i + 1 < points.length; i++) { const p = [points[i - 1] ?? points[i], points[i], points[i + 1], points[i + 2] ?? points[i + 1]], n = Math.ceil(Math.hypot(p[2][0] - p[1][0], p[2][1] - p[1][1]) * 4);
  for (let k = 0; k <= n; k++) { const t = k / n; out.push([0, 1].map(d => 0.5 * (2 * p[1][d] + (p[2][d] - p[0][d]) * t + (2 * p[0][d] - 5 * p[1][d] + 4 * p[2][d] - p[3][d]) * t * t + (3 * p[1][d] - p[0][d] - 3 * p[2][d] + p[3][d]) * t * t * t))); } } return out; };

// ---- Nước ----
for (let y = VH; y < H; y++) { const bank = OX + 27 + Math.round(plan.song(y - VH)); for (let x = bank; x < W; x++) put(x, y, '~'); if (y % 9 < 5) put(bank - 1, y, '-'); }
const water = (x, y) => { if (!isVillage(x, y) && get(x, y) !== '~') put(x, y, 'u'); };
for (const [width, ...points] of plan.suoi) for (const [x, y] of curve(points)) for (let j = 0; j < width; j++) for (let i = 0; i < width; i++) water(Math.floor(x) + i, Math.floor(y) + j);
for (const [cx, cy, rx, ry] of plan.ao) for (let y = cy - ry - 1; y <= cy + ry + 1; y++) for (let x = cx - rx - 1; x <= cx + rx + 1; x++) if (Math.hypot((x - cx) / rx, (y - cy) / ry) < 0.82 + 0.4 * hills(x * 3, y * 3)) water(x, y);

// ---- Đường ----
// Gặp suối thì thành cầu tre; lối mòn hẹp thì là đá lội.
const step = (x, y, bridge) => { const c = get(x, y); if (isVillage(x, y) ? c === 'B' : !['~', 'H', '+', ','].includes(c)) put(x, y, c === 'u' ? bridge : ','); };
const roads = [];
for (const [width, ...points] of plan.duong) { let last = null; for (const [px, py] of curve(points)) { const x = Math.floor(px), y = Math.floor(py);
  if (last && last[0] !== x && last[1] !== y) step(x, last[1], 'H');   // không đi chéo góc
  for (let j = 0; j < width; j++) for (let i = 0; i < width; i++) step(x + i, y + j, 'H'); last = [x, y]; roads.push(last); } }

// ---- Ruộng nước, từng thửa cong theo bờ ----
for (const [cx, cy, rx, ry] of plan.ruong) for (let y = cy - ry; y <= cy + ry; y++) for (let x = cx - rx; x <= cx + rx; x++)
  if (Math.hypot((x - cx) / (rx + 0.5), (y - cy) / (ry + 0.5)) ** 2 < 1.05 + 0.3 * hills(x * 2, y * 2) && get(x, y) === '.' && !isVillage(x, y) && !near(x, y, 1, ',uH+') && (x - cx + 40) % 7 !== 0 && (y - cy + 40 + (x - cx > 0 ? 2 : 0)) % 5 !== 0) put(x, y, 'w');

// ---- Mảnh đất: mỗi xóm vài nhà quây quanh một chỗ, mảnh nào cũng khác cỡ, khác cách xếp ----
const SIZE = { nha_tranh: [4, 3, 1], nha_ngoi_ba_gian: [5, 3, 2], chuong_ga: [3, 2, 1], gieng: [2, 2, 0], hang_rao_tre: [3, 1, 1], cay_buoi: [2, 2, 0], chum_nuoc: [1, 1, 0] };
const SHAPES = { nho: [[11, 8], [9, 10], [12, 8], [10, 9]], vua: [[12, 9], [10, 12], [13, 9], [11, 11]], to: [[17, 10], [14, 13], [13, 14], [16, 11]] }, FIELDS = [[4, 3], [3, 4], [6, 2]];
const ORDERS = [['nha_tranh', 'chuong_ga', 'gieng', 'hang_rao_tre', 'cay_buoi', 'nha_ngoi_ba_gian'], ['nha_tranh', 'hang_rao_tre', 'chuong_ga', 'gieng', 'nha_ngoi_ba_gian', 'cay_buoi'], ['nha_tranh', 'gieng', 'chuong_ga', 'hang_rao_tre', 'cay_buoi', 'nha_ngoi_ba_gian'], ['nha_tranh', 'chuong_ga', 'hang_rao_tre', 'gieng', 'nha_ngoi_ba_gian', 'cay_buoi']];
const plots = [], pick = list => list[Math.floor(random() * list.length)];
const free = (x0, y0, w, h) => { for (let y = y0 - 1; y <= y0 + h; y++) for (let x = x0 - 1; x <= x0 + w; x++) if (get(x, y) !== '.' || isVillage(x, y) || plots.some(p => x >= p.x && x < p.x + p.w && y >= p.y && y < p.y + p.h)) return false; return true; };
// Xếp ngẫu nhiên trong mảnh, thử tới khi nhà với chuồng cách mọi thứ một ô và ô cửa nào cũng thông ra ngoài.
const EXTRA = { nho: [], vua: ['chum_nuoc', 'hang_rao_tre'], to: ['chum_nuoc', 'hang_rao_tre', 'cay_buoi', 'hang_rao_tre', 'cay_buoi'] };   // nhà đất hẹp thì không dựng nhà ngói
const furnish = (w, h, order) => {
  for (let attempt = 0; attempt < 6000; attempt++) {
    const used = Array.from({ length: h }, () => Array(w).fill(0)), out = {}, blocked = [];
    const fits = (x, y, cw, ch, gap) => { for (let j = -gap; j < ch + gap; j++) for (let i = -gap; i < cw + gap; i++) if (used[y + j]?.[x + i] || (i >= 0 && i < cw && j >= 0 && j < ch && used[y + j]?.[x + i] === undefined)) return false; return true; };
    const place = (cw, ch, gap, mark, spot) => { for (let t = 0; t < 14; t++) { const [x, y] = spot ? spot(cw, ch) : [Math.floor(random() * (w - cw + 1)), Math.floor(random() * (h - ch))]; if (y + ch >= h + (mark === 2 ? 1 : 0) || !fits(x, y, cw, ch, gap)) continue; for (let j = 0; j < ch; j++) for (let i = 0; i < cw; i++) used[y + j][x + i] = mark; return [x, y]; } return null; };
    const field = pick(FIELDS), f = place(field[0], field[1], 0, 2); if (!f) continue;
    const store = place(1, 1, 0, 3, () => [Math.max(0, Math.min(w - 1, f[0] + (random() < 0.5 ? -1 : field[0]))), f[1]]); if (!store) continue;
    const all = [...order], places = [];
    let ok = true;
    for (const id of [...all.keys()].sort((a, b) => SIZE[all[b]][0] * SIZE[all[b]][1] - SIZE[all[a]][0] * SIZE[all[a]][1])) {
      const [cw, ch, door] = SIZE[all[id]], gap = cw * ch >= 6 ? 1 : 0, edge = all[id] === 'hang_rao_tre' ? () => [Math.floor(random() * (w - 2)), pick([0, h - 2])] : null, at = place(cw, ch, gap, 1, edge);
      if (!at) { ok = false; break; } places[id] = { loai: all[id], o: at }; blocked.push([at[0] + door, at[1] + ch]); }
    if (!ok) continue;
    const seen = new Set(), next = []; for (let x = -1; x <= w; x++) next.push([x, -1]);
    while (next.length) { const [x, y] = next.pop(); if (x < -1 || y < -1 || x > w || y > h || used[y]?.[x] === 1 || seen.has(x + y * 99)) continue; seen.add(x + y * 99); next.push([x + 1, y], [x - 1, y], [x, y + 1], [x, y - 1]); }
    if ([...blocked, store].every(([x, y]) => seen.has(x + y * 99) && used[y]?.[x] !== 2)) return { f, field, store, places };
  }
  return null;
};
for (const [cx, cy, ...sizes] of plan.xom) for (const [k, size] of sizes.entries()) {
  let best = null;
  for (const [w, h] of SHAPES[size]) for (let y = 3; y + h < H - 1; y++) for (let x = 2; x + w < W; x++) {
    const far = Math.hypot(x + w / 2 - cx, (y + h / 2 - cy) * 1.15) + random() * 3;
    if ((!best || far < best.far) && free(x, y, w, h)) best = { x, y, w, h, far };
  }
  if (!best) throw new Error(`Xóm ở ${cx}, ${cy} hết chỗ cho nhà thứ ${k + 1}`);
  let inner = null; while (!(inner = furnish(best.w, best.h, [...ORDERS[plots.length % 4].filter(id => size !== 'nho' || id !== 'nha_ngoi_ba_gian'), ...EXTRA[size]]))) { if (best.h < 12 && free(best.x, best.y, best.w, best.h + 1)) best.h++; else if (free(best.x, best.y, best.w + 1, best.h)) best.w++; else throw new Error('Mảnh đất chật quá'); }
  const at = ([a, b]) => [best.x + a, best.y + b]; plots.push(best);
  for (let j = 0; j < inner.field[1]; j++) for (let i = 0; i < inner.field[0]; i++) put(best.x + inner.f[0] + i, best.y + inner.f[1] + j, '#');
  best.dat = { khu: { o: [best.x, best.y], kich_thuoc: [best.w, best.h] }, ruong: { o: at(inner.f), kich_thuoc: inner.field }, kho: at(inner.store), dung: inner.places.map(p => ({ loai: p.loai, o: at(p.o) })) };
}
const plotAt = (x, y) => plots.find(p => x >= p.x && x < p.x + p.w && y >= p.y && y < p.y + p.h);

// ---- Ngõ: từ cửa nhà lách ra đường gần nhất, đi vòng qua chỗ gồ ghề nên không thẳng băng ----
for (const p of plots) {
  const built = new Set(p.dat.dung.flatMap(d => { const [w, h] = SIZE[d.loai]; return Array.from({ length: w * h }, (_, i) => (d.o[1] + Math.floor(i / w)) * W + d.o[0] + i % w); })), home = p.dat.dung.find(d => d.loai === 'nha_tranh').o;
  const start = (home[1] + 3) * W + home[0] + 1, cost = new Map([[start, 0]]), from = new Map(), open = [[0, start]]; let goal = null;
  while (open.length) { let i = 0; for (let k = 1; k < open.length; k++) if (open[k][0] < open[i][0]) i = k; const [c, n] = open.splice(i, 1)[0], x = n % W, y = Math.floor(n / W); if (c > cost.get(n)) continue;
    if (n !== start && ',H+'.includes(map[y][x])) { goal = n; break; }
    for (const [a, b] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) { const X = x + a, Y = y + b, m = Y * W + X, k = get(X, Y); if (!k || '~BD#w'.includes(k) || built.has(m) || (plotAt(X, Y) ?? p) !== p || isVillage(X, Y)) continue;
      const total = c + 1 + 5 * hills(X, Y, 2.5) + (k === 'u' ? 9 : 0); if (total < (cost.get(m) ?? 1e9)) { cost.set(m, total); from.set(m, n); open.push([total, m]); } } }
  if (goal === null) throw new Error('Có nhà không ra được đường');
  for (let n = from.get(goal); n !== undefined; n = from.get(n)) step(n % W, Math.floor(n / W), '+');
}

// ---- Lũy tre bao ngoài, cây lớn làm mốc, chuối bên nhà ----
for (let x = 0; x < OX; x++) { const deep = 2 + (hills(Math.floor(x / 3) * 3, 1, 5) > 0.55 ? 1 : 0); for (let y = 0; y < deep; y++) if (get(x, y) === '.' && !plotAt(x, y)) put(x, y, 'B'); }
for (const [kind, x, y] of plan.moc) { for (let r = 0, done = false; r < 6 && !done; r++) for (let j = -r; j <= r && !done; j++) for (let i = -r; i <= r && !done; i++) if (get(x + i, y + j) === '.' && !plotAt(x + i, y + j) && !near(x + i, y + j, 1, ',uH+' + SOLID)) { put(x + i, y + j, kind); done = true; } }

// ---- Rừng và cây lẻ ----
const wood = (x, y) => Math.max(0, ...plan.rung.map(([cx, cy, rx, ry]) => 1.25 - Math.hypot((x - cx) / rx, (y - cy) / ry))) + (hills(x, y, 4) - 0.5) * 0.7;
for (let y = 2; y < H; y++) for (let x = 0; x < W; x++) {
  if (map[y][x] !== '.' || isVillage(x, y) || [-1, 0, 1].some(a => [-1, 0, 1].some(b => plotAt(x + a, y + b)))) continue;   // quanh mảnh đất chừa một vòng trống, để dựng nhà xong không ai bị nhốt
  const deep = wood(x, y), roll = random(), grove = hills(x + 60, y + 30, 5), byRoad = near(x, y, 1, ',H+'), gap = !near(x, y, 1, SOLID) && !byRoad, next = [[1, 0], [-1, 0]].every(([a, b]) => !SOLID.includes(get(x + a, y + b) ?? ' ')) && !byRoad && !near(x, y, 1, 'u');
  if (deep > 0.42) {   // giữa rừng: cây dày từng đám, chừa trảng cỏ
    const thick = hills(x, y, 3.5) > 0.42;
    if (gap && roll < 0.012) put(x, y, 'L');
    else if (next && roll < (thick ? 0.46 : 0.1)) put(x, y, grove > 0.62 && roll < 0.3 ? 't' : grove < 0.36 && roll < 0.13 ? 'm' : 'T');
    else put(x, y, roll > 0.95 ? 'v' : roll > (thick ? 0.88 : 0.72) ? 'r' : 'f');
  } else if (deep > 0.2) put(x, y, gap && roll < 0.16 ? 'T' : roll > 0.8 ? 'r' : roll > 0.55 ? 'f' : '.');
  else if (near(x, y, 2, 'u') && !near(x, y, 1, 'u')) { if (gap && roll < 0.07) put(x, y, roll < 0.03 ? 'C' : roll < 0.045 ? 't' : 'T'); }
  else if (gap && roll < 0.035) put(x, y, roll < 0.007 ? 'C' : roll < 0.012 ? 't' : 'T');
  else if (hills(x + 20, y, 3) > 0.62 && roll > 0.45) put(x, y, 'r');   // cỏ tranh mọc từng vạt, không rắc đều
}

// Chỗ nào bị vây kín thì dọn một thứ đi cho có đường vào.
const standing = [...'TtmCL'];
for (let done = false, sealed = SOLID; !done;) {
  const seen = new Set(), next = [[...plan.loi_vao]];
  while (next.length) { const [x, y] = next.pop(); if (!inside(x, y) || sealed.includes(map[y][x]) || seen.has(y * W + x)) continue; seen.add(y * W + x); next.push([x + 1, y], [x - 1, y], [x, y + 1], [x, y - 1]); }
  done = true;
  for (let y = 0; y < H && done; y++) for (let x = 0; x < W && done; x++)
    if (!isVillage(x, y) && standing.includes(map[y][x]) && [[1, 0], [-1, 0], [0, 1], [0, -1]].some(([dx, dy]) => inside(x + dx, y + dy) && !sealed.includes(map[y + dy][x + dx]) && !seen.has((y + dy) * W + x + dx))) { put(x, y, '.'); done = false; }
}

// ---- Ghi ra ----
const shift = ([x, y]) => [x + OX, y], compact = v => JSON.stringify(v).replace(/([:,])/g, '$1 ').replace(/(\d), (?=\d)/g, '$1, ');
const write = (file, d) => {
  const body = Object.entries(d).map(([k, v]) => k === 'nen' ? `  "nen": [\n${v.map(l => `    "${l}"`).join(',\n')}\n  ]`
    : Array.isArray(v) && typeof v[0] === 'object' ? `  "${k}": [\n${v.map(e => '    ' + compact(e)).join(',\n')}\n  ]` : `  "${k}": ${compact(v)}`);
  fs.writeFileSync(file, `{\n${body.join(',\n')}\n}\n`);
};
const target = draft ?? path.join(root, 'data/ban_do');
const wide = {
  ...village, kich_thuoc: [W, H], loi_vao: plan.loi_vao,
  loi_di: [...village.loi_di.map(way => ({ ...way, o: shift(way.o) })),
    // Đường cái đi về phía tây ra phố chợ.
    { o: [0, 32], vung: 'pho_cho', toi: [54, 16] }, { o: [0, 33], vung: 'pho_cho', toi: [54, 17] }], diem_nghi: shift(village.diem_nghi),
  cho_nghi: Object.fromEntries(Object.entries(village.cho_nghi).map(([who, t]) => [who, shift(t)])),
  dau: village.dau.map(d => ({ ...d, o: shift(d.o) })),
  nen_hoang: village.nen_hoang.map(n => ({ ...n, o: shift(n.o) })), cong_trinh: village.cong_trinh.map(c => ({ ...c, o: shift(c.o) })),
  leu: plan.leu.map(([x, y, nguoi]) => ({ o: [x, y], nguoi })),
  nen: map.map(row => row.join('')),
};
write(path.join(target, 'lang_cu.json'), wide);
if (draft) fs.writeFileSync(path.join(draft, 'dat.json'), JSON.stringify(plots.map(p => p.dat)));
else {
  for (const id of ['bai_song', 'doi_tre', 'dong_ben_song']) {
    const region = origin(id);
    write(path.join(target, `${id}.json`), { ...region, loi_di: region.loi_di.map(way => way.vung === village.vung_id ? { ...way, toi: shift(way.toi) } : way) });
  }
  const settings = path.join(root, 'data/ban_choi.json'), text = fs.readFileSync(settings, 'utf8');
  const block = `"dat_lang": ${compact({ o: [OX, 0], kich_thuoc: [VW, VH] })},\n  "dat": [\n${plots.map(p => '    ' + compact(p.dat)).join(',\n')}\n  ],\n  "nguoi"`;
  fs.writeFileSync(settings, text.replace(/"dat_lang"[\s\S]*?"nguoi"/, () => block));
}
console.log(`${W} x ${H} ô, ${plots.length} mảnh đất`, Object.fromEntries([...'TrmtvuwfCGL'].map(c => [c, map.flat().filter(x => x === c).length])));
