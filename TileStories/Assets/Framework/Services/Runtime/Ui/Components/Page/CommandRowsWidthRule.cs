// The command bar under a world piece: its width and place.
// §20/§20b: centred on the piece's base, the piece's width but never below the buttons at a finger each nor above 90 % of the screen, kept on screen;
// a base below what is seen → up inside the piece, a lift above the seen bottom; never narrower than its buttons as laid out (need, U-MD10: a page's wider keys). Pure: the world container places TsCommandRows Form world by it.
using System;

namespace TileStories.Services
{
    public static class CommandRowsWidthRule
    {
        public static double MaxShare => KitTheme.Double("--ts-cmp-commands-world-max");

        public static double Min(int buttons, double target, double gap) => Math.Max(0, buttons) * target + (Math.Max(0, buttons) + 1) * gap;

        public static double Width(double pieceW, int buttons, double target, double gap, double screenW)
        {
            double min = Math.Min(Min(buttons, target, gap), screenW), max = Math.Max(min, MaxShare * screenW);
            return Math.Max(min, Math.Min(max, pieceW));
        }

        public static (ScreenRect Bar, bool Inside) Of(ScreenRect piece, int buttons, double target, double gap, double barH, double screenW, ScreenRect seen, double lift, double need = 0)
        {
            double w = Math.Max(Width(piece.W, buttons, target, gap, screenW), Math.Min(need, screenW));
            double x = piece.L + piece.W / 2 - w / 2;
            x = seen.W >= w ? Math.Max(seen.L, Math.Min(seen.Right - w, x)) : seen.L;
            double y = piece.Bottom;
            if (y + barH <= seen.Bottom) return (new ScreenRect(x, y, w, barH), false);
            return (new ScreenRect(x, Math.Min(piece.Bottom, seen.Bottom) - barH - lift, w, barH), true);
        }
    }
}
