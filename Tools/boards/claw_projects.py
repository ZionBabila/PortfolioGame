# Images for the Claw Machine (game) and Claw Controller (product) projects.
# Usage: python claw_projects.py <folder with the game captures>
#   captures: p_idle / p_move / p_drop2 / p_top .png, 1200 x 1500 frames grabbed from the WebGL build.
import glob, os, sys
from PIL import Image, ImageDraw, ImageOps
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from board_style import paper, title_tag, leader, photo, place, save_slot

SHOTS = sys.argv[1]
CLAW = r"E:/games/ClawMachine"
NOTES = r"C:/Users/babil/AppData/Roaming/Claude/side-session-notes/local_e8b300eb-43e6-4cff-97a3-c11185163a8a"
CAB = (190, 100, 1010, 1240)          # the cabinet, without the game's HUD
TOP = (0, 110, 1200, 1440)            # top view, without the HUD


def shot(name, box=None):
    im = Image.open(os.path.join(SHOTS, name)).convert("RGB")
    return im.crop(box) if box else im


def render(name, box=None):
    im = Image.open(f"{NOTES}/print-photos/{name}").convert("RGB")
    return im.crop(box) if box else im


# ---------- Claw Machine: the game
K = "ClawMachine"
save_slot(shot("p_drop2.png", CAB), K, "cover", (1200, 1600), (0.5, 0.45))
save_slot(shot("p_move.png", CAB), K, "g1")
save_slot(shot("p_top.png", TOP), K, "g2")
save_slot(Image.open(f"{CLAW}/Blender/previews/claws.png"), K, "g3")
dolls = [Image.open(p).convert("RGBA") for p in sorted(glob.glob(f"{CLAW}/Unity/Assets/ClawMachine/Prizes/Previews/*.png"))]
row = paper(1600, 700).convert("RGBA"); w = 1600 // len(dolls)
for i, d in enumerate(dolls):
    d.thumbnail((w - 20, 520), Image.LANCZOS)
    row.alpha_composite(d, (i * w + (w - d.width) // 2, (700 - d.height) // 2))
save_slot(row, K, "g4")

img = paper(); title_tag(img, "Claw Machine")
photo(img, shot("p_top.png", TOP), (72, 270, 396, 842), focus=(0.4, 0.4))
photo(img, shot("p_drop2.png", CAB), (451, 276, 763, 842), focus=(0.45, 0.35))
cab = shot("p_idle.png", CAB); s = 700 / cab.height
cab = cab.resize((int(cab.width * s), 700), Image.LANCZOS)
X0, Y0 = 795, 150
place(img, cab, (X0, Y0))
P = lambda x, y: (X0 + (x - CAB[0]) * s, Y0 + (y - CAB[1]) * s)   # point in the 1200 x 1500 capture -> board
d = ImageDraw.Draw(img)
leader(d, "Claw on a rope joint:|it swings and slips", (1320, 150), P(500, 360))
leader(d, "Rag-doll plush prizes", (1320, 420), P(720, 680))
leader(d, "Prize chute", (1320, 560), P(470, 760))
leader(d, "Tuned friction:|prizes slip off|the glass", (1320, 680), P(930, 520))
img.save(f"{os.path.dirname(os.path.abspath(__file__))}/../../Assets/_Portfolio/Content/Projects/Images/{K}/{K}_exploded.jpg", quality=88)

# ---------- Claw Controller: the product
K = "ClawController"
save_slot(render("12_assembly_front.png"), K, "cover", (1600, 1200))
# g1: the real printed controller (photo in G:/My Drive/PortfolioInbox/ClawController)
save_slot(ImageOps.exif_transpose(Image.open("G:/My Drive/PortfolioInbox/ClawController/claw-controller-printed.jpg")), K, "g1")
save_slot(render("40_solidworks_closed_trimetric.jpg", (900, 0, 2300, 1211)), K, "g2")
save_slot(render("13_assembly_open_top.png"), K, "g3")
save_slot(render("07_all_parts_print_layout.png"), K, "g4")
save_slot(Image.open(f"{NOTES}/controller-prototype-wiring.jpg"), K, "g5")
save_slot(render("10_ball_assembled.png", (250, 0, 1250, 1000)), K, "g6")

img = paper(); title_tag(img, "Claw Controller")
photo(img, f"{NOTES}/controller-prototype-wiring.jpg", (72, 270, 396, 842))
photo(img, render("10_ball_assembled.png"), (451, 276, 763, 842))
ex = render("20_boards_exploded.png", (60, 20, 1440, 960)); s = 740 / ex.width
place(img, ex.resize((740, int(ex.height * s)), Image.LANCZOS), (810, 230))
img.save(f"{os.path.dirname(os.path.abspath(__file__))}/../../Assets/_Portfolio/Content/Projects/Images/{K}/{K}_exploded.jpg", quality=88)
print("ok")
