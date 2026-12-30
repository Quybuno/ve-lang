// Lô 2 phần người — Phố chợ (art_src/de_bai/pho_cho.md):
// Năm người: ba_xuyen, ong_be, co_thoa, ba_rieu, ong_nhi.
// Mỗi người: game/art/<tên>.png (96 × 128) và game/art/<tên>.di.png (192 × 128).
// Chạy: node art_src/nguon/pho_cho_lo2.js [--nhap <thu_muc_nhap>]

const P = require('../../tools/hinh/png.js');
const M = require('../../tools/hinh/mau.js');
const { from } = require('../../tools/hinh/khung.js');
const upright = require('../../tools/hinh/dang_di_doc.js');
const path = require('path');
const fs = require('fs');

const ROOT = path.join(__dirname, '../..');
const ART = path.join(ROOT, 'game/art');
const XEM = path.join(ROOT, 'art_src/xem_thu/pho_cho_lo2.png');

const O = M.vien[0]; // #2A1A12
const FW = 24, FH = 32, STEPS = 8;
const DIRS4 = [[1, 0], [-1, 0], [0, 1], [0, -1]];

// Toàn bộ màu hợp lệ theo ART_UI_SPEC mục 4 + mục 6.3 + màu chung đề bài (#2D4480)
const VALID_COLORS = new Set([
  O,
  // 4.1 Theo mùa
  ...M.co, ...M.la, ...M.laHa,
  '#3E7A3B', '#559243', '#6CA94A', '#83BB54', '#A4CF69', '#CDE794',
  '#77782E', '#95933A', '#B1AA46', '#C4BB55', '#D9CE70', '#EFE6A0',
  '#5F7350', '#788A5E', '#909E6C', '#A3AE7C', '#BAC395', '#DADFBE',
  '#2A3A20', '#46552A', '#6B7434', '#97943F', '#C2B553', '#E6DA84',
  '#20352C', '#34503E', '#4E6B50', '#6E8A63', '#98AD80', '#C6D3A8',
  '#24491F', '#35692A', '#4F8D30', '#74B43A', '#A2D24C', '#D8F07E',
  '#1D4A24', '#2A6A2C', '#3F8C35', '#5FAE3F', '#8CCB4E', '#C6EA7C',
  '#8A5A1E', '#B07A28', '#D09A36', '#E6B94C', '#F4D673', '#FFF0B0',
  // 4.2 Dùng chung
  ...M.dat, ...M.gach, ...M.nuoc, ...M.ngoi, ...M.tranh,
  ...M.voi, ...M.vach, ...M.go, ...M.goToi, ...M.tre,
  ...M.treKho, ...M.stone, ...M.vua, ...M.thoc, ...M.da,
  '#865A2B', '#BD8A45', '#E2B765', '#F7DC97', '#FFF3CB', // nón lá
  // 6.3 Màu tóc, màu áo + bậc tối chàm từ đề bài
  '#2C222F', '#6F463C', '#A35A36',
  '#3F5A8C', '#2D4480', '#4A8A58', '#B9373A', '#CC8D38', '#6B4336',
]);

// ============================================================================
// TIỆN ÍCH VẼ & KIỂM TRA
// ============================================================================
function parseFrame(name, rows, colors) {
  if (rows.length !== FH) throw new Error(`${name}: cần ${FH} hàng, có ${rows.length}`);
  rows.forEach((r, y) => {
    if (r.length !== FW) throw new Error(`${name} hàng ${y}: cần ${FW} cột, có ${r.length}`);
  });
  return from(rows, colors);
}

function addOutline(p) {
  const out = new P(p.w, p.h).put(p, 0, 0);
  for (let y = 0; y < p.h; y++) {
    for (let x = 0; x < p.w; x++) {
      if (!p.get(x, y) && DIRS4.some(([dx, dy]) => { const c = p.get(x + dx, y + dy); return c && c !== O; })) {
        out.set(x, y, O);
      }
    }
  }
  return out;
}

const near4 = (p, x, y) => DIRS4.some(([a, b]) => p.get(x + a, y + b));
function lay(f, layer, over = () => true) {
  for (let y = 0; y < FH; y++) {
    for (let x = 0; x < FW; x++) {
      if (!layer.get(x, y) && near4(layer, x, y) && over(x, y)) f.set(x, y, O);
    }
  }
  f.put(layer, 0, 0);
}

function checkPic(label, pic, cols, rows) {
  if (pic.w !== cols * FW || pic.h !== rows * FH) {
    throw new Error(`${label}: sai kích thước ${pic.w}x${pic.h}`);
  }
  for (let y = 0; y < pic.h; y++) {
    for (let x = 0; x < pic.w; x++) {
      const i = (y * pic.w + x) * 4;
      const a = pic.d[i + 3];
      if (a !== 0 && a !== 255) throw new Error(`${label} (${x},${y}): alpha=${a}`);
      if (a === 255) {
        const c = pic.get(x, y);
        if (!VALID_COLORS.has(c)) throw new Error(`${label} (${x},${y}): màu ngoài bảng ${c}`);
      }
    }
  }
  for (let r = 0; r < rows; r++) {
    const tops = [];
    for (let c = 0; c < cols; c++) {
      const f = pic.crop(c * FW, r * FH, FW, FH);
      const b = f.box();
      tops.push(b.y);
      if (b.y + b.h !== FH) {
        throw new Error(`${label} hàng ${r} cột ${c}: chân không chạm hàng cuối (đáy=${b.y + b.h - 1})`);
      }
      // Kiểm tra 1 khối liên thông
      const vis = new Uint8Array(FW * FH);
      let first = -1, total = 0;
      for (let y = 0; y < FH; y++) for (let x = 0; x < FW; x++) if (f.get(x, y)) { if (first < 0) first = y * FW + x; total++; }
      const q = [first]; vis[first] = 1; let seen = 0;
      while (q.length) {
        const cur = q.pop(); seen++;
        const cx = cur % FW, cy = (cur / FW) | 0;
        for (const [dx, dy] of DIRS4) {
          const nx = cx + dx, ny = cy + dy;
          if (nx >= 0 && nx < FW && ny >= 0 && ny < FH) {
            const ni = ny * FW + nx;
            if (!vis[ni] && f.get(nx, ny)) { vis[ni] = 1; q.push(ni); }
          }
        }
      }
      if (seen !== total) throw new Error(`${label} hàng ${r} cột ${c}: có mảnh rời (${seen}/${total})`);
      // Kiểm tra hở viền
      let openPx = 0;
      for (let y = 0; y < FH; y++) for (let x = 0; x < FW; x++) {
        const px = f.get(x, y);
        if (px && px !== O && DIRS4.some(([dx, dy]) => !f.get(x + dx, y + dy))) openPx++;
      }
      if (openPx > 2) throw new Error(`${label} hàng ${r} cột ${c}: hở viền ${openPx} điểm`);
    }
    // Kiểm tra đầu không nhảy quá 1 px giữa các khung kế nhau
    for (let c = 0; c < cols; c++) {
      const next = (c + 1) % cols;
      if (Math.abs(tops[c] - tops[next]) > 1) {
        throw new Error(`${label} hàng ${r}: đầu nhảy ${Math.abs(tops[c] - tops[next])} px giữa cột ${c} và ${next}`);
      }
    }
  }
}

// ============================================================================
// ĐỘNG TÁC BƯỚC 4 KHUNG (cho <tên>.png) VÀ 8 KHUNG NGANG (cho <tên>.di.png)
// Giữ nguyên nhịp LEG, ARM, BOB của tools/hinh/dang_di.js nhưng bảo toàn toàn bộ
// chi tiết thân áo (yếm, thắt lưng, tạp dề, tà áo, tay trần, đồ đeo lệch bên).
// ============================================================================
const LEG_R = [
  { cloth: [[-1, 1], [-1, 1], [0, 2], [1, 3], [2, 4], [3, 4]], foot: [[4, 6], [5, 6], [5, 5], [6, 5]] },
  { cloth: [[-1, 1], [0, 2], [1, 3], [1, 3], [1, 3], [1, 2]], foot: [[1, 6], [2, 6], [3, 6], [4, 6]] },
  { cloth: [[-1, 1], [-1, 1], [0, 2], [0, 2], [-1, 1], [-1, 0]], foot: [[-1, 6], [0, 6], [1, 6], [2, 6]] },
  { cloth: [[-1, 1], [-1, 1], [-1, 1], [-2, 0], [-2, 0], [-3, -2]], foot: [[-3, 6], [-2, 6], [-1, 6], [0, 6]] },
  { cloth: [[-1, 1], [-2, 0], [-2, 0], [-3, -1], [-4, -2], [-5, -4]], foot: [[-5, 5], [-5, 6], [-4, 6], [-3, 6]] },
  { cloth: [[-1, 1], [-1, 1], [-1, 1], [-3, 0], [-5, -2]], foot: [[-6, 4], [-6, 5], [-5, 5], [-5, 6]] },
  { cloth: [[-1, 1], [0, 2], [0, 2], [-1, 2], [-3, 0]], foot: [[-3, 5], [-2, 5], [-4, 4], [-1, 5]] },
  { cloth: [[-1, 1], [0, 2], [1, 3], [2, 4], [1, 3]], foot: [[2, 5], [3, 5], [4, 5], [5, 4]] },
];
const ARM_R = [
  [0, 0, 1, 2, 3, 4],
  [0, 0, 1, 2, 2, 3],
  [0, 0, 0, 0, 1, 1, 1],
  [0, 0, 0, -1, -1, -1, -1],
  [0, -1, -2, -2, -3, -3],
  [0, 0, -1, -2, -2, -2],
  [0, 0, 0, -1, -1, 0, 0],
  [0, 0, 0, 1, 1, 2, 2],
];
const BOB = [0, 1, 0, -1];
const SKIN_NEAR = ['#FFD3A6', '#EBAC7C'];
const SKIN_FAR = ['#C67C52', '#C67C52'];

function makeSideLeg(phase, hipX, hipY, cloth, footCol, rise, short = 0) {
  const p = new P(FW, FH);
  const { cloth: rows, foot } = LEG_R[phase];
  const kept = rows.filter((_, r) => r === 0 || r > short);
  for (let up = 1; up <= rise; up++) p.rect(hipX - 1, hipY - up, 3, 1, cloth[1]);
  kept.forEach(([a, b], r) => {
    for (let x = a; x <= b; x++) p.set(hipX + x, hipY + r, x === a && b > a ? cloth[0] : cloth[1]);
  });
  for (const [x, r] of foot) p.set(hipX + x, hipY + r - short, footCol[r === 6 ? 1 : 0]);
  return p;
}

function makeSideArm(phase, x, y, sleeve, skin, short = 0, sleeveRows = 99) {
  const p = new P(FW, FH);
  const rows = ARM_R[phase].filter((_, r) => r === 0 || r > short);
  rows.forEach((dx, r) => {
    const isBare = r >= rows.length - 2 || r >= sleeveRows;
    const c = isBare ? skin : sleeve;
    p.set(x + dx, y + r, c[isBare ? 1 : 0]).set(x + dx + 1, y + r, c[isBare ? 0 : 1]);
  });
  return p;
}

// Tạo bước đi dọc 4 khung (col 1 và col 3) cho <tên>.png giống nguoi.js / ba_to / chu_kha:
// Nhấc 1 bên chân lên 1 px, thân trên nhấc nhẹ 1 px, chân trụ giữ chạm đáy y=31.
function makeVerticalStep4(still, hipY, liftRight) {
  const out = new P(FW, FH);
  // Nửa trên (từ 0 tới hipY) dịch lên 1 px
  for (let y = 1; y <= hipY; y++) {
    for (let x = 0; x < FW; x++) {
      const c = still.get(x, y);
      if (c) out.set(x, y - 1, c);
    }
  }
  // Nửa dưới (từ hipY+1 tới 31): một bên nhấc lên 1 px, bên kia giữ nguyên
  for (let y = hipY + 1; y < FH; y++) {
    for (let x = 0; x < FW; x++) {
      const c = still.get(x, y);
      if (!c) continue;
      const lifted = liftRight ? x >= 12 : x < 12;
      out.set(x, lifted ? y - 1 : y, c);
    }
  }
  // Vá nối giữa phần thân trên và chân trụ (không hở)
  for (let x = 0; x < FW; x++) {
    const lifted = liftRight ? x >= 12 : x < 12;
    if (!lifted && still.get(x, hipY) && !out.get(x, hipY)) {
      out.set(x, hipY, still.get(x, hipY));
    }
  }
  return addOutline(out);
}

// Tạo 8 khung đi ngang (quay phải; quay trái sẽ vẽ cùng khung rồi flip, trừ lớp lệch bên xử lý riêng!).
// sideSpec:
//   headY: hàng cuối của đầu (đầu giữ nguyên 100%, chuyển động theo head bob)
//   hip: [hipX, hipY]
//   shoulder: [armX, armY]
//   short: số hàng rút chân
//   pants: [dark, light]
//   foot: [top, bottom] (hoặc da/dép)
//   sleeve: [dark, light]
//   sleeveRows: số hàng tay áo (ví dụ 2 cho cộc tay, 3 cho xắn tay, 99 cho tay dài)
//   torso: Pic 24x32 chứa riêng thân áo (không đầu, không tay, không chân; giữ trọn yếm/thắt lưng/tạp dề/tà áo!)
//   head: Pic 24x32 chứa riêng đầu (và tóc xõa/râu/nón/khăn phía trên tay)
//   behind: (optional) hàm (f, k, bob, head) vẽ lớp sau lưng (như đàn nhị)
//   frontOverlay: (optional) hàm (f, k, bob, head) vẽ lớp lệch bên phía trước (như túi trầu bên trái, khăn vắt vai phải)
function buildSideWalk8(sideSpec, isWest) {
  const {
    hip: [hipX, hipY],
    shoulder: [armX, armY],
    short = 0,
    pants,
    foot = SKIN_NEAR,
    footFar = SKIN_FAR,
    sleeve,
    sleeveRows = 99,
    torso,
    head,
    behind,
    frontOverlay,
    skirtHem,
  } = sideSpec;

  const out = [];
  for (let k = 0; k < STEPS; k++) {
    const f = new P(FW, FH);
    const bob = BOB[k % 4];
    const headBob = Math.min(bob + 1, Math.max(bob - 1, BOB[(k + 3) % 4]));
    const other = (k + 4) % STEPS;
    const rise = 1 - bob;

    // 1. Đồ sau lưng (ví dụ đàn nhị)
    if (behind) behind(f, k, bob, headBob);

    // 2. Tay xa
    lay(f, makeSideArm(k, armX + 2, armY + bob, [sleeve[0], sleeve[0]], SKIN_FAR, short, sleeveRows));

    // 3. Chân xa
    lay(f, makeSideLeg(other, hipX + 1, hipY, [pants[0], pants[0]], footFar, rise, short));

    // 4. Chân gần
    lay(f, makeSideLeg(k, hipX, hipY, pants, foot, rise, short), (x, y) => y >= hipY + bob);

    // 5. Thân áo (giữ trọn chi tiết! Đã có viền mép sẵn nên put trực tiếp, không bọc thêm viền kép)
    if (headBob < bob) {
      // Kéo cổ áo lên 1 hàng khi đầu đang ở trên
      for (let x = 0; x < FW; x++) {
        for (let y = 0; y < FH; y++) {
          if (torso.get(x, y)) {
            if (y - 1 >= 0 && !torso.get(x, y - 1)) f.set(x, y - 1 + bob, torso.get(x, y));
            break;
          }
        }
      }
    }
    f.put(shiftY(torso, bob), 0, 0);

    // 5b. Nếu mặc váy (cô Thoa) thì phủ vạt váy nhịp theo bước chân
    if (skirtHem) skirtHem(f, k, bob);

    // 6. Tay gần
    const nearArm = makeSideArm(other, armX, armY + bob, sleeve, SKIN_NEAR, short, sleeveRows);
    const inTorso = (x, y) => { const c = torso.get(x, y - bob); return c && c !== O; };
    for (let y = armY + bob + 1; y < FH; y++) {
      for (let x = 0; x < FW; x++) {
        if (!nearArm.get(x, y) && (nearArm.get(x - 1, y) || nearArm.get(x + 1, y)) && inTorso(x, y)) {
          f.set(x, y, sleeve[0]);
        }
      }
    }
    lay(f, nearArm, (x, y) => !inTorso(x, y) && y > armY + bob);

    // 7. Đồ đeo lệch bên phía trước (chỉ vẽ khi đúng bên hướng về người xem!)
    if (frontOverlay) frontOverlay(f, k, bob, headBob);

    // 8. Đầu (giữ nguyên 100%, đã có viền ngoài nên put trực tiếp, dịch theo headBob)
    f.put(shiftY(head, headBob), 0, 0);

    // 9. Vá viền ngoài 1 px khép kín (chỉ quanh điểm màu khác #2A1A12)
    const clean = addOutline(f);
    out.push(isWest ? clean.flip() : clean);
  }
  return out;
}

function shiftY(p, dy) {
  if (!dy) return p;
  const o = new P(p.w, p.h);
  for (let y = 0; y < p.h; y++) {
    const ny = y + dy;
    if (ny < 0 || ny >= p.h) continue;
    for (let x = 0; x < p.w; x++) {
      const c = p.get(x, y);
      if (c) o.set(x, ny, c);
    }
  }
  return o;
}

// Tách hình ngang thành lớp đầu và lớp thân (không gồm tay & chân đứng yên)
function splitHeadTorso(pic, neckY, hipY) {
  const head = new P(FW, FH), torso = new P(FW, FH);
  for (let y = 0; y < FH; y++) {
    for (let x = 0; x < FW; x++) {
      const c = pic.get(x, y);
      if (!c) continue;
      if (y <= neckY) head.set(x, y, c);
      else if (y < hipY) torso.set(x, y, c);
    }
  }
  return { head, torso };
}

// Đóng gói 1 nhân vật đầy đủ: <tên>.png (96×128) và <tên>.di.png (192×128)
function assemblePerson(name, cfg) {
  const { south, north, west, east, hipY, walkDocBuild, sideWestSpec, sideEastSpec, postDoc } = cfg;

  // 1. Dựng tờ đứng & bước 4 khung (96 × 128)
  const sheet4 = new P(FW * 4, FH * 4);
  const sStep1 = makeVerticalStep4(south, hipY, false);
  const sStep2 = makeVerticalStep4(south, hipY, true);
  const nStep1 = makeVerticalStep4(north, hipY, false);
  const nStep2 = makeVerticalStep4(north, hipY, true);

  // Dáng đi ngang 8 khung trước để trích 2 khung sải chân đẹp nhất (pha 0 và pha 4) làm cột 1 và 3 của sheet4!
  const walkW8 = buildSideWalk8(sideWestSpec, true);
  const walkE8 = buildSideWalk8(sideEastSpec, false);

  // Hàng 0: xuống
  [south, sStep1, south, sStep2].forEach((f, c) => sheet4.put(f, c * FW, 0 * FH));
  // Hàng 1: lên
  [north, nStep1, north, nStep2].forEach((f, c) => sheet4.put(f, c * FW, 1 * FH));
  // Hàng 2: trái
  [west, walkW8[0], west, walkW8[4]].forEach((f, c) => sheet4.put(f, c * FW, 2 * FH));
  // Hàng 3: phải
  [east, walkE8[0], east, walkE8[4]].forEach((f, c) => sheet4.put(f, c * FW, 3 * FH));

  // 2. Dựng tờ đi 8 khung (192 × 128)
  const sheet8 = new P(FW * STEPS, FH * 4);
  let walkS8 = upright([south, sStep1, south, sStep2], walkDocBuild, false);
  let walkN8 = upright([north, nStep1, north, nStep2], walkDocBuild, true);
  if (postDoc) {
    walkS8 = walkS8.map((f, k) => addOutline(postDoc(f, k, false)));
    walkN8 = walkN8.map((f, k) => addOutline(postDoc(f, k, true)));
  }

  walkS8.forEach((f, k) => sheet8.put(f, k * FW, 0 * FH));
  walkN8.forEach((f, k) => sheet8.put(f, k * FW, 1 * FH));
  walkW8.forEach((f, k) => sheet8.put(f, k * FW, 2 * FH));
  walkE8.forEach((f, k) => sheet8.put(f, k * FW, 3 * FH));

  // Kiểm tra nghiêm ngặt cả 2 tờ
  checkPic(name + '.png', sheet4, 4, 4);
  checkPic(name + '.di.png', sheet8, 8, 4);

  // Kiểm tra mọi màu của .di.png đều có trong .png (yêu cầu của soat_dang_di.js)
  const known = new Set([...sheet4.colors().keys()]);
  for (const c of sheet8.colors().keys()) {
    if (!known.has(c)) throw new Error(`${name}.di.png có màu ${c} chưa có trong ${name}.png`);
  }

  fs.mkdirSync(ART, { recursive: true });
  sheet4.save(path.join(ART, name + '.png'));
  sheet8.save(path.join(ART, name + '.di.png'));
  console.log(`Đã ghi game/art/${name}.png và ${name}.di.png`);
  return { sheet4, sheet8 };
}

// ============================================================================
// NGƯỜI 1: BÀ XUYẾN (ba_xuyen)
// Hàng xén, ngoài năm mươi:
// - Khăn vấn nhung đen #2C222F (bóng mượt #46424A), tóc muối tiêu thái dương #6A6670 (+ #AFABAC)
// - Áo tứ thân nâu non #885733, bậc sáng #AB7746, bậc tối #673E26
// - Yếm trắng ngà #F9ECC4 (bóng #EED79F)
// - Thắt lưng hoa lý #9CCB4B (bóng #69A43A)
// - Túi trầu đỏ #A7472B (sáng #C55F37, tối #813322) bên hông trái
//   (Xuống: phải màn hình; Lên: trái màn hình; Trái: lộ rõ; Phải: khuất)
// ============================================================================
function buildBaXuyen() {
  const C = {
    k: '#2C222F', // khăn vấn nhung đen / quần đen
    K: '#46424A', // ánh nhung đen trên khăn vấn / nếp quần
    g: '#6A6670', // tóc muối tiêu thái dương
    G: '#AFABAC', // sợi bạc nhẹ trên thái dương
    s: '#FFD3A6', // da sáng
    m: '#EBAC7C', // da vừa
    d: '#C67C52', // da tối
    z: '#8A4A30', // bóng da / viền dép
    w: '#FFFBEA', // tròng mắt
    y: '#F9ECC4', // yếm trắng ngà
    Y: '#EED79F', // bóng yếm
    L: '#AB7746', // áo tứ thân sáng
    M: '#885733', // áo tứ thân chính
    D: '#673E26', // áo tứ thân tối
    h: '#9CCB4B', // thắt lưng hoa lý sáng
    H: '#69A43A', // thắt lưng hoa lý tối
    r: '#C55F37', // túi trầu sáng
    R: '#A7472B', // túi trầu chính
    q: '#813322', // túi trầu tối
    u: '#835330', // dép gỗ
    U: '#5D3922', // đế dép tối
  };

  // Hàng 0: Quay xuống (túi trầu đỏ bên hông trái = bên PHẢI màn hình, x=15..17)
  // Khăn vấn nhung đen quấn vòng tròn trên đỉnh đầu (rộng hơn thái dương 1 px), có ngấn viền tách rõ với tóc muối tiêu.
  const south = parseFrame('ba_xuyen.south', [
    '........................', // 00
    '........................', // 01
    '........................', // 02
    '........................', // 03
    '........................', // 04
    '........########........', // 05: vành khăn vấn nhung đen vồng gọn (cao bằng nón cô Mây)
    '......##KKkkkkkk##......', // 06: ánh nhung sáng góc trên-trái
    '.....#KKkKKKKkkkkk#.....', // 07: cuộn khăn vấn phồng rộng hai bên
    '.....#Kkkkkkkkkkkk#.....', // 08
    '.....##k##kkkk##k##.....', // 09: mép gờ khăn vấn ôm trán
    '.....#Ggsmsmssmsgg#.....', // 10: tóc muối tiêu thái dương hai bên + trán
    '.....#ggssssssssgg#.....', // 11
    '.....#dms#kssk#smd#.....', // 12: mắt đặt gọn giữa mặt, tách rõ bằng da sáng
    '.....#ddmssssssmdd#.....', // 13: má mềm ngoài 50
    '......#ddmmddmmdd#......', // 14: miệng nhẹ, cằm tròn
    '.......###dddd###.......', // 15: cổ
    '.......#LM#yy#MD#.......', // 16: cổ áo tứ thân mở lộ yếm trắng ngà
    '......#LLM#yy#MMD#......', // 17: vai áo tứ thân + yếm ngà
    '.....#LLLM#YY#MMMD#.....', // 18: tay áo + ngực yếm
    '.....#LL#LMYYMD#DD#.....', // 19: vạt áo ôm yếm
    '.....#LM#hhhhhh#MD#.....', // 20: thắt lưng hoa lý #9CCB4B nổi bật
    '.....#LM#HhhHHh#MR#.....', // 21: nút thắt lưng + dây túi trầu bên phải
    '.....#dm#LhMDML#rRq#....', // 22: bàn tay + tà tứ thân + túi trầu đỏ hông trái
    '.....#dd#LMkKMD#rRq#....', // 23: hai vạt áo tứ thân tách nhẹ ở giữa lộ quần đen
    '......##LM#kk#MD#Rq#....', // 24: vạt áo tứ thân + đáy túi trầu
    '.......#DM#kK#MD###.....', // 25: mép dưới tà áo tứ thân
    '.......##kk##kk##.......', // 26: ống quần đen
    '........#Kk##kk#........', // 27
    '........#kk##kk#........', // 28
    '........#dm##md#........', // 29: cổ chân
    '.......#muU##Uum#.......', // 30: đôi dép nâu
    '.......####..####.......', // 31: chạm đáy y=31
  ], C);

  // Hàng 1: Quay lên (túi trầu đỏ bên hông trái = bên TRÁI màn hình, x=6..8)
  const north = parseFrame('ba_xuyen.north', [
    '........................', // 00
    '........................', // 01
    '........................', // 02
    '........................', // 03
    '........................', // 04
    '........########........', // 05: vòng khăn vấn nhung đen phía sau
    '......##KKkkkkkk##......', // 06
    '.....#KKkKKKKkkkkk#.....', // 07: cuộn khăn vấn tròn
    '.....#Kkkkkkkkkkkk#.....', // 08
    '.....#kK#kkkkkk#Kk#.....', // 09: đường nếp quấn khăn
    '.....#gkkkkkkkkkkg#.....', // 10: chút tóc muối tiêu sau tai
    '.....#Ggkkkkkkkkgg#.....', // 11
    '.....#dd##kKKk##dd#.....', // 12: búi tóc/đuôi khăn gọn sau gáy
    '......###kkkkkk###......', // 13
    '........#gkkkkk#........', // 14: gáy
    '........##dddd##........', // 15
    '.......#LLMMMMDD#.......', // 16: vai sau áo tứ thân
    '......#LLLMMMMDDD#......', // 17
    '.....#LL#LMMMMD#DD#.....', // 18
    '.....#LM#LMMMMD#MD#.....', // 19
    '.....#LM#hhhhhh#MD#.....', // 20: dải thắt lưng hoa lý vòng sau lưng
    '.....#RM#HhhhhH#MD#.....', // 21: dây túi trầu bên trái (hông trái của bà)
    '....#rRq#LLMMMD#md#.....', // 22: túi trầu đỏ nhô ra bên trái + tà sau tứ thân
    '....#rRq#LMMMMD#dd#.....', // 23
    '....#Rq#LM#kk#MD##......', // 24: hai tà sau tách nhẹ lộ quần đen
    '.....###DM#kK#MD#.......', // 25
    '.......##kk##kk##.......', // 26
    '........#Kk##kk#........', // 27
    '........#kk##kk#........', // 28
    '........#dm##md#........', // 29
    '.......#Uum##muU#.......', // 30
    '.......####..####.......', // 31
  ], C);

  // Đầu & thân quay PHẢI (dùng chung khung xương cho cả West (flip) và East!)
  // Khăn vấn ngả chéo về sau gáy có cuộn dày + búi đuôi gà nhỏ sau gáy, thái dương có lọn muối tiêu gọn!
  const sideEastBase = parseFrame('ba_xuyen.east_base', [
    '........................', // 00
    '........................', // 01
    '........................', // 02
    '........................', // 03
    '........................', // 04
    '........#######.........', // 05: vòng khăn vấn hơi ngả sau
    '......##KKkkkkk#........', // 06
    '.....#KKkKKKKkkk#.......', // 07
    '.....#Kkkkkkkkkk#.......', // 08: cuộn khăn vấn nhung đen
    '....#kKkkk#kkkkk#.......', // 09: đường nếp khăn vấn chéo
    '....#kkkkk#Ggsmm#.......', // 10: lọn tóc muối tiêu thái dương + trán
    '....#kkkkk#ggsss#.......', // 11: trán/mũi gọn gàng giống bà Tơ
    '.....#kkkk#gskss#.......', // 12: mắt nhìn ngang rõ ràng
    '.....##kkk#ddsmd#.......', // 13: má mềm thẳng hàng mũi
    '......#kk##ddmm#........', // 14: búi tóc gáy + cằm gọn
    '.......###dddm#.........', // 15: cổ nối liền đầu với thân
    '........#LMM#y#.........', // 16: cổ áo tứ thân lộ mép yếm trắng ngà phía trước
    '.......#LLMMMy#.........', // 17
    '.......#LLMMMY#.........', // 18
    '.......#LMMMDY#.........', // 19
    '.......#Mhhhhh#.........', // 20: thắt lưng hoa lý
    '.......#DHhhHh#.........', // 21
    '.......#LMMMMD#.........', // 22: tà áo tứ thân rủ xuống hông
    '.......#LMMMMD#.........', // 23
    '.......#DMMMDM#.........', // 24
    '........#DMMD#..........', // 25
    '........#Kkkk#..........', // 26: ống quần đen
    '.........#kkk#..........', // 27
    '.........#kkk#..........', // 28
    '.........#dmm#..........', // 29
    '........#UuUm#..........', // 30
    '........######..........', // 31
  ], C);

  // Tách đầu (y <= 15) và thân (y 16..25) cho animation đi ngang
  const { head: headE, torso: torsoE } = splitHeadTorso(sideEastBase, 15, 26);

  // Lớp cánh tay đứng yên (cho khung đứng yên East & West)
  const armStillE = from([
    '#LM#',
    '#LM#',
    '#MD#',
    '#MD#',
    '#md#',
    '.##.',
  ], C);

  // Lớp túi trầu đỏ (dùng khi quay TRÁI — vì bên hông trái hướng về người xem!)
  // Khi dựng trong không gian hướng PHẢI rồi mới flip sang TRÁI:
  // đặt túi trầu trên thân hướng PHẢI ở vị trí hông (x=9..12, y=21..24), khi flip sang TRÁI nó nằm gọn ở hông gần!
  const pouchSide = from([
    '.#H#.',
    '#rRq#',
    '#RRq#',
    '.#q#.',
    '..#..',
  ], C);

  // Dựng khung đứng yên East (không túi trầu vì đang nhìn hông PHẢI)
  const east = new P(FW, FH).put(sideEastBase, 0, 0);
  east.put(armStillE, 9, 18);
  const eastStill = addOutline(east);

  // Dựng khung đứng yên West (CÓ túi trầu đỏ nổi bật bên hông TRÁI!)
  const westPre = new P(FW, FH).put(sideEastBase, 0, 0);
  westPre.put(armStillE, 9, 18);
  westPre.put(pouchSide, 8, 21);
  const westStill = addOutline(westPre).flip();

  // Cấu hình đi ngang (East không túi trầu; West có túi trầu đè lên bên hông gần!)
  const commonSide = {
    hip: [11, 24],
    shoulder: [10, 18],
    short: 0,
    pants: ['#2C222F', '#46424A'],
    foot: ['#EBAC7C', '#835330'],
    footFar: ['#C67C52', '#5D3922'],
    sleeve: ['#673E26', '#AB7746'],
    sleeveRows: 99,
    torso: torsoE,
    head: headE,
  };

  return assemblePerson('ba_xuyen', {
    south,
    north,
    west: westStill,
    east: eastStill,
    hipY: 25,
    walkDocBuild: {
      neck: 15,
      hip: [11, 26],
      shoulder: [10, 18],
      short: 0,
      above: ['#A7472B', '#C55F37', '#813322'], // giữ túi trầu không bị tay che mất khi đi dọc!
      shirt: ['#673E26', '#885733'],
    },
    sideEastSpec: commonSide,
    sideWestSpec: {
      ...commonSide,
      frontOverlay: (f, k, bob) => {
        // Túi trầu lắc nhẹ cùng nhịp thân bên hông trái (trong hệ tọa độ trước khi flip)
        f.put(pouchSide, 8, 21 + bob);
      },
    },
  });
}

// ============================================================================
// NGƯỜI 2: ÔNG BỄ (ong_be)
// Thợ rèn, vai rộng hơn người khác 2 px (tổng 16 px, x=4..19):
// - Khăn buộc trán đỏ #B9373A (sáng #C55F37, tối #813322), có nút buộc sau gáy
// - Tóc và râu quai nón #2C222F (ánh tối #46424A)
// - Áo chàm cộc tay #3F5A8C bậc tối #2D4480
// - Tay trần to (2 px cơ bắp, da rám nắng #FFD3A6 #EBAC7C #C67C52 #8A4A30)
// - Tạp dề da #835330 bậc sáng #AB733F bậc tối #5D3922 (dây đeo vai & thắt sau lưng)
// ============================================================================
function buildOngBe() {
  const C = {
    k: '#2C222F', // tóc, râu quai nón, quần đen
    K: '#46424A', // ánh sáng trên tóc & quần
    r: '#B9373A', // khăn buộc trán đỏ chính
    R: '#813322', // bóng khăn đỏ
    q: '#C55F37', // gờ sáng khăn đỏ
    s: '#FFD3A6', // da sáng
    m: '#EBAC7C', // da vừa
    d: '#C67C52', // da tối / cơ tay
    z: '#8A4A30', // bóng sâu / cổ chân
    c: '#3F5A8C', // áo chàm cộc tay chính
    C: '#2D4480', // áo chàm bậc tối
    a: '#835330', // tạp dề da chính
    A: '#AB733F', // tạp dề da sáng
    b: '#5D3922', // tạp dề da tối / dây da / dép
    B: '#3A2217', // nếp sâu tạp dề / đế dép
  };

  // Hàng 0: Quay xuống — vai rộng 16 px (x=4..19), tay trần to 2 px (x=5..6 và x=17..18)
  const south = parseFrame('ong_be.south', [
    '........................', // 00
    '........................', // 01
    '........................', // 02
    '........................', // 03
    '........................', // 04
    '........................', // 05
    '........########........', // 06: đỉnh tóc ngắn cứng cáp
    '.......#KKkkkkkk#.......', // 07
    '......#qrrrrrrrrr#......', // 08: khăn buộc trán đỏ nổi bật
    '......#RRRRRRRRRR#......', // 09: mép dưới khăn đỏ
    '......#kksmmmmskk#......', // 10: trán + tóc mai nối râu quai nón
    '......#k#smssms#k#......', // 11: lông mày rậm
    '......#kskssssksk#......', // 12: mắt nhìn thẳng rõ ràng, tách biệt khỏi râu mai
    '......#kdmssssmdk#......', // 13: râu quai nón chạy dọc hai má
    '......#kk#mddm#kk#......', // 14: râu quai nón nối cằm, miệng cương nghị
    '.......##kkkkkk##.......', // 15: hàm râu quai nón vuông khỏe
    '.....####c#dd#C####.....', // 16: vai rộng (+2 px!) áo chàm + cổ rắn chắc
    '....#ccc#caAAac#CCC#....', // 17: vai áo chàm cộc tay + dây/yếm tạp dề da
    '....#ccC#cAaaac#CCC#....', // 18: ống tay cộc chàm + yếm tạp dề da
    '....#CCC#cAaaab#CCC#....', // 19: mép tay áo cộc
    '....#sm##bAaaab##md#....', // 20: bắp tay trần to lộ ra dưới tay áo cộc!
    '....#sm#b#BBBB#b#md#....', // 21: dây thắt ngang tạp dề da
    '....#md#b#Aaaab#b#d#....', // 22: cẳng tay trần + vạt tạp dề da
    '....#md##Aaaaab##md#....', // 23: cẳng tay trần to + tạp dề da
    '....#dd##Aaaaab##dd#....', // 24: bàn tay + tạp dề da phủ đùi
    '.....###bAbbbbb####.....', // 25: gấu tạp dề da
    '.......#KKk##kkk#.......', // 26: ống quần sẫm
    '.......#kkk##kkk#.......', // 27
    '.......#kkk##kkk#.......', // 28
    '.......#dmm##mmd#.......', // 29: cổ chân vững
    '......#bBBb##bBBb#......', // 30: đôi dép da nâu chắc
    '......#####..#####......', // 31: chạm đáy y=31
  ], C);

  // Hàng 1: Quay lên — thấy nút buộc khăn đỏ có hai dải đuôi sau gáy + lưng áo chàm rộng + dây tạp dề thắt ngang eo
  const north = parseFrame('ong_be.north', [
    '........................', // 00
    '........................', // 01
    '........................', // 02
    '........................', // 03
    '........................', // 04
    '........................', // 05
    '........########........', // 06
    '.......#KKkkkkkk#.......', // 07
    '......#qrrrrrrrrr#......', // 08: khăn đỏ vòng sau đầu
    '......#RRR#rr#RRR#......', // 09: nút thắt khăn đỏ ở giữa gáy
    '......#kkk#rR#kkk#......', // 10: đuôi khăn đỏ rủ xuống gáy
    '......#kkk#RR#kkk#......', // 11
    '......#kkk#R##kkk#......', // 12
    '......#kkkkkkkkkk#......', // 13
    '.......##kkkkkk##.......', // 14
    '........##dddd##........', // 15: gáy chắc
    '.....####cbbbbC####.....', // 16: dây tạp dề vòng cổ + vai áo chàm rộng
    '....#ccc#cccccc#CCC#....', // 17: lưng áo chàm rộng (+2 px)
    '....#ccC#cccccc#CCC#....', // 18
    '....#CCC#cccccC#CCC#....', // 19: mép tay áo cộc
    '....#sm##cccccC##md#....', // 20: bắp tay trần to
    '....#sm##bAAAab##md#....', // 21: dây tạp dề da buộc ngang lưng
    '....#md##bBBBBb##md#....', // 22
    '....#md##cccccC##md#....', // 23: vạt sau áo chàm
    '....#dd##CCCCCc##dd#....', // 24
    '.....####kkkkkk####.....', // 25: lưng quần
    '.......#KKk##kkk#.......', // 26
    '.......#kkk##kkk#.......', // 27
    '.......#kkk##kkk#.......', // 28
    '.......#dmm##mmd#.......', // 29
    '......#bBBb##bBBb#......', // 30
    '......#####..#####......', // 31
  ], C);

  // Quay PHẢI (đối xứng 2 bên, không có đồ đeo lệch, râu quai nón + nút khăn đỏ sau gáy + tạp dề da phía trước!)
  const sideEastBase = parseFrame('ong_be.east_base', [
    '........................', // 00
    '........................', // 01
    '........................', // 02
    '........................', // 03
    '........................', // 04
    '........................', // 05
    '........#######.........', // 06
    '.......#KKkkkkk#........', // 07
    '......#qrrrrrrrr#.......', // 08: khăn đỏ buộc trán
    '.....#rRRRRRRRRR#.......', // 09: nút buộc khăn đỏ ló phía sau gáy!
    '....#rR#kkkksmms#.......', // 10: đuôi khăn đỏ bay nhẹ sau gáy!
    '....#R##kkks#sss#.......', // 11: lông mày rậm nhìn ngang
    '.....###kkksskss#.......', // 12: mắt nhìn ngang rõ ràng!
    '......#kkkkdmsss#.......', // 13: râu quai nón ôm quai hàm!
    '......#kkkkkkmms#.......', // 14
    '.......##kkkkkk#........', // 15: hàm râu quai nón
    '.......#cccC#b#.........', // 16: cổ áo chàm + dây tạp dề
    '......#cccccbA#.........', // 17: ngực vạm vỡ + mặt trước tạp dề da
    '......#cccccbA#.........', // 18
    '......#cccccbA#.........', // 19
    '......#cccCcbA#.........', // 20
    '......#bbbbbbA#.........', // 21: dây lưng tạp dề da vòng ngang hông
    '......#CCC#aaA#.........', // 22: vạt tạp dề da phía trước đùi
    '......#CCC#aaA#.........', // 23
    '.......#C#baaA#.........', // 24
    '........##bbbb#.........', // 25: gấu tạp dề da
    '........#Kkkk#..........', // 26: quần đen
    '.........#kkk#..........', // 27
    '.........#kkk#..........', // 28
    '.........#dmm#..........', // 29
    '........#bBBb#..........', // 30
    '........######..........', // 31
  ], C);

  const { head: headE, torso: torsoE } = splitHeadTorso(sideEastBase, 15, 26);

  // Cánh tay đứng yên quay phải: cộc tay áo chàm 2 hàng trên, tay trần to 4 hàng dưới!
  const armStillE = from([
    '#cc#',
    '#cC#',
    '#sm#',
    '#sm#',
    '#md#',
    '#dd#',
    '.##.',
  ], C);

  const east = addOutline(new P(FW, FH).put(sideEastBase, 0, 0).put(armStillE, 8, 17));
  const west = east.flip();

  const sideSpec = {
    hip: [11, 24],
    shoulder: [9, 17],
    short: 0,
    pants: ['#2C222F', '#46424A'],
    foot: ['#EBAC7C', '#5D3922'],
    footFar: ['#C67C52', '#3A2217'],
    sleeve: ['#2D4480', '#3F5A8C'],
    sleeveRows: 2, // CỘC TAY! Chỉ 2 hàng trên là áo chàm, từ hàng thứ 3 trở xuống là tay trần to!
    torso: torsoE,
    head: headE,
  };

  return assemblePerson('ong_be', {
    south,
    north,
    west,
    east,
    hipY: 25,
    walkDocBuild: {
      neck: 15,
      hip: [11, 26],
      shoulder: [9, 17],
      short: 0,
      above: [],
      shirt: ['#2D4480', '#3F5A8C'],
    },
    sideEastSpec: sideSpec,
    sideWestSpec: sideSpec,
    // Giữ tay trần to (cộc tay) trên các khung đi dọc (xuống & lên):
    // từ y >= 20 + bob ở hai cột cánh tay ngoài (x<=6 hoặc x>=17), đổi màu áo chàm thành da cơ bắp!
    postDoc: (f, k) => {
      const bob = BOB[k % 4];
      const cutY = 20 + bob;
      for (let y = cutY; y <= 26; y++) {
        for (let x = 3; x <= 7; x++) {
          const c = f.get(x, y);
          if (c === '#3F5A8C') f.set(x, y, x <= 5 ? '#FFD3A6' : '#EBAC7C');
          else if (c === '#2D4480') f.set(x, y, '#C67C52');
        }
        for (let x = 16; x <= 20; x++) {
          const c = f.get(x, y);
          if (c === '#3F5A8C') f.set(x, y, '#EBAC7C');
          else if (c === '#2D4480') f.set(x, y, '#C67C52');
        }
      }
      return f;
    },
  });
}

// ============================================================================
// NGƯỜI 3: CÔ THOA (co_thoa)
// Thợ may, trẻ, dáng thanh mảnh:
// - Tóc đen bỏ đuôi gà #2C222F (ánh #46424A), đuôi gà nhô rõ sau gáy & buộc dây nghệ
// - Yếm nghệ #CC8D38 (sáng #EFC768) lộ ở cổ áo
// - Áo cánh xanh lá non #69A43A bậc sáng #9CCB4B bậc tối #437F2F
// - Thước vải vàng nhạt #FBE49C (vạch chia #B47F33) vắt cổ rủ hai dải trước ngực
// - Váy đen nâu #47291B (sáng #673E26, tối #2E1A14) dáng xòe nhẹ
// ============================================================================
function buildCoThoa() {
  const C = {
    k: '#2C222F', // tóc đen bỏ đuôi gà
    K: '#46424A', // ánh sáng trên tóc đen
    s: '#FFD3A6', // da sáng
    m: '#EBAC7C', // da vừa
    d: '#C67C52', // da tối
    z: '#8A4A30', // bóng cổ chân / dép
    e: '#CC8D38', // yếm nghệ & nơ buộc đuôi gà
    E: '#EFC768', // sáng trên yếm nghệ
    g: '#69A43A', // áo cánh xanh lá non chính
    G: '#9CCB4B', // áo cánh xanh lá non bậc sáng
    f: '#437F2F', // áo cánh xanh lá non bậc tối
    t: '#FBE49C', // thước vải vàng nhạt vắt cổ
    T: '#B47F33', // vạch chia tấc phân trên thước vải
    v: '#47291B', // váy đen nâu chính
    V: '#673E26', // nếp sáng trên váy đen nâu
    w: '#2E1A14', // nếp tối sâu trên váy đen nâu
    u: '#835330', // dép nâu
    U: '#5D3922', // đế dép
  };

  // Hàng 0: Quay xuống — tóc rẽ gọn, mặt trẻ tươi, yếm nghệ ở cổ, thước vải vàng có vạch vắt cổ, áo cánh xanh lá non, váy xòe đen nâu
  const south = parseFrame('co_thoa.south', [
    '........................', // 00
    '........................', // 01
    '........................', // 02
    '........................', // 03
    '........................', // 04
    '........................', // 05
    '.........######.........', // 06: đỉnh tóc đen mượt
    '.......##KKkkkk##.......', // 07
    '......#KKkKKKKkkk#......', // 08
    '......#kkksmmskkk#......', // 09: mái tóc rẽ giữa thanh tú
    '......#kksssssskk#......', // 10
    '......#k#ssssss#k#......', // 11
    '......#dm#kssk#md#......', // 12: mắt trong sáng (x=10, x=13)
    '......#ddmssssmdd#......', // 13: má trẻ mềm mại
    '.......#ddmddmdd#.......', // 14: cằm nhỏ
    '........##dddd##........', // 15: cổ thon
    '.......#GgtEEtgf#.......', // 16: cổ áo xanh lá non + thước vải vàng vắt cổ + yếm nghệ!
    '......#GGgtetegff#......', // 17: vai thon (12 px) + hai dải thước vải + yếm nghệ
    '......#GG#tggT#ff#......', // 18: vạch chia thước vải (t/T) nổi bật trên áo xanh
    '......#Gg#TggT#gf#......', // 19
    '......#Gg#tggt#gf#......', // 20: hai dải thước vải rủ xuống ngang eo
    '......#gf#TggT#ff#......', // 21
    '......#md#fggf#dm#......', // 22: cổ tay + gấu áo cánh xanh lá non
    '......#dd#Vvvv#dd#......', // 23: cạp váy đen nâu bắt đầu xòe
    '.......##VVvvvw##.......', // 24: thân váy xòe chữ A
    '......#VVvvvvvvw#.......', // 25
    '......#Vvvvwvvvw#.......', // 26: nếp váy rủ
    '......#Vvvvwvvvw#.......', // 27
    '......#wvvwwwvww#.......', // 28: gấu váy đen nâu
    '.......##dm##md##.......', // 29: bàn chân nhỏ ló dưới gấu váy
    '.......#muU##Uum#.......', // 30: đôi dép nâu nhỏ
    '.......####..####.......', // 31: chạm đáy y=31
  ], C);

  // Hàng 1: Quay lên — tóc đen bỏ đuôi gà dài rủ sau lưng buộc dây nghệ, vòng thước vải sau cổ, váy xòe
  const north = parseFrame('co_thoa.north', [
    '........................', // 00
    '........................', // 01
    '........................', // 02
    '........................', // 03
    '........................', // 04
    '........................', // 05
    '.........######.........', // 06
    '.......##KKkkkk##.......', // 07
    '......#KKkKKKKkkk#......', // 08
    '......#kkkkkkkkkk#......', // 09
    '......#kkkkkkkkkk#......', // 10
    '......#kkkkkkkkkk#......', // 11
    '......#d##kKKk##d#......', // 12: tóc gom gọn sau gáy thành đuôi gà
    '.......##k#ee#k##.......', // 13: dải buộc tóc màu nghệ!
    '........##kKKk##........', // 14: gốc đuôi gà
    '........#kKkkk#.........', // 15: đuôi gà thả dài qua cổ (vòng thước vải ló hai bên cổ!)
    '.......#Gt#kk#tg#.......', // 16: thước vải vòng sau gáy hai bên đuôi gà
    '......#GGg#kk#gff#......', // 17: vai áo xanh lá non + đuôi gà rủ giữa lưng
    '......#GG#kKKk#ff#......', // 18: đuôi gà vểnh mềm giữa lưng!
    '......#Gg#kkkk#gf#......', // 19
    '......#Gg##kk##gf#......', // 20: chóp đuôi gà!
    '......#gf#gggg#ff#......', // 21: lưng áo cánh xanh lá non
    '......#md#fggf#dm#......', // 22
    '......#dd#Vvvv#dd#......', // 23: váy đen nâu xòe dần xuống dưới
    '.......##VVvvvw##.......', // 24
    '......#VVvvvvvvw#.......', // 25
    '......#Vvvvwvvvw#.......', // 26
    '......#Vvvvwvvvw#.......', // 27
    '......#wvvwwwvww#.......', // 28
    '.......##dm##md##.......', // 29
    '.......#Uum##muU#.......', // 30
    '.......####..####.......', // 31
  ], C);

  // Quay PHẢI — Bóng dáng cực kỳ nhận diện: đuôi gà đen vểnh cong sau đầu + thước vải vàng rủ trước ngực + váy đen nâu xòe!
  const sideEastBase = parseFrame('co_thoa.east_base', [
    '........................', // 00
    '........................', // 01
    '........................', // 02
    '........................', // 03
    '........................', // 04
    '........................', // 05
    '.........######.........', // 06: đỉnh đầu gọn
    '.......##KKkkkk#........', // 07
    '......#KKkKKKKkk#.......', // 08
    '......#kkkkksmms#.......', // 09: mái tóc + trán
    '.....#kkkkkkssss#.......', // 10
    '....##kkkk#sksss#.......', // 11: bắt đầu đuôi gà sau gáy
    '...#ek#kkk#sksms#.......', // 12: nơ nghệ buộc đuôi gà + mắt nhìn ngang rõ ràng!
    '..#kKk#kkk#dsmms#.......', // 13: đuôi gà cong mềm rủ sau gáy (nhô rõ khỏi bóng dáng!)
    '.#kKkk##kk##dmm#........', // 14
    '.#kkk#..###ddd#.........', // 15: chóp đuôi gà tách nhẹ tạo bóng dáng siêu đặc trưng!
    '..###....#GgtE#.........', // 16: cổ áo xanh + thước vải vàng + mép yếm nghệ
    '........#GGgtE#.........', // 17
    '.......#GGGgtT#.........', // 18: ngực áo cánh xanh lá non + thước vải vàng vạch chia
    '.......#GGggtt#.........', // 19
    '.......#GGggfT#.........', // 20
    '.......#Gggff#..........', // 21
    '.......#fggff#..........', // 22: gấu áo cánh
    '.......#VVvvv#..........', // 23: cạp váy đen nâu
    '......#VVvvvvw#.........', // 24: váy xòe chữ A
    '......#VVvvvvvw#........', // 25
    '......#Vvvvvvvw#........', // 26
    '......#Vvvwwvvw#........', // 27
    '.......#wwwwww#.........', // 28: gấu váy
    '.........#dmm#..........', // 29: cổ chân
    '........#UuUm#..........', // 30: dép nhỏ
    '........######..........', // 31
  ], C);

  // Tách đầu (gồm cả chóp đuôi gà ở y=11..16 bên trái x<=6!) và thân (y=16..24, giữ váy xòe phần trên)
  const headE = new P(FW, FH), torsoE = new P(FW, FH);
  for (let y = 0; y < FH; y++) {
    for (let x = 0; x < FW; x++) {
      const c = sideEastBase.get(x, y);
      if (!c) continue;
      if (y <= 15 || (y === 16 && x <= 5)) headE.set(x, y, c);
      else if (y <= 24) torsoE.set(x, y, c);
    }
  }

  // Tay đứng yên quay phải (áo cánh xanh lá non)
  const armStillE = from([
    '#Gg#',
    '#Gg#',
    '#gf#',
    '#gf#',
    '#md#',
    '.##.',
  ], C);

  const east = addOutline(new P(FW, FH).put(sideEastBase, 0, 0).put(armStillE, 9, 17));
  const west = east.flip();

  // Lớp vạt váy xòe động theo bước chân khi đi ngang (che phần trên hai chân đang sải, để lộ ống chân/dép bước ra dưới gấu váy!)
  const skirtSway = (f, k, bob) => {
    const stride = [1, 0, 0, 0, 1, 0, 0, 0][k]; // khi chân sải hết cỡ thì gấu váy hơi rộng ra 1 px
    const y0 = 24 + bob;
    const rows = [
      [7, 13],
      [7 - stride, 14 + stride],
      [6 - stride, 14 + stride],
      [6 - stride, 14 + stride],
    ];
    rows.forEach(([x0, x1], idx) => {
      const y = y0 + idx;
      if (y >= 29) return;
      for (let x = x0; x <= x1; x++) {
        const col = idx === 3 ? '#2E1A14' : (x <= x0 + 1 ? '#673E26' : (x >= x1 - 1 ? '#2E1A14' : '#47291B'));
        f.set(x, y, col);
      }
      f.set(x0 - 1, y, O);
      f.set(x1 + 1, y, O);
    });
  };

  const sideSpec = {
    hip: [11, 24],
    shoulder: [10, 17],
    short: 0,
    pants: ['#2E1A14', '#47291B'],
    foot: ['#EBAC7C', '#835330'],
    footFar: ['#C67C52', '#5D3922'],
    sleeve: ['#437F2F', '#9CCB4B'],
    sleeveRows: 99,
    torso: torsoE,
    head: headE,
    skirtHem: skirtSway,
  };

  return assemblePerson('co_thoa', {
    south,
    north,
    west,
    east,
    hipY: 26,
    walkDocBuild: {
      neck: 15,
      hip: [11, 26],
      shoulder: [10, 17],
      short: 0,
      above: ['#FBE49C', '#B47F33'], // giữ thước vải vàng không bị che khi đi dọc
      shirt: ['#437F2F', '#69A43A'],
    },
    sideEastSpec: sideSpec,
    sideWestSpec: sideSpec,
    // Giữ dáng váy xòe liền mạch ở đi dọc (y=24..27), vẫn để hai bàn chân bước rõ bên dưới gấu váy!
    postDoc: (f, k) => {
      const bob = BOB[k % 4];
      const y0 = 24 + Math.min(0, bob);
      for (let y = y0; y <= y0 + 3; y++) {
        const w0 = y === y0 ? 8 : 7, w1 = y === y0 ? 15 : 16;
        for (let x = w0; x <= w1; x++) {
          const cur = f.get(x, y);
          if (cur === '#FFD3A6' || cur === '#EBAC7C' || cur === '#C67C52' || cur === '#835330' || cur === '#5D3922') continue;
          const col = y === y0 + 3 ? '#2E1A14' : (x <= w0 + 1 ? '#673E26' : (x === 11 || x >= w1 - 1 ? '#2E1A14' : '#47291B'));
          f.set(x, y, col);
        }
        f.set(w0 - 1, y, O);
        f.set(w1 + 1, y, O);
      }
      return f;
    },
  });
}

// ============================================================================
// NGƯỜI 4: BÀ RIÊU (ba_rieu)
// Hàng quà (bún riêu), người tròn phúc hậu, thấp hơn chút (short: 1 như bà Tơ):
// - Khăn mỏ quạ #2C222F (ánh nếp #46424A): mũi mỏ quạ nhọn giữa trán, hai cánh khăn xòe ôm má buộc dưới cằm
// - Má hồng #DE9A72 trên gương mặt tròn vui vẻ
// - Áo nâu #6B4336 xắn tay bậc sáng #885733 (bóng #47291B), lộ cẳng tay tròn
// - Khăn trắng #FFFBEA (nếp #F1E9CB, #D9CDAB) vắt vai PHẢI:
//   (Xuống: vai TRÁI màn hình; Lên: vai PHẢI màn hình; Trái: khuất; Phải: lộ rõ!)
// ============================================================================
function buildBaRieu() {
  const C = {
    k: '#2C222F', // khăn mỏ quạ đen / quần đen
    K: '#46424A', // ánh sáng trên nếp khăn mỏ quạ / quần
    s: '#FFD3A6', // da sáng
    m: '#EBAC7C', // da vừa
    d: '#C67C52', // da tối
    z: '#8A4A30', // bóng sâu / cổ chân
    p: '#DE9A72', // má hồng phúc hậu
    n: '#6B4336', // áo nâu chính
    N: '#885733', // áo nâu bậc sáng / nếp xắn tay
    D: '#47291B', // áo nâu bậc tối
    w: '#FFFBEA', // khăn trắng vắt vai phải
    W: '#F1E9CB', // nếp bóng nhẹ khăn trắng
    v: '#D9CDAB', // bóng sâu mép khăn trắng
    u: '#835330', // dép nâu
    U: '#5D3922', // đế dép
  };

  // Hàng 0: Quay xuống — khăn mỏ quạ mũi nhọn giữa trán + cánh khăn xòe ôm má, má hồng #DE9A72,
  // người tròn, áo nâu xắn tay, khăn trắng vắt vai PHẢI (bên TRÁI màn hình, x=6..9!)
  const south = parseFrame('ba_rieu.south', [
    '........................', // 00
    '........................', // 01
    '........................', // 02
    '........................', // 03
    '........................', // 04
    '........................', // 05
    '..........####..........', // 06: đỉnh nhọn dịu của khăn mỏ quạ!
    '........##KKkk##........', // 07
    '.......#KKkKKkkk#.......', // 08: mái khăn mỏ quạ mở rộng dần xuống má
    '......#KkkkkkkkKk#......', // 09
    '.....#Kkksm##mskk#......', // 10: MŨI MỎ QUẠ nhọn giữa trán (##) + hai bên trán tròn!
    '.....#kksssssssskk#.....', // 11
    '....#Kkk#skssks#kk#.....', // 12: cánh khăn mỏ quạ phồng rộng nhất ở ngang má + mắt cười rõ ràng
    '....#kkk#pssssp#kkk#....', // 13: MÁ HỒNG (#DE9A72) hai bên má tròn!
    '.....#kk#mmddmm#kk#.....', // 14: miệng tươi
    '......###k#dd#k###......', // 15: nút khăn mỏ quạ buộc dưới cằm
    '.......#wwNnnND#........', // 16: cổ áo nâu + khăn trắng bắt đầu vắt vai phải (trái màn hình)
    '.....##wwwNnnnND##......', // 17: vai tròn + khăn trắng vắt vai phải!
    '....#NN#wW#nnnnn#ND#....', // 18: khăn trắng rủ xuống ngực trái màn hình + áo nâu
    '....#NN#wW#Nnnnn#nD#....', // 19: nếp xắn tay áo nâu sáng (N)
    '....#sm#wW#Nnnnn#md#....', // 20: tay áo đã xắn, lộ cẳng tay tròn!
    '....#sm#Wv#Nnnnn#md#....', // 21: thân tròn đẫy đà (rộng x=6..17), khăn trắng rủ tới eo
    '....#md##v#nnnnD#md#....', // 22: mép dưới khăn trắng
    '....#dd#NnnnnnnD#dd#....', // 23: bụng tròn phúc hậu
    '.....##NnnnnnnnnD##.....', // 24: gấu áo nâu tròn
    '......#DDnnnnnnDD#......', // 25
    '.......#KKkk#kkk#.......', // 26: ống quần đen thấp (short: 1)
    '.......#kkkk#kkk#.......', // 27
    '........#kk##kk#........', // 28
    '........#dm##md#........', // 29: cổ chân
    '.......#muU##Uum#.......', // 30: dép nâu
    '.......####..####.......', // 31: chạm đáy y=31
  ], C);

  // Hàng 1: Quay lên — khăn mỏ quạ tam giác rủ sau gáy, khăn trắng vắt vai PHẢI (bên PHẢI màn hình, x=14..17!)
  const north = parseFrame('ba_rieu.north', [
    '........................', // 00
    '........................', // 01
    '........................', // 02
    '........................', // 03
    '........................', // 04
    '........................', // 05
    '..........####..........', // 06: đỉnh khăn mỏ quạ
    '........##KKkk##........', // 07
    '.......#KKkKKkkk#.......', // 08
    '......#Kkkkkkkkkk#......', // 09
    '.....#Kkkkkkkkkkk#......', // 10
    '.....#kkkkkkkkkkkk#.....', // 11
    '....#Kkkkkkkkkkkkk#.....', // 12: cánh khăn mỏ quạ rộng nhất ngang tai
    '....#kkk#kKKKKk#kkk#....', // 13: nếp tam giác khăn rủ sau gáy
    '.....#kk#kkkkkk#kk#.....', // 14
    '......###kkKKkk###......', // 15: chóp tam giác khăn phủ gáy
    '.......#NN#kk#ww#.......', // 16: khăn trắng vắt vai phải (phải màn hình!)
    '.....##NNNnnnnwww##.....', // 17: vai tròn + khăn trắng vắt sau vai phải
    '....#NN#Nnnnnn#Ww#D#....', // 18: khăn trắng rủ sau lưng phải
    '....#NN#Nnnnnn#Ww#D#....', // 19: nếp xắn tay áo nâu
    '....#sm#Nnnnnn#Ww#d#....', // 20: lộ cẳng tay
    '....#sm#Nnnnnn#vW#d#....', // 21: lưng tròn phúc hậu
    '....#md#nnnnnn#v##d#....', // 22: đuôi khăn trắng
    '....#dd#NnnnnnnD#dd#....', // 23
    '.....##NnnnnnnnnD##.....', // 24
    '......#DDnnnnnnDD#......', // 25
    '.......#KKkk#kkk#.......', // 26
    '.......#kkkk#kkk#.......', // 27
    '........#kk##kk#........', // 28
    '........#dm##md#........', // 29
    '.......#Uum##muU#.......', // 30
    '.......####..####.......', // 31
  ], C);

  // Quay PHẢI (đầu khăn mỏ quạ có mũi nhọn nhô ra trên trán + má hồng + thân tròn đẫy đà!)
  const sideEastBase = parseFrame('ba_rieu.east_base', [
    '........................', // 00
    '........................', // 01
    '........................', // 02
    '........................', // 03
    '........................', // 04
    '........................', // 05
    '.........#####..........', // 06: đỉnh khăn mỏ quạ
    '.......##KKkkk#.........', // 07
    '......#KKkKKkkk##.......', // 08: mũi khăn mỏ quạ nhô nhẹ ra trước trán!
    '.....#Kkkkkkkkkkk#......', // 09
    '.....#kkkkkkkksm#.......', // 10: khăn ôm gáy và trán
    '....#Kkkkkkk#sss#.......', // 11: cánh khăn tròn phía sau
    '....#kkkkkk#skss#.......', // 12: mắt cười nhìn ngang (rõ ràng!)
    '....#kkkkkk#psss#.......', // 13: má hồng #DE9A72 tròn!
    '.....#kkkkk#smms#.......', // 14: má đầy đặn
    '......##kkkk#dd#........', // 15: nút khăn dưới cằm
    '.......#NnnnD##.........', // 16: cổ áo nâu
    '......#NNnnnnn#.........', // 17: lưng & ngực tròn
    '.....#NNnnnnnnD#........', // 18: thân tròn đầy hơn người khác ở bụng/ngực
    '.....#NNnnnnnnn#........', // 19
    '.....#Nnnnnnnnn#........', // 20
    '.....#NnnnnnnnD#........', // 21: vòng bụng tròn rõ rệt
    '.....#DnnnnnnnD#........', // 22
    '......#DnnnnnDD#........', // 23
    '......#DDnnnDD#.........', // 24
    '.......#DDDDD#..........', // 25: gấu áo nâu
    '........#Kkkk#..........', // 26: quần đen
    '.........#kkk#..........', // 27
    '.........#kk#...........', // 28
    '.........#dmm#..........', // 29
    '........#UuUm#..........', // 30
    '........######..........', // 31
  ], C);

  const { head: headE, torso: torsoE } = splitHeadTorso(sideEastBase, 15, 26);

  // Tay đứng yên quay phải: áo nâu xắn tay (3 hàng nâu + gờ xắn sáng N, 3 hàng cẳng tay trần!)
  const armStillE = from([
    '#nN#',
    '#nN#',
    '#NN#',
    '#sm#',
    '#md#',
    '.##.',
  ], C);

  // Khăn trắng #FFFBEA vắt vai PHẢI — dáng khăn gập thẳng rủ từ vai (giống khăn chú Kha), chỉ hiện ở hướng PHẢI (east)!
  const towelEast = from([
    '.###.',
    '#wWw#',
    '#wWv#',
    '#wWv#',
    '#Wvv#',
    '.###.',
  ], C);

  // West (nhìn hông TRÁI -> KHÔNG thấy khăn trắng vai phải!)
  const westPre = addOutline(new P(FW, FH).put(sideEastBase, 0, 0).put(armStillE, 8, 18));
  const west = westPre.flip();

  // East (nhìn hông PHẢI -> THẤY RÕ khăn trắng vắt vai phải!)
  const east = addOutline(new P(FW, FH).put(sideEastBase, 0, 0).put(armStillE, 8, 18).put(towelEast, 8, 16));

  const commonSide = {
    hip: [11, 25],
    shoulder: [9, 18],
    short: 1, // hơi thấp & tròn người như bà Tơ
    pants: ['#2C222F', '#46424A'],
    foot: ['#EBAC7C', '#835330'],
    footFar: ['#C67C52', '#5D3922'],
    sleeve: ['#6B4336', '#885733'],
    sleeveRows: 3, // Xắn tay áo nâu!
    torso: torsoE,
    head: headE,
  };

  return assemblePerson('ba_rieu', {
    south,
    north,
    west,
    east,
    hipY: 25,
    walkDocBuild: {
      neck: 15,
      hip: [11, 26],
      shoulder: [9, 18],
      short: 1,
      above: ['#FFFBEA', '#F1E9CB', '#D9CDAB'], // giữ khăn trắng nổi trên vai phải khi đi dọc
      shirt: ['#6B4336', '#885733'],
    },
    sideWestSpec: commonSide, // quay trái -> khuất khăn vai phải
    sideEastSpec: {
      ...commonSide,
      frontOverlay: (f, k, bob) => {
        // Khăn trắng vắt vai phải đè lên vai/tay gần khi quay phải!
        f.put(towelEast, 8, 16 + bob);
      },
    },
    // Giữ nếp xắn tay (lộ cẳng tay từ y >= 21 + bob) trên các khung đi dọc
    postDoc: (f, k) => {
      const bob = BOB[k % 4];
      const cutY = 21 + bob;
      for (let y = cutY; y <= 26; y++) {
        for (let x = 4; x <= 6; x++) {
          const c = f.get(x, y);
          if (c === '#885733') f.set(x, y, '#FFD3A6');
          else if (c === '#6B4336') f.set(x, y, '#EBAC7C');
        }
        for (let x = 17; x <= 19; x++) {
          const c = f.get(x, y);
          if (c === '#885733') f.set(x, y, '#EBAC7C');
          else if (c === '#6B4336') f.set(x, y, '#C67C52');
        }
      }
      return f;
    },
  });
}

// ============================================================================
// NGƯỜI 5: ÔNG NHỊ (ong_nhi)
// Người hát xẩm, gầy, dáng đàng hoàng, thẳng thớm (không thảm thương):
// - Nón mê #D7A346 (sáng #EFC768, cũ #B47F33, nan sẫm #875B26) rách vành (có vết mẻ rõ trên vành)
// - Râu bạc thưa #CDC9C4 (sáng #E9E5DC) thanh nhã
// - Áo the bạc màu #6A6670 bậc sáng #8D8990 bậc tối #46424A (dáng áo the dài quá hông có tà chéo)
// - Đàn nhị đeo chéo sau lưng: cần gỗ #5D3922 (tối #3A2217) có trục đàn nhô sau vai trái,
//   bầu đàn #AB733F (sáng #CF9756) ở hông phải sau lưng, dây cung #F1E9CB.
// ============================================================================
function buildOngNhi() {
  const C = {
    // Nón mê cũ rách vành (dải Mái tranh/rơm)
    a: '#EFC768', // chóp nón sáng trên-trái
    b: '#D7A346', // thân nón mê chính
    c: '#B47F33', // vòng lá nón cũ sẫm hơn
    e: '#875B26', // nan rách / bóng dưới vành nón
    // Da & tóc/râu bạc
    s: '#FFD3A6', // da sáng
    m: '#EBAC7C', // da vừa
    d: '#C67C52', // da tối
    z: '#8A4A30', // bóng cổ chân
    r: '#CDC9C4', // râu bạc thưa & tóc bạc mai
    R: '#E9E5DC', // ánh sáng trên râu bạc
    // Áo the bạc màu (dải Đá 0..2)
    g: '#6A6670', // áo the chính
    G: '#8D8990', // áo the bậc sáng
    f: '#46424A', // áo the bậc tối / bóng tà
    k: '#2C222F', // quần đen / mắt
    // Đàn nhị sau lưng (dải Gỗ)
    n: '#5D3922', // cần đàn nhị gỗ nâu đậm
    N: '#3A2217', // bóng cần đàn
    p: '#AB733F', // bầu đàn nhị chính
    P: '#CF9756', // mặt sáng bầu đàn nhị
    w: '#F1E9CB', // dây cung đàn nhị
    u: '#835330', // dép nâu (tách màu hẳn khỏi cần đàn #5D3922 để dang_di_doc không nhận nhầm!)
    U: '#673E26', // đế dép nâu tối (cũng khác #5D3922!)
  };

  // Hàng 0: Quay xuống — nón mê rách vành (vết mẻ bên phải màn hình x=18..19 & gợn sờn bên trái),
  // mặt điềm đạm râu bạc thưa, áo the bạc màu dài đàng hoàng,
  // cần đàn nhị nhô lên sau vai trái (bên PHẢI màn hình x=17..19), góc bầu đàn ló nhẹ sau hông phải (TRÁI màn hình x=5..6)!
  const south = parseFrame('ong_nhi.south', [
    '........................', // 00
    '........................', // 01
    '........................', // 02
    '........................', // 03
    '...........##...........', // 04: chóp nón mê
    '..........#ab#..........', // 05
    '........##abbc##........', // 06
    '.......#aabbbbbc#.......', // 07
    '.....##aabbbcbccc##.....', // 08: nan lá nón mê cũ
    '....#aabbbbbbbccbcc#....', // 09
    '..##aabbbbccbbbb#cc#....', // 10: vết mẻ rách vành bên phải (x=16..19) rõ nét!
    '..#eeccccccbcccce##c#...', // 11: vành nón sờn rách không đều hai bên!
    '...######ee######.##....', // 12: bóng dưới vành nón
    '.....#r#mssssm#r##n#....', // 13: tóc bạc mai + trán + ĐẦU CẦN ĐÀN NHỊ + trục đàn nhô sau vai trái!
    '.....#rm#kssk#mr#nn#....', // 14: mắt điềm đạm + cần đàn có trục (#nn#)
    '......#dmssssmd##n#.....', // 15: má gầy + cần đàn chạy chéo xuống sau vai
    '.......#d#rR#d##n#......', // 16: RÂU BẠC THƯA (#CDC9C4/#E9E5DC) + cổ áo the đứng
    '......#GGgrRggff#.......', // 17: vai áo the gọn đàng hoàng (12 px) + chóp râu bạc thưa
    '......#GG#gfgG#f#.......', // 18: vạt chéo truyền thống áo the
    '......#Gg#Gggf#f#.......', // 19
    '......#Gg#Gggg#f#.......', // 20: thân gầy thẳng thớm
    '......#gf#Gggf#f#.......', // 21
    '.....#P#md#ggf#dm#......', // 22: góc bầu đàn nhị (#AB733F/#CF9756) ló nhẹ sau hông phải + tay áo
    '.....#ppdd#Ggf#dd#......', // 23: bầu đàn nhị sau lưng + vạt áo the dài quá hông
    '......###Gggfggf#.......', // 24: tà áo the dài đàng hoàng
    '.......#Ggg#fggf#.......', // 25: xẻ tà giữa áo the
    '.......#ff#k#fff#.......', // 26: gấu áo the phủ tới đầu gối
    '........#kk##kk#........', // 27: ống quần đen
    '........#kk##kk#........', // 28
    '........#dm##md#........', // 29: cổ chân
    '.......#muU##Uum#.......', // 30: dép nâu giản dị (không trùng màu #5D3922 của cần đàn!)
    '.......####..####.......', // 31: chạm đáy y=31
  ], C);

  // Hàng 1: Quay lên — TOÀN CẢNH ĐÀN NHỊ ĐEO CHÉO SAU LƯNG!
  // Cần đàn gỗ #5D3922 + trục đàn từ vai TRÁI (x=6..8, y=13..16) chéo xuống bầu đàn #AB733F ở hông PHẢI (x=14..17, y=21..24)!
  const north = parseFrame('ong_nhi.north', [
    '........................', // 00
    '........................', // 01
    '........................', // 02
    '........................', // 03
    '...........##...........', // 04: chóp nón mê
    '..........#ab#..........', // 05
    '........##abbc##........', // 06
    '.......#aabbbbbc#.......', // 07
    '.....##aabbbcbccc##.....', // 08
    '....#aabbbbbbbccbcc#....', // 09
    '....#cc#bbbbccbbbbaa##..', // 10: vết mẻ rách vành cùng bên trái (đảo sang trái màn hình khi quay lưng!)
    '...#c##eccccbccccccee#..', // 11: vành nón rách nhất quán 3D!
    '....##.######ee######...', // 12
    '....#n##rrrrrrrr#.......', // 13: đầu cần đàn + trục gỗ nhô lên phía vai TRÁI!
    '....#nn#rrrrrrrr#.......', // 14: trục đàn nhị + tóc bạc sau gáy
    '.....#n##rrrrrr##.......', // 15: cần đàn bắt đầu chéo qua vai trái
    '......#n##Ggggf#........', // 16: cổ áo the + cần đàn chéo
    '......#G#n#ggfff#.......', // 17: lưng áo the + cần gỗ (#5D3922) chéo
    '......#G#wn#gg#f#.......', // 18: dây cung trắng ngà (#w) chạy song song cần đàn (#n)!
    '......#Gg#wn#g#f#.......', // 19
    '......#Gg#gwn##f#.......', // 20: cần đàn kéo chéo xuống hông phải
    '......#gf#gg#PPp#.......', // 21: BẦU ĐÀN NHỊ (#AB733F / #CF9756) ở lưng dưới bên phải!
    '......#md#gg#Ppp#.......', // 22: bầu đàn tròn ấm nổi bật trên nền áo the xám!
    '......#dd#gg#pPp#.......', // 23
    '.......#Gggf#pp##.......', // 24: đáy bầu đàn + tà sau áo the dài
    '.......#Ggg#fggf#.......', // 25: tà sau áo the dài thẳng thớm
    '.......#ff#k#fff#.......', // 26: gấu áo the
    '........#kk##kk#........', // 27
    '........#kk##kk#........', // 28
    '........#dm##md#........', // 29
    '.......#Uum##muU#.......', // 30: dép nâu (không trùng màu cần đàn #5D3922!)
    '.......####..####.......', // 31
  ], C);

  // Quay PHẢI — nón mê có vành rách, râu bạc thưa dưới cằm, áo the xám dài,
  // ĐÀN NHỊ đeo chếch SAU LƯNG (bên trái x=4..8, y=13..24)!
  const sideEastBase = parseFrame('ong_nhi.east_base', [
    '........................', // 00
    '........................', // 01
    '........................', // 02
    '........................', // 03
    '...........##...........', // 04: chóp nón mê
    '..........#ab#..........', // 05
    '........##abbc##........', // 06
    '.......#aabbbbbc#.......', // 07
    '.....##aabbbcbccc##.....', // 08
    '....#aabbbbbbbccbcc#....', // 09
    '..##aabbbbccbbbb#cc#....', // 10: vành nón rách mẻ
    '..#eeccccccbcccce##c#...', // 11
    '...######ee######.##....', // 12
    '.......#rrrrsmms#.......', // 13: tóc bạc gáy + trán dưới nón
    '.......#rrrs#kss#.......', // 14: mắt nhìn ngang thanh thoát
    '........#rrdsmss#.......', // 15: má gầy
    '........##dd#rR#........', // 16: RÂU BẠC THƯA rủ nhẹ dưới cằm!
    '........#GGgg#R#........', // 17: cổ áo the đứng + chóp râu bạc
    '........#GGggg#.........', // 18: thân gầy thẳng thớm
    '........#GGggg#.........', // 19
    '........#Ggggg#.........', // 20
    '........#Ggggf#.........', // 21
    '........#Ggggf#.........', // 22: vạt áo the dài phủ hông
    '........#Gggff#.........', // 23
    '........#fggff#.........', // 24
    '.........#ffff#.........', // 25: gấu áo the dài tới đầu gối
    '.........#fkkk#.........', // 26: ống quần đen
    '.........#kkkk#.........', // 27
    '..........#kk#..........', // 28
    '.........#dmm#..........', // 29
    '........#Uuum#..........', // 30
    '........######..........', // 31
  ], C);

  // Tách đầu (gồm cả chóp râu bạc ở y=17 x=13..15) và thân (y=17..25)
  const headE = new P(FW, FH), torsoE = new P(FW, FH);
  for (let y = 0; y < FH; y++) {
    for (let x = 0; x < FW; x++) {
      const c = sideEastBase.get(x, y);
      if (!c) continue;
      if (y <= 16 || (y === 17 && x >= 13)) headE.set(x, y, c);
      else if (y <= 25) torsoE.set(x, y, c);
    }
  }

  // Tay đứng yên quay phải (áo the dài tay)
  const armStillE = from([
    '#Gg#',
    '#Gg#',
    '#gf#',
    '#gf#',
    '#md#',
    '.##.',
  ], C);

  // Lớp ĐÀN NHỊ đeo chếch SAU LƯNG cho hướng ngang (vẽ sau lưng trong hệ tọa độ quay phải: x=4..8, y=13..24)!
  // Gồm: đầu cần + trục đàn ở trên (y=13..16), thân cần + dây cung ở giữa (y=17..20), bầu đàn gỗ ấm ở dưới (y=21..24)!
  const danNhiBack = from([
    '.##...', // y=13: đỉnh cần đàn
    '#nn#..', // y=14: trục đàn nhị
    '.#nw#.', // y=15: cần gỗ + dây cung
    '..#nw#', // y=16
    '..#nw#', // y=17
    '...#n#', // y=18
    '..#PP#', // y=19: đầu bầu đàn
    '.#Ppp#', // y=20: thân bầu đàn nhị gỗ ấm (#AB733F / #CF9756)
    '.#Ppp#', // y=21
    '..#pp#', // y=22
    '...##.', // y=23
  ], C);

  // Phiên bản đứng yên East (lưng bên trái -> đàn nhị đặt ở x=4, y=13)
  const east = addOutline(new P(FW, FH).put(danNhiBack, 4, 13).put(sideEastBase, 0, 0).put(armStillE, 9, 17));
  // Phiên bản đứng yên West (lật ngang -> lưng bên phải, đàn nhị vẫn ở sau lưng!)
  const west = east.flip();

  const sideSpec = {
    hip: [11, 24],
    shoulder: [10, 17],
    short: 0,
    pants: ['#2C222F', '#46424A'],
    foot: ['#EBAC7C', '#835330'],
    footFar: ['#C67C52', '#673E26'],
    sleeve: ['#46424A', '#8D8990'],
    sleeveRows: 99,
    torso: torsoE,
    head: headE,
    // Đàn nhị gắn sau lưng, nhún nhẹ cùng thân (bob)!
    behind: (f, k, bob) => {
      f.put(danNhiBack, 4, 13 + bob);
    },
  };

  return assemblePerson('ong_nhi', {
    south,
    north,
    west,
    east,
    hipY: 26,
    walkDocBuild: {
      neck: 16,
      hip: [11, 26],
      shoulder: [10, 17],
      short: 0,
      above: ['#CDC9C4', '#E9E5DC', '#5D3922', '#AB733F', '#CF9756', '#F1E9CB'], // giữ râu bạc & đàn nhị nguyên vẹn khi đi dọc!
      shirt: ['#46424A', '#6A6670'],
    },
    sideEastSpec: sideSpec,
    sideWestSpec: sideSpec,
  });
}

// ============================================================================
// CHẠY & XUẤT ẢNH NHÁP SOÁT
// ============================================================================
const built = {};
built.ba_xuyen = buildBaXuyen();
built.ong_be = buildOngBe();
built.co_thoa = buildCoThoa();
built.ba_rieu = buildBaRieu();
built.ong_nhi = buildOngNhi();

// ============================================================================
// TỜ SOÁT CHÍNH THỨC: art_src/xem_thu/pho_cho_lo2.png (phóng ×6 trên nền #9CBC50)
// Hàng 0..3: 4 mẫu gốc (anh_doan, ba_to, co_may, chu_kha) cạnh 5 người mới (ba_xuyen, ong_be, co_thoa, ba_rieu, ong_nhi)
//            — đủ cả 4 hướng xuống / lên / trái / phải (đứng yên)!
// Hàng 4:    Thử bóng đen (tô đen toàn bộ) 5 người hướng xuống & hướng ngang (chứng minh 5 bóng dáng khác hẳn nhau!)
// Hàng 5..6: Trích bước đi ngang & dọc (.di.png pha 0, 2, 4, 6) của cả 5 người!
// ============================================================================
{
  const refNames = ['anh_doan', 'ba_to', 'co_may', 'chu_kha'];
  const newNames = ['ba_xuyen', 'ong_be', 'co_thoa', 'ba_rieu', 'ong_nhi'];
  const gap = 4, sep = 10;
  const colsW = 4 + refNames.length * (FW + gap) + sep + newNames.length * (FW + gap) + 4;
  // 4 hàng hướng (4*32) + khoảng 8 + 1 hàng bóng đen (32) + khoảng 8 + 2 hàng dáng đi (2*32) + lề 8
  const totalH = 4 + 4 * FH + 8 + FH + 8 + 2 * FH + 4;
  const sheet = new P(colsW, totalH).rect(0, 0, colsW, totalH, M.co[3]);

  const toSil = pic => {
    const o = new P(pic.w, pic.h);
    for (let y = 0; y < pic.h; y++) for (let x = 0; x < pic.w; x++) if (pic.get(x, y)) o.set(x, y, O);
    return o;
  };

  // 4 hướng đứng yên: 4 mẫu trái, 5 người mới phải
  refNames.forEach((n, i) => {
    const p = P.load(path.join(ART, n + '.png'));
    for (let r = 0; r < 4; r++) sheet.put(p.crop(0, r * FH, FW, FH), 4 + i * (FW + gap), 4 + r * FH);
  });
  const newX0 = 4 + refNames.length * (FW + gap) + sep;
  newNames.forEach((n, i) => {
    const p = built[n].sheet4;
    for (let r = 0; r < 4; r++) sheet.put(p.crop(0, r * FH, FW, FH), newX0 + i * (FW + gap), 4 + r * FH);
  });

  // Hàng bóng đen: 5 người mới (trái: 5 bóng hướng xuống; phải: 5 bóng hướng ngang)
  const silY = 4 + 4 * FH + 8;
  newNames.forEach((n, i) => {
    const p = built[n].sheet4;
    sheet.put(toSil(p.crop(0, 0, FW, FH)), 4 + i * (FW + gap), silY);
    const sideRow = n === 'ba_rieu' ? 3 : 2; // hiện rõ khăn vai phải của bà Riêu, túi trầu trái của bà Xuyến
    sheet.put(toSil(p.crop(0, sideRow * FH, FW, FH)), newX0 + i * (FW + gap), silY);
  });

  // 2 hàng trích dáng đi (.di.png): hàng trên = đi xuống pha 0 & 4 mỗi người; hàng dưới = đi ngang pha 0 & 4 mỗi người
  const walkY = silY + FH + 8;
  newNames.forEach((n, i) => {
    const w = built[n].sheet8;
    const bx = 4 + i * (FW * 2 + 6);
    sheet.put(w.crop(0 * FW, 0 * FH, FW, FH), bx, walkY);
    sheet.put(w.crop(4 * FW, 0 * FH, FW, FH), bx + FW, walkY);
    const sideRow = n === 'ba_rieu' ? 3 : 2;
    sheet.put(w.crop(0 * FW, sideRow * FH, FW, FH), bx, walkY + FH);
    sheet.put(w.crop(4 * FW, sideRow * FH, FW, FH), bx + FW, walkY + FH);
  });

  fs.mkdirSync(path.dirname(XEM), { recursive: true });
  sheet.scale(6).save(XEM);
  console.log(`Đã ghi tờ soát ${XEM} (${sheet.w * 6}×${sheet.h * 6})`);
}

const nhapIdx = process.argv.indexOf('--nhap');
if (nhapIdx >= 0 && process.argv[nhapIdx + 1]) {
  const dir = process.argv[nhapIdx + 1];
  fs.mkdirSync(dir, { recursive: true });
  const refs = {
    ba_xuyen: P.load(path.join(ART, 'ba_to.png')),
    ong_be: P.load(path.join(ART, 'anh_doan.png')),
    co_thoa: P.load(path.join(ART, 'co_may.png')),
    ba_rieu: P.load(path.join(ART, 'chu_kha.png')),
    ong_nhi: P.load(path.join(ART, 'thay_khue.png')),
  };

  for (const [name, { sheet4, sheet8 }] of Object.entries(built)) {
    const ref = refs[name] || P.load(path.join(ART, 'anh_doan.png'));
    const w = FW * 4 + 8 + FW * 4 + 8 + FW * 8 + 8;
    const h = FH * 4 + 8;
    const cmp = new P(w, h).rect(0, 0, w, h, M.co[3]);
    cmp.put(ref, 4, 4);
    cmp.put(sheet4, 4 + FW * 4 + 8, 4);
    cmp.put(sheet8, 4 + FW * 4 + 8 + FW * 4 + 8, 4);
    cmp.scale(3).save(path.join(dir, `${name}_3x.png`));
    cmp.scale(6).save(path.join(dir, `${name}_6x.png`));
  }
}
