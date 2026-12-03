using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The launch and the first pages (the Lab's guidance/service.js gdLaunch, gdPagesRun ... gdPagesDone, gdCam*; screen/start.js; screen/
    // choose.js chooseDone; feedback.js's consent gate; test9l's gd8 scenes and test15q's consent-at-Start kernels): the Lab's 22 scripted
    // runs (a first run, the camera allowed, refused then Explore, Settings, Try again; Skip; Show me how it works; Who's exploring at the
    // start; one question a page; no Choose question; the camera's page Off; the pages Off; a later launch; Remember Off; Start Off; no
    // metrics; the consent unanswered; See the welcome again, twice; Who's exploring's question Off) replayed step by step against the Lab's own state after each
    [Category("AppShell")]
    public class AppShellFlowTests
    {
        private static (AppFlowState, AppFlowConfig) Make(LabShell shell)
        {
            var s = new AppFlowState();
            var c = new AppFlowConfig
            {
                Screens = shell.Screens, Overlays = shell.Overlays, Sections = new SectionRegistry(),
                Pages = LabAppShellFixture.Pages.Select(p => new FirstPage(p.Id, p.Page, p.On)).ToList(),
            };
            c.Start.hold = LabAppShellFixture.StartHold;
            OnboardingQuestions.Register(c.Sections, () => new OnboardingFacts { Settings = c.Onboarding, Asked = s.Asked, WallHasInterests = false });
            return (s, c);
        }

        private static string Line(AppFlowState s, AppFlowConfig c)
        {
            var r = s.Pages;
            string pages = r == null ? "" : string.Join(",", r.Run) + "@" + r.I + (r.Cam != "" ? "/" + r.Cam : "") + (r.How ? "/how" : "") + (r.Skipped ? "/skipped" : "");
            var m = s.Visitor.Pages;
            string mem = m == null ? "" : m.Visit + (m.How ? "/how" : "") + (m.Skipped ? "/skipped" : "");
            string start = s.Router.View == RouterRule.Start ? (s.StartFirst ? "button" : "holds") : "";
            return string.Join("|", s.Router.View, string.Join(",", s.Router.History), pages, AppFlowRule.PageNow(s, c).Id, AppFlowRule.CameraWord(s.Camera),
                s.Asked ? 1 : 0, s.Audience, s.ConsentShowing ? 1 : 0, mem, start, s.StartTimer ? 1 : 0, string.Join(" ", s.Events));
        }

        [Test]
        public void FirstPages_TheLabsRuns_EveryStepTheLabsState()
        {
            Assert.AreEqual(22, LabAppShellFixture.FlowScripts.Length);
            CollectionAssert.AreEqual(LabAppShellFixture.PageOrder, new AppFlowConfig().Pages.Select(p => p.Id), "the First pages group's order");
            Assert.AreEqual(LabAppShellFixture.StartHold, new StartScreenSettings().hold);
            foreach (var (name, ops, after) in LabAppShellFixture.FlowScripts)
            {
                var (s, c) = Make(new LabShell());
                for (int i = 0; i < ops.Length; i++)
                {
                    s.Events.Clear();
                    Play(s, c, ops[i]);
                    Assert.AreEqual(after[i], Line(s, c), name + ", step " + (i + 1) + " (" + ops[i] + ")");
                }
            }
        }

        // One scripted thing the visitor or the phone does, as the host would call the rule
        private static void Play(AppFlowState s, AppFlowConfig c, string op)
        {
            string[] a = op.Split(':');
            string arg = a.Length > 1 ? a[1] : "";
            switch (a[0])
            {
                case "cfg":
                    string k = arg.Split('=')[0], v = arg.Split('=')[1];
                    if (k == "pg_camera") c.Pages = c.Pages.Select(p => p.Id == "pg_camera" ? new FirstPage(p.Id, p.Page, false) : p).ToList();
                    else if (k == "pages") c.PagesOn = false;
                    else if (k == "questions") c.Onboarding.questions = v.Split(',').Select(q => new SectionItem(q)).ToList();
                    else if (k == "remember") c.Remember = false;
                    else if (k == "start") c.Start.on = false;
                    else if (k == "metrics") c.MetricsOn = false;
                    else if (k == "askAudience") c.Onboarding.askAudience = v;
                    else if (k == "askLength") c.Onboarding.askLength = v;
                    else if (k == "askStyle") c.Onboarding.askStyle = v == "true";
                    else if (k == "layout") c.Onboarding.layout = v;
                    else Assert.Fail("no cfg " + k);
                    break;
                case "launch": AppFlowRule.Launch(s, c, arg == "later"); break;
                case "startgo": AppFlowRule.StartGo(s, c); break;
                case "hold": AppFlowRule.Hold(s, c); break;
                case "consent": AppFlowRule.ConsentAnswered(s, arg); break;
                case "next": AppFlowRule.Next(s, c); break;
                case "how": AppFlowRule.Next(s, c, how: true); break;
                case "skip": AppFlowRule.Skip(s, c); break;
                case "pick": AppFlowRule.Pick(s, arg.Split('=')[0], arg.Split('=')[1]); break;
                case "cam": AppFlowRule.CamAsk(s); break;
                case "answer": AppFlowRule.CamAnswer(s, c, arg == "yes"); break;
                case "settings": AppFlowRule.CamSettings(s); break;
                case "switch": AppFlowRule.CamSwitch(s); break;
                case "back": AppFlowRule.CamBack(s, c); break;
                case "retry": AppFlowRule.CamRetry(s); break;
                case "explore": AppFlowRule.CamExplore(s, c); break;
                case "again": AppFlowRule.Again(s, c); break;
                default: Assert.Fail("no op " + op); break;
            }
        }

        [Test]
        public void Relaunch_NothingOfTheScreenResumes_TheHomeByTheCamera_ThePagesOnlyUntilDone()
        {
            var (s, c) = Make(new LabShell());
            AppFlowRule.Launch(s, c, false);
            AppFlowRule.StartGo(s, c);
            AppFlowRule.ConsentAnswered(s, "yes");
            RouterRule.Go(s.Router, "you", c.Screens);
            RouterRule.SetOverlay(s.Router, "settings", true, c.Overlays);
            // killed mid-pages: nothing was remembered, so the next launch (a later one) shows Start as a loader and no pages (the Lab's
            // P.gdVisitor.pages "earlier" stand-in is a Lab tool's; README §9: Unity runs them again when never done)
            AppFlowRule.Launch(s, c, true);
            Assert.AreEqual("start", s.Router.View);
            Assert.IsEmpty(s.Router.History, "a relaunch starts a new history");
            Assert.IsEmpty(s.Router.Overlays, "and no overlay");
            Assert.IsTrue(s.StartFirst, "the pages were never done: a first run's Start, with its button");
            AppFlowRule.StartGo(s, c);
            Assert.AreEqual("pg_hello", AppFlowRule.PageNow(s, c).Id);
            Assert.IsFalse(s.ConsentShowing, "the consent answered once is not asked again");
            Assert.AreEqual(2, s.Visitor.Visits);
            // a new install whose phone already allows the camera (Unity reads the permission): no camera page
            var (s2, c2) = Make(new LabShell());
            AppFlowRule.Launch(s2, c2, false, CameraPermission.Allowed);
            AppFlowRule.StartGo(s2, c2);
            Assert.AreEqual("pg_hello,pg_choose", string.Join(",", s2.Pages.Run));
            // a later launch, Start Off, the camera refused: Explore, not the wall without its picture
            var (s3, c3) = Make(new LabShell());
            c3.Start.on = false;
            AppFlowRule.Launch(s3, c3, true, CameraPermission.Denied);
            Assert.AreEqual("explore", s3.Router.View);
            // a returning visitor keeps their answer: Who's exploring asked once, never again at a later launch
            var (s4, c4) = Make(new LabShell());
            c4.Onboarding.askAudience = "start";
            AppFlowRule.Launch(s4, c4, false, CameraPermission.Allowed);
            AppFlowRule.StartGo(s4, c4);
            AppFlowRule.Next(s4, c4);
            AppFlowRule.Pick(s4, "audience", "fun");
            AppFlowRule.Next(s4, c4);
            Assert.IsNull(s4.Pages, "the pages ended on the wall");
            AppFlowRule.Launch(s4, c4, true);
            Assert.IsTrue(s4.Asked && s4.Audience == "fun" && !s4.StartFirst, "a later launch: the answer kept, Start as a loader");
        }
    }
}
