using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Editor
{
    // The POI Editor's undo, per document (`_6.3_M1_Data_Kit/undo_and_io.md` section 2): a step holds only the documents an edit
    // changed, each as (key, before, after) compact texts, null when the document did not exist (a place added or deleted). An edit
    // on one place is one place entry, not the whole wall. Plain C#: EditMode-tested without a window.
    //   - One gesture, one step: the same text field or slider drag widens the last step; a gesture that ends where it started removes
    //     its step (typing a word and deleting it again leaves nothing to undo).
    //   - A cap on the text held (64 MB, inferred; set by the 300-place measurement) drops the oldest steps.
    public sealed class DocumentHistory
    {
        public const long DefaultCapBytes = 64L * 1024 * 1024;

        public sealed class Entry
        {
            public readonly string Key;
            public readonly string Before;
            public string After;

            public Entry(string key, string before, string after)
            {
                Key = key;
                Before = before;
                After = after;
            }

            public long Bytes => 2L * ((Before?.Length ?? 0) + (After?.Length ?? 0));
        }

        public sealed class Step
        {
            public readonly List<Entry> Entries = new List<Entry>();
            public long Bytes => Entries.Sum(e => e.Bytes);
            public IEnumerable<string> Keys => Entries.Select(e => e.Key);
        }

        private readonly List<Step> _steps = new List<Step>();
        private int _applied;   // how many steps are applied: undo takes _steps[_applied - 1], redo _steps[_applied]
        private string _gesture;

        public long CapBytes { get; set; } = DefaultCapBytes;
        // The gesture the last step came from (null = a one-shot edit, or the gesture ended)
        public string Gesture => _gesture;
        public int Count => _steps.Count;
        public int UndoStepsLeft => _applied;
        public bool CanUndo => _applied > 0;
        public bool CanRedo => _applied < _steps.Count;
        public long Bytes => _steps.Sum(s => s.Bytes);

        // Forget every step (a load, a reload)
        public void Clear()
        {
            _steps.Clear();
            _applied = 0;
            _gesture = null;
        }

        // End the gesture: the next edit is a step of its own
        public void EndGesture() => _gesture = null;

        // Record one edit from the documents before to the documents after (by key); null documents = absent. Returns the step that
        // now holds the edit (new or widened), or null when nothing changed or the gesture came back to where it started.
        public Step Record(IReadOnlyDictionary<string, string> before, IReadOnlyDictionary<string, string> after, string gesture)
        {
            var changes = Diff(before, after);
            if (changes.Count == 0) return null;

            if (gesture != null && gesture == _gesture && _applied > 0 && _applied == _steps.Count && Continues(_steps[_applied - 1], changes))
            {
                var last = _steps[_applied - 1];
                foreach (var change in changes)
                {
                    var held = last.Entries.Find(e => e.Key == change.Key);
                    if (held != null) held.After = change.After;
                    else last.Entries.Add(change);
                }
                last.Entries.RemoveAll(e => e.Before == e.After);
                if (last.Entries.Count > 0) return last;
                _steps.RemoveAt(--_applied);
                _gesture = null;
                return null;
            }

            _gesture = gesture;
            if (_applied < _steps.Count) _steps.RemoveRange(_applied, _steps.Count - _applied);
            var step = new Step();
            step.Entries.AddRange(changes);
            _steps.Add(step);
            _applied = _steps.Count;
            DropOldestOverCap();
            return step;
        }

        // The step to undo (apply each entry's Before), or null
        public Step Undo()
        {
            if (!CanUndo) return null;
            _gesture = null;
            return _steps[--_applied];
        }

        // The step to redo (apply each entry's After), or null
        public Step Redo()
        {
            if (!CanRedo) return null;
            _gesture = null;
            return _steps[_applied++];
        }

        // The documents that differ between two sets, as entries
        public static List<Entry> Diff(IReadOnlyDictionary<string, string> before, IReadOnlyDictionary<string, string> after)
        {
            var entries = new List<Entry>();
            foreach (string key in before.Keys.Union(after.Keys).OrderBy(k => k, StringComparer.Ordinal))
            {
                before.TryGetValue(key, out var b);
                after.TryGetValue(key, out var a);
                if (!string.Equals(b, a, StringComparison.Ordinal)) entries.Add(new Entry(key, b, a));
            }
            return entries;
        }

        // The documents with one step's entries applied (undo: their Before, redo: their After); a null text removes the document
        public static SortedDictionary<string, string> Applied(IReadOnlyDictionary<string, string> documents, Step step, bool undo)
        {
            var result = new SortedDictionary<string, string>(StringComparer.Ordinal);
            foreach (var d in documents) result[d.Key] = d.Value;
            foreach (var entry in step.Entries)
            {
                string text = undo ? entry.Before : entry.After;
                if (text == null) result.Remove(entry.Key);
                else result[entry.Key] = text;
            }
            return result;
        }

        // True when nothing happened since the last step: each changed document starts where that step left it
        private static bool Continues(Step last, List<Entry> changes)
        {
            foreach (var change in changes)
            {
                var held = last.Entries.Find(e => e.Key == change.Key);
                if (held != null && !string.Equals(held.After, change.Before, StringComparison.Ordinal)) return false;
            }
            return true;
        }

        private void DropOldestOverCap()
        {
            while (_steps.Count > 1 && Bytes > CapBytes)
            {
                _steps.RemoveAt(0);
                _applied--;
            }
        }
    }
}
