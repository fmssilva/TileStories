using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Editor.Tests
{
    // The outline's folds pinned for a window test: every node open (Open to level = nodes) and no node's kept fold (a developer's
    // clicks, an earlier test's) deciding what is drawn; Dispose gives the session its own back. A test that wants a node closed sets
    // it after pinning.
    public sealed class OutlineFoldsPinned : IDisposable
    {
        private readonly int _level;
        private readonly List<(string Id, bool Open)> _kept;

        public OutlineFoldsPinned()
        {
            _level = OutlineFolds.Level;
            _kept = EditorIndex.Shared.AllNodes().Select(n => (n.Id, Fold: OutlineFolds.KeptFold(n.Id)))
                .Where(f => f.Fold.HasValue).Select(f => (f.Id, f.Fold.Value)).ToList();
            foreach (var (id, _) in _kept) OutlineFolds.ForgetNode(id);
            OutlineFolds.Level = OutlineFolds.NodeDepth;
        }

        public void Dispose()
        {
            OutlineFolds.Level = _level;
            foreach (var (id, open) in _kept) OutlineFolds.SetNodeOpen(id, open);
        }
    }
}
