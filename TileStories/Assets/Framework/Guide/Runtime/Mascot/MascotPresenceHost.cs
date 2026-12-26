// Keeps the one Azu where MascotPresence says; a move is a jump.
using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Guide
{
    public sealed class MascotPresenceHost
    {
        private TsAvatarButton _holder;
        private bool _flying;
        private int _jumps;

        public MascotPresenceHost(MascotJumpView jump) => Jump = jump;

        public MascotJumpView Jump { get; }
        public MascotPlace Place { get; private set; } = MascotPlace.Home;
        public TsAvatarButton Holder => _flying ? null : _holder;
        public Func<Vector2?> HomeAt { get; set; } = () => null;
        public Func<Vector2?> OutAt { get; set; } = () => null;
        public Func<Vector2?> WallAt { get; set; } = () => null;
        public Func<bool> Playful { get; set; } = ThemeController.IsPlayful;

        public void Tick(AvatarSlots slots, PresenceInput facts)
        {
            facts.MiniShown = slots.AnySeen(AvatarSlots.Mini);
            facts.FloatShown = slots.AnySeen(AvatarSlots.Float);
            facts.BarShown = slots.AnySeen(AvatarSlots.Bar);
            var place = MascotPresence.Holder(facts);
            string slot = MascotPresence.Slot(place);
            var button = slot != null ? slots.FirstSeen(slot) : null;
            if (slot != null && button == null)
            {
                slots.Hold(_flying || !AvatarSlots.Seen(_holder) ? null : _holder);
                return;
            }
            if (place != Place || button != _holder) Move(place, button);
            slots.Hold(_flying ? null : _holder);
        }

        private void Move(MascotPlace place, TsAvatarButton button)
        {
            var from = At(Place, _holder);
            var to = At(place, button);
            var motion = MotionRule.LevelOf(UiMotion.LevelAt(Jump?.Host));
            var kind = MascotPresence.Moves(Place, place, from.HasValue && to.HasValue, motion);
            float size = Mathf.Max(Size(_holder), Size(button));
            Place = place;
            _holder = button;
            if (kind == MascotJump.None || Jump?.Host.panel == null)
            {
                Jump?.Finish();
                _flying = false;
                return;
            }
            Jump.Finish();
            _flying = true;
            int jump = ++_jumps;
            Jump.Play(Jump.Host.WorldToLocal(from.Value), Jump.Host.WorldToLocal(to.Value), size, kind,
                MascotPresence.Lines(kind, Playful(), motion), () => { if (jump == _jumps) _flying = false; });
        }

        private Vector2? At(MascotPlace place, TsAvatarButton button)
        {
            if (button != null) return AvatarSlots.Seen(button) ? button.worldBound.center : (Vector2?)null;
            return place == MascotPlace.Home ? HomeAt() : place == MascotPlace.Out ? OutAt() : place == MascotPlace.Wall ? WallAt() : null;
        }

        public static TsAvatarButton Home(AvatarSlots slots, PresenceInput facts)
        {
            facts.OnCard = false;
            facts.MiniShown = slots.AnySeen(AvatarSlots.Mini);
            facts.FloatShown = slots.AnySeen(AvatarSlots.Float);
            facts.BarShown = slots.AnySeen(AvatarSlots.Bar);
            string slot = MascotPresence.Slot(MascotPresence.Holder(facts));
            return slot != null ? slots.FirstSeen(slot) : null;
        }

        private static float Size(TsAvatarButton b) => b != null ? AvatarBadgeRule.Px(b.Size) : AvatarBadgeRule.Px(AvatarBadgeRule.M);
    }
}
