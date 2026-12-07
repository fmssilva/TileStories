using System.Collections.Generic;
using UnityEngine.UIElements;

namespace TileStories.Guide
{
    // The tour's classic caption (the Lab's .gcap with its read-along, src/guide/highlight.css "the classic captions"): the step's
    // words on the dark media glass low over the view, the words not yet said a step softer, the words said in the caption's white,
    // the word being said underlined. One label per word, so the read-along lights words, never re-lays the line.
    public sealed class TourCaption : VisualElement
    {
        public const string WordClass = "ts-guide-cap__word";
        public const string SaidClass = "ts-guide-cap__word--said";
        public const string NowClass = "ts-guide-cap__word--now";

        private readonly List<Label> _words = new List<Label>();

        public IReadOnlyList<Label> WordLabels => _words;

        public TourCaption()
        {
            name = "ts-guide-cap";
            AddToClassList("ts-guide-cap");
            pickingMode = PickingMode.Ignore;
        }

        // Show a line, every word not yet said
        // The Mini holds the sentence being said (its caption row): the classic strip stays out of sight
        private bool _suppressed;

        public bool Suppressed
        {
            get => _suppressed;
            set
            {
                _suppressed = value;
                if (value) style.display = DisplayStyle.None;
            }
        }

        public void Show(IReadOnlyList<string> words)
        {
            Clear();
            _words.Clear();
            foreach (string w in words)
            {
                var label = new Label(w) { pickingMode = PickingMode.Ignore };
                label.AddToClassList(WordClass);
                _words.Add(label);
                Add(label);
            }
            style.display = _suppressed ? DisplayStyle.None : DisplayStyle.Flex;
        }

        // Light word k as said and make it the word being said
        public void Light(int k)
        {
            if (k < 0 || k >= _words.Count) return;
            foreach (var w in _words) w.RemoveFromClassList(NowClass);
            _words[k].AddToClassList(SaidClass);
            _words[k].AddToClassList(NowClass);
        }

        // Every word said, none underlined (the line has ended)
        public void Finish()
        {
            foreach (var w in _words)
            {
                w.AddToClassList(SaidClass);
                w.RemoveFromClassList(NowClass);
            }
        }

        public void Hide() => style.display = DisplayStyle.None;
    }
}
