using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Chevron: Primary opens a panel or page, Secondary a row, Alert points the way.
    // The App tab's Chevron family (1.2.4, MD-483), defined once: Primary = the glass disc (S 36 in the 48 pt target) with its edge,
    // raised (open or close a panel or a page); Secondary = the disc's face at 40 %, no edge, no shadow (open a row, the filters;
    [UxmlElement]
    public partial class TsChevron : VisualElement
    {
        public const string Block = "ts-chevron";
        public const string Primary = "primary", Secondary = "secondary", Alert = "alert";
        public const string Up = "up", Down = "down", Left = "left", Right = "right";
        public static readonly string[] Forms = { Primary, Secondary, Alert };
        public static readonly string[] Directions = { Up, Down, Left, Right };
        public const string LookOption = "look";
        public static readonly string[] Looks = { "plain", "bold", "bold-light" };
        private static readonly CustomStyleProperty<Color> FaceToken = new("--chevron-face");
        private static readonly CustomStyleProperty<float> SecondaryAlphaToken = new("--chevron-secondary-alpha");
        private static readonly CustomStyleProperty<float> BreathToken = new("--chevron-breath");
        private static readonly CustomStyleProperty<Color> EdgeToken = new("--chevron-edge");
        private static readonly CustomStyleProperty<float> EdgeAlphaToken = new("--chevron-edge-alpha");

        private string _form = Primary;
        private string _direction = Down;
        private Color _face;
        private float _secondaryAlpha;
        private float _breath;
        private Color? _edge;
        private float _edgeAlpha;
        private IVisualElementScheduledItem _breathing;

        public TsChevron() : this(Down) { }

        public TsChevron(string direction, string form = Primary, Action clicked = null)
        {
            AddToClassList(Block);
            Button = new TsIconButton("down", "glass", "s", clicked) { name = "button" };
            Add(Button);
            Disc = Button.Q(className: TsIconButton.Block + "__disc");
            Direction = direction;
            Form = form;
            ShowLook();
            RegisterCallback<AttachToPanelEvent>(_ => ShowLook());
            RegisterCallback<CustomStyleResolvedEvent>(e =>
            {
                _face = e.customStyle.TryGetValue(FaceToken, out var c) ? c : default;
                if (e.customStyle.TryGetValue(SecondaryAlphaToken, out float a)) _secondaryAlpha = Mathf.Clamp01(a);
                _breath = e.customStyle.TryGetValue(BreathToken, out float b) ? b : 0f;
                _edge = e.customStyle.TryGetValue(EdgeToken, out var edge) ? edge : null;
                if (e.customStyle.TryGetValue(EdgeAlphaToken, out float ea)) _edgeAlpha = Mathf.Clamp01(ea);
                Show();
            });
            RegisterCallback<AttachToPanelEvent>(_ => Show());
            RegisterCallback<DetachFromPanelEvent>(_ => StopBreathing());
        }

        public static TsIcon Glyph(string direction)
        {
            var glyph = new TsIcon(GlyphKey(direction));
            glyph.AddToClassList(Block + "__glyph");
            return glyph;
        }

        private static string GlyphKey(string direction) => direction == Up ? "up" : direction == Left ? "back" : direction == Right ? "chev" : "down";

        public TsIconButton Button { get; }
        public VisualElement Disc { get; }
        public bool Breathing => _breathing != null;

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

        [UxmlAttribute] public string Form { get => _form; set { _form = Array.IndexOf(Forms, value) >= 0 ? value : Primary; TsParts.Modifier(this, Block, Forms, _form); Show(); } }

        [UxmlAttribute] public string Direction
        {
            get => _direction;
            set
            {
                _direction = Array.IndexOf(Directions, value) >= 0 ? value : Down;
                Button.Icon = GlyphKey(_direction);
            }
        }

        private void Show()
        {
            Button.Cta = _form == Alert;
            if (Disc != null)
            {
                var face = _face;
                face.a *= _secondaryAlpha;
                KitPaint.Face(Disc, _form == Secondary ? face : KitPaint.Sheet);
                var edge = _edge ?? default;
                edge.a *= _edgeAlpha;
                KitPaint.Edge(Disc, _edge.HasValue ? edge : KitPaint.Sheet);
            }
            bool breathe = _form == Alert && _breath > 0f && panel != null && !TsParts.LoopsStill(this);
            if (breathe && _breathing == null)
                _breathing = schedule.Execute(() => UiEffects.Attention(Disc ?? Button)).Every((long)(_breath * 1000f));
            else if (!breathe) StopBreathing();
        }

        private void StopBreathing()
        {
            _breathing?.Pause();
            _breathing = null;
        }

        private void ShowLook() => TsParts.Option(this, Block, LookOption, Looks, KitOptions.Chevron.Of(this));
    }
}
