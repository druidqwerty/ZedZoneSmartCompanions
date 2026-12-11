# 3.2.4 verification — PASS (Gamepad / Keyboard Mode Flicker Fix, ZED ZONE Patch 1.0.23)

RELEASE_READY: true

## Candidate identity, game target, and build

- **Target game version:** ZED ZONE **Patch `1.0.23`** (`buildid 26956485`, Unity `2023.1.18f1` IL2CPP x64).
- **Production DLL:** `src/SmartCompanions/bin/SmartCompanions.dll`, `711,168` bytes, SHA-256 **`90affd8f605daa27344d8844d2e0f0c9639aff72775528b2fb401c54972fa9c8`** (`Assembly-CSharp` `AssemblyRef = 0.0.0.0`, `0 warnings, 0 errors`, 1,278 interop calls verified with 0 unstripped stubs).
- **Real engine startup (`1.0.23`):** **92** Harmony-patched methods (`SafeHarmonyPatcher.FailedPatchCount == 0`); `[SelfVerify] PASS v3.2.4`.
- **Independent critic audit (`gamepad-critic`, `gemini-4-neon / xhigh`):** `APPROVE` after closing all 5 review items (fullscreen `Cursor.lockState` / refresh recovery on `Gamepad → KB/M` with open `F8`/`ChestBar`, unified `ShouldDeferCursorToController()`, `Application.isBatchMode` in `OnFocusRegained`, `!anyBlockingPanelOpen` world-aim check, and strict non-skipped assertions in `V312Regression (k)`).

## Live in-engine test matrix (3/3 runs on Patch `1.0.23`, frozen `90affd8f...`)

| # | Runner / Mode | Backup / Evidence Dir | Observed Results | Save & Log Parity |
|---|---|---|---|---|
| 1 | `tools/run_ui_smoke.py --start-case=295` | `backups/ui324-20261211-130528` | `exit 0`, `Patched 92 (failed=0)`, `[SelfVerify] PASS v3.2.4`, **13/13** suites PASS including new **`V312Regression (k) 1..5c`** (active gamepad non-interference, `+2` synthetic frame window, `Gamepad → KB/M` with open `F8`, `OnFocusRegained` & `F8` close cursor restore, `IsGamepadWorldAimActive` / `BlockPlayerMouse` across `anyBlockingPanelOpen=false/true` and KB/M), native attack isolation & close-frame quarantine PASS, tail repaint + 3 QuickGuide PNGs (`8` PNGs), `0` UI errors/fallbacks | `8,386/8,386` `GameData` SHA-256 identical |
| 2 | `tools/run_real_menu_load.py` | `backups/menuload-20261211-131249` | `29.5s`, `exit 0`, `real_menu_load_pass=true`, `self_verify_pass=true`, `screenshot_valid=true` (`5,558,750` B), `Patched 92 (failed=0)`, `[SelfVerify] PASS v3.2.4`, live `F8` toggle + unmocked **`VerifyLiveGamepadNonInterference()`** on real `CharacterInput.instance` (`anyBlocking=False, anyBlockingNoConsole=False, stopAllInput=False, characterInputFlag=True`) PASS | `8,386/8,386` `GameData` & `GameSettings` SHA-256 identical; `Player.log`: `0` exceptions |
| 3 | `tools/run_ui_smoke.py --os-probe=1.0` | `backups/ui324-20261211-131321` | `exit 0`, `passed=true`, `effective_scale=1`, `checks`: `actual tab switch to settings`, `actual scrollbar arrow scrolling (wheel unverified)`, `actual scaled title drag and release`, `actual close button and released capture` (`3` PNGs) | `8,386/8,386` `GameData` SHA-256 identical; `Player.log`: `0` exceptions |

*(Prior pre-polish `3.2.4` build also completed full `300/300` visual repaint matrix `backups/ui324-20261211-124314`, `303` PNGs, `0` exceptions in `Player.log`, `8,386/8,386` `GameData` identical.)*

## Root cause verified & resolved

1. **Native gamepad mouse warp & synthetic mouse injection (`GameAssembly.dll` `1.0.23`):**
   - `MouseController.Update()` (`0x1377617–0x13778f3`) warps `Mouse.current.WarpCursorPosition(aimScreenPos)` every frame during gamepad gameplay (`isUsingController && characterInputFlag`), changing legacy `Input.mousePosition` without generating physical `Mouse.current.delta`.
   - `GamepadMouseSimulator.SendMouseState()` (`0x1491D50`) / `SendMousePosition()` (`0x1491BC0`) inject synthetic `MouseState` events (`lastSyntheticEventFrame = Time.frameCount`) and set `Cursor.visible = false`, `Cursor.lockState = None` every frame (`0x1492db7–0x1492dc0`).
   - `GameInputManager.CheckUsingController()` (`0x1487040`) already owns controller ↔ KB/M transitions using hardware `Mouse.current.delta`, physical keys, and `Time.frameCount > GamepadMouseSimulator.lastSyntheticEventFrame + 2`.
2. **Fix in `SmartCompanionsInput.cs`, `SmartCompanionsUI.cs`, `SmartCompanionsUI_Runtime.cs`:**
   - Removed all writes to `GameInputManager.isUsingController` / `lastKeyboardMouseActivityTime` and raw `Input.mousePosition` delta polling.
   - Guarded every cursor restore entry point (`TickCursorGuard`, `NotifyUiInteractionOrClose`, `ForceRestoreOsCursorFromUi`, `OnFocusRegained`, `DrawAllGuiContent`) behind `ShouldDeferCursorToController()`.
   - Guarded `HudBadge` hit-testing in `IsPointerOverOverlay` behind `!IsGamepadWorldAimActive()`, preventing gamepad world aim from blocking weapon fire while keeping `F8`, `ChestBar`, and inventory UI interaction intact.

## Open verification boundaries

1. **Physical USB/Bluetooth gamepad hardware:** No physical controller hardware was attached during automated verification; verification exercised real native `GameInputManager.isUsingController`, `GameInputManager.lastKeyboardMouseActivityTime`, `GamepadMouseSimulator.lastSyntheticEventFrame`, `Cursor.visible`/`lockState`, and live `CharacterInput.instance` inside `ZEDZONE.exe`.
2. **Automated hardware mouse wheel:** `wheel_verified=false` (background `WM_MOUSEWHEEL` not consumed by Unity IMGUI; scrollbar arrow and title drag verified).
3. **Live two-client Steam co-op session:** Two-machine / two-account `Host + Client` live gameplay was not launched (`UiSmoke` exercises co-op authority decision logic `13/13` in-fixture only).
