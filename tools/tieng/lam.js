// Dựng mọi tệp trong game/audio từ hai nguồn đã tải về, xong thì mở Godot để nhập tiếng.
//   npm pack game-sound-effects@0.2.6      rồi giải nén: tiếng động CC0
//   apt-get install fluidsynth fluid-soundfont-gm      nhạc cụ, giấy phép MIT
// Lệnh: node tools/tieng/lam.js <thư mục package của npm> <tệp FluidR3_GM.sf2> [tên tệp cần dựng, bỏ trống là dựng hết]
// Lệnh này ghi đè tệp cùng tên trong game/audio. Thay một tiếng bằng tệp khác thì xóa dòng của nó ở đây.
const { execFileSync } = require('child_process');
const fs = require('fs'), os = require('os'), path = require('path');
const pcm = require('./pcm.js'), nhac = require('./nhac.js');

const [pack, soundfont, ...only] = process.argv.slice(2);
if (!soundfont) { console.log('Thiếu đường dẫn, xem đầu tệp.'); process.exit(1); }
const out = path.join(__dirname, '..', '..', 'game', 'audio');
const load = name => pcm.read(path.join(pack, 'public', 'sounds', `${name}.mp3`))[0];

const LOUD = -16;       // dB, tiếng động nào cũng cùng độ to; to nhỏ trong game chỉnh ở data/tieng.json
const BED_LOUD = -22;   // tiếng nền kéo dài thì thấp hơn, chừa chỗ cho phần khác

// Tiếng động: tên tệp → nguồn. Thêm from, to (giây) để cắt, hz để lọc tiếng ù.
const SHOTS = {
  chat_1: 'opengameart/wood_chop-2', chat_2: 'opengameart/wood_chop-3', chat_3: 'opengameart/wood_chop-4',
  cat_co_1: 'opengameart/leaves-1', cat_co_2: 'opengameart/leaves-3',
  dao_1: { of: 'opengameart/dig-1' },
  don_1: 'impact-sounds/impactMining_000', don_2: 'impact-sounds/impactMining_001', don_3: 'impact-sounds/impactMining_002',
  gieo_1: { of: 'opengameart/sprinkle-1', to: 0.45 }, gieo_2: { of: 'opengameart/sprinkle-1', from: 1, to: 1.45 },
  tuoi_1: { of: 'opengameart/pour-1', to: 0.8 }, tuoi_2: { of: 'opengameart/pour-2', from: 1, to: 1.8 },
  nhat_1: 'rpg-audio/cloth2', nhat_2: 'rpg-audio/cloth3',
  dat_xuong_1: 'impact-sounds/impactSoft_heavy_000', dat_xuong_2: 'impact-sounds/impactSoft_heavy_001',
  phoi_1: 'opengameart/leaves-5',
  xu_1: 'rpg-audio/handleCoins', xu_2: 'rpg-audio/handleCoins2',
  nut_1: 'impact-sounds/impactWood_light_000', nut_2: 'impact-sounds/impactWood_light_001',
  khong_duoc_1: 'impact-sounds/impactSoft_medium_000',
  mo_bang_1: 'rpg-audio/bookFlip2',
  ga_gay_1: { of: 'freesound/rooster-2', to: 2.8, hz: 200 }, ga_gay_2: { of: 'freesound/rooster-5', hz: 200 },
  ga_cuc_1: { of: 'freesound/chicken-1', hz: 200 }, ga_cuc_2: { of: 'freesound/chicken-3', hz: 200 },
  chim_1: { of: 'opengameart/bird-1', hz: 900 }, chim_2: { of: 'opengameart/bird-2', hz: 900 }, chim_3: { of: 'opengameart/bird-3', hz: 900 },
  chim_4: { of: 'opengameart/bird-5', hz: 900 }, chim_5: { of: 'opengameart/forest-1', from: 1, to: 5.5, hz: 900 },
  keo_ca_1: { of: 'opengameart/splash-4', to: 1.1 }, ca_can_1: { of: 'opengameart/splash-3', to: 0.6 },
  bat_1: { of: 'opengameart/swim-1', to: 0.5 }, bat_2: { of: 'opengameart/swim-1', from: 0.5, to: 1 },
  deo_1: { of: 'opengameart/chop_food-1', to: 0.3 }, deo_2: { of: 'opengameart/chop_food-2', to: 0.3 },
  dong_1: { of: 'opengameart/hammer-1', to: 0.4 }, dong_2: { of: 'opengameart/hammer-2', to: 0.4 },
  quet_1: { of: 'opengameart/leaves-2', to: 0.45, hz: 500 }, quet_2: { of: 'opengameart/leaves-2', from: 0.6, to: 1.05, hz: 500 },
  ech_1: 'opengameart/frog-1', ech_2: 'opengameart/frog-2',
};
for (const i of [0, 1, 2, 3, 4]) SHOTS[`buoc_co_${i + 1}`] = `impact-sounds/footstep_grass_00${i}`;
for (const i of [0, 1, 2, 3, 4]) SHOTS[`buoc_dat_${i + 1}`] = `rpg-audio/footstep0${i}`;
for (const i of [0, 1, 2]) SHOTS[`buoc_cat_${i + 1}`] = `impact-sounds/footstep_snow_00${i}`;
[1, 2, 5].forEach((n, i) => { SHOTS[`buoc_nuoc_${i + 1}`] = `opengameart/splash-${n}`; });

const shot = given => {
  const { of, from = 0, to = Infinity, hz = 40 } = typeof given === 'string' ? { of: given } : given;
  const whole = load(of), end = Math.min(to, whole.length / pcm.RATE);
  const cutEnds = [from > 0 ? 0.03 : 0.002, end < whole.length / pcm.RATE ? 0.12 : 0.02];
  return [pcm.fade(pcm.highpass(pcm.cut(whole, from, end), hz), ...cutEnds)];
};

const leveled = (name, db = 0) => pcm.level(shot(name), LOUD + db)[0];

// Ghép từ nhiều tiếng.
const MIXED = {
  suoi_xa_1: () => [pcm.fade(shot('opengameart/water_flow-3')[0], 1.8, 2.4)],
  cay_do_1: () => [pcm.mix([[leveled('opengameart/twig_snap-2'), 0], [leveled('opengameart/leaves-4', -3), 0.25], [leveled('impact-sounds/impactWood_heavy_000'), 0.95]])],
  quang_cau_1: () => [pcm.mix([[leveled('opengameart/whoosh-2', -4), 0], [leveled('opengameart/splash-2', -5), 0.38]])],
  dong_coc_1: () => [pcm.mix([0, 0.32, 0.64].map((at, i) => [leveled(`opengameart/hammer-${[1, 2, 5][i]}`, i - 2), at]))],
};

const bed = (name, hz, from, to, overlap = 2) => pcm.loop(pcm.highpass(pcm.cut(load(name), from, to), hz), overlap);
const BEDS = {
  nen_gio: () => pcm.widen(bed('opengameart/wind-4', 80, 0.3, 14.2, 3), 5),
  nen_mua: () => pcm.widen(bed('opengameart/rain-2', 60, 0.2, 10.6), 4),
  nen_de: () => pcm.widen(bed('opengameart/crickets-2', 1500, 0.2, 14.6), 6),
  nen_song: () => pcm.widen(bed('opengameart/water_flow-2', 60, 0.2, 8.5), 3),
};

const temp = fs.mkdtempSync(path.join(os.tmpdir(), 'tieng-'));
function music(name) {
  const score = path.join(temp, `${name}.mid`), wav = path.join(temp, `${name}.wav`);
  fs.writeFileSync(score, nhac.midi(name));
  execFileSync('fluidsynth', ['-ni', '-q', '-r', '44100', '-g', '0.6', '-F', wav, soundfont, score]);
  const heard = pcm.read(wav, 2), quiet = pcm.peak(heard) * pcm.gainOf(-60);
  let end = heard[0].length;
  while (end > 0 && heard.every(samples => Math.abs(samples[end - 1]) < quiet)) end--;
  return heard.map(samples => pcm.fade(samples.slice(0, end), 0, 1));
}

const makes = {
  ...Object.fromEntries(Object.entries(SHOTS).map(([name, given]) => [name, () => [pcm.level(shot(given), LOUD), 3]])),
  ...Object.fromEntries(Object.entries(MIXED).map(([name, make]) => [name, () => [pcm.level(make(), LOUD), 3]])),
  ...Object.fromEntries(Object.entries(BEDS).map(([name, make]) => [name, () => [pcm.level(make(), BED_LOUD), 3]])),
  ...Object.fromEntries([...nhac.songs, ...nhac.jingles].map(name => [name, () => [pcm.level(music(name), LOUD), 4]])),
};
fs.mkdirSync(out, { recursive: true });
for (const name of only.length ? only : Object.keys(makes)) {
  const [channels, quality] = makes[name]();
  pcm.write(path.join(out, `${name}.ogg`), channels, quality);
  console.log(`${name}.ogg  ${(channels[0].length / pcm.RATE).toFixed(2)} giây  to nhất ${pcm.loudest(channels).toFixed(1)} dB  đỉnh ${(20 * Math.log10(pcm.peak(channels))).toFixed(1)} dB`);
}
fs.rmSync(temp, { recursive: true });
