using System;
using System.IO;
using System.Reflection;
using System.Linq;
using UnityEngine;
using ZedZone.Net;

namespace ZedZone.SmartCompanions.LiveSmoke
{
    // Run before combat in the disposable LiveRunner profile. Do not simulate any item actions.
    internal static class EquipmentAccessChecks
    {
        public static bool Succeeded { get; private set; }
        private static bool _finished, _captured, _moved, _requested;
        private static float _until, _bannerUntil;
        private static string _banner;
        private static GOAPAgent _agent;
        private static GOAPNPCData _npc;
        private static HumanCharacterController _player;
        private static Vector2 _origin;
        private static int _phase, _locks, _emptyLocks;
        private static IntPtr _equipment;
        private static readonly bool InputProbe = Environment.GetCommandLineArgs().Contains("--sc-equipment-input");
        private static bool _frozeForCheck, _sentKeys, _sentButton, _seenGear, _cancelTested;
        private static int _openFrame = -1;
        private static float _settleUntil = -1f;

        private static void Signal(string id, string text)
        {
            string path = Path.Combine(LiveSmokePlugin.Lab, id + ".json");
            File.WriteAllText(path + ".tmp", text);
            File.Move(path + ".tmp", path);
        }

        public static bool Tick()
        {
            if (_finished) return true;
            try
            {
                if (string.IsNullOrEmpty(LiveSmokePlugin.Lab) || LiveSmokePlugin.IsRealMenuLoadMode ||
                    string.Equals(LiveSmokePlugin.Lab, LiveSmokePlugin.OriginalBackslash, StringComparison.OrdinalIgnoreCase) ||
                    NetworkManager.isOnline || NetworkManager.isClient)
                    throw new InvalidOperationException("Requires the offline, disposable LiveRunner profile");
                float now = Time.realtimeSinceStartup;
                if (_until == 0f) _until = now + 15f;
                if (now > _until) throw new TimeoutException($"phase {_phase}: pending={CompanionEquipmentAccess.IsPending} active={NPCGearSession.isActive} hub={SmartCompanionsUI.ShowMainWindow} last={BaseSortingSystem.LastSortStatusBanner}");
                if (_phase == 0)
                {
                    if (!SmartCompanionsRuntimeGate.IsGameplaySimulationActive() || SmartCompanionsUI.ShowMainWindow ||
                        NPCGearSession.isActive || CharacterInput.instance.anyBlockingPanelOpen || CharacterInput.instance.stopAllInput) return false;
                    _player = GameController.instance.playerCharacter;
                    foreach (var ag in SmartChatterSystem.GetActiveTeammateAgents(true))
                    {
                        if (!Il2CppSafe.IsAliveUnity(ag) || !Il2CppSafe.IsAlive(ag.npcData) || !Il2CppSafe.IsAliveUnity(ag.humanCharacter) ||
                            Il2CppSafe.IsAlive(ag.npcData.petData) || !NPCGearOwnership.IsLocalPlayerTeammate(ag.npcData) ||
                            ag.npcData.zLevel != _player.characterData.zLevel || !NPCGearSession.CanChangeGearNow(ag.humanCharacter)) continue;
                        _agent = ag;
                        _npc = ag.npcData;
                        break;
                    }
                    if (!Il2CppSafe.IsAliveUnity(_agent)) return false;
                    _origin = _player.transform.position;
                    _banner = BaseSortingSystem.LastSortStatusBanner;
                    _bannerUntil = BaseSortingSystem.LastSortStatusBannerUntil;
                    _captured = true;
                    if (!_agent.humanCharacter.isScriptedMoveFreezeActive)
                    {
                        _agent.humanCharacter.BeginScriptedMoveFreeze();
                        _frozeForCheck = true;
                    }
                    if (!_agent.humanCharacter.IsInPlayerInteractRange)
                    {
                        _moved = true;
                        _player.TeleportTo((Vector2)_agent.humanCharacter.transform.position + Vector2.right * 0.55f, false);
                        Physics2D.SyncTransforms();
                    }
                    _phase = 1;
                    return false;
                }
                if (InputProbe && _sentKeys && Input.anyKeyDown)
                    LiveSmokePlugin.Logger.LogInfo($"[InputGear] key F8={Input.GetKeyDown(KeyCode.F8)} K={Input.GetKeyDown(KeyCode.K)} Ctrl={Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)} allowed={SmartCompanionsInput.CanProcessWorldHotkeys()} panel={SmartCompanionsUI.ShowMainWindow} range={_agent.humanCharacter.IsInPlayerInteractRange}");
                if (_phase != 4 && (!_agent.humanCharacter.IsInPlayerInteractRange ||
                    Vector2.Distance(_player.transform.position, _agent.humanCharacter.transform.position) > 1.0f))
                {
                    // Keep the fixture in reach while the driver checks negative keys.
                    _moved = true;
                    _player.TeleportTo((Vector2)_agent.humanCharacter.transform.position + Vector2.right * 0.55f, false);
                    Physics2D.SyncTransforms();
                }
                if (_phase == 1)
                {
                    var human = _agent.humanCharacter;
                    if (!human.IsInPlayerInteractRange || Vector2.Distance(human.transform.position, _player.transform.position) > BasicCharacterController.playerCharacterInteractDistance) return false;
                    _equipment = human.characterData.characterEquipmentData.Pointer;
                    _locks = _npc.gearLockMask;
                    _emptyLocks = _npc.gearLockEmptyMask;
                    if (InputProbe)
                    {
                        if (!_sentKeys)
                        {
                            if (!SmartCompanionsInput.CanProcessWorldHotkeys()) return false;
                            SquadHotkeys.Map.Reset();
                            if (SquadHotkeys.Map.Assign(Shortcut.Hub, new Chord("K", KeyMods.Ctrl), out _) != BindResult.Ok)
                                throw new Exception("Could not bind Ctrl+K in test profile");
                            Signal("ready-keys", "{}");
                            _sentKeys = true;
                            return false;
                        }
                        if (!SmartCompanionsUI.ShowMainWindow) return false;
                        if (!File.Exists(Path.Combine(LiveSmokePlugin.Lab, "send-combo")))
                            throw new Exception("Old binding or wrong modifier opened the hub");
                        if (_openFrame < 0) _openFrame = Time.frameCount;
                        if (Time.frameCount - _openFrame < 3) return false;
                        LiveSmokePlugin.Logger.LogInfo("[InputGear] PASS rebound Ctrl+K opens hub, F8 and K ignored");
                    }
                    else SmartCompanionsUI.ShowMainWindow = true;
                    // Deliberately desynchronise only the NPC's floor tag, never across a frame.
                    var floor = _npc.zLevel;
                    _requested = true;
                    try
                    {
                        _npc.zLevel = (sbyte)(floor == 0 ? 1 : 0);
                        if (CompanionEquipmentAccess.TryOpen(_agent) || CompanionEquipmentAccess.IsPending || NPCGearSession.isActive || !SmartCompanionsUI.ShowMainWindow)
                            throw new Exception("cross-floor opening accepted");
                    }
                    finally { _npc.zLevel = floor; }
                    _phase = 2;
                    _until = now + 5f;
                    return false;
                }
                if (_phase == 5)
                {
                    if (CompanionEquipmentAccess.IsPending || NPCGearSession.isActive || CharacterInput.instance.anyBlockingPanelOpen) return false;
                    if (SmartCompanionsUI.ShowMainWindow) throw new Exception("Cancelled request reopened the hub");
                    // Let the native close animation complete and require the panel to stay closed.
                    if (_settleUntil < 0f) _settleUntil = now + 0.55f;
                    if (now < _settleUntil) return false;
                    LiveSmokePlugin.Logger.LogInfo("PASS [EquipmentCancel] cancelled pending session left no blocking panel");
                    SmartCompanionsUI.ShowMainWindow = true;
                    _phase = 2;
                    _until = now + 5f;
                    return false;
                }
                if (_phase == 2)
                {
                    if (NPCGearSession.isActive || !SmartCompanionsUI.ShowMainWindow) throw new Exception("cross-floor request opened later");
                    if (!_agent.humanCharacter.IsInPlayerInteractRange ||
                        Vector2.Distance(_agent.humanCharacter.transform.position, _player.transform.position) > BasicCharacterController.playerCharacterInteractDistance) return false;
                    LiveSmokePlugin.Logger.LogInfo($"[EquipmentAccess] in range distance={Vector2.Distance(_agent.humanCharacter.transform.position, _player.transform.position):F2} allowed={BasicCharacterController.playerCharacterInteractDistance:F2} floors={_npc.zLevel}/{_agent.humanCharacter.characterData.zLevel}/{_player.characterData.zLevel}");
                    if (!InputProbe && !_cancelTested)
                    {
                        _cancelTested = true;
                        if (CompanionEquipmentAccess.TryOpen(_agent) || !CompanionEquipmentAccess.IsPending)
                            throw new Exception("Expected a pending native request");
                        SmartCompanionsUI.ShowMainWindow = false;
                        _phase = 5;
                        return false;
                    }
                    if (InputProbe)
                    {
                        const BindingFlags flags = BindingFlags.Static | BindingFlags.NonPublic;
                        var rect = (Rect)typeof(SmartCompanionsUI).GetField("_mainWinRect", flags).GetValue(null);
                        var first = SmartChatterSystem.GetActiveTeammateAgents().FirstOrDefault();
                        if (!Il2CppSafe.IsAliveUnity(first) || first.Pointer != _agent.Pointer) throw new Exception("First row not the eligible target");
                        float scale = SmartCompanionsUI.EffectiveUiScale;
                        Signal("ready-gear", FormattableString.Invariant($"{{\"x\":{(rect.x + 695f) * scale},\"y\":{(rect.y + 378f) * scale}}}"));
                        ScreenCapture.CaptureScreenshot(Path.Combine(LiveSmokePlugin.Lab, "squad-in-game.png"));
                        _sentButton = true;
                    }
                    else if (CompanionEquipmentAccess.TryOpen(_agent)) SmartCompanionsUI.ShowMainWindow = false;
                    else if (!CompanionEquipmentAccess.IsPending) throw new Exception("request denied: " + BaseSortingSystem.LastSortStatusBanner);
                    _phase = 3;
                    return false;
                }
                if (_phase == 3)
                {
                    // Production Update polls the delayed native open; require both selection and hub handoff.
                    if (!_sentButton && !CompanionEquipmentAccess.IsPending && !NPCGearSession.isActive)
                        throw new Exception("Delayed request ended without gear: " + BaseSortingSystem.LastSortStatusBanner);
                    if (!NPCGearSession.isActive || SmartCompanionsUI.ShowMainWindow) return false;
                    var panel = PlayerPanel._instance;
                    if (NPCGearSession.npcData.Pointer != _npc.Pointer || NPCGearSession.npcAgent.Pointer != _agent.Pointer ||
                        NPCGearSession.npcCharacter.Pointer != _agent.humanCharacter.Pointer || !panel.isNPCGearMode ||
                        !panel.gameObject.activeInHierarchy || !panel.npcGearCenterPanel.gameObject.activeInHierarchy)
                        throw new Exception("wrong target or no gear view");
                    if (!CompanionEquipmentAccess.IsGearScreenOpen()) throw new Exception("Gear overlay gate missing");
                    if (_sentButton && !_seenGear)
                    {
                        ScreenCapture.CaptureScreenshot(Path.Combine(LiveSmokePlugin.Lab, "native-gear.png"));
                        LiveSmokePlugin.Logger.LogInfo("[InputGear] PASS actual Equipment button opened the selected native panel");
                        _seenGear = true;
                        return false;
                    }
                    if (CompanionEquipmentAccess.TryOpen(_agent)) throw new Exception("duplicate session accepted");
                    Restore();
                    _phase = 4;
                    _until = now + 3f;
                    return false;
                }
                if (NPCGearSession.isActive || CharacterInput.instance.anyBlockingPanelOpen || CharacterInput.instance.stopAllInput) return false;
                if (_npc.gearLockMask != _locks || _npc.gearLockEmptyMask != _emptyLocks ||
                    _agent.humanCharacter.characterData.characterEquipmentData.Pointer != _equipment)
                    throw new Exception("gear state changed");
                LiveSmokePlugin.Logger.LogInfo("PASS [EquipmentAccess] floor guard, selected NPC gear, hub handoff, duplicate guard, locks and input restored");
                Succeeded = _finished = true;
            }
            catch (Exception ex)
            {
                try { Restore(); }
                catch (Exception rollback) { LiveSmokePlugin.Logger.LogError("[EquipmentAccess] rollback: " + rollback); }
                LiveSmokePlugin.Logger.LogError("FAIL [EquipmentAccess] phase " + _phase + ": " + ex);
                _finished = true;
            }
            return true;
        }

        private static void Restore()
        {
            if (!_captured) return;
            CompanionEquipmentAccess.ResetPending();
            try
            {
                if (_requested && NPCGearSession.isActive && NPCGearSession.npcData.Pointer == _npc.Pointer)
                    NPCGearSession.CloseIfShowing(_npc);
            }
            finally
            {
                SmartCompanionsUI.ShowMainWindow = false;
                BaseSortingSystem.LastSortStatusBanner = _banner;
                BaseSortingSystem.LastSortStatusBannerUntil = _bannerUntil;
                if (_frozeForCheck && Il2CppSafe.IsAliveUnity(_agent) && Il2CppSafe.IsAliveUnity(_agent.humanCharacter))
                    _agent.humanCharacter.EndScriptedMoveFreeze();
                if (_moved && Il2CppSafe.IsAliveUnity(_player))
                {
                    _player.TeleportTo(_origin, false);
                    Physics2D.SyncTransforms();
                }
                _captured = false;
            }
        }
    }
}
