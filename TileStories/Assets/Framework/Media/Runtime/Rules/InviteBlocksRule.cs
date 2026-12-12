using System.Collections.Generic;
using TileStories.Data;

namespace TileStories.Media
{
    // The About panel's invitation blocks (MD-118, 529), pure, automatic (the author hides any; the order is the about list's, skin):
    //   - comes_alive «This picture comes alive · N»: N > 0 animations play over it (CommonSlotsRule.AnimationsOver)
    //   - on_its_tiles «On its tiles»: the record says where it goes in the world (world.verb set)
    //   - make_it_yours «Make it yours»: only when Compose exists (the Album, not built yet: hidden until then; the Compose slot stays)
    // The kit's item.invitations off = none (one switch; one invitation hides through `hidden`).
    public static class InviteBlocksRule
    {
        public const string ComesAlive = "comes_alive", OnItsTiles = "on_its_tiles", MakeItYours = "make_it_yours";

        public readonly struct Invite
        {
            public readonly string Id;
            public readonly int Count;

            public Invite(string id, int count = 0)
            {
                Id = id;
                Count = count;
            }

            public override string ToString() => Count > 0 ? Id + "·" + Count : Id;
        }

        public static List<Invite> Of(MediaRecord record, int animationsOver, bool composeExists, string invitations,
            ICollection<string> hidden = null)
        {
            var list = new List<Invite>();
            if (record == null || invitations == MediaKitDefaults.Off) return list;
            if (animationsOver > 0) Add(list, new Invite(ComesAlive, animationsOver), hidden);
            if (!string.IsNullOrEmpty(record.world?.verb)) Add(list, new Invite(OnItsTiles), hidden);
            if (composeExists) Add(list, new Invite(MakeItYours), hidden);
            return list;
        }

        private static void Add(List<Invite> list, Invite invite, ICollection<string> hidden)
        {
            if (hidden == null || !hidden.Contains(invite.Id)) list.Add(invite);
        }
    }
}
