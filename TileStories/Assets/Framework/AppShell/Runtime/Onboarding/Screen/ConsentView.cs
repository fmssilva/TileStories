using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The consent's page: the adult's question, the guardian's, the child's own; Yes and No side by side.
    // The consent's page (the Lab's feedback/feedback.js fbConsentDraw, fbConsentChildHtml; round L2f): one calm page of the entry's
    // frame, the picture faint behind the words. The words: an eyebrow, a title, on the adult's step "who may say yes alone" with the
    // age, then a few short lines each with its symbol (a shape, never colour alone). The foot: Yes (main) and No (outline), the same
    // size side by side (stacked when a label does not fit beside the other), then on the adult's step More and "A child, with a
    // grown-up". A step replaces the last in place, with no second entrance. Each tap goes through ConsentFlowRule; a closed step
    // hands its result to `answered` (the launch writes the answer). Words: Feedback's, by key (Feedback has no runtime assembly).
    public sealed class ConsentView : EntryPageView
    {
        public const string StackedClass = Block + "__acts--stacked";

        // Each line's mark (the Lab's FB_LINE_ICON)
        public static readonly IReadOnlyDictionary<string, string> LineIcons = new Dictionary<string, string>
        {
            ["fb_consent_study_l0"] = "people", ["fb_consent_l1"] = "list", ["fb_consent_l2"] = "close", ["fb_consent_l3"] = "sparkle",
            ["fb_consent_l4"] = "check", ["fb_guardian_line"] = "people", ["fb_assent_l1"] = "list", ["fb_assent_l2"] = "close",
            ["fb_assent_l3"] = "check",
        };

        private readonly int _aloneAge;
        private readonly bool _studyOn;
        private readonly Action<ConsentTapResult> _answered;
        private readonly VisualElement _words, _lines, _acts, _links;
        private readonly TsText _eyebrow, _title, _age;
        private readonly TsButton _yes, _no, _more, _child;

        public ConsentStep Step { get; private set; } = ConsentFlowRule.First;
        public TsButton YesButton => _yes;
        public TsButton NoButton => _no;
        public TsButton MoreButton => _more;
        public TsButton ChildButton => _child;
        public TsText Title => _title;
        public TsText AgeLine => _age;
        public VisualElement Lines => _lines;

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
            _acts = El(Foot, "__acts");
            _yes = Button(_acts, "main", () => Tap(ConsentTap.Yes), "__yes");
            _no = Button(_acts, "outline", () => Tap(ConsentTap.No), "__no");
            _links = El(Foot, "__links");
            _more = Button(_links, "text", more, "__more");
            _child = Button(_links, "text", () => Tap(ConsentTap.Child), "__child");
            _acts.RegisterCallback<GeometryChangedEvent>(_ => FitActs());
            EntrancePart(Body, "rise");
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
            bool adult = step == ConsentStep.Adult;
            _age.EnableInClassList(Block + "__off", !adult);
            _links.EnableInClassList(Block + "__off", !adult);
            if (adult) _age.Words = string.Format(CultureInfo.InvariantCulture, AppWords.Get("fb_consent_who_adult"), _aloneAge);
            _lines.Clear();
            foreach (string key in ConsentFlowRule.Lines(step, _studyOn)) _lines.Add(Line(key));
            Say(_yes, AppWords.Get(w.Yes));
            Say(_no, AppWords.Get(w.No));
            Say(_more, AppWords.Get("fb_consent_more"));
            Say(_child, AppWords.Get("fb_consent_who_child"));
            FitActs();
        }

        // One line: its mark on a tonal disc, its words (the guide's name filled)
        private static VisualElement Line(string key)
        {
            var row = new VisualElement { pickingMode = PickingMode.Ignore };
            row.AddToClassList(Block + "__line");
            var disc = new VisualElement { pickingMode = PickingMode.Ignore };
            disc.AddToClassList(Block + "__ic");
            disc.Add(new TsIcon(LineIcons.TryGetValue(key, out string icon) ? icon : "info"));
            row.Add(disc);
            var words = new TsText(AppWords.Get(key).Replace(TourLineRule.NameSlot, AppWords.Get("mascot_called")), "body");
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
