using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    // App > 1.1 Profiles, the file Apps/<Wall>/Data/app/profiles.json (app.schema.json "app.profiles"; the Lab's D.app.audiences,
    // D.app.times, D.app.depth, D.app.defaultAudience, D.app.defaultLength). Definition rows, never scoped by the bar. The host turns
    // it into ScopeDimensions (the Audience and Length options) and a ProfileContext; no rule reads this record (README section 1).
    [Serializable]
    public class ProfilesDefinition
    {
        public string format = "app.profiles";
        public int version = 1;
        // The Audience dimension's options, in the cells' order (Expert, then Fun)
        public List<AudienceDefinition> audiences = new List<AudienceDefinition>();
        // The Depth dimension's options, the shortest first (quick, normal, deep; the Lab keys Normal as classic: ProfileValues.FromLab)
        public List<DepthDefinition> depths = new List<DepthDefinition>();
        // What every Depth prepares beyond what it shows (call 147 a)
        public DepthPrepared depth = new DepthPrepared();
        // The visitor's defaults (the style and the mode are the theme's, the language the wall's Opens in)
        public string default_audience = "expert";
        public string default_length = "normal";
    }

    // One audience: content only (call 37 a: never a design value, never a style or a Depth). Its visitor name is the word table's
    // aud_<id> (Language cells)
    [Serializable]
    public class AudienceDefinition
    {
        public string id = "";
        // "12+", "7-11"
        public string age_band = "";
        // The mascot's liveliness for this audience; "" = the guide's own (Guide > the mascot > Liveliness)
        public string mascot_life = "";
    }

    // One Depth level. What it tells is the items' importance (ShownRule.DepthLevels), its time the real sum
    [Serializable]
    public class DepthDefinition
    {
        public string id = "";
        // The highest hierarchy rank its places go to (0 = every level)
        public int places;
    }

    [Serializable]
    public class DepthPrepared
    {
        // Prepared places: one more hierarchy level, shown as quieter markers with no name
        public int extra_levels = 1;
        // Prepared importances: two more, one tap away on a card
        public int extra_imp = 2;
    }
}
