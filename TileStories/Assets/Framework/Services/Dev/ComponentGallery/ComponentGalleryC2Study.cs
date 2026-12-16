// U-CL C2 phase 1 (AT-204): the page top bar's options, family f26, each the one 0 to 90 % gradient, on three example pages in all four looks.
// Dress wears an option on the demo's TsTopBar (gradient band, ramp, disc glow, glow line, glass island); Under lays the body under the head.
// Dev only: the glow and line colours are the option's theme cells, read on the element; a pick moves into the kit in phase 2.
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.LookKit;
using TileStories.Services;
using static TileStories.DevTools.ComponentGalleryStudy;

namespace TileStories.DevTools
{
    public static class ComponentGalleryC2Study
    {
        public const string Family = "f26", Look = "c2", GlowToken = "--ts-c2glow-drop", LineToken = "--ts-c2-glow-line";
        public const string GlowClass = "cg-c2-glow", BandClass = "cg-c2";
        public static readonly string[] Pages = { "item", "full", "settings" };

        private const string Day = ComponentGalleryStudy.Light, Night = ComponentGalleryStudy.Dark;

        private static Cell C(string style, string mode, string token, string value) => new(style, mode, token, value);

        private static readonly Cell[] PageColour =
        {
            C(Balloons, Day, "--ts-top-fade", "#F7F2E7@1"), C(Balloons, Night, "--ts-top-fade", "#10173A@1"),
        };

        private static readonly Cell[] SoftGlow =
        {
            C(Glass, Day, GlowToken, "0 0 16px 3px rgba(242,181,68,.40)"), C(Glass, Night, GlowToken, "0 0 16px 2px rgba(242,181,68,.42)"),
            C(Balloons, Day, GlowToken, "0 0 16px 3px rgba(255,177,74,.55)"), C(Balloons, Night, GlowToken, "0 0 16px 3px rgba(255,248,236,.42)"),
        };

        private static readonly Cell RowHeld = C("", "", "--ts-topbar-fade-hold", "0.6");

        private static Variant V(string key, string name, IEnumerable<Cell> cells, params (string k, string v)[] options)
        {
            var v = new Variant { Family = Family, Key = key, Name = name, Page = "", Looks = AllLooks };
            v.Cells.AddRange(cells);
            v.Options["topbar"] = Look;
            foreach (var (k, val) in options) v.Options[k] = val;
            return v;
        }

        public static readonly List<Variant> Variants = new()
        {
            V("a", "Soft veil: the page's colour held under the row, a longer ramp, a soft glow round the discs", PageColour.Concat(SoftGlow).Append(RowHeld), ("ramp", "32"), ("glow", "disc")),
            V("b", "Horizon line: the page's colour, a glowing line at the row's foot", PageColour.Concat(new[]
            {
                C(Glass, Day, LineToken, "#D9A441@0.85"), C(Glass, Night, LineToken, "#F2B544@0.75"),
                C(Balloons, Day, LineToken, "#FFB14A@0.95"), C(Balloons, Night, LineToken, "#FFF8EC@0.8"),
            }).Append(RowHeld), ("ramp", "32"), ("glow", "line")),
            V("c", "Glass island: the row in a glass capsule over a short gradient", PageColour.Concat(SoftGlow).Append(C("", "", "--ts-topbar-fade-hold", "0.3")),
                ("ramp", "24"), ("glow", "disc"), ("island", "on")),
            V("d", "Tinted: a warm tint of the page's colour, a mild gold glow", new[]
            {
                C(Glass, Day, "--ts-top-fade", "#EFE3CC@1"), C(Glass, Night, "--ts-top-fade", "#2A1E12@1"),
                C(Balloons, Day, "--ts-top-fade", "#FFE4C2@1"), C(Balloons, Night, "--ts-top-fade", "#2A1F6B@1"),
                C(Glass, Day, GlowToken, "0 0 12px 2px rgba(242,181,68,.45)"), C(Glass, Night, GlowToken, "0 0 12px 2px rgba(242,181,68,.45)"),
                C(Balloons, Day, GlowToken, "0 0 12px 2px rgba(255,177,74,.55)"), C(Balloons, Night, GlowToken, "0 0 12px 2px rgba(242,181,68,.50)"),
                RowHeld,
            }, ("ramp", "32"), ("glow", "disc")),
            V("e", "Long dissolve: held longer, a long ramp, no glow", PageColour.Append(C("", "", "--ts-topbar-fade-hold", "0.7")), ("ramp", "56"), ("glow", "off")),
            V("r", "A with every slot: lead, title, bottom line, a trail button, the other place, back", PageColour.Concat(SoftGlow).Append(RowHeld),
                ("ramp", "32"), ("glow", "disc"), ("slots", "all")),
        };

        public static List<(Variant variant, string page, string ground)> Plan()
        {
            var plan = new List<(Variant, string, string)>();
            var today = Today();
            foreach (string page in Pages) plan.Add((today, page, Ground(page)));
            foreach (var v in Variants)
                foreach (string page in v.Key == "r" ? new[] { "item" } : Pages) plan.Add((v, page, Ground(page)));
            return plan;
        }

        public static string Ground(string page) => page == "settings" ? "plain" : "camera";

        public static bool On(State study) => study != null && study.Opt("topbar", "") == Look;

        public static VisualElement Dress(TsTopBar bar, State study, string subtitle = "")
        {
            var inv = CultureInfo.InvariantCulture;
            if (study.Opt("slots", "") == "all")
            {
                bar.Subtitle = subtitle != "" ? subtitle : "Lisbon";
                bar.AddTrail(TsTopBar.Slot("heart", "m"));
            }
            else if (subtitle != "") bar.Subtitle = subtitle;
            var band = new TsPanelBar(bar, TsPanelBar.Gradient, TsPanelBar.Top) { name = "demo-topband" };
            band.AddToClassList(BandClass);
            band.style.paddingBottom = float.Parse(study.Opt("ramp", "24"), inv);
            if (study.Opt("island", "") == "on")
            {
                TsSurface.Wear(bar.Bar, "glass", "l");
                bar.Bar.style.paddingLeft = bar.Bar.style.paddingRight = 4f;
            }
            string glow = study.Opt("glow", "off");
            if (glow == "disc") bar.Query<VisualElement>(className: TsIconButton.Block + "__disc").ForEach(Glow);
            if (glow == "line") Line(bar);
            Measure(bar, study.Current != null ? study.Current.Family + study.Current.Key : "today");
            return band;
        }

        public static void Under(TsScreen screen, VisualElement stage)
        {
            var head = screen.PageHead;
            head.style.position = Position.Absolute;
            head.style.left = head.style.right = head.style.top = 0f;
            head.BringToFront();
            stage.AddToClassList(TsSurface.OverContentClass);
        }

        private static void Glow(VisualElement disc)
        {
            var glow = new TsVolume { name = "c2-glow" };
            glow.RemoveFromClassList(TsVolume.Block);
            glow.AddToClassList(GlowClass);
            disc.Insert(0, glow);
        }

        private static void Line(TsTopBar bar)
        {
            var painter = new FadePainter(new FadeOptions(null, true));
            var line = new VisualElement { name = "c2-line", pickingMode = PickingMode.Ignore };
            line.AddManipulator(painter);
            line.style.position = Position.Absolute;
            line.style.left = line.style.right = line.style.bottom = 0f;
            line.style.height = 2f;
            bar.Add(line);
            line.RegisterCallback<GeometryChangedEvent>(e =>
            {
                if (!ThemeController.TryResolverFor(line, out var theme) || !theme.TryColour(LineToken, out var ink)) return;
                var clear = ink;
                clear.a = 0f;
                float w = e.newRect.width;
                painter.Options = new FadeOptions(new List<FadeStop> { new(0f, clear), new(w * 0.3f, ink), new(w * 0.7f, ink), new(w, clear) }, true);
            });
        }

        private static void Measure(TsTopBar bar, string variant)
        {
            IVisualElementScheduledItem pending = null;
            bar.RegisterCallback<GeometryChangedEvent>(_ =>
            {
                pending?.Pause();
                pending = bar.schedule.Execute(() =>
                {
                    var inv = CultureInfo.InvariantCulture;
                    VisualElement root = bar;
                    while (root.parent != null) root = root.parent;
                    var o = root.worldBound;
                    var parts = new List<string>();
                    void Add(VisualElement e, string what, string ink)
                    {
                        var r = e.worldBound;
                        if (e.panel == null || r.width < 1f || e.resolvedStyle.display == DisplayStyle.None) return;
                        parts.Add(string.Format(inv, "{0}|{1:0.#}|{2:0.#}|{3:0.#}|{4:0.#}|{5}", what, r.x - o.x, r.y - o.y, r.width, r.height, ink));
                    }
                    Add(bar.Title, "title", "#" + ColorUtility.ToHtmlStringRGB(bar.Title.resolvedStyle.color));
                    bar.Query<TextElement>(className: TsTopBar.RootClass + "__subtitle").ForEach(l => Add(l, "subtitle", "#" + ColorUtility.ToHtmlStringRGB(l.resolvedStyle.color)));
                    bar.Query<VisualElement>(className: TsIconButton.Block + "__disc").ForEach(d => Add(d, "disc", "icon"));
                    Add(bar.parent ?? bar, "band", "none");
                    TsLog.Info(string.Format(inv, "[U-CL C2] measure {0} {1} {2} {3} root {4:0.#}x{5:0.#} :: {6}", variant, bar.GetFirstAncestorOfType<TsScreen>()?.name ?? "",
                        ThemeController.IsPlayful(bar) ? "playful" : "premium", ThemeController.IsDark(bar) ? "dark" : "light", o.width, o.height, string.Join(";", parts)));
                }).StartingIn(200);
            });
        }
    }
}
