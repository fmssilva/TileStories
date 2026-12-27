// The hero's measuring instrument (_3.3 P4.4a), run on demand.
// The Lamp and The Painting, two languages: the sheet's stops, the pinned header, the head's title and the hero's frame, noted per case;
// Peek, Half and Full rendered, cropped to the sheet.
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.Wall;
using TileStories.Services;
using System.Linq;

namespace TileStories.Tests
{
    [Category("Card")]
    [MeasuringOnly(LookMeasure.Hero)]
    public class HeroMeasureSceneTests : SearchSceneFixture
    {
        private static readonly string[] Pois = { "lamp", "painting" };
        private static readonly string[] Languages = { "en", "pt" };

        [UnityTest]
        public IEnumerator TheCard_AtPeekHalfAndFull([ValueSource(nameof(Pois))] string poi, [ValueSource(nameof(Languages))] string language)
        {
            string phase = LookMeasure.RequirePhase(LookMeasure.Hero);
            Session.Config.langs = WallLanguageRule.Of(language, language == "en" ? "pt" : "en");
            SelectionEventBus.Select(poi);
            yield return CardTestInput.Settle();
            var sheet = Card.Sheet;
            Assert.IsTrue(sheet.IsOpen, "precondition: " + poi + "'s card is open");
            var hero = sheet.Stack.HeaderView;
            var realClock = hero.Clock;
            hero.Clock = () => 0f;
            CardTestInput.HoldTheWallStill(sheet);

            sheet.SetStop(SheetStopRule.Stop.Half);
            yield return CardTestInput.Settle();
            var title = sheet.Head.Title;
            Assert.IsNotNull(title, "precondition: the card has its title");
            var heroPart = hero.HeroPart;
            var stops = sheet.Stops;
            LookMeasure.Note(LookMeasure.Hero, phase, $"{poi} {language}: stops peek {stops.Peek:0.0} half {stops.Half:0.0} full {stops.Full:0.0}; " +
                $"header (at Half) {sheet.Stack.HeaderSlot.layout.height:0.0}; title {title.layout.height:0.0}; hero " +
                (heroPart.panel != null ? $"{heroPart.layout.width:0.0} x {heroPart.layout.height:0.0}" : "none") +
                $"; viewport at Half {sheet.Stack.Scroll.contentViewport.layout.height:0.0}; footer shown {sheet.Chrome.BottomShown}, strip shown {sheet.Chrome.TopShown}");

            foreach (var stop in new[] { SheetStopRule.Stop.Peek, SheetStopRule.Stop.Half, SheetStopRule.Stop.Full })
            {
                sheet.SetStop(stop);
                yield return CardTestInput.Settle();
                yield return LookMeasure.Render(LookMeasure.Hero, phase, $"card_{poi}_{language}_{stop.ToString().ToLowerInvariant()}", sheet.Root);
            }
            hero.Clock = realClock;
        }
    }
}
