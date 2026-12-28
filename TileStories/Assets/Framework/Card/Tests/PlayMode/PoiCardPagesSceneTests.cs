// The pages layout on the real scene with real touches.
// Asserted on the stack, controller, pager and owners, never on pixels.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.Find;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Card")]
    public class PoiCardPagesSceneTests : SearchSceneFixture
    {
        protected override string ReloadsEachTest => "every test hands the card its own manual devices (ManualAudioOutput and co), which no reset gives back";

        protected const string Lamp = "lamp";

        protected const string LampMilitary = "lamp_military";

        protected PoiCardSheetView Sheet => Card.Sheet;

        protected BlockStackView Stack => Sheet.Stack;

        protected NavController Nav => Sheet.Nav;

        protected CardPagerView Pager => Sheet.Pager;

        protected ScrollView Scroll => Stack.Scroll;

        protected float OnePixel => Sheet.Layer.panel.visualTree.layout.height / Screen.height;

        protected float Range => NavScrollRule.Range(Scroll.contentContainer.layout.height, Scroll.contentViewport.layout.height);

        protected int Page => Sheet.Layout.ShownSection;

        protected sealed class RecordingCardEvents : ICardEvents
        {
            public readonly List<CardEvent> Raised = new();
            public void Raise(CardEvent cardEvent) => Raised.Add(cardEvent);
        }

        protected RecordingCardEvents _events;

        protected ManualVideoOutput _videoOut;

        protected CardVideoService _video;

        protected List<CardEvent> NavJumps => _events.Raised.Where(e => e.Kind == CardEventKinds.NavJump).ToList();

        [UnitySetUp]
        public IEnumerator UseAStandInPictureDeviceAndRecordTheEvents()
        {
            _videoOut = new ManualVideoOutput();
            _video = new CardVideoService(_videoOut, () => Card.Media);
            Card.UseVideoService(_video);
            Card.State = new CardLocalState(new MemoryCardStateStore(), FindHost.Of(Session).SearchConfig.wall_id);
            _events = new RecordingCardEvents();
            Card.Events = _events;
            yield break;
        }

        [UnityTearDown]
        public IEnumerator LetTheStandInsGo()
        {
            _video.CardClosed();
            _videoOut.Release();
            yield break;
        }

        protected IEnumerator UseNavigation(Action<CardNavigationSettings> edit)
        {
            var copy = ConfigCopy();
            edit(copy.card_settings.navigation);
            CardHost.Of(Session).ApplyCardSettings(copy);
            yield return CardTestInput.Settle(0.3f);
        }

        protected IEnumerator UsePages(Action<CardNavigationSettings> more = null) =>
            UseNavigation(nav => { nav.layout = CardOptions.LayoutPages; more?.Invoke(nav); });

        protected IEnumerator OpenFull(string poi)
        {
            if (SelectionEventBus.CurrentPoiId != poi)
            {
                SelectionEventBus.Clear();
                yield return CardTestInput.UntilSettled(Card.Sheet);
                SelectionEventBus.Select(poi);
                yield return CardTestInput.UntilSettled(Card.Sheet);
            }
            Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            Assert.AreEqual(SheetStopRule.Stop.Full, Sheet.Stop, "precondition: the card rests at full");
            float rest = Sheet.Stops.HeightOf(Sheet.Stop);
            for (int frame = 0; frame < 600 && Mathf.Abs(Sheet.Root.layout.height - rest) > OnePixel; frame++) yield return null;
            Assert.AreEqual(rest, Sheet.Root.layout.height, OnePixel, "precondition: the sheet rests at its full height");
        }

        protected IEnumerator Rested()
        {
            for (int frame = 0; frame < 600 && (Nav.IsJumping || Sheet.Pager.Turning); frame++) yield return null;
            Assert.IsFalse(Nav.IsJumping, "the jump came to rest");
            yield return CardTestInput.Settle(0.2f);
            Assert.AreEqual(0f, Pager.Offset, "the page rests in its place");
        }

        protected Vector2 EdgePoint(float atY)
        {
            var viewport = Scroll.contentViewport.worldBound;
            var p = new Vector2(viewport.xMax - 8f, atY);
            var picked = Sheet.Root.panel.Pick(p);
            Assert.AreSame(Scroll.contentContainer, picked, "precondition: the press at the page's edge lands on the content's inset, not a block: " + picked?.name);
            return p;
        }

        protected Vector2 EdgePoint() => EdgePoint(Scroll.contentViewport.worldBound.center.y);

        protected Vector2 LeftPoint()
        {
            var viewport = Scroll.contentViewport.worldBound;
            var p = new Vector2(viewport.xMin + 8f, viewport.center.y);
            for (var e = Sheet.Root.panel.Pick(p); e != null && e != Scroll.contentViewport; e = e.parent)
                Assert.IsFalse(e is ScrollView s && s.mode != ScrollViewMode.Vertical || e.ClassListContains(SwipeGrab.AreaClass),
                    "precondition: the press at the page's left side lands on plain content, not on " + e.name);
            return p;
        }

        protected IEnumerator Still()
        {
            float last = float.NaN;
            int still = 0;
            for (int frame = 0; frame < 600 && still < 5; frame++)
            {
                yield return null;
                still = Scroll.scrollOffset.y.Equals(last) ? still + 1 : 0;
                last = Scroll.scrollOffset.y;
            }
            Assert.GreaterOrEqual(still, 5, "precondition: the page came to rest");
        }

        protected int SectionIndex(string family) => Nav.Model.Sections.ToList().FindIndex(s => s.Key == family);

        protected void AssertLanded(string block, string name)
        {
            var slot = Stack.SlotOfBlock(block);
            if (Sheet.Stack.LandingTop(slot) <= Range - OnePixel)
                Assert.AreEqual(Sheet.Stack.LandingInset, Sheet.Stack.LandingElement(slot).worldBound.yMin - Scroll.contentViewport.worldBound.yMin, OnePixel, name + ": its top meets the viewport's top");
            else
                Assert.AreEqual(Range, Scroll.scrollOffset.y, OnePixel, name + ": a late block clamps at the end of the range");
        }

        protected void AssertShowsOnly(int shown, string when)
        {
            var sections = Nav.Model.Sections;
            for (int i = 0; i < sections.Count; i++)
                foreach (string key in sections[i].Targets)
                {
                    Assert.AreEqual(i != shown, Stack.IsParked(key), when + ": " + key + " (section " + sections[i].Key + ") set aside or not");
                    Assert.AreEqual(i == shown, Stack.ViewOfBlock(key) != null, when + ": " + key + " has a view only on its own page");
                }
        }

        protected IEnumerator HandDrag(Vector2 start, IEnumerable<Vector2> path, Action<Vector2> everyFrame = null)
        {
            var panel = Sheet.Root.panel;
            CardTestInput.TouchDown(panel, start);
            yield return null;
            Vector2 last = Vector2.zero;
            foreach (var step in path)
            {
                CardTestInput.TouchMove(panel, start + step);
                last = step;
                yield return null;
                everyFrame?.Invoke(step);
            }
            CardTestInput.TouchUp(panel, start + last);
            yield return null;
        }

        protected static IEnumerable<Vector2> Line(Vector2 from, Vector2 to, int frames)
        {
            for (int i = 1; i <= frames; i++) yield return Vector2.Lerp(from, to, (float)i / frames);
        }

        [UnityTest]
        public IEnumerator TheFirstBind_ReadsThePeek_WithNoSizeChange_AndATurnRestsThroughTheKitsGlide()
        {
            yield return OpenFull(Lamp);
            Assert.IsFalse(Pager.IsOn, "precondition: scroll first");
            yield return UsePages();
            for (int frame = 0; frame < 10; frame++) yield return null;
            Assert.IsTrue(Pager.IsOn, "the live edit turned pages on, at the same size");
            float peek = Scroll.contentContainer.resolvedStyle.paddingRight;
            Assert.Greater(peek, 0f, "the peek inset resolved");
            Assert.AreEqual(Scroll.contentViewport.layout.width - peek, Pager.PageWidth, 0.5f, "page width = viewport less the peek, read with no size change");
            yield return HandDrag(EdgePoint(), Line(Vector2.zero, new Vector2(-Pager.PageWidth * SwipePageRule.MinTravelShare * 0.5f, 0f), 6));
            yield return Rested();
            Assert.IsFalse(Pager.Turning, "the glide landed");
        }

        [UnityTest]
        public IEnumerator UnderReduced_ATurnLandsAtOnce_ThePageChangesAndTheGlideIsDone()
        {
            VisitorMotion.Reduced();
            try
            {
                yield return OpenFull(Lamp);
                yield return UsePages();
                yield return Rested();
                Assert.AreEqual(0, Page, "precondition: the first page");
                yield return HandDrag(EdgePoint(), Line(Vector2.zero, new Vector2(-Pager.PageWidth * 0.5f, 0f), 12));
                Assert.AreEqual(1, Page, "the swipe turned the page");
                Assert.IsFalse(Pager.Turning, "Reduced: no glide left running");
                Assert.AreEqual(0f, Pager.Offset, "the page rests in its place at once");
            }
            finally { VisitorMotion.Restore(); }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_APageTurnMidGlide_FullAndReduced()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                try
                {
                    foreach (var (style, mode) in TwoLooks)
                    {
                        string look = PickLook(style, mode);
                        foreach (bool reduced in new[] { false, true })
                        {
                            if (reduced) VisitorMotion.Reduced();
                            else VisitorMotion.Full();
                            yield return OpenFull(Lamp);
                            yield return UsePages();
                            yield return Rested();
                            double now = 0;
                            var driver = UiEffects.Driver;
                            UiEffects.Driver = new UiEffectDriver(() => now);
                            try
                            {
                                yield return HandDrag(EdgePoint(), Line(Vector2.zero, new Vector2(-Pager.PageWidth * 0.4f, 0f), 10));
                                now = EnterExitPresetRule.Seconds(UiMotion.TokenReader(Scroll)(TsScroll.PageToken)) * 0.5;
                                for (int frame = 0; frame < 4; frame++) yield return null;
                                yield return RoundPrint("U-CL-CARD-MOTION", "pager_mid_" + (reduced ? "reduced_" : "full_") + look);
                                now = 10;
                            }
                            finally { UiEffects.Driver = driver; }
                            yield return Rested();
                            SelectionEventBus.Clear();
                            yield return CardTestInput.Settle(0.4f);
                        }
                    }
                }
                finally
                {
                    VisitorMotion.Restore();
                    PickLook("premium", "light");
                }
            }
        }

        [UnityTest]
        public IEnumerator AVerticalDragScrollsThePage_AndNeverTurnsIt_ASidewaysDragTurnsIt_AndNeverScrollsIt()
        {
            yield return UsePages();
            yield return OpenFull(Lamp);
            Assert.AreEqual(CardOptions.LayoutPages, Sheet.Layout.Effective, "precondition: The Lamp is drawn in pages");
            Assert.IsTrue(Pager.IsOn && Sheet.Root.ClassListContains(CardPagerView.PagedClass), "the pager is on");
            Assert.AreEqual(0, Page, "the first page shows first");
            AssertShowsOnly(0, "opened");
            Assert.Greater(Range, 100f, "precondition: the first page is taller than the viewport, so it really scrolls (range " + Range + ")");

            float y0 = Scroll.scrollOffset.y;
            var reach = CardTestInput.ReachableStack(Sheet);
            var down = new Vector2(reach.center.x, reach.yMin + reach.height * 0.8f);
            bool movedSideways = false;
            yield return HandDrag(down, Line(Vector2.zero, new Vector2(0f, -reach.height * 0.5f), 16), _ => movedSideways |= Pager.Offset != 0f);
            Assert.Greater(Scroll.scrollOffset.y, y0 + 10f, "a vertical drag scrolled the page (" + y0 + " -> " + Scroll.scrollOffset.y + ")");
            Assert.IsFalse(movedSideways, "and the page never followed it sideways");
            Assert.AreEqual(0, Page, "nor turned");
            Assert.IsEmpty(NavJumps, "no jump");

            yield return Still();
            float y1 = Scroll.scrollOffset.y;
            float scrolled = 0f, followed = 0f;
            var block = Stack.SlotOfBlock(Nav.Model.Sections[0].Targets[0]);
            float blockRest = block.worldBound.xMin, viewportRest = Scroll.contentViewport.worldBound.xMin;
            yield return HandDrag(EdgePoint(), Line(Vector2.zero, new Vector2(-Pager.PageWidth * 0.5f, 0f), 12), _ =>
            {
                scrolled = Mathf.Max(scrolled, Mathf.Abs(Scroll.scrollOffset.y - y1));
                followed = Mathf.Min(followed, Pager.Offset);
                Assert.AreEqual(blockRest + Pager.Offset, block.worldBound.xMin, OnePixel, "the page's blocks are drawn where the finger took them");
                Assert.AreEqual(viewportRest + Pager.PageWidth + Pager.Offset, Pager.Peek.worldBound.xMin, OnePixel, "and the next page's cue beside them");
            });
            Assert.AreEqual(0f, scrolled, OnePixel, "the page never scrolled while the finger went sideways");
            Assert.Less(followed, -Pager.PageWidth * 0.25f, "the page followed the finger sideways (" + followed + ")");
            yield return Rested();
            Assert.AreEqual(1, Page, "and turned to the next page");
            AssertShowsOnly(1, "after the swipe");
            AssertLanded(Nav.Model.Sections[1].Targets[0], "the new page's first block");
            var jump = NavJumps.Single();
            Assert.AreEqual(CardPagerView.SwipeKey, jump.Variant, "the turn reports its element: the swipe");
            Assert.AreEqual(Nav.Model.Sections[1].Key, jump.Value, "and the section it landed on");
        }

        [UnityTest]
        public IEnumerator AFingerOnACoastingPage_OnlyStopsIt_AndTheNextSwipeTurnsIt()
        {
            yield return UsePages();
            yield return OpenFull(Lamp);
            var viewport = Scroll.contentViewport.worldBound;
            var panel = Sheet.Root.panel;
            bool coasting = false;
            for (int attempt = 0; attempt < 5 && !coasting; attempt++)
            {
                Scroll.scrollOffset = Vector2.zero;
                yield return Still();
                var flickStart = new Vector2(viewport.center.x, viewport.yMin + viewport.height * 0.85f);
                CardTestInput.TouchDown(panel, flickStart);
                yield return null;
                foreach (var step in Line(Vector2.zero, new Vector2(0f, -viewport.height * 0.6f), 5))
                {
                    CardTestInput.TouchMove(panel, flickStart + step);
                    yield return null;
                }
                CardTestInput.TouchUp(panel, flickStart + new Vector2(0f, -viewport.height * 0.6f));
                float released = Scroll.scrollOffset.y;
                for (int frame = 0; frame < 5 && !coasting; frame++)
                {
                    yield return null;
                    coasting = !Scroll.scrollOffset.y.Equals(released);
                }
            }
            Assert.IsTrue(coasting, "precondition: one of five flicks left the page coasting");
            Assert.AreEqual(0, Page);

            float stopped = float.NaN;
            bool movedSideways = false;
            yield return HandDrag(EdgePoint(), Line(Vector2.zero, new Vector2(-Pager.PageWidth * 0.5f, 0f), 12), _ =>
            {
                if (float.IsNaN(stopped)) stopped = Scroll.scrollOffset.y;
                movedSideways |= Pager.Offset != 0f;
                Assert.AreEqual(stopped, Scroll.scrollOffset.y, OnePixel, "the touch stopped the coasting page and its sideways move never scrolls it");
            });
            Assert.IsFalse(movedSideways, "the touch that stopped the page never moved it sideways");
            yield return Rested();
            Assert.AreEqual(0, Page, "nor turned it");
            Assert.IsEmpty(NavJumps, "no jump");

            yield return Still();
            yield return HandDrag(EdgePoint(), Line(Vector2.zero, new Vector2(-Pager.PageWidth * 0.5f, 0f), 12));
            yield return Rested();
            Assert.AreEqual(1, Page, "on the still page the next swipe turns it");
        }

        [UnityTest]
        public IEnumerator ADiagonalIsJudgedOnce_AndStaysWhatItWasJudged()
        {
            yield return UsePages();
            yield return OpenFull(Lamp);
            Assert.AreEqual(0, Page);
            var start = EdgePoint(Scroll.contentViewport.worldBound.yMin + Scroll.contentViewport.worldBound.height * 0.7f);

            float y0 = Scroll.scrollOffset.y;
            float scrolled = 0f;
            var path = Line(Vector2.zero, new Vector2(-16f, -9f), 2).Concat(Line(new Vector2(-16f, -9f), new Vector2(-40f, -240f), 14));
            yield return HandDrag(start, path, _ => scrolled = Mathf.Max(scrolled, Mathf.Abs(Scroll.scrollOffset.y - y0)));
            Assert.AreEqual(0f, scrolled, OnePixel, "judged sideways: the page never scrolled, though the finger then went 240 up");
            yield return Rested();
            Assert.AreEqual(0, Page, "not clearly sideways over its whole travel: no turn, the page slid back");

            int jumps = NavJumps.Count;
            float y1 = Scroll.scrollOffset.y;
            scrolled = 0f;
            yield return HandDrag(start, Line(Vector2.zero, new Vector2(-Pager.PageWidth * 0.5f, -Pager.PageWidth * 0.5f * 0.4f), 12),
                _ => scrolled = Mathf.Max(scrolled, Mathf.Abs(Scroll.scrollOffset.y - y1)));
            Assert.AreEqual(0f, scrolled, OnePixel, "a shallow diagonal never scrolls the page");
            yield return Rested();
            Assert.AreEqual(1, Page, "and turns it");
            Assert.AreEqual(jumps + 1, NavJumps.Count, "one jump");

            float y2 = Scroll.scrollOffset.y;
            bool movedSideways = false;
            var steep = Line(Vector2.zero, new Vector2(-8f, -14f), 2).Concat(Line(new Vector2(-8f, -14f), new Vector2(-300f, -60f), 14));
            yield return HandDrag(new Vector2(Scroll.contentViewport.worldBound.center.x, start.y), steep, _ => movedSideways |= Pager.Offset != 0f);
            yield return CardTestInput.Settle(0.5f);
            Assert.IsFalse(movedSideways, "judged vertical: the page never followed, though the finger then went 300 sideways");
            Assert.AreEqual(1, Page, "nor turned");
            Assert.Greater(Scroll.scrollOffset.y, y2 + 5f, "the drag scrolled the page instead (" + y2 + " -> " + Scroll.scrollOffset.y + ")");
        }

        [UnityTest]
        public IEnumerator AShortSwipeSlidesBack_TheFirstAndLastPagesGoNoFurther_AndOneSwipeTurnsOnePage()
        {
            yield return UsePages();
            yield return OpenFull(Lamp);
            int count = Nav.Model.Sections.Count;
            Assert.AreEqual(5, count, "precondition: The Lamp's five sections (DC-15: Listen joined Media; U-DC7 families) are five pages");

            float shortSwipe = Pager.PageWidth * SwipePageRule.MinTravelShare * 0.6f;
            float shortFollowed = 0f;
            yield return HandDrag(EdgePoint(), Line(Vector2.zero, new Vector2(-shortSwipe, 0f), 8), _ => shortFollowed = Mathf.Min(shortFollowed, Pager.Offset));
            Assert.Less(shortFollowed, -shortSwipe * 0.5f, "precondition: the page followed the short swipe (" + shortFollowed + ")");
            yield return Rested();
            Assert.AreEqual(0, Page, "a swipe short of the threshold: no turn");
            Assert.IsEmpty(NavJumps);

            float least = 0f;
            yield return HandDrag(LeftPoint(), Line(Vector2.zero, new Vector2(Pager.PageWidth * 0.6f, 0f), 10), _ => least = Mathf.Max(least, Pager.Offset));
            Assert.AreEqual(Pager.PageWidth * 0.6f * SwipePageRule.EdgeResistance, least, 1f, "towards no page the first page only gives a fraction");
            Assert.AreEqual(DisplayStyle.None, Pager.PeekBack.resolvedStyle.display, "nothing peeks before the first page");
            yield return Rested();
            Assert.AreEqual(0, Page, "the first page stays the first");

            yield return HandDrag(EdgePoint(), Line(Vector2.zero, new Vector2(-Pager.PageWidth * 0.95f, 0f), 12));
            yield return Rested();
            Assert.AreEqual(1, Page, "a long swipe still turns ONE page");

            for (int i = Page; i < count - 1; i++)
            {
                yield return HandDrag(EdgePoint(), Line(Vector2.zero, new Vector2(-Pager.PageWidth * 0.6f, 0f), 10));
                yield return Rested();
            }
            Assert.AreEqual(count - 1, Page, "precondition: the last page");
            Assert.AreEqual(DisplayStyle.None, Pager.Peek.resolvedStyle.display, "no next page peeks after the last");
            int jumps = NavJumps.Count;
            yield return HandDrag(EdgePoint(), Line(Vector2.zero, new Vector2(-Pager.PageWidth * 0.6f, 0f), 10));
            yield return Rested();
            Assert.AreEqual(count - 1, Page, "no wrap to the first page");
            Assert.AreEqual(jumps, NavJumps.Count, "and no jump");
        }

        [UnityTest]
        public IEnumerator APageLeft_LetsItsMediaGo_ThePlayingVideoAndThePreviewSlot()
        {
            yield return UsePages();
            yield return OpenFull(Lamp);
            int media = SectionIndex(BuiltInFamilies.Media);
            Assert.Greater(media, 0, "precondition: Media is a later page");
            Nav.JumpTo(media, "test");
            yield return Rested();
            Assert.AreEqual(media, Page);
            CollectionAssert.Contains(Card.PreviewService.HeldKeys, "block_59", "Media shows: the inline model holds its preview slot");
            var video = Stack.ViewOfBlock("block_56") as VideoBlockView;
            Assert.IsNotNull(video, "precondition: the inline video is bound while its page shows");
            yield return CardTestInput.IntoReach(Sheet, video.Panel.PlayOverlay);
            yield return CardTestInput.Tap(video.Panel.PlayOverlay.panel, video.Panel.PlayOverlay.worldBound.center);
            yield return null;
            Assert.AreEqual(CardVideoState.Playing, _video.State, "a real tap played the video");

            yield return HandDrag(EdgePoint(video.Panel.PlayOverlay.worldBound.center.y), Line(Vector2.zero, new Vector2(-Pager.PageWidth * 0.5f, 0f), 10));
            yield return Rested();
            Assert.AreEqual(media + 1, Page, "the swipe turned the page");
            Assert.IsNull(Stack.ViewOfBlock("block_56"), "the video's block gave its view back");
            Assert.AreNotEqual(CardVideoState.Playing, _video.State, "the video stopped: nothing on screen shows it");
            Assert.IsFalse(_video.IsCurrent(video.Track), "and the owner no longer serves that block");
            CollectionAssert.DoesNotContain(Card.PreviewService.HeldKeys, "block_59", "the model's preview slot given back");
            foreach (string key in Nav.Model.Sections[media].Targets)
                Assert.AreEqual(0, Stack.HeldMediaOf(key), key + ": no file held while its page is left");

            yield return HandDrag(LeftPoint(), Line(Vector2.zero, new Vector2(Pager.PageWidth * 0.6f, 0f), 10));
            yield return Rested();
            Assert.AreEqual(media, Page, "the swipe back turned to Media");
            CollectionAssert.Contains(Card.PreviewService.HeldKeys, "block_59", "back on Media: the slot is taken again");
        }

        [UnityTest]
        public IEnumerator InsideAPage_AStripStillSwipes_AndThe3DStageStillTurns_ThePageStays()
        {
            yield return UsePages();
            yield return OpenFull(Lamp);
            int media = SectionIndex(BuiltInFamilies.Media);
            Nav.JumpTo(media, "test");
            yield return Rested();

            var strip = Stack.BoundViews.OfType<GalleryBlockView>()
                .FirstOrDefault(v => v.Track != null && v.Track.contentContainer.layout.width > v.Track.contentViewport.layout.width + 1f);
            Assert.IsNotNull(strip, "precondition: the Media page has a gallery whose strip runs past its width");
            Scroll.ScrollTo(strip.Track);
            yield return CardTestInput.Settle(0.4f);
            float before = strip.Track.scrollOffset.x;
            bool followed = false;
            var stripStart = new Vector2(strip.Track.worldBound.center.x, strip.Track.worldBound.center.y);
            yield return HandDrag(stripStart, Line(Vector2.zero, new Vector2(-160f, 0f), 10), _ => followed |= Pager.Offset != 0f);
            yield return CardTestInput.Settle(0.3f);
            Assert.Greater(strip.Track.scrollOffset.x, before + 40f, "the strip scrolled (" + before + " -> " + strip.Track.scrollOffset.x + ")");
            Assert.IsFalse(followed, "the page never followed the strip's swipe");
            Assert.AreEqual(media, Page, "nor turned");

            var stage = Stack.BoundViews.OfType<ModelTurntableBlockView>().FirstOrDefault(v => v.Display == CardOptions.DisplayInline);
            Assert.IsNotNull(stage, "precondition: the Media page has the inline 3D stage");
            yield return CardTestInput.IntoReach(Sheet, stage.Frame);
            float yaw = stage.State.Yaw;
            followed = false;
            yield return HandDrag(stage.Frame.worldBound.center, Line(Vector2.zero, new Vector2(-150f, 0f), 10), _ => followed |= Pager.Offset != 0f);
            yield return null;
            Assert.AreNotEqual(yaw, stage.State.Yaw, "the sideways drag turned the model");
            Assert.IsFalse(followed, "the page never followed it");
            yield return CardTestInput.Settle(0.3f);
            Assert.AreEqual(media, Page, "nor turned");
            Assert.IsEmpty(NavJumps.Where(j => j.Variant == CardPagerView.SwipeKey), "no page turn at all");
        }

        [UnityTest]
        public IEnumerator ACardWithNothingToSwitchBetweenScrolls_AndScrollTakesThePagesAway()
        {
            yield return UsePages();
            yield return OpenFull(LampMilitary);
            Assert.IsFalse(Nav.Model.ShowsNavigation, "precondition: Lamp - Military is under Show Navigation From");
            Assert.AreEqual(CardOptions.LayoutScroll, Sheet.Layout.Effective, "nothing to switch between: it scrolls");
            Assert.IsFalse(Pager.IsOn, "no pages");
            Assert.IsFalse(Sheet.Root.ClassListContains(CardPagerView.PagedClass), "no inset for a peek");
            Assert.AreEqual(DisplayStyle.None, Pager.Peek.resolvedStyle.display, "and no peek");

            yield return OpenFull(Lamp);
            Assert.IsTrue(Pager.IsOn, "The Lamp: pages");
            yield return UseNavigation(nav => nav.layout = CardOptions.LayoutScroll);
            Assert.IsFalse(Pager.IsOn, "live: Scroll takes the pages away");
            Assert.AreEqual(DisplayStyle.None, Pager.Peek.resolvedStyle.display);
            foreach (string key in Nav.Model.Targets)
                Assert.IsNotNull(Stack.ViewOfBlock(key), key + " drawn again in the one scroll");
        }

        [UnityTest]
        public IEnumerator TheArrivingPage_BindsNothingMidSwipe_ButListsItsBlocksAsCompactRows_UntilTheTurn()
        {
            yield return UsePages();
            yield return OpenFull(Lamp);
            Nav.JumpTo(0, "test", landsAtOnce: true);
            yield return Rested();
            var arriving = Nav.Model.Sections[1];
            Assert.Greater(arriving.Targets.Count, 1, "precondition: the arriving page has several blocks (" + arriving.Key + ")");
            Assert.IsEmpty(Pager.NextRows, "at rest the cue lists nothing: no cost before a finger is down");
            int held = Stack.HeldMedia;

            var panel = Sheet.Root.panel;
            var start = EdgePoint();
            CardTestInput.TouchDown(panel, start);
            yield return null;
            foreach (var step in Line(Vector2.zero, new Vector2(-Pager.PageWidth * 0.45f, 0f), 8))
            {
                CardTestInput.TouchMove(panel, start + step);
                yield return null;
            }
            yield return null;
            Assert.Less(Pager.Offset, -Pager.PageWidth * 0.3f, "precondition: the page is held half way (" + Pager.Offset + ")");

            foreach (string key in arriving.Targets)
            {
                Assert.IsTrue(Stack.IsParked(key), key + ": the arriving page is still set aside mid-swipe");
                Assert.IsNull(Stack.ViewOfBlock(key), key + ": and has no view bound mid-swipe");
            }
            Assert.AreEqual(held, Stack.HeldMedia, "no file was loaded for it");

            Assert.AreEqual(arriving.Targets.Count, Pager.NextRows.Count, "a row per block of the arriving page");
            for (int i = 0; i < arriving.Targets.Count; i++)
            {
                Assert.AreEqual(Nav.RowOf(arriving.Targets[i]).Words, Pager.NextRows[i].Words.text, "row " + i + " says what the card's compact row says");
                Assert.IsNotEmpty(Pager.NextRows[i].Words.text, "row " + i + " has words");
            }
            var cue = Pager.Peek.worldBound;
            var visible = Sheet.Root.worldBound;
            var first = Pager.NextRows[0].Words.worldBound;
            Assert.GreaterOrEqual(first.yMin, cue.yMin, "the first row is inside the cue's top");
            Assert.Less(first.yMax, cue.yMax, "and above its bottom");
            Assert.Greater(first.xMin, cue.xMin, "and inside it from the left");
            Assert.Less(first.xMin, visible.xMax - OnePixel, "and starts on screen, beside the page being left (" + first.xMin + " of " + visible.xMax + ")");
            Assert.AreSame(Pager.Peek, Pager.NextRows[0].Root.parent.parent, "the rows sit in the cue's list");

            CardTestInput.TouchUp(panel, start + new Vector2(-Pager.PageWidth * 0.45f, 0f));
            yield return Rested();
            Assert.AreEqual(1, Page, "the page turned");
            Assert.IsEmpty(Pager.NextRows, "the teaser is cleared once the turn is done");
            AssertShowsOnly(1, "after the turn");
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_GestureMid([Values("before", "after")] string run)
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                PickLook("premium", "light");
                yield return OpenFull(Lamp);
                yield return UsePages();
                yield return Rested();
                var panel = Sheet.Root.panel;
                var start = EdgePoint();
                CardTestInput.TouchDown(panel, start);
                yield return null;
                foreach (var step in Line(Vector2.zero, new Vector2(-Pager.PageWidth * 0.35f, 0f), 8))
                {
                    CardTestInput.TouchMove(panel, start + step);
                    yield return null;
                }
                yield return RoundPrint("U-KIT-GESTURE", "pager_" + run);
                CardTestInput.TouchUp(panel, start + new Vector2(-Pager.PageWidth * 0.35f, 0f));
                yield return Rested();
                SelectionEventBus.Clear();
                yield return CardTestInput.Settle(0.4f);
            }
        }
    }
}
