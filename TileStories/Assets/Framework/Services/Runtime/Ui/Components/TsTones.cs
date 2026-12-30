// The Tones: a reading part's tone as the kit's ink tokens.
// For marks a part paints by name (a bullet, a bar). Neutral: the page's ink and a quiet line; accent: the accent; inverse: the surface's colour on a dark plate.
// A family tone is the caller's own family token; any other name reads as neutral.
namespace TileStories.Services
{
    public static class TsTones
    {
        public const string Neutral = "neutral", Accent = "accent", Inverse = "inverse";
        public static readonly string[] All = { Neutral, Accent, Inverse };
        public const string InverseInk = "--ts-ink-inverse";

        public static string Ink(string tone) => tone == Accent ? "--ts-accent-text" : tone == Inverse ? InverseInk : "--ts-ink";

        public static string Bar(string tone) => tone == Accent ? "--ts-accent" : tone == Inverse ? InverseInk : "--ts-line";
    }
}
