using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Top bar: the one head of every page, sheet and panel.
    // The App tab's Top bar (AT-65/68/136/140, U-CL D-3): one 48 pt row -- the lead slot (✕, a light glass disc, always; back to where
    // the path started, NB-71; or any element a client hands it: Lead) · the page's name as its title (the app's display face, one line,
    // «…») over the app's path (PathLineView: from the 3rd page on, NB-95; the whole line opens «Your path history», NB-70) or over a
    // subtitle (Subtitle: «Photo · 1662», NB-81) · the trail: up to 3 client buttons (AddTrail), the other place's raised disc (MD-284,
    // the On the wall icon, MD-578; only where the host gives it) and ‹ one page back (a long press opens the list too, NB-69) or ⌄ (the
    // card at its root). Forms: Row (the title in the row), Compact (the title centred in the row, the body face) and Large (the title in
    // the display role under the row). The card at Half (AP1c A) shows no title; over a picture the path is a glass capsule (NB-97), and
    // with its title the whole row floats as one capsule (AT-111); over a picture Compact and Large show no title. Its surface is the
    // Panel bar's (TsPanelBar: gradient, opaque, glass, page, over a picture) holding it as its row; any other head row (a search field)
    // stands on the Panel bar the same way. The buttons draw no word: their tooltips are their accessible names. Host-agnostic (R15.2):
    // the callbacks are the host's; a null one leaves its button out (the card's ✕ is the sheet's own, shown at every stop). The discs'
    // size is the client's (SetDiscs: the card S, Media's item page M, MD-577). Styled by Page.uss (the row) and Path.uss (the line).
    public sealed class TsTopBar : VisualElement
    {
        public const string RootClass = "ts-topbar";
        private const string DisplayClass = "ts-el--display";
        public const string TitleOption = "title";
        public static readonly string[] TitleWeights = { "bold", "medium" };
        public static string AppTitleWeight { get; private set; } = "bold";
        public static void UseTitleWeight(string weight) => AppTitleWeight = Array.IndexOf(TitleWeights, weight) >= 0 ? weight : TitleWeights[0];
        public static void ResetStaticState() => AppTitleWeight = TitleWeights[0];

        public const string Row = "row", Compact = "compact", Large = "large";
        public static readonly string[] Forms = { Row, Compact, Large };

        public TsIconButton Close { get; }
        public TsIconButton Where { get; }
        public TsIconButton Back { get; }
        public TsIconButton Down { get; }
        public TsChevron BackChevron { get; }
        public TsChevron DownChevron { get; }
        public VisualElement Head { get; }
        public Label Title { get; }
        public PathLineView Path { get; }
        // The row the buttons and the head stand in (the Large form's title goes under it)
        public VisualElement Bar { get; }
        // The lead element a client handed (null = ✕)
        public VisualElement LeadPart { get; private set; }
        public IReadOnlyList<VisualElement> TrailParts => _trail;

        private readonly TsText _subtitle = new("", "caption") { name = "ts-topbar-subtitle", pickingMode = PickingMode.Ignore };
        private readonly TsText _large = new("", "display") { name = "ts-topbar-large", pickingMode = PickingMode.Ignore };
        private readonly List<VisualElement> _trail = new();
        private string _form = Row;

        // The title as read ("" while hidden), and the path under it ("Home › Ribeira Palace › … › The royal procession"; "" with no path)
        public string TitleText => Title.resolvedStyle.display == DisplayStyle.None ? "" : Title.text;
        public string PathText => Path.Text;

        // `onClose` ✕, `onBack` ‹, `onList` the path's list (a tap on the line, a long press on ‹); `onWhere` the other place's disc, `onDown` ⌄
        public TsTopBar(Action onClose, Action onBack, Action onList, Action onWhere = null, Action onDown = null)
        {
            name = "ts-topbar";
            AddToClassList(RootClass);
            TsParts.Option(this, RootClass, TitleOption, TitleWeights, AppTitleWeight);
            Add(TsParts.Frame());
            Bar = new VisualElement { name = "ts-topbar-row" };
            Bar.AddToClassList(RootClass + "__row");
            Add(Bar);
            Close = Slot("close", "s", () => onClose?.Invoke());
            Close.name = "ts-topbar-close";
            Func<bool> wasHeld = () => false;
            BackChevron = Chevron("ts-topbar-back", TsChevron.Left, () => { if (!wasHeld()) onBack?.Invoke(); });
            Back = BackChevron.Button;
            wasHeld = LongPress.On(Back, () => onList?.Invoke());
            Where = new TsIconButton("onWall", "glass", "s", () => onWhere?.Invoke()) { name = "ts-topbar-where" };
            Where.AddToClassList(RootClass + "__where");
            Where.AddToClassList(TsPanelBar.SlotClass);
            DownChevron = Chevron("ts-topbar-down", TsChevron.Down, onDown);
            Down = DownChevron.Button;

            Head = new VisualElement { name = "ts-topbar-head" };
            Head.AddToClassList(RootClass + "__head");
            Title = new Label { name = "ts-topbar-title", pickingMode = PickingMode.Ignore };
            Title.AddToClassList(RootClass + "__title");
            Title.AddToClassList(DisplayClass);
            Path = new PathLineView();
            Path.AddToClassList(RootClass + "__path");
            Path.Tapped += () => onList?.Invoke();
            _subtitle.AddToClassList(RootClass + "__subtitle");
            Head.Add(Title);
            Head.Add(Path);
            // - the capsule's room is the column's: fit it again when the column changes width
            Head.RegisterCallback<GeometryChangedEvent>(e => { if (Math.Abs(e.oldRect.width - e.newRect.width) > 0.5f) Path.Refresh(); });
            Bar.Add(Close);
            Bar.Add(Head);
            Bar.Add(Where);
            Bar.Add(BackChevron);
            Bar.Add(DownChevron);
            _large.AddToClassList(RootClass + "__large");
            Add(_large);
            _hasClose = onClose != null;
            Close.style.display = _hasClose ? DisplayStyle.Flex : DisplayStyle.None;
            Where.style.display = onWhere == null ? DisplayStyle.None : DisplayStyle.Flex;
            Down.style.display = DownChevron.style.display = DisplayStyle.None;
            ShowForm();
        }

        public bool WhereLit { get => Where.Cta; set => Where.Cta = value; }

        public const string OverMediaClass = RootClass + "--over-media", CapsuleClass = RootClass + "--capsule", HeadPathOnlyClass = RootClass + "__head--path-only";
        public const string TitleOutClass = RootClass + "__title--out";
        private bool _overMedia, _titleShown = true, _pathCapsule, _hasClose;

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

        // Row: the title in the row; Compact: centred in it; Large: under it in the display role
        public string Form
        {
            get => _form;
            set
            {
                _form = Array.IndexOf(Forms, value) >= 0 ? value : Row;
                ShowForm();
            }
        }

        // The page's name (the title)
        public void SetTitle(string words)
        {
            Title.text = words ?? "";
            _large.Words = Title.text;
        }

        // A second line under the title in place of the path (an item's kind and date); "" brings the path back
        public string Subtitle
        {
            get => _subtitle.Words;
            set
            {
                _subtitle.Words = value ?? "";
                bool on = _subtitle.Words != "";
                if (on && _subtitle.parent != Head) { Path.RemoveFromHierarchy(); Head.Add(_subtitle); }
                if (!on && Path.parent != Head) { _subtitle.RemoveFromHierarchy(); Head.Add(Path); }
            }
        }

        public bool TitleIn { get => !Title.ClassListContains(TitleOutClass); set { Title.EnableInClassList(TitleOutClass, !value); ShowCapsule(); } }

        // The lead slot holds `part` in place of ✕ (a dots pill, an avatar); null gives ✕ back
        public void Lead(VisualElement part)
        {
            LeadPart?.RemoveFromHierarchy();
            LeadPart = part;
            Close.style.display = part == null && _hasClose ? DisplayStyle.Flex : DisplayStyle.None;
            if (part == null) return;
            part.AddToClassList(RootClass + "__lead");
            Bar.Insert(Bar.IndexOf(Close) + 1, part);
            ShowCapsule();
        }

        // One more trail part before the disc and ‹ / ⌄ (AT-140: at most 3); false when the trail is full
        public bool AddTrail(VisualElement part)
        {
            if (part == null || _trail.Count >= 3) return false;
            part.AddToClassList(RootClass + "__trail");
            Bar.Insert(Bar.IndexOf(Where), part);
            _trail.Add(part);
            ShowCapsule();
            return true;
        }

        // A head button: the App tab's glass disc in a slot (its over-a-picture face is the bar's)
        public static TsIconButton Slot(string icon, string size = "s", Action clicked = null)
        {
            var button = new TsIconButton(icon, "glass", size, () => clicked?.Invoke());
            button.AddToClassList(RootClass + "__button");
            button.AddToClassList(TsPanelBar.SlotClass);
            return button;
        }

        private void ShowForm()
        {
            TsParts.Modifier(this, RootClass, Forms, _form);
            Title.EnableInClassList(DisplayClass, _form != Compact);
            ShowCapsule();
        }

        private void ShowCapsule()
        {
            bool form = _form == Row;
            bool words = _titleShown && TitleIn && (form || !_overMedia), row = _overMedia && words && form;
            EnableInClassList(CapsuleClass, row);
            Title.style.display = _titleShown && (form || (_form == Compact && !_overMedia)) ? DisplayStyle.Flex : DisplayStyle.None;
            _large.style.display = _form == Large && !_overMedia ? DisplayStyle.Flex : DisplayStyle.None;
            foreach (var b in Buttons()) b.OverMedia = _overMedia && !row;
            Head.EnableInClassList(HeadPathOnlyClass, _overMedia && !words && !_pathCapsule);
            bool capsule = _pathCapsule || (_overMedia && !words);
            if (Path.Capsule == capsule) return;
            Path.Capsule = capsule;
            Path.Refresh();
        }

        private IEnumerable<TsIconButton> Buttons()
        {
            yield return Close;
            yield return Back;
            yield return Down;
            yield return Where;
            if (LeadPart is TsIconButton lead) yield return lead;
            foreach (var t in _trail) if (t is TsIconButton b) yield return b;
        }

        // The title shown or left out (the card at Half: its hero says it); the path a glass capsule over a picture, else plain text
        public void SetLook(bool title, bool capsule)
        {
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
            foreach (var b in Buttons()) b.Size = size;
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
    }
}
