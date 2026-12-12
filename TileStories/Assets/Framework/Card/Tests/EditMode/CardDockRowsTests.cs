using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Card;
using TileStories.Data;
using TileStories.Tests;

namespace TileStories.Editor.Tests
{
    // 4.3 Blocks > Dock height by family on the real window (CardDockRows through Inherit): a family's value set there writes only that
    // family's entry of card.json > dock.height_cm, shows "Own · Reset", one Undo step each; Reset takes the entry out; Visit has no
    // number. One real test per control
    [Category("Card")]
    public class CardDockRowsTests
    {
        private PoiEditorWindowHost _window;

        [TearDown]
        public void TearDown()
        {
            Inherit.PickForTest = null;
            _window?.Close();
            _window = null;
        }

        private IEnumerator Open()
        {
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showCardDockHeights");
            _window.SetWindowField("_selectedTab", "card");
            yield return _window.WaitForRepaint();
            _window.PaintNow();
        }

        private void Pick(string label, string value)
        {
            Inherit.PickForTest = l => l == label ? value : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            Inherit.PickForTest = null;
        }

        private System.Collections.Generic.List<CardDockHeight> Changes => _window.Config.card_settings.dock.height_cm;

        [UnityTest]
        public IEnumerator AFamilysValue_WritesOnlyItsEntry_OneUndoStep_AndUndoTakesItOut()
        {
            yield return Open();
            CollectionAssert.IsEmpty(Changes, "precondition: the LivingRoom changes no dock height");
            int undo = _window.UndoStepsLeft;
            Pick("About", "5");
            Assert.AreEqual(1, Changes.Count, "only its entry");
            Assert.AreEqual(BuiltInFamilies.About, Changes[0].family);
            Assert.AreEqual(5f, Changes[0].cm);
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            Assert.IsTrue(_window.Unsaved);
            yield return _window.PressUndo();
            CollectionAssert.IsEmpty(Changes, "Ctrl+Z takes it back");
        }

        [UnityTest]
        public IEnumerator ASecondFamily_AddsItsOwnEntry_AndTheValueIsKeptInTheRange()
        {
            yield return Open();
            Pick("About", "5");
            Pick("Stories", "99");
            Assert.AreEqual(2, Changes.Count);
            Assert.AreEqual(CardDockRows.MaxCm, Changes.Single(c => c.family == BuiltInFamilies.Stories).cm, "kept in 2-10");
            Assert.AreEqual(5f, Changes.Single(c => c.family == BuiltInFamilies.About).cm, "the first stays");
        }

        [UnityTest]
        public IEnumerator Reset_TakesTheEntryOut_ThenTheFamilyInheritsTheFrameworksAgain()
        {
            yield return Open();
            Pick("About", "5");
            Assert.AreEqual(5f, CardDockRule.CmOf(_window.Config.card_settings, new BlockInstanceData(), BuiltInFamilies.About));
            Pick("About", "reset");
            CollectionAssert.IsEmpty(Changes, "the entry is gone: nothing of its own is written");
            Assert.AreEqual(4.5f, CardDockRule.CmOf(_window.Config.card_settings, new BlockInstanceData(), BuiltInFamilies.About), "the framework's again");
        }

        [Test]
        public void SetChange_AddsReplacesAndRemovesOneFamilysEntry()
        {
            var list = new System.Collections.Generic.List<CardDockHeight>();
            CardDockRows.SetChange(list, "about", 5f);
            CardDockRows.SetChange(list, "media", 4f);
            CardDockRows.SetChange(list, "about", 6f);
            Assert.AreEqual(2, list.Count);
            Assert.AreEqual(6f, list.Single(c => c.family == "about").cm);
            CardDockRows.SetChange(list, "about", -1f);
            Assert.AreEqual("media", list.Single().family);
        }
    }
}
