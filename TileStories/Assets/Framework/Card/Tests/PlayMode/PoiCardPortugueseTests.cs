// The Lamp's card in Portuguese: its font draws every letter.
// The real LivingRoomScene: each non-ASCII letter of a visible text is asked of the font that draws it (a missing glyph shows as an empty box).
// Print walk: the rich text, the feedback and the poll scrolled to the top and captured to be read.
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.Find;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Card")]
    public class PoiCardPortugueseTests : SearchSceneFixture
    {
        private PoiCardSheetView Sheet => Card.Sheet;

        private IEnumerator OpenFullInPortuguese(string poiId)
        {
            Session.Config.langs = WallLanguageRule.Of("pt", "en");
            SelectionEventBus.Select(poiId);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Card.Sheet);
        }

        [UnityTest]
        public IEnumerator TheLampInPortuguese_EveryAccentedLetterItShows_IsDrawnByTheCardsFont()
        {
            Card.State = new CardLocalState(new MemoryCardStateStore(), FindHost.Of(Session).SearchConfig.wall_id);
            yield return OpenFullInPortuguese("lamp");
            var texts = Sheet.Root.Query<TextElement>().ToList().Where(t => !string.IsNullOrEmpty(t.text)).ToList();
            Assert.Greater(texts.Count, 100, "precondition: the whole Lamp card is bound and holds many texts");

            var missing = new List<string>();
            var seen = new SortedSet<char>();
            foreach (var element in texts)
                foreach (char c in element.text.Where(ch => ch > 127).Distinct())
                {
                    seen.Add(c);
                    var verdict = FontDraws(element, c);
                    Assert.IsNotNull(verdict, "a font could be resolved for \"" + element.text + "\": font=" + element.resolvedStyle.unityFont + " asset=" + element.resolvedStyle.unityFontDefinition.fontAsset + " def.font=" + element.resolvedStyle.unityFontDefinition.font + " (the check is not vacuous)");
                    if (verdict == false) missing.Add(c + " (U+" + ((int)c).ToString("X4") + ") in \"" + element.text + "\"");
                }
            foreach (char needed in "çãéíóúáàêõÚ")
                Assert.Contains(needed, seen.ToList(), "the Lamp's Portuguese uses " + needed + " somewhere");
            CollectionAssert.IsEmpty(missing, "letters the card's font cannot draw");
            Debug.Log("[Card] Portuguese letters on the Lamp card: " + new string(seen.ToArray()));
        }

        [UnityTest, Explicit("print walk")]
        public IEnumerator TheLampInPortuguese_RichTextFeedbackAndPoll_AreCapturedToBeRead()
        {
            Card.State = new CardLocalState(new MemoryCardStateStore(), FindHost.Of(Session).SearchConfig.wall_id);
            yield return OpenFullInPortuguese("lamp");
            foreach (var (view, name) in new (IBlockView, string)[]
            {
                (Sheet.Stack.BoundViews.OfType<RichTextBlockView>().First(), "Lamp_PT_RichText"),
                (Sheet.Stack.BoundViews.OfType<FeedbackBlockView>().First(), "Lamp_PT_Feedback"),
                (Sheet.Stack.BoundViews.OfType<PollBlockView>().First(), "Lamp_PT_Poll"),
            })
            {
                Sheet.Stack.Scroll.ScrollTo(Sheet.Stack.SlotOf(view));
                yield return CardTestInput.Settle(0.2f);
                yield return Capture(name);
            }
        }

        private static bool? FontDraws(TextElement element, char c)
        {
            var definition = element.resolvedStyle.unityFontDefinition;
            if (definition.fontAsset != null) return definition.fontAsset.HasCharacter(c, true);
            if (definition.font != null) return definition.font.HasCharacter(c);
            return null;
        }
    }
}
