using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.AppShell;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The index rows' binding rule: each red planted once, then the real tree.
    // EditorRowBinding is one pure function over a given index, drawers and fields.
    // A row is bound by its `field` or by one [EditorRow] drawer, never both; a field resolves and fits the row; an [EditorRow]
    // id is a row; a typed default is an option and a fresh record's value; indexParts is exactly the parts with no hand drawer.
    [Category("PoiEditor")]
    public class EditorRowBindingTests
    {
        // One index part "p:x" of a built block with the rows given
        private static EditorIndex Planted(string rows) => EditorIndex.Parse(
            "{\"builtBlocks\":[\"T\"],\"indexParts\":[\"p:x\"],\"tabs\":[{\"id\":\"t\",\"nodes\":[{\"id\":\"n\",\"number\":\"1.1\",\"name\":\"Node\",\"block\":\"T\","
            + "\"parts\":[{\"id\":\"p:x\",\"name\":\"Part\",\"status\":\"decided\"}],\"rows\":[" + rows + "]}]}]}");

        private static string Row(string id, string more) =>
            "{\"id\":\"" + id + "\",\"name\":\"" + id + "\",\"kind\":\"row\",\"status\":\"decided\",\"part\":\"p:x\",\"data\":\"D.app." + id + "\",\"help\":\"Help.\"," + more + "}";

        private const string Choice = "\"options\":[{\"key\":\"a\",\"name\":\"A\"},{\"key\":\"b\",\"name\":\"B\"}],\"cell\":\"none\"";

        // The planted record's fields: text "a", cells, a number 2
        private static EditorRowBinding.FieldFacts Facts(string field) => field switch
        {
            "doc:text" => new EditorRowBinding.FieldFacts(typeof(string), "a", null),
            "doc:cells" => new EditorRowBinding.FieldFacts(typeof(List<ScopeCell>), new List<ScopeCell>(), null),
            _ => new EditorRowBinding.FieldFacts(null, null, "no field"),
        };

        private static List<string> Problems(string rows, params string[] rowDrawers) =>
            EditorRowBinding.Problems(Planted(rows), new string[0], rowDrawers, new[] { "Owner.List" }, Facts);

        [Test]
        public void ARowBoundOnce_ByItsFieldOrByItsDrawer_IsFine()
        {
            CollectionAssert.IsEmpty(Problems(Row("one", "\"field\":\"doc:text\",\"default\":\"a\"," + Choice)
                + "," + Row("two", "\"cell\":\"theme-mode\",\"source\":\"Owner.List\"")
                + "," + Row("three", "\"field\":\"doc:cells\",\"cell\":\"theme-mode\",\"source\":\"Owner.List\""), "two"));
        }

        [Test]
        public void EachRed_IsReportedOnce_ByName()
        {
            StringAssert.Contains("no binding", Problems(Row("one", Choice)).Single(), "a value row of an index part with neither");
            StringAssert.Contains("does not resolve (no field)", Problems(Row("one", "\"field\":\"doc:wrong\"," + Choice)).Single(), "a wrong path");
            StringAssert.Contains("cell 'theme-mode' on a plain String", Problems(Row("one", "\"field\":\"doc:text\",\"cell\":\"theme-mode\",\"source\":\"Owner.List\"")).Single(),
                "a cell on a scalar");
            StringAssert.Contains("never both", Problems(Row("one", "\"field\":\"doc:text\"," + Choice), "one").Single(), "both bindings");
            StringAssert.Contains("[EditorRow(\"ghost\")]: no row of the index", Problems(Row("one", "\"field\":\"doc:text\"," + Choice), "ghost").Single(), "an unknown id");
            StringAssert.Contains("its default z is none of its options", Problems(Row("one", "\"field\":\"doc:text\",\"default\":\"z\"," + Choice)).First(), "an unknown option");
            StringAssert.Contains("its default b is not a fresh record's (a)", Problems(Row("one", "\"field\":\"doc:text\",\"default\":\"b\"," + Choice)).Single(),
                "a default that is not the record's");
            StringAssert.Contains("has no [EditorRowOptions] provider", Problems(Row("one", "\"field\":\"doc:text\",\"cell\":\"none\",\"source\":\"Nobody\"")).Single());
            StringAssert.Contains("its help names the Lab", Problems(Row("one", "\"field\":\"doc:text\"," + Choice).Replace("Help.", "As the Lab draws it.")).Single());
        }

        [Test]
        public void ADecidedRow_OfABlockNotBuiltYet_NeedsNoBinding_ButOfABuiltBlock_Does()
        {
            CollectionAssert.IsEmpty(Problems(Row("one", "\"block\":\"U\"," + Choice)), "block U is not built: the row is one dimmed line");
            StringAssert.Contains("no binding", Problems(Row("one", "\"block\":\"T\"," + Choice)).Single(), "the same row of the built block T");
        }

        [Test]
        public void IndexParts_AreExactlyThePartsWithNoHandDrawer()
        {
            string row = Row("one", "\"field\":\"doc:text\"," + Choice);
            StringAssert.Contains("indexParts names p:x: it has a hand drawer", EditorRowBinding.Problems(Planted(row), new[] { "p:x" }, new string[0], new string[0], Facts).Single());
            var unlisted = EditorIndex.Parse("{\"builtBlocks\":[\"T\"],\"indexParts\":[],\"tabs\":[{\"id\":\"t\",\"nodes\":[{\"id\":\"n\",\"number\":\"1.1\",\"name\":\"Node\","
                + "\"block\":\"T\",\"parts\":[{\"id\":\"p:x\",\"name\":\"Part\",\"status\":\"decided\"}]}]}]}");
            StringAssert.Contains("part p:x: no hand drawer and not in indexParts", EditorRowBinding.Problems(unlisted, new string[0], new string[0], new string[0], Facts).Single());
        }

        [Test]
        public void TheRealTree_BindsEveryRowOfItsIndexParts_Once()
        {
            CollectionAssert.IsEmpty(EditorRowRegistry.Problems, "every [EditorRow] and [EditorRowOptions] method fits and owns its id");
            var index = EditorIndex.Shared;
            Assert.GreaterOrEqual(index.IndexParts.Count, 4, "precondition: the index lists its index parts");
            Assert.GreaterOrEqual(EditorRowRegistry.Drawers.Count, 20, "precondition: the design system's row drawers were found");
            var hand = EditorPartRegistry.Drawers.Keys.Concat(EditorPartRegistry.CoveredBy.Keys).ToList();
            CollectionAssert.IsEmpty(EditorRowBinding.Problems(index, hand, EditorRowRegistry.Drawers.Keys.ToList(), EditorRowRegistry.Sources.Keys.ToList(),
                WallDocumentAccess.FreshFacts(AppDocumentFamilies.Build())));
            int byField = index.AllNodes().SelectMany(n => EditorIndex.AllRows(n.Rows)).Count(r => r.Field != "");
            Assert.GreaterOrEqual(byField, 5, "Style, Mode, Bright light, Under Reduce Motion and Bright light from are bound by `field`");
        }
    }
}
