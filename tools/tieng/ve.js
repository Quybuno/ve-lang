// Tiếng ve mùa hạ, dựng hẳn bằng tính toán nên không cần tải nguồn nào: node tools/tieng/ve.js, rồi mở Godot để nhập tiếng.
// Mỗi con ve là một chuỗi nhịp bụng rất nhanh, mỗi nhịp làm rung một khoảng tần số quanh 4 kHz; cả tiếng dâng lên rồi lặng xuống.
const path = require('path'), pcm = require('./pcm.js');
const LOUD = -20;

// Số giả ngẫu nhiên cố định, để dựng lại thì ra đúng tệp cũ.
const dice = seed => () => { seed = Math.imul(seed ^ (seed >>> 15), 1 | seed) + 0x6D2B79F5 | 0; return ((seed ^ (seed >>> 14)) >>> 0) / 4294967296; };

/** @param {{seed: number, seconds: number, hz: number, beat: number, swell: number}} cicada hz độ cao, beat số nhịp bụng mỗi giây, swell số lần dâng mỗi giây */
function sing({ seed, seconds, hz, beat, swell }) {
  const roll = dice(seed), n = Math.round(seconds * pcm.RATE), out = new Float32Array(n);
  // Bộ lọc cộng hưởng: tiếng rè thô đi qua thì còn lại đúng khoảng tần số của con ve.
  const width = 0.988, a = 2 * width * Math.cos(2 * Math.PI * hz / pcm.RATE), b = -width * width;
  let y1 = 0, y2 = 0;
  for (let i = 0; i < n; i++) {
    const t = i / pcm.RATE, inBeat = t * beat % 1, click = Math.exp(-inBeat * 7);
    const y = (roll() * 2 - 1) * click + a * y1 + b * y2;
    [y1, y2] = [y, y1];
    out[i] = y * (0.75 + 0.25 * Math.sin(2 * Math.PI * swell * t));
  }
  return pcm.fade(out, seconds * 0.3, seconds * 0.4);
}

const near = (cicada, db) => pcm.level([sing(cicada)], LOUD + db)[0];
const makes = {
  ve_1: () => pcm.mix([[near({ seed: 7, seconds: 6.5, hz: 4100, beat: 118, swell: 2.6 }, 0), 0], [near({ seed: 21, seconds: 5, hz: 4550, beat: 131, swell: 3.1 }, -6), 1.2]]),
  ve_2: () => pcm.mix([[near({ seed: 33, seconds: 5, hz: 3900, beat: 104, swell: 3.4 }, 0), 0], [near({ seed: 48, seconds: 5.5, hz: 4300, beat: 124, swell: 2.2 }, -4), 1.5]]),
};
for (const [name, make] of Object.entries(makes)) {
  const sound = pcm.level([make()], LOUD);
  pcm.write(path.join(__dirname, '..', '..', 'game', 'audio', `${name}.ogg`), sound, 3);
  console.log(`${name}.ogg  ${(sound[0].length / pcm.RATE).toFixed(2)} giây  to nhất ${pcm.loudest(sound).toFixed(1)} dB`);
}
