# Third-party assets — Eclipsia

Free only (Neonyne rule). Raw Unity Asset Store files must NOT be
redistributed in the public GitHub repo `iNeonyne/Eclipsia`: they are
gitignored (`Assets/ThirdParty/AssetStore/`, `*.unitypackage`) and a
fresh clone must re-obtain them through the Unity account (My Assets).
Embedded in a built game is allowed under the standard Asset Store EULA;
check each listing's extra terms before shipping anything from it.

## Requested 2026-12-26 (Neonyne: "Get them") — in My Assets, download pending

All 10 requested free assets (these 7 plus EditorAttributes, In-game
Debug Console, Sprite FX Free) were added to the Unity account's
My Assets on 2026-12-26 (verified "1 - 10 of 10 items"). The web
store offers no direct `.unitypackage` download — download/import
happens in Unity (Package Manager > My Assets), still pending.
Status for these 7: **in account, NOT downloaded/imported yet**.
See also `../THIRD_PARTY.md` (imported packages).
Once the `.unitypackage` files are in `~/workspace/Eclipsia/AssetStorePackages/`
(gitignored), run `Tools/import-asset-store-packages.sh`.

| # | Asset | Store URL | Price verified | Intended use / caution |
|---|---|---|---|---|
| 1 | Simple Outline Shader 2D (Roam Moon) | https://assetstore.unity.com/packages/package/408564 | $0.00 (page check 2026-12-26) | Sprite outline/pulse for interactables/enemies. CAUTION: store compatibility table shows Built-in RP "Not compatible" at Unity 6000.6.2f1, URP compatible — verify against 6000.3.31f1 Built-in before use; test mobile cost/sorting. |
| 2 | Timbeaux's 2D Fantasy SFX Pack | https://assetstore.unity.com/packages/audio/sound-fx/timbeaux-s-2d-fantasy-sfx-pack-406196 | $0.00 (page check 2026-12-26) | SFX library to pick/rework; not all fits dark fantasy. |
| 3 | Music For Your RPG | https://assetstore.unity.com/packages/audio/music/music-for-your-rpg-307295 | Free per shortlist 2026-12-26 | 28 tracks reference/backup; check loops/loudness. |
| 4 | Free Epic Fantasy Music Pack | https://assetstore.unity.com/packages/package/382266 | Free per shortlist 2026-12-26 | 33 tracks loop/non-loop; extra terms (no AI training/derivatives) — record before use. |
| 5 | Pixel Art Top Down - Basic (Cainos) | https://assetstore.unity.com/packages/2d/environments/pixel-art-top-down-basic-187605 | Free per shortlist 2026-12-26 | Reference/rework only (32×32 top-down, not iso HD). Import into empty project first — carries project settings; never import settings into Eclipsia. |
| 6 | Pixel UI Kit - Free | https://assetstore.unity.com/packages/2d/gui/pixel-ui-kit-free-panels-buttons-icons-428536 | Free per shortlist 2026-12-26 | UI layout/reference; AI-assisted sprites disclosed; rework before final use. |
| 7 | Dev Notes | https://assetstore.unity.com/packages/tools/utilities/dev-notes-384848 | Free per shortlist 2026-12-26 | Editor-only scene notes/checklists; zero runtime cost. |

Also requested in parallel (separate ticket, not this list):
EditorAttributes, In-game Debug Console, Sprite FX Free.

## Already in project

- Ink runtime (MIT, vendored) — `Assets/ThirdParty/InkRuntime/LICENSE.txt`.
- DOTween — approved exception, gitignored, not in public repo.
