// The Chevron: Primary opens a panel or page, Secondary a row.
// opens from -- accent, or the gold of a CTA line (no face, a gold ring and icon); with no line, a plain light disc.
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsChevron : VisualElement
    {
        public const string Block = "ts-chevron";
        public const string Primary = "primary", Secondary = "secondary";
        public const string Up = "up", Down = "down", Left = "left", Right = "right";
        public static readonly string[] Forms = { Primary, Secondary };
        public static readonly string[] Directions = { Up, Down, Left, Right };
        private string _form = Primary;
        private string _direction = Down;

        public TsChevron() : this(Down) { }

        public TsChevron(string direction, string form = Primary, Action clicked = null)
        {
            AddToClassList(Block);
            AddToClassList(TsIconButton.NoIconLabelsClass);
            Button = new TsIconButton(TsIcons.Down, clicked: clicked) { Minor = true, name = "button", OnPart = true };
            Add(Button);
            Disc = Button.Q(className: TsIconButton.Block + "__disc");
            Direction = direction;
            Form = form;
        }

        public static TsIcon Glyph(string direction)
        {
            var glyph = new TsIcon(GlyphKey(direction));
            glyph.AddToClassList(Block + "__glyph");
            return glyph;
        }

        private static string GlyphKey(string direction) => direction == Up ? TsIcons.Up : direction == Left ? TsIcons.Back : direction == Right ? TsIcons.Forward : TsIcons.Down;

        public TsIconButton Button { get; }
        public VisualElement Disc { get; }

        public bool Passive
        {
            get => pickingMode == PickingMode.Ignore;
            set
            {
                this.Query<VisualElement>().ForEach(e => e.pickingMode = value ? PickingMode.Ignore : PickingMode.Position);
                Button.focusable = !value;
            }
        }

        public const string RowClose = "row-close", OnPaper = "on-paper", OnTab = "on-tab";
        public static readonly string[] Wears = { RowClose, OnPaper, OnTab };
        public void Wear(string wear, bool on) { if (Array.IndexOf(Wears, wear) >= 0) EnableInClassList(Block + "--" + wear, on); }
        public bool Wearing(string wear) => ClassListContains(Block + "--" + wear);

        [UxmlAttribute] public string Form { get => _form; set { _form = Array.IndexOf(Forms, value) >= 0 ? value : Primary; TsParts.Modifier(this, Block, Forms, _form); } }

        public ButtonStateRule.ChevronLine? Line { get => Button.Line; set => Button.Line = value; }

        [UxmlAttribute] public string Direction
        {
            get => _direction;
            set
            {
                _direction = Array.IndexOf(Directions, value) >= 0 ? value : Down;
                Button.Icon = GlyphKey(_direction);
            }
        }
    }
}
