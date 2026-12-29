# ZED ZONE — Smart Companions (Умные напарники) — MODLOG

## 3.3.0 · 2026-12-29 · ZED ZONE 1.1.5 (Steam build 27704792)

- [Release notes](docs/RELEASE_NOTES_3.3.0.md) · [Verification](docs/verification-3.3.0.md) · [Reproducible build](docs/BUILD_CI.md).
- Added 10 rebindable shortcuts, exact modifiers and immediate UI hints. Equipment now opens the selected companion’s native gear panel with range, floor, ownership and cancellation checks. Loot assignment stops at saturated queues, skips overloaded carriers and uses the selected radius everywhere. Host radius sync is separate from the client’s saved preference.
- Kept pets out of human leader repair. Co-op aid handles distinct identifiers, wrong floors, invalid rescuers, expired state and a duplicate recovery packet found during the offline host test. No live two-PC session was run.
- Tested DLL `af5f3f392b10ab120b4e99bc1fc933dffb09d80251da30aadbdb683da0d1c73e`: 10 offline groups, 92 Harmony targets, actual menu and world loading, combat, logistics, garrison, keyboard and equipment input, native command labels in three languages, 330/330 windowed UI cases. Original profile: 8,386/8,386 files unchanged. Private evidence retained outside the release payload.

- 2026-12-29: updating the author's own MIT release [3.2.4](https://github.com/druidqwerty/ZedZoneSmartCompanions/releases/tag/v3.2.4), DLL `90affd8f605daa27344d8844d2e0f0c9639aff72775528b2fb401c54972fa9c8`. Read both pages of [Workshop comments](https://steamcommunity.com/sharedfiles/filedetails/comments/3836613312) (30 + 26), [ideas](https://steamcommunity.com/workshop/filedetails/discussion/3836613312/570428419877202938/) (5) and [bug reports](https://steamcommunity.com/workshop/filedetails/discussion/3836613312/570428419877202927/) (0). Focus: rebindable controls, equipment access, pet dismissal, repeated loot orders and co-op aid.
- Public branch matched installed build via [Steam app info](https://api.steamcmd.net/v1/info/1211600); Unity PlayerSettings `bundleVersion=1.1.5` is newer than the last [Steam news post](https://store.steampowered.com/news/app/1211600). Keep BepInEx / IL2CPP, regenerate interop using the actual game, preserve existing saves and external settings. Automated tests use copied profiles only. Full preflight profile: `sc-20261229-preflight/20261229-071517.zip` under the private Universal Modder backups; Save-Guard baseline `20261229-041536-UTC_sc-20261229` (8,386 files). Startup test: 92/92 patches on previous version, interop SHA-256 `267269678a680446e9c5462f2cad551d61c2b28cecdb8ab68d4ddc6d8075b2cb`. Corrected the lab launcher's PowerShell argument handling and JSON mode. The initial startup was stopped by its exact PID; all baseline checks passed.

- **Game:** ZED ZONE (`1211600`, Unity `2023.1.18f1` IL2CPP x64)
- **Loader:** BepInEx `6.0.0-be.793` IL2CPP + `ZedModsLoader` `1.1.0` (Workshop `3834614258`)
- **Installed mod:** `ZED ZONE/Mods/SmartCompanions/SmartCompanions.dll` and `mod.json`.
- **Source:** [src/SmartCompanions](src/SmartCompanions). Keep the local SDK mirror separate from the release payload.

## Historical 1.0.0 Startup Evidence (`BepInEx\LogOutput.log` & `ZedModsLoader-report.txt`)
- `Patched 13 game method(s) via Harmony.`
- `Registered SmartCompanionsController MonoBehaviour in IL2CPP domain.`
- `[SelfVerify] PASS: 44 chatter topics (171 RU lines, 92 EN lines), 12 storage categories, 8 custom NPC commands verified.`
- `Code mods loaded: 1 — ZED ZONE Smart Companions 1.0.0 [BepInEx plugin]`

## Completed Files
- [x] `SmartCompanions.csproj`
- [x] `CompanionModels.cs`
- [x] `ItemCategorizer.cs`
- [x] `ChatterDatabase.cs`
- [x] `ChatterDatabaseCombat.cs`
- [x] `SmartChatterSystem.cs`
- [x] `SmartCombatAI.cs`
- [x] `BaseSortingSystem.cs`
- [x] `AutoLootSystem.cs`
- [x] `HarmonyPatches.cs`
- [x] `SmartCompanionsUI.cs`
- [x] `SmartCompanionsUI_Hub.cs`
- [x] `SmartCompanionsPlugin.cs`
- [x] `MultiplayerSyncSystem.cs`
- [x] `MultiplayerSyncSystem_Npcs.cs`
- [x] `MultiplayerSyncSystem_Protocol.cs`
- [x] `BaseSortingSystem_PhysicalCarry.cs`
- [x] `BaseSortingSystem_Worker.cs`
- [x] `BaseSortingSystem_CarryOps.cs`
- [x] `PhysicalMovementHelper.cs`
- [x] `AutoLootSystem_JobRunner.cs`
- [x] `AutoLootSystem_Transfer.cs`

## Cover 2026 — completed (2026-11-09)

- Goal: square series-style Steam Workshop cover for ZED ZONE: Smart Companions.
- [x] docs/cover-2026-master.png: original image_generate output, 1254 x 1254, byte-identical to source.
- [x] docs/preview.png: Pillow LANCZOS optimized PNG, 512 x 512, 532393 bytes (less than 1 MiB).
- [x] workshop/preview.png: byte-identical copy of docs/preview.png.
- [x] docs/cover-2026-prompt.md: exact prompt, generation details, dimensions, byte counts and SHA-256 hashes.
- [x] Master and final 512px preview visually inspected via view_image; all required text correctly spelled and readable.
- Gotcha: provider ignored aspectRatio override; actual generated output is square, so no crop required.
- Next: no remaining cover tasks. No upload or publication performed by this artwork task.

## 1.3.1 UI repair — 2026-11-09 (in progress)
- User reports: F8 has blank companion content on every language; Chinese labels are squares; LMB in F8 attacks and destroys base objects.
- Starting state: clean git HEAD 4046a60, released plugin 1.3.0 (csproj incorrectly still 1.2.0). No running ZEDZONE process.
- Existing log repeats `SmartCompanionsController.OnGUI exception: Method unstripping failed`; quick row renders before stripped scroll view aborts.
- Owners: UI font/scroll repair; gameplay input gate; public Steam feedback read; root integration/live regression/release.
- [x] Plugin/assembly version unified at 1.3.1; GUI failures retain full exception and throttle duplicates to 30s.
- Next: complete UI and game input fixes, live graphical verification (startup tests alone did not exercise GUI), package and synchronize GitHub/Steam/Boosty.
- [x] First graphical run (not release acceptance): native YaHei glyph checks passed, real populated cards rendered in RU/EN/ZH. Found settings tab unguarded player access in main menu; fixed and settings column made scrollable. Re-run must fail on any UI fallback (first probe had counted fallback as repaint).
- [x] Steam public feedback: all 7 comments + 2 pinned empty discussions, archived docs/feedback-1.3.1.md. Independent material-gathering trip is a separate feature suggestion, not part of this hotfix.
- [x] Backups before verification/install: backups/ui131-before (old DLL/manifest/config/logs plus full GameData). No save opened in menu-only UI fixture tests.
- [x] CompanionModels JSON summary now takes version from PluginVersion (removed hardcoded 1.3.0); both Workshop content layouts must receive identical final 1.3.1 DLL/manifest.
- [x] FINAL graphical run backups/ui131-final8: PID 66408 exited 0, `[UiSmoke] PASS 15/15`, font Latin/Cyrillic/Chinese coverage verified, native player Fire/Fire_Gun/MeleeAttack/held-melee blocked while modal, companions allowed, closing-frame quarantine and full release restoration PASS; 0 error entries, 0 mod warning entries.
- [x] Removed temporary probe from game Mods by moving exact verified directory to backups/ZUiSmoke-verified. Source harness remains tools/UiSmoke, not release content.
- [x] 8,355 GameData files matched backup SHA256s; player saves never loaded. Tests use inert native fixtures in graphical engine; no damage/physics test on loaded base is claimed.
- [x] Final DLL SHA256 1d1f58ed2d4375c216555a2c882d832f6a759cc0587d35116c56ac9b7c1ac932. ZIP126795 bytes SHA2564d861a2f9f30ba9f1758dd66ea1ba1c3becc452dbb96713d4d6a8fbb5a51886f. Both staging layouts and game/kit synchronized.
- Gotcha: patch concrete Human weapon overrides only. Additional Basic Fire_Gun/Melee merged/no-op stubs caused early native exit; removed. Fixture movement setter needs animation rig, so native CharacterInput own field is used. GUI color tests compare engine-normalized readback, not raw hardcoded color components.
- Next: GitHub commit/push/release, Steam upload EN/RU/ZH visibility0 and dependencies/topics verification, Boosty queue.

- [x] RELEASED 1.3.1: GitHub runtime/source commit 4d3e2f60804c3777c0e82892c325c4cd7d442efa, release https://github.com/druidqwerty/ZedZoneSmartCompanions/releases/tag/v1.3.1.
- [x] Final ZIP expanded to include screenshot/log documentation: 1,262,503 bytes, SHA256 bc52644b75c1c4f3348cc0f435f94e0fc1c21082c607de4e081f3e2835e16ed2 (supersedes earlier packaging-only ZIP checksum above). Anonymous download byte/hash + manifest + DLL checks passed.
- [x] Steam upload content, preview, EN/RU/ZH pages acknowledged; dependency3834614258 already present EResult29. Anonymous API result1, visibility0, file_size576732, title/description version1.3.1.
- [x] Correctforum40676593 AJAX verified exactly2 pinned topics (570428419877202927,570428419877202938). Public EN/RU/ZH HTML returned429; post-upload localized HTML/sidebar rendering not claimed verified. Evidence docs/publication-1.3.1.json.
- [x] Boosty1.3.1 queued, replaced only pending1.3.0 entry; other projects untouched. Queue acceptance is not publication.
- Completed. No game process or temporary probe remains active. Full boundary/limitations in docs/verification-1.3.1.md.

## 1.3.2 native menu / combat audit (in progress)
- Owner reports native companion commands blank and late threat reaction. Different UI from repaired F8.
- Native runtime probe confirmed vanilla data commands are unprefixed Basic.FollowPlayer etc. Injected NPCCommand: prefix creates extra blank groups. Native label lookup receives bare leaf name, not full path; existing label hook missed it.
- Combat audit: invalid prefixed doctrine state, no proactive native perception refresh, sorting skips combat entirely, anti-friendly-fire moves even when merely carrying a gun. Fix owners separate.
- Broader audit: player-centered passive loot, XP only persisted on rankup, free unlimited manual ration buff, ignored inventory partial merges. Investigating/fixing with quantity-conservation probes.
- Lab profile copied to backups/live132/profile; temporary LiveSmoke redirects GameConfigs save/config getters there and suppresses cloud saves. Original profile must remain hash-identical.

- CIRCUIT BREAKER: three repeated native combat failures `no native shot within12s phase=0, distance=8,00m acquired=False, sight=28,00, command=FireAtWill`. Stopped repeated launches and informed owner. Final valid fixture: enabled NPC/zombie, LOS/inSight true, hostile samelevel, suppressedFalse, FollowPlayer, threats0. Investigate UpdatePreceptionSystem/native threat acquisition next; do not force threats/shots to pass.
- Menu actualnativepanels RU/EN/ZH + exactcanonicalcommands and inventoryconservation/food tests PASS. Build0warnings0errors. No1.3.2publication orBoostyqueue. See docs/verification-1.3.2.md with RELEASE_READY:false; package_v132 refuses publication package until true.
- Local game restored verified1.3.1 DLL+manifest. Testpluginsmoved to backups/live132 disabled; no gameprocess. Original8357GameDatafiles SHA256 unchanged. CandidateDLL/failedlog preservedbackup.

## Resume authorized: owner says «чини и в релиз»
- Continued from e4399ae; no completed menu/inventory work restarted. New diagnostic launch observed native GOAP Update/perception actively running, started=true, goapPause=false, target physics simulated=true. Missing UpdatePreceptionSystem and frozen physics ruled out.
- Exact GameAssembly native analysis: UpdateAgentSight returns when own/candidate isOnScreen false (both gates use agent.perceiveOffScreen; shared tiny false getter unsafe to detour), and only runs when (frameCount + frameOffset) % 7 == 1. RefreshThreatsNow only updates existing threats. Candidate's torso/sprite render children are inactive in current test.
- Implement scoped original-native sensing: temporarily expose bounded same-floor visible candidates to sight scan, align frame phase, run original native UpdateAgentSight, restore render flags/frameOffset in finally. No manual threats, targets or shots. Keep native hostility/targetability/visibility and cease-fire policies. Native dump retained backups/live132/profile/native-addresses.json, no game binary/source redistribution.
- Native camera/frame fix now admits the real 8m target in 0.06–0.19s; initial ammo25000→8 was a weapon SWAP, notshot. Shot test strengthened to require same native weapon/data identity and real ammo decrease/fireFrame advancement; no per-frame forcedaim. Copied-world arena isolates otherhostiles so native target choice is uncontaminated.
- Second native issue confirmed: DrawWeaponViaSlot and EquipRangedWeapon action unconditionally call Human.EquipWeapon_WeaponSlot even ifsame itemslot alreadydrawn, creating repeated weaponobjects andresettingaim. Added narrow teammate-activecombat idempotenceguards atbothrealcallpaths; exact slot+data+drawn weapon identity mustmatch, otherwise nativeoriginalruns. No firemethod override.
- Current pendingtest: lower-slot guard +native perception, actual8/12m shots +StopFire, preciseweapon/actionstate diagnostics. No release untilsuccess.
- Exact equip-loop root: FollowLeader priority is2 nearleader; FireAtWill adds0 to EliminateThreat native threatscore. FollowLeader.OnActionStarted calls GOAPAgent.PullOutWeapon, which selects FIRSTnonempty slot0 (knife), undoingnativegun selection. Trace confirmed slot2gun406 returnscorrectthenexplicit slot0 equip. currentWeaponItemData is indexedproperty, NOTcache; never mutate it to sync.
- Added RangedEngagementPolicy.cs: only FireAtWill companions within8m ofleader withnative-selected visible in-range threat +usable ownedgun raiseEliminate justabove nearbyFollow (2.5), leavingnativevalidity/emergencygoals/ceasefire/stealth/catch-up. GOAP PullOutWeapon preservesexactalreadyselectedgun insteadfirstslot. No manualFire/forcedgoal/inventory changes. Build0warn0error; awaitingacceptance.
- Further exact native mismatch: EquipRangedWeapon excludes LiquidWeapon8/Energy5/EnergyCharge6/Batteryfeeding2; FindBestRangedWeapon/RangeAttack includes them. Ownedliquidweapon469 (25000units) keptwinningRangeStart overrifle406 (8rounds,24m), whileEquipaction switchedback. Added RangedWeaponCompatibility filteredCOPY of AIeligibleGetRangedWeapons for playercompanions; inventory andnativeammo/scoring/locks untouched, bolts NOTexcluded (feedingType F4, gunActionType F0). Pendingfreshsameweaponshotacceptance.

- FINAL acceptance PASS on freshcopy: native8m acquisition0.75s, actualsamegunshot1.36s ammo8->7;12mshot0.36s ammo7->6; nativeStopFire3s nofire. Earlierpass .15/.49/.42s also retained; timingsobserved, notguaranteed. ProtectedtargetHP avoidsownerweaponcritdeath invalidatingstopfiretest. No forcedFire/SetThreatData. NativeMenuactualpanels3languages +7nativecommands +inventoryconservation +F8UI15/15 andnativeinputrestore PASS;0modwarnings/errors in finalruns.
- FinalDLL d4e8daf8b4f6d87e384eefa9f6a37b3b451f1e7c1c5b5a44b4cd31e676bb144b;29nativepatches. SourceKit/install/bothWorkshoplayouts synchronized1.3.2. Testplugins moved outofMods;8357originalsavefiles SHA256unchanged. ZIP1622475bytes SHA25699d9f598934929351a6b7ca477771f22d170819e92218e0b738d24e151d85813.
- Verification report RELEASE_READY:true; independent native-code review completed, no criticalinventory/globalhook/ceasefire defect. Currentremainingstep: publishGitHub/Steam/Boosty andverifypublicresults.

- GitHub1.3.2 release published at https://github.com/druidqwerty/ZedZoneSmartCompanions/releases/tag/v1.3.2 (runtime commitfd0e753). Anonymous final ZIP download1622465bytes SHA256f5def39bce6ef530eb20878e869cd033ee3aa7ac2b8e95ea46c17a891cedff8a; earlierarchivehash superseded by RU/ZH install-path documentation correction only, DLLunchanged.
- Steam currentpublic item remains1.3.1 visibility0 banned0. Fullupload thencontent-onlybothrejected EResult15 AccessDenied; authBLoggedOntrue, ownerSteamIDmatches. Contentstaging succeededbutfinalpublishedmetadata/serverupdate denied. Do notclaimSteam1.3.2 live.
- One deferred retry scheduled2026-11-10 08:05Europe/Moscow, job54cdd362-c77a-4d4a-ba79-a95bbb28586d, exactverifiedhelper tools/retry_workshop_132.py (guardsnewerversion/staginghashes; one attemptonly). Bothcorrectforumdiscussionsremainpinned.
- BOOSTY1.3.2 queued replacingpending1.3.1 only; carddirectsuserstoGitHub ifWorkshopold. DiscoveredexistingBoostypublisherautomation a6fd0309-cb41-4b52-819d-912b369704eb disabled; leftunchanged toavoidpublishingunrelatedqueuedPZposts. Queueacceptance NOT publication.

## 1.4.0 Co-op Multiplayer Synchronization & Hostile Human Combat — completed (2026-11-10)
- **Root-Cause Disassembly & Fixes:**
  1. **Bug 1 (Fire-lighting UI opening on Host when friend opens container):** `BaseChoreSystem` called `TerrainObject_FirePlace.IgnitionFire(true)` (`0x5B29F0`), which invokes `ToolSelectManager.SelectTool_Player` (`0x1529D30`) on the local screen. Fixed by skipping chores on MP Clients (`NetworkManager.isClient`), igniting fueled campfires via `TerrainObject_FirePlace.OnIgnite()` (`0x5B4450`) after checking `ProductionManager.FindLastCombustibleIndex(fp.fuelInventoryData) >= 0`, and guarding `IgnitionFire(true)` in Harmony while `LootInventoryPanel` is active.
  2. **Bug 2 (NPCs invisible on MP Clients & per-player companion ownership + cross-player healing):** `ScavengerCamp` human NPCs have `characterAttrId = 0`, causing `NetMonsterSync.SpawnPuppet` (`0xBD0A37`) to abort on Clients, and `BasicCharacterController.Start()` sets `inSightFlag = 1` after `Init() -> OnExitSight()`, leaving `spriteParent` disabled. Fixed in `MultiplayerSyncSystem`: normalizes human `characterAttrId` (`201` Survivor / `202` Looter) before `SerializeCharacterData` and after `DeserializeCharacterData`, clears stale `m_spawnBytesScratch` entries on Host, calls `HostResendSpawn` & `HostSendEquipment`, enables Client puppet `spriteParent` (`OnEnterScreen()` / `OnEnterSight()`), binds `GOAPNPCData`, tracks companion ownership (`leaderCharacterGUID` / `OwnerPlayerName`), syncs remote leader position & `zLevel`, and adds cross-player companion healing/rescue (`HEAL` packet sync).
  3. **Bug 3 (Companions not shooting hostile human NPCs):** Native `GOAPAgent.UpdateAgentSight` (`0x679CC3`) checks `(target.camp % 10) == (self.camp % 10)`, treating Looters (`camp = 21`, `21 % 10 == 1`) as same-camp allies of companions (`camp = 1`). Furthermore, `GOAPGoal_WarningHumanEnemy` (`0x8B1AB0`, priority 100) preempted `EliminateThreat`, and human `MonsterAttr` (`201`/`202`) lacked threat values. Fixed by remapping Looter `camp = 21 -> 23`, configuring `MonsterAttr(201/202)` threat values (`>= 25` threat, `>= 28m` range), suppressing `GOAPGoal_WarningHumanEnemy.IsValid` for player teammates, guarding `SetThreatData` against duplicate `threatDataDic` keys, and setting `hasTargetEnemy` / `targetEnemyInSight` / `isThreatened`.
  4. **Full MP Container Category & Doctrine Sync:** Syncs box categories (`ContainerRuleProfile`) and companion doctrines across Host and Clients via `TerrainObjectData` property slot `7` (`SC14:...`) and silent `MsgChat` packets (`\u200B[SC14]|BOX|...`, `NPC|...`, `HEAL|...`, `SORT`, `LOOT`, `REQ_SYNC`) intercepted before `NetChatSync.Append`.
- **Verification & Packaging:**
  - Build: 0 warnings, 0 errors (`--warnaserror`).
  - Final DLL SHA-256: `557cd4e0341cb089c4f669b72fbeab5c7e4ea9618e63ec6c7cb506fa12bd9be8` (41 Harmony patches, `[SelfVerify] PASS v1.4.0`).
  - Live in-engine verification (`docs/combat-acceptance-1.4.0.log`): Phase 0 (8m Zombie shot in 1.65s), Phase 1 (12m Zombie shot in 0.29s), Phase 2 (StopFire 0 shots), MP Sync & Warning checks PASS, Phase 3 (8m Hostile Human NPC `Survivor(Clone)` acquired in 0.01s, rifle shot in 1.01s), 0 errors/exceptions.
  - Release ZIP: `dist/ZedZoneSmartCompanions-1.4.0.zip` (`1,639,881` bytes, SHA-256 `8be98fb41fe31628ec72cc21f973dafb9520531ad54ebb0fe3c88fc1e1be8b9f`).
  - `BOOSTY_1.4.0.md` queued via `queue.py add`.

## 1.4.1 World Container Discovery, Per-Box Isolation & Physical Item Carrying — completed (2026-11-10)
- **Root-Cause Analysis & Fixes:**
  1. **World Container Discovery Without Opening Chests (`CollectWorldTerrainObjects`):** Previously `ScanNearbyContainers()` only scanned `GameController.instance.terrainObjectsParent`, which had `0` chunk/building chests, and read stale `LootInventoryPanel.CurrentOpenInventoryData` (`0.0m`) even when `LootInventoryPanel` was closed. Fixed by scanning `MapController.instance.currentChunkList` (`chunkData.terrainObjectListTemp` + `chunkData.terrainObjectParent`), `BasicBuilding.ActiveObjects` (`building.terrainObjectParent` + `floor.insideTerrainObjectList` + `floor.terrainObjectParent`), and `BasicItem.ActiveObjects` (deployed ground containers), calling `EnsureLootGenerated()` / `EnsureLootGeneratedNet()` on unopened furniture/fridge chests, and auto-selecting the nearest chest when **F8** opens.
  2. **Unique Per-Box Identification (Fixing Shared Drop-Off / Category Bug):** Replaced `"unknown_box"` fallback with a 1-to-1 `InventoryData <-> TerrainObject` registry (`KnownInvToTerrainObj`, `KnownInvToStableId`, `KnownStableIdToInv`) and unique IDs (`box_{rx100}_{ry100}_{z}_{attrId}_{standVz}_{guid}`) plus `[x,y]` coordinate labels in **F8**.
  3. **Physical Companion Item Carrying via Invisible Carry Buffer (`CarryBuffer`):** Companions no longer teleport items between chests. In Phase 1 (`WalkToSource`), the companion walks to the source chest (`GOAPAction_FollowLeader.Execute` redirected + per-frame `TickActiveSortingMovementEveryFrame`) and pulls up to 10 item stacks into `st.CarryBuffer` (separate from their main backpack/weapons). In Phase 2 (`WalkToDestination`), the companion walks to each matching destination chest, deposits the carried items, and compacts the grid (`AutoSortMode.Dense`). `FlushCarryBufferSafely` returns all in-transit items if combat interrupts or the game exits.
- **Verification & Packaging:**
  - Build: 0 warnings, 0 errors (`--warnaserror`).
  - Final DLL SHA-256: `cfb9a1ec0c1ec4fb5291b8def4a425b43d3e56aa35fa443da672ca9cac1f680c` (43 Harmony patches, `[SelfVerify] PASS v1.4.1`).
  - Live in-engine verification (`docs/combat-acceptance-1.4.1.log`): `ScanNearbyContainers` discovered **133 unique containers** in player base without opening them (`0` duplicates, `0` `"unknown_box"`), `CarryBuffer` roundtrip PASS, Phases 0–3 (8m/12m Zombie, StopFire, 8m Hostile Human NPC) PASS, 0 errors/exceptions.
  - Release ZIP: `dist/ZedZoneSmartCompanions-1.4.1.zip` (`1,653,245` bytes, SHA-256 `30d81c84fef30ca45fe715cac07995ed85a7335e9545b76965cf9db013f3b61a`).

## Loader attribution correction — prepared (2026-11-10)
- Removed the third-party Code Mod Loader from the misleading "My ZED ZONE mods" section in all three Workshop descriptions and the description generator (`tools/prepare_v131.py`).
- Kept the loader as an explicitly third-party required dependency in EN/RU/ZH descriptions and READMEs; Smart Companions copyright, MIT license and druid authorship/testing footer are unchanged.
- Documentation-only change; binaries, versions and existing release archives are untouched. Steam upload and repository publication remain with the release owner.

## 1.4.2 ItemCategorizer Fix, Explicit Base Box Selection, 3-Mode F8 Filter & Zero-Overflow Sorting — completed (2026-11-10)
- **Root-Cause Analysis & Fixes (post-game update `2026-11-10 08:49`):**
  1. **Fixed `ItemCategorizer.HasFeature` Classifying All Items as `[Medicine]` (`0x13A9D30`):** Native `ItemAttr.GetItemFeatureByFeatureType(ItemFeatureType)` (`0x13A9D30`) falls back to `ItemManager.instance.GetItemFeatureByFeatureType` (non-null for all features) when `this.itemFeatureDataDic.ContainsKey` is false. Because `ClassifyItem` called `HasFeature(attr, ItemFeatureType.Bandage)` first, every item with a non-null `ItemAttr` was misclassified as `StorageCategory.Medicine`! Fixed by checking only `attr.itemFeatures.Contains(ft)` and `attr.itemFeatureDataDic.ContainsKey(ft)`.
  2. **Sort Only Player-Marked Base Chests (`IsMarkedByPlayer`) & 3-Mode F8 Filter:** Added `ContainerRuleProfile.IsMarkedByPlayer` (`[*] Отмечен как ящик моей базы`), automatically enabled when toggling any category or `Ящик-приёмник`, and migrated save format (`v1.4.2` / `SC142:` property prefix) to purge legacy `v1.4.1` `Medicine`-only auto-tags. Sorting (`F7`) now touches **only** player-marked chests. Added a 3-mode filter in **F8** Tab 2 (`Мои + у ног ≤2м` default, `Рядом ≤7м`, `Все 18м`).
  3. **Overflow-Free Compaction, Stack Merging & Full Drop-Off Unloading:** Replaced `AutoSorting(false, ...)` (which discarded overflow items when `executeDropFlag == false`) with `InventoryTransfers.SafeCompactInventory` (`TryAutoSortingWithoutOverflow`), added `TryDepositOrStackWhole` for stackable items, tracked `remainingFreeCells` per destination chest in `PickupBatchIntoCarryBuffer`, and added `InspectRemainingDropoffItems` so `F7` reports the exact remaining item count and missing categories when a Drop-off box isn't completely unloaded.
- **Verification & Packaging:**
  - Rebuilt against updated interop assemblies (`0` warnings, `0` errors).
  - Final DLL SHA-256: `bd26c9f67bac995a0477003b5cab9c9ff1f918e8c3c252cc44972a32977a341a` (43 Harmony patches, `[SelfVerify] PASS v1.4.2`).
  - Live in-engine verification (`docs/combat-acceptance-1.4.2.log`): Real `ItemAttr` Categorizer (`gun/knife/steak != Medicine`), Filtered UI, `CarryBuffer` roundtrip, and Phases 0–3 combat PASS with `0` errors/exceptions.
  - Release ZIP: `dist/ZedZoneSmartCompanions-1.4.2.zip` (`1,664,369` bytes, SHA-256 `8cb746e2500ce84abf2a3563d1f6dec620a264908272ceaf404f8a06fe47dfd9`).

## 1.5.0 Companion Dismissal Fix, Draggable UI, Squad Limit (15), AVO Compatibility & CollectResource Overhaul — completed (2026-11-10)
- **Root-Cause Analysis & Fixes (per `docs/PLAN_1.5.0.md`):**
  1. **Block 1 (QuitTeam / RemoveTeamNPC / UnFollowPlayer Dismissal Fix):** Hooked `CharacterData.RemoveTeamNPC`, `CharacterData.AddTeamNPC`, `GOAPNPCData.ExecuteNPCCommand("QuitTeam" / "JoinPlayerTeam")`, and `GOAPAgent.SetLeader(null)`. `MultiplayerSyncSystem.OnCompanionDismissed` flushes carried items (`FlushCarryBufferSafely`), clears `OwnerCharacterId` / `OwnerPlayerName`, sets `IsDismissedOrNotInTeam = true`, clears `agent.leaderCharacter = null` and `agentState["hasLeader"] = false`, and `SyncCompanionOwnerAndLeader` never restores a blank `leaderCharacterGUID` unless the NPC is still in `GOAPNPCManager.instance.teammateNPCs` or `teamNPCGuids`.
  2. **Block 2 (Draggable UI & Safe Non-Overlapping Default Positions):** Added mouse drag-and-drop (`HandleWindowDrag`) to `MainHubWindow [F8]`, `ChestCategoryBar` (expanded & collapsed), and `HudBadge` (expanded & collapsed) with persistent coordinates in `CompanionConfigStore` and `ResetUiPositions()`. Moved default `HudBadge` out of the top-right minimap area to upper left-center (`[-]` collapse to `F8` pill, `[x]` hide), and moved default `ChestCategoryBar` to bottom-center so it never overlaps the inventory header or backpack sort button. Updated `IsPointerOverOverlay` to use live dynamic `Rect`s and active drag state.
  3. **Block 3 (Configurable `MaxTeamSize` up to 15 & `AVO Expanded` Compatibility):** Added `MaxTeamSize` (`0 = Auto/3/AVO`, `4`, `6`, `8`, `10`, `12`, `15`) in **F8** Tab 1 & Tab 3 (`CharacterData.maxTeamNPCNumber`), plus automatic + manual `AVO Expanded` (`3836458339`) detection switching the ration hotkey from `F6` to `Alt + F6`.
  4. **Block 4 (`Basic.CollectResource` / `CollectSpecifiedItem` & Base Chest Protection):** Patched `GOAPGoal_FollowLeader.GetPriority` to stay at `1.5f` up to `42 m` during `CollectResource` / `CollectSpecifiedItem`, patched `GOAPAgentState.IsTeammateScavengeRestricted` (`false`), protected all player-marked/player-built base chests in `GOAPAgentState.IsContainerSearchableByNPC` (`false`), and extended `AutoLootSystem.CommandSweepNearbyLoot` to scavenge unmarked wild containers nearby.
  5. **Block 5 (Obstacle-Aware Carry Pathing & Cache Pruning):** Switches to pathfinding `agent.MoveTo(st.TargetContainerPos, 1.4f, true)` when `agent.isStuck` during carry jobs, and prunes destroyed `TerrainObject` pointers in `BaseSortingSystem.PruneStaleCacheEntries()`.
- **Verification & Packaging:**
  - Build: `0` warnings, `0` errors (`--warnaserror`).
  - Final DLL SHA-256: `059393d525389a104734d0a78f2547666abbeb4352f725051859668f09facbc8` (49 Harmony patches, `[SelfVerify] PASS v1.5.0`).
  - Live in-engine verification (`docs/combat-acceptance-1.5.0.log`): `QuitTeam` Dismissal, Draggable UI, `MaxTeamSize=12`, `CollectResource` & Base Chest Protection, Real `ItemAttr` Categorizer, Filtered UI, `CarryBuffer`, and Phases 0–3 combat PASS (`0` errors/exceptions).

- **Publication & Verification (2026-11-10):**
  - **GitHub Release (`v1.4.2`):** https://github.com/druidqwerty/ZedZoneSmartCompanions/releases/tag/v1.4.2
  - **Steam Workshop (`3836613312`):** https://steamcommunity.com/sharedfiles/filedetails/?id=3836613312 (`visibility=0` public, `file_size=676060`, `time_updated=1794308487`). EN/RU/ZH descriptions updated and SDK-verified (`docs/publication-1.4.2.json`): removed misleading "My ZED ZONE mods: Code Mod Loader" section, explicitly credited `ZED ZONE Code Mod Loader` (`3834614258`) as a third-party dependency (`not a mod by druidqwerty`), and preserved the `© 2026 druidqwerty` MIT license & authorship footer.
  - **Boosty:** https://boosty.to/lrgpp/posts/20a8456b-8b21-4e68-9747-48f9e9cc8d1c (`published=true`, `anonymousAccess=true`, verified via `boosty_post.py check`).




## 1.4.2 publication completed (2026-11-10)
- Published verified 1.4.2 content, preview and EN/RU/ZH descriptions to existing Workshop item 3836613312. Anonymous API: result1, public visibility0, banned0, file_size676060. Fresh uncached ISteamUGC queries confirmed all three complete locale descriptions and titles match staging, with required child3834614258 preserved.
- Removed third-party Code Mod Loader from misleading My Mods advertising; retained explicit third-party install requirement, MIT and druid authorship/testing footer. Updated README install archive names to1.4.2.
- GitHub release already public; independently downloaded anonymous ZIP matched1664369bytes SHA2568cb746e2500ce84abf2a3563d1f6dec620a264908272ceaf404f8a06fe47dfd9, manifest1.4.2 and verified DLLbd26c9f67bac995a0477003b5cab9c9ff1f918e8c3c252cc44972a32977a341a. Existing release archive left immutable.
- Published EN/RU player-facing Boosty card directly (not queued): https://boosty.to/lrgpp/posts/20a8456b-8b21-4e68-9747-48f9e9cc8d1c . API200/publishedtrue, anonymous access and both language markers plus Workshop link PASS; browser post snapshot confirms links.
- Removed this project's completed/superseded pending Boosty1.3.2,1.4.0,1.4.1,1.4.2 queue entries; unrelated projects and scheduler states unchanged.
- Evidence docs/publication-1.4.2.json. Steam HTML429 and browser screenshot relay timeout prevent claiming visual screenshots; server locale text/dependencies, public file state, archive and Boosty contents verified.

## 1.5.1 Experimental publication completed (2026-11-11)
- Owner explicitly authorized publication (`публикуй`) ahead of the two-player co-op test; published as an explicitly labeled experimental update without claiming client NPC visibility is fixed.
- **Steam Workshop (`3836613312`):** https://steamcommunity.com/sharedfiles/filedetails/?id=3836613312 (`result=1`, `visibility=0` public, `banned=0`, `file_size=706780`, `time_updated=1794351752`). Anonymous `english`, `russian`, and `schinese` HTML fetches all returned `HTTP 200` with the `1.5.1 Experimental` titles, explicit co-op caveat, and required dependency `3834614258`. Local subscribed Workshop cache synced to `1.5.1` (`3252934c6414f4b8d3a69d6f35146ed8192aa109817038a989e30fc1a3f5b53b`).
- **GitHub Prerelease (`v1.5.1`):** https://github.com/druidqwerty/ZedZoneSmartCompanions/releases/tag/v1.5.1 — anonymous download of `ZedZoneSmartCompanions-1.5.1.zip` verified (`706,997` bytes, ZIP SHA-256 `5a7edbc2e1e3d0f21d9a8690272017ddb842c8a3980d058cb35065c6299a8180`, embedded DLL SHA-256 `3252934c6414f4b8d3a69d6f35146ed8192aa109817038a989e30fc1a3f5b53b`).
- **Boosty queue:** `BOOSTY_1.5.1.md` queued via `queue.py add` for automatic publication on https://boosty.to/lrgpp.
- Evidence recorded in `docs/publication-1.5.1.json`. Real two-player co-op visibility verification remains open.

## 1.6.0 Full Forensic Audit & Clean Rebuild — completed locally (2026-11-11)
- **Audit & Root-Cause Disassembly (`GameAssembly.dll` + `resources.assets` + `Player-prev.log`):**
  1. **Fixed `MonsterAttr` ID Corruption (`0=Player`, `200=Looter`, `201=Survivor`, `202=SecurityGuard`):** Earlier weak-model code set `LooterMonsterAttrId = 202` (`Augmented Security Officer` cyborg) and ran `NormalizeHumanCharacterData(..., isLooterHint: true)` inside `SetThreatData_Prefix` on **all** `HumanCharacterController`s (including the local/remote player whose native `characterAttrId` is `0`), plus inflated peaceful `Survivor(201)` `MonsterAttr` threat values globally. Fixed `LooterMonsterAttrId = 200`, added `IsAnyPlayerCharacterData` hard guard (local + remote players), added automatic repair for legacy `202` on non-guard humans back to `201`/`200`, and restricted `MonsterAttr` threat setup to `Looter(200)` only.
  2. **Fixed Puppet `InventoryData` NRE (`2,897` `LateUpdate` NREs in `Player-prev.log`) & Skipped `GameController.AddCharacter`:** Native `NetPlayerSync.ApplyEquipmentVisuals` (`0xC0E440`) called `EquipRangedWeapon` on remote player puppets without allocating `characterData.inventoryData` (`+0x80`), throwing `NullReferenceException`. Earlier `HumanNpcEquipmentGuard` was gated behind `IsMultiplayerOnline`, missing companions initialized before hosting (`orlov` `469`, `Time` `461`, `Jason` `445`) and missing `EquipMeleeWeapon` (`Charles` `309`, `Sarah` `302`). Rebuilt `HumanNpcEquipmentGuard` to cover all non-local-player humans regardless of `IsMultiplayerOnline`, auto-allocate backing `InventoryData`, clean up half-equipped state on failure, guard `UpdateHand_RangedWeapon` on `rangedWeapon`/`weaponAttr`/`characterData`/`hand1Elbow`/`hand2Elbow`/`hand1Transform`/`hand2Transform`, and rescue active host NPCs missing from `GameController.characterList`.
  3. **Fixed `StopFire`/`Passive` Cease-Fire Leak, Friendly Human Threat Zeroing, Wild Leader False-Positive, Ghost Threat Pruning & Chat Hotkey Gating:** Added `CeaseFireEliminateThreatGate` (`GOAPGoal_EliminateThreat.IsValid` + `GetPriority`), moved friendly-human `score = 0f` guard above `Passive` in `SmartCombatAI.AdjustThreatScore`, pruned inactive/culled (`!activeInHierarchy`) threats in `CombatResponse.Refresh`, required `IsAnyAlliedPlayerCharacterId` in `GOAPAgent_IsPlayerTeammate_Postfix`, fixed `CheckPlayerRearFlank`/`CountNearbyHostiles` via `IsActualHostileCharacter`, added `NPC_DISMISS` & `AutoCompact` MP sync, and gated `F6`/`F7`/`F8`/`F9` on `NetChatBar.isTypingChat` + live `playerCharacter` (`Esc` closes `F8`).
- **Build & Live Engine Verification (`docs/verification-1.6.0.md`, `docs/combat-acceptance-1.6.0.log`):**
  - Build: `dotnet build -c Release -t:Rebuild --no-restore -warnaserror` -> `0 warnings, 0 errors`.
  - Final DLL SHA-256: `52330628d659b0213be8803ec47152930977ebbef2e1ec978fe3d99f526393dd` (`358,400` bytes, `55` Harmony patches, `[SelfVerify] PASS v1.6.0`).
  - Live ZED ZONE engine acceptance: Phases 0–3 (`8m` & `12m` Zombie ranged shots, `StopFire` negative test, `8m` Hostile Human `Looter(200)` ranged shot) + all `v1.6.0` regression checks `PASS`; `0` weapon/hand IK NREs in `Player.log`; `8,383 / 8,383` real `GameData` save files SHA-256 identical before and after (`gamedata_identical: true`).
  - Staged locally in `workshop/Contents` and local Workshop cache (`3836613312`), with `1.5.1` backup preserved at `backups/v160-before-live/3836613312` and private co-op test zip at `backups/SmartCompanions-1.6.0-coop-test.zip` (`139,980` bytes, SHA-256 `e13f4fdc699a4c54a363b5083c7485d5f6d15d8f7bdf09da935ca58d0f6d6f25`).
- **Publication & Verification (2026-11-11):**
  - **GitHub Release (`v1.6.0`):** https://github.com/druidqwerty/ZedZoneSmartCompanions/releases/tag/v1.6.0 (commit `c1b5ba6`). Anonymous download of `ZedZoneSmartCompanions-1.6.0.zip` verified (`710,752` bytes, ZIP SHA-256 `2930b61a8761a2c6020ea2f1e7b02eac3a31907ffaee7c842a1b58597e5e9cf0`, embedded DLL SHA-256 `52330628d659b0213be8803ec47152930977ebbef2e1ec978fe3d99f526393dd`).
  - **Steam Workshop (`3836613312`):** https://steamcommunity.com/sharedfiles/filedetails/?id=3836613312 (`result=1`, `visibility=0` public, `banned=0`, `file_size=717008`, `time_updated=1794358821`). Anonymous `english`, `russian`, and `schinese` HTML checks returned `HTTP 200` with `1.6.0` titles/descriptions and required dependency `3834614258`. Local Workshop subscription cache synced to `1.6.0`.
  - **Boosty auto-queue:** `BOOSTY_1.6.0.md` queued via `queue.py add` (superseded unpublished `BOOSTY_1.5.1.md` entry removed; unrelated projects untouched).
  - Evidence recorded in `docs/publication-1.6.0.json`. Real two-player host+client human NPC visibility remains open for live co-op confirmation.

## 1.7.0 True Physical Looting & Item Transfer (Zero Item Teleportation) — completed (2026-11-11)
- **Root-Cause Analysis & Implementation:**
  1. **Unified Physical Movement & Surface-Distance Interaction (`PhysicalMovementHelper.cs`):** All companion physical tasks (ground/corpse/wild-container looting, base chest sorting, and base chores) now run through `GOAPAgent.UpdateGoal -> PhysicalMovementHelper.TickPhysicalFrameForAgent` using `ComputeSurfaceDistance(selfPos, targetPos, targetAnchor)` (`Collider2D.ClosestPoint`) so large shelves/chests measure distance to their outer edge rather than interior center, with A* obstacle pathfinding (`agent.MoveTo`) and a `0.35s–0.45s` arrival interaction pause within `MaxReachableInteractRadius = 2.45m`.
  2. **Physical Ground, Corpse & Wild-Container Loot Queue (`AutoLootSystem_JobRunner.cs`, `AutoLootSystem_Transfer.cs`):** Removed instant pickup loops in `CommandSweepNearbyLoot`; companions now build a distance-ordered `st.LootQueue` and physically walk to each ground item, corpse, or unmarked wild container before transferring items at `<= 2.45m`.
  3. **Physical Base Chest Carry & Non-Teleporting Rollback (`BaseSortingSystem_Worker.cs`, `BaseSortingSystem_PhysicalCarry.cs`, `BaseSortingSystem_CarryOps.cs`, `BaseChoreSystem.cs`):** Removed the instant-sort button (`⚡ Instant Sort`) and remote chore fallback; if combat interrupts a carry job or a destination chest is unreachable, `ReturnCarryBufferWithoutTeleport` keeps items in the companion's pack or drops them at their feet instead of teleporting items back across the base.
- **Build & 6-Phase Live Engine Verification (`docs/verification-1.7.0.md`, `docs/combat-acceptance-1.7.0.log`):**
  - Build: `dotnet build -c Release -t:Rebuild --no-restore -warnaserror` -> `0 warnings, 0 errors`.
  - Final DLL SHA-256: `e2fefde9349acec87fb5f20792eb96f7ee1bfd81f8cca93d12ea15ff63017224` (`371,200` bytes, `57` Harmony patches, `[SelfVerify] PASS v1.7.0`).
  - Live ZED ZONE engine 6-phase acceptance: Phases 0–3 (`8m` & `12m` Zombie ranged shots, `StopFire` negative test, `8m` Hostile Human `Looter(200)` ranged shot) + Phase A (`6.77m` Ground Loot Walk, `arrivalDist = 1.40m`, `0` teleports) + Phase B (`1.64m` Chest-to-Chest Carry Walk, `minSrcDist = 0.45m`, `minDestDist = 1.56m`, `0` teleports) `PASS`; `0` weapon/hand IK NREs in `Player.log`; `8,386 / 8,386` real `GameData` save files SHA-256 identical (`gamedata_identical: true`).
- **Publication & Verification (2026-11-11):**
  - **GitHub Release (`v1.7.0`):** https://github.com/druidqwerty/ZedZoneSmartCompanions/releases/tag/v1.7.0 (commit `66191f5`). Release asset `ZedZoneSmartCompanions-1.7.0.zip` verified (`715,212` bytes, ZIP SHA-256 `e1bba9f466744566201a8749522ab07a4bb792bd1fb2b672a569e119dd408059`, embedded DLL SHA-256 `e2fefde9349acec87fb5f20792eb96f7ee1bfd81f8cca93d12ea15ff63017224`).
  - **Steam Workshop (`3836613312`):** https://steamcommunity.com/sharedfiles/filedetails/?id=3836613312 (`result=1`, `visibility=0` public, `banned=0`, `file_size=742606`, `time_updated=1794402000`). Localized `english`, `russian`, and `schinese` pages uploaded and verified with required dependency `3834614258`. Local Workshop subscription cache synced to `1.7.0`.
  - **Boosty auto-queue:** `BOOSTY_1.7.0.md` queued via `queue.py add` (superseded pending `BOOSTY_1.6.0.md` entry removed).
  - Evidence recorded in `docs/publication-1.7.0.json`.


## 1.8.0 Adaptive UI refresh — in progress (2026-11-11)
- Goal: owner-requested UI redesign and multi-resolution support; preserve verified 1.7.0 gameplay.
- Preflight: clean repository, 1.7.0 released; existing IMGUI/font/clipping/input helpers are the adequate solution (no new UI framework/dependency). No existing graphify index; targeted source inspection used.
- SmartCompanionsUI_Display.cs: added logical viewport, auto/manual 75–200% scale capped to fit, live repositioning, localized display controls.
- SmartCompanionsUI.cs / Runtime.cs: logical coordinates, 960x660 hub, teal/neutral theme, larger type, physical-pixel input conversion and bounds guards.
- CompanionModels.cs: backward-compatible UiScale persistence, invalid numeric values sanitized.
- In parallel: Hub redesign (4 tabs and grouped settings); UiSmoke graphical multi-resolution/language coverage.
- Next: integrate, build warnings-as-errors, run graphical smoke in isolated fixtures, inspect screenshots, document verification; publish only a verified candidate.
- Saves/gameplay and existing released Workshop install unchanged so far. Never ship the test plugin.
- Hub redesign completed: four tabs, full-width grouped settings, measured speech rows, flexible commands/cards. Build passes warnings-as-errors.
- Review fixes: Auto minimum100% (then screen fit); modal hub hides chest overlay to prevent click-through; closing hub releases active drag/scroll; compact chest labels and RU HUD label.
- Initial graphical attempt stopped before cases to incorporate review fixes; second uncovered test-only partial-class static initializer ordering (UiSmokeRunner .cctor NRE). Both runners restored original install/config/log files and Screenmanager prefs; GameData8386/8386 unchanged. Harness fix in progress, not a production UI failure.
- Graphical 720p screenshot inspected: new layout renders correctly, shortened squad-cap label after spotting wrapping. Two synthetic event attempts failed identically because changing GUI.matrix resets the native cached Event mouse to(0,0) even at scale1. Switched test method (native coordinate roundtrip + logical-event handler tests); not a demonstrated production pointer failure. Both attempts restored all originals and8386 save hashes. No release yet.
- Primary graphical matrix is now running successfully: PID84944, runner session38834, backups/ui180-20261111-200144 (270 cases incl6 resolutions+manual75/200). Observed1280x720,1920x1080,2560x1440,3840x2160,3440x1440 actual backbuffers; native coordinate roundtrip, pointer gates and rendering PASS so far. Synthetic Event injection abandoned (engine noops), not counted as verified drag input.
- Visual review found container list44px rows and compact chest-bar labels clipping. Source now fixes dynamic measured rows,4-column×3-row chest categories,202px panel height, concise captions and CJK squad cap. IMPORTANT: these source fixes are NOT in current running DLL; rebuild AFTER runner exits/restores, then final verification.
- Separate real-window PostMessage OS pointer probe being prepared in tools/UiSmoke; no live world loaded. Final release still pending.
- First matrix COMPLETE270/270; all8386 save files, original install/config/logs and screen prefs restored. Evidence backups/ui180-20261111-200144.
- Final production rebuild after visual fixes:0warnings/0errors; DLL SHA2560f1aa6c6663f53ac86116cf67b90befa33cd34377e76211a95213bd0f64b9462. Needs final matrix and actual-window input probe before packaging.
- FINAL ACCEPTANCE:270/270 unique cases verified on DLL0f1aa6c6663f53ac86116cf67b90befa33cd34377e76211a95213bd0f64b9462. Segments244+26 (ui180-20261111-200813 and201617); minimized window paused first run, final coverage has no gaps/duplicates. Eight final screenshots visually reviewed; zero UI fallbacks. Native57patches/SelfVerifyPASS.
- OS probes ui180-20261111-201703 and201740:1920x1080 at75% andrequested200%(effective161.68%) passed real tab clicks, scrollbar buttons, scaled title drag/release andclose. Background WM_MOUSEWHEEL location was outsideviewport, not counted; optional additionalprobe didnotreachready, safely stopped. No production changes to compensate for injection limits.
- All runs restored installs/config/logs/screenpreferences and kept8386/8386 GameData hashes unchanged. Temp testplugin removed. Verification scope inertengineUI, not new loadedworld/co-op acceptance.
- Packaged exactverifiedDLL and inspected screenshots:dist/ZedZoneSmartCompanions-1.8.0.zip4574927bytes SHA256e97121bb4c11ac2f34fcf7d9cf2d3d0883f839c2faac889b2056b8c718587761. Packaging validates embeddedDLL/manifests and excludes harness. Ready for authorized release sync.
- GitHub sync blocked at network proxy: git push/ls-remote (including HTTP1.1) returned `Recv failure: Connection was reset`; gh API identifies127.0.0.1:10809 resetting connection. Stopped same failing route after3 attempts. Commitb023494 remains local; no public1.8release yet. Checking direct per-process connection without changing persistent proxy/OpenClaw config.
- Installed verified 1.8.0 to `G:/Steam/steamapps/common/ZED ZONE/Mods/SmartCompanions`; DLL and manifest checked. Rollback 1.7.0: `backups/before-install-1.8.0`. The public Workshop cache remains 1.7.0.
- **Publication blocked:** direct GitHub HTTPS also fails with `EOF occurred in violation of protocol (_ssl.c:997)`. No persistent network or OpenClaw settings changed. GitHub push/release, Steam upload and Boosty queue have NOT completed. Public release remains 1.7.0. Status: `docs/publication-1.8.0.json`.
- **Next:** after connectivity recovers, inspect remote main and the v1.8.0 release before retrying. Push the prepared local commits, publish the exact verified ZIP, sync existing Steam item 3836613312 (public, dependency 3834614258, EN/RU/ZH), then queue BOOSTY_1.8.0.md and remove only the superseded pending 1.7.0 entry. The standing release authorization applies. Do not repeat completed verification or rebuild unless code changes.


## 1.8.0 publication resumed and completed (2026-11-11)
- Network recovered. Inspected remote main and missing release before changes; pushed existing commits b023494 and 682232d without rebuilding or repeating completed tests.
- Independent package audit passed. GitHub release v1.8.0 published with the original 4,574,927-byte ZIP. Anonymous download matches SHA-256 e97121bb4c11ac2f34fcf7d9cf2d3d0883f839c2faac889b2056b8c718587761; embedded DLL hash and manifest match verified 1.8.0.
- Steam item 3836613312 updated: EN/RU/ZH uploads succeeded; dependency 3834614258 retained (SDK result29). Anonymous API result1, visibility0, banned0, title1.8.0, size750812, time_updated1794418060. Requested native Steam DownloadItem: both subscribed DLL copies now match the verified 1.8.0 hash.
- Boosty: queued BOOSTY_1.8.0.md; removed only this project's superseded pending BOOSTY_1.7.0.md. Other projects untouched. Queue acceptance is not publication confirmation.
- Remaining verification boundary: Steam HTML EN/RU/ZH returned HTTP429; localized page rendering, footer and Required Items sidebar not claimed verified. Do not re-upload because of a read throttle. Evidence: docs/publication-1.8.0.json and docs/steam-verification-1.8.0.json.
- Release work complete. Only optional HTML recheck remains when Steam's rate limit clears; gameplay/co-op test boundaries are unchanged.


## Roadmap to 2.0.0 (owner request 2026-11-12: "разрабатывай вплоть до версии 2.0.0 в соответствии с планом и в релиз")
- 1.8.1 UI polish: DONE + published (status badges, block reasons, squad filters, hover hints). DLL e312809b..., ZIP 527c2a11..., 270/270 matrix backups/ui181-20261112-033113. Rejected first candidate (EN label wrap). Boosty 1.8.1 queued, superseded pending 1.8.0 removed.
- 1.9.0 co-op reliability: host-authoritative NPC packets (owner check + revision, reject -> host rebroadcast), view-only cards for others' companions. Pure decision table tested in UiSmoke ProtocolRegression. Live two-player still impossible locally.
- 2.0.0 base work board: roles (Any/Storekeeper/Scavenger/Camp/Off), global pause (keeps jobs + carried items), per-companion and global cancel, new WORK tab (index 4, display 2nd). WIP on branch v2-work.
- Gotchas: IL2CPP GUIContent has only (string, Texture, string) -> use UiTip(). .NET IO in pwsh uses process cwd -> Resolve-Path. UI matrix can stall at a case (stop process; runner rolls back; resume with --start-case=N --dll=...). tools/package_release.py <ver> <dll>.

## 2.0.0 published (2026-11-12) — roadmap 1.8.1 -> 2.0.0 COMPLETE
- 1.9.0 published: DLL dfc491ce..., ZIP a04a1cf6..., 270/270 + protocol 13/13 (backups/ui190-20261112-034004).
- 2.0.0 published: DLL 255b1941..., ZIP 7f772521..., live acceptance with mid-carry pause (backups/live-20261112-035652), 300/300 matrix (backups/ui200-20261112-035736). Rejected 3 candidates: tofu glyphs (U+23F8/25B6, lock), stale tooltip x2.
- Steam API: 2.0.0 public, workshop cache synced; local Mods install = 2.0.0 (rollback backups/before-install-2.0.0).
- Boosty: cumulative BOOSTY_2.0.0 queued; pending 1.8.1/1.9.0 removed. Queue processor (agent main) idle since 2026-11-10.
- Gotchas: GUI.tooltip setter unreliable -> TipsThisDraw registry; strip glyphs via UiSafe (Font.HasCharacter); run_live_acceptance.py restores Workshop folder (old run_live170 did not).
- Open: real 2-player co-op test; mouse wheel injection; long soak of roles/pause.

## 2.1.0 Tactical squad control published (2026-11-12)
- DLL 0e337104c3bb14b2c30fa390dde67a9e2490b62b832f13a6d0be3ebffd640fc9, ZIP 13f9c49eaa26e79790cc3b3d0be8e869789f0ea02864d3712d2663ebe91e688d.
- Live acceptance PASS (backups/live-20261112-152155): combat + physical carry + HoldPosition (0.00m drift) + FallBackHere (7.17m run) + CoverSector.
- UI matrix PASS 300/300 + TacticalRegression 16/16 + ProtocolRegression 13/13 (backups/ui210-20261112-152316).
- Published to GitHub v2.1.0, Steam 3836613312 (public), Boosty BOOSTY_2.1.0.md queued.

## 2.2.0 Specializations, reserves & loot zones published (2026-11-12)
- DLL e1e33e40094c84b4a9b56c994124faa670a20b784e229b5e3f5ed140b57a549c, ZIP 444ca049f7038675c63305ec0d16c13883cca7f1e517bd4202a79ee3352bf75c.
- Rejected 5db1e54c... after screenshot inspection caught RU role button wrap; fixed with concise Work-row labels & 26px buttons.
- Live acceptance PASS (backups/live-20261112-154729): combat + physical carry + tactical + live ItemData backpack reserve protection + rare-steak ration guard.
- UI matrix PASS 300/300 + SpecializationRegression 12/12 + TacticalRegression 16/16 + ProtocolRegression 13/13 (backups/ui220-20261112-155349).
- Published to GitHub v2.2.0, Steam 3836613312 (public), Boosty BOOSTY_2.2.0.md queued.

## 2.3.0 Performance, 15-NPC scale, AVO & diagnostics published (2026-11-12) — FULL ROADMAP COMPLETE
- DLL 1274472a79bf91cfc37cb57c5922569f088b5f7b3b1de5cad201aef7c6bd925d, ZIP 477f2a3d7fd08eca8c10cfe5dd255800986f100bfb33a5c527df96091ed2e05d.
- Live acceptance & soak PASS (backups/live-20261112-161122): 80-chest/960-item warehouse routed in 0.11ms (2,897 memo hits), 20-cycle live soak, area-transition CarryBuffer safety flush, co-op reconnect sync, live zero-PII diagnostic audit.
- UI matrix PASS 300/300 + ScaleAndPrivacyRegression 14/14 + SpecializationRegression 12/12 + TacticalRegression 16/16 + ProtocolRegression 13/13 (backups/ui230-20261112-161229).
- Published to GitHub v2.3.0, Steam 3836613312 (public, both local Workshop DLL copies verified), local Mods/SmartCompanions updated to 2.3.0 (rollback backups/before-install-2.3.0), cumulative BOOSTY_2.3.0.md queued.
- Open verification boundaries: real two-player host + client session (human NPC visibility & live co-op sync) and automated mouse-wheel injection.

## 2.4.0 Camp garrison, safe gear handover & co-op telemetry published (2026-11-13)
- Built via Antigravity /boost (DeepCoder) + coordinator verification: DLL 3259a25c463adf8893e9af393314ae82d8b67f1a160735706be6ed3109e697b5, ZIP 9c2e296f56cadcd8725b62aae4693147c322ed51acd38621d5d7b122abd577b7.
- Live acceptance PASS (backups/live-20261113-022051): Camp Garrison hold (0.40m within anchor while player raided 12m away) + SafeDismiss physical walk (4.77m, 0 teleports) & gear handover.
- UI matrix PASS 300/300 (backups/ui240-20261113-022229 + 023134) + GarrisonRegression 8/8.
- Published to GitHub v2.4.0, Steam 3836613312 (public), Boosty BOOSTY_2.4.0.md queued.

## 2.5.0 Field tactics 2.0 published (2026-11-13)
- Built via Antigravity /boost (DeepCoder) + coordinator verification: DLL 9527234181900a03a26ee0c4db28f5e8ea4262ccf1558891f0b0fa788f436c70, ZIP e7ca2468151af31588dbbd3362af2eb003a9b44c4055661eccae9999cc1b2f6b.
- Rejected 4ef74d86... after screenshot review caught RU formation button wrap; shortened to concise formation label.
- Live acceptance PASS (backups/live-20261113-031142) + UI matrix PASS 300/300 uninterrupted (backups/ui250-20261113-031249) + FieldTacticsRegression.
- Published to GitHub v2.5.0, Steam 3836613312 (public), Boosty BOOSTY_2.5.0.md queued.

## 2.6.0 Autonomous survival (bio-masks, debuff care & sentry sleep shifts) published (2026-11-13)
- Built via Antigravity /boost (DeepCoder) + coordinator verification: DLL 08f0d48c42e5ca55420e697962225a1f36d3a1ab239de9ab8ba06b0ed78ed47e, ZIP 1fdf921604a509c3df06e4a8cb421b0fdecbcf9a579087d8c05cdd10bf684382.
- Added vSyncCount=0 & targetFrameRate=60 to LiveSmoke/UiSmoke so unfocused/sleeping monitor runs stay at 60 FPS.
- Live acceptance PASS (backups/live-20261113-111220) + UI matrix PASS 300/300 uninterrupted (backups/ui260-20261113-111528) + SurvivalRegression.
- Published to GitHub v2.6.0, Steam 3836613312 (public), Boosty BOOSTY_2.6.0.md queued.

## 2.7.0 Industrial base & power grid published (2026-11-13)
- Built via Antigravity /boost (DeepCoder) + coordinator verification: DLL 2c15a6ecfcbb3d12370412e075b802424e6d72ed090984b8f1f537c0ed2eeb84, ZIP 1c999824d3d041e6d3273f4de80412efe43c57fbe9526062ce61e4d6076d28d7.
- Live acceptance PASS (backups/live-20261113-132706) + UI matrix PASS 300/300 uninterrupted (backups/ui270-20261113-132922) + IndustryRegression.
- Published to GitHub v2.7.0, Steam 3836613312 (public), Boosty BOOSTY_2.7.0.md queued.

## 3.0.0 Expeditions milestone (vehicles, zLevel navigation & pet synergy) published (2026-11-13) — FULL v2.4.0–v3.0.0 ROADMAP COMPLETE
- Built via Antigravity /boost (DeepCoder) + coordinator verification: DLL 5b9ed3d28848a1f5dfd0be117a625da11d6a95e20eb3ce22807847bf0b8002ab, ZIP fca8bfbf550ff01a6cf58bbff93d2f64136358e755a1fa401c4788103db38dba.
- Live acceptance PASS (backups/live-20261113-135603) + UI matrix PASS 300/300 uninterrupted (backups/ui300-20261113-142451) + all 9 regression suites (Expedition, Industry, Survival, FieldTactics, Garrison, ScaleAndPrivacy, Specialization, Tactical, Protocol).
- Published to GitHub v3.0.0, Steam 3836613312 (public, both local Workshop DLL copies verified), local Mods/SmartCompanions updated to 3.0.0 (rollback backups/before-install-3.0.0), cumulative BOOSTY_3.0.0.md queued.

## 3.0.1 Hotfix: native TeamNPCPanel dismissal purge & corridor navigation published (2026-11-14)
- Fixed Bug #1 (dismissed companion disappearing from F8 mod hub while remaining in native TeamNPCPanel): removed premature OnCompanionDismissed in ExecuteNPCCommand_Prefix that cleared leaderCharacterGUID before native OneTime.QuitTeam ran, and added explicit TeamNPCPanel.RemoveNPC + npcUIDic + RefreshHeaderCount + TeamNPCOverheadUI + SyncTeamUI cleanup.
- Fixed Bug #2 (companions bumping repeatedly into corridor/doorway walls): widened GOAPAgent.MoveTo internal 0.10m IsPathClear ray to 0.36m shoulder clearance (via bool IsPathClear prefix — never detour Il2CppSystem.ValueTuple-returning MoveTo directly!), added single-file LeaderTrail collapse in narrow corridors, and 7-angle wall-checked combat kiting/strafing/fire-line step-aside.
- DLL 849a81cde93e07559d455f9e80342ece00292c5dbef30e7fe04b9295fa913e9c, ZIP 673043616f40db58d09c5ab8d8454e6954687acd7297d05030b91aec4c9a13ce. Live acceptance PASS (backups/live-20261114-030555) + 300/300 UI matrix PASS (backups/ui301-20261114-030840). Published to GitHub v3.0.1, Steam 3836613312 (public, both local Workshop DLL copies verified), local Mods/SmartCompanions updated to 3.0.1, BOOSTY_3.0.1.md queued.

## 3.0.2 Steam Workshop community bugfix & QoL release published (2026-11-15)
- Audited all 28 Steam Workshop comments + 2 discussions + screenshot 3839760705 on item 3836613312 and resolved all 8 reported issues against ZED ZONE's 2026-11-15 regenerated `Assembly-CSharp.dll` (81 Harmony patches):
  1. **Startup WASD/Esc/UI input freeze:** replaced every read of ZED ZONE's lazy `LootInventoryPanel.instance` singleton getter (which instantiated `LootInventoryPanel` on frame 1 and locked `CharacterInput.instance.stopAllInput`) with `LootInventoryPanel._instance`.
  2. **Vehicle boarding, exit & seat-overflow restore:** replaced permanent `RosterMode = CampGarrison` mutation on seat overflow with transient `IsTransientVehicleOverflow` cleared unthrottled on exit, counted passengers across `isDriving || drivingVehicle`, skipped formation/yield/combat movement nudges while driving, and restored native `0.10m` `IsPathClear` clearance around vehicle hulls.
  3. **Long-range Hold Position & Camp Garrison (>100m):** patched `GOAPNPCData.isStayAtPositionOrder`, `GOAPNPCManager.IsStayingBehindOrder`, and `GOAPAction_FollowLeader.TryCatchUpTeleport`, clamped `GOAPGoal_FollowLeader.GetPriority <= 0.35f` at all distances, guarded `(0,0)` anchors, and made squad-wide hotkeys (`Alt+G`, `Alt+F`, `F6`, `F9`) skip `CampGarrison` defenders.
  4. **Co-op companion kneeling & revival:** scoped thread-local `NetworkManager.isOnline -> false` strictly around `IsNonPlayerNpcForAid` in `CharacterAidManager` & `PlayerAidInteract` on Host so zero-HP companions kneel instead of dying immediately, synced `NPC_DOWNED|<guid>|1/0` to clients, synced remote leader positions per frame, and added `[+] Revive` (`REVIVE_NPC`, `<= 4.6m`) in `F8 -> Squad`.
  5. **Loot hotkey:** added `Alt+F` world hotkey + RU/EN/ZH labels.
  6. **Stack merging:** added `InventoryTransfers.TryAddWholeWithStacking` (full merge in 0 new cells, partial top-up + remainder placement, `SafeCompactInventory` retry via `TryAutoSortingWithoutOverflow`, atomic rollback).
  7. **Hybrid `[Drop-off + Category]` chests, Coconut (`230`), & vehicle trunk unloading:** enabled marked `[Drop-off + Category]` chests as category destinations while keeping pure `[Drop-off]` chests (`14.0m` auto-dropoff radius) for raid drop-offs & vehicle trunk unloading (`BaseChoreSystem`), and classified Coconut (`230`) into `FreshFood`.
  8. **Reset All Settings:** added two-step `Reset All Settings to Default` button at the bottom of `F8 -> Settings` (`preserveContainerRules: true`).
- DLL `293f821e034ea0996a4c822e8e838d447a27d59c8d428ce0992293d9992206f8`, ZIP `b2b9b468e448bf754c72aed26fb2ba6956a40a46b861e445cc313c0c044d4070` (`4,198,405` bytes).
- Live gameplay acceptance PASS (`backups/live-20261115-214409`) + 300/300 graphical UI matrix & 10 deterministic regression suites PASS (`backups/ui302-20261115-214748`); 8,386/8,386 real `GameData` save files SHA-256 identical.
- Published to GitHub `v3.0.2` (commit `3b9136da0f450160916dcc13e6fab533769843ea`, public asset SHA-256 verified), Steam Workshop `3836613312` (`result=1`, `visibility=0`, `file_size=1096944`, `time_updated=1794769123`, EN/RU/ZH pages & 2 pinned discussions verified, both local Workshop cache DLL copies + `Mods\SmartCompanions\SmartCompanions.dll` verified), and `BOOSTY_3.0.2.md` queued in `queue.txt` (superseded `BOOSTY_3.0.1.md` removed).
- Open verification boundaries: real two-machine / two-account host + client session and automated hardware mouse-wheel injection.

## 3.1.0 — Fireteams, Camp Survival & Community Bugfixes (2026-11-17)

- Implemented v3.1.0 features and fixes: Fireteams (`Alpha` / `Bravo`, `Alt+1` / `Alt+2` / `Alt+3`), `AutoHarvestCrops`, `[?]` Quick Guide, `VehicleCombatCallout`, combat/cover/LOS priority over `FollowLeader`, camp chores gated on `Follow` + `HoldPosition` / `CoverDirection` leash, garrison / `SafeDismiss` chore cancellation and stall detection, and dual-inventory sorting / anti-wander / cursor guard hardening.
- Frozen release build (`0 warnings, 0 errors`): `SmartCompanions.dll` SHA-256 `8a4a942366bd509b5b84a2f4039a1b18afb52f08863c1d0d89c73e94dc879c5e`; release archive `dist/ZedZoneSmartCompanions-3.1.0.zip` (`6,878,678` bytes, SHA-256 `f218e4cb72ec9152e4b4575fd5ffa0a092235555ba9351b2507927543edb6eb5`, `18` entries, `testzip()` clean).
- Live acceptance Run #1 (`backups/live-20261117-012137`) and Run #2 (`backups/live-20261117-012242`) PASS (`[SelfVerify]`, `[CombatLive]`, `[PhysicalLive]`, `[TacticalLive]`, `[Soak230]`, `[GarrisonLive]`, `8,386/8,386` real `GameData` save files SHA-256 identical).
- Graphical UI matrix & regression PASS (`backups/ui310-20261117-012352`: 300/300 repaint cases + 3 QuickGuide PNGs, 11/11 deterministic regression suites, `8,386/8,386` saves identical, 9 representative PNGs copied to `docs/images/ui-3.1.0-*.png` and visually inspected); OS DPI/scale probes PASS (`backups/ui310-20261117-012928` at `0.75x`, `backups/ui310-20261117-012958` at `2.0x` -> `effective_scale=1.6167665`, `wheel_verified=false`, `8,386/8,386` saves identical).
- Synced `59` source files to `ZedModKit\src\SmartCompanions\`, installed `3.1.0` locally to `Mods\SmartCompanions\` (previous `3.0.2` backed up in `backups/before-install-3.1.0`), prepared store descriptions (`workshop*.txt`, `README*.md`, `docs/RELEASE_NOTES_3.1.0.md`, `docs/verification-3.1.0.md`, `BOOSTY_3.1.0.md`), and queued release sync (GitHub `v3.1.0`, Steam Workshop `3836613312`, Boosty `queue.txt`).
- Open verification boundaries: real two-machine / two-account host + client session and automated hardware mouse-wheel injection (`wheel_verified=false`).

## 3.1.1 — Patch 1.0.19 Compatibility, Native Save-Load Gate & Profile Self-Repair Hotfix (2026-11-17)

- Investigated Steam Workshop community report (`demonrik`: «теперь вообще не загружает») after ZED ZONE Patch `1.0.19` (`buildid 26711990`) and resolved all three root causes:
  1. **Native save/world loading gate (`SmartCompanionsRuntimeGate`):** gated `SmartCompanionsController.Update()`, survival/chore hooks, multiplayer NPC scans, IMGUI rendering, and player input blocking off in `MainMenu` and throughout `"Gaming"` scene / `GameInitPanel` / `MapController` chunk streaming (`Time.timeScale == 0.010f`, `isSoftPaused == true`) using raw `_instance` fields (`LoadingInfoPanel._instance`, `GameInitPanel._instance`, `GenericConfirmPanel._instance`, `LootInventoryPanel._instance`) and `[NoInlining]` interop wrappers so pathfinding (`EnforceSettledHoldPositionsEveryFrame`) and chunk `EnsureLootGenerated()` (`ScanNearbyContainers`) never run mid-load.
  2. **Patch `1.0.19` `/OPT:ICF` collision, fault-isolated Harmony patching & version-agnostic `AssemblyRef`:** audited all 86 patched targets in `GameAssembly.dll` (`141,103` MethodDefs), fixed the `/OPT:ICF` collision at `RVA 0x0567A10` (`GOAPAction_SearchForFood::Execute` shared with `SearchForMeleeWeapon` and `SearchForRangedWeapon`) via `__instance.TryCast<GOAPAction_SearchForFood>()` / `TryCast<GOAPAction_SearchForWater>()`, replaced `Harmony.PatchAll` with per-target `SafeHarmonyPatcher.PatchAssemblySafely`, wrapped **100%** of Harmony entrypoints in `[EH > 0]` `try/catch`, normalized `Assembly-CSharp` `AssemblyRef` (`2.0.0.668 -> 0.0.0.0` via `tools/normalize_assembly_refs.ps1` MSBuild post-build target), and removed duplicate `workshop/Contents/Mods/` staging.
  3. **Portrait mannequin player `CharacterData` corruption fix + automatic save self-repair:** caught in live `RealMenuLoad` (`CharacterData.GetHumanCharacterPortrait` spawning `HumanCharacterController` preview mannequins in `MainMenu` / `CharacterSelectOverlay` while `GameController.instance.gameData == null` and mutating player `characterAttrId: 0 -> 201`); gated `HumanCharacterController_Init_Prefix` (and `NetMonsterSync` serialize/deserialize hooks) on `InGameController.instance` + `GOAPAgent` and added `MultiplayerSyncSystem.SelfHealPlayerCharacterData` (`201 -> 0` on load).
- Frozen release build (`0 warnings, 0 errors`): `SmartCompanions.dll` SHA-256 `0e997ed19b4d014f9117c730560454cb23c9a571e267f68f5803e4ca1f4422ed`; release archive `dist/ZedZoneSmartCompanions-3.1.1.zip` (`4,105,930` bytes, SHA-256 `5d62bc61f555f21aa3906e7b77c85bf605cf6dc8c493c0e15366278c7c4c7320`, `16` entries, `testzip()` clean).
- Verified across **7** live engine runs on the frozen DLL (`8,386/8,386` real `GameData` save files SHA-256 identical on every run):
  - Real `MainMenu -> Sandbox -> Slot 5 -> CharacterSelectOverlay -> Gaming` native load Run #1 (`backups/menuload-20261117-101552`, `26.2s`) & Run #2 (`backups/menuload-20261117-101713`, `26.3s`) PASS (`timeScale 0.010 -> 1.000`, `sawGateBlockedDuringLoad=true`, player `characterAttrId 201->0` self-healed, live `F8` toggle & soak PASS).
  - Full live gameplay acceptance Run #1 (`backups/live-20261117-102345`, `57.7s`) & Run #2 (`backups/live-20261117-102507`, `59.8s`) PASS (`CombatLive`, `PhysicalLive`, `TacticalLive`, `Soak230`, `GarrisonLive`).
  - Graphical **300/300** UI matrix + 3 QuickGuide PNGs + **12/12** deterministic regression suites (`V311Regression` included) PASS (`backups/ui311-20261117-102849`), plus Win32 OS input probes at `0.75x` (`backups/ui311-20261117-103750`) and `2.0x` (`backups/ui311-20261117-103840`, `effective_scale=1.6167665`, `wheel_verified=false`) PASS.
- Installed `3.1.1` locally to `Mods\SmartCompanions\` (rollback in `backups/before-install-3.1.1`), synced `60` source files to `ZedModKit\src\SmartCompanions\`, published GitHub release `v3.1.1` + Steam Workshop `3836613312` (`EN`/`RU`/`ZH` + local cache sync), and replaced `BOOSTY_3.1.0.md` with `BOOSTY_3.1.1.md` in `queue.txt`.
- Open verification boundaries: real two-machine / two-account host + client session and automated hardware mouse-wheel injection (`wheel_verified=false`).

## 3.1.2 — Patch 1.0.20 Compatibility, Companion Nicknames & Full Community Stability Overhaul (2026-11-19)

- **Game Update & Interop Audit (`1.0.19 buildid 26711990` -> `1.0.20 buildid 26773715`):**
  - Steam rolled out ZED ZONE Patch `1.0.20` (`TargetBuildID 26773715`, `manifest 7274078474911224572`, `GameAssembly.dll` `81,245,184` B, `global-metadata.dat` `18,821,672` B, `2026-11-19T05:58:08Z`); preserved `1.0.19` references (`backups/interop-1.0.19/Assembly-CSharp.dll` `a7fb636c...`, `backups/dll-1.0.19-verified/SmartCompanions.dll` `a74807a8...`), regenerated `1.0.20` `Assembly-CSharp.dll` (`27,560,448` B, `79e55c014a3cace45679fa9a4ceab2bbbe475c904fb2fb00bd7cee33dc5ac4d7`), and confirmed **0** missing `TypeRef`/`MemberRef`s, **0** Harmony signature diffs across all `90` patched methods, and **0** new `/OPT:ICF` RVA collisions (only existing `GOAPAction_SearchForFood::Execute @ 0x569640`).
- **Implemented v3.1.2 features & fixes:**
  1. **Patch `1.0.20` Companion Nicknames:** `CompanionConfigStore.GetCharacterDisplayName` via `[MethodImpl(NoInlining)] TryReadNativeDisplayName` calling `CharacterData.GetDisplayName()` (`0x103df30`) with whitespace/empty & `1.0.19` fallback to `characterName` across F8 Squad/Work UI, Field Tactics, Chatter, Combat AI, and `LastKnownName` refreshes (`19` src files; internal `NpcGuid` save keys untouched).
  2. **Vehicles & Anti-Wandering / 1000m Teleport Fixes:** `BasicVehicle.passengerSeatLimit < 0` treated as unlimited seats + Layer-18/overflow refresh; synced `npcStayPosition` / `agentState["basePosition"]` on `CampGarrison` exit; `GOAPGoal_ReturnToBase` / `GOAPAction_ReturnToBase` guarded against `(0,0)` & `>120m` jumps; worker `zLayer`/radius bounds; `TerritoryPatrol` & `LootResource` suppression; vanilla-faithful `Free + Normal` following.
  3. **Physical Unloading & Zero-Teleportation:** `CombatResponse.Refresh` keeps `CarryBuffer` across distant (`>12m`) / no-LoS threats (`ClearNonCloseThreatDuringSorting`); equipped backpack unloading; `BaseScanRadius` up to `80m`; `F7` works with `LootInventoryPanel` & nearby `CampGarrison`; unreachable chest reroute without remote teleportation; fixed SP `SC142:` unmark resurrection (`MultiplayerSyncSystem.WriteRuleToTerrainObject` + `BaseSortingSystem_PhysicalCarry`); passive `AutoLoot` skips base corpses (`<=18m`).
  4. **Shared-Bag Healing, MainMenu/Combat Stability & Persona Chatter:** recursive nested pouches (`depth <= 3`), pure bandages (`hp <= 0`), bleeding/wound healing at `>=78%` HP, safe in-combat bandaging (`>4.5m`/no-LoS), rejecting food/steaks (`hp > 0`) as medicine, `CampGarrison` resupply; `HumanNpcEquipmentGuard` & raw `TeamNPCPanel._instance` MainMenu/`"Gaming"` isolation; `NPCGearOwnership` wrappers, `rangedWeapon` switch-back + `PullOutWeapon` + `goalReselectDeferred` fix, `SecondIslandEndingDirector.Busy` gate, cursor restore without breaking gamepad looting, and gender/novelty-headgear-aware EN/RU/ZH chatter.
- **Frozen `1.0.20` Build & Static Audit (`0 warnings, 0 errors`, `-warnaserror`):**
  - `src/SmartCompanions/bin/SmartCompanions.dll`: `657,408` B, SHA-256 **`2737f80bb1e3a329a142f07f1296318d0d4dfb8c51db33ae395f02e2166d93a6`** (`Assembly-CSharp AssemblyRef = 0.0.0.0`, `HarmonyEH checked=21 missingEH=0` [`100%`], `0` lazy `.instance` reads, **90** Harmony patches `failed=0`, `[SelfVerify] PASS v3.1.2`).
- **Gate 2 Live Engine Runs on Patch `1.0.20` (`7/7` PASS, `8,386/8,386` `GameData` SHA-256 identical on every run, `0` exceptions in `Player.log`):**
  - `run_real_menu_load.py` #1 (`backups/menuload-20261119-090723`, `26.1s`) & #2 (`backups/menuload-20261119-090806`, `25.9s`): `exit 0`, `sawGateBlockedDuringLoad=true`, `characterAttrId 201->0` self-healed, F8 toggle PASS.
  - `run_live_acceptance.py` #1 (`backups/live-20261119-090907`, `53.8s`) & #2 (`backups/live-20261119-091019`, `64.8s`): `CombatLive`, `PhysicalLive` (`0` teleports), `TacticalLive` (`0.00m` Hold), `Soak230` (`0.12ms`), `GarrisonLive` (`0.00m` Hold, SafeDismiss `0` teleports), and **`V312Live`** `(a)`–`(d)` ALL PASS.
  - `run_ui_smoke.py` (`backups/ui312-20261119-091139`): `13/13` suites (incl. `V312Regression (a)-(h)`), `300/300` actual repaint cases + `3` QuickGuide PNGs (`10` PNGs copied to `docs/images/ui-3.1.2-*.png` and visually inspected); Win32 OS probes at `0.75x` (`backups/ui312-20261119-091727`) and `2.0x` (`backups/ui312-20261119-091802`, `effective_scale=1.6167665`, `wheel_verified=false`) PASS.
- **Open verification boundaries:** automated hardware mouse-wheel scroll (`wheel_verified=false`), live two-machine / two-account Steam `Host + Client` session (`UiSmoke` exercises co-op authority logic `13/13` in-fixture only), and manual in-match `NPCNickname` UI dialog click (`1.0.20` nickname resolution tested via `UiSmoke V312Regression (h)`).
- **Publication, Packaging & Local Sync (`2026-11-19`):**
  - **Release ZIP:** `dist/ZedZoneSmartCompanions-3.1.2.zip` (`7,279,221` B, SHA-256 `dd26378caf3cf6c9760eff731e01e4e3a4e2c036306e78a39dd21bb714cc7ad4`, `19` entries, `testzip() == None`, embedded `Mods/SmartCompanions/SmartCompanions.dll` `2737f80bb1e3a329a142f07f1296318d0d4dfb8c51db33ae395f02e2166d93a6`).
  - **Local Install & SDK:** backed up `3.1.1` to `backups/before-install-3.1.2/`, installed frozen `3.1.2` DLL (`2737f80b...`) + `mod.json` into `G:\Steam\steamapps\common\ZED ZONE\Mods\SmartCompanions\`, and synced `59` `.cs` files + `SmartCompanions.csproj` to `G:\Steam\steamapps\common\ZED ZONE\ZedModKit\src\SmartCompanions\`.
  - **GitHub:** commit `0ddc7bf1d47af89d0ffc00949ec94a105ee33887`, tag `v3.1.2`, release `https://github.com/druidqwerty/ZedZoneSmartCompanions/releases/tag/v3.1.2` (uploaded asset `ZedZoneSmartCompanions-3.1.2.zip`, `7,279,221` B, SHA-256 `dd26378caf3cf6c9760eff731e01e4e3a4e2c036306e78a39dd21bb714cc7ad4`).
  - **Steam Workshop `3836613312`:** uploaded single-folder `workshop/Contents/SmartCompanions/` (`2737f80b...`), `preview.png`, `EN`/`RU`/`ZH` pages (`3,454` / `5,424` / `3,321` UTF-8 bytes), dependency `3834614258` (`EResult=29`); API `GetPublishedFileDetails`: `result=1, visibility=0, file_size=657528, time_updated=1795069517, title="ZED ZONE: Smart Companions 3.1.2"`. Refreshed local cache `G:\Steam\steamapps\workshop\content\1211600\3836613312\SmartCompanions\SmartCompanions.dll` (`ItemState=5`, SHA-256 `2737f80b...` exact match).
  - **Boosty Queue:** added `BOOSTY_3.1.2.md` via `queue.py add` and removed only superseded `BOOSTY_3.1.1.md` via `queue.py done` (remaining queued PZ posts intact; queued for publishing automation, not yet verified published on Boosty).

## 3.2.0 — Automatic NPC Equipment & Inventory Repair (2026-11-19, Released on Patch 1.0.20)

- **Native ZED ZONE `1.0.20` Disassembly Audit (`GameAssembly.dll`):**
  - Disassembled `ItemAttr.get_Repairable` (`0x1461420`), `ItemAttr.GetRepairedDurabilityPerRepair` (`0x145BA30`), `ItemAttr_RangedWeapon.GetRepairedDurabilityPerRepair` (`0x1465230`), `CharacterActionManager.OnItemRepairFinish` (`0xB0F770`), `BasicItemUI.RepairRangedWeaponWithParts` (`0x13FA710`), and `BasicItemUI.BuildGunPartsRepairPlan` (`0x13D2CE0`).
  - Confirmed exact native durability fields: `ItemType.RangedWeapon` stores HP in `item.properties[0]` out of `ItemAttr_RangedWeapon.hp` (+ clears `MalfunctionFlag` via `BasicRangedWeapon.CoolDownOnMalfunctionCleared`), attached gun parts in `properties[9, 11, 13]` out of `ItemAttr_GunPart.firingDurability`, attached magazine in `properties[2]` out of `100f` (`feedingType == 0`), standalone `ItemType.GunPart` in `properties[0]` out of `firingDurability`, and all other `Repairable` equipment in `item.durability` out of `100f`.
- **Implemented `CompanionGearRepairSystem.cs` & UI/Config Integration:**
  - Scans **all 18 equipped slots** on `CharacterEquipmentData` (`currentWeaponItemData`, `weaponItemDataAry`, `hc.rangedWeapon.weaponData`, `shield`, `hat`, `faceMask`, `headDecoration`, `torse` + `torseItemList`, `leg` + `legItemList`, `feet`, `cloak`, `backpack`, `exoskeleton`, `thruster`, `specialEquipment`, `lightingTool`, `handheldDeviceItemDataAry`, `SavedEverydayMaskByGuid`) **and all companion inventories** (`characterData.inventoryData`, `npcData.sharedInventoryData`, `backpackItemData.inventoryData`, nested pouches up to `depth <= 3`), including completely broken (`0%`) items.
  - Added 4-mode live setting `CompanionConfigStore.AutoRepairMode` (`GearAutoRepairMode`: `Off`, `MaterialsOnly`, `MaterialsOrField` [default], `FreeMaintenance`) persisted in `SmartCompanions_Rules.txt` & `SmartCompanionsConfig.json`, with localized RU/EN/ZH cycle button in `F8 -> Settings`.
  - Material-based repair consumes atomically (two-phase check -> consume) via `ItemAttr.repairData` (including `RepairLiquidMaterial`) and ranged spare parts (`itemId + 1000`), strictly zero-teleport (own inventories + player-marked chests within `2.45m`), protecting equipped gear and non-empty bags.
  - Replaced legacy 5-slot `BaseChoreSystem.RepairCharacterEquippedGear`, hooked active out-of-combat ticks in `CompanionSurvivalSystem.TickCompanionSurvival`, and offline garrison ticks in `SustainOfflineGarrisonCompanion`.
- **Build & Static Audit (`0 warnings, 0 errors`, `-warnaserror`):**
  - `src/SmartCompanions/bin/SmartCompanions.dll`: `674,304` B, SHA-256 **`cad63c2bb8e1ae5dbcbf543aea2373f6073dd3cbada2e843e6c9eca672ef1533`** (`Assembly-CSharp AssemblyRef = 0.0.0.0`, `HarmonyEH missingEH=0`, `0` lazy `.instance` reads, `90` Harmony patches `failed=0`, `[SelfVerify] PASS v3.2.0`).
- **Live Engine Verification on Patch `1.0.20` (`buildid 26773715`, `8,386/8,386` `GameData` SHA-256 identical on every run, `0` exceptions in `Player.log`):**
  - `run_live_acceptance.py` (`backups/live-20261119-202926`, `56.7s`, `exit 0`): all 7 live suites PASS including new **`V312Live (e)`** (`MaterialsOnly` armor `0->100` consuming real recipe `3->0`, `MaterialsOrField` equipped rifle `120->400/400` + unjammed, `attachedPart=True`, personal armor `25->45`, shared rifle `160->240`, nested pouch armor `20->60`, `nestedGunPart=True`, `foodUntouched=True`; `Player.log` `1,199` lines, `0` exceptions).
  - `run_real_menu_load.py` (`backups/menuload-20261119-203049`, `25.7s`, `exit 0`): `real_menu_load_pass=true`, `self_verify_pass=true`, `Player.log` `1,846` lines, `0` exceptions.
  - `run_ui_smoke.py` (`backups/ui320-20261119-203339`, `exit 0`): `13/13` suites (incl. `V312Regression (i)` AutoRepair config/modes/non-repairable guard), `300/300` actual repaint cases + `3` QuickGuide PNGs (`303` PNGs, `Player.log` `843` lines, `0` exceptions); visually verified new Settings toggle in RU (`case-038`), EN (`case-048`), ZH (`case-058`) and exported `docs/images/ui-3.2.0-settings-{ru,en,zh}.png`.
  - `run_ui_smoke.py --os-probe=0.75` (`backups/ui320-20261119-230711`, `exit 0`, `effective_scale=0.75`, `passed=true`, `wheel_verified=false`, `Player.log` `843` lines, `0` exceptions) & `--os-probe=2.0` (`backups/ui320-20261119-230849`, `exit 0`, `effective_scale=1.6167665`, `passed=true`, `wheel_verified=false`, `Player.log` `843` lines, `0` exceptions).
- **Local Install & Sync (`2026-11-19`):**
  - Backed up `3.1.2` to `backups/before-install-3.2.0/`, installed `3.2.0` (`cad63c2b...`) to `Mods\SmartCompanions\`, local Workshop cache `3836613312\SmartCompanions\`, and `workshop\Contents\SmartCompanions\`, and synced `61` files (`60 .cs + SmartCompanions.csproj`) to `ZedModKit\src\SmartCompanions\`.
- **Open verification boundaries:** automated hardware mouse-wheel scroll (`wheel_verified=false`), live two-machine / two-account Steam `Host + Client` session (`UiSmoke` exercises co-op authority logic `13/13` in-fixture only), and manual in-match `NPCNickname` UI dialog click (`1.0.20` nickname resolution tested via `UiSmoke V312Regression (h)`).
- **Publication, Packaging & Local Sync (`2026-11-19`):**
  - **Release ZIP:** `dist/ZedZoneSmartCompanions-3.2.0.zip` (`3,263,158` B, SHA-256 `5184c4055825871161cc7af638ef79480d2e6609cb6f4a3403464a391fb8109b`, `12` entries, `testzip() == None`, embedded `Mods/SmartCompanions/SmartCompanions.dll` `cad63c2bb8e1ae5dbcbf543aea2373f6073dd3cbada2e843e6c9eca672ef1533`).
  - **GitHub:** commit `7518cae0da1c37d293d75d132db5f770f0a0c2b2`, tag `v3.2.0`, release `https://github.com/druidqwerty/ZedZoneSmartCompanions/releases/tag/v3.2.0` (`isDraft=false`, `isPrerelease=false`, uploaded asset `ZedZoneSmartCompanions-3.2.0.zip`, `3,263,158` B, `digest=sha256:5184c4055825871161cc7af638ef79480d2e6609cb6f4a3403464a391fb8109b`).
  - **Steam Workshop `3836613312`:** uploaded single-folder `workshop/Contents/SmartCompanions/` (`cad63c2b...`), `preview.png`, `EN`/`RU`/`ZH` pages (`3,712` / `5,828` / `3,583` UTF-8 bytes), dependency `3834614258` (`EResult=29`); anonymous API `GetPublishedFileDetails`: `result=1, visibility=0, banned=0, file_size=674424, time_updated=1795119229, title="ZED ZONE: Smart Companions 3.2.0"`. Refreshed local cache via `DownloadItem` (`ItemState=5`, `2.5s`) and verified 5-way DLL SHA-256 parity (`src/bin`, `workshop/Contents`, `Mods\SmartCompanions`, Steam Workshop cache `3836613312`, and ZIP embedded == `cad63c2b...`).
  - **Boosty Queue:** added `BOOSTY_3.2.0.md` via `queue.py add` and removed only superseded `BOOSTY_3.1.2.md` via `queue.py done` (remaining queued PZ posts untouched; queued for publishing automation, not yet verified published on Boosty).

## 3.2.1 — Fever / Cold Companion Freeze Hotfix (2026-11-21, Patch 1.0.20)

- **Root Cause (Disassembly of `GameAssembly.dll` `1.0.20`):**
  - `GOAPGoal_ClearDebuff..ctor` (`0x8C9AD0`) assigns **priority `150.0f`** to `buffId = 7` (`HIGH FEVER`) and `30.0f` to `buffId = 14` (`LOW FEVER`), overriding combat (`GOAPGoal_EliminateThreat`), following, and player commands.
  - Inside `GOAPAction_ClearDebuff_Fever.Execute` (`0x4461E0`), after optional clothing shedding and up to 3 water gulps, if `FindWarmSourceCovering(pos) == null`, the action returns `true` (still running) for **`giveUpSeconds = 120.0f`** seconds while standing completely still, then suppresses for `60.0f` and repeats — until the player manually administers a `Fever Reducer` (`itemId = 234`).
  - Additionally, `CompanionSurvivalSystem.TryTreatSurvivalDebuffs` only checked `bodyTemperature > stdTemp + 1.5f` (not buff IDs `7`/`14`), only searched `cd.inventoryData` (missing `sharedInventoryData`, equipped backpack, and nested pouches), and called `ConsumeOneFood` without `AddFoodBuffs` or removing fever buffs `7`/`14`.
- **Implemented Fix:**
  1. `HarmonyPatches.cs` (`FeverClearDebuffPatches`):
     - Postfix on `GOAPGoal_ClearDebuff.GetPriority`: suppresses fever priority (`-100f`) during combat or active player commands/tasks/vehicles, and clamps out-of-combat High Fever priority to `<= 45f` (never touching critical `Burning (1)` or `Drowning (25)`).
     - Prefix + Postfix on `GOAPAction_ClearDebuff_Fever.Execute`: aborts immediately during combat or player commands, attempts immediate autonomous `Fever Reducer (234)` treatment from any companion inventory, and aborts the 120s idle freeze once water gulps are done (or no water exists) and no warm source covers the companion, setting native `feverSuppressedUntil` via IL2CPP boxed `Single`.
     - `ExecuteNPCCommand` Prefix/Postfix immediately releases companions from any active fever freeze (`ReleaseCompanionFromFeverFreeze`).
  2. `CombatResponse.cs`: immediately supersedes `GOAPGoal_ClearDebuff` (for fever without burning/drowning) upon threat acquisition so companions aim and shoot immediately.
  3. `CompanionSurvivalSystem.cs`: detects buffs `7`/`14`/`6`, searches all companion inventories recursively (`CollectCompanionInventories`), prefers `Fever Reducer (234)` for fever (calling `AddFoodBuffs` + `ConsumeOneFood`, restoring `bodyTemperature`, and clearing buffs `7`/`14`), and removes broken one-shot `new GOAPAction_ClearDebuff_Fever().Execute(agent)` calls.
- **Build & Live Engine Verification on Patch `1.0.20` (`0 warnings, 0 errors`, `8,386/8,386` `GameData` unchanged):**
  - `SmartCompanions.dll` (`v3.2.1`): SHA-256 **`36b8136732292e3e0f1b81e4f89c7df65681dd2d76d071ca2b2eebcc60d1f1f1`** (`Assembly-CSharp AssemblyRef = 0.0.0.0`, `92` Harmony patches `failed=0`, `[SelfVerify] PASS v3.2.1`).
  - `run_live_acceptance.py` (`backups/live-20261121-021240`, `54.8s`, `exit 0`, `0` exceptions in `Player.log`): all suites PASS including new **`V312Live (f)`** (`followPrio=45.0`, `holdPrio=-100.0`, `execAbort=True`, `IsSuppressed=True`, `sharedBagFeverReducerCured=True`).
  - `run_ui_smoke.py` (`backups/ui321-20261121-021351`, `exit 0`, `303` screenshots): `13/13` suites PASS including new `SurvivalRegression #12` (priority clamping, idle abort & native `GOAPGoal_ClearDebuff.IsSuppressed` float-boxing roundtrip).
  - Local install synced (`Mods\SmartCompanions\`, Steam Workshop cache `3836613312\SmartCompanions\`, `workshop\Contents\SmartCompanions\`, `ZedModKit\src\SmartCompanions\`); `modkit save-guard verify zed-zone` PASS (`8,386/8,386` unchanged, `0` temp artifacts).
- **Publication, Packaging & Local Sync (`2026-11-21`):**
  - **Release ZIP:** `dist/ZedZoneSmartCompanions-3.2.1.zip` (`870,115` B, SHA-256 `38728137c1f8fa4e13dcfe14af2e62732c69900b48899854e30a95e83c97b223`, `9` entries, `testzip() == None`, embedded `Mods/SmartCompanions/SmartCompanions.dll` `36b8136732292e3e0f1b81e4f89c7df65681dd2d76d071ca2b2eebcc60d1f1f1`).
  - **GitHub:** commit `b647077`, tag `v3.2.1`, release `https://github.com/druidqwerty/ZedZoneSmartCompanions/releases/tag/v3.2.1` (`isDraft=false`, `isPrerelease=false`, asset `ZedZoneSmartCompanions-3.2.1.zip`, `870,115` B, `digest=sha256:38728137c1f8fa4e13dcfe14af2e62732c69900b48899854e30a95e83c97b223`).
  - **Steam Workshop `3836613312`:** uploaded `workshop/Contents/SmartCompanions/` (`36b81367...`), `preview.png`, `EN`/`RU`/`ZH` pages (`3,823` / `5,518` / `3,485` UTF-8 bytes), dependency `3834614258` (`EResult=29`); anonymous API `GetPublishedFileDetails`: `result=1, visibility=0, banned=0, file_size=680056, time_updated=1795247000, title="ZED ZONE: Smart Companions 3.2.1"`. Refreshed local cache via `DownloadItem` (`ItemState=5`, `2.62s`) and verified 5-way DLL SHA-256 parity (`36b81367...`).
  - **Boosty Queue:** added `BOOSTY_3.2.1.md` via `queue.py add` and removed superseded `BOOSTY_3.2.0.md` via `queue.py done` (queued for publishing automation, not yet verified published on Boosty).


## Local Dev — Event Log Recorder for Bug Reports (`2026-11-23`)
- Added opt-in runtime event recorder `src/SmartCompanions/EventLogRecorder.cs` (`BepInEx/config/SmartCompanions_EventLog.log`, 4 MiB rotation to `.prev.log`, 128-entry in-memory ring buffer, deduplication, anonymized `NPC#NN(xxxx)` aliases, zero OS user paths / PII).
- Records: session header & settings, world transitions, per-companion state/GOAP goal/action/weapon/vehicle deltas, automatic `[STALL]` navigation stall detector (`>= 4s` stuck), hotkeys (`INPUT`), radial/custom NPC commands (`NPC_CMD`), tactical/dismiss/banner events, and all `WARN`/`ERROR` messages.
- Added **`Diagnostics & Event Logging (Bug Reports)`** section in `F8 -> 05 Settings` (EN/RU/ZH): toggle (`EnableEventLogging`, persisted in `SmartCompanions_Rules.txt` & `SmartCompanionsConfig.json`, default `false`), live status bar (`[REC]` / `[OFF]`, event count, file size), **`[!] Mark Bug`** (timestamped marker + immediate full world/squad snapshot & flush), **`Open Log Folder`**, **`Clear Log`**, plus `[REC]` indicator in `F8` window title.
- Verified locally (`0 warnings, 0 errors`, `SmartCompanions.dll` SHA-256 `0bc2e52e7116d7773d4d894081331f00918d46fd5bed899571ad2c57c02c0875`, `Assembly-CSharp 0.0.0.0`, `92` Harmony patches `failed=0`, `[SelfVerify] PASS`):
  - `run_ui_smoke.py` (`backups/ui321-20261123-140438`, `exit 0`, `300/300` repaint cases, `13/13` suites PASS including new `V312Regression (j)` for `EventLogRecorder` write/mark/privacy/clear/toggle and visual PNG verification RU/EN).
  - `modkit save-guard verify zed-zone`: `8,386/8,386` `GameData` files unchanged, `0` temp artifacts.
  - Installed locally to `Mods\SmartCompanions\` and Workshop cache `3836613312\SmartCompanions\`. Not yet bumped/published.

## 3.2.3 — Battery Charger & Charcoal Fuel Fix (2026-11-25, Patch 1.0.20)

- **Root Cause (Disassembly of `GameAssembly.dll` `1.0.20` & live `ItemManager.instance` dump):**
  - `ItemFeature_Battery` stores charge in `ItemData` string property `"RemainingBattery"` (Wh, defaulting to `batteryCapacityFloat` when unset), not `ItemData.durability` (casing durability). `ProductionManager.UpdateBatteryCharger` writes 2-bit cell states into `ProductionData.batteryChargeStateTemp` (`0 = noBattery`, `1 = charged/FULL`, `2 = charging`, `-1 = powerOff`). Previous code unloaded batteries on `durability >= 99.5f || state >= 2` and loaded batteries on `durability < 85f`, causing partially charged batteries to be pulled out prematurely and fully charged `Vehicle Battery` (`id=85`, `1200 Wh`) to be reloaded forever.
  - Vanilla `1.0.20` `Charcoal` (`id=6`, `ProductionManager.ashItemId = 6`) has `ItemFeatureType.Ash (8)` and lacks `ItemFeatureType.Combustible (1)`. Furnace/StirlingGenerator fuel slots accept `[Combustible, Ash]`, so Charcoal fit into fuel slots without burning in `ProductionManager.FindLastCombustibleIndex`.
- **Implemented Fix (`BaseIndustrySystem.cs`, `BaseSortingSystem.cs`):**
  1. Replaced battery durability/state heuristics with native `ItemFeature_Battery.GetBatteryRemainingPower` / `batteryCapacityFloat` (`>= 99.9%` / within `0.001 Wh` full, `< 85%` depleted + `isPowerSwitchedOn && powerInputSufficientFloat > 0.001f`), excluded `TerrainObject_Production_BatteryCharger` from regular storage scanning and `FindSupplyOrDest`, and re-validated state on physical arrival.
  2. Enforced native `ItemFeatureType.Combustible` + `PassesFeatureLimit` before approving station fuel (blocking `Charcoal` and `id=71 Wood Dagger`), mapped explicit native station slots (`StirlingGenerator`/`BatteryCharger` `inventoryData1`, `Furnace` `1/2/3`, `ElectricFurnace` output `2`), respected `isPowerSwitchedOn` / `craftFinishFlag` / destination space, and added non-combustible ash/charcoal clearing from fuel slots when space runs low.
- **Build, Verification & Packaging (`0 warnings, 0 errors`, `-warnaserror`):**
  - **Frozen DLL:** `src/SmartCompanions/bin/SmartCompanions.dll`, `711,168` B, SHA-256 **`0c2dae8f21d0a47e527fb53fa8b0fc67b3a8aa9636d33d09fcf3be6b420c58e7`** (`Assembly-CSharp AssemblyRef = 0.0.0.0`, `92` Harmony patches `failed=0`, `[SelfVerify] PASS v3.2.3`).
  - `run_ui_smoke.py` (`backups/ui323-20261125-110150`): `exit 0`, `300/300` repaint cases (`303` PNGs), `13/13` suites PASS incl. live `ItemManager` `IndustryRegression` (`combustibles=17, approvedFuels=2, nonCombustibleCharcoal=1, batteries=7, vehicleBatteries=2`), `Player.log` `1,145` lines (`0` exceptions), `8,386/8,386` `GameData` unchanged.
  - `run_live_acceptance.py` (`backups/live-20261125-110709`): `exit 0`, `53.7s`, all live suites PASS incl. **`V312Live (h)`** native `ChargeBattery`, `FindLastCombustibleIndex`, and `PassesFeatureLimit`, `Player.log` `1,505` lines (`0` exceptions), `8,386/8,386` `GameData` unchanged.
  - `run_real_menu_load.py` (`backups/menuload-20261125-110806`): `exit 0`, `25.5s`, native load + live `F8` toggle PASS, `Player.log` `1,839` lines (`0` exceptions), `8,386/8,386` `GameData` unchanged; `modkit save-guard verify zedzone` PASS (`0` temp artifacts).
  - **Release ZIP:** `dist/ZedZoneSmartCompanions-3.2.3.zip` (`882,953` B, SHA-256 `b585d9d3b9946588f980234b8e6251eb27e1849d75abeddd0030e23ce5616f94`, `9` entries, `testzip() == None`, embedded DLL `0c2dae8f...`).
  - **Boosty:** pure bugfix without new features — no separate Boosty post created per `2026-11-21` single-card policy (`BOOSTY_3.2.2.md` left untouched).

## 3.2.4 — Gamepad / Keyboard Mode Flicker Fix (2026-12-11, Patch 1.0.23)

- **User Report (Steam Workshop `3836613312`, comment `#572682981909655361` / `#572682981909655324`):** playing with a gamepad causes the control method to jump back and forth between keyboard and gamepad continuously.
- **Root Cause (Disassembly of `GameAssembly.dll` Patch `1.0.23` build `26956485`):**
  - While `GameInputManager.isUsingController == true`, vanilla `MouseController.Update()` (`0x1377617–0x13778f3`) warps the OS pointer every frame via `Mouse.current.WarpCursorPosition(aimScreenPos)` to the gamepad aim point, and `GamepadMouseSimulator.SendMouseState()` (`0x1491D50`) / `SendMousePosition()` (`0x1491BC0`) inject synthetic `MouseState` events (`lastSyntheticEventFrame = Time.frameCount`) while hiding the OS cursor (`Cursor.visible = false`, `Cursor.lockState = None`).
  - `SmartCompanionsInput.TickCursorGuard()` (called in both `Update()` and `LateUpdate()`) tracked raw `Input.mousePosition` deltas (`_lastRawMousePos`) and `hudHovered`, treating gamepad warps, synthetic UI mouse events, and HUD hover as KB/M input and forcibly writing `GameInputManager.isUsingController = false`, `GameInputManager.lastKeyboardMouseActivityTime = Time.unscaledTime`, and `Cursor.visible = true`.
  - `SmartCompanionsUI.DrawAllGuiContent()` also called `ForceRestoreOsCursorFromUi()` whenever `!Cursor.visible` over `F8`/`HudBadge`/`ChestBar`, and UI click/close handlers called `NotifyUiInteractionOrClose()`, both unconditionally resetting `isUsingController = false`.
  - Additionally, when gamepad aiming warped `Input.mousePosition` across the top `HudBadge`, `SmartCompanionsUI.IsPointerOverOverlay` could trigger `BlockPlayerMouse` and suppress player weapon fire (`PlayerFire`).
- **Implemented Fix (`SmartCompanionsInput.cs`, `SmartCompanionsUI.cs`, `SmartCompanionsUI_Runtime.cs`):**
  1. Removed all writes to `GameInputManager.isUsingController` and `GameInputManager.lastKeyboardMouseActivityTime` as well as raw `Input.mousePosition` delta polling (`_lastRawMousePos`); vanilla `GameInputManager.CheckUsingController()` remains the sole authority for KB/M <-> gamepad transitions.
  2. Added `[NoInlining]` guards `ShouldDeferCursorToController()` (`GameInputManager.isUsingController || (lastSyntheticEventFrame > 0 && Time.frameCount <= lastSyntheticEventFrame + 2)`) and `IsGamepadWorldAimActive()` (`isUsingController && !CharacterInput.instance.anyBlockingPanelOpen && !IsChestBarVisibleForCursor()`).
  3. Deferred cursor visibility/lock/cache restoration in `TickCursorGuard()`, `NotifyUiInteractionOrClose()`, `ForceRestoreOsCursorFromUi()`, `OnFocusRegained()`, and `SmartCompanionsUI.DrawAllGuiContent()` whenever `ShouldDeferCursorToController()` is true; preserved native `Gamepad -> KB/M` transition cursor & lock-mode recovery (including across open `F8`/`ChestBar` and after the `+2` synthetic window expires).
  4. Excluded `HudBadge` from `IsPointerOverOverlay` during active gamepad world aiming (`IsGamepadWorldAimActive()`), while keeping `F8`, `ChestBar`, and blocking-panel gamepad UI interaction intact.
- **Build, Critic Audit & Live Engine Verification on Patch `1.0.23` (`0 warnings, 0 errors`, `8,386/8,386` `GameData` unchanged):**
  - **Frozen DLL:** `src/SmartCompanions/bin/SmartCompanions.dll`, `711,168` B, SHA-256 **`90affd8f605daa27344d8844d2e0f0c9639aff72775528b2fb401c54972fa9c8`** (`Assembly-CSharp AssemblyRef = 0.0.0.0`, `92` Harmony patches `failed=0`, `[SelfVerify] PASS v3.2.4`, 1,278 interop calls verified with 0 unstripped stubs).
  - **Independent Critic (`gamepad-critic`, `gemini-4-neon / xhigh`):** `APPROVE` after closing all 5 review items.
  - `run_ui_smoke.py --start-case=295` (`backups/ui324-20261211-130528`): `exit 0`, all `13/13` suites PASS incl. new `V312Regression (k) 1..5c` (gamepad non-interference, synthetic frame window, `Gamepad -> KB/M` with open F8, `OnFocusRegained`, `IsGamepadWorldAimActive` / `BlockPlayerMouse` for both `anyBlockingPanelOpen=false/true` and KB/M), `8,386/8,386` `GameData` unchanged.
  - `run_real_menu_load.py` (`backups/menuload-20261211-131249`, `29.5s`, `exit 0`, `0` exceptions in `Player.log`): native `MainMenu -> Sandbox -> Gaming` load + unmocked live `VerifyLiveGamepadNonInterference()` on real `CharacterInput.instance` (`anyBlocking=False, stopAllInput=False, characterInputFlag=True`) PASS, `8,386/8,386` `GameData` unchanged.
  - `run_ui_smoke.py --os-probe=1.0` (`backups/ui324-20261211-131321`, `exit 0`, `0` exceptions in `Player.log`): `passed=true` (`tab switch`, `scrollbar arrow`, `title drag`, `close button & capture release`), `8,386/8,386` `GameData` unchanged.
  - **Release ZIP:** `dist/ZedZoneSmartCompanions-3.2.4.zip` (`883,321` B, SHA-256 `240b16d432ad711c600766e3b5f026ab2e565d29d2b8930e5e5d2bbff84d6727`, `9` entries, `testzip() == None`, embedded DLL `90affd8f605daa27344d8844d2e0f0c9639aff72775528b2fb401c54972fa9c8`).
  - **GitHub:** commit `a7b75b3`, tag `v3.2.4`, release `https://github.com/druidqwerty/ZedZoneSmartCompanions/releases/tag/v3.2.4` (`isDraft=false`, `isPrerelease=false`, asset `ZedZoneSmartCompanions-3.2.4.zip` `883,321` B `digest=sha256:240b16d432ad711c600766e3b5f026ab2e565d29d2b8930e5e5d2bbff84d6727` + `.sha256`).
  - **Steam Workshop `3836613312`:** uploaded `workshop/Contents/SmartCompanions/` (`90affd8f...`), `preview.png`, `EN`/`RU`/`ZH` pages (`5,108` / `7,274` / `4,733` UTF-8 bytes), dependency `3834614258` (`EResult=29`); anonymous API `GetPublishedFileDetails`: `result=1, visibility=0, banned=0, file_size=711278, time_updated=1796985653, title="ZED ZONE: Smart Companions 3.2.4"`; pinned topics `570428419877202927` & `570428419877202938` verified intact. Refreshed local cache via `DownloadItem` (`6.56s`, `ItemState=5`) and verified 5-way DLL SHA-256 parity (`90affd8f...`) with 0 temp artifacts.
  - **Boosty:** pure bugfix without new features — no separate Boosty post created per `2026-11-21` single-card policy (`BOOSTY_3.2.2.md` left untouched).
