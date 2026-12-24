// An item list over the one action registry.
// Order, unknown and unoffered items, the icon (a function; an old drawing name read as its function) and words, the label, the pin;
// the cap warns and never truncates silently (test15j [row]: a sixth button warns, the phone shows 5); the Editor's add.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class ItemListRuleTests
    {
        private static readonly ItemListSpec Row = new ItemListSpec("On tap › Buttons", ActionScope.Place, 5, "button");

        private static string Keys(IEnumerable<ShownItem> items) => string.Join(",", items.Select(i => i.Action));

        [Test]
        public void TheLabsList_InTheAuthorsOrder_OnlyWhatThePlaceOffers()
        {
            var r = LabActionsFixture.Registry();
            var palace = ItemListRule.Resolve(LabActionsFixture.Buttons(), r, Row, LabActionsFixture.Place("paco", "gallery", "pano"));
            Assert.AreEqual("card,guide,save,media", Keys(palace.Shown), "Story · Guide · Save · Media");
            Assert.IsEmpty(palace.Problems);
            Assert.IsEmpty(palace.Hidden);
            var arch = ItemListRule.Resolve(LabActionsFixture.Buttons(), r, Row, LabActionsFixture.Place("arco"));
            Assert.AreEqual("card,guide,save", Keys(arch.Shown), "no medium: no media slot, and no problem");
            Assert.IsEmpty(arch.Problems);
            var media = ItemListRule.Resolve(LabActionsFixture.Media(), r, Row, LabActionsFixture.Place("paco", "pano", "then_now"));
            Assert.AreEqual("then_now,pano", Keys(media.Shown));
            Assert.AreEqual(new[] { 0, 3 }, media.Shown.Select(s => s.Index).ToArray(), "each keeps its place in the author's list");
        }

        [Test]
        public void AnUnknownAction_IsSkipped_AndItsProblemNamesTheListTheItemAndTheKey()
        {
            var items = LabActionsFixture.Buttons();
            items.Insert(1, new ItemRef("selfie", "camera", "cap_selfie"));
            var res = ItemListRule.Resolve(items, LabActionsFixture.Registry(), Row, LabActionsFixture.Place("paco", "gallery"));
            Assert.AreEqual("card,guide,save,media", Keys(res.Shown));
            Assert.AreEqual(1, res.Problems.Count);
            Assert.AreEqual(ItemProblemKind.Unknown, res.Problems[0].Kind);
            Assert.AreEqual(1, res.Problems[0].Index);
            Assert.AreEqual("On tap › Buttons, button 2: \"selfie\" is not an action of the app (no feature registers it): left out", res.Problems[0].Line);
        }

        [Test]
        public void AnActionForAnotherKindOfList_IsSkipped_AndNamed()
        {
            var r = LabActionsFixture.Registry();
            r.Register(new ActionDef("selfie", "A selfie with the guide", "camera", "cap_selfie", c => true, scopes: new[] { ActionScope.Keepsake }));
            var res = ItemListRule.Resolve(new[] { new ItemRef("selfie"), new ItemRef("card") }, r, Row, LabActionsFixture.Place("paco"));
            Assert.AreEqual("card", Keys(res.Shown));
            Assert.AreEqual(ItemProblemKind.WrongList, res.Problems.Single().Kind);
            StringAssert.Contains("A selfie with the guide is not offered in this kind of list", res.Problems[0].Line);
        }

        [Test]
        public void IconAndWords_TheItemsElseTheActions_AndALabelWinsOverBoth()
        {
            var r = LabActionsFixture.Registry();
            r.Register(new ActionDef("cont", "Continue the tour", "tour", "wn_continue", c => true,
                label: c => c.Has("mid_tour") ? "Continue: step 5 of 13" : ""));
            var items = new[] { new ItemRef("card", "", ""), new ItemRef("save", TsIcons.Spark, "tap_keep"), new ItemRef("cont", "", "wn_back") };
            var res = ItemListRule.Resolve(items, r, Row, LabActionsFixture.Place("paco", "mid_tour"));
            Assert.AreEqual(("lines", "tap_story"), (res.Shown[0].Icon, res.Shown[0].Word), "empty: the action's own");
            Assert.AreEqual((TsIcons.Spark, "tap_keep"), (res.Shown[1].Icon, res.Shown[1].Word), "the author's function");
            Assert.IsTrue(res.Shown[1].Stays);
            Assert.AreEqual("Continue: step 5 of 13", res.Shown[2].Word, "the label's state over the item's words");
            res = ItemListRule.Resolve(items, r, Row, LabActionsFixture.Place("paco"));
            Assert.AreEqual("wn_back", res.Shown[2].Word, "no state: the item's words");
        }

        [Test]
        public void AnItemsOldDrawingName_LoadsAsItsFunction_AnythingElseIsTheActionsOwn()
        {
            var items = new[] { new ItemRef("card", "heart", ""), new ItemRef("save", "star", ""), new ItemRef("guide", "no-such-icon", "") };
            var res = ItemListRule.Resolve(items, LabActionsFixture.Registry(), Row, LabActionsFixture.Place("paco"));
            Assert.AreEqual(TsIcons.Save, res.Shown[0].Icon, "an old drawing name: its function");
            Assert.AreEqual("heart", res.Shown[1].Icon, "a line symbol is no function: the action's own");
            Assert.AreEqual("sparkles", res.Shown[2].Icon, "an unknown name: the action's own");
            Assert.IsEmpty(res.Problems, "never a problem: the item still plays");
        }

        [Test]
        public void AnOffItem_IsLeftOut_WithNoProblem()
        {
            var items = LabActionsFixture.Buttons();
            items[1].on = false;
            var res = ItemListRule.Resolve(items, LabActionsFixture.Registry(), Row, LabActionsFixture.Place("paco", "gallery"));
            Assert.AreEqual("card,save,media", Keys(res.Shown));
            Assert.IsEmpty(res.Problems);
        }

        [Test]
        public void APinnedAction_GoesFirstWhenOffered_TheOthersKeepTheirOrder()
        {
            var r = LabActionsFixture.Registry();
            r.Register(new ActionDef("what_next", "What next?", "sparkles", "wn_title", c => true, offers: c => c.Has("tour_ended"), pin: ActionPin.First));
            var items = new[] { new ItemRef("card"), new ItemRef("save"), new ItemRef("what_next"), new ItemRef("ask") };
            Assert.AreEqual("what_next,card,save,ask", Keys(ItemListRule.Resolve(items, r, Row, LabActionsFixture.Place("paco", "tour_ended")).Shown));
            Assert.AreEqual("card,save,ask", Keys(ItemListRule.Resolve(items, r, Row, LabActionsFixture.Place("paco")).Shown));
        }

        [Test]
        public void OverTheCap_TheFirstMaxShown_TheRestReturnedHidden_AndAWarning_NeverSilent()
        {
            var items = LabActionsFixture.Buttons();
            items.Add(new ItemRef("ask", "chat", "tap_guide"));
            items.Add(new ItemRef("take", "route", "tap_take"));
            var res = ItemListRule.Resolve(items, LabActionsFixture.Registry(), Row, LabActionsFixture.Place("paco", "gallery", "walkable"));
            Assert.AreEqual("card,guide,save,media,ask", Keys(res.Shown), "one row: the first 5");
            Assert.AreEqual("take", Keys(res.Hidden));
            var warn = res.Problems.Single();
            Assert.AreEqual(ItemProblemKind.OverCap, warn.Kind);
            Assert.AreEqual(5, warn.Index, "the first one hidden");
            Assert.AreEqual("On tap › Buttons: 6 buttons offered here, the first 5 shown; not shown: Take me there (a route of one place)", warn.Line);
            var fewer = ItemListRule.Resolve(items, LabActionsFixture.Registry(), Row, LabActionsFixture.Place("arco", "walkable"));
            Assert.AreEqual("card,guide,save,ask,take", Keys(fewer.Shown), "a place offering 5 shows all 5");
            Assert.IsEmpty(fewer.Problems);
            var noCap = ItemListRule.Resolve(items, LabActionsFixture.Registry(), new ItemListSpec("Explore › Sections", ActionScope.Place, 0),
                LabActionsFixture.Place("paco", "gallery", "walkable"));
            Assert.AreEqual(6, noCap.Shown.Count, "no cap declared: none");
        }

        [Test]
        public void TheEditorsWarnings_TheListAsWritten_OnItemsOverTheCap_AndEachUnknownItem()
        {
            var r = LabActionsFixture.Registry();
            var items = LabActionsFixture.Buttons();
            Assert.IsEmpty(ItemListRule.Problems(items, r, Row));
            items.Add(new ItemRef("ask"));
            Assert.IsEmpty(ItemListRule.Problems(items, r, Row), "5: the cap itself");
            items.Add(new ItemRef("take"));
            Assert.AreEqual("On tap › Buttons: 6 buttons: the phone shows the first 5. Remove one, or move the one to hide last.",
                ItemListRule.Problems(items, r, Row).Single().Line);
            items[5].on = false;
            Assert.IsEmpty(ItemListRule.Problems(items, r, Row), "an Off item is not counted");
            items.Add(new ItemRef("hunt"));
            var p = ItemListRule.Problems(items, r, Row);
            Assert.AreEqual(2, p.Count, "the unknown item, and now 6 On");
            Assert.AreEqual(ItemProblemKind.Unknown, p[0].Kind);
            Assert.AreEqual(6, p[0].Index);
        }

        [Test]
        public void Add_TheFirstActionThatFitsAndIsNotInTheListYet_WithItsWords_ItsIconTheActionsOwn()
        {
            var r = LabActionsFixture.Registry();
            var n = ItemListRule.NewItem(LabActionsFixture.Buttons(), r, Row);
            Assert.AreEqual(("tour", "", "tap_guide", true), (n.action, n.icon, n.word, n.on), "card, guide, save and media are in; the icon the action's own");
            Assert.AreEqual("card", ItemListRule.NewItem(null, r, Row).action);
            var all = r.All.Select(a => new ItemRef(a.Key)).ToList();
            Assert.AreEqual("card", ItemListRule.NewItem(all, r, Row).action, "every action in: the first again");
            Assert.IsNull(ItemListRule.NewItem(null, new ActionRegistry(), Row));
        }
    }
}
