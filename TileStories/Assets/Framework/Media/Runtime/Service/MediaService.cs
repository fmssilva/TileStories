using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;
using TileStories.WallTime;

namespace TileStories.Media
{
    // The session's one Media service (MD-27, 364), on the session's object (MediaService.Of(session), as CardHost.Of):
    //   - Records: the wall's media records (media/<id>.json), read once: at once from the Editor's files, over frames on a device; the
    //     ONE reader (the card's CardHost delegates here); UseRecords swaps them (a live push).
    //   - App and Kit: app/media.json and media-kit.json; Settings = MediaKitRule.Resolve (framework → app → wall); UseKit (a live push).
    //   - SetOf(subject): "poi:<id>" → PlaceMediaSource (implicit: FilesOf, Card's files in the card's order), "wall" → WallMediaSource.
    //   - The stack: Open pushes a level (MediaDepthRule), Go moves along the open list (CarouselRule), Back pops one, Close pops all and
    //     hands the origin back (the caller runs UiEffects.CloseToOrigin). Events: Opened, Changed, Closed, PlaybackChanged.
    //   - Playback: one at a time (PlaybackRule) over the players registered with Play.
    // Implements IMediaPort for the domains below Media.
    [DisallowMultipleComponent]
    public sealed class MediaService : MonoBehaviour, IMediaPort
    {
        // Card's files of a place in the card's shown order (set by AppMediaHost; null = no implicit set)
        public static Func<POIData, CardSettings, IReadOnlyList<MediaFile>> FilesOf;

        // Back to a fresh domain (StaticState.ResetAll)
        public static void ResetStaticState() => FilesOf = null;

        private WallSession _session;
        private List<MediaRecord> _records;
        private bool _read;
        private AppMediaDocument _app;
        private MediaKitDocument _kit;
        private readonly List<Level> _stack = new List<Level>();
        private readonly List<IMediaPlayer> _players = new List<IMediaPlayer>();
        private readonly List<bool> _was = new List<bool>();

        private readonly struct Level
        {
            public readonly string Kind;
            public readonly MediaSet Set;
            public readonly string Item;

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

        public event Action Opened;
        public event Action Changed;
        public event Action Closed;
        public event Action PlaybackChanged;

        // The session's service, attached and read on first use
        public static MediaService Of(WallSession session)
        {
            if (session == null) return null;
            var service = session.GetComponent<MediaService>();
            if (service == null) service = session.gameObject.AddComponent<MediaService>();
            service._session = session;
            service.Read();
            return service;
        }

        // Read the records and the kit's two files once: at once from the Editor's files, over frames from a device's baked copy
        private void Read()
        {
            if (_read) return;
            _read = true;
            Drain(_session.Documents.ReadItems(WallRegistrations.Media, r => { if (_records == null) _records = r; }), () => _records != null);
            Drain(_session.Documents.Read(MediaRegistrations.AppMedia, a => { if (_app == null) _app = a; }), () => _app != null);
            Drain(_session.Documents.Read(MediaRegistrations.Kit, k => { if (_kit == null) _kit = k; }), () => _kit != null);
        }

        // - the Editor's source answers within its first steps; a device's loads as a coroutine (Play Mode only)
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

        // Swap in the wall's records (a live edit; `records` is the caller's own copy)
        public void UseRecords(List<MediaRecord> records) => _records = records ?? new List<MediaRecord>();

        // Swap in the kit's two files (a live edit; the caller's own copies; null = empty)
        public void UseKit(AppMediaDocument app, MediaKitDocument kit)
        {
            _app = app ?? new AppMediaDocument();
            _kit = kit ?? new MediaKitDocument();
        }

        // A subject's set: "poi:<id>" a place, "wall" the whole wall; anything else an empty set
        public MediaSet SetOf(string subject)
        {
            if (subject == MediaSet.Wall) return WallMediaSource.Set(Kit, Records);
            if (subject != null && subject.StartsWith(MediaSet.PlacePrefix))
            {
                string id = subject.Substring(MediaSet.PlacePrefix.Length);
                var place = _session?.Config?.pois?.FirstOrDefault(p => p != null && p.id == id);
                if (place == null) return new MediaSet(subject, new List<MediaRecord>());
                return PlaceMediaSource.Set(place, Records, FilesOf?.Invoke(place, _session.Config?.card_settings));
            }
            return new MediaSet(subject ?? "", new List<MediaRecord>());
        }

        // Open a level over the stack: the gallery (item "") or an item of `set`; refused past the depth (MediaDepthRule). From a gallery
        // level the item keeps the gallery's list; from anywhere else the list is All (CarouselRule)
        public bool Open(MediaSet set, string item, MediaOrigin origin)
        {
            string kind = string.IsNullOrEmpty(item) ? MediaDepthRule.Gallery : MediaDepthRule.Item;
            if (set == null || !MediaDepthRule.CanPush(Levels, kind)) return false;
            bool fromGallery = _stack.Count > 0 && _stack[_stack.Count - 1].Kind == MediaDepthRule.Gallery;
            if (_stack.Count == 0)
            {
                Origin = origin ?? new MediaOrigin("");
                State.Filter = new GalleryFilter();
            }
            _stack.Add(new Level(kind, set, item ?? ""));
            if (!fromGallery) State.List = CarouselRule.ListFor(set, "", false);
            State.Item = item ?? "";
            Opened?.Invoke();
            return true;
        }

        // The gallery's filter: the open gallery level's list becomes the filtered one (kind, period, order); false when no gallery level is
        // open. The item page opened from here keeps this list (MD-111, 368)
        public bool Filter(GalleryFilter filter, TimeRule time, int nowYear)
        {
            if (_stack.Count == 0 || _stack[_stack.Count - 1].Kind != MediaDepthRule.Gallery) return false;
            State.Filter = filter ?? new GalleryFilter();
            State.List = CarouselRule.ListFor(_stack[_stack.Count - 1].Set, State.Filter, true, time, nowYear);
            Changed?.Invoke();
            return true;
        }

        // Step along the open list (clamped)
        public void Go(int step) => Go(CarouselRule.Next(State.List, State.Item, step));

        // Show this item of the open list
        public void Go(string item)
        {
            if (!IsOpen || string.IsNullOrEmpty(item) || item == State.Item || !State.List.Contains(item)) return;
            State.Item = item;
            Changed?.Invoke();
        }

        // Back one level; the last one closes
        public void Back()
        {
            if (!IsOpen) return;
            if (_stack.Count == 1)
            {
                Close();
                return;
            }
            _stack.RemoveAt(_stack.Count - 1);
            var top = _stack[_stack.Count - 1];
            State.Item = top.Item;
            if (top.Kind != MediaDepthRule.Gallery) State.List = CarouselRule.ListFor(top.Set, "", false);
            Changed?.Invoke();
        }

        // Close every level; returns where it opened from (the caller grows the page back into it)
        public MediaOrigin Close()
        {
            var origin = Origin;
            if (!IsOpen) return origin;
            _stack.Clear();
            State.List = new List<string>();
            State.Item = "";
            State.Filter = new GalleryFilter();
            Origin = null;
            Closed?.Invoke();
            return origin;
        }

        // IMediaPort: open a subject's set at an item ("" = the gallery)
        bool IMediaPort.Open(string subject, string item, string originPath) => Open(SetOf(subject), item, new MediaOrigin(originPath));

        void IMediaPort.Close() => Close();

        // The player that plays now (null: none)
        public IMediaPlayer Playing => _players.FirstOrDefault(p => p.Playing);

        // Keep this player to the one playback
        public void Play(IMediaPlayer player)
        {
            if (player == null || _players.Contains(player)) return;
            _players.Add(player);
            _was.Add(player.Playing);
            player.Changed += Evaluate;
            Evaluate();
        }

        // Let a player go (its page closed)
        public void Release(IMediaPlayer player)
        {
            int i = _players.IndexOf(player);
            if (i < 0) return;
            player.Changed -= Evaluate;
            _players.RemoveAt(i);
            _was.RemoveAt(i);
        }

        private void Evaluate()
        {
            var players = _players.Select((p, i) => new PlaybackRule.Player(_was[i], p.Playing, p.IsVideo)).ToList();
            bool changed = players.Any(p => p.Was != p.Now);
            // - remember the new state BEFORE pausing: the pause raises Changed again, and that nested call must see the settled state
            for (int i = 0; i < players.Count; i++) _was[i] = players[i].Now;
            foreach (int i in PlaybackRule.Pause(players)) _players[i].Pause();
            if (changed) PlaybackChanged?.Invoke();
        }

        private void OnDestroy()
        {
            foreach (var p in _players) p.Changed -= Evaluate;
        }
    }
}
