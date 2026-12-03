using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The consent's page, the privacy sheet, Hello and the entry flow over a memory store and a temp session folder.
    // The consent's page and its flow (M2b2): each step's words and buttons, the answer through ConsentFlowRule, the study's file
    // (a No writes none; a Yes writes `app consent` then `session start`), the privacy sheet's switch (Off stops the file; On after a
    // child's yes runs the child's steps again), Hello's buttons ending the pages, the frame's dots and language chip.
    [Category("AppShell")]
    public class ConsentViewTests
    {
        private MemoryCardStateStore _store;
        private ICardStateStore _before;
        private string _root, _rootBefore;
        private StudySession _sessionBefore;

        [SetUp]
        public void AFreshStoreSessionAndRouter()
        {
            _before = DeviceStateStore.Current;
            _rootBefore = DeviceStateStore.Root;
            _sessionBefore = AppMetrics.Session;
            _store = new MemoryCardStateStore();
            _root = Path.Combine(Path.GetTempPath(), "ts_consent_" + Guid.NewGuid().ToString("N"));
            DeviceStateStore.Current = _store;
            DeviceStateStore.Root = _root;
            AppMetrics.Session = new StudySession(() => DeviceStateStore.Current, () => DeviceStateStore.Root, AppMetricEvents.Build(), "1.0.0", 1);
            AppScreens.Boot();
        }

        [TearDown]
        public void GiveEverythingBack()
        {
            AppMetrics.Session = _sessionBefore;
            DeviceStateStore.Current = _before;
            DeviceStateStore.Root = _rootBefore;
            AppLaunchHost.ResetStaticState();
            AppConsent.ResetStaticState();
            AppScreens.ResetStaticState();
            ScreenRouter.ResetStaticState();
            if (Directory.Exists(_root)) Directory.Delete(_root, true);
        }

        private string[] Lines()
        {
            string folder = Path.Combine(_root, SessionFileSink.FolderName);
            return Directory.Exists(folder) ? Directory.GetFiles(folder).SelectMany(File.ReadAllLines).ToArray() : new string[0];
        }

        private static string Pairs(IEnumerable<string> lines) =>
            string.Join(",", lines.Select(l => SessionLineRule.Events(l, out _).Select(e => e.ToDictionary(p => p.Key, p => p.Value)).Select(d => d["feature"] + " " + d["ev"]).FirstOrDefault()));

        private static ConsentView View(List<ConsentTapResult> answers, Action more = null) =>
            new ConsentView(null, 13, false, answers.Add, more);

        private static List<string> LineWords(ConsentView v) => v.Lines.Query<TsText>().ToList().Select(t => t.Words).ToList();

        [Test]
        public void TheAdultsStep_HasTheAgeLine_FourLinesWithTheirMarks_YesNoAndBothLinks()
        {
            var v = View(new List<ConsentTapResult>());
            v.ShowStep(ConsentStep.Adult);
            Assert.AreEqual(4, v.Lines.childCount, "four short lines");
            Assert.AreEqual(4, v.Lines.Query<TsIcon>().ToList().Count, "each with its mark");
            Assert.IsFalse(v.AgeLine.ClassListContains(EntryPageView.Block + "__off"), "who may say yes alone shows");
            StringAssert.Contains("13", v.AgeLine.Words, "the age line names the age");
            Assert.IsFalse(v.MoreButton.parent.ClassListContains(EntryPageView.Block + "__off"), "More and A child show");
            Assert.AreEqual(AppWords.Get("fb_consent_yes"), v.YesButton.Words);
            Assert.AreEqual(AppWords.Get("fb_consent_no"), v.NoButton.Words);
            Assert.AreEqual("main", v.YesButton.Kind);
            Assert.AreEqual("outline", v.NoButton.Kind, "No an outline, never a hidden link");

            var study = new ConsentView(null, 18, true, null, null);
            study.ShowStep(ConsentStep.Adult);
            Assert.AreEqual(AppWords.Get("fb_consent_study_l0"), LineWords(study).First(), "study mode: the study's line first");
        }

        [Test]
        public void Yes_IsAnAdultsYes_No_IsANo()
        {
            var answers = new List<ConsentTapResult>();
            var yes = View(answers);
            yes.Tap(ConsentTap.Yes);
            var no = View(answers);
            no.Tap(ConsentTap.No);
            Assert.AreEqual(ConsentAnswer.Yes, answers[0].Answer);
            Assert.AreEqual(ConsentWho.Adult, answers[0].Who);
            Assert.AreEqual(ConsentAnswer.No, answers[1].Answer);
            yes.Tap(ConsentTap.Yes);
            Assert.AreEqual(2, answers.Count, "a closed page takes no second answer");
        }

        [Test]
        public void AChild_TheGuardiansStep_ThenTheChildsOwn_OnlyTheChildsYesIsAYes()
        {
            var answers = new List<ConsentTapResult>();
            var v = View(answers);
            v.Tap(ConsentTap.Child);
            Assert.AreEqual(ConsentStep.Guardian, v.Step);
            Assert.AreEqual(AppWords.Get("fb_guardian_line"), LineWords(v).First(), "the guardian's line first");
            Assert.IsTrue(v.MoreButton.parent.ClassListContains(EntryPageView.Block + "__off"), "no links on a child's step");
            Assert.AreEqual(AppWords.Get("fb_guardian_yes"), v.YesButton.Words);
            v.Tap(ConsentTap.Yes);
            Assert.AreEqual(ConsentStep.Assent, v.Step, "the guardian's yes is no yes yet: the child's own step");
            Assert.IsEmpty(answers, "nothing answered before the child's yes");
            CollectionAssert.AreEqual(new[] { "fb_assent_l1", "fb_assent_l2", "fb_assent_l3" }.Select(AppWords.Get).ToList(), LineWords(v), "the child's three lines");
            v.Tap(ConsentTap.Yes);
            Assert.AreEqual(ConsentWho.GuardianAssent, answers.Single().Who);

            foreach (var at in new[] { ConsentStep.Guardian, ConsentStep.Assent })
            {
                var said = new List<ConsentTapResult>();
                var n = View(said);
                n.ShowStep(at);
                n.Tap(ConsentTap.No);
                Assert.AreEqual(ConsentAnswer.No, said.Single().Answer, at + "'s No is a No");
            }
        }

        [Test]
        public void TheFlow_ANo_WritesNoFile_AndHelloIsNext_AYes_WritesConsentThenSessionStart()
        {
            AppLaunchHost.Begin(_store, new AppScreensSettings());
            AppLaunchHost.StartGo();
            Assert.IsTrue(AppLaunchHost.State.ConsentShowing);
            AppLaunchHost.Answer(false, ConsentWho.None);
            Assert.IsEmpty(Lines(), "a No: no session file, nothing logged");
            Assert.IsFalse(AppLaunchHost.State.ConsentShowing);
            Assert.AreEqual(AppLaunchHost.HelloPage, AppFlowRule.PageNow(AppLaunchHost.State, new AppFlowConfig()).Page, "Hello next");

            // - a fresh visitor: a Yes
            _store = new MemoryCardStateStore();
            DeviceStateStore.Current = _store;
            AppLaunchHost.Begin(_store, new AppScreensSettings());
            AppLaunchHost.StartGo();
            Assert.IsTrue(AppLaunchHost.State.ConsentShowing, "never answered: asked");
            AppLaunchHost.Answer(true, ConsentWho.GuardianAssent);
            Assert.AreEqual("app consent,session start", Pairs(Lines()), "the Yes writes app consent, then session start");
            StringAssert.Contains("guardian + assent", Lines()[0], "who said yes");
            AppLaunchHost.PagesNext(true);
            Assert.AreEqual(AppLaunchHost.ChoosePage, AppFlowRule.PageNow(AppLaunchHost.State, new AppFlowConfig()).Page, "Hello's Let's go: Choose");
            AppLaunchHost.PagesNext(false);
            Assert.IsNull(AppLaunchHost.State.Pages, "Choose's Let's go ends the pages on the wall (the camera allowed)");
            Assert.IsTrue(_store.TryGet(GuideRegistrations.PagesHow, out string how) && how == "1", "Show me how it works remembered");

            // - a later launch: the consent was answered, the pages were seen
            AppLaunchHost.Begin(_store, new AppScreensSettings());
            AppLaunchHost.Hold();
            Assert.IsFalse(AppLaunchHost.State.ConsentShowing, "answered once: not asked again");
            Assert.IsNull(AppLaunchHost.State.Pages, "and no pages");
        }

        [Test]
        public void KilledOnHello_TheNextLaunchRunsThePagesAgain_AndMetricsOff_AsksNothing()
        {
            AppLaunchHost.Begin(_store, new AppScreensSettings());
            AppLaunchHost.StartGo();
            AppLaunchHost.Answer(false, ConsentWho.None);
            Assert.IsNotNull(AppLaunchHost.State.Pages, "on Hello");
            AppLaunchHost.Begin(_store, new AppScreensSettings());
            Assert.IsTrue(AppLaunchHost.StartFirst, "never ended: a first run again (its button)");
            AppLaunchHost.StartGo();
            Assert.IsNotNull(AppLaunchHost.State.Pages, "the pages again");
            Assert.IsFalse(AppLaunchHost.State.ConsentShowing, "the No is kept: not asked again");

            _store = new MemoryCardStateStore();
            DeviceStateStore.Current = _store;
            AppConsent.MetricsOn = false;
            AppLaunchHost.Begin(_store, new AppScreensSettings());
            AppLaunchHost.StartGo();
            Assert.IsFalse(AppLaunchHost.State.ConsentShowing, "the metrics off: no consent");
            AppLaunchHost.PagesSkip();
            Assert.IsNull(AppLaunchHost.State.Pages, "Skip ends the pages");
            Assert.IsTrue(_store.TryGet(GuideRegistrations.PagesSkipped, out string skipped) && skipped == "1");
        }

        [Test]
        public void ThePrivacySheet_ItsGroupsAtTheirSentences_ItsSwitchOffStopsTheFile_AndOnAfterAChildsYesRunsTheChildsSteps()
        {
            var p = new PrivacyView(null, true, false, () => false, null, null);
            Assert.IsNotNull(p.Switch, "the metrics on: the yes as a switch");
            Assert.IsNull(new PrivacyView(null, false, false, () => false, null, null).Switch, "the metrics off: no switch");

            AppLaunchHost.Begin(_store, new AppScreensSettings());
            AppLaunchHost.StartGo();
            AppLaunchHost.Answer(true, ConsentWho.GuardianAssent);
            int written = Lines().Length;
            var priv = typeof(AppLaunchHost).GetMethod("PrivacySwitched", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            priv.Invoke(null, new object[] { false });
            Assert.AreEqual(ConsentAnswer.No, AppMetrics.Session.Consent, "Off: a No");
            Assert.IsFalse(AppMetrics.Session.Log("app", "consent", "x"), "nothing more is written");
            Assert.AreEqual(written, Lines().Length);
            priv.Invoke(null, new object[] { true });
            Assert.AreEqual(ConsentAnswer.No, AppMetrics.Session.Consent, "On after a child's yes is never an adult's yes: the child's steps first");
        }

        [Test]
        public void TheFrame_DotsOnlyForTwoPagesOrMore_TheLanguageChipOnlyForTwoLanguages_AndTheReadingOrder()
        {
            string picked = null;
            var hello = new HelloView(null, null, null, null);
            hello.SetProgress(0, 1);
            Assert.IsTrue(hello.DotsPill.ClassListContains(EntryPageView.Block + "__dots--off"), "one page: no dots");
            hello.SetProgress(1, 3);
            Assert.IsFalse(hello.DotsPill.ClassListContains(EntryPageView.Block + "__dots--off"));
            Assert.AreEqual(3, hello.Dots.Count);
            Assert.AreEqual(1, hello.Dots.At);
            hello.SetLanguages(new[] { "en" }, "en", c => picked = c);
            Assert.IsNull(hello.Lang, "one language: no chip");
            hello.SetLanguages(new[] { "en", "pt" }, "pt", c => picked = c);
            Assert.AreEqual(1, hello.Lang.Chosen, "the visitor's language marked");
            Assert.AreEqual(2, hello.Lang.Items.Count);
            Assert.IsNull(picked, "drawing picks nothing");
            var order = hello.Query<VisualElement>().ToList();
            int top = order.IndexOf(hello.Top), title = order.IndexOf(hello.Title), line = order.IndexOf(hello.Line), go = order.IndexOf(hello.GoButton);
            Assert.That(top < title && title < line && line < go && go < order.IndexOf(hello.SkipButton), "a screen reader's order: top, title, line, buttons");
            Assert.IsTrue(hello.Figure.ClassListContains(MascotFigureView.Block), "the guide's figure");
            Assert.IsTrue(hello.Backdrop.ClassListContains(EntryBackdrop.Block + "--" + EntryBackdrop.Figure), "a figure page: the clear band");
        }
    }
}
