using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Divider: the kit's one line between things, across or down.
    // (U-CL K6; Lists.uss paints it.)
    // Forms: hair = the hairline (--ts-line-width in --ts-hair: a heading's rule, a section's line, D-14), track = the track a stop row's
    // dots sit on (--ts-segment-height in --ts-progress-track: the Sub-row's dots), rail = the time line (--ts-timeline-rail in --ts-line:
    // the Timeline's lanes and its events' line to the next dot). Down = a vertical line. Its length and place are its host's.
    [UxmlElement]
    public partial class TsDivider : VisualElement
    {
        public const string Block = "ts-divider";
        public const string Hair = "hair", Track = "track", Rail = "rail";
        public static readonly string[] Forms = { Hair, Track, Rail };
        private static readonly string[] Ways = { "across", "down" };
        private string _form = Hair;

        public TsDivider() : this(Hair) { }

        public TsDivider(string form, bool down = false)
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            Form = form;
            Down = down;
        }

        [UxmlAttribute] public string Form { get => _form; set { _form = Array.IndexOf(Forms, value) >= 0 ? value : Hair; TsParts.Modifier(this, Block, Forms, _form); } }
        [UxmlAttribute] public bool Down { get => ClassListContains(Block + "--down"); set => TsParts.Modifier(this, Block, Ways, value ? "down" : "across"); }
    }
}
