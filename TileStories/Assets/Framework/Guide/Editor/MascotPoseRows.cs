using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Guide;
using TileStories.Wall;

namespace TileStories.Editor
{
    // Guide > 7.1.1 Who and look > Poses (DC-198; dc3 DC6 §8): the mascot's contract, one line per pose in the contract's order, edited
    // in place: the pose's name (Idle marked required) · its clip (the model's clips; "same name" fills itself, zero clicks when the
    // names match) · its still picture · ▶ (the pose's still on the Game view's figure, Play Mode) · its state in words (Ready, or what
    // the visitor sees instead). Each pick is one Undo step into guide.json mascot.catalog[] (a line equal to the same-name rule is
    // dropped). The model's clips and bones are read from its file (its glb's own lists). The poses it lacks are also 9.7's warnings
    // (never a block).
    public static class MascotPoseRows
    {
        public const string PosesRow = "guide.the-mascot.who-and-look.poses";
        public const string PlayTip = "Show this pose on the Game view's figure";
        public const string PlayNeedsPlayMode = "Press Play first: the Game view shows the pose on the guide's figure";
        public const string PreviewName = "mascot-pose-preview";
        private const float NameWidth = 118f, PickWidth = 112f, PlayWidth = 26f, PreviewSeconds = 4f;
        private const string Clip = "clip", Picture = "picture";

        // Test seams: a pick per (pose, column) on any event but Layout and Repaint (a popup's menu cannot be clicked from a test); each
        // pose's ▶ rect in GUI space; whether ▶ may play and what it does (Play Mode, the Game view)
        internal static Func<string, string, string> PickForTest;
        internal static Action<string, Rect> RectProbe;
        internal static Func<bool> CanPlay = () => Application.isPlaying;
        internal static Action<string> Play = ShowOnGameView;

        private static (string Path, DateTime At, MascotModel Model) _model;
        // The catalog line of the mascot last drawn (▶ shows its pose as the wall's data says)
        private static MascotPoses _entry;

        [EditorRow(PosesRow)]
        private static void DrawPoses(EditorPartContext ctx, EditorIndex.Row row)
        {
            var guide = ctx?.Documents?.Config?.guide;
            if (guide == null)
            {
                EditorRowDrawers.Passive(row, "Open a wall to see its mascot's poses.");
                return;
            }
            var mascot = MascotProfile.Current;
            var model = Model(mascot);
            _entry = MascotProfile.Entry(guide.mascot, mascot);
            var sources = MascotProfile.Sources(mascot, _entry, model);
            POIEditorToolWindow.DrawReadOnlyField("Mascot", Head(mascot, model, sources), row.Help);
            DrawHeader();
            foreach (var pose in MascotContract.Poses) DrawPose(ctx, guide, mascot, model, sources, pose);
        }

        // "The explorer, 12 clips, 3 stills: 13 of 15 poses"
        public static string Head(Mascot mascot, MascotModel model, MascotSources sources) =>
            mascot.EditorName + ", " + (model == null ? "no 3D model" : model.Clips.Count + " clips") + ", " + mascot.Stills.Count + " stills: "
            + sources.Poses().Count + " of " + MascotContract.Poses.Count + " poses";

        private static void DrawHeader()
        {
            POIEditorToolWindow.DrawEditorRow(out _, out _);
            GUILayout.Label("Pose", EditorStyles.miniBoldLabel, GUILayout.Width(NameWidth));
            GUILayout.Label("Clip", EditorStyles.miniBoldLabel, GUILayout.Width(PickWidth));
            GUILayout.Label("Still picture", EditorStyles.miniBoldLabel, GUILayout.Width(PickWidth));
            GUILayout.Space(PlayWidth + 4f);
            GUILayout.Label("State", EditorStyles.miniBoldLabel);
            POIEditorToolWindow.EditorRowEnd();
        }

        private static void DrawPose(EditorPartContext ctx, GuideDocument guide, Mascot mascot, MascotModel model, MascotSources sources, MascotPose pose)
        {
            POIEditorToolWindow.DrawEditorRow(out _, out _);
            GUILayout.Label(new GUIContent(pose.Label + (pose.Required ? " *" : ""), Tip(pose)), pose.Required ? EditorStyles.boldLabel : EditorStyles.label,
                GUILayout.Width(NameWidth));

            string line = LineOf(guide, mascot, pose.Name, Clip);
            string clip = Pick(pose.Name, Clip, line, ClipOptions(model, sources, pose));
            string picLine = LineOf(guide, mascot, pose.Name, Picture);
            string picture = Pick(pose.Name, Picture, picLine, PictureOptions(mascot, sources, pose));
            // - the window's mutation scope around the tab records the write as one Undo step
            if (clip != null || picture != null) Write(guide, mascot, pose.Name, clip ?? line, picture ?? picLine);

            bool can = CanPlay();
            using (new EditorGUI.DisabledScope(!can))
                if (GUILayout.Button(EditorGUIUtility.TrIconContent("PlayButton", can ? PlayTip : PlayNeedsPlayMode), EditorStyles.miniButton, GUILayout.Width(PlayWidth)))
                    Play?.Invoke(pose.Name);
            if (RectProbe != null && Event.current.type == EventType.Repaint) RectProbe(pose.Name, GUILayoutUtility.GetLastRect());

            bool has = sources.Has(pose.Name);
            string state = State(pose, has);
            var style = has ? StateStyle : MissingStyle;
            GUILayout.Label(new GUIContent(state, state), style, GUILayout.MinWidth(60f));
            POIEditorToolWindow.EditorRowEnd();
        }

        // The pose's state in words: Ready, or what the visitor sees instead
        public static string State(MascotPose pose, bool has) =>
            has ? "Ready" : pose.Required ? "Missing: required (its face picture stands in)" : "Missing: " + pose.FallbackWords;

        private static string Tip(MascotPose pose) =>
            (pose.Required ? "Required: the only pose every mascot must have. " : pose.Need == PoseNeed.Recommended ? "Recommended. " : "Optional. ")
            + "Used for " + pose.Usage + "." + (pose.Required ? "" : " If missing: " + pose.FallbackWords + ".");

        private static GUIStyle StateStyle => _state ??= new GUIStyle(EditorStyles.miniLabel) { wordWrap = true };
        private static GUIStyle MissingStyle => _missing ??= new GUIStyle(EditorStyles.miniLabel)
        {
            wordWrap = true,
            normal = { textColor = EditorGUIUtility.isProSkin ? new Color(0.98f, 0.78f, 0.36f) : new Color(0.6f, 0.38f, 0f) },
        };
        private static GUIStyle _state, _missing;

        // A column's choice: (key, name) where "" = the same-name rule and "none" = none; returns the key picked, or null
        private static string Pick(string pose, string column, string current, List<(string Key, string Name)> options)
        {
            var keys = options.Select(o => o.Key).ToList();
            int at = Mathf.Max(0, keys.IndexOf(current ?? ""));
            int now = EditorGUILayout.Popup(at, options.Select(o => o.Name).ToArray(), EditorStyles.popup, GUILayout.Width(PickWidth));
            string picked = now != at && now >= 0 ? keys[now] : null;
            var e = Event.current.type;
            if (PickForTest != null && e != EventType.Layout && e != EventType.Repaint)
            {
                string test = PickForTest(pose, column);
                if (test != null && keys.Contains(test) && test != keys[at]) picked = test;
            }
            return picked;
        }

        // The clip column: the same-name rule ("<clip> (auto)": what it finds), each of the model's clips, none
        public static List<(string Key, string Name)> ClipOptions(MascotModel model, MascotSources sources, MascotPose pose)
        {
            var list = new List<(string, string)>();
            if (pose.Bones)
                list.Add(("", new MascotSources(sources.Mascot, null, model).LookBones(pose.Name) ? "Bones (auto)" : "No bones"));
            else
            {
                string same = new MascotSources(sources.Mascot, null, model).ClipOf(pose.Name);
                list.Add(("", same != "" ? same + " (auto)" : "None found"));
            }
            if (model != null) list.AddRange(model.Clips.Select(c => (c, c)));
            list.Add((MascotPoseSource.None, "None"));
            return list;
        }

        // The picture column: the same-name rule, each still picture of the mascot (by its pose's name), none
        public static List<(string Key, string Name)> PictureOptions(Mascot mascot, MascotSources sources, MascotPose pose)
        {
            var list = new List<(string, string)>
            {
                ("", mascot.Stills.Contains(pose.Name) ? StillName(pose.Name) + " (auto)" : "None found"),
            };
            list.AddRange(mascot.Stills.Select(s => (s, StillName(s))));
            list.Add((MascotPoseSource.None, "None"));
            return list;
        }

        private static string StillName(string pose) => MascotContract.Find(pose)?.Label ?? pose;

        // The data's value of a column for a pose ("" = the same-name rule)
        public static string LineOf(GuideDocument guide, Mascot mascot, string pose, string column)
        {
            var line = MascotProfile.Entry(guide?.mascot, mascot)?.poses?.FirstOrDefault(p => p != null && p.pose == pose);
            return line == null ? "" : column == Clip ? line.clip ?? "" : line.picture ?? "";
        }

        // Write one pose's line (a line equal to the same-name rule is dropped, then an empty entry)
        public static void Write(GuideDocument guide, Mascot mascot, string pose, string clip, string picture)
        {
            guide.mascot ??= new MascotSettings();
            var entry = MascotProfile.Entry(guide.mascot, mascot);
            if (entry == null) guide.mascot.catalog.Add(entry = new MascotPoses { id = mascot.Id });
            entry.poses.RemoveAll(p => p == null || p.pose == pose);
            if (!string.IsNullOrEmpty(clip) || !string.IsNullOrEmpty(picture))
            {
                entry.poses.Add(new MascotPoseSource { pose = pose, clip = clip ?? "", picture = picture ?? "" });
                var order = MascotContract.Poses.Select(p => p.Name).ToList();
                entry.poses.Sort((a, b) => order.IndexOf(a.pose).CompareTo(order.IndexOf(b.pose)));
            }
            if (entry.poses.Count == 0) guide.mascot.catalog.Remove(entry);
        }

        // 9.7 Before a build: one warning per recommended pose the mascot in use lacks, naming what plays instead (never blocks)
        [PublishCheck(PosesRow)]
        private static PublishCheckResult MissingPoses(WallDocumentSet documents) => new PublishCheckResult(Warnings(documents?.Config?.guide));

        public static List<string> Warnings(GuideDocument guide)
        {
            var mascot = MascotProfile.Current;
            var sources = MascotProfile.Sources(mascot, MascotProfile.Entry(guide?.mascot, mascot), Model(mascot));
            return MascotContract.Missing(sources.Poses()).Where(p => p.Need == PoseNeed.Recommended)
                .Select(p => MascotContract.Warning(p, mascot.EditorName)).ToList();
        }

        // The mascot's model as its file holds it (its glb's clip and node names; read again when the file changes); null = no file
        public static MascotModel Model(Mascot mascot)
        {
            string path = Path.GetFullPath(Path.Combine(EditorPaths.MascotModels, mascot.Model));
            if (!File.Exists(path)) return null;
            var at = File.GetLastWriteTimeUtc(path);
            if (_model.Path == path && _model.At == at) return _model.Model;
            var model = ReadGlb(File.ReadAllBytes(path));
            _model = (path, at, model);
            return model;
        }

        // A glb's animation names and node names (its JSON chunk: glTF 2.0 binary, magic "glTF", the first chunk JSON); null = not a glb
        public static MascotModel ReadGlb(byte[] bytes)
        {
            if (bytes == null || bytes.Length < 20 || Encoding.ASCII.GetString(bytes, 0, 4) != "glTF") return null;
            int length = BitConverter.ToInt32(bytes, 12);
            if (BitConverter.ToInt32(bytes, 16) != 0x4E4F534A || 20 + length > bytes.Length) return null;
            var json = JsonTree.Parse(Encoding.UTF8.GetString(bytes, 20, length)) as JsonObject;
            return new MascotModel(Names(json?.Get("animations")), Names(json?.Get("nodes")));
        }

        private static IEnumerable<string> Names(JsonNode list) =>
            (list as JsonArray)?.Items.OfType<JsonObject>().Select(o => (o.Get("name") as JsonString)?.Value).Where(n => !string.IsNullOrEmpty(n))
            ?? Enumerable.Empty<string>();

        // ▶ in Play Mode: the pose's still on a figure over the Game view's screen for a few seconds (the guide's own figure, at the right,
        // above the bar); a second ▶ replaces it
        public static void ShowOnGameView(string pose)
        {
            var root = UnityEngine.Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None)
                .Where(d => d.isActiveAndEnabled && d.rootVisualElement?.panel != null).OrderByDescending(d => d.sortingOrder)
                .Select(d => d.rootVisualElement).FirstOrDefault();
            if (root != null) Preview(root, pose, PreviewSeconds, _entry);
        }

        // The preview figure on a screen's root (one; replaced by the next): returns it
        public static MascotFigureView Preview(VisualElement root, string pose, float seconds, MascotPoses entry = null)
        {
            root.Q<MascotFigureView>(PreviewName)?.RemoveFromHierarchy();
            var figure = new MascotFigureView { name = PreviewName, Entry = entry };
            figure.style.position = Position.Absolute;
            figure.style.right = 16f;
            figure.style.bottom = Length.Percent(18f);
            figure.style.width = 120f;
            figure.style.height = 162f;
            figure.Pose = pose;
            root.Add(figure);
            if (seconds > 0f) figure.schedule.Execute(() => figure.RemoveFromHierarchy()).StartingIn((long)(seconds * 1000f));
            return figure;
        }
    }
}
