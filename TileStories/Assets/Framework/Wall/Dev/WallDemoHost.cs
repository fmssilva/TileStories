using System.Collections.Generic;
using UnityEngine;
using TileStories.Data;
using TileStories.Find;

namespace TileStories.Wall
{
    // The developer-only demos of one wall session (Editor and development builds only; this file compiles into TileStories.DevTools):
    // the three demo stages that can run instead of the wall's own markers (the LOD demo field, the displacement demo, the search demo)
    // and the two preview grids (effects, outline). It sits on the session's object and attaches through the session's dev hook
    // (WallSession.DemoStagesFactory, filled by DevHooks at load): it answers IWallDemoStages, follows the session's lifecycle events for the
    // grids, and adds the search demo's vocabulary to Find's index while that demo runs. The live demo appliers are here too.
    [DisallowMultipleComponent]
    public sealed class WallDemoHost : MonoBehaviour, IWallDemoStages
    {
        private WallSession _session;

        // The dev-only LOD demo field: where it lives, its markers, the Editor camera's trip to its stage
        private readonly DemoFieldStage _demoField = new();

        // The dev-only displacement demo, on its own stage
        private readonly DemoFieldStage _displacementDemo = new(DemoFieldStage.DisplacementDemoStagePosition);

        // The dev-only search & filter demo, on its own stage
        private readonly DemoFieldStage _searchDemo = new(DemoFieldStage.SearchDemoStagePosition);

        // Root of the dev-only effects preview grid, or null when it was not spawned.
        public GameObject EffectsPreviewRoot { get; private set; }

        // Root of the dev-only outline preview grid, or null when it was not spawned.
        public GameObject OutlinePreviewRoot { get; private set; }

        // Root of the dev-only LOD demo field, or null when it was not spawned.
        public GameObject DemoFieldRoot => _demoField.Root;

        // Root of the dev-only displacement demo, or null when it was not spawned.
        public GameObject DisplacementDemoRoot => _displacementDemo.Root;

        // Root of the dev-only search & filter demo, or null when it was not spawned.
        public GameObject SearchDemoRoot => _searchDemo.Root;

        public bool AnyOn => _demoField.IsOn || _displacementDemo.IsOn || _searchDemo.IsOn;

        public bool PausesLod =>
            (_displacementDemo.IsOn && DisplacementDemoSpawner.PausesLod(_session.Config?.displacement_demo))
            || (_searchDemo.IsOn && SearchDemoSpawner.PausesLod(_session.Config?.search_demo));

        // The session's demo host (the dev hook makes it on the session's first use)
        public static WallDemoHost Of(WallSession session) => session != null ? session.DemoStages as WallDemoHost : null;

        // The dev hook's factory: put the demo host on the session's object and follow the session's lifecycle
        public static WallDemoHost AttachTo(WallSession session)
        {
            var host = session.GetComponent<WallDemoHost>();
            if (host == null) host = session.gameObject.AddComponent<WallDemoHost>();
            if (host._session == session) return host;
            host._session = session;
            session.Spawned += host.SpawnPreviews;
            session.MarkerLookChanged += host.RebuildPreviewsForLook;
            session.EffectLookChanged += host.RebuildEffectsPreview;
            FindHost.Of(session).AddingVocabulary += host.AddSearchDemoVocabulary;
            return host;
        }

        // (Re)build the dev-only demos (the LOD demo field, the displacement demo, the search demo): the markers of the one now on, or null
        public IReadOnlyList<MarkerView> Rebuild()
        {
            var config = _session.Config;
            var prefab = _session.PoiAnchorPrefab;
            var cam = Camera.main;
            bool fieldOn = DemoFieldSpawner.ShouldSpawn(config, prefab, cam);
            bool displacementOn = DisplacementDemoSpawner.ShouldSpawn(config, prefab, cam);
            bool searchOn = SearchDemoSpawner.ShouldSpawn(config, prefab, cam);
            // - a stage that turns off goes first: it gives the camera back before another stage takes it
            if (!fieldOn) _demoField.Rebuild(false, cam, null);
            if (!displacementOn) _displacementDemo.Rebuild(false, cam, null);
            if (!searchOn) _searchDemo.Rebuild(false, cam, null);
            if (fieldOn) _demoField.Rebuild(true, cam, (pose, markers) =>
                DemoFieldSpawner.Spawn(config, prefab, pose, _session.MarkerSpawnRoot, _session.InitialiseMarker, markers));
            if (displacementOn) _displacementDemo.Rebuild(true, cam, (pose, markers) =>
                DisplacementDemoSpawner.Spawn(config, prefab, pose, _session.MarkerSpawnRoot, _session.InitialiseMarker, markers));
            if (searchOn) _searchDemo.Rebuild(true, cam, (pose, markers) =>
                SearchDemoSpawner.Spawn(config, prefab, pose, _session.MarkerSpawnRoot, _session.InitialiseMarker, markers));

            var demo = _demoField.IsOn ? _demoField : _displacementDemo.IsOn ? _displacementDemo : _searchDemo.IsOn ? _searchDemo : null;
            return demo?.Markers;
        }

        // Swap in new search demo settings on a running wall: the demo is rebuilt (or removed)
        public void ApplySearchDemo(SearchDemoSettings settings)
        {
            if (_session.Config == null || settings == null) return;
            _session.Config.search_demo = settings;
            _session.RebuildRunningMarkers();
        }

        // Swap in new displacement demo settings on a running wall: the demo is rebuilt (or removed)
        public void ApplyDisplacementDemo(DisplacementDemoSettings settings)
        {
            if (_session.Config == null || settings == null) return;
            _session.Config.displacement_demo = settings;
            _session.RebuildRunningMarkers();
        }

        // Swap in new demo field settings on a running wall: the field is rebuilt (or removed)
        public void ApplyDemoField(DemoFieldSettings settings)
        {
            if (_session.Config == null || settings == null) return;
            _session.Config.demo_field = settings;
            _session.RebuildRunningMarkers();
        }

        // While the search demo runs, its fields and synonym group join the index's vocabulary
        private void AddSearchDemoVocabulary(List<SearchFieldDefinition> fields, List<SynonymGroup> synonyms)
        {
            if (_searchDemo.IsOn) SearchDemoLayout.AddDemoVocabulary(_session.Config.search_demo, fields, synonyms);
        }

        // The wall spawned: the effects grid, then the outline grid (each spawner decides whether it is on and allowed)
        private void SpawnPreviews()
        {
            SpawnEffectsPreview();
            SpawnOutlinePreview();
        }

        // A live marker-look edit: the outline grid reflects the wall's levels/colours/mode, and the effects/hierarchy grid's per-level cells
        // are built from the level looks (size_cm, show_label, rotate_contour, reveal) that edit owns -- both rebuild
        private void RebuildPreviewsForLook()
        {
            RebuildOutlinePreview();
            RebuildEffectsPreview();
        }

        // Build the dev-only effects preview grid from the current config (null when off or not allowed)
        private void SpawnEffectsPreview()
        {
            EffectsPreviewRoot = EffectsPreviewSpawner.TrySpawn(_session.Config, _session.PoiAnchorPrefab, Camera.main,
                (view, anchor, style) => _session.InitialiseMarkerLook(view, anchor, style));
        }

        // Build the dev-only outline preview grid from the current config (null when off or not allowed)
        private void SpawnOutlinePreview()
        {
            OutlinePreviewRoot = OutlinePreviewSpawner.TrySpawn(_session.Config, _session.PoiAnchorPrefab, Camera.main,
                (view, anchor, style) => _session.InitialiseMarkerLook(view, anchor, style));
        }

        // Destroy and respawn the effects/hierarchy demo grid, carrying the developer's current
        // camera pan/zoom across the rebuild -- without this, EVERY marker/hierarchy
        // edit made while Play Mode runs snapped the grid camera back to its auto-fit framing,
        // since a rebuild gives the grid a brand new DevPreviewCameraDolly at zero. Object.Destroy
        // only schedules destruction for end-of-frame, so reading the outgoing dolly's offset here
        // (before the Destroy call) is still safe.
        private void RebuildEffectsPreview()
        {
            Vector2 pan = Vector2.zero;
            float zoom = 0f;
            if (EffectsPreviewRoot != null)
            {
                var outgoing = EffectsPreviewRoot.GetComponent<EffectsPreviewFocus>();
                if (outgoing != null) { pan = outgoing.Dolly.PanOffsetMetres; zoom = outgoing.Dolly.ZoomOffsetMetres; }
                Destroy(EffectsPreviewRoot);
            }
            EffectsPreviewRoot = null;
            SpawnEffectsPreview();
            EffectsPreviewRoot?.GetComponent<EffectsPreviewFocus>()?.Dolly.SetOffsets(pan, zoom);
        }

        // Same as RebuildEffectsPreview, for the outline demo grid.
        private void RebuildOutlinePreview()
        {
            Vector2 pan = Vector2.zero;
            float zoom = 0f;
            if (OutlinePreviewRoot != null)
            {
                var outgoing = OutlinePreviewRoot.GetComponent<OutlinePreviewFocus>();
                if (outgoing != null) { pan = outgoing.Dolly.PanOffsetMetres; zoom = outgoing.Dolly.ZoomOffsetMetres; }
                Destroy(OutlinePreviewRoot);
            }
            OutlinePreviewRoot = null;
            SpawnOutlinePreview();
            OutlinePreviewRoot?.GetComponent<OutlinePreviewFocus>()?.Dolly.SetOffsets(pan, zoom);
        }
    }
}
