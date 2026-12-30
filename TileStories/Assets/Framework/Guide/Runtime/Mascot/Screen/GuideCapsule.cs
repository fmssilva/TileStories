// The guide capsule: the App tab's Avatar button wearing the mascot, its ring the tour's progress; a tap pauses or resumes.
using System;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Guide
{
    public sealed class GuideCapsule : TsAvatarButton
    {
        public const string Block = "guide-capsule";

        public GuideCapsule() : base() => DressAsGuide();

        public GuideCapsule(string size) : base(size) => DressAsGuide();

        private void DressAsGuide()
        {
            AddToClassList(Block);
            MascotProfile.Dress(Face);
            State = AvatarState.Talk;
            TsClock.Tick(this, () => { if (State == AvatarState.Talk) Level = LevelNow(); }, paint: true);
        }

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
