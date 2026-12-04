"""Generate all SFX and music WAVs for Not My Body.  Run from the project root:
    python tools/audio/generate.py
"""
import sys
from pathlib import Path
import numpy as np

sys.path.insert(0, str(Path(__file__).resolve().parent))
from synth import SR, fade, normalize, write_wav, read_wav  # noqa: E402
import sfx  # noqa: E402
import songs  # noqa: E402
from tracker import render_song  # noqa: E402

ROOT = Path(__file__).resolve().parents[2]
SFX_DIR = ROOT / "Assets" / "Audio" / "SFX"
MUS_DIR = ROOT / "Assets" / "Audio" / "Music"
SFX_DB, MUSIC_DB = -1.0, -6.0


def build():
    SFX_DIR.mkdir(parents=True, exist_ok=True)
    MUS_DIR.mkdir(parents=True, exist_ok=True)
    made = []
    for fn in sfx.ALL:
        name = fn.__name__
        loop = name.endswith("_loop")
        x = fn()
        if not loop:
            x = fade(x, 0.001, 0.01)
        path = SFX_DIR / f"{name}.wav"
        write_wav(path, normalize(x, SFX_DB))
        made.append((path, loop))
    for song in songs.LOOPS + songs.JINGLES:
        loop = song.get("loop", True)
        x = render_song(song)
        if not loop:
            x = fade(x, 0.002, song.get("tail", 0.4))
        path = MUS_DIR / f"{song['name']}.wav"
        write_wav(path, normalize(x, MUSIC_DB))
        made.append((path, loop))
    return made


def verify(made):
    ok_all = True
    print(f"{'file':34s} {'sr':>6s} {'dur s':>7s} {'peak dBFS':>9s}  loop-join")
    for path, loop in made:
        x, sr, ch, sw = read_wav(path)
        dur = len(x) / sr
        peak = 20 * np.log10(np.max(np.abs(x)) + 1e-12)
        ok = ch == 1 and sw == 2 and sr == SR
        join = ""
        if loop:
            jump = abs(x[-1] - x[0])
            ref = np.percentile(np.abs(np.diff(x)), 99.9)
            jok = jump <= max(ref, 0.01)
            ok &= jok
            join = f"{jump:.4f} (p99.9 step {ref:.4f}) {'OK' if jok else 'JUMP!'}"
        else:
            ok &= abs(x[0]) < 0.01 and abs(x[-1]) < 0.01
        ok_all &= ok
        rel = path.relative_to(ROOT / "Assets" / "Audio").as_posix()
        print(f"{rel:34s} {sr:6d} {dur:7.2f} {peak:9.2f}  {join}{'' if ok else '  <-- FAIL'}")
    print("ALL OK" if ok_all else "SOME CHECKS FAILED")
    return ok_all


if __name__ == "__main__":
    sys.exit(0 if verify(build()) else 1)
