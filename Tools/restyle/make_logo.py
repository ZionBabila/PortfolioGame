# Cream-ink version of the Babilanur logo (yellow drop kept) for the intro screen.
# Source: Babilanur brand folder (BABILANUR_AA_300dpi.png, black ink on transparent). Needs Pillow.
import sys
from PIL import Image
src = sys.argv[1]
out = sys.argv[2]
im = Image.open(src).convert("RGBA")
px = im.load()
cream = (0xEF, 0xE9, 0xDC)
for y in range(im.height):
    for x in range(im.width):
        r, g, b, a = px[x, y]
        if a and not (r > 200 and b < 140):      # keep the yellow drop, recolor the ink
            px[x, y] = (*cream, a)
box = im.getchannel("A").point(lambda v: 255 if v > 8 else 0).getbbox()
im = im.crop(box)
pad = int(im.width * 0.03)
canvas = Image.new("RGBA", (im.width + 2 * pad, im.height + 2 * pad), (0, 0, 0, 0))
canvas.paste(im, (pad, pad))
if canvas.width > 1400:
    canvas = canvas.resize((1400, round(canvas.height * 1400 / canvas.width)), Image.LANCZOS)
canvas.save(out)
print(canvas.size)
