using System;
using System.Collections.Generic;
using TileStories.Services;

    // The child path's looks (Lab L3h): after the guardian's and the child's yes the next pages start on these (the visitor's own
    // picks; Settings and the pages still change them)
    public static class ChildPathPresets
    {
        public const string Style = "playful", Audience = "fun";
    }

namespace TileStories.Data
{
    // The app's screens document: Start, the onboarding, Settings, Explore and the main screen's settings.
    // Apps/<Wall>/Data/app/screens.json (the family app.screens, AppShellRegistrations.Screens): one record, a field per screen.
    [Serializable]
    public class AppScreensSettings
    {
        public StartScreenSettings start = new StartScreenSettings();
        public OnboardingSettings onboarding = new OnboardingSettings();
        public SettingsScreenSettings settings = new SettingsScreenSettings();
        public ExploreScreenSettings explore = new ExploreScreenSettings();
        public MainScreenSettings main = new MainScreenSettings();
    }

    // The app shell's authored settings (app/screens.json; the Lab's D.app.start, D.app.onboarding, D.app.settings,
    // D.app.explore, D.app.main.buttons): Data records no rule reads but AppShell's (L15, which sees Data). Defaults = the Lab's.

    // Start (App › 1.3 › Start): shown at every launch; its loading line; a later launch holds this many seconds, then hands over
    [Serializable]
    public class StartScreenSettings
    {
        public bool on = true;
        public bool lines = true;
        // seconds Start holds at least (round L3g: no button; it hands over when this and the launch's readiness are both done)
        public float hold = 1.2f;
        // The picture Start and the entry pages stand on: a path under the wall's media folder ("" = the framework's stock tile picture)
        public string picture = "";
    }

    // Onboarding (App › 1.3.2): where each question is asked, the layout, the questions' order and On (a list over the screens' section
    // registry, host "onboarding") and the quick icons (an item list over the action registry, scope App)
    [Serializable]
    public class OnboardingSettings
    {
        // Who's exploring: "start" (Choose asks it, the default since L3g) · "card" (the first card asks it) · "never" (the default stands)
        public string askAudience = "start";
        // the look page's questions (L3g: the look, light or dark, the text size) and the visit page's language
        public bool askStyle = true, askMode = true, askText = true, askLang = true;
        // How long, interests: "start" (Choose) · "tour" (the first route's panel; an in-tour ask) · "never"
        public string askLength = "tour";
        public string askInterests = "tour";
        // "two": the look page and the visit page (the default since L3g) · "one": one page · "each": one question a page
        public string layout = "two";
        public List<SectionItem> questions = new List<SectionItem>
        {
            new SectionItem("style"), new SectionItem("mode"), new SectionItem("text"), new SectionItem("aud"), new SectionItem("lang"),
            new SectionItem("length"), new SectionItem("interests"),
        };
        public List<ItemRef> quickIcons = new List<ItemRef>
        {
            new ItemRef("mode", "sun", "settings_mode"), new ItemRef("text_size", "lines", "settings_text"),
        };
    }

    // Settings (App › 1.3.3): the areas' order and On (host "settings") and the areas' own switches (what the visitor may change)
    [Serializable]
    public class SettingsScreenSettings
    {
        public List<SectionItem> areas = new List<SectionItem>
        {
            new SectionItem("visit"), new SectionItem("look"), new SectionItem("wall"), new SectionItem("sound"), new SectionItem("downloads"),
            new SectionItem("guide"), new SectionItem("help"),
        };
        public bool wall = true;
        public bool sound = true;
        public bool help = true;
        public bool downloads = true;
        public bool language = true;
        public bool ambience = true;
    }

    // One audience's list of a declared list field (Explore's sections vary by Audience: Fun plays first): the cell's key, its items
    [Serializable]
    public class SectionCell
    {
        public string key = "";
        public List<SectionItem> items = new List<SectionItem>();
    }

    // Explore (App › 1.3.6): its parts' switches and its sections' order, one list per audience
    [Serializable]
    public class ExploreScreenSettings
    {
        public bool places = true;
        public bool tours = true;
        public bool search = true;
        public bool stories = true;
        public List<SectionCell> sections = new List<SectionCell>();
    }

    // The main screen's action bar (App › 1.3.4 › Action bar › Buttons): an item list over the action registry (scope App); a phone
    // without AR: "flat" (the flat wall) or "explore" (as with no camera)
    [Serializable]
    public class MainScreenSettings
    {
        public List<ItemRef> buttons = new List<ItemRef>
        {
            new ItemRef("explore", "list", "explore_open"), new ItemRef("menu", "sparkles", "main_bar_guide"), new ItemRef("you", "user", "main_bar_you"),
        };
        public List<ItemRef> top = new List<ItemRef> { new ItemRef("settings", "gear", "main_bar_settings"), new ItemRef("arstatus", "ar", "ar_btn") };
        public string miniPlayer = "bar";
        // the action bar's lit button: "menu" (the guide's star) | "first" | "last"
        public string barLit = "menu";
        // App › 1.3.4 › A phone held sideways (LY-14, the Lab's D.app.main.landBar): "rail" (the bar a column at the trailing side, the
        // default) | "foot" (the bar at the foot, centred at the format's max width). A tablet keeps the bar at the foot either way
        public string landBar = "rail";
        public GuidePanelSettings guidePanel = new GuidePanelSettings();
        public ArPanelSettings arPanel = new ArPanelSettings();
        public string noAR = "flat";
        // the camera not on (Continue without camera, or refused): "flat" (the wall's photo with a mark, the default) · "explore" (the list is home)
        public string noCam = "flat";
        // App › 1.3.4 › Hint when the wall is out of view (the Lab's D.app.main.hints)
        public MainHintSettings hints = new MainHintSettings();
    }

    [Serializable]
    public class ArPanelSettings
    {
        public string form = "status";
        public bool net = true;
        public bool again = true;
        public bool photo = true;
    }

    [Serializable]
    public class GuidePanelSettings
    {
        public string place = "sheet";
        public int h = 46;
    }

    // The main screen's hints: the AR session's words when the wall is out of view (On: lost, finding it again, limited; Off: none)
    [Serializable]
    public class MainHintSettings
    {
        public bool tracking = true;
    }
}
