// The Editor's wall tracker: settable device tracking, WASD fly camera
// Editor / dev-device mock: fires OnWallLocalised at once (no Immersal scan), then locks every LockEveryS while the device tracks; Device, ArSupported and LoseTracking/Relocalise let tests and dev tools set its state.
// In the Editor (DevCameraInput, over the Game view only): look with right mouse, Alt + left or arrows; WASD + Q/E move; Z/C roll; a demo's OrbitTarget turns Alt + drag into an orbit round it and the wheel into its distance; Place puts the camera at a pose (the demo views); the orbit and Place are Editor only.
using System;
using UnityEngine;

namespace TileStories.Wall
{
    public class MockLocalizationProvider : MonoBehaviour, IWallTracker
    {
        [Tooltip("Offset applied to Pose.identity so the 'wall' sits in front of the camera.")]
        [SerializeField] private Vector3 wallOffset = new Vector3(0f, 0f, 2f);

        [Tooltip("How fast the camera moves with WASD / QE in the Editor (metres/sec).")]
        [SerializeField] private float moveSpeed = 2f;

        [Tooltip("Mouse-look sensitivity in the Editor.")]
        [SerializeField] private float lookSensitivity = 2f;

        [Tooltip("Roll speed for Z/C keys in the Editor (degrees/sec).")]
        [SerializeField] private float rollSpeed = 45f;

        [Tooltip("While the device tracks, a lock every this many seconds (as Immersal localises now and then).")]
        [SerializeField] private float lockEveryS = 0.5f;

#if UNITY_EDITOR
        public const float OrbitDegPerPx = 0.25f, WheelStep = 0.1f, OrbitNearM = 0.15f;

        public static Func<Vector3?> OrbitTarget;
#endif

        private float _rollDeg;
        private float _sinceLockS;

        public bool IsLocalised { get; private set; }
        public Pose CurrentPose { get; private set; }

        public DeviceTracking Device { get; set; } = DeviceTracking.Tracking;

        public bool ArSupported { get; set; } = true;

        public float LockEveryS { get => lockEveryS; set => lockEveryS = value; }

        public event Action<Pose> OnWallLocalised;

        private void Start()
        {
            CurrentPose = new Pose(wallOffset, Quaternion.identity);
            Lock();
        }

        public void LoseTracking() => Device = DeviceTracking.None;

        public void Relocalise()
        {
            Device = DeviceTracking.Tracking;
            Lock();
        }

        public void Lock()
        {
            _sinceLockS = 0f;
            IsLocalised = true;
            OnWallLocalised?.Invoke(CurrentPose);
        }

#if UNITY_EDITOR
        public void Place(Pose camera)
        {
            var main = Camera.main;
            if (main == null) return;
            _rollDeg = 0f;
            main.transform.SetPositionAndRotation(camera.position, camera.rotation);
        }

        public static Pose Orbit(Pose camera, Vector3 target, Vector2 deltaPx, float wheel)
        {
            var offset = camera.position - target;
            float d = Mathf.Max(OrbitNearM, offset.magnitude * (1f - Mathf.Sign(wheel) * (Mathf.Abs(wheel) > 0.01f ? WheelStep : 0f)));
            var right = camera.rotation * Vector3.right;
            var turn = Quaternion.AngleAxis(deltaPx.x * OrbitDegPerPx, Vector3.up) * Quaternion.AngleAxis(-deltaPx.y * OrbitDegPerPx, right);
            var at = target + (turn * offset).normalized * d;
            return new Pose(at, Quaternion.LookRotation(target - at, Vector3.up));
        }
#endif

        private void LateUpdate()
        {
            if (Device == DeviceTracking.None || lockEveryS <= 0f) return;
            _sinceLockS += Time.unscaledDeltaTime;
            if (_sinceLockS >= lockEveryS) Lock();
        }

#if UNITY_EDITOR
        private void Update()
        {
            var main = Camera.main;
            if (main == null) return;
            var cam = main.transform;

            var input = DevCameraInput.ReadThisFrame();
            var target = OrbitTarget?.Invoke();
            if (target.HasValue && (input.Orbit || Mathf.Abs(input.Wheel) > 0.01f))
            {
                Place(Orbit(new Pose(cam.position, cam.rotation), target.Value, input.Orbit ? input.LookDelta : Vector2.zero, input.Wheel));
                return;
            }

            if (input.LookDelta != Vector2.zero)
                ApplyLookDelta(input.LookDelta * lookSensitivity);

            if (input.RollDelta != 0f)
            {
                _rollDeg += input.RollDelta * rollSpeed * Time.deltaTime;
                ApplyLookDelta(Vector2.zero);
            }

            if (input.MoveDelta != Vector3.zero)
            {
                Vector3 move = input.MoveDelta.z * cam.forward + input.MoveDelta.x * cam.right + input.MoveDelta.y * Vector3.up;
                cam.position += move * (moveSpeed * Time.deltaTime);
            }
        }

        private void ApplyLookDelta(Vector2 delta)
        {
            var main = Camera.main;
            if (main == null) return;
            var cam = main.transform;
            cam.localRotation = EditorCameraLook.ApplyDelta(cam.localRotation, delta, Time.deltaTime, _rollDeg);
        }
#endif
    }
}
