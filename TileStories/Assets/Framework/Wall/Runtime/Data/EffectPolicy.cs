// App policy's effect records: what plays at once and the frame guard
using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Data
{
    // App policy's "What plays at once" (Editor node 1.5 app.policy.what-plays-at-once; the Lab's D.app.effectPolicy): showcase moments
    // at once, Wall Life loops in view, and the wall during a tour ("dim": the told place in the spotlight; "asis"). A wall may only
    // be quieter (1.5's help): its own quieter overrides are 3.1.1's, later. The frame guard (1.2.5): EffectGuardRule.
    [Serializable]
    public class EffectPolicy
    {
        public int showcase = 1;
        public int loops = 3;
        public string tour = "dim";
        public EffectGuardPolicy guard = new();
        // how effects adapt to the phone: Services' DeviceTierPolicy (the M2 Services kit, _6.8 part 5: Services owns the device tier)
        public DeviceTierPolicy tiers = new();
        // Wall Life's seven kinds and each one's form on a Low, Mid and High phone (Library > 5.2 > Wall Life looks > The seven kinds;
        // the Lab's D.effects.lifeKinds, round L3f; WallLifeLookRule.TierForm)
        public List<WallLifeKindRecord> life_kinds = new()
        {
            new WallLifeKindRecord("repaint", "Repaint", "region", "reveal", "still", "full", "full"),
            new WallLifeKindRecord("flat", "Flat animation", "region", "loop", "still", "full", "full"),
            new WallLifeKindRecord("hinged", "Hinged piece", "region", "focus", "still", "full", "full"),
            new WallLifeKindRecord("agent", "Agent on a path", "path", "every", "off", "full", "full"),
            new WallLifeKindRecord("particles", "Particles", "band", "every", "off", "still", "full"),
            new WallLifeKindRecord("glow", "Glowing points", "points", "stand", "still", "full", "full"),
            new WallLifeKindRecord("guest", "Screen guest", "edge", "every", "full", "full", "full"),
        };
    }

    // One Wall Life kind (its part, the template that draws it): where it stands ("region" | "path" | "band" | "points" | "edge"),
    // when it plays ("reveal" | "loop" | "focus" | "every" | "stand"), its form per phone tier. Its name and where / when are fixed
    // (read only in the Editor); the tiers are edited
    [Serializable]
    public class WallLifeKindRecord
    {
        public string part = "";
        public string name = "";
        public string where = "";
        public string when = "";
        public WallLifeTierForms tiers = new();

        public WallLifeKindRecord() { }

        public WallLifeKindRecord(string part, string name, string where, string when, string low, string mid, string high)
        {
            this.part = part;
            this.name = name;
            this.where = where;
            this.when = when;
            tiers = new WallLifeTierForms { low = low, mid = mid, high = high };
        }
    }

    // A kind's form on each phone tier: "full" | "still" | "off"
    [Serializable]
    public class WallLifeTierForms
    {
        public string low = "full";
        public string mid = "full";
        public string high = "full";
    }

    // The frame guard's numbers (App > 1.2.5 > Frame guard; the Lab's D.app.effectPolicy.guard, round L2b): over budget_ms for over_s,
    // the loops drop one form; back_s under it, they all come back. PROPOSED until the Thursday device sessions measure them.
    [Serializable]
    public class EffectGuardPolicy
    {
        public float budget_ms = 33;
        public float over_s = 2;
        public float back_s = 10;
    }
}
