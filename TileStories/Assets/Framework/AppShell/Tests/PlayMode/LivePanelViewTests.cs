// The guide's Live panels on the real LivingRoom scene (U-DC13; DC-150..155, LY2-33/34/36): the card's panel, the chat floating over the
// card, the guide's Mini (the panel folded while it shows) and the offer wear the App tab's Live light (TsLight.Live: the lights behind
// the words, the gold comet on the rim); the guide's mood moves it; Reduce Motion stills it; Off removes it; the recorder's living veil.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.DevTools;
using TileStories.Guide;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("AppShell")]
    public class LivePanelViewTests : SearchSceneFixture
    {
        private const string Painting = "painting", Text = "block_21";
        private const string Asked = "When was the palace built?";
        private const string Answer = "King Manuel I moved the court here around 1500. Shall I show you the palace in the old drawing?";
        private static MainScreenHost Main => MainScreenHost.Current;
        private static AppRouter Router => AppScreens.Router;
        private GuidePanelHost Panels => Main.GuidePanels;
        private PoiCardSheetView Sheet => Card.Sheet;
        private GuideTourHost _tour;

        [UnityTearDown]
        public IEnumerator BackOnTheWall()
        {
            if (Main != null) Panels.Pinned = null;
            ThemeController.SetPartOptions(null);
            TsLight.Reduced = () => UiMotion.MotionNow().Reduce;
            TsLight.Saving = () => LiveStateRule.Saving(UiMotion.MotionNow(), AppDevice.Tier);
            _tour?.Voice?.Stop();
            _tour?.Threads.Clear();
            Card?.ShowMark.Clear();
            Panels?.Floating?.Recorder.Pose(RecorderMode.Idle, 0f, null);
            if (Router != null)
                foreach (var o in Router.State.Overlays.ToList()) Router.Close(o);
            SelectionEventBus.Clear();
            Look("premium", "light");
            yield return Frames(3);
            yield return CardTestInput.EffectsDone();
        }

        private static IEnumerator Frames(int n = 3)
        {
            for (int i = 0; i < n; i++) yield return null;
            yield return new WaitForSecondsRealtime(TwoLightTicksS);
        }

        private const float TwoLightTicksS = 0.07f;

        private static IEnumerator Until(TsLight light, System.Func<bool> done, float maxS = 1f, int minFrames = 30)
        {
            float end = Time.realtimeSinceStartup + maxS;
            int frames = 0;
            do
            {
                yield return null;
                light.Tick();
                frames++;
            }
            while (!done() && (Time.realtimeSinceStartup < end || frames < minFrames));
        }

        private IEnumerator Open(SheetStopRule.Stop stop = SheetStopRule.Stop.Half)
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            _tour = GuideTourHost.Of(Session);
            _tour.UseOutput(new ManualAudioOutput());
            _tour.Voice.Secrets = () => new MemorySecretStore();
            if (!Sheet.IsOpen || Card.ShownPoiId != Painting) SelectionEventBus.Select(Painting);
            yield return CardTestInput.UntilSettled(Sheet);
            Sheet.SetStop(stop);
            yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            yield return CardTestInput.EffectsDone();
            yield return Frames(4);
            Assert.IsTrue(Sheet.IsOpen && Card.ShownPoiId == Painting, "precondition: the painting's card is open");
        }

        private IEnumerator PanelInView()
        {
            var view = Sheet.Stack.Scroll.contentViewport.worldBound;
            var panel = Panels.OnCard.worldBound;
            if (panel.yMax > view.yMax) Sheet.Stack.Scroll.scrollOffset += new Vector2(0f, panel.yMax - view.yMax + 24f);
            yield return Frames(6);
        }

        private IEnumerator Chat(bool talk = true)
        {
            Router.Open(GuideActions.Panel);
            yield return CardTestInput.EffectsDone();
            if (talk)
            {
                var thread = _tour.Threads.For(Painting);
                thread.Asked(Asked);
                thread.Said(Answer);
            }
            yield return Frames(6);
            Assert.IsNotNull(Panels.Floating, "precondition: the chat floats over the card");
        }

        private static TsLight.LiveLayer LiveOf(VisualElement surface) =>
            surface is TsPanel p ? p.LiveLayer : surface is TsBubble b ? b.LiveLayer : null;

        private static void AssertLayers(VisualElement surface, string where)
        {
            var live = LiveOf(surface);
            Assert.IsNotNull(live, where + ": declared Live");
            var kids = surface.hierarchy.Children().ToList();
            int lights = kids.IndexOf(live.Lights), rim = kids.IndexOf(live.Rim);
            Assert.GreaterOrEqual(lights, 0, where + ": the lights are its own child");
            Assert.Less(lights, rim, where + ": the comet over the ground");
            var firstWords = kids.FindIndex(k => k is TextElement || k.Q<TextElement>() != null && !(k is TsHalo) && k != live.Star);
            Assert.Less(rim, firstWords, where + ": behind the content");
            Assert.AreEqual(PickingMode.Ignore, live.Lights.pickingMode, where + ": the light never takes a tap");
        }


        [UnityTest]
        public IEnumerator TheCardsPanel_TheChat_TheMini_AndTheOffer_AreLive()
        {
            yield return Open();
            AssertLayers(Panels.OnCard, "the card's panel");
            Assert.AreEqual(GuideMood.Rest, Panels.OnCard.LiveLayer.Mood, "at rest");
            Assert.AreEqual(1, Panels.OnCard.LiveLayer.Look.Comets, "one comet at rest");
            yield return Chat();
            AssertLayers(Panels.Floating, "the chat");
            Assert.IsTrue(Card.ShowBlock(Painting, Text, CardShowMark.Mark.Block(), "The palace had its own opera house."), "the show runs");
            yield return CardTestInput.UntilStill(Sheet);
            yield return Frames(6);
            Assert.IsTrue(Panels.ShowsMini && Panels.Floating.Collapsed, "precondition: the guide's Mini");
            var mini = Panels.Floating.LiveLayer;
            Assert.AreEqual(GuideMood.Show, mini.Mood, "showing");
            Assert.IsTrue(mini.Look.StopAngle.HasValue, "the comet stands still");
            float side = GuidePanelHost.Side(Panels.Floating, Card.ShowMark.On) ?? -1f;
            float expected = Main.AzuOnCard?.LookShare ?? side;
            Assert.AreEqual(expected, mini.Head, 0.001f, "on the shown thing's side (DC-219)");
            yield return EndMini();
            var bubble = OpenOffer();
            yield return Frames(4);
            AssertLayers(bubble, "the offer");
            Assert.AreEqual(GuideMood.Offer, bubble.LiveLayer.Mood);
            Assert.IsTrue(bubble.LiveLayer.Look.OneTurn, "one turn on entry");
        }

        [UnityTest]
        public IEnumerator TheMood_ChangesTheComets_ReduceMotionStills_OffRemovesTheLight()
        {
            yield return Open();
            var live = Panels.OnCard.LiveLayer;
            var light = Panels.OnCard.Light;
            Assert.IsTrue(light != null && light.LiveLayers.Contains(live), "precondition: the card panel's light steps its Live layer");
            Panels.Pinned = GuideMood.Think;
            yield return Until(light, () => live.Mood == GuideMood.Think && live.Look.Comets == 2);
            Assert.AreEqual(2, live.Look.Comets, "thinking: two comets");
            Assert.AreEqual(LiveStateRule.ThinkPeriodS, live.Look.PeriodS, 0.001f, "a turn in 2.4 s");
            float h0 = live.Head;
            yield return new WaitForSecondsRealtime(0.3f);
            light.Tick();
            Assert.AreNotEqual(h0, live.Head, "the head runs");
            Assert.IsTrue(Panels.OnCard.Halo.Thin, "the CTA ring thin under the comet");
            Panels.Pinned = GuideMood.Speak;
            Panels.PinnedLevel = 1f;
            yield return Until(light, () => Mathf.Abs(Panels.OnCard.Halo.Strength - LiveStateRule.SpeakGlowMax) < 0.01f);
            Assert.AreEqual(LiveStateRule.SpeakGlowMax, Panels.OnCard.Halo.Strength, 0.01f, "speaking loud: the glow at its strongest");
            TsLight.Reduced = () => true;
            yield return Until(light, () => live.Look.Comets == 0 && live.Rim.resolvedStyle.display == DisplayStyle.None);
            Assert.AreEqual(0, live.Look.Comets, "no comet");
            Assert.AreEqual(DisplayStyle.None, live.Rim.resolvedStyle.display, "the comet layer hidden");
            Assert.IsFalse(Panels.OnCard.Halo.Thin, "the whole CTA ring");
            Assert.IsFalse(live.Look.LightsMove, "the lights stand");
            float still = live.Head;
            yield return new WaitForSecondsRealtime(0.2f);
            Assert.AreEqual(still, live.Head, "nothing moves");
            TsLight.Reduced = () => false;
            TsLight.Saving = () => true;
            Panels.Pinned = GuideMood.Rest;
            yield return Until(light, () => live.Mood == GuideMood.Rest && live.Look.Comets == 0);
            Assert.AreEqual(0, live.Look.Comets, "saving at rest: no comet (" + live.Mood + ": " + live.Look + ")");
            Panels.Pinned = GuideMood.Listen;
            yield return Until(light, () => live.Mood == GuideMood.Listen && live.Look.Comets == 1);
            Assert.AreEqual(1, live.Look.Comets, "saving while listening: the comet");
            TsLight.Saving = () => false;
            ThemeController.SetPartOption(KitOptions.LiveLight.Name, LiveStateRule.LightOff);
            yield return Until(light, () => live.Lights.resolvedStyle.display == DisplayStyle.None && live.Rim.resolvedStyle.display == DisplayStyle.None);
            Assert.AreEqual(DisplayStyle.None, live.Lights.resolvedStyle.display, "Off: no lights");
            Assert.AreEqual(DisplayStyle.None, live.Rim.resolvedStyle.display, "Off: no comet");
            Panels.OnCard.Live = false;
            Assert.IsFalse(Panels.OnCard.hierarchy.Children().Any(c => c.ClassListContains(TsLight.LightsClass) || c.ClassListContains(TsLight.RimClass)),
                "no Live layer left");
            Assert.IsEmpty(Panels.OnCard.Light.LiveLayers, "the light holds no Live surface");
            Panels.OnCard.Live = true;
        }

        [UnityTest]
        public IEnumerator SuggestionsAndTheAskBar_RaisedOnOnePlane_NoneClipped()
        {
            yield return Open();
            yield return Chat();
            var panel = Panels.Floating;
            var chips = panel.AskChips;
            Assert.IsNotEmpty(chips, "precondition: suggested questions");
            var bar = panel.AskBar.Q(className: "ts-field");
            foreach (var e in chips.Cast<VisualElement>().Append(bar))
            {
                var vol = e.Q<TsVolume>();
                Assert.IsNotNull(vol, e.name + ": a volume part");
                Assert.IsTrue(e.ClassListContains(TsSurface.Level) || vol.parent.ClassListContains(TsSurface.Level), e.name + ": a level-1 surface on a Live panel (the old «nested» volume kind is retired)");
                Assert.AreEqual(DisplayStyle.Flex, vol.resolvedStyle.display, e.name + ": drawn");
                Assert.AreEqual(0f, e.resolvedStyle.borderTopColor.a, 0.01f, e.name + ": no hairline");
            }
            foreach (var chip in chips)
                for (var p = chip.parent; p != null && p != panel; p = p.parent)
                    Assert.IsFalse(Clips(p) && p.name != "guide-panel-chips", chip.name + ": " + p.name + " clips it (the asks row is cut at the panel's edge in a chat, U4B conversa print)");
            Assert.LessOrEqual(chips.First().worldBound.xMax, panel.Chips.worldBound.xMax + 0.5f, "the first ask is whole; the next runs past the edge, cut there (U4B conversa print)");
        }

        [UnityTest]
        public IEnumerator TheMessages_LieFlat_InBothStyles_TheHeadsLinkInGold()
        {
            yield return Open();
            yield return Chat();
            foreach (var style in new[] { "premium", "playful" })
            {
                Look(style, "light");
                yield return Frames(4);
                var bubbles = Panels.Floating.Thread.Query<TsBubble>().ToList();
                Assert.AreEqual(2, bubbles.Count, style + ": the visitor's and the guide's");
                foreach (var b in bubbles)
                {
                    string who = style + " " + (b.Mine ? "visitor" : "guide");
                    Assert.AreNotEqual(DisplayStyle.Flex, b.Rough.resolvedStyle.display, who + ": no hand-drawn frame");
                    Assert.IsTrue(b.resolvedStyle.borderTopWidth < 0.01f || b.resolvedStyle.borderTopColor.a < 0.01f
                        || b.resolvedStyle.borderTopColor == b.resolvedStyle.backgroundColor, who + ": no outline");
                    var bvol = b.Q<TsVolume>();
                    Assert.Greater(bvol != null ? bvol.FaceColour.a : b.resolvedStyle.backgroundColor.a, 0.5f, who + ": a filled face (its surface's volume)");
                }
                StringAssert.StartsWith("<u color=#", Panels.Floating.Line.text, style + ": the link line in the gold");
            }
        }

        [UnityTest]
        public IEnumerator TheChat_OnALowScreen_GivesWay_TheThreadKeepsItsMinimum()
        {
            using (new CardTestInput.FixedGameViewSize(844, 390))
            {
                yield return null;
                yield return Open();
                yield return Chat();
                yield return Frames(6);
                var panel = Panels.Floating;
                Assert.Greater(panel.LowStep, 0, "phone landscape: the panel gives way (LY2-17)");
                Assert.AreEqual(DisplayStyle.None, panel.Chips.resolvedStyle.display, "the suggested questions go first");
                Assert.GreaterOrEqual(panel.worldBound.yMin, panel.panel.visualTree.worldBound.yMin - 0.5f, "the panel inside the screen");
                Assert.GreaterOrEqual(panel.Thread.layout.height, GuidePanelView.ThreadMin - 0.5f, "at least 85 pt of conversation");
                if (panel.LowStep >= 3)
                {
                    Assert.AreEqual(DisplayStyle.None, panel.Head.resolvedStyle.display, "no bar over the conversation");
                    Assert.AreSame(panel.AskBar.parent, panel.Avatar.parent, "the Avatar button at the ask bar's side (LY2-22)");
                }
            }
            yield return Frames(4);
            Assert.AreEqual(0, Panels.Floating.LowStep, "portrait again: the whole panel");
        }

        [UnityTest]
        public IEnumerator TheVeil_IsTheModesGlass_OverTheBlurredPanel_ThePlatesCrisp()
        {
            yield return Open();
            yield return Chat();
            var rec = Panels.Floating.Recorder;
            TsVoiceRecorder.Saving = () => false;
            rec.Pose(RecorderMode.Recording, 7f, Enumerable.Range(0, 40).Select(i => 0.3f + 0.3f * Mathf.Sin(i)).ToList());
            yield return Frames(4);
            Assert.IsTrue(rec.Blurred, "the panel's body blurred under the veil");
            Assert.IsTrue(Panels.Floating.Head.resolvedStyle.filter.Any(), "the head blurred");
            Assert.IsFalse(rec.Plate.resolvedStyle.filter.Any(), "the plate crisp (DC-99)");
            Assert.Greater(rec.Veil.resolvedStyle.backgroundColor.a, 0.5f, "the mode's glass");
            Assert.Less(rec.Veil.resolvedStyle.backgroundColor.a, 0.95f, "glass, not the old opaque veil (DC-112 left)");
            Assert.AreEqual(GuideMood.Listen, Panels.Floating.LiveLayer.Mood, "listening");
            rec.Pose(RecorderMode.Idle, 0f, null);
            yield return Frames(2);
            Assert.IsFalse(rec.Blurred, "closed: the body sharp again");
            Assert.IsFalse(Panels.Floating.Head.resolvedStyle.filter.Any(), "no blur left");
        }

        private static bool Clips(VisualElement e)
        {
            var should = typeof(VisualElement).GetMethod("ShouldClip", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(should, "precondition: VisualElement.ShouldClip is readable");
            return (bool)should.Invoke(e, null);
        }

        private IEnumerator EndMini()
        {
            Card.ShowMark.Clear();
            _tour.Voice.Stop();
            Router.Open(GuideActions.Panel);
            yield return Frames(2);
            Router.Close(GuideActions.Panel);
            yield return Frames(4);
            Assert.IsFalse(Panels.ShowsMini, "precondition: the Mini ended");
        }

        private TsBubble OpenOffer()
        {
            var open = typeof(CardAskOfferView).GetMethod("Open", BindingFlags.NonPublic | BindingFlags.Instance);
            var state = Panels.StateFor(Painting, true);
            open.Invoke(Panels.Offer, new object[] { Sheet, AppUnprompted.Host, state, "about" });
            return Panels.Offer.Bubble;
        }


        private static string Look(string style, string mode)
        {
            var service = AppProfileHost.Service;
            if (service != null)
            {
                service.Set(ProfileService.Theme, style, ProfileService.SettingsSource);
                service.Set(ProfileService.Mode, mode, ProfileService.SettingsSource);
            }
            ThemeController.SetTheme(style);
            ThemeController.SetMode(mode);
            return style + "_" + mode;
        }

        private static IEnumerator Print(string name)
        {
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor("U-DC13", "udc13_" + name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_LivePanels([Values("premium", "playful")] string style, [Values("light", "dark")] string mode)
        {
            string look = Look(style, mode);
            foreach (var f in new (int w, int h, string name)[] { (390, 844, "phone"), (844, 390, "phoneland"), (820, 1180, "tablet") })
            {
                using (new CardTestInput.FixedGameViewSize(f.w, f.h))
                {
                    yield return null;
                    bool phone = f.name == "phone";
                    string tag = "_" + f.name + "_" + look;
                    yield return Open();
                    Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
                    yield return PanelInView();
                    yield return Print("3_panel" + tag);
                    if (f.name == "tablet")
                    {
                        var fun = Sheet.Stack.Scroll.Q(className: "card-fun");
                        if (fun != null && fun.resolvedStyle.display == DisplayStyle.Flex)
                        {
                            Sheet.Stack.Scroll.ScrollTo(fun);
                            yield return Frames(8);
                            yield return Print("12_funfact" + tag);
                            Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
                            yield return PanelInView();
                        }
                        else Debug.Log("[U-DC13] no fun fact shown on the card");
                    }
                    yield return Chat();
                    Panels.Pinned = GuideMood.Speak;
                    Panels.PinnedLevel = 0.8f;
                    yield return Frames(6);
                    yield return Print("4_chat" + tag);
                    Panels.Pinned = null;
                    if (phone)
                    {
                        var rec = Panels.Floating.Recorder;
                        rec.Pose(RecorderMode.Recording, 7f, Enumerable.Range(0, 60).Select(i => 0.35f + 0.35f * Mathf.Abs(Mathf.Sin(i * 0.7f))).ToList());
                        rec.GlowLevel = 0.7f;
                        yield return Frames(6);
                        yield return Print("5_veil" + tag);
                        rec.Pose(RecorderMode.Idle, 0f, null);
                        yield return Frames(2);
                        Card.ShowBlock(Painting, Text, CardShowMark.Mark.Block(), "The palace had its own opera house, opened in March 1755.");
                        yield return CardTestInput.UntilStill(Sheet);
                        yield return Frames(8);
                        yield return Print("6_showing" + tag);
                        yield return EndMini();
                        _tour.Threads.Clear();
                        OpenOffer();
                        yield return new WaitForSecondsRealtime(1.2f);
                        Assert.IsNotNull(Panels.Offer.Bubble, "the offer up: " + Panels.Offer.Why);
                        yield return Print("7_offer" + tag);
                        foreach (var o in Router.State.Overlays.ToList()) Router.Close(o);
                    }
                    _tour.Voice.Stop();
                    _tour.Threads.Clear();
                    foreach (var o in Router.State.Overlays.ToList()) Router.Close(o);
                    SelectionEventBus.Clear();
                    yield return CardTestInput.EffectsDone();
                    Router.Open(GuideActions.Panel);
                    yield return CardTestInput.EffectsDone();
                    yield return Frames(8);
                    yield return Print("11_main" + tag);
                    Router.Close(GuideActions.Panel);
                    yield return CardTestInput.EffectsDone();
                }
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_States()
        {
            Look("premium", "light");
            yield return Open();
            yield return PanelInView();
            Panels.Pinned = GuideMood.Think;
            for (int i = 0; i < 4; i++)
            {
                yield return new WaitForSecondsRealtime(0.6f);
                yield return Print("8_think" + i);
            }
            Panels.Pinned = null;
            TsLight.Reduced = () => true;
            yield return Frames(4);
            yield return Print("9_reduced");
            TsLight.Reduced = () => false;
            ThemeController.SetPartOption(KitOptions.LiveLight.Name, LiveStateRule.LightStill);
            yield return Frames(4);
            yield return Print("9_still");
            ThemeController.SetPartOption(KitOptions.LiveLight.Name, LiveStateRule.LightOff);
            yield return Frames(4);
            yield return Print("9_off");
        }
    }
}
