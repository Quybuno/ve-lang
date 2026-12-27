// Ba phương án quy hoạch của bản đồ rộng, tính bằng ô. Làng của người chơi luôn ở góc trên phải: cột W - 40 trở đi, hàng 0 tới 37.
// song: bờ sông phía nam làng lượn ra vào mấy ô theo hàng. suoi, duong: [bề rộng, ...các điểm đi qua]. ao, ruong, rung: [x, y, bán kính ngang, bán kính dọc].
// xom: [x, y, số nhà] quây quanh điểm đó. moc: cây lớn làm mốc, G là cây gạo, L là cổ thụ, C là bụi chuối.
const wave = (a, b, c) => y => -2 + a * Math.sin(y / b) + c * Math.sin(y / 3.7);
const plans = {
  dung: 'B',
  // Làng ven sông: một đường cái uốn lượn men theo làng, ngõ rẽ ra như răng lược, bốn xóm quanh ao, đồng ở giữa, rừng phía tây nam.
  A: { co: [96, 74], hat: 77, loi_vao: [0, 17], song: wave(4, 7, 1),
    suoi: [[2, [0, 40], [12, 37], [22, 42], [34, 40], [44, 46], [56, 44], [66, 50], [84, 49]], [1, [14, 73], [17, 64], [13, 54], [20, 46], [22, 42]]],
    ao: [[16, 13, 4, 2], [40, 25, 4, 3], [36, 56, 4, 3]],
    duong: [[2, [0, 17], [9, 20], [22, 19], [30, 14], [42, 12], [50, 14], [56, 13]], [2, [28, 16], [27, 25], [31, 34], [29, 43], [34, 49], [46, 51], [54, 57], [66, 58], [76, 55]], [1, [29, 30], [40, 33], [50, 30], [56, 29], [58, 29]], [1, [70, 30], [68, 40], [71, 48], [68, 57]]],
    xom: [[16, 12, 4], [41, 24, 4], [35, 56, 4], [62, 56, 3]], ruong: [[12, 29, 9, 5], [50, 39, 7, 3]],
    rung: [[8, 62, 17, 16], [52, 70, 26, 7], [3, 45, 8, 7], [80, 66, 10, 9]],
    moc: [['G', 26, 12], ['G', 74, 53], ['L', 12, 60], ['C', 22, 24]] },
  // Xóm quanh đầm: một đầm lớn giữa đồng, đường đi vòng quanh đầm, năm xóm nhỏ nằm rải như cụm đảo, rừng bao ba phía.
  B: { co: [100, 72], hat: 4242, loi_vao: [0, 30], song: wave(3, 5, 2),
    suoi: [[2, [36, 38], [46, 42], [54, 44], [64, 46], [74, 45], [90, 48]], [2, [0, 10], [9, 14], [16, 24], [26, 30]], [1, [22, 71], [24, 60], [28, 48], [32, 42]]],
    ao: [[32, 33, 9, 6], [70, 56, 3, 2]],
    duong: [[2, [60, 13], [50, 12], [38, 17], [26, 20], [17, 28], [16, 38], [22, 47], [34, 48], [46, 47], [51, 38], [50, 28], [44, 19], [38, 17]], [1, [0, 30], [8, 33], [16, 33]], [1, [50, 30], [56, 31], [62, 29]], [2, [46, 47], [56, 53], [66, 52], [78, 53]]],
    xom: [[28, 11, 3], [8, 40, 3], [30, 58, 3], [52, 60, 3], [46, 24, 3]], ruong: [[41, 41, 5, 3], [22, 39, 5, 4]],
    rung: [[8, 62, 14, 12], [4, 18, 8, 9], [84, 66, 14, 8], [42, 71, 20, 4]],
    moc: [['G', 40, 20], ['G', 20, 46], ['L', 10, 60]] },
  // Làng dọc suối: con suối lớn chảy chéo giữa bản đồ, nhà nằm dọc hai bờ, nối nhau bằng nhiều cầu tre, rừng ở hai đầu.
  C: { co: [104, 70], hat: 991, loi_vao: [0, 22], song: wave(4, 6, 1.5),
    suoi: [[3, [0, 8], [12, 14], [20, 24], [32, 28], [42, 37], [56, 42], [68, 43], [80, 49], [96, 50]], [1, [30, 0], [33, 10], [29, 20], [32, 28]]],
    ao: [[16, 40, 4, 3]],
    duong: [[2, [64, 13], [54, 14], [44, 22], [48, 32], [60, 37], [66, 38]], [2, [44, 22], [36, 18], [24, 14], [16, 6]], [2, [0, 22], [8, 24], [14, 33], [26, 37], [36, 45], [50, 51], [64, 52], [76, 56]], [1, [24, 14], [25, 25], [22, 36]], [1, [48, 31], [45, 40], [46, 50]], [1, [66, 38], [67, 45], [64, 52]]],
    xom: [[40, 11, 4], [54, 26, 2], [26, 46, 3], [52, 58, 3], [8, 32, 3]], ruong: [[22, 58, 9, 5], [72, 62, 6, 4]],
    rung: [[6, 58, 12, 14], [18, 4, 10, 6], [40, 66, 16, 6], [86, 64, 12, 9]],
    moc: [['G', 42, 25], ['G', 34, 48], ['L', 8, 58]] },
};
// Nới bản đồ thêm mấy ô về phía tây và phía nam mà không phải sửa từng điểm: phần đất ngoài làng giãn đều, đường vào làng giữ chỗ.
const stretch = (plan, dx, dy) => {
  const [W, H] = plan.co, OX = W - 40, X = x => x < OX ? x * (OX + dx) / OX : x + dx, Y = y => y < 38 ? y : 38 + (y - 38) * (H + dy - 38) / (H - 38), R = Math.round;
  const line = ([w, ...points]) => [w, ...points.map(([x, y]) => [X(x), Y(y)])], spot = ([x, y, ...rest]) => [R(X(x)), R(Y(y)), ...rest];
  return { ...plan, co: [W + dx, H + dy], suoi: plan.suoi.map(line), duong: plan.duong.map(line), ao: plan.ao.map(spot), ruong: plan.ruong.map(spot), rung: plan.rung.map(spot), xom: plan.xom.map(spot), moc: plan.moc.map(([kind, ...at]) => [kind, ...spot(at)]) };
};
module.exports = { dung: plans.dung, A: stretch(plans.A, 20, 14), B: stretch(plans.B, 18, 14), C: stretch(plans.C, 14, 16) };
