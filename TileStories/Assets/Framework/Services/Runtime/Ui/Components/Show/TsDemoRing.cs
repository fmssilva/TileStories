using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Demo hand's drag form (MD-156): a 40 pt glass ring; path DemoHandRule.Drag, looks Show.uss.
    public sealed class TsDemoRing : VisualElement
    {
        public const string Block = "ts-demo-ring";

        // Its centre in its parent (points) and its opacity (0-1 of the drawn ring), as put last
        public Vector2 Centre { get; private set; }
        public float Opacity { get; private set; }

        public TsDemoRing()
        {
            name = Block;
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            style.position = Position.Absolute;
            style.width = DemoHandRule.RingSize;
            style.height = DemoHandRule.RingSize;
            Put(Vector2.zero, 0f);
            RegisterCallback<CustomStyleResolvedEvent>(_ => ReadShare());
            RegisterCallback<AttachToPanelEvent>(_ => ReadShare());
        }

        public float Share { get; private set; } = DemoHandRule.RingOpacity;

        private void ReadShare()
        {
            Share = ThemeController.TryResolverFor(this, out var theme) && theme.TryNumber(DemoHandRule.RingToken, out float a) ? a : DemoHandRule.RingOpacity;
            Put(Centre, Opacity);
        }

        public void Put(Vector2 centre, float opacity)
        {
            Centre = centre;
            Opacity = Mathf.Clamp01(opacity);
            style.left = centre.x - DemoHandRule.RingSize / 2f;
            style.top = centre.y - DemoHandRule.RingSize / 2f;
            style.opacity = Opacity * Share;
            style.display = Opacity > 0f ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}
