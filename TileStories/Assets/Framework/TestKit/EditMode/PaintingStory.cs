using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.Tests;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The Painting's story as a composed block (_3.3 R14.7: the story slice's point), made from The Painting's OWN shipped content on a
    // fresh copy of the shipped config (never saved): its header's picture, eyebrow and title, its shipped story's lede as the lede and its
    // story's paragraphs as ONE paragraph, its four gallery pictures (now Média records) as a carousel, then a divider.
    internal sealed class PaintingStory
    {
        public const string AuthoredCopy = "authored";
        public const string BakedCopy = "baked";
        public const string PaintingId = ReferenceCard.Golden;
        public const string StoryKindKey = "test_story";
        public const string PageField = "page";
        public const string StoryBlockKey = "block_story";
        public const string SecondBlockKey = "block_story_2";
        public static readonly string HeaderKey = ReferenceCard.BlockOf(BuiltInBlocks.HeaderKind);

        public WallConfigData Config;
        public POIData Painting;
        public BlockRegistry Blocks;
        public ElementRegistry Elements;
        public BlockKindDefinition Kind;
        public BlockInstanceData Block;
        public BlockInstanceData Second;
        public BlockInstanceData Header, Text;
        public ElementRow Picture, Eyebrow, Title, Lede, Paragraph, Carousel, Divider;
        public ElementRow SecondHeading;

        public static BlockKindDefinition StoryKind() => new()
        {
            Key = StoryKindKey, Family = BuiltInFamilies.About, Format = CardOptions.FormatRead, IconKey = CardIconKeys.Book,
            LabelKey = CardStrings.Keys.KindRichText, DisplayName = "Test Story", Help = "A composed block of element rows.",
            Variants = new[] { "page" }, DefaultVariant = "page", DisplayModes = new[] { CardOptions.DisplayInline, CardOptions.DisplayExpandable },
            Fields = new[] { new BlockFieldDefinition { Key = PageField, Type = BlockFieldType.Elements, Label = "Page", Required = true, Help = "The rows." } },
        };

        public static BlockRegistry RegistryWithStory()
        {
            var registry = new BlockRegistry();
            BuiltInBlocks.Register(registry);
            registry.Register(StoryKind(), () => new RichTextBlockView());
            return registry;
        }

        public static WallConfigData ShippedConfig() => TestWall.Load();

        public static string CopyText(string copy) => JsonUtility.ToJson(copy == BakedCopy ? BakedWall.Load() : TestWall.Load(), prettyPrint: true);

        public static PaintingStory Build()
        {
            var s = new PaintingStory { Config = ShippedConfig(), Blocks = RegistryWithStory(), Elements = ElementRegistry.Shared };
            s.Painting = s.Config.pois.Single(p => p.id == PaintingId);
            s.Kind = s.Blocks.TryGet(StoryKindKey, out var kind) ? kind : null;
            s.Header = s.Painting.card.blocks.Single(b => b.key == HeaderKey);
            s.Text = s.Painting.card.blocks.Single(b => b.kind == BuiltInBlocks.StoryKind);

            s.Block = new BlockInstanceData { key = StoryBlockKey, kind = StoryKindKey };
            s.Painting.card.blocks.Add(s.Block);
            s.Picture = s.AddPage(BuiltInElements.Picture);
            s.Picture.AddMedia(s.Header.fields.Single(f => f.key == BuiltInBlocks.HeaderImageField).asset, null, "");
            s.Eyebrow = s.AddPage(BuiltInElements.Eyebrow);
            SetText(s.Eyebrow, BuiltInElements.TextField, TextOf(s.Header, "eyebrow"));
            s.Title = s.AddPage(BuiltInElements.Title);
            SetText(s.Title, BuiltInElements.TextField, TextOf(s.Header, BlockStackBuilder.HeaderTitleField));
            s.Lede = s.AddPage(BuiltInElements.Lede);
            SetText(s.Lede, BuiltInElements.TextField, Copy(StoryRows(s.Text, BuiltInElements.Lede).First().Field(BuiltInElements.TextField).text));
            s.Paragraph = s.AddPage(BuiltInElements.Paragraph);
            SetText(s.Paragraph, BuiltInElements.TextField, Joined(StoryRows(s.Text, BuiltInElements.Paragraph)));
            s.Carousel = s.AddPage(BuiltInElements.Carousel);
            foreach (var (asset, en, pt, credit) in GalleryPictures)
                s.Carousel.AddMedia(asset, new List<ScopeCell> { new ScopeCell("en", en), new ScopeCell("pt", pt) }, credit);
            s.Divider = s.AddPage(BuiltInElements.Divider);

            s.Second = new BlockInstanceData { key = SecondBlockKey, kind = StoryKindKey };
            s.Painting.card.blocks.Add(s.Second);
            s.SecondHeading = AddRow(s.Second, s.Elements, BuiltInElements.Heading);
            SetText(s.SecondHeading, BuiltInElements.TextField, new List<ScopeCell> { new ScopeCell("en", "After the earthquake"), new ScopeCell("pt", "Depois do terramoto") });

            Assert.AreEqual("el_7", s.Divider.Id, "precondition: the Page's seven rows were born el_1..el_7");
            Assert.AreEqual(4, s.Carousel.Media.Count, "precondition: the carousel carries The Painting's four gallery pictures");
            return s;
        }

        public ElementScope Scope => ElementScope.Of(Painting, Block, Blocks);

        public BlockFieldValue PageValue => Value(Block, PageField);
        public BlockFieldValue PreviewValue => Value(Block, BlockSurfaces.PreviewRowsField);

        public ElementRow AddPage(string element) => AddRow(Block, Elements, element);

        public static ElementRow AddRow(BlockInstanceData block, ElementRegistry elements, string element)
        {
            Assert.IsTrue(elements.TryGet(element, out var definition), "precondition: element '" + element + "' is registered");
            var row = ElementRow.Create(block, definition);
            Value(block, PageField).items.Add(row.Data);
            return row;
        }

        public void AddPreview(ElementRow row) => PreviewValue.items.Add(row.Data);

        public static readonly (string Asset, string En, string Pt, string Credit)[] GalleryPictures =
        {
            ("images/paco_gallery_1.jpg", "A royal procession crosses the Terreiro do Paço, 23 April 1662. Anonymous painter.",
                "Um cortejo real atravessa o Terreiro do Paço, 23 de abril de 1662. Pintor anónimo.", "Public domain"),
            ("images/paco_gallery_2.jpg", "The ruins of the Ópera do Tejo after the earthquake. Engraving by Jacques-Philippe Le Bas, 1757.",
                "As ruínas da Ópera do Tejo depois do terramoto. Gravura de Jacques-Philippe Le Bas, 1757.", "Public domain"),
            ("images/paco_gallery_3.jpg", "The palace front and its formal garden, drawn for a firework display in 1687. Print by João dos Reis.",
                "A fachada do paço e o seu jardim formal, desenhados para um fogo de artifício em 1687. Gravura de João dos Reis.", "Public domain"),
            ("images/paco_gallery_4.jpg", "The Praça do Comércio seen from the river today, with the castle hill behind. Photo, 2025.",
                "A Praça do Comércio vista do rio nos dias de hoje, com a colina do castelo ao fundo. Fotografia, 2025.", "Jakub Hałun, CC BY 4.0"),
        };

        public static void SetText(ElementRow row, string key, List<ScopeCell> entries) =>
            row.Data.fields.Add(new BlockItemFieldValue { key = key, text = entries });

        public static List<ScopeCell> TextOf(BlockInstanceData block, string key) => Copy(block.fields.Single(f => f.key == key).text);

        public static List<ScopeCell> Copy(List<ScopeCell> entries) =>
            entries == null ? new List<ScopeCell>() : entries.Select(e => new ScopeCell(e.key, e.value)).ToList();

        public static BlockFieldValue Value(BlockInstanceData block, string key)
        {
            var value = block.fields.Find(f => f.key == key);
            if (value != null) return value;
            value = new BlockFieldValue { key = key };
            block.fields.Add(value);
            return value;
        }


        private static List<ElementRow> StoryRows(BlockInstanceData story, string element) =>
            BlockSurfaces.PageRows(story, BuiltInBlocks.Story).Select(r => new ElementRow(r)).Where(r => r.Kind == element).ToList();

        private static List<ScopeCell> Joined(List<ElementRow> rows)
        {
            var languages = rows.SelectMany(r => r.Field(BuiltInElements.TextField).text).Select(e => e.key).Distinct().ToList();
            Assert.IsNotEmpty(languages, "precondition: the shipped story has paragraphs with words");
            return languages.Select(lang => new ScopeCell
            {
                key = lang,
                value = string.Join("\n\n", rows.Select(r => r.Field(BuiltInElements.TextField).text.FirstOrDefault(e => e.key == lang)?.value).Where(v => !string.IsNullOrEmpty(v))),
            }).ToList();
        }
    }
}
