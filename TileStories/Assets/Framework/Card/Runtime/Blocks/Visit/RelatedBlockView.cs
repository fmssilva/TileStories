// The related block: other points worth seeing, picked by RelatedPoisRule.
// carousel: a strip of kit picture links (Stacked), whole cards by CardTrackFit; next_along_wall: one kit button, wrapping at the wall's end.
// A tap selects that point through the card's host (the selection bus).
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class RelatedBlockView : IBlockView
    {
        public sealed class Card
        {
            public TsPictureLink Box;
            public TsText Title;
            public string PoiId;
        }

        public VisualElement Root { get; }
        public ScrollView Track { get; }
        public VisualElement NextRow { get; }
        public TsButton Next { get; }
        public string NextPoiId { get; private set; } = "";
        public IReadOnlyList<Card> Cards => _shown;

        private readonly List<Card> _pool = new();
        private readonly List<Card> _shown = new();
        private IBlockHost _host;
        private string _variantClass;
        private bool _peekNext = true;
        private readonly List<VisualElement> _cells = new();

        public RelatedBlockView()
        {
            Root = new VisualElement { name = "card-related" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-related");

            Track = new TsScroll(ScrollViewMode.Horizontal);
            Track.AddToClassList("card-related__track");
            BlockFrame.Bleed(Track);
            Track.contentContainer.AddToClassList("card-related__track-content");

            Next = new TsButton("", clicked: () => Pick(NextPoiId)) { Act = TsButton.SecondaryAct, name = "card-related-next", Full = true, Icon = TsIcons.Forward };
            NextRow = new VisualElement();
            NextRow.AddToClassList("card-related__next-row");
            NextRow.Add(Next);

            Root.Add(Track);
            Root.Add(NextRow);
            Track.contentViewport.RegisterCallback<GeometryChangedEvent>(_ => FitCards());
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            _host = context.Host;
            _peekNext = context.Settings?.container?.peek_next_card ?? true;
            _variantClass = "card-related--" + context.Variant;
            Root.AddToClassList(_variantClass);
            var wallPois = context.Taxonomy?.pois;
            var picked = RelatedPoisRule.Of(context.Poi, instance, wallPois);
            bool nextAlongWall = context.Variant == BuiltInBlocks.RelatedNextAlongWall;
            Track.style.display = nextAlongWall ? DisplayStyle.None : DisplayStyle.Flex;
            NextRow.style.display = nextAlongWall ? DisplayStyle.Flex : DisplayStyle.None;
            if (nextAlongWall) BindNext(context, picked, wallPois);
            else BindCarousel(context, picked);
        }

        public void Unbind()
        {
            foreach (var card in _shown)
            {
                card.Box.RemoveFromHierarchy();
                card.Box.Picture = null;
                _pool.Add(card);
            }
            _shown.Clear();
            Track.Clear();
            TsScroll.PlaceAcross(Track, 0f);
            NextPoiId = "";
            _host = null;
            if (_variantClass != null) Root.RemoveFromClassList(_variantClass);
            _variantClass = null;
        }

        private void BindCarousel(BlockBindContext context, List<POIData> picked)
        {
            foreach (var poi in picked)
            {
                var card = TakeCard();
                string picture = HeaderPictureOf(poi);
                card.Box.Picture = picture.Length > 0 ? context.Media?.Load<UnityEngine.Texture2D>(picture) : null;
                card.Box.Words = BlockStackBuilder.CardTitleOf(poi, context.At);
                card.PoiId = poi.id;
                Track.Add(card.Box);
                _shown.Add(card);
            }
            FitCards();
        }

        private void FitCards()
        {
            _cells.Clear();
            foreach (var card in _shown) _cells.Add(card.Box);
            CardTrackFit.Apply(Track, _cells, _peekNext);
        }

        private void BindNext(BlockBindContext context, List<POIData> picked, IReadOnlyList<POIData> wallPois)
        {
            var (next, direction) = RelatedPoisRule.NextAlongWall(context.Poi, picked, wallPois);
            NextPoiId = next?.id ?? "";
            Next.Words = next != null ? BlockStackBuilder.CardTitleOf(next, context.At) : "";
            NextRow.style.visibility = next != null ? Visibility.Visible : Visibility.Hidden;
            Next.Icon = direction < 0 ? TsIcons.Back : TsIcons.Forward;
        }

        private void Pick(string poiId)
        {
            if (!string.IsNullOrEmpty(poiId)) _host?.SelectPoi(poiId);
        }

        private Card TakeCard()
        {
            Card card;
            if (_pool.Count > 0)
            {
                card = _pool[_pool.Count - 1];
                _pool.RemoveAt(_pool.Count - 1);
            }
            else
            {
                card = new Card();
                var c = card;
                card.Box = new TsPictureLink(null, "", "", () => Pick(c.PoiId)) { Stacked = true };
                card.Box.AddToClassList("card-related__card");
                card.Title = card.Box.WordsText;
            }
            return card;
        }

        private static string HeaderPictureOf(POIData poi)
        {
            var blocks = poi?.card?.blocks;
            if (blocks == null) return "";
            foreach (var block in blocks)
            {
                if (block == null || block.kind != BuiltInBlocks.HeaderKind) continue;
                string variant = BuiltInBlocks.Header.HasVariant(block.variant) ? block.variant : BuiltInBlocks.Header.DefaultVariant;
                return BuiltInBlocks.HeaderShowsPicture(variant, block)
                    ? new BlockFieldReader(block, WordAt.Author).ValidAsset(BuiltInBlocks.HeaderImageField, MediaKind.Image) : "";
            }
            return "";
        }
    }
}
