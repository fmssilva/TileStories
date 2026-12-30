// Where the one Azu is (DC-192) and how he moves between places.
// Priority (DC-192/199): recorder › open panel › out (card, wall) › show › Mini › float › bar › home; off = every button shows the ✦. Home ↔ wall: he walks (DC-301).
// A jump between two seen places (DC-191/253): the arc (Lab azJump; its time and lift: --ts-duration-mascot-jump, --ts-cmp-mascot-lift) with the kit's comet (≤ 60 pt, fades in TsComet.FadeS); Playful: the comet's puff; Reduce Motion: a fade, no trail.
using TileStories.Services;

namespace TileStories.Guide
{
    public enum MascotPlace { Home, Panel, Show, Mini, Float, Bar, Out, Wall, Off }

    public enum MascotJump { None, Arc, Fade }

    public struct PresenceInput
    {
        public bool MascotOn;
        public bool RecorderOpen;
        public bool PanelOpen;
        public bool OnCard, OnWall;
        public bool Showing;
        public bool MiniShown, FloatShown, BarShown;
    }

    public static class MascotPresence
    {
        public static float JumpS => KitTheme.Number("--ts-duration-mascot-jump");
        public static float ArcLift => KitTheme.Number("--ts-cmp-mascot-lift");
        public static float MidScale => KitTheme.Number("--ts-cmp-mascot-mid-scale");
        public static float EndScale => KitTheme.Number("--ts-cmp-mascot-end-scale");
        public static float FadeS => KitTheme.Number("--ts-duration-mascot-fade");
        public const float TrailPt = 60f, DustS = 0.2f;

        public static float TrailFadeS => TsComet.FadeS;

        public static MascotPlace Holder(PresenceInput i)
        {
            if (!i.MascotOn) return MascotPlace.Off;
            if (i.RecorderOpen || i.PanelOpen) return MascotPlace.Panel;
            if (i.OnCard) return MascotPlace.Out;
            if (i.OnWall) return MascotPlace.Wall;
            if (i.Showing) return MascotPlace.Show;
            if (i.MiniShown) return MascotPlace.Mini;
            if (i.FloatShown) return MascotPlace.Float;
            if (i.BarShown) return MascotPlace.Bar;
            return MascotPlace.Home;
        }

        public static string Slot(MascotPlace place)
        {
            switch (place)
            {
                case MascotPlace.Panel:
                case MascotPlace.Show: return AvatarSlots.Panel;
                case MascotPlace.Mini: return AvatarSlots.Mini;
                case MascotPlace.Float: return AvatarSlots.Float;
                case MascotPlace.Bar: return AvatarSlots.Bar;
                default: return null;
            }
        }

        public static bool Face(MascotPlace holder, string slot) => slot != null && Slot(holder) == slot;

        public static MascotJump Moves(MascotPlace from, MascotPlace to, bool bothSeen, MotionLevel motion)
        {
            if (from == to || from == MascotPlace.Off || to == MascotPlace.Off || !bothSeen) return MascotJump.None;
            if (from == MascotPlace.Home && to == MascotPlace.Wall || from == MascotPlace.Wall && to == MascotPlace.Home) return MascotJump.None;
            return motion == MotionLevel.Reduced ? MascotJump.Fade : MascotJump.Arc;
        }

        public static bool Comet(MascotJump jump) => jump == MascotJump.Arc;

        public static bool Lines(MascotJump jump, bool playful, MotionLevel motion) => jump == MascotJump.Arc && playful && motion == MotionLevel.Follow;

        public static float Duration(MascotJump jump) => jump == MascotJump.Arc ? JumpS : jump == MascotJump.Fade ? 2f * FadeS : 0f;
    }
}
