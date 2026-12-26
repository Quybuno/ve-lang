// Nhạc tự soạn cho Về Làng: sáo và đàn tranh, thang năm âm. Đổi bản nhạc dưới đây thành tệp MIDI cho fluidsynth chơi.
// Trong bộ tiếng General MIDI không có đàn tranh, nên dùng koto (107), là đàn cùng họ; sáo dùng flute (73).
const BAC = [0, 2, 5, 7, 9], NAM = [0, 3, 5, 7, 10];
const TRANH = 0, SAO = 1;
const TICKS = 480;

// Giai điệu ghi theo ô nhịp bốn phách: "bậc:phách", bậc đếm từ 0 trên thang năm âm, 5 là quãng tám trên; "-" là nghỉ; "~" là láy.
// Dòng tranh ghi bậc gốc của từng ô nhịp.
const SONGS = {
  // Sáng: nhẹ, đi lên.
  nhac_sang: {
    scale: BAC, root: 62, tempo: 76, pattern: [[0, 0], [1, 3], [1.5, 5], [2, 7], [3, 5], [3.5, 8]],
    tranh: '0 0 3 0 | 0 2 3 0 | 0 3 2 3 | 0 2 3 0 | 2 3 0 3 | 0 2 3 0 | 0 3 0 0',
    sao: `-:4 | -:4 | -:4 | -:4
      | 5:1.5 6:0.5 ~7:2 | 8:1 7:1 6:2 | 5:1 3:1 4:1 5:1 | ~3:3 -:1
      | 5:1.5 6:0.5 7:1 8:1 | ~10:2 8:1 7:1 | 6:1 7:1 6:0.5 5:0.5 3:1 | ~5:3 -:1
      | -:4 | -:4 | -:4 | -:4
      | 7:1.5 8:0.5 ~10:2 | 8:1 7:1 5:2 | 6:1 7:0.5 6:0.5 5:1 3:1 | ~4:3 -:1
      | 5:1.5 6:0.5 7:1 8:1 | 10:1 8:1 ~7:2 | 6:1 5:1 3:1 4:1 | ~5:4
      | -:4 | -:4 | -:4 | -:4`,
  },
  // Chiều: chậm hơn, giai điệu đi xuống.
  nhac_chieu: {
    scale: BAC, root: 55, tempo: 64, pattern: [[0, 0], [0.5, 3], [1, 5], [2, 8], [2.5, 7], [3, 5]],
    tranh: '0 3 0 3 | 0 2 3 0 | 3 0 2 0 | 0 3 2 3 | 0 2 3 0 | 0 3 0 0',
    sao: `-:4 | -:4 | -:4 | -:4
      | ~12:2 11:1 10:1 | 8:3 10:1 | 11:1 10:1 8:1 7:1 | ~8:3 -:1
      | 10:2 8:1 7:1 | ~5:3 6:1 | 7:1 8:1 7:1 6:1 | ~5:3 -:1
      | -:4 | -:4 | 12:1 13:1 ~12:2 | 11:1 10:1 8:2
      | ~10:2 8:1 7:1 | 8:1.5 7:0.5 6:2 | 7:1 6:1 5:1 3:1 | ~5:4
      | -:4 | -:4 | -:4 | -:4`,
  },
  // Đêm: thưa, hơi Nam, phần lớn là đàn tranh một mình.
  nhac_dem: {
    scale: NAM, root: 57, tempo: 54, pattern: [[0, 0], [1.5, 5], [2, 7], [3.5, 8]],
    tranh: '0 0 3 0 | 2 0 3 0 | 0 3 2 0 | 3 2 0 0 | 0 0',
    sao: `-:4 | -:4 | -:4 | -:4
      | -:2 ~7:2 | 8:1.5 7:0.5 5:2 | 6:1 5:1 3:2 | ~5:3 -:1
      | -:4 | -:4 | -:2 10:2 | ~8:2 7:1 5:1
      | 6:2 7:1 6:1 | ~5:2 3:2 | 4:1 3:1 ~5:2 | -:4
      | -:4 | -:4`,
  },
};

// Câu nhạc ngắn khi có tin vui. Mỗi nốt: [giây bắt đầu, nhạc cụ, bậc, giây ngân, lực].
const JINGLES = {
  mung_nha_xong: { scale: BAC, root: 62, notes: [[0, TRANH, 0, 2, 80], [0.18, TRANH, 3, 2, 76], [0.36, TRANH, 5, 2, 80], [0.54, TRANH, 7, 2, 84], [0.9, TRANH, 8, 2, 84], [1.26, TRANH, 10, 2.5, 90], [1.26, TRANH, 5, 2.5, 70]] },
  mung_dan_ve: { scale: BAC, root: 62, notes: [[0, TRANH, 0, 2, 72], [0, SAO, 5, 0.35, 80], [0.4, SAO, 6, 0.35, 80], [0.8, SAO, 7, 0.7, 86], [0.8, TRANH, 3, 2, 72], [1.6, SAO, 10, 0.35, 88], [2, SAO, 8, 0.35, 84], [2.4, SAO, 7, 1.4, 86], [2.4, TRANH, 0, 2.5, 74], [2.55, TRANH, 5, 2.5, 70], [2.7, TRANH, 7, 2.5, 70]] },
  mung_len_cap: {
    scale: BAC, root: 62, notes: [
      ...Array.from({ length: 11 }, (_, i) => [i * 0.07, TRANH, i, 2, 62 + 3 * i]),
      [0.95, SAO, 7, 0.4, 90], [1.4, SAO, 8, 0.4, 90], [1.85, SAO, 10, 0.85, 96], [1.85, TRANH, 0, 2, 84], [1.85, TRANH, 5, 2, 80],
      [2.75, SAO, 8, 0.4, 88], [3.2, SAO, 12, 1.8, 98], [3.2, TRANH, 3, 3, 84], [3.35, TRANH, 5, 3, 80], [3.5, TRANH, 8, 3, 80], [3.65, TRANH, 10, 3, 84],
    ],
  },
  mung_do_cu: { scale: NAM, root: 69, notes: [[0, TRANH, 5, 2, 70], [0.3, TRANH, 3, 2, 66], [0.6, TRANH, 7, 2, 74], [1.05, TRANH, 5, 2.5, 60], [1.12, TRANH, 8, 2.5, 72]] },
};

const pitch = (song, degree) => song.root + song.scale[degree % 5] + 12 * Math.floor(degree / 5);

/** Số giả ngẫu nhiên có hạt giống, để nốt không đều như máy mà lần nào dựng cũng ra một bản. */
function wobble(seed) {
  let state = seed;
  return size => { state = (state * 48271) % 2147483647; return (state / 2147483647 * 2 - 1) * size; };
}

function songNotes(name) {
  const song = SONGS[name], notes = [], random = wobble(name.length * 7919), beat = 60 / song.tempo;
  const roots = song.tranh.split(/[\s|]+/).map(Number), bars = song.sao.split('|').map(bar => bar.trim().split(/\s+/));
  if (roots.length !== bars.length) throw new Error(`${name}: tranh có ${roots.length} ô nhịp, sáo có ${bars.length}.`);
  bars.forEach((bar, b) => {
    const start = b * 4, solo = bar[0] === '-:4', last = b === bars.length - 1;
    // Sáo nghỉ thì đàn tranh đánh rõ hơn. Ô cuối vuốt một chuỗi lên rồi để ngân.
    if (last) for (let i = 0; i <= 5; i++) notes.push([(start + i * 0.3) * beat, TRANH, pitch(song, i === 5 ? 10 : i * 2), 4, 66 - 4 * i]);
    else for (const [at, up] of song.pattern) notes.push([(start + at) * beat + Math.abs(random(0.012)), TRANH, pitch(song, roots[b] + up), 2.2, (solo ? 72 : 58) + random(6)]);
    let at = start;
    for (const token of bar) {
      const [, grace, degree, beats] = /^(~?)(-|\d+):([\d.]+)$/.exec(token), long = Number(beats);
      if (degree !== '-') {
        const from = at * beat + Math.abs(random(0.015)), note = pitch(song, Number(degree));
        if (grace) notes.push([from, SAO, pitch(song, Number(degree) + 1), 0.09, 70]);
        notes.push([from + (grace ? 0.09 : 0), SAO, note, long * beat * 0.94 - (grace ? 0.09 : 0), 76 + random(6)]);
      }
      at += long;
    }
    if (at !== start + 4) throw new Error(`${name}: ô nhịp ${b + 1} của sáo có ${at - start} phách.`);
  });
  return notes;
}

const jingleNotes = name => JINGLES[name].notes.map(([at, player, degree, long, force]) => [at, player, pitch(JINGLES[name], degree), long, force]);

function varint(n) {
  const bytes = [n & 127];
  while ((n >>= 7) > 0) bytes.unshift((n & 127) | 128);
  return bytes;
}

/** @returns {Buffer} tệp MIDI một rãnh, 120 phách một phút nên một giây là 960 tick */
function midi(name) {
  const events = [
    [0, [0xC0 | TRANH, 107]], [0, [0xB0 | TRANH, 7, 104]], [0, [0xB0 | TRANH, 10, 52]], [0, [0xB0 | TRANH, 91, 58]],
    [0, [0xC0 | SAO, 73]], [0, [0xB0 | SAO, 7, 78]], [0, [0xB0 | SAO, 10, 76]], [0, [0xB0 | SAO, 91, 80]],
  ];
  for (const [at, player, note, long, force] of SONGS[name] ? songNotes(name) : jingleNotes(name)) {
    events.push([Math.round(at * 2 * TICKS), [0x90 | player, note, Math.round(force)]]);
    events.push([Math.round((at + long) * 2 * TICKS), [0x80 | player, note, 0]]);
  }
  // Cùng lúc thì nhả nốt cũ trước khi đánh nốt mới.
  events.sort((a, b) => a[0] - b[0] || (a[1][0] & 0x10) - (b[1][0] & 0x10));
  const track = [];
  let now = 0;
  for (const [at, bytes] of events) { track.push(...varint(at - now), ...bytes); now = at; }
  track.push(0, 0xFF, 0x2F, 0);
  const head = Buffer.from([0x4D, 0x54, 0x68, 0x64, 0, 0, 0, 6, 0, 0, 0, 1, TICKS >> 8, TICKS & 255, 0x4D, 0x54, 0x72, 0x6B, 0, 0, 0, 0]);
  head.writeUInt32BE(track.length, 18);
  return Buffer.concat([head, Buffer.from(track)]);
}

module.exports = { songs: Object.keys(SONGS), jingles: Object.keys(JINGLES), midi };
