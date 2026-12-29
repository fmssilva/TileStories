using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using TileStories.Services;

namespace TileStories.Media
{
    // The gallery's muted preview players: at most Cap.
    // one per video tile in view. Never a playback; a tile leases one while in view; Reduce Motion leases none; tests give their own owners.
    public sealed class VideoPreviewPool : IDisposable
    {
        public const int Cap = 3;

        private readonly Func<MediaVideoService> _make;
        private readonly Action<MediaVideoService> _drop;
        private readonly List<MediaVideoService> _made = new();
        private readonly List<MediaVideoService> _free = new();
        private readonly Dictionary<string, MediaVideoService> _leased = new();

        public VideoPreviewPool(Func<MediaVideoService> make, Action<MediaVideoService> drop = null)
        {
            _make = make;
            _drop = drop;
        }

        public int Made => _made.Count;
        public int Leased => _leased.Count;

        public IMediaVideo Lease(string key)
        {
            if (_leased.TryGetValue(key, out var held)) return held;
            MediaVideoService video = null;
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

        public void Release(string key)
        {
            if (!_leased.TryGetValue(key, out var video)) return;
            _leased.Remove(key);
            _free.Add(video);
        }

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

        public static VideoPreviewPool Players(Func<IMediaSource> media)
        {
            var objects = new Dictionary<MediaVideoService, (GameObject Host, UnityVideoOutput Output)>();
            return new VideoPreviewPool(() =>
            {
                var host = new GameObject("MediaPreviewVideo") { hideFlags = HideFlags.HideAndDontSave };
                var output = new UnityVideoOutput(host.AddComponent<VideoPlayer>());
                var video = new MediaVideoService(output, media);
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
