// The Media gallery printed on the wall, REAL LivingRoom (U-MD11).
// media.place Wall opens the card's gallery in its dock over the wall and its skeleton prints the tiles (one door call): the lead at once, more past the scroller's edge, a redraw keeps them;
// 3D never; Screen prints nothing; a printed piece's tap opens its item page pinning the same piece; ‹ leaves the item, then the wall state (pieces back); Reduce motion lands at once; md-13 / md-23 carried fixes. Prints (Explicit): 4 looks.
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
    public class MediaWorldGallerySceneTests : SearchSceneFixture
    {
        private const string Place = "painting", Owner = MediaGalleryPage.Block, Model = "m_w_model";
        private MediaService Media => MediaService.Of(Session);
        private WorldLayer Layer => WorldLayer.Of(Session);
        private PlaceWorldGroup Group => Layer.Place(Place);
        private static MediaGalleryMount Mount => MediaGalleryMount.Current;
        private static MediaGalleryPage Page => MediaGalleryMount.Current?.Page;
        private static TsItemPage Item => MediaPageMount.Current?.Page?.Item;
        private static AppScreensHost Screens => Object.FindFirstObjectByType<AppScreensHost>();

        private List<MediaRecord> _recordsBefore;
        private PlaceMediaSet _placeBefore;

        [UnityTearDown]
        public IEnumerator Restore()
        {
            ThemeController.SetMotion(MotionLevel.Follow, false);
            for (int i = 0; i < 4 && Media.IsOpen; i++) Media.Close();
            MediaSettings.PlaceChoice = PagePlaceRule.Default;
            if (_recordsBefore != null)
            {
                CardHost.Of(Session).UseMedia(_recordsBefore);
                Session.Config.pois.First(p => p != null && p.id == Place).media = _placeBefore;
                _recordsBefore = null;
            }
            AppScreens.Router?.ClosePath();
            MediaPagePrints.Leave(Session);
            yield return null;
        }

        private static MediaRecord Copy(MediaRecord r) => JsonUtility.FromJson<MediaRecord>(JsonUtility.ToJson(r));

        // The painting's own set, each picture with a world cell (the lead on its place, the rest floating), and a 3D that the world never takes
        private IEnumerator WithWorldCells()
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            var place = Session.Config.pois.First(p => p != null && p.id == Place);
            var real = Media.SetOf(MediaSet.PlacePrefix + Place).Items.ToList();
            _recordsBefore = Media.Records.ToList();
            _placeBefore = place.media;
            var records = _recordsBefore.Select(Copy).ToList();
            var ids = new List<string>();
            for (int i = 0; i < real.Count; i++)
            {
                var r = Copy(real[i]);
                if (string.IsNullOrEmpty(r.id)) r.id = "m_w_file_" + i;
                records.RemoveAll(x => x.id == r.id);
                records.Add(r);
                ids.Add(r.id);
            }
            int n = 0;
            foreach (var r in records.Where(r => ids.Contains(r.id) && r.kind == MediaRecordKinds.Picture))
                r.world = n++ < 2 ? new MediaWorld { verb = MediaWorldVerbs.Fit, w = WorldMediaRule.SpotPrefix + Place } : new MediaWorld { verb = MediaWorldVerbs.Float };
            records.Add(new MediaRecord { id = Model, kind = MediaRecordKinds.Model, file = "default:azulejo_arch", world = new MediaWorld { verb = MediaWorldVerbs.Float } });
            ids.Add(Model);
            CardHost.Of(Session).UseMedia(records);
            place.media = new PlaceMediaSet { items = ids };
            Assert.Greater(records.Count(r => ids.Contains(r.id) && WorldMediaRule.Takes(r)), 3, "precondition: four or more pictures the world takes");
        }

        private IEnumerator OpenGallery(PagePlace choice)
        {
            MediaSettings.PlaceChoice = choice;
            SelectionEventBus.Clear();
            yield return CardTestInput.UntilSettled(Card.Sheet);
            SelectionEventBus.Select(Place);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            Card.Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            var bar = Card.Sheet.Slots.Bar;
            int index = bar.Entries.ToList().FindIndex(e => e.Item.Families != null && e.Item.Families.Count > 0 && e.Item.Families[0] == BuiltInFamilies.Media);
            Assert.GreaterOrEqual(index, 0, "the painting's bar has Media");
            var button = bar.Drawing.Items[index + bar.Actions.Count].Button;
            for (int i = 0; i < 120 && button.worldBound.height <= 0f; i++) yield return null;
            yield return CardTestInput.Tap(button.panel, button.worldBound.center);
            yield return CardTestInput.Settle(0.6f);
            Assert.IsNotNull(Page, "the gallery page is mounted");
            Assert.AreSame(Layer, WorldStage.Current, "precondition: the wall's layer is the world stage");
        }

        private List<PrintSlot> Slots => Group.Printing.Where(x => x.Item?.Owner == Owner).ToList();
        private List<WorldPiece> Printed => Slots.Where(x => x.Printed && x.Piece != null && !x.Piece.Returning).Select(x => x.Piece).ToList();

        private static IEnumerator Until(System.Func<bool> done, float cap = 4f)
        {
            float t0 = Time.realtimeSinceStartup;
            while (!done() && Time.realtimeSinceStartup - t0 < cap) yield return null;
        }

        private static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private IEnumerator ScrollTo(float x)
        {
            Page.Strip.scrollOffset = new Vector2(x, 0f);
            yield return Frames(4);
        }

        private string Seen() => "high " + Page.Strip.horizontalScroller.highValue + " offset " + Page.Strip.scrollOffset + " layout " + Page.Layout + " view " + (ScreenFrame.RectOf(Page.Strip.contentViewport) is ScreenRect r ? r.L + "," + r.T + " " + r.W + "x" + r.H : "none")
            + " slots " + string.Join(" ", Slots.Select(x => x.Item.Id + (x.Printed ? "*" : "") + "[" + x.Item.Picture?.name + (x.Piece != null ? " piece " + x.Piece.Item.Picture?.name + (x.Piece.Returning ? " back" : "") + " seen " + x.Piece.SeenRect : "") + "]@" + x.Slot?.Invoke()));

        private IEnumerator Landed(WorldPiece p, float cap = 4f) => Until(() => p == null || !p.Flying && p.SeenRect.width > 0f, cap);

        [UnityTest]
        public IEnumerator TheWallChoice_PrintsTheLead_AStripScrollPrintsMore_ARedrawReusesThem_3DNever_ScrollBackReturns()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return WithWorldCells();
                yield return OpenGallery(PagePlace.World);
                Assert.AreEqual(PagePlace.World, Mount.Place, "media.place Wall: the gallery opens in its dock over the wall");
                Assert.IsTrue(Page.Skeleton.Printing, "the skeleton holds one print through the world door");
                yield return Until(() => Printed.Count >= 1);
                var slots = Slots;
                Assert.AreEqual(Page.Tiles.Count(t => WorldMediaRule.Takes(t.Record)), slots.Count, "one slot a tile the world takes (one call: every slot the gallery's)");
                Assert.IsFalse(slots.Any(x => x.Item.Id == Model), "3D is never printed (U-MD-3D-WORLD)");
                Assert.AreEqual(Page.Tiles.First(t => WorldMediaRule.Takes(t.Record)).Record.id, slots[0].Item.Id, "the lead slot is the gallery's first tile");
                Assert.IsTrue(slots[0].Held && slots[0].Printed, "the lead prints at once (Q1)");
                Assert.AreEqual(1, Printed.Count, "only the lead before any scroll: " + string.Join(", ", Printed.Select(p => p.Item.Id)));
                var lead = Printed[0];
                yield return ScrollTo(Page.Strip.horizontalScroller.highValue);
                yield return Until(() => Printed.Count >= 2);
                Assert.GreaterOrEqual(Printed.Count, 2, "a scroll prints the tiles past the strip's left edge: " + Seen());
                foreach (var p in Printed) yield return Landed(p);
                Assert.AreEqual(1, Printed.Count(p => p.Verb == WorldVerb.Snap), "two Fit records on one spot: the second floats, never stacked on the first: " + Seen());
                var before = Printed.ToList();

                Assert.IsTrue(Media.Filter(new GalleryFilter { Kind = MediaRecordKinds.Picture }, null, 2026), "precondition: a real filter change (pictures only)");
                yield return new WaitForSecondsRealtime(PlaceWorldGroup.RelistHoldS + 0.4f);
                var kept = Slots.Where(x => x.Piece != null && !x.Piece.Returning).Select(x => x.Piece).ToList();
                Assert.IsTrue(kept.Contains(lead), "a filter change keeps the lead: " + Seen());
                Assert.IsTrue(kept.All(p => before.Contains(p) || !before.Any(b => b != null && b.Item.Id == p.Item.Id)), "an item printed before keeps its own piece (no second flight): " + Seen());
                Assert.IsTrue(before.All(p => p == null || p.Returning || Slots.Any(x => x.Piece == p)), "a redraw reuses a printed piece in its new slot or flies it back, never orphans it: " + Seen());
                Assert.IsTrue(Slots.Where(x => x.Piece != null).GroupBy(x => x.Item.Id).All(g => g.Count() == 1), "one piece an item: a redraw never prints the same item twice");
                Assert.IsTrue(Group.Pieces.Where(p => p != null && p.Item.Owner == Owner && !p.Returning).All(p => Slots.Any(x => x.Piece == p)), "every gallery piece still has its slot");

                yield return ScrollTo(0f);
                yield return new WaitForSecondsRealtime(0.3f);
                Assert.IsTrue(before.Where(p => p != lead).All(p => p == null || p.Returning), "scrolled back, the printed tiles fly back");
                Assert.IsTrue(lead != null && !lead.Returning, "the lead stays while the gallery is on the wall");
            }
        }

        [UnityTest]
        public IEnumerator TheScreenChoice_PrintsNothing_TheDiscPrints_AndBackOnTheScreenReturnsAll()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return WithWorldCells();
                yield return OpenGallery(PagePlace.Screen);
                Assert.AreEqual(PagePlace.Screen, Mount.Place, "media.place Screen: on the screen");
                Assert.IsFalse(Page.Skeleton.Printing, "no print");
                yield return Frames(10);
                Assert.IsEmpty(Slots, "no slot");
                Assert.IsFalse(Group.Pieces.Any(p => p != null && p.Item.Owner == Owner), "no piece");

                yield return CardTestInput.Tap(Card.Sheet.Flow.Where.panel, Card.Sheet.Flow.Where.worldBound.center);
                yield return CardTestInput.Settle(0.6f);
                Assert.AreEqual(PagePlace.World, Mount.Place, "the card's disc: on the wall");
                Assert.AreEqual(PagePlace.World, MediaSettings.PlaceChoice, "the disc writes the visitor's choice");
                yield return Until(() => Printed.Count >= 1);
                Assert.AreEqual(1, Printed.Count, "the lead prints");
                var lead = Printed[0];

                AppScreens.Router.Back();
                yield return Frames(4);
                Assert.AreEqual(PagePlace.Screen, Mount.Place, "‹ leaves the wall state");
                Assert.IsTrue(lead == null || lead.Returning, "and the pieces fly back");
                Assert.IsEmpty(Slots, "the print stopped");
                Assert.AreEqual(PagePlace.World, MediaSettings.PlaceChoice, "‹ is a state, the choice is untouched");
            }
        }

        [UnityTest]
        public IEnumerator APrintedPiecesTap_OpensItsItemPage_OnTheSamePiece_BackLeavesTheItem_ThenTheWall()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return WithWorldCells();
                yield return OpenGallery(PagePlace.World);
                yield return Until(() => Printed.Count >= 1);
                var lead = Printed[0];
                yield return ScrollTo(Page.Strip.horizontalScroller.highValue);
                yield return Until(() => Printed.Count >= 3);
                foreach (var p in Printed) yield return Landed(p);
                yield return Frames(20);
                var others = Printed.Where(p => p != lead).ToList();
                Assert.IsNotEmpty(others, "precondition: other printed pieces");
                string id = lead.Item.Id;
                var px = ScreenFrame.Of(Camera.main).ToPx(lead.SeenRect.center);
                yield return WorldSceneStage.Touches(null, (81, UnityEngine.InputSystem.TouchPhase.Began, px), (81, UnityEngine.InputSystem.TouchPhase.Ended, px));
                yield return Until(() => Item != null && MediaPageMount.Current.View.IsOpen);
                yield return Frames(6);
                Assert.IsTrue(MediaPageMount.Current.View.IsOpen, "the tap on a printed piece opens its item page (Q2): px " + px + " seen " + lead.SeenRect + " opens " + (lead.Opens != null) + " bar " + lead.HoldsBar + " trace " + Layer.Gestures.Trace);
                Assert.AreEqual(id, Item.ItemId, "its own item");
                Assert.AreEqual(PagePlace.World, Item.Place, "in the world, by media.place");
                Assert.AreSame(lead, Layer.PieceOf(id), "the same piece, pinned in place: no second flight");
                Assert.AreEqual(1, Layer.Places.SelectMany(g => g.Pieces).Count(p => p != null && p.Item.Id == id && !p.Returning), "one piece of that item");
                Assert.AreEqual(Item.Path.Address, lead.PinnedBy, "pinned by the item page (WorldKeepRule: the open item first)");
                Assert.AreSame(lead, Layer.Alone, "the open item stands alone");
                Assert.IsTrue(others.All(p => p == null || p.Gone || p.Returning), "the other printed pieces step back while its page is open (md-13)");
                yield return Frames(30);
                Assert.IsFalse(Layer.Places.SelectMany(g => g.Pieces).Any(p => p != null && p != lead && !p.Gone && !p.Returning && p.Order > lead.Order && p.SeenRect.Overlaps(lead.SeenRect)),
                    "nothing drawn over the open piece");

                yield return CardTestInput.Tap(MediaPageMount.Current.View.Root.panel, MediaPageMount.Current.View.Root.Q("ts-topbar-back").worldBound.center);
                yield return Frames(8);
                Assert.IsFalse(MediaPageMount.Current.View.IsOpen, "‹ leaves the item page");
                Assert.IsTrue(lead != null && !lead.Returning && !lead.Pinned, "its piece stays printed, let go");
                Assert.IsNull(Layer.Alone, "no item stands alone");
                Assert.IsTrue(others.All(p => p == null || !p.Gone), "the others come back on ‹");
                Assert.AreEqual(PagePlace.World, Mount.Place, "the gallery is still on the wall");

                AppScreens.Router.Back();
                yield return Frames(4);
                Assert.AreEqual(PagePlace.Screen, Mount.Place, "‹ again leaves the wall state");
                Assert.IsTrue(lead == null || lead.Returning, "the pieces return");
            }
        }

        [UnityTest]
        public IEnumerator ReduceMotion_APrintedPieceStandsOnItsSpot_AtOnce()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                ThemeController.SetMotion(MotionLevel.Reduced, false);
                yield return WithWorldCells();
                yield return OpenGallery(PagePlace.World);
                yield return Until(() => Printed.Count >= 1);
                yield return null;
                var lead = Printed[0];
                Assert.IsFalse(lead.Flying, "Reduce motion: no flight, the piece is on its spot the frame after it prints");
            }
        }

        [UnityTest]
        public IEnumerator TheFullCapsule_OnANarrowPhone_DropsTheWordsFirst_ThenWholeKeys_NeverClips()
        {
            for (int i = 0; i < 120 && (Session.Config == null || Screens == null); i++) yield return null;
            MediaSettings.PlaceChoice = PagePlace.World;
            var picture = new MediaRecord { id = "m_w_snap", kind = MediaRecordKinds.Picture, file = "images/paco_hotspots.jpg", name = "The procession",
                world = new MediaWorld { verb = MediaWorldVerbs.Fit, w = WorldMediaRule.SpotPrefix + Place } };
            var records = new List<MediaRecord> { picture };
            Media.UseRecords(records);
            var seen = new List<string>();
            bool labelsFirst = false;
            using (new CardTestInput.FixedGameViewSize(390, 844))
                foreach (int w in new[] { 390, 320, 260, 200, 160 })
                {
                    Media.Open(new MediaSet(MediaSet.PlacePrefix + Place, records), picture.id, new MediaOrigin("poi:" + Place));
                    yield return Frames(8);
                    var root = Item.Commands;
                    root.style.maxWidth = w - 16;
                    yield return Frames(2);
                    Item.ToggleFull();
                    yield return Frames(16);
                    bool words = MediaPageMount.Current.View.Root.ClassListContains(TsItemPage.NoLabelsClass);
                    var keys = Item.Commands.Query<TsIconButton>().ToList();
                    bool dropped = keys.Any(k => k.ClassListContains(TsCommandRows.DroppedClass));
                    var box = Item.Commands.worldBound;
                    var clipped = keys.Where(k => k.resolvedStyle.display == DisplayStyle.Flex && k.worldBound.width > 0f && (k.worldBound.xMin < box.xMin - 1f || k.worldBound.xMax > box.xMax + 1f)).Select(k => k.name).ToList();
                    seen.Add(w + " (capsule " + box.width.ToString("0") + " full " + Item.IsFull + "): words dropped " + words + ", keys dropped " + dropped + ", clipped " + string.Join(",", clipped));
                    Assert.IsEmpty(clipped, "never a clipped key: " + string.Join(" | ", seen));
                    Assert.IsTrue(!dropped || words, "whole keys drop only after the words: " + string.Join(" | ", seen));
                    if (w == 390) Assert.IsFalse(words || dropped, "a 390 pt phone keeps its words (md-23): " + string.Join(" | ", seen));
                    labelsFirst |= words && !dropped;
                    root.style.maxWidth = StyleKeyword.Null;
                    Media.Close();
                    yield return Frames(6);
                }
            Assert.IsTrue(labelsFirst, "a width where the words went and every key stayed: " + string.Join(" | ", seen));
        }

        [UnityTest, Explicit("prints: 4 looks (TestEvidence/rounds/U-MD11/prints)")]
        public IEnumerator Prints_4Looks()
        {
            AppLaunchHost.UseWallPhoto(true);
            using (new CardTestInput.FixedGameViewSize(390, 844))
                foreach (string pair in MediaPagePrints.Pairs)
                {
                    MediaPagePrints.Leave(Session);
                    MediaPagePrints.Look(pair);
                    yield return Frames(3);
                    yield return MediaPagePrints.Wall(Session, "normal");
                    yield return OpenGallery(PagePlace.World);
                    yield return Until(() => Printed.Count >= 1);
                    yield return new WaitForSecondsRealtime(2.5f);
                    yield return Print("1_lead_" + pair);
                    yield return ScrollTo(Page.Strip.horizontalScroller.highValue);
                    yield return new WaitForSecondsRealtime(3f);
                    yield return Print("2_scrolled_" + pair);
                    var piece = Printed.FirstOrDefault();
                    piece?.Opens?.Invoke(piece);
                    yield return new WaitForSecondsRealtime(2f);
                    yield return Print("3_item_" + pair);
                    Item.ToggleFull();
                    yield return new WaitForSecondsRealtime(1f);
                    yield return Print("5_full_" + pair);
                    for (int i = 0; i < 4 && Media.IsOpen; i++) Media.Close();
                    yield return Frames(30);
                    var set = Media.SetOf(MediaSet.PlacePrefix + Place);
                    Media.Open(set, "m_painting_8", new MediaOrigin("poi:" + Place));
                    yield return new WaitForSecondsRealtime(3f);
                    yield return Print("4_video_" + pair);
                    for (int i = 0; i < 4 && Media.IsOpen; i++) Media.Close();
                    AppScreens.Router?.ClosePath();
                    yield return Frames(30);
                }
            AppLaunchHost.UseWallPhoto(false);
        }

        private static IEnumerator Print(string id)
        {
            yield return Frames(4);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { System.IO.File.WriteAllBytes(TestEvidence.PathFor("rounds/U-MD11/prints", id + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        [UnityTest]
        public IEnumerator TheWorldVideo_CarriesItsTimeBarAndCaption_TheFullCapsuleNamesItsKeys()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                for (int i = 0; i < 120 && (Session.Config == null || Screens == null); i++) yield return null;
                MediaSettings.PlaceChoice = PagePlace.World;
                var video = new MediaRecord
                {
                    id = "m_w_video", kind = MediaRecordKinds.Video, file = "video/lisbon_square_castle_55s.mp4", name = "The square on film",
                    picture = new List<string> { "video/lisbon_square_castle_poster.jpg" }, world = new MediaWorld { verb = MediaWorldVerbs.Float },
                };
                var picture = new MediaRecord { id = "m_w_snap", kind = MediaRecordKinds.Picture, file = "images/paco_hotspots.jpg", name = "The procession",
                    world = new MediaWorld { verb = MediaWorldVerbs.Fit, w = WorldMediaRule.SpotPrefix + Place } };
                var records = new List<MediaRecord> { video, picture };
                Media.UseRecords(records);
                Media.Open(new MediaSet(MediaSet.PlacePrefix + Place, records), video.id, new MediaOrigin("poi:" + Place));
                yield return Frames(8);
                Assert.AreEqual(PagePlace.World, Item.Place, "the video in the world");
                var piece = Layer.PieceOf(video.id);
                yield return Landed(piece);
                yield return Frames(6);
                var over = piece.View.Over;
                Assert.IsNotNull(over.Q<TsProgress>("time-bar"), "the time bar rides the piece (md-13)");
                Assert.IsNotNull(over.Q(className: TsStage.CaptionClass), "and the caption slot");
                Assert.AreEqual(DisplayStyle.Flex, over.resolvedStyle.display, "the Over box stands on the piece");
                Assert.Less(Mathf.Abs(over.worldBound.yMax - piece.SeenRect.yMax), 2f, "on the piece's seen rect: " + over.worldBound + " / " + piece.SeenRect);

                Item.ToggleFull();
                yield return Frames(10);
                Assert.IsNotNull(Item.Over.Q<TsProgress>("time-bar"), "full: the time bar back on the page");
                Assert.AreEqual(TsCommandRows.One, Item.Commands.Form, "precondition: the Full capsule");
                Item.ToggleFull();
                yield return Frames(6);
                Media.Close();
                yield return Frames(4);

                Media.Open(new MediaSet(MediaSet.PlacePrefix + Place, records), picture.id, new MediaOrigin("poi:" + Place));
                yield return Frames(8);
                Item.ToggleFull();
                yield return Frames(14);
                var keys = Item.Commands.Query<TsIconButton>().Where(b => b.resolvedStyle.display == DisplayStyle.Flex && b.Label != "").ToList();
                Assert.IsNotEmpty(keys, "precondition: named keys in the Full capsule");
                bool dropped = MediaPageMount.Current.View.Root.ClassListContains(TsItemPage.NoLabelsClass);
                Assert.IsFalse(dropped, "on a 390 pt phone the words fit (md-23)");
                Assert.IsTrue(keys.All(k => k.LabelShown == k.Label), "each key shows its own words: " + string.Join(", ", keys.Select(k => k.name + "='" + k.LabelShown + "'")));
            }
        }
    }
}
