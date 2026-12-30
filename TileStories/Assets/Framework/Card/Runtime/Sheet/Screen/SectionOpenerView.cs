using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    // A section's opener (_3.3 P4.4c1, R11, R10.7; R17.5's shared "Section Opener" component): the family's FILLED pill -- its icon, its
    // name in the display face, one meta line ("4 blocks · 9 min") -- and a full-width line in the same colour. Not sticky, not a button:
    // it names the chapter the sheet holds. Host-agnostic (R15.2): it knows no sheet, scroll or controller -- it draws what Show is given,
    // its colours painted from the theme BY NAME (NavTint: the family's fill, the ink on it), so a mode switch repaints it. Its look is
    // PoiCard.uss (.card-section-opener*); built to move into Runtime/UI/Components when the components land (S2).
    public sealed class SectionOpenerView
    {
        public const string RootClass = "card-section-opener";

        public VisualElement Root { get; }
        public VisualElement Pill { get; }
        public VisualElement Icon { get; }
        public Label Name { get; }
        public Label Meta { get; }
        public VisualElement Line { get; }

        private readonly NavTint _tint;

        public SectionOpenerView()
        {
            Root = new VisualElement { name = "card-section-opener", pickingMode = PickingMode.Ignore };
            Root.AddToClassList(RootClass);
            Pill = new VisualElement { name = "card-section-opener-pill", pickingMode = PickingMode.Ignore };
            Pill.AddToClassList(RootClass + "__pill");
            Icon = CardIconKeys.Slot();
            Icon.AddToClassList(RootClass + "__icon");
            Name = new TsText { name = "card-section-opener-name", pickingMode = PickingMode.Ignore };
            Name.AddToClassList(RootClass + "__name");
            Meta = new TsText { name = "card-section-opener-meta", pickingMode = PickingMode.Ignore };
            Meta.AddToClassList(RootClass + "__meta");
            Line = new VisualElement { name = "card-section-opener-line", pickingMode = PickingMode.Ignore };
            Line.AddToClassList(RootClass + "__line");
            Pill.Add(Icon);
            Pill.Add(Name);
            Pill.Add(Meta);
            Root.Add(Pill);
            Root.Add(Line);
            _tint = new NavTint(Root);
        }

        // An opener with no words (the tabs layout): only the family's coloured line -- an icon alone on a pill read as a stray badge
        public const string LineOnlyClass = RootClass + "--line-only";

        // Show a family's opener: its icon, its colour token (the fill; the ink is the theme's "<token>-ink"), its words and its meta line
        // (an empty name or meta is not drawn; with no name at all the pill goes and the line stays -- the tabs layout's opener says no
        // words, CardLayoutRule.OpenerShowsWords)
        public void Show(string iconKey, string colorToken, string name, string meta)
        {
            CardIconKeys.Set(Icon, iconKey);
            bool lineOnly = string.IsNullOrEmpty(name);
            Root.EnableInClassList(LineOnlyClass, lineOnly);
            Pill.style.display = lineOnly ? DisplayStyle.None : DisplayStyle.Flex;
            Name.text = name ?? "";
            Name.style.display = Name.text.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            Meta.text = meta ?? "";
            Meta.style.display = Meta.text.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            string ink = SectionSheetRule.InkOf(colorToken);
            _tint.Clear();
            _tint.Fill(Pill, colorToken);
            _tint.Fill(Line, colorToken);
            _tint.Icon(Icon, ink);
            _tint.Ink(Name, ink);
            _tint.Ink(Meta, ink);
        }
    }
}
