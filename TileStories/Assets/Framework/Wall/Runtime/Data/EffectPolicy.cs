// App policy's effect records: what plays at once and the frame guard
using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Data
{
    [Serializable]
    public class EffectPolicy
    {
        public int showcase = 1;
        public int loops = 3;
        public string tour = "dim";
        public EffectGuardPolicy guard = new();
        public DeviceTierPolicy tiers = new();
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

    [Serializable]
    public class WallLifeTierForms
    {
        public string low = "full";
        public string mid = "full";
        public string high = "full";
    }

    [Serializable]
    public class EffectGuardPolicy
    {
        public float budget_ms = 33;
        public float over_s = 2;
        public float back_s = 10;
    }
}
