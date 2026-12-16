// The Veil: the mode's glass over what lies under a piece, filling its parent.
using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The App tab's one veil (DC-155, DC-286, AT-103): frosted light glass in the light modes, dark glass in the dark ones
    // (--ts-veil-glass), over whatever is under the piece it sits behind (the path list, the gallery's filters, the voice recorder, the
    // demo hand's skipped middle). Form scrim (U-CL K3b): the dim behind a question or a sheet at Full (--ts-scrim: the Dialog's, the
    // Sheet's). Clients place it and take its tap; the look is Surfaces.uss's.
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
