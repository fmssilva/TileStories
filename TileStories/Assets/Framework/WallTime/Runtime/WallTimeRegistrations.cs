using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.WallTime
{
    // WallTime's registrations: its document families, the wall's time (one file, read into WallTimeDefinition) and its eras (eras.json,
    // read into ErasDocument), its study events and
    // what it shows unasked. AppShell's AppDocumentFamilies.Build, AppMetricEvents.Build and AppUnprompted.Build call Register;
    // WallTimeHost reads the record through WallSession.Documents and writes the events (TimeEvents).
    public static class WallTimeRegistrations
    {
        // The wall's time: Apps/<Wall>/Data/time.json
        public static readonly WallDocumentFamily<WallTimeDefinition> Time =
            new WallDocumentFamily<WallTimeDefinition>("time", "time.json", 2, "WallTime", WallDocumentScope.Wall);

        // The wall's eras: Apps/<Wall>/Data/eras.json (a missing file = no eras)
        public static readonly WallDocumentFamily<ErasDocument> Eras =
            new WallDocumentFamily<ErasDocument>("eras", "eras.json", 1, "WallTime", WallDocumentScope.Wall);

        // Register WallTime's families
        public static void Register(WallDocumentFamilyRegistry families)
        {
            families.Add(Time);
            families.Add(Eras);
        }

        // time moved; time travel played (_6.0 section 4.6, M4)
        public static void Register(MetricEventList events) =>
            events.Register(new MetricEventDecl(TimeEvents.Feature, new[] { TimeEvents.Change, TimeEvents.Travel, TimeEvents.TravelEnd }, "M4",
                EventListV1.TimeFields, "WallTime"));

        // What the wall's time shows unasked (App > 1.5 > What plays at once > Unprompted things; the Lab's unpromptedDef records in
        // world/time-day.js and world/time-wall.js): the offer of a time of day or a date (TimeOfferRule.Due) and the city grows remark
        // (the Lab's TimeWallRule: Unity's PlacePresenceRule holds its rules); the values are the Lab's records; their views are skin,
        // built later
        public static void Register(UnpromptedRegistry things)
        {
            things.Register(new UnpromptedDecl(OfferId, UnpromptedClass.Offer, UnpromptedPace.Offer, 20,
                "A time of day or date offer (dusk, 1 November)", "exp.stories", "TimeOfferRule", OfferKind.Ambient, holdsWhileDrawn: true));
            things.Register(new UnpromptedDecl(GrowsId, UnpromptedClass.Remark, UnpromptedPace.Once, 10,
                "The city grows; the first lost place (once)", "exp.stories", "TimeWallRule", once: true));
        }

        // The unprompted records' ids
        public const string OfferId = "time.offer", GrowsId = "time.grows";
    }
}
