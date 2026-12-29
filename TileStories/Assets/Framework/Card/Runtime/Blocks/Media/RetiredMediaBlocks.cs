// The names of the author media blocks the card no longer has.
// Média shows them through its preview and its pages. (R2, R3) An old place's blocks of these kinds are skipped on read and dropped on save; MediaRecordsMove reads their fields into records.
namespace TileStories.Card
{
    public static class RetiredMediaBlocks
    {
        public const string GalleryKind = "gallery", BeforeAfterKind = "before_after", ZoomImageKind = "zoom_image", HotspotImageKind = "hotspot_image",
            VideoKind = "video", Model3DKind = "model_3d", Panorama360Kind = "panorama_360", AudioGuideKind = "audio_guide";

        public static readonly string[] Kinds = { GalleryKind, BeforeAfterKind, ZoomImageKind, HotspotImageKind, VideoKind, Model3DKind, Panorama360Kind, AudioGuideKind };

        public const string GalleryItemsField = "pictures", GalleryImageField = "image", GalleryCaptionField = "caption", GalleryCreditField = "credit";
        public const string BeforeAfterBeforeField = "before", BeforeAfterAfterField = "after";
        public const string ZoomImageImageField = "image", ZoomImageCaptionField = "caption";
        public const string HotspotImageField = "image", HotspotItemsField = "spots", HotspotXField = "x", HotspotYField = "y", HotspotTitleField = "title",
            HotspotTextField = "text", HotspotOpensBlockField = "opens_block";
        public const string VideoClipField = "clip", VideoPosterField = "poster", VideoCaptionsField = "captions", VideoTitleField = "title",
            VideoChaptersField = "chapters", VideoChapterTimeField = "t", VideoChapterLabelField = "label";
        public const string Model3DModelField = "model", Model3DFallbackField = "fallback", Model3DTitleField = "title";
        public const string Panorama360PanoramaField = "panorama", Panorama360FallbackField = "fallback", Panorama360StartHeadingField = "start_heading",
            Panorama360TitleField = "title";

        public const string AudioGuideClipField = "clip", AudioGuideCaptionsField = "captions", AudioGuideTitleField = "title";

        public static bool IsRetired(string kind) => System.Array.IndexOf(Kinds, kind) >= 0;
    }
}
