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


# ------------------------------------------------------------ bread monster 48x48 x7
# Junção de pães: corpo de pão de forma (fatia à frente com a cara), braços de baguete e
# um croissant por cabeça. Frames: 0-1 parado, 2 ataque, 3 molhado, 4-5 a murchar, 6 papa.
BREAD_SIZE = 48


def _baguette(cv, a, b, c, w=3):
    m = mline(cv.M(), [a, b], w)
    cv.fill(m, c)
    cv.fill(m & edge_bottom(m), shade(c, .3))
    cv.fill(m & edge_top(m), light(c, .25))
    for k in (.3, .55, .8):   # golpes da baguete
        x = int(round(a[0] + (b[0] - a[0]) * k)); y = int(round(a[1] + (b[1] - a[1]) * k))
        cv.px(x + 1, y, light(c, .55)); cv.px(x, y + 1, light(c, .55))
    return m


def _croissant(cv, cx, cy, c, tilt=0.0):
    segs = []
    for i in range(-2, 3):
        t = i / 2
        segs.append((i, cx + t * 11, cy - (1 - t * t) * 3 + abs(t) ** 1.5 * 4 + t * tilt,
                     4.2 - abs(i) * .7, 3.3 - abs(i) * .5))
    for k in (0, 4, 1, 3, 2):   # pontas primeiro, meio por cima
        i, x, y, rx, ry = segs[k]
        m = mellipse(cv.M(), x, y, rx, ry)
        col = c if i % 2 == 0 else mix(c, P['brown'], .25)
        cv.outline_mask(m, shade(col, .5))
        cv.fill(m, col)
        cv.fill(m & edge_bottom(m), shade(col, .3))
        cv.fill(m & mellipse(cv.M(), x - rx * .2, y - ry * .5, rx * .45, ry * .25), light(col, .5))


def bread_frame(f):
    S = BREAD_SIZE
    cv = Cv(S, S)
    sag = [0, 0, 0, .1, .4, .7, 1][f]
    bob = [0, 1, 0, 0, 0, 0, 0][f]
    wet = f >= 3

    def wc(c):
        return mix(c, P['gray'], .2 + .35 * sag) if wet else c
    crust = wc(mix(P['brown_l'], P['orange'], .35))
    crumbc = wc(P['cream'])
    gold = wc(mix(P['orange'], P['yellow'], .25))
    ground = S - 2
    cx = 23.5

    if f == 6:
        # papa de pão: tudo derretido numa poça
        pud = mellipse(cv.M(), cx, ground - 3, 20, 4) | mellipse(cv.M(), cx, ground - 6, 12, 5)
        body(cv, pud, crust, hl=.15)
        cv.fill(mellipse(cv.M(), cx, ground - 6, 8, 3) & pud, crumbc)
        _baguette(cv, (3, ground - 3), (13, ground - 5), gold)
        _baguette(cv, (34, ground - 5), (44, ground - 2), gold)
        _croissant(cv, cx + 1, ground - 11, gold, tilt=3)
        cv.outline(OUT)
        for ex in (cx - 4, cx + 3):
            cv.fill(mrect(cv.M(), int(ex), ground - 6, int(ex) + 1, ground - 6), OUT)
        cv.fill(mline(cv.M(), [(cx - 2, ground - 3), (cx, ground - 4), (cx + 2, ground - 3)]), OUT)
        wm = mellipse(cv.M(), 5, ground, 4, 1.2) | mellipse(cv.M(), 42, ground, 4, 1.2)
        cv.fill(wm & ~cv.opaque(), P['cyan'])
        return cv

    top = int(round(17 + sag * 9)) + bob     # topo da fatia; desce ao murchar
    bw = 10 + int(round(sag * 2))             # meia largura; alarga ao murchar
    x0, x1 = int(cx - bw), int(cx + bw + 1)

    # braços de baguete (atrás do corpo)
    sy = top + 11
    for side in (-1, 1):
        sx = (x0 + 2) if side < 0 else (x1 - 2)
        if f == 2:
            end = (sx + side * 10, top - 5)                 # braços no ar: ataque
        elif sag > 0:
            end = (sx + side * 8, sy + 6 + int(sag * 8))     # caídos
        else:
            end = (sx + side * 12, sy + 6 + bob)
        _baguette(cv, (sx, sy), end, gold)

    # corpo: pão de forma com cúpula
    loaf = mrect(cv.M(), x0, top + 4, x1, ground)
    dome = mellipse(cv.M(), cx + .5, top + 5, bw + 2.5, 5 - sag * 2)
    bm = loaf | dome
    body(cv, bm, crust, hl=.25)
    inner = ~dil(~bm)
    inner = ~dil(~inner) & ~edge_top(inner)
    cv.fill(inner, crumbc)
    cv.fill(inner & edge_bottom(inner), shade(crumbc, .18))
    rnd = random.Random(7)
    for _ in range(14):   # poros do miolo
        x = rnd.randint(x0 + 3, x1 - 3); y = rnd.randint(top + 6, ground - 3)
        if inner[y, x]:
            cv.px(x, y, shade(crumbc, .22))

    # cabeça de croissant
    _croissant(cv, cx + 1, top - 1 - (1 if f == 2 else 0) + int(sag * 2), gold, tilt=sag * 3)
    cv.outline(OUT)

    # cara na fatia
    ey = top + 10
    for s in (-1, 1):
        ex = int(cx + .5 + s * 5) - (1 if s < 0 else 0)
        if f == 3:      # olhos fechados com força: > <
            cv.fill(mline(cv.M(), [(ex, ey - 1), (ex + s * -2, ey), (ex, ey + 1)]), OUT)
            continue
        e = mrect(cv.M(), ex - 1, ey - 1, ex + 1, ey + 1)
        cv.fill(e, P['white'])
        if sag >= .4:   # pálpebras pesadas
            cv.fill(mrect(cv.M(), ex - 1, ey - 1, ex + 1, ey - 1), shade(crumbc, .4))
            cv.fill(mrect(cv.M(), ex - (1 if s > 0 else 0), ey, ex + (0 if s > 0 else 1), ey + 1), OUT)
            cv.fill(mline(cv.M(), [(ex - 2 * s, ey - 3), (ex + 2 * s, ey - 2)]), OUT)   # sobrancelha triste
        else:
            cv.fill(mrect(cv.M(), ex - (1 if s > 0 else 0), ey, ex + (0 if s > 0 else 1), ey + 1), OUT)
            cv.fill(mline(cv.M(), [(ex + 2 * s, ey - 4), (ex - 2 * s, ey - 2)]), OUT)   # zangado
    my = ey + 5
    if f == 2:
        mouth = mrect(cv.M(), int(cx) - 4, my - 1, int(cx) + 5, my + 4)
    elif f == 3:
        mouth = mrect(cv.M(), int(cx) - 2, my, int(cx) + 3, my + 1)
    elif sag >= .4:
        mouth = mline(cv.M(), [(cx - 3, my + 2), (cx - 1, my), (cx + 2, my), (cx + 4, my + 2)])
    else:
        mouth = mrect(cv.M(), int(cx) - 3, my, int(cx) + 4, my + 2)
    cv.fill(mouth, OUT)
    if f in (0, 1, 2):
        inn = mouth & ~dil(~mouth)
        cv.fill(inn, P['red_d'])
        tt = edge_top(mouth) & mouth
        tt[:, 1::2] = False
        cv.fill(tt, P['white'])
        if f == 2:
            cv.fill(mrect(cv.M(), int(cx) - 1, my + 2, int(cx) + 2, my + 3), P['pink'])
            for (x, y) in [(int(cx) + 9, my), (int(cx) - 9, my + 1), (int(cx) + 11, my + 3)]:
                cm = mellipse(cv.M(), x, y, 1.2, 1.2)
                cv.fill(cm & ~cv.opaque(), P['brown_l'])
            cv.outline(OUT)
    if wet:
        rnd = random.Random(f)
        for _ in range(3 + f):
            x = rnd.randint(x0 + 1, x1 - 1); y = rnd.randint(top, ground - 3)
            if cv.a[y, x, 3] and tuple(cv.a[y, x, :3]) != OUT:
                cv.px(x, y, P['cyan']); cv.px(x, y + 1, light(P['cyan'], .4))
        for x in (x0 + 3, x1 - 4):
            cv.px(x, ground + 1, P['cyan'])
    return cv


# ------------------------------------------------------------ croissant e baguete 48x48 x7
# Os outros dois monstros da Padaria. Mesmos frames que o pão: 0-1 parado, 2 ataque, 3 molhado,
# 4-5 a murchar, 6 papa.
def _monster_look(f):
    sag = [0, 0, 0, .1, .4, .7, 1][f]
    wet = f >= 3

    def wc(c):
        return mix(c, P['gray'], .2 + .35 * sag) if wet else c
    return sag, wet, wc


def _monster_face(cv, cx, ey, f, sag, skin):
    """olhos zangados (ou fechados, ou tristes) e boca; a mesma cara do pão."""
    for s in (-1, 1):
        ex = int(cx + .5 + s * 4) - (1 if s < 0 else 0)
        if f == 3:
            cv.fill(mline(cv.M(), [(ex, ey - 1), (ex + s * -2, ey), (ex, ey + 1)]), OUT)
            continue
        cv.fill(mrect(cv.M(), ex - 1, ey - 1, ex + 1, ey + 1), P['white'])
        cv.fill(mrect(cv.M(), ex - (1 if s > 0 else 0), ey, ex + (0 if s > 0 else 1), ey + 1), OUT)
        if sag >= .4:
            cv.fill(mrect(cv.M(), ex - 1, ey - 1, ex + 1, ey - 1), shade(skin, .4))
            cv.fill(mline(cv.M(), [(ex - 2 * s, ey - 3), (ex + 2 * s, ey - 2)]), OUT)
        else:
            cv.fill(mline(cv.M(), [(ex + 2 * s, ey - 4), (ex - 2 * s, ey - 2)]), OUT)
    my = ey + 4
    c = int(cx)
    if f == 2:
        mouth = mrect(cv.M(), c - 3, my - 1, c + 4, my + 3)
    elif f == 3:
        mouth = mrect(cv.M(), c - 1, my, c + 2, my + 1)
    elif sag >= .4:
        mouth = mline(cv.M(), [(cx - 3, my + 2), (cx - 1, my), (cx + 2, my), (cx + 4, my + 2)])
    else:
        mouth = mrect(cv.M(), c - 2, my, c + 3, my + 1)
    cv.fill(mouth, OUT)
    if f in (0, 1, 2):
        inn = mouth & ~dil(~mouth)
        cv.fill(inn, P['red_d'])
        tt = edge_top(mouth) & mouth
        tt[:, 1::2] = False
        cv.fill(tt, P['white'])


def _monster_drops(cv, f, x0, x1, y0, y1):
    rnd = random.Random(f + 11)
    for _ in range(3 + f):
        x = rnd.randint(x0, x1); y = rnd.randint(y0, y1)
        if cv.a[y, x, 3] and tuple(cv.a[y, x, :3]) != OUT:
            cv.px(x, y, P['cyan']); cv.px(x, y + 1, light(P['cyan'], .4))


def _puddle(cv, cx, ground, crust):
    pud = mellipse(cv.M(), cx, ground - 3, 20, 4) | mellipse(cv.M(), cx, ground - 6, 12, 5)
    body(cv, pud, crust, hl=.15)
    return pud


def croissant_frame(f):
    """croissant gigante em meia-lua; as pontas sobem no ataque."""
    S = BREAD_SIZE
    cv = Cv(S, S)
    sag, wet, wc = _monster_look(f)
    gold = wc(mix(P['orange'], P['yellow'], .25))
    dark = wc(mix(P['orange'], P['brown'], .35))
    ground = S - 2
    cx = 23.5
    if f == 6:
        _puddle(cv, cx, ground, dark)
        _croissant(cv, cx, ground - 7, gold, tilt=2)
        cv.outline(OUT)
        cv.fill(mline(cv.M(), [(cx - 2, ground - 3), (cx, ground - 4), (cx + 2, ground - 3)]), OUT)
        return cv
    cy = ground - 13 + int(round(sag * 6)) + (1 if f == 1 else 0)
    lift = -5 if f == 2 else int(round(sag * 5))   # pontas: para cima no ataque, caídas a murchar
    segs = []
    for i in range(-2, 3):
        t = i / 2
        y = cy - (1 - t * t) * 4 + abs(t) ** 1.5 * (7 + lift)
        segs.append((i, cx + t * 16, y, 8 - abs(i) * 1.4, (7.5 - abs(i) * 1.2) * (1 - sag * .2)))
    for k in (0, 4, 1, 3, 2):   # pontas primeiro, meio por cima
        i, x, y, rx, ry = segs[k]
        m = mellipse(cv.M(), x, y, rx, ry)
        col = gold if i % 2 == 0 else dark
        cv.outline_mask(m, shade(col, .5))
        cv.fill(m, col)
        cv.fill(m & edge_bottom(m), shade(col, .3))
        cv.fill(m & mellipse(cv.M(), x - rx * .2, y - ry * .55, rx * .45, ry * .22), light(col, .5))
    cv.outline(OUT)
    _monster_face(cv, cx, int(segs[2][2]) - 1, f, sag, gold)
    if wet:
        _monster_drops(cv, f, 8, 39, cy - 8, cy + 5)
    return cv


def baguette_frame(f):
    """baguete comprida de pé; inclina-se para a frente no ataque e dobra-se ao murchar."""
    S = BREAD_SIZE
    cv = Cv(S, S)
    sag, wet, wc = _monster_look(f)
    crust = wc(mix(P['brown_l'], P['orange'], .5))
    ground = S - 2
    cx = 23.5
    if f == 6:
        _puddle(cv, cx, ground, crust)
        _baguette(cv, (8, ground - 6), (40, ground - 8), crust, w=5)
        cv.outline(OUT)
        cv.fill(mline(cv.M(), [(cx - 2, ground - 3), (cx, ground - 4), (cx + 2, ground - 3)]), OUT)
        return cv
    top_y = 4 + int(round(sag * 12)) + (1 if f == 1 else 0)
    lean = -7 if f == 2 else int(round(sag * 8))     # ataque: inclina para o herói (à esquerda)
    a = (cx + 1, ground - 3)
    b = (cx + lean, top_y + 4)
    m = mline(cv.M(), [a, b], 9)
    body(cv, m, crust, hl=.3)
    for k in (.2, .4, .6, .8):   # golpes na crosta
        x = a[0] + (b[0] - a[0]) * k; y = a[1] + (b[1] - a[1]) * k
        cv.fill(mline(cv.M(), [(x - 3, y + 1), (x + 3, y - 2)]) & m, light(crust, .45))
    cv.outline(OUT)
    fx = a[0] + (b[0] - a[0]) * .72
    fy = a[1] + (b[1] - a[1]) * .72
    _monster_face(cv, fx, int(fy), f, sag, crust)
    if wet:
        _monster_drops(cv, f, int(cx) - 5, int(cx) + 5, top_y + 4, ground - 4)
    return cv


def bread_wrong():
    """o pão errado, no mundo real: um pão de forma pequeno e normal."""
    cv = Cv(14, 10)
    m = mrect(cv.M(), 1, 3, 12, 9) | mellipse(cv.M(), 6.5, 3.5, 6.5, 2.5)
    body(cv, m, mix(P['brown_l'], P['orange'], .35), hl=.25)
    cv.fill(mrect(cv.M(), 3, 5, 10, 8), P['cream'])
    cv.outline()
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


def waiting_chair():
    """Cadeira de espera do salão 24x24; pivot em baixo (x 12), encosto à esquerda."""
    cv = Cv(24, 24)
    back = mpoly(cv.M(), [(3, 3), (8, 3), (9, 15), (4, 15)])
    seat = mrect(cv.M(), 4, 13, 19, 16)
    legs = mrect(cv.M(), 5, 17, 6, 23) | mrect(cv.M(), 17, 17, 18, 23)
    cv.fill(legs, P['gray_d'])
    body(cv, back, P['orange'])
    body(cv, seat, P['orange'])
    cv.fill(mrect(cv.M(), 5, 5, 6, 12) & back, light(P['orange'], .25))
    cv.outline()
    return cv


def waiting_bench(n):
    """Banco corrido de sala de espera (Fase 5), de frente: n lugares de 24 px, estofo verde, armação de metal
    e apoios de braço nas pontas. Largura n*24+8, altura 34; assento a 11 px do chão."""
    w = n * 24 + 8
    cv = Cv(w, 34)
    navy, metal, metal_d, metal_l = P['navy'], (140, 170, 192), (88, 108, 140), (208, 228, 226)
    green, green_l, green_d = (72, 196, 88), (208, 236, 132), (28, 128, 104)

    def part(m, c):
        cv.fill(dil(m), navy)
        cv.fill(m, c)
    for lx in (7, w - 9):                                                 # pernas com pé
        part(mrect(cv.M(), lx, 29, lx + 1, 32) | mrect(cv.M(), lx - 1, 32, lx + 2, 32), metal_d)
    part(mrect(cv.M(), 3, 27, w - 4, 28), metal_d)                         # barra
    cv.fill(mrect(cv.M(), 3, 27, w - 4, 27), metal)
    for i in range(n):
        x0 = 4 + i * 24
        part(mrect(cv.M(), x0 + 1, 3, x0 + 22, 22), green)                 # encosto
        cv.fill(mrect(cv.M(), x0 + 1, 3, x0 + 22, 3), green_d)
        cv.fill(mrect(cv.M(), x0 + 1, 4, x0 + 22, 4), green_l)
        cv.fill(mrect(cv.M(), x0 + 1, 5, x0 + 1, 21), metal)
        cv.fill(mrect(cv.M(), x0 + 1, 21, x0 + 22, 22), green_d)
        part(mrect(cv.M(), x0 + 1, 23, x0 + 22, 25), green)                # assento
        cv.fill(mrect(cv.M(), x0 + 1, 24, x0 + 22, 24), green_l)
        cv.fill(mrect(cv.M(), x0 + 1, 25, x0 + 22, 25), green_d)
    for x, d in ((1, 1), (w - 2, -1)):                                     # apoios de braço
        arm = mline(cv.M(), [(x + 3 * d, 17), (x, 20), (x, 26), (x + 2 * d, 28)])
        arm |= mline(cv.M(), [(x + 3 * d, 18), (x + d, 20), (x + d, 26)])
        part(arm, metal)
        cv.fill(mline(cv.M(), [(x + 3 * d, 17), (x, 20)]), metal_l)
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
    elif kind == 'park':
        skin = P['skin3']; sleeve = P['teal']; cuff = P['teal']
    elif kind == 'wait':
        skin = P['skin4']; sleeve = P['green']; cuff = P['cream']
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


def coat_rack():
    """Cabide de pé 16x40 (madeira), pivot em baixo ao centro. Gancho direito em (13, 6) para o boné."""
    cv = Cv(16, 40)
    pole = mrect(cv.M(), 7, 4, 8, 37)
    base = mrect(cv.M(), 3, 37, 12, 39)
    knob = mrect(cv.M(), 6, 2, 9, 4)
    hooks = (mline(cv.M(), [(8, 7), (12, 4)]) | mline(cv.M(), [(7, 7), (3, 4)])
             | mline(cv.M(), [(8, 12), (12, 9)]) | mline(cv.M(), [(7, 12), (3, 9)]))
    feet = mline(cv.M(), [(7, 33), (3, 37)]) | mline(cv.M(), [(8, 33), (12, 37)])
    cv.fill(feet | hooks, P['brown_d'])
    body(cv, pole, P['brown'], sh=.25, hl=.25)
    body(cv, base, P['brown'])
    body(cv, knob, P['brown_l'])
    cv.outline()
    return cv


def cap():
    """Boné 14x8 com pala virada para a direita (o herói olha para a direita por defeito)."""
    cv = Cv(14, 8)
    crown = mellipse(cv.M(), 6, 5.5, 5.2, 4.2) & mrect(cv.M(), 0, 0, 13, 5)
    brim = mrect(cv.M(), 8, 5, 13, 6)
    body(cv, crown, P['red'], sh=.3, hl=.35)
    body(cv, brim, P['red_d'], sh=.2, hl=.2)
    cv.px(6, 1, P['yellow'])                       # botão no topo
    cv.fill(crown & mrect(cv.M(), 3, 3, 5, 4), P['white'])  # logótipo
    cv.outline()
    return cv


# ------------------------------------------------------------ fase 4: parque
def _rock(shape, light_f, dark_f, cracks):
    """Pedra 24x15 (salta-se) em facetas: corpo médio, faces de cima claras, faces na sombra e fendas."""
    cv = Cv(24, 15)
    mid = mix(P['gray'], P['gray_d'], .5)
    m = mpoly(cv.M(), shape)
    cv.fill(m, mid)
    for f in light_f:
        cv.fill(mpoly(cv.M(), f) & m, P['gray'])
    for f in dark_f:
        cv.fill(mpoly(cv.M(), f) & m, P['gray_d'])
    top = edge_top(m)
    cv.fill(top & mrect(cv.M(), 0, 0, 13, 14), P['gray_l'])           # brilho na aresta de cima, à esquerda
    cv.fill(edge_bottom(m), mix(P['gray_d'], OUT, .35))
    for c in cracks:
        cv.fill(mline(cv.M(), c) & m, mix(P['gray_d'], OUT, .5))
    cv.outline()
    return cv


def park_rock():
    """Pedra bicuda."""
    return _rock([(1, 13), (2, 8), (6, 6), (9, 1), (15, 2), (18, 6), (22, 9), (22, 13)],
                 [[(2, 8), (6, 6), (9, 1), (12, 7), (7, 10)], [(9, 1), (15, 2), (12, 7)]],
                 [[(12, 7), (15, 2), (18, 6), (22, 9), (22, 13), (14, 13)]],
                 [[(12, 7), (14, 13)], [(7, 10), (8, 13)], [(18, 9), (20, 10)]])


def park_rock_b():
    """Dois blocos encostados."""
    return _rock([(1, 13), (1, 6), (4, 3), (10, 2), (13, 5), (17, 4), (21, 6), (22, 13)],
                 [[(1, 6), (4, 3), (10, 2), (11, 6), (4, 7)], [(13, 5), (17, 4), (21, 6), (16, 8)]],
                 [[(11, 6), (13, 5), (16, 8), (15, 13), (11, 13)], [(16, 8), (21, 6), (22, 13), (18, 13)]],
                 [[(11, 6), (12, 13)], [(1, 6), (4, 7), (11, 6)], [(5, 10), (7, 11)]])


def park_rock_c():
    """Pedregulho redondo e rachado."""
    return _rock([(2, 13), (1, 9), (4, 4), (9, 2), (16, 3), (20, 7), (22, 11), (21, 13)],
                 [[(1, 9), (4, 4), (9, 2), (16, 3), (11, 7), (5, 8)]],
                 [[(11, 7), (16, 3), (20, 7), (22, 11), (21, 13), (13, 13)]],
                 [[(11, 7), (9, 10), (11, 13)], [(11, 7), (14, 8), (17, 7)], [(5, 8), (4, 11)]])


def park_bench():
    """Banco de jardim 32x18 (salta-se), de lado, com encosto."""
    cv = Cv(32, 18)
    legs = mrect(cv.M(), 3, 12, 4, 17) | mrect(cv.M(), 27, 12, 28, 17)
    cv.fill(legs, P['gray_d'])
    seat = mrect(cv.M(), 1, 9, 30, 11)
    back = mrect(cv.M(), 1, 1, 30, 3) | mrect(cv.M(), 1, 5, 30, 6)
    posts = mrect(cv.M(), 3, 1, 4, 9) | mrect(cv.M(), 27, 1, 28, 9)
    cv.fill(posts, P['gray_d'])
    body(cv, back, P['brown_l'], sh=.25, hl=.25)
    body(cv, seat, P['brown_l'], sh=.25, hl=.25)
    cv.outline()
    return cv


def _leaf_ball(cv, bumps, base):
    """Copa redonda aos tufos (estilo pixel): cada tufo tem baixo escuro, meio, topo claro e um brilho."""
    dark, lit, hi = shade(base, .42), mix(base, P['lime'], .45), light(mix(base, P['lime'], .5), .4)
    whole = cv.M()
    for cx, cy, r in bumps:
        mellipse(whole, cx, cy, r, r * .9)
    cv.fill(whole, dark)
    rnd = random.Random(7)
    for cx, cy, r in bumps:
        cv.fill(mellipse(cv.M(), cx - r * .2, cy - r * .3, r * .72, r * .55) & whole, base)
        cv.fill(mellipse(cv.M(), cx - r * .35, cy - r * .45, r * .45, r * .3) & whole, lit)
        cv.px(int(cx - r * .45), int(cy - r * .55), hi)
        for k in range(r):   # folhinhas escuras dentro do tufo (textura)
            x, y = int(cx + rnd.uniform(-r * .7, r * .6)), int(cy + rnd.uniform(-r * .3, r * .6))
            if 0 <= y < cv.h and 0 <= x < cv.w and whole[y, x]:
                cv.px(x, y, shade(base, .18))
    return whole


def _pine_tiers(cv, cx, tiers, base):
    """Copa de pinheiro aos andares: cada andar é um triângulo com a borda de baixo em serra,
    o lado esquerdo mais claro e o direito na sombra. tiers = [(topo, baixo, meia-largura), ...] de cima para baixo."""
    dark, lit = shade(base, .35), light(base, .25)
    whole = cv.M()
    for top, bot, half in tiers:
        tri = mpoly(cv.M(), [(cx, top), (cx - half, bot), (cx + half, bot)])
        for x in range(int(cx - half), int(cx + half) + 1, 3):          # serra por baixo
            mpoly(tri, [(x, bot), (x + 2, bot), (x + 1, bot + 2)])
        whole |= tri
    cv.fill(whole, base)
    yy, xx = np.mgrid[0:cv.h, 0:cv.w]
    cv.fill(whole & (xx > cx + 1), dark)
    cv.fill(whole & (xx < cx - 2) & ((xx + yy) % 3 == 0), lit)          # agulhas claras à esquerda
    for top, bot, half in tiers:                                          # sombra por baixo de cada andar
        cv.fill(whole & (yy == bot) & (xx > cx + 1), shade(base, .5))
    return whole


def _low_branch(cv, c):
    """O ramo baixo atravessado (passa-se a deslizar): do tronco (x ~36) até à ponta à esquerda (x 4),
    com a parte de baixo a ~25 px do chão. Igual em todas as árvores do Parque."""
    branch = mpoly(cv.M(), [(4, 34), (37, 30), (37, 36), (6, 39)]) | mline(cv.M(), [(20, 33), (16, 27)], 2)
    body(cv, branch, c, sh=.3, hl=.25)


def tree_branch():
    """Pinheiro 48x64 de tronco alto com um ramo baixo atravessado (passa-se a deslizar).
    O ramo está centrado no x 24 (pivô); o tronco fica à direita, atrás."""
    cv = Cv(48, 64)
    trunk = mrect(cv.M(), 35, 14, 39, 63) | mpoly(cv.M(), [(31, 63), (35, 57), (39, 57), (43, 63)])
    body(cv, trunk, P['brown'], sh=.35, hl=.2)
    cv.fill(mrect(cv.M(), 39, 14, 39, 60) & trunk, shade(P['brown'], .3))
    for x, y in [(36, 24), (37, 42), (36, 50)]:
        cv.fill(mrect(cv.M(), x, y, x, y + 3), P['brown_d'])
    _low_branch(cv, P['brown'])
    pine = mix(P['teal'], P['green_d'], .55)
    _pine_tiers(cv, 37, [(0, 8, 5), (3, 13, 7), (7, 18, 9), (11, 23, 10), (15, 28, 10)], pine)
    _leaf_ball(cv, [(9, 32, 5), (15, 30, 4), (4, 34, 3)], pine)   # agulhas na ponta do ramo
    cv.outline()
    return cv


def tree_branch_b():
    """Árvore 48x64 de tronco alto, claro e torcido, com copa amarelada aos tufos e o mesmo ramo baixo."""
    cv = Cv(48, 64)
    bark = mix(P['gray_l'], P['brown_l'], .35)
    trunk = (mline(cv.M(), [(37, 62), (39, 52), (35, 43), (38, 33), (35, 24), (37, 16)], 5)
             | mpoly(cv.M(), [(31, 63), (36, 56), (41, 56), (45, 63)])
             | mline(cv.M(), [(36, 20), (29, 13)], 3) | mline(cv.M(), [(38, 19), (44, 12)], 2))
    body(cv, trunk, bark, sh=.35, hl=.25)
    for x, y in [(37, 47), (38, 37), (36, 28), (39, 57)]:
        cv.px(x, y, shade(bark, .35)); cv.px(x, y + 1, shade(bark, .35))
    _low_branch(cv, bark)
    leaf = mix(mix(P['lime'], P['yellow'], .3), P['green_d'], .3)
    _leaf_ball(cv, [(30, 13, 9), (40, 12, 7), (35, 7, 6), (22, 16, 5), (45, 16, 3)], leaf)
    _leaf_ball(cv, [(9, 31, 6), (16, 28, 5), (4, 33, 4)], leaf)
    cv.outline()
    return cv


def bird_frame(f):
    """Pássaro 16x12 a voar para a esquerda; f 0 = asa em cima, 1 = asa em baixo."""
    cv = Cv(16, 12)
    b = mellipse(cv.M(), 8, 6.5, 5, 3)
    head = mellipse(cv.M(), 4, 5, 2.5, 2.5)
    tail = mpoly(cv.M(), [(12, 5), (15, 3), (15, 7)])
    wing = mpoly(cv.M(), [(6, 5), (11, 5), (10, 0)]) if f == 0 else mpoly(cv.M(), [(6, 7), (11, 7), (10, 11)])
    body(cv, b | head | tail, P['gray_d'], sh=.25, hl=.3)
    body(cv, wing, P['gray'], sh=.2, hl=.3)
    cv.px(3, 4, P['white']); cv.px(3, 5, OUT)
    cv.fill(mpoly(cv.M(), [(1, 5), (-1, 6), (1, 7)]), P['orange'])
    cv.outline()
    return cv


def car():
    """Carro 64x32 de lado, virado para a direita, porta ao meio (x ~26-40)."""
    cv = Cv(64, 32)
    shell = mpoly(cv.M(), [(2, 14), (14, 13), (22, 3), (44, 3), (54, 13), (62, 15), (62, 25), (2, 25)])
    body(cv, shell, P['red'], sh=.3, hl=.3)
    win = mpoly(cv.M(), [(24, 6), (32, 6), (32, 13), (18, 13)]) | mpoly(cv.M(), [(35, 6), (43, 6), (50, 13), (35, 13)])
    cv.fill(win, mix(P['cyan'], P['white'], .4))
    cv.fill(mrect(cv.M(), 33, 6, 34, 24), shade(P['red'], .35))       # pilar / porta
    cv.fill(mrect(cv.M(), 37, 16, 39, 16), P['gray_l'])              # puxador
    cv.fill(mrect(cv.M(), 58, 16, 61, 18), P['yellow'])              # farol
    for cx in (14, 50):
        w = mellipse(cv.M(), cx, 25, 6, 6)
        cv.fill(w, P['gray_d'])
        cv.fill(mellipse(cv.M(), cx, 25, 2.5, 2.5), P['gray_l'])
    cv.outline()
    return cv


def finish_arch():
    """Arco da meta 80x64: dois postes e faixa aos quadrados no topo."""
    cv = Cv(80, 64)
    posts = mrect(cv.M(), 2, 10, 6, 63) | mrect(cv.M(), 73, 10, 77, 63)
    body(cv, posts, P['gray_l'], sh=.25, hl=.2)
    banner = mrect(cv.M(), 0, 2, 79, 13)
    cv.fill(banner, P['white'])
    for y in range(3, 13):
        for x in range(1, 79):
            if ((x // 4) + (y - 3) // 4) % 2:
                cv.px(x, y, OUT)
    cv.outline()
    return cv


def mud_puddle():
    """Poça de lama 32x6 (situação do Parque)."""
    cv = Cv(32, 6)
    m = mellipse(cv.M(), 15.5, 3, 14.5, 2.2) | mellipse(cv.M(), 25, 2.5, 5, 1.6)
    c = P['brown_d']
    cv.fill(m, c)
    cv.fill(mrect(cv.M(), 7, 2, 12, 2) & m, light(c, .3)); cv.px(20, 2, light(c, .5))
    cv.outline()
    return cv


def footprint():
    """Pegada de lama 6x3 (calcanhar atrás, sola à frente)."""
    cv = Cv(6, 3)
    cv.fill(mrect(cv.M(), 0, 1, 1, 2), P['brown_d'])
    cv.fill(mrect(cv.M(), 3, 0, 4, 0) | mrect(cv.M(), 3, 1, 5, 2), P['brown_d'])
    return cv


def fight_cloud_frame(f):
    """Nuvem de pancadaria 72x60 (Parque, apanhado): raios atrás, punhos e pernas de fora, nuvem aos tufos.
    3 frames: os membros e os tufos mexem."""
    cv = Cv(72, 60)
    j = [0, 2, -2][f]
    # raios amarelos de contorno vermelho nas diagonais
    bolt = [(0, 0), (9, 4), (7, 7), (17, 13), (5, 10), (7, 7)]
    for ox, oy, sx, sy in [(4, 8, 1, 1), (68, 8, -1, 1), (4, 52, 1, -1), (68, 52, -1, -1)]:
        m = mpoly(cv.M(), [(ox + sx * x, oy + sy * y) for x, y in bolt])
        cv.fill(dil(m, True), P['red_d'])
        cv.fill(m, P['yellow'])

    def part(m, c):
        cv.fill(dil(m), OUT)
        cv.fill(m, c)

    def fist(a, hand, skin):
        """Braço até um punho fechado: bloco com os 3 sulcos dos dedos em cima e o polegar de lado."""
        part(mline(cv.M(), [a, (hand[0] + 2, hand[1] + 3)], 4), skin)
        x, y = hand
        part(mrect(cv.M(), x + 1, y, x + 7, y + 7) | mrect(cv.M(), x, y + 1, x + 8, y + 6), skin)
        for fx in (x + 2, x + 4, x + 6):
            cv.fill(mrect(cv.M(), fx, y, fx, y + 2), shade(skin, .35))
        cv.fill(mrect(cv.M(), x + 2, y + 5, x + 6, y + 5), shade(skin, .35))      # polegar

    def leg(a, b, trouser, shoe):
        """Perna e bota em L: `shoe` é um polígono, com a sola mais escura na última aresta."""
        part(mline(cv.M(), [a, b], 5), trouser)
        part(mpoly(cv.M(), shoe), P['brown'])
        cv.fill(mline(cv.M(), shoe[-2:], 2), P['brown_d'])

    # punhos (em cima e em baixo à esquerda), pernas com botas (esquerda, direita, baixo)
    fist((40, 20), (45 + j, 1), P['skin2'])
    fist((22, 38), (3, 40 - j), P['skin3'])
    leg((20, 28), (8, 24 + j), P['blue'], [(5, 20 + j), (11, 22 + j), (9, 31 + j), (2, 32 + j), (1, 28 + j), (4, 27 + j)])
    leg((50, 28), (60, 25 - j), P['red_d'], [(66, 21 - j), (60, 23 - j), (62, 31 - j), (70, 33 - j), (70, 29 - j), (67, 28 - j)])
    leg((37, 38), (39 - j, 50), P['green'], [(36 - j, 50), (42 - j, 49), (44 - j, 52), (49 - j, 53), (49 - j, 57), (37 - j, 57)])

    k = [0, 1, -1][f]
    bumps = [(36, 23, 12 + k), (26, 27, 9 - k), (47, 26, 9 - k), (21, 34, 7 + k), (30, 36, 9 - k),
             (43, 36, 9 + k), (52, 33, 6 - k), (36, 30, 13)]
    cloud = cv.M()
    for cx, cy, r in bumps:
        mellipse(cloud, cx, cy, r, r * .85)
    cv.fill(dil(cloud, True), OUT)
    cv.fill(cloud, P['gray_l'])
    for cx, cy, r in bumps:                                                # topo claro de cada tufo
        cv.fill(mellipse(cv.M(), cx - 1, cy - 2, r - 1.5, r * .85 - 2) & cloud, P['white'])
    for pts in [[(29, 27), (27, 23), (31, 21), (35, 23)], [(40, 20), (45, 21), (46, 25), (43, 26)],
                [(33, 36), (36, 39), (41, 38), (42, 34)], [(18, 30), (21, 28), (23, 31)], [(50, 31), (53, 29), (56, 32)]]:
        cv.fill(mline(cv.M(), [(x + k, y) for x, y in pts]), P['gray_d'])   # redemoinhos
    # riscos de impacto
    for pts in [[(24, 3), (27, 9)], [(29, 2), (30, 8)], [(1, 15), (7, 18)], [(65, 44), (70, 47)], [(22, 52), (19, 57)]]:
        cv.fill(mline(cv.M(), [(x, y + (j if f else 0) // 2) for x, y in pts]), OUT)
    return cv


def stamina_icon():
    """Sapatilha 12x12 (ícone da barra de stamina)."""
    cv = Cv(12, 12)
    shoe = mpoly(cv.M(), [(1, 5), (5, 5), (6, 7), (11, 8), (11, 10), (1, 10)])
    body(cv, shoe, P['orange'], sh=.3, hl=.3)
    cv.fill(mrect(cv.M(), 1, 10, 11, 10), P['white'])
    for x in (2, 5, 8):
        cv.px(x, 1 + x // 3, P['yellow'])
    cv.outline()
    return cv



# ------------------------------------------------------------ fase 5: sala de espera
def cough_ring():
    """Anel do minijogo da tosse, 48x48 branco com contorno (a UI pinta-o: cinza o anel, vermelho a zona)."""
    cv = Cv(48, 48)
    outer = mellipse(cv.M(), 23.5, 23.5, 23, 23)
    inner = mellipse(cv.M(), 23.5, 23.5, 19, 19)
    ring = outer & ~inner
    cv.fill(ring, P['white'])
    cv.fill(outer & ~mellipse(cv.M(), 23.5, 23.5, 22, 22), OUT)
    cv.fill(mellipse(cv.M(), 23.5, 23.5, 20, 20) & ~inner, OUT)
    return cv


def cough_needle():
    """Seta que corre à volta do anel, 12x12, a apontar para baixo (para o centro)."""
    cv = Cv(12, 12)
    m = mpoly(cv.M(), [(1, 1), (10, 1), (5.5, 10)])
    body(cv, m, P['cyan'], hl=.4)
    cv.outline()
    return cv


def anger():
    """Veia de raiva (cruz vermelha às curvas) por cima da cabeça, 11x11."""
    cv = Cv(11, 11)
    m = cv.M()
    for pts in ([(1, 3), (4, 4), (3, 1)], [(9, 3), (6, 4), (7, 1)], [(1, 7), (4, 6), (3, 9)], [(9, 7), (6, 6), (7, 9)]):
        m |= mline(cv.M(), pts, 2)
    cv.fill(m, P['red'])
    cv.fill(m & edge_top(m), light(P['red'], .35))
    cv.outline()
    return cv
