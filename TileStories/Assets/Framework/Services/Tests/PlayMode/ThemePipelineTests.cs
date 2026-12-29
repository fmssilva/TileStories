using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    // The theme pipeline end to end on the REAL wall scene (_3.3 P4.1, R12.1): the theme asset -> the generated stylesheet -> the shared
    // PanelSettings' theme (TileStoriesTheme.tss) -> every screen's marked root -> what the card paints, and C# (ThemeResolver) reading
    // the SAME values the panel resolved. The composition test of 40-testing 4.2.1: each piece has its own tests, this one proves they meet.
    [Category("Services")]
    [Category("Core")]
    public class ThemePipelineTests : SearchSceneFixture
    {
        private static ThemeAsset Theme => ThemeController.Load(ThemeController.DefaultThemeKey);

        private static Color32 ThemeColour(string token)
        {
            Assert.IsTrue(Theme.ResolverFor(Theme.DefaultMode).TryColour(token, out var colour), "precondition: the theme holds " + token);
            return colour;
        }

        private static void AssertPaints(Color painted, string token, string what) =>
            Assert.AreEqual(ThemeColour(token), (Color32)painted, what + " paints " + token + " (the theme's value)");

        [UnityTest]
        public IEnumerator EveryScreenOnTheSharedPanel_IsMarkedWithTheTheme_AndThePanelReadsTheTileStoriesTheme()
        {
            yield return null;
            var documents = Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None);
            Assert.GreaterOrEqual(documents.Length, 3, "precondition: the wall scene's screens (card, search, zoom) are UIDocuments");
            foreach (var document in documents)
            {
                Assert.AreEqual("TileStoriesTheme", document.panelSettings.themeStyleSheet.name, document.name + ": the panel's theme imports the generated one");
                var root = document.rootVisualElement;
                Assert.IsTrue(root.ClassListContains(ThemeController.AppClass), document.name + ": its root is marked ts-app");
                Assert.IsTrue(root.ClassListContains(ThemeController.ThemeClassPrefix + Theme.Key), document.name + ": ...with the default theme");
                Assert.IsTrue(root.ClassListContains(ThemeController.ModeClassPrefix + Theme.DefaultMode), document.name + ": ...in its default mode");
            }
        }

        [UnityTest]
        public IEnumerator EveryThemeColour_ThePanelResolves_IsTheColourCSharpReads()
        {
            yield return Select("lamp");
            var root = Card.GetComponent<UIDocument>().rootVisualElement;
            var colours = Theme.Mode(Theme.DefaultMode).tokens.colours;
            Assert.Greater(colours.Count, 30, "precondition: the theme's colours");
            Assert.IsTrue(ThemeController.TryResolverFor(root, out var look), "precondition: the marked root's look resolves");
            foreach (var token in colours)
            {
                Assert.IsTrue(root.customStyle.TryGetValue(new CustomStyleProperty<Color>(token.name), out var resolved),
                    token.name + ": the panel resolves it on the marked root (the generated rule reached the panel through TileStoriesTheme.tss)");
                Assert.IsTrue(look.TryColour(token.name, out var asset), token.name + ": the asset's look holds it");
                Assert.AreEqual((Color32)asset, (Color32)resolved, token.name + ": the stylesheet and C# hold the same colour");
                Assert.AreEqual(asset.a, resolved.a, 1e-6f, token.name + ": the same alpha");
                Assert.IsTrue(CardTokenColours.TryResolve(Card.Sheet.Root, token.name, out var read), token.name + ": C# reads it from the card");
                Assert.AreEqual(asset, read, token.name + ": C# reads the asset's value");
            }
        }

        [UnityTest]
        public IEnumerator TheCardsRoots_ReadTheirNumbersFromTheTheme_AndPaintWithTheThemesByInheritance()
        {
            Card.PeekIsTheMini = false;
            yield return Select("lamp");
            var sheet = Card.Sheet;
            Assert.IsFalse(sheet.Root.customStyle.TryGetValue(new CustomStyleProperty<float>("--ts-cmp-card-sheet-top-gap"), out _),
                "the sheet declares no number of its own (no CardTokens.uss)");
            Assert.IsTrue(CardTokenColours.TryNumber(sheet.Root, "--ts-cmp-card-sheet-top-gap", out float gap), "C# reads the card's numbers from the theme");
            Assert.AreEqual(CardTestInput.TokenPx("--ts-cmp-card-sheet-top-gap"), gap, "...with the theme's value");
            Assert.IsFalse(sheet.Root.customStyle.TryGetValue(new CustomStyleProperty<Color>("--ts-surface"), out _),
                "the sheet no longer declares a theme colour itself (it would hide the theme's modes)");

            AssertPaints(sheet.Root.resolvedStyle.backgroundColor, "--ts-clear", "the sheet");
            AssertPaints(sheet.Stack.HeaderSlot.resolvedStyle.backgroundColor, "--ts-clear", "the title bar");
            var barFace = sheet.Slots.Bar.Drawing.Body.Q<TsVolume>();
            Assert.IsTrue(barFace != null && barFace.FaceColour.a > 0f, "the Navigation Bar's body is a kit surface that paints its own face (U-CL KIT-U4A 4cd4a6ea3: --ts-cmp-navbar-body raised n1; no C# fill)");
            Assert.IsTrue(CardTokenColours.TryResolve(sheet.Root, "--ts-glass-sheet", out var paper), "precondition: the card's theme holds --ts-glass-sheet");
            Assert.AreEqual((Color32)paper, (Color32)sheet.Stack.Scroll.resolvedStyle.backgroundColor, "the stack between blocks paints --ts-glass-sheet as the card's style resolves it (DC-10)");
            Assert.IsTrue(MiniProbe.Of(Card).Root.ClassListContains("ts-panel--glass"), "the Mini is the kit's glass panel (the kit's own paints are ComponentKitViewTests')");
            AssertPaints(sheet.Overlay.Scrim.resolvedStyle.backgroundColor, "--ts-scrim", "the menu layer's scrim");
            AssertPaints(sheet.Takeover.Root.resolvedStyle.backgroundColor, "--ts-sheet-open", "the full view, the kit's paper page (TsScrollPage.Over, TsScreen.PaperForm)");
            Assert.AreEqual(CardTestInput.TokenPx("--ts-line-width"), sheet.Root.resolvedStyle.borderTopWidth, 0.01f, "the sheet's top edge is the theme's --ts-line-width");
            Assert.AreEqual(CardTestInput.TokenPx("--ts-radius-l"), sheet.Root.resolvedStyle.borderTopLeftRadius, 0.01f, "its corners are the theme's --ts-radius-l");
            foreach (var root in new[] { sheet.Root, MiniProbe.Of(Card).Root, sheet.Overlay.Root, sheet.Floating.Root, sheet.Takeover.Root })
                Assert.IsTrue(ThemeController.TryResolverFor(root, out _), root.name + ": sits under the marked root (C# finds its theme)");
        }

        private IEnumerator Select(string poiId)
        {
            SelectionEventBus.Select(poiId);
            yield return CardTestInput.Settle();
            Assert.IsTrue(Card.Sheet.IsOpen, "precondition: " + poiId + "'s card is open");
        }
    }
}
