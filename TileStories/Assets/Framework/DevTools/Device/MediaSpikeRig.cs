using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.Video;
using TileStories.Card;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.DevTools
{
    // What the media spike's section needs from the device: a media source by address, the video device the card's own video service plays
    // through, and the readings a clip's playback gives. MediaSpikeRig is the tablet's (Addressables, a VideoPlayer, an AudioSource); a
    // test hands its own over a ManualVideoOutput, so each button is a real test without a bundle or a decoder (M2a5 part 1, temporary).
    public interface IMediaSpikeDevice : IDisposable
    {
        // Loads by address (synchronously, as IMediaSource is) and counts each handle until its Release
        IMediaSource Source { get; }
        IVideoOutput Video { get; }
        // Handles still held by Source: back to 0 after Stop
        int OpenHandles { get; }
        // Addressables' start, measured when the device was made
        double InitMs { get; }
        // Frames the player reports dropped since the clip was loaded
        long FramesDropped { get; }
        // Frames the player has decoded and handed over so far (its frameReady events), the clip frame rate
        long FramesReady { get; }
        float FrameRate { get; }
        // The loaded clip has a decoded sound track (known once the clip is prepared)
        bool VideoHasSound { get; }
        void PlaySound(AudioClip clip);
        bool SoundPlaying { get; }
        void StopSound();
    }

    // IMediaSource over Addressables, local groups only: Load is LoadAssetAsync(address).WaitForCompletion() (the call part 3's
    // AddressablesMediaSource will make on every card), one handle per address with a count, released on the last Release.
    public sealed class SpikeBundleSource : IMediaSource
    {
        private sealed class Held
        {
            public AsyncOperationHandle Handle;
            public int Count;
        }

        private readonly Dictionary<string, Held> _held = new Dictionary<string, Held>();

        public int OpenHandles => _held.Count;

        public T Load<T>(string address) where T : UnityEngine.Object
        {
            if (string.IsNullOrEmpty(address)) return null;
            if (_held.TryGetValue(address, out var held))
            {
                held.Count++;
                return held.Handle.Result as T;
            }
            var handle = Addressables.LoadAssetAsync<T>(address);
            handle.WaitForCompletion();
            if (handle.Status != AsyncOperationStatus.Succeeded || handle.Result == null)
            {
                TsLog.Warn("MediaSpike: " + address + " did not load: " + (handle.OperationException != null ? handle.OperationException.Message : handle.Status.ToString()));
                if (handle.IsValid()) Addressables.Release(handle);
                return null;
            }
            _held[address] = new Held { Handle = handle, Count = 1 };
            return handle.Result;
        }

        public void Release(string address)
        {
            if (address == null || !_held.TryGetValue(address, out var held)) return;
            if (--held.Count > 0) return;
            Addressables.Release(held.Handle);
            _held.Remove(address);
        }

        // Give back everything still held (the device going away)
        public void ReleaseAll()
        {
            foreach (var held in _held.Values) Addressables.Release(held.Handle);
            _held.Clear();
        }
    }

    // The tablet's device: one hidden GameObject with a VideoPlayer (wrapped by the card's own UnityVideoOutput, so the clip plays as it does
    // on a card) and an AudioSource, and the Addressables source. Addressables' start is paid and timed here, once.
    public sealed class MediaSpikeRig : IMediaSpikeDevice
    {
        private readonly GameObject _host;
        private readonly VideoPlayer _player;
        private readonly AudioSource _audio;
        private readonly UnityVideoOutput _output;
        private readonly SpikeBundleSource _source = new SpikeBundleSource();
        private long _dropped, _ready;

        public MediaSpikeRig()
        {
            var clock = Stopwatch.StartNew();
            Addressables.InitializeAsync().WaitForCompletion();
            InitMs = clock.Elapsed.TotalMilliseconds;
            _host = new GameObject("MediaSpikeRig");
            _player = _host.AddComponent<VideoPlayer>();
            _audio = _host.AddComponent<AudioSource>();
            _audio.playOnAwake = false;
            _output = new UnityVideoOutput(_player);
            _player.frameDropped += _ => _dropped++;
            // - the frames the player really handed over: a second count beside the dropped event (a tablet that skips frames silently shows up)
            _player.sendFrameReadyEvents = true;
            _player.frameReady += (_, __) => _ready++;
        }

        public IMediaSource Source => _source;
        public IVideoOutput Video => _output;
        public int OpenHandles => _source.OpenHandles;
        public double InitMs { get; }
        public long FramesDropped => _dropped;
        public long FramesReady => _ready;
        public float FrameRate => _player.clip != null ? _player.frameRate : 0f;
        public bool VideoHasSound => _player.clip != null && _player.isPrepared && _player.audioTrackCount > 0
            && _player.IsAudioTrackEnabled(0) && _player.GetAudioChannelCount(0) > 0;
        public bool SoundPlaying => _audio.isPlaying;

        public void PlaySound(AudioClip clip)
        {
            _audio.clip = clip;
            _audio.Play();
        }

        public void StopSound()
        {
            _audio.Stop();
            _audio.clip = null;
        }

        public void Dispose()
        {
            _output.Stop();
            _output.Dispose();
            StopSound();
            _source.ReleaseAll();
            if (_host != null) UnityEngine.Object.Destroy(_host);
        }
    }
}
