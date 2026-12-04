// The wall scene's IArWall, steady as its AR session host says
using System;
using UnityEngine;
using TileStories.Data;

namespace TileStories.Wall
{
    // The wall scene's IArWall (_3.1 step 10B.1): the wall session's frame (MarkerSpawnRoot, where the POIs stand), localised while the
    // session's AR host says the wall is steady (WallArSessionHost.WallSteady: tracking or limited; lost, relocalising, the background
    // and the flat wall are not), the main camera as the viewer and the markers' own hierarchy sizes (the session's WallMarkerStyle,
    // the table the markers are sized by).
    public sealed class WallArSurface : IArWall, IDisposable
    {
        private readonly WallSession _session;
        private readonly WallArSessionHost _host;

        public event Action LocalisationChanged;

        public WallArSurface(WallSession session)
        {
            _session = session;
            _host = session != null ? WallArSessionHost.Of(session) : null;
            if (_host != null) _host.SteadyChanged += OnSteadyChanged;
        }

        public bool IsLocalised => _host != null && _host.WallSteady;

        public Transform Root => _session != null ? _session.MarkerSpawnRoot : null;

        public bool TryGetViewer(out Vector3 wallPosition)
        {
            var cam = Camera.main;
            var root = Root;
            wallPosition = cam != null && root != null ? root.InverseTransformPoint(cam.transform.position) : Vector3.zero;
            return cam != null && root != null;
        }

        public float MarkerDiameterOf(POIData poi) =>
            ((_session != null ? _session.MarkerStyle : WallMarkerStyle.Default).Levels.TryResolveByKey(poi?.hierarchy_level_key, out var style)
                ? style.SizeCm : MarkerHierarchyResolver.Fallback.SizeCm) / 100f;

        public void Dispose()
        {
            if (_host != null) _host.SteadyChanged -= OnSteadyChanged;
        }

        private void OnSteadyChanged() => LocalisationChanged?.Invoke();
    }
}
