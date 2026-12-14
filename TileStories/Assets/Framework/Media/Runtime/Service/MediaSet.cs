using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Data;

namespace TileStories.Media
{
    // The client contract (MD-28, 244): a subject hands its set, never draws a Media piece. Subject = "poi:<id>" (a place) or "wall"
    // (the whole wall; a route and a zone are planned, MD-29/38). Items = its records in its order. Stages (the presentations it offers;
    // empty = all) and Axis (the time axis its periods read; "" = the wall's Years axis) are filled by U-MD3/U-MD4.
    public sealed class MediaSet
    {
        public const string PlacePrefix = "poi:", Wall = "wall";

        public readonly string Subject;
        public readonly IReadOnlyList<MediaRecord> Items;
        public readonly IReadOnlyList<string> Stages;
        public readonly string Axis;

        public MediaSet(string subject, IReadOnlyList<MediaRecord> items, IReadOnlyList<string> stages = null, string axis = "")
        {
            Subject = subject ?? "";
            Items = items ?? new List<MediaRecord>();
            Stages = stages ?? new List<string>();
            Axis = axis ?? "";
        }

        public static readonly MediaSet Empty = new MediaSet("", new List<MediaRecord>());
    }

    // Where a Media page opened from (MD-143, 326): Path = the show address of the piece it grew from (a block, a marker, a tab); Element
    // = that piece on the screen (null in the world); Point = the point the visitor came from ("" none; MD-407, state only until the
    // developer's answer: back returns to the origin with it chosen). Close hands it back and the caller runs UiEffects.CloseToOrigin.
    // Way = the way in (MD-326; MediaEntryRule reads where it lands and which list); None = an open that names no way (IMediaPort).
    public sealed class MediaOrigin
    {
        public enum Kind { None, CardBar, CardBlock, SeeAll, OnTap, GuideShow, Link, WallPin, TourStop, GalleryTile }

        public readonly string Path;
        public readonly VisualElement Element;
        public readonly string Point;
        public readonly Kind Way;

        public MediaOrigin(string path, VisualElement element = null, string point = "", Kind way = Kind.None)
        {
            Path = path ?? "";
            Element = element;
            Point = point ?? "";
            Way = way;
        }
    }
}
