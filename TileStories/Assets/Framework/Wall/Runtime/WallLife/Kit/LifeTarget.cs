// Where a Wall life recipe plays: wall, zone, place, item, photo.
// Content only (which, never how it looks). Wall, zone and place are wall-bound (they wait while the wall is lost); an item and a photo keep playing.
// An item or a photo is a picture shown on a host in the world (the item page in PagePlace.World, the postcard), its size in cm.
using UnityEngine;
using TileStories.Data;

namespace TileStories.Wall
{
    public readonly struct LifeTarget
    {
        public readonly LifeTargetKind Kind;
        public readonly WallSession Session;
        public readonly string Id;
        public readonly Texture Picture;
        public readonly Texture Plate;
        public readonly Transform Host;
        public readonly Vector2 SizeCm;
        public readonly WallShape Part;

        private LifeTarget(LifeTargetKind kind, WallSession session, string id, Texture picture, Texture plate, Transform host, Vector2 sizeCm, WallShape part)
        {
            Kind = kind;
            Session = session;
            Id = id ?? "";
            Picture = picture;
            Plate = plate;
            Host = host;
            SizeCm = sizeCm;
            Part = part;
        }

        public bool WallBound => Kind == LifeTargetKind.Wall || Kind == LifeTargetKind.Zone || Kind == LifeTargetKind.Place;

        public static LifeTarget Wall(WallSession session) => new LifeTarget(LifeTargetKind.Wall, session, "", null, null, null, default, null);

        public static LifeTarget Zone(WallSession session, string key) => new LifeTarget(LifeTargetKind.Zone, session, key, null, null, null, default, null);

        public static LifeTarget Place(WallSession session, string placeId, Texture plate = null) =>
            new LifeTarget(LifeTargetKind.Place, session, placeId, null, plate, null, default, null);

        public static LifeTarget Item(WallSession session, Texture picture, Transform host, Vector2 sizeCm, WallShape part = null, Texture plate = null) =>
            new LifeTarget(LifeTargetKind.Item, session, "", picture, plate, host, sizeCm, part);

        public static LifeTarget Photo(WallSession session, Texture picture, Transform host, Vector2 sizeCm, WallShape part = null) =>
            new LifeTarget(LifeTargetKind.Photo, session, "", picture, null, host, sizeCm, part);

        public override string ToString() => Kind + (Id != "" ? " " + Id : "");
    }
}
