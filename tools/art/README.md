# Procedural art for Not My Body

Run from the project root: `python tools/art/generate.py` (Python 3.12, Pillow + numpy). Deterministic (fixed seeds); overwrites everything in `Assets/Art/` and writes 4x contact sheets to `tools/art/_preview/`.

- `palette.py`: the shared 32-colour palette (`P`), the outline colour `#2a1e2e`, and the `real` (desaturated, darker) / `thought` (more saturated, brighter) mappings.
- `characters.py` + `specs.py`: parametric chibi generator (skin, hair, top, legs, shoes, hats, accessories). Each strip is 10 frames of 24x32: idle x2, walk x4, jump, trip, sit, blush.
- `backgrounds.py`: 320x180 bus/bakery (real + thought), bedroom, menu. Floor surface at y=152. `bus_thought` tiles horizontally.
- `props.py`: roller, bread monster, obstacles, faucet/hose, hands, bubbles, FX particles.
- `ui.py`: panel/buttons (9-slice), shame icon, logo, coming-soon cards, stamp.
- `pix.py`: mask/canvas helpers (auto 1px outline).
