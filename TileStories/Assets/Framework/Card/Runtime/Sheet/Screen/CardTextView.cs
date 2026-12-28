using System.Collections.Generic;
using UnityEngine.UIElements;
using UnityEngine.UIElements.Experimental;

namespace TileStories.Card
{
    // A card long text: one Label per paragraph, glossary words as links.
    // Paragraphs from GlossaryMarkup.Paragraphs (_3.1 section 6); given kit type classes, a Label wears them as a TsText paragraph.
    // ONE definition panel opens under the paragraph whose word was tapped; a second tap closes it.
    public sealed class CardTextView
    {
        public enum FirstParagraph { Normal, Lede, DropCap, DropCapFlow }

        public const int DropCapLines = 2;

        public VisualElement Root { get; }
        public IReadOnlyList<Label> Paragraphs => _paragraphs.Shown;
        public Label DropCap { get; }
        public VisualElement DefinitionPanel { get; }
        public Label DefinitionTitle { get; }
        public Label DefinitionText { get; }
        public string OpenTerm { get; private set; }

        public float Leading { get; set; }
        public string Size { get; set; } = "";
        public Label FlowBeside { get; private set; }
        public Label FlowUnder { get; private set; }

        private readonly string _paragraphClass;
        private readonly string[] _kitClasses;
        private readonly VisualElement _capRow;
        private readonly ElementPool<Label> _paragraphs;
        private CardGlossary _glossary;
        private string _flowText;
        private float _flowWidth = -1f;

        public CardTextView(string paragraphClass, params string[] kitClasses)
        {
            _paragraphClass = paragraphClass;
            _kitClasses = kitClasses ?? System.Array.Empty<string>();
            _paragraphs = new ElementPool<Label>(NewParagraph, label =>
            {
                label.RemoveFromClassList("card-text__beside-cap");
                label.RemoveFromClassList(FlowClass);
                label.style.display = StyleKeyword.Null;
                label.RemoveFromHierarchy();
            });
            Root = new VisualElement();
            Root.AddToClassList("card-text");

            _capRow = new VisualElement();
            _capRow.AddToClassList("card-text__cap-row");
            DropCap = new Label { name = "card-text-dropcap" };
            DropCap.AddToClassList("card-text__dropcap");
            DropCap.RegisterCallback<CustomStyleResolvedEvent>(_ => SizeCap());
            DropCap.RegisterCallback<GeometryChangedEvent>(_ => SizeCap());
            _capRow.Add(DropCap);

            DefinitionPanel = new VisualElement { name = "card-text-definition" };
            DefinitionPanel.AddToClassList("card-text__definition");
            DefinitionTitle = new Label();
            DefinitionTitle.AddToClassList("card-text__definition-title");
            DefinitionText = new Label();
            DefinitionText.AddToClassList("card-text__definition-text");
            DefinitionPanel.Add(DefinitionTitle);
            DefinitionPanel.Add(DefinitionText);
            TileStories.Services.TsTap.Hook(DefinitionPanel, CloseDefinition, look: TileStories.Services.TsTap.Looks.None);
        }

        public void Bind(IReadOnlyList<string> paragraphs, CardGlossary glossary, FirstParagraph first = FirstParagraph.Normal)
        {
            Clear();
            _glossary = glossary;
            for (int i = 0; i < paragraphs.Count; i++)
            {
                string text = paragraphs[i];
                var label = Sized(_paragraphs.Take());
                label.EnableInClassList("card-text__lede", i == 0 && first == FirstParagraph.Lede);
                if (i == 0 && first == FirstParagraph.DropCapFlow && TrySplitInitial(text, out string flowInitial, out string flowRest))
                {
                    DropCap.text = flowInitial;
                    label.text = RichText(flowRest);
                    label.AddToClassList("card-text__beside-cap");
                    label.AddToClassList(FlowClass);
                    _capRow.Add(label);
                    Root.Add(_capRow);
                    FlowBeside = label;
                    FlowUnder = Sized(_paragraphs.Take());
                    FlowUnder.text = "";
                    FlowUnder.style.display = DisplayStyle.None;
                    Root.Add(FlowUnder);
                    _flowText = flowRest;
                    _flowWidth = -1f;
                    Flow();
                }
                else if (i == 0 && first == FirstParagraph.DropCap && TrySplitInitial(text, out string initial, out string rest))
                {
                    DropCap.text = initial;
                    label.text = RichText(rest);
                    label.AddToClassList("card-text__beside-cap");
                    _capRow.Add(label);
                    Root.Add(_capRow);
                }
                else
                {
                    label.text = RichText(text);
                    Root.Add(label);
                }
            }
        }

        public void Clear()
        {
            CloseDefinition();
            _paragraphs.ReleaseAll();
            DropCap.text = "";
            DropCap.style.height = StyleKeyword.Null;
            DropCap.style.marginTop = StyleKeyword.Null;
            _capRow.RemoveFromHierarchy();
            _glossary = null;
            FlowBeside = FlowUnder = null;
            _flowText = null;
        }

        public const string FlowClass = "card-text__beside-cap--flow";
        public const string CapPitch = "--ts-cmp-card-dropcap-pitch", CapLift = "--ts-cmp-card-dropcap-lift";

        public static (float Height, float Lift) CapBox(float bodySize, float capSize, float pitch, float lift) =>
            (DropCapLines * pitch * bodySize, -lift * capSize);

        private void SizeCap()
        {
            if (FlowBeside == null || !TileStories.Services.ThemeController.TryResolverFor(DropCap, out var theme) || !theme.TryNumber(CapPitch, out float pitch) || !theme.TryNumber(CapLift, out float lift)) return;
            float body = FlowBeside.resolvedStyle.fontSize, cap = DropCap.resolvedStyle.fontSize;
            if (float.IsNaN(body) || float.IsNaN(cap) || body <= 0f || cap <= 0f) return;
            var (height, top) = CapBox(body, cap, pitch, lift);
            if (UnityEngine.Mathf.Abs(DropCap.resolvedStyle.height - height) > 0.25f) DropCap.style.height = height;
            if (UnityEngine.Mathf.Abs(DropCap.resolvedStyle.marginTop - top) > 0.25f) DropCap.style.marginTop = top;
        }

        private void Flow()
        {
            if (FlowBeside == null || _flowText == null) return;
            SizeCap();
            if (FlowBeside.panel == null)
            {
                FlowBeside.RegisterCallbackOnce<AttachToPanelEvent>(_ => Flow());
                return;
            }
            float width = FlowBeside.contentRect.width;
            if (float.IsNaN(width) || !(width > 0f) || UnityEngine.Mathf.Abs(width - _flowWidth) < 0.5f) return;
            _flowWidth = width;
            var beside = FlowBeside;
            var cut = DropCapRule.Split(_flowText, width, DropCapLines,
                run => beside.MeasureTextSize(run, 0f, VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined).x);
            beside.text = RichText(cut.Beside);
            FlowUnder.text = cut.Under.Length > 0 ? RichText(cut.Under) : "";
            FlowUnder.style.display = cut.Under.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void ToggleTerm(string term, string shownWords, int index)
        {
            if (OpenTerm != null && CardGlossary.SameTerm(OpenTerm, term))
            {
                CloseDefinition();
                return;
            }
            string definition = _glossary?.Definition(term);
            var shown = _paragraphs.Shown;
            if (definition == null || index < 0 || index >= shown.Count) return;
            OpenTerm = term;
            DefinitionTitle.text = shownWords;
            DefinitionText.text = definition;
            DefinitionPanel.RemoveFromHierarchy();
            var anchor = shown[index].parent == _capRow ? _capRow : shown[index];
            Root.Insert(Root.IndexOf(anchor) + 1, DefinitionPanel);
        }

        public void CloseDefinition()
        {
            OpenTerm = null;
            DefinitionPanel.RemoveFromHierarchy();
        }

        private string RichText(string paragraph)
        {
            string text = GlossaryMarkup.ToRichText(GlossaryMarkup.Parse(paragraph), t => _glossary != null && _glossary.Knows(t));
            return ElementStyle.WithLeading(text, Leading);
        }

        private static bool TrySplitInitial(string paragraph, out string initial, out string rest)
        {
            initial = rest = null;
            if (string.IsNullOrEmpty(paragraph) || paragraph.StartsWith("[[") || !char.IsLetterOrDigit(paragraph[0])) return false;
            initial = paragraph.Substring(0, 1);
            rest = paragraph.Substring(1);
            return true;
        }

        private Label Sized(Label label)
        {
            foreach (string size in TileStories.Services.TsText.Sizes)
                if (TileStories.Services.TsText.SizeClass(size) is string c) label.EnableInClassList(c, _kitClasses.Length > 0 && size == Size);
            return label;
        }

        private Label NewParagraph(int at)
        {
            var label = new Label { enableRichText = true };
            if (_kitClasses.Length > 0) { label.AddToClassList(TileStories.Services.TsText.FlushClass); label.AddToClassList(TileStories.Services.TsText.ParagraphClass); }
            else label.AddToClassList("card-text__paragraph");
            label.AddToClassList(_paragraphClass);
            foreach (string kit in _kitClasses) label.AddToClassList(kit);
            label.RegisterCallback<PointerUpLinkTagEvent>(evt => ToggleTerm(evt.linkID, evt.linkText, at));
            label.RegisterCallback<GeometryChangedEvent>(_ =>
            {
                if (label == FlowBeside) Flow();
            });
            return label;
        }
    }
}
