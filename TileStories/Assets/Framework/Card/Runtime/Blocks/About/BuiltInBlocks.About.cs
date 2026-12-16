using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    // The about family: what the point is -- its header, condition, facts, texts, quotes, how it was made, its colours, and the buttons that act on it.
    // Part of BuiltInBlocks (BuiltInBlocks.cs registers every kind, in catalog order): each kind's key, variant and
    // field constants first, then the definitions.
    public static partial class BuiltInBlocks
    {
        // The card's identity block: the stack always starts with one (BlockStackBuilder)
        public const string HeaderKind = "header";

        public const string HeaderCompact = "compact";
        public const string HeaderTextOnly = "text_only";
        public const string HeaderEyebrowField = "eyebrow";
        public const string HeaderHeroMotionField = "hero_motion";
        public const string HeaderWordsOnPictureField = "words_on_picture";
        public const string HeaderToneSpreadField = "tone_spread";
        public const string HeaderScrollDepthField = "scroll_depth";
        // Tier 2: the looks with a picture under the title (the hero, BlockStackView puts it at the top of the scroll)
        public const string HeaderImageParallax = "image_parallax";
        public const string HeaderSplitThenNow = "split_then_now";
        public const string HeaderSpotlightCrop = "spotlight_crop";
        public static readonly string[] HeaderImageVariants = { HeaderImageParallax, HeaderSplitThenNow, HeaderSpotlightCrop };
        public const string HeaderImageField = "image";
        public const string HeaderSecondImageField = "second_image";
        public const string HeaderFocusXField = "focus_x";
        public const string HeaderFocusYField = "focus_y";
        public const string HeaderZoomField = "zoom";
        // Tier 4: a muted looping film under the title, Picture as its poster (step 9B)
        public const string HeaderVideoLoop = "video_loop";
        public const string HeaderLoopClipField = "loop_clip";
        // Tier 5: a 3D model under the title, auto-spinning, a drag allowed there too; Picture as its Fallback while it
        // loads (step 10A.3.2)
        public const string HeaderModelTurntable = "model_turntable";
        public const string HeaderModelField = "model";
        public const string HeaderModelFitField = "model_fit";

        public const string StatusKind = "status";
        public const string StatusRing = "ring";
        public const string StatusScale = "scale";
        public const string StatusLabelField = "label";

        public const string QuickFactsKind = "quick_facts";
        public const string QuickFactsRows = "rows";
        public const string QuickFactsChips = "chips";
        public const string QuickFactsGrid = "grid_hairline";
        public const string QuickFactsBigNumbers = "big_numbers";
        public const string QuickFactsItemsField = "facts";
        public const string QuickFactsLabelField = "label";
        public const string QuickFactsValueField = "value";
        // Show Category (P4.4a: the category left the header): a first fact naming the point's category, with its level or without
        public const string QuickFactsCategoryField = "show_category";
        public const string QuickFactsCategoryNone = "none";
        public const string QuickFactsCategoryOnly = "category";
        public const string QuickFactsCategoryAndLevel = "category_and_level";
        // Its life line (DC-12, DC-307): a row under the facts with the place's built, lost and today, each a tap to that year
        public const string QuickFactsLifeField = "life_line";
        public const string QuickFactsLifeShown = "shown";
        public const string QuickFactsLifeHidden = "hidden";

        public const string RichTextKind = "rich_text";
        public const string RichTextPlain = "plain";
        public const string RichTextDropCap = "drop_cap";
        public const string RichTextLede = "lede";
        public const string RichTextSections = "sections";
        public const string RichTextBodyField = "body";
        public const string RichTextSectionsField = "sections";
        public const string RichTextSectionTitleField = "title";
        public const string RichTextSectionBodyField = "body";

        public const string FunFactKind = "fun_fact";
        public const string FunFactFlip = "flip";
        public const string FunFactPostcard = "postcard";
        public const string FunFactItemsField = "facts";
        public const string FunFactTextField = "text";
        // A fact's own heading ("Lost in a day"): what is behind the tap. Blank = the card's "Did you know?" (Card Texts)
        public const string FunFactHeadingField = "heading";
        // What a tap on a Flip card turns to (DC-308). Blank: the card has nothing behind it, no invitation to tap
        public const string FunFactBackField = "back";

        // The story (_3.3 R14, R17): a page COMPOSED by the wall developer row by row -- titles, paragraphs, quotes, pictures (the element
        // rows of its Page) -- shown on the card as its Preview (capped, faded, the Open Row) and whole in its own page
        public const string StoryKind = "story";
        public const string StoryMagazine = "magazine";
        public const string StoryPageField = "page";

        public const string PullQuoteKind = "pull_quote";
        public const string PullQuoteSerif = "serif";
        public const string PullQuoteMinimal = "minimal";
        public const string PullQuoteTextField = "quote";
        public const string PullQuoteAuthorField = "author";
        public const string PullQuoteSourceField = "source";

        public const string ProcessStepsKind = "process_steps";
        public const string ProcessStepsNumbered = "numbered";
        public const string ProcessStepsItemsField = "steps";
        public const string ProcessStepsTitleField = "title";
        public const string ProcessStepsTextField = "text";

        public const string SwatchesKind = "swatches";
        public const string SwatchesGrid = "grid";
        public const string SwatchesItemsField = "swatches";
        public const string SwatchesNameField = "name";
        public const string SwatchesColourField = "colour";
        public const string SwatchesNoteField = "note";
        public const string SwatchesShowCodeField = "show_code";

        public const string ActionsKind = "actions";
        public const string ActionsCircles = "circles";
        public const string ActionsPillRow = "pill_row";
        public const string ActionsStickyCta = "sticky_cta";
        public const string ActionsItemsField = "actions";
        public const string ActionsLabelField = "label";
        public const string ActionsActionField = "action";
        // An Open Block row's target: a block of the same card (BlockRef, shown only for that action)
        public const string ActionsTargetField = "target";
        // The actions a button can do today. listen and save join this list with the first element that needs them: a button is
        // only offered once it can really do its job. open_block (_3.2 step 4) moves the card to another of its blocks.
        public const string ActionShowOnWall = "show_on_wall";
        public const string ActionOpenBlock = "open_block";
        public static readonly string[] ActionOptions = { ActionShowOnWall, ActionOpenBlock };

        // Tier 1: the header; Tier 2 adds the picture looks, Tier 4 the video loop. 3D header variants arrive with Tier 5.
        public static readonly BlockKindDefinition Header = new()
        {
            Key = HeaderKind,
            IconKey = CardIconKeys.Info,
            Family = BuiltInFamilies.About,
            Format = CardOptions.FormatRead,
            LabelKey = CardStrings.Keys.KindHeader,
            DisplayName = "Header",
            Help = "The top of the card. The bar at the very top always holds the card's title on one line beside the round buttons; " +
                   "it shows it at the peek stop and once the visitor has scrolled past the hero. Under the bar, first in what scrolls, " +
                   "the HERO: the Eyebrow (a short line such as a place and a period), the title in the display face, the Subtitle, and " +
                   "at its foot the card's actions -- the card's sticky call to action (an Actions block in the Sticky look) and " +
                   "'Listen' with the length of the card's first Audio Guide. The picture looks draw the hero over the picture, full " +
                   "width, as tall as the stop shows (the whole Full view; with the guide's panel right after it, what the Half stop " +
                   "shows at Half and the upper half of Full at Full, the panel's head under it), on a graded dark scrim: Image Parallax (the picture moves as Hero Motion " +
                   "says and slower than the scroll), Split Then Now (Picture as it was beside Second Picture as it is), Spotlight " +
                   "Crop (Picture enlarged around a focus point, with a ring on it), Video Loop (Loop Clip playing silently over and " +
                   "over, Picture as its poster: shown until the first frame, while another video of the card plays, and always when " +
                   "Detail Card > Card Container > Reduce Motion is on), Model Turntable (Model auto-spinning and draggable, Picture as " +
                   "its Fallback while it loads). Text Only and Compact draw the hero as a plain plate, no picture (Compact without " +
                   "the Subtitle). A picture look without what it needs -- Video Loop without its Loop Clip, Model Turntable without " +
                   "its Model -- shows the plate. It is always shown and always first; a point with no header block gets one made from " +
                   "its name and summary. The point's category is no longer shown here: Quick Facts > Show Category shows it.",
            Variants = new[] { HeaderCompact, HeaderTextOnly, HeaderImageParallax, HeaderSplitThenNow, HeaderSpotlightCrop, HeaderVideoLoop, HeaderModelTurntable },
            DefaultVariant = HeaderTextOnly,
            // - the card's pinned title: never a compact row (_3.2 step 12), whatever a block below it shows as
            DisplayModes = new[] { CardOptions.DisplayInline },
            // - the title block is never a navigation target, so never a row of a contents list: no Reading Time
            OffersReadingTime = false,
            Fields = new[]
            {
                new BlockFieldDefinition
                {
                    Key = BlockStackBuilder.HeaderTitleField, Type = BlockFieldType.LocalizedText, Label = "Title", Required = true,
                    Help = "The big title at the top of the card, one per language. Empty in every language: the header falls back to the point's name.",
                },
                new BlockFieldDefinition
                {
                    Key = HeaderEyebrowField, Type = BlockFieldType.LocalizedText, Label = "Eyebrow",
                    ShownWhen = FieldShownWhen.Looks(HeaderTextOnly, HeaderImageParallax, HeaderSplitThenNow, HeaderSpotlightCrop, HeaderVideoLoop, HeaderModelTurntable),
                    Help = "A short line above the hero's title, one per language: where and when (e.g. 'Lisbon - c. 1500 to 1755'). " +
                           "Blank: no line. The Compact variant never shows it.",
                },
                new BlockFieldDefinition
                {
                    Key = BlockStackBuilder.HeaderSubtitleField, Type = BlockFieldType.LocalizedText, Label = "Subtitle",
                    ShownWhen = FieldShownWhen.Looks(HeaderTextOnly, HeaderImageParallax, HeaderSplitThenNow, HeaderSpotlightCrop, HeaderVideoLoop, HeaderModelTurntable),
                    Help = "One short line under the title (a date, a place, a one-line teaser). The Compact variant never shows it.",
                },
                new BlockFieldDefinition
                {
                    Key = HeaderImageField, Type = BlockFieldType.Asset, Media = MediaKind.Image, InMediaSet = true, Label = "Picture",
                    ShownWhen = FieldShownWhen.Looks(HeaderImageParallax, HeaderSplitThenNow, HeaderSpotlightCrop, HeaderVideoLoop, HeaderModelTurntable),
                    Help = "The picture of the picture looks (in Split Then Now: as it was; in Video Loop: the poster; in Model " +
                           "Turntable: the Fallback, shown while the model loads and if it cannot be loaded). A PNG or JPG inside " +
                           "the wall's Media Folder (Detail Card > Card Container). The text looks do not show it.",
                },
                new BlockFieldDefinition
                {
                    Key = HeaderHeroMotionField, Type = BlockFieldType.Choice, Label = "Hero Motion",
                    ShownWhen = FieldShownWhen.Looks(HeaderImageParallax),
                    Options = new[] { HeroMotionRule.PanZoom, HeroMotionRule.Pan, HeroMotionRule.Zoom, HeroMotionRule.None },
                    OptionLabels = new[] { "Pan And Zoom", "Pan", "Zoom", "None" },
                    ChoiceDefault = HeroMotionRule.PanZoom,
                    LibraryDefault = true,
                    Help = "Image Parallax only. How the hero's picture moves by itself. The hero fills the screen, so a wide picture is " +
                           "cropped at its sides. Pan And Zoom (default): it drifts slowly across its whole width and back while it gently " +
                           "pushes in. Pan: the drift alone. A picture no wider than the hero does not drift. Zoom: a slow push-in and back. " +
                           "None: still. The drift never goes faster than a slow walk across the screen, however wide the picture. With " +
                           "Reduce Motion on (Card Container) the " +
                           "picture always stays still at its centre. Whatever this says, the picture also moves a little slower than " +
                           "the scroll (parallax), except with Reduce Motion. Empty: the Block Library's default for this kind.",
                },
                new BlockFieldDefinition
                {
                    Key = HeaderScrollDepthField, Type = BlockFieldType.Choice, Label = "Scroll Depth",
                    ShownWhen = FieldShownWhen.Looks(HeaderTextOnly, HeaderImageParallax, HeaderSplitThenNow, HeaderSpotlightCrop, HeaderVideoLoop, HeaderModelTurntable),
                    Options = new[] { HeroMotionRule.DepthLift, HeroMotionRule.DepthOff },
                    OptionLabels = new[] { "Words Lift Away", "Off" },
                    ChoiceDefault = HeroMotionRule.DepthLift,
                    LibraryDefault = true,
                    Help = "How the hero's words follow the scroll. Words Lift Away (default): as the card scrolls the words rise faster " +
                           "than the picture and fade out over the first 60% of the hero's height. Off: the words scroll with the picture. " +
                           "With Reduce Motion on (Card Container) the words stay still and whole. Empty: the Block Library's default " +
                           "for this kind.",
                },
                new BlockFieldDefinition
                {
                    Key = HeaderWordsOnPictureField, Type = BlockFieldType.Choice, Label = "Words On Picture",
                    ShownWhen = FieldShownWhen.Looks(HeaderImageParallax, HeaderSplitThenNow, HeaderSpotlightCrop, HeaderVideoLoop, HeaderModelTurntable),
                    Options = HeroWordsRule.Options,
                    OptionLabels = HeroWordsRule.Labels,
                    ChoiceDefault = HeroWordsRule.ToneHalo,
                    LibraryDefault = true,
                    Help = "The picture looks only. How the hero's words stay readable on its picture. Tone + Halo (default): a soft shade " +
                           "hugs every letter, and a very wide, very soft darkening falls off from the corner where the words sit -- it " +
                           "reads as light, not as a shape. Edge Scrim: no halo; the picture darkens up from the words' foot. Halo Only: " +
                           "the letters' shade alone, nothing on the picture. The darkening is only as strong as the picture under the " +
                           "words needs for every word to read at 4.5:1: a dark picture gets almost none. Empty: the Block Library's " +
                           "default for this kind.",
                },
                new BlockFieldDefinition
                {
                    Key = HeaderToneSpreadField, Type = BlockFieldType.Number, Label = "Tone Spread",
                    NumberMin = HeroWordsRule.SpreadMin, NumberMax = HeroWordsRule.SpreadMax, NumberDefault = HeroWordsRule.SpreadDefault,
                    ShownWhen = FieldShownWhen.Looks(HeaderImageParallax, HeaderSplitThenNow, HeaderSpotlightCrop, HeaderVideoLoop, HeaderModelTurntable),
                    Help = "The picture looks, with Tone + Halo or Edge Scrim. How far the darkening behind the words reaches over the " +
                           "picture: 1 (default) the designed fall-off; lower, it ends sooner round the words and more of the picture stays " +
                           "bare; higher, it fades out over more of the picture. It never shrinks past the words themselves, and its " +
                           "strength still adapts so every word reads at 4.5:1. At Half the words fill most of what shows, so the change " +
                           "is clearest at Full. Halo Only draws no darkening, so it ignores this.",
                },
                new BlockFieldDefinition
                {
                    Key = HeaderSecondImageField, Type = BlockFieldType.Asset, Media = MediaKind.Image, InMediaSet = true, Label = "Second Picture",
                    ShownWhen = FieldShownWhen.Looks(HeaderSplitThenNow),
                    Help = "Split Then Now only: the picture as it is today, shown on the right. A PNG or JPG inside the Media Folder.",
                },
                new BlockFieldDefinition
                {
                    Key = HeaderFocusXField, Type = BlockFieldType.Number, Label = "Focus Across", NumberMin = 0f, NumberMax = 1f, NumberDefault = 0.5f,
                    ShownWhen = FieldShownWhen.Looks(HeaderSpotlightCrop),
                    Help = "Spotlight Crop only: where the point is across the picture, 0 = left edge, 1 = right edge.",
                },
                new BlockFieldDefinition
                {
                    Key = HeaderFocusYField, Type = BlockFieldType.Number, Label = "Focus Down", NumberMin = 0f, NumberMax = 1f, NumberDefault = 0.5f,
                    ShownWhen = FieldShownWhen.Looks(HeaderSpotlightCrop),
                    Help = "Spotlight Crop only: where the point is down the picture, 0 = top edge, 1 = bottom edge.",
                },
                new BlockFieldDefinition
                {
                    Key = HeaderZoomField, Type = BlockFieldType.Number, Label = "Crop Zoom", NumberMin = 1f, NumberMax = 4f, NumberDefault = 2f,
                    ShownWhen = FieldShownWhen.Looks(HeaderSpotlightCrop),
                    Help = "Spotlight Crop only: how much the picture is enlarged around the focus point (1 = the whole picture).",
                },
                new BlockFieldDefinition
                {
                    Key = HeaderLoopClipField, Type = BlockFieldType.Asset, Media = MediaKind.Video, Label = "Loop Clip",
                    ShownWhen = FieldShownWhen.Looks(HeaderVideoLoop),
                    Help = "Video Loop only: a short silent-looking film (its sound is never played) inside the Media Folder, MP4 or " +
                           "WEBM. A few seconds that loop cleanly work best.",
                },
                new BlockFieldDefinition
                {
                    Key = HeaderModelField, Type = BlockFieldType.Asset, Media = MediaKind.Model, Label = "Model",
                    ShownWhen = FieldShownWhen.Looks(HeaderModelTurntable),
                    Help = "Model Turntable only: a .glb or .gltf file inside the Media Folder, or a Framework/wall default.",
                },
                ModelFitField(HeaderModelFitField, "Model Turntable only. ", FieldShownWhen.Looks(HeaderModelTurntable)),
            },
        };

        // Whether a header look shows a picture, and whether this header has what that look needs (a picture the card
        // can load, and for Split Then Now the second one too; for Video Loop its Loop Clip). A look without it falls back to text only.
        public static bool HeaderShowsPicture(string variant, BlockInstanceData header)
        {
            if (variant == HeaderVideoLoop) return new BlockFieldReader(header, WordAt.Author).ValidAsset(HeaderLoopClipField, MediaKind.Video).Length > 0;
            if (variant == HeaderModelTurntable) return new BlockFieldReader(header, WordAt.Author).ValidAsset(HeaderModelField, MediaKind.Model).Length > 0;
            if (System.Array.IndexOf(HeaderImageVariants, variant) < 0) return false;
            var read = new BlockFieldReader(header, WordAt.Author);
            if (read.ValidAsset(HeaderImageField, MediaKind.Image).Length == 0) return false;
            return variant != HeaderSplitThenNow || read.ValidAsset(HeaderSecondImageField, MediaKind.Image).Length > 0;
        }

        // Tier 1: the point's condition, drawn like its marker's outline
        public static readonly BlockKindDefinition Status = new()
        {
            Key = StatusKind,
            IconKey = CardIconKeys.ShowOnWall,
            Family = BuiltInFamilies.About,
            Format = CardOptions.FormatLook,
            LabelKey = CardStrings.Keys.KindStatus,
            DisplayName = "Status",
            Help = "The point's condition, drawn the way its marker draws it: the same outline picture in the same colour " +
                   "(Global Scene > Outline and this point's Outline rows decide both). Ring: one outline beside the condition's " +
                   "name. Scale: every outline type in order of damage, this point's one marked. A condition nobody assessed " +
                   "shows a question mark. A point without a status never shows this block.",
            Variants = new[] { StatusRing, StatusScale },
            DefaultVariant = StatusRing,
            DisplayModes = new[] { CardOptions.DisplayInline, CardOptions.DisplayExpandable },
            ShowsFor = (poi, _, _, _) => poi != null && poi.has_status,
            NotShownForPoiNote = "this point has no status (Specific Marker > Outline > Has status is off).",
            Fields = new[]
            {
                new BlockFieldDefinition
                {
                    Key = StatusLabelField, Type = BlockFieldType.LocalizedText, Label = "Label",
                    Help = "Your own words for the condition. Empty: the name of the point's outline type (Global Scene > Outline).",
                },
            },
        };

        // Tier 1: short label + value facts
        public static readonly BlockKindDefinition QuickFacts = new()
        {
            Key = QuickFactsKind,
            IconKey = CardIconKeys.Info,
            Family = BuiltInFamilies.About,
            Format = CardOptions.FormatRead,
            LabelKey = CardStrings.Keys.KindQuickFacts,
            DisplayName = "Quick Facts",
            Help = "A few short facts at a glance, each a label and a value (Built: 1147). Rows (default): one fact per line, the " +
                   "label at the start and the value at the end, a thin line under each. Chips: small pills that wrap. " +
                   "Grid Hairline: two columns split by thin lines. Big Numbers: the value large with its label under it, best for " +
                   "numbers and dates. A row with nothing in it is not shown.",
            Variants = new[] { QuickFactsRows, QuickFactsChips, QuickFactsGrid, QuickFactsBigNumbers },
            DefaultVariant = QuickFactsRows,
            DisplayModes = new[] { CardOptions.DisplayInline, CardOptions.DisplayExpandable },
            Fields = new[]
            {
                new BlockFieldDefinition
                {
                    Key = QuickFactsItemsField, Type = BlockFieldType.Items, Label = "Facts", Required = true,
                    Help = "One row per fact. Keep both texts short: a label of one or two words and a value of a few.",
                    ItemFields = new[]
                    {
                        new BlockFieldDefinition { Key = QuickFactsLabelField, Type = BlockFieldType.LocalizedText, Label = "Label", Help = "What the fact is (Built, Height, Architect)." },
                        new BlockFieldDefinition { Key = QuickFactsValueField, Type = BlockFieldType.LocalizedText, Label = "Value", Help = "The fact itself (1147, 32 m, Unknown)." },
                    },
                },
                new BlockFieldDefinition
                {
                    Key = QuickFactsCategoryField, Type = BlockFieldType.Choice, Label = "Show Category",
                    Options = new[] { QuickFactsCategoryNone, QuickFactsCategoryOnly, QuickFactsCategoryAndLevel },
                    OptionLabels = new[] { "No", "Category", "Category and Level" },
                    ChoiceDefault = QuickFactsCategoryNone,
                    Help = "Category: the first fact names the point's category (Global Scene > Marker > Category Symbols, in the " +
                           "card's language). Category and Level: its hierarchy level after it (Category - Level) -- a level name is often " +
                           "an authoring word a visitor does not need. No (default): the facts alone. The header shows no category.",
                },
                new BlockFieldDefinition
                {
                    Key = QuickFactsLifeField, Type = BlockFieldType.Choice, Label = "Its Life Line",
                    Options = new[] { QuickFactsLifeShown, QuickFactsLifeHidden },
                    OptionLabels = new[] { "Shown", "Hidden" },
                    ChoiceDefault = QuickFactsLifeShown,
                    LibraryDefault = true,
                    Help = "Shown (default): under the facts, the point's life in one line -- built, lost and today, from its Built and " +
                           "Lost In years (Places > Identity). A tap on a dot takes the wall to that year. A point with neither year shows " +
                           "no line. Hidden: the facts alone. Empty: the Block Library's default for this kind.",
                },
            },
        };

        // Tier 1: surprising facts, one small card each
        public static readonly BlockKindDefinition FunFact = new()
        {
            Key = FunFactKind,
            IconKey = CardIconKeys.Light,
            Family = BuiltInFamilies.About,
            Format = CardOptions.FormatRead,
            LabelKey = CardStrings.Keys.KindFunFact,
            OwnLabel = true,
            DisplayName = "Fun Fact",
            Help = "Surprising facts about the point, one small card per fact under its own Heading (empty: the heading of Detail Card > Card Texts). " +
                   "Flip: the card shows the fact; a fact with a Back invites a tap (Tap to reveal) that turns the card to it, and a " +
                   "tap on the heading turns it back. Postcard: " +
                   "the fact shown at once on a tilted postcard. " + LongTextHelp,
            Variants = new[] { FunFactFlip, FunFactPostcard },
            DefaultVariant = FunFactFlip,
            DisplayModes = new[] { CardOptions.DisplayInline, CardOptions.DisplayExpandable },
            Fields = new[]
            {
                new BlockFieldDefinition
                {
                    Key = FunFactItemsField, Type = BlockFieldType.Items, Label = "Facts", Required = true,
                    Help = "One row per fact: one or two sentences each.",
                    ItemFields = new[]
                    {
                        new BlockFieldDefinition
                        {
                            Key = FunFactHeadingField, Type = BlockFieldType.LocalizedText, Label = "Heading",
                            Help = "A few words that say what is behind the card (Lost in a day), so two facts side by side never read alike. " +
                                   "Empty: the card's own heading (Detail Card > Card Texts, Did you know?).",
                        },
                        new BlockFieldDefinition { Key = FunFactTextField, Type = BlockFieldType.LocalizedLongText, Label = "Fact", Help = "The fact itself. " + LongTextHelp },
                        new BlockFieldDefinition
                        {
                            Key = FunFactBackField, Type = BlockFieldType.LocalizedLongText, Label = "Back",
                            Help = "Flip only. What a tap on the card reveals (the surprise behind the fact). Empty: the card shows its fact " +
                                   "and nothing to tap. " + LongTextHelp,
                        },
                    },
                },
            },
        };

        // Tier 1: a quotation set apart
        public static readonly BlockKindDefinition PullQuote = new()
        {
            Key = PullQuoteKind,
            IconKey = CardIconKeys.Chat,
            Family = BuiltInFamilies.About,
            Format = CardOptions.FormatRead,
            LabelKey = CardStrings.Keys.KindPullQuote,
            DisplayName = "Pull Quote",
            Help = "A quotation set apart from the text: what someone wrote or said about the point, with who and where. " +
                   "Serif: large italic text behind an accent bar, the author and the source under it. Minimal: body-size " +
                   "italic text with the author and the source on one line. Author and Source may stay empty.",
            Variants = new[] { PullQuoteSerif, PullQuoteMinimal },
            DefaultVariant = PullQuoteSerif,
            DisplayModes = new[] { CardOptions.DisplayInline, CardOptions.DisplayExpandable },
            Fields = new[]
            {
                new BlockFieldDefinition
                {
                    Key = PullQuoteTextField, Type = BlockFieldType.LocalizedLongText, Label = "Quote", Required = true,
                    Help = "The quoted words, without quotation marks (the look sets them apart). " + LongTextHelp,
                },
                new BlockFieldDefinition
                {
                    Key = PullQuoteAuthorField, Type = BlockFieldType.LocalizedText, Label = "Author",
                    Help = "Who wrote or said it (a name, or a role such as A chronicler).",
                },
                new BlockFieldDefinition
                {
                    Key = PullQuoteSourceField, Type = BlockFieldType.LocalizedText, Label = "Source",
                    Help = "Where it comes from: a book, a letter, a year.",
                },
            },
        };

        // Tier 1: how something was made or done, step by step
        public static readonly BlockKindDefinition ProcessSteps = new()
        {
            Key = ProcessStepsKind,
            IconKey = CardIconKeys.Time,
            Family = BuiltInFamilies.About,
            Format = CardOptions.FormatRead,
            LabelKey = CardStrings.Keys.KindProcessSteps,
            DisplayName = "Process Steps",
            Help = "How something was made or done, step by step (how the tiles were fired, how the wall was restored). " +
                   "Numbered: each step's number in a circle beside its title and text, the steps joined by a line, in the " +
                   "order of the rows. A row with no title is not shown. " + LongTextHelp,
            Variants = new[] { ProcessStepsNumbered },
            DefaultVariant = ProcessStepsNumbered,
            DisplayModes = new[] { CardOptions.DisplayInline, CardOptions.DisplayExpandable },
            Fields = new[]
            {
                new BlockFieldDefinition
                {
                    Key = ProcessStepsItemsField, Type = BlockFieldType.Items, Label = "Steps", Required = true,
                    Help = "One row per step, first step first. The card numbers them itself.",
                    ItemFields = new[]
                    {
                        new BlockFieldDefinition { Key = ProcessStepsTitleField, Type = BlockFieldType.LocalizedText, Label = "Title", Required = true, Help = "The step in a few words (Shape the clay)." },
                        new BlockFieldDefinition { Key = ProcessStepsTextField, Type = BlockFieldType.LocalizedLongText, Label = "Text", Help = "What happens in this step, in a sentence or two. May stay empty. " + LongTextHelp },
                    },
                },
            },
        };

        // Tier 1: the colours of the thing itself (a palette, the pigments of a panel)
        public static readonly BlockKindDefinition Swatches = new()
        {
            Key = SwatchesKind,
            IconKey = CardIconKeys.Grid,
            Family = BuiltInFamilies.About,
            Format = CardOptions.FormatLook,
            LabelKey = CardStrings.Keys.KindSwatches,
            DisplayName = "Swatches",
            Help = "The colours of the point itself (the pigments of a tile panel, the paints of a facade), each a sample with " +
                   "its name and an optional note. Grid: the samples in two columns. These colours are content, shown exactly as " +
                   "written; the card's own colours never change them. A row with no name, or whose colour is not written as " +
                   "#RRGGBB, is not shown.",
            Variants = new[] { SwatchesGrid },
            DefaultVariant = SwatchesGrid,
            DisplayModes = new[] { CardOptions.DisplayInline, CardOptions.DisplayExpandable },
            Fields = new[]
            {
                new BlockFieldDefinition
                {
                    Key = SwatchesItemsField, Type = BlockFieldType.Items, Label = "Swatches", Required = true,
                    Help = "One row per colour, in the order the card shows them.",
                    ItemFields = new[]
                    {
                        new BlockFieldDefinition { Key = SwatchesNameField, Type = BlockFieldType.LocalizedText, Label = "Name", Required = true, Help = "The colour's name (Cobalt blue)." },
                        new BlockFieldDefinition
                        {
                            Key = SwatchesColourField, Type = BlockFieldType.Color, Label = "Colour", Required = true,
                            Help = "The colour itself: pick it, or type it as #RRGGBB (#1F3F8F). A colour written any other way is not shown.",
                        },
                        new BlockFieldDefinition { Key = SwatchesNoteField, Type = BlockFieldType.LocalizedText, Label = "Note", Help = "A few words on where or why it is used (The outlines). May stay empty." },
                    },
                },
                new BlockFieldDefinition
                {
                    Key = SwatchesShowCodeField, Type = BlockFieldType.Toggle, Label = "Show Code",
                    Help = "On: each sample also prints its colour code (#1F3F8F), for visitors who work with colour. Off: the " +
                           "name and the note only.",
                },
            },
        };

        // Tier 1: buttons that do something for the visitor
        public static readonly BlockKindDefinition Actions = new()
        {
            Key = ActionsKind,
            IconKey = CardIconKeys.Ticket,
            Family = BuiltInFamilies.About,
            Format = CardOptions.FormatInteract,
            LabelKey = CardStrings.Keys.KindActions,
            DisplayName = "Actions",
            Help = "Buttons that do something for the visitor, each with your own words and one action. Show On The Wall: " +
                   "lowers the card so the point's marker shows on the wall. Open Block: moves the card to another of its blocks (a " +
                   "shortcut to the audio guide, the sources). Circles: round buttons with the words under them. " +
                   "Pill Row: small pills side by side. Sticky: the FIRST button only, full width and pinned to the bottom of the card, " +
                   "always in reach at Half and Full (one call to action). More actions arrive with the blocks that need them.",
            Variants = new[] { ActionsCircles, ActionsPillRow, ActionsStickyCta },
            DefaultVariant = ActionsPillRow,
            DisplayModes = new[] { CardOptions.DisplayInline, CardOptions.DisplayExpandable },
            FooterVariants = new[] { ActionsStickyCta },
            Fields = new[]
            {
                new BlockFieldDefinition
                {
                    Key = ActionsItemsField, Type = BlockFieldType.Items, Label = "Buttons", Required = true,
                    Help = "One row per button. A row with no action picked is not shown.",
                    ItemFields = new[]
                    {
                        new BlockFieldDefinition
                        {
                            Key = ActionsLabelField, Type = BlockFieldType.LocalizedText, Label = "Words",
                            Help = "What the button says (See it on the wall). Empty: the card's own words for the action (Detail Card > Card Texts), " +
                                   "so the same action reads the same everywhere on the wall; an Open Block button with no words says the heading " +
                                   "of the block it opens instead (and the card's own words when that block has no heading).",
                        },
                        new BlockFieldDefinition
                        {
                            Key = ActionsActionField, Type = BlockFieldType.Choice, Label = "Action", Required = true,
                            Options = ActionOptions, OptionLabels = new[] { "Show On The Wall", "Open Block" },
                            Help = "What the button does. Show On The Wall: the card lowers to its title so the marker shows on the wall. " +
                                   "Open Block: the card moves to another block of this same card (pick it in Opens Block), the way a tab of the " +
                                   "card's navigation does -- Detail Card > Navigation > Jump Opens Card To and Jump Motion apply.",
                        },
                        new BlockFieldDefinition
                        {
                            Key = ActionsTargetField, Type = BlockFieldType.BlockRef, Label = "Opens Block",
                            ShownWhen = FieldShownWhen.Choice(ActionsActionField, ActionOpenBlock),
                            Help = "The block of this card the button moves to, named by its kind and its first words. The button is not shown " +
                                   "while nothing is picked, or when the picked block is not in the part of the card that scrolls: the title " +
                                   "block, a look pinned under the title or to the bottom, a block the card leaves out, a block that waits for " +
                                   "Show After Reading (until the visitor has read the card), or a block that was deleted -- the row then says " +
                                   "which.",
                        },
                    },
                },
            },
        };

        // Tier 1: text in paragraphs, with glossary words
        // _3.3 S2a: the first composed kind. Its Page is an Elements field; the Preview surface's fields follow it (BlockSurfaces)
        public static readonly BlockKindDefinition Story = new()
        {
            Key = StoryKind,
            IconKey = CardIconKeys.Book,
            Family = BuiltInFamilies.About,
            Format = CardOptions.FormatRead,
            LabelKey = CardStrings.Keys.KindStory,
            OpenWordsKey = CardStrings.Keys.OpenRowStory,
            DisplayName = "Story",
            Help = "A story told like a magazine page, composed row by row: an eyebrow, a title, a lede, paragraphs (one may raise its " +
                   "first letter), headings, highlighted boxes, pull quotes, lists, dividers, and pictures and video. The card shows its " +
                   "PREVIEW -- Automatic: the Page's first picture, its eyebrow and title and its first text, cut at about half the card " +
                   "with a fade and the Open Row (Read the story, its reading time) -- and a tap on it opens the whole Page in the " +
                   "card's full view. Reading Time 0 counts the minutes from the rows.",
            Variants = new[] { StoryMagazine },
            DefaultVariant = StoryMagazine,
            DisplayModes = new[] { CardOptions.DisplayInline, CardOptions.DisplayExpandable },
            Fields = new[]
            {
                new BlockFieldDefinition
                {
                    Key = StoryPageField, Type = BlockFieldType.Elements, Label = "Page", Required = true,
                    Help = "The story's rows, in order: the whole page a visitor reads once the preview is opened. Each row is one " +
                           "element with its own content and style.",
                },
            },
        };

        public static readonly BlockKindDefinition RichText = new()
        {
            Key = RichTextKind,
            IconKey = CardIconKeys.Sources,
            Family = BuiltInFamilies.About,
            Format = CardOptions.FormatRead,
            LabelKey = CardStrings.Keys.KindRichText,
            DisplayName = "Rich Text",
            Help = "Paragraphs of text about the point. Plain: paragraphs only. Drop Cap: the first letter raised beside the first " +
                   "paragraph. Lede: a larger first paragraph that sums the point up. Sections: the text as an introduction, then " +
                   "one heading and its paragraphs per Sections row. " + LongTextHelp,
            Variants = new[] { RichTextPlain, RichTextDropCap, RichTextLede, RichTextSections },
            DefaultVariant = RichTextPlain,
            DisplayModes = new[] { CardOptions.DisplayInline, CardOptions.DisplayExpandable },
            Fields = new[]
            {
                new BlockFieldDefinition
                {
                    Key = RichTextBodyField, Type = BlockFieldType.LocalizedLongText, Label = "Text", Required = true,
                    Help = "The paragraphs, one text per language. " + LongTextHelp,
                },
                new BlockFieldDefinition
                {
                    Key = RichTextSectionsField, Type = BlockFieldType.Items, Label = "Sections",
                    Help = "Headed parts after the text, shown only by the Sections look: one row per part, each a heading and its paragraphs.",
                    ItemFields = new[]
                    {
                        new BlockFieldDefinition
                        {
                            Key = RichTextSectionTitleField, Type = BlockFieldType.LocalizedText, Label = "Heading",
                            Help = "The part's short heading.",
                        },
                        new BlockFieldDefinition
                        {
                            Key = RichTextSectionBodyField, Type = BlockFieldType.LocalizedLongText, Label = "Text",
                            Help = "The part's paragraphs. " + LongTextHelp,
                        },
                    },
                },
            },
        };
    }
}
