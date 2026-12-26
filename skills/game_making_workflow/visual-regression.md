# Visual regression and capture protocol

Purpose: detect unintended visual changes in sprites, animation, UI, levels, lighting, sorting and camera output. A screenshot diff is a signal for review, not an automatic quality verdict.

## 1. Establish a capture fixture

For each representative scene, record:
- Stable scene/fixture ID and revision.
- Camera projection, position, rotation, orthographic size, pixel-perfect settings and render scale.
- Resolution, aspect ratio, UI scale, quality settings and graphics API.
- Player/enemy positions, animation state/frame, time-of-day, weather, random seed and gameplay state.
- Capture tool, Unity version, platform, device/GPU and color-space settings.
- Whether the capture is editor, emulator or physical-device evidence.

Prefer deterministic fixtures and fixed seeds. Capture the same gameplay state; do not compare unrelated frames.

## 2. Required views

For art/level changes, capture the same fixed camera at:
- Native intended gameplay scale.
- A smaller phone-scale preview.
- Grayscale/value view when hierarchy or navigation changes.
- A representative combat-active state when combat readability is affected.
- Relevant edge cases: screen edges, overlaps, height transitions, wall joins, UI overlays.

For UI, include supported aspect ratios and text/accessibility scaling. For animation, capture contact sheets or deterministic frame sequences as well as a representative in-game clip.

## 3. Compare in layers

1. Exact dimensions and alignment check.
2. Pixel difference / overlay to locate changed regions.
3. Perceptual review for silhouette, value grouping, material identity, composition, readability and intended art direction.
4. In-engine review for sorting, filtering, camera snapping, shader/render-pipeline differences and animation timing.
5. Human reviewer verdict with accepted intentional differences listed.

Do not normalize away real defects. If capture environments differ, mark the comparison non-equivalent and explain why.

## 4. Threshold policy

Do not invent one global pixel-difference threshold. Establish baselines per fixture and platform. Initially use diffs as review artifacts; promote to automated blocking thresholds only after measuring stable noise across repeated captures. Mask only documented nondeterministic regions (for example, timestamps); never mask gameplay, UI, sprites or changed scene content to make a test pass.

## 5. Baseline lifecycle

- Baselines are versioned, named and tied to a known-good commit/build.
- A baseline update requires an explanation of the intended visual change and independent review.
- Never silently regenerate all goldens after a failing comparison.
- Keep a small representative set in version control; store large capture sets as CI artifacts where practical.
- Record toolchain changes that legitimately invalidate comparisons.

## 6. Ticket evidence

Attach before/after captures, diff/overlay, fixture metadata, and a short human assessment. State what changed intentionally, what changed unexpectedly, and what was not inspected. A clean image diff does not prove performance, gameplay correctness or device compatibility.
