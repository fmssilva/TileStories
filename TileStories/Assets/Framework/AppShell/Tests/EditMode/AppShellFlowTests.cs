using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The launch and the first pages (the Lab's guidance/service.js gdLaunch, gdPagesRun ... gdPagesDone, gdCam*, gdPagesEntry; screen/start.js;
    // screen/choose.js chooseDone; feedback.js's consent gate; ar-states.js arNow; world/wall-welcome.js wlEntry; test9l's gd8 scenes and
    // test15q's consent-at-Start kernels; round L3g, the entry rethought): the Lab's 38 scripted runs (a first run, Guide me / On my own,
    // the camera allowed, refused then the photo or Explore, Settings, asked again; Continue without camera and the wall's Turn on the
    // camera; Skip on Choose's pages; an authored Next-and-How button; the layouts; the pages Off; later launches; Remember Off; Start Off;
    // no metrics; the consent unanswered; See the welcome again) replayed step by step against the Lab's own state after each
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
            OnboardingQuestions.Register(c.Sections, () => new OnboardingFacts { Settings = c.Onboarding, Asked = s.Asked, WallHasInterests = false, Languages = 2 });
            return (s, c);
        }

        private static string Line(AppFlowState s, AppFlowConfig c)
        {
            var r = s.Pages;
            string pages = r == null ? "" : string.Join(",", r.Run) + "@" + r.I + (r.Cam != "" ? "/" + r.Cam : "") + (r.How ? "/how" : "") + (r.Skipped ? "/skipped" : "") +
                (r.Wait ? "/wait" : "") + (r.Entry != "" ? "/" + r.Entry : "");
            var m = s.Visitor.Pages;
            string mem = m == null ? "" : m.Visit + (m.How ? "/how" : "") + (m.Skipped ? "/skipped" : "") + (m.Entry != "" ? "/" + m.Entry + (m.EntryUsed ? "/used" : "") : "");
            string start = s.Router.View == RouterRule.Start ? "holds" + (s.StartHeld ? "H" : "") + (s.StartReady ? "R" : "") : "";
            string cam = AppFlowRule.CameraWord(s.Camera) + (s.CamLater ? "+later" : "");
            return string.Join("|", s.Router.View, string.Join(",", s.Router.Screens), pages, AppFlowRule.PageNow(s, c).Id, cam,
                (AppFlowRule.CameraOn(s, c) ? "1" : "0") + (AppFlowRule.ArOn(s, c) ? "1" : "0"), s.Asked ? 1 : 0, s.Audience, s.ConsentShowing ? 1 : 0, mem, start,
                s.StartTimer ? 1 : 0, string.Join(" ", s.Events));
        }

        [Test]
        public void FirstPages_TheLabsRuns_EveryStepTheLabsState()
        {
            Assert.AreEqual(38, LabAppShellFixture.FlowScripts.Length);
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
                    if (k == "pg_camera" || k == "pg_hello") c.Pages = c.Pages.Select(p => p.Id == k ? new FirstPage(p.Id, p.Page, false) : p).ToList();
                    else if (k == "noCam") c.Main.noCam = v;
                    else if (k == "camPerm") s.Camera = v == "allowed" ? CameraPermission.Allowed : CameraPermission.Denied;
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
                case "hold": AppFlowRule.Hold(s, c); break;
                case "ready": AppFlowRule.Ready(s, c); break;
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
                case "later": AppFlowRule.CamLater(s, c); break;
                case "cgain": AppFlowRule.CamAgain(s, c); break;
                case "offgo": AppFlowRule.CamOffGo(s, c); break;
                case "entry": AppFlowRule.Entry(s, c, arg); break;
                case "welcome": s.Events.Add("welcome=" + AppFlowRule.TakeEntry(s.Visitor)); break;
                case "again": AppFlowRule.Again(s, c); break;
                case "preview": AppFlowRule.PagesStart(s, c, AppFlowRule.PagesRun(s, c), 0, "", true); break;
                default: Assert.Fail("no op " + op); break;
            }
        }

        private static void HandOver(AppFlowState s, AppFlowConfig c)
        {
            AppFlowRule.Hold(s, c);
            AppFlowRule.Ready(s, c);
        }

        [Test]
        public void Relaunch_NothingOfTheScreenResumes_TheHomeByTheCamera_ThePagesOnlyUntilDone()
        {
            var (s, c) = Make(new LabShell());
            AppFlowRule.Launch(s, c, false);
            HandOver(s, c);
            AppFlowRule.ConsentAnswered(s, "yes");
            RouterRule.Go(s.Router, "you", c.Screens);
            RouterRule.SetOverlay(s.Router, "settings", true, c.Overlays);
            // killed mid-pages: nothing was remembered, so the next launch (a later one) shows Start and the pages again (the Lab's
            // P.gdVisitor.pages "earlier" stand-in is a Lab tool's; README §9: Unity runs them again when never done)
            AppFlowRule.Launch(s, c, true);
            Assert.AreEqual("start", s.Router.View);
            Assert.IsEmpty(s.Router.Screens, "a relaunch starts a new history");
            Assert.IsEmpty(s.Router.History, "...and an empty path (MD-547)");
            Assert.IsEmpty(s.Router.Overlays, "and no overlay");
            Assert.IsTrue(s.StartFirst, "the pages were never done: a first run's Start");
            HandOver(s, c);
            Assert.AreEqual("pg_choose:@look", AppFlowRule.PageNow(s, c).Id, "the choices come first");
            Assert.IsFalse(s.ConsentShowing, "the consent answered once is not asked again");
            Assert.IsFalse(s.Pages.Wait, "and nothing waits under it");
            Assert.AreEqual(2, s.Visitor.Visits);
            // a new install whose phone already allows the camera (Unity reads the permission): no camera page
            var (s2, c2) = Make(new LabShell());
            AppFlowRule.Launch(s2, c2, false, CameraPermission.Allowed);
            HandOver(s2, c2);
            Assert.AreEqual("pg_choose:@look,pg_choose:@visit,pg_hello", string.Join(",", s2.Pages.Run), "the choices, then Azu's welcome");
            // a later launch, Start Off, the camera refused: the wall's photo (Explore only when Without the camera says so)
            var (s3, c3) = Make(new LabShell());
            c3.Start.on = false;
            AppFlowRule.Launch(s3, c3, true, CameraPermission.Denied);
            Assert.AreEqual("main", s3.Router.View, "the flat wall: the photo under a mark");
            Assert.IsTrue(AppFlowRule.CameraOn(s3, c3) && !AppFlowRule.ArOn(s3, c3));
            var (s5, c5) = Make(new LabShell());
            c5.Start.on = false;
            c5.Main.noCam = "explore";
            AppFlowRule.Launch(s5, c5, true, CameraPermission.Denied);
            Assert.AreEqual("explore", s5.Router.View);
            Assert.IsFalse(AppFlowRule.CameraOn(s5, c5));
            // a returning visitor keeps their answer: Who's exploring asked once, never again at a later launch
            var (s4, c4) = Make(new LabShell());
            AppFlowRule.Launch(s4, c4, false, CameraPermission.Allowed);
            HandOver(s4, c4);
            AppFlowRule.Next(s4, c4);
            AppFlowRule.Pick(s4, "audience", "fun");
            AppFlowRule.Next(s4, c4);
            AppFlowRule.Entry(s4, c4, "own");
            Assert.IsNull(s4.Pages, "the pages ended on the wall");
            Assert.AreEqual("own", AppFlowRule.TakeEntry(s4.Visitor), "the wall's welcome takes the answer");
            Assert.AreEqual("", AppFlowRule.TakeEntry(s4.Visitor), "once");
            AppFlowRule.Launch(s4, c4, true);
            Assert.IsTrue(s4.Asked && s4.Audience == "fun" && !s4.StartFirst, "a later launch: the answer kept, Start then the wall");
            Assert.AreEqual("", AppFlowRule.TakeEntry(s4.Visitor), "an earlier visit's answer is never taken again");
        }

        [Test]
        public void WallWelcome_TheAnswerToAzusWelcome_TheDoorItOpens_TheLabsAnswers()
        {
            Assert.AreEqual(6, LabAppShellFixture.WelcomeCases.Length);
            foreach (string c in LabAppShellFixture.WelcomeCases)
            {
                string[] k = c.Split('=')[0].Split(',');
                Assert.AreEqual(c.Split('=')[1], AppFlowRule.WelcomeDoor(k[0], k[1] == "1"), c);
            }
            // the answer is this visit's: an earlier visit's, never taken
            var v = new VisitorMemory { Visits = 2, Pages = new PagesMemory { Visit = 1, Entry = "own" } };
            Assert.AreEqual("", AppFlowRule.TakeEntry(v), "the answer of visit 1 at visit 2");
            v.Visits = 1;
            Assert.AreEqual("own", AppFlowRule.TakeEntry(v));
            Assert.AreEqual("", AppFlowRule.TakeEntry(v), "once");
            Assert.AreEqual("", AppFlowRule.TakeEntry(new VisitorMemory()), "no pages yet");
        }
    }
}
