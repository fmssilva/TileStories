using System.Collections.Generic;

namespace TileStories.Guide
{
    // Who answers a question now: the model, or the offline reading of the library (with why it is offline)
    public enum AskEngine
    {
        Model,
        Offline,
    }

    public readonly struct AskEngineChoice
    {
        public readonly AskEngine Engine;

        // Why the model does not answer ("" when it does): the note's code (ag_note_*) and the Editor's words
        public readonly string Why;

        public AskEngineChoice(AskEngine engine, string why)
        {
            Engine = engine;
            Why = why ?? "";
        }
    }

    // What the device knows when a question is asked (the host fills it; never the key itself, only whether one is stored)
    public sealed class AskDeviceFacts
    {
        public bool HasKey;
        public bool Online = true;
        public bool DevelopmentBuild;
        public TileStories.Services.ConsentAnswer Consent = TileStories.Services.ConsentAnswer.Unasked;
        public int AskedThisSession;
    }

    // A place on the wall in view, as the context names it
    public sealed class AskInView
    {
        public string Id = "";
        public string Name = "";
        public string Place = "";
        public string Year = "";
        public bool HasCard;
    }

    // Where the visitor is (the Lab's agContext): the screen, the place, the audience, the lens, the language; on the wall, the
    // places in view, the one in the middle and the wall
    public sealed class AskContext
    {
        public bool OnWall;
        public string Screen = "";
        public string Point = "";
        public string Audience = "";
        public string Lens = "";
        public string Language = "";
        public List<AskInView> InView = new List<AskInView>();
        public string Middle = "";
        public string Wall = "";
    }

    // One passage of the place's library (the Lab's corpus entries: a block or a story page): its id ("b:<block>", "r:<row>"), its
    // title, its words
    public sealed class AskDoc
    {
        public string Id = "";
        public string Title = "";
        public string Text = "";
    }

    // One tool as sent to the model (its JSON schema as text, built by the host from the ids in view) and its policy
    public sealed class AskToolSpec
    {
        public string Name = "";
        public string Description = "";
        public string InputSchemaJson = "{}";
        public string Policy = "auto";
    }

    // One request to the model, shaped: no key, no headers, no network (the transport adds the key from the device's secure storage)
    public sealed class AskRequest
    {
        public string Model = "";
        public int MaxTokens;
        public string Effort = "low";
        public string System = "";
        public string UserText = "";
        public bool AttachPhoto;
        public List<AskToolSpec> Tools = new List<AskToolSpec>();

        // The last model step: the tools stay declared but none may be called (tool_choice none), so the model answers in words
        public bool ToolChoiceNone;
    }

    // How a model step ended, as the transport reports it (an HTTP status, a timeout, a cancel, a refusal, the session's cap)
    public enum AskFailure
    {
        None,
        Cap,
        NoKey,
        Offline,
        NoConsent,
        Timeout,
        Cancelled,
        RateLimited,
        Http,
        Refusal,
    }

    // A tool call the model made: offered as a button (Suggest / Confirm), run (Auto, read only), or refused with an error for the model
    public enum ToolCallOutcome
    {
        Run,
        Offer,
        Error,
    }

    public readonly struct ToolCallDecision
    {
        public readonly ToolCallOutcome Outcome;
        public readonly bool Confirm;

        // The text returned to the model ("Error: unknown id x"; "Offered to the visitor as a button..."; "" when run)
        public readonly string Reply;

        public ToolCallDecision(ToolCallOutcome outcome, bool confirm, string reply)
        {
            Outcome = outcome;
            Confirm = confirm;
            Reply = reply ?? "";
        }
    }

    // An answer cleaned: the text with its citations taken out, the ids cited (real ones only), and its source label
    public sealed class AskCleaned
    {
        public string Text = "";
        public List<string> Cites = new List<string>();

        // "library" (it cites), "general" (general knowledge allowed, nothing cited), "" (neither)
        public string Source = "";
    }

    // The game on screen as Ask reads it (the Lab's gaGame): its kind (quiz | kc | guess | poll | breather | find | word), the
    // question, the choices, the right one, Guess the year's year and range, its own hint, answered, and its hint ladder's memory
    public sealed class AskGame
    {
        public string Kind = "quiz";
        public string Question = "";
        public List<string> Choices = new List<string>();
        public int Right = -1;
        public double Year = double.NaN;
        public double From;
        public double To;
        public string Hint = "";
        public bool Answered;

        // The ladder: the steps taken, the choice faded out (-1 none), Guess the year's narrowed band
        public int StepsTaken;
        public int Out = -1;
        public double? BandFrom;
        public double? BandTo;
    }

    // Whether a question is about the game on screen (the Lab's gaAbout): about, the shared stems, how many are a choice's, its
    // content words, and whether it asks for the answer itself (answer, hint, clue)
    public sealed class GameAbout
    {
        public bool About;
        public List<string> Shared = new List<string>();
        public int FromChoices;
        public int Words;
        public bool AsksForIt;
    }

    // Guess the year's narrowed band: the half that holds the answer, its edge a round year, and before / after
    public readonly struct YearBand
    {
        public readonly double From;
        public readonly double To;
        public readonly string Word;
        public readonly double At;

        public YearBand(double from, double to, string word, double at)
        {
            From = from;
            To = to;
            Word = word;
            At = at;
        }
    }
}
