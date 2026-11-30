using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // On tap (src/world/on-tap.js, src/world/world.js worldHit and its click): test11w [tap]'s kernels (a click on a point opens its
    // look; a click on the empty wall closes it; a Story click is the card's), test12b [ontap] (8 buttons wrap at the media)
    public class WallOnTapRuleTests
    {
        private static List<WallPoint> Outline(WallShape s) => WallShapeRule.Outline(s, 1).Points;

        // The Paco (a region and a point), its tile part as a smaller region of another place, and the Forte as a point
        private static List<TapCandidate> Candidates() => new List<TapCandidate>
        {
            new TapCandidate { Id = "paco_da_ribeira", Presence = TapPresence.Both, OnScreen = true, ScreenX = 200, ScreenY = 300, Regions = { Outline(PanoramaFixture.PacoOutline()) } },
            new TapCandidate { Id = "a_tile", Presence = TapPresence.Region, Regions = { Outline(PanoramaFixture.PacoTile()) } },
            new TapCandidate { Id = "forte_de_sao_joao", Presence = TapPresence.Point, OnScreen = true, ScreenX = 230, ScreenY = 300 },
        };

        [Test]
        public void Hit_APointWithinHalfTheTouchTarget_TheNearest_ElseTheSmallestRegion()
        {
            var c = Candidates();
            Assert.AreEqual("forte_de_sao_joao", OnTapRule.Hit(c, 220, 300, 1700, 0, 48), "10 px from the Forte, 20 from the Paco");
            Assert.AreEqual("paco_da_ribeira", OnTapRule.Hit(c, 205, 300, 1700, 0, 48));
            Assert.AreEqual("a_tile", OnTapRule.Hit(c, 300, 500, 1805, 78, 48), "no point near: the smallest region holding the tap");
            Assert.AreEqual("paco_da_ribeira", OnTapRule.Hit(c, 300, 500, 1750, 50, 48), "the palace's outline");
            Assert.IsNull(OnTapRule.Hit(c, 300, 500, 1600, 50, 48), "the empty wall");
            Assert.IsNull(OnTapRule.Hit(c, 255, 300, 1600, 50, 48), "25 px is past half of 48");
            c[2].OnScreen = false;
            Assert.AreEqual("paco_da_ribeira", OnTapRule.Hit(c, 220, 300, 1700, 0, 48), "a point off the screen is not hit");
            c[0].Presence = TapPresence.Region;
            Assert.IsNull(OnTapRule.Hit(c, 200, 300, 1600, 50, 48), "a region-only place has no point to tap");
            c[0].Presence = TapPresence.Point;
            Assert.IsNull(OnTapRule.Hit(c, 300, 500, 1750, 50, 48), "a point-only place has no region to tap");
        }

        [Test]
        public void Outcome_AFeatureFirst_NothingDuringATour_ThePlacesLook_ElseTheLookCloses()
        {
            Assert.AreEqual(WallTapKind.Handled, OnTapRule.Outcome("paco_da_ribeira", true, true, false).Kind, "a route's stop answers even during a tour");
            Assert.AreEqual(WallTapKind.Nothing, OnTapRule.Outcome("paco_da_ribeira", false, true, false).Kind);
            var open = OnTapRule.Outcome("paco_da_ribeira", false, false, false);
            Assert.AreEqual((WallTapKind.Open, "paco_da_ribeira"), (open.Kind, open.Place));
            Assert.AreEqual(WallTapKind.Close, OnTapRule.Outcome(null, false, false, true).Kind, "a click on the empty wall closes On tap");
            Assert.AreEqual(WallTapKind.Nothing, OnTapRule.Outcome(null, false, false, false).Kind);
        }

        private static OnTapPlace Palace() => new OnTapPlace { Id = "paco_da_ribeira", Card = true, HasThenNow = true, HasGallery = true, HasModel = true, HasPano = true };

        [Test]
        public void Buttons_EightInTheAppsOrder_TheRowWrapsAtTheMedia()
        {
            var b = OnTapRule.Buttons(Palace(), new OnTapSettings());
            Assert.AreEqual("card,tour,ask,save,then_now,gallery,model_screen,pano", string.Join(",", b.Select(x => x.Action)), "test12b [ontap]: 8 buttons");
            Assert.AreEqual(4, OnTapRule.BreakAt(b), "Story, Tour, Ask and Save on top, the four media below");
            var one = OnTapRule.Buttons(new OnTapPlace { Card = true, HasGallery = true }, new OnTapSettings());
            Assert.AreEqual(5, one.Count, "a place with one medium: 5");
            var s = new OnTapSettings { gallery = "off", order = new List<string> { "save", "pano", "card", "tour", "ask", "then_now", "gallery", "model_screen" } };
            Assert.AreEqual("save,pano,card,tour,ask,then_now,model_screen", string.Join(",", OnTapRule.Buttons(Palace(), s).Select(x => x.Action)), "the app's order; Gallery off");
            Assert.AreEqual(1, OnTapRule.BreakAt(OnTapRule.Buttons(Palace(), s)), "the break at the first medium after a base button");
            Assert.AreEqual(-1, OnTapRule.BreakAt(OnTapRule.Base.ToList()), "no media, no break");
            var mediaFirst = new OnTapSettings { order = new List<string> { "pano", "gallery", "card", "tour", "ask", "save", "then_now", "model_screen" } };
            Assert.AreEqual(6, OnTapRule.BreakAt(OnTapRule.Buttons(Palace(), mediaFirst)), "media before the base buttons never break the row");
        }

        [Test]
        public void AComingSoonPlace_OffersNoButtons_ItsTagOpensTheComingSoonState()
        {
            var soon = new OnTapPlace { Id = "torre_de_belem", Card = true, Soon = true, HasGallery = true };
            Assert.IsEmpty(OnTapRule.Buttons(soon, null));
            Assert.IsEmpty(OnTapRule.Media(soon, null));
            Assert.AreEqual("soon", OnTapRule.TagAction(soon));
            Assert.AreEqual("card", OnTapRule.TagAction(Palace()), "a Story tap is the card's");
            Assert.IsEmpty(OnTapRule.Buttons(new OnTapPlace { Id = "x" }, null), "no card, no buttons");
            Assert.AreEqual("", OnTapRule.TagAction(new OnTapPlace()));
        }

        [Test]
        public void TheLook_ThePlacesOwn_ElseItsLevels_ElseTheAppsDefault_AndItsParts()
        {
            Assert.AreEqual("tap_floating", OnTapRule.LookId("tap_floating", "tap_minimal", "tap_immersive"));
            Assert.AreEqual("tap_minimal", OnTapRule.LookId("", "tap_minimal", "tap_immersive"), "the Arched gate: its level's Minimal");
            Assert.AreEqual("tap_immersive", OnTapRule.LookId(null, null, "tap_immersive"));
            var immersive = OnTapRule.TagOf("tag_comp_4");
            Assert.AreEqual(("immersive", true, true, true), (immersive.Kind, immersive.Category, immersive.Summary, immersive.Buttons));
            Assert.IsTrue(OnTapRule.ButtonsInTag(immersive, null), "an Immersive card holds its buttons");
            Assert.IsFalse(OnTapRule.ButtonsInTag(OnTapRule.TagOf("tag_comp_2"), OnTapRule.ActsOf("act_comp_2")), "a chip with a capsule");
            Assert.IsTrue(OnTapRule.ButtonsInTag(OnTapRule.TagOf("tag_comp_2"), OnTapRule.ActsOf("act_comp_3")), "Links in the tag");
            Assert.AreEqual(TapPlacement.Docked, OnTapRule.PlacementOf(true, false), "picked in the search, off the screen");
            Assert.AreEqual(TapPlacement.Anchored, OnTapRule.PlacementOf(true, true));
            Assert.AreEqual(TapPlacement.Anchored, OnTapRule.PlacementOf(false, false));
        }
    }
}
