// The phone's wall tracker: Immersal's locks, AR Foundation's tracking
using System;
using Immersal.XR;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace TileStories.Wall
{
    // Wraps the Immersal Localizer for the IWallTracker seam (Localizer and XRSpace set in the Inspector; the Editor uses
    // MockLocalizationProvider). It reports, it never decides: every successful localisation raises OnWallLocalised, the device's
    // tracking is AR Foundation's (ARSession.state and notTrackingReason), and WallArSessionHost's ArSessionRule calls the wall lost.
    // Failed localisations only keep Relocalising waiting (kit README question 4 a): the device keeps the wall's pose while the visitor
    // reads the real label beside it.
    public class ImmersalWallTracker : MonoBehaviour, IWallTracker
    {
        [Tooltip("The Immersal Localizer component in the scene.")]
        [SerializeField] private Localizer localizer;

        [Tooltip("The XRSpace root whose transform is updated by Immersal after lock.")]
        [SerializeField] private XRSpace xrSpace;

        public bool IsLocalised { get; private set; }
        public Pose CurrentPose { get; private set; }
        public DeviceTracking Device => DeviceOf(ARSession.state, ARSession.notTrackingReason);
        // Unknown until AR Foundation's availability check answers: only Unsupported is a phone without AR
        public bool ArSupported => ARSession.state != ARSessionState.Unsupported;

        public event Action<Pose> OnWallLocalised;

        // AR Foundation's session and its reason, as the session rule's device input
        public static DeviceTracking DeviceOf(ARSessionState state, NotTrackingReason reason) =>
            state != ARSessionState.SessionTracking ? DeviceTracking.None
            : reason == NotTrackingReason.None ? DeviceTracking.Tracking : DeviceTracking.Limited;

        private void OnEnable()
        {
            if (localizer == null)
            {
                Debug.LogError("[ImmersalWallTracker] Localizer reference is not set.");
                return;
            }
            localizer.OnSuccessfulLocalizations.AddListener(HandleSuccess);
        }

        // The availability check asks nothing of the visitor (the camera is asked when the session starts)
        private void Start()
        {
            if (ARSession.state == ARSessionState.None) StartCoroutine(ARSession.CheckAvailability());
        }

        private void OnDisable()
        {
            if (localizer == null) return;
            localizer.OnSuccessfulLocalizations.RemoveListener(HandleSuccess);
        }

        private void HandleSuccess(int[] mapIds)
        {
            if (!IsLocalised) Debug.Log("[ImmersalWallTracker] First lock achieved.");
            IsLocalised = true;
            CurrentPose = GetXRSpacePose();
            OnWallLocalised?.Invoke(CurrentPose);
        }

        private Pose GetXRSpacePose()
        {
            if (xrSpace == null) return Pose.identity;
            var t = xrSpace.transform;
            return new Pose(t.position, t.rotation);
        }
    }
}
