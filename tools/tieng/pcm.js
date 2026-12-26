// Đọc, sửa, ghi mẫu âm thanh. Mọi phép tính làm trên số thực, một mảng cho mỗi kênh, 44100 mẫu một giây.
const { execFileSync } = require('child_process');
const RATE = 44100;

/** @returns {Float32Array[]} */
function read(file, channels = 1) {
  const raw = execFileSync('ffmpeg', ['-v', 'error', '-i', file, '-ac', channels, '-ar', RATE, '-f', 'f32le', '-'], { maxBuffer: 1 << 30 });
  const all = new Float32Array(raw.buffer.slice(raw.byteOffset, raw.byteOffset + raw.length));
  return Array.from({ length: channels }, (_, c) => Float32Array.from({ length: all.length / channels }, (_, i) => all[i * channels + c]));
}

/** Ghi OGG Vorbis. bitexact để dựng lại thì ra đúng tệp cũ. */
function write(file, channels, quality) {
  const all = new Float32Array(channels[0].length * channels.length);
  channels.forEach((samples, c) => samples.forEach((v, i) => { all[i * channels.length + c] = v; }));
  execFileSync('ffmpeg', ['-v', 'error', '-y', '-f', 'f32le', '-ar', RATE, '-ac', channels.length, '-i', '-', '-c:a', 'libvorbis', '-q:a', quality,
    '-map_metadata', '-1', '-fflags', '+bitexact', '-flags:a', '+bitexact', file], { input: Buffer.from(all.buffer) });
}

const gainOf = db => 10 ** (db / 20);
const peak = channels => channels.reduce((most, samples) => samples.reduce((m, v) => Math.max(m, Math.abs(v)), most), 0);

/** Độ to của đoạn 50 ms to nhất, tính bằng dB. Tiếng ngắn thì đo thế này sát với tai nghe hơn là đo cả tệp. */
function loudest(channels) {
  const size = RATE / 20;
  let most = 0;
  for (let from = 0; from === 0 || from + size <= channels[0].length; from += Math.floor(size / 2)) {
    let sum = 0, count = 0;
    for (const samples of channels) for (let i = from; i < Math.min(from + size, samples.length); i++, count++) sum += samples[i] ** 2;
    most = Math.max(most, Math.sqrt(sum / count));
  }
  return 20 * Math.log10(most);
}

/** Đưa về cùng độ to, nhưng đỉnh không quá -1 dB để không vỡ tiếng. */
function level(channels, target) {
  const gain = Math.min(gainOf(target - loudest(channels)), gainOf(-1) / peak(channels));
  return channels.map(samples => samples.map(v => v * gain));
}

/** Lọc bỏ tiếng ù dưới một tần số. */
function highpass(samples, hz) {
  const keep = 1 / (1 + 2 * Math.PI * hz / RATE);
  let before = 0, out = 0;
  return samples.map(v => { out = keep * (out + v - before); before = v; return out; });
}

function fade(samples, start, end) {
  const a = start * RATE, b = end * RATE, n = samples.length;
  return samples.map((v, i) => v * Math.min(1, a ? i / a : 1, b ? (n - 1 - i) / b : 1));
}

const cut = (samples, from, to) => samples.slice(Math.round(from * RATE), Math.round(to * RATE));

/** Nối đuôi vào đầu bằng một đoạn chồng nhau, để lặp lại mà không nghe thấy chỗ nối. */
function loop(samples, overlap) {
  const n = Math.round(overlap * RATE), length = samples.length - n;
  return samples.slice(0, length).map((v, i) => i >= n ? v : v * Math.sin(i / n * Math.PI / 2) + samples[length + i] * Math.cos(i / n * Math.PI / 2));
}

/** Hai tai nghe cùng một vòng lặp nhưng lệch nhau, để tiếng một kênh nghe rộng ra. */
const widen = (samples, seconds) => [samples, samples.map((_, i) => samples[(i + Math.round(seconds * RATE)) % samples.length])];

/** Chồng nhiều tiếng lên nhau. @param {[Float32Array, number][]} parts mỗi phần là mẫu và giây bắt đầu */
function mix(parts) {
  const out = new Float32Array(Math.max(...parts.map(([samples, at]) => Math.round(at * RATE) + samples.length)));
  for (const [samples, at] of parts) samples.forEach((v, i) => { out[Math.round(at * RATE) + i] += v; });
  return out;
}

module.exports = { RATE, read, write, level, highpass, fade, cut, loop, widen, mix, gainOf, loudest, peak };
