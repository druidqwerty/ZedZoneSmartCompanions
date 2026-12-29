using UnityEngine;

namespace ZedZone.SmartCompanions
{
    public static partial class SmartCompanionsUI
    {
        private const int BindingsTab = 5;
        private static bool _confirmKeysReset;

        private static void ExitKeyEditor()
        {
            SquadHotkeys.Cancel();
            _confirmKeysReset = false;
            if (_activeTab == BindingsTab) _activeTab = 3;
        }

        private static GUIContent OrderCaption(string title, Shortcut action, float width)
        {
            string full = title + SquadHotkeys.Hint(action);
            var label = UiTip(full, full);
            if (_btnStyle.CalcSize(label).x > width - 4f) return UiTip(title, full);
            return label;
        }

        private static void DrawKeyEditor(Rect area, ModLanguage lang)
        {
            float x = area.x + 12f, y = area.y + 8f, w = area.width - 24f;
            GUI.Box(area, GUIContent.none, _boxStyle);
            GUI.Label(new Rect(x, y, w - 235f, 30f), CompanionConfigStore.L(lang,
                "Горячие клавиши", "Keyboard shortcuts", "快捷键"), _headerStyle);
            if (GUI.Button(new Rect(x + w - 222f, y, 222f, 30f), CompanionConfigStore.L(lang,
                "Назад к настройкам", "Back to settings", "返回设置"), _btnStyle))
            {
                ExitKeyEditor();
                return;
            }
            y += 42f;
            GUI.Label(new Rect(x, y, w, 44f), CompanionConfigStore.L(lang,
                "Нажмите на сочетание, затем на нужную клавишу. Можно удерживать Ctrl, Alt и Shift.\nEsc — отмена, Backspace или Delete — убрать назначение. Клавиша панели обязательна.",
                "Click a shortcut, then press a key. You can hold Ctrl, Alt and Shift.\nEsc cancels. Backspace or Delete clears a shortcut. The panel must keep a key.",
                "点击按键后，按下新键。可同时按住 Ctrl、Alt 和 Shift。\n按 Esc 取消，按 Backspace 或 Delete 清除绑定。队伍面板必须保留一个快捷键。"), _labelStyle);
            y += 52f;
            float columnW = (w - 14f) * 0.5f;
            for (int i = 0; i < SquadKeymap.Actions.Length; i++)
            {
                Shortcut action = SquadKeymap.Actions[i];
                bool listening = SquadHotkeys.Editing == action;
                float left = x + (i / 5) * (columnW + 14f), top = y + (i % 5) * 60f;
                GUI.Box(new Rect(left, top, columnW, 54f), GUIContent.none, _winStyle);
                GUI.Label(new Rect(left + 10f, top + 4f, columnW - 221f, 46f), SquadHotkeys.Caption(action, lang), _subHeaderStyle);
                string key = listening ? CompanionConfigStore.L(lang, "Нажмите клавишу…", "Press a key…", "请按键…")
                    : SquadHotkeys.Map[action].Enabled ? SquadHotkeys.Label(action) : CompanionConfigStore.L(lang, "Не назначено", "Unbound", "未绑定");
                string tip = listening ? "" : CompanionConfigStore.L(lang, "По умолчанию: ", "Default: ", "默认：") + SquadHotkeys.Map.Default(action).Display;
                if (GUI.Button(new Rect(left + columnW - 206f, top + 8f, 198f, 38f), UiTip(key, tip),
                    listening ? _catOnStyle : _btnStyle))
                {
                    _confirmKeysReset = false;
                    if (listening) SquadHotkeys.Cancel();
                    else SquadHotkeys.Begin(action);
                }
            }
            y += 302f;
            GUI.Label(new Rect(x + 4f, y, w - 8f, 32f), SquadHotkeys.Notice.Length > 0 ? SquadHotkeys.Notice :
                CompanionConfigStore.IsAvoExpandedLoaded()
                    ? CompanionConfigStore.L(lang, "AVO Expanded: F6 занята, паёк по умолчанию — Alt+F6.", "AVO Expanded reserves F6. Rations default to Alt+F6.", "AVO Expanded 占用了 F6，口粮默认使用 Alt+F6。")
                    : CompanionConfigStore.L(lang, "Изменения действуют сразу. Клавиши игры и других модов не меняются.", "Changes apply immediately. Game and other mods’ controls stay unchanged.", "更改立即生效，不会改变游戏或其他模组的按键。"), _labelStyle);
            y += 42f;
            if (GUI.Button(new Rect(x, y, 286f, 34f), _confirmKeysReset
                ? CompanionConfigStore.L(lang, "Подтвердить сброс клавиш", "Confirm shortcut reset", "确认恢复默认快捷键")
                : CompanionConfigStore.L(lang, "Сбросить только клавиши", "Reset shortcuts only", "仅恢复默认快捷键"), _btnStyle))
            {
                SquadHotkeys.Cancel();
                if (_confirmKeysReset)
                {
                    CompanionConfigStore.RequireAltForRationHotkey = false;
                    SquadHotkeys.Map.Reset();
                    CompanionConfigStore.Save();
                }
                _confirmKeysReset = !_confirmKeysReset;
            }
            if (_confirmKeysReset && GUI.Button(new Rect(x + 294f, y, 150f, 34f),
                CompanionConfigStore.L(lang, "Отмена", "Cancel", "取消"), _btnStyle)) _confirmKeysReset = false;
        }
    }
}
