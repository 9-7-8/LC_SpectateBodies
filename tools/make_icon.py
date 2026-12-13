"""python -I tools/make_icon.py
Draws release/icon.png (256x256) with code alone: a body lying on the floor inside the orbit of a spectator camera."""
import os
from PIL import Image, ImageDraw

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
K = 4
N = 256 * K
s = lambda *v: [x * K for x in v]
im = Image.new("RGB", (N, N), (13, 16, 20))
d = ImageDraw.Draw(im)
for i in range(0, N, 32 * K):
    d.line([(i, 0), (i, N)], fill=(24, 30, 37), width=K)
    d.line([(0, i), (N, i)], fill=(24, 30, 37), width=K)
SUIT, DARK, TEAL, RED = (214, 120, 52), (90, 98, 108), (64, 214, 196), (190, 40, 36)
# the floor and a pool of blood
d.line(s(30, 176, 226, 176), fill=DARK, width=4 * K)
d.ellipse(s(70, 164, 190, 188), fill=RED)
# the body, lying down: helmet, torso, legs, an arm
d.ellipse(s(52, 138, 86, 170), fill=SUIT)
d.ellipse(s(60, 146, 78, 160), fill=DARK)
d.rounded_rectangle(s(84, 142, 150, 170), radius=8 * K, fill=SUIT)
d.rounded_rectangle(s(146, 150, 204, 166), radius=6 * K, fill=SUIT)
d.rounded_rectangle(s(96, 124, 140, 136), radius=5 * K, fill=SUIT)
# the spectator camera's orbit and the camera on it, looking at the body
d.ellipse(s(24, 60, 232, 220), outline=TEAL, width=5 * K)
d.rectangle(s(150, 44, 186, 70), fill=TEAL)
d.polygon([(186 * K, 50 * K), (202 * K, 42 * K), (202 * K, 72 * K), (186 * K, 64 * K)], fill=TEAL)
d.ellipse(s(158, 50, 172, 64), fill=(13, 16, 20))
os.makedirs(os.path.join(ROOT, "release"), exist_ok=True)
out = os.path.join(ROOT, "release", "icon.png")
im.resize((256, 256), Image.LANCZOS).save(out)
print("saved", out, os.path.getsize(out), "bytes")
