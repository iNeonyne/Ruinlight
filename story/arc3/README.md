> **SUPERSEDED — history only (2026-12-26 ticket D).** This pack was
> authored for the old Ruinlight §22 / 15-chapter outline and contradicts
> current canon (gdd §23–§26: 12-chapter working outline Arcs I 1–4 /
> II 5–8 / III 9–12, Nia dies end of Ch.3, Aevon created Elyra revealed
> only in the finale, Elyra production v3 colder/less-gold, white crystals; A3 porcelain-mourner superseded). Do not
> author, gate, or build from this pack; stable IDs are retained as
> history/tombstones only. Current story: `docs/02_STORY_BIBLE.md`,
> `story/chapter-outlines-detail.md`, gdd-canon §23–§26.

# Ruinlight — Arc III Content Pack: Truth (Chapters 11–15 + Ending)

Data-driven content definitions only. No game code, roadmap, framework, or
other-phase content is touched by this pack.

**Source of truth:** `~/workspace/ruinlight-design/gdd-canon.md` §15 (final
boss/ending) and §22 (user-authorised working-canon proposals, 2026-12-25:
names Elyra/Aurelith/Nia/Maren Holt/Aevon, gods/domains, 8 elements, exact
skills/major abilities, chapter beats). Working canon is revisable by Neonyne
and is not original Q/World-Q answers. Confirmed canon wins on any conflict.

## Files

| File | Contents |
|---|---|
| `manifest.json` | Pack index, canon guardrails, tuning note |
| `chapters.json` | Ch.11–15 beats and route, gates, sanctuary beats, chapter-end flags |
| `final-boss.json` | Aevon corrupted-corpse boss: 3 phases, entity control, consciousness fragments, defeat handoff |
| `ending.json` | Aevon's last words, final decision, corruption resolution, power loss, epilogue + ending flags |
| `memories-abilities.json` | Arc III memories, Aegis Bloom (Ch.11), carried kit, post-ending ability state |

## Route (per §22.6)

North/East revisited (Ch.11 *When the Sky Tore* — rift catastrophe, Maren
returns partially corrupted, lies, confesses corruption's outside origin;
**Aegis Bloom**) → East (Ch.12 *The Dragon's Terms* — negotiated dragon
alliance; Divine War truth; Aevon's sacrifice; Center approach opens) →
Center (Ch.13 *Capital of Ruin* — ruined divine capital; hidden capability
revealed; entity begins to notice her) → Center (Ch.14 *The Corpse of God* —
entity manifests through Aevon's corpse; last sanctuaries; she chooses her
purpose freely) → Center → epilogue (Ch.15 *Ruinlight* — final boss, ending).

## Canon guardrails encoded in the data

- **Creator unknown.** Aevon is **not** confirmed as Elyra's creator;
  `truth.aevon_created_mira` / `truth.creator_identified` are listed under
  `flags_never_set`. Aevon knew of her capability and concealed her — that is
  all.
- **Entity controls the corpse;** fragments of Aevon's consciousness remain
  trapped. Combat defeats the entity's control; the kill afterwards is a
  fixed authored story decision (no player branching), done **to protect the
  world, not out of obedience**.
- **Entity pushed back beyond reality, not necessarily destroyed;** Aevon
  warns it may return. `entity.destroyed` is never set.
- **Power loss is total:** remaining crystal power absorbs/destroys the
  world's corruption, consuming the divine energy sustaining her abilities;
  crystals disappear; she becomes an ordinary android and feels relief.
  Full corruption already completed in others is never reversed.
- **Epilogue:** travels alone beyond the kingdoms, quiet life, helps people,
  forms friendships, own purpose, **keeps Nia-given name Elyra** (tribute,
  after learning original name Aurelith). Church successor remains in power.
  **No post-credits scene** — the game ends as her journey begins.
- Corruption/the Outside is **not an element** (Void ≠ corruption). Skills keep
  fixed elements; Aegis Bloom is a major ability, never a fourth button.
  Repair energy / skill cooldowns / ultimate gauge stay separate; ultimate
  self-damage is balanced, capped, never lethal.
- Everything scales, including the final boss (danger = level offset data +
  mechanics + environment). Death returns her to the last sanctuary; story,
  crystal and bestiary progress are kept; defeated bosses stay defeated.

## Tuning note

All numbers (phase thresholds, level offsets) are tuning placeholders in
data, not canon, and are marked as such in the JSON.
