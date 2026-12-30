import os
import math
from PIL import Image, ImageDraw

REPO = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
ART_DIR = os.path.join(REPO, "game", "art")
SOAT_DIR = os.path.join(REPO, "art_src", "soat")
os.makedirs(SOAT_DIR, exist_ok=True)

def hex_rgb(h: str):
    h = h.lstrip("#")
    return (int(h[0:2], 16), int(h[2:4], 16), int(h[4:6], 16), 255)

def ramp(s: str):
    return [hex_rgb(x) for x in s.split()]

# Exact palette from docs/ART_UI_SPEC.md section 4 & 6.3
VIEN = hex_rgb("#2A1A12")
CO = ramp("#4F7631 #6A903B #87AA46 #9CBC50 #B4CE64 #D5E58C")
CO_HA = ramp("#3E7A3B #559243 #6CA94A #83BB54 #A4CF69 #CDE794")
CO_THU = ramp("#77782E #95933A #B1AA46 #C4BB55 #D9CE70 #EFE6A0")
CO_DONG = ramp("#5F7350 #788A5E #909E6C #A3AE7C #BAC395 #DADFBE")

LA = ramp("#1C331C #2B4C22 #3F6B28 #5C8D2F #86B43B #BEDB5E")
LA_HA = ramp("#17331F #225026 #31702C #4B9335 #76B842 #B2DD62")
LA_THU = ramp("#2A3A20 #46552A #6B7434 #97943F #C2B553 #E6DA84")
LA_DONG = ramp("#20352C #34503E #4E6B50 #6E8A63 #98AD80 #C6D3A8")

LUA = ramp("#24491F #35692A #4F8D30 #74B43A #A2D24C #D8F07E")
LUA_HA = ramp("#1D4A24 #2A6A2C #3F8C35 #5FAE3F #8CCB4E #C6EA7C")
LUA_THU = ramp("#8A5A1E #B07A28 #D09A36 #E6B94C #F4D673 #FFF0B0")
NUOC_RUONG = ramp("#4E7A64 #6A9A84 #8DB8A0 #B0D2B8 #D8EBD0")
DAT_LUONG = ramp("#4A332B #63453A #7C5848 #946D58 #AE8870")
SU_HAO = ramp("#24503F #3D7050 #639A64 #96C480 #CBE8AE")

DAT = ramp("#8A5836 #B0733F #CC8B50 #E0A462 #EDBB7E #F8D7A4")
GACH = ramp("#51261E #7E3B2A #A5553A #C47450 #DE9A72 #F0BE98")
NUOC = ramp("#234E70 #326B92 #4C8BB0 #79B0C6 #B0D6D8 #E6F5EC")
NGOI = ramp("#54211A #813322 #A7472B #C55F37 #DC8050 #EFAA78")
TRANH = ramp("#59381A #875B26 #B47F33 #D7A346 #EFC768 #FBE49C")
VOI = ramp("#8D6A43 #BC955E #DAB97C #EED79F #F9ECC4 #FFFAE6")
VACH = ramp("#6A4A30 #8F6840 #B38955 #CFA76F #E3C28D #F2DBB0")
GO = ramp("#3A2217 #5D3922 #835330 #AB733F #CF9756 #EDBF7D")
GO_TOI = ramp("#2E1A14 #47291B #673E26 #885733 #AB7746 #CC9C64")
TRE = ramp("#1C3F20 #2B5E28 #437F2F #69A43A #9CCB4B #D5EC86")
TRE_KHO = ramp("#4B3218 #77542A #A67B3C #CDA254 #E9C87C #FAE7B0")
DA = ramp("#46424A #6A6670 #8D8990 #AFABAC #CDC9C4 #E9E5DC")
VUA = ramp("#5F523F #8F816A #B8AA8B #D9CDAB #F1E9CB #FFFBEA")
THOC = ramp("#8C5A20 #BC8428 #DDAA38 #F2CB58 #FBE48C #FFF6C8")

DA_NGUOI = ramp("#8A4A30 #C67C52 #EBAC7C #FFD3A6")
NON = ramp("#865A2B #BD8A45 #E2B765 #F7DC97 #FFF3CB")
TOC_AO = ramp("#2C222F #6F463C #A35A36 #3F5A8C #4A8A58 #B9373A #CC8D38 #6B4336")

ALLOWED_COLORS = set()
for grp in [
    [VIEN], CO, CO_HA, CO_THU, CO_DONG, LA, LA_HA, LA_THU, LA_DONG,
    LUA, LUA_HA, LUA_THU, NUOC_RUONG, DAT_LUONG, SU_HAO,
    DAT, GACH, NUOC, NGOI, TRANH, VOI, VACH, GO, GO_TOI,
    TRE, TRE_KHO, DA, VUA, THOC, DA_NGUOI, NON, TOC_AO,
]:
    ALLOWED_COLORS.update(grp)

TRANSPARENT = (0, 0, 0, 0)


class Canvas:
    def __init__(self, w: int, h: int):
        self.w = w
        self.h = h
        self.px = [[TRANSPARENT for _ in range(w)] for _ in range(h)]

    def copy(self):
        c = Canvas(self.w, self.h)
        c.px = [row[:] for row in self.px]
        return c

    def get(self, x: int, y: int):
        if 0 <= x < self.w and 0 <= y < self.h:
            return self.px[y][x]
        return TRANSPARENT

    def has(self, x: int, y: int) -> bool:
        return self.get(x, y)[3] == 255

    def set(self, x: int, y: int, col):
        ix, iy = int(round(x)), int(round(y))
        if 0 <= ix < self.w and 0 <= iy < self.h:
            self.px[iy][ix] = col
        return self

    def clear(self, x: int, y: int):
        return self.set(x, y, TRANSPARENT)

    def blit(self, other, ox: int = 0, oy: int = 0):
        for y in range(other.h):
            for x in range(other.w):
                c = other.px[y][x]
                if c[3] == 255:
                    self.set(x + ox, y + oy, c)
        return self

    def rect(self, x: int, y: int, w: int, h: int, col):
        for yy in range(y, y + h):
            for xx in range(x, x + w):
                self.set(xx, yy, col)
        return self

    def ellipse(self, cx: float, cy: float, rx: float, ry: float, col):
        x0, x1 = max(0, int(math.floor(cx - rx - 1))), min(self.w - 1, int(math.ceil(cx + rx + 1)))
        y0, y1 = max(0, int(math.floor(cy - ry - 1))), min(self.h - 1, int(math.ceil(cy + ry + 1)))
        for y in range(y0, y1 + 1):
            for x in range(x0, x1 + 1):
                if ((x + 0.5 - cx) / rx) ** 2 + ((y + 0.5 - cy) / ry) ** 2 <= 1.0:
                    self.px[y][x] = col
        return self

    def ground_shadow(self, cx: float, cy: float, rx: float, ry: float, inner_dark: bool = False):
        x0, x1 = max(0, int(math.floor(cx - rx - 1))), min(self.w - 1, int(math.ceil(cx + rx + 1)))
        y0, y1 = max(0, int(math.floor(cy - ry - 1))), min(self.h - 1, int(math.ceil(cy + ry + 1)))
        for y in range(y0, y1 + 1):
            for x in range(x0, x1 + 1):
                d = ((x + 0.5 - cx) / rx) ** 2 + ((y + 0.5 - cy) / ry) ** 2
                if d <= 1.0:
                    self.px[y][x] = CO[1] if (inner_dark and d <= 0.42) else CO[2]
        return self

    def outline(self, col, diag: bool = False):
        """Return a new canvas with a 1px outline around all opaque pixels."""
        out = self.copy()
        dirs = [(1, 0), (-1, 0), (0, 1), (0, -1)]
        if diag:
            dirs += [(1, 1), (-1, 1), (1, -1), (-1, -1)]
        for y in range(self.h):
            for x in range(self.w):
                if self.px[y][x][3] == 0:
                    for dx, dy in dirs:
                        if self.has(x + dx, y + dy):
                            out.px[y][x] = col
                            break
        return out

    def line(self, x0, y0, x1, y1, col, r=0.5):
        steps = max(1, int(math.hypot(x1 - x0, y1 - y0) * 3))
        for i in range(steps + 1):
            t = i / steps
            x = x0 + (x1 - x0) * t
            y = y0 + (y1 - y0) * t
            if r <= 0.6:
                self.set(x, y, col)
            else:
                self.ellipse(x, y, r, r, col)
        return self

    def quad_curve(self, p0, p1, p2, w0, w1, ramp_cols, shade_dir=(-0.7, -0.7)):
        """Draw a tapered quadratic Bezier branch/stem with clean directional shading."""
        steps = max(12, int((math.hypot(p1[0] - p0[0], p1[1] - p0[1]) + math.hypot(p2[0] - p1[0], p2[1] - p1[1])) * 3))
        for i in range(steps + 1):
            t = i / steps
            u = 1 - t
            cx = u * u * p0[0] + 2 * u * t * p1[0] + t * t * p2[0]
            cy = u * u * p0[1] + 2 * u * t * p1[1] + t * t * p2[1]
            # tangent
            tx = 2 * u * (p1[0] - p0[0]) + 2 * t * (p2[0] - p1[0])
            ty = 2 * u * (p1[1] - p0[1]) + 2 * t * (p2[1] - p1[1])
            tl = math.hypot(tx, ty) or 1.0
            nx, ny = -ty / tl, tx / tl  # normal
            rad = (w0 * (1 - t) + w1 * t) * 0.5
            if rad <= 0.65:
                self.set(cx, cy, ramp_cols[2])
                continue
            x0 = max(0, int(math.floor(cx - rad - 1)))
            x1 = min(self.w - 1, int(math.ceil(cx + rad + 1)))
            y0 = max(0, int(math.floor(cy - rad - 1)))
            y1 = min(self.h - 1, int(math.ceil(cy + rad + 1)))
            for y in range(y0, y1 + 1):
                for x in range(x0, x1 + 1):
                    dx = x + 0.5 - cx
                    dy = y + 0.5 - cy
                    if dx * dx + dy * dy <= rad * rad:
                        # project onto light direction (-0.7, -0.7)
                        proj = (dx * shade_dir[0] + dy * shade_dir[1]) / max(0.5, rad)
                        if proj > 0.42:
                            c = ramp_cols[4]
                        elif proj > -0.05:
                            c = ramp_cols[3]
                        elif proj > -0.52:
                            c = ramp_cols[2]
                        else:
                            c = ramp_cols[1]
                        self.px[y][x] = c
        return self

    def leaf_puff(self, cx, cy, rx, ry, ramp_cols, *,
                  lobe_freq=5, lobe_amp=0.09, phase=0.0,
                  light_bias=0.0, max_tone=5, min_tone=1,
                  indent_bottom=0.0):
        """
        Sculpted, clean cel-shaded foliage cluster (NO random pixel static!).
        Smooth scalloped contour with crisp 3-4 tone clusters lit from top-left.
        """
        x0 = max(0, int(math.floor(cx - rx * (1 + lobe_amp) - 2)))
        x1 = min(self.w - 1, int(math.ceil(cx + rx * (1 + lobe_amp) + 2)))
        y0 = max(0, int(math.floor(cy - ry * (1 + lobe_amp) - 2)))
        y1 = min(self.h - 1, int(math.ceil(cy + ry * (1 + lobe_amp) + 2)))
        for y in range(y0, y1 + 1):
            for x in range(x0, x1 + 1):
                u = (x + 0.5 - cx) / rx
                v = (y + 0.5 - cy) / ry
                # Slight flattening/scalloping along bottom if requested
                v_eff = v * (1.0 + indent_bottom * max(0.0, v))
                r = math.hypot(u, v_eff)
                a = math.atan2(v_eff, u)
                # Gentle organic lobes (deterministic, smooth, no speckles)
                limit = 1.0 + lobe_amp * math.sin(a * lobe_freq + phase) + (lobe_amp * 0.45) * math.cos(a * (lobe_freq - 2) - phase * 0.7)
                if r > limit:
                    continue
                rn = r / limit
                z = math.sqrt(max(0.0, 1.0 - rn * rn))
                # Directional light from top-left (-0.55, -0.68, +0.48)
                # Plus subtle scallop wave on tone boundary for leafy edge clusters
                leaf_wave = 0.08 * math.sin(a * (lobe_freq + 1) + phase + rn * 2.2)
                lum = -0.52 * u - 0.68 * v + 0.46 * z + light_bias + leaf_wave
                if lum > 0.84:
                    t = 5
                elif lum > 0.52:
                    t = 4
                elif lum > 0.14:
                    t = 3
                elif lum > -0.22:
                    t = 2
                else:
                    t = 1
                t = max(min_tone, min(max_tone, t))
                self.px[y][x] = ramp_cols[t]
        return self

    def to_image(self) -> Image.Image:
        img = Image.new("RGBA", (self.w, self.h))
        flat = [c for row in self.px for c in row]
        img.putdata(flat)
        return img

    def validate(self, name=""):
        bad_alpha = 0
        bad_colors = set()
        for y in range(self.h):
            for x in range(self.w):
                c = self.px[y][x]
                if c[3] not in (0, 255):
                    bad_alpha += 1
                elif c[3] == 255 and c not in ALLOWED_COLORS:
                    bad_colors.add("#%02X%02X%02X" % c[:3])
        if bad_alpha or bad_colors:
            raise ValueError(f"{name}: bad_alpha={bad_alpha}, out_of_palette={sorted(bad_colors)}")
        return True

    def save_art(self, filename: str):
        self.validate(filename)
        out_path = os.path.join(ART_DIR, filename)
        if os.path.exists(out_path):
            with Image.open(out_path) as old:
                if old.size != (self.w, self.h):
                    raise ValueError(f"{filename}: size mismatch! Expected {old.size}, got {(self.w, self.h)}")
        self.to_image().save(out_path)
        return out_path


BACKUP_DIR = os.path.join(SOAT_DIR, "backup")
os.makedirs(BACKUP_DIR, exist_ok=True)


def backup_old(filename: str) -> str:
    """Save original game/art/<filename> once to art_src/soat/backup/ and return its path."""
    bpath = os.path.join(BACKUP_DIR, filename)
    src = os.path.join(ART_DIR, filename)
    if not os.path.exists(bpath) and os.path.exists(src):
        Image.open(src).save(bpath)
    return bpath


def make_review_sheet(entries, out_name: str, scale: int = 6):
    """
    entries: list of (filename, new_canvas, backup_old_img_or_path)
    Renders OLD | NEW | SILHOUETTE at `scale`x on grass #9CBC50.
    """
    GRASS = CO[3]
    LABEL_BG = VIEN
    LABEL_FG = VOI[5]
    pad = 16
    lbl_h = 22
    rows = []
    max_w = 0
    total_h = pad
    for fname, new_c, old_src in entries:
        if isinstance(old_src, str) and os.path.exists(old_src):
            old_im = Image.open(old_src).convert("RGBA")
        elif isinstance(old_src, Image.Image):
            old_im = old_src.convert("RGBA")
        else:
            old_im = Image.new("RGBA", (new_c.w, new_c.h), TRANSPARENT)
        new_im = new_c.to_image()
        # Silhouette
        sil = Image.new("RGBA", (new_c.w, new_c.h), TRANSPARENT)
        spx = [VIEN if c[3] == 255 else TRANSPARENT for row in new_c.px for c in row]
        sil.putdata(spx)
        rw = (new_c.w * scale) * 3 + pad * 4
        rh = new_c.h * scale + lbl_h + pad
        rows.append((fname, new_c.w, new_c.h, old_im, new_im, sil, rh))
        max_w = max(max_w, rw)
        total_h += rh + pad

    sheet = Image.new("RGBA", (max_w, total_h), GRASS)
    draw = ImageDraw.Draw(sheet)
    y = pad
    for fname, w, h, old_im, new_im, sil, rh in rows:
        x = pad
        for tag, im in [("OLD", old_im), ("NEW", new_im), ("SIL", sil)]:
            sw, sh = w * scale, h * scale
            draw.rectangle([x - 1, y - 1, x + sw, y + sh + lbl_h], outline=CO[1])
            draw.rectangle([x, y + sh, x + sw - 1, y + sh + lbl_h - 1], fill=LABEL_BG)
            draw.text((x + 4, y + sh + 4), f"{tag}: {fname} ({w}x{h})", fill=LABEL_FG)
            sheet.alpha_composite(im.resize((sw, sh), Image.NEAREST), (x, y))
            x += sw + pad
        y += rh + pad

    out_path = os.path.join(SOAT_DIR, out_name)
    sheet.save(out_path)
    return out_path
