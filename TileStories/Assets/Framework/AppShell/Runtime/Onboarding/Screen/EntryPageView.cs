using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The first pages' frame: backdrop, top strip, middle and foot.
    // the middle (figure, title, lines; the kit's page scroller) and the foot (the buttons, at the thumb). Kinds: figure and words.
    // On the kit's page frame (TsScreen) with its picture backdrop and safe area; the parts enter one after another (PlayEntrance).
    public class EntryPageView : TsScreen
    {
        public new const string Block = "entry-page";
        public const string WaitingClass = Block + "__part--waiting";
        public const string StaggerToken = "--ts-stagger";

        private readonly VisualElement _safe;
        private readonly List<(VisualElement Part, string Preset, Func<VisualElement, IEnumerable<VisualElement>> Pieces)> _parts =
            new List<(VisualElement, string, Func<VisualElement, IEnumerable<VisualElement>>)>();
        private Action<string> _pickLanguage;
        private IReadOnlyList<string> _codes = Array.Empty<string>();
        private (int At, int Count) _progress;

        public VisualElement Top { get; }
        public TsTopBar Strip { get; }
        public VisualElement DotsPill { get; }
        public TsDots Dots { get; }
        public VisualElement LangSlot { get; }
        public TsSegmented Lang { get; private set; }
        public VisualElement Body { get; }
        public TsScroll Mid { get; }
        public VisualElement Foot { get; }
        public bool Entering { get; private set; }

        public EntryPageView(string kind, Texture2D picture) : base(kind == TsBackdrop.Panel ? OverForm : PaperForm)
        {
            AddToClassList(Block);
            AddToClassList(Block + "--" + kind);
            pickingMode = PickingMode.Position;
            Backdrop = new TsBackdrop(kind, picture);
            _safe = Safe;
            _safe.AddToClassList(Block + "__safe");
            Top = El(_safe, "__top");
            Strip = new TsTopBar(null, null, null) { name = "entry-page-strip" };
            Strip.AddToClassList(Block + "__strip");
            Strip.SetLook(false, false);
            Strip.SetEnd(false, false);
            Top.Add(Strip);
            DotsPill = El(null, "__dots");
            DotsPill.Add(Dots = new TsDots(0, 0));
            Strip.Lead(DotsPill);
            LangSlot = El(null, "__lang");
            Strip.AddTrail(LangSlot);
            // the panel kind's body is the kit's Panel as it is (the one glass); a page's body is a plain column
            Body = kind == TsBackdrop.Panel ? new TsPanel { pickingMode = PickingMode.Ignore } : new VisualElement { pickingMode = PickingMode.Ignore };
            Body.AddToClassList(Block + "__body");
            _safe.Add(Body);
            Mid = new TsScroll { FillPage = kind != TsBackdrop.Panel, Centre = true };
            Mid.AddToClassList(Block + "__mid");
            Body.Add(Mid);
            Foot = El(Body, "__foot");
            RegisterCallback<AttachToPanelEvent>(_ =>
            {
                AppWords.Changed += OnWords;
                OnWords();
            });
            RegisterCallback<DetachFromPanelEvent>(_ =>
            {
                AppWords.Changed -= OnWords;
            });
        }

        protected static VisualElement El(VisualElement parent, string name)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.AddToClassList(Block + name);
            parent?.Add(e);
            return e;
        }

        protected static TsText Text(VisualElement parent, string role, string name)
        {
            var t = new TsText("", role);
            t.AddToClassList(Block + name);
            parent.Add(t);
            return t;
        }

        // A foot button by its act (TsButton.Acts: the kit maps it to its look); Full = the foot's wrapping words, never a cut label.
        protected static TsButton Button(VisualElement parent, string act, Action tap, string name)
        {
            var b = new TsButton("", clicked: tap) { Act = act, Full = true };
            b.AddToClassList(Block + name);
            parent.Add(b);
            return b;
        }

        // The decided faces only (EN-22, AT-109: the consent's Yes positive and No the bold outline, the camera's Later / Open Settings the
        // bold outline; ConsentViewTests): the foot button above wearing one of these two kit kinds; any other kind keeps the act's look.
        public const string PositiveFace = "positive", BoldOutlineFace = "outline-bold";
        protected static TsButton DecidedButton(VisualElement parent, string face, Action tap, string name)
        {
            var b = Button(parent, TsButton.MainAct, tap, name);
            if (face == PositiveFace || face == BoldOutlineFace) b.Kind = face;
            return b;
        }

        protected static void Say(TsButton button, string words)
        {
            button.Words = words;
            UIAccessibility.SetRoleAndLabel(button, "button", words);
        }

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

        protected virtual void Fill() { }

        protected void EntrancePart(VisualElement part, string preset, Func<VisualElement, IEnumerable<VisualElement>> pieces = null) =>
            _parts.Add((part, preset, pieces));

        public void PlayEntrance()
        {
            if (!(MotionRule.LevelOf(UiMotion.LevelAt(this)) == MotionLevel.Follow) || _parts.Count == 0) return;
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
    }
}
