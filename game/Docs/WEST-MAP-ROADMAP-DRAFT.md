# West map — roadmap/STATE update DRAFT (integrator applies)

Status: **draft only, ticket C.** This file edits nothing. The integrator
applies the exact lines below to handoff doc 06
(`~/workspace/eclipsia-handoff-review/Eclipsia_Agent_Handoff/docs/06_ROADMAP_AND_ACCEPTANCE.md`)
**first**, then mirrors to `~/workspace/ruinlight-design/roadmap.md`
(doc 06 wins on conflict), then PROGRESS/CHANGELOG. Ticket C deliberately
did not edit doc 06, the mirror, PROGRESS or CHANGELOG — parallel edits
collide.

Facts the lines must stay truthful to: West master list + preview are
greybox/placeholder planning artifacts; `WestMapLevel.cs` was not authored
yet when ticket C ran, so new-zone/POI coordinates are schematic pending
authoring; Gate 1A zones/props in the preview are real authored data;
nothing is production art, a Unity screenshot, playtested, published, or
an APK; no dialogue drafted; neither 1A-Greybox nor 1A-Production passes
because of this ticket.

## 1. STATE digest — insert as a new bullet

Anchor: in `## STATE digest (...)`, after the
`- **Ticket D docs/GitHub prep (2026-12-26):**` bullet (or after the
latest ticket bullet if more have landed; keep chronological order).

Exact lines to insert:

```markdown
- **Ticket C West map master list (2026-12-26):** Burgess master list for
  the West region landed as planning/greybox artifacts only —
  `~/workspace/Eclipsia/Docs/WEST-MAP.md` (subregion + location tables
  with stable `west_*` IDs, 32 u cells, routes, POI-density/travel-time
  estimates at run 5.2 u/s, scope ledger, directory) and preview
  `~/workspace/your_files/west-map/west-map-greybox-preview.png`
  (1920×1280, PIL diagram via `Tools/render_west_map_preview.py`;
  PLACEHOLDER, not production art, not a Unity screenshot). Canon anchors
  held: Aldenmere ruined capital (approach only Ch.1; Gate-Widow = Ch.2
  boss), Briarford (Sister Alba, first meal), Millow (Tomas Reed),
  Veywatch Post (Captain Vey), first sanctuary + remnant boss in the
  Western Awakening Battlefield. `WestMapLevel.cs` was not authored yet
  when ticket C ran: the eight new zones (`banner_road`, `briarford`,
  `millow`, `veywatch`, `aldenmere_approach`, `graves`,
  `corruption_front`, `west_wilds`) and West POIs are SCHEMATIC
  coordinates pending authoring (integrator reconciles WEST-MAP.md +
  re-renders preview in the same change); Gate 1A zones/props drawn are
  real authored data. Scope ledger: West settlements 4/4 (full — no new
  named West settlement without a cut/merge decision), sanctuaries 3/3
  planned (1 authored; roadside + Aldenmere-approach are proposals,
  unlock chapters TBD under per-chapter caps), side quests 2 West of 10
  total (full). Density finding: 128×128 u bounds = ~24.6 s straight
  crossing at run speed, settlement legs ~8–21 s — dense/small vs the
  ~30 s POI rule; final West map size is an OPEN decision before
  production art batching. No dialogue drafted, no publish/APK, neither
  1A sub-gate advanced by this ticket.
```

## 2. C1 chapter section — append one bullet

Anchor: `#### C1 — Chapter 1 — Ashes of the West (West)`, after the
`- **Acceptance:**` bullet.

Exact line to insert:

```markdown
- **Map:** West Burgess master list `Docs/WEST-MAP.md` + greybox preview (ticket C, placeholder/schematic pending `WestMapLevel.cs` authoring); Ch.1 scope stays the Western Awakening Battlefield slice — Briarford/Millow/Veywatch/Aldenmere-approach rows are planning only until their tickets author them, Aldenmere approach only (gate sealed), Gate-Widow is C2.
```

## 3. C2 chapter section — append one bullet

Anchor: `#### C2 — Chapter 2 — The Marble Ruin (West)`, after the
`- **Acceptance:**` bullet.

Exact line to insert:

```markdown
- **Map:** Aldenmere gate wiring (opening flag, sealed-gate read in Ch.1, Gate-Widow arena side-of-gate) and sanctuary 03 (Aldenmere-approach, proposal) are decided/authored in the C2 map ticket against `Docs/WEST-MAP.md` open decisions 2–3; final West map size (open decision 1) must be settled before C2 production art batching.
```

## 4. Mirror (`~/workspace/ruinlight-design/roadmap.md`)

Apply §1–§3 to the mirror's corresponding STATE/C1/C2 sections **after**
doc 06, verbatim. If the mirror has no STATE digest, insert the §1 bullet
under its current-status heading and note `mirrors doc 06 STATE digest
2026-12-26 (ticket C)`; do not fork wording between the two files.

## 5. PROGRESS / CHANGELOG suggested lines (integrator-owned)

```markdown
- 2026-12-26 ticket C: West map Burgess master list (Docs/WEST-MAP.md) +
  schematic greybox preview PNG + renderer (Tools/render_west_map_preview.py).
  Placeholder/planning only; WestMapLevel.cs pending authoring, integrator
  reconciles coordinates; no dialogue, no publish/APK, no gate advanced.
```

## 6. Integrator checklist

- [ ] Confirm whether `WestMapLevel.cs` has landed; if yes, reconcile
      WEST-MAP.md schematic values + re-run preview (mode=AUTHORED)
      **before** applying §1, and amend the §1 bullet's schematic sentence
      to name the authored file instead.
- [ ] Apply §1–§3 to doc 06, then §4 mirror; verify no other STATE claims
      changed (gate status, proof numbers untouched).
- [ ] Add §5 line to PROGRESS/CHANGELOG.
- [ ] Surface open decisions 1–3 (map size, sanctuary count, gate wiring)
      to coordinator/Neonyne at the next gate review; do not resolve them
      inside a docs edit.
