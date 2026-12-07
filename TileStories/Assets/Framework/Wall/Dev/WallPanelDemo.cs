using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    // The wall panel's demo content: a place's real card words and picture, drawn as the card on the wall will be (Dev; TileStories.DevTools).
    // Until CardOnWallView (plan WC W7) puts the card itself in the panel, the panel's prints, tests and the Editor's ▶ show this: the place's
    // header (its picture to the frame's edge, eyebrow, title, subtitle) and its first text block, at the card's type, inside the "frame"
    // material (App > Materials: Premium a thin dense-glass edge, Playful the hand frame, its tape and -2 deg), scrolling in its 390 x 560 page.
    public static class WallPanelDemo
    {
        // The card's design width (the phone card's) and the tablet's page height (the Lab's WP_DESIGN_W, CW_DESIGN_H)
        public static readonly Vector2 CardSize = new(390, 560);
        public const string ScrollName = "wall-panel-demo-scroll";
        private const float HeroHeight = 220;
        private const float Pad = 20;

        // The card content of `poiId` (its header and first text block), else of the first place with a header; language `lang`; through
        // the panel's content adapter (a UI document at CardSize)
        public static UiDocumentContent Card(WallSession session, string poiId, string lang = "en") => new(CardElement(session, poiId, lang), CardSize);

        private static VisualElement CardElement(WallSession session, string poiId, string lang)
        {
            var config = session != null ? session.Config : null;
            var pois = config != null ? config.pois : null;
            var poi = pois?.FirstOrDefault(p => p.id == poiId && Header(p) != null) ?? pois?.FirstOrDefault(p => Header(p) != null);
            var frame = new VisualElement { name = "wall-panel-demo" };
            frame.style.width = CardSize.x;
            frame.style.height = CardSize.y;
            TsMaterial.Wear(frame, "frame");
            var clip = new VisualElement();
            clip.style.flexGrow = 1;
            clip.style.overflow = Overflow.Hidden;
            clip.AddToClassList(WallPanelView.PageClass);
            frame.Add(clip);
            var scroll = new ScrollView(ScrollViewMode.Vertical) { name = ScrollName };
            scroll.verticalScrollerVisibility = ScrollerVisibility.Hidden;
            scroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            scroll.style.flexGrow = 1;
            clip.Add(scroll);
            frame.Q(className: TsMaterial.TapeClass)?.BringToFront();
            if (poi == null) { scroll.Add(new TsText("No place with a card", "title")); return frame; }

            var head = Header(poi);
            var media = new ResourcesMediaSource(config.card_settings != null ? config.card_settings.media_resources_path : "");
            var picture = Asset(head, "image") is string path && path != "" ? media.Load<Texture2D>(path) : null;
            if (picture != null)
            {
                var hero = new Image { image = picture, scaleMode = ScaleMode.ScaleAndCrop };
                hero.style.height = HeroHeight;
                scroll.Add(hero);
            }
            var words = new VisualElement();
            words.style.paddingLeft = words.style.paddingRight = Pad;
            words.style.paddingTop = 16;
            words.style.paddingBottom = Pad;
            scroll.Add(words);
            Line(words, Text(head, "eyebrow", lang), "eyebrow");
            Line(words, Text(head, "title", lang), "display");
            Line(words, Text(head, "subtitle", lang), "heading");
            var block = poi.card.blocks.FirstOrDefault(b => b.kind == "rich_text");
            if (block != null)
            {
                Line(words, Text(block, "title", lang), "title", 16);
                foreach (var para in GlossaryMarkup.Paragraphs(Text(block, "body", lang) ?? "")) Line(words, GlossaryMarkup.PlainText(para), "body", 8);
            }
            return frame;
        }

        // The place's photo and name for the guide's small panel at the burst (its header's picture and title; as Card, else the first
        // place with a header)
        public static (Texture2D Photo, string Name) Guide(WallSession session, string poiId, string lang = "en")
        {
            var config = session != null ? session.Config : null;
            var pois = config?.pois;
            var poi = pois?.FirstOrDefault(p => p.id == poiId && Header(p) != null) ?? pois?.FirstOrDefault(p => Header(p) != null);
            if (poi == null) return (null, null);
            var head = Header(poi);
            var media = new ResourcesMediaSource(config.card_settings != null ? config.card_settings.media_resources_path : "");
            var photo = Asset(head, "image") is string path && path != "" ? media.Load<Texture2D>(path) : null;
            return (photo, Text(head, "title", lang));
        }

        private static BlockInstanceData Header(POIData p) => p?.card?.blocks?.FirstOrDefault(b => b.kind == "header");

        private static void Line(VisualElement into, string words, string role, float gapAbove = 4)
        {
            if (string.IsNullOrEmpty(words)) return;
            var t = new TsText(words, role);
            t.style.marginTop = gapAbove;
            t.style.whiteSpace = WhiteSpace.Normal;
            into.Add(t);
        }

        private static string Text(BlockInstanceData b, string key, string lang)
        {
            var f = b.fields.FirstOrDefault(x => x.key == key);
            if (f == null) return null;
            var cell = f.text.FirstOrDefault(c => c.key == lang + "|expert") ?? f.text.FirstOrDefault(c => c.key.StartsWith(lang + "|")) ?? f.text.FirstOrDefault();
            return cell?.value;
        }

        private static string Asset(BlockInstanceData b, string key) => b.fields.FirstOrDefault(x => x.key == key)?.asset;
    }
}
