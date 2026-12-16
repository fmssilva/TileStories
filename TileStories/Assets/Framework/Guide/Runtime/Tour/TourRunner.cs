// The tour as it plays: a state machine over the told steps.
using System;
using System.Collections.Generic;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Guide
{
    // The tour as it plays: a state machine over the told steps.
    // The tour as it plays (the Lab's src/guide/tour.js startTour, runStep, next, nextStep, prev, stopTour, tourNextLater;
    // src/guide/controls.js keepResume, resumeTourAt, prevTap, seekBy). Editor rows guide.the-tour.guide-panel (the controls) and
    // guide.the-tour.fixed-rules.
    //   - Phases: Idle, Speaking (a step's line being said; Word = its head), Paused (the word held), Between (the beat after a line,
    //     0.7 s), Ended (the last step heard), Stopped (the visitor's Stop).
    //   - Start(steps, from, word): the steps the host's TourPlanRule.Told gave, from a step and a word (a Stop's sentence).
    //   - Pause holds the word; Resume says it again from its start (between two steps, the beat starts again).
    //   - Previous: mid-sentence the sentence again, a second tap within 2 s the step before (TourPlanRule.Previous).
    //   - Seek by seconds along the tour: within the line said now, else into the step before or after (their length estimated
    //     at 170 words a minute at the voice's speed: the line is not loaded yet).
    //   - Next leaves the step; before its line ended it is a skip. Mute silences the voice, the words go on.
    //   - Stop keeps where it stopped: the step and the first word of its sentence (Stopped).
    //   - A step's cues (Spots it names, DC-182/212; CueRule): when the voice's head reaches a cue's word, CueFired (the host shows its
    //     target); each cue once per time the step starts, in the order its words come.
    // The words go through the host's voice (say / silence: GuideVoiceService); the player is the voice's own (its head, its
    // Finished). Plain C#: the host ticks it each frame; tests hand it a GuideVoicePlayer on a ManualAudioOutput and a clock.
    public sealed class TourRunner
    {
        // The beat between a step's line and the next step (the Lab's tourNextLater(700))
        public const double BetweenS = 0.7;

        // The seek buttons' step (the Lab's SKIP_S)
        public const double SeekS = 10;

        private readonly GuideVoicePlayer _player;
        private readonly Func<double> _now;
        private readonly Func<GuideStep, TourLine> _lineOf;
        private readonly Action<TourLine> _say;
        private readonly Action _silence;
        private List<GuideStep> _steps = new List<GuideStep>();
        private int _pendingWord;
        private bool _lineEnded, _pausedBetween;
        private double _betweenUntil;
        private double? _lastPrevious;
        private List<CueRule.Placed> _cues = new List<CueRule.Placed>();
        private int _cuesFired;

        // player: the voice's player; lineOf: a step's line for this visitor; say / silence: the voice says a line, stops it
        public TourRunner(GuideVoicePlayer player, Func<double> now, Func<GuideStep, TourLine> lineOf, Action<TourLine> say, Action silence)
        {
            _player = player;
            _now = now;
            _lineOf = lineOf;
            _say = say;
            _silence = silence;
            _player.Finished += LineEnded;
            _player.Word += OnWord;
        }

        // The visitor's audience a cue's word is read at (the host's: the profile's; "" = the language's own cell)
        public Func<string> Audience { get; set; } = () => "";

        public TourPhase Phase { get; private set; } = TourPhase.Idle;
        public IReadOnlyList<GuideStep> Steps => _steps;
        public int Index { get; private set; } = -1;
        public GuideStep Step => Index >= 0 && Index < _steps.Count ? _steps[Index] : null;

        // The word being said in the step's line (-1 before the first, and between lines)
        public int Word => Phase == TourPhase.Speaking || (Phase == TourPhase.Paused && !_pausedBetween) ? _player.Head : -1;

        // Whether the tour is on (a step being said, held or between two)
        public bool Playing => Phase == TourPhase.Speaking || Phase == TourPhase.Paused || Phase == TourPhase.Between;

        // A tour started (at step i); a step started (i); a step left (i, skipped: before its line ended); heard to its end;
        // stopped (the step, the first word of the sentence it stopped in)
        public event Action<int> Started;
        public event Action<int> StepStarted;
        public event Action<int, bool> StepLeft;
        public event Action Ended;
        public event Action<int, int> Stopped;
        // A cue of the step being said reached its word: the step and the cue
        public event Action<GuideStep, GuideCue> CueFired;

        // Start a tour over its steps, at a step and a word (0, 0: from its start); a tour playing stops first, silently
        public void Start(IReadOnlyList<GuideStep> steps, int from = 0, int word = 0)
        {
            if (Playing) _silence();
            _steps = new List<GuideStep>(steps ?? new List<GuideStep>());
            _lastPrevious = null;
            if (_steps.Count == 0)
            {
                Phase = TourPhase.Idle;
                Index = -1;
                return;
            }
            from = Math.Max(0, Math.Min(from, _steps.Count - 1));
            Started?.Invoke(from);
            Run(from, word);
        }

        // One frame: a pending start word, the beat's end
        public void Tick()
        {
            if (Phase == TourPhase.Speaking && _pendingWord > 0 && _player.Speaking && _player.SeekTo(_pendingWord)) _pendingWord = 0;
            if (Phase == TourPhase.Between && _now() >= _betweenUntil) Advance(false);
        }

        // Hold the word (or the beat between two steps)
        public void Pause()
        {
            if (Phase != TourPhase.Speaking && Phase != TourPhase.Between) return;
            _pausedBetween = Phase == TourPhase.Between;
            if (!_pausedBetween) _player.Pause();
            Phase = TourPhase.Paused;
        }

        // The one pause key (the strip's, the Mini's, the options sheet's; WP-124): paused resumes, else holds
        public void TogglePause()
        {
            if (Phase == TourPhase.Paused) Resume();
            else Pause();
        }

        // Say the held word again from its start (between two steps: the beat again)
        public void Resume()
        {
            if (Phase != TourPhase.Paused) return;
            if (_pausedBetween)
            {
                Phase = TourPhase.Between;
                _betweenUntil = _now() + BetweenS;
                return;
            }
            Phase = TourPhase.Speaking;
            _player.Resume();
        }

        // Previous: the sentence again, or the step before
        public void Previous()
        {
            if (!Playing) return;
            bool speaking = Phase == TourPhase.Speaking || (Phase == TourPhase.Paused && !_pausedBetween);
            var tap = TourPlanRule.Previous(speaking, _player.Head, _player.Words, _now(), _lastPrevious);
            _lastPrevious = tap.TapAt;
            if (tap.Action == PreviousAction.Replay)
            {
                if (Phase == TourPhase.Paused) Resume();
                if (_player.SeekTo(tap.FromWord)) return;
            }
            _lastPrevious = null;
            _silence();
            Run(Math.Max(0, Index - 1), 0);
        }

        // Move by seconds along the tour (minus: back): within the line, else into the step before or after
        public void SeekBy(double seconds)
        {
            if (!Playing) return;
            double length = _lineEnded ? Math.Max(_player.Length, Estimate(Step)) : _player.Length;
            double target = (_lineEnded ? length : _player.Elapsed) + seconds;
            if (target < 0 && Index > 0)
            {
                var before = _steps[Index - 1];
                _silence();
                Run(Index - 1, WordAt(before, Estimate(before) + target));
                return;
            }
            if (target >= length && (!_lineEnded || seconds > 0))
            {
                if (Index + 1 >= _steps.Count) return;
                var after = _steps[Index + 1];
                _silence();
                Run(Index + 1, WordAt(after, target - length));
                return;
            }
            if (_lineEnded)
            {
                _silence();
                Run(Index, WordAt(Step, Math.Max(0, target)));
                return;
            }
            _player.SeekBy(seconds);
        }

        // The voice off (the words go on) or back on
        public void Mute(bool muted) => _player.SetMuted(muted);

        // Leave the step for the next (the last step: the tour ends); before its line ended it is a skip
        public void Next()
        {
            if (!Playing) return;
            bool skipped = !_lineEnded;
            if (skipped) _silence();
            Advance(skipped);
        }

        // Stop where it is: the step and the first word of the sentence being said
        public void Stop()
        {
            if (!Playing) return;
            int word = _lineEnded || _player.Head < 0 ? 0 : SentenceRule.SentenceStart(_player.Words, _player.Head);
            _silence();
            Phase = TourPhase.Stopped;
            Stopped?.Invoke(Index, word);
        }

        private void Run(int i, int word)
        {
            Index = i;
            _lineEnded = false;
            _pausedBetween = false;
            _pendingWord = Math.Max(0, word);
            Phase = TourPhase.Speaking;
            StepStarted?.Invoke(i);
            if (Phase != TourPhase.Speaking || Index != i) return;
            var line = _lineOf(Step);
            _cues = CueRule.Place(Step.cues, CueRule.Words(line.Text), new WordAt(line.Lang, Audience?.Invoke() ?? ""));
            _cuesFired = 0;
            if (line.Text.Length == 0) LineEnded();
            else _say(line);
        }

        // The head reached word k: every cue placed at or before it that has not fired fires, in order
        private void OnWord(int k)
        {
            if (Phase != TourPhase.Speaking) return;
            var step = Step;
            while (_cuesFired < _cues.Count && _cues[_cuesFired].Word >= 0 && _cues[_cuesFired].Word <= k)
                CueFired?.Invoke(step, _cues[_cuesFired++].Cue);
        }

        private void LineEnded()
        {
            if (Phase != TourPhase.Speaking) return;
            _lineEnded = true;
            _pendingWord = 0;
            Phase = TourPhase.Between;
            _betweenUntil = _now() + BetweenS;
        }

        private void Advance(bool skipped)
        {
            int i = Index;
            StepLeft?.Invoke(i, skipped);
            if (i + 1 < _steps.Count)
            {
                Run(i + 1, 0);
                return;
            }
            Phase = TourPhase.Ended;
            Ended?.Invoke();
        }

        // A step's line length at the voice's speed, before it is loaded (170 words a minute)
        private double Estimate(GuideStep step) =>
            VoiceLineKey.WordCount(_lineOf(step).Text) * ReadAlongRule.TimedWordMs(1) / 1000.0;

        // The word at a time of a step's line (its estimate)
        private int WordAt(GuideStep step, double secs)
        {
            int n = VoiceLineKey.WordCount(_lineOf(step).Text);
            int k = (int)Math.Floor(Math.Max(0, secs) / (ReadAlongRule.TimedWordMs(1) / 1000.0));
            return Math.Max(0, Math.Min(n - 1, k));
        }
    }
}
