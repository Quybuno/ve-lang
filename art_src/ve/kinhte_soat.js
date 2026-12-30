// Công cụ soát bộ hình kinh tế: kiểm tra bảng màu mục 4 + 6.3, alpha 0/255, kích thước,
// và ghép ảnh phóng x6 trên nền cỏ #9CBC50 gồm [MẪU CŨ] [HÌNH MỚI] [BÓNG ĐEN].
const fs = require('fs');
const path = require('path');
const Pic = require('../../tools/hinh/png.js');
const { VALID_COLORS } = require('./soat.js');

const REPO = path.resolve(__dirname, '../..');
const ART_DIR = path.join(REPO, 'game/art');
const SOAT_DIR = path.join(REPO, 'art_src/soat');
fs.mkdirSync(SOAT_DIR, { recursive: true });

function validatePic(pic, name, expectedW, expectedH) {
  if (pic.w !== expectedW || pic.h !== expectedH) {
    throw new Error(`${name}: sai kích thước ${pic.w}x${pic.h}, cần ${expectedW}x${expectedH}`);
  }
  const badColors = new Set();
  let badAlpha = 0;
  for (let i = 0; i < pic.w * pic.h; i++) {
    const a = pic.d[i * 4 + 3];
    if (a !== 0 && a !== 255) badAlpha++;
    if (a === 255) {
      const hex = '#' + pic.d.toString('hex', i * 4, i * 4 + 3).toUpperCase();
      if (!VALID_COLORS.has(hex)) badColors.add(hex);
    }
  }
  if (badAlpha > 0 || badColors.size > 0) {
    throw new Error(`${name}: badAlpha=${badAlpha}, badColors=${[...badColors].join(',')}`);
  }
}

function saveArt(pic, filename, expectedW, expectedH) {
  validatePic(pic, filename, expectedW, expectedH);
  const out = path.join(ART_DIR, filename);
  pic.save(out);
  return out;
}

function silhouette(pic, col = '#2A1A12') {
  const s = new Pic(pic.w, pic.h);
  for (let y = 0; y < pic.h; y++) {
    for (let x = 0; x < pic.w; x++) {
      if (pic.get(x, y)) s.set(x, y, col);
    }
  }
  return s;
}

function outline1px(pic, col = '#2A1A12') {
  const out = new Pic(pic.w, pic.h).put(pic, 0, 0);
  const dirs = [[1, 0], [-1, 0], [0, 1], [0, -1]];
  for (let y = 0; y < pic.h; y++) {
    for (let x = 0; x < pic.w; x++) {
      if (!pic.get(x, y)) {
        for (const [dx, dy] of dirs) {
          if (pic.get(x + dx, y + dy)) {
            out.set(x, y, col);
            break;
          }
        }
      }
    }
  }
  return out;
}

function fromGrid(rows, key) {
  const h = rows.length;
  const w = Math.max(...rows.map(r => r.length));
  const p = new Pic(w, h);
  for (let y = 0; y < h; y++) {
    const r = rows[y];
    for (let x = 0; x < r.length; x++) {
      const c = key[r[x]];
      if (c) p.set(x, y, c);
    }
  }
  return p;
}

// Tạo bảng soát phóng x6 trên nền cỏ #9CBC50.
// entries: [{ ref: 'lua.png', target: 'lua_nep.png' }, ...]
function makeCompareSheet(entries, outName, scale = 6) {
  const GRASS = '#9CBC50';
  const SEP = '#6A903B';
  const pad = 4;
  const loaded = entries.map(e => {
    const refPic = Pic.load(path.join(ART_DIR, e.ref));
    const newPic = Pic.load(path.join(ART_DIR, e.target));
    const silPic = silhouette(newPic);
    return { ...e, refPic, newPic, silPic };
  });

  // Với hình rộng (>= 64px) xếp dọc: MẪU / MỚI / BÓNG; với hình nhỏ xếp ngang: MẪU | MỚI | BÓNG
  let totalW = 0;
  let totalH = pad;
  const blocks = [];
  for (const item of loaded) {
    const wide = item.newPic.w >= 64;
    if (wide) {
      const bw = Math.max(item.refPic.w, item.newPic.w) + pad * 2;
      const bh = item.refPic.h + item.newPic.h + item.silPic.h + pad * 4;
      blocks.push({ item, wide, bw, bh });
      totalW = Math.max(totalW, bw);
      totalH += bh + 2;
    } else {
      const bw = item.refPic.w + item.newPic.w + item.silPic.w + pad * 4;
      const bh = Math.max(item.refPic.h, item.newPic.h) + pad * 2;
      blocks.push({ item, wide, bw, bh });
      totalW = Math.max(totalW, bw);
      totalH += bh + 2;
    }
  }

  const canvas = new Pic(totalW, totalH).rect(0, 0, totalW, totalH, GRASS);
  let y = pad;
  for (const b of blocks) {
    const { refPic, newPic, silPic } = b.item;
    if (b.wide) {
      canvas.put(refPic, pad, y);
      y += refPic.h + pad;
      canvas.put(newPic, pad, y);
      y += newPic.h + pad;
      canvas.put(silPic, pad, y);
      y += silPic.h + pad;
    } else {
      const maxH = Math.max(refPic.h, newPic.h);
      const base = y + maxH;
      canvas.put(refPic, pad, base - refPic.h);
      canvas.put(newPic, pad * 2 + refPic.w, base - newPic.h);
      canvas.put(silPic, pad * 3 + refPic.w + newPic.w, base - silPic.h);
      y += maxH + pad * 2;
    }
    canvas.rect(0, y, totalW, 1, SEP);
    y += 2;
  }

  const outPath = path.join(SOAT_DIR, outName);
  canvas.scale(scale).save(outPath);
  return outPath;
}

module.exports = {
  ART_DIR,
  SOAT_DIR,
  validatePic,
  saveArt,
  silhouette,
  outline1px,
  fromGrid,
  makeCompareSheet,
};
