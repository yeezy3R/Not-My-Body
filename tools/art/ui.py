"""UI art: panels, buttons, icons, logo, coming-soon illustrations, stamp."""
import random
import numpy as np
from PIL import Image, ImageDraw
from pix import Cv, M, mrect, mpx, mline, mellipse, mpoly, mrows, dil, edge_left, edge_bottom, edge_top
from palette import P, OUT, mix, shade, light
import characters as ch


def rrect_mask(cv, x0, y0, x1, y1, r):
    m = mrect(cv.M(), x0, y0, x1, y1)
    for (cx, cy) in [(x0, y0), (x1, y0), (x0, y1), (x1, y1)]:
        sx = 1 if cx == x0 else -1; sy = 1 if cy == y0 else -1
        for i in range(r):
            for j in range(r - i):
                if i + j < r - 1 or (r >= 3 and i + j < r):
                    pass
        # cut a stair corner
        for k in range(r):
            mrect_cut = mrect(cv.M(), cx, cy + sy * k, cx + sx * (r - 1 - k), cy + sy * k)
            m &= ~mrect_cut
    return m


def panel():
    cv = Cv(32, 32)
    sh = rrect_mask(cv, 1, 2, 30, 30, 3)
    m = rrect_mask(cv, 1, 1, 30, 29, 3)
    cv.fill(sh, shade(P['cream'], .45))
    cv.fill(m, P['cream'])
    cv.fill(m & edge_top(m), light(P['cream'], .6))
    cv.fill(m & mrect(cv.M(), 0, 27, 31, 29) & ~mrect(cv.M(), 0, 0, 31, 26), mix(P['cream'], P['brown_l'], .35))
    cv.outline()
    return cv


def button(pressed=False, hover=False):
    """Botão com degrau em baixo (lip), brilho em cima e sombra roxa como o logótipo.
    hover: face amarela (rato por cima ou selecionado). pressed: afundado, sem degrau."""
    cv = Cv(32, 16)
    base = P['yellow'] if hover else P['orange']
    if pressed:
        base = shade(P['orange'], .15)
    lip_c = mix(shade(base, .4), P['purple'], .35)
    if not pressed:
        m = rrect_mask(cv, 1, 1, 30, 11, 2)
        lip = rrect_mask(cv, 1, 3, 30, 13, 2)
        cv.fill(lip, lip_c)
        cv.fill(m, base)
        cv.fill(m & mrect(cv.M(), 3, 2, 28, 2), light(base, .6))   # brilho
        cv.fill(m & mrect(cv.M(), 2, 3, 2, 9), light(base, .3))    # luz na borda esquerda
        cv.fill(m & mrect(cv.M(), 3, 10, 28, 10), shade(base, .12))  # base da face
    else:
        m = rrect_mask(cv, 1, 3, 30, 13, 2)
        cv.fill(m, base)
        cv.fill(m & mrect(cv.M(), 2, 4, 29, 4), shade(base, .3))   # sombra interior em cima
    cv.outline()
    # Sombra roxa por baixo (fora do contorno), como a do logótipo.
    sh = rrect_mask(cv, 2, 15, 29, 15, 1)
    cv.fill(sh, P['purple'])
    return cv


def shame_icon():
    cv = Cv(16, 16)
    m = mellipse(cv.M(), 7.5, 8, 6.6, 6.4)
    cv.fill(m, P['yellow']); cv.fill(m & edge_bottom(m), P['orange']); cv.fill(m & edge_left(m), P['orange'])
    for x in (3, 4, 10, 11):
        cv.px(x, 10, P['blush'])
    cv.px(4, 11, P['blush']); cv.px(10, 11, P['blush'])
    for ex in (5, 9):
        cv.px(ex, 7, OUT); cv.px(ex + 1, 7, OUT)
        cv.px(ex + (0 if ex == 5 else 1), 6, OUT)
    for x, y in [(5, 12), (6, 11), (7, 12), (8, 11), (9, 12)]:
        cv.px(x, y, OUT)
    cv.outline()
    for x, y, c in [(13, 1, P['cyan']), (13, 2, P['cyan']), (12, 3, P['cyan']), (13, 3, P['white']), (14, 3, P['cyan']),
                    (13, 4, P['blue'])]:
        cv.px(x, y, c)
    return cv


def itch_icon():
    """Botão do itch.io 24x24: a lojinha do logótipo (toldo com bicos + cara de comando), branca em vermelho."""
    cv = Cv(24, 24)
    red = (250, 92, 92)
    badge = rrect_mask(cv, 0, 0, 23, 22, 4)
    cv.fill(rrect_mask(cv, 0, 1, 23, 23, 4), shade(red, .35))  # degrau em baixo, como os botões
    cv.fill(badge, red)
    cv.fill(badge & edge_top(badge), light(red, .35))
    w = P['white']
    awning = mpoly(cv.M(), [(6, 3), (17, 3), (20, 7), (3, 7)])
    for cx in (4.5, 9, 14, 18.5):  # bicos do toldo, com vermelho entre eles
        awning |= mellipse(cv.M(), cx, 8.2, 1.6, 1.6)
    shop = mrect(cv.M(), 5, 12, 18, 18)
    cv.fill(awning | shop, w)
    for x0 in (8, 14):  # olhos / botões do comando
        cv.fill(mrect(cv.M(), x0, 14, x0 + 1, 15), red)
    cv.fill(mrect(cv.M(), 11, 16, 12, 16), red)
    cv.outline()
    return cv

def github_icon():
    """Ícone 24x24 do GitHub: gato (octocat simplificado) branco num círculo escuro, com degrau."""
    cv = Cv(24, 24)
    dark = (40, 44, 52)
    cv.fill(mellipse(cv.M(), 11.5, 12.5, 11, 11), shade(dark, .4))
    disc = mellipse(cv.M(), 11.5, 11.5, 11, 11)
    cv.fill(disc, dark)
    cv.fill(disc & edge_top(disc), light(dark, .35))
    w = P['white']
    cat = mellipse(cv.M(), 11.5, 10.5, 6, 5)
    cat |= mpoly(cv.M(), [(6, 3), (9, 6), (6, 8)]) | mpoly(cv.M(), [(17, 3), (17, 8), (14, 6)])  # orelhas
    cat |= mrect(cv.M(), 9, 15, 14, 19)  # pescoço / corpo
    cat |= mrect(cv.M(), 6, 16, 8, 16) | mrect(cv.M(), 5, 14, 5, 15)  # cauda
    cv.fill(cat, w)
    for x in (9, 14):
        cv.fill(mrect(cv.M(), x, 10, x, 11), dark)  # olhos
    cv.outline()
    return cv


def book_icon():
    """Ícone 24x24 de portefólio: livro aberto branco num círculo verde-azulado, com degrau."""
    cv = Cv(24, 24)
    c = P['teal']
    cv.fill(mellipse(cv.M(), 11.5, 12.5, 11, 11), shade(c, .4))
    disc = mellipse(cv.M(), 11.5, 11.5, 11, 11)
    cv.fill(disc, c)
    cv.fill(disc & edge_top(disc), light(c, .35))
    left = mpoly(cv.M(), [(4, 7), (11, 8), (11, 18), (4, 17)])
    right = mpoly(cv.M(), [(12, 8), (19, 7), (19, 17), (12, 18)])
    cv.fill(left | right, P['white'])
    cv.fill(mrect(cv.M(), 11, 8, 12, 18), P['gray_l'])  # lombada
    for y in (10, 12, 14):  # linhas de texto
        cv.fill(mrect(cv.M(), 6, y, 9, y), P['gray'])
        cv.fill(mrect(cv.M(), 14, y, 17, y), P['gray'])
    cv.fill(mrect(cv.M(), 16, 5, 17, 9), P['red'])  # marcador
    cv.outline()
    return cv

GLYPHS = {
    'N': ["11...11", "111..11", "1111.11", "11.1111", "11..111", "11...11", "11...11"],
    'O': [".1111.", "11..11", "11..11", "11..11", "11..11", "11..11", ".1111."],
    'T': ["111111", "111111", "..11..", "..11..", "..11..", "..11..", "..11.."],
    'M': ["11...11", "111.111", "1111111", "11.1.11", "11...11", "11...11", "11...11"],
    'Y': ["11..11", "11..11", ".1111.", "..11..", "..11..", "..11..", "..11.."],
    'B': ["11111.", "11..11", "11..11", "11111.", "11..11", "11..11", "11111."],
    'D': ["11111.", "11..11", "11..11", "11..11", "11..11", "11..11", "11111."],
    ' ': ["...", "...", "...", "...", "...", "...", "..."],
}


def word(text, scale, c_top, c_bot):
    w = sum(len(GLYPHS[ch_][0]) * scale + scale for ch_ in text) - scale
    h = 7 * scale
    cv = Cv(w + 6, h + 7)
    x = 3
    for ch_ in text:
        g = GLYPHS[ch_]
        for gy, row in enumerate(g):
            for gx, v in enumerate(row):
                if v == '1':
                    for yy in range(scale):
                        y = 3 + gy * scale + yy
                        t = (y - 3) / h
                        cv.rect(x + gx * scale, y, x + gx * scale + scale - 1, y, mix(c_top, c_bot, t))
        x += len(g[0]) * scale + scale
    letters = cv.opaque()
    # highlight on top edge
    cv.fill(letters & edge_top(letters), light(c_top, .6))
    # 2px outline + 2px drop shadow
    o1 = dil(letters) & ~letters
    o2 = dil(letters | o1, True) & ~(letters | o1)
    cv.fill(o1 | o2, OUT)
    allm = cv.opaque()
    sh = np.zeros_like(allm); sh[2:, 1:] = allm[:-2, :-1]
    cv.fill(sh & ~allm, P['purple'])
    return cv


def logo():
    cv = Cv(200, 60)
    l1 = word("NOT MY", 3, P['yellow'], P['orange'])
    l2 = word("BODY", 3, P['cyan'], P['pink'])
    l2.a = l2.a[::-1, ::-1].copy()
    cv.paste(l1, (200 - l1.w) // 2, 0)
    cv.paste(l2, (200 - l2.w) // 2 + 14, 30)
    return cv


# ------------------------------------------------------------ coming soon (96x64)
def frame_bg(c):
    im = Image.new('RGBA', (96, 64), (*c, 255))
    return im, ImageDraw.Draw(im)


def finish_card(im):
    d = ImageDraw.Draw(im)
    d.rectangle([0, 0, 95, 63], outline=(*OUT, 255))
    a = np.array(im)
    for (x, y) in [(0, 0), (95, 0), (0, 63), (95, 63)]:
        a[y, x, 3] = 0
    return Image.fromarray(a, 'RGBA')


def char_frame(sp, idx):
    poses = ch.make_poses(sp)
    return ch.draw_character(sp, poses[idx]).img()


def soon_salon():
    im, d = frame_bg(P['lilac'])
    d.rectangle([0, 46, 95, 63], fill=(*P['white'], 255))
    for x in range(0, 96, 8):
        for y in (46, 54):
            if ((x // 8) + (y // 8)) % 2:
                d.rectangle([x, y, x + 7, y + 7], fill=(*P['gray_l'], 255))
    d.line([0, 46, 95, 46], fill=(*OUT, 255))
    # mirror
    d.rounded_rectangle([54, 6, 88, 40], 6, fill=(*mix(P['cyan'], P['white'], .5), 255), outline=(*OUT, 255))
    d.line([60, 30, 72, 12], fill=(*P['white'], 255)); d.line([64, 32, 76, 14], fill=(*P['white'], 255))
    # chair
    d.rectangle([18, 34, 22, 52], fill=(*P['red'], 255), outline=(*OUT, 255))
    d.rectangle([20, 46, 44, 50], fill=(*P['red'], 255), outline=(*OUT, 255))
    d.rectangle([30, 51, 33, 58], fill=(*P['gray'], 255), outline=(*OUT, 255))
    d.rectangle([24, 58, 40, 60], fill=(*P['gray_d'], 255), outline=(*OUT, 255))
    sp = dict(skin='skin2', hair='half', hair_c='brown', top='shirt', top_c='white', legs_c='navy', acc=[], seed=1)
    c = char_frame(sp, 8)
    im.alpha_composite(c, (16, 22))
    # hair clumps on floor + scissors
    for x in (50, 58, 66):
        d.arc([x, 54, x + 6, 60], 180, 360, fill=(*P['brown'], 255))
    d.ellipse([70, 40, 74, 44], outline=(*OUT, 255)); d.ellipse([70, 45, 74, 49], outline=(*OUT, 255))
    d.line([74, 42, 84, 46], fill=(*P['gray'], 255), width=2); d.line([74, 47, 84, 43], fill=(*P['gray'], 255), width=2)
    return finish_card(im)


def soon_class():
    im, d = frame_bg(P['cream'])
    d.rectangle([10, 6, 70, 32], fill=(*P['green_d'], 255), outline=(*P['brown'], 255), width=2)
    d.line([16, 12, 30, 12], fill=(*P['white'], 255)); d.line([16, 17, 40, 17], fill=(*P['white'], 255))
    d.text((44, 12), "?", fill=(*P['white'], 255))
    d.rectangle([0, 50, 95, 63], fill=(*P['brown_l'], 255)); d.line([0, 50, 95, 50], fill=(*OUT, 255))
    sp = dict(skin='skin4', hair='ponytail', hair_c='out', top='stripes', top_c='red', top2='white', legs_c='blue',
              acc=[], seed=2, big_eyes=True)
    poses = ch.make_poses(sp)
    p = dict(poses[8]); p['nearm'] = [(0, 0), (5, -4), (6, -11)]; p['face'] = 'blush'
    c = ch.draw_character(sp, p).img()
    a = np.array(c); a[..., 3] = (a[..., 3] * .65).astype(np.uint8); c = Image.fromarray(a, 'RGBA')
    # desk
    d.rectangle([44, 40, 66, 43], fill=(*P['brown'], 255), outline=(*OUT, 255))
    d.rectangle([62, 43, 64, 56], fill=(*P['gray_d'], 255))
    d.rectangle([20, 44, 24, 56], fill=(*P['gray_d'], 255))
    im.alpha_composite(c, (22, 24))
    # other desks
    d.rectangle([74, 40, 94, 43], fill=(*P['brown'], 255), outline=(*OUT, 255))
    return finish_card(im)


def soon_presentation():
    im, d = frame_bg(P['navy'])
    # projector beam
    d.polygon([(82, 46), (12, 6), (12, 40)], fill=(*mix(P['navy'], P['yellow_l'], .2), 255))
    # cracked screen pieces
    rnd = random.Random(5)
    pieces = [[(10, 4), (32, 4), (26, 20), (10, 16)], [(34, 4), (58, 4), (54, 18), (28, 22)],
              [(10, 18), (26, 22), (22, 38), (10, 38)], [(28, 24), (52, 20), (56, 38), (24, 38)],
              [(56, 6), (64, 4), (64, 38), (58, 38), (56, 22)]]
    for i, pc in enumerate(pieces):
        ox, oy = (i % 3) - 1, (i % 2) * 2 - 1
        pts = [(x + ox, y + oy) for x, y in pc]
        d.polygon(pts, fill=(*mix(P['white'], P['cyan'], .2 + .1 * (i % 2)), 255), outline=(*OUT, 255))
    d.line([20, 10, 30, 10], fill=(*P['gray'], 255)); d.line([38, 28, 48, 28], fill=(*P['gray'], 255))
    # floating words
    for (x, y, w) in [(70, 4, 12), (76, 12, 8), (66, 20, 10), (84, 26, 7)]:
        d.rectangle([x - 1, y - 1, x + w + 1, y + 3], fill=(*OUT, 255))
        d.rectangle([x, y, x + w, y + 2], fill=(*P['yellow_l'], 255))
        d.point((x + w // 2, y + 5), fill=(*P['yellow_l'], 255))
    d.rectangle([0, 56, 95, 63], fill=(*P['purple'], 255)); d.line([0, 56, 95, 56], fill=(*OUT, 255))
    # projector
    d.rectangle([80, 44, 92, 50], fill=(*P['gray'], 255), outline=(*OUT, 255))
    d.ellipse([78, 45, 82, 49], fill=(*P['yellow_l'], 255), outline=(*OUT, 255))
    d.rectangle([85, 51, 87, 56], fill=(*P['gray_d'], 255))
    sp = dict(skin='skin3', hair='bob', hair_c='brown_d', top='jacket', top_c='blue', top2='white', legs_c='gray_d',
              acc=['tie'], seed=3)
    c = char_frame(sp, 9)
    im.alpha_composite(c, (60, 25))
    return finish_card(im)


def report_stamp():
    cv = Cv(48, 24)
    outer = rrect_mask(cv, 1, 1, 46, 22, 3)
    inner = rrect_mask(cv, 4, 4, 43, 19, 2)
    ring = outer & ~inner
    cv.fill(ring, P['red'])
    cv.fill(rrect_mask(cv, 5, 5, 42, 18, 2) & ~rrect_mask(cv, 6, 6, 41, 17, 2), P['red'])
    rnd = random.Random(12)
    a = cv.a
    for _ in range(26):
        x, y = rnd.randint(0, 47), rnd.randint(0, 23)
        if a[y, x, 3]:
            a[y, x, 3] = 0 if rnd.random() < .5 else 150
    return cv
