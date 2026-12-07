using UnityEngine;

namespace TileStories.Wall
{
    // What a wall panel holds: the client's content, drawn at its design size; the container gives it a box, a scale and a turn.
    // The content adapter (WP-69, plan WC "Adaptador de conteúdo"; the Lab's wall-panel.js content slot, card-wall.js cwPlace): the wall
    // panel (WallPanelView) sizes, places, turns and hides; the client only fills. Its design size (px at scale 1; a UI document's is 390
    // wide, the phone card's) is the whole box the solver keeps clear (a balloon bunch: the balloons and their tapes); its body (design px,
    // inside that box) is what the container's line runs to (its centre) and hides behind: the whole content by default, the main
    // balloon in Playful's bunch. The panel reads both every frame: a content that grows (On tap Premium with Media open, D4) is rescaled on
    // the same side.
    //   UiDocumentContent: a UI Toolkit element in the panel's World Space document (On tap, the card on the wall);
    //   Object3DContent: a model on the panel (the 3D object class; with the 3D media, plan WC W10).
    public interface IWallPanelContent
    {
        Vector2 DesignSize { get; }
        Rect Body { get; }
        // Fill the panel (once, when it holds this content); empty it (another content takes the panel, or the panel leaves)
        void Mount(WallPanelView panel);
        void Unmount();
        // Seen or not (hidden under an open control, burst into the small panel at the edge)
        void Show(bool shown);
    }
}
