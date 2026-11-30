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

        private void SaveConfig()
        {
            if (_config == null)
            {
                Debug.LogWarning("[POIEditor] Nothing to save.");
                return;
            }

            string json = JsonUtility.ToJson(_config, prettyPrint: true);
            File.WriteAllText(_configPath, json);
            AssetDatabase.Refresh();
            _hasUnsavedChanges = false;
            Debug.Log($"[POIEditor] Saved config to {_configPath}");
        }

        private void LoadConfig()
        {
            if (!File.Exists(_configPath))
            {
                Debug.LogError($"[POIEditor] Config not found at {_configPath}");
                return;
            }

            string json = File.ReadAllText(_configPath);
            _config = JsonUtility.FromJson<WallConfigData>(json);

            if (_config == null)
            {
                Debug.LogError("[POIEditor] Failed to parse config.");
                return;
            }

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
            _hasUnsavedChanges = repairedKeys + filledPriorities > 0;

            // Non-blocking validation: warn after load if any POI's
            // hierarchy_level_key does not resolve to a hierarchy_levels entry.
            ValidateAndAlert("after load");

            Debug.Log($"[POIEditor] Loaded {_config.pois.Count} POIs from {_configPath}");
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
                // - count rows exactly as MarkerHierarchyResolver.Configure does: keyed rows only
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

        private void CopyToStreamingAssets()
        {
            if (!File.Exists(_configPath))
            {
                Debug.LogError("[POIEditor] Source config not found.");
                return;
            }

            string dir = Path.GetDirectoryName(_streamingConfigPath);
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);

                                    File.Copy(_configPath, _streamingConfigPath, overwrite: true);
            AssetDatabase.Refresh();
            Debug.Log($"[POIEditor] Copied to StreamingAssets: {_streamingConfigPath}");
        }
    }
}
