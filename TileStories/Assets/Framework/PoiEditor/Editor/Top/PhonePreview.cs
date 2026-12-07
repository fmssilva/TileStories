using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    // 0.4 Phone preview: the running app's stand-ins, grouped The phone, Time, Dev panel.
    //   - The phone: Reduce Motion (the device stand-in), Without AR (the AR host's no-AR stand-in), Camera (the permission stand-in).
    //   - Time: a planned line (no clock override in Unity). Dev panel: Network (the network service's stand-in).
    //   - Picks last this Editor session (SessionState); applied when Play starts and to each new host while it runs; never in a test run.
    [InitializeOnLoad]
    public static class PhonePreview
    {
        public const string PartId = EditorTopLine.PreviewPart;
        public const string NodeId = "tools.the-preview-bar";
        public const string TimeLine = "Today is · The hour  --  planned: Unity has no clock override yet";
        public const string AppliesLine = "Applies to the running app, and when Play starts.";
        private const string KeyPrefix = "TileStories.Preview.";
        private const double TickSeconds = 0.5;

        public sealed class Pick
        {
            public string Key, Name, HelpRow, Default;
            public (string Key, string Name)[] Options;
            public Func<object> Target;
            public Action<object, string> Apply;
        }

        public static readonly Pick[] Phone =
        {
            new Pick
            {
                Key = "reduce", Name = "Reduce Motion", HelpRow = "tools.the-preview-bar.the-phone-s-language-and-reduce-motion", Default = "off",
                Options = new[] { ("off", "Off"), ("on", "On") },
                Target = () => AppProfile.Device as StandInDeviceAppearance,
                Apply = (t, v) =>
                {
                    ((StandInDeviceAppearance)t).ReduceMotion = v == "on";
                    AppProfile.Service?.Refresh();
                },
            },
            new Pick
            {
                Key = "noar", Name = "Without AR", HelpRow = "tools.the-preview-bar.device-camera", Default = "off",
                Options = new[] { ("off", "Off"), ("on", "On") },
                Target = () =>
                {
                    var session = UnityEngine.Object.FindAnyObjectByType<WallSession>();
                    return session != null ? WallArSessionHost.Of(session) : null;
                },
                Apply = (t, v) => ((WallArSessionHost)t).NoArStandIn = v == "on",
            },
            new Pick
            {
                Key = "camera", Name = "Camera", HelpRow = "tools.the-preview-bar.device-camera", Default = "allowed",
                Options = new[] { ("allowed", "Allowed"), ("refused", "Refused") },
                Target = () => CameraAccess.Port as StandInCameraPermission,
                Apply = (t, v) =>
                {
                    var port = (StandInCameraPermission)t;
                    port.State = v == "refused" ? CameraPermission.Denied : CameraPermission.Allowed;
                    port.Answer = v != "refused";
                },
            },
        };

        public static readonly Pick[] DevPanel =
        {
            new Pick
            {
                Key = "net", Name = "Network", HelpRow = "tools.the-preview-bar.the-phone-and-network-stand-ins", Default = "phone",
                Options = new[] { ("phone", "Phone's own"), ("wifi", "Wi-Fi"), ("mobile", "Mobile data"), ("slow", "Slow"), ("offline", "Offline") },
                Target = () => AppNetwork.Service,
                Apply = (t, v) => ((NetworkService)t).StandIn = NetOf(v),
            },
        };

        private static IEnumerable<Pick> All => Phone.Concat(DevPanel);
        private static readonly Dictionary<string, object> Applied = new Dictionary<string, object>();
        private static double _nextTick;

        static PhonePreview()
        {
            EditorApplication.update -= Tick;
            EditorApplication.update += Tick;
            EditorApplication.playModeStateChanged -= OnPlayMode;
            EditorApplication.playModeStateChanged += OnPlayMode;
        }

        public static string Get(Pick pick) => SessionState.GetString(KeyPrefix + pick.Key, pick.Default);

        public static void Set(Pick pick, string value)
        {
            if (value == pick.Default) SessionState.EraseString(KeyPrefix + pick.Key);
            else SessionState.SetString(KeyPrefix + pick.Key, value);
            if (EditorApplication.isPlaying && !EditorAutomation.TestRunArmed) ApplyTo(pick, true);
        }

        private static NetState? NetOf(string value) => value switch
        {
            "wifi" => NetState.Wifi,
            "mobile" => NetState.Mobile,
            "slow" => NetState.Slow,
            "offline" => NetState.Offline,
            _ => (NetState?)null,
        };

        private static void OnPlayMode(PlayModeStateChange change)
        {
            Applied.Clear();
            if (change != PlayModeStateChange.ExitingEditMode || EditorAutomation.TestRunArmed) return;
            foreach (var pick in All) ApplyTo(pick, false);
        }

        private static void Tick()
        {
            if (!EditorApplication.isPlaying || EditorAutomation.TestRunArmed || EditorApplication.timeSinceStartup < _nextTick) return;
            _nextTick = EditorApplication.timeSinceStartup + TickSeconds;
            foreach (var pick in All) ApplyTo(pick, false);
        }

        private static void ApplyTo(Pick pick, bool picked)
        {
            var target = pick.Target();
            if (target == null) return;
            Applied.TryGetValue(pick.Key, out var before);
            if (!picked && (ReferenceEquals(before, target) || Get(pick) == pick.Default)) return;
            pick.Apply(target, Get(pick));
            Applied[pick.Key] = target;
        }

        [EditorPart("tools:preview")]
        private static void Draw(EditorPartContext ctx)
        {
            var node = EditorIndex.Shared.Find(NodeId).Node;
            DrawGroup("The phone", Phone, node, ctx);
            DrawHeading("Time");
            POIEditorToolWindow.DrawPlannedLine(TimeLine);
            DrawGroup("Dev panel", DevPanel, node, ctx);
            EditorGUILayout.LabelField(AppliesLine, EditorStyles.miniLabel);
        }

        private static void DrawGroup(string heading, Pick[] picks, EditorIndex.Node node, EditorPartContext ctx)
        {
            DrawHeading(heading);
            var flow = new ScopeBar.Flow();
            flow.Begin();
            foreach (var pick in picks)
            {
                string help = node == null ? "" : EditorIndex.AllRows(node.Rows).FirstOrDefault(r => r.Id == pick.HelpRow)?.Help ?? "";
                string now = Get(pick);
                string chosen = flow.Group(pick.Name, help, pick.Options.Select(o => new ScopeBar.Seg(pick.Key + "|" + o.Key, o.Name, o.Key == now, false)).ToList());
                if (chosen == null) continue;
                Set(pick, chosen.Substring(pick.Key.Length + 1));
                ctx.Repaint();
            }
            flow.End();
        }

        private static GUIStyle _heading;
        private static GUIStyle HeadingStyle => _heading ??= new GUIStyle(EditorStyles.miniBoldLabel);

        private static void DrawHeading(string words) => EditorGUILayout.LabelField(words, HeadingStyle);
    }
}
