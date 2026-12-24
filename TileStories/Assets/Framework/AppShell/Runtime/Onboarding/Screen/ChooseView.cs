// Choose: the first run's questions on one page.
// One quick icon per action (its icon, its words now, its screen reader's words); options carry their icons by place in the list.
// Style and audience pictures: a function or a content symbol (TsIcons.Symbols).
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;
using TileStories.Guide;

namespace TileStories.AppShell
{
    public struct QuickIcon
    {
        public string Action, Icon, Label, Word;

        public QuickIcon(string action, string icon, string label, string word)
        {
            Action = action;
            Icon = icon;
            Label = label;
            Word = word;
        }
    }

    public sealed class ChooseOptions
    {
        public IReadOnlyList<string> Styles = Array.Empty<string>();
        public IReadOnlyList<string> Audiences = Array.Empty<string>();
        public IReadOnlyList<string> Lengths = Array.Empty<string>();
        public IReadOnlyList<string> Languages = Array.Empty<string>();
        public IReadOnlyList<string> LanguageNames = Array.Empty<string>();
        public string Place = "";
    }

    public sealed class ChooseView : EntryPageView
    {
        public const string AloneClass = "chs--alone";
        public static readonly IReadOnlyList<string> Tilts = new[] { "ts-tilt-a", "ts-tilt-b", "ts-tilt-c", "ts-tilt-d" };
        public static readonly IReadOnlyList<string> StyleIcons = new[] { TsIcons.Sparkles, "sparkle" }, AudienceIcons = new[] { "expert", TsIcons.Community };

        private readonly IReadOnlyList<string> _questions;
        private readonly ChooseOptions _options;
        private readonly Func<IReadOnlyList<QuickIcon>> _quickItems;
        private readonly Action<string> _quick;
        private readonly Action<string, string> _pick;
        private readonly Action _goAction;
        private readonly VisualElement _head, _chips;
        private readonly TsText _eyebrow, _title, _later, _lede;
        private readonly string _page;
        private readonly Dictionary<string, TsSegmented> _segs = new Dictionary<string, TsSegmented>();
        private readonly TsButton _go, _skip;
        private readonly Dictionary<string, TsChoice> _choices = new Dictionary<string, TsChoice>();
        private readonly Dictionary<string, (TsText Head, TsText Note)> _sections = new Dictionary<string, (TsText, TsText)>();

        public bool Alone { get; }
        public IReadOnlyList<string> Questions => _questions;
        public VisualElement QuickRow => _chips;
        public TsText Title => _title;
        public TsButton GoButton => _go;
        public TsButton SkipButton => _skip;
        public TsChoice Choice(string question) => _choices.TryGetValue(question, out var c) ? c : null;
        public TsSegmented Segmented(string question) => _segs.TryGetValue(question, out var c) ? c : null;
        public string Page => _page;
        public EntryPreview Preview { get; }
        public TsChip QuickChip(string action) => _chips.Q<TsChip>(className: "chs__quick--" + action);

        public ChooseView(Texture2D picture, IReadOnlyList<string> questions, ChooseOptions options, Func<IReadOnlyList<QuickIcon>> quickItems,
            Action<string> quick, Action<string, string> pick, Action go, Action skip, string page = "")
            : base(TsBackdrop.Words, picture)
        {
            AddToClassList("chs");
            _page = page ?? "";
            if (_page != "") AddToClassList("chs--" + _page);
            _questions = questions ?? Array.Empty<string>();
            _options = options ?? new ChooseOptions();
            _quickItems = quickItems;
            _quick = quick;
            _pick = pick;
            _goAction = go;
            Alone = _page == "" && _questions.Count == 1 && _questions[0] == OnboardingQuestions.Audience;
            EnableInClassList(AloneClass, Alone);
            UIAccessibility.SetRoleAndLabel(this, "dialog", "");
            var words = El(Mid.contentContainer, "__chs");
            _head = El(words, "__chs-head");
            _chips = El(_head, "__quick");
            var row = El(_head, "__chs-row");
            var said = El(row, "__chs-words");
            _eyebrow = Text(said, "eyebrow", "__eyebrow");
            _title = Text(said, "display", "__t");
            _lede = Text(said, "caption", "__lede");
            _lede.EnableInClassList(Block + "__off", _page != OnboardingQuestions.LookPage);
            if (_page == OnboardingQuestions.LookPage) row.Add(Preview = new EntryPreview(picture, _options.Place));
            foreach (string q in _questions) Section(words, q);
            _later = Text(words, "caption", "__later");
            _go = Button(Foot, "main", go, "__go");
            _skip = Button(Foot, "text", skip, "__skip");
            if (Alone)
            {
                _go.EnableInClassList(Block + "__off", true);
                _skip.RemoveFromHierarchy();
                words.Insert(words.IndexOf(_later), _skip);
                _chips.EnableInClassList(Block + "__off", true);
                _eyebrow.EnableInClassList(Block + "__off", true);
            }
            EntrancePart(Top, "fade");
            EntrancePart(_head, "fade");
            if (Preview != null) EntrancePart(Preview, "pop");
            foreach (var s in _sections.Values) EntrancePart(s.Head.parent, "rise");
            EntrancePart(_later, "fade");
            EntrancePart(Foot, "rise");
            RegisterCallback<AttachToPanelEvent>(_ => { if (AppProfile.Service != null) AppProfile.Service.Changed += Fill; });
            RegisterCallback<DetachFromPanelEvent>(_ => { if (AppProfile.Service != null) AppProfile.Service.Changed -= Fill; });
            Fill();
        }

        private void Section(VisualElement parent, string q)
        {
            var sec = El(parent, "__q");
            sec.AddToClassList(Block + "__q--" + q);
            var head = Text(sec, Alone ? "display" : "eyebrow", "__q-head");
            TsChoice choice = null;
            if (q == OnboardingQuestions.Style) choice = Options(sec, "grid", q, _options.Styles, s => "onb_style_" + s, StyleIcons);
            else if (q == OnboardingQuestions.Audience) choice = Options(sec, "list", q, _options.Audiences, a => "aud_" + a + "_line", AudienceIcons);
            else if (q == OnboardingQuestions.Length) choice = Options(sec, "grid", q, _options.Lengths, _ => "", null);
            else if (q == OnboardingQuestions.Mode) Segments(sec, q, 2);
            else if (q == OnboardingQuestions.Text) Segments(sec, q, Texts.Count);
            else if (q == OnboardingQuestions.Lang) Segments(sec, q, _options.Languages.Count);
            TsText langNote = q == OnboardingQuestions.Lang ? Text(sec, "caption", "__q-note") : null;
            TsText note = q == OnboardingQuestions.Audience && !Alone ? Text(sec, "caption", "__q-note") : langNote;
            if (choice != null) _choices[q] = choice;
            _sections[q] = (head, note);
        }

        public static readonly IReadOnlyList<string> Texts = new[] { "s", TextStepRule.Medium, "l", "xl" };
        public static readonly IReadOnlyList<string> Modes = new[] { "light", "dark" };

        private void Segments(VisualElement sec, string q, int count)
        {
            var words = new List<string>();
            for (int i = 0; i < count; i++) words.Add("");
            var seg = new TsSegmented(words, 0, "auto");
            seg.AddToClassList(Block + "__seg");
            seg.Picked += i =>
            {
                var ids = q == OnboardingQuestions.Mode ? Modes : q == OnboardingQuestions.Text ? Texts : _options.Languages;
                if (i >= 0 && i < ids.Count) _pick?.Invoke(q, ids[i]);
            };
            sec.Add(seg);
            _segs[q] = seg;
        }

        public static string LengthWord(string id) => "length_" + ProfileValues.ToLab(id);

        private TsChoice Options(VisualElement sec, string layout, string q, IReadOnlyList<string> ids, Func<string, string> line, IReadOnlyList<string> icons)
        {
            var choice = new TsChoice(layout);
            choice.AddToClassList(Block + "__choice");
            for (int i = 0; i < ids.Count; i++)
            {
                var opt = choice.AddOption("", line(ids[i]) != "" ? " " : "", icons != null && i < icons.Count ? icons[i] : "");
                opt.AddToClassList(Tilts[i % Tilts.Count]);
            }
            choice.Picked += i =>
            {
                if (i < 0 || i >= ids.Count) return;
                _pick?.Invoke(q, ids[i]);
                if (Alone) _goAction?.Invoke();
            };
            sec.Add(choice);
            return choice;
        }

        protected override void Fill()
        {
            if (_title == null) return;
            bool look = _page == OnboardingQuestions.LookPage;
            _eyebrow.Words = AppWords.Get("onb_eyebrow");
            _eyebrow.EnableInClassList(Block + "__off", Alone || _page == OnboardingQuestions.VisitPage);
            _title.Words = AppWords.Get(look ? "onb_look_t" : "onb_title");
            _lede.Words = AppWords.Get("onb_look_l");
            _later.Words = AppWords.Get(Alone ? "aud_note" : "onb_later");
            _later.EnableInClassList(Block + "__off", look);
            Preview?.Fill(AppWords.Get("onb_sample_l"));
            Say(_go, AppWords.Get("gd_pg_go"));
            Say(_skip, AppWords.Get(Alone ? "aud_skip" : "gd_pg_skip"));
            var now = AppProfile.Service != null ? AppProfile.Service.Resolved.Options : new ProfileOptions();
            foreach (var kv in _sections)
            {
                string q = kv.Key;
                kv.Value.Head.Words = AppWords.Get(HeadWord(q));
                if (kv.Value.Note != null)
                    kv.Value.Note.Words = q == OnboardingQuestions.Lang ? AppWords.Get("onb_lang_l").Replace(TourPlanRule.NameSlot, AppWords.Get("mascot_called")) : AppWords.Get("onb_aud_note");
            }
            Label(OnboardingQuestions.Style, _options.Styles, s => "style_" + s, s => "onb_style_" + s, now.Theme);
            Label(OnboardingQuestions.Audience, _options.Audiences, a => "aud_" + a, a => "aud_" + a + "_line", now.Audience);
            Label(OnboardingQuestions.Length, _options.Lengths, LengthWord, _ => "", now.Length);
            var modeWords = new List<string>();
            foreach (string m in Modes) modeWords.Add(AppWords.Get("mode_" + m));
            var textWords = new List<string>();
            foreach (string t in Texts) textWords.Add(AppWords.Get("text_" + t));
            string text = AppProfile.Service != null ? AppProfile.Service.Profile.text : TextStepRule.Medium;
            SegLabel(OnboardingQuestions.Mode, modeWords, (now.Mode != "" ? now.Mode : ThemeController.Mode) == "dark" ? 1 : 0);
            SegLabel(OnboardingQuestions.Text, textWords, Mathf.Max(0, IndexIn(Texts, text == VisitorProfile.Phone ? TextStepRule.Medium : text)));
            SegLabel(OnboardingQuestions.Lang, _options.LanguageNames, Mathf.Max(0, IndexIn(_options.Languages, AppWords.Language)));
            UIAccessibility.SetRoleAndLabel(this, "dialog", Alone ? AppWords.Get("aud_title") : _title.Words);
            Quick();
        }

        public static string HeadWord(string q) =>
            q == OnboardingQuestions.Style ? "onb_style" : q == OnboardingQuestions.Audience ? "aud_title" : q == OnboardingQuestions.Length ? "onb_length"
            : q == OnboardingQuestions.Mode ? "onb_mode" : q == OnboardingQuestions.Text ? "onb_text" : q == OnboardingQuestions.Lang ? "onb_lang" : "onb_interests";

        private static int IndexIn(IReadOnlyList<string> ids, string id)
        {
            for (int i = 0; i < ids.Count; i++) if (ids[i] == id) return i;
            return -1;
        }

        private void SegLabel(string q, IReadOnlyList<string> words, int at)
        {
            var seg = Segmented(q);
            if (seg == null) return;
            UIAccessibility.SetRoleAndLabel(seg, "group", AppWords.Get(HeadWord(q)));
            for (int i = 0; i < seg.Items.Count && i < words.Count; i++)
            {
                var label = seg.Items[i].Q<Label>(className: TsSegmented.Block + "__words");
                if (label != null) label.text = words[i];
                UIAccessibility.SetRoleAndLabel(seg.Items[i], "radio", words[i]);
            }
            if (seg.Chosen != at) seg.Choose(at);
        }

        private void Label(string q, IReadOnlyList<string> ids, Func<string, string> word, Func<string, string> line, string now)
        {
            var choice = Choice(q);
            if (choice == null) return;
            var opts = choice.Query<Button>(className: TsChoice.Block + "__opt").ToList();
            for (int i = 0; i < opts.Count && i < ids.Count; i++)
            {
                string w = AppWords.Get(word(ids[i]));
                var words = opts[i].Q<Label>(className: TsChoice.Block + "__words");
                if (words != null) words.text = w;
                var sub = opts[i].Q<Label>(className: TsChoice.Block + "__sub");
                if (sub != null) sub.text = AppWords.Get(line(ids[i]));
                UIAccessibility.SetRoleAndLabel(opts[i], "radio", w);
            }
            int at = -1;
            for (int i = 0; i < ids.Count; i++) if (ids[i] == now) at = i;
            if (choice.Selected != at) choice.Select(at);
        }

        private void Quick()
        {
            _chips.Clear();
            var items = Alone || _page != "" || _quickItems == null ? (IReadOnlyList<QuickIcon>)Array.Empty<QuickIcon>() : _quickItems();
            _chips.EnableInClassList(Block + "__off", items.Count == 0);
            UIAccessibility.SetRoleAndLabel(_chips, "group", AppWords.Get("onb_quick"));
            foreach (var it in items)
            {
                string action = it.Action;
                var chip = new TsChip(it.Label, "suggestion", false, () => _quick?.Invoke(action)) { Icon = it.Icon };
                chip.AddToClassList("chs__quick--" + action);
                UIAccessibility.SetRoleAndLabel(chip, "button", it.Word);
                _chips.Add(chip);
            }
        }
    }
}
