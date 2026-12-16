// The transport: one owner of the play, pause, seek and stop keys.
using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The transport (AT-173; md-03, md-04, the guide's strip, Mini and options): its keys -- back 10, forward 10, previous, next, play,
    // pause, stop -- one look each: play and pause the main disc (L), the others glass at the row's size (s: the guide's dock and
    // Mini; m: an item's time row, md-03). Row: the keys spread across one line (the options sheet). Mini.uss.
    public static class TsTransport
    {
        public const string Block = "ts-transport";
        public static readonly string[] Keys = { "back10", "fwd10", "prev", "next", "play", "pause", "stop" };
        public static readonly string[] Sizes = { "s", "m" };

        public static bool IsMain(string key) => key == "play" || key == "pause";

        public static TsIconButton Key(string key, Action tapped, string size = "s", string name = null, string tooltip = null)
        {
            if (Array.IndexOf(Keys, key) < 0) throw new ArgumentException("not a transport key: " + key);
            var button = new TsIconButton(key, IsMain(key) ? "main" : "glass", IsMain(key) ? "l" : Array.IndexOf(Sizes, size) >= 0 ? size : "s", tapped);
            if (name != null) button.name = name;
            if (tooltip != null) button.tooltip = tooltip;
            button.AddToClassList(Block + "__key");
            if (IsMain(key)) button.AddToClassList(Block + "__key--main");
            return button;
        }

        public static VisualElement Row(string name)
        {
            var row = new VisualElement { name = name };
            row.AddToClassList(Block);
            return row;
        }
    }
}
