using UnityEngine;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    // Live Play Mode updates for App > 1.1 Profiles (app/profiles.json).
    // The audiences, the depths and the visitor's defaults reach the running app's profile through AppProfileHost, as a wall
    // load hands them. The record is no part of the config: it is read from the documents the push carries
    // (LivePlayModeConfigPush.Records); a push without them applies the framework's defaults.
    public class LivePlayModeProfilesApplier : ILivePlayModeApplier
    {
        public string Name => "profiles";
        public int Order => 140;
        public System.Collections.Generic.IReadOnlyCollection<string> Families { get; } = new[] { AppShellRegistrations.Profiles.Id };

        private static ProfilesDefinition Record => LivePlayModeConfigPush.Records?.Record(AppShellRegistrations.Profiles) ?? new ProfilesDefinition();

        public string Fingerprint(WallConfigData config) => JsonUtility.ToJson(Record, false);

        // A private copy: the running app never holds the record the Editor edits
        public void Apply(WallSession session, WallConfigData configCopy) =>
            AppProfileHost.UseProfiles(JsonUtility.FromJson<ProfilesDefinition>(JsonUtility.ToJson(Record)));
    }
}
