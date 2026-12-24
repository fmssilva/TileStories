// A scene's screen document takes its order from ScreenStack (saved order 0).
// Its Layer says which row of the screen stack it is; Awake writes the number before any reader asks for the top or lowest document.
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [RequireComponent(typeof(UIDocument))]
    [DefaultExecutionOrder(-1000)]
    public sealed class ScreenSeat : MonoBehaviour
    {
        public ScreenStackId Layer = ScreenStackId.Ui;

        private void Awake() => ScreenStack.Seat(GetComponent<UIDocument>(), Layer);
    }
}
