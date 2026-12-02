using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // Every visitor text of the wall's data is word cells.
    // (_6.0 section 3, "Words: one shape"; I_data_and_assets section 3.)
    // A field of TileStories.Data is visitor text when it is marked [VisitorText] or holds a {lang, value} list (LocalizedEntry: that
    // shape only ever holds visitor words); it must be a List<ScopeCell> (`[{key, value}]`, key `<lang>` or `<lang>|<audience>`).
    // Today's other shapes are the shrink-only list below, each with the block that migrates it; a new field joins none of them.
    [Category("TestKit")]
    public class WordCellsGuardTests
    {
        // - "Type.field": the visitor texts not yet in word cells, each with the block that migrates it
        private static readonly Dictionary<string, string> NotYetCells = new()
        {
            ["BlockFieldValue.text"] = "the card block texts: cells at M2a (place 1 -> 2)",
            ["BlockItemFieldValue.text"] = "the card block items' texts: cells at M2a (place 1 -> 2)",
            ["BlockFieldValue.asset_by_language"] = "a block's media by language: the media id at M2a (media records)",
            ["BlockItemFieldValue.asset_by_language"] = "a block item's media by language: the media id at M2a (media records)",
            ["CardNavBarItem.label"] = "the card navigation bar's labels: cells at M2a (the card's words)",
            ["GlossaryEntry.definition"] = "the glossary's definitions: cells at M2a (the card's words)",
            ["GlossaryEntry.term"] = "the glossary's terms: cells at M2a (the card's words)",
            ["CategoryStyleEntry.label_by_language"] = "the category names per language: cells at M3 (marker labels)",
            ["CategoryStyleEntry.label"] = "the category names: cells at M3 (marker labels)",
            ["BadgeCategoryEntry.label"] = "the badge names (filter chips, search): cells at M3 (marker labels)",
            ["OutlineLevelEntry.label"] = "the status names (filter chips, card status, search): cells at M3 (marker labels)",
            ["POIData.name"] = "the places' names: cells at M3",
            ["POIData.summary"] = "the places' summaries: cells at M3",
            ["SearchFieldDefinition.label"] = "the search fields' names (the filter tray's group titles): cells at M10 (find.json)",
        };

        private static bool IsCells(Type t) => t == typeof(List<ScopeCell>);

        private static bool IsLangValueList(Type t) => t == typeof(List<LocalizedEntry>);

        // "Type.field" for every visitor-text field of the types (marked, or a {lang, value} list), and the subset not in word cells
        public static (List<string> VisitorText, List<string> NotCells) Read(IEnumerable<Type> types)
        {
            var visitor = new List<string>();
            var notCells = new List<string>();
            foreach (var type in types)
                foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                {
                    if (!field.IsDefined(typeof(VisitorTextAttribute), false) && !IsLangValueList(field.FieldType)) continue;
                    string id = type.Name + "." + field.Name;
                    visitor.Add(id);
                    if (!IsCells(field.FieldType)) notCells.Add(id);
                }
            return (visitor.OrderBy(s => s, StringComparer.Ordinal).ToList(), notCells.OrderBy(s => s, StringComparer.Ordinal).ToList());
        }

        [Test]
        public void EveryVisitorText_IsWordCells_ButTodaysListedShapes()
        {
            var (visitor, notCells) = Read(typeof(WallConfigData).Assembly.GetTypes());
            Assert.GreaterOrEqual(visitor.Count, NotYetCells.Count, "precondition: the data's visitor texts were read (" + visitor.Count + ")");
            var unlisted = notCells.Where(f => !NotYetCells.ContainsKey(f)).ToList();
            CollectionAssert.IsEmpty(unlisted, "a visitor text that is not word cells: make it List<ScopeCell> ([{key, value}])");
            CollectionAssert.IsEmpty(NotYetCells.Keys.Where(k => !notCells.Contains(k)).ToList(), "a listed field is word cells now (or gone): delete its line");
            Assert.IsTrue(NotYetCells.Values.All(b => !string.IsNullOrWhiteSpace(b)), "every line names its block");
        }

        private class PlantedRecord
        {
            [VisitorText] public string title = "";
            [VisitorText] public List<ScopeCell> line = new();
            public List<LocalizedEntry> caption = new();
            public string id = "";
            public List<ScopeCell> design = new();
        }

        // The check catches what it is for, on a handed-in record: a marked plain string and a {lang, value} list are red, marked
        // cells pass, and an unmarked field is not visitor text
        [Test]
        public void APlantedRecord_ItsPlainAndLangValueTexts_AreNamed()
        {
            var (visitor, notCells) = Read(new[] { typeof(PlantedRecord) });
            CollectionAssert.AreEqual(new[] { "PlantedRecord.caption", "PlantedRecord.line", "PlantedRecord.title" }, visitor);
            CollectionAssert.AreEqual(new[] { "PlantedRecord.caption", "PlantedRecord.title" }, notCells);
        }
    }
}
