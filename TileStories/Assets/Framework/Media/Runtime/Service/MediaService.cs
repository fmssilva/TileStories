using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;
using TileStories.WallTime;

namespace TileStories.Media
{
    // The session's one Media service (MD-27, 364), on the session's object.
    // MediaService.Of(session), as CardHost.Of: the wall's media records read once (the ONE reader; UseRecords swaps them), the kit,
    // the sets, the page stack (its lines for the path: Line, LineAt, From = the tile the top level grew from) and the one playback.
    [DisallowMultipleComponent]
    public sealed class MediaService : MonoBehaviour, IMediaPort
    {
        public static Func<POIData, CardSettings, IReadOnlyList<MediaFile>> FilesOf;

        public static Func<ShowTargetRegistry> Targets;

        public static void ResetStaticState()
        {
            FilesOf = null;
            Targets = null;
        }

        private WallSession _session;
        private List<MediaRecord> _records;
        private bool _read;
        private AppMediaDocument _app;
        private MediaKitDocument _kit;
        private readonly List<Level> _stack = new List<Level>();

        private sealed class Level
        {
            public string Kind;
            public MediaSet Set;
            public string Item;
            public IReadOnlyList<string> List = new List<string>();
            public MediaItemState Page = new MediaItemState();
            public MediaMissing Missing;
            public VisualElement Element;

            public Level(string kind, MediaSet set, string item)
            {
                Kind = kind;
                Set = set;
                Item = item;
            }
        }

        public IReadOnlyList<MediaRecord> Records => _records ?? (IReadOnlyList<MediaRecord>)Array.Empty<MediaRecord>();
        public AppMediaDocument App => _app ?? new AppMediaDocument();
        public MediaKitDocument Kit => _kit ?? new MediaKitDocument();
        public MediaKitSettings Settings => MediaKitRule.Resolve(App, Kit);

        public MediaState State { get; } = new MediaState();
        public MediaOrigin Origin { get; private set; }
        public MediaSet Set => _stack.Count > 0 ? _stack[_stack.Count - 1].Set : null;
        public IReadOnlyList<string> Levels => _stack.Select(l => l.Kind).ToList();
        public bool IsOpen => _stack.Count > 0;

        public string Address => _stack.Count > 0 ? AddressOf(_stack[_stack.Count - 1]) : "";
        public MediaLineState Line => _stack.Count > 0 ? LineOf(_stack.Count - 1) : null;
        public VisualElement From => _stack.Count > 0 ? _stack[_stack.Count - 1].Element : null;

        public MediaLineState LineAt(string address)
        {
            int at = _stack.FindLastIndex(l => AddressOf(l) == address);
            return at >= 0 ? LineOf(at) : null;
        }

        public event Action Opened;
        public event Action Changed;
        public event Action Closed;
        public event Action PlaybackChanged
        {
            add => Playback.Changed += value;
            remove => Playback.Changed -= value;
        }
        public event Action<string, string, bool> Followed;

        public static MediaService Of(WallSession session)
        {
            if (session == null) return null;
            var service = session.GetComponent<MediaService>();
            if (service == null) service = session.gameObject.AddComponent<MediaService>();
            service._session = session;
            service.Read();
            return service;
        }

        private void Read()
        {
            if (_read) return;
            _read = true;
            Drain(_session.Documents.ReadItems(WallRegistrations.Media, r => { if (_records == null) _records = r; }), () => _records != null);
            Drain(_session.Documents.Read(MediaRegistrations.AppMedia, a => { if (_app == null) _app = a; }), () => _app != null);
            Drain(_session.Documents.Read(MediaRegistrations.Kit, k => { if (_kit == null) _kit = k; }), () => _kit != null);
        }

        private void Drain(IEnumerator read, Func<bool> done)
        {
            for (int i = 0; i < 64 && !done() && read.MoveNext(); i++)
                if (read.Current != null && Application.isPlaying) { StartCoroutine(Rest(read)); return; }
        }

        private static IEnumerator Rest(IEnumerator read)
        {
            yield return read.Current;
            while (read.MoveNext()) yield return read.Current;
        }

        public void UseRecords(List<MediaRecord> records) => _records = records ?? new List<MediaRecord>();

        public void UseKit(AppMediaDocument app, MediaKitDocument kit)
        {
            _app = app ?? new AppMediaDocument();
            _kit = kit ?? new MediaKitDocument();
        }

        public MediaSet SetOf(string subject)
        {
            if (subject == MediaSet.Wall) return WallMediaSource.Set(Kit, Records);
            if (subject != null && subject.StartsWith(MediaSet.PlacePrefix))
            {
                var place = PlaceOf(subject);
                if (place == null) return new MediaSet(subject, new List<MediaRecord>());
                return PlaceMediaSource.Set(place, Records, FilesOf?.Invoke(place, _session.Config?.card_settings));
            }
            return new MediaSet(subject ?? "", new List<MediaRecord>());
        }

        public POIData PlaceOf(string subject)
        {
            if (subject == null || !subject.StartsWith(MediaSet.PlacePrefix)) return null;
            string id = subject.Substring(MediaSet.PlacePrefix.Length);
            return _session?.Config?.pois?.FirstOrDefault(p => p != null && p.id == id);
        }

        public bool Open(MediaSet set, string item, MediaOrigin origin, bool full = false)
        {
            string kind = string.IsNullOrEmpty(item) ? MediaDepthRule.Gallery : MediaDepthRule.Item;
            if (set == null || !MediaDepthRule.CanPush(Levels, kind)) return false;
            bool fromGallery = _stack.Count > 0 && _stack[_stack.Count - 1].Kind == MediaDepthRule.Gallery;
            if (kind == MediaDepthRule.Gallery && Settings.gallery.single_opens == MediaKitDefaults.On)
            {
                var only = CarouselRule.ListFor(set, "", false);
                if (only.Count == 1)
                {
                    kind = MediaDepthRule.Item;
                    item = only[0];
                }
            }
            bool first = _stack.Count == 0;
            if (first)
            {
                Origin = origin ?? new MediaOrigin("");
                State.Filter = new GalleryFilter();
            }
            var level = new Level(kind, set, item ?? "") { Element = origin?.Element };
            var way = origin?.Way ?? MediaOrigin.Kind.None;
            if (fromGallery && kind == MediaDepthRule.Item && way != MediaOrigin.Kind.None && MediaEntryRule.Of(way, item).List == MediaEntryRule.List.All && !State.List.Contains(item ?? "")
                && !GalleryFilterRule.IsAll(State.Filter))
            {
                DevLog.Detail(LogDomain.Card, "[Media] " + way + " to " + item + ": hidden by the gallery's filter, the filter goes to All first (MD-326)");
                Filter(new GalleryFilter { Order = State.Filter.Order }, null, DateTime.Now.Year);
            }
            bool keepFiltered = way == MediaOrigin.Kind.None ? fromGallery : MediaEntryRule.Of(way, item).List == MediaEntryRule.List.Filtered && fromGallery;
            if (!keepFiltered) State.List = CarouselRule.ListFor(set, "", false);
            level.List = State.List;
            if (full && kind == MediaDepthRule.Item) level.Page.FullShownAt = Time.realtimeSinceStartup;
            _stack.Add(level);
            Show(level);
            Opened?.Invoke();
            return true;
        }

        public bool Filter(GalleryFilter filter, TimeRule time, int nowYear)
        {
            if (_stack.Count == 0 || _stack[_stack.Count - 1].Kind != MediaDepthRule.Gallery) return false;
            State.Filter = filter ?? new GalleryFilter();
            State.List = CarouselRule.ListFor(_stack[_stack.Count - 1].Set, State.Filter, true, time, nowYear);
            _stack[_stack.Count - 1].List = State.List;
            Changed?.Invoke();
            return true;
        }

        public void Go(int step) => Go(CarouselRule.Next(State.List, State.Item, step));

        public void Go(string item)
        {
            if (!IsOpen || string.IsNullOrEmpty(item) || item == State.Item || !State.List.Contains(item)) return;
            State.Item = item;
            var top = _stack[_stack.Count - 1];
            if (top.Kind == MediaDepthRule.Item)
            {
                top.Item = item;
                top.Page = new MediaItemState();
                top.Missing = null;
                State.Page = top.Page;
                State.Missing = null;
            }
            Changed?.Invoke();
        }

        public void Back()
        {
            if (!IsOpen) return;
            if (_stack.Count == 1)
            {
                Close();
                return;
            }
            _stack.RemoveAt(_stack.Count - 1);
            Show(_stack[_stack.Count - 1]);
            Changed?.Invoke();
        }

        public MediaOrigin Follow(string path, string here)
        {
            if (!IsOpen) return null;
            string to = ShowTarget.Absolute(path, here);
            var segments = ShowTarget.Parse(to);
            if (segments == null || segments.Count == 0) return null;
            string subject = segments[0].Prefix == ShowTarget.Place ? MediaSet.PlacePrefix + segments[0].Id
                : segments[0].Prefix == ShowTarget.Wall ? MediaSet.Wall : null;
            bool media = subject != null && segments.Count >= 2 && segments[1].Prefix == ShowTarget.Media;
            if (!media)
            {
                AppMetrics.Log("link", "open", (here ?? "") + " -> " + to);
                Followed?.Invoke(here ?? "", to, false);
                return Close();
            }
            string item = segments[1].Id;
            string point = segments.Count >= 3 && (segments[2].Prefix == ShowTarget.Detail || segments[2].Prefix == ShowTarget.Point)
                ? segments[2].Prefix + ":" + segments[2].Id : "";
            var set = SetOf(subject);
            var nearest = Targets?.Invoke()?.Nearest(to, here);
            bool there = nearest != null ? nearest.Found.Count >= 2 : set.Items.Any(r => CarouselRule.KeyOf(r) == item);
            if (nearest != null && !nearest.Whole) point = "";
            var level = new Level(MediaDepthRule.Item, set, there ? item : "");
            level.List = CarouselRule.ListFor(set, "", false);
            if (!there) level.Missing = new MediaMissing(to, nearest ?? new ShowNearest(null, segments[1].ToString(), ""), here);
            if (point != "" && level.Missing == null) level.Page.Point = point;
            _stack[_stack.Count - 1] = level;
            Show(level);
            bool missing = level.Missing != null;
            AppMetrics.Log("link", missing ? "missing" : "open",
                (here ?? "") + " -> " + to + (missing ? "; " + (level.Missing.Nearest.Deepest?.Path ?? "") : ""));
            Followed?.Invoke(here ?? "", to, missing);
            Changed?.Invoke();
            return null;
        }

        public bool Return(MediaLineState line)
        {
            if (line == null || string.IsNullOrEmpty(line.Address)) return false;
            bool wasOpen = IsOpen;
            int at = _stack.FindLastIndex(l => AddressOf(l) == line.Address);
            Level level;
            if (at >= 0)
            {
                _stack.RemoveRange(at + 1, _stack.Count - at - 1);
                level = _stack[at];
            }
            else
            {
                _stack.Clear();
                Origin = new MediaOrigin(line.Origin, way: line.Way);
                level = Rebuilt(line);
            }
            if (line.Page != null) level.Page = Again(line.Page);
            if (line.Filter != null) State.Filter = line.Filter;
            Show(level);
            if (wasOpen) Changed?.Invoke();
            else Opened?.Invoke();
            return true;
        }

        private Level Rebuilt(MediaLineState line)
        {
            if (line.Under != null) Rebuilt(line.Under);
            var set = SetOf(line.Subject);
            var level = new Level(line.Kind == "" ? MediaDepthRule.Item : line.Kind, set, line.Item ?? "");
            level.List = line.List != null ? new List<string>(line.List) : CarouselRule.ListFor(set, "", false);
            if (level.Item != "" && !set.Items.Any(r => CarouselRule.KeyOf(r) == level.Item))
            {
                level.Missing = new MediaMissing(line.Address, new ShowNearest(null, line.Item, ""), "");
                level.Item = "";
            }
            if (line.Page != null) level.Page = Again(line.Page);
            _stack.Add(level);
            return level;
        }

        private static MediaItemState Again(MediaItemState page)
        {
            var copy = page.Copy();
            if (copy.FullShownAt >= 0f) copy.FullShownAt = Time.realtimeSinceStartup;
            return copy;
        }

        private string AddressOf(Level level) =>
            MediaAddressRule.Of(level.Kind, level.Set?.Subject, level.Missing != null ? ItemOf(level.Missing.Target) : level.Item, Origin?.Path);

        private static string ItemOf(string target)
        {
            var segments = ShowTarget.Parse(MediaAddressRule.PageOf(target));
            return segments != null && segments.Count >= 2 ? segments[1].Id : "";
        }

        private MediaLineState LineOf(int at)
        {
            var level = _stack[at];
            return new MediaLineState
            {
                Address = AddressOf(level), Kind = level.Kind, Subject = level.Set?.Subject ?? "",
                Item = level.Missing != null ? ItemOf(level.Missing.Target) : level.Item, Origin = Origin?.Path ?? "", Page = level.Page?.Copy(), Filter = State.Filter,
                List = new List<string>(level.List), Way = Origin?.Way ?? MediaOrigin.Kind.None, Under = at > 0 ? LineOf(at - 1) : null,
            };
        }

        private void Show(Level level)
        {
            State.Item = level.Item;
            State.List = level.List;
            State.Page = level.Page;
            State.Missing = level.Missing;
        }

        public MediaOrigin Close()
        {
            var origin = Origin;
            if (!IsOpen) return origin;
            _stack.Clear();
            State.List = new List<string>();
            State.Item = "";
            State.Filter = new GalleryFilter();
            State.Page = null;
            State.Missing = null;
            Origin = null;
            Closed?.Invoke();
            return origin;
        }

        bool IMediaPort.Open(string subject, string item, string originPath) => Open(SetOf(subject), item, new MediaOrigin(originPath));

        void IMediaPort.Close() => Close();

        public MediaPlayback Playback { get; } = new MediaPlayback();

        public IMediaPlayer Playing => Playback.Playing;

        public void Play(IMediaPlayer player) => Playback.Play(player);

        public void Release(IMediaPlayer player) => Playback.Release(player);

        public sealed class Held
        {
            public MediaRecord Record;
            public MediaLineState Line;
            public Texture2D Cover;
            public int Index = -1;
            public int Count;
        }

        public Held Holding { get; private set; }

        public void Hold(Held held) => Holding = held;

        public bool ReturnToHeld() => Holding != null && Return(Holding.Line);

        private void OnDestroy() => Playback.Dispose();
    }
}
