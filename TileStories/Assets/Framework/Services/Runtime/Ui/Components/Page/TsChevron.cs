using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Chevron: Primary opens a panel or page, Secondary a row, Alert points the way.
    // The App tab's Chevron family (1.2.4, MD-483), defined once: Primary = the glass disc (S 36 in the 48 pt target) with its edge,
    // raised (open or close a panel or a page); Secondary = the disc's face at 40 %, no edge, no shadow (open a row, the filters;
    // MD-336/392); Alert = the CTA's gold ring and a glow that breathes every 1.6 s (the way to a container in the world), still under
    // reduced motion. Up, down, left or right.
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
        public static string AppLook { get; private set; } = "plain";
        public static void UseLook(string look) => AppLook = Array.IndexOf(Looks, look) >= 0 ? look : Looks[0];
        public static void ResetStaticState() => AppLook = Looks[0];
        private static readonly CustomStyleProperty<Color> FaceToken = new("--ts-chevron-face");
        private static readonly CustomStyleProperty<float> SecondaryAlphaToken = new("--ts-chevron-secondary-alpha");
        private static readonly CustomStyleProperty<float> BreathToken = new("--ts-chevron-breath");

        private string _form = Primary;
        private string _direction = Down;
        private Color _face;
        private float _secondaryAlpha = 1f;
        private float _breath;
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
            TsParts.Option(this, Block, LookOption, Looks, AppLook);
            RegisterCallback<CustomStyleResolvedEvent>(e =>
            {
                _face = e.customStyle.TryGetValue(FaceToken, out var c) ? c : default;
                _secondaryAlpha = e.customStyle.TryGetValue(SecondaryAlphaToken, out float a) ? Mathf.Clamp01(a) : 1f;
                _breath = e.customStyle.TryGetValue(BreathToken, out float b) ? b : 0f;
                Show();
            });
            RegisterCallback<AttachToPanelEvent>(_ => Show());
            RegisterCallback<DetachFromPanelEvent>(_ => StopBreathing());
        }

        public TsIconButton Button { get; }
        public VisualElement Disc { get; }
        public bool Breathing => _breathing != null;

        // Drawn inside a larger tap target (a row, a card): it takes no tap or focus of its own
        public bool Passive
        {
            get => pickingMode == PickingMode.Ignore;
            set
            {
                this.Query<VisualElement>().ForEach(e => e.pickingMode = value ? PickingMode.Ignore : PickingMode.Position);
                Button.focusable = !value;
            }
        }

        [UxmlAttribute] public string Form { get => _form; set { _form = Array.IndexOf(Forms, value) >= 0 ? value : Primary; TsParts.Modifier(this, Block, Forms, _form); Show(); } }

        [UxmlAttribute] public string Direction
        {
            get => _direction;
            set
            {
                _direction = Array.IndexOf(Directions, value) >= 0 ? value : Down;
                Button.Icon = _direction == Up ? "up" : _direction == Left ? "back" : _direction == Right ? "chev" : "down";
            }
        }

        private void Show()
        {
            Button.Cta = _form == Alert;
            if (Disc != null)
            {
                var face = _face;
                face.a *= _secondaryAlpha;
                Disc.style.backgroundColor = _form == Secondary ? face : new StyleColor(StyleKeyword.Null);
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
    }
}
