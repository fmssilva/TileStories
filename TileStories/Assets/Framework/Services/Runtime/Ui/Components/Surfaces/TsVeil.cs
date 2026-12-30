// The Veil: the mode's glass over what lies under a piece.
// It fills its parent; glass by default (every panel's veil) = the one glass drawn by its volume (TsSurface.Glass, U-KIT-LAYERS), scrim: the sheet's dim,
// cover: the --ts-veil-glass face over a whole piece (no blur: developer 29 Dec).
using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsVeil : VisualElement
    {
        public const string Block = "ts-veil";
        public static readonly string[] Forms = { "glass", "scrim", "cover" };

        private string _form = "glass";

        public TsVeil() : this("glass") { }

        public TsVeil(string form)
        {
            AddToClassList(Block);
            Form = form;
        }

        [UxmlAttribute] public string Form { get => _form; set { _form = Array.IndexOf(Forms, value) >= 0 ? value : "glass"; TsParts.Modifier(this, Block, Forms, _form); TsSurface.Glass(this, _form == "glass"); } }
    }
}
