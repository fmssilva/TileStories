using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Media
{
    // The one preview owner, plain C#.
    // a slot manager for 3D and 360. A block asks a slot by its key, keeps it across rebinds of the same path, releases it on unbind; closing releases the rest.
    public sealed class MediaPreviewService : IMediaPreview
    {
        private sealed class Slot : IMediaPreviewSlot
        {
            public string Key { get; }
            public MediaKind Kind { get; }
            public string Path { get; }
            public bool IsLoading { get; set; } = true;
            public bool Failed { get; set; }
            public RenderTexture Texture => Handle?.Texture;
            public IPreviewHandle Handle;

            public void Resize(int width, int height) => Handle?.Resize(width, height);
            public void SetFit(ModelFitMode mode) => Handle?.SetFit(mode);
            public void RenderNow(TurntableState turntable, PanoramaViewState panorama) => Handle?.RenderNow(turntable, panorama);
            public IPreviewParts Parts => Handle as IPreviewParts;

            public Slot(string key, MediaKind kind, string path)
            {
                Key = key;
                Kind = kind;
                Path = path;
            }
        }

        private readonly IPreviewStage _stage;
        private readonly Func<IMediaSource> _media;
        private readonly Dictionary<string, Slot> _slots = new();

        public MediaPreviewService(IPreviewStage stage, Func<IMediaSource> media)
        {
            _stage = stage;
            _media = media;
        }

        public event Action Changed;

        public IReadOnlyCollection<string> HeldKeys => _slots.Keys;

        public IMediaPreviewSlot Request(string key, MediaKind kind, string path)
        {
            if (string.IsNullOrWhiteSpace(key)) return null;
            if (_slots.TryGetValue(key, out var existing))
            {
                if (existing.Kind == kind && existing.Path == path) return existing;
                ReleaseSlot(existing);
                _slots.Remove(key);
            }
            var slot = new Slot(key, kind, path);
            _slots[key] = slot;
            if (string.IsNullOrWhiteSpace(path))
            {
                slot.IsLoading = false;
                slot.Failed = true;
                return slot;
            }
            var media = _media?.Invoke();
            slot.Handle = _stage.Load(kind, media, path,
                onReady: () => { slot.IsLoading = false; Changed?.Invoke(); },
                onFailed: () => { slot.IsLoading = false; slot.Failed = true; Changed?.Invoke(); });
            return slot;
        }

        public void Release(string key)
        {
            if (string.IsNullOrWhiteSpace(key) || !_slots.TryGetValue(key, out var slot)) return;
            ReleaseSlot(slot);
            _slots.Remove(key);
            Changed?.Invoke();
        }

        public void ReleaseAll()
        {
            if (_slots.Count == 0) return;
            foreach (var slot in _slots.Values) ReleaseSlot(slot);
            _slots.Clear();
            Changed?.Invoke();
        }

        public const string ItemPrefix = "md:";

        public void ReleaseCard()
        {
            var keys = new List<string>();
            foreach (string key in _slots.Keys) if (!key.StartsWith(ItemPrefix, StringComparison.Ordinal)) keys.Add(key);
            if (keys.Count == 0) return;
            foreach (string key in keys)
            {
                ReleaseSlot(_slots[key]);
                _slots.Remove(key);
            }
            Changed?.Invoke();
        }

        private static void ReleaseSlot(Slot slot) => slot.Handle?.Release();
    }
}
