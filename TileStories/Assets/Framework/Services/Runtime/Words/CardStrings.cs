using System.Collections.Generic;

namespace TileStories.Services
{
    // The card's own UI texts, read in one language and one audience.
    // The word table is the wall's wording over the framework's word files; no other language stands in.
    // Keys lists every key the card's code reads; a key no file holds shows as itself.
    public sealed class CardStrings
    {
        public static class Keys
        {
            public const string Close = "close";
            public const string FunFactLabel = "fun_fact_label";
            public const string FunFactHint = "fun_fact_hint";

            public const string StatusHeading = "status_heading";
            public const string StatusUnknownMark = "status_unknown_mark";
            public const string StatusUnknown = "status_unknown";
            public const string StatusPercent = "status_percent";

            public const string SourcesHeading = "sources_heading";
            public const string SourcesVerified = "sources_verified";
            public const string SourcesDraft = "sources_draft";

            public const string TimelineNow = "timeline_now";

            public const string StoryChapterOf = "story_chapter_of";
            public const string StoryPrevious = "story_previous";
            public const string StoryNext = "story_next";

            public const string CompareHeading = "compare_heading";

            public const string MediaUnavailable = "media_unavailable";
            public const string HeaderThen = "header_then";
            public const string HeaderNow = "header_now";
            public const string BeforeLabel = "before_label";
            public const string AfterLabel = "after_label";
            public const string GalleryName = "gallery_name";
            public const string GalleryCount = "gallery_count";
            public const string BestOfOverline = "best_of_overline", BestOfLine = "best_of_line", BestOfExplore = "best_of_explore",
                BestOfPlaying = "best_of_playing", BestOfComesAlive = "best_of_comes_alive", BestOfAndMore = "best_of_and_more";
            public const string PagePrevious = "page_previous";
            public const string PageNext = "page_next";
            public const string ZoomHint = "zoom_hint";
            public const string HotspotHint = "hotspot_hint";
            public const string WallLocatorHeading = "wall_locator_heading";
            public const string WallLocatorYou = "wall_locator_you";
            public const string TodayMapHeading = "today_map_heading";
            public const string TodayMapDirections = "today_map_directions";
            public const string TodayMapThen = "today_map_then";
            public const string TodayMapNow = "today_map_now";
            public const string TodayMapCoordinates = "today_map_coordinates";
            public const string RelatedHeading = "related_heading";
            public const string KnowledgeCheckHeading = "knowledge_check_heading";
            public const string KnowledgeQuestionOf = "knowledge_question_of";
            public const string KnowledgeCorrect = "knowledge_correct";
            public const string KnowledgeWrong = "knowledge_wrong";
            public const string KnowledgeTrue = "knowledge_true";
            public const string KnowledgeFalse = "knowledge_false";
            public const string KnowledgeSwipeHint = "knowledge_swipe_hint";
            public const string KnowledgePrevious = "knowledge_previous";
            public const string KnowledgeNext = "knowledge_next";
            public const string FeedbackThumbsQuestion = "feedback_thumbs_question";
            public const string FeedbackStarsQuestion = "feedback_stars_question";
            public const string FeedbackThumbUp = "feedback_thumb_up";
            public const string FeedbackThumbDown = "feedback_thumb_down";
            public const string FeedbackStar = "feedback_star";
            public const string FeedbackThanks = "feedback_thanks";

            public const string PollYourChoice = "poll_your_choice";
            public const string PollThanks = "poll_thanks";
            public const string PollPercent = "poll_percent";
            public const string CollectHeading = "collect_heading";
            public const string CollectAdd = "collect_add";
            public const string CollectCollected = "collect_collected";
            public const string CollectProgress = "collect_progress";
            public const string DialogueContinue = "dialogue_continue";
            public const string DialogueAgain = "dialogue_again";
            public const string DialogueYou = "dialogue_you";
            public const string ShowOnWallButton = "show_on_wall_button";
            public const string ShowOnWallNearby = "show_on_wall_nearby";
            public const string OpenBlockButton = "open_block_button";
            public const string AudioPlay = "audio_play";
            public const string AudioPause = "audio_pause";
            public const string AudioSpeed = "audio_speed";
            public const string AudioCaptions = "audio_captions";
            public const string AudioSeek = "audio_seek";
            public const string AudioQueued = "audio_queued";
            public const string AudioUnavailable = "audio_unavailable";
            public const string MiniPlayerOpen = "mini_player_open";
            public const string WhereScreen = "card_where_screen", WhereWall = "card_where_wall", FlowDown = "card_flow_down", FlowUp = "card_flow_up";
            public const string MiniPlayerStop = "mini_player_stop";
            public const string VideoFullScreen = "video_full_screen";
            public const string VideoUnavailable = "video_unavailable";
            public const string VideoChapters = "video_chapters";
            public const string Model3DHint = "model_3d_hint";
            public const string Model3DLoading = "model_3d_loading";
            public const string Panorama360DragHint = "panorama_360_drag_hint";
            public const string Panorama360GyroHint = "panorama_360_gyro_hint";
            public const string Panorama360Loading = "panorama_360_loading";
            public const string PlaceInArButton = "place_in_ar_button";
            public const string PlaceInArRemove = "place_in_ar_remove";
            public const string PlaceInArPlaced = "place_in_ar_placed";
            public const string PlaceInArNotLocalised = "place_in_ar_not_localised";
            public const string LanguageSwitch = "language_switch";
            public const string VisitorSettings = "visitor_settings";
            public const string SettingsAppearance = "settings_appearance";
            public const string ModeLight = "mode_light";
            public const string ModeDark = "mode_dark";
            public const string FactsCategory = "facts_category";

            public const string FamilyAbout = "family_about";
            public const string FamilyMedia = "family_media";
            public const string FamilyAnimate = "family_animate";
            public const string FamilyGuides = "family_guides";
            public const string FamilyStories = "family_stories";
            public const string FamilyAr = "family_ar";
            public const string FamilyPlay = "family_play";
            public const string FamilyVisit = "family_visit";
            public const string FamilyCommunity = "family_community";
            public const string FamilyMeta = "family_meta";
            public const string FamilyNavigation = "family_navigation";

            public const string FormatRead = "format_read";
            public const string FormatLook = "format_look";
            public const string FormatWatch = "format_watch";
            public const string FormatListen = "format_listen";
            public const string FormatModel = "format_model";
            public const string FormatInteract = "format_interact";

            public const string KindHeader = "kind_header";
            public const string KindStatus = "kind_status";
            public const string KindQuickFacts = "kind_quick_facts";
            public const string KindRichText = "kind_rich_text";
            public const string KindFunFact = "kind_fun_fact";
            public const string KindPullQuote = "kind_pull_quote";
            public const string KindProcessSteps = "kind_process_steps";
            public const string KindSwatches = "kind_swatches";
            public const string KindActions = "kind_actions";
            public const string KindGallery = "kind_gallery";
            public const string KindBeforeAfter = "kind_before_after";
            public const string KindZoomImage = "kind_zoom_image";
            public const string KindHotspotImage = "kind_hotspot_image";
            public const string KindVideo = "kind_video";
            public const string KindAnimate = "kind_animate";
            public const string KindModel3D = "kind_model_3d";
            public const string KindPanorama360 = "kind_panorama_360";
            public const string KindAudioGuide = "kind_audio_guide";
            public const string KindTimeline = "kind_timeline";
            public const string KindPerson = "kind_person";
            public const string KindStoryChapters = "kind_story_chapters";
            public const string KindComparePoints = "kind_compare_points";
            public const string KindDialogue = "kind_dialogue";
            public const string KindShowOnWall = "kind_show_on_wall";
            public const string KindPlaceInAr = "kind_place_in_ar";
            public const string KindKnowledgeCheck = "kind_knowledge_check";
            public const string KindPoll = "kind_poll";
            public const string KindCollect = "kind_collect";
            public const string KindPracticalInfo = "kind_practical_info";
            public const string KindWallLocator = "kind_wall_locator";
            public const string KindTodayMap = "kind_today_map";
            public const string KindRelated = "kind_related";
            public const string KindFeedback = "kind_feedback";
            public const string KindNavContents = "kind_nav_contents";
            public const string KindSources = "kind_sources";
            public const string KindStory = "kind_story";

            public const string OpenRowStory = "open_row_story";
            public const string OpenRowMeta = "open_row_meta";
            public const string MediaBadge = "media_badge";

            public const string PlacedModelRemove = "placed_model_remove";
            public const string PlacedModelOther = "placed_model_other";
            public const string NavContentsMinutes = "nav_contents_minutes";
            public const string NavContentsRead = "nav_contents_read";
            public const string NavContentsSectionRead = "nav_contents_section_read";
            public const string CompactMeta = "compact_meta";
            public const string CompactOpen = "compact_open";
            public const string CompactClose = "compact_close";
            public const string FullViewOpen = "full_view_open";
            public const string SectionOpenerBlock = "section_opener_block";
            public const string SectionOpenerBlocks = "section_opener_blocks";
            public const string TimeOpen = "time_open";
            public const string TimeHome = "time_home";
            public const string TimeDone = "time_done";
            public const string TimeChip = "time_chip";
            public const string TimeChipBack = "time_chip_back";
            public const string TimeLife = "tm_life";
            public const string TimeLifeBuilt = "tm_life_built";
            public const string TimeLifeFall = "tm_life_fall";
            public const string TimeLifeToday = "tm_life_today";
            public const string MascotCalled = "mascot_called";

            public static readonly IReadOnlyList<string> All = new[]
            {
                Close, FunFactLabel, FunFactHint, StatusHeading, StatusUnknownMark, StatusUnknown, StatusPercent,
                SourcesHeading, SourcesVerified, SourcesDraft, TimelineNow, StoryChapterOf, StoryPrevious, StoryNext, CompareHeading,
                MediaUnavailable, HeaderThen, HeaderNow, BeforeLabel, AfterLabel, GalleryName, GalleryCount,
                BestOfOverline, BestOfLine, BestOfExplore, BestOfPlaying, BestOfComesAlive, BestOfAndMore, PagePrevious, PageNext, ZoomHint,
                HotspotHint, WallLocatorHeading, WallLocatorYou,
                TodayMapHeading, TodayMapDirections, TodayMapThen, TodayMapNow, TodayMapCoordinates, RelatedHeading,
                KnowledgeCheckHeading, KnowledgeQuestionOf, KnowledgeCorrect, KnowledgeWrong, KnowledgeTrue, KnowledgeFalse, KnowledgeSwipeHint,
                KnowledgePrevious, KnowledgeNext,
                FeedbackThumbsQuestion, FeedbackStarsQuestion, FeedbackThumbUp, FeedbackThumbDown, FeedbackStar, FeedbackThanks,
                PollYourChoice, PollThanks, PollPercent, CollectHeading, CollectAdd, CollectCollected, CollectProgress,
                DialogueContinue, DialogueAgain, DialogueYou, ShowOnWallButton, ShowOnWallNearby, OpenBlockButton,
                AudioPlay, AudioPause, AudioSpeed, AudioCaptions, AudioSeek, AudioQueued, AudioUnavailable, MiniPlayerOpen, WhereScreen, WhereWall, FlowDown, FlowUp,
                MiniPlayerStop, VideoFullScreen, VideoUnavailable, VideoChapters, Model3DHint, Model3DLoading,
                Panorama360DragHint, Panorama360GyroHint, Panorama360Loading, PlaceInArButton, PlaceInArRemove, PlaceInArPlaced, PlaceInArNotLocalised,
                LanguageSwitch, VisitorSettings, SettingsAppearance, ModeLight, ModeDark, FactsCategory,
                FamilyAbout, FamilyMedia, FamilyAnimate, FamilyGuides, FamilyStories, FamilyAr, FamilyPlay, FamilyVisit, FamilyCommunity, FamilyNavigation, FamilyMeta,
                FormatRead, FormatLook, FormatWatch, FormatListen, FormatModel, FormatInteract,
                KindHeader, KindStatus, KindQuickFacts, KindRichText, KindFunFact, KindPullQuote, KindProcessSteps, KindSwatches,
                KindActions, KindGallery, KindBeforeAfter, KindZoomImage, KindHotspotImage, KindVideo, KindModel3D, KindPanorama360, KindAnimate,
                KindAudioGuide, KindTimeline, KindPerson, KindStoryChapters, KindComparePoints, KindDialogue, KindShowOnWall, KindPlaceInAr,
                KindKnowledgeCheck, KindPoll, KindCollect, KindPracticalInfo, KindWallLocator, KindTodayMap, KindRelated, KindFeedback,
                KindNavContents, KindSources, KindStory, OpenRowStory, OpenRowMeta, MediaBadge,
                PlacedModelRemove, PlacedModelOther,
                NavContentsMinutes, NavContentsRead, NavContentsSectionRead,
                CompactMeta, CompactOpen, CompactClose, FullViewOpen, SectionOpenerBlock, SectionOpenerBlocks,
                TimeOpen, TimeHome, TimeDone, TimeChip, TimeChipBack, TimeLife, TimeLifeBuilt, TimeLifeFall, TimeLifeToday, MascotCalled,
            };
        }

        private readonly WordTable _table;
        private readonly string _language;
        private readonly string _audience;

        public CardStrings(WordTable table, string language, string audience = "")
        {
            _table = table ?? new WordTable(null, null);
            _language = language;
            _audience = audience ?? "";
        }

        public string Language => _language;
        public string Audience => _audience;
        public WordTable Table => _table;

        public string Get(string key) => _table.Get(key, _language, _audience);
    }
}
