// U-DC24 prints on the real LivingRoom scene: the painting's card body at Full against the LY2 / DC3 mockup -- the About section
// («— ABOUT», QUICK FACTS rows, Its life, DID YOU KNOW?), the fun fact turned, a life dot's tap (the wall's year + the chip) and the
// Stories section; 4 looks on the phone, Premium light + Playful dark in the other formats. Prints only (Explicit):
// TestEvidence/U-DC24/<state>_<format>_<style>_<mode>.png.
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
    public class CardBodyPrintsSceneTests : SearchSceneFixture
    {
        private const string Painting = "painting";
        private PoiCardSheetView Sheet => Card.Sheet;

        private static readonly (string Style, string Mode)[] Looks =
            { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };
        private static readonly (int W, int H, string Name)[] Formats =
            { (844, 390, "phoneland"), (820, 1180, "tablet"), (1180, 820, "tabletland") };

        [UnityTearDown]
        public IEnumerator Restore()
        {
            SelectionEventBus.Clear();
            WallTimeHost.Of(Session)?.State?.Home(TimeMover.Card);
            Look("premium", "light");
            yield return Frames(3);
            yield return CardTestInput.EffectsDone();
        }

        private static IEnumerator Frames(int n = 3)
        {
            for (int i = 0; i < n; i++) yield return null;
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

        private static IEnumerator Print(string name)
        {
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { string png = TestEvidence.PathFor("U-DC24", name + ".png"); File.WriteAllBytes(png, tex.EncodeToPNG()); SurfaceCensus.Evidence(png); }
            finally { Object.Destroy(tex); }
        }

        // The painting's card at Full (the header's Screen)
        private IEnumerator Full()
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            if (!Sheet.IsOpen || Card.ShownPoiId != Painting) SelectionEventBus.Select(Painting);
            yield return CardTestInput.UntilSettled(Sheet);
            Sheet.SetStop(SheetStopRule.Stop.Half);
            yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            yield return CardTestInput.EffectsDone();
            if (Card.FlowPlace != CardFlowRule.Place.Full)
            {
                Sheet.SetStop(SheetStopRule.Stop.Full);
                yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            }
            yield return CardTestInput.EffectsDone();
            yield return Frames(8);
            Assert.AreEqual(CardFlowRule.Place.Full, Card.FlowPlace, "precondition: the painting's card at Full");
        }

        // A section's eyebrow brought a little under the top row (the mockup's framing)
        private IEnumerator SectionAtTop(string words)
        {
            var name = Sheet.Root.Query<TsText>("card-open-section-name").ToList().First(n => n.Words == words);
            var scroll = Sheet.Stack.Scroll;
            float y = scroll.contentContainer.WorldToLocal(name.worldBound.position).y;
            scroll.scrollOffset = new Vector2(0f, Mathf.Max(0f, y - 0.16f * scroll.contentViewport.layout.height));
            yield return Frames(8);
        }

        // U-CL K8: the card's bar and its family icons at Full, and at Half, 4 looks
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_K8CardBar()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return null;
                foreach (var (style, mode) in Looks)
                {
                    string look = Look(style, mode);
                    yield return Full();
                    yield return Print("k8_bar_full_" + look);
                    yield return SectionAtTop("About");
                    yield return Print("k8_bar_about_" + look);
                    Sheet.SetStop(SheetStopRule.Stop.Half);
                    yield return CardTestInput.UntilSettled(Sheet, 0.6f);
                    yield return CardTestInput.EffectsDone();
                    yield return Frames(6);
                    yield return Print("k8_bar_half_" + look);
                    SelectionEventBus.Clear();
                    yield return CardTestInput.EffectsDone();
                }
            }
        }

        // U-CL PROPAGATE: every block kind the demo wall's cards carry, once each (the first place that has it), at Full, 4 looks, with
        // its census and tree beside the print: TestEvidence/U-DC24/blk_<kind>_<style>_<mode>.png|.tsv|.tree.
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_EveryBlockKind([Values("premium_light", "premium_dark", "playful_light", "playful_dark")] string pair)
        {
            var parts = pair.Split('_');
            string look = Look(parts[0], parts[1]);
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
                var seen = new System.Collections.Generic.HashSet<string>();
                foreach (var poi in Session.Config.pois.ToList())
                {
                    SelectionEventBus.Select(poi.id);
                    yield return CardTestInput.UntilSettled(Sheet);
                    if (!Sheet.IsOpen || Card.ShownPoiId != poi.id) continue;
                    Sheet.SetStop(SheetStopRule.Stop.Full);
                    yield return CardTestInput.UntilSettled(Sheet, 0.6f);
                    yield return CardTestInput.EffectsDone();
                    foreach (var view in Sheet.Stack.BoundViews.ToList())
                    {
                        string kind = view.GetType().Name.Replace("BlockView", "");
                        if (!seen.Add(kind)) continue;
                        var slot = Sheet.Stack.SlotOf(view);
                        if (slot == null || slot.layout.height < 4f) continue;
                        var scroll = Sheet.Stack.Scroll;
                        float y = scroll.contentContainer.WorldToLocal(slot.worldBound.position).y;
                        scroll.scrollOffset = new Vector2(0f, Mathf.Max(0f, y - 0.16f * scroll.contentViewport.layout.height));
                        yield return CardTestInput.UntilStill(Sheet);
                        yield return new WaitForSecondsRealtime(0.4f);
                        yield return Print("blk_" + kind + "_" + look);
                    }
                    SelectionEventBus.Clear();
                    yield return CardTestInput.UntilSettled(Sheet);
                }
                Debug.Log("[U-CL PROPAGATE] block kinds printed " + look + ": " + string.Join(",", seen));
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Body_Phone_FourLooks()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return null;
                foreach (var (style, mode) in Looks)
                {
                    string look = Look(style, mode);
                    yield return Full();
                    yield return SectionAtTop("About");
                    yield return Print("1_about_phone_" + look);
                    var fun = Sheet.Stack.BoundViews.OfType<FunFactBlockView>().First();
                    var box = fun.Facts[0].Box;
                    yield return CardTestInput.Tap(box.panel, box.worldBound.center);
                    yield return Frames(4);
                    yield return Print("2_fun_turned_phone_" + look);
                    fun.SetRevealed(fun.Facts[0], false);
                    // - the story's preview where the card has it today (its kind sits in About: DC-05 → the Stories block)
                    var story = Sheet.Stack.BoundViews.OfType<ComposedBlockView>().First();
                    var scroll = Sheet.Stack.Scroll;
                    float top = scroll.contentContainer.WorldToLocal(Sheet.Stack.SlotOf(story).worldBound.position).y;
                    scroll.scrollOffset = new Vector2(0f, Mathf.Max(0f, top - 0.16f * scroll.contentViewport.layout.height));
                    yield return CardTestInput.UntilStill(Sheet);
                    yield return new WaitForSecondsRealtime(0.8f);
                    yield return Print("3b_story_phone_" + look);
                    yield return SectionAtTop("Stories");
                    yield return Print("3_stories_phone_" + look);
                    SelectionEventBus.Clear();
                    yield return CardTestInput.EffectsDone();
                }
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_LifeDotTap_Phone()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return null;
                string look = Look("premium", "light");
                yield return Full();
                yield return SectionAtTop("About");
                var facts = Sheet.Stack.BoundViews.OfType<QuickFactsBlockView>().First();
                var built = facts.LifeDots[0].Hit;
                yield return CardTestInput.Tap(built.panel, built.worldBound.center);
                yield return new WaitForSecondsRealtime(1.5f);
                yield return Print("4_life_tapped_phone_" + look);
                Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
                yield return Frames(8);
                yield return Print("5_life_chip_phone_" + look);
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Body_Formats([Values("premium_light", "playful_dark")] string pair)
        {
            var parts = pair.Split('_');
            string look = Look(parts[0], parts[1]);
            foreach (var f in Formats)
            {
                using (new CardTestInput.FixedGameViewSize(f.W, f.H))
                {
                    yield return null;
                    yield return Full();
                    yield return SectionAtTop("About");
                    yield return Print("6_about_" + f.Name + "_" + look);
                    SelectionEventBus.Clear();
                    yield return CardTestInput.EffectsDone();
                }
            }
        }
    }
}
