using UnityEngine.UIElements;

namespace TileStories.Services
{
    // States > Empty: a target not there yet; its pill, title, line and ways on.
    // The App tab's States > Empty, form Coming soon (1.2.4, MD-489): the theme's illustration in its slot, the light gold pill (TsBadge
    // soon), the title in the display face, one line, then the ways on (a main button, Back). Serves the Media and any target not yet
    // published.
    [UxmlElement]
    public partial class TsEmptyState : VisualElement
    {
        public const string Block = "ts-empty";

        public TsEmptyState() : this("", "") { }

        public TsEmptyState(string title, string line)
        {
            AddToClassList(Block);
            Illustration = new VisualElement { name = "illustration", pickingMode = PickingMode.Ignore };
            Illustration.AddToClassList(Block + "__illustration");
            Add(Illustration);
            Pill = new TsBadge(AppWords.Get("soon_pill").ToUpperInvariant(), "soon") { name = "pill" };
            Pill.AddToClassList(Block + "__pill");
            Add(Pill);
            // - the words start-aligned whatever their host's text alignment (md-17: pill, title and line on one left edge; U-CL A5 defect 10)
            Title = new TsText(title, "title") { name = "title", Align = "start" };
            Title.AddToClassList(Block + "__title");
            Add(Title);
            Line = new TsText(line, "body") { name = "line", Align = "start" };
            Line.AddToClassList(Block + "__line");
            Add(Line);
            Actions = new VisualElement { name = "actions" };
            Actions.AddToClassList(Block + "__actions");
            Add(Actions);
        }

        public VisualElement Illustration { get; }
        public TsBadge Pill { get; }
        public TsText Title { get; }
        public TsText Line { get; }
        public VisualElement Actions { get; }
    }
}
