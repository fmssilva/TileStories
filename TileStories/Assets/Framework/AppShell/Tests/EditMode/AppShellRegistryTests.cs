using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The screens' registries against the Lab's fixture.
    // The screens' registries (the Lab's screen/router.js screenDef, overlayDef, sectionDef, sectionsOf; round L2c's three hosts on one
    // item list; test15o's shell_lists and shell_bar kernels): the Lab's screens, overlays and sections registered; Choose's questions over
    // every where-to-ask case, Settings' areas and Explore's sections per audience compared with the Lab's own sectionsOf; the action bar
    // through ItemListRule; the foot control slot
    [Category("AppShell")]
    public class AppShellRegistryTests
    {
        [Test]
        public void Registries_TheLabsScreensOverlaysAndSections_EachOnceWithItsName()
        {
            var shell = new LabShell();
            Assert.AreEqual(17, shell.Screens.All.Count);
            CollectionAssert.AreEquivalent(new[] { "compare", "kpage", "model", "pano", "viewer" }, shell.Screens.All.Where(s => s.Over == "main").Select(s => s.Key),
                "the pages drawn in the main screen's frame");
            Assert.AreEqual(7, shell.Overlays.All.Count);
            CollectionAssert.AreEqual(LabShell.ChromeOverlays, shell.Overlays.All.Where(o => o.HidesChrome).Select(o => o.Key).OrderBy(k => k == "ask" ? 0 : k == "settings" ? 1 : 2));
            CollectionAssert.IsEmpty(shell.Screens.Problems());
            var e = Assert.Throws<ArgumentException>(() => shell.Screens.Register(new ScreenDef("you", "Another you")));
            StringAssert.Contains("\"you\" is registered twice (You; Another you)", e.Message);
            Assert.Throws<ArgumentException>(() => shell.Overlays.Register(new OverlayDef("", "No key")));
            var s2 = new ScreenRegistry();
            s2.Register(new ScreenDef("x", ""));
            CollectionAssert.AreEqual(new[] { "screens: \"x\" has no name for the Editor" }, s2.Problems());
            // every Lab section: its name, line, own switch, fixed reason and offers as the Lab declares them
            foreach (var x in LabAppShellFixture.Sections)
            {
                var d = shell.Sections.Find(x.Host, x.Key);
                Assert.IsNotNull(d, x.Host + " › " + x.Key);
                Assert.AreEqual(x.Name + "|" + x.Line + "|" + (x.On != "") + "|" + x.Fixed + "|" + x.Offers,
                    d.Name + "|" + d.Line + "|" + (d.Switch != null) + "|" + d.Fixed + "|" + (d.Offers != null), x.Host + " › " + x.Key);
                Assert.AreEqual(x.Page, d.Page, x.Host + " › " + x.Key + ": its page");
            }
            Assert.Throws<ArgumentException>(() => shell.Sections.Register("settings", new SectionDef("look", "Look again")));
            CollectionAssert.AreEqual(new[] { "style", "length", "interests", "aud", "mode", "text", "lang" }, shell.Sections.Of(SectionRegistry.Onboarding).Select(d => d.Key), "the Lab's registration order");
        }

        [Test]
        public void Choose_EveryWhereToAskCase_TheLabsQuestionsAndRuns()
        {
            var shell = new LabShell();
            var order = new Dictionary<string, string[]>
            {
                ["def"] = new[] { "style", "mode", "text", "aud", "lang", "length", "interests" }, ["rev"] = new[] { "length", "interests", "lang", "aud", "text", "mode", "style" },
            };
            Assert.AreEqual(3240, LabAppShellFixture.ChooseCases.Length);
            foreach (string c in LabAppShellFixture.ChooseCases)
            {
                string[] k = c.Split('=')[0].Split(','), want = c.Split('=')[1].Split('|');
                var o = new OnboardingSettings
                {
                    askStyle = k[1][0] == '1', askMode = k[1][1] == '1', askText = k[1][2] == '1', askLang = k[2][0] == '1',
                    askLength = k[3], askInterests = k[4], askAudience = k[5],
                    questions = order[k[0] == "rev" ? "rev" : "def"].Select(q => new SectionItem(q, !(k[0] == "off" && q == "length"))).ToList(),
                };
                shell.Facts.Settings = o;
                shell.Facts.Asked = k[6] == "1";
                shell.Facts.WallHasInterests = k[7] != "0";
                shell.Facts.Languages = k[2][1] - '0';
                bool all = k[8] == "1";
                Assert.AreEqual(want[0], string.Join(",", ChooseRule.Questions(o, shell.Sections, all)), c);
                o.layout = "each";
                Assert.AreEqual(want[1], string.Join(",", ChooseRule.Run(o, shell.Sections, all)), c + " (one a page)");
                o.layout = "one";
                Assert.AreEqual(want[2], string.Join(",", ChooseRule.Run(o, shell.Sections, all)), c + " (one page)");
                o.layout = "two";
                Assert.AreEqual(want[3], string.Join(",", ChooseRule.Run(o, shell.Sections, all)), c + " (the look and the visit)");
            }
            Assert.AreEqual("visit", OnboardingQuestions.PageOf(shell.Sections, "nowhere"), "a question with no page sits on the visit's (the Lab's chsPageOf)");
            Assert.AreEqual("look", OnboardingQuestions.PageOf(shell.Sections, "mode"));
            var dims = new ScopeDimensions(new[] { "premium", "playful" }, new[] { "light", "dark" }, new[] { "en" }, new[] { "expert", "fun" }, new[] { "quick", "normal", "deep" });
            CollectionAssert.AreEqual(new[] { "premium", "playful" }, OnboardingQuestions.Options("style", dims, null));
            CollectionAssert.AreEqual(new[] { "quick", "normal", "deep" }, OnboardingQuestions.Options("length", dims, null), "How long's options are the depths");
            CollectionAssert.AreEqual(new[] { "tiles" }, OnboardingQuestions.Options("interests", dims, new[] { "tiles" }));
            CollectionAssert.AreEqual(LabAppShellFixture.OnboardingQuestions, new OnboardingSettings().questions.Select(q => q.section));
            var lab = new OnboardingSettings();
            Assert.AreEqual(LabAppShellFixture.AskAudience + LabAppShellFixture.AskLength + LabAppShellFixture.AskInterests + LabAppShellFixture.Layout + LabAppShellFixture.AskStyle +
                LabAppShellFixture.AskMode + LabAppShellFixture.AskText + LabAppShellFixture.AskLang, lab.askAudience + lab.askLength + lab.askInterests + lab.layout + lab.askStyle +
                lab.askMode + lab.askText + lab.askLang, "D.app.onboarding's defaults");
            Assert.AreEqual(LabAppShellFixture.NoCam, new MainScreenSettings().noCam, "D.app.main.noCam");
            CollectionAssert.AreEqual(LabAppShellFixture.QuickIcons.Select(q => q.Action + q.Icon + q.Word), lab.quickIcons.Select(q => q.action + q.icon + q.word));
        }

        [Test]
        public void Settings_TheLabsAreas_ByTheirSwitches_AFixedAreaNeverOff()
        {
            var shell = new LabShell();
            CollectionAssert.AreEqual(LabAppShellFixture.SettingsAreas, new SettingsScreenSettings().areas.Select(a => a.section), "D.app.settings.areas");
            var byCase = LabAppShellFixture.SettingsCases.ToDictionary(c => c.Split('=')[0], c => c.Split('=')[1]);
            foreach (var kv in byCase)
            {
                string[] k = kv.Key.Split(',');
                shell.Settings.wall = k[1] == "1";
                shell.Settings.help = k[2] == "1";
                shell.Settings.downloads = k[3] == "1";
                var areas = LabShell.Items(LabAppShellFixture.SettingsAreas);
                if (k[0] == "soundFirst") { areas.Remove(areas.First(a => a.section == "sound")); areas.Insert(0, new SectionItem("sound")); }
                if (k[0] == "lookOff") areas.First(a => a.section == "look").on = false;
                string mine = string.Join(",", SectionRule.Shown(areas, shell.Sections, SectionRegistry.Settings));
                // the deliberate difference: the Lab's sectionsOf drops an Off item even when the section is fixed (its Editor never
                // writes one); here a fixed area always shows, in its place: the same as the case with it On
                string want = k[0] == "lookOff" ? byCase["def," + k[1] + "," + k[2] + "," + k[3]] : kv.Value;
                Assert.AreEqual(want, mine, kv.Key);
            }
            shell.Settings.wall = shell.Settings.help = shell.Settings.downloads = true;
            var missing = LabShell.Items("visit", "wall", "guide", "help", "nonsense", "visit");
            CollectionAssert.AreEqual(new[] { "visit", "wall", "guide", "help", "look", "sound" }, SectionRule.Shown(missing, shell.Sections, SectionRegistry.Settings),
                "the fixed areas missing from the list show at its end");
            CollectionAssert.AreEqual(new[]
            {
                "Settings › Areas: \"nonsense\" is not a section of settings (no feature registers it)", "Settings › Areas: Your visit is listed twice (the first counts)",
                "Settings › Areas: Look and reading is missing; it shows at the end (The text size is never hidden (accessibility).)",
                "Settings › Areas: Sound and motion is missing; it shows at the end (Reduce motion is never hidden (accessibility).)",
            }, SectionRule.Problems(missing, shell.Sections, SectionRegistry.Settings, "Settings › Areas"));
        }

        [Test]
        public void Explore_EachAudiencesOrder_ByTheSwitchesTheCameraAndTheWall()
        {
            var shell = new LabShell();
            CollectionAssert.AreEqual(LabAppShellFixture.ExploreExpert, ExploreSections.Defaults("expert").Select(s => s.section));
            CollectionAssert.AreEqual(LabAppShellFixture.ExploreFun, ExploreSections.Defaults("fun").Select(s => s.section));
            CollectionAssert.AreEqual(LabAppShellFixture.ExploreExpert, ExploreSections.For(new ExploreScreenSettings(), "family").Select(s => s.section), "an unknown audience: Expert's");
            var own = new ExploreScreenSettings { sections = { new SectionCell { key = "fun", items = LabShell.Items("games", "place") } } };
            CollectionAssert.AreEqual(new[] { "games", "place" }, ExploreSections.For(own, "fun").Select(s => s.section));
            Assert.AreEqual(64, LabAppShellFixture.ExploreCases.Length);
            foreach (string c in LabAppShellFixture.ExploreCases)
            {
                string[] k = c.Split('=')[0].Split(',');
                shell.Explore.places = k[1] == "1";
                shell.Explore.tours = k[2] == "1";
                shell.Explore.stories = k[3] == "1";
                shell.CameraOn = k[4] == "1";
                shell.Wall = k[5];
                Assert.AreEqual(c.Split('=')[1], string.Join(",", SectionRule.Shown(ExploreSections.For(shell.Explore, k[0]), shell.Sections, SectionRegistry.Explore)), c);
            }
        }

        [Test]
        public void ActionBar_TheLabsBar_ThroughItemListRule_SixOnFiveShown()
        {
            var registry = new ActionRegistry();
            foreach (var a in LabAppShellFixture.Actions)
                registry.Register(new ActionDef(a.Key, a.Name, a.Icon, a.Word, c => true, scopes: a.Scopes.Split(',').Select(Scope).ToList()));
            var spec = new ItemListSpec("Action bar › Buttons", ActionScope.App, ActionBarRule.Max, "button");
            Assert.AreEqual(LabAppShellFixture.MainBarMax, ActionBarRule.Max);
            var bar = new MainScreenSettings().buttons;
            CollectionAssert.AreEqual(LabAppShellFixture.MainBar.Select(b => b.Action + b.Icon + b.Word), bar.Select(b => b.action + b.icon + b.word), "D.app.main.buttons.items");
            var shown = ItemListRule.Resolve(bar, registry, spec, new ActionContext()).Shown.Select(s => s.Action).ToList();
            CollectionAssert.AreEqual(new[] { "explore", "menu", "you" }, shown, "shell_bar: Explore · ✦ · You");
            Assert.IsTrue(ActionBarRule.Shows(shown.Count) && ActionBarRule.GuideInBar(shown, true) && !ActionBarRule.GuideInBar(shown, false));
            foreach (string k in new[] { "album", "settings", "map" }) bar.Add(new ItemRef(k));
            var six = ItemListRule.Resolve(bar, registry, spec, new ActionContext());
            Assert.AreEqual("explore,menu,you,album,settings", string.Join(",", six.Shown.Select(s => s.Action)), "shell_bar: 6 on, 5 shown");
            Assert.AreEqual(ItemProblemKind.OverCap, six.Problems.Single().Kind, "the Editor warns, never a lock");
            bar.Add(new ItemRef("card"));
            Assert.AreEqual(ItemProblemKind.WrongList, ItemListRule.Problems(bar, registry, spec).First().Kind, "a place's action is not the bar's");
            Assert.IsFalse(ActionBarRule.Shows(1), "fewer than two: no bar");
            Assert.IsFalse(ActionBarRule.GuideInBar(new[] { "menu" }, true), "the ✦ stands in a bar that shows");
        }

        [Test]
        public void ActionBar_OnTheWallsHomeOnly_TheTopHidesUnderATap_TheMiniTakesTheBarsPlace()
        {
            var overlays = new OverlayRegistry();
            AppShellRegistrations.Register(overlays);
            GuideRegistrations.Register(overlays);
            RouterState S(string view, string stop, params string[] open) => new RouterState { View = view, Stop = stop, Overlays = open.ToList() };
            Assert.IsTrue(ActionBarRule.BarShows(S(RouterRule.Main, RouterRule.Closed), true, false, overlays), "the wall's home");
            Assert.IsTrue(ActionBarRule.BarShows(S(RouterRule.Main, RouterRule.Peek), true, true, overlays), "a peek while the tour plays: the Mini's stop");
            Assert.IsFalse(ActionBarRule.BarShows(S(RouterRule.Main, RouterRule.Closed), true, true, overlays), "the tour plays: no bar");
            Assert.IsFalse(ActionBarRule.BarShows(S(RouterRule.Main, RouterRule.Closed), false, false, overlays), "the camera off: no bar");
            Assert.IsFalse(ActionBarRule.BarShows(S(RouterRule.Explore, RouterRule.Closed), true, false, overlays), "another screen");
            Assert.IsFalse(ActionBarRule.BarShows(S(RouterRule.Main, RouterRule.Half), true, false, overlays), "a card half open");
            Assert.IsFalse(ActionBarRule.BarShows(S(RouterRule.Main, RouterRule.Closed, "settings"), true, false, overlays), "Settings covers the chrome");
            Assert.IsTrue(ActionBarRule.BarShows(S(RouterRule.Main, RouterRule.Closed, GuideActions.Panel), true, false, overlays), "the guide's panel keeps the bar");
            Assert.IsTrue(ActionBarRule.TopShows(S(RouterRule.Main, RouterRule.Closed), true, false, overlays));
            Assert.IsFalse(ActionBarRule.BarShows(S(RouterRule.Main, RouterRule.Closed), true, true, overlays) == ActionBarRule.TopShows(S(RouterRule.Main, RouterRule.Closed), true, false, overlays),
                "WP-115: the tour hides the bar, the top line stays while the guide talks");
            Assert.IsFalse(ActionBarRule.TopShows(S(RouterRule.Main, RouterRule.Closed), true, true, overlays), "a tap's panel covers the top line");
            Assert.IsTrue(ActionBarRule.TopShows(S(RouterRule.Main, RouterRule.Half), true, false, overlays), "WP-115: the card at Half leaves the top line");
            Assert.IsFalse(ActionBarRule.TopShows(S(RouterRule.Main, RouterRule.Full), true, false, overlays), "WP-126: the card at Full covers it");
            Assert.IsTrue(ActionBarRule.TopShows(S(RouterRule.Main, RouterRule.Full), true, false, overlays, wide: true), "LY-18: a tablet keeps it at Full");
            Assert.IsTrue(ActionBarRule.BarShows(S(RouterRule.Main, RouterRule.Full), true, false, overlays, besideCard: true), "LY-19: beside a tablet's side card");
            Assert.IsFalse(ActionBarRule.BarShows(S(RouterRule.Main, RouterRule.Full), true, true, overlays, besideCard: true), "...but not while the tour plays");
            Assert.IsFalse(ActionBarRule.TopShows(S(RouterRule.Main, RouterRule.Closed, "settings"), true, false, overlays), "Settings covers the top line");
            Assert.IsTrue(ActionBarRule.MiniReplacesBar(RouterRule.Peek, false, ActionBarRule.MiniInBar), "the Mini in the bar's place");
            Assert.IsFalse(ActionBarRule.MiniReplacesBar(RouterRule.Peek, false, ActionBarRule.MiniAbove), "above the bar: the bar stays");
            Assert.IsTrue(ActionBarRule.MiniReplacesBar(RouterRule.Closed, true, ActionBarRule.MiniAbove), "a card on the wall always takes the bar's place");
            Assert.IsFalse(ActionBarRule.MiniReplacesBar(RouterRule.Closed, false, ActionBarRule.MiniInBar), "no Mini: the bar");
            Assert.AreEqual(ActionBarRule.MiniInBar, new MainScreenSettings().miniPlayer, "the Lab's default: in the bar");
        }

        private static ActionScope Scope(string s) => s == "place" ? ActionScope.Place : s == "guide" ? ActionScope.Guide : ActionScope.App;

        [Test]
        public void FootSlot_OneControlOnScreen_TheNewestWins_TheWallsHomeKeepsIt()
        {
            var r = new FootControlRegistry();
            r.Register(new FootControlDef("time", "The time control", "WallTime"));
            r.Register(new FootControlDef("city", "Today's city bar", "Geo"));
            r.Register(new FootControlDef("loupe", "The time loupe", "Find"));
            var s = new FootSlotState();
            // the Lab's pairs (time-control.js tcShow closes the city bar; map-layers.js mlOpen closes the time control; time-loupe.js
            // tlOpen closes the time control) ...
            Assert.AreEqual("", FootControlSlot.Open(s, "time", r));
            Assert.AreEqual("time", FootControlSlot.Open(s, "city", r), "Today's city takes the time control's place");
            Assert.AreEqual("city", FootControlSlot.Open(s, "time", r), "Through time takes the city bar's place");
            Assert.AreEqual("time", FootControlSlot.Open(s, "loupe", r), "the loupe takes the time control's place");
            // ... and where the Lab lets two stand (the loupe beside the city bar, the time control over the loupe): one here too
            Assert.AreEqual("loupe", FootControlSlot.Open(s, "city", r), "decided: one control for all three (the Lab keeps the loupe)");
            Assert.AreEqual("", FootControlSlot.Open(s, "city", r), "the same control again: nothing leaves");
            Assert.IsFalse(FootControlSlot.Close(s, "time"));
            Assert.IsTrue(FootControlSlot.Close(s, "city"));
            Assert.AreEqual("", s.Open);
            Assert.Throws<ArgumentException>(() => FootControlSlot.Open(s, "compass", r), "a domain with no registered control");
            // leaving the wall's home closes it, unless a scene holds it (a journey's time control)
            FootControlSlot.Open(s, "time", r);
            Assert.AreEqual("", FootControlSlot.ScreenChanged(s, FootControlSlot.OnWallHome("main", "closed")));
            Assert.AreEqual("time", FootControlSlot.ScreenChanged(s, FootControlSlot.OnWallHome("main", "half")), "a card opened");
            FootControlSlot.Open(s, "time", r, byScene: true);
            Assert.AreEqual("", FootControlSlot.ScreenChanged(s, FootControlSlot.OnWallHome("explore", "closed")), "the journey's scene holds it");
            Assert.AreEqual("time", FootControlSlot.Open(s, "loupe", r), "a visitor's open still takes its place");
            Assert.IsFalse(s.HeldByScene);
        }
    }
}
