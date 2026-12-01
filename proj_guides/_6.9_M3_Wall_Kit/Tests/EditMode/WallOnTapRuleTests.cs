using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // On tap (src/world/on-tap.js, src/world/world.js worldHit and its click): test11w [tap]'s kernels (a click on a point opens its
    // look; a click on the empty wall closes it; a Story click is the card's), test15j [row] (one row over the one registry, the media
    // slot, a 6th button warns, a new action plays) and [world]'s rules (placement, the Line per style, its entrance)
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

        // The Paco with all four media, an arch with none, one with only a gallery; On tap's own media slot in the Lab's registry
        private static OnTapPlace Palace() => new OnTapPlace { Id = "paco_da_ribeira", Card = true, Facts = { "then_now", "gallery", "model", "pano" } };
        private static OnTapPlace Arch() => new OnTapPlace { Id = "arco_da_rua_augusta", Card = true };
        private static OnTapPlace OneMedium() => new OnTapPlace { Id = "se", Card = true, Facts = { "gallery", "walkable" } };

        private static ActionRegistry Registry(OnTapSettings s, List<string> ran = null) =>
            LabActionsFixture.Registry(ran, r => OnTapRule.MediaSlot(() => s, r, c => true));

        private static string Keys(OnTapRow row) => string.Join(",", row.Buttons.Select(b => b.Action));

        [Test]
        public void TheRow_StoryGuideSaveMedia_FromTheOneRegistry_WhatThePlaceOffers()
        {
            var s = new OnTapSettings();
            var reg = Registry(s);
            var palace = OnTapRule.Buttons(Palace(), s, reg);
            Assert.AreEqual("card,guide,save,media", Keys(palace), "test15j [row]: Story · Guide · Save · Media in one line");
            Assert.AreEqual(("lines", "tap_story"), (palace.Buttons[0].Icon, palace.Buttons[0].Word));
            Assert.IsTrue(palace.Buttons[2].Stays, "Save keeps On tap open");
            Assert.IsEmpty(palace.Problems);
            Assert.AreEqual("card,guide,save", Keys(OnTapRule.Buttons(Arch(), s, reg)), "no medium: no media slot");
        }

        [Test]
        public void TheMediaSlot_OneMediumItsOwnButton_SeveralMediaWithItsChooser()
        {
            var s = new OnTapSettings();
            var reg = Registry(s);
            var media = OnTapRule.Buttons(Palace(), s, reg).Buttons[3];
            Assert.AreEqual(("media", true, true), (media.Action, media.Slot, media.Stays));
            Assert.AreEqual("then_now,gallery,model_screen,pano", string.Join(",", media.Media.Select(m => m.Action)), "the chooser: Then & now · Gallery · 3D · 360");
            var one = OnTapRule.Buttons(OneMedium(), s, reg).Buttons[3];
            Assert.AreEqual(("gallery", "gallery", "tap_gallery", true, false), (one.Action, one.Icon, one.Word, one.Slot, one.Stays), "one medium's own button");
            Assert.IsNull(one.Media);
            s.media.RemoveAt(1);
            Assert.AreEqual("card,guide,save", Keys(OnTapRule.Buttons(OneMedium(), s, reg)), "the author took Gallery off the Media list: no slot");
            s.media.Insert(0, new ItemRef("media"));
            Assert.AreEqual(3, OnTapRule.Media(Palace(), s, reg).Count, "the slot is never one of its own media");
        }

        [Test]
        public void ASixthButton_TheFirstFiveShown_TheSixthReturnedAndWarned_NeverSilent()
        {
            var s = new OnTapSettings();
            s.buttons.Add(new ItemRef("ask", "chat", "tap_guide"));
            s.buttons.Add(new ItemRef("take", "route", "tap_take"));
            var reg = Registry(s);
            var row = OnTapRule.Buttons(OneMedium(), s, reg);
            Assert.AreEqual("card,guide,save,gallery,ask", Keys(row), "test15j [row]: a 6th button warns, the phone shows 5");
            Assert.AreEqual("take", string.Join(",", row.Hidden.Select(b => b.Action)));
            Assert.AreEqual(ItemProblemKind.OverCap, row.Problems.Single().Kind);
            var editor = OnTapRule.Problems(s, reg);
            Assert.AreEqual("On tap › Buttons: 6 buttons: the phone shows the first 5. Remove one, or move the one to hide last.", editor.Single().Line);
        }

        [Test]
        public void ANewActionFromTheRegistry_PlaysFromTheRow_AnUnknownOneIsLeftOutAndNamed()
        {
            var s = new OnTapSettings();
            var reg = Registry(s);
            s.buttons.Insert(2, new ItemRef("ask", "chat", "tap_guide"));
            Assert.AreEqual("card,guide,ask,save,media", Keys(OnTapRule.Buttons(Palace(), s, reg)), "test15j [row]: + Add, its Action Ask the guide");
            s.buttons.Add(new ItemRef("selfie"));
            var row = OnTapRule.Buttons(Palace(), s, reg);
            Assert.AreEqual(5, row.Buttons.Count);
            Assert.AreEqual("On tap › Buttons, button 6: \"selfie\" is not an action of the app (no feature registers it): left out", row.Problems[0].Line);
        }

        [Test]
        public void FromTheSearch_StorySaveTakeMeThere_WhatThePlaceOffers()
        {
            var s = new OnTapSettings();
            var reg = Registry(s);
            Assert.AreEqual("card,save,take", Keys(OnTapRule.Found(OneMedium(), s, reg)));
            Assert.AreEqual("card,save", Keys(OnTapRule.Found(Palace(), s, reg)), "not walkable: no Take me there");
        }

        [Test]
        public void AComingSoonPlace_OffersNoButtons_ItsTagOpensTheComingSoonState()
        {
            var s = new OnTapSettings();
            var reg = Registry(s);
            var soon = new OnTapPlace { Id = "torre_de_belem", Card = true, Soon = true, Facts = { "gallery", "walkable" } };
            Assert.IsEmpty(OnTapRule.Buttons(soon, s, reg).Buttons);
            Assert.IsEmpty(OnTapRule.Media(soon, s, reg));
            Assert.IsEmpty(OnTapRule.Found(soon, s, reg).Buttons);
            Assert.AreEqual("soon", OnTapRule.TagAction(soon));
            Assert.AreEqual("card", OnTapRule.TagAction(Palace()), "a Story tap is the card's");
            Assert.IsEmpty(OnTapRule.Buttons(new OnTapPlace { Id = "x" }, s, reg).Buttons, "no card, no buttons");
            Assert.AreEqual("", OnTapRule.TagAction(new OnTapPlace()));
        }

        [Test]
        public void TheFloat_OnTheWallByDefault_FacingThePhoneWhenAskedOrLifted()
        {
            Assert.AreEqual(TapFloatPlacement.Wall, OnTapRule.FloatPlacementOf(new OnTapSettings().placement, false));
            Assert.AreEqual(TapFloatPlacement.Phone, OnTapRule.FloatPlacementOf("phone", false));
            Assert.AreEqual(TapFloatPlacement.Phone, OnTapRule.FloatPlacementOf("wall", true), "Floating panels always face the phone");
            Assert.AreEqual(60f, new OnTapSettings().line_cm);
        }

        [Test]
        public void TheLine_ADesignCell_PremiumStraight_PlayfulSpring_ACellWins()
        {
            var s = new OnTapSettings();
            Assert.AreEqual(TapLine.Straight, OnTapRule.LineOf(s, "premium", "light"), "test15j [world]: the Line's cell per style");
            Assert.AreEqual(TapLine.Spring, OnTapRule.LineOf(s, "playful", "dark"));
            s.line.Add(new ScopeCell("style:playful|mode:dark", "none"));
            Assert.AreEqual(TapLine.None, OnTapRule.LineOf(s, "playful", "dark"), "Line None by the author");
            Assert.AreEqual(TapLine.Spring, OnTapRule.LineOf(s, "playful", "light"));
        }

        [Test]
        public void TheLinesEntrance_DrawOrSettle_CalmStill_ReducedAFade_StillAtOnce()
        {
            Assert.AreEqual(TapLineEntrance.Draw, OnTapRule.LineEntrance(TapLine.Straight, EffectForm.Full));
            Assert.AreEqual(TapLineEntrance.Settle, OnTapRule.LineEntrance(TapLine.Spring, EffectForm.Full));
            Assert.AreEqual(TapLineEntrance.Shown, OnTapRule.LineEntrance(TapLine.Spring, EffectForm.Calm), "Calm: the line still");
            Assert.AreEqual(TapLineEntrance.Fade, OnTapRule.LineEntrance(TapLine.Straight, EffectForm.Reduced));
            Assert.AreEqual(TapLineEntrance.Shown, OnTapRule.LineEntrance(TapLine.Straight, EffectForm.Still));
            Assert.AreEqual(TapLineEntrance.None, OnTapRule.LineEntrance(TapLine.None, EffectForm.Full));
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
