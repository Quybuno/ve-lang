import math
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from kit import (
    Canvas, VIEN, CO, LA, GO, GO_TOI, NGOI, DA, VOI, GACH, THOC, TRE_KHO, hex_rgb,
    backup_old, make_review_sheet
)

RED_DO = hex_rgb("#B9373A")
# Deep burning crimson-vermilion autumn lá bàng ramp (no washed-out peach!)
BANG_THU = [NGOI[0], NGOI[1], RED_DO, RED_DO, NGOI[3], NGOI[4]]

# ---------------- CÂY BÀNG (cay_go.3, .thu, .dong — 48x60) ----------------

def draw_bang_bones(c: Canvas, with_shade: bool = False):
    w, h = c.w, c.h
    c.ground_shadow(24, 57.2, 13.0, 2.7, inner_dark=True)
    wood = Canvas(w, h)

    # Staggered horizontal pagoda-like boughs
    wood.quad_curve((23, 41), (14, 40), (8, 35), 2.9, 1.3, GO)
    wood.quad_curve((25, 38), (34, 37), (40, 32), 2.8, 1.3, GO_TOI)
    wood.quad_curve((23, 27), (15, 25), (10, 20), 2.4, 1.1, GO)
    wood.quad_curve((25, 24), (33, 22), (38, 17), 2.3, 1.1, GO_TOI)
    wood.quad_curve((24, 14), (19, 11), (15, 7), 1.9, 1.0, GO)
    wood.quad_curve((24, 13), (29, 10), (33, 7), 1.8, 1.0, GO_TOI)

    # Smoothly tapered trunk (y=9..57) with seamless flared root base (no step!)
    for y in range(9, 58):
        t = (y - 9) / 48.0
        half_w = 1.2 + 1.5 * t + 3.4 * (max(0.0, t - 0.58) / 0.42) ** 2.1
        cx = 24.0 - 0.5 * math.sin(t * 2.4)
        shade = 0.0
        if with_shade and (36 <= y <= 46 or 22 <= y <= 30):
            shade = 0.42
        for x in range(int(round(cx - half_w)), int(round(cx + half_w)) + 1):
            u = (x - cx) / max(1.0, half_w)
            rib = math.sin(u * 4.5 + t * 1.2) * (0.18 if t > 0.65 else 0.0)
            if y > 55 and rib < -0.15 and abs(u) > 0.35:
                continue
            lum = -0.60 * u + rib - shade
            if lum > 0.32:
                col = GO[4]
            elif lum > -0.05:
                col = GO[3]
            elif lum > -0.38:
                col = GO[2]
            else:
                col = GO[1]
            wood.set(x, y, col)
    return wood


def draw_bang_foliage(c: Canvas, ramp, outline_col, max_hi=5):
    w, h = c.w, c.h
    canopy = Canvas(w, h)
    # 3 staggered horizontal umbrella canopies with crisp left/mid/right sub-cluster separation!
    tiers = [
        # Lower wide umbrella (3 clearly articulated clusters with shadow pockets between)
        [(10.5, 36.5, 7.8, 4.6, 0.5, 0.08, 4), (24, 37.5, 8.8, 4.8, 1.9, 0.02, 4), (37, 34, 7.8, 4.4, 2.7, -0.16, 4)],
        # Mid umbrella
        [(13, 22, 7.4, 4.4, 1.2, 0.16, 4), (24, 23.5, 8.4, 4.5, 2.5, 0.08, 4), (35, 20.5, 7.4, 4.3, 0.4, -0.12, 4)],
        # Crown dome umbrella
        [(17.5, 11.5, 6.4, 4.2, 0.8, 0.24, max_hi), (29.5, 11.5, 6.4, 4.0, 2.1, 0.06, 4), (24, 8, 7.6, 4.4, 1.5, 0.26, max_hi)],
    ]
    for tier in tiers:
        for cx, cy, rx, ry, ph, lb, mx in tier:
            canopy.leaf_puff(cx, cy + 1.6, rx * 0.94, ry * 0.84, ramp, lobe_freq=5, lobe_amp=0.07, phase=ph,
                             light_bias=-0.76, max_tone=1, min_tone=1)
            canopy.leaf_puff(cx, cy, rx, ry, ramp, lobe_freq=5, lobe_amp=0.09, phase=ph,
                             light_bias=lb, max_tone=mx, min_tone=1)
    # Sculpted upper-left leafy tufts to break smooth pillow look on all 3 tiers!
    tufts = [
        (10, 34, 4.4, 2.6, 0.22, 4), (22, 34.8, 4.6, 2.6, 0.18, 4), (35, 31.8, 4.2, 2.5, 0.04, 4),
        (13, 19.5, 4.4, 2.6, 0.26, max_hi), (24, 21.0, 4.5, 2.5, 0.18, 4),
        (20, 7.2, 4.6, 2.8, 0.30, max_hi),
    ]
    for cx, cy, rx, ry, lb, mx in tufts:
        canopy.leaf_puff(cx, cy + 1.0, rx * 0.88, ry * 0.78, ramp, lobe_freq=4, lobe_amp=0.07, phase=1.0,
                         light_bias=-0.65, max_tone=2, min_tone=1)
        canopy.leaf_puff(cx, cy, rx, ry, ramp, lobe_freq=4, lobe_amp=0.09, phase=1.1,
                         light_bias=lb, max_tone=mx, min_tone=2)
    c.blit(canopy.outline(outline_col))


def draw_cay_bang(mode="base"):
    w, h = 48, 60
    c = Canvas(w, h)
    wood = draw_bang_bones(c, with_shade=(mode != "dong"))
    if mode == "dong":
        twigs = [
            ((8, 35), (5, 33), (4, 30)), ((13, 39), (11, 35), (10, 32)),
            ((40, 32), (43, 30), (44, 27)), ((35, 36), (37, 32), (38, 29)),
            ((10, 20), (7, 18), (6, 15)), ((16, 24), (15, 20), (14, 17)),
            ((38, 17), (41, 15), (42, 12)), ((32, 21), (34, 17), (35, 14)),
            ((15, 7), (13, 5), (12, 3)), ((33, 7), (35, 5), (36, 3)),
            ((24, 10), (23, 6), (22, 3)), ((24, 10), (26, 6), (27, 4)),
        ]
        for p0, p1, p2 in twigs:
            wood.quad_curve(p0, p1, p2, 1.1, 0.55, GO)
        c.blit(wood.outline(VIEN))
        # Poetic clinging deep-crimson bàng leaves (varied asymmetric pairs & singles!)
        cling = Canvas(w, h)
        for lx, ly in [(5, 31), (11, 33), (43, 28), (7, 16), (35, 15), (13, 5), (27, 5)]:
            cling.set(lx, ly, RED_DO)
            cling.set(lx - 1, ly, NGOI[3])
            cling.set(lx + 1, ly, NGOI[1])
            cling.set(lx, ly - 1, NGOI[3])
        c.blit(cling.outline(NGOI[0]))
        for fx, fy in [(14, 57), (29, 58), (34, 56)]:
            c.set(fx, fy, RED_DO)
            c.set(fx + 1, fy, NGOI[1])
    else:
        c.blit(wood.outline(VIEN))
        if mode == "base":
            draw_bang_foliage(c, LA, LA[0], max_hi=5)
        else:
            draw_bang_foliage(c, BANG_THU, NGOI[0], max_hi=5)
            for fx, fy in [(11, 57), (17, 58), (31, 58), (36, 56)]:
                c.set(fx, fy, RED_DO)
                c.set(fx + 1, fy, NGOI[1])
    return c


# ---------------- CÂY XOAN (cay_go.2, .xuan, .dong — 48x58) ----------------

def draw_xoan_bones(c: Canvas, with_shade: bool = False):
    w, h = c.w, c.h
    c.ground_shadow(24, 55.2, 12.2, 2.5, inner_dark=True)
    wood = Canvas(w, h)

    # Slender, gracefully forked V-branches (distinct airy chinaberry!)
    wood.quad_curve((23, 35), (17, 29), (10, 21), 2.2, 1.0, GO)
    wood.quad_curve((25, 32), (31, 26), (37, 17), 2.1, 1.0, GO_TOI)
    wood.quad_curve((24, 30), (22, 20), (21, 10), 2.0, 0.9, GO)
    wood.quad_curve((25, 38), (31, 34), (36, 29), 1.7, 0.9, GO_TOI)
    wood.quad_curve((22, 39), (16, 36), (11, 31), 1.6, 0.9, GO)

    # Slender gently curving trunk (y=26..55) with seamless root flare
    for y in range(26, 56):
        t = (y - 26) / 29.0
        half_w = 1.5 + 0.85 * t + 2.4 * (max(0.0, t - 0.60) / 0.40) ** 2.0
        cx = 24.0 + 1.0 * math.sin(t * 2.5)
        shade = 0.36 if (with_shade and y < 35) else 0.0
        for x in range(int(round(cx - half_w)), int(round(cx + half_w)) + 1):
            u = (x - cx) / max(1.0, half_w)
            lum = -0.58 * u - shade
            if lum > 0.30:
                col = GO[4]
            elif lum > -0.05:
                col = GO[3]
            elif lum > -0.40:
                col = GO[2]
            else:
                col = GO[1]
            wood.set(x, y, col)
    return wood


def draw_xoan_foliage(c: Canvas, with_blossoms: bool = False):
    w, h = c.w, c.h
    canopy = Canvas(w, h)
    # Airy, lacy, separated feathery sub-clusters (small open sky/branch pockets between tufts!)
    clusters = [
        (9.5, 29.5, 6.2, 4.4, 0.5, -0.02, 4),
        (37.5, 27.5, 6.4, 4.5, 1.8, -0.20, 4),
        (28.0, 29.0, 6.6, 4.6, 2.7, -0.10, 4),
        (11.5, 19.5, 7.2, 5.6, 1.1, 0.16, 4),
        (35.5, 16.5, 7.4, 5.8, 2.3, -0.04, 4),
        (23.0, 20.0, 6.8, 5.2, 0.3, 0.10, 4),
        (20.5, 9.5, 7.8, 5.8, 1.5, 0.26, 5),
        (29.5, 11.5, 6.6, 5.0, 2.9, 0.14, 5),
    ]
    for cx, cy, rx, ry, ph, lb, mx in clusters:
        canopy.leaf_puff(cx, cy + 1.3, rx * 0.92, ry * 0.80, LA, lobe_freq=6, lobe_amp=0.13, phase=ph,
                         light_bias=-0.70, max_tone=1, min_tone=1)
        canopy.leaf_puff(cx, cy, rx, ry, LA, lobe_freq=6, lobe_amp=0.14, phase=ph,
                         light_bias=lb, max_tone=mx, min_tone=1)

    c.blit(canopy.outline(LA[0]))

    if with_blossoms:
        # Irregular, organic lacy hoa xoan blossom panicles (NO uniform '+' snow-crosses!)
        # Strictly ART_UI_SPEC palette: VOI[5] (#FFFAE6), DA[5] (#E9E5DC), GACH[5] (#F0BE98), DA[4] (#CDC9C4)
        panicles = [
            # (x, y, shape_id)
            (18, 7, 0), (23, 8, 1), (29, 10, 2), (34, 14, 0),
            (10, 16, 1), (15, 18, 2), (22, 16, 0), (38, 18, 1),
            (8, 27, 2), (12, 22, 0), (27, 26, 1), (36, 26, 2),
            (31, 19, 0), (17, 12, 2), (25, 13, 1), (12, 29, 1),
        ]
        for bx, by, sid in panicles:
            if sid == 0:
                # Asymmetric soft cloudlet spray (5px)
                c.set(bx, by, VOI[5])
                c.set(bx + 1, by, VOI[5])
                c.set(bx - 1, by + 1, GACH[5])
                c.set(bx, by + 1, DA[5])
                c.set(bx + 1, by + 1, DA[4])
                c.set(bx, by - 1, DA[5])
            elif sid == 1:
                # Delicate 3-pixel diagonal cluster
                c.set(bx, by, VOI[5])
                c.set(bx + 1, by, GACH[5])
                c.set(bx, by + 1, DA[4])
            else:
                # Soft drooping panicle (4px)
                c.set(bx, by, VOI[5])
                c.set(bx - 1, by, DA[5])
                c.set(bx, by + 1, GACH[5])
                c.set(bx + 1, by + 1, DA[4])


def draw_cay_xoan(mode="base"):
    w, h = 48, 58
    c = Canvas(w, h)
    wood = draw_xoan_bones(c, with_shade=(mode != "dong"))
    if mode == "dong":
        twigs = [
            ((10, 21), (7, 17), (5, 13)), ((14, 25), (13, 20), (12, 15)),
            ((11, 31), (8, 29), (6, 26)),
            ((37, 17), (40, 13), (42, 9)), ((33, 22), (34, 17), (35, 12)),
            ((36, 29), (40, 27), (42, 24)),
            ((21, 10), (18, 7), (16, 4)), ((21, 11), (24, 7), (26, 4)),
            ((22, 17), (27, 13), (29, 9)),
        ]
        for p0, p1, p2 in twigs:
            wood.quad_curve(p0, p1, p2, 1.0, 0.55, GO)
        c.blit(wood.outline(VIEN))
        # Hanging dried golden chinaberry drupes (quả xoan) dangling cleanly BELOW twigs!
        drupes = Canvas(w, h)
        for qx, qy in [(7, 19), (14, 22), (25, 9), (35, 17), (41, 14), (39, 30), (9, 32)]:
            drupes.set(qx, qy, THOC[4])
            drupes.set(qx + 1, qy, THOC[3])
            drupes.set(qx, qy + 1, THOC[2])
            drupes.set(qx + 1, qy + 1, TRE_KHO[2])
        c.blit(drupes.outline(VIEN))
    else:
        c.blit(wood.outline(VIEN))
        draw_xoan_foliage(c, with_blossoms=(mode == "xuan"))
    return c


if __name__ == "__main__":
    targets = [
        ("cay_go.3.png", draw_cay_bang("base")),
        ("cay_go.3.thu.png", draw_cay_bang("thu")),
        ("cay_go.3.dong.png", draw_cay_bang("dong")),
        ("cay_go.2.png", draw_cay_xoan("base")),
        ("cay_go.2.xuan.png", draw_cay_xoan("xuan")),
        ("cay_go.2.dong.png", draw_cay_xoan("dong")),
    ]
    entries = []
    for fname, canvas in targets:
        oldp = backup_old(fname)
        canvas.save_art(fname)
        entries.append((fname, canvas, oldp))

    s1 = make_review_sheet(entries[:3], "review_batch3b_bang_r2.png", scale=6)
    s2 = make_review_sheet(entries[3:], "review_batch3b_xoan_r2.png", scale=6)
    print("Saved:", s1, s2)
