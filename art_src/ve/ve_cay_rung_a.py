import math
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from kit import (
    Canvas, VIEN, CO, LA, GO, GO_TOI, DA, TRE, TRE_KHO, THOC,
    backup_old, make_review_sheet
)

def draw_cay_cau():
    """cay_go.5.png (40x64): Cây cau — graceful slender ringed areca palm, visible green crownshaft, natural central spear frond, hanging buồng cau."""
    w, h = 40, 64
    c = Canvas(w, h)

    c.ground_shadow(20, 61.2, 8.2, 2.2, inner_dark=True)

    # 1. Silky-smooth gently curving pale grey-silver ringed trunk (y=27..61)
    trunk = Canvas(w, h)
    for y in range(27, 62):
        t = (y - 27) / 34.0
        cx = 20.2 - 0.85 * math.sin(t * math.pi * 0.9)
        half_w = 1.35 + 0.50 * t + (1.25 if y > 58 else 0.0) * ((y - 58) / 3.0)
        is_ring = (y - 27) % 5 == 0 and 28 < y < 59
        is_above_ring = (y - 27) % 5 == 4 and 28 < y < 59
        for x in range(int(round(cx - half_w)), int(round(cx + half_w)) + 1):
            u = (x - cx) / max(1.0, half_w)
            if is_ring:
                col = DA[1] if u > -0.25 else DA[2]
            elif is_above_ring and u < 0.25:
                col = DA[4]
            else:
                if u < -0.35:
                    col = DA[4]
                elif u < 0.15:
                    col = DA[3]
                elif u < 0.55:
                    col = DA[2]
                else:
                    col = DA[1]
            trunk.set(x, y, col)

    # Sleek bright-green tubular crownshaft (bẹ cau, y=18..28)
    for y in range(18, 29):
        t = (y - 18) / 10.0
        cx = 20.1 - 0.10 * t
        half_w = 1.75 + 0.20 * math.sin(t * math.pi)
        for x in range(int(round(cx - half_w)), int(round(cx + half_w)) + 1):
            u = (x - cx) / max(1.0, half_w)
            col = LA[4] if u < -0.25 else (LA[3] if u < 0.30 else LA[2])
            trunk.set(x, y, col)

    c.blit(trunk.outline(VIEN))

    # 2. Unmistakable hanging multi-nut bunch of areca nuts (buồng cau) right under crownshaft
    nuts = Canvas(w, h)
    nuts.set(22, 26, LA[2])
    nuts.set(23, 27, LA[2])
    nut_map = [
        (23, 28, THOC[4]), (24, 28, CO[4]), (25, 28, THOC[3]),
        (22, 29, THOC[5]), (23, 29, THOC[4]), (24, 29, THOC[3]), (25, 29, CO[3]), (26, 29, THOC[2]),
        (22, 30, THOC[4]), (23, 30, CO[4]), (24, 30, THOC[3]), (25, 30, THOC[2]),
        (23, 31, THOC[3]), (24, 31, CO[3]), (25, 31, THOC[2]),
        (23, 32, THOC[2]), (24, 32, THOC[2]),
    ]
    for nx, ny, col in nut_map:
        nuts.set(nx, ny, col)
    c.blit(nuts.outline(LA[0]))

    # 3. Clean, sculpted arching pinnate palm fronds (natural central spear plume, zero edge touch!)
    fronds = Canvas(w, h)

    def draw_frond(p0, p1, p2, leaflet_len, side_dir, bright_shift=0):
        steps = 28
        for i in range(steps + 1):
            t = i / steps
            u = 1 - t
            rx = u * u * p0[0] + 2 * u * t * p1[0] + t * t * p2[0]
            ry = u * u * p0[1] + 2 * u * t * p1[1] + t * t * p2[1]
            env = math.sin(math.pi * (0.12 + 0.86 * t))
            drop = max(1, int(round(leaflet_len * env)))
            notch = 1 if (i % 4 == 3 and 0.25 < t < 0.9) else 0
            eff_drop = max(1, drop - notch)
            spine_tone = min(5, max(2, 4 + bright_shift - (1 if t > 0.72 else 0)))
            fronds.set(rx, ry, LA[spine_tone])
            for j in range(1, eff_drop + 1):
                lx = rx + side_dir * j * 0.25
                ly = ry + j
                if j == 1:
                    tone = min(5, max(2, 3 + bright_shift))
                elif j < eff_drop:
                    tone = min(4, max(1, 2 + bright_shift))
                else:
                    tone = max(1, 1 + bright_shift)
                fronds.set(lx, ly, LA[tone])

    # Back lower drooping fronds
    draw_frond((19, 18), (10, 17), (5, 28), 4.5, -1, bright_shift=-1)
    draw_frond((21, 18), (30, 17), (35, 28), 4.5, 1, bright_shift=-1)
    # Mid sweeping fronds
    draw_frond((19, 17), (10, 10), (4, 20), 4.8, -1, bright_shift=1)
    draw_frond((21, 17), (30, 10), (36, 20), 4.8, 1, bright_shift=0)
    # Upper arching sunlit fronds
    draw_frond((19, 16), (12, 6), (6, 12), 4.0, -1, bright_shift=1)
    draw_frond((21, 16), (28, 6), (34, 12), 4.0, 1, bright_shift=0)
    # Iconic single slender central spear frond (đọt cau) + gentle side plume (no bunny ears!)
    draw_frond((20, 16), (19.5, 8), (21.5, 2.5), 2.2, 1, bright_shift=1)
    draw_frond((19.5, 16), (15, 7), (11, 7), 3.0, -1, bright_shift=1)
    draw_frond((20.5, 16), (25, 8), (29, 8), 2.8, 1, bright_shift=0)
    # Front-left curving frond
    draw_frond((19, 18), (14, 21), (10, 29), 3.2, -1, bright_shift=0)

    c.blit(fronds.outline(LA[0]))
    return c


def draw_cay_co():
    """cay_go.6.png (44x48): Cây cọ — unmistakable radiating pleated palm-fan leaves with clean frame margins!"""
    w, h = 44, 48
    c = Canvas(w, h)

    c.ground_shadow(22, 44.8, 10.2, 2.4, inner_dark=True)

    # 1. Textured dark palm trunk with subtle flared base & fibrous crown collar
    trunk = Canvas(w, h)
    for y in range(20, 45):
        t = (y - 20) / 24.0
        half_w = 2.4 + 0.75 * t + 1.8 * (max(0.0, t - 0.65) / 0.35) ** 1.8
        cx = 22.0 + 0.3 * math.sin(t * 2.0)
        canopy_shade = max(0.0, (29 - y) / 9.0) * 0.45
        for x in range(int(round(cx - half_w)), int(round(cx + half_w)) + 1):
            u = (x - cx) / max(1.0, half_w)
            scale = ((x + y) % 4 == 0) or ((x - y) % 4 == 0)
            if scale and 22 < y < 44:
                col = GO_TOI[1]
            else:
                lum = -0.60 * u - canopy_shade
                if lum > 0.30:
                    col = GO_TOI[4]
                elif lum > -0.05:
                    col = GO_TOI[3]
                elif lum > -0.40:
                    col = GO_TOI[2]
                else:
                    col = GO_TOI[1]
            trunk.set(x, y, col)
    c.blit(trunk.outline(VIEN))

    # 2. Iconic palmate FAN leaves (lá cọ xòe nan quạt) — safely inside 1px margin on all 4 sides!
    def draw_palm_fan(cx, cy, r, angle_dir, num_fingers=7, bright=0):
        fan = Canvas(w, h)
        fan.line(22, 22, cx, cy, LA[2 if bright >= 0 else 1], r=0.8)
        for y in range(max(2, int(cy - r - 2)), min(h - 2, int(cy + r + 2))):
            for x in range(max(2, int(cx - r - 2)), min(w - 2, int(cx + r + 2))):
                dx = x + 0.5 - cx
                dy = y + 0.5 - cy
                d = math.hypot(dx, dy)
                if d > r + 0.8:
                    continue
                ang = math.atan2(dy, dx)
                rel = math.atan2(math.sin(ang - angle_dir), math.cos(ang - angle_dir))
                span = 1.95
                if abs(rel) > span:
                    continue
                finger_phase = (rel / span) * (num_fingers - 1) * math.pi
                pleat = math.cos(finger_phase)
                rmax = r * (0.80 + 0.24 * pleat) * (1.0 - 0.10 * (abs(rel) / span) ** 2)
                if d > rmax:
                    continue
                sun = (-0.52 * dx - 0.62 * dy) / max(1.0, r)
                lum = sun * 0.65 + pleat * 0.36 + bright * 0.22
                if d < 2.2:
                    tone = min(5, max(3, 4 + bright))
                elif lum > 0.58:
                    tone = 5
                elif lum > 0.22:
                    tone = 4
                elif lum > -0.14:
                    tone = 3
                elif lum > -0.48:
                    tone = 2
                else:
                    tone = 1
                fan.set(x, y, LA[tone])
        c.blit(fan.outline(LA[0]))

    # 8 cleanly spaced star-pleated palm fans safely tucked inside 44x48 margins!
    draw_palm_fan(10.5, 27, 8.2, 2.75, num_fingers=6, bright=-1)
    draw_palm_fan(33.5, 27, 8.2, 0.38, num_fingers=6, bright=-1)
    draw_palm_fan(10.5, 15.5, 8.4, -2.55, num_fingers=7, bright=0)
    draw_palm_fan(33.5, 15.5, 8.4, -0.58, num_fingers=7, bright=-1)
    draw_palm_fan(22, 10, 8.8, -1.57, num_fingers=7, bright=1)
    draw_palm_fan(16.5, 26, 7.6, 2.15, num_fingers=6, bright=0)
    draw_palm_fan(27.5, 26, 7.6, 0.98, num_fingers=6, bright=-1)
    draw_palm_fan(21.5, 19, 8.0, -1.57, num_fingers=7, bright=1)

    return c


def draw_cay_lim():
    """cay_go.8.png (44x64): Cây lim — tall stately broad-crowned deep-green hardwood with clean margins & rich depth."""
    w, h = 44, 64
    c = Canvas(w, h)

    c.ground_shadow(22, 60.8, 12.8, 2.8, inner_dark=True)

    # 1. Noble grounded dark ironwood trunk with solid buttresses
    wood = Canvas(w, h)
    wood.quad_curve((21, 41), (15, 37), (11, 34), 3.4, 1.8, GO_TOI)
    wood.quad_curve((23, 41), (29, 37), (33, 34), 3.4, 1.8, GO_TOI)
    for y in range(36, 61):
        t = (y - 36) / 24.0
        half_w = 2.6 + 1.2 * t + 3.8 * (max(0.0, t - 0.50) / 0.50) ** 1.9
        cx = 22.0 + 0.4 * math.sin(t * 2.3)
        canopy_shade = max(0.0, (46 - y) / 10.0) * 0.58
        for x in range(int(round(cx - half_w)), int(round(cx + half_w)) + 1):
            u = (x - cx) / max(1.0, half_w)
            rib = math.sin(u * 5.2 + t * 1.4) * 0.24
            if y > 58 and rib < -0.22 and abs(u) > 0.28:
                continue
            lum = -0.62 * u + rib - canopy_shade
            if lum > 0.34:
                col = GO_TOI[4]
            elif lum > 0.0:
                col = GO_TOI[3]
            elif lum > -0.35:
                col = GO_TOI[2]
            else:
                col = GO_TOI[1]
            wood.set(x, y, col)
    wood.quad_curve((20, 53), (17.5, 57.5), (15.5, 60.2), 3.0, 2.5, GO_TOI)
    wood.quad_curve((24, 53), (26.5, 57.5), (28.5, 60.2), 2.8, 2.4, GO_TOI)
    c.blit(wood.outline(VIEN))

    # 2. Monumental asymmetric billowing hardwood canopy (safely inside margins!)
    DEEP = [LA[0], LA[0], LA[1], LA[2], LA[3], LA[4]]
    canopy = Canvas(w, h)

    # Deep lower overhang
    for cx, cy, rx, ry, ph, lb in [
        (11.5, 36, 8.2, 6.2, 0.4, -0.34),
        (32.5, 38, 8.2, 6.0, 1.9, -0.48),
        (22, 39, 10.0, 6.0, 2.8, -0.40),
    ]:
        canopy.leaf_puff(cx, cy, rx, ry, DEEP, lobe_freq=5, lobe_amp=0.08, phase=ph,
                         light_bias=lb, max_tone=3, min_tone=1)

    # Staggered mid-body billows
    mid = [
        (11, 27, 8.2, 7.4, 1.1, 0.10, 4),
        (33, 29, 8.0, 7.0, 2.4, -0.18, 4),
        (25, 32, 9.6, 7.0, 0.6, -0.06, 4),
        (17, 26, 9.0, 7.2, 2.9, 0.16, 5),
    ]
    for cx, cy, rx, ry, ph, lb, mx in mid:
        canopy.leaf_puff(cx, cy + 1.8, rx * 0.94, ry * 0.80, DEEP, lobe_freq=5, lobe_amp=0.06, phase=ph,
                         light_bias=-0.76, max_tone=1, min_tone=1)
        canopy.leaf_puff(cx, cy, rx, ry, DEEP, lobe_freq=5, lobe_amp=0.08, phase=ph,
                         light_bias=lb, max_tone=mx, min_tone=1)

    # Sunlit left mid-shoulder accent tuft
    canopy.leaf_puff(12.5, 24.5, 4.8, 3.6, DEEP, lobe_freq=4, lobe_amp=0.08, phase=1.3,
                     light_bias=0.28, max_tone=5, min_tone=3)

    # Broad upper hardwood shoulders
    upper = [
        (13.5, 16, 8.2, 7.0, 0.8, 0.22, 5),
        (30.5, 19, 8.0, 7.0, 2.2, -0.02, 4),
        (24, 17, 9.2, 7.0, 1.5, 0.12, 5),
    ]
    for cx, cy, rx, ry, ph, lb, mx in upper:
        canopy.leaf_puff(cx, cy + 1.8, rx * 0.94, ry * 0.80, DEEP, lobe_freq=5, lobe_amp=0.06, phase=ph,
                         light_bias=-0.76, max_tone=1, min_tone=1)
        canopy.leaf_puff(cx, cy, rx, ry, DEEP, lobe_freq=5, lobe_amp=0.08, phase=ph,
                         light_bias=lb, max_tone=mx, min_tone=2)

    # Noble sunlit summit dome
    for cx, cy, rx, ry, ph, lb in [
        (20, 9.5, 8.2, 6.2, 0.5, 0.28),
        (27, 11.5, 7.4, 5.8, 2.0, 0.10),
        (16, 12.5, 5.4, 4.0, 1.4, 0.30),
    ]:
        canopy.leaf_puff(cx, cy + 1.6, rx * 0.93, ry * 0.78, DEEP, lobe_freq=5, lobe_amp=0.06, phase=ph,
                         light_bias=-0.72, max_tone=1, min_tone=1)
        canopy.leaf_puff(cx, cy, rx, ry, DEEP, lobe_freq=5, lobe_amp=0.08, phase=ph,
                         light_bias=lb, max_tone=5, min_tone=2)

    c.blit(canopy.outline(LA[0]))
    return c


if __name__ == "__main__":
    old5 = backup_old("cay_go.5.png")
    old6 = backup_old("cay_go.6.png")
    old8 = backup_old("cay_go.8.png")

    c5 = draw_cay_cau()
    c6 = draw_cay_co()
    c8 = draw_cay_lim()

    c5.save_art("cay_go.5.png")
    c6.save_art("cay_go.6.png")
    c8.save_art("cay_go.8.png")

    sheet = make_review_sheet([
        ("cay_go.5.png", c5, old5),
        ("cay_go.6.png", c6, old6),
        ("cay_go.8.png", c8, old8),
    ], "review_batch3a_r3.png", scale=6)
    print("Saved review sheet:", sheet)
