using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using ZedZone.Net;
using static ZedZone.SmartCompanions.CompanionConfigStore;

namespace ZedZone.SmartCompanions
{
    public static class CompanionEquipmentAccess
    {
        // OpenForNPC starts OpenDelayed. Only a confirmed gear view should dismiss the hub.
        private static GOAPAgent _target;
        private static IntPtr _world, _player, _npc, _human;
        private static string _guid;
        private static float _deadline;
        private static bool _cancelled;
        private static string _lastRefusal;

        // A request is native and asynchronous. If the player closes the hub while
        // waiting, only close the matching result, never a different NPC's session.
        internal static void CancelPending()
        {
            if (IsPending) _cancelled = true;
        }

        public static bool IsPending => !ReferenceEquals(_target, null);

        internal static bool IsGearScreenOpen()
        {
            try { return ReadGearScreen(); } catch { return false; }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool ReadGearScreen() => NPCGearSession.isActive && Visible(PlayerPanel._instance);

        public static void ResetPending()
        {
            _target = null;
            _guid = null;
            _world = _player = _npc = _human = IntPtr.Zero;
            _deadline = 0f;
            _cancelled = false;
        }

        public static bool TryOpen(GOAPAgent ag)
        {
            if (!ReferenceEquals(_target, null)) return false;
            try { return Request(ag); }
            catch (Exception ex) { return Failed(ex); }
        }

        public static bool PollOpened()
        {
            if (ReferenceEquals(_target, null)) return false;
            try { return Confirm(); }
            catch (Exception ex) { return Failed(ex); }
        }

        private static bool Failed(Exception ex)
        {
            ResetPending();
            SmartCompanionsPlugin.LogWarning("NPC gear: " + ex.Message);
            return Refuse(L("Не удалось открыть экипировку.", "Could not open equipment.", "无法打开装备界面。"));
        }

        private static bool Refuse(string message)
        {
            _lastRefusal = message;
            BaseSortingSystem.SetBanner(message, 4f);
            return false;
        }

        private static bool Visible(Component panel) => Il2CppSafe.IsAliveUnity(panel) && panel.gameObject.activeInHierarchy;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool Request(GOAPAgent ag)
        {
            if (!SmartCompanionsRuntimeGate.IsGameplaySimulationActive() || !SmartCompanionsInput.CanProcessWorldHotkeys() ||
                LockPickingPanel.isHoldingCursor || HudVisibility.mainCanvasHidden || NPCGearSession.isActive ||
                Visible(PlayerPanel._instance) || Visible(LootInventoryPanel._instance) ||
                !Il2CppSafe.IsAliveUnity(CharacterInput.instance) || CharacterInput.instance.anyBlockingPanelOpen)
                return Refuse(L("Закройте другие окна и вернитесь в игру.", "Close other panels and resume play.", "请关闭其他窗口并继续游戏。"));

            var gc = GameController.instance;
            var player = gc.playerCharacter;
            if (!Il2CppSafe.IsAliveUnity(ag) || !Il2CppSafe.IsAlive(ag.npcData) ||
                !Il2CppSafe.IsAliveUnity(ag.humanCharacter) || Il2CppSafe.IsAlive(ag.npcData.petData) ||
                !Il2CppSafe.IsAlive(ag.humanCharacter.characterData) || !Il2CppSafe.IsAlive(ag.humanCharacter.characterData.characterEquipmentData))
                return Refuse(L("Выберите напарника-человека.", "Select a human companion.", "请选择人类队友。"));

            if (!Eligible(ag, player)) return false;
            _target = ag;
            _world = gc.gameData.Pointer;
            _player = player.Pointer;
            _npc = ag.npcData.Pointer;
            _human = ag.humanCharacter.Pointer;
            _guid = ag.npcData.npcGUID;
            _deadline = Time.realtimeSinceStartup + 2f;
            NPCGearSession.OpenForNPC(ag.npcData);
            return PollOpened();
        }

        private static bool Eligible(GOAPAgent ag, HumanCharacterController player)
        {
            var npc = ag.npcData;
            var human = ag.humanCharacter;
            var local = player.characterData;
            if (NetworkManager.isClient || (NetworkManager.isOnline && (!NetworkManager.isHost ||
                string.IsNullOrEmpty(local.characterId) || !string.Equals(local.characterId, npc.leaderCharacterGUID, StringComparison.OrdinalIgnoreCase))) ||
                !MultiplayerSyncSystem.CanLocalPlayerCommand(npc) || !NPCGearOwnership.IsLocalPlayerTeammate(npc) ||
                string.IsNullOrEmpty(npc.npcGUID) || !GOAPNPCManager.instance.activeNPCs.TryGetValue(npc.npcGUID, out var active) ||
                !Il2CppSafe.IsAliveUnity(active) || active.Pointer != ag.Pointer || human.isNetPuppet || human.Pointer == player.Pointer)
                return Refuse(L("Доступно только для своих напарников в одиночной игре или у хоста.",
                    "Only your own companions, in solo play or as host.", "仅限单人模式或主机管理自己的队友。"));

            float reach = BasicCharacterController.playerCharacterInteractDistance;
            if (npc.zLevel != local.zLevel || human.characterData.zLevel != local.zLevel || !human.IsInPlayerInteractRange ||
                !(reach > 0f && Vector2.Distance(player.transform.position, human.transform.position) <= reach))
                return Refuse(L("Подойдите к напарнику на том же этаже.", "Move closer on the same floor.", "请在同一楼层靠近队友。"));

            if (player.deadFlag || human.deadFlag || CharacterAidManager.IsDowned(player) || CharacterAidManager.IsDowned(human) ||
                player.isDriving || human.isDriving || Il2CppSafe.IsAliveUnity(player.drivingVehicle) ||
                Il2CppSafe.IsAliveUnity(human.drivingVehicle) || !NPCGearSession.CanChangeGearNow(human))
                return Refuse(L("Сейчас нельзя менять экипировку.", "Equipment cannot be changed right now.", "当前无法更换装备。"));

            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool Confirm()
        {
            if (!SmartCompanionsRuntimeGate.IsGameplayWorldReady() || GameController.instance.gameData.Pointer != _world ||
                GameController.instance.playerCharacter.Pointer != _player)
            {
                ResetPending();
                return false;
            }
            bool current = Il2CppSafe.IsAliveUnity(_target) && Il2CppSafe.IsAlive(_target.npcData) &&
                _target.npcData.Pointer == _npc && _target.npcData.npcGUID == _guid &&
                Il2CppSafe.IsAliveUnity(_target.humanCharacter) && _target.humanCharacter.Pointer == _human;
            var panel = PlayerPanel._instance;
            bool ours = NPCGearSession.isActive && Il2CppSafe.IsAlive(NPCGearSession.npcData) &&
                NPCGearSession.npcData.Pointer == _npc && NPCGearSession.npcData.npcGUID == _guid;
            if (_cancelled)
            {
                if (ours) NPCGearSession.CloseIfShowing(NPCGearSession.npcData);
                if (ours || !current || NPCGearSession.isActive || Time.realtimeSinceStartup >= _deadline) ResetPending();
                return false;
            }
            // Native opening is delayed. Recheck the actor and range, not the now-blocking panel.
            if (current && ours && !Eligible(_target, GameController.instance.playerCharacter))
            {
                ResetPending();
                NPCGearSession.CloseIfShowing(NPCGearSession.npcData);
                return false;
            }
            if (current && ours && Il2CppSafe.IsAliveUnity(NPCGearSession.npcAgent) &&
                NPCGearSession.npcAgent.Pointer == _target.Pointer && Il2CppSafe.IsAliveUnity(NPCGearSession.npcCharacter) &&
                NPCGearSession.npcCharacter.Pointer == _human && Visible(panel) && panel.isNPCGearMode && Visible(panel.npcGearCenterPanel))
            {
                if (_lastRefusal != null && BaseSortingSystem.LastSortStatusBanner == _lastRefusal)
                    BaseSortingSystem.LastSortStatusBannerUntil = -1f;
                _lastRefusal = null;
                ResetPending();
                return true;
            }
            if (current && Time.realtimeSinceStartup < _deadline) return false;
            ResetPending();
            if (ours) NPCGearSession.CloseIfShowing(NPCGearSession.npcData);
            return Refuse(L("Игра не открыла экипировку выбранного напарника.",
                "The game did not open the selected companion’s equipment.", "游戏未打开所选队友的装备界面。"));
        }
    }
}
