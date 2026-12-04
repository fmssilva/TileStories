// Wall Life's director: which uses play, when and how long
using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Wall
{
    // The Wall Life director (the Lab's src/world/wall-life.js lifeStates, lifeFire; Unity: EffectDirector, the policy at run time;
    // Editor rows app.policy.what-plays-at-once and places.the-wall.on-the-wall.its-media-here). Pure: every input is an argument, the
    // memory is LifeDirectorState, the random draw is injected. Each frame it says, for every use, whether it plays, its envelope and
    // run, whether it waits for a slot and why it is paused:
    //   - a kind Off on the phone's tier is left out (Lab L3f);
    //   - a scene takes the wall: every use waits;
    //   - a use's When (WallTime) must fit the wall's time; outside it, it waits and plays again from its start when the time comes back;
    //   - a place's uses follow its presence through time (not built yet, gone);
    //   - a cue's moment (a tour step) plays one run when fired, in the showcase slot, one at a time; a fire not played within 8 s is
    //     dropped;
    //   - the told place's spotlight: the loops outside it pause, at most one quiet loop plays inside it;
    //   - App policy: at most `Loops` loops play at once (running runs keep their slot, then the loops in order, then a due run in a
    //     free slot); while an occasional run is in view the continuous loops leave it one slot; one showcase at a time;
    //   - Calm and Reduce Motion's still: an occasional run and a guest hide, a loop shows its still frame, a repaint and a hinged
    //     piece their end at once.
    // Not here: a moment's own parts playing together (the Lab's LIFE.show, round P10.8): the Stories domain's moments (M4-M7).
    public static class WallLifeDirector
    {
        // A fire not played within this many seconds (its step moved on) is dropped (the Lab's LIFE_FIRE_TTL)
        public const double FireTtlS = 8;

        // A tour step fires a use's moment (Lab lifeFire). False for a use the wall lacks
        public static bool Fire(LifeDirectorState state, IReadOnlyList<LifeUse> uses, string id, double now, string why = "")
        {
            if (uses == null || !uses.Any(u => u.Id == id)) return false;
            state.Fires[id] = new LifeFire { At = now, Why = why ?? "" };
            return true;
        }

        public static List<LifeUseState> Step(LifeDirectorState state, IReadOnlyList<LifeUse> uses, LifeContext ctx, Func<double> random)
        {
            double now = ctx.Now;
            int loops = 0, inside = 0;
            var all = new List<(LifeUse U, LifeRun R, LifeUseState S)>();
            foreach (var u in uses ?? new List<LifeUse>())
            {
                if (!state.Runs.TryGetValue(u.Id, out var r)) state.Runs[u.Id] = r = new LifeRun();
                var st = new LifeUseState
                {
                    Id = u.Id, Trigger = u.Trigger, Showcase = u.Showcase, Still = u.Still, On = u.InView && now >= u.StartS,
                };
                all.Add((u, r, st));
                if (!string.IsNullOrEmpty(u.TierOff))
                {
                    st.On = false;
                    st.Paused = u.TierOff;
                    continue;
                }
                if (!string.IsNullOrEmpty(ctx.Suspend))
                {
                    st.On = false;
                    st.Paused = ctx.Suspend;
                    continue;
                }
                if (!u.WhenFits)
                {
                    st.On = false;
                    st.Paused = "its When (" + u.WhenWords + ")";
                    r.RunStart = -1;
                    r.OpenT = -1e9;
                    continue;
                }
                if (!string.IsNullOrEmpty(u.TimeWait))
                {
                    st.On = false;
                    st.Paused = u.TimeWait;
                    r.RunStart = -1;
                    r.OpenT = -1e9;
                    continue;
                }
                if (u.Trigger == LifeTrigger.Cue)
                {
                    st.On = true;
                    double rl = u.RunS;
                    if (state.Fires.TryGetValue(u.Id, out var f) && now - f.At > FireTtlS)
                    {
                        state.Fires.Remove(u.Id);
                        f = null;
                    }
                    if (f != null)
                    {
                        if (now < state.ShowUntil)
                        {
                            st.Waiting = true;
                            continue;
                        }
                        r.RunStart = now;
                        state.ShowUntil = now + rl;
                        r.Why = f.Why;
                        state.Fires.Remove(u.Id);
                    }
                    // a fired transition opens over its own time and closes at its run's end (a repaint's wipe, a hinged piece's swing)
                    if (now - r.RunStart <= rl)
                    {
                        double tq = now - r.RunStart, rp = u.WipeS > 0 ? u.WipeS : u.DurS;
                        st.Run = Clamp01(tq / rl);
                        st.Env = rp > 0 ? Math.Max(0, Math.Min(1, Math.Min(tq / rp, (rl - tq) / Math.Min(rp, 0.6)))) : 1;
                        st.T = tq;
                    }
                    continue;
                }
                if (ctx.Spotlight && !string.IsNullOrEmpty(ctx.Told) && u.Trigger != LifeTrigger.Focus)
                {
                    if (u.Place != ctx.Told)
                    {
                        st.On = false;
                        st.Paused = "outside the told place";
                        continue;
                    }
                    if (!u.Showcase && ++inside > 1)
                    {
                        st.On = false;
                        st.Paused = "one loop inside the told place";
                        continue;
                    }
                }
                if (!st.On || u.Still || u.Trigger != LifeTrigger.Every) continue;
                if (now - r.RunStart <= u.RunS)
                {
                    loops++;
                    st.Run = Clamp01((now - r.RunStart) / u.RunS);
                    st.Env = 1;
                    st.T = now - r.RunStart;
                }
            }
            // the continuous loops leave one slot to the wall's occasional runs (the birds, a guest) while any is in view: always-on hosts
            // would otherwise hold every slot and the occasional ones would never play
            // an open On-tap float's idle takes its slot first (LoopsTaken)
            int loopCap = ctx.Loops - (ctx.Loops > 1 && all.Any(x => x.S.On && !x.S.Still && x.U.Trigger == LifeTrigger.Every) ? 1 : 0) - ctx.LoopsTaken;
            var due = new List<(LifeUse U, LifeRun R, LifeUseState S)>();
            foreach (var x in all)
            {
                var (u, r, st) = x;
                if (!st.On || u.Trigger == LifeTrigger.Cue) continue;
                if (u.Trigger == LifeTrigger.Stand)
                {
                    st.Env = 1;
                    continue;
                }
                if (u.Still)
                {
                    if (u.Trigger != LifeTrigger.Every) st.Env = 1;
                    continue;
                }
                if (u.Trigger == LifeTrigger.Loop)
                {
                    if (loops >= loopCap)
                    {
                        st.Waiting = true;
                        continue;
                    }
                    loops++;
                    st.Env = Math.Min(1, (now - u.StartS) / 0.5);
                    st.Run = ((now - u.StartS) / u.RunS) % 1;
                    st.T = now - u.StartS;
                    continue;
                }
                if (u.Trigger == LifeTrigger.Reveal)
                {
                    double d = u.WipeS;
                    if (r.RunStart < 0)
                    {
                        if (u.Showcase && now < state.ShowUntil)
                        {
                            st.Waiting = true;
                            continue;
                        }
                        r.RunStart = now;
                        if (u.Showcase) state.ShowUntil = now + d;
                    }
                    st.Env = d > 0 ? Math.Min(1, (now - r.RunStart) / d) : 1;
                    st.T = now - r.RunStart;
                    continue;
                }
                if (u.Trigger == LifeTrigger.Focus)
                {
                    double dd = u.DurS;
                    bool isF = !string.IsNullOrEmpty(u.Place) && ctx.Focus == u.Place;
                    if (isF && r.OpenT < ctx.FocusT0)
                    {
                        if (u.Showcase && now < state.ShowUntil)
                        {
                            st.Waiting = true;
                            continue;
                        }
                        r.OpenT = now;
                        r.RunStart = now;
                        if (u.Showcase) state.ShowUntil = now + dd;
                    }
                    if (!isF && r.OpenT > r.CloseT && u.CloseOnUnfocus) r.CloseT = now;
                    bool open = r.OpenT > r.CloseT;
                    st.Env = r.OpenT < 0 ? 0 : dd > 0 ? (open ? Ease((now - r.OpenT) / dd) : 1 - Ease((now - r.CloseT) / dd)) : (open ? 1 : 0);
                    st.T = now - r.OpenT;
                    continue;
                }
                if (st.Run < 0) due.Add(x);
            }
            // every N-M s: a due run starts in a free slot (a guest that hides on a card waits while one is open)
            foreach (var (u, r, st) in due)
            {
                if (r.Next < 0) r.Next = u.StartS + Rand(random, 0.5, 2);
                if (now < r.Next) continue;
                if (u.HideOnCard && ctx.CardOpen)
                {
                    r.Next = now + 1.2;
                    continue;
                }
                if (loops >= ctx.Loops)
                {
                    st.Waiting = true;
                    continue;
                }
                loops++;
                r.RunStart = now;
                r.Next = now + u.RunS + Rand(random, u.EveryMinS, u.EveryMaxS);
                st.Run = 0;
                st.Env = 1;
                st.T = 0;
            }
            return all.Select(x => x.S).ToList();
        }

        // How many loops take a slot now (App policy's count, as test11w [life] samples lifeNow): a use that is not a showcase and runs,
        // or a loop that shows
        public static int Playing(IEnumerable<LifeUseState> states) =>
            states.Count(s => s.Loop && (s.Run >= 0 || (s.Trigger == LifeTrigger.Loop && s.Env > 0)));

        private static double Rand(Func<double> random, double a, double b) => a + (random?.Invoke() ?? 0.5) * Math.Max(0, b - a);
        private static double Clamp01(double v) => v < 0 ? 0 : v > 1 ? 1 : v;
        private static double Ease(double v) => 1 - Math.Pow(1 - Clamp01(v), 3);
    }
}
