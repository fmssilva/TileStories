using UnityEngine;

namespace TileStories.Media
{
    // The item page's frame (MD-42, 321, 529), pure: the frame follows the picture's shape inside the stage, never black bars (MD-03).
    //   - wider than the stage: the frame fills the width at the picture's height; flatter than 2:1 it keeps a 2:1 frame and the picture's
    //     own blur fills above and below (the card's ElementMediaRule reads the same 2:1 through Clamped, MD-311)
    //   - taller than the stage: the frame grows to the stage's height and the picture's own blur fills the sides
    // Picture = the picture's size inside the frame (contained: ZoomPanRule.FitSize at scale 1).
    public static class ItemFrameRule
    {
        public const float WidestAspect = 2f;

        public enum Fill { None, Sides, TopBottom }

        public readonly struct Frame
        {
            public readonly Vector2 Size;
            public readonly Vector2 Picture;
            public readonly Fill Fill;

            public Frame(Vector2 size, Vector2 picture, Fill fill)
            {
                Size = size;
                Picture = picture;
                Fill = fill;
            }
        }

        // A frame's width / height for a picture of `aspect`: never flatter than WidestAspect, never taller than `tallest`
        public static float Clamped(float aspect, float tallest) => Mathf.Clamp(aspect, tallest, WidestAspect);

        // `aspect` = the picture's width / height; the stage in points
        public static Frame Of(float aspect, float stageW, float stageH)
        {
            if (aspect <= 0f || stageW <= 0f || stageH <= 0f) return new Frame(Vector2.zero, Vector2.zero, Fill.None);
            Vector2 frame;
            Fill fill;
            if (aspect >= stageW / stageH)
            {
                float flattest = Mathf.Min(stageH, stageW / WidestAspect);
                float h = stageW / aspect;
                frame = new Vector2(stageW, Mathf.Max(h, flattest));
                fill = h < frame.y - 0.5f ? Fill.TopBottom : Fill.None;
            }
            else
            {
                frame = new Vector2(stageW, stageH);
                fill = stageH * aspect < stageW - 0.5f ? Fill.Sides : Fill.None;
            }
            return new Frame(frame, ZoomPanRule.FitSize(frame, aspect), fill);
        }
    }
}
