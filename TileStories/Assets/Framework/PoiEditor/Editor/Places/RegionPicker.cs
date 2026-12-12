using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Editor
{
    // The region picker (DC-181, DC-212): 3.3.7 Guide script › a step › Spots it names picks a picture's named detail BY NAME (never an
    // id) from the place's details, with a Play button. Built and tested here (U-DC16); the 3.3.7 steps editor hosts it when M5 builds
    // it (until then a cue's target is written in places/<id>.json).
    //   - The options: every named detail of every picture of the place's card, as the guide's show targets list them
    //     ("Gallery · picture 3 > the tower"); its path is written without the section (poi:<place>/b:<block>/m:<n>/d:<id>).
    //   - A target that no longer resolves (its detail deleted) shows first as "<the cue's word> (missing)" until another is picked.
    public static class RegionPicker
    {
        public readonly struct Option
        {
            public readonly string Path, Name;
            public Option(string path, string name) { Path = path; Name = name; }
        }

        public const string None = "(no detail yet: draw one on a picture in 3.3.6 Card)";

        // The place's named details, in the card's order
        public static List<Option> Options(WallConfigData config, IReadOnlyList<MediaRecord> media, string place)
        {
            var rows = AppShowTargets.Build(() => config?.pois, () => config?.card_settings, () => media).List(place, int.MaxValue);
            var names = new Dictionary<string, string>();
            foreach (var r in rows) names[Bare(r.Path)] = r.Name;
            var options = new List<Option>();
            foreach (var row in rows.Where(r => r.Kind == CardShowTargets.DetailKind))
            {
                string path = Bare(row.Path);
                string picture = path.Substring(0, path.LastIndexOf('/'));
                options.Add(new Option(path, (names.TryGetValue(picture, out var p) ? p + " > " : "") + row.Name));
            }
            return options;
        }

        // The label a target reads: its option's name, else "<known> (missing)" (known: the cue's word; none: "a detail")
        public static string Label(IReadOnlyList<Option> options, string target, string known)
        {
            string key = Bare(target);
            foreach (var o in options) if (o.Path == key) return o.Name;
            return RegionLookupRule.Missing(string.IsNullOrWhiteSpace(known) ? "a detail" : known);
        }

        // One thing a point can open (MD-440): its path (absolute, without a section: what is written), the label the 7.5 table gives it,
        // and its place in the menu ("<place name>/<label>"; the home place first)
        public readonly struct Target
        {
            public readonly string Path, Label, Menu;
            public Target(string path, string label, string menu) { Path = path; Label = label; Menu = menu; }
        }

        public const string NothingText = "(nothing: a label only)";
        // What a test's pick answers for «(nothing: a label only)» (a null answer is no pick)
        public const string NothingKey = "(nothing)";

        // The wall's 7.5 targets (what the guide can show) of every place with a card, the home place's first, each by name. A name's
        // «/» reads « - » (a menu path splits on it); a label that two targets of a place share is led by its parent's
        public static List<Target> Targets(WallConfigData config, IReadOnlyList<MediaRecord> media, string home)
        {
            var list = new List<Target>();
            var places = (config?.pois ?? new List<POIData>()).Where(p => p?.card?.blocks != null && p.card.blocks.Count > 0).ToList();
            string homeId = ShowTarget.Parse(home)?.FirstOrDefault().Id ?? "";
            places = places.Where(p => p.id == homeId).Concat(places.Where(p => p.id != homeId)).ToList();
            var registry = AppShowTargets.Build(() => config?.pois, () => config?.card_settings, () => media);
            foreach (var place in places)
            {
                var rows = registry.List(place.id, int.MaxValue);
                var names = rows.ToDictionary(r => r.Path, r => GuideShowRows.Label(r), StringComparer.Ordinal);
                var seen = rows.GroupBy(r => GuideShowRows.Label(r)).Where(g => g.Count() > 1).Select(g => g.Key).ToHashSet();
                string menu = Clean(MediaRecordRows.PlaceName(place));
                foreach (var row in rows)
                {
                    string label = GuideShowRows.Label(row), shown = label;
                    int cut = row.Path.LastIndexOf('/');
                    if (seen.Contains(label) && cut > 0 && names.TryGetValue(row.Path.Substring(0, cut), out var parent)) shown = parent.Trim() + " › " + label;
                    list.Add(new Target(Bare(row.Path), label, menu + "/" + Clean(shown)));
                }
            }
            return list;
        }

        private static string Clean(string name) => (name ?? "").Replace("/", " - ");

        // A path read under `home` and without its section: what a point's opens is written as and compared by
        public static string Absolute(string opens, string home) => Bare(ShowTarget.Absolute(opens, home));

        // What the closed menu reads for a point's opens: the target's label, «(nothing: a label only)», or «<word> (missing)» when it
        // is not in the list (`lead` goes in front: the warning mark)
        public static string Label(IReadOnlyList<Target> targets, string opens, string home, string lead = "")
        {
            if (string.IsNullOrWhiteSpace(opens)) return NothingText;
            string key = Absolute(opens, home);
            foreach (var t in targets ?? Array.Empty<Target>()) if (t.Path == key) return lead + t.Label;
            return lead + RegionLookupRule.Missing("a target");
        }

        // The menu button of «Opens»: the closed label, and the menu of every target (grouped by place). Returns the path picked, "" for
        // «nothing», null when nothing was picked (a menu answers on a later event; a test answers through PopupPickForTest)
        public static string Draw(string shown, string opens, string home, IReadOnlyList<Target> targets, string testLabel, float width, out Rect at)
        {
            string key = ShowTarget.Absolute(opens, home);
            if (GUILayout.Button(new GUIContent(shown, shown), EditorStyles.popup, GUILayout.Width(width), GUILayout.ExpandWidth(false)))
            {
                var menu = new GenericMenu();
                menu.AddItem(new GUIContent(NothingText), string.IsNullOrWhiteSpace(opens), () => Answer(testLabel, ""));
                foreach (var t in targets)
                {
                    string path = t.Path;
                    menu.AddItem(new GUIContent(t.Menu), Bare(key) == path, () => Answer(testLabel, path));
                }
                menu.ShowAsContext();
            }
            at = GUILayoutUtility.GetLastRect();
            var e = Event.current;
            if (e.type == EventType.Layout || e.type == EventType.Repaint) return null;
            string test = POIEditorToolWindow.PopupTestPick(testLabel);
            if (test != null) return test == NothingKey ? "" : targets.Any(t => t.Path == test) ? test : null;
            return _answers.Remove(testLabel, out var answer) ? answer : null;
        }

        // A menu's pick, held until the window's next event reads it
        private static readonly Dictionary<string, string> _answers = new Dictionary<string, string>();

        private static void Answer(string label, string path)
        {
            _answers[label] = path;
            EditorWindow.focusedWindow?.Repaint();
        }

        // A path without its section ("poi:x/s:media/b:y/m:0/d:z" -> "poi:x/b:y/m:0/d:z"): a cue names the block, not where the nav puts it
        public static string Bare(string path)
        {
            var segments = ShowTarget.Parse(path);
            return segments == null ? (path ?? "").Trim() : ShowTarget.Format(segments.Where(s => s.Prefix != ShowTarget.Section));
        }
    }
}
