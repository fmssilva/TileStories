using System.Collections.Generic;
using TileStories.Data;

namespace TileStories.Media
{
    // What an audio shows while it plays (MD-64, 92, 102, 324, 558), pure: the author's audio_picture -- Effect (the default: rings and bars
    // at the voice's rhythm), Image (picture[0]), Carousel (picture[], changing with the chapter), Video (a silent video, picture[0]). An
    // empty or unknown choice, or an Image, Carousel or Video with no picture, is the Effect. The carousel shows the chapter's picture,
    // clamped to the last one; with no chapters the length is split evenly between the pictures (MD-562). Reduce Motion holds the Effect still.
    public static class AudioPictureRule
    {
        public enum Picture
        {
            Effect,
            Image,
            Carousel,
            Video,
        }

        public static Picture Of(MediaRecord audio)
        {
            bool has = audio?.picture != null && audio.picture.Exists(p => !string.IsNullOrWhiteSpace(p));
            switch (audio?.audio_picture ?? "")
            {
                case MediaAudioPictures.Image: return has ? Picture.Image : Picture.Effect;
                case MediaAudioPictures.Carousel: return has ? Picture.Carousel : Picture.Effect;
                case MediaAudioPictures.Video: return has ? Picture.Video : Picture.Effect;
                default: return Picture.Effect;
            }
        }

        // The picture shown at `t` seconds ("" = the Effect): the first for Image and Video, the chapter's for Carousel
        public static string PictureAt(MediaRecord audio, float t)
        {
            var pictures = Pictures(audio);
            if (pictures.Count == 0 || Of(audio) == Picture.Effect) return "";
            return pictures[Of(audio) == Picture.Carousel ? PictureIndexAt(audio, t) : 0];
        }

        // Which of the carousel's pictures shows at `t` (its dots; 0 for one picture or none): the chapter's index clamped to the last
        // picture, or the length split evenly when the record has no chapters
        public static int PictureIndexAt(MediaRecord audio, float t)
        {
            var pictures = Pictures(audio);
            if (pictures.Count <= 1) return 0;
            var chapters = audio.chapters ?? new List<MediaChapter>();
            if (chapters.Count > 0)
            {
                var starts = new List<float>();
                foreach (var c in chapters) if (c != null && c.at >= 0f) starts.Add(c.at);
                starts.Sort();
                int chapter = -1;
                for (int i = 0; i < starts.Count; i++) if (t >= starts[i]) chapter = i;
                return chapter < 0 ? 0 : chapter < pictures.Count ? chapter : pictures.Count - 1;
            }
            if (!(audio.length > 0f) || !(t > 0f)) return 0;
            int index = (int)(t / audio.length * pictures.Count);
            return index < 0 ? 0 : index >= pictures.Count ? pictures.Count - 1 : index;
        }

        // The Effect moves with the voice; Reduce Motion holds it still (MD-324)
        public static bool EffectMoves(bool reduceMotion) => !reduceMotion;

        private static List<string> Pictures(MediaRecord audio) =>
            audio?.picture?.FindAll(p => !string.IsNullOrWhiteSpace(p)) ?? new List<string>();
    }
}
