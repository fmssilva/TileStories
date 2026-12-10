using System.Collections.Generic;

namespace TileStories.Guide
{
    // Where the visitor is in the app, as the guide's panel and (M15) the agent read it (DC-21, DC-46): {screen, stop, place, section,
    // block{id,kind,title}, media{id,kind,caption,year}, tour{on,step}, audience, lens, language, here}. A plain record: the composition root
    // fills it from what the card shows (Guide never reads the card).
    public sealed class AskContext
    {
        public string Screen = AskContextRule.ScreenMain;
        // The card's stop (half | full | peek) or "" with no card
        public string Stop = "";
        public string Place = "", PlaceName = "";
        // The section in view: its family key and the visitor's words for it
        public string Section = "", SectionName = "";
        // The section's blocks in the stack's order (their keys): the questions of the section's other blocks come after the block's
        public List<string> SectionBlocks = new List<string>();
        public string Block = "", BlockKind = "", BlockTitle = "";
        public string Media = "", MediaKind = "", MediaCaption = "", MediaYear = "";
        public bool TourOn;
        public string TourStep = "";
        public string Audience = "", Lens = "", Language = "";
        // The path of what is in view (DC-215: poi:<place>/s:<section>/b:<block>; ShowTarget): the panel and the agent read one address
        public string Here = "";
    }

    // The screen -> context rule and the context's first line in the guide's panel (DC-67: "You're reading / You're looking at ..." is
    // the panel body's first line). Pure.
    public static class AskContextRule
    {
        public const string ScreenMain = "main", ScreenCard = "card";
        // The family whose blocks are looked at, not read
        public const string MediaSection = "media";
        public const string ReadingKey = "ask_ctx_read", LookingKey = "ask_ctx_look";

        // A context made sound: off the card nothing of a card is kept; a media needs its block
        public static AskContext Of(AskContext spot)
        {
            var c = spot ?? new AskContext();
            if (c.Screen != ScreenCard)
            {
                c.Stop = c.Section = c.SectionName = c.Block = c.BlockKind = c.BlockTitle = "";
                c.SectionBlocks = new List<string>();
                c.Media = c.MediaKind = c.MediaCaption = c.MediaYear = "";
                c.Here = "";
            }
            if (c.Block == "") c.Media = c.MediaKind = c.MediaCaption = c.MediaYear = "";
            if (!c.TourOn) c.TourStep = "";
            return c;
        }

        // Whether the visitor is looking (a picture, a media section) rather than reading
        public static bool Looking(AskContext c) => c != null && (c.Media != "" || c.Section == MediaSection);

        // Whether the panel shows a context line at all: only on the card with a section in view
        public static bool HasLine(AskContext c) => c != null && c.Screen == ScreenCard && (c.SectionName != "" || c.BlockTitle != "");

        // The line's eyebrow word key and its words: "About · Quick facts", "Gallery · the square in 1662"
        public static (string EyebrowKey, string Words) Line(AskContext c)
        {
            if (!HasLine(c)) return ("", "");
            var parts = new List<string>();
            if (c.SectionName != "") parts.Add(c.SectionName);
            string what = c.MediaCaption != "" ? c.MediaCaption : c.BlockTitle;
            if (what != "" && what != c.SectionName) parts.Add(what);
            return (Looking(c) ? LookingKey : ReadingKey, string.Join(" · ", parts));
        }
    }
}
