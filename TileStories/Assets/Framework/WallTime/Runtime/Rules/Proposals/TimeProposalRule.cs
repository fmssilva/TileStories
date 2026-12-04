using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TileStories.Services;
using TileStories.Data;

namespace TileStories.WallTime
{
    // A stop the wall's content implies that the axis lacks (Lab timeProposals's entries {id, date, name, from, src, why})
    public sealed class TimeProposal
    {
        // "p" + its year ("p1590"): the id the author hides it by
        public string Id { get; }
        public string Date { get; }
        public List<ScopeCell> Name { get; }

        // "built", "timeline" or "media", and the id of what proposed it
        public string From { get; }
        public string Src { get; }

        // The Editor's words for why ("Built", "a Timeline block", "what the picture depicts")
        public string Why { get; }

        public TimeProposal(string id, string date, List<ScopeCell> name, string from, string src, string why)
        {
            Id = id;
            Date = date;
            Name = name;
            From = from;
            Src = src;
            Why = why;
        }
    }

    // A place as the proposals read it: its id, its name and its Built years
    public readonly struct ProposalPlace
    {
        public readonly string Id;
        public readonly List<ScopeCell> Name;
        public readonly IReadOnlyList<int> BuiltYears;

        public ProposalPlace(string id, List<ScopeCell> name, IReadOnlyList<int> builtYears)
        {
            Id = id;
            Name = name;
            BuiltYears = builtYears ?? new List<int>();
        }
    }

    // A Timeline block's event as the proposals read it: its date, its text and where it is
    public readonly struct ProposalEvent
    {
        public readonly string Date;
        public readonly List<ScopeCell> Text;
        public readonly string Src;

        public ProposalEvent(string date, List<ScopeCell> text, string src)
        {
            Date = date;
            Text = text;
            Src = src ?? "";
        }
    }

    // The Automatic proposals (3.1 > Time): stops the wall's content implies that the axis lacks, and their acceptance. Lab
    // origin: src/world/time-plan.js timeProposals, timeAccept.
    public static class TimeProposalRule
    {
        public const string FromBuilt = "built";
        public const string FromTimeline = "timeline";
        public const string FromMedia = "media";
        public const string MediaKindPicture = "picture";

        // The proposals from the places' Built years, the Timeline blocks' events and the pictures' Depicts, in time order. A date
        // within TimeFixedRules.NearYears of a stop (or inside its span; a recent one for Today) is that stop's; one proposal a
        // year; the hidden ones left out. languages: the wall's languages (a picture's name is its proposal's name in each)
        public static List<TimeProposal> Proposals(TimeRule time, TimeAxisDefinition axis, IReadOnlyList<ProposalPlace> places,
            IReadOnlyList<ProposalEvent> events, IReadOnlyList<DepictsSource> media, IReadOnlyList<string> languages)
        {
            var output = new List<TimeProposal>();
            if (axis == null) return output;
            var hidden = time.Definition.hidden ?? new List<string>();
            var seen = new HashSet<string>();

            bool Near(double y) =>
                TimeRule.StopsOf(axis).Any(s =>
                {
                    var d = time.Date(s.date);
                    if (d == null) return false;
                    var span = d.Value;
                    return span.Now ? y >= span.Y - TimeFixedRules.RecentYears
                        : (y >= span.Lo && y <= span.Hi) || Math.Abs(y - span.Y) <= TimeFixedRules.NearYears;
                })
                || output.Any(p => Math.Abs(time.Date(p.Date).Value.Y - y) <= TimeFixedRules.NearYears);

            void Add(string date, List<ScopeCell> name, string from, string src, string why)
            {
                var d = time.Date(date);
                if (d == null || d.Value.Now) return;
                string id = "p" + TimeMath.NumberText(TimeMath.RoundHalfUp(d.Value.Y));
                if (seen.Contains(id) || hidden.Contains(id) || Near(d.Value.Y)) return;
                seen.Add(id);
                output.Add(new TimeProposal(id, date, name, from, src, why));
            }

            foreach (var place in places ?? new List<ProposalPlace>())
                foreach (int y in place.BuiltYears)
                    Add(y.ToString(CultureInfo.InvariantCulture), place.Name, FromBuilt, place.Id, "Built");
            foreach (var e in events ?? new List<ProposalEvent>())
                Add(e.Date, e.Text, FromTimeline, e.Src, "a Timeline block");
            foreach (var record in media ?? new List<DepictsSource>())
            {
                var d = DepictsRule.Of(record, time.NowYear);
                if (d != null && record.Kind == MediaKindPicture)
                    Add(d.Value.Date, (languages ?? new List<string>()).Select(l => new ScopeCell { key = l, value = record.Name }).ToList(), FromMedia, record.Id, "what the picture depicts");
            }
            // OrderBy is stable, as the Lab's sort is
            return output.OrderBy(p => time.Date(p.Date).Value.Y).ToList();
        }

        // A proposal accepted: a new stop of importance 3 (Expert's) in the axis's time order; returns its id (Lab timeAccept). The
        // Editor calls it inside its undo step. Its name is the proposal's words in every audience's cell (audiences: the app's; none
        // given: Expert and Fun)
        public static string Accept(TimeRule time, TimeAxisDefinition axis, TimeProposal proposal, IReadOnlyList<string> audiences = null)
        {
            audiences ??= new[] { TimeFixedRules.AudienceExpert, TimeFixedRules.AudienceFun };
            double y = time.Date(proposal.Date).Value.Y;
            string id = "y" + TimeMath.NumberText(TimeMath.RoundHalfUp(y));
            var stop = new TimeStop { id = id, date = proposal.Date, name = TimeWords.AsName(proposal.Name, audiences), imp = 3, from = proposal.From + ":" + proposal.Src };
            int at = axis.stops.Count(s =>
            {
                var d = time.Date(s.date);
                return d != null && d.Value.Y < y;
            });
            axis.stops.Insert(at, stop);
            return id;
        }
    }
}
