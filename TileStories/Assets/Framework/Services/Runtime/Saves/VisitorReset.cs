using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // New visitor: the one act that forgets the last visitor, for the researcher, the visitor's Settings and the Editor's Forget.
    //   1. the open session ends (`session end`, while the Yes still holds) and its file is closed;
    //   2. every slice New visitor clears is emptied in the visitor's store; the kept ones (packs, study) stay;
    //   3. a new anonymous id; the consent is asked again (its slice was cleared);
    //   4. Done is raised: a host that caches visitor state (an open card, the recent searches) lets go of it.
    // Never StaticState.ResetAll: that drops the wall's palettes under a running wall.
    public static class VisitorReset
    {
        // Raised once after a New visitor (StaticState resets its subscribers)
        public static event Action Done;

        // Forget the visitor; returns the slices cleared, in registration order
        public static IReadOnlyList<string> NewVisitor(SaveSliceRegistry slices) => NewVisitor(slices, DeviceStateStore.Current, AppMetrics.Session);

        // The same on a given store and session (the tests)
        public static IReadOnlyList<string> NewVisitor(SaveSliceRegistry slices, ICardStateStore store, StudySession session)
        {
            if (slices == null) throw new ArgumentNullException(nameof(slices));
            var plan = slices.Forget();
            if (plan.EndSessionFirst) session?.End(plan.EndWhy);
            var clear = new HashSet<string>(plan.Clear);
            foreach (string key in store.Keys.ToList())
            {
                var owner = slices.OwnerOf(key);
                if (owner != null && clear.Contains(owner.Id)) store.Remove(key);
            }
            session?.NewAnonymousId();
            Done?.Invoke();
            return plan.Clear;
        }

        // Back to a fresh domain (StaticState.ResetAll): no listeners
        public static void ResetStaticState() => Done = null;
    }
}
