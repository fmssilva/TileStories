using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    public partial class POIEditorToolWindow
    {
        private void SaveAllToJson()
        {
            // Sync current rig positions into config before saving
            CapturePositions(silentWhenRigMissing: true);

            // Non-blocking validation: warn before saving if any POI's
            // hierarchy_level_key does not resolve to a hierarchy_levels entry.
            ValidateAndAlert("before save");

            SaveConfig();
        }

        // Save the wall's documents (the config's files and each record family's): only the files whose canonical text changed are
        // written (WallDataStore), a removed place's file goes, and the developer switches go to Editor state (DevSwitchStore), never
        // into a file
        private void SaveConfig()
        {
            if (_config == null)
            {
                Debug.LogWarning("[POIEditor] Nothing to save.");
                return;
            }

            WallDataSaveResult result;
            AssetDatabase.StartAssetEditing();
            try { result = WallDataStore.Save(_wallDataFolder, Documents, _savedTexts, out var switches, Families); if (result.Refusal == null) DevSwitchStore.Save(WallNameOf(_wallDataFolder), switches); }
            finally { AssetDatabase.StopAssetEditing(); }
            if (result.Refusal != null)
            {
                EditorNotice.Queue("Nothing was saved", result.Refusal + " Give every place its own id made of lower-case letters, digits and _.");
                return;
            }
            AssetDatabase.Refresh();
            _hasUnsavedChanges = false;
            Debug.Log($"[POIEditor] Saved {result.Written.Count} file(s), removed {result.Deleted.Count}, in {_wallDataFolder}");
        }

        // The wall's folder (Apps/<Wall>) from its data folder
        private static string WallFolderOf(string dataFolder)
        {
            string folder = Path.GetDirectoryName((dataFolder ?? "").TrimEnd('/', '\\'))?.Replace("\\", "/");
            return string.IsNullOrWhiteSpace(folder) || !folder.StartsWith("Assets/", System.StringComparison.OrdinalIgnoreCase) ? EditorPaths.DefaultWallFolder : folder;
        }

        // The wall's name (its folder's name, "LivingRoom"): the key of its Editor state
        private static string WallNameOf(string dataFolder) => Path.GetFileName(Path.GetDirectoryName((dataFolder ?? "").TrimEnd('/', '\\')) ?? "");

        // Load the wall's documents (WallDataStore: headers checked, older files migrated, a newer file refuses the load), with its
        // developer switches from Editor state, then today's repairs
        private void LoadConfig()
        {
            var load = WallDataStore.LoadAuthoring(_wallDataFolder, DevSwitchStore.Load(WallNameOf(_wallDataFolder)), Families);
            if (load.Refused.Count > 0 || load.Config == null)
            {
                Debug.LogError("[POIEditor] The wall's data was not loaded: " + string.Join(" ", load.Refused));
                EditorNotice.Queue("The wall's data was not loaded", string.Join("\n", load.Refused));
                return;
            }
            _config = load.Config;
            _savedTexts = load.SavedTexts;
            foreach (string notice in load.Notices) Debug.Log("[POIEditor] " + notice);

            if (_config.category_styles == null) _config.category_styles = new List<CategoryStyleEntry>();
            if (_config.badge_categories == null) _config.badge_categories = new List<BadgeCategoryEntry>();
            if (_config.outline_levels == null) _config.outline_levels = new List<OutlineLevelEntry>();
            if (_config.hierarchy_levels == null) _config.hierarchy_levels = new List<HierarchyLevelEntry>();
            if (_config.pois == null) _config.pois = new List<POIData>();
            if (_config.search_fields == null) _config.search_fields = new List<SearchFieldDefinition>();

            // Ensure every POI has non-null keyword collections (additive fields --
            // may be absent in config.json files written before this field existed).
            foreach (var poi in _config.pois)
            {
                if (poi == null) continue;
                if (poi.search_keywords == null) poi.search_keywords = new List<string>();
                if (poi.search_keyword_fields == null) poi.search_keyword_fields = new List<POISearchKeywordField>();
            }

            // Seed defaults only if genuinely empty (section 13.2) -- a brand-new wall,
            // not one that already has entries the developer chose.
            if (_config.category_styles.Count == 0)
                _config.category_styles.AddRange(DefaultCategoryStyles.Create());

            if (_config.badge_categories.Count == 0)
                _config.badge_categories.AddRange(DefaultBadgeCategories.Create());

            if (_config.outline_levels.Count == 0)
                _config.outline_levels.AddRange(DefaultOutlineLevels.Create());

            // - a hand-edited file can leave a row without a key, or two rows sharing one: fix it here, once,
            //   before the undo baseline, so drawing never has to write the config
            int repairedKeys = TaxonomyRowKeys.RepairKeys(_config);
            if (repairedKeys > 0)
                Debug.Log($"[POIEditor] gave {repairedKeys} taxonomy row(s) a missing or repeated key; Save to keep it");
            // - a card's block-key memory starts at the highest key it holds, so a deleted last block's key is never handed out again
            TaxonomyRowKeys.SeedBlockKeyMemory(_config);
            // - a file without Priority (older, or written by a script) loads 0 = "unset"; store the order the runtime
            //   already gives it, so the Priority cell never rewrites it while drawing (it used to write 1 = top)
            int filledPriorities = FillUnsetLevelPriorities(_config.hierarchy_levels);
            if (filledPriorities > 0)
                Debug.Log($"[POIEditor] set {filledPriorities} hierarchy level Priority value(s) to their row order; Save to keep it");

            EnsureDefaultIconLibraryLoaded();
            TryResolveWallIconLibraryFromConfig();
            TryResolveWallFontLibraryFromConfig();
            InitializeConfigHistory();
            _documentSet = load.Documents;
            _hasUnsavedChanges = repairedKeys + filledPriorities + load.Migrated.Count > 0;

            // Non-blocking validation: warn after load if any POI's
            // hierarchy_level_key does not resolve to a hierarchy_levels entry.
            ValidateAndAlert("after load");

            Debug.Log($"[POIEditor] Loaded {_config.pois.Count} POIs from {_wallDataFolder}");
            Repaint();
        }

        // Give every hierarchy level with an unset Priority (<= 0) the value the runtime already uses for it
        // (MarkerHierarchyResolver.EffectivePriority: its position among the keyed rows), so nothing changes meaning.
        // Returns how many levels were set.
        internal static int FillUnsetLevelPriorities(List<HierarchyLevelEntry> levels)
        {
            if (levels == null) return 0;
            int keyedRow = 0, filled = 0;
            foreach (var level in levels)
            {
                // - count rows exactly as MarkerHierarchyResolver's constructor does: keyed rows only
                if (level == null || string.IsNullOrWhiteSpace(level.key)) continue;
                if (level.priority < 1)
                {
                    level.priority = MarkerHierarchyResolver.EffectivePriority(level.priority, keyedRow);
                    filled++;
                }
                keyedRow++;
            }
            return filled;
        }
    }
}
