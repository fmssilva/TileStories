using System;
using UnityEngine;
using TileStories.Card;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The app's network on the boot's app object (as StudySampler): composes NetworkService over Application.internetReachability and
    // the outbox over the device's folder; polls the reachability once a second and when the app comes back to the front (never every
    // frame), ticks the notice's timers and the visit pack's download on unscaled time, and measures the time away for the visit's clock (OnApplicationPause).
    // Every read goes through AppNetwork at the call: a test swaps the service and the outbox (IsolatedVisitorState).
    public sealed class AppNetworkHost : MonoBehaviour
    {
        private const float PollEveryS = 1f;
        private float _nextPoll;
        private long _pausedAt = -1;

        // Compose the app's network and outbox (AppBoot); the policy's inputs applied
        public static void Compose()
        {
            AppNetwork.Use(new NetworkService(() => (int)Application.internetReachability) { CardOpen = CardOpen },
                new OutboxStore(() => DeviceStateStore.Root, () => AppNetwork.Service != null ? AppNetwork.Service.State : NetState.Wifi));
            AppPolicyHost.Apply();
            // - the first reading at boot: it shows nothing, and a drop after it is told
            AppNetwork.Service.Poll();
        }

        // A card open on the main screen now (read at a network change only)
        public static bool CardOpen()
        {
            var host = FindFirstObjectByType<PoiCardHost>();
            return host != null && host.Sheet != null && host.Sheet.IsOpen;
        }

        private void Update()
        {
            // - the visit pack's download follows the network and moves on (its source's frame)
            AppPacks.Service?.Tick(Time.unscaledDeltaTime);
            var network = AppNetwork.Service;
            if (network == null) return;
            network.Tick((long)(Time.unscaledTimeAsDouble * 1000.0));
            if (Time.unscaledTime < _nextPoll) return;
            _nextPoll = Time.unscaledTime + PollEveryS;
            network.Poll();
        }

        private void OnApplicationFocus(bool focus)
        {
            if (focus) AppNetwork.Service?.Poll();
        }

        // Away: from the pause to the return, on the wall clock (the app's own time stops in the background)
        private void OnApplicationPause(bool paused)
        {
            long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            if (paused) _pausedAt = now;
            else if (_pausedAt >= 0)
            {
                AppVisitHost.Away(now - _pausedAt);
                _pausedAt = -1;
            }
        }
    }
}
