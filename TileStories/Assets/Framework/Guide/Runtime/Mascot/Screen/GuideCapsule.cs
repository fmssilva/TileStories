// The guide capsule: the App tab's Avatar button wearing the mascot, its ring the tour's progress; a tap pauses or resumes.
using UnityEngine;
using TileStories.Services;

namespace TileStories.Guide
{
    // The guide capsule (App > 1.3.4 The guide capsule; DC-57): the guide's Avatar button (TsAvatarButton) in the Mini (S) and the card's
    // guide strip (M), dressed with the mascot (MascotProfile). Passive: it holds no tour state; its host sets Progress and Paused each tick
    // and hears the tap. Talking, the voice moves its ring and face on the wave's own pattern (GuideVoiceWave.Level: a voice, never a meter).
    public sealed class GuideCapsule : TsAvatarButton
    {
        public const string Block = "guide-capsule";
        private const long FrameMs = 60;

        public GuideCapsule() : this(AvatarBadgeRule.S) { }

        public GuideCapsule(string size) : base(size)
        {
            AddToClassList(Block);
            MascotProfile.Dress(Face);
            State = AvatarState.Talk;
            schedule.Execute(() => { if (State == AvatarState.Talk) Level = GuideVoiceWave.Level(Time.realtimeSinceStartup); }).Every(FrameMs);
        }

        public bool Paused
        {
            get => State == AvatarState.Pause;
            set { if (value != Paused) State = value ? AvatarState.Pause : AvatarState.Talk; }
        }
    }
}
