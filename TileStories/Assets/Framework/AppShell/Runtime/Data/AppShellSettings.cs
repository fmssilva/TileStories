// AppShell's records in TileStories.Data: the screens document's parts.
// The child path's looks (Lab L3h), Start, Settings and Explore sections, the main screen's bars; an item's icon is a function id,
// "" = the action's own (Data cannot see TsIcons).
using System;
using System.Collections.Generic;
using TileStories.Services;

    public static class ChildPathPresets
    {
        public const string Style = "playful", Audience = "fun";
    }

namespace TileStories.Data
{
    [Serializable]
    public class AppScreensSettings
    {
        public StartScreenSettings start = new StartScreenSettings();
        public OnboardingSettings onboarding = new OnboardingSettings();
        public SettingsScreenSettings settings = new SettingsScreenSettings();
        public ExploreScreenSettings explore = new ExploreScreenSettings();
        public MainScreenSettings main = new MainScreenSettings();
    }

    [Serializable]
    public class StartScreenSettings
    {
        public bool on = true;
        public bool lines = true;
        public float hold = 1.2f;
        public string picture = "";
    }

    [Serializable]
    public class OnboardingSettings
    {
        public string askAudience = "start";
        public bool askStyle = true, askMode = true, askText = true, askLang = true;
        public string askLength = "tour";
        public string askInterests = "tour";
        public string layout = "two";
        public List<SectionItem> questions = new List<SectionItem>
        {
            new SectionItem("style"), new SectionItem("mode"), new SectionItem("text"), new SectionItem("aud"), new SectionItem("lang"),
            new SectionItem("length"), new SectionItem("interests"),
        };
        public List<ItemRef> quickIcons = new List<ItemRef>
        {
            new ItemRef("mode", "", "settings_mode"), new ItemRef("text_size", "", "settings_text"),
        };
    }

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

    [Serializable]
    public class SectionCell
    {
        public string key = "";
        public List<SectionItem> items = new List<SectionItem>();
    }

    [Serializable]
    public class ExploreScreenSettings
    {
        public bool places = true;
        public bool tours = true;
        public bool search = true;
        public bool stories = true;
        public List<SectionCell> sections = new List<SectionCell>();
    }

    [Serializable]
    public class MainScreenSettings
    {
        public List<ItemRef> buttons = new List<ItemRef>
        {
            new ItemRef("explore", "", "explore_open"), new ItemRef("menu", "", "main_bar_guide"), new ItemRef("you", "", "main_bar_you"),
        };
        public List<ItemRef> top = new List<ItemRef> { new ItemRef("settings", "", "main_bar_settings"), new ItemRef("arstatus", "", "ar_btn") };
        public string miniPlayer = "bar";
        public string barLit = "menu";
        public string landBar = "rail";
        public GuidePanelSettings guidePanel = new GuidePanelSettings();
        public ArPanelSettings arPanel = new ArPanelSettings();
        public string noAR = "flat";
        public string noCam = "flat";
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

    [Serializable]
    public class MainHintSettings
    {
        public bool tracking = true;
    }
}
