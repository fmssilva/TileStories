using System;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Media
{
    // The seam MediaPreviewService drives to build and render a preview.
    // MediaPreviewStage is the real one; tests use a fake that never touches the scene.
    public interface IPreviewStage
    {
        IPreviewHandle Load(MediaKind kind, IMediaSource media, string path, Action onReady, Action onFailed);
    }

    public interface IPreviewHandle
    {
        RenderTexture Texture { get; }

        void Resize(int width, int height);

        void SetFit(ModelFitMode mode);

        void RenderNow(TurntableState turntable, PanoramaViewState panorama);

        void Release();
    }
}
