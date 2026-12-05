using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Guide
{
    // Ticks the guide's voice players each frame, in Update.
    // Ticks the guide's voice players each frame, in Update: before any coroutine resumes in that frame, so a frame's head and lit words
    // are settled when a waiter (a view, a test) reads them. One per GameObject that hosts a GuideVoiceService.
    public sealed class GuideVoiceTicker : MonoBehaviour
    {
        private readonly List<GuideVoicePlayer> _players = new List<GuideVoicePlayer>();

        // The ticker on `host`, added on first use
        public static GuideVoiceTicker Of(GameObject host)
        {
            var t = host.GetComponent<GuideVoiceTicker>();
            return t != null ? t : host.AddComponent<GuideVoiceTicker>();
        }

        // Tick `player` from now on (once)
        public void Add(GuideVoicePlayer player)
        {
            if (player != null && !_players.Contains(player)) _players.Add(player);
        }

        // Stop ticking `player`
        public void Remove(GuideVoicePlayer player) => _players.Remove(player);

        private void Update()
        {
            for (int i = 0; i < _players.Count; i++) _players[i].Tick();
        }
    }
}
