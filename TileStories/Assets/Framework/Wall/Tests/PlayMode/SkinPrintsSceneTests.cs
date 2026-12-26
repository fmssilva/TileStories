// The skin's option prints on LivingRoom, staged like their mockups.
// U-WC2-7b: the open world looks the flat wall shows (frame A as FINAL.png, edge, squeeze, see-through) on the mockups' wall photo (SkinDemo: the item page in the world, the part framed on the free area) walked by SkinPrintWalk; the ghost prints on Panorama (SkinArPrintsSceneTests: the flat wall strips depth); the decided parts on the flat wall too; Playful light's About card (today, darker ink, stronger tint), each with its measured text contrast against the backdrop printed without text (.note.txt); the lost wall printed last in every look (its demo leaves the wall-lost notice up).
// Prints (Explicit) → TestEvidence/rounds/U-WC2-7b/raw; tools/sheet.py --skin makes the sheets.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;
using Object = UnityEngine.Object;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class SkinPrintsSceneTests : SearchSceneFixture
    {
        private static readonly (string theme, string mode)[] Looks = SkinPrintWalk.Looks;
        public static readonly string[] Flat = { "frame", "edge", "squeeze", "see" };

        public static readonly string[] Decided = { "d1_phone_aid", "d2_light_ellipse", "d2_light_rim", "d3_carried", "d5_figure_pill", "d6_lost", "d7_inert", "d14_controls" };
        
        private SkinPrintWalk _walk;
        private List<string> _written => Walk.Written;
        private SkinPrintWalk Walk => _walk ??= new SkinPrintWalk(() => Session, Reset, FlatWall);
        private readonly List<GameObject> _hidden = new();
        private Pose _camera;
        private float _fov;

        private WorldLayer Layer => WorldLayer.Of(Session);
        private string Place => WorldStatesDemo.PlaceOf(Session, SkinDemo.Painting);

        [UnitySetUp]
        public IEnumerator KeepState()
        {
            _camera = new Pose(Camera.main.transform.position, Camera.main.transform.rotation);
            _fov = Camera.main.fieldOfView;
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            yield return Reset();
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            foreach (var g in _hidden) if (g != null) g.SetActive(true);
            _hidden.Clear();
            SelectionEventBus.Clear();
            yield return null;
        }

        private IEnumerator Reset()
        {
            if (Session != null)
            {
                SkinDemo.Close(Session);
                WorldStatesDemo.Reset(Session);
                OnTapHost.Of(Session).Close(false);
                WallArSessionHost.Of(Session).ShowFlat(false);
            }
            for (int i = 0; i < 3; i++) yield return null;
            if (Camera.main != null)
            {
                Camera.main.transform.SetPositionAndRotation(_camera.position, _camera.rotation);
                Camera.main.fieldOfView = _fov;
            }
            for (int i = 0; i < 2; i++) yield return null;
        }

        private IEnumerator FlatWall()
        {
            AppScreensSettings screens = null;
            var read = Session.Documents.Read(AppShellRegistrations.Screens, r => screens = r);
            while (read.MoveNext()) yield return read.Current;
            WallArSessionHost.Of(Session).ShowFlat(true, AppLaunchHost.Picture(Session, screens));
            yield return SkinPrintWalk.Until(() => Camera.main != null && Camera.main.orthographic, 3f);
            Assert.IsTrue(Camera.main.orthographic, "the flat wall's camera");
            for (int i = 0; i < 3; i++) yield return null;
        }

        private static Rect PxOf(Rect pt)
        {
            var f = ScreenFrame.Of(Camera.main);
            Vector2 a = f.ToPx(new Vector2(pt.xMin - 8f, pt.yMax + 8f)), b = f.ToPx(new Vector2(pt.xMax + 8f, pt.yMin - 8f));
            return Rect.MinMaxRect(a.x, a.y, b.x, b.y);
        }

        private IEnumerator Toward(string light, string file)
        {
            yield return Reset();
            yield return FlatWall();
            WorldStatesDemo.Look(Session, Layer.Place(Place), Place, DemoView.Front, widthM: 0.7f);
            yield return Wait(0.3f);
            var far = WorldStatesDemo.FarOff(Session);
            Assert.IsNotNull(far, "precondition: a place off screen");
            Layer.Chosen.Show(far.PoiId, () => ChosenPlaceGuide.MarkerBox(far));
            HelperHandle live = null;
            yield return SkinPrintWalk.Until(() => (live = Helpers.Live.FirstOrDefault(h => !h.Disposed && h.Kind == HelperKind.Toward && h.Owner is ChosenPlaceGuide)) != null
                && live.Part<EdgeIndicatorView>() != null && live.Part<EdgeIndicatorView>().Side != EdgeSide.None);
            Assert.IsNotNull(live, file + ": Toward shown");
            live.EdgeLight = light;
            yield return Walk.Print(file, 1f, null, false);
            Layer.Chosen.Clear();
        }

        private IEnumerator Decide(string what, string look)
        {
            yield return Reset();
            if (!what.StartsWith("d2_")) yield return FlatWall();
            string file = what + "__" + look;
            string place = Place;
            switch (what)
            {
                case "d1_phone_aid":
                {
                    var laid = WorldStatesDemo.Placing(Session, place);
                    WorldStatesDemo.Look(Session, Layer.Place(place), place, DemoView.Front, widthM: 0.7f);
                    yield return SkinPrintWalk.Until(() => laid == null || laid.IsSnapped, 5f);
                    Assert.IsTrue(WorldStatesDemo.TurnAway(Session, true), "the phone turned off the place");
                    yield return Walk.Print(file, 1.5f, null, false);
                    WorldStatesDemo.TurnAway(Session, false);
                    break;
                }
                case "d2_light_ellipse": yield return Toward(HelperLookRule.Ellipse, file); break;
                case "d2_light_rim": yield return Toward(HelperLookRule.Rim, file); break;
                case "d3_carried":
                    WorldStatesDemo.Show(Session, PlaceState.Placing, place);
                    yield return Walk.Print(file, 0.6f, null, false);
                    break;
                case "d5_figure_pill":
                    WorldStatesDemo.Walk(Session, WorldStatesDemo.VisitorStep.Left, place);
                    yield return SkinPrintWalk.Until(() => Layer.Standing.Lead?.View.Figure != null && Layer.Standing.Lead.View.Figure.Drawn, 5f);
                    yield return Walk.Print(file, 0.8f, null, false);
                    break;
                case "d6_lost":
                    WorldStatesDemo.OffWall(Session, WorldStatesDemo.OffWallStage.Start, place);
                    yield return Wait(0.6f);
                    WorldStatesDemo.OffWall(Session, WorldStatesDemo.OffWallStage.Lost, place);
                    yield return Walk.Print(file, 1.5f, null, false);
                    WorldStatesDemo.OffWall(Session, WorldStatesDemo.OffWallStage.Away, place);
                    break;
                case "d7_inert":
                {
                    var laid = WorldStatesDemo.Placing(Session, place);
                    WorldStatesDemo.Look(Session, Layer.Place(place), place, DemoView.Front, widthM: 0.7f);
                    yield return SkinPrintWalk.Until(() => laid == null || laid.IsSnapped, 5f);
                    yield return Wait(0.6f);
                    laid?.FoldBar(false);
                    using (Layer.Hold())
                    {
                        Assert.IsTrue(Layer.Inert, "the layer inert");
                        yield return Walk.Print(file, 0.6f, null, false);
                    }
                    break;
                }
                case "d14_controls":
                {
                    var piece = WorldStatesDemo.Handling(Session, DemoView.Front, false, place);
                    yield return SkinPrintWalk.Until(() => piece == null || piece.IsSnapped, 5f);
                    piece?.CloseGizmo();
                    piece?.OpenBar();
                    yield return Walk.Print(file, 0.8f, null, false);
                    break;
                }
            }
        }

        [UnityTest, Explicit("prints"), Timeout(2400000)]
        public IEnumerator Prints_TheSkinSheet_FourLooks_TodayAndTheOptions() => Walk.Prints(Flat);

        [UnityTest, Explicit("prints"), Timeout(900000)]
        public IEnumerator Prints_OnePart([Values("frame", "edge", "squeeze", "see")] string part) => Walk.Prints(part);

        [UnityTest, Explicit("prints"), Timeout(900000)]
        public IEnumerator Prints_TheDecidedParts_FourLooks()
        {
            _written.Clear();
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return Wait(0.3f);
                foreach (bool lost in new[] { false, true })
                    foreach (var (theme, mode) in Looks)
                    {
                        ThemeController.SetTheme(theme);
                        ThemeController.SetMode(mode);
                        foreach (string what in Decided.Where(d => (d == "d6_lost") == lost)) yield return Decide(what, theme + "_" + mode);
                    }
            }
            Assert.AreEqual(Looks.Length * Decided.Length, _written.Count, string.Join(" ", _written));
        }

        public static readonly string[] Contrast = { "today", "ink", "tint" };
        public const float InkDarker = 0.6f, TintMore = 0.55f;

        [UnityTest, Explicit("prints"), Timeout(300000)]
        public IEnumerator Prints_PlayfulLight_TheAboutCardsContrast()
        {
            _written.Clear();
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                ThemeController.SetTheme("playful");
                ThemeController.SetMode("light");
                foreach (string option in Contrast)
                {
                    yield return Reset();
                    yield return FlatWall();
                    WorldStatesDemo.Handling(Session, DemoView.Front, false, Place);
                    yield return Wait(1.2f);
                    var card = WorldStatesDemo.DemoDock;
                    Assert.IsNotNull(card, "the About card");
                    if (option == "ink")
                        foreach (var text in card.Query<TextElement>().ToList()) text.style.color = Color.Lerp(text.resolvedStyle.color, Color.black, InkDarker);
                    if (option == "tint")
                    {
                        Color tint = default;
                        Assert.IsTrue(ThemeController.TryResolverFor(card, out var theme) && theme.TryColour("--ts-surf-glass-tint", out tint), "the look's glass tint");
                        tint.a = TintMore;
                        var veil = new VisualElement { name = "skin-tint-trial", pickingMode = PickingMode.Ignore };
                        veil.style.position = Position.Absolute;
                        veil.style.left = veil.style.right = veil.style.top = veil.style.bottom = 0f;
                        veil.style.backgroundColor = tint;
                        card.Insert(0, veil);
                    }
                    yield return null;
                    var box = card.worldBound;
                    yield return SkinPrintWalk.Wait(0.4f);
                    float ratio = 0f;
                    yield return SkinPrintWalk.Contrast(card, r => ratio = r);
                    yield return Walk.Print("contrast_" + option + "__playful_light", 0.2f, () => (PxOf(box), null), false, _ => ratio.ToString("F1") + ":1");
                    card.Q("skin-tint-trial")?.RemoveFromHierarchy();
                }
            }
            Assert.AreEqual(Contrast.Length, _written.Count, string.Join(" ", _written));
        }
    }
}
