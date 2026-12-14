using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine.TestTools;
using TileStories.Data;
using TileStories.Tests;
using TileStories.WallTime;

namespace TileStories.Editor.Tests
{
    // 8.2 Terms > Eras in the real POI Editor window, on the shipped wall's copy: the eras under their own "Eras" foldout beside
    // Glossary (TI-12), the eras of eras.json as an accordion, each Name
    // typed into the scope's language cell, From and To typed, + Add an era (it starts where the last ends) and Remove, each one real
    // input, one Undo step, the wall unsaved (EraTermRows).
    [Category("WallTime")]
    public class EraTermRowsTests
    {
        private static readonly string[] Opened = { null, "er_manueline", "er_manueline", "er_new" };
        private PoiEditorWindowHost _window;

        [TearDown]
        public void TearDown()
        {
            EditorPartContext.FoldoutProbe = null;
            EditorPartContext.InlineProbe = null;
            foreach (string key in Opened) EditorPartContext.SetOpen(EraTermRows.PartId, key, false);
            _window?.Close();
            _window = null;
        }

        private IEnumerator Open(params string[] keys)
        {
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
            _window.SetWindowField("_selectedTab", "words");
            foreach (string key in keys) EditorPartContext.SetOpen(EraTermRows.PartId, key, true);
            yield return _window.WaitForRepaint();
            _window.PaintNow();
        }

        private System.Collections.Generic.List<TermEntry> Terms => _window.Record(WallTimeRegistrations.Eras).terms;
        private TermEntry Era(string key) => Terms.Single(t => t.key == key);

        private IEnumerator OneStep(IEnumerator edit, System.Func<string> read, string after, string what)
        {
            string before = read();
            int steps = _window.UndoStepsLeft;
            yield return edit;
            Assert.AreEqual(after, read(), what);
            Assert.AreEqual(steps + 1, _window.UndoStepsLeft, what + ": one Undo step");
            Assert.IsTrue(_window.Unsaved, what + ": the wall is unsaved");
            yield return _window.PressUndo();
            Assert.AreEqual(before, read(), what + ": Undo brings it back");
        }

        private IEnumerator Click(string probe)
        {
            _window.Click(probe);
            yield return _window.WaitForRepaint();
        }

        [UnityTest]
        public IEnumerator TheEras_SitUnderTheirOwnErasFoldout_ClosedItHidesTheList()
        {
            var foldouts = new System.Collections.Generic.List<(string Part, string Title)>();
            var inline = new System.Collections.Generic.List<string>();
            EditorPartContext.FoldoutProbe = (part, title) => foldouts.Add((part, title));
            EditorPartContext.InlineProbe = part => inline.Add(part);
            bool ListShown() => _window.ScreenRects.Keys.Any(k => k.StartsWith(EraTermRows.Probe + "|"));

            EditorPartContext.SetOpen(EraTermRows.PartId, null, false);
            yield return Open();
            Assert.Contains((EraTermRows.PartId, "Eras"), foldouts, "precondition: 8.2 drew the eras' part");
            CollectionAssert.DoesNotContain(inline, EraTermRows.PartId, "the eras are not drawn as 8.2's own body");
            Assert.IsFalse(ListShown(), "closed, the heading hides the eras and + Add an era");

            EditorPartContext.SetOpen(EraTermRows.PartId, null, true);
            yield return _window.WaitForRepaint();
            _window.ScreenRects.Clear();
            _window.PaintNow();
            Assert.IsTrue(ListShown(), "open, the eras and + Add an era show under it");
        }

        [UnityTest]
        public IEnumerator TheShippedWallsEras_AreInTheWindow_AndEachRowIsOneRealInput()
        {
            yield return Open(null, "er_manueline");
            Assert.AreEqual(5, Terms.Count(t => t.kind == TermKinds.Era), "precondition: the Lab's five eras");

            string name = EditorRowDrawers.WordCellLabel("Name", EraTermRows.EraName, ((IEditorPartHost)typeof(POIEditorToolWindow)
                .GetProperty("HostOfParts", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(_window.Editor)).Scope);
            string ptBefore = TimeWords.Ui(Era("er_manueline").name, "pt");
            yield return _window.ReplaceText(name, "The Manueline");
            yield return _window.ClickAway();
            Assert.AreEqual("The Manueline", TimeWords.Ui(Era("er_manueline").name, "en"), "typed into the scope's language cell");
            Assert.AreEqual(ptBefore, TimeWords.Ui(Era("er_manueline").name, "pt"), "the other language untouched");

            yield return _window.ReplaceText("To", "1600");
            yield return _window.ClickAway();
            Assert.AreEqual("1600", Era("er_manueline").to, "To typed");
            Assert.AreEqual("1495", Era("er_manueline").from, "From untouched");
        }

        [UnityTest]
        public IEnumerator AddAnEra_StartsWhereTheLastEnds_AndRemoveTakesItAway_EachOneUndoStep()
        {
            yield return Open(null, "er_manueline");
            string Count() => Terms.Count(t => t.kind == TermKinds.Era).ToString();
            int last = Terms.Count;
            yield return OneStep(Click(EraTermRows.Probe + "|" + last + "|add#0"), Count, "6", "+ Add an era");
            yield return Click(EraTermRows.Probe + "|" + last + "|add#0");
            var added = Terms.Last();
            Assert.AreEqual(("er_new", ""), (added.key, added.from), "the last shipped era (Pombaline) is open at its end: the new one starts open");
            EditorPartContext.SetOpen(EraTermRows.PartId, "er_manueline", true);
            EditorPartContext.SetOpen(EraTermRows.PartId, null, true);
            yield return _window.WaitForRepaint();
            yield return OneStep(Click(EraTermRows.Probe + "|1|remove#0"), Count, "5", "Remove this era");
        }
    }
}
