// The card's separators as data: form names, old names read on load.
// The Divider element's Separator and the sections' Divider store a form; an old value (line, azulejo; hairline, ornament, azulejo,
// mosaic, image) reads as its form (an old azulejo or mosaic section keeps its pattern); el_9 paints the symbol.
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;
using TileStories.Tests;

namespace TileStories.Editor.Tests
{
    [Category("Card")]
    public class CardDividerDataTests
    {
        private static ElementKindDefinition Divider => ElementRegistry.Shared.TryGet(BuiltInElements.Divider, out var e) ? e : null;

        [Test]
        public void TheDividerElement_StoresAFormName_OldValuesReadAsTheirForm()
        {
            var field = Divider.Field(BuiltInElements.SeparatorStyle);
            CollectionAssert.AreEqual(TsDivider.Forms, field.Options, "the element offers the five kit forms");
            Assert.AreEqual(TsDivider.Track, field.ChoiceDefault, "a new divider is the base line");
            foreach (string form in TsDivider.Forms)
            {
                Assert.AreEqual(form, field.Current(form), form + ": a form reads as itself");
                Assert.AreEqual(form, DividerNameRule.Element(form));
            }
            Assert.AreEqual(TsDivider.Track, field.Current("line"), "old line: the base line");
            Assert.AreEqual(TsDivider.Symbol, field.Current("azulejo"), "old azulejo ornament: the line with a symbol");
            Assert.AreEqual(TsDivider.Track, DividerNameRule.Element("line"));
            Assert.AreEqual(TsDivider.Symbol, DividerNameRule.Element("azulejo"));
            Assert.AreEqual(TsDivider.Track, DividerNameRule.Element("unknown"), "an unknown value: the default");
            Assert.AreEqual(TsDivider.Track, DividerNameRule.Element(null));
        }

        [Test]
        public void TheSectionsDivider_StoresNoneOrAForm_OldValuesReadAsTheirForm()
        {
            CollectionAssert.AreEqual(new[] { CardOptions.SectionDividerNone }.Concat(TsDivider.Forms), DividerNameRule.SectionForms);
            foreach (string form in DividerNameRule.SectionForms) Assert.AreEqual(form, DividerNameRule.Section(form), form);
            Assert.AreEqual(TsDivider.Track, DividerNameRule.Section(CardOptions.SectionDividerHairline), "hairline: the base line");
            Assert.AreEqual(TsDivider.Symbol, DividerNameRule.Section(CardOptions.SectionDividerOrnament), "ornament: the line with a symbol");
            foreach (string tiles in new[] { CardOptions.SectionDividerAzulejo, CardOptions.SectionDividerMosaic, CardOptions.SectionDividerImage })
                Assert.AreEqual(TsDivider.Tiles, DividerNameRule.Section(tiles), tiles + ": the tile line");
            Assert.AreEqual(CardOptions.SectionDividerNone, DividerNameRule.Section("unknown"));
            Assert.AreEqual(CardOptions.SectionDividerNone, DividerNameRule.Section(null));

            var settings = new CardSectionSettings { divider = CardOptions.SectionDividerMosaic };
            string before = JsonUtility.ToJson(settings);
            Assert.AreEqual(TsDivider.Tiles, SectionStyleRule.Divider(settings), "an old card reads its mosaic as the tile line");
            Assert.AreEqual(before, JsonUtility.ToJson(settings), "reading wrote nothing back");
        }

        [Test]
        public void AnOldAzulejoOrMosaicSection_KeepsItsPattern_TheNewTileLineTakesTheLooks()
        {
            foreach (var (stored, pattern) in new[]
            {
                (CardOptions.SectionDividerAzulejo, TsDivider.TileRow), (CardOptions.SectionDividerMosaic, TsDivider.Mosaic),
                (CardOptions.SectionDividerImage, null), (TsDivider.Tiles, null), (CardOptions.SectionDividerHairline, null),
            })
            {
                Assert.AreEqual(pattern, DividerNameRule.SectionPattern(stored), stored);
                var style = SectionStyleRule.Of(new CardSectionSettings { divider = stored, start = CardOptions.SectionStartFade }, 2, 2, "");
                Assert.AreEqual(pattern, style.DividerPattern, stored + ": the section's line keeps its old pattern (null: the look's pick or the Divider Image)");
                var line = new TsDivider(TsDivider.Tiles) { Pattern = style.DividerPattern };
                Assert.AreEqual(pattern ?? TsDivider.TileRow, line.PatternNow, stored + ": what the line draws");
            }
            Assert.IsNull(SectionStyleRule.Of(new CardSectionSettings { divider = CardOptions.SectionDividerMosaic, start = CardOptions.SectionStartFade }, 0, 0, "").DividerPattern,
                "no divider before the first section, so no pattern");
        }

        [Test]
        public void ThePaintingsEl9_AnOldAzulejo_PaintsTheSymbolLine_AndKeepsItsStoredValue()
        {
            var config = TestWall.Load();
            string original = JsonUtility.ToJson(config, prettyPrint: true);
            var rows = (from poi in config.pois
                        from block in poi.card.blocks
                        from item in block.fields.SelectMany(f => f.items ?? new System.Collections.Generic.List<BlockItemData>())
                        let row = new ElementRow(item)
                        where row.Kind == BuiltInElements.Divider && row.Value(BuiltInElements.SeparatorStyle) == "azulejo"
                        select row).ToList();
            Assert.IsNotEmpty(rows, "precondition: the shipped story holds an old azulejo divider (the Painting's el_9)");

            var context = new ElementBindContext { Element = Divider, FamilyToken = "--ts-family-about" };
            foreach (var row in rows)
            {
                Assert.AreEqual(TsDivider.Symbol, context.StyleOf(BuiltInElements.SeparatorStyle, row), row.Id + ": read as the symbol line");
                var divider = new DividerElement();
                divider.Bind(row, context);
                Assert.AreEqual(TsDivider.Symbol, divider.Form, row.Id + ": the card paints TsDivider's symbol form");
                Assert.AreEqual("--ts-family-about", divider.Line.Ink, row.Id + ": in the block's family colour");
                Assert.AreEqual("azulejo", row.Value(BuiltInElements.SeparatorStyle), row.Id + ": the stored value stays");
            }
            Assert.AreEqual(original, JsonUtility.ToJson(config, prettyPrint: true), "reading and painting wrote nothing into the config");
        }
    }
}
