using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // Every cell field of the wall's data says what it varies by.
    // (_6.0 section 3, "one shape"; DOMAIN_TEMPLATE: a cell field of a Data record carries [Scoped].)
    // A List<ScopeCell> field of TileStories.Data carries [Scoped] (a kind or its own dimensions), or sits in the list below with its
    // reason: cells keyed by something the scope bar does not hold (a voice by provider, a rule by block kind, a policy by tool).
    [Category("TestKit")]
    public class ScopedCellsGuardTests
    {
        // - "Type.field": the cell fields keyed by something the bar does not hold, each with why
        private static readonly Dictionary<string, string> NotScoped = new()
        {
            ["LiveVoiceSettings.ids"] = "the live voice's ids, keyed by provider and language pair: no dimension of the bar",
            ["TourSettings.kind_rules"] = "what the guide does per block kind, keyed by the kind: no dimension of the bar",
            ["AskSettings.policies"] = "each tool's policy, keyed by the tool's name: no dimension of the bar",
        };

        // "Type.field" for every cell field of the types, and the subset that carries no [Scoped]
        public static (List<string> Cells, List<string> Undeclared) Read(IEnumerable<Type> types)
        {
            var cells = new List<string>();
            var undeclared = new List<string>();
            foreach (var type in types)
                foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                {
                    if (field.FieldType != typeof(List<ScopeCell>)) continue;
                    string id = type.Name + "." + field.Name;
                    cells.Add(id);
                    if (!field.IsDefined(typeof(ScopedAttribute), false)) undeclared.Add(id);
                }
            return (cells.OrderBy(s => s, StringComparer.Ordinal).ToList(), undeclared.OrderBy(s => s, StringComparer.Ordinal).ToList());
        }

        [Test]
        public void EveryCellField_IsScoped_ButTheListedOnes()
        {
            var (cells, undeclared) = Read(typeof(WallConfigData).Assembly.GetTypes());
            Assert.Greater(cells.Count, NotScoped.Count, "precondition: the data's cell fields were read (" + cells.Count + ")");
            CollectionAssert.IsEmpty(undeclared.Where(f => !NotScoped.ContainsKey(f)).ToList(),
                "a cell field that says nothing of what it varies by: mark it [Scoped(kind)] or [Scoped(dimensions)]");
            CollectionAssert.IsEmpty(NotScoped.Keys.Where(k => !undeclared.Contains(k)).ToList(), "a listed field is declared now (or gone): delete its line");
            Assert.IsTrue(NotScoped.Values.All(r => !string.IsNullOrWhiteSpace(r)), "every line says why");
        }

        private class PlantedRecord
        {
            [Scoped(ScopeKind.Design)] public List<ScopeCell> look = new();
            [Scoped(ScopeDimension.Lang)] public List<ScopeCell> voice = new();
            public List<ScopeCell> caption = new();
            public string id = "";
        }

        // The check catches what it is for, on a handed-in record: an undeclared cell field is named, declared ones pass, and a
        // field of another shape is no cell field
        [Test]
        public void APlantedRecord_ItsUndeclaredCellField_IsNamed()
        {
            var (cells, undeclared) = Read(new[] { typeof(PlantedRecord) });
            CollectionAssert.AreEqual(new[] { "PlantedRecord.caption", "PlantedRecord.look", "PlantedRecord.voice" }, cells);
            CollectionAssert.AreEqual(new[] { "PlantedRecord.caption" }, undeclared);
        }
    }
}
