# Ink runtime (vendored, runtime only)

Official inkle Ink engine runtime source, vendored unmodified so the
game builds offline and the version is pinned in-repo.

- Source: https://github.com/inkle/ink (`ink-engine-runtime/`)
- Pinned commit: `4011b8c0a01828c61dd2331613c1038a3a5f294b`
- Licence: MIT (see `LICENSE.txt`, copyright inkle Ltd.)
- Ink format version: 21 (matches inklecate 1.2.1 output)
- Compiler/editor integration deliberately NOT vendored: `.ink` files
  are compiled by the inklecate gate (`Tools/validate_dialogue.py`)
  and the compiled JSON ships in `Assets/Resources/Dialogue/`.
- Do not edit these files. To update: re-copy from a new pinned
  commit, update this file, recompile all `.ink`, run self-tests.
