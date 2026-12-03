// App policy's effect records: what plays at once and the frame guard
using System;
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
