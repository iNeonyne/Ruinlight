# Material texture languages + environmental animation

> Bible-gap ticket 3/5, 2026-12-26. **Candidate system — independent
> QC decides final** (doc 04 §1). Authority: handoff doc 04 §4
> palette semantics + QC-RUBRIC §3.1 quantified limits; this doc
> operationalises them per material and adds restrained env motion.
> Code: `Assets/Gameplay/Environment/MaterialLanguage.cs` +
> `EnvAnimation.cs` (pure, self-tested), rendered by
> `Assets/Presentation/Environment/EnvAnimationView.cs`. Gate:
> `python3 Tools/validate_material_env.py` + `MaterialEnvSelfTests`
> in `Tools/run_self_tests.sh`.

## 1. Signal colours (unchanged, hard)

White = crystal only. Vivid purple (hue 255–330°, sat ≥45%,
value >25%) = corruption only in environment (Elyra's lining is
character art). Bright red (hue 345–12°, sat >55%, value >40%) =
telegraph/heraldic only, ≤2% of opaque pixels on a prop. Vivid
navy (hue 210–255°, sat ≥45%, value ≤55%) = church banner/sign
only, ≤10% per prop, ≤1 navy banner per village scene. Every
material below is authored inside those caps; the validator
measures representative sprites against them.

## 2. Material languages

Common: HD detailed pixel (PPU 128 declared props, doc 04 §6),
binary alpha, point filtering, locked light above/front-left,
top face lightest / front mid / side darkest, dark-plum selective
outline, contact shadow separate. Texture is **clusters, not
noise**: minimum mark sizes and isolated-pixel ceilings below are
measured by the validator; dither is a transition tool, never
grain. Backgrounds stay in a narrower value/saturation range than
characters.

| Material | Ramp (shadow→highlight) | Hue window | Texture rule | Forbidden |
|---|---|---|---|---|
| **Stone** (marble ruins, terrace, rubble) | `#3A3348 #7A7268 #C9BFA9 #EFE6D2` | 20–60° warm | Large planar facets; cracks 2px+ dark polylines with 1px lit lip; moss only in shadow seams; min cluster 6px, isolated ≤0.5%, dither ≤4% | Blue/teal masses, purple beyond desaturated plum shadow, pillow shading |
| **Wood** (fence, stall, wagon, signpost) | `#2E1F18 #6B4630 #9A6B45 #C49A68` | 15–45° | Grain strokes along plank axis; knots 3–5px concentric clusters; seams 2px shadow + 1px lip; end-grain rings; weathered grey-brown on battlefield, warmer in villages; cluster ≥4px, isolated ≤0.5% | Red-brown reading as telegraph red, purple-brown masses, navy paint off signage |
| **Vegetation** (grass, bush, vine, tree) | `#1E331F #3E6B35 #6FA34C #A8C96A` | 70–150° | Leaf clusters 3–9px teardrops, dark base/contact wedge, highlight tips to light; grass 2px tapering blades in tufts; reclaiming green, never neon; isolated ≤1.5% (blade tips), dither ≤6% | Purple foliage/flowers (corruption read), red berries beyond 2%, teal leaves |
| **Metal** (helmet, shield, blade, fittings) | `#23262E #565D6B #9AA3B2 #E8EDF4` | 200–260°, sat ≤0.28 mean | Hard value steps, one near-white specular streak per face, 1–2px bright edge rim; rust = desaturated orange-brown pitting clusters; gunmetal/silver matches Elyra trim; cluster ≥4px, isolated ≤0.3% | Gold masses on ordinary props (shrine/Elyra only), saturated blue steel, blur gradients |
| **Crystal** (white clusters, sanctuary crystal) | `#8E93B8 #C9CCE4 #EFF0FA #FFFFFF` | pale lavender-grey, mean sat ≤0.20, white ≥55% of the crystal material region (composite props with rock/moss bases are judged on signal caps + pale-facet presence, not whole-sprite white) | Flat facet planes, bright top facet, pale grey-lavender shade steps, 1px pale fracture lines; **no dither**; pulse is alpha/scale only, never hue | Red/coral/purple/gold crystal masses; saturated coloured crystal pixels = 0 |
| **Corruption** (guarded non-material) | `#0B0614 #2A1140 #5B21B6 #9D4EDD` | 255–330° vivid | Near-black core, black-violet cracks/pool/glow, organic non-crystal silhouette; the **only** vivid-purple environment language | Crystal facets, white core, telegraph-red fill, decorative use on other materials |

Value span (2nd–98th percentile) floors, so nothing reads flat:
stone/vegetation ≥0.45, wood ≥0.40, metal ≥0.55, crystal ≥0.35,
corruption ≥0.50. `MaterialLanguage.Check(kind, sample)` is the
same gate in C# for editor/batch tooling; a deliberately purple
stone or red crystal sample fails it (mutation-tested).

## 3. Environmental animation (restrained)

Profiles in `EnvAnimation.All`; deterministic stepped sampling
(profile Hz, HD-pixel-snapped offsets, FNV phase from stable id —
neighbours desynchronise, same prop same phase every session).
Motion never competes with telegraphs: sway ≤0.6° about the
**foot pivot** (base planted, contact shadow valid), crystal
scale ≤±1.2%, alpha swings ≤0.45 (most ≤0.18), periods ≥0.9s.

| Kind | Period / update | Motion | Colour rule |
|---|---|---|---|
| FoliageSway | 3.2s / 12Hz | ±0.6° rotation about foot pivot, no base offset | Living green; authored `*_sway` frames own their prop instead (never both) |
| WaterShimmer | 2.4s / 8Hz | Alpha 0.82–1.0 (splash/ford/puddle sprites) | Desaturated blue-grey; vivid navy stays church-only |
| TorchFlicker | 0.9s / 12Hz, 2 harmonics | Scale ±3%, alpha 0.85–1.0 | Warm amber 25–45°; never telegraph coral/red |
| CrystalPulse | 2.8s / 10Hz | Scale ±1.2%, alpha 0.92–1.0 | White only; hue never shifts |
| CorruptionPulse | 4.6s / 6Hz | Scale ±0.8%, alpha 0.78–0.92 | Black-violet, slower+dimmer than crystal so rhythms never read alike |
| DustMotes | 6s / 10Hz | Drift ≤0.03u, alpha 0.55–0.9 | Warm pale; existing `ambient_dust_hd` frames |
| FallingLeaves | 5s / 10Hz | Drift ≤0.05u, alpha 0.7–1.0 | Green/amber; existing `ambient_leaves_hd` |
| Steam | 3.6s / 8Hz | Drift ≤0.02u, scale ±2% | Pale neutral; existing `ambient_steam_hd` |

**Wiring:** `EnvAnimationView` self-installs after scene load when
`CandidateIntegrationView` is present (no bootstrap/scene edits),
scans every 2s for streamed-in props, and drives only the strict
`EnvAnimation.Classify` allow-list (ambient_*, grass/bush/tree,
white crystal, corruption, torch/hearth, water/ford) — cast,
enemies, UI and telegraphs can never match. Existing ambient
frame-swap stays owned by `CandidateIntegrationView`; this layer
adds governed transform/alpha only and spawns **no particles**.
`Register(renderer, kind, stableId)` is the explicit API for
future authored placement. External alpha changes (night pool
grade) are adopted, not fought.

**Sorting-safe:** the view never writes `sortingOrder`/
`sortingLayer`; foot-Y order from `IsoMath.SortingOrder` is
preserved exactly, base transform/alpha restore on disable.

**Perf budget:** env particles are a sub-budget of
`PerformanceBudgets` — `MaxEnvParticles = 120` of the 300 normal
cap (peak 500 is never env's), per-emitter ≤12 (global cap 100),
worst-case all-kinds-maxed = 120 exactly (dust 12×4 + leaves
10×4 + steam 8×4; transform-only kinds cost 0). Admission refuses
env before gameplay feedback and shrinks with
`QualityLadder.CosmeticParticleCap` (env ≤40% of cosmetic cap:
120 → 60 → 30). Driver cap 96 renderers, updates stepped at
6–12Hz per kind, zero steady-state allocation in sampling.

## 4. Adding a prop / emitter

1. Declare its material; author inside the ramp/hue/texture rule.
2. Run `python3 Tools/validate_material_env.py` (add the sprite to
   `SAMPLES` if it is a new representative) and the self-tests.
3. For motion, name it inside the `Classify` allow-list or call
   `Register` explicitly; check the emitter fits
   `AdmitEnvEmitter` at the lowest quality step.
4. Candidate until independent QC (consistency + measured rubric
   + in-engine playtest, device where applicable) promotes it.

**Measured note (2026-12-26):** `white_crystal_cluster_hd.png`
passes purple/red caps (0.000% / 0.000%) but is only 10.9%
crystal-white whole-sprite with 7.2% vivid-navy-classified
blue-grey rock shading — inside the 10% cap, flagged for QC
visual read (does the base read navy/church at game size?).
The pure crystal sprite `prop_white_crystal_cluster.png` measures
87.9% white, 0% purple/red/navy.
