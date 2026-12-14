using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Media
{
    // Media's show targets (MD-411, 425; the empty extension point U-DC15 left): the ONE resolver of m: (a media item), d: (a point on a
    // picture or in time: a record's regions) and p: (a point of a 3D or a 360). AppShowTargets registers it beside the card's and the
    // wall's.
    //   - m:<digits> under a block = the block's picture: the card builds it (blockPicture, handed in by the composition root).
    //   - m:<record id> under a place (poi:) or the wall (w:) = the record's item node when the record is in that subject's set, explicit
    //     or implicit (setOf); not in it → an error naming the set's items. Kind "item", its file as Asset. Its reach is a Link and its
    //     show opens the item (openItem: the guide's GuideShow way, MD-326); a record that is a card tile (the Best of) is reached through
    //     the card instead (ShowTargetRegistry.Expand finds it under its section and block). Without openItem: no reach nor show.
    //   - d:<id> under any node with an Asset = a region of that file's record: the node's own sub-box (Within: the card's detail with
    //     its corners) or a plain point node. p:<id> under a 3D's or 360's item = its point. A plain point's show moves the open item page
    //     to it (showPoint: MediaService.Follow, the page's gold corners).
    //   - "@x,y,w,h" under an m: node = the node's own area (Within), as the card drew it before.
    //   - An unknown id: no error text, so the registry names the points that exist.
    public sealed class MediaShowTargets : IShowResolver
    {
        public static readonly IReadOnlyList<string> Prefixes = new[] { ShowTarget.Media, ShowTarget.Detail, ShowTarget.Point };
        public const string ItemKind = "item", PointKind = "point";

        private readonly Func<IReadOnlyList<MediaRecord>> _records;
        private readonly Func<string, MediaSet> _setOf;
        private readonly Func<ShowNode, string, ShowNode> _blockPicture;
        private readonly Func<string, string, bool> _openItem;
        private readonly Func<string, bool> _showPoint;

        public MediaShowTargets(Func<IReadOnlyList<MediaRecord>> records, Func<string, MediaSet> setOf, Func<ShowNode, string, ShowNode> blockPicture,
            Func<string, string, bool> openItem = null, Func<string, bool> showPoint = null)
        {
            _openItem = openItem;
            _showPoint = showPoint;
            _records = records ?? (() => Array.Empty<MediaRecord>());
            _setOf = setOf ?? (_ => MediaSet.Empty);
            _blockPicture = blockPicture ?? ((_, __) => null);
        }

        public void RegisterInto(ShowTargetRegistry registry)
        {
            foreach (string prefix in Prefixes) registry.Register(prefix, this);
        }

        public ShowNode Resolve(ShowNode parent, ShowTarget.Segment segment, out string error)
        {
            error = "";
            if (parent == null) { error = segment + " sits under a place, the wall or a block"; return null; }
            if (segment.IsArea)
            {
                var area = parent.Within(ShowTarget.Area, segment.Id, parent.Name, segment.Rect);
                if (area == null) error = "an area sits in a block or a picture, not in " + parent.Name;
                return area;
            }
            switch (segment.Prefix)
            {
                case ShowTarget.Media:
                    if (parent.Prefix == ShowTarget.Block) return _blockPicture(parent, segment.Id);
                    string subject = SubjectOf(parent);
                    if (subject == null) { error = "an item sits under a place, the wall or a block, not under " + parent.Name; return null; }
                    var items = (_setOf(subject)?.Items ?? Array.Empty<MediaRecord>()).Where(r => r != null && !string.IsNullOrEmpty(r.id)).ToList();
                    var record = items.FirstOrDefault(r => r.id == segment.Id);
                    if (record == null)
                    {
                        error = "no " + segment + " in " + parent.Name + "; " + (items.Count > 0
                            ? "there is: " + string.Join(", ", items.Select(r => ItemName(r) + " (m:" + r.id + ")")) : "there is none");
                        return null;
                    }
                    return ItemNode(parent, record, subject);
                case ShowTarget.Detail:
                    if (string.IsNullOrEmpty(parent.Asset) && parent.Kind != ItemKind) { error = "a detail sits under a picture"; return null; }
                    return PointsUnder(parent).FirstOrDefault(n => n.Prefix == ShowTarget.Detail && n.Id == segment.Id);
                case ShowTarget.Point:
                    var under = RecordUnder(parent);
                    if (parent.Kind != ItemKind || under == null || (under.kind != MediaRecordKinds.Model && under.kind != MediaRecordKinds.Panorama))
                    {
                        error = segment + " is a point of a 3D or a 360 and sits under its item (m:<record>), not under " + parent.Name
                            + " - the Media domain resolves p:";
                        return null;
                    }
                    return PointsUnder(parent).FirstOrDefault(n => n.Prefix == ShowTarget.Point && n.Id == segment.Id);
            }
            error = "Media does not resolve " + segment.Prefix + ":";
            return null;
        }

        // A picture's or an item's points (an item of a place or the wall lists nothing: its items are reached by id)
        public IReadOnlyList<ShowNode> Children(ShowNode node) =>
            node != null && node.Prefix == ShowTarget.Media ? PointsUnder(node) : (IReadOnlyList<ShowNode>)Array.Empty<ShowNode>();

        // ---- nodes ----

        // The subject a place's or the wall's root names ("poi:<id>", "wall"); null under anything else
        private static string SubjectOf(ShowNode parent)
        {
            var at = ShowTarget.Parse(parent.Path);
            if (at == null || at.Count != 1) return null;
            if (parent.Prefix == ShowTarget.Place) return MediaSet.PlacePrefix + parent.Id;
            if (parent.Prefix == ShowTarget.Wall) return MediaSet.Wall;
            return null;
        }

        private ShowNode ItemNode(ShowNode parent, MediaRecord record, string subject)
        {
            Func<bool> open = _openItem != null ? () => _openItem(subject, record.id) : (Func<bool>)null;
            return new ShowNode
            {
                Path = ShowTarget.Child(parent.Path, ShowTarget.Media, record.id), Prefix = ShowTarget.Media, Id = record.id, Kind = ItemKind,
                Name = ItemName(record), Reach = open != null ? new Reach(ReachKind.Link, null, open, open) : Reach.None, InView = false,
                Asset = RegionLookupRule.Key(record.file), Show = open != null ? says => open() : (Func<string, bool>)(_ => false),
            };
        }

        // The record a node shows: an item by its id, a picture by its file
        private MediaRecord RecordUnder(ShowNode node)
        {
            if (node == null) return null;
            var records = _records() ?? Array.Empty<MediaRecord>();
            if (node.Kind == ItemKind) return records.FirstOrDefault(r => r != null && r.id == node.Id);
            return string.IsNullOrEmpty(node.Asset) ? null : RegionLookupRule.RecordOf(records, node.Asset);
        }

        // A node's points: the record's regions (d:, each the node's own sub-box when it draws one, else a plain point) and its 360's
        // and 3D's points (p:, plain)
        private List<ShowNode> PointsUnder(ShowNode node)
        {
            var list = new List<ShowNode>();
            var record = RecordUnder(node);
            if (record == null) return list;
            foreach (var x in MediaPointRule.All(record))
            {
                if (string.IsNullOrEmpty(x.Point.id)) continue;
                string prefix = MediaPointRule.PrefixOf(x.Home);
                string name = RegionLookupRule.Name(x.Point, PlaceText.Visitor);
                var own = prefix == ShowTarget.Detail ? node.Within(prefix, x.Point.id, name, MediaPointRule.RectOf(x.Point)) : null;
                string path = ShowTarget.Child(node.Path, prefix, x.Point.id);
                list.Add(own ?? new ShowNode
                {
                    Path = path, Prefix = prefix, Id = x.Point.id, Kind = PointKind, Name = name,
                    Reach = Reach.None, InView = node.InView, Show = _showPoint != null ? says => _showPoint(path) : (Func<string, bool>)(_ => false),
                });
            }
            return list;
        }

        // An item by its author's name, else its file's name, else its id
        internal static string ItemName(MediaRecord r)
        {
            if (!string.IsNullOrWhiteSpace(r.name)) return r.name;
            string file = RegionLookupRule.Key(r.file);
            int slash = file.LastIndexOf('/');
            string leaf = slash >= 0 ? file.Substring(slash + 1) : file;
            return string.IsNullOrWhiteSpace(leaf) ? r.id : leaf;
        }
    }
}
