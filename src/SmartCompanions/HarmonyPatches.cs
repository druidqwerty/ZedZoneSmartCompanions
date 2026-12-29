using System;
using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;

namespace ZedZone.SmartCompanions
{
    public static class CustomNpcCommands
    {
        public const string SortBase      = "Basic.SortBaseContainers";
        public const string SweepLoot     = "Basic.SweepNearbyLoot";
        public const string DocAssault    = "Combat.DoctrineAssault";
        public const string DocBodyguard  = "Combat.DoctrineBodyguard";
        public const string DocSniper     = "Combat.DoctrineSniper";
        public const string DocStealth    = "Combat.DoctrineStealth";
        public const string OpenHub       = "OneTime.OpenSmartHub";
        public const string EmergencyAid  = "OneTime.EmergencyAid";
        public const string ShareRation   = "OneTime.ShareRationWithSquad";
        public const string UnloadVehicle = "OneTime.UnloadVehicleToBase";
        public const string BattleCry     = "OneTime.SquadBattleCry";
        public const string HoldHere      = "Basic.HoldPositionHere";
        public const string FallBack      = "Basic.FallBackToLeader";
        public const string CoverSector   = "Basic.CoverAimSector";
        public const string ResumeFollow  = "Basic.ResumeFollowFormation";
        public const string CampGarrison  = "Basic.ToggleCampGarrison";
        public const string SafeDismiss   = "OneTime.SafeDismissWithGear";
        public const string MoveToCursor  = "Basic.MoveToCursorPoint";
        public const string SafeGrenade   = "OneTime.ThrowSafeGrenade";
        public const string HealSmoke     = "OneTime.ThrowHealingSmoke";

        public static readonly string[] AllCustomCommands = new[]
        {
            SortBase,
            SweepLoot,
            HoldHere,
            FallBack,
            CoverSector,
            ResumeFollow,
            CampGarrison,
            MoveToCursor,
            DocAssault,
            DocBodyguard,
            DocSniper,
            DocStealth,
            OpenHub,
            EmergencyAid,
            ShareRation,
            UnloadVehicle,
            BattleCry,
            SafeGrenade,
            HealSmoke,
            SafeDismiss
        };

        public static bool TryGetDisplayName(string cmd, out string label)
        {
            return TryGetDisplayName(cmd, CompanionConfigStore.EffectiveLanguage, out label);
        }

        public static bool TryGetDisplayName(string cmd, ModLanguage lang, out string label)
        {
            if (cmd != null && cmd.StartsWith("NPCCommand:", StringComparison.Ordinal))
                cmd = cmd.Substring("NPCCommand:".Length);
            // BuildPanelUI asks for a bare node.name; callers may also pass a full path.
            switch (cmd)
            {
                case "SortBaseContainers":
                case SortBase:
                    label = CompanionConfigStore.L(lang, "Сортировка базы", "Sort Base", "基地整理");
                    return true;
                case "SweepNearbyLoot":
                case SweepLoot:
                    label = CompanionConfigStore.L(lang, "Сбор трофеев", "Collect Loot", "搜刮战利品");
                    return true;
                case "DoctrineAssault":
                case DocAssault:
                    label = CompanionConfigStore.L(lang, "Штурм", "Assault", "突击");
                    return true;
                case "DoctrineBodyguard":
                case DocBodyguard:
                    label = CompanionConfigStore.L(lang, "Телохранитель", "Bodyguard", "护卫");
                    return true;
                case "DoctrineSniper":
                case DocSniper:
                    label = CompanionConfigStore.L(lang, "Снайпер", "Sniper", "狙击");
                    return true;
                case "DoctrineStealth":
                case DocStealth:
                    label = CompanionConfigStore.L(lang, "Тихий режим", "Stealth", "潜行");
                    return true;
                case "OpenSmartHub":
                case OpenHub:
                    label = CompanionConfigStore.L(lang, "Панель", "Squad Panel", "队友面板") + SquadHotkeys.Hint(Shortcut.Hub);
                    return true;
                case "EmergencyAid":
                case EmergencyAid:
                    label = CompanionConfigStore.L(lang, "Помощь и патроны", "Aid & Ammo", "急救与弹药");
                    return true;
                case "ShareRationWithSquad":
                case ShareRation:
                    label = CompanionConfigStore.L(lang, "Поделиться пайком", "Share Ration", "分享口粮");
                    return true;
                case "UnloadVehicleToBase":
                case UnloadVehicle:
                    label = CompanionConfigStore.L(lang, "Разгрузить машину", "Unload Vehicle", "卸载车辆");
                    return true;
                case "SquadBattleCry":
                case BattleCry:
                    label = CompanionConfigStore.L(lang, "Боевой клич", "Battle Cry", "战吼") + SquadHotkeys.Hint(Shortcut.Rally);
                    return true;
                case "HoldPositionHere":
                case HoldHere:
                    label = CompanionConfigStore.L(lang, "Держать позицию", "Hold Position", "坚守位置");
                    return true;
                case "FallBackToLeader":
                case FallBack:
                    label = CompanionConfigStore.L(lang, "Отступить сюда", "Fall Back Here", "撤回到此");
                    return true;
                case "CoverAimSector":
                case CoverSector:
                    label = CompanionConfigStore.L(lang, "Прикрыть сектор", "Cover Direction", "掩护方向");
                    return true;
                case "ResumeFollowFormation":
                case ResumeFollow:
                    label = CompanionConfigStore.L(lang, "Следовать в строю", "Follow Formation", "跟随编队");
                    return true;
                case "ToggleCampGarrison":
                case CampGarrison:
                    label = CompanionConfigStore.L(lang, "Гарнизон лагеря", "Camp Garrison", "营地驻守");
                    return true;
                case "SafeDismissWithGear":
                case SafeDismiss:
                    label = CompanionConfigStore.L(lang, "Сдать вещи и уйти", "Hand Over & Dismiss", "交出装备离队");
                    return true;
                case "MoveToCursorPoint":
                case MoveToCursor:
                    label = CompanionConfigStore.L(lang, "К точке", "Move Here", "前往此处") + SquadHotkeys.Hint(Shortcut.Move);
                    return true;
                case "ThrowSafeGrenade":
                case SafeGrenade:
                    label = CompanionConfigStore.L(lang, "Граната (без FF)", "Safe Grenade", "安全投雷");
                    return true;
                case "ThrowHealingSmoke":
                case HealSmoke:
                    label = CompanionConfigStore.L(lang, "Лечебный дым", "Heal Smoke", "治疗烟雾") + SquadHotkeys.Hint(Shortcut.Smoke);
                    return true;
                default:
                    label = null;
                    return false;
            }
        }

        public static bool ExecuteCustomCommand(GOAPNPCData npcData, string commandStr)
        {
            if (string.IsNullOrEmpty(commandStr) || !TryGetDisplayName(commandStr, out _)) return false;

            GOAPAgent agent = npcData?.agentCache;
            if (agent == null && npcData != null && GOAPNPCManager.instance?.activeNPCs != null)
            {
                GOAPNPCManager.instance.activeNPCs.TryGetValue(npcData.npcGUID, out agent);
            }

            var st = npcData != null
                ? CompanionConfigStore.GetOrCreateCompanion(npcData.npcGUID, CompanionConfigStore.GetCharacterDisplayName(npcData.characterData))
                : null;

            if (commandStr.EndsWith("SortBaseContainers", StringComparison.OrdinalIgnoreCase))
            {
                BaseSortingSystem.CommandSortBase(agent, null, instant: false);
                return true;
            }

            if (commandStr.EndsWith("SweepNearbyLoot", StringComparison.OrdinalIgnoreCase))
            {
                AutoLootSystem.CommandSweepNearbyLoot(agent, CompanionConfigStore.LootSweepRadius);
                return true;
            }

            if (commandStr.EndsWith("DoctrineAssault", StringComparison.OrdinalIgnoreCase) && st != null)
            {
                st.Doctrine = TacticalDoctrine.Assault;
                SmartCombatAI.ApplyDoctrineToNpcData(agent, st);
                MultiplayerSyncSystem.SyncCompanionStateChange(st);
                CompanionConfigStore.Save();
                if (agent != null)
                    SmartChatterSystem.SpeakCustom(agent, CompanionConfigStore.L(
                        "Перехожу в режим штурма! Подавляю врагов огнём!",
                        "Assault doctrine active! Engaging all targets!",
                        "切换至突击模式！火力全开压制目标！"), 5f, true);
                return true;
            }

            if (commandStr.EndsWith("DoctrineBodyguard", StringComparison.OrdinalIgnoreCase) && st != null)
            {
                st.Doctrine = TacticalDoctrine.Bodyguard;
                SmartCombatAI.ApplyDoctrineToNpcData(agent, st);
                MultiplayerSyncSystem.SyncCompanionStateChange(st);
                CompanionConfigStore.Save();
                if (agent != null)
                    SmartChatterSystem.SpeakCustom(agent, CompanionConfigStore.L(
                        "Держусь рядом и охраняю твою спину, командир!",
                        "Bodyguard mode active! Staying close to protect you!",
                        "切换至护卫模式！紧跟队长，保护你的后背！"), 5f, true);
                return true;
            }

            if (commandStr.EndsWith("DoctrineSniper", StringComparison.OrdinalIgnoreCase) && st != null)
            {
                st.Doctrine = TacticalDoctrine.SniperKite;
                SmartCombatAI.ApplyDoctrineToNpcData(agent, st);
                MultiplayerSyncSystem.SyncCompanionStateChange(st);
                CompanionConfigStore.Save();
                if (agent != null)
                    SmartChatterSystem.SpeakCustom(agent, CompanionConfigStore.L(
                        "Держу дистанцию и отстреливаю врагов на отходе!",
                        "Sniper kiting mode active! Keeping firing distance!",
                        "切换至狙击风筝模式！保持距离边退边打！"), 5f, true);
                return true;
            }

            if (commandStr.EndsWith("DoctrineStealth", StringComparison.OrdinalIgnoreCase) && st != null)
            {
                st.Doctrine = TacticalDoctrine.StealthMelee;
                SmartCombatAI.ApplyDoctrineToNpcData(agent, st);
                MultiplayerSyncSystem.SyncCompanionStateChange(st);
                CompanionConfigStore.Save();
                if (agent != null)
                    SmartChatterSystem.SpeakCustom(agent, CompanionConfigStore.L(
                        "Убираю огнестрел — работаю тихо клинком!",
                        "Going silent — melee weapons only!",
                        "收起枪械——切换潜行近战模式！"), 5f, true);
                return true;
            }

            if (commandStr.EndsWith("OpenSmartHub", StringComparison.OrdinalIgnoreCase))
            {
                SmartCompanionsUI.ShowMainWindow = true;
                return true;
            }

            if (commandStr.EndsWith("EmergencyAid", StringComparison.OrdinalIgnoreCase))
            {
                if (MultiplayerSyncSystem.IsMultiplayerOnline && !MultiplayerSyncSystem.CanLocalPlayerCommand(npcData))
                    return true;
                if (!Il2CppSafe.IsAliveUnity(agent) || !Il2CppSafe.IsAliveUnity(agent.humanCharacter) || agent.humanCharacter.deadFlag)
                    return true;
                if (st != null && Time.unscaledTime - st.LastFieldMedicTime < 15f)
                    return true;

                var player = GameController.instance?.playerCharacter;
                if (!Il2CppSafe.IsAliveUnity(player) || player.deadFlag)
                    return true;

                int agentZ = Il2CppSafe.IsAlive(agent.npcData) ? agent.npcData.zLevel : (Il2CppSafe.IsAlive(npcData) ? npcData.zLevel : 0);
                int playerZ = Il2CppSafe.IsAlive(player.characterData) ? player.characterData.zLevel : agentZ;
                if (agentZ != playerZ)
                {
                    if (st != null)
                        ExpeditionSystems.TryStepMultiFloorTransition(agent, st, (sbyte)playerZ);
                    BaseSortingSystem.SetBanner(CompanionConfigStore.L(
                        "Напарник на другом этаже — идёт к вам для оказания помощи!",
                        "Companion is on another floor — moving to render field aid!",
                        "队友位于不同楼层——正在赶来为您急救！"), 3.5f);
                    return true;
                }

                float dist = Vector2.Distance(agent.humanCharacter.transform.position, player.transform.position);
                if (dist > 12f)
                {
                    try { CorridorNavigationHelper.SmartMoveTo(agent, player.transform.position, 1.8f, true); } catch { }
                    if (st != null)
                    {
                        st.CurrentTaskText = CompanionConfigStore.L(
                            "Идёт оказать полевую помощь лидеру...",
                            "Moving to render field aid to leader...",
                            "正前往为队长实施战地急救...");
                    }
                    BaseSortingSystem.SetBanner(CompanionConfigStore.L(
                        $"Напарник слишком далеко ({dist:F0} м) — уже спешит к вам!",
                        $"Companion is {dist:F0}m away — running over to render field aid!",
                        $"队友距离过远（{dist:F0} 米）——正在跑来为您急救！"), 3.5f);
                    return true;
                }

                if (Il2CppSafe.IsAlive(player.characterData?.characterStatusData))
                {
                    var status = player.characterData.characterStatusData;
                    if (status.maxhp > 0.01f && status.hp < status.maxhp)
                    {
                        status.hp = Mathf.Min(status.maxhp, status.hp + Mathf.Max(25f, status.maxhp * 0.30f));
                        player.hp = status.hp;
                        if (st != null) st.LastFieldMedicTime = Time.unscaledTime;
                        SmartChatterSystem.Speak(agent, ChatterTopic.FieldMedicAid, minCooldown: 0.5f, bubbleDuration: 5.5f, force: true);
                    }
                }
                return true;
            }

            if (commandStr.EndsWith("ShareRationWithSquad", StringComparison.OrdinalIgnoreCase))
            {
                SmartChatterSystem.CommandShareRationWithSquad(agent, fromAutoShare: false);
                return true;
            }

            if (commandStr.EndsWith("UnloadVehicleToBase", StringComparison.OrdinalIgnoreCase))
            {
                BaseChoreSystem.CommandUnloadVehiclesToBase(agent, silentIfEmpty: false);
                return true;
            }

            if (commandStr.EndsWith("SquadBattleCry", StringComparison.OrdinalIgnoreCase))
            {
                SmartCombatAI.CommandSquadBattleCry(agent);
                return true;
            }

            if (commandStr.EndsWith("HoldPositionHere", StringComparison.OrdinalIgnoreCase))
            {
                TacticalSquadSystem.IssueOrder(agent, TacticalOrderKind.HoldPosition);
                return true;
            }

            if (commandStr.EndsWith("FallBackToLeader", StringComparison.OrdinalIgnoreCase))
            {
                TacticalSquadSystem.IssueOrder(agent, TacticalOrderKind.FallBackHere);
                return true;
            }

            if (commandStr.EndsWith("CoverAimSector", StringComparison.OrdinalIgnoreCase))
            {
                TacticalSquadSystem.IssueOrder(agent, TacticalOrderKind.CoverDirection);
                return true;
            }

            if (commandStr.EndsWith("ResumeFollowFormation", StringComparison.OrdinalIgnoreCase))
            {
                TacticalSquadSystem.IssueOrder(agent, TacticalOrderKind.Follow);
                return true;
            }

            if (commandStr.EndsWith("ToggleCampGarrison", StringComparison.OrdinalIgnoreCase))
            {
                if (st != null) CampGarrisonSystem.ToggleCampGarrison(agent, st);
                return true;
            }

            if (commandStr.EndsWith("SafeDismissWithGear", StringComparison.OrdinalIgnoreCase))
            {
                if (st != null) CampGarrisonSystem.StartSafeDismiss(agent, st, handOverGear: true);
                return true;
            }

            if (commandStr.EndsWith("MoveToCursorPoint", StringComparison.OrdinalIgnoreCase))
            {
                FieldTacticsSystem.IssueMoveToCursorOrder(agent);
                return true;
            }

            if (commandStr.EndsWith("ThrowSafeGrenade", StringComparison.OrdinalIgnoreCase))
            {
                FieldTacticsSystem.CommandSafeOffensiveGrenade(agent);
                return true;
            }

            if (commandStr.EndsWith("ThrowHealingSmoke", StringComparison.OrdinalIgnoreCase))
            {
                FieldTacticsSystem.CommandTacticalHealingSmoke(agent);
                return true;
            }

            return false;
        }
    }

    [HarmonyPatch]
    public static class HarmonyPatches
    {
        // 1. Player starts eating/drinking/using food
        [HarmonyPatch(typeof(CharacterActionManager), nameof(CharacterActionManager.UseFoodAction))]
        [HarmonyPostfix]
        public static void UseFoodAction_Postfix(HumanCharacterController character, ItemData foodItemData)
        {
            try
            {
                SmartChatterSystem.OnPlayerEatOrUseFood(character, foodItemData);
            }
            catch { }
        }

        // 2. Player finishes eating/applying food nutrition (covers instant food use as well)
        [HarmonyPatch(typeof(CharacterActionManager), nameof(CharacterActionManager.ApplyFoodNutrition))]
        [HarmonyPostfix]
        public static void ApplyFoodNutrition_Postfix(HumanCharacterController character, ItemData foodItemData)
        {
            try
            {
                SmartChatterSystem.OnPlayerEatOrUseFood(character, foodItemData);
            }
            catch { }
        }

        // 3. Player reloads magazine
        [HarmonyPatch(typeof(CharacterActionManager), nameof(CharacterActionManager.ReloadMagazineAction))]
        [HarmonyPostfix]
        public static void ReloadMagazineAction_Postfix(HumanCharacterController character)
        {
            try
            {
                SmartChatterSystem.OnPlayerSpecialAction(character, ChatterTopic.PlayerReloadAmmo);
            }
            catch { }
        }

        // 4. Player repairs item or vehicle
        [HarmonyPatch(typeof(CharacterActionManager), nameof(CharacterActionManager.ItemRepairAction))]
        [HarmonyPostfix]
        public static void ItemRepairAction_Postfix(HumanCharacterController character)
        {
            try
            {
                SmartChatterSystem.OnPlayerSpecialAction(character, ChatterTopic.PlayerRepairOrCraft);
            }
            catch { }
        }

        [HarmonyPatch(typeof(CharacterActionManager), nameof(CharacterActionManager.VehicleRepairAction))]
        [HarmonyPostfix]
        public static void VehicleRepairAction_Postfix(HumanCharacterController character)
        {
            try
            {
                SmartChatterSystem.OnPlayerSpecialAction(character, ChatterTopic.PlayerRepairOrCraft);
            }
            catch { }
        }

        // 5. Player cooks on BBQ / Fireplace
        [HarmonyPatch(typeof(CharacterActionManager), nameof(CharacterActionManager.BarbecueAction))]
        [HarmonyPostfix]
        public static void BarbecueAction_Postfix(HumanCharacterController character)
        {
            try
            {
                SmartChatterSystem.OnPlayerSpecialAction(character, ChatterTopic.PlayerCookingBBQ);
            }
            catch { }
        }

        // 6. Player picks lock or breaks door
        [HarmonyPatch(typeof(CharacterActionManager), nameof(CharacterActionManager.PickLockAction))]
        [HarmonyPostfix]
        public static void PickLockAction_Postfix(HumanCharacterController character)
        {
            try
            {
                SmartChatterSystem.OnPlayerSpecialAction(character, ChatterTopic.PlayerLockpickBreakDoor);
            }
            catch { }
        }

        [HarmonyPatch(typeof(CharacterActionManager), nameof(CharacterActionManager.BreakDoorAction))]
        [HarmonyPostfix]
        public static void BreakDoorAction_Postfix(HumanCharacterController character)
        {
            try
            {
                SmartChatterSystem.OnPlayerSpecialAction(character, ChatterTopic.PlayerLockpickBreakDoor);
            }
            catch { }
        }

        // 7. Smart Combat AI threat scoring
        [HarmonyPatch(typeof(GOAPAgent), nameof(GOAPAgent.GetThreatLevelByCharacter))]
        [HarmonyPostfix]
        public static void GetThreatLevelByCharacter_Postfix(GOAPAgent __instance, BasicCharacterController character, ref float __result)
        {
            try
            {
                SmartCombatAI.AdjustThreatScore(__instance, character, ref __result);
            }
            catch { }
        }

        // 8. Enemy death tracking for companion kill callouts
        [HarmonyPatch(typeof(BasicCharacterController), nameof(BasicCharacterController.CharacterDead))]
        [HarmonyPostfix]
        public static void CharacterDead_Postfix(BasicCharacterController __instance)
        {
            try
            {
                SmartCombatAI.OnCharacterKilled(__instance);
            }
            catch { }
        }

        // 9. Inject custom commands into GOAPNPCData.GetAllAvailableCommands
        [HarmonyPatch(typeof(GOAPNPCData), nameof(GOAPNPCData.GetAllAvailableCommands))]
        [HarmonyPostfix]
        public static void GetAllAvailableCommands_Postfix(Il2CppSystem.Collections.Generic.List<string> __result)
        {
            try
            {
                if (__result == null) return;
                // Remove only our old envelope-form paths if a cached list still has them.
                for (int i = __result.Count - 1; i >= 0; i--)
                {
                    string old = __result[i];
                    if (old != null && old.StartsWith("NPCCommand:", StringComparison.Ordinal) &&
                        CustomNpcCommands.TryGetDisplayName(old, out _)) __result.RemoveAt(i);
                }
                foreach (var cmd in CustomNpcCommands.AllCustomCommands)
                {
                    if (!__result.Contains(cmd))
                        __result.Add(cmd);
                }
            }
            catch { }
        }

        // 10. Localize custom commands in NPCCommandMenu
        [HarmonyPatch(typeof(NPCCommandManager), nameof(NPCCommandManager.GetCommandDisplayName))]
        [HarmonyPrefix]
        public static bool GetCommandDisplayName_Prefix(string commandStr, ref string __result)
        {
            try
            {
                if (CustomNpcCommands.TryGetDisplayName(commandStr, out var label))
                {
                    __result = label;
                    return false;
                }
            }
            catch { }
            return true;
        }

        // 11. Handle custom commands when clicked in NPCCommandMenu & track QuitTeam / JoinPlayerTeam
        [HarmonyPatch(typeof(GOAPNPCData), nameof(GOAPNPCData.ExecuteNPCCommand))]
        [HarmonyPrefix]
        public static bool ExecuteNPCCommand_Prefix(GOAPNPCData __instance, string commandStr)
        {
            try
            {
                if (!string.IsNullOrEmpty(commandStr) && Il2CppSafe.IsAlive(__instance))
                {
                    EventLogRecorder.Log("NPC_CMD", $"{EventLogRecorder.GetNpcAlias(__instance.npcGUID)} cmd={commandStr}");
                }
                // NOTE: Do NOT call OnCompanionDismissed here in Prefix! Clearing leaderCharacterGUID before native
                // ExecuteNPCCommand("OneTime.QuitTeam") runs prevents native QuitTeam from removing the NPC card in TeamNPCPanel!
                if (CustomNpcCommands.ExecuteCustomCommand(__instance, commandStr))
                {
                    if (!string.IsNullOrEmpty(commandStr) && !commandStr.EndsWith("SafeDismissWithGear", StringComparison.OrdinalIgnoreCase))
                        ReleaseFeverFreezeForNpcData(__instance);
                    return false;
                }
            }
            catch { }
            return true;
        }

        [HarmonyPatch(typeof(GOAPNPCData), nameof(GOAPNPCData.ExecuteNPCCommand))]
        [HarmonyPostfix]
        public static void ExecuteNPCCommand_Postfix(GOAPNPCData __instance, string commandStr)
        {
            try
            {
                if (string.IsNullOrEmpty(commandStr) || !Il2CppSafe.IsAlive(__instance)) return;
                if (commandStr.EndsWith("QuitTeam", StringComparison.OrdinalIgnoreCase))
                {
                    MultiplayerSyncSystem.OnCompanionDismissed(__instance);
                }
                else if (commandStr.EndsWith("JoinPlayerTeam", StringComparison.OrdinalIgnoreCase))
                {
                    MultiplayerSyncSystem.OnCompanionRecruited(GameController.instance?.playerCharacter?.characterData, __instance);
                }
                else
                {
                    ReleaseFeverFreezeForNpcData(__instance);
                }
            }
            catch { }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void ReleaseFeverFreezeForNpcData(GOAPNPCData npcData)
        {
            if (!Il2CppSafe.IsAlive(npcData)) return;
            GOAPAgent agent = npcData.agentCache;
            if (!Il2CppSafe.IsAliveUnity(agent) && GOAPNPCManager.instance?.activeNPCs != null && !string.IsNullOrEmpty(npcData.npcGUID))
                GOAPNPCManager.instance.activeNPCs.TryGetValue(npcData.npcGUID, out agent);
            if (Il2CppSafe.IsAliveUnity(agent))
                CompanionSurvivalSystem.ReleaseCompanionFromFeverFreeze(agent, 25f);
        }

        // 12. Prevent GOAPGoal_WarningHumanEnemy (priority 100) from blocking companions from shooting hostile human NPCs
        [HarmonyPatch(typeof(GOAPGoal_WarningHumanEnemy), nameof(GOAPGoal_WarningHumanEnemy.IsValid))]
        [HarmonyPostfix]
        public static void WarningHumanEnemy_IsValid_Postfix(GOAPAgent agent, ref bool __result)
        {
            try
            {
                if (__result && Il2CppSafe.IsAliveUnity(agent) && agent.IsPlayerTeammate())
                {
                    __result = false;
                }
            }
            catch { }
        }

        // 13. Ensure hostile human NPCs have valid MonsterAttr ID & non-colliding camp before SetThreatData,
        // and guard against duplicate dictionary key insertion in GOAPAgent.threats.
        [HarmonyPatch(typeof(GOAPAgent), nameof(GOAPAgent.SetThreatData))]
        [HarmonyPrefix]
        public static bool SetThreatData_Prefix(GOAPAgent __instance, BasicCharacterController character, ref GOAPAgent.ThreatData __result)
        {
            try
            {
                if (!Il2CppSafe.IsAliveUnity(character)) return true;
                var human = character.TryCast<HumanCharacterController>();
                if (Il2CppSafe.IsAliveUnity(human) && !human.isPlayer &&
                    !ZedZone.Net.NetSessionConfig.IsNetworkPlayer(human) &&
                    Il2CppSafe.IsAlive(human.characterData))
                {
                    bool hostileHuman = SmartCombatAI.IsHostileHumanTarget(__instance, human);
                    MultiplayerSyncSystem.NormalizeHumanCharacterData(human.characterData, isLooterHint: hostileHuman);
                }
                if (Il2CppSafe.IsAliveUnity(__instance) && __instance.threatDataDic != null &&
                    __instance.threatDataDic.TryGetValue(character, out var existing) && Il2CppSafe.IsAlive(existing))
                {
                    existing.position = character.transform.position;
                    if (Il2CppSafe.IsAlive(character.characterData))
                        existing.zLevel = character.characterData.zLevel;
                    existing.memoryExpirationTimeFlag = Time.time + 15f;
                    __result = existing;
                    return false;
                }
            }
            catch { }
            return true;
        }

        [HarmonyPatch(typeof(GOAPAgent), nameof(GOAPAgent.SetThreatData))]
        [HarmonyPostfix]
        public static void SetThreatData_Postfix(GOAPAgent __instance, BasicCharacterController character, ref GOAPAgent.ThreatData __result)
        {
            try
            {
                if (!Il2CppSafe.IsAlive(__result) || !Il2CppSafe.IsAliveUnity(character) || !Il2CppSafe.IsAliveUnity(__instance)) return;
                if (!__instance.IsPlayerTeammate()) return;
                var targetHuman = character.TryCast<HumanCharacterController>();
                if (Il2CppSafe.IsAliveUnity(targetHuman) && SmartCombatAI.IsHostileHumanTarget(__instance, targetHuman))
                {
                    if (__result.threatLevel < 35f) __result.threatLevel = 35f;
                    if (__result.threatAffectRange < 30f) __result.threatAffectRange = 30f;
                }
            }
            catch { }
        }

        [HarmonyPatch(typeof(GOAPAgent_Survivor), nameof(GOAPAgent_Survivor.SetThreatData))]
        [HarmonyPostfix]
        public static void Survivor_SetThreatData_Postfix(GOAPAgent_Survivor __instance, BasicCharacterController character, ref GOAPAgent.ThreatData __result)
        {
            try
            {
                if (!Il2CppSafe.IsAlive(__result) || !Il2CppSafe.IsAliveUnity(character) || !Il2CppSafe.IsAliveUnity(__instance)) return;
                if (!__instance.IsPlayerTeammate()) return;
                var targetHuman = character.TryCast<HumanCharacterController>();
                if (Il2CppSafe.IsAliveUnity(targetHuman) && SmartCombatAI.IsHostileHumanTarget(__instance, targetHuman))
                {
                    if (__result.threatLevel < 35f) __result.threatLevel = 35f;
                    if (__result.threatAffectRange < 30f) __result.threatAffectRange = 30f;
                }
            }
            catch { }
        }

        // 14. Track human-vs-player/companion combat hits so companions immediately engage hostile humans
        [HarmonyPatch(typeof(HumanCharacterController), nameof(HumanCharacterController.OnHitByCharacter))]
        [HarmonyPostfix]
        public static void OnHitByCharacter_Postfix(HumanCharacterController __instance, BasicCharacterController offenseCharacter)
        {
            try
            {
                if (!Il2CppSafe.IsAliveUnity(__instance) || !Il2CppSafe.IsAliveUnity(offenseCharacter)) return;
                bool victimIsPlayerOrAlly = __instance.isPlayer ||
                    ZedZone.Net.NetSessionConfig.IsNetworkPlayer(__instance) ||
                    (__instance.GetCachedGOAPAgent() != null && __instance.GetCachedGOAPAgent().IsPlayerTeammate());
                bool attackerIsPlayerOrAlly = offenseCharacter.isPlayer ||
                    ZedZone.Net.NetSessionConfig.IsNetworkPlayer(offenseCharacter) ||
                    (offenseCharacter.GetCachedGOAPAgent() != null && offenseCharacter.GetCachedGOAPAgent().IsPlayerTeammate());

                BasicCharacterController hostileActor = null;
                if (victimIsPlayerOrAlly && !attackerIsPlayerOrAlly)
                    hostileActor = offenseCharacter;
                else if (attackerIsPlayerOrAlly && !victimIsPlayerOrAlly)
                    hostileActor = __instance;

                if (Il2CppSafe.IsAliveUnity(hostileActor))
                {
                    SmartCombatAI.RecordProvokedHuman(hostileActor);
                    foreach (var mate in SmartChatterSystem.GetActiveTeammateAgents())
                    {
                        if (Il2CppSafe.IsAliveUnity(mate))
                        {
                            try
                            {
                                if (mate.threatDataDic == null || !mate.threatDataDic.ContainsKey(hostileActor))
                                    mate.SetThreatData(hostileActor);
                            }
                            catch { }
                        }
                    }
                }
            }
            catch { }
        }

        // Human NPCs can be serialized, replicated, and initialized by Unity before the periodic MP scan runs.
        // Normalize before the native Human.Init -> LoadEquipments path so client/host NPCs don't start with
        // characterAttrId 0 (or another missing MonsterAttr) and fail during their very first initialization.
        [HarmonyPatch(typeof(HumanCharacterController), "Init")]
        [HarmonyPrefix]
        public static void HumanCharacterController_Init_Prefix(HumanCharacterController __instance)
        {
            try
            {
                if (!Il2CppSafe.IsAliveUnity(__instance) || !Il2CppSafe.IsAlive(__instance.characterData))
                    return;

                if (__instance.isPlayer)
                {
                    MultiplayerSyncSystem.SelfHealPlayerCharacterData(__instance.characterData);
                    return;
                }

                if (ZedZone.Net.NetSessionConfig.IsNetworkPlayer(__instance))
                    return;

                // Never mutate MainMenu / CharacterSelectOverlay / Save-card portrait preview mannequins!
                // Real world NPCs only initialize inside an active InGameController session, and on SP/Host
                // every genuine world NPC has a GOAPAgent (unlike CharacterData.GetHumanCharacterPortrait dummies).
                if (!Il2CppSafe.IsAliveUnity(InGameController.instance))
                    return;

                var agent = __instance.GetCachedGOAPAgent();
                if (!MultiplayerSyncSystem.IsMultiplayerClient && !Il2CppSafe.IsAliveUnity(agent))
                    return;

                var data = __instance.characterData;
                int previousAttrId = data.characterAttrId;
                int previousCamp = data.camp;

                bool isLooter = Il2CppSafe.IsAliveUnity(agent) &&
                    (agent.TryCast<GOAPAgent_Looter>() != null ||
                     (Il2CppSafe.IsAlive(agent.npcData) && agent.npcData.isBandit));

                MultiplayerSyncSystem.NormalizeHumanCharacterData(data, isLooter);
                if (previousAttrId != data.characterAttrId || previousCamp != data.camp)
                {
                    SmartCompanionsPlugin.LogInfo(
                        $"[MP NPC] Normalized before Human.Init: {data.characterName ?? "NPC"}, " +
                        $"attr {previousAttrId}->{data.characterAttrId}, camp {previousCamp}->{data.camp}.");
                }
            }
            catch (Exception e)
            {
                try { SmartCompanionsPlugin.LogWarning("[MP NPC] Pre-Init normalization failed: " + e.Message); } catch { }
            }
        }

        // 15. Multiplayer NPC replication: ensure CharacterData always has valid characterAttrId (201/202) before Serialize & after Deserialize
        [HarmonyPatch(typeof(ZedZone.Net.NetMonsterSync), "SerializeCharacterData")]
        [HarmonyPrefix]
        public static void NetMonsterSync_SerializeCharacterData_Prefix(CharacterData data)
        {
            try
            {
                if (!Il2CppSafe.IsAliveUnity(InGameController.instance)) return;
                MultiplayerSyncSystem.NormalizeHumanCharacterData(data);
            }
            catch { }
        }

        [HarmonyPatch(typeof(ZedZone.Net.NetMonsterSync), "DeserializeCharacterData")]
        [HarmonyPostfix]
        public static void NetMonsterSync_DeserializeCharacterData_Postfix(ref CharacterData __result)
        {
            try
            {
                if (!Il2CppSafe.IsAliveUnity(InGameController.instance)) return;
                MultiplayerSyncSystem.NormalizeHumanCharacterData(__result);
            }
            catch { }
        }

        [HarmonyPatch(typeof(ZedZone.Net.NetMonsterSync), "SpawnPuppet")]
        [HarmonyPostfix]
        public static void NetMonsterSync_SpawnPuppet_Postfix(ZedZone.Net.NetMonsterSync __instance, ZedZone.Net.MsgMonsterSpawn msg)
        {
            try
            {
                if (!Il2CppSafe.IsAliveUnity(__instance) || !Il2CppSafe.IsAlive(msg) || __instance.m_puppets == null) return;
                if (__instance.m_puppets.TryGetValue(msg.netId, out var puppet) &&
                    Il2CppSafe.IsAlive(puppet) && Il2CppSafe.IsAliveUnity(puppet.controller))
                {
                    sbyte localZ = Il2CppSafe.IsAliveUnity(MapController.instance) ? MapController.instance.currentZLevel : (sbyte)0;
                    MultiplayerSyncSystem.EnsureClientPuppetVisibleAndBound(puppet.controller, localZ);
                }
            }
            catch { }
        }

        // 16. Multiplayer Companion Ownership & Remote Player Leader Resolution
        private static bool IsInGameSessionActive()
        {
            try
            {
                return ReadInGameControllerAliveForTeamPatches();
            }
            catch
            {
                return false;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool ReadInGameControllerAliveForTeamPatches()
        {
            var igc = InGameController.instance;
            return Il2CppSafe.IsAliveUnity(igc) && !igc.isReturningToMainMenu;
        }

        [HarmonyPatch(typeof(GOAPAgent), "UpdateLeaderState")]
        [HarmonyPostfix]
        public static void GOAPAgent_UpdateLeaderState_Postfix(GOAPAgent __instance)
        {
            try
            {
                if (!IsInGameSessionActive()) return;
                MultiplayerSyncSystem.SyncCompanionOwnerAndLeader(__instance);
            }
            catch { }
        }

        [HarmonyPatch(typeof(GOAPAgent), nameof(GOAPAgent.IsPlayerTeammate))]
        [HarmonyPostfix]
        public static void GOAPAgent_IsPlayerTeammate_Postfix(GOAPAgent __instance, ref bool __result)
        {
            try
            {
                if (!__result && Il2CppSafe.IsAliveUnity(__instance) && PetOwnership.CanManageAsCompanion(__instance.npcData, __instance))
                {
                    if (CompanionConfigStore.CompanionStates.TryGetValue(__instance.npcData.npcGUID ?? "", out var st) &&
                        st != null && st.IsDismissedOrNotInTeam)
                    {
                        return;
                    }
                    if (!__instance.npcData.isBandit &&
                        !string.IsNullOrEmpty(__instance.npcData.leaderCharacterGUID) &&
                        MultiplayerSyncSystem.IsAnyAlliedPlayerCharacterId(__instance.npcData.leaderCharacterGUID))
                    {
                        __result = true;
                    }
                }
            }
            catch { }
        }

        [HarmonyPatch(typeof(CharacterData), nameof(CharacterData.RemoveTeamNPC))]
        [HarmonyPostfix]
        public static void CharacterData_RemoveTeamNPC_Postfix(GOAPNPCData npcData, bool __result)
        {
            try
            {
                if (!__result || !IsInGameSessionActive()) return;
                MultiplayerSyncSystem.OnCompanionDismissed(npcData);
            }
            catch { }
        }

        [HarmonyPatch(typeof(CharacterData), nameof(CharacterData.AddTeamNPC))]
        [HarmonyPrefix]
        public static void CharacterData_AddTeamNPC_Prefix()
        {
            try
            {
                if (!IsInGameSessionActive()) return;
                CompanionConfigStore.ApplyMaxTeamSizeIfConfigured();
            }
            catch { }
        }

        [HarmonyPatch(typeof(CharacterData), nameof(CharacterData.AddTeamNPC))]
        [HarmonyPostfix]
        public static void CharacterData_AddTeamNPC_Postfix(CharacterData __instance, GOAPNPCData npcData, bool __result)
        {
            try
            {
                if (!IsInGameSessionActive()) return;
                if (__result)
                    MultiplayerSyncSystem.OnCompanionRecruited(__instance, npcData);
            }
            catch { }
        }

        [HarmonyPatch(typeof(GOAPAgent), nameof(GOAPAgent.SetLeader), new Type[] { typeof(HumanCharacterController) })]
        [HarmonyPostfix]
        public static void GOAPAgent_SetLeader_Postfix(GOAPAgent __instance, HumanCharacterController m_leaderCharacter)
        {
            try
            {
                if (!IsInGameSessionActive()) return;
                if (!Il2CppSafe.IsAliveUnity(m_leaderCharacter) &&
                    Il2CppSafe.IsAliveUnity(__instance) && Il2CppSafe.IsAlive(__instance.npcData) &&
                    string.IsNullOrEmpty(__instance.npcData.leaderCharacterGUID))
                {
                    MultiplayerSyncSystem.OnCompanionDismissed(__instance.npcData);
                }
            }
            catch { }
        }

        // 17. Intercept internal SmartCompanions MP sync packets on NetChatSync before Append
        [HarmonyPatch(typeof(ZedZone.Net.NetChatSync), "OnHostReceive")]
        [HarmonyPrefix]
        public static bool NetChatSync_OnHostReceive_Prefix(ZedZone.Net.MsgChat msg, LiteNetLib.NetPeer peer)
        {
            try
            {
                if (MultiplayerSyncSystem.TryHandleIncomingChatPacket(msg, peer, receivedOnHost: true))
                    return false;
            }
            catch { }
            return true;
        }

        [HarmonyPatch(typeof(ZedZone.Net.NetChatSync), "OnClientReceive")]
        [HarmonyPrefix]
        public static bool NetChatSync_OnClientReceive_Prefix(ZedZone.Net.MsgChat msg, LiteNetLib.NetPeer peer)
        {
            try
            {
                if (MultiplayerSyncSystem.TryHandleIncomingChatPacket(msg, peer, receivedOnHost: false))
                    return false;
            }
            catch { }
            return true;
        }

        // 18. Guard TerrainObject_FirePlace.IgnitionFire(true) from opening fire-lighting UI while container loot panel is open
        [HarmonyPatch(typeof(TerrainObject_FirePlace), "IgnitionFire")]
        [HarmonyPrefix]
        public static bool FirePlace_IgnitionFire_Prefix(TerrainObject_FirePlace __instance, bool __0)
        {
            try
            {
                if (!__0) return true;
                var lootPanel = LootInventoryPanel._instance;
                if (Il2CppSafe.IsAliveUnity(lootPanel) && lootPanel.gameObject.activeInHierarchy)
                {
                    return false;
                }
            }
            catch { }
            return true;
        }

        // 19. Register opened furniture chest's InventoryData <-> TerrainObject mapping and select it in F8
        [HarmonyPatch(typeof(TerrainObject_Furniture_Inventory), nameof(TerrainObject_Furniture_Inventory.LootInventory))]
        [HarmonyPostfix]
        public static void FurnitureInventory_LootInventory_Postfix(TerrainObject_Furniture_Inventory __instance)
        {
            try
            {
                if (!Il2CppSafe.IsAliveUnity(__instance) || !Il2CppSafe.IsAlive(__instance.objectData)) return;
                var inv = __instance.objectData.inventoryData;
                if (Il2CppSafe.IsAlive(inv))
                {
                    BaseSortingSystem.RegisterInventoryTerrainObject(inv, __instance);
                    string id = BaseSortingSystem.GetContainerStableId(inv, __instance);
                    SmartCompanionsUI.SelectContainerInHub(id);
                }
            }
            catch { }
        }

        // 20. Defense-in-depth: redirect GOAPAction_FollowLeader to active physical task destination using A* MoveTo
        [HarmonyPatch(typeof(GOAPAction_FollowLeader), nameof(GOAPAction_FollowLeader.Execute))]
        [HarmonyPrefix]
        public static bool FollowLeader_Execute_Prefix(GOAPAgent agent, ref bool __result)
        {
            try
            {
                if (!SmartCompanionsRuntimeGate.IsGameplayWorldReady()) return true;
                if (!Il2CppSafe.IsAliveUnity(agent) || !Il2CppSafe.IsAlive(agent.npcData) ||
                    !Il2CppSafe.IsAliveUnity(agent.humanCharacter) || agent.humanCharacter.deadFlag)
                    return true;

                CompanionConfigStore.CompanionStates.TryGetValue(agent.npcData.npcGUID ?? "", out var st);
                if (ExpeditionSystems.ShouldYieldToVanillaVehicleBoarding(agent, st))
                {
                    if (CorridorNavigationHelper.ClearTracker(agent))
                    {
                        if (Il2CppSafe.IsAliveUnity(agent.humanCharacter))
                            agent.humanCharacter.movementInput = Vector2.zero;
                        agent.hasNavigationTarget = false;
                    }
                    return true;
                }

                if (Il2CppSafe.IsAliveUnity(agent.mostThreateningCharacter) && !agent.mostThreateningCharacter.deadFlag)
                {
                    if (TacticalSquadSystem.TryHoldFollowLeaderForCombat(agent))
                    {
                        __result = true;
                        return false;
                    }
                    return true;
                }

                if (st != null)
                {
                    if (st.HasAnyPhysicalTask && PhysicalMovementHelper.TickPhysicalFrameForAgent(agent))
                    {
                        __result = true;
                        return false;
                    }
                    if (!st.HasAnyPhysicalTask && st.RosterMode == CompanionRosterMode.CampGarrison &&
                        CampGarrisonSystem.TickGarrisonFrame(agent))
                    {
                        __result = true;
                        return false;
                    }
                    if (!st.HasAnyPhysicalTask && st.IsTransientVehicleOverflow &&
                        CampGarrisonSystem.TickTransientVehicleOverflowFrame(agent, st))
                    {
                        __result = true;
                        return false;
                    }
                    if (!st.HasAnyPhysicalTask && TacticalSquadSystem.TryExecuteFollowFormationAndSpacing(agent))
                    {
                        __result = true;
                        return false;
                    }
                }
            }
            catch { }
            return true;
        }

        // 21. Allow companions on physical tasks or CollectResource / CollectSpecifiedItem to roam up to 48m without FollowLeader pulling them back
        [HarmonyPatch(typeof(GOAPGoal_FollowLeader), nameof(GOAPGoal_FollowLeader.GetPriority))]
        [HarmonyPostfix]
        public static void FollowLeader_GetPriority_Postfix(GOAPAgentState agentState, ref float __result)
        {
            try
            {
                if (!SmartCompanionsRuntimeGate.IsGameplayWorldReady()) return;
                if (!Il2CppSafe.IsAlive(agentState) || !Il2CppSafe.IsAlive(agentState.npcData)) return;
                string cmd = agentState.basicCommand ?? agentState.npcData.basicCommand ?? "";
                CompanionConfigStore.CompanionStates.TryGetValue(agentState.npcData.npcGUID ?? "", out var st);
                bool hasPhysicalTask = st != null && st.HasAnyPhysicalTask;
                bool hasPositionalOrder = st != null && st.ActiveOrder != TacticalOrderKind.Follow;

                if (st != null && st.RosterMode == CompanionRosterMode.CampGarrison &&
                    agentState.npcData.zLevel == st.HomeAnchorZ)
                {
                    if (__result > 0f) __result = 0f;
                    return;
                }

                if (st != null && st.IsTransientVehicleOverflow && !hasPhysicalTask &&
                    agentState.npcData.zLevel == st.TransientVehicleHoldZ)
                {
                    if (__result > 0f) __result = 0f;
                    return;
                }

                var ag = agentState.npcData.agentCache;
                if (ExpeditionSystems.ShouldYieldToVanillaVehicleBoarding(ag, st))
                    return;

                if (hasPositionalOrder && !hasPhysicalTask && agentState.npcData.zLevel == st.OrderAnchorZ)
                {
                    if (__result > 0f)
                        __result = 0f;
                    return;
                }

                bool activeCombatThreat = Il2CppSafe.IsAliveUnity(ag) &&
                    Il2CppSafe.IsAliveUnity(ag.mostThreateningCharacter) &&
                    !ag.mostThreateningCharacter.deadFlag &&
                    CombatResponse.NormalizeCommand(agentState.combatCommand ?? agentState.npcData.combatCommand) != "StopFire" &&
                    (st == null || st.Doctrine != TacticalDoctrine.Passive) &&
                    !ag.IsTeammateCombatSuppressed();

                var leaderFollow = Il2CppSafe.IsAliveUnity(ag) && Il2CppSafe.IsAliveUnity(ag.leaderCharacter)
                    ? ag.leaderCharacter
                    : GameController.instance?.playerCharacter;

                bool selfInVehicle = Il2CppSafe.IsAliveUnity(ag) && Il2CppSafe.IsAliveUnity(ag.humanCharacter) &&
                    (ag.humanCharacter.isDriving || Il2CppSafe.IsAliveUnity(ag.humanCharacter.drivingVehicle));
                if (Il2CppSafe.IsAliveUnity(leaderFollow) &&
                    (leaderFollow.isDriving || Il2CppSafe.IsAliveUnity(leaderFollow.drivingVehicle)))
                {
                    if (st == null || (st.RosterMode != CompanionRosterMode.CampGarrison && !st.IsTransientVehicleOverflow))
                    {
                        if (!selfInVehicle && (!activeCombatThreat || Vector2.Distance(agentState.agentPosition, leaderFollow.transform.position) > 4f))
                        {
                            if (__result < 8.5f) __result = 8.5f;
                        }
                        return;
                    }
                }

                float configuredFollowDist = TacticalSquadSystem.GetFollowDistanceMeters(CompanionConfigStore.FollowDistance);
                if (!hasPhysicalTask &&
                    !cmd.EndsWith("CollectResource", StringComparison.OrdinalIgnoreCase) &&
                    !cmd.EndsWith("CollectSpecifiedItem", StringComparison.OrdinalIgnoreCase))
                {
                    if (Il2CppSafe.IsAliveUnity(leaderFollow))
                    {
                        float d = Vector2.Distance(agentState.agentPosition, leaderFollow.transform.position);
                        bool holdForCombat = activeCombatThreat && !selfInVehicle &&
                            (st == null || st.ActiveOrder != TacticalOrderKind.FallBackHere || st.FallBackArrived) &&
                            d <= Mathf.Max(10f, configuredFollowDist + 3.0f);
                        if ((holdForCombat || (configuredFollowDist > 4.2f && d <= configuredFollowDist + 1.4f)) && __result > 1.8f)
                            __result = 1.8f;
                    }
                    return;
                }

                if (activeCombatThreat)
                    return;

                if (Il2CppSafe.IsAliveUnity(leaderFollow))
                {
                    float dist = Vector2.Distance(agentState.agentPosition, leaderFollow.transform.position);
                    if (dist <= 48f && __result > 1.2f)
                        __result = 1.2f;
                }
            }
            catch { }
        }

        // 22. Lift TeammateScavengeRestricted only when companion is explicitly ordered to CollectResource / CollectSpecifiedItem and not anchored behind
        [HarmonyPatch(typeof(GOAPAgentState), nameof(GOAPAgentState.IsTeammateScavengeRestricted))]
        [HarmonyPostfix]
        public static void IsTeammateScavengeRestricted_Postfix(GOAPAgentState __instance, ref bool __result)
        {
            try
            {
                if (!__result || !Il2CppSafe.IsAlive(__instance) || !Il2CppSafe.IsAlive(__instance.npcData)) return;
                string cmd = __instance.basicCommand ?? __instance.npcData.basicCommand ?? "";
                if ((cmd.EndsWith("CollectResource", StringComparison.OrdinalIgnoreCase) ||
                     cmd.EndsWith("CollectSpecifiedItem", StringComparison.OrdinalIgnoreCase)) &&
                    !CampGarrisonSystem.ShouldStayAnchoredBehind(__instance.npcData))
                {
                    __result = false;
                }
            }
            catch { }
        }

        // 23. Protect player-marked base chests from being scavenged by companions during CollectResource
        [HarmonyPatch(typeof(GOAPAgentState), nameof(GOAPAgentState.IsContainerSearchableByNPC))]
        [HarmonyPostfix]
        public static void IsContainerSearchableByNPC_Postfix(TerrainObject terrainObject, ref bool __result)
        {
            try
            {
                if (!__result || !Il2CppSafe.IsAliveUnity(terrainObject)) return;
                if (AutoLootSystem.IsProtectedPlayerBaseContainer(terrainObject))
                {
                    __result = false;
                }
            }
            catch { }
        }

        // 24. Prevent GOAPNPCManager.OnTimeUpdate / GatherCompanions / OnIslandChanged from offline-dragging or teleporting
        // companions ordered to HoldPosition, CoverDirection, CampGarrison, or transient vehicle overflow when player walks out of chunk range!
        [HarmonyPatch(typeof(GOAPNPCData), nameof(GOAPNPCData.isStayAtPositionOrder), MethodType.Getter)]
        [HarmonyPostfix]
        public static void GOAPNPCData_isStayAtPositionOrder_Postfix(GOAPNPCData __instance, ref bool __result)
        {
            try
            {
                if (!__result && CampGarrisonSystem.ShouldStayAnchoredBehind(__instance))
                    __result = true;
            }
            catch { }
        }

        [HarmonyPatch(typeof(GOAPNPCManager), nameof(GOAPNPCManager.IsStayingBehindOrder))]
        [HarmonyPostfix]
        public static void GOAPNPCManager_IsStayingBehindOrder_Postfix(GOAPNPCData __0, ref bool __result)
        {
            try
            {
                if (!__result && CampGarrisonSystem.ShouldStayAnchoredBehind(__0))
                    __result = true;
            }
            catch { }
        }

        [HarmonyPatch(typeof(GOAPAction_FollowLeader), nameof(GOAPAction_FollowLeader.TryCatchUpTeleport))]
        [HarmonyPrefix]
        public static bool FollowLeader_TryCatchUpTeleport_Prefix(GOAPAgent __0)
        {
            try
            {
                if (!Il2CppSafe.IsAliveUnity(__0) || !Il2CppSafe.IsAlive(__0.npcData))
                    return true;
                if (CampGarrisonSystem.ShouldStayAnchoredBehind(__0.npcData))
                    return false;
                if (CompanionConfigStore.CompanionStates.TryGetValue(__0.npcData.npcGUID ?? "", out var st) &&
                    st != null && st.HasAnyPhysicalTask)
                    return false;
            }
            catch { }
            return true;
        }

        // 25. Prevent teammates from wandering off on Explore / TerritoryPatrol / SearchForFood / SearchForWater / ReturnToBase / far LootResource and sustain offline garrison
        [HarmonyPatch(typeof(GOAPGoal_Explore), nameof(GOAPGoal_Explore.IsValid))]
        [HarmonyPostfix]
        public static void Explore_IsValid_Postfix(GOAPGoal __instance, GOAPAgent __0, ref bool __result)
        {
            try
            {
                if (!Il2CppSafe.IsAlive(__instance) || __instance.TryCast<GOAPGoal_Explore>() == null) return;
                if (!SmartCompanionsRuntimeGate.IsGameplayWorldReady()) return;
                if (__result && Il2CppSafe.IsAliveUnity(__0) && __0.IsPlayerTeammate())
                    __result = false;
            }
            catch { }
        }

        [HarmonyPatch(typeof(GOAPGoal_TerritoryPatrol), nameof(GOAPGoal_TerritoryPatrol.IsValid))]
        [HarmonyPostfix]
        public static void TerritoryPatrol_IsValid_Postfix(GOAPGoal __instance, GOAPAgent __0, ref bool __result)
        {
            try
            {
                if (!Il2CppSafe.IsAlive(__instance) || __instance.TryCast<GOAPGoal_TerritoryPatrol>() == null) return;
                if (!SmartCompanionsRuntimeGate.IsGameplayWorldReady()) return;
                if (__result && Il2CppSafe.IsAliveUnity(__0) && __0.IsPlayerTeammate() &&
                    (CompanionConfigStore.EnableSmartCombat || CampGarrisonSystem.ShouldStayAnchoredBehind(__0.npcData)))
                    __result = false;
            }
            catch { }
        }

        [HarmonyPatch(typeof(GOAPGoal_ReturnToBase), nameof(GOAPGoal_ReturnToBase.IsValid))]
        [HarmonyPostfix]
        public static void ReturnToBase_IsValid_Postfix(GOAPGoal __instance, GOAPAgent __0, ref bool __result)
        {
            try
            {
                if (!Il2CppSafe.IsAlive(__instance) || __instance.TryCast<GOAPGoal_ReturnToBase>() == null) return;
                if (__result && SmartCompanionsRuntimeGate.IsGameplayWorldReady() &&
                    Il2CppSafe.IsAliveUnity(__0) && CampGarrisonSystem.ShouldBlockVanillaReturnToBase(__0, null))
                {
                    __result = false;
                }
            }
            catch { }
        }

        [HarmonyPatch(typeof(GOAPAction_ReturnToBase), nameof(GOAPAction_ReturnToBase.Execute))]
        [HarmonyPrefix]
        public static bool ReturnToBase_Execute_Prefix(GOAPAction __instance, GOAPAgent __0, ref bool __result)
        {
            try
            {
                if (!Il2CppSafe.IsAlive(__instance) || __instance.TryCast<GOAPAction_ReturnToBase>() == null) return true;
                if (SmartCompanionsRuntimeGate.IsGameplayWorldReady() &&
                    Il2CppSafe.IsAliveUnity(__0) && CampGarrisonSystem.ShouldBlockVanillaReturnToBase(__0, null))
                {
                    __result = false;
                    return false;
                }
            }
            catch { }
            return true;
        }

        private static bool ShouldSuppressFarCompanionVanillaLootGoal(GOAPAgent agent)
        {
            if (!SmartCompanionsRuntimeGate.IsGameplayWorldReady()) return false;
            if (!Il2CppSafe.IsAliveUnity(agent) || !agent.IsPlayerTeammate() ||
                !Il2CppSafe.IsAlive(agent.npcData) || !Il2CppSafe.IsAliveUnity(agent.humanCharacter))
                return false;

            if (CompanionConfigStore.CompanionStates.TryGetValue(agent.npcData.npcGUID ?? "", out var st) &&
                st != null && st.RosterMode == CompanionRosterMode.CampGarrison)
                return false;

            string cmd = agent.npcData.basicCommand ?? agent.agentState?.basicCommand ?? "";
            if (cmd.EndsWith("CollectResource", StringComparison.OrdinalIgnoreCase) ||
                cmd.EndsWith("CollectSpecifiedItem", StringComparison.OrdinalIgnoreCase))
                return false;

            var leader = Il2CppSafe.IsAliveUnity(agent.leaderCharacter)
                ? agent.leaderCharacter
                : GameController.instance?.playerCharacter;
            if (!Il2CppSafe.IsAliveUnity(leader)) return false;

            return Vector2.Distance(agent.humanCharacter.transform.position, leader.transform.position) > 36f;
        }

        [HarmonyPatch(typeof(GOAPGoal_LootResource), nameof(GOAPGoal_LootResource.IsValid))]
        [HarmonyPostfix]
        public static void LootResource_IsValid_Postfix(GOAPGoal __instance, GOAPAgent __0, ref bool __result)
        {
            try
            {
                if (!Il2CppSafe.IsAlive(__instance) || __instance.TryCast<GOAPGoal_LootResource>() == null) return;
                if (__result && ShouldSuppressFarCompanionVanillaLootGoal(__0))
                    __result = false;
            }
            catch { }
        }

        [HarmonyPatch(typeof(GOAPGoal_CollectSpecifiedItem), nameof(GOAPGoal_CollectSpecifiedItem.IsValid))]
        [HarmonyPostfix]
        public static void CollectSpecifiedItem_IsValid_Postfix(GOAPGoal __instance, GOAPAgent __0, ref bool __result)
        {
            try
            {
                if (!Il2CppSafe.IsAlive(__instance) || __instance.TryCast<GOAPGoal_CollectSpecifiedItem>() == null) return;
                if (__result && ShouldSuppressFarCompanionVanillaLootGoal(__0))
                    __result = false;
            }
            catch { }
        }

        [HarmonyPatch(typeof(GOAPAction_SearchForFood), nameof(GOAPAction_SearchForFood.Execute))]
        [HarmonyPrefix]
        public static bool SearchForFood_Execute_Prefix(GOAPAction __instance, GOAPAgent __0, ref bool __result)
        {
            try
            {
                if (!Il2CppSafe.IsAlive(__instance) || __instance.TryCast<GOAPAction_SearchForFood>() == null) return true;
                if (!SmartCompanionsRuntimeGate.IsGameplayWorldReady()) return true;
                if (Il2CppSafe.IsAliveUnity(__0) && __0.IsPlayerTeammate() &&
                    CompanionSurvivalSystem.ShouldSuppressVanillaFoodWaterSearch(__0, null, forWater: false))
                {
                    __result = false;
                    return false;
                }
            }
            catch { }
            return true;
        }

        [HarmonyPatch(typeof(GOAPAction_SearchForWater), nameof(GOAPAction_SearchForWater.Execute))]
        [HarmonyPrefix]
        public static bool SearchForWater_Execute_Prefix(GOAPAction __instance, GOAPAgent __0, ref bool __result)
        {
            try
            {
                if (!Il2CppSafe.IsAlive(__instance) || __instance.TryCast<GOAPAction_SearchForWater>() == null) return true;
                if (!SmartCompanionsRuntimeGate.IsGameplayWorldReady()) return true;
                if (Il2CppSafe.IsAliveUnity(__0) && __0.IsPlayerTeammate() &&
                    CompanionSurvivalSystem.ShouldSuppressVanillaFoodWaterSearch(__0, null, forWater: true))
                {
                    __result = false;
                    return false;
                }
            }
            catch { }
            return true;
        }

        [HarmonyPatch(typeof(GOAPNPCManager), nameof(GOAPNPCManager.UpdateOfflineNPC), new Type[] { typeof(GOAPNPCData) })]
        [HarmonyPostfix]
        public static void UpdateOfflineNPC_Postfix(GOAPNPCData __0)
        {
            try
            {
                CompanionSurvivalSystem.SustainOfflineGarrisonCompanion(__0);
            }
            catch { }
        }
    }

    /// <summary>
    /// v3.0.2 Multiplayer Companion Kneeling Downed &amp; Revival:
    /// Vanilla NetPlayerAid handles human players (isPlayer || NetSessionConfig.IsNetworkPlayer), while CharacterAidManager
    /// and PlayerAidInteract early-return when NetworkManager.isOnline is true, causing non-player companions to die
    /// instantly at 0 HP in co-op instead of kneeling for revival. Scoping a thread-local isOnline override strictly around
    /// non-player NPC calls on the Host unlocks 100% native kneeling downed state, bleed-out timer, AI rescue, and [Hold E] revive
    /// without ever touching local or remote human players.
    /// </summary>
    [HarmonyPatch]
    public static class MultiplayerTeammateAidPatches
    {
        [ThreadStatic]
        private static int _suppressIsOnlineDepth;

        public static bool IsNonPlayerNpcForAid(BasicCharacterController ch)
        {
            try
            {
                if (!Il2CppSafe.IsAliveUnity(ch) || ch.isPlayer) return false;
                if (ZedZone.Net.NetSessionConfig.IsNetworkPlayer(ch)) return false;
                return ch.TryCast<HumanCharacterController>() != null;
            }
            catch
            {
                return false;
            }
        }

        private static void EnterNpcScope(BasicCharacterController ch, ref bool entered)
        {
            entered = false;
            bool incremented = false;
            try
            {
                if (!MultiplayerSyncSystem.IsMultiplayerHost || !IsNonPlayerNpcForAid(ch)) return;
                _suppressIsOnlineDepth++;
                incremented = true;
                entered = true;
            }
            catch
            {
                if (incremented && !entered && _suppressIsOnlineDepth > 0)
                    _suppressIsOnlineDepth--;
                entered = false;
            }
        }

        private static void EnterManagerScope(CharacterAidManager mgr, ref bool entered)
        {
            entered = false;
            bool incremented = false;
            try
            {
                if (!MultiplayerSyncSystem.IsMultiplayerHost || !Il2CppSafe.IsAlive(mgr)) return;
                if (mgr.downedCount <= 0) return;
                _suppressIsOnlineDepth++;
                incremented = true;
                entered = true;
            }
            catch
            {
                if (incremented && !entered && _suppressIsOnlineDepth > 0)
                    _suppressIsOnlineDepth--;
                entered = false;
            }
        }

        private static void ExitScope(bool entered)
        {
            try
            {
                if (entered && _suppressIsOnlineDepth > 0)
                    _suppressIsOnlineDepth--;
            }
            catch { }
        }

        private static void RollbackIfEntered(ref bool state)
        {
            if (state && _suppressIsOnlineDepth > 0)
                _suppressIsOnlineDepth--;
            state = false;
        }

        private static void ApplyIsOnlineOverride(ref bool result)
        {
            if (result && _suppressIsOnlineDepth > 0)
                result = false;
        }

        private static string ResolveNpcGuid(HumanCharacterController hc)
        {
            if (!Il2CppSafe.IsAliveUnity(hc)) return "";
            try
            {
                var ag = hc.GetCachedGOAPAgent();
                if (Il2CppSafe.IsAliveUnity(ag) && Il2CppSafe.IsAlive(ag.npcData) && !string.IsNullOrEmpty(ag.npcData.npcGUID))
                    return ag.npcData.npcGUID;
                if (Il2CppSafe.IsAlive(hc.characterData) && !string.IsNullOrEmpty(hc.characterData.characterId))
                    return hc.characterData.characterId;
            }
            catch { }
            return "";
        }

        [HarmonyPatch(typeof(ZedZone.Net.NetworkManager), nameof(ZedZone.Net.NetworkManager.isOnline), MethodType.Getter)]
        [HarmonyPostfix]
        public static void NetworkManager_isOnline_Postfix(ref bool __result)
        {
            try
            {
                ApplyIsOnlineOverride(ref __result);
            }
            catch { }
        }

        [HarmonyPatch(typeof(CharacterAidManager), nameof(CharacterAidManager.TryBeginDowned))]
        [HarmonyPrefix]
        public static void Aid_TryBeginDowned_Prefix(HumanCharacterController __0, ref bool __state)
        {
            __state = false;
            try { EnterNpcScope(__0, ref __state); }
            catch { RollbackIfEntered(ref __state); }
        }
        [HarmonyPatch(typeof(CharacterAidManager), nameof(CharacterAidManager.TryBeginDowned))]
        [HarmonyFinalizer]
        public static void Aid_TryBeginDowned_Finalizer(bool __state)
        {
            try { ExitScope(__state); } catch { }
        }

        [HarmonyPatch(typeof(CharacterAidManager), nameof(CharacterAidManager.OnDownedHit))]
        [HarmonyPrefix]
        public static void Aid_OnDownedHit_Prefix(HumanCharacterController __0, ref bool __state)
        {
            __state = false;
            try { EnterNpcScope(__0, ref __state); }
            catch { RollbackIfEntered(ref __state); }
        }
        [HarmonyPatch(typeof(CharacterAidManager), nameof(CharacterAidManager.OnDownedHit))]
        [HarmonyFinalizer]
        public static void Aid_OnDownedHit_Finalizer(bool __state)
        {
            try { ExitScope(__state); } catch { }
        }

        [HarmonyPatch(typeof(CharacterAidManager), nameof(CharacterAidManager.TryClaimRescue))]
        [HarmonyPrefix]
        public static void Aid_TryClaimRescue_Prefix(HumanCharacterController __0, ref bool __state)
        {
            __state = false;
            try { EnterNpcScope(__0, ref __state); }
            catch { RollbackIfEntered(ref __state); }
        }
        [HarmonyPatch(typeof(CharacterAidManager), nameof(CharacterAidManager.TryClaimRescue))]
        [HarmonyFinalizer]
        public static void Aid_TryClaimRescue_Finalizer(bool __state)
        {
            try { ExitScope(__state); } catch { }
        }

        [HarmonyPatch(typeof(CharacterAidManager), nameof(CharacterAidManager.TryRegisterResponder))]
        [HarmonyPrefix]
        public static void Aid_TryRegisterResponder_Prefix(HumanCharacterController __0, ref bool __state)
        {
            __state = false;
            try { EnterNpcScope(__0, ref __state); }
            catch { RollbackIfEntered(ref __state); }
        }
        [HarmonyPatch(typeof(CharacterAidManager), nameof(CharacterAidManager.TryRegisterResponder))]
        [HarmonyFinalizer]
        public static void Aid_TryRegisterResponder_Finalizer(bool __state)
        {
            try { ExitScope(__state); } catch { }
        }

        [HarmonyPatch(typeof(CharacterAidManager), nameof(CharacterAidManager.TryGetAidProgress))]
        [HarmonyPrefix]
        public static void Aid_TryGetAidProgress_Prefix(BasicCharacterController __0, ref bool __state)
        {
            __state = false;
            try { EnterNpcScope(__0, ref __state); }
            catch { RollbackIfEntered(ref __state); }
        }
        [HarmonyPatch(typeof(CharacterAidManager), nameof(CharacterAidManager.TryGetAidProgress))]
        [HarmonyFinalizer]
        public static void Aid_TryGetAidProgress_Finalizer(bool __state)
        {
            try { ExitScope(__state); } catch { }
        }

        [HarmonyPatch(typeof(CharacterAidManager), nameof(CharacterAidManager.ResolveSilently))]
        [HarmonyPrefix]
        public static void Aid_ResolveSilently_Prefix(HumanCharacterController __0, ref bool __state)
        {
            __state = false;
            try { EnterNpcScope(__0, ref __state); }
            catch { RollbackIfEntered(ref __state); }
        }
        [HarmonyPatch(typeof(CharacterAidManager), nameof(CharacterAidManager.ResolveSilently))]
        [HarmonyFinalizer]
        public static void Aid_ResolveSilently_Finalizer(bool __state)
        {
            try { ExitScope(__state); } catch { }
        }

        [HarmonyPatch(typeof(CharacterAidManager), nameof(CharacterAidManager.OnCharacterUnloaded))]
        [HarmonyPrefix]
        public static void Aid_OnCharacterUnloaded_Prefix(HumanCharacterController __0, ref bool __state)
        {
            __state = false;
            try { EnterNpcScope(__0, ref __state); }
            catch { RollbackIfEntered(ref __state); }
        }
        [HarmonyPatch(typeof(CharacterAidManager), nameof(CharacterAidManager.OnCharacterUnloaded))]
        [HarmonyFinalizer]
        public static void Aid_OnCharacterUnloaded_Finalizer(bool __state)
        {
            try { ExitScope(__state); } catch { }
        }

        [HarmonyPatch(typeof(CharacterAidManager), nameof(CharacterAidManager.NotifyRevived))]
        [HarmonyPrefix]
        public static void Aid_NotifyRevived_Prefix(HumanCharacterController __0, ref bool __state)
        {
            __state = false;
            try { EnterNpcScope(__0, ref __state); }
            catch { RollbackIfEntered(ref __state); }
        }
        [HarmonyPatch(typeof(CharacterAidManager), nameof(CharacterAidManager.NotifyRevived))]
        [HarmonyFinalizer]
        public static void Aid_NotifyRevived_Finalizer(bool __state)
        {
            try { ExitScope(__state); } catch { }
        }

        [HarmonyPatch(typeof(CharacterAidManager), nameof(CharacterAidManager.Update))]
        [HarmonyPrefix]
        public static void Aid_Update_Prefix(CharacterAidManager __instance, ref bool __state)
        {
            __state = false;
            try { EnterManagerScope(__instance, ref __state); }
            catch { RollbackIfEntered(ref __state); }
        }
        [HarmonyPatch(typeof(CharacterAidManager), nameof(CharacterAidManager.Update))]
        [HarmonyFinalizer]
        public static void Aid_Update_Finalizer(bool __state)
        {
            try { ExitScope(__state); } catch { }
        }

        [HarmonyPatch(typeof(CharacterAidManager), nameof(CharacterAidManager.ResolveAllForSaveOrTransition))]
        [HarmonyPrefix]
        public static void Aid_ResolveAll_Prefix(CharacterAidManager __instance, ref bool __state)
        {
            __state = false;
            try { EnterManagerScope(__instance, ref __state); }
            catch { RollbackIfEntered(ref __state); }
        }
        [HarmonyPatch(typeof(CharacterAidManager), nameof(CharacterAidManager.ResolveAllForSaveOrTransition))]
        [HarmonyFinalizer]
        public static void Aid_ResolveAll_Finalizer(bool __state)
        {
            try { ExitScope(__state); } catch { }
        }

        [HarmonyPatch(typeof(CharacterAidManager), nameof(CharacterAidManager.BeginDowned))]
        [HarmonyPostfix]
        public static void Aid_BeginDowned_Postfix(HumanCharacterController __0)
        {
            try
            {
                if (!IsNonPlayerNpcForAid(__0)) return;
                string guid = ResolveNpcGuid(__0);
                if (!string.IsNullOrEmpty(guid))
                    MultiplayerSyncSystem.UpdateCompanionAid(guid, __0.characterData?.characterId, true);
            }
            catch { }
        }

        [HarmonyPatch(typeof(CharacterAidManager), nameof(CharacterAidManager.ExitDowned))]
        [HarmonyPostfix]
        public static void Aid_ExitDowned_Postfix(HumanCharacterController __0)
        {
            try
            {
                if (!IsNonPlayerNpcForAid(__0)) return;
                string guid = ResolveNpcGuid(__0);
                if (!string.IsNullOrEmpty(guid))
                    MultiplayerSyncSystem.UpdateCompanionAid(guid, __0.characterData?.characterId, false);
            }
            catch { }
        }

        [HarmonyPatch(typeof(CharacterAidManager), nameof(CharacterAidManager.ExpireDowned))]
        [HarmonyPostfix]
        public static void Aid_ExpireDowned_Postfix(HumanCharacterController __0)
        {
            try
            {
                if (!IsNonPlayerNpcForAid(__0)) return;
                string guid = ResolveNpcGuid(__0);
                if (!string.IsNullOrEmpty(guid))
                    MultiplayerSyncSystem.UpdateCompanionAid(guid, __0.characterData?.characterId, false, expired: true);
            }
            catch { }
        }

        [HarmonyPatch(typeof(PlayerAidInteract), nameof(PlayerAidInteract.ComputeKind))]
        [HarmonyPrefix]
        public static void Interact_ComputeKind_Prefix(HumanCharacterController __0, ref bool __state)
        {
            __state = false;
            try { EnterNpcScope(__0, ref __state); }
            catch { RollbackIfEntered(ref __state); }
        }
        [HarmonyPatch(typeof(PlayerAidInteract), nameof(PlayerAidInteract.ComputeKind))]
        [HarmonyFinalizer]
        public static void Interact_ComputeKind_Finalizer(bool __state)
        {
            try { ExitScope(__state); } catch { }
        }

        [HarmonyPatch(typeof(PlayerAidInteract), nameof(PlayerAidInteract.IsTreatFoodTarget))]
        [HarmonyPrefix]
        public static void Interact_IsTreatFoodTarget_Prefix(HumanCharacterController __0, ref bool __state)
        {
            __state = false;
            try { EnterNpcScope(__0, ref __state); }
            catch { RollbackIfEntered(ref __state); }
        }
        [HarmonyPatch(typeof(PlayerAidInteract), nameof(PlayerAidInteract.IsTreatFoodTarget))]
        [HarmonyFinalizer]
        public static void Interact_IsTreatFoodTarget_Finalizer(bool __state)
        {
            try { ExitScope(__state); } catch { }
        }

        [HarmonyPatch(typeof(PlayerAidInteract), nameof(PlayerAidInteract.BuildInteractData))]
        [HarmonyPrefix]
        public static void Interact_BuildInteractData_Prefix(HumanCharacterController __0, ref bool __state)
        {
            __state = false;
            try { EnterNpcScope(__0, ref __state); }
            catch { RollbackIfEntered(ref __state); }
        }
        [HarmonyPatch(typeof(PlayerAidInteract), nameof(PlayerAidInteract.BuildInteractData))]
        [HarmonyFinalizer]
        public static void Interact_BuildInteractData_Finalizer(bool __state)
        {
            try { ExitScope(__state); } catch { }
        }

        [HarmonyPatch(typeof(PlayerAidInteract), nameof(PlayerAidInteract.OnEnterInteractRange))]
        [HarmonyPrefix]
        public static void Interact_OnEnterRange_Prefix(HumanCharacterController __0, ref bool __state)
        {
            __state = false;
            try { EnterNpcScope(__0, ref __state); }
            catch { RollbackIfEntered(ref __state); }
        }
        [HarmonyPatch(typeof(PlayerAidInteract), nameof(PlayerAidInteract.OnEnterInteractRange))]
        [HarmonyFinalizer]
        public static void Interact_OnEnterRange_Finalizer(bool __state)
        {
            try { ExitScope(__state); } catch { }
        }

        [HarmonyPatch(typeof(PlayerAidInteract), nameof(PlayerAidInteract.NameOf))]
        [HarmonyPrefix]
        public static void Interact_NameOf_Prefix(BasicCharacterController __0, ref bool __state)
        {
            __state = false;
            try { EnterNpcScope(__0, ref __state); }
            catch { RollbackIfEntered(ref __state); }
        }
        [HarmonyPatch(typeof(PlayerAidInteract), nameof(PlayerAidInteract.NameOf))]
        [HarmonyFinalizer]
        public static void Interact_NameOf_Finalizer(bool __state)
        {
            try { ExitScope(__state); } catch { }
        }

        [HarmonyPatch(typeof(PlayerAidInteract), nameof(PlayerAidInteract.EndLocalAid))]
        [HarmonyPrefix]
        public static void Interact_EndLocalAid_Prefix(ref bool __state)
        {
            __state = false;
            try { EnterNpcScope(PlayerAidInteract.s_target, ref __state); }
            catch { RollbackIfEntered(ref __state); }
        }
        [HarmonyPatch(typeof(PlayerAidInteract), nameof(PlayerAidInteract.EndLocalAid))]
        [HarmonyFinalizer]
        public static void Interact_EndLocalAid_Finalizer(bool __state)
        {
            try { ExitScope(__state); } catch { }
        }

        [HarmonyPatch(typeof(PlayerAidInteract), nameof(PlayerAidInteract.NotifyFailed))]
        [HarmonyPrefix]
        public static void Interact_NotifyFailed_Prefix(ref bool __state)
        {
            __state = false;
            try { EnterNpcScope(PlayerAidInteract.s_target, ref __state); }
            catch { RollbackIfEntered(ref __state); }
        }
        [HarmonyPatch(typeof(PlayerAidInteract), nameof(PlayerAidInteract.NotifyFailed))]
        [HarmonyFinalizer]
        public static void Interact_NotifyFailed_Finalizer(bool __state)
        {
            try { ExitScope(__state); } catch { }
        }
    }

    // Prevent teammates with High/Low Fever (buffs 7/14) from freezing for 120s inside GOAPAction_ClearDebuff_Fever
    // with priority 150 (which overrides combat aiming/shooting, following, and player commands).
    [HarmonyPatch]
    public static class FeverClearDebuffPatches
    {
        [HarmonyPatch(typeof(GOAPGoal_ClearDebuff), nameof(GOAPGoal_ClearDebuff.GetPriority))]
        [HarmonyPostfix]
        public static void ClearDebuff_GetPriority_Postfix(GOAPGoal __instance, GOAPAgentState __0, ref float __result)
        {
            try
            {
                if (!SmartCompanionsRuntimeGate.IsGameplayWorldReady()) return;
                if (__result <= 0f || !Il2CppSafe.IsAlive(__instance) || __instance.TryCast<GOAPGoal_ClearDebuff>() == null)
                    return;
                if (!Il2CppSafe.IsAlive(__0) || !Il2CppSafe.IsAlive(__0.npcData))
                    return;
                AdjustPriorityNoInline(__0, ref __result);
            }
            catch { }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void AdjustPriorityNoInline(GOAPAgentState agentState, ref float priority)
        {
            var npcData = agentState.npcData;
            GOAPAgent agent = npcData.agentCache;
            if (!Il2CppSafe.IsAliveUnity(agent) && GOAPNPCManager.instance?.activeNPCs != null && !string.IsNullOrEmpty(npcData.npcGUID))
                GOAPNPCManager.instance.activeNPCs.TryGetValue(npcData.npcGUID, out agent);
            if (!Il2CppSafe.IsAliveUnity(agent) || !agent.IsPlayerTeammate())
                return;

            var cd = npcData.characterData;
            bool hasFever = CompanionSurvivalSystem.HasFeverDebuff(cd);
            if (!hasFever) return;

            bool hasCriticalNonFever = CompanionSurvivalSystem.HasCriticalNonFeverDebuff(cd);
            bool inCombat = CompanionSurvivalSystem.HasActiveCombatThreat(agent);
            bool hasPlayerOrder = CompanionSurvivalSystem.HasActivePlayerOrderOrTask(agent);
            priority = CompanionSurvivalSystem.ComputeTeammateClearDebuffPriority(
                priority, hasFever, hasCriticalNonFever, inCombat, hasPlayerOrder);
        }

        [HarmonyPatch(typeof(GOAPAction_ClearDebuff_Fever), nameof(GOAPAction_ClearDebuff_Fever.Execute))]
        [HarmonyPrefix]
        public static bool ClearDebuffFever_Execute_Prefix(GOAPAction __instance, GOAPAgent __0, ref bool __result)
        {
            try
            {
                if (!SmartCompanionsRuntimeGate.IsGameplayWorldReady()) return true;
                if (!Il2CppSafe.IsAlive(__instance)) return true;
                var feverAction = __instance.TryCast<GOAPAction_ClearDebuff_Fever>();
                if (feverAction == null || !Il2CppSafe.IsAliveUnity(__0) || !__0.IsPlayerTeammate())
                    return true;

                return PreExecuteFeverNoInline(__0, ref __result);
            }
            catch
            {
                return true;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool PreExecuteFeverNoInline(GOAPAgent agent, ref bool result)
        {
            if (CompanionSurvivalSystem.HasActiveCombatThreat(agent) ||
                CompanionSurvivalSystem.HasActivePlayerOrderOrTask(agent))
            {
                CompanionSurvivalSystem.SuppressFeverDebuffGoal(agent, 20f);
                result = false;
                return false;
            }

            if (CompanionSurvivalSystem.TryImmediateFeverMedicine(agent))
            {
                result = false;
                return false;
            }

            return true;
        }

        [HarmonyPatch(typeof(GOAPAction_ClearDebuff_Fever), nameof(GOAPAction_ClearDebuff_Fever.Execute))]
        [HarmonyPostfix]
        public static void ClearDebuffFever_Execute_Postfix(GOAPAction __instance, GOAPAgent __0, ref bool __result)
        {
            try
            {
                if (!__result || !SmartCompanionsRuntimeGate.IsGameplayWorldReady()) return;
                if (!Il2CppSafe.IsAlive(__instance)) return;
                var feverAction = __instance.TryCast<GOAPAction_ClearDebuff_Fever>();
                if (feverAction == null || !Il2CppSafe.IsAliveUnity(__0) || !__0.IsPlayerTeammate())
                    return;

                PostExecuteFeverNoInline(feverAction, __0, ref __result);
            }
            catch { }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void PostExecuteFeverNoInline(GOAPAction_ClearDebuff_Fever feverAction, GOAPAgent agent, ref bool result)
        {
            var cd = agent.npcData?.characterData;
            if (!CompanionSurvivalSystem.HasFeverDebuff(cd))
                return;

            bool inCombat = CompanionSurvivalSystem.HasActiveCombatThreat(agent);
            bool hasPlayerOrder = CompanionSurvivalSystem.HasActivePlayerOrderOrTask(agent);
            Vector2 pos = Il2CppSafe.IsAliveUnity(agent.humanCharacter)
                ? (Vector2)agent.humanCharacter.transform.position
                : (Vector2)agent.transform.position;
            bool warmCovering = CompanionSurvivalSystem.IsCoveredByWarmSourceSafe(pos);
            bool hasWater = CompanionSurvivalSystem.HasDrinkableWaterWithVolume(agent);
            float elapsed = feverAction.actionStarted ? (Time.time - feverAction.actionStartTimeFlag) : 0f;

            if (CompanionSurvivalSystem.ShouldAbortIdleFeverClearAction(
                inCombat, hasPlayerOrder, warmCovering,
                feverAction.gulpCount, GOAPAction_ClearDebuff_Fever.maxGulps, hasWater, elapsed))
            {
                CompanionSurvivalSystem.SuppressFeverDebuffGoal(agent, inCombat || hasPlayerOrder ? 20f : 45f);
                result = false;
            }
        }
    }
}
