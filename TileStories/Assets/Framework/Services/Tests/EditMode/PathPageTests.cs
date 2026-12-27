// PathPage on the real router: visits, keeps, restores its own line.
// Another owner's line lets it go only once its own left the path; one line across a sibling turn; the one replay flag while handed back.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class PathPageTests
    {
        private sealed class Part : IPagePart
        {
            public float Value;
            public float Loaded = float.NaN;

            public void Save(PageState state) => state.Scroll = Value;
            public void Load(PageState state) => Loaded = state.Scroll;
        }

        private AppRouter _router;

        [SetUp]
        public void Start()
        {
            PathPage.ResetStaticState();
            _router = new AppRouter(AppScreens.Build());
            _router.Go("main", RouterRule.Half, true);
            _router.Visit("poi:a", "card", start: true);
        }

        [TearDown]
        public void End() => PathPage.ResetStaticState();

        private PathPage Page(string owner) => new(owner, new VisualElement()) { Router = () => _router };

        private PageState StateOf(string address) => _router.State.History.Find(l => l.Address == address)?.State as PageState;

        [Test]
        public void Open_VisitsItsLine_KeepingThePageOnTopFirst_WithItsOwnAndItsParts()
        {
            var block = Page("full");
            var part = new Part();
            block.Add(part);
            block.Capture = () => "own";
            block.Open("poi:a/b:k", "block", baseAddress: "poi:a");
            Assert.AreEqual("poi:a/b:k", _router.Here);
            Assert.AreEqual("full", StateOf("poi:a/b:k").Owner, "the line carries its owner");
            Assert.IsTrue(block.IsHere);

            part.Value = 120f;
            var media = Page("media");
            media.Open("poi:a/b:k/m:0", "item");
            var kept = StateOf("poi:a/b:k");
            Assert.AreEqual(120f, kept.Scroll, "the page on top kept its part before the child visited");
            Assert.AreEqual("own", kept.Own, "and its own state");
            Assert.AreEqual("poi:a/b:k/m:0", _router.Here);
        }

        [Test]
        public void ItsOwnLineHandedBack_Restores_UnderTheOneReplayFlag_PartsAfter()
        {
            var block = Page("full");
            var part = new Part { Value = 80f };
            block.Add(part);
            var order = new List<string>();
            bool replaying = false;
            int lines = 0;
            block.Restore = s =>
            {
                order.Add("restore " + s.Address);
                replaying = PathPage.Replaying;
                lines = _router.State.History.Count;
                block.Open(s.Address, "block");
                block.Keep();
            };
            block.Open("poi:a/b:k", "block");
            var viewer = Page("viewer");
            viewer.Open("poi:a/b:k/m:1", "viewer");
            part.Loaded = float.NaN;
            _router.Back();
            CollectionAssert.AreEqual(new[] { "restore poi:a/b:k" }, order);
            Assert.IsTrue(replaying, "Replaying while the line is handed back");
            Assert.IsFalse(PathPage.Replaying, "and off after");
            Assert.AreEqual(lines, _router.State.History.Count, "nothing visited while replaying");
            Assert.AreEqual(80f, part.Loaded, "the part loaded the scroll it kept");
            Assert.AreEqual("poi:a/b:k", block.Address);
        }

        [Test]
        public void ItsLineReopenedLater_ByItsOwner_StillGetsItsKeptState()
        {
            var block = Page("full");
            var part = new Part { Value = 90f };
            block.Add(part);
            block.Restore = _ => block.Shut();
            block.Open("poi:a/b:k", "block");
            Page("viewer").Open("poi:a/b:k/m:0", "viewer");
            part.Loaded = float.NaN;
            _router.Back();
            Assert.IsTrue(float.IsNaN(part.Loaded), "not reopened yet: nothing loaded");
            Assert.IsFalse(PathPage.Replaying);
            block.Open("poi:a/b:k", "block");
            Assert.AreEqual(90f, part.Loaded, "the later open (another place's card bound first) loads the line's kept scroll, not a fresh one");
            part.Loaded = 1f;
            block.Shut();
            block.Open("poi:a/b:k", "block");
            Assert.IsTrue(float.IsNaN(part.Loaded), "once only: the next open starts fresh");
        }

        [Test]
        public void AScrollHold_GivesUp_WhenReached_OrAfterFourLayoutPasses_AndASiblingTurnClearsIt()
        {
            Assert.IsNaN(ScrollPart.Next(300f, 300.2f, 0), "reached");
            Assert.AreEqual(300f, ScrollPart.Next(300f, 120f, 3), "clamped by a short layout: still held while pictures load");
            Assert.IsNaN(ScrollPart.Next(300f, 120f, 4), "the content stays shorter than the kept offset: let go, never yank later");

            var scroll = new ScrollView();
            var held = new ScrollPart(scroll);
            var block = Page("full");
            block.Add(held);
            block.Open("poi:a/b:k", "block");
            held.Load(new PageState { Scroll = 500f });
            Assert.IsTrue(held.Holding, "precondition: held (no layout yet)");
            block.Show("poi:a/b:j");
            Assert.IsFalse(held.Holding, "a sibling turn starts the next page fresh");
        }

        [Test]
        public void AnotherOwnersLine_IsLost_TheCardsLineToo()
        {
            var block = Page("full");
            int lost = 0, restored = 0;
            block.Lost = () => lost++;
            block.Restore = _ => restored++;
            block.Open("poi:a/b:k", "block");
            _router.Back();
            Assert.AreEqual("poi:a", _router.Here);
            Assert.AreEqual((1, 0), (lost, restored), "the card's line is not the page's: it lets go");
            Assert.AreEqual("", block.Address, "off the path");
            _router.ClosePath();
            Assert.AreEqual(1, lost, "a page off the path hears nothing more");
        }

        [Test]
        public void AChildsLineHandedBack_LeavesThePageUnderIt_AndItsOwnStateStillComesBack()
        {
            var card = Page("card");
            var block = Page("full");
            var part = new Part { Value = 40f };
            card.Add(part);
            int lost = 0, restored = 0;
            card.Lost = () => lost++;
            card.Restore = _ => restored++;
            card.Capture = () => "stop";
            card.Open("poi:a", "card");
            block.Open("poi:a/b:k", "block");
            Page("viewer").Open("poi:a/b:k/m:0", "viewer");
            _router.Back();
            Assert.AreEqual("poi:a/b:k", _router.Here);
            Assert.AreEqual((0, 0), (lost, restored), "the block's line: the card stays under it, on the path");
            Assert.AreEqual("poi:a", card.Address);
            part.Loaded = float.NaN;
            _router.Back();
            Assert.AreEqual((0, 1), (lost, restored), "its own line back: restored");
            Assert.AreEqual(40f, part.Loaded, "with the scroll it kept when the block opened over it");
        }

        [Test]
        public void BackInsideHere_AsksOnlyThePageShown()
        {
            var card = Page("card");
            var item = Page("media");
            int asked = 0;
            card.BackInside = () => { asked++; return true; };
            card.Open("poi:a", "card");
            item.BackInside = () => false;
            item.Open("poi:a/m:1", "item");
            Assert.IsFalse(PathPage.BackInsideHere(), "the item shown has no inner step");
            Assert.AreEqual(0, asked, "the card under it is not asked");
            item.BackInside = () => true;
            Assert.IsTrue(PathPage.BackInsideHere());
        }

        [Test]
        public void BackLastHere_AsksOnlyThePageShown_AndOnlyItsLastSteps()
        {
            var card = Page("card");
            int inside = 0, last = 0;
            card.BackInside = () => { inside++; return false; };
            card.BackLast = () => { last++; return true; };
            card.Open("poi:a", "card");
            Assert.IsTrue(PathPage.BackLastHere(), "the card shown takes its last steps");
            Assert.AreEqual((0, 1), (inside, last), "through its last hook only");
            var item = Page("media");
            item.Open("poi:a/m:1", "item");
            Assert.IsFalse(PathPage.BackLastHere(), "the item shown has none; the card under it is not asked");
            Assert.AreEqual(1, last);
        }

        [Test]
        public void Show_KeepsOneLine_ItsAddressFollowing()
        {
            var block = Page("full");
            block.Open("poi:a/b:k", "block");
            int count = _router.State.History.Count;
            block.Show("poi:a/b:j");
            Assert.AreEqual("poi:a/b:j", _router.Here);
            Assert.AreEqual(count, _router.State.History.Count, "a sibling turn is the same line");
            Assert.AreEqual("full", StateOf("poi:a/b:j").Owner);
        }

        [Test]
        public void Close_HidesAndHandsTheBaseBack_Quietly()
        {
            var block = Page("full");
            int hidden = 0;
            var heard = new List<bool>();
            block.Hide = () => hidden++;
            _router.PageReturned += (_, _) => heard.Add(PathPage.Replaying);
            block.Open("poi:a/b:k", "block", baseAddress: "poi:a");
            block.Close();
            Assert.AreEqual(1, hidden);
            Assert.AreEqual("poi:a", _router.Here);
            CollectionAssert.AreEqual(new[] { true }, heard, "the base comes back under the replay flag (its owner leaves it as it is)");
        }

        [Test]
        public void OffThePath_NothingVisitedOrKept()
        {
            var block = new PathPage("full", new VisualElement()) { Router = () => null };
            int count = _router.State.History.Count;
            block.Open("poi:a/b:k", "block");
            block.Keep();
            block.Show("poi:a/b:j");
            Assert.AreEqual(count, _router.State.History.Count);
            Assert.IsFalse(block.IsHere);
            int hidden = 0;
            block.Hide = () => hidden++;
            block.Back();
            Assert.AreEqual(1, hidden, "Back off the path closes the page");
        }
    }
}
