using System.Text;
using ZedZone.SmartCompanions;
using static ZedZone.SmartCompanions.Shortcut;
using static ZedZone.SmartCompanions.KeyMods;

int groups = 0;
void Check(bool condition, string why)
{
    if (!condition) throw new InvalidOperationException(why);
}
void Test(string name, Action body)
{
    body(); Console.WriteLine("PASS " + name); groups++;
}
void CheckBindings(SquadKeymap map)
{
    var used = new HashSet<Chord>();
    Check(map[Hub].Enabled, "Hub cannot be disabled");
    foreach (var action in SquadKeymap.Actions)
    {
        Chord key = map[action];
        Check(key.Valid, "Invalid chord " + key.Display);
        if (!key.Enabled) continue;
        Check(used.Add(key), "Duplicate " + key.Display);
        Check(map.Pressed(key.Mods, k => k == key.Key) == action, "Wrong action " + action);
    }
}
Test("Defaults and old rules", () =>
{
    var map = new SquadKeymap();
    string[] labels = { "F8", "F7", "Alt+F", "F6", "F9", "Alt+G", "Alt+H", "Alt+1", "Alt+2", "Alt+3" };
    map.Load(new[] { "# ZED ZONE Smart Companions Saved Rules v1.4.2", "SET|UiScale|0.75" }, false, false);
    Check(SquadKeymap.Actions.Select(action => map[action].Display).SequenceEqual(labels), "defaults");
    map.SetCompatibility(true, false);
    Check(map[Ration] == new Chord("F6", Alt), "legacy alternate ration key");
    CheckBindings(map);
});
Test("Exact modifiers and one action per frame", () =>
{
    var map = new SquadKeymap();
    Check(map.Pressed(None, key => key == "F") == null, "missing Alt");
    Check(map.Pressed(Shift | Alt, key => key == "G") == null, "extra Shift");
    Check(map.Assign(Sort, new Chord("F", Ctrl), out _) == BindResult.Ok, "bind Ctrl+F");
    Check(map.Pressed(Ctrl, k => k == "F") == Sort && map.Pressed(Alt, k => k == "F") == Loot, "same key, different modifiers");
    Check(map.Pressed(None, _ => true) == Hub, "hub consumes simultaneous press");
    CheckBindings(map);
});
Test("Collision, clearing and panel recovery", () =>
{
    var map = new SquadKeymap();
    Check(map.Assign(Loot, map[Hub], out var conflict) == BindResult.InUse && conflict == Hub && map[Loot] == map.Default(Loot), "collision must not rewrite either action");
    Check(map.Assign(Hub, default, out _) == BindResult.HubRequired, "unreachable panel");
    Check(map.Assign(Alpha, default, out _) == BindResult.Ok && !map[Alpha].Enabled, "clear");
    Check(map.Pressed(Alt, k => k == "Alpha2") == null, "cleared key still active");
    map.Reset(); Check(map[Alpha] == map.Default(Alpha), "standalone reset");
});
Test("All supported keys and modifiers round-trip", () =>
{
    foreach (var name in Chord.Keys)
    for (int bits = 0; bits < 8; bits++)
    {
        var chord = new Chord(name, (KeyMods)bits);
        bool ok = Chord.TryParse(chord.Display, out var parsed);
        Check(chord.Valid == ok && (!ok || parsed == chord), "round trip " + chord.Display);
    }
    foreach (string text in new[]{ "", " ", "999", "Alt+F4", "Ctrl+Alt+F4", "F16", "LeftAlt", "Mouse0", "JoystickButton0", "Alt+Alt+N", "Ctrl++X", "Ctrl+", "A,B", "Escape", "Return", "Backspace", "Ctrl+Tab" })
        Check(!Chord.TryParse(text, out _), "accepted " + text);
});
Test("Swaps, unbound keys, edited files and reordered lines", () =>
{
    var map = new SquadKeymap();
    map.Load(new[]{"KEY|Hub|F7", "KEY|Sort|F8", "KEY|Loot| Off ", "KEY|Move|Shift+Ctrl+5", "KEY|Alpha|Off", "KEY|Ration|Ctrl+Alt+KeypadPlus"}, false, false);
    Check(map[Hub].Display == "F7" && map[Sort].Display == "F8" && !map[Alpha].Enabled && !map[Loot].Enabled && map[Move].Display == "Ctrl+Shift+5", "swap or parse");
    var sb = new StringBuilder(); map.AppendTo(sb);
    var copy = new SquadKeymap(); copy.Load(sb.ToString().Split('\n').Reverse(), false, false);
    foreach (var action in SquadKeymap.Actions) Check(map[action] == copy[action], "load " + action);
    CheckBindings(copy);
});
Test("Malformed lines cannot orphan the panel or create double actions", () =>
{
    var map = new SquadKeymap();
    map.Load(new[]{ "KEY|Hub|Off", "KEY|Sort|F8", "KEY|Alpha|F7", "KEY|All|Shift+Shift+M", "KEY|300|T", "KEY|0|J", "KEY|Move|Alt+F4", "KEY|Loot|Ctrl+Z|extra", "KEY|Smoke|Ctrl+Y" }, false, false);
    Check(map[Hub].Display=="F8" && map[Sort].Display=="F7" && map[Smoke].Display=="Ctrl+Y", "salvage good settings");
    CheckBindings(map);
});
Test("Late AVO load, unload, override and reset", () =>
{
    var map = new SquadKeymap();
    map.SetCompatibility(false, true);
    Check(map[Ration].Display == "Alt+F6" && map.Pressed(None, k => k == "F6") == null, "AVO");
    Check(map.Assign(Hub, new Chord("F6"), out _) == BindResult.Reserved, "plain F6 reserved");
    Check(map.Assign(Ration, new Chord("R", Ctrl), out _) == BindResult.Ok, "custom ration");
    map.SetCompatibility(false, false); Check(map[Ration].Display == "Ctrl+R", "custom must survive compatibility change");
    map.SetCompatibility(false, true); map.Reset(); Check(map[Ration].Display == "Alt+F6", "AVO reset");
    map.Load(new[]{ "KEY|Hub|F6", "KEY|Ration|F8" }, false, true); CheckBindings(map);
    Check(map[Hub].Display == "F8" && map[Ration].Display == "Alt+F6", "AVO recovery");
});
Test("Repeated loot orders terminate even with full or aliased queues", () =>
{
    int cursor = 0;
    Check(LootRotation.Next(Array.Empty<int>(), ref cursor, x => x) == -1, "empty");
    int[] full = { 6, 7, 6 };
    int probes = 0;
    Check(LootRotation.Next(full, ref cursor, x => { probes++; return x; }) == -1 && probes == full.Length, "one bounded pass");
    var queue = new List<int> {1,2,3,4,5}; var aliases = new[]{queue,queue};
    cursor=0; Check(LootRotation.Next(aliases, ref cursor, x => x.Count) == 0, "one free slot");
    queue.Add(6); Check(LootRotation.Next(aliases, ref cursor, x => x.Count) == -1, "shared state exhausted");
});
Test("Full packs defer to eligible workers without retries", () =>
{
    int calls = 0;
    Check(LootRotation.Eligible(2, 4, i => { calls++; return i == 1; }) == 1 && calls == 4, "find a lighter bag after wrapping");
    calls = 0;
    Check(LootRotation.Eligible(1, 3, i => { calls++; return false; }) == -1 && calls == 3, "bounded rejection");
    Check(LootRotation.Eligible(1, 3, i => true) == 1, "preserve first eligible worker");
});
Test("1 to 15 workers: arbitrary partial queues, filters and fairness", () =>
{
    var rng = new Random(330);
    for (int size=1;size<=15;size++)
    for (int run=0;run<100;run++)
    {
        var counts = Enumerable.Range(0, size).Select(_ => rng.Next(7)).ToArray();
        var free = counts.Sum(c => 6-c);
        int cursor=0, accepted=0;
        for (int stop=0;stop<200;stop++)
        {
            int start = cursor;
            int next = LootRotation.Next(counts, ref cursor, x => x);
            int expected = Enumerable.Range(0, size).Select(i => (start+i)%size).FirstOrDefault(i => counts[i]<6, -1);
            Check(next==expected, "round robin");
            if (next<0) break;
            if (stop%3==0) continue; // rejected item consumes a stop, not a queue slot
            counts[next]++; accepted++;
        }
        Check(accepted == free && counts.All(c => c == 6), "lost capacity or overbooked");
    }
});
Console.WriteLine($"{groups} groups passed");
