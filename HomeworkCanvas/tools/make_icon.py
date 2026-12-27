import math, os
from PIL import Image, ImageDraw, ImageFilter

OUT = os.environ.get("ICON_OUT", os.path.dirname(os.path.abspath(__file__)))
os.makedirs(OUT, exist_ok=True)
S = 1024
SS = 2  # supersample factor for shape drawing
W = S * SS

# ---------- helpers ----------
def lerp(a, b, t):
    return tuple(int(round(a[i] + (b[i] - a[i]) * t)) for i in range(3))

def gradient(size, c1, c2, angle=45):
    w, h = size
    img = Image.new("RGB", (w, h))
    px = img.load()
    rad = math.radians(angle)
    dx, dy = math.cos(rad), math.sin(rad)
    # projection range
    vals = [0, w * dx, h * dy, w * dx + h * dy]
    lo, hi = min(vals), max(vals)
    for y in range(h):
        for x in range(w):
            t = ((x * dx + y * dy) - lo) / (hi - lo)
            px[x, y] = lerp(c1, c2, max(0.0, min(1.0, t)))
    return img

def rounded_mask(size, radius):
    m = Image.new("L", size, 0)
    d = ImageDraw.Draw(m)
    d.rounded_rectangle([0, 0, size[0]-1, size[1]-1], radius=radius, fill=255)
    return m

# ---------- canvas ----------
canvas = Image.new("RGBA", (W, W), (0, 0, 0, 0))

# background gradient
bg = gradient((W, W), (6, 182, 212), (67, 56, 202), angle=52).convert("RGBA")
# softer third tone overlay bottom-left
overlay = Image.new("RGBA", (W, W), (0, 0, 0, 0))
od = ImageDraw.Draw(overlay)
od.ellipse([-W*0.45, W*0.48, W*0.75, W*1.35], fill=(14, 116, 233, 110))
overlay = overlay.filter(ImageFilter.GaussianBlur(W//7))
bg = Image.alpha_composite(bg, overlay)

# top-left glow
glow = Image.new("RGBA", (W, W), (0, 0, 0, 0))
gd = ImageDraw.Draw(glow)
gd.ellipse([-W*0.3, -W*0.45, W*0.75, W*0.5], fill=(103, 232, 249, 130))
glow = glow.filter(ImageFilter.GaussianBlur(W//8))
bg = Image.alpha_composite(bg, glow)

# rounded clip
mask = rounded_mask((W, W), int(W * 0.225))
canvas.paste(bg, (0, 0), mask)

# vignette / depth at bottom
vig = Image.new("RGBA", (W, W), (0, 0, 0, 0))
vd = ImageDraw.Draw(vig)
vd.ellipse([-W*0.2, W*0.55, W*1.2, W*1.35], fill=(12, 18, 60, 90))
vig = vig.filter(ImageFilter.GaussianBlur(W//8))
canvas = Image.alpha_composite(canvas, Image.composite(vig, Image.new("RGBA", (W, W), (0,0,0,0)), mask))

d = ImageDraw.Draw(canvas, "RGBA")

# ---------- document card ----------
card_w, card_h = int(W*0.50), int(W*0.62)
cx, cy = int(W*0.47), int(W*0.50)
left, top = cx - card_w//2, cy - card_h//2
right, bottom = cx + card_w//2, cy + card_h//2
shadow = Image.new("RGBA", (W, W), (0,0,0,0))
sd = ImageDraw.Draw(shadow)
sd.rounded_rectangle([left-W*0.018, top+W*0.035, right+W*0.018, bottom+W*0.055], radius=int(W*0.055), fill=(8, 20, 55, 115))
shadow = shadow.filter(ImageFilter.GaussianBlur(int(W*0.035)))
canvas = Image.alpha_composite(canvas, shadow)
d = ImageDraw.Draw(canvas, "RGBA")
d.rounded_rectangle([left, top, right, bottom], radius=int(W*0.052), fill=(255, 255, 255, 246))
# subtle card top highlight
d.rounded_rectangle([left+3, top+3, right-3, bottom-3], radius=int(W*0.050), outline=(255,255,255,120), width=max(2, W//400))

# binding holes
hole_r = int(W*0.010)
for i in range(3):
    hy = top + int(card_h*0.16) + i*int(card_h*0.085)
    d.ellipse([left+int(card_w*0.10)-hole_r, hy-hole_r, left+int(card_w*0.10)+hole_r, hy+hole_r], fill=(191, 219, 254, 255))
    d.line([left+int(card_w*0.16), hy, right-int(card_w*0.14), hy], fill=(203, 213, 225, 255), width=max(4, W//150))
# rows with checkmarks
row_y = top + int(card_h*0.42)
for i in range(3):
    y = row_y + i*int(card_h*0.17)
    r = int(W*0.025)
    x = left + int(card_w*0.20)
    col = (34, 211, 238, 255) if i != 1 else (129, 140, 248, 255)
    d.ellipse([x-r, y-r, x+r, y+r], fill=col)
    # check
    d.line([(x-r*0.45, y), (x-r*0.08, y+r*0.38), (x+r*0.50, y-r*0.38)], fill=(255,255,255,255), width=max(4, W//170), joint="curve")
    d.rounded_rectangle([x+r*1.5, y-r*0.20, right-int(card_w*0.12), y+r*0.20], radius=r, fill=(226, 232, 240, 255))
    if i == 2:
        d.rounded_rectangle([x+r*1.5, y-r*0.20, x+r*1.5 + int((right-int(card_w*0.12) - (x+r*1.5))*0.72), y+r*0.20], radius=r, fill=(148, 163, 184, 255))

# ---------- pencil ----------
# pencil from lower-left to upper-right across card corner
def rot(p, ang, c):
    s, co = math.sin(ang), math.cos(ang)
    x, y = p[0]-c[0], p[1]-c[1]
    return (c[0] + x*co - y*s, c[1] + x*s + y*co)

ang = math.radians(-38)
pc = (W*0.67, W*0.68)
length, thick = W*0.37, W*0.085
p0 = (pc[0]-length/2, pc[1]); p1 = (pc[0]+length/2, pc[1])
body = [rot((p0[0], p0[1]-thick/2), ang, pc), rot((p1[0]-length*0.18, p1[1]-thick/2), ang, pc),
        rot((p1[0]-length*0.18, p1[1]+thick/2), ang, pc), rot((p0[0], p0[1]+thick/2), ang, pc)]
# shadow
pshadow = Image.new("RGBA", (W, W), (0,0,0,0))
pd = ImageDraw.Draw(pshadow)
pd.polygon([(x+W*0.015, y+W*0.025) for x,y in body], fill=(8, 20, 55, 110))
pshadow = pshadow.filter(ImageFilter.GaussianBlur(W//100))
canvas = Image.alpha_composite(canvas, pshadow)
d = ImageDraw.Draw(canvas, "RGBA")
d.polygon(body, fill=(251, 146, 60, 255))
# pencil facet
facet = [rot((p0[0], p0[1]-thick/2), ang, pc), rot((p1[0]-length*0.18, p1[1]-thick/2), ang, pc),
         rot((p1[0]-length*0.18, p1[1]+thick*0.02), ang, pc), rot((p0[0], p0[1]+thick*0.02), ang, pc)]
d.polygon(facet, fill=(253, 186, 116, 255))
# tip
tip_base_x = p1[0]-length*0.18
tip = [rot((tip_base_x, p1[1]-thick/2), ang, pc), rot((p1[0], p1[1]), ang, pc), rot((tip_base_x, p1[1]+thick/2), ang, pc)]
d.polygon(tip, fill=(254, 240, 138, 255))
lead = [rot((p1[0]-length*0.055, p1[1]-thick*0.17), ang, pc), rot((p1[0], p1[1]), ang, pc), rot((p1[0]-length*0.055, p1[1]+thick*0.17), ang, pc)]
d.polygon(lead, fill=(51, 65, 85, 255))
# eraser
eb = [rot((p0[0], p0[1]-thick/2), ang, pc), rot((p0[0]+length*0.08, p0[1]-thick/2), ang, pc),
      rot((p0[0]+length*0.08, p0[1]+thick/2), ang, pc), rot((p0[0], p0[1]+thick/2), ang, pc)]
d.polygon(eb, fill=(244, 114, 182, 255))
# band
band = [rot((p0[0]+length*0.08, p0[1]-thick/2), ang, pc), rot((p0[0]+length*0.105, p0[1]-thick/2), ang, pc),
        rot((p0[0]+length*0.105, p0[1]+thick/2), ang, pc), rot((p0[0]+length*0.08, p0[1]+thick/2), ang, pc)]
d.polygon(band, fill=(226, 232, 240, 255))

# sparkles
for (sx, sy, r) in [(W*0.25, W*0.24, W*0.016), (W*0.79, W*0.28, W*0.010), (W*0.22, W*0.72, W*0.009)]:
    d.ellipse([sx-r, sy-r, sx+r, sy+r], fill=(255,255,255,180))

# downscale
icon = canvas.resize((S, S), Image.LANCZOS)
icon.save(os.path.join(OUT, "AppIcon.png"), "PNG")

ico_sizes = [(16,16),(20,20),(24,24),(32,32),(40,40),(48,48),(64,64),(128,128),(256,256)]
icon.save(os.path.join(OUT, "AppIcon.ico"), format="ICO", sizes=ico_sizes)
print("wrote", OUT)
