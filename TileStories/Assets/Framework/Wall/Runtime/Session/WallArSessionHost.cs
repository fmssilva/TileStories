// The wall's AR session host: frame facts in, markers' content out.
// One per WallSession (Of): steps WallArSession each frame (unscaled time, foreground, device tracking, locks); the markers' content channel (hidden, never destroyed;
// clusters follow), WallSteady, the hint, Resumed/WalkedOff. Faded: the lost wall's fade, set only by OffWallFlow (U-WC2-8d). Flat: no session step. Dev stand-ins only from DevTools.
using System;
using UnityEngine;

namespace TileStories.Wall
{
    [DisallowMultipleComponent]
    public sealed class WallArSessionHost : MonoBehaviour
    {
        private WallSession _session;
        private IWallTracker _tracker;
        private int _locks;
        private double _lastT = -1;
        private bool _paused, _unfocused;
        private bool _flat;
        private bool _noAr;
        private FlatWallView _flatView;

        public WallArSession Session { get; } = new WallArSession();

        public ArSessionState State => Session.Status.State;
        public bool ContentShown => _flat || Session.ContentShown && !_faded;

        public bool Faded
        {
            get => _faded;
            internal set
            {
                if (_faded == value) return;
                _faded = value;
                ApplyContent(true);
            }
        }
        private bool _faded;
        public bool WallSteady => !_flat && Session.WallSteady;

        public TrackingHint Hint
        {
            get
            {
                var last = Session.Last;
                if (_flat || last == null || State == ArSessionState.Localising || State == ArSessionState.Background) return TrackingHint.None;
                return last.Hint;
            }
        }

        public DeviceTracking? DeviceStandIn { get; set; }

        public bool NoArStandIn
        {
            get => _noArStandIn;
            set { _noArStandIn = value; FollowNoAr(); }
        }
        private bool _noArStandIn;

        public bool NoAr => _noAr;
        public event Action NoArChanged;

        public event Action SteadyChanged;
        public event Action HintChanged;

        public FlatWallView FlatView => _flatView;
        public bool Flat => _flat;

        public static WallArSessionHost Of(WallSession session)
        {
            if (session == null) return null;
            var host = session.GetComponent<WallArSessionHost>();
            if (host == null) host = session.gameObject.AddComponent<WallArSessionHost>();
            host.Bind(session);
            return host;
        }

        private void Bind(WallSession session)
        {
            if (_session == session) return;
            _session = session;
            _tracker = session.GetComponent<IWallTracker>();
            if (_tracker != null) _tracker.OnWallLocalised += OnLock;
            _session.MarkersChanged += ApplyContentNow;
            Session.ContentChanged += OnContentChanged;
            Session.SteadyChanged += OnSteadyChanged;
            Session.StateChanged += OnStateChanged;
        }

        private void OnDestroy()
        {
            if (_tracker != null) _tracker.OnWallLocalised -= OnLock;
            if (_session != null) _session.MarkersChanged -= ApplyContentNow;
            if (_flatView != null) Destroy(_flatView.gameObject);
        }

        public void SessionStarted() => Session.Started();

        public void ShowFlat(bool on, Texture2D photo = null)
        {
            if (on == _flat && (!on || _flatView != null)) return;
            _flat = on;
            if (on)
            {
                if (_flatView == null) _flatView = FlatWallView.Make(_session, photo);
                AppMetricsFlat();
            }
            else if (_flatView != null)
            {
                Destroy(_flatView.gameObject);
                _flatView = null;
            }
            ApplyContentNow();
            SteadyChanged?.Invoke();
            HintChanged?.Invoke();
        }

        public void SetForeground(bool front)
        {
            _paused = !front;
            _unfocused = false;
        }

        private void OnApplicationPause(bool paused)
        {
            if (!Application.isEditor) _paused = paused;
        }

        private void OnApplicationFocus(bool focus)
        {
            if (!Application.isEditor) _unfocused = !focus;
        }

        private void OnLock(Pose _) => _locks++;

        private void Update()
        {
            FollowNoAr();
            double now = Time.realtimeSinceStartupAsDouble;
            double dt = _lastT < 0 ? 0 : now - _lastT;
            _lastT = now;
            if (_flat || _tracker == null)
            {
                Session.StepAway(!_paused && !_unfocused, dt);
                return;
            }
            var hintBefore = Hint;
            Session.Step(new ArSessionInput
            {
                Dt = dt,
                Foreground = !_paused && !_unfocused,
                Device = DeviceStandIn ?? (_tracker != null ? _tracker.Device : DeviceTracking.None),
                Localised = _locks > 0,
            });
            _locks = 0;
            if (Hint != hintBefore) HintChanged?.Invoke();
        }

        private void FollowNoAr()
        {
            bool noAr = _noArStandIn || (_tracker != null && !_tracker.ArSupported);
            if (noAr == _noAr) return;
            _noAr = noAr;
            TileStories.Services.TsLog.Info("[ArSession] " + (noAr ? "no AR on this phone" : "AR available"));
            NoArChanged?.Invoke();
        }

        private void OnStateChanged(ArSessionState before, ArSessionState now) => HintChanged?.Invoke();

        private void OnSteadyChanged(bool _) => SteadyChanged?.Invoke();

        private void OnContentChanged(bool _) => ApplyContent(true);

        private void ApplyContentNow() => ApplyContent(false);

        private void ApplyContent(bool fade)
        {
            if (_session == null) return;
            bool shown = ContentShown;
            float clusterFade = 0f;
            foreach (var marker in _session.SpawnedMarkers)
            {
                if (marker == null) continue;
                float f = fade ? marker.RevealDurationSeconds : 0f;
                clusterFade = Mathf.Max(clusterFade, f);
                marker.SetContentShown(shown, f);
            }
            foreach (var cluster in FindObjectsByType<MarkerClusterView>(FindObjectsSortMode.None))
                cluster.RefreshContent(clusterFade);
        }

        private static void AppMetricsFlat() =>
            TileStories.Services.AppMetrics.Log(WallArSession.MetricFeature, WallArSession.MetricEv, "flat");

#if UNITY_EDITOR
        [ContextMenu("Dev: lose the wall")]
        private void DevLose() => DeviceStandIn = DeviceTracking.None;

        [ContextMenu("Dev: find the wall")]
        private void DevFind() => DeviceStandIn = null;
#endif
    }
}
