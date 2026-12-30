// The effects' fixed tables: forms, kinds, cues, cost classes
// Cost points feed the Publish budget, a warning beside the director's guard (33 ms, 1 showcase, 3 loops).
// Intensity: the wall life kit never reads it (its look is in tokens); it leaves with U-WL-EDITOR.
using System.Collections.Generic;

namespace TileStories.Services
{
    public enum EffectForm
    {
        Full,
        Calm,
        Reduced,
        Still,
    }

    public enum EffectSurface
    {
        Card,
        Wall,
        Screen,
        Mascot,
    }

    public sealed class EffectKind
    {
        public readonly string Name;
        public readonly string Title;
        public readonly string HomeId;
        public readonly EffectSurface Surface;
        public readonly string Motion;
        public readonly string DurKnob;
        public readonly IReadOnlyList<string> StrengthKnobs;

        public EffectKind(string name, string title, string homeId, EffectSurface surface, string motion, string durKnob = null,
            params string[] strengthKnobs)
        {
            Name = name;
            Title = title;
            HomeId = homeId;
            Surface = surface;
            Motion = motion;
            DurKnob = durKnob;
            StrengthKnobs = strengthKnobs;
        }
    }

    public static class EffectKinds
    {
        private const string CardId = "card.motion-and-card-effects";
        private const string LooksId = "library.media-looks";

        public const string MapLayer = "map layer";

        public static readonly IReadOnlyList<EffectKind> All = new[]
        {
            new EffectKind("entrance", "Card motions · Entrance", CardId, EffectSurface.Card, "entrance", "dur"),
            new EffectKind("transition", "Card motions · Transition", CardId, EffectSurface.Card, "transition", "dur"),
            new EffectKind("scroll", "Card motions · With the scroll", CardId, EffectSurface.Card, "scroll effect"),
            new EffectKind("emphasis", "Card motions · Emphasis", CardId, EffectSurface.Card, "ambient loop"),
            new EffectKind("self", "Card motions · By itself", CardId, EffectSurface.Card, "ambient loop"),
            new EffectKind("imported", "Card motions · Imported animation", CardId, EffectSurface.Card, "entrance"),
            new EffectKind("edge", "Card effects · Edges", CardId, EffectSurface.Card, null),
            new EffectKind("line", "Card effects · Line dividers", CardId, EffectSurface.Card, null),
            new EffectKind("light", "Card effects · Light", CardId, EffectSurface.Card, null),
            new EffectKind("moving", "Card effects · Moving", CardId, EffectSurface.Card, "ambient loop"),
            new EffectKind("point", "Marker looks · Point", "global.markers", EffectSurface.Wall, "entrance", null, "effect_strength"),
            new EffectKind("region", "Marker looks · Region", "global.markers", EffectSurface.Wall, "entrance"),
            new EffectKind("marker effect", "Marker looks · Marker effects", "global.markers", EffectSurface.Wall, "ambient loop", "dur", "strength"),
            new EffectKind("on tap", "On-tap looks", "global.on-tap", EffectSurface.Screen, "feedback"),
            new EffectKind("idle", "Idle motions", "global.on-tap", EffectSurface.Wall, "idle", null, "amp_pt", "tilt_deg"),
            new EffectKind("model on wall", "3D on the wall", LooksId, EffectSurface.Wall, "transition"),
            new EffectKind(MapLayer, "Map layer looks", LooksId, EffectSurface.Wall, "transition", "reveal_s"),
            new EffectKind("wall life", "Wall Life looks", LooksId, EffectSurface.Wall, "ambient loop", null, "strength", "amp_cm", "flow_cm"),
            new EffectKind("time of day", "Time of day looks", LooksId, EffectSurface.Wall, null),
            new EffectKind("gesture", "Mascot gestures", "guide.the-mascot", EffectSurface.Mascot, "mascot"),
        };

        public static readonly IReadOnlyList<(string Id, string Word)> Cues = new[]
        {
            ("found", "Wall found"), ("view", "In view"), ("focus", "Focus"), ("tap", "Tap"), ("card", "Card open"), ("step", "Tour step"),
            ("line", "Guide line"), ("time", "Time and date"), ("button", "Button"), ("moment", "In a moment"),
        };

        public const string CueMoment = "moment";
        public const string CueTime = "time";
        public const string CueButton = "button";

        public static readonly IReadOnlyDictionary<string, int> CostPoints = new Dictionary<string, int>
        {
            { "none", 0 }, { "light", 1 }, { "medium", 2 }, { "heavy", 4 },
        };

        public static readonly IReadOnlyDictionary<string, double> Intensity = new Dictionary<string, double>
        {
            { "soft", 0.6 }, { "normal", 1 }, { "strong", 1.4 },
        };

        public static EffectKind Find(string name)
        {
            foreach (var k in All)
                if (k.Name == name) return k;
            return null;
        }

        public static bool IsCue(string id)
        {
            foreach (var c in Cues)
                if (c.Id == id) return true;
            return false;
        }
    }
}
