// Keeps the one Azu where MascotPresence says, frame by frame: the holder's button wears his face, every other the ✦; a move is a jump.
using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Guide
{
    // DC-192 on the screen. The app's composition root fills the Avatar buttons by slot each frame (AvatarSlots: the Card's and the
    // Guide's) and gives the facts only it can read (a panel open, the guide showing, the recorder); this host asks MascotPresence who
    // holds Azu, gives the face to the first button of that slot on the screen and the ✦ to every other one, and when the holder changes
    // between two places on the screen plays the jump (MascotJumpView) -- the new button keeps the ✦ until he lands in it. Where he is now
    // is visit state for this session only, never saved. Home has no button: on the main screen it is the spot HomeAt gives.
    public sealed class MascotPresenceHost
    {
        private TsAvatarButton _holder;
        private bool _flying;
        private int _jumps;

        public MascotPresenceHost(MascotJumpView jump) => Jump = jump;

        public MascotJumpView Jump { get; }
        public MascotPlace Place { get; private set; } = MascotPlace.Home;
        // The button wearing his face now (null: at home, out, on the wall, switched off, or in the air)
        public TsAvatarButton Holder => _flying ? null : _holder;
        // Home's spot on the screen (panel space), null when the screen shows no home
        public Func<Vector2?> HomeAt { get; set; } = () => null;
        // Where he stands out on the card (AzuOnCardView, panel space), null when not on the screen: his jumps out and back start there
        public Func<Vector2?> OutAt { get; set; } = () => null;
        // Where he stands on the wall (U-DC21, panel space), null when not on the screen: his jumps to and from the wall start there
        public Func<Vector2?> WallAt { get; set; } = () => null;
        // Playful wears the motion lines and the dust (the style the app shows)
        public Func<bool> Playful { get; set; } = () => ThemeController.StyleShown == "balloons";

        public void Tick(AvatarSlots slots, PresenceInput facts)
        {
            facts.MiniShown = slots.AnySeen(AvatarSlots.Mini);
            facts.FloatShown = slots.AnySeen(AvatarSlots.Float);
            facts.BarShown = slots.AnySeen(AvatarSlots.Bar);
            var place = MascotPresence.Holder(facts);
            string slot = MascotPresence.Slot(place);
            var button = slot != null ? slots.FirstSeen(slot) : null;
            // - the new holder's button is not on the screen yet (a panel opening, not laid out): he waits where he is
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
            var kind = MascotPresence.Moves(Place, place, from.HasValue && to.HasValue, ThemeController.Motion);
            float size = Mathf.Max(Size(_holder), Size(button));
            Place = place;
            _holder = button;
            if (kind == MascotJump.None || Jump?.panel == null)
            {
                Jump?.Finish();
                _flying = false;
                return;
            }
            Jump.Finish();
            _flying = true;
            int jump = ++_jumps;
            Jump.Play(Jump.WorldToLocal(from.Value), Jump.WorldToLocal(to.Value), size, kind,
                MascotPresence.Lines(kind, Playful(), ThemeController.Motion), () => { if (jump == _jumps) _flying = false; });
        }

        // A place's point on the screen: its button's centre, home's spot, the card's spot, the wall's spot, else none
        private Vector2? At(MascotPlace place, TsAvatarButton button)
        {
            if (button != null) return AvatarSlots.Seen(button) ? button.worldBound.center : (Vector2?)null;
            return place == MascotPlace.Home ? HomeAt() : place == MascotPlace.Out ? OutAt() : place == MascotPlace.Wall ? WallAt() : null;
        }

        // The button that would hold him were he not out on the card (DC-193: the drop zone is round it); null when none is on the screen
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
