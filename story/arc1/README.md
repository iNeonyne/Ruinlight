> **SUPERSEDED — history only (2026-12-26 ticket D).** This pack was
> authored for the old Ruinlight §22 / 15-chapter outline and contradicts
> current canon (gdd §23–§26: 12-chapter working outline Arcs I 1–4 /
> II 5–8 / III 9–12, Nia dies end of Ch.3, Aevon created Elyra revealed
> only in the finale, Elyra production v3 colder/less-gold, white crystals; A3 porcelain-mourner superseded). Do not
> author, gate, or build from this pack; stable IDs are retained as
> history/tombstones only. Current story: `docs/02_STORY_BIBLE.md`,
> `story/chapter-outlines-detail.md`, gdd-canon §23–§26.

# Ruinlight — Arc I Content Pack (Chapters 1–5: Awakening)

Data-driven content pack for Arc I only. Source of truth for canon:
`~/workspace/ruinlight-design/gdd-canon.md` (confirmed canon + §22
user-authorised working-canon proposals, 2026-12-25). This pack does not
edit game code, roadmap, framework, or other phases, and is not published.

**Status labels used everywhere**

- Canon / §22 working-canon proposal — Elyra (kept name), original name
  Aurelith (withheld until Ch.9), Nia, Maren Holt, Supreme God Aevon
  (**not** Elyra's creator), the 8 elements, Dawnbrand Arc / Cinder Halo /
  Umbral Lance / Eclipse Requiem, Corruption Severance, Stormstep, chapter
  titles/beats. Revisable by Neonyne; not original Q answers.
- `content_proposal` — new place/enemy/boss/NPC/quest names invented for
  this pack. **Not canon** until approved. IDs are stable even if names change.
- Placeholder tuning — every number is data to tune, not final balance.

## Files

| File | Contents |
|---|---|
| `manifest.json` | Index, ID conventions, canon invariants, consumption rules |
| `chapters.json` | 5 chapters, beats, entry/exit conditions, unlocks, withheld reveals |
| `quests.json` | 18 main + 8 side/optional quests, objectives, prerequisites, rewards |
| `regions_areas.json` | West (Ch.1–3) + South (Ch.4–5): 14 areas, map fragments, gates |
| `characters.json` | Elyra / Nia / Maren Holt + proposal NPCs, per-chapter states |
| `encounters.json` | 16 authored encounter groups, triggers, respawn/rare eligibility |
| `enemies_bestiary.json` | 12 enemy types, hit-to-reveal analysis, bestiary shape, rare variants |
| `sanctuaries.json` | 7 sanctuaries, functions, cleansing, death/respawn rules |
| `bosses.json` | 5 main + 2 optional bosses, phases, scaling offsets, rewards |
| `memories_unlocks.json` | Memories, skill/major-ability timeline, combo routes |
| `items_materials.json` | Crystal/repair/upgrade materials incl. 12 rare-variant unique materials |
| `scaling_tuning.json` | Everything-scales bands, rare/analysis/anti-farm placeholders |
| `west_slice.json` | Bounded Chapter 1 Western demo slice + acceptance criteria |

## Arc I at a glance

| Ch | Title (§22 proposal) | Region | Unlock | Boss | Key beat |
|---|---|---|---|---|---|
| 1 | Ashes of the West | West battlefield/village | **Dawnbrand Arc** (Radiance greatblade) | Battlefield Remnant | Wakes; Nia names her **Elyra**; Maren Holt; first sanctuary |
| 2 | The Marble Ruin | West ruined capital | **Cinder Halo** (Ember shard-ring) | Capital Warden | **Nia sacrifices herself**; crystals destabilise; grave established |
| 3 | What the Dead Leave | West coast/shrine | **Corruption Severance** (major) | Shrine Warden | Forbidden texts: "ultimate divine weapon"; first corrupted sanctuary cleansed; church scouts; first optional dungeon |
| 4 | Kingdom of Dust | South badlands/forest | **Umbral Lance** (Void spear/bow) | Relic Guardian | Beastfolk; early corruption stabilised, **not reversed**; Maren leaves |
| 5 | The Ember Remnant | South abandoned kingdom | **Stormstep** (Storm major) | Divine remnant of Ashkar | Word Maren joined the religious organisation; revelation: *made to kill a god* (no further) |

Eclipse Requiem (ultimate) and the name Aurelith stay locked/withheld
until Chapter 9 — Arc I data must never grant or surface them.

## Canon rules baked into the data (do not "fix" these)

- Fixed authored story, no branching. Nia's death is unavoidable and must
  never read as player failure.
- Crystal shards are part of Elyra's body; each skill auto-forms its weapon
  form; no manual weapon switching, no fourth skill button, skill elements
  permanently fixed. Optional-boss abilities = combo finishers/variants.
- Three separate resources: per-skill cooldowns, crystal-repair energy,
  ultimate gauge (locked in Arc I).
- Corruption/the Outside is **not** an element; Void ≠ corruption. Full
  corruption irreversible; early corruption only slowed/stabilised.
- Sanctuaries: heal/repair/save/skill management/skill-tree reset/fast
  travel between discovered sanctuaries. Rest respawns regular enemies
  (anti-farm gated), never defeated bosses.
- Death → last sanctuary everywhere; dungeon progress lost, story/crystal/
  bestiary progress kept.
- Everything scales with Elyra's level within regional bands, including
  optional bosses (danger = level offset + mechanics + environment +
  warnings). Enemy levels displayed.
- Bestiary: hit-to-reveal analysis, fully-analysed weaknesses highlighted
  on the enemy, accessible **outside combat only**, locations = region +
  named spawn areas + conditions (no guaranteed pinpoints), no defeat counts.
- Rare variants: ~5% random replacement, stronger, subtle-but-readable
  glow/shape difference, **no marker of any kind**; dungeons deeper levels
  only, stronger with depth; extra XP + better materials + low-chance
  unique material (Q200 yes); never a progression farm gate.
- No conventional weapons/armour/gear rewards; levels + crystal progression.
- Aevon is not Elyra's creator; neither Protectors nor Purists are purely
  good/evil; major mysteries (creator, full purpose, battlefield history,
  Divine War, outside entity) are withheld per chapter in `chapters.json`.

## How to consume

- Every `id` / `*_id` is a foreign key into the file named in
  `manifest.json`; validate references at load and fail loudly on a miss.
- Durations in seconds (120 Hz combat tick direction); no frame-count timing.
- New content = new data entries with new IDs; never reuse a retired ID.
- Dungeon room/depth/reward profiles are separate data (canon §18.2);
  this pack only references the first dungeon and its deepest-room boss.

## Validation performed

All 12 JSON files parse; cross-references checked programmatically
(chapters→quests/bosses/sanctuaries/areas/unlocks, quests→areas/targets/
rewards, encounters→enemies/areas, bosses→areas/memories, sanctuaries→
areas, enemies→spawn areas/unique materials, west slice→all referenced
IDs); every enemy is weak to at least one element obtainable by its first
chapter; prerequisite graph is acyclic; counts verified. See the delivery
report for exact output. Re-run equivalent checks after any edit.

## Open risks / needs Neonyne

1. All `content_proposal` names (areas, enemies, bosses, NPCs, materials)
   need approval or replacement before player-facing lock.
2. Placeholder tuning (level bands West 1–15 / South 10–24, boss offsets
   +2…+5, rare 5%, unique drop 8%, analysis thresholds, anti-farm timers)
   needs playtest tuning; South band overlap with West is intentional so
   backtracking stays scaled, but verify it feels right.
3. Skill-tree nodes, dungeon profiles, dialogue text, and exact combo
   finisher for the optional Vault Keeper are referenced, not authored here.
4. Ch.4 early-corruption subject (elder vs child) and Ch.2 sacrifice
   staging need a tone pass — canon beats, proposal staging.
5. Church leader/successor names remain undecided in canon and are
   deliberately absent from Arc I.
