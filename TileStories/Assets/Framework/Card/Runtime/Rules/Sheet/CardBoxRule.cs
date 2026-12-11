using TileStories.Services;
using UnityEngine;

namespace TileStories.Card
{
    // The card's box per screen format (LY-08, LY-09, LY-10, LY-12; the Lab's screen/formats.css .scr), pure: a phone held up = the bottom
    // sheet across the screen; a tablet held up = a centred column (--ts-fmt-column, 640) with Half and Full as on the phone; held sideways
    // (phone and tablet) = a side sheet on the right at full height (--ts-fmt-side-sheet, 360 / 440) with one stop. The hero is never
    // taller than the format's --ts-fmt-hero (a share of the screen's height or pt); a phone held sideways drops the hero's overline.
    // Everything of the card (its sheet, the guide's strip and options, its menus) lives inside the box.
    public static class CardBoxRule
    {
        public enum Kind { Bottom, Column, Side }

        public readonly struct Box
        {
            public readonly Kind Kind;
            // From the screen's left edge, and the box's width (dp)
            public readonly float Left;
            public readonly float Width;
            // The hero's most (dp); +infinity when the format sets none
            public readonly float HeroMax;
            // A phone held sideways: the compact hero (no overline)
            public readonly bool Compact;

            public Box(Kind kind, float left, float width, float heroMax, bool compact)
            {
                Kind = kind;
                Left = left;
                Width = width;
                HeroMax = heroMax;
                Compact = compact;
            }

            // Held sideways the side sheet has one stop: Half is Full (LY-09)
            public bool OneStop => Kind == Kind.Side;
        }

        // The box on a screen w x h dp in format `f` (none: the bottom sheet across)
        public static Box Of(ScreenFormat f, float w, float h)
        {
            w = Mathf.Max(0f, float.IsNaN(w) ? 0f : w);
            if (f == null) return new Box(Kind.Bottom, 0f, w, float.PositiveInfinity, false);
            float heroMax = ScreenFormatRule.Length(f, ScreenFormats.Hero, h);
            if (float.IsNaN(heroMax) || heroMax <= 0f) heroMax = float.PositiveInfinity;
            if (f.land)
            {
                float side = Mathf.Min(w, ScreenFormatRule.Length(f, ScreenFormats.SideSheet, w));
                if (float.IsNaN(side)) side = w;
                return new Box(Kind.Side, w - side, side, heroMax, !f.wide);
            }
            if (f.wide)
            {
                float column = Mathf.Min(w, ScreenFormatRule.Length(f, ScreenFormats.Column, w));
                if (float.IsNaN(column)) column = w;
                return new Box(Kind.Column, (w - column) / 2f, column, heroMax, false);
            }
            return new Box(Kind.Bottom, 0f, w, heroMax, false);
        }

        // The stop the sheet rests at for `asked` in this box: held sideways Half is Full (one stop)
        public static SheetStopRule.Stop StopFor(Box box, SheetStopRule.Stop asked) =>
            box.OneStop && asked == SheetStopRule.Stop.Half ? SheetStopRule.Stop.Full : asked;

        // The hero's height in this box: `hero` never past the format's most
        public static float Hero(Box box, float hero) => float.IsNaN(hero) ? hero : Mathf.Min(hero, box.HeroMax);
    }
}
