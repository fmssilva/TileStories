using System;
using UnityEngine;

namespace TileStories.DevTools
{
    // A dev panel section's frame clock and coroutine host.
    // A dev panel section's frame clock: every frame's tick and a host for its coroutines (the frame-time run, the tracking log, the
    // contrast capture). One hidden object per section, made on first use, kept across scenes, destroyed with Dispose.
    public sealed class DevTicker : MonoBehaviour
    {
        public event Action Tick;

        // A new ticker named for its section
        public static DevTicker Make(string name)
        {
            var host = new GameObject(name);
            if (Application.isPlaying) DontDestroyOnLoad(host);
            return host.AddComponent<DevTicker>();
        }

        private void Update() => Tick?.Invoke();

        // Destroy the ticker and its object
        public void Dispose()
        {
            Tick = null;
            if (Application.isPlaying) Destroy(gameObject); else DestroyImmediate(gameObject);
        }
    }
}
