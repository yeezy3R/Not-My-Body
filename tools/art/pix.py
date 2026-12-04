"""Tiny pixel helpers: boolean masks + an RGBA canvas."""
import numpy as np
from PIL import Image, ImageDraw
from palette import OUT


def M(w, h):
    return np.zeros((h, w), bool)


def mrect(m, x0, y0, x1, y1):
    h, w = m.shape
    x0, x1 = sorted((x0, x1)); y0, y1 = sorted((y0, y1))
    x0 = max(0, x0); y0 = max(0, y0); x1 = min(w - 1, x1); y1 = min(h - 1, y1)
    if x0 <= x1 and y0 <= y1:
        m[y0:y1 + 1, x0:x1 + 1] = True
    return m


def mpx(m, x, y):
    h, w = m.shape
    if 0 <= x < w and 0 <= y < h:
        m[y, x] = True
    return m


def mline(m, pts, w=1):
    for (x0, y0), (x1, y1) in zip(pts, pts[1:]):
        n = int(round(max(abs(x1 - x0), abs(y1 - y0), 1)))
        for i in range(n + 1):
            x = int(round(x0 + (x1 - x0) * i / n)); y = int(round(y0 + (y1 - y0) * i / n))
            mrect(m, x, y, x + w - 1, y + w - 1)
    if len(pts) == 1:
        mrect(m, pts[0][0], pts[0][1], pts[0][0] + w - 1, pts[0][1] + w - 1)
    return m


def mellipse(m, cx, cy, rx, ry):
    h, w = m.shape
    yy, xx = np.mgrid[0:h, 0:w]
    m |= ((xx - cx) / max(rx, .01)) ** 2 + ((yy - cy) / max(ry, .01)) ** 2 <= 1.0
    return m


def mpoly(m, pts):
    h, w = m.shape
    im = Image.new('L', (w, h), 0)
    ImageDraw.Draw(im).polygon([tuple(p) for p in pts], fill=255)
    m |= np.array(im) > 0
    return m


def mrows(m, x0, y0, spans):
    """spans: list of (a,b) per row starting at y0, relative to x0."""
    for i, s in enumerate(spans):
        if s:
            mrect(m, x0 + s[0], y0 + i, x0 + s[1], y0 + i)
    return m


def dil(m, diag=False):
    d = m.copy()
    d[1:, :] |= m[:-1, :]; d[:-1, :] |= m[1:, :]
    d[:, 1:] |= m[:, :-1]; d[:, :-1] |= m[:, 1:]
    if diag:
        d[1:, 1:] |= m[:-1, :-1]; d[:-1, :-1] |= m[1:, 1:]
        d[1:, :-1] |= m[:-1, 1:]; d[:-1, 1:] |= m[1:, :-1]
    return d


def edge_left(m):
    e = m.copy(); e[:, 1:] &= ~m[:, :-1]; return e


def edge_right(m):
    e = m.copy(); e[:, :-1] &= ~m[:, 1:]; return e


def edge_bottom(m):
    e = m.copy(); e[:-1, :] &= ~m[1:, :]; return e


def edge_top(m):
    e = m.copy(); e[1:, :] &= ~m[:-1, :]; return e


class Cv:
    def __init__(self, w, h, bg=None):
        self.w, self.h = w, h
        self.a = np.zeros((h, w, 4), np.uint8)
        if bg is not None:
            self.a[...] = (*bg, 255)

    def M(self):
        return M(self.w, self.h)

    def fill(self, m, c, alpha=255):
        self.a[m] = (*c[:3], alpha)

    def px(self, x, y, c, alpha=255):
        if 0 <= x < self.w and 0 <= y < self.h:
            self.a[y, x] = (*c[:3], alpha)

    def rect(self, x0, y0, x1, y1, c):
        self.fill(mrect(self.M(), x0, y0, x1, y1), c)

    def opaque(self):
        return self.a[..., 3] > 0

    def outline(self, c=OUT, diag=False):
        m = self.opaque()
        self.fill(dil(m, diag) & ~m, c)

    def outline_mask(self, m, c=OUT, inside_only=True, diag=False):
        """Outline a part where it overlaps already-drawn pixels (internal lines)."""
        e = dil(m, diag) & ~m
        if inside_only:
            e &= self.opaque()
        self.fill(e, c)

    def paste(self, other, x, y):
        """alpha-over another Cv/array at x,y (binary alpha)."""
        src = other.a if isinstance(other, Cv) else other
        h, w = src.shape[:2]
        for yy in range(h):
            ty = y + yy
            if not 0 <= ty < self.h:
                continue
            for xx in range(w):
                tx = x + xx
                if 0 <= tx < self.w and src[yy, xx, 3] > 0:
                    self.a[ty, tx] = src[yy, xx]

    def img(self):
        return Image.fromarray(self.a, 'RGBA')


def strip(frames):
    w = sum(f.w for f in frames); h = max(f.h for f in frames)
    out = Cv(w, h); x = 0
    for f in frames:
        out.a[:f.h, x:x + f.w] = f.a; x += f.w
    return out
