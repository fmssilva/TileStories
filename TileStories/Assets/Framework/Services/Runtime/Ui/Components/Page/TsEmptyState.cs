// States > Empty: a target not there yet, with its own picture.
// States > Empty: a target not there yet; its own picture (Art: a TsIllustration kind, empty = none), pill, title, line and ways on.
// Callers pick the Art and never add a picture into it (U-KIT-SCAN C4).
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsEmptyState : VisualElement
    {
        public const string Block = "ts-empty";

        public TsEmptyState() : this("", "") { }

        public TsEmptyState(string title, string line, string art = "")
        {
            AddToClassList(Block);
            Illustration = new VisualElement { name = "illustration", pickingMode = PickingMode.Ignore };
            Illustration.AddToClassList(Block + "__illustration");
            Add(Illustration);
            Pill = new TsBadge(AppWords.Get("soon_pill").ToUpperInvariant(), "soon") { name = "pill" };
            Pill.AddToClassList(Block + "__pill");
            Add(Pill);
            Title = new TsText(title, "title") { name = "title" };
            Title.AddToClassList(Block + "__title");
            Add(Title);
            Line = new TsText(line, "body") { name = "line" };
            Line.AddToClassList(Block + "__line");
            Add(Line);
            Actions = new VisualElement { name = "actions" };
            Actions.AddToClassList(Block + "__actions");
            Add(Actions);
            Art = art;
        }

        [UxmlAttribute]
        public string Art
        {
            get => Picture?.Kind ?? "";
            set
            {
                Illustration.Clear();
                Picture = string.IsNullOrEmpty(value) ? null : new TsIllustration(value);
                if (Picture != null) Illustration.Add(Picture);
                Illustration.style.display = Picture != null ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }

        public TsIllustration Picture { get; private set; }

        public VisualElement Illustration { get; }
        public TsBadge Pill { get; }

        // Soon: the target is not there yet (the «soon» pill, the default); off for an empty answer (no results: title, line, one way on).
        [UxmlAttribute] public bool Soon { get => Pill.style.display != DisplayStyle.None; set => Pill.style.display = value ? DisplayStyle.Flex : DisplayStyle.None; }
        public TsText Title { get; }
        public TsText Line { get; }
        public VisualElement Actions { get; }
    }
}
