// The card's icon words: TsIcons functions, saved words kept, slots drawn.
using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Card;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Card")]
    public class CardIconKeysTests
    {
        private static readonly Dictionary<string, string> Saved = new()
        {
            ["show_on_wall"] = TsIcons.OnTheWall, ["time"] = TsIcons.Time, ["access"] = TsIcons.Accessibility, ["location"] = TsIcons.Visit,
            ["info"] = TsIcons.About, ["ticket"] = TsIcons.Tickets, ["light"] = TsIcons.Light, ["open_block"] = TsIcons.JumpTo,
            ["picture"] = TsIcons.Media, ["listen"] = TsIcons.Listen, ["book"] = TsIcons.Story, ["play"] = TsIcons.Games,
            ["people"] = TsIcons.Community, ["sources"] = TsIcons.Sources, ["more"] = TsIcons.More, ["menu"] = TsIcons.Read,
            ["grid"] = TsIcons.Grid, ["split"] = TsIcons.Compare, ["zoom"] = TsIcons.Search, ["cube"] = TsIcons.Model3d,
            ["panorama"] = TsIcons.View360, ["video"] = TsIcons.Video, ["timeline"] = TsIcons.Timeline, ["chat"] = TsIcons.Chat,
            ["chart"] = TsIcons.Chart, ["star"] = TsIcons.Rating, ["animate"] = TsIcons.Animate,
        };

        private static readonly Dictionary<string, string> DrawnAsBefore = new()
        {
            ["time"] = "clock", ["access"] = "access", ["ticket"] = "ticket", ["light"] = "sun", ["open_block"] = "jumpTo", ["menu"] = "lines",
            ["grid"] = "grid", ["timeline"] = "timeline", ["chat"] = "chat", ["chart"] = "chart", ["star"] = "star",
        };

        [Test]
        public void EveryWord_IsARegisterFunction_NeverADrawingName()
        {
            foreach (string word in CardIconKeys.All)
            {
                string fn = CardIconKeys.KitKeyOf(word);
                Assert.IsTrue(TsIcons.IsFunction(fn), word + " -> '" + fn + "': a TsIcons function");
                Assert.IsTrue(TsIcons.Resolves(fn), word + ": " + fn + " draws");
                Assert.IsNotEmpty(IconPathRule.Parse(TsIcons.Svg(TsIcons.Drawing(fn))), word + ": " + fn + " parses");
            }
            Assert.AreEqual("", CardIconKeys.KitKeyOf("no_such_word"));
            Assert.AreEqual("", CardIconKeys.KitKeyOf(null));
        }

        [Test]
        public void SavedWords_StillResolve_ToTheSameFunction_AndTheSameDrawingAsBefore()
        {
            CollectionAssert.AreEquivalent(Saved.Keys, CardIconKeys.All, "every saved word is still a word, none new unlisted");
            foreach (var kv in Saved) Assert.AreEqual(kv.Value, CardIconKeys.KitKeyOf(kv.Key), kv.Key + ": its function");
            foreach (var kv in DrawnAsBefore) Assert.AreEqual(kv.Value, TsIcons.Drawing(CardIconKeys.KitKeyOf(kv.Key)), kv.Key + ": the drawing it had");
        }

        [Test]
        public void ASlot_HoldsOneTsIcon_DrawingItsWordsFunction()
        {
            var slot = CardIconKeys.Slot();
            Assert.IsTrue(slot.ClassListContains(CardIconKeys.SlotClass));
            Assert.IsNull(CardIconKeys.KeyOf(slot), "no word yet");
            CardIconKeys.Set(slot, CardIconKeys.Time);
            Assert.AreEqual(CardIconKeys.Time, CardIconKeys.KeyOf(slot));
            Assert.AreEqual(TsIcons.Time, CardIconKeys.GlyphOf(slot).Function);
            Assert.AreEqual("clock", CardIconKeys.GlyphOf(slot).Drawn);
            Assert.IsTrue(CardIconKeys.GlyphOf(slot).ClassListContains(CardIconKeys.GlyphClass));
            CardIconKeys.Set(slot, "no_such_word");
            Assert.IsNull(CardIconKeys.KeyOf(slot));
            Assert.AreEqual("", CardIconKeys.GlyphOf(slot).Key, "an unknown word draws nothing");
        }
    }
}
