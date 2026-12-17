# Recolors the baked-color fortune machine icons to the restyle palette: dark paper ink -> cream, orange -> yellow.
# Run from the repo root: python Tools/restyle/recolor_slot_icons.py   (Needs Pillow; safe to run twice.)
import colorsys, glob
from PIL import Image
CREAM = (0xEF, 0xE9, 0xDC)
YELLOW_HUE = colorsys.rgb_to_hsv(0xF8 / 255, 0xD2 / 255, 0x3B / 255)[0]
ICONS = ("Slot_Energy", "Slot_Lever", "Icon_Camera", "Icon_Chip", "Icon_Controller", "Icon_Frame", "Icon_Lamp", "Icon_Wrench")
MACHINE_ART = ("Slot_Body", "Slot_Window")      # big art: only the orange changes, the dark cabinet stays dark
FILES = [(f"Assets/_Portfolio/Art/UI/Slot/{n}.png", True) for n in ICONS] + [(f"Assets/_Portfolio/Art/UI/Slot/{n}.png", False) for n in MACHINE_ART]
for path, ink_to_cream in FILES:
    im = Image.open(path).convert("RGBA"); px = im.load()
    for y in range(im.height):
        for x in range(im.width):
            r, g, b, a = px[x, y]
            if not a: continue
            h, s, v = colorsys.rgb_to_hsv(r / 255, g / 255, b / 255)
            if 0.02 < h < 0.11 and s > 0.45 and v > 0.45:           # orange -> yellow (same lightness)
                rr, gg, bb = colorsys.hsv_to_rgb(YELLOW_HUE, min(1, s * 0.85), min(1, v * 1.02))
                px[x, y] = (round(rr * 255), round(gg * 255), round(bb * 255), a)
            elif ink_to_cream and v < 0.3:                             # dark paper ink -> cream (icons only)
                px[x, y] = (*CREAM, a)
    im.save(path); print("recolored", path)
