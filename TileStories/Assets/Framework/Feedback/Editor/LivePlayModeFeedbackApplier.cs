using System.Collections.Generic;
using UnityEngine;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Feedback;
using TileStories.Wall;

namespace TileStories.Editor
{
    // Live Play Mode updates for App > 1.7 Feedback (app/feedback.json) and 3.1.6's knowledge check (feedback.json).
    // The running app takes private copies through AppFeedbackHost, as a wall's load hands them, without a resume (a push never reopens
    // a survey). Read from the documents the push carries (LivePlayModeConfigPush.Records); a push without them applies the defaults.
    public class LivePlayModeFeedbackApplier : ILivePlayModeApplier
    {
        public string Name => "feedback";
        public int Order => 180;
        public IReadOnlyCollection<string> Families { get; } = new[] { FeedbackRegistrations.App.Id, FeedbackRegistrations.Wall.Id };

        private static AppFeedbackSettings App => LivePlayModeConfigPush.Records?.Record(FeedbackRegistrations.App) ?? new AppFeedbackSettings();
        private static WallFeedbackSettings WallRecord => LivePlayModeConfigPush.Records?.Record(FeedbackRegistrations.Wall) ?? new WallFeedbackSettings();

        public string Fingerprint(WallConfigData config) => JsonUtility.ToJson(App, false) + JsonUtility.ToJson(WallRecord, false);

        // A private copy of each: the running app never holds the records the Editor edits
        public void Apply(WallSession session, WallConfigData configCopy) =>
            AppFeedbackHost.Use(JsonUtility.FromJson<AppFeedbackSettings>(JsonUtility.ToJson(App)),
                JsonUtility.FromJson<WallFeedbackSettings>(JsonUtility.ToJson(WallRecord)), resume: false);
    }
}
