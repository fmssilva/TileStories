// The wall's AR session host: frame facts in, markers' content out
using System;
using UnityEngine;

namespace TileStories.Wall
{
    // One per WallSession, on its object (WallArSessionHost.Of(session); the session attaches it at Awake). Thin: each frame it reads
    // the facts (the real time since the last frame, unscaled, so a step out of the background carries the whole gap; the app in front;
    // the tracker's device tracking; a lock since the last frame) and steps WallArSession (ArSessionRule). Its answer:
    //   - the markers' content channel (MarkerView.SetContentShown; their clusters follow): hidden, never destroyed, same instances;
    //   - WallSteady: IArWall.IsLocalised (WallArSurface) and LookAwayRule's Tracking for Guide and Routes;
    //   - the hint (Hint: the main AR screen's record main.hint, drawn by AppShell);
    //   - Resumed / WalkedOff (typed events of WallArSession).
    // The flat wall (Flat, set by AppShell for a phone without AR): no session step, the content shown, never steady; FlatWallView draws it.
    // It and a wall with no tracker still follow the background (WallArSession.StepAway): their step back to the front raises Resumed.
    // Dev stand-ins (DeviceStandIn: lose / find; NoArStandIn: a phone without AR) are set only by the dev tools (DevTools); a release
    // build never sets them.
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
        public bool ContentShown => _flat || Session.ContentShown;
        // The wall is where the app thinks it is (never on the flat wall: nothing stands in the room)
        public bool WallSteady => !_flat && Session.WallSteady;

        // The main AR screen's hint now: Lost (after its fade), Relocalising and Limited show the one system hint (decision 3); the
        // first search (Localising) is the scan frame's, the flat wall shows none
        public TrackingHint Hint
        {
            get
            {
                var last = Session.Last;
                if (_flat || last == null || State == ArSessionState.Localising || State == ArSessionState.Background) return TrackingHint.None;
                return last.Hint;
            }
        }

        // Dev stand-in for the device's tracking (null: the tracker's own)
        public DeviceTracking? DeviceStandIn { get; set; }

        // Dev stand-in: behave as a phone without AR
        public bool NoArStandIn
        {
            get => _noArStandIn;
            set { _noArStandIn = value; FollowNoAr(); }
        }
        private bool _noArStandIn;

        // The phone runs no AR (the tracker says so, or the dev stand-in)
        public bool NoAr => _noAr;
        public event Action NoArChanged;

        // Raised when WallSteady changes (WallArSurface's LocalisationChanged)
        public event Action SteadyChanged;
        // Raised when the hint to show changes
        public event Action HintChanged;

        // The flat wall drawn now (null: none)
        public FlatWallView FlatView => _flatView;
        public bool Flat => _flat;

        // The session's host, attached on first use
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

        // The AR session started (AppShell, at the camera's Allow): the time to the first lock counts from now
        public void SessionStarted() => Session.Started();

        // Show or leave the flat wall (AppShell: a phone without AR whose App > Main AR screen says the flat wall); photo: the wall's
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

        // The app in front or not: a device's pause and focus (the Editor ignores them: a test run behind other windows is no
        // background); tests and the dev tools call it to plant a background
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
            // - the flat wall has no session, nor has a wall with no tracker (a test's bare wall): only their background is followed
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

        // The content channel changed: the markers fade with their own reveal's length (out after a loss, back on a find)
        private void OnContentChanged(bool _) => ApplyContent(true);

        // The marker set changed (a spawn, a reconcile): the new markers take the channel at once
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
            // - a cluster fades with its members, as long as the longest of theirs
            foreach (var cluster in FindObjectsByType<MarkerClusterView>(FindObjectsSortMode.None))
                cluster.RefreshContent(clusterFade);
        }

        private static void AppMetricsFlat() =>
            TileStories.Services.AppMetrics.Log(WallArSession.MetricFeature, WallArSession.MetricEv, "flat");

#if UNITY_EDITOR
        // Dev: lose the wall (Editor Play: the component's menu; a device: the dev panel)
        [ContextMenu("Dev: lose the wall")]
        private void DevLose() => DeviceStandIn = DeviceTracking.None;

        // Dev: the device tracks again (the tracker's next lock finds the wall)
        [ContextMenu("Dev: find the wall")]
        private void DevFind() => DeviceStandIn = null;
#endif
    }
}
