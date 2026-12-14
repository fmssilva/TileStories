using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Media
{
    // An audio item's picture on the page (md-04): the Effect's disc, rings and bars, or the author's picture.
    // AudioPictureRule picks it (MD-102, 324, 558, 562): Effect = a disc (preview.image, else the theme's material) in three rings, the
    // voice's bars (TsVoiceWave) under it, rings and bars moving with the voice while it plays (Reduce Motion: still); Image = picture[0];
    // Carousel = the chapter's picture and its dots; Video = a silent loop of picture[0] (the card's video owner's muted loop, PlayLoop).
    // It owns no player: the page hands it the time and whether the voice plays each tick.
    public sealed class AudioPiece
    {
        public const string Block = "md-audio";
        public const int Rings = 3;

        public VisualElement Root { get; }
        public AudioPictureRule.Picture Kind { get; }
        public VisualElement Disc { get; private set; }
        public List<VisualElement> RingList { get; } = new();
        public TsVoiceWave Wave { get; private set; }
        public VisualElement Picture { get; private set; }
        public Image Loop { get; private set; }
        public VisualElement Dots { get; private set; }
        public int Shown { get; private set; } = -1;

        private readonly MediaRecord _record;
        private readonly Func<string, Texture2D> _load;
        private float _clock;

        public AudioPiece(MediaRecord record, Func<string, Texture2D> load)
        {
            _record = record;
            _load = load;
            Kind = AudioPictureRule.Of(record);
            Root = new VisualElement { name = "audio" };
            Root.AddToClassList(Block);
            Root.AddToClassList(Block + "--" + Kind.ToString().ToLowerInvariant());
            if (Kind == AudioPictureRule.Picture.Effect) DrawEffect();
            else DrawPicture();
        }

        // The silent video's clip (Video only, else "")
        public string LoopClip => Kind == AudioPictureRule.Picture.Video ? AudioPictureRule.PictureAt(_record, 0f) : "";

        // One tick: `time` into the audio, whether its voice plays, the silent loop's frame (null: none yet), Reduce Motion
        public void Show(float time, bool playing, Texture loop, bool reduced, float dt)
        {
            if (Kind == AudioPictureRule.Picture.Effect)
            {
                bool moves = playing && AudioPictureRule.EffectMoves(reduced);
                if (moves) _clock += dt;
                Wave.ReduceMotion = !AudioPictureRule.EffectMoves(reduced);
                Wave.Speaking = playing;
                for (int i = 0; i < RingList.Count; i++)
                {
                    float level = moves ? TsVoiceWave.Level(_clock + i * 0.21f) : 0f;
                    float scale = 1f + 0.06f * (i + 1) * level;
                    RingList[i].style.scale = new Scale(new Vector3(scale, scale, 1f));
                }
                return;
            }
            if (Kind == AudioPictureRule.Picture.Carousel)
            {
                int index = AudioPictureRule.PictureIndexAt(_record, time);
                if (index != Shown)
                {
                    Shown = index;
                    Picture.style.backgroundImage = _load(AudioPictureRule.PictureAt(_record, time));
                    for (int i = 0; i < Dots.childCount; i++) Dots[i].EnableInClassList(Block + "__dot--on", i == index);
                }
            }
            if (Loop != null)
            {
                Loop.image = loop;
                Loop.style.display = loop != null ? DisplayStyle.Flex : DisplayStyle.None;
            }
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
            float height = width / VideoPiece.Aspect;
            if (tallest > 0f && height > tallest) height = tallest;
            Root.style.width = width;
            Root.style.height = height;
        }

        private void DrawEffect()
        {
            var rings = new VisualElement { name = "rings", pickingMode = PickingMode.Ignore };
            rings.AddToClassList(Block + "__rings");
            Root.Add(rings);
            for (int i = Rings; i >= 1; i--)
            {
                var ring = new VisualElement { name = "ring-" + i, pickingMode = PickingMode.Ignore };
                ring.AddToClassList(Block + "__ring");
                ring.AddToClassList(Block + "__ring--" + i);
                rings.Add(ring);
                RingList.Insert(0, ring);
            }
            Disc = new VisualElement { name = "disc", pickingMode = PickingMode.Ignore };
            Disc.AddToClassList(Block + "__disc");
            var cover = _load(_record?.preview?.image ?? "");
            if (cover != null) Disc.style.backgroundImage = cover;
            else Disc.AddToClassList(Block + "__disc--material");
            rings.Add(Disc);
            Wave = new TsVoiceWave { name = "wave", pickingMode = PickingMode.Ignore };
            Wave.AddToClassList(Block + "__wave");
            Root.Add(Wave);
        }

        private void DrawPicture()
        {
            Picture = new VisualElement { name = "picture", pickingMode = PickingMode.Ignore };
            Picture.AddToClassList(Block + "__picture");
            if (Kind != AudioPictureRule.Picture.Video) Picture.style.backgroundImage = _load(AudioPictureRule.PictureAt(_record, 0f));
            Root.Add(Picture);
            if (Kind == AudioPictureRule.Picture.Video)
            {
                Loop = new Image { name = "loop", scaleMode = ScaleMode.ScaleAndCrop, pickingMode = PickingMode.Ignore };
                Loop.AddToClassList(Block + "__picture");
                Loop.style.display = DisplayStyle.None;
                Root.Add(Loop);
            }
            if (Kind != AudioPictureRule.Picture.Carousel) return;
            Dots = new VisualElement { name = "dots", pickingMode = PickingMode.Ignore };
            Dots.AddToClassList(Block + "__dots");
            int count = 0;
            foreach (var p in _record.picture) if (!string.IsNullOrWhiteSpace(p)) count++;
            for (int i = 0; i < count; i++)
            {
                var dot = new VisualElement { pickingMode = PickingMode.Ignore };
                dot.AddToClassList(Block + "__dot");
                Dots.Add(dot);
            }
            Root.Add(Dots);
            Shown = -1;
            Show(0f, false, null, false, 0f);
        }
    }
}
