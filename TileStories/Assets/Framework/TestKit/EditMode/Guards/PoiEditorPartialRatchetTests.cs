using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace TileStories.Editor.Tests
{
    // The ratchet on the window's partial class: its legacy files, a list that only shrinks.
    // A new Editor drawer is a static `Draw(EditorPartContext)` in its domain's Editor/ folder (EditorPartRegistry), never a new
    // partial file of the window. A file declaring the partial class that is not listed fails; a listed file that no longer
    // declares it fails too (remove its line), so the list cannot grow back.
    [Category("TestKit")]
    public class PoiEditorPartialRatchetTests
    {
        private const string Root = "Assets";
        private static readonly Regex Declares = new Regex(@"^\s*public\s+partial\s+class\s+POIEditorToolWindow\b", RegexOptions.Multiline);

        // - the window's own files and its legacy drawers (paths under Assets/); moved or rewritten as static drawers with their domains
        private static readonly string[] Legacy =
        {
            "Framework/PoiEditor/Editor/AssetPaths/POIEditorToolWindow.AssetPaths.cs",
            "Framework/PoiEditor/Editor/ConfigData/POIEditorToolWindow.ConfigFileIO.cs",
            "Framework/PoiEditor/Editor/ConfigData/POIEditorToolWindow.ConfigHistory.cs",
            "Framework/PoiEditor/Editor/ConfigData/POIEditorToolWindow.ConfigValidation.cs",
            "Framework/PoiEditor/Editor/DetailCard/POIEditorToolWindow.BlockFieldDrawer.Assets.cs",
            "Framework/PoiEditor/Editor/DetailCard/POIEditorToolWindow.BlockFieldDrawer.References.cs",
            "Framework/PoiEditor/Editor/DetailCard/POIEditorToolWindow.BlockFieldDrawer.Values.cs",
            "Framework/PoiEditor/Editor/DetailCard/POIEditorToolWindow.BlockFieldDrawer.cs",
            "Framework/PoiEditor/Editor/DetailCard/POIEditorToolWindow.BlockTemplates.cs",
            "Framework/PoiEditor/Editor/DetailCard/POIEditorToolWindow.CardComponents.cs",
            "Framework/PoiEditor/Editor/DetailCard/POIEditorToolWindow.CardDefaultMedia.cs",
            "Framework/PoiEditor/Editor/DetailCard/POIEditorToolWindow.CardGlossary.cs",
            "Framework/PoiEditor/Editor/DetailCard/POIEditorToolWindow.CardLocate.cs",
            "Framework/PoiEditor/Editor/DetailCard/POIEditorToolWindow.CardLocateHelp.cs",
            "Framework/PoiEditor/Editor/DetailCard/POIEditorToolWindow.CardNavigation.cs",
            "Framework/PoiEditor/Editor/DetailCard/POIEditorToolWindow.CardNavigationBar.cs",
            "Framework/PoiEditor/Editor/DetailCard/POIEditorToolWindow.CardNavigationBarHelp.cs",
            "Framework/PoiEditor/Editor/DetailCard/POIEditorToolWindow.CardNavigationHelp.cs",
            "Framework/PoiEditor/Editor/DetailCard/POIEditorToolWindow.CardNavigationPreview.cs",
            "Framework/PoiEditor/Editor/DetailCard/POIEditorToolWindow.CardSections.cs",
            "Framework/PoiEditor/Editor/DetailCard/POIEditorToolWindow.CardSectionsHelp.cs",
            "Framework/PoiEditor/Editor/DetailCard/POIEditorToolWindow.CardTexts.cs",
            "Framework/PoiEditor/Editor/DetailCard/POIEditorToolWindow.DetailCard.cs",
            "Framework/PoiEditor/Editor/DetailCard/POIEditorToolWindow.DetailCardHelp.cs",
            "Framework/PoiEditor/Editor/Kit/POIEditorToolWindow.DomainTest.cs",
            "Framework/PoiEditor/Editor/Kit/POIEditorToolWindow.FieldRows.cs",
            "Framework/PoiEditor/Editor/Kit/POIEditorToolWindow.IconButton.cs",
            "Framework/PoiEditor/Editor/Kit/POIEditorToolWindow.ItemListField.cs",
            "Framework/PoiEditor/Editor/Kit/POIEditorToolWindow.RowLayout.cs",
            "Framework/PoiEditor/Editor/Kit/POIEditorToolWindow.SymbolTable.cs",
            "Framework/PoiEditor/Editor/MarkerConfig/POIEditorToolWindow.DemoGridExclusivity.cs",
            "Framework/PoiEditor/Editor/MarkerConfig/POIEditorToolWindow.Displacement.cs",
            "Framework/PoiEditor/Editor/MarkerConfig/POIEditorToolWindow.DisplacementHelp.cs",
            "Framework/PoiEditor/Editor/MarkerConfig/POIEditorToolWindow.Effects.cs",
            "Framework/PoiEditor/Editor/MarkerConfig/POIEditorToolWindow.EffectsHelp.cs",
            "Framework/PoiEditor/Editor/MarkerConfig/POIEditorToolWindow.EffectsTest.cs",
            "Framework/PoiEditor/Editor/MarkerConfig/POIEditorToolWindow.GlobalScene.cs",
            "Framework/PoiEditor/Editor/MarkerConfig/POIEditorToolWindow.HierarchyHelp.cs",
            "Framework/PoiEditor/Editor/MarkerConfig/POIEditorToolWindow.LabelsAndFonts.cs",
            "Framework/PoiEditor/Editor/MarkerConfig/POIEditorToolWindow.LabelsAndFontsHelp.cs",
            "Framework/PoiEditor/Editor/MarkerConfig/POIEditorToolWindow.LodZoom.cs",
            "Framework/PoiEditor/Editor/MarkerConfig/POIEditorToolWindow.LodZoomHelp.cs",
            "Framework/PoiEditor/Editor/MarkerConfig/POIEditorToolWindow.MarkerDesign.cs",
            "Framework/PoiEditor/Editor/MarkerConfig/POIEditorToolWindow.MarkerDesignHelp.cs",
            "Framework/PoiEditor/Editor/MarkerConfig/POIEditorToolWindow.Orientation.cs",
            "Framework/PoiEditor/Editor/MarkerConfig/POIEditorToolWindow.SearchFilter.cs",
            "Framework/PoiEditor/Editor/MarkerConfig/POIEditorToolWindow.SearchFilterHelp.cs",
            "Framework/PoiEditor/Editor/POIEditorToolWindow.Constants.cs",
            "Framework/PoiEditor/Editor/POIEditorToolWindow.cs",
            "Framework/PoiEditor/Editor/Places/POIEditorToolWindow.CardContent.cs",
            "Framework/PoiEditor/Editor/Places/POIEditorToolWindow.CardStarter.cs",
            "Framework/PoiEditor/Editor/Places/POIEditorToolWindow.ComposedBlock.cs",
            "Framework/PoiEditor/Editor/Places/POIEditorToolWindow.ComposedBlockHelp.cs",
            "Framework/PoiEditor/Editor/Places/POIEditorToolWindow.ElementPreview.cs",
            "Framework/PoiEditor/Editor/Places/POIEditorToolWindow.ElementRowEditor.cs",
            "Framework/PoiEditor/Editor/Places/POIEditorToolWindow.MarkerSceneEdit.cs",
            "Framework/PoiEditor/Editor/Places/POIEditorToolWindow.PositionTabs.cs",
            "Framework/PoiEditor/Editor/Places/POIEditorToolWindow.SpecificMarker.cs",
            "Framework/PoiEditor/Editor/RigLifecycle/POIEditorToolWindow.RigLifecycle.cs",
            "Framework/PoiEditor/Editor/Shell/POIEditorToolWindow.Outline.cs",
            "Framework/Services/Editor/Design/POIEditorToolWindow.DesignSystem.cs",
        };

        // The files under Assets/ that declare the window's partial class
        private static List<string> Found()
        {
            return Directory.GetFiles(Root, "*.cs", SearchOption.AllDirectories)
                .Where(path => Declares.IsMatch(File.ReadAllText(path)))
                .Select(path => path.Substring(Root.Length + 1).Replace('\\', '/')).OrderBy(p => p, System.StringComparer.Ordinal).ToList();
        }

        // The found files that are not in the list (new partial files)
        public static List<string> NewPartials(IEnumerable<string> found, ICollection<string> legacy) =>
            found.Where(f => !legacy.Contains(f)).ToList();

        // The listed files that no longer declare the partial class (lines to remove)
        public static List<string> Stale(ICollection<string> found, IEnumerable<string> legacy) =>
            legacy.Where(l => !found.Contains(l)).ToList();

        [Test]
        public void NoNewPartialFileOfTheWindow_AndTheListOnlyShrinks()
        {
            var found = Found();
            Assert.Greater(found.Count, 0, "precondition: the scan reads the window's files");
            CollectionAssert.IsEmpty(NewPartials(found, Legacy), "a new drawer is a static Draw(EditorPartContext) in its domain's Editor/ folder");
            CollectionAssert.IsEmpty(Stale(found, Legacy), "these files no longer declare the partial class: remove their lines");
            Assert.AreEqual(61, Legacy.Length, "the count only goes down");
        }

        [Test]
        public void APlantedNewPartialFile_IsReported_AndALineNoLongerNeeded()
        {
            var found = Found();
            var planted = found.Append("Framework/Stories/Editor/POIEditorToolWindow.Stories.cs").ToList();
            CollectionAssert.AreEqual(new[] { "Framework/Stories/Editor/POIEditorToolWindow.Stories.cs" }, NewPartials(planted, Legacy));
            CollectionAssert.AreEqual(new[] { Legacy[0] }, Stale(found.Where(f => f != Legacy[0]).ToList(), Legacy));
        }
    }
}
