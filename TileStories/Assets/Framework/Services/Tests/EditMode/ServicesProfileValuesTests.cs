using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // test11k [read], [write], [cells], [expand] and the kernels of test11n [fill] / [warn]: the one place a cell is read and written
    // (the Lab's core/scope.js pv, scopeCell, scopeSet, scopeCells, scopeEmptyAll, scopeFull, scopeExpandAll)
    [Category("Services")]
    public class ServicesProfileValuesTests
    {
        private ScopeDimensions dims;
        private ScopeField aud, design, words, mixed;

        [SetUp]
        public void SetUp()
        {
            dims = LabScopeFixture.Dimensions();
            aud = new ScopeField("t.aud", ScopeDimension.Audience);
            design = new ScopeField("t.design", ScopeKind.Design, ScopeField.OwnByStyle(new Dictionary<string, string> { { "premium", "fade" }, { "playful", "wave" } }));
            words = new ScopeField("t.words", ScopeKind.Words);
            mixed = new ScopeField("t.mixed", ScopeDimension.Audience, ScopeDimension.Theme);
        }

        private static ScopeOptions A(string audience) => new ScopeOptions(audience: audience);

        [Test]
        public void Read_TheExactCell_PerAudience()
        {
            var cells = LabScopeFixture.Cells("audience:expert", "dense", "audience:fun", "playful words");
            Assert.AreEqual("playful words", ProfileValues.Get(cells, aud, A("fun")));
            Assert.AreEqual("dense", ProfileValues.Get(cells, aud, A("expert")));
        }

        [Test]
        public void Read_AnEmptyOrAbsentCell_IsEmpty_NeverAnotherOptions()
        {
            Assert.AreEqual("", ProfileValues.Get(LabScopeFixture.Cells("audience:expert", "dense", "audience:fun", ""), aud, A("fun")));
            Assert.AreEqual("", ProfileValues.Get(LabScopeFixture.Cells("audience:expert", "dense"), aud, A("fun")), "a cell that is not there");
            Assert.AreEqual("", ProfileValues.Get(null, words, new ScopeOptions(lang: "en", audience: "fun")), "a field not set");
        }

        [Test]
        public void Read_AnEmptyDesignCell_ShowsTheStylesOwnValue()
        {
            var cells = LabScopeFixture.Cells("theme:premium|mode:light", "glass", "theme:premium|mode:dark", "");
            Assert.AreEqual("glass", ProfileValues.Get(cells, design, LabScopeFixture.Now()));
            Assert.AreEqual("fade", ProfileValues.Get(cells, design, LabScopeFixture.Now(mode: "dark")), "call 37 b: Premium's own");
            Assert.AreEqual("wave", ProfileValues.Get(cells, design, LabScopeFixture.Now(style: "playful")), "Playful's own");
            Assert.AreEqual("", ProfileValues.Cell(cells, design, LabScopeFixture.Now(mode: "dark")), "the raw cell stays empty (the warning reads it)");
        }

        [Test]
        public void Read_AFieldIgnoresTheDimensionsItDoesNotVaryBy()
        {
            var cells = ProfileValues.Full(design, dims, o => o.Theme + "-" + o.Mode);
            foreach (var a in new[] { "expert", "fun" })
            foreach (var l in new[] { "en", "pt" })
            foreach (var n in new[] { "quick", "deep" })
                Assert.AreEqual("playful-dark", ProfileValues.Get(cells, design, new ScopeOptions("playful", "dark", l, a, n)));
        }

        [Test]
        public void Write_ForEveryone_FillsTheEmptyCellsOnly()
        {
            var cells = LabScopeFixture.Cells("audience:expert", "", "audience:fun", "kept");
            ProfileValues.Set(cells, aud, dims, LabScopeFixture.Now(), "new", fill: true);
            Assert.AreEqual("new", LabScopeFixture.ValueOf(cells, "audience:expert"));
            Assert.AreEqual("kept", LabScopeFixture.ValueOf(cells, "audience:fun"), "a cell that has a value is never touched");
        }

        [Test]
        public void Write_AWordFillsItsOwnLanguageOnly_LaterEditsReachOnlyTheirCell()
        {
            var cells = LabScopeFixture.Cells("en|expert", "Hello");
            ProfileValues.Set(cells, words, dims, LabScopeFixture.Now(), "Hi", true);
            Assert.AreEqual("Hi", LabScopeFixture.ValueOf(cells, "en|expert"));
            Assert.AreEqual("Hi", LabScopeFixture.ValueOf(cells, "en|fun"));
            Assert.IsTrue(string.IsNullOrEmpty(LabScopeFixture.ValueOf(cells, "pt|expert")), "never another language");
            ProfileValues.Set(cells, words, dims, LabScopeFixture.Now(lang: "pt"), "Ola", true);
            Assert.AreEqual("Ola", LabScopeFixture.ValueOf(cells, "pt|expert"));
            Assert.AreEqual("Ola", LabScopeFixture.ValueOf(cells, "pt|fun"));
            ProfileValues.Set(cells, words, dims, LabScopeFixture.Now(lang: "pt", audience: "fun"), "Oi", true);
            Assert.AreEqual("Oi", LabScopeFixture.ValueOf(cells, "pt|fun"));
            Assert.AreEqual("Ola", LabScopeFixture.ValueOf(cells, "pt|expert"));
            Assert.AreEqual("Hi", LabScopeFixture.ValueOf(cells, "en|expert"));
            Assert.AreEqual("Hi", LabScopeFixture.ValueOf(cells, "en|fun"));
        }

        [Test]
        public void Write_OnlyThisOption_AndAtAnotherOptionsCell()
        {
            var cells = new List<ScopeCell>();
            ProfileValues.Set(cells, design, dims, LabScopeFixture.Now(), "round", fill: false);
            Assert.AreEqual("round", LabScopeFixture.ValueOf(cells, "theme:premium|mode:light"));
            Assert.AreEqual(3, ProfileValues.AllCells(cells, design, dims).Count(c => c.Empty), "the other three stay empty");
            ProfileValues.Set(cells, design, dims, LabScopeFixture.Now().Over(new ScopeOptions(theme: "playful", mode: "dark")), "sharp", false);
            Assert.AreEqual("sharp", LabScopeFixture.ValueOf(cells, "theme:playful|mode:dark"), "the bar's options, not the phone's");
            Assert.AreEqual("round", LabScopeFixture.ValueOf(cells, "theme:premium|mode:light"));
        }

        [Test]
        public void Write_AFieldNotSetGetsItsTable_EveryCellFilled()
        {
            var cells = ProfileValues.Set(null, mixed, dims, LabScopeFixture.Now(style: "playful", audience: "fun"), "tiles", true);
            var all = ProfileValues.AllCells(cells, mixed, dims);
            Assert.AreEqual(4, all.Count, "2 styles x 2 audiences");
            Assert.IsTrue(all.All(c => c.Value == "tiles"));
            Assert.AreEqual("theme:premium|audience:expert", cells[0].key, "cells kept in the combinations' order");
        }

        [Test]
        public void Write_AClearEmptiesItsOwnCellOnly_NeverCopied()
        {
            var cells = LabScopeFixture.Cells("en|expert", "Hi", "pt|expert", "Ola");
            ProfileValues.Set(cells, words, dims, LabScopeFixture.Now(), "", true);
            Assert.AreEqual("", LabScopeFixture.ValueOf(cells, "en|expert"));
            Assert.AreEqual("Ola", LabScopeFixture.ValueOf(cells, "pt|expert"));
            Assert.AreEqual(3, ProfileValues.AllCells(cells, words, dims).Count(c => c.Empty));
        }

        [Test]
        public void Write_WithNoCellForTheOptions_IsAnError()
        {
            Assert.Throws<System.InvalidOperationException>(() =>
                ProfileValues.Set(new List<ScopeCell>(), design, dims, new ScopeOptions(theme: "premium"), "x", false));
        }

        [Test]
        public void Cells_OnePerCombination_WithKeyOptionsAndEmptiness()
        {
            var cells = LabScopeFixture.Cells("theme:premium|mode:light", "a", "theme:playful|mode:dark", "b");
            var all = ProfileValues.AllCells(cells, design, dims);
            Assert.AreEqual(4, all.Count);
            Assert.IsTrue(all.All(c => c.Key == "theme:" + c.Options.Theme + "|mode:" + c.Options.Mode));
            Assert.AreEqual(2, all.Count(c => c.Empty));
            Assert.AreEqual(4, ProfileValues.AllCells(null, words, dims).Count, "en, pt x 2 audiences");
            Assert.AreEqual(0, ProfileValues.AllCells(cells, null, dims).Count, "an undeclared field has no cells");
        }

        [Test]
        public void Cells_TheOptionsAreData_AnAddedAudienceGivesANewEmptyCell()
        {
            var cells = LabScopeFixture.Cells("audience:expert", "dense", "audience:fun", "words");
            var all = ProfileValues.AllCells(cells, aud, LabScopeFixture.Dimensions("kids"));
            Assert.AreEqual(3, all.Count);
            Assert.IsTrue(all.Single(c => c.Options.Audience == "kids").Empty);
            Assert.AreEqual("", ProfileValues.Get(cells, aud, A("kids")));
        }

        [Test]
        public void EmptyAll_ListsTheEmptyCellsOfFieldsThatAreSet_NeverAWord()
        {
            var values = new[]
            {
                new ScopeFieldValue("t.design", design, LabScopeFixture.Cells("theme:premium|mode:light", "a", "theme:playful|mode:dark", "b")),
                new ScopeFieldValue("t.words", words, LabScopeFixture.Cells("en|expert", "Hi")),
                new ScopeFieldValue("t.mixed", mixed, ProfileValues.Full(mixed, dims, o => "x")),
                new ScopeFieldValue("wall.theme.accent", design, null),
            };
            var empty = ProfileValues.EmptyAll(values, dims).Select(e => e.Path + "#" + e.Key).ToList();
            Assert.AreEqual(2, empty.Count(k => k.StartsWith("t.design#")));
            Assert.IsFalse(empty.Any(k => k.StartsWith("t.words#")), "the words are counted by the one word list");
            Assert.IsFalse(empty.Any(k => k.StartsWith("t.mixed#")), "a full field has none");
            Assert.IsFalse(empty.Any(k => k.StartsWith("wall.")), "a field not set follows the app's");
        }

        [Test]
        public void Expand_APlainValueIntoEveryCell_AndFullPerCell()
        {
            var accent = new ScopeField("app.theme.accent", ScopeKind.Design);
            Assert.IsTrue(ProfileValues.Expand(accent, dims, "heritage").All(c => c.value == "heritage"));
            Assert.AreEqual(4, ProfileValues.Expand(accent, dims, "heritage").Count);
            var full = ProfileValues.Full(design, dims, o => o.Theme == "playful" ? "fill" : "tint");
            Assert.AreEqual("theme:premium|mode:light=tint;theme:premium|mode:dark=tint;theme:playful|mode:light=fill;theme:playful|mode:dark=fill",
                string.Join(";", full.Select(c => c.key + "=" + c.value)));
        }
    }
}
