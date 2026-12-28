// The fingers down on a gesture area: where, spread, middle.
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    internal sealed class Fingers
    {
        private readonly Dictionary<int, Vector2> _at = new();

        public int Count => _at.Count;
        public IEnumerable<int> Ids => _at.Keys;
        public IEnumerable<Vector2> Points => _at.Values;

        public bool Has(int id) => _at.ContainsKey(id);

        public void Set(int id, Vector2 at) => _at[id] = at;

        public bool Remove(int id) => _at.Remove(id);

        public void Clear() => _at.Clear();

        public float Span() => Two(out var a, out var b) ? GestureRule.Span(a, b) : 0f;

        public Vector2 Mid()
        {
            if (Two(out var a, out var b)) return GestureRule.Mid(a, b);
            foreach (var p in _at.Values) return p;
            return Vector2.zero;
        }

        private bool Two(out Vector2 a, out Vector2 b)
        {
            a = b = default;
            int n = 0;
            foreach (var p in _at.Values)
            {
                if (n == 0) a = p; else b = p;
                if (++n == 2) return true;
            }
            return false;
        }
    }
}
