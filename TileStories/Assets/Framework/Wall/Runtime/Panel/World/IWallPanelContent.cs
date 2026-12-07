using UnityEngine;

namespace TileStories.Wall
{
    // What a wall panel holds: the client's content, drawn at its design size; the container gives it a box, a scale and a turn.
    // The content adapter (WP-69, plan WC "Adaptador de conteúdo"; the Lab's wall-panel.js content slot, card-wall.js cwPlace): the wall
    // panel (WallPanelView) sizes, places, turns and hides; the client only fills. Its design size (px at scale 1; a UI document's is 390
    // wide, the phone card's) is the whole box the solver keeps clear (a balloon bunch: the balloons and their tapes); its body (design px,
    // inside that box) is what the container's line runs to (its centre) and hides behind: the whole content by default, the main
    // balloon in Playful's bunch. The panel reads both every frame: a content that grows (On tap Premium with Media open, D4) is rescaled on
    // the same side. The class's size and most are the body's (plan client 2): the scale is the panel's px over the body's width, so a
    // bunch's satellites, tapes and scroll never shrink its balloon; only the fit shrinks the whole box when it does not fit. Its touch
    // floor (MinScale, WP-42: On tap 0.92, its buttons stay 44 pt) beats that scale; the class's most (60 %) still caps the body. Its line's tones
    // are its own when its element declares them (--ts-wall-panel-line, --ts-wall-panel-halo: Playful's balloon skin), else the panel's.
    //   UiDocumentContent: a UI Toolkit element in the panel's World Space document (On tap, the card on the wall);
    //   Object3DContent: a model on the panel (the 3D object class; with the 3D media, plan WC W10).
    public interface IWallPanelContent
    {
        Vector2 DesignSize { get; }
        Rect Body { get; }
        // The least scale it is drawn at (0: none, the panel's scale)
        float MinScale { get; }
        // Fill the panel (once, when it holds this content); empty it (another content takes the panel, or the panel leaves)
        void Mount(WallPanelView panel);
        void Unmount();
        // Seen or not (hidden under an open control, burst into the small panel at the edge)
        void Show(bool shown);
    }
}
