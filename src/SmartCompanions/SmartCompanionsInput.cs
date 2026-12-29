using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;

namespace ZedZone.SmartCompanions
{
    /// <summary>
    /// IMGUI Event.Use does not consume Unity's polled mouse input. Gate the game's
    /// local CharacterInput instead; IMGUI and companion AI must keep receiving updates.
    /// </summary>
    public static class SmartCompanionsInput
    {
        private static bool _modalReleasePending;
        private static bool _mouseReleasePending;
        private static int _modalReleasedFrame = -1;
        private static int _mouseReleasedFrame = -1;
        private static float _nextWarningTime;
        private static bool _wasUsingController;
        private static bool _wasMainWindowOpen;
        private static bool _wasUiActive;
        private static int _cursorRefreshFramesRemaining;
        private static int _lastCursorRefreshFrame = -1;

        public static bool IsUsingControllerMode() => IsUsingControllerSafe();

        public static bool IsGamepadWorldAimActive() =>
            IsUsingControllerSafe() && IsCharacterGameplayInputActiveSafe();

        public static bool ShouldDeferCursorToController() =>
            IsUsingControllerSafe() || IsSyntheticGamepadMouseFrameSafe();

        private static void ScheduleCursorRefreshFrames(int frames)
        {
            if (frames > _cursorRefreshFramesRemaining)
                _cursorRefreshFramesRemaining = frames;
        }

        private static void RestoreCursorLockForDisplayMode()
        {
            if (ShouldDeferCursorToController() || IsLockPickingHoldingCursorSafe() || IsEndingSequenceBusySafe())
                return;
            CursorLockMode desired = IsWindowedModeSafe() ? CursorLockMode.None : CursorLockMode.Confined;
            if (Cursor.lockState != desired)
                Cursor.lockState = desired;
        }

        public static void NotifyUiInteractionOrClose(bool closedOrCollapsed = false)
        {
            try
            {
                if (Application.isBatchMode) return;
                if (!SmartCompanionsRuntimeGate.IsUiAllowedToRenderAndCapture()) return;
                if (IsEndingSequenceBusySafe()) return;
                if (!IsGameControllerAliveSafe()) return;

                // Never override GameInputManager.isUsingController / lastKeyboardMouseActivityTime:
                // the game's own GameInputManager.CheckUsingController() owns KB/M <-> gamepad transitions.
                if (ShouldDeferCursorToController())
                {
                    _cursorRefreshFramesRemaining = 0;
                    return;
                }

                InvalidateCursorCacheSafe();
                ScheduleCursorRefreshFrames(closedOrCollapsed ? 4 : 2);

                if (!IsLockPickingHoldingCursorSafe() && !IsMainCanvasHiddenSafe())
                {
                    Cursor.visible = true;
                    RestoreCursorLockForDisplayMode();
                }
            }
            catch { }
        }

        public static void ForceRestoreOsCursorFromUi()
        {
            try
            {
                if (Application.isBatchMode) return;
                if (!SmartCompanionsRuntimeGate.IsUiAllowedToRenderAndCapture()) return;
                if (IsEndingSequenceBusySafe()) return;
                if (!IsGameControllerAliveSafe()) return;
                if (IsLockPickingHoldingCursorSafe() || IsMainCanvasHiddenSafe()) return;

                if (ShouldDeferCursorToController())
                {
                    _cursorRefreshFramesRemaining = 0;
                    return;
                }

                InvalidateCursorCacheSafe();
                Cursor.visible = true;
                RestoreCursorLockForDisplayMode();
                ScheduleCursorRefreshFrames(2);
            }
            catch { }
        }

        public static void OnFocusRegained()
        {
            try
            {
                if (Application.isBatchMode) return;
                if (!SmartCompanionsRuntimeGate.IsUiAllowedToRenderAndCapture()) return;
                if (IsEndingSequenceBusySafe()) return;

                if (ShouldDeferCursorToController())
                {
                    _cursorRefreshFramesRemaining = 0;
                    return;
                }

                InvalidateCursorCacheSafe();
                ScheduleCursorRefreshFrames(3);
                Vector3 mp = Input.mousePosition;
                bool overOverlay = SmartCompanionsUI.IsPointerOverOverlay(new Vector2(mp.x, Screen.height - mp.y));
                bool gameplayCursorAllowed = !IsLockPickingHoldingCursorSafe() &&
                                             !IsMainCanvasHiddenSafe() &&
                                             IsLocalPlayerAliveSafe();
                if (SmartCompanionsUI.ShowMainWindow || overOverlay || gameplayCursorAllowed)
                {
                    Cursor.visible = true;
                    RestoreCursorLockForDisplayMode();
                }
            }
            catch { }
        }

        public static void TickCursorGuard()
        {
            try
            {
                if (Application.isBatchMode) return;
                if (!SmartCompanionsRuntimeGate.IsUiAllowedToRenderAndCapture() || IsEndingSequenceBusySafe() || !IsGameControllerAliveSafe())
                {
                    _wasMainWindowOpen = false;
                    _wasUiActive = false;
                    _wasUsingController = IsUsingControllerSafe();
                    _cursorRefreshFramesRemaining = 0;
                    return;
                }

                bool isUsingControllerNow = IsUsingControllerSafe();
                bool syntheticGamepadFrame = IsSyntheticGamepadMouseFrameSafe();
                if (isUsingControllerNow || syntheticGamepadFrame)
                {
                    // In gamepad mode, MouseController.Update() warps Mouse.current to the gamepad aim point
                    // every frame and GamepadMouseSimulator injects synthetic mouse events + hides the OS cursor.
                    // Never treat warped/synthetic mouse coordinates as KB/M input or force Cursor.visible = true.
                    if (isUsingControllerNow)
                        _wasUsingController = true;
                    _cursorRefreshFramesRemaining = 0;
                    _wasMainWindowOpen = SmartCompanionsUI.ShowMainWindow;
                    _wasUiActive = SmartCompanionsUI.ShowMainWindow || SmartCompanionsUI.IsChestBarVisibleForCursor();
                    return;
                }

                bool transitionedFromController = _wasUsingController;
                _wasUsingController = false;

                Vector3 mp = Input.mousePosition;
                bool hudHovered = SmartCompanionsUI.IsPointerOverOverlay(new Vector2(mp.x, Screen.height - mp.y));
                bool chestBarVisible = SmartCompanionsUI.IsChestBarVisibleForCursor();
                bool uiActive = SmartCompanionsUI.ShowMainWindow || chestBarVisible || hudHovered;
                bool uiJustClosed = (_wasUiActive && !uiActive) || (_wasMainWindowOpen && !SmartCompanionsUI.ShowMainWindow);
                bool uiJustOpened = !_wasUiActive && uiActive;

                if (uiActive)
                {
                    if (uiJustOpened || transitionedFromController || !Cursor.visible || Cursor.lockState == CursorLockMode.Locked)
                    {
                        Cursor.visible = true;
                        InvalidateCursorCacheSafe();
                        RestoreCursorLockForDisplayMode();
                        if (transitionedFromController)
                            ScheduleCursorRefreshFrames(2);
                    }
                }
                else if (uiJustClosed)
                {
                    InvalidateCursorCacheSafe();
                    ScheduleCursorRefreshFrames(3);
                    if (!IsLockPickingHoldingCursorSafe() && !IsMainCanvasHiddenSafe())
                    {
                        Cursor.visible = true;
                        RestoreCursorLockForDisplayMode();
                    }
                }
                else if (transitionedFromController && IsLocalPlayerAliveSafe())
                {
                    if (!IsLockPickingHoldingCursorSafe() && !IsMainCanvasHiddenSafe())
                    {
                        Cursor.visible = true;
                        InvalidateCursorCacheSafe();
                        RestoreCursorLockForDisplayMode();
                        ScheduleCursorRefreshFrames(2);
                    }
                }

                if (_cursorRefreshFramesRemaining > 0)
                {
                    if (_lastCursorRefreshFrame != Time.frameCount)
                    {
                        _lastCursorRefreshFrame = Time.frameCount;
                        _cursorRefreshFramesRemaining--;
                        InvalidateCursorCacheSafe();
                    }
                    if (!IsLockPickingHoldingCursorSafe() && !IsMainCanvasHiddenSafe())
                    {
                        Cursor.visible = true;
                        RestoreCursorLockForDisplayMode();
                    }
                }

                _wasMainWindowOpen = SmartCompanionsUI.ShowMainWindow;
                _wasUiActive = uiActive;
            }
            catch { }
        }

        public static bool CanProcessWorldHotkeys()
        {
            try
            {
                if (!SmartCompanionsRuntimeGate.IsGameplayWorldReady()) return false;
                if (IsEndingSequenceBusySafe()) return false;
                if (!IsLocalPlayerAliveSafe()) return false;
                if (IsTextEntryActive() || CompanionEquipmentAccess.IsGearScreenOpen()) return false;
                if (GUIUtility.keyboardControl != 0) return false;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool CanProcessSortBaseHotkey()
        {
            try
            {
                if (!CanProcessWorldHotkeys()) return false;
                if (SmartCompanionsUI.ShowMainWindow) return false;
                if (IsLockPickingHoldingCursorSafe()) return false;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool CanProcessGameplayWorldOrders()
        {
            try
            {
                if (!CanProcessSortBaseHotkey()) return false;
                // Sorting has a separate gate. A second key must not let other orders through.
                return !IsLootInventoryPanelActiveSafe();
            }
            catch
            {
                return false;
            }
        }

        public static bool BlockPlayerControls
        {
            get
            {
                try
                {
                    if (!SmartCompanionsRuntimeGate.IsUiAllowedToRenderAndCapture())
                    {
                        _modalReleasePending = false;
                        _mouseReleasePending = false;
                        return false;
                    }
                    return CaptureUntilReleased(SmartCompanionsUI.ShowMainWindow,
                        ref _modalReleasePending, ref _modalReleasedFrame);
                }
                catch
                {
                    return false;
                }
            }
        }

        public static bool BlockPlayerMouse
        {
            get
            {
                try
                {
                    if (!SmartCompanionsRuntimeGate.IsUiAllowedToRenderAndCapture())
                    {
                        _modalReleasePending = false;
                        _mouseReleasePending = false;
                        return false;
                    }
                    if (BlockPlayerControls) return true;
                    var cursor = Input.mousePosition;
                    bool overPanel = SmartCompanionsUI.IsPointerOverOverlay(
                        new Vector2(cursor.x, Screen.height - cursor.y));
                    return CaptureUntilReleased(overPanel,
                        ref _mouseReleasePending, ref _mouseReleasedFrame);
                }
                catch
                {
                    return false;
                }
            }
        }

        // --- Safe wrappers & [NoInlining] interop accessors ---

        private static void InvalidateCursorCacheSafe()
        {
            try { CallInvalidateCursorCache(); }
            catch { }
        }

        private static bool IsLockPickingHoldingCursorSafe()
        {
            try { return ReadLockPickingIsHoldingCursor(); }
            catch { return false; }
        }

        private static bool IsMainCanvasHiddenSafe()
        {
            try { return ReadMainCanvasHidden(); }
            catch { return false; }
        }

        private static bool IsUsingControllerSafe()
        {
            try { return ReadIsUsingController(); }
            catch { return false; }
        }

        private static bool IsSyntheticGamepadMouseFrameSafe()
        {
            try { return ReadIsSyntheticGamepadMouseFrame(); }
            catch { return false; }
        }

        private static bool IsCharacterGameplayInputActiveSafe()
        {
            try { return ReadIsCharacterGameplayInputActive(); }
            catch { return false; }
        }

        internal static bool IsTextEntryActive()
        {
            try { if (ReadIsTypingChat()) return true; } catch { }
            try { if (ReadInlineRename()) return true; } catch { }
            try { if (ReadNativeKeyCapture()) return true; } catch { }
            try { return ReadTextInput(); } catch { return false; }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool ReadInlineRename() => InlineRenameField.IsTyping;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool ReadNativeKeyCapture() => KeyMappingPanel.IsCapturingOrJustEnded;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool ReadTextInput()
        {
            var input = CharacterInput.instance;
            return Il2CppSafe.IsAliveUnity(input) && input.isInputingText;
        }

        private static bool IsLootInventoryPanelActiveSafe()
        {
            try { return ReadIsLootInventoryPanelActive(); }
            catch { return false; }
        }

        private static bool IsGameControllerAliveSafe()
        {
            try { return ReadIsGameControllerAlive(); }
            catch { return false; }
        }

        private static bool IsLocalPlayerAliveSafe()
        {
            try { return ReadIsLocalPlayerAlive(); }
            catch { return false; }
        }

        private static bool IsEndingSequenceBusySafe()
        {
            try { return ReadSecondIslandEndingBusy(); }
            catch { return false; }
        }

        private static bool IsWindowedModeSafe()
        {
            try { return ReadIsWindowedMode(); }
            catch { return false; }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void CallInvalidateCursorCache() => MouseController.InvalidateCursorCache();

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool ReadSecondIslandEndingBusy() => SecondIslandEndingDirector.Busy;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool ReadIsWindowedMode()
        {
            var gc = GameController.instance;
            return Il2CppSafe.IsAliveUnity(gc) && Il2CppSafe.IsAlive(gc.gameSettings) && gc.gameSettings.windowedBool;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool ReadLockPickingIsHoldingCursor() => LockPickingPanel.isHoldingCursor;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool ReadMainCanvasHidden() => HudVisibility.mainCanvasHidden;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool ReadIsUsingController() => GameInputManager.isUsingController;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool ReadIsSyntheticGamepadMouseFrame()
        {
            int lastFrame = GamepadMouseSimulator.lastSyntheticEventFrame;
            return lastFrame > 0 && Time.frameCount <= lastFrame + 2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool ReadIsCharacterGameplayInputActive()
        {
            if (!Il2CppSafe.IsAliveUnity(GameController.instance))
                return false;
            var ci = CharacterInput.instance;
            if (!Il2CppSafe.IsAliveUnity(ci))
                return false;
            return !ci.anyBlockingPanelOpen && !SmartCompanionsUI.IsChestBarVisibleForCursor();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool ReadIsTypingChat() => ZedZone.Net.NetChatBar.isTypingChat;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool ReadIsLootInventoryPanelActive()
        {
            var lootPanel = LootInventoryPanel._instance;
            return Il2CppSafe.IsAliveUnity(lootPanel)
                && Il2CppSafe.IsAliveUnity(lootPanel.gameObject)
                && lootPanel.gameObject.activeInHierarchy;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool ReadIsGameControllerAlive() => Il2CppSafe.IsAliveUnity(GameController.instance);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool ReadIsLocalPlayerAlive()
        {
            var gc = GameController.instance;
            return Il2CppSafe.IsAliveUnity(gc) && Il2CppSafe.IsAliveUnity(gc.playerCharacter);
        }

        private static bool CaptureUntilReleased(bool capture, ref bool pending, ref int releasedFrame)
        {
            if (capture)
            {
                pending = true;
                releasedFrame = -1;
                return true;
            }
            if (!pending) return false;
            // Keep capture when the cursor leaves a button while dragging, or the hub
            // closes on MouseUp. Never turn that UI gesture into a world attack.
            if (Input.GetMouseButton(0) || Input.GetMouseButton(1) || Input.GetMouseButton(2))
            {
                releasedFrame = -1;
                return true;
            }
            if (releasedFrame < 0) releasedFrame = Time.frameCount;
            if (Time.frameCount <= releasedFrame) return true;
            pending = false;
            return false;
        }

        private static bool LocalPlayerInput(CharacterInput input)
        {
            // CharacterInput is the player's own controller, unlike NPC/GOAP controllers.
            return Il2CppSafe.IsAliveUnity(input);
        }

        private static void StopMovement(CharacterInput input)
        {
            try
            {
                input.movementInput = Vector2.zero;
                var character = input.characterController;
                if (Il2CppSafe.IsAliveUnity(character)) character.movementInput = Vector2.zero;
            }
            catch (Exception e)
            {
                if (Time.unscaledTime < _nextWarningTime) return;
                _nextWarningTime = Time.unscaledTime + 30f;
                SmartCompanionsPlugin.LogWarning("UI input capture: " + e.Message);
            }
        }

        [HarmonyPatch]
        public static class ModalGates
        {
            private static IEnumerable<MethodBase> TargetMethods()
            {
                var m1 = AccessTools.PropertyGetter(typeof(CharacterInput), "stopAllInput");
                if (m1 != null) yield return m1;
                var m2 = AccessTools.PropertyGetter(typeof(CharacterInput), "stopAllInputExceptAreaSwitch");
                if (m2 != null) yield return m2;
            }

            private static bool Prefix(CharacterInput __instance, ref bool __result)
            {
                try
                {
                    if (!LocalPlayerInput(__instance) || !BlockPlayerControls) return true;
                    __result = true;
                    return false;
                }
                catch
                {
                    return true;
                }
            }
        }

        [HarmonyPatch]
        public static class MouseGates
        {
            private static IEnumerable<MethodBase> TargetMethods()
            {
                var m1 = AccessTools.PropertyGetter(typeof(CharacterInput), "CanPressMouse");
                if (m1 != null) yield return m1;
                var m2 = AccessTools.PropertyGetter(typeof(CharacterInput), "CanControlMouseActions");
                if (m2 != null) yield return m2;
            }

            private static bool Prefix(CharacterInput __instance, ref bool __result)
            {
                try
                {
                    if (!LocalPlayerInput(__instance) || !BlockPlayerMouse) return true;
                    __result = false;
                    return false;
                }
                catch
                {
                    return true;
                }
            }
        }

        [HarmonyPatch]
        public static class ControlUpdates
        {
            private static IEnumerable<MethodBase> TargetMethods()
            {
                var m1 = AccessTools.Method(typeof(CharacterInput), "UpdateCharacterInput");
                if (m1 != null) yield return m1;
                var m2 = AccessTools.Method(typeof(CharacterInput), "UpdateDrivingInput");
                if (m2 != null) yield return m2;
            }

            private static bool Prefix(CharacterInput __instance)
            {
                try
                {
                    if (!LocalPlayerInput(__instance) || !BlockPlayerControls) return true;
                    StopMovement(__instance);
                    return false;
                }
                catch
                {
                    return true;
                }
            }
        }

        [HarmonyPatch(typeof(CharacterInput), "UpdateCameraZoom")]
        public static class CameraZoom
        {
            private static bool Prefix(CharacterInput __instance)
            {
                try
                {
                    return !LocalPlayerInput(__instance) || !BlockPlayerMouse;
                }
                catch
                {
                    return true;
                }
            }
        }

        // Defense in depth for a weapon action queued before the UI opened. This is
        // deliberately scoped by native player pointer; NPC attacks are unaffected.
        [HarmonyPatch]
        public static class PlayerFire
        {
            private static IEnumerable<MethodBase> TargetMethods()
            {
                // The player uses Human overrides. Do not detour the unused base-class
                // no-op bodies: IL2CPP can merge those stubs with unrelated methods.
                var m1 = AccessTools.DeclaredMethod(typeof(HumanCharacterController), "Fire");
                if (m1 != null) yield return m1;
                var m2 = AccessTools.DeclaredMethod(typeof(HumanCharacterController), "Fire_Gun");
                if (m2 != null) yield return m2;
                var m3 = AccessTools.DeclaredMethod(typeof(HumanCharacterController), "MeleeAttack");
                if (m3 != null) yield return m3;
                var m4 = AccessTools.DeclaredMethod(typeof(HumanCharacterController), "OnMeleeWeaponFireHold");
                if (m4 != null) yield return m4;
            }

            private static bool Prefix(BasicCharacterController __instance)
            {
                try
                {
                    var player = GameController.instance?.playerCharacter;
                    if (!Il2CppSafe.IsAliveUnity(player) || !Il2CppSafe.IsAliveUnity(__instance)
                        || __instance.Pointer != player.Pointer) return true;
                    return !BlockPlayerMouse;
                }
                catch { return true; } // Never suppress an unidentified NPC's action.
            }
        }
    }
}
