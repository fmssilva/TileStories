// Card body prints on the real LivingRoom scene, judged beside the mockups.
// The painting's About, fun fact, life dot and Stories; the bar; a near-empty card (lamp_economic) at Half and Full.
// Four looks on the phone, two in the other formats. Prints only (Explicit).
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.AppShell;
using TileStories.Data;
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

        private static IEnumerator Print(string name, string folder = "U-DC24")
        {
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { string png = TestEvidence.PathFor(folder, name + ".png"); File.WriteAllBytes(png, tex.EncodeToPNG()); SurfaceCensus.Evidence(png); }
            finally { Object.Destroy(tex); }
        }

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

        private IEnumerator SectionAtTop(string words)
        {
            var name = Sheet.Root.Query<TsText>("card-open-section-name").ToList().First(n => n.Words == words);
            var scroll = Sheet.Stack.Scroll;
            float y = scroll.contentContainer.WorldToLocal(name.worldBound.position).y;
            scroll.scrollOffset = new Vector2(0f, Mathf.Max(0f, y - 0.16f * scroll.contentViewport.layout.height));
            yield return Frames(8);
        }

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

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_NavBar([Values("before", "after", "pill")] string phase)
        {
            const string Folder = "rounds/U-CL-CARD-3-C/raw";
            var shipped = ConfigCopy();
            if (phase == "pill")
            {
                var pill = ConfigCopy();
                pill.card_settings.navigation.bar.indicator = CardOptions.NavBarIndicatorPill;
                CardHost.Of(Session).ApplyCardSettings(pill);
            }
            using (new CardTestInput.FixedGameViewSize(390, 844))
            try
            {
                yield return null;
                foreach (var (style, mode) in Looks)
                {
                    string look = Look(style, mode);
                    yield return Full();
                    yield return Print(phase + "_1_full_" + look, Folder);
                    yield return SectionAtTop("About");
                    var life = Sheet.Stack.BoundViews.OfType<QuickFactsBlockView>().First().LifeDots;
                    var today = life[life.Count - 1].Words.worldBound;
                    var column = Sheet.Stack.BoundViews.OfType<QuickFactsBlockView>().First().Root.worldBound;
                    Assert.LessOrEqual(today.xMax, column.xMax + 0.5f, look + ": «today» whole inside its block (TsTimeline Fit)");
                    Assert.Greater(today.xMax, column.xMax - 0.25f * column.width, look + ": «today» ends the life line at its right");
                    yield return Print(phase + "_2_about_" + look, Folder);
                    Sheet.SetStop(SheetStopRule.Stop.Half);
                    yield return CardTestInput.UntilSettled(Sheet, 0.6f);
                    yield return CardTestInput.EffectsDone();
                    yield return Frames(6);
                    yield return Print(phase + "_3_half_" + look, Folder);
                    var time = WallTimeHost.Of(Session).State;
                    time.SetTime(time.Rule.YearsId, TimeRule.StopIndex(time.Rule.YearsAxis, "quake"), TimeMover.Visitor);
                    yield return Full();
                    Sheet.Stack.Scroll.scrollOffset = new Vector2(0f, Mathf.Max(0f, Sheet.Stack.HeaderView.HeroBottom() - 0.5f * Sheet.Stack.Scroll.contentViewport.layout.height));
                    yield return Frames(8);
                    yield return Print(phase + "_4_time_chip_" + look, Folder);
                    time.Home(TimeMover.Card);
                    SelectionEventBus.Clear();
                    yield return CardTestInput.EffectsDone();
                }
            }
            finally { if (phase == "pill") CardHost.Of(Session).ApplyCardSettings(shipped); }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_CardBlocks([Values("before", "after")] string phase)
        {
            const string Folder = "rounds/U-CL-CARD-3-D2/raw";
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return null;
                foreach (var (style, mode) in Looks)
                {
                    string look = Look(style, mode);
                    yield return Full();
                    yield return Print(phase + "_1_full_" + look, Folder);
                    yield return SectionAtTop("About");
                    yield return Print(phase + "_2_about_" + look, Folder);
                    yield return SectionAtTop("Stories");
                    yield return Print(phase + "_2b_stories_" + look, Folder);
                    Sheet.SetStop(SheetStopRule.Stop.Half);
                    yield return CardTestInput.UntilSettled(Sheet, 0.6f);
                    yield return CardTestInput.EffectsDone();
                    yield return Frames(6);
                    yield return Print(phase + "_3_half_" + look, Folder);
                    SelectionEventBus.Select("lamp_economic");
                    yield return CardTestInput.UntilSettled(Sheet);
                    Sheet.SetStop(SheetStopRule.Stop.Half);
                    yield return CardTestInput.UntilSettled(Sheet, 0.6f);
                    yield return CardTestInput.EffectsDone();
                    yield return Frames(6);
                    yield return Print(phase + "_4_lamp_half_" + look, Folder);
                    Sheet.SetStop(SheetStopRule.Stop.Full);
                    yield return CardTestInput.UntilSettled(Sheet, 0.6f);
                    yield return CardTestInput.EffectsDone();
                    yield return Frames(6);
                    yield return Print(phase + "_5_lamp_full_" + look, Folder);
                    SelectionEventBus.Clear();
                    yield return CardTestInput.EffectsDone();
                }
            }
        }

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

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_MediaPreview([Values("before", "after")] string phase)
        {
            const string Folder = "rounds/U-CARD-MEDIA-PREVIEW/raw";
            var media = TileStories.Media.MediaService.Of(Session);
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return null;
                foreach (var (style, mode) in Looks)
                {
                    string look = Look(style, mode);
                    string Name(string state) => phase + "_" + state + "_" + look;
                    yield return Full();
                    Sheet.SetStop(SheetStopRule.Stop.Half);
                    yield return CardTestInput.UntilSettled(Sheet, 0.6f);
                    yield return CardTestInput.EffectsDone();
                    yield return Frames(6);
                    yield return Print(Name("1_half"), Folder);
                    yield return Full();
                    Card.ShowAt(Painting, BlockStackBuilder.MediaMainKey);
                    yield return CardTestInput.Settle(0.8f);
                    bool playing = false;
                    for (float waited = 0f; waited < 4f && !playing; waited += Time.unscaledDeltaTime)
                    {
                        playing = Sheet.Stack.Scroll.Query<TextElement>().Where(l => l.text == "Playing" && l.resolvedStyle.display == DisplayStyle.Flex).ToList().Count > 0;
                        yield return null;
                    }
                    Assert.IsTrue(playing, look + ": the lead video plays, its Playing tag shows");
                    yield return Print(Name("2_about_preview"), Folder);
                    var scroll = Sheet.Stack.Scroll;
                    float kept = scroll.scrollOffset.y;
                    Card.ShowAt(Painting, "block_14");
                    yield return CardTestInput.Settle(0.8f);
                    scroll.scrollOffset = new Vector2(0f, Mathf.Max(0f, scroll.scrollOffset.y - 0.7f * scroll.contentViewport.layout.height));
                    yield return Frames(8);
                    yield return Print(Name("3_before_games"), Folder);
                    Card.ShowAt(Painting, BlockStackBuilder.MediaMainKey);
                    yield return CardTestInput.Settle(0.8f);
                    kept = scroll.scrollOffset.y;
                    var preview = scroll.Q("card-media-preview") ?? scroll.Q("card-media-preview");
                    Assert.IsNotNull(preview, "the painting's card shows the media preview");
                    var tile = preview.Query(className: TileStories.Media.MediaTileView.Block).ToList()[1];
                    yield return CardTestInput.Tap(tile.panel, tile.worldBound.center);
                    yield return CardTestInput.Settle(1.2f);
                    yield return CardTestInput.EffectsDone();
                    yield return Print(Name("4_item"), Folder);
                    AppScreens.Router.Back();
                    yield return CardTestInput.Settle(0.8f);
                    yield return CardTestInput.EffectsDone();
                    yield return Print(Name("5_card_after_back"), Folder);
                    Debug.Log("[U-CARD-MEDIA-PREVIEW] " + Name("back") + ": scroll " + kept + " -> " + scroll.scrollOffset.y + ", stop " + Sheet.Stop);
                    var explore = preview.Q("explore");
                    yield return CardTestInput.Tap(explore.panel, explore.worldBound.center);
                    yield return CardTestInput.Settle(1.2f);
                    yield return CardTestInput.EffectsDone();
                    yield return Print(Name("6_gallery"), Folder);
                    if (media.IsOpen) media.Close();
                    yield return CardTestInput.Settle(0.5f);
                    SelectionEventBus.Select("lamp_religious");
                    yield return CardTestInput.UntilSettled(Sheet);
                    Sheet.SetStop(SheetStopRule.Stop.Half);
                    yield return CardTestInput.UntilSettled(Sheet, 0.6f);
                    yield return CardTestInput.Settle(1.5f);
                    yield return Print(Name("7_hero_model"), Folder);
                    SelectionEventBus.Clear();
                    yield return CardTestInput.EffectsDone();
                }
            }
        }
    }
}
