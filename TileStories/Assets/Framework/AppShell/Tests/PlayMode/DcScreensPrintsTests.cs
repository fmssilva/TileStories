// The Visit-a-place screens per look, for the side-by-side sheet.
// Prints: TestEvidence/<Folder>/<screen id>.png (Premium light) and <screen id>_<style>_<mode>.png; formats <screen id>_<format>.png;
// U-ICONS-2: the icon clients per look with icon colour on, off and labels on (TestEvidence/U-ICONS-2).
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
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
    public class DcScreensPrintsTests : SearchSceneFixture
    {
        private const string Folder = "U-DC28", Painting = "painting", Poor = "lamp_military", Story = "block_19";
        private const string Asked = "When was the palace built?";
        private const string Answer = "King Manuel I moved the court here around 1500. Shall I show you the palace in the old drawing?";
        private const string Says = "For about 250 years the kings of Portugal lived by the river.";
        private static MainScreenHost Main => MainScreenHost.Current;
        private static AppRouter Router => AppScreens.Router;
        private GuidePanelHost Panels => Main.GuidePanels;
        private PoiCardSheetView Sheet => Card.Sheet;
        private GuideTourHost _tour;
        private string _suffix = "", _folder = Folder;

        private static readonly (string Style, string Mode)[] Looks =
            { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };

        [UnityTearDown]
        public IEnumerator Restore()
        {
            yield return Reset();
            Look("premium", "light");
            yield return Frames(3);
        }

        private IEnumerator Reset()
        {
            if (Main != null) Panels.Pinned = null;
            _tour?.Voice?.Stop();
            _tour?.Threads.Clear();
            Card?.ShowMark.Clear();
            Panels?.Floating?.Recorder.Pose(RecorderMode.Idle, 0f, null);
            if (Router != null)
                foreach (var o in Router.State.Overlays.ToList()) Router.Close(o);
            SelectionEventBus.Clear();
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

        private IEnumerator Print(string id)
        {
            for (int i = 0; i < 120 && Main?.Presence?.Jump != null && Main.Presence.Jump.Playing; i++) yield return null;
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { string png = TestEvidence.PathFor(_folder, id + _suffix + ".png"); File.WriteAllBytes(png, tex.EncodeToPNG()); SurfaceCensus.Evidence(png); }
            finally { Object.Destroy(tex); }
        }

        private IEnumerator Open(string place = Painting, SheetStopRule.Stop stop = SheetStopRule.Stop.Half)
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            _tour = GuideTourHost.Of(Session);
            _tour.UseOutput(new ManualAudioOutput());
            _tour.Voice.Secrets = () => new MemorySecretStore();
            if (!Sheet.IsOpen || Card.ShownPoiId != place) SelectionEventBus.Select(place);
            yield return CardTestInput.UntilSettled(Sheet);
            Sheet.SetStop(SheetStopRule.Stop.Half);
            yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            if (stop == SheetStopRule.Stop.Full && Card.FlowPlace != CardFlowRule.Place.Full)
            {
                Sheet.SetStop(SheetStopRule.Stop.Full);
                yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            }
            yield return CardTestInput.EffectsDone();
            yield return Frames(8);
            Assert.IsTrue(Sheet.IsOpen && Card.ShownPoiId == place, "precondition: the card of " + place + " is open");
        }

        private IEnumerator OpenPanel()
        {
            Router.Open(GuideActions.Panel);
            yield return CardTestInput.EffectsDone();
            yield return Frames(6);
        }

        private IEnumerator Chat()
        {
            yield return OpenPanel();
            var thread = _tour.Threads.For(Painting);
            thread.Asked(Asked);
            thread.Said(Answer);
            yield return Frames(6);
            Assert.IsNotNull(Panels.Floating, "precondition: the chat floats over the card");
        }

        private static bool Run(string key, string place, string block, string item = "", string point = "", string says = "")
        {
            var args = new Dictionary<string, string> { [CardShowActions.BlockArg] = block };
            if (item != "") args[CardShowActions.ItemArg] = item;
            if (point != "") args[CardShowActions.PointArg] = point;
            if (says != "") args[CardShowActions.SaysArg] = says;
            return AppActions.Current.Run(key, new ActionContext { Host = "main", From = "the guide", Place = place, Args = args });
        }

        private IEnumerator UntilShown()
        {
            for (int i = 0; i < 240 && Card.ShowMark.On == null; i++) yield return null;
            yield return CardTestInput.UntilStill(Sheet);
            yield return CardTestInput.EffectsDone();
            yield return new WaitForSecondsRealtime(1f);
        }

        private IEnumerator ScrollTo(VisualElement e, float at = 0.16f)
        {
            var scroll = Sheet.Stack.Scroll;
            float y = scroll.contentContainer.WorldToLocal(e.worldBound.position).y;
            scroll.scrollOffset = new Vector2(0f, Mathf.Max(0f, y - at * scroll.contentViewport.layout.height));
            yield return CardTestInput.UntilStill(Sheet);
            yield return Frames(8);
        }

        private IEnumerator SectionAtTop(string words)
        {
            var name = Sheet.Root.Query<TsText>("card-open-section-name").ToList().FirstOrDefault(n => n.Words == words);
            Assert.IsNotNull(name, "precondition: the section " + words);
            yield return ScrollTo(name);
        }

        private TsBubble OpenOffer()
        {
            var open = typeof(CardAskOfferView).GetMethod("Open", BindingFlags.NonPublic | BindingFlags.Instance);
            var state = Panels.StateFor(Painting, true);
            open.Invoke(Panels.Offer, new object[] { Sheet, AppUnprompted.Host, state, "about" });
            return Panels.Offer.Bubble;
        }

        private void Log(string id, string what) => Debug.Log("[" + Folder + "] " + id + _suffix + ": " + what);

        private IEnumerator Screens(bool all)
        {
            yield return Open();
            Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
            yield return Frames(8);
            var hero = Sheet.Stack.HeaderView;
            Log("dc-01", "eyebrow '" + hero.Eyebrow.text + "' line '" + hero.Line.Q<Label>(className: "card-hero__subtitle")?.text + "' symbol " + hero.LineSymbol.Key);
            yield return Print("dc-01-half-card");
            Log("dc-12", "chosen place in view at Half");
            yield return Print("dc-12-wall-frame");
            yield return Open(Painting, SheetStopRule.Stop.Full);
            Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
            yield return new WaitForSecondsRealtime(0.5f);
            Log("dc-02", "head title in " + !Sheet.Flow.Title.ClassListContains(TsTopBar.TitleOutClass) + " bars on hero " + Sheet.Root.ClassListContains(BlockStackView.BarsOnHeroClass));
            yield return Print("dc-01-full-top");
            if (all)
            {
                Sheet.Stack.Scroll.scrollOffset = new Vector2(0f, hero.HeroTitleBottom() + 40f);
                yield return new WaitForSecondsRealtime(0.5f);
                Log("dc-01", "scrolled: head title in " + !Sheet.Flow.Title.ClassListContains(TsTopBar.TitleOutClass));
                yield return Print("dc-01-full-scrolled");
            }
            yield return SectionAtTop("About");
            yield return Print("dc-02-full-card-top");
            yield return Print("dc-13-about-body");
            yield return Open(Painting, SheetStopRule.Stop.Full);
            Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
            yield return new WaitForSecondsRealtime(0.5f);
            var onCard = Panels.OnCard;
            Log("dc-03", "try " + onCard.TryAsking.resolvedStyle.display + " context " + onCard.Context.resolvedStyle.display + " ask ph '" + onCard.AskBar.PlaceholderShown + "'");
            yield return Print("dc-03-guide-panel-rest");
            yield return Open(Painting, SheetStopRule.Stop.Full);
            yield return SectionAtTop("About");
            yield return Chat();
            Panels.Pinned = GuideMood.Speak;
            yield return Frames(6);
            Log("dc-04", "line '" + Panels.Floating.Line.text + "' asks " + string.Join(" | ", Panels.Floating.Chips.Query<Label>().ToList().Where(l => l.resolvedStyle.visibility == Visibility.Visible).Select(l => l.text))
                + " floating " + Panels.Floating.worldBound + " bar " + Sheet.Slots.Bar?.Root.worldBound);
            yield return Print("dc-04-chat");
            Panels.Pinned = null;
            var rec = Panels.Floating.Recorder;
            rec.Pose(RecorderMode.Recording, 7f, Enumerable.Range(0, 60).Select(i => 0.2f + 0.7f * Mathf.Abs(Mathf.Sin(i * 0.9f) * Mathf.Cos(i * 0.31f))).ToList());
            rec.GlowLevel = 0.6f;
            yield return Frames(8);
            Log("dc-05", "bar badge " + Sheet.Slots.Bar.Guide.State + " card panel thread " + Panels.OnCard.Thread.childCount + " veil " + rec.Veil.worldBound + " panel " + Panels.Floating.worldBound + " glow " + rec.Glow.worldBound);
            yield return Print("dc-05-recorder");
            rec.Pose(RecorderMode.Idle, 0f, null);
            yield return Reset();
            yield return Open(Painting, SheetStopRule.Stop.Full);
            yield return OpenPanel();
            Card.ShowMark.Clear();
            Assert.IsTrue(Card.ShowBlock(Painting, Story, CardShowMark.Mark.Block(), Says));
            yield return UntilShown();
            Log("dc-07", "mini " + Panels.Floating?.worldBound + " bar " + Sheet.Slots.Bar?.Root.resolvedStyle.visibility + " showing '" + Panels.Floating?.Showing.text + "' over " + Sheet.GuideOver + " bottom " + Sheet.Chrome.BottomShown + " area " + string.Join(",", Sheet.BottomArea.GetClasses())
                + " display " + Sheet.Slots.Bar?.Root.resolvedStyle.display + " opacity " + Sheet.Slots.Bar?.Root.resolvedStyle.opacity + " barbox " + Sheet.Slots.Bar?.Root.worldBound + " place " + Card.FlowPlace);
            yield return Print("dc-07-reading");
            Card.ShowMark.Clear();
            Assert.IsTrue(Card.ShowBlock(Painting, Story, CardShowMark.Mark.Detail(0, new Rect(0.4f, 0.15f, 0.36f, 0.6f)), "Here: the palace in the old drawing, its tower by the river."));
            yield return UntilShown();
            Log("dc-08", "zoomed " + Card.ShowMark.Zoomed + " on " + Card.ShowMark.On?.name);
            yield return Print("dc-08-show-detail");
            Card.ShowMark.Clear();
            Assert.IsTrue(Card.ShowBlock(Painting, Story, CardShowMark.Mark.Detail(0, new Rect(0.6f, 0.2f, 0.08f, 0.14f)), "Here: the palace in the old drawing, its tower by the river."));
            yield return UntilShown();
            yield return new WaitForSecondsRealtime(1.5f);
            Log("dc-09", "zoomed " + Card.ShowMark.Zoomed + " scale " + Card.ShowMark.ZoomState.Scale);
            yield return Print("dc-09-zoom");
            yield return Reset();
            yield return Open(Painting, SheetStopRule.Stop.Full);
            yield return SectionAtTop("About");
            Log("dc-15", "nav current " + Sheet.Nav.Current + " block " + Sheet.Nav.CurrentBlock + " chosen " + Sheet.Slots.Bar.Drawing.ChosenIndex + " entries " + Sheet.Slots.Bar.Entries.Count + " targets " + string.Join(",", Sheet.Nav.Model.Targets.Take(6)));
            yield return Print("dc-15-card-navbar");
            var story = Sheet.Stack.BoundViews.OfType<ComposedBlockView>().FirstOrDefault();
            if (story != null)
            {
                yield return ScrollTo(Sheet.Stack.SlotOf(story));
                yield return new WaitForSecondsRealtime(0.8f);
                yield return Print("dc-14-stories-block");
            }
            yield return Open(Painting, SheetStopRule.Stop.Full);
            yield return SectionAtTop("Media");
            _tour.Threads.Clear();
            OpenOffer();
            yield return new WaitForSecondsRealtime(1.2f);
            yield return Print("dc-16-offer");
            yield return Reset();
            yield return Open();
            Card.Go(CardFlowRule.Move.Down);
            yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            yield return CardTestInput.EffectsDone();
            yield return OpenPanel();
            Log("dc-06", "place " + Card.FlowPlace + " mini sub '" + Card.Mini?.Mini?.SubLabel.text + "'");
            yield return Print("dc-06-mini");
            yield return Reset();
            yield return OpenPanel();
            Log("dc-11", "search mic " + Object.FindFirstObjectByType<TileStories.Find.SearchUIHost>()?.SearchBar.MicShown + " try " + Main.Panel.TryAsking.resolvedStyle.display
                + " ask ph '" + Main.Panel.AskBar.PlaceholderShown + "' chips " + string.Join(" | ", Main.Panel.Chips.Query<Label>().ToList().Select(l => l.text + ":" + l.resolvedStyle.visibility + ":" + l.worldBound.xMax)));
            yield return Print("dc-11-main-panel");
            yield return Reset();
            yield return Open(Poor);
            Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
            yield return Frames(6);
            yield return Print("dc-17-poor-place");
            yield return Print("dc-12-wall-frame-off");
            if (all)
            {
                yield return Open(Poor, SheetStopRule.Stop.Full);
                Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
                yield return new WaitForSecondsRealtime(0.5f);
                yield return Print("dc-17-poor-full");
            }
            yield return Reset();
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Screens_Phone([Values("premium_light", "premium_dark", "playful_light", "playful_dark")] string pair)
        {
            var parts = pair.Split('_');
            string look = Look(parts[0], parts[1]);
            _suffix = look == "premium_light" ? "" : "_" + look;
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return null;
                yield return Screens(look == "premium_light");
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_IconClients([Values("premium_light", "premium_dark", "playful_light", "playful_dark")] string pair,
            [Values("colour", "line", "labels")] string icons)
        {
            var parts = pair.Split('_');
            if (icons == "labels" && pair != "playful_light") Assert.Ignore("labels on: one look");
            Look(parts[0], parts[1]);
            AppDesignHost.ApplyIcons(new AppIconsSettings
            {
                color = new List<ScopeCell> { new ScopeCell("theme:" + parts[0], icons == "line" ? AppIconsSettings.Line : AppIconsSettings.Colour) },
                show_labels = icons == "labels",
            });
            _folder = "U-ICONS-2";
            _suffix = "_" + pair + "_" + icons;
            try
            {
                using (new CardTestInput.FixedGameViewSize(390, 844))
                {
                    yield return null;
                    yield return Open(Painting, SheetStopRule.Stop.Full);
                    Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
                    yield return new WaitForSecondsRealtime(0.5f);
                    yield return Print("dc-03");
                    yield return SectionAtTop("About");
                    yield return Print("dc-15");
                    yield return Chat();
                    Panels.Pinned = GuideMood.Speak;
                    yield return Frames(6);
                    yield return Print("dc-04");
                    yield return Reset();
                    yield return OpenPanel();
                    yield return Print("dc-11");
                    yield return Reset();
                }
            }
            finally
            {
                AppDesignHost.ApplyIcons(null);
                _folder = Folder;
                _suffix = "";
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_MediaFrames_Phone([Values("premium_light", "premium_dark", "playful_light", "playful_dark")] string pair)
        {
            var parts = pair.Split('_');
            string look = Look(parts[0], parts[1]);
            _suffix = look == "premium_light" ? "" : "_" + look;
            _folder = "U-FX2";
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return null;
                yield return Open(Painting, SheetStopRule.Stop.Full);
                foreach (var view in Sheet.Stack.BoundViews.Where(v => v is VideoBlockView || v is ZoomImageBlockView || v is BeforeAfterBlockView
                    || v is HotspotImageBlockView || v is GalleryBlockView || v is PreviewBlockView || v is TimelineBlockView || v is RelatedBlockView).ToList())
                {
                    yield return ScrollTo(Sheet.Stack.SlotOf(view));
                    string kind = view.GetType().Name.Replace("BlockView", "");
                    var bleed = view.Root.Query(className: BlockFrame.BleedClass).ToList();
                    Log("U-FX2", kind + ": " + string.Join(" | ", bleed.Select(b => b.ClassListContains(BlockFrame.ColumnClass) + " " + b.worldBound)));
                    yield return Print("fx2-" + kind);
                }
            }
            yield return Reset();
            _folder = Folder;
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_SheetStops([Values("before1", "before2", "after1", "after2")] string run)
        {
            _folder = "U-MD3b/" + run;
            foreach (var pair in new[] { "premium_light", "premium_dark", "playful_light", "playful_dark" })
            {
                var parts = pair.Split('_');
                Look(parts[0], parts[1]);
                _suffix = pair == "premium_light" ? "" : "_" + pair;
                using (new CardTestInput.FixedGameViewSize(390, 844))
                {
                    yield return null;
                    yield return Open();
                    yield return Print("sheet-half");
                    yield return Open(Painting, SheetStopRule.Stop.Full);
                    yield return Print("sheet-full");
                    if (pair == "premium_light")
                    {
                        Sheet.Stack.Scroll.scrollOffset = new Vector2(0f, 600f);
                        yield return new WaitForSecondsRealtime(0.5f);
                        yield return Print("sheet-full-scrolled");
                        Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
                        Sheet.SetStop(SheetStopRule.Stop.Peek);
                        yield return CardTestInput.UntilSettled(Sheet, 0.6f);
                        yield return CardTestInput.EffectsDone();
                        yield return Frames(8);
                        yield return Print("sheet-peek");
                    }
                    yield return Reset();
                }
            }
            Look("premium", "light");
            foreach (var f in new (int W, int H, string Name)[] { (844, 390, "phoneland"), (820, 1180, "tablet"), (1180, 820, "tabletland") })
            {
                using (new CardTestInput.FixedGameViewSize(f.W, f.H))
                {
                    _suffix = "_" + f.Name;
                    yield return null;
                    yield return Open();
                    yield return Print("sheet-half");
                    yield return Reset();
                }
            }
            _suffix = "";
            _folder = Folder;
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Formats()
        {
            Look("premium", "light");
            foreach (var f in new (int W, int H, string Name)[] { (844, 390, "phoneland"), (820, 1180, "tablet") })
            {
                using (new CardTestInput.FixedGameViewSize(f.W, f.H))
                {
                    _suffix = "_" + f.Name;
                    yield return null;
                    yield return Open();
                    yield return Print("dc-01-half-card");
                    yield return Chat();
                    yield return Print("dc-04-chat");
                    yield return Reset();
                    yield return OpenPanel();
                    yield return Print("dc-11-main-panel");
                    yield return Reset();
                }
            }
            _suffix = "";
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Hand()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return null;
                for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
                _tour = GuideTourHost.Of(Session);
                _tour.UseOutput(new ManualAudioOutput());
                _tour.Voice.Secrets = () => new MemorySecretStore();
                Assert.IsTrue(AppActions.Current.Run(GuideActions.Show, new ActionContext
                {
                    Host = "main", From = "the guide", Place = Painting,
                    Args = new Dictionary<string, string> { [GuideActions.TargetArg] = "poi:" + Painting + "/b:" + Story, [GuideActions.SaysArg] = Says },
                }), "the show runs");
                for (int n = 0; n < 12; n++)
                {
                    yield return new WaitForSecondsRealtime(0.2f);
                    Log("dc-10", "playing " + _tour.Shows.Playing);
                    yield return Print("dc-10-hand_" + n);
                }
            }
        }
    }
}
