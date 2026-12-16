using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The page frame's parts: forms, slots, floor, fade stops, button stack.
    // U-CL K4, the page frame's parts: TsScreen (forms, slots in their order), TsScroll (the page floor), TsFade (the stop-list token
    // read as stops) and TsButtonStack (its first button marked, side by side until it is laid out)
    [Category("Services")]
    public class PageFrameTests
    {
        [Test]
        public void TheScreen_WearsOneForm_AnUnknownOneIsThePage()
        {
            foreach (string form in TsScreen.Forms)
            {
                var s = new TsScreen(form);
                Assert.IsTrue(s.ClassListContains(TsScreen.Block) && s.ClassListContains(TsScreen.Block + "--" + form), form);
                Assert.AreEqual(1, TsScreen.Forms.Count(f => s.ClassListContains(TsScreen.Block + "--" + f)), "one form at a time");
            }
            Assert.AreEqual(TsScreen.PageForm, new TsScreen("nope").ScreenForm);
        }

        [Test]
        public void TheScreen_BackdropFirst_ThenTheSafeArea_HeadBodyFootInIt_TheDockLast()
        {
            var s = new TsScreen(TsScreen.PaperForm);
            var head = s.PageHead;
            s.Backdrop = new TsBackdrop(TsBackdrop.Words, null);
            s.Dock = new TsSheet(true);
            Assert.IsFalse(s.DockAboveFoot, "the dock over the whole page by default");
            s.DockAboveFoot = true;
            Assert.AreEqual(StyleKeyword.Null, s.Dock.style.bottom.keyword, "no layout yet: the dock's own bottom");
            Assert.AreSame(s.Backdrop, s[0], "the backdrop under everything, even when it comes last");
            Assert.AreSame(s.Safe, s[1]);
            Assert.AreSame(s.Dock, s[s.childCount - 1]);
            CollectionAssert.AreEqual(new VisualElement[] { head, s.PageBody, s.PageFoot }, s.Safe.Children().ToList());
            Assert.IsInstanceOf<TsScroll>(s.PageBody);
            Assert.IsTrue(s.PageBody.FillPage, "the body is at least the page's height");
            s.Backdrop = null;
            Assert.AreSame(s.Safe, s[0], "a backdrop taken away leaves no gap");
        }

        [Test]
        public void TheBackdrop_DrawsItsVeilWithTheFadePart()
        {
            var b = new TsBackdrop(TsBackdrop.Figure, null);
            Assert.IsNotNull(b.Veil);
            Assert.IsTrue(b.Veil.ClassListContains(TsBackdrop.Block + "__veil") && b.Veil.ClassListContains(TsFade.Block));
            Assert.IsTrue(b.Veil.ClassListContains(TsRoughFrame.SeedSkip), "the veil never moves the hand line's seed");
            Assert.IsNotNull(b.Q<TsHills>(), "a figure page keeps Playful's hills");
            Assert.IsNull(new TsBackdrop(TsBackdrop.Words, null).Q<TsHills>());
        }

        [Test]
        public void TheScroll_HidesItsBars_AndItsFloorGoesWithFillPage()
        {
            var sc = new TsScroll { FillPage = true, Centre = true };
            Assert.AreEqual(ScrollerVisibility.Hidden, sc.verticalScrollerVisibility);
            Assert.AreEqual(ScrollerVisibility.Hidden, sc.horizontalScrollerVisibility);
            Assert.IsTrue(sc.ClassListContains(TsScroll.CentreClass));
            sc.contentContainer.style.minHeight = 300f;
            sc.FillPage = false;
            Assert.AreEqual(StyleKeyword.Null, sc.contentContainer.style.minHeight.keyword, "no floor once the page is not filled");
        }

        [Test]
        public void AStopListToken_IsReadAsStops_OnTheElementsHeight_InItsColour()
        {
            var colour = new Color(0.2f, 0.4f, 0.6f, 0.5f);
            var stops = TsFade.Stops("0 0, 0.25 0.5, 1 1", colour, 200f);
            Assert.AreEqual(3, stops.Count);
            Assert.AreEqual(50f, stops[1].Offset, 1e-4f, "a share of the height");
            Assert.AreEqual(0.25f, stops[1].Colour.a, 1e-4f, "the stop's alpha times the colour's");
            Assert.AreEqual(colour.r, stops[2].Colour.r, 1e-4f);
            Assert.AreEqual(2, TsFade.Stops("0 0, nonsense, 1 1", colour, 10f).Count, "an unreadable pair is skipped");
            Assert.IsEmpty(TsFade.Stops("", colour, 10f));
        }

        [Test]
        public void TheButtonStack_MarksItsFirst_AndStaysSideBySideUntilLaidOut()
        {
            var stack = new TsButtonStack();
            var no = new TsButton("No", "outline-bold");
            var yes = new TsButton("Yes", "positive");
            stack.Add(no);
            stack.Add(yes);
            stack.Fit();
            Assert.IsTrue(no.ClassListContains(TsButtonStack.FirstClass));
            Assert.IsFalse(yes.ClassListContains(TsButtonStack.FirstClass));
            Assert.IsFalse(stack.Stacked, "no room measured yet: nothing to stack");
        }
    }
}
