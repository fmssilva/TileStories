// The frame guard: loops drop a form over budget and come back
using System;
using System.Collections.Generic;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    // The frame guard, the effects' live budget (the Lab's core/effects.js frameGuardStep, effectGuardForm, EFFECT_GUARD_ORDER, round
    // L2b; Unity EffectDirector, M3; Editor 1.2.5 Frame guard; numbers EffectPolicy.guard). While the frame time stays over budget_ms for
    // over_s, the loops in view drop one form (Full -> Calm -> Still), one step at a time round-robin from the lowest priority (Wall Life,
    // then the markers' effects, then an open float's idle); after back_s under budget they all come back at once. At most two steps per
    // kind (6). The floor FormFor gives is the gate's floor (M2's EffectGateRule.Gate(look, motion, reduced, floor)).
    public static class EffectGuardRule
    {
        // The kinds of loop it quiets, lowest priority first
        public static readonly IReadOnlyList<string> Order = new[] { "wall life", "marker effect", "idle" };

        public static int MaxSteps => Order.Count * 2;

        // One tick: frameMs this frame's time, dt the seconds since the last tick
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

        // The floor the guard puts on a kind of loop after steps drops (null: none): Calm after its first turn, Still after its second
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
