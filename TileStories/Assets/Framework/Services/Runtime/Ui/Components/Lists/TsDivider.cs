// The Divider: the kit's one line between things, across or down; level 2 (AT-261/272): track and rail wear one look, --ts-divider*.
using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsDivider : VisualElement
    {
        public const string Block = "ts-divider";
        public const string Track = "track", Rail = "rail";
        public static readonly string[] Forms = { Track, Rail };
        private static readonly string[] Ways = { "across", "down" };
        private string _form = Track;

        public TsDivider() : this(Track) { }

        public TsDivider(string form, bool down = false)
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            Form = form;
            Down = down;
        }

        [UxmlAttribute] public string Form { get => _form; set { _form = Array.IndexOf(Forms, value) >= 0 ? value : Track; TsParts.Modifier(this, Block, Forms, _form); } }
        [UxmlAttribute] public bool Down { get => ClassListContains(Block + "--down"); set => TsParts.Modifier(this, Block, Ways, value ? "down" : "across"); }
    }
}
