// Người chơi: đổi màu về bảng 4.2 và 6.3, xếp 4 hàng (xuống, lên, trái, phải) × 4 cột dáng đi, khung 24 × 32, chân chạm đáy.
const P = require('./png.js'), { map, near } = require('./nan.js'), O = '#2A1A12', dir = 'goc/nguoi/';
const T = { '#07080B': O, '#110C17': '#2C222F', '#201D24': '#2C222F', '#24212D': '#3B2F42', '#514E61': '#51465C', '#656FA6': '#3F5A8C', '#5A6195': '#3F5A8C', '#53598C': '#3F5A8C', '#3E4170': '#2D4167', '#363965': '#2D4167',
  '#F9D6B4': '#FFD3A6', '#EFAF92': '#EBAC7C', '#E69E80': '#C67C52', '#F9FCFA': '#FFFBEA', '#3E2D28': O, '#52413A': '#6B4336', '#51352B': '#6B4336', '#2E222A': '#47291B', '#271B26': '#2E1A14', '#6D4A30': '#835330', '#79583C': '#835330' };
const all = [...new Set(Object.values(T))], dark = { '#FFD3A6': '#EBAC7C', '#EBAC7C': '#C67C52', '#6B4336': '#47291B', '#47291B': '#2E1A14', '#835330': '#5D3922' };
const load = d => map(P.load(dir + d + '.png'), c => T[c] || near(c, all));
const HIP = 20, FOOT = 26; // hàng đầu của ống quần, hàng cuối của dép, trong hình gốc 28 × 28
const front = load('south'); for (const [x, y] of [[11, 14], [12, 15], [11, 16], [14, 13]]) front.set(x, y, '#3F5A8C'); for (let y = 13; y <= 18; y++) front.set(13, y, '#2D4167'); // áo cánh cài giữa, thay cổ chéo
const lift = (p, side) => { const o = new P(28, 28).put(p, 0, 0, 0, 0, 28, HIP + 1), l = side ? 14 : 0; o.put(p, 14 - l, HIP + 1, 14 - l, HIP + 1, 14, 6).put(p, l, HIP, l, HIP + 1, 14, 6); // một chân nhấc 1 px, thân nhô lên 1 px
  return new P(28, 28).put(o, 0, 0, 0, 1, 28, HIP).put(o, 0, HIP, 0, HIP, 28, 8); };
const stride = (p, swap) => { const o = new P(28, 28).put(p, 0, 0, 0, 0, 28, HIP + 1), leg = p.crop(0, HIP + 1, 28, FOOT - HIP), back = map(leg, c => dark[c] || c), [a, b] = swap ? [2, -2] : [-2, 2]; return o.put(back, a, HIP + 1).put(leg, b, HIP + 1); };
const rows = [['south', front, lift], ['north', load('north'), lift], ['west', load('west'), stride], ['east', load('east'), stride]], sheet = new P(96, 128);
rows.forEach(([, p, step], r) => [p, step(p, 0), p, step(p, 1)].forEach((f, c) => sheet.put(f, c * 24 - 2, r * 32 + 31 - FOOT)));
// Chỗ tràn sang khung bên cạnh thì báo, để không lẫn hình.
for (const [, p] of rows) { const b = p.box(); if (b.x < 2 || b.x + b.w > 26) console.log('rộng quá khung', b); }
sheet.save('../../game/art/nguoi_choi.png');
