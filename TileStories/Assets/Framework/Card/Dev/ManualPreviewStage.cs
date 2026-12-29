using System;
using UnityEngine;
using TileStories.Services;
using TileStories.Media;

namespace TileStories.Card
{
    // A fake preview stage that never touches the scene.
    // Loads and fails synchronously, so a test counts loads and never waits; MissingMarker paths fail.
    public sealed class ManualPreviewStage : IPreviewStage
    {
        public const string MissingMarker = "missing";

        private sealed class Handle : IPreviewHandle
        {
            private readonly ManualPreviewStage _owner;
            public RenderTexture Texture { get; private set; }
            public bool Released { get; private set; }
            public int RenderCount { get; private set; }

            public Handle(ManualPreviewStage owner, RenderTexture texture)
            {
                _owner = owner;
                Texture = texture;
            }

            public void Resize(int width, int height)
            {
                if (Released) return;
                width = Mathf.Max(1, width);
                height = Mathf.Max(1, height);
                if (Texture != null && Texture.width == width && Texture.height == height) return;
                var old = Texture;
                Texture = new RenderTexture(width, height, 0);
                if (old != null) UnityEngine.Object.DestroyImmediate(old);
            }

            public ModelFitMode Fit { get; private set; }
            public void SetFit(ModelFitMode mode) => Fit = mode;

            public void RenderNow(TurntableState turntable, PanoramaViewState panorama) => RenderCount++;

            public void Release()
            {
                if (Released) return;
                Released = true;
                _owner.AliveHandles--;
                if (Texture != null) UnityEngine.Object.DestroyImmediate(Texture);
            }
        }

        public int LoadCount { get; private set; }
        public int FailCount { get; private set; }
        public int AliveHandles { get; private set; }

        public IPreviewHandle Load(MediaKind kind, IMediaSource media, string path, Action onReady, Action onFailed)
        {
            LoadCount++;
            if (string.IsNullOrWhiteSpace(path) || path.Contains(MissingMarker, StringComparison.OrdinalIgnoreCase))
            {
                FailCount++;
                onFailed?.Invoke();
                return null;
            }
            var texture = new RenderTexture(64, 64, 0);
            AliveHandles++;
            onReady?.Invoke();
            return new Handle(this, texture);
        }
    }
}
