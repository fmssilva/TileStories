using System;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The privacy sheet: what a yes does, where it goes, the camera; the yes as a switch; Close.
    // The privacy sheet (the Lab's feedback/feedback.js fbPrivacyDraw, round L3d; the consent's More): a page of the entry's frame. Three
    // groups, each its heading and then each sentence of its words on its own marked line (the words stay one text per group in the
    // table; the sheet only breaks them at their sentences), then the yes as a switch (only while the metrics are on: the visitor
    // changes their answer at any time) and Close. The switch reports to `switched`; the launch decides what On means (an adult's yes,
    // or the child's steps again after a child's yes).
    public sealed class PrivacyView : EntryPageView
    {
        private static readonly Regex Sentences = new Regex(@"(?<=[.!?])\s+");

        private readonly bool _studyOn;
        private readonly Func<bool> _on;
        private readonly Action<bool> _switched;
        private readonly VisualElement _words, _groups;
        private readonly TsText _title, _count;
        private readonly TsSwitch _switch;
        private readonly TsButton _close;
        private bool _filling;

        public TsSwitch Switch => _switch;
        public TsButton CloseButton => _close;
        public TsText Title => _title;

        // metricsOn: the switch shows; on: the answer now is yes; switched: the switch moved; close: Close
        public PrivacyView(Texture2D picture, bool metricsOn, bool studyOn, Func<bool> on, Action<bool> switched, Action close)
            : base(TsBackdrop.Words, picture)
        {
            AddToClassList("privacy");
            _studyOn = studyOn;
            _on = on;
            _switched = switched;
            _words = El(Mid.contentContainer, "__words");
            _title = Text(_words, "display", "__t");
            _groups = El(_words, "__groups");
            if (metricsOn)
            {
                var row = El(Foot, "__count");
                _count = Text(row, "label", "__count-words");
                row.Add(_switch = new TsSwitch(on != null && on()));
                _switch.RegisterValueChangedCallback(e =>
                {
                    if (!_filling) _switched?.Invoke(e.newValue);
                });
            }
            _close = Button(Foot, TsButton.SecondaryAct, close, "__close");
            EntrancePart(Body, "rise");
        }

        protected override void Fill()
        {
            _title.Words = AppWords.Get("fb_privacy_title");
            UIAccessibility.SetRoleAndLabel(this, "dialog", _title.Words);
            _groups.Clear();
            Group("fb_privacy_h_yes", AppWords.Get(_studyOn ? "fb_consent_study" : "fb_consent_line"));
            Group("fb_privacy_h_where", AppWords.Get("fb_privacy_where"));
            Group("fb_privacy_h_cam", AppWords.Get("settings_privacy_line") + ".");
            if (_switch != null)
            {
                _count.Words = AppWords.Get("fb_privacy_count");
                UIAccessibility.SetRoleAndLabel(_switch, "switch", _count.Words);
                Redraw();
            }
            Say(_close, AppWords.Get("fb_privacy_close"));
        }

        // The switch as the answer is now (no report)
        public void Redraw()
        {
            if (_switch == null) return;
            _filling = true;
            _switch.SetValueWithoutNotify(_on != null && _on());
            _filling = false;
        }

        private void Group(string head, string text)
        {
            var g = El(_groups, "__g");
            Text(g, "eyebrow", "__h").Words = AppWords.Get(head);
            TsList list = null;
            foreach (string s in Sentences.Split(text ?? ""))
            {
                string line = s.Trim();
                if (line == "" || line == ".") continue;
                // the kit's reading list as it is: a bulleted list point
                if (list == null) g.Add(list = new TsList { Marker = "bullet" });
                var point = new TsListPoint();
                point.Words.Words = line;
                list.Add(point);
            }
        }
    }
}
