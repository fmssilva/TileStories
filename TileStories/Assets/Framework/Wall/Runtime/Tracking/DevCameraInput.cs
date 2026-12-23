// One frame of the Editor's free-fly camera input, read in one place.
// Shared by every Editor/dev "fly around and look" camera: MockLocalizationProvider (moves Camera.main; orbits a demo's piece with Alt + drag and the wheel) and the demo grids' EffectsPreviewFocus/OutlinePreviewFocus. LookDelta: mouse/arrow yaw-pitch (x yaw, y pitch, unscaled); RollDelta: Z/C;
// MoveDelta: WASD + Q/E in camera axes; Orbit: Alt + left drag; Wheel: the scroll. Only while the mouse is over the Game view (else None); outside the Editor always None.
using UnityEngine;

namespace TileStories.Wall
{
    public readonly struct DevCameraInputFrame
    {
        public readonly Vector2 LookDelta;
        public readonly float RollDelta;
        public readonly Vector3 MoveDelta;
        public readonly bool Orbit;
        public readonly float Wheel;

        public DevCameraInputFrame(Vector2 lookDelta, float rollDelta, Vector3 moveDelta, bool orbit = false, float wheel = 0f)
        {
            LookDelta = lookDelta;
            RollDelta = rollDelta;
            MoveDelta = moveDelta;
            Orbit = orbit;
            Wheel = wheel;
        }

        public static readonly DevCameraInputFrame None = new DevCameraInputFrame(Vector2.zero, 0f, Vector3.zero);
    }

    public static class DevCameraInput
    {
#if UNITY_EDITOR
        private static bool MouseIsOverGameView()
        {
            var window = UnityEditor.EditorWindow.mouseOverWindow;
            return window != null && window.GetType().Name == "GameView";
        }
#endif

        public static DevCameraInputFrame ReadThisFrame()
        {
#if UNITY_EDITOR
            if (!MouseIsOverGameView()) return DevCameraInputFrame.None;

            var mouse = UnityEngine.InputSystem.Mouse.current;
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (mouse == null && kb == null) return DevCameraInputFrame.None;

            Vector2 look = Vector2.zero;
            bool lookActive = false, orbit = false;

            if (mouse != null && mouse.rightButton.isPressed)
            {
                look = mouse.delta.ReadValue();
                lookActive = true;
            }

            if (!lookActive && mouse != null && mouse.leftButton.isPressed &&
                kb != null && (kb.leftAltKey.isPressed || kb.rightAltKey.isPressed))
            {
                look = mouse.delta.ReadValue();
                orbit = true;
            }

            if (kb != null)
            {
                float arrowYaw = 0f, arrowPitch = 0f;
                if (kb.leftArrowKey.isPressed) arrowYaw -= 1f;
                if (kb.rightArrowKey.isPressed) arrowYaw += 1f;
                if (kb.upArrowKey.isPressed) arrowPitch -= 1f;
                if (kb.downArrowKey.isPressed) arrowPitch += 1f;
                if (arrowYaw != 0f || arrowPitch != 0f)
                    look += new Vector2(arrowYaw, -arrowPitch);
            }

            float roll = 0f;
            if (kb != null)
            {
                if (kb.zKey.isPressed) roll -= 1f;
                if (kb.cKey.isPressed) roll += 1f;
            }

            Vector3 move = Vector3.zero;
            if (kb != null)
            {
                if (kb.wKey.isPressed) move += Vector3.forward;
                if (kb.sKey.isPressed) move -= Vector3.forward;
                if (kb.aKey.isPressed) move -= Vector3.right;
                if (kb.dKey.isPressed) move += Vector3.right;
                if (kb.eKey.isPressed) move += Vector3.up;
                if (kb.qKey.isPressed) move -= Vector3.up;
            }

            float wheel = mouse != null ? mouse.scroll.ReadValue().y : 0f;
            return new DevCameraInputFrame(look, roll, move, orbit, wheel);
#else
            return DevCameraInputFrame.None;
#endif
        }
    }
}
