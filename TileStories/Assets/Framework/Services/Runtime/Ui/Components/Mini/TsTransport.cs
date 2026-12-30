// The transport: one owner of the play, pause, seek and stop keys.
using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public static class TsTransport
    {
        public const string Block = "ts-transport";
        public static readonly string[] Keys = { TsIcons.Back10, TsIcons.Fwd10, TsIcons.Prev, TsIcons.Next, TsIcons.Play, TsIcons.Pause, TsIcons.Stop };

        public static bool IsMain(string key) => TsIcons.IsPlayback(key);

        // A key's role owns its look: the main (play/pause) key is the lead act, the others the minor keys (THE look rule).
        public static TsIconButton Key(string key, Action tapped, string name = null, string tooltip = null)
        {
            if (Array.IndexOf(Keys, key) < 0) throw new ArgumentException("not a transport key: " + key);
            var button = new TsIconButton(key, clicked: tapped) { Act = IsMain(key) ? TsIconButton.MainAct : TsIconButton.SecondaryAct, Lead = IsMain(key), Minor = !IsMain(key) };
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
