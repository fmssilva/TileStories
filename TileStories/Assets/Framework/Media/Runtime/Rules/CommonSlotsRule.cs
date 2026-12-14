using System.Collections.Generic;
using TileStories.Data;

namespace TileStories.Media
{
    // The item page's base bar (the bottom floor, MD-475, 476, 254, 524), pure: four fixed places, always in this order, each an id or
    // "" (an empty place: On the wall and Full never move, MD-476). Ids only; the look is the skin's (U-MD6b).
    //   - animate: an animation, or a picture or 3D with at least one animation playing over it (Count = N, «Animate · N»)
    //   - compose: every kind but a 360 (a room, not a flat picture, MD-254)
    //   - on_the_wall: only when the record says where it goes in the world (world.verb set; Architect 12 Dec)
    //   - full: Full screen; a 360's is step_in
    public static class CommonSlotsRule
    {
        public const string Animate = "animate", Compose = "compose", OnTheWall = "on_the_wall", Full = "full", StepIn = "step_in";
        public const int Places = 4;

        public readonly struct Slot
        {
            public readonly string Id;
            public readonly int Count;

            public Slot(string id, int count = 0)
            {
                Id = id ?? "";
                Count = count;
            }

            public bool IsEmpty => Id == "";

            public override string ToString() => Id == "" ? "_" : Count > 0 ? Id + "·" + Count : Id;
        }

        // The four places for `record`; `animationsOver` = the animations that play over it (AnimationsOver)
        public static Slot[] Of(MediaRecord record, int animationsOver)
        {
            var slots = new[] { new Slot(""), new Slot(""), new Slot(""), new Slot("") };
            if (record == null) return slots;
            string kind = MediaKindsRule.KindOf(record);
            if (kind == MediaRecordKinds.Animation) slots[0] = new Slot(Animate);
            else if ((kind == MediaRecordKinds.Picture || kind == MediaRecordKinds.Model) && animationsOver > 0) slots[0] = new Slot(Animate, animationsOver);
            if (kind != MediaRecordKinds.Panorama) slots[1] = new Slot(Compose);
            if (HasWallPlace(record)) slots[2] = new Slot(OnTheWall);
            slots[3] = new Slot(kind == MediaRecordKinds.Panorama ? StepIn : Full);
            return slots;
        }

        // The record says where it goes in the world (the one reader: this bar, the gallery's gold dots and its "N on the wall")
        public static bool HasWallPlace(MediaRecord record) => !string.IsNullOrEmpty(record?.world?.verb);

        // How many animations play over `record`: the animation records whose base is its id (base.m, with or without «m:»)
        public static int AnimationsOver(IEnumerable<MediaRecord> records, MediaRecord record)
        {
            if (record == null || string.IsNullOrEmpty(record.id)) return 0;
            int n = 0;
            foreach (var r in records ?? new List<MediaRecord>())
            {
                if (r == null || r == record || r.kind != MediaRecordKinds.Animation) continue;
                string m = r.animation?.@base?.m ?? "";
                if (m.StartsWith("m:")) m = m.Substring(2);
                if (m == record.id) n++;
            }
            return n;
        }
    }
}
