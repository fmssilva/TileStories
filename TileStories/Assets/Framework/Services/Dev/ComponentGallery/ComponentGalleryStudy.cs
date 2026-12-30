// The look study (U-AT5): family variants as theme cells, kit options.
// Laid in memory; a harness owns its State (U-CL K10): the variant shown, its ground, the column style and the run's progress.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;
using TileStories.Services;

namespace TileStories.DevTools
{
    public static class ComponentGalleryStudy
    {
        public readonly struct Cell
        {
            public readonly string Style, Mode, Token, Value;
            public Cell(string style, string mode, string token, string value) { Style = style; Mode = mode; Token = token; Value = value; }
        }

        public sealed class Variant
        {
            public string Family, Key, Name, Page, Ground = "camera";
            public int[] Looks;
            public List<Cell> Cells = new();
            public Dictionary<string, string> Options = new();
        }

        public const string Glass = "glass", Balloons = "balloons", Light = "light", Dark = "dark", KnobCell = "knob:";
        public static readonly int[] PremiumLooks = { 0, 1 }, PlayfulLooks = { 2, 3 }, DarkLooks = { 1, 3 }, AllLooks = { 0, 1, 2, 3 };

        public sealed class State
        {
            public bool Plain { get; set; }
            public Variant Current { get; set; }
            public string Style { get; private set; } = Glass;
            public string Done { get; internal set; } = "";
            public bool Running { get; internal set; }

            public string Option(string key, string style, string fallback)
            {
                if (Current == null) return fallback;
                if (Current.Options.TryGetValue(key + "@" + style, out string own)) return own;
                return Current.Options.TryGetValue(key, out string all) ? all : fallback;
            }

            public string Opt(string key, string fallback) => Option(key, Style, fallback);

            public void UseOptions(string look) => Style = look == "playful" ? Balloons : Glass;

            public Dictionary<string, string> PartOptions() => new(ThemeController.PartOptions);
        }

        private static Cell C(string style, string mode, string token, string value) => new(style, mode, token, value);

        private static Variant V(string family, string key, string name, string page, int[] looks, string ground, Cell[] cells, params (string k, string v)[] options)
        {
            var v = new Variant { Family = family, Key = key, Name = name, Page = page, Looks = looks, Ground = ground };
            v.Cells.AddRange(cells);
            foreach (var (k, val) in options) v.Options[k] = val;
            return v;
        }

        private static readonly Cell[] None = Array.Empty<Cell>();

        public static readonly List<Variant> Variants = new()
        {
            V("f23", "a", "Ring line: today 0.06 of its side", "cardmarks", AllLooks, "plain", None),
            V("f23", "b", "Ring line: finer 0.035", "cardmarks", AllLooks, "plain", new[] { C("", "", RingMarkRule.StrokeToken, "0.035") }),
            V("f23", "c", "Ring line: bolder 0.1", "cardmarks", AllLooks, "plain", new[] { C("", "", RingMarkRule.StrokeToken, "0.1") }),
            V("f24", "a", "Reading light: today (light 62 deg, 3 px; dark 40 deg, 1 px)", "cardmarks", AllLooks, "plain", None),
            V("f24", "b", "Reading light: wider (light 120 deg, 6 px; dark 90 deg, 3 px)", "cardmarks", AllLooks, "plain", new[]
            {
                C("", Light, TsLight.SweepArcToken, "120"), C("", Light, TsLight.RimBandToken, "6px"), C("", Dark, TsLight.SweepArcToken, "90"), C("", Dark, TsLight.RimBandToken, "3px"),
            }),
            V("f24", "c", "Reading light: its family hue at 0.7 in both modes (today: light grey glass, dark hue at 0.45)", "cardmarks", AllLooks, "plain", new[] { C("", Light, TsReadingLight.SweepToken("stories"), "#EB8CAA@0.7"), C("", Dark, TsReadingLight.SweepToken("stories"), "#EB8CAA@0.7") }),
            V("f25", "a", "Wash: today's family colours (About teal, Stories brown)", "cardmarks", AllLooks, "plain", None),
            V("f25", "b", "Wash: the mockup's family colours, sampled from dc-13 (About brown #804400, Stories plum #762F5B; light looks only, no dark mockup)", "cardmarks", AllLooks, "plain", new[]
            {
                C("", Light, "--ts-family-about", "#804400"), C("", Light, "--ts-family-about-text", "#4F2C0C"),
                C("", Light, "--ts-family-stories", "#762F5B"), C("", Light, "--ts-family-stories-text", "#57203D"),
            }),
        };

        public static void Apply(ThemeAsset asset, IEnumerable<Cell> cells)
        {
            foreach (var cell in cells) Put(asset, cell);
            Drop(asset);
        }

        public static void Drop(ThemeAsset asset) => asset.ForgetResolvers();

        private static ThemeTokenSet SetOf(ThemeAsset asset, Cell cell)
        {
            if (cell.Style.StartsWith(KnobCell))
            {
                string[] ko = cell.Style.Substring(KnobCell.Length).Split('/');
                var option = asset.Knobs.FirstOrDefault(o => o.knob == ko[0] && o.option == ko[1]);
                return cell.Mode == "" ? option?.shared : option?.modes.Find(m => m.key == cell.Mode)?.tokens;
            }
            if (cell.Style == "") return cell.Mode == "" ? asset.Shared : asset.Mode(cell.Mode)?.tokens;
            var style = asset.Styles.FirstOrDefault(s => s.key == cell.Style);
            return style?.modes.Find(m => m.key == cell.Mode)?.tokens;
        }

        private static void Put(ThemeAsset asset, Cell cell)
        {
            var set = SetOf(asset, cell) ?? throw new ArgumentException("no set for " + cell.Style + "/" + cell.Mode);
            string kind = KindOf(asset, cell.Token, cell.Value);
            switch (kind)
            {
                case "shadows": Lay(set.shadows, cell.Token, ThemeShadowText.Parse(cell.Value)); break;
                case "tints": Lay(set.tints, cell.Token, float.Parse(cell.Value, CultureInfo.InvariantCulture)); break;
                case "numbers": Lay(set.numbers, cell.Token, float.Parse(cell.Value, CultureInfo.InvariantCulture)); break;
                case "lengths": Lay(set.lengths, cell.Token, new ThemeLength { value = float.Parse(cell.Value.Replace("px", ""), CultureInfo.InvariantCulture), unit = ThemeLengthUnit.Px }); break;
                default: Lay(set.colours, cell.Token, ThemeAsset.ColourOf(cell.Value)); break;
            }
        }

        private static string KindOf(ThemeAsset asset, string token, string value)
        {
            foreach (var (_, s) in Sets(asset))
            {
                if (s == null) continue;
                if (s.lengths.Any(t => t.name == token)) return "lengths";
                if (s.shadows.Any(t => t.name == token)) return "shadows";
                if (s.tints.Any(t => t.name == token)) return "tints";
                if (s.numbers.Any(t => t.name == token)) return "numbers";
                if (s.colours.Any(t => t.name == token)) return "colours";
            }
            if (value.Contains("px")) return "shadows";
            return value.StartsWith("#") || value.StartsWith("rgb") ? "colours" : "numbers";
        }

        private static IEnumerable<(string, ThemeTokenSet)> Sets(ThemeAsset asset)
        {
            yield return ("shared", asset.Shared);
            yield return ("card", asset.Card);
            foreach (var m in asset.Modes) yield return ("mode", m.tokens);
            foreach (var st in asset.Styles)
            {
                yield return ("palette", st.palette);
                yield return ("style", st.shared);
                foreach (var m in st.modes) yield return ("style-mode", m.tokens);
            }
        }

        private static void Lay<T>(List<ThemeToken<T>> list, string name, T value)
        {
            int at = list.FindIndex(t => t.name == name);
            var token = at >= 0 ? list[at] : new ThemeToken<T> { name = name };
            token.value = value;
            token.role = "";
            if (at >= 0) list[at] = token;
            else list.Add(token);
        }

        public static string FileOf(ComponentGalleryHarness.Page page, int look) =>
            page.ToString().ToLowerInvariant() + "_" + ComponentGalleryHarness.Looks[look].style + "_" + ComponentGalleryHarness.Looks[look].mode + "_phone.png";

        public static ComponentGalleryHarness.Page PageOf(string page) => page switch
        {
            "gallery" => ComponentGalleryHarness.Page.DemoV12Media1,
            "item" => ComponentGalleryHarness.Page.DemoV12Item,
            "guide" => ComponentGalleryHarness.Page.DemoV11Card,
            "media" => ComponentGalleryHarness.Page.Media,
            "full" => ComponentGalleryHarness.Page.TplFull,
            "world" => ComponentGalleryHarness.Page.DemoV12HomeBar,
            "states" => ComponentGalleryHarness.Page.States,
            "subrow" => ComponentGalleryHarness.Page.DemoV12SubRow,
            "commands" => ComponentGalleryHarness.Page.DemoV12Item,
            "timeline" => ComponentGalleryHarness.Page.Timeline,
            "v11card" => ComponentGalleryHarness.Page.DemoV11Card,
            "v11chat" => ComponentGalleryHarness.Page.DemoV11Chat,
            "cardmarks" => ComponentGalleryHarness.Page.CardMarks,
            _ => ComponentGalleryHarness.Page.DemoV12Controls,
        };

        public static IEnumerator Run(ComponentGalleryHarness harness, ThemeAsset asset, IList<(Variant variant, string page, string ground)> plan, Func<ThemeAsset, string> regenerate, string outFolder)
        {
            var study = harness.Study;
            study.Running = true;
            study.Done = "";
            string snapshot = JsonUtility.ToJson(asset);
            string evidence = Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            Directory.CreateDirectory(outFolder);
            var log = new System.Text.StringBuilder();
            try
            {
                foreach (var (variant, page, ground) in plan)
                {
                    JsonUtility.FromJsonOverwrite(snapshot, asset);
                    Apply(asset, variant.Cells);
                    regenerate(asset);
                    study.Current = variant;
                    study.Plain = ground == "plain";
                    for (int f = 0; f < 30; f++) yield return null;
                    var p = PageOf(page);
                    yield return harness.Capture(new[] { p }, null, variant.Looks, new[] { "phone" });
                    foreach (int look in variant.Looks)
                    {
                        string from = Path.Combine(evidence, FileOf(p, look));
                        string to = Path.Combine(outFolder, variant.Family + variant.Key + "_" + page + "_" + look + "_" + ground + ".png");
                        if (File.Exists(from)) { File.Copy(from, to, true); log.Append(Path.GetFileName(to)).Append(' '); }
                    }
                }
            }
            finally
            {
                study.Current = null;
                study.Plain = false;
                JsonUtility.FromJsonOverwrite(snapshot, asset);
                Drop(asset);
                regenerate(asset);
                study.Done = log.ToString();
                study.Running = false;
            }
        }
    }
}
