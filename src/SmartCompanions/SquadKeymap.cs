using System;
using System.Collections.Generic;
using System.Text;

namespace ZedZone.SmartCompanions
{
    // Keep persisted action IDs stable and separate from translated button captions.
    internal enum Shortcut { Hub, Sort, Loot, Ration, Rally, Move, Smoke, All, Alpha, Bravo }
    [Flags] internal enum KeyMods { None = 0, Ctrl = 1, Alt = 2, Shift = 4 }
    internal enum BindResult { Ok, InUse, Reserved, HubRequired }

    internal readonly record struct Chord(string Key, KeyMods Mods = KeyMods.None)
    {
        internal bool Enabled => Key != null;
        internal string Display => !Enabled ? "—" :
            ((Mods & KeyMods.Ctrl) != 0 ? "Ctrl+" : "") +
            ((Mods & KeyMods.Alt) != 0 ? "Alt+" : "") +
            ((Mods & KeyMods.Shift) != 0 ? "Shift+" : "") +
            (Key.StartsWith("Alpha", StringComparison.Ordinal) ? Key.Substring(5) : Key);

        // A short allowlist: no mouse or controller buttons, text submit, console,
        // Windows keys or bare modifiers. The names map to Unity KeyCode in the adapter.
        internal static readonly string[] Keys = ("A B C D E F G H I J K L M N O P Q R S T U V W X Y Z " +
            "Alpha0 Alpha1 Alpha2 Alpha3 Alpha4 Alpha5 Alpha6 Alpha7 Alpha8 Alpha9 " +
            "F1 F2 F3 F4 F5 F6 F7 F8 F9 F10 F11 F12 F13 F14 F15 " +
            "Keypad0 Keypad1 Keypad2 Keypad3 Keypad4 Keypad5 Keypad6 Keypad7 Keypad8 Keypad9 " +
            "KeypadPlus KeypadMinus KeypadMultiply KeypadDivide KeypadPeriod " +
            "UpArrow DownArrow LeftArrow RightArrow Home End Insert PageUp PageDown " +
            "Comma Period Slash Backslash Semicolon Quote Minus Equals LeftBracket RightBracket").Split(' ');

        internal bool Valid => !Enabled ? Mods == KeyMods.None :
            (Mods & ~(KeyMods.Ctrl | KeyMods.Alt | KeyMods.Shift)) == 0 &&
            !(Key == "F4" && (Mods & KeyMods.Alt) != 0) && Array.IndexOf(Keys, Key) >= 0;

        internal static bool TryParse(string text, out Chord chord)
        {
            chord = default;
            if (string.IsNullOrWhiteSpace(text) || text.Length > 40) return false;
            if (string.Equals(text.Trim(), "Off", StringComparison.OrdinalIgnoreCase)) return true;
            string[] parts = text.Split('+');
            KeyMods mods = KeyMods.None;
            for (int i = 0; i < parts.Length - 1; i++)
            {
                var bit = parts[i].Trim().ToUpperInvariant() switch
                {
                    "CTRL" => KeyMods.Ctrl, "ALT" => KeyMods.Alt, "SHIFT" => KeyMods.Shift, _ => KeyMods.None
                };
                if (bit == KeyMods.None || (mods & bit) != 0) return false;
                mods |= bit;
            }
            string key = parts[^1].Trim();
            if (key.Length == 1 && key[0] >= '0' && key[0] <= '9') key = "Alpha" + key;
            foreach (string name in Keys)
            {
                if (!name.Equals(key, StringComparison.OrdinalIgnoreCase)) continue;
                chord = new Chord(name, mods);
                return chord.Valid;
            }
            return false;
        }
    }

    internal sealed class SquadKeymap
    {
        internal static readonly Shortcut[] Actions = Enum.GetValues<Shortcut>();
        private readonly Chord?[] _custom = new Chord?[Actions.Length];
        private readonly Chord[] _effective = new Chord[Actions.Length];
        private bool _legacyAlt, _avo;
        internal Chord this[Shortcut action] => _effective[(int)action];
        internal SquadKeymap() => Resolve();

        internal Chord Default(Shortcut action) => action switch
        {
            Shortcut.Hub => new("F8"), Shortcut.Sort => new("F7"), Shortcut.Loot => new("F", KeyMods.Alt),
            Shortcut.Ration => new("F6", _legacyAlt || _avo ? KeyMods.Alt : KeyMods.None),
            Shortcut.Rally => new("F9"), Shortcut.Move => new("G", KeyMods.Alt), Shortcut.Smoke => new("H", KeyMods.Alt),
            Shortcut.All => new("Alpha1", KeyMods.Alt), Shortcut.Alpha => new("Alpha2", KeyMods.Alt),
            Shortcut.Bravo => new("Alpha3", KeyMods.Alt), _ => default
        };

        internal void SetCompatibility(bool legacyAlt, bool avo)
        {
            if (legacyAlt == _legacyAlt && avo == _avo) return;
            _legacyAlt = legacyAlt;
            _avo = avo;
            Resolve();
        }

        private bool Reserved(Chord key) => _avo && key == new Chord("F6");

        internal BindResult Assign(Shortcut action, Chord key, out Shortcut conflict)
        {
            conflict = action;
            if (!key.Valid || Reserved(key)) return BindResult.Reserved;
            if (action == Shortcut.Hub && !key.Enabled) return BindResult.HubRequired;
            foreach (var other in Actions)
            {
                if (other == action || !key.Enabled || this[other] != key) continue;
                conflict = other;
                return BindResult.InUse;
            }
            _custom[(int)action] = key;
            Resolve();
            return BindResult.Ok;
        }

        internal Shortcut? Pressed(KeyMods mods, Func<string, bool> wentDown)
        {
            foreach (var action in Actions)
            {
                Chord chord = this[action];
                if (chord.Enabled && chord.Mods == mods && wentDown(chord.Key)) return action;
            }
            return null;
        }

        internal void Reset()
        {
            Array.Clear(_custom, 0, _custom.Length);
            _legacyAlt = false;
            Resolve();
        }

        // Resolve a complete snapshot, not individual lines: reordered and swapped
        // bindings must load identically. A bad file must never make the hub unreachable.
        private void Resolve()
        {
            var used = new HashSet<Chord>();
            foreach (var action in Actions)
            {
                Chord key = _custom[(int)action] ?? Default(action);
                if (Reserved(key) || (key.Enabled && !used.Add(key)))
                {
                    key = Default(action);
                    if (!used.Add(key)) key = default;
                }
                _effective[(int)action] = key;
            }
        }

        internal void Load(IEnumerable<string> lines, bool legacyAlt, bool avo)
        {
            Array.Clear(_custom, 0, _custom.Length);
            _legacyAlt = legacyAlt;
            _avo = avo;
            foreach (string raw in lines)
            {
                if (!raw.StartsWith("KEY|", StringComparison.Ordinal)) continue;
                var parts = raw.TrimEnd().Split('|');
                if (parts.Length != 3 || !Enum.TryParse(parts[1], out Shortcut action) ||
                    !Enum.IsDefined(action) || parts[1] != action.ToString() || !Chord.TryParse(parts[2], out var key) ||
                    (action == Shortcut.Hub && !key.Enabled)) continue;
                _custom[(int)action] = key;
            }
            Resolve();
        }

        internal void AppendTo(StringBuilder sb)
        {
            foreach (var action in Actions)
                if (_custom[(int)action] is Chord key)
                    sb.AppendLine($"KEY|{action}|{(key.Enabled ? key.Display : "Off")}");
        }
    }
}
