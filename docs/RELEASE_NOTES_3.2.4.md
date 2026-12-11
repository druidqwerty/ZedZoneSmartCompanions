# ZED ZONE: Smart Companions 3.2.4 — Gamepad / Controller Mode Flicker Fix

## What's Fixed

- **Fixed constant keyboard ↔ gamepad switching when playing with a controller (`SmartCompanionsInput`, `SmartCompanionsUI`, `SmartCompanionsUI_Runtime`):**
  - While playing with a gamepad (`GameInputManager.isUsingController == true`), ZED ZONE's native `MouseController.Update()` warps `Mouse.current` every frame to the gamepad aim point and `GamepadMouseSimulator` injects synthetic mouse events (`lastSyntheticEventFrame`) while hiding the OS cursor. Previously, `SmartCompanionsInput.TickCursorGuard()` and UI cursor guards treated warped/synthetic mouse coordinates and HUD hover as KB/M input and overwrote `GameInputManager.isUsingController = false` and `lastKeyboardMouseActivityTime`, causing control prompts and cursor state to jump back and forth every frame.
  - Removed all writes to `GameInputManager.isUsingController` and `GameInputManager.lastKeyboardMouseActivityTime` as well as raw `Input.mousePosition` delta polling — ZED ZONE's native `GameInputManager.CheckUsingController()` is now the sole authority for keyboard/mouse ↔ gamepad transitions.
  - Deferred OS cursor visibility/lock/cache restoration whenever `GameInputManager.isUsingController` is active or inside `GamepadMouseSimulator.lastSyntheticEventFrame + 2`, while preserving reliable OS cursor & lock-mode recovery on genuine native `Gamepad → KB/M` transitions (including across open `F8` / `ChestBar` panels and after Alt-Tab).
  - Excluded the top `HudBadge` overlay from `IsPointerOverOverlay` / `BlockPlayerMouse` during active gamepad world aiming (`!CharacterInput.instance.anyBlockingPanelOpen && !IsChestBarVisibleForCursor()`), so aiming a gamepad past the top HUD badge never blocks weapon fire, while keeping `F8`, `ChestBar`, and inventory virtual-cursor interaction working normally.
- **Includes all `3.2.3`–`3.2.0` updates:** Battery Charger & Charcoal fuel fixes, opt-in Event Log Recording & `[!] Mark Bug` (`F8 → Settings`), Fever/Cold companion freeze fix, automatic NPC gear repair across all 18 equipped slots and nested bags, and full ZED ZONE Patch `1.0.23` support.

## Verification

- Verified on ZED ZONE **Patch `1.0.23`** (`buildid 26956485`) on frozen `SmartCompanions.dll` (`711,168` B, `SHA-256: 90affd8f605daa27344d8844d2e0f0c9639aff72775528b2fb401c54972fa9c8`, `Assembly-CSharp AssemblyRef = 0.0.0.0`, `92` Harmony patches `failed=0`, 1,278 interop calls verified with 0 unstripped stubs):
  - `run_ui_smoke.py --start-case=295` (`backups/ui324-20261211-130528`): `exit 0`, all `13/13` suites PASS including `V312Regression (k) 1..5c` (gamepad non-interference, `+2`-frame synthetic window, `Gamepad → KB/M` with open `F8`, `OnFocusRegained`, and `IsGamepadWorldAimActive` / `BlockPlayerMouse` across `anyBlockingPanelOpen=false/true` and KB/M), `8,386/8,386` `GameData` files unchanged.
  - `run_real_menu_load.py` (`backups/menuload-20261211-131249`, `29.5s`): `exit 0`, native `MainMenu → Save → Gaming` load + unmocked live `VerifyLiveGamepadNonInterference()` on real `CharacterInput.instance` (`anyBlocking=False, stopAllInput=False, characterInputFlag=True`) PASS, `Player.log` `0` exceptions, `8,386/8,386` `GameData` files unchanged.
  - `run_ui_smoke.py --os-probe=1.0` (`backups/ui324-20261211-131321`): `exit 0`, `passed=true` (`tab switch`, `scrollbar arrow`, `title drag`, `close button & capture release`), `Player.log` `0` exceptions, `8,386/8,386` `GameData` files unchanged.

© 2026 druidqwerty. MIT License. Free and open source; code written by AI, direction and testing by druid.

---

# ZED ZONE: Smart Companions 3.2.4 — Фикс скачков управления между геймпадом и клавиатурой

## Что исправлено

- **Исправлено постоянное перескакивание управления между геймпадом и клавиатурой/мышью (`SmartCompanionsInput`, `SmartCompanionsUI`, `SmartCompanionsUI_Runtime`):**
  - В режиме геймпада (`GameInputManager.isUsingController == true`) ванильный `MouseController.Update()` каждый кадр перемещает курсор в точку прицела через `Mouse.current.WarpCursorPosition(...)`, а `GamepadMouseSimulator` посылает синтетические события мыши (`lastSyntheticEventFrame`) и скрывает системный курсор. Ранее `SmartCompanionsInput.TickCursorGuard()` и гварды курсора UI принимали эти смещения и наведение на верхнюю плашку HUD за ввод мыши и принудительно сбрасывали `GameInputManager.isUsingController = false` и `lastKeyboardMouseActivityTime`, из-за чего интерфейс и управление постоянно прыгали между геймпадом и клавиатурой.
  - Полностью убраны запись в `GameInputManager.isUsingController` / `lastKeyboardMouseActivityTime` и опрос дельт `Input.mousePosition` — переключением между геймпадом и клавиатурой/мышью теперь управляет исключительно нативный `GameInputManager.CheckUsingController()`.
  - Восстановление системного курсора, `Cursor.lockState` и кэша `MouseController` полностью уступается геймпаду при активном `isUsingController` и в 2-кадровом окне синтетических событий `GamepadMouseSimulator`, сохраняя корректный возврат курсора при реальном переключении с геймпада на мышь (включая открытые `F8` / панель ящика и возврат фокуса после Alt-Tab).
  - Верхняя плашка `HudBadge` больше не перехватывает прицел и стрельбу игрока (`IsPointerOverOverlay` / `BlockPlayerMouse`) при активной игре с геймпадом в мире, сохраняя работу виртуального курсора геймпада в инвентаре, панели ящика и окне `F8`.
- **Включает все обновления `3.2.3`–`3.2.0`:** фиксы зарядной станции и древесного угля, опциональную запись лога событий и `[!] Метка бага` в `F8 → Настройки`, фикс зависания при простуде/жаре, авторемонт снаряжения во всех 18 слотах и вложенных сумках и полную совместимость с патчем `1.0.23`.

© 2026 druidqwerty. Лицензия MIT. Бесплатный открытый мод; код написан нейросетью (ИИ), постановка задач и тестирование — druid.
