using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Media
{
    // A video item's picture on the page (md-03): the poster, then the owner's frames, the caption over it.
    // The frame is the poster (preview.image, else the first picture) until the card's video owner has a frame of this item, then its
    // texture; the caption of the moment (VttRule over the record's transcript) on the kit's caption badge over the frame's foot while CC
    // is on (MD-10, 97; AT-147). It owns no player: the page hands it ItemPlayback's frame each tick. Fit sizes it 16:9 to the stage's width, never taller than
    // the stage's tallest.
    public sealed class VideoPiece
    {
        public const string Block = "md-video";
        public const float Aspect = 16f / 9f;

        public VisualElement Root { get; }
        public VisualElement Poster { get; }
        public Image Frame { get; }
        public TsBadge Caption { get; }
        public bool CaptionsOn { get; private set; }

        private readonly IReadOnlyList<VttRule.Cue> _cues;

        public VideoPiece(Texture2D poster, IReadOnlyList<VttRule.Cue> cues, bool captionsOn)
        {
            _cues = cues ?? new List<VttRule.Cue>();
            Root = new VisualElement { name = "video" };
            Root.AddToClassList(Block);
            Poster = new VisualElement { name = "poster", pickingMode = PickingMode.Ignore };
            Poster.AddToClassList(Block + "__poster");
            if (poster != null) Poster.style.backgroundImage = poster;
            Root.Add(Poster);
            Frame = new Image { name = "frame", scaleMode = ScaleMode.ScaleAndCrop, pickingMode = PickingMode.Ignore };
            Frame.AddToClassList(Block + "__frame");
            Frame.style.display = DisplayStyle.None;
            Root.Add(Frame);
            Caption = new TsBadge("", "caption") { name = "caption" };
            Caption.Text.Align = "center";
            Caption.AddToClassList(Block + "__caption");
            Root.Add(Caption);
            CaptionsOn = captionsOn;
            Show(null, 0f);
        }

        public bool HasCaptions => _cues.Count > 0;

        public void UseCaptions(bool on) => CaptionsOn = on;

        // The frame now (null: the poster) and the caption at `time`
        public void Show(Texture frame, float time)
        {
            Frame.image = frame;
            Frame.style.display = frame != null ? DisplayStyle.Flex : DisplayStyle.None;
            string words = CaptionsOn ? VttRule.TextAt(_cues, time) : "";
            Caption.Words = words ?? "";
            Caption.style.display = string.IsNullOrEmpty(words) ? DisplayStyle.None : DisplayStyle.Flex;
        }

        // Full (md-23): over the whole page, cropped to fill it
        public void Cover(float width, float height)
        {
            if (!(width > 0f) || !(height > 0f)) return;
            Root.style.width = width;
            Root.style.height = height;
        }

        public void Fit(float width, float tallest)
        {
            if (!(width > 0f)) return;
            float height = width / Aspect;
            if (tallest > 0f && height > tallest) height = tallest;
            Root.style.width = width;
            Root.style.height = height;
        }
    }
}
