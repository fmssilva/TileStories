using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

namespace TileStories.Services
{
    // The address of anything showable (DC-211): a text path of segments "<prefix>:<id>" joined by "/", root first, plus an optional
    // last "@x,y,w,h" (invariant numbers 0-1 of the parent node's rect). Example: poi:paco/s:media/b:b_gal/m:2/d:torreao.
    // Prefixes (each owned by the domain that registers its resolver in ShowTargetRegistry):
    //   poi: a place (Card) · s: a card section (its family key) · b: a block (its key) · w: a wall target (Wall, U-DC11) · r: a story row
    //   m: a media item (Media, MD-411/425): a record's id under a place or the wall, a picture's index from 0 under a block
    //   d: a point on a picture or in time (Media: a record's regions) · p: a point of a 3D or a 360 (Media)
    // Ids are keys, never names (a renamed block keeps its path). Pure.
    public static class ShowTarget
    {
        public const string Place = "poi", Section = "s", Block = "b", Media = "m", Detail = "d", Row = "r", Point = "p", Wall = "w";
        // The guide's show action (GuideActions registers it; the card's show_block / show_media run it) and its arguments
        public const string Action = "show", TargetArg = "target", SaysArg = "says";

        // The segment of a live rectangle inside its parent ("@x,y,w,h")
        public const string Area = "@";

        // The prefixes a path may start with (every other one sits under a root)
        public static readonly IReadOnlyList<string> Roots = new[] { Place, Wall };

        // Who registers a prefix no resolver holds yet (the registry's error names it)
        public static readonly IReadOnlyDictionary<string, string> Owners = new Dictionary<string, string>
        {
            [Place] = "the Card domain", [Section] = "the Card domain", [Block] = "the Card domain", [Media] = "the Media domain",
            [Detail] = "the Media domain", [Row] = "the Stories domain", [Point] = "the Media domain", [Wall] = "the Wall domain",
        };

        public readonly struct Segment
        {
            public readonly string Prefix, Id;
            // The area of an "@" segment (0-1 of the parent's rect)
            public readonly Rect Rect;
            public bool IsArea => Prefix == Area;

            public Segment(string prefix, string id) { Prefix = prefix ?? ""; Id = id ?? ""; Rect = default; }
            public Segment(Rect rect) { Prefix = Area; Id = AreaText(rect); Rect = rect; }

            public override string ToString() => IsArea ? Id : Prefix + ":" + Id;
        }

        // The segments of a path, root first; null with the reason when it is not one
        public static List<Segment> Parse(string path, out string error)
        {
            error = "";
            var segments = new List<Segment>();
            if (string.IsNullOrWhiteSpace(path)) { error = "an empty path"; return null; }
            var parts = path.Trim().Split('/');
            for (int i = 0; i < parts.Length; i++)
            {
                string part = parts[i].Trim();
                if (part.StartsWith(Area))
                {
                    if (i != parts.Length - 1) { error = "\"" + part + "\" must be the path's last segment"; return null; }
                    if (!TryArea(part.Substring(1), out var rect)) { error = "\"" + part + "\" is no area (@x,y,w,h, each 0-1)"; return null; }
                    segments.Add(new Segment(rect));
                    continue;
                }
                int colon = part.IndexOf(':');
                if (colon <= 0 || colon == part.Length - 1) { error = "\"" + part + "\" is no segment (prefix:id)"; return null; }
                string prefix = part.Substring(0, colon);
                for (int c = 0; c < prefix.Length; c++)
                    if (prefix[c] < 'a' || prefix[c] > 'z') { error = "\"" + prefix + "\" is no prefix (a-z)"; return null; }
                segments.Add(new Segment(prefix, part.Substring(colon + 1)));
            }
            return segments;
        }

        public static List<Segment> Parse(string path) => Parse(path, out _);

        // The path of these segments (Parse's inverse)
        public static string Format(IEnumerable<Segment> segments)
        {
            var sb = new StringBuilder();
            foreach (var s in segments)
            {
                if (sb.Length > 0) sb.Append('/');
                sb.Append(s.ToString());
            }
            return sb.ToString();
        }

        // A child's path: the parent's plus "<prefix>:<id>"
        public static string Child(string parent, string prefix, string id) =>
            (string.IsNullOrEmpty(parent) ? "" : parent + "/") + prefix + ":" + id;

        // A child area's path: the parent's plus "@x,y,w,h"
        public static string ChildArea(string parent, Rect rect) => (string.IsNullOrEmpty(parent) ? "" : parent + "/") + AreaText(rect);

        // "@x,y,w,h" with invariant numbers (a PT device writes commas)
        public static string AreaText(Rect r) =>
            Area + string.Join(",", N(r.x), N(r.y), N(r.width), N(r.height));

        // The full path of a guide step's old ref (GuideStep.ref, the Lab's agTargets): "hero" (or none) = the place, "b:x" / "r:y" = under
        // it, "story" = its Stories section, a full path stays as it is
        public static string Relative(string legacyRef, string place)
        {
            string r = (legacyRef ?? "").Trim();
            string root = Place + ":" + (place ?? "");
            if (r == "" || r == "hero") return root;
            if (r == "story") return Child(root, Section, "stories");
            foreach (string prefix in Roots)
                if (r.StartsWith(prefix + ":")) return r;
            return root + "/" + r;
        }

        // A path read under `here`'s root when it does not start with one ("b:x" on the card in view → poi:<place>/b:x); a path that
        // starts with a root, or with nothing to read it under, stays as it is (the registry's Resolve and the links' backlinks read it)
        public static string Absolute(string path, string here)
        {
            var segments = Parse(path);
            if (segments == null || segments.Count == 0 || IsRoot(segments[0].Prefix)) return (path ?? "").Trim();
            var root = Parse(here);
            if (root == null || root.Count == 0 || !IsRoot(root[0].Prefix)) return (path ?? "").Trim();
            segments.Insert(0, root[0]);
            return Format(segments);
        }

        // Whether a prefix starts a path
        public static bool IsRoot(string prefix)
        {
            foreach (string r in Roots)
                if (r == prefix) return true;
            return false;
        }

        private static bool TryArea(string words, out Rect rect)
        {
            rect = default;
            var n = words.Split(',');
            if (n.Length != 4) return false;
            var v = new float[4];
            for (int i = 0; i < 4; i++)
                if (!float.TryParse(n[i].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out v[i]) || v[i] < 0f || v[i] > 1f) return false;
            if (v[2] <= 0f || v[3] <= 0f) return false;
            rect = new Rect(v[0], v[1], v[2], v[3]);
            return true;
        }

        private static string N(float v) => v.ToString("0.####", CultureInfo.InvariantCulture);
    }
}
