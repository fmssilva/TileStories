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

        // Draw the picker on a row: the popup and the Play button; returns the target (changed only by a pick)
        public static string Draw(string label, string target, string known, IReadOnlyList<Option> options, Action<string> play, bool canPlay)
        {
            var list = options.ToList();
            string key = Bare(target);
            int at = list.FindIndex(o => o.Path == key);
            var shown = list.Select(o => o.Name).ToList();
            if (at < 0 && !string.IsNullOrWhiteSpace(target)) { shown.Insert(0, Label(list, target, known)); at = 0; }
            else if (at < 0) { shown.Insert(0, list.Count == 0 ? None : "(pick a detail)"); at = 0; }
            int offset = shown.Count - list.Count;
            string result = target;
            using (new EditorGUILayout.HorizontalScope())
            {
                int picked = EditorGUILayout.Popup(label, at, shown.ToArray());
                if (picked != at && picked >= offset) result = list[picked - offset].Path;
                using (new EditorGUI.DisabledScope(!canPlay || at < offset))
                    if (GUILayout.Button(EditorGUIUtility.TrIconContent("PlayButton", canPlay ? RegionDrawer.PlayTip : RegionDrawer.PlayNeedsPlayMode),
                            EditorStyles.miniButton, GUILayout.Width(28f)))
                        play?.Invoke(result);
            }
            return result;
        }

        // A path without its section ("poi:x/s:media/b:y/m:0/d:z" -> "poi:x/b:y/m:0/d:z"): a cue names the block, not where the nav puts it
        public static string Bare(string path)
        {
            var segments = ShowTarget.Parse(path);
            return segments == null ? (path ?? "").Trim() : ShowTarget.Format(segments.Where(s => s.Prefix != ShowTarget.Section));
        }
    }
}
