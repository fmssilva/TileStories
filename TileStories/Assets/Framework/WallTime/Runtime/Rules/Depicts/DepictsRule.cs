using System.Text.RegularExpressions;
using TileStories.Data;

namespace TileStories.WallTime
{
    // What the Depicts rule reads of a media record (MediaRecord's kind, name, caption, credit and depicts; _4.11 section 3).
    // Services owns the record; its caller fills this. Caption and Credit are the texts the Lab reads: their English cells.
    public sealed class DepictsSource
    {
        public readonly string Id;
        public readonly string Kind;
        public readonly string Name;
        public readonly string Caption;
        public readonly string Credit;

        // The record's own Depicts date ("1755", "c. 1700", "today"); empty = none, proposed from the texts
        public readonly string Depicts;

        public DepictsSource(string id, string kind, string name, string caption, string credit, string depicts)
        {
            Id = id ?? "";
            Kind = kind ?? "";
            Name = name ?? "";
            Caption = caption ?? "";
            Credit = credit ?? "";
            Depicts = depicts ?? "";
        }
    }

    // The year a picture shows (Lab depictsOf's return {date, span, proposed, from})
    public readonly struct Depicts
    {
        // The date as found ("1757", "c. 1662", "today")
        public readonly string Date;

        // Its span (null when the record's own date has no year)
        public readonly DateSpan? Span;

        // Proposed from a text, not the record's own
        public readonly bool Proposed;

        // Where it came from: "its own", "its caption", "its name", "its credit"
        public readonly string From;

        public Depicts(string date, DateSpan? span, bool proposed, string from)
        {
            Date = date;
            Span = span;
            Proposed = proposed;
            From = from;
        }
    }

    // Depicts: the year a picture shows: a media record's own, else proposed from its caption, its name or its credit, in that
    // order. Lab origin: src/world/time-plan.js depictsOf.
    public static class DepictsRule
    {
        public const string FromOwn = "its own";
        public const string FromCaption = "its caption";
        public const string FromName = "its name";
        public const string FromCredit = "its credit";

        private static readonly Regex TodayWords = new Regex("\\btoday'?s?\\b", RegexOptions.IgnoreCase | RegexOptions.ECMAScript);
        private static readonly Regex YearWords = new Regex("(c\\.\\s*)?\\b(1[0-9]{3}|20[0-9]{2})s?\\b", RegexOptions.ECMAScript);

        // The year the record depicts, null when it says none (or there is no record)
        public static Depicts? Of(DepictsSource record, int nowYear)
        {
            if (record == null) return null;
            if (!string.IsNullOrEmpty(record.Depicts)) return new Depicts(record.Depicts, ParseDate.Read(record.Depicts, nowYear), false, FromOwn);
            var sources = new[] { (FromCaption, record.Caption), (FromName, record.Name), (FromCredit, record.Credit) };
            foreach (var (from, text) in sources)
            {
                if (TodayWords.IsMatch(text)) return new Depicts("today", ParseDate.Read("today", nowYear), true, from);
                var m = YearWords.Match(text);
                if (m.Success) return new Depicts(m.Value, ParseDate.Read(m.Value, nowYear), true, from);
            }
            return null;
        }
    }
}
