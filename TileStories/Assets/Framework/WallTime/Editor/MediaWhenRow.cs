using System;
using TileStories.Data;
using TileStories.Services;
using TileStories.WallTime;

namespace TileStories.Editor
{
    // Library > 5.1 > a record > Depicts (Time's row, MD-348): the date the media shows, MediaRecord.when, through the one When picker
    // (TimeTagPicker), on the record 5.1's accordion hands in (EditorPartContext.Item). While it is not said, the date Time proposes from
    // the record's words (DepictsRule: its caption, its name, then its credit) shows greyed under it.
    public static class MediaWhenRow
    {
        public const string Row = "library.all-media.depicts";

        [EditorRow(Row)]
        public static void Draw(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(ctx.Item is MediaRecord r)) return;
            var time = new TimeRule(ctx.Record(WallTimeRegistrations.Time), DateTime.UtcNow.Year);
            string lang = ctx.Scope.Lang, audience = ctx.Scope.Audience;
            var picked = TimeTagPicker.Draw(time, lang, audience, row.Name, r.when, row.Help);
            if (!ReferenceEquals(picked, r.when)) r.when = picked;
            if (r.when != null && r.when.Count > 0)
            {
                POIEditorToolWindow.DrawReadOnlyField("It reads", TimeTagPicker.Words(time, r.when, lang, audience));
                return;
            }
            var proposed = DepictsRule.Of(new DepictsSource(r.id ?? "", r.kind ?? "", r.name ?? "", WordAt.Author.Of(r.caption),
                WordAt.Author.Of(r.credit), ""), time.NowYear);
            if (proposed != null && !string.IsNullOrEmpty(proposed.Value.Date))
                POIEditorToolWindow.DrawReadOnlyField("Proposed", proposed.Value.Date + " (from " + proposed.Value.From + ")",
                    "Read from the record's words while Depicts is not said; pick a date to make it its own.");
        }
    }
}
