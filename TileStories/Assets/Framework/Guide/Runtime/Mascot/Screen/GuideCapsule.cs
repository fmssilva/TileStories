// The guide capsule: the App tab's Avatar button wearing the mascot, its ring the tour's progress; a tap pauses or resumes.
using System;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Guide
{
    // The guide capsule (App > 1.3.4 The guide capsule; DC-57): the guide's Avatar button (TsAvatarButton) in the Mini (S: the Minor role, DC-357) and the card's
    // guide strip (M, the default), dressed with the mascot (MascotProfile). Passive: it holds no tour state; its host sets Progress and Paused each tick
    // and hears the tap. Talking, the voice moves its ring and face: the clip's own loudness (Voice: GuideVoicePlayer.Level, DC-108), the words
    // alone (no clip yet) on the wave's own pattern (TsVoiceWave.Level), as GuidePanelHost does for the panels.
    public sealed class GuideCapsule : TsAvatarButton
    {
        public const string Block = "guide-capsule";
        private const long FrameMs = 60;

        public GuideCapsule() : base() => DressAsGuide();

        // Kept for callers that still name a size (none in the app: the Mini gives the Minor role, the strip the default)
        public GuideCapsule(string size) : base(size) => DressAsGuide();

        private void DressAsGuide()
        {
            AddToClassList(Block);
            MascotProfile.Dress(Face);
            State = AvatarState.Talk;
            schedule.Execute(() => { if (State == AvatarState.Talk) Level = LevelNow(); }).Every(FrameMs);
        }

        // The voice's level now (0..1; the host hands the tour's player): its clip's loudness, else the wave's pattern
        public Func<float> Voice { get; set; }

        public float LevelNow()
        {
            float level = Voice?.Invoke() ?? 0f;
            return level > 0f ? level : TsVoiceWave.Level(Time.realtimeSinceStartup);
        }

        public bool Paused
        {
            get => State == AvatarState.Pause;
            set { if (value != Paused) State = value ? AvatarState.Pause : AvatarState.Talk; }
        }
    }
}
