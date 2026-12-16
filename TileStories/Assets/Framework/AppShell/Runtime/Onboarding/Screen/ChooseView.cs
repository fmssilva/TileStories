using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;
using TileStories.Guide;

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
        // The wall's languages (codes) and their names as their speakers say them ("English", the Portuguese name with its accent)
        public IReadOnlyList<string> Languages = Array.Empty<string>();
        public IReadOnlyList<string> LanguageNames = Array.Empty<string>();
        // The look page's preview: the wall's place its card names ("" none)
        public string Place = "";
    }

    // Choose: the look and visit pages or one page, Let's go and Skip pinned.
    // Choose (the Lab's screen/choose.js chooseHtml, choosePreview, guidance/present.js's Choose branch; rounds L2c, L2f, L3d, L3g): a
    // words page of the entry's frame with its top strip (the pages' dots). Two pages by default: the look page (O teu estilo: the
    // eyebrow onb_eyebrow, the title onb_look_t, its line onb_look_l and the live preview: a band of the wall's picture, one marker and
    // a place's card, drawn in the look just picked; beside the title on a landscape screen, a low 16:5 band on a portrait phone; then
    // Pick a look, Light or dark, Text size) and the visit page (A tua visita: the title onb_title, Who's exploring, the language with
    // onb_lang_l, How long and Interests only when asked at the start, the note onb_later). One page (no page key): the quick icons
    // (one tap each: Light or dark, the language, the text size), the eyebrow and the title over every question. Sections: Pick a look
    // and How long a grid, Who's exploring a list with its note, Light or dark, Text size and the language a segmented control (one
    // tap, the effect at once). Interests wait for the wall's topics (never offered today). The middle scrolls; the foot stays: Let's go
    // and Skip. A pick goes to `pick` (question, value) and the page shows the profile now (a look, light or dark or a text size pick
    // restyles the whole page in the same frame).
    // Who's exploring alone is its own screen (the Lab's onbShow): the title, the list, Skip (aud_skip) and its note; a pick goes on.
    public sealed class ChooseView : EntryPageView
    {
        public const string AloneClass = "chs--alone";
        // Playful's cards lean a little, alternately (the Lab's :nth-child(4n+k) tilt)
        public static readonly IReadOnlyList<string> Tilts = new[] { "ts-tilt-a", "ts-tilt-b", "ts-tilt-c", "ts-tilt-d" };
        // Each option's icon by its place in the list (the Lab's: the look's spark and sparkle, the audiences' magnifier and people)
        public static readonly IReadOnlyList<string> StyleIcons = new[] { "sparkles", "sparkle" }, AudienceIcons = new[] { "expert", "people" };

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
        // A segmented question's control (Light or dark, Text size, the language), null when not asked here
        public TsSegmented Segmented(string question) => _segs.TryGetValue(question, out var c) ? c : null;
        // The page this view is ("look", "visit"; "" one page or one question)
        public string Page => _page;
        // The look page's live preview (null on another page)
        public EntryPreview Preview { get; }
        public TsChip QuickChip(string action) => _chips.Q<TsChip>(className: "chs__quick--" + action);

        // questions: the run's (one page: all; one a page: one); quickItems: the quick icons now (none when not shown); page: "look",
        // "visit" or "" (one page, one question)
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
            // - Who's exploring alone is its own screen, never a page of the two-page layout (the visit page keeps its Let's go)
            Alone = _page == "" && _questions.Count == 1 && _questions[0] == OnboardingQuestions.Audience;
            EnableInClassList(AloneClass, Alone);
            UIAccessibility.SetRoleAndLabel(this, "dialog", "");
            var words = El(Mid.contentContainer, "__chs");
            _head = El(words, "__chs-head");
            _chips = El(_head, "__quick");
            // - the head's words, and on the look page the preview beside them (a landscape screen) or under them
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
            if (Preview != null) EntrancePart(Preview, "pop");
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
            else if (q == OnboardingQuestions.Mode) Segments(sec, q, 2);
            else if (q == OnboardingQuestions.Text) Segments(sec, q, Texts.Count);
            else if (q == OnboardingQuestions.Lang) Segments(sec, q, _options.Languages.Count);
            TsText langNote = q == OnboardingQuestions.Lang ? Text(sec, "caption", "__q-note") : null;
            TsText note = q == OnboardingQuestions.Audience && !Alone ? Text(sec, "caption", "__q-note") : langNote;
            if (choice != null) _choices[q] = choice;
            _sections[q] = (head, note);
        }

        // The text sizes a page offers (the Lab's CHS_TEXTS: the phone's own reads as M)
        public static readonly IReadOnlyList<string> Texts = new[] { "s", TextStepRule.Medium, "l", "xl" };
        public static readonly IReadOnlyList<string> Modes = new[] { "light", "dark" };

        // A segmented question (one tap: its value at once); its words come with Fill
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
            bool look = _page == OnboardingQuestions.LookPage;
            _eyebrow.Words = AppWords.Get("onb_eyebrow");
            _eyebrow.EnableInClassList(Block + "__off", Alone || _page == OnboardingQuestions.VisitPage);
            _title.Words = AppWords.Get(look ? "onb_look_t" : "onb_title");
            _lede.Words = AppWords.Get("onb_look_l");
            _later.Words = AppWords.Get(Alone ? "aud_note" : "onb_later");
            // - the note closes the last page (never the look page)
            _later.EnableInClassList(Block + "__off", look);
            Preview?.Fill(AppWords.Get("onb_sample_l"));
            Say(_go, AppWords.Get("gd_pg_go"));
            Say(_skip, AppWords.Get(Alone ? "aud_skip" : "gd_pg_skip"));
            var now = AppProfile.Service != null ? AppProfile.Service.Resolved.Options : new ProfileOptions();
            foreach (var kv in _sections)
            {
                string q = kv.Key;
                kv.Value.Head.Words = AppWords.Get(HeadWord(q));
                // - the language's note names the guide ("{name} speaks it too")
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

        // A section's heading word
        public static string HeadWord(string q) =>
            q == OnboardingQuestions.Style ? "onb_style" : q == OnboardingQuestions.Audience ? "aud_title" : q == OnboardingQuestions.Length ? "onb_length"
            : q == OnboardingQuestions.Mode ? "onb_mode" : q == OnboardingQuestions.Text ? "onb_text" : q == OnboardingQuestions.Lang ? "onb_lang" : "onb_interests";

        private static int IndexIn(IReadOnlyList<string> ids, string id)
        {
            for (int i = 0; i < ids.Count; i++) if (ids[i] == id) return i;
            return -1;
        }

        // A segmented question's words and its pick now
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
            // - none on the look and visit pages: their questions are there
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
