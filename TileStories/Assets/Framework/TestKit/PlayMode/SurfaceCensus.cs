// The surface census: each visible page box sorted V8 glass, kit-flat, by design or off.
// Verdict is pure (SurfaceCensusTests); Take walks live UI roots and writes one TSV line per box for the U-CL sweep sheets.
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Tests
{
    public static class SurfaceCensus
    {
        public const string KitV8 = "kit-v8", KitFlat = "kit-flat", ByDesign = "by-design", Off = "off";
        public const float MinArea = 300f, MinSide = 4f, MinAlpha = 0.05f;

        public struct Box
        {
            public string Name, Classes, Doc;
            public Rect Bound;
            public Color Face, Edge;
            public float EdgeWidth;
            public bool Picture, Text, VolumeShown, Hand, Glint, Kit, KitHidden;
            public int Layers;
            public string Kind;
        }

        private static readonly string[] DesignClasses =
        {
            "ts-screen", "ts-veil", "ts-message", "ts-notice", "ts-media", "ts-masked", "ts-progress", "ts-dots", "ts-status-dot", "ts-badge",
            "ts-light", "ts-comet", "ts-halo", "ts-fade", "ts-icon", "ts-type", "ts-backdrop", "ts-hills", "ts-scroll", "unity-scroller",
            "ts-live", "ts-slider__track", "ts-switch__track", "ts-sheet__grab", "ts-grabber", "ts-timeline", "ts-demo", "ts-showframe", "ts-tiles",
            "ts-choice__icon", "ts-choice__mark", "ts-itembar__thumb",
        };

        private static HashSet<string> _blocks;

        public static bool IsKit(string classes)
        {
            _blocks ??= new HashSet<string>(typeof(TsVolume).Assembly.GetTypes()
                .SelectMany(t => t.GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static))
                .Where(f => f.IsLiteral && (f.Name == "Block" || f.Name == "RootClass" || f.Name == "UssClass") && f.FieldType == typeof(string))
                .Select(f => (string)f.GetRawConstantValue()).Where(v => v != null && v.StartsWith("ts-")));
            foreach (string c in (classes ?? "").Split(' '))
            {
                int cut = c.IndexOf("__", System.StringComparison.Ordinal);
                if (cut < 0) cut = c.IndexOf("--", System.StringComparison.Ordinal);
                if (_blocks.Contains(cut < 0 ? c : c.Substring(0, cut))) return true;
            }
            return false;
        }

        public static bool Seen(Box b) =>
            b.Bound.width * b.Bound.height >= MinArea && Mathf.Min(b.Bound.width, b.Bound.height) >= MinSide && (b.Face.a > MinAlpha || (b.EdgeWidth > 0f && b.Edge.a > MinAlpha) || b.Picture || b.VolumeShown || b.Hand);

        public static string Verdict(Box b)
        {
            if (b.Glint && (b.Layers > 0 || b.Hand)) return KitV8;
            if (b.Picture || b.Text || (b.Kit && b.KitHidden)) return ByDesign;
            string cls = " " + (b.Classes ?? "") + " ";
            foreach (string d in DesignClasses)
                if (cls.Contains(" " + d + " ") || cls.Contains(" " + d + "--") || cls.Contains(" " + d + "__")) return ByDesign;
            return b.Kit ? KitFlat : Off;
        }

        public static bool Gold(Color c)
        {
            if (c.a < 0.3f) return false;
            Color.RGBToHSV(c, out float h, out float s, out float v);
            return h > 0.08f && h < 0.15f && s > 0.45f && v > 0.55f;
        }

        public static Box Read(VisualElement e, string doc)
        {
            var s = e.resolvedStyle;
            var kids = e.hierarchy.Children().ToList();
            var volume = kids.OfType<TsVolume>().FirstOrDefault();
            var bg = s.backgroundImage;
            return new Box
            {
                Name = e.name, Classes = string.Join(" ", e.GetClasses()), Doc = doc, Bound = e.worldBound,
                Face = s.backgroundColor, Edge = s.borderTopColor,
                EdgeWidth = Mathf.Max(s.borderTopWidth, s.borderBottomWidth, s.borderLeftWidth, s.borderRightWidth),
                Picture = bg.texture != null || bg.sprite != null || bg.renderTexture != null || bg.vectorImage != null || e is Image || e.GetClasses().Any(c => c.EndsWith("__picture")),
                Text = e is TextElement && s.backgroundColor.a <= MinAlpha,
                VolumeShown = volume != null && volume.resolvedStyle.display == DisplayStyle.Flex,
                Layers = volume?.LayerCount ?? 0, Kind = volume?.Kind,
                Hand = kids.OfType<TsRoughFrame>().Any(f => f.resolvedStyle.display == DisplayStyle.Flex),
                Glint = Glinted(e) || (kids.Any(k => k is TsRoughFrame) && kids.Any(k => k.layout.width >= 0.9f * e.layout.width && Glinted(k))),
                KitHidden = volume != null && volume.resolvedStyle.display == DisplayStyle.None && !string.IsNullOrEmpty(volume.Kind),
                Kit = IsKit(string.Join(" ", e.GetClasses())),
            };
        }

        private static bool Glinted(VisualElement e) => e.hierarchy.Children().OfType<TsGlint>().Any(g => g.Form() != GlintForm.None);

        private static bool Painter(VisualElement e) => e is TsVolume || e is TsGlint || e is TsRoughFrame || e is TsHalo || e is TsComet || e is TsFade;

        private static bool Visible(VisualElement e)
        {
            for (var p = e; p != null; p = p.hierarchy.parent)
            {
                var s = p.resolvedStyle;
                if (s.display == DisplayStyle.None || s.visibility == Visibility.Hidden || s.opacity < 0.05f) return false;
            }
            return true;
        }

        public static List<Box> Take(IEnumerable<(VisualElement Root, string Doc)> roots, Rect screen)
        {
            var list = new List<Box>();
            foreach (var (root, doc) in roots)
                foreach (var e in root.Query<VisualElement>().ToList())
                {
                    if (Painter(e) || !Visible(e)) continue;
                    var b = Read(e, doc);
                    if (doc == "screen" && !b.Bound.Overlaps(screen)) continue;
                    if (Seen(b)) list.Add(b);
                }
            return list;
        }

        public static IEnumerable<(VisualElement, string)> Documents()
        {
            foreach (var d in Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None))
            {
                if (d == null || !d.isActiveAndEnabled || d.rootVisualElement == null) continue;
                bool world = d.panelSettings != null && d.panelSettings.renderMode == PanelRenderMode.WorldSpace;
                yield return (d.rootVisualElement, world ? "world:" + d.name : "screen");
            }
        }

        // U-CL PROPAGATE: beside a page print, its census (<print>.tsv) and its element tree (<print>.tree: type and name per visible
        // element, painters skipped), so a before | after proves only kit swaps moved (AT-260 (1)).
        public static void Evidence(string pngPath)
        {
            string stem = pngPath.Substring(0, pngPath.Length - 4), page = Path.GetFileName(stem);
            Write(stem + ".tsv", page, "-", Take(Documents(), new Rect(0, 0, 390, 844)));
            var sb = new StringBuilder();
            foreach (var (root, doc) in Documents())
            {
                sb.Append("# ").Append(doc).Append('\n');
                Tree(root, 0, sb);
            }
            File.WriteAllText(stem + ".tree", sb.ToString());
        }

        private static void Tree(VisualElement e, int depth, StringBuilder sb)
        {
            if (Painter(e) || e.resolvedStyle.display == DisplayStyle.None) return;
            sb.Append(' ', depth * 2).Append(e.GetType().Name);
            if (!string.IsNullOrEmpty(e.name)) sb.Append(' ').Append(e.name);
            if (e is TextElement t && !string.IsNullOrEmpty(t.text)) sb.Append(" \"").Append(t.text.Length > 24 ? t.text.Substring(0, 24) : t.text).Append('"');
            sb.Append('\n');
            foreach (var k in e.hierarchy.Children()) Tree(k, depth + 1, sb);
        }

        public static void Write(string path, string page, string look, List<Box> boxes)
        {
            var inv = CultureInfo.InvariantCulture;
            var sb = new StringBuilder("page\tlook\tverdict\tdoc\tname\tclasses\tx\ty\tw\th\tface\tedge\tedgew\tkind\tlayers\thand\tglint\tgold\n");
            foreach (var b in boxes)
                sb.Append(string.Join("\t", page, look, Verdict(b), b.Doc, b.Name, b.Classes,
                    b.Bound.x.ToString("0", inv), b.Bound.y.ToString("0", inv), b.Bound.width.ToString("0", inv), b.Bound.height.ToString("0", inv),
                    "#" + ColorUtility.ToHtmlStringRGBA(b.Face), "#" + ColorUtility.ToHtmlStringRGBA(b.Edge), b.EdgeWidth.ToString("0.#", inv),
                    b.Kind ?? "-", b.Layers, b.Hand ? 1 : 0, b.Glint ? 1 : 0, Gold(b.Face) || Gold(b.Edge) ? 1 : 0)).Append('\n');
            File.WriteAllText(path, sb.ToString());
        }
    }
}
