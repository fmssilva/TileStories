using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using TileStories.Services;

namespace TileStories.Media
{
    // The gallery's muted preview players (MD-698): a pool of at most Cap video owners, one per video tile in view, never a playback
    // (MD-27: a muted loop is not the visitor's video; the card's ONE player stays the visitor's). A tile leases one while any of it is in
    // view and gives it back when it leaves; a 4th tile in view keeps its cover until one is free. Reduce Motion leases none (the tiles
    // are Still). Players(...) builds them over hidden VideoPlayers; a test gives its own owners.
    public sealed class VideoPreviewPool : IDisposable
    {
        public const int Cap = 3;

        private readonly Func<CardVideoService> _make;
        private readonly Action<CardVideoService> _drop;
        private readonly List<CardVideoService> _made = new();
        private readonly List<CardVideoService> _free = new();
        private readonly Dictionary<string, CardVideoService> _leased = new();

        public VideoPreviewPool(Func<CardVideoService> make, Action<CardVideoService> drop = null)
        {
            _make = make;
            _drop = drop;
        }

        // How many owners exist and how many tiles hold one now
        public int Made => _made.Count;
        public int Leased => _leased.Count;

        // The owner `key`'s tile holds, else a free one, else a new one under the cap; null when all Cap are held
        public ICardVideo Lease(string key)
        {
            if (_leased.TryGetValue(key, out var held)) return held;
            CardVideoService video = null;
            if (_free.Count > 0)
            {
                video = _free[_free.Count - 1];
                _free.RemoveAt(_free.Count - 1);
            }
            else if (_made.Count < Cap && _make != null)
            {
                video = _make();
                if (video == null) return null;
                _made.Add(video);
            }
            if (video != null) _leased[key] = video;
            return video;
        }

        // `key`'s tile left the view (its loop already stopped): its owner is free for the next tile
        public void Release(string key)
        {
            if (!_leased.TryGetValue(key, out var video)) return;
            _leased.Remove(key);
            _free.Add(video);
        }

        // One step of time for `key`'s owner (the loop's span, a new frame)
        public void Tick(string key)
        {
            if (_leased.TryGetValue(key, out var video)) video.Tick();
        }

        public void Dispose()
        {
            foreach (var video in _made) _drop?.Invoke(video);
            _made.Clear();
            _free.Clear();
            _leased.Clear();
        }

        // The app's pool: each owner over its own hidden VideoPlayer (muted while it loops), loading through `media`
        public static VideoPreviewPool Players(Func<IMediaSource> media)
        {
            var objects = new Dictionary<CardVideoService, (GameObject Host, UnityVideoOutput Output)>();
            return new VideoPreviewPool(() =>
            {
                var host = new GameObject("MediaPreviewVideo") { hideFlags = HideFlags.HideAndDontSave };
                var output = new UnityVideoOutput(host.AddComponent<VideoPlayer>());
                var video = new CardVideoService(output, media);
                objects[video] = (host, output);
                return video;
            }, video =>
            {
                if (!objects.TryGetValue(video, out var made)) return;
                objects.Remove(video);
                made.Output.Dispose();
                if (Application.isPlaying) UnityEngine.Object.Destroy(made.Host);
                else UnityEngine.Object.DestroyImmediate(made.Host);
            });
        }
    }
}
