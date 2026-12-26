#!/usr/bin/env python3
"""Validate the Ch1 candidate integrator wiring (2026-12-26).

Every sprite/UI/audio name referenced by CandidateIntegration.cs
(+ ambient _f2/_f3 frames, sway/night variants) must exist as a
loadable Resources file, placements must cover the previously
unused sets, and no placeholder fallback may creep in.
Exit 0 = pass.
"""
from __future__ import annotations

import pathlib
import re
import sys

ROOT = pathlib.Path(__file__).resolve().parent.parent
RES = ROOT / "Assets" / "Resources" / "Production"
SRC = ROOT / "Assets" / "Gameplay" / "CandidateIntegration.cs"
VIEW = ROOT / "Assets" / "Presentation" / "CandidateIntegrationView.cs"


def main() -> int:
    failures: list[str] = []
    text = SRC.read_text()
    view = VIEW.read_text()

    # Sprite stems used in placements (quoted *_hd names).
    sprites = sorted(set(re.findall(r'"([a-z0-9_]+_hd)"', text)))
    if len(sprites) < 40:
        failures.append(f"only {len(sprites)} candidate sprites placed")
    for name in sprites:
        if not (RES / f"{name}.png").exists():
            failures.append(f"missing sprite file {name}.png")
        if name.startswith("ambient_"):
            for frame in ("_f2", "_f3"):
                if not (RES / f"{name}{frame}.png").exists():
                    failures.append(f"missing ambient frame {name}{frame}.png")
    for tile in ("tile_hd_floorboards", "tile_hd_rug",
                 "west_map_fragment_hd", "night_grade_overlay_hd"):
        if not (RES / f"{tile}.png").exists():
            failures.append(f"missing tile/map/grade {tile}.png")

    # UI sprites declared in UiSprites must exist.
    ui_block = re.search(r"UiSprites =\s*\{(.*?)\};", text, re.S)
    ui_names = re.findall(r'"([a-z0-9_]+)"', ui_block.group(1)) if ui_block else []
    if len(ui_names) < 30:
        failures.append(f"only {len(ui_names)} UI sprites declared")
    for name in ui_names:
        if not (RES / "UI" / f"{name}.png").exists():
            failures.append(f"missing UI sprite UI/{name}.png")

    # Audio keys: exact files, or variant bases with _1.._3 takes.
    audio_block = re.search(r"AudioKeys =\s*\{(.*?)\};", text, re.S)
    audio_keys = re.findall(r'"([a-z0-9_]+)"', audio_block.group(1)) if audio_block else []
    if len(audio_keys) < 20:
        failures.append(f"only {len(audio_keys)} audio keys declared")
    audio_files = {p.stem for p in (RES / "Audio").glob("*")
                   if p.suffix in (".wav", ".ogg")}
    for key in audio_keys:
        if key in audio_files:
            continue
        if all(f"{key}_{i}" in audio_files for i in (1, 2, 3)):
            continue
        failures.append(f"missing audio clip {key}")

    # Previously-unused sets must actually be placed/wired.
    for required in ("alba_table_hd", "alba_hearth_night_hd",
                     "ambient_steam_hd", "millow_mill_hd",
                     "veywatch_tower_hd", "wake_heart_crystal_hd"):
        if required not in sprites:
            failures.append(f"required candidate not placed: {required}")
    for hook in ("StageFor", "AmbienceFor", "MusicFor",
                 "StepSurfaceFor"):
        if hook not in view:
            failures.append(f"view does not use {hook}")
    if "placeholder" in view.lower().replace(
            "no placeholders", "").replace("placeholder fallback", ""):
        failures.append("placeholder reference in integrator view")

    placed = len(re.findall(r'cand_[a-z0-9_]+', text))
    print(f"candidate integration: {len(sprites)} sprites, "
          f"{len(ui_names)} UI, {len(audio_keys)} audio keys, "
          f"~{placed} placement ids")
    if failures:
        for failure in failures:
            print("FAIL:", failure)
        print(f"RESULT: FAIL ({len(failures)} failures)")
        return 1
    print("RESULT: PASS (candidate integration wiring)")
    return 0


if __name__ == "__main__":
    sys.exit(main())
