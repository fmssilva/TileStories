// The App tab's global elements in their clients, per look.
// For the U-AT3 sheets and the U-CL C2 pages on the kit top bar (TestEvidence/U-CL/c2p2_<run>).
// Explicit prints only; the sheets are the evidence.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.Data;
using TileStories.Guide;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("AppShell")]
    public class TopBarPrintsTests : SearchSceneFixture
    {
        private const string Place = "painting";
        private static AppScreensHost Screens => Object.FindFirstObjectByType<AppScreensHost>();
        private MediaService Media => MediaService.Of(Session);
        private PoiCardSheetView Sheet => Card.Sheet;
        private string _folder = "U-AT3a", _suffix = "";

        [UnityTearDown]
        public IEnumerator Restore()
        {
            if (Media.IsOpen) Media.Close();
            AppScreens.Router?.ClosePath();
            if (AppScreens.Router != null)
                foreach (var o in AppScreens.Router.State.Overlays.ToList()) AppScreens.Router.Close(o);
            CardHost.Of(Session)?.UseMedia(null);
            SelectionEventBus.Clear();
            Look("premium", "light");
            yield return null;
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

        private static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private IEnumerator Print(string id)
        {
            yield return new WaitForSecondsRealtime(0.4f);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { string png = TestEvidence.PathFor(_folder, id + _suffix + ".png"); File.WriteAllBytes(png, tex.EncodeToPNG()); SurfaceCensus.Evidence(png); }
            finally { Object.Destroy(tex); }
        }

        private IEnumerator OpenCard(SheetStopRule.Stop stop)
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            if (!Sheet.IsOpen || Card.ShownPoiId != Place) SelectionEventBus.Select(Place);
            yield return CardTestInput.UntilSettled(Sheet);
            Sheet.SetStop(stop);
            yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            yield return CardTestInput.EffectsDone();
            yield return Frames(8);
            Assert.IsTrue(Sheet.IsOpen && Card.ShownPoiId == Place, "precondition: the card is open");
        }

        private static List<MediaRecord> Records()
        {
            var procession = new MediaRecord
            {
                id = "m_procession", kind = MediaRecordKinds.Picture, file = "images/paco_hotspots.jpg", name = "The royal procession",
                when = new List<TimeTag> { new TimeTag { from = "1662", to = "1662" } },
                caption = new List<ScopeCell> { new ScopeCell("en", "The painter stood where the square opens today.") },
            };
            var tower = new MediaRecord { id = "m_tower", kind = MediaRecordKinds.Picture, file = "images/castle_photo_1.jpg", name = "The castle's tower" };
            return new List<MediaRecord> { procession, tower };
        }

        private IEnumerator Shots()
        {
            yield return OpenCard(SheetStopRule.Stop.Half);
            Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
            yield return new WaitForSecondsRealtime(0.8f);
            yield return Print("e0-card-half");
            yield return OpenCard(SheetStopRule.Stop.Full);
            Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
            yield return new WaitForSecondsRealtime(0.8f);
            yield return Print("e0-card-full-top");
            Sheet.Stack.Scroll.scrollOffset = new Vector2(0f, Sheet.Stack.HeaderView.HeroTitleBottom() + 120f);
            yield return Print("e0-card-full-scrolled");
            Debug.Log("[U-AT3a] card full scrolled: on hero " + Sheet.Root.ClassListContains(BlockStackView.BarsOnHeroClass) + " head " + Sheet.Flow.Root.worldBound);
            SelectionEventBus.Clear();
            yield return Frames(6);
            var records = Records();
            Media.UseRecords(records);
            Media.Open(new MediaSet(MediaSet.PlacePrefix + Place, records), "m_procession", new MediaOrigin("poi:" + Place));
            yield return Frames(8);
            yield return Print("e0-media-item");
            Media.Close();
            yield return Frames(4);
            yield return PathShots();
            AppScreens.Router.Open(GuideActions.Panel);
            yield return CardTestInput.EffectsDone();
            yield return Frames(6);
            yield return Print("e0-guide-panel");
        }

        private IEnumerator OpenFull(string poi)
        {
            SelectionEventBus.Select(poi);
            yield return CardTestInput.UntilSettled(Sheet);
            Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            yield return CardTestInput.EffectsDone();
        }

        private static void LogPath(string where, PathLineView line)
        {
            foreach (var part in new[] { line.BaseLabel, line.PlaceLabel })
                if (part.resolvedStyle.display == DisplayStyle.Flex)
                    Debug.Log("[U-AT3a] path " + where + " '" + part.text + "' ink #" + ColorUtility.ToHtmlStringRGB(part.resolvedStyle.color) + " rect " + part.worldBound);
        }

        private IEnumerator PathShots()
        {
            AppScreens.Router.ClosePath();
            yield return OpenFull(Place);
            string gallery = Sheet.Context.Poi.card.blocks.First(b => b.kind == BuiltInBlocks.TimelineKind).key;
            Sheet.OpenFullView(gallery);
            yield return CardTestInput.Settle(0.4f);
            yield return CardTestInput.EffectsDone();
            Sheet.Path.OpenOther("lamp");
            yield return OpenFull("lamp");
            Sheet.Stack.Scroll.scrollOffset = new Vector2(0f, Sheet.Stack.HeaderView.HeroTitleBottom() + 120f);
            yield return Frames(8);
            Assert.IsTrue(Sheet.Flow.PathShown, "precondition: the 3rd page shows the path");
            LogPath("card full", Sheet.Flow.Path);
            yield return Print("e0-path-card-full");
            Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
            yield return Frames(8);
            LogPath("card full top", Sheet.Flow.Path);
            yield return Print("e0-path-card-full-top");
            string lampGallery = Sheet.Context.Poi.card.blocks.First(b => b.kind == BuiltInBlocks.TimelineKind).key;
            Sheet.OpenFullView(lampGallery);
            yield return CardTestInput.Settle(0.4f);
            yield return CardTestInput.EffectsDone();
            LogPath("page", Sheet.Takeover.Bar.Path);
            yield return Print("e0-path-page");
            if (Sheet.Takeover.IsOpen) Sheet.Takeover.Close();
            AppScreens.Router.ClosePath();
            SelectionEventBus.Clear();
            yield return Frames(6);
        }

        private IEnumerator TapGroup(string key, string id)
        {
            var bar = Sheet.Slots.Bar;
            int index = bar.Entries.ToList().FindIndex(e => e.Item.Key == key);
            if (index < 0) yield break;
            bar.Tap(index);
            yield return CardTestInput.Settle(0.6f);
            yield return CardTestInput.EffectsDone();
            yield return Frames(8);
            yield return Print(id);
        }

        private IEnumerator GlobalShots()
        {
            yield return OpenCard(SheetStopRule.Stop.Full);
            Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
            yield return Frames(8);
            yield return Print("bar-card-top");
            yield return TapGroup(BuiltInFamilies.About, "bar-card-about");
            yield return TapGroup(BuiltInFamilies.Visit, "bar-card-visit");
            yield return TapGroup(BuiltInFamilies.Media, "bar-card-media");
            if (Sheet.Takeover.IsOpen) Sheet.Takeover.Close();
            SelectionEventBus.Clear();
            yield return Frames(12);
            yield return Print("bar-main");
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Globals_Phone([Values("premium_light", "premium_dark", "playful_light", "playful_dark")] string pair,
            [Values("before", "after")] string run)
        {
            var parts = pair.Split('_');
            string look = Look(parts[0], parts[1]);
            _folder = "U-AT3a2/" + run;
            _suffix = "_" + look;
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return null;
                yield return GlobalShots();
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Close_Phone([Values("premium_light", "premium_dark", "playful_light", "playful_dark")] string pair)
        {
            var parts = pair.Split('_');
            string look = Look(parts[0], parts[1]);
            _folder = "U-AT3a3";
            _suffix = "_" + look;
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return null;
                yield return GlobalShots();
                yield return PathShots();
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Glyphs_Phone([Values("premium_light", "premium_dark", "playful_light", "playful_dark")] string pair)
        {
            var parts = pair.Split('_');
            string look = Look(parts[0], parts[1]);
            _folder = "U-AT3a4";
            _suffix = "_" + look;
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return null;
                yield return GlobalShots();
                yield return PathShots();
                yield return VisitRowsShot();
            }
        }

        private IEnumerator VisitRowsShot()
        {
            yield return OpenCard(SheetStopRule.Stop.Full);
            var bar = Sheet.Slots.Bar;
            bar.Tap(bar.Entries.ToList().FindIndex(e => e.Item.Key == BuiltInFamilies.Visit));
            yield return CardTestInput.Settle(0.6f);
            yield return CardTestInput.EffectsDone();
            var rows = Sheet.Root.Q("card-practical");
            Assert.IsNotNull(rows, "precondition: the Visit section has its practical rows");
            var scroll = Sheet.Stack.Scroll;
            float y = scroll.contentContainer.WorldToLocal(rows.worldBound.position).y;
            scroll.scrollOffset = new Vector2(0f, Mathf.Max(0f, y - 0.25f * scroll.contentViewport.layout.height));
            yield return CardTestInput.UntilStill(Sheet);
            yield return Frames(8);
            yield return Print("card-visit-rows");
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_OneHead_Phone([Values("premium_light", "premium_dark", "playful_light", "playful_dark")] string pair,
            [Values("before", "after")] string run)
        {
            var parts = pair.Split('_');
            string look = Look(parts[0], parts[1]);
            _folder = "U-CL/k2_" + run;
            _suffix = "_" + look;
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return null;
                yield return Shots();
                yield return PathShots();
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_TopBar_Phone([Values("premium_light", "premium_dark", "playful_light", "playful_dark")] string pair,
            [Values("before", "after")] string run)
        {
            var parts = pair.Split('_');
            string look = Look(parts[0], parts[1]);
            _folder = "U-AT3a/" + run;
            _suffix = "_" + look;
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return null;
                yield return Shots();
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_K5Path([Values("premium_light", "premium_dark", "playful_light", "playful_dark")] string pair,
            [Values("before", "after")] string run)
        {
            var parts = pair.Split('_');
            string look = Look(parts[0], parts[1]);
            _folder = "U-CL/k5/" + run;
            _suffix = "_" + look;
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return null;
                yield return PathShots();
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_C2Pages_Phone([Values("premium_light", "premium_dark", "playful_light", "playful_dark")] string pair,
            [Values("before", "after")] string run)
        {
            var parts = pair.Split('_');
            string look = Look(parts[0], parts[1]);
            _folder = "U-CL/c2p2_" + run;
            _suffix = "_" + look;
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return null;
                yield return Shots();
                AppScreens.Router.Go(RouterRule.Explore, RouterRule.Closed, true);
                yield return Frames(8);
                yield return Print("e0-explore");
                AppScreens.Router.Go(RouterRule.Main, RouterRule.Closed, true);
                yield return Frames(4);
            }
        }
    }
}
