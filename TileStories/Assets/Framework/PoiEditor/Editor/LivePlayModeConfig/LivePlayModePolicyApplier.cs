using UnityEngine;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    // Live Play Mode updates for App > 1.5 Policy (app/policy.json).
    // Without a network's two rows reach the running app's network through AppPolicyHost, as a wall load hands them. The record is
    // no part of the config: it is read from the documents the push carries (LivePlayModeConfigPush.Records); a push without them
    // applies the framework's defaults.
    public class LivePlayModePolicyApplier : ILivePlayModeApplier
    {
        public string Name => "policy";
        public int Order => 160;
        public System.Collections.Generic.IReadOnlyCollection<string> Families { get; } = new[] { AppShellRegistrations.Policy.Id };

        private static PolicySettings Record => LivePlayModeConfigPush.Records?.Record(AppShellRegistrations.Policy) ?? new PolicySettings();

        public string Fingerprint(WallConfigData config) => JsonUtility.ToJson(Record, false);

        // A private copy: the running app never holds the record the Editor edits
        public void Apply(WallSession session, WallConfigData configCopy) =>
            AppPolicyHost.Use(JsonUtility.FromJson<PolicySettings>(JsonUtility.ToJson(Record)));
    }
}
