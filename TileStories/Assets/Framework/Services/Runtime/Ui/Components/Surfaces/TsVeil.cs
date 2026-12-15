// The Veil: the mode's glass over what lies under a piece, filling its parent.
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The App tab's one veil (DC-155, DC-286, AT-103): frosted light glass in the light modes, dark glass in the dark ones
    // (--ts-veil-glass), over whatever is under the piece it sits behind (the path list, the gallery's filters, the voice recorder, the
    // demo hand's skipped middle). Clients place it and take its tap; the look is Surfaces.uss's. A dim behind a question or a menu is a
    // scrim, not a veil: the Dialog's, the card menu's (--ts-scrim) and the Sheet's dim stay theirs.
    [UxmlElement]
    public partial class TsVeil : VisualElement
    {
        public const string Block = "ts-veil";

        public TsVeil()
        {
            AddToClassList(Block);
        }
    }
}
