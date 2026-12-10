using UnityEngine.UIElements;
using TileStories.Data;

namespace TileStories.Guide
{
    // The guide's figure on a page: its still picture (the 3D model's own first frame).
    // The guide's figure on a page (the Lab's guidance/present.js gdPgAzu: the guide's still, mascotStill). This step draws the still
    // picture (MascotProfile's face, kept whole inside the figure's box: Mascot.uss); the live model (a camera on its own layer into a
    // RenderTexture, waving once then idling) replaces it in a later step, the still staying as its stand-in while it loads or when
    // it fails. The box's size is the page's (its class on the host's sheet). Decorative: the page's title says who it is.
    // Pose (DC-198): the still of a contract pose (MascotProfile.Dress: the pose's still, else its fallback's); the 3D path
    // (MascotAnimator) joins when a model is set.
    public sealed class MascotFigureView : VisualElement
    {
        public const string Block = "mascot-figure";

        private string _pose = MascotContract.Idle;

        public VisualElement Still { get; }

        // The app's catalog line for the mascot (guide.json mascot.catalog[]; null = the same-name rule)
        public MascotPoses Entry { get; set; }

        // What the last pose played (the pose itself or its fallback)
        public PoseSource Played { get; private set; }

        public MascotFigureView()
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            Still = new VisualElement { pickingMode = PickingMode.Ignore };
            Still.AddToClassList(Block + "__still");
            Add(Still);
            Pose = MascotContract.Idle;
        }

        // The contract pose shown (idle by default)
        public string Pose
        {
            get => _pose;
            set
            {
                _pose = string.IsNullOrEmpty(value) ? MascotContract.Idle : value;
                Played = MascotProfile.Dress(Still, _pose, null, Entry);
            }
        }
    }
}
