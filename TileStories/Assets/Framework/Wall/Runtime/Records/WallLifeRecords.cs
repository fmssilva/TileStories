// Wall Life records: a use's state, the director's context and answers
using System.Collections.Generic;

namespace TileStories.Wall
{
    // How a Wall Life use plays (the Lab's lifeTrigger): a cue's moment (a tour step, a guide line, In a moment: only when fired), on
    // focus (a hinged piece opens on its place's tap), once at the reveal (a repaint), a loop (a flat animation, a video, a flow), a
    // standing use (depth layers, a sound, a glow: there while in view, no loop slot), or every N-M s (an agent, particles, a guest)
    public enum LifeTrigger
    {
        Cue,
        Focus,
        Reveal,
        Loop,
        Stand,
        Every,
    }

    // A knob's type in a kind's declaration (one generic Editor row reads it: a slider, a word list, a switch, a colour)
    public enum KnobType
    {
        Number,
        Word,
        Switch,
        Colour,
    }

    // A kind's knob, declared once (M2 decision 7): its key, its word (the Editor's label), its type and a number's range and step
    // (the Lab's EFFECT_LABELS and src/editor/looks.js LOOKS_RANGE), and the templates (parts) that read it ("" = every part)
    public sealed class LookKnob
    {
        public readonly string Key;
        public readonly string Word;
        public readonly KnobType Type;
        public readonly double Min;
        public readonly double Max;
        public readonly double Step;
        public readonly IReadOnlyList<string> Parts;

        public LookKnob(string key, string word, KnobType type, double min = 0, double max = 0, double step = 0, params string[] parts)
        {
            Key = key;
            Word = word;
            Type = type;
            Min = min;
            Max = max;
            Step = step;
            Parts = parts ?? new string[0];
        }
    }

    // What the director reads of one use this frame (the host fills it from the use, its resolved look and the wall's state; the Lab
    // reads them inside lifeStates). Times in seconds on the director's clock.
    public sealed class LifeUse
    {
        public string Id = "";

        // Its place ("" = the wall's own use)
        public string Place = "";

        public LifeTrigger Trigger = LifeTrigger.Every;

        // Its look is a transition (a repaint, a piece that opens): a showcase, one at a time (WallLifeTriggerRule.Showcase)
        public bool Showcase;

        // The gate's form is Still (M2's EffectGateRule: Calm stills every loop, Reduce Motion stills most)
        public bool Still;

        // One run's length (WallLifeTriggerRule.RunS)
        public double RunS = 2;

        // When it may start: its place's reveal plus its look's delay_s
        public double StartS;

        // Its anchor is on the phone's screen now (a wall's use with no anchor: always)
        public bool InView = true;

        // Its When fits the wall's time now (WallTime's TimeTagRule.Fits through the host; true with no When), and the When's words
        public bool WhenFits = true;
        public string WhenWords = "";

        // Why it waits for its place's time ("" = it does not): its place not built yet, or gone (the Lab's life.timeWait answer)
        public string TimeWait = "";

        // Why its kind is left out on this phone ("" = it is not): Off on its tier (the kind's record, Lab L3f lifeTierForm)
        public string TierOff = "";

        // Its look's knobs the director reads
        public double EveryMinS;
        public double EveryMaxS;
        public bool HideOnCard;
        public double WipeS;
        public double DurS;
        public bool CloseOnUnfocus = true;
    }

    // The wall's state this frame (the Lab's WORLD and ui reads inside lifeStates)
    public sealed class LifeContext
    {
        public double Now;

        // A scene takes the wall: every use waits ("" = none; else the scene's name, its paused reason)
        public string Suspend = "";

        // The place a tour tells, and whether the policy dims the rest (EffectPolicy.tour "dim": the spotlight)
        public string Told = "";
        public bool Spotlight;

        // The place On tap focuses and when it was focused
        public string Focus = "";
        public double FocusT0 = -1e9;

        // A card or an On-tap look is open (a guest that hides on a card waits)
        public bool CardOpen;

        public int Loops = 3;

        // The loops in view something else takes from the policy's (an open On-tap float's idle: OnTapIdleRule, TapIdle.Loops; the
        // Lab's effects.loopsTaken)
        public int LoopsTaken;
    }

    // The director's memory of one use (the Lab's LIFE.run[id])
    public sealed class LifeRun
    {
        public double Next = -1;
        public double RunStart = -1e9;
        public double OpenT = -1e9;
        public double CloseT = -1e9;
        public string Why = "";
    }

    // A fire waiting to play (the Lab's LIFE.fire[id]: a tour step's moment)
    public sealed class LifeFire
    {
        public double At;
        public string Why = "";
    }

    // The director's memory (the Lab's LIFE: run, showUntil, fire)
    public sealed class LifeDirectorState
    {
        public readonly Dictionary<string, LifeRun> Runs = new Dictionary<string, LifeRun>();
        public readonly Dictionary<string, LifeFire> Fires = new Dictionary<string, LifeFire>();
        public double ShowUntil = -1e9;

        // Forget every run (a wall reloaded, the Lab's lifeReset)
        public void Reset()
        {
            Runs.Clear();
            Fires.Clear();
            ShowUntil = -1e9;
        }
    }

    // One use's state now (the Lab's lifeStates entry, lifeNow's data): its envelope 0..1, its run 0..1 (-1 = none), seconds into it,
    // whether it shows its still, whether it waits for a slot, whether it is on, and why it is paused ("" = it is not)
    public sealed class LifeUseState
    {
        public string Id = "";
        public LifeTrigger Trigger;
        public bool Showcase;
        public double Env;
        public double Run = -1;
        public double T;
        public bool Still;
        public bool Waiting;
        public bool On;
        public string Paused = "";

        // A loop for App policy's count (every use but a showcase), as the Lab's lifeNow().loop
        public bool Loop => !Showcase;
    }
}
