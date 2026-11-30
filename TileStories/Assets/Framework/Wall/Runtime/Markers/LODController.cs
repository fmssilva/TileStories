using System.Collections.Generic;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    // Core invariant (spec §2): every distance value in this domain is the real
    // 3D Euclidean distance from the camera to that specific marker's world
    // undisplaced position (Vector3.Distance(camera.position, marker.UndisplacedWorldPosition)),
    // never a shared "distance to wall plane" reused across markers. This makes
    // the "standing close, looking sideways at a wide wall" scenario resolve
    // correctly — a marker 15m to the side has a genuinely large distance and
    // therefore gets thinned/shrunk like any other far marker.
    //
    // Runs a periodic 7-step evaluation pipeline (spec §4):
    // 1. Frustum cull (§8) — skip markers outside camera FOV + margin
    // 2. Effective distance (§10: real distance / zoom factor)
    // 3. LOD band lookup (§3 explicit three-row scan) with hysteresis (§7)
    // 4. Density evaluation (§5: screen-space neighbor counts)
    // 5. Density response (§6: select_hide / cluster / shrink_and_fade / hybrid)
    // 6. Count-cap truncation (§4 step 5: cap on visual units, not raw POI count)
    // 7. Apply visibility (§4 step 6: SetVisible with soft transition fade)
    //
    // Static methods (FindBand, FindBandWithHysteresis, DensityFactor, DefaultBands)
    // are pure and Tier-0 testable without a scene. Instance methods require a
    // Camera reference and spawned markers.
    public class LODController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private WallSession _wallSession;
        [SerializeField] private Camera _camera;

                // Runtime state
        private LodSettings _settings;
        private float _timer;
        private readonly Dictionary<string, LodBand> _bandCache = new();
        private readonly Dictionary<string, float> _prevEffectiveDistance = new();
        // Density-response hysteresis (§7, Decision 7): committed density state
        // per PoiId. Persists across Evaluate() cycles because units are
        // rebuilt each cycle but the threshold-crossing decision must not flicker.
        private readonly Dictionary<string, DensityHysteresisState> _densityHysteresis = new();
        // Snapshot of the last EvaluateDensity() result (spec section 5/11), keyed
        // by PoiId. LOD is the only writer of density state; callers (ZoomOnSelectController,
        // spec section 11) read a stable snapshot instead of re-running the O(n^2)
        // density math for a single tap.
        private Dictionary<string, int> _lastNeighborCounts = new();

        // Cluster lifecycle (spec §6.1): live cluster view instances pooled across
        // Evaluate() cycles so a dense-region aggregate fades rather than popping.
        private readonly List<MarkerClusterView> _activeClusterViews = new();
        [SerializeField] private GameObject _clusterPrefab;

        // Cluster lifecycle state (spec §6.1): pooled aggregate views + per-signature
        // band-index cache (hysteresis) + per-view dissolve-grace miss counters.
                private readonly Dictionary<string, LodBand> _clusterBandCache = new();
        private readonly Dictionary<MarkerClusterView, int> _clusterDissolveMisses = new();

        // Step 8 (spec _2.5 section 8): displacement settings + stability states.
        // _dispSettings resolved lazily from WallSession (config may load after Start).
        // _displacementStability persists group membership across Evaluate() cycles;
        // Block 7 commits membership through a 2-cycle gate (see
        // MarkerOverlapResolver.CommitGroupMembership, mirroring CommitDensityState).
        private DisplacementSettings _dispSettings;
        private readonly Dictionary<string, DisplacementStabilityState> _displacementStability = new();

        // True once step 8 has moved anything, so switching Displacement off puts every marker back once.
        private bool _displacementApplied;

        // What the last displacement cycle decided (the POI Editor's live readout); null while it is off.
        public DisplacementStats LastDisplacementStats { get; private set; }

        // Orientation settings (_2.1_Marker_Orientation.md section 13), resolved lazily
        // alongside LOD/displacement. _effectiveClusterOrientation is computed once when
        // the wall settings reference changes, not per spawn -- cluster views are pooled
        // and re-used, so recomputing per-spawn would be wasted work on every reuse.
        private OrientationSettings _orientationSettings;
        private OrientationSettings _effectiveClusterOrientation;

        // True once Evaluate() has hidden/shrunk/clustered anything, so switching LOD off restores once.
        private bool _lodStateApplied;

        // What the last evaluation decided (the POI Editor's live LOD readout); null while LOD is off
        // or nothing was evaluated since the markers were restored.
        public LodStats LastStats { get; private set; }

        private void Awake()
        {
            if (_wallSession == null)
                _wallSession = GetComponent<WallSession>();
            if (_camera == null)
                _camera = Camera.main;
        }

        private void Update()
        {
            // Cheap reference check every frame: a live Play Mode edit swaps the wall's settings
            // object, and the new one must take effect (and reset LOD state) right away.
            EnsureSettings();
            if (_settings == null) return;

            // LOD switched off while markers were thinned/clustered: put every marker back once.
            if (!_settings.enabled && _lodStateApplied)
                RestoreAllMarkers();

            // Displacement switched off while markers were moved: put every marker back once.
            bool dispEnabled = _dispSettings?.enabled ?? false;
            if (!dispEnabled && _displacementApplied)
                ClearDisplacement();

            // Displacement runs independently of LOD -- only skip if both are disabled
            // (spec _2.5 section 8).
            bool lodEnabled = _settings.enabled;
            if (!lodEnabled && !dispEnabled) return;

            var markers = _wallSession?.SpawnedMarkers;
            if (markers == null || markers.Count == 0) return;

            _timer += Time.deltaTime;
            if (_timer < _settings.evaluation_interval_s) return;
            _timer = 0f;

            Evaluate();
        }

        // Lazily read settings from WallSession (config may load after Start).
        private void EnsureSettings()
        {
            var lodSettings = _wallSession?.LodSettings;
            if (lodSettings != null && !ReferenceEquals(lodSettings, _settings))
            {
                // - new settings = new rules: drop every remembered band/density/cluster decision
                //   and show the wall untouched until the next Evaluate() decides again
                if (_settings != null) RestoreAllMarkers();
                _settings = lodSettings;
                _bandCache.Clear();
                _prevEffectiveDistance.Clear();
                _densityHysteresis.Clear();
                _clusterBandCache.Clear();
                _clusterDissolveMisses.Clear();
            }

            // Resolve displacement settings alongside LOD settings (spec _2.5 section 8).
            // Clear stability counters when the config reference changes (e.g. config reload).
            var dispSettings = _wallSession?.DisplacementSettings;
            if (dispSettings != null && !ReferenceEquals(dispSettings, _dispSettings))
            {
                // - new settings = new rules: every marker starts again from where it really is
                if (_dispSettings != null) ClearDisplacement();
                _dispSettings = dispSettings;
                _displacementStability.Clear();
            }

            ResolveClusterOrientation();
        }

        // Resolve orientation settings alongside LOD/displacement (section 13).
        // Effective cluster settings are computed once here, not per spawn: clusters
        // are dynamic LOD aggregates with no authored per-POI rotation, so they always
        // face the camera (facing_mode is forced, never inherited/configurable for
        // clusters); only vertical alignment is developer-choosable, via
        // cluster_vertical_alignment_mode ("inherit" = the wall's own vertical_alignment_mode).
        private void ResolveClusterOrientation()
        {
            var orientationSettings = _wallSession?.OrientationSettings;
            if (orientationSettings != null && !ReferenceEquals(orientationSettings, _orientationSettings))
            {
                _orientationSettings = orientationSettings;
                string clusterVerticalMode = _orientationSettings.cluster_vertical_alignment_mode == "inherit"
                    ? _orientationSettings.vertical_alignment_mode
                    : _orientationSettings.cluster_vertical_alignment_mode;
                _effectiveClusterOrientation = new OrientationSettings(_orientationSettings)
                {
                    vertical_alignment_mode = clusterVerticalMode,
                    facing_mode = "always_facing_camera"
                };
            }
        }

        // Undo every LOD decision on the markers: all visible at full size and opacity, every
        // cluster aggregate removed. Used when LOD is switched off or its settings are replaced.
        public void RestoreAllMarkers()
        {
            foreach (var marker in GetMarkers())
            {
                marker.SetDensityFactor(1f, 0f);
                marker.SetVisible(true, 0f);
            }
            foreach (var view in _activeClusterViews)
            {
                if (view == null) continue;
                if (Application.isPlaying) Destroy(view.gameObject);
                else DestroyImmediate(view.gameObject);
            }
            _activeClusterViews.Clear();
            _clusterDissolveMisses.Clear();
            _clusterBandCache.Clear();
            _lodStateApplied = false;
            LastStats = null;
        }

        // Undo every displacement decision: labels and markers back in place, labels shown, no leader lines.
        public void ClearDisplacement()
        {
            MarkerOverlapResolver.ClearAll(GetMarkers());
            _displacementStability.Clear();
            _displacementApplied = false;
            LastDisplacementStats = null;
        }

        // Live Play Mode edit of the orientation settings: recompute the effective cluster settings
        // and hand them to every cluster already on screen (new clusters pick them up on spawn).
        public void ReapplyClusterOrientation()
        {
            ResolveClusterOrientation();
            if (_effectiveClusterOrientation == null) return;
            foreach (var view in _activeClusterViews)
            {
                var billboard = view != null ? view.GetComponent<MarkerBillboard>() : null;
                if (billboard != null) billboard.ReapplySettings(_effectiveClusterOrientation, "");
            }
        }

        // ------------------------------------------------------------------
        // 8-step pipeline (spec §4 + _2.5 section 8: displacement is step 8)
        // ------------------------------------------------------------------

        public void Evaluate()
        {
            if (_settings == null || _wallSession == null) return;

            bool lodEnabled = _settings.enabled;
            bool dispEnabled = _dispSettings?.enabled ?? false;
            if (!lodEnabled && !dispEnabled) return;

            List<VisualUnit> visualUnits;

            if (lodEnabled)
            {
                var allMarkers = GetMarkers();
                if (allMarkers.Count == 0) return;

                // Step 1: Frustum cull (§8) — skip markers outside camera FOV + margin
                var frustumVisible = FrustumCull(allMarkers);

                // Step 2: Effective distance (§10: real distance / zoom factor)
                var distances = ComputeEffectiveDistances(frustumVisible);

                // Step 3: LOD band lookup with hysteresis (§3, §7)
                var bands = AssignBands(distances);

                // Step 4: Density evaluation (§5)
                var neighborCounts = EvaluateDensity(frustumVisible);
                // Retain for GetNeighborCount() (spec section 11); LOD is the only writer.
                _lastNeighborCounts = neighborCounts;

                // Step 5: Create visual units + apply density response (§6)
                visualUnits = ApplyDensityResponse(frustumVisible, allMarkers, bands, distances, neighborCounts);

                // Step 5b: Cluster aggregate reconciliation (spec §6.1) -- collapse dense
                // regions of Clustered units into pooled MarkerClusterView aggregates.
                ReconcileClusters(ref visualUnits);

                // Step 6: Count-cap truncation (§4 step 5)
                ApplyCountCap(visualUnits, bands);

                // Step 7: Apply visibility with soft transition (§4 step 6, §7)
                ApplyVisibility(visualUnits);
                LastStats = LodStats.From(visualUnits, _settings.bands != null && _settings.bands.Count > 0
                    ? _settings.bands : LodSettings.DefaultBands(), ARZoomState.ZoomFactor);
            }
            else
            {
                LastStats = null;
                // LOD disabled — passthrough: every spawned marker is a visible
                // unit. Displacement still runs (e.g. small wall with dense POIs
                // where distance-based thinning isn't useful but overlap still occurs).
                var allMarkers = GetMarkers();
                visualUnits = BuildPassthroughVisualUnits(allMarkers);
            }

            // Step 8: Apply displacement offsets (spec _2.5 section 8) on whatever
            // VisualUnits survived step 7 (or the passthrough if LOD is disabled).
            // Hidden units and cluster aggregates are reset there, never moved (MarkerOverlapResolver.TakesPart).
            if (dispEnabled && _camera != null)
            {
                LastDisplacementStats = MarkerOverlapResolver.ApplyDisplacement(
                    visualUnits, _camera, _dispSettings, _displacementStability);
                _displacementApplied = true;
            }
        }

        // Build VisualUnits for the LOD-disabled passthrough path: every spawned
        // marker is a visible unit with priority from the hierarchy resolver.
        // Tier-0 testable (static, no scene/MonoBehaviour required).
        public static List<VisualUnit> BuildPassthroughVisualUnits(List<MarkerView> allMarkers)
        {
            var units = new List<VisualUnit>(allMarkers.Count);
            foreach (var marker in allMarkers)
            {
                if (marker == null) continue;
                var unit = new VisualUnit
                {
                    marker = marker,
                    poiId = marker.PoiId,
                    worldPosition = marker.UndisplacedWorldPosition,
                    isVisible = true,
                    hierarchyLevelIndex = MarkerHierarchyResolver.GetLevelPriority(marker.HierarchyLevelKey)
                };
                units.Add(unit);
            }
            return units;
        }

        // Returns the screen-space neighbour count (spec section 5/11) the last
        // Evaluate() computed for a POI, or null if it was frustum-culled / not yet
        // evaluated this cycle. Used by ZoomOnSelectController to gate auto-zoom.
        public int? GetNeighborCount(string poiId)
        {
            return _lastNeighborCounts.TryGetValue(poiId, out var n) ? (int?)n : null;
        }

        // Step 1: Frustum cull (§8). Returns markers whose screen position
        // is within the viewport expanded by fov_culling_margin_deg.
        public List<MarkerView> FrustumCull(List<MarkerView> markers)
        {
            if (!_settings.frustum_culling_enabled)
                return new List<MarkerView>(markers);

            var cam = _camera;
            if (cam == null) return new List<MarkerView>();

            // Convert degree margin to viewport fraction.
            // At viewport edge (y=0 or 1), angle from center = fov/2.
            // Margin pushes the effective FOV boundary outward.
            float halfFovRad = Mathf.Deg2Rad * cam.fieldOfView * 0.5f;
            float marginRad = Mathf.Deg2Rad * _settings.fov_culling_margin_deg;
            float viewportMargin = Mathf.Tan(halfFovRad + marginRad) / (2f * Mathf.Tan(halfFovRad));

            var result = new List<MarkerView>(markers.Count);
            foreach (var marker in markers)
            {
                if (marker == null) continue;
                var viewportPos = cam.WorldToViewportPoint(marker.UndisplacedWorldPosition);
                if (viewportPos.z < 0) continue; // behind camera
                if (viewportPos.x < -viewportMargin || viewportPos.x > 1f + viewportMargin) continue;
                if (viewportPos.y < -viewportMargin || viewportPos.y > 1f + viewportMargin) continue;
                result.Add(marker);
            }

            return result;
        }

        // Step 2: Effective distance (§10: real distance / zoom factor).
        // Per the core invariant (§2), distance is per-marker Euclidean.
        public Dictionary<string, float> ComputeEffectiveDistances(List<MarkerView> markers)
        {
            var result = new Dictionary<string, float>(markers.Count);
            var cam = _camera;
            if (cam == null) return result;

            // ARZoomState.ZoomFactor defaults to 1f (no zoom) when
            // ARZoomController hasn't been set up yet (Phase 6+).
            float zoomFactor = ARZoomState.ZoomFactor;
            if (zoomFactor <= 0f) zoomFactor = 1f;

            foreach (var marker in markers)
            {
                if (marker == null) continue;
                float realDistance = Vector3.Distance(cam.transform.position, marker.UndisplacedWorldPosition);
                result[marker.PoiId] = realDistance / zoomFactor;
            }

            return result;
        }

        // Step 3: Band lookup with hysteresis (§3, §7).
        // Uses _bandCache to remember each marker's previous band.
        public Dictionary<string, LodBand> AssignBands(Dictionary<string, float> distances)
        {
            var result = new Dictionary<string, LodBand>(distances.Count);
            var bands = _settings.bands != null && _settings.bands.Count > 0
                ? _settings.bands
                : LodSettings.DefaultBands();

            foreach (var kvp in distances)
            {
                string id = kvp.Key;
                float effectiveDistance = kvp.Value;

                bool hasPrev = _bandCache.TryGetValue(id, out var prevBand);
                bool hasPrevDist = _prevEffectiveDistance.TryGetValue(id, out var prevDist);

                // Hysteresis (§7): demotion (farther = higher band index) is
                // immediate at the threshold; promotion (closer = lower band
                // index) only applies after crossing back by hysteresis_margin_m.
                var newBand = hasPrev
                    ? FindBandWithHysteresis(effectiveDistance, bands, prevBand, _settings.hysteresis_margin_m)
                    : FindBand(effectiveDistance, bands);

                _bandCache[id] = newBand;
                _prevEffectiveDistance[id] = effectiveDistance;
                result[id] = newBand;

                if (DevLog.IsOn(LogDomain.Lod) && hasPrev && newBand.Index != prevBand.Index)
                {
                    DevLog.Detail(LogDomain.Lod, $"[LOD] marker {id} band {prevBand.Index} -> {newBand.Index} at {effectiveDistance:F1}m");
                }
            }

            return result;
        }

        // Step 4: Density evaluation (§5). Screen-space radius check.
        // Counts how many OTHER markers project within density_radius_px.
        // O(n^2) over small n (post-LOD, tens not hundreds) — see spec §5.
        public Dictionary<string, int> EvaluateDensity(List<MarkerView> markers)
        {
            var result = new Dictionary<string, int>();
            var cam = _camera;
            if (cam == null || markers.Count == 0) return result;

            float radius = _settings.density_radius_px;
            float radiusSq = radius * radius;

            // Cache screen positions once per evaluation cycle.
            var screenPositions = new Vector2[markers.Count];
            var valid = new bool[markers.Count];
            for (int i = 0; i < markers.Count; i++)
            {
                var screenPos = cam.WorldToScreenPoint(markers[i].UndisplacedWorldPosition);
                valid[i] = screenPos.z > 0; // in front of camera
                screenPositions[i] = new Vector2(screenPos.x, screenPos.y);
            }

            for (int i = 0; i < markers.Count; i++)
            {
                if (!valid[i]) { result[markers[i].PoiId] = 0; continue; }

                int count = 0;
                for (int j = 0; j < markers.Count; j++)
                {
                    if (i == j || !valid[j]) continue;
                                        float distSq = (screenPositions[i] - screenPositions[j]).sqrMagnitude;
                    if (distSq < radiusSq) count++;
                }
                result[markers[i].PoiId] = count;
            }

            return result;
        }

        // Step 5: Create VisualUnits for ALL markers and apply density response (§6).
        // Frustum-culled markers become VisualUnits with isVisible=false.
        // Frustum-visible markers get band/distance/neighbor data; density
        // response strategies are implemented in Phase 3.
        public List<VisualUnit> ApplyDensityResponse(
            List<MarkerView> frustumVisible,
            List<MarkerView> allMarkers,
            Dictionary<string, LodBand> bands,
            Dictionary<string, float> distances,
            Dictionary<string, int> neighborCounts)
        {
            var visibleSet = new HashSet<MarkerView>(frustumVisible);
            var units = new List<VisualUnit>(allMarkers.Count);

            foreach (var marker in allMarkers)
            {
                if (marker == null) continue;

                var unit = new VisualUnit { marker = marker, poiId = marker.PoiId, worldPosition = marker.UndisplacedWorldPosition };

                if (visibleSet.Contains(marker))
                {
                    // Frustum-visible: populate full data
                    unit.isVisible = true;
                    unit.inView = true;
                    if (_camera != null) unit.screenPosition = _camera.WorldToScreenPoint(unit.worldPosition);
                    unit.effectiveDistance = distances.TryGetValue(marker.PoiId, out var d) ? d : 0f;
                    if (bands.TryGetValue(marker.PoiId, out var band))
                        unit.band = band;
                    if (neighborCounts.TryGetValue(marker.PoiId, out var n))
                        unit.neighborCount = n;
                    unit.hierarchyLevelIndex = MarkerHierarchyResolver.GetLevelPriority(marker.HierarchyLevelKey);
                }
                else
                {
                    // Frustum-culled: not visible, no data
                    unit.isVisible = false;
                }

                units.Add(unit);
            }

            // Step 5b: apply density-response strategy (§6) with 2-cycle hysteresis
            // (§7). Operates on VisualUnit data + the caller-owned hysteresis dict —
            // Tier 0 testable with fabricated units (no MarkerView/MonoBehaviour).
            ApplyDensityStrategy(units, _settings, _densityHysteresis);

            return units;
        }

        // Step 6: Count-cap truncation (§4 step 5).
        // max_visible_count caps the number of visual units PER BAND,
        // not total — applied to visible units only, lowest-priority first.
        public void ApplyCountCap(List<VisualUnit> visualUnits, Dictionary<string, LodBand> bands)
        {
            // Group visible units by band index
            var byBand = new Dictionary<int, List<VisualUnit>>();
            foreach (var unit in visualUnits)
            {
                // A cluster aggregate (marker == null, clusterMembers != null) is
                // exactly ONE visual unit for the count cap — do not skip it.
                // It carries its own band and competes for the cap like any
                // individual marker (Phase 2 populates it).
                if (!unit.isVisible) continue;

                int bandIndex = unit.band.Index;
                if (!byBand.TryGetValue(bandIndex, out var list))
                {
                    list = new List<VisualUnit>();
                    byBand[bandIndex] = list;
                }
                list.Add(unit);
            }

            // For each band, sort by priority (closest first = highest priority)
            // and hide excess units beyond max_visible_count.
            foreach (var kvp in byBand)
            {
                var units = kvp.Value;
                var band = units[0].band; // all units in this group share the same band

                if (band.MaxVisibleCount == -1) continue; // unlimited ("show all" band)

                // Sort by hierarchy level priority first (lower index = higher priority),
                // then by effective distance as tiebreak within the same level.
                units.Sort((a, b) => ComparePriority(a, b));
                
                // Static comparison: hierarchy level index, then effective distance.
                // Extracted as a static method so Tier 0 tests can assert on it
                // without instantiating MarkerView (MonoBehaviour).

                for (int i = band.MaxVisibleCount; i < units.Count; i++)
                {
                    units[i].isVisible = false;
                }

                if (DevLog.IsOn(LogDomain.Lod))
                {
                    DevLog.Detail(LogDomain.Lod, $"[LOD] band {band.Index}: showing {Mathf.Min(band.MaxVisibleCount, units.Count)}/{units.Count} markers (cap={band.MaxVisibleCount})");
                }
            }
        }

        // Step 7: Apply visibility with soft transition (§4 step 6, §7).
        // Calls SetVisible(true/false, fadeDuration) on each marker.
        public void ApplyVisibility(List<VisualUnit> visualUnits)
        {
            float fadeDuration = _settings.transition_fade_duration_s;
            _lodStateApplied = true;

            foreach (var unit in visualUnits)
            {
                if (unit.marker != null)
                {
                    // - crowding factor first (size + opacity), then the show/hide channel
                    unit.marker.SetDensityFactor(unit.shrinkScale, fadeDuration);
                    unit.marker.SetVisible(unit.isVisible, fadeDuration);
                }
                else if (unit.clusterView != null)
                {
                    // Cluster aggregate: reuse the shared soft-transition fade (§4 step 6).
                    unit.clusterView.SetVisible(unit.isVisible, fadeDuration);
                }
            }
        }

        // Cluster aggregate reconciliation (spec §6.1). Wired between Step 5
        // (ApplyDensityResponse) and Step 6 (ApplyCountCap) in Evaluate(). Folds dense
        // regions of Clustered units into pooled MarkerClusterView aggregates, reusing
        // views across cycles; absorbed members are hidden individually and replaced
        // by one aggregate unit (clusterView + band set by the caller, per §6.1).
        internal void ReconcileClusters(ref List<VisualUnit> visualUnits)
        {
            // Guards: need camera + cluster prefab + wall config. Sweep pooled views anyway.
            if (_settings == null || _camera == null || _clusterPrefab == null)
            {
                SweepStaleClusterViews(new List<MarkerClusterView>());
                return;
            }

            // 1. Aggregatable units (density-strategy Clustered + ShouldAggregate eligible).
            var aggregatable = new List<VisualUnit>();
            foreach (var u in visualUnits)
                if (u != null && u.marker != null && u.clusterMembers == null && ShouldAggregate(u, _settings))
                    aggregatable.Add(u);
            if (aggregatable.Count == 0)
            {
                SweepStaleClusterViews(new List<MarkerClusterView>());
                return;
            }

            // 2. Screen-space proximity graph (same criterion as EvaluateDensity).
            var screenPos = new Dictionary<string, Vector2>(aggregatable.Count);
            for (int i = 0; i < aggregatable.Count; i++)
            {
                var sp = _camera.WorldToScreenPoint(aggregatable[i].worldPosition);
                screenPos[aggregatable[i].poiId] = new Vector2(sp.x, sp.y);
            }
            var groups = ClusterGrouping.Group(aggregatable, screenPos, _settings.density_radius_px);
            if (groups.Count == 0)
            {
                SweepStaleClusterViews(new List<MarkerClusterView>());
                return;
            }

            var bandEntries = _settings.bands != null && _settings.bands.Count > 0 ? _settings.bands : LodSettings.DefaultBands();
            var spawnRoot = _wallSession != null ? _wallSession.MarkerSpawnRoot : transform;
            var iconLibrary = _wallSession != null ? _wallSession.WallIconLibrary : null;
            float fade = _settings.transition_fade_duration_s;

            var activeViews = new List<MarkerClusterView>(groups.Count);
            var aggregates = new List<VisualUnit>(groups.Count);
            var matchedViews = new HashSet<MarkerClusterView>();
            var absorbed = new HashSet<VisualUnit>();

            foreach (var group in groups)
            {
                // 3. Centroid effective distance (spec §10: real distance / zoom).
                Vector3 centroid = ClusterGrouping.Centroid(group);
                float centroidEff = ClusterGrouping.CentroidEffectiveDistance(centroid, _camera.transform.position);
                string signature = ClusterGrouping.Signature(ClusterGrouping.MemberIds(group));

                // 4. Reuse-or-create a pooled view (spec §6.1: smooth, not pop).
                var view = FindReusableClusterView(group, matchedViews);
                bool isNew = view == null;
                if (isNew)
                {
                    var go = Instantiate(_clusterPrefab, centroid, Quaternion.identity, spawnRoot);
                    view = go.GetComponent<MarkerClusterView>();
                    if (view == null) continue; // prefab contract violation

                    // New cluster views only -- pooled/reused views already have theirs
                    // configured and cluster orientation settings do not change per-cycle.
                    var clusterBillboard = go.GetComponent<MarkerBillboard>();
                    if (clusterBillboard != null && _effectiveClusterOrientation != null)
                        clusterBillboard.Configure(_effectiveClusterOrientation, "", spawnRoot);
                }
                else
                    matchedViews.Add(view);
                activeViews.Add(view);

                // (Re)build the aggregate's visuals from the current member set.
                // MarkerClusterView consumes List<MarkerView> (POI identity + icon),
                // so project the VisualUnit group down to its member markers first.
                var memberViews = new List<MarkerView>(group.Count);
                for (int i = 0; i < group.Count; i++)
                    if (group[i].marker != null) memberViews.Add(group[i].marker);
                if (isNew) view.Initialize(memberViews, iconLibrary, _settings);
                else view.Refresh(memberViews, iconLibrary, _settings);
                view.PositionAt(centroid, spawnRoot);

                // 5. Band from the developer's Band Source (centroid / nearest / farthest member),
                //    with per-signature hysteresis (spec §7).
                float bandDistance = ClusterGrouping.RepresentativeDistance(group, _settings.cluster_band_source, centroidEff);
                LodBand committedBand;
                if (_settings.cluster_band_hysteresis_enabled && _clusterBandCache.TryGetValue(signature, out var prevBand))
                    committedBand = FindBandWithHysteresis(bandDistance, bandEntries, prevBand, _settings.hysteresis_margin_m);
                else
                    committedBand = FindBand(bandDistance, bandEntries);
                _clusterBandCache[signature] = committedBand;

                // 6. Aggregate unit: BuildAggregate owns worldPosition/poiId/priority/members;
                //    caller owns clusterView + band (the only two fields left unset).
                int bestPriority = group[0].hierarchyLevelIndex;
                for (int i = 1; i < group.Count; i++)
                    if (group[i].hierarchyLevelIndex < bestPriority) bestPriority = group[i].hierarchyLevelIndex;
                var agg = ClusterGrouping.BuildAggregate(group, bestPriority, centroid, bandDistance);
                agg.clusterView = view;
                agg.band = committedBand;
                aggregates.Add(agg);

                // 7. Absorbed members stop rendering individually.
                for (int i = 0; i < group.Count; i++)
                {
                    var m = group[i];
                    absorbed.Add(m);
                    if (m.marker != null) m.marker.SetVisible(false, fade);
                }
            }

            // 8. Replace absorbed members with aggregates in the visual-unit list.
            if (absorbed.Count > 0)
            {
                var next = new List<VisualUnit>(visualUnits.Count - absorbed.Count + aggregates.Count);
                foreach (var u in visualUnits)
                    if (!absorbed.Contains(u)) next.Add(u);
                foreach (var agg in aggregates) next.Add(agg);
                visualUnits = next;
            }

            // 9. Dissolve grace for pooled views not reused this cycle.
            SweepStaleClusterViews(activeViews);
        }


        // Reuse a pooled view whose members overlap the current group (overlap-based
        // identity, so a group that shifts membership by one still re-uses its view).
        private MarkerClusterView FindReusableClusterView(List<VisualUnit> group, HashSet<MarkerClusterView> alreadyUsed)
        {
            if (_activeClusterViews == null || _activeClusterViews.Count == 0) return null;
            var ids = ClusterGrouping.MemberIds(group);
            if (ids.Count == 0) return null;
            for (int i = 0; i < _activeClusterViews.Count; i++)
            {
                var v = _activeClusterViews[i];
                if (v == null || alreadyUsed.Contains(v)) continue;
                if (ClusterGrouping.Overlaps(v.MemberPoiIds, ids)) return v;
            }
            return null;
        }

        // Retire pooled views not reused this cycle. Under the grace limit they stay
        // pooled + visible; at/over it they fade out, leave the pool, and are destroyed
        // after the fade (delayed so the coroutine finishes, spec §7).
        private void SweepStaleClusterViews(List<MarkerClusterView> activeThisCycle)
        {
            if (_settings == null) return;
            int grace = _settings.cluster_dissolve_grace_cycles;
            float fade = _settings.transition_fade_duration_s;
            var survivors = new List<MarkerClusterView>();
            for (int i = 0; i < _activeClusterViews.Count; i++)
            {
                var view = _activeClusterViews[i];
                if (view == null) continue;
                if (activeThisCycle.Contains(view))
                {
                    _clusterDissolveMisses.Remove(view); // reset on reuse
                    continue;
                }
                int miss = _clusterDissolveMisses.GetValueOrDefault(view, 0) + 1;
                if (grace <= 0 || miss >= grace)
                {
                    view.SetVisible(false, fade);
                    Destroy(view.gameObject, fade);
                    _clusterDissolveMisses.Remove(view);
                }
                else
                {
                    _clusterDissolveMisses[view] = miss;
                    survivors.Add(view);
                }
            }
            // Pool for next cycle = views reused this cycle + grace survivors.
            // Mutate in place -- _activeClusterViews is a readonly field.
            _activeClusterViews.Clear();
            for (int i = 0; i < activeThisCycle.Count; i++)
                if (activeThisCycle[i] != null) _activeClusterViews.Add(activeThisCycle[i]);
            for (int i = 0; i < survivors.Count; i++)
                if (survivors[i] != null) _activeClusterViews.Add(survivors[i]);
        }
        // ------------------------------------------------------------------
        // Static methods — Tier 0 testable without a scene
        // ------------------------------------------------------------------

        // Band lookup: ordered scan, first row whose max_distance_m the
        // distance is under, wins. Last row is catch-all for any distance
        // beyond its threshold (but since last row = 9999m, this rarely triggers).
                public static LodBand FindBand(float effectiveDistance, List<LodBandEntry> bands)
        {
            if (bands == null || bands.Count == 0)
                bands = LodSettings.DefaultBands();

            for (int i = 0; i < bands.Count; i++)
            {
                if (effectiveDistance < bands[i].max_distance_m)
                    return new LodBand
                    {
                        Index = i,
                        MaxDistanceM = bands[i].max_distance_m,
                        MaxVisibleCount = bands[i].max_visible_count
                    };
            }

            // Distance >= all band thresholds: use last band
            var last = bands.Count - 1;
            return new LodBand
            {
                Index = last,
                MaxDistanceM = bands[last].max_distance_m,
                MaxVisibleCount = bands[last].max_visible_count
            };
        }

        // Band lookup with hysteresis (§7 distance-band transitions).
        // Demotion (higher Index = farther) is immediate at threshold.
        // Promotion (lower Index = closer) only after crossing back by
        // hysteresisMargin beyond the boundary.
        public static LodBand FindBandWithHysteresis(
            float effectiveDistance,
                        List<LodBandEntry> bands,
            LodBand prevBand,
            float hysteresisMargin)
        {
            var rawBand = FindBand(effectiveDistance, bands);

            if (rawBand.Index == prevBand.Index)
                return rawBand; // same band, no transition

            if (rawBand.Index > prevBand.Index)
                return rawBand; // demotion: immediate

            // Promotion (rawBand.Index < prevBand.Index): bias distance by
            // +hysteresisMargin to make promotion harder. If the biased
            // lookup still lands in the previous band, stay there.
                        // Promotion (closer band) is committed only when, even with the margin biased
            // against it, the distance still lands in a closer band than the previous one.
            // If the biased distance is still at (>=) the previous band, movement was not
            // enough to cross the hysteresis threshold -> hold the previous band.
            var biasedBand = FindBand(effectiveDistance + hysteresisMargin, bands);
            if (biasedBand.Index >= prevBand.Index)
                return prevBand; // not enough movement for promotion

            return rawBand; // promoted
        }

        // Density factor for shrink_and_fade (§6). Linear ramp from
        // shrink_start_neighbor_count (factor=1.0, unaffected) to
        // cluster_min_count (factor=floor, never fully invisible). One factor drives both
        // size and opacity (MarkerView.SetDensityFactor).
        public static float DensityFactor(float neighborCount, int shrinkStart, int clusterMin, float floor = DefaultShrinkFloor)
        {
            if (clusterMin <= shrinkStart) return 1f; // misconfigured, no shrink
            float t = Mathf.InverseLerp(shrinkStart, clusterMin, neighborCount);
            return Mathf.Lerp(1f, Mathf.Clamp(floor, MinShrinkFloor, 1f), t);
        }

        // Framework default and lower limit of shrink_min_factor (the Editor slider uses the same limits)
        public const float DefaultShrinkFloor = 0.4f;
        public const float MinShrinkFloor = 0.1f;

        // --- Density response strategies (§6) + 2-cycle hysteresis (§7) ---

        // Apply the configured density-response strategy to every frustum-visible
        // unit, mutating shrinkScale / isVisible in place. Reads and updates the
        // caller-owned `hysteresis` dict so the 2-cycle commit state survives
        // across Evaluate() cycles. Pure data logic: Tier 0 tests drive this with
        // fabricated VisualUnit instances (marker = null) -- no scene required.
        public static void ApplyDensityStrategy(
            List<VisualUnit> units,
            LodSettings settings,
            Dictionary<string, DensityHysteresisState> hysteresis)
        {
            if (settings == null || units == null || hysteresis == null) return;

            // Process in priority order (§5): highest hierarchy priority (lowest
            // index), then closest first. select_hide and the safety net act on the
            // lowest-priority members, so ordering first makes the step-6 cap
            // interaction deterministic and test-stable.
            var visible = new List<VisualUnit>();
            foreach (var u in units)
                if (u.isVisible) visible.Add(u);
            visible.Sort(ComparePriority);

            int shrinkStart = settings.shrink_start_neighbor_count;
            int clusterMin = settings.cluster_min_count;
            var hiddenBySelection = settings.density_response_mode == "select_hide"
                ? SelectAndHide(visible, settings.density_radius_px, clusterMin)
                : null;

            foreach (var u in visible)
            {
                bool selectedToHide = hiddenBySelection != null && hiddenBySelection.Contains(u);
                var target = ComputeTargetDensityState(u.neighborCount, settings, shrinkStart, clusterMin, selectedToHide);
                var committed = CommitDensityState(u.poiId, target, hysteresis);
                u.densityState = committed;
                ApplyCommittedDensityState(u, committed, shrinkStart, clusterMin, settings.shrink_min_factor);
            }
        }

        // Select & Hide (Selection, spec 6): walk the units from most to least important and keep each
        // one while fewer than `crowdedAt` already-kept units sit within `radiusPx` of it on screen;
        // the rest are hidden. A crowd therefore keeps its most important markers (none of them left
        // crowded) instead of vanishing whole. `prioritySorted` must be in ComparePriority order.
        public static HashSet<VisualUnit> SelectAndHide(IReadOnlyList<VisualUnit> prioritySorted, float radiusPx, int crowdedAt)
        {
            var hidden = new HashSet<VisualUnit>();
            var kept = new List<VisualUnit>();
            float radiusSq = radiusPx * radiusPx;
            foreach (var u in prioritySorted)
            {
                int keptNeighbours = 0;
                foreach (var k in kept)
                    if ((k.screenPosition - u.screenPosition).sqrMagnitude < radiusSq) keptNeighbours++;
                if (keptNeighbours >= crowdedAt) hidden.Add(u);
                else kept.Add(u);
            }
            return hidden;
        }

        // Resolve which density state a marker TARGETS this cycle (pre-hysteresis).
        // Pure on its inputs; the 2-cycle commit gate lives in CommitDensityState.
        // `selectedToHide` is SelectAndHide's answer for this marker (read by Select & Hide only).
        public static DensityState ComputeTargetDensityState(
            int neighborCount,
            LodSettings s,
            int shrinkStart,
            int clusterMin,
            bool selectedToHide = false)
        {
            // Safety-net escalation (§6.2): in any NON-hybrid mode, if a region is
            // unexpectedly far denser than cluster_min (x the multiplier), force
            // cluster behaviour for this marker this cycle -- a deterministic guard
            // so select_hide / shrink_and_fade never leave an unreadable pile.
            if (SafetyNet.ExceedsThreshold(s, clusterMin, neighborCount))
                return DensityState.Clustered;

            if (s == null) return DensityState.Normal;

            switch (s.density_response_mode)
            {
                case "none":
                    // Density is still evaluated (cheap) but nothing acts on it.
                    return DensityState.Normal;
                case "select_hide":
                    // hidden outright only when SelectAndHide dropped it (least important first)
                    return selectedToHide ? DensityState.Clustered : DensityState.Normal;
                case "cluster":
                    return neighborCount >= clusterMin ? DensityState.Clustered : DensityState.Normal;
                case "shrink_and_fade":
                    // Ramp only -- floor 0.4 at cluster_min via DensityFactor,
                    // never clusters or hides.
                    return neighborCount >= shrinkStart ? DensityState.Shrinking : DensityState.Normal;
                                case "hybrid":
                    // Shrink first; if still at/above cluster_min, escalate to cluster.
                    if (neighborCount >= clusterMin) return DensityState.Clustered;
                    if (neighborCount >= shrinkStart) return DensityState.Shrinking;
                    return DensityState.Normal;

                default:
                    // Unknown mode: conservative fallback (no action). The Stage-4
                    // WallConfigValidator flags unrecognised mode strings at edit time.
                    return DensityState.Normal;
            }
        }

        // 2-cycle commit gate (§7, Decision 7). A threshold crossing is provisional
        // on the first agreeing cycle; only a second consecutive agreement commits.
        // Returns the committed state (unchanged on the provisional first cycle).
        public static DensityState CommitDensityState(
            string poiId,
            DensityState target,
            Dictionary<string, DensityHysteresisState> hysteresis)
        {
            if (!hysteresis.TryGetValue(poiId, out var h))
                h = new DensityHysteresisState { committed = DensityState.Normal, pending = DensityState.Normal, pendingCycles = 0 };

            if (target == h.committed)
            {
                // Stable: clear any in-flight transition (one contrary cycle cancels).
                h.pending = h.committed;
                h.pendingCycles = 0;
            }
            else if (target == h.pending)
            {
                // Second consecutive cycle agrees on the provisional target -> commit.
                h.pendingCycles++;
                if (h.pendingCycles >= 2)
                {
                    h.committed = target;
                    h.pendingCycles = 0;
                    h.pending = target;
                }
            }
            else
            {
                // New target differs from both committed and pending: fresh provisional.
                h.pending = target;
                h.pendingCycles = 1;
            }

            hysteresis[poiId] = h;
            return h.committed;
        }

        // Translate a committed density state into concrete VisualUnit fields.
        // shrinkScale feeds the shrink_and_fade ramp; isVisible drives the final
        // SetVisible soft-transition call in ApplyVisibility (§7).
        private static void ApplyCommittedDensityState(
            VisualUnit unit,
            DensityState committed,
            int shrinkStart,
            int clusterMin,
            float shrinkFloor)
        {
            switch (committed)
            {
                case DensityState.Normal:
                    unit.shrinkScale = 1f;
                    unit.isVisible = true;
                    break;
                case DensityState.Shrinking:
                    // Reuse the shared DensityFactor ramp: 1.0 at shrink_start,
                    // 0.4 floor at cluster_min. Above cluster_min it clamps to 0.4
                    // (never fully vanishes) -- the correct floor for shrink_and_fade.
                    unit.shrinkScale = DensityFactor(unit.neighborCount, shrinkStart, clusterMin, shrinkFloor);
                    unit.isVisible = true;
                    break;
                case DensityState.Clustered:
                    // select_hide hides outright; cluster/hybrid absorb into a cluster
                    // aggregate (rendered by MarkerClusterView, Phase 2). Either way
                    // the individual marker is not rendered this cycle.
                    unit.shrinkScale = 1f;
                    unit.isVisible = false;
                    break;
            }
        }

        // Config sanity check (§6: shrink_start < cluster_min). Misconfiguration
        // makes the shrink ramp a no-op -- DensityFactor returns 1.0 when
        // clusterMin <= shrinkStart -- so this is a detection surface, not a guard.
        public static bool IsDensityConfigValid(LodSettings s) =>
            s != null && s.cluster_min_count > 0 && s.shrink_start_neighbor_count < s.cluster_min_count;

        // Decision 2 (spec §6.2): decide whether a Clustered unit becomes a cluster
        // aggregate (rendered by MarkerClusterView) or is hidden outright.
        // - cluster / hybrid: ALWAYS aggregate (that is their purpose).
        // - select_hide / shrink_and_fade: hide outright UNLESS the safety net fires,
        //   in which case §6.2 forces "cluster behaviour" -> aggregate.
        // - none: total opt-out -> never aggregate.
        // Pure on its inputs (no scene/Camera); Tier-0 testable.
        public static bool ShouldAggregate(VisualUnit unit, LodSettings settings)
        {
            if (unit == null || unit.densityState != DensityState.Clustered) return false;
            string mode = settings?.density_response_mode;
            if (mode == "cluster" || mode == "hybrid") return true;
            if (mode == "none" || mode == null) return false;
            return SafetyNet.ExceedsThreshold(settings, settings.cluster_min_count, unit.neighborCount);
        }

        // Shared safety-net threshold (§6.2). ComputeTargetDensityState and ShouldAggregate
        // both call this so the inequality cannot drift between the provisional state
        // decision and the aggregate-eligibility decision. Excludes hybrid (escalates
        // on its own at cluster_min) and none (opt-out).
        public static class SafetyNet
        {
            public static bool ExceedsThreshold(LodSettings s, int clusterMin, int neighborCount)
            {
                if (s == null || !s.density_safety_escalation_enabled) return false;
                string mode = s.density_response_mode;
                if (mode == "hybrid" || mode == "none") return false;
                float threshold = clusterMin * s.density_safety_escalation_multiplier;
                return neighborCount > threshold;
            }
        }

        // ------------------------------------------------------------------
        // Helpers
        // ------------------------------------------------------------------
        
        // Compare two visual units by priority for count-cap truncation.
        // Lower hierarchyLevelIndex wins; ties broken by effectiveDistance (closer first).
        public static int ComparePriority(VisualUnit a, VisualUnit b)
        {
            int cmp = a.hierarchyLevelIndex.CompareTo(b.hierarchyLevelIndex);
            if (cmp != 0) return cmp;
            return a.effectiveDistance.CompareTo(b.effectiveDistance);
        }

        private List<MarkerView> GetMarkers()
        {
            if (_wallSession == null || _wallSession.SpawnedMarkers == null)
                return new List<MarkerView>();

            var list = new List<MarkerView>();
            foreach (var m in _wallSession.SpawnedMarkers)
            {
                if (m != null) list.Add(m);
            }
            return list;
        }
    }

    // A resolved LOD band. Index for ordering, MaxDistanceM for boundary,
    // MaxVisibleCount (-1 = unlimited) for per-band count cap.
    public struct LodBand
    {
        public int Index;
        public float MaxDistanceM;
        public int MaxVisibleCount;
    }

    // Represents one marker's state through the LOD pipeline.
        //isVisible determines whether SetVisible(true/false) is called in step 7.
    // Phase 4 adds cluster support (clusterMembers non-null).
    public class VisualUnit
    {
        public MarkerView marker;
        public string poiId;
        public Vector3 worldPosition; // L272 sets this; Phase 2 (clustering) reads it for centroid
        public Vector2 screenPosition; // where the camera draws it this cycle (Select & Hide's neighbour test)
        public bool inView;            // survived Frustum Culling this cycle (LodStats tells culled from capped)
        public bool isVisible = true;
        public float effectiveDistance;
        public LodBand band;
        public int neighborCount;
        public float shrinkScale = 1f; // 1.0 = full, 0.4 = floor (Phase 3: shrink_and_fade)
        public DensityState densityState; // committed state this cycle (set L492); read by Phase 2 clustering

        // Cluster support (Phase 4): null for individual markers,
        // non-null for cluster aggregates.
        public List<VisualUnit> clusterMembers;
        public MarkerClusterView clusterView; // aggregate that absorbed this unit (null for individuals; guarded at L367)
        public int hierarchyLevelIndex = int.MaxValue; // Phase 1: for count-cap priority sort
    }

    // Committed density-response state for one marker (§6/§7).
    public enum DensityState : byte
    {
        Normal,    // below shrink_start: no density action
        Shrinking, // in the shrink_and_fade ramp (or hybrid's shrink phase)
        Clustered, // at/above cluster_min: hidden or absorbed into a cluster aggregate
    }

    // Hysteresis bookkeeping for one marker, keyed by PoiId in LODController.
    public struct DensityHysteresisState
    {
        public DensityState committed;   // state currently driving visuals
        public DensityState pending;     // provisional target mid-transition
        public int pendingCycles;        // consecutive cycles the pending target has held
    }
}
