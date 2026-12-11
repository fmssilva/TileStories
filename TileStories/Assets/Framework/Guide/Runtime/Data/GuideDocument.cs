using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Data
{
    // guide.json (Editor tab 7, "Guide"; GuideConfig): the guide's own settings, never a value keyed by a place (a place's tour is
    // places/<id>.json's `tour`, GuideScript). Only the parts the kit's rules read are typed here; the mascot's look, the gestures and
    // the ladder (7.1.1, 7.1.5, 7.1.6) stay with their own block. Never a key: Ask's key is the device's secure storage
    // (Services.SecretNames.AskApiKey), pasted once in a development build (_6.0 section 9).
    // Lab origin: D.guide (src/guide/tour.js, autotour.js, game-ask.js), D.guide.voice (src/services/voice.js), D.agent
    // (src/agent/agent.js), D.wall.offers.often (src/world/suggest-moments.js), D.wall.routeRules.ambient (src/world/route-ambient.js).
    // Inert: JsonUtility reads it; the rules are in TileStories.Guide (and Services for the pace). It is WallConfigData.guide, one
    // family of the wall's data (WallDataFileMap), so guide.json's header (format, version) is the file's own, never a field here.
    [Serializable]
    public class GuideDocument
    {
        public GuideVoiceSettings voice = new GuideVoiceSettings();
        public SpeechSettings speech = new SpeechSettings();
        public TourSettings tour = new TourSettings();
        public FocusSettings focus = new FocusSettings();
        public OfferSettings offers = new OfferSettings();
        public AskSettings ask = new AskSettings();
        public GameAskSettings game_ask = new GameAskSettings();
        public MascotSettings mascot = new MascotSettings();
        // 7.1 The mascot > In the world: Azu as the world container's client on the wall (U-DC21)
        public AzuSettings azu = new AzuSettings();

        // Azu's intro lines per set (7.2 > Tour from the card > What each block says > Azu's intro lines): the word keys in force, in
        // order (the words themselves are content words, at_in_<set>_<n>, in the words table)
        public List<IntroSet> intro_sets = new List<IntroSet>();
    }

    // 7.1.2 Voice and guide (guide.the-mascot.voice-and-guide). Lab D.guide.voice (VOICE_MAP section 2). Never the device's voice
    // (_6.0 section 9): a rendered clip, else Azure live in the set's voice, else the words alone (guide.json 2).
    [Serializable]
    public class GuideVoiceSettings
    {
        // The voice set id (its Addressables pack per language)
        public string set = "azure-ryan-duarte";
        public LiveVoiceSettings live = new LiveVoiceSettings();

        // A line with no recording (row a-line-with-no-recording): "voice" (the live voice, then the words alone) | "captions" (the
        // words alone)
        public string no_rec = "voice";

        // The default speed and the AudioSpeedRule preset (Services.AudioSpeedRule: narration | wide | off)
        public float speed = 1f;
        public string speeds = "wide";

        // Spoken answer (row spoken-answer-voice-of-the-answers): Ask's answers are said aloud
        public bool answers_spoken = true;
    }

    // The live voice (Lab D.guide.voice.live): always Azure, in the set's own voice for the language; an Azure voice name per
    // language here speaks instead when the set has none (an ElevenLabs or Gemini set). No key anywhere in data.
    [Serializable]
    public class LiveVoiceSettings
    {
        // Azure voice names by language ({key: lang, value: "pt-PT-DuarteNeural"}); empty = the set's voices, else Azure's default
        [Scoped(ScopeDimension.Lang)]
        public List<ScopeCell> ids = new List<ScopeCell>();
    }

    // 7.1.3 Speech on screen > Highlight what is read (guide.the-mascot.speech-on-screen-and-captions.highlight-what-is-read; DC-175):
    // how the words being said light up wherever they show (TsReadAlong). Lab D.guide.hl, trail, glide (src/guide/highlight.js)
    [Serializable]
    public class SpeechSettings
    {
        // comet (default) | sentence | fill | word (SpeechOptions)
        public string highlight = SpeechOptions.Comet;

        // Comet: the fading tail's words behind the head (2-14)
        public int trail = 6;

        // The light glides from word to word (Reduce Motion: word by word whatever this says)
        public bool glide = true;
    }

    // The highlight styles (SpeechSettings.highlight)
    public static class SpeechOptions
    {
        public const string Comet = "comet", Sentence = "sentence", Fill = "fill", Word = "word";
    }

    // 7.2 The tour > Focus (guide.the-tour.focus; DC-156, DC-158, DC-181, DC-221): how the guide shows a block and a part of a picture, on a
    // tour and in a chat. Readers: the card's show mark (through the show action), the tour. No design.json field (zero clicks)
    [Serializable]
    public class FocusSettings
    {
        // bar (default: the gold left bar) | spotlight (Dim the rest: the tour only, DC-158) | ring | none (FocusOptions)
        public string on_block = FocusOptions.Bar;

        // corners_zoom (default: the camera corners, a small detail zooms) | corners | ring (FocusOptions)
        public string into_pictures = FocusOptions.CornersZoom;

        // The hand shows the way (DC-179, 7.2 The tour's movement): true (default) a hand taps the visitor's steps to what is shown;
        // false the same steps, no hand. Reader: GuideShowDirector
        public bool hand = true;
    }

    // The Focus options (FocusSettings)
    public static class FocusOptions
    {
        public const string Bar = "bar", Spotlight = "spotlight", Ring = "ring", None = "none";
        public const string CornersZoom = "corners_zoom", Corners = "corners";
    }

    // 7.2 The tour (guide.the-tour; row tour-from-the-card) and 7.2's In the world. Lab D.guide.at* (src/guide/autotour.js)
    [Serializable]
    public class TourSettings
    {
        // A step's word cap and a first sentence over it: "whole" (said in full, marked "runs long") | "cut" (cut with "...")
        public int word_cap = 40;
        public string long_sentence = "whole";
        public int teaser_cap = 45;
        public int story_max = 6;

        // The teaser's hook: auto | line | fact | story
        public string hook = "auto";

        // An intro line's most words (a longer one is never picked)
        public int intro_cap = 20;

        // What the guide does at each block kind ({key: kind, value: rule}); a kind with no cell takes its first rule
        public List<ScopeCell> kind_rules = new List<ScopeCell>();

        // The balloon's size per stage (In the world): the wall acts, the guide tells, the step asks
        public string balloon_wall = "bead";
        public string balloon_tell = "caption";
        public string balloon_ask = "panel";

        // Ways in > Continue the tour (row continue-the-tour): a tour left before its end is offered on the next visit too (within
        // the visit a Stop is always offered); Forget after (row forget-after): 1 | 7 | 30 days | never
        public bool resume = true;
        public string forget = "7";

        // Stop (row stop): "ask" (X on the Mini or Stop pauses and asks "Stop the visit?") | "toast" (stops at once, an Undo toast)
        public string stop_undo = "ask";

        // The Mini's controls while the guide talks (Detail Card > Mini player): "pause" (capsule and -10 s) | "pausestop" (and Stop) | "line" (tap the line)
        public string mini_ctl = "pause";
    }

    // 7.4 Azu's offers (guide.the-mascot-speaks-up.azu-s-offers) and the ambient offer's switch (6.0 Routes > The ambient offer)
    [Serializable]
    public class OfferSettings
    {
        // How often: rarely | sometimes | off (Services.UnpromptedRule, its offer pace)
        public string often = "sometimes";

        // The ambient offer: On, and the seconds a place is held in the middle of the view (6-30, else 12)
        public bool ambient_on = true;
        public float ambient_s = 12f;

        // Captions > Ask when the sound is off (the in-tour ask "captions")
        public bool ask_captions = true;
    }

    // 7.5 Ask the mascot (guide.ask-the-mascot; rows what-the-visitor-sees, knowledge, its-tools, the-engine). Lab D.agent
    [Serializable]
    public class AskSettings
    {
        // Answers from: "ai" (the model, when the device may reach it) | "search" (the offline reading of the library only)
        public string answers_from = "ai";

        // The engine (row the-engine): the model, the longest answer (tokens), model steps, timeout, questions a session
        public string model = "claude-haiku-5-5";
        public int max_out = 400;
        public int steps = 3;
        public int timeout_s = 12;
        public int cap = 40;

        // Knowledge (row knowledge): App context (what is sent), Photo of the view, General knowledge
        public bool context = true;
        public bool photo;
        public bool general = true;

        // What the visitor sees: link cards; Its tools: actions in the app at all
        public bool links = true;
        public bool actions = true;

        // Each tool's policy ({key: tool name, value: auto | suggest | confirm | off}); a tool with no cell takes its default
        public List<ScopeCell> policies = new List<ScopeCell>();

        // The generic questions every place may offer last (DC-46, DC-47); empty = the framework's two (words ask_generic_1, ask_generic_2)
        public List<GuideAsk> generic_asks = new List<GuideAsk>();

        // The guide on a card (4.3 > The guide on a card; DC-40, DC-50): its panel over the hero's foot | after the hero | hidden, lit
        // (the App tab's Panel CTA) or ink, how many questions it shows (0-3) and whether it offers the ask field with its mic
        public string card_panel = AskOptions.OverHero;
        public string look = AskOptions.Lit;
        public int questions_shown = 3;
        public bool field = true;

        // The Guide button on a Half card (4.6; DC-44, DC-50): floating at the sheet's bottom left | hidden
        public string half_button = AskOptions.Floating;

        // Mini player > The guide's button with no tour (4.1; DC-45, DC-50): the lit Avatar button in the Mini while no tour plays
        public bool mini_cta = true;

        // 7.1 The guide's panel > Show while talking (DC-85): a show folds the panel into the guide's Mini | the panel stays open
        public string show_while_talking = AskOptions.ShowMini;
    }

    // The guide on a card's options (AskSettings)
    public static class AskOptions
    {
        public const string OverHero = "over_hero", AfterHero = "after_hero", Hidden = "hidden";
        public const string Lit = "lit", Ink = "ink";
        public const string Floating = "floating";
        public const string ShowMini = "mini", ShowStay = "stay";
        public const int MostQuestions = 3;
    }

    // 7.3 Asking during a game (guide.games-on-the-tour.asking-during-a-game). Lab D.guide.ga* (src/guide/game-ask.js)
    [Serializable]
    public class GameAskSettings
    {
        public bool on = true;
        public bool back = true;
        public float back_s = 4f;
        public bool hint_where = true;
        public bool hint_one_out = true;
        public bool hint_choice = true;

        // How strictly a question counts as about the game: loose | normal | strict
        public string strict = "normal";
    }

    // 7.1.1 Who and look › Poses (guide.the-mascot.who-and-look.poses; DC-198): each mascot's source per pose of the contract
    // (TileStories.Guide.MascotContract). A mascot with no entry, or a pose with no line, uses the same-name rule below. Reader:
    // MascotProfile.
    [Serializable]
    public class MascotSettings
    {
        public List<MascotPoses> catalog = new List<MascotPoses>();

        // 7.1.4 On the card (DC-172, DC-181): when the guide shows a detail on the card, a cell per Style: "walk" (he walks out and sits
        // by it, AzuPlacement) or "look" (he stays in his button and looks). Reduce Motion: look. Readers: AzuOnCardView
        [Scoped(ScopeDimension.Theme)]
        public List<ScopeCell> on_card = new List<ScopeCell> { new ScopeCell("theme:premium", "look"), new ScopeCell("theme:playful", "walk") };

        // 7.1.4 Long press: pick up (DC-193): a long press lifts him off the card and a drop near his button sends him home; false: he
        // cannot be dragged
        public bool pick_up = true;
    }

    // Azu on the wall (7.1 The mascot > In the world; U-DC21): his world cell (the container's client 4, class azu)
    [Serializable]
    public class AzuSettings
    {
        public AzuWorldCell world = new AzuWorldCell();
    }

    // Azu's own world cell (WorldCell: empty fields inherit the wall's and the App tab's Azu class) and DC-197's walk, a cell per Style:
    // "walk" (he walks to beside what the guide shows on the wall) or "look" (he stays home in the corner and looks). Reduce Motion: he
    // appears there. Readers: AzuPlacement.OnWall (Guide), handed to the Wall's AzuWorldView by the app's root
    [Serializable]
    public class AzuWorldCell : WorldCell
    {
        [Scoped(ScopeDimension.Theme)]
        public List<ScopeCell> walks = new List<ScopeCell> { new ScopeCell("theme:premium", "look"), new ScopeCell("theme:playful", "walk") };
    }

    // One mascot's poses (`id` = a stock mascot's id, MascotProfile.Stock)
    [Serializable]
    public class MascotPoses
    {
        public string id = "";
        public List<MascotPoseSource> poses = new List<MascotPoseSource>();
    }

    // One pose's source: `clip` = the model's clip ("" = its clip of the pose's own name, "none" = no clip); `picture` = the mascot's
    // still picture of that pose name ("" = its still of the pose's own name, "none" = no picture)
    [Serializable]
    public class MascotPoseSource
    {
        public const string None = "none";

        public string pose = "";
        public string clip = "";
        public string picture = "";
    }

    [Serializable]
    public class IntroSet
    {
        public string set = "";
        public List<string> keys = new List<string>();
    }
}
