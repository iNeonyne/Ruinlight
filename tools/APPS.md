# Free apps for Eclipsia (agents-only)

Installed 2026-12-26 as portable AppImages in `~/workspace/tools/apps/` (525 MB total).
All free/open-source (GPL-family / MIT / BSD as per each project). No sudo, no system install.

## Run recipe (important)

`/tmp` is only 512 MB and fills during AppImage extraction — always point TMPDIR at workspace:

```bash
cd ~/workspace/tools/apps
mkdir -p .tmp .home
TMPDIR=$PWD/.tmp HOME=$PWD/.home QT_QPA_PLATFORM=offscreen \
LD_LIBRARY_PATH=$PWD/libs/usr/lib/x86_64-linux-gnu \
  ./<App>.AppImage --appimage-extract-and-run <args>
rm -rf .tmp .home   # extraction cache, ~1.3 GB if left
```

- Tiled ships only the xcb Qt plugin: wrap with `xvfb-run -a` instead of offscreen.
- LMMS refuses root: add `--allowroot`.
- `libs/` holds portable `libEGL.so.1` (Ubuntu noble libegl1 deb, extracted) — Tiled/Audacity need it via LD_LIBRARY_PATH above.

## Installed + verified headless (`--version`)

| App | Version | Path | Use |
|---|---|---|---|
| LibreSprite | 1.3 | `apps/LibreSprite.AppImage` (94 MB) | pixel sprite batch/CLI |
| Tiled | 1.12.2 | `apps/Tiled.AppImage` (46 MB) | tile maps, CLI export (xvfb) |
| Inkscape | 1.4.3 | `apps/Inkscape.AppImage` (115 MB) | SVG icons, CLI export |
| LMMS | 1.2.2 | `apps/LMMS.AppImage` (92 MB) | music, headless render (`--allowroot`) |
| Audacity | 4.0.2 | `apps/Audacity.AppImage` (71 MB) | audio edit/CLI |
| LDtk | 1.5.3 | `apps/LDtk.AppImage` (109 MB) | level editor; Electron GUI only — launched under xvfb, no CLI version output |
| ffmpeg | 9.1 | `/usr/bin/ffmpeg` (already present) | capture/encode/trailer |

Sources: official GitHub releases (LibreSprite, mapeditor/tiled, LMMS, audacity, deepnight/ldtk), inkscape.org AppImage. Tiled SHA-256 matched GitHub digest.

## Art-pipeline constraint

Eclipsia production visuals are directly authored 2D pixel art. Blender is retained only as an optional spatial-reference aid; its renders are not production inputs. Sculta is not part of the active art pipeline. See `docs/PIXEL_ART_PRODUCTION_BIBLE.md`.

## Added 2026-12-26 (gap scan)

| App | Version | Path | Use |
|---|---|---|---|
| Git LFS | 3.8.1 | `tools/bin/git-lfs` (14 MB) | large binaries in repo; `PATH=~/workspace/tools/bin:$PATH git lfs …` |
| oxipng | 10.2.1 | `tools/bin/oxipng` (1.1 MB) | lossless PNG shrink for sprites/atlases |
| fontTools | 4.46.0 | python3 (already present) | font inspect/subset; no FontForge needed |
| PIL | 10.2.0 | python3 | validator/packer |
| Blender | 4.2.9 | `tools/blender/blender` | optional spatial/composition reference only; never render production sprites |

Skipped again: Krita (~382 MB, LibreSprite covers), OBS, ImageMagick/sox (PIL/ffmpeg cover), FontForge (fontTools covers), pngquant (oxipng lossless preferred for pixel art).

## Added 2026-12-26 (second gap scan — headless/agent gaps only)

Official GitHub releases, portable in `tools/bin/` (no sudo). SHA-256 verified where upstream publishes sums (scrcpy, gitleaks, astcenc, uv). All smoke-tested headless.

| App | Version | Path | Licence | Use |
|---|---|---|---|---|
| inklecate | 1.2.1 | `bin/inklecate` (62 MB) | MIT | Ink dialogue compiler gate: `inklecate -o out.json story.ink` (compile-check before Unity import; no dialogue drafting until Neonyne says) |
| scrcpy | 5.2 | `bin/scrcpy/scrcpy` (+ bundled adb, 45 MB) | Apache-2.0 | POCO mirror/record/control over USB or Wi-Fi adb for playtest capture: `scrcpy --record=file.mp4` (needs device adb access) |
| gitleaks | 8.30.1 | `bin/gitleaks` (21 MB) | MIT | secret audit before every GitHub push: `gitleaks dir <path> --no-banner` / `gitleaks git .` |
| spright | 4.0.0 | `bin/spright` (1.4 MB) | GPL-3.0 | sprite atlas packer + JSON metadata (spright.conf: output/description/glob); Unity SpriteAtlas stays in-engine route, this is QA/web/external sheets |
| astcenc | 5.7.1 | `bin/astcenc` (3.9 MB, AVX2) | Apache-2.0 | ASTC texture encode/QA for Android budgets: `astcenc -cl in.png out.astc 4x4 -fast` (pixel sprites stay uncompressed unless a ticket proves otherwise) |
| jsfxr | 1.4.1 | `tools/jsfxr/` (npm, node) | Unlicense | deterministic retro SFX synth → WAV from presets/params, no samples: `node -e "const {sfxr}=require('jsfxr');…sfxr.toWave(sfxr.generate('blipSelect'))"`; clean in Audacity/ffmpeg |
| uv / uvx | 0.14.0 | `bin/uv`, `bin/uvx` (38 MB) | MIT/Apache-2.0 | fast Python venv/package runner for agent scripts (`uvx ruff …` on demand, nothing else preinstalled) |

Skipped this scan: Laigter (sprite normal maps — no Linux release, Qt build not worth it; fake lighting in shader/PIL), TexturePacker (paid; spright + Unity cover), Furnace/OpenMPT trackers (LMMS covers), butler/itch (no publish channel decided), bundletool (needs Java; Unity/Gradle cover), ImageMagick (PIL/ffmpeg cover), pandoc/Vale/lychee (docs Space + agents cover), Krita/OBS (as above).

## Skipped (don't bloat)

- **Krita** — official AppImage is ~382 MB alone; LibreSprite + PIL cover pixel needs. Get later only if painting needed.
- **OBS** — latest Linux build is a 159 MB .deb for Ubuntu 26.04 (this VM is 24.04), needs system install/deps; ffmpeg covers agent capture/encode. Get later only if live streaming needed.
