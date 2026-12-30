// Wall Life's records: the wall's looks and uses (wall-life.json)
// A look's knobs are {key, value} cells; a use = look x placement x cue; a place's uses are its places/<id>.json on_wall.
// A timed scene is a moment (named uses in seconds, read by a pure rule), never a Timeline asset.
using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Data
{
    [Serializable]
    public class WallLifeDocument
    {
        public string format = "wall-life";
        public int version = 1;
        public List<EffectDefinition> looks = new();
        public List<EffectUse> uses = new();

        public int budget = 25;
    }

    [Serializable]
    public class EffectDefinition
    {
        public string id = "";
        public string name = "";
        public string kind = "";
        public string motion = "";

        [Scoped(ScopeKind.Design)]
        public List<ScopeCell> knobs = new();
        public LookForm calm = new();
        public LookForm reduced = new();
        public string still = "";
        public string cost = "";
        public string cue = "";
    }

    [Serializable]
    public class LookForm
    {
        public string kind = "";
        [Scoped(ScopeKind.Design)]
        public List<ScopeCell> changes = new();
    }

    public static class LookForms
    {
        public const string Same = "same";
        public const string Still = "still";
        public const string Changes = "changes";
    }

    [Serializable]
    public class EffectUse
    {
        public string id = "";
        public string name = "";
        public string look = "";
        public string intensity = "";
        public string media = "";

        public EffectPlacement placement = new();

        public string cue = "";

        public List<TimeTag> when = new();

        public bool points;
    }

    [Serializable]
    public class EffectPlacement
    {
        public string anchor = "";
        public string block = "";

        public List<float> box = new();
        public List<WallKnot> path = new();
        public float height_cm;
    }
}
