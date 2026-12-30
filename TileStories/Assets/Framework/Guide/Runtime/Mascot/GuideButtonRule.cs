// A bar's Guide button: face or ✦, one mascot on screen.
// Developer, 29 Dec; DC-192/353: exactly one picture of the guide mascot on screen.
// The mascot on screen (an open panel or show, the Mini, the floating button, the walking Azu on the card or the wall) → the button
// shows the AI symbol ✦; nowhere on screen → the button shows his face. A button that holds the one Azu (an Avatar slot) shows him.
// Off (the mascot switched off) = no face anywhere. Both bars read it: the main bar here, the card bar through AvatarSlots.
using TileStories.Services;

namespace TileStories.Guide
{
    public static class GuideButtonRule
    {
        public const string AiSymbol = TsIcons.Guide;

        // Is the one Azu drawn somewhere on screen? Home = at rest, drawn only while the walker shows him
        public static bool MascotSeen(MascotPlace holder, bool walkerSeen) =>
            holder switch
            {
                MascotPlace.Off => false,
                MascotPlace.Home => walkerSeen,
                _ => true,
            };

        // The Guide button's face: it holds him, or he is nowhere else on screen
        public static bool ShowsFace(MascotPlace holder, bool walkerSeen, bool holdsHim) =>
            holder != MascotPlace.Off && (holdsHim || !MascotSeen(holder, walkerSeen));

        // The glyph the button shows when it shows no face
        public static string Icon(bool face) => face ? null : AiSymbol;
    }
}
