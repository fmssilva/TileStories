// The transport: one owner of the play, pause, seek and stop keys.
using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public static class TsTransport
    {
        public const string Block = "ts-transport";
        public static readonly string[] Keys = { TsIcons.Back10, TsIcons.Fwd10, TsIcons.Prev, TsIcons.Next, TsIcons.Play, TsIcons.Pause, TsIcons.Stop };
        public static readonly string[] Sizes = { "s", "m" };

        public static bool IsMain(string key) => TsIcons.IsPlayback(key);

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
