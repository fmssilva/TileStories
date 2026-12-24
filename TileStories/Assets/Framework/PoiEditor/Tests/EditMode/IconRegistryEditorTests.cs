// The Editor's icons: 1.2.4 Icons then Buttons; the function popup.
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using TileStories.DevTools;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("PoiEditor")]
    public class IconRegistryEditorTests
    {
        private static EditorIndex.Node Node(string id) => EditorIndex.Shared.Find(id).Node;

        [Test]
        public void Level3_GroupsIconsFirst_ThenButtons_AndBaseHoldsNoIcons()
        {
            var elements = Node(ElementRows.Node);
            CollectionAssert.AreEqual(new[] { (ElementRows.IconsPart, "Icons"), (ElementRows.Part, "Buttons") },
                elements.Parts.Select(p => (p.Id, p.Name)).ToList(), "1.2.4: Icons, then Buttons");
            CollectionAssert.AreEqual(new[] { ElementRows.IconsRow, ElementRows.StrokeRow, ElementRows.IconsPageRow, "app.design-system.elements.icon-colour",
                "app.design-system.elements.show-icon-labels", ElementRows.LabelsRow, "app.design-system.playful-s-doodles-in-ui-icons" },
                elements.RowsOf(ElementRows.IconsPart).Select(r => r.Id).ToList(), "the list, its line, its page, its colour, its labels, then the doodles to come");
            var first = elements.Rows.First();
            Assert.AreEqual(ElementRows.IconsPart, first.Part, "the Icons rows come first");
            var look = Node("app.design-system.looks");
            Assert.IsFalse(look.Parts.Any(p => p.Id == ElementRows.IconsPart) || look.Rows.Any(r => r.Part == ElementRows.IconsPart), "1.2.1 holds no icons");
            Assert.IsFalse(elements.Rows.Any(r => r.Id == ElementRows.Prefix + "light-icon-stroke"), "one bold line, no light-disc stroke");
            CollectionAssert.Contains(EditorIndex.Shared.IndexParts, ElementRows.IconsPart, "drawn from its rows");
        }

        [Test]
        public void TheIconsRows_ReadTheListAndTheLine_AndOpenTheIconsPage()
        {
            string list = DesignRows.IconsLine();
            StringAssert.StartsWith(TsIcons.All.Count + " icons by function: ", list);
            StringAssert.Contains(TsIcons.OnTheWall + " (onWall)", list);
            var page = Node(ElementRows.Node).Rows.Single(r => r.Id == ElementRows.IconsPageRow);
            CollectionAssert.AreEquivalent(ElementRows.IconsPageOf.Keys, page.Options.Select(o => o.Key), "every option opens a page");
            Assert.AreEqual(ComponentGalleryHarness.Page.Icons, ElementRows.IconsPageOf[page.Default]);
            var asset = AssetDatabase.LoadAssetAtPath<ThemeAsset>(ThemeTableImport.AssetPath);
            string line = ElementRows.StrokeLine(asset);
            StringAssert.Contains("bold 2.6", line, "the one bold line");
            StringAssert.DoesNotContain("?", line, "every look reads both lines");
        }

        [Test]
        public void TheIconPopup_OffersFunctionsByName_BlankIsTheActionsOwn()
        {
            var (keys, labels, selected) = IconFunctionPopup.Options("", "heart");
            Assert.AreEqual(0, selected, "blank: the action's own");
            Assert.AreEqual(IconFunctionPopup.OwnLabel + " (Save)", labels[0], "named by the action's function");
            Assert.AreEqual(TsIcons.All.Count + 1, keys.Length, "every function, once");
            Assert.IsFalse(labels.Any(l => l.Contains("_")), "names, not ids");
            Assert.AreEqual("On the wall", labels[System.Array.IndexOf(keys, TsIcons.OnTheWall)]);
        }

        [Test]
        public void AnOldDrawingName_ShowsAsItsFunction_AnUnknownOneStaysMissing()
        {
            var (keys, _, selected) = IconFunctionPopup.Options("gear", "map");
            Assert.AreEqual(TsIcons.Settings, keys[selected], "a saved drawing name loads as its function");
            var (keys2, labels2, selected2) = IconFunctionPopup.Options("zzz", "map");
            Assert.AreEqual(("zzz", "zzz" + ReferencePopupOptions.MissingSuffix), (keys2[selected2], labels2[selected2]), "kept, never rewritten");
            var (keys3, labels3, selected3) = IconFunctionPopup.Options("anchor", "map");
            Assert.AreEqual(("anchor", "anchor" + IconFunctionPopup.SymbolSuffix), (keys3[selected3], labels3[selected3]), "a symbol that draws is no missing name");
            string frame = UiIcons.FrameKey("onWall", 1);
            var (keys4, labels4, selected4) = IconFunctionPopup.Options(frame, "map");
            Assert.AreEqual((frame, frame + IconFunctionPopup.DrawingSuffix), (keys4[selected4], labels4[selected4]), "a drawing that still draws shows as one");
            var item = new ItemRef("card", "lines", "tap_story");
            ItemListEdits.Pick(item, LabActionsFixture.Registry().Find("save"));
            Assert.AreEqual("", item.icon, "a pick leaves the icon to the action's own function (U-ICONS-2)");
        }
    }
}
