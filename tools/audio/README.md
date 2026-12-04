# Audio generator

Run from the project root: `python tools/audio/generate.py` (Python 3.12 + numpy). It writes `Assets/Audio/SFX/*.wav` and `Assets/Audio/Music/*.wav`, then prints a check table (duration, peak, loop join). The output is the same on every run.

- **Music**: edit the text patterns in `songs.py`. Each song has `bpm`, `channels` (pulse1, pulse2, triangle, noise) and `sections` (bars plus one pattern per channel), played in the order given by `order`.
- **Pattern syntax** (full list in `tracker.py`): `C4 F#5 Bb3` are notes, `-` holds, `.` rests, `C4+4+7` plays a fast arpeggio, and the suffixes `~ v ^` add vibrato, slide down or slide up. Noise tokens: `k s h o c r t` (kick, snare, hat, open hat, crash, rim, tom), uppercase for an accent. A `|` marks a bar and is ignored.
- Each channel's step size comes from its token count per bar: 8 tokens per bar are eighths, 16 are sixteenths.
- **SFX**: there is one function per sound in `sfx.py`, and the function name becomes the file name. Names ending in `_loop` are seamless 1 s loops.
- Loops are seamless: reverb and echo tails wrap back to the start, so don't add fades to them.
