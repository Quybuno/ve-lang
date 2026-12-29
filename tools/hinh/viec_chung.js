// Chín món đồ của việc chung, vẽ theo art_src/de_bai/do_viec_chung.md (bản cuối, mỗi món một ma trận).
// Chạy mặc định: node tools/hinh/viec_chung.js -> ghi chín PNG vào game/art và art_src/xem_thu/viec_chung.png.
// Chạy xem bóng đen: node tools/hinh/viec_chung.js --bong -> ghi art_src/tam/bong.png (chín bóng đen phóng 2x và 6x trên ô #DE9A72, không ghi vào game/art).
const P = require('./png.js'), M = require('./mau.js'), { from } = require('./khung.js'), path = require('path'), fs = require('fs');

const O = M.vien[0];
const G = M.go, D = M.goToi, K = M.treKho, T = M.tre, B = M.gach, N = M.ngoi, R = M.tranh, V = M.vua, Y = M.thoc, S = M.stone;
const ART_DIR = path.join(__dirname, '../../game/art');
const XEM_DIR = path.join(__dirname, '../../art_src/xem_thu');
const TAM_DIR = path.join(__dirname, '../../art_src/tam');
const MODE_BONG = process.argv.includes('--bong');

// Chỉ cho phép đúng bảng màu mục 4 ART_UI_SPEC.md và viền #2A1A12.
const ALLOWED = new Set([
  O,
  ...M.co, ...M.la, ...M.laHa, ...M.dat, ...M.tranh, ...M.vach, ...M.go, ...M.goToi, ...M.treKho,
  ...M.da, ...M.gach, ...M.nuoc, ...M.ngoi, ...M.voi, ...M.thoc, ...M.tre, ...M.stone, ...M.vua,
]);

// Kiểm tra chặt từng hàng/cột và từng ký tự màu của ma trận điểm ảnh.
function drawMatrix(name, w, h, rows, colors) {
  if (rows.length !== h) throw new Error(`${name}: số hàng ${rows.length} != ${h}`);
  for (let y = 0; y < h; y++) {
    const r = rows[y];
    if (r.length !== w) throw new Error(`${name} hàng ${y}: dài ${r.length} != ${w} ("${r}")`);
    for (let x = 0; x < w; x++) {
      const ch = r[x];
      if (ch !== '.' && ch !== '#' && !colors[ch]) {
        throw new Error(`${name} (${x},${y}): ký tự chưa khai báo '${ch}'`);
      }
    }
  }
  return from(rows, colors);
}

const ITEMS = [];

// ============================================================================
// 1. den_con_co.xong.png (24 × 32)
// Nền từ ảnh PixelLab den_con_co.goc.png, giữ nguyên dáng & khối;
// thêm nan tre mảnh trên hai cánh, ngọn đèn nhỏ ở mỏ sáng rõ hơn, cột tre có đốt và hơi cong 1 px.
// Dải màu: Tre khô (K), vữa (V), thóc (Y).
// ============================================================================
ITEMS.push({
  name: 'den_con_co',
  w: 24,
  h: 32,
  draw() {
    const C = {
      A: V[5], B: V[2], C: Y[1], D: V[4], E: Y[2], F: Y[3], G: Y[0], H: Y[4],
      I: K[0], J: V[3], K: V[1], L: K[4], M: K[5], N: K[2], O: K[1], P: Y[5], Q: K[3],
    };
    const rows = [
      // 012345678901234567890123
      '...........##...........', // 00
      '..........#AA#..........', // 01
      '..........BA#A#.........', // 02
      '..........BCDEF#........', // 03
      '.........#EG##CF#.......', // 04
      '##......FG#D#..#C#....##', // 05
      '#AF.....C..#D#...#...FA#', // 06
      'GHAF...#PH#.DA......FAHI', // 07: ngọn đèn nhỏ ở mỏ sáng rực (P=Y[5], H=Y[4])
      '#DNFA#.#PF#.DA#...#AFND#', // 08: nan tre mảnh N trên hai cánh
      '#AADQF#.##.#DA#..#FQDAA#', // 09: nan tre Q chạy chéo vào gốc cánh
      '#DDQDDGH#.#BADJ#FGDDQDD#', // 10: nan tre mảnh hiện rõ trên cánh quạt
      '.#DNKKBBGF#BDD#GBBKKND#.', // 11: khớp nan nối thân
      '.#AAFLKBGG#BBB#GBKLFAA#.', // 12
      '.#LDDDGGG######GGGDDDL#.', // 13
      '..#DBEB##CEEEEC##BEBD#..', // 14
      '...EBB#.#EFFFEE#.#BBE...', // 15
      '...#DB..#EFMMFE#..BD#...', // 16
      '....##..#EFMMFE#..##....', // 17
      '........#CEFFEC#........', // 18
      '.........#CEEC#.........', // 19
      '...........#LN#.........', // 20: ngọn cột tre hơi cong 1 px sang phải
      '...........#LN#.........', // 21
      '...........#OI#.........', // 22: đốt tre 1
      '..........#LN#..........', // 23: lượn mềm về trục giữa
      '..........#LN#..........', // 24
      '..........#LN#..........', // 25
      '..........#OI#..........', // 26: đốt tre 2
      '..........#LN#..........', // 27
      '..........#LN#..........', // 28
      '..........#OI#..........', // 29: đốt sát đế
      '........#NNNNNN#........', // 30
      '........########........', // 31
    ];
    return drawMatrix('den_con_co', 24, 32, rows, C);
  },
});

// ============================================================================
// 2. o_ga_cham.xong.png (32 × 28)
// Lấy phương án a: bông hoa gỗ chạm vụng (cánh to cánh nhỏ) nhô hẳn lên khỏi nóc mái
// để bóng đen có bông hoa; hai quả trứng tròn tách nhau bằng một cột tối; cọng rơm thò ra;
// bốn chân kê cao hở nền cỏ giữa các chân; thêm tấm cầu gà dốc chìa hẳn ra bên phải.
// Dải màu: Gỗ (G), mái tranh (R), vữa (V).
// ============================================================================
ITEMS.push({
  name: 'o_ga_cham',
  w: 32,
  h: 28,
  draw() {
    const C = {
      H: R[5], h: R[4], r: R[3], t: R[2], s: R[1], z: R[0],
      A: G[5], a: G[4], g: G[3], m: G[2], d: G[1], k: G[0],
      W: V[5], w: V[4], v: V[3], u: V[2],
    };
    const rows = [
      // 01234567890123456789012345678901
      '...........###..................', // 00: cánh trên bông hoa nhô cao hẳn khỏi nóc mái!
      '.........##WWw##................', // 01: hoa gỗ chạm vụng (cánh trái to hơn cánh phải)
      '........#WWAAww#................', // 02: nhụy gỗ vàng & cánh xòe tạo bóng hoa rõ trên đỉnh mái
      '.......##ww#w##rr##.............', // 03: đáy bông hoa gắn vào chóp nóc mái tranh
      '.....##HHhh#g#rtrrs##...........', // 04: mái tranh hai dốc cân trái-phải
      '...##HHhHrr#a#trststs##.........', // 05: sườn mái rơm nhiều bậc
      '..#HHhrrtt#Aag#trststss#........', // 06: khung gỗ trán mái dưới hoa chạm
      '.#Hhhrrts#Agmmd#rtstssss#.......', // 07: trán mái gỗ ấm
      '#Hrrtszz#AAAAAAA#zzststss#......', // 08: diềm mái tranh đua rộng bên trái
      '#rsszz##agggggggm##zzstss#......', // 09: xà ngang gỗ dưới mái
      '.####.#ag#kkkkkkk#md#.###.......', // 10: vách ổ gỗ + khoang tối sâu
      '......#ag#k#WW#k#Wmd#...........', // 11: hai quả trứng tròn tách nhau bằng cột tối k!
      '......#am#k#WWwkWW#d#...........', // 12: trứng trái & trứng phải tách bạch rõ cột k ở giữa
      '......#ag#k#wvukwv#d#...........', // 13: đáy hai quả trứng bo tròn
      '......#ag#HhrHrHhr#d#...........', // 14: ổ rơm lót vàng rực
      '..#####ag#hHrrtrHr#d#...........', // 15: cọng rơm dài thò hẳn ra ngoài bên trái!
      '.#HHhhr#Aaggggggggmd#...........', // 16: cọng rơm thò rõ + bậu gỗ mặt trước
      '.###rrt#aggggggggmmd###.........', // 17: đầu TẤM CẦU GÀ DỐC bắt đầu chìa sang phải!
      '....####gmmdmmmdmm#AAaa##.......', // 18: cầu gà dốc chìa hẳn ra khỏi khối hộp!
      '......#ag#d#....#d#a#k#aa##.....', // 19: bốn chân cao HỞ NỀN TRONG giữa các chân + dấu chân gà 1
      '......#ag#d#....#d##a#kk#aa##...', // 20: khoảng hở trong suốt rộng giữa 4 chân kê cao
      '......#ag#d#....#d#.#gg#k#gaa##.', // 21: cầu gà dốc vươn chạm sát mép phải 31
      '......#ag#d#....#d#..#g#kkk#gaa#', // 22: dấu chân gà 2 xòe ngón trên cầu dốc
      '......#ag#d#....#d#...#mm#k#mgm#', // 23: bậc cuối cầu gà dốc
      '......#ag#d#....#d#....#ddddmmd#', // 24: bóng dưới cầu gà dốc
      '......#gm###....###.....#gmd#dd#', // 25: hai chân sau kết ở y=25 tạo chiều sâu 3/4
      '......#md#...............#md#dd#', // 26: hai chân trước & chân chống cầu gà
      '......####...............#######', // 27: chạm hàng đáy y=27, hở rộng ở giữa!
    ];
    return drawMatrix('o_ga_cham', 32, 28, rows, C);
  },
});

// ============================================================================
// 3. gian_dieu.xong.png (48 × 32)
// Lấy phương án a: giàn tre hai cọc một xà, cánh diều trăng khuyết cong vút hai mũi nhọn,
// giấy trắng có nan; ba ống sáo dọc dài-nhỡ(sẫm cũ)-ngắn tách nhau bằng khoảng hở đều,
// bỏ mẩu dây thừa quanh ống; sợi dây diều đứt thắt nút thả lơi một bên.
// Dải màu: Tre khô (K), vữa (V), gạch sân (B), gỗ tối (D).
// ============================================================================
ITEMS.push({
  name: 'gian_dieu',
  w: 48,
  h: 32,
  draw() {
    const C = {
      W: V[5], w: V[4], v: V[3], u: V[2], z: V[1],
      A: K[5], a: K[4], k: K[3], m: K[2], d: K[1], n: K[0],
      R: B[4], r: B[3], b: B[2], c: B[1],
      S: D[3], s: D[2], p: D[1], q: D[0],
    };
    const rows = [
      // 012345678901234567890123456789012345678901234567
      '.##..........................................##.', // 00: hai mũi nhọn cánh diều vểnh vút
      '#WW#........................................#ww#', // 01: cung trên hở thoáng nền cỏ hoàn toàn
      '#WWw#......................................#wvv#', // 02: cánh trăng khuyết sắc nét
      '#Wwwv#..####........................####..#vvuu#', // 03: hai đầu cọc tre nhô sau cánh
      '.#WwkW##Ak#.#......................#.#Ak##wkvuu#', // 04: nan tre k dọc cánh giấy trắng
      '.#wwkww#ak##W#....................#w##ak#wkvuu#.', // 05: cánh cong mượt
      '..#wvkww#rb#WW##................##ww#rb#wvvuu#..', // 06: dây đỏ buộc cọc + cánh
      '...#vvkw#rb#WWWw###..........###wwwv#rb#vvuu#...', // 07: lòng cung trên trăng khuyết sâu rõ
      '....#vvv####WWWWwwk##########kwwvvvv####vuu#....', // 08: mép cung trên của bụng diều
      '.....##vvwwWWWWwwwkWWwwwwwwWWkwvvvvvvvuu##......', // 09: bụng diều rộng cong
      '.......##vvWWwkkwwkWWwwrrwwWWkwvvkkvvv##........', // 10: nan sống diều & tâm đỏ
      '........###vWwkwwwkWWwrbbwWWwkwvvkvu###.........', // 11: vòm đáy bụng diều
      '......####Ak#vvwwkkWWwwrrwwWWkkvvu#Ak####.......', // 12: xà ngang tre sau bụng diều
      '.....#AAaakm###vvvvWWWWWWWWvvvv###mkdddd#.......', // 13: xà ngang tre sáng trên tối dưới
      '.....#aakmdd#rbb####vvvvvv####rbb#mddddd#.......', // 14: dây đỏ buộc chéo cọc & xà
      '......####Ak##...#k#....#k#....#k#..##Ak####....', // 15: đúng 3 dây ngắn treo 3 ống sáo (không dây thừa!)
      '.........#ak#...#Aak#..#Ssp#..#Aak#.#n#ak#......', // 16: 3 ống sáo tách đều 2px nền trống + dây thả lơi phải
      '.........#am#...#Aak#..#Ssp#..#Aak#.#n#am#......', // 17: ống trái dài, ống giữa sẫm cũ, ống phải ngắn
      '.........#md#...#aak#..#ssp#..#aak#..#nmd#......', // 18: dây thả lơi uốn mềm tách khỏi cọc
      '.........#Ak#...#akm#..#Ssp#..#akm#..#nAk#......', // 19: 3 ống sáo tách bạch rõ trên bóng đen!
      '.........#ak#...#akm#..#spq#..#mdd#.#bnak#......', // 20: nút thắt to (dây diều đứt nối lại) thả lơi bên phải
      '.........#am#...#amd#..#spq#...###..#rnam#......', // 21: ống ngắn kết thúc gọn gàng
      '.........#md#...#amd#..#spq#.........#nmd#......', // 22: đuôi dây thả lơi qua nút thắt
      '.........#Ak#...#amd#..#pqq#.........#nAk#......', // 23: ống nhỡ (sẫm cũ) kết thúc thấp hơn ống ngắn 3px
      '.........#ak#...#mdd#...###...........#ak#......', // 24: khoảng hở rộng dưới ống nhỡ
      '.........#am#...#amd#.................#am#......', // 25: ống trái dài nhất vươn thấp rõ rệt
      '.........#md#...#mdd#.................#md#......', // 26: ống trái dài nhất
      '.........#Ak#...#ddd#.................#Ak#......', // 27: đáy ống trái dài nhất
      '........##ak##...###.................##ak##.....', // 28: đốt sát đế cọc
      '.......#AAakmd#.....................#AAakmd#....', // 29: đế tre hai bên
      '......#Aakmmddd#...................#Aakmmddd#...', // 30: bóng mặt đế
      '......##########...................##########...', // 31: hai chân giàn chạm hàng đáy y=31
    ];
    return drawMatrix('gian_dieu', 48, 32, rows, C);
  },
});

// ============================================================================
// 4. ban_dai.xong.png (48 × 26)
// Lấy phương án a: hạ ghế băng sau xuống thấp để ấm chè nhô hẳn lên trên (bóng đen thấy rõ
// vòi ấm, nắp ấm và quai ấm); mặt bàn thấy đủ 6 hàng ghép 3 tấm cửa cũ khác màu có then cài;
// đầu phải bàn để trống chỉ có bát úp; giữ khoảng hở thoáng dưới gầm bàn và hai ghế song song.
// Dải màu: Gỗ (G), gỗ tối (D), tre khô (K), gạch sân (B), vữa (V).
// ============================================================================
ITEMS.push({
  name: 'ban_dai',
  w: 48,
  h: 26,
  draw() {
    const C = {
      A: G[5], a: G[4], g: G[3], m: G[2], d: G[1], k: G[0],
      P: D[4], p: D[3], n: D[2], s: D[1], z: D[0],
      T: K[5], t: K[4], y: K[3], u: K[2],
      E: B[5], R: B[4], r: B[3], b: B[2], c: B[1],
      W: V[5], w: V[4], v: V[3], q: V[2],
    };
    const rows = [
      // 012345678901234567890123456789012345678901234567
      '.................###............................', // 00: núm nắp ấm chè NHÔ HẲN LÊN TRÊN!
      '...............##ERr##..........................', // 01: vai ấm chè tròn nổi bật trên nền trống
      '............###ERrrbb###........................', // 02: vòi ấm trái + bầu ấm + đỉnh quai phải
      '...........#Rr#Rrrrbb#r#........................', // 03: VÒI ẤM VÀ QUAI ẤM TÁCH RÕ TRÊN BÓNG ĐEN!
      '.....#######r#RRrrbbc#r##############...........', // 04: ghế băng sau hạ thấp xuống y=4..5 để lộ ấm!
      '....#AAAAaaaa##brrbb###AAAAaaaaAAAAaa#..........', // 05: mặt ghế băng sau + đáy ấm chè
      '.###aaagggggg##bbbbb##.####..####gggg#########..', // 06: mép sau bàn + 2 bát dựng gần ấm (đầu phải trống!)
      '#AAAAaaaaAAAAaaaaAAAAaa#WW#..#WW#AAAAaaaaAAAAa#.', // 07: hàng mặt bàn 1 (tấm cửa 1: gỗ sáng)
      '#aaagggggggggggggggggg#Wwv#.#Wwv#gggggggg#vv###.', // 08: hàng mặt bàn 2 + đỉnh BÁT ÚP một mình đầu phải
      '#PPpppppppppppppppppppp#qq#..#qq#ppppppp#WWwwv#.', // 09: hàng mặt bàn 3 (tấm cửa 2: gỗ sẫm) + bát úp
      '#pnnnnnnnnnnnn#zzzzzz#nnnnnnnnnnnnnnnnnn#Wwwwv#.', // 10: hàng mặt bàn 4 + thanh THEN CÀI ngang zzzzzz
      '#TTttttttTTttt#PppppP#tttttttTTttttttttt#####m#.', // 11: hàng mặt bàn 5 (tấm cửa 3: vàng cũ)
      '#tyyyyyyyyyyyyy######yyyyyyyyyyyyyyyyyyyyyyyyu#.', // 12: hàng mặt bàn 6 (đủ 6 hàng mặt bàn!)
      '#mmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmd#', // 13: thành dày mặt bàn
      '.##agm#d#..............................#d#gmd##.', // 14: khoảng hở rộng dưới gầm bàn!
      '..#agm#d#..............................#d#gmd#..', // 15: gầm bàn thoáng trong suốt rõ trên bóng đen
      '..#agm#d#.############################.#d#gmd#..', // 16: đỉnh ghế băng trước song song bàn
      '..#agm#d##AAAAaaaaAAAAaaaaAAAAaaaaAAAa##d#gmd#..', // 17: mặt ghế băng trước sáng trên trái
      '..#agm####aaaggggggggggggggggggggggggm###gmd#...', // 18: mặt ghế băng trước
      '..#agm#Rr##mmmmmmmmmmmmmmmmmmmmmmmmmm##Rr#gmd#..', // 19: gạch đỏ kê chân sau + thành ghế trước
      '..#agm#bc#.#aag#................#ggm#.#bc#gmd#..', // 20: hai chân ghế băng trước (hở nền ở giữa!)
      '.##RRRRR##.#agm#................#gmd#.###RRRRR#.', // 21: mặt trên hai viên gạch đỏ kê chân trước
      '#ERrrrrbb#.#agm#................#gmd#.#ERrrrrbb#', // 22: thân gạch đỏ sáng trái tối phải
      '#rbbbbbbc#.#agm#................#gmd#.#rbbbbbbc#', // 23: mặt đứng viên gạch đỏ
      '#rbbccccc#.#gmd#................#gdd#.#rbbccccc#', // 24: chân ghế băng trước & đáy gạch
      '.#########..####................####...#########', // 25: toàn bộ chân chạm hàng đáy y=25
    ];
    return drawMatrix('ban_dai', 48, 26, rows, C);
  },
});

// ============================================================================
// 5. coc_trau.xong.png (24 × 32)
// Nền từ ảnh PixelLab coc_trau.goc.png, giữ cọc, tay gỗ và chuông loe;
// thêm rỉ xanh mép phải chuông (tre 1..3), vết sứt miệng chuông, vệt bóng đầu cọc & vệt mòn sáng thân cọc;
// dọn bó cỏ liền nét chéo, có lạt buộc giữa, viền kín, đáy chạm hàng cuối vững.
// Dải màu: Gỗ tối (D), thóc (Y), tre tươi (T), tre khô (K).
// ============================================================================
ITEMS.push({
  name: 'coc_trau',
  w: 24,
  h: 32,
  draw() {
    const C = {
      A: D[3], B: D[5], C: K[0], D: D[2], E: D[1], F: Y[2], G: K[5], H: Y[0],
      I: Y[1], J: Y[3], K: K[4], L: T[1], M: T[3], N: T[4], O: T[2], P: D[4], Q: T[0],
    };
    const rows = [
      // 012345678901234567890123
      '......####.........###..', // 00: đỉnh cọc & đầu tay gỗ
      '.....#PBBP#...##.#ABBD#.', // 01: vệt bóng sáng (P,B) trên đầu cọc
      '.....#BAAD#..#KG#BBDDE#.', // 02: vệt bóng tròn đầu cọc + quai dây trên tay gỗ
      '.....#PAAD#.#A#FGDDEE#..', // 03: tay gỗ ngang chắc chắn
      '.....#EEAD#ABBD#FDE##...', // 04: hở nền phía dưới tay gỗ
      '.....#EEAD#BDDD#FD#.....', // 05
      '.....#EEAD#DDE##F#......', // 06
      '.....#A#AD#E###DC#......', // 07
      '...#ABBDAD##CH#HHIC#....', // 08: chỏm chuông đồng tách khoảng hở với cọc
      '.#ABBCEAAD#.#HHFGFF#....', // 09: thân chuông mở rộng
      '#EEEEAEEAD#.#HFFFGFO#...', // 10: bắt đầu mảng rỉ xanh (O=T[2]) ở mép phải chuông
      '#EEAEE##AD##HHFFFGFMO#..', // 11: mảng rỉ xanh (M,O) chạy dọc mép phải
      '#EEE##E#PD##HHIFFFJMO#..', // 12: VẾT MÒN SÁNG (P,B) trên thân cọc + rỉ xanh bên phải chuông
      '.###.#E#BD##HHIFFFFML#..', // 13: vết mòn sáng thân cọc + chuông loe rộng
      '.....#E#PD#.#HIFFFFJMO#.', // 14: chuông loe dần, rỉ xanh mép phải
      '.....#E#AD#.#HHIFFFFJMO#', // 15: chuông loe
      '.###.#E#AD##IFGGKFF#OMO#', // 16: vành miệng chuông sáng, có vết sứt
      '#NM###E#AD#.##CCCC#.###.', // 17: lòng chuông tối, vết sứt hở nền
      '#NMO##E#AD#....#FF#.....', // 18: quả lắc
      '#NMOM##CAD#....#GF#.....', // 19: quả lắc
      '#OMMM#GKIAD#....##......', // 20: lạt buộc giữa bó cỏ
      '#OLM#GGK#AD#............', // 21: nút lạt
      '.#LL#GKF###NM###........', // 22: bó cỏ vắt qua chân cọc
      '.#QQ#FK#NMOMMNO##.......', // 23: ngọn cỏ chéo
      '..##KFH#OMMMOOOLN##.....', // 24: ngọn cỏ chéo
      '...###.#MOLLOOLLMNM#....', // 25: ngọn cỏ chéo
      '......##LOLNOOLMNO##....', // 26: ngọn cỏ chéo
      '......#QLLOLNOLMO#NM#...', // 27: một ngọn cỏ tách ra
      '.......#QQLLOLNO#OM#....', // 28: ngọn cỏ
      '........#QQLLOL#MO#.....', // 29: đáy bó cỏ
      '........#QQQLLO##O#.....', // 30: phần áp sát đất
      '........###########.....', // 31: chạm hàng đáy
    ];
    return drawMatrix('coc_trau', 24, 32, rows, C);
  },
});

// ============================================================================
// 6. do_cu.xong.png (56 × 28)
// Lấy phương án b (kê trên hai khúc gỗ cạn rất có duyên):
// mũi đò bên phải cong vút cao hơn đuôi ít nhất 5 điểm ảnh (y=5 vs y=11), bằng gỗ cũ sẫm;
// thân đò xen ván mới sáng với ván cũ; mái chèo cán mảnh, bản chèo dẹt rộng ở đầu;
// chậu hoa dại ở mũi thấy rõ bông hoa nở.
// Dải màu: Gỗ (G), gỗ tối (D), tre tươi (T), gạch sân/ngói (B/N), thóc (Y).
// ============================================================================
ITEMS.push({
  name: 'do_cu',
  w: 56,
  h: 28,
  draw() {
    const C = {
      A: G[5], a: G[4], g: G[3], m: G[2], d: G[1], k: G[0],
      P: D[4], p: D[3], n: D[2], s: D[1], z: D[0],
      H: T[5], h: T[4], t: T[3], f: T[2], e: T[1],
      R: B[4], r: B[3], b: B[2], c: B[1],
      F: N[4], Y: Y[5], y: Y[4],
    };
    const rows = [
      // 01234567890123456789012345678901234567890123456789012345
      '.....######.............................................', // 00: đầu bản mái chèo dẹt rộng
      '....#AAaagg#............................................', // 01: bản mái chèo rộng phẳng (không tròn như thìa)
      '....#AAaaggm#...........................................', // 02: sống dọc bản chèo
      '.....#Aaaggmd#...........................###..###.......', // 03: đỉnh hai bông hoa dại ở mũi đò
      '......#aaggmmd#.........................#FYF##yYy#......', // 04: cánh hoa đỏ F + nhụy vàng Y nổi bật
      '.......##aggmd#........................#HhFhhtthHh#..##.', // 05: MŨI ĐÒ PHẢI CONG VÚT CAO TỚI y=5!
      '.........##am#.........................#hhttttfftf#.#ns#', // 06: CÁN CHÈO MẢNH 2px + mũi đò gỗ cũ sẫm vút lên
      '..........#am#..........................##tfffee##.#zns#', // 07: cán chèo mảnh nghiêng + miệng chậu hoa
      '...........#am#..........................#RRrrbb#.#zzns#', // 08: thân chậu đất nung + thành mũi cong vút
      '............#am#.........................#Rrbbcc##szzns#', // 09: mũi đò gỗ cũ sẫm vút cao hẳn
      '.............#am#######.....#######......#rbbcc##sszzs#.', // 10: hai ván ngang ngồi bắt đầu + mũi đò sẫm
      '.###..........#am##PPpp#####AAAAaa########cccc##ssszzs#.', // 11: ĐUÔI ĐÒ TRÁI thấp ở y=11 (mũi cao hơn 6px!)
      '#Aa##########.#am#Pppnn#zzz#AAAaag#zzzzzz######sssszzs#.', // 12: lòng đò sâu tối + 1 ván cũ sẫm, 1 ván mới sáng
      '#Aag#zzzzzzzz##gm#ppnnn#zsz#aagggm#zzzzsszzzz#snnnzzzs#.', // 13: bóng ván ngồi đổ xuống lòng đò
      '#agm#zzzzssss##m#snnnnp#zss#agggmm#zzsssssss#snnnnzzs#..', // 14: mũi phải gỗ cũ sẫm đối lập thân đò
      '.#gmmd#aaaaag###sssnnn######ddmmmm#########sssnnnnzzs#..', // 15: mép mạn đò trước liền mạch
      '.#mddd#AAaaAAAA#nnnnnnpp#AAAAaaaaAAAAaaaa#ssssnnnnzs#...', // 16: VÁN MỚI SÁNG AA xen kẽ ván cũ sẫm nn!
      '..#ddd#aagggggg#nnnnnnnn#aggggggggggggaaa#ssssnnnsz#....', // 17: đường ghép ván ngang
      '...#dd#gggggggm#ssssnnnn#gggggggggggggggm#snnnnnnzz#....', // 18: tầng ván giữa
      '....##dssssssnn#AAaaaaAAAA#pppppppppppppppppppp#zz#.....', // 19: tấm ván vá mới sáng giữa mảng gỗ cũ
      '.....#zssssssss#mmgggggaaa#nnnnnnnnnnnnnnnnnnnn#z#......', // 20: bo cong bầu đò
      '......#zzzzsssss#ddmmmmmmm#ssssssssssssssssssnn##.......', // 21: bầu đáy đò cũ
      '.......#zzzzsssssssssssssssssssssssssssssssss##.........', // 22: sống đáy đò đặt trên 2 khúc gỗ kê cạn
      '.........####################################...........', // 23: mép dưới đáy đò hở thoáng nền cỏ ở giữa!
      '...........##AAa##.................##AAa##..............', // 24: hai khúc gỗ kê cạn
      '..........#Aagmmd#.................#Aagmmd#.............', // 25: thân khúc gỗ sáng trên trái
      '..........#gmdddd#.................#gmdddd#.............', // 26: bóng dưới khúc gỗ kê
      '..........########.................########.............', // 27: chạm hàng đáy y=27
    ];
    return drawMatrix('do_cu', 56, 28, rows, C);
  },
});

// ============================================================================
// 7. chan_com.xong.png (32 × 32)
// Làm lại phá hoàn toàn dáng hộp cho bóng đen:
// thân chạn tre hai tầng hẹp 20 cột (x=1..20), trần phẳng, trên nóc chỉ một lồng bàn vòm có núm;
// bốn chân cao 7 hàng (y=24..30) hở nền rộng, kê trong bốn bát khác kiểu;
// cánh lưới bên phải mở hẳn 8 cột (x=23..30), có khe nền trong suốt (x=21..22) giữa cánh và thân trừ hai bản lề;
// tầng trên có chồng ba bát hình thang ngửa miệng bầu dục rõ viền tối ngăn cách & ống đũa;
// tầng dưới có một bát cơm đầy úp bát khác lên (không để mảng trắng vuông).
// Dải màu: Tre khô (K), vữa (V), gỗ (G), gạch sân (B), đá (S).
// ============================================================================
ITEMS.push({
  name: 'chan_com',
  w: 32,
  h: 32,
  draw() {
    const C = {
      A: K[5], a: K[4], k: K[3], m: K[2], d: K[1], n: K[0],
      g: G[3], b: G[2], c: G[1], z: G[0],
      W: V[5], w: V[4], v: V[3], u: V[2], q: V[1],
      R: B[4], r: B[3], e: B[2], f: B[1],
      P: S[4], p: S[3], s: S[2], t: S[1],
    };
    return drawMatrix('chan_com', 32, 32, [
      // 01234567890123456789012345678901
      '.........####...................', // 00: núm tròn trên đỉnh lồng bàn vòm
      '.......##AAak##.................', // 01: chóp vòm lồng bàn tre đan trên nóc phẳng
      '.....##Aa#k#k#m##...............', // 02: mắt đan lồng bàn (chỉ duy nhất lồng bàn trên nóc!)
      '....#Aa#k#k#k#k#m#..............', // 03: vòm cong tròn rõ bóng đen
      '...#a#k#m#m#m#m#m#d#............', // 04: mép đáy lồng bàn
      '.##Aakmmddddmmmmddmm##..........', // 05: trần phẳng mặt trên chạn (rộng 20 cột: x=1..20)
      '.#AAAAAAAAAAAAAAAAAA#...........', // 06: gờ trước nóc chạn
      '.#akkkkkkkkkkkkkkkmd#...........', // 07: xà trên khung chạn
      '.#ak#zzczzzzzzzz#g###..########.', // 08: đỉnh cánh lưới mở 8 cột (x=23..30), khe hở x=21..22!
      '.#ak#z#WWwwvv##z#b#d#..#AAaaam#.', // 09: bát 1 (miệng bầu dục sáng #WWwwvv#) + đầu đũa + cánh mở
      '.#ak#zz#wvvvq##g#g#d####a#m#a##.', // 10: BẢN LỀ TRÊN nối thân & cánh mở! + thân hình thang bát 1
      '.#am#z#WWwwvv#z#Aak##..#a#a#m##.', // 11: bát 2 (viền tối ngăn cách rõ) + ống đũa tre + lưới cánh mở
      '.#md#zz#wvvvq#z#akm##..#m#m#a##.', // 12: thân hình thang bát 2 + thân ống đũa
      '.#Ak#z#WWwwvv#z#amd##..#a#a#m##.', // 13: bát 3 (miệng bầu dục rõ từng chiếc!) + ống đũa
      '.#ak#zz#vvuu#zz#mdd##..#a#m#a##.', // 14: chân hình thang bát 3 trên đợt giữa + lưới cánh mở
      '.#AAAAAAAAAAAAAAAAAA#..#k#a#m##.', // 15: đợt ngăn giữa hai tầng + khe hở nền trong suốt x=21..22!
      '.#kkkkkkkkkkkkkkkkmd#..#a#m#a##.', // 16: thành đợt giữa + lưới cánh mở
      '.#ak#zzzz###zzzzzz#d#..#m#a#m##.', // 17: tầng dưới: núm chân của bát úp trên
      '.#am#zz##WWwwv##zz#d#..#a#m#a##.', // 18: BÁT ÚP NGƯỢC hình thang úp trên bát cơm đầy
      '.#md#z#WWwwwwvvv#z#d#..#a#a#m##.', // 19: đường miệng hai bát úp khít nhau
      '.#Ak#z#qqvvvvvvq#z#d####k#m#a##.', // 20: BẢN LỀ DƯỚI nối thân & cánh mở! + viền tối giữa 2 bát
      '.#ak#zz#WWwwwvv#zz#d#..#a#k#m##.', // 21: bát cơm đầy hình thang bên dưới
      '.#ak#zzz#vvvuu#zzz#d#..#mddddd#.', // 22: đáy bát cơm + khung đáy cánh mở
      '.#AAAAAAAAAAAAAAAAAA#..########.', // 23: đáy khung chạn (cánh mở tách bạch hoàn toàn!)
      '.#kkkkkkkkkkkkkkkkmd#...........', // 24: bắt đầu 4 CHÂN CAO 7 HÀNG (y=24..30) hở nền rộng!
      '.#md#.#dm#..#dm#.#md#...........', // 25: 4 chân cao thoáng rõ trên bóng đen
      '.#Ak#.#dm#..#dm#.#Ak#...........', // 26: khe nền trong suốt rộng giữa 4 chân
      '.#ak#.#dm#..#dm#.#ak#...........', // 27: thân chân cao 7 hàng
      '.#ak##Rr##..##Pp##ak#...........', // 28: 2 bát sau (đỏ đất nung Rr & xám đá Pp)
      '##ak#Rree#..#Ppst#ak##..........', // 29: 2 bát trước bắt đầu lộ (sứ trắng W & men nâu g)
      '#W#k#W#ff#..#pst#g#k#g#.........', // 30: bốn bát kê chân 4 kiểu khác nhau rõ rệt
      '.#####...........#####..........', // 31: chân chạm hàng đáy y=31
    ], C);
  },
});

// ============================================================================
// 8. bang_cau_doi.xong.png (40 × 32)
// Lấy phương án b: bỏ hẳn tấm vách tối phía sau để nền trong suốt nhìn xuyên qua được;
// hai vế câu đối giấy đỏ treo rời dưới xà, lệch cao thấp; giữa là bàn con đứng rời đặt nghiên mực
// và cây bút lông gác ngang; mái ngói đỏ có hai đầu vểnh cong hơn và một viên ngói khác màu.
// Dải màu: Gỗ (G), mái ngói (N), gỗ tối (D), vữa (V), đá (S - viên ngói khác màu).
// ============================================================================
ITEMS.push({
  name: 'bang_cau_doi',
  w: 40,
  h: 32,
  draw() {
    const C = {
      E: N[5], R: N[4], r: N[3], b: N[2], c: N[1], q: N[0],
      W: V[5], w: V[4], v: V[3], u: V[2],
      A: G[5], a: G[4], g: G[3], m: G[2], d: G[1], k: G[0],
      S: D[4], s: D[3], n: D[2], p: D[1], z: D[0],
      T: S[4], t: S[3],
    };
    return drawMatrix('bang_cau_doi', 40, 32, [
      // 0123456789012345678901234567890123456789
      '.........######################.........', // 00: bờ nóc
      '......###WWWWWWWWWWWWWWWWwwvvvv###......', // 01: gờ vữa trắng
      '.....#WWuuuuuuuuuuuuuuuuuuuuuuuuuv#.....', // 02: bóng dưới bờ nóc
      '....#ERr#ERr#ERr#ERr#ERr#Rrb#Rrb#Rb#....', // 03: hàng ngói 1
      '##.#ERrb#ERrb#Rrb#Rrb#Rrb#TTt#rbc#bc#.##', // 04: HAI ĐẦU MÁI CONG VỂNH RÕ + 1 viên ngói xám khác màu TTt!
      '#W##Rrbc#Rrbc#Rrb#Rrb#rbc#Ttt#bcq#bc##v#', // 05: đầu đao mái ngói vểnh cong hai bên
      '.###Rrbcc#rbcc#rbc#rbc#bcq#bcq#cqq#c###.', // 06: sườn mái ngói đỏ
      '..##qqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqq##..', // 07: bóng dưới diềm mái
      '....################################....', // 08: xà gỗ ngang đỡ mái
      '....#AAAaggggggggggggggggggggggmmdm#....', // 09: mặt xà gỗ
      '....#agm#................#AAAAAa#gmd#...', // 10: NỀN TRONG SUỐT NHÌN XUYÊN QUA! Vế phải treo cao hơn 2px
      '....#agm#................#Rrrrrb#gmd#...', // 11: khoảng trống trong suốt hoàn toàn giữa hai vế & hai cột
      '....#agm#.#AAAAAa#.......#Rrzrrb#gmd#...', // 12: vế trái treo THẤP HƠN 2px, tách rời khỏi cột trái!
      '....#agm#.#Rrrrrb#.......#Rrzzrb#gmd#...', // 13: nét mực trừu tượng vế phải
      '....#agm#.#Rrzrrb#.......#Rrrrrb#gmd#...', // 14: nét mực trừu tượng vế trái (không giống chữ thật)
      '....#agm#.#Rrzzrb#.......#Rzzrrb#gmd#...', // 15: khoảng không trong suốt phía trên bàn nghiên
      '....#agm#.#Rrrrrb#.#####.#Rrzzrb#gmd#...', // 16: nét mực + đỉnh bút lông nổi lên nền trong suốt!
      '....#agm#.#Rzzrrb##W#gaAA#Rrrrrb#gmd#...', // 17: CÂY BÚT LÔNG GÁC NGANG NGHIÊN (ngòi W trái, cán AA phải)
      '....#agm#.#Rrzzrb###z#nsS#Rrzrrb#gmd#...', // 18: đầu bút gác trên miệng nghiên mực đen
      '....#agm#.#Rrrrrb##znzzzS#Rrzzrb#gmd#...', // 19: lòng nghiên mực đen bóng
      '....#agm#.#Rrzrrb##pnnnns#Rrrrrb#gmd#...', // 20: đáy nghiên mực đặt trên bàn con
      '....#agm#.#Rrzzrb#AAAAAAA#Rrzrrb#gmd#...', // 21: mặt BÀN CON đứng giữa (tách thoáng với 2 cột!)
      '....#agm#.#Rrrrrb#aggggmm#Rrrrrb#gmd#...', // 22: mặt bàn con
      '....#agm#.#Rrzrrb#ddddddm#ggggmd#gmd#...', // 23: đáy vế phải (cao hơn vế trái 2px)
      '....#agm#.#Rrrrrb##am#md#########gmd#...', // 24: hai chân bàn con hở nền ở giữa!
      '....#agm#.#ggggmd#.#m#md#.......#gmd#...', // 25: đáy vế trái treo rời trong không khí!
      '....#agm#.########.#m#md#.......#gmd#...', // 26: khoảng hở rộng dưới vế trái & vế phải
      '....#agm#..........#m#md#.......#gmd#...', // 27: chân bàn con & hai cột khung thoáng đẹp
      '....#agm#..........#m#dd#.......#gmd#...', // 28: chân bàn con
      '...##agm##.........#d#dd#......##gmd##..', // 29: vai đế gỗ hai cột
      '..#AAaggmd#........#d#dd#.....#AAaggmd#.', // 30: đế gỗ cột + chân bàn con
      '..#########........##.##......#########.', // 31: chạm hàng đáy y=31, nền nhìn xuyên qua!
    ], C);
  },
});

// ============================================================================
// 9. noi_com_chung.xong.png (32 × 30)
// Nền từ ảnh PixelLab noi_com_chung.goc.png, giữ dáng nồi, vung, núm & ánh sáng;
// nâng nhẹ mép phải vung hé lộ khe tối + hai làn hơi mảnh vữa bậc 4..5 uốn chữ S dính liền mép vung;
// thêm than hồng (gạch 3..4, thóc 4..5) giữa các ông đầu rau hắt sáng lên 2 hàng đáy nồi;
// bên phải sửa thành chồng 3 bát cao thấp không đều rõ từng miệng bát & ống đũa nhô đầu đũa; viền ngoài kín.
// Dải màu: Thóc (Y), đá (S), gạch sân (B), vữa (V), tre khô (K), gỗ (G).
// ============================================================================
ITEMS.push({
  name: 'noi_com_chung',
  w: 32,
  h: 30,
  draw() {
    const C = {
      A: Y[1], B: Y[2], C: Y[4], D: B[1], E: B[0], F: S[2], G: Y[5], H: Y[0],
      I: Y[3], J: S[0], K: B[2], L: S[3], M: S[1], N: V[5], O: S[4], P: S[5],
      Q: B[3], R: B[4], W: V[4], w: V[4], v: V[3], u: V[2],
      T: K[4], t: K[3], p: K[2], n: K[1], g: G[3], b: G[2],
    };
    return drawMatrix('noi_com_chung', 32, 30, [
      // 01234567890123456789012345678901
      '...................N....W.......', // 00: đầu hai làn hơi mảnh uốn chữ S (vữa 5 & 4)
      '..................NW...W........', // 01: cong trái chữ S
      '...................N....W.......', // 02: lượn sang phải chữ S
      '....................N....W......', // 03: bụng chữ S
      '...................NW...W.......', // 04: uốn lại sát khe vung hé
      '............#AAA#..N...W........', // 05: núm vung đồng + hai làn hơi cao 7..8px
      '...........#BAAAA#..N.W#........', // 06: mép phải vung nhấc lên dính liền 2 làn hơi
      '..........##CAAAB##N#W##........', // 07: khe tối mở dưới mép phải vung hé!
      '..#BD#D#AAA#EEE####EE###........', // 08: vành miệng nồi + quai trái (giữ nguyên dáng gốc)
      '.#CD#A#BBBBAEEEE#DDDDD#D#.......', // 09: bầu nồi đồng tròn bè + viền kín
      '.#B#B#ABGGBBBDDDDDDDDDD#D#......', // 10: ánh sáng vệt bậc 5 (GG) giữ nguyên từ ảnh gốc
      '..#CB#ABGGBBBAAAAADDDDD#A#......', // 11
      '...#B#ABBBBBBAAAAAADDDD#A#..#g#.', // 12: đầu đũa nhô lên trên ống đũa
      '....#B#AABBBAAAAAAAHDD#A#B##b#g#', // 13: 2-3 đầu đũa gỗ nhô cao rõ nét
      '....#EGB#AAAAAAAAADD#BBD#B##g#b#', // 14: cổ ống đũa tre
      '....#DDEGBB#######BBB###BD#####.', // 15: miệng ống đũa tre viền kín
      '....#DHDDEECCCCCCCE#DAIAD##Ttp#.', // 16: bầu nồi + thân ống đũa
      '....#DHHHDDDDDDDDDD#######TTtp#.', // 17: bầu đáy nồi + ống đũa
      '....#DHHHHHHHHHHHHDDEEEE###Ttp#.', // 18: 2 hàng đáy nồi bắt đầu nhận ánh than hồng hắt lên
      '...#J#KQQQHHHHHHHQQQKEE#J##Ttp#.', // 19: ÁNH THAN HỒNG (Q=gạch3, R=gạch4) hắt sáng đáy nồi!
      '..#LLJ#QRCQQQHHQQCRQQE#JJJ#ttp#.', // 20: đáy nồi ấm rực ánh than hồng (hàng 2) + ống đũa
      '..#LLLJ#RCGRQKKQRGCRQ#MLLJ##pp#.', // 21: THAN HỒNG (Q,R,C,G) rực rỡ giữa ba ông đầu rau!
      '..#LMMJJ#QRCG##GCRQ#KMMMJJ#NNW##', // 22: bát trên cùng (bát 1) hơi nghiêng lệch trái
      '..#MMMJ#DQRCCGGCCRQ#MJJJJ#Nwwvu#', // 23: thân bát 1 + than hồng giữa các ông đầu rau
      '...####K#QRR#JJ#RRQ#KKJ###uuu##.', // 24: viền miệng bát 1 ngăn cách rõ với bát 2!
      '......#KD##LLLLLJ##DK#NNNWwww#..', // 25: bát 2 rộng hơn nhô sang phải (cao thấp không đều!)
      '.......##.#LMMMJJ#.##Nwwvvvuu#..', // 26: thân bát 2 + viền tối ngăn bát 3
      '..........#MMMMJJ#..#NNNNWWww#..', // 27: bát 3 dưới cùng
      '...........######...#Nwwvvvuu#..', // 28: đáy bát 3 + chân ông đầu rau giữa
      '....................##########..', // 29: chạm hàng đáy y=29, viền ngoài kín hoàn toàn!
    ], C);
  },
});

// ---- Vẽ, lưu chín tệp PNG và tự kiểm tra nghiêm ngặt ----
function countComponents(p) {
  const seen = new Uint8Array(p.w * p.h);
  const sizes = [];
  for (let y = 0; y < p.h; y++) {
    for (let x = 0; x < p.w; x++) {
      const idx = y * p.w + x;
      if (seen[idx] || !p.get(x, y)) continue;
      let count = 0;
      const q = [[x, y]];
      seen[idx] = 1;
      while (q.length) {
        const [cx, cy] = q.pop();
        count++;
        for (let dy = -1; dy <= 1; dy++) {
          for (let dx = -1; dx <= 1; dx++) {
            if (!dx && !dy) continue;
            const nx = cx + dx, ny = cy + dy;
            if (nx < 0 || ny < 0 || nx >= p.w || ny >= p.h) continue;
            const ni = ny * p.w + nx;
            if (!seen[ni] && p.get(nx, ny)) { seen[ni] = 1; q.push([nx, ny]); }
          }
        }
      }
      sizes.push(count);
    }
  }
  return sizes;
}

function silhouette(pic) {
  const s = new P(pic.w, pic.h);
  for (let y = 0; y < pic.h; y++) {
    for (let x = 0; x < pic.w; x++) {
      if (pic.get(x, y)) s.set(x, y, O);
    }
  }
  return s;
}

function verifyPic(label, pic, w, h) {
  if (pic.w !== w || pic.h !== h) {
    throw new Error(`${label}: kích thước ${pic.w}x${pic.h}, cần ${w}x${h}`);
  }
  let badAlpha = 0;
  for (let i = 3; i < pic.d.length; i += 4) if (pic.d[i] !== 0 && pic.d[i] !== 255) badAlpha++;
  const badColors = [...pic.colors().keys()].filter(c => !ALLOWED.has(c));
  const box = pic.box();
  let bottomPixels = 0;
  for (let x = 0; x < pic.w; x++) if (pic.get(x, pic.h - 1)) bottomPixels++;
  const comps = countComponents(pic);
  const stray = comps.filter(n => n <= 2).length;
  console.log(
    `${label}: ${pic.w}x${pic.h}, ` +
    `khung=[${box.x}..${box.x + box.w - 1}, ${box.y}..${box.y + box.h - 1}], ` +
    `đáy=${bottomPixels}px, màu=${pic.colors().size}, mảnh=${comps.join('+')}, ` +
    `alphaSai=${badAlpha}, màuLạ=${badColors.join(',') || 'không'}`
  );
  if (badAlpha || badColors.length || !bottomPixels || stray) {
    throw new Error(`${label}: không đạt kiểm tra tự động`);
  }
}

const chosen = new Map();
for (const item of ITEMS) {
  const pic = item.draw();
  verifyPic(`${item.name}.xong.png`, pic, item.w, item.h);
  chosen.set(item.name, pic);
}

if (MODE_BONG) {
  // Xuất art_src/tam/bong.png: chín bóng đen phóng 2 lần và 6 lần trên ô vuông cam hoàng hôn #DE9A72,
  // không ghi gì vào game/art.
  const ORANGE = B[4]; // #DE9A72
  const GRID = [
    ['den_con_co', 'o_ga_cham', 'gian_dieu'],
    ['ban_dai', 'coc_trau', 'do_cu'],
    ['chan_com', 'bang_cau_doi', 'noi_com_chung'],
  ];
  const BOX6 = 360; // ô vuông 60×60 phóng 6 lần
  const BOX2 = 120; // ô vuông 60×60 phóng 2 lần
  const PAD = 32;
  const GAP_S = 14;
  const GAP_X = 36;
  const GAP_Y = 36;
  const CELL_H = BOX6 + GAP_S + BOX2;
  const W = PAD * 2 + BOX6 * 3 + GAP_X * 2;
  const H = PAD * 2 + CELL_H * 3 + GAP_Y * 2;
  const sheet = new P(W, H).rect(0, 0, W, H, M.go[1]);

  for (let r = 0; r < 3; r++) {
    for (let c = 0; c < 3; c++) {
      const pic = chosen.get(GRID[r][c]);
      const sil = silhouette(pic);
      const s6 = sil.scale(6);
      const s2 = sil.scale(2);
      const x0 = PAD + c * (BOX6 + GAP_X);
      const y0 = PAD + r * (CELL_H + GAP_Y);
      sheet.rect(x0, y0, BOX6, BOX6, ORANGE);
      sheet.put(s6, x0 + Math.floor((BOX6 - s6.w) / 2), y0 + Math.floor((BOX6 - s6.h) / 2));
      const x2 = x0 + Math.floor((BOX6 - BOX2) / 2);
      const y2 = y0 + BOX6 + GAP_S;
      sheet.rect(x2, y2, BOX2, BOX2, ORANGE);
      sheet.put(s2, x2 + Math.floor((BOX2 - s2.w) / 2), y2 + Math.floor((BOX2 - s2.h) / 2));
    }
  }

  fs.mkdirSync(TAM_DIR, { recursive: true });
  sheet.save(path.join(TAM_DIR, 'bong.png'));
  console.log(`Đã ghi art_src/tam/bong.png (${W}x${H}, không ghi vào game/art).`);
} else {
  for (const item of ITEMS) {
    chosen.get(item.name).save(path.join(ART_DIR, `${item.name}.xong.png`));
  }

  // Ghép ảnh xem thử phóng 6 lần trên nền cỏ #9CBC50 cạnh 3 hình mẫu (đủ cả nóc nhà mẫu).
  const loadRef = n => P.load(path.join(ART_DIR, n + '.png'));
  const chum = loadRef('chum_nuoc.xong');
  const quan = loadRef('quan_nuoc.xong');
  const chuong = loadRef('chuong_ga.xong');

  const refH = Math.max(chum.h, quan.h, chuong.h);
  const y0 = 8 + refH;
  const y1 = y0 + 10 + 32;
  const y2 = y1 + 10 + 32;
  const y3 = y2 + 10 + 32;
  const W = Math.max(166, 10 + chum.w + 10 + quan.w + 10 + chuong.w + 10);
  const H = y3 + 10;
  const view = new P(W, H).rect(0, 0, W, H, M.co[3]);

  const qx = 10 + chum.w + 10;
  const cx = qx + quan.w + 10;
  view.put(chum, 10, y0 - chum.h);
  view.put(quan, qx, y0 - quan.h);
  view.put(chuong, cx, y0 - chuong.h);

  view.put(chosen.get('den_con_co'), 10, y1 - 32);
  view.put(chosen.get('o_ga_cham'), 46, y1 - 28);
  view.put(chosen.get('gian_dieu'), 92, y1 - 32);

  view.put(chosen.get('ban_dai'), 8, y2 - 26);
  view.put(chosen.get('coc_trau'), 66, y2 - 32);
  view.put(chosen.get('do_cu'), 100, y2 - 28);

  view.put(chosen.get('chan_com'), 12, y3 - 32);
  view.put(chosen.get('bang_cau_doi'), 58, y3 - 32);
  view.put(chosen.get('noi_com_chung'), 114, y3 - 30);

  fs.mkdirSync(XEM_DIR, { recursive: true });
  view.scale(6).save(path.join(XEM_DIR, 'viec_chung.png'));
  console.log(`Đã ghi 9 tệp PNG và art_src/xem_thu/viec_chung.png (${W * 6}x${H * 6}).`);
}
