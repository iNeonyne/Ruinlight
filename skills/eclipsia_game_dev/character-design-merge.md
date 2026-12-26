# Character design — selective merge (2026-12-26)

Own wording, gaps only. Sources/licences in `THIRD_PARTY.md`.
Elyra is locked; cast consistency rules in `SKILL.md` Art consistency
win every conflict. No gacha, rarity, banners, skins-for-sale,
sexualised splash framing, or named-character/artist imitation.

## Brief before drawing

- One-line brief first: role in story/combat, age read, species,
  region/faction, personality in three words, what the player must
  recognise at phone size in 0.7 s. Design serves that read, not
  decoration.
- Separate identity (fixed), pose (variable) and presentation
  (background/frame) decisions. Never let a dramatic pose or
  background hide a weak identity; approve identity in a plain
  standing view first.
- Explicit constraint list per character: must-have anchors,
  must-not (Elyra: no elf ears, no blue/teal, no witch hat),
  allowed variation. Check generated/concept candidates against
  the list item by item, not by overall vibe.

## Silhouette and shape language

- Black-fill test: silhouette alone must identify the character
  inside the cast. If two cast members share a silhouette, change
  hair mass, shoulder line, skirt/cape shape, prop or stance —
  not colour alone.
- Shape language is a starting bias, not a label: rounded reads
  softer, squared reads sturdy, pointed reads dangerous. Mix one
  contrasting shape so characters are not one-note (Elyra: soft
  twin-tails (superseded A3/porcelain design, not v3) + sharp white shards).
- Explore silhouettes cheaply (small thumbnails, black only)
  before costume detail; pick by lineup distinctness, then add
  internal detail. Detail that disappears at 48×72 is portrait
  detail — keep it off the sprite or simplify to a cluster.
- Costume architecture: 2–3 large readable masses (hair, torso,
  skirt/cape), one signature accessory, materials told apart by
  value/pattern, not tiny filigree. Asymmetry is an identity cue;
  record its side and never mirror it away.

## Cast lineup gate

- Lineup sheet before production: whole cast same scale, same
  ground row, neutral pose, on white + dark + battlefield.
  Check height ladder, head size, palette collisions (two
  characters owning the same accent colour), silhouette twins.
- Each major character owns one accent + one silhouette cue no
  one else uses. Region/faction shared motifs (banner navy,
  forge orange) sit under personal accents, never replace them.
- Species read must survive sprite size: ears/horns/tail/wing
  mass in silhouette, not face detail. Minorities keep personal
  design; region palette never becomes a species uniform.

## Sheets that lock identity

- Identity sheet = existing five anchors plus: expression set
  (neutral + 4 story-true expressions, face-module swaps only),
  turnaround S/E/N/W approved before diagonals, costume layer
  breakdown (what is body, cloth, armour, separate rig/VFX),
  do/don't pairs for the two most likely drift errors.
- Portrait, concept and sprite derive from the identity sheet,
  never from each other in a chain. A portrait may add detail;
  it may not move anchors, recolour ramps or change proportions.
- Anatomy integrity pass on concept art before approval: hands,
  joints, leg separation, hair/shoulder clearance, prop grip,
  floating parts explained (shards are rig, not errors).
  Reject pretty-but-broken candidates; do not paint over them
  into production.

## Sprite-character contract

- State the visual contract before building: cell, visible
  height, ground/foot row, directions, outline policy, palette
  ramps, two identity cues that must read in every direction.
- Block head/torso/pelvis/arms/feet in silhouette, front and
  profile on the same ground row; resolve head size, stance and
  shoulder attachment before face/hair clusters.
- Face/hair as named clusters with fixed coordinates; expressions
  swap the face module, hair mass stays. Back view: no face,
  hair/cloth carry identity.
- One construction source per character (parts/cels/mannequin);
  variants (Maren post-corruption arm) are a documented delta on
  the same construction, with before/after lineup proof.
- Golden-frame check: pin approved idle S/SE frames; any batch
  that changes them without a version bump fails review.

## Approval flow

Concept picture → Neonyne verdict → identity sheet → cardinal
turnaround → lineup gate → production batch → cast side-by-side
+ POCO-size proof. Skipping a gate because a single image looks
good is how cast drift happened before; do not repeat it.
