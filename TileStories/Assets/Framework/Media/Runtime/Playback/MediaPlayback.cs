using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Media
{
    // The app's ONE playback loop (MD-27, 311, 556), plain C#: every player that sounds (the card's audio and video owners, a Media page's
    // video, audio or animation, the Guide's voice) registers with Play and leaves with Release; on each change PlaybackRule decides and
    // this pauses the others. MediaService holds the session's one (MediaService.Playback); a host with no MediaService (the card's
    // Phase A gallery) builds its own. The Guide's voice pauses what plays and resumes only what it paused (MD-506, 527).
    public sealed class MediaPlayback : IDisposable
    {
        private readonly List<IMediaPlayer> _players = new List<IMediaPlayer>();
        private readonly List<bool> _was = new List<bool>();
        private readonly List<IMediaPlayer> _pausedByVoice = new List<IMediaPlayer>();

        // Raised when a player started or stopped (not on its progress ticks)
        public event Action Changed;

        // The player that plays now (null: none)
        public IMediaPlayer Playing => _players.FirstOrDefault(p => p.Playing);

        // Keep this player to the one playback
        public void Play(IMediaPlayer player)
        {
            if (player == null || _players.Contains(player)) return;
            _players.Add(player);
            _was.Add(player.Playing);
            player.Changed += Evaluate;
            Evaluate();
        }

        // Let a player go (its page or its owner went)
        public void Release(IMediaPlayer player)
        {
            int i = _players.IndexOf(player);
            if (i < 0) return;
            player.Changed -= Evaluate;
            _players.RemoveAt(i);
            _was.RemoveAt(i);
            _pausedByVoice.Remove(player);
        }

        public void Dispose()
        {
            foreach (var p in _players) p.Changed -= Evaluate;
            _players.Clear();
            _was.Clear();
            _pausedByVoice.Clear();
        }

        private void Evaluate()
        {
            // - a progress tick moves no player in or out of Playing: nothing to decide (the audio raises Changed every frame)
            bool moved = false;
            for (int i = 0; i < _players.Count && !moved; i++) moved = _players[i].Playing != _was[i];
            if (!moved) return;
            var players = _players.Select((p, i) => new PlaybackRule.Player(_was[i], p.Playing, p.IsVideo, p.IsVoice)).ToList();
            // - remember the new state BEFORE pausing: the pause raises Changed again, and that nested call must see the settled state
            for (int i = 0; i < players.Count; i++) _was[i] = players[i].Now;
            // - a remembered player the visitor played or paused himself is his again (never resumed by the voice)
            for (int i = 0; i < players.Count; i++) if (players[i].Was != players[i].Now) _pausedByVoice.Remove(_players[i]);
            var resume = PlaybackRule.ResumeAfterVoice(players, _pausedByVoice.Select(p => _players.IndexOf(p)));
            int winner = PlaybackRule.Winner(players);
            bool voice = winner >= 0 && players[winner].IsVoice;
            if (winner >= 0 && !voice) _pausedByVoice.Clear();
            foreach (int i in PlaybackRule.Pause(players))
            {
                var p = _players[i];
                p.Pause();
                if (voice && !_pausedByVoice.Contains(p)) _pausedByVoice.Add(p);
            }
            var toResume = resume.Select(i => _players[i]).ToList();
            foreach (var p in toResume) _pausedByVoice.Remove(p);
            foreach (var p in toResume) p.Resume();
            Changed?.Invoke();
        }
    }
}
