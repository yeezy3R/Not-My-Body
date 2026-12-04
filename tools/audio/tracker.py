"""Tiny text tracker: 4 channels (pulse1, pulse2, triangle, noise).

Pattern syntax (tokens separated by spaces, '|' is just a bar marker):
  C4  F#5  Bb3     note (scientific pitch)
  -                sustain previous note
  .                rest / note off
  C4+4+7           fast NES-style arpeggio (semitone offsets)
  suffix ~ v ^     vibrato / slide down / slide up   e.g. A5v  E4~  C4+4+7v
Noise tokens: k kick, s snare, h hat, o open hat, c crash, r rim, t tom;
  uppercase = accent, several letters = several hits (e.g. Kc), '.' or '-' = nothing.
Each channel's resolution is inferred: tokens / bars of the section (8 = eighths, 16 = sixteenths).
"""
import re
import numpy as np
from synth import SR, secs, tt, pulse, triangle, sine, noise, fft_filter

NOTE_RE = re.compile(r"^([A-G])([#b]?)(-?\d)((?:[+-]\d+)*)([~v^]?)$")
SEMI = {"C": 0, "D": 2, "E": 4, "F": 5, "G": 7, "A": 9, "B": 11}
CHANNELS = ("pulse1", "pulse2", "triangle", "noise")


def parse_note(tok):
    m = NOTE_RE.match(tok)
    if not m:
        raise ValueError(f"bad note token {tok!r}")
    name, acc, octv, offs, fx = m.groups()
    midi = 12 * (int(octv) + 1) + SEMI[name] + (1 if acc == "#" else -1 if acc == "b" else 0)
    offsets = [int(o) for o in re.findall(r"[+-]\d+", offs)]
    return midi, offsets, fx


def mtof(m):
    return 440.0 * 2.0 ** ((m - 69) / 12.0)


def transpose(pattern, semis):
    """Helper for songs: shift every note token of a pattern."""
    names = ["C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B"]
    out = []
    for tok in pattern.split():
        m = NOTE_RE.match(tok)
        if not m:
            out.append(tok)
            continue
        midi, _, _ = parse_note(tok)
        midi += semis
        rest = tok[len(m.group(1)) + len(m.group(2)) + len(m.group(3)):]
        out.append(f"{names[midi % 12]}{midi // 12 - 1}{rest}")
    return " ".join(out)


# ---------------------------------------------------------------- drums
def make_drums(seed):
    rng = np.random.default_rng(seed)
    d = {}
    n = secs(0.2); t = tt(n)
    f = 45 + 120 * np.exp(-t / 0.03)
    d["k"] = triangle(f) * np.exp(-t / 0.09) + 0.3 * noise(n, rng, 4) * np.exp(-t / 0.004)
    n = secs(0.22); t = tt(n)
    d["s"] = 0.8 * noise(n, rng, 2) * np.exp(-t / 0.06) + 0.5 * triangle(190, n) * np.exp(-t / 0.04)
    for key, dur, tau in (("h", 0.06, 0.014), ("o", 0.3, 0.09), ("c", 1.3, 0.35)):
        n = secs(dur); t = tt(n)
        w = noise(n + 1, rng)
        d[key] = 0.6 * np.diff(w) * np.exp(-t / tau)
    n = secs(0.06); t = tt(n)
    d["r"] = 0.5 * noise(n, rng) * np.exp(-t / 0.004) + 0.6 * sine(900, n) * np.exp(-t / 0.02)
    n = secs(0.25); t = tt(n)
    d["t"] = triangle(90 + 60 * np.exp(-t / 0.05)) * np.exp(-t / 0.12)
    for k in list(d):
        d[k][-secs(0.004):] *= np.linspace(1, 0, secs(0.004))
    return d


# ---------------------------------------------------------------- render
def flatten(song):
    """-> {channel: [(start_sec, step_sec, token), ...]}, total_sec"""
    bar = song.get("beats_per_bar", 4) * 60.0 / song["bpm"]
    streams = {c: [] for c in CHANNELS}
    t0 = 0.0
    for name in song["order"]:
        sec = song["sections"][name]
        nb = sec["bars"]
        for ch in CHANNELS:
            toks = [x for x in sec.get(ch, "").replace("|", " ").split()]
            if not toks:
                toks = ["."] * nb
            if len(toks) % nb:
                raise ValueError(f"{song['name']}/{name}/{ch}: {len(toks)} tokens not divisible by {nb} bars")
            step = nb * bar / len(toks)
            streams[ch] += [(t0 + i * step, step, tok) for i, tok in enumerate(toks)]
        t0 += nb * bar
    return streams, t0


def render_note(cfg, midi, offsets, fx, dur, slide_amt):
    rel = cfg.get("release", 0.03)
    n = secs(dur + rel)
    t = tt(n)
    semis = np.zeros(n)
    if offsets:
        seq = np.array([0] + offsets)
        semis += seq[(t / cfg.get("arp_step", 1 / 30)).astype(int) % len(seq)]
    vib = cfg.get("vibrato", 0.0) + (0.35 if fx == "~" else 0.0)
    if vib:
        semis += vib * np.clip((t - 0.12) / 0.2, 0, 1) * np.sin(2 * np.pi * 5.5 * t)
    if fx in "v^" and fx:
        sgn = -1 if fx == "v" else 1
        semis += sgn * slide_amt * np.clip(t / dur, 0, 1) ** 1.5
    f = mtof(midi) * 2.0 ** (semis / 12.0)
    if cfg["wave"] == "pulse":
        y = pulse(f, cfg.get("duty", 0.5))
    else:
        y = triangle(f)
    a, dcy, sus = cfg.get("attack", 0.004), cfg.get("decay", 0.25), cfg.get("sustain", 0.6)
    env = sus + (1 - sus) * np.exp(-t / dcy)
    env *= np.clip(t / a, 0, 1)
    env *= np.clip((dur + rel - t) / rel, 0, 1)
    return y * env


def render_song(song):
    streams, total = flatten(song)
    loop = song.get("loop", True)
    tail = song.get("tail", 2.0)
    N = secs(total)
    buf = np.zeros(N + secs(tail) + secs(2.0))
    drums = make_drums(song.get("seed", 1))
    slide_amt = song.get("slide", 2.0)
    for ch in CHANNELS:
        cfg = song["channels"].get(ch)
        if not cfg:
            continue
        vol = cfg.get("vol", 0.5)
        ev = streams[ch]
        if ch == "noise":
            for st, _, tok in ev:
                for c in tok:
                    if c in ".-":
                        continue
                    smp = drums[c.lower()] * (1.0 if c.isupper() else 0.75) * vol
                    i = secs(st)
                    buf[i:i + len(smp)] += smp[:len(buf) - i]
            continue
        i = 0
        while i < len(ev):
            st, step, tok = ev[i]
            if tok in ".-":
                i += 1
                continue
            j = i + 1
            while j < len(ev) and ev[j][2] == "-":
                j += 1
            dur = ev[j - 1][0] + ev[j - 1][1] - st
            midi, offs, fx = parse_note(tok)
            y = render_note(cfg, midi, offs, fx, dur * cfg.get("gate", 0.92), slide_amt) * vol
            k = secs(st)
            buf[k:k + len(y)] += y[:len(buf) - k]
            i = j
    if loop:
        wrap = buf[N:]
        out = buf[:N].copy()
        for s in range(0, len(wrap), N):  # fold the tail back to the start
            seg = wrap[s:s + N]
            out[:len(seg)] += seg
    else:
        out = buf[:N + secs(tail)].copy()
    echo = song.get("echo")
    if echo:
        d = secs(echo["beats"] * 60.0 / song["bpm"])
        dry = out.copy()
        for k in range(1, 6):
            g = echo["mix"] * echo["fb"] ** (k - 1)
            if loop:
                out += g * np.roll(dry, k * d)
            else:
                out[k * d:] += g * dry[:len(dry) - k * d]
    if song.get("lowpass"):
        out = fft_filter(out, lp=song["lowpass"], order=1, circular=loop)
    return out
