"""Vẽ game/art/san_phoi.xong.png (64 x 48) từng điểm ảnh bằng Pillow.

Theo đề bài art_src/de_bai/san_phoi.xong.md:
- Gạch bát vuông 5x5 xếp thẳng hàng thẳng cột, mạch mảnh tương phản thấp, màu dịu ấm.
- Gờ viền thấp 1-2 px, mòn và có chỗ sứt; không mặt đứng, không dải tối ở đáy, không viền đen quanh sân.
- Mép bo góc, lẹm mềm ăn vào đất kiểu duong_dat.png, ngoài trong suốt, vài búi cỏ lấn vào.
- Dấu phơi thóc chỉ ở rìa: luống thóc cào mảnh, một cào tre và một nong có viền 1 px #2A1A12.
- Giữa sân thoáng: ít nhất x 10..53, y 10..37 chỉ có gạch.
"""

from pathlib import Path
from PIL import Image

W, H = 64, 48


def hx(code: str) -> tuple[int, int, int, int]:
    code = code.lstrip("#")
    return (int(code[0:2], 16), int(code[2:4], 16), int(code[4:6], 16), 255)


TRANSPARENT = (0, 0, 0, 0)

# Bảng màu đúng đề bài (chỉ dùng các màu này, alpha 0 hoặc 255)
# Gạch
G2 = hx("#A5553A")
G3 = hx("#C47450")
G4 = hx("#DE9A72")
G5 = hx("#F0BE98")

# Đất
D0 = hx("#8A5836")
D1 = hx("#B0733F")
D2 = hx("#CC8B50")
D3 = hx("#E0A462")
D4 = hx("#EDBB7E")
D5 = hx("#F8D7A4")

# Thóc
T0 = hx("#8C5A20")
T1 = hx("#BC8428")
T2 = hx("#DDAA38")
T3 = hx("#F2CB58")
T4 = hx("#FBE48C")

# Tre khô
B0 = hx("#4B3218")
B1 = hx("#77542A")
B2 = hx("#A67B3C")
B3 = hx("#CDA254")
B4 = hx("#E9C87C")

# Cỏ
C1 = hx("#6A903B")
C2 = hx("#87AA46")
C3 = hx("#9CBC50")
C4 = hx("#B4CE64")

# Viền đồ vật đứng trên sân
O = hx("#2A1A12")

BRICK_PALETTE = {G2, G3, G4, G5}
ALLOWED_COLORS = {
    TRANSPARENT,
    G2, G3, G4, G5,
    D0, D1, D2, D3, D4, D5,
    T0, T1, T2, T3, T4,
    B0, B1, B2, B3, B4,
    C1, C2, C3, C4,
    O,
}

# Tông màu 7 hàng x 9 cột gạch bát (phân bố tự nhiên kiểu nung lò, không lặp ô bàn cờ)
# '4': gạch chính dịu ấm, '5': viên phơi nắng sáng nhẹ 1 nấc, '3': viên sẫm ấm nhẹ 1 nấc
BRICK_TONES = [
    "445434454",
    "454444344",
    "344544443",
    "443445434",
    "454434444",
    "344444543",
    "443454444",
]

# Các viên '4' có chút ánh sáng góc trên trái (không rải đều mọi viên để đỡ cứng)
SUNLIT_CORNER_TILES = {
    (0, 1), (0, 5),
    (1, 0), (1, 3), (1, 7),
    (2, 2), (2, 5),
    (3, 1), (3, 4), (3, 8),
    (4, 3), (4, 6),
    (5, 2), (5, 5),
    (6, 1), (6, 6),
}

# Vài vết nứt mảnh trên gạch (tọa độ (r, c): danh sách (lx, ly) màu gạch sẫm 1 nấc)
HAIRLINE_CRACKS = {
    (2, 5): [(1, 2), (2, 3), (3, 3)],
    (4, 2): [(3, 1), (2, 2), (2, 3)],
    (5, 7): [(1, 1), (2, 1)],
}

# Các giao điểm mạch hơi sẫm xuống G2 để lưới gạch có chiều sâu tự nhiên
AGED_JUNCTIONS = {
    (1, 2), (1, 5), (2, 3), (2, 6), (3, 1), (3, 4), (4, 2), (4, 6), (5, 3), (5, 5),
}

# Vệt thóc đã cào thành luống mảnh ở rìa trên (y = 4..9, x = 7..42; hoàn toàn y <= 9)
TOP_FURROWS = [
    "...3443443234434432.3443432..332....",
    ".2322122111221221101221211123211....",
    ".343..344343..34434432.34434433232..",
    "22212322122123221221112221221121112.",
    "343234432.344332..344332..332...332.",
    "221122110.12111...12110...11....11..",
]

# Đuôi luống thóc lượn nhẹ xuống rìa trái trên (y = 8..15, x = 5..9; hoàn toàn x <= 9)
LEFT_SWEEP = [
    ".2343",
    "23221",
    "3431.",
    "221..",
    "332..",
    "211..",
    "22...",
    "1....",
]

# Vài vệt thóc cào mảnh rơi sót ở rìa dưới trái (y = 39..42, x = 11..23; hoàn toàn y >= 39)
BOTTOM_WISPS = [
    "..3432..332..",
    ".22111.2211..",
    "2343323432...",
    "121101211....",
]

# Cào tre đặt ở rìa trái (x = 3..9, y = 18..34; hoàn toàn x <= 9, viền 1 px #2A1A12)
CAO_TRE = [
    "..OOO..",
    "..O4O..",
    "..O3O..",
    "..O4O..",
    "..O3O..",
    "..O4O..",
    "..O3O..",
    "..O4O..",
    "..O3O..",
    "..O4O..",
    "..O3O..",
    "..O4O..",
    "..O3O..",
    "OOO3OOO",
    "O44433O",
    "O32222O",
    "O1O1O1O",
    ".O.O.O.",
]

# Nong tre đan có vốc thóc ở góc dưới phải (x = 47..59, y = 38..46; hoàn toàn y >= 38, viền 1 px #2A1A12)
NONG = [
    "....OOOOO....",
    "..OO44444OO..",
    ".O443333344O.",
    ".O43GWWGG33O.",
    "O43GWYYYGG32O",
    "O43GYYYYGD32O",
    ".O32GDDDD22O.",
    ".O222222221O.",
    "..OO11111OO..",
    "....OOOOO....",
]

GRAIN_KEY = {"0": T0, "1": T1, "2": T2, "3": T3, "4": T4}
RAKE_KEY = {"O": O, "0": B0, "1": B1, "2": B2, "3": B3, "4": B4}
NONG_KEY = {
    "O": O,
    "0": B0, "1": B1, "2": B2, "3": B3, "4": B4,
    "S": T0, "D": T1, "G": T2, "Y": T3, "W": T4,
}


def in_brick_field(x: int, y: int) -> bool:
    if not (5 <= x <= 57 and 4 <= y <= 43):
        return False
    # Bo tròn bốn góc sân
    if x <= 7 and y <= 6 and (7 - x) + (6 - y) >= 3:
        return False
    if x >= 55 and y <= 6 and (x - 55) + (6 - y) >= 3:
        return False
    if x <= 7 and y >= 41 and (7 - x) + (y - 41) >= 3:
        return False
    if x >= 55 and y >= 41 and (x - 55) + (y - 41) >= 3:
        return False
    return True


def neighbors4(x: int, y: int):
    return ((x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1))


def build_masks():
    brick = {(x, y) for y in range(H) for x in range(W) if in_brick_field(x, y)}
    seam = {
        (x, y)
        for y in range(H)
        for x in range(W)
        if (x, y) not in brick and any(n in brick for n in neighbors4(x, y))
    }
    curb = {
        (x, y)
        for y in range(H)
        for x in range(W)
        if (x, y) not in brick and (x, y) not in seam and any(n in seam for n in neighbors4(x, y))
    }

    # Chỗ sứt gờ viền (lõm tự nhiên cho đất và cỏ lấn vào, tuyệt đối ngoài vùng giữa x 10..53, y 10..37)
    chipped = set()
    # 1. Rìa trên lệch phải
    for x in range(43, 47):
        chipped.add((x, 2))
    for x in (44, 45):
        chipped.add((x, 3))
    # 2. Vết sứt nhỏ rìa trên trái
    for x in (15, 16, 17):
        chipped.add((x, 2))
    # 3. Chỗ sứt rìa phải giữa
    for y in range(22, 26):
        chipped.add((59, y))
    for y in (23, 24):
        chipped.add((58, y))
    # 4. Lối mòn đi lại ở giữa cạnh dưới
    for x in (29, 30, 31):
        chipped.add((x, 45))
    # 5. Chỗ mòn nhỏ cạnh trái
    for y in (12, 13):
        chipped.add((3, y))
    # 6. Mòn góc dưới trái
    for p in ((5, 43), (6, 44), (7, 45)):
        chipped.add(p)

    full_core = brick | seam | curb
    curb -= chipped
    seam -= chipped

    # Mép đất ăn ra ngoài kiểu duong_dat.png: lẹm mềm, dày hơn ở góc bo và chỗ sứt
    ring1 = {
        (x, y)
        for y in range(H)
        for x in range(W)
        if (x, y) not in full_core and any(n in full_core for n in neighbors4(x, y))
    }

    # Lọc nhẹ ring1 để mép lẹm không phẳng băng như khung chữ nhật
    dirt = set(chipped)
    for x, y in ring1:
        # Chừa vài đoạn ngắn trên cạnh thẳng để gờ gạch chạm thẳng cỏ tự nhiên
        if y == 1 and x in (21, 22, 34, 35, 36):
            continue
        if y == 46 and x in (18, 19, 39, 40):
            continue
        if x == 2 and y in (16, 17, 29, 30):
            continue
        if x == 60 and y in (13, 14, 31, 32):
            continue
        dirt.add((x, y))

    # Thêm các thùy đất mềm ở ring2 (góc bo, lối mòn dưới, chỗ sứt) để đường biên lượn tự nhiên
    ring2_candidates = {
        (x, y)
        for y in range(1, H - 1)
        for x in range(1, W - 1)
        if (x, y) not in full_core and (x, y) not in dirt and any(n in dirt for n in neighbors4(x, y))
    }
    for x, y in ring2_candidates:
        # Bốn góc bo có viền đất ôm tròn hơn
        if (x <= 8 and y <= 6) or (x >= 54 and y <= 6) or (x <= 8 and y >= 41) or (x >= 54 and y >= 41):
            # Lượn nhẹ ở mép ngoài góc
            if (x + y) % 5 != 0:
                dirt.add((x, y))
        # Vài đoạn đất lượn nhẹ bên trái/phải
        elif x == 1 and (7 <= y <= 14 or 22 <= y <= 26 or 35 <= y <= 40):
            dirt.add((x, y))
        elif x == 61 and (7 <= y <= 11 or 20 <= y <= 26 or 35 <= y <= 41):
            dirt.add((x, y))

    # Lối mòn ở y=47 chỉ nhú mềm vài điểm nối liền y=46
    for x in (28, 29, 30, 31, 32, 13, 14, 15):
        dirt.add((x, 47))

    # Đảm bảo chỗ sứt trên seam không bị lọt vào gạch trung tâm
    return brick, seam, curb, dirt, chipped


def brick_color_at(x: int, y: int) -> tuple[int, int, int, int]:
    dx = x - 5
    dy = y - 3
    c, lx = divmod(dx, 6)
    r, ly = divmod(dy, 6)

    is_v_mortar = (lx == 5)
    is_h_mortar = (ly == 5)

    if is_v_mortar or is_h_mortar:
        # Giao điểm mạch
        if is_v_mortar and is_h_mortar:
            if (r, c) in AGED_JUNCTIONS:
                return G2
            # Nếu có viên '3' kề giao điểm thì hơi sẫm xuống G2
            for nr in (r, r + 1):
                for nc in (c, c + 1):
                    if 0 <= nr < 7 and 0 <= nc < 9 and BRICK_TONES[nr][nc] == "3":
                        return G2
            return G3

        if is_v_mortar:
            left_tone = BRICK_TONES[r][c]
            right_tone = BRICK_TONES[r][c + 1] if c + 1 < 9 else "4"
            if left_tone == "3" or right_tone == "3":
                return G2
            if (r + c) % 4 == 0 and ly in (1, 2):
                return G2
            return G3

        # is_h_mortar
        top_tone = BRICK_TONES[r][c]
        bot_tone = BRICK_TONES[r + 1][c] if r + 1 < 7 else "4"
        if top_tone == "3" or bot_tone == "3":
            return G2
        if (r + c) % 5 == 0 and lx in (2, 3):
            return G2
        return G3

    # Mặt viên gạch bát 5x5
    tone = BRICK_TONES[r][c]
    if tone == "3" and (r + c) % 2:
        tone = "4"
    cracks = HAIRLINE_CRACKS.get((r, c))
    if cracks and (lx, ly) in cracks:
        return G2 if tone == "3" else G3

    if tone == "5":
        # Viên phơi nắng sáng nhẹ: viền dưới phải hòa về G4 để không gắt
        if lx == 4 or ly == 4:
            return G4
        return G5 if lx + ly < 3 else G4

    if tone == "3":
        # Viên nung sẫm ấm 1 nấc: góc trên trái hơi bắt nắng nhẹ
        if (r + c) % 2 == 0 and ((lx == 0 and ly in (0, 1)) or (ly == 0 and lx == 1)):
            return G4
        return G3

    # Viên chính '4'
    if (r, c) in SUNLIT_CORNER_TILES:
        if (lx == 0 and ly in (0, 1)) or (ly == 0 and lx == 1):
            return G5
    return G4


def draw_sprite(
    px,
    origin_x: int,
    origin_y: int,
    rows: list[str],
    key: dict[str, tuple[int, int, int, int]],
) -> set[tuple[int, int]]:
    drawn = set()
    for dy, row in enumerate(rows):
        for dx, ch in enumerate(row):
            if ch == ".":
                continue
            x, y = origin_x + dx, origin_y + dy
            px[x, y] = key[ch]
            drawn.add((x, y))
    return drawn


def draw_grass_tufts(px) -> None:
    # Các búi cỏ nhỏ kiểu duong_dat.png lấn vào góc bo, mép đất và chỗ sứt gờ
    # Mọi tọa độ đều nằm ngoài vùng giữa (x 10..53, y 10..37)
    tufts = [
        # 1. Góc trên trái: lấn nhẹ vào góc bo
        (3, 4, C1), (4, 4, C2), (5, 4, C1),
        (3, 3, C2), (4, 3, C4), (5, 3, C2), (6, 3, C3),
        (4, 2, C4), (6, 2, C4),
        # 2. Chỗ sứt nhỏ rìa trên trái
        (15, 2, C1), (16, 2, C2), (17, 2, C1),
        (15, 1, C2), (16, 1, C4), (17, 1, C3),
        (16, 0, C4),
        # 3. Chỗ sứt rìa trên phải: bụi cỏ chen vào mạch sứt
        (43, 3, C1), (44, 3, C2), (45, 3, C1),
        (43, 2, C2), (44, 2, C3), (45, 2, C2), (46, 2, C1),
        (44, 1, C4), (45, 1, C4),
        # 4. Góc trên phải
        (57, 3, C1), (58, 3, C2), (59, 3, C1),
        (58, 2, C3), (59, 2, C4), (60, 2, C2),
        (59, 1, C4),
        # 5. Mép trái trên (chỗ gờ mòn)
        (2, 13, C1), (3, 13, C2), (4, 13, C1),
        (2, 12, C3), (3, 12, C4),
        (3, 11, C4),
        # 6. Chỗ sứt rìa phải giữa: cỏ lấn nhẹ 1 px vào gờ
        (58, 24, C1), (59, 24, C2), (60, 24, C1),
        (58, 23, C2), (59, 23, C4), (60, 23, C3), (61, 23, C2),
        (59, 22, C4), (61, 22, C4),
        # 7. Góc dưới trái: búi cỏ tươi ôm góc bo
        (3, 44, C1), (4, 44, C2), (5, 44, C1), (6, 44, C2),
        (3, 43, C2), (4, 43, C4), (5, 43, C3), (6, 43, C4),
        (4, 42, C4), (6, 45, C1), (7, 45, C2), (7, 44, C4),
        # 8. Chút cỏ lẻ ven rìa dưới trái và góc dưới phải
        (20, 46, C1), (21, 46, C2), (20, 45, C3), (21, 45, C4),
        (60, 43, C1), (61, 43, C2), (60, 42, C3), (61, 42, C4),
    ]
    for x, y, col in tufts:
        px[x, y] = col


def render() -> Image.Image:
    img = Image.new("RGBA", (W, H), TRANSPARENT)
    px = img.load()

    brick, seam, curb, dirt, chipped = build_masks()

    # 1. Nền đất quanh sân kiểu duong_dat.png (vẽ trước để gờ và gạch nằm gọn bên trên)
    solid = brick | seam | curb | dirt
    for x, y in dirt:
        is_outer = any(
            not (0 <= nx < W and 0 <= ny < H) or (nx, ny) not in solid
            for nx, ny in neighbors4(x, y)
        )
        if (x, y) in chipped:
            # Đất nén lấp chỗ sứt gờ
            px[x, y] = D3 if (x + y) % 3 else D2
        elif is_outer:
            # Mép ngoài cùng tiếp giáp cỏ: dịu ấm, bên trên/trái sáng hơn bên dưới/phải
            if y <= 5 or x <= 4:
                px[x, y] = D2 if (x + y) % 4 else D1
            else:
                px[x, y] = D1 if (x + y) % 3 else D2
        else:
            # Đất nén bên trong mép: gần lối đi trước sân hơi sáng bụi D4
            if y >= 45 and 26 <= x <= 34 and (x + y) % 2 == 0:
                px[x, y] = D4
            elif (x <= 5 or y <= 4) and (x * 3 + y) % 5 == 0:
                px[x, y] = D4
            elif (x * 5 + y * 3) % 7 == 0:
                px[x, y] = D2
            else:
                px[x, y] = D3

    # 2. Lòng sân gạch bát vuông thẳng hàng thẳng cột
    for x, y in brick:
        px[x, y] = brick_color_at(x, y)

    # 3. Mạch ngăn giữa lòng sân và gờ viền (mảnh, tương phản thấp, không tạo bóng tối ở đáy)
    for x, y in seam:
        # Lối mòn trước sân làm mạch hơi phai sáng
        if y == 44 and 27 <= x <= 33:
            px[x, y] = G4 if x % 2 == 0 else G3
        elif (x + y) % 9 == 0:
            px[x, y] = G2
        else:
            px[x, y] = G3

    # 4. Gờ viền thấp 1-2 px (mòn, ngắt mạch từng viên, sáng trên-trái, không dải tối ở đáy)
    for x, y in curb:
        is_top = y <= 3
        is_left = x <= 4
        is_bot = y >= 44
        is_right = x >= 58

        # Mạch ngắt giữa các viên gạch viền
        joint = (
            ((is_top or is_bot) and (x - 5) % 6 == 5)
            or ((is_left or is_right) and (y - 3) % 6 == 5)
        )
        if joint:
            px[x, y] = G3
        elif is_top or is_left:
            # Gờ phía đón nắng trên-trái
            px[x, y] = G5 if (x + y) % 3 != 0 else G4
        elif is_bot:
            # Gờ đáy giữ tông dịu ấm ngang mặt sân, tuyệt đối không làm dải tối
            if 26 <= x <= 34:
                px[x, y] = G5 if x % 3 == 0 else G4
            else:
                px[x, y] = G4 if (x + y) % 4 != 0 else G5
        else:
            # Gờ phải dịu ấm
            px[x, y] = G4 if (x + y) % 5 != 0 else G3

    # Thêm mảnh gạch gờ sứt nhỏ nằm trên nền đất sát góc dưới trái (cạnh búi cỏ, không bị đè)
    px[8, 45] = G4
    px[9, 45] = G3
    px[8, 46] = D2

    # 5. Búi cỏ lấn vào góc bo và chỗ sứt (vẽ trước đồ vật để cào/nong đè tự nhiên nếu sát mép)
    draw_grass_tufts(px)

    # 6. Vệt thóc đã cào thành luống mảnh ở rìa (không viền đen, nằm sát mặt gạch)
    draw_sprite(px, 7, 4, TOP_FURROWS, GRAIN_KEY)
    draw_sprite(px, 5, 8, LEFT_SWEEP, GRAIN_KEY)
    draw_sprite(px, 11, 39, BOTTOM_WISPS, GRAIN_KEY)

    # 7. Đồ vật đứng/đặt trên rìa sân có viền 1 px #2A1A12
    rake_pixels = draw_sprite(px, 3, 18, CAO_TRE, RAKE_KEY)
    nong_pixels = draw_sprite(px, 48, 38, NONG, NONG_KEY)

    # Tự kiểm trước khi lưu để bảo đảm đúng mọi luật của đề bài
    prop_pixels = rake_pixels | nong_pixels
    for y in range(H):
        for x in range(W):
            col = px[x, y]
            assert col[3] in (0, 255), f"Alpha không hợp lệ tại ({x}, {y}): {col}"
            assert col in ALLOWED_COLORS, f"Màu ngoài bảng tại ({x}, {y}): {col}"
            if col == O:
                assert (x, y) in prop_pixels, f"Viền đen nằm ngoài đồ vật tại ({x}, {y})"
    for y in range(10, 38):
        for x in range(10, 54):
            assert px[x, y] in BRICK_PALETTE, f"Giữa sân không thoáng tại ({x}, {y}): {px[x, y]}"

    return img


def main() -> None:
    root = Path(__file__).resolve().parents[2]
    out_path = root / "game" / "art" / "san_phoi.xong.png"
    out_path.parent.mkdir(parents=True, exist_ok=True)
    img = render()
    img.save(out_path, format="PNG")


if __name__ == "__main__":
    main()
