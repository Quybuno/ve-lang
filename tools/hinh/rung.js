// Hình rừng, suối và cây cỏ, vẽ hẳn bằng mã: các loại cây gỗ, bụi tre, đá, cỏ tranh, cây lớn, cây cỏ làm cảnh, nền rừng, suối, cầu tre.
// Chạy: node tools/hinh/rung.js, rồi mở Godot để nhập hình. Chỉ ghi những tệp có tên ở dưới, không đụng hình nào khác.
// Tên có số ở cuối (cay_go.2) là dáng thứ hai trở đi của cùng một thứ; tên có mùa ở cuối (cay_go.2.xuan) chỉ dùng trong mùa đó.
const P = require('./png.js'), M = require('./mau.js'), { from } = require('./khung.js'), path = require('path');
const O = M.vien[0], L = M.la, C = M.co, G = M.go, T = M.goToi, B = M.tre, S = M.stone, W = M.nuoc, R = M.ngoi, D = M.dat, K = M.treKho;
// Antigravity đã vẽ lại các hình này cho đẹp hơn, chạy lại tệp này không được đè lên.
const DA_VE_LAI = ['cay_chuoi', 'canh.duong_xi', 'canh.khoai_nuoc', 'bui_tre', 'bui_tre.2', 'bui_tre.3', 'canh.sen_sung'];
const OUT = process.env.RA || path.join(__dirname, '../../game/art'), save = (p, n) => DA_VE_LAI.includes(n) || p.save(path.join(OUT, n + '.png'));

// Bừa nhưng lần nào chạy cũng ra một kết quả.
let seed = 1;
const random = () => { seed = Math.imul(seed ^ (seed >>> 15), 0x2c1b3c6d) + 0x9e3779b9 | 0; let t = seed; t = Math.imul(t ^ (t >>> 12), 0x297a2d39); return ((t ^ (t >>> 15)) >>> 0) / 4294967296; };
const draw = (w, h, s, body) => { seed = s; const p = new P(w, h); body(p); return p; };
// Mặt bên trong một vòng viền: điểm trống nào chạm hình thì thành viền.
const rim = (p, color) => { const o = new P(p.w, p.h).put(p, 0, 0); for (let y = 0; y < p.h; y++) for (let x = 0; x < p.w; x++) if (!p.get(x, y) && [[1, 0], [-1, 0], [0, 1], [0, -1]].some(([a, b]) => p.get(x + a, y + b))) o.set(x, y, color); return o; };

// Một cụm lá: khối tròn sáng từ trên bên trái, mép gợn, mặt lá lấm tấm từng nhúm hai điểm.
const clump = (p, cx, cy, rx, ry, ramp = L, { edge = 0.1, grain = 0.16, lift = 0 } = {}) => {
  const phase = random() * 6.3, waves = 5 + Math.floor(random() * 3), noise = {};
  for (let y = Math.floor(cy - ry - 2); y <= cy + ry + 2; y++) for (let x = Math.floor(cx - rx - 2); x <= cx + rx + 2; x++) {
    const u = (x + 0.5 - cx) / rx, v = (y + 0.5 - cy) / ry, r = Math.hypot(u, v), a = Math.atan2(v, u), limit = 1 + edge * Math.sin(a * waves + phase);
    if (r > limit) continue;
    const key = `${(x + (y & 1)) >> 1},${y}`, n = noise[key] ??= random() - 0.5, z = Math.sqrt(Math.max(0, 1 - r * r));
    const light = -0.5 * u - 0.62 * v + 0.6 * z + n * grain * 2 + lift, tone = light > 0.93 ? 5 : light > 0.66 ? 4 : light > 0.3 ? 3 : light > -0.08 ? 2 : 1;
    p.set(x, y, ramp[r > limit - 1.15 / Math.min(rx, ry) && light < 0.12 ? 0 : tone]);
  }
};
const crown = (p, list, ramp, opt) => { const c = new P(p.w, p.h); for (const [x, y, rx, ry, o] of list) clump(c, x, y, rx, ry, ramp, { ...opt, ...o }); p.put(rim(c, (ramp || L)[0]), 0, 0); return c; };
// Thân gỗ có viền: danh sách [y, trái, phải], ở giữa thì nối thẳng.
const trunk = (p, marks, ramp = G) => {
  const t = new P(p.w, p.h);
  for (let i = 1; i < marks.length; i++) { const [y0, a0, b0] = marks[i - 1], [y1, a1, b1] = marks[i];
    for (let y = y0; y <= y1; y++) { const k = (y - y0) / Math.max(1, y1 - y0), a = Math.round(a0 + (a1 - a0) * k), b = Math.round(b0 + (b1 - b0) * k);
      for (let x = a; x <= b; x++) { const u = (x - a + 0.5) / (b - a + 1); t.set(x, y, ramp[u < 0.22 ? 4 : u < 0.55 ? 3 : u < 0.8 ? 2 : 1]); } } }
  const o = rim(t, O); p.put(o, 0, 0); return t;
};
const limb = (p, x0, y0, x1, y1, w, ramp = G) => { const t = new P(p.w, p.h), n = Math.max(Math.abs(x1 - x0), Math.abs(y1 - y0)); for (let i = 0; i <= n; i++) { const k = i / n, x = Math.round(x0 + (x1 - x0) * k), y = Math.round(y0 + (y1 - y0) * k), s = Math.max(1, Math.round(w * (1 - k * 0.5))); for (let j = 0; j < s; j++) t.set(x + j, y, ramp[j === 0 ? 4 : j < s - 1 ? 3 : 2]); } p.put(rim(t, O), 0, 0); };
// Rắc hoa, quả lên những chỗ đang là lá.
const dots = (p, n, colors, leaf = L, box = [0, 0, p.w, p.h]) => { for (let i = 0, tries = 0; i < n && tries < 4000; tries++) { const x = Math.floor(box[0] + random() * box[2]), y = Math.floor(box[1] + random() * box[3]); if (![1, 2, 3, 4, 5].some(k => p.get(x, y) === leaf[k]) || !p.get(x + 1, y) || !p.get(x, y + 1)) continue; p.set(x, y, colors[0]).set(x + 1, y, colors[1]).set(x, y + 1, colors[1]); if (colors[2]) p.set(x + 1, y + 1, colors[2]); i++; } };
// Bóng đổ dưới gốc: một vệt cỏ sẫm, nằm trước khi vẽ thân.
const shade = (p, cx, cy, rx, ry) => { for (let y = 0; y < p.h; y++) for (let x = 0; x < p.w; x++) if (((x + 0.5 - cx) / rx) ** 2 + ((y + 0.5 - cy) / ry) ** 2 < 1) p.set(x, y, C[2]); };

// ---- Cây gỗ ----
// 2. Xoan: thân mảnh, tán thưa từng chùm; xuân nở hoa tím nhạt, đông rụng lá.
{ const LILAC = ['#E8DCEB', '#C3A8CF', '#9C7FB0'];
  const bones = p => { shade(p, 24, 56, 13, 3.4); trunk(p, [[24, 22, 24], [44, 22, 25], [54, 21, 26], [57, 19, 28]]); limb(p, 22, 34, 11, 22, 2); limb(p, 24, 30, 36, 18, 2); limb(p, 23, 26, 21, 9, 2); limb(p, 24, 39, 34, 31, 2); };
  const leaves = p => crown(p, [[21, 9, 9, 7], [11, 18, 9, 7], [34, 14, 10, 7.5], [22, 20, 9, 7], [38, 25, 7.5, 5.5], [9, 28, 6.5, 5], [27, 28, 9, 6]], L, { edge: 0.16, grain: 0.2, lift: 0.08 });
  save(draw(48, 58, 11, p => { bones(p); leaves(p); }), 'cay_go.2');
  save(draw(48, 58, 11, p => { bones(p); leaves(p); dots(p, 34, LILAC); }), 'cay_go.2.xuan');
  save(draw(48, 58, 11, p => { bones(p); for (const [a, b, c, d] of [[11, 22, 6, 13], [13, 24, 16, 13], [36, 18, 42, 9], [34, 20, 32, 9], [21, 10, 26, 3], [34, 31, 40, 25], [21, 12, 15, 4]]) limb(p, a, b, c, d, 1); dots(p, 14, [K[4], K[3]], G); }), 'cay_go.2.dong'); }
// 3. Bàng: tán xếp tầng ngang như mấy chiếc ô chồng nhau; thu đỏ lá, đông trụi còn vài chiếc.
{ const RED = [R[0], R[1], R[2], R[3], R[4], R[5]];
  const bones = p => { shade(p, 24, 58, 13, 3.4); trunk(p, [[8, 22, 24], [40, 21, 25], [55, 20, 26], [59, 17, 29]]); limb(p, 22, 40, 8, 34, 2); limb(p, 25, 38, 39, 33, 2); limb(p, 22, 25, 11, 20, 2); limb(p, 25, 24, 36, 19, 2); };
  const tiers = (p, ramp) => { for (const row of [[[11, 35, 10, 5], [36, 34, 10.5, 5], [23, 37, 13, 5.5]], [[13, 21, 9, 4.6], [34, 20, 9.5, 4.6], [24, 23, 11, 5]], [[24, 8, 9, 5.5], [18, 11, 7, 4], [31, 11, 7, 4]]]) crown(p, row, ramp, { edge: 0.08, grain: 0.12 }); };
  const bare = p => { for (const [a, b, c, d] of [[8, 34, 3, 28], [12, 35, 13, 28], [39, 33, 44, 27], [34, 34, 34, 27], [11, 20, 7, 13], [36, 19, 40, 12], [23, 9, 19, 2], [24, 9, 29, 3]]) limb(p, a, b, c, d, 1); };
  save(draw(48, 60, 23, p => { bones(p); tiers(p, L); }), 'cay_go.3');
  save(draw(48, 60, 23, p => { bones(p); tiers(p, RED); }), 'cay_go.3.thu');
  save(draw(48, 60, 23, p => { bones(p); bare(p); for (const [x, y] of [[4, 29], [14, 30], [42, 29], [33, 29], [8, 15], [38, 14], [20, 5], [28, 5]]) crown(p, [[x, y, 2.6, 2]], RED); }), 'cay_go.3.dong'); }
// 4. Vải: tán thấp, tròn xòe, dày lá; hạ sai quả đỏ.
{ const tree = p => { shade(p, 24, 38, 19, 4.5); trunk(p, [[24, 21, 26], [34, 20, 27], [39, 17, 30]]); limb(p, 21, 32, 12, 25, 2); limb(p, 26, 32, 35, 25, 2);
    crown(p, [[12, 14, 10, 8], [36, 14, 10, 8], [24, 9, 13, 8.5], [8, 22, 7.5, 6.5], [40, 22, 7.5, 6.5], [18, 23, 10, 7], [31, 23, 10, 7]], L, { edge: 0.07, grain: 0.18, lift: -0.06 }); };
  save(draw(48, 41, 31, tree), 'cay_go.4');
  save(draw(48, 41, 31, p => { tree(p); dots(p, 20, [R[4], R[2], R[1]]); }), 'cay_go.4.ha'); }
// 5. Cau: thân thẳng đuột có đốt, ngọn xòe tàu lá, một buồng quả vàng.
const frond = (p, x0, y0, dx, dy, droop, n, ramp, drop = 4) => { for (let i = 0; i <= n; i++) { const k = i / n, x = x0 + dx * k, y = y0 + dy * k + droop * k * k, len = Math.round(drop * Math.sin(Math.PI * Math.min(1, 0.2 + k * 0.85)) + 1); for (let j = 0; j < len; j++) p.set(Math.round(x + (dx < 0 ? -1 : 1) * j * 0.35), Math.round(y + j), ramp[j === 0 ? 4 : j < 2 ? 3 : (i + j) % 3 === 0 ? 1 : 2]); if (i % 3 === 0) p.set(Math.round(x), Math.round(y - 1), ramp[5]); } };
save(draw(40, 64, 5, p => { shade(p, 20, 61, 9, 2.8);
  trunk(p, [[18, 19, 20], [50, 18, 21], [60, 18, 21], [62, 16, 23]], S); for (let y = 24; y < 61; y += 5) p.rect(18, y, 4, 1, S[1]);
  p.rect(17, 20, 6, 8, O).rect(18, 19, 4, 8, L[3]).rect(18, 19, 1, 8, L[4]).rect(21, 19, 1, 8, L[2]);
  const f = new P(40, 64); for (const [dx, dy, d] of [[-9, -12, 8], [9, -12, 8], [-15, -10, 14], [15, -10, 14], [-17, -3, 14], [17, -3, 14], [-11, 0, 15], [11, 0, 15], [1, -15, 5]]) frond(f, 20, 17, dx, dy, d, 18, L);
  p.put(rim(f, L[0]), 0, 0); p.put(from(['.#..#.', '#yy#y#', '#wyyy#', '.#yo#.', '..##..'], { y: M.thoc[3], w: M.thoc[4], o: M.thoc[2] }), 22, 26); }), 'cay_go.5');
// 6. Cọ: thân ngắn xù bẹ, lá xòe tròn như quạt.
{ const fan = (p, cx, cy, r, turn) => { const f = new P(p.w, p.h); for (let y = 0; y < p.h; y++) for (let x = 0; x < p.w; x++) { const u = x + 0.5 - cx, v = y + 0.5 - cy, d = Math.hypot(u, v), a = Math.atan2(v, u) - turn, ray = Math.cos(a * 11); if (Math.abs(Math.atan2(Math.sin(a), Math.cos(a))) > 2.2 || d > r * (0.86 + 0.16 * ray)) continue; f.set(x, y, L[ray < -0.45 ? 1 : (-u - v) / r > 0.75 ? 5 : (-u - v) / r > 0.15 ? 4 : d < 2 ? 5 : 3]); } p.put(rim(f, L[0]), 0, 0); };
  save(draw(44, 48, 6, p => { shade(p, 22, 45, 11, 3); trunk(p, [[20, 20, 24], [40, 19, 25], [46, 17, 27]], T); for (let y = 24; y < 45; y += 4) for (const x of [18, 21, 24]) p.set(x + (y / 4 & 1), y, T[5]).set(x + (y / 4 & 1), y + 1, T[1]);
    for (const [x, y, r, t] of [[22, 11, 10, -1.57], [10, 13, 9, -2.5], [34, 13, 9, -0.6], [9, 23, 8.5, 2.9], [35, 23, 8.5, 0.25], [16, 26, 8, 2.1], [28, 26, 8, 1.0], [22, 19, 9, -1.57]]) fan(p, x, y, r, t); }), 'cay_go.6'); }
// 7. Cây non. 8. Lim: tán cao, sẫm, nhọn dần lên ngọn.
save(draw(24, 32, 7, p => { shade(p, 12, 30, 7, 2.2); trunk(p, [[16, 11, 12], [28, 11, 13], [30, 10, 14]]); crown(p, [[8, 14, 6, 5], [16, 13, 6, 5], [12, 7, 6.5, 5.5]], L, { edge: 0.12, lift: 0.12 }); }), 'cay_go.7');
{ const DEEP = [L[0], L[0], L[1], L[2], L[3], L[4]];
  save(draw(44, 64, 81, p => { shade(p, 22, 61, 14, 3.4); trunk(p, [[36, 19, 24], [56, 18, 25], [62, 14, 29]], T);
    crown(p, [[10, 36, 9, 7], [34, 36, 9, 7], [22, 41, 11, 7], [13, 25, 9, 7.5], [31, 25, 9, 7.5], [22, 31, 11, 8], [17, 14, 8, 7], [27, 15, 8, 7], [22, 7, 7, 6], [22, 21, 9, 7]], DEEP, { edge: 0.09, grain: 0.16, lift: 0.05 }); }), 'cay_go.8'); }

// ---- Cây lớn, không chặt ----
// Gạo: cành ngang từng tầng, gốc bạnh; xuân đỏ rực hoa, đông trụi lá.
{ const F = [R[4], R[3], R[2]];
  const bones = p => { shade(p, 48, 100, 30, 6); trunk(p, [[14, 46, 49], [50, 44, 51], [80, 41, 54], [94, 38, 57], [103, 30, 65]], S);
    for (const [y, x] of [[60, 46], [72, 50], [84, 43], [66, 49], [90, 50], [78, 45]]) p.set(x, y, S[5]).set(x + 1, y + 1, S[0]);
    for (const [a, b, c, d, w] of [[45, 66, 14, 52, 4], [50, 63, 82, 50, 4], [45, 46, 16, 32, 3], [50, 44, 78, 31, 3], [46, 28, 28, 15, 2], [49, 27, 67, 14, 2]]) limb(p, a, b, c, d, w, S); };
  const twigs = p => { for (const [a, b, c, d] of [[14, 52, 6, 44], [22, 55, 22, 44], [82, 50, 90, 42], [74, 53, 73, 42], [16, 32, 9, 23], [24, 36, 25, 25], [78, 31, 86, 22], [70, 34, 69, 24], [28, 15, 22, 7], [67, 14, 73, 6], [47, 14, 44, 3], [48, 14, 54, 4]]) limb(p, a, b, c, d, 1, S); };
  const leaves = p => { for (const row of [[[14, 50, 13, 8], [32, 55, 13, 7], [82, 48, 13, 8], [64, 54, 13, 7], [48, 57, 11, 6]], [[17, 31, 13, 8], [33, 36, 12, 7], [78, 30, 13, 8], [62, 35, 12, 7], [48, 38, 11, 7]], [[30, 15, 12, 8], [66, 14, 12, 8], [48, 9, 14, 8], [48, 20, 13, 8]]]) crown(p, row, L, { edge: 0.1, grain: 0.17 }); };
  const bloom = (p, n) => { const spots = []; for (let t = 0; t < 6000 && spots.length < n; t++) { const x = Math.floor(3 + random() * 88), y = Math.floor(2 + random() * 58), c = p.get(x, y); if (!c || spots.some(([a, b]) => Math.hypot(a - x, b - y) < 6)) continue; spots.push([x, y]); } for (const [x, y] of spots) p.put(from(['.#a#.', '#aba#', 'abybc', '#cbc#', '.#c#.'].map(r => r.replace(/#/g, '.')), { a: F[0], b: F[1], c: F[2], y: M.thoc[4] }), x - 2, y - 2); };
  save(draw(96, 104, 41, p => { bones(p); leaves(p); }), 'cay_gao');
  save(draw(96, 104, 41, p => { bones(p); twigs(p); crown(p, [[14, 48, 6, 4], [82, 46, 6, 4], [30, 14, 6, 4], [66, 13, 6, 4], [48, 8, 6, 4]], L, { lift: 0.1 }); bloom(p, 58); for (const [x, y] of [[27, 101], [62, 98], [70, 102], [35, 97]]) p.set(x, y, F[1]).set(x + 1, y, F[2]).set(x, y - 1, F[0]); }), 'cay_gao.xuan');
  save(draw(96, 104, 41, p => { bones(p); twigs(p); }), 'cay_gao.dong'); }
// Cổ thụ trong rừng: thân to rêu phủ, rễ bạnh, dây leo rủ, tán ba lớp.
save(draw(96, 100, 47, p => { shade(p, 48, 95, 38, 7); trunk(p, [[46, 38, 57], [78, 37, 58], [90, 31, 64], [98, 22, 74]], T); for (const [x, y, h] of [[42, 60, 24], [48, 66, 26], [53, 58, 28], [36, 82, 12], [60, 80, 14]]) p.rect(x, y, 1, h, T[1]).rect(x + 1, y, 1, h - 3, T[4]);
  for (const [x, y] of [[38, 74], [40, 80], [52, 88], [33, 92], [60, 92], [45, 93], [38, 66]]) clump(p, x, y, 4, 2.2, L); 
  crown(p, [[16, 46, 14, 10], [80, 46, 14, 10], [34, 53, 14, 9], [62, 53, 14, 9], [48, 50, 13, 10]], [L[0], L[0], L[1], L[2], L[3], L[4]], {});
  crown(p, [[14, 31, 13, 10], [82, 31, 13, 10], [31, 37, 14, 10], [65, 37, 14, 10], [48, 40, 14, 10]], L, { lift: -0.1 }); crown(p, [[28, 19, 14, 11], [68, 19, 14, 11], [48, 11, 16, 10], [40, 26, 13, 10], [58, 26, 13, 10]], L, { lift: 0.04 });
  for (const [x, y, n] of [[20, 55, 13], [31, 61, 11], [66, 61, 14], [77, 55, 10]]) for (let i = 0; i < n; i++) p.set(x + (i >> 2 & 1), y + i, L[i % 3 ? 2 : 4]).set(x + 1 + (i >> 2 & 1), y + i, L[0]); }), 'cay_co_thu');
// Bụi chuối: hai thân mẹ một thân con, tàu lá rộng rủ xuống, có buồng.
{ const leaf = (p, x0, y0, dx, dy, droop, w) => { const f = new P(p.w, p.h), n = 26; for (let i = 0; i <= n; i++) { const k = i / n, x = x0 + dx * k, y = y0 + dy * k + droop * k * k, half = w * Math.sin(Math.PI * Math.min(1, 0.12 + k * 0.88)) ** 0.7, sx = Math.abs(dx) > 6 ? 0 : 1; for (let j = -Math.round(half); j <= Math.round(half); j++) f.set(Math.round(x + (sx ? j : j * 0.25)), Math.round(y + (sx ? 0 : j)), B[j === 0 ? 5 : j < 0 ? 4 : (i % 6 === 0 && Math.abs(j) > 1) ? 1 : 3]); } p.put(rim(f, B[0]), 0, 0); };
  save(draw(48, 52, 9, p => { shade(p, 24, 48, 16, 3.6); for (const [x, y, w] of [[17, 22, 5], [28, 18, 5], [36, 34, 3]]) { p.rect(x - 1, y, w + 2, 50 - y, O).rect(x, y, w, 50 - y, B[3]).rect(x, y, 1, 50 - y, B[4]).rect(x + w - 1, y, 1, 50 - y, B[2]); for (let j = y + 5; j < 48; j += 7) p.rect(x + 1, j, w - 2, 2, K[3]); }
    for (const a of [[37, 34, 9, -5, 8, 2], [37, 34, -6, -9, 5, 2], [30, 19, 16, -8, 16, 3], [19, 22, -17, -6, 16, 3], [30, 18, 9, -15, 5, 3], [18, 22, -9, -14, 6, 3], [30, 18, -3, -16, 0, 3], [19, 23, 13, 0, 12, 3], [30, 19, -13, -3, 10, 3]]) leaf(p, ...a);
    p.put(from(['..#..', '.#y#.', '#yyo#', '#gyg#', '#ygy#', '.#r#.', '.#r#.', '..#..'], { y: B[4], g: B[3], o: B[5], r: R[1] }), 32, 27); }), 'cay_chuoi'); }

// ---- Bụi tre: thân chụm ở gốc rồi ngả ra, ngọn cong, lá từng chùm mỏng ----
const bamboo = (w, h, s, stalks) => draw(w, h, s, p => { shade(p, w / 2, h - 3, w * 0.32, 3);
  const tips = []; for (const [x0, x1, top, bend] of stalks) { const t = new P(w, h), y0 = h - 3; for (let y = y0; y >= top; y--) { const k = (y0 - y) / (y0 - top), x = Math.round(x0 + (x1 - x0) * k * k + bend * k * k * k); t.set(x, y, B[4]).set(x + 1, y, B[3]).set(x + 2, y, B[2]); if ((y0 - y) % 7 === 5) t.set(x, y, B[1]).set(x + 1, y, B[1]).set(x + 2, y, B[1]); if ((y0 - y) % 7 === 4) t.set(x, y, B[5]); if (k > 0.35 && (y + x0) % 5 === 0) tips.push([x + 1, y, k]); } p.put(rim(t, B[0]), 0, 0); tips.push([Math.round(x1 + bend) + 1, top, 1]); }
  const f = new P(w, h); for (const [x, y, k] of tips.sort((a, b) => b[1] - a[1])) for (let n = 0; n < 5 + 4 * k; n++) { const a = random() * 6.3, d = random() * (3 + 5 * k), lx = Math.round(x + Math.cos(a) * d * 1.35), ly = Math.round(y + Math.sin(a) * d * 0.7), way = random() < 0.5 ? -1 : 1, tone = ly < y - 1 ? 4 : random() < 0.4 ? 2 : 3; for (let j = 0; j < 4; j++) f.set(lx + way * j, ly + (j >> 1), B[j === 0 && tone === 4 ? 5 : tone]); }
  p.put(rim(f, B[0]), 0, 0); });
save(bamboo(44, 58, 3, [[17, 9, 12, -4], [26, 34, 12, 4], [19, 14, 6, -2], [24, 28, 5, 3], [21, 21, 3, 0], [15, 6, 22, -3], [28, 37, 22, 2]]), 'bui_tre');
save(bamboo(40, 50, 8, [[16, 10, 10, -5], [22, 27, 6, 4], [19, 18, 4, -1], [25, 32, 16, 3]]), 'bui_tre.2');
save(bamboo(48, 62, 15, [[18, 9, 14, -4], [21, 15, 7, -4], [24, 24, 3, 1], [27, 32, 7, 4], [30, 38, 15, 4], [16, 5, 26, -2], [32, 41, 27, 2], [23, 19, 10, 0]]), 'bui_tre.3');

// ---- Đá ----
const rock = (p, cx, base, rx, ry, cuts) => { const t = new P(p.w, p.h); for (let y = 0; y < p.h; y++) for (let x = 0; x < p.w; x++) { const u = (x + 0.5 - cx) / rx, v = (y + 0.5 - (base - ry * 0.75)) / ry; if (Math.abs(u) ** 2.6 + Math.abs(v) ** 2.4 > 1 || y >= base) continue; let tone = 3; if (v < -0.45 - u * 0.25) tone = 4; if (u - v * 0.4 > 0.35) tone = 2; if (u - v * 0.3 > 0.72 || v > 0.55) tone = 1; for (const [a, b, c] of cuts) if (Math.abs(u * a + v * b - c) < 0.07) tone = Math.max(1, tone - 1); if (tone === 4 && u < -0.2 && v < -0.6) tone = 5; t.set(x, y, S[tone]); } p.put(rim(t, O), 0, 0); };
const moss = (p, list) => { for (const [x, y, rx, ry] of list) { const f = new P(p.w, p.h); clump(f, x, y, rx, ry, L, { grain: 0.1 }); for (let j = 0; j < p.h; j++) for (let i = 0; i < p.w; i++) if (f.get(i, j) && p.get(i, j) && p.get(i, j) !== O) p.set(i, j, f.get(i, j)); } };
save(draw(30, 24, 2, p => { shade(p, 15, 21, 14, 3); rock(p, 14, 22, 12, 12, [[1, 0.6, 0.1]]); rock(p, 24, 23, 5, 5, []); moss(p, [[10, 5, 7, 3], [16, 7, 4, 2]]); }), 'mo_da.2');
save(draw(32, 30, 4, p => { shade(p, 16, 27, 15, 3); rock(p, 20, 28, 9, 15, [[1, 0.2, 0.2], [0.3, 1, 0.15]]); rock(p, 9, 28, 8, 9, [[1, -0.4, 0]]); moss(p, [[18, 9, 4, 2], [5, 27, 4, 2]]); }), 'mo_da.3');

// ---- Cỏ tranh: bụi ngả theo gió, bông trắng thưa ----
const grass = (w, h, s, n, plumes) => draw(w, h, s, p => { const f = new P(w, h), mid = w / 2; for (let i = 0; i < n; i++) { const x0 = mid + (random() - 0.5) * w * 0.4, x1 = x0 + (random() - 0.4) * w * 0.75, top = h * (0.25 + random() * 0.4), c = [K[2], K[3], K[4], C[1], C[2]][i % 5]; for (let y = h - 1; y >= top; y--) { const k = (h - 1 - y) / (h - 1 - top); f.set(Math.round(x0 + (x1 - x0) * k * k), y, k < 0.18 ? C[0] : c); } }
  for (let i = 0; i < plumes; i++) { const x = Math.round(3 + (w - 7) * (i + 0.5) / plumes + random() * 2), y = Math.round(1 + random() * 4); for (let j = y; j < h - 3; j++) f.set(Math.round(x + (mid - x) * ((j - y) / (h - y)) ** 1.5), j, K[3]); for (let j = 0; j < 5; j++) f.set(x + (j < 2 ? 1 : 0), y + j, j === 4 ? M.tranh[5] : M.voi[5]); } p.put(f, 0, 0); });
save(grass(18, 20, 5, 20, 2), 'co_tranh'); save(grass(20, 16, 9, 24, 0), 'co_tranh.2'); save(grass(20, 22, 13, 22, 3), 'co_tranh.3');

// ---- Cây cỏ làm cảnh, tên bắt đầu bằng canh. ----
{ const fern = s => draw(24, 16, s, p => { const f = new P(24, 16); for (const [dx, dy, d] of [[-10, -7, 9], [10, -7, 9], [-7, -11, 6], [7, -11, 6], [0, -12, 1], [-11, -2, 5], [11, -2, 5]]) for (let i = 0; i <= 12; i++) { const k = i / 12, x = Math.round(12 + dx * k), y = Math.round(14 + dy * k + d * k * k), r = i % 2 ? 0 : Math.round(2.4 * (1 - k)); for (let j = -r; j <= r; j++) f.set(x, y + j, L[j < 0 ? 4 : 2]); f.set(x, y, L[k > 0.7 ? 5 : 3]); } p.put(rim(f, L[0]), 0, 0); });
  save(fern(1), 'canh.duong_xi'); }
save(draw(28, 20, 3, p => { shade(p, 14, 17, 13, 3); crown(p, [[8, 12, 7, 5.5], [20, 12, 7, 5.5], [14, 8, 8, 6]], L, { edge: 0.12, grain: 0.22 }); }), 'canh.bui_ram');
save(draw(26, 18, 14, p => { shade(p, 13, 15, 12, 3); crown(p, [[8, 10, 7, 5.5], [18, 10, 7, 6]], L, { edge: 0.12, grain: 0.22 }); dots(p, 9, ['#FFFAE6', '#F0BE98', '#DE9A72']); }), 'canh.bui_hoa');
save(draw(22, 32, 6, p => { const f = new P(22, 32); for (let i = 0; i < 15; i++) { const x0 = 11 + (random() - 0.5) * 9, x1 = x0 + (random() - 0.5) * 14, top = 6 + random() * 13; for (let y = 31; y >= top; y--) { const k = (31 - y) / (31 - top), x = Math.round(x0 + (x1 - x0) * k * k); f.set(x, y, L[[2, 3, 4][i % 3]]).set(x + 1, y, L[k > 0.6 ? 4 : 1]); } } for (const [x, y] of [[4, 4], [10, 1], [16, 5]]) { for (let j = 0; j < 7; j++) f.rect(x + (j < 2 ? 1 : 0), y + j, j > 0 && j < 6 ? 2 : 1, 1, M.goToi[j < 3 ? 4 : 3]); for (let j = 7; j < 14; j++) f.set(x + 1, y + j, L[2]); } p.put(rim(f, L[0]), 0, 0); }), 'canh.lau');
save(draw(24, 20, 7, p => { const heart = (cx, cy, r) => { const f = new P(24, 20); for (let y = 0; y < 20; y++) for (let x = 0; x < 24; x++) { const u = (x + 0.5 - cx) / r, v = (y + 0.5 - cy) / r; if (Math.abs(u) < 1 - Math.max(0, v) * 0.95 && v > -0.75 + 0.35 * (1 - Math.abs(u) * 2 > 0 ? 1 - Math.abs(u) * 2 : 0) && v < 1.05) f.set(x, y, L[Math.abs(u) < 0.12 ? 5 : u < 0 ? 4 : 3]); } p.put(rim(f, L[0]), 0, 0); }; for (const [x, y] of [[6, 9], [18, 9], [12, 6]]) for (let j = y; j < 20; j++) p.set(Math.round(x + (12 - x) * (j - y) / (20 - y)), j, L[2]); heart(6, 8, 5.4); heart(18, 9, 5.2); heart(12, 5, 4.6); heart(12, 13, 5); }), 'canh.khoai_nuoc');
// Nằm sát đất, mỗi tệp vài hình 16 × 16.
const strip = (n, s, body) => draw(16 * n, 16, s, p => { for (let i = 0; i < n; i++) { const f = new P(16, 16); body(f, i); p.put(f, i * 16, 0); } });
save(strip(4, 21, (f, i) => { const [a, b] = [['#FFFAE6', '#F2CB58'], ['#F2CB58', '#DDAA38'], ['#C3A8CF', '#FFFAE6'], ['#F0BE98', '#F2CB58']][i]; for (const [x, y] of [[3, 4], [10, 3], [6, 10], [12, 11]].slice(0, 3 + i % 2)) { f.set(x, y + 3, C[1]).set(x + 1, y + 3, C[2]).set(x, y + 2, C[1]).set(x - 1, y + 3, C[2]); f.set(x, y - 1, a).set(x - 1, y, a).set(x + 1, y, a).set(x, y + 1, a).set(x, y, b); } }), 'canh.hoa_dai');
save(strip(3, 27, (f, i) => { for (let n = 0; n < 5 + i; n++) { const x = 1 + Math.floor(random() * 12), y = 2 + Math.floor(random() * 11), c = [[D[2], D[3]], [K[2], K[3]], [R[2], R[3]]][n % 3]; f.set(x, y, c[1]).set(x + 1, y, c[0]).set(x + 1, y - 1, c[1]).set(x + 2, y - 1, c[0]); } }), 'canh.la_rung');
save(strip(2, 28, (f, i) => { for (const [x, y] of i ? [[4, 7], [9, 10]] : [[7, 6]]) f.put(from(['.###.', '#rwr#', 'rrwrr', '#####', '.#s#.', '.#s#.'].map(r => r.replace(/^r/, '#').replace(/r$/, '#')), { r: R[3], w: M.voi[5], s: M.voi[3] }), x, y); }), 'canh.nam');
save(strip(3, 33, (f, i) => { const pad = (x, y, r) => { for (let b = -r; b <= r; b++) for (let a = -r - 1; a <= r + 1; a++) if ((a / (r + 1)) ** 2 + (b / r) ** 2 <= 1.05 && !(a > 0 && Math.abs(b) < a * 0.35)) f.set(x + a, y + b, L[a + b < -1 ? 4 : 3]); for (let a = -r; a <= r; a++) f.set(x + a, y + r + 1, W[1]); }; for (const [x, y, r] of [[[5, 5, 3], [11, 11, 2]], [[10, 5, 3], [4, 11, 2], [12, 12, 1]], [[7, 9, 3]]][i]) pad(x, y, r); if (i === 2) f.put(from(['.a.a.', 'abaca', 'bcbcb', '.bbb.'], { a: '#FFFAE6', b: '#F0BE98', c: '#DE9A72' }), 5, 5); }), 'canh.sen_sung');
save(strip(3, 35, (f, i) => { for (const [x, y, w, h] of [[[4, 5, 7, 5]], [[2, 8, 5, 4], [9, 4, 5, 4]], [[8, 8, 6, 5], [3, 4, 4, 3]]][i]) { f.rect(x + 1, y - 1, w - 2, h + 2, O).rect(x - 1 + 1, y, w, h, O).rect(x + 1, y, w - 2, h - 1, S[3]).rect(x + 1, y, w - 3, 1, S[5]).rect(x + w - 2, y + 1, 1, h - 2, S[2]); f.rect(x, y + h + 1, w, 1, W[4]); } }), 'canh.da_noi');

// ---- Nền rừng và suối: bộ ghép 4 × 4 ô, thứ tự như WorldView.DrawJoined ----
// Mỗi điểm hỏi "sâu vào trong bao nhiêu" bằng cách trộn bốn góc, rồi cộng chút gợn để mép không thẳng.
const joined = (s, paint) => draw(64, 64, s, p => { const wave = Array.from({ length: 16 }, (_, i) => Math.sin(i / 16 * 6.283 + 1) * 0.6 + Math.sin(i / 16 * 12.566 + 2) * 0.4);
  for (let n = 1; n < 16; n++) for (let y = 0; y < 16; y++) for (let x = 0; x < 16; x++) { const ease = t => t * t * (3 - 2 * t), u = ease((x + 0.5) / 16), v = ease((y + 0.5) / 16), a = n >> 3 & 1, b = n >> 2 & 1, c = n >> 1 & 1, d = n & 1;
    const deep = (a * (1 - u) + b * u) * (1 - v) + (c * (1 - u) + d * u) * v + (n === 15 ? 0 : (wave[x] + wave[y]) * 0.045), below = Math.min(15, y + 1), slope = (c * (1 - u) + d * u) - (a * (1 - u) + b * u); paint((c0) => p.set(n % 4 * 16 + x, (n >> 2) * 16 + y, c0), deep, slope, x, y, n); } });
{ const spots = {}; seed = 71; for (let i = 0; i < 9; i++) { const x = Math.floor(random() * 14), y = Math.floor(random() * 15); spots[`${x},${y}`] = C[1]; spots[`${x + 1},${y}`] = C[1]; } for (let i = 0; i < 6; i++) spots[`${Math.floor(random() * 16)},${Math.floor(random() * 16)}`] = C[3];
  save(joined(1, (set, deep, slope, x, y) => { if (deep > 0.5) set(spots[`${x},${y}`] ?? C[2]); else if (deep > 0.4 && (x * 7 + y * 3) % 5 < 2) set(C[2]); }), 'nen_rung'); }
// Suối: cùng màu nước với sông để hai dòng nhập vào nhau, nhưng bờ thấp, viền cỏ và sỏi thay cho bờ đất cao.
save(joined(1, (set, deep, slope, x, y, n) => { const pebble = (x * 5 + y * 11 + n) % 13;
  if (deep > 0.62) set(n === 15 && ((y === 4 && x > 2 && x < 6) || (y === 11 && x > 9 && x < 14)) ? W[3] : W[2]); else if (deep > 0.54) set(slope > 0.2 ? W[1] : W[3]); else if (deep > 0.47) set(slope > 0.2 ? W[0] : W[4]); else if (deep > 0.37) set(pebble < 2 ? S[4] : pebble < 4 ? S[2] : D[slope > 0.2 ? 1 : 3]); else if (deep > 0.31) set(C[1]); }), 'suoi');
// Qua suối: đá lội, cầu tre. Hình thứ nhất cho lối đi dọc, hình thứ hai cho lối đi ngang.
{ const stone = (f, x, y, w, h) => f.rect(x + 1, y, w - 2, h, O).rect(x, y + 1, w, h - 2, O).rect(x + 1, y + 1, w - 2, h - 3, S[4]).rect(x + 1, y + 1, w - 3, 1, S[5]).rect(x + 1, y + h - 3, w - 2, 1, S[2]).rect(x + 1, y + h, w - 2, 1, W[4]);
  save(new P(32, 16).put(draw(16, 16, 1, f => { stone(f, 2, 0, 8, 6); stone(f, 6, 7, 8, 6); }), 0, 0).put(draw(16, 16, 1, f => { stone(f, 0, 3, 7, 7); stone(f, 8, 6, 7, 7); }), 16, 0), 'da_loi');
  const down = draw(16, 16, 1, f => { for (let y = 0; y < 16; y += 4) f.rect(0, y, 16, 4, K[1]).rect(0, y, 16, 1, K[4]).rect(0, y + 1, 16, 1, K[3]).rect(0, y + 2, 16, 1, K[2]).set((y * 5 + 3) % 16, y + 1, K[1]).set((y * 5 + 11) % 16, y + 1, K[1]); });
  const across = draw(16, 16, 1, f => { for (let x = 0; x < 16; x += 4) f.rect(x, 0, 4, 16, K[1]).rect(x, 0, 1, 16, K[4]).rect(x + 1, 0, 1, 16, K[3]).rect(x + 2, 0, 1, 16, K[2]).set(x + 1, (x * 5 + 3) % 16, K[1]).set(x + 1, (x * 5 + 11) % 16, K[1]); });
  save(new P(32, 16).put(down, 0, 0).put(across, 16, 0), 'cau_tre'); }
