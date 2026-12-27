// Jump landing, scroll-spy, freeze and navigation options of NavScrollRule.
// Every expectation is derived from the rule's own constants.
using NUnit.Framework;
using TileStories.Card;
using TileStories.Data;

namespace TileStories.Editor.Tests
{
    [Category("Card")]
    public class NavScrollRuleTests
    {
        private const float Content = 3000f;
        private const float Viewport = 600f;
        private static readonly float[] Tops = { 400f, 1100f, 1900f, 2700f };
        private static float SpyLineAt(float offset) => offset + Viewport * NavScrollRule.SpyLineFraction;

        [Test]
        public void TheRange_IsWhatDoesNotFit_AndNeverNegativeOrNaN()
        {
            Assert.AreEqual(2400f, NavScrollRule.Range(Content, Viewport));
            Assert.AreEqual(0f, NavScrollRule.Range(400f, Viewport), "content shorter than the viewport cannot scroll");
            Assert.AreEqual(0f, NavScrollRule.Range(float.NaN, Viewport), "before layout: nothing to scroll");
        }

        [Test]
        public void ATarget_LandsWithItsSlotTopAtTheViewportTop_ClampedToTheRange()
        {
            Assert.AreEqual(1100f, NavScrollRule.TargetOffset(1100f, Content, Viewport), "inside the range: exactly the slot's top");
            Assert.AreEqual(NavScrollRule.Range(Content, Viewport), NavScrollRule.TargetOffset(2700f, Content, Viewport),
                "a slot too close to the end: the clamp stops at the range (its top then sits lower in the viewport)");
            Assert.AreEqual(0f, NavScrollRule.TargetOffset(-5f, Content, Viewport), "never above the top");
            Assert.AreEqual(0f, NavScrollRule.TargetOffset(float.NaN, Content, Viewport), "an unlaid slot goes nowhere");
            Assert.AreEqual(0f, NavScrollRule.TargetOffset(300f, 400f, Viewport), "a stack that does not scroll stays at 0");
        }

        [Test]
        public void TheSpy_NamesTheLastSectionWhoseFirstTargetIsAboveTheSpyLine_AtThreeOffsets()
        {
            Assert.Less(SpyLineAt(0f), Tops[0], "precondition: at the top the line has not reached the first section");
            Assert.AreEqual(0, NavScrollRule.CurrentSection(Tops, 0f, Content, Viewport), "before any section: the first is named");

            float second = Tops[1] - Viewport * NavScrollRule.SpyLineFraction;
            Assert.AreEqual(1, NavScrollRule.CurrentSection(Tops, second, Content, Viewport), "the line exactly on section 2's top");
            Assert.AreEqual(0, NavScrollRule.CurrentSection(Tops, second - 1f, Content, Viewport), "one unit earlier: still section 1");

            float third = Tops[2];
            Assert.That(SpyLineAt(third), Is.LessThan(Tops[3]), "precondition: the line is before section 4");
            Assert.AreEqual(2, NavScrollRule.CurrentSection(Tops, third, Content, Viewport));
        }

        [Test]
        public void TheFirstSection_IsReachedOnlyOnceTheLinePassesItsTop_OrAtTheEnd()
        {
            float at = Tops[0] - Viewport * NavScrollRule.SpyLineFraction;
            Assert.IsFalse(NavScrollRule.Reached(Tops[0], 0f, Content, Viewport), "at the top the hero holds the line: no section yet");
            Assert.IsFalse(NavScrollRule.Reached(Tops[0], at - 1f, Content, Viewport), "one unit before the line");
            Assert.IsTrue(NavScrollRule.Reached(Tops[0], at, Content, Viewport), "the line on the first top");
            Assert.IsTrue(NavScrollRule.Reached(Tops[3], NavScrollRule.Range(Content, Viewport), Content, Viewport), "at the end: reached");
            Assert.IsFalse(NavScrollRule.Reached(float.NaN, 0f, Content, Viewport), "an unlaid slot is never reached");
        }

        [Test]
        public void AtTheEndOfTheRange_TheLastSectionIsNamed_EvenIfItsTopNeverReachesTheLine()
        {
            float range = NavScrollRule.Range(Content, Viewport);
            Assert.Greater(Tops[3], SpyLineAt(range), "precondition: the last section is short -- its top stays under the line at the end");
            Assert.AreEqual(3, NavScrollRule.CurrentSection(Tops, range, Content, Viewport), "at the end: the last section");
            Assert.AreEqual(3, NavScrollRule.CurrentSection(Tops, range - NavScrollRule.EndTolerance, Content, Viewport),
                "within the end tolerance of the range: the clamp may rest a fraction short");
            Assert.AreEqual(2, NavScrollRule.CurrentSection(Tops, range - NavScrollRule.EndTolerance - 1f, Content, Viewport),
                "further from the end: back to the line's answer");
        }

        [Test]
        public void AStackThatDoesNotScroll_IsReadFromItsTop_AndNoSectionNamesNone()
        {
            var fits = new[] { 50f, 300f, 450f };
            Assert.Less(SpyLineAt(0f), fits[1], "precondition: the line is before the second section");
            Assert.AreEqual(0, NavScrollRule.CurrentSection(fits, 0f, 500f, Viewport),
                "everything fits (range 0): the top reading wins, not 'at the end' (which would name the last)");
            Assert.AreEqual(-1, NavScrollRule.CurrentSection(new float[0], 0f, Content, Viewport));
            Assert.AreEqual(-1, NavScrollRule.CurrentSection(null, 0f, Content, Viewport));
        }

        [Test]
        public void AShortSection_LandedAtTheTop_IsTheOneRead_NotTheNextWhoseTopIsPastTheLineToo()
        {
            float spy = Viewport * NavScrollRule.SpyLineFraction;
            float shortTop = 1100f;
            float shortHeight = spy * 0.75f;
            var tops = new[] { 400f, shortTop, shortTop + shortHeight, 2700f };
            Assert.Less(tops[2], SpyLineAt(shortTop), "precondition: landed on the short section, the next one's top is past the line too");
            Assert.Less(shortTop, NavScrollRule.Range(Content, Viewport), "precondition: the short section can reach the viewport's top");

            Assert.AreEqual(1, NavScrollRule.CurrentSection(tops, shortTop, Content, Viewport), "landed: the short section, at the viewport's top");
            Assert.AreEqual(1, NavScrollRule.CurrentSection(tops, shortTop + NavScrollRule.LandingTolerance, Content, Viewport),
                "a landing that rests a rounding past its top: still the short section");
            Assert.AreEqual(2, NavScrollRule.CurrentSection(tops, shortTop + NavScrollRule.LandingTolerance + 1f, Content, Viewport),
                "its top scrolled away: the next section, already past the line, is read");
            Assert.AreEqual(1, NavScrollRule.CurrentSection(tops, shortTop - spy, Content, Viewport), "the line exactly on the short top");
            Assert.AreEqual(0, NavScrollRule.CurrentSection(tops, shortTop - spy - 1f, Content, Viewport), "one unit earlier: still the section above");
            float bothPast = (tops[2] - spy + shortTop) * 0.5f;
            Assert.LessOrEqual(tops[2], SpyLineAt(bothPast), "precondition: the next top is past the line");
            Assert.Greater(shortTop, bothPast, "precondition: the short top sits below the viewport's top");
            Assert.AreEqual(1, NavScrollRule.CurrentSection(tops, bothPast, Content, Viewport),
                "the next top past the line while the short one sits lower on screen: the short one, nearer the top");
        }

        [Test]
        public void TwoShortSectionsInARow_TheOneAtTheViewportTopIsRead()
        {
            float spy = Viewport * NavScrollRule.SpyLineFraction;
            var tops = new[] { 400f, 1100f, 1100f + spy * 0.4f, 1100f + spy * 0.8f, 2700f };
            Assert.AreEqual(1, NavScrollRule.CurrentSection(tops, tops[1], Content, Viewport), "landed on the first short one");
            Assert.AreEqual(2, NavScrollRule.CurrentSection(tops, tops[2], Content, Viewport), "landed on the second: the one above it is off screen");
            Assert.AreEqual(3, NavScrollRule.CurrentSection(tops, tops[3], Content, Viewport), "landed on the third");
        }

        [Test]
        public void ABlockIsViewed_OnceTheSpyLinePassedItsTop_JustAboveYes_JustBelowNo()
        {
            const float offset = 1000f, height = 150f;
            float line = SpyLineAt(offset);
            Assert.IsTrue(NavScrollRule.HasViewed(true, line - 1f, line - 1f + height, offset, Content, Viewport), "its top one unit above the line");
            Assert.IsTrue(NavScrollRule.HasViewed(true, line, line + height, offset, Content, Viewport), "its top exactly on the line");
            Assert.IsFalse(NavScrollRule.HasViewed(true, line + 1f, line + 1f + height, offset, Content, Viewport),
                "its top one unit below the line: on screen, but not read yet");
            Assert.IsTrue(NavScrollRule.HasViewed(true, offset - 100f, offset + 20f, offset, Content, Viewport),
                "a tall block whose top went off the top while its end still shows: the line passed it");
        }

        [Test]
        public void ABlockOffScreen_IsNeverViewed_EvenWithItsTopAboveTheLine()
        {
            const float offset = 1000f;
            Assert.IsFalse(NavScrollRule.HasViewed(true, 700f, 1000f, offset, Content, Viewport), "it ends exactly at the viewport's top");
            Assert.IsFalse(NavScrollRule.HasViewed(true, 200f, 400f, offset, Content, Viewport), "far above");
            Assert.IsFalse(NavScrollRule.HasViewed(true, offset + Viewport, offset + Viewport + 100f, offset, Content, Viewport), "below the viewport");
        }

        [Test]
        public void AtTheEndOfTheStack_EveryBlockOnScreenIsViewed_AndOnAStackThatDoesNotScroll()
        {
            float range = NavScrollRule.Range(Content, Viewport);
            float lowTop = Content - 120f;
            Assert.Greater(lowTop, SpyLineAt(range), "precondition: the last block's top stays under the line even at the end");
            Assert.IsTrue(NavScrollRule.HasViewed(true, lowTop, Content, range, Content, Viewport), "at the end: the line can go no further, it counts");
            Assert.IsTrue(NavScrollRule.HasViewed(true, lowTop, Content, range - NavScrollRule.EndTolerance, Content, Viewport), "within the end tolerance");
            Assert.IsFalse(NavScrollRule.HasViewed(true, lowTop, Content, range - NavScrollRule.EndTolerance - 1f, Content, Viewport),
                "further from the end: back to the line's answer");
            Assert.IsTrue(NavScrollRule.HasViewed(true, 450f, 520f, 0f, 520f, Viewport),
                "a stack that does not scroll is all in view: its lowest block counts although it sits under the line");
        }

        [Test]
        public void AClosedRow_IsNeverViewed_WhereverTheStackIs_AndAnOpenRowIsMeasuredByItsContent()
        {
            float offset = 600f;
            float line = SpyLineAt(offset);
            Assert.IsFalse(NavScrollRule.HasViewed(false, line - 40f, line + 20f, offset, Content, Viewport), "closed, on screen, past the line");
            float range = NavScrollRule.Range(Content, Viewport);
            Assert.IsFalse(NavScrollRule.HasViewed(false, Content - 60f, Content, range, Content, Viewport), "closed, at the end of the stack");
            Assert.IsFalse(NavScrollRule.HasViewed(false, 450f, 520f, 0f, 520f, Viewport), "closed, on a stack that does not scroll");
            float rowTop = line - 40f;
            float contentTop = rowTop + 56f;
            Assert.Greater(contentTop, line, "precondition: the row's line is past the spy line, its content is not");
            Assert.IsFalse(NavScrollRule.HasViewed(true, contentTop, contentTop + 300f, offset, Content, Viewport),
                "open, its content still under the line: not read yet");
            Assert.IsTrue(NavScrollRule.HasViewed(true, contentTop, contentTop + 300f, contentTop - Viewport * NavScrollRule.SpyLineFraction, Content, Viewport),
                "open, its content's top reaches the line: read");
        }

        [Test]
        public void NoViewportOrNoLayout_ViewsNothing()
        {
            Assert.IsFalse(NavScrollRule.HasViewed(true, 0f, 100f, 0f, Content, 0f), "the peek stop: no viewport, nothing is visible");
            Assert.IsFalse(NavScrollRule.HasViewed(true, float.NaN, 100f, 0f, Content, Viewport), "a slot not laid out yet");
            Assert.IsFalse(NavScrollRule.HasViewed(true, 0f, float.NaN, 0f, Content, Viewport));
            Assert.IsFalse(NavScrollRule.HasViewed(true, 0f, 100f, 0f, float.NaN, Viewport), "no content height yet");
            Assert.IsFalse(NavScrollRule.HasViewed(true, 0f, 100f, 0f, Content, float.NaN));
        }

        [Test]
        public void AZeroPixelViewport_NeverCountsABlockAsViewed_EvenOneStraddlingTheOffset()
        {
            const float offset = 500f;
            Assert.IsFalse(NavScrollRule.HasViewed(true, offset - 100f, offset + 100f, offset, Content, 0f),
                "a block across the offset, its top above the line: with no viewport nothing is visible");
            Assert.IsFalse(NavScrollRule.HasViewed(true, offset - 100f, offset + 100f, offset, 0f, 0f), "a stack with no content and no viewport");
            Assert.IsFalse(NavScrollRule.HasViewed(true, offset - 100f, offset + 100f, offset, Content, -1f), "a negative viewport is none either");
            Assert.IsTrue(NavScrollRule.HasViewed(true, offset - 100f, offset + 100f, offset, Content, Viewport),
                "precondition: the same block with a real viewport IS viewed");
        }

        [Test]
        public void WhileAJumpGlides_TheSpyIsFrozenOnItsSection_ThenReleased()
        {
            foreach (int passing in new[] { 0, 1, 2 })
                Assert.AreEqual(3, NavScrollRule.Spy(followScroll: true, jumpSection: 3, measured: passing, current: 0), "frozen while gliding past " + passing);
            Assert.AreEqual(2, NavScrollRule.Spy(followScroll: true, jumpSection: -1, measured: 2, current: 3), "released: the scroll's answer again");
            Assert.AreEqual(3, NavScrollRule.Spy(followScroll: false, jumpSection: 3, measured: 1, current: 0), "Follow Scroll off: a jump still moves it");
            Assert.AreEqual(3, NavScrollRule.Spy(followScroll: false, jumpSection: -1, measured: 1, current: 3), "Follow Scroll off: scrolling does not");
        }

        [Test]
        public void TheThreeOptions_ReadTheirDefaults_AndReduceMotionForcesInstant()
        {
            var defaults = new CardNavigationSettings();
            Assert.IsTrue(NavScrollRule.RaisesToFull(defaults), "Jump Opens Card To defaults to Full");
            Assert.IsTrue(NavScrollRule.RaisesToFull(null));
            Assert.IsTrue(NavScrollRule.RaisesToFull(new CardNavigationSettings { jump_raises_to = "typo" }), "an unknown value is the default");
            Assert.IsFalse(NavScrollRule.RaisesToFull(new CardNavigationSettings { jump_raises_to = CardOptions.JumpRaisesKeep }));

            Assert.IsFalse(NavScrollRule.IsInstant(defaults), "Jump Motion defaults to smooth");
            Assert.IsTrue(NavScrollRule.IsInstant(new CardNavigationSettings { jump_motion = CardOptions.JumpMotionInstant }));

            Assert.IsTrue(NavScrollRule.FollowsScroll(defaults), "Follow Scroll defaults to on");
            Assert.IsTrue(NavScrollRule.FollowsScroll(null));
            Assert.IsFalse(NavScrollRule.FollowsScroll(new CardNavigationSettings { follow_scroll = false }));
        }

        private static readonly float[] RunTops = { 400f, 800f, 1200f, 1600f, 2000f, 2700f };
        private static readonly int[] RunSections = { 0, 1, 2, 1, 3, 2 };
        private const int Visit = 1, Media = 2, Play = 3;

        [Test]
        public void Interleaved_EveryRunBoundary_TheLineOnARunsTop_NamesItsSection_OneUnitEarlier_TheRunBefore()
        {
            float spy = Viewport * NavScrollRule.SpyLineFraction;
            for (int i = 1; i < RunTops.Length; i++)
            {
                float onTop = RunTops[i] - spy;
                if (onTop >= NavScrollRule.Range(Content, Viewport) - NavScrollRule.EndTolerance) continue;
                Assert.AreEqual(RunSections[i], NavScrollRule.SectionAt(RunTops, RunSections, onTop, Content, Viewport),
                    "run " + i + ": the line exactly on its top names its section");
                Assert.AreEqual(RunSections[i - 1], NavScrollRule.SectionAt(RunTops, RunSections, onTop - 1f, Content, Viewport),
                    "run " + i + ": one unit earlier, still the run before");
            }
            Assert.AreEqual(0, NavScrollRule.SectionAt(RunTops, RunSections, 0f, Content, Viewport), "before any run reaches the line: the first");
            Assert.AreEqual(Visit, NavScrollRule.SectionAt(RunTops, RunSections, RunTops[3], Content, Viewport),
                "mid-way into Visit's second run: Visit, not Media (the section of the last FIRST top passed)");
        }

        [Test]
        public void Interleaved_AShortRun_LandedAtTheTop_IsTheOneRead()
        {
            float spy = Viewport * NavScrollRule.SpyLineFraction;
            var tops = new[] { 400f, 1200f, 1300f, 1300f + spy * 0.75f };
            var sections = new[] { 0, Media, Visit, Media };
            Assert.LessOrEqual(tops[3], SpyLineAt(tops[2]), "precondition: landed on the short Visit run, the Media run after it is past the line too");
            Assert.AreEqual(Visit, NavScrollRule.SectionAt(tops, sections, tops[2], Content, Viewport), "landed on the short Visit run: Visit");
            Assert.AreEqual(Media, NavScrollRule.SectionAt(tops, sections, tops[2] + NavScrollRule.LandingTolerance + 1f, Content, Viewport),
                "its top scrolled away: the Media run after it, already past the line");
            Assert.AreEqual(Visit, NavScrollRule.SectionAt(tops, sections, (tops[3] - spy + tops[2]) * 0.5f, Content, Viewport),
                "the next run's top past the line while the short one still sits on screen: the short one");
        }

        [Test]
        public void Interleaved_AtTheEnd_TheLastRunsSectionIsNamed()
        {
            float range = NavScrollRule.Range(Content, Viewport);
            Assert.Greater(RunTops[5], SpyLineAt(range), "precondition: the last run is short -- its top never reaches the line");
            Assert.AreEqual(Media, NavScrollRule.SectionAt(RunTops, RunSections, range, Content, Viewport), "at the end: the last run's section, Media");
            Assert.AreEqual(Play, NavScrollRule.SectionAt(RunTops, RunSections, range - NavScrollRule.EndTolerance - 1f, Content, Viewport),
                "just before the end: the line's answer, Play");
        }

        [Test]
        public void Interleaved_ARunNotLaidOut_IsNeverNamed()
        {
            float inf = float.PositiveInfinity;
            var tops = new[] { inf, 800f, inf, 1100f, inf, inf };
            float range = NavScrollRule.Range(Content, Viewport);
            for (float offset = tops[1] - Viewport * NavScrollRule.SpyLineFraction; offset <= range; offset += 50f)
                Assert.AreEqual(Visit, NavScrollRule.SectionAt(tops, RunSections, offset, Content, Viewport), "offset " + offset + ": only Visit is on screen");
            Assert.AreEqual(-1, NavScrollRule.SectionAt(new float[0], new int[0], 0f, Content, Viewport), "no run: no section");
            Assert.AreEqual(-1, NavScrollRule.SectionAt(null, null, 0f, Content, Viewport));
        }

        [Test]
        public void ByFamily_OneRunPerSection_NamesExactlyWhatTheSectionsFirstTopsName_AtEveryOffset()
        {
            float spy = Viewport * NavScrollRule.SpyLineFraction;
            var fixtures = new[] { Tops, new[] { 400f, 1100f, 1100f + spy * 0.75f, 2700f }, new[] { 400f, 1100f, 1100f + spy * 0.4f, 1100f + spy * 0.8f, 2700f } };
            float range = NavScrollRule.Range(Content, Viewport);
            foreach (var tops in fixtures)
            {
                var oneRunEach = new int[tops.Length];
                for (int i = 0; i < tops.Length; i++) oneRunEach[i] = i;
                int compared = 0;
                for (float offset = 0f; offset <= range; offset += 1f, compared++)
                    Assert.AreEqual(NavScrollRule.CurrentSection(tops, offset, Content, Viewport), NavScrollRule.SectionAt(tops, oneRunEach, offset, Content, Viewport),
                        tops.Length + " sections, offset " + offset);
                Assert.Greater(compared, 2000, "precondition: the whole range was swept");
            }
        }
    }
}
