using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The Lab theme import keeps every Unity-ahead row of the shipped asset.
    // Each set, each kind, its value, role and state: none lost, none reset to the Lab's. Run on a copy of the shipped asset (never saved).
    [Category("Services")]
    public class ThemeTableImportTests
    {
        private ThemeAsset _copy;

        [SetUp]
        public void CopyTheShippedTheme() =>
            _copy = Object.Instantiate(AssetDatabase.LoadAssetAtPath<ThemeAsset>(ThemeTableImport.AssetPath));

        [TearDown]
        public void DropTheCopy() => Object.DestroyImmediate(_copy);

        private static string Line(ThemeTableImport.AheadRow r) => r.Place + " " + r.Kind + " " + r.Name + " = " + r.Text;

        [Test]
        public void AnImport_KeepsEveryUnityAheadRow_AndThePageOpenDuration()
        {
            var before = ThemeTableImport.AheadRows(ThemeTableImport.SetsOf(_copy)).Select(Line).OrderBy(l => l).ToList();
            Assert.Greater(before.Count, 100, "precondition: the shipped asset holds the Unity-ahead rows");
            var pageOpen = _copy.Shared.durations.Single(t => t.name == "--ts-duration-page-open");
            var table = LabThemeJson.Load().Table;
            var lab = table.Shared.Find("--ts-duration-page-open");
            Assert.IsNotNull(lab, "precondition: the Lab writes the page-open duration");
            Assert.AreNotEqual(pageOpen.value + "s", lab.Value, "precondition: the Lab's page-open differs from Unity's (AT-C1)");

            ThemeTableImport.Apply(_copy, table);

            var after = ThemeTableImport.AheadRows(ThemeTableImport.SetsOf(_copy)).Select(Line).OrderBy(l => l).ToList();
            CollectionAssert.IsEmpty(before.Except(after), "a Unity-ahead row lost or changed by the import");
            CollectionAssert.IsEmpty(after.Except(before), "a Unity-ahead row the asset did not hold");
            Assert.AreEqual(pageOpen.value, _copy.Shared.durations.Single(t => t.name == "--ts-duration-page-open").value, "the page opens on Unity's duration");
        }
    }
}
