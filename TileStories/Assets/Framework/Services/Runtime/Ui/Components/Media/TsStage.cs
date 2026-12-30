// The Stage: what stands in an item's frame, its slots (U-KIT-ITEM).
// A piece (picture, video, audio, 3D, 360, an animation over a picture) wears the stage and puts its parts in its slots:
// a layer over the whole piece, the picture's frame, a chip at a point, a corner, the caption, the foot, the wave, the plan tile.
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public static class TsStage
    {
        public const string Block = "ts-stage";
        public const string LayerClass = Block + "__layer", CoverClass = Block + "__layer--cover", FrameClass = Block + "__frame",
            ChipClass = Block + "__chip", CornerClass = Block + "__corner", PlateClass = Block + "__corner--plate",
            OffFullClass = Block + "__off-full", CaptionClass = Block + "__caption", FootClass = Block + "__foot", WaveClass = Block + "__wave",
            PlanClass = Block + "__plan", CentreClass = Block + "--centre", WordsOffFullClass = Block + "__words-off-full";

        public static T Piece<T>(T piece, bool centre = false) where T : VisualElement
        {
            piece.AddToClassList(Block);
            piece.EnableInClassList(CentreClass, centre);
            return piece;
        }

        // A piece of a kind that plays (a video, an audio's picture, an audio's drawn effect): the stage gives it its ground; no piece picks one.
        public const string Video = "video", Audio = "audio", AudioEffect = "audio-effect";

        public static T Piece<T>(T piece, string kind, bool centre = false) where T : VisualElement
        {
            Piece(piece, centre);
            piece.EnableInClassList(TsMediaFrame.Letterbox, kind == Video || kind == Audio);
            piece.EnableInClassList(TsMediaFrame.LetterboxSoft, kind == AudioEffect);
            return piece;
        }

        public static T Layer<T>(T e, bool cover = false, bool centre = false) where T : VisualElement
        {
            e.AddToClassList(LayerClass);
            e.EnableInClassList(CoverClass, cover);
            e.EnableInClassList(CentreClass, centre);
            return e;
        }

        // The picture's frame on the stage is flush (edge to edge, no rounding): the stage implies it, no piece sets it.
        public static T Frame<T>(T e) where T : VisualElement
        {
            if (e is TsMediaFrame frame) frame.Flush = true;
            return With(e, FrameClass);
        }

        public static T Chip<T>(T e) where T : VisualElement => With(e, ChipClass);

        public static T Corner<T>(T e, bool plate = false, bool offFull = false, bool wordsOffFull = false) where T : VisualElement
        {
            e.AddToClassList(CornerClass);
            e.EnableInClassList(PlateClass, plate);
            e.EnableInClassList(OffFullClass, offFull);
            e.EnableInClassList(WordsOffFullClass, wordsOffFull);
            return e;
        }

        public static T Caption<T>(T e) where T : VisualElement => With(e, CaptionClass);

        // The stage's foot over the piece's picture (dots there take their on-picture form themselves, TsDots).
        public static T Foot<T>(T e) where T : VisualElement => With(e, FootClass);

        public static T Wave<T>(T e) where T : VisualElement => With(e, WaveClass);

        public static T Plan<T>(T e) where T : VisualElement => With(e, PlanClass);

        private static T With<T>(T e, string cls) where T : VisualElement
        {
            e.AddToClassList(cls);
            return e;
        }
    }
}
