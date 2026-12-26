// Lô "Làng cũ": đưa hình gốc về bảng màu, dựng dáng đi, và vẽ bằng mã các hình nhỏ.
const P = require('./png.js'), M = require('./mau.js'), fs = require('fs'), { map, near, outer, lab } = require('./nan.js'), O = M.vien[0], G = M.go, D = M.goToi[0];
const save = (p, n) => p.save('../../game/art/' + n + '.png'), rgb = c => [1, 3, 5].map(i => parseInt(c.slice(i, i + 2), 16));
const edge = (p, f) => map(p, (c, x, y) => outer(p, x, y) ? O : f(c, x, y));
// Công trình
const body = l => { const s = [O, ...l.flat()]; return c => near(c, s); };
{ const p = P.load('goc/minh_1.png'), b = body([M.voi.slice(0, 5), M.go.slice(0, 4), M.goToi.slice(0, 4)]); for (let x = 0; x < 80; x++) if (p.get(x, 4)) p.set(x, 5, '#000000'); save(edge(p, (c, x, y) => y === 5 ? M.vua[1] : (y === 3 || y === 4) && p.get(x - 1, y) && p.get(x + 1, y) ? M.vua[y < 4 ? 4 : 3] : y < 36 ? near(c, [O, ...M.ngoi.slice(0, 5)]) : b(c)), 'nha_nguoi_choi.xong'); }
{ const p = P.load('goc/ba_to_nha_1.png'), b = body([M.treKho, M.go.slice(0, 4), M.goToi.slice(0, 4), M.gach.slice(0, 4)]); save(edge(p, (c, x, y) => y < 36 ? near(c, [O, ...M.tranh]) : b(c)), 'nha_ba_to.xong'); }
{ const p = P.load('goc/gieng_1.png'), q = new P(32, 44).put(p, 0, 44 - p.box().y - p.box().h), b = body([M.gach, M.go, M.nuoc.slice(0, 4), M.treKho.slice(1, 5)]); save(edge(q, b), 'gieng.xong'); }
for (const [a, b] of [['kho_nho', 'kho_nho.xong'], ['kho_thoc', 'kho_thoc.xong'], ['chuong_ga', 'chuong_ga.xong']]) save(P.load(`phac/${a}.png`), b);
// Cây đa và lũy tre
{ const p = P.load('goc/da_2.png'), q = new P(96, 100).put(p, 0, 100 - p.box().y - p.box().h), leaf = c => lab(c)[1] < -8, t = map(q, (c, x, y) => leaf(c) ? outer(q, x, y) ? M.la[0] : near(c, M.la) : outer(q, x, y) ? O : near(c, [O, ...G]));
  // Dưới tán chỉ giữ x 30..67, trong khuôn của đề bài, để rễ không đè lên người ngồi cạnh gốc.
  for (let y = 61; y < 100; y++) for (let x = 0; x < 96; x++) if (t.get(x, y) && !M.la.includes(t.get(x, y))) { if (x < 30 || x > 67) t.set(x, y, null); else if (x === 30 || x === 67) t.set(x, y, O); }
  save(t, 'cay_da'); }
save(map(P.load('goc/tre_2.png'), c => near(c, [...M.tre.slice(0, 5)])), 'luy_tre');
// Nền ghép: ruộng và sông
const sheet = (n, f) => { const p = P.load(`goc/${n}_1.png`), s = new P(64, 64), q = map(p, f); for (const t of JSON.parse(fs.readFileSync(`goc/${n}_1.json`)).tileset_data.tiles) { const k = t.corners, on = v => v === 'lower' ? 1 : 0, i = 8 * on(k.NW) + 4 * on(k.NE) + 2 * on(k.SW) + on(k.SE); s.put(q, i % 4 * 16, (i >> 2) * 16, t.bounding_box.x, t.bounding_box.y, 16, 16); } return s; };
const clear = (p, list) => { for (let y = 0; y < p.h; y++) for (let x = 0; x < p.w; x++) if (list.includes(p.get(x, y))) p.set(x, y, null); return p; };
const grass = c => { const [r, g, b] = rgb(c); return g > r * .86 && b < g * .75; };
save(clear(sheet('ruong', c => { if (grass(c)) return M.co[lab(c)[0] < 72 ? 2 : 3]; const l = lab(c)[0]; return M.dat[l < 45 ? 0 : l < 49.5 ? 1 : 2]; }), [M.co[3]]), 'ruong');
{ const p = P.load('goc/ruong_1.png'), at = (x, y) => p.get((x + 64) % 64, (y + 64) % 64), W = ['#4E7A64', '#6A9A84', '#8DB8A0', '#B0D2B8'], edge = (x, y, r) => { for (let b = -r; b <= r; b++) for (let a = -r; a <= r; a++) if (Math.abs(a) + Math.abs(b) <= r && grass(at(x + a, y + b))) return true; return false; };
  save(clear(sheet('ruong', (c, x, y) => grass(c) ? edge(x, y, 0) && lab(c)[0] < 72 ? M.co[2] : M.co[3] : edge(x, y, 1) ? M.dat[0] : edge(x, y, 3) ? M.dat[edge(x, y, 2) ? 2 : 1] : edge(x, y, 4) ? W[1] : W[lab(c)[0] < 45 && y % 4 === 0 ? 3 : 2]), [M.co[3]]), 'ruong_nuoc'); }
save(clear(P.load('../../game/art/duong_dat.png'), [M.co[3]]), 'duong_dat');
{ const g = clear(sheet('song', c => { const [r, g, b] = rgb(c); if (grass(c)) return M.co[lab(c)[0] < 72 ? 2 : 3]; if (b > r * 1.3) { const l = lab(c)[0]; return M.nuoc[l < 56 ? 1 : l > 70 ? 4 : 2]; } return near(c, [G[0], G[1], ...M.dat.slice(0, 4)]); }), M.co); g.rect(48, 48, 16, 16, M.nuoc[2]);
  // Hai góc ở đầu cầu bến: ghép lại từ bờ thẳng của chính bộ này cho vuông, vì góc gốc vát mất chỗ đứng.
  // Ở mỗi điểm lấy hình nào ở phía nước hơn: nước, rồi viền, rồi đất.
  const cell = i => g.crop(i % 4 * 16, (i >> 2) * 16, 16, 16), below = cell(3), wet = c => !c ? 0 : c === M.nuoc[1] ? 4 : M.nuoc.includes(c) ? 5 : c === G[0] ? 3 : c === M.dat[3] ? 1 : 2;
  for (const [i, side] of [[7, cell(5)], [11, cell(10)]])
    for (let y = 0; y < 16; y++) for (let x = 0; x < 16; x++) { const p = side.get(x, y), q = below.get(x, y); g.set(i % 4 * 16 + x, (i >> 2) * 16 + y, wet(p) >= wet(q) ? p : q); }
  save(g, 'song'); }
// Người: khung 24 × 32, 4 hướng × 4 hình dáng đi, như người chơi.
const skin = M.da, hair = ['#2C222F', '#3B2F42', '#51465C'], shoe = ['#47291B', '#835330'];
const people = { ba_to: [...skin, ...M.stone, '#6B4336', '#47291B', '#8D5D48', ...hair, ...shoe], chu_kha: [...skin, ...hair, '#7E3B2A', '#51261E', '#A5553A', ...shoe], co_may: [...skin, ...hair, '#4A8A58', '#356541', '#6BA877', ...shoe] };
for (const [n, pal] of Object.entries(people)) {
  const load = d => { const p = P.load(`goc/${n}/${d}.png`); return map(p, (c, x, y) => lab(c)[0] < 7 ? (outer(p, x, y) ? O : '#2C222F') : Math.hypot(...lab(c).slice(1)) < 9 && lab(c)[0] < 32 ? hair[lab(c)[0] < 11 ? 0 : lab(c)[0] < 21 ? 1 : 2] : near(c, pal)); };
  const r = ['south', 'north', 'west', 'east'].map(load), s = new P(96, 128);
  r.forEach((p, i) => { const b = p.box(), F = b.y + b.h - 1, H = F - 5, dark = c => ({ '#2C222F': O, '#3B2F42': '#2C222F', '#FFD3A6': '#EBAC7C', '#EBAC7C': '#C67C52', '#835330': '#47291B' })[c] || c;
    const lift = k => { const o = new P(28, 28).put(p, 0, 0, 0, 0, 28, H), l = k ? 14 : 0; o.put(p, 14 - l, H, 14 - l, H, 14, 6).put(p, l, H - 1, l, H, 14, 6).put(p, l, H - 1, l, H - 1, 14, 1); return new P(28, 28).put(o, 0, 0, 0, 1, 28, H - 1).put(o, 0, H - 1, 0, H - 1, 28, 7); };
    const stride = k => { const o = new P(28, 28).put(p, 0, 0, 0, 0, 28, H), leg = p.crop(0, H, 28, 6); return o.put(map(leg, dark), k ? 2 : -2, H).put(leg, k ? -2 : 2, H); };
    const step = i < 2 ? lift : stride; [p, step(0), p, step(1)].forEach((f, c) => { const w = f.box(); if (w.x < 2 || w.x + w.w > 26) console.log(n, i, c, 'rộng quá khung', w); s.put(f.crop(2, 0, 24, 28), c * 24, i * 32 + 31 - F); }); });
  save(s, n); }
// ---- Vẽ bằng mã ----
const art = (rows, key) => { const p = new P(Math.max(...rows.map(r => r.length)), rows.length); rows.forEach((r, y) => [...r].forEach((ch, x) => key[ch] && p.set(x, y, key[ch]))); return p; };
save(new P(16, 16).put(art([ // gà mái, đầu quay sang phải
  '........oo..', '.......orro.', '.......occo.', 'oo.....occyy', 'obo...obcco.', 'obbooobbbbo.', 'obbbbbbbbbo.', '.oblbblbbbo.', '.obbllbbbo..', '..obbbbbo...', '...oyooyo...', '...yy.yy....'], { o: O, r: '#B9373A', b: M.gach[3], c: M.gach[4], l: M.gach[2], y: M.dat[4] }), 2, 4), 'ga');
const nen = (w, h) => { const g = new P(w + 0, h).rect(0, 0, w, h, O).rect(1, 1, w - 2, h - 2, M.dat[2]); for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { const e = Math.min(x, y, w - 1 - x, h - 1 - y); if (e >= 1 && e <= 3) g.set(x, y, M.stone[(x + (y >> 1) * 2) % 6 === 0 ? 1 : e === 1 ? 4 : 3]); else if (e === 4) g.set(x, y, M.dat[0]); } for (let y = 7, i = 0; y < h - 6; y += 4, i++) for (let x = 7 + i * i * 7 % 13; x < w - 9; x += 15 + i * 5 % 4) g.rect(x, y, 3, 1, M.dat[1]); return g; };
const pile = p => { const w = p.w; for (let i = 0; i < 3; i++) p.rect(w - 24, p.h - 11 - i * 3, 16, 4, O).rect(w - 23, p.h - 10 - i * 3, 14, 2, G[3]).rect(w - 23, p.h - 10 - i * 3, 2, 2, G[5]); return p; };
save(pile(nen(64, 48)), 'nha_tranh.nen'); save(pile(nen(64, 48)), 'kho_thoc.nen'); save(pile(nen(48, 32)), 'chuong_ga.nen'); save(pile(nen(80, 48)), 'kho_chung.nen'); save(nen(64, 48), 'san_phoi.nen');
{ const p = new P(32, 32).put(P.load('../../game/art/gieng.xong.png'), 0, 0, 0, 12, 32, 32); const q = new P(32, 32); for (let y = 0; y < 32; y++) for (let x = 0; x < 32; x++) { const a = ((x - 15.5) / 15.5) ** 2 + ((y - 20) / 11) ** 2, b = ((x - 15.5) / 11) ** 2 + ((y - 20) / 7) ** 2; if (a <= 1) q.set(x, y, a > .88 ? O : b > 1 ? M.stone[(x + y) % 5 === 0 ? 1 : y < 18 ? 4 : 3] : b > .8 ? O : M.dat[b > .4 ? 1 : 0]); } save(q, 'gieng.nen'); }
{ const q = new P(64, 48).rect(0, 0, 64, 48, O).rect(1, 1, 62, 46, M.gach[4]); for (let y = 1; y < 47; y++) for (let x = 1; x < 63; x++) { const r = (y - 1) >> 3, s = (x + r % 2 * 6) % 12; if ((y - 1) % 8 === 7 || s === 0) q.set(x, y, M.gach[3]); } save(q, 'san_phoi.xong'); }
const khung = (w, h, cols) => { const p = new P(w, h), y0 = h - (h - 16), n = nen(w - 16, h - 16); p.put(n, 8, 16); const beam = (x, y, a, b) => { p.rect(x, y, a, b, O).rect(x + 1, y + 1, a - 2, b - 2, G[3]); if (a > b) p.rect(x + 1, y + b - 2, a - 2, 1, G[2]); else p.rect(x + a - 2, y + 1, 1, b - 2, G[1]); };
  for (let i = 0; i < cols; i++) { const x = 9 + Math.round(i * (w - 23) / (cols - 1)); beam(x, 18, 5, h - 19); } for (let i = 0; i < 5; i++) { const t = i / 4; for (let k = 0; k <= 26; k++) { const x = Math.round((14 + t * (w - 32)) * (1 - k / 26) + (2 + t * (w - 6)) * k / 26); p.rect(x, 4 + k, 3, 1, O).set(x + 1, 4 + k, G[4]); } } beam(12, 2, w - 24, 4); beam(3, 28, w - 6, 5); return p; };
save(khung(80, 64, 4), 'nha_tranh.khung'); save(khung(80, 64, 4), 'kho_thoc.khung'); save(khung(96, 64, 5), 'kho_chung.khung');
{ const k = P.load('../../game/art/kho_thoc.xong.png'), wide = new P(96, 64).put(k, 0, 0, 0, 0, 40, 64).put(k, 40, 0, 32, 0, 16, 64).put(k, 56, 0, 40, 0, 40, 64); wide.rect(9, 37, 78, 22, D); for (const x of [9, 33, 60, 84]) wide.rect(x, 34, 3, 25, G[2]).rect(x, 34, 1, 25, G[3]).rect(x + 2, 34, 1, 25, G[1]); wide.put(k, 0, 0, 0, 0, 40, 36).put(k, 40, 0, 32, 0, 16, 36).put(k, 56, 0, 40, 0, 40, 36); save(wide, 'kho_chung.xong');
  const m = khung(96, 64, 5); for (let y = 0; y < 36; y++) for (let x = 0; x < 96; x++) { const c = wide.get(x, y); if (c && x < 50 + (y % 5)) m.set(x, y, c); } save(m, 'kho_chung.mai'); }
// Đất tưới, ruộng nước, bãi cát, chỗ đào đất sét
const tiles = (n, f) => { const p = new P(16 * n, 16); for (let i = 0; i < n; i++) f(p, i * 16, i); return p; };
save(tiles(2, (p, x, i) => { p.rect(x, 0, 16, 16, M.dat[0]); for (const y of [3, 8, 13]) p.rect(x + 1 + (y * 3 + i * 5) % 5, y, 9, 1, '#6A4A30'); }), 'ruong_uot');

{ const p = clear(P.load('../../game/art/duong_dat.png'), M.co), D = M.dat; save(map(p, c => ({ [D[1]]: D[3], [D[2]]: D[4], [D[3]]: D[5], [D[4]]: D[5] })[c] || c), 'bai_cat'); }
save(tiles(1, (p, x) => { for (let y = 0; y < 16; y++) for (let k = 0; k < 16; k++) { const d = ((k - 7.5) / 8) ** 2 + ((y - 9) / 6.5) ** 2; if (d <= 1) p.set(k, y, d > .8 ? M.dat[0] : y < 8 && k < 9 ? M.dat[2] : M.dat[1]); } p.rect(4, 6, 3, 1, M.dat[3]).rect(9, 11, 3, 1, M.dat[0]); }), 'bo_dat_set');
// Cỏ tranh và cây trồng
const blade = (p, x, y, h, lean, c, tip) => { for (let k = 0; k < h; k++) p.set(x + Math.round(lean * k * k / h / 3), y - k, k > h - 3 && tip ? tip : c); };
{ const p = new P(16, 20), T = M.tranh; [[3, 10, -2, 1], [5, 14, -1.2, 2], [7, 17, -.4, 3], [9, 18, .3, 2], [11, 14, 1.2, 3], [13, 10, 2, 1], [6, 11, -.8, 3], [10, 12, .7, 2], [8, 14, .1, 4]].forEach(([x, h, l, c]) => blade(p, x, 19, h, l, T[c], T[5])); p.rect(3, 18, 11, 2, T[1]); save(p, 'co_tranh'); }
const crop = (n, h, f) => { const p = new P(16 * n, h); for (let i = 0; i < n; i++) { const q = new P(16, h); f(q, i, h - 3); p.put(q, i * 16, 0); } return p; }, L = M.la, R = '#24491F #35692A #4F8D30 #74B43A #A2D24C #D8F07E'.split(' ');
save(crop(5, 32, (p, i, y) => { const h = [3, 8, 14, 20, 25][i]; if (!i) { p.rect(7, y - 2, 2, 3, R[3]).set(6, y - 3, R[4]).set(9, y - 3, R[4]); return; } p.rect(7, y - h, 2, h + 1, R[2]).rect(7, y - h, 1, h + 1, R[3]); for (let k = 3; k < h - 1; k += 5) for (const s of [-1, 1]) for (let j = 0; j < Math.min(6, 2 + i * 1.3); j++) { const X = (s < 0 ? 6 : 9) + s * j, Y = y - k - (s > 0 ? 2 : 0) - Math.round(j < 3 ? j : 5 - j); p.set(X, Y, R[j < 2 ? 3 : 4]); p.set(X, Y + 1, R[1]); } if (i >= 3) for (const [a, b] of [[6, 0], [8, 0], [7, 1], [9, 1], [7, 2]]) p.set(a, y - h - b, M.tranh[4]); if (i === 4) for (const [a, b] of [[9, 9], [4, 13]]) p.rect(a, y - b - 5, 4, 7, O).rect(a + 1, y - b - 4, 2, 5, '#F2CB58').rect(a + 1, y - b, 2, 1, R[3]); }), 'ngo');
save(crop(6, 20, (p, i, y) => { const r = [0, 2, 3, 4.5, 5.5, 6][i]; if (!i) { p.rect(7, y - 1, 2, 2, R[2]).set(6, y - 2, R[4]).set(9, y - 2, R[4]); return; } for (let a = 0; a < 20; a++) for (let b = 0; b < 16; b++) { const d = Math.min(...[[0, 1.25, .62], [-.55, .62, .6], [.55, .7, .6]].map(([u, v, k]) => ((b - 7.5 - u * r) / (r * k + .8)) ** 2 + ((a - (y - r * v)) / (r * k + .5)) ** 2)); if (d <= 1) p.set(b, a, d > .75 ? R[0] : (a + b * 2) % 5 === 0 ? R[4] : b < 8 && a < y - r ? R[3] : R[2]); } if (i === 5) for (const [a, b] of [[4, 4], [8, 6], [10, 3], [6, 8]]) p.rect(a, y - b - 1, 3, 1, M.tranh[4]).rect(a, y - b, 3, 1, M.tranh[2]); }), 'dau_nanh');
save(crop(7, 24, (p, i, y) => { const h = [4, 7, 10, 13, 16, 17, 18][i], ripe = i === 6, C = ripe ? [M.thoc[1], M.thoc[2], M.thoc[3], M.thoc[4]] : [R[1], R[2], R[3], R[4]]; for (const [x, l, c] of i < 1 ? [[5, -.5, 2], [10, .5, 2]] : [[3, -1, 0], [5, -.7, 1], [7, -.2, 2], [9, .3, 1], [11, .8, 2], [13, 1, 0], [6, -.4, 3], [10, .5, 3]]) blade(p, x, y, h - (x % 3), l, C[c], i >= 5 ? M.thoc[ripe ? 5 : 3] : C[3]); }), 'lua');
// Món hàng: xếp đơn vị thành đống theo bốn mức
const heap = (n, unit, spots) => { const p = new P(64, 16); spots.forEach((s, i) => { const q = new P(16, 16); s.forEach(([x, y]) => q.put(unit, x, y)); p.put(q, i * 16, 0); }); save(p, 'mon.' + n); };
const pyr = (w, h, dx, dy, rows) => { const o = []; rows.forEach((n, r) => { for (let k = 0; k < n; k++) o.push([Math.round(8 - (n - 1) * dx / 2 - w / 2 + k * dx), 16 - h - r * dy]); }); return o; };
const levels = (w, h, dx, dy, l) => l.map(r => pyr(w, h, dx, dy, r));
heap('go', art(['.oooooooooo.', 'oeettttttttO', 'oeeddddddddO', '.oooooooooo.'].map(r => r.replace(/O/g, 'o')), { o: O, e: G[5], t: G[3], d: G[2] }), [[[2, 12]], [[1, 12], [3, 9]], [[1, 12], [3, 9], [2, 6]], [[0, 12], [4, 12], [1, 9], [3, 6], [2, 3]]]);
const sheaf = (a, b, c) => art(['.oo.oo.', 'olmolmo', 'olmmlmo', '.ommmo.', '.obbbo.', '.ommmo.', 'olmmlmo', 'ooooooo'], { o: O, l: a, m: b, b: c });
heap('rom', sheaf(M.tranh[5], M.tranh[4], M.tranh[1]), levels(7, 8, 4, 4, [[1], [2], [3, 1], [3, 2, 1]])); heap('lua_tuoi', sheaf(M.thoc[4], R[4], R[1]), levels(7, 8, 4, 4, [[1], [2], [3, 1], [3, 2, 1]]));
heap('ngo', art(['.oo..', 'oyyo.', 'oywo.', 'oyyo.', 'ogyoo', '.oggo', '..oo.'], { o: O, y: '#F2CB58', w: '#FBE48C', g: R[3] }), levels(5, 7, 4, 4, [[1], [2], [3, 1], [3, 2, 1]]));
heap('trung', art(['.oo.', 'owco', 'occo', 'odco', '.oo.'], { o: O, w: M.vua[5], c: M.vua[4], d: M.vua[3] }), levels(4, 5, 4, 4, [[1], [2], [3, 1], [3, 3, 1]]));
heap('da', art(['.oooo..', 'olllmo.', 'ollmmmo', 'ommmddo', '.ooooo.'], { o: O, l: M.stone[4], m: M.stone[3], d: M.stone[1] }), levels(7, 5, 4, 4, [[1], [2], [3, 1], [3, 2, 1]]));
heap('dat_set', art(['..ooo..', '.ollmo.', 'olmmmdo', 'ommmddo', '.ooooo.'], { o: O, l: M.gach[3], m: M.gach[2], d: M.gach[1] }), levels(7, 5, 4, 4, [[1], [2], [3, 1], [3, 2, 1]]));
const basket = (n, C) => { const p = new P(64, 16); for (let i = 0; i < 4; i++) { const x = i * 16, t = 8 - i * 2; for (let y = t; y < 10; y++) { const w = Math.round(3 + (y - t) * 5 / (10 - t)); p.rect(x + 8 - w, y, w * 2, 1, O).rect(x + 9 - w, y, Math.max(0, w * 2 - 2), 1, C[2]); for (let k = 9 - w; k < 7 + w; k++) if ((k + y * 2) % 4 === 0) p.set(x + k, y, C[1]); else if (k < 7 && (k + y) % 3 === 0) p.set(x + k, y, C[3]); } p.rect(x + 1, 9, 14, 7, O).rect(x + 2, 10, 12, 5, M.treKho[3]).set(x + 1, 15, null).set(x + 14, 15, null); for (let y = 11; y < 15; y++) for (let k = 2; k < 14; k++) if ((k + y) % 2) p.set(x + k, y, M.treKho[2]); } save(p, 'mon.' + n); };
basket('thoc', [M.thoc[1], M.thoc[2], M.thoc[3], M.thoc[4]]); basket('dau_nanh', ['#3D7050', '#639A64', '#96C480', '#CBE8AE']);
const seed = (n, c, d) => save(new P(16, 16).put(art(['...oooo...', '...otto...', '..obbbbo..', '.obbllbbo.', '.obccccbo.', 'obbcddcbbo', 'obbccccbbo', 'obbbbbbbbo', '.oooooooo.'], { o: O, t: M.tranh[1], b: M.treKho[4], l: M.treKho[5], c, d }), 3, 6), n); seed('mon.hat_ngo', '#F2CB58', '#DDAA38'); seed('mon.hat_dau_nanh', '#96C480', '#639A64');
{ const p = new P(16, 16); for (const [x, l] of [[4, -1.2], [6, -.6], [8, 0], [10, .6], [12, 1.2], [7, -.3], [9, .3]]) blade(p, x > 8 ? 9 : 7, 14, 11 - Math.abs(x - 8) / 2 | 0, l * 2, R[x % 2 ? 3 : 2], R[4]); p.rect(5, 10, 6, 2, M.tranh[4]).rect(6, 12, 4, 3, R[4]); const q = new P(16, 16).put(p, 0, 0); for (let y = 0; y < 16; y++) for (let x = 0; x < 16; x++) if (!p.get(x, y) && [[1, 0], [-1, 0], [0, 1], [0, -1]].some(([a, b]) => p.get(x + a, y + b))) q.set(x, y, O); save(q, 'mon.ma_lua'); }
save(new P(16, 16).put(art(['oooooooooooo', 'oaaaaccaaaao', 'oawaacwaawao', 'oaawcccwaaao', 'oaacwbbwcaao', 'occcbbbbccco', 'occcbbbbccco', 'oaacwbbwcaao', 'oaawcccwaaao', 'oawaaccaawao', 'oddddddddddo', 'oooooooooooo'], { o: O, a: M.gach[3], c: M.gach[4], w: M.vua[4], b: M.nuoc[1], d: M.gach[1] }), 2, 4), 'mon.gach_hoa');
save(new P(16, 16).put(art(['..oooooo..', '.ohhhhhho.', '..oddddo..', '.obllbbbo.', 'obllbbbbdo', 'obllbbbbdo', 'obbbbbbbdo', 'obbbbbbddo', '.obbbbddo.', '..oddddo..', '..oooooo..'], { o: O, h: M.goToi[4], l: M.goToi[4], b: M.goToi[2], d: M.goToi[1] }), 3, 5), 'mon.chum_sanh');
save(new P(16, 16).put(art(['.oooooooooo.', 'ohhhhhhhhhho', 'oDDDDDDDDDDo', '.ollbbbbbdo.', 'oollbbbbbdoo', 'oollbbbbbdoo', '.obbbbbbbdo.', '.obbbbbbddo.', '..oddddddo..', '...oooooo...'], { o: O, h: M.tranh[5], D: M.tranh[1], l: M.tranh[4], b: M.tranh[3], d: M.tranh[2] }), 2, 6), 'mon.noi_dong');
// Lớp của nền hoang, mỗi lớp vài ô cho đỡ lặp
const lop = (n, base, dot, f) => save(tiles(4, (p, x, i) => { p.rect(x, 0, 16, 16, base); for (let k = 0; k < 4; k++) p.rect(x + (k * 5 + i * 7) % 13, (k * 7 + i * 3) % 15, 3, 1, dot); f(p, x, i); }), 'lop.' + n);
const put = (p, a, x, y) => p.put(a, x, y);
lop('co_dai', M.co[1], M.co[0], (p, x, i) => { const q = new P(16, 16); for (let k = 0; k < 13; k++) blade(q, (k * 5 + i * 3) % 16, 15 - k % 3 * 5, 5 + (k + i) % 4, k % 2 ? .8 : -.8, L[2 + k % 3], L[4]); p.put(q, x, 0); });
const rock = P.load('../../game/art/mon.da.png').crop(0, 11, 16, 5); lop('da_vun', M.dat[1], M.dat[0], (p, x, i) => { const r = rock.crop(rock.box().x, 0, 7, 5); for (const [a, b] of [[1, 1], [8, 4], [2, 9], [9, 10]].slice(i % 2)) put(p, r, x + a, (b + i) % 11); });
const brick = art(['oooooo', 'ollmmo', 'oddddo', 'oooooo'], { o: O, l: M.gach[4], m: M.gach[3], d: M.gach[1] }); lop('gach_vo', M.dat[1], M.dat[0], (p, x, i) => { for (const [a, b] of [[0, 1], [7, 3], [3, 7], [9, 10], [1, 12]].slice(i % 2)) put(p, i % 3 ? brick : brick.flip(), x + a, b); });
lop('mai_sap', M.tranh[3], M.tranh[1], (p, x, i) => { for (let y = 1; y < 16; y += 3) for (let k = 0; k < 16; k++) if ((k * 3 + y + i) % 7 < 3) p.set(x + k, y, M.tranh[(k + i) % 2 ? 4 : 2]); if (i === 1) p.rect(x + 2, 7, 12, 3, O).rect(x + 3, 8, 10, 1, G[3]); });
lop('xa_go', M.dat[1], M.dat[0], (p, x, i) => { for (const y of [2, 10]) { p.rect(x, y, 16, 5, O).rect(x, y + 1, 16, 1, G[3]).rect(x, y + 2, 16, 2, G[2]).rect(x + (i * 5 + y) % 11, y + 2, 4, 1, G[1]); if (i === 2 && y === 2) p.rect(x + 7, y, 2, 5, M.dat[1]).rect(x + 6, y, 1, 5, O).rect(x + 9, y, 1, 5, O); } });
lop('tro_bep', M.stone[1], M.stone[0], (p, x, i) => { p.rect(x + 3 + i, 5, 5, 1, M.stone[2]).rect(x + 8 - i, 10, 4, 2, O); }); lop('nen_dat', M.vach[1], M.vach[0], (p, x, i) => p.rect(x + 2 + i * 2, 6 + i, 4, 1, M.vach[2]));
// Thuyền buôn: mũi cong, mui cót, đậu bên phải bến
{ const p = new P(80, 48), T = M.treKho; for (let x = 0; x < 80; x++) { const e = Math.max(0, Math.abs(x - 39.5) - 24), t = Math.round(30 - e * e * .045), b = Math.round(47 - e * e * .055); for (let y = t; y <= b; y++) p.set(x, y, y === t || y === b || x === 0 || x === 79 ? O : y < t + 3 ? G[4] : y < t + 5 ? G[1] : y > b - 4 ? G[1] : G[2]); }
  for (let y = 6; y < 36; y++) for (let x = 20; x < 60; x++) { const d = ((x - 39.5) / 20) ** 2 + ((y - 32) / 26) ** 2; if (d <= 1 && y <= 34) p.set(x, y, d > .92 || y === 34 ? O : (x - 20) % 8 === 0 ? T[1] : (x + y) % 2 ? T[3] : T[y < 16 ? 4 : 2]); } for (const [a, c] of [[8, 1], [64, 3]]) p.put(P.load(`../../game/art/mon.${c === 1 ? 'thoc' : 'ngo'}.png`).crop(32, 0, 16, 16), a - 1, 17); save(p, 'thuyen'); }
// Xe trâu: trâu đen kéo xe gỗ hai bánh, đi sang phải
save(art([
  '....................oo......oo..',
  '....................obo....obo..',
  '.o..............oo..obbooooobo..',
  '.owo.o.owo..o.owo...oobbhhbboo..',
  'owwwowowwwoowowwwo..ooohhhhho...',
  'owwwwwwwwwwwwwwwwoooohhhhehho...',
  'oooooooooooooooooohhhhhhhhhhho..',
  'ogggggggggggggggohhhhhhhhhhhmmo.',
  'oGGGGGGGGGGGGGGGohhhhhhhhhhhmmo.',
  'ogggggggggggggggohhhhhhhhhhoooo.',
  'oooooooooooooooottttttttthhho...',
  '..oGoooooooGo...ohhhhhhhhhhho...',
  '.ogGgo...ogGgo..ohhhhhhhhhho....',
  'oGoGoGo.oGoGoGo.ohhooooohhho....',
  'oggGggo.oggGggo.ohho...ohho.....',
  'oGoGoGo.oGoGoGo.ohho...ohho.....',
  '.ogGgo...ogGgo..okko...okko.....',
  '..ooo.....ooo...oooo...oooo.....'], { o: O, b: M.dat[5], h: M.stone[0], e: M.vua[5], m: M.stone[1], k: '#2C222F', w: M.tranh[4], g: G[3], G: G[2], t: G[4] }), 'xe_trau');
