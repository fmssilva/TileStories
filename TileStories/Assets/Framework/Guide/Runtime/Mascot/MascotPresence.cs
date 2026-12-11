// Where the one Azu is (DC-192): the place that holds him by a fixed priority, what every other place shows, how he moves between them.
using TileStories.Services;

namespace TileStories.Guide
{
    // The places Azu can be: in a button (the guide's panel head, the folded panel while it shows, the Mini, the floating Guide, the card's
    // bar item), at home on the wall, out on the card (U-DC20), walking on the wall (U-DC21), or nowhere (the mascot switched off)
    public enum MascotPlace { Home, Panel, Show, Mini, Float, Bar, Out, Wall, Off }

    // How a move looks: none, the arc jump with the comet, or a fade (Reduce Motion)
    public enum MascotJump { None, Arc, Fade }

    // What the app holds open now (the composition root reads it from the screens each frame)
    public struct PresenceInput
    {
        public bool MascotOn;
        // The visitor is recording a question: Azu listens from the panel's head (DC-199)
        public bool RecorderOpen;
        // A guide panel is open on the screen (the main one, the one floating over the card, or the card's own with its head in view)
        public bool PanelOpen;
        // Azu sits out on the card (U-DC20: dropped there, or out for a show) / walks on the wall (U-DC21)
        public bool OnCard, OnWall;
        // The guide shows something with its panel folded into its Mini (GuideShowRule)
        public bool Showing;
        public bool MiniShown, FloatShown, BarShown;
    }

    // DC-192, DC-199, DC-191 (pure). One owner knows where Azu is; each place asks it and shows the face or the ✦; never two faces.
    //   - priority: the visitor (the recorder) › the open panel › Azu out (card, wall) › the show › the Mini › floating › the bar › home;
    //   - the mascot off (7.1): no place holds him, every button shows the ✦;
    //   - a move between two places on the screen is a jump: the arc with a short gold comet behind (≤ 60 pt, gone in 0.25 s); Playful adds
    //     3 motion lines and a dust puff at the take-off and the landing only; Calm: the comet, no lines; Reduce Motion: a fade, no trail.
    public static class MascotPresence
    {
        // The Lab's azJump (world/guide-button.js): --ts-duration-slow × 1.6, in-out; the arc's top 60 px over the straight line; the
        // figure 0.75 at the top; Reduce Motion: out 0.2 s then in 0.2 s
        public const float JumpS = 0.576f, ArcLift = 60f, MidScale = 0.75f, FadeS = 0.2f;
        // DC-191: the comet trail and the Playful lines and dust
        public const float TrailPt = 60f, TrailFadeS = 0.25f, DustS = 0.2f;
        public const int MotionLines = 3;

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

        // The button slot that wears the face for a place (the folded panel is the panel's head); null: no button holds him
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

        // Whether a slot shows Azu's face (else the ✦) while `holder` holds him
        public static bool Face(MascotPlace holder, string slot) => slot != null && Slot(holder) == slot;

        // The move from one place to another: none when he stays, appears or leaves (switched off), or when either end is off the screen
        // (a panel scrolled away hands him over without a flight), or between home and the wall (he walks); a fade under Reduce Motion; else the arc
        public static MascotJump Moves(MascotPlace from, MascotPlace to, bool bothSeen, MotionLevel motion)
        {
            if (from == to || from == MascotPlace.Off || to == MascotPlace.Off || !bothSeen) return MascotJump.None;
            // - home and the wall are one plane: he walks between them (U-DC21's AzuWorldView), never jumps
            if (from == MascotPlace.Home && to == MascotPlace.Wall || from == MascotPlace.Wall && to == MascotPlace.Home) return MascotJump.None;
            return motion == MotionLevel.Reduced ? MascotJump.Fade : MascotJump.Arc;
        }

        // The comet behind a jump: only on the arc (never under Reduce Motion)
        public static bool Comet(MascotJump jump) => jump == MascotJump.Arc;

        // The 3 motion lines and the dust puff: Playful's, on the arc, never under Calm
        public static bool Lines(MascotJump jump, bool playful, MotionLevel motion) => jump == MascotJump.Arc && playful && motion == MotionLevel.Follow;

        // The jump's length
        public static float Duration(MascotJump jump) => jump == MascotJump.Arc ? JumpS : jump == MascotJump.Fade ? 2f * FadeS : 0f;
    }
}
