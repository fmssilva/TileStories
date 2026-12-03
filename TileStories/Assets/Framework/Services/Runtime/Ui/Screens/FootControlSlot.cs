using System;

namespace TileStories.Services
{
    // One control that may stand in the main screen's foot slot (_6.0 §2: the foot control slot, Services.Ui; the Lab's WH_CONTROLS and
    // D.wall.time.rules.oneControl): its key, its Editor name and its owner. WallTime registers the time control ("time"), Geo the city
    // bar ("city"), Find the loupe ("loupe"); a domain with no registered key cannot put a control there.
    public sealed class FootControlDef
    {
        public readonly string Key;
        public readonly string Name;
        public readonly string Owner;

        public FootControlDef(string key, string name, string owner = "")
        {
            Key = key ?? "";
            Name = name ?? "";
            Owner = owner ?? "";
        }
    }

    public sealed class FootControlRegistry : KeyedRegistry<FootControlDef>
    {
        public FootControlRegistry() : base("foot controls", d => d.Key, d => d.Name) { }
    }

    // The slot now: the control open ("" none) and whether a scene holds it (a journey's time control stays through a screen change)
    public sealed class FootSlotState
    {
        public string Open = "";
        public bool HeldByScene;
    }

    // The main screen's foot control slot: one control at a time.
    // One control on screen (the Lab's time-control.js tcShow, map-layers.js mlOpen, time-loupe.js tlOpen; "the one opening takes the
    // other's place": two controls of the same clock compete for the visitor's eye and thumb). Decided for Unity: the newest open wins
    // for all three (the Lab keeps the loupe beside the city bar, and the time control beside the loupe: PORT_MAP §23.5); no priority, a
    // visitor's tap is never refused. Leaving the wall's home (another screen, or the card open) closes the control unless a scene holds
    // it. What comes back after (the time control when a card closes away from home) is its owner's rule (WallTime, M4). Pure.
    public static class FootControlSlot
    {
        // Open a control: the one standing there leaves (returned; "" when the slot was free or held the same control)
        public static string Open(FootSlotState s, string key, FootControlRegistry registry, bool byScene = false)
        {
            if (s == null) throw new ArgumentNullException(nameof(s));
            if (registry?.Find(key) == null) throw new ArgumentException("foot slot: \"" + key + "\" is not a registered control");
            string closed = s.Open != "" && s.Open != key ? s.Open : "";
            s.Open = key;
            s.HeldByScene = byScene;
            return closed;
        }

        // Close a control (its Done, ⌂, a game's end): false when it was not the one open
        public static bool Close(FootSlotState s, string key)
        {
            if (s == null || s.Open == "" || s.Open != key) return false;
            s.Open = "";
            s.HeldByScene = false;
            return true;
        }

        // The router changed: off the wall's home (another screen, or the card open) the control leaves, unless a scene holds it
        public static string ScreenChanged(FootSlotState s, bool onWallHome)
        {
            if (s == null || s.Open == "" || onWallHome || s.HeldByScene) return "";
            string closed = s.Open;
            s.Open = "";
            return closed;
        }

        // The wall's home: the main screen with the card closed (the Lab's ui.view === "main" && ui.stop === "closed")
        public static bool OnWallHome(string view, string stop) => view == "main" && stop == "closed";
    }
}
