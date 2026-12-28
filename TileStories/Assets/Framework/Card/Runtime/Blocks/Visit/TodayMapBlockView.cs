// The today_map block (_3.1 Tier 2 group B): the place today.
// static: the map, coordinates, Directions (TsButton through IBlockHost.OpenUrl); bridge: the wall's header picture
// and title beside a small map of today. Coordinates show only when both latitude and longitude were written.
using System.Globalization;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class TodayMapBlockView : IBlockView
    {
        public VisualElement Root { get; }
        public VisualElement Bridge { get; }
        public TsText ThenLabel { get; }
        public CardImage ThenPicture { get; }
        public TsText ThenTitle { get; }
        public TsText NowLabel { get; }
        public CardImage NowMap { get; }
        public CardImage Map { get; }
        public TsText Coordinates { get; }
        public TsButton Directions { get; }
        public string DirectionsUrl { get; private set; } = "";

        private IBlockHost _host;
        private string _variantClass;

        public TodayMapBlockView()
        {
            Root = new VisualElement { name = "card-today" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-today");

            Bridge = new VisualElement();
            Bridge.AddToClassList("card-today__bridge");
            var then = new VisualElement();
            then.AddToClassList("card-today__side");
            ThenLabel = new TsText("", "caption") { Weight = "bold" };
            ThenPicture = new CardImage("card-today__thumb", "contain");
            ThenTitle = new TsText("", "body") { Below = true };
            then.Add(ThenLabel);
            then.Add(ThenPicture.Root);
            then.Add(ThenTitle);
            var arrow = new TsChevron(TsChevron.Right, TsChevron.Secondary) { Passive = true };
            arrow.AddToClassList("card-today__arrow");
            var now = new VisualElement();
            now.AddToClassList("card-today__side");
            NowLabel = new TsText("", "caption") { Weight = "bold" };
            NowMap = new CardImage("card-today__thumb", "contain");
            now.Add(NowLabel);
            now.Add(NowMap.Root);
            Bridge.Add(then);
            Bridge.Add(arrow);
            Bridge.Add(now);

            Map = new CardImage("card-today__map", "contain");
            Coordinates = new TsText("", "caption") { Quiet = true, Below = true };
            Directions = new TsButton("", "main", "m") { name = "card-today-directions", Full = true };
            Directions.clicked += () => _host?.OpenUrl(DirectionsUrl);
            Directions.AddToClassList("card-today__directions");

            Root.Add(Bridge);
            Root.Add(Map.Root);
            Root.Add(Coordinates);
            Root.Add(Directions);
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            _host = context.Host;
            _variantClass = "card-today--" + context.Variant;
            Root.AddToClassList(_variantClass);
            var read = new BlockFieldReader(instance, context.At);
            string map = read.ValidAsset(BuiltInBlocks.TodayMapImageField, MediaKind.Image);
            bool bridge = context.Variant == BuiltInBlocks.TodayMapBridge;

            Bridge.style.display = bridge ? DisplayStyle.Flex : DisplayStyle.None;
            Map.Root.style.display = bridge ? DisplayStyle.None : DisplayStyle.Flex;
            if (bridge)
            {
                ThenLabel.text = context.Strings?.Get(CardStrings.Keys.TodayMapThen) ?? "";
                NowLabel.text = context.Strings?.Get(CardStrings.Keys.TodayMapNow) ?? "";
                ThenTitle.text = BlockStackBuilder.CardTitleOf(context.Poi, context.At);
                string picture = HeaderPictureOf(context.Poi);
                ThenPicture.Root.style.display = picture.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
                if (picture.Length > 0) ThenPicture.Show(context.Media, picture, context.Strings);
                NowMap.Show(context.Media, map, context.Strings);
            }
            else Map.Show(context.Media, map, context.Strings);

            bool coordinates = read.Stored(BuiltInBlocks.TodayMapLatField) && read.Stored(BuiltInBlocks.TodayMapLngField);
            Coordinates.style.display = coordinates ? DisplayStyle.Flex : DisplayStyle.None;
            Coordinates.text = coordinates
                ? string.Format(CultureInfo.InvariantCulture, context.Strings?.Get(CardStrings.Keys.TodayMapCoordinates) ?? "",
                    read.Number(BuiltInBlocks.TodayMap.Field(BuiltInBlocks.TodayMapLatField)).ToString("F5", CultureInfo.InvariantCulture),
                    read.Number(BuiltInBlocks.TodayMap.Field(BuiltInBlocks.TodayMapLngField)).ToString("F5", CultureInfo.InvariantCulture))
                : "";

            DirectionsUrl = read.OpenableUrl(BuiltInBlocks.TodayMapUrlField);
            Directions.Words = context.Strings?.Get(CardStrings.Keys.TodayMapDirections) ?? "";
            Directions.style.display = DirectionsUrl.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void Unbind()
        {
            Map.Clear(null);
            NowMap.Clear(null);
            ThenPicture.Clear(null);
            DirectionsUrl = "";
            _host = null;
            if (_variantClass != null) Root.RemoveFromClassList(_variantClass);
            _variantClass = null;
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
