using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.AppShell;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The app's path (U-AP1a; NB-60..84, MD-516/517, 546..551): one list of lines in RouterRule — start, append, the loop erased, the root
    // pinned, Keep, one line back with its state, ✕ to the base, the guide's one landing line, the head's crumb and the list.
    [Category("AppShell")]
    public class AppShellPathTests
    {
        private LabShell _shell;

        [SetUp]
        public void SetUp() => _shell = new LabShell();

        private static RouterState OnWall() => new RouterState { View = RouterRule.Main, Stop = RouterRule.Half };

        private static string Lines(RouterState s) => string.Join(",", s.History.Select(l => l.Address == "" ? "[" + l.Screen + "]" : l.Address));

        private string Back(RouterState s, List<RouterChange> changes, bool wall = true) =>
            RouterRule.Back(s, wall, _shell.Screens, _shell.Overlays, changes);

        [Test]
        public void Start_TheBaseAndThePage()
        {
            var s = OnWall();
            var c = RouterRule.Visit(s, "poi:a", "card", start: true);
            Assert.AreEqual("[main],poi:a", Lines(s));
            Assert.AreEqual(RouterRule.PageChange, c.Single().Kind);
            var e = new RouterState { View = RouterRule.Explore };
            RouterRule.Visit(e, "poi:a", "card", start: true);
            Assert.AreEqual("[explore],poi:a", Lines(e), "the base = the screen the path started on (NB-80)");
            var k = new RouterState { View = "kpage" };
            RouterRule.Visit(k, "poi:a", "card");
            Assert.AreEqual("[main],poi:a", Lines(k), "an empty path starts at the wall when the screen is no base");
        }

        [Test]
        public void Append_RemembersWhereFrom_AndStartAgainClears()
        {
            var s = OnWall();
            RouterRule.Visit(s, "poi:a", "card", start: true);
            RouterRule.Visit(s, "poi:a/b:k", "block");
            RouterRule.Visit(s, "poi:b", "card", PathJump.Place);
            Assert.AreEqual("[main],poi:a,poi:a/b:k,poi:b", Lines(s));
            Assert.AreEqual("poi:a/b:k", s.History[3].From);
            Assert.AreEqual(PathJump.Place, s.History[3].Jump);
            RouterRule.Visit(s, "poi:c", "card", start: true);
            Assert.AreEqual("[main],poi:c", Lines(s), "a base's own control starts a new path");
        }

        [Test]
        public void Loop_Erased_WithItsStateHandedBack()
        {
            var s = OnWall();
            RouterRule.Visit(s, "poi:a", "card", start: true, state: "a-state");
            RouterRule.Visit(s, "poi:a/b:k", "block");
            RouterRule.Visit(s, "poi:b", "card");
            var c = RouterRule.Visit(s, "poi:a", "card");
            Assert.AreEqual("[main],poi:a", Lines(s), "MD-516: the lines above the page returned to go");
            Assert.IsTrue(c.Single().Back);
            Assert.AreEqual("a-state", c.Single().State);
        }

        [Test]
        public void SamePage_NoChange()
        {
            var s = OnWall();
            RouterRule.Visit(s, "poi:a", "card", start: true);
            Assert.IsEmpty(RouterRule.Visit(s, "poi:a", "card"));
            Assert.IsEmpty(RouterRule.Visit(s, "poi:a", "card", start: true), "start on the page shown = nothing");
            Assert.AreEqual("[main],poi:a", Lines(s));
        }

        [Test]
        public void TwentyOnePages_RootPinned_TheOldestAfterItLeaves()
        {
            var s = OnWall();
            RouterRule.Visit(s, "poi:root", "card", start: true);
            for (int i = 1; i <= 20; i++) RouterRule.Visit(s, "poi:p" + i, "card");
            Assert.AreEqual(RouterRule.MaxLines + 1, s.History.Count);
            Assert.AreEqual("poi:root", s.History[1].Address, "MD-517: the root stays");
            Assert.AreEqual("poi:p2", s.History[2].Address, "p1 left");
            Assert.AreEqual("poi:p20", s.History.Last().Address);
        }

        [Test]
        public void Keep_TheStateAndTheAddressFollowing()
        {
            var s = OnWall();
            RouterRule.Visit(s, "poi:a", "card", start: true);
            RouterRule.Visit(s, "poi:a/m:1", "viewer");
            Assert.IsTrue(RouterRule.Keep(s, "poi:a", "scroll 300"));
            Assert.IsTrue(RouterRule.Keep(s, "poi:a", null), "null keeps the one it has");
            Assert.AreEqual("scroll 300", s.History[1].State);
            Assert.IsTrue(RouterRule.Keep(s, "poi:a/m:1", null, "poi:a/m:2"));
            Assert.AreEqual("[main],poi:a,poi:a/m:2", Lines(s), "Q3: one line, its address follows the item shown");
            Assert.IsTrue(RouterRule.Keep(s, "poi:a/m:2", null, "poi:a"));
            Assert.AreEqual("poi:a/m:2", s.History[2].Address, "never renamed onto another line's address");
            Assert.IsFalse(RouterRule.Keep(s, "poi:z", "x"));
        }

        [Test]
        public void Back_OneLine_WithItsState_TheRootClosesThePath()
        {
            var s = OnWall();
            RouterRule.Visit(s, "poi:a", "card", start: true);
            RouterRule.Keep(s, "poi:a", "a-state");
            RouterRule.Visit(s, "poi:a/b:k", "block");
            var changes = new List<RouterChange>();
            Assert.AreEqual(RouterRule.PageChange, Back(s, changes));
            Assert.AreEqual("[main],poi:a", Lines(s));
            var page = changes.Single(c => c.Kind == RouterRule.PageChange);
            Assert.IsTrue(page.Back);
            Assert.AreEqual("poi:a", page.To);
            Assert.AreEqual("a-state", page.State);
            changes.Clear();
            Assert.AreEqual(RouterRule.PageChange, Back(s, changes), "the root's Back = ✕");
            Assert.IsEmpty(s.History);
            Assert.AreEqual("", changes.First().To, "the page change goes first: every owner closes its pages");
            Assert.AreEqual(RouterRule.Closed, s.Stop);
        }

        [Test]
        public void Back_OverlaysFirst_ThenThePath()
        {
            var s = OnWall();
            RouterRule.Visit(s, "poi:a", "card", start: true);
            RouterRule.Visit(s, "poi:a/b:k", "block");
            RouterRule.SetOverlay(s, "ask", true, _shell.Overlays);
            Assert.AreEqual("ask", Back(s, new List<RouterChange>()));
            Assert.AreEqual(3, s.History.Count, "the overlay closed, the path untouched");
        }

        [Test]
        public void Back_PathNotOnScreen_TheScreensAnswer()
        {
            var s = OnWall();
            RouterRule.Visit(s, "poi:a", "card", start: true);
            RouterRule.Visit(s, "poi:a/b:k", "block");
            RouterRule.Go(s, RouterRule.Explore, _shell.Screens);
            Assert.AreEqual(3, s.History.Count, "a bar switch keeps the path (NB-66)");
            Assert.AreEqual(RouterRule.Explore, Back(s, new List<RouterChange>()), "Back on Explore = the screens, the path waits");
            Assert.AreEqual(RouterRule.Main, s.View);
            Assert.AreEqual(3, s.History.Count);
        }

        [Test]
        public void ClosePath_ToTheBaseItStartedAt()
        {
            foreach (string b in new[] { RouterRule.Main, RouterRule.Explore, RouterRule.You })
            {
                var s = new RouterState { View = b, Stop = RouterRule.Half };
                RouterRule.Visit(s, "poi:a", "card", start: true);
                if (b != RouterRule.Main) RouterRule.Go(s, RouterRule.Main, _shell.Screens, RouterRule.Full);
                RouterRule.Visit(s, "poi:a/b:k", "block");
                RouterRule.ClosePath(s, true, _shell.Screens);
                Assert.AreEqual(b, s.View, "✕ from a path started on " + b);
                Assert.AreEqual(RouterRule.Closed, s.Stop);
                Assert.IsEmpty(s.History);
            }
        }

        [Test]
        public void ClosePath_NoWallPicture_TheScreenBefore_ElseExplore()
        {
            var s = OnWall();
            RouterRule.Visit(s, "poi:a", "card", start: true);
            RouterRule.ClosePath(s, false, _shell.Screens);
            Assert.AreEqual(RouterRule.Explore, s.View, "no screen before: Explore");
            var y = new RouterState { View = RouterRule.You };
            RouterRule.Go(y, RouterRule.Main, _shell.Screens, RouterRule.Full);
            RouterRule.Visit(y, "poi:a", "card");
            RouterRule.ClosePath(y, false, _shell.Screens);
            Assert.AreEqual(RouterRule.You, y.View, "camera-less: the screen before");
        }

        [Test]
        public void Reset_ClearsScreensAndPath()
        {
            var s = OnWall();
            RouterRule.Go(s, RouterRule.Explore, _shell.Screens);
            RouterRule.Visit(s, "poi:a", "card", start: true);
            RouterRule.BeginGuide(s);
            RouterRule.Go(s, RouterRule.Main, _shell.Screens, reset: true);
            Assert.IsEmpty(s.Screens);
            Assert.IsEmpty(s.History);
            Assert.AreEqual(-1, s.GuideAt);
        }

        [Test]
        public void Guide_ThreeVisits_OneLandingLine_StartIgnored()
        {
            var s = OnWall();
            RouterRule.Visit(s, "poi:a", "card", start: true);
            RouterRule.BeginGuide(s);
            RouterRule.Visit(s, "poi:b", "card", start: true);
            RouterRule.Visit(s, "poi:b/b:k", "block");
            RouterRule.Visit(s, "poi:c", "card");
            RouterRule.EndGuide(s);
            Assert.AreEqual("[main],poi:a,poi:c", Lines(s), "MD-551: one line where the guide's hand landed");
            Assert.AreEqual(PathJump.Guide, s.History[2].Jump);
            Assert.AreEqual(-1, s.GuideAt);
            RouterRule.Visit(s, "poi:d", "card");
            Assert.AreEqual("[main],poi:a,poi:c,poi:d", Lines(s), "after the guide: pages add again");
        }

        [Test]
        public void Guide_OnAnEmptyPath_StartsIt()
        {
            var s = OnWall();
            RouterRule.BeginGuide(s);
            RouterRule.Visit(s, "poi:a", "card");
            RouterRule.Visit(s, "poi:b", "card");
            Assert.AreEqual("[main],poi:b", Lines(s));
            Assert.AreEqual(PathJump.Guide, s.History[1].Jump);
        }

        [Test]
        public void ReturnTo_ARowOfTheList()
        {
            var s = OnWall();
            RouterRule.Visit(s, "poi:a", "card", start: true);
            RouterRule.Visit(s, "poi:b", "card", state: "b-state");
            RouterRule.Visit(s, "poi:c", "card");
            var c = RouterRule.ReturnTo(s, "poi:b");
            Assert.AreEqual("[main],poi:a,poi:b", Lines(s));
            Assert.AreEqual("b-state", c.Single().State);
            Assert.IsTrue(c.Single().Back);
            Assert.IsEmpty(RouterRule.ReturnTo(s, "poi:b"), "the page shown = nothing");
            Assert.IsEmpty(RouterRule.ReturnTo(s, "poi:z"));
        }

        [Test]
        public void Crumb_RootOnly_Child_Long_FromExplore_NullOnABase()
        {
            var s = OnWall();
            Assert.IsNull(RouterRule.Crumb(s), "a base: no crumb");
            RouterRule.Visit(s, "poi:a", "card", start: true);
            var root = RouterRule.Crumb(s);
            Assert.AreEqual(("main", "poi:a", "", 0, 1), (root.BaseScreen, root.Root, root.Previous, root.Skipped, root.Pages), "root card: base only");
            RouterRule.Visit(s, "poi:a/b:k", "block");
            var child = RouterRule.Crumb(s);
            Assert.AreEqual(("poi:a", "", 0), (child.Root, child.Previous, child.Skipped), "the previous is the root: the root only");
            RouterRule.Visit(s, "poi:b", "card");
            RouterRule.Visit(s, "poi:c", "card");
            RouterRule.Visit(s, "poi:d", "card");
            var longer = RouterRule.Crumb(s);
            Assert.AreEqual(("poi:a", "poi:c", 2, 5), (longer.Root, longer.Previous, longer.Skipped, longer.Pages));
            var e = new RouterState { View = RouterRule.Explore };
            RouterRule.Visit(e, "poi:a", "card", start: true);
            Assert.AreEqual(RouterRule.Explore, RouterRule.Crumb(e).BaseScreen);
        }

        [Test]
        public void List_NewestFirst_BaseLeftOut()
        {
            var s = OnWall();
            RouterRule.Visit(s, "poi:a", "card", start: true);
            RouterRule.Visit(s, "poi:b", "card");
            RouterRule.Visit(s, "poi:c", "card");
            Assert.AreEqual(new[] { "poi:c", "poi:b", "poi:a" }, RouterRule.List(s).Select(l => l.Address).ToArray());
        }
    }
}
