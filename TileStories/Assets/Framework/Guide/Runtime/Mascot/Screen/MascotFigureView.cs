using UnityEngine.UIElements;

namespace TileStories.Guide
{
    // The guide's figure on a page: its still picture (the 3D model's own first frame).
    // The guide's figure on a page (the Lab's guidance/present.js gdPgAzu: the guide's still, mascotStill). This step draws the still
    // picture (MascotProfile's face, kept whole inside the figure's box: Mascot.uss); the live model (a camera on its own layer into a
    // RenderTexture, waving once then idling) replaces it in a later step, the still staying as its stand-in while it loads or when
    // it fails. The box's size is the page's (its class on the host's sheet). Decorative: the page's title says who it is.
    public sealed class MascotFigureView : VisualElement
    {
        public const string Block = "mascot-figure";

        public VisualElement Still { get; }

        public MascotFigureView()
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            Still = new VisualElement { pickingMode = PickingMode.Ignore };
            Still.AddToClassList(Block + "__still");
            MascotProfile.Dress(Still);
            Add(Still);
        }
    }
}
