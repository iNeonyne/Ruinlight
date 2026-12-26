# Third-party packages

Free packages only (Neonyne rule). Pin versions; upgrade one at a time
with compile/autotest/screenshot regression. Asset Store restricted
files never enter the public repo — record source here and gitignore
the files instead. Pending Asset Store list:
`Docs/THIRD_PARTY.md`.

## Imported 2026-12-26 (Neonyne: "Get them")

### EditorAttributes 3.1.0 — editor tooling
- Source: https://github.com/v0lt13/EditorAttributes (same content as
  the free Asset Store listing; GitHub copy used on purpose)
- Licence: The Unlicense (public domain) on GitHub. The Asset Store
  copy is under the Unity Extension Asset licence — do not mix them.
- Pin: `Packages/manifest.json` git URL at commit
  `1d9ed6743637ea7681f34cff2609b814f593fcae`
- Pulls in `com.unity.nuget.newtonsoft-json` 3.2.2 (Unity registry).
- Audit: no native binaries, no telemetry/ads/IAP/permissions; only
  network touch is a help button opening its docs page in the editor.
  Runtime assembly is attribute definitions only; all drawers are
  Editor-only, so player cost is ~zero.
- Use: inspector buttons/validation/conditional fields for level and
  content authoring. No game system may depend on it.

### In-game Debug Console 1.9.1 — dev-only
- Source: https://github.com/yasirkula/UnityIngameDebugConsole (same
  asset as the free Asset Store listing; GitHub copy used on purpose)
- Licence: MIT, © 2016 Süleyman Yasir KULA.
- Pin: `Packages/manifest.json` git URL at commit
  `2ede0c109d0bd71dcd84f304448f2b423ca2a32b`
- Audit: 18 C# files, no telemetry/ads/IAP/network. Ships a small
  Android AAR (logcat bridge); its manifest declares no permissions.
- **Dev-only rule:** never add its prefab to a shipped scene and
  remove/disable the package for release builds. It exists for
  on-device log/command checks during playtests.

### Sprite FX Free – 2D Shaders Sampler — NOT imported yet
- Free on the Unity Asset Store (heyheythere): Flash, Outline,
  Dissolve, Shine, Blink, Hue Shift; Built-in RP compatible,
  Unity 6000.3. Also a free sampler on the publisher's itch.io page
  under CC BY 4.0 (credit required).
- Status 2026-12-26: added to the Unity account's My Assets (with
  the other 9 requested free assets); download/import via Unity
  Package Manager > My Assets still pending. No public git/UPM
  source. Then import the
  `.unitypackage` and gitignore the raw shader files if taken from
  the Asset Store (standard EULA bars redistributing raw files in
  this public repo), or credit heyheythere if taken from itch CC BY.
- Evaluation pending import: shader cost on mobile, pixel
  readability, telegraph/white-crystal palette rules. Do not use in
  game until that check passes.
