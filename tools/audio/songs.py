"""Song patterns. Edit the text patterns here; see tracker.py for the syntax."""
from tracker import transpose


def rep(s, n):
    return " | ".join([s] * n)


def stabs(*chords):
    """Off-beat arpeggio stabs, 8 eighths per bar, one chord per bar."""
    return " | ".join(" ".join(f". {c}" for _ in range(4)) for c in chords)


def arp(*triads):
    """Broken-chord eighths per bar: 'a b c' -> a b c b a b c b."""
    out = []
    for tri in triads:
        a, b, c = tri.split()
        out.append(f"{a} {b} {c} {b} {a} {b} {c} {b}")
    return " | ".join(out)


def bounce(*roots):
    """Octave-jumping bass, 8 eighths per bar. roots like 'G2'."""
    out = []
    for r in roots:
        hi = transpose(r, 12)
        out.append(" ".join([r, hi] * 4))
    return " | ".join(out)


LEAD = dict(wave="pulse", duty=0.25, vol=0.42, decay=0.3, sustain=0.55)
PAD = dict(wave="pulse", duty=0.125, vol=0.2, decay=0.15, sustain=0.35)
BASS = dict(wave="triangle", vol=0.6, decay=0.5, sustain=0.85, release=0.02)
DRUM = dict(vol=0.3)

# ------------------------------------------------------------------ menu
# F major lullaby. A: falling motif, A2: the same motif turned upside down (rising).
MENU = dict(
    name="music_menu", bpm=80, seed=11, lowpass=5000,
    echo=dict(beats=0.75, fb=0.4, mix=0.35),
    channels=dict(pulse1=dict(LEAD, duty=0.125, vibrato=0.12, vol=0.45),
                  pulse2=dict(PAD, vol=0.16), triangle=dict(BASS, vol=0.5),
                  noise=dict(vol=0.12)),
    sections=dict(
        A=dict(bars=4,
               pulse1="A5~ - - G5 F5 - C5 - | E5~ - - D5 C5 - G4 - | F5~ - - E5 D5 - A4 - | D5 - - C5 Bb4 - A4 -",
               pulse2=arp("C5 A4 F4", "G4 E4 C4", "A4 F4 D4", "F4 D4 Bb3"),
               triangle="F2 - - - C3 - - - | C2 - - - G2 - - - | D2 - - - A2 - - - | Bb1 - - - F2 - - -",
               noise=rep(". . h . . . h .", 4)),
        A2=dict(bars=4,
                pulse1="C5 - - D5 F5 - A5 - | G5 - - F5 E5 - C5 - | D5 - - F5 A5 - D6 - | C6 - Bb5 - A5 - G5 -",
                pulse2=arp("C5 A4 F4", "G4 E4 C4", "A4 F4 D4", "F4 D4 Bb3").rsplit("|", 1)[0]
                + "| F4 D4 Bb3 D4 G4 E4 C4 E4",
                triangle="F2 - - - C3 - - - | C2 - - - G2 - - - | D2 - - - A2 - - - | Bb1 - - - C2 - - -",
                noise=rep(". . h . . . h .", 4)),
        B=dict(bars=4,
               pulse1="F5 - D5 - Bb4 - D5 - | C5~ - - - A4 - C5 - | Bb4 - D5 - G5 - F5 - | E5~ - - - G4 - - -",
               pulse2=arp("F4 D4 Bb3", "C5 A4 F4", "D5 Bb4 G4", "G4 E4 C4"),
               triangle="Bb1 - - - F2 - - - | F2 - - - C3 - - - | G1 - - - D2 - - - | C2 - - - G2 - - -",
               noise=rep("k . h . . . h .", 3) + " | k . h . r . r r"),
    ),
    order=["A", "A2", "B"],
)

# ------------------------------------------------------------------ bus
# G major chase, I-vi-IV-V, bouncing octave bass. 24 bars = 38.4 s.
_bus_a1 = "D5 D5 B4 D5 G5 - D5 B4 | E5 E5 B4 E5 G5 - E5 B4 | C5 E5 G5 C6 B5 G5 E5 C5 | A5 - F#5 - D5 - . ."
_bus_drA = rep("K . h . s . h h K . h K s . h .", 3) + " | K . h . s . h . K . s s s . S S"
BUS = dict(
    name="music_bus", bpm=150, seed=22, lowpass=9000,
    echo=dict(beats=0.5, fb=0.25, mix=0.12),
    channels=dict(pulse1=dict(LEAD, duty=0.25, decay=0.12, sustain=0.5),
                  pulse2=dict(PAD, duty=0.25, vol=0.17), triangle=dict(BASS, vol=0.55, gate=0.8),
                  noise=dict(DRUM, vol=0.32)),
    sections=dict(
        A1=dict(bars=4, pulse1=_bus_a1,
                pulse2=stabs("G4+4+7", "E4+3+7", "C4+4+7", "D4+4+7"),
                triangle=bounce("G2", "E2", "C2", "D2"),
                noise="Kc" + _bus_drA[1:]),
        A2=dict(bars=4,
                pulse1="B5 B5 A5 G5 A5 B5 G5 - | G5 G5 F#5 E5 F#5 G5 E5 - | E5 - G5 - C6 - B5 A5 | A5 - B5 - A5 F#5 D5 -",
                pulse2=stabs("G4+4+7", "E4+3+7", "C4+4+7", "D4+4+7"),
                triangle=bounce("G2", "E2", "C2", "D2"), noise=_bus_drA),
        B1=dict(bars=4,
                pulse1="E5 . E5 . G5 . E5 D5 | F#5 . F#5 . A5 . F#5 E5 | D5 . D5 . F#5 . B5 A5 | G5 - - - B4 - - -",
                pulse2=stabs("C4+4+7", "D4+4+7", "B3+3+7", "E4+3+7"),
                triangle=bounce("C2", "D2", "B1", "E2"),
                noise=rep("K . h K s . h . K . h . s . K s", 4)),
        B2=dict(bars=4,
                pulse1="C5 E5 A5 E5 C5 E5 A5 C6 | B5 A5 F#5 D5 A5 F#5 D5 A4 | G5 - D5 - B4 - G4 - | A4 B4 C5 D5 E5 F#5 G5 A5",
                pulse2=stabs("A3+3+7", "D4+4+7", "G4+4+7", "D4+4+7"),
                triangle=bounce("A1", "D2", "G2", "D2"),
                noise=rep("K . h K s . h . K . h . s . K s", 3) + " | K . s . K . s . s s s s S S S S"),
        A3=dict(bars=4, pulse1=_bus_a1, pulse2=transpose(_bus_a1, -12),
                triangle=bounce("G2", "E2", "C2", "D2"), noise="Kc" + _bus_drA[1:]),
        C=dict(bars=4,
               pulse1="D6 . C6 . B5 . A5 . | G5 . F#5 . E5 . D5 . | D5 D5 D5 D5 E5 E5 F#5 F#5 | A5 . A5 . A5 - - .",
               pulse2=stabs("D4+4+7", "D4+4+7", "D4+4+7", "D4+4+10"),
               triangle=rep("D2 D2 D3 D2 D2 D2 D3 D2", 3) + " | D2 . D2 . D2 D3 A2 F#2",
               noise=rep("K . K . s . K . K . K . s . K .", 2)
               + " | K . s . K . s . K s K s K s K s | s s s s S S S S S . S . S S S S"),
    ),
    order=["A1", "A2", "B1", "B2", "A3", "C"],
)

# ------------------------------------------------------------------ bakery
# D minor goofy boss march: i-VI-iv-V, oom-pah bass, comic stabs and a Neapolitan "wah".
_bak_drA = rep("K . . . s . . . K . K . s . . .", 3) + " | K . . . s . . . K . s s S . S S"
_bak_triA = "D2 . A2 . D2 . A2 . | Bb1 . F2 . Bb1 . F2 . | G1 . D2 . G1 . D2 . | A1 . E2 . A1 . C#2 E2"
BAKERY = dict(
    name="music_bakery", bpm=130, seed=33, lowpass=8000, slide=3.0,
    echo=dict(beats=0.75, fb=0.2, mix=0.13),
    channels=dict(pulse1=dict(LEAD, duty=0.5, vol=0.36, decay=0.2),
                  pulse2=dict(PAD, duty=0.25, vol=0.18), triangle=dict(BASS, vol=0.6, gate=0.75),
                  noise=dict(DRUM, vol=0.33)),
    sections=dict(
        Intro=dict(bars=4,
                   pulse1="D5+3+7 - . . . . D5+3+7 . | D5+3+7 - . . D5+3+7 . D5+3+7 . | Eb5+4+7 - - . D5+3+7v - - - | A4 - . . A4 . C#5 E5",
                   pulse2="D4+3+7 - . . . . D4+3+7 . | D4+3+7 - . . D4+3+7 . D4+3+7 . | Eb4+4+7 - - . D4+3+7v - - - | . . . . . . . .",
                   triangle="D2 - . . . . D2 . | D2 - . . D2 . D2 . | Eb2 - - . D2 - - - | A1 - . . A1 . A1 .",
                   noise="Kc . . . . . . . . . . . K . . . | K . . . . . . . K . . . K . . . | K . . . . . . . K . . . . . . . | s . s . s . s s s s s s S S S S"),
        A=dict(bars=4,
               pulse1="D5 - - A4 D5 - F5 - | F5 - E5 D5 C5 - D5 - | Bb4 - - G4 Bb4 - D5 - | C#5 - - E5 A5 - . .",
               pulse2=stabs("D4+3+7", "Bb3+4+7", "G3+3+7", "A3+4+7"),
               triangle=_bak_triA, noise=_bak_drA),
        A2=dict(bars=4,
                pulse1="A5 - - F5 D5 - A5 - | Bb5 - A5 G5 F5 - D5 - | G5 - F5 E5 D5 - Bb4 - | A4 . A4 . C#5 . E5 .",
                pulse2=stabs("D4+3+7", "Bb3+4+7", "G3+3+7", "A3+4+7"),
                triangle=_bak_triA, noise=_bak_drA),
        B=dict(bars=4,
               pulse1="F5 . A5 . C6 . A5 . | G5 . E5 . C5 . E5 . | D5 . F5 . Bb5 - A5 G5 | A5 - G5 - E5 - C5 -",
               pulse2=stabs("F4+4+7", "C4+4+7", "Bb3+4+7", "C4+4+7"),
               triangle="F2 . C3 . F2 . C3 . | C2 . G2 . C2 . G2 . | Bb1 . F2 . Bb1 . F2 . | C2 . G2 . C2 . E2 G2",
               noise=rep("K . h . s . h . K . h . s . h .", 3) + " | K . h . s . h . K . s . S . S ."),
        B2=dict(bars=4,
                pulse1="F5 F5 . F5 G5 . A5 . | E5 E5 . E5 C#5 . A4 . | D5 - F5 - A5 - D6 - | C#6 - - - A5v - - -",
                pulse2=stabs("F4+4+7", "A3+4+7", "D4+3+7", "A3+4+7"),
                triangle="F2 . C3 . F2 . C3 . | A1 . E2 . A1 . E2 . | D2 . A2 . D2 . A2 . | A1 - - - A1v - - -",
                noise=rep("K . h . s . h . K . h . s . h .", 3) + " | K . . . K . . . s s s s S S S S"),
    ),
    order=["Intro", "A", "A2", "B", "B2"],
)

# ------------------------------------------------------------------ real
# C major, sparse, awkward pauses and a lydian #4 here and there.
_real_tri_a = rep("C2 - - . . . G2 . | F2 - - . . . C3 . | C2 - - . . . G2 . | G1 - - . . . D2 .", 2)
REAL = dict(
    name="music_real", bpm=95, seed=44, lowpass=6000,
    echo=dict(beats=0.75, fb=0.3, mix=0.22),
    channels=dict(pulse1=dict(LEAD, duty=0.25, vol=0.42), pulse2=dict(PAD, vol=0.17, arp_step=1 / 20),
                  triangle=dict(BASS, vol=0.5), noise=dict(vol=0.14)),
    sections=dict(
        A=dict(bars=8,
               pulse1="E5 . . G5 . . . . | . . A5 . F5 . . . | E5 . D5 . . C5 . . | . . . . B4 . D5 . | "
                      "E5 . . G5 . . C6 . | B5~ - - . A5 . . . | G5 . E5 . . . . . | D5 . . . . F#5 G5 .",
               pulse2=rep("C4+4+7+11 - . . . . . . | . . . . F4+4+7+11 - . . | C4+4+7+11 - . . . . . . | . . . . G3+4+7 - . .", 2),
               triangle=_real_tri_a,
               noise=rep(". . r . . . r h", 8)),
        B=dict(bars=8,
               pulse1="C5 . . E5 . A5 . . | . F#5 . . A5 . . . | C6 . . A5 . . F5 . | G5 - - . . . . . | "
                      "A4 . C5 . E5 . . . | F#5 . . E5 . . D5 . | C5 . . . A4 . . . | B4 . . . D5 . . .",
               pulse2=rep("A3+3+7 - . . . . . . | . . . . D4+4+7 - . . | F3+4+7+11 - . . . . . . | . . . . G3+4+7+10 - . .", 2),
               triangle=rep("A1 - - . . . E2 . | D2 - - . . . A2 . | F2 - - . . . C3 . | G1 - - . . . D2 .", 2),
               noise=rep("k . r . . . r h", 7) + " | k . r . r . r r"),
    ),
    order=["A", "B"],
)

# ------------------------------------------------------------------ soon
# D major, hopeful I-V-vi-IV, then a lifting B section.
SOON = dict(
    name="music_soon", bpm=100, seed=55, lowpass=7000,
    echo=dict(beats=0.75, fb=0.35, mix=0.25),
    channels=dict(pulse1=dict(LEAD, duty=0.25, vibrato=0.1, vol=0.42), pulse2=dict(PAD, vol=0.17),
                  triangle=dict(BASS, vol=0.5), noise=dict(vol=0.16)),
    sections=dict(
        A=dict(bars=4,
               pulse1="A4 - D5 - F#5 - E5 D5 | E5 - - - C#5 - A4 - | B4 - D5 - F#5 - E5 D5 | D5 - - - B4 - - -",
               pulse2=arp("D4 F#4 A4", "C#4 E4 A4", "B3 D4 F#4", "B3 D4 G4"),
               triangle="D2 - - - A2 - - - | A1 - - - E2 - - - | B1 - - - F#2 - - - | G1 - - - D2 - - -",
               noise=rep(". . h . . . h .", 4)),
        A2=dict(bars=4,
                pulse1="A4 - D5 - F#5 - A5 - | G5 - F#5 - E5 - C#5 - | D5 - F#5 - B5 - A5 - | G5 - F#5 - E5 - - -",
                pulse2=arp("D4 F#4 A4", "C#4 E4 A4", "B3 D4 F#4", "B3 D4 G4"),
                triangle="D2 - - - A2 - - - | A1 - - - E2 - - - | B1 - - - F#2 - - - | G1 - - - A1 - - -",
                noise=rep(". . h . . . h .", 3) + " | . . h . r . r r"),
        B=dict(bars=8,
               pulse1="D5 - B4 - D5 - G5 - | E5 - C#5 - E5 - A5 - | F#5 - - E5 C#5 - A4 - | B4 - - - D5 - F#5 - | "
                      "G5 - - F#5 E5 - D5 - | C#5 - E5 - A5 - G5 - | F#5~ - - - - - E5 - | E5 - C#5 - A4 - - -",
               pulse2=arp("B3 D4 G4", "C#4 E4 A4", "C#4 F#4 A4", "B3 D4 F#4",
                          "B3 D4 G4", "C#4 E4 A4", "D4 F#4 A4", "C#4 E4 A4"),
               triangle="G1 - - - D2 - - - | A1 - - - E2 - - - | F#1 - - - C#2 - - - | B1 - - - F#2 - - - | "
                        "G1 - - - D2 - - - | A1 - - - E2 - - - | D2 - - - A2 - - - | A1 - - - C#2 - E2 -",
               noise=rep("k . h . s . h .", 7) + " | k . h . s . s s"),
    ),
    order=["A", "A2", "B"],
)

# ------------------------------------------------------------------ salon (cabeleireiro boss)
# A minor, 160 bpm: riff A, climb B (G# lift), held tense bridge C. 28 bars = 42 s.
_salon_bass = bounce("A2", "F2", "G2", "E2")
SALON = dict(
    name="music_salon", bpm=160, seed=99, lowpass=9000,
    echo=dict(beats=0.75, fb=0.2, mix=0.1),
    channels=dict(pulse1=dict(LEAD, duty=0.25, vol=0.34, decay=0.15, sustain=0.5),
                  pulse2=dict(PAD, duty=0.5, vol=0.14), triangle=dict(BASS, vol=0.5, gate=0.8),
                  noise=dict(DRUM, vol=0.28)),
    sections=dict(
        A=dict(bars=4,
               pulse1="A5 C6 E5 A5 G5 E5 C5 E5 | F5 A5 C6 A5 F5 A5 C6 A5 | "
                      "G5 B5 D6 B5 G5 B5 D6 B5 | E5 G#5 B5 E6 D6 B5 G#5 E5",
               pulse2=stabs("A4+3+7", "F4+4+7", "G4+3+7", "E4+4+7"),
               triangle=_salon_bass,
               noise=rep("K h s h K h s o", 4)),
        B=dict(bars=4,
               pulse1="E6 D6 C6 B5 A5 . C6 E6 | F6 E6 D6 C6 A5 C6 F5 A5 | "
                      "G5 . D6 . G6 . F6 E6 | D6 B5 G#5 E5 G#5 B5 E6 -",
               pulse2=arp("A4 C5 E5", "F4 A4 C5", "G4 B4 D5", "E4 G#4 B4"),
               triangle=_salon_bass,
               noise=rep("K h s h K K s o", 4)),
        C=dict(bars=4,
               pulse1="A5~ - - - | F5 . A5 . | G5~ - - - | E5 . G#5 .",
               triangle="A1 - - - | F1 - - - | G1 - - - | E1 - - -",
               noise="K . s . K . s . | K . s . K s s s | K . s . K . s . | K s K s K s S S"),
    ),
    order=["A", "B", "A", "B", "C", "A", "B"],
)

# ------------------------------------------------------------------ jingles (not looped)
WIN = dict(
    name="jingle_win", bpm=100, seed=66, loop=False, tail=0.45,
    echo=dict(beats=0.5, fb=0.25, mix=0.15),
    channels=dict(pulse1=dict(LEAD, duty=0.25, vol=0.45, vibrato=0.1), pulse2=dict(PAD, duty=0.25, vol=0.25),
                  triangle=dict(BASS, vol=0.6), noise=dict(DRUM)),
    sections=dict(J=dict(bars=1,
                         pulse1="G4 C5 E5 G5 . E5 G5 - C6~ - - - - - - .",
                         pulse2="E4 G4 C5 E5 . C5 E5 - G5 - - - - - - .",
                         triangle="C3 . E3 . G3 . . . C2 - - - - - - .",
                         noise="k . . . k . . . Kc . . . . . . .")),
    order=["J"],
)
LOSE = dict(
    name="jingle_lose", bpm=100, seed=77, loop=False, tail=0.4, slide=1.2,
    channels=dict(pulse1=dict(LEAD, duty=0.5, vol=0.45, decay=0.4, sustain=0.7),
                  pulse2=dict(PAD, duty=0.25, vol=0.2, sustain=0.6),
                  triangle=dict(BASS, vol=0.55), noise=dict(DRUM)),
    sections=dict(J=dict(bars=1,
                         pulse1="G4v F#4v F4v E4~ - - - .",
                         pulse2="G3v F#3v F3v E3~ - - - .",
                         triangle="G2 F#2 F2 E2 - - - .",
                         noise=". . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . .")),
    order=["J"],
)
END = dict(
    name="jingle_end", bpm=90, seed=88, loop=False, tail=0.55,
    echo=dict(beats=0.75, fb=0.35, mix=0.25), lowpass=6000,
    channels=dict(pulse1=dict(LEAD, duty=0.125, vol=0.45), pulse2=dict(PAD, vol=0.18),
                  triangle=dict(BASS, vol=0.5), noise=dict(vol=0.12)),
    sections=dict(J=dict(bars=2,
                         pulse1="D5 - F5 - E5 - G5 - | F5~ - - - - - - .",
                         pulse2="Bb3 D4 F4 D4 C4 E4 G4 E4 | F4 A4 C5 F5 - - - .",
                         triangle="Bb1 - - - C2 - - - | F2 - - - - - - .",
                         noise=". . h . . . h . | r . . . . . . .")),
    order=["J"],
)


# ---------------------------------------------------------------- fase 4: parque (maratona, mais acelerada)
_park_a = "A5 . E5 A5 C6 . B5 A5 | G5 . D5 G5 B5 . A5 G5 | F5 . C5 F5 A5 . G5 F5 | E5 . G#5 . B5 . E6 ."
_park_dr = rep("K h s h K K s h", 3) + " | K h s h K s S S"
PARK = dict(
    name="music_park", bpm=168, seed=44, lowpass=9000,
    echo=dict(beats=0.5, fb=0.2, mix=0.1),
    channels=dict(pulse1=dict(LEAD, duty=0.25, decay=0.1, sustain=0.5),
                  pulse2=dict(PAD, duty=0.25, vol=0.17), triangle=dict(BASS, vol=0.55, gate=0.75),
                  noise=dict(DRUM, vol=0.32)),
    sections=dict(
        A1=dict(bars=4, pulse1=_park_a,
                pulse2=stabs("A4+3+7", "G4+4+7", "F4+4+7", "E4+4+7"),
                triangle=bounce("A2", "G2", "F2", "E2"), noise="Kc" + _park_dr[1:]),
        A2=dict(bars=4,
                pulse1="C6 B5 A5 E5 C6 B5 A5 E5 | B5 A5 G5 D5 B5 A5 G5 D5 | A5 G5 F5 C5 A5 G5 F5 C5 | G#5 . B5 . E6 - - -",
                pulse2=stabs("A4+3+7", "G4+4+7", "F4+4+7", "E4+4+7"),
                triangle=bounce("A2", "G2", "F2", "E2"), noise=_park_dr),
        B=dict(bars=4,
               pulse1="D5 . F5 . A5 . F5 D5 | E5 . G5 . B5 . G5 E5 | C5 . E5 . A5 . E5 C5 | E5 E5 E5 E5 G#5 G#5 B5 B5",
               pulse2=stabs("D4+3+7", "E4+3+7", "A3+3+7", "E4+4+7"),
               triangle=bounce("D2", "E2", "A1", "E2"),
               noise=rep("K . K s K . K s", 3) + " | K s K s s s S S"),
    ),
    order=["A1", "A2", "B", "A2"],
)

LOOPS = [MENU, BUS, BAKERY, REAL, SOON, SALON, PARK]
JINGLES = [WIN, LOSE, END]
