// The card's Stories timeline blocks printed before and after TsTimeline (U-MD5b).
// The card's Stories timeline blocks on the real LivingRoom scene, before and after they draw on the App tab's TsTimeline (MD-06,
// U-MD5b): the lamp's vertical (Highlight Now) and horizontal blocks and the painting's vertical one, at Half and Full, in the four
// looks on the phone. Prints only (Explicit): TestEvidence/U-MD5b/<tag>/tl_<place>_<variant>_<stop>_<look>.png; the tag names the run
// (before / after), so two runs compare RGB.
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.AppShell;
using TileStories.Services;
using TileStories.Wall;
using TileStories.WallTime;

namespace TileStories.Tests
{
    [Category("Card")]
    public class CardTimelinePrintsSceneTests : SearchSceneFixture
    {
        private PoiCardSheetView Sheet => Card.Sheet;

        private static readonly (string Style, string Mode, string Id)[] Looks =
            { ("premium", "light", "pl"), ("premium", "dark", "pd"), ("playful", "light", "yl"), ("playful", "dark", "yd") };

        [UnityTearDown]
        public IEnumerator Restore()
        {
            SelectionEventBus.Clear();
            WallTimeHost.Of(Session)?.State?.Home(TimeMover.Card);
            Look("premium", "light");
            yield return Frames(3);
            yield return CardTestInput.EffectsDone();
        }

        private static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private static void Look(string style, string mode)
        {
            var service = AppProfileHost.Service;
            if (service != null)
            {
                service.Set(ProfileService.Theme, style, ProfileService.SettingsSource);
                service.Set(ProfileService.Mode, mode, ProfileService.SettingsSource);
            }
            ThemeController.SetTheme(style);
            ThemeController.SetMode(mode);
        }

        private static IEnumerator Print(string tag, string name)
        {
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture(2);
            try { File.WriteAllBytes(TestEvidence.PathFor("U-MD5b/" + tag, name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        private IEnumerator Open(string place, SheetStopRule.Stop stop)
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            SelectionEventBus.Clear();
            yield return CardTestInput.UntilSettled(Sheet);
            SelectionEventBus.Select(place);
            yield return CardTestInput.UntilSettled(Sheet);
            Sheet.SetStop(SheetStopRule.Stop.Half);
            yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            if (stop == SheetStopRule.Stop.Full)
            {
                Sheet.SetStop(SheetStopRule.Stop.Full);
                yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            }
            yield return CardTestInput.EffectsDone();
            yield return Frames(6);
        }

        // Each timeline block's slot brought a little under the top of the scroll's viewport
        private IEnumerator Each(string tag, string place, string stopName, string look)
        {
            var views = Sheet.Stack.BoundViews.OfType<TimelineBlockView>().ToList();
            Assert.Greater(views.Count, 0, place + " shows a timeline block");
            var scroll = Sheet.Stack.Scroll;
            foreach (var view in views)
            {
                float top = scroll.contentContainer.WorldToLocal(Sheet.Stack.SlotOf(view).worldBound.position).y;
                scroll.scrollOffset = new Vector2(0f, Mathf.Max(0f, top - 0.12f * scroll.contentViewport.layout.height));
                yield return CardTestInput.UntilStill(Sheet);
                yield return new WaitForSecondsRealtime(0.6f);
                string variant = view.Root.ClassListContains("card-timeline--horizontal") ? "horizontal" : "vertical";
                yield return Print(tag, "tl_" + place + "_" + variant + "_" + stopName + "_" + look);
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_StoriesTimeline([Values("before", "after", "rerun")] string tag)
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return null;
                foreach (var (style, mode, id) in Looks)
                {
                    Look(style, mode);
                    foreach (string place in new[] { "lamp", "painting" })
                    {
                        yield return Open(place, SheetStopRule.Stop.Full);
                        yield return Each(tag, place, "full", id);
                        yield return Open(place, SheetStopRule.Stop.Half);
                        yield return Each(tag, place, "half", id);
                    }
                    SelectionEventBus.Clear();
                    yield return CardTestInput.EffectsDone();
                }
            }
        }
    }
}
