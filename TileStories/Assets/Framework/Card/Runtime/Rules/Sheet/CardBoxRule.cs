using TileStories.Services;
using UnityEngine;

namespace TileStories.Card
{
    // The card's box per screen format (LY-08, LY-09, LY-10, LY-12; the Lab's screen/formats.css .scr), pure: a phone held up = the bottom
    // sheet across the screen; a tablet held up = a centred column (--ts-fmt-column, 640) with Half and Full as on the phone; held sideways
    // (phone and tablet) = a side sheet on the right at full height (--ts-fmt-side-sheet, 360 / 440) with one stop. The hero is never
    // taller than the format's --ts-fmt-hero (a share of the screen's height or pt); a phone held sideways drops the hero's overline, and
    // there the guide's panel gives way, then the hero, so hero, panel and section bar fit the sheet's height (PieceRoom, HeroBeside).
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

        // A phone held sideways with a piece after the hero (the guide's panel, LY-10, LY-25): at rest the hero, the piece and the section
        // bar never overlap. Measured at rest from the sheet's top, in one layout: `heroTop` (where the hero starts; its height never moves
        // it), `foot` (where the piece must end: above the bar and its raised discs); and from the hero's foot (they move with it, one for
        // one): `pieceTop` / `pieceEnd` (where the piece starts / ends), `words` (how far up its title starts).
        // - the least hero: its title right under the top row's foot `rowFoot`
        public static float Least(float rowFoot, float heroTop, float words) => rowFoot - heroTop + words;

        // - the piece's most height: what is left with the hero at its least (the piece gives way first: LY2-17)
        public static float PieceRoom(float foot, float heroTop, float least, float pieceTop)
        {
            float room = foot - heroTop - least - pieceTop;
            return float.IsNaN(room) ? float.NaN : Mathf.Max(0f, room);
        }

        // - the hero then gives way to the piece it has: the piece ends at `foot`, the hero between its least and `most` (the format's)
        public static float HeroBeside(float most, float heroTop, float pieceEnd, float foot, float least)
        {
            float fit = foot - heroTop - pieceEnd;
            if (float.IsNaN(most) || float.IsNaN(fit)) return most;
            return Mathf.Clamp(fit, Mathf.Min(float.IsNaN(least) ? 0f : least, most), most);
        }
    }
}
