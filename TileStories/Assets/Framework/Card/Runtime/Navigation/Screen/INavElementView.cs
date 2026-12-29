// A navigation element's view: the card's bar (NavBarView) draws the model and jumps through NavController.
// It never computes sections or scrolls the stack; Bind on each card that shows it, Unbind when it leaves.
using UnityEngine.UIElements;

namespace TileStories.Card
{
    public interface INavElementView
    {
        VisualElement Root { get; }
        void Bind(CardNavModel model, NavController nav, BlockBindContext context);
        void Unbind();
    }
}
