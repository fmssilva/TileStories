// A Best of tile's motion: video loop or 3D/360 ring.
// Off screen = paused; Still: nothing moves (how: MediaTileMotionRule).
using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Media
{
    public sealed class MediaTileMotion
    {
        public MediaTileView Tile { get; }
        public MediaTileMotionRule.Motion Motion { get; }
        public string Kind { get; }
        public float Seconds { get; private set; } = -1f;
        public bool Rested { get; private set; }
        public bool Paused { get; private set; } = true;
        public TurntableState Turntable { get; private set; }
        public PanoramaViewState Panorama { get; private set; }
        public TsDemoRing Ring { get; }
        public TsDemoArc Arc { get; }
        public IMediaPreviewSlot Slot { get; }
        public VideoTrack Loop { get; }
        public bool Held { get; set; }

        private readonly IMediaPreview _preview;
        private readonly VideoPreviewPool _pool;
        private IMediaVideo _video;
        private readonly string _key, _playing;
        private readonly Func<bool> _revealed;
        private readonly TurntableState _turnStart;
        private readonly PanoramaViewState _panStart;
        private readonly (float From, float To) _span;
        private IVisualElementScheduledItem _tick;
        private float _loopAt;
        private bool _stopped;

        public MediaTileMotion(MediaTileView tile, string key, string poiId, IMediaPreview preview, IMediaVideo video, MediaKitSettings kit,
            string playing, Func<bool> revealed, bool gallery = false, VideoPreviewPool pool = null)
        {
            Tile = tile;
            var record = tile.Record;
            Kind = tile.Kind;
            _key = key;
            _preview = preview;
            _video = video;
            _pool = pool;
            _playing = playing ?? "";
            _revealed = revealed ?? (() => true);
            bool still = !UiMotion.Plays(tile.Root, Kind == MediaRecordKinds.Video ? MotionRule.Video
                : Kind == MediaRecordKinds.Model || Kind == MediaRecordKinds.Panorama ? MotionRule.AutoSpin : MotionRule.AmbientLoop);
            var motion = gallery ? MediaTileMotionRule.InGallery(Kind, still, AnimationOverlay.Painter != null)
                : MediaTileMotionRule.Of(Kind, kit, still, AnimationOverlay.Painter != null);
            Motion = motion == MediaTileMotionRule.Motion.Loop && Kind == MediaRecordKinds.Video && video == null && pool == null ? MediaTileMotionRule.Motion.Still : motion;
            var entry = MediaViewRule.EntryOf(record);
            Turntable = _turnStart = MediaViewRule.IsSet(entry) ? TurntableRule.From(entry) : TurntableState.Start;
            Panorama = _panStart = MediaViewRule.IsSet(entry) ? PanoramaViewRule.From(entry) : PanoramaViewState.Start;
            var range = MediaPreviewRule.Range(record);
            _span = (range.From, range.To);

            bool turned = Kind == MediaRecordKinds.Model || Kind == MediaRecordKinds.Panorama;
            bool hasCover = !string.IsNullOrEmpty(record?.preview?.image) || (record?.picture?.Count ?? 0) > 0;
            if (turned && preview != null && !string.IsNullOrEmpty(record?.file) && (Motion == MediaTileMotionRule.Motion.Ring || Motion == MediaTileMotionRule.Motion.Turn || !hasCover))
            {
                Slot = preview.Request(key, Kind == MediaRecordKinds.Model ? MediaKind.Model : MediaKind.Panorama, record.file);
                preview.Changed += Render;
                tile.Root.RegisterCallback<GeometryChangedEvent>(Resized);
            }
            if (Motion == MediaTileMotionRule.Motion.Ring)
            {
                if (Kind == MediaRecordKinds.Model)
                {
                    Arc = new TsDemoArc();
                    tile.Root.Insert(tile.Root.IndexOf(tile.Live) + 1, Arc);
                }
                Ring = new TsDemoRing();
                tile.Root.Insert(tile.Root.IndexOf(tile.Live) + 1 + (Arc != null ? 1 : 0), Ring);
                ShowRing(0f, 0f);
            }
            if (Motion == MediaTileMotionRule.Motion.Loop && Kind == MediaRecordKinds.Video)
            {
                Loop = new VideoTrack(poiId, record.file, "", false, _span.From, _span.To);
                if (video != null) video.Changed += Render;
            }
            Resized(null);
            Render();
            if (Motion != MediaTileMotionRule.Motion.Still)
            {
                float last = Time.unscaledTime;
                _tick = TsClock.Tick(tile.Root, () => { float now = Time.unscaledTime; Tick(now - last); last = now; }, paint: true);
            }
        }

        public void Stop()
        {
            if (_stopped) return;
            _stopped = true;
            _tick?.Pause();
            _tick = null;
            if (_video != null)
            {
                _video.Changed -= Render;
                if (Loop != null) _video.StopLoop(Loop);
            }
            if (_pool != null) _pool.Release(_key);
            if (Slot != null)
            {
                _preview.Changed -= Render;
                _preview.Release(_key);
                Tile.Root.UnregisterCallback<GeometryChangedEvent>(Resized);
            }
            Ring?.RemoveFromHierarchy();
            Arc?.RemoveFromHierarchy();
            Tile.ShowLive(null);
            Tile.ShowTag("");
        }

        public void At(float seconds)
        {
            Seconds = Mathf.Max(0f, seconds);
            var size = Tile.Root.contentRect.size;
            float progress = MediaTileMotionRule.Progress(Kind, size, Seconds);
            if (Kind == MediaRecordKinds.Model) Turntable = MediaTileMotionRule.Turn(_turnStart, progress);
            else Panorama = MediaTileMotionRule.Pan(_panStart, progress, Mathf.Min(size.x, size.y));
            var ring = MediaTileMotionRule.RingAt(Kind, size, Seconds);
            Rested = ring.Done;
            ShowRing(ring.Opacity, ring.Opacity);
            Ring?.Put(ring.Position, ring.Opacity);
            Render();
        }

        public void Tick(float deltaSeconds)
        {
            if (_stopped || Held) return;
            var (seen, whole) = InView();
            if (Motion == MediaTileMotionRule.Motion.Loop)
            {
                Paused = !seen;
                if (Loop != null) LoopSeen(seen);
                else if (seen) PaintAnimation(deltaSeconds);
                Render();
                return;
            }
            if (Motion == MediaTileMotionRule.Motion.Turn)
            {
                Paused = !seen || !IsReady;
                if (Paused) return;
                Seconds = Mathf.Max(0f, Seconds) + deltaSeconds;
                if (Kind == MediaRecordKinds.Model) Turntable = MediaTileMotionRule.Turning(_turnStart, Seconds);
                else Panorama = MediaTileMotionRule.Panning(_panStart, Seconds, Mathf.Min(Tile.Root.contentRect.width, Tile.Root.contentRect.height));
                Render();
                return;
            }
            if (Rested || !IsReady) { Paused = true; return; }
            if (Seconds < 0f && !whole) { Paused = true; return; }
            Paused = !seen;
            if (Paused) return;
            At(Mathf.Max(0f, Seconds) + deltaSeconds);
        }

        public bool IsReady => Slot != null && !Slot.IsLoading && !Slot.Failed;

        public bool Playing => Motion == MediaTileMotionRule.Motion.Loop && !Paused &&
            (Loop != null ? _video != null && _video.IsCurrent(Loop) && _video.PlayingLoop && _video.HasFrame : AnimationOverlay.Painter != null);

        private void Render()
        {
            if (_stopped) return;
            if (Slot != null)
            {
                if (IsReady && Slot.Texture != null)
                {
                    Slot.RenderNow(Turntable, Panorama);
                    Tile.ShowLive(Slot.Texture);
                }
                else Tile.ShowLive(null);
            }
            else if (Loop != null) Tile.ShowLive(Playing ? _video.Texture : null);
            Tile.ShowTag(Playing ? _playing : "");
        }

        private void LoopSeen(bool seen)
        {
            if (seen && _video == null && _pool != null)
            {
                _video = _pool.Lease(_key);
                if (_video != null) _video.Changed += Render;
            }
            if (_video == null) return;
            if (seen)
            {
                _video.PlayLoop(Loop);
                _pool?.Tick(_key);
                return;
            }
            _video.StopLoop(Loop);
            if (_pool == null) return;
            _video.Changed -= Render;
            _video = null;
            _pool.Release(_key);
        }

        private void PaintAnimation(float deltaSeconds)
        {
            float length = Mathf.Max(0.01f, _span.To - _span.From);
            _loopAt = (_loopAt + deltaSeconds) % length;
            Tile.Live.style.display = DisplayStyle.Flex;
            AnimationOverlay.Painter?.Invoke(Tile.Record, Tile.Live, _span.From + _loopAt);
        }

        private void Resized(GeometryChangedEvent _)
        {
            var size = Tile.Root.contentRect.size;
            if (Slot != null && size.x >= 1f && size.y >= 1f) Slot.Resize(Mathf.RoundToInt(size.x), Mathf.RoundToInt(size.y));
            if (Seconds >= 0f && Motion == MediaTileMotionRule.Motion.Ring) At(Seconds);
            else
            {
                var (from, _) = MediaTileMotionRule.PathOf(Kind);
                Ring?.Put(Vector2.Scale(from, size), 0f);
                Render();
            }
        }

        private void ShowRing(float ring, float arc)
        {
            Arc?.Show(arc);
        }

        private (bool Seen, bool Whole) InView()
        {
            if (Tile.Root.panel == null || !_revealed() || Tile.Root.resolvedStyle.visibility != Visibility.Visible) return (false, false);
            var scroll = Tile.Root.GetFirstAncestorOfType<ScrollView>();
            if (scroll == null) return (true, true);
            var view = scroll.contentViewport.worldBound;
            var tile = Tile.Root.worldBound;
            if (view.width <= 0f || view.height <= 0f) return (false, false);
            return (tile.Overlaps(view), view.Contains(tile.min) && view.Contains(tile.max - Vector2.one));
        }
    }
}
