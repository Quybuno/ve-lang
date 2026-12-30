import math
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from kit import (
    Canvas, VIEN, CO, LA, GO, GO_TOI, THOC, VOI, TRE,
    backup_old, make_review_sheet
)

def draw_cay_da():
    w, h = 96, 100
    c = Canvas(w, h)

    # 1. Ground shadow (strictly inside x 27..68 below y 66)
    c.ground_shadow(48, 96.2, 19.5, 3.0, inner_dark=True)

    # 2. Trunk, spreading boughs, and organically sinuous separated aerial roots
    wood = Canvas(w, h)

    # Thick upper spreading main boughs (visible under canopy arch y=50..62)
    wood.quad_curve((48, 63), (36, 58), (20, 52), 7.8, 3.6, GO_TOI)
    wood.quad_curve((48, 63), (60, 58), (76, 52), 7.8, 3.6, GO_TOI)
    wood.quad_curve((46, 61), (42, 53), (37, 47), 6.2, 3.2, GO_TOI)
    wood.quad_curve((50, 61), (55, 53), (60, 47), 6.2, 3.2, GO_TOI)
    # Fill central bough crotch solidly so no stray 1px hole peeks through
    wood.ellipse(48, 59, 6.5, 4.0, GO_TOI[1])

    # Gnarled, fluted main trunk with narrower waist so aerial roots have clear daylight arches
    for y in range(58, 97):
        t = (y - 58) / 38.0
        waist = 6.5 + 1.5 * ((1.0 - t) ** 2) + 5.7 * (t ** 2.3)
        cx = 48.2 + 0.9 * math.sin(t * 2.7 - 0.3)
        x0 = int(round(cx - waist))
        x1 = int(round(cx + waist))
        canopy_shade = max(0.0, (74 - y) / 16.0) * 0.68
        for x in range(max(35, x0), min(61, x1) + 1):
            u = (x - cx) / max(1.0, waist)
            rib = math.sin(u * 8.2 + t * 2.1)
            lum = -0.52 * u + 0.34 * rib - canopy_shade
            if y > 93 and rib < -0.25 and abs(u) > 0.25:
                continue
            if lum > 0.36:
                col = GO[4]
            elif lum > 0.04:
                col = GO[3]
            elif lum > -0.28:
                col = GO[2]
            elif lum > -0.58:
                col = GO[1]
            else:
                col = GO_TOI[1]
            wood.set(x, y, col)

    # Sculpted buttress root feet spreading smoothly onto the ground (x 35..61)
    wood.quad_curve((44, 78), (40, 88), (36, 96), 4.0, 4.3, GO)
    wood.quad_curve((48, 76), (47.5, 88), (48, 97), 4.2, 4.1, GO)
    wood.quad_curve((52, 78), (56, 88), (60, 96), 3.8, 4.0, GO_TOI)

    # Organically curved, asymmetrical aerial roots (rễ phụ) — unmistakable banyan arches!
    # Left outer rooted pillar with subtle organic sway & flared anchor foot (x ~ 29..32)
    wood.quad_curve((32.5, 56), (29.2, 74), (30.5, 94.5), 2.5, 3.0, GO)
    wood.quad_curve((30.2, 88), (29.5, 92), (29.0, 95), 2.0, 2.2, GO)
    # Left inner sinuous vine-root curving to grip main buttress
    wood.quad_curve((36.0, 57), (34.2, 72), (37.5, 89), 1.8, 1.8, GO_TOI)

    # Right outer rooted pillar with graceful split near base (x ~ 63..66)
    wood.quad_curve((63.5, 56), (66.2, 73), (65.0, 94.5), 2.6, 2.8, GO_TOI)
    wood.quad_curve((65.5, 80), (63.5, 88), (62.5, 95), 1.8, 2.0, GO_TOI)
    # Right inner thin root
    wood.quad_curve((59.5, 57), (61.2, 71), (58.2, 87), 1.7, 1.6, GO_TOI)

    # Delicate asymmetrical mid-air hanging tendrils (strictly y <= 65 outside x 27..68!)
    # Slender 1px tapering filaments — NOT chunky icicles!
    wood.quad_curve((14.5, 55), (14.0, 59), (14.8, 63), 1.3, 0.7, GO)
    wood.quad_curve((21.5, 56), (22.2, 60), (21.5, 64.5), 1.4, 0.7, GO)
    wood.quad_curve((25.0, 57), (24.5, 60), (24.8, 62.5), 1.1, 0.6, GO_TOI)
    wood.quad_curve((70.5, 57), (71.2, 61), (70.4, 64.5), 1.4, 0.7, GO_TOI)
    wood.quad_curve((77.5, 55), (78.0, 58.5), (77.4, 61.5), 1.2, 0.6, GO_TOI)

    # Darken upper section of aerial roots & trunk under canopy cast shadow
    for y in range(52, 67):
        for x in range(w):
            col = wood.get(x, y)
            if col[3] == 255:
                if col == GO[4]:
                    wood.set(x, y, GO[2])
                elif col == GO[3]:
                    wood.set(x, y, GO[1])
                elif col == GO[2]:
                    wood.set(x, y, GO_TOI[1])

    c.blit(wood.outline(VIEN))

    # Subtle moss tufts nestled in lower root crevices
    for mx, my, rx, ry in [(41, 92, 2.4, 1.3), (52, 94, 2.2, 1.2), (30, 93, 1.4, 1.0)]:
        for y in range(int(my - ry - 1), int(my + ry + 2)):
            for x in range(int(mx - rx - 1), int(mx + rx + 2)):
                if ((x - mx) / rx) ** 2 + ((y - my) / ry) ** 2 <= 1.0 and wood.has(x, y):
                    c.set(x, y, LA[3] if y <= my else LA[2])

    # 3. Majestic asymmetrical wide horizontal billowing banyan canopy (y 2..61)
    canopy = Canvas(w, h)

    # Tier 0: Deep shadowed underside boughs
    under = [
        (14, 47, 12.0, 7.8, 0.5),
        (30, 51, 13.0, 7.5, 1.7),
        (48, 49, 13.5, 7.0, 2.2),
        (65, 51, 13.0, 7.5, 0.9),
        (82, 48, 12.0, 8.0, 1.5),
    ]
    for cx, cy, rx, ry, ph in under:
        canopy.leaf_puff(cx, cy, rx, ry, LA, lobe_freq=5, lobe_amp=0.08, phase=ph,
                         light_bias=-0.58, max_tone=2, min_tone=1)

    # Tier 1: Wide horizontal spreading mid-wing billows (slight organic asymmetry: left slightly higher, right sweeping lower)
    mid_wings = [
        (13, 37, 11.8, 8.6, 1.1, 0.05),
        (83, 39, 11.5, 8.4, 2.5, -0.22),
        (28, 41, 13.8, 8.5, 0.4, 0.08),
        (68, 42, 13.5, 8.5, 1.9, -0.14),
        (48, 41, 15.0, 8.5, 3.1, -0.02),
    ]
    for cx, cy, rx, ry, ph, lb in mid_wings:
        canopy.leaf_puff(cx, cy + 2.0, rx * 0.96, ry * 0.84, LA, lobe_freq=5, lobe_amp=0.06, phase=ph,
                         light_bias=-0.76, max_tone=1, min_tone=1)
        canopy.leaf_puff(cx, cy, rx, ry, LA, lobe_freq=5, lobe_amp=0.08, phase=ph,
                         light_bias=lb, max_tone=4, min_tone=1)

    # Tier 2: Upper-mid shoulder billows
    shoulders = [
        (21, 26, 12.8, 9.2, 0.7, 0.17),
        (75, 29, 12.2, 8.8, 2.4, -0.09),
        (39, 29, 13.5, 8.8, 1.5, 0.14),
        (58, 30, 13.2, 8.6, 3.0, -0.02),
    ]
    for cx, cy, rx, ry, ph, lb in shoulders:
        canopy.leaf_puff(cx, cy + 2.1, rx * 0.95, ry * 0.82, LA, lobe_freq=5, lobe_amp=0.06, phase=ph,
                         light_bias=-0.76, max_tone=1, min_tone=1)
        canopy.leaf_puff(cx, cy, rx, ry, LA, lobe_freq=5, lobe_amp=0.08, phase=ph,
                         light_bias=lb, max_tone=4, min_tone=1)

    # Tier 3: Sculpted sunlit dome crown with two overlapping sub-crests (breaks flat highlight patch!)
    crown = [
        (34, 18, 12.5, 9.0, 0.6, 0.20),
        (61, 19, 12.5, 8.8, 2.1, 0.03),
        (46, 13, 13.5, 8.5, 1.4, 0.22),
        (54, 15, 10.5, 7.5, 2.8, 0.10),
    ]
    for cx, cy, rx, ry, ph, lb in crown:
        canopy.leaf_puff(cx, cy + 2.0, rx * 0.94, ry * 0.80, LA, lobe_freq=5, lobe_amp=0.06, phase=ph,
                         light_bias=-0.76, max_tone=1, min_tone=1)
        canopy.leaf_puff(cx, cy, rx, ry, LA, lobe_freq=5, lobe_amp=0.08, phase=ph,
                         light_bias=lb, max_tone=5, min_tone=2)

    # Crisp leafy crest sub-tufts on sunlit top-left so the crown has rich hand-sculpted texture
    canopy.leaf_puff(37, 14, 6.2, 4.5, LA, lobe_freq=4, lobe_amp=0.09, phase=0.9, light_bias=0.28, max_tone=5, min_tone=3)
    canopy.leaf_puff(23, 23, 6.0, 4.2, LA, lobe_freq=4, lobe_amp=0.09, phase=1.7, light_bias=0.22, max_tone=5, min_tone=3)

    # Natural shadowed branch arch peeking out right above trunk center (solid wood behind it!)
    for y in range(54, 60):
        for x in range(44, 53):
            dx = (x - 48) / 4.5
            dy = (y - 59) / 4.2
            if dx * dx + dy * dy <= 1.0:
                canopy.clear(x, y)

    c.blit(canopy.outline(LA[0]))

    # Enforce strict clear zone for Ba To: for y >= 66, nothing outside x 27..68!
    for y in range(66, h):
        for x in range(w):
            if x < 27 or x > 68:
                c.clear(x, y)

    return c


def draw_cay_buoi():
    w, h = 48, 48
    c = Canvas(w, h)

    # 1. Ground shadow
    c.ground_shadow(24, 44.3, 12.8, 2.5, inner_dark=True)

    # 2. Grounded orchard trunk with smooth flared roots & Y-fork boughs (no spider-leg notch!)
    wood = Canvas(w, h)
    # Tapered trunk body with gentle natural lean
    for y in range(28, 45):
        t = (y - 28) / 16.0
        half_w = 2.2 + 2.6 * (t ** 2.1)
        cx = 24.2 - 0.8 * math.sin(t * math.pi)
        canopy_shade = max(0.0, (35 - y) / 7.0) * 0.55
        for x in range(int(round(cx - half_w)), int(round(cx + half_w)) + 1):
            u = (x - cx) / max(1.0, half_w)
            lum = -0.58 * u - canopy_shade
            if lum > 0.25:
                col = GO[4]
            elif lum > -0.10:
                col = GO[3]
            elif lum > -0.45:
                col = GO[2]
            else:
                col = GO[1]
            wood.set(x, y, col)

    # Subtle side root shoulders seamlessly hugging the grass
    wood.quad_curve((22.5, 41), (20.2, 43.2), (19.0, 44.0), 2.3, 1.7, GO)
    wood.quad_curve((25.5, 41), (27.8, 43.2), (29.0, 44.0), 2.2, 1.6, GO_TOI)
    # Spreading main boughs under canopy
    wood.quad_curve((23.5, 31.5), (19.5, 29), (15.5, 26), 2.6, 1.6, GO_TOI)
    wood.quad_curve((24.8, 31.5), (29.0, 29), (33.0, 26.5), 2.5, 1.5, GO_TOI)
    c.blit(wood.outline(VIEN))

    # 3. Rich lush citrus canopy (organic rounded silhouette, no straight diagonal slopes)
    canopy = Canvas(w, h)
    # Lower shadowed fringe
    for cx, cy, rx, ry, ph in [
        (13.5, 27, 8.2, 5.6, 0.5),
        (34.5, 27.5, 8.0, 5.5, 1.9),
        (24, 28, 9.0, 5.4, 2.7),
    ]:
        canopy.leaf_puff(cx, cy, rx, ry, LA, lobe_freq=5, lobe_amp=0.07, phase=ph,
                         light_bias=-0.48, max_tone=2, min_tone=1)

    # Mid foliage body with shadow cushions underneath each cluster
    for cx, cy, rx, ry, ph, lb in [
        (12.2, 20, 8.4, 7.2, 1.1, 0.08),
        (35.6, 20.5, 7.8, 6.8, 2.4, -0.14),
        (23, 21.5, 10.0, 7.2, 0.3, 0.05),
        (29.5, 23, 8.0, 6.0, 3.1, -0.08),
    ]:
        canopy.leaf_puff(cx, cy + 1.6, rx * 0.94, ry * 0.80, LA, lobe_freq=5, lobe_amp=0.06, phase=ph,
                         light_bias=-0.72, max_tone=1, min_tone=1)
        canopy.leaf_puff(cx, cy, rx, ry, LA, lobe_freq=5, lobe_amp=0.07, phase=ph,
                         light_bias=lb, max_tone=4, min_tone=1)

    # Sunlit upper citrus crown (extra left-shoulder tuft breaks diagonal edge!)
    for cx, cy, rx, ry, ph, lb in [
        (16.5, 13.5, 7.2, 6.2, 1.4, 0.22),
        (23.5, 10.5, 8.5, 6.2, 0.8, 0.25),
        (31.0, 14.0, 7.6, 6.2, 2.2, 0.06),
    ]:
        canopy.leaf_puff(cx, cy + 1.6, rx * 0.94, ry * 0.80, LA, lobe_freq=5, lobe_amp=0.06, phase=ph,
                         light_bias=-0.72, max_tone=1, min_tone=1)
        canopy.leaf_puff(cx, cy, rx, ry, LA, lobe_freq=5, lobe_amp=0.07, phase=ph,
                         light_bias=lb, max_tone=5, min_tone=2)

    # Small shadowed branch pocket above trunk Y-fork
    for y in range(29, 33):
        for x in range(21, 27):
            if ((x - 24) / 2.8) ** 2 + ((y - 32.5) / 2.8) ** 2 <= 1.0:
                canopy.clear(x, y)

    c.blit(canopy.outline(LA[0]))

    # 4. Unmistakable plump pear-round Northern Vietnamese pomelos (quả bưởi!)
    def draw_pomelo(px, py, hanging=False):
        # True pear-round shape: 2px neck (y-1), 4px plump belly (y, y+1), 2px base (y+2)
        if hanging:
            c.set(px, py - 2, LA[0])  # thin stem
            # Clean curved 1px outline around hanging teardrop
            for dx, dy in [(-1, -2), (1, -2), (-2, -1), (2, -1), (-2, 0), (2, 0),
                           (-2, 1), (2, 1), (-1, 2), (0, 2), (1, 2)]:
                c.set(px + dx, py + dy, LA[0])
            # Body
            c.set(px, py - 1, CO[5])
            c.set(px - 1, py - 1, THOC[4])
            c.set(px + 1, py - 1, CO[3])
            c.set(px - 1, py, THOC[5])
            c.set(px, py, THOC[4])
            c.set(px + 1, py, CO[4])
            c.set(px - 1, py + 1, THOC[3])
            c.set(px, py + 1, THOC[2])
            c.set(px + 1, py + 1, CO[2])
        else:
            # Soft shadow pocket beneath fruit inside foliage
            c.set(px, py - 2, LA[0])
            for dx, dy in [(-1, 2), (0, 2), (1, 2), (2, 1)]:
                c.set(px + dx, py + dy, LA[1])
            # Plump 4px-belly pear-round pomelo
            c.set(px, py - 1, CO[5])
            c.set(px + 1, py - 1, CO[4])
            c.set(px - 1, py, THOC[5])
            c.set(px, py, THOC[4])
            c.set(px + 1, py, CO[4])
            c.set(px + 2, py, CO[3])
            c.set(px - 1, py + 1, THOC[3])
            c.set(px, py + 1, THOC[3])
            c.set(px + 1, py + 1, THOC[2])
            c.set(px + 2, py + 1, CO[2])

    # Harmoniously balanced 5 pomelos (3 nestled in mid-canopy + 2 hanging gracefully at lower rim!)
    draw_pomelo(14, 20, hanging=False)
    draw_pomelo(25, 16, hanging=False)
    draw_pomelo(33, 21, hanging=False)
    draw_pomelo(12, 30, hanging=True)
    draw_pomelo(34, 31, hanging=True)

    # 5. Delicate white pomelo blossoms (well separated from pomelos!)
    for bx, by in [(18, 11), (31, 12), (20, 25)]:
        c.set(bx, by, THOC[4])
        c.set(bx - 1, by, VOI[5])
        c.set(bx + 1, by, VOI[5])
        c.set(bx, by - 1, VOI[5])
        c.set(bx, by + 1, VOI[4])

    return c


if __name__ == "__main__":
    old_da = backup_old("cay_da.png")
    old_buoi = backup_old("cay_buoi.xong.png")

    da = draw_cay_da()
    buoi = draw_cay_buoi()

    da.save_art("cay_da.png")
    buoi.save_art("cay_buoi.xong.png")

    sheet = make_review_sheet([
        ("cay_da.png", da, old_da),
        ("cay_buoi.xong.png", buoi, old_buoi),
    ], "review_batch1_r3.png", scale=6)
    print("Saved review sheet:", sheet)
