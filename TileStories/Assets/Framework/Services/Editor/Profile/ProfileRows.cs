using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using TileStories.AppShell;
using TileStories.Services;

namespace TileStories.Editor
{
    // App > 1.1 Profiles' own Editor rows and lists: the intro, the audiences' and depths' accordions, Tells.
    //   - The parts ap:defaults, s8look and ap:time are drawn from the index; ap:prof is the node's intro line.
    //   - The audiences are data: the list is its accordion (EditorRowDrawers.List), each item its header line ("Expert . 12+ .
    //     the default") and, inside, the rows the index binds with `*`. Add, remove and move are the list's; the visitor's default
    //     and the last audience cannot be removed. The depths are a fixed list: their items open, nothing is added or removed.
    //   - The lists the record owns (its audiences, its depths) are the options of the two defaults and of the scope bar.
    public static class ProfileRows
    {
        public const string Audiences = "app.profiles:audiences";
        public const string Depths = "app.profiles:depths";
        public const string Intro = "Who is visiting and for how long: a visitor picks one audience and one Depth, each defined once here. "
            + "An audience changes only the content (the words, what shows, the guidance), never the design.";

        private static string Name(string key) => EditorRowDrawers.NameOf(key);

        [InitializeOnLoadMethod]
        private static void DeclareTheLists()
        {
            EditorRowDrawers.Lists[Audiences] = new EditorListSpec
            {
                Noun = "audience", Editable = true, Header = AudienceLine, RemoveRefusal = AudienceStays,
            };
            EditorRowDrawers.Lists[Depths] = new EditorListSpec { Noun = "depth", Header = DepthLine };
        }

        [EditorPart("ap:prof")]
        private static void DrawIntro(EditorPartContext ctx)
        {
            var profiles = ctx.Record(AppShellRegistrations.Profiles);
            EditorGUILayout.LabelField(Intro + " A new visitor starts as " + Name(profiles.default_audience) + ", " + Name(profiles.default_length) + ".",
                EditorStyles.wordWrappedMiniLabel);
        }

        [EditorRowOptions("Profiles.Audiences")]
        private static IReadOnlyList<EditorIndex.Option> AudienceOptions(EditorPartContext ctx, EditorIndex.Row row) =>
            ctx.Record(AppShellRegistrations.Profiles).audiences.Where(a => !string.IsNullOrEmpty(a.id)).Select(a => new EditorIndex.Option(a.id, Name(a.id))).ToList();

        [EditorRowOptions("Profiles.Depths")]
        private static IReadOnlyList<EditorIndex.Option> DepthOptions(EditorPartContext ctx, EditorIndex.Row row) =>
            ctx.Record(AppShellRegistrations.Profiles).depths.Where(d => !string.IsNullOrEmpty(d.id)).Select(d => new EditorIndex.Option(d.id, Name(d.id))).ToList();

        // "Expert . 12+ . the default": an audience's collapsed line (its id as its name until its words have their rows)
        public static string AudienceLine(EditorPartContext ctx, object item)
        {
            var audience = (AudienceDefinition)item;
            return Name(audience.id) + (string.IsNullOrEmpty(audience.age_band) ? "" : " \u00b7 " + audience.age_band)
                + (audience.id == ctx.Record(AppShellRegistrations.Profiles).default_audience ? " \u00b7 the default" : "");
        }

        // Why an audience cannot be removed (null: it can): the visitor's default, or the last one
        public static string AudienceStays(EditorPartContext ctx, object item)
        {
            var profiles = ctx.Record(AppShellRegistrations.Profiles);
            if (profiles.audiences.Count <= 1) return "The last audience stays: a visitor is always one.";
            return ((AudienceDefinition)item).id == profiles.default_audience
                ? "The visitor's default stays: pick another default (The visitor's defaults) first." : null;
        }

        // "Quick . importance 1-3 . the default": a depth's collapsed line
        public static string DepthLine(EditorPartContext ctx, object item)
        {
            var depth = (DepthDefinition)item;
            int tells = ShownRule.Threshold(depth.id);
            return Name(depth.id) + " \u00b7 importance 1-" + tells
                + (depth.id == ctx.Record(AppShellRegistrations.Profiles).default_length ? " \u00b7 the default" : "");
        }

        [EditorRow("app.profiles.depth.tells")]
        private static void DrawTells(EditorPartContext ctx, EditorIndex.Row row) => EditorRowDrawers.Passive(row, TellsLine());

        // "Quick 1-3 . Normal 1-6 . Deep 1-10": what each Depth tells, by the items' importance
        public static string TellsLine() => string.Join(" \u00b7 ", ShownRule.DepthLevels.Select(l => Name(l.Key) + " 1-" + l.Value));
    }
}
