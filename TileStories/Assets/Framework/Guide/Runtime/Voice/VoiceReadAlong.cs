using System;
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Guide
{
    // The guide's voice lighting its words on screen (DC-175, DC-176, DC-199): one voice player, the text that shows its line now (the
    // caption, the Mini's sentence, the bubble, the block being read: its host picks it, ReadAlongPlaceRule), the App tab's TsReadAlong on
    // it. The player's words map onto the text's own words (ReadAlongPlaceRule.Offset); a text saying something else never lights.
    // The guide's speech settings (7.1.3: highlight, trail, glide) are read at each word, so an Editor change shows at once.
    public sealed class VoiceReadAlong : IDisposable
    {
        private readonly GuideVoicePlayer _player;
        private readonly Func<SpeechSettings> _speech;
        private TsReadAlong _on;
        private string _onText = "";
        private TextElement _target;
        private IReadOnlyList<string> _line;
        private int _offset;

        public VoiceReadAlong(GuideVoicePlayer player, Func<SpeechSettings> speech)
        {
            _player = player;
            _speech = speech ?? (() => null);
            _player.Word += OnWord;
            _player.Sought += OnWord;
            _player.Finished += OnFinished;
        }

        // The read-along lit now (null: none) and its text's index shift from the line's words
        public TsReadAlong On => _on;
        public int Offset => _offset;
        // The line's words said so far (the word being said included): the player's head + 1; all of them once the line ended
        public int Said => _player.Ended ? _player.Words.Count : _player.Head + 1;

        // Light the line on `text` (null: nowhere); false when the text does not show the line (it stays dark)
        public bool LightOn(TextElement text)
        {
            string words = TsReadAlong.Plain(text);
            // - the same text, words and line as last time: nothing to do
            if (text == _target && words == _onText && ReferenceEquals(_line, _player.Words)) return _on != null;
            _on?.Clear();
            _on = null;
            _target = text;
            _onText = words;
            _line = _player.Words;
            if (text == null) return false;
            var offset = ReadAlongPlaceRule.Offset(_player.Words, Split(words));
            if (offset == null) return false;
            _offset = offset.Value;
            _on = TsReadAlong.On(text);
            // - a text taken mid-line starts at the word being said
            if (_player.Ended) _on.Finish();
            else if (_player.Head >= 0) Follow(_player.Head);
            else _on.Clear();
            return true;
        }

        private void OnWord(int k) => Follow(k);

        private void OnFinished()
        {
            if (_on == null) return;
            Apply();
            _on.Finish();
        }

        private void Follow(int k)
        {
            if (_on == null) return;
            Apply();
            int word = k - _offset;
            int n = _on.WordTexts.Count > 0 ? _on.WordTexts.Count : Split(_onText).Length;
            // - a word before the text's start: nothing lit yet; after its end: the text said
            if (word < 0) _on.Clear();
            else if (word >= n) _on.Finish();
            else _on.Follow(word, WordMs(k));
        }

        private void Apply()
        {
            var s = _speech() ?? new SpeechSettings();
            _on.Mode = TsReadAlong.ModeOf(s.highlight);
            _on.Trail = s.trail;
            _on.Glide = s.glide;
        }

        // Word k's length in ms: its recorded or timed length at the voice's speed
        private double WordMs(int k) => ReadAlongRule.RecordedWordMs(_player.PartTimes, k - _player.PartOffset, _player.Speed);

        public static string[] Split(string text) => (text ?? "").Split((char[])null, StringSplitOptions.RemoveEmptyEntries);

        public void Dispose()
        {
            _player.Word -= OnWord;
            _player.Sought -= OnWord;
            _player.Finished -= OnFinished;
            _on?.Clear();
            _on = null;
        }
    }
}
