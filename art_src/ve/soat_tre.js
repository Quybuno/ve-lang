// Soát cả 3 bụi tre đặt cạnh nhau, cạnh luy_tre.png và cay_go.png (kèm hàng bóng đen) ở phóng x6 trên nền cỏ #9CBC50.
const fs = require('fs');
const path = require('path');
const Pic = require('../../tools/hinh/png.js');
const { auditPic } = require('./soat.js');

function makeSilhouette(pic, col = '#2A1A12') {
  const s = new Pic(pic.w, pic.h);
  for (let y = 0; y < pic.h; y++) {
    for (let x = 0; x < pic.w; x++) {
      if (pic.get(x, y)) s.set(x, y, col);
    }
  }
  return s;
}

function buildGroupSheet(outPath) {
  const grass = '#9CBC50';
  const artDir = path.join(__dirname, '../../game/art');
  const names = ['luy_tre.png', 'bui_tre.png', 'bui_tre.2.png', 'bui_tre.3.png', 'cay_go.png'];
  const pics = names.map(n => Pic.load(path.join(artDir, n)));
  const pad = 10;
  const maxH = Math.max(...pics.map(p => p.h));
  const rowW = pics.reduce((s, p) => s + p.w, 0) + pad * (pics.length + 1);
  const H = maxH * 2 + pad * 3;
  const canvas = new Pic(rowW, H).rect(0, 0, rowW, H, grass);

  const ground1 = pad + maxH;
  const ground2 = pad * 2 + maxH * 2;
  let x = pad;
  for (const p of pics) {
    canvas.put(p, x, ground1 - p.h);
    canvas.put(makeSilhouette(p), x, ground2 - p.h);
    x += p.w + pad;
  }

  fs.mkdirSync(path.dirname(outPath), { recursive: true });
  canvas.scale(6).save(outPath);

  const reports = ['bui_tre.png', 'bui_tre.2.png', 'bui_tre.3.png'].map(n =>
    auditPic(path.join(artDir, n), { allowEdges: false })
  );
  console.log(JSON.stringify(reports, null, 2));
}

if (require.main === module) {
  const out = process.argv[2] || path.join(__dirname, '../soat/tre_nhom.png');
  buildGroupSheet(out);
}

module.exports = { buildGroupSheet };
