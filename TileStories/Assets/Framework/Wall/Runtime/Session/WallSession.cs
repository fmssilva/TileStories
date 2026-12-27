// Orchestrates a wall session: config, anchors and live marker edits
// Loads the config, waits for localisation, spawns POI anchors; no position logic (POIPositionResolver decides; a wall-plane place's marker stands MarkerCm in front: UseMarkerCm, from the world container's Marker class).
// The domains above the wall follow its typed lifecycle events. Faces (WallFaces) gives each place its face: its spot and turn on it (U-WORLD-FACES); ApplyFaces = a faces edit (3.1.2, the demo's U and round walls) stands every place again.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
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
        private bool _saidWaiting;

        private MarkerVisualSettings _visualSettings = MarkerVisualSettings.Default();
        private readonly WallSymbolLibraries _symbols = new WallSymbolLibraries();
        public IReadOnlyList<MarkerView> SpawnedMarkers { get; private set; } = System.Array.Empty<MarkerView>();

        public static System.Func<WallSession, IWallDemoStages> DemoStagesFactory { get; set; }

        public IWallDemoStages DemoStages
        {
            get
            {
                AttachDemoStages();
                return _demoStages;
            }
        }
        private IWallDemoStages _demoStages;

        public WallConfigData Config => _config;

        public WallDocuments Documents => _documents ??= new WallDocuments(WallFolder, WallDataSources.ForThisPlayer());
        private WallDocuments _documents;

        public string WallFolder => wallFolder.Split('/')[0];

        public GameObject PoiAnchorPrefab => poiAnchorPrefab;

        public event System.Action MarkersChanged;
        public event System.Action Spawned;
        public event System.Action MarkerLookChanged;
        public event System.Action EffectLookChanged;

        public bool HasMarkerSet { get; private set; }

        private readonly LodSettings _lodPausedForDemo = new LodSettings { enabled = false };

        private List<MarkerView> _wallMarkers = new();

        public LodSettings LodSettings => DemoStages != null && DemoStages.PausesLod ? _lodPausedForDemo : _config?.lod_settings;
        public DisplacementSettings DisplacementSettings => _config?.displacement_settings;
        public OrientationSettings OrientationSettings => _config?.orientation_settings;

public SpriteKeyLibrary WallIconLibrary => _symbols.Icons;
public Transform MarkerSpawnRoot => correctionAnchor != null ? correctionAnchor : transform;

        private readonly WallFaces _faces = new();

        public WallFaces Faces => _faces.Sync(MarkerSpawnRoot, _config?.plane?.faces);

        public SelectFilterSearchSettings SelectFilterSearch => _config?.select_filter_search;

        public MarkerVisualSettings MarkerLook => _visualSettings;

        public WallMarkerStyle MarkerStyle => _visualSettings?.Style ?? WallMarkerStyle.Default;

        private SelectionHighlightController _selectionHighlight;

        public SelectionHighlightController SelectionHighlight => _selectionHighlight;

        private void Awake()
        {
            AttachDemoStages();
            _tracker = GetComponent<IWallTracker>();
            if (_tracker == null)
                Debug.LogError("[WallSession] No IWallTracker component found on this GameObject. Add MockLocalizationProvider or ImmersalWallTracker.");
            WallArSessionHost.Of(this);
            EffectDirector.Of(this);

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

            _selectionHighlight?.Dispose();
            _selectionHighlight = null;
            SelectionEventBus.ResetState();
        }

        private void OnDestroy() => _symbols.Release();

        private IEnumerator LoadConfigCoroutine()
        {
            yield return WallDataSources.ForThisPlayer().Load(WallFolder, loaded => _config = loaded);

            if (_config == null)
                yield break;

            yield return _symbols.Load(_config.wall_id);
            _configLoaded = true;

            RefreshVisualSettings();

            _effectDefaults = _config.effect_defaults;

            Debug.Log($"[WallSession] Loaded '{_config.wall_name}' -- {_config.pois?.Count ?? 0} POIs.");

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
                if (!_saidWaiting) Debug.Log("[WallSession] Localized before config loaded. Waiting for config...");
                _saidWaiting = true;
                return;
            }

            Debug.Assert(_config.pois.Count > 0, "[WallSession] POI list is empty -- nothing to spawn.");
            Debug.Assert(_config.pois.TrueForAll(p => !string.IsNullOrEmpty(p.id)),
                         "[WallSession] One or more POIs have empty ids.");

            Debug.Log($"[WallSession] Wall localised. Spawning {_config.pois.Count} POIs.");
            SpawnPOIs();
        }

        private void AttachDemoStages()
        {
            if (_demoStages != null || DemoStagesFactory == null) return;
            _demoStages = DemoStagesFactory(this);
        }

        private bool AnyDemoOn => DemoStages != null && DemoStages.AnyOn;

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

            if (!ReferenceEquals(markersBefore, SpawnedMarkers)) SelectionEventBus.Clear();
            RaiseMarkersChanged();
        }

        private void RaiseMarkersChanged()
        {
            AttachDemoStages();
            HasMarkerSet = true;
            MarkersChanged?.Invoke();
        }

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

        public void InitialiseMarker(MarkerView view, POIAnchor anchor, HierarchyStyle? styleOverride)
        {
            InitialiseMarkerLook(view, anchor, styleOverride);
            ConfigureBillboard(view.gameObject, anchor.Data.hierarchy_level_key);
        }

        public void InitialiseMarkerLook(MarkerView view, POIAnchor anchor, HierarchyStyle? styleOverride)
        {
            view.Initialise(anchor, _visualSettings, MarkerEffectFlags.None, _effectDefaults, styleOverride);
            view.StandOn(MarkerSpawnRoot);
        }

        private LODController FindLodController()
        {
            var lod = GetComponent<LODController>();
            if (lod == null) lod = FindFirstObjectByType<LODController>();
            return lod;
        }

        public void ApplyLodSettings(LodSettings settings)
        {
            if (_config == null || settings == null) return;
            _config.lod_settings = settings;
        }

        public void ApplyDisplacementSettings(DisplacementSettings settings)
        {
            if (_config == null || settings == null) return;
            _config.displacement_settings = settings;
        }

        private void ConfigureBillboard(GameObject marker, string hierarchyLevelKey)
        {
            var billboard = marker.GetComponentInChildren<MarkerBillboard>();
            if (billboard == null) return;
            string facingModeOverride = MarkerStyle.Levels.ResolveFacingModeOverride(hierarchyLevelKey);
            billboard.Configure(_config.orientation_settings, facingModeOverride, MarkerSpawnRoot);
        }

        private void ReplaceHierarchyLevels(List<HierarchyLevelEntry> hierarchyLevels)
        {
            if (hierarchyLevels == null) return;
            _config.hierarchy_levels = hierarchyLevels;
            if (_visualSettings != null) _visualSettings.Style = WallMarkerStyle.From(_config);
        }

        private void RefreshVisualSettings()
        {
            _symbols.LoadNow(_config.wall_id);
            _visualSettings = MarkerVisualSettings.Resolve(_config, _symbols.Icons, _symbols.Fonts);
            if (!_visualSettings.HasShapeFromConfig)
                Debug.LogWarning("[WallSession] marker_shape missing/invalid - leaving prefab symbol shape unchanged.");
        }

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
            _config.contour_spin_deg_per_s = source.contour_spin_deg_per_s;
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
                var own = marker.GetComponentInParent<POIAnchor>()?.Data;
                if (own != null && !_config.pois.Contains(own)) TakePlaceValues(new List<POIData> { own }, source.pois);
                marker.ReapplyVisuals(_visualSettings);
            }

            AttachDemoStages();
            MarkerLookChanged?.Invoke();

            if (AnyDemoOn) RebuildRunningMarkers();
            else RaiseMarkersChanged();
        }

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
                billboard.SetAuthoredLocalRotation(Faces.Turn(marker.Face) * AuthoredRotationOf(source));
            }
        }

        public static Quaternion AuthoredRotationOf(POIData poi) =>
            Quaternion.Euler(poi.editor_rotation_x_deg, poi.editor_rotation_deg, poi.editor_rotation_z_deg);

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
            RaiseMarkersChanged();
        }

        public void ApplyEffectSettings(EffectDefaults defaults, List<HierarchyLevelEntry> hierarchyLevels)
        {
            if (_config == null || defaults == null) return;

            _config.effect_defaults = defaults;
            _effectDefaults = defaults;
            ReplaceHierarchyLevels(hierarchyLevels);

            foreach (var marker in SpawnedMarkers)
                if (marker != null) marker.ReapplyEffects(defaults);

            AttachDemoStages();
            EffectLookChanged?.Invoke();
            if (AnyDemoOn) RebuildRunningMarkers();
        }

        private void SpawnPOIs()
        {
            AttachDemoStages();
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            _effectDefaults = _config.effect_defaults;
            RefreshVisualSettings();
            _didSpawn = true;
            ReconcileMarkers(out _);
            SpawnedMarkers = _wallMarkers;

            SelectionEventBus.ResetState();
            UpdateSelectionResponders();

            RebuildRunningMarkers();

            stopwatch.Stop();
            Debug.Log($"[WallSession] Ready {_spawnedPOIs.Count}/{_config.pois.Count} POIs in {stopwatch.ElapsedMilliseconds}ms.");

            AttachDemoStages();
            Spawned?.Invoke();
        }

        public void ReconcilePlaces(IReadOnlyList<POIData> pois)
        {
            if (_config == null || pois == null) return;
            TakePlaces(pois);
            if (!_didSpawn || !ReconcileMarkers(out bool removed)) return;
            if (removed) SelectionEventBus.Clear();
            RebuildRunningMarkers();
        }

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

        private static void TakePlaceValues(List<POIData> own, List<POIData> pushed)
        {
            if (own == null || pushed == null) return;
            foreach (var mine in own)
            {
                var from = mine == null ? null : pushed.Find(p => p != null && p.id == mine.id);
                if (from != null && !ReferenceEquals(from, mine)) JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(from), mine);
            }
        }

        public float MarkerCm { get; private set; } = WorldDepth.MarkerCm;

        internal void ApplyFaces(List<WallFace> faces)
        {
            if (_config == null) return;
            _config.plane ??= new WallPlaneData();
            _config.plane.faces = faces ?? new List<WallFace>();
            if (_didSpawn && ReconcileMarkers(out _)) RebuildRunningMarkers();
        }

        public void UseMarkerCm(float cm)
        {
            if (Mathf.Approximately(cm, MarkerCm)) return;
            MarkerCm = cm;
            if (_config != null && _didSpawn && ReconcileMarkers(out _)) RebuildRunningMarkers();
        }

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
            var faces = Faces;
            foreach (var poi in _config.pois)
            {
                if (poi == null) continue;
                byId.TryGetValue(poi.id, out var go);
                if (!POIPositionResolver.TryResolvePosition(poi, out Vector3 dataPos))
                {
                    Debug.LogWarning($"[WallSession] Skipping POI '{poi.id}' -- position could not be resolved.");
                    if (go != null) { _spawnedPOIs.Remove(go); DestroyMarker(go); changed = removed = true; }
                    continue;
                }
                var localPos = faces.Lifted(dataPos, _config.plane != null && _config.plane.w > 0f, MarkerCm, out var face);
                if (go == null) { go = SpawnPlace(poi, localPos, face); changed = true; }
                else
                {
                    var anchor = go.GetComponent<POIAnchor>();
                    if (!ReferenceEquals(anchor.Data, poi)) anchor.Initialise(poi);
                    if (go.transform.localPosition != localPos) { go.transform.localPosition = localPos; changed = true; }
                    var turn = faces.Turn(face) * AuthoredRotationOf(poi);
                    if (go.transform.localRotation != turn)
                    {
                        go.transform.localRotation = turn;
                        go.GetComponentInChildren<MarkerBillboard>()?.SetAuthoredLocalRotation(turn);
                        changed = true;
                    }
                }
                var view = go.GetComponentInChildren<MarkerView>();
                if (view == null) continue;
                view.StackOn(face);
                markers.Add(view);
            }

            _wallMarkers.Clear();
            _wallMarkers.AddRange(markers);
            return changed;
        }

        private static void DestroyMarker(GameObject go)
        {
            if (go == null) return;
            if (Application.isPlaying) Destroy(go);
            else DestroyImmediate(go);
        }

        private GameObject SpawnPlace(POIData poi, Vector3 localPos, Transform face)
        {
            var go = poiAnchorPrefab != null
                ? Instantiate(poiAnchorPrefab, MarkerSpawnRoot)
                : CreateAnchorOnlyObject(MarkerSpawnRoot, poi.id);

            go.transform.localPosition = localPos;
            go.transform.localRotation = Faces.Turn(face) * AuthoredRotationOf(poi);
            go.name = poi.id;

            var anchor = go.GetComponent<POIAnchor>() ?? go.AddComponent<POIAnchor>();
            anchor.Initialise(poi);

            var markerView = go.GetComponentInChildren<MarkerView>();
            if (markerView != null)
                markerView.Initialise(anchor, _visualSettings, MarkerEffectFlags.None, _effectDefaults);

            ConfigureBillboard(go, poi.hierarchy_level_key);
            _spawnedPOIs.Add(go);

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

        private void UpdateSelectionResponders()
        {
            if (!ShouldWireSelectionResponders(_config))
            {
                _selectionHighlight?.Dispose();
                _selectionHighlight = null;
                return;
            }

            _selectionHighlight ??= new SelectionHighlightController(this);
        }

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
