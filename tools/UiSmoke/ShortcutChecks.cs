using System;
using System.Linq;
using UnityEngine;

namespace ZedZone.SmartCompanions.UiSmoke
{
    internal static class ShortcutChecks
    {
        internal static void Run()
        {
            var map = SquadHotkeys.Map;
            var saved = CompanionConfigStore.BuildSaveText().Split('\n').Where(x => x.StartsWith("KEY|")).ToArray();
            bool alt = CompanionConfigStore.RequireAltForRationHotkey;
            bool avo = CompanionConfigStore.IsAvoExpandedLoaded();
            bool open = SmartCompanionsUI.ShowMainWindow;
            try
            {
                map.Reset();
                foreach (string key in Chord.Keys)
                    if (!Enum.TryParse(key, out KeyCode code) || code == KeyCode.None) throw new Exception("Unsupported Unity key: " + key);
                SmartCompanionsUI.ShowMainWindow = true;
                SquadHotkeys.Begin(Shortcut.Hub);
                SquadHotkeys.Capture(default);
                if (SquadHotkeys.Editing != Shortcut.Hub || !map[Shortcut.Hub].Enabled) throw new Exception("Cleared the only hub key");
                SquadHotkeys.Capture(map[Shortcut.Sort]);
                if (!SquadHotkeys.Editing.HasValue || string.IsNullOrEmpty(SquadHotkeys.Notice)) throw new Exception("No conflict warning");
                var custom = new Chord("K", KeyMods.Ctrl | KeyMods.Shift);
                SquadHotkeys.Capture(custom);
                if (SquadHotkeys.Editing.HasValue || !SmartCompanionsUI.ShowMainWindow || map[Shortcut.Hub] != custom) throw new Exception("Capture leaked into panel toggle");
                SquadHotkeys.Begin(Shortcut.Loot);
                SquadHotkeys.Capture(default);
                string text = CompanionConfigStore.BuildSaveText();
                if (!text.Contains("KEY|Hub|Ctrl+Shift+K") || !text.Contains("KEY|Loot|Off")) throw new Exception("User bindings not persisted");
                map.Reset();
                CompanionConfigStore.LoadFromText(string.Join("\n", text.Split('\n').Where(line => line.StartsWith("KEY|"))));
                if (map[Shortcut.Hub] != custom || map[Shortcut.Loot].Enabled) throw new Exception("Rules did not round-trip");
                foreach (var lang in new[] { ModLanguage.Russian, ModLanguage.English, ModLanguage.Chinese })
                {
                    if (!CustomNpcCommands.TryGetDisplayName("OpenSmartHub", lang, out var label) || !label.Contains("Ctrl+Shift+K"))
                        throw new Exception("Stale radial key: " + lang);
                    foreach (var action in SquadKeymap.Actions)
                        if (string.IsNullOrWhiteSpace(SquadHotkeys.Caption(action, lang))) throw new Exception("No localized action: " + action);
                }
                SquadHotkeys.Begin(Shortcut.Bravo);
                SmartCompanionsUI.ShowMainWindow = false;
                if (SquadHotkeys.Editing.HasValue || map[Shortcut.Bravo] != map.Default(Shortcut.Bravo)) throw new Exception("Pending capture survived closing");
                UiSmokePlugin.Logger.LogInfo("[ShortcutChecks] PASS capture, conflict, panel key, clear, config, radial RU/EN/ZH, close cancel");
            }
            finally
            {
                SquadHotkeys.Cancel();
                map.Load(saved, alt, avo);
                SmartCompanionsUI.ShowMainWindow = open;
            }
        }
    }
}
