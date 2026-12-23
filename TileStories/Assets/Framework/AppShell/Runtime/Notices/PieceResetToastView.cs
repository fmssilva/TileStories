// A piece reset's undo toast: a tap undoes it.
// Reads the wall's WorldLayer.LastReset (§19c Q2: Reset only, then this toast undoes it within WorldLayer.UndoSeconds); the visitor's own act, so it skips the unprompted slot. A kit TsNotice toast, compact, the reset icon.
using System;
using UnityEngine;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.AppShell
{
    public sealed class PieceResetToastView
    {
        public const string Id = "wall.piece_reset", WordKey = "piece_reset_undo";

        private double _shownAt = double.NaN;

        public TsNotice Notice { get; private set; }

        public Func<WorldLayer> Layer = () => AppLaunchHost.Wall != null && AppLaunchHost.Wall.TryGetComponent(out WorldLayer layer) ? layer : null;

        public void Reset() => _shownAt = double.NaN;

        public void Sync(SystemNoticeDock dock)
        {
            if (dock == null) return;
            var layer = Layer();
            var last = layer != null ? layer.LastReset : null;
            bool want = last.HasValue && Time.unscaledTimeAsDouble - last.Value.At <= WorldLayer.UndoSeconds;
            if (want && (Notice == null || _shownAt != last.Value.At))
            {
                _shownAt = last.Value.At;
                Notice = new TsNotice(AppWords.Get(WordKey), "toast") { Icon = TsIcons.Reset, Compact = true, Tapped = () => layer.Undo() };
                dock.Put(Id, Notice);
            }
            else if (!want && Notice != null)
            {
                dock.Put(Id, null);
                Notice = null;
                _shownAt = double.NaN;
            }
        }
    }
}
