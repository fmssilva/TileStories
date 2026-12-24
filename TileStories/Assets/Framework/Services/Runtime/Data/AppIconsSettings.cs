// The wall's app/icons.json: the icons' author choices (1.2.4 Icons).
// color: «Use icon colour», one cell per Style ("colour" or "line"); an empty or unknown cell = the Style's default
// (IconColourDefault). No file = every default.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    [Serializable]
    public class AppIconsSettings
    {
        public const string Colour = "colour", Line = "line", Premium = IconColourDefault.Premium, Playful = IconColourDefault.Playful;
        public static readonly ScopeField ColorField = new ScopeField("app.icons.color", ScopeDimension.Theme);

        public List<ScopeCell> color = Defaults();

        public static List<ScopeCell> Defaults() =>
            IconColourDefault.Themes.Select(t => new ScopeCell("theme:" + t, IconColourDefault.On(t) ? Colour : Line)).ToList();

        public bool ColourOn(string theme)
        {
            string v = ProfileValues.Get(color, ColorField, new ScopeOptions(theme: theme ?? ""));
            return v == Colour || v == Line ? v == Colour : IconColourDefault.On(theme);
        }
    }
}
