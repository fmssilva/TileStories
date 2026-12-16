using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The Lab theme import keeps every Unity-ahead row of the shipped asset, and loses no row nor effect pick of it.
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

        // Every row a set holds (place, kind, name) and every style's effect picks: what an import of the shipped asset must give back
        private static List<string> Rows(ThemeAsset asset)
        {
            var rows = new List<string>();
            foreach (var (place, s) in ThemeTableImport.SetsOf(asset))
            {
                if (s == null) continue;
                rows.AddRange(s.colours.Select(t => place + " colours " + t.name));
                rows.AddRange(s.lengths.Select(t => place + " lengths " + t.name));
                rows.AddRange(s.numbers.Select(t => place + " numbers " + t.name));
                rows.AddRange(s.durations.Select(t => place + " durations " + t.name));
                rows.AddRange(s.easings.Select(t => place + " easings " + t.name));
                rows.AddRange(s.fontStyles.Select(t => place + " fontStyles " + t.name));
                rows.AddRange(s.tints.Select(t => place + " tints " + t.name));
                rows.AddRange(s.shadows.Select(t => place + " shadows " + t.name));
                rows.AddRange(s.fadeStops.Select(t => place + " fadeStops " + t.name));
                rows.AddRange(s.gradients.Select(t => place + " gradients " + t.name));
            }
            foreach (var st in asset.Styles)
                rows.AddRange(st.effects.Select(e => "style:" + st.key + " effect " + e.role + " = " + e.preset));
            return rows.OrderBy(r => r).ToList();
        }

        [Test]
        public void AnImport_OfTheShippedAsset_LosesNoRow_AndKeepsEveryStylesEffects()
        {
            var before = Rows(_copy);
            Assert.AreEqual(EffectRoles.All.Count * 2, before.Count(r => r.Contains(" effect ")), "precondition: Glass and Balloons pick every role (U-FX3)");

            ThemeTableImport.Apply(_copy, LabThemeJson.Load().Table);

            CollectionAssert.IsEmpty(before.Except(Rows(_copy)), "a row of the shipped asset the import lost (a Unity-only row: UnityAhead, UnityAdds or kept data)");
        }

        // U-CL K9a (AT-186): a length row reads its unit (an angle in deg: a kit part's tilt) and writes back as the Lab writes it
        [TestCase("-8deg", -8f, ThemeLengthUnit.Deg)]
        [TestCase("18deg", 18f, ThemeLengthUnit.Deg)]
        [TestCase("72px", 72f, ThemeLengthUnit.Px)]
        [TestCase("-6%", -6f, ThemeLengthUnit.Percent)]
        public void ALengthRow_ReadsItsUnit_AndWritesBackTheSame(string text, float value, ThemeLengthUnit unit)
        {
            var length = ThemeTableImport.Length(new TokenDef("--ts-k9a-probe", TokenKind.Lengths, text));
            Assert.AreEqual(value, length.value, 1e-6, text + ": its number");
            Assert.AreEqual(unit, length.unit, text + ": its unit");
            Assert.AreEqual(text, ThemeAssetTable.LengthText(length), text + ": written back");
        }
    }
}
