using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // A page's head: close, title over the path, other place, back or down.
    // The ONE head of the card and of its pages (AP1/AP1b/AP1c prints ap1_card_root/link, ap1b_head_R_*, ap1b_page_R, ap1c_half_A_*): one
    // 48 pt row of ✕ (light glass disc, always; back to where the path started, NB-71) · the page's name as its title (the app's display
    // face, one line, «…») over the app's path (PathLineView: from the 3rd page on, NB-95; the whole line opens «Your path history», NB-70)
    // · the other place's raised disc (MD-284, the On the wall icon, MD-578; only where the host gives it) · ‹ one page back (a long press opens the list too, NB-69) or
    // ⌄ (the card at its root). The card at Half (AP1c A) shows no title; over a picture the path is a glass capsule (NB-97), and with its title the whole row floats as one capsule (AT-111). The buttons draw no
    // word: their tooltips are their accessible names. Host-agnostic (R15.2): the callbacks are the host's; a null one leaves its button
    // out (the card's ✕ is the sheet's own, shown at every stop). The discs' size is the client's (SetDiscs: the card S, Media's item
    // page M, MD-577). Styled by Page.uss (the row) and Path.uss (the line).
    public sealed class PageTopBar : VisualElement
    {
        public const string RootClass = "ts-page-bar";
        private const string DisplayClass = "ts-el--display";
        public const string TitleOption = "title";
        public static readonly string[] TitleWeights = { "bold", "medium" };
        public static string AppTitleWeight { get; private set; } = "bold";
        public static void UseTitleWeight(string weight) => AppTitleWeight = Array.IndexOf(TitleWeights, weight) >= 0 ? weight : TitleWeights[0];
        public static void ResetStaticState() => AppTitleWeight = TitleWeights[0];

        public TsIconButton Close { get; }
        public TsIconButton Where { get; }
        public TsIconButton Back { get; }
        public TsIconButton Down { get; }
        public TsChevron BackChevron { get; }
        public TsChevron DownChevron { get; }
        public VisualElement Head { get; }
        public Label Title { get; }
        public PathLineView Path { get; }

        // The title as read ("" while hidden), and the path under it ("Home › Ribeira Palace › … › The royal procession"; "" with no path)
        public string TitleText => Title.resolvedStyle.display == DisplayStyle.None ? "" : Title.text;
        public string PathText => Path.Text;

        // `onClose` ✕, `onBack` ‹, `onList` the path's list (a tap on the line, a long press on ‹); `onWhere` the other place's disc, `onDown` ⌄
        public PageTopBar(Action onClose, Action onBack, Action onList, Action onWhere = null, Action onDown = null)
        {
            name = "ts-page-bar";
            AddToClassList(RootClass);
            TsParts.Option(this, RootClass, TitleOption, TitleWeights, AppTitleWeight);
            Add(TsParts.Frame());
            Close = Round("ts-page-close", "close", onClose);
            Func<bool> wasHeld = () => false;
            BackChevron = Chevron("ts-page-back", TsChevron.Left, () => { if (!wasHeld()) onBack?.Invoke(); });
            Back = BackChevron.Button;
            wasHeld = LongPress.On(Back, () => onList?.Invoke());
            Where = new TsIconButton("onWall", "glass", "s", () => onWhere?.Invoke()) { name = "ts-page-where" };
            Where.AddToClassList(RootClass + "__where");
            Where.AddToClassList(TsPanelBar.SlotClass);
            DownChevron = Chevron("ts-page-down", TsChevron.Down, onDown);
            Down = DownChevron.Button;

            Head = new VisualElement { name = "ts-page-head" };
            Head.AddToClassList(RootClass + "__head");
            Title = new Label { name = "ts-page-title", pickingMode = PickingMode.Ignore };
            Title.AddToClassList(RootClass + "__title");
            Title.AddToClassList(DisplayClass);
            Path = new PathLineView();
            Path.AddToClassList(RootClass + "__path");
            Path.Tapped += () => onList?.Invoke();
            Head.Add(Title);
            Head.Add(Path);
            // - the capsule's room is the column's: fit it again when the column changes width
            Head.RegisterCallback<GeometryChangedEvent>(e => { if (Math.Abs(e.oldRect.width - e.newRect.width) > 0.5f) Path.Refresh(); });
            Add(Close);
            Add(Head);
            Add(Where);
            Add(BackChevron);
            Add(DownChevron);
            Close.style.display = onClose == null ? DisplayStyle.None : DisplayStyle.Flex;
            Where.style.display = onWhere == null ? DisplayStyle.None : DisplayStyle.Flex;
            Down.style.display = DownChevron.style.display = DisplayStyle.None;
        }

        public bool WhereLit { get => Where.Cta; set => Where.Cta = value; }

        public const string OverMediaClass = RootClass + "--over-media", CapsuleClass = RootClass + "--capsule", HeadPathOnlyClass = RootClass + "__head--path-only";
        private bool _overMedia, _titleShown = true, _pathCapsule;

        public bool OverMedia
        {
            get => _overMedia;
            set
            {
                _overMedia = value;
                EnableInClassList(OverMediaClass, value);
                ShowCapsule();
            }
        }

        // The page's name (the title)
        public void SetTitle(string words) => Title.text = words ?? "";

        public bool TitleIn { get => !Title.ClassListContains(TitleOutClass); set { Title.EnableInClassList(TitleOutClass, !value); ShowCapsule(); } }

        private void ShowCapsule()
        {
            bool words = _titleShown && TitleIn, row = _overMedia && words;
            EnableInClassList(CapsuleClass, row);
            foreach (var b in new[] { Close, Back, Down, Where }) b.OverMedia = _overMedia && !row;
            Head.EnableInClassList(HeadPathOnlyClass, _overMedia && !words && !_pathCapsule);
            bool capsule = _pathCapsule || (_overMedia && !words);
            if (Path.Capsule == capsule) return;
            Path.Capsule = capsule;
            Path.Refresh();
        }
        public const string TitleOutClass = RootClass + "__title--out";

        // The title shown or left out (the card at Half: its hero says it); the path a glass capsule over a picture, else plain text
        public void SetLook(bool title, bool capsule)
        {
            Title.style.display = title ? DisplayStyle.Flex : DisplayStyle.None;
            _titleShown = title;
            _pathCapsule = capsule;
            ShowCapsule();
        }

        // ‹ or ⌄ in the row's last place (the card at its root keeps ⌄, NB-69); never both
        public void SetEnd(bool back, bool down)
        {
            Back.style.display = BackChevron.style.display = back ? DisplayStyle.Flex : DisplayStyle.None;
            Down.style.display = DownChevron.style.display = down && !back ? DisplayStyle.Flex : DisplayStyle.None;
        }

        // The discs' size: s (the card) or m (Media's item page, md-09's 44 pt)
        public void SetDiscs(string size)
        {
            foreach (var b in new[] { Close, Back, Down, Where }) b.Size = size;
        }

        // The buttons' accessible names (and tooltips)
        public void SetNames(string close, string back)
        {
            Close.tooltip = close ?? "";
            Back.tooltip = back ?? "";
        }

        private static TsChevron Chevron(string id, string direction, Action clicked)
        {
            var chevron = new TsChevron(direction, TsChevron.Primary, () => clicked?.Invoke()) { name = id + "-chevron" };
            chevron.AddToClassList(RootClass + "__button");
            chevron.Button.name = id;
            chevron.Button.AddToClassList(TsPanelBar.SlotClass);
            return chevron;
        }

        private TsIconButton Round(string id, string icon, Action clicked)
        {
            var button = new TsIconButton(icon, "glass", "s", () => clicked?.Invoke()) { name = id };
            button.AddToClassList(RootClass + "__button");
            button.AddToClassList(TsPanelBar.SlotClass);
            return button;
        }
    }
}
