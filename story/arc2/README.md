> **SUPERSEDED — history only (2026-12-26 ticket D).** This pack was
> authored for the old Ruinlight §22 / 15-chapter outline and contradicts
> current canon (gdd §23–§26: 12-chapter working outline Arcs I 1–4 /
> II 5–8 / III 9–12, Nia dies end of Ch.3, Aevon created Elyra revealed
> only in the finale, Elyra production v3 colder/less-gold, white crystals; A3 porcelain-mourner superseded). Do not
> author, gate, or build from this pack; stable IDs are retained as
> history/tombstones only. Current story: `docs/02_STORY_BIBLE.md`,
> `story/chapter-outlines-detail.md`, gdd-canon §23–§26.

# Ruinlight — Arc II Content Pack (Chapters 6–10, "Revelation")

Data-driven content pack. JSON only; no game code. Canon source:
`~/workspace/ruinlight-design/gdd-canon.md`, especially §22 working-canon
proposals (user-authorised 2026-12-25). Confirmed canon wins on conflict;
everything here is a proposal Neonyne may revise.

## Files

| File | Contents |
|---|---|
| `manifest.json` | Pack metadata, global rules (scaling, death, elements, rewards), arc entry/exit state |
| `chapters.json` | Chapter beats 6–10, unlocks, exit states |
| `regions.json` | East → North → return West → church lands route, region graph, gates, inhabitants, affinities |
| `church_investigation.json` | Clue-chain nodes (prerequisites/reveals), church factions, previous leader / successor / Maren records |
| `bosses.json` | 5 main bosses incl. Ch.10 previous-leader multi-phase finale |
| `memories.json` | Major memories: Stoneheart Guard (6), Frostveil (7), Tidebound Recall (8), Eclipse Requiem + name Aurelith (9), leader's creed (10) |
| `sanctuaries.json` | 8 sanctuaries, corrupted/cleanse states, rest anti-farm + death rules |
| `dungeons.json` | 5 procedural dungeon profiles (room pools, depth bands, scaling, rewards) |
| `optional_bosses.json` | 5 optional bosses, warnings, element requirements, unique rewards |

## Canon guardrails baked in

- **Everything scales** with Elyra (`effective_level = mira_level + level_offset`);
  no fixed levels anywhere, optional bosses included.
- Elements: Radiance, Verdance, Tide, Stone (Protectors) / Ember, Storm,
  Frost, Void (Purists). Corruption is not an element.
- Nia is already dead (Ch.2); Arc II carries grief beats, never a resurrection.
- Maren Holt joined the church (Arc I), **disappears in Ch.7**; her partially
  corrupted return, lie and confession belong to Arc III Ch.11 — Ch.10 only
  plants the alive-and-changed hook.
- Previous leader: divine-enhanced human, identity hidden, **killed Ch.10**,
  enhancements revealed across 3 phases. Successor: woman in her 30s, secret
  saboteur and ally, takes power, never tells Elyra to kill Aevon.
- Leader/successor **names are `null`** — undecided in canon (§22.2).
- Elyra's creator stays unknown; Aevon concealed her, not confirmed creator.
- Rewards are crystal skills/abilities/upgrades/materials only — no gear.
- Death always returns to the last sanctuary; bosses stay defeated.

## Route (reconciled 2026-12-26)

Region-unlock order for the whole game (§22.6): **West → South → East →
North → Center**. Arc I ends in the South (Ch.4–5), so this pack runs
East (Ch.6, Fortresses of Stone) → North (Ch.7, Frozen Archive) →
North/East inland-sea shore (Ch.8) → return West (Ch.9, grave visit /
Eclipse Memory) → church lands (Ch.10, Hollow Choir); Arc III then
revisits North/East (Ch.11–12) before the Center (Ch.13–15). The return
West and church lands are revisits, not new region unlocks.

Superseded: this pack was originally authored on an assigned
**South → East** route (Ch.6–7 South, Ch.8–9 East), which conflicted
with Arc I ending in the South and with §22.6. Region ids were remapped
(`east_foothill_valleys`, `east_valley_fortresses`,
`north_frozen_archive`, `north_east_inland_sea`,
`west_grave_battlefield`, `church_stronghold_hollow_choir`);
boss/memory/investigation/sanctuary/dungeon ids and
ability/memory/boss chapter placement are unchanged.

## Validation

All JSON parsed and cross-references checked (chapter↔boss/memory/
sanctuary/dungeon/optional-boss/investigation ids, region graph, clue
prerequisites acyclic and chapter-ordered). Re-run with any JSON parser;
ids are stable and unique per file.
