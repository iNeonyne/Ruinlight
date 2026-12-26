# Eclipsia — Side Quests and Environmental Evidence

> **Canon status: delegated small-detail canon (Muse, 2026-12-26), under
> Neonyne's delegation.** This file fills in side content and environmental
> storytelling inside settled canon. It does not change the main story, cast,
> regions, capitals, or settlements, and it creates no new named characters.
> Where it touches a settled beat it cites the guardrail rather than
> restating a new version of it. `gdd-canon.md` and
> `canon-guardrails.md` win on any conflict. Chapter numbers are
> working-outline references only; quest IDs never assume a hard chapter
> total. **No building is authorised by this file.**

## Scope cut (fix-all 12, delegated 2026-12-26)

**2 side quests per region (10) are production scope:** West Second Bowl + Names Tomas Sold; South Hunt That Feeds + Pip Owes Everyone; East Cold Forge + Terms at the High Gate; North What the Ice Kept + Shore That Moves; Center Sol's Row + Names on the Sanctuary Wall. **Retired/deferred IDs (do not build, lore may be reused as barks):** `sq_west_veywatch_register`, `sq_south_missing_verse`, `sq_east_lift_odo_wont_ask`, `sq_north_arrows_for_exiles`, `sq_center_market_of_broken_roads`. Sections below for retired quests are reference only.

## Rules every quest below obeys

- **Reason + task + visible change.** A person's need now, verbs Elyra
  already owns at that point (walk, dash, melee shards, her unlocked skills,
  interact, carry, listen, witness), and a change the player can return and
  see: a repaired place, an opened route, a person working/eating/resting
  differently, a record corrected. No noticeboard filler, no fetch/kill
  chains.
- **Theme mirror.** Each quest restates its region's theme at small,
  personal scale from a new angle; none repeats a main-plot beat and none
  gates main progress.
- **Rewards are only** crystal material, knowledge (codex / map fragment /
  record), access (route, lift, shortcut), or world change. **No gear, no
  rarity, no loot tables, no element changes, no fourth skill.**
- **Fixed authored story.** A choice inside a quest may change flavour,
  cost, or local state the player can perceive — never the story outcome.
- **Concentrations are never exclusive.** Every region's quests and briefs
  show minorities and mixed families as ordinary neighbours (dragons'
  Eastern-mountain concentration remains the confirmed exception). Where a
  species is first met does not define where it belongs. Artificial beings
  are free people with families, built by ancient humans — never Elyra's
  siblings or predecessors.
- **No guarded reveal.** Nothing below confirms who created Elyra or why,
  the Supreme God's state, the entity's nature beyond what the player may
  already know at that point, Seraphine's secret protection (form, motive,
  or timing), or the full Divine War truth. Blame myths stay contradictory
  and partial. Maren only suspects until the settled confirmation beat, and
  nothing here writes Elyra as confirmed before the finale. Death returning
  Elyra to a sanctuary is gameplay only: no character, journal line, bark,
  item, or codex entry references respawning.
- **IDs and DAG.** Quest IDs are stable (`sq_<region>_<slug>`), prerequisites
  are stable flag/quest IDs forming a DAG, and completion is recorded by ID
  so a streaming-cell reload never resurrects a finished quest, prop, or
  reward. Abandoning is always allowed, never soft-locks, and is
  acknowledged in-world by the giver; re-accepting resumes at the last
  completed objective. Failing a defend/escort beat retries that beat only.
- **Journal voice.** Journal lines are Elyra's: plain, literal, short
  sentences; she records what she saw and is learning what it means. The
  journal never knows more than she does. Designer objectives and journal
  objectives are separate fields below: only the journal lines ship as UI.
- **Chapter windows are working-outline windows** (gdd §22.6/§23–§24:
  West Ch.1–3, South Ch.4–5, East Ch.6, North Ch.7, Inland Sea Ch.8,
  West/church return Ch.9, East return Ch.10, Center Ch.11–12). A quest
  lists the verbs Elyra owns in its window; no quest requires a skill,
  Severance use, or knowledge from a later chapter, and none requires
  Eclipse Requiem. Leaving a region mid-quest never expires it: on return
  the giver's bark acknowledges the gap and the last completed objective
  resumes. Arriving early, clearing remnants, or finding a quest place
  before accepting never pre-completes or blocks it — the giver still asks,
  and already-safe ground stays safe. Main-story advance past a window
  (a death, a god death, a region closing) changes barks and staging, never
  deletes an accepted quest or its reward.
- **Streaming persistence.** Completion is one stable state per quest
  (`state_sq_<region>_<slug>_complete`, listed per quest) plus the named
  persisted props/NPC placements/bark flags. Cell unload/reload, sanctuary
  rest, and region re-entry read that state; they never respawn the quest
  giver's request, a one-time reward, a defended crew, or a removed prop.
  In-progress objective index is saved by quest ID, not by cell.
- **Giver voice.** Production givers use their compact card in
  `content/voice-cards-core.md` (Alba, Runa, Pip, Branka, Kaizhar, Letha,
  Jun/Sol). Tomas, Mother Yara, and Warden Asha are demoted one-scene
  figures (gdd §24.10): no card, no recurring arc, lines kept to their
  scene and function (Tomas→Millow local trade, Yara→Lirien shrine
  keeping, Asha→Jun's sanctuary keeping). No dialogue is final for a
  demoted giver beyond that scene, and none of them explains a theme.

## Audit matrix — the 10 active quests (2026-12-26 pass)

Retired IDs stay retired and gate nothing: `sq_west_veywatch_register`,
`sq_south_missing_verse`, `sq_east_lift_odo_wont_ask`,
`sq_north_arrows_for_exiles`, `sq_center_market_of_broken_roads` (full
sections below are reference/bark lore only, marked RETIRED). Prerequisite
DAG of the active ten is acyclic: West bowl→names; South hunt and Pip
independent; East terms (Ch.6) and cold forge (Ch.10) independent; North
ice and shore independent; Center row→wall. No active quest prerequisites
a retired quest (the old terms→lift edge is removed below).

| Quest | Window | Reason → task → visible change | Theme mirror / structure |
|---|---|---|---|
| `sq_west_second_bowl` | Ch.1–2, finishable Ch.9 | supper tonight → carry/deliver/push cart → shared table stays set | being fed / carry+sit |
| `sq_west_names_tomas_sold` | Ch.2–3, finishable Ch.9 | Tomas's shame → track/investigate/return stones → named rows + new stall sign | naming the dead / investigate+repair |
| `sq_south_hunt_that_feeds` | Ch.4–5 | fouled waterhole → track/Severance pool/defend young → clear water, full pot | grief as work / track+defend |
| `sq_south_pip_owes_everyone` | Ch.4–5 | debt after theft → sort/deliver in market/escort → stool, apron, end-of-day pot | repair, not replacement / escort+witness |
| `sq_east_terms_high_gate` | Ch.6, finishable Ch.10 | terms forbid armed parties → listen/carry offering/cleanse nest → roost shortcut, lower perch | keeping terms / witness+cleanse |
| `sq_east_cold_forge` | Ch.10 only | forge cold after Ashkar → haul/defend/bellows/bread → smaller mortal flame | relighting by hand / defend+work |
| `sq_north_what_ice_kept` | Ch.7–8 | bell every night → investigate/Severance ice/defend naming → thaw stream, named graves | letting go / investigate+defend |
| `sq_north_shore_that_moves` | Ch.8 | markers lie after thaw → read tide/carry/place/guide boat → route lights on true channel | routes that move / place+guide |
| `sq_center_sols_row` | Ch.11, growth into epilogue | child trusted with a row → carry water/plant/defend/eat → growing row in communal kitchen | personhood as ordinary life / plant+eat |
| `sq_center_names_on_wall` | Ch.11 | names weathering away → listen/record/haul/defend crew → repaired wall, many scripts | names kept together / repair+witness |


---

## West — grief held alongside ordinary life

Capital/hub: ruined Aldenmere (post-exodus, no king). Settlements:
Briarford, Millow, Veywatch Post. Theme mirror: being fed, naming the dead,
and orders versus conscience — small kindnesses continuing among remains.

### sq_west_second_bowl — The Second Bowl

- **Giver:** Sister Alba, Briarford. **Hook:** Alba fed Elyra her first
  meal; now the Millow cart is stuck and two households will miss supper,
  and Elyra is the only one who can cross the remnant pocket before dark.
- **Reason / task verbs / visible change:** Reason — hunger is tonight, not
  someday. Verbs — **carry** Alba's soup pot, **deliver** to the
  artificial-being repairer family at Millow and to a beastfolk trader
  camped by the ford, **listen** at each door, **help push** the repaired
  cart home. Visible change — a shared table appears outside Alba's kitchen
  in Briarford and stays set; the trader's cart parks there on later visits
  and the repairer family eats at it.
- **Objectives:** 1) Take the pot from Alba. 2) Deliver a bowl at Millow.
  3) Deliver a bowl at the ford camp. 4) Push the cart back to Briarford.
  5) Sit and eat with them (interact, skippable after first viewing).
- **Prerequisites:** `flag_first_meal_done`, `flag_region_west_open`.
- **Chapter window / verbs owned:** Opens Ch.1 after `flag_first_meal_done`; intended Ch.1–2 ordinary life, finishable on the Ch.9 West return (Alba's barks then carry grief — Nia's place set, then removed — and the table change reads as continuing, not replacing). Verbs: walk, dash (not while carrying the pot), melee shards, Dawnbrand Arc, carry, interact, sit. Cinder Halo and Severance are not required.
- **Journal objectives (Elyra):** "Take Alba's pot." / "Carry a bowl to the repairers at Millow." / "Carry a bowl to the trader at the ford." / "Push the cart back to Briarford." / "Sit and eat."
- **Giver voice:** Sister Alba, compact card in `content/voice-cards-core.md` — notices hunger first, calls Elyra "child", never preaches, never explains any god's plans.
- **Sequence-break / persistence:** Reaching Millow or the ford first changes nothing; the households eat either way and Alba still asks. Dropping/leaving the pot returns it to Alba's kitchen, never deletes it. Completion state `state_sq_west_second_bowl_complete` persists the Briarford shared table (set), trader cart parking spot, and repairer-family meal placement across cell reloads and rests.
- **Reward:** knowledge — codex `codex_west_alba_soup` (recipe and kitchen
  note, see West brief); world — the Briarford shared table.
- **Fail/abandon acknowledgement:** No fail state. Abandoning returns the
  pot to Alba, who says the soup keeps and so does the invitation; the two
  households are fed by neighbours meanwhile, so re-accepting is about
  Elyra choosing to carry it, not about anyone starving on a timer.
- **Journal (Elyra):** "Alba gave me food before she knew my name. Today I
  carried food to people who did not know mine. The pot was heavy. That
  seemed correct."

### sq_west_names_tomas_sold — The Names Tomas Sold

- **Giver:** Tomas Reed, Millow / Aldenmere outer districts. **Hook:**
  Tomas sold a relic map that marked old grave rows as "rich ground";
  scavengers are prising up named marker stones, and he is too frightened
  — and too ashamed — to stop them himself.
- **Reason / task verbs / visible change:** Reason — Tomas caused this and
  knows it. Verbs — **track** the scavengers' cart ruts, **investigate**
  three disturbed rows, **confront** the scavengers (they scatter; no
  required fight, remnant soldiers are the hazard), **return** the marker
  stones, **plant** grave flowers with Tomas. Visible change — the rows
  stand named again with flowers; Tomas's stall loses the grave map and
  gains a hand-painted sign: "Maps of roads. Not of people."
- **Objectives:** 1) Hear Tomas out at Millow. 2) Follow the ruts into
  Aldenmere's outer districts. 3) Recover the marker stones. 4) Set them
  back with Tomas. 5) Plant the flowers.
- **Prerequisites:** `flag_west_aldenmere_outer_open`,
  `sq_west_second_bowl` (Tomas has seen Elyra carry soup before he trusts
  her with shame).
- **Chapter window / verbs owned:** Opens Ch.2 when Aldenmere's outer districts open; intended Ch.2–3, finishable Ch.9 (Tomas's evasive barks age into quiet shame, reward unchanged). Verbs: walk, dash, melee shards, Dawnbrand Arc, Cinder Halo (Ch.2, defensive only if remnants press), investigate, carry stones, plant. Severance is not required and must not be usable on the grave rows as a shortcut.
- **Journal objectives (Elyra):** "Listen to Tomas at Millow." / "Follow the cart ruts into the outer districts." / "Bring the marker stones back." / "Set the names upright with Tomas." / "Plant the flowers."
- **Giver voice:** Tomas Reed is demoted one-scene (gdd §24.10, Millow local trade): no voice card, no recurring arc; his lines stay priced-roads patter cracking into shame, and he never lectures on grief.
- **Sequence-break / persistence:** Finding disturbed rows or scattering scavengers before accepting leaves the stones where they fell and Tomas still confesses; the confrontation cannot be pre-fought for credit. Completion state `state_sq_west_names_tomas_sold_complete` persists named rows, flowers, the stall sign, corrected-map shortcut, and removal of the grave map from his stall.
- **Reward:** crystal material Tomas had hoarded and gives up without being
  asked twice; access — his corrected road map opens a scavenger shortcut
  between Millow and the outer districts.
- **Fail/abandon acknowledgement:** Abandoning leaves the rows disturbed and
  Tomas's barks turn evasive ("Later. Later is a place, right?"); nothing
  worsens off-screen and the stones wait where they were dropped.
- **Journal (Elyra):** "Tomas sold a map of where people were buried. He
  said the dead do not mind. Then he cried, so I think he minds. We put the
  names back."

### sq_west_veywatch_register — The Register at Veywatch — RETIRED (reference only, do not build, gates nothing)

- **Giver:** Captain Vey, Veywatch Post. **Hook:** A scout patrol's register
  and unsent letters were left in a corruption pocket on the old road; Vey
  will not order anyone else into it, and cannot leave the post unmanned.
- **Reason / task verbs / visible change:** Reason — the letters belong to
  families, and Vey's doubt begins with names, not orders. Verbs —
  **enter** the pocket, **defend** the register satchel from remnant
  soldiers while it is unsealed, **carry** it back, **witness** Vey read
  the names aloud at the post shrine. Visible change — a names board and a
  mended navy banner at Veywatch Post; scouts on later visits stop at the
  board before reporting.
- **Objectives:** 1) Take Vey's request (he asks; he does not order).
  2) Reach the abandoned patrol camp. 3) Hold the ground while the satchel
  seal is broken. 4) Return the register and letters. 5) Stand for the
  reading.
- **Prerequisites:** `flag_vey_doubt_started` (working-outline beat; this
  quest neither stages nor repeats any naming of Elyra), 
  `flag_region_west_open`.
- **Reward:** access — the scout road shortcut past Veywatch Post;
  knowledge — codex `codex_west_scout_register` (a church record, biased
  toward duty; see West brief).
- **Fail/abandon acknowledgement:** Losing the defence beat retries that
  beat from the pocket edge; the satchel is never destroyed. Abandoning:
  Vey accepts it flatly — "Understood. It was not an order." — and the
  request remains open without penalty or repeated pressure barks.
- **Journal (Elyra):** "Captain Vey asked. He did not order. The letters
  were for families. He read every name out loud, even the ones nobody
  answered for."

---

## South — grief is not weakness

Capital/hub: Kharum Gathering (seasonal; a capital only while people meet).
Settlements: Thornpaw Camp, Slowriver Hollow, Dustmarket. Theme mirror:
mourning while working, songs that disagree, and a hungry kid learning
repair. Sylune's stance is honoured as written: she helps only if Elyra
protects the living — no quest below summons or commands her.

### sq_south_hunt_that_feeds — The Hunt That Feeds

- **Giver:** Runa, Thornpaw Camp. **Hook:** A corrupted thorn beast has
  fouled the clan's waterhole and driven off game; Runa wants Elyra to
  learn the difference between a hunt and a killing.
- **Reason / task verbs / visible change:** Reason — the clan needs water
  and food this week, and the beast was living before corruption took it.
  Verbs — **track** sign between shade and water, **read** the trail with
  Runa, **cleanse** the fouled pool edge, **defend** the beast's uncorrupted
  young while Severance cuts the anchored thorn-corruption out of the
  pool edge and the adult's thorns (slow, anchored corruption in a place
  and growth, per gdd §24.2 — never a fast purge of a living body; the
  adult is stabilised, scarred, and driven off or left wary, never cured
  clean and never a trophy kill). Visible change — the
  waterhole runs clear, game tracks return, and Thornpaw's communal pot is
  full on later visits.
- **Objectives:** 1) Walk the trail with Runa. 2) Find the waterhole.
  3) Cleanse the pool edge. 4) Protect the young during the cleansing.
  5) Eat at the clan pot.
- **Prerequisites:** `flag_region_south_open`, `flag_thornpaw_camp_met`.
- **Chapter window / verbs owned:** Ch.4–5 South. Verbs: walk, dash, melee shards, Dawnbrand Arc, Cinder Halo, Umbral Lance (Ch.4), Corruption Severance on the anchored pool/thorns (Ch.3), track, interact, eat. Aegis Bloom (Ch.5) may help defend the young but is never required.
- **Journal objectives (Elyra):** "Walk the trail with Runa." / "Find the fouled waterhole." / "Sever the corruption at the pool edge." / "Keep the young behind me." / "Eat at the clan pot."
- **Giver voice:** Runa, compact card — notices tracks/weather, blunt physical verbs, grief as work, never a theme-teacher monologue.
- **Sequence-break / persistence:** Clearing pool remnants before accepting does not cleanse the pool; Severance beat still needs Runa present. Leaving mid-defence retries only that beat, young unharmed. Completion state `state_sq_south_hunt_that_feeds_complete` persists clear waterhole, returning game tracks, full communal pot, scarred-adult absence, and the marked shade-and-water route.
- **Reward:** crystal material shed from the cleansed thorns; access — the
  shade-and-water route Runa marks between Thornpaw Camp and Slowriver
  Hollow.
- **Fail/abandon acknowledgement:** If the young are overwhelmed, the beat
  retries and Runa's line is instruction, not blame: "Again. Feet here.
  Young behind you." (work instruction, per Runa's card — no theme lesson) Abandoning leaves the waterhole
  fouled and the clan rationing; no one dies off-screen.
- **Journal (Elyra):** "Runa hunts to feed people. The beast was sick with
  corruption, not evil. Its young stayed close. We cleaned the water. Then
  we ate."

### sq_south_missing_verse — A Song With a Missing Verse — RETIRED (reference only, do not build, gates nothing)

- **Giver:** Old Fen, Slowriver Hollow. **Hook:** Fen is teaching the
  Kharum story-fire a travelling song and refuses to sing it with a verse
  missing — the verse each road-community kept differently.
- **Reason / task verbs / visible change:** Reason — oral history is the
  South's archive, and Fen will not let one version eat the others. Verbs —
  **listen** to the verse as human dust-farmers sing it, **carry** water to
  the elf herbalist who keeps another, **help repair** the dwarf
  well-engineer's pump at Kharum for the third, **return** and **witness**
  Fen sing all three, disagreements intact. Visible change — at later
  Kharum Gatherings the story-fire sings the full song, and the repaired
  pump serves the gathering.
- **Objectives:** 1) Hear Fen's request. 2) Learn the farmers' verse.
  3) Earn the herbalist's verse. 4) Repair the pump for the engineer's
  verse. 5) Attend the story-fire.
- **Prerequisites:** `flag_kharum_gathering_open`,
  `sq_south_hunt_that_feeds` (the clans have seen Elyra protect the living).
- **Reward:** knowledge — codex `codex_south_travelling_song` with all
  three verses side by side, none marked true; world — the working Kharum
  pump.
- **Fail/abandon acknowledgement:** No fail state. Abandoning: Fen shrugs
  inside his shell — "Songs wait better than people do" — and each verse
  stays learnable in any order on re-accept.
- **Journal (Elyra):** "The song has three verses and they do not agree.
  Old Fen sang all of them. He said a road is not one person's memory. I
  wrote down none of it. I remember it anyway."

### sq_south_pip_owes_everyone — Pip Owes Everyone

- **Giver:** Pip, Dustmarket (the request is Pip's; the caravan guards set
  the terms). **Hook:** Pip stole food from an artificial-being caravan
  guard's stores to feed market kids, got caught, and would rather work it
  off than be banned from Dustmarket — but the guards will only accept the
  debt if someone vouches Pip will finish.
- **Reason / task verbs / visible change:** Reason — hunger explains the
  theft; it does not erase it, and Pip knows the difference. Verbs —
  **sort** the market stores with Pip, **deliver** the guards' parcels
  around Dustmarket, **escort** their cart past a dust-ambush stretch,
  **witness** Pip apologise without being prompted. Visible change — Pip
  gets a helper's stool and apron at the guard stall, the market kids are
  fed from the stall's end-of-day pot, and Pip's barks shift from stealing
  jokes to work jokes.
- **Objectives:** 1) Vouch for Pip. 2) Sort the stores. 3) Deliver the
  parcels. 4) Escort the cart. 5) Return for the apology and the pot.
- **Prerequisites:** `flag_region_south_open`, `flag_dustmarket_met`,
  `flag_nia_death` (Pip's little-brother energy lands after loss; the quest
  never states this to Elyra).
- **Chapter window / verbs owned:** Ch.4–5, after `flag_nia_death`; Pip explicitly refuses to be kept as a Nia-debt (gdd §23.8/§24) and never calls Elyra "El". Verbs: walk, dash, melee shards, Dawnbrand/Cinder/Umbral as owned, sort, carry within Dustmarket, escort, listen. No skill gates the debt work.
- **Journal objectives (Elyra):** "Vouch for Pip." / "Sort the stores with Pip." / "Carry the parcels around Dustmarket." / "Walk the cart past the dust stretch." / "Hear Pip say sorry himself."
- **Giver voice:** Pip, compact card — notices pockets/prices, fast bargaining, jokes when scared; apology is unprompted and not played for a naming/shield/death parallel.
- **Sequence-break / persistence:** Meeting the guards or clearing the ambush stretch first does not pay the debt; sorting/delivery are market-local work, not a fetch chain across regions. Completion state `state_sq_south_pip_owes_everyone_complete` persists Pip's stool/apron, end-of-day pot, fed market kids, caravan-route access, and his work-joke bark set.
- **Reward:** access — the caravan route out of Dustmarket; crystal
  material Pip found (not stole — he is careful about the difference now)
  and insists on giving.
- **Fail/abandon acknowledgement:** Losing the escort beat retries the
  stretch; the cart and guards survive it. Abandoning leaves Pip working
  slowly alone and still fed; re-accepting resumes the debt where it stood,
  and Pip never re-steals to reset it.
- **Journal (Elyra):** "Pip stole food because children were hungry. Then
  he worked until the debt was finished. Both things are true. He eats at
  the stall now. So do the children."

---

## East — endurance, pride, and keeping terms

Capital/hub: Karadun Forge-City. Settlements: Emberstep, Liftgate,
Goldspine Roost. Theme mirror: asking for help, relighting by mortal hands,
and terms kept with a dragon who is negotiated with, never commanded.

### sq_east_cold_forge — Cold Forge, Warm Hands

- **Giver:** Branka, Emberstep. **Hook:** Since Ashkar's death the
  Emberstep forge runs cold and Karadun is afraid; Branka refuses to let
  fear be the last thing the forge makes.
- **Reason / task verbs / visible change:** Reason — people need tools
  mended and bread baked whether or not a god warms the mountain. Verbs —
  **haul** fuel from the lower terrace, **defend** the bellows crew from
  fouled-mine remnants, **work** the bellows in rhythm with Branka,
  **carry** the first forge-bread to the terrace households, including the
  beastfolk porters and human smiths who kept working through the cold.
  Visible change — the Emberstep forge burns smaller and steadier, lit by
  mortal hands; fear barks about Elyra soften into wary work-talk, and the
  scars of the cold weeks stay visible on the terrace.
- **Objectives:** 1) Hear Branka out. 2) Haul the fuel. 3) Hold the terrace
  while the forge is lit. 4) Work the bellows. 5) Deliver the first bread.
- **Prerequisites:** `flag_ashkar_dead`, `flag_region_east_open`,
  `flag_emberstep_met`.
- **Chapter window / verbs owned:** Ch.10 East return only, after Ashkar's death; Branka is met in Ch.6 but this quest cannot open early — before Ch.10 the forge burns god-warmed and her barks are ordinary guild talk. Finishable before leaving East for the Center; it never gates Ch.11. Verbs: walk, dash, melee shards, all skills owned by Ch.10 as defence only, haul, work bellows (timed interact), carry bread. Eclipse Requiem is never required.
- **Journal objectives (Elyra):** "Listen to Branka at Emberstep." / "Haul fuel from the lower terrace." / "Hold the terrace while the forge is lit." / "Work the bellows with Branka." / "Carry the first bread to the households."
- **Giver voice:** Branka, compact card — notices metal/heat/hands, forge vocabulary, dry respect earned by endurance; she absorbs the demoted Odo's guild function and does not absolve Elyra for Ashkar.
- **Sequence-break / persistence:** Hauling fuel or clearing remnants pre-acceptance does not light the forge; lighting needs Branka's crew present. Fear barks persist after completion in softened form — completion is not forgiveness. Completion state `state_sq_east_cold_forge_complete` persists the smaller steadier flame, bread rota, terrace cold-scars, and wary work-talk bark set.
- **Reward:** crystal material Branka refines from forge slag (crystal care,
  not gear); world — the relit Emberstep forge and its bread rota.
- **Fail/abandon acknowledgement:** Losing the defence beat retries the
  lighting; the forge is never permanently lost. Abandoning: Branka keeps
  hammering cold metal and says the forge will wait, but not forever, and
  not kindly — re-accepting resumes without a guilt timer.
- **Journal (Elyra):** "The forge was cold because Ashkar is dead. I did
  that. Branka lit it again with her own hands and made me work the
  bellows. The bread was warm. People were still afraid. Both things are
  true."

### sq_east_lift_odo_wont_ask — The Lift Odo Won't Ask For — RETIRED (reference only, do not build, gates nothing)

- **Giver:** Master Odo, Liftgate (the ask is dragged out of him; Branka
  supplies the part). **Hook:** Liftgate's main lift is failing and the
  only compatible cogwheel is Branka's; Odo would rather rebuild the mountain
  than ask his rival, while porters carry loads up the stairs.
- **Reason / task verbs / visible change:** Reason — pride is being paid
  for by other people's backs. Verbs — **inspect** the lift with Odo,
  **carry** Branka's cogwheel up from Emberstep, **escort** the beastfolk
  porter crew and human smiths who fit it, **operate** the lift on its
  first loaded run. Visible change — the lift runs on later visits, porters
  ride with their loads, and Odo's and Branka's rivalry barks gain a
  grudging, specific respect.
- **Objectives:** 1) Inspect the failing lift. 2) Fetch Branka's cogwheel (she
  names her price: Odo says thank you, in person, later). 3) Escort the
  fitting crew. 4) Ride the first loaded run.
- **Prerequisites:** `flag_region_east_open`, `flag_liftgate_met`,
  `flag_emberstep_met`.
- **Reward:** access — the Liftgate lift shortcut between terraces;
  knowledge — codex `codex_east_liftgate_terms` (guild record of who did
  the work, all names kept).
- **Fail/abandon acknowledgement:** Losing the escort beat retries the
  terrace stretch; the crew and cogwheel survive. Abandoning leaves porters on
  the stairs and Odo's barks shorter; the cogwheel waits at Emberstep and
  Branka does not raise her price.
- **Journal (Elyra):** "Master Odo did not want to ask Branka for help.
  The porters were carrying everything up the stairs. Now the lift carries
  it. Odo said thank you like it hurt. Branka smiled like it did not."

### sq_east_terms_high_gate — Terms at the High Gate

- **Giver:** Kaizhar, Goldspine Roost (terms are Kaizhar's to set).
  **Hook:** Rift-wind corruption has nested by the high roost above
  Karadun; the old terms forbid armed parties in the roost's sky, so the
  guilds cannot clear it — but one guest, keeping terms, can. This is the
  Ch.6 first-visit agreement only: it opens an optional roost shortcut and
  never gates the main road, the Ch.7–9 pass closure to a god-killer, or
  the Ch.10 main-story dragon terms that reopen the pass (gdd §24.8).
- **Reason / task verbs / visible change:** Reason — passage here is
  negotiated, and breaking terms to save the road would close it for a
  generation. Verbs — **listen** to Kaizhar's terms in full, **carry** the
  guilds' agreed offering to the high gate, **cleanse** the rift-wind nest
  on foot without striking at anything winged, **return** and **witness**
  the terms renewed. Visible change — the roost shortcut opens, Karadun's high
  gate flies the kept-terms banner, and Kaizhar perches lower over the
  city on later visits: trust, measured in altitude.
- **Objectives:** 1) Hear the terms. 2) Carry the offering to the high
  gate. 3) Clear the nest keeping terms. 4) Return for the renewal.
- **Prerequisites:** `flag_region_east_open`, `flag_karadun_met`,
  `flag_branka_met` (Branka's guild vouches Elyra keeps agreements;
  formerly the retired lift quest — that edge is deleted, retired IDs
  gate nothing).
- **Chapter window / verbs owned:** Opens Ch.6 East first visit; finishable on the Ch.10 return (Kaizhar's bark then acknowledges the pass closure/reopening main beats without restaging them). Verbs: walk, dash, melee shards, Dawnbrand/Cinder/Umbral, Aegis Bloom, Stoneheart Guard and Stormstep as owned in Ch.6, Severance on the anchored rift-wind nest, carry, listen, witness. Attacking winged shapes is refused in-fiction, not failed.
- **Journal objectives (Elyra):** "Listen to all of Kaizhar's terms." / "Carry the guilds' offering to the high gate." / "Clear the nest on foot. Strike nothing winged." / "Return and hear the terms kept."
- **Giver voice:** Kaizhar, compact card — notices terms/debts, formal old courtesy, split allegiance shown in what he will not promise; negotiated with, never commanded, never a mount or weapon.
- **Sequence-break / persistence:** Reaching the roost or nest before hearing terms leaves the nest sealed by terms, not by an invisible wall — Kaizhar's refusal line explains it. Skipping the quest never blocks Ch.6 progress, the Ch.10 pass reopening, or Ashkar's challenge. Completion state `state_sq_east_terms_high_gate_complete` persists kept-terms banner, roost shortcut, and Kaizhar's lower perch.
- **Reward:** access — the optional high-roost shortcut (not the main pass); knowledge — codex
  `codex_east_dragon_terms` (the terms as Karadun records them; Kaizhar's
  version differs in one clause, noted, unresolved).
- **Fail/abandon acknowledgement:** Breaking terms is not a fail state the
  game offers: attacks on winged shapes are refused by Elyra's own line —
  "No. I agreed." Abandoning leaves the nest and shortcut closed and Kaizhar patient; the main road and Ch.10 terms are unaffected;
  dragons measure abandonment in decades and hold no grudge for one season.
- **Journal (Elyra):** "Kaizhar set terms and I kept them. Nobody commands
  a dragon. The shortcut is open because an agreement is open. He perches
  lower now. I think that is trust."

---

## North — memory and letting go

Capital/hub: Lirathen Archive-City. Settlements: Palewood, Exile's Rest,
Tidewatch Shore. Theme mirror: releasing the preserved dead, trusting
exiles, and routes that move. Preservation is not the same as love.

### sq_north_what_ice_kept — What the Ice Kept

- **Giver:** Letha, Palewood. **Hook:** Black ice near Palewood has
  preserved a drowned ferry crew in a memory echo that replays their last
  crossing nightly; Letha, healer and guide of the dead, asks Elyra to help
  let them finish it.
- **Reason / task verbs / visible change:** Reason — the crew is not
  resting and the village hears the bell every night. Verbs —
  **investigate** the echo's crossing points, **sever/melt** the black-ice
  pockets holding it (Corruption Severance on anchored ice, learned Ch.3,
  plus Dawnbrand/Cinder Halo warmth — Frostveil, gained Ch.7, is never
  required and no new element is introduced),
  **defend** Letha while she speaks the crew's names from the ferry
  register, **witness** the crossing complete and the ice give up its
  dead to proper graves. Visible change — a thaw stream runs where the
  black ice held, graves with names stand at Palewood, and the nightly
  bell bark stops.
- **Objectives:** 1) Hear Letha's request. 2) Walk the echo's route.
  3) Melt the holding pockets. 4) Guard Letha during the naming.
  5) Attend the burial.
- **Prerequisites:** `flag_region_north_open`, `flag_palewood_met`.
- **Chapter window / verbs owned:** Opens Ch.7 North; finishable Ch.8 before leaving the shore arc. Completing before or after corrupted Morvain's death changes only barks (thaw beginning vs. thaw arrived), never the crew's release. Verbs: walk, dash, melee shards, Dawnbrand/Cinder/Umbral/Aegis/Stoneheart/Stormstep as owned, Severance on anchored black ice, defend, witness. Frostveil is never required.
- **Journal objectives (Elyra):** "Listen to Letha at Palewood." / "Walk the ferry crew's crossing." / "Sever the ice that holds them." / "Guard Letha while she says the names." / "Stand at the burial."
- **Giver voice:** Letha, compact card — notices names/dates of the dead, precise and gentle, archive vocabulary; letting go shown by closing the register, not a speech. She absorbs demoted Soren's archive function.
- **Sequence-break / persistence:** Finding the echo first only plays the bell; naming needs Letha and the register. The echo is a memory replay, never a resurrection or a person to rescue. Completion state `state_sq_north_what_ice_kept_complete` persists thaw stream, named graves, stopped nightly bell, and the completed register entry.
- **Reward:** knowledge — codex `codex_north_ferry_register` (names and
  crossings, kept by Letha); crystal material released from the melted ice.
- **Fail/abandon acknowledgement:** Losing the defence beat retries the
  naming; the echo resets to its first bell, which is the horror of it, not
  a punishment. Abandoning leaves the bell ringing nightly and Letha
  patient: "They have waited this long. We will not make them wait
  carelessly."
- **Journal (Elyra):** "The ice kept the ferry crew and made them cross
  forever. Letha said their names and we let the water move. Remembering
  is not the same as holding. I am still learning the difference."

### sq_north_arrows_for_exiles — Arrows for Exiles — RETIRED (reference only, do not build, gates nothing)

- **Giver:** Soren, Exile's Rest (medicine is Letha's; the trust is
  Soren's to earn). **Hook:** Sickness has reached Exile's Rest and
  Lirathen will not send help to people it exiled; Soren asks Elyra to
  carry Letha's medicine in — and, harder, to carry word back that the
  exiles held the forest road all winter.
- **Reason / task verbs / visible change:** Reason — exile was a sentence,
  not a death warrant, and the road the exiles guard feeds Palewood too.
  Verbs — **carry** the medicine through snow low-visibility, **defend**
  the Rest's storehouse from preservation-hazard remnants, **escort**
  Soren's messenger to Palewood, **witness** Letha receive her. Visible
  change — a Lirathen messenger begins visiting Exile's Rest, trade goods
  appear at both settlements, and Soren's archers are named on the road
  board as its wardens.
- **Objectives:** 1) Take Soren's request. 2) Carry the medicine in.
  3) Hold the storehouse. 4) Escort the messenger out. 5) Hear Letha's
  answer.
- **Prerequisites:** `flag_region_north_open`, `flag_exiles_rest_met`,
  `sq_north_what_ice_kept` (Letha trusts Elyra with the dead before the
  living).
- **Reward:** access — the exiles' forest route between Palewood and
  Exile's Rest; knowledge — codex `codex_north_exile_road` (the road
  board's record, two handwritings).
- **Fail/abandon acknowledgement:** Losing either defence/escort beat
  retries it; the medicine is never destroyed and no one dies of the delay.
  Abandoning: Soren nods once — "Exiles are used to waiting" — and the
  request stays open without bitterness barks.
- **Journal (Elyra):** "Lirathen sent Soren away and still used his road.
  Letha sent medicine. Soren sent word back. Nobody said sorry. The
  messenger comes every week now. That might be the same shape."

### sq_north_shore_that_moves — The Shore That Moves

- **Giver:** Mother Yara, Tidewatch Shore. **Hook:** The thaw has shifted
  the inland-sea channel and the old route markers now point boats onto
  black ice; Yara, the human tide-guide in a majority-elf region, needs
  hands that can work the marker line before the next crossing.
- **Reason / task verbs / visible change:** Reason — the route feeds
  Tidewatch and the dwarf ice-miners' camps, and a marker that lies is
  worse than none. Verbs — **read** the tide with Yara, **carry** new
  markers along the shore, **place** them with the ice-miners' crew,
  **guide** the first boat through by the new line. Visible change — route
  lights burn along the true channel on later visits, boats cross, and
  Yara's marker board is redrawn in her hand.
- **Objectives:** 1) Learn the tide reading. 2) Carry the markers.
  3) Set the line with the miners. 4) Guide the first crossing.
- **Prerequisites:** `flag_region_north_open`, `flag_tidewatch_met`.
- **Chapter window / verbs owned:** Ch.8 Inland Sea, after Morvain's thaw has shifted the channel; cannot open in Ch.7 while markers still tell the truth. Verbs: walk, dash, carry markers, place, read tide (interact/listen), guide boat, melee shards if shore remnants press. Tidebound Recall (Ch.8) may flavour the reading but is never required.
- **Journal objectives (Elyra):** "Learn Yara's tide reading." / "Carry the new markers along the shore." / "Set the line with the ice-miners." / "Guide the first boat through."
- **Giver voice:** Mother Yara is demoted one-scene (gdd §24.10, function merged toward the Lirien shrine): no card, no recurring arc; her lines are tide, markers, and weather only.
- **Sequence-break / persistence:** Placing markers before learning the reading is refused by Yara's correction bark, never punished by a wreck. Completion state `state_sq_north_shore_that_moves_complete` persists route lights on the true channel, crossing boats, redrawn marker board, and inland-sea route access.
- **Reward:** access — the inland-sea route; knowledge — map fragment of
  the true channel, annotated by Yara.
- **Fail/abandon acknowledgement:** No fail state; a mis-placed marker is
  corrected by Yara's bark before any boat sails. Abandoning leaves the old
  markers flagged as unsafe and crossings paused, not wrecked.
- **Journal (Elyra):** "The shore moved and the markers did not. Mother
  Yara reads water the way Letha reads names. We put the lights where the
  deep water is. The boat went through."

---

## Center — personhood and choice

Capital/hub: Threnos, the ruined original mixed capital (finale-gated
depths; nothing below approaches or describes them). Settlements: Garden
Rows, Asha's Sanctuary, Crater Market. Theme mirror: ordinary life as proof
of personhood, names kept together, and roads reopened by hand. The Center
is mixed by definition; every quest below is worked by mixed neighbours.

### sq_center_sols_row — Sol's Row

- **Giver:** Jun, Garden Rows (the row is Sol's). **Hook:** Sol, an
  artificial child of a free family, has been given a row of the Garden
  Rows to plant as their own and wants Elyra — who also has crystals and
  questions — to help carry water and choose seeds.
- **Reason / task verbs / visible change:** Reason — a child being trusted
  with living things is the Center's whole argument, made small. Verbs —
  **carry** water from the sanctuary cistern, **plant** the row with Sol
  (seed choice is flavour: roots, greens, or flowers; the meal later
  matches the choice), **defend** the rows from crater-edge remnants,
  **eat** the first of it at Jun's table. Visible change — Sol's row grows
  in stages on later visits and its produce appears in Asha's Sanctuary
  communal kitchen; Sol's barks track the row like weather.
- **Objectives:** 1) Meet Jun and Sol. 2) Carry the water. 3) Plant the
  row. 4) Hold the rows. 5) Share the first meal.
- **Prerequisites:** `flag_region_center_open`, `flag_garden_rows_met`.
- **Chapter window / verbs owned:** Ch.11 Center, after Garden Rows are reached; the first meal completes in Ch.11 and growth stages continue into the epilogue garden — the quest is not held open until the ending. Verbs: walk, dash, carry water, plant, melee shards and owned skills as row defence only, eat. No finale verb, absorption, or power loss is referenced.
- **Journal objectives (Elyra):** "Meet Jun and Sol." / "Carry the water. Sol has the light bucket." / "Plant Sol's row." / "Hold the rows." / "Eat the first of it at Jun's table."
- **Giver voice:** Jun/Sol, compact card — Jun notices soil/seasons in plain family speech; Sol notices small living things and asks questions Elyra cannot answer simply. Artificial beings are people with ordinary lives, never exposition and never Elyra's siblings.
- **Sequence-break / persistence:** Seed choice (roots/greens/flowers) changes the meal and row look only, never story outcome. Trampling in the defence beat replants with Sol; the row cannot be permanently destroyed. Completion state `state_sq_center_sols_row_complete` persists row growth stage, kitchen produce, and Sol's row-tracking barks across Center cell reloads and into the epilogue.
- **Reward:** world — Sol's growing row and its place in the communal
  kitchen; knowledge — codex `codex_center_garden_rows` (Jun's planting
  record, Sol's drawings in the margins).
- **Fail/abandon acknowledgement:** Losing the defence beat retries it; the
  row is trampled at worst and replanted with Sol, never destroyed as a
  punishment. Abandoning leaves Jun carrying water alone and Sol asking
  after Elyra by name — warmth, not guilt mechanics.
- **Journal (Elyra):** "Sol is a child. Jun is their family. They gave Sol
  a row to grow and Sol gave me the heavy bucket. The food tasted like
  work. I liked it."

### sq_center_names_on_wall — Names on the Sanctuary Wall

- **Giver:** Jun, Garden Rows / Asha's Sanctuary (sanctuary keeping is Jun's merged function, gdd §24.10; Warden Asha is present as a one-scene local figure who reads the wall, not a recurring giver). **Hook:** The sanctuary wall
  where survivors write the names of their dead and their found is
  crumbling; Asha wants it repaired and the names recopied before weather
  takes them — by the mixed hands that wrote them.
- **Reason / task verbs / visible change:** Reason — in Threnos, keeping
  names together is the opposite of the exodus. Verbs — **listen and record** names with Crater Market pilgrims and scavengers of every species (names given in conversation, never a counted fetch),
  **carry** mortar and stone from the crater edge, **defend** the work
  crew during a rift-distortion surge, **witness** Asha read the wall
  whole, once, in her scene. Visible change — the repaired wall stands at the sanctuary with
  names in many hands and scripts; new names appear after later story
  beats, and survivors stop there before meals.
- **Objectives:** 1) Take Asha's request. 2) Record the names at the market.
  3) Haul stone and mortar. 4) Hold the sanctuary during the surge.
  5) Hear the wall read.
- **Prerequisites:** `flag_region_center_open`, `flag_ashas_sanctuary_met`,
  `sq_center_sols_row` (Elyra has eaten with the Center before she is asked
  to guard its names).
- **Chapter window / verbs owned:** Ch.11 Center, after `sq_center_sols_row`; finishable before the Ch.12 finale approach and never gating it. New names after later story beats are bark/prop updates, not quest reopening. Verbs: walk, dash, listen/record, haul stone and mortar, melee shards and owned skills to defend the crew during the surge, witness. Eclipse Requiem is never required.
- **Journal objectives (Elyra):** "Take Jun's request at the sanctuary." / "Listen for names at Crater Market. Write them as given." / "Haul stone and mortar." / "Hold the sanctuary during the surge." / "Hear the wall read whole."
- **Giver voice:** Jun, compact card (above); Asha's single reading scene is plain names-first speech with no card and no recurring arc.
- **Sequence-break / persistence:** Reading the crumbling wall before accepting shows weathered names but records none for credit; names must be given by their people. Completion state `state_sq_center_names_on_wall_complete` persists repaired wall, mixed scripts, wall-court shortcut, survivors stopping before meals, and Asha's copy as codex (the wall stays the original).
- **Reward:** access — the sanctuary shortcut through the repaired wall
  court; knowledge — codex `codex_center_sanctuary_wall` (Asha's copy of
  the names; the wall itself is the original).
- **Fail/abandon acknowledgement:** Losing the surge defence retries it;
  the wall and recorded names are never destroyed. Abandoning leaves the wall
  scaffolded and Asha recopying slowly alone; re-accepting resumes the
  hauling where it stopped.
- **Journal (Elyra):** "The wall has names of the dead and names of the
  found, written by everybody. Asha reads them before meals. Nobody eats
  as a stranger here."

### sq_center_market_of_broken_roads — The Market of Broken Roads — RETIRED (reference only, do not build, gates nothing)

- **Giver:** Warden Asha with Jun, Crater Market. **Hook:** Crater
  Market's mile shrine and road sign — one arm for each old exodus road —
  have fallen; pilgrims are losing the way in distortion pockets, and the
  market wants its sign back before the next caravan.
- **Reason / task verbs / visible change:** Reason — repairing a road sign
  is local hope and reconnection, not empire restored. Verbs — **repair**
  the shrine base with Jun, **escort** a mixed pilgrim group in from the
  crater rim, **raise** the sign arms (West, South, East, North, and the
  short arm that simply says "here"), **witness** the market reopen the
  road with a shared meal. Visible change — the sign stands on later
  visits, pilgrims arrive by it, and Crater Market stalls gain goods from
  whichever regions Elyra has opened.
- **Objectives:** 1) Take the market's request. 2) Repair the shrine base.
  3) Escort the pilgrims in. 4) Raise the sign. 5) Eat at the reopening.
- **Prerequisites:** `flag_crater_market_met`,
  `sq_center_names_on_wall`.
- **Reward:** access — the marked pilgrim road between Crater Market and
  Asha's Sanctuary; knowledge — map fragment of the old roads as the
  market remembers them, disagreements noted.
- **Fail/abandon acknowledgement:** Losing the escort beat retries the rim
  stretch; pilgrims are never killed to punish a retry. Abandoning leaves
  the sign fallen and the market guiding people by hand; the caravan waits
  rather than vanishing.
- **Journal (Elyra):** "The sign points west, south, east, north, and
  here. Jun said 'here' was the hardest arm to carve. People arrived by
  it. Then we ate."

---

## Environmental evidence — Western Awakening Battlefield (first area, detailed)

The first area must teach the whole game's evidence grammar before any
codex opens: **layered time, traces of use, absence, and the subtraction
test** (remove one prop; if the story still reads, the prop was decoration).
Critical path is understood with no optional reading. Nothing here confirms
the battlefield's true history, who made Elyra, or why she is in the field;
the field raises those questions and refuses to answer them. Palette and
silhouettes follow the approved first-area reference: warm cracked stone,
white marble ruins with vines, golden sanctuary shrine, navy banners with
red cross, green reclaiming grass, purple corruption pools — corruption
never reads as Elyra's white crystals (§26), and colour never carries meaning
alone (shape, motion, and sound agree).

### Layers of time, oldest to present

1. **Exodus road layer.** A worn roadbed and a half-buried mile shrine point
   toward the Center; the stones are older and plainer than everything
   Aldenmere built over them. Who: mixed crews fleeing Threnos generations
   before the kingdom. Why it matters: the West was a road before it was a
   kingdom, and the road points home.
2. **Aldenmere layer.** White marble plaza slabs, broken columns, and navy
   red-cross banner poles laid over the roadbed — a post-exodus capital
   copying Threnos's plazas in grief, centuries after the exodus. Who:
   Aldenmere's builders. Why: pride and mourning in architecture.
3. **War layer.** Helmets, shields, and swords among non-graphic soldier
   remains, arranged where lines held and broke; a standard planted and
   never retrieved. Who: Aldenmere's soldiers and whoever they faced — the
   field does not say, and no prop names the enemy. Why: the kingdom was
   wiped out by corruption several centuries ago; the arrangement, not gore,
   carries it.
4. **Reclaim layer.** Grass through cracked stone, vines on marble, a tree
   through a plaza slab, birds nesting in a helmet. Who: nobody; that is
   the point. Why: nature reclaiming is not healing yet — it is time
   passing without people.
5. **Present-care layer.** Fresh flowers by one grave row, a swept path to
   the sanctuary, a repaired banner, scavenger chalk marks that avoid the
   graves. Who: Briarford villagers, Sister Alba, Tomas Reed. Why: the
   living have not abandoned the dead, even where they cannot live.
6. **Corruption layer.** Purple pools in the low ground where the line
   broke, remnant soldiers replaying the war at the pool edges. Who: not a
   person — corruption is not an element and has no author on stage. Why:
   the past here is not resting; it is being replayed wrongly.

### Props: who put this here, and why (subtraction test applied)

| Prop | Who / why | If removed, the player loses |
|---|---|---|
| Half-buried mile shrine, arm toward the Center | Exodus road crews; shelter and direction for fleeing families | The knowledge that this field sits on a road home, older than the kingdom |
| Navy banner, torn, on a plaza pole | Aldenmere standard-bearers; the kingdom announcing itself | Whose field this was — the remains become anonymous |
| Repaired banner at the sanctuary, mismatched cloth | Briarford villagers, recently; care, not restoration | Proof the living still tend this place |
| Helmet with a bird's nest | War left it; reclaim filled it | The tone contract in one image: grief and ordinary life together |
| Fresh flowers by one grave row, none by others | Alba or a Briarford family, this week; one row is still visited by name | That remembrance here is personal and uneven, not ceremonial |
| Scavenger chalk marks circling relics, crossing out graves | Tomas Reed; his private rule before `sq_west_names_tomas_sold` tests it | Tomas's character before he speaks |
| Set table at the sanctuary edge (two bowls) | Alba's kitchen custom carried to the shrine; travellers are fed | The first-meal theme arriving before the meal itself |
| Empty pedestal in the plaza, scrape marks at its base | Someone removed what stood there, carefully, long ago | A question the area deliberately does not answer — absence speaking |
| Purple pools only in the low ground where the line broke | Corruption settling where death was densest | The readable rule that corruption gathers where the past is unburied |
| Soldier remains facing the pools, shields toward them | Aldenmere's last line, facing the corruption, not an army | The hint-tier suggestion of what they died facing — hint only, never confirmed |
| Child's wooden toy by the grave row | A Briarford child left it for a grandfather she never met | Juxtaposition that needs no caption; cut any line that explains it |
| Worn steps and polished shrine rail | Generations of hands, then Alba's | Traces of use: the sanctuary was kept, not found |

### Item descriptions (keepsakes and records — never gear)

Each is 2–3 sentences, names a specific person, place, or event, states no
stats, and stays at hint tier for guarded truths.

- **Tomas's Road Map (corrected).** "Tomas Reed's map of the scavenger
  roads between Millow and Aldenmere's outer districts, redrawn after the
  grave rows were set right. The roads are accurate. The blank spaces are
  accurate too, and newer."
- **Alba's Soup Ladle.** "Sister Alba's kitchen ladle from Briarford, its
  handle polished by decades of feeding travellers she did not know. She
  says a ladle is a promise you can hold. Elyra's first meal was served
  with it."
- **Banner Cloth, Mismatched.** "A strip of navy banner cloth from the
  sanctuary at the Awakening Battlefield, patched with Briarford curtain
  linen. The red cross is original. The repair is the point."
- **Mile Shrine Rubbing.** "A charcoal rubbing of the half-buried mile
  shrine on the old exodus road, taken by Maren Holt. The carving points
  toward the Center and lists distances in a hand that expected to be read
  by strangers. Maren keeps it folded small, like a question."
- **Grave Flowers, Pressed.** "Flowers from the visited grave row at the
  Awakening Battlefield, pressed flat in a Briarford prayer book. Someone
  still walks out to that row every week. The other rows are waiting for
  their someone."

### Barks (keyed to world state, from voice cards, never required)

- Nia, first entering the field: "Don't step on the flowers. Somebody
  still comes here." (Ordinary-life instruction; teaches the care layer.)
- Nia, at the pools: "Purple means don't. Maren said. I said it louder."
- Maren, at the mile shrine: "Older than the kingdom. Roads usually are."
  (Suspicion stays suspicion; he claims nothing about Elyra.)
- Maren, after the remnant boss: "It was replaying. Whatever it was, it
  wasn't remembering." (Corruption as wrong replay, hint tier.)
- Alba, at the sanctuary table: "Sit. Questions keep better than soup."
- Tomas, near the chalk marks, before his quest: "Roads, relics, rumours —
  all priced, none of them people." After: "Roads only. I checked twice."
- Elyra, idle at the empty pedestal (rare, once per visit): "Something
  stood here. Somebody took it carefully. I don't know why I mind."

### Codex authors (optional, biased, never required)

- `codex_west_scout_register` — a Veywatch Post church register, written by
  scout quartermasters across years: exact about duty, silent about doubt.
  Read against Vey's behaviour, it contradicts itself usefully.
- `codex_west_alba_soup` — Sister Alba's kitchen note, dictated to a
  Briarford child: recipe first, theology nowhere, travellers' names in the
  margins.
- A scavenger price-list broadside by Tomas Reed (discoverable, not a quest
  reward): relic prices beside a crossed-out line he will not discuss.
  Blame myth included free of charge: "Aldenmere fell because the gods
  looked away" — one partial story among many, marked as Tomas's sales
  patter, not truth.

---

## Environmental evidence — per-settlement briefs

Each settlement brief gives: **layers** (two-plus time layers), **absence**
(what is deliberately missing), **prop who/why** (subtraction test: remove
it and a named piece of story stops reading), **item description**
(keepsake/record, never gear, no stats), **bark triggers** (keyed to world
state, from the speaker's card or demoted one-scene function, rotated,
never required), and **codex author** (optional, biased, never required).
Regions visibly change after cleansing and god deaths; scars and graves
remain. No brief confirms a guarded truth; blame myths stay contradictory
and partial. Props formerly tied to retired quests are static world state
or main-story state now — retired IDs gate no prop, bark, or route.
Concentrations are never exclusive: minorities and mixed families are
ordinary neighbours in every brief (dragons' Eastern-mountain
concentration is the confirmed exception). Demoted figures (Tomas, Old
Fen, Master Odo, Soren, Mother Yara, Warden Asha) appear in one scene or
as traces only, functions merged per gdd §24.10.

### West — Aldenmere, Briarford, Millow, Veywatch Post

**Aldenmere (ruined capital, outer districts).**
Layers: exodus roadbed and mile shrines under Aldenmere marble plaza
copying Threnos; war/corruption inner streets; scavenger present in outer
districts; post-cleansing grass, flowers, repaired banners.
Absence: no throne, crown, or king's name anywhere — the capital copied a
plaza, not a court; empty pedestals stay empty.
Prop who/why: scavenger chalk circles around relics, crossed out over
graves (Tomas's private rule; remove it and his shame in
`sq_west_names_tomas_sold` arrives unannounced); named grave rows with
flowers after that quest (Tomas and Elyra; remove them and repair is only
dialogue).
Item: *Outer-District Chalk Stub.* "A stub of scavenger's chalk from
Aldenmere's outer districts, worn to a wedge. Circles mean priced.
Crosses mean people. Tomas Reed will explain the first and go quiet on
the second."
Bark triggers: Tomas near chalk, pre-quest / post-quest (see first-area
barks); Alba post-cleansing: "Flowers again. The field is learning."
Codex author: Tomas's price-list broadside (sales patter, blame myth
included, marked as his story not truth); scout register contradicts it.

**Briarford (Sister Alba; first meal; Nia's home and grave).**
Layers: exodus waystation kitchen under village timber; church-village
present; grief layer after Ch.3 (grave, a place at table set then
removed); Ch.9 return layer (table still set for travellers).
Absence: no shrine to Nia and no weapon rack by Alba's door — grief and
hospitality are furniture, not monuments.
Prop who/why: shared table outside Alba's kitchen after
`sq_west_second_bowl` (Alba's custom made permanent; remove it and
hospitality is dialogue, not a place); herb bundles by the door in mixed
hands' knots (Nia's Millow runs, Alba's teaching; remove them and Nia's
village place is told, not shown).
Item: *Alba's Soup Ladle* (first-area brief, above) is Briarford's item;
its codex pair is `codex_west_alba_soup`.
Bark triggers: Alba at table, pre/post first meal; Alba Ch.9 return,
setting then removing Nia's place without comment; Elyra idle at the
grave, rare, no line required.
Codex author: Alba's kitchen note dictated to a Briarford child — recipe
first, travellers' names in margins, theology nowhere.

**Millow (farming; Tomas Reed trades; repairer family).**
Layers: exodus ford crossing under farm plots; Aldenmere grain village;
present mixed farming/scavenger trade.
Absence: no separate column, quarter, or gate for any species or the
artificial repairer family — the absence of segregation is the evidence.
Prop who/why: grain tally board with beastfolk trader and artificial
repairer names in the same columns (the village; remove it and Millow
reads human-only); stuck cart by the ford, later parked at Briarford
(remove it and `sq_west_second_bowl` has no cost).
Item: *Millow Grain Tally.* "A farming tally from Millow, where Tomas
Reed trades relic maps for food. Every household's mark is here,
including the repairer family's and the ford trader's. Nobody's mark is
in a separate column."
Bark triggers: Tomas at his stall, pre/post names quest ("Roads only. I
checked twice."); repairer family at the shared table, post-bowl.
Codex author: the tally board itself, kept by rotating households;
Tomas's corrected road map is its biased companion piece.

**Veywatch Post (church scouts; Captain Vey).**
Layers: exodus road watch under church post timber and navy banners;
present scout duty; doubt layer after Ch.3 accusation (main-story state,
not the retired register quest).
Absence: no cell, no trophy wall, no portrait of a church leader — orders
arrive on paper and are filed, not worshipped.
Prop who/why: names board by the shrine, added by scouts themselves
after Ch.3 (Vey permits, does not order; remove it and his doubt has no
visible cost); mended banner with mismatched cloth (scouts' own repair).
Item: *Unsent Scout Letter (copy).* "A copy of a Veywatch scout's unsent
letter, kept with the register. It is mostly about boots, weather, and a
sister's cooking. The duty reports never mention any of that."
Bark triggers: Vey on Elyra's return visits — address shifts from "the
weapon" to "Elyra" only as the settled story beat, never by quest state;
scouts stopping at the names board before reporting, post-Ch.3.
Codex author: `codex_west_scout_register` — quartermasters exact about
duty, silent about doubt; read against Vey's behaviour it contradicts
itself usefully. (Discoverable lore; the retired quest is not its gate.)

### South — Kharum Gathering, Thornpaw Camp, Slowriver Hollow, Dustmarket

**Kharum Gathering (seasonal clan centre; no permanent capital, by choice).**
Layers: abandoned-kingdom stone reused as clan hearths; exodus dust
tracks under caravan routes; present seasonal gathering; ash-field
sprouting after cleansing.
Absence: no permanent houses, throne, or capital wall — the empty pot
ring between gatherings is the point; Kharum refuses to be a city.
Prop who/why: communal pot ring, cold and empty out of season (the
clans; remove the empty ring and Kharum reads permanent); story-fire
stones worn smooth on one side (generations of listeners, Runa's clan
memory keeping the demoted Fen's function; remove them and oral history
has no furniture); working pump maintained by dwarf well-engineers and
whoever is thirsty (static world state, not the retired verse quest).
Item: *Fen's Verse Cord.* "Old Fen's knotted cord from Slowriver Hollow,
one knot per verse of the travelling song. Three knots are tied
differently from the rest. Fen says that is because three roads remember
differently, and all of them walked here." (Keepsake trace of a demoted
figure; the verses themselves live as barks, none marked true.)
Bark triggers: Runa at the story-fire, gathering season only, verses
sung disagreeing; caravan guards at the pump, dry season; silence and
wind out of season — absence as bark state.
Codex author: dictated songs, variant-preserving, kept by Runa's clan;
a human dust-farmer's almanac agrees with them about water and nothing
else. `codex_south_travelling_song` may be discovered here; no quest
gates it.

**Thornpaw Camp (Runa; beastfolk concentration, mixed neighbours).**
Layers: warm-forest clan camp over older abandoned-kingdom foundations;
hunt trails and waterhole as infrastructure; fouled pool layer until
`sq_south_hunt_that_feeds`; clear water and returning game after.
Absence: no trophy wall and no caged young — a hunt that feeds leaves
bones in the pot, not heads on poles.
Prop who/why: communal pot, rationed before the quest and full after
(the clan; remove the change and the waterhole's recovery is invisible
at home); shade-and-water route markers in Runa's hand (remove them and
her trust is only a reward line); scarred thorn growth at the pool edge,
stabilised not erased.
Item: *Thornpaw Pot Spoon.* "A long spoon from Thornpaw Camp's communal
pot, its bowl darkened by years of smoked meat and spiced roots. Runa
serves guests first and eats last. The spoon has never once been used
to point at anybody."
Bark triggers: Runa at cleared waterhole: "Drink. Then we talk about
grief like people who aren't thirsty."; clan barks shift rationing→
ordinary work after the quest; colder-night barks after Ashkar's death
(Ch.10 news reaching South) with fear and relief disagreeing by speaker.
Codex author: clan hunt-law as Runa states it, recorded by an elf
herbalist neighbour — practical, partial, and corrected in the margins
by a human dust-farmer.

**Slowriver Hollow (Old Fen's trace; river, herbalists, dust-farmers).**
Layers: exodus river crossing under hollow dwellings; slow water as
road and pantry; ash/dust corruption at the banks, stabilised early and
never reversed clean.
Absence: no archive building — memory here is sung, knotted, and cooked;
the missing building is the archive's shape.
Prop who/why: verse-knot cords hung by three different households in
three different knot styles (road-communities keeping the song
differently; remove them and disagreement is a codex claim, not a
sight); herbalist drying racks beside dust-farmer root stores (mixed
food economy).
Item: *Slowriver Root Bundle.* "Spiced roots from Slowriver Hollow,
tied by a human dust-farmer and labelled by an elf herbalist in two
handwritings. Both labels are correct. Neither household will say so
first."
Bark triggers: verse fragments sung at work, never in unison; Fen is a
one-scene trace only — his cord and other people's verses carry him,
per demotion. Post-cleansing: waterhole-clear barks travel here as news.
Codex author: the herbalist's plant notes (early-stage corruption
slowed/stabilised, never reversed — stated as limit, not hope).

**Dustmarket (Pip; caravan guards; market kids).**
Layers: exodus dust-track junction under market stalls; caravan present;
debt-and-repair layer after `sq_south_pip_owes_everyone`.
Absence: no lockup and no banned-names board — Dustmarket settles debt
with work and a stool, not exile.
Prop who/why: guard stall's end-of-day pot and Pip's helper stool/apron
after his quest (the artificial-being guards; remove them and Pip's
repair is invisible); parcel shelves sorted in Pip's hand, labels
misspelled and corrected by a guard (remove them and the debt work left
no trace).
Item: *Dustmarket Apron String.* "A spare apron string from the caravan
guards' stall at Dustmarket, knotted where Pip tied it wrong and a guard
retied it without comment. Pip insists the knot is his. The guard lets
him."
Bark triggers: Pip pre-quest stealing jokes / post-quest work jokes
("I work here. The apron says so. I checked."); guards exact about debts,
kind about reasons; market kids at the pot, dusk only.
Codex author: caravan ledger kept by artificial-being guards — exact
about debts, kind about reasons; Pip's page is balanced and underlined
twice, by two different hands.

### East — Karadun Forge-City, Emberstep, Liftgate, Goldspine Roost

**Karadun Forge-City (dwarf terraced forge-city; guilds, lifts, fortress law).**
Layers: exodus mountain pass under guild terraces; fortress law in stone
and lift machinery; fouled mines/rift-winds; colder forges after
Ashkar's Ch.10 death, then mortal relighting — cost first, recovery
second, never a reward screen.
Absence: no dragon harness, chain, or command bell anywhere in the city
— terms are carved, not enforced by tack.
Prop who/why: guild work boards with all names kept, minorities included
(the guilds; remove them and endurance reads dwarf-only); high-gate
kept-terms banner after `sq_east_terms_high_gate` (guilds and Kaizhar;
remove it and dragon passage reads as permission, not agreement);
cold-scars on terrace stone after Ch.10, unrepaired on purpose.
Item: *Karadun Work Chit.* "A guild work chit from Karadun Forge-City,
stamped for one shift of terrace labour. Porter, smith, and lift-keeper
names share the same column. The stamp is Branka's. The handwriting is
everybody's."
Bark triggers: guild barks pre/post Ashkar — fear of Elyra spoken as
work-talk, softening only after `sq_east_cold_forge`; pass-closed barks
Ch.7–9 naming the closure plainly (visible gating, never an invisible
wall), reopened by main-story terms Ch.10.
Codex author: guild work records, all names kept; Karadun's copy of the
dragon terms with Kaizhar's differing clause noted and unresolved.

**Emberstep (Branka; forge terrace).**
Layers: forge terrace over exodus pass stone; god-warmed forge layer
until Ch.10; cold weeks; smaller steadier mortal flame after
`sq_east_cold_forge`.
Absence: no shrine asking Ashkar back and no effigy of Elyra — fear here
is spoken, not sculpted.
Prop who/why: the smaller flame itself (Branka's crew; remove the size
change and Ashkar's death has no daily-life cost); bread rota board with
porter and human smith names (remove it and relighting feeds nobody
visibly); bellows handles polished by many hands, Elyra's shift included.
Item: *Forge-Bread Token.* "A stamped token from Branka's Emberstep
terrace, good for one loaf from the first relighting. Porters, smiths,
and one crystal girl were all paid in the same bread. Branka keeps the
die where everyone can see it."
Bark triggers: Branka post-relighting: "Smaller fire. Ours, though.";
household barks at bread delivery; pre-Ch.10 ordinary guild talk (the
quest cannot open early).
Codex author: Branka's forge log — heat, fuel, hands; one cold week
entered in full and never summarised.

**Liftgate (lift terraces; Branka's guild function; Odo demoted).**
Layers: pass stairs worn by porter generations under lift machinery;
guild present; lift running as static world state (the retired lift
quest gates nothing — the lift was repaired by guild work, and Odo is a
one-scene trace in its logbook, not a giver).
Absence: no porters' stair shrine and no load left waiting — when the
lift runs, backs rest; the empty stair is the evidence.
Prop who/why: cogwheel stamped with two guild marks (Branka's guild and
the lift crew; remove the double stamp and cooperation is only
dialogue); porter rest benches at the lift head, used (remove them and
relief is claimed, not shown); artificial lift-keepers' tool wall,
labelled by height of reach, not by maker.
Item: *Liftgate Cog Tooth.* "A worn cog tooth from Liftgate's main lift,
kept by the porter crew as a paperweight. It carried loads up the
mountain for years before it was allowed to rest. The crew understands
it."
Bark triggers: porter crew riding with loads, ordinary complaints about
weather instead of stairs; lift-keeper barks keyed to lift state and
wind; no Odo bark set — one logbook line only.
Codex author: `codex_east_liftgate_terms` as guild record, discoverable
at the lift head; all names kept, including the demoted Odo's, once.

**Goldspine Roost (Kaizhar; dragon territory, negotiated).**
Layers: ancient fortress stone below, roost above, neither built for
the other; rift-wind nest layer until `sq_east_terms_high_gate`; kept
terms layer after (banner, lower perch).
Absence: no offering altar demanding worship and no guild flag planted
in the roost — the offering is agreed goods at the high gate, and the
sky stays Kaizhar's.
Prop who/why: offering stones worn by agreed gifts in many materials
(guilds over generations; remove them and terms look new); perch height
as state — high before trust, lower after (remove the change and trust
has no altitude).
Item: *High-Gate Offering Tag.* "A guild tag from the high gate below
Goldspine Roost, listing agreed goods in a clerk's fair hand. One line
is crossed out and rewritten in larger letters. Kaizhar's clause, the
clerk notes, differs."
Bark triggers: Kaizhar on approach — terms stated in full, every time,
courtesy as law; post-quest perch barks from Karadun below; Ch.10
return bark acknowledging closure and reopening without restaging
Ashkar's challenge.
Codex author: `codex_east_dragon_terms`, Karadun's copy; Kaizhar's
version differs in one clause, noted, unresolved — neither is marked
the true text.

### North — Lirathen Archive-City, Palewood, Exile's Rest, Tidewatch Shore

**Lirathen Archive-City (elf archive-city on frozen lake; memory-keepers).**
Layers: exodus river road under archive stone; frozen-lake city over
black ice that preserves what should rest; exile sentences in the record;
post-Morvain thaw, running water, archives opening, first spring growth.
Absence: no public list of the exiled — the archive keeps the sentences
and hides the names, which is its own confession.
Prop who/why: black-ice reading room floor, thaw-cracked after Ch.7
(archivists walk on what they preserved; remove the cracks and Morvain's
death changes nothing underfoot); marginalia shelves where corrections
correct corrections (remove them and memory reads settled); artificial
archivists' reshelving ladders beside elf scholars' desks, same wear.
Item: *Archive Marginalium Slip.* "A correction slip from Lirathen
Archive-City, pasted over an older correction. The newest hand agrees
with the oldest and apologises to the middle one. Nobody has removed
any of them."
Bark triggers: archivist barks split gratitude/fear after Morvain's
death (main-story reaction, gdd §24.6), never unanimous; thaw barks
keyed to running water; hunt-order news barks hardening, then argued
with in the same room.
Codex author: Lirathen archive marginalia that corrects Letha and is
itself corrected; church hunt orders filed beside dissenting minutes —
the church and the archive are both non-monolithic on paper.

**Palewood (Letha; healer and guide of the dead).**
Layers: pine village over exodus river-road; black-ice preservation
layer with nightly ferry bell until `sq_north_what_ice_kept`; thaw
stream and named graves after.
Absence: no unmarked burial ground — every grave Letha tends has a name,
and the unnamed space by the stream is kept empty for names not yet
recovered.
Prop who/why: named ferry-crew graves and thaw stream (Letha and the
village; remove the graves and letting go looks like forgetting); ferry
register on a lectern, last crossing entered complete in newer ink
(remove it and release has no record); pine-nut and berry stores labelled
by household, beastfolk guide and human trapper names included.
Item: *Ferry Register Page.* "A page from the Palewood ferry register,
copied by Letha in her careful hand. Names, crossings, weather. The last
crossing is entered complete now, in newer ink."
Bark triggers: Letha at thaw stream: "It moves. That is the whole
blessing."; bell bark nightly pre-quest, stopped post-quest — silence
is the state change; burial-day barks name the crew once, then ordinary
work resumes.
Codex author: `codex_north_ferry_register`, kept by Letha — names before
interpretations.

**Exile's Rest (Soren demoted; road kept by the exiled).**
Layers: forest road waystation under exile dwellings; road-warden
present; messenger visits as static/main-story state (the retired
arrows quest gates nothing — reconciliation is shown by the road board's
second handwriting, arrived at off-screen through Letha's archive
function, and is never claimed as Elyra's side-quest deed).
Absence: no Lirathen banner and no apology plaque — nobody said sorry;
the messenger's weekly arrival is the shape it takes instead.
Prop who/why: road board with two handwritings, exiles named as wardens
(remove the second hand and reconciliation is claimed, not shown);
storehouse stocked from both settlements, sacks in two weaves.
Item: *Exile Road Board Rubbing.* "A rubbing of the Exile's Rest road
board, taken by a Lirathen messenger. The wardens' names are in exile
handwriting. The messenger's route notes are underneath, in pencil,
polite and exact."
Bark triggers: Soren is a one-scene trace (a single nod-line if met,
no bark set); messenger arrival barks weekly-state; archer barks about
road weather, not about Lirathen.
Codex author: `codex_north_exile_road`, the road board's record in two
handwritings, discoverable at the board; Letha's archive copy disagrees
about one date.

**Tidewatch Shore (Mother Yara demoted; Lirien shrine; inland-sea route).**
Layers: exodus shore road under tide-guide dwellings; frozen channel
layer; thaw-shifted channel Ch.8 with lying markers until
`sq_north_shore_that_moves`; route lights on the true channel after.
Absence: no harbour wall against the sea — Tidewatch reads water, it
does not fortify against it; Lirien's shrine has no door.
Prop who/why: route lights on the true channel (Yara and the dwarf
ice-miners; remove them and the moving shore is a lecture, not a hazard
solved); redrawn marker board in Yara's hand beside the old board, kept
crossed-out (remove the old board and the error that could have wrecked
boats is erased); fish-soup pot at the shrine, shared with miners and
travellers.
Item: *Tidewatch Marker Nail.* "A bent marker nail from Tidewatch
Shore, pulled from a post that pointed at black ice. Yara keeps it on
the marker board as a reminder. Markers lie when nobody checks, she
says. Water doesn't."
Bark triggers: Yara one-scene tide lines only; miners' crossing barks
keyed to route-light state; shrine barks are Lirien-grief/memory flavour
from travellers, never a god confirming anything.
Codex author: Yara's tide annotations on a borrowed chart, kept at the
shrine; map fragment of the true channel is the quest's knowledge
reward, annotated in her hand.

### Center — Threnos, Garden Rows, Asha's Sanctuary, Crater Market

**Threnos (ruined divine capital; outer ruins only in side content).**
Layers: original mixed capital under ash-white marble and craters;
exodus roads radiating outward, broken; mixed survivors' present at the
edges; post-ending memorial/garden, never a restored empire. The
finale-gated depths are not described, hinted at with specifics, or used
as scenery in side content.
Absence: no restored throne, no new imperial banner, no statue of Elyra
— the Center's future is a garden and a table, and side content must
not pre-build a monument.
Prop who/why: broken mile shrines pointing outward along every exodus
road (road crews of the flight; remove them and the Center stops being
the place everyone left); mixed-script graffiti, old and new, arguing
politely on one wall (remove it and mixed Threnos is a claim).
Item: *Threnos Road Stone Chip.* "A chip of exodus road stone from
Threnos's outer ruins, its carved distance worn smooth by hands. It
points outward, like everything old here. The new carvings point back."
Bark triggers: pilgrim barks keyed to regions Elyra has opened, blame
myths contradicting by speaker; warden barks about roads and meals,
never about the depths.
Codex author: Crater Market's road-memory map with disagreements noted;
no author here claims the old capital's truth.

**Garden Rows (Jun and Sol; artificial family, ordinary life).**
Layers: capital garden terraces under ash; survivors' ration gardens;
Sol's row layer after `sq_center_sols_row`, growing in stages into the
epilogue.
Absence: no separate plot, fence, or ration line for artificial
families — Sol's row is in the same rows, watered from the same cistern.
Prop who/why: Sol's growing row with its seed-choice look (Jun's family;
remove growth stages and personhood is asserted instead of lived);
cistern bucket pair, heavy and light, left by the row (remove them and
the water-carrying left no trace); Jun's planting record with Sol's
drawings in the margins, kept on a garden post.
Item: *Garden Rows Seed Packet.* "A seed packet from Jun's Garden Rows,
labelled in Jun's hand and drawn on by Sol. The drawing is of the row,
the sanctuary, and a tall crystal girl holding a bucket. Sol insists
the bucket is the important part."
Bark triggers: Jun at the rows: "We farm. We eat. We argue about both.
It is a good life."; Sol post-quest: "My row is taller than yesterday.
I measured twice."; meal barks matching the seed choice.
Codex author: `codex_center_garden_rows` — Jun's planting record, Sol's
drawings; a family document, not a treatise on artificial beings.

**Asha's Sanctuary (sanctuary keeping is Jun's function; Asha one-scene).**
Layers: Threnos sanctuary stone under survivors' repair; names-wall
layer, crumbling until `sq_center_names_on_wall`, repaired after;
communal kitchen layer echoing Alba's first meal.
Absence: no separate table for the found and the grieving — names first,
then soup, everyone at the same tables.
Prop who/why: names wall in many hands and scripts (the survivors;
remove the mixed scripts and the Center's mixed nature becomes a claim);
scaffold marks left visible beside the repaired section (remove them
and repair looks like restoration); kitchen rota board in Jun's hand
with Sol's drawings.
Item: *Sanctuary Wall Name Slip.* "A name slip copied at Asha's
Sanctuary before the wall was repaired, in Jun's careful hand. The name
is entered twice — once under the dead, once under the found. Jun kept
both entries. So did the wall."
Bark triggers: Asha's single reading scene only ("Names first. Then
soup." belongs to that scene, not a bark rotation); survivors stopping
at the wall before meals, post-quest; Jun kitchen barks keyed to Sol's
row produce arriving.
Codex author: `codex_center_sanctuary_wall` — the copy kept at the
sanctuary; the wall itself is the original and outranks the copy.

**Crater Market (mixed scavengers and pilgrims).**
Layers: crater-edge market over broken exodus roads; pilgrim present;
goods from opened regions appearing as Elyra's route widens (static
state by region flags, not the retired market quest).
Absence: no single-region stall row and no species-priced goods — the
market's mixing is its floor plan.
Prop who/why: fallen-then-raised mile sign with arms West/South/East/
North and the short "here" arm, raised by market hands as static world
state (remove the "here" arm and homecoming reads as reconquest);
name-recording bench where pilgrims give names for the sanctuary wall
(remove it and `sq_center_names_on_wall` loses its listening place);
stall goods labelled by road, not by species.
Item: *Crater Market Road Tag.* "A stall tag from Crater Market listing
goods by the road they came down. Four roads are named. A fifth line
just says 'here', in newer paint, and the goods under it are soup
ingredients."
Bark triggers: pilgrim arrival barks keyed to opened regions; scavenger
blame myths contradicting across stalls; Jun market barks when recording
names, listening more than speaking.
Codex author: market road-memory map, disagreements noted, kept by
rotating stallholders; it contradicts the Threnos road stones about one
distance and says so.

---

## Coherence audit (run before locking any of the above)

- [ ] Every quest: reason + verbs Elyra owns + visible change; one-line
  hook; giver from existing cast; prerequisites are stable IDs in a DAG;
  reward is crystal/knowledge/access/world only; fail/abandon acknowledged
  without soft-lock or off-screen punishment; journal line in Elyra's plain
  voice and inside her knowledge.
- [ ] Theme mirror checked per region; consecutive quests vary structure
  (carry, investigate, defend, track, listen, escort, repair, witness).
- [ ] Concentrations non-exclusive in every quest and brief; minorities and
  artificial families present as neighbours, not exhibits; dragons'
  Eastern concentration the only exception, and Kaizhar is negotiated with.
- [ ] No guarded reveal: creator, purpose, Supreme God's state, entity
  nature, Seraphine's secret protection, Divine War truth, Maren's
  suspicion limit, and respawn all checked in quests, journal, items,
  barks, and codex. Blame myths contradictory and partial.
- [ ] Environment: two-plus time layers per significant place; every crafted
  prop answers who/why; subtraction test passed; absence used deliberately;
  item descriptions name a person/place/event; barks keyed to state and
  rotated; codex optional, authored, biased, never required.
- [ ] World change persists by stable ID across streaming reloads; cleansing
  and god-death changes show scars and graves, not a reset to pristine.
- [ ] Active ten only: chapter window + verbs owned + journal objective
  lines + `state_sq_…_complete` persisted props per quest; retired five
  gate nothing (no prerequisite, prop, bark, or route reads a retired ID);
  demoted givers (Tomas, Yara, Asha) one-scene, no card, merged function;
  East terms (Ch.6 shortcut) never gates the Ch.10 main pass/Ashkar beat,
  cold forge opens only after Ashkar's death.
- [ ] Per-settlement brief present for all 20 settlements/hubs (layers,
  absence, prop who/why, item, bark triggers, codex author); South/East/
  North/Center briefs name minorities and mixed families as neighbours.
