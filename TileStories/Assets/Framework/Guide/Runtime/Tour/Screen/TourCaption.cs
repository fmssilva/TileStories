using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Guide
{
    // The tour's classic caption (the Lab's .gcap): the step's words on the dark media glass low over the view, in the caption's white.
    // One text: the reading lights it with the App tab's read-along (TsReadAlong, driven by the tour host's VoiceReadAlong), never a
    // label per word, so the line is never laid out again.
    public sealed class TourCaption : VisualElement
    {
        public const string TextName = "ts-guide-cap-text";

        private string[] _words = new string[0];

        public TsText Text { get; } = new TsText("", "caption") { name = TextName, pickingMode = PickingMode.Ignore };
        // The line's words (white-space split, as the voice splits it)
        public IReadOnlyList<string> Words => _words;

        public TourCaption()
        {
            name = "ts-guide-cap";
            AddToClassList("ts-guide-cap");
            pickingMode = PickingMode.Ignore;
            Text.AddToClassList("ts-guide-cap__text");
            Add(Text);
        }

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

        // Shown: on screen and not suppressed (the text the reading may light)
        public bool Shown => !_suppressed && resolvedStyle.display != DisplayStyle.None && panel != null;

        // Show a line
        public void Show(string line)
        {
            _words = VoiceReadAlong.Split(line);
            Text.Words = string.Join(" ", _words);
            style.display = _suppressed ? DisplayStyle.None : DisplayStyle.Flex;
        }

        public void Hide() => style.display = DisplayStyle.None;
    }
}
