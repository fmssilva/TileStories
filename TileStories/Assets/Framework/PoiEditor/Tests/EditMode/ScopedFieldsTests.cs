using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The declared cell fields ([Scoped]) read once, and the scope bar's generic provider: a declared field that is set is counted by
    // "(!) n empty" through ScopeBar.Empties; a word field is not (the word list counts it); the theme's knobs keep their own provider.
    [Category("PoiEditor")]
    public class ScopedFieldsTests
    {
        private class PlantedDesign
        {
            [Scoped(ScopeKind.Design)] public List<ScopeCell> look = new();
        }

        private class PlantedDocument
        {
            public PlantedDesign top = new();
            public List<PlantedDesign> items = new();
            [Scoped(ScopeKind.Words)] public List<ScopeCell> line = new();
        }

        private sealed class Host : IEditorPartHost
        {
            public object Planted;
            public T Record<T>(WallDocumentFamily<T> family) where T : class, new() => null;
            public object Document(string familyId) => familyId == "time" ? Planted : null;
            public EditorField Field(string field) => null;
            public IReadOnlyList<string> Languages => new[] { "en", "pt" };
            public string DataFolder => "";
            public ScopeOptions Scope { get; set; } = new ScopeOptions();
            public ScopeDimensions Dimensions => new ScopeDimensions(new[] { "premium", "playful" }, new[] { "light", "dark" }, Languages, new[] { "expert", "fun" }, new[] { "normal" });
            public void Edit(Action edit) => edit();
            public bool FramedFoldout(bool expanded, string title, Action content) => expanded;
            public void SelectNode(string idOrNumber) { }
            public void Repaint() { }
        }

        [Test]
        public void TheDeclarations_AreReadFromTheAttributes_ByTypeAndField()
        {
            var declarations = ScopedFields.Declarations;
            Assert.AreEqual(ScopeKind.Design, declarations.Find("KnobCells.cells")?.Kind, "the theme's knob cells are Design");
            Assert.AreEqual(ScopeKind.Words, declarations.Find("GuideStep.text")?.Kind, "a guide line is Language x Audience");
            CollectionAssert.AreEqual(new[] { ScopeDimension.Lang }, declarations.Find("LiveVoiceSettings.ids")?.Dimensions, "the live voice's names are by language");
            Assert.IsNull(declarations.Find("TourSettings.kind_rules"), "an allow-listed field declares nothing");
        }

        // A planted Design field that is set: its three other cells (2 styles x 2 modes) are counted by the bar, in a list and in a
        // field; the word field beside it is not; an unset field is not
        [Test]
        public void APlantedDesignField_ThatIsSet_ItsEmptyCellsAreCountedByTheBar()
        {
            var document = new PlantedDocument();
            document.top.look.Add(new ScopeCell("theme:premium|mode:light", "glass"));
            document.items.Add(new PlantedDesign());
            document.items.Add(new PlantedDesign { look = { new ScopeCell("theme:playful|mode:dark", "fill") } });
            document.line.Add(new ScopeCell("en|expert", "Hello"));
            var ctx = new EditorPartContext("test:scoped", new Host { Planted = document });

            var values = ScopedFields.Values(ctx).ToList();
            CollectionAssert.AreEquivalent(new[] { "time.top.look", "time.items.1.look", "time.line" }, values.Select(v => v.Path).ToList(),
                "every declared field that is set, by its path; the unset item is not");
            var empties = ScopeBar.Empties(ctx);
            Assert.AreEqual(6, empties.Count, "two set design fields, three empty cells each; the word field is the word list's");
            CollectionAssert.AreEquivalent(new[] { "time.top.look", "time.items.1.look" }, empties.Select(e => e.Path).Distinct().ToList());
        }

        // The theme's knobs are yielded by DesignRows alone: the generic provider skips their type
        [Test]
        public void TheThemesKnobs_AreSkipped_TheirOwnerYieldsThem()
        {
            var design = new AppDesignSettings();
            design.theme.knobs.Add(new KnobCells { knob = "accent", cells = { new ScopeCell("theme:premium|mode:light", "cobalt") } });
            CollectionAssert.IsEmpty(ScopedFields.Walk("app.design", design), "the knobs are counted once, by their own provider");
        }
    }
}
