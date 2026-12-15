using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Media
{
    // A Best of tile's motion (MD-156, m10_b_motion; how: MediaTileMotionRule). Loop: a video plays muted in its span through the card's
    // ONE video owner (ICardVideo.PlayLoop), an animation through its painter, the «Playing» tag while it moves. Ring: the tile shows its
    // 3D or 360 through the card's preview owner (its own slot) and, the first time the tile is wholly in view, a TsDemoRing drags across
    // it for 3 s (a dashed arc over a 3D while it runs); the subject follows, then the ring fades and the tile rests where it stopped.
    // Off screen (no part of the tile in its scroll's view, or the sheet hides the blocks) = paused. Still: nothing moves; a 3D or 360
    // with no cover picture shows its entry view rendered once. In the gallery (`gallery`, MediaTileMotionRule.InGallery): a video
    // loops through a muted preview owner it leases from the gallery's pool while any of it is in view (VideoPreviewPool, MD-698; none
    // free = its cover), a 3D or 360 turns slowly while any of it is in view (Turn; paused off screen), Reduce Motion = Still.
    public sealed class MediaTileMotion
    {
        public const string ArcClass = "md-tile__arc";
        private const long TickMs = 33;
        private static readonly CustomStyleProperty<Color> ArcColour = new("--ts-on-scrim");

        public MediaTileView Tile { get; }
        public MediaTileMotionRule.Motion Motion { get; }
        public string Kind { get; }
        // The ring's clock (s; -1: not started yet) and whether it has rested
        public float Seconds { get; private set; } = -1f;
        public bool Rested { get; private set; }
        // Moving now (a loop's frames, the ring's drag): the clock ran on the last tick
        public bool Paused { get; private set; } = true;
        public TurntableState Turntable { get; private set; }
        public PanoramaViewState Panorama { get; private set; }
        public TsDemoRing Ring { get; }
        public VisualElement Arc { get; }
        public ICardPreviewSlot Slot { get; }
        public VideoTrack Loop { get; }
        // A test holds the clock (prints at 0 / 1.5 / 3 s): ticks change nothing
        public bool Held { get; set; }

        private readonly ICardPreview _preview;
        private readonly VideoPreviewPool _pool;
        private ICardVideo _video;
        private readonly string _key, _playing;
        private readonly Func<bool> _revealed;
        private readonly TurntableState _turnStart;
        private readonly PanoramaViewState _panStart;
        private readonly (float From, float To) _span;
        private IVisualElementScheduledItem _tick;
        private float _loopAt;
        private Color _arcColour = Color.white;
        private bool _stopped;

        // `key`: the preview slot's (unique per tile); `playing`: the tag's words; `revealed`: the sheet shows the blocks now
        public MediaTileMotion(MediaTileView tile, string key, string poiId, ICardPreview preview, ICardVideo video, MediaKitSettings kit,
            bool reduceMotion, string playing, Func<bool> revealed, bool gallery = false, VideoPreviewPool pool = null)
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
            var motion = gallery ? MediaTileMotionRule.InGallery(Kind, reduceMotion, AnimationOverlay.Painter != null)
                : MediaTileMotionRule.Of(Kind, kit, reduceMotion, AnimationOverlay.Painter != null);
            // - one loop holds the card's one video player (or a pooled preview owner): a video tile given neither stays still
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
                    Arc = new VisualElement { name = "arc", pickingMode = PickingMode.Ignore };
                    Arc.AddToClassList(ArcClass);
                    Arc.generateVisualContent += PaintArc;
                    Arc.RegisterCallback<CustomStyleResolvedEvent>(_ => { if (Arc.customStyle.TryGetValue(ArcColour, out var c)) _arcColour = c; });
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
            if (Motion != MediaTileMotionRule.Motion.Still) _tick = tile.Root.schedule.Execute(t => Tick(t.deltaTime / 1000f)).Every(TickMs);
        }

        // The tile leaves (its block unbinds, the card closes): the slot and the loop go back, the ring and the arc are removed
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

        // Show the ring demo at `seconds` (a test's held clock; the tick's own way there)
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

        // One tick of `deltaSeconds`: paused while no part of the tile is in view; the ring starts once the tile is wholly in view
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

        // Moving frames in the tile now: the loop's video holds the player, or the animation paints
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

        // The video loop in view or not: a pooled owner is leased while seen (and ticked) and given back when not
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
            if (Arc == null) return;
            Arc.style.opacity = arc;
            Arc.style.display = arc > 0f ? DisplayStyle.Flex : DisplayStyle.None;
        }

        // The tile against its scroll's view: any of it seen, all of it seen (no scroll: both); the sheet hiding the blocks: neither (also out of sight under a page over them: the one video player goes to the page's tile)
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

        // The dashed arc over the model while the ring turns it: a third of a circle round the tile's middle, its dashes in --ts-on-scrim
        private void PaintArc(MeshGenerationContext mgc)
        {
            var r = Arc.contentRect;
            if (r.width < 1f || r.height < 1f) return;
            var p = mgc.painter2D;
            p.strokeColor = _arcColour;
            p.lineWidth = 3f;
            p.lineCap = LineCap.Round;
            var centre = new Vector2(r.width * 0.5f, r.height * 0.62f);
            float radius = r.height * 0.5f;
            const float from = 205f, to = 335f, dash = 7f, gap = 6f;
            float step = (dash + gap) / radius * Mathf.Rad2Deg, length = dash / radius * Mathf.Rad2Deg;
            for (float a = from; a < to; a += step)
            {
                p.BeginPath();
                p.Arc(centre, radius, Angle.Degrees(a), Angle.Degrees(Mathf.Min(a + length, to)));
                p.Stroke();
            }
        }
    }
}
