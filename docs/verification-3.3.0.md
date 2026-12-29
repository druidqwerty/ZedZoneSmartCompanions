# Smart Companions 3.3.0 · release verification

Date: 2026-12-29 · ZED ZONE **1.1.5** (Steam public build **27704792**, Windows x64, Unity 2023.1.18f1, IL2CPP). The installed app manifest matched the [public branch](https://api.steamcmd.net/v1/info/1211600). Version came from Unity PlayerSettings, not the date of the last news post. The game regenerated its interop assemblies before candidate compilation.

RELEASE_READY: true
PRODUCTION_DLL_SHA256: af5f3f392b10ab120b4e99bc1fc933dffb09d80251da30aadbdb683da0d1c73e

## Build and offline checks

- Release target: .NET 6, SDK 8.0.427, [Code Mod Loader](https://steamcommunity.com/sharedfiles/filedetails/?id=3834614258) 1.1.0, BepInEx 6.0.0-be.793. Plugin: 746,496 bytes. DLL and both test assemblies built without errors or warnings. The production plugin keeps the stable `zedzone.smartcompanions` GUID. The `Assembly-CSharp` reference was normalized to `0.0.0.0`.
- 241 external type references and 951 member references checked against installed Unity, game, loader, Harmony, network and IL2CPP libraries. No unresolved references or matching unstripping-failure stubs in the checked set. Runtime startup: 92 Harmony targets, 0 failed. Startup self-check: 61 dialogue topics, 12 storage categories and 20 companion commands.
- The [public rebuild](https://github.com/druidqwerty/ZedZoneSmartCompanions/blob/v3.3.0/docs/BUILD_CI.md) uses declaration-only contracts for the APIs the mod calls. Local real-reference and metadata-only builds matched the hash above. The game, code loader, test DLLs and runtime libraries are not part of the distribution.
- `dotnet run --project tools/ControlTests/ControlTests.csproj -c Release`: 10 groups passed. Includes all supported key/modifier round trips, old settings, conflicts and unbinding, AVO, partial/full/aliased loot queues, alternative workers and 1,500 seeded queue layouts across 1–15 workers.

## Game acceptance on the exact DLL

Each run staged the candidate in both loader locations. Tests ran in the background, using inert menu fixtures or a disposable offline copy of the profile, never a public lobby. The copied-world runner redirects save paths, blocks cloud writes and restores the installations and mod settings. SHA-256 comparisons against the original game data were performed separately.

| Scenario | Observed result |
| --- | --- |
| Natural menu → Sandbox → character selection → existing world | Native gameplay ready in 11.9 seconds after selection. No early UI capture. Time scale recovered normally, no empty loot panel; opening and closing the squad panel blocked and released gameplay controls. Controller aim and the return to mouse control were checked in the engine, not with a physical controller. |
| Remapping and actual equipment click | The loaded world ignored the old F8 and unmodified K after remapping. Ctrl+K opened the hub. A window-targeted click selected the correct native NPC gear screen. Rejected a different floor and a duplicate session. Gear reference and lock masks stayed unchanged. The separate cancel test closed the pending native request and reopened a valid one. |
| Host-role aid fixture | On a copied offline world, temporarily set only the game's role for a synchronous test. No transport was started. The native aid manager accepted the companion and excluded the player. The down and recovery hooks emitted **one update each** instead of two recovery messages. Rejected missing peers, wrong floors, excessive distance and repeat recovery. Tested expiry using a character ID instead of the NPC GUID. |
| Combat, tactics and logistics | Native shots against zombies at 8 m and 12 m, cease-fire negative case, and a hostile human at about 8 m. Hold/fallback, cover, formation and reserves passed. Ground collection walked 6.64 m and chest transfer 3.15 m without teleporting; a 4-second pause retained the delivery. 80 chests, 960 items, 15-NPC scale and 20 soak cycles passed. |
| Existing gameplay regressions | Camp guard, dismissal, fireteams, passenger-seat handling, medical items in nested bags, treatment for fever, backpack and shared-inventory unloading, equipment repair and event logging passed. Seven battery types, two usable fuels and non-combustible charcoal were checked. |
| Native command menus | Verified actual game menu trees, button labels in Russian, English and Simplified Chinese, four groups, 20 custom commands and seven stored native orders. Three native panel screenshots captured. |
| Keyboard editor | Window-targeted input opened the editor, rejected a duplicate F8 without closing the panel, rebound loot to K, returned to Settings and released input. Scrollbar, window drag and close passed. Repeated the checks at 100% and 75% scale. A wheel message did not scroll in the borderless 100% run; the scrollbar did. Wheel scrolling passed in a regular background window at 75%. |
| Display matrix | **330/330** real game repaints, plus three quick guides. 11 states × three languages × ten windowed profiles. Six distinct viewports: 1024×768, 1280×720, 1600×900, 1680×1050, 1720×720 and 1920×1080. Repeated 720p and 1080p with 75% and 200% preferences, subject to the on-screen size cap. Verified all 333 PNGs, including each case number and viewport. Spot-checked the binding screens, squad/gear controls, native commands and help. The UI fixtures are menu-only, not saved squad members. |

**Save-Guard:** After eight passing test runs, the original 8,386 game data files remained identical to the baseline, with no additions or deletions. The settings and game preferences were restored. The production DLL was identical in all eight runs. The same checks ran after aborted attempts.

## Boundaries and fixes during validation

- **Not a two-machine co-op test.** Local host-role, protocol and late-ID checks do not prove how a remote player's machine behaves. The reported instant death with another player connected could not be reproduced under that exact condition. No forced resurrection or unconditional HP writes were added.
- Pet ownership was exercised with native GOAP data and stale owner state, not a live dog adoption playthrough. The new button opens the game's gear interface; it does not bypass relationship or equipment restrictions. No gear was transferred by the test driver.
- A developer notice and an unfocused startup sometimes stopped the harness before the world was ready. These attempts were stopped and excluded. The fixture now handles the notice before waiting for the world and waits for native interactions in reach. A moving target leaving reach was rejected as intended. A stale test-version literal was replaced with a check against the loaded assembly. A separate 3840×2160 request was clamped by the background window guard and was **not counted**.
- An unrelated ZedQuests registration error and Unity reflection warnings also occurred on the previous release during baseline startup. They are not Smart Companions failures. No other mod was changed. No raw player logs, actual saves, account identifiers or machine-specific screenshots are distributed.

## Sources and feedback

[Workshop comments](https://steamcommunity.com/sharedfiles/filedetails/comments/3836613312) (56, both pages), [suggestions](https://steamcommunity.com/workshop/filedetails/discussion/3836613312/570428419877202938/) (5 replies) and [bug reports](https://steamcommunity.com/workshop/filedetails/discussion/3836613312/570428419877202927/) (no replies). Main requests: [keyboard remapping](https://steamcommunity.com/sharedfiles/filedetails/comments/3836613312#c572683525334034212), [gear selection](https://steamcommunity.com/workshop/filedetails/discussion/3836613312/570428419877202938/#c341875186464885780), [released pet returning](https://steamcommunity.com/sharedfiles/filedetails/comments/3836613312#c571555456253802428) and [co-op aid](https://steamcommunity.com/sharedfiles/filedetails/comments/3836613312#c571555456253802546).

© 2026 druidqwerty. MIT License. Code written with AI; direction and testing by druid.
