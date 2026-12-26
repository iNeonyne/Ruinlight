# Eclipsia — Decisions Needed

Live list. Only genuinely open decisions; locked decisions live in `gdd-canon.md`,
`framework.md`, `roadmap.md`. Updated 2026-12-26. **Latest delegated
canon/working outline: gdd §23 (lore fix-all) + §24 (story fix-all 12) —
12-chapter outline Arcs I 1–4 / II 5–8 / III 9–12, finale Ch.12; they win
over conflicting entries below. Live list synced to §23/§24 2026-12-26.**

## Open

## Open — mechanics difficulty presets (decision note, 2026-12-26)

- **Status: OPEN / Unresolved — needs Neonyne approval.** Proposal
  (mechanics-plan §5/§11.4): Story / Standard / Relentless presets as
  slider bundles; assists never lock story or rewards; no hidden
  rubber-banding. The other §11 mechanics decisions were applied
  2026-12-26 (repair-energy healing, neutral basic shards, level cap
  50, free sanctuary respec, time-only death penalty, ult Ch.8);
  difficulty was explicitly **not** in that applied set.
- **Why a note was needed:** gdd §5.7 and doc 03 listed presets
  alongside applied decisions ("adopted as working direction"),
  while the proposal and doc 06 STATE say still open / not canon.
  Ticket D reconciled the wording to OPEN everywhere; no decision
  was taken by agents.
- **Options for Neonyne (one-by-one, at a gate with playtest feel):**
  approve presets as proposed; approve principles only (assists
  never lock story/rewards, no rubber-banding) and defer preset
  names/numbers; or reject presets in favour of a single tuned
  difficulty + granular assists. Until then: build/tune the single
  Standard baseline, keep numbers data-driven so presets remain
  possible, and do not ship preset UI or claim difficulty options.
- **Parallel implementation observed (2026-12-26, Ticket B):**
  `Assets/Core/Difficulty/DifficultyPresets.cs` landed in
  `~/workspace/Eclipsia` during this docs ticket (Story / Standard /
  **Hard** + Custom sliders; assists never lock story/rewards, no
  hidden dynamic difficulty, balance tuned at Standard). That is
  proposal-in-code, **not** Neonyne approval and not canon; it also
  renames Relentless→Hard. It was deliberately **not** included in
  Ticket D's docs-only GitHub push (WIP parallel code). Coordinator/
  Neonyne verdict still needed on: presets at all, Hard vs
  Relentless naming, and whether Ticket B's numbers become the
  approved bundles. Until then the OPEN status above stands.

- 2026-12-26 story completion (delegated, gdd §25): **story done as authored outline, no dialogue drafts (Neonyne). Bosses Ch.2 Gate-Widow, Ch.4 Thornmother (lives scarred), Ch.6 Drowned Counterweight, Ch.8 no boss/Echo trial; Corvin lives confined, Vey lives road-warden; naming staging Ch.1; Ashwing grave-wyvern killer, optional Ch.9 return; Ch.11 verbs serve-then-open; staging slots closed; blind voice test 26/34 (76.5%, gods 16/16, watch Pip/Sol/Jun, retest with functions before dialogue). Remaining: deliberate mysteries (entity origin/return, Seraphine form/motive) + production detail. Roadmap doc06+mirror synced. No building.**

- **Selective kit merge settled 2026-12-26** — process/quality/level grafts merged; kit canon/hybrid-3D/Phase 0 not imported. Accessibility defaults remain open (see handoff doc 07 item 9; judge on POCO).

1. **Final Chapter 1 dialogue (later, not demo)** — Neonyne decided
   2026-12-26 to keep placeholder dialogue for the demo. Chapter 1 draft v2
   (`content/chapter1-ashes-of-the-west-draft.md`) stays a draft: lore may
   change, it is not locked canon/final dialogue, and its dialogue must not
   be integrated into the demo yet. Still open then: exact Elyra name-origin
   scene/reason/line (canon structure: Nia gives the name, Elyra keeps it
   and chooses it again at Nia's grave, Ch.9 quiet prologue, gdd §24.3;
   original name Aurelith decided).
2. **Opening sequence** — Playable immediately on awakening, or a short authored
   intro before control? Length and skippability.
3. **Dialogue presentation** — Confirm portrait + dialogue box as primary
   (portraits/UI exist), vs in-world speech, vs combination.
4. **Sanctuary flow** — Confirm demo presentation of rest / heal / crystal repair /
   save / skill reset / fast travel at the first sanctuary.
5. **Boss remnant phases** — Corrupted battlefield remnant: phase count, attack
   set, telegraphs, stagger/recovery beats for the demo fight.
6. **Dawnbrand tutorial** — Trigger settled 2026-12-26 (below):
   sanctuary/relic/remnant resonance. Still open: exact resonance
   source, unlock presentation, first-use teaching (prompt/forced/free).
7. **Layout pacing** — Battlefield route length/density before the boss: encounter
   count, sanctuary placement, exploration detours.
8. **Audio/accessibility after POCO** — Judge synthesized loops/SFX balance on
   device first; then accessibility pass (telegraph colour safety, text size,
   shake/flash toggles).

## Story decisions in progress (one-by-one, 2026-12-26)

- **Exodus small details fleshed out (delegated, 2026-12-26; canon
  §7.2.1):** shared mixed daily life in Threnos/Center (districts,
  markets, mixed families/guilds, pantheon festival meals; not a utopia);
  exodus in waves along the four old shared roads, waystations becoming
  villages/sanctuaries; why each people mostly chose its region (humans
  West farmland/coast, beastfolk South clan hunting grounds, dwarves and
  dragons East mountains, elves North forest/archive, artificial beings
  scattered by household choice, mixed families everywhere and left in
  the Center); capital founding as refuge-to-capital over generations
  (Aldenmere marble copy of Threnos, Kharum neutral gathering ground,
  Karadun guild terraces/dragon terms, Lirathen archive-first); war
  causes (land/water/mines/tolls/relics/gods, no accepted arbiter);
  contradictory regional blame myths, none true and none confirming
  Aevon's act, what remains in Threnos, or Elyra's creation (finale-only);
  church's practical pantheon exodus role (registers, burials, waystation
  kitchens, truces; later censorship/authority); old shared roads/bridges
  built by mixed crews; ending return as memorial/garden, pilgrims,
  mixed families, and one repaired road/bridge — not a restored empire.
  Concentrations remain never exclusive. Exact routes/sites/dates remain
  open. No building.

- **Chapter 1 draft flagged for Exodus + gods-scattered rework (2026-12-26; flags/notes only):** `content/chapter1-ashes-of-the-west-draft.md` stays a draft, placeholder dialogue stays in the demo, no dialogue integrated/rewritten yet. Flags added: Exodus/gods-scattering as hints/folklore/contradictory blame myths only, no early reveal of Aevon's sacrifice/trapped consciousness, the entity, or Elyra's creator (finale-only); ruined capital = post-exodus Aldenmere (West), not Threnos/Center; concentrations never exclusive; gods once under Aevon then separate ways, individual stances, Protector/Purist as philosophies not blocs, pantheon church never monolithic; sanctuary as exodus-waystation hint; Dawnbrand via sanctuary/relic/remnant resonance (Scene 6 rewrite, Cinder Halo Ch.2 keeps protecting-Nia); respawn lines non-canon, to cut. Q1–Q34 unchanged. Exact routes/sites/dates, gods' duties under Aevon, departure order/timing, and any succession attempt remain open. No building/docs refresh.

- 2026-12-26 delegated surprise cast (Neonyne: "You make all the character spice me"): **South Runa/Old Fen/Pip; East Branka/Kaizhar/Master Odo; North Letha/Soren/Mother Yara; Center Jun/Sol/Warden Asha; successor Selene, previous leader Father Corvin, entity unnamed. Total named ≈30. Production scope superseded by gdd §24.10: speaking cast core five + Alba, Vey, Runa, Pip, Branka, Kaizhar, Letha, Jun/Sol (+gods shrine/voice); Tomas, Old Fen, Master Odo, Soren, Mother Yara, Warden Asha demoted one-scene (names/lore retained, merged functions §24.10).** No building/art.


- **No hard chapter limit** (Neonyne, 2026-12-26): Muse is free to
  change chapter count/structure as the story needs. Current working
  outline (delegated fix-all, gdd §23–§24): **12 chapters / 3 arcs
  (I 1–4, II 5–8, III 9–12), finale Ch.12** — supersedes the earlier
  15-chapter outline; still not locked canon.

- **Names confirmed: Nia, Maren Holt, Aevon** (Neonyne, 2026-12-26):
  keep all three; Aevon is the Supreme God. No longer working-name
  proposals.

- **Maren only suspects Elyra's identity** (Neonyne, 2026-12-26):
  forbidden texts make him suspect she is the ultimate divine weapon,
  but he is not certain and does not lie about knowing.
  **Q22 as narrowed by gdd §23.1: Ch.3 Captain Vey/scouts accuse
  Elyra as "divine weapon/abomination" under orders — accusation she
  can doubt, not confirmation; Maren privately confirms his suspicion
  for himself only (suspicion only, not creator/motive) and says
  nothing.** Creator/motive confirmed only Ch.12 finale, told by Aevon.

- **Species concentrations are real but never exclusive** (delegated
  decision, 2026-12-26; Neonyne: “You decide for me”): North elves,
  South beastfolk, East dwarves, West humans, Center mixed. Minorities
  and dissenting communities exist everywhere; first encounter ≠ homeland;
  dragons' Eastern mountain concentration is the confirmed exception.
- **Original mixed capital and exodus** (Neonyne, 2026-12-26): the races
  originally lived together in the Center, in and around **Threnos**, the
  original mixed capital. After **Aevon's sacrifice and death** they fled
  outward and built the post-exodus regional capitals **Aldenmere** (West),
  **Kharum** (South), **Karadun** (East), and **Lirathen** (North), then
  fought wars over **land, resources, blame, and the gods**. Present
  concentrations are a result of that exodus/resettlement, not primordial
  exclusive homelands; minorities remain in every region and mixed
  survivors remain in the Center. **Ring map:** Threnos/Center in the
  middle, the four regions and post-exodus capitals around it; exact
  sites/routes/borders remain open.

- **Creator: the Supreme God created Elyra** (Neonyne, 2026-12-26),
  superseding unknown-creator canon. **Motive: to protect the world
  from the outside entity** — a contingency weapon able to kill gods,
  free the trapped Supreme God, and absorb corruption. **Reveal:
  Elyra learns the Supreme God created her only in the finale (Ch.12, gdd §23–§24), told by the Supreme God themselves; earlier hints are allowed, but no confirmation before then (Neonyne, 2026-12-26).** Concealment/creation timing is private canon (gdd §23.4: built/sealed pre-trap under the West battlefield, wake = trap failing), never stated before the finale.
- **Nia dies at the end of Chapter 3** (2026-12-26; Neonyne delegated —
  "You decide for me" — Muse decided), superseding the Chapter 2 working
  outline. Ch.1 naming/ordinary life; Ch.2 Cinder Halo protection
  succeeds; Ch.3 church scouts/Maren suspicion pressure + more shared
  life. **Mechanism (Neonyne, 2026-12-26): Nia shields Elyra from a
  strong corrupted monster and dies, because Elyra has not regained all
  her power yet. Q23 (Neonyne, 2026-12-26): the monster is dragon-like,
  not necessarily a true dragon.** Still open: exact species/name/staging.
  Nia is Sister Alba's niece (Alba aunt/guardian); Maren, her mother's
  friend, escorts her home from a Millow herb run; one ordinary-life
  scene Ch.1–2 required (gdd §24.4). Severance cannot purge fast
  corruption in a living body (shown Ch.3, §24.2) — why she cannot be
  saved. Characters/story never reference respawning (meta constraint only).

- **Radiance goddess renamed Seraphine** (Neonyne, 2026-12-26), former
  working name Ilyra, to avoid collision with Elyra.
- **Artificial beings built by ancient humans** (Story Q27, Neonyne, 2026-12-26),
  now free people/families Elyra meets, living ordinary lives and showing
  her androids can have lives of their own. Not her
  siblings/predecessors/prototypes; distinct from her Aevon creation.
  Still open: their culture and whether they have their own civilization.
- **Supreme God is dead, consciousness trapped in their corpse**
  (Neonyne, 2026-12-26); the entity controls the corpse and the trapped
  consciousness anchors it there. Elyra's kill frees them/removes the
  anchor, then she absorbs corruption with remaining crystal power, and
  only then loses powers/crystals (ending order fixed). Timing/
  concealment is private canon (Q28 + gdd §23.4), finale-only reveal.
- **Outside entity is an intelligent predator wanting to
  consume/overwrite the world** (Neonyne, 2026-12-26), not a mindless
  force: it hunts, learns, can notice Elyra, and wants to make the
  world part of itself. **Q24 settled 2026-12-26: it first notices
  Elyra when Nia dies at the end of Chapter 3 and her crystals
  destabilise.** Why it hunts her settled Q25 A+C: she can kill gods/free Aevon AND she is a person, not prey.
- **Church worships all gods** (Neonyne, 2026-12-26): official doctrine
  is a pantheon church — not Supreme-God-only, and humanity replacing
  the gods is not official doctrine. The previous leader's human-control
  agenda is secret/personal. **Settled delegated Story Q30 (Muse
  decision, 2026-12-26): church split three ways over Elyra — protect
  (Selene), hunt (scouts/Captain Vey under orders), use her (Corvin
  loyalists, secret divine-power agenda); pantheon doctrine official.**
  Still open only: exact faction names/membership/strength and church
  influence over kingdoms.
- **Death→sanctuary respawn is gameplay only** (Neonyne, 2026-12-26):
  no in-story explanation; story/dialogue/characters must not reference
  respawning or death-return. Sanctuary heal/repair/save/rest functions
  remain in-world. Chapter 1 draft lines implying return-from-death are
  non-canon, to cut/rewrite.
- **Dawnbrand unlock changed** (Neonyne, 2026-12-26): Dawnbrand wakes
  via sanctuary/relic/remnant resonance in Ch.1, so it does not repeat
  Cinder Halo's protecting-Nia beat; Cinder Halo Ch.2 is Elyra's first
  protection choice for Nia. Chapter 1 draft Scene 6 flagged for
  rewrite. Still open: exact resonance source/staging/tutorial.
- **Maren is a man (he/him)** (Neonyne correction, 2026-12-26).
  Existing Maren sprite/portrait assets may need a visual redo to read
  male — flagged only, do not regenerate (building stopped).
- **Maren lives with a permanent visible cost** (Neonyne, 2026-12-26):
  **a corrupted arm/hand and the loss of his healing magic; he starts learning healing via plants/herbal medicine**; Maren is present in the epilogue. Cost stays
  visible/permanent, never a cure loophole. Cause (gdd §24.7): sealed
  Corvin reliquary's corrupted crystal fragment opened with his healing
  hand (traces Ch.6–7). Future post-corruption
  Maren sprite variant (corrupted arm/hand) flagged; no art/build now.

- **Church successor is a warm older-sister ally** (Neonyne,
  2026-12-26): genuinely protective of Elyra as a person, not merely
  political or because Elyra is useful to the church/world.
  Differentiate from Maren: Maren is intimate, fallible, and guilty;
  the successor is warm, steady, and protective without using her.
  Her name is **Selene** (settled); previous leader **Father Corvin**.
  Bounded knowledge (gdd §23.2): Selene = fragmentary prophecy belief
  only (no creator/motive/trapped consciousness/entity nature; vow
  withholds framing, never safety facts); Corvin = partial control
  records only.
- **Elyra learns to enjoy food/rest** (Neonyne, 2026-12-26): she can
  eat, drink, and rest, and learns to enjoy food and rest as part of
  becoming a person — not merely optional functions or bodily needs.
- **Nia shields Elyra and dies** (Neonyne, 2026-12-26): end of Ch.3,
  shielding Elyra from a strong corrupted dragon-like monster (Q23;
  not necessarily a true dragon) because Elyra has not regained all
  her power yet. Exact species/name/staging open.
- **Elyra after the ending** (Neonyne, 2026-12-26): her powers/crystals
  are gone, she keeps the name **Elyra**, and she lives a quiet life
  helping people.

## Not open (do not re-ask)

- Name: **Eclipsia** (2026-12-26). Repo `iNeonyne/Eclipsia`.
- Engine: **Unity + C#**. Godot stopped/reference/reusable-assets only.
- Camera: isometric dimetric for now; side camera parked.
- Performance: 120 FPS render + 60 Hz combat, interpolation/input buffering.
- Elyra/Aurelith; confirmed names Nia, Maren Holt, Aevon; melee crystal shards; 3 skills + ultimate;
  Dawnbrand Arc first unlock; death → last sanctuary; everything scales.
- Production assets, not placeholders, for the first area. Dialogue text is
  the exception for the demo: placeholder beats stay; final Chapter 1
  dialogue later (Neonyne, 2026-12-26).
- Agents-only development; publishing only on Neonyne's explicit go.

- **Cast expansion (delegated decision, 2026-12-26):** Neonyne asked for more characters and delegated the choice ("You decide for me"). Target cast size is **25–35 named characters** (core + gods + 2–3 per region + recurring figures), added region by region. **West cast added:** **Tomas Reed**, a funny cowardly scavenger merchant who sells relics/maps and knows battlefield secrets (demoted to one-scene Millow local trade by gdd §24.10 — 'recurring' superseded); **Sister Alba**, a warm village priestess of Seraphine (not church-political) who gives Elyra her first meal; and **Captain Vey**, a church scout hunting Elyra in Chapter 3 who is not evil, follows orders, and later doubts. No art/build for these characters yet (building stopped).

- 2026-12-26: awesome-gamedev-agent-skills selective merge done (~750 distilled lines + 183-line 3D reference-only appendix, Apache-2.0 credit, 3 audit scripts fixture-tested/vendored). No router/install/game-loop/gear; building HELD.

- **God names (delegated Q26, Muse decision, 2026-12-26): Sylune, Lirien, Bramok, Ashkar, Thalor, Morvain, and Vexara are confirmed canon** — kept because they are distinct, pronounceable, and element-readable. Seraphine was already confirmed.

- Story Q28 (Neonyne A+B, 2026-12-26): Aevon offered/sacrificed their body as a trap/anchor for the outside entity; the entity killed Aevon's body taking the bait, and Aevon's consciousness remained trapped in the corpse, anchoring the entity there.
- Story Q29 (Neonyne, 2026-12-26): gods split individually regarding Elyra, not as Protector/Purist blocs; Protector/Purist labels may remain as philosophies, but each god has their own stance toward her.
- Story Q30 (delegated, Muse decision, 2026-12-26): the church is split three ways over Elyra — **protect** her (Selene's circle), **hunt** her (the scouts, including Captain Vey, following orders), and **use** her (Father Corvin's loyalists, pursuing his secret divine-power/human-control agenda). Official doctrine remains pantheon worship of all gods — Protectors and Purists alike are within the pantheon; the split is over Elyra, and Corvin's agenda is secret/personal, not doctrine. The church is never monolithic.
- Story Q31 (Neonyne, 2026-12-26): Seraphine protects Elyra secretly — not openly. Exact form/motive remain open; Elyra alone recognises it Ch.9 (gdd §24.6), never confirming creator/motive.

- **God stances toward Elyra (Story Q31 Neonyne + delegated Q32 Muse decision, 2026-12-26):** Seraphine secretly protects her (not openly; recognised by Elyra alone Ch.9, form/motive open); Sylune is neutral-life — helps only if Elyra protects the living; Lirien is sympathetic, a grief/memory ally; Bramok tests her worth and respects endurance; Ashkar hunts her as an abomination; Thalor is opportunistic, wanting her as a weapon against the entity; Morvain wants cold containment — freeze/seal her; Vexara wants to use Elyra against the entity, then discard her. Individual stances, never Protector/Purist blocs.
- **Story Q33 (Neonyne, 2026-12-26): Elyra kills corrupted gods and one normal (uncorrupted) god in the story, plus Aevon's corpse in the finale (freeing Aevon/removing entity anchor). Delegated Q34 (Muse decision, 2026-12-26): the normal god is Ashkar (Ember) — he hunts her as an abomination, refuses to stop, and she kills him in defence of people; the world reacts with fear. Corrupted gods (plural) are separate from Ashkar.**

**Story improvements approved (Neonyne, 2026-12-26 — small-detail canon, Muse handles details):** (1) Nia ordinary life before death: meals, jokes, naming, Elyra's first food (Sister Alba first meal) come before end-of-Ch.3 death so attachment/grief land. (2) Elyra chooses name Elyra again herself at Nia's grave (Ch.9 prologue, §24.3), not only receives it. (3) Maren guilt arc: suspects, says nothing, corrupted arm/hand + lost healing magic is price. (4) Ashkar kill cost: Ember region loses warmth/protection, people fear Elyra. (5) Seraphine secret help leaves clues player notices before Elyra; Elyra alone recognises it Ch.9 (§24.6), form/motive still open. (6) Entity learns: mimics Nia's voice (Ch.8) then shape (Ch.10) wrongly, predator mimicking prey; never true resurrection/return (§24.3). (7) Regions visibly change after god deaths and corruption cleansing, not static. (8) Ending quiet life echoes first meal with Sister Alba. No creator early reveal, no respawn story reference.

**Region improvements (delegated decision, Muse, 2026-12-26 — summary; cast names retained — 'cast unchanged' superseded for production scope by §24.10 demotions):** Species concentrations are real but **never exclusive** — minorities/dissenting communities and mixed populations exist in every region, first encounter ≠ homeland, artificial beings are scattered, and dragons' Eastern-mountain concentration remains the confirmed exception (primarily there). Every region visibly changes after relevant god deaths and corruption cleansing (never static, scars/graves remain). **West** — biome: coast, open plains, ancient settlements, Awakening Battlefield and marble ruined kingdom; palette: warm cracked stone, white marble, gold sanctuary light, navy/red-cross banners, reclaiming green, purple corruption pools kept distinct from Elyra's red/coral; culture: human concentration, farming/scavenger/church villages, relic trade and hospitality; food: village soup, bread, coastal fish and orchard fruit (Sister Alba's first meal); corruption: battlefield pools and soldier remnants; god: Seraphine (Radiance, secretly protects Elyra); gameplay: readable open-plains combat, tutorial/sanctuary cleansing, scavenger routes; theme: beginnings, grief and home; post-cleansing change: grass/flowers and repaired banners return, sanctuary light strengthens, scavengers resettle — graves stay; minorities: beastfolk traders, elf healers, dwarf smiths, artificial families. **South** — biome: dry badlands, warm forests, abandoned kingdoms; palette: ochre/rust rock, amber dust, deep canopy green, ember orange; culture: beastfolk concentration, clan/tribal communities, oral history, communal hunts and dust caravans; food: communal pots, smoked meat, spiced roots, forest fruit; corruption: ash/dust, ember remnants, early-stage corruption slowed/stabilised not reversed; gods: Sylune (Verdance) and Ashkar (Ember; his death costs warmth/protection and people fear Elyra); gameplay: dust/heat visibility, tracking, badland ambushes and canopy routes, corruption stabilisation; theme: grief, survival, life persisting; post-god-death/cleansing change: colder nights and fear after Ashkar, then ash fields sprout, waterholes clear and Sylune's growth returns; minorities: human dust-farmers, dwarf well-engineers, elf herbalists, artificial caravan guards. **East** — biome: vast mountains, deep valleys, ancient fortresses, hidden dragon territories; palette: slate/stone grey-brown, alpine white, forge orange, storm violet-grey; culture: dwarf concentration, engineer guilds and fortress law, dragons negotiated with not commanded; food: hearty stews, mushrooms, preserved cheese, forge-baked flatbread; corruption: fouled mines/valleys and rift-winds; gods: Bramok (Stone), Thalor (Storm peaks), Ashkar's old dragon allegiance now split; gameplay: vertical traversal, lifts/bridges, wind gusts, fortress fights, dragon terms; theme: endurance, pride and keeping terms; post-god-death/cleansing change: storms calm or forge-fires are relit by mortal hands, mines and dragon routes reopen, fortress scars remain; minorities: human climbers/merchants, elf sky-scholars, beastfolk porters, artificial lift-keepers, rare dragons. **North** — biome: dense ancient forests, snowy valleys, forgotten ruins, inland-sea shore; palette: deep pine, snow white, pale ice blue/silver, tide teal; culture: elf concentration, scholar-archivists, memory-keepers, healers and guides of the dead; food: fish soup, preserved berries, pine nuts, herbal teas; corruption: frost/stasis and preservation gone wrong, trapped memories; gods: Morvain (Frost) and Lirien (Tide); gameplay: frozen routes that thaw, archive/memory puzzles, snow low-visibility, preservation hazards; theme: memory and letting go; post-god-death/cleansing change: thaw and running rivers, archives open, preserved dead are released, first spring growth; minorities: human trappers, beastfolk guides, dwarf ice-engineers, artificial archivists. **Center** — biome: destroyed divine capital, dead forests, craters, corrupted wilderness, reality distortions/rifts; palette: blackened marble, ash grey, dead white, void black/purple (corruption distinct from Elyra's core); culture: mixed survivors, ruin wardens and pilgrims of all species, no majority; food: rationed sanctuary meals, traded preserved food, communal kitchens echoing the first meal; corruption: strongest here, entity attention and rifts; gods: Aevon's corpse/entity anchor and Vexara (Void) influence; gameplay: reality distortion, rift traversal, sanctuary defence, endgame scaling; theme: truth, choice and freedom; post-god-death/cleansing change: Aevon freed, rifts close, sky clears, dead forest seeds — the capital becomes a memorial rebuilt by mixed survivors, not a restored empire; minorities: everyone — Center is mixed by definition.

**Capitals and settlements (delegated small-detail canon, Muse, 2026-12-26; origins reconciled by Neonyne, 2026-12-26: Threnos is the original mixed capital where the races originally lived together in the Center, while Aldenmere/Kharum/Karadun/Lirathen are post-exodus regional capitals built after the flight outward following Aevon's sacrifice/death and the wars over land/resources/blame/gods; ring map, minorities remain everywhere):** **West — Aldenmere**, ruined human capital, no king, scavengers/church villages in outer districts, remnants/corruption inside; settlements **Briarford** (Sister Alba, first meal), **Millow** (farming, Tomas Reed trades), **Veywatch Post** (church scouts/Captain Vey). **South — Kharum Gathering**, no permanent capital, seasonal clan gathering around communal pots/story fires/hunt-law; **Thornpaw Camp** (Runa), **Slowriver Hollow** (Old Fen), **Dustmarket** (Pip). **East — Karadun Forge-City**, dwarf terraced forge-city, guilds/lifts/fortress law, dragons negotiated at high gate, forges colder after Ashkar; **Emberstep** (Branka), **Liftgate** (Master Odo), **Goldspine Roost** (Kaizhar). **North — Lirathen Archive-City**, elf archive-city on frozen lake, memory-keepers/healers of dead, black ice; **Palewood** (Letha), **Exile's Rest** (Soren), **Tidewatch Shore** (Mother Yara). **Center — Threnos**, ruined divine capital, Aevon corpse/entity anchor finale-gated, mixed survivors, ending memorial/garden not empire; **Garden Rows** (Jun/Sol), **Asha's Sanctuary** (Warden Asha), **Crater Market** (mixed scavengers/pilgrims). Exact map positions remain open; story route gdd §24.8 (North Ch.7 → Inland Sea Ch.8 → West grave/church Ch.9 → East Ch.10 via reopened pass → Center Ch.11–12); concentrations never exclusive.


**Gods under Aevon, then separate ways (Neonyne, 2026-12-26):** The eight lesser gods once worked under Supreme God Aevon in one divine order centred on Threnos/Center, each with a domain/responsibility. After Aevon's sacrifice/death (body offered as trap, entity killed it, consciousness trapped anchoring entity), no successor held them together: they went their separate ways into regions, peoples and philosophies. Protector/Purist labels are post-Aevon philosophies, not unified blocs or chains of command; each god's stance toward Elyra is individual (Q29/Q31/Q32). Their separation parallels the mortal exodus from Center, regional capitals and wars: gods, peoples and blame myths diverged together, but associations are never exclusive ownership of a species/region. Church reconciliation: the church worships the whole pantheon because it preserves the old shared order and exodus sanctuary network, not because the gods still act as one; its protect/hunt/use split over Elyra (Q30) mirrors the gods' own fragmentation. Exact duties under Aevon, order/timing of each god's departure, and whether any tried to succeed Aevon remain open; do not early-confirm Aevon's trapped consciousness or Elyra's creator.

- 2026-12-26 lore fix-all settled by delegation (gdd §23); remaining open: Seraphine form/motive/reveal, exact Exodus dates/routes, god duties/departure order, map positions, save slots.

- 2026-12-26 story review fix-all 12 (delegated): gdd §24 recorded; 12-chapter sync in gdd §22.6/doc02/doc06+mirror; Severance limit, unstacking, Nia life, Ashkar challenge, Morvain reaction, Maren reliquary cause, route gating, soup/table want, cast demotions/10 quests/compact voice cards, finale verbs/cost, travelling-alone deleted. No building. Docs/Roadmap Spaces need batch refresh.
- 2026-12-26 doc sync to gdd §23/§24 (no building): doc06 Phase 4/5/6 ranges fixed to Ch.1–4/5–8/9–12 + §24.8 route pointer, mirror roadmap.md re-synced (cmp identical); eclipsia_game_dev SKILL.md + canon-guardrails.md body-synced (finale Ch.12, demotions, accusation/private, bounded Selene/Corvin, §24 entry, cast-unchanged superseded); this live list synced; PROGRESS/CHANGELOG top pointers added (history kept); gdd §23 superseded lines annotated + §24 quest flag/state ID registry addendum. Remaining open: Seraphine form/motive, exact Exodus dates/sites, god duties/departure order, map positions, save slots, accessibility defaults (POCO), Ch.1 final dialogue later.
- 2026-12-26 rework approved/applied; 1px outline wins; Stoneheart/Frostveil no-parry modifiers; Elyra locked unchanged; building stopped.
