// Tiếng của những dấu lạ trong làng, dựng hẳn bằng tính toán nên không cần tải nguồn nào: node tools/tieng/dau_la.js, rồi mở Godot để nhập tiếng.
// Sáo diều: ba ống dài, nhỡ, ngắn ngân cùng lúc, to nhỏ theo gió nên không ống nào đều. Lục lạc: một quả đồng nhỏ, viên bi chạm hai lần rồi thôi.
const path = require('path'), pcm = require('./pcm.js');
const LOUD = -20;

// Số giả ngẫu nhiên cố định, để dựng lại thì ra đúng tệp cũ.
const dice = seed => () => { seed = Math.imul(seed ^ (seed >>> 15), 1 | seed) + 0x6D2B79F5 | 0; return ((seed ^ (seed >>> 14)) >>> 0) / 4294967296; };
const smooth = t => t * t * (3 - 2 * t);

/** Gió: đường cong lên xuống chậm trong khoảng 0 tới 1. */
function gusts(roll, seconds, perSecond) {
  const points = Array.from({ length: Math.ceil(seconds * perSecond) + 2 }, roll);
  return t => { const at = t * perSecond, i = Math.floor(at); return points[i] + (points[i + 1] - points[i]) * smooth(at - i); };
}

/** Một ống sáo: gió mạnh thì to hơn, cao hơn một chút, và có lẫn hơi. */
function pipe({ seed, seconds, hz }) {
  const roll = dice(seed), wind = gusts(roll, seconds, 1.3), flutter = gusts(roll, seconds, 6), out = new Float32Array(Math.round(seconds * pcm.RATE));
  const width = 0.996, a = 2 * width * Math.cos(2 * Math.PI * hz / pcm.RATE), b = -width * width;
  let phase = 0, y1 = 0, y2 = 0;
  for (let i = 0; i < out.length; i++) {
    const t = i / pcm.RATE, blow = 0.25 + 0.75 * wind(t);
    phase += 2 * Math.PI * hz * (1 + 0.012 * (blow - 0.5) + 0.004 * (flutter(t) - 0.5)) / pcm.RATE;
    const breath = (roll() * 2 - 1) * 0.012 + a * y1 + b * y2;
    [y1, y2] = [breath, y1];
    out[i] = blow * (0.85 + 0.15 * flutter(t)) * (Math.sin(phase) + 0.22 * Math.sin(2 * phase) + 0.1 * Math.sin(3 * phase)) + blow * breath * 0.35;
  }
  return out;
}

const kite = (seed, seconds) => pcm.fade(pcm.mix([[pipe({ seed, seconds, hz: 220 }), 0], [pipe({ seed: seed + 5, seconds, hz: 293.7 }).map(v => v * 0.7), 0], [pipe({ seed: seed + 9, seconds, hz: 392 }).map(v => v * 0.45), 0]]), seconds * 0.35, seconds * 0.45);

/** Đồng nhỏ và dày nên các tiếng bồi không tròn với nhau, tiếng cao tắt trước. */
function clink(hz, seconds) {
  const partials = [[1, 1, 3.2], [1.52, 0.55, 4.6], [2.31, 0.5, 6], [3.07, 0.28, 9], [4.4, 0.18, 14]];
  return pcm.fade(Float32Array.from({ length: Math.round(seconds * pcm.RATE) }, (_, i) => partials.reduce((sum, [ratio, loud, decay]) => sum + loud * Math.exp(-decay * i / pcm.RATE) * Math.sin(2 * Math.PI * hz * ratio * i / pcm.RATE), 0)), 0.001, 0.2);
}

const makes = {
  sao_dieu_1: () => kite(11, 6.5), sao_dieu_2: () => kite(37, 8),
  luc_lac_1: () => pcm.mix([[clink(1180, 1.6), 0], [clink(1195, 1.2).map(v => v * 0.4), 0.13]]),
};
for (const [name, make] of Object.entries(makes)) {
  const sound = pcm.level([make()], LOUD);
  pcm.write(path.join(__dirname, '..', '..', 'game', 'audio', `${name}.ogg`), sound, 3);
  console.log(`${name}.ogg  ${(sound[0].length / pcm.RATE).toFixed(2)} giây  to nhất ${pcm.loudest(sound).toFixed(1)} dB`);
}
