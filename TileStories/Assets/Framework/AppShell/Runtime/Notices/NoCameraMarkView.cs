using TileStories.Services;

namespace TileStories.AppShell
{
    // The wall's quiet no-camera mark and its Turn on the camera, in the notices dock.
    // The Lab's world/ar-states.js state nocam (round L3g; arHintHtml's "mark"): while the camera is not on over the wall's screen
    // (AppLaunchHost.NoCamMarkDue) one compact info notice under the search, the camera icon, ar_nocam, and its action ar_nocam_on
    // that opens the camera's panel again over the wall (AppLaunchHost.TurnOnCamera: AppFlowRule.CamAgain). The Lab's record main.hint
    // (unregistered in Unity until M3c registers the hints: the dock ranks it as a notice). A mark never holds the slot. Words through AppWords.
    public sealed class NoCameraMarkView
    {
        public const string Id = "main.hint";

        private string _drawn = "";

        // The mark drawn now (null: none)
        public TsNotice Notice { get; private set; }

        // Draw the mark when it is due, take it out when not (a language or a look change redraws it)
        public void Sync(SystemNoticeDock dock, AppUnpromptedHost slot)
        {
            bool due = AppLaunchHost.NoCamMarkDue;
            string key = due + "|" + AppWords.Language + "|" + TsNotice.AppLook;
            if (key == _drawn) return;
            _drawn = key;
            Notice = due ? Make() : null;
            dock.Put(Id, Notice);
            slot?.SystemNotice(Id, Notice != null, true);
        }

        // A new dock: draw again at the next Sync
        public void Reset() => _drawn = "";

        // The mark: one line, the camera, Turn on the camera
        public static TsNotice Make()
        {
            var mark = new TsNotice(AppWords.Get("ar_nocam"), "system", "info") { Icon = "camera", Compact = true };
            mark.AddAction(AppWords.Get("ar_nocam_on"), AppLaunchHost.TurnOnCamera).name = "turn-on";
            return mark;
        }
    }
}
