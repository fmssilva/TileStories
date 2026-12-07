using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The first pages' frame: the backdrop, the top strip, the middle and the foot.
    // The first pages' frame (the Lab's gdPagePaint and fbPageHtml): the entry's backdrop, a top strip (the pages' dots, the language
    // chip when the wall offers two or more languages), the middle (a figure, a title, lines: it scrolls when it must) and the foot
    // (the buttons, at the thumb). Kinds: figure (Hello: a clear band of the picture above the figure) and words (the consent, the
    // privacy sheet: the picture faint behind the words). A tablet in portrait keeps a reading column; a landscape screen puts the
    // foot beside the middle (Entry.uss on the root's format classes). The safe area pads the parts, never the backdrop. The page's
    // ground is there at once and takes every tap; its parts enter one after another, each with its own preset (PlayEntrance), at
    // once under Calm and Reduce Motion.
    public class EntryPageView : VisualElement
    {
        public const string Block = "entry-page";
        public const string WaitingClass = Block + "__part--waiting";
        public const string StaggerToken = "--ts-stagger";

        private readonly VisualElement _safe;
        private readonly List<(VisualElement Part, string Preset, Func<VisualElement, IEnumerable<VisualElement>> Pieces)> _parts =
            new List<(VisualElement, string, Func<VisualElement, IEnumerable<VisualElement>>)>();
        private Action<string> _pickLanguage;
        private IReadOnlyList<string> _codes = Array.Empty<string>();
        private (int At, int Count) _progress;

        public EntryBackdrop Backdrop { get; }
        public VisualElement Top { get; }
        public VisualElement DotsPill { get; }
        public TsDots Dots { get; }
        public VisualElement LangSlot { get; }
        public TsSegmented Lang { get; private set; }
        public VisualElement Body { get; }
        public ScrollView Mid { get; }
        public VisualElement Foot { get; }
        // The parts' entrance is still playing (the last part not yet started)
        public bool Entering { get; private set; }

        // kind: EntryBackdrop.Figure or EntryBackdrop.Words; picture: the wall's
        public EntryPageView(string kind, Texture2D picture)
        {
            AddToClassList(Block);
            AddToClassList(Block + "--" + kind);
            pickingMode = PickingMode.Position;
            Add(Backdrop = new EntryBackdrop(kind, picture));
            _safe = El(this, "__safe");
            Top = El(_safe, "__top");
            DotsPill = El(Top, "__dots");
            DotsPill.Add(Dots = new TsDots(0, 0));
            LangSlot = El(Top, "__lang");
            Body = El(_safe, "__body");
            Mid = new ScrollView(ScrollViewMode.Vertical)
            {
                verticalScrollerVisibility = ScrollerVisibility.Hidden, horizontalScrollerVisibility = ScrollerVisibility.Hidden,
            };
            Mid.AddToClassList(Block + "__mid");
            Body.Add(Mid);
            Foot = El(Body, "__foot");
            // - the middle's words sit centred while they fit and scroll when they do not: its content is at least the viewport's height
            //   (never on the camera's panel: it is as tall as its content, and the floor would only ever grow it)
            Mid.contentViewport.RegisterCallback<GeometryChangedEvent>(e =>
            {
                if (kind != EntryBackdrop.Panel) Mid.contentContainer.style.minHeight = e.newRect.height;
            });
            RegisterCallback<AttachToPanelEvent>(_ =>
            {
                AppWords.Changed += OnWords;
                ThemeController.FormatChanged += PadSafe;
                PadSafe();
                OnWords();
            });
            RegisterCallback<DetachFromPanelEvent>(_ =>
            {
                AppWords.Changed -= OnWords;
                ThemeController.FormatChanged -= PadSafe;
            });
        }

        protected static VisualElement El(VisualElement parent, string name)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.AddToClassList(Block + name);
            parent.Add(e);
            return e;
        }

        // A text of the page's own, with its class
        protected static TsText Text(VisualElement parent, string role, string name)
        {
            var t = new TsText("", role);
            t.AddToClassList(Block + name);
            parent.Add(t);
            return t;
        }

        // A button of the foot (or `parent`), its words and label filled with the page's words
        protected static TsButton Button(VisualElement parent, string kind, Action tap, string name)
        {
            var b = new TsButton("", kind, "m", tap) { Full = true };
            b.AddToClassList(Block + name);
            parent.Add(b);
            return b;
        }

        // Words and a screen reader's label on a button
        protected static void Say(TsButton button, string words)
        {
            button.Words = words;
            UIAccessibility.SetRoleAndLabel(button, "button", words);
        }

        // The pages' progress: page `at` (from 0) of `count`; one page or none shows no dots
        public void SetProgress(int at, int count)
        {
            _progress = (at, count);
            bool shown = count > 1;
            Dots.Set(shown ? count : 0, at);
            DotsPill.EnableInClassList(Block + "__dots--off", !shown);
            if (shown)
            {
                string said = string.Format(CultureInfo.InvariantCulture, AppWords.Get("gd_pg_dots"), at + 1, count);
                UIAccessibility.SetRoleAndLabel(DotsPill, "img", said);
                Dots.CountText = string.Format(CultureInfo.InvariantCulture, AppWords.Get("viewer_position"), at + 1, count);
            }
        }

        // The language chip: the wall's languages (shown with two or more), the visitor's marked; pick: a segment tapped
        public void SetLanguages(IReadOnlyList<string> codes, string now, Action<string> pick)
        {
            _codes = codes ?? Array.Empty<string>();
            _pickLanguage = pick;
            LangSlot.Clear();
            Lang = null;
            if (_codes.Count < 2) return;
            Lang = new TsSegmented(_codes.Select(c => c.ToUpperInvariant()).ToList(), Mathf.Max(0, IndexOf(now)));
            Lang.Picked += i => _pickLanguage?.Invoke(_codes[i]);
            LangSlot.Add(Lang);
            LabelLanguages();
        }

        private int IndexOf(string code)
        {
            for (int i = 0; i < _codes.Count; i++)
                if (_codes[i] == code) return i;
            return -1;
        }

        private void LabelLanguages()
        {
            if (Lang == null) return;
            UIAccessibility.SetRoleAndLabel(Lang, "group", AppWords.Get("gd_pg_lang"));
            for (int i = 0; i < Lang.Items.Count; i++) UIAccessibility.SetRoleAndLabel(Lang.Items[i], "button", _codes[i].ToUpperInvariant());
        }

        private void OnWords()
        {
            SetProgress(_progress.At, _progress.Count);
            LabelLanguages();
            if (Lang != null) Lang.Choose(Mathf.Max(0, IndexOf(AppWords.Language)));
            Fill();
        }

        // The page's words in the visitor's language (each page fills its own)
        protected virtual void Fill() { }

        // A part of the entrance, in reading order, with its preset (EnterExitPresetRule's key); pieces: its pieces as they are when it
        // plays, each entering with its own index (the side preset's alternate sides), all at the part's moment
        protected void EntrancePart(VisualElement part, string preset, Func<VisualElement, IEnumerable<VisualElement>> pieces = null) =>
            _parts.Add((part, preset, pieces));

        // The parts come in one after another (the stagger token apart), each with its own preset; at once under Calm and Reduce
        public void PlayEntrance()
        {
            if (ThemeController.Motion != MotionLevel.Follow || _parts.Count == 0) return;
            float.TryParse(UiMotion.TokenReader(this)(StaggerToken), NumberStyles.Float, CultureInfo.InvariantCulture, out float stagger);
            Entering = true;
            for (int i = 0; i < _parts.Count; i++)
            {
                var (part, preset, pieces) = _parts[i];
                bool last = i == _parts.Count - 1;
                part.AddToClassList(WaitingClass);
                schedule.Execute(() =>
                {
                    if (pieces != null)
                    {
                        // - the pieces take their from-state before the part shows, so nothing flashes at rest
                        int k = 0;
                        foreach (var piece in pieces(part).ToList()) UiMotion.Enter(piece, preset, k++);
                        part.RemoveFromClassList(WaitingClass);
                    }
                    else
                    {
                        part.RemoveFromClassList(WaitingClass);
                        UiMotion.Enter(part, preset);
                    }
                    if (last) Entering = false;
                }).StartingIn((long)(i * stagger * 1000f));
            }
        }

        // Keep the parts inside the safe area (the backdrop stays full-bleed)
        private void PadSafe()
        {
            var insets = ThemeController.Format != null ? ThemeController.Format.Insets : default;
            _safe.style.paddingLeft = insets.Left;
            _safe.style.paddingRight = insets.Right;
            _safe.style.paddingTop = insets.Top;
            _safe.style.paddingBottom = insets.Bottom;
        }
    }
}
