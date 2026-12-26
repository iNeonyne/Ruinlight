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

## Added 2026-12-26 (gap scan)

| App | Version | Path | Use |
|---|---|---|---|
| Git LFS | 3.8.1 | `tools/bin/git-lfs` (14 MB) | large binaries in repo; `PATH=~/workspace/tools/bin:$PATH git lfs …` |
| oxipng | 10.2.1 | `tools/bin/oxipng` (1.1 MB) | lossless PNG shrink for sprites/atlases |
| fontTools | 4.46.0 | python3 (already present) | font inspect/subset; no FontForge needed |
| PIL | 10.2.0 | python3 | validator/packer |
| Blender | 4.2.9 | `tools/blender/blender` | fallback only, Sculta first |
| Sculta | — | `tools/sculta-test/` | 3D-pixel props first |

Skipped again: Krita (~382 MB, LibreSprite covers), OBS, ImageMagick/sox (PIL/ffmpeg cover), FontForge (fontTools covers), pngquant (oxipng lossless preferred for pixel art).

## Skipped (don't bloat)

- **Krita** — official AppImage is ~382 MB alone; LibreSprite + PIL cover pixel needs. Get later only if painting needed.
- **OBS** — latest Linux build is a 159 MB .deb for Ubuntu 26.04 (this VM is 24.04), needs system install/deps; ffmpeg covers agent capture/encode. Get later only if live streaming needed.
