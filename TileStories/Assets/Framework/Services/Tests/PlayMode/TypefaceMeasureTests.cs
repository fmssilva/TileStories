// The measuring instrument of a look change: before and after.
// Runs only while TestEvidence/<domain>/MEASURING names the phase; each phase writes its renders and measures.txt;
// the gallery and the real card on the wall, cropped to the sheet (LookMeasure).
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace TileStories.Tests
{
    [System.AttributeUsage(System.AttributeTargets.Class | System.AttributeTargets.Method)]
    internal sealed class MeasuringOnlyAttribute : NUnitAttribute, NUnit.Framework.Interfaces.IApplyToTest
    {
        private readonly string _domain;

        public MeasuringOnlyAttribute(string domain) { _domain = domain; }

        public void ApplyToTest(NUnit.Framework.Internal.Test test)
        {
            if (test.RunState == NUnit.Framework.Interfaces.RunState.NotRunnable || TestEvidence.IsOn(_domain, "MEASURING")) return;
            test.RunState = NUnit.Framework.Interfaces.RunState.Ignored;
            test.Properties.Set(NUnit.Framework.Internal.PropertyNames.SkipReason,
                "A measurement: write the phase into TestEvidence/" + _domain + "/MEASURING to run it (LookMeasure)");
        }
    }

    internal static class LookMeasure
    {
        public const string Typeface = "Typeface";
        public const string Hero = "Hero";
        public const string Palette = "Palette";
        private const int Gap = 8;

        public static string ActiveLook => File.Exists(Path.Combine(TestEvidence.Root, Palette, "MEASURING")) ? Palette : Typeface;

        public static string RequirePhase(string domain)
        {
            string switchFile = Path.Combine(TestEvidence.Root, domain, "MEASURING");
            if (!File.Exists(switchFile))
                Assert.Ignore("A measurement: write the phase into TestEvidence/" + domain + "/MEASURING to run it (LookMeasure)");
            string phase = File.ReadAllText(switchFile).Trim();
            var phases = domain == Palette ? new[] { "before", "light", "dark" } : new[] { "before", "after" };
            Assert.Contains(phase, phases, "TestEvidence/" + domain + "/MEASURING names the phase: " + string.Join(" / ", phases));
            return phase;
        }

        public static IEnumerator Render(string domain, string phase, string name, VisualElement cropTo = null)
        {
            Texture2D render = null;
            yield return ThemePixelSet.GrabStill(name, cropTo, r => render = r);
            try
            {
                File.WriteAllBytes(TestEvidence.PathFor(domain + "/" + phase, name + ".png"), render.EncodeToPNG());
                string before = Path.Combine(TestEvidence.Root, domain, "before", name + ".png");
                if (phase != "before" && File.Exists(before)) WriteSideBySide(domain, before, render, phase == "after" ? name : phase + "_" + name);
            }
            finally { Object.Destroy(render); }
        }

        public static void FreezeHero(PoiCardSheetView sheet)
        {
            var header = sheet.Stack.HeaderView;
            if (header != null) header.Clock = () => 0f;
            CardTestInput.HoldTheWallStill(sheet);
            if (ActiveLook == Palette)
            {
                string phase = File.ReadAllText(Path.Combine(TestEvidence.Root, Palette, "MEASURING")).Trim();
                if (phase != "before") ThemeController.SetMode(phase);
            }
        }

        public static void Note(string domain, string phase, string line)
        {
            File.AppendAllText(TestEvidence.PathFor(domain + "/" + phase, "measures.txt"), line + "\n");
            Debug.Log("[" + domain + "] " + phase + ": " + line);
        }

        private static void WriteSideBySide(string domain, string beforePath, Texture2D after, string name)
        {
            var before = new Texture2D(2, 2);
            try
            {
                Assert.IsTrue(before.LoadImage(File.ReadAllBytes(beforePath)), name + ": the before render loads");
                int w = before.width + Gap + after.width, h = Mathf.Max(before.height, after.height);
                var sheet = new Texture2D(w, h, TextureFormat.RGBA32, false);
                var fill = Enumerable.Repeat((Color32)Color.magenta, w * h).ToArray();
                sheet.SetPixels32(fill);
                sheet.SetPixels(0, h - before.height, before.width, before.height, before.GetPixels());
                sheet.SetPixels(before.width + Gap, h - after.height, after.width, after.height, after.GetPixels());
                sheet.Apply();
                File.WriteAllBytes(TestEvidence.PathFor(domain + "/compare", name + ".png"), sheet.EncodeToPNG());
                Object.Destroy(sheet);
            }
            finally { Object.Destroy(before); }
        }
    }

    [Category("Services")]
    public class TypefaceMeasureGalleryTests
    {
        private const string ScenePath = FrameworkPaths.CardNavGalleryScene;
        private CardNavGalleryHarness _harness;
        private string _phase;

        private static readonly string[] BlockEntries =
        {
            "header_image_parallax_short_half", "rich_text_drop_cap_long", "status_ring_tokens", "gallery_carousel_short",
            "knowledge_check_multiple_choice_short", "audio_guide_player_short",
        };

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            _phase = LookMeasure.RequirePhase(LookMeasure.ActiveLook);
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
#else
            Assert.Ignore("Needs the Editor to load the gallery scene by path.");
#endif
            for (int i = 0; i < 60 && _harness == null; i++)
            {
                _harness = Object.FindFirstObjectByType<CardNavGalleryHarness>();
                yield return null;
            }
            Assert.IsNotNull(_harness, "the navigation gallery scene holds CardNavGalleryHarness");
            _harness.Gallery.AutoAdvanceAudio = false;
            _harness.Gallery.AutoAdvanceVideo = false;
            LookMeasure.FreezeHero(_harness.Gallery.Sheet);
            yield return null;
        }

        [UnityTest]
        public IEnumerator BlockLooks([ValueSource(nameof(BlockEntries))] string name)
        {
            int index = CardGalleryDefinitions.All.ToList().FindIndex(e => e.Name == name);
            Assert.GreaterOrEqual(index, 0, "precondition: the gallery defines " + name);
            _harness.Gallery.Show(index);
            LookMeasure.FreezeHero(_harness.Gallery.Sheet);
            yield return CardTestInput.Settle();
            yield return LookMeasure.Render(LookMeasure.ActiveLook, _phase, "block_" + name);
        }

        [UnityTest]
        public IEnumerator ABlockUnderGlare()
        {
            _harness.Gallery.Show(CardGalleryDefinitions.All.ToList().FindIndex(e => e.Name == "rich_text_drop_cap_long"));
            yield return CardTestInput.Settle();
            var root = _harness.Gallery.Sheet.Root.panel.visualTree;
            var glare = new VisualElement { pickingMode = PickingMode.Ignore };
            glare.style.position = Position.Absolute;
            glare.style.left = 0; glare.style.top = 0; glare.style.right = 0; glare.style.bottom = 0;
            glare.style.backgroundColor = Color.white;
            glare.style.opacity = 0.35f;
            root.Add(glare);
            try { yield return LookMeasure.Render(LookMeasure.ActiveLook, _phase, "glare_rich_text_drop_cap_long"); }
            finally { glare.RemoveFromHierarchy(); }
        }

        [UnityTest]
        public IEnumerator TheFullView()
        {
            _harness.Show(CardNavGalleryDefinitions.All.ToList().FindIndex(e => e.Name == "Nav_text_tabs_big"));
            yield return CardTestInput.Settle();
            var sheet = _harness.Gallery.Sheet;
            sheet.OpenFullView(sheet.Nav.Model.Sections[0].Targets[0]);
            yield return CardTestInput.Settle();
            Assert.IsTrue(sheet.FullView.IsOpen, "precondition: the full view opened");
            yield return LookMeasure.Render(LookMeasure.ActiveLook, _phase, "full_view");
        }
    }

    [Category("Services")]
    public class TypefaceMeasureSceneTests : SearchSceneFixture
    {
        private static readonly string[] Pois = { "lamp", "painting" };
        private static readonly string[] Languages = { "en", "pt" };

        [UnityTest]
        public IEnumerator TheCard_AtPeekHalfAndFull([ValueSource(nameof(Pois))] string poi, [ValueSource(nameof(Languages))] string language)
        {
            string phase = LookMeasure.RequirePhase(LookMeasure.ActiveLook);
            Session.Config.langs = WallLanguageRule.Of(language, language == "en" ? "pt" : "en");
            SelectionEventBus.Select(poi);
            yield return CardTestInput.Settle();
            var sheet = Card.Sheet;
            Assert.IsTrue(sheet.IsOpen, "precondition: " + poi + "'s card is open");
            LookMeasure.FreezeHero(sheet);

            sheet.SetStop(SheetStopRule.Stop.Half);
            yield return CardTestInput.Settle();
            var header = sheet.Stack.HeaderSlot;
            var title = sheet.Head.Title;
            Assert.IsNotNull(title, "precondition: the card has its title");
            var stops = sheet.Stops;
            LookMeasure.Note(LookMeasure.ActiveLook, phase, $"{poi} {language}: stops peek {stops.Peek:0.0} half {stops.Half:0.0} full {stops.Full:0.0}; " +
                $"header (expanded, at Half) {header.layout.height:0.0}; peek part {sheet.Stack.PeekPart.layout.height:0.0}; title {title.layout.height:0.0}");

            foreach (var stop in new[] { SheetStopRule.Stop.Peek, SheetStopRule.Stop.Half, SheetStopRule.Stop.Full })
            {
                sheet.SetStop(stop);
                yield return CardTestInput.Settle();
                yield return LookMeasure.Render(LookMeasure.ActiveLook, phase, $"card_{poi}_{language}_{stop.ToString().ToLowerInvariant()}", sheet.Root);
            }
        }
    }
}
