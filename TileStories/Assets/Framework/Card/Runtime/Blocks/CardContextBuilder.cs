using System.Collections.Generic;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Card
{
    // What one card is bound with (_3.1 15.4.2): the decisions a host used to make inline before showing a card -- which language and
    // audience the card's words are read at, whether the wall's media folder changed, the card's words and glossary in that language --
    // made here once, pure, for both hosts (the wall's PoiCardHost and the Phase A CardGalleryHarness). A host keeps only what it OWNS (its
    // media source, the visitor's saved state, the audio / video / preview / AR owners) and hands those in.
    public static class CardContextBuilder
    {
        // Whether a host whose media source reads `currentRoot` (null: none yet) needs a new one for the wall's Media Folder (compared the
        // way ResourcesMediaSource stores it: trimmed, no slashes at the ends)
        public static bool NeedsMediaSource(string currentRoot, CardSettings settings) =>
            currentRoot == null || currentRoot != (settings?.media_resources_path ?? "").Trim().Trim('/');

        // The context of one card: `hostParts` holds what the host owns (Media, MarkerLook, State, Events, Services, the four owners, Languages) and
        // gets the point, the wall's settings, `language` and `audience` (none: the framework's default visitor's), and the words
        // (`words`: the framework's table, read under this wall's own wording, in `language` for `audience`) and the glossary. The
        // same object comes back, completed.
        public static BlockBindContext Build(BlockBindContext hostParts, POIData poi, WallConfigData taxonomy, CardSettings settings, string language,
            WordTable words, string audience = "")
        {
            var context = hostParts ?? new BlockBindContext();
            settings ??= new CardSettings();
            context.Poi = poi;
            context.Taxonomy = taxonomy;
            context.Settings = settings;
            // - the host's languages win (the running wall's): the taxonomy may be a trimmed copy taken at load
            context.Languages = context.Languages ?? taxonomy?.langs ?? new WallLanguages();
            context.Language = language;
            // - a host with no visitor profile (a gallery, a test) reads the framework's default visitor's cells
            context.Audience = string.IsNullOrEmpty(audience) ? new ProfilesDefinition().default_audience : audience;
            context.Strings = new CardStrings((words ?? AppWords.Table).WithWall(settings.strings), language, audience);
            context.Glossary = new CardGlossary(settings.glossary, context.At);
            context.ReduceMotion = settings.container?.reduce_motion ?? false;
            return context;
        }

        // The developer's warning for a block a card leaves out: which point, which block (key and kind), why, and the field when one is to blame
        public static string SkipWarning(string poiId, BlockStackBuilder.Skipped skipped) =>
            "[Card] " + poiId + ": block '" + skipped.Instance?.key + "' (" + skipped.Instance?.kind + ") not shown: " + skipped.Reason
            + (skipped.FieldKey != null ? " '" + skipped.FieldKey + "'" : "");
    }
}
