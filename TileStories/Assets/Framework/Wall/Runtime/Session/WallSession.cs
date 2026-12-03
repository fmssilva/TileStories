using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    // Orchestrates a wall session: load config, wait for localisation, spawn POI anchors, and apply live marker edits.
    // No position-deciding logic of its own -- delegates to POIPositionResolver.
    // The domains above the wall follow it through its typed lifecycle events: Find's host (FindHost) re-indexes on MarkersChanged, the
    // card's host (CardHost) holds the card settings, and the developer-only demos attach through the dev hook (IWallDemoStages, filled by
    // TileStories.DevTools) and the Spawned / MarkerLookChanged / EffectLookChanged events. The session names none of them.
    public class WallSession : MonoBehaviour
    {
        [Tooltip("The wall's folder name, e.g. 'LivingRoom': Apps/<Wall>/Data in the Editor, StreamingAssets/<Wall>/index.json on a device")]
        [UnityEngine.Serialization.FormerlySerializedAs("configPath")]
        [SerializeField] private string wallFolder = "LivingRoom";

        [Tooltip("Prefab with a POIAnchor component. Required for runtime spawn.")]
        [SerializeField] private GameObject poiAnchorPrefab;

        [Tooltip("Parent transform for all spawned POIs (PlacementCorrectionAnchor).")]
        [SerializeField] private Transform correctionAnchor;

        private IWallTracker _tracker;
        private WallConfigData _config;
        private EffectDefaults _effectDefaults;
        private readonly List<GameObject> _spawnedPOIs = new();
        private bool _didSpawn;
        private bool _configLoaded;

        // Resolved from config (RefreshVisualSettings), then passed to every marker
        private MarkerVisualSettings _visualSettings = MarkerVisualSettings.Default();
        private SpriteKeyLibrary _wallIconLibrary;
        private FontKeyLibrary _wallFontLibrary;
        // Exposed after SpawnPOIs completes so LODController and other systems
        // can enumerate spawned markers without reaching into WallSession internals.
        public IReadOnlyList<MarkerView> SpawnedMarkers { get; private set; } = System.Array.Empty<MarkerView>();

        // The dev hook (IWallDemoStages): how a session gets its developer-only demo stages. TileStories.DevTools sets it at load (Editor and
        // development builds only); null in a release build, so the wall runs its own markers and no preview grid.
        public static System.Func<WallSession, IWallDemoStages> DemoStagesFactory { get; set; }

        // This session's demo stages (null without the dev hook), made on first use: at Awake, or at the spawn itself when a test spawns a
        // session whose object never woke
        public IWallDemoStages DemoStages
        {
            get
            {
                AttachDemoStages();
                return _demoStages;
            }
        }
        private IWallDemoStages _demoStages;

        // The wall's config as loaded (null until it loads). The hosts above the wall (FindHost, CardHost) and the dev demos read it; the
        // session's own Apply* methods and those hosts' live appliers are the only writers.
        public WallConfigData Config => _config;

        // The wall's record documents (the families born with their own record, as the wall's time): a host reads its family's
        // record here, the session names none of them
        public WallDocuments Documents => _documents ??= new WallDocuments(WallFolder, WallDataSources.ForThisPlayer());
        private WallDocuments _documents;

        // The wall's folder name ("LivingRoom"): its Apps/<Wall> folder and its StreamingAssets folder
        public string WallFolder => wallFolder.Split('/')[0];

        // The marker prefab the wall spawns its POIs from (the dev demos and preview grids spawn theirs from it too)
        public GameObject PoiAnchorPrefab => poiAnchorPrefab;

        // Lifecycle events (typed, owned here; the domains above the wall and the dev demos subscribe):
        // - the running markers, or what they carry (names, levels, keywords, taxonomy), changed: Find re-indexes (FindHost)
        public event System.Action MarkersChanged;
        // - the wall's markers spawned and the running set was decided: the dev preview grids spawn
        public event System.Action Spawned;
        // - a live marker-look edit reached every running marker: the dev preview grids rebuild
        public event System.Action MarkerLookChanged;
        // - a live effect edit reached every running marker: the effects preview grid rebuilds
        public event System.Action EffectLookChanged;

        // True once the running marker set was first announced (MarkersChanged): a host attached later builds from it at once
        public bool HasMarkerSet { get; private set; }

        // LOD switched off, handed to LODController while a demo stage pauses LOD. One fixed
        // object: LODController resets itself whenever the settings object it reads changes.
        private readonly LodSettings _lodPausedForDemo = new LodSettings { enabled = false };

        // The wall's own POI markers; SpawnedMarkers is these, or a demo's while one is on.
        private List<MarkerView> _wallMarkers = new();

        // Read-only access to the wall's LOD settings, used by LODController.
        // May be null until config finishes loading in LoadConfigCoroutine.
        public LodSettings LodSettings => DemoStages != null && DemoStages.PausesLod ? _lodPausedForDemo : _config?.lod_settings;
        // Read-only access to the wall's AR zoom settings (ARZoomController, ARZoomGestureInput).
        public ZoomSettings ZoomSettings => _config?.zoom_settings;
        // Read-only access to the wall's displacement settings (LODController's step 8 reads them every
        // frame, so a new object from ApplyDisplacementSettings takes effect at once).
        public DisplacementSettings DisplacementSettings => _config?.displacement_settings;
        // Read-only access to the wall's marker/label/badge/cluster orientation settings
        // (_2.1_Marker_Orientation.md section 7), consumed by MarkerBillboard.Configure
        // and by LODController for the cluster spawn path. Mirrors DisplacementSettings.
        public OrientationSettings OrientationSettings => _config?.orientation_settings;

// Read-only access to the wall's resolved icon library + calibrated AR spawn
// root, so the cluster system can place aggregates without reaching into
// WallSession internals (mirrors the SpawnedMarkers pattern, spec §6.1).
public SpriteKeyLibrary WallIconLibrary => _wallIconLibrary;
public Transform MarkerSpawnRoot => correctionAnchor != null ? correctionAnchor : transform;

        // The Select, Filter & Search settings (_2.6), read by the selection responders and the search UI
        public SelectFilterSearchSettings SelectFilterSearch => _config?.select_filter_search;

        // The wall's resolved marker look (outline mode, outline levels...): the card's status block draws its
        // colour through the SAME rule as the markers (CardStatusRule -> MarkerVisualResolver)
        public MarkerVisualSettings MarkerLook => _visualSettings;

        // The wall's marker look tables (categories, badges, condition ramp, levels): this wall's own, never shared
        public WallMarkerStyle MarkerStyle => _visualSettings?.Style ?? WallMarkerStyle.Default;

        // Selection responders (spec _2.6 section 11): the highlight / filter dim and zoom-on-select.
        // Created after spawning, disposed in OnDisable so the static SelectionEventBus keeps no stale
        // listeners across scene reloads.
        private SelectionHighlightController _selectionHighlight;
        private ZoomOnSelectController _zoomOnSelect;

        // The highlight controller (null while the domain is switched off), for the search UI and tests
        public SelectionHighlightController SelectionHighlight => _selectionHighlight;

        // The zoom-on-select responder (null without a zoom controller in the scene)
        public ZoomOnSelectController ZoomOnSelect => _zoomOnSelect;

        private void Awake()
        {
            AttachDemoStages();
            _tracker = GetComponent<IWallTracker>();
            if (_tracker == null)
                Debug.LogError("[WallSession] No IWallTracker component found on this GameObject. Add MockLocalizationProvider or ImmersalWallTracker.");

            if (poiAnchorPrefab == null)
                Debug.LogWarning("[WallSession] POI anchor prefab is not assigned. Spawning anchor-only objects until marker view is added.");

            if (correctionAnchor == null)
                Debug.LogWarning("[WallSession] PlacementCorrectionAnchor not assigned. POIs will be parented to this object's transform.");

            StartCoroutine(LoadConfigCoroutine());
        }

        private void OnEnable()
        {
            if (_tracker != null)
                _tracker.OnWallLocalised += HandleWallLocalised;
        }

        private void OnDisable()
        {
            if (_tracker != null)
                _tracker.OnWallLocalised -= HandleWallLocalised;

            // release bus subscriptions and restore all markers to full
            _selectionHighlight?.Dispose();
            _selectionHighlight = null;
            _zoomOnSelect?.Dispose();
            _zoomOnSelect = null;
            SelectionEventBus.ResetState();
        }

        private IEnumerator LoadConfigCoroutine()
        {
            yield return WallDataSources.ForThisPlayer().Load(WallFolder, loaded => _config = loaded);

            if (_config == null)
                yield break;

            _configLoaded = true;

            // Runtime reads only authored config and does no visual design fallbacks.
            // Missing/invalid optional fields degrade to no-op visual behavior.
            RefreshVisualSettings();

            // Capture effect defaults once; passed to every marker on spawn.
            _effectDefaults = _config.effect_defaults;

            Debug.Log($"[WallSession] Loaded '{_config.wall_name}' -- {_config.pois?.Count ?? 0} POIs.");

            // If tracking already has a lock by the time config finishes, spawn immediately
            if (!_didSpawn && _tracker != null && _tracker.IsLocalised)
            {
                HandleWallLocalised(_tracker.CurrentPose);
            }
        }

        private void HandleWallLocalised(UnityEngine.Pose wallPose)
        {
            if (_didSpawn) return;

            if (!_configLoaded || _config == null || _config.pois == null)
            {
                Debug.Log("[WallSession] Localized before config loaded. Waiting for config...");
                return;
            }

            Debug.Assert(_config.pois.Count > 0, "[WallSession] POI list is empty -- nothing to spawn.");
            Debug.Assert(_config.pois.TrueForAll(p => !string.IsNullOrEmpty(p.id)),
                         "[WallSession] One or more POIs have empty ids.");

            Debug.Log($"[WallSession] Wall localised. Spawning {_config.pois.Count} POIs.");
            SpawnPOIs();
        }

        // Make this session's demo stages through the dev hook, once (no hook: none)
        private void AttachDemoStages()
        {
            if (_demoStages != null || DemoStagesFactory == null) return;
            _demoStages = DemoStagesFactory(this);
        }

        private bool AnyDemoOn => DemoStages != null && DemoStages.AnyOn;

        // Decide which markers the wall runs (LOD, displacement, selection, search): a dev demo's alone while one is on (the stages rebuild
        // from the config first), the wall's own otherwise. LOD forgets every decision about the markers that are replaced, a new set
        // clears the selection, and the set is announced (MarkersChanged).
        public void RebuildRunningMarkers()
        {
            AttachDemoStages();
            var markersBefore = SpawnedMarkers;
            var lod = FindLodController();
            if (lod != null) { lod.RestoreAllMarkers(); lod.ClearDisplacement(); }

            var demoMarkers = DemoStages?.Rebuild();
            foreach (var go in _spawnedPOIs)
                if (go != null) go.SetActive(demoMarkers == null);
            SpawnedMarkers = demoMarkers != null ? new List<MarkerView>(demoMarkers) : _wallMarkers;
            if (lod != null) lod.RestoreAllMarkers();

            // - a new marker set is a new search set: nothing stays selected across the swap. The wall's own set staying the wall's own
            //   is no swap: the first live push of a Play run applies every domain once, and it must not close the card being read
            if (!ReferenceEquals(markersBefore, SpawnedMarkers)) SelectionEventBus.Clear();
            RaiseMarkersChanged();
        }

        // Announce that the running markers or what they carry changed (Find re-indexes)
        private void RaiseMarkersChanged()
        {
            AttachDemoStages();
            HasMarkerSet = true;
            MarkersChanged?.Invoke();
        }

        // Swap in new Select, Filter & Search settings on a running wall (FindHost.ApplySearchSettings calls it after taking the keyword
        // vocabulary): the selection responders follow the master switch, the highlight refreshes, and the set is announced (re-index).
        public void ApplySelectFilterSearch(SelectFilterSearchSettings settings)
        {
            if (_config == null) return;

            _config.select_filter_search = settings ?? new SelectFilterSearchSettings();
            if (!_config.select_filter_search.enabled)
                SelectionEventBus.Clear();
            UpdateSelectionResponders();
            _selectionHighlight?.Refresh();
            RaiseMarkersChanged();
        }

        // How a marker the wall did not spawn from its own POIs is set up (a dev demo's): exactly like a wall POI -- the wall's visual
        // settings, effect defaults and orientation -- with an optional level look
        public void InitialiseMarker(MarkerView view, POIAnchor anchor, HierarchyStyle? styleOverride)
        {
            InitialiseMarkerLook(view, anchor, styleOverride);
            ConfigureBillboard(view.gameObject, anchor.Data.hierarchy_level_key);
        }

        // The look part alone (a dev preview grid's cell: the grid faces the camera itself)
        public void InitialiseMarkerLook(MarkerView view, POIAnchor anchor, HierarchyStyle? styleOverride) =>
            view.Initialise(anchor, _visualSettings, MarkerEffectFlags.None, _effectDefaults, styleOverride);

        // The scene's LOD pipeline: on this object in a wall scene, anywhere as a fallback
        private LODController FindLodController()
        {
            var lod = GetComponent<LODController>();
            if (lod == null) lod = FindFirstObjectByType<LODController>();
            return lod;
        }

        // Swap in new LOD settings on a running wall. LODController notices the new object on its
        // next frame, forgets every band/crowding/cluster decision and evaluates with the new rules.
        public void ApplyLodSettings(LodSettings settings)
        {
            if (_config == null || settings == null) return;
            _config.lod_settings = settings;
        }

        // Swap in new zoom settings on a running wall (ARZoomController reads them every frame)
        public void ApplyZoomSettings(ZoomSettings settings)
        {
            if (_config == null || settings == null) return;
            _config.zoom_settings = settings;
        }

        // Swap in new displacement settings on a running wall. LODController notices the new object on its
        // next frame, puts every marker back where it belongs and displaces with the new rules.
        public void ApplyDisplacementSettings(DisplacementSettings settings)
        {
            if (_config == null || settings == null) return;
            _config.displacement_settings = settings;
        }

        // Orient one marker per the wall's OrientationSettings and its level's facing override
        private void ConfigureBillboard(GameObject marker, string hierarchyLevelKey)
        {
            var billboard = marker.GetComponentInChildren<MarkerBillboard>();
            if (billboard == null) return;
            string facingModeOverride = MarkerStyle.Levels.ResolveFacingModeOverride(hierarchyLevelKey);
            billboard.Configure(_config.orientation_settings, facingModeOverride, MarkerSpawnRoot);
        }

        // Keep the config and the markers' level table in step (live Play Mode edits): the markers share the settings object
        private void ReplaceHierarchyLevels(List<HierarchyLevelEntry> hierarchyLevels)
        {
            if (hierarchyLevels == null) return;
            _config.hierarchy_levels = hierarchyLevels;
            if (_visualSettings != null) _visualSettings.Style = WallMarkerStyle.From(_config);
        }

        // Reload the wall icon library and resolve the wall-level
        // marker look. Called at load, at spawn (so a config injected without loading still spawns
        // exactly as configured) and on every live marker change.
        private void RefreshVisualSettings()
        {
            _wallIconLibrary = null;
            if (!string.IsNullOrWhiteSpace(_config.marker_icon_library_resources_path))
            {
                _wallIconLibrary = Resources.Load<SpriteKeyLibrary>(_config.marker_icon_library_resources_path.Trim());
                if (_wallIconLibrary == null)
                    Debug.LogWarning($"[WallSession] marker_icon_library_resources_path '{_config.marker_icon_library_resources_path}' could not be loaded from Resources. Using prefab default icon library.");
            }

            _wallFontLibrary = null;
            if (!string.IsNullOrWhiteSpace(_config.label_font_library_resources_path))
            {
                _wallFontLibrary = Resources.Load<FontKeyLibrary>(_config.label_font_library_resources_path.Trim());
                if (_wallFontLibrary == null)
                    Debug.LogWarning($"[WallSession] label_font_library_resources_path '{_config.label_font_library_resources_path}' could not be loaded from Resources. Using prefab default font library.");
            }

            _visualSettings = MarkerVisualSettings.Resolve(_config, _wallIconLibrary, _wallFontLibrary);
            if (!_visualSettings.HasShapeFromConfig)
                Debug.LogWarning("[WallSession] marker_shape missing/invalid - leaving prefab symbol shape unchanged.");
        }

        // Swap in new marker/badge/outline settings on a running wall: every spawned marker re-applies
        // its visuals (no reveal restart). `source` is the caller's own copy of the config, never the
        // authoring object; its POIs' values are written into the wall's own points by id, so per-POI edits
        // show up and every reader (markers, search, card) keeps reading the one set of points.
        public void ApplyMarkerSettings(WallConfigData source)
        {
            if (_config == null || source == null) return;

            _config.marker_shape = source.marker_shape;
            _config.badge_shape = source.badge_shape;
            _config.marker_outline_mode = source.marker_outline_mode;
            _config.outline_uniform_color_hex = source.outline_uniform_color_hex;
            _config.marker_use_badge = source.marker_use_badge;
            _config.badge_corner = source.badge_corner;
            _config.badge_size_ratio = source.badge_size_ratio;
            _config.ring_size_ratio = source.ring_size_ratio;
            _config.icon_color_hex = source.icon_color_hex;
            _config.icon_size_ratio = source.icon_size_ratio;
            _config.label_gap_ratio = source.label_gap_ratio;
            _config.label_font_size_ratio = source.label_font_size_ratio;
            _config.label_font_key = source.label_font_key;
            _config.label_font_library_resources_path = source.label_font_library_resources_path;
            _config.contour_spin_deg_per_s = source.contour_spin_deg_per_s;
            _config.marker_icon_library_resources_path = source.marker_icon_library_resources_path;
            _config.category_styles = source.category_styles;
            _config.badge_categories = source.badge_categories;
            _config.outline_levels = source.outline_levels;
            _config.outline_preview = source.outline_preview;
            ReplaceHierarchyLevels(source.hierarchy_levels);
            RefreshVisualSettings();

            TakePlaceValues(_config.pois, source.pois);
            foreach (var marker in SpawnedMarkers)
            {
                if (marker == null) continue;
                // - a dev demo's marker runs its own point: it takes the same values by id
                var own = marker.GetComponentInParent<POIAnchor>()?.Data;
                if (own != null && !_config.pois.Contains(own)) TakePlaceValues(new List<POIData> { own }, source.pois);
                marker.ReapplyVisuals(_visualSettings);
            }

            // The dev preview grids reflect the wall's current levels/colours/mode and per-level looks (size, label, spin, reveal):
            // the outline grid, then the effects/hierarchy grid, rebuild on every live marker-look edit (_2.3_Marker_Hierarchy.md section 8)
            AttachDemoStages();
            MarkerLookChanged?.Invoke();

            // The demo field's markers copy each level's look at spawn: rebuild so they follow too.
            if (AnyDemoOn) RebuildRunningMarkers();
            // Names, taxonomy labels and taxonomy keywords are searchable: re-index
            else RaiseMarkersChanged();
        }

        // Swap in new orientation settings on a running wall: every spawned marker is re-pointed at
        // them, with its own level's facing override. Clusters are LODController's job (its
        // ReapplyClusterOrientation). The caller passes its own copy, never the authoring object.
        public void ApplyOrientationSettings(OrientationSettings settings, List<HierarchyLevelEntry> hierarchyLevels)
        {
            if (_config == null || settings == null) return;

            _config.orientation_settings = settings;
            ReplaceHierarchyLevels(hierarchyLevels);

            foreach (var marker in SpawnedMarkers)
            {
                if (marker == null) continue;
                var billboard = marker.GetComponentInChildren<MarkerBillboard>();
                var anchor = marker.GetComponentInParent<POIAnchor>();
                if (billboard == null || anchor?.Data == null) continue;
                billboard.ReapplySettings(settings, MarkerStyle.Levels.ResolveFacingModeOverride(anchor.Data.hierarchy_level_key));
            }
        }

        // Swap in each spawned POI's authored facing (Facing X/Y/Z) on a running wall. Only the three
        // editor_rotation fields are read from `pois` (the caller's own copy); wall_fixed markers turn
        // to the new angle, yaw_only ones take its X/Z tilt, always_facing_camera ignores it.
        public void ApplyPoiFacing(List<POIData> pois)
        {
            if (_config == null || pois == null) return;

            foreach (var marker in SpawnedMarkers)
            {
                if (marker == null) continue;
                var anchor = marker.GetComponentInParent<POIAnchor>();
                var source = anchor?.Data == null ? null : pois.Find(p => p != null && p.id == anchor.Data.id);
                var billboard = marker.GetComponentInChildren<MarkerBillboard>();
                if (source == null || billboard == null) continue;

                anchor.Data.editor_rotation_x_deg = source.editor_rotation_x_deg;
                anchor.Data.editor_rotation_deg = source.editor_rotation_deg;
                anchor.Data.editor_rotation_z_deg = source.editor_rotation_z_deg;
                billboard.SetAuthoredLocalRotation(AuthoredRotationOf(source));
            }
        }

        // A POI's authored facing as a local rotation in the wall frame: the one formula spawn, live edits and place_in_ar (ArPlacementService) share
        public static Quaternion AuthoredRotationOf(POIData poi) =>
            Quaternion.Euler(poi.editor_rotation_x_deg, poi.editor_rotation_deg, poi.editor_rotation_z_deg);

        // Swap which hierarchy level each spawned POI uses, on a running wall: size, label, label
        // style, effects and facing all follow the new level at once (no reveal restart). Only
        // hierarchy_level_key is read from `pois` (the caller's own copy); every other POI field keeps
        // its own domain's live path. Re-applies every matched marker, not only changed ones, so the
        // result never depends on which other live applier ran first in the same push.
        public void ApplyPoiHierarchyLevels(List<POIData> pois)
        {
            if (_config == null || pois == null) return;

            foreach (var marker in SpawnedMarkers)
            {
                if (marker == null) continue;
                var anchor = marker.GetComponentInParent<POIAnchor>();
                var source = anchor?.Data == null ? null : pois.Find(p => p != null && p.id == anchor.Data.id);
                if (source == null) continue;

                anchor.Data.hierarchy_level_key = source.hierarchy_level_key;
                marker.ReapplyVisuals(_visualSettings);
                var billboard = marker.GetComponentInChildren<MarkerBillboard>();
                if (billboard != null)
                    billboard.ReapplySettings(_config.orientation_settings,
                        MarkerStyle.Levels.ResolveFacingModeOverride(source.hierarchy_level_key));
            }
            // A POI's level is searchable and filterable: re-index
            RaiseMarkersChanged();
        }

        // Swap in new effect settings on a running wall: every spawned marker re-applies its effects
        // and the preview grid is rebuilt. The caller passes its own copy, never the authoring object.
        public void ApplyEffectSettings(EffectDefaults defaults, List<HierarchyLevelEntry> hierarchyLevels)
        {
            if (_config == null || defaults == null) return;

            _config.effect_defaults = defaults;
            _effectDefaults = defaults;
            ReplaceHierarchyLevels(hierarchyLevels);

            foreach (var marker in SpawnedMarkers)
                if (marker != null) marker.ReapplyEffects(defaults);

            // The effects preview grid rebuilds (the dev hook), and a demo's markers follow
            AttachDemoStages();
            EffectLookChanged?.Invoke();
            if (AnyDemoOn) RebuildRunningMarkers();
        }

        // The first spawn: the wall's look resolved, every place's marker made (ReconcilePlaces' one path), the selection
        // responders wired, then the running markers announced
        private void SpawnPOIs()
        {
            AttachDemoStages();
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            _effectDefaults = _config.effect_defaults;
            RefreshVisualSettings();
            _didSpawn = true;
            ReconcileMarkers(out _);
            SpawnedMarkers = _wallMarkers;

            // Selection responders first: rebuilding the demos rebuilds the search index, which tells the
            // search UI -- the highlight must already be there to take its result sets
            SelectionEventBus.ResetState();
            UpdateSelectionResponders();

            // The running markers: the wall's own, or a dev demo's while one is on (the dev hook; Editor + development builds only)
            RebuildRunningMarkers();

            stopwatch.Stop();
            Debug.Log($"[WallSession] Ready {_spawnedPOIs.Count}/{_config.pois.Count} POIs in {stopwatch.ElapsedMilliseconds}ms.");

            // The dev preview grids (effects, then outline; Editor + development builds only) spawn on this event
            AttachDemoStages();
            Spawned?.Invoke();
        }

        // Make the wall's places these (a live edit's copy, by id): a known id keeps its own point and takes the new values, a new
        // id joins, a gone id leaves; after the first spawn a new place gets its marker, a gone one's marker is destroyed, a moved
        // one moves, the rest stay as they are. The one way markers come and go after the first spawn.
        public void ReconcilePlaces(IReadOnlyList<POIData> pois)
        {
            if (_config == null || pois == null) return;
            TakePlaces(pois);
            if (!_didSpawn || !ReconcileMarkers(out bool removed)) return;
            // - a gone place cannot stay selected
            if (removed) SelectionEventBus.Clear();
            RebuildRunningMarkers();
        }

        // The wall's own point list becomes `pois`' ids in their order: a known id keeps its object (its values overwritten),
        // a new id's point joins as given
        private void TakePlaces(IReadOnlyList<POIData> pois)
        {
            _config.pois ??= new List<POIData>();
            if (ReferenceEquals(pois, _config.pois)) return;
            var own = new Dictionary<string, POIData>();
            foreach (var p in _config.pois) if (p != null && !string.IsNullOrEmpty(p.id)) own[p.id] = p;
            var next = new List<POIData>();
            foreach (var p in pois)
            {
                if (p == null || string.IsNullOrEmpty(p.id)) continue;
                if (own.TryGetValue(p.id, out var mine))
                {
                    if (!ReferenceEquals(mine, p)) JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(p), mine);
                    next.Add(mine);
                }
                else next.Add(p);
            }
            _config.pois.Clear();
            _config.pois.AddRange(next);
        }

        // Write a pushed copy's values into the matching points by id (none added or removed: the places are ReconcilePlaces')
        private static void TakePlaceValues(List<POIData> own, List<POIData> pushed)
        {
            if (own == null || pushed == null) return;
            foreach (var mine in own)
            {
                var from = mine == null ? null : pushed.Find(p => p != null && p.id == mine.id);
                if (from != null && !ReferenceEquals(from, mine)) JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(from), mine);
            }
        }

        // Bring the wall's markers in line with its places: destroy a gone place's, make a new place's, move a moved one's, point
        // each anchor at the wall's own point. Returns whether the set or a position changed (removed: a marker went).
        private bool ReconcileMarkers(out bool removed)
        {
            removed = false;
            var ids = new HashSet<string>();
            foreach (var p in _config.pois) if (p != null) ids.Add(p.id);
            var byId = new Dictionary<string, GameObject>();
            bool changed = false;
            for (int i = _spawnedPOIs.Count - 1; i >= 0; i--)
            {
                var go = _spawnedPOIs[i];
                string id = go != null ? go.GetComponent<POIAnchor>()?.Data?.id : null;
                if (go != null && id != null && ids.Contains(id) && !byId.ContainsKey(id)) { byId[id] = go; continue; }
                DestroyMarker(go);
                _spawnedPOIs.RemoveAt(i);
                changed = removed = true;
            }

            var markers = new List<MarkerView>();
            foreach (var poi in _config.pois)
            {
                if (poi == null) continue;
                byId.TryGetValue(poi.id, out var go);
                // Resolve position via the dedicated resolver (no position logic in this class)
                if (!POIPositionResolver.TryResolvePosition(poi, out Vector3 localPos))
                {
                    Debug.LogWarning($"[WallSession] Skipping POI '{poi.id}' -- position could not be resolved.");
                    if (go != null) { _spawnedPOIs.Remove(go); DestroyMarker(go); changed = removed = true; }
                    continue;
                }
                if (go == null) { go = SpawnPlace(poi, localPos); changed = true; }
                else
                {
                    var anchor = go.GetComponent<POIAnchor>();
                    if (!ReferenceEquals(anchor.Data, poi)) anchor.Initialise(poi);
                    if (go.transform.localPosition != localPos) { go.transform.localPosition = localPos; changed = true; }
                }
                var view = go.GetComponentInChildren<MarkerView>();
                if (view != null) markers.Add(view);
            }

            // - the list object stays the wall's own (a same set is no swap for RebuildRunningMarkers: the selection stays)
            _wallMarkers.Clear();
            _wallMarkers.AddRange(markers);
            return changed;
        }

        // A gone place's marker leaves the scene (a test's wall in Edit Mode included)
        private static void DestroyMarker(GameObject go)
        {
            if (go == null) return;
            if (Application.isPlaying) Destroy(go);
            else DestroyImmediate(go);
        }

        // One place's marker: the prefab at its spot, its authored facing, the wall's look and orientation
        private GameObject SpawnPlace(POIData poi, Vector3 localPos)
        {
            // Instantiate new marker from prefab (always fresh, no reuse logic)
            var go = poiAnchorPrefab != null
                ? Instantiate(poiAnchorPrefab, MarkerSpawnRoot)
                : CreateAnchorOnlyObject(MarkerSpawnRoot, poi.id);

            go.transform.localPosition = localPos;
            // The POI's authored editor rotation, so MarkerBillboard.Configure (below) captures it as the "authored" rotation
            // wall_fixed uses fully and yaw_only uses partially (X/Z) (_2.1_Marker_Orientation.md section 13 point 2)
            go.transform.localRotation = AuthoredRotationOf(poi);
            go.name = poi.id;

            var anchor = go.GetComponent<POIAnchor>() ?? go.AddComponent<POIAnchor>();
            anchor.Initialise(poi);

            var markerView = go.GetComponentInChildren<MarkerView>();
            if (markerView != null)
                markerView.Initialise(anchor, _visualSettings, MarkerEffectFlags.None, _effectDefaults);

            // Orient this marker per the wall's OrientationSettings (_2.1_Marker_Orientation.md section 13)
            ConfigureBillboard(go, poi.hierarchy_level_key);
            _spawnedPOIs.Add(go);

            // Per-POI placement detail: only with TileStories > Detail Logs > Wall ticked (one line per POI per spawn)
            if (DevLog.IsOn(LogDomain.Wall))
            {
                var cam = Camera.main;
                if (cam != null)
                {
                    var toMarker = go.transform.position - cam.transform.position;
                    float forwardDot = Vector3.Dot(cam.transform.forward, toMarker.normalized);
                    DevLog.Detail(LogDomain.Wall, $"[WallSession] POI ready id={poi.id} localPos={localPos} dist={toMarker.magnitude:F2}m inFront={forwardDot > 0f} dot={forwardDot:F3}");
                }
                else
                    DevLog.Detail(LogDomain.Wall, $"[WallSession] POI ready id={poi.id} localPos={localPos} (no Camera.main found)");
            }
            return go;
        }

        // Create the selection responders while the Select, Filter & Search domain is on, dispose them
        // while it is off (the master switch, also live)
        private void UpdateSelectionResponders()
        {
            if (!ShouldWireSelectionResponders(_config))
            {
                _selectionHighlight?.Dispose();
                _selectionHighlight = null;
                _zoomOnSelect?.Dispose();
                _zoomOnSelect = null;
                return;
            }

            _selectionHighlight ??= new SelectionHighlightController(this);
            if (_zoomOnSelect == null)
            {
                // - scene singleton on its own rig (explicit != null, never ??: a missing component can be Unity's "fake null")
                var zoom = GetComponent<ARZoomController>();
                if (zoom == null) zoom = FindFirstObjectByType<ARZoomController>();
                if (zoom != null) _zoomOnSelect = new ZoomOnSelectController(this, zoom);
            }
        }

        // The master switch: pure so the rule is testable without a scene
        internal static bool ShouldWireSelectionResponders(WallConfigData config) =>
            config?.select_filter_search == null || config.select_filter_search.enabled;

        private static GameObject CreateAnchorOnlyObject(Transform parent, string poiId)
        {
            var go = new GameObject($"POI_{poiId}_Anchor");
            go.transform.SetParent(parent);
            return go;
        }
    }
}