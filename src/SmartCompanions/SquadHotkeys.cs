using System;
using System.Collections.Generic;
using UnityEngine;

namespace ZedZone.SmartCompanions
{
    internal static class SquadHotkeys
    {
        internal static readonly SquadKeymap Map = new();
        private static readonly Dictionary<string, KeyCode> Codes = MakeCodes();
        private static bool _refreshed;
        internal static Shortcut? Editing { get; private set; }
        internal static string Notice { get; private set; } = "";
        private static float _expiresAt;

        private static Dictionary<string, KeyCode> MakeCodes()
        {
            var codes = new Dictionary<string, KeyCode>(StringComparer.Ordinal);
            foreach (string key in Chord.Keys)
                if (Enum.TryParse(key, out KeyCode code) && code != KeyCode.None) codes.Add(key, code);
            return codes;
        }

        internal static string Label(Shortcut action) => Map[action].Display;
        internal static string Hint(Shortcut action) => Map[action].Enabled ? $" [{Label(action)}]" : "";
        internal static string Caption(Shortcut action, ModLanguage lang) => action switch
        {
            Shortcut.Hub => CompanionConfigStore.L(lang, "Панель отряда", "Squad panel", "队伍面板"),
            Shortcut.Sort => CompanionConfigStore.L(lang, "Сортировка на базе", "Sort base", "整理基地"),
            Shortcut.Loot => CompanionConfigStore.L(lang, "Сбор добычи", "Collect nearby loot", "搜刮附近物资"),
            Shortcut.Ration => CompanionConfigStore.L(lang, "Поделиться пайком", "Share rations", "分享口粮"),
            Shortcut.Rally => CompanionConfigStore.L(lang, "Боевой клич", "Battle cry", "战吼"),
            Shortcut.Move => CompanionConfigStore.L(lang, "К точке у курсора", "Move to cursor", "前往鼠标位置"),
            Shortcut.Smoke => CompanionConfigStore.L(lang, "Лечебный дым", "Healing smoke", "治疗烟雾"),
            Shortcut.All => CompanionConfigStore.L(lang, "Весь отряд", "All companions", "全队"),
            Shortcut.Alpha => CompanionConfigStore.L(lang, "Группа Альфа", "Alpha team", "A 组"),
            _ => CompanionConfigStore.L(lang, "Группа Браво", "Bravo team", "B 组")
        };

        internal static void Cancel()
        {
            Editing = null;
            Notice = "";
        }

        internal static void Begin(Shortcut action)
        {
            Cancel();
            Editing = action;
            _expiresAt = Time.realtimeSinceStartup + 15f;
        }

        private static KeyMods Modifiers()
        {
            KeyMods mods = KeyMods.None;
            if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)) mods |= KeyMods.Ctrl;
            if (Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt)) mods |= KeyMods.Alt;
            if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) mods |= KeyMods.Shift;
            return mods;
        }

        private static bool WentDown(string key) => Codes.TryGetValue(key, out var code) && Input.GetKeyDown(code);

        internal static void Capture(Chord chord)
        {
            if (Editing is not Shortcut action) return;
            var lang = CompanionConfigStore.EffectiveLanguage;
            var result = Map.Assign(action, chord, out var conflict);
            if (result == BindResult.Ok)
            {
                Editing = null;
                CompanionConfigStore.Save();
                Notice = Caption(action, lang) + ": " + Label(action);
                return;
            }
            Notice = result switch
            {
                BindResult.InUse => CompanionConfigStore.L(lang, "Уже назначено: ", "Already in use: ", "已分配给：") + Caption(conflict, lang),
                BindResult.HubRequired => CompanionConfigStore.L(lang, "Для панели нужна клавиша.", "The panel needs a shortcut.", "面板必须保留快捷键。"),
                _ => CompanionConfigStore.L(lang, "Сочетание занято системой или AVO.", "Reserved by the system or AVO.", "系统或 AVO 已占用此组合。")
            };
        }

        internal static void Update()
        {
            if (!_refreshed)
            {
                // AVO can be loaded later in the plugin chain than this mod.
                CompanionConfigStore.RefreshAvoDetection();
                Map.SetCompatibility(CompanionConfigStore.RequireAltForRationHotkey, CompanionConfigStore.IsAvoExpandedLoaded());
                _refreshed = true;
            }
            if (SmartCompanionsUI.ShowMainWindow && !CompanionEquipmentAccess.IsPending && CompanionEquipmentAccess.IsGearScreenOpen())
            {
                SmartCompanionsUI.ShowMainWindow = false;
                return;
            }
            if (Editing.HasValue)
            {
                if (!SmartCompanionsUI.ShowMainWindow || Time.realtimeSinceStartup >= _expiresAt ||
                    Input.GetKeyDown(KeyCode.Escape) || SmartCompanionsInput.IsTextEntryActive())
                {
                    Cancel();
                    return;
                }
                if (!Input.anyKeyDown) return;
                if (Input.GetKeyDown(KeyCode.Backspace) || Input.GetKeyDown(KeyCode.Delete)) Capture(default);
                else foreach (string key in Chord.Keys)
                    if (WentDown(key)) { Capture(new Chord(key, Modifiers())); break; }
                // Never execute the key being assigned in the same frame.
                return;
            }
            if (!Input.anyKeyDown) return;
            if (SmartCompanionsUI.ShowMainWindow && Input.GetKeyDown(KeyCode.Escape))
            {
                SmartCompanionsUI.ShowMainWindow = false;
                return;
            }
            if (!SmartCompanionsInput.CanProcessWorldHotkeys()) return;
            if (Map.Pressed(Modifiers(), WentDown) is Shortcut action) Dispatch(action);
        }

        private static void Dispatch(Shortcut action)
        {
            if (action == Shortcut.Hub)
            {
                SmartCompanionsUI.ShowMainWindow = !SmartCompanionsUI.ShowMainWindow;
                if (SmartCompanionsUI.ShowMainWindow) SmartCompanionsUI.OnMainWindowOpened();
            }
            else if (action is Shortcut.All or Shortcut.Alpha or Shortcut.Bravo)
            {
                var group = action == Shortcut.Alpha ? SquadFireteam.Alpha : action == Shortcut.Bravo ? SquadFireteam.Bravo : SquadFireteam.None;
                CompanionConfigStore.ActiveCommandGroup = group;
                BaseSortingSystem.SetBanner(CompanionConfigStore.L("Канал команд: ", "Command channel: ", "指挥频道：") +
                    CompanionConfigStore.GetCommandChannelLabel(group, CompanionConfigStore.EffectiveLanguage), 3.5f);
            }
            else
            {
                // An open loot panel permits sorting, not other orders pressed in the same frame.
                if (action == Shortcut.Sort ? !SmartCompanionsInput.CanProcessSortBaseHotkey() :
                    !SmartCompanionsInput.CanProcessGameplayWorldOrders()) return;
                switch (action)
                {
                    case Shortcut.Sort: BaseSortingSystem.CommandSortBase(null, null, instant: false); break;
                    case Shortcut.Loot: AutoLootSystem.CommandSweepNearbyLoot(null, CompanionConfigStore.LootSweepRadius); break;
                    case Shortcut.Ration: SmartChatterSystem.CommandShareRationWithSquad(null, fromAutoShare: false); break;
                    case Shortcut.Rally: SmartCombatAI.CommandSquadBattleCry(null); break;
                    case Shortcut.Move: FieldTacticsSystem.IssueMoveToCursorOrder(null); break;
                    case Shortcut.Smoke: FieldTacticsSystem.CommandTacticalHealingSmoke(null); break;
                }
            }
            EventLogRecorder.Log("INPUT", $"Hotkey {Label(action)} -> {action}");
        }
    }
}
