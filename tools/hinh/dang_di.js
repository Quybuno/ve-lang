// Dáng đi: từ hình đứng của một người, dựng tám hình đi có gập gối, tay vung ngược chân, người nhún. Tệp này lo dáng đi ngang (đầu trễ một nhịp), dang_di_doc.js lo đi xuống và đi lên.
// Mỗi người một tệp <tên>.di.png: tám cột là một vòng đi (hai bước chân), bốn hàng xuống, lên, trái, phải như tệp <tên>.png. Tệp <tên>.png giữ nguyên.
// Chạy: node tools/hinh/dang_di.js, sau các tệp vẽ người (moc3, moc4, cap3, cap5), rồi mở Godot để nhập hình. Đổi áo quần hay mặt mũi ai thì chạy lại.
const P = require('./png.js'), M = require('./mau.js'), upright = require('./dang_di_doc.js'), path = require('path'), fs = require('fs'), O = M.vien[0];
const ART = path.join(__dirname, '../../game/art'), art = n => P.load(path.join(ART, n + '.png'));
const FW = 24, FH = 32, STEPS = 8;

// Một chân, quay phải. Mỗi pha: các hàng ống quần tính từ hông xuống (cột đầu, cột cuối, 0 là giữa hông), rồi các điểm bàn chân [cột, hàng].
// Pha 0 gót chạm đất phía trước, 2 đứng trụ, 4 ở phía sau, 5 tới 7 nhấc lên đưa về trước. Hàng 6 là hàng chạm đất.
const LEG = [
  { cloth: [[-1, 1], [-1, 1], [0, 2], [1, 3], [2, 4], [3, 4]], foot: [[4, 6], [5, 6], [5, 5], [6, 5]] },
  { cloth: [[-1, 1], [0, 2], [1, 3], [1, 3], [1, 3], [1, 2]], foot: [[1, 6], [2, 6], [3, 6], [4, 6]] },
  { cloth: [[-1, 1], [-1, 1], [0, 2], [0, 2], [-1, 1], [-1, 0]], foot: [[-1, 6], [0, 6], [1, 6], [2, 6]] },
  { cloth: [[-1, 1], [-1, 1], [-1, 1], [-2, 0], [-2, 0], [-3, -2]], foot: [[-3, 6], [-2, 6], [-1, 6], [0, 6]] },
  { cloth: [[-1, 1], [-2, 0], [-2, 0], [-3, -1], [-4, -2], [-5, -4]], foot: [[-5, 5], [-5, 6], [-4, 6], [-3, 6]] },
  { cloth: [[-1, 1], [-1, 1], [-1, 1], [-3, 0], [-5, -2]], foot: [[-6, 4], [-6, 5], [-5, 5], [-5, 6]] },
  { cloth: [[-1, 1], [0, 2], [0, 2], [-1, 2], [-3, 0]], foot: [[-3, 5], [-2, 5], [-4, 4], [-1, 5]] },
  { cloth: [[-1, 1], [0, 2], [1, 3], [2, 4], [1, 3]], foot: [[2, 5], [3, 5], [4, 5], [5, 4]] },
];
// Một tay theo cùng pha với chân bên kia. Mỗi hàng từ vai xuống là cột đầu, tay rộng hai điểm; hai hàng cuối là bàn tay.
// Vung hết cỡ thì tay ngắn lại một hàng vì đã chếch lên.
const ARM = [[0, 0, 1, 2, 3, 4], [0, 0, 1, 2, 2, 3], [0, 0, 0, 0, 1, 1, 1], [0, 0, 0, -1, -1, -1, -1], [0, -1, -2, -2, -3, -3], [0, 0, -1, -2, -2, -2], [0, 0, 0, -1, -1, 0, 0], [0, 0, 0, 1, 1, 2, 2]];
const BOB = [0, 1, 0, -1];   // cả thân xuống khi dồn chân, lên khi vươn chân

const near8 = (p, x, y) => [[1, 0], [-1, 0], [0, 1], [0, -1]].some(([a, b]) => p.get(x + a, y + b));
// Đặt một lớp kèm viền quanh nó. Viền chỉ đè lên chỗ trống hoặc lên lớp ở phía sau, nơi over(x, y) cho phép.
function lay(f, layer, over = () => true) {
  for (let y = 0; y < FH; y++) for (let x = 0; x < FW; x++) if (!layer.get(x, y) && near8(layer, x, y) && over(x, y)) f.set(x, y, O);
  f.put(layer, 0, 0);
}
// short: người thấp thì bỏ bớt chừng này hàng ở giữa chân.
function leg(phase, hipX, hipY, cloth, skin, rise, short) {
  const p = new P(FW, FH), { cloth: rows, foot } = LEG[phase], kept = rows.filter((_, r) => r === 0 || r > short);
  for (let up = 1; up <= rise; up++) p.rect(hipX - 1, hipY - up, 3, 1, cloth[1]);
  kept.forEach(([a, b], r) => { for (let x = a; x <= b; x++) p.set(hipX + x, hipY + r, x === a && b > a ? cloth[0] : cloth[1]); });
  for (const [x, r] of foot) p.set(hipX + x, hipY + r - short, skin[r === 6 ? 1 : 0]);
  return p;
}
function arm(phase, x, y, sleeve, skin, short) {
  const p = new P(FW, FH), rows = ARM[phase].filter((_, r) => r === 0 || r > short);
  rows.forEach((dx, r) => { const hand = r >= rows.length - 2, c = hand ? skin : sleeve; p.set(x + dx, y + r, c[hand ? 1 : 0]).set(x + dx + 1, y + r, c[hand ? 0 : 1]); });
  return p;
}

// Hai màu nhiều nhất trong một khoảng hàng, tối trước sáng sau.
const light = c => [1, 3, 5].reduce((n, i, k) => n + parseInt(c.slice(i, i + 2), 16) * [3, 6, 1][k], 0);
function shades(p, y0, y1, skip) {
  const n = {};
  for (let y = y0; y <= y1; y++) for (let x = 0; x < FW; x++) { const c = p.get(x, y); if (c && c !== O && !skip.includes(c)) n[c] = (n[c] ?? 0) + 1; }
  const top = Object.entries(n).sort((a, b) => b[1] - a[1]).slice(0, 2).map(e => e[0]);
  return (top.length < 2 ? [top[0], top[0]] : top).sort((a, b) => light(a) - light(b));
}

// Tám hình của một người quay phải. neck: hàng cuối của đầu. hip: [giữa hông, hàng đầu của quần]. shoulder: góc trên trái của tay gần.
// shirt: màu áo, tối trước sáng sau. above: màu luôn nằm trên cánh tay, như tóc xõa, râu, khăn vắt vai.
const SKIN = ['#FFD3A6', '#EBAC7C'], FAR_SKIN = ['#C67C52', '#C67C52'], NOT_CLOTH = [...SKIN, '#C67C52', '#8A4A30', '#835330', '#2E1A14'];
function side(still, stepping, { neck, hip: [hipX, hipY], shoulder: [armX, armY], short = 0, above = [], shirt }) {
  const cloth = shades(stepping, hipY + 1, FH - 3, NOT_CLOTH), out = [];
  for (let k = 0; k < STEPS; k++) {
    const f = new P(FW, FH), bob = BOB[k % 4], head = Math.min(bob + 1, Math.max(bob - 1, BOB[(k + 3) % 4])), other = (k + 4) % STEPS, rise = 1 - bob;
    lay(f, arm(k, armX + 2, armY + bob, [shirt[0], shirt[0]], FAR_SKIN, short));
    lay(f, leg(other, hipX + 1, hipY, [cloth[0], cloth[0]], FAR_SKIN, rise, short));
    // Thân: bỏ cánh tay vẽ sẵn, chỉ giữ dáng áo; lưng tối hơn ngực.
    const torso = new P(FW, FH);
    for (let y = neck + 1; y < hipY; y++) {
      const xs = [...Array(FW).keys()].filter(x => still.get(x, y) && !above.includes(still.get(x, y)));
      for (const x of xs) {
        const c = still.get(x, y), edge = x === xs[0] || x === xs.at(-1), collar = y === neck + 1;
        torso.set(x, y + bob, edge ? (c === O ? O : shirt[1]) : collar && c !== O ? c : x === xs[0] + 1 ? shirt[0] : shirt[1]);
      }
    }
    if (head < bob) for (let x = 0; x < FW; x++) torso.set(x, neck + bob, torso.get(x, neck + 1 + bob));   // đầu còn ở trên thì kéo cổ áo lên cho liền
    lay(f, leg(k, hipX, hipY, cloth, SKIN, rise, short), (x, y) => y >= hipY + bob);
    f.put(torso, 0, 0);
    // Tay gần: trong thân thì hai mép tay là màu áo tối, thò ra ngoài thân thì có viền.
    const hand = arm(other, armX, armY + bob, shirt, SKIN, short), inShirt = (x, y) => shirt.includes(torso.get(x, y));
    for (let y = armY + bob + 1; y < FH; y++) for (let x = 0; x < FW; x++) if (!hand.get(x, y) && (hand.get(x - 1, y) || hand.get(x + 1, y)) && inShirt(x, y)) f.set(x, y, shirt[0]);
    lay(f, hand, (x, y) => !inShirt(x, y) && y > armY + bob);
    for (let y = 0; y < hipY; y++) for (let x = 0; x < FW; x++) { const c = still.get(x, y); if (c && (y <= neck || above.includes(c))) f.set(x, y + head, c); }
    const bare = f.crop(0, 0, FW, FH);
    for (let y = 0; y < FH; y++) for (let x = 0; x < FW; x++) if (!bare.get(x, y) && [[1, 0], [-1, 0], [0, 1], [0, -1]].some(([a, b]) => (bare.get(x + a, y + b) ?? O) !== O)) f.set(x, y, O);
    out.push(f);
  }
  return out;
}

const HAIR = ['#2C222F', '#3B2F42', '#51465C'];
const PLAYER = { neck: 17, hip: [11, 24], shoulder: [10, 19], shirt: ['#2D4167', '#3F5A8C'] };
const KHA = { neck: 15, hip: [12, 24], shoulder: [10, 18] }, MAY = { neck: 17, hip: [12, 24], shoulder: [11, 19] }, TO = { neck: 18, hip: [11, 25], shoulder: [10, 20], short: 1 };
const TOWEL = [M.vua[2], M.vua[3], M.vua[4]], BEARD = ['#E9E5DC', '#CDC9C4'];
const PEOPLE = {
  nguoi_choi: PLAYER, chi_tham: { ...PLAYER, shirt: ['#5FAE3F', '#8CCB4E'] }, anh_doan: { ...PLAYER, shirt: [M.vua[1], M.vua[2]] },
  cu_ti: { neck: 21, hip: [11, 26], shoulder: [10, 22], short: 2, shirt: [M.thoc[1], M.thoc[2]] },
  chu_kha: { ...KHA, above: TOWEL, shirt: ['#51261E', '#7E3B2A'] }, bac_dien: { ...KHA, above: TOWEL, shirt: [M.tranh[1], M.tranh[2]] }, ong_chai: { ...KHA, above: TOWEL, shirt: ['#326B92', '#4C8BB0'] },
  ong_gom: { ...KHA, above: [...BEARD, ...TOWEL], shirt: [M.vach[0], M.vach[1]] }, thay_khue: { ...KHA, above: BEARD, shirt: [M.vua[2], M.vua[4]] },
  co_may: { ...MAY, shirt: ['#356541', '#4A8A58'] }, chi_sen: { ...MAY, shirt: [M.ngoi[1], '#B9373A'] }, ba_to: { ...TO, shirt: ['#6B4336', '#8D5D48'] }, co_nep: { ...TO, shirt: PLAYER.shirt },
};
for (const f of fs.readdirSync(ART)) if (/^nguoi_choi\..*\.png$/.test(f) && !f.endsWith('.di.png')) PEOPLE[f.slice(0, -4)] = f.includes('xoa_dai') ? { ...PLAYER, above: HAIR } : PLAYER;
for (const [name, build] of Object.entries(PEOPLE)) {
  const p = art(name), s = new P(FW * STEPS, FH * 4), pick = (row, col) => { const c = p.crop(col * FW, row * FH, FW, FH); return row === 2 ? c.flip() : c; };
  for (const row of [2, 3]) side(pick(row, 0), pick(row, 1), build).forEach((f, k) => s.put(row === 2 ? f.flip() : f, k * FW, row * FH));
  for (const row of [0, 1]) upright([0, 1, 2, 3].map(col => pick(row, col)), build, row === 1).forEach((f, k) => s.put(f, k * FW, row * FH));
  s.save(path.join(ART, name + '.di.png'));
}
