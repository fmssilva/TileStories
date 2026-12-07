using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Panel: a glass, solid or ink surface holding a block of content.
    // The Panel (the Lab's components/surfaces.js "panel"): a surface that holds a block of content -- glass (the dense tint: no blur in
    // UI Toolkit), solid or ink (the inverse plate) -- nested flat or raised. Premium: rounded on its radius; Playful: its hand-drawn
    // frame (panel-up, Surfaces.uss). Content goes into the panel itself.
    [UxmlElement]
    public partial class TsPanel : VisualElement
    {
        public const string Block = "ts-panel";
        public static readonly string[] Kinds = { "glass", "solid", "ink" };

        private string _kind = "solid";

        public TsPanel() : this("solid") { }

        public TsPanel(string kind)
        {
            AddToClassList(Block);
            TsParts.AddFrameAndRing(this);
            TsParts.Volume(this);
            Kind = kind;
        }

        [UxmlAttribute] public string Kind { get => _kind; set { _kind = Array.IndexOf(Kinds, value) >= 0 ? value : "solid"; TsParts.Modifier(this, Block, Kinds, _kind); } }

        // A panel inside another: flat (no shadow, no frame of its own)
        [UxmlAttribute] public bool Nested { get => ClassListContains(Block + "--nested"); set => EnableInClassList(Block + "--nested", value); }
    }
}
