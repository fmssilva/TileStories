// An icon field picks a function by name; blank: the action's own.
// An old drawing name (heart, gear) shows as its function; a drawing or symbol the list does not name but that still draws stays as
// itself; only a name that draws nothing is marked missing (U-ICONS-1).
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor
{
    public static class IconFunctionPopup
    {
        public const string OwnLabel = "The action's own";
        public const string DrawingSuffix = " (drawing)", SymbolSuffix = " (symbol)";

        public static string NameOf(string function)
        {
            if (string.IsNullOrEmpty(function)) return "";
            string words = function.Replace('_', ' ');
            return CultureInfo.InvariantCulture.TextInfo.ToUpper(words[0]) + words.Substring(1);
        }

        public static (string[] Keys, string[] Labels, int Selected) Options(string value, string actionIcon)
        {
            string own = TsIcons.FunctionOf(actionIcon);
            var keys = new List<string> { "" };
            var labels = new List<string> { own != "" ? OwnLabel + " (" + NameOf(own) + ")" : OwnLabel };
            foreach (var fn in TsIcons.All)
            {
                keys.Add(fn.Id);
                labels.Add(NameOf(fn.Id));
            }
            if (string.IsNullOrEmpty(value)) return (keys.ToArray(), labels.ToArray(), 0);
            string function = TsIcons.FunctionOf(value);
            if (function == "")
            {
                keys.Add(value);
                labels.Add(value + (!TsIcons.Resolves(value) ? ReferencePopupOptions.MissingSuffix : TsIcons.IsSymbol(value) ? SymbolSuffix : DrawingSuffix));
                function = value;
            }
            return (keys.ToArray(), labels.ToArray(), keys.IndexOf(function));
        }

        public static string Draw(string value, string actionIcon, float width)
        {
            var (keys, labels, selected) = Options(value, actionIcon);
            int picked = EditorGUILayout.Popup(selected, labels, GUILayout.Width(width));
            return picked == selected || picked < 0 ? value : keys[picked];
        }
    }
}
