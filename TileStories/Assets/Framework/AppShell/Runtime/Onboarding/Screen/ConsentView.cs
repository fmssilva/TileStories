using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The consent's page: the question, two lists, No and Yes the same size.
    // The consent's page (the Lab's feedback/feedback.js fbConsentDraw, fbListsHtml, fbYesNo, fbConsentChildHtml; rounds L2f, L3g): one
    // calm page of the entry's frame, the picture faint behind the words, the language chip at the top. The words: an eyebrow, a title,
    // on the adult's step "who may say yes alone" with the age (the guardian's: why the grown-up decides), the lead lines (the study's, the guardian's), then on the adult's and
    // the guardian's steps two short lists (ConsentFlowRule.Page): We collect (a check on the positive tone) and We never collect (a
    // cross on the tonal disc), side by side on a landscape or wide screen, one under the other on a phone; the promise and the AI
    // line. The child's own step keeps its marked lines. The foot: No (outline) left and Yes (positive) right, the same size (stacked
    // when a label does not fit beside the other: No above Yes), then on the adult's step More and "A child, with a grown-up". A step
    // replaces the last in place. Each tap goes through ConsentFlowRule; a closed step hands its result to `answered`.
    public sealed class ConsentView : EntryPageView
    {
        public const string StackedClass = Block + "__acts--stacked";

        public const string ListsClass = Block + "__gs", YesListClass = Block + "__g--yes", NoListClass = Block + "__g--no";

        // Each lead line's mark (the Lab's FB_LINE_ICON); the lists' marks are a check (collected) and a cross (never)
        public static readonly IReadOnlyDictionary<string, string> LineIcons = new Dictionary<string, string>
        {
            ["fb_consent_study_l0"] = "people", ["fb_guardian_line"] = "people", ["fb_assent_l1"] = "list", ["fb_assent_l2"] = "close",
            ["fb_assent_l3"] = "check",
        };

        private readonly int _aloneAge;
        private readonly bool _studyOn;
        private readonly Action<ConsentTapResult> _answered;
        private readonly VisualElement _words, _lines, _lists, _acts, _links;
        private readonly TsText _eyebrow, _title, _age, _promise, _ai;
        private readonly TsButton _yes, _no, _more, _child;

        public ConsentStep Step { get; private set; } = ConsentFlowRule.First;
        public TsButton YesButton => _yes;
        public TsButton NoButton => _no;
        public TsButton MoreButton => _more;
        public TsButton ChildButton => _child;
        public TsText Title => _title;
        public TsText AgeLine => _age;
        public VisualElement Lines => _lines;
        // The two lists (hidden on the child's own step), the promise and the AI line
        public VisualElement Lists => _lists;
        public TsText Promise => _promise;
        public TsText AiLine => _ai;

        // aloneAge: who may say yes alone; studyOn: the study's line first; answered: the step closed (Yes or No); more: the privacy sheet
        public ConsentView(Texture2D picture, int aloneAge, bool studyOn, Action<ConsentTapResult> answered, Action more)
            : base(EntryBackdrop.Words, picture)
        {
            AddToClassList("consent");
            _aloneAge = aloneAge;
            _studyOn = studyOn;
            _answered = answered;
            UIAccessibility.SetRoleAndLabel(this, "dialog", "");
            _words = El(Mid.contentContainer, "__words");
            _eyebrow = Text(_words, "eyebrow", "__eyebrow");
            _title = Text(_words, "display", "__t");
            _age = Text(_words, "caption", "__age");
            _lines = El(_words, "__lines");
            _lists = El(_words, "__gs");
            _promise = Text(_words, "caption", "__promise");
            _ai = Text(_words, "caption", "__ai");
            _acts = El(Foot, "__acts");
            // - No on the left, Yes on the right: the same size, the colour alone says which is which (a consent freely given)
            _no = Button(_acts, "outline-bold", () => Tap(ConsentTap.No), "__no");
            _yes = Button(_acts, "positive", () => Tap(ConsentTap.Yes), "__yes");
            _links = El(Foot, "__links");
            _more = Button(_links, "text", more, "__more");
            _child = Button(_links, "text", () => Tap(ConsentTap.Child), "__child");
            _acts.RegisterCallback<GeometryChangedEvent>(_ => FitActs());
            // - the page's parts one after another (the stagger apart), the answers last (the Lab's entrance strip)
            EntrancePart(Top, "fade");
            EntrancePart(_eyebrow, "fade");
            EntrancePart(_title, "rise");
            EntrancePart(_lists, "rise");
            EntrancePart(_promise, "fade");
            EntrancePart(_ai, "fade");
            EntrancePart(_acts, "rise");
            EntrancePart(_links, "fade");
        }

        // Show a step (the privacy sheet's switch after a child's yes runs the child's steps again)
        public void ShowStep(ConsentStep step)
        {
            Step = step == ConsentStep.Closed ? ConsentFlowRule.First : step;
            Fill();
        }

        // A tap on the page: the next step in place, or the answer
        public void Tap(ConsentTap tap)
        {
            if (Step == ConsentStep.Closed) return;
            // - Yes on the guardian's step is the guardian's consent, Yes on the child's step the child's assent
            if (tap == ConsentTap.Yes && Step == ConsentStep.Guardian) tap = ConsentTap.Guardian;
            else if (tap == ConsentTap.Yes && Step == ConsentStep.Assent) tap = ConsentTap.Assent;
            var r = ConsentFlowRule.Tap(Step, tap);
            if (r.Step != ConsentStep.Closed)
            {
                ShowStep(r.Step);
                return;
            }
            Step = ConsentStep.Closed;
            _answered?.Invoke(r);
        }

        protected override void Fill()
        {
            var step = Step == ConsentStep.Closed ? ConsentFlowRule.First : Step;
            var w = ConsentFlowRule.Words(step);
            _eyebrow.Words = AppWords.Get(w.Eyebrow);
            _title.Words = AppWords.Get(w.Title);
            UIAccessibility.SetRoleAndLabel(this, "dialog", _title.Words);
            bool adult = step == ConsentStep.Adult, guardian = step == ConsentStep.Guardian;
            // - the age line: who may say yes alone (the adult's), or why the grown-up decides (the guardian's: Lab L3h)
            _age.EnableInClassList(Block + "__off", !adult && !guardian);
            _links.EnableInClassList(Block + "__off", !adult);
            if (adult || guardian) _age.Words = string.Format(CultureInfo.InvariantCulture, AppWords.Get(ConsentFlowRule.AgeLine(step)), _aloneAge);
            var page = ConsentFlowRule.Page(step, _studyOn);
            _lines.Clear();
            foreach (string key in page.Lead) _lines.Add(Line(key, LineIcons.TryGetValue(key, out string icon) ? icon : "info"));
            _lines.EnableInClassList(Block + "__off", page.Lead.Length == 0);
            _lists.Clear();
            bool lists = page.Collect != null;
            _lists.EnableInClassList(Block + "__off", !lists);
            _promise.EnableInClassList(Block + "__off", page.Promise == "");
            _ai.EnableInClassList(Block + "__off", page.Ai == "");
            if (lists)
            {
                _lists.Add(List(page.Collect, "check", YesListClass));
                _lists.Add(List(page.Never, "close", NoListClass));
            }
            _promise.Words = page.Promise != "" ? AppWords.Get(page.Promise) : "";
            _ai.Words = page.Ai != "" ? Named(page.Ai) : "";
            Say(_yes, AppWords.Get(w.Yes));
            Say(_no, AppWords.Get(w.No));
            Say(_more, AppWords.Get("fb_consent_more"));
            Say(_child, AppWords.Get("fb_consent_who_child"));
            FitActs();
        }

        // One list: its heading (the eyebrow's role), then each line with the list's mark
        private static VisualElement List(ConsentList list, string icon, string kind)
        {
            var g = new VisualElement { pickingMode = PickingMode.Ignore };
            g.AddToClassList(Block + "__g");
            g.AddToClassList(kind);
            var head = new TsText(AppWords.Get(list.Heading), "eyebrow");
            head.AddToClassList(Block + "__g-h");
            g.Add(head);
            foreach (string key in list.Keys) g.Add(Line(key, icon));
            return g;
        }

        // A word with the guide's name filled
        private static string Named(string key) => AppWords.Get(key).Replace(TourPlanRule.NameSlot, AppWords.Get("mascot_called"));

        // One line: its mark on a disc, its words (the guide's name filled)
        private static VisualElement Line(string key, string icon)
        {
            var row = new VisualElement { pickingMode = PickingMode.Ignore };
            row.AddToClassList(Block + "__line");
            var disc = new VisualElement { pickingMode = PickingMode.Ignore };
            disc.AddToClassList(Block + "__ic");
            disc.Add(new TsIcon(icon));
            row.Add(disc);
            var words = new TsText(Named(key), "body");
            words.AddToClassList(Block + "__line-words");
            row.Add(words);
            return row;
        }

        // Yes and No side by side while both labels fit their half; else one above the other (the Lab's flex-wrap)
        private void FitActs()
        {
            float room = _acts.contentRect.width;
            if (float.IsNaN(room) || room <= 0f) return;
            float half = room / 2f;
            bool stack = Wider(_yes, half) || Wider(_no, half);
            if (stack != _acts.ClassListContains(StackedClass)) _acts.EnableInClassList(StackedClass, stack);
        }

        // The button's words plus its side padding are wider than `room`
        private static bool Wider(TsButton b, float room)
        {
            var words = b.Q<Label>();
            if (words == null) return false;
            float text = words.MeasureTextSize(b.Words ?? "", 0f, MeasureMode.Undefined, 0f, MeasureMode.Undefined).x;
            float pad = b.resolvedStyle.paddingLeft + b.resolvedStyle.paddingRight + b.resolvedStyle.borderLeftWidth + b.resolvedStyle.borderRightWidth;
            return text + pad > room;
        }
    }
}
