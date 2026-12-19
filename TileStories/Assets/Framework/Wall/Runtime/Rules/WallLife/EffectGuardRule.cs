// The frame guard: loops drop a form over budget and come back
using System;
using System.Collections.Generic;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    public static class EffectGuardRule
    {
        public static readonly IReadOnlyList<string> Order = new[] { "wall life", "marker effect", "idle" };

        public static int MaxSteps => Order.Count * 2;

        public static EffectGuardState Step(EffectGuardState st, double frameMs, double dt, EffectGuardPolicy policy)
        {
            policy = policy ?? new EffectGuardPolicy();
            int steps = st.Steps;
            double over = st.OverS, under = st.UnderS;
            if (frameMs > policy.budget_ms)
            {
                under = 0;
                over += dt;
                if (over >= policy.over_s && steps < MaxSteps)
                {
                    steps++;
                    over = 0;
                }
            }
            else
            {
                over = 0;
                under += dt;
                if (under >= policy.back_s)
                {
                    steps = 0;
                    under = 0;
                }
            }
            return new EffectGuardState(steps, over, under);
        }

        public static EffectForm? FormFor(string kind, int steps)
        {
            int r = -1;
            for (int i = 0; i < Order.Count; i++)
                if (Order[i] == kind) r = i;
            if (r < 0 || steps <= 0) return null;
            int n = Order.Count, d = steps / n + (r < steps % n ? 1 : 0);
            return d >= 2 ? EffectForm.Still : d == 1 ? EffectForm.Calm : (EffectForm?)null;
        }
    }
}
