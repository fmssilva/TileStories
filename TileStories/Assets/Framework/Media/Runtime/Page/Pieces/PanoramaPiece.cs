using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Media
{
    // A 360 item on the page (md-06): the view in a window, never black.
    // Drag, pinch, double tap = the entry view; Turn with the phone; its points, path points and the mini-plan cone.
    public sealed class PanoramaPiece
    {
        public const string Block = "md-pano";
        // the stage's aspect: a theme row (U-CL A5)
        public const string AspectToken = "--ts-media-pano-aspect";
        private const float EaseShare = 0.25f;
        // A sensor reading that moved the view by less than this is noise: no new frame (PanoramaBlockView's own)
        private const float SensorNoiseDegrees = 0.05f;
        private const long SensorMs = 33;

        public MediaRecord Record { get; }
        public VisualElement Root { get; }
        public VisualElement Surface { get; }
        public VisualElement Points { get; }
        public TsPanel PlanTile { get; }
        public MiniPlanView Plan { get; }
        public PreviewSurface Gestures { get; }
        public List<TsPointMarker> Markers { get; } = new();
        public PanoramaViewState State { get; private set; }
        public PanoramaViewState Entry { get; }
        public ICardPreviewSlot Slot { get; }
        public string Key { get; }
        public bool GyroOn { get; private set; }
        public bool IsFollowingSensor { get; private set; }
        public bool ShowsPanorama { get; private set; }

        // A point tapped (its address, p:<id>); a path point tapped (the view it goes to, its record id)
        public event Action<string> PointTapped;
        public event Action<string> PathTapped;

        private readonly ICardPreview _preview;
        private readonly List<(string Address, MediaPoint Point)> _points = new();
        private PanoramaGyroFollower _follower;
        private IVisualElementScheduledItem _ease, _sensor;
        private PanoramaViewState _target;
        private float _aspect = KitTheme.Number(AspectToken);
        private float _width, _tallest;
        private bool _cover, _attitudeBegun;

        // `set`: the open set (a point to another view of the record's group takes the path form); `find`: a record by id
        public PanoramaPiece(ICardPreview preview, MediaRecord record, MediaSet set, Func<string, MediaRecord> find, WordAt at)
        {
            _preview = preview;
            Record = record;
            Key = CardPreviewService.ItemPrefix + (record?.id ?? "");
            var entry = MediaViewRule.EntryOf(record);
            Entry = entry != null ? PanoramaViewRule.From(entry) : PanoramaViewState.Start;
            State = _target = Entry;

            Root = new VisualElement { name = "pano" };
            Root.AddToClassList(Block);
            Surface = new VisualElement { name = "pano-surface", pickingMode = PickingMode.Ignore };
            Surface.AddToClassList(Block + "__surface");
            Root.Add(Surface);
            Points = new VisualElement { name = "pano-points", pickingMode = PickingMode.Ignore };
            Points.AddToClassList(Block + "__points");
            Root.Add(Points);
            PlanTile = new TsPanel("glass") { name = "plan-tile", pickingMode = PickingMode.Ignore };
            PlanTile.AddToClassList(Block + "__plan");
            Plan = new MiniPlanView();
            PlanTile.Add(Plan);
            // - a picture, not a key: a drag starts on it too
            PlanTile.Query<VisualElement>().ForEach(e => e.pickingMode = PickingMode.Ignore);
            Root.Add(PlanTile);

            var all = MediaPointRule.All(record);
            for (int i = 0; i < all.Count; i++)
            {
                var (point, home) = all[i];
                if (home != MediaPointRule.Home.Panorama || MediaPointRule.Where(point, home) != MediaPointRule.Place.Direction) continue;
                string address = MediaPointRule.PrefixOf(home) + ":" + point.id;
                bool path = PanoramaGroupRule.IsPath(point, set, record);
                string to = path ? ShowTarget.Parse(point.opens.Trim())[0].Id : "";
                var marker = new TsPointMarker(i + 1, !path && !string.IsNullOrEmpty(point.opens),
                    () => { if (to != "") PathTapped?.Invoke(to); else PointTapped?.Invoke(address); }) { name = "point-" + (i + 1) };
                string view = path ? at.Of(find?.Invoke(to)?.panorama?.name) : "";
                if (path) marker.Path = string.IsNullOrEmpty(view) ? to : view;
                marker.AddToClassList(Block + "__marker");
                marker.RegisterCallback<PointerDownEvent>(e => e.StopPropagation());
                Markers.Add(marker);
                _points.Add((address, point));
                Points.Add(marker);
            }

            Gestures = new PreviewSurface(Root) { Ready = () => IsReady };
            Gestures.Dragged += d =>
            {
                if (IsFollowingSensor) return;
                Stopped();
                State = _target = PanoramaViewRule.Drag(State, d, PanoramaViewRule.DegreesPerUnit(State.Fov, Mathf.Min(_width, Root.contentRect.height)));
                Render();
            };
            Gestures.Pinched += f => { Stopped(); State = _target = PanoramaViewRule.Pinch(State, f); Render(); };
            Gestures.DoubleTapped += () => EaseTo(Entry);
            Gestures.Resized += (w, h) => Resize(w, h);
            Root.RegisterCallback<CustomStyleResolvedEvent>(Restyled);

            if (_preview != null && record != null && !string.IsNullOrEmpty(record.file))
            {
                Slot = _preview.Request(Key, MediaKind.Panorama, record.file);
                _preview.Changed += Refresh;
            }
            Refresh();
        }

        public bool IsReady => Slot != null && !Slot.IsLoading && !Slot.Failed;

        public float Aspect => _aspect;

        public void Fit(float width, float tallest) { _cover = false; _width = width; _tallest = tallest; Size(); }

        public void Cover(float width, float height) { _cover = true; _width = width; _tallest = height; Size(); }

        // The chosen point ("" none): its marker ringed
        public void Choose(string address)
        {
            for (int i = 0; i < _points.Count; i++) Markers[i].Chosen = _points[i].Address == address;
        }

        // Turn with the phone (MD-345): the phone's turning moves the view, anchored where the view is now; off: the drag again
        public void UseGyro(bool on)
        {
            if (on == GyroOn) return;
            GyroOn = on;
            if (on)
            {
                _follower = new PanoramaGyroFollower(State.Yaw);
                DeviceAttitude.Begin();
                _attitudeBegun = true;
                _sensor = Root.schedule.Execute(() => PollAttitude()).Every(SensorMs);
                return;
            }
            _sensor?.Pause();
            IsFollowingSensor = false;
            EndAttitude();
        }

        // Read the phone's attitude and turn the view to it; true when the view moved (the timer calls it; a test may too)
        public bool PollAttitude()
        {
            var attitude = Quaternion.identity;
            bool have = GyroOn && DeviceAttitude.TryRead(out attitude);
            if (have != IsFollowingSensor)
            {
                IsFollowingSensor = have;
                if (!have) _follower?.Reset();
            }
            if (!have) return false;
            var next = _follower.Follow(State, attitude);
            bool moved = Mathf.Abs(Mathf.DeltaAngle(next.Yaw, State.Yaw)) > SensorNoiseDegrees || Mathf.Abs(next.Pitch - State.Pitch) > SensorNoiseDegrees;
            if (!moved) return false;
            Stopped();
            State = _target = next;
            Render();
            return true;
        }

        // The page leaves: the sensor off, the slot goes back
        public void Leave()
        {
            _ease?.Pause();
            _sensor?.Pause();
            EndAttitude();
            if (_preview == null) return;
            _preview.Changed -= Refresh;
            _preview.Release(Key);
        }

        private void EndAttitude()
        {
            if (!_attitudeBegun) return;
            DeviceAttitude.End();
            _attitudeBegun = false;
        }

        private void EaseTo(PanoramaViewState target)
        {
            _target = target;
            _ease?.Pause();
            if (ThemeController.Motion == MotionLevel.Reduced) { State = target; Render(); return; }
            _ease = Root.schedule.Execute(Step).Every(16);
        }

        private void Step()
        {
            float yaw = Mathf.LerpAngle(State.Yaw, _target.Yaw, EaseShare), pitch = Mathf.Lerp(State.Pitch, _target.Pitch, EaseShare);
            float fov = Mathf.Lerp(State.Fov, _target.Fov, EaseShare);
            bool there = Mathf.Abs(Mathf.DeltaAngle(yaw, _target.Yaw)) < 0.1f && Mathf.Abs(pitch - _target.Pitch) < 0.1f && Mathf.Abs(fov - _target.Fov) < 0.05f;
            State = there ? _target : new PanoramaViewState(Mathf.Repeat(yaw, 360f), pitch, fov);
            if (there) _ease?.Pause();
            Render();
        }

        private void Stopped() => _ease?.Pause();

        private void Refresh()
        {
            ShowsPanorama = IsReady && Slot.Texture != null;
            Surface.style.backgroundImage = ShowsPanorama ? new StyleBackground(Background.FromRenderTexture(Slot.Texture)) : StyleKeyword.Null;
            if (ShowsPanorama) Render();
            else PlaceAll();
        }

        private void Render()
        {
            if (IsReady)
            {
                Slot.RenderNow(default, State);
                Surface.MarkDirtyRepaint();
            }
            PlaceAll();
        }

        // The points on the window and the cone on the plan, for the view now
        private void PlaceAll()
        {
            Plan.Show(Record?.panorama?.north ?? 0f, State.Yaw, State.Fov);
            var size = Root.contentRect.size;
            if (!(size.x > 0f) || !(size.y > 0f)) return;
            for (int i = 0; i < _points.Count; i++)
            {
                var at = PanoramaViewRule.ScreenOf(State, size.x / size.y, _points[i].Point.yaw, _points[i].Point.pitch);
                bool shown = at != null && at.Value.x >= 0f && at.Value.x <= 1f && at.Value.y >= 0f && at.Value.y <= 1f;
                Markers[i].style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
                if (!shown) continue;
                Markers[i].style.left = at.Value.x * size.x;
                Markers[i].style.top = at.Value.y * size.y;
            }
        }

        private void Resize(float width, float height)
        {
            int w = Mathf.RoundToInt(width), h = Mathf.RoundToInt(height);
            if (Slot != null && w > 0 && h > 0) Slot.Resize(w, h);
            Refresh();
        }

        private void Size()
        {
            if (!(_width > 0f)) return;
            float height = _cover ? _tallest : _width / _aspect;
            if (!_cover && _tallest > 0f && height > _tallest) height = _tallest;
            Root.style.width = _width;
            Root.style.height = height;
        }

        private void Restyled(CustomStyleResolvedEvent _)
        {
            if (KitTheme.Number(AspectToken) is var a && a > 0f) _aspect = a;
            Size();
            Render();
        }
    }
}
