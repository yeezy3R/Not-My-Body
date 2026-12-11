"""320x180 opaque backgrounds. Floor surface at y=152 everywhere."""
import math
import random
import numpy as np
from PIL import Image, ImageDraw
from palette import P, OUT, mix, shade, light, map_rgba

W, H = 320, 180
FLOOR = 152


def new(c, w=W, h=H):
    im = Image.new('RGBA', (w, h), (*c, 255))
    return im, ImageDraw.Draw(im)


def R(d, x0, y0, x1, y1, c, outline=None):
    d.rectangle([x0, y0, x1, y1], fill=(*c, 255), outline=(*outline, 255) if outline else None)


def finish(im, mode, amt=1.0):
    a = np.array(im)
    a[..., 3] = 255
    if mode:
        a = map_rgba(a, mode, amt, keep_outline=False)
    return Image.fromarray(a, 'RGBA')


def vgrad(d, x0, y0, x1, y1, c0, c1, steps=None):
    hgt = y1 - y0 + 1
    for i in range(hgt):
        t = i / max(1, hgt - 1)
        if steps:
            t = round(t * steps) / steps
        d.line([x0, y0 + i, x1, y0 + i], fill=(*mix(c0, c1, t), 255))


def dither_band(d, x0, x1, y, c):
    for x in range(x0, x1 + 1, 2):
        d.point((x + (y % 2), y), fill=(*c, 255))


# ------------------------------------------------------------ outside street
def street_strip(w, seed, sky0, sky1, bcols, win_c, h=70):
    im, d = new(sky0, w, h)
    vgrad(d, 0, 0, w - 1, h - 1, sky0, sky1, steps=6)
    rnd = random.Random(seed)
    # far buildings
    x = 0
    while x < w:
        bw = rnd.randint(14, 30); bh = rnd.randint(18, 40)
        R(d, x, h - bh - 14, x + bw, h, bcols[0])
        x += bw + rnd.randint(0, 4)
    x = rnd.randint(-10, 0)
    while x < w:
        bw = rnd.randint(22, 44); bh = rnd.randint(14, 34)
        c = rnd.choice(bcols[1:])
        R(d, x, h - bh - 6, x + bw, h, c)
        R(d, x, h - bh - 6, x + bw, h - bh - 5, light(c, .25))
        for wy in range(h - bh, h - 10, 6):
            for wx in range(x + 3, x + bw - 3, 6):
                R(d, wx, wy, wx + 2, wy + 2, win_c)
        x += bw + rnd.randint(2, 10)
    # trees + lamp posts
    for i in range(6):
        tx = rnd.randint(0, w)
        d.ellipse([tx - 7, h - 24, tx + 7, h - 10], fill=(*bcols[-1], 255))
        R(d, tx - 1, h - 12, tx, h - 6, shade(bcols[-1], .4))
    # pavement
    R(d, 0, h - 6, w, h, light(bcols[0], .3))
    return im


# ------------------------------------------------------------ bus (real)
def bus_real():
    wall = P['cream']; panel = mix(P['teal'], P['gray_l'], .35)
    im, d = new(wall)
    # ceiling
    R(d, 0, 0, W, 12, P['gray_l']); R(d, 0, 12, W, 13, P['gray'])
    for x in range(70, W, 64):
        R(d, x, 4, x + 40, 7, P['white']); R(d, x, 8, x + 40, 8, P['gray'])
    # advert band
    R(d, 54, 15, W, 29, mix(wall, P['gray_l'], .5))
    rnd = random.Random(2)
    for x in range(60, W - 30, 52):
        c = rnd.choice([P['yellow'], P['pink'], P['lime'], P['cyan']])
        R(d, x, 17, x + 44, 27, c, outline=shade(c, .4))
        R(d, x + 4, 20, x + 22, 21, P['white']); R(d, x + 4, 23, x + 16, 24, P['white'])
        d.ellipse([x + 30, 18, x + 40, 26], fill=(*light(c, .5), 255))
    # windows
    out = street_strip(W, 11, P['white'], P['gray_l'], [P['gray_l'], P['gray'], P['lilac'], P['brown_l'], P['green']],
                       P['yellow_l'])
    wins = [(62, 120), (128, 186), (194, 252), (260, 316)]
    for x0, x1 in wins:
        R(d, x0 - 2, 32, x1 + 2, 98, P['gray_d'])
        im.paste(out.crop((x0, 0, x1 + 1, 63)), (x0, 34))
        # glass sheen
        for k in range(3):
            d.line([x0 + 6 + k * 3, 94, x0 + 28 + k * 3, 36], fill=(*P['white'], 255))
        R(d, x0, 34, x1, 35, P['gray']); R(d, x0, 64, x1, 65, P['gray_d'])   # sliding frame
        d.rectangle([x0 - 2, 32, x1 + 2, 98], outline=(*OUT, 255))
    # lower wall panel
    R(d, 54, 100, W, FLOOR - 1, panel)
    R(d, 54, 100, W, 103, shade(panel, .25)); R(d, 54, 104, W, 104, light(panel, .3))
    for x in range(70, W, 64):
        R(d, x, 130, x + 30, 140, shade(panel, .2))
        for gx in range(x + 2, x + 30, 4):
            R(d, gx, 132, gx + 1, 138, shade(panel, .45))
    # stop button
    R(d, 228, 108, 238, 118, P['gray_d']); d.ellipse([230, 110, 236, 116], fill=(*P['red'], 255))
    # door (left)
    R(d, 0, 14, 53, FLOOR, P['gray'])
    for x0 in (4, 28):
        R(d, x0, 22, x0 + 20, 148, P['gray_d'])
        im.paste(out.crop((x0 + 2, 0, x0 + 19, 63)), (x0 + 2, 26))
        R(d, x0 + 2, 90, x0 + 18, 146, mix(P['gray_l'], P['white'], .4))
        im.paste(out.crop((x0 + 2, 4, x0 + 19, 60)).resize((17, 56)), (x0 + 2, 90))
        d.line([x0 + 4, 140, x0 + 16, 96], fill=(*P['white'], 255))
        R(d, x0 + 2, 88, x0 + 18, 89, P['gray_d'])
        d.rectangle([x0, 22, x0 + 20, 148], outline=(*OUT, 255))
    # handrails + straps
    rail = P['yellow']
    R(d, 54, 22, W, 24, rail); R(d, 54, 24, W, 24, shade(rail, .3))
    for x in range(70, W, 26):
        d.line([x, 25, x, 36], fill=(*P['ink'], 255))
        d.ellipse([x - 3, 36, x + 3, 43], outline=(*P['ink'], 255), width=2)
    for px in (52, 124, 190, 256):
        R(d, px, 24, px + 2, FLOOR - 1, rail); R(d, px + 2, 24, px + 2, FLOOR - 1, shade(rail, .35))
        R(d, px, 24, px, FLOOR - 1, light(rail, .4))
        R(d, px - 1, FLOOR - 3, px + 3, FLOOR - 1, P['gray_d'])
    # floor
    R(d, 50, FLOOR, W, H, P['ink'])
    R(d, 50, FLOOR, W, FLOOR + 6, P['gray_d'])
    for x in range(50, W, 4):
        R(d, x, FLOOR + 1, x + 1, FLOOR + 5, P['gray'])
    R(d, 0, FLOOR + 7, W, FLOOR + 8, OUT)
    for y in range(FLOOR + 10, H, 6):
        R(d, 0, y, W, y, shade(P['ink'], .3))
    # entrance step well (x 0..50): tread 1 at y=157 (x 20..49), tread 2 at y=162 (x 0..19)
    R(d, 0, FLOOR, 49, H, P['ink'])
    R(d, 20, 157, 49, 160, P['gray_d']); R(d, 20, 157, 49, 157, P['yellow'])
    R(d, 0, 162, 19, 165, P['gray_d']); R(d, 0, 162, 19, 162, P['yellow'])
    R(d, 49, FLOOR, 50, 157, P['gray_d']); R(d, 50, FLOOR, 53, FLOOR, P['yellow'])
    R(d, 19, 157, 20, 162, P['gray_d'])
    R(d, 0, 166, 49, H, OUT)
    return finish(im, 'real', 1.0)


# ------------------------------------------------------------ bus (thought, tileable)
def bus_thought():
    TW = W
    big, d = new(P['pink'], TW * 3, H)
    wall = P['pink']; wall2 = P['orange']

    def wob(x, y, a=3.0, k=2):
        return a * math.sin(2 * math.pi * k * x / TW + y * 0.05)
    # wall gradient bands (vertical stripes of slightly varied pink, periodic)
    for x in range(TW * 3):
        t = 0.5 + 0.5 * math.sin(2 * math.pi * 4 * x / TW)
        d.line([x, 0, x, FLOOR], fill=(*mix(P['pink'], P['lilac'], t * .35), 255))
    # ceiling with perspective lines (wobbly)
    vgrad(d, 0, 0, TW * 3 - 1, 22, P['purple'], P['pink'], steps=5)
    for x in range(0, TW * 3, 20):
        d.line([x, 0, x + 10 + wob(x, 0, 4), 22], fill=(*P['lilac'], 255), width=1)
    # wavy rail
    rnd = random.Random(42)
    clouds = [(rnd.randint(0, TW), rnd.randint(42, 80), rnd.randint(8, 14)) for _ in range(7)]
    for tile in range(3):
        ox = tile * TW
        for wi in range(4):
            x0 = ox + wi * 80 + 10
            x1 = x0 + 62
            tl = (x0 + 3, 34 + 3 * math.sin(wi * 1.7)); tr = (x1 + 4, 30 + 4 * math.cos(wi * 2.1))
            br = (x1 - 2, 102 + 3 * math.sin(wi * 2.9)); bl = (x0 - 3, 98 + 4 * math.cos(wi * 1.3))
            frame = [(tl[0] - 4, tl[1] - 4), (tr[0] + 4, tr[1] - 4), (br[0] + 4, br[1] + 4), (bl[0] - 4, bl[1] + 4)]
            d.polygon(frame, fill=(*P['yellow'], 255), outline=(*OUT, 255))
            d.polygon([tl, tr, br, bl], fill=(*P['cyan'], 255), outline=(*OUT, 255))
        # sky gradient inside windows: horizontal light band
    # clouds and sky (drawn through a mask of window pixels)
    a = np.array(big)
    cyan = np.all(a[..., :3] == np.array(P['cyan']), axis=-1)
    sky, sd = new(P['cyan'], TW * 3, H)
    vgrad(sd, 0, 25, TW * 3 - 1, 110, P['blue'], P['cyan'], steps=5)
    for tile in range(3):
        for cx, cy, r in clouds:
            cx += tile * TW
            for dx, dy, rr in [(0, 0, r), (-r, 3, r * .7), (r, 3, r * .75), (r * .4, -r * .5, r * .7)]:
                sd.ellipse([cx + dx - rr - 1, cy + dy - rr * .8 - 1, cx + dx + rr + 1, cy + dy + rr * .8 + 1],
                           fill=(*OUT, 255))
            for dx, dy, rr in [(0, 0, r), (-r, 3, r * .7), (r, 3, r * .75), (r * .4, -r * .5, r * .7)]:
                sd.ellipse([cx + dx - rr, cy + dy - rr * .8, cx + dx + rr, cy + dy + rr * .8], fill=(*P['white'], 255))
            sd.ellipse([cx - r * .5, cy + 2, cx + r * .9, cy + r * .6], fill=(*P['gray_l'], 255))
        # tiny buildings tumbling at the bottom of the windows
        for bx in range(0, TW, 23):
            bh = 6 + (bx * 7) % 13
            sd.polygon([(tile * TW + bx, 104), (tile * TW + bx + 3, 104 - bh), (tile * TW + bx + 16, 102 - bh),
                        (tile * TW + bx + 18, 104)], fill=(*P['purple'], 255), outline=(*OUT, 255))
    sa = np.array(sky)
    a[cyan] = sa[cyan]
    big = Image.fromarray(a, 'RGBA'); d = ImageDraw.Draw(big)
    # rail with straps
    for x in range(TW * 3):
        y = 22 + wob(x, 0, 2.5, 3)
        d.rectangle([x, y, x, y + 2], fill=(*P['lime'], 255))
        d.point((x, y + 3), fill=(*OUT, 255)); d.point((x, y - 1), fill=(*OUT, 255))
    for x in range(10, TW * 3, 40):
        y = 22 + wob(x, 0, 2.5, 3)
        d.line([x, y + 3, x + 3, y + 14], fill=(*OUT, 255), width=1)
        d.ellipse([x - 1, y + 14, x + 8, y + 23], outline=(*OUT, 255), width=3)
        d.ellipse([x, y + 15, x + 7, y + 22], outline=(*P['yellow'], 255), width=1)
    # lower wall: zigzag orange band + dots
    R(d, 0, 108, TW * 3, FLOOR - 1, P['orange'])
    for x in range(0, TW * 3, 16):
        d.polygon([(x, 108), (x + 8, 116), (x + 16, 108)], fill=(*P['yellow'], 255))
    R(d, 0, 107, TW * 3, 107, OUT)
    for x in range(4, TW * 3, 20):
        for y in (126, 140):
            d.ellipse([x + (y % 20), y, x + (y % 20) + 5, y + 5], fill=(*P['red'], 255))
    # floor: perspective checker
    R(d, 0, FLOOR, TW * 3, H, P['purple'])
    for x in range(0, TW * 3, 16):
        for row, (y0, y1) in enumerate([(FLOOR, 158), (158, 166), (166, 180)]):
            if ((x // 16) + row) % 2 == 0:
                sh = row * 3
                d.polygon([(x - sh, y0), (x + 16 - sh, y0), (x + 16 - sh - 3, y1), (x - sh - 3, y1)],
                          fill=(*P['yellow'], 255))
    R(d, 0, FLOOR, TW * 3, FLOOR, OUT)
    # wobbly poles
    for tile in range(3):
        for px0 in (76, 236):
            for y in range(24, FLOOR):
                x = tile * TW + px0 + 4 * math.sin(y / 14.0 + px0)
                d.rectangle([x - 1, y, x + 3, y], fill=(*OUT, 255))
                d.rectangle([x, y, x + 2, y], fill=(*P['orange'], 255))
                d.point((x + 2, y), fill=(*P['red'], 255)); d.point((x, y), fill=(*P['yellow_l'], 255))
    im = big.crop((TW, 0, TW * 2, H))
    return finish(im, 'thought', .4)


# ------------------------------------------------------------ bakery
def draw_bread(d, x, y, kind, c, angry=False):
    o = (*OUT, 255)
    if kind == 'loaf':
        d.ellipse([x, y - 8, x + 14, y], fill=(*c, 255), outline=o)
        for k in range(3):
            d.line([x + 3 + k * 4, y - 6, x + 5 + k * 4, y - 3], fill=(*light(c, .4), 255))
    elif kind == 'round':
        d.ellipse([x, y - 9, x + 11, y], fill=(*c, 255), outline=o)
        d.line([x + 3, y - 5, x + 8, y - 5], fill=(*light(c, .45), 255))
    elif kind == 'baguette':
        d.polygon([(x, y), (x + 5, y - 22), (x + 9, y - 21), (x + 4, y + 1)], fill=(*c, 255), outline=o)
        for k in range(3):
            d.point((x + 4 + k, y - 6 - k * 6), fill=(*light(c, .45), 255))
    elif kind == 'croissant':
        d.chord([x, y - 8, x + 14, y + 6], 180, 360, fill=(*c, 255), outline=o)
        for k in (4, 7, 10):
            d.line([x + k, y - 6, x + k, y - 1], fill=(*shade(c, .3), 255))
    if angry:
        cx = x + 5
        d.point((cx, y - 5), fill=o); d.point((cx + 3, y - 5), fill=o)
        d.line([cx - 1, y - 7, cx, y - 6], fill=o); d.line([cx + 3, y - 6, cx + 4, y - 7], fill=o)


def bakery(thought=False):
    wall = P['lilac'] if thought else P['cream']
    im, d = new(wall)
    if thought:
        vgrad(d, 0, 0, W - 1, FLOOR, P['purple'], P['pink'], steps=7)
    else:
        vgrad(d, 0, 0, W - 1, 110, light(P['cream'], .2), P['cream'], steps=4)
    # stripes wallpaper
    for x in range(0, W, 12):
        R(d, x, 14, x + 3, 108, mix(wall if not thought else P['purple'], P['pink'] if thought else P['brown_l'], .18))
    # ceiling trim
    R(d, 0, 0, W, 8, P['brown'] if not thought else P['navy']); R(d, 0, 8, W, 9, OUT)
    # lower tiles
    tile = P['white'] if not thought else P['cyan']
    R(d, 0, 110, W, FLOOR - 1, tile)
    for y in range(110, FLOOR, 7):
        R(d, 0, y, W, y, P['gray_l'] if not thought else P['blue'])
    for x in range(0, W, 10):
        for y in range(110, FLOOR, 14):
            R(d, x, y, x, y + 6, P['gray_l'] if not thought else P['blue'])
            R(d, x + 5, y + 7, x + 5, y + 13, P['gray_l'] if not thought else P['blue'])
    R(d, 0, 108, W, 109, P['brown'])
    # window (left)
    R(d, 12, 30, 92, 104, P['brown_d'])
    if not thought:
        out = street_strip(80, 5, P['white'], P['gray_l'], [P['gray_l'], P['gray'], P['brown_l'], P['lilac'], P['green']],
                           P['yellow_l'], h=70)
        im.paste(out, (14, 32))
    else:
        R(d, 14, 32, 90, 102, P['navy'])
        vgrad(d, 14, 32, 90, 102, P['navy'], P['purple'], steps=5)
        for cx, cy in [(24, 44), (60, 40), (82, 52), (40, 58)]:
            d.ellipse([cx - 12, cy - 6, cx + 12, cy + 6], fill=(*shade(P['purple'], .4), 255))
        d.line([(58, 32), (52, 52), (60, 54), (48, 80)], fill=(*P['yellow'], 255), width=3)
        d.line([(58, 32), (52, 52), (60, 54), (48, 80)], fill=(*P['white'], 255), width=1)
        for i in range(20):
            x = 16 + (i * 37) % 74; y = 60 + (i * 13) % 40
            d.line([x, y, x - 2, y + 4], fill=(*P['cyan'], 255))
    R(d, 51, 30, 53, 104, P['brown_d']); R(d, 12, 66, 92, 67, P['brown_d'])
    d.rectangle([12, 30, 92, 104], outline=(*OUT, 255))
    R(d, 8, 104, 96, 108, P['brown_l']); d.rectangle([8, 104, 96, 108], outline=(*OUT, 255))
    # sign
    sc = P['brown_l'] if not thought else P['yellow']
    R(d, 160, 12, 266, 26, sc); d.rectangle([160, 12, 266, 26], outline=(*OUT, 255))
    draw_bread(d, 166, 23, 'croissant', P['orange']); draw_bread(d, 246, 24, 'round', P['orange'])
    if not thought:   # no pensamento os quadrados são a vida do monstro: desenha-os o BakeryPhase
        for x in range(186, 240, 8):
            R(d, x, 16, x + 5, 22, P['brown_d'])
    # shelves
    rnd = random.Random(7)
    breadc = [P['brown_l'], P['orange'], mix(P['brown_l'], P['brown'], .5)]
    for sy in (48, 72, 96):
        R(d, 112, sy, 316, sy + 3, P['brown']); R(d, 112, sy + 4, 316, sy + 4, OUT)
        x = 116
        while x < 300:
            kind = rnd.choice(['loaf', 'round', 'baguette', 'croissant', 'loaf'])
            c = rnd.choice(breadc)
            if thought:
                c = rnd.choice([P['orange'], P['yellow'], P['red']])
            draw_bread(d, x, sy - 1, kind, c, angry=thought and rnd.random() < .5)
            x += {'loaf': 17, 'round': 14, 'baguette': 11, 'croissant': 17}[kind]
    # baguette basket
    R(d, 292, 104, 314, 112, P['brown']); d.rectangle([292, 104, 314, 112], outline=(*OUT, 255))
    # counter (right 2/3)
    cx0 = 107
    top = P['brown_l'] if not thought else P['yellow']
    front = P['brown'] if not thought else P['red']
    R(d, cx0, 112, W, FLOOR - 1, front)
    for x in range(cx0 + 8, W, 16):
        R(d, x, 118, x + 1, FLOOR - 4, shade(front, .3))
    R(d, cx0 - 2, 108, W, 112, top); d.rectangle([cx0 - 2, 108, W + 2, 112], outline=(*OUT, 255))
    R(d, cx0, 113, W, 114, shade(front, .4))
    d.line([cx0, 112, cx0, FLOOR], fill=(*OUT, 255))
    # glass display
    gx0, gx1 = 140, 236
    glass = mix(P['cyan'], P['white'], .55) if not thought else P['cyan']
    R(d, gx0, 78, gx1, 107, glass)
    R(d, gx0, 92, gx1, 93, P['gray_l'])
    for i, x in enumerate(range(gx0 + 4, gx1 - 14, 16)):
        draw_bread(d, x, 91, 'croissant' if i % 2 else 'round', P['orange'] if i % 3 else P['pink'])
        draw_bread(d, x + 2, 106, 'loaf' if i % 2 else 'croissant', P['brown_l'] if not thought else P['yellow'])
    for k in range(2):
        d.line([gx0 + 8 + k * 5, 104, gx0 + 20 + k * 5, 80], fill=(*P['white'], 255))
    d.rectangle([gx0, 78, gx1, 107], outline=(*OUT, 255))
    # cash register
    R(d, 262, 92, 292, 107, P['gray'] if not thought else P['lime'])
    R(d, 266, 86, 286, 92, P['gray_d']); R(d, 268, 88, 284, 90, P['lime'] if not thought else P['yellow'])
    d.rectangle([262, 92, 292, 107], outline=(*OUT, 255)); d.rectangle([266, 86, 286, 92], outline=(*OUT, 255))
    for x in range(266, 290, 4):
        R(d, x, 96, x + 2, 97, P['white'])
    # hanging lamps
    for lx in (140, 220):
        d.line([lx, 9, lx, 30], fill=(*OUT, 255))
        d.chord([lx - 8, 28, lx + 8, 42], 180, 360, fill=(*(P['green_d'] if not thought else P['lime']), 255),
                outline=(*OUT, 255))
        d.ellipse([lx - 2, 33, lx + 2, 37], fill=(*P['yellow_l'], 255))
    # floor
    fl1, fl2 = (P['gray_l'], P['brown_l']) if not thought else (P['yellow'], P['purple'])
    R(d, 0, FLOOR, W, H, fl1)
    for row, (y0, y1) in enumerate([(FLOOR, 159), (159, 168), (168, 180)]):
        for x in range(-20, W + 20, 16):
            if ((x // 16) + row) % 2:
                s = row * 3
                d.polygon([(x - s, y0), (x + 16 - s, y0), (x + 13 - s, y1), (x - 3 - s, y1)], fill=(*fl2, 255))
    R(d, 0, FLOOR, W, FLOOR, OUT)
    if thought:
        # flour clouds
        for (cx, cy, r) in [(40, 128, 10), (110, 20, 8), (200, 60, 12), (300, 132, 9), (150, 140, 7), (280, 40, 7)]:
            for dx, dy, rr in [(0, 0, r), (-r, 2, r * .7), (r, 2, r * .7)]:
                d.ellipse([cx + dx - rr - 1, cy + dy - rr * .7 - 1, cx + dx + rr + 1, cy + dy + rr * .7 + 1],
                          fill=(*OUT, 255))
            for dx, dy, rr in [(0, 0, r), (-r, 2, r * .7), (r, 2, r * .7)]:
                d.ellipse([cx + dx - rr, cy + dy - rr * .7, cx + dx + rr, cy + dy + rr * .7], fill=(*P['white'], 255))
            d.ellipse([cx - r * .6, cy, cx + r * .6, cy + r * .5], fill=(*P['gray_l'], 255))
        a = np.array(im).astype(float)
        yy, xx = np.mgrid[0:H, 0:W]
        v = ((xx - W / 2) / (W * .62)) ** 2 + ((yy - H / 2) / (H * .62)) ** 2
        f = np.clip(1 - (v - .45) * .5, .6, 1)[..., None]
        a[..., :3] = a[..., :3] * f + np.array(P['purple']) * (1 - f)
        im = Image.fromarray(a.astype(np.uint8), 'RGBA')
        return finish(im, 'thought', .35)
    return finish(im, 'real', 1.0)


# ------------------------------------------------------------ bedroom
def bedroom(day=False):
    # day=True: the same room in the morning (the ending): blue sky and sun in the window, sunbeam, no night tint
    im, d = new(P['blue_d'])
    if day:
        vgrad(d, 0, 0, W - 1, FLOOR, P['lilac'], P['cream'], steps=5)
    else:
        vgrad(d, 0, 0, W - 1, FLOOR, P['navy'], P['blue_d'], steps=5)
    R(d, 46, 26, 126, 100, P['brown_d'])
    if day:
        # window with sun and clouds
        vgrad(d, 50, 30, 122, 96, P['cyan'], light(P['cyan'], .5), steps=4)
        d.ellipse([90, 36, 110, 56], fill=(*P['yellow_l'], 255))
        for cx, cy in ((62, 48), (104, 74)):
            d.ellipse([cx - 8, cy - 3, cx + 8, cy + 4], fill=(*P['white'], 255))
            d.ellipse([cx - 4, cy - 7, cx + 5, cy + 2], fill=(*P['white'], 255))
    else:
        # window with moon
        vgrad(d, 50, 30, 122, 96, P['navy'], P['blue_d'], steps=4)
        rnd = random.Random(9)
        for _ in range(18):
            d.point((rnd.randint(52, 120), rnd.randint(32, 94)), fill=(*P['yellow_l'], 255))
        d.ellipse([88, 36, 110, 58], fill=(*P['yellow_l'], 255))
        d.ellipse([82, 32, 102, 54], fill=(*P['navy'], 255))
    R(d, 85, 30, 87, 96, P['brown_d']); R(d, 50, 62, 122, 64, P['brown_d'])
    d.rectangle([46, 26, 126, 100], outline=(*OUT, 255))
    # curtains
    for x0, x1 in ((36, 52), (120, 136)):
        R(d, x0, 20, x1, 112, P['purple'])
        for x in range(x0 + 3, x1, 5):
            R(d, x, 22, x, 112, shade(P['purple'], .3))
        d.rectangle([x0, 20, x1, 112], outline=(*OUT, 255))
    R(d, 30, 18, 142, 20, P['gray']); d.rectangle([30, 18, 142, 20], outline=(*OUT, 255))
    # moonlight (or sunlight) beam
    a = np.array(im).astype(float)
    beam = Image.new('L', (W, H), 0)
    ImageDraw.Draw(beam).polygon([(52, 30), (122, 30), (240, FLOOR + 20), (110, FLOOR + 20)], fill=70 if day else 60)
    b = np.array(beam)[..., None] / 255.0
    a[..., :3] = a[..., :3] * (1 - b) + np.array(P['yellow_l' if day else 'lilac']) * b
    im = Image.fromarray(a.astype(np.uint8), 'RGBA'); d = ImageDraw.Draw(im)
    # poster + shelf
    R(d, 160, 40, 186, 72, P['teal']); d.ellipse([166, 46, 180, 60], fill=(*P['yellow'], 255))
    d.rectangle([160, 40, 186, 72], outline=(*OUT, 255))
    R(d, 196, 54, 236, 57, P['brown']); d.rectangle([196, 54, 236, 57], outline=(*OUT, 255))
    for i, x in enumerate(range(200, 228, 5)):
        c = [P['red'], P['green'], P['yellow'], P['blue'], P['pink'], P['lilac']][i]
        R(d, x, 44 - (i % 2) * 2, x + 3, 53, c)
    # bed (right)
    R(d, 296, 92, 304, FLOOR, P['brown']); d.rectangle([296, 92, 304, FLOOR], outline=(*OUT, 255))
    R(d, 186, 118, 300, 140, P['brown']); d.rectangle([186, 118, 300, 140], outline=(*OUT, 255))
    R(d, 190, 140, 196, FLOOR, P['brown_d'])
    R(d, 186, 108, 298, 120, P['white']); d.rectangle([186, 108, 298, 120], outline=(*OUT, 255))
    d.rounded_rectangle([268, 98, 294, 110], 4, fill=(*P['white'], 255), outline=(*OUT, 255))
    d.rounded_rectangle([184, 104, 266, 128], 5, fill=(*P['blue'], 255), outline=(*OUT, 255))
    for x in range(190, 262, 10):
        d.line([x, 106, x + 4, 126], fill=(*shade(P['blue'], .3), 255))
    # nightstand + clock
    R(d, 312, 124, W, FLOOR, P['brown']); R(d, 150, 124, 176, FLOOR, P['brown'])
    d.rectangle([150, 124, 176, FLOOR], outline=(*OUT, 255)); R(d, 152, 136, 174, 136, OUT)
    R(d, 154, 114, 170, 123, P['ink']); d.rectangle([154, 114, 170, 123], outline=(*OUT, 255))
    for x in (156, 160, 165):
        R(d, x, 117, x + 2, 120, P['red'])
    d.point((163, 117), fill=(*P['red'], 255)); d.point((163, 120), fill=(*P['red'], 255))
    # floor
    R(d, 0, FLOOR, W, H, P['brown_d'])
    for y in range(FLOOR + 6, H, 7):
        R(d, 0, y, W, y, shade(P['brown_d'], .3))
    for x in range(0, W, 30):
        R(d, x, FLOOR, x, H, shade(P['brown_d'], .3))
    R(d, 0, FLOOR, W, FLOOR, OUT)
    R(d, 60, 168, 140, 172, P['red_d'])  # rug edge
    a = np.array(im).astype(float)
    if day:
        a[..., :3] = a[..., :3] * .9 + np.array(P['yellow_l']) * .1   # warm morning light
    else:
        a[..., :3] = a[..., :3] * .62 + np.array(P['navy']) * .38   # night tint
    return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8), 'RGBA')


# ------------------------------------------------------------ menu
def skyline(seed, w, h, cols, win_c, lit=.35):
    im = Image.new('RGBA', (w, h), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    rnd = random.Random(seed)
    for layer, c in enumerate(cols):
        x = rnd.randint(-10, 0)
        while x < w:
            bw = rnd.randint(14, 30); bh = rnd.randint(14, h - 4) if layer == 0 else rnd.randint(10, h - 14)
            y0 = h - bh
            d.rectangle([x, y0, x + bw, h], fill=(*c, 255), outline=(*OUT, 255))
            if rnd.random() < .3:
                d.rectangle([x + bw // 2 - 1, y0 - 6, x + bw // 2, y0], fill=(*c, 255))
            for wy in range(y0 + 3, h - 3, 5):
                for wx in range(x + 3, x + bw - 2, 5):
                    if rnd.random() < lit:
                        d.rectangle([wx, wy, wx + 1, wy + 2], fill=(*win_c, 255))
            x += bw + rnd.randint(-2, 6)
    return im


def menu():
    im, d = new(P['navy'])
    vgrad(d, 0, 0, W - 1, H // 2, P['purple'], P['navy'], steps=8)
    vgrad(d, 0, H // 2, W - 1, H - 1, P['navy'], P['purple'], steps=8)
    rnd = random.Random(31)
    for _ in range(90):
        x, y = rnd.randint(0, W - 1), rnd.randint(30, 150)
        c = rnd.choice([P['white'], P['yellow_l'], P['lilac']])
        d.point((x, y), fill=(*c, 255))
        if rnd.random() < .12:
            for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                d.point((x + dx, y + dy), fill=(*P['lilac'], 255))
    # moon (crescent, left) and a mirrored one (right)
    def crescent(x0, y0, r, dx, dy, c):
        m = Image.new('L', (W, H), 0); md = ImageDraw.Draw(m)
        md.ellipse([x0, y0, x0 + r, y0 + r], fill=255); md.ellipse([x0 + dx, y0 + dy, x0 + dx + r, y0 + dy + r], fill=0)
        im.paste((*c, 255), (0, 0), m)
    crescent(22, 70, 20, 6, -4, P['yellow_l'])
    crescent(280, 92, 18, -5, 4, P['pink'])
    bottom = skyline(4, W, 52, [P['blue_d'], P['purple']], P['yellow'])
    top = skyline(8, W, 52, [P['purple'], P['pink']], P['cyan']).transpose(Image.FLIP_TOP_BOTTOM)
    im.alpha_composite(bottom, (0, H - 52)); im.alpha_composite(top, (0, 0))
    d = ImageDraw.Draw(im)
    # dreamy clouds
    for cx, cy in [(70, 60), (250, 64), (120, 124), (210, 118)]:
        for dx, rr in [(-8, 6), (0, 8), (9, 6)]:
            d.ellipse([cx + dx - rr, cy - rr * .6, cx + dx + rr, cy + rr * .6], fill=(*mix(P['lilac'], P['purple'], .4), 255))
    return finish(im, None)


# ------------------------------------------------------------ salon (fase 3)
def salon_real():
    """Salão real dessaturado. Porta x0-30, espaço das cadeiras de espera x40-90 (props), espelho x158-202 (vidro 160-200),
    balcão e caixa x236-296. A cadeira NÃO está desenhada (é um prop)."""
    im, d = new(P['cream'])
    vgrad(d, 0, 13, W - 1, FLOOR - 1, light(P['cream'], .15), mix(P['cream'], P['gray_l'], .3), steps=4)
    # teto com calhas de luz
    R(d, 0, 0, W, 12, P['gray_l']); R(d, 0, 12, W, 13, P['gray'])
    for lx in (60, 180, 260):
        R(d, lx - 14, 5, lx + 14, 8, P['white']); R(d, lx - 14, 9, lx + 14, 9, P['gray'])
    # rodapé de azulejo verde-azulado
    panel = mix(P['teal'], P['gray_l'], .35)
    R(d, 0, 110, W, FLOOR - 1, panel)
    R(d, 0, 110, W, 112, shade(panel, .25)); R(d, 0, 113, W, 113, light(panel, .3))
    for x in range(0, W, 20):
        d.line([x, 116, x, FLOOR - 1], fill=(*shade(panel, .2), 255))
    # quadro na parede
    R(d, 100, 30, 124, 56, P['pink'], outline=OUT)
    d.ellipse([106, 36, 118, 48], fill=(*P['yellow'], 255))
    # espelho por cima da cadeira (x 158-202, centro x 180)
    R(d, 158, 34, 202, 88, P['brown_d'], outline=OUT)
    glass = mix(P['cyan'], P['white'], .5)
    vgrad(d, 160, 36, 200, 86, light(glass, .3), mix(glass, P['blue'], .25), steps=4)
    for k in range(3):
        d.line([166 + k * 5, 84, 176 + k * 5, 40], fill=(*P['white'], 255))
    # prateleira com frascos
    R(d, 156, 102, 204, 104, P['brown'], outline=OUT)
    for x, c in [(162, P['red']), (172, P['lime']), (184, P['pink']), (194, P['yellow'])]:
        R(d, x, 92, x + 5, 101, c, outline=OUT)
    # porta à esquerda (x 0-30)
    R(d, 0, 14, 30, FLOOR - 1, P['brown'], outline=OUT)
    R(d, 4, 22, 26, 78, mix(P['cyan'], P['white'], .4), outline=OUT)
    d.line([8, 74, 18, 26], fill=(*P['white'], 255))
    R(d, 4, 88, 26, 146, P['brown_l'], outline=OUT)
    R(d, 22, 110, 24, 116, P['yellow'])
    # balcão (x 236-296) e caixa registadora (x 262-288)
    R(d, 236, 118, 296, 122, P['brown_l'], outline=OUT)
    R(d, 238, 123, 294, FLOOR - 1, P['brown'])
    for x in range(242, 296, 12):
        R(d, x, 128, x + 1, FLOOR - 4, shade(P['brown'], .3))
    R(d, 262, 100, 288, 117, P['gray'], outline=OUT)
    R(d, 266, 92, 284, 99, P['gray_d'], outline=OUT)
    R(d, 268, 94, 282, 97, P['lime'])
    for y in (104, 109):
        for x in range(266, 286, 4):
            R(d, x, y, x + 2, y + 1, P['white'])
    # poste de barbeiro (x 302-310)
    R(d, 302, 56, 310, 110, P['white'], outline=OUT)
    for k in range(0, 56, 8):
        d.line([302, 56 + k + 8, 310, 56 + k], fill=(*P['red'], 255), width=3)
    # chão quadriculado
    R(d, 0, FLOOR, W, H - 1, P['gray_l'])
    for row, (y0, y1) in enumerate([(FLOOR, 159), (159, 168), (168, H)]):
        for x in range(0, W, 16):
            if ((x // 16) + row) % 2:
                R(d, x, y0, min(x + 15, W - 1), y1 - 1, P['gray'])
    R(d, 0, FLOOR, W, FLOOR, OUT)
    return finish(im, 'real', 1.0)


def salon_thought():
    """Arena de boss saturada e cartoon. So x 0-160 aparece no ecra: o importante fica ai.
    Tesouras gigantes (x 14-120), espelho rachado (x 126-158), luzes de palco no teto."""
    rnd = random.Random(12)
    im, d = new(P['purple'])
    vgrad(d, 0, 0, W - 1, FLOOR, P['navy'], P['purple'], steps=6)
    # raios de palco vindos de cima (cor misturada, sem transparencia)
    for sx, c in [(30, P['yellow']), (100, P['cyan']), (170, P['pink'])]:
        d.polygon([(sx - 5, 0), (sx + 5, 0), (sx + 40, FLOOR), (sx - 30, FLOOR)],
                  fill=(*mix(P['purple'], c, .2), 255))
    # TEMA: o salão de pernas para o ar - o chão quadriculado é o teto e os móveis estão pendurados
    R(d, 0, 0, W, 9, P['gray_l'])
    for x in range(0, W, 12):
        if (x // 12) % 2:
            R(d, x, 0, min(x + 11, W - 1), 9, P['gray'])
    R(d, 0, 10, W, 10, OUT)
    for cx in (48, 108):          # cadeiras de barbeiro ao contrário (pé colado ao teto)
        R(d, cx - 8, 11, cx + 8, 12, P['gray_d'], outline=OUT)
        R(d, cx - 1, 13, cx + 1, 17, P['gray'])
        R(d, cx - 10, 18, cx + 10, 21, P['red'], outline=OUT)
        R(d, cx - 6, 22, cx, 23, P['red'], outline=OUT)
        d.polygon([(cx + 6, 22), (cx + 11, 21), (cx + 13, 36), (cx + 8, 38)], fill=(*P['red'], 255), outline=(*OUT, 255))
    R(d, 4, 11, 10, 44, P['white'], outline=OUT)   # poste de barbeiro de cabeça para baixo
    for k in range(0, 32, 6):
        d.line([4, 12 + k, 10, 18 + k], fill=(*P['red'], 255), width=2)
    # luzes de palco penduradas
    for x in (22, 78, 180, 240):
        d.line([x, 11, x, 14], fill=(*OUT, 255))
        d.ellipse([x - 5, 14, x + 5, 22], fill=(*P['yellow_l'], 255), outline=(*OUT, 255))
        d.ellipse([x - 2, 16, x + 2, 19], fill=(*P['white'], 255))
    # tesouras gigantes na parede (pivo em 80, 66)
    blade = P['gray_l']
    d.polygon([(33, 28), (39, 24), (117, 95), (111, 101)], fill=(*blade, 255), outline=(*OUT, 255))
    d.polygon([(33, 104), (39, 108), (117, 37), (111, 31)], fill=(*blade, 255), outline=(*OUT, 255))
    d.ellipse([14, 24, 36, 46], outline=(*OUT, 255), width=4)
    d.ellipse([14, 84, 36, 106], outline=(*OUT, 255), width=4)
    d.ellipse([76, 62, 84, 70], fill=(*P['yellow'], 255), outline=(*OUT, 255))
    # espelho rachado (x 126-158)
    d.rectangle([126, 18, 158, 92], fill=(*P['yellow'], 255), outline=(*OUT, 255))
    d.rectangle([130, 22, 154, 88], fill=(*mix(P['cyan'], P['white'], .3), 255))
    for pts in ([(136, 26), (141, 40), (137, 50), (146, 62), (140, 78)], [(150, 22), (146, 36), (152, 46)]):
        d.line(pts, fill=(*OUT, 255), width=1)
    # parede de baixo: listras vermelhas
    R(d, 0, 106, W, 107, OUT)
    for x in range(0, W, 16):
        R(d, x, 108, x + 7, FLOOR - 1, P['red'])
    # chao xadrez roxo/amarelo com fios de cabelo
    R(d, 0, FLOOR, W, H - 1, P['yellow'])
    for row, (y0, y1) in enumerate([(FLOOR, 159), (159, 168), (168, H)]):
        for x in range(0, W, 16):
            if ((x // 16) + row) % 2:
                R(d, x, y0, min(x + 15, W - 1), y1 - 1, P['purple'])
    R(d, 0, FLOOR, W, FLOOR, OUT)
    for _ in range(14):
        x, y = rnd.randint(0, W - 1), rnd.randint(FLOOR + 4, H - 2)
        d.line([x, y, x + rnd.randint(4, 8), y + rnd.randint(-2, 2)], fill=(*P['brown_d'], 255))
    return finish(im, 'thought', .4)



# ------------------------------------------------------------ fase 4: parque
def _leaf_clump(d, x, y, r, cols, seed):
    """Tufo de folhas: corpo escuro, meio-tom em cima à esquerda, folhinhas em bico e pontas a cair por baixo.
    cols = (escuro, médio, claro, brilho). O mesmo seed desenha o mesmo tufo (para repetir nas bordas)."""
    rnd = random.Random(seed)
    dark, mid, lit, hi = cols
    blobs = [(x + rnd.randint(-r, r), y + rnd.randint(-r // 3, r // 3), rnd.randint(r // 2, r)) for _ in range(5)]
    for bx, by, br in blobs:
        d.ellipse([bx - br, by - br * .8, bx + br, by + br * .8], fill=(*dark, 255))
    for bx, by, br in blobs:   # pontas em bico por baixo
        for k in range(3):
            tx = bx + rnd.randint(-br, br); ty = by + int(br * .6)
            d.polygon([(tx - 2, ty), (tx + 2, ty), (tx, ty + rnd.randint(3, 5))], fill=(*dark, 255))
    for bx, by, br in blobs:
        d.ellipse([bx - br * .8 - 1, by - br * .8 - 1, bx + br * .45, by + br * .2], fill=(*mid, 255))
    for k in range(r * 2):     # folhinhas (bicos para baixo) mais claras em cima
        bx, by, br = rnd.choice(blobs)
        lx = bx + rnd.randint(-br, br // 2); ly = by - rnd.randint(0, br)
        c = lit if rnd.random() < .75 else hi
        d.polygon([(lx - 2, ly), (lx + 1, ly), (lx - 1, ly + 3)], fill=(*c, 255))


def _park(thought):
    """Bosque visto de lado (troncos altos, copas cerradas em cima, arbustos e relva no chão);
    repete-se na horizontal (o que sai pela direita volta pela esquerda).
    No pensamento: as mesmas árvores com cores fortes, mais grades, fitas de maratona e papelinhos."""
    rnd = random.Random(44)
    im, d = new(P['navy'])

    def wrap(f, x, *a):
        for ox in (-W, 0, W):
            f(x + ox, *a)

    def clump(x, *a):
        _leaf_clump(d, x, *a)

    # céu escuro lá em cima e o interior do bosque (mais escuro em cima, mais claro junto ao chão)
    vgrad(d, 0, 0, W - 1, 14, mix(P['navy'], P['teal'], .25), mix(P['navy'], P['teal'], .45), steps=3)
    deep = mix(P['green_d'], P['navy'], .55)
    vgrad(d, 0, 15, W - 1, FLOOR, mix(deep, P['navy'], .25), mix(P['green_d'], P['teal'], .25), steps=6)
    # névoa clara em dois sítios (luz a entrar entre as árvores)
    for gx in (90, 250):
        def glow(x):
            for yy in range(60, FLOOR):
                half = int(40 * math.sqrt(max(0.0, 1 - ((yy - FLOOR) / (FLOOR - 60)) ** 2)))
                for xx in range(x - half, x + half + 1):
                    if 0 <= xx < W and (xx + yy) % 2 == 0:   # pontilhado: luz suave, sem bandas
                        r, g, b_, _ = im.getpixel((xx, yy))
                        d.point((xx, yy), fill=(*mix((r, g, b_), P['lime'], .12), 255))
        wrap(glow, gx)

    # troncos lá do fundo: finos e escuros
    far = mix(P['brown_d'], P['navy'], .4)
    for i in range(8):
        x0, w = 14 + i * 40 + rnd.randint(-8, 8), rnd.randint(4, 7)
        def ftrunk(x, w=w):
            R(d, x, 30, x + w, FLOOR - 4, far)
            R(d, x, 30, x, FLOOR - 4, mix(far, P['gray'], .2))
        wrap(ftrunk, x0)

    # copas do fundo (escuras)
    back_cols = (mix(P['green_d'], P['navy'], .5), mix(P['green_d'], P['navy'], .3), P['green_d'], mix(P['green_d'], P['green'], .4))
    for i in range(14):
        wrap(clump, i * 24 + rnd.randint(-6, 6), 34 + rnd.randint(-6, 10), 12, back_cols, 100 + i)
    for i in range(10):
        wrap(clump, 12 + i * 32 + rnd.randint(-6, 6), 54 + rnd.randint(-4, 6), 9, back_cols, 150 + i)

    # arbustos escuros junto ao chão, ao fundo
    for i in range(9):
        bx, br = i * 37 + rnd.randint(-8, 8), rnd.randint(12, 18)
        def dbush(x, br=br):
            d.ellipse([x - br, FLOOR - br - 2, x + br, FLOOR + br], fill=(*mix(P['green_d'], P['navy'], .35), 255))
            d.ellipse([x - br + 3, FLOOR - br, x + br - 5, FLOOR - br + 5], fill=(*P['green_d'], 255))
        wrap(dbush, bx)

    # árvores mais pequenas e de vários tipos no meio (entre os troncos grandes): redondas, pinheiros e abetos.
    # Um pouco escurecidas para ficarem atrás, como se estivessem mais longe.
    def depth(c, t=.3):
        return mix(c, deep, t)

    def round_tree(x, h, leaf, seed):
        top = FLOOR - h
        R(d, x - 2, top + h // 2, x + 2, FLOOR - 2, depth(P['brown']))
        d.polygon([(x - 5, FLOOR - 1), (x - 2, FLOOR - 6), (x + 2, FLOOR - 6), (x + 5, FLOOR - 1)], fill=(*depth(P['brown']), 255))
        r = max(8, h // 3)
        cols = (depth(shade(leaf, .35)), depth(leaf), depth(light(leaf, .2)), depth(light(leaf, .45)))
        clump(x, top + r, r, cols, seed)
        clump(x - r // 2, top + r + r // 2, r * 2 // 3, cols, seed + 1)
        clump(x + r // 2, top + r + r // 3, r * 2 // 3, cols, seed + 2)

    def pine_tree(x, h, leaf, seed):
        top = FLOOR - h
        R(d, x - 1, top + h // 3, x + 1, FLOOR - 2, depth(P['brown_d'], .2))
        dark, lit = depth(shade(leaf, .35)), depth(light(leaf, .2))
        tiers = 4
        for k in range(tiers):
            t0 = top + k * (h * 2 // 3) // tiers
            t1 = t0 + h // 4 + 2
            half = 4 + k * 3
            d.polygon([(x, t0), (x - half, t1), (x + half, t1)], fill=(*depth(leaf), 255))
            d.polygon([(x + 1, t0 + 2), (x + half, t1), (x + 1, t1)], fill=(*dark, 255))
            for sx in range(x - half, x + half, 3):   # serra por baixo
                d.polygon([(sx, t1), (sx + 2, t1), (sx + 1, t1 + 2)], fill=(*(dark if sx > x else depth(leaf)), 255))
            d.line([(x - 1, t0 + 3), (x - half + 2, t1 - 1)], fill=(*lit, 255))

    mids = [(50, 'round', 56, P['green']), (110, 'pine', 70, mix(P['teal'], P['green_d'], .5)),
            (166, 'round', 46, mix(P['lime'], P['green'], .5)), (232, 'pine', 62, mix(P['green'], P['green_d'], .4)),
            (296, 'round', 52, mix(P['green_d'], P['teal'], .3))]
    for i, (mx, kind, mh, leaf) in enumerate(mids):
        f = round_tree if kind == 'round' else pine_tree
        wrap(lambda x, f=f, mh=mh, leaf=leaf, i=i: f(x, mh, leaf, 500 + i * 10), mx)

    # troncos da frente: grossos, casca com riscos, bifurcam-se para dentro das copas
    tb, tl, td = P['brown'], mix(P['brown'], P['brown_l'], .55), mix(P['brown_d'], P['navy'], .2)
    trunks = [(18, 16), (82, 12), (138, 9), (196, 15), (262, 11)]
    for i, (tx, tw) in enumerate(trunks):
        seed = 300 + i
        def trunk(x, tw=tw, seed=seed):
            r2 = random.Random(seed)
            top = 26
            d.polygon([(x - 3, FLOOR - 1), (x + 1, FLOOR - 7), (x + tw - 1, FLOOR - 7), (x + tw + 3, FLOOR - 1)], fill=(*tb, 255))
            R(d, x, top, x + tw, FLOOR - 4, tb)
            R(d, x, top, x + 1, FLOOR - 4, tl)                       # luz à esquerda
            R(d, x + tw - 2, top, x + tw, FLOOR - 4, td)              # sombra à direita
            for k in range(tw * 2):                                   # riscos da casca
                bx, by = x + r2.randint(2, tw - 3), r2.randint(top + 4, FLOOR - 10)
                R(d, bx, by, bx, by + r2.randint(2, 5), r2.choice([td, td, tl]))
            # ramos que sobem para a copa
            d.polygon([(x + 2, top + 14), (x - 10, top - 4), (x - 6, top - 6), (x + 6, top + 8)], fill=(*tb, 255))
            d.polygon([(x + tw - 2, top + 12), (x + tw + 10, top - 6), (x + tw + 14, top - 4), (x + tw + 1, top + 16)], fill=(*td, 255))
        wrap(trunk, tx)

    # copas da frente (claras), por cima dos troncos
    front_cols = (P['green_d'], mix(P['green_d'], P['green'], .55), P['green'], mix(P['green'], P['lime'], .6))
    for i in range(16):
        wrap(clump, i * 21 + rnd.randint(-5, 5), 14 + rnd.randint(-4, 8), 13, front_cols, 200 + i)
    for i in range(10):                                               # pontas mais baixas a cair entre os troncos
        wrap(clump, 10 + i * 33 + rnd.randint(-6, 6), 34 + rnd.randint(0, 8), 7, front_cols, 260 + i)

    # arbustos azulados à frente, junto ao chão
    bush = mix(P['teal'], P['green_d'], .35)
    for i, (bx, br) in enumerate([(30, 18), (120, 13), (214, 17), (296, 14)]):
        def fbush(x, br=br, i=i):
            d.ellipse([x - br, FLOOR - br - 4, x + br, FLOOR + br - 2], fill=(*shade(bush, .15), 255))
            d.ellipse([x - br + 2, FLOOR - br - 3, x + br - 3, FLOOR - 3], fill=(*bush, 255))
            r2 = random.Random(400 + i)
            for k in range(br * 2):
                lx, ly = x + r2.randint(-br + 3, br - 4), FLOOR - br - 2 + r2.randint(0, br // 2 + 2)
                d.polygon([(lx - 2, ly), (lx + 1, ly), (lx - 1, ly + 2)], fill=(*light(bush, .3), 255))
        wrap(fbush, bx)

    # relva com tufos
    grass = mix(P['green'], P['lime'], .25)
    R(d, 0, FLOOR - 5, W, FLOOR - 1, grass)
    for x in range(0, W, 2):
        h = rnd.choice((1, 2, 3, 4))
        c = rnd.choice((grass, light(grass, .25), shade(grass, .15)))
        R(d, x, FLOOR - 5 - h, x, FLOOR - 5, c)

    if thought:
        # grades de maratona e fita a ondular entre as árvores
        for x in range(0, W, 8):
            R(d, x, 128, x + 1, FLOOR - 6, P['white'])
        R(d, 0, 128, W, 129, P['red']); R(d, 0, 140, W, 141, P['red'])
        for x in range(W):
            y = 64 + int(5 * math.sin(x / W * 2 * math.pi * 3))
            d.point((x, y), fill=(*P['yellow'], 255)); d.point((x, y + 1), fill=(*P['red'], 255))
        for i in range(50):
            x, y = rnd.randrange(W), rnd.randrange(50, 120)
            c = rnd.choice([P['red'], P['yellow'], P['pink'], P['white'], P['cyan']])
            R(d, x, y, x + 1, y + rnd.randint(0, 1), c)

    # caminho de terra batida (no pensamento, a pista)
    path = P['brown_l'] if not thought else P['orange']
    R(d, 0, FLOOR, W, H - 1, path)
    R(d, 0, FLOOR, W, FLOOR, OUT)
    R(d, 0, FLOOR + 1, W, FLOOR + 2, light(path, .25))
    for i in range(70):
        x, y = rnd.randrange(W), rnd.randrange(FLOOR + 4, H - 1)
        d.point((x, y), fill=(*shade(path, .25), 255))
    if thought:
        for x in range(0, W, 24):   # marcas da pista
            R(d, x, 166, x + 11, 167, P['white'])
    return finish(im, 'thought' if thought else 'real', 1.0 if thought else .6)


def park_real():
    return _park(False)


def park_thought():
    return _park(True)


# ------------------------------------------------------------ fase 5: sala de espera
def _pot(d, x, y, w, h):
    """Vaso escuro com aba (x = centro, y = topo)."""
    pot = mix(P['red_d'], P['navy'], .35)
    d.polygon([(x - w // 2 + 1, y + 3), (x + w // 2 - 1, y + 3), (x + w // 2 - 3, y + h), (x - w // 2 + 3, y + h)], fill=(*pot, 255), outline=(*OUT, 255))
    R(d, x - w // 2, y, x + w // 2, y + 3, light(pot, .2), outline=OUT)


def _leaf(d, x0, y0, x1, y1, w, c, line=OUT):
    """Folha em bico do pe (x0,y0) a ponta (x1,y1), com nervura clara."""
    mx, my = (x0 + x1) / 2, (y0 + y1) / 2
    dx, dy = x1 - x0, y1 - y0
    n = math.hypot(dx, dy) or 1
    ox, oy = -dy / n * w, dx / n * w
    d.polygon([(x0, y0), (mx + ox, my + oy), (x1, y1), (mx - ox, my - oy)], fill=(*c, 255), outline=(*line, 255))
    d.line([(x0, y0), ((x0 + 2 * x1) / 3, (y0 + 2 * y1) / 3)], fill=(*light(c, .3), 255))


def _waiting_plants(d):
    """Canto das plantas (x 0-31, antes das cadeiras): um vaso pendurado do teto com ramos a cair,
    uma arvorezinha redonda com flores e tronco torcido, folhas largas e um arbusto pequeno."""
    rnd = random.Random(8)
    g, gd, gl = P['green'], P['green_d'], mix(P['green'], P['lime'], .6)

    # 1) vaso pendurado: argola, tres correntes, vaso e ramos a cair
    d.ellipse([14, 13, 18, 17], outline=(*P['gray_d'], 255))
    for x in (9, 16, 23):
        for y in range(18, 40):
            if y % 4:
                d.point((16 + (x - 16) * (y - 17) // 22, y), fill=(*OUT, 255))
    pot = mix(P['red_d'], P['navy'], .35)
    d.polygon([(8, 40), (24, 40), (21, 53), (11, 53)], fill=(*pot, 255), outline=(*OUT, 255))
    d.line([9, 42, 20, 52], fill=(*P['gray_l'], 255)); d.line([23, 42, 12, 52], fill=(*P['gray_l'], 255))
    for tx, ty in [(7, 30), (12, 27), (18, 29), (24, 31), (4, 38), (28, 39), (16, 33)]:
        _leaf(d, 16, 40, tx, ty, 3, rnd.choice((g, gd, gl)))
    for x0, drop, sway in [(8, 34, -3), (13, 20, 1), (21, 40, 2), (25, 24, 3)]:
        pts = [(x0 + int(sway * math.sin(k / 5)), 41 + k) for k in range(drop)]
        d.line(pts, fill=(*gd, 255))
        for k in range(4, drop, 6):
            px, py = pts[k]
            side = 1 if (k // 6) % 2 else -1
            _leaf(d, px, py, px + 4 * side, py + 3, 2, rnd.choice((g, gl)), line=gd)

    # 2) folhas largas atras (vaso baixo na ponta, em vez da planta antiga)
    for tx, ty, c in [(0, 108, gd), (4, 96, g), (9, 104, gl), (1, 124, g)]:
        _leaf(d, 7, 137, tx, ty, 4, c)
    d.line([7, 137, 9, 100], fill=(*gd, 255))
    _leaf(d, 9, 102, 8, 90, 2, P['pink'])
    _pot(d, 7, 137, 12, 14)

    # 3) arvorezinha com tronco torcido, copa redonda e flores
    trunk = mix(P['brown'], P['brown_d'], .4)
    d.line([(19, 132), (22, 126), (17, 120), (20, 114), (19, 108)], fill=(*OUT, 255), width=4)
    d.line([(19, 132), (22, 126), (17, 120), (20, 114), (19, 108)], fill=(*trunk, 255), width=2)
    for cx, cy, r in [(19, 98, 11), (12, 102, 7), (26, 101, 6), (19, 90, 7)]:
        d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=(*gl, 255), outline=(*OUT, 255))
    for cx, cy, r in [(19, 98, 10), (13, 102, 6), (25, 101, 5), (19, 91, 6)]:
        d.ellipse([cx - r, cy - r, cx + r - 2, cy + r - 2], fill=(*mix(g, P['lime'], .5), 255))
    for _ in range(18):
        x, y = rnd.randint(10, 28), rnd.randint(88, 106)
        d.point((x, y), fill=(*gd, 255))
    for fx, fy in [(14, 93), (23, 90), (20, 100), (11, 103), (27, 103), (17, 107)]:
        R(d, fx, fy, fx + 1, fy + 1, P['pink']); d.point((fx + 1, fy), fill=(*P['yellow'], 255))
    _pot(d, 19, 132, 15, 19)

    # 4) arbusto pequeno a frente
    for cx, cy, r in [(28, 140, 4), (25, 142, 3), (30, 143, 3)]:
        d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=(*mix(g, P['lime'], .35), 255), outline=(*OUT, 255))
    _pot(d, 28, 144, 8, 7)


def _waiting_room(bright=False):
    """Sala de espera de um centro de saúde. Cadeiras sao props (x 32-220).
    Canto das plantas x 0-31, relogio x 112-132, cartaz x 150-178, portas duplas do consultorio x 261-314 com o sinal por cima.
    bright: a mesma sala com as cores fortes dos outros pensamentos (teto as riscas, parede as bolinhas, ziguezague, chao xadrez)."""
    im, d = new(P['cream'])
    if bright:
        # teto as riscas diagonais amarelo/roxo
        R(d, 0, 0, W, 12, P['yellow'])
        for x0 in range(-12, W + 12, 24):
            d.polygon([(x0, 12), (x0 + 12, 0), (x0 + 24, 0), (x0 + 12, 12)], fill=(*P['purple'], 255))
        R(d, 0, 12, W, 13, OUT)
        # parede de cima ciano com bolinhas brancas, ziguezague amarelo a meio
        R(d, 0, 14, W, 95, P['cyan'])
        for row, y in enumerate(range(24, 92, 18)):
            for x in range(6 + 12 * (row % 2), W, 24):
                d.ellipse([x - 2, y - 2, x + 2, y + 2], fill=(*light(P['cyan'], .55), 255))
        R(d, 0, 96, W, 99, P['yellow'])
        for x0 in range(0, W, 12):
            d.polygon([(x0, 96), (x0 + 6, 90), (x0 + 12, 96)], fill=(*P['yellow'], 255))
        R(d, 0, 100, W, 101, OUT)
        # parede de baixo cor-de-rosa as riscas e rodape vermelho
        R(d, 0, 102, W, 139, P['pink'])
        for x in range(0, W, 16):
            R(d, x, 102, x + 5, 139, light(P['pink'], .3))
        R(d, 0, 140, W, FLOOR - 1, P['red'])
    else:
        wall = mix(P['green'], P['white'], .7)
        vgrad(d, 0, 13, W - 1, FLOOR - 1, light(wall, .1), mix(wall, P['gray_l'], .35), steps=4)
        R(d, 0, 0, W, 12, P['gray_l']); R(d, 0, 12, W, 13, P['gray'])
        for lx in (70, 170, 270):
            R(d, lx - 16, 5, lx + 16, 8, P['white']); R(d, lx - 16, 9, lx + 16, 9, P['gray'])
        # faixa a meio da parede e rodape
        R(d, 0, 96, W, 99, mix(P['teal'], P['white'], .45))
        R(d, 0, 140, W, FLOOR - 1, mix(P['gray'], P['green'], .2))
    # relogio
    d.ellipse([112, 26, 132, 46], fill=(*P['white'], 255), outline=(*OUT, 255))
    d.line([122, 36, 122, 29], fill=(*OUT, 255)); d.line([122, 36, 127, 38], fill=(*P['red'], 255))
    # cartaz de saude (coracao) e quadro de avisos
    R(d, 150, 28, 178, 64, P['white'], outline=OUT)
    d.polygon([(158, 38), (164, 44), (170, 38), (167, 34), (164, 37), (161, 34)], fill=(*P['red'], 255))
    for y in (50, 54, 58):
        R(d, 154, y, 174, y, P['gray'])
    R(d, 40, 34, 92, 70, P['brown_l'], outline=OUT)
    for x, y, c in [(46, 40, P['yellow_l']), (62, 38, P['pink']), (76, 44, P['cyan']), (50, 54, P['white'])]:
        R(d, x, y, x + 11, y + 11, c, outline=OUT)
    _waiting_plants(d)
    # portas duplas: aro roxo, faixa creme em cima, folhas cinzentas lisas, puxadores ao meio
    frame = P['purple'] if bright else mix(P['ink'], P['purple'], .3)
    leaf = P['orange'] if bright else mix(P['gray_l'], P['brown_l'], .18)
    R(d, 261, 58, 314, FLOOR - 1, frame, outline=OUT)
    for x0, x1, hx in ((264, 287, 283), (288, 311, 291)):
        R(d, x0, 61, x1, FLOOR - 1, leaf, outline=OUT)
        R(d, x0 + 1, 62, x1 - 1, 66, P['yellow'] if bright else P['cream'])   # faixa creme
        R(d, x0 + 1, 67, x1 - 1, 68, frame)                   # risco escuro por baixo
        R(d, hx, 102, hx + 1, 103, P['white'])                # puxador pequeno
        R(d, hx, 104, hx + 1, 110, frame)
        R(d, hx, 106, hx + 1, 107, P['white'])
    # sinal verde por cima da porta
    R(d, 282, 49, 294, 54, P['lime'], outline=OUT)
    if bright:   # chao xadrez amarelo/roxo
        R(d, 0, FLOOR, W, H - 1, P['yellow'])
        for row, (y0, y1) in enumerate([(FLOOR, 160), (160, 170), (170, H)]):
            for x in range(0, W, 16):
                if ((x // 16) + row) % 2:
                    R(d, x, y0, min(x + 15, W - 1), y1 - 1, P['purple'])
    else:        # chao de linoleo
        R(d, 0, FLOOR, W, H - 1, mix(P['gray_l'], P['cream'], .3))
        for x in range(0, W, 20):
            d.line([x, FLOOR + 1, x - 8, H - 1], fill=(*mix(P['gray'], P['cream'], .4), 255))
    R(d, 0, FLOOR, W, FLOOR, OUT)
    return im


def waiting_real():
    """A sala de espera no real, dessaturada."""
    return finish(_waiting_room(), 'real', 1.0)


def waiting_thought():
    """A mesma sala de espera, com as cores fortes do pensamento (é aqui que as pessoas mostram o que sentem)."""
    return finish(_waiting_room(bright=True), 'thought', .4)


ALL = {
    'bus_real': bus_real, 'bus_thought': bus_thought, 'bakery_real': lambda: bakery(False),
    'bakery_thought': lambda: bakery(True), 'bedroom': bedroom,
    'bedroom_day': lambda: bedroom(True), 'menu': menu,
    'salon_real': salon_real, 'salon_thought': salon_thought,
    'park_real': park_real, 'park_thought': park_thought,
    'waiting_real': waiting_real, 'waiting_thought': waiting_thought,
}
