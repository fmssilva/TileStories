// The tour's records: stages, moments, intro lines, the saved place, the phases.
using System;
using System.Collections.Generic;

namespace TileStories.Guide
{
    // The tour's records: stages, moments, intro lines, the saved place, the phases.
    // A block kind's stage declaration (the block registry's `stage`: its default, the stages it allows, the stage it falls to)
    public sealed class StageDecl
    {
        public string Def = "balloon";
        public List<string> Allow = new List<string>();
        public string Fall = "";
    }

    // Where a step plays: the stage, where it came from (step | kind | default) and the stage it fell from ("" when none)
    public readonly struct TourStage
    {
        public readonly string Stage;
        public readonly string From;
        public readonly string Fell;

        public TourStage(string stage, string from, string fell)
        {
            Stage = stage;
            From = from;
            Fell = fell ?? "";
        }
    }

    // When a step's moment plays (its gesture, its On the wall): at the start, at the end, or at a word of this version's line;
    // Unset: "at a word" with no word tapped for this version (it plays at the start, and the Editor marks it)
    public readonly struct StepMoment
    {
        public readonly string At;
        public readonly int Word;
        public readonly bool Unset;

        public StepMoment(string at, int word, bool unset)
        {
            At = at;
            Word = word;
            Unset = unset;
        }
    }

    // What a step does to the wall's time as it begins: go to a Years stop, sweep home, or nothing
    public readonly struct TourTimeMove
    {
        public readonly string Stop;
        public readonly bool Home;

        public TourTimeMove(string stop, bool home)
        {
            Stop = stop ?? "";
            Home = home;
        }

        public bool Moves => Stop != "" || Home;
    }

    // The words a step that moves the time says first (a word key; WithDate: Expert's "We're in the 1580s" after it)
    public readonly struct TimeLead
    {
        public readonly string Key;
        public readonly bool WithDate;

        public TimeLead(string key, bool withDate)
        {
            Key = key ?? "";
            WithDate = withDate;
        }
    }

    // One intro line of a set, in one language: its word key, its place in the set, its text, whether a language names the place
    // ({point}), and its most words in any language (a line over the cap in one language is left out in all)
    public sealed class IntroLine
    {
        public string Key = "";
        public int Index;
        public string Text = "";
        public bool Names;
        public int MaxWords;
    }

    // The intro line picked for a step: its key, its place in the set, the words said (the name filled, or "this place"), NoName
    public sealed class IntroPick
    {
        public string Key = "";
        public int Index;
        public string Set = "";
        public string Text = "";
        public bool NoName;
    }

    // A tap on Previous: replay the sentence from its first word, or go back a step
    public enum PreviousAction
    {
        Replay,
        BackAStep,
    }

    public readonly struct PreviousTap
    {
        public readonly PreviousAction Action;
        public readonly int FromWord;
        public readonly double? TapAt;

        public PreviousTap(PreviousAction action, int fromWord, double? tapAt)
        {
            Action = action;
            FromWord = fromWord;
            TapAt = tapAt;
        }
    }

    // What a place keeps of a tour left before its end (the save slice "guide", key GuideRegistrations.TourPlaceKey(place)): the step
    // reached, the tour's source (written | card), the visit it was kept in, and when (ms since the epoch)
    [Serializable]
    public sealed class TourPlace
    {
        public string step = "";
        public string source = "";
        public string visit = "";
        public long t;
    }

    // Why a place's tour is offered as it is: nothing kept, a Stop in this visit (back to its step and sentence), a place kept in an
    // earlier visit (its step, with "Where we were" first), or a kept place no longer offered (forgotten, or the tour changed since)
    public enum TourOfferKind
    {
        None,
        ThisVisit,
        EarlierVisit,
        Expired,
        Changed,
    }

    // The one offer of a stopped tour ("Continue the tour (step N of M)" beside "Start again"): its kind, its step, its place among
    // the steps at rest (N of M, 1-based), the first word of the sentence a Stop left (this visit only; 0 otherwise)
    public readonly struct TourOffer
    {
        public readonly TourOfferKind Kind;
        public readonly string Step;
        public readonly int N, Of, Word;

        public TourOffer(TourOfferKind kind, string step, int n, int of, int word)
        {
            Kind = kind;
            Step = step ?? "";
            N = n;
            Of = of;
            Word = word;
        }

        // Continue is offered (this visit's Stop, or an earlier visit's place)
        public bool Offered => Kind == TourOfferKind.ThisVisit || Kind == TourOfferKind.EarlierVisit;
    }

    // Where a tour is as it plays (TourRunner): not started, a step's line being said or held, the beat between two steps, heard to
    // its end, or stopped by the visitor
    public enum TourPhase
    {
        Idle,
        Speaking,
        Paused,
        Between,
        Ended,
        Stopped,
    }

    // A step's line as the guide's voice says it: its words, their language, its voice recipe ("" normal, "secret")
    public readonly struct TourLine
    {
        public readonly string Text, Lang, Recipe;

        public TourLine(string text, string lang, string recipe = "")
        {
            Text = (text ?? "").Trim();
            Lang = lang ?? "";
            Recipe = recipe ?? "";
        }
    }
}
