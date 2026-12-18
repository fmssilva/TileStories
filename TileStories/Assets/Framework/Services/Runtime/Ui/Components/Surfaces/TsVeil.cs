// The Veil: the mode's glass over what lies under a piece, filling its parent.
using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsVeil : VisualElement
    {
        public const string Block = "ts-veil";
        public static readonly string[] Forms = { "glass", "scrim" };

        private string _form = "glass";

        public TsVeil() : this("glass") { }

        public TsVeil(string form)
        {
            AddToClassList(Block);
            Form = form;
        }

        [UxmlAttribute] public string Form { get => _form; set { _form = Array.IndexOf(Forms, value) >= 0 ? value : "glass"; TsParts.Modifier(this, Block, Forms, _form); } }
    }
}
