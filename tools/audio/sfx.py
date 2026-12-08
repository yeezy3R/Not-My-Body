"""Sound effects. Each function returns a float array at SR. Names ending in _loop are seamless loops."""
import numpy as np
from synth import SR, secs, tt, pulse, triangle, sine, noise, fft_filter, sweep_bandpass

RNG_SEED = 1234


def rng(k):
    return np.random.default_rng(RNG_SEED + k)


def place(buf, x, at):
    i = secs(at)
    buf[i:i + len(x)] += x[:len(buf) - i]
    return buf


def expd(n, tau):
    return np.exp(-tt(n) / tau)


def att(n, a):
    return np.clip(tt(n) / a, 0, 1)


def bell(f, dur, tau=0.35):
    n = secs(dur)
    y = sine(f, n) * expd(n, tau) + 0.5 * sine(2 * f, n) * expd(n, tau * 0.55)
    y += 0.25 * sine(3.01 * f, n) * expd(n, tau * 0.3) + 0.12 * sine(4.16 * f, n) * expd(n, tau * 0.17)
    return y * att(n, 0.002)


def thump(dur=0.15, f0=140, f1=50, tau=0.05, nlp=600, namt=0.4, seed=0):
    n = secs(dur); t = tt(n)
    f = f1 + (f0 - f1) * np.exp(-t / 0.025)
    y = sine(f) * np.exp(-t / tau) * att(n, 0.002)
    y += namt * fft_filter(noise(n, rng(seed)), lp=nlp) * np.exp(-t / (tau * 0.4))
    return y


# ------------------------------------------------------------------ effects
def jump():
    n = secs(0.2); t = tt(n)
    f = 280 * 3.2 ** np.minimum(t / 0.12, 1) * (1 + 0.04 * np.sin(2 * np.pi * 28 * t))
    return pulse(f, 0.25) * np.exp(-t / 0.08) * att(n, 0.003)


def land():
    return thump(0.16, 130, 50, 0.05, 600, 0.5, seed=1)


def trip():
    buf = np.zeros(secs(0.62))
    n = secs(0.34); t = tt(n)
    f = 720 * 0.3 ** (t / 0.34) * (1 + 0.09 * np.sin(2 * np.pi * 14 * t))
    place(buf, 0.55 * pulse(f, 0.5) * (1 - t / 0.34) ** 0.6 * att(n, 0.003), 0)
    place(buf, thump(0.26, 160, 42, 0.08, 500, 0.7, seed=2), 0.33)
    return buf


def hit():
    n = secs(0.38); t = tt(n)
    f = 170 + 520 * np.exp(-t / 0.008)
    y = sine(f) * np.exp(-t / 0.12) + 0.35 * sine(f * 2.71) * np.exp(-t / 0.04)
    y += 0.4 * noise(n, rng(3)) * np.exp(-t / 0.003)
    return y * att(n, 0.001)


def shame_up():
    buf = np.zeros(secs(0.55))
    for at, d, f0, f1 in ((0.0, 0.13, 494, 440), (0.16, 0.36, 415, 300)):
        n = secs(d); t = tt(n)
        f = f0 * (f1 / f0) ** (t / d) * (1 + 0.025 * np.sin(2 * np.pi * 7 * t) * (t / d))
        duty = 0.5 - 0.37 * t / d
        env = att(n, 0.01) * np.clip((d - t) / 0.04, 0, 1)
        place(buf, pulse(f, duty) * env * 0.7, at)
    return buf


def shame_down():
    buf = np.zeros(secs(0.6))
    for at, f in ((0.0, 1046.5), (0.06, 1318.5), (0.12, 1568.0)):
        n = secs(0.45); t = tt(n)
        y = 0.5 * pulse(f, 0.125, n) * np.exp(-t / 0.09) + 0.6 * sine(f * 2, n) * np.exp(-t / 0.16)
        place(buf, y * att(n, 0.002), at)
    return buf


def click():
    n = secs(0.03); t = tt(n)
    return 0.6 * pulse(1800, 0.5, n) * np.exp(-t / 0.006) + noise(n, rng(4)) * np.exp(-t / 0.0015)


def hover():
    n = secs(0.025); t = tt(n)
    return sine(1300, n) * np.exp(-t / 0.006) * att(n, 0.001)


def bubble_pop():
    buf = np.zeros(secs(0.2))
    for at, f0, d, a in ((0.0, 260, 0.07, 1.0), (0.05, 520, 0.04, 0.45), (0.09, 700, 0.035, 0.3)):
        n = secs(d); t = tt(n)
        f = f0 * 4.5 ** np.minimum(t / d, 1)
        place(buf, a * sine(f) * att(n, 0.002) * np.clip((d - t) / 0.01, 0, 1), at)
    n = secs(0.01)
    place(buf, 0.5 * noise(n, rng(5)) * expd(n, 0.0015), 0.065)
    return buf


def _whoosh(seed, rising=True):
    d = 0.55
    n = secs(d); t = tt(n)
    u = t / d if rising else 1 - t / d
    fc = 300 * 18 ** u
    y = sweep_bandpass(noise(n, rng(seed)), fc, 0.9)
    y /= np.max(np.abs(y))
    tone = 0.18 * pulse(150 * 8 ** u, 0.125)
    a = 0.18
    env = np.where(t < a, (t / a) ** 2, np.exp(-(t - a) / 0.13))
    return (y + tone) * env


def whoosh_split():
    return _whoosh(6, True)


def whoosh_merge():
    y = _whoosh(7, True)[::-1].copy()       # reversed swoosh: swells in, pitch falls
    n = secs(0.03)
    tk = 0.5 * sine(700, n) * expd(n, 0.008)
    y[-n:] += tk
    return y


def water_loop():
    n = SR; t = tt(n)
    r = rng(8)
    hiss = fft_filter(noise(n, r), lp=9000, hp=1500, circular=True)
    body = fft_filter(noise(n, r), lp=2200, hp=300, circular=True)
    am = 1 + 0.25 * np.sin(2 * np.pi * 7 * t) + 0.15 * np.sin(2 * np.pi * 13 * t + 1) + 0.1 * np.sin(2 * np.pi * 29 * t)
    imp = np.zeros(n)
    imp[r.integers(0, n, 90)] = r.uniform(-1, 1, 90)
    drops = fft_filter(imp, lp=6000, hp=2500, circular=True)
    y = (hiss / np.std(hiss) + 0.5 * body / np.std(body)) * am + 1.5 * drops / np.max(np.abs(drops))
    return y


def splat():
    buf = np.zeros(secs(0.42))
    n = secs(0.3); t = tt(n)
    place(buf, fft_filter(noise(n, rng(9)), lp=1500) * np.exp(-t / 0.06) * att(n, 0.001) * 2.5, 0)
    place(buf, 0.6 * sine(70 + 160 * np.exp(-t / 0.04)) * np.exp(-t / 0.08), 0)
    for at, f in ((0.08, 1500), (0.14, 2100), (0.21, 2600)):
        m = secs(0.04); u = tt(m)
        place(buf, 0.25 * sine(f * (1 + u / 0.04)) * np.exp(-u / 0.012), at)
    return buf


def wilt():
    d = 0.95
    n = secs(d); t = tt(n)
    f = 1100 * 0.22 ** ((t / d) ** 0.8) * (1 + 0.03 * np.minimum(t / 0.3, 1) * np.sin(2 * np.pi * 6 * t))
    y = sine(f) + 0.12 * sine(2 * f)
    y += 0.12 * fft_filter(noise(n, rng(10)), lp=3000)
    return y * att(n, 0.02) * (1 - t / d) ** 0.7


def crumb_spit():
    buf = np.zeros(secs(0.38))
    n = secs(0.03); t = tt(n)
    place(buf, fft_filter(noise(n, rng(11)), lp=2500, hp=300) * np.exp(-t / 0.006) * 3, 0)
    d = 0.24
    n = secs(d); t = tt(n)
    f = 620 * (380 / 620) ** (t / d)
    y = 0.5 * pulse(f, 0.25) + 0.3 * fft_filter(noise(n, rng(12)), lp=1800)
    place(buf, y * att(n, 0.01) * np.exp(-t / 0.1), 0.035)
    for at in (0.1, 0.14, 0.19):
        m = secs(0.01)
        place(buf, 0.35 * noise(m, rng(13)) * expd(m, 0.002), at)
    return buf


def roller_loop():
    n = SR; t = tt(n)
    ph = (t * 8) % 1                                 # 8 chugs per second
    chug = np.exp(-ph / 0.18) * np.minimum(ph / 0.03, 1)
    accent = 1 + 0.3 * np.cos(2 * np.pi * 4 * t)
    tone = fft_filter(pulse(55, 0.5, n), lp=400, circular=True) + 0.3 * triangle(110, n, quantize=False)
    rumble = fft_filter(noise(n, rng(14)), lp=300, circular=True)
    rumble /= np.std(rumble) * 3
    y = (0.6 * tone + 0.7 * rumble) * (0.35 + 0.65 * chug) * accent
    return fft_filter(y, lp=1200, circular=True)


def roller_flip():
    d = 0.5
    n = secs(d); t = tt(n)
    f = 190 * (1 + 0.35 * np.exp(-t / 0.15) * np.sin(2 * np.pi * 14 * t))
    boing = (sine(f) + 0.3 * triangle(f, quantize=False)) * np.exp(-t / 0.16) * att(n, 0.002)
    y = boing[::-1].copy()
    y[-secs(0.006):] *= np.linspace(1, 0, secs(0.006))
    return y


def seat():
    buf = np.zeros(secs(0.7))
    n = secs(0.2); t = tt(n)
    flump = fft_filter(noise(n, rng(15)), lp=500) * np.exp(-t / 0.05) * att(n, 0.005) * 3
    flump += 0.7 * sine(45 + 45 * np.exp(-t / 0.04)) * np.exp(-t / 0.07) * att(n, 0.003)
    place(buf, flump, 0)
    place(buf, 0.35 * bell(1568, 0.48, 0.15), 0.2)
    return buf


def stamp():
    n = secs(0.25); t = tt(n)
    y = sine(55 + 65 * np.exp(-t / 0.02)) * np.exp(-t / 0.06)
    y += 1.5 * fft_filter(noise(n, rng(16)), lp=1200) * np.exp(-t / 0.012)
    y += 0.4 * fft_filter(noise(n, rng(17)), hp=2000) * np.exp(-t / 0.004)
    y += 0.3 * sine(800, n) * np.exp(-t / 0.015)
    return y * att(n, 0.001)


def zzz():
    d = 1.4
    n = secs(d); t = tt(n)
    f = 95 + 15 * t / d
    buzz = sum(sine(k * f) / k for k in range(1, 7))
    buzz *= 1 + 0.5 * np.sin(2 * np.pi * 22 * t)
    breath = 0.5 * fft_filter(noise(n, rng(18)), lp=800) / 0.1
    y = (0.6 * buzz + 0.15 * breath) * np.sin(np.pi * np.minimum(t / 0.9, 1)) ** 1.2
    m = secs(0.45); u = tt(m)
    whistle = 0.25 * sine(900 + 400 * u / 0.45) * np.sin(np.pi * u / 0.45)
    return place(y, whistle, 0.92)


def wake():
    buf = np.zeros(secs(0.9))
    place(buf, bell(880, 0.6, 0.3), 0)
    place(buf, bell(880, 0.6, 0.3), 0.2)
    return buf


def faucet():
    buf = np.zeros(secs(0.48))
    r = rng(19)
    for at, f0, f1 in ((0.0, 1700, 2300), (0.22, 1900, 2600)):
        d = 0.2
        n = secs(d); t = tt(n)
        jit = np.interp(np.arange(n), np.linspace(0, n, 12), r.uniform(-150, 150, 12))
        f = f0 + (f1 - f0) * t / d + jit
        y = fft_filter(pulse(f, 0.3), lp=5000)
        y *= (0.6 + 0.4 * np.sin(2 * np.pi * 38 * t)) ** 2 * np.sin(np.pi * t / d)
        place(buf, y, at)
    return buf


def tick():
    n = secs(0.03); t = tt(n)
    y = 2 * fft_filter(noise(n, rng(20)), lp=6000, hp=2000) * np.exp(-t / 0.003)
    return y + 0.3 * sine(2400, n) * np.exp(-t / 0.008)


def gong():
    d = 2.6
    n = secs(d); t = tt(n)
    base = 98.0
    y = np.zeros(n)
    for k, ratio in enumerate((1, 1.52, 2.03, 2.47, 2.98, 3.61, 4.33, 5.12)):
        amp = 1 / (k + 1) ** 0.7
        tau = 1.3 / (1 + 0.35 * k)
        bloom = 1 if k < 2 else (0.5 + 0.5 * np.minimum(t / 0.15, 1))
        f = base * ratio
        y += amp * (sine(f, n) + sine(f + 0.6, n)) * 0.5 * np.exp(-t / tau) * bloom
    y += 0.4 * fft_filter(noise(n, rng(21)), lp=3000) * np.exp(-t / 0.01)
    y += 0.5 * sine(60, n) * np.exp(-t / 0.05)
    return y * att(n, 0.002)


def pause():
    buf = np.zeros(secs(0.16))
    for at, f, d in ((0.0, 880, 0.06), (0.065, 1320, 0.09)):
        n = secs(d); t = tt(n)
        place(buf, 0.5 * pulse(f, 0.125, n) * np.exp(-t / 0.03) * att(n, 0.002), at)
    return buf


# ------------------------------------------------------------------ cabeleireiro (boss)
def damage():
    """'Ai' seco quando o corpo fica vermelho: tom a descer curto, com mordida de ruído no início."""
    n = secs(0.17); t = tt(n)
    f = 520 * (240 / 520) ** np.minimum(t / 0.12, 1)
    y = 0.5 * pulse(f, 0.3) * np.exp(-t / 0.06)
    y += 0.5 * fft_filter(noise(n, rng(30)), lp=2500) * np.exp(-t / 0.01)
    return y * att(n, 0.002)


def snip():
    """Tesoura a fechar: clique de ruído agudo com um tinido metálico muito curto (toca em rajada)."""
    n = secs(0.09); t = tt(n)
    y = 1.5 * fft_filter(noise(n, rng(31)), lp=11000, hp=3000) * np.exp(-t / 0.012)
    y += 0.25 * sine(3100, n) * np.exp(-t / 0.02) + 0.1 * sine(4700, n) * np.exp(-t / 0.01)
    return y * att(n, 0.0005)


def word_throw():
    """Palavra a voar: blip agudo a subir com um sopro curto de ar."""
    n = secs(0.16); t = tt(n)
    f = 900 * (2600 / 900) ** np.minimum(t / 0.1, 1)
    y = 0.5 * pulse(f, 0.25) * np.exp(-t / 0.05)
    y += 0.25 * fft_filter(noise(n, rng(32)), hp=2000) * np.exp(-t / 0.04)
    return y * att(n, 0.002)


def word_hit():
    """Palavra que acerta no boss: 'pof' com corpo grave e um estalo por cima."""
    y = thump(0.22, 220, 60, 0.07, 1200, 0.6, seed=33)
    n = secs(0.05); t = tt(n)
    return place(y, 0.4 * sine(1400, n) * np.exp(-t / 0.012), 0)


def word_block():
    """Duas palavras que chocam e se anulam: dois tons quase iguais que batem entre si e cortam."""
    d = 0.3
    n = secs(d); t = tt(n)
    env = np.exp(-t / 0.09) * np.clip((d - t) / 0.02, 0, 1)
    y = 0.35 * (sine(1046, n) + sine(1108, n)) * env
    y += 0.4 * fft_filter(noise(n, rng(34)), lp=4000, hp=800) * np.exp(-t / 0.02)
    return y * att(n, 0.001)


def cash():
    """Caixa registadora do reembolso: 'ka' mecânico e depois o 'ching' de dois sinos."""
    buf = np.zeros(secs(0.9))
    n = secs(0.05); t = tt(n)
    place(buf, 2 * fft_filter(noise(n, rng(35)), hp=1500) * np.exp(-t / 0.004), 0)
    place(buf, 0.3 * sine(1900, n) * np.exp(-t / 0.012), 0)
    place(buf, 0.45 * bell(2093, 0.7, 0.3), 0.1)
    place(buf, 0.35 * bell(2637, 0.7, 0.28), 0.13)
    return buf



# ------------------------------------------------------------------ fase 4: parque
def slide():
    """Escorregar na terra: ruído filtrado a descer, 0.35 s."""
    d = 0.35
    n = secs(d); t = tt(n)
    y = fft_filter(noise(n, rng(40)), lp=2600, hp=400)
    y = y / np.std(y) * 0.35
    y += 0.25 * sine(500 * 0.45 ** (t / d))
    return y * att(n, 0.01) * (1 - t / d) ** 1.2


def splash_mud():
    """Pé dentro da lama: splat grave e húmido."""
    buf = np.zeros(secs(0.55))
    n = secs(0.4); t = tt(n)
    place(buf, fft_filter(noise(n, rng(41)), lp=900) * np.exp(-t / 0.09) * att(n, 0.002) * 3, 0)
    place(buf, 0.8 * sine(55 + 120 * np.exp(-t / 0.05)) * np.exp(-t / 0.12), 0)
    for at, f in ((0.1, 700), (0.17, 950), (0.26, 600)):
        m = secs(0.05); u = tt(m)
        place(buf, 0.3 * sine(f * (1 + 0.6 * u / 0.05)) * np.exp(-u / 0.015), at)
    return buf


def crowd_loop():
    """Multidão a correr: murmúrio + passos (8 por segundo), 1 s em loop."""
    n = SR; t = tt(n)
    r = rng(42)
    murmur = fft_filter(noise(n, r), lp=1400, hp=250, circular=True)
    murmur /= np.std(murmur)
    am = 1 + 0.3 * np.sin(2 * np.pi * 3 * t) + 0.2 * np.sin(2 * np.pi * 5 * t + 1)
    ph = (t * 8) % 1
    steps = np.exp(-ph / 0.05) * np.minimum(ph / 0.004, 1)
    thud = fft_filter(noise(n, r), lp=350, circular=True)
    thud /= np.std(thud)
    return 0.45 * murmur * am + 0.8 * thud * steps


def car_door():
    """Porta do carro: thump e clique."""
    buf = np.zeros(secs(0.4))
    place(buf, thump(0.25, 120, 40, 0.07, 700, 0.6, seed=43), 0)
    n = secs(0.03)
    place(buf, 0.4 * sine(1800, n) * expd(n, 0.006), 0.05)
    return buf


def sprint():
    """Arranque do sprint: whoosh curto a subir."""
    d = 0.25
    n = secs(d); t = tt(n)
    y = fft_filter(noise(n, rng(44)), lp=5000, hp=900)
    y = y / np.std(y) * 0.3 + 0.3 * pulse(300 * 2 ** (t / d), 0.25)
    return y * att(n, 0.02) * (1 - t / d)


def cough():
    """Tosse: estalo de garganta (ruído com formante a descer) + rouquidão grave, 0.4 s."""
    buf = np.zeros(secs(0.45))
    for at, amp, seed in ((0.0, 1.0, 50), (0.16, 0.6, 51)):
        n = secs(0.22); t = tt(n)
        y = fft_filter(noise(n, rng(seed)), lp=3200, hp=250)
        y = sweep_bandpass(y / np.std(y), 1100 * 0.55 ** (t / 0.22), 1.2)
        y = y / (np.std(y) + 1e-9) * 0.5 + 0.35 * pulse(140 * 0.8 ** (t / 0.22), 0.3)
        place(buf, amp * y * np.exp(-t / 0.07) * att(n, 0.004), at)
    return buf


def gulp():
    """Engolir a tosse: gole grave a subir e um 'glup' abafado."""
    buf = np.zeros(secs(0.3))
    n = secs(0.12); t = tt(n)
    place(buf, 0.7 * sine(180 * 2.2 ** (t / 0.12)) * np.exp(-t / 0.05) * att(n, 0.003), 0)
    place(buf, thump(0.15, 110, 55, 0.04, 400, 0.3, seed=52), 0.1)
    return buf


def tsk():
    """Alguém irritado: 'tsc' seco de língua."""
    n = secs(0.09); t = tt(n)
    y = fft_filter(noise(n, rng(53)), hp=3000)
    return y / np.std(y) * 0.4 * np.exp(-t / 0.02) * att(n, 0.001)


ALL = [jump, land, trip, hit, shame_up, shame_down, click, hover, bubble_pop, whoosh_split,
       whoosh_merge, water_loop, splat, wilt, crumb_spit, roller_loop, roller_flip, seat, stamp,
       zzz, wake, faucet, tick, gong, pause, damage, snip, word_throw, word_hit, word_block, cash,
       slide, splash_mud, crowd_loop, car_door, sprint, cough, gulp, tsk]
