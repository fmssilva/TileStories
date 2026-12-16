using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    // The card's icon names (its data's words) and the App tab's line icon each one draws.
    // The card's data names an icon by its own word (a family's, a kind's, a practical row's, an action's: "time", "show_on_wall"): each
    // word maps here to one UiIcons key, drawn by the kit's TsIcon (AT-97, AT-177: one drawing per icon app-wide; no drawing of its own).
    // Slot: the icon's place in a card part -- a box the part's sheet sizes and places, holding the TsIcon at --ts-icon-size (on a bar,
    // the bar's box), centred, in the card's accent ink unless its place says otherwise.
    public static class CardIconKeys
    {
        public const string ShowOnWall = "show_on_wall";
        public const string Time = "time";
        public const string Access = "access";
        public const string Location = "location";
        public const string Info = "info";
        public const string Ticket = "ticket";
        public const string Light = "light";
        public const string OpenBlock = "open_block";
        public const string Picture = "picture";
        public const string Listen = "listen";
        public const string Book = "book";
        public const string Play = "play";
        public const string People = "people";
        public const string Sources = "sources";
        public const string More = "more";
        public const string Menu = "menu";
        public const string Grid = "grid";
        public const string Split = "split";
        public const string Zoom = "zoom";
        public const string Cube = "cube";
        public const string Panorama = "panorama";
        public const string Video = "video";
        public const string Timeline = "timeline";
        public const string Chat = "chat";
        public const string Chart = "chart";
        public const string Star = "star";
        public const string Animate = "animate";

        // Each card word and the UiIcons key that draws it
        private static readonly Dictionary<string, string> Kit = new()
        {
            [ShowOnWall] = "onWall", [Time] = "clock", [Access] = "access", [Location] = "pin", [Info] = "info", [Ticket] = "ticket",
            [Light] = "sun", [OpenBlock] = "jumpTo", [Picture] = "image", [Listen] = "headphones", [Book] = "bookOpen", [Play] = "die",
            [People] = "people", [Sources] = "sources", [More] = "more", [Menu] = "lines", [Grid] = "grid", [Split] = "compare",
            [Zoom] = "search", [Cube] = "model3d", [Panorama] = "panorama", [Video] = "video", [Timeline] = "timeline", [Chat] = "chat",
            [Chart] = "chart", [Star] = "star", [Animate] = "animate",
        };

        // Every word the card knows
        public static readonly IReadOnlyList<string> All = new[]
        {
            ShowOnWall, Time, Access, Location, Info, Ticket, Light, OpenBlock, Picture, Listen, Book, Play, People, Sources, More, Menu, Grid,
            Split, Zoom, Cube, Panorama, Video, Timeline, Chat, Chart, Star, Animate,
        };

        public const string SlotClass = "card-icon", GlyphClass = "card-icon__glyph";

        // A part's own mark (a vote's star, a play key, a tick, the quote's mark, the divider's tile): the kit's line icon of a UiIcons key,
        // sized and inked by the part's sheet; the class marks it as words' ink for Words On Picture (InkRects)
        public const string MarkClass = "card-glyph";

        public static TsIcon Glyph(string uiKey)
        {
            var glyph = new TsIcon(uiKey);
            glyph.AddToClassList(MarkClass);
            return glyph;
        }

        // The UiIcons key a card word draws ("" for a word the card does not know)
        public static string KitKeyOf(string word) => word != null && Kit.TryGetValue(word, out string k) ? k : "";

        // A new icon slot (no word yet: Set picks the drawing)
        public static VisualElement Slot()
        {
            var slot = new VisualElement { pickingMode = PickingMode.Ignore };
            slot.AddToClassList(SlotClass);
            var glyph = new TsIcon { name = "glyph" };
            glyph.AddToClassList(GlyphClass);
            slot.Add(glyph);
            return slot;
        }

        // The slot's line icon
        public static TsIcon GlyphOf(VisualElement slot) => slot?.Q<TsIcon>("glyph");

        // Draw `word` in a slot made by Slot (a word the card does not know draws nothing)
        public static void Set(VisualElement slot, string word)
        {
            slot.userData = word;
            if (GlyphOf(slot) is { } glyph) glyph.Key = KitKeyOf(word);
        }

        // The word a slot draws now, or null
        public static string KeyOf(VisualElement slot) => slot?.userData as string is { Length: > 0 } w && Kit.ContainsKey(w) ? w : null;
    }
}
