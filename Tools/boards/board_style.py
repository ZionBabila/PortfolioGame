# The portfolio's project-board style: paper background, typed title tag with an orange wave,
# photos on the left, an annotated drawing on the right (1600 x 900).
# Used by the per-project scripts next to this file. Needs Pillow.
import math
from PIL import Image, ImageDraw, ImageFont, ImageOps, ImageFilter

GAME = r"E:/games/PortfolioGame/Assets/_Portfolio"
FONTS = GAME + "/Art/Fonts"
IMAGES = GAME + "/Content/Projects/Images"

INK = (43, 38, 34)
ACCENT = (226, 97, 31)
TAG = (247, 244, 237)
W, H = 1600, 900

title_font = ImageFont.truetype(FONTS + "/CourierPrime-Bold.ttf", 40)
label_font = ImageFont.truetype(FONTS + "/WorkSans.ttf", 22)
try:
    label_font.set_variation_by_axes([450])
except Exception:
    pass


def paper(w=W, h=H):
    """Paper from a clean patch of an existing board, mirror-tiled."""
    src = Image.open(IMAGES + "/GiantSimon/GiantSimon_exploded.jpg").convert("RGB")
    patch = src.crop((420, 0, 1020, 230))
    pw, ph = patch.size
    out = Image.new("RGB", (w, h))
    for yi, y in enumerate(range(0, h, ph)):
        for xi, x in enumerate(range(0, w, pw)):
            p = patch
            if xi % 2: p = ImageOps.mirror(p)
            if yi % 2: p = ImageOps.flip(p)
            out.paste(p, (x, y))
    return out


def wave(d, x0, x1, y, amp=3.5, period=34, width=3):
    pts = [(x, y + amp * math.sin((x - x0) / period * 2 * math.pi)) for x in range(int(x0), int(x1) + 1, 2)]
    d.line(pts, fill=ACCENT, width=width, joint="curve")


def title_tag(img, text):
    d = ImageDraw.Draw(img)
    tw = d.textlength(text, font=title_font)
    right = max(365, int(100 + tw + 60))
    d.rectangle([0, 104, right, 181], fill=TAG)
    d.text((100, 122), text, font=title_font, fill=INK)
    wave(d, 100, 100 + tw, 170)


def drop_shadow(img, box):
    x0, y0, x1, y1 = box
    sh = Image.new("RGBA", img.size, (0, 0, 0, 0))
    ImageDraw.Draw(sh).rectangle([x0 + 6, y0 + 9, x1 + 6, y1 + 9], fill=(43, 38, 34, 70))
    base = img.convert("RGBA"); base.alpha_composite(sh.filter(ImageFilter.GaussianBlur(6))); img.paste(base.convert("RGB"))


def photo(img, src, box, focus=(0.5, 0.5)):
    """A photo (path or PIL image) cropped to fill box, with the board's drop shadow."""
    x0, y0, x1, y1 = box
    im = src if isinstance(src, Image.Image) else ImageOps.exif_transpose(Image.open(src))
    im = ImageOps.fit(im.convert("RGB"), (x1 - x0, y1 - y0), Image.LANCZOS, centering=focus)
    drop_shadow(img, box)
    img.paste(im, (x0, y0))


def place(img, im, xy):
    """Paste a picture at xy with the drop shadow; returns its box."""
    box = (xy[0], xy[1], xy[0] + im.width, xy[1] + im.height)
    drop_shadow(img, box)
    img.paste(im.convert("RGB"), xy[:2])
    return box


def leader(d, text, text_xy, point):
    """Callout: the label ("|" breaks lines), a short rule under it, then a straight line to the part."""
    tx, ty = text_xy
    lines = text.split("|")
    lh = 25
    widths = [d.textlength(l, font=label_font) for l in lines]
    for i, l in enumerate(lines):
        d.text((tx, ty + i * lh), l, font=label_font, fill=INK)
    rule_y = ty + len(lines) * lh + 8
    rx0, rx1 = tx, tx + max(widths) * 0.85
    end = (rx1, rule_y) if point[0] >= tx else (rx0, rule_y)
    d.line([(rx0 if end[0] == rx1 else rx1, rule_y), end], fill=ACCENT, width=2)
    d.line([end, point], fill=ACCENT, width=2)


def save_slot(im, key, slot, size=None, focus=(0.5, 0.5)):
    """Writes Images/<key>/<key>_<slot>.jpg: cropped to size, or fitted inside 1600 px. No EXIF (no GPS)."""
    import os
    os.makedirs(f"{IMAGES}/{key}", exist_ok=True)
    im = im.convert("RGB")
    im = ImageOps.fit(im, size, Image.LANCZOS, centering=focus) if size else im.copy()
    if not size: im.thumbnail((1600, 1600), Image.LANCZOS)
    im.save(f"{IMAGES}/{key}/{key}_{slot}.jpg", quality=88)
