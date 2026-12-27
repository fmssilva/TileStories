// What one card is bound with, built once for both hosts.
// Pure: language, audience, words, glossary; a host keeps only what it owns and hands it in.
using System.Collections.Generic;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Card
{
    public static class CardContextBuilder
    {
        public static bool NeedsMediaSource(string currentRoot, CardSettings settings) =>
            currentRoot == null || currentRoot != (settings?.media_resources_path ?? "").Trim().Trim('/');

        public static BlockBindContext Build(BlockBindContext hostParts, POIData poi, WallConfigData taxonomy, CardSettings settings, string language,
            WordTable words, string audience = "")
        {
            var context = hostParts ?? new BlockBindContext();
            settings ??= new CardSettings();
            context.Poi = poi;
            context.Taxonomy = taxonomy;
            context.Settings = settings;
            context.Languages = context.Languages ?? taxonomy?.langs ?? new WallLanguages();
            context.Language = language;
            context.Audience = string.IsNullOrEmpty(audience) ? new ProfilesDefinition().default_audience : audience;
            context.Strings = new CardStrings((words ?? AppWords.Table).WithWall(settings.strings), language, audience);
            context.Glossary = new CardGlossary(settings.glossary, context.At);
            return context;
        }

        public static string SkipWarning(string poiId, BlockStackBuilder.Skipped skipped) =>
            "[Card] " + poiId + ": block '" + skipped.Instance?.key + "' (" + skipped.Instance?.kind + ") not shown: " + skipped.Reason
            + (skipped.FieldKey != null ? " '" + skipped.FieldKey + "'" : "");
    }
}
