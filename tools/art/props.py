"""Props (transparent, 1px #2a1e2e outline)."""
import math
import random
import numpy as np
from PIL import Image, ImageDraw
from pix import Cv, M, mrect, mpx, mline, mellipse, mpoly, mrows, dil, edge_left, edge_right, edge_bottom, edge_top, strip
from palette import P, OUT, mix, shade, light, map_rgba


def body(cv, m, c, sh=.3, hl=.3, outline_inside=True):
    """fill a part with base colour, bottom/left shadow, top highlight, internal outline."""
    if outline_inside:
        cv.outline_mask(m, OUT)
    cv.fill(m, c)
    cv.fill(m & (edge_bottom(m) | edge_left(m)), shade(c, sh))
    cv.fill(m & edge_top(m) & ~edge_left(m), light(c, hl))


# ------------------------------------------------------------ roller 64x48 x2
def roller_frame(f):
    cv = Cv(64, 48)
    Y, O, R_ = P['yellow'], P['orange'], P['red']
    # rear wheel
    rw = mellipse(cv.M(), 13.5, 38.5, 8, 8)
    # chassis / engine block
    ch = mrect(cv.M(), 4, 24, 42, 36)
    mpoly(ch, [(4, 24), (10, 18), (42, 18), (44, 24), (44, 36), (4, 36)])
    # cab
    cab = mrect(cv.M(), 4, 6, 17, 19)
    roof = mrect(cv.M(), 2, 3, 19, 6)
    # exhaust
    ex = mrect(cv.M(), 22, 8, 24, 18)
    # front fork holding drum
    fork = mpoly(cv.M(), [(38, 20), (48, 20), (52, 30), (44, 32)])
    drum = mellipse(cv.M(), 48.5, 33.5, 13.5, 13.5)
    body(cv, ex, P['gray_d'])
    cv.rect(21, 7, 25, 8, OUT)
    body(cv, ch, Y)
    body(cv, fork, O)
    body(cv, roof, R_)
    body(cv, cab, Y)
    win = mrect(cv.M(), 6, 8, 15, 15)
    cv.fill(win, mix(P['cyan'], P['white'], .3))
    cv.outline_mask(win, OUT)
    cv.fill(mline(cv.M(), [(8, 14), (12, 9)]), P['white'])
    # angry painted eyes + teeth on the engine block
    for ex0, inner in ((19, 1), (28, -1)):
        e = mellipse(cv.M(), ex0 + 2.5, 25.5, 3.4, 3.2)
        cut = [(ex0 - 2, 20), (ex0 + 7, 20), (ex0 + 7, 25)] if inner > 0 else [(ex0 - 2, 20), (ex0 + 7, 20), (ex0 - 2, 25)]
        e &= ~mpoly(cv.M(), cut)
        cv.outline_mask(e, OUT); cv.fill(e, P['white'])
        cv.fill(mrect(cv.M(), ex0 + 3, 25, ex0 + 4, 27) & e, OUT)
        bx = (ex0 - 2, ex0 + 6) if inner > 0 else (ex0 + 7, ex0 - 1)
        cv.fill(mline(cv.M(), [(bx[0], 20), (bx[1], 23)], 1), OUT)
        cv.fill(mline(cv.M(), [(bx[0], 21), (bx[1], 24)], 1) & ~e, OUT)
    tm = mrect(cv.M(), 18, 30, 34, 34)
    cv.fill(tm, OUT); cv.fill(mrect(cv.M(), 19, 31, 33, 33), P['white'])
    for x in range(21, 33, 3):
        cv.fill(mrect(cv.M(), x, 31, x, 33), OUT)
    # stripes on chassis
    cv.fill(mrect(cv.M(), 3, 34, 17, 35) & ch, O)
    for x in range(4, 17, 4):
        cv.fill(mrect(cv.M(), x, 34, x + 1, 35) & ch, OUT)
    # rear wheel
    body(cv, rw, P['ink'], sh=.2)
    cv.fill(mellipse(cv.M(), 13.5, 38.5, 4, 4), P['gray'])
    cv.fill(mellipse(cv.M(), 13.5, 38.5, 1.5, 1.5), Y)
    a = f * math.pi / 4 + .3
    for k in range(4):
        aa = a + k * math.pi / 2
        mpx_m = mpx(cv.M(), int(round(13.5 + 6 * math.cos(aa))), int(round(38.5 + 6 * math.sin(aa))))
        cv.fill(mpx_m, P['gray_d'])
    # drum
    cv.outline_mask(drum, OUT)
    cv.fill(drum, P['gray'])
    cv.fill(drum & ~mellipse(cv.M(), 47.5, 32.5, 12, 12), P['gray_d'])
    cv.fill(drum & mellipse(cv.M(), 44, 28, 5, 4), P['gray_l'])
    a = f * math.pi / 6
    for k in range(6):
        aa = a + k * math.pi / 3
        ln = mline(cv.M(), [(48.5 + 5 * math.cos(aa), 33.5 + 5 * math.sin(aa)),
                            (48.5 + 11.5 * math.cos(aa), 33.5 + 11.5 * math.sin(aa))])
        cv.fill(ln & drum, shade(P['gray'], .35))
    hub = mellipse(cv.M(), 48.5, 33.5, 3.5, 3.5)
    cv.outline_mask(hub, OUT); cv.fill(hub, R_); cv.px(47, 32, light(R_, .5))
    # smoke puff
    puffs = [(23.5, 4.5, 2.5)] if f == 0 else [(22.5, 4.5, 2.2), (26, 1.8, 2.6)]
    sm = cv.M()
    for x, y, r in puffs:
        mellipse(sm, x, y, r, r)
    cv.fill(sm & ~cv.opaque(), P['gray_l'])
    cv.outline(OUT)
    return cv


# ------------------------------------------------------------ bread monster 64x64 x7
def bread_frame(f):
    cv = Cv(64, 64)
    sag = [0, 0, 0, .1, .4, .7, 1][f]
    bob = [0, 1, -1, 0, 0, 0, 0][f]
    wet = f >= 3
    base = P['orange'] if not wet else mix(P['orange'], P['brown_l'], .3 + sag * .4)
    crust = mix(P['brown_l'], P['orange'], .3) if not wet else mix(P['brown_l'], P['gray'], .3 * sag)
    ground = 61
    if f == 6:
        # soggy puddle
        pud = mellipse(cv.M(), 31.5, 56, 26, 6)
        lump = mellipse(cv.M(), 31.5, 52, 16, 7)
        mp = pud | lump
        body(cv, mp, crust, hl=.2)
        for x in (18, 26, 34, 42):
            cv.fill(mline(cv.M(), [(x, 50), (x + 2, 56)]), shade(crust, .3))
        # sad face
        for ex in (25, 37):
            cv.fill(mrect(cv.M(), ex, 50, ex + 1, 51), OUT)
            cv.px(ex - 1 if ex == 25 else ex + 2, 49, OUT)
        cv.fill(mline(cv.M(), [(29, 56), (31, 55), (33, 55), (35, 56)]), OUT)
        # water
        wm = mellipse(cv.M(), 12, 60, 5, 1.5) | mellipse(cv.M(), 52, 61, 6, 1.5)
        cv.fill(wm & ~cv.opaque(), P['cyan'])
        cv.outline(OUT)
        for x, y in ((22, 45), (40, 46)):
            cv.px(x, y, P['cyan']); cv.px(x, y + 1, P['cyan'])
        return cv
    # crescent body: segments along an arc
    H = 40 * (1 - sag * .45)
    spread = 1 + sag * .25
    segs = []
    for i in range(-3, 4):
        t = i / 3.0
        cx = 31.5 + t * 18 * spread
        droop = sag * 6 * (1 - abs(t))
        cy = ground - 9 - (H - 10) * (1 - t * t) ** .8 + droop + bob * (1 - abs(t))
        rx = 7.5 - abs(i) * 0.9 + (2 if i == 0 else 0)
        ry = (H * .45) * (1 - abs(t) * .55) + 3
        if i == 0:
            cy = ground - ry - 1 + bob + sag * 2
        segs.append((cx, cy, rx, max(4.5, min(ry, ground - cy - 1))))
    # segments back to front: ends first
    order = [0, 6, 1, 5, 2, 4, 3]
    for k in order:
        cx, cy, rx, ry = segs[k]
        m = mellipse(cv.M(), cx, cy, rx, ry)
        c = base if k == 3 else (crust if k in (0, 6) else mix(base, crust, .4))
        cv.outline_mask(m, shade(c, .55))
        cv.fill(m, c)
        cv.fill(m & ~mellipse(cv.M(), cx + .8, cy - .8, rx - 1, ry - 1), shade(c, .28))
        if not wet or sag < .3:
            cv.fill(m & mellipse(cv.M(), cx - rx * .2, cy - ry * .55, rx * .45, ry * .2), light(c, .45))
    # baguette scoring on the middle
    cx, cy, rx, ry = segs[3]
    for k in range(3):
        y = int(cy - ry * .75 + k * 3)
        cv.fill(mline(cv.M(), [(cx - 4 + k, y + 2), (cx - 1 + k, y)]) & mellipse(cv.M(), cx, cy, rx, ry),
                light(base, .5))
    # arms (tiny) behind
    arm_up = f in (0, 2)
    ay = segs[2][1] + 2
    for side in (-1, 1):
        x0 = 31.5 + side * 12 * spread
        x1 = 31.5 + side * (22 + (2 if arm_up else 0)) * spread
        y1 = ay - (5 if arm_up else -3) + sag * 8
        am = mline(cv.M(), [(x0, ay), (x1, y1)], 2)
        cv.fill(am & ~cv.opaque(), crust)
        hm = mellipse(cv.M(), x1 + .5 + side, y1 + .5, 2, 2)
        cv.fill(hm & ~cv.opaque(), light(crust, .2))
    cv.outline(OUT)
    # face
    fy = int(cy - ry * .1)
    fx = int(cx)
    if f == 3:   # hurt squint
        for s in (-1, 1):
            ex = fx + s * 5
            cv.fill(mline(cv.M(), [(ex - 2 * s, fy - 3), (ex + s, fy - 1), (ex - 2 * s, fy + 1)]), OUT)
    elif f in (4, 5):   # droopy sad
        for s in (-1, 1):
            ex = fx + s * 5
            cv.fill(mrect(cv.M(), ex - 1, fy, ex + 1, fy + 1), OUT)
            cv.fill(mline(cv.M(), [(ex - 2, fy - 2 + (1 if s < 0 else 0)), (ex + 2, fy - 1 - (1 if s < 0 else 0) + 1)]), OUT)
    else:
        for s in (-1, 1):
            ex = fx + s * 5
            e = mellipse(cv.M(), ex + .5, fy + .5, 2.6, 2.6)
            cv.outline_mask(e, OUT); cv.fill(e, P['yellow_l'])
            cv.fill(mrect(cv.M(), ex - (0 if s < 0 else 1) + 0, fy, ex + (1 if s < 0 else 0), fy + 1), OUT)
            # angry brow
            cv.fill(mline(cv.M(), [(ex + 3 * s, fy - 5), (ex - 2 * s, fy - 2)], 1), OUT)
            cv.fill(mline(cv.M(), [(ex + 3 * s, fy - 4), (ex - 2 * s, fy - 1)], 1) & ~e, OUT)
    # mouth
    my = fy + 5
    if f == 2:
        mouth = mellipse(cv.M(), fx + .5, my + 3.5, 6.5, 5.5)
    elif f in (4, 5):
        mouth = mellipse(cv.M(), fx + .5, my + 1.5, 3, 1.2)
    elif f == 3:
        mouth = mrect(cv.M(), fx - 3, my, fx + 4, my + 1)
    else:
        mouth = mellipse(cv.M(), fx + .5, my + 1.5, 5, 2.5 + (f == 1) * .5)
    cv.fill(mouth, OUT)
    if f in (0, 1, 2):
        inner = mouth & ~dil(~mouth)
        cv.fill(inner, P['red_d'])
        teeth = M(64, 64)
        top = edge_top(inner)
        for x in range(0, 64, 2):
            teeth[:, x] = False if x % 4 else teeth[:, x]
        tt = top.copy()
        tt[:, 1::3] = False
        cv.fill(tt, P['white'])
        cv.fill(edge_bottom(inner) & ~edge_left(inner) & ~edge_right(inner), P['white'])
        cv.fill(mellipse(cv.M(), fx + .5, my + 4 + (2 if f == 2 else 0), 2.5, 1.2) & inner, P['pink'])
    if f == 2:   # spit crumbs
        for (x, y) in [(fx + 9, my + 1), (fx + 12, my + 4), (fx + 8, my + 6), (fx - 10, my + 2), (fx - 12, my + 5)]:
            cm = mellipse(cv.M(), x, y, 1.3, 1.3)
            cv.fill(cm & ~cv.opaque(), P['brown_l'])
        cv.outline(OUT)
    if wet:
        rnd = random.Random(f)
        for _ in range(4 + f):
            x = rnd.randint(int(cx - rx - 8), int(cx + rx + 8)); y = rnd.randint(int(cy - ry), ground - 6)
            if cv.a[y, x, 3] and tuple(cv.a[y, x, :3]) != OUT:
                cv.px(x, y, P['cyan']); cv.px(x, y + 1, light(P['cyan'], .4))
        # drips
        for x in (int(segs[2][0]), int(segs[4][0])):
            yb = int(segs[2][1] + segs[2][3])
            cv.px(x, yb + 1, P['cyan']); cv.px(x, yb + 2, P['cyan'])
    return cv


# ------------------------------------------------------------ small props
def suitcase():
    cv = Cv(20, 16)
    b = mrect(cv.M(), 1, 4, 18, 13)
    h = mrect(cv.M(), 7, 1, 12, 3) & ~mrect(cv.M(), 8, 2, 11, 3)
    cv.fill(h, P['ink'])
    body(cv, b, P['red'])
    cv.fill(mrect(cv.M(), 5, 4, 5, 13), shade(P['red'], .35)); cv.fill(mrect(cv.M(), 14, 4, 14, 13), shade(P['red'], .35))
    cv.fill(mrect(cv.M(), 8, 6, 11, 9), P['yellow']); cv.px(9, 7, P['white'])
    cv.fill(mrect(cv.M(), 15, 6, 17, 8), P['cyan'])
    for x in (3, 16):
        cv.fill(mrect(cv.M(), x, 14, x + 1, 14), P['ink'])
    cv.outline()
    return cv


def bag():
    cv = Cv(16, 14)
    bg = mpoly(cv.M(), [(2, 5), (13, 5), (14, 12), (1, 12)])
    bag_ = mrect(cv.M(), 2, 5, 13, 12)
    baguette = mline(cv.M(), [(9, 1), (12, -2)], 2) | mline(cv.M(), [(6, 4), (9, 1)], 3)
    cv.fill(baguette, P['brown_l']); cv.px(9, 2, light(P['brown_l'], .5)); cv.px(11, 0, light(P['brown_l'], .5))
    cv.outline()
    body(cv, bag_, P['brown_l'], hl=.15)
    cv.fill(mrect(cv.M(), 2, 5, 13, 6), light(P['brown_l'], .3))
    cv.fill(mrect(cv.M(), 5, 8, 10, 10), P['white'])
    cv.px(7, 9, P['red']); cv.px(8, 9, P['red'])
    cv.outline()
    return cv


def dog():
    cv = Cv(24, 16)
    bd = mellipse(cv.M(), 11.5, 11, 9, 4)
    head = mellipse(cv.M(), 18.5, 10.5, 4.5, 3.8)
    ear = mpoly(cv.M(), [(16, 7), (19, 7), (17, 12)])
    tail = mline(cv.M(), [(2, 10), (1, 8)], 2)
    c = P['brown_l']
    cv.fill(tail, c)
    body(cv, bd, c)
    cv.outline_mask(head, OUT); cv.fill(head, c)
    cv.fill(mellipse(cv.M(), 21, 12, 2.2, 1.6), P['cream'])
    cv.px(23, 11, OUT)
    cv.outline_mask(ear, OUT); cv.fill(ear, P['brown'])
    cv.fill(mrect(cv.M(), 6, 9, 9, 11), P['white'])   # spot
    for x in (13, 16):
        cv.fill(mrect(cv.M(), x, 14, x + 2, 14), P['cream'])
    cv.outline()
    cv.px(19, 10, OUT); cv.px(20, 10, OUT)   # closed eye
    cv.px(10, 2, P['cyan']); cv.px(11, 2, P['cyan']); cv.px(10, 3, P['cyan']); cv.px(11, 4, P['cyan']); cv.px(10, 4, P['cyan'])
    cv.px(13, 0, P['cyan']); cv.px(14, 0, P['cyan']); cv.px(14, 1, P['cyan']); cv.px(13, 2, P['cyan']); cv.px(14, 2, P['cyan'])
    return cv


def umbrella():
    cv = Cv(20, 12)
    shaft = mrect(cv.M(), 1, 6, 18, 6)
    can = mpoly(cv.M(), [(3, 6), (8, 3), (16, 5), (16, 8), (8, 9)])
    hand = mline(cv.M(), [(1, 6), (1, 9), (3, 10), (4, 9)], 1)
    cv.fill(shaft, P['gray']); cv.fill(hand, P['brown'])
    body(cv, can, P['blue'])
    cv.fill(mline(cv.M(), [(5, 6), (15, 6)]), shade(P['blue'], .35))
    cv.fill(mrect(cv.M(), 10, 4, 10, 8) & can, P['yellow'])
    cv.fill(mrect(cv.M(), 17, 6, 18, 6), P['gray_d'])
    cv.outline()
    return cv


def puddle():
    cv = Cv(24, 6)
    m = mellipse(cv.M(), 11.5, 3, 10.5, 2) | mellipse(cv.M(), 18, 2.5, 4, 1.6)
    c = P['brown']
    cv.fill(m, c)
    cv.fill(mrect(cv.M(), 5, 2, 9, 2) & m, light(c, .35)); cv.px(15, 2, light(c, .5))
    cv.fill(m & edge_bottom(m), shade(c, .3))
    cv.outline()
    return cv


def banana():
    cv = Cv(16, 8)
    c = P['yellow']
    core = mellipse(cv.M(), 8, 5, 3, 1.6)
    peels = (mline(cv.M(), [(6, 5), (3, 6), (1, 7)], 2) | mline(cv.M(), [(10, 5), (13, 6), (14, 7)], 2)
             | mline(cv.M(), [(8, 4), (9, 2), (11, 1)], 1))
    cv.fill(peels, c)
    cv.fill(peels & edge_bottom(peels), shade(c, .3))
    body(cv, core, P['cream'], hl=.1)
    cv.px(11, 1, P['brown_d']); cv.px(1, 7, P['brown']); cv.px(14, 7, P['brown'])
    cv.outline()
    return cv


def backpack():
    cv = Cv(18, 14)
    c = P['green']
    b = mellipse(cv.M(), 9, 8, 7.5, 4.6) | mrect(cv.M(), 3, 8, 15, 12)
    pocket = mrect(cv.M(), 5, 8, 12, 12)
    strap = mline(cv.M(), [(15, 7), (17, 10), (16, 13)], 1)
    cv.fill(strap, P['green_d'])
    body(cv, b, c)
    cv.outline_mask(pocket, OUT); cv.fill(pocket, shade(c, .2))
    cv.fill(mrect(cv.M(), 5, 8, 12, 8), P['yellow'])   # zip
    cv.px(8, 9, P['gray_l'])
    cv.fill(mrect(cv.M(), 2, 5, 3, 6), P['orange'])    # keychain
    cv.outline()
    return cv


def groceries():
    cv = Cv(22, 14)
    bag_ = mpoly(cv.M(), [(1, 5), (11, 3), (13, 12), (2, 12)])
    handle = mline(cv.M(), [(3, 5), (4, 1), (8, 0), (10, 3)], 1)
    cv.fill(handle, P['gray_l'])
    body(cv, bag_, P['white'], sh=.15)
    cv.fill(mrect(cv.M(), 4, 7, 8, 9) & bag_, P['blue'])          # shop logo
    cv.fill(mrect(cv.M(), 9, 3, 11, 6) & ~bag_ & mrect(cv.M(), 9, 3, 12, 6), P['lime'])  # leaf sticking out
    for cx, cy in ((14.5, 10.5), (18.5, 11), (16.5, 7.5)):
        o = mellipse(cv.M(), cx, cy, 2, 2)
        cv.outline_mask(o, OUT); cv.fill(o, P['orange'])
        cv.px(int(cx) - 1, int(cy) - 1, light(P['orange'], .5))
    cv.outline()
    return cv


def bus_seat():
    cv = Cv(24, 24)
    back = mpoly(cv.M(), [(3, 2), (8, 2), (9, 15), (4, 15)])
    seat = mrect(cv.M(), 4, 13, 20, 17)
    handle = mrect(cv.M(), 2, 0, 9, 1)
    leg = mrect(cv.M(), 11, 18, 12, 22)
    foot = mrect(cv.M(), 8, 22, 15, 22)
    cv.fill(leg | foot, P['gray']); cv.fill(handle, P['yellow'])
    body(cv, back, P['blue'])
    body(cv, seat, P['blue'])
    cv.fill(mrect(cv.M(), 5, 4, 7, 12) & back, light(P['blue'], .15))
    for x in range(7, 20, 3):
        cv.px(x, 15, P['yellow'])
    cv.fill(mrect(cv.M(), 4, 18, 20, 18), P['gray_d'])
    cv.outline()
    return cv


def seat_arrow():
    cv = Cv(16, 16)
    m = mrect(cv.M(), 5, 1, 10, 7) | mpoly(cv.M(), [(1, 7), (14, 7), (7.5, 14)])
    body(cv, m, P['lime'])
    cv.fill(mrect(cv.M(), 6, 2, 7, 6), P['yellow_l'])
    cv.outline()
    return cv


def bread_good():
    cv = Cv(16, 10)
    m = mellipse(cv.M(), 7.5, 5.5, 6.5, 3.5)
    body(cv, m, P['brown_l'])
    cv.fill(mellipse(cv.M(), 7, 3.8, 4, 1.2) & m, light(P['brown_l'], .45))
    for x in (5, 8, 11):
        cv.fill(mline(cv.M(), [(x, 4), (x - 1, 6)]), shade(P['brown_l'], .3))
    cv.outline()
    return cv


def bread_bonus():
    cv = Cv(12, 10)
    m = mpoly(cv.M(), [(1, 8), (2, 4), (5, 2), (8, 2), (10, 4), (11, 8)])
    body(cv, m, P['yellow'])
    icing = mrect(cv.M(), 3, 3, 8, 4)
    cv.fill(icing & m, P['pink'])
    cv.px(4, 3, P['white']); cv.px(7, 4, P['cyan']); cv.px(5, 4, P['lime'])
    cv.fill(mrect(cv.M(), 1, 7, 11, 8) & m, P['orange'])
    cv.outline()
    return cv


def crumb():
    cv = Cv(8, 8)
    m = mpoly(cv.M(), [(1, 3), (3, 1), (6, 2), (6, 5), (4, 6), (1, 5)])
    body(cv, m, P['brown_l'])
    cv.px(3, 3, light(P['brown_l'], .5)); cv.px(5, 4, P['cream'])
    cv.outline()
    return cv


def water_drop():
    cv = Cv(4, 4)
    for x, y, c in [(1, 0, P['cyan']), (2, 0, P['cyan']), (0, 1, P['cyan']), (1, 1, P['white']), (2, 1, P['cyan']),
                    (3, 1, P['blue']), (0, 2, P['cyan']), (1, 2, P['cyan']), (2, 2, P['cyan']), (3, 2, P['blue']),
                    (1, 3, P['blue']), (2, 3, P['blue'])]:
        cv.px(x, y, light(c, .2))
    return cv


def faucet(f):
    cv = Cv(32, 32)
    plate = mrect(cv.M(), 2, 2, 9, 13)
    pipe = mrect(cv.M(), 9, 5, 18, 8)
    spout = mrect(cv.M(), 16, 8, 18, 12)
    stem = mrect(cv.M(), 13, 3, 14, 4)
    handle = mrect(cv.M(), 10, 1, 17, 2) if f == 0 else mline(cv.M(), [(12, -1), (16, 3)], 2)
    body(cv, plate, P['gray_l'])
    body(cv, pipe | spout, P['gray'])
    cv.fill(stem, P['gray_d'])
    body(cv, handle, P['red'])
    # hose coil hanging from spout
    g = P['green']
    hose = M(32, 32)
    mline(hose, [(17, 13), (18, 16)], 2)
    for i, (cx, cy, rx, ry) in enumerate([(17, 23, 9, 6), (18, 22, 8, 5.5), (17.5, 24, 9.5, 5.5)]):
        ring = mellipse(cv.M(), cx, cy, rx, ry) & ~mellipse(cv.M(), cx, cy, rx - 2, ry - 2)
        hose |= ring
    mline(hose, [(26, 25), (29, 30)], 2)
    cv.fill(hose, g)
    cv.fill(hose & edge_bottom(hose), P['green_d'])
    cv.fill(hose & edge_top(hose), P['lime'])
    cv.fill(mrect(cv.M(), 16, 13, 19, 14), P['yellow'])  # coupling
    cv.outline()
    if f == 1:
        for x, y in [(17, 15), (17, 16), (17, 17)]:
            pass
        cv.px(21, 13, P['cyan']); cv.px(21, 14, P['cyan']); cv.px(20, 14, P['cyan']); cv.px(22, 14, P['white'])
        cv.px(21, 15, P['blue']); cv.px(22, 17, P['cyan'])
    return cv


def hose_nozzle():
    cv = Cv(16, 8)
    grip = mrect(cv.M(), 0, 2, 6, 5)
    barrel = mrect(cv.M(), 6, 3, 12, 4)
    tip = mrect(cv.M(), 12, 2, 14, 5)
    trig = mline(cv.M(), [(5, 5), (7, 7)], 1)
    cv.fill(trig, P['gray_d'])
    body(cv, grip, P['green'])
    body(cv, barrel, P['gray'])
    body(cv, tip, P['yellow'])
    cv.outline()
    return cv


# ------------------------------------------------------------ salon (fase 3)
def barber_chair():
    """Cadeira de barbeiro 24x24; pivot em baixo (x 12), encosto à esquerda."""
    cv = Cv(24, 24)
    back = mpoly(cv.M(), [(1, 2), (6, 0), (8, 15), (2, 16)])
    arm = mrect(cv.M(), 7, 10, 13, 11)
    seat = mrect(cv.M(), 5, 14, 20, 17)
    pole = mrect(cv.M(), 11, 18, 12, 21)
    foot = mrect(cv.M(), 6, 22, 18, 23)
    cv.fill(pole, P['gray']); cv.fill(foot, P['gray_d'])
    body(cv, back, P['red'])
    body(cv, arm, P['red'])
    body(cv, seat, P['red'])
    cv.fill(mrect(cv.M(), 3, 3, 4, 12) & back, light(P['red'], .3))
    cv.outline()
    return cv


def cloud():
    """Nuvem de pó/cabelo cinzenta e fofa, 48x40, para tapar a cabeça."""
    cv = Cv(48, 40)
    m = cv.M()
    for cx, cy, r in [(12, 24, 9), (23, 16, 11), (35, 22, 10), (24, 28, 11), (40, 30, 7), (9, 32, 6)]:
        mellipse(m, cx, cy, r, r * .9)
    body(cv, m, P['gray_l'], sh=.22, hl=.3)
    for x, y in [(17, 12), (28, 9), (33, 20), (12, 20), (38, 26)]:
        cv.px(x, y, P['white'])
    cv.outline()
    return cv


def refund_money():
    """Notas de dinheiro 12x8: duas notas sobrepostas."""
    cv = Cv(12, 8)
    back = mrect(cv.M(), 2, 0, 11, 5)
    front = mrect(cv.M(), 0, 2, 9, 7)
    body(cv, back, P['green_d'], sh=.25, hl=.25)
    body(cv, front, P['green'], sh=.25, hl=.25)
    cv.fill(mellipse(cv.M(), 5, 4.5, 1.6, 1.6) & front, P['yellow_l'])
    cv.outline()
    return cv


# ------------------------------------------------------------ hands 128x64
def hands(kind):
    """kind: 'bus' (fato), 'bakery' (senhora) ou 'salon' (rapariga de hoodie lilás)."""
    cv = Cv(128, 64)
    if kind == 'bus':
        skin = P['skin2']; sleeve = P['white']; cuff = P['white']; jacket = None
    elif kind == 'salon':
        skin = P['skin2']; sleeve = P['lilac']; cuff = P['lilac']
    else:
        skin = P['skin1']; sleeve = P['lilac']; cuff = P['cream']
    for side in (-1, 1):
        cx = 64 + side * 30
        # palm
        palm = mellipse(cv.M(), cx, 40, 13, 13) | mrect(cv.M(), cx - 11, 40, cx + 11, 54)
        fingers = M(128, 64)
        tips = []
        for i, (dx, ln) in enumerate([(-9, 16), (-3, 20), (3, 19), (9, 14)]):
            fx = cx + dx * -side if False else cx + dx
            top = 30 - ln
            fm = mrect(cv.M(), fx - 2, top + 2, fx + 2, 36) | mellipse(cv.M(), fx, top + 2.5, 2.5, 2.5)
            fingers |= fm
            tips.append((fx, top))
        # thumb points outward
        th = mline(cv.M(), [(cx + side * 11, 46), (cx + side * 17, 38), (cx + side * 19, 31)], 5)
        hand_m = palm | fingers | th
        cv.outline_mask(hand_m, OUT)
        cv.fill(hand_m, skin)
        # finger separations
        for dx in (-6, 0, 6):
            cv.fill(mrect(cv.M(), cx + dx, 18, cx + dx, 34) & fingers, shade(skin, .45))
        # creases on palm
        cv.fill(mline(cv.M(), [(cx - 9, 40), (cx - 2, 38), (cx + 8, 40)]), shade(skin, .35))
        cv.fill(mline(cv.M(), [(cx - 6, 47), (cx + 2, 43), (cx + 6, 42)]), shade(skin, .3))
        cv.fill(mline(cv.M(), [(cx + side * 9, 52), (cx + side * 7, 44)]), shade(skin, .3))
        for fx, top in tips:
            cv.fill(mrect(cv.M(), fx - 1, top + 9, fx + 1, top + 9), shade(skin, .3))
            cv.fill(mrect(cv.M(), fx - 1, top + 1, fx + 1, top + 2), light(skin, .25))
        cv.fill(hand_m & edge_left(hand_m), shade(skin, .25))
        if kind == 'bakery':
            # Mãos de senhora: rugas nos nós dos dedos, verniz cor-de-rosa, anéis à volta do dedo.
            wr = shade(skin, .3)
            for fx, top in tips:
                cv.fill(mrect(cv.M(), fx - 1, top, fx + 1, top + 1) & fingers, P['pink'])   # verniz
                cv.px(fx, top, light(P['pink'], .4))
                for jy in (top + 7, top + 12):                                           # rugas nos nós
                    if jy < 34:
                        cv.fill(mrect(cv.M(), fx - 1, jy, fx + 1, jy) & fingers, wr)
                        cv.px(fx, jy + 1, shade(skin, .18))
            # anel de ouro com pedra vermelha (anelar) e aliança prateada (mindinho)
            rings = ((2, P['yellow'], P['red']), (3, P['gray_l'], None)) if side < 0 else ()   # mão direita sem anéis
            for idx, band, gem in rings:
                fx, top = tips[idx]
                ring = mrect(cv.M(), fx - 2, 31, fx + 2, 32)
                cv.fill(ring, band); cv.fill(mrect(cv.M(), fx - 2, 32, fx + 2, 32), shade(band, .3))
                cv.px(fx - 3, 31, OUT); cv.px(fx + 3, 31, OUT); cv.px(fx - 3, 32, OUT); cv.px(fx + 3, 32, OUT)
                if gem:
                    g = mrect(cv.M(), fx - 1, 29, fx + 1, 30)
                    cv.outline_mask(g, OUT); cv.fill(g, gem); cv.px(fx - 1, 29, light(gem, .5))
            # palma mais enrugada e veias suaves no pulso
            for y in (43, 46, 49):
                cv.fill(mline(cv.M(), [(cx - 5, y), (cx + 4, y + 1)]), shade(skin, .18))
            cv.fill(mline(cv.M(), [(cx - 3, 54), (cx - 1, 50), (cx - 2, 47)]), mix(skin, P["blue"], .25))
            cv.fill(mline(cv.M(), [(cx + 3, 54), (cx + 4, 51)]), mix(skin, P["blue"], .25))
        # sleeve
        sl = mrect(cv.M(), cx - 14, 55, cx + 14, 63)
        cf = mrect(cv.M(), cx - 13, 52, cx + 13, 56)
        if kind == 'salon':
            # hoodie lilás: manga larga com canelado no punho e unhas curtas pintadas de roxo
            body(cv, sl, sleeve, hl=.25)
            body(cv, cf, shade(sleeve, .15))
            for x in range(cx - 12, cx + 13, 2):
                cv.fill(mrect(cv.M(), x, 53, x, 55), shade(sleeve, .35))
            for fx, top in tips:
                cv.fill(mrect(cv.M(), fx - 1, top, fx + 1, top + 1) & fingers, P['purple'])
            # pulseira de fio no pulso esquerdo
            if side < 0:
                for x in range(cx - 11, cx + 12):
                    cv.px(x, 51, P['teal'] if x % 3 else P['yellow'])
        elif kind == 'bus':
            body(cv, sl, P['blue_d'], hl=.2)   # suit jacket
            body(cv, cf, cuff)
            cv.fill(mrect(cv.M(), cx + side * 6, 53, cx + side * 7, 54), P['gray'])  # cufflink
            # wristwatch on left hand
            if side < 0:
                wm = mrect(cv.M(), cx - 12, 49, cx + 12, 51)
                body(cv, wm, P['brown_d'])
                face = mellipse(cv.M(), cx + .5, 50, 4, 3)
                cv.outline_mask(face, OUT); cv.fill(face, P['yellow']); cv.fill(mellipse(cv.M(), cx + .5, 50, 2.5, 1.6), P['white'])
                cv.px(cx, 50, OUT); cv.px(cx + 1, 49, OUT)
        else:
            body(cv, sl, sleeve, hl=.25)
            for x in range(cx - 13, cx + 14, 3):
                cv.fill(mrect(cv.M(), x, 57, x, 63), shade(sleeve, .25))
            body(cv, cf, sleeve)
            for x in range(cx - 12, cx + 13, 2):
                cv.px(x, 53, light(sleeve, .4))
            # punho de renda creme, aos bicos
            for x in range(cx - 13, cx + 14):
                if (x - cx) % 3 != 1:
                    cv.px(x, 52, P['cream'])
                cv.px(x, 53, P['cream'] if (x - cx) % 3 else light(P['cream'], .3))
            # bracelet
            bm = mrect(cv.M(), cx - 11, 50, cx + 11, 51)
            cv.fill(bm, P['yellow'])
            for x in range(cx - 10, cx + 11, 4):
                cv.px(x, 50, P['white'])
    cv.outline()
    return cv


# ------------------------------------------------------------ fx
def bubble():
    cv = Cv(48, 48)
    m = mrect(cv.M(), 4, 4, 43, 43)
    for cx in (0, 1):
        for cy in (0, 1):
            fx = (lambda v: v) if cx == 0 else (lambda v: 47 - v)
            fy = (lambda v: v) if cy == 0 else (lambda v: 47 - v)
            cs = mrect(cv.M(), fx(2), fy(2), fx(15), fy(15))
            m &= ~cs
            for (x, y, r) in [(7, 13.5, 5), (13.5, 7, 5), (8, 8, 4), (14.5, 14.5, 8)]:
                mellipse(m, fx(x), fy(y), r, r)
    m &= mrect(cv.M(), 2, 2, 45, 45)
    cv.fill(m, P['white'])
    sh = m & ~mrect(cv.M(), 0, 0, 47, 42)
    cv.fill(sh, P['gray_l'])
    e = dil(m) & ~m; e2 = dil(m | e) & ~(m | e)
    cv.fill(e, OUT); cv.fill(e2, OUT)
    return cv


def bubble_dots():
    cv = Cv(24, 12)
    for x, y, r in [(3, 9, 1.6), (9, 7.5, 2.4), (18, 6, 3.6)]:
        m = mellipse(cv.M(), x, y, r, r)
        cv.fill(m, P['white'])
    cv.outline()
    return cv


def zzz():
    cv = Cv(16, 16)
    m = mrect(cv.M(), 3, 3, 12, 5) | mrect(cv.M(), 3, 10, 12, 12) | mline(cv.M(), [(10, 5), (4, 10)], 2)
    cv.fill(m, light(P['cyan'], .3)); cv.fill(m & edge_bottom(m), P['cyan'])
    cv.outline()
    return cv


def confetti():
    cv = Cv(4, 4); cv.a[...] = (*P['white'], 255); return cv


def star():
    cv = Cv(8, 8)
    w = P['white']
    for i in range(8):
        cv.px(3, i, w); cv.px(4, i, w) if 2 <= i <= 5 else None
    for i in range(8):
        cv.px(i, 3, w); cv.px(i, 4, w) if 2 <= i <= 5 else None
    for a, b in [(2, 2), (5, 2), (2, 5), (5, 5)]:
        cv.px(a, b, w)
    cv.px(0, 3, (0, 0, 0), 0) ; cv.px(7, 4, (0, 0, 0), 0); cv.px(3, 0, (0, 0, 0), 0); cv.px(4, 7, (0, 0, 0), 0)
    cv.px(4, 0, w); cv.px(3, 7, w); cv.px(0, 4, w); cv.px(7, 3, w)
    return cv


def dust():
    cv = Cv(6, 6)
    m = mellipse(cv.M(), 2.5, 2.5, 2.6, 2.4)
    cv.fill(m, P['white'])
    cv.px(0, 0, (0, 0, 0), 0)
    return cv


def sweat():
    cv = Cv(6, 8)
    m = mpoly(cv.M(), [(2.5, 0), (4.5, 4), (4.5, 5.5), (2.5, 7), (0.5, 5.5), (0.5, 4)])
    m = mrect(cv.M(), 2, 1, 3, 1) | mrect(cv.M(), 1, 2, 4, 3) | mrect(cv.M(), 1, 4, 4, 5) | mrect(cv.M(), 2, 6, 3, 6)
    cv.fill(m, P['cyan']); cv.px(2, 3, P['white']); cv.px(2, 4, P['white'])
    cv.fill(m & edge_bottom(m), P['blue'])
    cv.outline()
    return cv
