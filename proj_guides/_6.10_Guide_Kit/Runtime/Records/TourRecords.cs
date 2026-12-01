using System.Collections.Generic;

namespace TileStories.Guide
{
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
}
