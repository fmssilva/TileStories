// A laid piece: one aids sequence from the dock to its spot.
// Leaves the dock, flies (spot on screen) or rests at the side nearest it (off screen, phone chevron), outline + arrow while the visitor carries it, one overlap snap, then corners + cue + haptic + celebrate (§20).
// Made by PlaceWorldGroup.Lay, ticked by WorldLayer's one pass; every decision is SnapAidRule's (Step alone snaps; snapped stays snapped). Games and Compose only pass another PlacingAids. LiftM: 1 cm off the wall plane so the quad never z-fights the wall photo.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TileStories.Data;
using TileStories.Services;
using EnhancedTouch = UnityEngine.InputSystem.EnhancedTouch;

namespace TileStories.Wall
{
    public sealed class WorldItem
    {
        public string Id = "";
        public Texture Picture;
        public MediaWorld World = new();
        public float WidthM = DefaultWidthM;

        public const float DefaultWidthM = 0.4f;

        public Vector2 SizeM => new(WidthM, Picture != null && Picture.width > 0 ? WidthM * Picture.height / Picture.width : WidthM * 0.75f);
    }

    public sealed class WorldPiece : MonoBehaviour
    {
        public const float LiftM = 0.01f;
        public static float FlyS => KitTheme.Number("--ts-duration-piece-fly");
        private static readonly Dictionary<int, WorldPiece> Fingers = new();

        private PictureQuadContent _body;
        private PlacingAidsView _view;
        private WorldLayer _layer;
        private Func<Vector3[]> _spot;
        private Vector3 _centre, _from, _grab;
        private Vector2 _home;
        private float _flyT = -1f, _scale = 1f;
        private int _finger = -1;
        private bool _mouse, _settle;
        private Action _unbudget;

        public PlaceWorldGroup Group { get; private set; }
        public WorldItem Item { get; private set; }
        public PlacingAids Aids { get; set; }
        public WorldVerb Verb { get; private set; }
        public PlacingStep Step { get; private set; } = PlacingStep.Fly;
        public PlacingShow Showing { get; private set; }
        public double Overlap { get; private set; }
        public bool Carried { get; private set; }
        public bool IsSnapped { get; private set; }
        public bool Settling => _settle;
        public bool Floating { get; set; }
        public bool SpotOnScreen { get; private set; }
        public Rect SeenRect { get; private set; }
        public EdgeSide RestSide { get; private set; }
        public Vector3 Centre => _centre;
        public PlacingAidsView View => _view;
        public PictureQuadContent Body => _body;
        public Vector3[] Spot => _spot?.Invoke();
        public int Snaps { get; private set; }

        public event Action<WorldPiece> Snapped;

        internal static WorldPiece Make(PlaceWorldGroup group, WorldLayer layer, WorldItem item, PlacingAids aids, Func<Vector3[]> spot, Rect? origin)
        {
            var root = layer.Session.MarkerSpawnRoot;
            var go = new GameObject("World piece " + item.Id);
            go.transform.SetParent(root, false);
            var piece = go.AddComponent<WorldPiece>();
            piece.Group = group;
            piece._layer = layer;
            piece.Item = item;
            piece.Aids = aids;
            piece.Verb = WorldMediaRule.Verb(item.World);
            piece._spot = WorldMediaRule.Aided(piece.Verb) ? spot : null;
            int seenLayer = root.gameObject.layer;
            foreach (var m in layer.Session.SpawnedMarkers)
                if (m != null) { seenLayer = m.gameObject.layer; break; }
            piece._body = new PictureQuadContent(go.transform, seenLayer, item.Picture, item.SizeM);
            piece._view = new PlacingAidsView(layer.ScreenRoot());
            piece._unbudget = layer.Admit(piece.Verb, piece.Back);
            var cam = Camera.main;
            var start = origin ?? new Rect(0, 0, 0, 0);
            piece._home = origin.HasValue || cam == null ? start.center : new Vector2((float)ScreenFrame.Of(cam).W / 2, (float)ScreenFrame.Of(cam).H * 0.75f);
            piece._centre = cam != null ? piece.Under(cam, piece._home) : root.position;
            piece.Floating = piece._spot == null;
            return piece;
        }

        private void OnEnable()
        {
            EnhancedTouch.EnhancedTouchSupport.Enable();
            ScreenUIHit.Claim(Owns);
        }

        private void OnDisable()
        {
            ScreenUIHit.Unclaim(Owns);
            Let();
            EnhancedTouch.EnhancedTouchSupport.Disable();
        }

        private bool Owns(Vector2 px)
        {
            var cam = Camera.main;
            return !IsSnapped && (Carried || cam != null && SeenRect.Contains(ScreenFrame.Of(cam).ToPt(px)));
        }

        private void OnDestroy()
        {
            _unbudget?.Invoke();
            _body?.Dispose();
            _view?.Dispose();
        }

        public void Back()
        {
            if (this == null) return;
            Group?.Leave(this);
            Destroy(gameObject);
        }

        public void Float()
        {
            Let();
            Floating = true;
        }

        public void Find()
        {
            if (Floating && IsSnapped && _spot != null) _settle = true;
            Floating = _spot == null;
        }

        internal void Tick()
        {
            var cam = Camera.main;
            if (cam == null || _layer == null || _layer.Session == null) return;
            var wall = _layer.Session.MarkerSpawnRoot;
            var frame = ScreenFrame.Of(cam);
            var band = _layer.Band(frame);
            var area = new ScreenRect(band.X0, Math.Max(0, band.Y0), band.X1 - band.X0, band.Y1 - Math.Max(0, band.Y0));
            var keys = AppSettings.Service;
            var aids = Aids.Seen(keys.Bool(WallRegistrations.Hints), keys.Bool(WallRegistrations.Pointers));
            var spot = Floating ? null : Spot;
            bool hasSpot = spot != null;
            var spotCentre = hasSpot ? (spot[0] + spot[1] + spot[2] + spot[3]) / 4f : _centre;
            var seenSpot = Seen(cam, spotCentre);
            SpotOnScreen = hasSpot && !seenSpot.Behind && seenSpot.X >= area.L && seenSpot.X <= area.Right && seenSpot.Y >= area.T && seenSpot.Y <= area.Bottom;

            Carry(cam);
            Overlap = hasSpot ? SnapAidRule.Overlap(OnWall(Corners(wall)), OnWall(spot)) : 0;
            var step = IsSnapped && hasSpot ? PlacingStep.Snapped : SnapAidRule.Step(hasSpot, SpotOnScreen, Carried, Overlap, aids);
            if (!aids.Fly && step == PlacingStep.Fly) step = PlacingStep.Target;
            Step = step;

            RestSide = EdgeSide.None;
            float scale = 1f;
            if (step == PlacingStep.Fly) FlyTo(spotCentre);
            else if (!_settle) _flyT = -1f;
            if (step == PlacingStep.Guide && !Carried && area.W > 0 && area.H > 0)
            {
                var exit = EdgeGuideRule.Exit(new ScreenPoint(Math.Clamp(_home.x, area.L, area.Right), Math.Clamp(_home.y, area.T, area.Bottom)), seenSpot.Behind ? new ScreenPoint(area.L + area.W / 2, area.Bottom + area.H) : seenSpot, area.Right, area.Bottom);
                RestSide = exit.Side;
                var size = SeenSize(cam, wall) / _scale;
                scale = (float)SnapAidRule.RestScale(size.x, size.y, area);
                size *= scale;
                bool across = RestSide == EdgeSide.Left || RestSide == EdgeSide.Right;
                var rest = SnapAidRule.Rest(RestSide, across ? exit.Y : exit.X, size.x, size.y, area);
                _centre = Under(cam, new Vector2((float)(rest.L + rest.W / 2), (float)(rest.T + rest.H / 2)));
            }
            if (!Mathf.Approximately(scale, _scale))
            {
                _scale = scale;
                _body.Size(Item.SizeM * _scale);
            }
            if (step == PlacingStep.Snapped && !IsSnapped) Snap(spotCentre);
            if (IsSnapped && _settle && hasSpot)
            {
                FlyTo(spotCentre);
                if (_flyT >= 1f) { _settle = false; _flyT = -1f; }
            }
            else if (IsSnapped) _centre = spotCentre;

            _body.Place(_centre - wall.forward * LiftM, wall);
            SeenRect = Bounds(cam, Corners(wall));
            var show = SnapAidRule.Show(step, Carried, aids);
            Showing = show;
            Vector2[] quad = hasSpot ? Quad(cam, spot) : null;
            List<Vector2> arrow = null;
            if (show.Arrow)
            {
                arrow = new List<Vector2>();
                foreach (var p in SnapAidRule.Arrow(new ScreenPoint(SeenRect.center.x, SeenRect.center.y), seenSpot)) arrow.Add(new Vector2((float)p.X, (float)p.Y));
            }
            double now = Time.unscaledTimeAsDouble;
            bool still = UiMotion.Of(_view.Host, MotionRule.Cue) != MotionForm.Play;
            float chevron = still ? 1f : (float)EdgeGuideRule.ChevronAlpha(EdgeStage.Squeeze, now);
            float glow = still ? 1f : (float)EdgeGuideRule.GlowAlpha(EdgeStage.Squeeze, _view.Edge.Glass, now);
            var edgePt = RestSide == EdgeSide.Left || RestSide == EdgeSide.Right ? new Vector2(0, SeenRect.center.y) : new Vector2(SeenRect.center.x, 0);
            _view.Show(show, quad, arrow, RestSide, SeenRect, edgePt, chevron, glow, 1f);
        }

        private void FlyTo(Vector3 target)
        {
            if (_flyT < 0f) { _flyT = 0f; _from = _centre; }
            bool plays = UiMotion.Plays(_view.Host, MotionRule.Transition);
            _flyT = plays ? Mathf.Min(1f, _flyT + Time.unscaledDeltaTime / FlyS) : 1f;
            float e = 1f - (1f - _flyT) * (1f - _flyT);
            _centre = Vector3.Lerp(_from, target, e);
        }

        private void Snap(Vector3 spotCentre)
        {
            IsSnapped = true;
            Floating = false;
            Let();
            _centre = spotCentre;
            Snaps++;
            var cam = Camera.main;
            var spot = Spot;
            var r = cam != null && spot != null ? Bounds(cam, spot) : SeenRect;
            _view.Celebrate(r, Aids.Celebrate);
            Group?.Arrived(this);
            Snapped?.Invoke(this);
        }

        private void Let()
        {
            if (_finger >= 0 && Fingers.TryGetValue(_finger, out var owner) && owner == this) Fingers.Remove(_finger);
            _finger = -1;
            _mouse = false;
            Carried = false;
        }

        private static bool Taken(int touchId, WorldPiece by) => Fingers.TryGetValue(touchId, out var o) && o != null && o != by;

        private void Carry(Camera cam)
        {
            if (IsSnapped) { if (Carried) Let(); return; }
            Vector2? down = null, at = null;
            bool up = false;
            foreach (var t in EnhancedTouch.Touch.activeTouches)
            {
                var pt = ScreenFrame.Of(cam).ToPt(t.screenPosition);
                if (_finger < 0 && t.phase == UnityEngine.InputSystem.TouchPhase.Began && SeenRect.Contains(pt) && !Taken(t.touchId, this))
                {
                    _finger = t.touchId;
                    Fingers[_finger] = this;
                    down = pt;
                }
                if (t.touchId != _finger) continue;
                if (t.phase == UnityEngine.InputSystem.TouchPhase.Ended || t.phase == UnityEngine.InputSystem.TouchPhase.Canceled) up = true;
                else at = pt;
            }
            if (_finger < 0 && Touchscreen.current == null && Mouse.current != null)
            {
                var m = Mouse.current;
                var pt = ScreenFrame.Of(cam).ToPt(m.position.ReadValue());
                if (m.leftButton.wasPressedThisFrame && SeenRect.Contains(pt)) { _mouse = true; down = pt; }
                if (_mouse) { if (m.leftButton.isPressed) at = pt; else up = true; }
            }
            if (down.HasValue)
            {
                Carried = true;
                Floating = false;
                _grab = _centre - Under(cam, down.Value);
                _flyT = -1f;
            }
            if (Carried && at.HasValue)
            {
                _centre = Under(cam, at.Value) + _grab;
                _home = at.Value;
            }
            if (Carried && up) Let();
        }

        public Vector3[] Corners(Transform wall)
        {
            Vector3 r = wall.right.normalized * (_body.SizeM.x / 2f), u = wall.up.normalized * (_body.SizeM.y / 2f);
            return new[] { _centre - r + u, _centre + r + u, _centre + r - u, _centre - r - u };
        }

        public List<WallPoint> OnWall(IReadOnlyList<Vector3> world)
        {
            var wall = _layer.Session.MarkerSpawnRoot;
            var o = new List<WallPoint>(world.Count);
            foreach (var p in world)
            {
                var d = p - wall.position;
                o.Add(new WallPoint(Vector3.Dot(d, wall.right.normalized), Vector3.Dot(d, wall.up.normalized)));
            }
            return o;
        }

        private Vector3 Under(Camera cam, Vector2 pt)
        {
            var wall = _layer.Session.MarkerSpawnRoot;
            var ray = cam.ScreenPointToRay(ScreenFrame.Of(cam).ToPx(pt));
            var plane = new Plane(wall.forward, wall.position);
            return plane.Raycast(ray, out float d) ? ray.GetPoint(d) : _centre;
        }

        private static ScreenPoint Seen(Camera cam, Vector3 world)
        {
            var s = cam.WorldToScreenPoint(world);
            var pt = ScreenFrame.Of(cam).ToPt(s);
            return new ScreenPoint(pt.x, pt.y, s.z < 0);
        }

        private Vector2 SeenSize(Camera cam, Transform wall) => Bounds(cam, Corners(wall)).size;

        private static Vector2[] Quad(Camera cam, Vector3[] corners)
        {
            var q = new Vector2[4];
            for (int i = 0; i < 4; i++)
            {
                var p = Seen(cam, corners[i]);
                q[i] = new Vector2((float)p.X, (float)p.Y);
            }
            return q;
        }

        private static Rect Bounds(Camera cam, Vector3[] corners)
        {
            var q = Quad(cam, corners);
            float x0 = Mathf.Min(Mathf.Min(q[0].x, q[1].x), Mathf.Min(q[2].x, q[3].x)), x1 = Mathf.Max(Mathf.Max(q[0].x, q[1].x), Mathf.Max(q[2].x, q[3].x));
            float y0 = Mathf.Min(Mathf.Min(q[0].y, q[1].y), Mathf.Min(q[2].y, q[3].y)), y1 = Mathf.Max(Mathf.Max(q[0].y, q[1].y), Mathf.Max(q[2].y, q[3].y));
            return Rect.MinMaxRect(x0, y0, x1, y1);
        }
    }
}
