using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    public partial class POIEditorToolWindow
    {
        // HierarchyLevelKeys: WallConfigChecks.HierarchyLevelKeys on the window's config (the checks are pure; the tests call them through here too)
        private List<EditorAlertItem> ValidateHierarchyLevelKeys() => WallConfigChecks.HierarchyLevelKeys(_config);

        // MarkerTaxonomyReferences: WallConfigChecks.MarkerTaxonomyReferences on the window's config (the checks are pure; the tests call them through here too)
        private List<EditorAlertItem> ValidateMarkerTaxonomyReferences() => WallConfigChecks.MarkerTaxonomyReferences(_config);

        // TaxonomyRows: WallConfigChecks.TaxonomyRows on the window's config (the checks are pure; the tests call them through here too)
        private List<EditorAlertItem> ValidateTaxonomyRows() => WallConfigChecks.TaxonomyRows(_config);


        // The level size check (WallConfigChecks.HierarchyLevelSizeRange), kept under its old name for its callers
        internal static List<EditorAlertItem> ValidateHierarchyLevelSizeRange(IEnumerable<global::TileStories.Data.HierarchyLevelEntry> levels) =>
            WallConfigChecks.HierarchyLevelSizeRange(levels);

        // DensityThresholds: WallConfigChecks.DensityThresholds on the window's config (the checks are pure; the tests call them through here too)
        private List<EditorAlertItem> ValidateDensityThresholds() => WallConfigChecks.DensityThresholds(_config);

        // LodBands: WallConfigChecks.LodBands on the window's config (the checks are pure; the tests call them through here too)
        private List<EditorAlertItem> ValidateLodBands() => WallConfigChecks.LodBands(_config);

        // Runs validation after config load and queues a notice dialog if
        // any hierarchy keys are unresolvable/unset or level sizes look out of range
        // or any search-mode string fields are unknown/inert
        // or any POI is missing keywords for a forced search field
        // or the LOD density thresholds are configured backwards.
        private void ValidateAndAlert(string context)
        {
            var issues = WallConfigChecks.All(_config);
            if (issues.Count == 0)
                return;

            string guidance = "Some configuration needs attention. Fix or add the missing entries noted above; affected items fall back to framework defaults at runtime until fixed.";
            EditorNotice.Queue($"Config validation issues ({context})", EditorAlertItem.FormatList(issues, guidance), 0f, NoticeKeys.ConfigValidation);
        }

        // SearchEnumFields: WallConfigChecks.SearchEnumFields on the window's config (the checks are pure; the tests call them through here too)
        private List<EditorAlertItem> ValidateSearchEnumFields() => WallConfigChecks.SearchEnumFields(_config);

        // ForcedSearchFields: WallConfigChecks.ForcedSearchFields on the window's config (the checks are pure; the tests call them through here too)
        private List<EditorAlertItem> ValidateForcedSearchFields() => WallConfigChecks.ForcedSearchFields(_config);

    }
}
