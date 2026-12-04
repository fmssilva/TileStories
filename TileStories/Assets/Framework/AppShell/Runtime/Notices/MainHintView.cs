// The main AR screen's hint: the no-camera mark or the wall out of view
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.AppShell
{
    // The record main.hint (Wall's, WallRegistrations; the Lab's screen/main.js mn-hint and world/ar-states.js), one notice at a time
    // under the search:
    //   - the quiet no-camera mark (the Lab's state nocam, round L3g): while the camera is not on over the wall's screen
    //     (AppLaunchHost.NoCamMarkDue), compact, the camera icon, ar_nocam and its action ar_nocam_on that opens the camera's panel
    //     again (AppLaunchHost.TurnOnCamera); a mark never holds the slot;
    //   - the wall out of view (decision 3: the one existing system hint for every lost state until the Lab prints the others):
    //     main_hint over main_hint_line while the wall's AR session host says Lost (after its 1 s fade), Relocalising or Limited
    //     (WallArSessionHost.Hint), and App > 1.3.4 > Hint when the wall is out of view is on (main.hints.tracking).
    // Words through AppWords; today's notice look (TsNotice); the AR states' own notices are a later skin round.
    public sealed class MainHintView
    {
        public const string Id = WallRegistrations.MainHintId;

        private string _drawn = "";

        // The notice drawn now (null: none)
        public TsNotice Notice { get; private set; }

        // Which form is due now: the mark, the hint or none
        public static string Due(bool noCamMark, TrackingHint hint, bool hintsOn) =>
            noCamMark ? "mark" : hintsOn && hint != TrackingHint.None ? "hint" : "";

        // Draw the form that is due, take it out when none (a language or a look change redraws it)
        public void Sync(SystemNoticeDock dock, AppUnpromptedHost slot, WallArSessionHost session)
        {
            var hints = AppLaunchHost.Settings.main != null ? AppLaunchHost.Settings.main.hints : null;
            string due = Due(AppLaunchHost.NoCamMarkDue, session != null ? session.Hint : TrackingHint.None, hints == null || hints.tracking);
            string key = due + "|" + AppWords.Language + "|" + TsNotice.AppLook;
            if (key == _drawn) return;
            _drawn = key;
            Notice = due == "mark" ? MakeMark() : due == "hint" ? MakeHint() : null;
            dock.Put(Id, Notice);
            slot?.SystemNotice(Id, Notice != null, due == "mark");
        }

        // A new dock: draw again at the next Sync
        public void Reset() => _drawn = "";

        // The mark: one line, the camera, Turn on the camera
        public static TsNotice MakeMark()
        {
            var mark = new TsNotice(AppWords.Get("ar_nocam"), "system", "info") { Icon = "camera", Compact = true };
            mark.AddAction(AppWords.Get("ar_nocam_on"), AppLaunchHost.TurnOnCamera).name = "turn-on";
            return mark;
        }

        // The hint: point at the wall, the line under it
        public static TsNotice MakeHint() =>
            new TsNotice(AppWords.Get("main_hint"), "system", "info") { Sub = AppWords.Get("main_hint_line"), Wide = true };
    }
}
