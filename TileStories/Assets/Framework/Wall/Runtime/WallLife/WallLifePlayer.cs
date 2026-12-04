// Wall Life on one wall: its uses, the frame guard and the director, one step a frame
using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    // What the effect director reads in one frame (EffectDirector fills it from the scene; a test plants it)
    public sealed class WallLifeFrame
    {
        public double Now;
        public double Dt;

        // This frame's work time in ms (FrameTimingManager's CPU frame time; null: none, the guard holds)
        public double? FrameMs;

        public MotionResolved Motion;
        public ReducedTransition Reduced = ReducedTransition.Fade;
        public DeviceTierState Device = new DeviceTierState(DeviceTier.Mid, false);
        public ThermalWarning Thermal;
        public EffectPolicy Policy = new EffectPolicy();

        // A scene or the AR session takes the wall ("" = none; else why every use waits)
        public string Suspend = "";
        public string Told = "";
        public string Focus = "";
        public double FocusT0 = -1e9;
        public bool CardOpen;

        // The loops an open On-tap float's idle takes (OnTapIdleRule; 0 until On tap's host sets it)
        public int LoopsTaken;
    }

    // Wall Life on one wall (plain C#, testable with new; EffectDirector drives it each frame). It holds the wall's library (the seed,
    // then the wall's own looks: WallLifeLooks.Library), its uses (the wall's own, then each place's on_wall), the frame guard's state
    // and the director's memory. Each Step:
    //   - the frame guard steps on the frame's work time (EffectGuardRule; none: it holds);
    //   - every use becomes the director's LifeUse: the gate's form (M2's EffectGateRule) over the floor the guard and the heat put
    //     (DeviceTierRule.Floor from Full), the kind's form on this tier (Full, Still, Off: EffectPolicy.life_kinds, Lab L3f: it replaces
    //     the tier's starting form for Wall Life), a showcase still
    //     on a tier without one, in view (InView: the templates' answer; true without one), its When (the WallTime seam);
    //   - the loops in view are the policy's, at most the tier's (DeviceTierRule.LoopsCap), less what On tap's idle takes;
    //   - WallLifeDirector.Step answers each use's state.
    public sealed class WallLifePlayer
    {
        public const string GuardKind = "wall life";

        private readonly List<(EffectUse Use, string Place)> _uses = new List<(EffectUse, string)>();
        private List<EffectDefinition> _library = new List<EffectDefinition>(WallLifeLooks.Seed);
        private List<EffectLookFacts> _facts = WallLifeLooks.Seed.Select(WallLifeLookRule.Facts).ToList();
        private List<LifeUse> _lifeUses = new List<LifeUse>();

        public LifeDirectorState Director { get; } = new LifeDirectorState();
        public EffectGuardState Guard { get; private set; }

        // The floor this frame put on every Wall Life loop (null: none)
        public EffectForm? Floor { get; private set; }

        // The wall's cm per wall unit (an agent's path, the particles' span); 1 until the wall's plane says
        public double CmPerUnit = 1;

        // A use's When against the wall's time (WallTime's TimeTagRule.Fits, registered by WallTimeHost; null: every When fits)
        public Func<IReadOnlyList<TimeTag>, bool> WhenFits;

        // Why a use waits for the wall's time ("" = it does not; a use and its place's id, "" for the wall's own): its place not built
        // yet or gone, the zoom's still city (WallTime's PlacePresenceRule.LifeWait, registered by WallTimeHost; null: never)
        public Func<EffectUse, string, string> TimeWait;

        // Is a use's anchor on the phone's screen now (its template's answer; null: always)
        public Func<EffectUse, string, bool> InView;

        // The random draw of an occasional run's next start (a test plants its own)
        public Func<double> Random = () => UnityEngine.Random.value;

        public IReadOnlyList<EffectDefinition> Library => _library;
        public IReadOnlyList<(EffectUse Use, string Place)> Uses => _uses;
        public IReadOnlyList<LifeUse> LifeUses => _lifeUses;
        public List<LifeUseState> States { get; private set; } = new List<LifeUseState>();

        // Read a wall: its document (null: no Wall Life file: the seed's looks, no uses of its own) and its places' on_wall uses
        public void Use(WallLifeDocument document, IEnumerable<POIData> places)
        {
            _library = WallLifeLooks.Library(document?.looks);
            _facts = _library.Select(WallLifeLookRule.Facts).ToList();
            _uses.Clear();
            foreach (var u in document?.uses ?? new List<EffectUse>())
                if (u != null) _uses.Add((u, ""));
            foreach (var p in places ?? new POIData[0])
                foreach (var u in p?.on_wall ?? new List<EffectUse>())
                    if (u != null) _uses.Add((u, p.id ?? ""));
            Director.Reset();
            States = new List<LifeUseState>();
        }

        // A tour step's On the wall fires a use's moment (false: the wall has no such use)
        public bool Fire(string id, double now, string why = "") => WallLifeDirector.Fire(Director, _lifeUses.Count > 0 ? _lifeUses : BuildIds(), id, now, why);

        // One frame: the guard, every use's LifeUse, the director's answer
        public List<LifeUseState> Step(WallLifeFrame f)
        {
            var policy = f.Policy ?? new EffectPolicy();
            if (f.FrameMs.HasValue && f.FrameMs.Value > 0) Guard = EffectGuardRule.Step(Guard, f.FrameMs.Value, f.Dt, policy.guard);
            // - Wall Life's tier budget is its kinds' record (Full, Still, Off per tier, below), so its floor starts from Full: the
            //   guard and the heat still lower it
            Floor = DeviceTierRule.Floor(EffectForm.Full, EffectGuardRule.FormFor(GuardKind, Guard.Steps), f.Thermal);
            _lifeUses = new List<LifeUse>();
            foreach (var (use, place) in _uses)
            {
                var look = EffectResolver.Find(_facts, use.look);
                if (look == null || look.Kind != WallLifeLookRule.Kind) continue;
                var gate = EffectGateRule.Gate(look, f.Motion, f.Reduced, Floor);
                var lu = WallLifeLookRule.LifeUseOf(use, look, gate, place, 0, PathCm(use), SpanCm(use));
                string part = look.Knobs.TryGetValue("part", out var p) ? p : "";
                string tier = WallLifeLookRule.TierForm(policy.life_kinds, part, f.Device.Tier);
                lu.Still |= tier == WallLifeLookRule.TierStill || DeviceTierRule.ShowcaseStill(lu.Showcase, f.Device.Tier, policy.tiers);
                lu.TierOff = tier == WallLifeLookRule.TierOff ? "off on a " + f.Device.Tier.ToString().ToLowerInvariant() + " phone (its kind's budget)" : "";
                lu.InView = InView?.Invoke(use, place) ?? true;
                bool hasWhen = use.when != null && use.when.Count > 0;
                lu.WhenFits = !hasWhen || WhenFits == null || WhenFits(use.when);
                lu.WhenWords = hasWhen ? "a set time" : "";
                lu.TimeWait = TimeWait?.Invoke(use, place) ?? "";
                _lifeUses.Add(lu);
            }
            var ctx = new LifeContext
            {
                Now = f.Now, Suspend = f.Suspend ?? "", Told = f.Told ?? "", Spotlight = policy.tour == "dim" && !string.IsNullOrEmpty(f.Told),
                Focus = f.Focus ?? "", FocusT0 = f.FocusT0, CardOpen = f.CardOpen,
                Loops = DeviceTierRule.LoopsCap(f.Device, policy.loops, policy.tiers), LoopsTaken = f.LoopsTaken,
            };
            States = WallLifeDirector.Step(Director, _lifeUses, ctx, Random);
            return States;
        }

        // A use's look as it plays now, for its template (null: the library lacks it)
        public ResolvedEffect Resolve(EffectUse use, WallLifeFrame f) =>
            EffectResolver.Resolve(_facts, WallLifeLookRule.UseFacts(use, true), f.Motion, f.Reduced, 0, Floor);

        private List<LifeUse> BuildIds() => _uses.Select(x => new LifeUse { Id = x.Use.id ?? "" }).ToList();

        // An agent's path length in cm (its own path; 0: none)
        private double PathCm(EffectUse use)
        {
            var path = use.placement?.path;
            if (path == null || path.Count < 2) return 0;
            double len = 0;
            for (int i = 1; i < path.Count; i++) len += Math.Sqrt(Math.Pow(path[i].x - path[i - 1].x, 2) + Math.Pow(path[i].y - path[i - 1].y, 2));
            return len * CmPerUnit;
        }

        // What particles cross in cm: the use's box (kit decision 5: never the whole wall); 0 without a box (its section, M3k)
        private double SpanCm(EffectUse use)
        {
            var box = use.placement?.box;
            return box != null && box.Count == 4 ? Math.Abs(box[2] - box[0]) * CmPerUnit : 0;
        }
    }
}
