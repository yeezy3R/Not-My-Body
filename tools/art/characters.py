"""Parametric chibi character generator. 24x32 frames, facing right.

Strip of 10 frames: 0-1 idle, 2-5 walk, 6 jump, 7 trip, 8 sit, 9 blush.
(look: 10-11 sentado a olhar; slide: 13 frames, slide no 12;
 react: 15 frames, 12 repete o sentado, 13 sentado zangado, 14 sentado a julgar, todos a olhar para a frente.)
"""
import random
from pix import Cv, M, mrect, mpx, mline, mellipse, mrows, dil, edge_left, edge_bottom, strip
from palette import P, OUT, mix, shade, light, map_rgba

FW, FH = 24, 32


def col(c):
    return P[c] if isinstance(c, str) else c


# ---------------------------------------------------------------- poses
def make_poses(sp, look=False):
    h = sp.get('h', 0)
    base = dict(dy=0, hx=0, hy=0, lean=0, breath=0, face='normal', sit=False)

    def pose(**kw):
        d = dict(base); d.update(kw); return d
    # legs: polylines of 2px-brush points, last point = ankle (shoe drawn below)
    stand_legs = dict(far=[(10, 24), (10, 28)], near=[(12, 24), (12, 28)])
    ps = []
    ps.append(pose(**stand_legs, farm=[(0, 0), (-1, 5)], nearm=[(0, 0), (0, 5)]))
    ps.append(pose(**stand_legs, breath=1, farm=[(0, 0), (-1, 5)], nearm=[(0, 0), (0, 5)]))
    # walk
    ps.append(pose(far=[(10, 24), (9, 26), (7, 28)], near=[(12, 24), (14, 26), (15, 28)],
                   nearm=[(0, 0), (-2, 4)], farm=[(0, 0), (3, 4)]))
    ps.append(pose(dy=-1, far=[(10, 23), (10, 28)], near=[(12, 23), (14, 25), (13, 26)],
                   nearm=[(0, 0), (0, 5)], farm=[(0, 0), (0, 5)]))
    ps.append(pose(far=[(10, 24), (12, 26), (14, 28)], near=[(12, 24), (10, 26), (8, 28)],
                   nearm=[(0, 0), (3, 4)], farm=[(0, 0), (-2, 4)]))
    ps.append(pose(dy=-1, far=[(10, 23), (12, 25), (11, 26)], near=[(12, 23), (12, 28)],
                   nearm=[(0, 0), (0, 5)], farm=[(0, 0), (0, 5)]))
    # jump: arms up
    ps.append(pose(dy=-1, face='happy', far=[(10, 23), (8, 25), (6, 25)], near=[(12, 23), (12, 28)],
                   nearm=[(0, 0), (5, -1), (8, -4)], farm=[(0, 0), (-3, -4), (-5, -6)]))
    # trip: leaning forward, flailing
    ps.append(pose(lean=3, hx=3, hy=2, face='surprised',
                   far=[(11, 24), (8, 24), (5, 22)], near=[(13, 24), (15, 26), (16, 28)],
                   nearm=[(0, 0), (4, -2), (7, -5)], farm=[(0, 0), (-4, -2), (-7, -4)]))
    # sit
    sit_kw = dict(dy=4, sit=True, far=[(9, 26), (14, 26), (14, 28)], near=[(11, 26), (16, 26), (16, 28)],
                  nearm=[(0, 0), (1, 3), (3, 4)], farm=[(0, 0), (1, 3), (3, 4)])
    ps.append(pose(**sit_kw))
    # blush
    ps.append(pose(**stand_legs, face='blush', farm=[(0, 0), (-1, 5)], nearm=[(0, 0), (1, 4), (2, 4)]))
    if look:
        # 10-11: sentado, pupilas a olhar para trás / para a frente (figurantes que seguem o herói)
        ps.append(pose(**sit_kw, face='look_back'))
        ps.append(pose(**sit_kw, face='look_fwd'))
    return ps


# ---------------------------------------------------------------- head / hair
HEAD_ROWS = [(3, 8), (1, 10), (0, 11), (0, 11), (0, 11), (0, 11), (0, 11), (0, 11), (0, 11),
             (0, 11), (0, 11), (1, 11), (3, 10)]


def hair_mask(style, X, Y, wild=False, seed=0):
    m = M(FW, FH)
    back = M(FW, FH)  # hair drawn behind the body (long hair)
    cap = [(3, 8), (1, 10), (0, 11), (0, 11)]

    def cap_rows(y0=-1):
        mrows(m, X, Y + y0, cap)
    if style in ('short', 'spiky', 'messy', 'bun', 'ponytail', 'long', 'bob', 'side'):
        cap_rows()
        mrows(m, X, Y + 3, [(0, 5), (0, 3), (0, 3), (0, 3), (0, 2), (0, 2)])
        mpx(m, X + 8, Y + 3); mpx(m, X + 9, Y + 3); mpx(m, X + 10, Y + 3); mpx(m, X + 11, Y + 3)
        mpx(m, X + 11, Y + 4)
    if style == 'side':   # side-swept fringe
        mrows(m, X + 4, Y + 3, [(0, 5), (2, 4)])
    if style == 'spiky':
        for sx, sy in [(1, -2), (3, -3), (6, -3), (9, -2), (11, 0)]:
            mpx(m, X + sx, Y + sy); mpx(m, X + sx, Y + sy + 1)
        mpx(m, X + 12, Y + 1); mpx(m, X - 1, Y + 2)
    if style == 'messy':
        for sx, sy in [(2, -2), (5, -2), (8, -2), (-1, 1), (12, 2)]:
            mpx(m, X + sx, Y + sy)
    if style == 'bun':
        mellipse(m, X + 2.5, Y - 1.5, 2.6, 2.4)
    if style == 'ponytail':
        mrows(m, X - 3, Y + 2, [(1, 3), (0, 3), (0, 2), (0, 2), (0, 2), (1, 2), (1, 2), (2, 2)])
    if style == 'long':
        mrows(back, X - 1, Y + 3, [(0, 4)] * 12 + [(1, 4), (2, 4)])
        mrows(m, X - 1, Y + 3, [(0, 4)] * 10)
    if style == 'bob':
        mrows(m, X - 1, Y + 3, [(0, 5)] * 8 + [(1, 5)])
        mrows(m, X + 10, Y + 4, [(0, 1), (0, 1), (1, 1)])
    if style in ('curly', 'afro'):
        r = 2.3 if style == 'curly' else 3.2
        pts = [(1, 1), (3, -1), (6, -1.5), (9, -1), (11, 1), (0, 4), (0, 7)] if style == 'curly' else \
              [(0, 0), (3, -2.5), (7, -3), (10, -1.5), (12, 1), (-1, 3.5), (-1, 7), (1, 9)]
        for px_, py_ in pts:
            mellipse(m, X + px_ + .5, Y + py_ + .5, r, r)
        mrows(m, X, Y, [(0, 11), (0, 11), (0, 9)])
        mrows(m, X, Y + 3, [(0, 3)] * 5)
        if style == 'curly':
            mpx(m, X + 10, Y + 3); mpx(m, X + 11, Y + 3)
    if style == 'buzz':
        mrows(m, X, Y, [(3, 8), (1, 10), (0, 11)])
        mrows(m, X, Y + 3, [(0, 2)] * 4)
    if style == 'bald':
        mrows(m, X, Y + 5, [(0, 2), (0, 2), (0, 2), (0, 1)])
    if style == 'half':     # salon victim: only the back half left
        mrows(m, X, Y - 1, [(3, 5), (1, 5), (0, 5), (0, 5)])
        mrows(m, X, Y + 3, [(0, 3)] * 5)
    if style == 'mullet_bad':   # curto e torto em cima, comprido e desigual atrás, com um buraco
        mrows(m, X, Y - 1, [(2, 9), (0, 11), (0, 10), (0, 6)])
        mpx(m, X + 1, Y - 2); mpx(m, X + 2, Y - 2)          # tufo torto
        mrows(m, X - 1, Y + 3, [(0, 3)] * 5)                 # lado esquerdo curto
        mrows(back, X - 2, Y + 3, [(0, 5)] * 5 + [(0, 4), (0, 3), (0, 5), (0, 4), (0, 2), (0, 3), (0, 1)])
        back &= ~mrect(M(FW, FH), X - 2, Y + 8, X - 1, Y + 9)   # buraco na nuca
    if style == 'middle_bad':   # risca ao meio torta, um lado mais comprido, madeixa espetada
        cap_rows()
        m &= ~mline(M(FW, FH), [(X + 6, Y - 1), (X + 5, Y), (X + 6, Y + 1), (X + 5, Y + 2)])
        mrows(m, X - 1, Y + 3, [(0, 3)] * 7)                 # lado esquerdo até Y+9
        mrows(m, X + 9, Y + 3, [(0, 1)] * 2)                 # lado direito só até Y+4
        mline(m, [(X + 7, Y - 1), (X + 8, Y - 4), (X + 10, Y - 6)])   # madeixa espetada
    if wild:
        rnd = random.Random(seed)
        for _ in range(6):
            sx = rnd.choice([-1, 0, 1, 2, 4, 6, 8, 10, 11, 12])
            sy = rnd.choice([-3, -2, -2, 0, 2]) if sx in (-1, 12) else rnd.choice([-3, -3, -2])
            mline(m, [(X + sx, Y + sy), (X + min(max(sx, 1), 10), Y + 1)])
    return m, back


def draw_character(sp, pose):
    cv = Cv(FW, FH)
    h = sp.get('h', 0)
    wide = sp.get('wide', False)
    skin = col(sp['skin']); skin_s = shade(skin, .28)
    hair_c = col(sp.get('hair_c', 'brown_d'))
    top_c = col(sp['top_c']); top_s = shade(top_c, .3)
    legs_c = col(sp.get('legs_c', 'navy')); legs_s = shade(legs_c, .3)
    shoe_c = col(sp.get('shoe_c', 'ink'))
    acc = sp.get('acc', [])
    thought_style = sp.get('thought', False)
    dy, lean = pose['dy'], pose['lean']
    sit = pose['sit']
    tx0, tx1 = (8, 16) if wide else (9, 15)
    ty0 = 16 - h + dy + pose['breath']
    ty1 = 24 + dy
    if sit:
        ty0 = 20 - h // 2 + (pose['breath'])
        ty1 = 27

    def loff(y):
        if lean == 0 or ty1 == ty0:
            return 0
        return int(round(lean * (ty1 - y) / (ty1 - ty0)))

    hx = 6 + pose['hx'] + (1 if wide else 0) - (0)
    hy = ty0 - 13 + pose['hy'] - pose['breath'] + pose['breath']
    if sit:
        hy = ty0 - 13
    X, Y = hx, hy

    hairm, hairback = hair_mask(sp.get('hair', 'short'), X, Y, wild=thought_style and sp.get('hair') not in ('bald',),
                                seed=sp.get('seed', 1))
    if sp.get('hat') in ('toque',):
        hairm &= ~mrows(M(FW, FH), X, Y - 1, [(0, 11)] * 3)

    # --- back hair
    cv.fill(hairback, shade(hair_c, .25))

    # --- shoulders/arms helpers
    def arm(pts_rel, near):
        sx = (tx0 + 2 if not near else tx0 + 2) + loff(ty0 + 1) + (0 if near else 1)
        sy = ty0 + 1
        pts = [(sx + a, sy + b) for a, b in pts_rel]
        m = mline(M(FW, FH), pts, 2)
        hand = M(FW, FH)
        hx_, hy_ = pts[-1]
        mrect(hand, hx_, hy_, hx_ + 1, hy_ + 1)
        sleeve = m & ~hand
        if sp.get('short_sleeve'):
            # skin for the lower half of the arm
            mid = pts[len(pts) // 2] if len(pts) > 2 else ((pts[0][0] + pts[-1][0]) // 2, (pts[0][1] + pts[-1][1]) // 2)
            fore = mline(M(FW, FH), [mid, pts[-1]], 2) & sleeve
            mid2 = mline(M(FW, FH), [pts[0], ((pts[0][0] + mid[0]) // 2, (pts[0][1] + mid[1]) // 2)], 2)
            fore &= ~mid2
            return sleeve & ~fore, hand | fore
        return sleeve, hand

    # far arm
    fs, fh = arm(pose['farm'], False)
    cv.fill(fs, shade(top_c, .45)); cv.fill(fh, shade(skin, .35))

    # far leg
    def leg(pts, c, sc, shoe):
        m = mline(M(FW, FH), pts, 2)
        ax, ay = pts[-1]
        sh = M(FW, FH)
        mrect(sh, ax, ay + 1, ax + 2, ay + 1); mrect(sh, ax, ay + 2, ax + 3, ay + 2)
        if sp.get('legs') == 'skirt' and not sit:
            c = mix(skin, sp.get('tights', skin) if isinstance(sp.get('tights'), tuple) else col(sp.get('tights', sp['skin'])), 1)
        cv.fill(m & ~sh, c)
        cv.fill(sh, shoe)
        cv.fill(sh & edge_bottom(sh), shade(shoe, .35) if shoe != P['ink'] else OUT)
        top_sh = sh & ~dil(sh & edge_bottom(sh)) if False else None
        return m | sh
    farlegs = pose['far']
    nearlegs = pose['near']
    if wide:
        farlegs = [(x - 1, y) for x, y in farlegs]
        nearlegs = [(x + 1, y) for x, y in nearlegs]
    leg(farlegs, legs_s, legs_s, shade(shoe_c, .3))

    # torso
    tm = M(FW, FH)
    for y in range(ty0, ty1 + 1):
        o = loff(y)
        a, b = tx0 + o, tx1 + o
        if y == ty0:
            a += 1; b -= 1
        mrect(tm, a, y, b, y)
    pants = M(FW, FH)
    for y in range(ty1 - 1, ty1 + 1):
        mrect(pants, tx0 + loff(y), y, tx1 + loff(y), y)
    pants &= tm
    upper = tm & ~pants
    if sp.get('legs') == 'skirt' or sp.get('top') == 'dress':
        pants = M(FW, FH)
        sk_c = top_c if sp.get('top') == 'dress' else legs_c
        if not sit:
            mrows(pants, tx0 - 1 + loff(ty1), ty1 - 1, [(1, tx1 - tx0 + 1), (0, tx1 - tx0 + 2), (0, tx1 - tx0 + 3)])
        else:
            mrows(pants, tx0, ty1 - 1, [(0, tx1 - tx0 + 3), (0, tx1 - tx0 + 4)])
        upper = tm & ~pants
        cv.fill(upper, top_c)
        cv.fill(pants, sk_c); cv.fill(pants & edge_left(pants), shade(sk_c, .3))
        cv.fill(pants & edge_bottom(pants), shade(sk_c, .3))
    else:
        cv.fill(upper, top_c)
        cv.fill(pants, legs_c)
    cv.fill(upper & edge_left(upper), top_s)
    cv.fill(upper & edge_bottom(upper) & ~edge_left(upper), shade(top_c, .15))

    top = sp.get('top', 'shirt')
    top2 = col(sp.get('top2', 'white'))
    o0 = loff(ty0)
    if top == 'cardigan':
        for y in range(ty0 + 1, ty1 - 1):
            mx = tx1 + loff(y)
            cv.px(mx, y, top2); cv.px(mx - 1, y, top2)
        cv.px(tx1 - 2 + loff(ty0 + 3), ty0 + 3, light(top_c, .5))
        cv.px(tx1 - 2 + loff(ty0 + 5), ty0 + 5, light(top_c, .5))
    if top == 'hoodie':
        cv.fill(mrect(M(FW, FH), tx0 + o0 - 1, ty0 - 1, tx0 + o0 + 2, ty0 + 1), shade(top_c, .15))
        cv.px(tx1 - 1 + o0, ty0 + 1, top2); cv.px(tx1 - 1 + loff(ty0 + 2), ty0 + 2, top2)
        py = ty1 - 4
        cv.fill(mrect(M(FW, FH), tx0 + 3 + loff(py), py, tx1 + loff(py), py + 1), shade(top_c, .18))
    if top == 'jacket':
        for y in range(ty0 + 1, ty1 - 1):
            cv.px(tx1 + loff(y), y, top2)
        cv.px(tx1 - 1 + loff(ty0 + 1), ty0 + 1, top2)
    if top == 'stripes':
        for y in range(ty0 + 1, ty1 - 1, 2):
            cv.fill(mrect(M(FW, FH), tx0 + loff(y), y, tx1 + loff(y), y) & upper, top2)
    if top == 'tshirt_print':
        cv.px(tx1 - 2 + loff(ty0 + 3), ty0 + 3, top2); cv.px(tx1 - 3 + loff(ty0 + 3), ty0 + 3, top2)
        cv.px(tx1 - 2 + loff(ty0 + 4), ty0 + 4, top2)
    if 'tie' in acc:
        tc = col(sp.get('tie_c', 'red'))
        cv.px(tx1 - 1 + o0, ty0, P['white']); cv.px(tx1 - 2 + o0, ty0, P['white'])
        for i, y in enumerate(range(ty0 + 1, ty0 + 6)):
            cv.px(tx1 - 1 + loff(y), y, tc if i else shade(tc, .2))
        cv.px(tx1 - 1 + loff(ty0 + 6), ty0 + 6, shade(tc, .3))
    if 'apron' in acc:
        ac = col(sp.get('apron_c', 'white'))
        am = M(FW, FH)
        for y in range(ty0 + 2, ty1 + (2 if not sit else 0)):
            mrect(am, tx0 + 3 + loff(y), y, tx1 + loff(y) + (1 if y > ty1 - 2 and not sit else 0), y)
        cv.fill(am, ac); cv.fill(am & edge_left(am), shade(ac, .2))
        cv.px(tx1 - 1 + loff(ty0 + 1), ty0 + 1, ac); cv.px(tx1 - 1 + o0, ty0, ac)
    if 'belt' in acc:
        cv.fill(mrect(M(FW, FH), tx0 + loff(ty1 - 2), ty1 - 2, tx1 + loff(ty1 - 2), ty1 - 2) & tm, P['brown_d'])

    # near leg
    leg(nearlegs, legs_c, legs_s, shoe_c)

    # --- head
    hm = mrows(M(FW, FH), X, Y, HEAD_ROWS)
    cv.outline_mask(hm, OUT)
    cv.fill(hm, skin)
    cv.fill(hm & edge_bottom(hm), skin_s)
    # ear
    # hair
    if sp.get('hat') not in ('toque_only',):
        cv.fill(hairm, hair_c)
        hl = hairm & ~dil(~hairm) if False else None
        # hair highlight along the top
        top_e = hairm.copy(); top_e[1:, :] &= ~hairm[:-1, :]
        hlm = M(FW, FH)
        mrect(hlm, X + 5, Y - 2, X + 9, Y + 1)
        cv.fill(top_e & hlm, light(hair_c, .35))
        cv.fill(hairm & edge_left(hairm), shade(hair_c, .3))
    if sp.get('hair') not in ('long', 'bob', 'afro', 'curly'):
        cv.px(X + 3, Y + 7, skin); cv.px(X + 3, Y + 8, skin_s); cv.px(X + 4, Y + 7, skin_s)
    if 'earrings' in acc:
        cv.px(X + 3, Y + 9, P['yellow']); cv.px(X + 3, Y + 10, P['yellow'])

    # --- face
    face = pose['face']
    if sp.get('tired') and face in ('normal', 'happy'):
        face = 'tired'
    if sp.get('ashamed') and face == 'normal':
        face = 'ashamed'
    eye = OUT
    big = thought_style or sp.get('big_eyes', False)
    exs = [5, 9]
    if face == 'tired':   # cansado de correr e ansioso: sobrancelhas aflitas, pupilas pequenas, boca a ofegar
        for ex in exs:
            if big:
                cv.fill(mrect(M(FW, FH), X + ex - 1, Y + 6, X + ex + 1, Y + 8), P['white'])
                cv.fill(mrect(M(FW, FH), X + ex, Y + 7, X + ex, Y + 8), eye)
            else:
                cv.fill(mrect(M(FW, FH), X + ex, Y + 7, X + ex + 1, Y + 8), eye)
            cv.px(X + ex, Y + 9, skin_s); cv.px(X + ex + 1, Y + 9, skin_s)   # olheiras
        cv.fill(mline(M(FW, FH), [(X + 4, Y + 5), (X + 6, Y + 4)]), OUT)
        cv.fill(mline(M(FW, FH), [(X + 8, Y + 4), (X + 10, Y + 5)]), OUT)
        # boca aberta a ofegar, estreita em cima e com os cantos para baixo
        cv.px(X + 8, Y + 10, OUT); cv.px(X + 9, Y + 10, OUT)
        cv.px(X + 7, Y + 11, OUT); cv.px(X + 8, Y + 11, P['red']); cv.px(X + 9, Y + 11, P['red']); cv.px(X + 10, Y + 11, OUT)
    elif face in ('surprised',):
        for ex in exs:
            mm = mrect(M(FW, FH), X + ex, Y + 5, X + ex + 1, Y + 8)
            cv.fill(mm, P['white']); cv.px(X + ex + 1, Y + 6, eye); cv.px(X + ex + 1, Y + 7, eye)
        cv.fill(mrect(M(FW, FH), X + 8, Y + 10, X + 9, Y + 11), OUT)
    elif face in ('look_back', 'look_fwd'):
        for ex in exs:
            cv.fill(mrect(M(FW, FH), X + ex - 1, Y + 6, X + ex + 1, Y + 8), P['white'])
            px0 = X + ex - 1 if face == 'look_back' else X + ex
            cv.fill(mrect(M(FW, FH), px0, Y + 7, px0 + 1, Y + 8), eye)
        cv.px(X + 8, Y + 10, shade(skin, .6)); cv.px(X + 9, Y + 10, shade(skin, .6))
    elif face == 'ashamed':   # com vergonha: olhos em baixo a fugir para trás, sobrancelhas aflitas, boca aos ziguezagues
        for ex in exs:
            if big:
                cv.fill(mrect(M(FW, FH), X + ex - 1, Y + 6, X + ex + 1, Y + 8), P['white'])
                cv.fill(mrect(M(FW, FH), X + ex - 1, Y + 7, X + ex, Y + 8), eye)
            else:
                cv.fill(mrect(M(FW, FH), X + ex - 1, Y + 7, X + ex + 1, Y + 8), P['white'])
                cv.fill(mrect(M(FW, FH), X + ex - 1, Y + 8, X + ex, Y + 8), eye)
        cv.fill(mline(M(FW, FH), [(X + 4, Y + 5), (X + 6, Y + 4)]), OUT)
        cv.fill(mline(M(FW, FH), [(X + 8, Y + 4), (X + 10, Y + 5)]), OUT)
        cv.px(X + 7, Y + 11, OUT); cv.px(X + 8, Y + 10, OUT); cv.px(X + 9, Y + 11, OUT); cv.px(X + 10, Y + 10, OUT)
    elif face == 'angry':   # zangado: sobrancelhas em V, olhos apertados a olhar em frente, boca para baixo
        for ex in exs:
            cv.fill(mrect(M(FW, FH), X + ex - 1, Y + 7, X + ex + 1, Y + 8), P['white'])
            cv.fill(mrect(M(FW, FH), X + ex, Y + 7, X + ex + 1, Y + 8), eye)
        cv.fill(mline(M(FW, FH), [(X + 4, Y + 4), (X + 6, Y + 6)]), OUT)
        cv.fill(mline(M(FW, FH), [(X + 8, Y + 6), (X + 10, Y + 4)]), OUT)
        cv.px(X + 7, Y + 11, OUT); cv.px(X + 8, Y + 10, OUT); cv.px(X + 9, Y + 10, OUT); cv.px(X + 10, Y + 11, OUT)
        cv.px(X + 4, Y + 9, mix(skin, P['red'], .45)); cv.px(X + 11, Y + 9, mix(skin, P['red'], .45))
    elif face == 'judge':   # a julgar: pálpebras pesadas, pupilas em baixo (de cima a baixo), uma sobrancelha no ar, meio sorriso
        for ex in exs:
            cv.fill(mrect(M(FW, FH), X + ex - 1, Y + 7, X + ex + 1, Y + 8), P['white'])
            cv.fill(mrect(M(FW, FH), X + ex, Y + 8, X + ex + 1, Y + 8), eye)
            cv.fill(mrect(M(FW, FH), X + ex - 1, Y + 6, X + ex + 1, Y + 6), OUT)
        cv.fill(mrect(M(FW, FH), X + 4, Y + 5, X + 6, Y + 5), OUT)
        cv.fill(mline(M(FW, FH), [(X + 8, Y + 4), (X + 9, Y + 3), (X + 10, Y + 3), (X + 11, Y + 4)]), OUT)
        cv.px(X + 7, Y + 10, OUT); cv.px(X + 8, Y + 10, OUT); cv.px(X + 9, Y + 10, OUT); cv.px(X + 10, Y + 9, OUT)
    elif face == 'happy':
        for ex in exs:
            cv.px(X + ex, Y + 7, eye); cv.px(X + ex + 1, Y + 6, eye); cv.px(X + ex + 2 if ex == 5 else X + ex + 1, Y + 7, eye) if False else cv.px(X + ex + 1, Y + 7, eye)
            cv.px(X + ex, Y + 6, eye)
            cv.px(X + ex, Y + 8, skin); cv.px(X + ex + 1, Y + 8, skin)
        cv.px(X + 7, Y + 10, OUT); cv.px(X + 8, Y + 10, P['red_d']); cv.px(X + 9, Y + 10, OUT)
        cv.px(X + 8, Y + 11, OUT)
    else:
        for ex in exs:
            if big:
                cv.fill(mrect(M(FW, FH), X + ex - 1, Y + 5, X + ex + 1, Y + 8), P['white'])
                cv.fill(mrect(M(FW, FH), X + ex, Y + 6, X + ex + 1, Y + 8), eye)
                cv.px(X + ex + 1, Y + 6, P['white'])
                cv.px(X + ex - 1, Y + 4, OUT); cv.px(X + ex, Y + 4, OUT)
            else:
                cv.fill(mrect(M(FW, FH), X + ex, Y + 6, X + ex + 1, Y + 8), eye)
                cv.px(X + ex + 1, Y + 6, P['white'])
        if face == 'blush':
            cv.px(X + 7, Y + 10, OUT); cv.px(X + 8, Y + 11, OUT); cv.px(X + 9, Y + 10, OUT); cv.px(X + 10, Y + 11, OUT)
        elif big:
            cv.px(X + 7, Y + 10, OUT); cv.px(X + 8, Y + 11, OUT); cv.px(X + 9, Y + 11, OUT); cv.px(X + 10, Y + 10, OUT)
        else:
            cv.px(X + 8, Y + 10, shade(skin, .6)); cv.px(X + 9, Y + 10, shade(skin, .6))
        if sp.get('age') == 'old':
            cv.px(X + 4, Y + 9, skin_s); cv.px(X + 10, Y + 9 + 0, skin_s) if False else None
    if face == 'ashamed':   # bochechas bem vermelhas
        for bx, by in [(3, 9), (4, 9), (3, 10), (4, 10), (10, 9), (11, 9), (11, 10)]:
            cv.px(X + bx, Y + by, P['blush'])
        cv.px(X + 10, Y + 10, light(P['blush'], .3))
    elif face == 'blush':
        for bx in (3, 4, 10, 11):
            cv.px(X + bx, Y + 9, P['blush'])
        cv.px(X + 4, Y + 10, P['blush']); cv.px(X + 11, Y + 10, P['blush']) if False else None
        cv.px(X + 10, Y + 10, light(P['blush'], .3))
    elif sp.get('rosy') or big or face == 'tired':
        cv.px(X + 4, Y + 9, mix(skin, P['blush'], .5)); cv.px(X + 11, Y + 9, mix(skin, P['blush'], .5))

    if 'beard' in acc:
        bm = mrows(M(FW, FH), X + 2, Y + 8, [(1, 9), (0, 9), (0, 8), (1, 7), (3, 6)])
        bm &= hm | dil(hm)
        cv.fill(bm, hair_c)
        cv.fill(mrect(M(FW, FH), X + 7, Y + 10, X + 9, Y + 10), shade(hair_c, .5))
    if 'mustache' in acc:
        cv.fill(mrect(M(FW, FH), X + 7, Y + 9, X + 11, Y + 9), hair_c)
        cv.px(X + 6, Y + 10, hair_c)
    if 'mustache_big' in acc:   # bigode de boss: mais largo, tapa a boca
        cv.fill(mrect(M(FW, FH), X + 5, Y + 9, X + 11, Y + 9), hair_c)
        cv.fill(mrect(M(FW, FH), X + 6, Y + 10, X + 10, Y + 10), hair_c)
    if 'brows' in acc:          # sobrancelhas zangadas (boss): descem para o nariz
        cv.fill(mline(M(FW, FH), [(X + 4, Y + 4), (X + 6, Y + 5)]), OUT)
        cv.fill(mline(M(FW, FH), [(X + 8, Y + 5), (X + 10, Y + 4)]), OUT)
    if 'glasses' in acc:
        gc = col(sp.get('glasses_c', 'ink'))
        gm = mrect(M(FW, FH), X + 4, Y + 5, X + 11, Y + 5)
        mrect(gm, X + 4, Y + 9, X + 6, Y + 9); mrect(gm, X + 8, Y + 9, X + 11, Y + 9)
        mrect(gm, X + 4, Y + 6, X + 4, Y + 8); mrect(gm, X + 7, Y + 6, X + 7, Y + 8)
        mrect(gm, X + 11, Y + 6, X + 11, Y + 8)
        cv.fill(gm, gc)
        cv.px(X + 3, Y + 6, gc)
    if 'freckles' in acc:
        cv.px(X + 4, Y + 9, shade(skin, .3)); cv.px(X + 11, Y + 9, shade(skin, .3))
    # --- acessórios de doente (sala de espera)
    if 'mask' in acc:           # máscara cirúrgica azul-clara com elástico até à orelha
        mc = mix(P['cyan'], P['white'], .45)
        mm = mrect(M(FW, FH), X + 5, Y + 9, X + 11, Y + 11)
        cv.fill(mm, mc); cv.fill(mm & edge_bottom(mm), shade(mc, .2))
        cv.fill(mrect(M(FW, FH), X + 6, Y + 10, X + 10, Y + 10), shade(mc, .12))
        cv.px(X + 4, Y + 9, P['white']); cv.px(X + 3, Y + 8, P['white'])
    if 'eyepatch' in acc:       # pala no olho da frente
        cv.fill(mrect(M(FW, FH), X + 8, Y + 6, X + 10, Y + 8), OUT)
        cv.fill(mline(M(FW, FH), [(X + 3, Y + 4), (X + 8, Y + 6)]), OUT)
    if 'plaster' in acc:        # penso na cara
        cv.fill(mrect(M(FW, FH), X + 9, Y + 9, X + 11, Y + 9), P['cream']); cv.px(X + 10, Y + 9, light(P['pink'], .3))
    if 'thermometer' in acc:    # termómetro na boca
        cv.fill(mline(M(FW, FH), [(X + 9, Y + 10), (X + 13, Y + 11)]), P['white'])
        cv.px(X + 14, Y + 11, P['red'])
    if 'bandage' in acc:        # ligadura à volta da cabeça
        bm = mrect(M(FW, FH), X, Y + 1, X + 11, Y + 2) & (hairm | hm)
        cv.fill(bm, P['white']); cv.fill(bm & edge_bottom(bm), P['gray_l'])
        cv.px(X + 8, Y + 1, P['red']); cv.px(X + 9, Y + 1, mix(P['red'], P['white'], .4))

    # --- hats
    hat = sp.get('hat')
    if hat == 'cap':
        hc = col(sp.get('hat_c', 'red'))
        cm = mrows(M(FW, FH), X, Y - 2, [(3, 8), (1, 10), (0, 11), (0, 11)])
        cv.outline_mask(cm, OUT); cv.fill(cm, hc); cv.fill(cm & edge_left(cm), shade(hc, .3))
        bm = mrect(M(FW, FH), X + 9, Y + 2, X + 14, Y + 2)
        cv.fill(bm, shade(hc, .2)); cv.px(X + 5, Y - 1, light(hc, .4))
    if hat == 'beanie':
        hc = col(sp.get('hat_c', 'teal'))
        cm = mrows(M(FW, FH), X, Y - 3, [(4, 7), (2, 9), (1, 10), (0, 11), (0, 11), (-1, 12)])
        cv.outline_mask(cm, OUT); cv.fill(cm, hc)
        cv.fill(mrect(M(FW, FH), X - 1, Y + 1, X + 12, Y + 2) & cm, shade(hc, .25))
        cv.fill(mellipse(M(FW, FH), X + 5.5, Y - 4, 1.6, 1.4), light(hc, .5))
        for i in range(0, 12, 2):
            cv.px(X + i, Y + 1, shade(hc, .4))
    if hat == 'toque':
        tm_ = mrows(M(FW, FH), X, Y - 4, [(2, 9), (0, 11), (0, 11), (1, 10), (2, 10), (1, 10), (0, 11)])
        cv.outline_mask(tm_, OUT, inside_only=False) if False else None
        cv.fill(tm_, P['white'])
        cv.fill(tm_ & edge_left(tm_), P['gray_l'])
        cv.fill(mrect(M(FW, FH), X, Y + 1, X + 11, Y + 2) & tm_, P['gray_l'])
        cv.px(X + 4, Y - 3, P['gray_l']); cv.px(X + 7, Y - 2, P['gray_l'])
    if hat == 'headband':
        hc = col(sp.get('hat_c', 'pink'))
        cv.fill(mrect(M(FW, FH), X + 1, Y + 1, X + 10, Y + 1) & hairm, hc)

    # --- accessories on body
    if 'scarf' in acc:
        scc = col(sp.get('scarf_c', 'red'))
        sm = M(FW, FH)
        for y in (ty0, ty0 + 1):
            mrect(sm, tx0 + loff(y), y, tx1 + loff(y) + 1, y)
        mrect(sm, tx1 + loff(ty0 + 2), ty0 + 2, tx1 + loff(ty0 + 2), ty0 + 4)
        cv.fill(sm, scc); cv.fill(sm & edge_bottom(sm), shade(scc, .3))
    if 'necklace' in acc:
        for i, x in enumerate(range(tx0 + 3, tx1 + 1)):
            cv.px(x + o0, ty0 + (1 if 0 < i < 3 else 0) + 0, P['white'])
    if 'bag' in acc:
        bc = col(sp.get('bag_c', 'brown'))
        mline_m = mline(M(FW, FH), [(tx1 + o0 - 1, ty0), (tx0 + loff(ty1 - 3), ty1 - 3)], 1)
        cv.fill(mline_m & cv.opaque(), shade(bc, .3))
        bm = mrect(M(FW, FH), tx0 - 3 + loff(ty1 - 3), ty1 - 3, tx0 + loff(ty1 - 3), ty1)
        cv.outline_mask(bm, OUT); cv.fill(bm, bc); cv.fill(bm & edge_bottom(bm), shade(bc, .3))

    # --- near arm (on top)
    ns, nh = arm(pose['nearm'], True)
    arm_m = ns | nh
    cv.outline_mask(arm_m, mix(shade(top_c, .3), OUT, .55))
    cv.fill(ns, top_c); cv.fill(ns & edge_left(ns), top_s)
    cv.fill(nh, skin)
    if 'watch' in acc:
        cv.fill(edge_bottom(ns) & ns & ~edge_left(ns), P['yellow'])
    if 'sling' in acc:          # braço ao peito: faixa branca do ombro à cintura
        sl = mline(M(FW, FH), [(tx0 + loff(ty0), ty0), (tx1 + loff(ty1 - 2), ty1 - 2)], 2)
        sl &= cv.opaque()
        cv.fill(sl, P['white']); cv.fill(sl & edge_bottom(sl), P['gray_l'])

    # silhouette outline
    cv.outline(OUT)

    # sweat drop (after outline so it sits on top)
    if face in ('blush', 'ashamed') or sp.get('tired'):
        sx, sy = X + 12, Y + 1
        for (a, b, c) in [(0, 0, OUT), (0, 1, P['cyan']), (-1, 2, P['cyan']), (0, 2, P['white']),
                          (1, 2, P['cyan']), (0, 3, P['cyan']), (-1, 1, OUT), (1, 1, OUT),
                          (-2, 2, OUT), (2, 2, OUT), (-1, 3, OUT), (1, 3, OUT), (0, 4, OUT)]:
            cv.px(sx + a, sy + b, c)
    return cv


def slide_frame(sit):
    """Frame 12 (Parque): a pose sentada, deitada para trás ~25 graus e encostada ao chão = slide."""
    import numpy as np
    from PIL import Image
    img = Image.fromarray(sit.a, 'RGBA').rotate(25, resample=Image.NEAREST, center=(12, 26))
    a = np.array(img)
    rows = np.where(a[..., 3] > 0)[0]
    shift = (FH - 2) - rows.max() if len(rows) else 0   # pés/rabo assentes no chão (linha 30)
    out = Cv(FW, FH)
    if shift >= 0:
        out.a[shift:] = a[:FH - shift]
    else:
        out.a[:FH + shift] = a[-shift:]
    return out


def muddy(cv, seed=11, low=False):
    """Salpicos de lama nos píxeis opacos: muitos da cintura para baixo, alguns na cara e no tronco.
    low=True (pensamento): só em baixo, pernas e sapatos quase tapados."""
    rnd = random.Random(seed)
    a = cv.a
    for y in range(a.shape[0]):
        for x in range(a.shape[1]):
            if a[y, x, 3] == 0 or tuple(a[y, x, :3]) == OUT:
                continue
            fy = y % FH
            if low:
                chance = .9 if fy >= 23 else .3 if fy >= 20 else 0
            else:
                chance = .55 if fy / FH > .55 else .18
            if rnd.random() < chance:
                c = P['brown'] if rnd.random() < .6 else P['brown_d']
                a[y, x, :3] = c
    return cv


def render(sp, mode=None, amt=1.0, look=False, slide=False, mud=False, react=False):
    poses = make_poses(sp, look)
    frames = [draw_character(sp, p) for p in poses]
    if react:   # sala de espera, no pensamento: 13 zangado, 14 a julgar (o 12 fica para o slide dos heróis)
        while len(frames) < 13:
            frames.append(frames[8])
        sit = poses[8]
        frames.append(draw_character(sp, dict(sit, face='angry')))
        frames.append(draw_character(sp, dict(sit, face='judge')))
    if slide:
        while len(frames) < 12:      # 10-11 repetem o sentado, para o slide ficar no índice 12
            frames.append(frames[8])
        frames.append(slide_frame(frames[8]))
    s = strip(frames)
    if mud:
        muddy(s, low=mud == 'low')
    if mode:
        s.a = map_rgba(s.a, mode, amt)
    return s
