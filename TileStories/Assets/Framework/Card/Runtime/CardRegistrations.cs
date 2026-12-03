using TileStories.Services;

namespace TileStories.Card
{
    // The card's registrations: its save slice and its metric events.
    // The composition root calls each Register (AppSaveSlices.Build, AppMetricEvents.Build); CompositionRootGuardTests holds that.
    public static class CardRegistrations
    {
        private const string Owner = "Card";

        // card: what the visitor did on the cards (CardLocalState's keys), cleared by New visitor
        public static void Register(SaveSliceRegistry slices) =>
            slices.Register(new SaveSliceDecl("card", Owner, new[] { CardLocalState.KeyPrefix }, block: "M2a"));

        // Learn more links without a network (App > 1.5 > Without a network; the Lab's offlineFormDef record)
        public static void Register(OfflineFormRegistry forms) =>
            forms.Define(new OfflineForm("links", "Learn more links", Owner, new[] { "card" }, slow: "Open, slowly", offline: "Open when the network is back"));

        // card open and close (PoiCardHost)
        public static void Register(MetricEventList events) =>
            events.Register(new MetricEventDecl("card", new[] { "open", "close" }, "M2a",
                "what = the place's id; close: ms = the dwell, n = the blocks the visitor had in view", Owner));
    }
}
