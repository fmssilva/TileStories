using TileStories.Data;

namespace TileStories.Feedback
{
    // When the visit's opinion is due: a real end, once a visit, never in study mode.
    //   - App > 1.7 > Ask for an opinion: at a tour's or a route's end (FeedbackAsk.Any, the default) | at a route's end only | never.
    //   - Once a visit: an opinion asked already is not asked again.
    //   - Study mode: never at a tour's end; a study visit ends only by the researcher's End the visit (later the visitor's Finish),
    //     whose surveys hold the opinion in their order.
    //   - A real end only: a tour stopped or paused is no end (TourRunner raises Ended only for the last step heard).
    // Pure (the Lab's fbOpDue). The asking itself is AppShell's AppFeedbackHost.
    public static class OpinionAskRule
    {
        // Is the opinion due at this end? tourEnd: a tour's real end; routeEnd: a route's
        public static bool Due(string ask, bool studyOn, bool askedAlready, bool tourEnd, bool routeEnd)
        {
            if (studyOn || askedAlready || ask == FeedbackAsk.Never) return false;
            return ask == FeedbackAsk.Route ? routeEnd : tourEnd || routeEnd;
        }
    }
}
