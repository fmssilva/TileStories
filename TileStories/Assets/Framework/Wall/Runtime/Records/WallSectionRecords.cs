// Wall section records: a section's span, name and finds
using System.Collections.Generic;
using TileStories.Data;

namespace TileStories.Wall
{
    // What the section and zone rules read of a place (the host fills it from POIData: its position's x in wall units, whether it has
    // a card and whether it is coming soon, its name in the Editor's language). The Lab's zonePlaces {id, x, card, soon}.
    public sealed class WallPlaceFacts
    {
        public readonly string Id;
        public readonly string Name;
        public readonly double X;
        public readonly double Y;
        public readonly bool Card;
        public readonly bool Soon;

        public WallPlaceFacts(string id, double x, double y = 0, bool card = false, bool soon = false, string name = null)
        {
            Id = id ?? "";
            X = x;
            Y = y;
            Card = card;
            Soon = soon;
            Name = string.IsNullOrEmpty(name) ? Id : name;
        }
    }

    // A section in wall order: its band [X0, X1] in wall units and its zone (the Lab's zoneSections {id, x0, x1, z})
    public sealed class WallSection
    {
        public readonly string Id;
        public readonly double X0;
        public readonly double X1;
        public readonly ZoneData Zone;

        public WallSection(string id, double x0, double x1, ZoneData zone)
        {
            Id = id;
            X0 = x0;
            X1 = x1;
            Zone = zone;
        }

        public double Width => X1 - X0;
        public double Mid => (X0 + X1) / 2;
    }

    // One band of a cut (the Lab's zonesCut {id, kind, x1, spot:{x}, from}): its edges, its standing spot's x in its middle, and
    // the place ids its name comes from
    public sealed class CutBand
    {
        public readonly string Id;
        public readonly double X0;
        public readonly double X1;
        public readonly double SpotX;
        public readonly IReadOnlyList<string> From;

        public CutBand(string id, double x0, double x1, double spotX, IReadOnlyList<string> from)
        {
            Id = id;
            X0 = x0;
            X1 = x1;
            SpotX = spotX;
            From = from;
        }
    }

    // A find: the find zones sharing a tag, in the order the tags first come (the Lab's zoneFinds {id, zones, home}). Its home is its
    // first zone: its section is the find's set, its words are the find's
    public sealed class WallFind
    {
        public readonly string Id;
        public readonly List<string> Zones = new List<string>();
        public readonly ZoneData Home;

        public WallFind(string id, ZoneData home)
        {
            Id = id;
            Home = home;
        }
    }
}
