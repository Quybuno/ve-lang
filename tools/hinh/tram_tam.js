// Hình TẠM cho ba loài trắm, đổi màu từ hình cá chép. Antigravity vẽ hình thật thì xóa file này.
// Chạy: node tools/hinh/tram_tam.js
const path = require('path');
const P = require('./png.js');
const art = f => path.join(__dirname, '../../game/art', f);

// Đổi mỗi điểm sang dải màu mới theo độ sáng; viền và mắt giữ nguyên.
function toRamp(src, ramp) {
  const out = new P(src.w, src.h);
  for (let y = 0; y < src.h; y++) for (let x = 0; x < src.w; x++) {
    const c = src.get(x, y);
    if (!c) continue;
    const [r, g, b] = [1, 3, 5].map(i => parseInt(c.slice(i, i + 2), 16));
    const light = (r * 3 + g * 6 + b) / 2550;
    out.set(x, y, light < 0.2 ? c : ramp[Math.min(ramp.length - 1, Math.floor((light - 0.2) / 0.8 * ramp.length))]);
  }
  return out;
}

const CO = ['#34503E', '#4E6B50', '#6E8A63', '#98AD80', '#C6D3A8'];
const DEN = ['#2C222F', '#46424A', '#46424A', '#6A6670', '#8D8990'];
const CU = ['#2C222F', '#2E1A14', '#46424A', '#6A6670', '#AB7746'];
for (const [mon, ramp] of [['tram_co', CO], ['tram_den', DEN], ['cu_tram', CU]]) {
  let khoe = toRamp(P.load(art('khoe.ca_chep.png')), ramp);
  if (mon === 'cu_tram') khoe = new P(64, 40).put(khoe, 8, 4);
  khoe.save(art(`khoe.${mon}.png`));
  toRamp(P.load(art('mon.ca_chep.png')), ramp).save(art(`mon.${mon}.png`));
}
