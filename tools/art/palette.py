"""Shared ~32 colour palette for Not My Body.

Everything is drawn with these base colours (plus mixes between them for
shading). Real-world art is passed through `real()`/`map_image(..., 'real')`
(desaturated, darker, slightly cool); thought-world art through `thought()`
(more saturated, brighter).
"""
import numpy as np

OUT = (42, 30, 46)          # outline: dark purple-brown, never pure black

P = {
    'out': OUT,
    'ink': (68, 50, 74),
    'gray_d': (96, 88, 108),
    'gray': (146, 140, 156),
    'gray_l': (200, 196, 208),
    'white': (246, 242, 234),
    'cream': (252, 232, 194),
    'skin1': (255, 220, 190),
    'skin2': (240, 186, 142),
    'skin3': (204, 140, 96),
    'skin4': (146, 94, 62),
    'skin5': (98, 62, 46),
    'red': (226, 60, 72),
    'red_d': (152, 38, 60),
    'pink': (255, 132, 174),
    'blush': (255, 96, 112),
    'orange': (255, 150, 52),
    'yellow': (255, 214, 64),
    'yellow_l': (255, 242, 156),
    'lime': (168, 230, 72),
    'green': (86, 190, 84),
    'green_d': (40, 116, 72),
    'teal': (36, 146, 148),
    'cyan': (80, 214, 232),
    'blue': (66, 122, 222),
    'blue_d': (46, 64, 136),
    'navy': (34, 38, 76),
    'purple': (132, 74, 184),
    'lilac': (192, 146, 232),
    'brown_l': (200, 144, 86),
    'brown': (142, 88, 50),
    'brown_d': (86, 54, 40),
}

SHADOW = (58, 40, 90)       # shadows are hue-shifted towards cool purple
LIGHT = (255, 250, 226)     # highlights towards warm cream


def mix(a, b, t):
    return tuple(int(round(a[i] + (b[i] - a[i]) * t)) for i in range(3))


def shade(c, t=0.32):
    return mix(c, SHADOW, t)


def light(c, t=0.35):
    return mix(c, LIGHT, t)


def _lum(a):
    return a[..., 0] * 0.299 + a[..., 1] * 0.587 + a[..., 2] * 0.114


def map_array(rgb, mode, amt=1.0):
    """rgb float array (...,3) -> mapped float array."""
    lum = _lum(rgb)[..., None]
    if mode == 'real':
        d = 0.55 * amt
        out = lum + (rgb - lum) * (1 - d)
        out = out * (1 - 0.14 * amt) + np.array([10, 14, 26]) * amt * 0.6
    elif mode == 'thought':
        out = lum + (rgb - lum) * (1 + 0.45 * amt)
        out = out * (1 + 0.06 * amt) + 6 * amt
    else:
        out = rgb
    return np.clip(out, 0, 255)


def real(c, amt=1.0):
    return tuple(int(v) for v in map_array(np.array(c, float), 'real', amt))


def thought(c, amt=1.0):
    return tuple(int(v) for v in map_array(np.array(c, float), 'thought', amt))


def map_rgba(arr, mode, amt=1.0, keep_outline=True):
    """Map an RGBA uint8 array in place-ish (returns new array)."""
    a = arr.copy()
    rgb = a[..., :3].astype(float)
    m = map_array(rgb, mode, amt)
    if keep_outline:
        isout = np.all(a[..., :3] == np.array(OUT), axis=-1)
        m[isout] = np.array(OUT)
    a[..., :3] = np.round(m).astype(np.uint8)
    return a
