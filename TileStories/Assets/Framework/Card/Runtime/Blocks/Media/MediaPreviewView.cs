// The card's one media block: Média's preview of the place's set.
// best_of, strip, wow (MD-141, 142, 156, 669, 676); kit parts only: eyebrow, title, TsMediaGrid, Média's tiles, TsOpenRow.
// A tile opens its item, an audio record is the gallery's audio row, the rest opens the gallery.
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
    public sealed class MediaPreviewView : IBlockView
    {
        public const string Block = "card-media-preview";

        public VisualElement Root { get; }
        public TsText Overline { get; }
        public TsText Sentence { get; }
        public TsMediaGrid Mosaic { get; }
        public TsOpenRow Explore { get; }
        public string Variant { get; private set; } = "";
        public IReadOnlyList<MediaTileView> Tiles => _shown;
        public IReadOnlyList<MediaRecord> Picks => _picks;
        public IReadOnlyList<MediaTileMotion> Motions => _motions;

        private readonly List<MediaTileView> _pool = new();
        private readonly List<MediaTileView> _shown = new();
        private readonly List<MediaRecord> _picks = new();
        private readonly List<MediaTileMotion> _motions = new();
        private BlockBindContext _context;
        private bool _pressOnBlock;
        private string _variantClass;

        public MediaPreviewView()
        {
            Root = new VisualElement { name = Block };
            Root.AddToClassList("card-block");
            Root.AddToClassList(Block);
            Root.AddToClassList("card-tap");
            Overline = new TsText("", "eyebrow") { name = "overline", pickingMode = PickingMode.Ignore, LeadRule = true };
            Sentence = new TsText("", "heading") { name = "sentence", pickingMode = PickingMode.Ignore, Below = true };
            Mosaic = new TsMediaGrid { name = "mosaic" };
            Explore = new TsOpenRow { name = "explore" };
            Root.RegisterCallback<PointerDownEvent>(e => _pressOnBlock = OnBlockNotATile(e.target as VisualElement), TrickleDown.TrickleDown);
            TsTap.Hook(Root, BlockTapped, look: TsTap.Looks.None);
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            BindTiles(context, instance);
            if (Variant != BuiltInBlocks.MediaPreviewStrip) StartMotions(context, instance);
        }

        private void BindTiles(BlockBindContext context, BlockInstanceData instance)
        {
            Unbind();
            _context = context;
            Variant = context.Variant;
            _variantClass = Block + "--" + Variant;
            Root.AddToClassList(_variantClass);
            var set = context.PlaceMedia ?? MediaSet.Empty;
            var items = set.Items.Where(r => r != null).ToList();
            var words = context.Strings;
            string Get(string key) => words?.Get(key) ?? "";
            Root.Add(Overline);
            if (Variant == BuiltInBlocks.MediaPreviewWow)
            {
                string kind = BlockStackBuilder.WowKindOf(instance);
                _picks.AddRange(MediaHighlightsRule.Tiles(set, Variant, kind).Take(1));
                int count = MediaKindsRule.Count(set, kind);
                Overline.Words = OverlineOf(kind, count, Get);
                Mosaic.Height = "wide";
                Root.Add(Mosaic);
                Place(Mosaic.AddRow(), _picks, 0, _picks.Count);
                if (_shown.Count > 0) Wow(_shown[0], count, Get);
                return;
            }
            Overline.Words = string.Format(Get(CardStrings.Keys.BestOfOverline), items.Count);
            if (Variant == BuiltInBlocks.MediaPreviewStrip)
            {
                _picks.AddRange(MediaHighlightsRule.Tiles(set, Variant));
                Mosaic.Height = "cell";
                Root.Add(Mosaic);
                Place(Mosaic.AddRow(), _picks, 0, _picks.Count);
                return;
            }
            _picks.AddRange(MediaHighlightsRule.Tiles(set, Variant));
            Sentence.Words = string.Format(Get(CardStrings.Keys.BestOfLine), PlaceText.Name(context.Poi, context.At));
            Root.Add(Sentence);
            Mosaic.Height = "best";
            Root.Add(Mosaic);
            var row = Mosaic.AddRow();
            if (_picks.Count > 0) Mosaic.Place(row, TakeTile(_picks[0], big: true).Root);
            if (_picks.Count > 1) Place(Mosaic.AddColumn(row), _picks, 1, _picks.Count - 1);
            Explore.Words.Words = string.Format(Get(CardStrings.Keys.BestOfExplore), items.Count);
            Root.Add(Explore);
        }

        public void Unbind()
        {
            foreach (var motion in _motions) motion.Stop();
            _motions.Clear();
            foreach (var tile in _shown)
            {
                bool row = tile.TileShape == TileShape.Wide;
                tile.Root.Shape = "square";
                tile.Root.Corner = "";
                TsMediaGrid.Release(tile.Root);
                tile.Unbind();
                if (!row) _pool.Add(tile);
            }
            _shown.Clear();
            _picks.Clear();
            Mosaic.Clear();
            Root.Clear();
            if (_variantClass != null) Root.RemoveFromClassList(_variantClass);
            _variantClass = null;
            _context = null;
            Variant = "";
        }

        public MediaTileView TileOf(string record) => _shown.FirstOrDefault(t => t.Record?.id == record);

        public MediaTileMotion MotionOf(string record) => _motions.FirstOrDefault(m => m.Tile.Record?.id == record);

        private void OpenGallery() => _context?.OpenMedia?.Invoke("", Explore);

        private bool OnBlockNotATile(VisualElement hit)
        {
            for (var v = hit; v != Root; v = v.parent)
                if (v == null || v.ClassListContains(MediaTileView.Block)) return false;
            return true;
        }

        private void BlockTapped()
        {
            bool onBlock = _pressOnBlock;
            _pressOnBlock = false;
            if (_context == null || !onBlock) return;
            UiEffects.Press(Root);
            OpenGallery();
        }

        private static void Wow(MediaTileView tile, int count, System.Func<string, string> get)
        {
            string name = tile.Record?.name ?? "";
            tile.Chip.Words = count > 1 ? string.Format(get(CardStrings.Keys.BestOfAndMore), name, count - 1) : name;
            tile.Chip.Icon = "";
            tile.Chip.style.display = tile.Chip.Words.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            tile.Root.Corner = TsIcons.Animate;
        }

        private void StartMotions(BlockBindContext context, BlockInstanceData instance)
        {
            string playing = context.Strings?.Get(CardStrings.Keys.BestOfPlaying) ?? "";
            var host = context.Host;
            bool Revealed() => host == null || SheetStopRule.RevealsBlocks(host.Stop);
            bool videoGiven = false;
            foreach (var tile in _shown)
            {
                bool video = tile.Kind == MediaRecordKinds.Video && !videoGiven;
                videoGiven |= video;
                _motions.Add(new MediaTileMotion(tile, "bo:" + (instance?.key ?? "") + ":" + tile.Record?.id, context.Poi?.id ?? "", context.Preview,
                    video ? context.Video : null, context.MediaKit, playing, Revealed));
            }
        }

        private static string OverlineOf(string kind, int count, System.Func<string, string> get) =>
            kind == MediaRecordKinds.Animation ? string.Format(get(CardStrings.Keys.BestOfComesAlive), count)
                : string.Format(get("md_count"), get("md_kind_" + kind), count);

        private void Place(VisualElement into, List<MediaRecord> records, int from, int count)
        {
            for (int i = from; i < from + count && i < records.Count; i++) Mosaic.Place(into, TakeTile(records[i], big: false).Root);
        }

        private MediaTileView TakeTile(MediaRecord record, bool big)
        {
            MediaTileView tile;
            bool audio = MediaKindsRule.KindOf(record) == MediaRecordKinds.Audio;
            if (_pool.Count > 0 && !audio)
            {
                tile = _pool[_pool.Count - 1];
                _pool.RemoveAt(_pool.Count - 1);
            }
            else
            {
                tile = new MediaTileView("s");
                tile.Root.AddToClassList("card-tap");
                tile.Tapped += t => { if (t.Record != null) _context?.OpenMedia?.Invoke(CarouselRule.KeyOf(t.Record), t.Root); };
            }
            tile.Root.Shape = big ? "big" : "square";
            string path = MediaTileView.PictureOf(record);
            var picture = string.IsNullOrEmpty(path) ? null : _context.Media?.Load<Texture2D>(path);
            tile.Bind(record, picture, ChipOf(record, big));
            if (audio) tile.Shape(TileShape.Wide, false, false, MediaTileView.AudioLine(record), MediaItemPage.Name(record));
            _shown.Add(tile);
            return tile;
        }

        private string ChipOf(MediaRecord record, bool big)
        {
            string kind = MediaKindsRule.KindOf(record);
            var words = _context.Strings;
            if (kind == MediaRecordKinds.Picture || kind == MediaRecordKinds.Audio || words == null) return "";
            if (big && kind == MediaRecordKinds.Animation)
                return string.Format(words.Get(CardStrings.Keys.BestOfComesAlive), MediaKindsRule.Count(_context.PlaceMedia, kind));
            return words.Get("md_kind_" + kind);
        }
    }
}
