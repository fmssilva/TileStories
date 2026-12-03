using System.Collections.Generic;
using System.Linq;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The Lab's app shell registered the Unity way, for the kit's fixtures.
    // The Lab's app shell registered the Unity way (as each owner's Registrations would at boot): its 17 screens, its 7 overlays (Ask,
    // Settings and Contents cover the chrome: main.js mainOn), its 17 sections with their switches and offers over plain facts the tests
    // set (the Lab's D.app.settings / D.app.explore switches, the camera, the wall), Choose's four questions through OnboardingQuestions
    public sealed class LabShell
    {
        public readonly ScreenRegistry Screens = new ScreenRegistry();
        public readonly OverlayRegistry Overlays = new OverlayRegistry();
        public readonly SectionRegistry Sections = new SectionRegistry();
        public readonly OnboardingFacts Facts = new OnboardingFacts();
        public readonly SettingsScreenSettings Settings = new SettingsScreenSettings();
        public readonly ExploreScreenSettings Explore = new ExploreScreenSettings();
        public bool CameraOn = true;
        public string Wall = "lisbon";

        public static readonly string[] ChromeOverlays = { "ask", "settings", "contents" };

        // each section's owner in Unity (the Lab's module → its domain)
        public static readonly Dictionary<string, string> Owners = new Dictionary<string, string>
        {
            ["phone/settings.js"] = "AppShell", ["services/packs.js"] = "Services", ["screen/choose.js"] = "AppShell", ["screen/explore.js"] = "AppShell",
            ["world/story-shelf.js"] = "Stories", ["world/wall-hunt.js"] = "Games", ["world/wall-show.js"] = "Stories",
        };

        public LabShell()
        {
            foreach (var s in LabAppShellFixture.Screens) Screens.Register(new ScreenDef(s.Id, s.Name, s.Over));
            foreach (var o in LabAppShellFixture.Overlays) Overlays.Register(new OverlayDef(o.Id, o.Name, ChromeOverlays.Contains(o.Id)));
            OnboardingQuestions.Register(Sections, () => Facts);
            foreach (var x in LabAppShellFixture.Sections.Where(x => x.Host != SectionRegistry.Onboarding))
                Sections.Register(x.Host, new SectionDef(x.Key, x.Name, x.Line, SwitchOf(x.Host, x.Key), x.Fixed, x.Node, OffersOf(x.Host, x.Key), Owners[x.Module]));
        }

        private System.Func<bool> SwitchOf(string host, string key)
        {
            if (host == SectionRegistry.Settings && key == "wall") return () => Settings.wall;
            if (host == SectionRegistry.Settings && key == "help") return () => Settings.help;
            if (host == SectionRegistry.Settings && key == "downloads") return () => Settings.downloads;
            if (host == SectionRegistry.Explore && key == "place") return () => Explore.places;
            if (host == SectionRegistry.Explore && key == "tour") return () => Explore.tours;
            if (host == SectionRegistry.Explore && key == "stories") return () => Explore.stories;
            return null;
        }

        private System.Func<SectionContext, bool> OffersOf(string host, string key) =>
            host == SectionRegistry.Explore && key == "moments" ? c => CameraOn && Wall == "lisbon" : (System.Func<SectionContext, bool>)null;

        public static List<SectionItem> Items(params string[] keys) => keys.Select(k => new SectionItem(k)).ToList();
    }
}
