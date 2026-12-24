// The App tab's Icons page: functions, pairs, loops, colour states.
// Every function normal and bold, its pair and its loop; then the colour states block.
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.DevTools
{
    public static class ComponentGalleryIcons
    {
        public const string RowClass = "cg-icon-row";
        public const string WordsClass = "cg-icon-row__words";
        public const string NavStrokeClass = "cg-icons--navbar";

        public static VisualElement Build(Texture2D backdrop)
        {
            var scroll = new ScrollView(ScrollViewMode.Vertical) { verticalScrollerVisibility = ScrollerVisibility.Hidden, horizontalScrollerVisibility = ScrollerVisibility.Hidden };
            scroll.AddToClassList("cg-page");
            scroll.Add(Functions());
            scroll.Add(States());
            scroll.Add(Colour());
            scroll.Add(NavStroke());
            scroll.Add(Symbols());
            return scroll;
        }

        private static VisualElement Functions()
        {
            var section = Section("Icons by function (" + TsIcons.All.Count + ") · normal, bold, pair, loop");
            foreach (var fn in TsIcons.All)
            {
                var row = new VisualElement { name = "fn-" + fn.Id };
                row.AddToClassList(RowClass);
                var icons = Strip(new TsIcon(fn.Id), new TsIcon(fn.Id) { Bold = true },
                    fn.Pair != IconPair.None ? new TsIcon(fn.Id) { On = true } : new TsIcon(""),
                    fn.Frames != null ? new TsAnimatedIcon(fn.Id) : new TsIcon(""));
                row.Add(icons);
                var words = new VisualElement();
                words.AddToClassList(WordsClass);
                words.Add(new TsText(fn.Id + (fn.Proposed ? " · proposed" : ""), "label") { Weight = fn.Proposed ? "bold" : "regular" });
                words.Add(new TsText(fn.Meaning, "caption"));
                words.Add(new TsText(Facts(fn), "small"));
                row.Add(words);
                section.Add(row);
            }
            return section;
        }

        private static string Facts(IconFunction fn)
        {
            string facts = fn.Family + " · " + fn.Drawing;
            if (fn.Pair != IconPair.None) facts += " · " + fn.Pair.ToString().ToLowerInvariant() + " pair";
            if (fn.Frames != null) facts += " · loop";
            if (fn.Mood != "") facts += " · mood " + fn.Mood;
            if (fn.SharesWith != "") facts += " · shares " + fn.SharesWith;
            return facts;
        }

        private static VisualElement States()
        {
            var section = Section("Disc states · bold only when chosen");
            section.Add(Discs(Disc(TsIcons.Media, "normal"), Disc(TsIcons.Media, "chosen", strong: true),
                Disc(TsIcons.Media, "disabled", enabled: false), Disc(TsIcons.Media, "disabled + chosen", strong: true, enabled: false)));
            section.Add(Discs(Disc(TsIcons.Cc, "toggle off"), Disc(TsIcons.Cc, "toggle on", strong: true, check: true),
                Disc(TsIcons.Play, "action"), Disc(TsIcons.Play, "action on", strong: true, check: true)));
            section.Add(Discs(Disc(TsIcons.OnTheWall, "wall"), Disc(TsIcons.OnTheWall, "wall on", strong: true, check: true),
                Disc(TsIcons.Sound, "state"), Disc(TsIcons.Sound, "muted", strong: true, check: true)));
            return section;
        }

        public static readonly string[] ColourFunctions =
        {
            TsIcons.Media, TsIcons.Story, TsIcons.About, TsIcons.Games, TsIcons.Visit, TsIcons.Search, TsIcons.Settings, TsIcons.Close, TsIcons.Offline,
        };

        public static VisualElement Colour()
        {
            var section = Section("Colour · normal, chosen, call to action, CTA + chosen, disabled (1.2.4 Use icon colour)");
            section.name = "colour";
            foreach (string fn in ColourFunctions)
            {
                string at = "colour-" + fn + "-";
                var row = Discs(Disc(fn, "normal", name: at + "normal"), Disc(fn, "chosen", strong: true, name: at + "chosen"), Disc(fn, "CTA", cta: true, name: at + "cta"),
                    Disc(fn, "CTA + chosen", strong: true, cta: true, name: at + "cta-chosen"), Disc(fn, "disabled", enabled: false, name: at + "disabled"));
                row.name = "colour-" + fn;
                section.Add(row);
            }
            section.Add(Discs(Disc(TsIcons.Guide, "Guide", cta: true, name: "colour-guide-cta"), Disc(TsIcons.Guide, "Open", strong: true, cta: true, name: "colour-guide-open"),
                Disc(TsIcons.OnTheWall, "Wall", cta: true, name: "colour-wall-cta"), new TsButton("Start the tour", "cta") { Icon = TsIcons.Guide, name = "colour-cta-words" }));
            return section;
        }

        private static TsIconButton Disc(string function, string words, bool strong = false, bool check = false, bool enabled = true, bool cta = false, string name = null)
        {
            var disc = new TsIconButton(function, "glass", "m") { Named = true, Label = words, name = name ?? "disc-" + words.Replace(' ', '-').Replace("+", "and") };
            if (cta) disc.Cta = true;
            if (check) disc.Form = ButtonStateRule.FormChecked;
            disc.Strong = strong;
            disc.SetEnabled(enabled);
            return disc;
        }

        private static VisualElement Discs(params VisualElement[] discs)
        {
            var row = new VisualElement();
            row.AddToClassList(RowClass);
            foreach (var d in discs) row.Add(d);
            return row;
        }

        private static VisualElement NavStroke()
        {
            var section = Section("Nav bar line · today (nav bar stroke) or the icon stroke (option)");
            string[] bar = { TsIcons.Explore, TsIcons.Map, TsIcons.History, TsIcons.You, TsIcons.Settings };
            var today = Strip(Icons(bar));
            today.AddToClassList(NavStrokeClass);
            today.name = "navbar-today";
            section.Add(new TsText("Today", "caption"));
            section.Add(today);
            var option = Strip(Icons(bar));
            option.name = "navbar-option";
            section.Add(new TsText("Option: the icon stroke", "caption"));
            section.Add(option);
            return section;
        }

        private static VisualElement Symbols()
        {
            var section = Section("Line symbols (" + TsIcons.Symbols.Count + ") · words and categories, not actions");
            var strip = Strip(Icons(TsIcons.Symbols));
            strip.name = "symbols";
            section.Add(strip);
            return section;
        }

        private static VisualElement[] Icons(System.Collections.Generic.IReadOnlyList<string> names)
        {
            var icons = new VisualElement[names.Count];
            for (int i = 0; i < names.Count; i++) icons[i] = new TsIcon(names[i]);
            return icons;
        }

        private static VisualElement Strip(params VisualElement[] icons)
        {
            var strip = new VisualElement();
            strip.AddToClassList("cg-icons");
            foreach (var i in icons) strip.Add(i);
            return strip;
        }

        private static VisualElement Section(string title)
        {
            var section = new VisualElement();
            section.AddToClassList("cg-section");
            section.Add(new TsText(title, "eyebrow"));
            return section;
        }
    }
}
