// The wall's app/icons.json: the icons' author choices (1.2.4 Icons).
// color: «Use icon colour» per Style ("colour" or "line"; empty = IconColourDefault). show_labels: words under the icons, off by default;
// labels: the author's word for a function over the kit's own (ic_<function> in the words). No file = every default.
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

        [Scoped(ScopeDimension.Theme)]
        public List<ScopeCell> color = Defaults();
        public bool show_labels;
        public List<IconLabel> labels = new List<IconLabel>();

        public static List<ScopeCell> Defaults() =>
            IconColourDefault.Themes.Select(t => new ScopeCell("theme:" + t, IconColourDefault.On(t) ? Colour : Line)).ToList();

        public bool ColourOn(string theme)
        {
            string v = ProfileValues.Get(color, ColorField, new ScopeOptions(theme: theme ?? ""));
            return v == Colour || v == Line ? v == Colour : IconColourDefault.On(theme);
        }

        public string LabelOf(string function) => labels?.FirstOrDefault(l => l != null && l.function == function)?.word ?? "";

        public void SetLabel(string function, string word)
        {
            labels ??= new List<IconLabel>();
            labels.RemoveAll(l => l == null || l.function == function);
            if (!string.IsNullOrEmpty(word)) labels.Add(new IconLabel { function = function, word = word });
        }

        public IEnumerable<KeyValuePair<string, string>> Labels() =>
            (labels ?? new List<IconLabel>()).Where(l => l != null).Select(l => new KeyValuePair<string, string>(l.function, l.word));
    }

    [Serializable]
    public class IconLabel
    {
        public string function = "";
        public string word = "";
    }
}
