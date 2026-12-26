// ‹ on the Media item page: real taps, REAL LivingRoom (U-ITEM-BACK).
// The first tap right after the page opens goes back (screen, world live, world on the wall photo); a slow frame between the press and the
// release keeps a tap a tap; a real 0.5 s hold still opens the path list; after the back the path is one shorter, the card under shows.
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("AppShell")]
    [Category("Media")]
    public class ItemBackTapSceneTests : SearchSceneFixture
    {
        private const string Place = "painting", Item = "m_back";
        private const int Repeats = 20;
        private static AppRouter Router => AppScreens.Router;
        private static PageView View => MediaPageMount.Current?.View;
        private PoiCardSheetView Sheet => Card.Sheet;
        private MediaService Media => MediaService.Of(Session);
        private WallArSessionHost Ar => WallArSessionHost.Of(Session);

        [UnityTearDown]
        public IEnumerator Restore()
        {
            View?.List?.Close();
            if (Media.IsOpen) Media.Close();
            Router?.ClosePath();
            SelectionEventBus.Clear();
            MediaSettings.PlaceChoice = PagePlace.Screen;
            if (AppLaunchHost.OwnPhoto) AppLaunchHost.UseWallPhoto(false);
            MediaPagePrints.Leave(Session);
            yield return CardTestInput.Settle(0.3f);
        }

        private static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private IEnumerator Ready()
        {
            for (int i = 0; i < 120 && (Session.Config == null || Router == null); i++) yield return null;
            Assert.IsNotNull(Router, "precondition: the app's router runs in the scene");
        }

        private IEnumerator UseWall(bool photo)
        {
            AppLaunchHost.UseWallPhoto(photo);
            if (!photo) WorldStatesDemo.Look(Session, WorldLayer.Of(Session).Place(Place), Place, DemoView.Front);
            yield return Frames(3);
            Assert.AreEqual(photo, Ar.Flat, "precondition: " + (photo ? "the wall photo" : "live"));
        }

        private IEnumerator OpenCard()
        {
            SelectionEventBus.Clear();
            yield return CardTestInput.UntilSettled(Sheet);
            SelectionEventBus.Select(Place);
            yield return CardTestInput.UntilSettled(Sheet);
            Sheet.SetStop(SheetStopRule.Stop.Half);
            yield return CardTestInput.UntilSettled(Sheet);
            Assert.AreEqual(CardPath.AddressOf(Place), Router.Here, "precondition: the card is the path's page");
        }

        private MediaSet Set()
        {
            var records = new List<MediaRecord>
            {
                new() { id = Item, kind = MediaRecordKinds.Picture, file = "images/paco_hotspots.jpg", name = "The royal procession",
                    world = new MediaWorld { verb = MediaWorldVerbs.Fit, w = WorldMediaRule.SpotPrefix + Place } },
            };
            Media.UseRecords(records);
            return new MediaSet(MediaSet.PlacePrefix + Place, records);
        }

        // From the card, the item page opens; returns as soon as its ‹ is laid out and pickable (no wait for the piece to land)
        private IEnumerator OpenItem(PagePlace place)
        {
            MediaSettings.PlaceChoice = place;
            Assert.IsTrue(Card.OpenMedia(Set(), Item, null), "the card opens the item");
            for (int i = 0; i < 120 && !BackShown(); i++) yield return null;
            Assert.IsTrue(Media.IsOpen && BackShown(), "precondition: the item page and its ‹ are shown");
        }

        private static bool BackShown()
        {
            var back = View?.Bar?.Back;
            return View != null && View.IsOpen && back?.panel != null && back.worldBound.width > 1f
                && back.panel.Pick(back.worldBound.center) is { } hit && (hit == back || back.Contains(hit));
        }

        private static string Picked(Vector2 at)
        {
            var parts = new List<string>();
            for (var e = View.Bar.Back.panel.Pick(at); e != null && parts.Count < 4; e = e.parent) parts.Add(e.name.Length > 0 ? e.name : e.GetType().Name);
            return string.Join(" < ", parts);
        }

        private string Outcome(int pathBefore, string under) =>
            !Media.IsOpen && Router.Here == under && Router.List().Count == pathBefore ? "back"
            : View?.List != null && View.List.IsOpen ? "list" : Media.IsOpen ? "stayed" : "other(" + Router.Here + ")";

        [UnityTest]
        public IEnumerator TheFirstTapOnBack_RightAfterTheItemPageOpens_GoesBack_OnScreenLiveAndPhoto()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return Ready();
                var outcomes = new Dictionary<string, int>();
                var misses = new List<string>();
                foreach (var (name, place, photo) in new[] { ("screen", PagePlace.Screen, false), ("live", PagePlace.World, false), ("photo", PagePlace.World, true) })
                {
                    yield return UseWall(photo);
                    yield return OpenCard();
                    string under = Router.Here;
                    int pathBefore = Router.List().Count;
                    for (int i = 0; i < Repeats; i++)
                    {
                        yield return OpenItem(place);
                        Assert.AreEqual(pathBefore + 1, Router.List().Count, name + " #" + i + ": the item page is one more line");
                        var at = View.Bar.Back.worldBound.center;
                        string hit = Picked(at);
                        yield return CardTestInput.Tap(View.Bar.Back.panel, at);
                        for (int f = 0; f < 90 && Media.IsOpen; f++) yield return null;
                        string outcome = Outcome(pathBefore, under);
                        string key = name + ":" + outcome;
                        outcomes[key] = outcomes.TryGetValue(key, out int n) ? n + 1 : 1;
                        if (outcome != "back")
                        {
                            misses.Add(name + " #" + i + " " + outcome + " (hit " + hit + ")");
                            View?.List?.Close();
                            if (Media.IsOpen) Media.Close();
                            yield return Frames(10);
                            if (Router.Here != under) yield return OpenCard();
                        }
                        yield return Frames(2);
                    }
                    Router.ClosePath();
                    yield return CardTestInput.Settle(0.3f);
                }
                string summary = string.Join(", ", outcomes.OrderBy(o => o.Key).Select(o => o.Key + " " + o.Value));
                Debug.Log("[U-ITEM-BACK] first ‹ tap: " + summary + (misses.Count > 0 ? " | misses: " + string.Join("; ", misses) : ""));
                Assert.AreEqual(3 * Repeats, outcomes.Where(o => o.Key.EndsWith(":back")).Sum(o => o.Value), "every first ‹ tap goes back: " + summary + " | " + string.Join("; ", misses));
            }
        }

        [UnityTest]
        public IEnumerator ASlowFrameBetweenPressAndRelease_IsStillATap_ARealHoldOpensTheList()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return Ready();
                yield return UseWall(false);
                yield return OpenCard();
                string under = Router.Here;
                int pathBefore = Router.List().Count;

                // The release is already in the input queue when the slow frame ends: the app sees press, a 0.6 s frame, release
                yield return OpenItem(PagePlace.Screen);
                var back = View.Bar.Back;
                var at = back.worldBound.center;
                CardTestInput.MouseDown(back.panel, at);
                System.Threading.Thread.Sleep(600);
                yield return null;
                string seen = "down at " + at + ", ‹ now at " + back.worldBound.center + ", up hits " + Picked(at);
                CardTestInput.MouseUp(back.panel, at);
                for (int f = 0; f < 90 && Media.IsOpen; f++) yield return null;
                Assert.AreEqual("back", Outcome(pathBefore, under), "a slow frame keeps a tap a tap: ‹ goes back, no path list (" + seen + ")");

                // A real hold: 0.5 s of frames with the finger down
                yield return OpenItem(PagePlace.Screen);
                back = View.Bar.Back;
                string here = Router.Here;
                int path = Router.List().Count;
                yield return CardTestInput.Hold(back.panel, back.worldBound.center, LongPress.Seconds, () => View.List != null && View.List.IsOpen);
                yield return Frames(4);
                Assert.IsTrue(View.List != null && View.List.IsOpen, "‹ held 0.5 s opens the path list");
                Assert.IsTrue(Media.IsOpen, "the hold did not go back");
                Assert.AreEqual(here, Router.Here, "still the item page");
                Assert.AreEqual(path, Router.List().Count, "the path as it was");
            }
        }

        [UnityTest]
        public IEnumerator AfterTheBack_ThePathIsOneShorter_AndTheCardUnderShows()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return Ready();
                yield return UseWall(false);
                yield return OpenCard();
                string under = Router.Here;
                int pathBefore = Router.List().Count;
                yield return OpenItem(PagePlace.Screen);
                string item = Router.Here;
                Assert.AreNotEqual(under, item, "precondition: the item page is the path's page");
                Assert.AreEqual(pathBefore + 1, Router.List().Count, "the item page is one more line");
                yield return CardTestInput.Tap(View.Bar.Back.panel, View.Bar.Back.worldBound.center);
                for (int f = 0; f < 90 && Media.IsOpen; f++) yield return null;
                yield return CardTestInput.Settle(0.3f);
                Assert.AreEqual("back", Outcome(pathBefore, under), "the first ‹ tap goes back");
                Assert.AreEqual(under, Router.Here, "the card is the path's page again");
                var rows = Router.List();
                Assert.AreEqual(pathBefore, rows.Count, "the path is one line shorter");
                Assert.AreEqual(under, rows.FirstOrDefault(r => r.Here)?.Address, "the list's Current page is the card");
                Assert.IsFalse(rows.Any(r => r.Address == item), "the item's line is gone");
                Assert.IsTrue(Sheet.IsOpen, "the card under shows");
            }
        }
    }
}
