// Azu on the card (U-DC20; DC-157, DC-172, DC-193..195, LY2-06) on the real LivingRoom scene: the guide shows a detail of the story's
// picture; Playful, Azu walks out of his button and sits on the picture's edge (or stands at the screen edge without a sit_on pose);
// a real long press picks him up (the card does not scroll), a drop by his button sends him home, elsewhere he stays; a drag without
// the long press scrolls the card; Premium: he stays and the button's face looks toward the thing. The prints test is the round's visual
// walk (TestEvidence/U-DC20/udc20_<what>_<look>.png).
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
using TileStories.DevTools;
using TileStories.Guide;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("AppShell")]
    public class AzuOnCardSceneTests : SearchSceneFixture
    {
        private const string Painting = "painting", Story = "block_19";
        private const string Says = "Here: the palace in the old drawing, its tower by the river.";
        private static MainScreenHost Main => MainScreenHost.Current;
        private static AppRouter Router => AppScreens.Router;
        private static AzuOnCardView Azu => Main.AzuOnCard;
        private PoiCardSheetView Sheet => Card.Sheet;
        private GuideTourHost _tour;

        [UnityTearDown]
        public IEnumerator BackOnTheWall()
        {
            _tour?.Shows?.Stop();
            _tour?.Voice?.Stop();
            _tour?.Threads.Clear();
            if (Session?.Config?.guide != null)
            {
                Session.Config.guide.focus = new FocusSettings();
                Session.Config.guide.mascot = new MascotSettings();
            }
            CardHost.Of(Session)?.UseMedia(null);
            Card?.ShowMark.Clear();
            ThemeController.SetMotion(MotionLevel.Follow, false);
            if (Router != null)
            {
                foreach (var o in Router.State.Overlays.ToList()) Router.Close(o);
                if (Router.View != RouterRule.Main) Router.Go(RouterRule.Main, RouterRule.Closed, true);
            }
            SelectionEventBus.Clear();
            Look("premium", "light");
            yield return Frames(3);
            yield return CardTestInput.EffectsDone();
            yield return UntilLanded();
        }

        private static IEnumerator Frames(int n = 3)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private static IEnumerator UntilLanded()
        {
            for (int i = 0; i < 120 && Main != null && Main.Presence.Jump.Playing; i++) yield return null;
        }

        private static IEnumerator Until(System.Func<bool> what, string why, float cap = 6f)
        {
            float t0 = Time.realtimeSinceStartup;
            while (!what() && Time.realtimeSinceStartup - t0 < cap) yield return null;
            Assert.IsTrue(what(), why);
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

        // The mascot has a sit_on pose (its idle still stands in: the data's picture pick, DC-198) or none (the explorer today)
        private void SitOn(bool has)
        {
            Session.Config.guide.mascot = new MascotSettings();
            if (!has) return;
            Session.Config.guide.mascot.catalog.Add(new MascotPoses
            {
                id = MascotProfile.Default.Id,
                poses = new List<MascotPoseSource> { new MascotPoseSource { pose = MascotContract.SitOn, picture = MascotContract.Idle } },
            });
        }

        // The painting's card at Full from its top; the story's picture gets a named detail, the tower
        private IEnumerator Open()
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            _tour = GuideTourHost.Of(Session);
            _tour.UseOutput(new ManualAudioOutput());
            _tour.Voice.Secrets = () => new MemorySecretStore();
            Session.Config.guide.focus = new FocusSettings { hand = false };
            if (!Sheet.IsOpen || Card.ShownPoiId != Painting) SelectionEventBus.Select(Painting);
            yield return CardTestInput.UntilSettled(Sheet);
            Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
            yield return CardTestInput.UntilStill(Sheet);
            yield return CardTestInput.EffectsDone();
            yield return Frames(4);
            Assert.IsTrue(Sheet.IsOpen && Card.ShownPoiId == Painting, "precondition: the painting's card");
        }

        private string TowerPath()
        {
            var block = Session.Config.pois.Single(p => p.id == Painting).card.blocks.Single(b => b.key == Story);
            string file = BlockMediaRule.Images(block)[0];
            CardHost.Of(Session).UseMedia(new List<MediaRecord>
            {
                new MediaRecord
                {
                    id = "m_painting_story", file = file,
                    regions = new List<MediaRegion> { new MediaRegion { id = "tower", rect = new[] { 0.19f, 0.33f, 0.13f, 0.40f },
                        name = new List<ScopeCell> { new ScopeCell("en", "the tower") } } },
                },
            });
            return "poi:" + Painting + "/b:" + Story + "/m:0/d:tower";
        }

        // The guide shows the tower; the corners stand on it
        private IEnumerator ShowTheTower()
        {
            string target = TowerPath();
            Assert.IsTrue(AppActions.Current.Run(GuideActions.Show, new ActionContext
            {
                Host = "main", From = "the guide", Place = Painting,
                Args = new Dictionary<string, string> { [GuideActions.TargetArg] = target, [GuideActions.SaysArg] = Says },
            }), "the show runs");
            yield return Until(() => !_tour.Shows.Playing && Card.ShowMark.Frame != null, "the corners on the tower (" + string.Join(" | ", _tour.Shows.Log) + ")", 8f);
            yield return CardTestInput.UntilStill(Sheet);
            yield return Frames(4);
        }

        private IEnumerator OutAndLanded()
        {
            yield return Until(() => Azu.Out, "Azu walks out");
            yield return UntilLanded();
            for (float t0 = Time.realtimeSinceStartup; !Azu.Seen && Time.realtimeSinceStartup - t0 < 6f;) yield return null;
            Assert.IsTrue(Azu.Seen, "landed on the card (" + Azu.Spot.Kind + " " + Azu.Box + ", " + Main.Presence.Place + ", flying " + Main.Presence.Jump.Flying + ")");
            yield return Frames(2);
        }

        private Rect CornersRect()
        {
            var f = Card.ShowMark.Frame;
            var t = f.Target.Value;
            return Rect.MinMaxRect(f.LocalToWorld(t.position).x, f.LocalToWorld(t.position).y, f.LocalToWorld(t.max).x, f.LocalToWorld(t.max).y);
        }

        [UnityTest]
        public IEnumerator Playful_AShow_AzuWalksOutAndSitsOnThePicturesEdge_NeverOverTheCorners_TheButtonsShowTheStar()
        {
            Look("playful", "light");
            yield return Open();
            SitOn(true);
            yield return ShowTheTower();
            yield return OutAndLanded();
            Assert.AreEqual(MascotPlace.Out, Main.Presence.Place, "MascotPresence: out on the card");
            Assert.AreEqual(AzuSpotKind.Sit, Azu.Spot.Kind, "sitting on the picture's edge");
            var picture = Card.ShowMark.On.worldBound;
            float feet = Azu.Box.yMin + AzuPlacement.FeetAt * Azu.Box.height;
            Assert.AreEqual(picture.yMin + AzuPlacement.LegsPt, feet, 1f, "only the legs over the picture");
            Assert.IsFalse(AzuPlacement.Body(Azu.Box).Overlaps(CornersRect()), "never over the corners");
            Assert.IsTrue(Main.AvatarSlots.All.Where(e => AvatarSlots.Seen(e.Button)).All(e => e.Button.Out), "every button shows the ✦ (DC-190)");
            Assert.AreEqual(MascotContract.SitOn, Azu.Figure.Played.Pose, "sit_on played");
            Assert.AreEqual(MascotProfile.StillClass(MascotProfile.Default, MascotContract.Idle), Azu.Figure.Played.Picture, "by the still the data names");

            // - the show ends: he jumps home
            Card.ShowMark.Clear();
            yield return Until(() => !Azu.Out, "the show ended: he goes home");
            yield return UntilLanded();
            Assert.AreNotEqual(MascotPlace.Out, Main.Presence.Place);
            Assert.IsFalse(Azu.Seen, "nothing left on the card");
        }

        [UnityTest]
        public IEnumerator Playful_NoSitOnPose_HeStandsAtTheScreenEdgeOnTheThingsSide_Pointing()
        {
            Look("playful", "light");
            yield return Open();
            SitOn(false);
            yield return ShowTheTower();
            yield return OutAndLanded();
            Assert.AreEqual(AzuSpotKind.Stand, Azu.Spot.Kind, "DC-195: no sit_on: standing");
            var screen = Azu.panel.visualTree.worldBound;
            bool right = CornersRect().center.x >= screen.center.x;
            Assert.IsTrue(right ? Azu.Box.xMax > screen.xMax : Azu.Box.xMin < screen.xMin, "a share of him past the screen edge on the thing's side");
            Assert.AreEqual(MascotContract.Point, Azu.Figure.Played.Asked, "pointing");
            Assert.IsFalse(AzuPlacement.Body(Azu.Box).Overlaps(CornersRect()), "never over the corners");
        }

        [UnityTest]
        public IEnumerator LongPress_PicksHimUp_TheCardDoesNotScroll_DropNear_Home_DropFar_HeStays_ADragWithoutIt_Scrolls()
        {
            Look("playful", "light");
            yield return Open();
            SitOn(true);
            yield return ShowTheTower();
            yield return OutAndLanded();
            var panel = Azu.panel;
            var scroll = Sheet.Stack.Scroll;

            // - a drag on him without the long press: the card scrolls, he is not picked up
            float y0 = scroll.scrollOffset.y;
            yield return CardTestInput.TouchDrag(panel, Azu.Box.center, new Vector2(0f, -60f), 8);
            yield return Frames(3);
            Assert.IsFalse(Azu.Carried, "no long press: not picked up");
            Assert.Greater(scroll.scrollOffset.y, y0 + 20f, "the drag scrolled the card");
            yield return CardTestInput.UntilStill(Sheet);
            // - back to the top: the picture (and he on it) under the card's top row again
            scroll.scrollOffset = new Vector2(scroll.scrollOffset.x, y0);
            yield return CardTestInput.UntilStill(Sheet);
            yield return Frames(3);
            Assert.IsTrue(Azu.Seen, "precondition: still on the card, in view");

            // - a long press (0.35 s): lifted; a drag then carries him, the card does not move
            var at = Azu.Box.center;
            CardTestInput.TouchDown(panel, at);
            yield return new WaitForSecondsRealtime(0.25f);
            Assert.IsFalse(Azu.Carried, "0.25 s: not yet");
            yield return new WaitForSecondsRealtime(0.2f);
            yield return Frames(2);
            Assert.IsTrue(Azu.Carried, "0.35 s: picked up");
            Assert.AreEqual(AzuOnCardView.CarriedScale, Azu.Figure.resolvedStyle.scale.value.x, 0.001f, "lifted 1.08x");
            float held = scroll.scrollOffset.y;
            var far = new Vector2(Azu.panel.visualTree.worldBound.center.x, Azu.Box.center.y + 120f);
            for (int i = 1; i <= 8; i++) { CardTestInput.TouchMove(panel, Vector2.Lerp(at, far, i / 8f)); yield return null; }
            Assert.AreEqual(held, scroll.scrollOffset.y, 0.5f, "carried: the card does not scroll");
            Assert.IsFalse(Azu.InZone, "far from his button");
            CardTestInput.TouchUp(panel, far);
            yield return Frames(3);
            Assert.IsFalse(Azu.Carried);
            Assert.IsTrue(Azu.Dropped && Azu.Out && Azu.Seen, "dropped elsewhere: he stays");

            // - picked up again and dropped by his button: home
            at = Azu.Box.center;
            var home = Azu.ZoneCentre;
            CardTestInput.TouchDown(panel, at);
            yield return new WaitForSecondsRealtime(0.45f);
            yield return Frames(2);
            Assert.IsTrue(Azu.Carried, "picked up");
            for (int i = 1; i <= 8; i++) { CardTestInput.TouchMove(panel, Vector2.Lerp(at, home, i / 8f)); yield return null; }
            Assert.IsTrue(Azu.InZone, "inside the 2 cm zone: the ring lit");
            CardTestInput.TouchUp(panel, home);
            yield return Frames(2);
            Assert.IsFalse(Azu.Out, "dropped by his button: he goes home");
            yield return UntilLanded();
            Assert.AreNotEqual(MascotPlace.Out, Main.Presence.Place);
            Assert.IsNotNull(Main.Presence.Holder, "a button wears his face again");
        }

        [UnityTest]
        public IEnumerator FirstTimeOut_TheHandShowsDragMeHomeOnce()
        {
            Look("playful", "light");
            yield return Open();
            SitOn(true);
            Assert.IsFalse(DeviceStateStore.Current.TryGet(AzuOnCardView.HintKey, out _), "precondition: a fresh visitor");
            yield return ShowTheTower();
            yield return OutAndLanded();
            Assert.IsTrue(Azu.Hinting, "the first time out: the hand shows the gesture");
            var hand = TsDemoHand.On(Azu);
            yield return Until(() => hand.PathLabel.text == AppWords.Get(AzuOnCardView.HintWord) && hand.PathLabel.resolvedStyle.opacity > 0.5f, "«Drag me home»");
            Assert.AreEqual(DisplayStyle.None, hand.Veil.resolvedStyle.display, "no veil: the screen stays clear");
            yield return Until(() => !Azu.Hinting, "the hint ends by itself", 4f);
            Assert.IsTrue(DeviceStateStore.Current.TryGet(AzuOnCardView.HintKey, out var v) && v == "1", "kept in the visitor's device state");

            Card.ShowMark.Clear();
            yield return Until(() => !Azu.Out, "home");
            yield return UntilLanded();
            yield return ShowTheTower();
            yield return OutAndLanded();
            Assert.IsFalse(Azu.Hinting, "never again");
        }

        [UnityTest]
        public IEnumerator Premium_AndReduceMotion_HeStays_TheButtonLooksTowardTheThing()
        {
            Look("premium", "light");
            yield return Open();
            SitOn(true);
            yield return ShowTheTower();
            yield return Frames(6);
            yield return UntilLanded();
            Assert.IsFalse(Azu.Out, "Premium: no walk on the card (DC-157)");
            Assert.AreNotEqual(MascotPlace.Out, Main.Presence.Place);
            var looking = Azu.Looking;
            Assert.IsNotNull(looking, "the button holding him looks");
            Assert.AreSame(Main.Presence.Holder, looking);
            Assert.IsTrue(looking.Face.ClassListContains(MascotProfile.StillClass(MascotProfile.Default, MascotContract.Look)), "the look pose");
            Assert.AreEqual(AzuPlacement.LooksLeft(looking.worldBound, CornersRect().center), looking.Mirror, "turned toward the thing");
            Assert.IsTrue(Azu.LookShare.HasValue, "the comet's stop side for the Live light");
            Card.ShowMark.Clear();
            yield return Frames(3);
            Assert.IsNull(Azu.Looking, "the show ended: the face is itself again");
            Assert.IsFalse(looking.Mirror);

            // - Reduce Motion in Playful: the same (no walk)
            Look("playful", "light");
            ThemeController.SetMotion(MotionLevel.Reduced, false);
            yield return ShowTheTower();
            yield return Frames(6);
            Assert.IsFalse(Azu.Out, "Reduce Motion: he stays");
            Assert.IsNotNull(Azu.Looking, "and looks");
        }

        // ---- the visual walk (prints only; behaviour is the tests above) ----

        private static IEnumerator Print(string name, float wait = 0.4f)
        {
            if (wait > 0f) yield return new WaitForSecondsRealtime(wait);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor("U-DC20", "udc20_" + name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        // The picture and its corners in view, Azu landed (the hint skipped: it shows once, printed apart)
        private IEnumerator Shown(bool sitOn)
        {
            DeviceStateStore.Current.Set(AzuOnCardView.HintKey, "1");
            yield return Open();
            SitOn(sitOn);
            yield return ShowTheTower();
            yield return Frames(6);
            yield return UntilLanded();
            if (Azu.Walks)
            {
                for (float t0 = Time.realtimeSinceStartup; !(Azu.Out && Azu.Seen) && Time.realtimeSinceStartup - t0 < 6f;) yield return null;
                Assert.IsTrue(Azu.Out && Azu.Seen, "landed (" + Azu.Spot.Kind + ", out " + Azu.Out + ", " + Main.Presence.Place + ", flying " + Main.Presence.Jump.Flying + ")");
            }
            yield return CardTestInput.EffectsDone();
        }

        private IEnumerator Clear()
        {
            Card.ShowMark.Clear();
            yield return Frames(4);
            yield return UntilLanded();
        }

        [UnityTest, Explicit("the visual walk: prints only")]
        public IEnumerator Prints_AzuOnTheCard([Values("premium", "playful")] string style, [Values("light", "dark")] string mode)
        {
            string look = Look(style, mode);
            // - 1: sitting (sit_on) / Premium: the button looks
            yield return Shown(true);
            yield return Print((style == "playful" ? "sit_" : "look_") + look);
            yield return Clear();
            if (style != "playful") yield break;
            // - 2: no sit_on: standing at the screen edge
            yield return Shown(false);
            yield return Print("stand_" + look);
            yield return Clear();
            if (mode != "light") yield break;
            // - 3: the drag strip: long press, carried far, in the zone, dropped home
            yield return Shown(true);
            var panel = Azu.panel;
            var at = Azu.Box.center;
            CardTestInput.TouchDown(panel, at);
            yield return new WaitForSecondsRealtime(0.45f);
            yield return Print("drag1_lifted_" + look, 0f);
            var mid = new Vector2(panel.visualTree.worldBound.center.x, (at.y + Azu.ZoneCentre.y) * 0.5f);
            for (int i = 1; i <= 6; i++) { CardTestInput.TouchMove(panel, Vector2.Lerp(at, mid, i / 6f)); yield return null; }
            yield return Print("drag2_zone_" + look, 0.1f);
            var near = Azu.ZoneCentre + new Vector2(10f, -30f);
            for (int i = 1; i <= 6; i++) { CardTestInput.TouchMove(panel, Vector2.Lerp(mid, near, i / 6f)); yield return null; }
            yield return Print("drag3_inside_" + look, 0.1f);
            CardTestInput.TouchUp(panel, near);
            Main.Presence.Jump.Clock = () => Time.realtimeSinceStartup * 0.25f;
            yield return Print("drag4_home_" + look, 0.3f);
            Main.Presence.Jump.Clock = () => Time.realtimeSinceStartup;
            yield return UntilLanded();
            yield return Clear();
            // - 4: the hint, once
            DeviceStateStore.Current.Remove(AzuOnCardView.HintKey);
            yield return Open();
            SitOn(true);
            yield return ShowTheTower();
            yield return OutAndLanded();
            yield return Print("hint_" + look, 1.4f);
            yield return Clear();
        }

        [UnityTest, Explicit("the visual walk: the formats, sitting")]
        public IEnumerator Prints_Formats([Values("phone_portrait", "phone_landscape", "tablet_portrait", "tablet_landscape")] string format)
        {
            var size = format switch { "phone_landscape" => (844, 390), "tablet_portrait" => (800, 1280), "tablet_landscape" => (1280, 800), _ => (390, 844) };
            using var frame = new CardTestInput.FixedGameViewSize(size.Item1, size.Item2);
            yield return Frames(6);
            string look = Look("playful", "light");
            yield return Shown(true);
            yield return Print("format_" + format + "_" + look);
            yield return Clear();
        }
    }
}
