using System;
using TileStories.Services;

namespace TileStories.Media
{
    // The 3D/360 preview owner's contract: one slot per bound block, by key.
    // Loaded once, given back on unbind; closing the card releases every slot still held.
    public interface IMediaPreview
    {
        IMediaPreviewSlot Request(string key, MediaKind kind, string path);

        void Release(string key);

        void ReleaseAll();

        void ReleaseCard();

        event Action Changed;
    }

    public interface IMediaPreviewSlot
    {
        string Key { get; }
        MediaKind Kind { get; }
        bool IsLoading { get; }
        bool Failed { get; }
        UnityEngine.RenderTexture Texture { get; }

        void Resize(int width, int height);

        void SetFit(ModelFitMode mode);

        void RenderNow(TurntableState turntable, PanoramaViewState panorama);

        IPreviewParts Parts { get; }
    }
}
