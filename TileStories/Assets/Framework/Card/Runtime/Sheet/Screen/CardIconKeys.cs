// The card's icon words and the kit icon function each one shows.
// Every word maps to a TsIcons function, never a drawing (U-ICONS-CARD); saved words stay valid. A slot is a box
// the part's sheet sizes, holding one TsIcon; a mark (MarkClass) is a part's own glyph, inked as words for Words On Picture.
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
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

        private static readonly Dictionary<string, string> Icons = new()
        {
            [ShowOnWall] = TsIcons.OnTheWall, [Time] = TsIcons.Time, [Access] = TsIcons.Accessibility, [Location] = TsIcons.Visit, [Info] = TsIcons.About,
            [Ticket] = TsIcons.Tickets, [Light] = TsIcons.Light, [OpenBlock] = TsIcons.JumpTo, [Picture] = TsIcons.Media, [Listen] = TsIcons.Listen,
            [Book] = TsIcons.Story, [Play] = TsIcons.Games, [People] = TsIcons.Community, [Sources] = TsIcons.Sources, [More] = TsIcons.More,
            [Menu] = TsIcons.Read, [Grid] = TsIcons.Grid, [Split] = TsIcons.Compare, [Zoom] = TsIcons.Search, [Cube] = TsIcons.Model3d,
            [Panorama] = TsIcons.View360, [Video] = TsIcons.Video, [Timeline] = TsIcons.Timeline, [Chat] = TsIcons.Chat, [Chart] = TsIcons.Chart,
            [Star] = TsIcons.Rating, [Animate] = TsIcons.Animate,
        };

        public static readonly IReadOnlyList<string> All = new[]
        {
            ShowOnWall, Time, Access, Location, Info, Ticket, Light, OpenBlock, Picture, Listen, Book, Play, People, Sources, More, Menu, Grid,
            Split, Zoom, Cube, Panorama, Video, Timeline, Chat, Chart, Star, Animate,
        };

        public const string SlotClass = "card-icon", GlyphClass = "card-icon__glyph";

        public const string MarkClass = "card-glyph";

        public static TsIcon Glyph(string uiKey)
        {
            var glyph = new TsIcon(uiKey);
            glyph.AddToClassList(MarkClass);
            return glyph;
        }

        public static string KitKeyOf(string word) => word != null && Icons.TryGetValue(word, out string k) ? k : "";

        public static VisualElement Slot()
        {
            var slot = new VisualElement { pickingMode = PickingMode.Ignore };
            slot.AddToClassList(SlotClass);
            var glyph = new TsIcon { name = "glyph" };
            glyph.AddToClassList(GlyphClass);
            slot.Add(glyph);
            return slot;
        }

        public static TsIcon GlyphOf(VisualElement slot) => slot?.Q<TsIcon>("glyph");

        public static void Set(VisualElement slot, string word)
        {
            slot.userData = word;
            if (GlyphOf(slot) is { } glyph) glyph.Key = KitKeyOf(word);
        }

        public static string KeyOf(VisualElement slot) => slot?.userData as string is { Length: > 0 } w && Icons.ContainsKey(w) ? w : null;
    }
}
