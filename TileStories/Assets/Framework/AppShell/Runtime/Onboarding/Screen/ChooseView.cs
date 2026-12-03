using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.AppShell
{
    // One quick icon on Choose: its action, its icon, its words now (the state), its screen reader's words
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

    // What Choose offers each question: the options' ids in order (the theme's styles, the audiences, the depths)
    public sealed class ChooseOptions
    {
        public IReadOnlyList<string> Styles = Array.Empty<string>();
        public IReadOnlyList<string> Audiences = Array.Empty<string>();
        public IReadOnlyList<string> Lengths = Array.Empty<string>();
    }

    // Choose: the quick icons, the welcome, the questions in the author's order, the note, Let's go and Skip pinned.
    // Choose (the Lab's screen/choose.js chooseHtml, guidance/present.js's Choose branch; rounds L2c, L2f, L3d): a words page of the
    // entry's frame with its top strip (the pages' dots). The head: the quick icons (one tap each: Light or dark, the language, the
    // text size; their words the state now), the eyebrow (onb_eyebrow) and the title (onb_title: Expert's words in its cell). Then each
    // question the run asks, as a section of its own in the author's order: Pick a look (a grid: the theme's styles), Who's exploring
    // (a list: the audiences, its note), How long (a grid: the depths; their minutes wait for Routes, M10). Interests wait for the
    // wall's topics (never offered today). The note (onb_later) closes the middle, which scrolls; the foot stays: Let's go and Skip.
    // A pick goes to `pick` (question, value) and the page shows the profile now (a look's pick restyles it in the same frame).
    // Who's exploring alone is its own screen (the Lab's onbShow): the title, the list, Skip (aud_skip) and its note; a pick goes on.
    public sealed class ChooseView : EntryPageView
    {
        public const string AloneClass = "chs--alone";
        // Playful's cards lean a little, alternately (the Lab's :nth-child(4n+k) tilt)
        public static readonly IReadOnlyList<string> Tilts = new[] { "ts-tilt-a", "ts-tilt-b", "ts-tilt-c", "ts-tilt-d" };
        // Each option's icon by its place in the list (the Lab's: the look's spark and sparkle, the audiences' magnifier and people)
        public static readonly IReadOnlyList<string> StyleIcons = new[] { "spark", "sparkle" }, AudienceIcons = new[] { "expert", "people" };

        private readonly IReadOnlyList<string> _questions;
        private readonly ChooseOptions _options;
        private readonly Func<IReadOnlyList<QuickIcon>> _quickItems;
        private readonly Action<string> _quick;
        private readonly Action<string, string> _pick;
        private readonly Action _goAction;
        private readonly VisualElement _head, _chips;
        private readonly TsText _eyebrow, _title, _later;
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
        public TsChip QuickChip(string action) => _chips.Q<TsChip>(className: "chs__quick--" + action);

        // questions: the run's (one page: all; one a page: one); quickItems: the quick icons now (none when not shown)
        public ChooseView(Texture2D picture, IReadOnlyList<string> questions, ChooseOptions options, Func<IReadOnlyList<QuickIcon>> quickItems,
            Action<string> quick, Action<string, string> pick, Action go, Action skip, bool page = false)
            : base(EntryBackdrop.Words, picture)
        {
            AddToClassList("chs");
            _questions = questions ?? Array.Empty<string>();
            _options = options ?? new ChooseOptions();
            _quickItems = quickItems;
            _quick = quick;
            _pick = pick;
            _goAction = go;
            // - Who's exploring alone is its own screen, never a page of the two-page layout (the visit page keeps its Let's go)
            Alone = !page && _questions.Count == 1 && _questions[0] == OnboardingQuestions.Audience;
            EnableInClassList(AloneClass, Alone);
            UIAccessibility.SetRoleAndLabel(this, "dialog", "");
            var words = El(Mid.contentContainer, "__chs");
            _head = El(words, "__chs-head");
            _chips = El(_head, "__quick");
            _eyebrow = Text(_head, "eyebrow", "__eyebrow");
            _title = Text(_head, "display", "__t");
            foreach (string q in _questions) Section(words, q);
            _later = Text(words, "caption", "__later");
            _go = Button(Foot, "main", go, "__go");
            _skip = Button(Foot, "text", skip, "__skip");
            // - alone: no Let's go (a pick goes on), Skip in the middle under the list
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
            foreach (var s in _sections.Values) EntrancePart(s.Head.parent, "rise");
            EntrancePart(_later, "fade");
            EntrancePart(Foot, "rise");
            RegisterCallback<AttachToPanelEvent>(_ => { if (AppProfile.Service != null) AppProfile.Service.Changed += Fill; });
            RegisterCallback<DetachFromPanelEvent>(_ => { if (AppProfile.Service != null) AppProfile.Service.Changed -= Fill; });
            Fill();
        }

        // One question's section: its heading, its choice, its note
        private void Section(VisualElement parent, string q)
        {
            var sec = El(parent, "__q");
            sec.AddToClassList(Block + "__q--" + q);
            var head = Text(sec, Alone ? "display" : "eyebrow", "__q-head");
            TsChoice choice = null;
            if (q == OnboardingQuestions.Style) choice = Options(sec, "grid", q, _options.Styles, s => "onb_style_" + s, StyleIcons);
            else if (q == OnboardingQuestions.Audience) choice = Options(sec, "list", q, _options.Audiences, a => "aud_" + a + "_line", AudienceIcons);
            else if (q == OnboardingQuestions.Length) choice = Options(sec, "grid", q, _options.Lengths, _ => "", null);
            TsText note = q == OnboardingQuestions.Audience && !Alone ? Text(sec, "caption", "__q-note") : null;
            if (choice != null) _choices[q] = choice;
            _sections[q] = (head, note);
        }

        // Depth's word: the Lab keys Normal as classic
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
            // - Who's exploring alone: a pick answers it and goes on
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
            _eyebrow.Words = AppWords.Get("onb_eyebrow");
            _title.Words = AppWords.Get("onb_title");
            _later.Words = AppWords.Get(Alone ? "aud_note" : "onb_later");
            Say(_go, AppWords.Get("gd_pg_go"));
            Say(_skip, AppWords.Get(Alone ? "aud_skip" : "gd_pg_skip"));
            var now = AppProfile.Service != null ? AppProfile.Service.Resolved.Options : new ProfileOptions();
            foreach (var kv in _sections)
            {
                string q = kv.Key;
                kv.Value.Head.Words = AppWords.Get(q == OnboardingQuestions.Style ? "onb_style" : q == OnboardingQuestions.Audience ? "aud_title" : q == OnboardingQuestions.Length ? "onb_length" : "onb_interests");
                if (kv.Value.Note != null) kv.Value.Note.Words = AppWords.Get("onb_aud_note");
            }
            Label(OnboardingQuestions.Style, _options.Styles, s => "style_" + s, s => "onb_style_" + s, now.Style);
            Label(OnboardingQuestions.Audience, _options.Audiences, a => "aud_" + a, a => "aud_" + a + "_line", now.Audience);
            Label(OnboardingQuestions.Length, _options.Lengths, LengthWord, _ => "", now.Length);
            UIAccessibility.SetRoleAndLabel(this, "dialog", Alone ? AppWords.Get("aud_title") : _title.Words);
            Quick();
        }

        // A choice's words in the visitor's language and its pick as the profile has it now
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

        // The quick icons as the app has them now (each one tap; the language only with two or more)
        private void Quick()
        {
            _chips.Clear();
            var items = Alone || _quickItems == null ? (IReadOnlyList<QuickIcon>)Array.Empty<QuickIcon>() : _quickItems();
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
