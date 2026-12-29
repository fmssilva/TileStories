// The chosen place guided at Half, and the Show frame
// DC-80, DC-87, DC-88 and DC-214 (the Show frame on a wall target), on the real LivingRoom scene.
using System.Collections;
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
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("AppShell")]
    public class ChosenPlaceGuideSceneTests : SearchSceneFixture
    {
        private const string Place = "painting", Lamp = "lamp";

        [UnityTearDown]
        public IEnumerator Leave()
        {
            WorldLayer.Of(Session)?.Chosen.Clear();
            Card?.Sheet?.PathList?.Close();
            if (Card?.Sheet?.Takeover != null && Card.Sheet.Takeover.IsOpen) Card.Sheet.Takeover.Close();
            AppScreens.Router?.ClosePath();
            if (AppScreens.Router != null)
                foreach (var o in AppScreens.Router.State.Overlays.ToList()) AppScreens.Router.Close(o);
            OnTap.Close(false);
            SelectionEventBus.Clear();
            if (Session != null) WallArSessionHost.Of(Session).ShowFlat(false);
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            yield return Frames();
        }

        private static IEnumerator Frames(int n = 3)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private static IEnumerator Print(string name, string domain = "U-DC11")
        {
            yield return new WaitForSecondsRealtime(0.4f);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture(2);
            try { File.WriteAllBytes(TestEvidence.PathFor(domain, name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        private IEnumerator FlatWall()
        {
            AppScreensSettings screens = null;
            var read = Session.Documents.Read(AppShellRegistrations.Screens, r => screens = r);
            while (read.MoveNext()) yield return read.Current;
            WallArSessionHost.Of(Session).ShowFlat(true, AppLaunchHost.Picture(Session, screens));
            yield return null;
        }

        private IEnumerator Put(MarkerView m, float vx, float vy)
        {
            for (int i = 0; i < 3; i++)
            {
                var at = m.transform.position;
                float d = Vector3.Dot(at - Cam.transform.position, Cam.transform.forward);
                Cam.transform.position += at - Cam.ViewportToWorldPoint(new Vector3(vx, vy, d));
                yield return Frames(2);
            }
            yield return Frames(3);
        }

        private ChosenPlaceGuide Guide => WorldLayer.Of(Session).Chosen;

        [UnityTest]
        public IEnumerator AtHalf_TheChosenPlaceIsAlwaysGuided_CornersInView_EdgeOff_BottomUnderTheCard()
        {
            yield return FlatWall();
            UnityEngine.Object.FindFirstObjectByType<TileStories.Wall.FlatWallView>()?.ZoomTo(2f);
            yield return Frames(4);
            var marker = Marker(Place);
            yield return Put(marker, 0.5f, 0.3f);
            Assert.IsTrue(OnTapHost.Tap(Session, Place), "On tap opened");
            yield return new WaitForSecondsRealtime(0.8f);
            yield return FingerOn(OnTap.Panel.Document, OnTap.View.Button(CardActions.Card));
            yield return Frames(8);
            Assert.AreEqual(CardFlowRule.Place.Half, Card.FlowPlace, "On tap > About -> Half");
            float cardTop = Card.Sheet.Root.worldBound.yMin;

            foreach (var (style, mode) in new[] { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") })
            {
                ThemeController.SetTheme(style);
                ThemeController.SetMode(mode);
                yield return Frames(2);
                string look = "_" + style + "_" + mode;

                yield return Put(marker, 0.5f, 0.72f);
                Assert.AreEqual(Place, Guide.Guiding, "the chosen place is the world container's client at Half");
                Assert.IsTrue(Guide.InView, "in view " + look + ": stage " + Guide.Guide?.Stage);
                var r = Guide.FrameView.Target;
                Assert.IsTrue(r.HasValue, "the Show frame drawn");
                Assert.GreaterOrEqual(r.Value.width, 44f - 0.5f, "at least 44 pt wide");
                Assert.GreaterOrEqual(r.Value.height, 44f - 0.5f, "at least 44 pt tall");
                Assert.LessOrEqual(r.Value.yMax, cardTop + 0.5f, "never over the card");
                var seen = Cam.WorldToScreenPoint(marker.SymbolCentreWorld);
                var pt = ScreenFrame.Of(Cam).ToPt(seen);
                Assert.IsTrue(r.Value.Contains(pt), "round the marker: " + r.Value + " vs " + pt);
                Assert.AreEqual(EdgeSide.None, Guide.Indicator.Side, "no edge guide while in view");
                yield return Print("1_in_view" + look);

                yield return Put(marker, 1.5f, 0.72f);
                Assert.IsFalse(Guide.InView);
                Assert.AreEqual(EdgeSide.Right, Guide.Indicator.Side, "the right edge");
                Assert.IsNull(Guide.FrameView.Target, "no corners off the screen");
                Assert.AreEqual(1f, Guide.Indicator.PlateAlpha, 1e-3, "the chevron's plate lit");
                Assert.Greater(Guide.Indicator.GlowAlpha, 0f, "the edge glows");
                Assert.IsFalse(Guide.Indicator.Small, "never the small panel");
                Assert.Less(Guide.Indicator.ChevronAt.y, cardTop, "the chevron in the camera's area, above the card");
                yield return Print("2_off_right" + look);
                yield return Put(marker, 0.5f, 0.12f);
                Assert.AreEqual(EdgeSide.Bottom, Guide.Indicator.Side, "under the card counts as off: the bottom edge");
                Assert.That(Guide.Guide.Y, Is.InRange(cardTop - 16, cardTop + 0.5), "the area's bottom: the band's, just above the card's top");
                Assert.LessOrEqual(Guide.Indicator.ChevronAt.y, cardTop, "the chevron above the card");
                yield return Print("3_under_card" + look);
            }

            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            yield return Frames(2);

            yield return Put(marker, 0.5f, 0.72f);
            var registry = AppShowTargets.Build();
            var nodes = registry.Resolve("w:" + Place, "", out string error);
            Assert.IsNotNull(nodes, error);
            var node = nodes[nodes.Count - 1];
            Assert.AreEqual(ReachKind.Marker, node.Reach.Kind, "in view: the marker is its reach");
            Assert.IsTrue(node.Show(""), "shown");
            yield return Frames(3);
            Assert.AreEqual("w:" + Place, Guide.Guiding, "the shown target takes the frame");
            Assert.IsTrue(Guide.FrameView.Target.HasValue, "the frame on the wall target");
            Assert.IsNotNull(node.Quad(), "its live quad");
            var area = registry.Resolve("w:" + Place + "/@0,0,0.5,0.5", "");
            Assert.IsNotNull(area, "an area of its box");
            yield return Print("5_wall_target_premium_light");
            yield return Put(marker, -0.6f, 0.72f);
            Assert.AreEqual(ReachKind.WorldMove, registry.Resolve("w:" + Place, "")[0].Reach.Kind, "off the screen: a move in the world");
            Assert.AreEqual(EdgeSide.Left, Guide.Indicator.Side, "off: the edge guide first");
            yield return Print("5_wall_target_off_premium_light");
            node.Clear();
            yield return Frames(2);
            Assert.AreEqual(Place, Guide.Guiding, "cleared: back to the chosen place at Half");

            yield return Put(marker, 0.5f, 0.72f);
            Assert.IsTrue(Guide.InView);
            Card.Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return Frames(10);
            Assert.AreEqual(CardFlowRule.Place.Full, Card.FlowPlace);
            Assert.IsNull(Guide.Guiding, "Full: no chosen-place guide");
            Assert.IsNull(Guide.FrameView.Target);
            Assert.AreEqual(EdgeSide.None, Guide.Indicator.Side);
            node.Show("");
            yield return Frames(3);
            Assert.IsNull(Guide.FrameView.Target, "never drawn over the Full card");
            Assert.AreEqual(EdgeSide.None, Guide.Indicator.Side);
            yield return Print("4_full_premium_light");
            node.Clear();

            Assert.IsNull(Card.Sheet.Layer.Q("poi-card-locate"), "no Locate pin on the card");
        }

        [UnityTest]
        public IEnumerator TheChatOverTheHalfCard_EndsTheBand_NoCornersOverIt_UnderItTheEdgeGuide()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return FlatWall();
                UnityEngine.Object.FindFirstObjectByType<TileStories.Wall.FlatWallView>()?.ZoomTo(2f);
                yield return Frames(4);
                var marker = Marker(Place);
                yield return Put(marker, 0.5f, 0.3f);
                Assert.IsTrue(OnTapHost.Tap(Session, Place), "On tap opened");
                yield return new WaitForSecondsRealtime(0.8f);
                yield return FingerOn(OnTap.Panel.Document, OnTap.View.Button(CardActions.Card));
                yield return Frames(8);
                Assert.AreEqual(CardFlowRule.Place.Half, Card.FlowPlace, "On tap > About -> Half");
                float cardTop = Card.Sheet.Root.worldBound.yMin;
                var thread = GuideTourHost.Of(Session).Threads.For(Place);
                thread.Asked("When was the palace built?");
                thread.Said("King Manuel I moved the court here around 1500. Shall I show you the palace in the old drawing?");
                AppScreens.Router.Open(GuideActions.Panel);
                yield return CardTestInput.EffectsDone();
                yield return Frames(6);
                var chat = MainScreenHost.Current.GuidePanels.Floating;
                Assert.IsNotNull(chat, "precondition: the chat floats over the card");
                float chatTop = chat.worldBound.yMin;
                Assert.Less(chatTop, cardTop - 44f, "precondition: the chat stands higher than the card");
                Assert.LessOrEqual(Guide.Area.Bottom, chatTop + 0.5, "the band ends at the chat's top: " + Guide.Area.Bottom + " vs " + chatTop);

                float under = 1f - (chatTop + cardTop) * 0.5f / chat.panel.visualTree.worldBound.height;
                var area = Guide.Area;
                yield return Put(marker, 0.5f, under);
                Assert.AreEqual(Place, Guide.Guiding, "still guided");
                Assert.IsNull(Guide.FrameView.Target, "no corners over the chat");
                Assert.AreEqual(EdgeSide.Bottom, Guide.Indicator.Side, "the edge guide toward the chat");
                Assert.LessOrEqual(Guide.Indicator.ChevronAt.y, chatTop + 0.5f, "the chevron above the chat");
                yield return Print("6_chat_under_premium_light");

                float screenH = chat.panel.visualTree.worldBound.height;
                yield return Put(marker, 0.5f, 1f - (float)(area.T + area.H / 2) / screenH);
                Assert.IsTrue(Guide.InView, "in view above the chat: stage " + Guide.Guide?.Stage);
                Assert.IsTrue(Guide.FrameView.Target.HasValue, "the Show frame drawn");
                Assert.LessOrEqual(Guide.FrameView.Target.Value.yMax, chatTop + 0.5f, "never over the chat");
                yield return Print("6_chat_above_premium_light");
                AppScreens.Router.Close(GuideActions.Panel);
                GuideTourHost.Of(Session).Threads.Clear();
                yield return CardTestInput.EffectsDone();
            }
        }

        [UnityTest]
        public IEnumerator ACardPageOrThePathList_CoversTheCamera_NoCornersNorEdgeGuideOverThem()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return FlatWall();
                UnityEngine.Object.FindFirstObjectByType<TileStories.Wall.FlatWallView>()?.ZoomTo(2f);
                yield return Frames(4);
                var marker = Marker(Place);
                yield return Put(marker, 0.5f, 0.3f);
                Assert.IsTrue(OnTapHost.Tap(Session, Place), "On tap opened");
                yield return new WaitForSecondsRealtime(0.8f);
                yield return FingerOn(OnTap.Panel.Document, OnTap.View.Button(CardActions.Card));
                yield return Frames(8);
                Assert.AreEqual(CardFlowRule.Place.Half, Card.FlowPlace, "On tap > About -> Half");
                yield return Put(marker, 0.5f, 0.72f);
                Assert.IsTrue(Guide.InView, "precondition: the corners on the chosen place above the card");

                string gallery = Card.Sheet.Context.Poi.card.blocks.First(b => b.kind == BuiltInBlocks.TimelineKind).key;
                Card.Sheet.OpenFullView(gallery);
                yield return CardTestInput.Settle(0.4f);
                yield return CardTestInput.EffectsDone();
                Assert.IsTrue(Card.Sheet.Takeover.IsOpen, "precondition: the gallery's page is open");
                Assert.AreEqual(CardFlowRule.Place.Half, Card.FlowPlace, "precondition: the card still at Half under the page");
                Assert.IsNull(Guide.FrameView.Target, "no corners over the page");
                Assert.AreEqual(EdgeSide.None, Guide.Indicator.Side, "no edge guide over the page");
                var node = AppShowTargets.Build().Resolve("w:" + Place, "", out string error)?.Last();
                Assert.IsNotNull(node, error);
                Assert.IsTrue(node.Show(""), "shown");
                yield return Frames(3);
                Assert.IsNull(Guide.FrameView.Target, "a shown target's frame never over the page");
                Assert.AreEqual(EdgeSide.None, Guide.Indicator.Side);
                yield return Print("1_page_no_corners_premium_light", "U-FX1");

                Card.Sheet.Takeover.OpenList();
                yield return CardTestInput.Settle(0.4f);
                yield return CardTestInput.EffectsDone();
                Assert.IsTrue(Card.Sheet.Takeover.List != null && Card.Sheet.Takeover.List.IsOpen, "precondition: the list is open");
                Assert.IsNull(Guide.FrameView.Target, "no corners over the list");
                Assert.AreEqual(EdgeSide.None, Guide.Indicator.Side, "no edge guide over the list");
                yield return Print("2_list_no_corners_premium_light", "U-FX1");
                Card.Sheet.Takeover.List.Close();
                node.Clear();

                Card.Sheet.Takeover.Close();
                yield return CardTestInput.Settle(0.4f);
                yield return Put(marker, 0.5f, 0.72f);
                Assert.IsTrue(Guide.InView, "the page closed: the corners back");
                Assert.IsTrue(Guide.FrameView.Target.HasValue);
                yield return Print("3_page_closed_corners_back_premium_light", "U-FX1");

                Card.Sheet.Path.OpenOther(Lamp);
                SelectionEventBus.Select(Lamp);
                yield return CardTestInput.UntilSettled(Card.Sheet);
                Card.Sheet.SetStop(SheetStopRule.Stop.Half);
                yield return CardTestInput.UntilSettled(Card.Sheet);
                var lamp = Marker(Lamp);
                yield return Put(lamp, 0.5f, 0.72f);
                Assert.AreEqual(Lamp, Guide.Guiding, "precondition: the lamp is the chosen place");
                Assert.IsTrue(Guide.InView, "precondition: the corners on the lamp");
                Card.Sheet.OpenPathList();
                yield return CardTestInput.Settle(0.4f);
                yield return CardTestInput.EffectsDone();
                Assert.IsTrue(Card.Sheet.PathList != null && Card.Sheet.PathList.IsOpen, "precondition: the card's list is open");
                Assert.IsNull(Guide.FrameView.Target, "no corners over the card's list");
                Assert.AreEqual(EdgeSide.None, Guide.Indicator.Side, "no edge guide over the card's list");
                yield return Print("4_card_list_no_corners_premium_light", "U-FX1");
                Card.Sheet.PathList.Close();
                AppScreens.Router.ClosePath();
            }
        }
    }
}
