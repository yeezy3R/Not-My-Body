"""DSP primitives: band-limited pulse, NES-style triangle, noise, filters, WAV I/O."""
import wave
import numpy as np

SR = 44100


def secs(d, sr=SR):
    return int(round(d * sr))


def tt(n, sr=SR):
    return np.arange(n) / sr


def as_freq(freq, n):
    f = np.asarray(freq, dtype=float)
    return np.full(n, float(f)) if f.ndim == 0 else f


def phase(freq, sr=SR):
    """Phase in cycles, starting at 0, for a per-sample frequency array."""
    ph = np.cumsum(freq) / sr
    return np.concatenate(([0.0], ph[:-1]))


def _blep(t, dt):
    out = np.zeros_like(t)
    m = t < dt
    x = t[m] / dt[m]
    out[m] = x + x - x * x - 1.0
    m = t > 1.0 - dt
    x = (t[m] - 1.0) / dt[m]
    out[m] = x * x + x + x + 1.0
    return out


def pulse(freq, duty=0.5, n=None, sr=SR):
    """PolyBLEP pulse wave with DC removed (zero mean)."""
    freq = as_freq(freq, n)
    t = phase(freq, sr) % 1.0
    dt = np.clip(np.abs(freq) / sr, 1e-9, 0.5)
    duty = np.broadcast_to(np.asarray(duty, float), t.shape)
    y = np.where(t < duty, 1.0, -1.0)
    y = y + _blep(t, dt) - _blep((t - duty) % 1.0, dt)
    return y - (2.0 * duty - 1.0)


def triangle(freq, n=None, quantize=True, sr=SR):
    """Triangle; quantize=True gives the 4-bit stepped NES flavour."""
    freq = as_freq(freq, n)
    t = phase(freq, sr) % 1.0
    y = 4.0 * np.abs(t - 0.5) - 1.0
    if quantize:
        y = np.round((y + 1.0) * 7.5) / 7.5 - 1.0
    return y


def sine(freq, n=None, sr=SR):
    freq = as_freq(freq, n)
    return np.sin(2 * np.pi * phase(freq, sr))


def noise(n, rng, hold=1):
    v = rng.uniform(-1.0, 1.0, n // hold + 1)
    return np.repeat(v, hold)[:n]


def fft_filter(x, lp=None, hp=None, order=2, circular=False, sr=SR):
    """Zero-phase Butterworth-magnitude filter. circular=True keeps loops seamless."""
    n = len(x)
    N = n if circular else 2 * n
    X = np.fft.rfft(x, N)
    f = np.fft.rfftfreq(N, 1.0 / sr)
    f[0] = 1e-6
    H = np.ones_like(f)
    if lp:
        H /= np.sqrt(1.0 + (f / lp) ** (2 * order))
    if hp:
        H /= np.sqrt(1.0 + (hp / f) ** (2 * order))
    return np.fft.irfft(X * H, N)[:n]


def sweep_bandpass(x, fc, bw_oct=0.8, sr=SR, frame=1024, hop=256):
    """Time-varying band-pass via STFT overlap-add. fc: per-sample centre freq."""
    n = len(x)
    win = np.hanning(frame)
    xp = np.concatenate((np.zeros(frame), x, np.zeros(frame)))
    fcp = np.concatenate((np.full(frame, fc[0]), fc, np.full(frame, fc[-1])))
    out = np.zeros_like(xp)
    wsum = np.zeros_like(xp)
    f = np.fft.rfftfreq(frame, 1.0 / sr)
    f[0] = 1e-6
    for s in range(0, len(xp) - frame, hop):
        c = fcp[s + frame // 2]
        mask = np.exp(-0.5 * (np.log2(f / c) / bw_oct) ** 2)
        seg = np.fft.irfft(np.fft.rfft(xp[s:s + frame] * win) * mask, frame)
        out[s:s + frame] += seg * win
        wsum[s:s + frame] += win * win
    out /= np.maximum(wsum, 1e-3)
    return out[frame:frame + n]


def fade(x, fin=0.002, fout=0.010, sr=SR):
    x = x.copy()
    a, b = secs(fin, sr), secs(fout, sr)
    if a:
        x[:a] *= np.linspace(0, 1, a)
    if b:
        x[-b:] *= np.linspace(1, 0, b)
    return x


def normalize(x, db):
    peak = np.max(np.abs(x))
    return x if peak == 0 else x * (10 ** (db / 20.0) / peak)


def write_wav(path, x, sr=SR):
    import time
    data = np.clip(np.round(x * 32767.0), -32768, 32767).astype("<i2")
    for attempt in range(10):  # Unity/OneDrive may briefly lock the file
        try:
            with wave.open(str(path), "wb") as w:
                w.setnchannels(1)
                w.setsampwidth(2)
                w.setframerate(sr)
                w.writeframes(data.tobytes())
            return
        except OSError:
            if attempt == 9:
                raise
            time.sleep(0.5)


def read_wav(path):
    with wave.open(str(path), "rb") as w:
        sr = w.getframerate()
        ch, sw = w.getnchannels(), w.getsampwidth()
        data = np.frombuffer(w.readframes(w.getnframes()), dtype="<i2").astype(float) / 32768.0
    return data, sr, ch, sw
