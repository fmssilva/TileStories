using System;
using System.Collections.Generic;
using Immersal.XR;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using TileStories.Services;
using TileStories.Wall;
using static TileStories.DevTools.DevPanelParts;

namespace TileStories.DevTools
{
    // The dev panel's Tracking spike section: AR states, locks, jitter, the drift walk.
    // The dev panel's "Tracking spike" section (T4 tablet session; developer English): a logger, no kit rule (TrackingSpikeLog).
    //   - Start log: every ARSession.state change, the tracker's successes and failures (Immersal's Localizer when the scene has one,
    //     else the wall tracker's locks), the AR session host's Lost, the wall's correction per success; one `Tracking:` line each (adb logcat -s TileStories).
    //   - Hold still 5 s: the camera's jitter (mm, degrees). Next zone: the next lock logs how long the walk to it took.
    //   - Drift walk: the panel closes, a crosshair and three taps over the camera: Left end, Right end (3.60 m along the frame), Back at
    //     left. Each tap hits the real wall (an AR plane; the plane finder is added to the AR rig for the walk) or, without one, the
    //     virtual wall's plane; the summary logs the span against 3.60 m, the loop's closure and the markers' anchor shift.
    public sealed class TrackingSpikeSection : VisualElement
    {
        private readonly Func<VisualElement> _devRoot;
        private readonly Func<VisualElement> _panel;
        private readonly List<ARRaycastHit> _hits = new List<ARRaycastHit>();
        private DevTicker _ticker;
        private Localizer _localizer;
        private IWallTracker _tracker;
        private WallArSessionHost _arHost;
        private double _t0;

        public TrackingSpikeLog Log { get; private set; }
        public bool Logging => _ticker != null;
        public Button LogButton { get; }
        public Button HoldButton { get; }
        public Button ZoneButton { get; }
        public Button DriftButton { get; }
        public Label Readout { get; }
        // The drift walk's layer over the camera (null until the first walk) and its taps
        public VisualElement DriftLayer { get; private set; }
        public Button LeftButton { get; private set; }
        public Button RightButton { get; private set; }
        public Button BackButton { get; private set; }
        public Button DoneButton { get; private set; }
        public Label DriftReadout { get; private set; }
        // Where the tracker's events come from: "immersal", the wall tracker's type, both, or "none"
        public string Source { get; private set; } = "none";

        // devRoot: where the drift layer goes (the dev document's root); panel: the settings panel the walk closes
        public TrackingSpikeSection(Func<VisualElement> devRoot = null, Func<VisualElement> panel = null)
        {
            _devRoot = devRoot;
            _panel = panel;
            name = "tracking-spike";
            Add(Text("Logs every AR state change, each lock and its correction, as `Tracking:` lines (adb logcat -s TileStories).", 12, Dim));
            LogButton = Action("Start log", "tracking-log", ToggleLog);
            HoldButton = Action("Hold still 5 s", "tracking-hold", HoldStill);
            ZoneButton = Action("Next zone", "tracking-zone", NextZone);
            DriftButton = Action("Drift walk", "tracking-drift", OpenDriftWalk);
            Add(Buttons(8, 100, LogButton, HoldButton));
            Add(Buttons(2, 100, ZoneButton, DriftButton));
            Readout = Text("Not logging.", 13, Color.white, "tracking-readout");
            Readout.style.marginTop = 8;
            Add(Readout);
            schedule.Execute(Refresh).Every(250);
        }

        private double Now => Time.realtimeSinceStartupAsDouble - _t0;

        // Start or stop the log
        public void ToggleLog()
        {
            if (Logging) StopLog(); else StartLog();
        }

        // Listen to the AR session and the tracker; the first line is the state now
        public void StartLog()
        {
            if (Logging) return;
            _t0 = Time.realtimeSinceStartupAsDouble;
            Log = new TrackingSpikeLog(TsLog.Info);
            _ticker = DevTicker.Make("DevTrackingSpike");
            _ticker.Tick += Tick;
            ARSession.stateChanged += OnSessionState;
            // - Immersal's tries (maps, failures) when the scene has its Localizer, else the wall tracker's locks (the mock's); the AR
            //   session host's Lost either way (the tracker never calls the wall lost)
            _localizer = UnityEngine.Object.FindAnyObjectByType<Localizer>();
            if (_localizer != null)
            {
                _localizer.OnSuccessfulLocalizations.AddListener(OnImmersalSuccess);
                _localizer.OnFailedLocalizations.AddListener(OnImmersalFailure);
            }
            var session = UnityEngine.Object.FindAnyObjectByType<WallSession>();
            _tracker = session != null ? session.GetComponent<IWallTracker>() : null;
            if (_tracker != null && _localizer == null) _tracker.OnWallLocalised += OnTrackerLock;
            _arHost = session != null ? WallArSessionHost.Of(session) : null;
            if (_arHost != null) _arHost.Session.StateChanged += OnArState;
            Source = (_localizer != null ? "immersal" : "") + (_localizer != null && _tracker != null ? " + " : "")
                + (_tracker != null ? _tracker.GetType().Name : "");
            if (Source.Length == 0) Source = "none";
            TsLog.Info("Tracking: log started source=" + Source);
            Log.OnState(Now, ARSession.state.ToString(), ARSession.notTrackingReason.ToString());
            LogButton.text = "Stop log";
            Mark(LogButton, true);
        }

        // Stop listening (the lines already written stay in the log)
        public void StopLog()
        {
            if (!Logging) return;
            ARSession.stateChanged -= OnSessionState;
            if (_localizer != null)
            {
                _localizer.OnSuccessfulLocalizations.RemoveListener(OnImmersalSuccess);
                _localizer.OnFailedLocalizations.RemoveListener(OnImmersalFailure);
            }
            if (_tracker != null && _localizer == null) _tracker.OnWallLocalised -= OnTrackerLock;
            if (_arHost != null) _arHost.Session.StateChanged -= OnArState;
            _localizer = null; _tracker = null; _arHost = null;
            _ticker.Dispose(); _ticker = null;
            TsLog.Info("Tracking: log stopped ok=" + Log.Successes + " fail=" + Log.Failures);
            LogButton.text = "Start log";
            Mark(LogButton, false);
        }

        // Measure the camera's jitter for 5 s (the log starts if it was off)
        public void HoldStill()
        {
            StartLog();
            Log.BeginHoldStill(Now);
        }

        // Walking to the next zone: the next lock logs the time
        public void NextZone()
        {
            StartLog();
            Log.MarkZone(Now);
        }

        // ---- the feed ----

        private void OnSessionState(ARSessionStateChangedEventArgs args) => Log?.OnState(Now, args.state.ToString(), ARSession.notTrackingReason.ToString());

        private void OnImmersalSuccess(int[] maps) => Log?.OnSuccess(Now, maps, WallPose());

        private void OnImmersalFailure() => Log?.OnFailure(Now);

        private void OnTrackerLock(Pose pose) => Log?.OnSuccess(Now, null, pose);

        private void OnArState(ArSessionState before, ArSessionState now)
        {
            if (now == ArSessionState.Lost) Log?.OnTrackerLost(Now);
        }

        private void Tick()
        {
            var cam = Camera.main;
            if (cam != null && Log != null) Log.OnCamera(Now, new Pose(cam.transform.position, cam.transform.rotation));
        }

        // The wall's frame as Immersal moved it (the XRSpace), else the wall session's
        private static Pose WallPose()
        {
            var space = UnityEngine.Object.FindAnyObjectByType<XRSpace>();
            if (space != null) return new Pose(space.transform.position, space.transform.rotation);
            var root = WallRoot();
            return root != null ? new Pose(root.position, root.rotation) : Pose.identity;
        }

        private static Transform WallRoot()
        {
            var session = UnityEngine.Object.FindAnyObjectByType<WallSession>();
            return session != null ? session.MarkerSpawnRoot : null;
        }

        private void Refresh()
        {
            Readout.text = !Logging ? (Log == null ? "Not logging." : "Stopped. " + Log.LastLine)
                : "Source: " + Source + "\nState: " + Log.State + " (" + Log.Reason + ")  ok " + Log.Successes + "  fail " + Log.Failures
                  + (Log.HoldingStill ? "\nHolding still..." : "") + "\n" + Log.LastLine;
            if (DriftReadout != null && Log != null) DriftReadout.text = Log.LastLine;
        }

        // ---- the drift walk ----

        // Close the panel and show the crosshair with the three taps
        public void OpenDriftWalk()
        {
            StartLog();
            EnsurePlaneFinder();
            var panel = _panel?.Invoke();
            if (panel != null) panel.style.display = DisplayStyle.None;
            EnsureDriftLayer();
            DriftLayer.style.display = DisplayStyle.Flex;
            DriftLayer.BringToFront();
        }

        // One tap of the walk: the crosshair's hit on the wall, the nearest marker, the markers' world positions
        public void Tap(string name)
        {
            StartLog();
            var tap = new DriftTap { Name = name, TimeS = Now };
            var cam = Camera.main;
            var root = WallRoot();
            var centre = new Vector2(Screen.width / 2f, Screen.height / 2f);
            var raycaster = UnityEngine.Object.FindAnyObjectByType<ARRaycastManager>();
            if (raycaster != null && raycaster.Raycast(centre, _hits, TrackableType.PlaneWithinPolygon) && _hits.Count > 0)
            {
                tap.OnRealSurface = true;
                tap.HitWorld = _hits[0].pose.position;
            }
            else if (cam != null && root != null)
            {
                var ray = cam.ScreenPointToRay(centre);
                var plane = new Plane(root.forward, root.position);
                tap.HitWorld = plane.Raycast(ray, out float d) ? ray.GetPoint(d) : cam.transform.position;
            }
            var markers = new List<(string Id, Vector3 Wall)>();
            var session = UnityEngine.Object.FindAnyObjectByType<WallSession>();
            if (session != null && root != null)
            {
                tap.HitWall = root.InverseTransformPoint(tap.HitWorld);
                foreach (var m in session.SpawnedMarkers)
                {
                    if (m == null || string.IsNullOrEmpty(m.PoiId)) continue;
                    tap.MarkersWorld[m.PoiId] = m.transform.position;
                    markers.Add((m.PoiId, root.InverseTransformPoint(m.transform.position)));
                }
            }
            var nearest = TrackingSpikeRule.Nearest(tap.HitWall, markers);
            tap.NearestMarker = nearest.Id;
            tap.NearestMarkerWall = nearest.Wall;
            Log.OnTap(tap);
            Refresh();
        }

        // Close the walk's layer; the panel comes back with the walk's lines
        public void CloseDriftWalk()
        {
            if (DriftLayer != null) DriftLayer.style.display = DisplayStyle.None;
            var panel = _panel?.Invoke();
            if (panel != null) panel.style.display = DisplayStyle.Flex;
        }

        // The real wall's plane under the crosshair needs AR Foundation's plane finder and raycaster on the AR rig: added for the walk
        // (vertical planes), never in the scene
        private static void EnsurePlaneFinder()
        {
            var origin = UnityEngine.Object.FindAnyObjectByType<XROrigin>();
            if (origin == null) return;
            var planes = origin.GetComponent<ARPlaneManager>();
            if (planes == null) planes = origin.gameObject.AddComponent<ARPlaneManager>();
            planes.requestedDetectionMode = PlaneDetectionMode.Vertical;
            if (origin.GetComponent<ARRaycastManager>() == null) origin.gameObject.AddComponent<ARRaycastManager>();
        }

        private void EnsureDriftLayer()
        {
            var host = _devRoot?.Invoke() ?? this;
            if (DriftLayer == null)
            {
                DriftLayer = new VisualElement { name = "tracking-drift-layer", pickingMode = PickingMode.Ignore };
                DriftLayer.style.position = Position.Absolute;
                DriftLayer.style.left = 0; DriftLayer.style.right = 0; DriftLayer.style.top = 0; DriftLayer.style.bottom = 0;
                DriftLayer.Add(Crosshair());
                var foot = Plate("tracking-drift-foot");
                foot.style.left = 12; foot.style.right = 12; foot.style.bottom = 24;
                foot.pickingMode = PickingMode.Position;
                DriftReadout = Text("Aim the cross at the frame's left end mark, tap Left end; walk to the right end mark, tap Right end; "
                    + "come back, tap Back at left.", 12, Color.white, "tracking-drift-readout");
                foot.Add(DriftReadout);
                LeftButton = Action("Left end", "tracking-drift-left", () => Tap(TrackingSpikeLog.TapLeft));
                RightButton = Action("Right end", "tracking-drift-right", () => Tap(TrackingSpikeLog.TapRight));
                BackButton = Action("Back at left", "tracking-drift-back", () => Tap(TrackingSpikeLog.TapBack));
                DoneButton = Action("Done", "tracking-drift-done", CloseDriftWalk);
                // - one row of four on a wide screen, two by two on a narrow one (a 120 pt minimum each)
                var taps = Buttons(6, 120, LeftButton, RightButton, BackButton, DoneButton);
                foreach (var tapButton in taps.Children()) tapButton.style.flexBasis = new Length(22, LengthUnit.Percent);
                foot.Add(taps);
                DriftLayer.Add(foot);
            }
            if (DriftLayer.parent != host) host.Add(DriftLayer);
        }

        // A thin cross at the screen's centre (two bars, a dark edge so it reads on a white tile and on a dark one)
        private static VisualElement Crosshair()
        {
            var cross = new VisualElement { name = "tracking-crosshair", pickingMode = PickingMode.Ignore };
            cross.style.position = Position.Absolute;
            cross.style.left = new Length(50, LengthUnit.Percent); cross.style.top = new Length(50, LengthUnit.Percent);
            foreach (bool across in new[] { true, false })
            {
                var bar = new VisualElement { pickingMode = PickingMode.Ignore };
                bar.style.position = Position.Absolute;
                bar.style.backgroundColor = Color.white;
                bar.style.borderTopWidth = 1; bar.style.borderBottomWidth = 1; bar.style.borderLeftWidth = 1; bar.style.borderRightWidth = 1;
                var edge = new Color(0f, 0f, 0f, 0.8f);
                bar.style.borderTopColor = edge; bar.style.borderBottomColor = edge; bar.style.borderLeftColor = edge; bar.style.borderRightColor = edge;
                bar.style.width = across ? 40 : 4; bar.style.height = across ? 4 : 40;
                bar.style.left = across ? -20 : -2; bar.style.top = across ? -2 : -20;
                cross.Add(bar);
            }
            return cross;
        }
    }
}
