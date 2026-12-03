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
        // The Audience dimension's options, in the cells' order. The framework's defaults: Expert, then Fun (a wall's file that
        // holds the key replaces the whole list; a list equal to this one is not written)
        public List<AudienceDefinition> audiences = new List<AudienceDefinition>
        {
            new AudienceDefinition { id = "expert", age_band = "12+" },
            new AudienceDefinition
            {
                id = "fun", age_band = "7-11", mascot_life = "lively",
                traits = new AudienceTraits { play_first = true, plain_time = true, distance = AudienceTraits.Steps, rewards = AudienceTraits.Stamps },
            },
        };
        // The Depth dimension's options, the shortest first (quick, normal, deep; the Lab keys Normal as classic: ProfileValues.FromLab)
        public List<DepthDefinition> depths = new List<DepthDefinition>
        {
            new DepthDefinition { id = "quick", places = 2, traits = new DepthTraits { asides = false, scenes = DepthTraits.Region } },
            new DepthDefinition { id = "normal" },
            new DepthDefinition { id = "deep" },
        };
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
        public AudienceTraits traits = new AudienceTraits();
    }

    // An audience's traits, content only: behaviour reads a trait, never the audience's id, so a third audience needs no code
    [Serializable]
    public class AudienceTraits
    {
        public const string Metres = "metres", Steps = "steps", Score = "score", Stamps = "stamps";

        // A game is offered before the story
        public bool play_first;
        // Time in plain words ("long ago") instead of years
        public bool plain_time;
        // Distances in metres | steps
        public string distance = Metres;
        // Rewards as a score | stamps
        public string rewards = Score;
    }

    // One Depth level. What it tells is the items' importance (ShownRule.DepthLevels), its time the real sum
    [Serializable]
    public class DepthDefinition
    {
        public string id = "";
        // The highest hierarchy rank its places go to (0 = every level)
        public int places;
        public DepthTraits traits = new DepthTraits();
    }

    // A Depth level's traits, content only: behaviour reads a trait, never the level's id
    [Serializable]
    public class DepthTraits
    {
        public const string Wall = "wall", Region = "region";

        // A story tells its callback and its end's question
        public bool asides = true;
        // A wall scene plays on the whole wall | its place's region
        public string scenes = Wall;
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
