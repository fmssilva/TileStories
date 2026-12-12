using System.Collections.Generic;

namespace TileStories.Media
{
    // One playback at a time (MD-27, MD-364), pure. Decided from how each player stood before a change and
    // how it stands now, so only the one that just STARTED wins; if several start in the same step, the first video does (the visitor's
    // last tap was on the picture), else the first. Every other player still playing is paused. Nothing is stopped: a paused one resumes
    // where it was when the visitor asks for it again. MediaService runs it over its players; the card's two players (CardSoundCoordinator)
    // use the two-player form until U-MD7 folds them into the service.
    // The Guide's voice is one more player (MD-506, 527): a voice that starts wins over any media (they pause and are remembered);
    // media the visitor starts while it talks wins over the voice (DC-199: the visitor first); when the voice ends and nothing plays,
    // only what the voice paused resumes (ResumeAfterVoice), never what the visitor paused. Muted loops and Animate never play.
    public static class PlaybackRule
    {
        // One player: was it playing before the change, is it playing now, is it a video, is it the Guide's voice (a muted loop never
        // counts as playing)
        public readonly struct Player
        {
            public readonly bool Was;
            public readonly bool Now;
            public readonly bool IsVideo;
            public readonly bool IsVoice;

            public Player(bool was, bool now, bool isVideo, bool isVoice = false)
            {
                Was = was;
                Now = now;
                IsVideo = isVideo;
                IsVoice = isVoice;
            }
        }

        // The players to pause, by index (none started: none)
        public static List<int> Pause(IReadOnlyList<Player> players)
        {
            var pause = new List<int>();
            int winner = Winner(players);
            if (winner < 0) return pause;
            for (int i = 0; i < players.Count; i++)
                if (i != winner && players[i].Now) pause.Add(i);
            return pause;
        }

        // The one that just started and keeps playing (-1: none started): a voice first, then the first video, then the first
        public static int Winner(IReadOnlyList<Player> players)
        {
            int first = -1, video = -1;
            for (int i = 0; i < (players?.Count ?? 0); i++)
            {
                if (!players[i].Now || players[i].Was) continue;
                if (players[i].IsVoice) return i;
                if (players[i].IsVideo && video < 0) video = i;
                if (first < 0) first = i;
            }
            return video >= 0 ? video : first;
        }

        // When a voice has just stopped and nothing plays: the players to resume, by index = those the voice paused (`pausedByVoice`)
        // that are still quiet; else none
        public static List<int> ResumeAfterVoice(IReadOnlyList<Player> players, IEnumerable<int> pausedByVoice)
        {
            var resume = new List<int>();
            bool voiceEnded = false;
            for (int i = 0; i < (players?.Count ?? 0); i++)
            {
                if (players[i].Now) return resume;
                if (players[i].IsVoice && players[i].Was) voiceEnded = true;
            }
            if (!voiceEnded) return resume;
            foreach (int i in pausedByVoice ?? new int[0])
                if (i >= 0 && i < players.Count && !players[i].IsVoice && !resume.Contains(i)) resume.Add(i);
            resume.Sort();
            return resume;
        }

        // The card's two players (audio, video): what to pause
        public enum Step
        {
            None,
            PauseAudio,
            PauseVideo,
        }

        // `videoPlaying`: the visitor's video plays (a header's muted loop is never a reason to pause anything)
        public static Step Decide(bool audioWasPlaying, bool audioPlaying, bool videoWasPlaying, bool videoPlaying)
        {
            var pause = Pause(new[] { new Player(audioWasPlaying, audioPlaying, false), new Player(videoWasPlaying, videoPlaying, true) });
            if (pause.Contains(0)) return Step.PauseAudio;
            if (pause.Contains(1)) return Step.PauseVideo;
            return Step.None;
        }
    }
}
