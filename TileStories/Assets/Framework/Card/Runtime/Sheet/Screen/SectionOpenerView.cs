using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    // A section's opener (_3.3 P4.4c1, R11, R10.7; R17.5's shared "Section Opener" component): the family's FILLED pill -- its icon, its
    // name in the display face, one meta line ("4 blocks · 9 min") -- and a full-width line in the same colour. Not sticky, not a button:
    // it names the chapter the sheet holds. Host-agnostic (R15.2): it knows no sheet, scroll or controller -- it draws what Show is given.
    // The pill is the kit's TsBadge filled in the family's token (Fill: face in the token, words and icon in its "-ink"), the meta a TsText
    // in that ink, the line a kit TsDivider in the token; the kit repaints them on a mode switch. PoiCard.uss places them only.
    public sealed class SectionOpenerView
    {
        public const string RootClass = "card-section-opener";

        public VisualElement Root { get; }
        public TsBadge Pill { get; }
        public TsIcon Icon => Pill.Q<TsIcon>("check");
        public Label Name => Pill.Text;
        public TsText Meta { get; }
        public TsDivider Line { get; }

        public SectionOpenerView()
        {
            Root = new VisualElement { name = "card-section-opener", pickingMode = PickingMode.Ignore };
            Root.AddToClassList(RootClass);
            Pill = new TsBadge { name = "card-section-opener-pill" };
            Pill.AddToClassList(RootClass + "__pill");
            Pill.Text.AddToClassList(RootClass + "__name");
            Meta = new TsText { name = "card-section-opener-meta", pickingMode = PickingMode.Ignore };
            Meta.AddToClassList(RootClass + "__meta");
            Line = new TsDivider { name = "card-section-opener-line", pickingMode = PickingMode.Ignore };
            Line.AddToClassList(RootClass + "__line");
            Pill.Add(Meta);
            Root.Add(Pill);
            Root.Add(Line);
        }

        // An opener with no words (the tabs layout): only the family's coloured line -- an icon alone on a pill read as a stray badge
        public const string LineOnlyClass = RootClass + "--line-only";

        // Show a family's opener: its icon, its colour token (the fill; the ink is the theme's "<token>-ink"), its words and its meta line
        // (an empty name or meta is not drawn; with no name at all the pill goes and the line stays -- the tabs layout's opener says no
        // words, CardLayoutRule.OpenerShowsWords)
        public void Show(string iconKey, string colorToken, string name, string meta)
        {
            Pill.Icon = CardIconKeys.KitKeyOf(iconKey);
            bool lineOnly = string.IsNullOrEmpty(name);
            Root.EnableInClassList(LineOnlyClass, lineOnly);
            Pill.style.display = lineOnly ? DisplayStyle.None : DisplayStyle.Flex;
            Pill.Words = name ?? "";
            Meta.text = meta ?? "";
            Meta.style.display = Meta.text.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            Pill.Fill = colorToken;
            Meta.Ink = SectionSheetRule.InkOf(colorToken);
            Line.Ink = colorToken;
        }
    }
}
