// Công cụ soát hình: phóng x6 trên nền cỏ #9CBC50, đặt cạnh cay_go.png, cay_chuoi.png và bóng đen (silhouette).
// Đồng thời kiểm tra kích thước, bảng màu mục 4 + 6.3, alpha chỉ 0 hoặc 255, và mép khung.
const fs = require('fs');
const path = require('path');
const Pic = require('../../tools/hinh/png.js');
const M = require('../../tools/hinh/mau.js');

// Tập hợp toàn bộ màu hợp lệ từ mục 4 và 6.3 của ART_UI_SPEC.md
const VALID_COLORS = new Set([
  // 4.1 Theo mùa
  '#4F7631','#6A903B','#87AA46','#9CBC50','#B4CE64','#D5E58C',
  '#3E7A3B','#559243','#6CA94A','#83BB54','#A4CF69','#CDE794',
  '#77782E','#95933A','#B1AA46','#C4BB55','#D9CE70','#EFE6A0',
  '#5F7350','#788A5E','#909E6C','#A3AE7C','#BAC395','#DADFBE',
  '#1C331C','#2B4C22','#3F6B28','#5C8D2F','#86B43B','#BEDB5E',
  '#17331F','#225026','#31702C','#4B9335','#76B842','#B2DD62',
  '#2A3A20','#46552A','#6B7434','#97943F','#C2B553','#E6DA84',
  '#20352C','#34503E','#4E6B50','#6E8A63','#98AD80','#C6D3A8',
  '#24491F','#35692A','#4F8D30','#74B43A','#A2D24C','#D8F07E',
  '#1D4A24','#2A6A2C','#3F8C35','#5FAE3F','#8CCB4E','#C6EA7C',
  '#8A5A1E','#B07A28','#D09A36','#E6B94C','#F4D673','#FFF0B0',
  '#4E7A64','#6A9A84','#8DB8A0','#B0D2B8','#D8EBD0',
  '#4A332B','#63453A','#7C5848','#946D58','#AE8870',
  '#24503F','#3D7050','#639A64','#96C480','#CBE8AE',
  // 4.2 Dùng chung
  '#8A5836','#B0733F','#CC8B50','#E0A462','#EDBB7E','#F8D7A4',
  '#51261E','#7E3B2A','#A5553A','#C47450','#DE9A72','#F0BE98',
  '#234E70','#326B92','#4C8BB0','#79B0C6','#B0D6D8','#E6F5EC',
  '#54211A','#813322','#A7472B','#C55F37','#DC8050','#EFAA78',
  '#59381A','#875B26','#B47F33','#D7A346','#EFC768','#FBE49C',
  '#8D6A43','#BC955E','#DAB97C','#EED79F','#F9ECC4','#FFFAE6',
  '#6A4A30','#8F6840','#B38955','#CFA76F','#E3C28D','#F2DBB0',
  '#3A2217','#5D3922','#835330','#AB733F','#CF9756','#EDBF7D',
  '#2E1A14','#47291B','#673E26','#885733','#AB7746','#CC9C64',
  '#1C3F20','#2B5E28','#437F2F','#69A43A','#9CCB4B','#D5EC86',
  '#4B3218','#77542A','#A67B3C','#CDA254','#E9C87C','#FAE7B0',
  '#46424A','#6A6670','#8D8990','#AFABAC','#CDC9C4','#E9E5DC',
  '#5F523F','#8F816A','#B8AA8B','#D9CDAB','#F1E9CB','#FFFBEA',
  '#8C5A20','#BC8428','#DDAA38','#F2CB58','#FBE48C','#FFF6C8',
  // Da, nón, viền, 6.3
  '#2A1A12',
  '#8A4A30','#C67C52','#EBAC7C','#FFD3A6',
  '#865A2B','#BD8A45','#E2B765','#F7DC97','#FFF3CB',
  '#2C222F','#6F463C','#A35A36',
  '#3F5A8C','#4A8A58','#B9373A','#CC8D38','#6B4336',
]);

function auditPic(filePath, { allowEdges = false } = {}) {
  const p = Pic.load(filePath);
  const badColors = [];
  let semiAlpha = 0;
  for (let i = 0; i < p.w * p.h; i++) {
    const a = p.d[i * 4 + 3];
    if (a !== 0 && a !== 255) semiAlpha++;
  }
  for (const col of p.colors().keys()) {
    if (!VALID_COLORS.has(col)) badColors.push(col);
  }
  const box = p.box();
  const touchesEdge = box.x === 0 || box.y === 0 || (box.x + box.w) >= p.w || (box.y + box.h) >= p.h;
  const ok = badColors.length === 0 && semiAlpha === 0 && (allowEdges || !touchesEdge);
  return {
    file: path.basename(filePath),
    size: `${p.w}x${p.h}`,
    box,
    colorCount: p.colors().size,
    badColors,
    semiAlpha,
    touchesEdge,
    ok,
  };
}

function makeSilhouette(pic, col = '#2A1A12') {
  const s = new Pic(pic.w, pic.h);
  for (let y = 0; y < pic.h; y++) {
    for (let x = 0; x < pic.w; x++) {
      if (pic.get(x, y)) s.set(x, y, col);
    }
  }
  return s;
}

// Tạo ảnh soát x6: nền #9CBC50, gồm: [cay_go.png] [hình cần soát] [bóng đen] [cay_chuoi.png]
function makeReviewSheet(spritePath, outPath, { tileMode = false } = {}) {
  const grass = '#9CBC50';
  const sp = Pic.load(spritePath);
  const refTree = Pic.load(path.join(__dirname, '../../game/art/cay_go.png'));
  const refBanana = Pic.load(path.join(__dirname, '../../game/art/cay_chuoi.png'));
  const sil = makeSilhouette(sp);

  let canvas;
  if (tileMode) {
    // Cho luy_tre: xếp 3 mảnh liền ngang + 2 hàng sâu (lệch 32px) để kiểm tra khớp mép và xếp chồng!
    const W = sp.w * 3 + refTree.w + 24;
    const H = sp.h + 44;
    canvas = new Pic(W, H).rect(0, 0, W, H, grass);
    // Hàng sau (cách 32px lên trên, lệch nửa ô)
    const backY = 4;
    for (let i = 0; i < 3; i++) canvas.put(sp, 6 + i * sp.w, backY);
    // Hàng trước (dưới hàng sau 32px)
    const frontY = backY + 32;
    for (let i = 0; i < 3; i++) canvas.put(sp, 6 + i * sp.w, frontY);
    // Đứng cạnh cây gỗ để so nét
    canvas.put(refTree, 14 + sp.w * 3, frontY + sp.h - refTree.h);
  } else {
    const pad = 10;
    const maxH = Math.max(sp.h, refTree.h, refBanana.h) + 12;
    const W = pad + refTree.w + pad + sp.w + pad + sp.w + pad + refBanana.w + pad;
    canvas = new Pic(W, maxH).rect(0, 0, W, maxH, grass);
    const groundY = maxH - 6;
    let x = pad;
    canvas.put(refTree, x, groundY - refTree.h);
    x += refTree.w + pad;
    canvas.put(sp, x, groundY - sp.h);
    x += sp.w + pad;
    canvas.put(sil, x, groundY - sp.h);
    x += sp.w + pad;
    canvas.put(refBanana, x, groundY - refBanana.h);
  }

  fs.mkdirSync(path.dirname(outPath), { recursive: true });
  canvas.scale(6).save(outPath);
}

if (require.main === module) {
  const args = process.argv.slice(2);
  const spritePath = args[0];
  const outPath = args[1];
  const tileMode = args.includes('--tile');
  const allowEdges = args.includes('--allow-edges') || tileMode;
  const report = auditPic(spritePath, { allowEdges });
  makeReviewSheet(spritePath, outPath, { tileMode });
  console.log(JSON.stringify(report, null, 2));
}

module.exports = { auditPic, makeReviewSheet, VALID_COLORS };
