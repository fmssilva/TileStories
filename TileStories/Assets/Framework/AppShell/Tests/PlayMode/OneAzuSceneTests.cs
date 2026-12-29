// One Azu (U-DC18; DC-190/191/192) on the real LivingRoom scene, through real taps.
// The holder wears his face, other Avatar buttons the ✦; the bar's ✦ opens and closes the panel; a move is a jump with a short comet.
// One voice at a time (MD-508): the Guide's Mini wins over Média's sound while it talks; the sound reads Média's speed and captions keys.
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
using TileStories.DevTools;
using TileStories.Guide;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("AppShell")]
    public class OneAzuSceneTests : SearchSceneFixture
    {
        private const string Painting = "painting";
        private static MainScreenHost Main => MainScreenHost.Current;
        private static AppRouter Router => AppScreens.Router;
        private GuidePanelHost Panels => Main.GuidePanels;
        private PoiCardSheetView Sheet => Card.Sheet;
        private GuideTourHost _tour;
        private MediaService Media => MediaService.Of(Session);

        [UnityTearDown]
        public IEnumerator BackOnTheWall()
        {
            _tour?.Runner?.Stop();
            Card.Audio?.Stop();
            if (Media.IsOpen) Media.Close();
            Media.Hold(null);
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

        private static IEnumerator Tap(VisualElement e)
        {
            Assert.IsNotNull(e, "a live element");
            Assert.Greater(e.worldBound.height, 0f, e.name + ": on the screen");
            yield return CardTestInput.Tap(e.panel, e.worldBound.center);
            yield return Frames();
        }

        private IEnumerator Ready()
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            _tour = GuideTourHost.Of(Session);
            _tour.UseOutput(new ManualAudioOutput());
            _tour.Voice.Secrets = () => new MemorySecretStore();
        }

        private IEnumerator Open(string place, SheetStopRule.Stop stop)
        {
            yield return Ready();
            if (!Sheet.IsOpen || Card.ShownPoiId != place) SelectionEventBus.Select(place);
            yield return CardTestInput.UntilSettled(Sheet);
            Sheet.SetStop(stop);
            yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            yield return CardTestInput.UntilStill(Sheet);
            yield return CardTestInput.EffectsDone();
            yield return Frames(4);
            yield return UntilLanded();
            Assert.IsTrue(Sheet.IsOpen && Sheet.Stop == stop && Card.ShownPoiId == place, "precondition: " + place + "'s card at " + stop);
        }

        private IEnumerator ScrollPastThePanel()
        {
            Sheet.Stack.Scroll.scrollOffset = new Vector2(0f, Panels.OnCard.worldBound.yMax - Sheet.Stack.Scroll.contentViewport.worldBound.yMin + 400f);
            yield return Frames(6);
            yield return UntilLanded();
        }

        private static List<TsAvatarButton> Faces() =>
            Main.AvatarSlots.All.Where(e => AvatarSlots.Seen(e.Button) && !e.Button.Out).Select(e => e.Button).ToList();

        private static void OneFace(TsAvatarButton expected, string where)
        {
            var faces = Faces();
            Assert.LessOrEqual(faces.Count, 1, where + ": never two faces (" + string.Join(", ", faces.Select(f => f.name)) + ")");
            if (expected == null) Assert.AreEqual(0, faces.Count, where + ": no button wears him");
            else
            {
                Assert.AreSame(expected, faces.FirstOrDefault(), where + ": " + expected.name + " wears his face");
                Assert.AreEqual(DisplayStyle.Flex, expected.Face.resolvedStyle.display, where + ": the face drawn");
            }
            foreach (var e in Main.AvatarSlots.All.Where(e => AvatarSlots.Seen(e.Button) && e.Button != expected))
            {
                Assert.IsTrue(e.Button.Out, where + ": " + e.Button.name + " is the empty slot");
                Assert.AreEqual(DisplayStyle.None, e.Button.Face.resolvedStyle.display, where + ": " + e.Button.name + " shows no face");
                Assert.AreEqual(DisplayStyle.Flex, e.Button.Star.resolvedStyle.display, where + ": " + e.Button.name + " shows the ✦");
            }
        }

        [UnityTest]
        public IEnumerator TheMainBarsStar_OpensThePanelFromItself_AzuHopsHomeToTheHead_TheStarSelected_ATapClosesIt()
        {
            yield return Ready();
            yield return Frames(4);
            Assert.IsTrue(Main.BarShown && Main.Bar.HighlightShown, "precondition: the main bar and its ✦");
            Assert.AreEqual(MascotPlace.Home, Main.Presence.Place, "on the wall: Azu is home");
            OneFace(null, "the main screen");

            yield return Tap(Main.Bar.Hi);
            Assert.IsTrue(Router.IsOpen(GuideActions.Panel) && Main.PanelShown, "the ✦ opened the guide's panel");
            Assert.AreEqual(MascotPlace.Panel, Main.Presence.Place, "the panel holds him");
            Assert.IsTrue(Main.Presence.Jump.Playing, "he hops from home to the head");
            Assert.IsTrue(Main.Panel.Avatar.Out, "the head keeps the ✦ until he lands");
            Assert.AreEqual(Main.Bar.HighlightIndex, Main.Bar.ChosenIndex, "DC-192: the ✦ Selected while the panel is open");
            yield return UntilLanded();
            Assert.IsFalse(Main.Presence.Jump.Playing, "landed: nothing stays on the screen");
            OneFace(Main.Panel.Avatar, "the panel open");

            yield return Tap(Main.Bar.Hi);
            yield return CardTestInput.EffectsDone();
            Assert.IsFalse(Router.IsOpen(GuideActions.Panel), "a tap on the Selected ✦ closes it");
            Assert.AreEqual(-1, Main.Bar.ChosenIndex, "the ✦ no longer Selected");
            Assert.AreEqual(MascotPlace.Home, Main.Presence.Place, "back home");
        }

        [UnityTest]
        public IEnumerator OnTheCard_TheCardsPanelHoldsHim_ScrolledAwayTheFloatingGuide_OpenedThePanel_FloatShowsTheStar()
        {
            yield return Open(Painting, SheetStopRule.Stop.Half);
            Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
            yield return Frames(6);
            yield return UntilLanded();
            Assert.AreEqual(MascotPlace.Panel, Main.Presence.Place, "the card's panel head in view holds him");
            OneFace(Panels.OnCard.Avatar, "Half, the card's panel in view");

            yield return ScrollPastThePanel();
            Assert.IsTrue(Sheet.Guide.IsShown, "precondition: the floating Guide");
            Assert.AreEqual(MascotPlace.Float, Main.Presence.Place);
            OneFace(Sheet.Guide.Button, "Half, scrolled past the panel");

            yield return Tap(Sheet.Guide.Button);
            yield return CardTestInput.EffectsDone();
            yield return UntilLanded();
            Assert.IsNotNull(Panels.Floating, "precondition: the panel floating over the card");
            Assert.AreEqual(MascotPlace.Panel, Main.Presence.Place);
            OneFace(Panels.Floating.Avatar, "Half, the panel open over the card");
            Assert.IsTrue(Sheet.Guide.Button.Out, "the floating Guide: the ✦ (DC-190)");
        }

        [UnityTest]
        public IEnumerator AtFull_TheBarsGuideItem_HoldsHimOnlyWithNoPanelInView()
        {
            yield return Open(Painting, SheetStopRule.Stop.Full);
            var bar = Sheet.Slots.Bar;
            Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
            yield return Frames(6);
            yield return UntilLanded();
            Assert.IsTrue(Sheet.HeroPieceHeadInView, "precondition: the card's panel in view");
            OneFace(Panels.OnCard.Avatar, "Full, the card's panel in view");
            Assert.IsTrue(bar.Guide.Out, "LY2-01: the bar's Guide item shows the ✦");

            yield return ScrollPastThePanel();
            Assert.AreEqual(MascotPlace.Bar, Main.Presence.Place);
            OneFace(bar.Guide, "Full, scrolled past the panel");
        }

        [UnityTest]
        public IEnumerator TheMini_HoldsHimWithNoPanel_ThePanelOpenOverItTakesHim()
        {
            yield return Open(Painting, SheetStopRule.Stop.Half);
            Sheet.SetStop(SheetStopRule.Stop.Peek);
            yield return Frames(5);
            yield return CardTestInput.EffectsDone();
            yield return UntilLanded();
            var guide = Card.Mini.Mini.Q<TsAvatarButton>(CardMiniFace.GuideButtonName);
            Assert.IsNotNull(guide, "precondition: the Mini's Guide");
            Assert.AreEqual(MascotPlace.Mini, Main.Presence.Place);
            OneFace(guide, "the Mini");

            yield return Tap(guide);
            yield return CardTestInput.EffectsDone();
            yield return UntilLanded();
            Assert.AreEqual(MascotPlace.Panel, Main.Presence.Place, "the panel over the Mini takes him");
            OneFace(Main.Panel.Avatar, "the panel over the Mini");
            Assert.IsTrue(guide.Out, "LY2-01: the Mini shows the ✦");
        }

        [UnityTest]
        public IEnumerator TheSound_ReadsMediasSpeed_AndNoCaptionsOfTheCard_TheGuidesMiniWinsWhileItTalks_ThenTheSoundsComesBack()
        {
            yield return Ready();
            MediaSettings.Keys.Picked(MediaSettings.Speed, out string speedBefore);
            MediaSettings.Keys.Set(MediaSettings.Speed, 1.25f);
            try
            {
                Assert.AreEqual(ServicesSettings.SoundCaptions, MediaSettings.Captions, "Média's captions are the app's sound.captions key");
                foreach (var kind in BlockRegistry.Shared.All)
                    foreach (string field in new[] { "captions", "captions_start", "speeds" })
                        Assert.IsNull(kind.Field(field), kind.Key + " holds no " + field + " of its own: the card reads no captions or speed");

                ((IMediaPort)Media).Open(MediaSet.PlacePrefix + "lamp", "m_lamp_3", "poi:lamp");
                yield return CardTestInput.Settle(0.5f);
                var page = Object.FindFirstObjectByType<AppScreensHost>().PagesLayer.Q("md-item");
                Assert.IsNotNull(page, "precondition: the audio's item page");
                yield return Tap(page.Q("key-play"));
                Assert.AreEqual(MediaAudioState.Playing, Card.Audio.State, "precondition: the sound plays");
                Assert.AreEqual(1.25f, Card.Audio.Speed, 0.001f, "at the speed kept in media.speed");

                Router.ClosePath();
                SelectionEventBus.Clear();
                yield return CardTestInput.Settle(0.5f);
                var place = TourPlanRule.FirstToured(Session.Config.pois);
                yield return Open(place.id, SheetStopRule.Stop.Peek);
                var face = Card.Mini.Current as CardMiniFace;
                Assert.IsTrue(face != null && face.MediaShown, "precondition: the sound's Mini");

                _tour.StartTour(place);
                yield return Frames(5);
                Assert.AreEqual(MiniFace.Guide, Card.Mini.Current.Kind, "the Guide talks: his Mini, one voice on the screen");

                _tour.Runner.Stop();
                SelectionEventBus.Clear();
                yield return CardTestInput.Settle(0.5f);
                Assert.AreNotEqual(MediaAudioState.Idle, Card.Audio.State, "precondition: the sound was not stopped");
                face = Card.Mini.Current as CardMiniFace;
                Assert.IsTrue(face != null && face.MediaShown, "the Guide done: the sound's Mini comes back");
            }
            finally
            {
                MediaSettings.Keys.Set(MediaSettings.Speed, speedBefore);
            }
        }

        [UnityTest]
        public IEnumerator TheJump_ACometOfAtMost60Points_GoneAfterTheLanding_ReduceMotionFadesWithNoTrail()
        {
            yield return Ready();
            yield return Frames(4);
            float longest = 0f;
            bool flew = false;
            yield return Tap(Main.Bar.Hi);
            for (int i = 0; i < 120 && Main.Presence.Jump.Playing; i++)
            {
                flew |= Main.Presence.Jump.Flying;
                longest = Mathf.Max(longest, Main.Presence.Jump.Comet.Drawn);
                yield return null;
            }
            Assert.IsTrue(flew, "he flew");
            Assert.Greater(longest, 10f, "a comet behind him");
            Assert.LessOrEqual(longest, MascotPresence.TrailPt + 0.5f, "DC-191: at most 60 pt");
            Assert.AreEqual(0, Main.Presence.Jump.Comet.Path.Count, "nothing stays on the screen");
            Router.Close(GuideActions.Panel);
            yield return Frames(4);
            yield return UntilLanded();

            ThemeController.SetMotion(MotionLevel.Reduced, false);
            yield return Tap(Main.Bar.Hi);
            Assert.AreEqual(MascotJump.Fade, Main.Presence.Jump.Kind, "Reduce Motion: a fade");
            for (int i = 0; i < 60 && Main.Presence.Jump.Playing; i++)
            {
                Assert.AreEqual(0f, Main.Presence.Jump.Comet.Drawn, "no trail");
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator TheJump_AsksHelpersForItsTrail_PlayfulPuffsAtTakeOff_CalmDoesNot()
        {
            yield return Ready();
            Look("playful", "light");
            yield return Frames(4);
            var jump = Main.Presence.Jump;
            Assert.AreEqual(1, Helpers.Of(jump).Count(h => h.Kind == HelperKind.Trail && h.Part<TsComet>() == jump.Comet), "U-GUIDE-SCREEN-KIT: the trail is asked of Helpers");
            yield return Tap(Main.Bar.Hi);
            Assert.Greater(jump.Comet.Puffing, 0f, "Playful, motion followed: the comet's puff at take-off");
            yield return UntilLanded();
            Assert.AreEqual(0f, jump.Comet.Puffing, "nothing stays on the screen");
            Router.Close(GuideActions.Panel);
            yield return Frames(4);
            yield return UntilLanded();

            ThemeController.SetMotion(MotionLevel.Calm, false);
            yield return Tap(Main.Bar.Hi);
            Assert.AreEqual(MascotJump.Arc, jump.Kind, "Calm: still the arc");
            for (int i = 0; i < 120 && jump.Playing; i++)
            {
                Assert.AreEqual(0f, jump.Comet.Puffing, "Calm: the comet only");
                yield return null;
            }
        }


        [UnityTest, Explicit("U-GUIDE-SCREEN-KIT prints: the jump mid-flight, at the landing, landed")]
        public IEnumerator Prints_Jump([Values("premium", "playful")] string style, [Values("light", "dark")] string mode)
        {
            const string Round = "rounds/U-GUIDE-SCREEN-KIT";
            string look = Look(style, mode);
            yield return Ready();
            yield return Frames(6);
            var jump = Main.Presence.Jump;
            jump.Clock = () => Time.realtimeSinceStartup * 0.25f;
            yield return Tap(Main.Bar.Hi);
            for (int i = 0; i < 600 && jump.Flying && jump.Comet.Drawn < MascotPresence.TrailPt - 1f; i++) yield return null;
            yield return Print("jump_mid_" + look, 0f, Round);
            for (int i = 0; i < 600 && jump.Flying; i++) yield return null;
            yield return Print("jump_land_" + look, 0f, Round);
            for (int i = 0; i < 900 && jump.Playing; i++) yield return null;
            jump.Clock = () => Time.realtimeSinceStartup;
            yield return CardTestInput.EffectsDone();
            yield return Print("jump_landed_" + look, 0.2f, Round);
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

        private static IEnumerator Print(string name, float wait = 0.4f, string round = null)
        {
            if (wait > 0f) yield return new WaitForSecondsRealtime(wait);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor(round ?? "U-DC18", (round == null ? "udc18_" : "") + name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        [UnityTest, Explicit("the visual walk: prints only")]
        public IEnumerator Prints_OneAzu([Values("premium", "playful")] string style, [Values("light", "dark")] string mode)
        {
            string look = Look(style, mode);
            yield return Ready();
            yield return Frames(6);
            yield return Print("main0_" + look);
            Main.Presence.Jump.Clock = () => Time.realtimeSinceStartup * 0.25f;
            yield return Tap(Main.Bar.Hi);
            yield return Print("main1_" + look, 0.35f);
            yield return Print("main2_" + look, 0.6f);
            Main.Presence.Jump.Clock = () => Time.realtimeSinceStartup;
            yield return UntilLanded();
            yield return CardTestInput.EffectsDone();
            yield return Print("main3_" + look);
            Router.Close(GuideActions.Panel);
            yield return Frames(4);
            yield return UntilLanded();

            yield return Open(Painting, SheetStopRule.Stop.Half);
            Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
            yield return Frames(6);
            yield return Print("half_panel_" + look);
            yield return ScrollPastThePanel();
            yield return Print("half_float_" + look);
            yield return Tap(Sheet.Guide.Button);
            yield return CardTestInput.EffectsDone();
            yield return UntilLanded();
            yield return Print("half_open_" + look);
            Router.Close(GuideActions.Panel);
            yield return Frames(4);
            yield return CardTestInput.EffectsDone();

            Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
            yield return Frames(6);
            yield return UntilLanded();
            yield return Print("full_panel_" + look);
            yield return ScrollPastThePanel();
            yield return Print("full_bar_" + look);

            Sheet.SetStop(SheetStopRule.Stop.Peek);
            yield return Frames(6);
            yield return CardTestInput.EffectsDone();
            yield return UntilLanded();
            yield return Print("mini_" + look);
            var guide = Card.Mini.Mini.Q<TsAvatarButton>(CardMiniFace.GuideButtonName);
            if (guide != null && guide.worldBound.height > 0f)
            {
                yield return Tap(guide);
                yield return CardTestInput.EffectsDone();
                yield return UntilLanded();
                yield return Print("mini_open_" + look);
            }
        }
    }
}
