using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Bubble: the guide's signed tip, a tail on any side, its actions.
    // The Bubble (the Lab's components/talk.js "bubble"): one bubble for every tip, remark, walkthrough step and invitation -- solid on
    // the card or glass over the camera, a tail down, up, left or right or none (one size, --ts-bubble-tail), signed with the guide's
    // spark and name (Signed: On), its words, an actions slot. Form: a speech bubble, or Floating (the beat card: more room); Secret: the
    // psst bubble (narrower, caption words, a thin accent outline). Its face is the card or glass surface (TsSurface, no hand frame of
    // its own). Premium: a drawn triangle tail; Playful's solid
    // bubble: TsRoughFrame (the hand generator: face, lip, line and the tail in one outline). In a conversation (the guide's panel, DC-85):
    // Mine is the visitor's own words (at the right, the accent ground, unsigned); Note is a small line between them (centred, the
    // field's raised ground, caption words, an optional picture at its start: "Showed you: ...").
    [UxmlElement]
    public partial class TsBubble : VisualElement
    {
        public const string Block = "ts-bubble";
        public static readonly string[] Tails = { "none", "down", "up", "left", "right" };
        public static readonly string[] Surfaces = { "solid", "glass" };

        private readonly TsRoughFrame _frame = new() { name = "rough" };
        private readonly VisualElement _tail = new() { name = "tail", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _in = new() { name = "in" };
        private readonly VisualElement _sign = new() { name = "sign", pickingMode = PickingMode.Ignore };
        private readonly TsText _who = new("", "small") { UnityBox = true, name = "who", pickingMode = PickingMode.Ignore, Weight = "bold" };
        private readonly TsText _words = new("", "body") { UnityBox = true, name = "words", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _actions = new() { name = "actions" };
        private readonly VisualElement _picture = new() { name = "picture", pickingMode = PickingMode.Ignore };
        private string _tailSide = "none", _surface = "solid";

        public TsBubble() : this("") { }

        public TsBubble(string words, string tail = "down", string surface = "solid", string who = "Azu")
        {
            AddToClassList(Block);
            _frame.AddToClassList(Block + "__rough");
            hierarchy.Add(_frame);
            _tail.AddToClassList(Block + "__tail");
            _tail.generateVisualContent += DrawTail;
            hierarchy.Add(_tail);
            _in.AddToClassList(Block + "__in");
            _sign.AddToClassList(Block + "__sign");
            _sign.Add(new TsIcon("spark"));  // the guide's signature star: one filled 4-point star (V11 mock, G-A 15)
            _who.AddToClassList(Block + "__who");
            _sign.Add(_who);
            _picture.AddToClassList(Block + "__picture");
            TsMediaFrame.Thumb(_picture, "s", false);
            _picture.style.display = DisplayStyle.None;
            _in.Add(_sign);
            _words.AddToClassList(Block + "__text");
            _in.Add(_words);
            _actions.AddToClassList(Block + "__acts");
            _in.Add(_actions);
            hierarchy.Add(_picture);
            hierarchy.Add(_in);
            Words = words;
            Who = who;
            Tail = tail;
            Surface = surface;
            RegisterCallback<GeometryChangedEvent>(_ => PlaceRoughTail());
        }

        public override VisualElement contentContainer => _actions;
        public TsRoughFrame Rough => _frame;

        // Live (DC-150): the guide's offer wears the living light (TsLight.Live); its owner sets the mood (the offer: one turn, then still)
        public bool Live
        {
            get => LiveLayer != null;
            set
            {
                if (value == Live) return;
                EnableInClassList(Block + "--live", value);
                if (value) LiveLayer = (_light ??= TsLight.Of(this)).Live(this);
                else { LiveLayer.Remove(); LiveLayer = null; }
            }
        }
        private TsLight _light;
        public TsLight.LiveLayer LiveLayer { get; private set; }

        [UxmlAttribute] public string Words { get => _words.text; set => _words.text = value ?? ""; }
        // The words' text element (the read-along lights it: TsReadAlong.On)
        public TextElement WordsText => _words;
        [UxmlAttribute] public string Who { get => _who.text; set => _who.text = value ?? ""; }
        [UxmlAttribute] public string Tail { get => _tailSide; set { _tailSide = Array.IndexOf(Tails, value) >= 0 ? value : "none"; TsParts.Option(this, Block, "tail", Tails, _tailSide); PlaceRoughTail(); } }
        [UxmlAttribute] public string Surface { get => _surface; set { _surface = Array.IndexOf(Surfaces, value) >= 0 ? value : "solid"; TsParts.Modifier(this, Block, Surfaces, _surface); TsSurface.Wear(this, _surface == "glass" ? "glass" : "card", "m", false); } }

        // The guide's spark and name at its start (Signed: On)
        [UxmlAttribute] public bool Unsigned { get => ClassListContains(Block + "--unsigned"); set => EnableInClassList(Block + "--unsigned", value); }
        // The visitor's own words in a conversation
        [UxmlAttribute] public bool Mine { get => ClassListContains(Block + "--mine"); set => EnableInClassList(Block + "--mine", value); }
        // A small line between the words of a conversation
        [UxmlAttribute] public bool Note { get => ClassListContains(Block + "--note"); set { EnableInClassList(Block + "--note", value); ShowWords(); } }

        // A small picture at the bubble's start (null: none)
        public Texture2D Picture
        {
            get => _pictureTexture;
            set
            {
                _pictureTexture = value;
                _picture.style.backgroundImage = value != null ? new StyleBackground(value) : new StyleBackground(StyleKeyword.None);
                _picture.style.display = value != null ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }
        private Texture2D _pictureTexture;

        // Floating on its own over the page (the beat card): more room between its parts
        [UxmlAttribute] public bool Floating { get => ClassListContains(Block + "--form-floating"); set => EnableInClassList(Block + "--form-floating", value); }
        // Flat (a conversation's message, LY2-34 R, DC-285, AT-247 = V11): a filled face with no outline, lip, tail or hand line in both styles;
        // the guide's words on --ts-talk-guide, the visitor's (Mine) on the accent
        [UxmlAttribute] public bool Flat { get => ClassListContains(Block + "--flat"); set => EnableInClassList(Block + "--flat", value); }
        // The Secret line's psst bubble
        [UxmlAttribute] public bool Secret { get => ClassListContains(Block + "--secret"); set { EnableInClassList(Block + "--secret", value); ShowWords(); } }

        // Secret and Note: the words a caption (Secret in italics)
        private void ShowWords()
        {
            _words.Role = Secret || Note ? "caption" : "body";
            _words.Italic = Secret;
        }

        // The rough frame's tail where the Premium one sits: its middle --ts-space-6 + its depth along a bottom or top side, --ts-space-3 +
        // its depth down a left or right side (the Lab's tail offsets; lengths read through the look's resolver), on the side it points from
        private void PlaceRoughTail()
        {
            if (_tailSide == "none") { _frame.TailAt = -1f; return; }
            _frame.TailSide = _tailSide == "down" ? "bottom" : _tailSide == "up" ? "top" : _tailSide;
            if (!ThemeController.TryResolverFor(this, out var theme) || !theme.TryPixels("--ts-bubble-tail", out float depth)) return;
            _frame.Tail = depth;
            bool across = _tailSide == "down" || _tailSide == "up";
            float length = across ? layout.width : layout.height;
            if (float.IsNaN(length) || length <= 0f || !theme.TryPixels(across ? "--ts-space-6" : "--ts-space-3", out float offset)) return;
            _frame.TailAt = Mathf.Clamp01((offset + depth) / length);
        }

        // Premium's tail: a triangle of the bubble's ground (the tail's text colour), its base on the bubble's edge, as wide as twice its
        // depth (the element is depth x depth, at the tail's place outside the edge)
        private void DrawTail(MeshGenerationContext mgc)
        {
            var r = _tail.contentRect;
            float d = Mathf.Min(r.width, r.height);
            if (d <= 0f || _tailSide == "none") return;
            Vector2 c = r.center, a, b, tip;
            switch (_tailSide)
            {
                case "up": a = new Vector2(c.x - d, r.yMax); b = new Vector2(c.x + d, r.yMax); tip = new Vector2(c.x, r.yMin); break;
                case "left": a = new Vector2(r.xMax, c.y - d); b = new Vector2(r.xMax, c.y + d); tip = new Vector2(r.xMin, c.y); break;
                case "right": a = new Vector2(r.xMin, c.y - d); b = new Vector2(r.xMin, c.y + d); tip = new Vector2(r.xMax, c.y); break;
                default: a = new Vector2(c.x - d, r.yMin); b = new Vector2(c.x + d, r.yMin); tip = new Vector2(c.x, r.yMax); break;
            }
            var p = mgc.painter2D;
            p.fillColor = _tail.resolvedStyle.color;
            p.BeginPath();
            p.MoveTo(a);
            p.LineTo(tip);
            p.LineTo(b);
            p.ClosePath();
            p.Fill();
        }
    }
}
