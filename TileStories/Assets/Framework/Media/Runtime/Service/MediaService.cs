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
    //     A gallery that opens with one record opens that item at once when the kit says so (gallery.single_opens, MD-131, 525).
    //   - Each level keeps its page's own state (State.Page: MediaItemState, MD-528).
    //   - The app's path (U-AP1, NB-73): Address = the top level's page (MediaAddressRule), Line = its state for the path; Return(line)
    //     shows that page again -- the level popped back to, or the stack rebuilt at it when it left (≤ 4 levels, the path holds 20,
    //     MD-517) -- as it was and paused (never plays, MD-506), raising Opened or Changed, never Followed. Close empties nothing of the
    //     path (MD-523 by NB-78): AppShell's MediaPathLink reports the pages and hands the returns back.
    //   - Links (Follow, MD-523): a link replaces the top level (the stack never grows by a link); a place link (poi: alone, or into a
    //     card's block) closes the stack (the card takes over, MD-101); a target that is not there yet opens the item level in
    //     State.Missing (MD-488). Each link is a study event (link open | missing, MD-428) and raises Followed: the visitor's path
    //     history is the app's (AppShell's router, with RouterRule.History), never kept here.
    //   - Playback: one at a time (PlaybackRule) over the players registered with Play; the Guide's voice pauses media and resumes
    //     what it paused (MD-506, 527).
    // Implements IMediaPort for the domains below Media.
    [DisallowMultipleComponent]
    public sealed class MediaService : MonoBehaviour, IMediaPort
    {
        // Card's files of a place in the card's shown order (set by AppMediaHost; null = no implicit set)
        public static Func<POIData, CardSettings, IReadOnlyList<MediaFile>> FilesOf;

        // The app's show-target registry, for links (set by AppMediaHost; null = links read the sets alone)
        public static Func<ShowTargetRegistry> Targets;

        // Back to a fresh domain (StaticState.ResetAll)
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
        private readonly List<IMediaPlayer> _players = new List<IMediaPlayer>();
        private readonly List<bool> _was = new List<bool>();
        private readonly List<IMediaPlayer> _pausedByVoice = new List<IMediaPlayer>();

        // One page of the stack: its kind, set, item (the one shown), open list, own state, and the link that brought it
        private sealed class Level
        {
            public string Kind;
            public MediaSet Set;
            public string Item;
            public IReadOnlyList<string> List = new List<string>();
            public MediaItemState Page = new MediaItemState();
            public MediaMissing Missing;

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

        // The top level's page on the app's path ("" nothing open) and its line state now
        public string Address => _stack.Count > 0 ? AddressOf(_stack[_stack.Count - 1]) : "";
        public MediaLineState Line => _stack.Count > 0 ? LineOf(_stack[_stack.Count - 1]) : null;

        public event Action Opened;
        public event Action Changed;
        public event Action Closed;
        public event Action PlaybackChanged;
        // A link was followed: from (where it sat), to (the absolute path), missing (not there yet). The app's path history records it
        public event Action<string, string, bool> Followed;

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
            // - single_opens (MD-525): a gallery that opens with one record is that item at once (no gallery level: ‹ goes where the
            //   gallery would have); only when it opens, never when a filter narrows it later (Architect, U-MD6a Q5)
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
            var level = new Level(kind, set, item ?? "");
            if (!fromGallery) State.List = CarouselRule.ListFor(set, "", false);
            level.List = State.List;
            _stack.Add(level);
            Show(level);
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
            _stack[_stack.Count - 1].List = State.List;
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
            // - the item page shows another item: its own state starts fresh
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

        // Back one level (the one below comes back with its own state); the last one closes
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

        // Follow a link from a Media page (MD-523): `path` read under `here` (ShowTarget.Absolute; `here` = where the link sits, the
        // «from» of Followed and of the study event). A media target replaces the top level; a place target closes the stack and returns
        // the origin (the caller grows the page back into it; the card takes over); else null. A target not there yet opens the item
        // level in State.Missing. Nothing open: nothing happens (a link from a card opens Media through Open)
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
            // - the item is there when the registry finds it (root, m:); a point that is not there leaves the item without it
            var nearest = Targets?.Invoke()?.Nearest(to, here);
            bool there = nearest != null ? nearest.Found.Count >= 2 : set.Items.Any(r => CarouselRule.KeyOf(r) == item);
            if (nearest != null && !nearest.Whole) point = "";
            var level = new Level(MediaDepthRule.Item, set, there ? item : "");
            if (there) level.List = CarouselRule.ListFor(set, "", false);
            else level.Missing = new MediaMissing(to, nearest ?? new ShowNearest(null, segments[1].ToString(), ""), here);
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

        // The app's path hands a page back (PageReturned, NB-63): the level at its address shown again (the ones above it leave), or the
        // stack rebuilt at it when it left; its page state and the gallery's filter as they were; nothing plays (MD-506). False: no line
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
                var set = SetOf(line.Subject);
                _stack.Clear();
                Origin = new MediaOrigin(line.Origin);
                level = new Level(line.Kind == "" ? MediaDepthRule.Item : line.Kind, set, line.Item ?? "");
                level.List = CarouselRule.ListFor(set, "", false);
                // - a page whose item is not there (a link's missing target) comes back in its Missing state
                if (level.Item != "" && !set.Items.Any(r => CarouselRule.KeyOf(r) == level.Item))
                {
                    level.Missing = new MediaMissing(line.Address, new ShowNearest(null, line.Item, ""), "");
                    level.Item = "";
                }
                _stack.Add(level);
            }
            if (line.Page != null) level.Page = line.Page.Copy();
            if (line.Filter != null) State.Filter = line.Filter;
            Show(level);
            if (wasOpen) Changed?.Invoke();
            else Opened?.Invoke();
            return true;
        }

        private string AddressOf(Level level) =>
            MediaAddressRule.Of(level.Kind, level.Set?.Subject, level.Missing != null ? ItemOf(level.Missing.Target) : level.Item, Origin?.Path);

        private static string ItemOf(string target)
        {
            var segments = ShowTarget.Parse(MediaAddressRule.PageOf(target));
            return segments != null && segments.Count >= 2 ? segments[1].Id : "";
        }

        private MediaLineState LineOf(Level level) => new MediaLineState
        {
            Address = AddressOf(level), Kind = level.Kind, Subject = level.Set?.Subject ?? "",
            Item = level.Missing != null ? ItemOf(level.Missing.Target) : level.Item, Origin = Origin?.Path ?? "", Page = level.Page?.Copy(), Filter = State.Filter,
        };

        // The visitor's place = this level's
        private void Show(Level level)
        {
            State.Item = level.Item;
            State.List = level.List;
            State.Page = level.Page;
            State.Missing = level.Missing;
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
            State.Page = null;
            State.Missing = null;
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
            _pausedByVoice.Remove(player);
        }

        private void Evaluate()
        {
            var players = _players.Select((p, i) => new PlaybackRule.Player(_was[i], p.Playing, p.IsVideo, p.IsVoice)).ToList();
            bool changed = players.Any(p => p.Was != p.Now);
            // - remember the new state BEFORE pausing: the pause raises Changed again, and that nested call must see the settled state
            for (int i = 0; i < players.Count; i++) _was[i] = players[i].Now;
            // - a remembered player the visitor played or paused himself is his again (never resumed by the voice)
            for (int i = 0; i < players.Count; i++) if (players[i].Was != players[i].Now) _pausedByVoice.Remove(_players[i]);
            var resume = PlaybackRule.ResumeAfterVoice(players, _pausedByVoice.Select(p => _players.IndexOf(p)));
            int winner = PlaybackRule.Winner(players);
            bool voice = winner >= 0 && players[winner].IsVoice;
            if (winner >= 0 && !voice) _pausedByVoice.Clear();
            foreach (int i in PlaybackRule.Pause(players))
            {
                var p = _players[i];
                p.Pause();
                if (voice && !_pausedByVoice.Contains(p)) _pausedByVoice.Add(p);
            }
            var toResume = resume.Select(i => _players[i]).ToList();
            foreach (var p in toResume) _pausedByVoice.Remove(p);
            foreach (var p in toResume) p.Resume();
            if (changed) PlaybackChanged?.Invoke();
        }

        private void OnDestroy()
        {
            foreach (var p in _players) p.Changed -= Evaluate;
        }
    }
}
