using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.AppShell;
using TileStories.Services;

namespace TileStories.Editor
{
    // App > 1.5 > Performance > The phone's tier: read only, one line per tier from App policy's tiers, then how it is found.
    // The phone's tier (DeviceTierRule): never a per-device setting. Its passive line says how it is picked ("Measured on the phone at
    // its start", or in Play Mode this run's tier and how it was found); one line per tier from the policy (its loops in view, whether a
    // showcase plays, its starting form), read from app/policy.json's effects.tiers (DeviceTierPolicy's defaults when the wall has none).
    public static class DeviceRows
    {
        [EditorRow("app.policy.performance.device-tier")]
        private static void DrawDeviceTier(EditorPartContext ctx, EditorIndex.Row row)
        {
            EditorRowDrawers.Passive(row, Now(Application.isPlaying));
            using (new EditorGUI.IndentLevelScope())
                foreach (string line in Lines(ctx.Record(AppShellRegistrations.Policy).effects?.tiers))
                    EditorGUILayout.LabelField(new GUIContent(line, line), EditorStyles.miniLabel);
        }

        // How the tier is found: in Play Mode this run's, else the rule's words
        public static string Now(bool playing)
        {
            if (!playing) return "Measured on the phone at its start";
            var st = AppDevice.State;
            return "This run: " + st.Tier + (AppDevice.Warming ? " (warming up)" : st.Measured ? " (measured)" : " (from the phone's memory)");
        }

        // One line per tier: "Low: 1 loop in view, showcases still, the Calm form"
        public static string[] Lines(DeviceTierPolicy policy) =>
            new[] { DeviceTier.Low, DeviceTier.Mid, DeviceTier.High }.Select(t => Line(t, DeviceTierRule.DefOf(t, policy))).ToArray();

        public static string Line(DeviceTier tier, DeviceTierDef def) =>
            tier + ": " + def.loops + (def.loops == 1 ? " loop" : " loops") + " in view, showcases " + (def.showcase ? "play" : "still")
            + ", the " + (def.form == "calm" ? "Calm" : def.form == "reduced" ? "Reduced" : def.form == "still" ? "Still" : "Full") + " form";
    }
}
