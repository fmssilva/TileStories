// The Bubble: the guide's signed tip, a tail down, its actions.
// smooth in the accent, the Azu's a smooth tone beside it (no outline on either). Plain: a person's name, no spark.
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsBubble : VisualElement
    {
        public const string Block = "ts-bubble";
        public const string ThreadClass = Block + "-thread";

        // The holder of a conversation's bubbles (a dialogue block, the guide's talk): the kit's thread column.
        public static VisualElement ThreadHolder(string name = "thread")
        {
            var holder = new VisualElement { name = name };
            holder.AddToClassList(ThreadClass);
            return holder;
        }
        public static readonly string[] Tails = { "none", "down" };

        private readonly TsRoughFrame _frame = new() { name = "rough" };
        private readonly VisualElement _tail = new() { name = "tail", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _in = new() { name = "in" };
        private readonly VisualElement _sign = new() { name = "sign", pickingMode = PickingMode.Ignore };
        private readonly TsText _who = new("", "small-label") { UnityBox = true, name = "who", pickingMode = PickingMode.Ignore };
        private readonly TsText _words = new("", "body") { UnityBox = true, name = "words", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _actions = new() { name = "actions" };
        private readonly VisualElement _picture = new() { name = "picture", pickingMode = PickingMode.Ignore };
        private string _tailSide = "none";

        public TsBubble() : this("") { }

        // who: null = the mascot's name from its word cell (Guide > The mascot > Name), never a literal name (checklist 35).
        public TsBubble(string words, string tail = "down", string who = null)
        {
            who ??= AppWords.Get(CardStrings.Keys.MascotCalled);
            AddToClassList(Block);
            AddToClassList(Block + "--solid");
            TsSurface.Wear(this, "card", "m", false);
            _frame.AddToClassList(Block + "__rough");
            hierarchy.Add(_frame);
            _tail.AddToClassList(Block + "__tail");
            _tail.generateVisualContent += DrawTail;
            hierarchy.Add(_tail);
            _in.AddToClassList(Block + "__in");
            _sign.AddToClassList(Block + "__sign");
            _sign.Add(new TsIcon(TsIcons.Spark));
            _who.AddToClassList(Block + "__who");
            _sign.Add(_who);
            _picture.AddToClassList(Block + "__picture");
            TsMediaFrame.InlineThumb(_picture);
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
            RegisterCallback<GeometryChangedEvent>(_ => PlaceRoughTail());
            ButtonStates.Hook(this, Face);
            if (hierarchy.Children().OfType<TsVolume>().FirstOrDefault() is { } body) body.FacePainted += _tail.MarkDirtyRepaint;
        }

        public override VisualElement contentContainer => _actions;
        public TsRoughFrame Rough => _frame;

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
        public TextElement WordsText => _words;
        public TsText WhoText => _who;
        [UxmlAttribute] public string Who { get => _who.text; set => _who.text = value ?? ""; }
        [UxmlAttribute] public string Tail { get => _tailSide; set { _tailSide = Array.IndexOf(Tails, value) >= 0 ? value : "none"; TsParts.Option(this, Block, "tail", Tails, _tailSide); PlaceRoughTail(); } }

        [UxmlAttribute] public bool Plain { get => ClassListContains(Block + "--plain"); set => EnableInClassList(Block + "--plain", value); }
        [UxmlAttribute] public bool Unsigned { get => ClassListContains(Block + "--unsigned"); set => EnableInClassList(Block + "--unsigned", value); }
        [UxmlAttribute] public bool Mine { get => ClassListContains(Block + "--mine"); set { EnableInClassList(Block + "--mine", value); Face(); } }
        [UxmlAttribute] public bool Note { get => ClassListContains(Block + "--note"); set { EnableInClassList(Block + "--note", value); ShowWords(); Face(); } }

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

        // Its role: a line of a conversation thread (the guide panel's talk) wears the guide bubble's face, no tail; the kit owns the face.
        [UxmlAttribute] public bool Thread { get => ClassListContains(Block + "--thread"); set { EnableInClassList(Block + "--thread", value); Face(); } }

        private void Face()
        {
            if (Mine) TsSurface.Wear(this, ComponentPicks.Of(this, ComponentPicks.BubbleMine), "m");
            else if (Thread || Note) TsSurface.Wear(this, ComponentPicks.Of(this, ComponentPicks.BubbleGuide), "m");
            _tail.MarkDirtyRepaint();
        }
        private void ShowWords() => _words.Role = Note ? "caption" : "body";

        private void PlaceRoughTail()
        {
            if (_tailSide == "none") { _frame.TailAt = -1f; return; }
            _frame.TailSide = "bottom";
            if (!ThemeController.TryResolverFor(this, out var theme) || !theme.TryPixels("--ts-bubble-tail", out float depth)) return;
            _frame.Tail = depth;
            float length = layout.width;
            if (float.IsNaN(length) || length <= 0f || !theme.TryPixels("--ts-space-6", out float offset)) return;
            _frame.TailAt = Mathf.Clamp01((offset + depth) / length);
        }

        private void DrawTail(MeshGenerationContext mgc)
        {
            var r = _tail.contentRect;
            float d = Mathf.Min(r.width, r.height);
            if (d <= 0f || _tailSide == "none") return;
            Vector2 c = r.center;
            var a = new Vector2(c.x - d, r.yMin);
            var b = new Vector2(c.x + d, r.yMin);
            var tip = new Vector2(c.x, r.yMax);
            var p = mgc.painter2D;
            // the tail is the bubble's own face: the colour its volume last painted (after VolumeRule.Seen), so tail and body show one alpha
            var volume = hierarchy.Children().OfType<TsVolume>().FirstOrDefault();
            if (volume == null || volume.SeenFace.a <= 0f) return;
            p.fillColor = volume.SeenFace;
            p.BeginPath();
            p.MoveTo(a);
            p.LineTo(tip);
            p.LineTo(b);
            p.ClosePath();
            p.Fill();
        }
    }
}
