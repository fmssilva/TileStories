// The LOD pipeline: which markers show, cluster or shrink
// Every distance is the real 3D distance from the camera to the marker's undisplaced position, over DistanceScale (the flat wall's zoom);
// it is the only writer of density state, and runs bands, crowding, clusters and displacement each cycle; a cluster's canvas sorts at its centroid's distance from the wall (WorldLayers.Seat, the Markers row). A cluster hangs under the spawn root (Parent), joins only markers of one face and sorts by its centroid's distance from that face (U-WORLD-FACES).
using System.Collections.Generic;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    public class LODController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private WallSession _wallSession;
        [SerializeField] private Camera _camera;

        private LodSettings _settings;
        private float _timer;
        private readonly Dictionary<string, LodBand> _bandCache = new();
        private readonly Dictionary<string, float> _prevEffectiveDistance = new();
        private readonly Dictionary<string, DensityHysteresisState> _densityHysteresis = new();
        private Dictionary<string, int> _lastNeighborCounts = new();

        private readonly List<MarkerClusterView> _activeClusterViews = new();
        [SerializeField] private GameObject _clusterPrefab;

                private readonly Dictionary<string, LodBand> _clusterBandCache = new();
        private readonly Dictionary<MarkerClusterView, int> _clusterDissolveMisses = new();

        private DisplacementSettings _dispSettings;
        private readonly Dictionary<string, DisplacementStabilityState> _displacementStability = new();

        private bool _displacementApplied;

        public DisplacementStats LastDisplacementStats { get; private set; }

        private OrientationSettings _orientationSettings;
        private OrientationSettings _effectiveClusterOrientation;

        private bool _lodStateApplied;

        public LodStats LastStats { get; private set; }

        public System.Func<float> DistanceScale { get; set; }

        private float Scale => DistanceScale != null ? Mathf.Max(DistanceScale(), 1e-4f) : 1f;

        private void Awake()
        {
            if (_wallSession == null)
                _wallSession = GetComponent<WallSession>();
            if (_camera == null)
                _camera = Camera.main;
        }

        private void Update()
        {
            EnsureSettings();
            if (_settings == null) return;

            if (!_settings.enabled && _lodStateApplied)
                RestoreAllMarkers();

            bool dispEnabled = _dispSettings?.enabled ?? false;
            if (!dispEnabled && _displacementApplied)
                ClearDisplacement();

            bool lodEnabled = _settings.enabled;
            if (!lodEnabled && !dispEnabled) return;

            var markers = _wallSession?.SpawnedMarkers;
            if (markers == null || markers.Count == 0) return;

            _timer += Time.deltaTime;
            if (_timer < _settings.evaluation_interval_s) return;
            _timer = 0f;

            Evaluate();
        }

        private void EnsureSettings()
        {
            var lodSettings = _wallSession?.LodSettings;
            if (lodSettings != null && !ReferenceEquals(lodSettings, _settings))
            {
                if (_settings != null) RestoreAllMarkers();
                _settings = lodSettings;
                _bandCache.Clear();
                _prevEffectiveDistance.Clear();
                _densityHysteresis.Clear();
                _clusterBandCache.Clear();
                _clusterDissolveMisses.Clear();
            }

            var dispSettings = _wallSession?.DisplacementSettings;
            if (dispSettings != null && !ReferenceEquals(dispSettings, _dispSettings))
            {
                if (_dispSettings != null) ClearDisplacement();
                _dispSettings = dispSettings;
                _displacementStability.Clear();
            }

            ResolveClusterOrientation();
        }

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

        public void ClearDisplacement()
        {
            MarkerOverlapResolver.ClearAll(GetMarkers());
            _displacementStability.Clear();
            _displacementApplied = false;
            LastDisplacementStats = null;
        }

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

                var frustumVisible = FrustumCull(allMarkers);

                var distances = ComputeEffectiveDistances(frustumVisible);

                var bands = AssignBands(distances);

                var neighborCounts = EvaluateDensity(frustumVisible);
                _lastNeighborCounts = neighborCounts;

                visualUnits = ApplyDensityResponse(frustumVisible, allMarkers, bands, distances, neighborCounts);

                ReconcileClusters(ref visualUnits);

                ApplyCountCap(visualUnits, bands);

                ApplyVisibility(visualUnits);
                LastStats = LodStats.From(visualUnits, _settings.bands != null && _settings.bands.Count > 0
                    ? _settings.bands : LodSettings.DefaultBands());
            }
            else
            {
                LastStats = null;
                var allMarkers = GetMarkers();
                visualUnits = BuildPassthroughVisualUnits(allMarkers);
            }

            if (dispEnabled && _camera != null)
            {
                LastDisplacementStats = MarkerOverlapResolver.ApplyDisplacement(
                    visualUnits, _camera, _dispSettings, _displacementStability);
                _displacementApplied = true;
            }
        }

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
                    hierarchyLevelIndex = marker.LevelPriority
                };
                units.Add(unit);
            }
            return units;
        }

        public int? GetNeighborCount(string poiId)
        {
            return _lastNeighborCounts.TryGetValue(poiId, out var n) ? (int?)n : null;
        }

        public List<MarkerView> FrustumCull(List<MarkerView> markers)
        {
            if (!_settings.frustum_culling_enabled)
                return new List<MarkerView>(markers);

            var cam = _camera;
            if (cam == null) return new List<MarkerView>();

            float halfFovRad = Mathf.Deg2Rad * cam.fieldOfView * 0.5f;
            float marginRad = Mathf.Deg2Rad * _settings.fov_culling_margin_deg;
            float viewportMargin = Mathf.Tan(halfFovRad + marginRad) / (2f * Mathf.Tan(halfFovRad));

            var result = new List<MarkerView>(markers.Count);
            foreach (var marker in markers)
            {
                if (marker == null) continue;
                var viewportPos = cam.WorldToViewportPoint(marker.UndisplacedWorldPosition);
                if (viewportPos.z < 0) continue;
                if (viewportPos.x < -viewportMargin || viewportPos.x > 1f + viewportMargin) continue;
                if (viewportPos.y < -viewportMargin || viewportPos.y > 1f + viewportMargin) continue;
                result.Add(marker);
            }

            return result;
        }

        public Dictionary<string, float> ComputeEffectiveDistances(List<MarkerView> markers)
        {
            var result = new Dictionary<string, float>(markers.Count);
            var cam = _camera;
            if (cam == null) return result;

            foreach (var marker in markers)
            {
                if (marker == null) continue;
                float realDistance = Vector3.Distance(cam.transform.position, marker.UndisplacedWorldPosition);
                result[marker.PoiId] = realDistance / Scale;
            }

            return result;
        }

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

        public Dictionary<string, int> EvaluateDensity(List<MarkerView> markers)
        {
            var result = new Dictionary<string, int>();
            var cam = _camera;
            if (cam == null || markers.Count == 0) return result;

            float radius = _settings.density_radius_px;
            float radiusSq = radius * radius;

            var screenPositions = new Vector2[markers.Count];
            var valid = new bool[markers.Count];
            for (int i = 0; i < markers.Count; i++)
            {
                var screenPos = cam.WorldToScreenPoint(markers[i].UndisplacedWorldPosition);
                valid[i] = screenPos.z > 0;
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
                    unit.isVisible = true;
                    unit.inView = true;
                    if (_camera != null) unit.screenPosition = _camera.WorldToScreenPoint(unit.worldPosition);
                    unit.effectiveDistance = distances.TryGetValue(marker.PoiId, out var d) ? d : 0f;
                    if (bands.TryGetValue(marker.PoiId, out var band))
                        unit.band = band;
                    if (neighborCounts.TryGetValue(marker.PoiId, out var n))
                        unit.neighborCount = n;
                    unit.hierarchyLevelIndex = marker.LevelPriority;
                }
                else
                {
                    unit.isVisible = false;
                }

                units.Add(unit);
            }

            ApplyDensityStrategy(units, _settings, _densityHysteresis);

            return units;
        }

        public void ApplyCountCap(List<VisualUnit> visualUnits, Dictionary<string, LodBand> bands)
        {
            var byBand = new Dictionary<int, List<VisualUnit>>();
            foreach (var unit in visualUnits)
            {
                if (!unit.isVisible) continue;

                int bandIndex = unit.band.Index;
                if (!byBand.TryGetValue(bandIndex, out var list))
                {
                    list = new List<VisualUnit>();
                    byBand[bandIndex] = list;
                }
                list.Add(unit);
            }

            foreach (var kvp in byBand)
            {
                var units = kvp.Value;
                var band = units[0].band;

                if (band.MaxVisibleCount == -1) continue;

                units.Sort((a, b) => ComparePriority(a, b));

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

        public void ApplyVisibility(List<VisualUnit> visualUnits)
        {
            float fadeDuration = _settings.transition_fade_duration_s;
            _lodStateApplied = true;

            foreach (var unit in visualUnits)
            {
                if (unit.marker != null)
                {
                    unit.marker.SetDensityFactor(unit.shrinkScale, fadeDuration);
                    unit.marker.SetVisible(unit.isVisible, fadeDuration);
                }
                else if (unit.clusterView != null)
                {
                    unit.clusterView.SetVisible(unit.isVisible, fadeDuration);
                }
            }
        }

        private Transform Parent => _wallSession != null ? _wallSession.MarkerSpawnRoot : transform;

        internal void ReconcileClusters(ref List<VisualUnit> visualUnits)
        {
            if (_settings == null || _camera == null || _clusterPrefab == null)
            {
                SweepStaleClusterViews(new List<MarkerClusterView>());
                return;
            }

            var aggregatable = new List<VisualUnit>();
            foreach (var u in visualUnits)
                if (u != null && u.marker != null && u.clusterMembers == null && ShouldAggregate(u, _settings))
                    aggregatable.Add(u);
            if (aggregatable.Count == 0)
            {
                SweepStaleClusterViews(new List<MarkerClusterView>());
                return;
            }

            var screenPos = new Dictionary<string, Vector2>(aggregatable.Count);
            for (int i = 0; i < aggregatable.Count; i++)
            {
                var sp = _camera.WorldToScreenPoint(aggregatable[i].worldPosition);
                screenPos[aggregatable[i].poiId] = new Vector2(sp.x, sp.y);
            }
            var groups = ClusterGrouping.Group(aggregatable, screenPos, _settings.density_radius_px, u => u.marker != null ? u.marker.Face : null);
            if (groups.Count == 0)
            {
                SweepStaleClusterViews(new List<MarkerClusterView>());
                return;
            }

            var bandEntries = _settings.bands != null && _settings.bands.Count > 0 ? _settings.bands : LodSettings.DefaultBands();
            var iconLibrary = _wallSession != null ? _wallSession.WallIconLibrary : null;
            float fade = _settings.transition_fade_duration_s;

            var activeViews = new List<MarkerClusterView>(groups.Count);
            var aggregates = new List<VisualUnit>(groups.Count);
            var matchedViews = new HashSet<MarkerClusterView>();
            var absorbed = new HashSet<VisualUnit>();

            foreach (var group in groups)
            {
                var face = group[0].marker != null && group[0].marker.Face != null ? group[0].marker.Face : transform;
                Vector3 centroid = ClusterGrouping.Centroid(group);
                float centroidEff = ClusterGrouping.CentroidEffectiveDistance(centroid, _camera.transform.position) / Scale;
                string signature = ClusterGrouping.Signature(ClusterGrouping.MemberIds(group));

                var view = FindReusableClusterView(group, matchedViews);
                bool isNew = view == null;
                if (isNew)
                {
                    var go = Instantiate(_clusterPrefab, centroid, Quaternion.identity, Parent);
                    view = go.GetComponent<MarkerClusterView>();
                    if (view == null) continue;

                    var clusterBillboard = go.GetComponent<MarkerBillboard>();
                    if (clusterBillboard != null && _effectiveClusterOrientation != null)
                        clusterBillboard.Configure(_effectiveClusterOrientation, "", Parent);
                }
                else
                    matchedViews.Add(view);
                activeViews.Add(view);

                var memberViews = new List<MarkerView>(group.Count);
                for (int i = 0; i < group.Count; i++)
                    if (group[i].marker != null) memberViews.Add(group[i].marker);
                if (isNew) view.Initialize(memberViews, iconLibrary, _settings);
                else view.Refresh(memberViews, iconLibrary, _settings);
                view.PositionAt(centroid, Parent);
                if (view.TryGetComponent(out Canvas clusterCanvas)) WorldLayers.Seat(clusterCanvas, WorldLayerId.Markers, WorldDepth.Cm(centroid, face.position, face.forward), WorldStackRule.MarkRank);

                float bandDistance = ClusterGrouping.RepresentativeDistance(group, _settings.cluster_band_source, centroidEff);
                LodBand committedBand;
                if (_settings.cluster_band_hysteresis_enabled && _clusterBandCache.TryGetValue(signature, out var prevBand))
                    committedBand = FindBandWithHysteresis(bandDistance, bandEntries, prevBand, _settings.hysteresis_margin_m);
                else
                    committedBand = FindBand(bandDistance, bandEntries);
                _clusterBandCache[signature] = committedBand;

                int bestPriority = group[0].hierarchyLevelIndex;
                for (int i = 1; i < group.Count; i++)
                    if (group[i].hierarchyLevelIndex < bestPriority) bestPriority = group[i].hierarchyLevelIndex;
                var agg = ClusterGrouping.BuildAggregate(group, bestPriority, centroid, bandDistance);
                agg.clusterView = view;
                agg.band = committedBand;
                aggregates.Add(agg);

                for (int i = 0; i < group.Count; i++)
                {
                    var m = group[i];
                    absorbed.Add(m);
                    if (m.marker != null) m.marker.SetVisible(false, fade);
                }
            }

            if (absorbed.Count > 0)
            {
                var next = new List<VisualUnit>(visualUnits.Count - absorbed.Count + aggregates.Count);
                foreach (var u in visualUnits)
                    if (!absorbed.Contains(u)) next.Add(u);
                foreach (var agg in aggregates) next.Add(agg);
                visualUnits = next;
            }

            SweepStaleClusterViews(activeViews);
        }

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
                    _clusterDissolveMisses.Remove(view);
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
            _activeClusterViews.Clear();
            for (int i = 0; i < activeThisCycle.Count; i++)
                if (activeThisCycle[i] != null) _activeClusterViews.Add(activeThisCycle[i]);
            for (int i = 0; i < survivors.Count; i++)
                if (survivors[i] != null) _activeClusterViews.Add(survivors[i]);
        }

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

            var last = bands.Count - 1;
            return new LodBand
            {
                Index = last,
                MaxDistanceM = bands[last].max_distance_m,
                MaxVisibleCount = bands[last].max_visible_count
            };
        }

        public static LodBand FindBandWithHysteresis(
            float effectiveDistance,
                        List<LodBandEntry> bands,
            LodBand prevBand,
            float hysteresisMargin)
        {
            var rawBand = FindBand(effectiveDistance, bands);

            if (rawBand.Index == prevBand.Index)
                return rawBand;

            if (rawBand.Index > prevBand.Index)
                return rawBand;

            var biasedBand = FindBand(effectiveDistance + hysteresisMargin, bands);
            if (biasedBand.Index >= prevBand.Index)
                return prevBand;

            return rawBand;
        }

        public static float DensityFactor(float neighborCount, int shrinkStart, int clusterMin, float floor = DefaultShrinkFloor)
        {
            if (clusterMin <= shrinkStart) return 1f;
            float t = Mathf.InverseLerp(shrinkStart, clusterMin, neighborCount);
            return Mathf.Lerp(1f, Mathf.Clamp(floor, MinShrinkFloor, 1f), t);
        }

        public const float DefaultShrinkFloor = 0.4f;
        public const float MinShrinkFloor = 0.1f;

        public static void ApplyDensityStrategy(
            List<VisualUnit> units,
            LodSettings settings,
            Dictionary<string, DensityHysteresisState> hysteresis)
        {
            if (settings == null || units == null || hysteresis == null) return;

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

        public static DensityState ComputeTargetDensityState(
            int neighborCount,
            LodSettings s,
            int shrinkStart,
            int clusterMin,
            bool selectedToHide = false)
        {
            if (SafetyNet.ExceedsThreshold(s, clusterMin, neighborCount))
                return DensityState.Clustered;

            if (s == null) return DensityState.Normal;

            switch (s.density_response_mode)
            {
                case "none":
                    return DensityState.Normal;
                case "select_hide":
                    return selectedToHide ? DensityState.Clustered : DensityState.Normal;
                case "cluster":
                    return neighborCount >= clusterMin ? DensityState.Clustered : DensityState.Normal;
                case "shrink_and_fade":
                    return neighborCount >= shrinkStart ? DensityState.Shrinking : DensityState.Normal;
                                case "hybrid":
                    if (neighborCount >= clusterMin) return DensityState.Clustered;
                    if (neighborCount >= shrinkStart) return DensityState.Shrinking;
                    return DensityState.Normal;

                default:
                    return DensityState.Normal;
            }
        }

        public static DensityState CommitDensityState(
            string poiId,
            DensityState target,
            Dictionary<string, DensityHysteresisState> hysteresis)
        {
            if (!hysteresis.TryGetValue(poiId, out var h))
                h = new DensityHysteresisState { committed = DensityState.Normal, pending = DensityState.Normal, pendingCycles = 0 };

            if (target == h.committed)
            {
                h.pending = h.committed;
                h.pendingCycles = 0;
            }
            else if (target == h.pending)
            {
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
                h.pending = target;
                h.pendingCycles = 1;
            }

            hysteresis[poiId] = h;
            return h.committed;
        }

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
                    unit.shrinkScale = DensityFactor(unit.neighborCount, shrinkStart, clusterMin, shrinkFloor);
                    unit.isVisible = true;
                    break;
                case DensityState.Clustered:
                    unit.shrinkScale = 1f;
                    unit.isVisible = false;
                    break;
            }
        }

        public static bool IsDensityConfigValid(LodSettings s) =>
            s != null && s.cluster_min_count > 0 && s.shrink_start_neighbor_count < s.cluster_min_count;

        public static bool ShouldAggregate(VisualUnit unit, LodSettings settings)
        {
            if (unit == null || unit.densityState != DensityState.Clustered) return false;
            string mode = settings?.density_response_mode;
            if (mode == "cluster" || mode == "hybrid") return true;
            if (mode == "none" || mode == null) return false;
            return SafetyNet.ExceedsThreshold(settings, settings.cluster_min_count, unit.neighborCount);
        }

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

    public struct LodBand
    {
        public int Index;
        public float MaxDistanceM;
        public int MaxVisibleCount;
    }

    public class VisualUnit
    {
        public MarkerView marker;
        public string poiId;
        public Vector3 worldPosition;
        public Vector2 screenPosition;
        public bool inView;
        public bool isVisible = true;
        public float effectiveDistance;
        public LodBand band;
        public int neighborCount;
        public float shrinkScale = 1f;
        public DensityState densityState;

        public List<VisualUnit> clusterMembers;
        public MarkerClusterView clusterView;
        public int hierarchyLevelIndex = int.MaxValue;
    }

    public enum DensityState : byte
    {
        Normal,
        Shrinking,
        Clustered,
    }

    public struct DensityHysteresisState
    {
        public DensityState committed;
        public DensityState pending;
        public int pendingCycles;
    }
}
