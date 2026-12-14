// A new Wall Life look for an animation (MD-357, MD-362): made from the look it had, or a quiet still-at-rest one.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Media
{
    public static class NewLookRule
    {
        public const string IdPrefix = "wl_";

        public static EffectDefinition Make(IReadOnlyList<EffectDefinition> wallLooks, string fromPreset, Func<string> random = null)
        {
            var library = WallLifeLooks.Library(wallLooks ?? new List<EffectDefinition>());
            var from = library.FirstOrDefault(l => l != null && !string.IsNullOrEmpty(fromPreset) && l.id == fromPreset);
            var look = from != null
                ? JsonUtility.FromJson<EffectDefinition>(JsonUtility.ToJson(from))
                : new EffectDefinition
                {
                    kind = WallLifeLookRule.Kind, cost = "light", cue = "view",
                    calm = new LookForm { kind = LookForms.Still }, reduced = new LookForm { kind = LookForms.Still },
                };
            look.id = MediaPointRule.FreeId(library.Where(l => l != null).Select(l => l.id), IdPrefix, random);
            look.name = "Look " + ((wallLooks?.Count ?? 0) + 1);
            return look;
        }
    }
}
