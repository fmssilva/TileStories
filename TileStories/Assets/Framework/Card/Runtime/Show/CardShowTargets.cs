using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Card
{
    // The card's show targets (DC-211): the resolver of poi: (a place), s: (a section of its card, the nav model's key) and b: (a block,
    // its key), and "@x,y,w,h" inside a block. A block's pictures (m:<n>, from 0) and their details (d:) are Media's prefixes (MD-411,
    // 425): Media's resolver hands a digit id under a block back here (BlockPicture), and a picture node carries its file (Asset) and
    // builds its own sub-boxes (Within: a detail d: with the corners where the frame shows it, or an area @). The tree comes from the
    // wall's data (the same stack and nav model the card builds), the live parts (rect, in view, reach, show) from the card host when it
    // shows that place. How each is reached: place = the card at Half (SheetStop) · section = its bar item (BarItem) · block = a scroll
    // (Scroll) · picture = Link when its block opens it on a page (a gallery, a video), else None · detail and area = None. Each reach's
    // control is the real element the visitor taps (the bar's item, the picture) and its Go does what that tap does (TsDemoHand.Press:
    // the same pointer events; a scroll: the reading jump, timed by its distance) -- the guide's hand walks them (GuideShowDirector,
    // DC-179). A detail and an area show the camera corners on them (CardShowMark; a detail where the picture's frame shows it,
    // scale-and-crop: RegionRectRule.InFrame); show_media's point (its 0.06 area) a 44 pt frame on its centre; a picture whole, the CTA
    // light round it. AppShowTargets registers it; the Editor's 7.5 table reads it from the data.
    // A media look the card adds (the Best of, the wow block, the strip: BlockStackBuilder.AddMedia over the host's place set) names its
    // tiles by record (m:<record id>, a file with no record by its index; MediaHighlightsRule.Tiles): each a Link (its tap opens the item), its show the gold corners (MD-537).
    // A tile's detail (d:) shows on the item page the tile opened (FollowMedia: the place's m:<record>/d:<detail>). The place's set:
    // setOf (the Editor's table: from the data), else the host's.
    public sealed class CardShowTargets : IShowResolver
    {
        public static readonly IReadOnlyList<string> Prefixes = new[] { ShowTarget.Place, ShowTarget.Section, ShowTarget.Block };
        public const string PlaceKind = "place", SectionKind = "section", BlockKind = "block", MediaKind = "media", DetailKind = "detail", AreaKind = "area";

        // The block kinds whose pictures open a page (their reach is a Link)
        public static readonly IReadOnlyList<string> LinkKinds = new[] { BuiltInBlocks.GalleryKind, BuiltInBlocks.VideoKind };

        private readonly Func<IReadOnlyList<POIData>> _places;
        private readonly Func<CardSettings> _settings;
        private readonly Func<PoiCardHost> _host;
        private readonly Func<string, MediaSet> _setOf;

        public CardShowTargets(Func<IReadOnlyList<POIData>> places, Func<CardSettings> settings, Func<PoiCardHost> host = null,
            Func<string, MediaSet> setOf = null)
        {
            _places = places ?? (() => Array.Empty<POIData>());
            _settings = settings ?? (() => null);
            _host = host ?? (() => null);
            _setOf = setOf ?? (subject => _host()?.MediaSetOf(subject));
        }

        // The running app's: the scene's card host (its wall's places and settings)
        public static CardShowTargets OfScene()
        {
            PoiCardHost Host() => UnityEngine.Object.FindFirstObjectByType<PoiCardHost>();
            return new CardShowTargets(() => Host()?.Places, () => Host()?.Settings, Host);
        }

        public void RegisterInto(ShowTargetRegistry registry)
        {
            foreach (string prefix in Prefixes) registry.Register(prefix, this);
        }

        // The path of what is in view on the open card: its place, the section the bar marks, the block at the reading line ("" off the
        // card, and in the Mini: no block of it is in view there, so a tour step never walks the card up out of the Mini)
        public static string Here(PoiCardHost host)
        {
            if (host == null || host.Sheet == null || !host.Sheet.IsOpen || string.IsNullOrEmpty(host.ShownPoiId)) return "";
            if (host.FlowOn && (host.FlowPlace == CardFlowRule.Place.Mini || host.FlowPlace == CardFlowRule.Place.Closed)) return "";
            var seen = host.WhatIsInView();
            string path = ShowTarget.Child("", ShowTarget.Place, host.ShownPoiId);
            if (seen.Section != "") path = ShowTarget.Child(path, ShowTarget.Section, seen.Section);
            if (seen.Block != "") path = ShowTarget.Child(path, ShowTarget.Block, seen.Block);
            return path;
        }

        // ---- resolve ----

        public ShowNode Resolve(ShowNode parent, ShowTarget.Segment segment, out string error)
        {
            error = "";
            var at = parent == null ? null : ShowTarget.Parse(parent.Path);
            string placeId = at != null && at.Count > 0 ? at[0].Id : "";
            var place = parent == null ? null : Find(placeId);
            if (segment.IsArea)
            {
                if (parent.Kind != BlockKind && parent.Kind != MediaKind) { error = "an area sits in a block or a picture, not in " + parent.Name; return null; }
                return Area(parent, place, at, segment.Rect);
            }
            switch (segment.Prefix)
            {
                case ShowTarget.Place:
                    if (parent != null) { error = "a place cannot sit under " + parent.Name; return null; }
                    var p = Find(segment.Id);
                    if (p == null) error = UnknownPlace(segment.Id);
                    return p == null ? null : PlaceNode(p);
                case ShowTarget.Section:
                    if (parent?.Kind != PlaceKind) { error = "a section sits under a place"; return null; }
                    return SectionsOf(place).FirstOrDefault(n => n.Id == segment.Id);
                case ShowTarget.Block:
                    if (parent?.Kind == PlaceKind) return BlockNode(place, segment.Id, parent.Path);
                    if (parent?.Kind == SectionKind) return Children(parent).FirstOrDefault(n => n.Id == segment.Id);
                    error = "a block sits under a place or a section";
                    return null;
            }
            error = "the card does not resolve " + segment.Prefix + ":";
            return null;
        }

        public IReadOnlyList<ShowNode> Children(ShowNode node)
        {
            var at = node == null ? null : ShowTarget.Parse(node.Path);
            if (at == null || at.Count == 0) return Array.Empty<ShowNode>();
            var place = Find(at[0].Id);
            if (place == null) return Array.Empty<ShowNode>();
            switch (node.Kind)
            {
                case PlaceKind:
                {
                    var list = SectionsOf(place);
                    var inSections = new HashSet<string>(Model(place).Sections.SelectMany(s => s.Targets));
                    // - a block no section holds (no navigation target) sits under the place itself
                    foreach (var e in Entries(place))
                        if (e.Instance != null && !e.Synthesized && !string.IsNullOrEmpty(e.Instance.key) && !inSections.Contains(e.Instance.key))
                            list.Add(BlockNode(place, e.Instance.key, node.Path));
                    return list;
                }
                case SectionKind:
                {
                    var section = Model(place).Sections.FirstOrDefault(s => s.Key == node.Id);
                    return section == null ? Array.Empty<ShowNode>() : section.Targets.Select(b => BlockNode(place, b, node.Path)).Where(n => n != null).ToList();
                }
                case BlockKind:
                {
                    var tiles = TileRecords(place, node.Id);
                    int count = tiles.Count > 0 ? tiles.Count : PictureCount(place, node.Id);
                    var list = new List<ShowNode>();
                    for (int i = 0; i < count; i++) list.Add(MediaNode(place, node, i, tiles));
                    return list;
                }
            }
            return Array.Empty<ShowNode>();
        }

        // Picture `id` (its index from 0) of a block node: Media's m: under a block hands it here (MD-425); null for none, so the
        // registry names the block's pictures
        public ShowNode BlockPicture(ShowNode block, string id)
        {
            if (block == null || block.Prefix != ShowTarget.Block) return null;
            var at = ShowTarget.Parse(block.Path);
            var place = at != null && at.Count > 0 ? Find(at[0].Id) : null;
            if (place == null) return null;
            var tiles = TileRecords(place, block.Id);
            if (tiles.Count > 0)
            {
                int tile = tiles.FindIndex(r => !string.IsNullOrEmpty(r.id) && r.id == id);
                if (tile < 0 && int.TryParse(id, out int n) && n >= 0 && n < tiles.Count && string.IsNullOrEmpty(tiles[n].id)) tile = n;
                return tile >= 0 ? MediaNode(place, block, tile, tiles) : null;
            }
            int count = PictureCount(place, block.Id);
            for (int i = 0; i < count; i++)
                if (i.ToString(System.Globalization.CultureInfo.InvariantCulture) == id) return MediaNode(place, block, i);
            return null;
        }

        // ---- nodes ----

        private ShowNode PlaceNode(POIData place)
        {
            string id = place.id;
            var host = Live(id);
            return new ShowNode
            {
                Path = ShowTarget.Child("", ShowTarget.Place, id), Prefix = ShowTarget.Place, Id = id, Kind = PlaceKind, Name = Named(PlaceText.Name(place), id),
                Reach = new Reach(ReachKind.SheetStop, () => _host()?.Sheet?.Root, () => Open(id)),
                Rect = () => Live(id)?.Sheet?.Root.worldBound,
                InView = host != null,
                Show = _ => Open(id),
            };
        }

        private List<ShowNode> SectionsOf(POIData place)
        {
            var list = new List<ShowNode>();
            if (place == null) return list;
            string root = ShowTarget.Child("", ShowTarget.Place, place.id);
            var host = Live(place.id);
            string current = host?.Sheet?.Nav?.CurrentSection?.Key;
            foreach (var section in Model(place).Sections)
            {
                string key = section.Key, first = section.Targets.Count > 0 ? section.Targets[0] : "", id = place.id;
                list.Add(new ShowNode
                {
                    Path = ShowTarget.Child(root, ShowTarget.Section, key), Prefix = ShowTarget.Section, Id = key, Kind = SectionKind,
                    Name = Named(AppWords.Get(section.LabelKey), key),
                    Reach = new Reach(ReachKind.BarItem, () => BarItem(id, key), () => TapBarItem(id, key, first)),
                    InView = current == key,
                    Show = says => first != "" && (_host()?.ShowBlock(id, first, CardShowMark.Mark.Block(), says) ?? false),
                    Clear = Clear,
                });
            }
            return list;
        }

        private ShowNode BlockNode(POIData place, string blockKey, string parentPath)
        {
            if (place == null) return null;
            var entry = Entries(place).FirstOrDefault(e => e.Instance != null && e.Instance.key == blockKey);
            if (entry.Instance == null) return null;
            string id = place.id;
            var host = Live(id);
            return new ShowNode
            {
                Path = ShowTarget.Child(parentPath, ShowTarget.Block, blockKey), Prefix = ShowTarget.Block, Id = blockKey, Kind = BlockKind,
                Name = BlockName(entry),
                Reach = new Reach(ReachKind.Scroll, () => Slot(id, blockKey), () => Scroll(id, blockKey), () => Scroll(id, blockKey, true)),
                Rect = () => Slot(id, blockKey)?.worldBound,
                InView = host?.Sheet?.Nav?.CurrentBlock == blockKey,
                Show = says => _host()?.ShowBlock(id, blockKey, CardShowMark.Mark.Block(), says) ?? false,
                Clear = Clear,
            };
        }

        private ShowNode MediaNode(POIData place, ShowNode block, int index, List<MediaRecord> tiles = null)
        {
            string id = place.id, blockKey = block.Id;
            var instance = place.card?.blocks?.FirstOrDefault(b => b != null && b.key == blockKey);
            var tile = tiles != null && index < tiles.Count ? tiles[index] : null;
            bool link = tile != null || instance != null && LinkKinds.Contains(instance.kind);
            string nodeId = !string.IsNullOrEmpty(tile?.id) ? tile.id : index.ToString(System.Globalization.CultureInfo.InvariantCulture);
            var node = new ShowNode
            {
                Path = ShowTarget.Child(block.Path, ShowTarget.Media, nodeId),
                Prefix = ShowTarget.Media, Id = nodeId, Kind = MediaKind,
                Name = block.Name + " · picture " + (index + 1),
                Reach = new Reach(link ? ReachKind.Link : ReachKind.None, () => Picture(id, blockKey, index),
                    link ? () => TsDemoHand.Press(Picture(id, blockKey, index)) : (Func<bool>)(() => true)),
                Rect = () => Picture(id, blockKey, index)?.worldBound,
                InView = block.InView,
                Show = says => _host()?.ShowBlock(id, blockKey, CardShowMark.Mark.Picture(index), says) ?? false,
                Clear = Clear,
                Asset = RegionLookupRule.Key(tile != null ? tile.file : PicturePath(place, blockKey, index)),
            };
            // - its sub-boxes: a detail (d:) with the corners where the frame shows it, an area (@) as show_media writes it
            node.Within = (prefix, sub, name, rect) =>
                prefix == ShowTarget.Detail && tile != null ? TileDetailNode(place, node, tile, sub, name)
                : prefix == ShowTarget.Detail ? DetailNode(place, node, blockKey, index, sub, name, rect)
                : prefix == ShowTarget.Area ? Area(node, place, ShowTarget.Parse(node.Path), rect)
                : null;
            return node;
        }

        private ShowNode TileDetailNode(POIData place, ShowNode tile, MediaRecord record, string detail, string name)
        {
            string at = ShowTarget.Child(ShowTarget.Child(ShowTarget.Child("", ShowTarget.Place, place.id), ShowTarget.Media, record.id), ShowTarget.Detail, detail);
            return new ShowNode
            {
                Path = ShowTarget.Child(tile.Path, ShowTarget.Detail, detail), Prefix = ShowTarget.Detail, Id = detail, Kind = DetailKind, Name = name,
                Reach = Reach.None, InView = tile.InView,
                Show = says => _host()?.FollowMedia(at) ?? false,
                Clear = Clear,
            };
        }

        // A named detail of picture `item` of a block (a point of its media record, found by Media): reached in its picture, the corners
        // on it where the frame shows it
        private ShowNode DetailNode(POIData place, ShowNode picture, string blockKey, int item, string detail, string name, Rect natural)
        {
            string id = place.id;
            return new ShowNode
            {
                Path = ShowTarget.Child(picture.Path, ShowTarget.Detail, detail), Prefix = ShowTarget.Detail, Id = detail, Kind = DetailKind,
                Name = name,
                Reach = Reach.None,
                Rect = () =>
                {
                    var frame = Picture(id, blockKey, item);
                    if (frame == null) return null;
                    var r = frame.worldBound;
                    var at = InFrame(frame, natural);
                    return new Rect(r.x + at.x * r.width, r.y + at.y * r.height, at.width * r.width, at.height * r.height);
                },
                InView = picture.InView,
                Show = says => _host()?.ShowBlock(id, blockKey, CardShowMark.Mark.Detail(item, natural), says) ?? false,
                Clear = Clear,
            };
        }

        // Where a detail of the natural picture shows on the picture's frame (the frame laid out and its picture loaded; else as drawn)
        private static Rect InFrame(VisualElement frame, Rect natural)
        {
            var texture = frame.Q(className: "card-image__picture")?.resolvedStyle.backgroundImage.texture;
            var size = frame.layout.size;
            if (texture == null || texture.height <= 0 || size.y <= 0f || float.IsNaN(size.y)) return natural;
            return RegionRectRule.InFrame(natural, (float)texture.width / texture.height, size.x / size.y);
        }

        // The stored path of picture `item` of a block (as BlockMediaRule counts them: m:0, m:1...); "" for none
        private string PicturePath(POIData place, string blockKey, int item)
        {
            var images = BlockMediaRule.Images(place?.card?.blocks?.FirstOrDefault(b => b != null && b.key == blockKey));
            return item >= 0 && item < images.Count ? images[item] : "";
        }

        // An area of a block (its first picture) or of a picture: the corners on it (show_media's point area: a 44 pt frame on its centre)
        private ShowNode Area(ShowNode parent, POIData place, List<ShowTarget.Segment> at, Rect area)
        {
            if (place == null) return null;
            string id = place.id;
            string blockKey = at.LastOrDefault(s => s.Prefix == ShowTarget.Block).Id ?? "";
            int item = parent.Kind == MediaKind && int.TryParse(parent.Id, out int n) ? n : 0;
            return new ShowNode
            {
                Path = ShowTarget.ChildArea(parent.Path, area), Prefix = parent.Prefix, Id = ShowTarget.AreaText(area), Kind = AreaKind, Name = parent.Name,
                Reach = Reach.None,
                Rect = () =>
                {
                    var r = parent.Rect();
                    return r.HasValue ? new Rect(r.Value.x + area.x * r.Value.width, r.Value.y + area.y * r.Value.height, area.width * r.Value.width, area.height * r.Value.height) : (Rect?)null;
                },
                InView = parent.InView,
                Show = says => _host()?.ShowBlock(id, blockKey, IsPoint(area) ? CardShowMark.Mark.Point(item, area.center) : CardShowMark.Mark.AreaOf(item, area), says) ?? false,
                Clear = Clear,
            };
        }

        // ---- the card's data and the live host ----

        private POIData Find(string id) => _places()?.FirstOrDefault(p => p != null && p.id == id);

        private string UnknownPlace(string id)
        {
            var names = (_places() ?? Array.Empty<POIData>()).Where(p => p?.card?.blocks != null && p.card.blocks.Count > 0)
                .Select(p => Named(PlaceText.Name(p), p.id) + " (poi:" + p.id + ")").ToList();
            return "no place poi:" + id + "; there is: " + (names.Count > 0 ? string.Join(", ", names) : "none");
        }

        private IReadOnlyList<BlockStackBuilder.Entry> Entries(POIData place)
        {
            if (place == null) return Array.Empty<BlockStackBuilder.Entry>();
            var settings = _settings() ?? new CardSettings();
            return BlockStackBuilder.AddMedia(BlockStackBuilder.Build(place, settings, BlockRegistry.Shared, _places()), place, SetOf(place), settings,
                BlockRegistry.Shared).Entries;
        }

        private MediaSet SetOf(POIData place) => _setOf(MediaSet.PlacePrefix + place.id);

        private List<MediaRecord> TileRecords(POIData place, string blockKey)
        {
            var entry = Entries(place).FirstOrDefault(e => e.Instance != null && e.Instance.key == blockKey);
            if (entry.Instance == null || !entry.Synthesized || entry.Definition.Key != BuiltInBlocks.GalleryKind || !GalleryBlockView.IsMediaLook(entry.Variant)) return new List<MediaRecord>();
            return MediaHighlightsRule.Tiles(SetOf(place), entry.Variant, BlockStackBuilder.WowKindOf(entry.Instance));
        }

        // The nav model the card shows (the host's, when it shows this place), else the one its data makes
        private CardNavModel Model(POIData place)
        {
            var live = Live(place?.id)?.Sheet?.Nav?.Model;
            return live ?? CardNavModel.Build(Entries(place), BlockRegistry.Shared, _settings() ?? new CardSettings());
        }

        // The host when it shows this place's card, open
        private PoiCardHost Live(string placeId)
        {
            var host = _host();
            return host != null && host.Sheet != null && host.Sheet.IsOpen && host.ShownPoiId == placeId ? host : null;
        }

        private bool Open(string placeId)
        {
            var host = _host();
            if (host == null || Find(placeId) == null) return false;
            if (Live(placeId) == null) host.ShowAtHalf(placeId);
            return true;
        }

        private bool Scroll(string placeId, string blockKey, bool atOnce = false)
        {
            var host = Live(placeId);
            if (host == null || !host.Sheet.Stack.LaidOut || host.Sheet.Stack.SlotOfBlock(blockKey) == null) return false;
            // - the reading jump's own glide (never a second scroller), timed as a visitor's flick by its distance (DC-179)
            return host.Sheet.Nav.JumpToBlock(blockKey, "", atOnce ? _ => 0f : DemoHandRule.ScrollSeconds);
        }

        // The bar's item of a section (the one the visitor taps): null when the bar shows no item for it
        private VisualElement BarItem(string placeId, string sectionKey)
        {
            var sheet = Live(placeId)?.Sheet;
            var section = sheet?.Nav?.Model?.Sections.FirstOrDefault(s => s.Key == sectionKey);
            var bar = sheet?.Slots.Bar;
            if (section == null || bar == null || section.Targets.Count == 0) return null;
            int entry = -1;
            for (int i = 0; i < bar.Entries.Count && entry < 0; i++)
                if (bar.Entries[i].Targets.Contains(section.Targets[0])) entry = i;
            int item = entry < 0 ? -1 : bar.Actions.Count + entry;
            var items = bar.Drawing.Items;
            var button = item >= 0 && item < items.Count ? items[item].Button : null;
            return button != null && button.resolvedStyle.display != DisplayStyle.None && button.worldBound.width > 0f ? button : null;
        }

        // The visitor's tap on the section's bar item; no item drawn (another layout, the bar hidden): the same jump the item makes
        private bool TapBarItem(string placeId, string sectionKey, string first)
        {
            var item = BarItem(placeId, sectionKey);
            if (item != null && TsDemoHand.Press(item)) return true;
            return Live(placeId)?.Sheet?.Nav?.JumpToBlock(first, "") ?? false;
        }

        private VisualElement Slot(string placeId, string blockKey) => Live(placeId)?.Sheet?.Stack.SlotOfBlock(blockKey);

        private VisualElement Picture(string placeId, string blockKey, int index)
        {
            var slot = Slot(placeId, blockKey);
            var frames = slot != null ? CardImage.FramesIn(slot) : null;
            return frames != null && index < frames.Count ? frames[index] : null;
        }

        // The pictures of a block: the frames the card draws when it shows it, else its data's images
        private int PictureCount(POIData place, string blockKey)
        {
            var slot = Slot(place.id, blockKey);
            if (slot != null) return CardImage.FramesIn(slot).Count;
            return BlockMediaRule.Images(place.card?.blocks?.FirstOrDefault(b => b != null && b.key == blockKey)).Count;
        }

        private void Clear() => _host()?.ShowMark.Clear();

        // show_media's point: the 0.06 area CardShowActions writes round it
        private static bool IsPoint(Rect area) => area.width <= CardShowActions.PointArea + 1e-4f && area.height <= CardShowActions.PointArea + 1e-4f;

        private static string BlockName(BlockStackBuilder.Entry entry)
        {
            var row = CompactRowRule.Of(entry, BlockRegistry.Shared, new WordAt(AppWords.Language, AppWords.Audience), AppWords.Get);
            return Named(row.Words, Named(AppWords.Get(entry.Definition?.LabelKey ?? ""), entry.Instance.key));
        }

        private static string Named(string name, string fallback) => string.IsNullOrWhiteSpace(name) ? fallback : name;
    }
}
